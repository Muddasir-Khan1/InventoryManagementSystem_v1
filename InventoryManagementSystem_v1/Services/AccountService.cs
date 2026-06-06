using InventoryManagementSystem_v1.Models;
using System;
using System.Linq;

namespace InventoryManagementSystem_v1.Services
{
    public class AccountService
    {
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        // Login method
        public User Login(string username, string password)
        {
            return db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        // Find user by username
        public User GetUserByUsername(string username)
        {
            return db.Users.FirstOrDefault(u => u.Username == username);
        }

        // Generate reset token
        public string GenerateResetToken(User user)
        {
            user.ResetToken = Guid.NewGuid().ToString();
            user.TokenExpiry = DateTime.Now.AddMinutes(15);
            db.SaveChanges();
            return user.ResetToken;
        }

        // Reset password
        public bool ResetPassword(string token, string newPassword)
        {
            var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.TokenExpiry > DateTime.Now);
            if (user == null)
                return false;

            user.Password = newPassword; // For real app, hash the password
            user.ResetToken = null;
            user.TokenExpiry = null;
            db.SaveChanges();
            return true;
        }

        // Find user by reset token
        public User GetUserByToken(string token)
        {
            return db.Users.FirstOrDefault(u => u.ResetToken == token && u.TokenExpiry > DateTime.Now);
        }
    }
}
