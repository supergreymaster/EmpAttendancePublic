// TypeAttendance
using System;
using System.ComponentModel.DataAnnotations;

namespace EmpAttendance.Domain.Entities
{
    public class TypeAttendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [Required]
        [MaxLength(2)]
        public string Code { get; set; }


        [Required]
        public bool Flag { get; set; }  

        // Аудит + Soft Delete
        public string? CreateBy { get; set; }
        public DateTime? CreateAt { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? Notes { get; set; }
        public DateTime? Deleted { get; set; }
    }
}
