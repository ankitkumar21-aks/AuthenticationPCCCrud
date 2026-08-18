using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthenticationPCCCrud.Filters
{
    public class SessionRoleAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string[] _allowedRoles;

        public SessionRoleAuthorizeAttribute(params string[] roles)
        {
            _allowedRoles = roles;
        }

        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            var userId =
                context.HttpContext.Session.GetInt32("UserId");

            // Not logged in
            if (userId == null)
            {
                context.Result = new RedirectToActionResult(
                    "Login",
                    "Account",
                    null
                );

                return;
            }

            var role =
                context.HttpContext.Session.GetString("RoleName");

            // Role not allowed
            if (string.IsNullOrEmpty(role) ||
                !_allowedRoles.Contains(role))
            {
                context.Result = new RedirectToActionResult(
                    "AccessDenied",
                    "Account",
                    null
                );

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}