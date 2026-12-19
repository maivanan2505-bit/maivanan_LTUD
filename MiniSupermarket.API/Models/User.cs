using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

[Table("Users")]
public class User
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [StringLength(50)]
    public string Position { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Order>? Orders { get; set; }
}
