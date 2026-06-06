using Microsoft.VisualStudio.TestTools.UnitTesting;
using InventoryManagementSystem_v1.Services;
using InventoryManagementSystem_v1.Models;

namespace InventoryManagementSystem.Tests
{
    [TestClass]
    public class ProductServiceTests
    {
        ProductService service = new ProductService();

        // Test 1
        [TestMethod]
        public void AddProduct_ShouldAddNewProduct()
        {
            // Arrange
            var product = new Product
            {
                Product_name = "TestProduct_UnitTest",
                Product_qnty = "10"
            };

            // Act
            service.AddProduct(product);
            var saved = service.GetProductByName("TestProduct_UnitTest");

            // Assert
            Assert.IsNotNull(saved, "Product should exist in the database after being added.");
            Assert.AreEqual("TestProduct_UnitTest", saved.Product_name);

            // Cleanup - remove test data
            service.DeleteProduct(saved.id);
        }

        // Test 2
        [TestMethod]
        public void DeleteProduct_ShouldRemoveProduct()
        {
            // Arrange - add a product to delete
            var product = new Product
            {
                Product_name = "ProductToDelete_UnitTest",
                Product_qnty = "5"
            };
            service.AddProduct(product);
            var saved = service.GetProductByName("ProductToDelete_UnitTest");
            Assert.IsNotNull(saved, "Product must be added before it can be deleted.");

            // Act
            service.DeleteProduct(saved.id);
            var deleted = service.GetProductById(saved.id);

            // Assert
            Assert.IsNull(deleted, "Product should not exist after deletion.");
        }

        // Test 3
        [TestMethod]
        public void GetAllProducts_ShouldReturnProducts()
        {
            // Act
            var list = service.GetAllProducts();

            // Assert
            Assert.IsNotNull(list, "Product list should not be null.");
            Assert.IsTrue(list.Count >= 0, "Product list count should be zero or more.");
        }

        // Test 4
        [TestMethod]
        public void UpdateProduct_ShouldModifyExistingProduct()
        {
            // Arrange - add a product to update
            var product = new Product
            {
                Product_name = "ProductToUpdate_UnitTest",
                Product_qnty = "3"
            };
            service.AddProduct(product);
            var saved = service.GetProductByName("ProductToUpdate_UnitTest");
            Assert.IsNotNull(saved, "Product must exist before updating.");

            // Act
            saved.Product_name = "ProductUpdated_UnitTest";
            saved.Product_qnty = "99";
            service.UpdateProduct(saved);
            var updated = service.GetProductById(saved.id);

            // Assert
            Assert.AreEqual("ProductUpdated_UnitTest", updated.Product_name);
            Assert.AreEqual("99", updated.Product_qnty);

            // Cleanup
            service.DeleteProduct(updated.id);
        }
    }
}
