using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class Session_Info
    {
        private static string _Session_Password;
        private static string _Session_Username;
        private static string _Authority;
        public static string Session_Username
        {
            get => _Session_Username;
        }
        public static string Authority
        {
            get => _Authority;
        }
        public static bool SetSession(string username, string password, string Authority = "Receptionist")
        {
            _Session_Username = username;
            _Session_Password = password;
            _Authority = Authority;
            if (SetSessionToDB())
                return true;

            return false;
        }
        public static object[] getSession()
        {
            object [] ob = getSessionFromDB();
            if(ob[0] != null)
            {
            _Session_Username = ob[0].ToString();
            _Session_Password = ob[1].ToString();
            _Authority = ob[2].ToString();
            }
            return ob;
        }
        public static bool clearSession()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qrydelete = "delete from SESSION;";
                SqlCommand cmddelete = new SqlCommand(qrydelete, conn);
                int count = cmddelete.ExecuteNonQuery();

                if (count == 0)
                    throw new Exception("Failed to clear Session Data");

                _Session_Username = null;
                _Session_Password = null;
                _Authority = null;
                conn.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        private static object[] getSessionFromDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qry = "select * from SESSION;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                int count1 = da.Fill(dt);
                if (count1 == 0)
                    throw new Exception("Failed to get Session Data");
                int count = dt.Columns.Count;
                if (count == 0)
                    throw new Exception(" ");
                object[] ob = new object[count];
                for (int i = 0; i < count; i++)
                    ob[i] = dt.Rows[0][i];

                conn.Close();
                return ob;
            }
            catch (Exception ex)
            {
                conn.Close();
                object[] nulll = { null };
                return nulll;
            }
        }
        private static bool SetSessionToDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qrydelete = "delete from SESSION;";
                SqlCommand cmddelete = new SqlCommand(qrydelete, conn);
                cmddelete.ExecuteNonQuery();

                string qry = "insert into SESSION (Session_Username,Session_Pass,Authority) values (@sessionUsr,@sessionPass,@authority);";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("sessionUsr", _Session_Username);
                cmd.Parameters.AddWithValue("sessionPass", _Session_Password);
                cmd.Parameters.AddWithValue("authority", _Authority);
                int count = cmd.ExecuteNonQuery();

                if (count == 0)
                    throw new Exception("Failed to set Session Data");

                conn.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static bool IsSessionContinue()
        {
            if(getSession()[0] == null)
            {
                return false;
            }
            return true;
        }
    }
}