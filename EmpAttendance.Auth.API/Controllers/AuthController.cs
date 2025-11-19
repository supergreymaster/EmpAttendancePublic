using EmpAttendance.Auth.Contracts;
using EmpAttendance.Auth.Domain;
using EmpAttendance.Auth.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmpAttendance.Auth.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;
    private readonly ITokenService _tokens;
    private readonly AuthDbContext _db;

    public AuthController(UserManager<AppUser> users, SignInManager<AppUser> signIn, ITokenService tokens, AuthDbContext db)
    { _users = users; _signIn = signIn; _tokens = tokens; _db = db; }

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterRequest req)
    {
        var user = new AppUser { UserName = req.UserName, DisplayName = req.DisplayName };
        var result = await _users.CreateAsync(user, req.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        var user = await _users.Users.Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.UserName == req.UserName);
        if (user is null) return Unauthorized("Invalid credentials");

        var pass = await _signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
        if (!pass.Succeeded) return Unauthorized("Invalid credentials");

        var roles = await _users.GetRolesAsync(user);
        var (access, accessExp) = _tokens.CreateAccessToken(user, roles);
        var refresh = _tokens.CreateRefreshToken();
        user.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();

        return new AuthResponse(access, accessExp, refresh.Token, refresh.ExpiresAt);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest req)
    {
        var rt = await _db.RefreshTokens.Include(x => x.AppUser)
            .FirstOrDefaultAsync(x => x.Token == req.RefreshToken);
        if (rt is null || !rt.IsActive) return Unauthorized("Invalid refresh token");

        rt.RevokedAt = DateTime.UtcNow;

        var user = rt.AppUser;
        var roles = await _users.GetRolesAsync(user);
        var (access, accessExp) = _tokens.CreateAccessToken(user, roles);
        var newRt = _tokens.CreateRefreshToken();
        newRt.AppUserId = user.Id;
        rt.ReplacedByToken = newRt.Token;
        _db.RefreshTokens.Add(newRt);
        await _db.SaveChangesAsync();

        return new AuthResponse(access, accessExp, newRt.Token, newRt.ExpiresAt);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new { User = User.Identity!.Name, Roles = User.Claims.Where(c => c.Type == "role").Select(c => c.Value) });
}
