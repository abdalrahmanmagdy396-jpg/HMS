using System;
using System.Data;
using System.Windows.Forms;

namespace Hotel_Management_System.UI.UserControls
{
    public partial class AddManagerUC : UserControl
    {
        public AddManagerUC()
        {
            InitializeComponent();
        }
        private void AddManagerUC_AddMangBtn_Click(object sender, EventArgs e)
        {
            try
            {

                string MID = Validate(AddManagerUC_ID_txt.Text);
                string MFL = Validate(AddManagerUC_FullName_txt.Text);
                string MAG = Validate(AddManagerUC_Age_txt.Text);
                string MPh = Validate(AddManagerUC_Phone_txt.Text);
                string MAD = Validate(AddManagerUC_Addr_txt.Text);
                string MSL = Validate(AddManagerUC_salary_comboBox.Text);
                string MUS = Validate(AddManagerUC_username_txt.Text);
                string MPS = Validate(AddManagerUC_Pass_txt.Text);

                if (MID == "" || MFL == "" || MAG == "" || MPh == "" || MAD == "" || MSL == "" || MUS == "" || MPS =="")
                {
                    MessageBox.Show("Invalid Inputs!!");
                    return;
                }
                MSL = MSL.Replace("Pound", "");
                if (Manager.isExist("", int.Parse(MID)))
                {
                    MessageBox.Show("Failed to Add Manager => Existing ID..");
                    return;
                }

                object[] MData = new object[8];
                MData[0] = MID;
                MData[1] = MFL;
                MData[2] = MAG;
                MData[3] = MPh;
                MData[4] = MAD;
                MData[5] = MSL;
                MData[6] = MUS;
                MData[7] = MPS;

                Manager RC = new Manager(MData);
                if (Manager.isExist("", int.Parse(MID)))
                {
                    MessageBox.Show("Successful process..");
                }
                else
                {
                    MessageBox.Show("Failed to Add Manager..");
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
            AddManagerUC_ID_txt.Text = "";
            AddManagerUC_FullName_txt.Text = "";
            AddManagerUC_Age_txt.Text = "";
            AddManagerUC_Phone_txt.Text = "";
            AddManagerUC_Addr_txt.Text = "";
            AddManagerUC_salary_comboBox.Text = "";
            AddManagerUC_username_txt.Text = "";
            AddManagerUC_Pass_txt.Text = "";

            AddManagerUC_DepartmentID_txt.Text = "";
            AddManagerUC_DepartmentName_txt.Text = "";
            AddManagerUC_DepartMangerID_txt.Text = "";

        }
        private void AddManagerUC_AddDepartment_Btn_Click(object sender, EventArgs e)
        {
            try
            {
                string DID = Validate(AddManagerUC_DepartmentID_txt.Text);
                string DNA = Validate(AddManagerUC_DepartmentName_txt.Text);
                string DMI = Validate(AddManagerUC_DepartMangerID_txt.Text);

                if (DID == "" || DNA == "" || DMI == "" )
                {
                    MessageBox.Show("Invalid Inputs!!");
                    return;
                }
                DMI = AddManagerUC_DepartMangerID_txt.SelectedValue.ToString();

                int DepartId = int.Parse(DID);
                int DepartManagerId = int.Parse(DMI);

                if (Department.isExist(DepartId) )
                {
                    MessageBox.Show("Failed to Add Department => Existing ID..");
                    return;
                }

                Department Depart = new Department(DepartId, DNA , DepartManagerId );
                if (Department.isExist(DepartId))
                {
                    MessageBox.Show("Successful process..");
                }
                else
                {
                    MessageBox.Show("Failed to Add Department..");
                }
                reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddManagerUC_DepartMangerID_txt_DropDown(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            HMSDBDataSetTableAdapters.Manager_TableTableAdapter dd = new HMSDBDataSetTableAdapters.Manager_TableTableAdapter();
            dt = dd.GetData();
            AddManagerUC_DepartMangerID_txt.DataSource = dt;
            AddManagerUC_DepartMangerID_txt.DisplayMember = "FullName";
            AddManagerUC_DepartMangerID_txt.ValueMember = "ID";
        }

    }
}
