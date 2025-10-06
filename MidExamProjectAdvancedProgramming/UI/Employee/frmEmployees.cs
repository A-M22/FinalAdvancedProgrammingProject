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

namespace MidExamProjectAdvancedProgramming.UI.Employee
{
    public partial class frmEmployees : Form
    {
        public frmEmployees()
        {
            InitializeComponent();
        }
        employeeDAL dal=new employeeDAL();
        static public employeeBLL EditableEmp=new employeeBLL();
        private void frmEmployees_Load(object sender, EventArgs e)
        {
            dgvEmployee.DataSource = dal.Select();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddEmployee frmAdd = new frmAddEmployee();
            frmAdd.ShowDialog();
        }

        private void frmEmployees_Activated(object sender, EventArgs e)
        {
            dgvEmployee.DataSource = dal.Select();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvEmployee.DataSource = dal.Search(txtSearch.Text);
            if(txtSearch.Text==string.Empty || txtSearch.Text ==" ")
            {
                dgvEmployee.DataSource = dal.Select();
            }
        }

        private void dgvEmployee_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvEmployee.Rows[e.RowIndex].Cells[0].Value==null)
                return;
                        int index=e.RowIndex;
            try
            {
                Point pt = dgvEmployee.PointToClient(Cursor.Position);
                EditableEmp.id = int.Parse(dgvEmployee.Rows[index].Cells[0].Value.ToString());
                cmsEmployeeDGV.Show(dgvEmployee, pt);
            }
            catch (Exception ex)
            {
                return;
            }
            EditableEmp.first_name = dgvEmployee.Rows[index].Cells[1].Value.ToString();
            EditableEmp.last_name= dgvEmployee.Rows[index].Cells[2].Value.ToString();
            EditableEmp.email= dgvEmployee.Rows[index].Cells[3].Value.ToString();
            EditableEmp.contact= dgvEmployee.Rows[index].Cells[4].Value.ToString();
            EditableEmp.job_title_id= int.Parse(dgvEmployee.Rows[index].Cells[5].Value.ToString());
            EditableEmp.department_id = int.Parse(dgvEmployee.Rows[index].Cells[6].Value.ToString());
            EditableEmp.hire_date = DateTime.Parse(dgvEmployee.Rows[index].Cells[7].Value.ToString());
            EditableEmp.photo_path= dgvEmployee.Rows[index].Cells[8].Value.ToString();
            EditableEmp.salary = Decimal.Parse(dgvEmployee.Rows[index].Cells[9].Value.ToString());
            EditableEmp.gender= dgvEmployee.Rows[index].Cells[10].Value.ToString();
            EditableEmp.address= dgvEmployee.Rows[index].Cells[11].Value.ToString();
            EditableEmp.birth_date = DateTime.Parse(dgvEmployee.Rows[index].Cells[12].Value.ToString());

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateEmployee updateEmployee = new frmUpdateEmployee();
            updateEmployee.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isSuccess=dal.DeletebyID(EditableEmp.id);
            if (isSuccess)
            {
                MessageBox.Show("Employee was Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Employee was NOT Deleted Successfully");

            }
        }
    }
}
