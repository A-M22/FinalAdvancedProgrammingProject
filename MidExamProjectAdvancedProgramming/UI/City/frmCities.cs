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
    public partial class frmCities : Form
    {
        public frmCities()
        {
            InitializeComponent();
        }
        cityBLL city = new cityBLL();
        cityDAL citydal = new cityDAL();
        static public cityBLL editableCity = new cityBLL();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddCity frm = new frmAddCity();
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCities_Load(object sender, EventArgs e)
        {
            dgvCities.DataSource = citydal.select();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = citydal.Search(txtSearch.Text);
            dgvCities.DataSource = dt;
            if (txtSearch.Text==string.Empty)
            {
                dgvCities.DataSource = citydal.select();
            }
        }

       

        private void dgvCities_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Point pt = dgvCities.PointToClient(Cursor.Position);
            cmsCitiesDGV.Show(dgvCities,pt);
            int rowIndex = e.RowIndex;
            editableCity.id = Convert.ToInt32(dgvCities.Rows[rowIndex].Cells[0].Value.ToString());
            editableCity.name = dgvCities.Rows[rowIndex].Cells[1].Value.ToString();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateCity frm = new frmUpdateCity();
            frm.Show();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isSuccess = citydal.Delete(editableCity.name);
            if (isSuccess == true)
            {
                MessageBox.Show("City Deleted Successfully");
                dgvCities.DataSource = citydal.select();
            }
            else
            {
                MessageBox.Show("Failed to Delete City");
            }

        }

        private void frmCities_Activated(object sender, EventArgs e)
        {
            dgvCities.DataSource = citydal.select();
        }
    }
}
