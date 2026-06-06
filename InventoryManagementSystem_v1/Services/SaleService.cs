using InventoryManagementSystem_v1.Models;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem_v1.Services
{
    public class SaleService
    {
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        // Get all sales
        public List<Sale> GetAllSales()
        {
            return db.Sales.OrderByDescending(x => x.id).ToList();
        }

        // Get sale by ID
        public Sale GetSaleById(int id)
        {
            return db.Sales.SingleOrDefault(x => x.id == id);
        }

        // Add new sale and DECREASE product quantity
        public void AddSale(Sale s, ProductService productService)
        {
            db.Sales.Add(s);
            db.SaveChanges();

            // Decrease the matching product's quantity
            int soldQty = 0;
            int.TryParse(s.Sale_qnty, out soldQty);
            productService.UpdateProductQuantity(s.Sale_prod, -soldQty);
        }

        // Update sale and adjust product quantity accordingly
        public void UpdateSale(Sale s, ProductService productService)
        {
            var existing = db.Sales.SingleOrDefault(x => x.id == s.id);
            if (existing != null)
            {
                // Step 1: Restore old quantity back to product (reverse old sale)
                int oldQty = 0;
                int.TryParse(existing.Sale_qnty, out oldQty);
                productService.UpdateProductQuantity(existing.Sale_prod, oldQty);

                // Step 2: Deduct new quantity from product (apply new sale)
                int newQty = 0;
                int.TryParse(s.Sale_qnty, out newQty);
                productService.UpdateProductQuantity(s.Sale_prod, -newQty);

                // Step 3: Save updated sale record
                existing.Sale_date = s.Sale_date;
                existing.Sale_prod = s.Sale_prod;
                existing.Sale_qnty = s.Sale_qnty;
                db.SaveChanges();
            }
        }

        // Delete sale and RESTORE product quantity back
        public void DeleteSale(int id, ProductService productService)
        {
            var s = db.Sales.SingleOrDefault(x => x.id == id);
            if (s != null)
            {
                // Restore the quantity that was deducted when this sale was created
                int qty = 0;
                int.TryParse(s.Sale_qnty, out qty);
                productService.UpdateProductQuantity(s.Sale_prod, qty);

                db.Sales.Remove(s);
                db.SaveChanges();
            }
        }

        // Get product names for dropdown
        public List<string> GetProductNames()
        {
            return db.Products.Select(x => x.Product_name).ToList();
        }
    }
}
