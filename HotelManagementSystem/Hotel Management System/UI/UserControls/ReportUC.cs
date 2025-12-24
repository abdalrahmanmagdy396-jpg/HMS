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

namespace Hotel_Management_System.UI.UserControls
{
    public partial class ReportUC : UserControl
    {
        public ReportUC()
        {
            InitializeComponent();
        }

        private void ReportUC_EmReportBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                HMSDBDataSetTableAdapters.Employee_TableTableAdapter ss = new HMSDBDataSetTableAdapters.Employee_TableTableAdapter();
                dt =  ss.GetData();

                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\Reports\HMS_Report.rdlc");
                string sFilePath = Path.GetFullPath(sFile);

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSetReport1", dt);
                reportViewer1.LocalReport.ReportPath = sFilePath;
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReportUC_BookingsReBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "select * from Booking_Table;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                int x = da.Fill(dt);

                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\Reports\HMS_Report_Bookings.rdlc");
                string sFilePath = Path.GetFullPath(sFile);

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.ReportPath =sFilePath ;
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();

            }
        }

        private void ReportUC_CustomerReBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "select * from Customer_Table;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                int x = da.Fill(dt);

                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\Reports\HMS_Report_Customers.rdlc");
                string sFilePath = Path.GetFullPath(sFile);

                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.ReportPath = sFilePath;
                reportViewer1.LocalReport.DataSources.Add(source);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();

            }
        }

        private void ReportUC_ReservedRoomReBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = |DataDirectory|\HMSDB.mdf; Integrated Security = True";
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string qry = "select * from RoomsDetailed where Status = @st ;";
                SqlCommand cmd = new SqlCommand(qry, conn);
                cmd.Parameters.AddWithValue("st", "Booked");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                int x = da.Fill(dt);

                string sCurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string sFile = Path.Combine(sCurrentDirectory, @"..\..\Reports\HMS_Report_ReservedRooms.rdlc");
                string sFilePath = Path.GetFullPath(sFile);



                reportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource source = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.ReportPath = sFilePath;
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
