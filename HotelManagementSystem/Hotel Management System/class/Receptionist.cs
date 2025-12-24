using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class Receptionist : Employee
    {
        private string _username;
        private string _password;
        protected Receptionist() { }
        public Receptionist(object[] OData) : base(OData)
        {
            try
            {
                Username = OData[7].ToString();
                Password = OData[8].ToString();

                if (!this.AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Receptionist..");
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
        public Receptionist(int id, string flnm, int age, string phone, string address, double salary, int departID, string usr, string pass) : base(id, flnm, age, phone, address, salary, departID)
        {
            Username = usr;
            Password = pass;
            try
            {
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Receptionist..");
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

        private string Password
        {
            get => _password;
            set
            {
                _password = value;
            }
        }
        private string Username
        {
            get => _username;
            set
            {
                _username = value;
            }
        }

        //virtual imlementation
        protected override bool AddEmployeeToDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "insert into Receptionist_Table (Receptionist_ID,Receptionist_FullName,Receptionist_Age,Receptionist_Phone,Receptionist_Address,Receptionist_Salary,Receptionist_Username,Receptionist_Password) values (@id,@fullname,@age,@phone,@address,@salary,@user,@pass);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", Employee_ID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("age", Age);
                cmd.Parameters.AddWithValue("phone", Phone);
                cmd.Parameters.AddWithValue("address", Address);
                cmd.Parameters.AddWithValue("salary", Employee_Salary);
                cmd.Parameters.AddWithValue("user", Username);
                cmd.Parameters.AddWithValue("pass", Password);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Query Failed");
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
        protected override DataTable GetEmployeeFromDB()
        {
            try
            {
                HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter();
                return hs.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        protected override DataTable GetEmployeeFromDB(int id)
        {
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter();
                return hs.GetDataByID(id);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        protected override DataTable GetEmployeeFromDB(string flnm)
        {
            try
            {
                if (isExist(flnm) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter();
                return hs.GetDataByFName(flnm);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }

        public static new DataTable getEmployeeFromDB() => new Receptionist().GetEmployeeFromDB();
        public static new DataTable getEmployeeFromDB(int id) => new Receptionist().GetEmployeeFromDB(id);
        public new static DataTable getEmployeeFromDB(string flnm) => new Receptionist().GetEmployeeFromDB(flnm);
        //

        protected override bool UpdateEmployeeFullname(int id, string new_Fullname)
        {
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateRecepFN(new_Fullname, id)))
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return false;
            }
        }
        public static new bool updateEmployeeFullname(int id, string new_Fullname) => new Receptionist().UpdateEmployeeFullname(id, new_Fullname);
        public static bool updateEmployeeData(int id, object[] Odata)
        {
            try
            {
                string fullname = Odata[0].ToString();
                int age = int.Parse(Odata[1].ToString());
                string phone = Odata[2].ToString();
                string addr = Odata[3].ToString();
                float salary = float.Parse(Odata[4].ToString());
                string user = Odata[5].ToString();
                string pass = Odata[6].ToString();
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Receptionist_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateRecepDataByID(fullname, age, phone, addr, salary, user, pass, id)))
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return false;
            }
        }
        //

        private bool giveAuthenticationAccess()
        {
            new Login(Username, Password);
            if (Convert.ToBoolean(Login.IsAdmin(Username)[0]))
                return true;
            else
                return false;
        }
    }
}