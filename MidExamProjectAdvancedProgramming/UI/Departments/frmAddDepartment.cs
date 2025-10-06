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
    public partial class frmAddDepartment : Form
    {
        public frmAddDepartment()
        {
            InitializeComponent();
        }
        cityDAL cdal= new cityDAL();
        departmentBLL dept= new departmentBLL();
        departmentDAL dal= new departmentDAL();

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddDepartment_Load(object sender, EventArgs e)
        {
            cmbCities.DataSource = cdal.select();
            cmbCities.DisplayMember = "name";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dept.name = txtName.Text;
            dept.added_date = DateTime.Now;
            string selectedCity = cmbCities.Text.Trim();
            dept.city_id = cdal.GetCityIDByName(selectedCity);
            if(dept.city_id != -1)
            {
                bool isSeuccess=dal.Insert(dept);
                if(isSeuccess)
                    MessageBox.Show("New department added successfully!");
                else
                    MessageBox.Show("New department Was NOT added successfully!");
            }
            else
            {
                MessageBox.Show("No city was found with such name!");
            }


        }
    }
}
