using Microsoft.AspNetCore.Mvc.Rendering;

namespace GiveAid.Web.Views.Shared.HtmlHelpers
{
    public static class ActiveLinkHelper
    {
        public static string ActiveClass(ViewContext context, string controller, string action)
        {
            var currentController = context.RouteData.Values["controller"]?.ToString();
            var currentAction = context.RouteData.Values["action"]?.ToString();

            return controller == currentController && action == currentAction ? "active" : "";
        }
    }

}
