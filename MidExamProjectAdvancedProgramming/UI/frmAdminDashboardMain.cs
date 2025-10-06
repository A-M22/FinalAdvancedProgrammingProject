using MidExamProjectAdvancedProgramming.UI.Departments;
using MidExamProjectAdvancedProgramming.UI.Departments.Jobs;
using MidExamProjectAdvancedProgramming.UI.Employee;
using MidExamProjectAdvancedProgramming.UI.Projects;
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
    public partial class frmAdminDashboardMain : Form
    {
        public frmAdminDashboardMain()
        {
            InitializeComponent();
        }

        private void citysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCities cities = new frmCities();
            cities.ShowDialog();
        }

        private void departmentsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDepartments departments = new frmDepartments();
            departments.ShowDialog();
        }

        private void jopsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmJobs jops = new frmJobs();
            jops.ShowDialog();
        }

        private void employeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployees employees = new frmEmployees();
            employees.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void projectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProjects projects = new frmProjects();
            projects.ShowDialog();
        }
    }
}
