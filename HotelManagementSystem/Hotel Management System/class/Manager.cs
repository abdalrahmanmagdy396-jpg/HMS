using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class Manager : Person
    {
        private int _ManagerID;
        private double _MSalary;
        private string _MUsername;
        private string _MPassword;
        private string MUsername
        {
            get => _MUsername;
            set
            {
                _MUsername = value;
            }
        }
        private string MPassword
        {
            get => _MPassword;
            set
            {
                _MPassword = value;
            }
        }
        private int ManagerID
        {
            get => _ManagerID;
            set
            {
                _ManagerID = value;
            }
        }
        private double MSalary
        {
            get => _MSalary;
            set
            {
                _MSalary = value;
            }
        }
        //
        protected Manager() { }
        public Manager(object[] OData)
        {
            try
            {
                ManagerID = Convert.ToInt32(OData[0]);
                FullName = Convert.ToString(OData[1]);
                Age = Convert.ToInt32(OData[2]);
                Phone = Convert.ToString(OData[3]);
                Address = Convert.ToString(OData[4]);
                MSalary = Convert.ToDouble(OData[5]);
                MUsername = Convert.ToString(OData[6]);
                MPassword = Convert.ToString(OData[7]);
                if (!AddManagerToDB())
                {
                    throw new Exception("Failed to Add The Manager..");
                }
                if (!giveAuthenticationAccess())
                {
                    throw new Exception("Failed to giveAuthenticationAccess..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public Manager(int id, string flnm, int age, string phone, string address, double salary, string usr, string pass)
        {
            try
            {
                ManagerID = id;
                FullName = flnm;
                Age = age;
                Phone = phone;
                Address = address;
                MSalary = salary;
                MUsername = usr;
                MPassword = pass;

                if (!AddManagerToDB())
                {
                    throw new Exception("Failed to Add The Manager..");
                }
                if (!giveAuthenticationAccess())
                {
                    throw new Exception("Failed to giveAuthenticationAccess..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }

        //abstartc imlementation
        protected virtual bool AddManagerToDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "insert into Manager_Table (ManagerID_,FullName_,Age_,Phone_,Address_,Salary_,MUsername_,MPassword_) values (@id,@fullname,@age,@phone,@address,@salary,@user,@pass);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", ManagerID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("age", Age);
                cmd.Parameters.AddWithValue("phone", Phone);
                cmd.Parameters.AddWithValue("address", Address);
                cmd.Parameters.AddWithValue("salary", MSalary);
                cmd.Parameters.AddWithValue("user", MUsername);
                cmd.Parameters.AddWithValue("pass", MPassword);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to add new Manager");
                }
                else
                {
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }

        //getEmployee
        protected virtual object[] GetManagerFromDB(int id)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("the Manager is not found");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM Manager_Table WHERE ManagerID_ = @id;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                int count = dt.Columns.Count;
                object[] OData = new object[count];
                for (int i = 0; i < count; i++)
                    OData[i] = dt.Rows[0][i];

                conn.Close();
                return OData;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                object[] nulll = { null };
                return nulll;
            }
        }
        protected virtual object[] GetManagerFromDB(string flnm)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist(flnm) == false)
                    throw new Exception("the Manager is not found");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM Manager_Table WHERE FullName_ = @flnm;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("flnm", flnm);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                int count = dt.Columns.Count;
                object[] OData = new object[count + 1];
                for (int i = 0; i < count; i++)
                    OData[i] = dt.Rows[0][i];

                conn.Close();
                return OData;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                object[] nulll = { null };
                return nulll;
            }
        }

        public static object[] getManagerFromDB(int id)
        {
            return (new Manager().GetManagerFromDB(id));
        }
        public static object[] getManagerFromDB(string flnam)
        {
            return (new Manager().GetManagerFromDB(flnam));
        }
        //
        protected virtual bool UpdateManagerData(int id, object[] OData)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("Manager is not exist");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qry = "UPDATE Manager_Table SET FullName_ = @value0, Age_ = @value1 , Phone_ = @value2 , Address_ = @value3 , Salary_ = @value4 , MUsername_ = @value5 , MPassword_ = @value6  WHERE ManagerID_ = @id;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("value0", OData[0]);
                cmd.Parameters.AddWithValue("value1", OData[1]);
                cmd.Parameters.AddWithValue("value2", OData[2]);
                cmd.Parameters.AddWithValue("value3", OData[3]);
                cmd.Parameters.AddWithValue("value4", OData[4]);
                cmd.Parameters.AddWithValue("value5", OData[5]);
                cmd.Parameters.AddWithValue("value6", OData[6]);
                cmd.Parameters.AddWithValue("id", id);
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows == 0)
                {
                    throw new Exception("failed to update ..");
                }
                else
                {
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static bool updateManagerData(int id, object[] OData)
        {
            return (new Manager().UpdateManagerData(id, OData));
        }
        //

        public static bool DeleteManagerFromDB(int emID)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist("", emID) == false)
                {
                    throw new Exception("Manager is not found..");
                }
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "DELETE FROM Manager_Table WHERE ManagerID_ = @id;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", emID);
                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Falied To Delete the manager..");
                }
                else
                {
                    conn.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static bool isExist(string fullname, int id = 0)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (id <= 0 && fullname != "")
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM Manager_Table WHERE FullName_ = @flnm;";

                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("flnm", fullname);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        conn.Close();
                        return true;
                    }
                    else
                    {
                        throw new Exception("Manager is not Found");
                    }
                }
                else if (id > 0)
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM Manager_Table WHERE ManagerID_ = @id;";

                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("id", id);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        conn.Close();
                        return true;
                    }
                    else
                    {
                        throw new Exception("Manager is not Found");
                    }
                }
                else
                    throw new Exception("Manager is not Found");
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static DataTable getManagerDataAsTable()
        {
            try
            {
                HMSDBDataSetTableAdapters.Manager_TableTableAdapter em = new HMSDBDataSetTableAdapters.Manager_TableTableAdapter();
                return em.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getManagerDataAsTableByMID(string ManagerID)
        {
            try
            {
                HMSDBDataSetTableAdapters.Manager_TableTableAdapter em = new HMSDBDataSetTableAdapters.Manager_TableTableAdapter();
                return em.GetDataByManagerID(int.Parse(ManagerID));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getManagerDataAsTableByMFName(string ManagerFName)
        {
            try
            {
                HMSDBDataSetTableAdapters.Manager_TableTableAdapter em = new HMSDBDataSetTableAdapters.Manager_TableTableAdapter();
                return em.GetDataByManagerFName(ManagerFName);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static int updateManagerDataByMID(string fullname,string age,string phone,string address,string salary,string user,string pass,string ManagerID)
        {
            try
            {
                HMSDBDataSetTableAdapters.Manager_TableTableAdapter em = new HMSDBDataSetTableAdapters.Manager_TableTableAdapter();
                return em.UpdateManagerDataByManagerID(fullname,int.Parse( age) ,phone,address , float.Parse( salary) ,user, pass,int.Parse(ManagerID));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
        private bool giveAuthenticationAccess()
        {
            new Login(MUsername, MPassword, "Manager");
            if (Convert.ToBoolean(Login.IsAdmin(MUsername)[0]))
                return true;
            else
                return false;
        }

    }
}