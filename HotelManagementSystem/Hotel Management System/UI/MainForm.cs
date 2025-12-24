using Hotel_Management_System.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void LoginF_signBtn_Click(object sender, EventArgs e)
        {
            if (Session_Info.IsSessionContinue() == true)
            {
                SplashScreen sfrm = new SplashScreen();
                sfrm.Show();
                this.Hide();
            }
            else
            {
                Login_Form_ Lfrm = new Login_Form_();
                Lfrm.Show();
                this.Hide();
            }
        }
        private void GetStart_Form_configureBtn_Click(object sender, EventArgs e)
        {
            configuration_Form Conf_Form = new configuration_Form();
            Conf_Form.ShowDialog();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            configureHotelSystem.ConfHotelSystem_Information();
        }
    }
}
