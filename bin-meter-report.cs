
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
    public class BINMeterReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 201;
        /*************************************************************************/

        public int PersonnelID = 0;
        public MediaMonitorStation[] StationList = null;


        public BINMeterReport() { }

        public static MediaMonitorStation[] GetBINStationList()
        {
            string localFunction = "BINMeterReport.GetBINStationList()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorStation[] list = null;

            try
            {

                data.StoredProcedure = "BINMeterReport_Process";
                data.AddParam("@Type", "bin-meter-report-get-station-list");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorStation();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }
        public static MediaMonitorMeter[] GetData(int nielsenCalendarID, int dayPartID)
        {
            string localFunction = "BINMeterReport.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorMeter[] list = null;

            try
            {
                data.StoredProcedure = "BINMeterReport_Process";
                data.AddParam("@Type", "media-monitor-meter-get-data-by-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@TallyDayPartStandardID", dayPartID);
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorMeter[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorMeter();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }
        public static NielsenCalendar[] ListOfCalendars()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "BINMeterReport.ListOfCalendars()";

            try
            {

                data.StoredProcedure = "BINMeterReport_Process";
                //olddata.AddParam("@Type", "bin-meter-calendar-list");
                data.AddParam("@Type", "bin-meter-calendar-monthy-list-with-weeks");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
                    list[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return list;

        }

        public static NielsenCalendar[] ListOfMontlyCalendars()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "BINMeterReport.ListOfMontlyCalendars()";

            try
            {

                data.StoredProcedure = "BINMeterReport_Process";
                data.AddParam("@Type", "bin-meter-calendar-monthy-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
                    list[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return list;

        }

        /*************************************************************************/
        public static string GetReportFolder(CMM.CriticalMassMediaApp fileApp, bool cleanFolder)
        {
            string folderPath = "";

            //get the server folder
            folderPath = GlobalSettings.GetValue(431);
            Functions.DirectoryCreate(folderPath);

            if (cleanFolder)
            {
                Functions.RemoveDirectory(folderPath, true);
                Functions.DirectoryCreate(folderPath);
            }

            return folderPath;

        }
        public static string GetReportZipFolder(CMM.CriticalMassMediaApp fileApp)
        {
            string folderName = GetReportFolder(fileApp, false);

            folderName += "zip\\";
            Functions.DirectoryCreate(folderName);

            return folderName;

        }
        public static string GetFullPersonnelReportPath(CMM.CriticalMassMediaApp fileApp, CMM.NielsenCalendar nielsenCalendar, CMM.TallyDayPartStandard dayPart)
        {
            try
            {
                //get the personnel folder
                string personnelZipFolder = GetReportZipFolder(fileApp);


                //build the file name
                string monthName = Functions.GetMonthName(nielsenCalendar.BookMonth);
                string sundaysDate = Functions.cmm_sundaysDate(Functions.DateAdd(nielsenCalendar.WeekEndDate, "d", 4));
                int monthNumbe = Functions.GetMonthNumber(sundaysDate);
                int dayNumber = Functions.GetDayOfMonth(sundaysDate);
                int yearNumber = Functions.GetYear(sundaysDate);

                string fileName = "BIN Meter Share_" + dayPart.MediaMonitorName + "_" + Functions.cmm_leadingZeros(monthNumbe, 2) + "_" + Functions.cmm_leadingZeros(dayNumber, 2) + "_" + yearNumber.ToString();
                fileName += ".xlsx";
                fileName = Functions.CleanFileNameForDownload(fileName);

                //put the folder and file name together
                string fullPath = personnelZipFolder + fileName;

                return fullPath;
            }
            catch
            {
            }

            return "";
        }
        /*************************************************************************/

        public static void GenerateBINReport(CMM.CriticalMassMediaApp fileApp, NielsenCalendar currentCalendar, CMM.TallyDayPartStandard dayPart)
        {
            //initilaize
            MediaMonitorMeter.Report meterReport = new MediaMonitorMeter.Report();

            //load the stations and formats
            meterReport.StationList = GetBINStationList();
            meterReport.FormatList = CMM.MediaMonitorFormat.List();

            //get the calendars since the start
            meterReport.NielsenCalendar = ListOfCalendars();

            //load station information
            for (int stationCounter = 0; stationCounter < meterReport.StationList.Length; stationCounter++)
            {
                MediaMonitorStation mediaMonitorStation = meterReport.StationList[stationCounter];
                mediaMonitorStation.CMMStationInformation = new Station(mediaMonitorStation.StationID);
                mediaMonitorStation.CMMStationInformation.MarketInformation = new Market(mediaMonitorStation.CMMStationInformation.MarketID);
            }

            //load the data for each calendar
            for (int calendarCounter = 0; calendarCounter < meterReport.NielsenCalendar.Length; calendarCounter++)
            {
                NielsenCalendar ppmCalendar = meterReport.NielsenCalendar[calendarCounter];
                ppmCalendar.MediaMonitorMeterData = BINMeterReport.GetData(ppmCalendar.NielsenCalendarID, dayPart.TallyDayPartStandardID);
            }

            //now create the excel
            BINMeterReport.Excel.GenerateExcel(meterReport, fileApp, currentCalendar, dayPart);
         
        }

        public static void SendWeeklyReports(bool demoTest = false)
        {
            //****************************************************************************
            //****************************************************************************
            //this will generate and send out the email to everyone who needs it
            //****************************************************************************
            //****************************************************************************

           
            #region
            //***********************************************************
            //Get list of users who are supposed to get the reports
            //***********************************************************
            CMM.Personnel[] permissionList = null;

            if (demoTest)
            {
                permissionList = new Personnel[1];
                permissionList[0] = new Personnel(36353);
               
            }
            else
            {
                permissionList = CMM.BINMeterReport.ConnectAccess.EmailReportPermissionList();
            }

            //***********************************************************
            //Get list of users who are supposed to get the reports
            //***********************************************************
            CMM.NielsenCalendar currentCalendar = MediaMonitorMeter.GetMostRecentDataCalendar();

            //***********************************************************
            //Get the app
            //***********************************************************
            CMM.CriticalMassMediaApp fileApp = new CMM.CriticalMassMediaApp(BINMeterReport.CriticalMassMediaAppID);

            //***********************************************************
            //Clean out folder
            //***********************************************************
            GetReportFolder(fileApp, true);

            //***********************************************************
            //loop through the day parts
            //***********************************************************
            CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();
            for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
            {
                CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                //build the file for the daypart
                GenerateBINReport(fileApp, currentCalendar, dayPart);
            }

            //****************************************************************************
            //now let's zip up
            //****************************************************************************
            string zipFileName = ZipBINReportFiles(currentCalendar, fileApp);

            //****************************************************************************
            //build th edownload file
            //****************************************************************************
            FileInfo fileInfo = new FileInfo(zipFileName);

            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(0);

            downloadLog.CriticalMassMediaAppID = fileApp.CriticalMassMediaAppID;
            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

            downloadLog.FileName = fileInfo.Name;
            downloadLog.Update("FileName", downloadLog.FileName);
           
            //update download ID
            GlobalSettings binMeterReportDownloadID = new GlobalSettings(429);
            binMeterReportDownloadID.GlobalSettingValue = downloadLog.PersonnelFileDownloadID.ToString();
            binMeterReportDownloadID.Update("GlobalSettingValue", downloadLog.PersonnelFileDownloadID);

            //update last created
            GlobalSettings binMeterReportDownloadLastUpdate = new GlobalSettings(430);
            binMeterReportDownloadLastUpdate.Update("GlobalSettingValue", "getdate()");

            //***********************************************************
            //loop through each user
            //***********************************************************
            for (int personnelCounter = 0; personnelCounter < permissionList.Length; personnelCounter++)
            {
                //***********************************************************
                //quick reference to the user and variable to store the report links
                //***********************************************************
                CMM.Personnel personnel = permissionList[personnelCounter];

                //***********************************************************
                //Send out the email 
                //***********************************************************
                CMM.Email email = new Email(Email.CONNECT, 220);
                email.To = personnel.Email;
                email.CriticalMassMediaAppID = BINMeterReport.CriticalMassMediaAppID;
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

                email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", currentCalendar.BookYear);
                email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", currentCalendar.BookWeek);

                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[YEAR]", currentCalendar.BookYear);
                email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", currentCalendar.BookWeek);

                email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "All BIN Meter Reports", personnel.PersonnelID));
                email.Send();
            }


            #endregion
        }


        /*************************************************************************/
        public static string GetBINReportZipFileName(NielsenCalendar currentCalendar)
        {

            //get month name
            string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

            //build the file name
            string zipFileName = "BIN_Meter_Share_" + monthName + "_" + currentCalendar.BookYear + "_Week_" + currentCalendar.BookWeek;
            zipFileName += ".zip";

            return zipFileName;
        }
        public static string ZipBINReportFiles(CMM.NielsenCalendar nielsenCalendar, CMM.CriticalMassMediaApp fileApp)
        {
            string zipFolder = GetReportZipFolder(fileApp);
            string zipFileName = GetBINReportZipFileName(nielsenCalendar);

            //get the destination folder
            string reportDestinationFolder = GetReportFolder(fileApp, false);

            //get the full destination
            string finalDestinationFileName = reportDestinationFolder + zipFileName;

            //zip up the files
            ZipFile.CreateFromDirectory(zipFolder, finalDestinationFileName);

            //then remove the market folder
            Functions.RemoveDirectory(zipFolder, true);

            //return the zip folder
            return finalDestinationFileName;
        }
        /************************************************************************************************/


        /************************************************************************************************/
        /************************************************************************************************/
        public class ConnectAccess
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 201;
            /*************************************************************************/

            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(BINMeterReport.ConnectAccess.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.BINMeterDataReportAllAccess))
                {
                    return true;
                }

                //otherwise they have don't have aaccess
                return false;
            }
          
            public static Personnel[] EmailReportPermissionList()
            {
                //DJR 10.1.22
                //this will get a list of users who are setup to recieve the weekly emails

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] personnelList = new Personnel[0];
                int counter = 0;
                string localFunction = "BINMeterReport.EmailReportPermissionList";
                try
                {

                    data.StoredProcedure = "BINMeterReport_Process";
                    data.AddParam("@Type", "bin-meter-report-email-list");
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
            public static string WriteDateRangeHeader(NielsenCalendar releaseCalendar)
            {
                /************************************************************************************************/
                /* This will just write out an easy header for the excel  based on the current book/calendar    */
                /************************************************************************************************/
                string writeHeader = "";

                /************************************************************************************************/
                /* finish building header */
                /************************************************************************************************/
                int startMonthNumber = Functions.GetMonthNumber(releaseCalendar.WeekStartDate);
                string startMonthDate = Functions.cmm_leadingZeros(startMonthNumber, 2);

                int startDayNumber = Functions.GetDayOfMonth(releaseCalendar.WeekStartDate);
                string startDayDate = Functions.cmm_leadingZeros(startDayNumber, 2);

                int endMonthNumber = Functions.GetMonthNumber(releaseCalendar.WeekEndDate);
                string endMonthDate = Functions.cmm_leadingZeros(endMonthNumber, 2);

                int endDayNumber = Functions.GetDayOfMonth(releaseCalendar.WeekEndDate);
                string endDayDate = Functions.cmm_leadingZeros(endDayNumber, 2);

                writeHeader = startMonthNumber + "/" + startDayNumber + "-" + endMonthNumber + "/" + endDayDate;

                /************************************************************************************************/
                /* return the header */
                /************************************************************************************************/
                return writeHeader;
            }
            public static string WriteMonthWeekHeader(NielsenCalendar releaseCalendar)
            {
                /************************************************************************************************/
                /* This will just write out an easy header for the excel  based on the current book/calendar    */
                /************************************************************************************************/
                string writeHeader = "";

                /************************************************************************************************/
                /* Get the string month */
                /************************************************************************************************/
                string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);
                monthName = Functions.cmm_left(monthName, 3);
                /************************************************************************************************/
                /* finish building header */
                /************************************************************************************************/
                writeHeader = monthName + " '" + Functions.cmm_right(releaseCalendar.BookYear,2) + " Wk " + releaseCalendar.BookWeek;

                /************************************************************************************************/
                /* return the header */
                /************************************************************************************************/
                return writeHeader;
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
            /************************************************************************************************/
            public static void GenerateExcel(MediaMonitorMeter.Report mediaMonitorReport, CMM.CriticalMassMediaApp fileApp, NielsenCalendar currentCalendar, CMM.TallyDayPartStandard dayPart)
            {
                string fullPath = "";
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;
                string writeStyleName = "";
                string weekHeader = "";
                NielsenCalendar weekCalendar = new NielsenCalendar();

                /************************************************************************************************/
                //get the list of all the calendars for the current month and the number of months needed
                /************************************************************************************************/
                NielsenCalendar[] calendarList = mediaMonitorReport.NielsenCalendar;
                NielsenCalendar[] monthlyCalendarList = CMM.BINMeterReport.ListOfMontlyCalendars();
 
                //****************************************************************************************
                //initialize the file
                //****************************************************************************************
                #region
                fullPath = BINMeterReport.GetFullPersonnelReportPath(fileApp, currentCalendar, dayPart);
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                cmmExcelFile.AddDefaultNielsenEarlyMonitorPredictorStyles();
                #endregion;

                //***************************************************************************************
                //***********************************   MAIN TAB      ********************************
                //***************************************************************************************
                #region
                /************************************************************************************************/
                //initilalize the sheet and freeze the Row 1 and Column A
                /************************************************************************************************/
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Main");
                cmmExcelFile.FreezePane(0, 2);
                rowIndex = -1;

                /************************************************************************************************/
                //write out each month block
                /************************************************************************************************/
                for (int monthCounter = 0; monthCounter < monthlyCalendarList.Length; monthCounter++)
                {
                    CMM.NielsenCalendar monthlyCalendar = monthlyCalendarList[monthCounter];
                    int currentMonth = monthlyCalendar.BookMonth;
                    int currentYear = monthlyCalendar.BookYear;
                    CMM.NielsenCalendar weeklyNielsenCalendar = new NielsenCalendar();

                    /************************************************************************************************/
                    //HEADERS
                    /************************************************************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Market", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                    //****************************************************************************************
                    //***** Headers for Week 1
                    //****************************************************************************************
                    #region
                    weekCalendar = CMM.NielsenCalendar.Find(calendarList, currentYear, currentMonth, 1);
                    columnIndex++;

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 2
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    weekCalendar = CMM.NielsenCalendar.Find(calendarList, currentYear, currentMonth, 2);

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 3
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    weekCalendar = CMM.NielsenCalendar.Find(calendarList, currentYear, currentMonth, 3);

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");

                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 4
                    //****************************************************************************************
                    #region
                    columnIndex++;
                    weekCalendar = CMM.NielsenCalendar.Find(calendarList, currentYear, currentMonth, 4);

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");
                    #endregion
                    #endregion

                    rowIndex++; //compensate for the double header row
                    //****************************************************************************************
                    //***** write out results for each station
                    //****************************************************************************************
                    for (int stationCounter = 0; stationCounter < mediaMonitorReport.StationList.Length; stationCounter++)
                    {
                        //****************************************************************************************
                        //***** Quick reference to the station 
                        //****************************************************************************************
                        MediaMonitorStation mediaMonitorStation = mediaMonitorReport.StationList[stationCounter];
                        CMM.Market cmmMarket = mediaMonitorStation.CMMStationInformation.MarketInformation;

                        //****************************************************************************************
                        //***** start a new row and reset the column index 
                        //****************************************************************************************
                        rowIndex++;
                        columnIndex = -1;

                        //****************************************************************************************
                        //***** write out the station name and if iHeart, different style
                        //****************************************************************************************
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";

                        //market
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        //****************************************************************************************
                        //***** write out each week
                        //****************************************************************************************
                        for (int numWeeks = 1; numWeeks <= 4; numWeeks++)
                        {

                            weekCalendar = CMM.NielsenCalendar.Find(calendarList, currentYear, currentMonth, numWeeks);                            
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorFormatID);

                            //****************************************************************************************
                            //***** iHM total mter count
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.AvgPanelists < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.AvgPanelists, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                        }
                    }


                    //****************************************************************************************
                    //between months, have two blank rows
                    //****************************************************************************************
                    rowIndex++;
                    rowIndex++;

                }
                #endregion

                //***************************************************************************************
                //*******************************   Daily Meters TAB     ********************************
                //***************************************************************************************
                #region

                /************************************************************************************************/
                //Order so most recent Year, Month is first than week 4, 3,  
                /************************************************************************************************/
                calendarList = NielsenCalendar.OrderByYearDescMonthDescWeekDesc(calendarList);

                /************************************************************************************************/
                //initilalize the sheet and freeze the Row 1 and Column A
                /************************************************************************************************/
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Daily Meters");
                cmmExcelFile.FreezePane(1, 0);

                /************************************************************************************************/
                //write the headers
                /************************************************************************************************/
                #region
                rowIndex = -1;

                #endregion

                /************************************************************************************************/
                //write out each month block
                /************************************************************************************************/
                for (int calendarCounter = 0; calendarCounter < calendarList.Length; calendarCounter++)
                {
                    weekCalendar = calendarList[calendarCounter];
                    if (weekCalendar.MediaMonitorMeterData.Length > 0)
                    {

                        weekHeader = WriteWeekHeader(weekCalendar);

                        rowIndex++;
                        columnIndex = 0;

                        //market
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Market", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);


                        //day 1-7
                        int startIndex = columnIndex;

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 2, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 3, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 4, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 5, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 6, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");

                        //avg
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex + 7, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                        //write it out
                        cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");

                        #region

                        rowIndex++;
                        string startDate = weekCalendar.WeekStartDate;

                        columnIndex = startIndex;
                        for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                        {
                            string meterDate = Functions.DateAdd(startDate, "d", dayCounter);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center"); ;
                        }

                        //weekly average
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Wkly Avg", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);

                        #endregion

                        //****************************************************************************************
                        //***** write out results for each station
                        //****************************************************************************************
                        for (int stationCounter = 0; stationCounter < mediaMonitorReport.StationList.Length; stationCounter++)
                        {
                            //****************************************************************************************
                            //***** Quick reference to the station 
                            //****************************************************************************************
                            MediaMonitorStation mediaMonitorStation = mediaMonitorReport.StationList[stationCounter];
                            CMM.Market cmmMarket = mediaMonitorStation.CMMStationInformation.MarketInformation;

                            //****************************************************************************************
                            //***** start a new row and reset the column index 
                            //****************************************************************************************
                            rowIndex++;
                            columnIndex = -1;

                            //****************************************************************************************
                            //***** write out the station name and if iHeart, different style
                            //****************************************************************************************
                            writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";

                            //market
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "center", writeStyleName);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                            //station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", writeStyleName);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                            int totalCounter = 0;
                            double totalValue = 0;
                            double averageValue = 0;

                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorFormatID);

                            for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                            {
                                double meterValue = 0;
                                switch (dayCounter)
                                {
                                    case 0:
                                        meterValue = stationMeterData.ThursdayValue;
                                        break;
                                    case 1:
                                        meterValue = stationMeterData.FridayValue;
                                        break;
                                    case 2:
                                        meterValue = stationMeterData.SaturdayValue;
                                        break;
                                    case 3:
                                        meterValue = stationMeterData.SundayValue;
                                        break;
                                    case 4:
                                        meterValue = stationMeterData.MondayValue;
                                        break;
                                    case 5:
                                        meterValue = stationMeterData.TuesdayValue;
                                        break;
                                    case 6:
                                        meterValue = stationMeterData.WednesdayValue;
                                        break;

                                }
                                columnIndex++;

                                if (meterValue >= 0)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterValue, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                                    totalCounter++;
                                    totalValue += meterValue;
                                }
                                else
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                                }

                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            }

                            //weekly average
                            columnIndex++;

                            if (totalCounter > 0)
                            {
                                averageValue = Functions.cmm_divide(totalValue, totalCounter);
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, averageValue, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                        }


                        //****************************************************************************************
                        //between months, have two blank rows
                        //****************************************************************************************
                        rowIndex++;
                        rowIndex++;
                    }
                }
                #endregion


                //***************************************************************************************
                /* save the file */
                //***************************************************************************************
                cmmExcelFile.Save();
            }
            public static void GenerateExcelOLD(MediaMonitorMeter.Report mediaMonitorReport, CMM.CriticalMassMediaApp fileApp, NielsenCalendar currentCalendar, CMM.TallyDayPartStandard dayPart)
            {
                string fullPath = "";
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;
                string writeStyleName = "";
                int weekIndex = 0;
                string weekHeader = "";
                NielsenCalendar weekCalendar = new NielsenCalendar();

                /************************************************************************************************/
                //get the list of all the calendars for the current month and the number of months needed
                /************************************************************************************************/
                NielsenCalendar[] calendarList = mediaMonitorReport.NielsenCalendar;

                /************************************************************************************************/
                //Order so most recent Year, Month is first than week 1, 2,  
                /************************************************************************************************/
                calendarList = NielsenCalendar.OrderByYearDescMonthDescWeekAsc(calendarList);
                int numMonths = Functions.cmm_cint(Functions.cmm_divide(calendarList.Length, 4));

                //****************************************************************************************
                //initialize the file
                //****************************************************************************************
                #region
                fullPath = BINMeterReport.GetFullPersonnelReportPath(fileApp, currentCalendar, dayPart);
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                cmmExcelFile.AddDefaultNielsenEarlyMonitorPredictorStyles();
                #endregion;

                //***************************************************************************************
                //***********************************   MAIN TAB      ********************************
                //***************************************************************************************
                #region
                /************************************************************************************************/
                //initilalize the sheet and freeze the Row 1 and Column A
                /************************************************************************************************/
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Main");
                cmmExcelFile.FreezePane(0, 2);
                rowIndex = -1;

                /************************************************************************************************/
                //write out each month block
                /************************************************************************************************/
                for (int monthCounter = 1; monthCounter <= numMonths; monthCounter++)
                {
                    weekIndex = (monthCounter * 4) - 4 - 1;

                    if (weekIndex >= calendarList.Length)
                    {
                        break;
                    }

                    /************************************************************************************************/
                    //HEADERS
                    /************************************************************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Market", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                    //****************************************************************************************
                    //***** Headers for Week 1
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    columnIndex++;
                    weekCalendar = calendarList[weekIndex];

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 2
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    columnIndex++;
                    weekCalendar = calendarList[weekIndex];

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER");
                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 3
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    columnIndex++;
                    weekCalendar = calendarList[weekIndex];

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER");

                    #endregion

                    //****************************************************************************************
                    //***** Headers for Week 4
                    //****************************************************************************************
                    #region
                    weekIndex++;
                    columnIndex++;
                    weekCalendar = calendarList[weekIndex];

                    weekHeader = WriteMonthWeekHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");

                    weekHeader = WriteDateRangeHeader(weekCalendar);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER");
                    #endregion
                    #endregion

                    rowIndex++; //compensate for the double header row
                    //****************************************************************************************
                    //***** write out results for each station
                    //****************************************************************************************
                    for (int stationCounter = 0; stationCounter < mediaMonitorReport.StationList.Length; stationCounter++)
                    {
                        //****************************************************************************************
                        //***** Quick reference to the station 
                        //****************************************************************************************
                        MediaMonitorStation mediaMonitorStation = mediaMonitorReport.StationList[stationCounter];
                        CMM.Market cmmMarket = mediaMonitorStation.CMMStationInformation.MarketInformation;

                        //****************************************************************************************
                        //***** start a new row and reset the column index 
                        //****************************************************************************************
                        rowIndex++;
                        columnIndex = -1;

                        //****************************************************************************************
                        //***** write out the station name and if iHeart, different style
                        //****************************************************************************************
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";

                        //market
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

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
                            //***** get access to the calendar and data for that station
                            //****************************************************************************************
                            weekCalendar = calendarList[weekIndex];
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorFormatID);

                            //****************************************************************************************
                            //***** iHM total mter count
                            //****************************************************************************************
                            columnIndex++;
                            if (stationMeterData.AvgPanelists < 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.AvgPanelists, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                            }
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                        }
                    }


                    //****************************************************************************************
                    //between months, have two blank rows
                    //****************************************************************************************
                    rowIndex++;
                    rowIndex++;

                }
                #endregion

                //***************************************************************************************
                //*******************************   Daily Meters TAB     ********************************
                //***************************************************************************************
                #region

                /************************************************************************************************/
                //Order so most recent Year, Month is first than week 4, 3,  
                /************************************************************************************************/
                calendarList = NielsenCalendar.OrderByYearDescMonthDescWeekDesc(calendarList);

                /************************************************************************************************/
                //initilalize the sheet and freeze the Row 1 and Column A
                /************************************************************************************************/
                worksheetCounter++;
                cmmExcelFile.NewWorkSheet(worksheetCounter, "Daily Meters");
                cmmExcelFile.FreezePane(1, 0);

                /************************************************************************************************/
                //write the headers
                /************************************************************************************************/
                #region
                rowIndex = -1;

                #endregion

                /************************************************************************************************/
                //write out each month block
                /************************************************************************************************/
                for (int calendarCounter = 0; calendarCounter < calendarList.Length; calendarCounter++)
                {
                    weekCalendar = calendarList[calendarCounter];
                    weekHeader = WriteWeekHeader(weekCalendar);

                    rowIndex++;
                    columnIndex = 0;

                    //market
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Market", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Station", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex + 1, columnIndex, 100);


                    //day 1-7
                    int startIndex = columnIndex;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 2, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 3, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 4, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 5, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 6, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");

                    //avg
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex + 7, "", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");
                    //write it out
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 8, weekHeader, "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER");

                    #region

                    rowIndex++;
                    string startDate = weekCalendar.WeekStartDate;

                    columnIndex = startIndex;
                    for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                    {
                        string meterDate = Functions.DateAdd(startDate, "d", dayCounter);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterDate, "date", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center"); ;
                    }

                    //weekly average
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Wkly Avg", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);

                    #endregion

                    //****************************************************************************************
                    //***** write out results for each station
                    //****************************************************************************************
                    for (int stationCounter = 0; stationCounter < mediaMonitorReport.StationList.Length; stationCounter++)
                    {
                        //****************************************************************************************
                        //***** Quick reference to the station 
                        //****************************************************************************************
                        MediaMonitorStation mediaMonitorStation = mediaMonitorReport.StationList[stationCounter];
                        CMM.Market cmmMarket = mediaMonitorStation.CMMStationInformation.MarketInformation;

                        //****************************************************************************************
                        //***** start a new row and reset the column index 
                        //****************************************************************************************
                        rowIndex++;
                        columnIndex = -1;

                        //****************************************************************************************
                        //***** write out the station name and if iHeart, different style
                        //****************************************************************************************
                        writeStyleName = "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION";

                        //market
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName(), "center", writeStyleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        int totalCounter = 0;
                        double totalValue = 0;
                        double averageValue = 0;

                        MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(weekCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorFormatID);

                        for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                        {
                            double meterValue = 0;
                            switch (dayCounter)
                            {
                                case 0:
                                    meterValue = stationMeterData.ThursdayValue;
                                    break;
                                case 1:
                                    meterValue = stationMeterData.FridayValue;
                                    break;
                                case 2:
                                    meterValue = stationMeterData.SaturdayValue;
                                    break;
                                case 3:
                                    meterValue = stationMeterData.SundayValue;
                                    break;
                                case 4:
                                    meterValue = stationMeterData.MondayValue;
                                    break;
                                case 5:
                                    meterValue = stationMeterData.TuesdayValue;
                                    break;
                                case 6:
                                    meterValue = stationMeterData.WednesdayValue;
                                    break;

                            }
                            columnIndex++;

                            if (meterValue >= 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, meterValue, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                                totalCounter++;
                                totalValue += meterValue;
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_STATION");
                            }

                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                        }

                        //weekly average
                        columnIndex++;

                        if (totalCounter > 0)
                        {
                            averageValue = Functions.cmm_divide(totalValue, totalCounter);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, averageValue, "two-decimal", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES");
                        }
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                    }


                    //****************************************************************************************
                    //between months, have two blank rows
                    //****************************************************************************************
                    rowIndex++;
                    rowIndex++;

                }
                #endregion


                //***************************************************************************************
                /* save the file */
                //***************************************************************************************
                cmmExcelFile.Save();
            }
            /************************************************************************************************/



        }
        /************************************************************************************************/
        /************************************************************************************************/
    }
}
