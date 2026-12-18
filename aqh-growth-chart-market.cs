using DocumentFormat.OpenXml.Drawing;
using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class AQHGrowthChartMarket
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 161;
        public const int MasterTableID = 651;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int AQHGrowthChartMarketID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        public bool ValidRecord = false;
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public AQHGrowthChartMarket() { }
        public AQHGrowthChartMarket(int aqhGrowthChartMarketID)
        {
            string localFunction = "AQHGrowthChartMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-information");
                data.AddParam("@AQHGrowthChartMarketID", aqhGrowthChartMarketID);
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
            string localFunction = "AQHGrowthChartMarket.LoadRecord()";

            try
            {
                this.AQHGrowthChartMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AQHGrowthChartMarketID"));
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
            CMM.Data.UpdateField(AQHGrowthChartMarket.MasterTableID, fieldName, this.AQHGrowthChartMarketID, fieldValue);
        }
        public static string Update(int AQHGrowthChartMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AQHGrowthChartMarket record = new AQHGrowthChartMarket(AQHGrowthChartMarketID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "AQHGrowthChartMarket.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                this.AQHGrowthChartMarketID = data.NewID();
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
            string localFunction = "AQHGrowthChartMarket.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-remove-report");
                data.AddParam("@AQHGrowthChartMarketID", this.AQHGrowthChartMarketID);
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
        public static AQHGrowthChartMarket GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            AQHGrowthChartMarket[] reportList = CurrentReportList();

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
                AQHGrowthChartMarket noFoundReport = new AQHGrowthChartMarket();
                return noFoundReport;
            }

        }
        public static AQHGrowthChartMarket[] CurrentReportList()
        {
            string localFunction = "AQHGrowthChartMarket.CurrentReportList";

            AQHGrowthChartMarket[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new AQHGrowthChartMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AQHGrowthChartMarket();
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
        public static AQHGrowthChartMarket[] AllReportList()
        {
            string localFunction = "AQHGrowthChartMarket.CurrentReportList";

            AQHGrowthChartMarket[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new AQHGrowthChartMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AQHGrowthChartMarket();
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
        public static Market[] GetAvailableMarketList()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "AQHGrowthChartMarket.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChartMarket_Process";
                data.AddParam("@Type", "aqh-growth-chart-market-report-available-market-list");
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
        public static AQHGrowthChartMarket[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            AQHGrowthChartMarket[] reportList = new AQHGrowthChartMarket[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = AQHGrowthChartMarket.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = AQHGrowthChartMarket.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                AQHGrowthChartMarket report = reportList[reportCounter];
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

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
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
        public static AQHGrowthChartMarket FindReport(AQHGrowthChartMarket[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                AQHGrowthChartMarket report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }

            //if we get here, we don't have a report
            AQHGrowthChartMarket noReport = new AQHGrowthChartMarket();
            return noReport;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel)
        {
            CMM.Market[] marketList = GetAvailableMarketList();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.AQHGrowthReportAllAccess);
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
            //This is called from t YOUR RATINGS REPORT

            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, true, allowPreRelease);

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

        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static AQHGrowthChartMarket[] ValidateReports(AQHGrowthChartMarket[] reportList = null)
        {
            //get reference to app
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            //get num months
            int numMonths = cmmApp.KeepReportsNumMonths;


            //get all the reports
            if (reportList == null)
            {
                reportList = AllReportList();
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
                AQHGrowthChartMarket report = reportList[counter];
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


        /********************************************************************************************/
        /********************************************************************************************/
        public class ReadFiles
        {
            public static string ProcessFiles(bool demoTest = false)
            {
                /***********************************************************************/
                //variables to reuse
                /***********************************************************************/
                #region
                FileInfo fileInfo = null;
                string badFolderLog = "";
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AQHGrowthChart.CriticalMassMediaAppID);
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;
                string[] fileEntries = null;
                bool validFile = false;
                #endregion

                
                /***********************************************************************/
                //get the folder of where the file is dropped (and sub folders)
                /***********************************************************************/
                #region
                string dropDataFolder = CMM.AQHGrowthChart.DropFolder(cmmApp);
                string dropDataBadFolder = CMM.AQHGrowthChart.BadFolder(cmmApp);
                string processedFolder = AQHGrowthChart.ProcessedFolder(cmmApp);
                string reportDataFolder = CMM.AQHGrowthChart.ReportFolder(cmmApp);
                #endregion


                /***********************************************************************/
                //let's read the excel files in the MASTER DROP FOLDER
                /***********************************************************************/
                fileEntries = Directory.GetFiles(dropDataFolder, "*.xlsx");

                /***********************************************************************/
                //if we have files, load up some list
                /***********************************************************************/
                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }


                /***********************************************************************/
                //now parse the names and store the values
                /***********************************************************************/
                #region
                foreach (string fileName in fileEntries)
                {
                    //make sure we havea proper file naem
                    #region
                    string monthYear = "";
                    int year = 0;
                    int monthNum = 0;
                    string monthName = "";
                    string marketAbbreviation = "";
                    validFile = false;
                    CMM.Market cmmMarket = new Market();
                    string reportName = "";
                    string marketName = "";
                    #endregion

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    string processedFullName = processedFolder + fileInfo.Name;
                    string badFilesFullName = dropDataBadFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    string parseFileName = fileInfo.Name;


                    // AQH Growth Chart ATL MAR25 WBZY-FM.xlsx
                    //make lowercase for easier comparison
                    parseFileName = Functions.LowerCase(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, "aqh growth chart", ""); //get rid of the name 
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of the extension
                    parseFileName = Functions.cmm_cstr(parseFileName);

                    //parse out the information (space)
                    string[] fileNameSplit = Functions.Split(parseFileName, " ");

                    if (fileNameSplit.Length == 2)
                    {
                        validFile = true;
                        marketAbbreviation = fileNameSplit[0];
                        monthYear = fileNameSplit[1];

                    }

                    //let's get month year
                    #region
                    if (validFile)
                    {
                        validFile = false;

                        year = Functions.cmm_cint(Functions.cmm_right(monthYear, 2));
                        year = 2000 + year;

                        monthName = Functions.cmm_left(monthYear, 3);
                        monthNum = Functions.GetMonthNumber(monthName);

                        if ((year >= 2024) && (monthNum > 0))
                        {
                            validFile = true;
                        }

                    }
                    #endregion

                    //let's find market
                    #region
                    if (validFile)
                    {
                        validFile = false;
                        cmmMarket = CMM.Market.Find(marketAbbreviation);

                        if (cmmMarket.MarketID > 0)
                        {
                            validFile = true;
                        }
                    }
                    #endregion


                    if (validFile)
                    {
                        string monthYearCombo = monthName + " " + year;
                        monthYearCombo = Functions.UpperCase(monthYearCombo);
                        reportName = "AQH Growth Chart " + monthYearCombo + " " + cmmMarket.MarketName;

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNum, 2);
                        string copyDirectory = reportDataFolder + monthYearFolder + "\\";
                        Functions.DirectoryCreate(copyDirectory);

                        //build the final location                 
                        string copyFullFilePath = copyDirectory + fileInfo.Name;

                        //copy the file
                        Functions.FileCopy(fileInfo.FullName, copyFullFilePath, false);
                        Functions.FileCopy(fileInfo.FullName, processedFullName, true);

                        //for the path, we want to get rid of the directory folder path
                        copyFullFilePath = Functions.cmm_replace(copyFullFilePath, reportDataFolder, "");

                        //Add the record
                        AQHGrowthChartMarket addRecord = new AQHGrowthChartMarket();
                        addRecord.MarketID = cmmMarket.MarketID;
                        addRecord.Year = year;
                        addRecord.Month = monthNum;
                        addRecord.ReportName = reportName;
                        addRecord.Add();

                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", addRecord.AQHGrowthChartMarketID);
                        fileDownloadLog.Update("CriticalMassMediaAppID", AQHGrowthChart.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", copyFullFilePath);
                        addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                        /**************************************************************/
                        /* Tag Single File build - SPECIAL FILES  - SO DON"T TAG*/
                        /**************************************************************/
                    }

                    //if it's not valid and NOT a market file, then build message
                    if (!validFile)
                    {
                        if (!string.IsNullOrEmpty(badFolderLog))
                        {
                            badFolderLog += "<br>";
                        }
                        badFolderLog += fileInfo.Name;

                        //now move the bad file to the folder
                        string copyBadFileFullFilePath = dropDataBadFolder + fileInfo.Name;
                        Functions.FileCopy(fileInfo.FullName, copyBadFileFullFilePath, true);
                    }
                }
                #endregion



                return badFolderLog;
            }

        }
       
    }
}
