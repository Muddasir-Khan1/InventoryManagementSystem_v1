using InventoryManagementSystem_v1.Models;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem_v1.Services
{
    public class PurchaseService
    {
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        // Get all purchases
        public List<Purchase> GetAllPurchases()
        {
            return db.Purchases.OrderByDescending(x => x.id).ToList();
        }

        // Get purchase by ID
        public Purchase GetPurchaseById(int id)
        {
            return db.Purchases.SingleOrDefault(x => x.id == id);
        }

        // Add new purchase and increase product quantity
        public void AddPurchase(Purchase p, ProductService productService)
        {
            db.Purchases.Add(p);
            db.SaveChanges();

            // Increase the matching product's quantity
            int purchasedQty = 0;
            int.TryParse(p.Purchase_qnty, out purchasedQty);
            productService.UpdateProductQuantity(p.Purchase_prod, purchasedQty);
        }

        // Update purchase and adjust product quantity accordingly
        public void UpdatePurchase(Purchase p, ProductService productService)
        {
            var existing = db.Purchases.SingleOrDefault(x => x.id == p.id);
            if (existing != null)
            {
                // Step 1: Reverse the old purchase quantity from the old product
                int oldQty = 0;
                int.TryParse(existing.Purchase_qnty, out oldQty);
                productService.UpdateProductQuantity(existing.Purchase_prod, -oldQty);

                // Step 2: Apply the new purchase quantity to the new product
                int newQty = 0;
                int.TryParse(p.Purchase_qnty, out newQty);
                productService.UpdateProductQuantity(p.Purchase_prod, newQty);

                // Step 3: Save the updated purchase record
                existing.Purchase_date = p.Purchase_date;
                existing.Purchase_prod = p.Purchase_prod;
                existing.Purchase_qnty = p.Purchase_qnty;
                db.SaveChanges();
            }
        }

        // Delete purchase and reduce product quantity back
        public void DeletePurchase(int id, ProductService productService)
        {
            var p = db.Purchases.SingleOrDefault(x => x.id == id);
            if (p != null)
            {
                // Reverse the quantity that was added when this purchase was created
                int qty = 0;
                int.TryParse(p.Purchase_qnty, out qty);
                productService.UpdateProductQuantity(p.Purchase_prod, -qty);

                db.Purchases.Remove(p);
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
