using MidExamProjectAdvancedProgramming.BLL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidExamProjectAdvancedProgramming.DAL
{
    internal class employeeDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;

        #region Select Employees
        public DataTable Select()
        {
            DataTable dt= new DataTable();
            SqlConnection conn= new SqlConnection(myconnstrng);
            try
            {
                string sql = "select * from tbl_employees";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }
        #endregion
        #region Add an Employee
        public bool insert(employeeBLL emp)
        {
            bool isSuccess= false;
            SqlConnection conn=new SqlConnection(myconnstrng);

            try
            {
                string sql = "insert into tbl_employees (first_name, last_name, email, contact," +
                    " job_title_id, department_id, hire_date, photo_path, salary, gender, address, birth_date) values (@first_name, " +
                    "@last_name, @email, @contact, " +
                    "@job_title_id, @department_id, @hire_date, @photo_path, @salary, @gender, @address, @birth_date)";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("first_name",emp.first_name);
                cmd.Parameters.AddWithValue("last_name", emp.last_name);
                cmd.Parameters.AddWithValue("email",emp.email);
                cmd.Parameters.AddWithValue("contact",emp.contact);
                cmd.Parameters.AddWithValue("job_title_id",emp.job_title_id);
                cmd.Parameters.AddWithValue("department_id",emp.department_id);
                cmd.Parameters.AddWithValue("hire_date",emp.hire_date);
                cmd.Parameters.AddWithValue("photo_path",emp.photo_path);
                cmd.Parameters.AddWithValue("salary", emp.salary);
                cmd.Parameters.AddWithValue("gender", emp.gender);
                cmd.Parameters.AddWithValue("address", emp.address);
                cmd.Parameters.AddWithValue("birth_date", emp.birth_date);
                conn.Open();
                int rows=cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion
        #region update an employee
        public bool Update(employeeBLL emp)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "UPDATE tbl_employees SET first_name=@first_name, last_name=@last_name, email=@email, contact=@contact," +
                    " job_title_id=@job_title_id, department_id=@department_id, photo_path=@photo_path, salary=@salary, gender=@gender, address=@address, birth_date=@birth_date " +
                    " WHERE id=@id";

                SqlCommand cmd = new SqlCommand(sql,conn);
                cmd.Parameters.AddWithValue("@first_name", emp.first_name);
                cmd.Parameters.AddWithValue("@last_name", emp.last_name);
                cmd.Parameters.AddWithValue("@email", emp.email);
                cmd.Parameters.AddWithValue("@contact", emp.contact);
                cmd.Parameters.AddWithValue("@job_title_id", emp.job_title_id);
                cmd.Parameters.AddWithValue("@department_id", emp.department_id);
                cmd.Parameters.AddWithValue("@photo_path", emp.photo_path);
                cmd.Parameters.AddWithValue("@salary", emp.salary);
                cmd.Parameters.AddWithValue("@gender", emp.gender);
                cmd.Parameters.AddWithValue("@address", emp.address);
                cmd.Parameters.AddWithValue("@birth_date", emp.birth_date);
                cmd.Parameters.AddWithValue("@id", emp.id);

                conn.Open();
                int rows=cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close(); 
            }


            return isSuccess;
        }

        #endregion
        #region Delete an employee by id
        public bool DeletebyID(int id)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "delete from tbl_employees where id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("id", id);
                conn.Open();

                int rows=cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion
        #region Search employees
        public DataTable Search(string keyW)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select * from tbl_employees where id like @k or first_name like @k or  last_name like @k or  email like @k or  contact like @k or  " +
                    " job_title_id like @k or  department_id like @k or  hire_date like @k or  salary like @k or  address like @k or  birth_date like @k or  gender like @k";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@k","%"+keyW+"%");
                
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                
                conn.Open();

                adapter.Fill(dt);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }
        #endregion
        #region Select Employees IDs Names and contacts 
        public DataTable SelectEmployeesNames()
        {
            DataTable dt=new DataTable();
            SqlConnection conn=new SqlConnection(myconnstrng);

            try
            {
                string sql = "select id, first_name, last_name, contact from tbl_employees";

                SqlCommand cmd=new SqlCommand(sql,conn);
                SqlDataAdapter adapter =new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }
        #endregion


    }
}
