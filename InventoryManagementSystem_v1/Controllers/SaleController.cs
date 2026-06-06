using InventoryManagementSystem_v1.Models;
using InventoryManagementSystem_v1.Services;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class SaleController : BaseController
    {
        SaleService service = new SaleService();
        ProductService productService = new ProductService();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplaySale()
        {
            var list = service.GetAllSales();
            return View(list);
        }

        [HttpGet]
        public ActionResult SaleProduct()
        {
            ViewBag.ProductName = new SelectList(service.GetProductNames());
            return View(new Sale());
        }

        [HttpPost]
        public ActionResult SaleProduct(Sale s)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(service.GetProductNames());
                return View(s);
            }

            // Adds sale AND decreases product quantity automatically
            service.AddSale(s, productService);
            return RedirectToAction("DisplaySale");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var s = service.GetSaleById(id);
            ViewBag.ProductName = new SelectList(service.GetProductNames());
            return View(s);
        }

        [HttpPost]
        public ActionResult Edit(Sale sale)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(service.GetProductNames());
                return View(sale);
            }

            // Updates sale AND adjusts product quantity (restores old, deducts new)
            service.UpdateSale(sale, productService);
            return RedirectToAction("DisplaySale");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var s = service.GetSaleById(id);
            return View(s);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var s = service.GetSaleById(id);
            return View(s);
        }

        [HttpPost]
        public ActionResult Delete(Sale s)
        {
            // Deletes sale AND restores product quantity back
            service.DeleteSale(s.id, productService);
            return RedirectToAction("DisplaySale");
        }
    }
}
