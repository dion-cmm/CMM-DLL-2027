using GrapeCity.Documents.DX.Direct2D;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class FileDownloadLog
    {
        /******************************************************************************************************/
        private const int MasterTableID = 332;
        /******************************************************************************************************/

        /******************************************************************************************************/
        public const int DOWNLOAD_TYPE_ICON = 1;
        public const int DOWNLOAD_TYPE_EMAIL = 2;
        public const int DOWNLOAD_TYPE_BUTTON = 3;
        /******************************************************************************************************/

        /******************************************************************************************************/
        public int PersonnelFileDownloadID = 0;
        public int PersonnelID = 0;
        public string FileName = "";
        //dion_delete public string FileType = "";
        public string LastDownloadDate = "";
        public string DateAdded = "";
        public int TimesDownloaded = 0;
        public int PageID = 0;
        public int ReportID = 0;


        //dion delete public int AdminDownloadFileTypeID_DION = 0;
        public int CriticalMassMediaAppID = 0;
        public CMM.Personnel PersonnelInfo = new Personnel();
        public bool ValidRecord = false;

        /******************************************************************************************************/

        /******************************************************************************************************/
        public FileDownloadLog() { }
        public FileDownloadLog(int personnelFileDownloadID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "FileDownloadLog()";

            try
            {

                data.StoredProcedure = "PersonnelFileDownload_Process";
                data.AddParam("@Type", "file-download-information");
                data.AddParam("@PersonnelFileDownloadID", personnelFileDownloadID);
                dt = data.GetData(true, "StationPersonnel()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("StationPersonnel()", Functions.WebsiteRootLocation());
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "FileDownloadLog.LoadRecord(" + function + ")";

            try
            {
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.PageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageID", localFunction));
                this.ReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportID", localFunction));
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", localFunction);
               //dion_Delete this.FileType = DatabaseConnect.DataRowField(row, "FileType", localFunction);
                this.LastDownloadDate = DatabaseConnect.DataRowField(row, "LastDownloadDate", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));

                }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(FileDownloadLog.MasterTableID, fieldName, this.PersonnelFileDownloadID, fieldValue, trackChanges);
        }
        public static string Update(int personnelFileDownloadID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FileDownloadLog downloadLog = new FileDownloadLog(personnelFileDownloadID);
            downloadLog.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public static FileDownloadLog Add(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "FileDownloadLog.Add()";
            FileDownloadLog fileDownloadLog = new FileDownloadLog();
            int fileDownloadLogID = 0;

            try
            {
                data.StoredProcedure = "PersonnelFileDownload_Process";
                data.AddParam("@Type", "file-download-add");
                data.AddParam("@PersonnelID", personnelID);
                fileDownloadLogID = data.NewID(true);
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

            fileDownloadLog = new FileDownloadLog(fileDownloadLogID);

            return fileDownloadLog;

        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public static FileDownloadLog[] ListByApp(int cmmAppID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            FileDownloadLog[] logList = new FileDownloadLog[0];
            int counter = 0;
            string localFunction = "CMM.Personnel.FileDownloadLog.List()";
            try
            {

                data.StoredProcedure = "PersonnelFileDownload_Process";
                data.AddParam("@Type", "file-download-list-by-app");
                data.AddParam("@CriticalMassMediaAppID", cmmAppID);
                dt = data.GetData(true, localFunction);
                logList = new FileDownloadLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new FileDownloadLog();
                    logList[counter].LoadRecord(row, localFunction);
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

            return logList;

        }
        public static FileDownloadLog[] ListByUser(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            FileDownloadLog[] logList = new FileDownloadLog[0];
            int counter = 0;
            string localFunction = "CMM.Personnel.FileDownloadLog.ListByUser()";
            try
            {

                data.StoredProcedure = "PersonnelFileDownload_Process";
                data.AddParam("@Type", "file-download-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                logList = new FileDownloadLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new FileDownloadLog();
                    logList[counter].LoadRecord(row, localFunction);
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

            return logList;

        }


       
        public static string MostRecentDate(FileDownloadLog[] downloadLog, int personnelID)
        {
            string mostRecentDate = "";

            FileDownloadLog[] filteredList = Array.FindAll(downloadLog, x => x.PersonnelID == personnelID);

            filteredList = filteredList.OrderByDescending(a => a.PersonnelFileDownloadID).ToList().ToArray();

            if (filteredList.Length > 0)
            {
                mostRecentDate = filteredList[0].LastDownloadDate;
            }
            return mostRecentDate;
        }
        public static string MostRecentDate(FileDownloadLog.HistoryLog[] downloadLog, int personnelID)
        {
            string mostRecentDate = "";

            FileDownloadLog.HistoryLog[] filteredList = Array.FindAll(downloadLog, x => x.PersonnelID == personnelID);

            filteredList = filteredList.OrderByDescending(a => a.PersonnelFileDownloadID).ToList().ToArray();

            if (filteredList.Length > 0)
            {
                mostRecentDate = filteredList[0].DateAdded;
            }
            return mostRecentDate;
        }

        /******************************************************************************************************/

        /******************************************************************************************************/
        public void UpdateDownload(int personnelID = 0)
        {
            //this is called from the file-download.aspx page on teh servers

            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "FileDownloadLog.UpdateDownload()";

            try
            {
                data.StoredProcedure = "PersonnelFileDownload_Process";
                data.AddParam("@Type", "file-download-update-last-downloaded");
                data.AddParam("@PersonnelFileDownloadID", this.PersonnelFileDownloadID);
                data.Execute();


                //now add the log
                HistoryLog.Add(personnelID, this.PersonnelFileDownloadID);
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
        /******************************************************************************************************/

        /******************************************************************************************************/
        public string GetWebSite(int websiteType = CMM.AdminWebsite.WEBSITE_CONNECT)
        {
            string webSite = "";

            //get the website to use
            switch (websiteType)
            {
                case CMM.AdminWebsite.WEBSITE_API:
                    webSite = CMM.Functions.WebsiteAPI();
                    break;
                case CMM.AdminWebsite.WEBSITE_INTRANET:
                    webSite = CMM.Functions.WebsiteIntranet();
                    break;
                case CMM.AdminWebsite.WEBSITE_CONNECT:
                    webSite = CMM.Functions.WebsiteConnect();
                    break;
                default:
                    webSite = CMM.Functions.WebsiteConnect();
                    break;
            }

            return webSite;

        }
        /******************************************************************************************************/

        /******************************************************************************************************/
    
        public string CreateDownloadLink(int downloadType, string linkText = "", int personnelID = 0)
        {
            //new version
            //this is the one that creates tthe link for emails, icons, etc
            var webPage = "";
            

           switch (downloadType)
            {
                case FileDownloadLog.DOWNLOAD_TYPE_ICON:
                    linkText = "<span class=\"bi bi-download pointer\"></span>";
                    break;
                case FileDownloadLog.DOWNLOAD_TYPE_EMAIL:
                    if (string.IsNullOrEmpty(linkText))
                    {
                        linkText = "Download File";
                    }
                    break;
                case FileDownloadLog.DOWNLOAD_TYPE_BUTTON:
                    if (string.IsNullOrEmpty(linkText))
                    {
                        linkText = "Download File";
                    }
                    break;
            }


            string webSite = "";

            if (this.CriticalMassMediaAppID > 0)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(this.CriticalMassMediaAppID);
                webSite = GetWebSite(cmmApp.WebsiteTypeID);
            }

            if (string.IsNullOrEmpty(webSite))
            {
                webSite = GetWebSite(CMM.AdminWebsite.WEBSITE_CONNECT);

            }

            if (downloadType == FileDownloadLog.DOWNLOAD_TYPE_BUTTON)
            {
                webPage = "<a class=\"btn btn-cmm\" target=\"_download\" href=\"" + webSite + "api/file-download.aspx?type=" + downloadType + "&fid=" + this.PersonnelFileDownloadID + "&p=" + personnelID + "\">" + linkText + "</a>";
            }
            else
            {
                webPage = "<a target=\"_download\" href=\"" + webSite + "api/file-download.aspx?type=" + downloadType + "&fid=" + this.PersonnelFileDownloadID + "&p=" + personnelID + "\">" + linkText + "</a>";
            }
            return webPage;
           


        }

        public string DownloadLink(int websiteType = CMM.AdminWebsite.WEBSITE_CONNECT)
        {
            string downloadLink = "";
            string clienSaveAsPath = Globals.ClientSaveAsPath();
            string webSiteVirtualDrive = "vd-UserDataDownloads/";
            string clientWebSiteVirtualDrive = webSiteVirtualDrive;

            //Get the website to use
            string webSite = GetWebSite(websiteType);

            if (this.CriticalMassMediaAppID > 0)
            {
                //get the app to work with
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(this.CriticalMassMediaAppID);


                if (!string.IsNullOrEmpty(cmmApp.VirtualDirectory))
                {
                    webSiteVirtualDrive = webSite + cmmApp.VirtualDirectory + "//";
                    downloadLink = webSiteVirtualDrive;
                }
                else
                {
                    if (cmmApp.UseReportID)
                    {
                        downloadLink = webSite;
                        downloadLink += webSiteVirtualDrive;
                        downloadLink += this.PersonnelID + "/";
                        downloadLink += cmmApp.DownloadFileTypeFolder + "/";
                        downloadLink += this.ReportID + "/";
                    }
                    else
                    {
                        downloadLink = webSite;
                        downloadLink += webSiteVirtualDrive;
                        downloadLink += this.PersonnelID + "/";
                        downloadLink += cmmApp.DownloadFileTypeFolder + "/";
                    }
                }
                

                //add the file name
                downloadLink += this.FileName;
                downloadLink = Functions.cmm_replace(downloadLink, "\\", "/");

                //then do exceptions

                switch (cmmApp.CriticalMassMediaAppID)
                {

                    case CMM.QHChartBuilder.CriticalMassMediaAppID: //Cume Density - 43
                    case CMM.DemoDaypartReport.CriticalMassMediaAppID:
                    case CMM.RatingsBuilderReports.CriticalMassMediaAppID:
                    case CMM.RatingsDashboard.CriticalMassMediaAppID:
                    case CMM.KicksAndKissesReport.CriticalMassMediaAppID:
                    case CMM.TallyReport.CriticalMassMediaAppID:
                    case CMM.PPMOccasionsReport.CriticalMassMediaAppID:
                    case CMM.MarketHighlightReport.CriticalMassMediaAppID:
                    case CMM.MonthlyCARReport.CriticalMassMediaAppID:
                    case CMM.EarlyWarningReport.CriticalMassMediaAppID:
                    case CMM.AtAGlanceReport.CriticalMassMediaAppID:
                    case CMM.DemoBreakoutReport.CriticalMassMediaAppID:
                    case CMM.MarketTrendsReport.CriticalMassMediaAppID:
                    case CMM.QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID:
                    case CMM.DaypartContributionDiaryReport.CriticalMassMediaAppID:
                        if (this.ReportID == 0)
                        {
                            webSiteVirtualDrive = webSite + "vd-UserDataDownloads/";
                            downloadLink = webSiteVirtualDrive;
                            //add the user ID
                            downloadLink += this.PersonnelID.ToString() + "/";
                            //add the folder
                            downloadLink += cmmApp.DownloadFileTypeFolder + "/";
                            downloadLink += Functions.cmm_replace(this.FileName, "\\", "/");
                        }
                        return downloadLink;
                }
               
            }


            return downloadLink;

        }

        public static bool LinkExists(string webURL)
        {
            try
            {
                //Creating the HttpWebRequest
                HttpWebRequest request = WebRequest.Create(webURL) as HttpWebRequest;
                //Setting the Request method HEAD, you can also use GET too.
                request.Method = "HEAD";
                //Getting the Web Response.
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                //Returns TRUE if the Status code == 200
                response.Close();
                return (response.StatusCode == HttpStatusCode.OK);
            }
            catch
            {
                //Any exception will returns false.
                return false;
            }
        }
        public string FilePath()
        {
           
            string fullFilePath = "";
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(this.CriticalMassMediaAppID);

            if (!string.IsNullOrEmpty(cmmApp.VirtualDirectory))
            {
                switch (cmmApp.CriticalMassMediaAppID)
                {
                    case CMM.IHeartTrendReports.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(399);

                        fullFilePath += this.FileName;

                        if (Functions.FileExists(fullFilePath))
                        {
                            return fullFilePath;
                        }
                        else
                        {
                            return "";
                        }
                    case CMM.AQHGrowthChart.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(407);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.AtAGlanceReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(413);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.MonthlyCARReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(415);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.EarlyWarningReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(417);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.Worksheet3m.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(377);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.NielsenCPR.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(87);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.InsightReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(89);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.CumeDensityReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(236);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.DemoDaypartReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(275);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.MarketHighlightReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(319);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.PPMOccasionsReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(352);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.RatingsDashboard.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(345);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.QHChartBuilder.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(111);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.PanelTurnoverReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(404);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.RatingsBuilderReports.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(239);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.KicksAndKissesReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(237);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.IHeartTrendSingleFileReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(419);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.IACTrendReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(411);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.MediaMonitorMeter.WeeklyProcess.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(409);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.MediaMonitorMeter.FormatReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(427);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.NielsenEarlyMonitorPredictor.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(410);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.ToFromReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(441);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.NielsenEBook.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(473);
                        fullFilePath += this.FileName;
                        return fullFilePath;
                    case CMM.DemoBreakoutReport.CriticalMassMediaAppID:
                    case CMM.MarketTrendsReport.CriticalMassMediaAppID:
                    case CMM.DaypartContributionDiaryReport.CriticalMassMediaAppID:
                    case CMM.QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID:
                        fullFilePath = CMM.GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);
                        fullFilePath += this.FileName;
                        return fullFilePath;



                    default:
                        fullFilePath = cmmApp.DownloadFileTypeFolder;
                        break;
                }

            }
            else
            {
                fullFilePath = Globals.ClientSaveAsPath();
                fullFilePath += this.PersonnelID + "\\";
            }

            fullFilePath += cmmApp.DownloadFileTypeFolder + "\\";

            if (cmmApp.UseReportID)
            {
                fullFilePath += this.ReportID + "\\";
            }

            fullFilePath += this.FileName;

            try
            {
                if (Functions.FileExists(fullFilePath))
                {
                    return fullFilePath;
                }
            }
            finally

            {
            }

            return "";

        }


        public static string ZipFiles(int personnelID, string fileList, string fileName, int criticalMassMediaAppID = 258)
        {
            string zipFileMessage = "";
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);

            string[] fileListArray = Functions.Split(fileList);
            int totalFiles = 0;

            string dateTime = Functions.DateTimeStamp(true);

            //build the folder
            string filePath = Globals.ClientSaveAsPath();
            filePath += personnelID + "\\";
            Functions.DirectoryCreate(filePath);


            //build the folder
            filePath += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(filePath);

            //create the zip folder
            string zipFolder = filePath + dateTime + "\\";
            Functions.DirectoryCreate(zipFolder);

            string zipFileName = fileName + "_" + dateTime + ".zip";
            string zipCompletePathFileName = filePath + zipFileName;

            for (int counter= 0; counter < fileListArray.Length; counter++)
            {
                int personnelFileDownloadID = Functions.cmm_cint(fileListArray[counter]);
                if (personnelFileDownloadID > 0)
                {
                    CMM.FileDownloadLog fileDownload = new FileDownloadLog(personnelFileDownloadID);

                    string actualFilePath = fileDownload.FilePath();

                    if (!string.IsNullOrEmpty(actualFilePath))
                    {

                        FileInfo fileInfo = new FileInfo(actualFilePath);
                        string destinationfilePath = zipFolder + fileInfo.Name;

                        if (Functions.FileExists(actualFilePath))
                        {
                            Functions.FileCopy(actualFilePath, destinationfilePath);
                            totalFiles++;
                        }
                    }

                }
            }

            if (totalFiles > 0)
            {

                //zip up the files
                ZipFile.CreateFromDirectory(zipFolder, zipCompletePathFileName);

                //remove the temp file
                Functions.RemoveDirectory(zipFolder, true);

                //get some file information so we can get the size of the file
                FileInfo zipFileInfo = new FileInfo(zipCompletePathFileName);

                //let's build the file download
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);
                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                downloadLog.FileName = zipFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                //reload the fileDownload
                downloadLog = new FileDownloadLog(downloadLog.PersonnelFileDownloadID);

                zipFileMessage = downloadLog.CreateDownloadLink(DOWNLOAD_TYPE_BUTTON, "Download Zip File", personnelID);
            }
            else
            {
                zipFileMessage = "<strong>There was a problem creating the ZIP File</strong>";
            }
            
            return zipFileMessage;
        }


        public static string DionTest(int fileDownloadID)
        {
            CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog();
            int websiteType = CMM.AdminWebsite.WEBSITE_CONNECT;

            fileDownloadLog = new CMM.FileDownloadLog(fileDownloadID);
            string downloadLink = fileDownloadLog.DownloadLink(websiteType);
            return downloadLink;
        }
        /******************************************************************************************************/

        /******************************************************************************************************/


        public class HistoryLog
        {
            /******************************************************************************************************/
            private const int MasterTableID = 589;
            /******************************************************************************************************/

            /******************************************************************************************************/
            public int PersonnelFileDownloadHistoryID = 0;
            public int PersonnelFileDownloadID = 0;
            public int PersonnelID = 0;
            public string DateAdded = "";

            public bool ValidRecord = false;
            /******************************************************************************************************/

            /******************************************************************************************************/
            public HistoryLog() { }
            public HistoryLog(int personnelFileDownloadHistoryID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "FileDownloadLog.HistoryLog()";

                try
                {

                    data.StoredProcedure = "PersonnelFileDownload_Process";
                    data.AddParam("@Type", "file-download-log-history-information");
                    data.AddParam("@PersonnelFileDownloadHistoryID", personnelFileDownloadHistoryID);
                    dt = data.GetData(true, "StationPersonnel()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, localFunction);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("StationPersonnel()", Functions.WebsiteRootLocation());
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
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "FileDownloadLog.LoadRecord(" + function + ")";

                try
                {
                    this.PersonnelFileDownloadHistoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadHistoryID", localFunction));
                    this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(HistoryLog.MasterTableID, fieldName, this.PersonnelFileDownloadHistoryID, fieldValue, trackChanges);
            }
            public static string Update(int personnelFileDownloadHistoryID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                HistoryLog historyLog = new HistoryLog(personnelFileDownloadHistoryID);
                historyLog.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public static void Add(int personnelID, int personnelFileDownloadID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "HistoryLog.Add()";

                try
                {
                    data.StoredProcedure = "PersonnelFileDownload_Process";
                    data.AddParam("@Type", "file-download-log-history-add");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@PersonnelFileDownloadID", personnelFileDownloadID);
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

                return;
            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public static HistoryLog[] ListByDownload(int personnelFileDownloadID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                HistoryLog[] logList = new HistoryLog[0];
                int counter = 0;
                string localFunction = "CMM.FileDownloadLog.HistoryLog.List()";
                try
                {

                    data.StoredProcedure = "PersonnelFileDownload_Process";
                    data.AddParam("@Type", "file-download-log-history-list-by-download");
                    data.AddParam("@PersonnelFileDownloadID", personnelFileDownloadID);
                    dt = data.GetData(true, localFunction);
                    logList = new HistoryLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        logList[counter] = new HistoryLog();
                        logList[counter].LoadRecord(row, localFunction);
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

                return logList;

            }
            public static HistoryLog[] ListByPersonnelID(int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                HistoryLog[] logList = new HistoryLog[0];
                int counter = 0;
                string localFunction = "CMM.FileDownloadLog.HistoryLog.List()";
                try
                {

                    data.StoredProcedure = "PersonnelFileDownload_Process";
                    data.AddParam("@Type", "file-download-log-history-list-by-user");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, localFunction);
                    logList = new HistoryLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        logList[counter] = new HistoryLog();
                        logList[counter].LoadRecord(row, localFunction);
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

                return logList;

            }
            public static HistoryLog[] ListByApp(int cmmAppID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                HistoryLog[] logList = new HistoryLog[0];
                int counter = 0;
                string localFunction = "CMM.FileDownloadLog.HistoryLog.ListByApp()";
                try
                {

                    data.StoredProcedure = "PersonnelFileDownload_Process";
                    data.AddParam("@Type", "file-download-log-history-list-by-app");
                    data.AddParam("@CriticalMassMediaAppID", cmmAppID);
                    dt = data.GetData(true, localFunction);
                    logList = new HistoryLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        logList[counter] = new HistoryLog();
                        logList[counter].LoadRecord(row, localFunction);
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

                return logList;

            }

            public static HistoryLog[] FilterNumberOfDays(CMM.FileDownloadLog.HistoryLog[] logList, int numDays)
            {
                if (numDays == 0)
                {
                    return logList;
                }

                string todaysDate = Functions.Today();

                for (int counter = 0; counter < logList.Length; counter++)
                {
                    HistoryLog log = logList[counter];
                    log.ValidRecord = false;

                    int dateDiff = Functions.cmm_dateDiff(todaysDate, log.DateAdded);
                    if (dateDiff <= numDays)
                    {
                        log.ValidRecord = true;
                    }
                }

                logList = Array.FindAll(logList, x => x.ValidRecord == true);
                return logList;
            }

            public static HistoryLog[] FilterByUserID(CMM.FileDownloadLog.HistoryLog[] logList, int personnelID)
            {

                //create a seperate filter
                HistoryLog[] filteredLogLlist = Array.FindAll(logList, x => x.PersonnelFileDownloadHistoryID > 0);


                for (int counter = 0; counter < filteredLogLlist.Length; counter++)
                {
                    HistoryLog log = filteredLogLlist[counter];
                    log.ValidRecord = false;

                    if (log.PersonnelID == personnelID)
                    {
                        log.ValidRecord = true;
                    }
                }

                filteredLogLlist = Array.FindAll(filteredLogLlist, x => x.ValidRecord == true);
                return filteredLogLlist;
            }
            /******************************************************************************************************/


        }

    }
}
