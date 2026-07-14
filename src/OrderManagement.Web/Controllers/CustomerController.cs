using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Web.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult OrderCustomer(Guid Id)
        {
            ViewBag.CustomerId = Id;
            return View();
        }
    }
}
