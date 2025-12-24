using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class HouseKeeping : Employee
    {
        protected HouseKeeping() { }
        public HouseKeeping(object[] OData) : base(OData)
        {
            try
            {
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add HouseKeeping..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public HouseKeeping(int id, string flnm, int age, string phone, string address, double salary, int departID) : base(id, flnm, age, phone, address, salary, departID)
        {
            try
            {
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add HouseKeeping..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        protected override bool AddEmployeeToDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "insert into HouseKeeping_Table (HouseKeeping_ID,HouseKeeping_FullName,HouseKeeping_Age,HouseKeeping_Phone,HouseKeeping_Address,HouseKeeping_Salary) values (@id,@fullname,@age,@phone,@address,@salary);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", Employee_ID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("age", Age);
                cmd.Parameters.AddWithValue("phone", Phone);
                cmd.Parameters.AddWithValue("address", Address);
                cmd.Parameters.AddWithValue("salary", Employee_Salary);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to add HouseKeeping..");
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
                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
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

                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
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

                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
                return hs.GetDataByFName(flnm);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }


        public static new DataTable getEmployeeFromDB() => new HouseKeeping().GetEmployeeFromDB();
        public static new DataTable getEmployeeFromDB(int id) => new HouseKeeping().GetEmployeeFromDB(id);
        public static new DataTable getEmployeeFromDB(string flnam) => new HouseKeeping().GetEmployeeFromDB(flnam);
        //
        protected override bool UpdateEmployeeFullname(int id, string new_Fullname)
        {
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateHK_Fullname(new_Fullname, id)))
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
        public static new bool updateEmployeeFullname(int id, string new_Fullname) => new HouseKeeping().UpdateEmployeeFullname(id, new_Fullname);

        public static bool updateEmployeeData(int id, object[] Odata)
        {
            try
            {
                string fullname = Odata[0].ToString();
                int age = int.Parse(Odata[1].ToString());
                string phone = Odata[2].ToString();
                string addr = Odata[3].ToString();
                float salary = float.Parse(Odata[4].ToString());

                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateHK_data(fullname, age, phone, addr, salary, id)))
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

    }
}