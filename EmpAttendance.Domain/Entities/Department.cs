// Department.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmpAttendance.Domain.Entities
{
    public class Department
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }


        public ICollection<Worker> Workers { get; set; }
        public ICollection<DepartmentLink> ChildLinks { get; set; }
        public ICollection<DepartmentLink> ParentLinks { get; set; }


        public string CreateBy { get; set; }
        public DateTime CreateAt { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string? Notes { get; set; }
        public DateTime? Deleted { get; set; }
    }
}
