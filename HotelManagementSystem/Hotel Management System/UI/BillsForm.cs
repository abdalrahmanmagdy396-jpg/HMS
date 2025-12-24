using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Hotel_Management_System
{
    public partial class BillsForm : Form
    {
        public BillsForm()
        {
            InitializeComponent();
        }

        public object RN_ { get; private set; }

        private void BillsForm_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
        
        private void reportViewer1_Load(object sender, EventArgs e)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                int RN = UI.UserControls.CheckoutUC.RN_;


                string qry = "select * from Booking_Table where roomNumber_ = @rn;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("rn", RN);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                int x = da.Fill(dt);

                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\Reports\HMS_BillsRe.rdlc");
                string sFilePath = Path.GetFullPath(sFile);

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.ReportPath =sFilePath;
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();

            }
        }
    }
}
