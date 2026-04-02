using e_CommerceOdersApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;

namespace e_CommerceOdersApp.Controllers
{
    public class OdersController : Controller
    {
        [HttpPost]
        [Route("/order")]
        public IActionResult Index(Order order)
        {
            if (ModelState.IsValid)
            {
                decimal totalProductPrice = order.Products.Sum(p => p.Price * p.Quantity);
                if (totalProductPrice == order.InvoicePrice)
                {
                    return Json(new { order.OderNo });
                }
                else
                {
                    HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return BadRequest("Invoice price does not match the total product price.");
                }
            }
            var errors = ModelState.Values.SelectMany(e => e.Errors).Select(v => v.ErrorMessage).ToList();
            return BadRequest(errors);
        }
    }
}
