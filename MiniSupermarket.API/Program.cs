using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args.Where(a => a != "--migrate-only").ToArray());

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu DefaultConnection.");
builder.Services.AddDbContext<SupermarketDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<SalesService>();

var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";
builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var id = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var role = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var stamp = context.Principal?.FindFirst("session_stamp")?.Value;
            var db = context.HttpContext.RequestServices.GetRequiredService<SupermarketDbContext>();
            if (!int.TryParse(id, out var userId)) { context.Fail("Phiên không hợp lệ."); return; }
            var account = await db.Users.AsNoTracking().Where(u => u.UserId == userId && u.IsActive && u.Role == role)
                .Select(u => new { u.PasswordHash }).SingleOrDefaultAsync();
            if (account?.PasswordHash is null || stamp != PracticeAccounts.TokenStamp(account.PasswordHash))
                context.Fail("Tài khoản đã bị khóa hoặc thay đổi quyền.");
        }
    };
});

// Thêm Controllers và dịch vụ Swagger Gen.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.SchemaFilter<LoginRequestSchemaFilter>();
    options.OperationFilter<JwtAuthorizationOperationFilter>();
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Swagger giữ một JWT tại một thời điểm. Để đổi vai trò: gọi POST /api/Auth/login bằng tài khoản khác, sao chép token mới, mở Authorize, thay token và bấm Authorize. Dán token thuần, không nhập chữ Bearer. Bấm Logout để trở về trạng thái chưa đăng nhập."
    });
});

var app = builder.Build();

if (args.Contains("--migrate-only") || app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
    await db.Database.MigrateAsync();
    await PracticeAccounts.InitializeAsync(db);
    if (args.Contains("--migrate-only")) return;
}

// Bật giao diện Swagger trong môi trường phát triển.
if (app.Environment.IsDevelopment())
{
    app.UseStaticFiles();
    app.UseSwagger();
    app.UseSwaggerUI(options => options.InjectJavascript("/swagger-session.js"));
}

// Swagger chạy qua HTTP hoặc HTTPS trong môi trường thực hành.
// Giữ nguyên cùng nguồn để trình duyệt không gặp lỗi khi gọi API từ Swagger.
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public sealed class LoginRequestSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(MiniSupermarket.API.Controllers.LoginRequestDto))
        {
            schema.Description = "Tài khoản mẫu: admin01, cashier01, ware01. Mật khẩu ban đầu 123456.";
        }
    }
}

