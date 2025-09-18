// Attendance.cs
using System;
using System.ComponentModel.DataAnnotations;

using System.Text.Json.Serialization;

namespace EmpAttendance.Domain.Entities
{
    public class Attendance
    {
        [Key] public int Id { get; set; }

        [Required] public int WorkerId { get; set; }
        public Worker Worker { get; set; }
        public int TypeAttendanceId { get; set; }
        public TypeAttendance TypeAttendance { get; set; }

        [Required] public DateTime DateWork { get; set; }
        [Required] public double HourWork { get; set; }


        [Required] public string? CreateBy { get; set; }
        [Required] public DateTime? CreateAt { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? Notes { get; set; }
        public DateTime? Deleted { get; set; }
    }
}
