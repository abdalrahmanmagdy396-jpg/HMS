using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Hotel_Management_System
{
    public class OthEmployee : Employee
    {

        protected OthEmployee() { }
        public OthEmployee(object[] OData) : base(OData)
        {
            try
            {
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Employee..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public OthEmployee(int id, string flnm, int age, string phone, string address, double salary, int departId) : base(id, flnm, age, phone, address, salary, departId)
        {
            try
            {
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Employee..");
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
                string qry = "insert into OthEmployee_Table (ID,FullName,Age,Phone,Address,Salary) values (@id,@fullname,@age,@phone,@address,@salary);";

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
                HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter();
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

                HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter();
                return hs.GetDataByEID(id);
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

                HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter();
                return hs.GetDataByFName(flnm);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }

        public static new DataTable getEmployeeFromDB() => new OthEmployee().GetEmployeeFromDB();
        public static new DataTable getEmployeeFromDB(int id) => new OthEmployee().GetEmployeeFromDB(id);
        public static new DataTable getEmployeeFromDB(string flnam) => new OthEmployee().GetEmployeeFromDB(flnam);
        //

        protected override bool UpdateEmployeeFullname(int id, string new_Fullname)
        {
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateOthEmployeeFullname(new_Fullname, id)))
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
        public static new bool updateEmployeeFullname(int id, string new_Fullname) => (new OthEmployee().UpdateEmployeeFullname(id, new_Fullname));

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

                HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.OthEmployee_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateOthEmployeeData(fullname, age, phone, addr, salary, id)))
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