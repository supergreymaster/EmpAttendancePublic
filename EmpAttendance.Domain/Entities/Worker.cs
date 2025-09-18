// Worker.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EmpAttendance.Domain.Entities
{
    public class Worker
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; }
        public string Address { get; set; }
        public int PositionId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime EmploymentDate { get; set; }

        public Position Position { get; set; }
        public Department Department { get; set; }
        
        [JsonIgnore] public ICollection<Attendance> Attendances { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? CreateAt { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? Notes { get; set; }
        public DateTime? Deleted { get; set; }
    }
}
