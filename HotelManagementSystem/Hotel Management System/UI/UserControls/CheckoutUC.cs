using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.UI.UserControls
{
    public partial class CheckoutUC : UserControl
    {
        public static int RN_;
        public CheckoutUC()
        {
            InitializeComponent();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            CheckOutUC_WhiteBar.Width = panel1.Width;
            int y = CheckOutUC_CheckBtn.Location.Y;
            CheckOutUC_WhiteBar.Location = new Point(0, y + CheckOutUC_CheckBtn.Height + 10);
        }
        private void CheckOutUC_CheckBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                string GID = this.CheckOutUC_GIDtxt.Text.Trim();
                string RN = this.CheckOutUC_RNtxt.Text.Trim();
                if (GID == "" || RN == "" || GID[0] > 57 || GID[0] < 48)
                {
                    throw new Exception("Invalid Inputs..");
                }
                int x = int.Parse(GID);
                int y = int.Parse(RN);

                if (conn.State != ConnectionState.Open)
                    conn.Open();
                //
                string qry = "SELECT * FROM RoomsDetailed RD INNER JOIN Booking_Table BT ON RD.Room_Number = BT.roomNumber_ INNER JOIN Customer_Table CT  ON BT.customerId_ = CT.customerID_ WHERE RD.Room_Number = @RN AND CT.customerID_ = @CID;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("RN", y);
                cmd.Parameters.AddWithValue("CID", x);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                string GFN = dt.Rows[0]["FullName_"].ToString();
                string CHN = dt.Rows[0]["checkin_"].ToString();
                string CHO = dt.Rows[0]["checkout_"].ToString();
                string RT = dt.Rows[0]["Room_Type"].ToString();
                string PPD = dt.Rows[0]["PricePerDay"].ToString();
                string TC = dt.Rows[0]["totalCost_"].ToString();
                string visaC = dt.Rows[0]["VisaCardTest_"].ToString();

                CheckOutUC_GFName.Text = GFN;
                CheckOutUC_CheckIn.Text = CHN;
                CheckOutUC_CheckOut.Text = CHO;
                CheckOutUC_RoomType.Text = RT;
                CheckOutUC_PricePerD.Text = PPD;
                CheckOutUC_TotalCost.Text = TC;
                GuestID.Text = GID;
                RoomNumber.Text = RN;

                if (visaC == "true" || visaC == "True")
                {
                    CheckOutUC_Payment.Text = "Visa Card";
                }
                else
                {
                    CheckOutUC_Payment.Text = "Cash";
                }
                this.CheckOutUC_GIDtxt.Text = "";
                CheckOutUC_RNtxt.Text = "";

                RN_ = int.Parse(RN);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void CheckOutUC_CheckOutBtn_Click(object sender, EventArgs e)
        {
            string GID = GuestID.Text.Trim();
            string RN = RoomNumber.Text.Trim();
            if (GID == "" || RN == "")
            {
                MessageBox.Show("Invalid Inputs");
                    return;
            }
            GuestID.Text = "";
            RoomNumber.Text = "";
            CheckOutUC_GFName.Text = "";
            CheckOutUC_RoomType.Text = "";
            CheckOutUC_CheckIn.Text = "";
            CheckOutUC_PricePerD.Text = "";
            CheckOutUC_CheckOut.Text = "";
            CheckOutUC_TotalCost.Text = "";
            CheckOutUC_Payment.Text = "";

            BillsForm Bill = new BillsForm();
            Bill.ShowDialog();
            Booking.deleteExistBooking(int.Parse(GID), int.Parse(RN));
        }

    }
}
