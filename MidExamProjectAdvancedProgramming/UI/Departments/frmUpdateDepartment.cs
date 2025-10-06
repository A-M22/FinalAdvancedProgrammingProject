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
    public partial class frmUpdateDepartment : Form
    {
        public frmUpdateDepartment()
        {
            InitializeComponent();
        }
        departmentDAL dal = new departmentDAL();
        departmentBLL dept = new departmentBLL();
        cityDAL Cdal= new cityDAL();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateDepartment_Load(object sender, EventArgs e)
        {
            txtDepartmentID.Text = frmDepartments.EditableDept.id.ToString();
            txtName.Text=frmDepartments.EditableDept.name.ToString();
            cmbCities.Items.Clear();
            cityDAL cdal=new cityDAL();
            cmbCities.DataSource = cdal.SelectCityNames();
            cmbCities.DisplayMember = "Name";
            cmbCities.Text = cdal.GetCityNameByID(frmDepartments.EditableCityID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dept.id=int.Parse(txtDepartmentID.Text);
            dept.name = txtName.Text;
            string selectedCity = cmbCities.Text.Trim();
            bool DoesCityExists=Cdal.DeosCityExistByName(selectedCity);
            if (DoesCityExists)
            {
                dept.city_id = Cdal.GetCityIDByName(selectedCity);
                bool isSuccess = dal.Update(dept);
                if (isSuccess)
                {
                    MessageBox.Show("Department updated Successfully");
                }
                else
                {
                    MessageBox.Show("Department Was Not updated Successfully");
                }
            }
            else
            {
                MessageBox.Show("No city with such name");
            }
        }
    }
}
