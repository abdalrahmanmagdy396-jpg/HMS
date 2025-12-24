using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class RoomDetailed
    {
        private static int _RoomNumber;
        private static string _RoomType;
        private static double _PricePerDay;
        private static int _Floor;
        private static string _Status;

        public static int RoomNumber
        {
            get => _RoomNumber;
            set
            {
                _RoomNumber = value;
            }
        }
        public static string RoomType
        {
            get => _RoomType;
            set
            {
                _RoomType = value;
            }
        }
        public static double PricePerDay
        {
            get => _PricePerDay;
            set
            {
                _PricePerDay = value;
            }
        }
        public static int Floor
        {
            get => _Floor;
            set
            {
                _Floor = value;
            }
        }
        public static string Status
        {
            get => _Status;
            set
            {
                _Status = value;
            }
        }

        public static void GetRoomData(int roomNumber)
        {
            RoomNumber = 0;
            RoomType = "none";
            PricePerDay = 0.0;
            Floor = 0;
            Status = "none";
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (roomNumber <= 0 || roomNumber > configureHotelSystem.NumOfRooms)
                    throw new Exception("Invalid Room Number");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "select * FROM RoomsDetailed WHERE Room_Number = @roomN;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("roomN", roomNumber);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                RoomNumber = int.Parse(dt.Rows[0][0].ToString());
                RoomType = dt.Rows[0][1].ToString();
                PricePerDay = Convert.ToDouble(dt.Rows[0][2]);
                Floor = Convert.ToInt16(dt.Rows[0][3]);
                Status = Convert.ToString(dt.Rows[0][4]);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                RoomNumber = 0;
                RoomType = "none";
                conn.Close();
            }
        }
        public static int UpdateRoomDetailedPriceAndStatus(object RoomPrice, object status, object RN)
        {
            try
            {
                int roomNum = int.Parse(RN.ToString());
                if (roomNum <= 0 || roomNum > configureHotelSystem.NumOfRooms)
                    throw new Exception("Invalid Room Number");

                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter em = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return em.UpdateRoomDetailedPriceAndStatus((float)Convert.ToDecimal(RoomPrice), status.ToString(), roomNum);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
        public static int UpdateRoomDetailedDataByRN(object RoomType , object RoomPrice , object floor, object status, object RN)
        {
            try
            {
                int roomNum = int.Parse(RN.ToString());
                if (roomNum <= 0 || roomNum > configureHotelSystem.NumOfRooms)
                    throw new Exception("Invalid Room Number");

                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter em = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return em.UpdateRoomDetailedDataByRN(RoomType.ToString(),float.Parse(RoomPrice.ToString()),int.Parse(floor.ToString()),status.ToString(),roomNum);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
        public static int DeleteRoomDetailed(object roomN)
        {
            try
            {
                int roomNum = int.Parse(roomN.ToString());
                if (roomNum <= 0 || roomNum > configureHotelSystem.NumOfRooms)
                    throw new Exception("Invalid Room Number");

                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter room = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return room.DeleteRoomDetailed(roomNum);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
        public static DataTable getRoomDataAsTable()
        {
            try
            {
                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter room = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return room.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getRoomDataAsTableByRN(string RoomNum)
        {
            try
            {
                int roomNum = int.Parse(RoomNum);
                if (roomNum <= 0 || roomNum > configureHotelSystem.NumOfRooms)
                    throw new Exception("Invalid Room Number");

                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter room = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return room.GetDataByRN(roomNum);
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getRoomDataAsTableByStatus(string roomStatus)
        {
            try
            {
                HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter room = new HMSDBDataSetTableAdapters.RoomsDetailedTableAdapter();
                return room.GetDataByStatus( roomStatus );
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
    }
}