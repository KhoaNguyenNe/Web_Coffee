using System;

namespace WebBanCaPhe.Helpers
{
    public static class RoleStyleHelper
    {
        public static (string TextColorHex, string BackgroundRgba) GetRoleColors(string? roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return ("#6b7280", "rgba(107, 114, 128, 0.2)");
            }

            switch (roleName.Trim().ToLower())
            {
                case "admin":
                case "quản trị viên":
                    return ("#8b5cf6", "rgba(139, 92, 246, 0.2)");

                case "nhân viên":
                case "employee":
                    return ("#3b82f6", "rgba(59, 130, 246, 0.2)");

                case "khách hàng":
                case "customer":
                    return ("#10b981", "rgba(16, 185, 129, 0.2)");

                default:
                    return ("#6b7280", "rgba(107, 114, 128, 0.2)");
            }
        }
    }
}


