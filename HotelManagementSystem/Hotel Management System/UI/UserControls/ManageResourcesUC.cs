using System;
using System.Data;
using System.Windows.Forms;

namespace Hotel_Management_System.UI.UserControls
{
    public partial class ManageResourcesUC : UserControl
    {
        public ManageResourcesUC()
        {
            InitializeComponent();
        }

        //search
        private void getALLEm()
        {
            try
            {
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = Employee.getEmployeeFromDB();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = Employee.getEmployeeFromDB(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = Employee.getEmployeeFromDB(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getOthEmp()
        {
            try
            {
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = OthEmployee.getEmployeeFromDB();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = OthEmployee.getEmployeeFromDB(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = OthEmployee.getEmployeeFromDB(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getRecept()
        {
            try
            {
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = Receptionist.getEmployeeFromDB();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = Receptionist.getEmployeeFromDB(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = Receptionist.getEmployeeFromDB(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getChef()
        {
            try
            {

                HMSDBDataSetTableAdapters.Chef_TableTableAdapter hs = new HMSDBDataSetTableAdapters.Chef_TableTableAdapter();
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = hs.GetData();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByFName(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByID(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getHK()
        {
            try
            {

                HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter hs = new HMSDBDataSetTableAdapters.HouseKeeping_TableTableAdapter();
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = hs.GetData();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByFName(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByID(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void getSG()
        {
            try
            {

                HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter hs = new HMSDBDataSetTableAdapters.SecurityGuard_TableTableAdapter();
                string str = SearchUC_subsubTable1_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV.DataSource = hs.GetData();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByFName(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV.DataSource = hs.GetDataByID(int.Parse(str));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void EmployeeSearchBtn_Click()
        {
            try
            {
                string str = SearchUC_subsubTable1_combobx.Text;
                if (str == "Front-Office Department")
                {
                    getRecept();
                }
                else if (str == "Food and Beverage Department")
                {
                    getChef();
                }
                else if (str == "Housekeeping Department")
                {
                    getHK();
                }
                else if (str == "Security Department")
                {
                    getSG();
                }
                else if (str == "Human Resource Department" || str == "Sales and Marketing Department" || str == "Maintenance Department" || str == "Entertainment Department")
                {
                    getOthEmp();
                }
                else
                {
                    getALLEm();
                }
                SearchUC_subTable_DataGridV.Columns["Department"].ReadOnly = true;
                SearchUC_subTable_DataGridV.Columns["ID"].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void RoomDetailedSearchBtn_Click()
        {
            try
            {
                string strRN = SearchUC_subsubTable2_SrchRN.Text;
                string strStatus = SearchUC_subsubTable2_SrchRNCombo.Text.Trim();

                if (strRN.Trim() == "" && strStatus == "")
                {
                    SearchUC_subTable_DataGridV1.DataSource = RoomDetailed.getRoomDataAsTable();
                }
                else if (strRN.Trim() != "")
                {
                    if (strRN[0] >= 48 && strRN[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV1.DataSource = RoomDetailed.getRoomDataAsTableByRN(strRN);
                    }
                }
                else if (strStatus != "" && (strStatus == "Free" || strStatus == "Booked"))
                {
                    SearchUC_subTable_DataGridV1.DataSource = RoomDetailed.getRoomDataAsTableByStatus(strStatus);
                    SearchUC_subsubTable2_SrchRNCombo.Text = "";
                }

                SearchUC_subTable_DataGridV1.Columns[0].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void BookingSearchBtn_Click()
        {
            try
            {
                string strGID = SearchUC_subsubTable3_srchTxt1.Text.Trim();
                string strRN = SearchUC_subsubTable3_srchTxt2.Text.Trim();

                if (strRN == "" && strGID == "")
                {
                    SearchUC_subTable_DataGridV2.DataSource = Booking.getBookingAsTable();
                }
                else if (strRN != "" && strGID != "")
                {
                    if (strRN[0] >= 48 && strRN[0] <= 57 && strGID[0] >= 48 && strGID[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV2.DataSource = Booking.getBookingAsTableByGID_RN(strGID, strRN);
                    }
                }
                else if (strRN != "")
                {
                    if (strRN[0] >= 48 && strRN[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV2.DataSource = Booking.getBookingAsTableByRN(strRN);
                    }
                }
                else if (strGID != "")
                {
                    if (strGID[0] >= 48 && strGID[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV2.DataSource = Booking.getBookingAsTableByGID(strGID);
                    }
                }
                SearchUC_subTable_DataGridV2.Columns[1].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void DepartSearchBtn_Click()
        {
            try
            {
                string strDepart = SearchUC_subsubTable4_srchTxt.Text.Trim();

                if (strDepart == "")
                {
                    SearchUC_subTable_DataGridV3.DataSource = Department.getDepartAsTable();
                }
                else if (strDepart != "")
                {
                    if (strDepart[0] >= 48 && strDepart[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV3.DataSource = Department.getDepartAsTableByDepartID(strDepart);
                    }
                }
                SearchUC_subTable_DataGridV3.Columns[0].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ManagerSearchBtn_Click()
        {
            try
            {
                string str = SearchUC_subsubTable5_srchTxt.Text;
                if (str.Trim() == "")
                {
                    SearchUC_subTable_DataGridV4.DataSource = Manager.getManagerDataAsTable();
                }
                else
                {
                    if (str[0] >= 65 && str[0] <= 122)
                    {
                        SearchUC_subTable_DataGridV4.DataSource = Manager.getManagerDataAsTableByMFName(str);
                    }
                    else if (str[0] >= 48 && str[0] <= 57)
                    {
                        SearchUC_subTable_DataGridV4.DataSource = Manager.getManagerDataAsTableByMID(str);
                    }
                }
                SearchUC_subTable_DataGridV4.Columns["ID"].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchUC_subsubTable1_srchBtn_Click(object sender, EventArgs e)
        {
            EmployeeSearchBtn_Click();
        }
        private void SearchUC_subsubTable2_serchBtn_Click(object sender, EventArgs e)
        {
            RoomDetailedSearchBtn_Click();
        }
        private void SearchUC_subsubTable3_srchBtn_Click(object sender, EventArgs e)
        {
            BookingSearchBtn_Click();
        }
        private void SearchUC_subsubTable4_srchBtn_Click(object sender, EventArgs e)
        {
            DepartSearchBtn_Click();
        }
        private void SearchUC_subsubTable5_srchBtn_Click(object sender, EventArgs e)
        {
            ManagerSearchBtn_Click();
        }

        //delete
        private void SearchUC_subsubTable1_delBtn_Click(object sender, EventArgs e)
        {
            try
            {

                if (SearchUC_subsubTable1_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV.RowCount > 1)
                {
                    DataGridViewRow dr = SearchUC_subTable_DataGridV.CurrentRow;
                    object o = dr.Cells[0].Value;

                    if (Employee.DeleteEmployeeFromDB(int.Parse(o.ToString())) == true)
                    {
                        MessageBox.Show("successful Delete ..");
                        EmployeeSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed Delete ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void SearchUC_subsubTable2_delBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subsubTable2_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV1.RowCount > 1)
                {
                    DataGridViewRow dr = SearchUC_subTable_DataGridV1.CurrentRow;
                    object o = dr.Cells[0].Value;
                    if (RoomDetailed.DeleteRoomDetailed(o) > 0)
                    {
                        MessageBox.Show("successful Delete ..");
                        RoomDetailedSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed Delete ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void SearchUC_subsubTable3_delBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subsubTable3_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV2.RowCount > 1)
                {
                    DataGridViewRow dr = SearchUC_subTable_DataGridV2.CurrentRow;
                    object o1 = dr.Cells[0].Value;
                    object o = dr.Cells[1].Value;

                    if (Booking.deleteExistBooking(int.Parse(o1.ToString()), int.Parse(o.ToString())) == true)
                    {
                        MessageBox.Show("successful Delete ..");
                        BookingSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed Delete ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable4_delBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if ( SearchUC_subTable_DataGridV3.RowCount > 1)
                {
                    DataGridViewRow dr = SearchUC_subTable_DataGridV3.CurrentRow;
                    object o1 = dr.Cells[0].Value;
                    if (Department.deleteExistDepart( int.Parse(o1.ToString()) ) == true)
                    {
                        MessageBox.Show("successful Delete ..");
                        DepartSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed Delete ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable5_delBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subTable_DataGridV4.RowCount > 1)
                {
                    DataGridViewRow dr = SearchUC_subTable_DataGridV4.CurrentRow;
                    object o1 = dr.Cells[0].Value;
                    if (Manager.DeleteManagerFromDB(int.Parse(o1.ToString())) == true)
                    {
                        MessageBox.Show("successful Delete ..");
                        ManagerSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed Delete ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //update
        private void SearchUC_subsubTable1_updBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subsubTable1_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV.RowCount > 1)
                {
                    string strCombo = SearchUC_subsubTable1_combobx.Text;
                    switch (strCombo)
                    {
                        case "Front-Office Department":

                            int NumOfCells = SearchUC_subTable_DataGridV.CurrentRow.Cells.Count;
                            object[] Odata = new object[NumOfCells];
                            object[] odata = new object[NumOfCells - 2];
                            for (int i = 0, x = 0; i < NumOfCells; i++)
                            {
                                Odata[i] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                if (SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "ID" || SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "Department")
                                    continue;
                                odata[x] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                x++;
                            }
                            if (Employee.updateEmployeeFullname(int.Parse(Odata[0].ToString()), Odata[1].ToString()))
                            {
                                if (Receptionist.updateEmployeeData(int.Parse(Odata[0].ToString()), odata))
                                {
                                    MessageBox.Show("successful Update ..");
                                    EmployeeSearchBtn_Click();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Failed Update ..");
                            }

                            break;
                        case "Food and Beverage Department":

                            {
                                int NumOfCells1 = SearchUC_subTable_DataGridV.CurrentRow.Cells.Count;
                                object[] Odata1 = new object[NumOfCells1];
                                object[] odata1 = new object[NumOfCells1 - 2];
                                for (int i = 0, x = 0; i < NumOfCells1; i++)
                                {
                                    Odata1[i] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                    if (SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "ID" || SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "Department")
                                        continue;
                                    odata1[x] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                    x++;
                                }

                                if (Employee.updateEmployeeFullname(int.Parse(Odata1[0].ToString()), Odata1[1].ToString()))
                                {
                                    if (Chef.updateEmployeeData(int.Parse(Odata1[0].ToString()), odata1))
                                    {
                                        MessageBox.Show("successful Update ..");
                                        EmployeeSearchBtn_Click();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Failed Update ..");
                                }
                            }
                            break;
                        case "Security Department":

                            {
                                int NumOfCells1 = SearchUC_subTable_DataGridV.CurrentRow.Cells.Count;
                                object[] Odata1 = new object[NumOfCells1];
                                object[] odata1 = new object[NumOfCells1 - 2];
                                for (int i = 0, x = 0; i < NumOfCells1; i++)
                                {
                                    Odata1[i] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                    if (SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "ID" || SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "Department")
                                        continue;
                                    odata1[x] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value; x++;
                                }

                                if (Employee.updateEmployeeFullname(int.Parse(Odata1[0].ToString()), Odata1[1].ToString()))
                                {
                                    if (SecurityGuard.updateEmployeeData(int.Parse(Odata1[0].ToString()), odata1))
                                    {
                                        MessageBox.Show("successful Update ..");
                                        EmployeeSearchBtn_Click();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Failed Update ..");
                                }
                            }
                            break;
                        case "Housekeeping Department":
                            {
                                int NumOfCells1 = SearchUC_subTable_DataGridV.CurrentRow.Cells.Count;
                                object[] Odata1 = new object[NumOfCells1];
                                object[] odata1 = new object[NumOfCells1 - 2];
                                for (int i = 0, x = 0; i < NumOfCells1; i++)
                                {
                                    Odata1[i] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                    if (SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "ID" || SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "Department")
                                        continue;
                                    odata1[x] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value; x++;
                                }

                                if (Employee.updateEmployeeFullname(int.Parse(Odata1[0].ToString()), Odata1[1].ToString()))
                                {
                                    if (HouseKeeping.updateEmployeeData(int.Parse(Odata1[0].ToString()), odata1))
                                    {
                                        MessageBox.Show("successful Update ..");
                                        EmployeeSearchBtn_Click();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Failed Update ..");
                                }
                            }
                            break;
                        case "Human Resource Department":
                        case "Sales and Marketing Department":
                        case "Maintenance Department":
                        case "Entertainment Department":

                            {
                                int NumOfCells1 = SearchUC_subTable_DataGridV.CurrentRow.Cells.Count;
                                object[] Odata1 = new object[NumOfCells1];
                                object[] odata1 = new object[NumOfCells1 - 2];
                                for (int i = 0, x = 0; i < NumOfCells1; i++)
                                {
                                    Odata1[i] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value;
                                    if (SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "ID" || SearchUC_subTable_DataGridV.CurrentRow.Cells[i].OwningColumn.HeaderText == "Department")
                                        continue;
                                    odata1[x] = SearchUC_subTable_DataGridV.CurrentRow.Cells[i].Value; x++;
                                }

                                if (Employee.updateEmployeeFullname(int.Parse(Odata1[0].ToString()), Odata1[1].ToString()))
                                {
                                    if (OthEmployee.updateEmployeeData(int.Parse(Odata1[0].ToString()), odata1))
                                    {
                                        MessageBox.Show("successful Update ..");
                                        EmployeeSearchBtn_Click();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Failed Update ..");
                                }

                            }

                            break;
                        default:
                            object EmfullN = SearchUC_subTable_DataGridV.CurrentRow.Cells["FullName"].Value;
                            object EmID = SearchUC_subTable_DataGridV.CurrentRow.Cells["ID"].Value;

                            if (Employee.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString()))
                            {
                                DataTable dt = Employee.getEmployeeFromDB(int.Parse(EmID.ToString()));
                                object ob = dt.Rows[0]["Department"];
                                switch (ob.ToString())
                                {
                                    case "Front-Office Department":
                                        Receptionist.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString());
                                        break;
                                    case "Food and Beverage Department":
                                        Chef.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString());
                                        break;
                                    case "Security Department":
                                        SecurityGuard.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString());
                                        break;
                                    case "Housekeeping Department":
                                        HouseKeeping.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString());
                                        break;
                                    default:
                                        OthEmployee.updateEmployeeFullname(int.Parse(EmID.ToString()), EmfullN.ToString());
                                        break;
                                }
                                MessageBox.Show("successful Update ..");
                                EmployeeSearchBtn_Click();
                            }
                            else
                            {
                                MessageBox.Show("Failed Update ..");
                            }
                            break;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable2_updBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subsubTable2_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV1.RowCount > 1)
                {
                    object RoomN = SearchUC_subTable_DataGridV1.CurrentRow.Cells[0].Value;
                    object RoomType = SearchUC_subTable_DataGridV1.CurrentRow.Cells[1].Value;
                    object RoomPrice = SearchUC_subTable_DataGridV1.CurrentRow.Cells[2].Value;
                    object Floor = SearchUC_subTable_DataGridV1.CurrentRow.Cells[3].Value;
                    object RoomStatus = SearchUC_subTable_DataGridV1.CurrentRow.Cells[4].Value;
                    if (RoomDetailed.UpdateRoomDetailedDataByRN(RoomType, RoomPrice, Floor, RoomStatus, RoomN) > 0)
                    {
                        MessageBox.Show("successful Update ..");
                        RoomDetailedSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed update ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable3_updBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subsubTable3_allowUD_combo.Checked == true && SearchUC_subTable_DataGridV2.RowCount > 1)
                {
                    object CID = SearchUC_subTable_DataGridV2.CurrentRow.Cells[0].Value;
                    object RN = SearchUC_subTable_DataGridV2.CurrentRow.Cells[1].Value;
                    object Checkin = SearchUC_subTable_DataGridV2.CurrentRow.Cells[2].Value;
                    object Checkout = SearchUC_subTable_DataGridV2.CurrentRow.Cells[3].Value;
                    object TC = SearchUC_subTable_DataGridV2.CurrentRow.Cells[4].Value;

                    if (Booking.UpdateBookingData(CID, Checkin, Checkout, TC, RN) > 0)
                    {
                        MessageBox.Show("successful Update ..");
                        BookingSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed update ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable4_updBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if ( SearchUC_subTable_DataGridV3.RowCount > 1)
                {
                    object DepartID = SearchUC_subTable_DataGridV3.CurrentRow.Cells[0].Value;
                    object DepartName = SearchUC_subTable_DataGridV3.CurrentRow.Cells[1].Value;
                    object DepartManagerID = SearchUC_subTable_DataGridV3.CurrentRow.Cells[2].Value;

                    if (Department.updateDepartmentDataByID(DepartName.ToString(), DepartManagerID.ToString() , DepartID.ToString() ) > 0)
                    {
                        MessageBox.Show("successful Update ..");
                        DepartSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed update ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void SearchUC_subsubTable5_updBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SearchUC_subTable_DataGridV4.RowCount > 1)
                {
                    object MID = SearchUC_subTable_DataGridV4.CurrentRow.Cells[0].Value;
                    object MFName = SearchUC_subTable_DataGridV4.CurrentRow.Cells[1].Value;
                    object MAge = SearchUC_subTable_DataGridV4.CurrentRow.Cells[2].Value;
                    object MPhone = SearchUC_subTable_DataGridV4.CurrentRow.Cells[3].Value;
                    object MAddr = SearchUC_subTable_DataGridV4.CurrentRow.Cells[4].Value;
                    object MSalary = SearchUC_subTable_DataGridV4.CurrentRow.Cells[5].Value;
                    object MUser = SearchUC_subTable_DataGridV4.CurrentRow.Cells[6].Value;
                    object MPass = SearchUC_subTable_DataGridV4.CurrentRow.Cells[7].Value;

                    if (Manager.updateManagerDataByMID( MFName.ToString() ,MAge.ToString(),MPhone.ToString(),MAddr.ToString(),MSalary.ToString(),MUser.ToString(),MPass.ToString(),MID.ToString() ) > 0)
                    {
                        MessageBox.Show("successful Update ..");
                        ManagerSearchBtn_Click();
                    }
                    else
                    {
                        MessageBox.Show("Failed update ..");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }







        private void SearchUC_subsubTable1_combobx_DropDown(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter dd = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
            dt = dd.GetData();
            SearchUC_subsubTable1_combobx.DataSource = dt;
            SearchUC_subsubTable1_combobx.DisplayMember = "Department_Name";
            SearchUC_subsubTable1_combobx.ValueMember = "Department_ID";
        }
        private void ManageResourcesUC_Load(object sender, EventArgs e)
        {

            Session_Info.getSession();
            if (Session_Info.Authority != "Owner")
            {
                this.ManageResourcesUC_TabControl.TabPages.RemoveAt(this.ManageResourcesUC_TabControl.TabPages.Count-1);
                this.ManageResourcesUC_TabControl.TabPages.RemoveAt(this.ManageResourcesUC_TabControl.TabPages.Count-1);
            }

            if (Session_Info.Authority == "Receptionist")
            {
                SearchUC_subsubTable1_allowUD_combo.Enabled = false;
                SearchUC_subsubTable2_allowUD_combo.Enabled = false;
                SearchUC_subsubTable3_allowUD_combo.Enabled = false;
            }

        }
        private void SearchUC_subsubTable1_allowUD_combo_CheckedChanged(object sender, EventArgs e)
        {
            if (SearchUC_subsubTable1_allowUD_combo.Checked == true)
            {
                SearchUC_subTable_DataGridV.ReadOnly = false;
                EmployeeSearchBtn_Click();
            }
            else
                SearchUC_subTable_DataGridV.ReadOnly = true;
        }
        private void SearchUC_subsubTable2_allowUD_combo_CheckedChanged(object sender, EventArgs e)
        {
            if (SearchUC_subsubTable2_allowUD_combo.Checked == true)
            {
                SearchUC_subTable_DataGridV1.ReadOnly = false;
                RoomDetailedSearchBtn_Click();
            }
            else
                SearchUC_subTable_DataGridV1.ReadOnly = true;
        }
        private void SearchUC_subsubTable3_allowUD_combo_CheckedChanged(object sender, EventArgs e)
        {
            if (SearchUC_subsubTable3_allowUD_combo.Checked == true)
            {
                SearchUC_subTable_DataGridV2.ReadOnly = false;
                BookingSearchBtn_Click();
            }
            else
                SearchUC_subTable_DataGridV2.ReadOnly = true;
        }

    }
}
