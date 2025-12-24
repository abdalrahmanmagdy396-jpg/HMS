using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public class configureHotelSystem
    {
        private static string _HotelName;
        private static string _HotelLocation;
        private static string _OrgStructure;
        private static int _NumOfRooms;
        private static int _NumOfFloors;

        public static string HotelName
        {
            get => _HotelName;
            set => _HotelName = value;
        }
        public static string HotelLocation
        {
            get => _HotelLocation;
            set => _HotelLocation = value;
        }
        public static string OrgStructure
        {
            get => _OrgStructure;
            set => _OrgStructure = value;
        }
        public static int NumOfFloors
        {
            get => _NumOfFloors;
            set => _NumOfFloors = value;
        }
        public static int NumOfRooms
        {
            get => _NumOfRooms;
            set => _NumOfRooms = value;
        }
        configureHotelSystem()
        {
        }

        public static void get_HS_InfoDB()
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelSystem_InfoTableAdapter hs = new HMSDBDataSetTableAdapters.HotelSystem_InfoTableAdapter();
                DataTable dt = hs.GetData();
                if (dt.Rows.Count == 0)
                {
                    hs.Insert_HS_info_Query("MEZZA Hotel", "Egypt,Cairo", "OTM", 50, 10);
                    dt = hs.GetData();
                }
                HotelName = dt.Rows[0]["HotelName_"].ToString();
                HotelLocation = dt.Rows[0]["HotelLocation_"].ToString();
                OrgStructure = dt.Rows[0]["HotelOrgStructure_"].ToString();
                NumOfRooms = int.Parse(dt.Rows[0]["NumOfRooms_"].ToString());
                NumOfFloors = int.Parse(dt.Rows[0]["NumOfFloors_"].ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public static void Set_HS_InfoDB()
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelSystem_InfoTableAdapter hs = new HMSDBDataSetTableAdapters.HotelSystem_InfoTableAdapter();
                int c = hs.Update_HS_info_Query(HotelName, HotelLocation, OrgStructure, NumOfRooms, NumOfFloors);
                if (c == 0)
                {
                    MessageBox.Show("Failed");
                }
                ResetHotelSystemDetailedRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static bool ConfHotelSystem_Information()
        {

            string connstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HMSDB.mdf;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connstring);
            try
            {
                get_HS_InfoDB();

                if (conn.State != ConnectionState.Open)
                    conn.Open();
                string qry = "select count(*) from RoomsDetailed;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                int num = (int)cmd.ExecuteScalar();
                if (num != NumOfRooms)
                {
                    if (ResetHotelSystemDetailedRooms())
                        configureLoginAsOwner();
                }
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
        public static bool ResetHotelSystemDetailedRooms()
        {
            string connstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HMSDB.mdf;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connstring);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                //DELETE FROM employees;
                string qrydel = "DELETE FROM RoomsDetailed;";
                SqlCommand cmddel = new SqlCommand(qrydel, conn);
                cmddel.ExecuteNonQuery();

                for (int i = 1; i <= NumOfRooms; i++)
                {
                    double x = (double)i / (double)NumOfFloors;
                    string qry = "INSERT INTO RoomsDetailed (Room_Number ,Room_Type ,PricePerDay ,Floor ,Status ) VALUES ( @roomN , @roomT , @roomP , @floor , @status);";
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    cmd.Parameters.AddWithValue("roomN", i);
                    if (i >= NumOfRooms / 2)
                    {
                        cmd.Parameters.AddWithValue("roomT", "Family");
                        cmd.Parameters.AddWithValue("roomP", 500.0);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("roomT", "single");
                        cmd.Parameters.AddWithValue("roomP", 100.0);
                    }
                    cmd.Parameters.AddWithValue("floor", Math.Ceiling(x));
                    cmd.Parameters.AddWithValue("status", "Free");
                    cmd.ExecuteNonQuery();
                }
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
        private static bool configureLoginAsOwner()
        {
            if (owner.LoginAsOwner("admin", "admin"))
                return true;
            return false;
        }

    }
}