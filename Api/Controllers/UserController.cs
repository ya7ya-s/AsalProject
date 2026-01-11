using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Models;
using BusinessLayer.Manegers.interfaces;
namespace Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.Data;
using System.Threading.Tasks;
using Api.Settings.DTOs;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserManager _userManager;
    //private readonly UserManager<User> _userManager;
    public UserController(IUserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> RegNewUser(User user)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, error) = await _userManager.RegisterNewUser(user);
        if (success) { 
            return Ok(new {message = "new registerd successfully"});
        }
        else
        {
            return BadRequest(new { error });
        }
        
    }

    [HttpPost("SignIn")]
    public async Task<IActionResult> SignIn(SignInDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var success = await _userManager.SignIn(dto.UserName, dto.Password);

        if (success)
        {
            return Ok(new { message = "signed in successfully" });
        }
        return Unauthorized(new {message = "invalid username or password"});
    }

    [HttpPost("SignOut")]
    [Authorize]
    public async Task<IActionResult> SignOut()
    {
        await _userManager.SignOut();
        return Ok(new {message = "signed out successfully"});
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> getCurrentUser()
    {
        var user = await _userManager.GetCurrentUser();

        if(user == null)
        {
            return NotFound(new { message = "User not found" });
        }
        return Ok(user);
    }


}