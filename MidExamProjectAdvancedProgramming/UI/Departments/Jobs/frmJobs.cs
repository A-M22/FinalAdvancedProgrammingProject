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
    public partial class frmJobs : Form
    {
        public frmJobs()
        {
            InitializeComponent();
        }
        jobTitleBLL title=new jobTitleBLL();
        jobTitleDAL dal=new jobTitleDAL();
        static public jobTitleBLL EditableTitle = new jobTitleBLL();



        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmJobs_Load(object sender, EventArgs e)
        {
            dgvTitles.DataSource = dal.Select();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvTitles.DataSource=dal.Search(txtSearch.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddJob formJob = new frmAddJob();
            formJob.ShowDialog();
        }

        private void frmJobs_Activated(object sender, EventArgs e)
        {
            dgvTitles.DataSource=dal.Select();
        }

        private void dgvTitles_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            cmsJobsDGV.Show(dgvTitles,new Point(e.X, e.Y));
            int RowIndex = e.RowIndex;

            EditableTitle.Id = int.Parse(dgvTitles.Rows[RowIndex].Cells[0].Value.ToString());
            EditableTitle.name= dgvTitles.Rows[RowIndex].Cells[1].Value.ToString();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateJob update= new frmUpdateJob();
            update.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isSuccess=dal.Delete(EditableTitle.Id);
            if (isSuccess)
            {
                MessageBox.Show("Job title was deleted successfully!");
            }
            else
            {
                MessageBox.Show("Job title was NOT deleted successfully!");
            }
        }
    }
}
