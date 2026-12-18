using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class MarketHighlightReport
    {
        ///This is the monthly 
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 222;
        public const int MasterTableID = 579;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int MarketHighlightReportID = 0;
        public int MarketID = 0;
        public string ReportName = "";
        public int Month = 0;
        public int Year = 0;
        public int NielsenCalendarID = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public MarketHighlightReport() { }
        public MarketHighlightReport(int marketHighlightReportID)
        {
            string localFunction = "MarketHighlightReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-information");
                data.AddParam("@MarketHighlightReportID", marketHighlightReportID);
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
            string localFunction = "MarketHighlightReport.LoadRecord()";

            try
            {
                this.MarketHighlightReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketHighlightReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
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
            CMM.Data.UpdateField(MarketHighlightReport.MasterTableID, fieldName, this.MarketHighlightReportID, fieldValue);
        }
        public static string Update(int marketHighlightReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MarketHighlightReport record = new MarketHighlightReport(marketHighlightReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "MarketHighlightReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.MarketHighlightReportID = data.NewID();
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
            string localFunction = "MarketHighlightReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-remove-report");
                data.AddParam("@MarketHighlightReportID", this.MarketHighlightReportID);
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
        public static MarketHighlightReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            MarketHighlightReport[] reportList = CurrentReportList();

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
                MarketHighlightReport noFoundReport = new MarketHighlightReport();
                return noFoundReport;
            }

        }
        public static MarketHighlightReport[] CurrentReportList()
        {
            string localFunction = "MarketHighlightReport.CurrentReportList";

            MarketHighlightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new MarketHighlightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MarketHighlightReport();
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
        public static MarketHighlightReport[] CurrentReportList(CMM.Personnel personnel)
        {
            MarketHighlightReport[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = MarketHighlightReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.MarketHighlightReport report = reportList[reportCounter];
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

        public static MarketHighlightReport[] AllReportList()
        {
            string localFunction = "MarketHighlightReport.CurrentReportList";

            MarketHighlightReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new MarketHighlightReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MarketHighlightReport();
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
        public static MarketHighlightReport[] AllReportList(CMM.Personnel personnel)
        {
            MarketHighlightReport[] reportList = AllReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = MarketHighlightReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.MarketHighlightReport report = reportList[reportCounter];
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
        public static Market[] GetAvailableMarketList()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "MarketHighlightReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "MarketHighlightReport_Process";
                data.AddParam("@Type", "market-highlight-report-available-market-list");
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
        public static MarketHighlightReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            MarketHighlightReport[] reportList = new MarketHighlightReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = MarketHighlightReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = MarketHighlightReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //if we have a market ID, then filter out the report list
            if (marketID > 0)
            {
                reportList = Array.FindAll(reportList, x => x.MarketID == marketID);
            }
            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                MarketHighlightReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = filteredMarketList[marketCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        report.ValidRecord = true;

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
            //reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }
        public static MarketHighlightReport FindReport(MarketHighlightReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                MarketHighlightReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            MarketHighlightReport noReport = new MarketHighlightReport();
            return noReport;
        }
        /*************************************************************************/

        #endregion


        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            CMM.Market[] marketList = GetAvailableMarketList();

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
            //if it's not a diary market, then all the reports are full book
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                fullBook = true;
            }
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static MarketHighlightReport[] ValidateReports(MarketHighlightReport[] reportList = null)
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
                MarketHighlightReport report = reportList[counter];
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


        /*************************************************************************/
        /* FOLDERS */
        /*************************************************************************/
        #region
        public static string DropFolder(CMM.CriticalMassMediaApp cmmApp = null)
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
        public static string ReportFolderPath(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;

        }
        #endregion
        /*************************************************************************/

        public class UploadFile
        {
            public static string Process()
            {
                //get variables to work with
                string fullUploadPath = "";
                int filesUploaded = 0;

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string dropFolderPath = MarketHighlightReport.DropFolder();

                //get reference to files that were uploaded
                System.Web.HttpFileCollection uploadFileList = System.Web.HttpContext.Current.Request.Files;

                // loop through all the files in the list
                for (int fileCount = 0; fileCount < uploadFileList.Count; fileCount++)
                {
                    System.Web.HttpPostedFile uploadedFile = uploadFileList[fileCount];

                    if (uploadedFile.ContentLength > 0)
                    {
                        //get just the name (no path)
                        string fileName = Path.GetFileName(uploadedFile.FileName);

                        //get the full upload path name
                        fullUploadPath = dropFolderPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullUploadPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullUploadPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            uploadedFile.SaveAs(fullUploadPath);
                        }

                        filesUploaded++;
                    }
                }

                if (filesUploaded > 0)
                {
                    ReadFiles.ProcessFiles();
                
                    string successMessage = "File(s) were uploaded";
                    return "{\"result\": true, \"message\":\"" + successMessage + "\"}";
                }
                else
                {
                    string errorMessage = "Upload Failed";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
            }

            /*************************************************************************/
        }

        public class ReadFiles
        {
  
            /*************************************************************************/
            public static void ProcessFiles()
            {              
                //variables
                string badFileList = "";
                CMM.NielsenMarket[] nielsenMarketList = null;


                CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

                //if we don't want to process
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }


                //process the alternate files first
                badFileList = ProcessAlternateFiles(cmmApp);

                //the folder wher the files will be dropped
                string dropFilesFolder = MarketHighlightReport.DropFolder(cmmApp);
                string reportFilesFolder = MarketHighlightReport.ReportFolderPath(cmmApp);
                string badFileFolder = MarketHighlightReport.BadFilesFolder(cmmApp);

                //get list of .zip files int hat folder
                string[] fileEntries = Directory.GetFiles(dropFilesFolder, "*.zip");

                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }
                //if we have files
                foreach (string fileName in fileEntries)
                {
                    bool validFile = true;
                    int year = 0;

                    try
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fileName);

                        //get the full bad file 
                        string badFileFullName = badFileFolder + fileInfo.Name;
                        
                        //only upload it the file exists
                        if (Functions.FileExists(fileName))
                        {
                            //clean up the file name so we can parse out information
                            #region
                            string parseFileName = fileInfo.Name;
                            parseFileName = Functions.LowerCase(parseFileName);
                            parseFileName = Functions.cmm_replace(parseFileName, ".zip", ""); //get rid of extension
                            parseFileName = Functions.cmm_replace(parseFileName, "market trends-", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "(", "");
                            parseFileName = Functions.cmm_replace(parseFileName, ")", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "-", " ");
                            parseFileName = Functions.cmm_replace(parseFileName, "_", " ");
                            //parseFileName = Functions.cmm_replace(parseFileName, ", ", "-");
                            #endregion

                            /********************************************************************/
                            /* split out the name and get year, month, etc */
                            /********************************************************************/
                            string[] nameSplit = Functions.Split(parseFileName, " ");

                            //
                            string endMonth = nameSplit[nameSplit.Length - 1];
                            string startMonth = nameSplit[nameSplit.Length - 2];
                            year = Functions.cmm_cint(nameSplit[nameSplit.Length - 3]);

                            string monthName = nameSplit[nameSplit.Length - 4];
                            int month = Functions.GetMonthNumber(monthName);
                            string marketName = "";

                            //let's try again
                            if (month == 0)
                            {
                                //this handles diary
                                year = Functions.cmm_cint(endMonth);
                                monthName = startMonth;
                                month = Functions.GetMonthNumber(monthName);

                                parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, endMonth, ""));
                                parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, monthName, ""));
                                marketName = parseFileName;

                            }
                            else
                            {
                                //now get the market 
                                for (int counter = 0; counter < nameSplit.Length - 4; counter++)
                                {
                                    marketName += nameSplit[counter] + " ";
                                }
                            }
                           
                            marketName = Functions.cmm_cstr(marketName);
                            CMM.Market cmmMarket = CMM.Market.Find(marketName);

                            
                            if ((cmmMarket.MarketID > 0) && (year > 0) && (month > 0))
                            {
                                //Build report name
                                monthName = Functions.GetMonthName(month);
                                string monthYearName = year + "-" + monthName;
                                string reportName = cmmMarket.MarketName + " " + monthYearName + " " + "Market Highlight Reports";

                                string monthYearFolder = year.ToString() + "-" + Functions.cmm_leadingZeros(month.ToString(), 2) + "\\";
                                string reportMonthYearFolder = reportFilesFolder + monthYearFolder;
                                Functions.DirectoryCreate(reportMonthYearFolder);
                                string reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                                //get calendar
                                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, month);

                                //build a reference, and then add the information
                                MarketHighlightReport report = new MarketHighlightReport();
                                report.MarketID = cmmMarket.MarketID;
                                report.Month = month;
                                report.Year = year;
                                report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                report.ReportName = reportName;
                                report.Add();

                                if (report.MarketHighlightReportID == 0)
                                {
                                    badFileList += fileInfo.Name + "<br>";
                                    validFile = false;
                                }
                                else
                                {
                                    string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                    fileDownloadLog.Update("ReportID", report.MarketHighlightReportID);
                                    fileDownloadLog.Update("FileName", fileDownloadPath);
                                    fileDownloadLog.Update("CriticalMassMediaAppID", MarketHighlightReport.CriticalMassMediaAppID);
                                    report.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                    //copy the file
                                    Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);

                                    /**************************************************************/
                                    /* Tag Single File */
                                    /**************************************************************/
                                    #region
                                    CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                                    heartTrendSingleFileReport.Update("BuildReport", true);
                                    #endregion

                                }
                            }
                            else
                            {
                                badFileList += fileInfo.Name + "<br>";
                                validFile = false;
                            }

                            if (!validFile)
                            {
                                //Functions.FileCopy(fileInfo.FullName, badFileFullName, true);
                            }

                        }

                    }
                    catch
                    {

                    }
                    finally
                    {

                    }

                    
                }

                //run and try and get diary markets
                badFileList += RunProcessDiary();

                if (!string.IsNullOrEmpty(badFileList))
                {

                    #region
                    string reportType = cmmApp.ConnectAppTitle;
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
            }
            public static string RunProcessDiary()
            {

                //tracker for bad files
                string badFileList = "";
                CMM.NielsenMarket[] nielsenMarketList = null;


                //the folder wher the files will be dropped
                string dropFilesFolder = MarketHighlightReport.DropFolder();
                string reportFilesFolder = MarketHighlightReport.ReportFolderPath();
                string badFileFolder = MarketHighlightReport.BadFilesFolder();

                //get list of .zip files int hat folder
                string[] fileEntries = Directory.GetFiles(dropFilesFolder, "*.zip");

                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                foreach (string fileName in fileEntries)
                {
                    bool validFile = true;

                    try
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fileName);

                        //only upload it the file exists
                        if (Functions.FileExists(fileName))
                        {
                            //clean up the file name so we can parse out information
                            string reportFileName = fileInfo.Name;

                            //make sure the name is clean for file download
                            string cleanFileName = Functions.CleanFileNameForDownload(fileInfo.Name);

                            reportFileName = Functions.LowerCase(fileInfo.Name);
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, ".zip", "")) ; //get rid of extension
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, "market trends-", ""));
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, "market trends", ""));
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, "(", ""));
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, ")", ""));
                            reportFileName = Functions.cmm_cstr(Functions.cmm_replace(reportFileName, "-", " "));
                            reportFileName = Functions.cmm_replace(reportFileName, "_", " ");

                            string[] nameSplit = Functions.Split(reportFileName, " ");

                            int year = Functions.cmm_cint(nameSplit[nameSplit.Length - 1]);
                            string monthName = nameSplit[nameSplit.Length - 2];
                            int month = Functions.GetMonthNumber(monthName);

                            //now get the market 
                            string marketName = "";
                            for (int counter = 0; counter < nameSplit.Length - 2; counter++)
                            {
                                marketName += nameSplit[counter] + " ";
                            }
                            marketName = Functions.cmm_cstr(marketName);
                            CMM.Market cmmMarket = CMM.Market.Find(marketName);


                            if ((cmmMarket.MarketID > 0) && (year > 0) && (month > 0))
                            {

                                string seasonMonth = Functions.GetMonthName(month);

                                //and create the full name of the final location
                                string yearMonth = year.ToString() + "-" + seasonMonth;

                                //iniatee the fileFolderPath for DB Storage
                                string filePath = "";

                                //Build report name
                                string reportName = cmmMarket.MarketName + " " + yearMonth + " " + "Market Highlight Reports";

                                //set the folder name and make sure it exists
                                string destinationFolderPath = reportFilesFolder;
                                Functions.DirectoryCreate(destinationFolderPath);

                                //add the month year
                                destinationFolderPath += yearMonth + "\\";
                                Functions.DirectoryCreate(destinationFolderPath);
                                filePath = yearMonth + "\\";

                                //add the file name to the folder
                                destinationFolderPath += cleanFileName;
                                filePath += cleanFileName;

                                //copy the file
                                try
                                {
                                    //get calendar
                                    CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, month);

                                    //build a reference, and then add the information
                                    MarketHighlightReport report = new MarketHighlightReport();
                                    report.MarketID = cmmMarket.MarketID;
                                    report.Month = month;
                                    report.Year = year;
                                    report.ReportName = reportName;
                                    report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                    report.Add();

                                    if (report.MarketHighlightReportID == 0)
                                    {
                                        badFileList += "<strong>Problem processing file: </strong>" + fileInfo.Name + "<br>";
                                        validFile = false;
                                    }
                                    else
                                    {

                                        /**************************************************************/
                                        /* Tag Single File */
                                        /**************************************************************/
                                        #region
                                        CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                                        heartTrendSingleFileReport.Update("BuildReport", true);
                                        #endregion


                                        Functions.FileCopy(fileInfo.FullName, destinationFolderPath, true);
                                    }
                                }
                                catch
                                {
                                    badFileList += "<strong>File open! Can't access it: </strong>" + fileInfo.Name + "<br>";
                                    validFile = false;
                                }


                            }
                            else
                            {
                                Console.WriteLine(marketName);
                                badFileList += "<strong>Bad filename structure: </strong>" + fileInfo.Name + "<br>";
                                validFile = false;
                            }


                            if (!validFile)
                            {
                                string fullBadFolderPath = badFileFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, fullBadFolderPath, true);

                            }

                        }

                    }
                    finally
                    {

                    }
                }

                return badFileList;

            }

            public static string ProcessAlternateFiles(CMM.CriticalMassMediaApp cmmApp, bool demoTest = false)
            {

                //create and errorMessage tracker variables
                string badFilesList = "";
                bool validFile = false;
                string parseFileName = "";
                FileInfo fileInfo = null;
                string badFilesFullFolder = "";
                string monthName = "";
                int monthNumber = 0;
                int year = 0;

                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                string dropFolder = MarketHighlightReport.DropFolder(cmmApp);
                string processedFolder = MarketHighlightReport.ProcessedFolder(cmmApp);
                string badFilesFolder = MarketHighlightReport.BadFilesFolder(cmmApp);
                string reportFolder = MarketHighlightReport.ReportFolderPath(cmmApp);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                //get rid of cameras
                //loop through each file name
                foreach (string fullFileName in fileEntries)
                {
                    //get the file information
                    fileInfo = new FileInfo(fullFileName);

                    int foundLocation = Functions.FindStringLocation(0, fileInfo.Name, ",");
                    if (foundLocation > 0)
                    {
                        string newFileName = Functions.cmm_replace(fileInfo.Name, ",", "");
                        string newCopyName = fileInfo.DirectoryName + "/" + newFileName;

                        Functions.FileCopy(fileInfo.FullName, newCopyName, true);
                    }
                }


               fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                //loop through each file name
                foreach (string fullFileName in fileEntries)
                {
                    //get the file information
                    fileInfo = new FileInfo(fullFileName);
                    validFile = true;

                    badFilesFullFolder = badFilesFolder + fileInfo.Name;

                    try
                    {

                        if (Functions.FileExists(fileInfo.FullName))
                        {
                            //get the filename and convert to CAPS
                            #region
                            parseFileName = Functions.UpperCase(fileInfo.Name);

                            //get rid of extiension
                            parseFileName = Functions.cmm_replace(parseFileName, ".XLSX", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of report name
                            parseFileName = Functions.cmm_replace(parseFileName, "MARKET HIGHLIGHTS-", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "MARKET HIGHLIGHTS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of the demos
                            parseFileName = Functions.cmm_replace(parseFileName, "-WOMEN", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "WOMEN", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "-MEN", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, " MEN", ""); //need the space because of Sacremento
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "-PERSONS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "PERSONS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "ADULTS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "-ADULTS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);


                            parseFileName = Functions.cmm_replace(parseFileName, "-HISPANIC", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "HISPANIC", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of commas
                            parseFileName = Functions.cmm_replace(parseFileName, ",", "");

                            //get rid of double spaces
                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            #endregion


                            //split out the file name, to try and get market and book-month
                            string[] splitFileName = Functions.Split(parseFileName, " ");
                            string monthRange = "";
                            
                            year = Functions.cmm_cint(splitFileName[splitFileName.Length - 1]);
                            monthName = splitFileName[splitFileName.Length - 2];
                            monthNumber = Functions.GetMonthNumber(monthName);


                            if ((year < 2025) || (monthNumber <= 0))
                            {
                                monthRange = splitFileName[splitFileName.Length - 1];
                                year = Functions.cmm_cint(splitFileName[splitFileName.Length - 2]);
                                monthName = splitFileName[splitFileName.Length - 3];
                                monthNumber = Functions.GetMonthNumber(monthName);
                               
                            }

                            //strip out book and year
                            #region
                            parseFileName = Functions.cmm_replace(parseFileName, monthRange, "");

                            parseFileName = Functions.cmm_replace(parseFileName, monthName, "");
                            parseFileName = Functions.cmm_replace(parseFileName, year.ToString(), "");

                            //get rid of double spaces
                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "-", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of double spaces
                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);
                            #endregion

                            //should leave us with the market name
                            string marketName = parseFileName;

                            //try and find the market
                            CMM.Market cmmMarket = CMM.Market.Find(marketName);

                            //if we have a mraket
                            if ((cmmMarket.MarketID > 0) && (monthNumber > 0) && (year > 2000))
                            {
                                ProcessMarketFiles(dropFolder, reportFolder, processedFolder, marketName, cmmMarket, monthNumber, year);
                            }
                            else
                            {
                                badFilesList += "<br>" + fileInfo.Name + ": Market name not found";
                                validFile = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        badFilesList += "<br>" + fileInfo.Name + ": " + ex.Message;
                        validFile = false;
                    }

                    if (!validFile)
                    {
                        //move the fil
                        Functions.FileCopy(fileInfo.FullName, badFilesFullFolder, true);

                    }
                }



                return badFilesList;
            }


            public static void ProcessMarketFiles(string dropFolder, string reportFolder, string processedFolder, string marketName, CMM.Market cmmMarket, int bookMonth, int bookYear)
            {

                string marketFolder = dropFolder + marketName + "\\";
                Functions.DirectoryCreate(marketFolder);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                //if we found files
                if (fileEntries.Length > 0)
                {
                    //loop through each file name
                    foreach (string fullFileName in fileEntries)
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fullFileName);

                        try
                        {
                            //get the filename and convert to CAPS
                            string fileName = fileInfo.Name;
                            string upperFileName = Functions.UpperCase(fileInfo.Name);

                            //get rid of extiension
                            upperFileName = Functions.cmm_replace(upperFileName, ".XLSX", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            //get rid of report name
                            upperFileName = Functions.cmm_replace(upperFileName, "-", " ");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            int findLocation = Functions.FindStringLocation(0, upperFileName, marketName);
                            if (findLocation >=0 )
                            {
                                string copyMarketFolderPath = marketFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, copyMarketFolderPath, false);

                                string processedFolderFullPath = processedFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, processedFolderFullPath, true);
                            }
                        }
                        finally
                        { }
                    }
                }

                //now zip up all the files in that folder

                string monthName = Functions.GetMonthName(bookMonth);

                //build the zip file name
                string reportName = monthName + " " + bookYear.ToString() + " " + cmmMarket.MarketName + " Market Highlights";
                string zipFileName = reportName + ".zip";
                string zipCompletePathFileName = dropFolder + zipFileName;
                Functions.FileRemove(zipCompletePathFileName);

                //zip up the files
                ZipFile.CreateFromDirectory(marketFolder, zipCompletePathFileName);

                //remove the market folder
                Functions.RemoveDirectory(marketFolder, true);


                //now create the download
                string bookMonthFolder = bookYear + "-" + Functions.cmm_leadingZeros(bookMonth, 2);
                bookMonthFolder += "\\";

                string reportBookMonthYear = reportFolder + bookMonthFolder;
                Functions.DirectoryCreate(reportBookMonthYear);

                //build the full copy name, remove file if it exists, and then copy file, and remove local file
                string reportFinalFileName = reportBookMonthYear + zipFileName;
                Functions.FileRemove(reportFinalFileName);
                Functions.FileCopy(zipCompletePathFileName, reportFinalFileName, true);

                //add the reoprt to the database
                CMM.MarketHighlightReport addMarketHighlightReport = new MarketHighlightReport();
                addMarketHighlightReport.MarketID = cmmMarket.MarketID;
                addMarketHighlightReport.ReportName = reportName;
                addMarketHighlightReport.Month = bookMonth;
                addMarketHighlightReport.Year = bookYear;
                addMarketHighlightReport.Add();

                //get the download log id
                string fileDownloadPath = bookMonthFolder + zipFileName;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", addMarketHighlightReport.MarketHighlightReportID);
                fileDownloadLog.Update("CriticalMassMediaAppID", MarketHighlightReport.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileDownloadPath);
                addMarketHighlightReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);
            }

            /*************************************************************************/
                        }

        public class Connect
        {

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MarketHighlightReport.CriticalMassMediaAppID);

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



    }
}
