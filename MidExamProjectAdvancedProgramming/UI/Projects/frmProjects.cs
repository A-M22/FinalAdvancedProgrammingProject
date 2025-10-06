using MidExamProjectAdvancedProgramming.BLL;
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
    public partial class frmProjects : Form
    {
        public frmProjects()
        {
            InitializeComponent();
        }
        ProjectsBLL projectBLL= new ProjectsBLL();
        projectsDAL dal=new projectsDAL();
        static public ProjectsBLL EditableProj=new ProjectsBLL();

        //depts
        static public int deptId = -1;
        static public string deptName = null;

        private int empId = -1;

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddProject frmaddProject = new frmAddProject();
            frmaddProject.ShowDialog();
        }

        private void frmProjects_Load(object sender, EventArgs e)
        {
            DataTable dt= dal.Select();
            dgvProjects.DataSource = dt;
            
            try
            {
                EditableProj.id = int.Parse(dt.Rows[0]["ID"].ToString());
                EditableProj.name = dgvProjects.Rows[0].Cells["name"].Value.ToString();
                try
                {
                    deptId = int.Parse(dgvDepartments.Rows[0].Cells["id"].Value.ToString());
                }
                catch { }
                dt = dal.SelectEmployeesWithinTheSameProj(EditableProj.id);
                dgvEmployees.DataSource = dt;
                //if (dal.DoesProjectExist(EditableProj.id))
                    dgvDepartments.DataSource = dal.SelectDeptsInWithTheProject(EditableProj.id);
            }
            catch (Exception ex) { return; }
        }

        private void frmProjects_Activated(object sender, EventArgs e)
        {
            try
            {
                deptId = int.Parse(dgvDepartments.Rows[0].Cells["id"].Value.ToString());
            }
            catch { }
            dgvProjects.DataSource =dal.Select();
           // if (dal.DoesProjectExist(EditableProj.id))
                dgvDepartments.DataSource = dal.SelectDeptsInWithTheProject(EditableProj.id);
            

            if (string.IsNullOrEmpty(cmbEmployeeFilter.Text) || cmbEmployeeFilter.Text != "Project and Department")
            {
                DataTable dt = dal.SelectEmployeesWithinTheSameProj(EditableProj.id);
                dgvEmployees.DataSource = dt;
            }
            else
            {
                DataTable dt = dal.SelectEmployeeWithinProjAndDept(EditableProj.id, deptId);
                dgvEmployees.DataSource = dt;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvProjects.DataSource = dal.Search(txtSearch.Text);
        }

        private void dgvProjects_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            try
            {
                Point pt = dgvProjects.PointToClient(Cursor.Position);
                cmsProjectsDGV.Show(dgvProjects, pt);
                EditableProj.id = int.Parse(dgvProjects.Rows[e.RowIndex].Cells[0].Value.ToString());
                EditableProj.name = dgvProjects.Rows[e.RowIndex].Cells[1].Value.ToString();
                
                if (dal.DoesProjectExist(EditableProj.id))
                    dgvDepartments.DataSource = dal.SelectDeptsInWithTheProject(EditableProj.id);

                if (string.IsNullOrEmpty(cmbEmployeeFilter.Text)||cmbEmployeeFilter.Text!= "Project and Department")
                {
                    DataTable dt = dal.SelectEmployeesWithinTheSameProj(EditableProj.id);
                    dgvEmployees.DataSource = dt;
                }
                else
                {
                    DataTable dt = dal.SelectEmployeeWithinProjAndDept(EditableProj.id, deptId);
                    dgvEmployees.DataSource = dt;
                }
                deptId =int.Parse( dgvDepartments.Rows[0].Cells[0].Value.ToString());
            }
            catch(Exception ex) { return; }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateProject frmupdate= new frmUpdateProject();
            if ((EditableProj.id > 0))
                frmupdate.ShowDialog();
        }

        private void addDepartmentToTheProjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((EditableProj.id>0))
            {
                frmAddDepartmentToProject addDeptToProject = new frmAddDepartmentToProject();
                addDeptToProject.ShowDialog();
            }
        }

        private void dgvDepartments_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = e.RowIndex;
            try
            {
                
                deptId = int.Parse(dgvDepartments.Rows[index].Cells[0].Value.ToString());
                deptName = dgvDepartments.Rows[index].Cells[1].Value.ToString();

                if (string.IsNullOrEmpty(cmbEmployeeFilter.Text) || cmbEmployeeFilter.Text != "Project and Department")
                {
                    DataTable dt = dal.SelectEmployeesWithinTheSameProj(EditableProj.id);
                    dgvEmployees.DataSource = dt;
                }
                else
                {
                    DataTable dt = dal.SelectEmployeeWithinProjAndDept(EditableProj.id, deptId);
                    dgvEmployees.DataSource = dt;
                }

                Point pt = dgvDepartments.PointToClient(Cursor.Position);
                cmsDepartmentDGV.Show(dgvDepartments, pt);
            }
            catch(Exception ex) { return; }

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            bool emp = dal.DoEmpExistInProjAndDept(EditableProj.id,deptId);
            if (emp)
            {
                dal.DeleteEmpWithinProjAndDept(EditableProj.id, deptId);
                bool isSuccess = dal.DeleteDeptFromProj(deptId, EditableProj.id);
                if (isSuccess)
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show("Not Success");

                }
            }
            else
            {
                bool isSuccess = dal.DeleteDeptFromProj(deptId, EditableProj.id);
                if (isSuccess)
                {
                    MessageBox.Show("Success");
                }
                else
                {
                    MessageBox.Show("Not Success");

                }
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            frmAddEmployeeFromDepartment addEmployeeFromDepartment= new frmAddEmployeeFromDepartment();
            addEmployeeFromDepartment.ShowDialog();
        }

        private void cmbEmployeeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt=new DataTable();
            if (cmbEmployeeFilter.SelectedIndex == 1)
            {
                dt = dal.SelectEmployeeWithinProjAndDept(EditableProj.id, deptId);

            }
            else
                dt = dal.SelectEmployeesWithinTheSameProj(EditableProj.id);
            dgvEmployees.DataSource = dt;

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!(EditableProj.id > 0))
            { return; }

                bool empExist = dal.DoEmpsExistInProjOnly(EditableProj.id);
            bool depExist = dal.DoesDeptExistInProj(deptId, EditableProj.id);
            if (empExist && depExist)
            {
                bool em=dal.DeleteEmpWithinTheSameProj(EditableProj.id);
                if (em)
                {
                    em=dal.DeleteAllDeptsInProj(EditableProj.id);
                    if (em)
                    {
                        em=dal.DeleteProject(EditableProj.id);
                        if (em)
                            MessageBox.Show("Success");
                        else
                            MessageBox.Show("emps were deleted, dept were deleted, but Project didn't, or few remaind ");


                    }
                    else
                        MessageBox.Show("emps were deleted, but dept were not or few remaind ");

                }
                else
                    MessageBox.Show("emps were not deleted, or few remaind");
            }
            else
            {
                bool isSuccess=dal.DeleteProject(EditableProj.id);
                if (isSuccess)
                    MessageBox.Show("Project Deleted Succseful");
                else
                    MessageBox.Show("Project Not Deleted");

            }
        }

        private void dgvEmployees_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int index = e.RowIndex;
                empId = int.Parse(dgvEmployees.Rows[index].Cells[0].Value.ToString());
                Point pt=dgvEmployees.PointToClient(Cursor.Position);
                cmsEmployeeDGV.Show(dgvEmployees,pt);

            }
            catch { }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            bool isSuccess = dal.DeleteSpecificEmpFromProject(empId, EditableProj.id);
            if (isSuccess)
                MessageBox.Show("Success");
            else
                MessageBox.Show("Not Success");
        }

        private void txtEmpSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable dt=new DataTable();
            if (cmbEmployeeFilter.SelectedIndex != 1)
            {
                dt = dal.SearchEmpsInProj(EditableProj.id, txtEmpSearch.Text);
            }
            else
            {
                dt = dal.SearchEmpsInProjAndDept(EditableProj.id, txtEmpSearch.Text, deptId);
            }

            dgvEmployees.DataSource = dt;

        }

        private void dgvProjects_RowHeaderCellChanged(object sender, DataGridViewRowEventArgs e)
        {
            
        }
    }
}
