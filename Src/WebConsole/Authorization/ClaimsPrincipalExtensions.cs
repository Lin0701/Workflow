using System.Security.Claims;

namespace WebConsole.Authorization
{ 
    public static class ClaimsPrincipalExtensions
    {
        public static List<string> GetPermissions(this ClaimsPrincipal principal)
        {
            return principal.Claims
                .Where(x => x.Type == "permission")
                .Select(x => x.Value)
                .ToList();
        }

        public static string GetId(this ClaimsPrincipal principal)
        {
            var loggedInUserId = principal.FindFirstValue("sub");
            return loggedInUserId;
        }

        public static string GetUserName(this ClaimsPrincipal principal)
        {
            var loggedInUserName = principal.FindFirstValue(ClaimTypes.Name);
            return loggedInUserName;
        }

        public static string GetEmployeeId(this ClaimsPrincipal principal)
        {
            var employeeid = principal.FindFirstValue("employeeid");
            //var employeeid = principal.FindFirstValue("sub");
            return employeeid;
        }
    }
}
