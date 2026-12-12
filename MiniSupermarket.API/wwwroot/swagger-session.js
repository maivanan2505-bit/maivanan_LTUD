(() => {
    const bannerId = "swagger-auth-status";

    function getJwt() {
        try {
            const authorization = window.ui?.authSelectors?.authorized?.();
            const saved = typeof authorization?.toJS === "function"
                ? authorization.toJS()
                : authorization;
            const value = saved?.Bearer?.value ?? saved?.Bearer?.token;
            return typeof value === "string" ? value.replace(/^Bearer\s+/i, "").trim() : "";
        } catch {
            return "";
        }
    }

    function getSessionLabel(token) {
        if (!token) return "Swagger: CHƯA ĐĂNG NHẬP";
        try {
            const payloadPart = token.split(".")[1];
            if (!payloadPart) return "Swagger: ĐÃ AUTHORIZE TOKEN";
            const normalized = payloadPart.replace(/-/g, "+").replace(/_/g, "/");
            const payload = JSON.parse(atob(normalized.padEnd(Math.ceil(normalized.length / 4) * 4, "=")));
            if (payload.exp && payload.exp <= Math.floor(Date.now() / 1000))
                return "Swagger: TOKEN ĐÃ HẾT HẠN";
            const role = payload.role ?? payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
            const user = payload.unique_name ?? payload.name ?? payload.sub;
            if (role && user) return `Swagger: ĐÃ ĐĂNG NHẬP ${String(role).toUpperCase()} (${user})`;
            if (role) return `Swagger: ĐÃ ĐĂNG NHẬP ${String(role).toUpperCase()}`;
            return "Swagger: ĐÃ AUTHORIZE TOKEN";
        } catch {
            return "Swagger: ĐÃ AUTHORIZE TOKEN";
        }
    }

    function updateBanner() {
        if (!document.body) return;
        let banner = document.getElementById(bannerId);
        if (!banner) {
            banner = document.createElement("div");
            banner.id = bannerId;
            Object.assign(banner.style, {
                position: "fixed",
                top: "8px",
                right: "18px",
                zIndex: "10000",
                padding: "8px 12px",
                borderRadius: "6px",
                boxShadow: "0 2px 8px rgba(0,0,0,.25)",
                font: "600 13px Segoe UI, sans-serif",
                pointerEvents: "none"
            });
            document.body.appendChild(banner);
        }

        const token = getJwt();
        banner.textContent = getSessionLabel(token);
        banner.style.color = token ? "#075b35" : "#842029";
        banner.style.backgroundColor = token ? "#d1e7dd" : "#f8d7da";
    }

    updateBanner();
    window.setInterval(updateBanner, 500);
})();
