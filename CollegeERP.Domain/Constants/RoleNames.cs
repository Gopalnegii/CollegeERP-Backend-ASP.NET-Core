namespace CollegeERP.Domain.Constants
{
    // Role names used in JWT role claims and [Authorize(Roles = ...)] checks.
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Faculty = "Faculty";
        public const string Student = "Student";

        // Roles the application depends on; they must not be renamed or deleted.
        public static readonly string[] SystemRoles = { Admin, Faculty, Student };

        public static bool IsSystemRole(string roleName) =>
            SystemRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
    }
}
