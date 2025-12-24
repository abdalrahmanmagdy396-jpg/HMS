using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class Booking
    {
        private int _customerID;
        private int _roomNumber;
        private DateTime _checkin;
        private DateTime _checkout;
        private double _totalCost;
        public Booking(object[] Odata)
        {
            CustomerID = Convert.ToInt32(Odata[0]);
            RoomNumber = Convert.ToInt32(Odata[1]);
            Checkin = Convert.ToDateTime(Odata[2]);
            Checkout = Convert.ToDateTime(Odata[3]);
            TotalCost = Convert.ToDouble(Odata[4]);
            //addnewBooking
            addNewBooking();
        }
        protected int CustomerID
        {
            get => _customerID;
            set
            {
                _customerID = value;
            }
        }
        protected int RoomNumber
        {
            get => _roomNumber;
            set
            {
                _roomNumber = value;
            }
        }
        protected DateTime Checkin
        {
            get => _checkin;
            set
            {
                _checkin = value;
            }
        }
        protected DateTime Checkout
        {
            get => _checkout;
            set
            {
                _checkout = value;
            }
        }
        protected double TotalCost
        {
            get => _totalCost;
            set
            {
                _totalCost = value;
            }
        }

        private bool addNewBooking()
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                RoomDetailed.GetRoomData(RoomNumber);
                if (RoomDetailed.Status == "Booked")
                {
                    throw new Exception("Room With Same Number Is Already Booked..");
                }
                if (isExist(CustomerID, RoomNumber))
                {
                    throw new Exception("Failed Process.. Booking Data is already Exist..");
                }
                string qry = "insert into Booking_Table (customerId_,roomNumber_,checkin_,checkout_,totalCost_) values (@customerid,@roomN,@checkin,@checkout,@totalcost);";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("customerid", CustomerID);
                cmd.Parameters.AddWithValue("roomN", RoomNumber);
                cmd.Parameters.AddWithValue("checkin", Checkin);
                cmd.Parameters.AddWithValue("checkout", Checkout);
                cmd.Parameters.AddWithValue("totalcost", TotalCost);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to Make a reservation..");
                }
                else
                {
                    HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter RD = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                    string str = "Booked";
                    RD.UpdateStatusQuery(str, RoomNumber);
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
        public static bool deleteExistBooking(int customerID, int roomNumber)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                if (!isExist(customerID, roomNumber))
                {
                    throw new Exception("Booking Data IS Not Found..");
                }
                string qry = "DELETE FROM Booking_Table WHERE customerId_ = @customerId AND roomNumber_ = @roomN;";

                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("customerId", customerID);
                cmd.Parameters.AddWithValue("roomN", roomNumber);

                int x = cmd.ExecuteNonQuery();

                if (x == 0)
                {
                    throw new Exception("Failed to delete Booking Data");
                }
                else
                {
                    HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter RD = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                    string str = "Free";
                    RD.UpdateStatusQuery(str, roomNumber);
                    Customer.DeletCustomerFromDB(customerID);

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
        public static bool isExist(int customerId, int roomNumber)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qry = "select count(*) FROM Booking_Table WHERE customerId_ = @customerID AND roomNumber_ = @roomN;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("customerID", customerId);
                cmd.Parameters.AddWithValue("roomN", roomNumber);

                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                conn.Close();
                return false;
            }
        }
        public static object[] getBookingData(int customerId, int roomNumber)
        {

            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (isExist(customerId, roomNumber) == false)
                    throw new Exception("Booking Data is not Found");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM Booking_Table WHERE customerId_ = @customerID AND roomNumber_ = @roomN;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("customerID", customerId);
                cmd.Parameters.AddWithValue("roomN", roomNumber);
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
        public static int UpdateBookingData(object CustomerID, object checkIn, object CheckOut, object TotalCost, object RoomNumbr)
        {
            try
            {
                HMSDBDataSetTableAdapters.Booking_TableTableAdapter em = new HMSDBDataSetTableAdapters.Booking_TableTableAdapter();
                return em.UpdateBookingData(int.Parse(CustomerID.ToString()), checkIn.ToString(), CheckOut.ToString(), (float)Convert.ToDecimal(TotalCost), int.Parse(RoomNumbr.ToString()));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
        public static DataTable getBookingAsTable()
        {
            try
            {
                HMSDBDataSetTableAdapters.Booking_TableTableAdapter book = new HMSDBDataSetTableAdapters.Booking_TableTableAdapter();
                return book.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getBookingAsTableByGID_RN(string guestID , string RoomN)
        {
            try
            {
                HMSDBDataSetTableAdapters.Booking_TableTableAdapter book = new HMSDBDataSetTableAdapters.Booking_TableTableAdapter();
                return book.GetDataByIDRN(int.Parse( guestID) ,int.Parse( RoomN ));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getBookingAsTableByRN(string RoomN)
        {
            try
            {
                HMSDBDataSetTableAdapters.Booking_TableTableAdapter book = new HMSDBDataSetTableAdapters.Booking_TableTableAdapter();
                return book.GetDataByRN(int.Parse(RoomN));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getBookingAsTableByGID(string guestID)
        {
            try
            {
                HMSDBDataSetTableAdapters.Booking_TableTableAdapter book = new HMSDBDataSetTableAdapters.Booking_TableTableAdapter();
                return book.GetDataByCID(int.Parse(guestID));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
    }
}