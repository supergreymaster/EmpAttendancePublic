namespace EmpAttendance.Auth.Api.Models
{
    public class User
    {
        public Guid Id { get; set; }           

        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Login { get; set; } = null!;


        public string Password { get; set; } = null!;


        public Guid RoleID { get; set; }

        public DateTime CreateAt { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? DeleteAt { get; set; } 

        public Role Role { get; set; } = null!;
    }
}
