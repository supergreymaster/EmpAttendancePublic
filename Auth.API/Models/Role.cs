namespace EmpAttendance.Auth.Api.Models
{
    public class Role
    {
        public Guid Id { get; set; }             

        public string Name { get; set; } = null!;
        public string? Description { get; set; }  

        public DateTime CreateAt { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? DeleteAt { get; set; } 
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
