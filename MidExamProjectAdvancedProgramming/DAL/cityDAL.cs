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
    internal class cityDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;

        #region Selecting Data from Database
        public DataTable select()
        {
            DataTable dt = new DataTable();
            SqlConnection conn= new SqlConnection(myconnstrng);

            try
            {
                string sql = "SELECT * FROM tbl_city";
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
        #region Adding Cities to Database
        public bool Insert(cityBLL c)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            bool isSuccess = false;
            try
            {
                string sql = "INSERT INTO tbl_city (name, added_date) VALUES (@name, @added_date)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", c.name);
                cmd.Parameters.AddWithValue("@added_date", c.added_date);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    isSuccess = false;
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
        #region Deleting Cities from Database
        public bool Delete(string city)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "DELETE FROM tbl_city WHERE name=@name";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", city);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    isSuccess = false;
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
        #region updating Cities in Database
        public bool Update(cityBLL c)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "UPDATE tbl_city SET name=@name WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", c.name);
                cmd.Parameters.AddWithValue("@id", c.id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
                else
                {
                    isSuccess = false;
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
        #region search cities
        public DataTable Search(string keyW)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select * from tbl_city where id like @keyW or name like @keyW or added_date like @keyW ";
                SqlCommand cmd= new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyW", "%" + keyW + "%");
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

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
        #region select cities names
        public DataTable SelectCityNames()
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "SELECT name FROM tbl_city";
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
        #region Get City ID By City Name
        public int GetCityIDByName(string name)
        {
            int CityID = -1;
            SqlConnection conn=new SqlConnection(myconnstrng);

            try
            {
                string sql = "select id from tbl_city where name=@name";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("name", name);
                conn.Open();
                object reId = cmd.ExecuteScalar();
                if (reId!=null)
                {
                    CityID = int.Parse(reId.ToString());
                }
                else
                {
                    CityID= -1;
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


            return CityID;
        }
        #endregion
        #region Get City Name By ID
        public string GetCityNameByID(int id)
        {
            string name = null;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "select name from tbl_city where id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", id);
                conn.Open();
                object reName= cmd.ExecuteScalar();
                if (reName != null)
                {
                    name = reName.ToString();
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
            return name;
        }
        #endregion
        #region Does the city Exist By Name
        public bool DeosCityExistByName(string cityName)
        {
            bool Exists = false;
            SqlConnection conn= new SqlConnection(myconnstrng);
            try
            {
                string sql = "select id from tbl_city where name=@name";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("name", cityName);
                conn.Open();
                object reName = cmd.ExecuteScalar();
                if (reName != null)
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
    }
}
