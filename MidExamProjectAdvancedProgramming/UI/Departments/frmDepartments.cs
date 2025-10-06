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

namespace MidExamProjectAdvancedProgramming.UI.Departments
{
    public partial class frmDepartments : Form
    {
        public frmDepartments()
        {
            InitializeComponent();
        }
        static public int EditableCityID { get; set; }
        static public departmentBLL EditableDept = new departmentBLL();
        private departmentBLL dept = new departmentBLL();
        departmentDAL dal = new departmentDAL();

        private void frmDepartments_Load(object sender, EventArgs e)
        {
            DataTable dt = dal.Select();
            dgvDepartments.DataSource = dt;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddDepartment addDept = new frmAddDepartment();
            addDept.ShowDialog();
        }

        private void frmDepartments_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgvDepartments_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Point pt = dgvDepartments.PointToClient(Cursor.Position);
            cmsDepartmentDGV.Show(dgvDepartments,pt);
            int RowIndex=e.RowIndex;
            EditableDept.id = int.Parse(dgvDepartments.Rows[RowIndex].Cells[0].Value.ToString());
            EditableDept.name = dgvDepartments.Rows[RowIndex].Cells[1].Value.ToString();
            EditableCityID = int.Parse(dgvDepartments.Rows[RowIndex ].Cells[3].Value.ToString());
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isSuccess = dal.Delete(EditableDept.id);
            if(isSuccess)
            {
                MessageBox.Show("Department Was Deleted Successfully!");
            }
            else
            {
                MessageBox.Show("Department Was Not Deleted Successfully!");

            }


        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateDepartment frmUpdate = new frmUpdateDepartment();
            frmUpdate.ShowDialog();
        }

        private void txtSearch_TextAlignChanged(object sender, EventArgs e)
        {
            string keyW=txtSearch.Text;
            DataTable dt = dal.Search(keyW);
            dgvDepartments.DataSource= dt;
        }



        private void frmDepartments_Activated(object sender, EventArgs e)
        {

            DataTable dt = dal.Select();
            dgvDepartments.DataSource = dt;
        }
    }
}
