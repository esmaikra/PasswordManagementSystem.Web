using System.Security.Claims;

namespace PasswordManagementSystem.Web.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? GetUserId(this ClaimsPrincipal? user)
        {
            if (user == null)
            {
                return null;
            }

            var idString = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idString))
            {
                return null;
            }

            return int.TryParse(idString, out var id)
                ? id
                : null;
        }
    }
}