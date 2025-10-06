using MidExamProjectAdvancedProgramming.BLL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidExamProjectAdvancedProgramming.DAL
{
    internal class projectsDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;

        #region select all projects
        public DataTable Select()
        {
            SqlConnection conn=new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                string sql = "select * from tbl_projects";
                SqlCommand cmd= new SqlCommand(sql, conn);
                SqlDataAdapter adapter= new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { conn.Close(); }
            return dt;
        }

        #endregion
        #region insert projects to the database
        public bool insert(ProjectsBLL proj)
        {
            bool isSuccess = false;
            SqlConnection conn= new SqlConnection(myconnstrng);

            try
            {
                string sql = "insert into tbl_projects (name,added_date) values(@name,@added_date)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("name", proj.name);
                cmd.Parameters.AddWithValue("added_date", proj.added_date);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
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
        #region update projects
        public bool Update(ProjectsBLL proj)
        {
            bool isSuccess = false;
            SqlConnection conn=new SqlConnection(myconnstrng);
            try
            {
                string sql = "update tbl_projects set name=@name where id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("name", proj.name);
                cmd.Parameters.AddWithValue("id",proj.id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    isSuccess = true;
                }
            }
            catch(Exception ex)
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
        #region Select projects Names
        public DataTable SelectProjName()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "select id, name from tbl_projects";
                SqlCommand cmd=new SqlCommand(sql, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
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
        #region Does project exists by id
        public bool DoesProjectExist(int id)
        {
            bool Exists = false;
            SqlConnection conn=new SqlConnection(myconnstrng);

            try
            {
                string sql = "select id from tbl_projects where id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", id);
                conn.Open();
                object reId= cmd.ExecuteScalar();
                if (reId != null)
                {
                    Exists = true;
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

            return Exists;
        }

        #endregion
        #region Search By key Word
        public DataTable Search(string keyW)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "select * from tbl_projects where id like @k or name like @k or added_date like @k";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@k", "%" + keyW + "%");
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
                   
            }
            catch(Exception ex)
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
        #region delete project
        public bool DeleteProject(int id)
        {
            bool isSuccess = false;
            SqlConnection conn =new SqlConnection(myconnstrng);

            try
            {
                string sql = "delete from tbl_projects where id=@id";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                int a = cmd.ExecuteNonQuery();
                if (a >0)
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

        //depts
        #region select Departments that are involved with the projects
        public DataTable SelectDeptsInWithTheProject(int id)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "select d.id, d.name from tbl_project_departments p, tbl_departments d " +
                    " where d.id=p.department_id and p.project_id = @id";
                SqlCommand cmd= new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id",id);
                SqlDataAdapter adapter= new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { conn.Close(); }

            return dt;
        }

        #endregion
        #region Add Department to Project
        public bool AddDeptToProject(int pId,int dId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "insert into tbl_project_departments(project_id,department_id) values(@pId,@dId) ";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("pId", pId);
                cmd.Parameters.AddWithValue("dId", dId);
                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    isSuccess = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion
        #region delete department from project
        public bool DeleteDeptFromProj(int dId,int pId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "delete from tbl_project_departments where department_id=@dId and project_id=@pId";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@dId", dId);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                { 
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
            finally { conn.Close(); }

            return isSuccess;
        }
        #endregion
        #region does department exist in project
        public bool DoesDeptExistInProj(int dId,int pId)
        {
            SqlConnection conn=new SqlConnection(myconnstrng);

            try
            {
                string sql = "select 1 from tbl_project_departments where department_id=@dId and project_id=@pId";
                SqlCommand cmd= new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@dId", dId);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;

            }
            catch(Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
            finally{ conn.Close(); }
            return false;
        }
        #endregion
        #region delete all dept in a proj
        public bool DeleteAllDeptsInProj(int pId)
        {
            bool isSuccess = false;
            SqlConnection conn= new SqlConnection(myconnstrng);
            try
            {
                string sql = "delete from tbl_project_departments where project_id=@pId";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion

        //employees
        #region select emp for projects
        public DataTable SelectEmpIFLCByDeptId(int dId)
        {
            DataTable dt= new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select id,first_name,last_name,contact,email from tbl_employees " +
                    " where department_id=@dId";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("dId", dId);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);

            }
            catch(Exception ex)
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
        #region search employee for projects
        public DataTable SearchEmpToAddToProject(int dId,string keW)
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select id,first_name,last_name,contact,email from tbl_employees " +
                    " where department_id=@dId and ( first_name like @k or last_name like @k or contact like @k or id like @k )";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("dId", dId);
                cmd.Parameters.AddWithValue("@k", "%" + keW + "%");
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
        #region insert employee id with project id to tbl_employee_projects
        public bool AddEmployeeToProject(int eId,int pId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "insert into tbl_employee_projects (employee_id,project_id) " +
                    " values (@eId,@pId)";
                SqlCommand cmd= new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@eId", eId);
                cmd.Parameters.AddWithValue("@pId", pId);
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
        #region select employee within the same project
        public DataTable SelectEmployeesWithinTheSameProj(int pId)
        {
            DataTable dt=new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);

            try
            {
                string sql = "select e.id, e.first_name, e.last_name, e.contact, e.email from " +
                    " tbl_employees e, tbl_employee_projects p " +
                    " Where p.employee_id=e.id and p.project_id=@pId ";

                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);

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
        #region select employees Within the same proj and dept
        public DataTable SelectEmployeeWithinProjAndDept(int pId, int dId)
        {
            SqlConnection conn=new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                string sql = "select e.id, e.first_name, e.last_name, e.contact, e.email from " +
                    " tbl_employees e, tbl_employee_projects p " +
                    " Where p.employee_id=e.id and p.project_id=@pId and e.department_id=@dId;";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@dId", dId);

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
        #region delete emps within the same proj
        public bool DeleteEmpWithinTheSameProj(int pId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "delete from tbl_employee_projects where project_id=@pId";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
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
        #region Do Employees Exist in exast Project
        public bool DoEmpsExistInProjOnly(int pId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select 1 from tbl_employee_projects where project_id=@pId";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);

                conn.Open();
                object v= cmd.ExecuteScalar();
                if (v != null)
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
        #region DeleteEmpWithinProjAndDept
        public bool DeleteEmpWithinProjAndDept(int pId, int dId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "DELETE empp "+
                             " FROM tbl_employee_projects empp "
                            +" JOIN tbl_employees e ON empp.employee_id = e.id "
                            +" WHERE empp.project_id = @pId "
                            +" AND e.department_id = @dId ";
                
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@dId", dId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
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
        #region Do Emps Exist in this Exact project and department
        public bool DoEmpExistInProjAndDept(int pId, int dId)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "SELECT 1 " +
                             "FROM tbl_employee_projects empp " +
                             "JOIN tbl_employees e ON empp.employee_id = e.id " +
                             "WHERE empp.project_id = @pId " +
                             "AND e.department_id = @dId";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@dId", dId);

                conn.Open();

                SqlDataReader reader=cmd.ExecuteReader();
                isSuccess=reader.HasRows;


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
        #region Delete Specific Emp from project
        public bool DeleteSpecificEmpFromProject(int eId,int pId)
        {
            bool isSuccess = false;
            SqlConnection conn=new SqlConnection(myconnstrng);
            try
            {
                string sql = "delete tbl_employee_projects where employee_id=@eId and project_id=@pId";
                SqlCommand cmd=new SqlCommand(sql,conn);
                cmd.Parameters.AddWithValue("@pId", pId);
                cmd.Parameters.AddWithValue("@eId", eId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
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
        #region Search Emps In project Only
        public DataTable SearchEmpsInProj(int pId, string keW)
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select e.id,e.first_name,e.last_name,e.contact,e.email " +
                    " from tbl_employees e join tbl_employee_projects p on e.id=p.employee_id " +
                    " where p.project_id=@pId and ( first_name like @k or last_name like @k or contact like @k or id like @k )";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("pId", pId);
                cmd.Parameters.AddWithValue("@k", "%" + keW + "%");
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
        #region Search Emps in Project and department
        public DataTable SearchEmpsInProjAndDept(int pId, string keW, int dId)
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select e.id,e.first_name,e.last_name,e.contact,e.email " +
                    " from tbl_employees e join tbl_employee_projects p on e.id=p.employee_id " +
                    " where e.department_id=@dId and p.project_id=@pId and ( first_name like @k or last_name like @k or contact like @k or id like @k )";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("pId", pId);
                cmd.Parameters.AddWithValue("@k", "%" + keW + "%");
                cmd.Parameters.AddWithValue("@dId", dId);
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

    }
}
