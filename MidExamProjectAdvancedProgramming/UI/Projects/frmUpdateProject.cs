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
    public partial class frmUpdateProject : Form
    {
        public frmUpdateProject()
        {
            InitializeComponent();
        }
        ProjectsBLL proj=new ProjectsBLL();
        projectsDAL dal=new projectsDAL();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateProject_Load(object sender, EventArgs e)
        {
            txtProjectID.Text = frmProjects.EditableProj.id.ToString();
            txtName.Text= frmProjects.EditableProj.name.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isSuccess = false;
            proj.id = int.Parse(txtProjectID.Text);
            proj.name = txtName.Text;
            isSuccess =dal.Update(proj);
            if (isSuccess)
            {
                MessageBox.Show("Project updated Successfully");
            }
            else
            {
                MessageBox.Show("Project was not updated Successfully");
            }
        }
    }
}
