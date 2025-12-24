using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.UI.UserControls
{
    public partial class BookingUC : UserControl
    {
        public BookingUC()
        {
            InitializeComponent();
        }

        private string Validate(string str)
        {
            return str.Trim();
        }
        private void reset()
        {
            BookingUC_CID_txt.Text = "";
            BookingUC_CustomerFullN_txt.Text = "";
            BookingUC_CAge_txt.Text = "";
            BookingUC_CPhone_txt.Text = "";
            BookingUC_CAddress_txt.Text = "";
            BookingUC_VisacardCheck.Text = "";

            BookingUC_roomN_txt.Text = "";
            BookingUC_CheckInDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            BookingUC_CheckOutDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            BookingUC_totalCost_txt.Text = "0.0";


            BookingUC_RoomInfoPaneltxt1.Text = "";
            BookingUC_RoomInfoPaneltxt2.Text = "";
            BookingUC_RoomInfoPaneltxt3.Text = "";
            BookingUC_RoomInfoPaneltxt4.Text = "";
        }
        private int NumOfDays_DateTime()
        {
            int NOD = (Convert.ToDateTime(BookingUC_CheckOutDate.Text) - Convert.ToDateTime(BookingUC_CheckInDate.Text)).Days;
            return NOD;
        }
        private void BookingUC_Reserve_btn_Click(object sender, EventArgs e)
        {
            try
            {

                string CID = Validate(BookingUC_CID_txt.Text);
                string CFL = Validate(BookingUC_CustomerFullN_txt.Text);
                string CAG = Validate(BookingUC_CAge_txt.Text);
                string CPh = Validate(BookingUC_CPhone_txt.Text);
                string CAD = Validate(BookingUC_CAddress_txt.Text);
                bool CVC = false;

                if (CID == "" || CFL == "" || CAG == "" || CPh == "" || CAD == "")
                {
                    MessageBox.Show("Invalid Inputs!");
                    return;
                }
                if (Validate(BookingUC_VisacardCheck.Text) == "Checked")
                    CVC = true;
                else
                    CVC = false;

                string RN = Validate(BookingUC_roomN_txt.Text);
                string CI = Validate(BookingUC_CheckInDate.Text);
                string CO = Validate(BookingUC_CheckOutDate.Text);
                string TC = Validate(BookingUC_totalCost_txt.Text.Replace("Pound", ""));

                if (RN == "" || CI == "" || CO == "" || TC == "")
                {
                    MessageBox.Show("Invalid Inputs!");
                    return;
                }

                if (Booking.isExist(int.Parse(CID), int.Parse(RN)))
                {
                    MessageBox.Show("Found Booking With Same CID And Room Number");
                    return;
                }


                object[] CustomerData = new object[6];
                object[] BookingData = new object[5];

                CustomerData[0] = CID;
                CustomerData[1] = CFL;
                CustomerData[2] = CAG;
                CustomerData[3] = CPh;
                CustomerData[4] = CAD;
                CustomerData[5] = CVC;

                BookingData[0] = CID;
                BookingData[1] = RN;
                BookingData[2] = CI;
                BookingData[3] = CO;
                BookingData[4] = TC;

                Customer AC = new Customer(CustomerData);
                if (Customer.isExist("", int.Parse(CID)))
                {
                    Booking AB = new Booking(BookingData);
                    if (Booking.isExist(int.Parse(CID), int.Parse(RN)))
                    {
                        MessageBox.Show("Successful Process..");
                        reset();
                    }
                    else
                    {
                        MessageBox.Show("Failed Process..");
                        Customer.DeletCustomerFromDB(int.Parse(CID));
                        reset();
                    }
                }
                else
                {
                    MessageBox.Show("Failed Process..");
                    reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BookingUC_CID_txt_TextChange(object sender, EventArgs e)
        {
            BookingUC_CustomerID_txt.Text = BookingUC_CID_txt.Text;
        }
        private void BookingUC_roomN_txt_TextChange(object sender, EventArgs e)
        {
            if ((BookingUC_roomN_txt.Text.Length == 0))
                return;
            if (!(BookingUC_roomN_txt.Text[BookingUC_roomN_txt.Text.Length - 1] >= '0' && BookingUC_roomN_txt.Text[BookingUC_roomN_txt.Text.Length - 1] <= '9'))
            {
                return;
            }
            string RN = this.BookingUC_roomN_txt.Text;
            int intRN = int.Parse(RN);
            RoomDetailed.GetRoomData(intRN);

            string roomInfo1 = "Room Type : " + RoomDetailed.RoomType;
            string roomInfo2 = "Price Per Day : " + RoomDetailed.PricePerDay.ToString();
            string roomInfo3 = "Floor  : " + RoomDetailed.Floor.ToString();
            string roomInfo4 = "Status  : " + RoomDetailed.Status;
            BookingUC_RoomInfoPaneltxt1.Text = roomInfo1;
            BookingUC_RoomInfoPaneltxt2.Text = roomInfo2;
            BookingUC_RoomInfoPaneltxt3.Text = roomInfo3;
            BookingUC_RoomInfoPaneltxt4.Text = roomInfo4;
            if (NumOfDays_DateTime() <= 0)
            {
                BookingUC_CheckOutDate.Text = DateTime.Now.AddDays(1.0).ToString();
            }
            BookingUC_totalCost_txt.Text = (NumOfDays_DateTime() * RoomDetailed.PricePerDay).ToString() + " Pound";
        }
        private void BookingUC_CheckInDate_ValueChanged(object sender, EventArgs e)
        {
            BookingUC_CheckInDate.Text = DateTime.Now.ToString();
        }
        private void BookingUC_CheckOutDate_ValueChanged(object sender, EventArgs e)
        {
            if (NumOfDays_DateTime() <= 0)
            {
                BookingUC_CheckOutDate.Text = DateTime.Now.AddDays(1.0).ToString();
            }
            BookingUC_totalCost_txt.Text = (NumOfDays_DateTime() * RoomDetailed.PricePerDay).ToString() + " Pound";
        }

        private void BookingUC_MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
