using EmpAttendance.Auth.Api.Contracts;
using EmpAttendance.Auth.Api.Models;
using EmpAttendance.Auth.Api.Options;
using EmpAttendance.Auth.Api.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmpAttendance.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _db;
        private readonly IPasswordHasher _hasher;
        private readonly JwtOptions _jwt;

        //public AuthController(AuthDbContext db, IPasswordHasher hasher)
        //{
        //    _db = db;
        //    _hasher = hasher;
        //}

        /// <summary>
        /// 1) Создание пользователя (регистрация)
        /// </summary>
        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            // простая серверная валидация
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Login) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("All fields are required.");
            }

            // проверяем, что роль существует и не удалена
            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleID);
            if (role == null)
            {
                return BadRequest("Role not found.");
            }

            // проверяем уникальность Email и Login
            var emailExists = await _db.Users.AnyAsync(u => u.Email == request.Email);
            if (emailExists)
                return Conflict("Email already in use.");

            var loginExists = await _db.Users.AnyAsync(u => u.Login == request.Login);
            if (loginExists)
                return Conflict("Login already in use.");

            // хешируем пароль
            var passwordHash = _hasher.Hash(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                Login = request.Login,
                Password = passwordHash,
                RoleID = request.RoleID,
                CreateAt = DateTime.UtcNow,
                CreateBy = request.CreateBy
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // можно вернуть минимальную инфу
            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.Login,
                Role = role.Name
            });
        }

        /// <summary>
        /// 2) Проверка существования пользователя (по Email/Login)
        /// </summary>
        [HttpPost("user-exists")]
        public async Task<ActionResult<UserExistsResponse>> UserExists([FromBody] UserExistsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) &&
                string.IsNullOrWhiteSpace(request.Login))
            {
                return BadRequest("Email or Login required.");
            }

            bool emailExists = false;
            bool loginExists = false;

            if (!string.IsNullOrWhiteSpace(request.Email))
                emailExists = await _db.Users.AnyAsync(u => u.Email == request.Email);

            if (!string.IsNullOrWhiteSpace(request.Login))
                loginExists = await _db.Users.AnyAsync(u => u.Login == request.Login);

            return Ok(new UserExistsResponse
            {
                Exists = emailExists || loginExists,
                EmailExists = emailExists,
                LoginExists = loginExists
            });
        }



        public AuthController(AuthDbContext db, IPasswordHasher hasher, IOptions<JwtOptions> jwt)
        {
            _db = db;
            _hasher = hasher;
            _jwt = jwt.Value;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Login) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Login and Password are required.");
            }

            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == request.Login);

            if (user == null)
                return Unauthorized("Неверный логин или пароль.");

            // Проверяем пароль
            if (!_hasher.Verify(request.Password, user.Password))
                return Unauthorized("Неверный логин или пароль.");

            // Генерируем JWT
            var token = CreateJwtToken(user);

            var response = new LoginResponse
            {
                AccessToken = token,
                RefreshToken = null 
            };

            return Ok(response);
        }

        private string CreateJwtToken(Models.User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.Login),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Role, user.Role.Name) // Admin / Manager / Worker
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.AccessMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

    }
}
