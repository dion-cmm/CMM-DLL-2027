using DocumentFormat.OpenXml.Office2019.Presentation;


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
    public class NielsenEarlyMonitorPredictor
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 197;
        /*************************************************************************/

        #region
        public NielsenEarlyMonitorPredictor()
        {

        }

        #endregion


   
        public static Personnel[] MarketReportPermissionList()
        {
            //DJR 7.23.22
            //this will get a list of users who have Report Permission

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = new Personnel[0];
            int counter = 0;
            string localFunction = "MediaMonitorMeter.MarketReportPermissionList";
            try
            {

                data.StoredProcedure = "NielsenEarlyMonitorPredictor_Process";
                data.AddParam("@Type", "nielsen-early-monitor-predictor-permission-list");
                dt = data.GetData(true, localFunction);
                personnelList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    personnelList[counter] = new Personnel();
                    personnelList[counter].LoadRecord(row);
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

            return personnelList;

        }

        public static string GetServerMarketFolder(CMM.Market cmmMarket)
        {
            string folderPath = "";

            /************************************************************************************************/
            /* get server folder
            /************************************************************************************************/
            folderPath = GlobalSettings.GetValue(410);

            /************************************************************************************************/
            /* add the market folder
            /************************************************************************************************/
            folderPath += cmmMarket.MarketID + "\\";
            Functions.DirectoryCreate(folderPath);

            return folderPath;

        }

        public static string GetZipFolder(CMM.Market cmmMarket)
        {
            string folderPath = "";

            /************************************************************************************************/
            /* get the server folder
            /************************************************************************************************/
            folderPath = GetServerMarketFolder(cmmMarket);

            /************************************************************************************************/
            /* add the zip
            /************************************************************************************************/
            folderPath += "zip" + "\\";
            Functions.DirectoryCreate(folderPath);

            return folderPath;

        }
        public static string GetCreationFolder(CMM.Market cmmMarket)
        {
            string folderPath = "";

            /************************************************************************************************/
            //get the temporary folder
            /************************************************************************************************/
            folderPath = GetZipFolder(cmmMarket);

            return folderPath;


        }

        public static string GetZipFileName(CMM.Market cmmMarket, NielsenCalendar releaseCalendar)
        {
            string fileName = cmmMarket.MarketName;

            string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);
            
            fileName += "_" + monthName + "_" + releaseCalendar.BookYear + "_Week_" + releaseCalendar.BookWeek + "_Nielsen_Early_Monitor_Predictor";            
            fileName += ".zip";

            fileName = Functions.CleanFileNameForDownload(fileName);
            return fileName;

        }
        public static string GetFullPathFileName(CMM.Market cmmMarket, NielsenCalendar releaseCalendar, CMM.TallyDayPartStandard dayPart)
        {
            /***************************************************************************/
            /* Based on the market and the calendar we are going to use build the name */
            /***************************************************************************/
            string folderPath = GetCreationFolder(cmmMarket);

            /***************************************************************************/
            /* Based on the market and the calendar we are going to use build the name */
            /***************************************************************************/
            string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);
            string fileName = cmmMarket.MarketName;

            /***************************************************************************/
            /* add daypart */
            /***************************************************************************/
            string dayPartName = dayPart.MediaMonitorName;

            fileName += "_" + dayPartName + "_" + monthName + "_" + releaseCalendar.BookYear + "_Week_" + releaseCalendar.BookWeek + "_Nielsen_Early_Monitor_Predictor";
            fileName += ".xlsx";

            /***************************************************************************/
            /* Clean File Name */
            /***************************************************************************/
            fileName = Functions.CleanFileNameForDownload(fileName);

            /***************************************************************************/
            /* build the full path */
            /***************************************************************************/
            string fullPath = folderPath + fileName;

            /***************************************************************************/
            /* remove file if it exists */
            /***************************************************************************/
            Functions.FileRemove(fullPath);

            /***************************************************************************/
            /* return thefull file name/path */
            /***************************************************************************/
            return fullPath;
        }
        /************************************************************************************************/


        public static string ZipFiles(CMM.Market cmmMarket, CMM.NielsenCalendar nielsenCalendar)
        {
            string zipFileName = GetZipFileName(cmmMarket, nielsenCalendar);
            string zipFolder = GetZipFolder(cmmMarket);

            //get the destination folder
            string reportDestinationFolder = GetServerMarketFolder(cmmMarket);

            //get the full destination
            string finalDestinationFileName= reportDestinationFolder + zipFileName;

            //zip up the files
            ZipFile.CreateFromDirectory(zipFolder, finalDestinationFileName);

            //then remove the market folder
            Functions.RemoveDirectory(zipFolder, true);

            //return the zip folder
            return finalDestinationFileName;
        }


        /************************************************************************************************/
        /*  For market Rerpot on Connect */
        /************************************************************************************************/
        public static MediaMonitorMarket[] CurrentReportList()
        {
            string localFunction = "NielsenEarlyMonitorPredictor.CurrentReportList";

            MediaMonitorMarket[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenEarlyMonitorPredictor_Process";
                data.AddParam("@Type", "nielsen-early-monitor-predictor-current-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new MediaMonitorMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MediaMonitorMarket();
                    reportList[counter].LoadRecord(row, localFunction);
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
        public static MediaMonitorMarket[] FilterReportListByMarket(MediaMonitorMarket[] reportList, int cmmMarketID)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                MediaMonitorMarket report = reportList[counter];
                report.ValidRecord = false;

                if (report.CMMMarketID == cmmMarketID)
                {
                    report.ValidRecord = true;
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            return reportList;
        }

        public static MediaMonitorMarket FindReport(MediaMonitorMarket[] reportList, int cmmMarketID)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                MediaMonitorMarket report = reportList[counter];
                if (report.CMMMarketID == cmmMarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            MediaMonitorMarket noReport = new MediaMonitorMarket();
            return noReport;
        }

        public static string GetDownloadLink(MediaMonitorMarket mediaMonitorMarket)
        {
            return GetDownloadLink(mediaMonitorMarket.NielsenEarlyMonitorPredictorDownloadID);
        }

        public static string GetDownloadLink(int downloadID)
        {
            string link = "";
            int personnelID = Functions.ConnectUserID();

            if (downloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(downloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON, "", personnelID);
            }

            return link;
        }


        public static void CreateWeeklyReports(bool demoTest = false)
        {
            MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
            mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.WeeklyPreliminaryDownloaded == true);
            mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.WeeklyReleaseDownloaded == true);
            mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);

            if (!demoTest)
            {
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.NielsenEarlyMonitorPredictorReportBuilt == false);

            }
            else
            {
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorMarketID > 0);
            }

            //get daypart list
            CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

            //****************************************************************************
            //generate and update the Market Log that it's been generated
            //****************************************************************************
            NielsenCalendar currentCalendar = MediaMonitorMeter.GetMostRecentDataCalendar();

            for (int counter = 0; counter < mediaMonitorMarketList.Length; counter++)
            {
                MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[counter];
                CMM.Market cmmMarket = new CMM.Market(mediaMonitorMarket.CMMMarketID);

                //****************************************************************************
                CMM.MediaMonitorMeter.UpdateProcessingLog("--- Create Early Predictor | " + cmmMarket.MarketName + " (" + (counter + 1) + " of " + mediaMonitorMarketList.Length + ")");

                int numMonths = 15;

                //****************************************************************************
                //make sure market folder no longer exists
                //****************************************************************************
                string tempReportFolder = GetServerMarketFolder(cmmMarket);
                Functions.RemoveDirectory(tempReportFolder, true);
                Functions.DirectoryCreate(tempReportFolder);

                //****************************************************************************
                //loop through the dayparts
                //****************************************************************************
                for (int dayPartCounter = 0; dayPartCounter <  dayPartList.Length; dayPartCounter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                    NielsenEarlyMonitorPredictor.Excel.GenerateExcel(mediaMonitorMarket, cmmMarket, numMonths, 0, dayPart);
                }


                //****************************************************************************
                //now let's zip up
                //****************************************************************************
                string zipFileName = ZipFiles(cmmMarket, currentCalendar);

                //****************************************************************************
                //create download log
                //****************************************************************************
                FileInfo fileInfo = new FileInfo(zipFileName);
                string filePath = cmmMarket.MarketID + "\\" + fileInfo.Name;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", 0);
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.NielsenEarlyMonitorPredictor.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", filePath);

                //****************************************************************************
                //update Media Market settings
                //****************************************************************************
                mediaMonitorMarket.Update("NielsenEarlyMonitorPredictorDownloadID", fileDownloadLog.PersonnelFileDownloadID);
                mediaMonitorMarket.Update("NielsenEarlyMonitorPredictorReportBuilt", true);


            }
        }
        public static void SendWeeklyReports(CMM.CriticalMassMediaApp cmmApp, int currentStepNumber, int totalSteps, bool demoTest = false)
        {
            //****************************************************************************
            //****************************************************************************
            //this will generate and send out the email to everyone who needs it
            //****************************************************************************
            //****************************************************************************


            //****************************************************************************
            //get a list of all Media Monitor Markets and then only those with a panel id
            //which would be PPM stations
            //****************************************************************************
            MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
            mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);
            int numTotalMarkets = mediaMonitorMarketList.Length;

            //****************************************************************************
            //now figure out what reports were built and how many
            //****************************************************************************
            mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.NielsenEarlyMonitorPredictorReportBuilt);
            int numReportsBuilt = mediaMonitorMarketList.Length;

            //****************************************************************************
            //now figure out what reports were built and how many
            //****************************************************************************
            if (!demoTest)
            {
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.NielsenEarlyMonitorPredictorReportSent == false);
            }

            //****************************************************************************
            //only send emails if all reports are done
            //****************************************************************************
            if (!demoTest)
            {
                if ((numTotalMarkets != numReportsBuilt) || (mediaMonitorMarketList.Length == 0))
                {
                    return;
                }
            }

            //****************************************************************************
            //Get the weeks current calendar
            //****************************************************************************
            NielsenCalendar currentCalendar = CMM.MediaMonitorMeter.GetMostRecentDataCalendar();
            string monthName = Functions.GetMonthName(currentCalendar.BookMonth);
            int bookWeek = currentCalendar.BookWeek;
            int bookYear = currentCalendar.BookYear;


            #region
            //***********************************************************
            //Get list of users who are supposed to get the reports
            //***********************************************************
            CMM.Personnel[] permissionList = CMM.NielsenEarlyMonitorPredictor.ConnectAccess.EmailReportPermissionList();

            if (demoTest)
            {
                permissionList = new Personnel[1];
                permissionList[0] = new Personnel(36353);

            }

            //***********************************************************
            //make sure we have emails.  If not remove them
            //***********************************************************
            for (int personnelCounter = 0; personnelCounter < permissionList.Length; personnelCounter++)
            {
                //***********************************************************
                //quick reference to the user and variable to store the report links
                //***********************************************************
                CMM.Personnel personnel = permissionList[personnelCounter];
                personnel.ValidRecord = true;

                if (string.IsNullOrEmpty(personnel.Email))
                {
                    personnel.Update("TonyTravattoReportSendEmail", false);
                    personnel.ValidRecord = false;
                }
            }

            //***********************************************************
            //filter the good records
            //***********************************************************
            permissionList = Array.FindAll(permissionList, x => x.ValidRecord == true);
            
            //***********************************************************
            //loop through each user
            //***********************************************************
            for (int personnelCounter = 0; personnelCounter < permissionList.Length; personnelCounter++)
            {
                //***********************************************************
                //UPDATE LOG
                //***********************************************************
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Send Nielsen Early Monitor Reports | Personnel(" + (personnelCounter + 1) + " of " + permissionList.Length + ")";
                cmmApp.UpdateProcessingLog();

                //***********************************************************
                //quick reference to the user and variable to store the report links
                //***********************************************************
                CMM.Personnel personnel = permissionList[personnelCounter];
                string reportLinks = "";
                
                //***********************************************************
                //get market permissions list for that user
                //***********************************************************
                MediaMonitorMarket[] mediaMonitorMarketPermissionList = ConnectAccess.MediaMonitorMarketPermissionList(personnel);

                //***********************************************************
                //Create Zip Folder
                //***********************************************************
                if (mediaMonitorMarketPermissionList.Length > 0)
                {

                    CMM.CriticalMassMediaApp appEarlyPredictorPersonal = new CriticalMassMediaApp(270);

                    #region
                    string individualFilePath = Globals.ClientSaveAsPath();
                    individualFilePath += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(individualFilePath);

                    individualFilePath += appEarlyPredictorPersonal.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(individualFilePath);

                    //need to clear out the folder
                    Functions.RemoveDirectory(individualFilePath, true);

                    //recreate the folder
                    Functions.DirectoryCreate(individualFilePath);
                    #endregion

                    string zipPath = Globals.ClientSaveAsPath();
                    zipPath += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(zipPath);

                    zipPath += appEarlyPredictorPersonal.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(zipPath);

                    string bookPath = currentCalendar.BookYear + "_" + Functions.cmm_leadingZeros(currentCalendar.BookMonth, 2) + "_Wk" + currentCalendar.BookWeek;
                    zipPath += bookPath + "\\";
                    Functions.DirectoryCreate(zipPath);

                    string finalZipFinalFileName = individualFilePath;
                    finalZipFinalFileName += "Nielsen_Early_Predictor_Files_" + bookPath + ".zip";


                    //***********************************************************
                    //loop through each market permsission the user has
                    //***********************************************************
                    for (int marketPermissionCounter = 0; marketPermissionCounter < mediaMonitorMarketPermissionList.Length; marketPermissionCounter++)
                    {
                        //***********************************************************
                        //quick variable to the market
                        //***********************************************************
                        MediaMonitorMarket permssionMarket = mediaMonitorMarketPermissionList[marketPermissionCounter];

                        //***********************************************************
                        //loop through each market
                        //***********************************************************
                        for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                        {
                            //***********************************************************
                            //quick variable reference
                            //***********************************************************
                            MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];
                            CMM.Market cmmMarket = new CMM.Market(mediaMonitorMarket.CMMMarketID);

                            //***********************************************************
                            //check to see if we found the Media Monitor Market
                            //***********************************************************
                            if (permssionMarket.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID)
                            {
                                //***********************************************************
                                //make sure there is a file name that we can attach
                                //***********************************************************
                                if (mediaMonitorMarket.NielsenEarlyMonitorPredictorDownloadID > 0)
                                {
                                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(mediaMonitorMarket.NielsenEarlyMonitorPredictorDownloadID);
                                    reportLinks += downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, cmmMarket.MarketName + " Report", personnel.PersonnelID);
                                    reportLinks += "<br>";

                                    //get the file log and it's path
                                    string fullDownloadPath = downloadLog.FilePath();

                                    //get file info information
                                    FileInfo fileInfo = new FileInfo(fullDownloadPath);

                                    //get the fullpath names
                                    string copyZipFileName = zipPath + fileInfo.Name;

                                    //copy the folder to the local folder
                                    Functions.FileCopy(fileInfo.FullName, copyZipFileName, false);

                                }
                            }
                        }

                    }

                    //***********************************************************
                    //Send out the email 
                    //***********************************************************
                    if (!string.IsNullOrEmpty(reportLinks))
                    {
                        //***********************************************************
                        //now zip up the files into one
                        //***********************************************************
                        Functions.FileRemove(finalZipFinalFileName);
                        ZipFile.CreateFromDirectory(zipPath, finalZipFinalFileName);

                        //***********************************************************
                        //remove the folder
                        //***********************************************************
                        Functions.RemoveDirectory(zipPath,true);

                        //***********************************************************
                        //build the download log
                        //***********************************************************
                        CMM.FileDownloadLog zipDownloadLog = new CMM.FileDownloadLog();
                        zipDownloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);  //personnel id =0 so that it will download for everyone

                        FileInfo zipFileInfo = new FileInfo(finalZipFinalFileName);

                        zipDownloadLog.CriticalMassMediaAppID = appEarlyPredictorPersonal.CriticalMassMediaAppID;
                        zipDownloadLog.Update("CriticalMassMediaAppID", zipDownloadLog.CriticalMassMediaAppID);

                        zipDownloadLog.FileName = zipFileInfo.Name;
                        zipDownloadLog.Update("FileName", zipDownloadLog.FileName);


                        string singleFileLink = zipDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Single File Zip", personnel.PersonnelID);



                        CMM.Email email = new Email(Email.CONNECT, 212);
                        email.To = personnel.Email;
                        email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", bookYear);
                        email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                        email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[YEAR]", bookYear);
                        email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                        email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", reportLinks);
                        email.Message = Functions.cmm_replace(email.Message, "[SINGLE_FILE]", singleFileLink);

                        email.CriticalMassMediaAppID = NielsenEarlyMonitorPredictor.CriticalMassMediaAppID;
                        email.Send();
                    }
                }
            }

            #endregion


            //***********************************************************
            //loop through each market and market them as being sent
            //***********************************************************
            for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
            {
                //***********************************************************
                //quick variable reference
                //***********************************************************
                MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                //***********************************************************
                //update the report is sent
                //***********************************************************
                mediaMonitorMarket.Update("NielsenEarlyMonitorPredictorReportSent", true);
            }

        }
        /************************************************************************************************/
        /************************************************************************************************/

        /************************************************************************************************/
        /************************************************************************************************/
        public class ConnectAccess
        {        
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 197;
            /*************************************************************************/

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenEarlyMonitorPredictor.ConnectAccess.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.TonyTravattoReportAllAccess))
                {
                    return true;
                }

                if (personnel.TonyTravattoReportAccess)
                {
                    return true;
                }
                //otherwise they have don't have aaccess
                return false;
            }
            public static MediaMonitorMarket[] MediaMonitorMarketPermissionList(Personnel personnel)
            {
                MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);

                CMM.Market[] marketList = Market.List();

                CMM.ConnectPermissions[] permissionList = CMM.ConnectPermissions.GetPermissionList(personnel.PersonnelID);
                marketList = CMM.ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.TonyTravattoReportAllAccess, permissionList);

                for (int mediaMonitorMarketCounter = 0; mediaMonitorMarketCounter < mediaMonitorMarketList.Length; mediaMonitorMarketCounter++)
                {
                    MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[mediaMonitorMarketCounter];
                    mediaMonitorMarket.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = marketList[marketCounter];

                        if (mediaMonitorMarket.CMMMarketID == cmmMarket.MarketID)
                        {
                            mediaMonitorMarket.ValidRecord = true;
                        }
                    }

                }

                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.ValidRecord == true);

                return mediaMonitorMarketList;
            }
            public static Personnel[] EmailReportPermissionList()
            {
                //DJR 8.13.22
                //this will get a list of users who are setup to recieve the wekly emails

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] personnelList = new Personnel[0];
                int counter = 0;
                string localFunction = "NielsenEarlyMonitorPredictor.EmailReportPermissionList";
                try
                {

                    data.StoredProcedure = "NielsenEarlyMonitorPredictor_Process";
                    data.AddParam("@Type", "nielsen-early-monitor-predictor-email-report-permission-list");
                    dt = data.GetData(true, localFunction);
                    personnelList = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        personnelList[counter] = new Personnel();
                        personnelList[counter].LoadRecord(row);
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

                return personnelList;

            }
        }

        /************************************************************************************************/
        /************************************************************************************************/
        public class Excel
        {
            
            public static NielsenCalendar[] GetCalendars(NielsenCalendar currentCalendar, int numMonths)
            {

                /************************************************************************************************/
                /* Get list of all calendars in DESC order and set the ValidRecord to false
                /************************************************************************************************/
                NielsenCalendar[] releaseCalendarList = NielsenCalendar.ListDescendingWeekAscending();
                releaseCalendarList = Array.FindAll(releaseCalendarList, x => x.BookWeek != 99);

                releaseCalendarList = NielsenCalendar.SetValidRecord(releaseCalendarList, false);

                /************************************************************************************************/
                /* loop through all the calendars and tag the same month/year combo and since every previous */
                /* month would be 4 later, do that for the number of months */
                /************************************************************************************************/
                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    /************************************************************************************************/
                    /* Quick refernece */
                    /************************************************************************************************/
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];


                    /************************************************************************************************/
                    /* check if the year/month match*/
                    /************************************************************************************************/
                    if ((releaseCalendar.BookYear == currentCalendar.BookYear) && (releaseCalendar.BookMonth==currentCalendar.BookMonth))
                    {
                        /************************************************************************************************/
                        /* mark the record as valid */
                        /************************************************************************************************/
                        releaseCalendar.ValidRecord = true;

                        /************************************************************************************************/
                        /* Tag how many months we want to use + 1 for previous calculations */
                        /************************************************************************************************/
                        for (int monthCounter = 1; monthCounter <= numMonths + 1; monthCounter++)
                        {
                            releaseCalendarList[calendarCounter + (4 * monthCounter)].ValidRecord = true;
                        }
                    }
                }

                /************************************************************************************************/
                /* filter out the good calendars */
                /************************************************************************************************/
                releaseCalendarList = Array.FindAll(releaseCalendarList, x => x.ValidRecord == true);

                /************************************************************************************************/
                /* return th e list */
                /************************************************************************************************/
                return releaseCalendarList;
            }
            public static string WriteWeekHeader(NielsenCalendar releaseCalendar)
            {
                /************************************************************************************************/
                /* This will just write out an easy header for the excel  based on the current book/calendar    */
                /************************************************************************************************/
                string writeHeader = "";

                /************************************************************************************************/
                /* Get the string month */
                /************************************************************************************************/
                string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);

                /************************************************************************************************/
                /* finish building header */
                /************************************************************************************************/
                writeHeader = monthName + " " + releaseCalendar.BookYear + " Week " + releaseCalendar.BookWeek + " (" + Functions.cmm_date(releaseCalendar.WeekStartDate) + "-" + Functions.cmm_date(releaseCalendar.WeekEndDate) + ")";

                /************************************************************************************************/
                /* return the header */
                /************************************************************************************************/
                return writeHeader;
            }
            public static double GetDemoValue(string demoName, MediaMonitorMeter stationMeterDataWeek)
            {
                /************************************************************************************************/
                /* This function converts the demo name to the field to pull from the stationMeterData */
                /************************************************************************************************/
                double meterValue = 0;

                switch (demoName)
                {
                    case "Persons6Plus":
                        if (stationMeterDataWeek.Persons6PlusPre <= 0)
                        {
                            if (stationMeterDataWeek.Persons6Plus < 0)
                            {
                                meterValue = 0;
                            }
                            else
                            {
                                meterValue = stationMeterDataWeek.Persons6Plus;
                            }
                        }
                        else
                        {
                            //  meterValue = stationMeterDataWeek.Persons6PlusPre;
                             meterValue = stationMeterDataWeek.Persons6Plus;

                        }
                        break;
                    case "Persons1834":
                        if (stationMeterDataWeek.Persons1834Pre <= 0)
                        {
                            if (stationMeterDataWeek.Persons1834 < 0)
                            {
                                meterValue = 0;
                            }
                            else
                            {
                                meterValue = stationMeterDataWeek.Persons1834;
                            }
                        }
                        else
                        {
                       //     meterValue = stationMeterDataWeek.Persons1834Pre;
                            meterValue = stationMeterDataWeek.Persons1834;
                        }
                        break;
                    case "Persons1849":
                        if (stationMeterDataWeek.Persons1849Pre <= 0)
                        {
                            if (stationMeterDataWeek.Persons1849 < 0)
                            {
                                meterValue = 0;
                            }
                            else
                            {
                                meterValue = stationMeterDataWeek.Persons1849;
                            }
                        }
                        else
                        {
                      //      meterValue = stationMeterDataWeek.Persons1849Pre;
                            meterValue = stationMeterDataWeek.Persons1849;
                        }
                        break;
                    case "Persons2554":
                        if (stationMeterDataWeek.Persons2554Pre <= 0)
                        {
                            if (stationMeterDataWeek.Persons2554 < 0)
                            {
                                meterValue = 0;
                            }
                            else
                            {
                                meterValue = stationMeterDataWeek.Persons2554;
                            }
                        }
                        else
                        {
                      //      meterValue = stationMeterDataWeek.Persons2554Pre;
                            meterValue = stationMeterDataWeek.Persons2554;
                        }
                        break;
                }

                return meterValue;
            }
            public static double GetDemoValue(string demoName, MediaMonitorMeter stationMeterDataWeek1, MediaMonitorMeter stationMeterDataWeek2, MediaMonitorMeter stationMeterDataWeek3, MediaMonitorMeter stationMeterDataWeek4 )
            {
                /************************************************************************************************/
                /* This function will bring in the last 4 week of meterdata and get teh valuess */
                /************************************************************************************************/

                /************************************************************************************************/
                /* variables to store information and compute averages
                /************************************************************************************************/
                double week1Value = 0;
                double week2Value = 0;
                double week3Value = 0;
                double week4Value = 0;

                double groupAverage = 0;
                int recordCounter = 0;
                double totalWeekValue = 0;

                /************************************************************************************************/
                /* for each station meter, make sure there is a station record and then update the counter */
                /************************************************************************************************/
                if (stationMeterDataWeek1.MediaMonitorStationID > 0)
                {
                    week1Value = GetDemoValue(demoName, stationMeterDataWeek1);   
                    
                    if (week1Value > 0)
                    {
                        recordCounter++;
                    }
                    else
                    {
                        week1Value = 0;
                    }
                }

                if (stationMeterDataWeek2.MediaMonitorStationID > 0)
                {
                    week2Value = GetDemoValue(demoName, stationMeterDataWeek2);
                    if (week2Value > 0)
                    {
                        recordCounter++;
                    }
                    else
                    {
                        week2Value = 0;
                    }
                }

                if (stationMeterDataWeek3.MediaMonitorStationID > 0)
                {
                    week3Value = GetDemoValue(demoName, stationMeterDataWeek3);
                    if (week3Value > 0)
                    {
                        recordCounter++;
                    }
                    else
                    {
                        week3Value = 0;
                    }
                }

                if (stationMeterDataWeek4.MediaMonitorStationID > 0)
                {
                    week4Value = GetDemoValue(demoName, stationMeterDataWeek4);
                    if (week4Value > 0)
                    {
                        recordCounter++;
                    }
                    else
                    {
                        week4Value = 0;
                    }
                }


                /************************************************************************************************/
                /* Total up the values we have and average it by number of records included
                /************************************************************************************************/
                totalWeekValue = week1Value + week2Value + week3Value + week4Value;
                groupAverage = Functions.cmm_divide(totalWeekValue, recordCounter);

                /************************************************************************************************/
                /* return the value */
                /************************************************************************************************/
                return groupAverage;
            }
            public static MediaMonitorMeter CalculatDemos(MediaMonitorMeter meterData, int calendarIndex, NielsenCalendar[] releaseCalendarList)
            {
                /*************************************************************************************************/
                /* this function will bring the in the Calendar List and the calendar index we need to work with */
                /*                                                                                               */
                /* This will compute a formula wher it uses 5 groups of data */
                /* GROUP 1: The total meter average of that station for the week (not demos can't be done until */
                /* full release which is why we are trying to compute them                                      */
                /* GROUP 2: The total meter average of ALL Stations for that week                               */
                /* GROUP 3: Last 4 Weeks Market Avaerage                             */
                /* GROUP 4: Last 4 Weeks Station Avaerage                             */
                /* GROUP 5: Last 4 Weeks of Specific Demo                            */
                /*************************************************************************************************/

                /************************************************************************************************/
                /* quick reference to the main calendar to start with */
                /************************************************************************************************/
                NielsenCalendar releaseCalendar = releaseCalendarList[calendarIndex];

                /************************************************************************************************/
                /* to do the demo calculations we need the last 4 calendars
                /************************************************************************************************/
                NielsenCalendar previousWeek1Calendar = releaseCalendarList[calendarIndex - 1];
                NielsenCalendar previousWeek2Calendar = releaseCalendarList[calendarIndex - 2];
                NielsenCalendar previousWeek3Calendar = releaseCalendarList[calendarIndex - 3];
                NielsenCalendar previousWeek4Calendar = releaseCalendarList[calendarIndex - 4];

                /************************************************************************************************/
                /* get the station Meter Monitor Data
                /************************************************************************************************/
                MediaMonitorMeter stationMediaMonitorMeterWeek1 = MediaMonitorMeter.FindWithOutFormat(previousWeek1Calendar.MediaMonitorMeterData, meterData.MediaMonitorStationID);
                MediaMonitorMeter stationMediaMonitorMeterWeek2 = MediaMonitorMeter.FindWithOutFormat(previousWeek2Calendar.MediaMonitorMeterData, meterData.MediaMonitorStationID);
                MediaMonitorMeter stationMediaMonitorMeterWeek3 = MediaMonitorMeter.FindWithOutFormat(previousWeek3Calendar.MediaMonitorMeterData, meterData.MediaMonitorStationID);
                MediaMonitorMeter stationMediaMonitorMeterWeek4 = MediaMonitorMeter.FindWithOutFormat(previousWeek4Calendar.MediaMonitorMeterData, meterData.MediaMonitorStationID);

                /************************************************************************************************/
                /* GROUP 1: The total meter average of that station for the week
                /************************************************************************************************/
                double g1StationWeeklyAverage = meterData.MediaMonitorValueToUse;

                /************************************************************************************************/
                /* GROUP 2: The total meter average of ALL Stations for that week  */
                /************************************************************************************************/
                double g2MarketAverage = releaseCalendar.TotalMeterAverage;

                /************************************************************************************************/
                //Group 3 - Last 4 Total Market Averages
                /************************************************************************************************/
                double g3TotalMarketAverageSum = previousWeek1Calendar.TotalMeterAverage;
                g3TotalMarketAverageSum += previousWeek2Calendar.TotalMeterAverage;
                g3TotalMarketAverageSum += previousWeek3Calendar.TotalMeterAverage;
                g3TotalMarketAverageSum += previousWeek4Calendar.TotalMeterAverage;
                double g3TotalMarketAverage = Functions.cmm_divide(g3TotalMarketAverageSum, 4);

                /************************************************************************************************/
                //Group 4 - Last 4 Station Averages
                //Only average where this a station record
                /************************************************************************************************/
                #region
                int recordCounter = 0;
                double g4TotalStationAverageSum = 0;
                if (stationMediaMonitorMeterWeek1.MediaMonitorStationID > 0)
                {
                    g4TotalStationAverageSum += stationMediaMonitorMeterWeek1.MediaMonitorValueToUse;
                    recordCounter++;
                }
                if (stationMediaMonitorMeterWeek2.MediaMonitorStationID > 0)
                {
                    g4TotalStationAverageSum += stationMediaMonitorMeterWeek2.MediaMonitorValueToUse;
                    recordCounter++;
                }
                if (stationMediaMonitorMeterWeek3.MediaMonitorStationID > 0)
                {
                    g4TotalStationAverageSum += stationMediaMonitorMeterWeek3.MediaMonitorValueToUse;
                    recordCounter++;
                }
                if (stationMediaMonitorMeterWeek4.MediaMonitorStationID > 0)
                {
                    g4TotalStationAverageSum += stationMediaMonitorMeterWeek4.MediaMonitorValueToUse;
                    recordCounter++;
                }
                double g4TotalMarketAverage = Functions.cmm_divide(g4TotalStationAverageSum, recordCounter);
                #endregion

                /************************************************************************************************/
                //Group X - usese the formaula to include everything but Group 5
                //FINAL FORMULA: (G1 / ((G2/G3) * G4)) * G5
                /************************************************************************************************/
                //comnpute the value 
                double groupX1Value = Functions.cmm_divide(g2MarketAverage, g3TotalMarketAverage);
                double groupX2Value = groupX1Value * g4TotalMarketAverage;
                double groupX3Value = Functions.cmm_divide(g1StationWeeklyAverage, groupX2Value);

                /************************************************************************************************/
                //Group 5 - uses the last 4 weeks of the demo we are looking for
                //Only average where this a station record
                /************************************************************************************************/
                double averagePersons6Plus = GetDemoValue("Persons6Plus", stationMediaMonitorMeterWeek1, stationMediaMonitorMeterWeek2, stationMediaMonitorMeterWeek3, stationMediaMonitorMeterWeek4);
                double averagePersons1834 = GetDemoValue("Persons1834", stationMediaMonitorMeterWeek1, stationMediaMonitorMeterWeek2, stationMediaMonitorMeterWeek3, stationMediaMonitorMeterWeek4);
                double averagePersons1849 = GetDemoValue("Persons1849", stationMediaMonitorMeterWeek1, stationMediaMonitorMeterWeek2, stationMediaMonitorMeterWeek3, stationMediaMonitorMeterWeek4);
                double average6Persons2554 = GetDemoValue("Persons2554", stationMediaMonitorMeterWeek1, stationMediaMonitorMeterWeek2, stationMediaMonitorMeterWeek3, stationMediaMonitorMeterWeek4);

                /************************************************************************************************/
                //based on teh value of the main part of the function, multiple the averages
                /************************************************************************************************/
                double finalPersons6Plus = groupX3Value * averagePersons6Plus;
                double finalPersons1834 = groupX3Value * averagePersons1834;
                double finalPersons1849= groupX3Value * averagePersons1849;
                double finalPersons2554 = groupX3Value * average6Persons2554;

                /************************************************************************************************/
                //for each Demo, set the PRE value and then check if the main value = -1
                //if it's -1, then set that value to the calculated value and tag the calculated variable
                //for formatting purposes of the Excel
                /************************************************************************************************/
                #region
                meterData.Persons6PlusPre = finalPersons6Plus;
                if (meterData.Persons6Plus == - 1)
                {
                    meterData.Persons6Plus = meterData.Persons6PlusPre;
                    meterData.Person6PlusCalculated = true;
                }
                if ((meterData.Persons6PlusPre == 0) && (meterData.Persons6Plus > 0))
                {
                    meterData.Persons6PlusPre = meterData.Persons6Plus;
                }

                meterData.Persons1834Pre = finalPersons1834;
                if (meterData.Persons1834 == -1)
                {
                    meterData.Persons1834 = meterData.Persons1834Pre;
                    meterData.Person1834Calculated = true;
                }
                if ((meterData.Persons1834Pre == 0) && (meterData.Persons1834 > 0))
                {
                    meterData.Persons1834Pre = meterData.Persons1834;
                }

                meterData.Persons1849Pre = finalPersons1849;
                if (meterData.Persons1849 == -1)
                {
                    meterData.Persons1849 = meterData.Persons1849Pre;
                    meterData.Person1849Calculated = true;
                }
                if ((meterData.Persons1849Pre == 0) && (meterData.Persons1849 > 0))
                {
                    meterData.Persons1849Pre = meterData.Persons1849;
                }

                meterData.Persons2554Pre = finalPersons2554;
                if (meterData.Persons2554 == -1)
                {
                    meterData.Persons2554 = meterData.Persons2554Pre;
                    meterData.Person2554Calculated = true;
                }
                if ((meterData.Persons2554Pre == 0) && (meterData.Persons2554 > 0))
                {
                    meterData.Persons2554Pre = meterData.Persons2554;
                }
                #endregion


                /************************************************************************************************/
                //return the station meter record with the new caclulations
                /************************************************************************************************/
                return meterData;
            }
            public static NielsenCalendar[] ComputeSummaryTotals(NielsenCalendar[] releaseCalendarList, MediaMonitorStation[] stationList)
            {
                /*************************************************************************************************/
                // For each calendar compute average and total values and for iHeartStations
                // in addition, set the original order so we can reorder later after we need to do the Demo Calcs
                /*************************************************************************************************/
                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    /*************************************************************************************************/
                    //Set quick reference and set the Origianl Order 
                    /*************************************************************************************************/
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];
                    releaseCalendar.OriginalOrder = calendarCounter;

                    /*************************************************************************************************/
                    //set up some global variables to work with
                    /*************************************************************************************************/
                    double totalMeterValue = 0;
                    int totalMeterCounter = 0;

                    /*************************************************************************************************/
                    //for each set (station) of media montor data for the calendar 
                    /*************************************************************************************************/
                    for (int meterCounter = 0; meterCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        /*************************************************************************************************/
                        //quick reference to the meter data
                        /*************************************************************************************************/
                        MediaMonitorMeter mediaMonitorMeter = releaseCalendar.MediaMonitorMeterData[meterCounter];

                        /*************************************************************************************************/
                        //compute weekly average based on Thur-Wed
                        /*************************************************************************************************/
                        #region
                        double totalWeekTotal = 0;
                        int numberValuesUsed = 0;
                        if (mediaMonitorMeter.ThursdayValue >=0)
                        {
                            totalWeekTotal += mediaMonitorMeter.ThursdayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.FridayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.FridayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.SaturdayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.SaturdayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.SundayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.SundayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.MondayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.MondayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.TuesdayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.TuesdayValue;
                            numberValuesUsed++;
                        }

                        if (mediaMonitorMeter.WednesdayValue >= 0)
                        {
                            totalWeekTotal += mediaMonitorMeter.WednesdayValue;
                            numberValuesUsed++;
                        }
                        
                        if (numberValuesUsed > 0)
                        {
                            mediaMonitorMeter.WeeklyAverage = Functions.cmm_divide(totalWeekTotal, numberValuesUsed);
                        }

                        if ((mediaMonitorMeter.WeeklyAverage == 0) && (mediaMonitorMeter.AvgPanelists > 0))
                        {
                            mediaMonitorMeter.WeeklyAverage = mediaMonitorMeter.AvgPanelists;

                        }
                        
                        #endregion

                        /*************************************************************************************************/
                        //Not sure which value to use (seems AvgPanelists) but tony was using the Weekly Avg (thur-wed)
                        //this value is what will show up on Excel and what is used for the Demo Calculation
                        /*************************************************************************************************/
                        #region
                        mediaMonitorMeter.MediaMonitorValueToUse = mediaMonitorMeter.WeeklyAverage;
                        #endregion

                        /*************************************************************************************************/
                        //based on the value to use, keep a runnign total and a counter so we ccan do an average
                        /*************************************************************************************************/
                        totalMeterValue += mediaMonitorMeter.MediaMonitorValueToUse;
                        totalMeterCounter++;

                        /*************************************************************************************************/
                        //basd on the station list, find the station and see if it's iHeartMeda to keep track of their totals
                        /*************************************************************************************************/
                        #region
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(stationList, mediaMonitorMeter.MediaMonitorStationID);
                        if (mediaMonitorStation.iHeartMediaStation)
                        {
                            releaseCalendar.IHeartMediaTotalMeterCount += mediaMonitorMeter.MediaMonitorValueToUse;

                            releaseCalendar.IHeartMediaTotal6Plus += mediaMonitorMeter.Persons6Plus;
                            releaseCalendar.IHeartMediaTotal1834 += mediaMonitorMeter.Persons1834;
                            releaseCalendar.IHeartMediaTotal1849 += mediaMonitorMeter.Persons1849;
                            releaseCalendar.IHeartMediaTotal2554 += mediaMonitorMeter.Persons2554;

                        }
                        #endregion
                    }

                    /*************************************************************************************************/
                    //now that we have the complete total, go through each meter data again and compute the 
                    //share % for each record
                    /*************************************************************************************************/
                    for (int meterCounter = 0; meterCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        MediaMonitorMeter mediaMonitorMeter = releaseCalendar.MediaMonitorMeterData[meterCounter];
                        
                        mediaMonitorMeter.AvgPanelistsPercentage = Functions.cmm_divide(mediaMonitorMeter.MediaMonitorValueToUse, totalMeterValue);                        
                    }


                    /*************************************************************************************************/
                    //set values for all the calendars specific variables
                    /*************************************************************************************************/
                    releaseCalendar.TotalMeterCount = totalMeterValue;
                    releaseCalendar.TotalMeterStationCount = totalMeterCounter;
                    releaseCalendar.TotalMeterAverage = Functions.cmm_divide(releaseCalendar.TotalMeterCount, releaseCalendar.TotalMeterStationCount);
                    releaseCalendar.IHeartMediaTotalMeterPercentage = Functions.cmm_divide(releaseCalendar.IHeartMediaTotalMeterCount, releaseCalendar.TotalMeterCount);                    
                }

                /*************************************************************************************************/
                //In order to do the demos we need to convert to a different order where it's not in Month/Week,
                //put in actual descdending order, so we can do easy refercnes back a month with the -4 idea
                /*************************************************************************************************/
                releaseCalendarList = releaseCalendarList.OrderBy(a => a.BookYear).ThenBy(a=> a.BookMonth).ThenBy(a=>a.BookWeek).ToList().ToArray();

                /*************************************************************************************************/
                //put in actual descdending order, so we can do easy refercnes back a month with the -4 idea
                /*************************************************************************************************/
                for (int calendarCounter = 4; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    /*************************************************************************************************/
                    //quick refernce variable
                    /*************************************************************************************************/
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                    /*************************************************************************************************/
                    //for each set of meterdata for each calendar, check to see if they have "Actual Nielsen Data"
                    //if value == -1, then there isn't Nielsen Data
                    /*************************************************************************************************/
                    for (int meterDataCounter = 0; meterDataCounter < releaseCalendar.MediaMonitorMeterData.Length; meterDataCounter++)
                    {
                        MediaMonitorMeter meterData = releaseCalendar.MediaMonitorMeterData[meterDataCounter];
                       
                        
                        /*************************************************************************************************/
                        //Compute the Demo Values
                        /*************************************************************************************************/
                        meterData = CalculatDemos(meterData, calendarCounter, releaseCalendarList);

                    }

                }

                //now summarized deoms
                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {

                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                    releaseCalendar.IHeartMediaTotal6Plus = 0;
                    releaseCalendar.IHeartMediaTotal1834 = 0;
                    releaseCalendar.IHeartMediaTotal1849 = 0;
                    releaseCalendar.IHeartMediaTotal2554 = 0;

                    for (int meterCounter = 0; meterCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        MediaMonitorMeter mediaMonitorMeter = releaseCalendar.MediaMonitorMeterData[meterCounter];
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(stationList, mediaMonitorMeter.MediaMonitorStationID);

                        if (mediaMonitorStation.iHeartMediaStation)
                        {
                            releaseCalendar.IHeartMediaTotal6Plus += mediaMonitorMeter.Persons6Plus;
                            releaseCalendar.IHeartMediaTotal1834 += mediaMonitorMeter.Persons1834;
                            releaseCalendar.IHeartMediaTotal1849 += mediaMonitorMeter.Persons1849;
                            releaseCalendar.IHeartMediaTotal2554 += mediaMonitorMeter.Persons2554;

                            releaseCalendar.IHeartMediaTotal6PlusPre += mediaMonitorMeter.Persons6PlusPre;
                            releaseCalendar.IHeartMediaTotal1834Pre += mediaMonitorMeter.Persons1834Pre;
                            releaseCalendar.IHeartMediaTotal1849Pre += mediaMonitorMeter.Persons1849Pre;
                            releaseCalendar.IHeartMediaTotal2554Pre += mediaMonitorMeter.Persons2554Pre;

                        }
                    }                    
                }


                //now monthly predictor
                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {

                    NielsenCalendar releaseCalendarWeek1 = releaseCalendarList[calendarCounter];

                    //store everything in week 1 book
                    if (releaseCalendarWeek1.BookWeek == 1)
                    {
                        NielsenCalendar releaseCalendarWeek2 = releaseCalendarList[calendarCounter + 1];
                        NielsenCalendar releaseCalendarWeek3 = releaseCalendarList[calendarCounter + 2];
                        NielsenCalendar releaseCalendarWeek4 = releaseCalendarList[calendarCounter + 3];

                        for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                        {
                            MediaMonitorMeter mediaMonitorMeterWeek1 = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                            MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(stationList, mediaMonitorMeterWeek1.MediaMonitorStationID);

                            //week 1 values
                            if (mediaMonitorMeterWeek1.Persons6Plus > 0)
                            {
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal += mediaMonitorMeterWeek1.Persons6Plus;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyCount++;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal, mediaMonitorMeterWeek1.Persons6PlusMonthlyCount);
                            }

                            if (mediaMonitorMeterWeek1.Persons1834 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1834MonthlyTotal += mediaMonitorMeterWeek1.Persons1834;
                                mediaMonitorMeterWeek1.Persons1834MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1834MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1834MonthlyTotal, mediaMonitorMeterWeek1.Persons1834MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek1.Persons1849 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1849MonthlyTotal += mediaMonitorMeterWeek1.Persons1849;
                                mediaMonitorMeterWeek1.Persons1849MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1849MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1849MonthlyTotal, mediaMonitorMeterWeek1.Persons1849MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek1.Persons2554 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons2554MonthlyTotal += mediaMonitorMeterWeek1.Persons2554;
                                mediaMonitorMeterWeek1.Persons2554MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons2554MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons2554MonthlyTotal, mediaMonitorMeterWeek1.Persons2554MonthlyCount);
                            }

                            //wweek2
                            MediaMonitorMeter mediaMonitorMeterWeek2 = MediaMonitorMeter.FindWithOutFormat(releaseCalendarWeek2.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);
                            if (mediaMonitorMeterWeek2.Persons6Plus > 0)
                            {
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal += mediaMonitorMeterWeek2.Persons6Plus;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyCount++;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal, mediaMonitorMeterWeek1.Persons6PlusMonthlyCount);
                            }

                            if (mediaMonitorMeterWeek2.Persons1834 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1834MonthlyTotal += mediaMonitorMeterWeek2.Persons1834;
                                mediaMonitorMeterWeek1.Persons1834MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1834MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1834MonthlyTotal, mediaMonitorMeterWeek1.Persons1834MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek2.Persons1849 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1849MonthlyTotal += mediaMonitorMeterWeek2.Persons1849;
                                mediaMonitorMeterWeek1.Persons1849MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1849MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1849MonthlyTotal, mediaMonitorMeterWeek1.Persons1849MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek2.Persons2554 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons2554MonthlyTotal += mediaMonitorMeterWeek2.Persons2554;
                                mediaMonitorMeterWeek1.Persons2554MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons2554MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons2554MonthlyTotal, mediaMonitorMeterWeek1.Persons2554MonthlyCount);
                            }

                            //week3
                            MediaMonitorMeter mediaMonitorMeterWeek3 = MediaMonitorMeter.FindWithOutFormat(releaseCalendarWeek3.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);
                            if (mediaMonitorMeterWeek3.Persons6Plus > 0)
                            {
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal += mediaMonitorMeterWeek3.Persons6Plus;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyCount++;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal, mediaMonitorMeterWeek1.Persons6PlusMonthlyCount);
                            }

                            if (mediaMonitorMeterWeek3.Persons1834 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1834MonthlyTotal += mediaMonitorMeterWeek3.Persons1834;
                                mediaMonitorMeterWeek1.Persons1834MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1834MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1834MonthlyTotal, mediaMonitorMeterWeek1.Persons1834MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek3.Persons1849 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1849MonthlyTotal += mediaMonitorMeterWeek3.Persons1849;
                                mediaMonitorMeterWeek1.Persons1849MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1849MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1849MonthlyTotal, mediaMonitorMeterWeek1.Persons1849MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek3.Persons2554 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons2554MonthlyTotal += mediaMonitorMeterWeek3.Persons2554;
                                mediaMonitorMeterWeek1.Persons2554MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons2554MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons2554MonthlyTotal, mediaMonitorMeterWeek1.Persons2554MonthlyCount);
                            }

                            //week4
                            MediaMonitorMeter mediaMonitorMeterWeek4 = MediaMonitorMeter.FindWithOutFormat(releaseCalendarWeek4.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);
                            if (mediaMonitorMeterWeek4.Persons6Plus > 0)
                            {
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal += mediaMonitorMeterWeek4.Persons6Plus;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyCount++;
                                mediaMonitorMeterWeek1.Persons6PlusMonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons6PlusMonthlyTotal, mediaMonitorMeterWeek1.Persons6PlusMonthlyCount);
                            }

                            if (mediaMonitorMeterWeek4.Persons1834 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1834MonthlyTotal += mediaMonitorMeterWeek4.Persons1834;
                                mediaMonitorMeterWeek1.Persons1834MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1834MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1834MonthlyTotal, mediaMonitorMeterWeek1.Persons1834MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek4.Persons1849 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons1849MonthlyTotal += mediaMonitorMeterWeek4.Persons1849;
                                mediaMonitorMeterWeek1.Persons1849MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons1849MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons1849MonthlyTotal, mediaMonitorMeterWeek1.Persons1849MonthlyCount);
                            }

                            if (mediaMonitorMeterWeek4.Persons2554 > 0)
                            {
                                mediaMonitorMeterWeek1.Persons2554MonthlyTotal += mediaMonitorMeterWeek4.Persons2554;
                                mediaMonitorMeterWeek1.Persons2554MonthlyCount++;
                                mediaMonitorMeterWeek1.Persons2554MonthlyAverage = Functions.cmm_divide(mediaMonitorMeterWeek1.Persons2554MonthlyTotal, mediaMonitorMeterWeek1.Persons2554MonthlyCount);
                            }

                        }


                        //no figure out the ranks
                        double[] rankValueList = null;
                        int rankOrder = 0;

                        //6plus
                        #region
                        rankValueList = new double[releaseCalendarWeek1.MediaMonitorMeterData.Length];
                        for (int counter = 0; counter < releaseCalendarWeek1.MediaMonitorMeterData.Length; counter++)
                        {
                            MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[counter];

                            rankValueList[counter] = meterData.Persons6PlusMonthlyAverage;
                        }
                        Array.Sort(rankValueList);
                        Array.Reverse(rankValueList);
                        for (int counter = 0; counter < rankValueList.Length; counter++)
                        {
                            double rankValue = rankValueList[counter];
                            rankOrder++;
                            for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                            {
                                MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                                if (meterData.Persons6PlusMonthlyAverage == rankValue)
                                {
                                    meterData.Persons6PlusMonthlyRank = rankOrder;
                                }
                            }
                        }
                        #endregion

                        //1834
                        #region
                        rankOrder = 0;
                        rankValueList = new double[releaseCalendarWeek1.MediaMonitorMeterData.Length];
                        for (int counter = 0; counter < releaseCalendarWeek1.MediaMonitorMeterData.Length; counter++)
                        {
                            MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[counter];

                            rankValueList[counter] = meterData.Persons1834MonthlyAverage;
                        }
                        Array.Sort(rankValueList);
                        Array.Reverse(rankValueList);
                        for (int counter = 0; counter < rankValueList.Length; counter++)
                        {
                            double rankValue = rankValueList[counter];
                            rankOrder++;
                            for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                            {
                                MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                                if (meterData.Persons1834MonthlyAverage == rankValue)
                                {
                                    meterData.Persons1834MonthlyRank = rankOrder;
                                }
                            }
                        }
                        #endregion

                        //1849
                        #region
                        rankOrder = 0;
                        rankValueList = new double[releaseCalendarWeek1.MediaMonitorMeterData.Length];
                        for (int counter = 0; counter < releaseCalendarWeek1.MediaMonitorMeterData.Length; counter++)
                        {
                            MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[counter];

                            rankValueList[counter] = meterData.Persons1849MonthlyAverage;
                        }
                        Array.Sort(rankValueList);
                        Array.Reverse(rankValueList);
                        for (int counter = 0; counter < rankValueList.Length; counter++)
                        {
                            double rankValue = rankValueList[counter];
                            rankOrder++;
                            for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                            {
                                MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                                if (meterData.Persons1849MonthlyAverage == rankValue)
                                {
                                    meterData.Persons1849MonthlyRank = rankOrder;
                                }
                            }
                        }
                        #endregion

                        //2454
                        #region
                        rankOrder = 0;
                        rankValueList = new double[releaseCalendarWeek1.MediaMonitorMeterData.Length];
                        for (int counter = 0; counter < releaseCalendarWeek1.MediaMonitorMeterData.Length; counter++)
                        {
                            MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[counter];

                            rankValueList[counter] = meterData.Persons2554MonthlyAverage;
                        }
                        Array.Sort(rankValueList);
                        Array.Reverse(rankValueList);
                        for (int counter = 0; counter < rankValueList.Length; counter++)
                        {
                            double rankValue = rankValueList[counter];
                            rankOrder++;
                            for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                            {
                                MediaMonitorMeter meterData = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                                if (meterData.Persons2554MonthlyAverage == rankValue)
                                {
                                    meterData.Persons2554MonthlyRank = rankOrder;
                                }
                            }
                        }
                        #endregion
                    }
                }



                //now do Owner
                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {

                    NielsenCalendar releaseCalendarWeek1 = releaseCalendarList[calendarCounter];

                    //store everything in week 1 book
                    if (releaseCalendarWeek1.BookWeek == 1)
                    {
                        releaseCalendarWeek1.OwnerMonthlyTotals = new MediaMonitorMeter.OwnerTotals[releaseCalendarWeek1.MediaMonitorMeterData.Length];
                        for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                        {
                            releaseCalendarWeek1.OwnerMonthlyTotals[meterCounter] = new MediaMonitorMeter.OwnerTotals();
                        }

                        for (int meterCounter = 0; meterCounter < releaseCalendarWeek1.MediaMonitorMeterData.Length; meterCounter++)
                        {
                            MediaMonitorMeter mediaMonitorMeterWeek1 = releaseCalendarWeek1.MediaMonitorMeterData[meterCounter];
                            MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(stationList, mediaMonitorMeterWeek1.MediaMonitorStationID);
                            
                            
                            int foundOwnerIndex = -1;
                            for (int ownerCounter = 0; ownerCounter < releaseCalendarWeek1.OwnerMonthlyTotals.Length; ownerCounter++)
                            {
                                MediaMonitorMeter.OwnerTotals ownerRecord = releaseCalendarWeek1.OwnerMonthlyTotals[ownerCounter];
                                if (mediaMonitorStation.CMMStationInformation != null)
                                {
                                    if (ownerRecord.OwnerID == mediaMonitorStation.CMMStationInformation.OwnerID)
                                    {
                                        foundOwnerIndex = ownerCounter;
                                        break;
                                    }
                                }
                               
                            }

                            if (foundOwnerIndex == -1)
                            {
                                for (int ownerCounter = 0; ownerCounter < releaseCalendarWeek1.OwnerMonthlyTotals.Length; ownerCounter++)
                                {
                                    MediaMonitorMeter.OwnerTotals ownerRecord = releaseCalendarWeek1.OwnerMonthlyTotals[ownerCounter];
                                    if (ownerRecord.ValidRecord == false)
                                    {
                                        foundOwnerIndex = ownerCounter;
                                        break;
                                    }
                                }
                            }
                            releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].ValidRecord = true;
                            if (mediaMonitorStation.CMMStationInformation != null)
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].OwnerID = mediaMonitorStation.CMMStationInformation.OwnerID;
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].OwnerName = mediaMonitorStation.CMMStationInformation.OwnerInformation.OwnerName;
                            }
                            else
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].OwnerID = 0;
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].OwnerName = "N/A";
                            }
                            releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].NumStations++;
                            
                            //week 1 values
                            if (mediaMonitorMeterWeek1.Persons6Plus > 0)
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].Total6Plus+= mediaMonitorMeterWeek1.Persons6PlusMonthlyAverage; 
                            }

                            if (mediaMonitorMeterWeek1.Persons1834 > 0)
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].Total1834 += mediaMonitorMeterWeek1.Persons1834MonthlyAverage;
                            }

                            if (mediaMonitorMeterWeek1.Persons1849 > 0)
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].Total1849 += mediaMonitorMeterWeek1.Persons1849MonthlyAverage;
                            }

                            if (mediaMonitorMeterWeek1.Persons2554 > 0)
                            {
                                releaseCalendarWeek1.OwnerMonthlyTotals[foundOwnerIndex].Total2554 += mediaMonitorMeterWeek1.Persons2554MonthlyAverage;
                            }
                            

                        }


                        releaseCalendarWeek1.OwnerMonthlyTotals = releaseCalendarWeek1.OwnerMonthlyTotals.OrderBy(a => a.OwnerName).ToList().ToArray();

                        int ownerShowOrder = 1;
                        for (int ownerCounter = 0; ownerCounter < releaseCalendarWeek1.OwnerMonthlyTotals.Length; ownerCounter++)
                        {
                            ownerShowOrder++;
                            MediaMonitorMeter.OwnerTotals ownerRecord = releaseCalendarWeek1.OwnerMonthlyTotals[ownerCounter];
                            ownerRecord.ShowOrder = ownerShowOrder;

                            //iheart always first
                            if (ownerRecord.OwnerID == Globals.OWNER_IHEARTMEDIA)
                            {
                                ownerRecord.ShowOrder = 1;
                            }

                        }
                        releaseCalendarWeek1.OwnerMonthlyTotals = releaseCalendarWeek1.OwnerMonthlyTotals.OrderBy(a => a.ShowOrder).ToList().ToArray();
                    }
                }



                /*************************************************************************************************/
                //back to original order
                /*************************************************************************************************/
                releaseCalendarList = releaseCalendarList.OrderBy(a => a.OriginalOrder).ToList().ToArray();

                /*************************************************************************************************/
                // Return the caldner
                /*************************************************************************************************/
                return releaseCalendarList;

            }

            /************************************************************************************************/
            
            public static void GenerateExcel(int mediaMonitorMarketID, int numMonths, int personnelID, CMM.TallyDayPartStandard dayPart)
            {
                //this is called from connect.criticalmassmedia.com

                MediaMonitorMarket mediaMonitorMarket = new MediaMonitorMarket(mediaMonitorMarketID);
                CMM.Market cmmMarket = new Market(mediaMonitorMarket.CMMMarketID);

                GenerateExcel(mediaMonitorMarket, cmmMarket, numMonths, personnelID, dayPart);               
            }
            public static void GenerateExcel(MediaMonitorMarket mediaMonitorMarket, CMM.Market cmmMarket, int numMonths, int personnelID, CMM.TallyDayPartStandard dayPart)
            {
                /************************************************************************************************/
                //some global variables
                /************************************************************************************************/
                #region
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;
                string fullPath = "";
                int weekIndex = -1;
                NielsenCalendar weekCalendar = null;
                string currentMonthName = "";
                int currentYear = 0;
                int currentWeek = 0;
                string tabName = "";
                string weekHeader = "";
                string stationStyle = "";
                string writeStyle = "";
                double percentValue = 0;
                string meterDate = "";
                string averageStyle = "";
                #endregion

                /************************************************************************************************/
                //get a list of ALL mediaba monitor stations and then filter out by the market, and then ones
                //that have PPM Station 
                /************************************************************************************************/
                MediaMonitorStation[] stationList = MediaMonitorStation.List();
                stationList = Array.FindAll(stationList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);
                stationList = Array.FindAll(stationList, x => x.PPMStation == true);

                /************************************************************************************************/
                //because it will be needed later, loop through each station and mark if they are iHeartMedia
                /************************************************************************************************/
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    /************************************************************************************************/
                    //get referecnet to the media monitor station
                    /************************************************************************************************/
                    MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                    /************************************************************************************************/
                    //load the cmm station information to decide if it's iHeart
                    /************************************************************************************************/
                    CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                    mediaMonitorStation.CMMStationInformation = cmmStation;
                    mediaMonitorStation.CMMStationInformation.OwnerInformation = new Owner(mediaMonitorStation.CMMStationInformation.OwnerID);

                    /************************************************************************************************/
                    //because it will be needed later, loop through each station and mark if they are iHeartMedia
                    /************************************************************************************************/
                    if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                    {
                        mediaMonitorStation.iHeartMediaStation = true;
                    }
                }

                /************************************************************************************************/
                // We need to find the calendar that has the most rcent Media Monitor Data
                // and set some global variables for easier use later
                /************************************************************************************************/
                NielsenCalendar currentDataCalendar = MediaMonitorMeter.GetMostRecentDataCalendar();
                currentMonthName = Functions.GetMonthName(currentDataCalendar.BookMonth);
                currentWeek = currentDataCalendar.BookWeek;
                currentYear = currentDataCalendar.BookYear;

                /************************************************************************************************/
                //get the list of all the calendars for the current month and the number of months needed
                /************************************************************************************************/
                NielsenCalendar[] calendarList = GetCalendars(currentDataCalendar, numMonths);

                /************************************************************************************************/
                //now that we have the clanedars we need, go get the data for each one
                /************************************************************************************************/
                for (int calendarCounter = 0; calendarCounter < calendarList.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = calendarList[calendarCounter];
                    releaseCalendar.MediaMonitorMeterData = MediaMonitorMeter.GetData(releaseCalendar.NielsenCalendarID, mediaMonitorMarket.MediaMonitorMarketID, dayPart.TallyDayPartStandardID);
                }

                /************************************************************************************************/
                //before we can do anythign else, we need to get summaries and demo counts
                /************************************************************************************************/
                calendarList = ComputeSummaryTotals(calendarList, stationList);

                /************************************************************************************************/
                /************************************************************************************************/
                //now that all the calculations are done begin to build the EXCEL file
                /************************************************************************************************/
                /************************************************************************************************/

                /************************************************************************************************/
                //based on the market and the current calendar, create the file name
                /************************************************************************************************/
                fullPath = NielsenEarlyMonitorPredictor.GetFullPathFileName(cmmMarket, currentDataCalendar, dayPart);
                              
                //****************************************************************************************
                //initialize the file and set the default meter styles
                //****************************************************************************************
                #region
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                cmmExcelFile.AddDefaultNielsenEarlyMonitorPredictorStyles();
                #endregion;

                //***************************************************************************************
                //***********************************   SUMMARY TAB      ********************************
                //***************************************************************************************
                #region
                
                /************************************************************************************************/
                //based on the current calendar create the tab name
                /************************************************************************************************/
                tabName = currentMonthName + " " + currentYear + " Week " + currentWeek;

                /************************************************************************************************/
                //initilalize the sheet and freeze the Row 1 and Column A
                /************************************************************************************************/
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(1, 1);

                /************************************************************************************************/
                //write the headers
                /************************************************************************************************/
                #region
                rowIndex = -1;          
                rowIndex++;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Owner", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);


                for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Avg Mtrs", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Mtr Sh%", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_METER_SHARE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "6+ Pre", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "6+", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "18-34 Pre", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "18-34", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "18-49 Pre", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "18-49", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "25-54 Pre", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "25-54", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                    //for the blanks
                    columnIndex++;
                }

                /************************************************************************************************/
                //monthly averages header
                /************************************************************************************************/
                #region
                columnIndex++; //for the 

                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P6+", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P18-34", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P18-49", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P25-54", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                #endregion

                /************************************************************************************************/
                //owner averages
                /************************************************************************************************/
                #region
                columnIndex++; //blank column

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Owner", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "# Stations", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P6+", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P18-34", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P18-49", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "P25-54", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                #endregion

                #endregion

                /************************************************************************************************/
                //write out each month block
                /************************************************************************************************/
                for (int monthCounter = 1; monthCounter <=numMonths; monthCounter ++)
                {
                    weekIndex = (monthCounter * 4) - 4 - 1;

                    rowIndex++;
                    //****************************************************************************************
                    //***** HEADERS
                    //****************************************************************************************
                    #region


                    //****************************************************************************************
                    //***** Headers for Week 1
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 2, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 3, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 4, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 5, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 6, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 7, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 8, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 9, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 10, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 11, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 2, 10, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 12, 15); //blank
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 2
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 13, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 14, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 15, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 16, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 17, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 18, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 19, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 20, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 21, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 22, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 13, 10, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 23, 15); //blank
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 3
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 24, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 25, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 26, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 27, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 28, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 29, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 30, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 31, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 32, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 33, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 24, 10, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 34, 15); //blank
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 4
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 35, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 36, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 37, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 38, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 39, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 40, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 41, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 42, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 43, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 44, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 35, 10, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");
                    #endregion


                    cmmExcelFile.WriteCellData(rowIndex, 45, "", "center", ""); //blank

                    //****************************************************************************************
                    //***** Monthly Share Predictor
                    //****************************************************************************************
                    #region
                    cmmExcelFile.WriteCellData(rowIndex, 46, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 47, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 48, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 49, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 50, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 51, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 52, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 53, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 46, 8, "Month Predictor", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER");
                    #endregion

                    //blank column

                    cmmExcelFile.WriteCellData(rowIndex, 54, "", "center", "");

                    //****************************************************************************************
                    //***** OWNER Share Predictor
                    //****************************************************************************************
                    #region
                    cmmExcelFile.WriteCellData(rowIndex, 55, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 56, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 57, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 58, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 59, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 60, "", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 55, 6, "Monthly Cluster Numbers", "center", "NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER");
                    #endregion


                    #endregion

                    //****************************************************************************************
                    //***** write out results for each station
                    //****************************************************************************************
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        //****************************************************************************************
                        //***** Quick reference to the station 
                        //****************************************************************************************
                        MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                        //****************************************************************************************
                        //***** start a new row and reset the column index 
                        //****************************************************************************************
                        rowIndex++;
                        columnIndex = 0;

                        //****************************************************************************************
                        //***** write out the station name and if iHeart, different style
                        //****************************************************************************************
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                        if (mediaMonitorStation.iHeartMediaStation)
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                        }
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(),"center", stationStyle);

                        //owner
                        columnIndex++; 
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.CMMStationInformation.OwnerInformation.OwnerName, "", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 275);

                        //****************************************************************************************
                        //***** write out the for weeks of the month we are working on
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                        {
                            //****************************************************************************************
                            //***** compute the week index based on the month and the week
                            //the first wweek of the of the first month would compute to index 0 (1*4) - 4 - 1 + (1)
                            //the second week of the the secon month would cojpute to index 5  (2 * 4) - 4 - 1 + (2)
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                            //****************************************************************************************
                            //***** get reference to the calendar , and find the station meter data 
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.FindWithOutFormat(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);

                            //****************************************************************************************
                            //***** check to see if the meter data format is different than the current station format
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];
                            bool formatChange = false;
                            if (stationMeterData.MediaMonitorFormatID != mediaMonitorStation.MediaMonitorFormatID)
                            {
                                formatChange = false; //change to true, if they decide they want visible change
                            }

                            //****************************************************************************************
                            //***** weekly metter value
                            //****************************************************************************************
                            columnIndex++;
                            if (formatChange)
                            {
                                if (stationMeterData.MediaMonitorValueToUse < 0)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES_FORMAT_CHANGE");
                                }
                                else
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.MediaMonitorValueToUse, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES_FORMAT_CHANGE");
                                }
                            }
                            else
                            {
                                if (stationMeterData.MediaMonitorValueToUse < 0)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                                }
                                else
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.MediaMonitorValueToUse, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                                }
                            }                                                    
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //mtr sh%
                            //****************************************************************************************
                            columnIndex++;
                            percentValue = stationMeterData.AvgPanelistsPercentage * 100;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentValue, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_METER_SHARE");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //6+ PRE
                            //****************************************************************************************
                            columnIndex++;   
                            if (stationMeterData.Persons6PlusPre < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons6PlusPre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //6+ 
                            //****************************************************************************************
                            columnIndex++;
                            writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS";
                            if (stationMeterData.Person6PlusCalculated)
                            {
                                writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_CALCULATED";
                            }

                            if (stationMeterData.Persons6Plus < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", writeStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons6Plus, "one-decimal", writeStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);


                            //****************************************************************************************
                            //18-34 PRE
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.Persons1834Pre < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1834Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //18-34
                            //****************************************************************************************
                            columnIndex++;
                            writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_1834";
                            if (stationMeterData.Person1834Calculated)
                            {
                                writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_CALCULATED";
                            }
                            if (stationMeterData.Persons1834 < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", writeStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1834, "one-decimal", writeStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //18-49 PRE
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.Persons1849Pre < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1849Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //18-49
                            //****************************************************************************************
                            columnIndex++;
                            writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_1849";
                            if (stationMeterData.Person1849Calculated)
                            {
                                writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_CALCULATED";
                            }

                            if (stationMeterData.Persons1849 < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", writeStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1849, "one-decimal", writeStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //25-45 PRE
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.Persons2554Pre < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons2554Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //25-45
                            //****************************************************************************************
                            columnIndex++;
                            writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_2554";
                            if (stationMeterData.Person2554Calculated)
                            {
                                writeStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_CALCULATED";
                            }
                            if (stationMeterData.Persons2554 < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", writeStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons2554, "one-decimal", writeStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //blank between weeks
                            //****************************************************************************************
                            columnIndex++;
                        }

                        //****************************************************************************************
                        //***** Monthly Average
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 1; numWeeks++)
                        {
                            //****************************************************************************************
                            //***** compute the week index based on the month and the week
                            //the first wweek of the of the first month would compute to index 0 (1*4) - 4 - 1 + (1)
                            //the second week of the the secon month would cojpute to index 5  (2 * 4) - 4 - 1 + (2)
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                            //****************************************************************************************
                            //***** get reference to the calendar , and find the station meter data 
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.FindWithOutFormat(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);

                            //****************************************************************************************
                            //6+
                            //****************************************************************************************
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons6PlusMonthlyAverage, "one-decimal", stationStyle);                            
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons6PlusMonthlyRank, "number", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //18-34
                            //****************************************************************************************
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1834MonthlyAverage, "one-decimal", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1834MonthlyRank, "number", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //18-49 
                            //****************************************************************************************
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1849MonthlyAverage, "one-decimal", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons1849MonthlyRank, "number", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                            //****************************************************************************************
                            //25-45
                            //****************************************************************************************
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons2554MonthlyAverage, "one-decimal", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.Persons2554MonthlyRank, "number", stationStyle);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                           
                            //****************************************************************************************
                            //blank between weeks
                            //****************************************************************************************
                            columnIndex++;
                        }

                        //****************************************************************************************
                        //***** Owner Average
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 1; numWeeks++)
                        {
                            //****************************************************************************************
                            //***** compute the week index based on the month and the week
                            //the first wweek of the of the first month would compute to index 0 (1*4) - 4 - 1 + (1)
                            //the second week of the the secon month would cojpute to index 5  (2 * 4) - 4 - 1 + (2)
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;


                            //****************************************************************************************
                            //***** get reference to the calendar , and find the station meter data 
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];

                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";

                            //only if it's valie
                            if (weekCalendar.OwnerMonthlyTotals != null)
                            {
                                if (stationCounter < weekCalendar.OwnerMonthlyTotals.Length)
                                {
                                    if (weekCalendar.OwnerMonthlyTotals[stationCounter].ValidRecord)
                                    {
                                        MediaMonitorMeter.OwnerTotals ownerRecord = weekCalendar.OwnerMonthlyTotals[stationCounter];

                                        if (ownerRecord.OwnerID == Globals.OWNER_IHEARTMEDIA)
                                        {
                                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                                        }
                                        //****************************************************************************************
                                        //Owner Name
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.OwnerName, "", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 300);

                                        //****************************************************************************************
                                        //# Stations
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.NumStations, "center", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);


                                        //****************************************************************************************
                                        //6Plus
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.Total6Plus, "one", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                                        //****************************************************************************************
                                        //1834
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.Total1834, "one-decimal", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                                        //****************************************************************************************
                                        //1849
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.Total1849, "one-decimal", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                                        //****************************************************************************************
                                        //2554
                                        //****************************************************************************************
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ownerRecord.Total2554, "one-decimal", stationStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);
                                    }
                                }
                            }
                            
                          

                            
                            //****************************************************************************************
                            //blank between weeks
                            //****************************************************************************************
                            columnIndex++;
                        }



                    }

                    //****************************************************************************************
                    //***** write each months summary footers
                    //****************************************************************************************
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, "", "", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 2, "iHM Cluster", "", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");

                    //****************************************************************************************
                    //***** write out market average summary row (increase row by 1, but don't affect the variable
                    //****************************************************************************************
                    cmmExcelFile.WriteCellData(rowIndex  + 1, columnIndex, "", "", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex + 1, "", "", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                    cmmExcelFile.MergeColumnData(rowIndex +1 , columnIndex, 2, "Market Avg", "", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");

                    columnIndex++;

                    //****************************************************************************************
                    //***** write out each week
                    //****************************************************************************************
                    for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                    {
                        //****************************************************************************************
                        //***** compute week index with same formula as station data
                        //****************************************************************************************
                        weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                        //****************************************************************************************
                        //***** get access to the calendar
                        //****************************************************************************************
                        weekCalendar = calendarList[weekIndex];

                        //****************************************************************************************
                        //***** iHM total mter count
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotalMeterCount < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotalMeterCount, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }
                        //****************************************************************************************
                        //***** write out the meter average on the next row, but don't mess with the rowIndex variable
                        //****************************************************************************************
                        if (weekCalendar.TotalMeterAverage < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekCalendar.TotalMeterAverage, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }

                        //****************************************************************************************
                        //mtr sh%
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotalMeterPercentage < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_METER_SHARE");
                        }
                        else
                        {
                            percentValue = weekCalendar.IHeartMediaTotalMeterPercentage * 100;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentValue, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_METER_SHARE");
                        }

                        //****************************************************************************************
                        //6+ PRE
                        //****************************************************************************************
                        columnIndex++;     
                        if (weekCalendar.IHeartMediaTotal6PlusPre < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal6PlusPre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE");
                        }

                        //****************************************************************************************
                        //6+
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal6Plus < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal6Plus, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS");
                        }

                        //****************************************************************************************
                        //18-34 PRE
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal1834Pre < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal1834Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE");
                        }
                        
                        //****************************************************************************************
                        //18-34 
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal1834 < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal1834, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1834");
                        }

                        //****************************************************************************************
                        //18-49 PRE
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal1849Pre < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal1849Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE");
                        }

                        //****************************************************************************************
                        //18-49
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal1849 < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal1849, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_1849");
                        }

                        //****************************************************************************************
                        //25-45 PRE
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal2554Pre < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal2554Pre, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE");
                        }

                        //****************************************************************************************
                        //25-45
                        //****************************************************************************************
                        columnIndex++;
                        if (weekCalendar.IHeartMediaTotal2554 < 0)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekCalendar.IHeartMediaTotal2554, "one-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_2554");
                        }

                        //****************************************************************************************
                        //for the blank column between weeks
                        //****************************************************************************************
                        columnIndex++;
                    }

                    //****************************************************************************************
                    //between months, have two blank rows
                    //****************************************************************************************
                    rowIndex++;
                    rowIndex++;
                }

                #endregion
                //***************************************************************************************
                // END OF TAB 1 //
                //***************************************************************************************

                //***************************************************************************************
                //**********************************   DAILY METER TAB   ********************************
                //***************************************************************************************
                #region

                //***************************************************************************************
                // initialize and add second tab
                //***************************************************************************************
                #region
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Daily Meter");
                cmmExcelFile.FreezePane(0, 1);
                rowIndex = -1;
                #endregion

                //***************************************************************************************
                // loop through each month
                //***************************************************************************************
                for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                {
                    //***************************************************************************************
                    // start a new row
                    //***************************************************************************************
                    rowIndex++;

                    //***************************************************************************************
                    // using the same formula as above get teh starting week index
                    //***************************************************************************************
                    weekIndex = (monthCounter * 4) - 4 - 1;

                    //****************************************************************************************
                    //***** HEADERES
                    //****************************************************************************************
                    #region


                    //****************************************************************************************
                    //***** WEEK 1 Header
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 1, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 2, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 3, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 4, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 5, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 6, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 7, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 8, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 1, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 9, 15);
                    #endregion

                    //****************************************************************************************
                    //***** WEEK 2 Header
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 10, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 11, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 12, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 13, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 14, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 15, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 16, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 17, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 10, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 18, 15);
                    #endregion

                    //****************************************************************************************
                    //***** WEEK 3 Header
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 19, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 20, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 21, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 22, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 23, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 24, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 25, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 26, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 19, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, 27, 15);
                    #endregion

                    //****************************************************************************************
                    //***** WEEK 4 Header
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    weekCalendar = calendarList[weekIndex];
                    weekHeader = WriteWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, 28, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 29, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 30, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 31, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 32, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 33, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 34, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, 35, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.MergeColumnData(rowIndex, 28, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");
                    #endregion


                    //****************************************************************************************
                    //*****Station Header
                    //****************************************************************************************
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");

                    //****************************************************************************************
                    //***** Loop through each week and write out the dates
                    //****************************************************************************************
                    for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                    {
                        //****************************************************************************************
                        //***** get week index using the same formula
                        //****************************************************************************************
                        weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                        //****************************************************************************************
                        //***** get calendar to work with
                        //****************************************************************************************
                        weekCalendar = calendarList[weekIndex];

                        //****************************************************************************************
                        //***** Thursday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate,"d",0));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** Friday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 1));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** SAturday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 2));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** Sunday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 3));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** Monday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 4));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** Tuesday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 5));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** Wednesday
                        //****************************************************************************************
                        meterDate = Functions.cmm_date(Functions.DateAdd(weekCalendar.WeekStartDate, "d", 6));
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** AVerage
                        //****************************************************************************************
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Avg", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                        //****************************************************************************************
                        //***** blank column between weeks
                        //****************************************************************************************
                        columnIndex++;
                    }
                    #endregion

                    //****************************************************************************************
                    //***** Write out Data
                    //****************************************************************************************

                    //****************************************************************************************
                    // Loop through each station
                    //****************************************************************************************
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        //****************************************************************************************
                        // get quick reference to the station
                        //****************************************************************************************
                        MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                        //****************************************************************************************
                        // write out the station name and based on iHM status set the style
                        //****************************************************************************************
                        rowIndex++;
                        columnIndex = 0;
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                        averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE";
                        if (mediaMonitorStation.iHeartMediaStation)
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                            averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA";
                        }
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 110);

                        //****************************************************************************************
                        // write out the data for each of the 4 weeks for the station
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                        {
                            //****************************************************************************************
                            // get the week index using the formula
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                            //****************************************************************************************
                            // get the calendar to work with
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];

                            //****************************************************************************************
                            // find the statin meter data for that week
                            //****************************************************************************************
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.FindWithOutFormat(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);


                            //****************************************************************************************
                            //thursday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.ThursdayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.ThursdayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //friday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.FridayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.FridayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //saturday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.SaturdayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.SaturdayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //sunday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.SundayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.SundayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //monday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.MondayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.MondayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //tuesday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.TuesdayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.TuesdayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //wednesday
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.WednesdayValue < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.WednesdayValue, "two-decimal", stationStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //The Average
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.WeeklyAverage < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", averageStyle);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.WeeklyAverage, "two-decimal", averageStyle);
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);

                            //****************************************************************************************
                            //blank between weeks
                            //****************************************************************************************
                            columnIndex++;
                        }
                    }

              
                    //blank row
                    rowIndex++;
                }

                #endregion
                //***************************************************************************************
                // END OF TAB 2 //
                //***************************************************************************************

                //***************************************************************************************
                //**********************************   PREDICTOR TAB     ********************************
                //***************************************************************************************
                #region

                //***************************************************************************************
                // initialize and add second tab
                //***************************************************************************************
                #region
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Predicted Shares");
                cmmExcelFile.FreezeHeader();
                rowIndex = -1;
                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************                
                #region
                rowIndex = 0;

                //p6+
                cmmExcelFile.WriteCellData(rowIndex, 0, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "P6+", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");

                //blank
                cmmExcelFile.WriteCellData(rowIndex, 3, "", "center", "");
                cmmExcelFile.SetCellWidth(rowIndex, 3, 15);

                //p18-34
                cmmExcelFile.WriteCellData(rowIndex, 4, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");                
                cmmExcelFile.MergeColumnData(rowIndex, 5, 2, "P18-34", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");
                                
                //blank
                cmmExcelFile.WriteCellData(rowIndex, 7, "", "center", "");
                cmmExcelFile.SetCellWidth(rowIndex, 7, 15);

                //p18-49
                cmmExcelFile.WriteCellData(rowIndex, 8, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");
                cmmExcelFile.MergeColumnData(rowIndex, 9, 2, "P18-49", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");

                //blank
                cmmExcelFile.WriteCellData(rowIndex, 11, "", "center", "");
                cmmExcelFile.SetCellWidth(rowIndex, 11, 15);

                //p2554
                cmmExcelFile.WriteCellData(rowIndex, 12, "Rank", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");
                cmmExcelFile.MergeColumnData(rowIndex, 13, 2, "P25-54", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");

                //blank
                cmmExcelFile.WriteCellData(rowIndex, 15, "", "center", "");
                cmmExcelFile.SetCellWidth(rowIndex, 15, 15);
                #endregion

                //****************************************************************************************
                // Loop through each station
                //****************************************************************************************
                int rankCounter = 0;
                NielsenCalendar predictorCalendar = NielsenCalendar.Find(calendarList, currentDataCalendar.NielsenCalendarID);

                MediaMonitorMeter[] meterData6PlusList = predictorCalendar.MediaMonitorMeterData.OrderByDescending(a => a.Persons6PlusPre).ToList().ToArray();
                MediaMonitorMeter[] meterData1834List = predictorCalendar.MediaMonitorMeterData.OrderByDescending(a => a.Persons1834Pre).ToList().ToArray();
                MediaMonitorMeter[] meterData1849List = predictorCalendar.MediaMonitorMeterData.OrderByDescending(a => a.Persons1849Pre).ToList().ToArray();
                MediaMonitorMeter[] meterData2554List = predictorCalendar.MediaMonitorMeterData.OrderByDescending(a => a.Persons2554Pre).ToList().ToArray();
              
                for (int meterCounter = 0; meterCounter < meterData6PlusList.Length; meterCounter++)
                {
                    rowIndex++;
                    columnIndex = -1;
                    rankCounter++;


                    //****************************************************************************************
                    //p6+
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankCounter, "rank", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");

                    MediaMonitorMeter meterData6Plus = meterData6PlusList[meterCounter];
                    MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(stationList, meterData6Plus.MediaMonitorStationID);
                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                    columnIndex++;
                    if (meterData6Plus.Persons6Plus < 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterData6Plus.Persons6Plus, "one-decimal", stationStyle);
                    }
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                    #endregion

                    columnIndex++; //blank

                    //****************************************************************************************
                    //p1834
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankCounter, "rank", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");

                    MediaMonitorMeter meterData1834 = meterData1834List[meterCounter];
                    mediaMonitorStation = MediaMonitorStation.Find(stationList, meterData1834.MediaMonitorStationID);
                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                    columnIndex++;
                    if (meterData1834.Persons1834 < 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterData1834.Persons1834, "one-decimal", stationStyle);
                    }
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 74);
                    #endregion

                    columnIndex++; //blank


                    //****************************************************************************************
                    //p1849
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankCounter, "rank", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                    
                    MediaMonitorMeter meterData1849 = meterData1849List[meterCounter];
                    mediaMonitorStation = MediaMonitorStation.Find(stationList, meterData1849.MediaMonitorStationID);
                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                    columnIndex++;
                    if (meterData1849.Persons1849 < 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterData1849.Persons1849, "one-decimal", stationStyle);
                    }
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                    #endregion

                    columnIndex++; //blank

                    //****************************************************************************************
                    //p2554
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankCounter, "rank", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");

                    MediaMonitorMeter meterData2554 = meterData2554List[meterCounter];
                    mediaMonitorStation = MediaMonitorStation.Find(stationList, meterData2554.MediaMonitorStationID);
                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                    columnIndex++;
                    if (meterData2554.Persons2554 < 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", stationStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterData2554.Persons2554, "one-decimal", stationStyle);
                    }
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                    #endregion


                }
                #endregion


                //***************************************************************************************
                //**********************************   METER SHARE TAB     ******************************
                //***************************************************************************************
                #region

                //***************************************************************************************
                // initialize and add second tab
                //***************************************************************************************
                #region
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Meter Share History");
                cmmExcelFile.FreezePane(3,1);
                rowIndex = -1;
                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************                
                #region
                rowIndex = 0;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                cmmExcelFile.WriteCellData(rowIndex + 2, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");


                for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                {

                    string meterMonth = "";
                    int meterYear = 0;
                    string writeStyleName = "";
                    //****************************************************************************************
                    // write out the data for each of the 4 weeks for the station
                    //****************************************************************************************
                    for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                    {
                        //****************************************************************************************
                        // get the week index using the formula
                        //****************************************************************************************
                        weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                        //****************************************************************************************
                        // get the calendar to work with
                        //****************************************************************************************
                        weekCalendar = calendarList[weekIndex];

                        meterMonth = Functions.GetMonthName(weekCalendar.BookMonth);
                        meterMonth = Functions.cmm_left(meterMonth, 3);
                        meterYear = weekCalendar.BookYear;
                    }

                    if (Functions.IsOddNumber(monthCounter))
                    {
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_ODD_MONTH";
                    }
                    else
                    {
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_EVEN_MONTH";
                    }
                    string writeMonthYear = meterMonth + " " + meterYear;
                    int startColumnMerge = 0;
                    columnIndex++;
                    startColumnMerge = columnIndex;

                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyleName);

                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Meter", "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 65);

                    cmmExcelFile.WriteCellData(rowIndex+2, columnIndex, "Share", "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex+2, columnIndex, 65);


                    string writeHeader = "";
                    columnIndex++;

                    //top row (Month/year)
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyleName);

                    //meter header
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, writeHeader, "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 65);

                    writeHeader = "P18-49";
                    cmmExcelFile.WriteCellData(rowIndex+2, columnIndex, writeHeader, "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex+2, columnIndex, 65);


                    writeHeader = "";
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyleName);

                    cmmExcelFile.WriteCellData(rowIndex+1, columnIndex, writeHeader, "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex+1, columnIndex, 65);

                    writeHeader = "P25-54";
                    cmmExcelFile.WriteCellData(rowIndex + 2, columnIndex, writeHeader, "center", writeStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex + 2, columnIndex, 65);


                    cmmExcelFile.MergeColumnData(rowIndex, startColumnMerge, 3, writeMonthYear,"center", writeStyleName);
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcelFile.MergeColumnData(rowIndex+1, startColumnMerge +1, 2, "Nielsen Share", "center", writeStyleName);
                    cmmExcelFile.CellAlignment(rowIndex+1, columnIndex, "center");

                }
                #endregion

                rowIndex++;
                rowIndex++;
                //****************************************************************************************
                // Loop through each station
                //****************************************************************************************
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    //****************************************************************************************
                    // get quick reference to the station
                    //****************************************************************************************
                    MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                    //****************************************************************************************
                    // write out the station name and based on iHM status set the style
                    //****************************************************************************************
                    rowIndex++;
                    columnIndex = 0;

                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 110);

                    for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                    {

                        double totalStationMeterData = 0;
                        double totalStationMeterData1849 = 0;
                        double totalStationMeterData2554 = 0;
                        double recordCounter = 0;
                        double recordCounter1849 = 0;
                        double recordCounter2554 = 0;

                        if (Functions.IsOddNumber(monthCounter))
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_ODD_MONTH";
                            averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_ODD_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_ODD_MONTH";
                                averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA_ODD_MONTH";
                            }
                        }
                        else
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_EVEN_MONTH";
                            averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_EVEN_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_EVEN_MONTH";
                                averageStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA_EVEN_MONTH";
                            }
                        }


                        //****************************************************************************************
                        // write out the data for each of the 4 weeks for the station
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                        {
                            //****************************************************************************************
                            // get the week index using the formula
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                            //****************************************************************************************
                            // get the calendar to work with
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];

                            //****************************************************************************************
                            // find the statin meter data for that week
                            //****************************************************************************************
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.FindWithOutFormat(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);
                            if (stationMeterData.AvgPanelistsPercentage > 0)
                            {
                                totalStationMeterData += stationMeterData.AvgPanelistsPercentage;
                                recordCounter++;

                                if (stationMeterData.Persons1849 >= 0)
                                {
                                    totalStationMeterData1849 += stationMeterData.Persons1849;
                                    recordCounter1849++;
                                }


                                if (stationMeterData.Persons2554 >= 0)
                                {
                                    totalStationMeterData2554 += stationMeterData.Persons2554;
                                    recordCounter2554++;
                                }
                            }          
                            
                           

                        }


                        double totalStationMeterDataAverage = Functions.cmm_divide(totalStationMeterData, recordCounter);
                        double totalStationMeterDataPercentage = totalStationMeterDataAverage * 100;

                        double totalStationMeterData1849Average = Functions.cmm_divide(totalStationMeterData1849, recordCounter1849);

                        double totalStationMeterData2554Average = Functions.cmm_divide(totalStationMeterData2554, recordCounter2554);


                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE";
                        if (mediaMonitorStation.iHeartMediaStation)
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA";
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalStationMeterDataPercentage, "one-decimal", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);

                        if (Functions.IsOddNumber(monthCounter))
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_ODD_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_ODD_MONTH";
                            }
                        }
                        else
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_EVEN_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_EVEN_MONTH";
                            }
                        }
                        ///Month - 18-49
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalStationMeterData1849Average, "one-decimal", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);

                        //Month 25-54
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalStationMeterData2554Average, "one-decimal", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);
                    }
                }



                #endregion



                //***************************************************************************************
                //**********************************   METER SHARE ROLLING TAB     **********************
                //***************************************************************************************
                #region

                //***************************************************************************************
                // initialize and add second tab
                //***************************************************************************************
                #region
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Meter Share Rolling");
                cmmExcelFile.FreezePane(1, 1);
                rowIndex = -1;
                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************                
                #region
                rowIndex = 0;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");

                for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                {

                    string meterMonth = "";
                    int meterYear = 0;
                    string writeStyleName = "";

                    if (Functions.IsOddNumber(monthCounter))
                    {
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_ODD_MONTH";
                    }
                    else
                    {
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_EVEN_MONTH";
                    }
                    //****************************************************************************************
                    // write out the data for each of the 4 weeks for the station
                    //****************************************************************************************
                    for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                    {
                        //****************************************************************************************
                        // get the week index using the formula
                        //****************************************************************************************
                        weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                        //****************************************************************************************
                        // get the calendar to work with
                        //****************************************************************************************
                        weekCalendar = calendarList[weekIndex];

                        meterMonth = Functions.GetMonthName(weekCalendar.BookMonth);
                        meterMonth = Functions.cmm_left(meterMonth, 3);
                        meterYear = weekCalendar.BookYear;
                    }
                    
                    string writeMonthYear = Functions.cmm_left(meterMonth,3) + "\n" + meterYear;
                    columnIndex++;
                   
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeMonthYear, "center", writeStyleName);

                    
                }
                #endregion

                //****************************************************************************************
                // Loop through each station
                //****************************************************************************************
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    //****************************************************************************************
                    // get quick reference to the station
                    //****************************************************************************************
                    MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                    //****************************************************************************************
                    // write out the station name and based on iHM status set the style
                    //****************************************************************************************
                    rowIndex++;
                    columnIndex = 0;

                    stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";
                    if (mediaMonitorStation.iHeartMediaStation)
                    {
                        stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION";
                    }
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", stationStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 110);

                    for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                    {

                        double totalStationMeterData = 0;
                        int recordCounter = 0;


                        //****************************************************************************************
                        // write out the data for each of the 4 weeks for the station
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                        {
                            //****************************************************************************************
                            // get the week index using the formula
                            //****************************************************************************************
                            weekIndex = (monthCounter * 4) - 4 - 1 + numWeeks;

                            //****************************************************************************************
                            // get the calendar to work with
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];

                            //****************************************************************************************
                            // find the statin meter data for that week
                            //****************************************************************************************
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.FindWithOutFormat(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID);
                            if (stationMeterData.AvgPanelistsPercentage > 0)
                            {
                                totalStationMeterData += stationMeterData.AvgPanelistsPercentage;
                                recordCounter++;
                                
                            }
                        }


                        double totalStationMeterDataAverage = Functions.cmm_divide(totalStationMeterData, recordCounter);
                        double totalStationMeterDataPercentage = totalStationMeterDataAverage * 100;

                        if (Functions.IsOddNumber(monthCounter))
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_ODD_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_ODD_MONTH";
                            }
                        }
                        else
                        {
                            stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_EVEN_MONTH";
                            if (mediaMonitorStation.iHeartMediaStation)
                            {
                                stationStyle = "NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_EVEN_MONTH";
                            }
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalStationMeterDataPercentage, "one-decimal", stationStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);
                        
                    }
                }



                #endregion


                /************************************************************************************************/
                //save the file
                /************************************************************************************************/
                cmmExcelFile.Save();
            }
            /************************************************************************************************/


        }
        /************************************************************************************************/
        /************************************************************************************************/

    }
}
