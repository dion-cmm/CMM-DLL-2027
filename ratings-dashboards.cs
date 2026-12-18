using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static CMM.TallyPPMWeeklyReports.Schema;

namespace CMM
{
    public class RatingsDashboard
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 225;
        public const int MasterTableID = 596;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int RatingsBooksID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;
        public int Month = 0;
        public int Year = 0;
        public bool CurrentReport = false;


      
        //
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public RatingsDashboard() { }
        public RatingsDashboard(int ratingsBooksID)
        {
            string localFunction = "RatingsDashboard()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboards-information");
                data.AddParam("@RatingsBooksID", ratingsBooksID);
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
            string localFunction = "RatingsDashboard.LoadRecord()";

            try
            {
                this.RatingsBooksID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RatingsBooksID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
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
            CMM.Data.UpdateField(RatingsDashboard.MasterTableID, fieldName, this.RatingsBooksID, fieldValue);
        }
        public static string Update(int ratingsBooksID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            RatingsDashboard record = new RatingsDashboard(ratingsBooksID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "RatingsBooks.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboards-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.RatingsBooksID = data.NewID();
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
            string localFunction = "RatingsDashboards.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboards-remove-report");
                data.AddParam("@RatingsBooksID", this.RatingsBooksID);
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
        public static RatingsDashboard GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            RatingsDashboard[] reportList = CurrentReportList();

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
                RatingsDashboard noFoundReport = new RatingsDashboard();
                return noFoundReport;
            }

        }
        public static RatingsDashboard[] CurrentReportList()
        {
            string localFunction = "RatingsDashboard.CurrentReportList";

            RatingsDashboard[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboards-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new RatingsDashboard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new RatingsDashboard();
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
        public static RatingsDashboard[] AllReportList()
        {
            string localFunction = "RatingsDashboard.CurrentReportList";

            RatingsDashboard[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboard-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new RatingsDashboard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new RatingsDashboard();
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
            string localFunction = "RatingsDashboard.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "RatingsDashboards_Process";
                data.AddParam("@Type", "ratings-dashboard-report-available-market-list");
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
        public static RatingsDashboard[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            RatingsDashboard[] reportList = new RatingsDashboard[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = RatingsDashboard.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = RatingsDashboard.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                RatingsDashboard report = reportList[reportCounter];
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

        public static RatingsDashboard FindReport(RatingsDashboard[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                RatingsDashboard report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            RatingsDashboard noReport = new RatingsDashboard();
            return noReport;
        }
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
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static RatingsDashboard[] ValidateReports(RatingsDashboard[] reportList = null)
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
                RatingsDashboard report = reportList[counter];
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
        #endregion

        public class Email
        {
            /*************************************************************************/
            /*  SENDING EMAILS
            /*************************************************************************/
            public static void DION_DELETE_SendPersonnelEmail(CMM.CriticalMassMediaApp cmmApp, Personnel personnel, CMM.RatingsDashboard[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList, string bookName)
            {
                //track the data sent
                bool sendZipFile = false;
                string personelFolder = "";
                string tempFileFolder = "";
                int numFilesCopied = 0;
                string personnelMarketTracker = "";

                try
                {

                    //get a list of reports available based on the reports available and their permission
                    CMM.RatingsDashboard[] personnelReportList = FilterOutAvailableReports(reportList, cmmMarketList, personnel);

                    //if there are no reports then we are done
                    if (personnelReportList.Length == 0)
                    {
                        return;
                    }

                    //if there is more than one report, then we want to do a zip file
                    if (personnelReportList.Length > 1)
                    {
                        sendZipFile = true;
                    }

                    //setup the folders
                    if (sendZipFile)
                    {
                        //get their personnel folder
                        personelFolder = CMM.Globals.ClientSaveAsPath();
                        personelFolder += personnel.PersonnelID + "\\";
                        Functions.DirectoryCreate(personelFolder);

                        //clean the folder
                        Functions.CleanFilesFromFolder(personelFolder, 0);

                        //create folder for personnel folder
                        //dion personelFolder += cmmApp.DownloadFileTypeFolder + "\\";
                        personelFolder += "ratings-builder" + "\\";
                        Functions.DirectoryCreate(personelFolder);


                        //clean the folder after 35 days
                        Functions.CleanFilesFromFolder(personelFolder, 840);

                        tempFileFolder = personelFolder + "\\temp\\";
                        Functions.DirectoryCreate(tempFileFolder);
                        Functions.RemoveDirectory(tempFileFolder, true);
                        Functions.DirectoryCreate(tempFileFolder);
                    }

                    //now loop through each report available for that user
                    for (int reportCounter = 0; reportCounter < personnelReportList.Length; reportCounter++)
                    {
                        //get the report to work with
                        CMM.RatingsDashboard marketReport = personnelReportList[reportCounter];

                        //find the market of the report
                        CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, marketReport.MarketID);

                        string sourceFullPath = ""; // marketReport.GetFullPath();

                        if (Functions.FileExists(sourceFullPath))
                        {
                            //check if file exists
                            //only do the zip if ther eis more than one file
                            if (sendZipFile)
                            {
                                //get reference to the file
                                FileInfo fileInfo = new FileInfo(sourceFullPath);

                                //only get the file name
                                string fileName = fileInfo.Name;

                                //build the 
                                string destinationFullPath = tempFileFolder + fileName;

                                //copy the file
                                Functions.FileCopy(sourceFullPath, destinationFullPath);

                                numFilesCopied++;
                            }

                            //see if we already have markets
                            if (!string.IsNullOrEmpty(personnelMarketTracker))
                            {
                                personnelMarketTracker += "<br>";
                            }

                            CMM.FileDownloadLog downloadLog = new FileDownloadLog(marketReport.PersonnelFileDownloadID);
                            personnelMarketTracker += downloadLog.CreateDownloadLink(CMM.FileDownloadLog.DOWNLOAD_TYPE_EMAIL, cmmMarket.MarketName, personnel.PersonnelID);

                            CMM.ReportTrackerLog reportTrackerLog = new ReportTrackerLog();
                            reportTrackerLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                            reportTrackerLog.PersonnelID = personnel.PersonnelID;
                            reportTrackerLog.MarketID = cmmMarket.MarketID;
                            reportTrackerLog.Add();



                        }

                    }

                    //if we have more than one file copied and we want to do a zip file
                    if ((numFilesCopied > 1) && (sendZipFile))
                    {
                        //build the zip location
                        string zipCompletePathFileName = personelFolder;

                        //build the zip name
                        string zipFileName = "Ratings_Dashboards_" + bookName + "_" + Functions.DateTimeStamp() + ".zip";
                        zipCompletePathFileName += zipFileName;

                        //remove file if it exists
                        Functions.FileRemove(zipCompletePathFileName);

                        //zip up the files
                        ZipFile.CreateFromDirectory(tempFileFolder, zipCompletePathFileName);

                        //get some file information so we can get the size of the file
                        FileInfo zipFileInfo = new FileInfo(zipCompletePathFileName);
                        long filesize = zipFileInfo.Length;
                        double fileMegabytes = Functions.ConvertKilobytesToMegabytes(filesize) / 1000;
                        int numMegabytes = Functions.cmm_cint(fileMegabytes);

                        //let's build the file download
                        CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                        downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                        downloadLog.CriticalMassMediaAppID = CMM.RatingsDashboard.CriticalMassMediaAppID;
                        downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                        downloadLog.FileName = zipFileName;
                        downloadLog.Update("FileName", downloadLog.FileName);

                        Functions.RemoveDirectory(tempFileFolder, true);

                        //build the new email
                        #region
                        CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 288);

                        //make updates to subject and message
                        email.To = personnel.Email;

                        //get the download log
                        email.Subject = Functions.cmm_replace(email.Subject, "[BOOK_NAME]", bookName);
                        email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                        email.Message = Functions.cmm_replace(email.Message, "[ZIP_FILE_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download All Market(s) Zip File"));
                        email.Message = Functions.cmm_replace(email.Message, "[FILE_SIZE]", numMegabytes);
                        email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                        email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                        email.CriticalMassMediaAppID = RatingsDashboard.CriticalMassMediaAppID;
                        CMM.EmailScheduleLog.BuildFromEmail(email);

                        #endregion


                    }
                    else
                    {
                        //we are only sending a single file
                        //build the new email
                        #region
                        CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 279);

                        //make updates to subject and message
                        email.To = personnel.Email;

                        //get the download log
                        email.Subject = Functions.cmm_replace(email.Subject, "[BOOK_NAME]", bookName);
                        email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                        email.Message = Functions.cmm_replace(email.Message, "[MARKET_REPORT_LINKS]", personnelMarketTracker);
                        email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                        email.CriticalMassMediaAppID = CMM.RatingsDashboard.CriticalMassMediaAppID;
                        CMM.EmailScheduleLog.BuildFromEmail(email);
                        #endregion

                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("Ratings Dashborards", Functions.WebsiteRootLocation());
                    log.AddNote("User Error", personnel.Name);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }


            /*************************************************************************/
            public static RatingsDashboard[] ListOfReportsToSend(bool demoTest)
            {
                //based on the Nielsent Market SendTime, it will get list of reports it can send
                string localFunction = "RatingsDashboard.ListOfReportsToSend";

                RatingsDashboard[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "RatingsDashboards_Process";
                    if (!demoTest)
                    {
                        data.AddParam("@Type", "ratings-dashboards-list-available-to-send");
                    }
                    else
                    {
                        data.AddParam("@Type", "ratings-dashboards-list-available-to-send-demo");
                    }
                    dt = data.GetData(true, localFunction);
                    reportList = new RatingsDashboard[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new RatingsDashboard();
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
            /*************************************************************************/

            /*************************************************************************/
            public static RatingsDashboard[] FilterOutAvailableReports(RatingsDashboard[] reportList, CMM.Market[] marketList, Personnel personnel)
            {
                //this will create an indiviudl filtered list, so not to mess with the master list
                RatingsDashboard[] filteredReportList = Array.FindAll(reportList, x => x.RatingsBooksID > 0);

                //based on the persmissions and the markets available, get available markets
                CMM.Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);

                for (int reportCounter = 0; reportCounter < filteredReportList.Length; reportCounter++)
                {
                    CMM.RatingsDashboard report = filteredReportList[reportCounter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                    {
                        CMM.Market market = filteredMarketList[marketCounter];

                        if (report.MarketID == market.MarketID)
                        {
                            report.ValidRecord = true;
                        }
                    }


                }


                //now filter out the markets
                filteredReportList = Array.FindAll(filteredReportList, x => x.ValidRecord == true);

                //return the list
                return filteredReportList;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void SetReportsAsSent(CMM.RatingsDashboard[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList, bool demoTest)
            {
                if (demoTest)
                {
                    return;
                }

                //after we have sent out all the reports, then let's mark those reports as sent
                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    RatingsDashboard report = reportList[reportCounter];

                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, report.MarketID);
                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                    nielsenMarket.Update("RatingsDashboardsDateSent", "getdate()");
                }
            }
            /*************************************************************************/
        }
        public class ReadFiles
        {
            //example file name MARKET - Austin Ratings Dashboard FEB-2024.xlsb

            public static void ProcessFiles(bool demoTest = false)
            {
                //create and badFileList tracker variables
                string badFileList = "";
                string badFilesFinalFolder = "";
                bool validFile = false;
                string parseFileName = "";
                System.IO.FileInfo fileInfo = null;
                bool isMarket = false;
                bool isAllFile = false;
                string bookMonthFolder = "";
                string[] fileEntries = null;
                CMM.NielsenMarket[] nielsenMarketList = null;
                CMM.Market[] cmmMarketList = null;
                CMM.RatingsDashboard addRatingBook = new RatingsDashboard();
                string dropFolder = "";
                string reportFolder = "";
                string badFilesFolder = "";

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RatingsDashboard.CriticalMassMediaAppID);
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
                    return;
                }

                //tag the starting process
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process has started";
                cmmApp.UpdateProcessingLog();
                #endregion

                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                dropFolder = RatingsDashboard.DropFolder(cmmApp);
                reportFolder = RatingsDashboard.ReportFolder(cmmApp);
                badFilesFolder = CMM.QHChartBuilder.BadFilesFolder(cmmApp);

                //let's get all the files in teh directory with the proper extension
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsb");

                if (fileEntries.Length > 0)
                {
                    //get market list
                    nielsenMarketList = CMM.NielsenMarket.List();
                    cmmMarketList = CMM.Market.List();
                }

                //loop through each file name
                foreach (string fullFileName in fileEntries)
                {
                    //get the file information
                    fileInfo = new FileInfo(fullFileName);
                    validFile = true;
                    string badFilesFullName = badFilesFolder + fileInfo.Name;

                    //re-initialize
                    isMarket = false;
                    isAllFile = false;

                    int findLocation = -1;
                    try
                    {
                        //get the filename and convert to CAPS
                        parseFileName = Functions.UpperCase(fileInfo.Name);

                        //let's find out what kind of file it is....Market, Format, All
                        #region
                        findLocation = Functions.FindStringLocation(0, parseFileName, "MARKET -");
                        if (findLocation >= 0)
                        {
                            isMarket = true;
                        }

                        if ((!isMarket) && (!isAllFile))
                        {
                            findLocation = Functions.FindStringLocation(0, parseFileName, "-ALL");
                            if (findLocation >= 0)
                            {
                                isAllFile = true;
                            }
                        }
                        #endregion

                        //if it's a market file, let's process it
                        if (isMarket)
                        {
                            //clean out all the parse name
                            #region
                            //get rid of market label
                            parseFileName = Functions.cmm_replace(parseFileName, "MARKET -", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of extiension
                            parseFileName = Functions.cmm_replace(parseFileName, ".XLSB", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of report name
                            parseFileName = Functions.cmm_replace(parseFileName, "RATINGS DASHBOARD", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            #endregion

                            //split out the file name, to try and get market and book-month
                            string[] splitFileName = Functions.Split(parseFileName, " ");

                            //get the book month, and get the month year
                            string bookMonth = splitFileName[splitFileName.Length - 1];
                            string[] splitBookMonth = Functions.Split(bookMonth, "-");
                            int year = Functions.cmm_cint(splitBookMonth[1]);
                            string monthName = splitBookMonth[0];
                            int monthNumber = Functions.GetMonthNumber(monthName);

                            //remove the book month from the file name
                            parseFileName = Functions.cmm_replace(parseFileName, bookMonth, "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //should leave us with the market name
                            string marketName = parseFileName;

                            //try and find the market
                            CMM.Market cmmMarket = CMM.Market.Find(marketName);

                            if (cmmMarket.MarketID == 0)
                            {
                                validFile = false;
                                badFileList += fileInfo.Name + " | Invalid Market<br>";
                            }
                            //if we have a mraket
                            if (validFile)
                            {
                                //rebuild the report name, and the file name
                                string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                                string monthNameYearComboName = newMonthName + " " + year;
                                string newReportName = cmmMarket.MarketName + " Ratings Dashboard " + monthNameYearComboName;

                                if (monthNumber == 103)
                                {
                                    monthNumber = 12;
                                }

                                //create the month/year folder name
                                string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                                string reportMonthYearFolder = reportFolder + monthYearFolder;
                                Functions.DirectoryCreate(reportMonthYearFolder);

                                //build the final location, copy to  report/and processed folders
                                string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;

                                //ge the calendar                                
                                CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);

                                //add the reoprt to the database
                                addRatingBook = new RatingsDashboard();
                                addRatingBook.MarketID = cmmMarket.MarketID;
                                addRatingBook.ReportName = newReportName;
                                addRatingBook.Month = monthNumber;
                                addRatingBook.Year = year;
                                addRatingBook.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                addRatingBook.Add();

                                if (addRatingBook.RatingsBooksID > 0)
                                {
                                    //get the download log id
                                    string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                    fileDownloadLog.Update("ReportID", addRatingBook.RatingsBooksID);
                                    fileDownloadLog.Update("CriticalMassMediaAppID", RatingsDashboard.CriticalMassMediaAppID);
                                    fileDownloadLog.Update("FileName", fileDownloadPath);
                                    addRatingBook.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                    //copy the file to the server (don't remove)
                                    Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, true);

                                    /**************************************************************/
                                    /* Tag Single File Build */
                                    /**************************************************************/
                                    #region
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
                        }

                        //if it's all file then move to summary
                        if (isAllFile)
                        {
                            string allFileDropFolder = CMM.Ratings_Dashboard_Summary.GetDropFolder();
                            string fullDropFolderPath = allFileDropFolder + "\\" + fileInfo.Name;

                            //remove file
                            Functions.FileRemove(fullDropFolderPath);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, fullDropFolderPath, true);
                        }

                        if ((!isMarket) && (!isAllFile))
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Not a valid file<br>";
                        }
                    }
                    catch (Exception ex)
                    {
                        badFileList += fileInfo.Name + " | " + ex.Message + "<br>";
                    }

                    /********************************************************/
                    //if it's a bad file, then move to bad folder
                    /********************************************************/
                    if (!validFile)
                    {
                        //now move the bad file to the folder
                        Functions.FileCopy(fileInfo.FullName, badFilesFullName, true);
                    }
                }



                //if there was a file error, then send the email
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
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RatingsDashboard.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }


            /*************************************************************************/
            public static RatingsDashboard[] GetAvailableDownloadList(Personnel personnel)
            {
                //get list of reports that can be donwloaded (not permission based)
                RatingsDashboard[] reportList = RatingsDashboard.Connect.GetAvailableDownloadList();

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList();

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

                //return the list
                return reportList;
            }
            public static RatingsDashboard[] GetAvailableDownloadList()
            {
                //this gets all the reports that are available for download
                //based on release time and if report has been created
                string localFunction = "RatingsDashboard.GetAvailableDownloadList";

                RatingsDashboard[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "RatingsDashboards_Process";
                    data.AddParam("@Type", "ratings-dashboards-available-download-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new RatingsDashboard[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new RatingsDashboard();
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
                string localFunction = "RatingsDashboard.GetAvailableMarketList";

                Market[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "RatingsDashboards_Process";
                    data.AddParam("@Type", "ratings-dashboards-available-market-list");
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
            /*************************************************************************/

        }
    }
}
