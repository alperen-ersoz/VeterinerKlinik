using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using VeterinerKlinik.Models;

namespace VeterinerKlinik.Controllers;

[Authorize(
    AuthenticationSchemes = "Identity.Application",
    Roles = "Member")]
[Route("api/mcp-auth")]
public class McpAuthController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public McpAuthController(
        IWebHostEnvironment environment,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _environment = environment;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpPost("token")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateToken()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized();

        var principal = await _signInManager
            .CreateUserPrincipalAsync(user);

        if (!principal.IsInRole("Member"))
            return StatusCode(403);

        Response.Headers.CacheControl = "no-store";

        return SignIn(principal, "McpBearer");
    }
}