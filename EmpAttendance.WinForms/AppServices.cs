using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;


namespace EmpAttendance.WinForms
{

    public static class AppServices
    {
        //public static readonly AuthState Auth = new AuthState();

        //public static readonly HttpClient Http = new HttpClient(new AuthHandler(Auth, new HttpClientHandler()))
        //{
        //    BaseAddress = new Uri("https://localhost:7215/") // ваш API
        //};


        public static readonly AuthState Auth = new();

        public static readonly HttpClient AuthHttp = new HttpClient(new AuthHandler(Auth, new HttpClientHandler()))
        { BaseAddress = new Uri("https://localhost:7298/") };

        //public static readonly HttpClient ApiHttp = new HttpClient(new AuthHandler(Auth, new HttpClientHandler()))
        //{ BaseAddress = new Uri("https://localhost:7215/") };

        public static void SetAccessToken(string? jwt) 
        {
            Auth.AccessToken = jwt;
            if (!string.IsNullOrWhiteSpace(jwt))
                AuthHttp.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
            else
                AuthHttp.DefaultRequestHeaders.Authorization = null;

            var info = JwtHelpers.Parse(jwt);
            Auth.UserId = info.userId;
            Auth.Email = info.email;
            Auth.Roles = info.roles;
            Auth.PrimaryRole = info.roles.FirstOrDefault();


        }
    }

    public class AuthState
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public Guid? UserId { get; set; }
        public string? Email { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string? PrimaryRole { get; set; }
    }

    public class AuthHandler : DelegatingHandler
    {
        private readonly AuthState _state;
        public AuthHandler(AuthState state, HttpMessageHandler inner) : base(inner) => _state = state;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(_state.AccessToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _state.AccessToken);
            return base.SendAsync(request, ct);
        }
    }

    public static class JwtHelpers
    {
        public static (string[] roles, Guid? userId, string? email) Parse(string? jwt)
        {
            if (string.IsNullOrWhiteSpace(jwt)) return (Array.Empty<string>(), null, null);
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);

            var roles = token.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "role" || c.Type.EndsWith("/role"))
                .Select(c => c.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            Guid? uid = null;
            var sub = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
            if (Guid.TryParse(sub, out var parsed)) uid = parsed;

            var email = token.Claims.FirstOrDefault(c =>
                              c.Type == JwtRegisteredClaimNames.Email || c.Type == ClaimTypes.Email)?.Value;



            return (roles, uid, email);
        }
    }
}