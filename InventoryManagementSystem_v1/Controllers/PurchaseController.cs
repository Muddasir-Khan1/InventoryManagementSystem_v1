using InventoryManagementSystem_v1.Models;
using InventoryManagementSystem_v1.Services;
using System.Collections.Generic;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class PurchaseController : BaseController
    {
        PurchaseService service = new PurchaseService();
        ProductService productService = new ProductService();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplayPurchase()
        {
            var list = service.GetAllPurchases();
            return View(list);
        }

        [HttpGet]
        public ActionResult PurchaseProduct()
        {
            ViewBag.ProductName = new SelectList(service.GetProductNames());
            return View(new Purchase());
        }

        [HttpPost]
        public ActionResult PurchaseProduct(Purchase pur)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(service.GetProductNames());
                return View(pur);
            }

            // Adds purchase AND updates product quantity automatically
            service.AddPurchase(pur, productService);
            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var p = service.GetPurchaseById(id);
            ViewBag.ProductName = new SelectList(service.GetProductNames());
            return View(p);
        }

        [HttpPost]
        public ActionResult Edit(Purchase pur)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(service.GetProductNames());
                return View(pur);
            }

            // Updates purchase AND adjusts product quantity (reverses old, applies new)
            service.UpdatePurchase(pur, productService);
            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var p = service.GetPurchaseById(id);
            return View(p);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var p = service.GetPurchaseById(id);
            return View(p);
        }

        [HttpPost]
        public ActionResult Delete(Purchase pur)
        {
            // Deletes purchase AND reduces product quantity back
            service.DeletePurchase(pur.id, productService);
            return RedirectToAction("DisplayPurchase");
        }
    }
}
