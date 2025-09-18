using EmpAttendance.Domain.DTO.Department;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmpAttendance.WinForms
{
    public partial class TransferWorkerForm : Form
    {
        public DepartmentResponseDto SelectedDepartment { get; private set; } = default!;

        public TransferWorkerForm(IEnumerable<DepartmentResponseDto> all, int currentId)
        {
            InitializeComponent();

            cmbFrom.DataSource = all.Where(d => d.Id == currentId).ToList();
            cmbFrom.DisplayMember = "Title";

            cmbTo.DataSource = all.Where(d => d.Id != currentId).ToList();
            cmbTo.DisplayMember = "Title";
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (cmbTo.SelectedItem is not DepartmentResponseDto dep)
            {
                MessageBox.Show("Выберите департамент");
                return;
            }
            SelectedDepartment = dep;
            DialogResult = DialogResult.OK;
        }
    }
}
