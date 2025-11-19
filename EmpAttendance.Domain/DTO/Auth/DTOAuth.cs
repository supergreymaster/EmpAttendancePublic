namespace EmpAttendance.Auth.Api.Contracts
{

    // Создание пользователя
    public class CreateUserRequest
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public Guid RoleID { get; set; }   
        public string? CreateBy { get; set; } 
    }

    public class UserExistsRequest
    {
        public string? Email { get; set; }
        public string? Login { get; set; }
    }

    public class UserExistsResponse
    {
        public bool Exists { get; set; }
        public bool EmailExists { get; set; }
        public bool LoginExists { get; set; }
    }


    // Авторизации
    public sealed class LoginRequest
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public sealed class LoginResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
