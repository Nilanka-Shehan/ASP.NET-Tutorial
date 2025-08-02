using Microsoft.AspNetCore.Mvc;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class ItemsController : Controller
    {
        // GET: ItemsController
        public ActionResult Overview()
        {
            var item = new Item() { Name = "Keyboard" };
            return View(item);
        }

    }
}
