using InventoryManagementSystem_v1.Models;
using InventoryManagementSystem_v1.Services;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class ProductController : BaseController
    {
        // Use service class instead of direct DB access
        ProductService service = new ProductService();

        // GET: Product
        public ActionResult Index()
        {
            // BaseController already handles session check
            return View();
        }

        // Display all products
        [HttpGet]
        public ActionResult DisplayProduct()
        {
            var list = service.GetAllProducts();
            return View(list);
        }

        // Show create product page
        [HttpGet]
        public ActionResult CreateProduct()
        {
            return View();
        }

        // Handle create product
        [HttpPost]
        public ActionResult CreateProduct(Product pro)
        {
            if (!ModelState.IsValid)
                return View(pro);

            service.AddProduct(pro);
            return RedirectToAction("DisplayProduct");
        }

        // Show update product page
        [HttpGet]
        public ActionResult UpdateProduct(int id)
        {
            var pr = service.GetProductById(id);
            return View(pr);
        }

        // Handle update product
        [HttpPost]
        public ActionResult UpdateProduct(Product pro)
        {
            if (!ModelState.IsValid)
                return View(pro);

            service.UpdateProduct(pro);
            return RedirectToAction("DisplayProduct");
        }

        // Show product details
        [HttpGet]
        public ActionResult ProductDetail(int id)
        {
            var pro = service.GetProductById(id);
            return View(pro);
        }

        // Show delete product confirmation
        [HttpGet]
        public ActionResult DeleteProduct(int id)
        {
            var pro = service.GetProductById(id);
            return View(pro);
        }

        // Handle delete product
        [HttpPost]
        public ActionResult DeleteProduct(Product pro)
        {
            service.DeleteProduct(pro.id);
            return RedirectToAction("DisplayProduct");
        }
    }
}