public sealed class JwtAuthorizationOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var methodRequiresAuthorization = context.MethodInfo
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Any();
        var controllerRequiresAuthorization = context.MethodInfo.DeclaringType?
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Any() == true;
        var path = context.ApiDescription.RelativePath ?? string.Empty;
        var httpMethod = context.ApiDescription.HttpMethod ?? string.Empty;

        if (path.Equals("api/Auth/login", StringComparison.OrdinalIgnoreCase))
        {
            operation.Summary = "Đăng nhập và nhận JWT";
            operation.Description = "Chọn tài khoản mẫu, bấm Try it out rồi Execute. Sao chép token vào Authorize để gửi JWT. Khi đổi vai trò, thay token trong Authorize. Chọn mẫu chưa tạo phiên đăng nhập.";
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Sai tài khoản hoặc mật khẩu." });
            AddLoginExamples(operation);
            return;
        }

        if (!methodRequiresAuthorization && !controllerRequiresAuthorization)
            return;

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }] = Array.Empty<string>()
        });
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized - thiếu hoặc JWT không hợp lệ." });
        operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden - đã đăng nhập nhưng không đủ quyền." });

        if (path.Equals("api/Customers", StringComparison.OrdinalIgnoreCase)
            && HttpMethods.IsPost(httpMethod))
        {
            operation.Summary = "Thêm khách hàng (kiểm tra Data Annotations)";
            operation.Description = "Gửi số điện thoại không đúng 10 chữ số bắt đầu bằng 0 hoặc RewardPoints âm để kiểm tra phản hồi 400 BadRequest.";
            operation.Responses.TryAdd("400", new OpenApiResponse { Description = "Bad Request - dữ liệu không thỏa mãn Data Annotations." });
            operation.Responses.Remove("200");
            operation.Responses["201"] = new OpenApiResponse { Description = "Created - thêm khách hàng thành công." };
            operation.Responses.TryAdd("409", new OpenApiResponse { Description = "Conflict - số điện thoại đã tồn tại." });
        }
        else if (path.Equals("api/Customers/{id}", StringComparison.OrdinalIgnoreCase)
            && HttpMethods.IsDelete(httpMethod))
        {
            operation.Summary = "Xóa khách hàng (chỉ Admin)";
            operation.Description = "Cashier nhận 403 Forbidden. Admin nhận 204 No Content khi xóa khách hàng tồn tại.";
            operation.Responses.Remove("200");
            operation.Responses["204"] = new OpenApiResponse { Description = "No Content - Admin xóa khách hàng thành công." };
            operation.Responses.TryAdd("404", new OpenApiResponse { Description = "Not Found - không tìm thấy khách hàng." });
        }
        else if (path.Equals("api/Categories/{id}", StringComparison.OrdinalIgnoreCase)
            && (HttpMethods.IsPut(httpMethod) || HttpMethods.IsDelete(httpMethod)))
        {
            operation.Summary = HttpMethods.IsPut(httpMethod)
                ? "Cập nhật nhóm hàng (chỉ Admin)"
                : "Xóa nhóm hàng (chỉ Admin)";
            operation.Description = "Cashier nhận 403 Forbidden; chỉ Admin được phép sửa hoặc xóa nhóm hàng.";
            if (HttpMethods.IsPut(httpMethod))
                operation.Responses.TryAdd("204", new OpenApiResponse { Description = "No Content - cập nhật thành công." });
            else
            {
                operation.Responses.Remove("200");
                operation.Responses["204"] = new OpenApiResponse { Description = "No Content - Admin xóa thành công." };
            }
            operation.Responses.TryAdd("404", new OpenApiResponse { Description = "Not Found - không tìm thấy nhóm hàng." });
        }
        else if (path.EndsWith("Categories/admin-dashboard", StringComparison.OrdinalIgnoreCase))
        {
            operation.Summary = "Trang quản trị (chỉ Admin)";
            operation.Description = "Admin nhận 200 OK; Cashier nhận 403 Forbidden.";
        }
        else if (path.EndsWith("Categories/staff-pos", StringComparison.OrdinalIgnoreCase))
        {
            operation.Summary = "Màn hình POS (Admin và Cashier)";
            operation.Description = "Cả Admin và Cashier nhận 200 OK khi gửi JWT hợp lệ.";
        }
        else if (path.Equals("api/Customers", StringComparison.OrdinalIgnoreCase)
            && HttpMethods.IsGet(httpMethod))
        {
            operation.Summary = "Danh sách khách hàng (yêu cầu JWT)";
            operation.Description = "Không gửi JWT sẽ nhận 401 Unauthorized. Cả Admin và Cashier được phép xem.";
        }
    }

    private static void AddLoginExamples(OpenApiOperation operation)
    {
        if (operation.RequestBody is null)
            return;

        foreach (var mediaType in operation.RequestBody.Content.Values)
        {
            mediaType.Example = null;
            mediaType.Examples["Admin login"] = new OpenApiExample
            {
                Summary = "Đăng nhập với vai trò Admin",
                Value = LoginBody("admin")
            };
            mediaType.Examples["Cashier login"] = new OpenApiExample
            {
                Summary = "Đăng nhập với vai trò Cashier",
                Value = LoginBody("cashier")
            };
            mediaType.Examples["Warehouse login"] = new OpenApiExample
            {
                Summary = "Đăng nhập với vai trò Thủ kho",
                Value = LoginBody("ware01")
            };
        }
    }

    private static OpenApiObject LoginBody(string username) => new()
    {
        ["username"] = new OpenApiString(username),
        ["password"] = new OpenApiString("123456")
    };
}
