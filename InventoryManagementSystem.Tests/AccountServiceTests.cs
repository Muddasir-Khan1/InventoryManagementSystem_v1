using Microsoft.VisualStudio.TestTools.UnitTesting;
using InventoryManagementSystem_v1.Services;
using InventoryManagementSystem_v1.Models;

namespace InventoryManagementSystem.Tests
{
    [TestClass]
    public class AccountServiceTests
    {
        AccountService accountService = new AccountService();

        // Test 1
        [TestMethod]
        public void GenerateResetToken_ShouldSetTokenAndExpiry()
        {
            // Arrange - get a real user from the database
            var user = accountService.GetUserByUsername("Mas");
            Assert.IsNotNull(user, "User 'admin' must exist in the database to run this test.");

            // Act
            string token = accountService.GenerateResetToken(user);

            // Assert
            Assert.IsNotNull(token, "Token should not be null.");
            Assert.IsFalse(string.IsNullOrEmpty(token), "Token should not be empty.");
            Assert.IsNotNull(user.TokenExpiry, "Token expiry should be set.");
            Assert.AreEqual(token, user.ResetToken, "Token on user must match the returned token.");
        }

        // Test 2
        [TestMethod]
        public void Login_ShouldReturnNull_WhenCredentialsAreInvalid()
        {
            // Act
            var result = accountService.Login("invaliduser_xyz", "wrongpassword_xyz");

            // Assert
            Assert.IsNull(result, "Login should return null for invalid credentials.");
        }

        // Test 3
        [TestMethod]
        public void Login_ShouldReturnUser_WhenCredentialsAreValid()
        {
            // Act - use credentials that exist in your database
            var result = accountService.Login("Mas", "Mas123");

            // Assert
            Assert.IsNotNull(result, "Login should return a user for valid credentials.");
            Assert.AreEqual("Mas", result.Username);
        }

        // Test 4
        [TestMethod]
        public void ResetPassword_ShouldReturnFalse_WhenTokenIsInvalid()
        {
            // Act - use a token that definitely does not exist
            bool result = accountService.ResetPassword("this-token-does-not-exist-xyz-999", "newpass");

            // Assert
            Assert.IsFalse(result, "ResetPassword should return false for an invalid token.");
        }

        // Test 5
        [TestMethod]
        public void ResetPassword_ShouldReturnTrue_WhenTokenIsValid()
        {
            // Arrange - generate a real token for a real user
            var user = accountService.GetUserByUsername("Mas");
            Assert.IsNotNull(user, "User 'admin' must exist in the database.");
            string token = accountService.GenerateResetToken(user);

            // Act
            bool result = accountService.ResetPassword(token, "Mas123");

            // Assert
            Assert.IsTrue(result, "ResetPassword should return true for a valid token.");
        }
    }
}
