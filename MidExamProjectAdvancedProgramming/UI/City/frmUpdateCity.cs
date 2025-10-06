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

namespace MidExamProjectAdvancedProgramming.UI
{
    public partial class frmUpdateCity : Form
    {
        public frmUpdateCity()
        {
            InitializeComponent();
        }

        cityBLL city = new cityBLL();
        cityDAL dal = new cityDAL();

        private void frmUpdateCity_Load(object sender, EventArgs e)
        {
            txtCityID.Text = frmCities.editableCity.id.ToString();
            txtName.Text = frmCities.editableCity.name;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            city.id = int.Parse(txtCityID.Text);
            city.name = txtName.Text;
            bool isSuccess = dal.Update(city);
            if (isSuccess == true)
            {
                MessageBox.Show("City Updated Successfully");
            }
            else
            {
                MessageBox.Show("Failed to Update City");
            }
        }
    }
}
