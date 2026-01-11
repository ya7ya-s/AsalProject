using AutoMapper;
using BusinessLayer.Manegers.interfaces;
using BusinessLayer.Models;
using DataAccessLayer.entities;
using DataLayer.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Manegers.Implementation
{
    public class UserManager : IUserManager
    {
        private readonly IRepository<AppUserEntity> _Repository;
        private readonly IMapper _mapper;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserManager(UserManager<IdentityUser> userManager, 
            IMapper mapper,
            SignInManager<IdentityUser> signInManager,
            IHttpContextAccessor httpContextAccessor,
            IRepository<AppUserEntity> repository) { 
            _Repository = repository;
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }
        //public async Task<IdentityResult> RegisterNewUser(User user)
        //{
        //    var mapUser = _mapper.Map<AppUserEntity>(user);
        //    return await _userManager.CreateAsync(mapUser);

        //}
        public async Task<(bool Success, IEnumerable<string> Errors)> RegisterNewUser(User user)
        {
            var mapUser = _mapper.Map<IdentityUser>(user);
            var result = await _userManager.CreateAsync(mapUser, user.Password);

            if (result.Succeeded) {
                return (true, Enumerable.Empty<string>());
            }
            return (false, result.Errors.Select(e => e.Description));
        }

        public async Task<bool> SignIn(string username, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(username, password,
                isPersistent: false,
                lockoutOnFailure: false);

            return result.Succeeded;
        }

        public async Task SignOut() { 
           await _signInManager.SignOutAsync();
        }

        public async Task<User?> GetCurrentUser()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return null;

            return await GetUserById(userId);
        }

        public async  Task<User?> GetUserById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if(user == null)
            {
                return null;
            }
            return _mapper.Map<User>(user);
        }

        
    }
}
