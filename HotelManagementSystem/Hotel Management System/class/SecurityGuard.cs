using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class SecurityGuard : Employee
    {
        private int _weaponID;
        private int WeaponID
        {
            get => _weaponID;
            set
            {
                _weaponID = value;
            }
        }

        protected SecurityGuard() { }
        public SecurityGuard(object[] OData) : base(OData)
        {
            try
            {
                WeaponID = Convert.ToInt32(OData[7]);
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Receptionist..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public SecurityGuard(int id, string flnm, int age, string phone, string address, double salary, int departID, int weaponId) : base(id, flnm, age, phone, address, salary, departID)
        {
            try
            {
                WeaponID = weaponId;
                if (!AddEmployeeToDB())
                {
                    throw new Exception("Failed to Add Receptionist..");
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
                string qry = "insert into SecurityGuard_Table (SecurityGuard_ID,SecurityGuard_FullName,SecurityGuard_Age,SecurityGuard_Phone,SecurityGuard_Address,SecurityGuard_Salary,SecurityGuard_WeaponID) values (@id,@fullname,@age,@phone,@address,@salary,@wID);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", Employee_ID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("age", Age);
                cmd.Parameters.AddWithValue("phone", Phone);
                cmd.Parameters.AddWithValue("address", Address);
                cmd.Parameters.AddWithValue("salary", Employee_Salary);
                cmd.Parameters.AddWithValue("wID", WeaponID);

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
                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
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

                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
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

                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
                return hs.GetDataByFName(flnm);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }


        public static new DataTable getEmployeeFromDB() => new SecurityGuard().GetEmployeeFromDB();
        public static new DataTable getEmployeeFromDB(int id) => new SecurityGuard().GetEmployeeFromDB(id);
        public static new DataTable getEmployeeFromDB(string flnam) => new SecurityGuard().GetEmployeeFromDB(flnam);

        //
        protected override bool UpdateEmployeeFullname(int id, string new_Fullname)
        {
            try
            {
                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateSG_Fullname(new_Fullname, id)))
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
        public static new bool updateEmployeeFullname(int id, string new_Fullname) => new SecurityGuard().UpdateEmployeeFullname(id, new_Fullname);

        public static bool updateEmployeeData(int id, object[] Odata)
        {
            try
            {
                string fullname = Odata[0].ToString();
                int age = int.Parse(Odata[1].ToString());
                string phone = Odata[2].ToString();
                string addr = Odata[3].ToString();
                float salary = float.Parse(Odata[4].ToString());
                int weaponID = int.Parse(Odata[5].ToString());

                if (isExist("", id) == false)
                    throw new Exception("employee is not exist");

                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateSG_Data(fullname, age, phone, addr, salary,weaponID ,id)))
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