using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class owner : Person
    {
        private string _UserName;
        private string _Password;
        protected string UserName
        {
            private get => _UserName;
            set
            {
                _UserName = value;
            }
        }
        protected string Password
        {
            private get => _Password;
            set
            {
                _Password = value;
            }
        }
        protected owner() { }
        public static bool UpdateOwnerData(object[] OData)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qry = "UPDATE owner SET OFullName = @value0, OAge = @value1, OPhone = @value2 , OAddress = @value3 , OUserName = @value4 , OPassword = @value5 ";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("value0", OData[0]);
                cmd.Parameters.AddWithValue("value1", OData[1]);
                cmd.Parameters.AddWithValue("value2", OData[2]);
                cmd.Parameters.AddWithValue("value3", OData[3]);
                cmd.Parameters.AddWithValue("value4", OData[4]);
                cmd.Parameters.AddWithValue("value5", OData[5]);

                int count = cmd.ExecuteNonQuery();
                if (count == 0)
                {
                    throw new Exception("Failed to Update..");
                }
                else
                {
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        private static bool FirstLogin()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "select count(*) from owner";
                SqlCommand cmd = new SqlCommand(qry, conn);
                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }

        }
        public static bool LoginAsOwner(string username, string password)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (FirstLogin())
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    string qry = "insert into owner (OUserName , OPassword) values (@usr ,  @pass)";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("usr", username);
                    cmd.Parameters.AddWithValue("pass", password);
                    int count = cmd.ExecuteNonQuery();
                    if (count == 0)
                        throw new Exception("Failed insert");
                    else
                    {
                        MessageBox.Show("successful Configuration.. ");
                        conn.Close();
                        return true;
                    }
                }
                else
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    string qry = "select * from owner";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    string usernameFromDB = dt.Rows[0]["OUserName"].ToString();
                    string passFromDB = dt.Rows[0]["OPassword"].ToString();

                    if (username == usernameFromDB && password == passFromDB)
                    {
                        conn.Close();
                        Session_Info.SetSession(username, password, "Owner");
                        return true;
                    }
                    else
                    {
                        throw new Exception("Failed Authentication !!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static bool IsSuccessAuthentication(string username, string password)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "select count(*) from owner where OUserName = @usr AND OPassword = @pass";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("usr", username);
                cmd.Parameters.AddWithValue("pass", password);

                int count = (int)cmd.ExecuteScalar();
                if (count == 0)
                    return false;
                else
                    return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
    }
}