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

namespace MidExamProjectAdvancedProgramming.UI.Departments.Jobs
{
    public partial class frmAddJob : Form
    {
        public frmAddJob()
        {
            InitializeComponent();
        }
        jobTitleBLL job =new jobTitleBLL();
        jobTitleDAL dal = new jobTitleDAL();
        private void btnSave_Click(object sender, EventArgs e)
        {
            job.name=txtName.Text;
            bool isSuccess=dal.Insert(job.name);
            if(isSuccess)
            {
                MessageBox.Show("New job is successfull added!");
            }
            else
            {
                MessageBox.Show("New job is NOT successfull added!");

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
