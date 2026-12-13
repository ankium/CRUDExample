using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;

namespace CRUDExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("Error")]
        public IActionResult Error()
        {
            ViewBag.ErrorMessage = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error?.Message.ToString();
            return View("Error");//Views/Home/Error.cshtml
        }
    }
}
