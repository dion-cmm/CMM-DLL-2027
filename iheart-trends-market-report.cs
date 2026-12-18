


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;
using static CMM.TallyBookData.Schema;

namespace CMM
{
    public class IHeartTrendMarketReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 224;
        public const int MasterTableID = 616;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int IHeartTrendMarketReportID = 0;
        public string ReportName = "";
      //dion_Delete  public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int Week = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;

        public bool CurrentReport = false;

        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public IHeartTrendMarketReport() { }
        public IHeartTrendMarketReport(int iHeartTrendMarketReportID)
        {
            string localFunction = "IHeartTrendMarketReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-information");
                data.AddParam("@IHeartTrendMarketReportID", iHeartTrendMarketReportID);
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

        public IHeartTrendMarketReport(int nielsenMarketID, int nielsenCalendarID)
        {
            string localFunction = "IHeartTrendMarketReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-by-market-calendar");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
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
            string localFunction = "IHeartTrendMarketReport.LoadRecord()";

            try
            {
                this.IHeartTrendMarketReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendMarketReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Week = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Week"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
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
            CMM.Data.UpdateField(IHeartTrendMarketReport.MasterTableID, fieldName, this.IHeartTrendMarketReportID, fieldValue);
        }
        public static string Update(int IHeartTrendMarketReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartTrendMarketReport record = new IHeartTrendMarketReport(IHeartTrendMarketReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public void Add()
        {
            CMM.Market cmmMarket = new Market(this.MarketID);
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(cmmMarket.NielsenMarketID);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    this.AddPPM();
                    break;
                default:
                    this.AddDiary();
                    break;
            }
        }
        public void AddPPM()
        {
            string localFunction = "IHeartTrendMarketReport.Add()";
          
            DatabaseConnect data = new DatabaseConnect();


            try
            {

                //9.23.26
                //if there isn't a nielsen calendar ID
                if (this.NielsenCalendarID == 0)
                {
                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(this.Year, this.Month, 99);
                    this.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                }

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.IHeartTrendMarketReportID = data.NewID();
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
        public void AddDiary()
        {
            string localFunction = "IHeartTrendMarketReport.AddDiary()";

            DatabaseConnect data = new DatabaseConnect();

            //9.23.26
            //if there isn't a nielsen calendar ID
            if (this.NielsenCalendarID == 0)
            {
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(this.Year, this.Month, 99);
                this.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
            }
            try
            {

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-add-diary-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.IHeartTrendMarketReportID = data.NewID();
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
            string localFunction = "IHeartTrendMarketReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-remove-report");
                data.AddParam("@IHeartTrendMarketReportID", this.IHeartTrendMarketReportID);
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
        /************************************************/

        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static IHeartTrendMarketReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            IHeartTrendMarketReport[] reportList = CurrentFullBookReportList();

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
                IHeartTrendMarketReport noFoundReport = new IHeartTrendMarketReport();
                return noFoundReport;
            }

        }

        /*----------------------------------------------------------------------------*/
        public static IHeartTrendMarketReport[] CurrentWeeklyReportList()
        {
            string localFunction = "IHeartTrendMarketReport.CurrentWeeklyReportList";

            IHeartTrendMarketReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-current-weekly-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendMarketReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendMarketReport();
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
        public static IHeartTrendMarketReport[] CurrentWeeklyReportList(CMM.Personnel personnel)
        {
            IHeartTrendMarketReport[] reportList = CurrentWeeklyReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = IHeartTrendMarketReport.GetPermissionMarketListFullBook(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.IHeartTrendMarketReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < permissionMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = permissionMarketList[marketCounter];

                    if (cmmMarket.MarketID == report.MarketID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord);


            return reportList;
        }
        public static IHeartTrendMarketReport[] AllWeeklyReportList()
        {
            string localFunction = "IHeartTrendMarketReport.AllWeeklyReportList";

            IHeartTrendMarketReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-full-weekly-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendMarketReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendMarketReport();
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
        public static IHeartTrendMarketReport[] CurrentFullBookReportList()
        {
            string localFunction = "IHeartTrendMarketReport.CurrentFullBookReportList";

            IHeartTrendMarketReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-current-full-book-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendMarketReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendMarketReport();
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
        public static IHeartTrendMarketReport[] CurrentFullBookReportList(CMM.Personnel personnel)
        {
            IHeartTrendMarketReport[] reportList = CurrentFullBookReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = IHeartTrendMarketReport.GetPermissionMarketListFullBook(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.IHeartTrendMarketReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < permissionMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = permissionMarketList[marketCounter];

                    if (cmmMarket.MarketID == report.MarketID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord);


            return reportList;
        }

        public static IHeartTrendMarketReport[] AllFullBookReportList()
        {
            string localFunction = "IHeartTrendMarketReport.AllFullBookReportList";

            IHeartTrendMarketReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-full-full-book-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendMarketReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendMarketReport();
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
            string localFunction = "IHeartTrendMarketReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-weekly-available-market-list");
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
            string localFunction = "IHeartTrendMarketReport.GetAvailableMarketListFulBook";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendMarketReport_Process";
                data.AddParam("@Type", "iheart-trend-market-report-full-book-available-market-list");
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


        /*----------------------------------------------------------------------------*/
        public static IHeartTrendMarketReport[] GetAvailableDownloadList(Personnel personnel, int reportType, int viewType, int marketID)
        {
            IHeartTrendMarketReport[] reportList = new IHeartTrendMarketReport[0];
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
                            reportList = IHeartTrendMarketReport.CurrentFullBookReportList(personnel);
                            break;
                        case 2: //All
                                //get list of reports that can be donwloaded (not permission based)
                            reportList = IHeartTrendMarketReport.AllFullBookReportList();
                            break;
                    }
                    break;
                case 2: //weekly
                    filteredMarketList = GetPermissionMarketListWeekly(personnel);
                    switch (viewType)
                    {
                        case 1: //Current
                            reportList = IHeartTrendMarketReport.CurrentWeeklyReportList(personnel);
                            break;
                        case 2: //All
                                //get list of reports that can be donwloaded (not permission based)
                            reportList = IHeartTrendMarketReport.AllWeeklyReportList();
                            break;
                    }
                    break;               
            }


            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                IHeartTrendMarketReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = filteredMarketList[marketCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (report.MarketID != marketID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (report.ValidRecord)
                        {
                            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true, personnel.AllowPreReleaseDataAccess);
                            report.ValidRecord = reportAccessible;
                        }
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

        /*----------------------------------------------------------------------------*/
        public static IHeartTrendMarketReport FindReportWeekly(IHeartTrendMarketReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IHeartTrendMarketReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            IHeartTrendMarketReport noReport = new IHeartTrendMarketReport();
            return noReport;
        }
        public static IHeartTrendMarketReport FindReportFullBook(IHeartTrendMarketReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IHeartTrendMarketReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                        return report;                    
                }
            }


            //if we get here, we don't have a report
            IHeartTrendMarketReport noReport = new IHeartTrendMarketReport();
            return noReport;
        }
        #endregion


        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Market[] GetPermissionMarketListFullBook(CMM.Personnel personnel)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            CMM.Market[] marketList = GetAvailableMarketListFullBook();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(marketList, personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess, cmmApp);
            return filteredMarketList;
        }
        public static Market[] GetPermissionMarketListWeekly(CMM.Personnel personnel)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            CMM.Market[] marketList = GetAvailableMarketListWeekly();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(marketList, personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess, cmmApp);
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
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook, bool allowPreRelease = false)
        {
            bool isMonthlyReport = false;

            //if it's not a diary market, then all the reports are full book
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                fullBook = true;
                isMonthlyReport = true;
            }

            if (this.Week == 0)
            {
                isMonthlyReport = true;
            }

            //if it's not a full book then can show it
            if ((!fullBook) && (!this.CurrentReport))
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = false;
            if ((this.CurrentReport) && (this.Week==4))
            {
                allowRelease = nielsenMarket.AllowMarketReleaseGroup4(this.NielsenCalendarID, allowPreRelease);
            }
            else
            {
                allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, isMonthlyReport, allowPreRelease);
            }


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
        public static IHeartTrendMarketReport[] ValidateReports(IHeartTrendMarketReport[] reportList = null)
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
                IHeartTrendMarketReport report = reportList[counter];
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
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(IHeartTrendMarketReport.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }


        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/

    }
}
