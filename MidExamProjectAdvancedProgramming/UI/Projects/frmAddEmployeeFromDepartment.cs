using MidExamProjectAdvancedProgramming.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidExamProjectAdvancedProgramming.UI.Projects
{
    public partial class frmAddEmployeeFromDepartment : Form
    {
        public frmAddEmployeeFromDepartment()
        {
            InitializeComponent();
        }

        projectsDAL dAL = new projectsDAL();
        int empId = -1;


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEmployeeFromDepartment_Load(object sender, EventArgs e)
        {
            txtDeptName.Text= frmProjects.deptName;
            txtProjectID.Text=frmProjects.EditableProj.id.ToString();
            txtProjectName.Text = frmProjects.EditableProj.name;

            DataTable dt= dAL.SelectEmpIFLCByDeptId(frmProjects.deptId);
            dgvEmployees.DataSource = dt;

        }

        private void dgvEmployees_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int index = e.RowIndex;
                txtEmployeeID.Text = dgvEmployees.Rows[index].Cells[0].Value.ToString();
                txtEmployeeName.Text = dgvEmployees.Rows[index].Cells[1].Value.ToString() + " " + dgvEmployees.Rows[index].Cells[2].Value.ToString();
                txtEmployeeContact.Text = dgvEmployees.Rows[index].Cells[3].Value.ToString();

                empId =int.Parse( txtEmployeeID.Text.Trim());


            }
            catch
            {
                return;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt=dAL.SearchEmpToAddToProject(frmProjects.deptId,txtSearch.Text);
            dgvEmployees.DataSource = dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isSuccess = dAL.AddEmployeeToProject(empId,frmProjects.EditableProj.id);
            if (isSuccess)
            {
                MessageBox.Show("Employee was added successfully to the project"); 
            }
            else
            {
                MessageBox.Show("Employee was NOT added successfully to the project");
            }

        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
