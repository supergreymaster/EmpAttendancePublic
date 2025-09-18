// DepartmentLink.cs  (tbl_lnk_department)
using System.ComponentModel.DataAnnotations;

namespace EmpAttendance.Domain.Entities
{
    public class DepartmentLink
    {
        [Key] public int Id { get; set; }

        public int DepartmentId { get; set; }
        public int SuperiorDepartmentId { get; set; }

        public Department Department { get; set; }
        public Department SuperiorDepartment { get; set; }
    }
}
