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
    public partial class frmAddDepartmentToProject : Form
    {
        public frmAddDepartmentToProject()
        {
            InitializeComponent();
        }
        departmentDAL deptDAL=new departmentDAL();
        projectsDAL pDal= new projectsDAL();
        int dId = -1;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddDepartmentToProject_Load(object sender, EventArgs e)
        {
            txtProjectID.Text = frmProjects.EditableProj.id.ToString().Trim();
            txtName.Text = frmProjects.EditableProj.name;

            cmbDepartments.DataSource= deptDAL.SelectDepartmentsNames();
            cmbDepartments.DisplayMember = "name";


        }

        private void cmbDepartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDepartmentID.Text=deptDAL.GetDepartmentIdByName(cmbDepartments.Text).ToString().Trim();
            dId = int.Parse(txtDepartmentID.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isSuccess = false;
            isSuccess = pDal.AddDeptToProject(frmProjects.EditableProj.id, dId);
            if (isSuccess)
            {
                MessageBox.Show("Department Added Successfully");
            }
            else
            {
                MessageBox.Show("Department Was NOT added Successfully");
            }
        }
    }
}
