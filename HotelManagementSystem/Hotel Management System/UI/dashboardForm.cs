using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Hotel_Management_System
{
    public partial class dashboardForm : Form
    {

        static bool[] FormsArr = new bool[7];
        bool IsFClose = true;


        public dashboardForm()
        {
            InitializeComponent();
        }

        //home btn
        private void DashF_HomeBtn_Click(object sender, EventArgs e)
        {
            if (this.DashF_BodyTable_Column1.Controls[0].Name == "DashF_WelGroubBox")
            {
                return;
            }
            string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\4-removebg.png");
            string sFilePath = Path.GetFullPath(sFile);
            this.DashF_SidePicture.ImageLocation = sFilePath;
            Home();
        }
        private void Home()
        {
            this.DashF_BodyTable_Column1.Controls["DashF_WelGroubBox"].BringToFront();
        }

        //Addemployee btn
        private void DashF_AddEmBtn_Click(object sender, EventArgs e)
        {
            string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\AddNewEm.png");
            string sFilePath = Path.GetFullPath(sFile);
            this.DashF_SidePicture.ImageLocation = sFilePath;
            if (FormsArr[2] == true)
                showEmployeeForm();

            else
                AddNewEmployeeForm();
        }
        private void showEmployeeForm()
        {
            this.DashF_BodyTable_Column1.Controls["AddEmployeeUC"].BringToFront();
        }
        private void AddNewEmployeeForm()
        {
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);

            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Name = "loadingPanel";
            uc.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();

            UserControl UC = new UI.UserControls.AddEmployeeUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //this.DashF_BodyTable_Column1.Controls["AddEmployeeUC"].SendToBack();

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm = new System.Windows.Forms.Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[2] = true;

        }
        private void timer1_Tick(object sender, EventArgs e, UserControl uc, UserControl UC, ProgressBar pb, System.Windows.Forms.Timer tm)
        {
            if (pb.Value != pb.Maximum)
            {
                pb.Increment(30);
            }
            else
            {
                tm.Stop();
                pb.Enabled = false;
                UC.BringToFront();
                uc.Dispose();
            }
        }

        //Booking button
        private void DashF_BookingBtn_Click(object sender, EventArgs e)
        {

            if (Session_Info.Authority == "Owner")
            {
                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\manager_icon.png");
                string sFilePath = Path.GetFullPath(sFile);
                this.DashF_SidePicture.ImageLocation = sFilePath;
                if (FormsArr[1] == true)
                    showAddManagerForm();
                else
                    AddNewAddManagerForm();
            }
            else if (Session_Info.Authority == "Manager")
            {
                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\reserve.png");
                string sFilePath = Path.GetFullPath(sFile);
                this.DashF_SidePicture.ImageLocation = sFilePath;
                if (FormsArr[1] == true)
                    showBookingForm();
                else
                    AddNewBookingForm();
            }
            else if (Session_Info.Authority == "Receptionist")
            {
                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\reserve.png");
                string sFilePath = Path.GetFullPath(sFile);
                this.DashF_SidePicture.ImageLocation = sFilePath;
                if (FormsArr[1] == true)
                    showBookingForm();
                else
                    AddNewBookingForm();
            }
            else
            {
                MessageBox.Show("Error While Processing Session Info..");
            }
        }

        //Booking Form
        private void showBookingForm()
        {
            this.DashF_BodyTable_Column1.Controls["BookingUC"].BringToFront();
        }
        private void AddNewBookingForm()
        {
            //panel
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            //pb
            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);
            //
            //uc
            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Dock = DockStyle.Fill;
            uc.Name = "loadingPanel";
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();

            //
            //UC Booking
            UserControl UC = new UI.UserControls.BookingUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm = new System.Windows.Forms.Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[1] = true;

        }
        //Booking End


        //AddManager Form
        private void showAddManagerForm()
        {
            this.DashF_BodyTable_Column1.Controls["AddManagerUC"].BringToFront();
        }
        private void AddNewAddManagerForm()
        {
            //panel
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            //pb
            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);
            //
            //uc
            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Dock = DockStyle.Fill;
            uc.Name = "loadingPanel";
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();

            //
            //UC Booking
            UserControl UC = new UI.UserControls.AddManagerUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm = new System.Windows.Forms.Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[1] = true;
        }
        //AddManager End

        //////////////////////////////////////////////////////////////////



        //search btn
        private void DashF_searchBtn_Click(object sender, EventArgs e)
        {
            string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\searchUC.png");
            string sFilePath = Path.GetFullPath(sFile);
            this.DashF_SidePicture.ImageLocation = sFilePath;
            if (FormsArr[3] == true)
                showManageResourcesForm();
            else
                AddNewManageResourcesForm();
        }
        private void showManageResourcesForm()
        {
            this.DashF_BodyTable_Column1.Controls["ManageResourcesUC"].BringToFront();
        }
        private void AddNewManageResourcesForm()
        {
            //panel
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            //pb
            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);
            //
            //uc
            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Dock = DockStyle.Fill;
            uc.Name = "loadingPanel";
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();
            //
            //UC Booking
            UserControl UC = new UI.UserControls.ManageResourcesUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //

            Timer tm = new System.Windows.Forms.Timer();
            tm = new Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[3] = true;

        }

        //checkout btn
        private void DashF_checkoutBtn_Click(object sender, EventArgs e)
        {
            string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\checkout1.png");
            string sFilePath = Path.GetFullPath(sFile);
            this.DashF_SidePicture.ImageLocation = sFilePath;
            if (FormsArr[4] == true)
                showCheckOutForm();

            else
                AddNewCheckOutForm();
        }
        private void showCheckOutForm()
        {
            this.DashF_BodyTable_Column1.Controls["CheckoutUC"].BringToFront();
        }
        private void AddNewCheckOutForm()
        {
            //panel
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            //pb
            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);
            //
            //uc
            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Dock = DockStyle.Fill;
            uc.Name = "loadingPanel";
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();
            //
            //UC Booking
            UserControl UC = new UI.UserControls.CheckoutUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm = new System.Windows.Forms.Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[4] = true;
            
        }
        //Report btn 
        private void DashF_ReportBtn_Click(object sender, EventArgs e)
        {
            string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string sFile = Path.Combine(sCurrentDirectory, @"..\..\img\4-removebg.png");
            string sFilePath = Path.GetFullPath(sFile);
            this.DashF_SidePicture.ImageLocation = sFilePath;
            if (FormsArr[5] == true)
                showReportForm();

            else
                AddNewReportForm();
        }
        private void showReportForm()
        {
            this.DashF_BodyTable_Column1.Controls["ReportUC"].BringToFront();
        }
        private void AddNewReportForm()
        {
            //panel
            Panel panel = new Panel();
            panel.Width = DashF_BodyTable_Column1.Width;
            panel.Height = DashF_BodyTable_Column1.Height;
            panel.BackColor = Color.FromArgb(186, 223, 255);

            //pb
            ProgressBar pb;
            pb = new ProgressBar();
            pb.Width = 300;
            pb.Height = 30;
            pb.Location = new Point((panel.Width / 4), (panel.Height / 2));
            pb.Maximum = 100;
            panel.Controls.Add(pb);
            //
            //uc
            UserControl uc = new UserControl();
            uc.Controls.Add(panel);
            uc.Dock = DockStyle.Fill;
            uc.Name = "loadingPanel";
            this.DashF_BodyTable_Column1.Controls.Add(uc);
            this.DashF_BodyTable_Column1.Controls["loadingPanel"].BringToFront();
            //
            //UC Booking
            UserControl UC = new UI.UserControls.ReportUC();
            UC.Dock = DockStyle.Fill;
            this.DashF_BodyTable_Column1.Controls.Add(UC);
            //

            System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer();
            tm = new System.Windows.Forms.Timer();
            tm.Tick += delegate (object sender, EventArgs e) { timer1_Tick(sender, e, uc, UC, pb, tm); };
            tm.Enabled = true;
            tm.Start();
            FormsArr[5] = true;

        }
        //
        //close btn
        private void DashF_LogoutBtn_Click(object sender, EventArgs e)
        {
            Session_Info.clearSession();
            Login_Form_ Lfrm = new Login_Form_();
            Lfrm.Show();
            IsFClose = false;
            this.Close();
        }
        private void dashboard_Closing(Object sender, CancelEventArgs e)
        {
            if (IsFClose)
            {
                Application.Exit();
            }
            FormsArr = new bool[7];
            IsFClose = true;
        }

        public async static void SendToStatusBarOfDashboard(string Text)
        {
            StatusStrip c = (StatusStrip)(Application.OpenForms["dashboardForm"].Controls["Dash_MainPanel"].Controls["Dash_BodyPanel"].Controls["statusStripBar"]);
            c.Items["toolStripStatusLabel1"].Text = Text.ToString();
            await Task.Run(() =>
            {
                Task.Delay(5000).Wait();
            });
            c.Items["toolStripStatusLabel1"].Text = "";
        }

        private void dashboardForm_Load(object sender, EventArgs e)
        {
            switch (configureHotelSystem.OrgStructure)
            {
                //Modes
                case "OTM":
                    if (Session_Info.Authority == "Owner")
                    {
                        //DashF_NavBar_Table.ColumnStyles[1].Width = 0;
                        DashF_NavBar_Table.GetControlFromPosition(1, 0).Text = "Management";
                        //DashF_NavBar_Table.Controls.Remove(AddEmControl);

                        DashF_NavBar_Table.ColumnStyles[4].Width = 0;
                        Control reportControl = DashF_NavBar_Table.GetControlFromPosition(4, 0);
                        DashF_NavBar_Table.Controls.Remove(reportControl);

                        for (int i = 0; i < DashF_NavBar_Table.Controls.Count; i++)
                        {
                            DashF_NavBar_Table.Controls[i].Width += 50;
                        }
                        this.DashF_LogoutBtn.RightIcon.Dispose();
                        this.DashF_LogoutBtn.Text = "Logout";
                    }
                    else if (Session_Info.Authority == "Manager")
                    {
                        //conti..
                    }
                    else if (Session_Info.Authority == "Receptionist")
                    {
                        DashF_NavBar_Table.ColumnStyles[2].Width = 0;
                        Control AddEmControl = DashF_NavBar_Table.GetControlFromPosition(2, 0);
                        DashF_NavBar_Table.Controls.Remove(AddEmControl);

                        DashF_NavBar_Table.ColumnStyles[5].Width = 0;
                        Control reportControl = DashF_NavBar_Table.GetControlFromPosition(5, 0);
                        DashF_NavBar_Table.Controls.Remove(reportControl);

                        for (int i = 0; i < DashF_NavBar_Table.Controls.Count; i++)
                        {
                            DashF_NavBar_Table.Controls[i].Width += 50;
                        }
                        this.DashF_LogoutBtn.RightIcon.Dispose();
                        this.DashF_LogoutBtn.Text = "Logout";
                    }
                    else
                    {
                        MessageBox.Show("Undefined Session..!! ");
                        Application.Exit();
                    }
                    break;
                case "OTR": //still unsupported
                    {
                        //if (Session_Info.Authority == "Owner")
                        //{
                        //    //conti..
                        //}
                        //else if (Session_Info.Authority == "Manager")
                        //{
                        //    //conti..
                        //}
                        //else if (Session_Info.Authority == "Receptionist")
                        //{
                        //}
                        //else
                        //{
                        //}
                    }
                    break;
                default:
                    MessageBox.Show("Undefined Organizational Structure..!! ");
                    Application.Exit();
                    break;
            }
        }
    }
}