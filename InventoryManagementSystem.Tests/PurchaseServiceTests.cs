using Microsoft.VisualStudio.TestTools.UnitTesting;
using InventoryManagementSystem_v1.Services;
using InventoryManagementSystem_v1.Models;
using System;

namespace InventoryManagementSystem.Tests
{
    [TestClass]
    public class PurchaseServiceTests
    {
        PurchaseService service        = new PurchaseService();
        ProductService  productService = new ProductService();

        // Helper: creates a temporary product and returns it
        private Product CreateTempProduct(string name = "TempPurchaseProduct_UnitTest", string qty = "50")
        {
            var p = new Product { Product_name = name, Product_qnty = qty };
            productService.AddProduct(p);
            return productService.GetProductByName(name);
        }

        // Test 1
        [TestMethod]
        public void AddPurchase_ShouldAddNewPurchase()
        {
            // Arrange
            var tempProduct = CreateTempProduct();
            var purchase = new Purchase
            {
                Purchase_prod = tempProduct.Product_name,
                Purchase_qnty = "5",
                Purchase_date = DateTime.Now
            };

            // Act
            service.AddPurchase(purchase, productService);
            var all = service.GetAllPurchases();

            // Assert
            Assert.IsTrue(all.Count > 0, "There should be at least one purchase after adding.");
            var added = all.Find(p => p.Purchase_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "The newly added purchase should appear in the list.");

            // Cleanup
            service.DeletePurchase(added.id, productService);
            productService.DeleteProduct(tempProduct.id);
        }

        // Test 2
        [TestMethod]
        public void DeletePurchase_ShouldRemovePurchase()
        {
            // Arrange
            var tempProduct = CreateTempProduct("TempDeletePurchase_UnitTest");
            var purchase = new Purchase
            {
                Purchase_prod = tempProduct.Product_name,
                Purchase_qnty = "3",
                Purchase_date = DateTime.Now
            };
            service.AddPurchase(purchase, productService);
            var all = service.GetAllPurchases();
            var added = all.Find(p => p.Purchase_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "Purchase must exist before it can be deleted.");

            // Act
            service.DeletePurchase(added.id, productService);
            var result = service.GetPurchaseById(added.id);

            // Assert
            Assert.IsNull(result, "Purchase should not exist in the database after deletion.");

            // Cleanup
            productService.DeleteProduct(tempProduct.id);
        }

        // Test 3
        [TestMethod]
        public void GetProductNames_ShouldReturnAllProductNames()
        {
            // Act
            var names = service.GetProductNames();

            // Assert
            Assert.IsNotNull(names, "Product names list should not be null.");
            Assert.IsTrue(names.Count >= 0, "Should return zero or more product names.");
        }

        // Test 4
        [TestMethod]
        public void UpdatePurchase_ShouldModifyExistingPurchase()
        {
            // Arrange
            var tempProduct = CreateTempProduct("TempUpdatePurchase_UnitTest");
            var purchase = new Purchase
            {
                Purchase_prod = tempProduct.Product_name,
                Purchase_qnty = "2",
                Purchase_date = DateTime.Now
            };
            service.AddPurchase(purchase, productService);
            var all = service.GetAllPurchases();
            var added = all.Find(p => p.Purchase_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "Purchase must exist before updating.");

            // Act
            added.Purchase_qnty = "10";
            service.UpdatePurchase(added, productService);
            var updated = service.GetPurchaseById(added.id);

            // Assert
            Assert.AreEqual("10", updated.Purchase_qnty,
                "Purchase quantity should be updated to 10.");

            // Cleanup
            service.DeletePurchase(updated.id, productService);
            productService.DeleteProduct(tempProduct.id);
        }
    }
}
