using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class InsightReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 18;
        public const int MasterTableID = 282;
        /*************************************************************************/

        #region
        /*************************************************************************/
        public int InsightReportID = 0;
         public string ReportName = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int NielsenCalendarID = 0;
        public bool NewReportEmailSent = false;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        public bool ShowReport = false;
        public bool ValidRecord = false;
        /*************************************************************************/
        #endregion

        #region
        /*************************************************************************/
        public InsightReport() { }
        public InsightReport(int insightReportID)
        {
            string localFunction = "InsightReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "insight-report-information");
                data.AddParam("@InsightReportID", insightReportID);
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
            string localFunction = "InsightReport.LoadRecord()";

            try
            {
                this.InsightReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InsightReportID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.NewReportEmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewReportEmailSent"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));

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
        #endregion

        #region
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(InsightReport.MasterTableID, fieldName, this.InsightReportID, fieldValue);
        }
        public static string Update(int insightReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            InsightReport record = new InsightReport(insightReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "InsightReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "insight-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.InsightReportID = data.NewID();

                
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
            string localFunction = "InsightReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "insight-report-remove");
                data.AddParam("@InsightReportID", this.InsightReportID);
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
        /*************************************************************************/
        #endregion

        #region
        /*************************************************************************/
        public static InsightReport[] GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            InsightReport[] reportList = CurrentReportList();
            CMM.Station[] stationList = CMM.Market.StationList(cmmMarketID);
            //filter out data
            reportList = Array.FindAll(reportList, x => x.Month == bookMonth);
            reportList = Array.FindAll(reportList, x => x.Year == bookYear);


            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                InsightReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            if (reportList.Length > 0)
            {
                return reportList;
            }
            else
            {
                InsightReport[] noFoundReport = new InsightReport[0];
                return noFoundReport;
            }

        }
        public static InsightReport[] CurrentReportList()
        {
            string localFunction = "InsightReport.CurrentReportList";

            InsightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new InsightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new InsightReport();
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
        public static InsightReport[] AllReportList()
        {
            //this gets all the reports that are available for download
            //based on release time and if report has been created
            string localFunction = "InsightReport.AllReportList";

            InsightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new InsightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new InsightReport();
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
        public static Station[] GetAvailableStationList()
        {
            //this gets all the available stations that currently have a report
            string localFunction = "InsightReport.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-available-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static InsightReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID, int formatID)
        {
            InsightReport[] reportList = new InsightReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = InsightReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = InsightReport.AllReportList();
                    break;
            }

            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            //now loop through each report and give access only to the ones that are available
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                InsightReport report = reportList[counter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < filteredStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = filteredStationList[stationCounter];

                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (cmmStation.MarketID != marketID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (formatID > 0)
                        {
                            if (cmmStation.FormatID != formatID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (report.ValidRecord)
                        {
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

                            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
                            report.ValidRecord = reportAccessible;
                        }
                    }


                }
            }

            //filter out the good reports
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //make sure we validate the reports (files exists, etc)
            reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }
        public static InsightReport[] FilterReportListByMarket(InsightReport[] reportList, int cmmMarketID, int nielsenMarketID, CMM.Station[] cmmStationList = null)
        {
            //get the market
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            bool isFullBook = NielsenCalendar.IsFullBook();


            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                InsightReport report = reportList[counter];
                report.ValidRecord = false;

                CMM.Station findStation = CMM.Station.FindStation(cmmStationList, report.StationID);

                if (findStation.MarketID == cmmMarketID)
                {
                    report.ValidRecord = true;
                }

                //for these reports, they aren't released until the data is released, so don't need to 
                //verify with market release time
               
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);


            //make sure we validate the reports (files exists, etc)
            reportList = ValidateReports(reportList);

            return reportList;
        }
        public static InsightReport Find(InsightReport[] reportList, int stationID)
        {

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                CMM.InsightReport insightReport = reportList[counter];
                if (insightReport.StationID == stationID)
                {
                    return insightReport;
                }
            }

            InsightReport noReport = new InsightReport();
            return noReport;

        }
        /*************************************************************************/
        #endregion


        #region
        /*************************************************************************/
        public static Station[] GetPermissionStationList(CMM.Personnel personnel)
        {
            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            return filteredMarketList;

        }
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);
            Format[] filteredFormatList = CMM.Format.ListFromStationList(filteredStationList);
            return filteredFormatList;

        }
        /*************************************************************************/
        #endregion


        /*************************************************************************/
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
        /*************************************************************************/




        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static InsightReport[] ValidateReports(InsightReport[] reportList = null)
        {
            //get reference to app
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            //get num months
            int numMonths = cmmApp.KeepReportsNumMonths;


            //get all the reports
            if (reportList == null)
            {
               reportList = CMM.InsightReport.AllReportList();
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
                InsightReport report = reportList[counter];
                report.ValidRecord = false;

                bool validReport = true;
                string filePath = "";
                bool fileExists = false;

                int personnelFileDownloadID = report.PersonnelFileDownloadID;

                if (personnelFileDownloadID == 1076397)
                {
                    Console.Write("here");
                }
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



        /*************************************************************************/
        /* FOLDERS */
        /*************************************************************************/
        #region
        public static string DropFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);

            return folder;
        }
        public static string ProcessedFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = DropFolder(cmmApp);
            folder += "_Processed\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string BadFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = DropFolder(cmmApp);
            folder += "_BadFiles\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string ReportFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;
        }
        public static string SkunksFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.SkunksFolderGlobalSettingID);

            return folder;
        }
        #endregion
        /*************************************************************************/



        public static InsightReport DION_DELETE_Find(string filePath)
        {
            string localFunction = "InsightReport.Find()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            InsightReport insightReport = new InsightReport();

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "insight-report-find-report");
                data.AddParam("@FilePath", filePath);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    insightReport.LoadRecord(row);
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

            return insightReport;



        }
        public static int GetMonthByPhase(int monthNumber, int phaseNumber)
        {
            if (phaseNumber == 0)
            {
                return monthNumber;
            }

            switch (monthNumber)
            {
                case 100:   //winte3r
                    switch (phaseNumber)
                    {
                        case 1:
                            monthNumber = 1;//jan
                            break;
                        case 2:
                            monthNumber = 2;//feb
                            break;
                        case 3:
                            monthNumber = 3; //marc
                                break;                                
                    }

                    break;
                case 101:  //spring
                    switch (phaseNumber)
                    {
                        case 1:
                            monthNumber =4;//apr
                            break;
                        case 2:
                            monthNumber = 5;//may
                            break;
                        case 3:
                            monthNumber = 6; //jun
                                break;
                    }
                    break;
                case 102: //summer
                    switch (phaseNumber)
                    {
                        case 1:
                            monthNumber = 7;//jul
                            break;
                        case 2:
                            monthNumber = 8;//aug
                            break;
                        case 3:
                            monthNumber = 9; //sept
                                break;
                    }
                    break;
                case 103: //fall
                    switch (phaseNumber)
                    {
                        case 1:
                            monthNumber = 10;//oct
                            break;
                        case 2:
                            monthNumber =11;//nov
                            break;
                        case 3:
                            monthNumber = 12; //dec
                                break;
                    }
                    break;
            }

            return monthNumber;
        }


    

        //permissions
    
        public static InsightReport[] FullReportList()
        {
            //this will load all the Reports
            string localFunction = "InsightReport.FullReportList";

            InsightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-full-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new InsightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new InsightReport();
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
        public static InsightReport[] FullPermissionReportList(Station[] validStationList)
        {
            //get all the reports
            InsightReport[] reportList = FullReportList();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                //get the report
                InsightReport report = reportList[reportCounter];
                for (int stationCounter = 0; stationCounter < validStationList.Length; stationCounter++)
                {
                    Station station = validStationList[stationCounter];
                    if (report.StationID == station.StationID)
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
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "InsightReport.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-full-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static InsightReport MostRecentReport()
        {
            string localFunction = "InsightReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            InsightReport recentReport = new InsightReport();
            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-most-recent-report-date");
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    recentReport.LoadRecord(row);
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
            return recentReport;

        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            //return the list
            return filteredStationList;
        }
        public static InsightReport[] GetReportList()
        {
            //get thye user
            int personnelID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(personnelID);
            InsightReport[] reportList = new InsightReport[0];

            string showType = CMM.Functions.FormData("ShowType");

            switch (showType)
            {
                case "station":
                    int stationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
                    reportList = ReportListByStation(personnel, stationID);
                    break;
                case "format":
                    int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                    reportList = ReportListByFormat(personnel, formatID);
                    break;
                case "market":
                    int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                    reportList  = ReportListByMarket(personnel, marketID);
                    break;
            }


            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                InsightReport report = reportList[reportCounter];
                report.ValidRecord = false;

            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            return reportList;
        }
        public static InsightReport[] ReportListByStation(Personnel personnel, int stationID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.StationID == stationID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static InsightReport[] ReportListByFormat(Personnel personnel, int formatID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.FormatID == formatID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static InsightReport[] ReportListByMarket(Personnel personnel, int marketID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.MarketID == marketID);

            return FullPermissionReportList(stationPermissionList);
        }


        public static InsightReport[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            InsightReport[] theList = null;
            int counter = 0;
            string localFunction = "InsightReport.AffectedByStation";
            try
            {
                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@type", "nielsen-insight-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new InsightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new InsightReport();
                    theList[counter].LoadRecord(row);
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
                dt.Dispose();
            }

            return theList;
        }
        //Send Email Updates
        public static InsightReport[] ListOfNewReports()
        {
            //this will load all the Reports
            string localFunction = "InsightReport.ListOfNewReports";

            InsightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenInsightReport_Process";
                data.AddParam("@Type", "nielsen-insight-list-of-new-reports");
                dt = data.GetData(true, localFunction);
                reportList = new InsightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new InsightReport();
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
       

        public static string AuditList()
        {
            InsightReport recentNielsenInsight = MostRecentReport();

            string recentDate = "";
            switch (recentNielsenInsight.Month)
            {
                case 13:
                    recentDate = "12/31/" + recentNielsenInsight.Year;
                    break;
                case 99: //year
                    recentDate = "12/31/" + recentNielsenInsight.Year;
                    break;
                case 101: //spring
                    recentDate = "4/30/" + recentNielsenInsight.Year;
                    break;
                case 103: //fall
                    recentDate = "4/30/" + recentNielsenInsight.Year;
                    break;
                case 100: //??
                    recentDate = "4/30/" + recentNielsenInsight.Year;
                    break;
                default:
                    recentDate = recentNielsenInsight.Month + "/1/" + recentNielsenInsight.Year;
                    break;
            }

            CMM.Station[] stationList = FullStationList();

            string auditList = "";

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                InsightReport[] stationReportList = AffectedByStation(cmmStation.StationID);

                if (stationReportList.Length > 0)
                {
                    InsightReport stationReport = stationReportList[0];

                    string reportDate = "";
                    switch (recentNielsenInsight.Month)
                    {
                        case 13:
                            reportDate = "12/31/" + stationReport.Year;
                            break;
                        case 99: //year
                            reportDate = "12/31/" + stationReport.Year;
                            break;
                        case 101: //spring
                            reportDate = "4/30/" + stationReport.Year;
                            break;
                        case 103: //fall
                            reportDate = "4/30/" + stationReport.Year;
                            break;
                        case 100: //??
                            reportDate = "4/30/" + stationReport.Year;
                            break;
                        default:
                            reportDate = stationReport.Month + "/1/" + stationReport.Year;
                            break;

                    }

                    int dateDiff = Functions.cmm_dateDiff(recentDate, reportDate, "d");

                    if ((dateDiff >= 1) && (dateDiff <= 366))
                    {
                        string monthName = Functions.GetMonthName(stationReport.Month);

                        auditList += cmmStation.StationName + " - " + monthName + " " + stationReport.Year + "<br>";
                    }

                }
            }

            return auditList;

        }
        public class ReadFiles
        {
            public static void ProcessFiles()
            {
                //some variables
                CMM.Station cmmStation = new Station();
                int monthNumber = 0;
                int year = 0;
                string badFileList = "";
                bool validFile = false;
                string marketCode = "";
                string monthName = "";
                string stationName = "";
                string reportType = "";  //M = monthly; Y-Yearly                                        
                string reportName = "";
                string monthYearFolder = "";
                string reportMonthYearFolder = "";
                string reportFinalFullname = "";
                string badFilesFinalFolder = "";
                string parseFileName = "";
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(InsightReport.CriticalMassMediaAppID); 
                cmmApp.UpdateLastAccessed();

                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //if we don't allow processing then abort
                if (!cmmApp.AllowProcessing())
                {
                    cmmApp.TagStartingProcess();
                    cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmApp.UpdateProcessingLog();
                    cmmApp.TagFinishedProcess();
                    cmmApp.UpdateProcessingLog(true, true);
                    return ;
                }

                //tag the starting process
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process has started";
                cmmApp.UpdateProcessingLog();
                #endregion

                //first get a list of folders
                string dropFolder = CMM.InsightReport.DropFolder(cmmApp);
                string reportfolder = CMM.InsightReport.ReportFolder(cmmApp);
                string badFilesFolder = CMM.InsightReport.BadFilesFolder(cmmApp);

                /********************************************************************/
                //look at the first option of files (MINR_*.PDF)
                /********************************************************************/
                #region
                string[] fileEntries = Directory.GetFiles(dropFolder, "MINR_*.PDF");

                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();

                }

                foreach (string fullFileName in fileEntries)
                {
                    FileInfo fileInfo = new FileInfo(fullFileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, "minr_", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, ".pdf", ""); //get rid of the .pdf extension

                    //split out the name
                    string[] fileNameSplit = Functions.Split(parseFileName, "_");

                    marketCode = fileNameSplit[0];
                    reportType = CMM.Functions.UpperCase(fileNameSplit[1]);

                    switch (reportType)
                    {
                        case "Y": //yearly                       
                            year = Functions.cmm_cint(fileNameSplit[2]);
                            stationName = fileNameSplit[3];
                            monthNumber = 99; //make 99 so it sorts

                            if (fileNameSplit.Length == 5)
                            {
                                switch (fileNameSplit[4])
                                {
                                    case "f1":
                                        monthNumber = 103;
                                        break;
                                    case "s1":
                                        monthNumber = 101;
                                        break;

                                }

                                monthName = Functions.GetMonthName(monthNumber);
                            }

                            break;
                        case "M": //Monthly                       
                            year = Functions.cmm_cint(fileNameSplit[2]);
                            monthNumber = CMM.Functions.cmm_cint(fileNameSplit[3]);
                            monthName = Functions.GetMonthName(monthNumber);
                            stationName = fileNameSplit[4];
                            break;
                    }

                    //build station name and find the station ID
                    cmmStation = Station.FindStationExact_V2(stationName);
                    if (cmmStation.StationID == 0)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad Station<br>";
                    }

                    if ((validFile) && (monthNumber <= 0))
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad Month<br>";
                    }

                    if (validFile)
                    {
                        //based on the report type, we need to do some renaming
                        switch (reportType)
                        {
                            case "Y":
                                if (!string.IsNullOrEmpty(monthName))
                                {
                                    monthYearFolder = year + "-" + CMM.Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                                    reportName = monthName + " " + year + " " + cmmStation.StationName + " Insight Report";
                                }
                                else
                                {
                                    monthYearFolder = year + "\\";
                                    reportName = "Yearly " + year + " " + cmmStation.StationName + " Insight Report";
                                }
                                break;
                            case "M":
                                monthYearFolder = year + "-" + CMM.Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                                reportName = monthName + " " + year + " " + cmmStation.StationName + " Insight Report";
                                break;
                        }

                        //add the month year folder
                        reportMonthYearFolder = reportfolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);
                        reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                        //get the calendar
                        CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);

                        InsightReport addRecord = new InsightReport();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = monthNumber;
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.InsightReportID > 0)
                        {
                            string fildDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.InsightReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.InsightReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fildDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);
                            /**************************************************************/
                            /* Tag Single File Build */
                            /**************************************************************/
                            #region
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion

                        }
                        else
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | No Download ID<br>";
                        }
                    }   
                    
                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }
                }
                #endregion

                /********************************************************************/
                /*now read regular files (Diary Monthly Radio Insights.pdf) */
                /********************************************************************/
                #region
                fileEntries = Directory.GetFiles(dropFolder, "*Diary Monthly Radio Insights.pdf");
                if ((fileEntries.Length > 0) && (cmmMarketList == null))
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();

                }
                foreach (string fullFileName in fileEntries)
                {
                    FileInfo fileInfo = new FileInfo(fullFileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = CMM.Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "diary monthly radio insights.pdf", "")); //get rid of tha

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, " ");

                    string tempMonth = fileNameSplit[0];
                    monthNumber = Functions.GetMonthNumber(tempMonth);

                    year = Functions.cmm_cint(fileNameSplit[1]);
                   
                    //phase [2]
                    int phaseNumber = CMM.Functions.cmm_cint(fileNameSplit[3]);

                    monthNumber = GetMonthByPhase(monthNumber, phaseNumber);
                    monthName = Functions.GetMonthName(monthNumber);

                    //let's figure out the station name                
                    stationName = fileNameSplit[fileNameSplit.Length - 1];
                    
                    //let's try and find the station
                    cmmStation = Station.FindStationExact_V2(stationName);

                    if (cmmStation.StationID == 0)
                    {
                        if (cmmStation.StationID == 0)
                        {
                            stationName = fileNameSplit[fileNameSplit.Length - 2] + " " + fileNameSplit[fileNameSplit.Length - 1];
                            cmmStation = Station.FindStationExact_V2(stationName);

                        }
                        if (cmmStation.StationID == 0)
                        {

                            validFile = false;
                            badFileList += fileInfo.Name + " | Bad Station<br>";
                        }
                    }

                    if ((validFile) & (monthNumber <= 0))
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad Month<br>";
                    }

                    if (validFile)
                    {
                        //build the report name
                        reportName = monthName + " " + year + " " + cmmStation.StationName + " Insight Report";

                        //build the file structure
                        monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        reportMonthYearFolder = reportfolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);
                        reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                        //get calendar
                        CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);

                        ///add the record
                        InsightReport addRecord = new InsightReport();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = monthNumber;
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.InsightReportID > 0)
                        {
                            string fildDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.InsightReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.InsightReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fildDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);

                            /**************************************************************/
                            /* Tag Single File Build */
                            /**************************************************************/
                            #region
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion
                        }
                        else
                            {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Couldn't add download log<br>";  
                        }
                    }


                    //if the file is bad, then move to bad folder
                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }
                }
                #endregion

                /********************************************************************/
                /*now read regular files (Insight Report.pdf) */
                /********************************************************************/
                #region
                fileEntries = Directory.GetFiles(dropFolder, "*Insight Report.pdf");
                if ((fileEntries.Length > 0) && (cmmMarketList == null))
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();

                }
                foreach (string fullFileName in fileEntries)
                {
                    FileInfo fileInfo = new FileInfo(fullFileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = CMM.Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "insight report.pdf", "")); //get rid of tha

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, " ");

                    //get the month
                    string tempMonth = fileNameSplit[0];
                    monthNumber = Functions.GetMonthNumber(tempMonth);
                    monthName = Functions.GetMonthName(monthNumber);

                    //yeaer
                    year = Functions.cmm_cint(fileNameSplit[1]);

                    //let's figure out the station                 
                    stationName = fileNameSplit[fileNameSplit.Length - 1];
                    cmmStation = CMM.Station.FindStationExact_V2(stationName);

                    //validate the file
                    #region
                    if (cmmStation.StationID == 0)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad Station<br>";
                    }

                    if ((validFile) & (monthNumber <= 0))
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad Month<br>";
                    }
                    #endregion


                    if (validFile)
                    {

                        //build the report name
                        reportName = monthName + " " + year + " " + cmmStation.StationName + " Insight Report";

                        //build the file structure
                        monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        reportMonthYearFolder = reportfolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);
                        reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                        //get calendar
                        CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);

                        //add to the database
                        InsightReport addRecord = new InsightReport();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = monthNumber;
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.InsightReportID > 0)
                        {
                            string fildDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.InsightReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.InsightReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fildDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);

                            /**************************************************************/
                            /* Tag Single File Build */
                            /**************************************************************/
                            #region
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion
                        }
                        else
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Couldn't add download log<br>";
                        }
                    }


                    //if the file is bad, then move to bad folder
                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }

                }
                #endregion

                /********************************************************************/
                /* if we have bad files*/
                /********************************************************************/
                #region
                if (!string.IsNullOrEmpty(badFileList))
                {
                    #region                    
                    reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = cmmApp.BadFilesEmailRequestID;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", badFileList);
                    email.Message = Functions.cmm_replace(email.Message, "[NAMING_STRUCTURE]", cmmApp.FileNameStructure);
                    email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                    email.Send();
                    #endregion
                }
                #endregion

                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion
            }


        }

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                if (personnel.NielsenDataAllAccess)
                {
                    return true;
                }

                if (personnel.NielsendDataAccess)
                {
                    return true;
                }



                return false;
            }

        }
    }
}
