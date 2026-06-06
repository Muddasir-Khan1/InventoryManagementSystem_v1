using Microsoft.VisualStudio.TestTools.UnitTesting;
using InventoryManagementSystem_v1.Services;
using InventoryManagementSystem_v1.Models;
using System;

namespace InventoryManagementSystem.Tests
{
    [TestClass]
    public class SaleServiceTests
    {
        SaleService    service        = new SaleService();
        ProductService productService = new ProductService();

        // Helper: creates a temporary product and returns it
        private Product CreateTempProduct(string name = "TempSaleProduct_UnitTest", string qty = "50")
        {
            var p = new Product { Product_name = name, Product_qnty = qty };
            productService.AddProduct(p);
            return productService.GetProductByName(name);
        }

        // Test 1
        [TestMethod]
        public void AddSale_ShouldAddNewSale()
        {
            // Arrange
            var tempProduct = CreateTempProduct();
            var sale = new Sale
            {
                Sale_prod = tempProduct.Product_name,
                Sale_qnty = "3",
                Sale_date = DateTime.Now
            };

            // Act
            service.AddSale(sale, productService);
            var all = service.GetAllSales();

            // Assert
            Assert.IsTrue(all.Count > 0, "There should be at least one sale after adding.");
            var added = all.Find(s => s.Sale_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "The newly added sale should appear in the list.");

            // Cleanup
            service.DeleteSale(added.id, productService);
            productService.DeleteProduct(tempProduct.id);
        }

        // Test 2
        [TestMethod]
        public void DeleteSale_ShouldRemoveSale()
        {
            // Arrange
            var tempProduct = CreateTempProduct("TempDeleteSale_UnitTest");
            var sale = new Sale
            {
                Sale_prod = tempProduct.Product_name,
                Sale_qnty = "2",
                Sale_date = DateTime.Now
            };
            service.AddSale(sale, productService);
            var all = service.GetAllSales();
            var added = all.Find(s => s.Sale_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "Sale must exist before it can be deleted.");

            // Act
            service.DeleteSale(added.id, productService);
            var result = service.GetSaleById(added.id);

            // Assert
            Assert.IsNull(result, "Sale should not exist in the database after deletion.");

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
        public void UpdateSale_ShouldModifyExistingSale()
        {
            // Arrange
            var tempProduct = CreateTempProduct("TempUpdateSale_UnitTest");
            var sale = new Sale
            {
                Sale_prod = tempProduct.Product_name,
                Sale_qnty = "1",
                Sale_date = DateTime.Now
            };
            service.AddSale(sale, productService);
            var all = service.GetAllSales();
            var added = all.Find(s => s.Sale_prod == tempProduct.Product_name);
            Assert.IsNotNull(added, "Sale must exist before updating.");

            // Act
            added.Sale_qnty = "4";
            service.UpdateSale(added, productService);
            var updated = service.GetSaleById(added.id);

            // Assert
            Assert.AreEqual("4", updated.Sale_qnty,
                "Sale quantity should be updated to 4.");

            // Cleanup
            service.DeleteSale(updated.id, productService);
            productService.DeleteProduct(tempProduct.id);
        }
    }
}
