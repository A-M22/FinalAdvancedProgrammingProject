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
    public partial class frmAddCity : Form
    {
        public frmAddCity()
        {
            InitializeComponent();
        }
        cityBLL city = new cityBLL();
        cityDAL dal = new cityDAL();

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            city.name = txtName.Text;
            city.added_date = DateTime.Now;
            bool isSuccess = dal.Insert(city);
            if (isSuccess == true)
            {
                MessageBox.Show("New City Added Successfully");
            }
            else
            {
                MessageBox.Show("Failed to Add New City");
            }

        }
    }
}
