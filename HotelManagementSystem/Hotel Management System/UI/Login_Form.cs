using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class Login_Form_ : Form
    {
        public Login_Form_()
        {
            InitializeComponent();
        }
        bool isFClose = true;
        private void LoginF_signBtn_Click(object sender, EventArgs e)
        {
            string UserName = LoginF_usrTxt.Text;
            string Pass = LoginF_passTxt.Text;
            bool IsChecked = LoginF_LoginAsOwnerCheck.Checked;
            if (!IsChecked)
            {
                object[] IsAdmin = Login.IsAdmin(UserName);
                if (Convert.ToBoolean(IsAdmin[0]))
                {
                    if (Login.authentication(UserName, Pass, IsAdmin[1].ToString()))
                    {
                        isFClose = false;
                        SplashScreen frm = new SplashScreen();
                        frm.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Wrong username or password");
                    }
                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                }
            }
            else
            {
                if (owner.LoginAsOwner(UserName, Pass))
                {
                    isFClose = false;
                    SplashScreen frm = new SplashScreen();
                    frm.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                }
            }
        }
        private void Login_Form__FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isFClose)
                Application.Exit();
        }

        private void Login_Form__Load(object sender, EventArgs e)
        {

        }
    }
}
