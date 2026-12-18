using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class SocialDashboard
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 193;
        /*************************************************************************/

        public const int MasterTableID = 444;

        public int SocialDashboardID = 0;
        public string ReportName = "";
        public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;

        //
        public bool ShowReport = false;

        public SocialDashboard() { }
        public SocialDashboard(int SocialDashboardID)
        {
            string localFunction = "SocialDashboard()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SocialDashboard_Process";
                data.AddParam("@Type", "zip-code-performance-report-information");
                data.AddParam("@SocialDashboardID", SocialDashboardID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "SocialDashboard.LoadRecord()";

            try
            {
                this.SocialDashboardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialDashboardID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.FilePath = DatabaseConnect.DataRowField(row, "FilePath");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SocialDashboard.MasterTableID, fieldName, this.SocialDashboardID, fieldValue);
        }
        public static string Update(int SocialDashboardID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SocialDashboard record = new SocialDashboard(SocialDashboardID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "SocialDashboard.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SocialDashboard_Process";
                data.AddParam("@Type", "zip-code-performance-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@FilePath", this.FilePath);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.Execute();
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
                data.Dispose();
            }




        }
        


        //permissions
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SocialDashboard.CriticalMassMediaAppID);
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

            //if they have global access the have access to everything
            if (personnel.SocialDashboardAllAccess)
            {
                return true;
            }


            //if they have global access the have access to everything
            if (personnel.SocialDashboardAccess)
            {
                return true;
            }
            //otherwise they have don't have aaccess
            return false;
        }
        public static SocialDashboard[] FullReportList()
        {
            //this will load all the Reports
            string localFunction = "SocialDashboard.FullReportList";

            SocialDashboard[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SocialDashboard_Process";
                data.AddParam("@Type", "zip-code-performance-report-full-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new SocialDashboard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new SocialDashboard();
                    reportList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return reportList;
        }
        public static SocialDashboard[] FullPermissionReportList(Market[] validMarketList)
        {
            //get all the reports
            SocialDashboard[] reportList = FullReportList();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                //get the report
                SocialDashboard report = reportList[reportCounter];
                for (int marketCounter = 0; marketCounter < validMarketList.Length; marketCounter++)
                {
                    Market market = validMarketList[marketCounter];
                    if (report.MarketID == market.MarketID)
                    {
                        report.ShowReport = true;
                        break;
                    }
                }

            }

            //filter out all thee rports
            reportList = Array.FindAll(reportList, x => x.ShowReport == true);

            return reportList;

        }
        public static Market[] FulllMarktList()
        {
            //this gets all the available stations that have a report
            string localFunction = "SocialDashboard.FulllMarktList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SocialDashboard_Process";
                data.AddParam("@Type", "zip-code-performance-report-full-market-list");
                dt = data.GetData(true, localFunction);
                marketList = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    marketList[counter] = new Market();
                    marketList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return marketList;
        }
        public static Market[] MarketPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Market[] productMarketList = FulllMarktList();

            //now filter out the stations that the user has access to from the list of available stations
            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.SocialMediaHandleAllAccess);

            //return the list
            return filteredMarketList;
        }
        public static SocialDashboard[] GetReportList()
        {
            //get thye user
            int personnelID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(personnelID);
            SocialDashboard[] reportList = new SocialDashboard[0];

            int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
            return ReportListByMarket(personnel, marketID);

        }
        public static SocialDashboard[] ReportListByMarket(Personnel personnel, int marketID)
        {
            Market[] marketPermissionLIst = MarketPermissionList(personnel);
            marketPermissionLIst = Array.FindAll(marketPermissionLIst, x => x.MarketID == marketID);

            return FullPermissionReportList(marketPermissionLIst);
        }


        #endregion
        
    }
}
