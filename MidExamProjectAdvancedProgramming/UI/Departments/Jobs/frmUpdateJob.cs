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
    public partial class frmUpdateJob : Form
    {
        public frmUpdateJob()
        {
            InitializeComponent();
        }
        jobTitleBLL job=new jobTitleBLL();
        jobTitleDAL dal = new jobTitleDAL();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            job.Id=int.Parse(txtJobID.Text);
            job.name=txtName.Text;

            bool isSuccess = dal.Update(job);
            if (isSuccess)
            {
                MessageBox.Show("Job Title Was Updated Successfully!");
            }
            else
            {
                MessageBox.Show("Job Title Was NOT Updated Successfully!");
            }

        }

        private void frmUpdateJob_Load(object sender, EventArgs e)
        {
            txtJobID.Text = frmJobs.EditableTitle.Id.ToString();
            txtName.Text = frmJobs.EditableTitle.name;
        }
    }
}
