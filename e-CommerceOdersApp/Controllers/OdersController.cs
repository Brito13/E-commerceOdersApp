using e_CommerceOdersApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace e_CommerceOdersApp.Controllers
{
    public class OdersController : Controller
    {
        [HttpGet]
        [Route("/order")]
        public IActionResult Index(Order order)
        {
            Random rand = new Random();
            order.OderNo = rand.Next();
            return Content($"{order.OderNo}");
        }
    }
}
