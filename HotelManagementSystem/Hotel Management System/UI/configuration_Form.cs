using System;
using System.Windows.Forms;

namespace Hotel_Management_System.UI
{
    public partial class configuration_Form : Form
    {
        public configuration_Form()
        {
            InitializeComponent();
        }
        private void configF_OkBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string cuurent_Username = configF_CurrentUsername.Text.Trim();
                string Current_Pass = configF_CurrentPassword.Text.Trim();
                if (!owner.IsSuccessAuthentication(cuurent_Username, Current_Pass))
                {
                    MessageBox.Show("Failed Authentication");
                    return;
                }

                string HName = configF_hotelname.Text.Trim();
                string HLocation = configF_hotelLocation.Text.Trim();
                string HOS = configF_hotel_OrgStructure.Text.Trim();
                string HNR = configF_hotelRooms.Text.Trim();
                string HNF = configF_hotelFloors.Text.Trim();

                string OFN = configF_ownerName.Text.Trim();
                string OAG = configF_ownerAge.Text.Trim();
                string OPH = configF_ownerPhone.Text.Trim();
                string OAD = configF_ownerAddr.Text.Trim();
                string OUS = configF_ownerUsername.Text.Trim();
                string OPS = configF_ownerPass.Text.Trim();

                if (HName == "" || HLocation == "" || HOS == "" || HNF == "" || HNR == "" || OFN == "" || OAG == "" || OPH == "" || OAD == "" || OUS == "" || OPS == "")
                {
                    MessageBox.Show("Invalid Input..!");
                    return;
                }
                if (HOS == "Owner To Managers")
                    HOS = "OTM";
                else if (HOS == "Owner To Receptionists")
                    HOS = "OTR";
                else
                {
                    MessageBox.Show("Invalid Input..!");
                    return;
                }
                int NumOfRooms = int.Parse(HNR);
                int NumOfFloors = int.Parse(HNF);


                object[] odata = new object[6];
                odata[0] = OFN;
                odata[1] = OAG;
                odata[2] = OPH;
                odata[3] = OAD;
                odata[4] = OUS;
                odata[5] = OPS;
                owner.UpdateOwnerData(odata);

                configureHotelSystem.HotelName = HName;
                configureHotelSystem.HotelLocation = HLocation;
                configureHotelSystem.OrgStructure = HOS;
                configureHotelSystem.NumOfRooms = NumOfRooms;
                configureHotelSystem.NumOfFloors = NumOfFloors;
                configureHotelSystem.Set_HS_InfoDB();

                MessageBox.Show("successful Configuration.. ");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void configF_cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
 