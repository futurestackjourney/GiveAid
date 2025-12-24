using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/ServerError")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ServerError()
        {
            Response.StatusCode = 500;
            return View();
        }

        [Route("Error/StatusCode/{code}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCode(int code)
        {
            Response.StatusCode = code;
            ViewBag.StatusCode = code;
            return View();
        }
    }
}
