using BusinessLayer.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Manegers.interfaces
{
    public interface IUserManager
    {
        public Task<(bool Success, IEnumerable<string> Errors)> RegisterNewUser(User user);
        public Task<bool> SignIn(string username, string password);
        public Task SignOut();
        public Task<User?> GetUserById(string userId);
        public Task<User?> GetCurrentUser();
    }
}
