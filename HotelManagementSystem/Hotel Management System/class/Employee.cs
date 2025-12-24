using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Hotel_Management_System
{
    public class Employee : Person
    {

        private int _Employee_ID;
        private double _Employee_Salary;
        private int _Depart_ID;

        protected Employee() { }
        public Employee(object[] OData)
        {
            try
            {
                Employee_ID = Convert.ToInt32(OData[0]);
                FullName = OData[1].ToString();
                Age = Convert.ToInt32(OData[2]);
                Phone = OData[3].ToString();
                Address = OData[4].ToString();
                Employee_Salary = Convert.ToDouble(OData[5]);
                Depart_ID = int.Parse(OData[6].ToString());

                if (!this.configureEmployee())
                {
                    throw new Exception("Error while Add Employee_Table Data");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public Employee(int id, string flnm, int age, string phone, string address, double salary, int departID)
        {
            try
            {
                Employee_ID = id;
                FullName = flnm;
                Age = age;
                Phone = phone;
                Address = address;
                Employee_Salary = salary;
                Depart_ID = departID;

                if (!this.configureEmployee())
                {
                    throw new Exception("Error while Add Employee_Table Data");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);

            }


        }
        protected int Employee_ID
        {
            get => _Employee_ID;
            set
            {
                _Employee_ID = value;
            }
        }
        protected double Employee_Salary
        {
            get => _Employee_Salary;
            set
            {
                _Employee_Salary = value;
            }
        }
        protected int Depart_ID
        {
            get => _Depart_ID;
            set
            {
                _Depart_ID = value;
            }
        }

        private bool configureEmployee()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "insert into Employee_Table (Employee_ID_ ,Employee_FullName_ ,Depart_ID_) values (@id,@fullname,@depart);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", Employee_ID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("depart", Depart_ID);
                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed..");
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
        //polymorphism virtual -> override

        //interface
        protected virtual bool AddEmployeeToDB()
        {
            return true;
        }
        protected virtual DataTable GetEmployeeFromDB()
        {
            try
            {
                HMSDBDataSetTableAdapters.Employee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Employee_TableTableAdapter();
                return hs.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        protected virtual DataTable GetEmployeeFromDB(int id)
        {
            try
            {
                if (isExist("", id) == false)
                {
                    throw new Exception("Employee is not found..");
                }

                HMSDBDataSetTableAdapters.Employee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Employee_TableTableAdapter();
                return hs.GetDataByID(id);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        protected virtual DataTable GetEmployeeFromDB(string flnm)
        {
            try
            {
                if (isExist(flnm) == false)
                {
                    throw new Exception("Employee is not found..");
                }
                HMSDBDataSetTableAdapters.Employee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Employee_TableTableAdapter();
                return hs.GetDataByFName(flnm);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        protected virtual bool UpdateEmployeeFullname(int id, string new_Fullname)
        {
            try
            {
                if (isExist("", id) == false)
                {
                    throw new Exception("Employee is not found..");
                }

                HMSDBDataSetTableAdapters.Employee_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Employee_TableTableAdapter();
                if (Convert.ToBoolean(hs.UpdateEmployee(new_Fullname, id)))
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

        //public static
        public static DataTable getEmployeeFromDB()
        {
            return new Employee().GetEmployeeFromDB();
        }
        public static DataTable getEmployeeFromDB(int id)
        {
            return new Employee().GetEmployeeFromDB(id);
        }
        public static DataTable getEmployeeFromDB(string flnm)
        {
            return new Employee().GetEmployeeFromDB(flnm);
        }
        public static bool updateEmployeeFullname(int id, string new_Fullname)
        {
            return new Employee().UpdateEmployeeFullname(id, new_Fullname);
        }
        //


        //


        public static bool DeleteEmployeeFromDB(int emID)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist("", emID) == false)
                {
                    throw new Exception("Employee is not found..");
                }
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "DELETE FROM Employee_Table WHERE Employee_ID_ = @id;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", emID);
                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Falied to delete the employee..");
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
                    string qry = "select count(*) FROM Employee_Table WHERE Employee_FullName_ = @flnm;";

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
                        throw new Exception("Employee is not Found");
                    }
                }
                else if (id > 0)
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM Employee_Table WHERE Employee_ID_ = @id;";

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
                        throw new Exception("Employee is not Found");
                    }
                }
                else
                    throw new Exception("Employee is not Found");
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }

    }
}