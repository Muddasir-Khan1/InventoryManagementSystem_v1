using InventoryManagementSystem_v1.Models;
using System.Collections.Generic;
using System.Linq;

namespace InventoryManagementSystem_v1.Services
{
    public class ProductService
    {
        // Database context
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        // Get all products
        public List<Product> GetAllProducts()
        {
            return db.Products.OrderByDescending(x => x.id).ToList();
        }

        // Get one product by id
        public Product GetProductById(int id)
        {
            return db.Products.SingleOrDefault(x => x.id == id);
        }

        // Get product by name (used for quantity update after purchase)
        public Product GetProductByName(string name)
        {
            return db.Products.FirstOrDefault(x => x.Product_name == name);
        }

        // Add new product
        public void AddProduct(Product pro)
        {
            db.Products.Add(pro);
            db.SaveChanges();
        }

        // Update existing product
        public void UpdateProduct(Product pro)
        {
            var existing = db.Products.SingleOrDefault(x => x.id == pro.id);
            if (existing != null)
            {
                existing.Product_name = pro.Product_name;
                existing.Product_qnty = pro.Product_qnty;
                db.SaveChanges();
            }
        }

        public void UpdateProductQuantity(string productName, int quantityChange)
        {
            var product = db.Products.FirstOrDefault(x => x.Product_name == productName);
            if (product != null)
            {
                int currentQty = 0;
                int.TryParse(product.Product_qnty, out currentQty);
                int newQty = currentQty + quantityChange;
                // Quantity should never go below zero
                product.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                db.SaveChanges();
            }
        }

        // Delete product
        public void DeleteProduct(int id)
        {
            var pro = db.Products.SingleOrDefault(x => x.id == id);
            if (pro != null)
            {
                db.Products.Remove(pro);
                db.SaveChanges();
            }
        }
    }
}
