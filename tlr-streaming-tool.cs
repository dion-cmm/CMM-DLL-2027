
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.MusicLabPreTesting;
using static CMM.TritonDigitalLog;

namespace CMM
{
    public class TLRStreamingToolReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 266;
        public const int MasterTableID = 636;
        /*************************************************************************/

        public int TLRStreamingToolReportID = 0;

        public string ReportName = "";
        public string ReportLink = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string RemovedBy = "";
        public string DAteRemoved = "";


        /*************************************************************************/
        public TLRStreamingToolReport()
        { }

        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TLRStreamingToolReport.LoadRecord(" + function + ")";
            try
            {
                this.TLRStreamingToolReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TLRStreamingToolReportID", localFunction));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", localFunction);
                this.ReportLink = DatabaseConnect.DataRowField(row, "ReportLink", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DAteRemoved = DatabaseConnect.DataRowField(row, "DAteRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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

        public static TLRStreamingToolReport GetMostRecentReport()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TLRStreamingToolReport.GetMostRecentReport()";
            TLRStreamingToolReport report = new TLRStreamingToolReport();
            try
            {

                data.StoredProcedure = "TLRStreamingToolReport_Process";
                data.AddParam("@Type", "tlr-streaming-tool-report-current-report");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    report.LoadRecord(row, localFunction);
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

            return report;
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ReportName))
            {
                return CMM.JSON.jsonWrite(false, "Please give the report a name");
            }

            if (string.IsNullOrEmpty(this.ReportLink))
            {
                return CMM.JSON.jsonWrite(false, "Please give a valid link");
            }

            try
            {
                data.StoredProcedure = "TLRStreamingToolReport_Process";
                data.AddParam("@Type", "tlr-streaming-tool-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@ReportLink", this.ReportLink);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TLRStreamingToolReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TLRStreamingToolReportID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TLRStreamingToolReportID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Report");
            }

        }

        public class Connect
        {
            //****************************************************************************************************************
            //                                             ACCESS AND PERMISSIONS
            //****************************************************************************************************************
            #region

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TLRStreamingToolReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                //if they have access
                if ((personnel.TLRStreamingToolAccess))
                {
                    return true;
                }


                return false;
            }

          
            public static CMM.Station[] FullStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] list = new CMM.Station[0];
                string localFunction = "TLRStreamingTool.FullStationList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "TLRStreamingTool_Processes";
                    data.AddParam("@Type", "voice-track-report-full-station-list");
                    dt = data.GetData(true, localFunction);
                    list = new CMM.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.Station();
                        list[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;
            }
            public static CMM.Station[] StationPermissionList(Personnel personnel, CMM.Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);

                //return the list
                return filteredStationList;

            }
            #endregion

        }
    }
}
