using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class StationMonitorType
    {
        /*************************************************************************/
        public const int MasterTableID = 554;
        /*************************************************************************/

        /*************************************************************************/
        public int StationMonitorTypeID = 0;
        public string StationMonitorTypeName = "";
        public int ShowOrder = 0;
        public bool IncludeMorningShow = false;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/

        /*************************************************************************/
        public StationMonitorType()
        {
        }
        public StationMonitorType(int stationMonitorTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorType(int)";
            try
            {

                data.StoredProcedure = "StationMonitorType_Process";
                data.AddParam("@Type", "station-monitor-type-information");
                data.AddParam("@StationMonitorTypeID", stationMonitorTypeID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
        }
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationMonitorType.LoadRecord(" + function + ")";
            try
            {
                this.StationMonitorTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTypeID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.StationMonitorTypeName = DatabaseConnect.DataRowField(row, "StationMonitorTypeName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.IncludeMorningShow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeMorningShow", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationMonitorType.MasterTableID, fieldName, this.StationMonitorTypeID, fieldValue);
        }
        public static void Update(int stationMonitorTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorType stationMonitorType = new StationMonitorType(stationMonitorTypeID);
            stationMonitorType.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "StationMonitorType_Process";
                data.AddParam("@Type", "station-monitor-type-add");
                data.AddParam("@StationMonitorTypeName", this.StationMonitorTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationMonitorTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.StationMonitorTypeID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.StationMonitorTypeID.ToString());
        }
        public static string Remove(int stationMonitorTypeID)
        {
            StationMonitorType stationMonitorType = new StationMonitorType(stationMonitorTypeID);
            return stationMonitorType.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
       

        public static StationMonitorType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorType[] list = null;
            int counter = 0;
            string localFunction = "StationMonitorType.List()";

            try
            {

                data.StoredProcedure = "StationMonitorType_Process";
                data.AddParam("@Type", "station-monitor-type-list");
                dt = data.GetData(true, localFunction);
                list = new StationMonitorType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorType();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static DropDownData[] DropDownList(StationMonitorType[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = StationMonitorType.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                StationMonitorType StationMonitorType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = StationMonitorType.StationMonitorTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = StationMonitorType.StationMonitorTypeName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
