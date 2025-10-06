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
    public partial class frmAddProject : Form
    {
        public frmAddProject()
        {
            InitializeComponent();
        }
        ProjectsBLL proj = new ProjectsBLL();
        projectsDAL dal = new projectsDAL();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            proj.name = txtName.Text;
            proj.added_date= DateTime.Now;
            bool isSuccess = dal.insert(proj);
            if (isSuccess)
            {
                MessageBox.Show("Project added Successfully");
            }
            else
            {
                MessageBox.Show("Project was NOT added Successfully");

            }
        }
    }
}
