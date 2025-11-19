namespace EmpAttendance.Auth.Api.Options
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public string Secret { get; set; } = null!;
        public int AccessMinutes { get; set; } = 300;
    }
}
