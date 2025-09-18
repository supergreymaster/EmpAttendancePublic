// Position.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmpAttendance.Domain.Entities
{
    public class Position
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(100)] public string Title { get; set; }
        public decimal RateHour { get; set; }

        public ICollection<Worker> Workers { get; set; }


        public string? CreateBy { get; set; }
        public DateTime? CreateAt { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? Notes { get; set; }
        public DateTime? Deleted { get; set; }
    }
}
