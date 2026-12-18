


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class IACTrendReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 257;
        public const int MasterTableID = 617;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int IACTrendReportID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int Week = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public IACTrendReport() { }
        public IACTrendReport(int iacTrendReportID)
        {
            string localFunction = "IACTrendReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-information");
                data.AddParam("@IACTrendReportID", iacTrendReportID);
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
            string localFunction = "IACTrendReport.LoadRecord()";

            try
            {
                this.IACTrendReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACTrendReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACTrendReport.MasterTableID, fieldName, this.IACTrendReportID, fieldValue);
        }
        public static string Update(int IACTrendReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IACTrendReport record = new IACTrendReport(IACTrendReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "IACTrendReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-add");
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@ReportName", this.ReportName);
                this.IACTrendReportID = data.NewID();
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

        public void Remove()
        {
            string localFunction = "IACTrendReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-remove-report");
                data.AddParam("@IACTrendReportID", this.IACTrendReportID);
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
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static IACTrendReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            IACTrendReport[] reportList = CurrentFullBookReportList();

            //filter out data
            reportList = Array.FindAll(reportList, x => x.MarketID == cmmMarketID);
            reportList = Array.FindAll(reportList, x => x.Month == bookMonth);
            reportList = Array.FindAll(reportList, x => x.Year == bookYear);

            if (reportList.Length > 0)
            {
                return reportList[0];
            }
            else
            {
                IACTrendReport noFoundReport = new IACTrendReport();
                return noFoundReport;
            }

        }

        /*----------------------------------------------------------------------------*/
        public static IACTrendReport[] CurrentWeeklyReportList()
        {
            string localFunction = "IACTrendReport.CurrentReportList";

            IACTrendReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-report-current-weekly-list");
                dt = data.GetData(true, localFunction);
                reportList = new IACTrendReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IACTrendReport();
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
        public static IACTrendReport[] AllWeeklyReportList()
        {
            string localFunction = "IACTrendReport.AllWeeklyReportList";

            IACTrendReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-report-full-weekly-list");
                dt = data.GetData(true, localFunction);
                reportList = new IACTrendReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IACTrendReport();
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
        /*----------------------------------------------------------------------------*/

        /*----------------------------------------------------------------------------*/
        public static IACTrendReport[] CurrentFullBookReportList()
        {
            string localFunction = "IACTrendReport.CurrentFullBookReportList";

            IACTrendReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-report-current-fullbook-list");
                dt = data.GetData(true, localFunction);
                reportList = new IACTrendReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IACTrendReport();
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
        public static IACTrendReport[] AllFullBookReportList()
        {
            string localFunction = "IACTrendReport.AllFullBookReportList";

            IACTrendReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-report-full-fullbook-list");
                dt = data.GetData(true, localFunction);
                reportList = new IACTrendReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IACTrendReport();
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
        /*----------------------------------------------------------------------------*/

        /*----------------------------------------------------------------------------*/
        public static Market[] GetAvailableMarketListWeekly()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "IACTrendReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-weekly-available-market-list");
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
        public static Market[] GetAvailableMarketListFullBook()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "IACTrendReport.GetAvailableMarketListFulBook";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IACTrendReport_Process";
                data.AddParam("@Type", "iac-trend-report-current-available-market-list");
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
        /*----------------------------------------------------------------------------*/

        public static IACTrendReport[] GetAvailableDownloadList(Personnel personnel, int reportType, int viewType, int marketID)
        {
            IACTrendReport[] reportList = new IACTrendReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            Market[] filteredMarketList = null;


            switch (reportType)
            {
                case 1: //full
                    filteredMarketList = GetPermissionMarketListFullBook(personnel);
                    switch (viewType)
                    {
                        case 1: //Current
                            reportList = IACTrendReport.CurrentFullBookReportList();
                            break;
                        case 2: //All
                                //get list of reports that can be donwloaded (not permission based)
                            reportList = IACTrendReport.AllFullBookReportList();
                            break;
                    }
                    break;
                case 2: //weekly
                    filteredMarketList = GetPermissionMarketListWeekly(personnel);
                    switch (viewType)
                    {
                        case 1: //Current
                            reportList = IACTrendReport.CurrentWeeklyReportList();
                            break;
                        case 2: //All
                                //get list of reports that can be donwloaded (not permission based)
                            reportList = IACTrendReport.AllWeeklyReportList();
                            break;
                    }
                    break;
            }

            //if we have a specific market, filter it out now
            if (marketID > 0)
            {
                reportList = Array.FindAll(reportList, x => x.MarketID == marketID);
            }

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                IACTrendReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = filteredMarketList[marketCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        report.ValidRecord = true;


                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                        bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
                        report.ValidRecord = reportAccessible;
                    
                    }
                }
            }

            //filter out the good reports
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //make sure all the reports are good
            reportList = ValidateReports(reportList);


            //return the list
            return reportList;
        }
        public static IACTrendReport FindReport(IACTrendReport[] reportList, CMM.Market cmmMarket, CMM.NielsenMarket nielsenMarket, bool isFullBook, bool checkForRelease = true)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IACTrendReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    if (checkForRelease)
                    {
                        bool allowAccess = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);

                        if (allowAccess)
                        {
                            return report;
                        }
                    }
                    else
                    {
                        return report;

                    }

                }
            }


            //if we get here, we don't have a report
            IACTrendReport noReport = new IACTrendReport();
            return noReport;
        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Market[] GetPermissionMarketListFullBook(CMM.Personnel personnel)
        {
            CMM.Market[] marketList = GetAvailableMarketListFullBook();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);
            return filteredMarketList;
        }
        public static Market[] GetPermissionMarketListWeekly(CMM.Personnel personnel)
        {
            CMM.Market[] marketList = GetAvailableMarketListWeekly();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);
            return filteredMarketList;
        }
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /* DOWNLOOAD LINK */
        /*************************************************************************/
        #region
        public string GetDownloadLink()
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }
            return link;
        }

        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook)
        {
            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, true);

            if (allowRelease)
            {
                return this.GetDownloadLink();
            }
            else
            {
                return "";
            }
        }
        /*************************************************************************/
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static IACTrendReport[] ValidateReports(IACTrendReport[] reportList = null)
        {
            //get reference to app
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            //get num months
            int numMonths = cmmApp.KeepReportsNumMonths;


            //get all the reports
            if (reportList == null)
            {
                reportList = AllFullBookReportList();
            }

            //if we don't have a number of months, then we are done
            if (numMonths <= 0)
            {
                return reportList;
            }

            //get the recent calendar
            NielsenCalendar currentCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

            //get reference
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

            //loop through each record and validate
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IACTrendReport report = reportList[counter];
                report.ValidRecord = false;

                bool validReport = true;
                string filePath = "";
                bool fileExists = false;

                int personnelFileDownloadID = report.PersonnelFileDownloadID;
                if (personnelFileDownloadID == 0)
                {
                    validReport = false;
                }
                else
                {
                    //let's make sure the path exists
                    fileDownloadLog = new FileDownloadLog(report.PersonnelFileDownloadID);
                    filePath = fileDownloadLog.FilePath();

                    fileExists = Functions.FileExists(filePath);

                    //if the file doesn't exists then it's a bad file
                    if (!fileExists)
                    {
                        validReport = false;
                    }
                }

                //if we still think it's a valid, then check the range
                if (validReport)
                {
                    validReport = ValidateReport.IsValidReport(currentCalendar, report.Year, report.Month, numMonths);
                }

                if (!validReport)
                {

                    //remove the record
                    report.Remove();

                    //remove the file (if it exists)
                    if (fileExists)
                    {
                        Functions.FileRemove(filePath);
                    }
                }
                else
                {
                    report.ValidRecord = true;
                }

            }


            reportList = Array.FindAll(reportList, x => x.ValidRecord);

            return reportList;

        }
        #endregion
        /*************************************************************************/

        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(IACTrendReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.IACReportAllAccess))
                {
                    return true;
                }

                return false;

            }
            /*************************************************************************/


        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/


    }
}
