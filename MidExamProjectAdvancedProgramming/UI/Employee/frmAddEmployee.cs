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
    public partial class frmAddEmployee : Form
    {
        public frmAddEmployee()
        {
            InitializeComponent();
        }

        

        jobTitleBLL jobBLL=new jobTitleBLL();
        jobTitleDAL jobDAL=new jobTitleDAL();
        departmentBLL deptBLL=new departmentBLL();
        departmentDAL deptDAL= new departmentDAL();
        employeeDAL dal=new employeeDAL();
        employeeBLL emp=new employeeBLL();
        string empPicTempPath=null;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void btnSetImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            ofd.FilterIndex = 1;
            ofd.RestoreDirectory= true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                empPicTempPath = ofd.FileName;
                pbxEmployeePic.Load(empPicTempPath);
            }

        }

        private void frmAddEmployee_Load(object sender, EventArgs e)
        {
            cmbDepartment.DataSource = deptDAL.SelectDepartmentsNames();
            cmbDepartment.DisplayMember = "Name";
            cmbJobTitle.DataSource = jobDAL.Select();
            cmbJobTitle.DisplayMember = "Name";
            cmbGender.Text = "Male";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Temp Variables
            bool isSuccess = false;
            int jobTitleTempId = -1;
            int deptTempId = -1;
            int empTempSalary = 90000;
            DateTime empTempBirthDate = DateTime.Now.AddYears(-18);

            emp.first_name=txtFName.Text;
            emp.last_name=txtLName.Text;
            emp.email=txtEmail.Text;
            emp.contact=txtContact.Text;
            if(emp.first_name==string.Empty && emp.last_name == string.Empty && 
                emp.contact==string.Empty && emp.email==string.Empty)
            {
                MessageBox.Show("There are empty field, that are Nessecery!");
                return;
            }
            jobTitleTempId=jobDAL.GetJobIDByName(cmbJobTitle.Text);
            deptTempId = deptDAL.GetDepartmentIdByName(cmbDepartment.Text);
            if (jobTitleTempId != -1 || deptTempId!=-1)
            {
                emp.job_title_id = jobTitleTempId;
                emp.department_id = deptTempId;
                emp.hire_date = DateTime.Now;
                
                
                if (int.TryParse(txtSalary.Text, out empTempSalary))
                {
                    emp.salary= empTempSalary;
                }
                else
                {
                    MessageBox.Show("Please Make Sure the Salary field is Numeric, and Greater than 90000");
                    return;
                }

                if(cmbGender.Text=="Male"||cmbGender.Text=="Female" || cmbGender.Text == "male" || cmbGender.Text == "female")
                {
                    emp.gender=cmbGender.Text;
                }
                else
                {
                    MessageBox.Show("There is no Gender named "+cmbGender.Text);
                    return;
                }
                emp.address = txtAddress.Text;

                if(dtpBirthDate.Value<=empTempBirthDate)
                {
                    emp.birth_date=dtpBirthDate.Value;
                }
                else
                {
                    MessageBox.Show("Minimum age is 18 years");
                    return;
                }
                if (empPicTempPath == null)
                {
                    emp.photo_path = string.Empty;
                }
                else
                {
                    string DestinationFolder = @"C:\EmployeesPics\";
                    if (!Directory.Exists(DestinationFolder))
                    {
                        Directory.CreateDirectory(DestinationFolder);
                    }
                    string newfileName = emp.contact + "_" + emp.first_name + "_" + emp.hire_date.Year + emp.hire_date.Month + emp.hire_date.Day + emp.hire_date.Hour + emp.hire_date.Minute + Path.GetExtension(empPicTempPath); 
                    //string DestinationFile = Path.Combine(DestinationFolder, newfileName);
                    File.Copy(empPicTempPath, newfileName, true);
                    emp.photo_path = newfileName;
                }
                isSuccess =dal.insert(emp);
                if (isSuccess)
                {
                    MessageBox.Show("Employee Added Successfully!");
                }
                else
                {
                    MessageBox.Show("Employee Was NOT Added Successfully!");

                }
                
            }
            else
            {
                MessageBox.Show("Either job title or department does NOT Exsit with such Name!\nYou have to Select from the Lists GIVEN.");
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            pbxEmployeePic.Image= null;
            empPicTempPath = null;
        }
    }
}
