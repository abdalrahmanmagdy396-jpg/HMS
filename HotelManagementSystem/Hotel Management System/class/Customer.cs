using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
namespace Hotel_Management_System
{
    public class Customer : Person
    {
        private bool _visaCardTest;
        private int _customerID;

        public Customer(object[] OData)
        {
            try
            {
                CustomerID = Convert.ToInt32(OData[0]);
                FullName = OData[1].ToString();
                Age = Convert.ToInt32(OData[2]);
                Phone = OData[3].ToString();
                Address = OData[4].ToString();
                VisaCardTest = Convert.ToBoolean(OData[5]);
                AddCustomerToDB();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        public Customer(int id, string flname, int age, string phne, string addrs, bool vitst)
        {
            CustomerID = id;
            FullName = flname;
            Age = age;
            Phone = phne;
            Address = addrs;
            VisaCardTest = vitst;
            AddCustomerToDB();
        }
        private bool AddCustomerToDB()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "insert into Customer_Table (customerID_,FullName_,Age_,Phone_,Address_,VisaCardTest_) values (@customerid,@fullname,@age,@phone,@address,@visacard);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("customerid", CustomerID);
                cmd.Parameters.AddWithValue("fullname", FullName);
                cmd.Parameters.AddWithValue("age", Age);
                cmd.Parameters.AddWithValue("phone", Phone);
                cmd.Parameters.AddWithValue("address", Address);
                cmd.Parameters.AddWithValue("visacard", VisaCardTest);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to add customer..");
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
        public static bool DeletCustomerFromDB(int CustomerID)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "DELETE FROM Customer_Table WHERE customerID_ = @id;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", CustomerID);
                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to delete customer");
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
        public static object[] getCustomerDataFromDB(int CustomerID)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist("", CustomerID) == false)
                    throw new Exception("Customer is not exist");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM Customer_Table WHERE customerID_ = @id;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("id", CustomerID);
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
        public static object[] getCustomerDataFromDB(string customer_fullname)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist(customer_fullname) == false)
                    throw new Exception("Customer is not exist");

                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM Customer_Table WHERE FullName_ = @flnm;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("flnm", customer_fullname);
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
                    string qry = "select count(*) FROM Customer_Table WHERE FullName_ = @flnm;";

                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("flnm", fullname);
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                        return true;
                    else
                        return false;
                }
                else
                {
                    if (conn.State != ConnectionState.Open)
                        conn.Open();
                    string qry = "select count(*) FROM Customer_Table WHERE customerID_ = @id;";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("id", id);

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }

        private bool VisaCardTest
        {
            get => _visaCardTest;
            set
            {
                _visaCardTest = value;
            }

        }
        private int CustomerID
        {
            get => _customerID;
            set
            {
                _customerID = value;
            }
        }
    }
}

