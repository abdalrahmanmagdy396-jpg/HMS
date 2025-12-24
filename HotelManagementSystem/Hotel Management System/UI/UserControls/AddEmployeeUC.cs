using System;
using System.Data;
using System.Windows.Forms;

namespace Hotel_Management_System.UI.UserControls
{
    public partial class AddEmployeeUC : UserControl
    {
        public AddEmployeeUC()
        {
            InitializeComponent();
        }
        private void AddEmployeeUC_Type_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (this.AddEmployeeUC_Type_comboBox.Text.Contains("Front-Office"))
            {
                this.AddEmployeeUC_userN_label.Visible = true;
                this.AddEmployeeUC_userN_txt.Visible = true;
                this.AddEmployeeUC_userN_label.Text = "Username : ";
                this.AddEmployeeUC_userN_txt.TextPlaceholder = "Enter Receptionist Username";

                this.AddEmployeeUC_Pass_label.Visible = true;
                this.AddEmployeeUC_Pass_txt.Visible = true;
            }
            else if (this.AddEmployeeUC_Type_comboBox.Text.Contains("Security"))
            {
                this.AddEmployeeUC_userN_label.Visible = true;
                this.AddEmployeeUC_userN_txt.Visible = true;
                this.AddEmployeeUC_userN_label.Text = "Weapon ID : ";
                this.AddEmployeeUC_userN_txt.TextPlaceholder = "Enter a Weapon Id";

                this.AddEmployeeUC_Pass_label.Visible = false;
                this.AddEmployeeUC_Pass_txt.Visible = false;
            }
            else 
            {
                this.AddEmployeeUC_userN_label.Visible = false;
                this.AddEmployeeUC_userN_txt.Visible = false;
                this.AddEmployeeUC_Pass_label.Visible = false;
                this.AddEmployeeUC_Pass_txt.Visible = false;
            }
        }
        private void AddEmployeeUC_AddEm_btn_Click(object sender, EventArgs e)
        {
            try
            {
                string EID = Validate(AddEmployeeUC_ID_txt.Text);
                string EFL = Validate(AddEmployeeUC_FullN_txt.Text);
                string EAG = Validate(AddEmployeeUC_Age_txt.Text);
                string EPh = Validate(AddEmployeeUC_Phone_txt.Text);
                string EAD = Validate(AddEmployeeUC_Address_txt.Text);
                string ESL = Validate(AddEmployeeUC_Salary_comboBox.Text);
                string EDE = Validate(AddEmployeeUC_Type_comboBox.Text);
                string EDE_ID = Validate(AddEmployeeUC_Type_comboBox.Text);
                string EUS = Validate(AddEmployeeUC_userN_txt.Text);
                string EPS = Validate(AddEmployeeUC_Pass_txt.Text);
                if (EID == "" || EFL == "" || EAG == "" || EPh == "" || EAD == "" || ESL == "" || EDE == "" || EDE_ID=="")
                {
                    MessageBox.Show("Invalid Inputs!!");
                    return;
                }
                ESL = ESL.Replace("Pound", "");
                EDE_ID = Validate(AddEmployeeUC_Type_comboBox.SelectedValue.ToString());

                if (Employee.isExist("", int.Parse(EID)))
                {
                    MessageBox.Show("Failed to Add Employee => Existing ID..");
                    return;
                }
                switch (EDE)
                {
                    case "Front-Office Department":
                        if( EUS == "" || EPS == "")
                        {
                            new Exception("Invalid Inputs");
                        }
                        object[] EMData = new object[9];
                        EMData[0] = EID;
                        EMData[1] = EFL;
                        EMData[2] = EAG;
                        EMData[3] = EPh;
                        EMData[4] = EAD;
                        EMData[5] = ESL;
                        EMData[6] = EDE_ID;
                        EMData[7] = EUS;
                        EMData[8] = EPS;
                        Receptionist RC = new Receptionist(EMData);
                        if (Employee.isExist("", int.Parse(EID)))
                        {
                            MessageBox.Show("Successful process..");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Add Receptionist...");
                        }
                        break;
                    case "Food and Beverage Department":

                        object[] EMData1 = new object[7];
                        EMData1[0] = EID;
                        EMData1[1] = EFL;
                        EMData1[2] = EAG;
                        EMData1[3] = EPh;
                        EMData1[4] = EAD;
                        EMData1[5] = ESL;
                        EMData1[6] = EDE_ID;

                        Chef CF = new Chef(EMData1);
                        if (Employee.isExist("", int.Parse(EID)))
                        {
                            MessageBox.Show("Successful process..");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Add Chef..");
                        }

                        break;
                    case "Housekeeping Department":

                        object[] EMData2 = new object[7];
                        EMData2[0] = EID;
                        EMData2[1] = EFL;
                        EMData2[2] = EAG;
                        EMData2[3] = EPh;
                        EMData2[4] = EAD;
                        EMData2[5] = ESL;
                        EMData2[6] = EDE_ID;


                        HouseKeeping HK = new HouseKeeping(EMData2);
                        if (Employee.isExist("", int.Parse(EID)))
                        {
                            MessageBox.Show("Successful process..");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Add House Keeping..");
                        }
                        break;

                    case "Security Department":
                        if (EUS == "")
                        {
                            new Exception("Invalid Inputs");
                        }
                        object[] EMData3 = new object[8];
                        EMData3[0] = EID;
                        EMData3[1] = EFL;
                        EMData3[2] = EAG;
                        EMData3[3] = EPh;
                        EMData3[4] = EAD;
                        EMData3[5] = ESL;
                        EMData3[6] = EDE_ID;
                        EMData3[7] = EUS; //EUC ==> WeaponID


                        SecurityGuard SG = new SecurityGuard(EMData3);
                        if (Employee.isExist("", int.Parse(EID)))
                        {
                            MessageBox.Show("Successful process..");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Add Security Guard..");
                        }
                        break;
                    default:
                        object[] EMData4 = new object[7];
                        EMData4[0] = EID;
                        EMData4[1] = EFL;
                        EMData4[2] = EAG;
                        EMData4[3] = EPh;
                        EMData4[4] = EAD;
                        EMData4[5] = ESL;
                        EMData4[6] = EDE_ID;

                        OthEmployee em = new OthEmployee(EMData4);
                        if (Employee.isExist("", int.Parse(EID)))
                        {
                            MessageBox.Show("Successful process..");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Add Employee..");
                        }
                        break;
                }
                reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private string Validate(string str)
        {
            return str.Trim();
        }
        private void reset()
        {
            AddEmployeeUC_ID_txt.Text = "";
            AddEmployeeUC_FullN_txt.Text = "";
            AddEmployeeUC_Age_txt.Text = "";
            AddEmployeeUC_Phone_txt.Text = "";
            AddEmployeeUC_Address_txt.Text = "";
            AddEmployeeUC_Salary_comboBox.Text = "";
            AddEmployeeUC_Type_comboBox.Text = "";
            AddEmployeeUC_userN_txt.Text = "";
            AddEmployeeUC_Pass_txt.Text = "";
        }

        private void AddEmployeeUC_Type_comboBox_DropDown(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter dd = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
            dt = dd.GetData();
            AddEmployeeUC_Type_comboBox.DataSource = dt;
            AddEmployeeUC_Type_comboBox.DisplayMember = "Department_Name";
            AddEmployeeUC_Type_comboBox.ValueMember = "Department_ID";
        }
    }
}
