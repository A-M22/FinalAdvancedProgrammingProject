using MidExamProjectAdvancedProgramming.BLL;
using MidExamProjectAdvancedProgramming.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidExamProjectAdvancedProgramming.UI.Employee
{
    public partial class frmUpdateEmployee : Form
    {
        public frmUpdateEmployee()
        {
            InitializeComponent();
        }
        jobTitleBLL jobBLL = new jobTitleBLL();
        jobTitleDAL jobDAL = new jobTitleDAL();
        departmentBLL deptBLL= new departmentBLL();
        departmentDAL deptDAL = new departmentDAL();
        employeeBLL emp=new employeeBLL();
        employeeDAL dal=new employeeDAL();
        employeeBLL TEmp = frmEmployees.EditableEmp;
        string empPicTempPath = null;
        private void frmUpdateEmployee_Load(object sender, EventArgs e)
        {
            cmbJobTitle.DataSource = jobDAL.Select();
            cmbJobTitle.DisplayMember = "Name";
            cmbDepartment.DataSource = deptDAL.SelectDepartmentsNames();
            cmbDepartment.DisplayMember = "Name";

            txtEmployeeID.Text = TEmp.id.ToString();
            txtFName.Text = TEmp.first_name;
            txtLName.Text = TEmp.last_name;
            txtContact.Text = TEmp.contact;
            txtEmail.Text = TEmp.email;
            cmbGender.Text = TEmp.gender.Trim();
            dtpBirthDate.Value = TEmp.birth_date;
            txtSalary.Text = TEmp.salary.ToString().Trim();
            cmbDepartment.Text = deptDAL.GetDeptNameById(TEmp.department_id);
            cmbJobTitle.Text = jobDAL.GetJobNameByID(TEmp.job_title_id);
            txtAddress.Text = TEmp.address;
            if (!string.IsNullOrEmpty(TEmp.photo_path))
            { 
                pbxEmployeePic.Load(TEmp.photo_path);
                empPicTempPath = TEmp.photo_path;
            }
            else
            {

            }


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isSuccess = false;
            int jobTempID = -1;
            int deptTempId = -1;
            DateTime empTempBirthDate = DateTime.Now.AddYears(-18);

            emp.id=TEmp.id;
            emp.hire_date=TEmp.hire_date;
            if (string.IsNullOrEmpty(txtEmployeeID.Text))
            {
                MessageBox.Show("there is no id, update form will close.");
                this.Close();
            }
            emp.first_name=txtFName.Text;
            emp.last_name=txtLName.Text;
            emp.contact=txtContact.Text;
            emp.address=txtAddress.Text;
            emp.email=txtEmail.Text;


            if (cmbGender.Text == "Male" || cmbGender.Text == "Female" || cmbGender.Text == "male" || cmbGender.Text == "female")
            {
                emp.gender = cmbGender.Text;
            }
            else
            {
                MessageBox.Show("There is no Gender named " + cmbGender.Text);
                return;
            }
            //check if there are empty fields
            if (emp.first_name == string.Empty || emp.last_name == string.Empty
                || emp.contact == string.Empty || emp.address == string.Empty)
            {
                return;
            }
            emp.birth_date = dtpBirthDate.Value;
            jobTempID = jobDAL.GetJobIDByName(cmbJobTitle.Text);
            deptTempId = deptDAL.GetDepartmentIdByName(cmbDepartment.Text);
            if (jobTempID != -1 || deptTempId != -1)
            {
                emp.job_title_id= jobTempID;
                emp.department_id= deptTempId;

                if (decimal.TryParse(txtSalary.Text, out var salary))
                {
                    emp.salary= salary;

                }
                else
                {
                    MessageBox.Show("Please Make Sure the Salary field is Numeric, and Greater than 90000");
                    return;
                }

                if(string.IsNullOrEmpty(empPicTempPath))
                {
                    emp.photo_path=string.Empty;
                }
                else
                {
                    string DestinationFolder = @"C:\EmployeesPics\";
                    if(!Directory.Exists(DestinationFolder))
                    {
                        Directory.CreateDirectory(DestinationFolder);
                    }
                    string newfileName= emp.contact + "_" + emp.first_name + "_" +
                        emp.hire_date.Year + emp.hire_date.Month + emp.hire_date.Day +
                        emp.hire_date.Hour + emp.hire_date.Minute + Path.GetExtension(empPicTempPath);
                    if(!File.Exists(newfileName))
                        File.Copy(empPicTempPath,newfileName,true);
                    emp.photo_path= newfileName;

                }
                isSuccess = dal.Update(emp);
                if(isSuccess)
                {
                    MessageBox.Show("Employee was updated successfully");
                    return;
                }
                else
                {
                    MessageBox.Show("Employee was not updated successfully");
                }
            }
            else
            {
                MessageBox.Show("Either job title or department does NOT Exsit with such Name!\nYou have to Select from the Lists GIVEN.");

            }

        }

        private void btnSetImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            ofd.FilterIndex = 1;
            ofd.RestoreDirectory = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                empPicTempPath = ofd.FileName;
                pbxEmployeePic.Load(empPicTempPath);
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            pbxEmployeePic.Image = null;
            empPicTempPath=null;
        }
    }
}
