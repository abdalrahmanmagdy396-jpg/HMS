using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Hotel_Management_System
{
    class Department
    {
        private int _DepartID;
        private string _DepartName;
        private int _DepartManagerID;

        private int DepartID
        {
            get => _DepartID;
            set => _DepartID = value;
        }
        private string DepartName
        {
            get => _DepartName;
            set => _DepartName = value;
        }
        private int DepartManagerID
        {
            get => _DepartManagerID;
            set => _DepartManagerID = value;
        }
        public Department(int DepartId_, string DepartName_, int DepartMangId_)
        {
            try
            {
                DepartID = DepartId_;
                DepartName = DepartName_;
                DepartManagerID = DepartMangId_;
                if (!addNewDepart())
                {
                    throw new Exception("Failed To Add Department..");
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
            }
        }
        private bool addNewDepart()
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                int c = (int)depart.IsExistQuery(DepartID);
                if (c > 0)
                {
                    throw new Exception("Department With Same ID Number Is Exist..");
                }

                int x = depart.InsertDepart_Query(DepartID, DepartName, DepartManagerID);

                if (x == 0)
                {
                    throw new Exception("Failed to Add new department..");
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return false;
            }
        }
        public static bool deleteExistDepart(int DepartId_)
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                int c = (int)depart.IsExistQuery(DepartId_);

                if (c == 0)
                {
                    throw new Exception("Department Data IS Not Found..");
                }
                int x = depart.DeleteDepartQuery(DepartId_);

                if (x == 0)
                {
                    throw new Exception("Failed to delete Booking Data");
                }
                else
                {
                    return true;
                }

            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return false;
            }
        }
        public static bool isExist(int DepartId_)
        {
            try
            {

                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                int c = (int)depart.IsExistQuery(DepartId_);
                if (c > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return false;
            }
        }
        public static object[] getDepartData(int DepartId_)
        {
            try
            {
                if (isExist(DepartId_) == false)
                    throw new Exception("Department Data is not Found");

                DataTable dt = new DataTable();
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                dt = depart.GetDataByDepartID(DepartId_);

                int count = dt.Columns.Count;
                object[] OData = new object[count];
                for (int i = 0; i < count; i++)
                    OData[i] = dt.Rows[0][i];
                return OData;
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                object[] nulll = { null };
                return nulll;
            }

        }
        public static DataTable getDepartAsTable()
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                return depart.GetData();
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static DataTable getDepartAsTableByDepartID(string strDepartID)
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter depart = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                return depart.GetDataByDepartID(int.Parse(strDepartID));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return new DataTable();
            }
        }
        public static int updateDepartmentDataByID(string NewDepartName,string NewDepartManager ,string DepartID)
        {
            try
            {
                HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter em = new HMSDBDataSetTableAdapters.HotelDepartment_TableTableAdapter();
                return em.UpdateDepartmentDataByID(NewDepartName,int.Parse(NewDepartManager),int.Parse(DepartID));
            }
            catch (Exception ex)
            {
                dashboardForm.SendToStatusBarOfDashboard(ex.Message);
                return 0;
            }
        }
    }
}
