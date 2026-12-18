using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace CMM
{
    public class MediaMonitorMeter
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 196;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 527;
        /*************************************************************************/

        /*************************************************************************/
        public int MediaMonitorMeterID = 0;
        public int MediaMonitorStationID = 0;
        public int MediaMonitorFormatID = 0;
        public int MediaMonitorMarketID = 0;
        public string StationCalls = "";
        public double AvgPanelists = 0;
        public int NielsenCalendarID = 0;
        public string DateAdded = "";
        public bool PreliminaryData = false;

        public double AvgPanelistsPercentage = 0;

        public double ThursdayValue = 0;
        public double FridayValue = 0;
        public double SaturdayValue = 0;
        public double SundayValue = 0;
        public double MondayValue = 0;
        public double TuesdayValue = 0;
        public double WednesdayValue = 0;
        public double WeeklyAverage = 0;

        public double Persons6PlusPre = 0;
        public double Persons6Plus = 0;
        public bool Person6PlusCalculated = false;

        public double Persons1834Pre = 0;
        public double Persons1834 = 0;
        public bool Person1834Calculated = false;

        public double Persons1849Pre = 0;
        public double Persons1849 = 0;
        public bool Person1849Calculated = false;

        public double Persons2554Pre = 0;
        public double Persons2554 = 0;
        public bool Person2554Calculated = false;

        public int TallyDayPartStandardID = 0;

        //monthly predictor
        public double Persons6PlusMonthlyTotal = 0;
        public int Persons6PlusMonthlyCount = 0;
        public double Persons6PlusMonthlyAverage = 0;
        public int Persons6PlusMonthlyRank = 0;

        public double Persons1834MonthlyTotal = 0;
        public int Persons1834MonthlyCount = 0;
        public double Persons1834MonthlyAverage = 0;
        public int Persons1834MonthlyRank = 0;

        public double Persons1849MonthlyTotal = 0;
        public int Persons1849MonthlyCount = 0;
        public double Persons1849MonthlyAverage = 0;
        public int Persons1849MonthlyRank = 0;

        public double Persons2554MonthlyTotal = 0;
        public int Persons2554MonthlyCount = 0;
        public double Persons2554MonthlyAverage = 0;
        public int Persons2554MonthlyRank = 0;



        public ShareTotals MonthlyAverage = new ShareTotals();

        //
        public double MediaMonitorValueToUse = 0;

        /*************************************************************************/

        /************************************************************************************************/
        /* Load Initial Report Settings */
        /************************************************************************************************/
        #region
        public MediaMonitorMeter()
        {

        }
        public MediaMonitorMeter(int mediaMonitorMeterID)
        {
            string localFunction = "MediaMonitorMeters()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-information");
                data.AddParam("@MediaMonitorMeterID", mediaMonitorMeterID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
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

        public MediaMonitorMeter(int mediaMonitorStationID, int mediaMonitorMarketID, int NielsenCalendarID, int tallyDaypartStandardID)
        {
            string localFunction = "MediaMonitorMeters()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-information-by-station-market-calendar");
                data.AddParam("@mediaMonitorStationID", mediaMonitorStationID);
                data.AddParam("@mediaMonitorMarketID", mediaMonitorMarketID);
                data.AddParam("@NielsenCalendarID", NielsenCalendarID);
                data.AddParam("@TallyDayPartStandardID", tallyDaypartStandardID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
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
     
        
        
        
        
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediaMonitorMeters.LoadRecord(" + function + ")";

            try
            {
                this.MediaMonitorMeterID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorMeterID", localFunction));
                this.MediaMonitorMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorMarketID", localFunction));
                this.MediaMonitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorStationID", localFunction));
                this.MediaMonitorFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorFormatID", localFunction));
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", localFunction);
                this.AvgPanelists = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AvgPanelists", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.PreliminaryData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PreliminaryData", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);


                this.ThursdayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ThursdayValue", localFunction));
                this.FridayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "FridayValue", localFunction));
                this.SaturdayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SaturdayValue", localFunction));
                this.SundayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SundayValue", localFunction));
                this.MondayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MondayValue", localFunction));
                this.TuesdayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TuesdayValue", localFunction));
                this.WednesdayValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "WednesdayValue", localFunction));
                this.Persons6Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Persons6Plus", localFunction));
                this.Persons1834 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Persons1834", localFunction));
                this.Persons1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Persons1849", localFunction));
                this.Persons2554 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Persons2554", localFunction));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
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
        /************************************************************************************************/

        /************************************************************************************************/
        /* General Update Settings */
        /************************************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MediaMonitorMeter.MasterTableID, fieldName, this.MediaMonitorMeterID, fieldValue, trackChanges);
        }
        public static void Update(int mediaMonitorMeterID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediaMonitorMeter mediaMonitorMeters = new MediaMonitorMeter(mediaMonitorMeterID);
            mediaMonitorMeters.Update(fieldName, fieldValue, trackChanges);
        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /*  Add/Update */
        /************************************************************************************************/
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-add");
                data.AddParam("@MediaMonitorStationID", this.MediaMonitorStationID);
                data.AddParam("@MediaMonitorFormatID", this.MediaMonitorFormatID);
                data.AddParam("@StationCalls", this.StationCalls);
                data.AddParam("@AvgPanelists", this.AvgPanelists);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@MediaMonitorMarketID", this.MediaMonitorMarketID);
                data.AddParam("@PreliminaryData", Functions.CBoolToNumber(this.PreliminaryData));
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                this.MediaMonitorMeterID = data.NewID(true);
            }
            finally
            {
                data.Dispose();
            }
        }
        public void Update()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-update");
                data.AddParam("@MediaMonitorStationID", this.MediaMonitorStationID);
                data.AddParam("@MediaMonitorFormatID", this.MediaMonitorFormatID);
                data.AddParam("@AvgPanelists", this.AvgPanelists);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@PreliminaryData", Functions.CBoolToNumber(this.PreliminaryData));
                data.AddParam("@TallyDaypartStandardID", this.TallyDayPartStandardID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }
        }
        /************************************************************************************************/


        public static void DailyLogProcessingSetDataNotFound(int nielsenCalendarID, int mediaMonitorMarketID, int dayPartID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-daily-log-mark-not-found");
                data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@TallyDayPartStandardID", dayPartID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }
        }
        /************************************************************************************************/
        /*  For market Rerpot on Connect */
        /************************************************************************************************/
        public static NielsenCalendar CurrentMediaMonitorCalendar()
        {
            /* this gets the calendar whos WeekEnd (The Wednesdays Date)*/
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.CurrentCalendar";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-nielsen-calendar-current-data-week");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;
        }
        /************************************************************************************************/
        /*  Log Message */
        /************************************************************************************************/
        #region
        public static GlobalSettings GetProcessingLog()
        {
            CMM.GlobalSettings globalSettings = new CMM.GlobalSettings(428);
            return globalSettings;
        }

        public static void ResetProcessingLog()
        {
            CMM.GlobalSettings globalSettings = GetProcessingLog();
            globalSettings.Update("GlobalSettingValue", "");
        }

        public static void UpdateProcessingLog(string logMessage)
        {
            CMM.GlobalSettings globalSettings = GetProcessingLog();

            string logProcessingMessage = globalSettings.GlobalSettingValue;

            DateTime dateTime = DateTime.Now;

            logProcessingMessage += dateTime.ToString() + " | " + logMessage + "<br>";
            globalSettings.Update("GlobalSettingValue", logProcessingMessage);


        }
        #endregion
        /************************************************************************************************/
        /************************************************************************************************/

        public static MediaMonitorMarket[] CurrentReportList()
        {
            string localFunction = "MediaMonitor.CurrentReportList";

            MediaMonitorMarket[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-current-report-list");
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


        public static MediaMonitorStation[] ResetMediaMonitorStation(MediaMonitorStation[] stationList)
        {
            for (int counter = 0;  counter < stationList.Length; counter++)
            {
                CMM.MediaMonitorStation station = stationList[counter];
                station.MediaMonitorProcessed = false;
            }

            return stationList;
        }

        public static MediaMonitorStation[] MarkMediaMonitorStationFound(MediaMonitorStation[] stationList, int mediaMonitorStationID)
        {
            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.MediaMonitorStation station = stationList[counter];
                if (station.MediaMonitorStationID == mediaMonitorStationID)
                {
                    station.MediaMonitorProcessed = true;
                }
            }

            return stationList;
        }

        /************************************************************************************************/
        /* Get Dayparts */
        /************************************************************************************************/
        public static TallyDayPartStandard[] GetDayPartList()
        {
            CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
            dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == true);
            dayPartList = dayPartList.OrderByDescending(a => a.MediaMonitorOrder).ToList().ToArray();

            return dayPartList;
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
            return GetDownloadLink(mediaMonitorMarket.MediaMonitorReportDownloadID);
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


        public static MediaMonitorMeter[] GetData(int NielsenCalendarID, int mediaMonitorMarketID, int dayPartID)
        {
            string localFunction = "MediaMonitorMeters.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorMeter[] list = null;

            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-get-data-by-market-calendar");
                data.AddParam("@NielsenCalendarID", NielsenCalendarID);
                data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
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

        

             public static MediaMonitorMeter[] GetAllDataByDaypart(int dayPartID)
        {
            string localFunction = "MediaMonitorMeters.GetAllDataByDaypart()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorMeter[] list = null;

            try
            {
                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-all-data-by-daypart");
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

        public static MediaMonitorMeter Find(MediaMonitorMeter[] mediaMonitorMeterList, int mediaMonitorStationID, int mediaMonitorFormatID)
        {
            if (mediaMonitorMeterList == null)
            {
                mediaMonitorMeterList = new MediaMonitorMeter[0];
            }
            MediaMonitorMeter findMediaMonitorMeter = new MediaMonitorMeter();
            findMediaMonitorMeter.AvgPanelists = -1;

            for (int counter = 0; counter < mediaMonitorMeterList.Length; counter++)
            {
                MediaMonitorMeter mediaMonitorMeter = mediaMonitorMeterList[counter];
                if ((mediaMonitorMeter.MediaMonitorStationID == mediaMonitorStationID) && (mediaMonitorMeter.MediaMonitorFormatID == mediaMonitorFormatID))
                {
                    if (mediaMonitorMeter.AvgPanelists == -1)
                    {
                        return findMediaMonitorMeter;
                    }

                    return mediaMonitorMeter;
                }
            }

            return findMediaMonitorMeter;
        }
        public static MediaMonitorMeter FindWithOutFormat(MediaMonitorMeter[] mediaMonitorMeterList, int mediaMonitorStationID)
        {
            MediaMonitorMeter findMediaMonitorMeter = new MediaMonitorMeter();
            findMediaMonitorMeter.AvgPanelists = -1;

            for (int counter = 0; counter < mediaMonitorMeterList.Length; counter++)
            {
                MediaMonitorMeter mediaMonitorMeter = mediaMonitorMeterList[counter];
                if ((mediaMonitorMeter.MediaMonitorStationID == mediaMonitorStationID))
                {
                    if (mediaMonitorMeter.AvgPanelists == -1)
                    {
                        return findMediaMonitorMeter;
                    }

                    return mediaMonitorMeter;
                }
            }

            return findMediaMonitorMeter;
        }
        public static NielsenCalendar GetMostRecentDataCalendar()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar currentCalendar = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.GetMostRecentDataCalendar()";

            try
            {

                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-most-recent-data-calendar");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar = new NielsenCalendar();
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;

        }
        public static NielsenCalendar GetMostRecentNielsenDataCalendar()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar currentCalendar = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.GetMostRecentDataCalendar()";

            try
            {

                data.StoredProcedure = "MediaMonitorMeter_Process";
                data.AddParam("@Type", "media-monitor-meter-most-recent-data-calendar");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar = new NielsenCalendar();
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;

        }

        /************************************************************************************************/
        public static string ConvertDate(string ppmDate)
        {
            string convertedDate = "";

            try
            {
                string year = Functions.cmm_left(ppmDate, 4);
                string dateWithOutDate = Functions.cmm_right(ppmDate, 4);
                string month = Functions.cmm_left(dateWithOutDate, 2);
                string day = Functions.cmm_right(dateWithOutDate, 2);

                convertedDate = month + "/" + day + "/" + year;
                convertedDate = Functions.cmm_date(convertedDate);
            }
            catch
            {

            }

            return convertedDate;
        }
        public static void GetPPMStationList()
        {
            //-----------------------------------------------------------------------------------------------
            //this funciton will call the MediaMonitor Service and download the most recent Station Log
            //here we decide if they are PPM stations
            //-----------------------------------------------------------------------------------------------
            MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();
            var webservice = new CMM.com.mediamonitors.dataMScore.MscoreWS();


            //reset the PPMStation Variable to False
            CMM.MediaMonitorStation.ResetPPMStationToFalase();

            //set up variables
            DataSet dataSet = null;
            DataTable dataTable = null;

            //pull the date for the p
            dataSet = webservice.GetLicensedPPMStations(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password);

            string xmlData = dataSet.GetXml();

            //get a list of the current stations in the cmm system
            MediaMonitorStation[] mediaMonitorStationList = MediaMonitorStation.List();
            MediaMonitorFormat[] mediaMonitorFormatList = MediaMonitorFormat.List();
            MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();

            //loop through
            for (int counter = 0; counter < dataSet.Tables.Count; counter++)
            {
                dataTable = dataSet.Tables[counter];

                for (int itemCounter = 0; itemCounter < dataTable.Rows.Count; itemCounter++)
                {
                    DataRow dataRow = dataTable.Rows[itemCounter];

                    string marketName = CMM.Functions.cmm_cstr(dataRow.ItemArray[0]);
                    string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);

                    
                    int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[2]);
                    string ppmStartDate = ConvertDate(CMM.Functions.cmm_cstr(dataRow.ItemArray[3]));
                    string ppmEndDate = ConvertDate(CMM.Functions.cmm_cstr(dataRow.ItemArray[4]));
                    bool validPPMRecord = true;

                    if (!string.IsNullOrEmpty(ppmEndDate))
                    {
                        int dateDiff = Functions.cmm_dateDiff(Functions.Today(), ppmEndDate, "d");
                        if (dateDiff > 30)
                        {
                            validPPMRecord = false;
                        }
                    }
                    

                    MediaMonitorStation mediaMonitorStation = CMM.MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorStationID, stationCalls);
                    MediaMonitorMarket mediaMonitorMarket = CMM.MediaMonitorMarket.Find(mediaMonitorMarketList, marketName);
                    
                    if ((mediaMonitorStation.MediaMonitorLogStationID == 0) && (mediaMonitorStationID > 0))
                    {
                        MediaMonitorStation addMediaMonitorStation = new MediaMonitorStation();

                        //get the cmm station id
                        CMM.Station findCMMStation = CMM.Station.FindStationExact_V2(stationCalls);

                        addMediaMonitorStation.MediaMonitorStationID = mediaMonitorStationID;
                        addMediaMonitorStation.StationCalls = stationCalls;
                        addMediaMonitorStation.StationID = findCMMStation.StationID;
                        addMediaMonitorStation.MediaMonitorMarketID = mediaMonitorMarket.MediaMonitorMarketID;
                        addMediaMonitorStation.Add();
                        addMediaMonitorStation.Update("PPMStation", Functions.CBoolToNumber(validPPMRecord));
                        if ((addMediaMonitorStation.StationID > 0) && (addMediaMonitorStation.MediaMonitorLogStationID > 0))
                        {
                            CMM.Station.Update(addMediaMonitorStation.StationID, "MediaMonitorStationID", addMediaMonitorStation.MediaMonitorStationID);
                        }
                    }
                    else
                    {
                        if (mediaMonitorStation.MediaMonitorLogStationID > 0)
                        {
                            if (mediaMonitorStation.PPMStation != validPPMRecord)
                            {
                                mediaMonitorStation.Update("PPMStation", Functions.CBoolToNumber(validPPMRecord));
                            }
                        }
                    }
                }
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        /************************************************************************************************/
        public class ConnectAccess
        {        
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 196;
            /*************************************************************************/

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorMeter.ConnectAccess.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion
                
                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.MediaMonitorMeterReportAllAccess))
                {
                    return true;
                }

                if (personnel.MediaMonitorMeterReportAccess)
                {
                    return true;
                }
                //otherwise they have don't have aaccess
                return false;
            }
            public static MediaMonitorMarket[] MediaMonitorMarketPermissionList(Personnel personnel)
            {
                //get list of CMM Markets
                CMM.Market[] marketList = Market.List();

                //get list of all media monitor markets and filter out ones with a Panel ID
                //this will be PPM markets
                MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);

                //get full user permission list
                CMM.ConnectPermissions[] permissionList = CMM.ConnectPermissions.GetPermissionList(personnel.PersonnelID);

                //based on permission list,return list of CMM Markets they have access to
                marketList = CMM.ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.MediaMonitorMeterReportAllAccess, permissionList);

                //Loop through all Media Monitor Markets and tag the ones that have access to based on 
                //the CMM Market that they have permissions too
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
                
                //filter out the markets they have access to
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.ValidRecord == true);

                //return the lsit
                return mediaMonitorMarketList;
            }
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

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-market-report-permission-list");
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

            public static Personnel[] FormatReportPermissionList()
            {
                //DJR 7.23.22
                //this will get a list of users who have Report Permission

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] personnelList = new Personnel[0];
                int counter = 0;
                string localFunction = "MediaMonitorMeter.FormatReportPermissionList";
                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-format-report-permission-list");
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
            public static Personnel[] SummaryReportPermissionList()
            {
                //DJR 7.23.22
                //this will get a list of users who have Report Permission

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] personnelList = new Personnel[0];
                int counter = 0;
                string localFunction = "MediaMonitorMeter.SummaryReportPermissionList";
                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-summary-report-permission-list");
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
        public class PPMWeeklyDemoData
        {

            public string StationCalls = "";
            public string Demo = "";
            public string DayPart = "";
            public double ShareValue = 0;
            public int MediaMonitorStationID = 0;
            public int MediaMonitorMarketID = 0;
            public int NielsenCalendarID = 0;

            public bool ValidRecord = false;

            public PPMWeeklyDemoData() { }

            public static PPMWeeklyDemoData[] Initialize(PPMWeeklyDemoData[] dataList)
            {
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    dataList[counter] = new PPMWeeklyDemoData();
                }

                dataList = SetValidRecordStatus(dataList, false);

                return dataList;
            }
            public static PPMWeeklyDemoData[] SetValidRecordStatus(PPMWeeklyDemoData[] dataList, bool validRecord)
            {
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    PPMWeeklyDemoData dataRecord = dataList[counter];
                    dataRecord.ValidRecord = false;
                }

                return dataList;
            }


            public static void ProcessWeeklyPPMDemo()
            {
                //****************************************************************************
                //this function will look for any logs in the PPM/MediaMonitor folder
                //and process through the demos
                //****************************************************************************
                string processingMessage = "";

                //****************************************************************************
                //get the location of where the files exists
                //****************************************************************************
                string folderLocation = GlobalSettings.GetValue(281);

                //****************************************************************************
                //get the location of where to put the files after successfully processing
                //make sure the folder exists
                //****************************************************************************
                string processedLocation = folderLocation + "processed\\";
                Functions.DirectoryCreate(processedLocation);

                //****************************************************************************
                //get list of all files in the folder with the proper extiension
                //****************************************************************************
                string[] fileEntries = Directory.GetFiles(folderLocation, "*.xlsx");

                //****************************************************************************
                //loop through each file, one at a time and process the file
                //****************************************************************************
                foreach (string fileName in fileEntries)
                {
                    //****************************************************************************
                    //as long as the file has a name (just another verifciation
                    //****************************************************************************
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        FileInfo fileInfo = new FileInfo(fileName);

                        MediaMonitorMeter.UpdateProcessingLog("-------" + fileInfo.Name);


                        //****************************************************************************
                        //process the file
                        //****************************************************************************
                        string fileProcessMessage = ProcessFile(fileInfo);

                        //****************************************************************************
                        //if no message came back, then it was successful, so move the file
                        //****************************************************************************
                        if (string.IsNullOrEmpty(fileProcessMessage))
                        {
                            //****************************************************************************
                            //create the copy to location and move the file (remove the source)
                            //****************************************************************************
                            string copyTo = processedLocation + fileInfo.Name;
                            Functions.FileCopy(fileInfo.FullName, copyTo, true);
                        }
                        else
                        {
                            //****************************************************************************
                            //if it failed then add message to processing message
                            //****************************************************************************
                            processingMessage += fileProcessMessage + "<br>";
                        }
                    }
                }
            }
            public static string ProcessFile(FileInfo fileInfo)
            {
                /************************************************************************************************/
                /* This function will pull in the file and open it up and read through each tab and extract the 
                 * data */
                /************************************************************************************************/


                /************************************************************************************************/
                /* setup a processing message and other variables */
                /************************************************************************************************/
                string processingMessages = "";
                int dataListIndex = -1;
                CMM.MediaMonitorMarket mediaMonitorMarket = null;

                /************************************************************************************************/
                /* get the daypart list, but only the MediaMonitors, for matchup PPM purposes
                /* Doesn't get the rwrong ID
                /************************************************************************************************/
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

                try
                {
                    /************************************************************************************************/
                    /* setup a refernce to the Excel Class and then open file */
                    /************************************************************************************************/
                    CMM.CMMExcel cmmExcel = new CMMExcel();
                    cmmExcel.OpenFile(fileInfo.FullName);

                    /************************************************************************************************/
                    /* create some temporary data holders and initalize them 
                    /************************************************************************************************/
                    PPMWeeklyDemoData[] dataList = new PPMWeeklyDemoData[6000];
                    dataList = PPMWeeklyDemoData.Initialize(dataList);

                    CMM.NielsenCalendar releaseCalendar = null;

                    /************************************************************************************************/
                    /* loop through each tab.  Each tab will be a different Demo
                    /************************************************************************************************/
                    for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                    {
                        /************************************************************************************************/
                        /* get the tab/worksheet to work with
                        /************************************************************************************************/
                        GrapeCity.Documents.Excel.IWorksheet workSheet = cmmExcel.CMMWorkbook.Worksheets[worksheetCounter];

                        /************************************************************************************************/
                        /* get demo to work with
                        /************************************************************************************************/
                        string reportDemoName = workSheet.Name;

                        /************************************************************************************************/
                        /* get some fields that should be in specific spots on the spreadhsset
                        /************************************************************************************************/
                        string marketName = Functions.cmm_cstr(workSheet.Cells[3, 1].Value);
                        string reportDate = Functions.cmm_cstr(workSheet.Cells[4, 1].Value);

                        /************************************************************************************************/
                        /* let's make sure we have a valid market but finding the CMM Market
                        /************************************************************************************************/
                        CMM.Market cmmMarket = CMM.Market.Find(marketName);

                        /************************************************************************************************/
                        /* if we couldn't find the market then show error
                        /************************************************************************************************/
                        if (cmmMarket.MarketID == 0)
                        {
                            processingMessages = "Can find CMM Market for: " + marketName + "<br>";
                            break;
                        }

                        /************************************************************************************************/
                        /* only the first time through do we need to find the mediabase market, based on the cmm market
                        /************************************************************************************************/
                        if (mediaMonitorMarket == null)
                        {
                            mediaMonitorMarket = CMM.MediaMonitorMarket.FindByCMMMarketID(cmmMarket.MarketID);
                        }

                        /************************************************************************************************/
                        /* if we can't find media market then throw an error */
                        /************************************************************************************************/
                        if (mediaMonitorMarket.MediaMonitorMarketID == 0)
                        {
                            processingMessages = "Can find Media Monitor Market for: " + marketName;
                            break;
                        }

                        /************************************************************************************************/
                        /* based on the report data, find the calendar to work with                              */
                        /************************************************************************************************/
                        releaseCalendar = ProcessWeeklyPPMDemoGetCalendar(reportDate);

                        /************************************************************************************************/
                        /* if calendar couldn't be found then throw error                            */
                        /************************************************************************************************/
                        if (releaseCalendar.NielsenCalendarID == 0)
                        {
                            processingMessages = "Can find Calaendar for: " + reportDate;
                            break;
                        }

                        if (!mediaMonitorMarket.WeeklyReleaseDownloaded)
                        {
                            processingMessages = "Weekly Market Data not available yet: " + marketName;
                            break;
                        }

                        /************************************************************************************************/
                        /* if we made it this far, then we can start parsing through the worksheet to get the data      */
                        /************************************************************************************************/
                        int stationRowStart = 0;
                        int outletRow = 0;

                        /************************************************************************************************/
                        /* There will never be 1000 rows, so use that has the max to loop through                       */
                        /* and look for the "Outlet" header to figure out where the stations start                    */
                        /************************************************************************************************/
                        for (int rowCounter = 0; rowCounter < 1000; rowCounter++)
                        {
                            string rowHeader = Functions.cmm_cstr(workSheet.Cells[rowCounter, 1].Value);
                            if (rowHeader == "Outlet")
                            {
                                outletRow = rowCounter;
                                stationRowStart = rowCounter + 1;
                                break;
                            }
                        }


                        /************************************************************************************************/
                        /* We will attempt to look at 8 Demos (Starting in column 6
                        /************************************************************************************************/
                        for (int dayPartCounter = 0; dayPartCounter < 8; dayPartCounter++)
                        {
                            int dayPartColumn = 6 + (dayPartCounter * 2);
                            string reportDayPartName = Functions.cmm_cstr(workSheet.Cells[outletRow, dayPartColumn].Value);

                            if (!string.IsNullOrEmpty(reportDayPartName))
                            {

                                /************************************************************************************************/
                                /* using 1000 again, look for each row after "Outlet" until we find "Analyst Totals"         */
                                /* and get the station data for the demo of the worksheet        */
                                /************************************************************************************************/
                                for (int rowCounter = stationRowStart; rowCounter < 1000; rowCounter++)
                                {
                                    /************************************************************************************************/
                                    /* get the station calls      */
                                    /************************************************************************************************/
                                    string stationCalls = Functions.cmm_cstr(workSheet.Cells[rowCounter, 1].Value);

                                    /************************************************************************************************/
                                    /* if the station calls are BLANK or we reached "Analysis Total", then we are done  */
                                    /************************************************************************************************/
                                    #region
                                    if (string.IsNullOrEmpty(stationCalls))
                                    {
                                        break;
                                    }

                                    if (stationCalls == "Analysis Total")
                                    {
                                        break;
                                    }
                                    #endregion

                                    /************************************************************************************************/
                                    /* if we still have a station then get the share and clean up if it has variables     */
                                    /************************************************************************************************/
                                    string tempShareValue = Functions.cmm_cstr(workSheet.Cells[rowCounter, dayPartColumn].Value);
                                    tempShareValue = Functions.cmm_replace(tempShareValue, "^", "");
                                    double shareValue = Functions.cmm_csng(tempShareValue);

                                    /************************************************************************************************/
                                    /* add the data to the data list (increasing the index) and marking ValidRecord = true    */
                                    /* so we can filter off of it later  */
                                    /************************************************************************************************/
                                    dataListIndex++;
                                    dataList[dataListIndex].StationCalls = stationCalls;
                                    dataList[dataListIndex].Demo = reportDemoName;
                                    dataList[dataListIndex].DayPart = reportDayPartName;
                                    dataList[dataListIndex].ShareValue = shareValue;
                                    dataList[dataListIndex].MediaMonitorMarketID = mediaMonitorMarket.MediaMonitorMarketID;
                                    dataList[dataListIndex].NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                                    dataList[dataListIndex].ValidRecord = true;
                                }
                            }
                        }
                    }

                    /************************************************************************************************/
                    /* we are done processing all the tabs, if there is an error message, then we need to quit
                    /************************************************************************************************/
                    if (!string.IsNullOrEmpty(processingMessages))
                    {
                        return processingMessages;
                    }

                    /************************************************************************************************/
                    /* If no error message then we are good to go, so filter out just the good ValidRecord = true
                    /* records
                    /************************************************************************************************/
                    dataList = Array.FindAll(dataList, x => x.ValidRecord == true);

                    /************************************************************************************************/
                    /* Get a list of all MediaMonitor Stations and filter out the ones that aren't inthe current market
                    /************************************************************************************************/
                    MediaMonitorStation[] stationList = MediaMonitorStation.List();
                    stationList = Array.FindAll(stationList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);
                    stationList = Array.FindAll(stationList, x => x.PPMStation == true);
                    stationList = Array.FindAll(stationList, x => x.MediaMonitorStationID > 0);

                    /************************************************************************************************/
                    /* Initialize all the data records back to false, as we are going to try to find only 
                    /* good records based on 
                    /************************************************************************************************/
                    dataList = PPMWeeklyDemoData.SetValidRecordStatus(dataList, false);

                    /************************************************************************************************/
                    /* loop through the data records and tag stations that actually exists in the market
                    /************************************************************************************************/
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        PPMWeeklyDemoData dataRecord = dataList[dataCounter];

                        /************************************************************************************************/
                        /* loop through the MediaMonitorStationList and find a match with the data record
                        /************************************************************************************************/
                        for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                        {
                            MediaMonitorStation mediaMonitorStation = stationList[stationCounter];

                            /************************************************************************************************/
                            /* If a match is found, set the MediaMonitorStationID and ValidRecord to True
                            /************************************************************************************************/
                            if ((mediaMonitorStation.StationCalls == dataRecord.StationCalls) || (mediaMonitorStation.PPMStationCalls == dataRecord.StationCalls) || (mediaMonitorStation.AlternateStationCalls == dataRecord.StationCalls))
                            {
                                dataRecord.ValidRecord = true;
                                dataRecord.MediaMonitorStationID = mediaMonitorStation.MediaMonitorStationID;
                                mediaMonitorStation.ValidRecord = true;
                            }
                        }
                    }

                    /************************************************************************************************/
                    /* filter out the good records
                    /************************************************************************************************/
                    dataList = Array.FindAll(dataList, x => x.ValidRecord == true);

                    /************************************************************************************************/
                    /* loop through the remaining records and updatew the Meter Data record
                    /************************************************************************************************/
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        /************************************************************************************************/
                        /* easy refernece and initialize a fieldName variable
                        /************************************************************************************************/
                        PPMWeeklyDemoData ppmData = dataList[dataCounter];

                        TallyDayPartStandard dayPart = CMM.TallyDayPartStandard.FindByPPMName(dayPartList, ppmData.DayPart);
                        if (dayPart.TallyDayPartStandardID > 0)
                        {

                            string fieldName = "";

                            /************************************************************************************************/
                            /* figure out the field name to update based on the demo name in the report
                            /************************************************************************************************/
                            switch (ppmData.Demo)
                            {
                                case "Persons 18-34":
                                    fieldName = "Persons1834";
                                    break;
                                case "Persons 25-54":
                                    fieldName = "Persons2554";
                                    break;
                                case "Persons 18-49":
                                    fieldName = "Persons1849";
                                    break;
                                case "Persons 6+":
                                case "P 6+":
                                    fieldName = "Persons6Plus";
                                    break;
                                default:
                                    processingMessages += "Can't find field (" + ppmData.Demo + ")";
                                    break;
                            }

                            /************************************************************************************************/
                            /* if we have afield name, update the record
                            /************************************************************************************************/
                            if (!string.IsNullOrEmpty(fieldName))
                            {
                                /************************************************************************************************/
                                /* find the meter record that matches Station, Market, Calendar
                                /************************************************************************************************/
                                MediaMonitorMeter mediaMonitorMeter = new MediaMonitorMeter(ppmData.MediaMonitorStationID, ppmData.MediaMonitorMarketID, ppmData.NielsenCalendarID, dayPart.TallyDayPartStandardID);

                                /************************************************************************************************/
                                /* If we found the record, update it
                                /************************************************************************************************/
                                if (mediaMonitorMeter.MediaMonitorMeterID > 0)
                                {
                                    mediaMonitorMeter.Update(fieldName, ppmData.ShareValue);
                                }
                            }
                        }//daypart
                        else
                        {
                            //dionx Console.WriteLine(ppmData.DayPart);
                        }
                    }

                    /************************************************************************************************/
                    /* filter out the stations that don't have any demo data
                    /************************************************************************************************/
                    stationList = Array.FindAll(stationList, x => x.ValidRecord == false);
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        MediaMonitorStation mediaMonitorStation = stationList[stationCounter];


                        MediaMonitorMeter mediaMonitorMeter = new MediaMonitorMeter(mediaMonitorStation.MediaMonitorStationID, mediaMonitorMarket.MediaMonitorMarketID, releaseCalendar.NielsenCalendarID, 0);
                        if (mediaMonitorMeter.MediaMonitorMeterID > 0)
                        {
                            mediaMonitorMeter.Update("Persons1834", 0);
                            mediaMonitorMeter.Update("Persons2554", 0);
                            mediaMonitorMeter.Update("Persons1849", 0);
                            mediaMonitorMeter.Update("Persons6Plus", 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    processingMessages += "Error: " + ex.Message + "<br>";
                }

                return processingMessages;
            }
            /************************************************************************************************/
            /********************                 PPM WEEKLY DEMO PROCESSES         *************************/
            /************************************************************************************************/
            public static NielsenCalendar ProcessWeeklyPPMDemoGetCalendar(string reportDate)
            {
                string parseDate = Functions.cmm_right(reportDate, 22);

                parseDate = Functions.cmm_replace(parseDate, "(", "");
                parseDate = Functions.cmm_replace(parseDate, ")", "");

                string startParseDate = Functions.cmm_left(parseDate, 8);
                string endParseDate = Functions.cmm_right(parseDate, 8);

                string startDate = Functions.GetDateFromPPM(startParseDate);
                string endDate = Functions.GetDateFromPPM(endParseDate);

                NielsenCalendar releaseCalendar = new NielsenCalendar(startDate, endDate);


                return releaseCalendar;
            }
        }
        /************************************************************************************************/
        /************************************************************************************************/
        public class WeeklyProcess
        {
            /*************************************************************************/
            public const int CriticalMassMediaAppID = 204;
            /*************************************************************************/

            /************************************************************************************************/
            /* Get old Calendars and Remove them
            /************************************************************************************************/
            #region
            public static void RemoveOldData()
            {
                //7.6.26
                CMM.NielsenCalendar[] calendarList = GetOldCalendarList();

                for (int counter = 0; counter < calendarList.Length; counter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = calendarList[counter];

                    RemoveCalendarData(nielsenCalendar.NielsenCalendarID);
                }

            }

            public static NielsenCalendar[] GetOldCalendarList()
            {
                string localFunction = "WeeklyProcess.GetOldCalendarList()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                NielsenCalendar[] list = null;

                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-remove-calendar-list");
                    dt = data.GetData(true, localFunction);
                    list = new NielsenCalendar[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new NielsenCalendar();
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

            public static void RemoveCalendarData(int nielsenCalendarID)
            {

                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "MediaMonitorMeters.WeeklyDownloadProcess.RemoveCalendarData()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-remove-data-by-calendar");
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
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

            public static string SystemStatusMessage()
            {
                //8.10.25
                string systemMessage = GlobalSettings.GetValue(435);
                systemMessage = Functions.HTMLDecode(systemMessage);
                return systemMessage;
            }

            /************************************************************************************************/
            public static void RunProcess(bool demoTest = false)
            {
                int currentStepNumber = 0;
                int totalSteps = 16;
                bool processValid = true;

                //****************************************************************************
                //setup the app settings
                //****************************************************************************
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorMeter.WeeklyProcess.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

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
                #endregion
                
                //****************************************************************************
                //Reset the the Processing Log
                //****************************************************************************
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.ResetProcessingLog();
                }

                //****************************************************************************
                //Set The Start
                //****************************************************************************
                CMM.MediaMonitorMeter.UpdateProcessingLog("Begin Process");

                //****************************************************************************
                //Get Master Panel ID for Media Monitors
                //****************************************************************************
                int masterPanelID = Functions.cmm_cint(GlobalSettings.GetValue(425));

                //****************************************************************************
                //Remove Old Data
                //****************************************************************************
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Remove Old Data....";
                cmmApp.UpdateProcessingLog();
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("START : Remove Old Data");
                    RemoveOldData();
                    CMM.MediaMonitorMeter.UpdateProcessingLog("END   : Remove Old Data");
                }

                //****************************************************************************
                //Update the Market Database to reset if neccesssary
                //****************************************************************************
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps+ ": Update Weekly Settings....";
                cmmApp.UpdateProcessingLog();
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("Process Validate Weekly Settings");
                    ProcessValidateWeeklySettings();
                }

                //****************************************************************************
                //get market list and only process those that have a PanelID
                //****************************************************************************
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Get Market List....";
                cmmApp.UpdateProcessingLog();
                CMM.MediaMonitorMeter.UpdateProcessingLog("Get Preliminary/Release Markets");
                MediaMonitorMarket[] marketList = MediaMonitorMarket.List();
                marketList = Array.FindAll(marketList, x => x.MediaMonitorPanelID > 0);

                //****************************************************************************
                //now filter out the ones that need preliminaries done
                //****************************************************************************
                MediaMonitorMarket[] preliminaryMarketList = null;
                MediaMonitorMarket[] releaseMarketList = null;
                if (demoTest)
                {
                    preliminaryMarketList = Array.FindAll(marketList, x => x.MediaMonitorMarketID == 73);
                    releaseMarketList = Array.FindAll(marketList, x => x.MediaMonitorMarketID == 73);
                }
                else
                {
                    preliminaryMarketList = Array.FindAll(marketList, x => x.WeeklyPreliminaryDownloaded == false);
                    releaseMarketList = Array.FindAll(marketList, x => x.WeeklyReleaseDownloaded == false);
                }

                //****************************************************************************
                //we want to first make sure we have the most recent station log
                //****************************************************************************
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Station List from Media Monitor....";
                cmmApp.UpdateProcessingLog();      
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("Process Station List");
                    CMM.MediaMonitorsWebService.ProcessStationList();
                    MediaMonitorMeter.GetPPMStationList();
                }

                //****************************************************************************
                //get full Media Monitor Station List, and filter out the PPM Stations
                //****************************************************************************
                CMM.MediaMonitorMeter.UpdateProcessingLog("Get Station List");
                CMM.MediaMonitorStation[] mediaMonitorStationList = CMM.MediaMonitorStation.List();
                mediaMonitorStationList = Array.FindAll(mediaMonitorStationList, x => x.PPMStation);
                mediaMonitorStationList = Array.FindAll(mediaMonitorStationList, x => x.MediaMonitorStationID > 0);

                //****************************************************************************
                //process preliminary data
                //****************************************************************************
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Preliminary Market....";
                cmmApp.UpdateProcessingLog();
                CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Preliminary Data");
                if (preliminaryMarketList.Length > 0)
                {
                    processValid = ProcessPreliminaryData(preliminaryMarketList, null, cmmApp, currentStepNumber, totalSteps, demoTest, masterPanelID, mediaMonitorStationList);
                }
               
                //****************************************************************************
                //process release data
                //****************************************************************************
                if (processValid)
                {
                    currentStepNumber++;
                    cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Release Market....";
                    cmmApp.UpdateProcessingLog();
                    CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Release Data");
                    if (releaseMarketList.Length > 0)
                    {
                        processValid = ProcessReleaseData(releaseMarketList, cmmApp, currentStepNumber, totalSteps, demoTest, masterPanelID, mediaMonitorStationList);
                    }
                }

                //****************************************************************************
                //process daily logs
                //****************************************************************************
                if (processValid)
                {
                    currentStepNumber++;
                    cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Daily Logs....";
                    cmmApp.UpdateProcessingLog();
                    CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Daily Logs");
                    //note - Daily Logs are only used for Predictor
                    //note - BIN Meters use Daily Logs
                    processValid = CMM.MediaMonitorMeter.WeeklyProcess.ProcessDailyLogs(cmmApp, 6, totalSteps, masterPanelID, mediaMonitorStationList);
                }

                //****************************************************************************
                //Process the weekly PPM Demo (pulling in the demos from the PPM files)
                //****************************************************************************
                if (processValid)
                {
                    currentStepNumber++;
                    cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Weekly PPM Demo Files....";
                    cmmApp.UpdateProcessingLog();
                    CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Weekly PPM Files");
                    CMM.MediaMonitorMeter.PPMWeeklyDemoData.ProcessWeeklyPPMDemo();
                }

                //****************************************************************************
                //Now that everythign is done let's reload the market information and see what
                //if we can run the reports
                //****************************************************************************
                marketList = MediaMonitorMarket.List();
                marketList = Array.FindAll(marketList, x => x.MediaMonitorPanelID > 0);

                //****************************************************************************
                //Make Sure There is Meter Data
                //****************************************************************************
                #region
                string processMessage = "";
                CMM.NielsenCalendar currentCalendar = CMM.MediaMonitorMeter.CurrentMediaMonitorCalendar();

                for (int counter = 0; counter < preliminaryMarketList.Length; counter++)
                {
                    //dionx
                    CMM.MediaMonitorMarket prelimMarket = preliminaryMarketList[counter];
                    prelimMarket.ValidRecord = false;

                    string localProcessMessage = Validate.ValidMarketData(currentCalendar.NielsenCalendarID, prelimMarket.MediaMonitorMarketID);

                    if (!string.IsNullOrEmpty(localProcessMessage))
                    {
                        processMessage += "<hr>";
                        processMessage += localProcessMessage;
                    }
                }
                if (!string.IsNullOrEmpty(processMessage))
                {
                    processValid = false;
                    Validate.SendEmail(processMessage);

                }
                #endregion

                //****************************************************************************
                //now filter out the ones that need preliminaries done
                //****************************************************************************
                preliminaryMarketList = Array.FindAll(marketList, x => x.WeeklyPreliminaryDownloaded == false);
                releaseMarketList = Array.FindAll(marketList, x => x.WeeklyReleaseDownloaded == false);

                //****************************************************************************
                //if both processes are complete
                //****************************************************************************
                if ((preliminaryMarketList.Length == 0) && (releaseMarketList.Length == 0))
                {
                    //****************************************************************************
                    //Generate Media Monitor Meter Reports
                    //****************************************************************************
                    if (processValid)
                    {
                        currentStepNumber++;
                        cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Create Media Monitor Reports....";
                        cmmApp.UpdateProcessingLog();
                        CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Create Media Monitor Files");
                        ProcessCreateWeeklyMediaMonitorMeterReports(demoTest);
                    }

                    //****************************************************************************
                    //Generate Early Predictors
                    //****************************************************************************
                    if (processValid)
                    {
                        currentStepNumber++;
                        cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Create Nielsen Early Monitor Reports....";
                        cmmApp.UpdateProcessingLog();
                        CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Create Neilsen Early Monitor Reports");

                        CMM.NielsenEarlyMonitorPredictor.CreateWeeklyReports();
                    }

                    //****************************************************************************
                    //generate Media Monitor Format Reports
                    //****************************************************************************
                    if (processValid)
                    {
                        currentStepNumber++;
                        cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Create Media Monitor Format Reports....";
                        cmmApp.UpdateProcessingLog();
                        CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Create Media Monitor Format Reports");

                        CMM.MediaMonitorMeter.FormatReport.ProcessCreateWeeklyMediaMonitorMeterFormatReports(demoTest);
                    }

                    //****************************************************************************
                    //Send out Emails
                    //****************************************************************************
                    if (processValid)
                    {
                        SendOutReportEmails(cmmApp, currentStepNumber, totalSteps, demoTest);
                    }

                    //****************************************************************************
                    //Generate SUMMARY
                    //****************************************************************************
                    if (processValid)
                    {
                        currentStepNumber++;
                        cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process Summary Report....";
                        cmmApp.UpdateProcessingLog();
                        CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Create Summary Report");

                        if (!demoTest)
                        {
                            CMM.MediaMonitorMeter.SummaryReport.ProcessSummaryReport();
                        }
                    }

                    //****************************************************************************
                    //Send out BIN Meter Report
                    //****************************************************************************
                    if (processValid)
                    {
                        currentStepNumber++;
                        cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Process BIN Meter Reports....";
                        cmmApp.UpdateProcessingLog();
                        CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Create BIN Report");

                        if (!demoTest)
                        {
                            CMM.BINMeterReport.SendWeeklyReports();
                        }
                    }


                    //****************************************************************************
                    //Finish Application
                    //****************************************************************************
                    if (processValid)
                    {
                        cmmApp.TagFinishedProcess();
                        cmmApp.CurrentProcessingMessage = "Process Completed";
                        cmmApp.UpdateProcessingLog(true, true);
                        CMM.MediaMonitorMeter.UpdateProcessingLog("PROCESS COMPLETED");
                    }
                    else
                    {
                        cmmApp.TagFinishedProcess();
                        cmmApp.CurrentProcessingMessage = "Process FAILED";
                        cmmApp.UpdateProcessingLog(true, true);
                        CMM.MediaMonitorMeter.UpdateProcessingLog("PROCESS FAILED");
                    }
                }
                else
                {
                    if (processValid)
                    {
                        cmmApp.TagFinishedProcess();
                        cmmApp.CurrentProcessingMessage = "Process Completed - No Reports Created";
                        CMM.MediaMonitorMeter.UpdateProcessingLog("Process Completed - No Reports Created");

                        cmmApp.UpdateProcessingLog(true, true);
                    }
                    else
                    {
                        cmmApp.TagFinishedProcess();
                        cmmApp.CurrentProcessingMessage = "Process FAILED - No Reports Created";
                        CMM.MediaMonitorMeter.UpdateProcessingLog("Process FAILED - No Reports Created");
                        cmmApp.UpdateProcessingLog(true, true);
                    }
                }


            }
            /************************************************************************************************/


            /************************************************************************************************/
            public static void SendOutReportEmails(CMM.CriticalMassMediaApp cmmApp = null, int currentStepNumber= 0, int totalSteps = 0, bool demoTest = false)
            {
                if (cmmApp == null)
                {
                    cmmApp = new CriticalMassMediaApp(204);
                }

                //****************************************************************************
                //Send out  Media Monitor Reports
                //****************************************************************************
                #region
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Send Media Monitor Reports....";
                cmmApp.UpdateProcessingLog();
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("Send Media Monitor Reports");
                    ProcessSendWeeklyMediaMonitorMeterReportEmail(cmmApp, currentStepNumber, totalSteps, demoTest);
                }
                #endregion

                //****************************************************************************
                //Send out the email for Dave
                //****************************************************************************
                #region
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Create Media Monitor Reports for Dave Denver....";
                cmmApp.UpdateProcessingLog();
                CMM.MediaMonitorMeter.UpdateProcessingLog("BEGIN : Report For Dave");
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("Send Media Monitor Reports (Dave Version)");

                    ProcessCreateWeeklyMediaMonitorMeterReportsForDaveDenver(demoTest);
                }
                #endregion

                //****************************************************************************
                //Send out Early Predictor
                //****************************************************************************
                #region
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Send Nielsen Early Monitor Reports....";
                cmmApp.UpdateProcessingLog();
                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.UpdateProcessingLog("Send Early Predictor Reports");

                    CMM.NielsenEarlyMonitorPredictor.SendWeeklyReports(cmmApp, currentStepNumber, totalSteps, demoTest);
                }
                #endregion

                //****************************************************************************
                //Send out Format
                //****************************************************************************
                #region
                currentStepNumber++;
                cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Send Media Monitor Format Reports....";
                cmmApp.UpdateProcessingLog();

                CMM.MediaMonitorMeter.UpdateProcessingLog("Send Format Reports");

                if (!demoTest)
                {
                    CMM.MediaMonitorMeter.FormatReport.ProcessSendWeeklyMediaMonitorMeterReportFormatEmail(demoTest);
                }
                #endregion

            }
            /************************************************************************************************/
            public static void ProcessValidateWeeklySettings()
            {
                //****************************************************************************
                //this will check to see if we need to reset everything and start over for a new weeik
                //****************************************************************************
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-check-download-process");
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            
           
            public static bool ProcessPreliminaryData(MediaMonitorMarket[] mediaMonitorMarketList, NielsenCalendar currentCalendar, CriticalMassMediaApp cmmApp, int stepNum, int totalSteps, bool demoTest, int masterPanelID, CMM.MediaMonitorStation[] mediaMonitorStationList)
            {

                //****************************************************************************
                ///get the current week calendar
                //****************************************************************************
                bool processValid = true;

                //****************************************************************************
                ///get the current week calendar
                //****************************************************************************
                if (currentCalendar == null)
                {
                    currentCalendar = CMM.MediaMonitorMeter.CurrentMediaMonitorCalendar();
                }

                //****************************************************************************
                ///loop through day part list
                //****************************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

                //****************************************************************************
                ///compute total steps
                //****************************************************************************
                int totalDayPartSteps = dayPartList.Length * mediaMonitorMarketList.Length;
                int currentTotalDayPartSteps = 0;

                //****************************************************************************
                //loop through DAY PARTS
                //****************************************************************************
                for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];


                    //-----------------------------------------------------------------------------
                    //Get Day Part MediaMonitor List
                    //-----------------------------------------------------------------------------
                    CMM.MediaMonitorStation[] dayPartMediaMonitoredStationList = Array.FindAll(mediaMonitorStationList, x => x.MediaMonitorStationID > 0);
                    for (int counter = 0; counter < dayPartMediaMonitoredStationList.Length; counter++)
                    {
                        CMM.MediaMonitorStation monitorStation = dayPartMediaMonitoredStationList[counter];
                        monitorStation.MediaMonitorProcessed = false;
                    }
                    //-----------------------------------------------------------------------------
                    //Increment total steps
                    //-----------------------------------------------------------------------------
                    currentTotalDayPartSteps++;

                    //-----------------------------------------------------------------------------
                    //First we will try and run the Master Panel
                    //-----------------------------------------------------------------------------
                    //cmmApp.CurrentProcessingMessage = "Step " + stepNum + " of " + totalSteps + ": Processing Preliminary -  Master Panel | Daypart (" + (dayPartCounter + 1) + " of " + dayPartList.Length + ")";
                    //cmmApp.UpdateProcessingLog();
                    //CMM.MediaMonitorMeter.UpdateProcessingLog("Preliminary Data | Master Panel | Daypart " + dayPart.MediaMonitorName +  " (" + (dayPartCounter + 1) + " of " + dayPartList.Length + ")");
                    //processValid = ProcessWeeklyMasterPanel(currentCalendar, true, dayPart, masterPanelID, dayPartMediaMonitoredStationList);

                    //-----------------------------------------------------------------------------
                    //if we have an error, then abort
                    //-----------------------------------------------------------------------------
                    if (!processValid)
                    {
                        return processValid;
                    }

                    //-----------------------------------------------------------------------------
                    //Filter out stations that weren't processed
                    //-----------------------------------------------------------------------------
                    CMM.MediaMonitorStation[] filteredMediaMonitoredStationList = Array.FindAll(dayPartMediaMonitoredStationList, x => x.MediaMonitorProcessed == false);
                
                    //-----------------------------------------------------------------------------
                    //Now loop through all the markets and mark them as processed
                    //-----------------------------------------------------------------------------
                    for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                    {
                        CMM.MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                        //-----------------------------------------------------------------------------
                        //Let's filter out the stations for the market
                        //-----------------------------------------------------------------------------
                        CMM.MediaMonitorStation[] marketFilteredStations = Array.FindAll(filteredMediaMonitoredStationList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);

                        if (marketFilteredStations.Length > 0)
                        {
                            CMM.MediaMonitorMeter.UpdateProcessingLog("------(" + (marketCounter + 1) + " of " + mediaMonitorMarketList.Length + ") Market Panel (" + mediaMonitorMarket.MediaMonitorMarketName + ") | # Stations " + marketFilteredStations.Length + " | Daypart (" + dayPart.DayPartStandardName + ")");
                            processValid = ProcessWeeklyMarketPanel(mediaMonitorMarket, currentCalendar, true, dayPart, marketFilteredStations);

                            //-----------------------------------------------------------------------------
                            //if we have a problem, then we want to abort the whole process
                            //-----------------------------------------------------------------------------
                            if (!processValid)
                            {
                                return processValid;
                            }
                        }
                    }
                }

                //-----------------------------------------------------------------------------
                //Now loop through all the markets and mark them as processed
                //-----------------------------------------------------------------------------
                for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                {
                    CMM.MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                    //-----------------------------------------------------------------------------
                    //update that the market has been processed
                    //-----------------------------------------------------------------------------
                    mediaMonitorMarket.Update("WeeklyPreliminaryDownloaded", 1);

                }

                return processValid;
            }
            public static bool ProcessReleaseData(MediaMonitorMarket[] mediaMonitorMarketList, CriticalMassMediaApp cmmApp, int currentStep, int totalSteps, bool demoTest, int masterPanelID, CMM.MediaMonitorStation[] mediaMonitorStationList)
            {
                //****************************************************************************
                //create a processing message log
                //****************************************************************************
                bool processValid = true;

                //****************************************************************************
                //if we got this far then we want to continue doing the work
                //****************************************************************************
                //find the end date to find the calendar to process
                string todaysDate = Functions.Today();
                string fromDate = Functions.DateAdd(todaysDate, "month", -13); //last 13 months

                //****************************************************************************
                //reset the station list
                //****************************************************************************
                mediaMonitorStationList = CMM.MediaMonitorMeter.ResetMediaMonitorStation(mediaMonitorStationList);

                //****************************************************************************
                ///loop through the dayparts
                //****************************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();
                for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                    CMM.MediaMonitorMeter.UpdateProcessingLog("Release Data | Master Panel | Daypart " + dayPart.MediaMonitorName + " (" + (dayPartCounter + 1) + " of " + dayPartList.Length + ")");

                    //****************************************************************************
                    ///get the calednars for the last 15 months that would have data available
                    //****************************************************************************
                    NielsenCalendar[] nielsenCalendarList = ListOfCalendarsWithPrimaryData(fromDate, dayPart.TallyDayPartStandardID);
                    for (int calendarCounter = 0; calendarCounter < nielsenCalendarList.Length; calendarCounter++ )
                    {
                        CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[calendarCounter];

                        //-----------------------------------------------------------------------------
                        //Update Log
                        //-----------------------------------------------------------------------------
                        CMM.MediaMonitorMeter.UpdateProcessingLog("Release Data | Master Panel | Daypart " + dayPart.MediaMonitorName + " (" + (dayPartCounter + 1) + " of " + dayPartList.Length + ") | Calendar (" + (calendarCounter + 1) + " of " + nielsenCalendarList.Length + ") | " + Functions.cmm_date(nielsenCalendar.WeekStartDate));

                        //-----------------------------------------------------------------------------
                        //First we will try and run the Master Panel
                        processValid = ProcessWeeklyMasterPanel(nielsenCalendar, false, dayPart, masterPanelID, mediaMonitorStationList);
                        
                        //-----------------------------------------------------------------------------
                        //if we have an error, then abort
                        //-----------------------------------------------------------------------------
                        if (!processValid)
                        {
                            return processValid;
                        }

                        //-----------------------------------------------------------------------------
                        //get a list of all the bad meteres, and only filter out the nielsen calendar
                        //-----------------------------------------------------------------------------
                        CMM.MediaMonitorMeter[] meterList = CMM.MediaMonitorMeter.WeeklyProcess.ListOfMetersWithPrimaryData(fromDate, dayPart.TallyDayPartStandardID);
                        meterList = Array.FindAll(meterList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);

                        //-----------------------------------------------------------------------------
                        //Now loop through all the markets and mark them as processed
                        //-----------------------------------------------------------------------------
                        if (meterList.Length > 0)
                        {
                            for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                            {
                                CMM.MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                                //-----------------------------------------------------------------------------
                                //Filter out the market data
                                //-----------------------------------------------------------------------------
                                CMM.MediaMonitorMeter[] marketMeterList = Array.FindAll(meterList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);
                                CMM.MediaMonitorStation[] marketFilteredStations = Array.FindAll(mediaMonitorStationList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);

                                //-----------------------------------------------------------------------------
                                //update log
                                //-----------------------------------------------------------------------------
                                CMM.MediaMonitorMeter.UpdateProcessingLog("RELEASE Data | Market Panel (" + mediaMonitorMarket.MediaMonitorMarketName + ") | # Records " + marketMeterList.Length);

                                //-----------------------------------------------------------------------------
                                //if we have any meters, lets run them
                                //-----------------------------------------------------------------------------
                                if (marketMeterList.Length > 0)
                                {
                                    processValid = ProcessWeeklyMarketPanel(mediaMonitorMarket, nielsenCalendar, false, dayPart, marketFilteredStations);

                                    //-----------------------------------------------------------------------------
                                    //if we have a problem, then we want to abort the whole process
                                    //-----------------------------------------------------------------------------
                                    if (!processValid)
                                    {
                                        return processValid;
                                    }
                                }
                            }
                        }

                        //-----------------------------------------------------------------------------
                        //get any rogue request for that calendar
                        //-----------------------------------------------------------------------------
                        meterList = CMM.MediaMonitorMeter.WeeklyProcess.ListOfMetersWithPrimaryData(fromDate, dayPart.TallyDayPartStandardID);
                        meterList = Array.FindAll(meterList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                        if (meterList.Length > 0)
                        {
                            for (int meterCounter = 0; meterCounter < meterList.Length; meterCounter++)
                            {
                                CMM.MediaMonitorMeter mediaMonitorMeter = meterList[meterCounter];

                                CMM.MediaMonitorStation mediaMonitorStation = CMM.MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorMeter.MediaMonitorStationID);

                                ProcessWeeklyStation(nielsenCalendar, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorMarketID, false, mediaMonitorStationList, dayPart);

                                //regardless, this will mark it as found
                                mediaMonitorMeter.Update("PreliminaryData", false);
                            }
                        }
                    }
                }



                //-----------------------------------------------------------------------------
                //Now loop through all the markets and mark them as processed
                //-----------------------------------------------------------------------------
                for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                {
                    CMM.MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];
                    mediaMonitorMarket.Update("WeeklyReleaseDownloaded", 1);
                }

                //****************************************************************************
                //return process
                //****************************************************************************
                return processValid;

            }
            public static bool ProcessDailyLogs(CriticalMassMediaApp cmmApp, int stepNumber, int totalSteps, int masterPanelID, CMM.MediaMonitorStation[] mediaMonitorStationList)
            {
                //****************************************************************************
                //variables
                //****************************************************************************
                bool processValid = true;

                //******************************************************************
                //loop through all the dayparts
                //******************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();
                for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                {
                    //****************************************************************************
                    //Get the daypar to work with
                    //****************************************************************************
                    CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                    //****************************************************************************
                    //get a list of calendars that need some love
                    //****************************************************************************
                    NielsenCalendar[] dailyLogCalendarList = DailyLogProcessingGetCalendars(dayPart.TallyDayPartStandardID);

                    //****************************************************************************
                    //Loop through each calendar that we need to process
                    //****************************************************************************
                    for (int calendarCount = 0; calendarCount < dailyLogCalendarList.Length; calendarCount++)
                    {
                        //****************************************************************************
                        //get the calendar to work with
                        //****************************************************************************
                        NielsenCalendar dailyLogCalendar = dailyLogCalendarList[calendarCount];

                        //****************************************************************************
                        //check to see if we are missing data, only do it if we are missing data
                        //1.12.26
                        //****************************************************************************
                        CMM.MediaMonitorMarket[] mediaMonitorMarketInitialCheckList = DailyLogProcessingGetMarkets(dailyLogCalendar.NielsenCalendarID, dayPart.TallyDayPartStandardID);

                        if (mediaMonitorMarketInitialCheckList.Length > 0)
                        {
                            //****************************************************************************
                            //Reset the Station List
                            //****************************************************************************
                            mediaMonitorStationList = CMM.MediaMonitorMeter.ResetMediaMonitorStation(mediaMonitorStationList);

                            //****************************************************************************
                            //update the log
                            //****************************************************************************
                            MediaMonitorMeter.UpdateProcessingLog("Daily Logs | Calendar " + dailyLogCalendar.WriteCalendarDate() + " | " + (calendarCount + 1) + " of " + dailyLogCalendarList.Length + " | Daypart " + dayPart.MediaMonitorName + " (" + (dayPartCounter + 1) + " of " + dayPartList.Length + ")");

                            //****************************************************************************
                            //do the Master Panel first
                            //****************************************************************************
                            processValid = DailyLogProcessingProcessMasterPanel(dailyLogCalendar, dayPart, mediaMonitorStationList, masterPanelID);

                            //-----------------------------------------------------------------------------
                            //if we have an error, then abort
                            //-----------------------------------------------------------------------------
                            if (!processValid)
                            {
                                return processValid;
                            }

                            //-----------------------------------------------------------------------------
                            //Get a list of any markets that still ahve some data missing
                            //-----------------------------------------------------------------------------
                            CMM.MediaMonitorMarket[] mediaMonitorMarketList = DailyLogProcessingGetMarkets(dailyLogCalendar.NielsenCalendarID, dayPart.TallyDayPartStandardID);
                            for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                            {
                                CMM.MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];
                                CMM.Market cmmMarket = new CMM.Market(mediaMonitorMarket.CMMMarketID);

                                CMM.MediaMonitorMeter.UpdateProcessingLog("Process Daily Log | Market Panel (" + cmmMarket.MarketName + ")");
                                processValid = DailyLogProcessingProcessMarketPanel(mediaMonitorMarket, dailyLogCalendar, dayPart);

                                //-----------------------------------------------------------------------------
                                //if we have a problem, then we want to abort the whole process
                                //-----------------------------------------------------------------------------
                                if (!processValid)
                                {
                                    return processValid;
                                }
                            }
                        }
                    }

                } //dayPartCounter


                return processValid;

            }
          
            public static void ProcessCreateWeeklyMediaMonitorMeterReports(bool demoTest)
            {
                //****************************************************************************
                //****************************************************************************
                //this will create the weekly Media Monitor Reports for each market
                //****************************************************************************
                //****************************************************************************

                //****************************************************************************
                //get a list of all Media Monitor Markets and then only those with a panel id
                //which would be PPM stations
                //****************************************************************************
                MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);
                if (!demoTest)
                {
                    mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorReportBuilt == false);
                    mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.WeeklyPreliminaryDownloaded == true);
                    mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.WeeklyReleaseDownloaded == true);
                }
                else
                {
                    mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorMarketID == 73);
                }

                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar currentCalendar = GetMostRecentDataCalendar();

                //****************************************************************************
                //Get the daypart list
                //****************************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

                //****************************************************************************
                //Loop through each market and do some checks to which ones neee to be 
                //genereate
                //****************************************************************************
                for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                {
                    //****************************************************************************
                    //Quick reference and variable to check if we need to generate report
                    //****************************************************************************
                    MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];
                    CMM.Market cmmMarket = new Market(mediaMonitorMarket.CMMMarketID);

                    //****************************************************************************
                    CMM.MediaMonitorMeter.UpdateProcessingLog("--- Create Media Monitor Files | " + cmmMarket.MarketName + " (" + (marketCounter+1) + " of " + mediaMonitorMarketList.Length + ")");

                    //****************************************************************************
                    //Make Sure The Market Folder is empty
                    //****************************************************************************
                    string marketReportFolder = MediaMonitorMeter.Report.GetMarketFolder(cmmMarket);
                    Functions.RemoveDirectory(marketReportFolder, true);

                    //****************************************************************************
                    //generate and update the Market Log that it's been generated
                    //****************************************************************************
                    string monthName = Functions.GetMonthName(currentCalendar.BookMonth);
                    int bookWeek = currentCalendar.BookWeek;
                    int bookYear = currentCalendar.BookYear;

                    //****************************************************************************
                    //loop through the dayparts
                    //****************************************************************************
                    for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                    {
                        CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                        //****************************************************************************
                        //build the market report and store the file name
                        //****************************************************************************
                        MediaMonitorMeter.Report.GenerateReport(currentCalendar, mediaMonitorMarket.MediaMonitorMarketID, dayPart, 0);
                    }

                    //****************************************************************************
                    //Zip Files in the folder
                    //****************************************************************************
                    #region

                    string finalZipFile= MediaMonitorMeter.Report.MediaMonitorMeterZipFolder(cmmMarket, currentCalendar);
                    FileInfo fileInfo = new FileInfo(finalZipFile);

                    string filePath = cmmMarket.MarketID + "\\" + fileInfo.Name;
                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                    fileDownloadLog.Update("ReportID", 0);
                    fileDownloadLog.Update("CriticalMassMediaAppID", CMM.MediaMonitorMeter.WeeklyProcess.CriticalMassMediaAppID);
                    fileDownloadLog.Update("FileName", filePath);
                    #endregion

                    //****************************************************************************
                    //Market Meter as Built
                    //****************************************************************************
                    mediaMonitorMarket.Update("MediaMonitorReportDownloadID", fileDownloadLog.PersonnelFileDownloadID);
                    mediaMonitorMarket.Update("MediaMonitorReportBuilt", true);

                }
            }


            public static void ProcessCreateWeeklyMediaMonitorMeterReportsForDaveDenver(bool demoTest)
            {
                //****************************************************************************
                //****************************************************************************
                //this will create the weekly Media Monitor Reports for each market
                //****************************************************************************
                //****************************************************************************
                int personnelID = 3597; //dave denver
                if (demoTest)
                {
                    personnelID = 36353;
                }


                //****************************************************************************
                //Clean out the folder
                //****************************************************************************
                string personalFolder = MediaMonitorMeter.Report.MediaMonitorPersonalFolder(personnelID);

                //****************************************************************************
                //get a list of all Media Monitor Markets and then only those with a panel id
                //which would be PPM stations
                //****************************************************************************
                MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);

                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar currentCalendar = GetMostRecentDataCalendar();

                //****************************************************************************
                //Get the Mid-6AM Daypart
                //****************************************************************************
                CMM.TallyDayPartStandard dayPart = new TallyDayPartStandard(928);

                //****************************************************************************
                //Loop through each market and do some checks to which ones neee to be 
                //genereate
                //****************************************************************************
                for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                {
                    //****************************************************************************
                    //Quick reference and variable to check if we need to generate report
                    //****************************************************************************
                    MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                    //****************************************************************************
                    //build the market report and store the file name
                    //****************************************************************************                    
                    MediaMonitorMeter.Report.GenerateReport(currentCalendar,mediaMonitorMarket.MediaMonitorMarketID, dayPart, personnelID);
                }

                //****************************************************************************
                //Zip Files in the folder
                //****************************************************************************
                #region

                string finalZipFile = MediaMonitorMeter.Report.MediaMonitorMeterZipPersonnalFolder(currentCalendar, personnelID);
                FileInfo fileInfo = new FileInfo(finalZipFile);

                CMM.CriticalMassMediaApp cmmAppPersonal = new CriticalMassMediaApp(265);
                string filePath = fileInfo.Name;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(personnelID);
                fileDownloadLog.Update("ReportID", 0);
                fileDownloadLog.Update("CriticalMassMediaAppID", cmmAppPersonal.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", filePath);

                //reload
                fileDownloadLog = new FileDownloadLog(fileDownloadLog.PersonnelFileDownloadID);
                string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "44 Markets Report", personnelID);

                #endregion


                //****************************************************************************
                //Send Out Email
                //****************************************************************************
                CMM.Email email = new Email(Email.CONNECT, 343);
                CMM.Personnel personnel = new Personnel(personnelID);
                email.To = personnel.Email;

                string bookYear = currentCalendar.BookYear.ToString();
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);
                string bookWeek = currentCalendar.BookWeek.ToString();

                email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", bookYear);
                email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", bookWeek);

                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[YEAR]", bookYear);
                email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", bookWeek);

                email.Message = Functions.cmm_replace(email.Message, "[SINGLE_FILE]", downloadLink);

                email.CriticalMassMediaAppID = cmmAppPersonal.CriticalMassMediaAppID;
                email.Send();

            }


            public static void ProcessSendWeeklyMediaMonitorMeterReportEmail(CMM.CriticalMassMediaApp cmmApp, int currentStepNumber, int totalSteps, bool demoTest = false)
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
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorReportBuilt);
                int numReportsBuilt = mediaMonitorMarketList.Length;

                //****************************************************************************
                //now figure out what reports were built and how many
                //****************************************************************************
                if (!demoTest)
                {
                    mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorReportSent == false);
                }

                //****************************************************************************
                //only send emails if all reports are done
                //****************************************************************************
                if ((numTotalMarkets != numReportsBuilt) || (mediaMonitorMarketList.Length == 0))
                {
                    return;
                }
                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar currentCalendar = GetMostRecentDataCalendar();
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);
                int bookWeek = currentCalendar.BookWeek;
                int bookYear = currentCalendar.BookYear;

                //***********************************************************
                //Get list of users who are supposed to get the reports
                //***********************************************************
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
                    permissionList = CMM.MediaMonitorMeter.ConnectAccess.MarketReportPermissionList();
                }

                //***********************************************************
                //loop through each user
                //***********************************************************
                for (int personnelCounter = 0; personnelCounter < permissionList.Length; personnelCounter++)
                {
                    Console.WriteLine(personnelCounter + " of " + permissionList.Length);

                    //***********************************************************
                    //quick reference to the user and variable to store the report links
                    //***********************************************************
                    CMM.Personnel personnel = permissionList[personnelCounter];
                    string reportLinks = "";

                    //***********************************************************
                    //Update Log
                    //***********************************************************
                    cmmApp.CurrentProcessingMessage = "Step " + currentStepNumber + " of " + totalSteps + ": Send Media Monitor Reports | Personnel (" + (personnelCounter + 1) + " of " + permissionList.Length + ")";
                    cmmApp.UpdateProcessingLog();


                    //***********************************************************
                    //Create Zip Folder
                    //***********************************************************
                    CMM.CriticalMassMediaApp appMediaMonitor = new CriticalMassMediaApp(MediaMonitorMeter.CriticalMassMediaAppID);

                    #region
                    string individualFilePath = Globals.ClientSaveAsPath();
                    individualFilePath += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(individualFilePath);

                    individualFilePath += appMediaMonitor.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(individualFilePath);

                    //need to clear out the folder
                    Functions.RemoveDirectory(individualFilePath, true);

                    //recreate the folder
                    Functions.DirectoryCreate(individualFilePath);
                    #endregion

                    string zipPath = Globals.ClientSaveAsPath();
                    zipPath += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(zipPath);

                    zipPath += appMediaMonitor.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(zipPath);

                    string bookPath = currentCalendar.BookYear + "_" + Functions.cmm_leadingZeros(currentCalendar.BookMonth,2) + "_Wk" + currentCalendar.BookWeek;
                    zipPath += bookPath + "\\";
                    Functions.DirectoryCreate(zipPath);
                    
                    string finalZipFinalFileName = individualFilePath ;
                    finalZipFinalFileName += "Media_Monitor_All_Files_" + bookPath + ".zip";

                    //***********************************************************
                    //get permission list for that user
                    //***********************************************************
                    MediaMonitorMarket[] mediaMonitorMarketPermissionList = ConnectAccess.MediaMonitorMarketPermissionList(personnel);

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
                        //loop through all the Media monitor markets
                        //***********************************************************
                        for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                        {
                            //***********************************************************
                            //quick variable reference
                            //***********************************************************
                            MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];
                            CMM.Market cmmMarket = new Market(mediaMonitorMarket.CMMMarketID);

                            //***********************************************************
                            //check to see if we found the Media Monitor Market
                            //***********************************************************
                            if (permssionMarket.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID)
                            {
                                //***********************************************************
                                //make sure there is a file name that we can attach
                                //***********************************************************
                                if (mediaMonitorMarket.MediaMonitorReportDownloadID > 0)
                                {
                                    //get the file log and it's path
                                    CMM.FileDownloadLog downloadLog = new FileDownloadLog(mediaMonitorMarket.MediaMonitorReportDownloadID);
                                    string fullDownloadPath = downloadLog.FilePath();

                                    //get file info information
                                    FileInfo fileInfo = new FileInfo(fullDownloadPath);

                                    //get the fullpath names
                                    string copyZipFileName = zipPath + fileInfo.Name;

                                    //copy the folder to the local folder
                                    Functions.FileCopy(fileInfo.FullName, copyZipFileName, false);
                                    
                                    //create the link for the email
                                    reportLinks += downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, cmmMarket.MarketName + " Report", personnel.PersonnelID);
                                    reportLinks += "<br>";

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
                        Functions.RemoveDirectory(zipPath);

                        //***********************************************************
                        //build the download log
                        //***********************************************************
                        CMM.FileDownloadLog zipDownloadLog = new CMM.FileDownloadLog();
                        zipDownloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);  //personnel id =0 so that it will download for everyone

                        FileInfo zipFileInfo = new FileInfo(finalZipFinalFileName);

                        zipDownloadLog.CriticalMassMediaAppID = MediaMonitorMeter.CriticalMassMediaAppID;
                        zipDownloadLog.Update("CriticalMassMediaAppID", zipDownloadLog.CriticalMassMediaAppID);

                        zipDownloadLog.FileName = zipFileInfo.Name;
                        zipDownloadLog.Update("FileName", zipDownloadLog.FileName);


                        string singleFileLink = zipDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Single File Zip", personnel.PersonnelID);


                        CMM.Email email = new Email(Email.CONNECT, 213);
                        email.To = personnel.Email;
                        email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", bookYear);
                        email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                        email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[YEAR]", bookYear);
                        email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                        email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", reportLinks);
                        email.Message = Functions.cmm_replace(email.Message, "[SINGLE_FILE]", singleFileLink);
                        email.CriticalMassMediaAppID = MediaMonitorMeter.WeeklyProcess.CriticalMassMediaAppID;                       
                        email.Send();
                    }                   
                }


                #endregion

                //***********************************************************
                //loop through each market and market them as being sent
                //***********************************************************
                if (!demoTest)
                {

                    for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                    {
                        //***********************************************************
                        //quick variable reference
                        //***********************************************************
                        MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                        //***********************************************************
                        //update the report is sent
                        //***********************************************************
                        mediaMonitorMarket.Update("MediaMonitorReportSent", true);
                    }
                }

            }



            /************************************************************************************************/

            /************************************************************************************************/
            /********************              PRELIMINARY/RELEASE PROCESSES        *************************/
            /************************************************************************************************/
            public static NielsenCalendar[] MarketReleaseCalendarAllData(int mediaMonitorMarketID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "MediaMonitorMarket.MarketReleaseCalendar()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-release-calendar-history-by-market-all-data");
                    data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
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

                return list;
            }
            public static NielsenCalendar[] MarketReleaseCalendar(int mediaMonitorMarketID, bool preliminaryData)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "MediaMonitorMarket.MarketReleaseCalendar()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-release-calendar-history-by-market");
                    data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
                    data.AddParam("@PreliminaryData", Functions.CBoolToNumber(preliminaryData));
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

                return list;
            }
            /************************************************************************************************/


            /************************************************************************************************/
            /********************                       DAILY LOG PROCESSES         *************************/
            /************************************************************************************************/
            public static NielsenCalendar[] DailyLogProcessingGetCalendars(int dayPartID)
            {
                //****************************************************************************
                //This will return all the calendars that have some data that needs love
                //****************************************************************************

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.DailyLogProcessingGetCalendars()";

                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-daily-log-calendars");
                    data.AddParam("@TallyDayPartStandardID", dayPartID);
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

            public static NielsenCalendar[] DION_DELETE_DailyLogProcessingGetCalendars()
            {
                //****************************************************************************
                //This will return all the calendars that we have data for, but we don't 
                //have Daily Log Data for
                //****************************************************************************

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.GetCalendarsForDailyLogProcessing()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-get-calendars-for-daily-logs");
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
            public static MediaMonitorMarket[] DailyLogProcessingGetMarkets(int nielsenCalendarID, int dayPartID)
            {
                //****************************************************************************
                //This will return all the markets for a specific calendara that doesn't 
                //have daily log data
                //****************************************************************************

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediaMonitorMarket[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.GetMarketsForDailyLogProcessing()";

                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-get-markets-for-daily-logs-by-calendar-with-daypart");
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    data.AddParam("@TallyDayPartStandardID", dayPartID);
                    dt = data.GetData(true, localFunction);
                    list = new MediaMonitorMarket[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediaMonitorMarket();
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
            public static MediaMonitorMeter[] DailyLogProcessingGetStations(int nielsendCalendarID, int mediaMonitorMarketID, int dayPartID)
            {
                //****************************************************************************
                //This will return a list of all meters that may not have made it through the
                //market based and need to be rund
                //****************************************************************************

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediaMonitorMeter[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.DailyLogProcessingGetStations()";

                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-daily-logs-by-station");
                    data.AddParam("@NielsenCalendarID", nielsendCalendarID);
                    data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
                    data.AddParam("@TallyDayPartStandardID", dayPartID);
                    dt = data.GetData(true, localFunction);
                    list = new MediaMonitorMeter[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediaMonitorMeter();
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
            /************************************************************************************************/
            public static bool DailyLogProcessingProcessMasterPanel(NielsenCalendar releaseCalendar, CMM.TallyDayPartStandard dayPart, CMM.MediaMonitorStation[] mediaMonitorStationList, int masterPanelID)
            {
                //******************************************************************
                //set up variables
                //******************************************************************              
                DataSet dataSet = null;
                DataTable dataTable = null;
                bool processValid = true;

                //******************************************************************
                //loop through for 7 days one for each day of week
                //******************************************************************
                for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                {
                    string fieldName = "";


                    //******************************************************************
                    //based on the day counter, set the day of week field to update
                    //******************************************************************
                    switch (dayCounter)
                    {
                        case 0:
                            fieldName = "ThursdayValue";
                            break;
                        case 1:
                            fieldName = "FridayValue";
                            break;
                        case 2:
                            fieldName = "SaturdayValue";
                            break;
                        case 3:
                            fieldName = "SundayValue";
                            break;
                        case 4:
                            fieldName = "MondayValue";
                            break;
                        case 5:
                            fieldName = "TuesdayValue";
                            break;
                        case 6:
                            fieldName = "WednesdayValue";
                            break;
                    }

                    CMM.MediaMonitorMeter.UpdateProcessingLog("-------" + fieldName);

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string processDate = Functions.DateAdd(releaseCalendar.WeekStartDate, "d", dayCounter);

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, masterPanelID, 0, processDate, processDate, dayPart);
                    if (!string.IsNullOrEmpty(webCallProcessingMessage))
                    {
                        CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | DAILY PROCESSING LOG | " + webCallProcessingMessage);
                        processValid = false;
                        return processValid;
                    }

                    //******************************************************************
                    //make sure we havea  dataset
                    //******************************************************************
                    if (dataSet != null)
                    {
                        string xmlData = dataSet.GetXml();

                        //******************************************************************
                        //the table will always be the first one
                        //******************************************************************
                        dataTable = dataSet.Tables[0];
                        int numRecords = dataTable.Rows.Count;

                        //******************************************************************
                        //if there are no records to process then send back message
                        //******************************************************************
                        if (numRecords == 0)
                        {
                            CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | DAILY PROCESSING LOG | NO RECORDS PROCESSED");
                            processValid = false;
                            return processValid;
                        }

                        //******************************************************************
                        //otherwise we are good to go so let's process and update the 
                        //record
                        //******************************************************************
                        for (int itemCounter = 0; itemCounter < numRecords; itemCounter++)
                        {
                            DataRow dataRow = dataTable.Rows[itemCounter];

                            //******************************************************************
                            //pull in the data from the webservice
                            //******************************************************************
                            int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                            string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                            double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                            //******************************************************************
                            //Get MediaMonitorStation
                            //******************************************************************
                            CMM.MediaMonitorStation mediaMonitorStation = CMM.MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorStationID);

                            //******************************************************************
                            //find the record for we want to update based on Station, Market, Calendar
                            //******************************************************************
                            MediaMonitorMeter mediaMonitorMeter = new MediaMonitorMeter(mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorMarketID, releaseCalendar.NielsenCalendarID, dayPart.TallyDayPartStandardID);

                            //******************************************************************
                            //if record is found, then update it based on the current day of 
                            //week field
                            //******************************************************************
                            if (mediaMonitorMeter.MediaMonitorMeterID > 0)
                            {
                                mediaMonitorMeter.Update(fieldName, avgPanelists);

                                mediaMonitorStationList = CMM.MediaMonitorMeter.MarkMediaMonitorStationFound(mediaMonitorStationList, mediaMonitorMeter.MediaMonitorStationID);
                            }
                        }
                    }
                }

                //******************************************************************
                //return processing message if one exists
                //******************************************************************
                return processValid;
            }
            public static bool DailyLogProcessingProcessMarketPanel(MediaMonitorMarket mediaMonitorMarket, NielsenCalendar releaseCalendar, CMM.TallyDayPartStandard dayPart)
            {
                //******************************************************************
                //set up variables
                //******************************************************************              
                DataSet dataSet = null;
                DataTable dataTable = null;
                bool processValid = true;

                //******************************************************************
                //loop through for 7 days one for each day of week
                //******************************************************************
                for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                {
                    string fieldName = "";

                    //******************************************************************
                    //based on the day counter, set the day of week field to update
                    //******************************************************************
                    switch (dayCounter)
                    {
                        case 0:
                            fieldName = "ThursdayValue";
                            break;
                        case 1:
                            fieldName = "FridayValue";
                            break;
                        case 2:
                            fieldName = "SaturdayValue";
                            break;
                        case 3:
                            fieldName = "SundayValue";
                            break;
                        case 4:
                            fieldName = "MondayValue";
                            break;
                        case 5:
                            fieldName = "TuesdayValue";
                            break;
                        case 6:
                            fieldName = "WednesdayValue";
                            break;
                    }

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string processDate = Functions.DateAdd(releaseCalendar.WeekStartDate, "d", dayCounter);

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, mediaMonitorMarket.MediaMonitorPanelID, 0, processDate, processDate, dayPart);
                    if (!string.IsNullOrEmpty(webCallProcessingMessage))
                    {
                        processValid = false;
                        CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | DAILY LOG MARKET PANEL (" + mediaMonitorMarket.MediaMonitorMarketName + ") | " + webCallProcessingMessage);
                        return processValid;
                    }

                    //******************************************************************
                    //make sure we have a dataset
                    //******************************************************************
                    if (dataSet != null)
                    {
                        string dataXML = dataSet.GetXml();

                        //******************************************************************
                        //the table will always be the first one
                        //******************************************************************
                        dataTable = dataSet.Tables[0];
                        int numRecords = dataTable.Rows.Count;

                        //******************************************************************
                        //if there are no records to process then send back message
                        //******************************************************************
                        if (numRecords == 0)
                        {
                            processValid = false;
                            CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | DAILY LOG MARKET PANEL (" + mediaMonitorMarket.MediaMonitorMarketName + ") | NO RECORDS PROCESSED");
                            return processValid;
                        }

                        //******************************************************************
                        //otherwise we are good to go so let's process and update the 
                        //record
                        //******************************************************************
                        for (int itemCounter = 0; itemCounter < numRecords; itemCounter++)
                        {
                            DataRow dataRow = dataTable.Rows[itemCounter];

                            //******************************************************************
                            //pull in the data from the webservice
                            //******************************************************************
                            int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                            string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                            double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                            //******************************************************************
                            //find the record for we want to update based on Station, Market, Calendar
                            //******************************************************************
                            MediaMonitorMeter mediaMonitorMeter = new MediaMonitorMeter(mediaMonitorStationID, mediaMonitorMarket.MediaMonitorMarketID, releaseCalendar.NielsenCalendarID, dayPart.TallyDayPartStandardID);

                            //******************************************************************
                            //if record is found, then update it based on the current day of 
                            //week field
                            //******************************************************************
                            if (mediaMonitorMeter.MediaMonitorMeterID > 0)
                            {
                                mediaMonitorMeter.Update(fieldName, avgPanelists);
                            }
                        }
                    }
                }

                //****************************************************************************
                //after all is done, there might be some rogue stations (meters) out there tha need
                //processing for that market
                //****************************************************************************
                MediaMonitorMeter[] meterDataList = DailyLogProcessingGetStations(releaseCalendar.NielsenCalendarID, mediaMonitorMarket.MediaMonitorMarketID, dayPart.TallyDayPartStandardID);

                //****************************************************************************
                //loop through each meter record and process it, and make not that it's not in panel
                //****************************************************************************
                for (int meterCounter = 0; meterCounter < meterDataList.Length; meterCounter++)
                {
                    MediaMonitorMeter mediaMonitor = meterDataList[meterCounter];
                    CMM.MediaMonitorStation mediaMonitorStation = MediaMonitorStation.GetByStationID(mediaMonitor.MediaMonitorStationID);

                    //upudate the market with missing stations
                    CMM.MediaMonitorMarket tempMediaMonitorMarket = new MediaMonitorMarket(mediaMonitorMarket.MediaMonitorMarketID);
                    string missingPanel = tempMediaMonitorMarket.MissingStationsInPanel;
                    missingPanel += mediaMonitorStation.StationCalls;
                    tempMediaMonitorMarket.Update("MissingStationsInPanel", missingPanel);

                    //Process Meter
                    DailyLogProcessingProcessMeter(mediaMonitor, dayPart);
                }

                //******************************************************************
                //Make sure all values are updated to -2, where it's -1 for Market/Calendar Combo
                //******************************************************************
                CMM.MediaMonitorMeter.DailyLogProcessingSetDataNotFound(releaseCalendar.NielsenCalendarID, mediaMonitorMarket.MediaMonitorMarketID, dayPart.TallyDayPartStandardID);
            
                //******************************************************************
                //return processing message if one exists
                //******************************************************************
                return processValid;
            }
            public static string DailyLogProcessingProcessMeter(MediaMonitorMeter mediaMonitorMeter, CMM.TallyDayPartStandard dayPart)
            {
                //******************************************************************
                //set up variables
                //******************************************************************              
                DataSet dataSet = null;
                DataTable dataTable = null;
                string processingMessage = "";

                //******************************************************************
                //Need to get the calendar of the record
                //******************************************************************
                NielsenCalendar releaseCalendar = new NielsenCalendar(mediaMonitorMeter.NielsenCalendarID);

                //******************************************************************
                //loop through for 7 days one for each day of week
                //******************************************************************
                for (int dayCounter = 0; dayCounter < 7; dayCounter++)
                {
                    string fieldName = "";

                    //******************************************************************
                    //based on the day counter, set the day of week field to update
                    //******************************************************************
                    switch (dayCounter)
                    {
                        case 0:
                            fieldName = "ThursdayValue";
                            break;
                        case 1:
                            fieldName = "FridayValue";
                            break;
                        case 2:
                            fieldName = "SaturdayValue";
                            break;
                        case 3:
                            fieldName = "SundayValue";
                            break;
                        case 4:
                            fieldName = "MondayValue";
                            break;
                        case 5:
                            fieldName = "TuesdayValue";
                            break;
                        case 6:
                            fieldName = "WednesdayValue";
                            break;
                    }

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string processDate = Functions.DateAdd(releaseCalendar.WeekStartDate, "d", dayCounter);

                    //******************************************************************
                    //using the WeekStartDate (Thursday), compute the next processing date
                    //******************************************************************
                    string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, 0, mediaMonitorMeter.MediaMonitorStationID, processDate, processDate, dayPart);
                    if (!string.IsNullOrEmpty(webCallProcessingMessage))
                    {
                        processingMessage += webCallProcessingMessage + "<br>";
                    }

                    //******************************************************************
                    //make sure we have a dataset
                    //******************************************************************
                    if (dataSet != null)
                    {
                        string dataXML = dataSet.GetXml();

                        //******************************************************************
                        //the table will always be the first one
                        //******************************************************************
                        dataTable = dataSet.Tables[0];
                        int numRecords = dataTable.Rows.Count;

                        //******************************************************************
                        //if there are no records to process then send back message
                        //******************************************************************
                        if (numRecords == 0)
                        {
                            processingMessage += "No Records Processed<br>";
                            return processingMessage;
                        }

                        //******************************************************************
                        //otherwise we are good to go so let's process and update the 
                        //record
                        //******************************************************************
                        for (int itemCounter = 0; itemCounter < numRecords; itemCounter++)
                        {
                            DataRow dataRow = dataTable.Rows[itemCounter];

                            //******************************************************************
                            //pull in the data from the webservice
                            //******************************************************************
                            int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                            string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                            double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                            //******************************************************************
                            //if record is found, then update it based on the current day of 
                            //week field
                            //******************************************************************
                            mediaMonitorMeter.Update(fieldName, avgPanelists);
                        }
                    }
                }

                //******************************************************************
                //return processing message if one exists
                //******************************************************************
                return processingMessage;
            }
            /************************************************************************************************/






           
            
            /************************************************************************************************/

            /************************************************************************************************/
            /********************           MEDIA MONITOR WEB CALL PROCESSES        *************************/
            /************************************************************************************************/
            public static bool ProcessWeeklyMasterPanel(NielsenCalendar releaseCalendar, bool preliminaryData, CMM.TallyDayPartStandard dayPart, int masterPanelID, CMM.MediaMonitorStation[] mediaMonitorStationList)
            {

                //******************************************************************
                //set up variables
                //******************************************************************
                #region
                DataSet dataSet = null;
                DataTable dataTable = null;
                bool processSuccessful = true;
                #endregion

                //******************************************************************
                //reference the web call and get the data
                //******************************************************************
                #region
                string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, masterPanelID, 0, releaseCalendar.WeekStartDate, releaseCalendar.WeekEndDate, dayPart);
                if (!string.IsNullOrEmpty(webCallProcessingMessage))
                {
                    processSuccessful = false;
                    CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR - Process Weekly Master Panel | " + webCallProcessingMessage);
                    return processSuccessful;
                }

                //******************************************************************
                //make sure we have a dataset
                //******************************************************************
                if (dataSet != null)
                {
                    //******************************************************************
                    //if we didn't have an error the table will always be the first one
                    //******************************************************************
                    dataTable = dataSet.Tables[0];
                    int numRecords = dataTable.Rows.Count;

                    //******************************************************************
                    //if there are no records to process then send back message
                    //******************************************************************
                    if (numRecords == 0)
                    {
                        processSuccessful = false;
                        CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR - Process Weekly Master Panel | No Records Processed");
                        return processSuccessful;
                    }

                    //******************************************************************
                    //If we have records, we are good to go so let's add the record
                    //******************************************************************
                    for (int itemCounter = 0; itemCounter < numRecords; itemCounter++)
                    {
                        DataRow dataRow = dataTable.Rows[itemCounter];

                        //pull in the data from the webservice
                        int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                        string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                        double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                        //find a reference to the station so we can get the format id
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorStationID, stationCalls);

                        if (preliminaryData)
                        {
                            //add to the database
                            MediaMonitorMeter addMediaMonitorMeters = new MediaMonitorMeter();
                            addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                            addMediaMonitorMeters.StationCalls = stationCalls;
                            addMediaMonitorMeters.AvgPanelists = avgPanelists;
                            addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                            addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                            addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                            addMediaMonitorMeters.PreliminaryData = preliminaryData;
                            addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                            addMediaMonitorMeters.Add();                                                                                   
                        }
                        else
                        {
                            //update
                            MediaMonitorMeter addMediaMonitorMeters = new MediaMonitorMeter();
                            addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                            addMediaMonitorMeters.StationCalls = stationCalls;
                            addMediaMonitorMeters.AvgPanelists = avgPanelists;
                            addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                            addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                            addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                            addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                            addMediaMonitorMeters.PreliminaryData = preliminaryData;
                            addMediaMonitorMeters.Update();

                        }

                        //******************************************************************
                        //Validate stations that were processed
                        //******************************************************************
                        for (int stationCounter = 0; stationCounter < mediaMonitorStationList.Length; stationCounter++)
                        {
                            CMM.MediaMonitorStation mmStation = mediaMonitorStationList[stationCounter];

                            if (mmStation.MediaMonitorStationID == mediaMonitorStationID)
                            {
                                mmStation.MediaMonitorProcessed = true;
                                break;
                            }
                        }
                    }
                }

                #endregion


                //return processing message if one exists
                return processSuccessful;
            }

            public static bool ProcessWeeklyMarketPanel(MediaMonitorMarket mediaMonitorMarket, NielsenCalendar releaseCalendar, bool preliminaryData, CMM.TallyDayPartStandard dayPart, CMM.MediaMonitorStation[] mediaMonitorMarketStationList)
            {

                //******************************************************************
                //set up variables
                //******************************************************************
                #region
                DataSet dataSet = null;
                DataTable dataTable = null;
                bool processSuccessful = true;
                #endregion

                //******************************************************************
                //reference the web call and get the data
                //******************************************************************
                #region
                string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, mediaMonitorMarket.MediaMonitorPanelID, 0, releaseCalendar.WeekStartDate, releaseCalendar.WeekEndDate, dayPart);
                if (!string.IsNullOrEmpty(webCallProcessingMessage))
                {
                    processSuccessful = false;
                    CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | MARKET PANEL | " + mediaMonitorMarket.MediaMonitorMarketName + " | " + webCallProcessingMessage);
                    return processSuccessful;
                }

                //******************************************************************
                //make sure we have a dataset
                //******************************************************************
                if (dataSet != null)
                {
                    //******************************************************************
                    //the table will always be the first one
                    //******************************************************************
                    dataTable = dataSet.Tables[0];
                    int numRecords = dataTable.Rows.Count;
                    int numValidRecords = 0;

                    //******************************************************************
                    //if there are no records to process then send back message
                    //******************************************************************
                    if (numRecords == 0)
                    {
                        processSuccessful = false;
                        CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | MARKET PANEL | " + mediaMonitorMarket.MediaMonitorMarketName + " | No Records");
                        return processSuccessful;
                    }

                    //******************************************************************
                    //otherwise we are good to go so let's add the record
                    //******************************************************************
                    for (int itemCounter = 0; itemCounter < numRecords; itemCounter++)
                    {
                        DataRow dataRow = dataTable.Rows[itemCounter];

                        //pull in the data from the webservice
                        int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                        string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                        double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                        //find a reference to the station so we can get the format id
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorMarketStationList, mediaMonitorStationID, stationCalls);

                        if (mediaMonitorStation.MediaMonitorStationID > 0)
                        {

                            if (preliminaryData)
                            {
                                //add to the database
                                MediaMonitorMeter addMediaMonitorMeters = new MediaMonitorMeter();
                                addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                                addMediaMonitorMeters.StationCalls = stationCalls;
                                addMediaMonitorMeters.AvgPanelists = avgPanelists;
                                addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                                addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                                addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                                addMediaMonitorMeters.PreliminaryData = preliminaryData;
                                addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                addMediaMonitorMeters.Add();
                                if (addMediaMonitorMeters.MediaMonitorMeterID > 0)
                                {
                                    //loop through the market list and mark the station as processed
                                    for (int marketStationCounter = 0; marketStationCounter < mediaMonitorMarketStationList.Length; marketStationCounter++)
                                    {
                                        MediaMonitorStation marketMediaMonitorStation = mediaMonitorMarketStationList[marketStationCounter];
                                        if (marketMediaMonitorStation.MediaMonitorStationID == mediaMonitorStationID)
                                        {
                                            marketMediaMonitorStation.MediaMonitorProcessed = true;
                                        }
                                    }
                                    //we are good to go
                                }
                                else
                                {
                                    CMM.MediaMonitorMeter.UpdateProcessingLog("ERROR | MARKET PANEL | " + mediaMonitorMarket.MediaMonitorMarketName + " | Problem adding " + stationCalls + "; MediaMonitorStationID(" + mediaMonitorStationID + "); Start Date (" + Functions.cmm_date(releaseCalendar.WeekStartDate) + "); End Date (" + Functions.cmm_date(releaseCalendar.WeekEndDate) + ")<br>");
                                }

                                if (avgPanelists > 0)
                                {
                                    numValidRecords++;
                                }
                            }
                            else
                            {

                                //update
                                MediaMonitorMeter addMediaMonitorMeters = new MediaMonitorMeter();
                                addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                                addMediaMonitorMeters.StationCalls = stationCalls;
                                addMediaMonitorMeters.AvgPanelists = avgPanelists;
                                addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                                addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                                addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                                addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                addMediaMonitorMeters.Update();

                                //loop through the market list and mark the station as processed
                                for (int marketStationCounter = 0; marketStationCounter < mediaMonitorMarketStationList.Length; marketStationCounter++)
                                {
                                    MediaMonitorStation marketMediaMonitorStation = mediaMonitorMarketStationList[marketStationCounter];
                                    if (marketMediaMonitorStation.MediaMonitorStationID == mediaMonitorStationID)
                                    {
                                        marketMediaMonitorStation.ValidRecord = true;
                                    }
                                }

                                if (avgPanelists > 0)
                                {
                                    numValidRecords++;
                                }

                            }
                        }
                    }
                }

                //******************************************************************
                //after we have processed all the records, let's filter out any stations in the market that might not be in the list
                //filter out the station by the current maraket - only for Preliminary
                //******************************************************************
                #region
                if (preliminaryData)
                {

                    mediaMonitorMarketStationList = Array.FindAll(mediaMonitorMarketStationList, x => x.MediaMonitorProcessed == false);
                    for (int marketStationCounter = 0; marketStationCounter < mediaMonitorMarketStationList.Length; marketStationCounter++)
                    {
                        MediaMonitorStation marketMediaMonitorStation = mediaMonitorMarketStationList[marketStationCounter];

                        //only do where station > 0
                        if (marketMediaMonitorStation.MediaMonitorStationID > 0)
                        {
                            ProcessWeeklyStation(releaseCalendar, marketMediaMonitorStation.MediaMonitorStationID, mediaMonitorMarket.MediaMonitorMarketID, preliminaryData, mediaMonitorMarketStationList, dayPart);
                        }
                    }
                }
                #endregion

                #endregion

                //******************************************************************
                //return processing message if one exists
                //******************************************************************
                return processSuccessful;
            }
            public static void ProcessWeeklyStation(NielsenCalendar releaseCalendar, int processMediaMonitorStationID, int mediaMonitorMarketID, bool preliminaryData, MediaMonitorStation[] mediaMonitorStationList, TallyDayPartStandard dayPart)
            {
                //******************************************************************
                //set up variables
                //******************************************************************
                #region
                DataSet dataSet = null;
                DataTable dataTable = null;
                string processingMessage = "";
                #endregion

                //******************************************************************
                //pull the date for the station
                //******************************************************************
                string webCallProcessingMessage = MediaMonitorsWebService.GetMediaMonitorMeterLog(ref dataSet, 0, processMediaMonitorStationID, releaseCalendar.WeekStartDate, releaseCalendar.WeekEndDate, dayPart);

                //******************************************************************
                //make sure we have a dataset
                //******************************************************************
                if (dataSet != null)
                {
                    //the table will always be the first one
                    dataTable = dataSet.Tables[0];
                    int numRecords = dataTable.Rows.Count;

                    //******************************************************************
                    //if there are no records to process then send back message
                    //******************************************************************
                    if (numRecords == 0)
                    {
                        //MediaMonitorMeter.UpdateProcessingLog("ERROR | PRELIMINARY DATA | STATION | NO DATA RRECORDS = 0 | " + processMediaMonitorStationID);
                        return;
                    }

                    //******************************************************************
                    //process records
                    //******************************************************************
                    for (int itemCounter = 0; itemCounter < dataTable.Rows.Count; itemCounter++)
                    {
                        DataRow dataRow = dataTable.Rows[itemCounter];

                        //pull in the data from the webservice
                        int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                        string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);
                        double avgPanelists = CMM.Functions.cmm_csng(dataRow.ItemArray[2]);

                        //add to the database
                        MediaMonitorMeter addMediaMonitorMeters = new MediaMonitorMeter();

                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorStationID, stationCalls);

                        if (preliminaryData)
                        {
                            addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                            addMediaMonitorMeters.StationCalls = stationCalls;
                            addMediaMonitorMeters.AvgPanelists = avgPanelists;
                            addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                            addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                            addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                            addMediaMonitorMeters.PreliminaryData = preliminaryData;
                            addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                            addMediaMonitorMeters.Add();
                            if (addMediaMonitorMeters.MediaMonitorMeterID > 0)
                            {
                                //we are good to go
                            }
                            else
                            {
                                processingMessage += "Problem adding MediaMonitorStationID (" + mediaMonitorStationID + "); Start Date (" + Functions.cmm_date(releaseCalendar.WeekStartDate) + "); End Date (" + Functions.cmm_date(releaseCalendar.WeekEndDate) + ")<br>";
                            }
                        }
                        else
                        {
                            addMediaMonitorMeters.MediaMonitorStationID = mediaMonitorStationID;
                            addMediaMonitorMeters.StationCalls = stationCalls;
                            addMediaMonitorMeters.AvgPanelists = avgPanelists;
                            addMediaMonitorMeters.MediaMonitorFormatID = mediaMonitorStation.MediaMonitorFormatID;
                            addMediaMonitorMeters.NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                            addMediaMonitorMeters.MediaMonitorMarketID = mediaMonitorStation.MediaMonitorMarketID;
                            addMediaMonitorMeters.PreliminaryData = preliminaryData;
                            addMediaMonitorMeters.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                            addMediaMonitorMeters.Update();

                        }

                    }

                }
                else
                {
                    MediaMonitorMeter.UpdateProcessingLog("ERROR | PRELIMINARY DATA | STATION | NO DATA RETURN | " + processMediaMonitorStationID);
                }

                    return;
            }
           
            /************************************************************************************************/

            /************************************************************************************************/
            public static NielsenCalendar[] ListFromDate(string fromDate)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.ListFromDate()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-ppm-calendar-list-by-date");
                    data.AddParam("@FromDate", fromDate);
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

            public static NielsenCalendar[] ListOfCalendarsWithPrimaryData(string fromDate, int tallyDaypartStandardID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenCalendar[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.ListFromDatePrimaryData()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-calendar-list-primary-data-daypart");
                    data.AddParam("@TallyDayPartStandardID", tallyDaypartStandardID);
                    data.AddParam("@FromDate", fromDate);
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
            public static MediaMonitorMeter[] ListOfMetersWithPrimaryData(string fromDate, int tallyDaypartStandardID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediaMonitorMeter[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendar.ListOfMetersWithPrimaryData()";

                try
                {

                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-log-list-primary-data-daypart");
                    data.AddParam("@TallyDayPartStandardID", tallyDaypartStandardID);
                    data.AddParam("@FromDate", fromDate);
                    dt = data.GetData(true, localFunction);
                    list = new MediaMonitorMeter[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediaMonitorMeter();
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

            /************************************************************************************************/


            public static NielsenCalendar ComputeStationPercentages(NielsenCalendar releaseCalendar)
            {
                double totalMarketValue = 0;
               
                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = releaseCalendar.MediaMonitorMeterData[meterCounter];

                    totalMarketValue += meterData.AvgPanelists;
                }

                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = releaseCalendar.MediaMonitorMeterData[meterCounter];

                    double averagePercent = Functions.cmm_divide(meterData.AvgPanelists, totalMarketValue);
                    meterData.AvgPanelistsPercentage = averagePercent;
                }
                
                return releaseCalendar;
            }
        }
        /************************************************************************************************/
        /************************************************************************************************/
        public class ShareTotals
        {
            public double TotalAvgPanelist = 0;
            public double TotalPercent = 0;

            public ShareTotals() { }

            public static double ComputeValues(ref MediaMonitorMeter[] totalMeterData, ref MediaMonitorFormat[] formatList)
            {
                //get the total of panelists for the whole calendar
                double grandTotalPanelists = ComputeTotalAvgPanelist(totalMeterData);

                //loop through all the formats
                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    MediaMonitorFormat mediaMonitorFormat = formatList[formatCounter];
                    mediaMonitorFormat.ValidRecord = false;
                    mediaMonitorFormat.ShareTotal.TotalAvgPanelist = 0;
                    mediaMonitorFormat.ShareTotal.TotalPercent = 0;

                    int numStations = 0;

                    //get the meter data for that format
                    MediaMonitorMeter[] formatMeterDataList = Array.FindAll(totalMeterData, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                    if (formatMeterDataList.Length > 0)
                    {
                        mediaMonitorFormat.ValidRecord = true;

                        //compute the amount for the format
                        double formatTotalAvgPanelists = ComputeTotalAvgPanelist(formatMeterDataList);
                        mediaMonitorFormat.ShareTotal.TotalAvgPanelist = formatTotalAvgPanelists;
                        mediaMonitorFormat.ShareTotal.TotalPercent = Functions.cmm_divide(formatTotalAvgPanelists, grandTotalPanelists);

                        for (int stationCounter = 0; stationCounter < formatMeterDataList.Length; stationCounter++)
                        {
                            numStations++;
                            MediaMonitorMeter stationMeterData = formatMeterDataList[stationCounter];
                            MediaMonitorMeter masterStationRecord = MediaMonitorMeter.Find(totalMeterData, stationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                            masterStationRecord.AvgPanelistsPercentage = Functions.cmm_divide(masterStationRecord.AvgPanelists, grandTotalPanelists);
                            mediaMonitorFormat.AvgPanelistsPercentage = mediaMonitorFormat.AvgPanelistsPercentage  + masterStationRecord.AvgPanelistsPercentage;
                        }
                    }

                    double formatPanelistAverage = Functions.cmm_divide(mediaMonitorFormat.ShareTotal.TotalAvgPanelist, numStations);
                    mediaMonitorFormat.FormatAveragePanelist = formatPanelistAverage;
                    mediaMonitorFormat.AvgPanelistsPercentage = Functions.cmm_divide(mediaMonitorFormat.AvgPanelistsPercentage, numStations);
                }

                //after formats are done, the we want to soert 
                formatList = Array.FindAll(formatList, x => x.ValidRecord == true);
                formatList = formatList.OrderByDescending(a => a.ShareTotal.TotalAvgPanelist).ToList().ToArray();
                
                return grandTotalPanelists;
            }

            public static double ComputeTotalAvgPanelist(MediaMonitorMeter[] totalMeterData)
            {
                double grandTotalAvgPanelist = 0;

                for (int totalCounter = 0; totalCounter < totalMeterData.Length; totalCounter++)
                {
                    MediaMonitorMeter meterData = totalMeterData[totalCounter];
                    grandTotalAvgPanelist += meterData.AvgPanelists;

                }

                return grandTotalAvgPanelist;
            }
        }

        public class OwnerTotals
        {
            public int OwnerID = 0;
            public string OwnerName = "ZZZZZZ";
            public int NumStations = 0;
            public int ShowOrder = 0;
            public double Total6Plus = 0;
            public double Total1834 = 0;
            public double Total1849 = 0;
            public double Total2554 = 0;

            public bool ValidRecord = false;

            public OwnerTotals() { }
        }


        public class SummaryReport
        {
            /************************************************************************************************/
            public const int CriticalMassMediaAppID = 263;
            /************************************************************************************************/

            /************************************************************************************************/
            public static string GetPersonnelSummaryPath(CMM.CriticalMassMediaApp fileApp, int personnelID, bool cleanFolder)
            {
                string folderPath = "";

                //get user folder
                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                //get app folder path
                folderPath += fileApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                //if we want to clean the folder,
                if (cleanFolder)
                {
                    Functions.RemoveDirectory(folderPath, true);
                    Functions.DirectoryCreate(folderPath);
                }

                return folderPath;
            }

            public static string GetPersonnelSummaryZipPath(CMM.CriticalMassMediaApp fileApp, int personnelID, bool cleanFolder)
            {
                string folderPath = GetPersonnelSummaryPath(fileApp, personnelID, false);

                //create the zip folder
                folderPath += "zip\\";
                Functions.DirectoryCreate(folderPath);

                //return the folder path
                return folderPath;
            }
            public static string GetSummaryFullPath(CMM.CriticalMassMediaApp fileApp, NielsenCalendar currentCalendar, int personnelID, CMM.TallyDayPartStandard dayPart)
            {
                try
                {
                    /* get the user folder path (don't remove) */
                    string folderPath = GetPersonnelSummaryPath(fileApp, personnelID, false);

                    /* get the zip folder */
                    folderPath += "zip\\";
                    Functions.DirectoryCreate(folderPath);

                    //get month name
                    string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

                    //get file name
                    string fileName = "Media_Monitor_Meter_Summary_" + dayPart.MediaMonitorName + "_" + monthName + "_" + currentCalendar.BookYear + "_Week_" + currentCalendar.BookWeek;
                    fileName += ".xlsx";

                    //build final path and send it back
                    string fullPath = folderPath + fileName;
                    return fullPath;
                }
                catch
                {
                }

                return "";
            }
            public static string GetSummaryZipFileName(NielsenCalendar currentCalendar)
            {
                //get month name
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

                //build the file name
                string zipFileName = "Media_Monitor_Meter_Summary_" + monthName + "_" + currentCalendar.BookYear + "_Week_" + currentCalendar.BookWeek;
                zipFileName += ".zip";


                return zipFileName;
            }

            /************************************************************************************************/

            /************************************************************************************************/
            public static void ProcessSummaryReport(bool demoTest = false)
            {
                //****************************************************************************
                //****************************************************************************
                //this will create the summary report and send it out
                //****************************************************************************
                //****************************************************************************
                GlobalSettings globalSetting = new GlobalSettings();

                //****************************************************************************
                //get market list and only process those that have a PanelID
                //****************************************************************************
                MediaMonitorMarket[] marketList = MediaMonitorMarket.List();
                marketList = Array.FindAll(marketList, x => x.MediaMonitorPanelID > 0);

                //****************************************************************************
                //now filter out the ones that need preliminaries done
                //****************************************************************************
                MediaMonitorMarket[] preliminaryMarketList = Array.FindAll(marketList, x => x.WeeklyPreliminaryDownloaded == false);

                //****************************************************************************
                //if we have more than one market still to process then don't run
                //****************************************************************************
                if ((preliminaryMarketList.Length > 0) && (!demoTest))
                {
                    return;
                }
                

                //****************************************************************************
                //get a list of the people who are going to get teh summary email
                //****************************************************************************
                Personnel[] personelList = null;

                if (demoTest)
                {
                    personelList = new Personnel[1];
                    personelList[0] = new Personnel(36353);
                }
                else
                {
                    personelList = CMM.MediaMonitorMeter.ConnectAccess.SummaryReportPermissionList();

                }

                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar currentCalendar = GetMostRecentDataCalendar();
                int bookYear = currentCalendar.BookYear;
                int bookWeek = currentCalendar.BookWeek;
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

                //****************************************************************************
                //the file download app
                //****************************************************************************
                CMM.CriticalMassMediaApp fileApp = new CriticalMassMediaApp(MediaMonitorMeter.SummaryReport.CriticalMassMediaAppID);

                //****************************************************************************
                //Get the day part list
                //****************************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

                //****************************************************************************
                //loop through each user
                //****************************************************************************
                for (int personnelCounter = 0; personnelCounter < personelList.Length; personnelCounter++)
                {
                    Personnel personnel = personelList[personnelCounter];

                    //get the user folder and clean out hte folder
                    string personnelFolder = GetPersonnelSummaryPath(fileApp, personnel.PersonnelID, true);

                    //****************************************************************************
                    //loop through the day parts and build each file
                    //****************************************************************************
                    for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                    {
                        CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                        //create the file for that daypart
                        GenerateSummaryExcel(currentCalendar, personnel.PersonnelID, dayPart, fileApp);
                    }


                    //****************************************************************************
                    //now let's zip up
                    //****************************************************************************
                    string zipFileName = ZipSummaryFiles(currentCalendar, personnel.PersonnelID, fileApp);

                    //****************************************************************************
                    //build th edownload file
                    //****************************************************************************
                    FileInfo fileInfo = new FileInfo(zipFileName);

                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = fileApp.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = fileInfo.Name;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    //****************************************************************************
                    //send out the email
                    //****************************************************************************
                    CMM.Email email = new Email(Email.CONNECT, 214);
                    email.To = personnel.Email;
                    email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", bookYear);
                    email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                    email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", bookWeek);

                    email.Message = Functions.cmm_replace(email.Message, "[YEAR]", bookYear);
                    email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                    email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", bookWeek);

                    email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                    email.CriticalMassMediaAppID = fileApp.CriticalMassMediaAppID;
                    email.Send();


                }


                //****************************************************************************
                //update the log
                //****************************************************************************
                if (!demoTest)
                {
                    globalSetting.Update("GlobalSettingValue", "getdate()");
                }
            }
            /************************************************************************************************/


            /************************************************************************************************/
            public static string ZipSummaryFiles(CMM.NielsenCalendar nielsenCalendar, int personnelID, CMM.CriticalMassMediaApp fileApp)
            {
                string zipFolder = GetPersonnelSummaryZipPath(fileApp, personnelID, false);
                string zipFileName = GetSummaryZipFileName(nielsenCalendar);

                //get the destination folder
                string reportDestinationFolder = GetPersonnelSummaryPath(fileApp, personnelID, false);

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
            public static void GenerateSummaryExcel(NielsenCalendar currentCalendar, int personnelID, CMM.TallyDayPartStandard dayPart, CMM.CriticalMassMediaApp fileApp)
            {

                string fullPath = GetSummaryFullPath(fileApp, currentCalendar, personnelID, dayPart);
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;

                MediaMonitorStation[] stationList = MediaMonitorStation.List();
                stationList = Array.FindAll(stationList, x => x.PPMStation == true);

                NielsenCalendar[] releaseCalendarList = NielsenCalendar.ListDescendingWeekAscending();
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.MediaMonitorMarket[] mediaMonitorMarketList = CMM.MediaMonitorMarket.List();
                mediaMonitorMarketList = Array.FindAll(mediaMonitorMarketList, x => x.MediaMonitorPanelID > 0);

                for (int counter = 0; counter < mediaMonitorMarketList.Length; counter++)
                {
                    MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[counter];

                    for (int cmmCounter = 0; cmmCounter < cmmMarketList.Length; cmmCounter++)
                    {
                        CMM.Market cmmMarket = cmmMarketList[cmmCounter];

                        if (cmmMarket.MarketID == mediaMonitorMarket.CMMMarketID)
                        {
                            //dion...simplify so it's not called every time
                            CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

                            mediaMonitorMarket.MarketRank = nielsenMarket.NielsenMarketRank;
                        }
                    }
                }
                mediaMonitorMarketList = mediaMonitorMarketList.OrderBy(a => a.MarketRank).ToList().ToArray();


                releaseCalendarList = NielsenCalendar.SetValidRecord(releaseCalendarList, false);
                int numWeekCounter = 0;
                bool weekFound = false;

                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                    //10.20.25 - add filter on Full Book
                    if (releaseCalendar.BookWeek != 99)
                    {
                        if (releaseCalendar.NielsenCalendarID == currentCalendar.NielsenCalendarID)
                        {
                            weekFound = true;
                        }

                        if (weekFound)
                        {
                            if (numWeekCounter < 8)
                            {
                                releaseCalendar.ValidRecord = true;
                                numWeekCounter++;
                            }
                        }
                    }
                }

                releaseCalendarList = Array.FindAll(releaseCalendarList, x => x.ValidRecord == true);

                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                }

                Array.Reverse(releaseCalendarList);

                //****************************************************************************************
                //initialize the file
                //****************************************************************************************
                #region
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                #endregion;

                //****************************************************************************************
                //****************************************   Summary     ********************************
                //****************************************************************************************
                #region
                worksheetCounter++;
                string tabName = "Summary";
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(2, 2);
                #endregion

                //****************************************************************************************
                //***** HEADERES
                //**************************************************************************************** 
                rowIndex = -1;
                columnIndex = -1;

                rowIndex++;

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "MediaMonitorMeterHeaderBlack");

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "MediaMonitorMeterHeaderBlack");

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "MediaMonitorMeterHeaderBlack");

                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                    string writeDate = Functions.cmm_date(releaseCalendar.WeekStartDate);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeDate, "center", "MediaMonitorMeterHeaderBlack");
                }

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Group", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Market", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 175);

                for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];
                    string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);

                    string writeHeader = monthName + " " + releaseCalendar.BookYear + " Wk " + releaseCalendar.BookWeek;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeHeader, "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 140);

                }

                for (int marketCounter = 0; marketCounter < mediaMonitorMarketList.Length; marketCounter++)
                {
                    MediaMonitorMarket mediaMonitorMarket = mediaMonitorMarketList[marketCounter];

                    MediaMonitorStation[] marketStationList = Array.FindAll(stationList, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);
                    bool marketWritten = false;



                    for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                    {
                        NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                        releaseCalendar.MediaMonitorMeterData = null;
                        releaseCalendar.MediaMonitorMeterData = MediaMonitorMeter.GetData(releaseCalendar.NielsenCalendarID, mediaMonitorMarket.MediaMonitorMarketID, dayPart.TallyDayPartStandardID);
                        MediaMonitorMeter.WeeklyProcess.ComputeStationPercentages(releaseCalendar);
                    }

                    for (int stationCounter = 0; stationCounter < marketStationList.Length; stationCounter++)
                    {
                        string stationStyle = "MediaMonitorMeterCellLightBlackFont";

                        MediaMonitorStation mediaMonitorStation = marketStationList[stationCounter];
                        CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                        if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            // stationStyle = "MediaMonitorMeterCellLightRedFont";
                        }

                        rowIndex++;
                        columnIndex = -1;

                        //group
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "market", stationStyle);

                        if (!marketWritten)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorMarket.MediaMonitorMarketName, "market", stationStyle);
                            marketWritten = true;
                        }
                        else
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "market", stationStyle);
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.WriteStationName() + " Mtr Avg", "", stationStyle);

                        for (int calendarCounter = 0; calendarCounter < releaseCalendarList.Length; calendarCounter++)
                        {
                            NielsenCalendar releaseCalendar = releaseCalendarList[calendarCounter];

                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterData, mediaMonitorStation.MediaMonitorStationID, mediaMonitorStation.MediaMonitorFormatID);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationMeterData.AvgPanelistsPercentage, "percent-one-decimal", stationStyle);

                        }
                    }

                }





                cmmExcelFile.Save();

            }
            /************************************************************************************************/


        }


        public class FormatReport
        {
            /************************************************************************************************/
            public const int CriticalMassMediaAppID = 264;
            /************************************************************************************************/


            /*************************************************************************/
            public static string GetServerFormatFolder(MediaMonitorFormat mediaMonitorFormat, bool cleanFolder)
            {
                string folderPath = "";

                //get global setting for the format folders
                folderPath = GlobalSettings.GetValue(427);
                Functions.DirectoryCreate(folderPath);

                //get id folder
                folderPath += mediaMonitorFormat.MediaMonitorFormatID + "\\";
                Functions.DirectoryCreate(folderPath);

                if (cleanFolder)
                {
                    Functions.RemoveDirectory(folderPath, true);
                    Functions.DirectoryCreate(folderPath);
                }

                return folderPath;

            }
            public static string GetServerFormatZipFolder(MediaMonitorFormat mediaMonitorFormat)
            {
                string formatFolder = GetServerFormatFolder(mediaMonitorFormat, false);

                formatFolder += "zip\\";
                Functions.DirectoryCreate(formatFolder);

                return formatFolder;
            }
            public static string GetFormatFullPathName(MediaMonitorFormat mediaMonitorFormat, NielsenCalendar nielsenCalendar, CMM.TallyDayPartStandard dayPart)
            {
                try
                {
                    //get the zip folder to put the files
                    string zipFolder = GetServerFormatZipFolder(mediaMonitorFormat);


                    //clean the format name here and get other field names
                    string formatName = Functions.CleanFileName(mediaMonitorFormat.MediaMonitorFormatName);
                    string monthName = Functions.GetMonthName(nielsenCalendar.BookMonth);
                    string sundaysDate = Functions.cmm_sundaysDate(Functions.DateAdd(nielsenCalendar.WeekEndDate, "d", 4));
                    int monthNumbe = Functions.GetMonthNumber(sundaysDate);
                    int dayNumber = Functions.GetDayOfMonth(sundaysDate);
                    int yearNumber = Functions.GetYear(sundaysDate);
                    string dayPartName = dayPart.MediaMonitorName;


                    //build the file name
                    string fileName = formatName + " Avg Meter Share " + dayPartName + " " + Functions.cmm_leadingZeros(monthNumbe, 2) + "-" + Functions.cmm_leadingZeros(dayNumber, 2) + "-" + yearNumber.ToString();
                    fileName += ".xlsx";
                    fileName = Functions.CleanFileNameForDownload(fileName);

                    //attach to the folder
                    string fullZipFolderPath = zipFolder + fileName;

                    return fullZipFolderPath;
                }
                catch
                {
                }

                return "";
            }
            /*************************************************************************/


            public static void ResetMediaMonitorFormatSettings()
            {
                //****************************************************************************
                //this will reset the format settings
                //****************************************************************************
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-report-format-reset");
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }

            public static void ProcessCreateWeeklyMediaMonitorMeterFormatReports(bool demoTest = false)
            {
                //****************************************************************************
                //****************************************************************************
                //this will create the weekly Media Monitor Reports for each format
                //****************************************************************************
                //****************************************************************************

                //****************************************************************************
                //get a list of all Media Monitor Format and then only do those that have
                //RunWeeklyReport as True
                //****************************************************************************
                MediaMonitorFormat[] mediaMonitorFormatList = MediaMonitorFormat.List();
                mediaMonitorFormatList = Array.FindAll(mediaMonitorFormatList, x => x.RunWeeklyReport);

                //****************************************************************************
                //reset all values
                //****************************************************************************
                if (!demoTest)
                {
                    ResetMediaMonitorFormatSettings();
                }

                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar reportCalendar = GetMostRecentDataCalendar();

                //****************************************************************************
                //Get DayPartList
                //****************************************************************************
                CMM.TallyDayPartStandard[] dayPartList = CMM.MediaMonitorMeter.GetDayPartList();

                //****************************************************************************
                //Get Appe
                //****************************************************************************
                CMM.CriticalMassMediaApp fileApp = new CriticalMassMediaApp(FormatReport.CriticalMassMediaAppID);

                //****************************************************************************
                //Loop through each market and do some checks to which ones neee to be 
                //genereate
                //****************************************************************************
                for (int formatCounter = 0; formatCounter < mediaMonitorFormatList.Length; formatCounter++)
                {
                    //****************************************************************************
                    //Quick reference and variable to check if we need to generate report
                    //****************************************************************************
                    MediaMonitorFormat mediaMonitorFormat = mediaMonitorFormatList[formatCounter];

                    //****************************************************************************
                    //Message Update
                    //****************************************************************************
                    CMM.MediaMonitorMeter.UpdateProcessingLog("--- " + mediaMonitorFormat.MediaMonitorFormatName + " | (" + (formatCounter+1) + " of " + mediaMonitorFormatList.Length + ")");

                    //****************************************************************************
                    //Get The Server Forlder and clea it out
                    //****************************************************************************
                    GetServerFormatFolder(mediaMonitorFormat, true);

                    //****************************************************************************
                    //Loop Through the Day Parts
                    //****************************************************************************
                    for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                    {
                        CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];

                        //****************************************************************************
                        //build the market report and store the file name
                        //****************************************************************************
                        GenerateFormatReport(reportCalendar, mediaMonitorFormat.MediaMonitorFormatID, dayPart, demoTest);
                    }

                    //****************************************************************************
                    //Update Reports have been built
                    //****************************************************************************
                    if (!demoTest)
                    {
                        mediaMonitorFormat.Update("MediaMonitorReportBuilt", true);
                        mediaMonitorFormat.Update("MediaMonitorReportLastCreated", "getdate()");
                    }

                    //****************************************************************************
                    //ZIP up file
                    //****************************************************************************
                    string zipFileName = ZipFormatFiles(reportCalendar, mediaMonitorFormat, fileApp);

                    //****************************************************************************
                    //build th edownload file
                    //****************************************************************************
                    FileInfo fileInfo = new FileInfo(zipFileName);
                    string fileName = fileInfo.Name;

                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(0);

                    downloadLog.CriticalMassMediaAppID = fileApp.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = fileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    downloadLog.CriticalMassMediaAppID = CMM.MediaMonitorMeter.FormatReport.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    string downloadPath = mediaMonitorFormat.MediaMonitorFormatID + "\\" + fileName;
                    downloadLog.FileName = downloadPath;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    mediaMonitorFormat.Update("PersonnelFileDownloadID", downloadLog.PersonnelFileDownloadID);
                }
            }

            /*************************************************************************/
            public static string GetFormatZipFileName(NielsenCalendar currentCalendar, CMM.MediaMonitorFormat mediaMonitorFormat)
            {
                //get month name
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);

                //build the file name
               string zipFileName = mediaMonitorFormat.MediaMonitorFormatName + "_Avg_Meter_Share_" + monthName + "_" + currentCalendar.BookYear + "_Week_" + currentCalendar.BookWeek;
                zipFileName += ".zip";

                zipFileName = Functions.CleanFileName(zipFileName);

                return zipFileName;
            }
            public static string ZipFormatFiles(CMM.NielsenCalendar nielsenCalendar, CMM.MediaMonitorFormat mediaMonitorFormat, CMM.CriticalMassMediaApp fileApp)
            {
                string zipFolder = GetServerFormatZipFolder(mediaMonitorFormat);
                string zipFileName = GetFormatZipFileName(nielsenCalendar, mediaMonitorFormat);

                //get the destination folder
                string reportDestinationFolder = GetServerFormatFolder(mediaMonitorFormat, false);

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



            public static void ProcessSendWeeklyMediaMonitorMeterReportFormatEmail(bool demoTest = false)
            {
                //****************************************************************************
                //****************************************************************************
                //this will generate and send out the email to everyone who needs it
                //****************************************************************************
                //****************************************************************************
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(CMM.MediaMonitorMeter.FormatReport.CriticalMassMediaAppID);

                //****************************************************************************
                //get a list of all Media Monitor Formats and then only those that we want to
                //send
                //****************************************************************************
                MediaMonitorFormat[] mediaMonitorFormatList = MediaMonitorFormat.List();
                mediaMonitorFormatList = Array.FindAll(mediaMonitorFormatList, x => x.RunWeeklyReport);
                int numTotalFormats = mediaMonitorFormatList.Length;

                //****************************************************************************
                //now figure out what reports were built and how many
                //****************************************************************************
                mediaMonitorFormatList = Array.FindAll(mediaMonitorFormatList, x => x.MediaMonitorReportBuilt);
                int numReportsBuilt = mediaMonitorFormatList.Length;

                //****************************************************************************
                //now figure out what reports were built and how many
                //****************************************************************************
                if (!demoTest)
                {
                    mediaMonitorFormatList = Array.FindAll(mediaMonitorFormatList, x => x.MediaMonitorReportSent == false);
                }


                //****************************************************************************
                //only send emails if all reports are done
                //****************************************************************************
                if ((numTotalFormats != numReportsBuilt) || (mediaMonitorFormatList.Length == 0))
                {
                    return;
                }
                //****************************************************************************
                //Get the weeks current calendar
                //****************************************************************************
                NielsenCalendar currentCalendar = GetMostRecentDataCalendar();
                string monthName = Functions.GetMonthName(currentCalendar.BookMonth);
                int bookWeek = currentCalendar.BookWeek;
                int bookYear = currentCalendar.BookYear;

                //***********************************************************
                //Get list of users who are supposed to get the reports
                //***********************************************************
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
                    permissionList = CMM.MediaMonitorMeter.ConnectAccess.FormatReportPermissionList();
                }

                //***********************************************************
                //loop through each user
                //***********************************************************
                for (int personnelCounter = 0; personnelCounter < permissionList.Length; personnelCounter++)
                {
                    //***********************************************************
                    //quick reference to the user and variable to store the report links
                    //***********************************************************
                    CMM.Personnel personnel = permissionList[personnelCounter];
                    string reportLinks = "";

                    //***********************************************************
                    //get permission list for that user
                    //***********************************************************
                    MediaMonitorMarket[] mediaMonitorMarketPermissionList = ConnectAccess.MediaMonitorMarketPermissionList(personnel);

                    //***********************************************************
                    //loop through all the Media monitor format
                    //***********************************************************
                    for (int formatCounter = 0; formatCounter < mediaMonitorFormatList.Length; formatCounter++)
                    {
                        //***********************************************************
                        //quick variable reference
                        //***********************************************************
                        MediaMonitorFormat mediaMonitorFormat = mediaMonitorFormatList[formatCounter];

                        //***********************************************************
                        //make sure there is a file name that we can attach
                        //***********************************************************
                        if (mediaMonitorFormat.PersonnelFileDownloadID > 0)
                        {
                            CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(mediaMonitorFormat.PersonnelFileDownloadID);

                            //create the link
                            reportLinks += fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, mediaMonitorFormat.MediaMonitorFormatName + " Report");
                            reportLinks += "<br>";

                        }
                    }


                    //***********************************************************
                    //Send out the email 
                    //***********************************************************
                    if (!string.IsNullOrEmpty(reportLinks))
                    {
                        CMM.Email email = new Email(Email.CONNECT, 238);
                        email.To = personnel.Email;
                        email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", bookYear);
                        email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", monthName);
                        email.Subject = Functions.cmm_replace(email.Subject, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[YEAR]", bookYear);
                        email.Message = Functions.cmm_replace(email.Message, "[MONTH]", monthName);
                        email.Message = Functions.cmm_replace(email.Message, "[WEEK_NUM]", bookWeek);

                        email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", reportLinks);
                        email.CriticalMassMediaAppID = MediaMonitorMeter.FormatReport.CriticalMassMediaAppID;
                        email.Send();
                    }
                }


                #endregion

                //***********************************************************
                //loop through each market and market them as being sent
                //***********************************************************
                if (!demoTest)
                {
                    for (int formatCounter = 0; formatCounter < mediaMonitorFormatList.Length; formatCounter++)
                    {
                        //***********************************************************
                        //quick variable reference
                        //***********************************************************
                        MediaMonitorFormat mediaMonitorFormat = mediaMonitorFormatList[formatCounter];

                        //***********************************************************
                        //update the report is sent
                        //***********************************************************
                        mediaMonitorFormat.Update("MediaMonitorReportSent", true);
                    }
                }

            }


            public static void GenerateExcelFormat(MediaMonitorMeter.Report mediaMonitorReport, CMM.TallyDayPartStandard dayPart)
            {
                MediaMonitorFormat mediaMonitorFormat = mediaMonitorReport.MediaMonitorFormat;

                string fullPath = "";
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;
                string currentWeekHeader = "";
                string previousWeekHeader = "";
                string currentWeekDateRange = "";

                string currentMonthHeader = "";
                string previousMonthHeader = "";
                string previousWeekDateRange = "";

                string currentYearWeekHeader = "";
                string previousYearWeekHeader = "";

                string writeStyleName = "";

                MediaMonitorMeter[] stationMeterDataList = null;
                MediaMonitorMeter[] filteredData = null;

                //current calendar will always be the first one (ZERO INDEX)
                NielsenCalendar currentCalendar = mediaMonitorReport.NielsenCalendar[0];
                currentWeekHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " Week " + currentCalendar.BookWeek;
                currentMonthHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " " + currentCalendar.BookYear;
                currentYearWeekHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " Week " + currentCalendar.BookWeek;
                currentWeekDateRange = Functions.cmm_date(currentCalendar.WeekStartDate) + "-" + Functions.cmm_date(currentCalendar.WeekEndDate);

                NielsenCalendar previousWeekCalendar = mediaMonitorReport.NielsenCalendar[1];
                previousWeekHeader = Functions.GetMonthName(previousWeekCalendar.BookMonth) + " Week " + previousWeekCalendar.BookWeek;
                previousWeekDateRange = Functions.cmm_date(previousWeekCalendar.WeekStartDate) + "-" + Functions.cmm_date(previousWeekCalendar.WeekEndDate);

                NielsenCalendar previousMonthCalendar = mediaMonitorReport.NielsenCalendar[4];
                previousMonthHeader = Functions.GetMonthName(previousMonthCalendar.BookMonth) + " " + previousMonthCalendar.BookYear;

                NielsenCalendar previousWeekYearCalendar = mediaMonitorReport.NielsenCalendar[52];
                previousYearWeekHeader = Functions.GetMonthName(previousWeekYearCalendar.BookMonth) + " Week " + previousWeekYearCalendar.BookWeek;

                //get the meeters
                MediaMonitorMeter[] currentDataList = currentCalendar.MediaMonitorMeterDataFormat;


                //****************************************************************************************
                //initialize the file
                //****************************************************************************************
                #region
                fullPath = GetFormatFullPathName(mediaMonitorFormat, currentCalendar, dayPart);
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                #endregion;

                //****************************************************************************************
                //****************************************    % TAB      ********************************
                //****************************************************************************************
                #region
                #region
                worksheetCounter++;
                string tabName = mediaMonitorFormat.MediaMonitorFormatName;
                tabName = Functions.CleanFileName(tabName);
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(5, 3);
                #endregion

                //****************************************************************************************
                //***** HEADERS
                //****************************************************************************************
                #region
                //build the information box
                #region
                cmmExcelFile.MergeColumnData(0, 0, 3, mediaMonitorFormat.MediaMonitorFormatName, "", "");
                cmmExcelFile.MergeColumnData(1, 0, 3, "As reported " + Report.WriteDate(Functions.Today()), "", "");
                string writeDayPart = dayPart.MediaMonitorName;
                cmmExcelFile.MergeColumnData(2, 0, 3, "Total Week, Thur-Wed, " + writeDayPart, "", "");
                #endregion

                //set columns cell width
                #region
                cmmExcelFile.SetCellWidth(0, 0, 100); //station
                cmmExcelFile.SetCellWidth(0, 1, 200); //Market
                cmmExcelFile.SetCellWidth(0, 2, 300); //owner

                cmmExcelFile.SetCellWidth(0, 3, 15); //Blank

                //weekly summary
                cmmExcelFile.SetCellWidth(0, 4, 155);
                cmmExcelFile.SetCellWidth(0, 5, 155);

                cmmExcelFile.SetCellWidth(0, 6, 15); //blank

                //month summary
                cmmExcelFile.SetCellWidth(0, 7, 155);
                cmmExcelFile.SetCellWidth(0, 8, 155);

                cmmExcelFile.SetCellWidth(0, 9, 15); //Blank (J)

                //Year to Year summary
                cmmExcelFile.SetCellWidth(0, 10, 155);
                cmmExcelFile.SetCellWidth(0, 11, 155);

                cmmExcelFile.SetCellWidth(0, 12, 15); //Blank
                #endregion

                //Weekly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 4, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 4, 2, "Weekly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 4, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 5, "Last Week", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 4, currentWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 5, previousWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 4, currentWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 5, previousWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Monthly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 7, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.MergeColumnData(1, 7, 2, "Monthly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 7, "This Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 8, "Last Month", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 7, currentMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 8, previousMonthHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 7, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 8, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Year to Year Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 10, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 10, 2, "Year To Year", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 10, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 11, "This Week Last Year", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 10, currentYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 11, previousYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 10, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 11, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //weekly headers (start at Column 13 M)
                columnIndex = 13;
                #region
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar calendarHistory = mediaMonitorReport.NielsenCalendar[calendarCounter];

                    string monthYearHeader = Functions.GetMonthName(calendarHistory.BookMonth) + " " + calendarHistory.BookYear;
                    string weekHeader = " Week " + calendarHistory.BookWeek;

                    cmmExcelFile.WriteCellData(3, columnIndex, monthYearHeader, "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(4, columnIndex, weekHeader, "center", "MediaMonitorMeterHeaderBlack");

                    //set the cell wideth
                    cmmExcelFile.SetCellWidth(3, columnIndex, 125);

                    //increase for the next one if needed
                    columnIndex++;

                }
                #endregion

                //Station header
                #region
                cmmExcelFile.WriteCellData(3, 0, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 1, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 2, "", "", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 0, "Station", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 1, "Market", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 2, "Owner", "", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Station List
                #region
                //row starts at 5, so initialize to 4
                rowIndex = 4;
                //filter out records in that format
                filteredData = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                if (filteredData.Length > 0)
                {
                    //write out format share header
                    //       rowIndex++;
                    //     cmmExcelFile.WriteCellData(rowIndex, 0, "", "", "MediaMonitorMeterCellDarkBlackFont");
                    //   cmmExcelFile.WriteCellData(rowIndex, 1, "Format Share", "", "MediaMonitorMeterCellDarkBlackFont");
                    // cmmExcelFile.WriteCellData(rowIndex, 2, "", "", "MediaMonitorMeterCellDarkBlackFont");

                    //sort they filter list in descending our so the highest is at the top
                    filteredData = filteredData.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                    for (int stationCounter = 0; stationCounter < filteredData.Length; stationCounter++)
                    {
                        string writeStationName = "";

                        //get reference to the reocrd
                        MediaMonitorMeter meterData = filteredData[stationCounter];

                        //find the Media Monitor Station in the big list
                        CMM.MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorReport.StationList, meterData.MediaMonitorStationID);


                        //get CMM References so we can get the owner
                        CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                        CMM.Owner cmmOwner = new Owner(cmmStation.OwnerID);
                        CMM.MediaMonitorMarket mediaMonitorMarket = new MediaMonitorMarket(mediaMonitorStation.MediaMonitorMarketID);

                        writeStationName = mediaMonitorStation.WriteStationName();

                        if (meterData.AvgPanelists == -1)
                        {
                            writeStationName += "*";
                        }


                        if (meterData.MediaMonitorMarketID != mediaMonitorStation.MediaMonitorMarketID)
                        {
                            writeStationName += "~";
                        }
                        //Get the next row and write out the station
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, 0, writeStationName, "", "MediaMonitorMeterCellLightBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 1, mediaMonitorMarket.MediaMonitorMarketName, "", "MediaMonitorMeterCellLightBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 2, cmmOwner.OwnerName, "", "MediaMonitorMeterCellLightBlackFont");

                    }


                    //create a blank row between format groups
                    rowIndex++;
                    cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");
                }

                #endregion


                #endregion

                //****************************************************************************************
                //***** STATION DATA
                //****************************************************************************************
                //row starts at 6, so initialize to 5
                rowIndex = 4;
                #region
                //filter out records in that format and get the stations
                stationMeterDataList = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);

                if (stationMeterDataList.Length > 0)
                {
                    //for each format, write out the station
                    int formatSummayRow = rowIndex;
                    //sort the station list with the highest Avg Panelists
                    stationMeterDataList = stationMeterDataList.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                    #region
                    for (int stationCounter = 0; stationCounter < stationMeterDataList.Length; stationCounter++)
                    {
                        //new row
                        rowIndex++;

                        MediaMonitorMeter currentWeekStationMeterData = stationMeterDataList[stationCounter];
                        MediaMonitorMeter previousWeekStationMeterData = MediaMonitorMeter.Find(previousWeekCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                        MediaMonitorMeter previousMonthMeterData = MediaMonitorMeter.Find(previousMonthCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                        MediaMonitorMeter previousYearMeterData = MediaMonitorMeter.Find(previousWeekYearCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                        //week over week summary
                        #region
                        //write the format value
                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousWeekStationMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 4, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            }

                            if (previousWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 5, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            }
                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelistsPercentage, previousWeekStationMeterData.AvgPanelistsPercentage, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);

                            writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);

                        }
                        #endregion

                        //monthl summary
                        #region
                        //write the format value
                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousMonthMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 7, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 7, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                            }

                            if (previousMonthMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 8, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                            }
                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.MonthlyAverage.TotalPercent, previousMonthMeterData.MonthlyAverage.TotalPercent, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 7, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);

                            writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                        }


                        #endregion

                        //yearly summary
                        #region
                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousYearMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 10, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            }

                            if (previousYearMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 11, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 11, previousYearMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            }
                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelistsPercentage, previousYearMeterData.AvgPanelistsPercentage, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);

                            cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, 11, previousYearMeterData.AvgPanelistsPercentage, "percentage-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                        }
                        #endregion

                        //week summary
                        #region
                        columnIndex = 12; //starts at 12 so initialize one back
                        for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                        {
                            NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                            MediaMonitorMeter weekStationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                            int nextWeekCounter = calendarCounter + 1;
                            double nextWeekValue = 0;
                            if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                            {
                                nextWeekValue = weekStationMeterData.AvgPanelistsPercentage;
                            }
                            else
                            {
                                NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                                MediaMonitorMeter nextWeekStationMeterData = MediaMonitorMeter.Find(nextWeekReleaseCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                                nextWeekValue = nextWeekStationMeterData.AvgPanelistsPercentage;
                            }

                            columnIndex++;

                            if (weekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(weekStationMeterData.AvgPanelistsPercentage, nextWeekValue, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, weekStationMeterData.PreliminaryData);

                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                            }
                        }
                        #endregion

                    }

                    #endregion

                    rowIndex++; //create a blank row
                }

                #endregion
                #endregion

                //****************************************************************************************
                //****************************************    COUNTS TAB  ********************************
                //****************************************************************************************
                #region

                #region
                worksheetCounter++;
                tabName = "Counts " + mediaMonitorFormat.MediaMonitorFormatName;
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(5, 3);

                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************
                #region
                //build the information box
                #region
                cmmExcelFile.MergeColumnData(0, 0, 3, mediaMonitorFormat.MediaMonitorFormatName, "", "");
                cmmExcelFile.MergeColumnData(1, 0, 3, "As reported " + Report.WriteDate(Functions.Today()), "", "");
                writeDayPart = dayPart.MediaMonitorName;
                cmmExcelFile.MergeColumnData(2, 0, 3, "Total Week, Thur-Wed, " + writeDayPart, "", "");
                #endregion

                //set columns cell width
                #region
                cmmExcelFile.SetCellWidth(0, 0, 100); //station
                cmmExcelFile.SetCellWidth(0, 1, 200); //format
                cmmExcelFile.SetCellWidth(0, 2, 300); //owner

                cmmExcelFile.SetCellWidth(0, 3, 15); //Blank

                //weekly summary
                cmmExcelFile.SetCellWidth(0, 4, 155);
                cmmExcelFile.SetCellWidth(0, 5, 155);
                cmmExcelFile.SetCellWidth(0, 6, 155);

                cmmExcelFile.SetCellWidth(0, 7, 15); //blank

                //month summary
                cmmExcelFile.SetCellWidth(0, 8, 155);
                cmmExcelFile.SetCellWidth(0, 9, 155);
                cmmExcelFile.SetCellWidth(0, 10, 155);

                cmmExcelFile.SetCellWidth(0, 11, 15); //Blank (J)

                //Year to Year summary
                cmmExcelFile.SetCellWidth(0, 12, 155);
                cmmExcelFile.SetCellWidth(0, 13, 155);


                cmmExcelFile.SetCellWidth(0, 14, 15); //Blank
                #endregion

                //Weekly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 4, 3, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 4, 3, "Weekly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 4, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 5, "Last Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 6, "Avg % of Total", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 4, currentWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 5, previousWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 6, "Meters This Week", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 4, currentWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 5, previousWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 6, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Monthly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 8, 3, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 8, 3, "Monthly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 8, "This Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 9, "Last Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 10, "Avg % of Total", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 8, currentMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 9, previousMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 10, "Meters This Month", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 8, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 9, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 10, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Year to Year Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 12, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 12, 2, "Year To Year", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 12, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 13, "This Week Last Year", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 12, currentYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 13, previousYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 12, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 13, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //weekly headers (start at Column 15 M)
                columnIndex = 14;
                #region
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar calendarHistory = mediaMonitorReport.NielsenCalendar[calendarCounter];

                    //increase for the next one if needed
                    columnIndex++;

                    string monthYearHeader = Functions.GetMonthName(calendarHistory.BookMonth) + " " + calendarHistory.BookYear;
                    string weekHeader = " Week " + calendarHistory.BookWeek;

                    cmmExcelFile.WriteCellData(2, columnIndex, "", "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(3, columnIndex, monthYearHeader, "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(4, columnIndex, weekHeader, "center", "MediaMonitorMeterHeaderBlack");

                    //set the cell wideth
                    cmmExcelFile.SetCellWidth(3, columnIndex, 125);


                }
                #endregion

                //Station header
                #region
                cmmExcelFile.WriteCellData(3, 0, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 1, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 2, "", "", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 0, "Station", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 1, "Market", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 2, "Owner", "", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Station List
                #region
                //row starts at 6, so initialize to 5
                rowIndex = 4;

                //filter out records in that format
                filteredData = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                if (filteredData.Length > 0)
                {

                    //sort they filter list in descending our so the highest is at the top
                    filteredData = filteredData.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                    for (int stationCounter = 0; stationCounter < filteredData.Length; stationCounter++)
                    {
                        string writeStationName = "";

                        //get reference to the reocrd
                        MediaMonitorMeter meterData = filteredData[stationCounter];

                        //find the Media Monitor Station in the big list
                        CMM.MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorReport.StationList, meterData.MediaMonitorStationID);

                        //get CMM References so we can get the owner
                        CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                        CMM.Owner cmmOwner = new Owner(cmmStation.OwnerID);
                        CMM.MediaMonitorMarket mediaMonitorMarket = new MediaMonitorMarket(mediaMonitorStation.MediaMonitorMarketID);

                        writeStationName = mediaMonitorStation.WriteStationName();

                        if (meterData.AvgPanelists == -1)
                        {
                            writeStationName += "*";
                        }
                        if (meterData.MediaMonitorMarketID != mediaMonitorStation.MediaMonitorMarketID)
                        {
                            writeStationName += "~";
                        }
                        //Get the next row and write out the station
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, 0, writeStationName, "", "MediaMonitorMeterCellLightBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 1, mediaMonitorMarket.MediaMonitorMarketName, "", "MediaMonitorMeterCellLightBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 2, cmmOwner.OwnerName, "", "MediaMonitorMeterCellLightBlackFont");
                    }

                    //create a blank row between format groups
                    rowIndex++;
                    cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");
                }

                #endregion

                //write the station footer section
                #region

                //create a blank line before summary
                //     cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");

                //     rowIndex++;
                //   cmmExcelFile.WriteCellData(rowIndex, 0, "Market Total", "", "MediaMonitorMeterCellLightBlackFont");
                // cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "All Monitored Stations Meter Count", "", "MediaMonitorMeterCellLightBlackFont");
                #endregion
                #endregion

                //****************************************************************************************
                //***** STATION DATA
                //****************************************************************************************
                //row starts at 5, so initialize to 4
                rowIndex = 4;
                #region
                //filter out records in that format
                stationMeterDataList = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                if (stationMeterDataList.Length > 0)
                {

                    MediaMonitorFormat currentMediaMonitorFormat = Report.FindFormatFromCalendar(currentCalendar, mediaMonitorFormat.MediaMonitorFormatID);
                    MediaMonitorFormat previousWeekMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                    MediaMonitorFormat previousMonthMediaMonitorFormat = Report.FindFormatFromCalendar(previousMonthCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                    MediaMonitorFormat previousWeekYearMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekYearCalendar, mediaMonitorFormat.MediaMonitorFormatID);



                    //for each format, write out the station
                    #region
                    stationMeterDataList = stationMeterDataList.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();
                    for (int dataCounter = 0; dataCounter < stationMeterDataList.Length; dataCounter++)
                    {

                        MediaMonitorMeter currentWeekStationMeterData = stationMeterDataList[dataCounter];
                        MediaMonitorMeter previousWeekStationMeterData = MediaMonitorMeter.Find(previousWeekCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                        MediaMonitorMeter previousMonthStationMeterData = MediaMonitorMeter.Find(previousMonthCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                        MediaMonitorMeter previousYearStationMeterData = MediaMonitorMeter.Find(previousWeekYearCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                        rowIndex++;

                        //week over week summary
                        #region
                        //write the format value
                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousWeekStationMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 4, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                            }

                            if (previousWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 5, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                            }
                            cmmExcelFile.WriteCellData(rowIndex, 6, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelists, previousWeekStationMeterData.AvgPanelists, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);

                            writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);

                            cmmExcelFile.WriteCellData(rowIndex, 6, currentWeekStationMeterData.AvgPanelistsPercentage, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                        }
                        #endregion

                        //monthl summary
                        #region
                        //write the format value
                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousMonthStationMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 8, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 8, currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, "two-decimal-center", writeStyleName);
                            }

                            if (previousMonthStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 9, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, "two-decimal-center", writeStyleName);
                            }
                            cmmExcelFile.WriteCellData(rowIndex, 10, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");

                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 8, currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, "two-decimal-center", writeStyleName);

                            writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, "two-decimal-center", writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                        }
                        #endregion

                        //yealry summary
                        #region
                        //write the format value

                        if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousYearStationMeterData.AvgPanelists == -1))
                        {
                            if (currentWeekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 12, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 12, currentWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                            }

                            if (previousYearStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, 13, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 13, previousYearStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                            }
                        }
                        else
                        {
                            writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelists, previousYearStationMeterData.AvgPanelists, false);
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 12, currentWeekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);


                            writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                            writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearStationMeterData.PreliminaryData);
                            cmmExcelFile.WriteCellData(rowIndex, 13, previousYearStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                        }
                        #endregion

                        //week summary
                        #region
                        columnIndex = 14; //starts at 12 so initialize one back
                        for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                        {
                            NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                            MediaMonitorMeter weekStationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                            //             weekStationMeterData.AvgPanelists = Functions.cmm_round3(weekStationMeterData.AvgPanelists,3);

                            int nextWeekCounter = calendarCounter + 1;
                            double nextWeekValue = 0;

                            if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                            {
                                nextWeekValue = weekStationMeterData.AvgPanelists;
                            }
                            else
                            {
                                NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                                MediaMonitorMeter nextWeekStationMeterData = MediaMonitorMeter.Find(nextWeekReleaseCalendar.MediaMonitorMeterDataFormat, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                                nextWeekValue = nextWeekStationMeterData.AvgPanelists;
                            }

                            columnIndex++;
                            if (weekStationMeterData.AvgPanelists == -1)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(weekStationMeterData.AvgPanelists, nextWeekValue, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, weekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekStationMeterData.AvgPanelists, "two-decimal-center", writeStyleName);
                            }
                        }
                        #endregion

                    }

                    #endregion

                    rowIndex++; //create a blank row                        
                }


                #endregion

                #endregion


                cmmExcelFile.Save();

            }


            /************************************************************************************/
            /************************************************************************************/
            public static void GenerateFormatReport(NielsenCalendar reportCalendar, int mediaMonitorFormatID, CMM.TallyDayPartStandard dayPart, bool demoTest)
            {
                //initilaize
                MediaMonitorMeter.Report meterReport = new Report();
                string monthName = Functions.GetMonthName(reportCalendar.BookMonth);

                //set the formation
                meterReport.MediaMonitorFormat = new MediaMonitorFormat(mediaMonitorFormatID);

                //load the stations and markets
                meterReport.StationList = MediaMonitorStation.List();
                meterReport.MarketList = MediaMonitorMarket.List();
                meterReport.MarketList = Array.FindAll(meterReport.MarketList, x => x.MediaMonitorPanelID > 0);
                meterReport.FormatList = new MediaMonitorFormat[1];
                meterReport.FormatList[0] = new MediaMonitorFormat(mediaMonitorFormatID);

                //get the calendars for the last year and that day part (and 53 books)
                meterReport.NielsenCalendar = CMM.NielsenCalendar.ListFromDate(reportCalendar.BookYear, reportCalendar.BookMonth, reportCalendar.BookWeek, 53);
                meterReport.NielsenCalendar = CMM.NielsenCalendar.RemoveFullBooks(meterReport.NielsenCalendar);

                //get all the data by daypart
                CMM.MediaMonitorMeter[] mediaMonitorMeterAllData = CMM.MediaMonitorMeter.GetAllDataByDaypart(dayPart.TallyDayPartStandardID);
                
                for (int marketCounter = 0; marketCounter < meterReport.MarketList.Length; marketCounter++)
                {
                    MediaMonitorMarket mediaMonitorMarket = meterReport.MarketList[marketCounter];

                    //need to load the data for each calendar
                    for (int calendarCounter = 0; calendarCounter < meterReport.NielsenCalendar.Length; calendarCounter++)
                    {
                        NielsenCalendar ppmCalendar = meterReport.NielsenCalendar[calendarCounter];

                        //let's copy over a market list for each 
                        ppmCalendar.MarketList = new MediaMonitorMarket[meterReport.MarketList.Length];
                        ppmCalendar.MarketList = MediaMonitorMarket.List();
                        ppmCalendar.MarketList = Array.FindAll(ppmCalendar.MarketList, x => x.MediaMonitorPanelID > 0);

                        ppmCalendar.FormatList = MediaMonitorFormat.List();
                        // ppmCalendar.MediaMonitorMeterData = MediaMonitorMeter.GetData(ppmCalendar.NielsenCalendarID, mediaMonitorMarket.MediaMonitorMarketID, dayPart.TallyDayPartStandardID);

                        ppmCalendar.MediaMonitorMeterData = Array.FindAll(mediaMonitorMeterAllData, x => x.NielsenCalendarID == ppmCalendar.NielsenCalendarID);
                        ppmCalendar.MediaMonitorMeterData = Array.FindAll(ppmCalendar.MediaMonitorMeterData, x => x.MediaMonitorMarketID == mediaMonitorMarket.MediaMonitorMarketID);

                        //let's compute the data
                        double totalMeterCounter = MediaMonitorMeter.ShareTotals.ComputeValues(ref ppmCalendar.MediaMonitorMeterData, ref ppmCalendar.FormatList);

                    }

                    meterReport.CreateMonthly();


                    for (int calendarCounter = 0; calendarCounter < meterReport.NielsenCalendar.Length; calendarCounter++)
                    {
                        NielsenCalendar ppmCalendar = meterReport.NielsenCalendar[calendarCounter];


                        MediaMonitorMeter[] formatMediaMonitorData = Array.FindAll(ppmCalendar.MediaMonitorMeterData, x => x.MediaMonitorFormatID == mediaMonitorFormatID);

                        if (ppmCalendar.MediaMonitorMeterDataFormat == null)
                        {
                            ppmCalendar.MediaMonitorMeterDataFormat = new MediaMonitorMeter[0];

                        }

                        int newIndex = ppmCalendar.MediaMonitorMeterDataFormat.Length;
                        int newLength = ppmCalendar.MediaMonitorMeterDataFormat.Length;
                        newLength += formatMediaMonitorData.Length;

                        Array.Resize(ref ppmCalendar.MediaMonitorMeterDataFormat, newLength);

                        for (int dataCounter = 0; dataCounter < formatMediaMonitorData.Length; dataCounter++)
                        {
                            MediaMonitorMeter formatData = formatMediaMonitorData[dataCounter];

                            ppmCalendar.MediaMonitorMeterDataFormat[newIndex] = formatData;
                            newIndex++;
                        }


                    }
                }

                //now create the excel
                MediaMonitorMeter.FormatReport.GenerateExcelFormat(meterReport, dayPart);
            }

        }
        /************************************************************************************************/
        /************************************************************************************************/
        public class Report
        {
            public NielsenCalendar[] NielsenCalendar = null;
            public MediaMonitorMarket MediaMonitorMarket = null;
            public MediaMonitorStation[] StationList = null;
            public MediaMonitorFormat[] FormatList = null;
            
            
            //for the format report
            public MediaMonitorMarket[] MarketList = null;
            public MediaMonitorFormat MediaMonitorFormat = null;

            public Report()
            {

            }



            public void SetFormatOrder(MediaMonitorFormat[] formatList)
            {
                //this will take the most recent reports format list and set the master for the use through out the report

                for (int masterFormatCounter = 0; masterFormatCounter < this.FormatList.Length; masterFormatCounter++)
                {
                    MediaMonitorFormat mediaMonitorFormat = this.FormatList[masterFormatCounter];
                    mediaMonitorFormat.ValidRecord = false;
                }

                int showOrder = 0;
                for (int localFormatCounter = 0; localFormatCounter < formatList.Length; localFormatCounter++)
                {
                    MediaMonitorFormat localMediaMonitorFormat = formatList[localFormatCounter];

                    for (int masterFormatCounter = 0; masterFormatCounter < this.FormatList.Length; masterFormatCounter++)
                    {
                        MediaMonitorFormat masterMediaMonitorFormat = this.FormatList[masterFormatCounter];

                        if (masterMediaMonitorFormat.MediaMonitorFormatID == localMediaMonitorFormat.MediaMonitorFormatID)
                        {
                            if (localMediaMonitorFormat.ValidRecord)
                            {
                                masterMediaMonitorFormat.ValidRecord = true;
                                showOrder++;
                                masterMediaMonitorFormat.ShowOrder = showOrder;
                            }
                        }
                    }

                }

                //filter out the good records
                this.FormatList = Array.FindAll(this.FormatList, x => x.ValidRecord);


                //now sort the order
                this.FormatList = this.FormatList.OrderBy(a => a.ShowOrder).ToList().ToArray();


            }

            public void CreateFormatStationList()
            {
                //get referece to the current calendar
                NielsenCalendar currentCalendar = this.NielsenCalendar[0];

                for (int calendarCounter = 0; calendarCounter < this.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = this.NielsenCalendar[calendarCounter];

                    for (int meterCalendarCounter = 0; meterCalendarCounter < releaseCalendar.MediaMonitorMeterData.Length; meterCalendarCounter++)
                    {
                        MediaMonitorMeter meterData = releaseCalendar.MediaMonitorMeterData[meterCalendarCounter];

                        bool recordFound = false;
                        for (int currentMeterCounter = 0; currentMeterCounter < currentCalendar.MediaMonitorMeterData.Length; currentMeterCounter++)
                        {
                            MediaMonitorMeter currentMeterData = currentCalendar.MediaMonitorMeterData[currentMeterCounter];

                            if ((currentMeterData.MediaMonitorStationID == meterData.MediaMonitorStationID) && (currentMeterData.MediaMonitorFormatID == meterData.MediaMonitorFormatID))
                            {
                                recordFound = true;

                            }

                        }



                        if (!recordFound)
                        {
                            int newIndex = currentCalendar.MediaMonitorMeterData.Length;
                            Array.Resize(ref currentCalendar.MediaMonitorMeterData, newIndex + 1);

                            currentCalendar.MediaMonitorMeterData[newIndex] = new MediaMonitorMeter();

                            currentCalendar.MediaMonitorMeterData[newIndex].MediaMonitorStationID = meterData.MediaMonitorStationID;
                            currentCalendar.MediaMonitorMeterData[newIndex].MediaMonitorFormatID = meterData.MediaMonitorFormatID;
                            currentCalendar.MediaMonitorMeterData[newIndex].AvgPanelists = -1;
                        }

                    }

                }

            }
            public static MediaMonitorFormat FindFormatFromCalendar(NielsenCalendar releaseCalendar, int mediaMonitorFormatID)
            {
                MediaMonitorFormat mediaMonitorFormat = new MediaMonitorFormat();
                for (int counter = 0; counter < releaseCalendar.FormatList.Length; counter++)
                {
                    MediaMonitorFormat checkMediaMonitorFormat = releaseCalendar.FormatList[counter];

                    if (checkMediaMonitorFormat.MediaMonitorFormatID == mediaMonitorFormatID)
                    {
                        return checkMediaMonitorFormat;
                    }
                }

                return mediaMonitorFormat;
            }

            /************************************************************************************/
            /************************************************************************************/
            public static CMM.CMMExcel GenerateReport(NielsenCalendar releaseCalendar, int mediaMonitorMarketID, CMM.TallyDayPartStandard dayPart, int personnelID)
            {
                //initilaize
                MediaMonitorMeter.Report meterReport = new Report();
                string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);

                //set the market
                meterReport.MediaMonitorMarket = new MediaMonitorMarket(mediaMonitorMarketID);

                //load the stations and formats
                meterReport.StationList = MediaMonitorStation.List();
                meterReport.FormatList = MediaMonitorFormat.List();

                //get the calendars for the last year
                meterReport.NielsenCalendar = CMM.NielsenCalendar.ListFromDate(releaseCalendar.BookYear, releaseCalendar.BookMonth, releaseCalendar.BookWeek, 54);

                //need to load the data for each calendar
                for (int calendarCounter = 0; calendarCounter < meterReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar ppmCalendar = meterReport.NielsenCalendar[calendarCounter];

                    //let's copy over a format list for each 
                    ppmCalendar.FormatList = new MediaMonitorFormat[meterReport.FormatList.Length];
                    ppmCalendar.FormatList = MediaMonitorFormat.List();
                   
                    //load the data
                    ppmCalendar.MediaMonitorMeterData = MediaMonitorMeter.GetData(ppmCalendar.NielsenCalendarID, mediaMonitorMarketID, dayPart.TallyDayPartStandardID);
                }

                //now that we have all the data let's compute values
                for (int calendarCounter = 0; calendarCounter < meterReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar ppmCalendar = meterReport.NielsenCalendar[calendarCounter];

                    //let's compute the data
                    double totalMeterCounter = MediaMonitorMeter.ShareTotals.ComputeValues(ref ppmCalendar.MediaMonitorMeterData, ref ppmCalendar.FormatList);
                    ppmCalendar.TotalMeterCount = totalMeterCounter;
                }

                //              
                meterReport.CreateMonthly();
                meterReport.CreateFormatStationList();

                //now create the excel
                CMM.CMMExcel cmmExcel = MediaMonitorMeter.Excel.GenerateExcel(meterReport, releaseCalendar.NielsenCalendarID, personnelID, dayPart);
               

                return cmmExcel;


            }
            public static CMM.FileDownloadLog GenerateReporForUser(NielsenCalendar releaseCalendar, int mediaMonitorMarketID, CMM.TallyDayPartStandard dayPart, int personnelID)
            {
                CMM.CMMExcel cmmExcel = GenerateReport(releaseCalendar,mediaMonitorMarketID, dayPart, personnelID);

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                string downloadFilePath = "";
                downloadLog.CriticalMassMediaAppID = MediaMonitorMeter.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadFilePath = mediaMonitorMarketID + "\\" + fileInfo.Name;
                

                downloadLog.FileName = downloadFilePath;
                downloadLog.Update("FileName", downloadLog.FileName);


                return downloadLog;
            }
            /************************************************************************************/
            /************************************************************************************/

            public void CreateMonthly()
            {
                //so we have thee reports.
                NielsenCalendar currentMonthCalendar = this.NielsenCalendar[0];
                NielsenCalendar previousMonthCalendar = this.NielsenCalendar[4];

                double grandTotalForStations = 0;

                //***********************************************************
                //current calendar
                //***********************************************************
                for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = currentMonthCalendar.MediaMonitorMeterData[meterCounter];

                    //quick reference to the station we want
                    int mediaMonitorStationID = meterData.MediaMonitorStationID;

                    //tracking values
                    double stationMeterTotalAvgPanelist = 0;
                    int stationMeterNumRecords = 0;

                    //loop through all the calendars our list  to find the ones with the same month
                    for (int counter = 0; counter < this.NielsenCalendar.Length; counter++)
                    {
                        //easy reference
                        NielsenCalendar releaseCalendar = this.NielsenCalendar[counter];

                        //make sure we have the same month/year
                        if ((releaseCalendar.BookMonth == currentMonthCalendar.BookMonth) && (releaseCalendar.BookYear == currentMonthCalendar.BookYear))
                        {
                            //if we found a calendar then let's find it's station datae
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterData, mediaMonitorStationID, meterData.MediaMonitorFormatID);

                            if (stationMeterData.MediaMonitorStationID > 0)
                            {
                                stationMeterTotalAvgPanelist += stationMeterData.AvgPanelists;
                                stationMeterNumRecords++;


                            }

                        }
                    }

                    //we are done finding the station data so let's compute the aveage
                    double averageStationScore = Functions.cmm_divide(stationMeterTotalAvgPanelist, stationMeterNumRecords);
                    meterData.MonthlyAverage.TotalAvgPanelist = averageStationScore;
                    grandTotalForStations += averageStationScore;
                }

                //compute the monthly meter average
                for (int calendarCounter = 0; calendarCounter < this.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = this.NielsenCalendar[calendarCounter];

                    //make sure we have the same month/year
                    if ((releaseCalendar.BookMonth == currentMonthCalendar.BookMonth) && (releaseCalendar.BookYear == currentMonthCalendar.BookYear))
                    {
                        currentMonthCalendar.MonthlyMeterCount++;
                        currentMonthCalendar.MonthlyMeterPanelistCount += currentMonthCalendar.TotalMeterCount;
                    }
                }
                currentMonthCalendar.MonthlyMeterAverage = Functions.cmm_divide(currentMonthCalendar.MonthlyMeterPanelistCount, currentMonthCalendar.MonthlyMeterCount);


                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = currentMonthCalendar.MediaMonitorMeterData[meterCounter];

                    double averagePercent = Functions.cmm_divide(meterData.MonthlyAverage.TotalAvgPanelist, grandTotalForStations);
                    meterData.MonthlyAverage.TotalPercent = averagePercent;
                }

                //let's loop through all the formats of the current calednar
                for (int formatCounter = 0; formatCounter < currentMonthCalendar.FormatList.Length; formatCounter++)
                {
                    //get the format to work withh
                    MediaMonitorFormat mediaMonitorFormat = currentMonthCalendar.FormatList[formatCounter];

                    double grandTotalFormatPanelist = 0;
                    int numWeekRecords = 0;

                    for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        MediaMonitorMeter meterRecord = currentMonthCalendar.MediaMonitorMeterData[meterCounter];

                        if (meterRecord.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID)
                        {
                            mediaMonitorFormat.MonthlyShareTotal.TotalPercent += meterRecord.MonthlyAverage.TotalPercent;
                            numWeekRecords++;
                            grandTotalFormatPanelist += meterRecord.MonthlyAverage.TotalAvgPanelist;
                        }
                    }

                    double totalAverage = Functions.cmm_divide(grandTotalFormatPanelist, numWeekRecords);


                    mediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist = totalAverage;

                }

                //***********************************************************
                //Last Month calendar
                //***********************************************************
                grandTotalForStations = 0;
                for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = previousMonthCalendar.MediaMonitorMeterData[meterCounter];

                    //quick reference to the station we want
                    int mediaMonitorStationID = meterData.MediaMonitorStationID;

                    //tracking values
                    double stationMeterTotalAvgPanelist = 0;
                    int stationMeterNumRecords = 0;

                    //loop through all the calendars our list  to find the ones with the same month
                    for (int counter = 0; counter < this.NielsenCalendar.Length; counter++)
                    {
                        //easy reference
                        NielsenCalendar releaseCalendar = this.NielsenCalendar[counter];

                        //make sure we have the same month/year
                        if ((releaseCalendar.BookMonth == previousMonthCalendar.BookMonth) && (releaseCalendar.BookYear == previousMonthCalendar.BookYear))
                        {
                            //if we found a calendar then let's find it's station datae
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterData, mediaMonitorStationID, meterData.MediaMonitorFormatID);

                            if (stationMeterData.MediaMonitorStationID > 0)
                            {
                                stationMeterTotalAvgPanelist += stationMeterData.AvgPanelists;
                                stationMeterNumRecords++;
                            }

                        }
                    }

                    //we are done finding the station data so let's compute the aveage
                    double averageStationScore = Functions.cmm_divide(stationMeterTotalAvgPanelist, stationMeterNumRecords);
                    meterData.MonthlyAverage.TotalAvgPanelist = averageStationScore;
                    grandTotalForStations += averageStationScore;
                }

                //compute the monthly meter average
                for (int calendarCounter = 0; calendarCounter < this.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = this.NielsenCalendar[calendarCounter];

                    //make sure we have the same month/year
                    if ((releaseCalendar.BookMonth == previousMonthCalendar.BookMonth) && (releaseCalendar.BookYear == previousMonthCalendar.BookYear))
                    {
                        previousMonthCalendar.MonthlyMeterCount++;
                        previousMonthCalendar.MonthlyMeterPanelistCount += previousMonthCalendar.TotalMeterCount;
                    }
                }
                previousMonthCalendar.MonthlyMeterAverage = Functions.cmm_divide(previousMonthCalendar.MonthlyMeterPanelistCount, previousMonthCalendar.MonthlyMeterCount);

                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = previousMonthCalendar.MediaMonitorMeterData[meterCounter];

                    double averagePercent = Functions.cmm_divide(meterData.MonthlyAverage.TotalAvgPanelist, grandTotalForStations);
                    meterData.MonthlyAverage.TotalPercent = averagePercent;
                }

                //let's loop through all the formats of the previous calednar
                for (int formatCounter = 0; formatCounter < previousMonthCalendar.FormatList.Length; formatCounter++)
                {
                    //get the format to work withh
                    MediaMonitorFormat mediaMonitorFormat = previousMonthCalendar.FormatList[formatCounter];

                    double grandTotalFormatPanelist = 0;
                    int numWeekRecords = 0;

                    for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        MediaMonitorMeter meterRecord = previousMonthCalendar.MediaMonitorMeterData[meterCounter];

                        if (meterRecord.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID)
                        {
                            mediaMonitorFormat.MonthlyShareTotal.TotalPercent += meterRecord.MonthlyAverage.TotalPercent;
                            numWeekRecords++;
                            grandTotalFormatPanelist += meterRecord.MonthlyAverage.TotalAvgPanelist;
                        }
                    }

                    double totalAverage = Functions.cmm_divide(grandTotalFormatPanelist, numWeekRecords);


                    mediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist = totalAverage;

                }
            }
            public void CreateMonthlyFormat()
            {
                //so we have thee reports.
                NielsenCalendar currentMonthCalendar = this.NielsenCalendar[0];
                NielsenCalendar previousMonthCalendar = this.NielsenCalendar[4];

                double grandTotalForStations = 0;

                //***********************************************************
                //current calendar
                //***********************************************************
                for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterDataFormat.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = currentMonthCalendar.MediaMonitorMeterDataFormat[meterCounter];

                    //quick reference to the station we want
                    int mediaMonitorStationID = meterData.MediaMonitorStationID;

                    //tracking values
                    double stationMeterTotalAvgPanelist = 0;
                    int stationMeterNumRecords = 0;

                    //loop through all the calendars our list  to find the ones with the same month
                    for (int counter = 0; counter < this.NielsenCalendar.Length; counter++)
                    {
                        //easy reference
                        NielsenCalendar releaseCalendar = this.NielsenCalendar[counter];

                        //make sure we have the same month/year
                        if ((releaseCalendar.BookMonth == currentMonthCalendar.BookMonth) && (releaseCalendar.BookYear == currentMonthCalendar.BookYear))
                        {
                            //if we found a calendar then let's find it's station datae
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterDataFormat, mediaMonitorStationID, meterData.MediaMonitorFormatID);

                            if (stationMeterData.MediaMonitorStationID > 0)
                            {
                                stationMeterTotalAvgPanelist += stationMeterData.AvgPanelists;
                                stationMeterNumRecords++;


                            }

                        }
                    }

                    //we are done finding the station data so let's compute the aveage
                    double averageStationScore = Functions.cmm_divide(stationMeterTotalAvgPanelist, stationMeterNumRecords);
                    meterData.MonthlyAverage.TotalAvgPanelist = averageStationScore;
                    grandTotalForStations += averageStationScore;
                }

                //compute the monthly meter average
                for (int calendarCounter = 0; calendarCounter < this.NielsenCalendar.Length; calendarCounter++)
                {                    
                    NielsenCalendar releaseCalendar = this.NielsenCalendar[calendarCounter];

                    //make sure we have the same month/year
                    if ((releaseCalendar.BookMonth == currentMonthCalendar.BookMonth) && (releaseCalendar.BookYear == currentMonthCalendar.BookYear))
                    {
                        currentMonthCalendar.MonthlyMeterCount++;
                        currentMonthCalendar.MonthlyMeterPanelistCount += currentMonthCalendar.TotalMeterCount;
                    }
                }
                currentMonthCalendar.MonthlyMeterAverage = Functions.cmm_divide(currentMonthCalendar.MonthlyMeterPanelistCount, currentMonthCalendar.MonthlyMeterCount);


                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterDataFormat.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = currentMonthCalendar.MediaMonitorMeterDataFormat[meterCounter];

                    double averagePercent = Functions.cmm_divide(meterData.MonthlyAverage.TotalAvgPanelist, grandTotalForStations);
                    meterData.MonthlyAverage.TotalPercent = averagePercent;
                }

                //let's loop through all the formats of the current calednar
                for (int formatCounter = 0; formatCounter < currentMonthCalendar.FormatList.Length; formatCounter++)
                {
                    //get the format to work withh
                    MediaMonitorFormat mediaMonitorFormat = currentMonthCalendar.FormatList[formatCounter];

                    double grandTotalFormatPanelist = 0;
                    int numWeekRecords = 0;

                    for (int meterCounter = 0; meterCounter < currentMonthCalendar.MediaMonitorMeterData.Length; meterCounter++)
                    {
                        MediaMonitorMeter meterRecord = currentMonthCalendar.MediaMonitorMeterData[meterCounter];

                        if (meterRecord.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID)
                        {
                            mediaMonitorFormat.MonthlyShareTotal.TotalPercent += meterRecord.MonthlyAverage.TotalPercent;
                            numWeekRecords++;
                            grandTotalFormatPanelist += meterRecord.MonthlyAverage.TotalAvgPanelist;
                        }
                    }

                    double totalAverage = Functions.cmm_divide(grandTotalFormatPanelist, numWeekRecords);


                    mediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist = totalAverage;

                }

                //***********************************************************
                //Last Month calendar
                //***********************************************************
                grandTotalForStations = 0;
                for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterDataFormat.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = previousMonthCalendar.MediaMonitorMeterDataFormat[meterCounter];

                    //quick reference to the station we want
                    int mediaMonitorStationID = meterData.MediaMonitorStationID;

                    //tracking values
                    double stationMeterTotalAvgPanelist = 0;
                    int stationMeterNumRecords = 0;

                    //loop through all the calendars our list  to find the ones with the same month
                    for (int counter = 0; counter < this.NielsenCalendar.Length; counter++)
                    {
                        //easy reference
                        NielsenCalendar releaseCalendar = this.NielsenCalendar[counter];

                        //make sure we have the same month/year
                        if ((releaseCalendar.BookMonth == previousMonthCalendar.BookMonth) && (releaseCalendar.BookYear == previousMonthCalendar.BookYear))
                        {
                            //if we found a calendar then let's find it's station datae
                            MediaMonitorMeter stationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterDataFormat, mediaMonitorStationID, meterData.MediaMonitorFormatID);

                            if (stationMeterData.MediaMonitorStationID > 0)
                            {
                                stationMeterTotalAvgPanelist += stationMeterData.AvgPanelists;
                                stationMeterNumRecords++;
                            }

                        }
                    }

                    //we are done finding the station data so let's compute the aveage
                    double averageStationScore = Functions.cmm_divide(stationMeterTotalAvgPanelist, stationMeterNumRecords);
                    meterData.MonthlyAverage.TotalAvgPanelist = averageStationScore;
                    grandTotalForStations += averageStationScore;
                }

                //compute the monthly meter average
                for (int calendarCounter = 0; calendarCounter < this.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = this.NielsenCalendar[calendarCounter];

                    //make sure we have the same month/year
                    if ((releaseCalendar.BookMonth == previousMonthCalendar.BookMonth) && (releaseCalendar.BookYear == previousMonthCalendar.BookYear))
                    {
                        previousMonthCalendar.MonthlyMeterCount++;
                        previousMonthCalendar.MonthlyMeterPanelistCount += previousMonthCalendar.TotalMeterCount;
                    }
                }
                previousMonthCalendar.MonthlyMeterAverage = Functions.cmm_divide(previousMonthCalendar.MonthlyMeterPanelistCount, previousMonthCalendar.MonthlyMeterCount);

                //now that we have all the stations computed, let's compute the aveages
                for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterDataFormat.Length; meterCounter++)
                {
                    //get access to the meter data so we we can get teh station to work with
                    MediaMonitorMeter meterData = previousMonthCalendar.MediaMonitorMeterDataFormat[meterCounter];

                    double averagePercent = Functions.cmm_divide(meterData.MonthlyAverage.TotalAvgPanelist, grandTotalForStations);
                    meterData.MonthlyAverage.TotalPercent = averagePercent;
                }

                //let's loop through all the formats of the previous calednar
                for (int formatCounter = 0; formatCounter < previousMonthCalendar.FormatList.Length; formatCounter++)
                {
                    //get the format to work withh
                    MediaMonitorFormat mediaMonitorFormat = previousMonthCalendar.FormatList[formatCounter];

                    double grandTotalFormatPanelist = 0;
                    int numWeekRecords = 0;

                    for (int meterCounter = 0; meterCounter < previousMonthCalendar.MediaMonitorMeterDataFormat.Length; meterCounter++)
                    {
                        MediaMonitorMeter meterRecord = previousMonthCalendar.MediaMonitorMeterDataFormat[meterCounter];

                        if (meterRecord.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID)
                        {
                            mediaMonitorFormat.MonthlyShareTotal.TotalPercent += meterRecord.MonthlyAverage.TotalPercent;
                            numWeekRecords++;
                            grandTotalFormatPanelist += meterRecord.MonthlyAverage.TotalAvgPanelist;
                        }
                    }

                    double totalAverage = Functions.cmm_divide(grandTotalFormatPanelist, numWeekRecords);


                    mediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist = totalAverage;

                }
            }
            public static string WriteDate(string reportDate)
            {
                string writeDate = "";

                string dayOfWeekName = Functions.GetDayOfWeekName(reportDate);

                int dayOfDate = Functions.GetDayOfMonth(reportDate);
                int yearOfDate = Functions.GetYear(reportDate);

                string monthName = Functions.GetMonthName(Functions.GetMonthNumber(reportDate));

                writeDate = dayOfWeekName + " " + monthName + " " + dayOfDate + ", " + yearOfDate;

                return writeDate;
            }

            
            public static string GetMarketFolder(CMM.Market cmmMarket)
            {
                string folderPath = "";

                    //get the folder to connect
                    folderPath = GlobalSettings.GetValue(409);

               

                //add the market id
                folderPath += cmmMarket.MarketID + "\\";
                Functions.DirectoryCreate(folderPath);

                return folderPath;

            }

            


            public static string MediaMonitorMeterZipFolder(CMM.Market cmmMarket, CMM.NielsenCalendar nielsenCalendar)
            {
                string marketReportFolder = GetMarketFolder(cmmMarket);
                marketReportFolder += "zip\\";

                //get the destination folder and then remove it (to get rid of old files) and then recreate it
                string reportDestinationFolder = GlobalSettings.GetValue(409);
                reportDestinationFolder += cmmMarket.MarketID + "\\";

                //clean the name here
                string marketName = Functions.CleanMarketNameForDownload(cmmMarket.MarketName);
                string monthName = Functions.GetMonthName(nielsenCalendar.BookMonth);
                string sundaysDate = Functions.cmm_sundaysDate(Functions.DateAdd(nielsenCalendar.WeekEndDate, "d", 4));

                int monthNumbe = Functions.GetMonthNumber(sundaysDate);
                int dayNumber = Functions.GetDayOfMonth(sundaysDate);
                int yearNumber = Functions.GetYear(sundaysDate);

                string fileName = marketName + " Avg Meter Share " + Functions.cmm_leadingZeros(monthNumbe, 2) + "-" + Functions.cmm_leadingZeros(dayNumber, 2) + "-" + yearNumber.ToString();
                fileName += ".zip";
                fileName = Functions.CleanFileNameForDownload(fileName);

                //get the full name
                string fullZipPath = reportDestinationFolder + fileName;

                //zip up the files
                ZipFile.CreateFromDirectory(marketReportFolder, fullZipPath);

                //then remove the market folder
                Functions.RemoveDirectory(marketReportFolder, true);

                //return the zip folder
                return fullZipPath;
            }
            public static string MediaMonitorMeterZipPersonnalFolder(CMM.NielsenCalendar nielsenCalendar, int personnelID)
            {
                string personalFolder = MediaMonitorPersonalFolder(personnelID);
                string personalZipFolder = personalFolder + "zip\\";

                string monthName = Functions.GetMonthName(nielsenCalendar.BookMonth);
                string sundaysDate = Functions.cmm_sundaysDate(Functions.DateAdd(nielsenCalendar.WeekEndDate, "d", 4));

                int monthNumbe = Functions.GetMonthNumber(sundaysDate);
                int dayNumber = Functions.GetDayOfMonth(sundaysDate);
                int yearNumber = Functions.GetYear(sundaysDate);

                string fileName = "Avg Meter Share " + Functions.cmm_leadingZeros(monthNumbe, 2) + "-" + Functions.cmm_leadingZeros(dayNumber, 2) + "-" + yearNumber.ToString();
                fileName += ".zip";
                fileName = Functions.CleanFileNameForDownload(fileName);

                //get the full name
                string fullZipPath = personalFolder + fileName;

                //zip up the files
                ZipFile.CreateFromDirectory(personalZipFolder, fullZipPath);

                //then remove the market folder
                Functions.RemoveDirectory(personalZipFolder, true);

                //return the zip folder
                return fullZipPath;
            }


            public static string MediaMonitorPersonalFolder(int personnelID)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(265);
                string folderPath = "";

                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                return folderPath;
            }

            public static string GetMarketReportFullPath(CMM.Market cmmMarket,int NielsenCalendarID,  int personnelID, CMM.TallyDayPartStandard dayPart)
            {
                try
                {
                    //clean the name here
                    string marketName = Functions.CleanFileName(cmmMarket.MarketName);

                    CMM.NielsenCalendar releaseCalendar = new NielsenCalendar(NielsenCalendarID);
                    string monthName = Functions.GetMonthName(releaseCalendar.BookMonth);

                    string sundaysDate = Functions.cmm_sundaysDate(Functions.DateAdd(releaseCalendar.WeekEndDate, "d", 4));

                    int monthNumbe = Functions.GetMonthNumber(sundaysDate);
                    int dayNumber = Functions.GetDayOfMonth(sundaysDate);
                    int yearNumber = Functions.GetYear(sundaysDate);

                    string dayPartName = dayPart.MediaMonitorName;

                    string fileName = marketName + " Avg Meter Share " + dayPartName + " " + Functions.cmm_leadingZeros(monthNumbe, 2) + "-" + Functions.cmm_leadingZeros(dayNumber, 2) + "-" + yearNumber.ToString();
                    fileName += ".xlsx";
                    fileName = Functions.CleanFileNameForDownload(fileName);

                    string fullPath = "";
                    string folderPath = "";

                    if (personnelID == 0)
                    {
                        /*create teh folder/file structure for the report*/
                        folderPath = GetMarketFolder(cmmMarket);

                    }
                    else
                    {
                        folderPath = MediaMonitorPersonalFolder(personnelID);
                    }

                    /*create the zip folder */
                    folderPath += "zip\\";
                    Functions.DirectoryCreate(folderPath);

                    fullPath = folderPath + fileName;

                    //remove just in case
                    Functions.FileRemove(fullPath);


                    return fullPath;
                }
                catch
                {
                }

                return "";
            }

         
          public static string ComputeStyle(double currentValue, double previousValue, bool headerRow)
            {
                string styleName = "";

                int roundCurrentValue = Functions.cmm_cint(currentValue * 1000);
                int roundPreviousValue = Functions.cmm_cint(previousValue * 1000);

                if (roundCurrentValue == roundPreviousValue)
                {
                    if (headerRow)
                    {
                        styleName = "MediaMonitorMeterCellDarkBlackFont";
                    }
                    else
                    {
                        styleName = "MediaMonitorMeterCellLightBlackFont";
                    }
                    return styleName;
                }


                if (roundCurrentValue > roundPreviousValue)
                {
                    if (headerRow)
                    {
                        styleName = "MediaMonitorMeterCellDarkGreenFont";
                    }
                    else
                    {
                        styleName = "MediaMonitorMeterCellLightGreenFont";
                    }
                    return styleName;
                }

                if (roundCurrentValue < roundPreviousValue)
                {
                    if (headerRow)
                    {
                        styleName = "MediaMonitorMeterCellDarkRedFont";
                    }
                    else
                    {
                        styleName = "MediaMonitorMeterCellLightRedFont";
                    }
                    return styleName;
                }


                if (headerRow)
                {
                    styleName = "MediaMonitorMeterCellDarkBlackFont";
                }
                else
                {
                    styleName = "MediaMonitorMeterCellLightBlackFont";
                }
                return styleName;
            }
            public static string PreliminaryStyleName(string styleName, bool preliminaryData)
            {
                if (preliminaryData)
                {
                    styleName = styleName + "Preliminary";
                }
                return styleName;
            }
        }

        /************************************************************************************************/
        /************************************************************************************************/
        public class Excel
        {         
            /************************************************************************************************/
            public static CMMExcel GenerateExcel(MediaMonitorMeter.Report mediaMonitorReport, int NielsenCalendarID, int personnelID, CMM.TallyDayPartStandard dayPart)
            {
                MediaMonitorMarket mediaMonitorMarket = mediaMonitorReport.MediaMonitorMarket;
                CMM.Market cmmMarket = new CMM.Market(mediaMonitorMarket.CMMMarketID);

                string fullPath = "";
                int worksheetCounter = -1;
                int columnIndex = 0;
                int rowIndex = 0;
                string currentWeekHeader = "";
                string previousWeekHeader = "";
                string currentWeekDateRange = "";

                string currentMonthHeader = "";
                string previousMonthHeader = "";
                string previousWeekDateRange = "";

                string currentYearWeekHeader = "";
                string previousYearWeekHeader = "";

                string writeStyleName = "";

                //current calendar will always be the first one (ZERO INDEX)
                NielsenCalendar currentCalendar = mediaMonitorReport.NielsenCalendar[0];
                currentWeekHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " Week " + currentCalendar.BookWeek;
                currentMonthHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " " + currentCalendar.BookYear;
                currentYearWeekHeader = Functions.GetMonthName(currentCalendar.BookMonth) + " Week " + currentCalendar.BookWeek;
                currentWeekDateRange = Functions.cmm_date(currentCalendar.WeekStartDate) + "-" + Functions.cmm_date(currentCalendar.WeekEndDate);

                NielsenCalendar previousWeekCalendar = mediaMonitorReport.NielsenCalendar[1];
                previousWeekHeader = Functions.GetMonthName(previousWeekCalendar.BookMonth) + " Week " + previousWeekCalendar.BookWeek;
                previousWeekDateRange = Functions.cmm_date(previousWeekCalendar.WeekStartDate) + "-" + Functions.cmm_date(previousWeekCalendar.WeekEndDate);

                NielsenCalendar previousMonthCalendar = mediaMonitorReport.NielsenCalendar[4];
                previousMonthHeader = Functions.GetMonthName(previousMonthCalendar.BookMonth) + " " + previousMonthCalendar.BookYear;

                NielsenCalendar previousWeekYearCalendar = mediaMonitorReport.NielsenCalendar[52];
                previousYearWeekHeader = Functions.GetMonthName(previousWeekYearCalendar.BookMonth) + " Week " + previousWeekYearCalendar.BookWeek;

                //get the meeters
                MediaMonitorMeter[] currentDataList = currentCalendar.MediaMonitorMeterData;

                mediaMonitorReport.SetFormatOrder(currentCalendar.FormatList);

                //****************************************************************************************
                //initialize the file
                //****************************************************************************************
                #region
                fullPath = Report.GetMarketReportFullPath(cmmMarket, NielsenCalendarID, personnelID, dayPart);
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.AddDefaultMediaMonitorMeterStyles();
                #endregion;

                //****************************************************************************************
                //****************************************    % TAB      ********************************
                //****************************************************************************************
                #region
                #region
                worksheetCounter++;
                string tabName = mediaMonitorMarket.MediaMonitorMarketName;
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(5, 3);
                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************
                #region
                //build the information box
                #region
                cmmExcelFile.MergeColumnData(0, 0, 3, mediaMonitorMarket.MediaMonitorMarketName, "", "");
                cmmExcelFile.MergeColumnData(1, 0, 3, "As reported " + Report.WriteDate(Functions.Today()), "", "");
                string writeDayPart = dayPart.MediaMonitorName;
                cmmExcelFile.MergeColumnData(2, 0, 3, "Total Week, Thur-Wed, " + writeDayPart, "", "");
                #endregion

                //set columns cell width
                #region
                cmmExcelFile.SetCellWidth(0, 0, 100); //station
                cmmExcelFile.SetCellWidth(0, 1, 200); //format
                cmmExcelFile.SetCellWidth(0, 2, 300); //owner

                cmmExcelFile.SetCellWidth(0, 3, 15); //Blank

                //weekly summary
                cmmExcelFile.SetCellWidth(0, 4, 155);
                cmmExcelFile.SetCellWidth(0, 5, 155);

                cmmExcelFile.SetCellWidth(0, 6, 15); //blank

                //month summary
                cmmExcelFile.SetCellWidth(0, 7, 155);
                cmmExcelFile.SetCellWidth(0, 8, 155);

                cmmExcelFile.SetCellWidth(0, 9, 15); //Blank (J)

                //Year to Year summary
                cmmExcelFile.SetCellWidth(0, 10, 155);
                cmmExcelFile.SetCellWidth(0, 11, 155);

                cmmExcelFile.SetCellWidth(0, 12, 15); //Blank
                #endregion

                //Weekly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 4, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 4, 2, "Weekly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 4, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 5, "Last Week", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 4, currentWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 5, previousWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 4, currentWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 5, previousWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Monthly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 7, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.MergeColumnData(1, 7, 2, "Monthly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 7, "This Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 8, "Last Month", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 7, currentMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 8, previousMonthHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 7, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 8, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Year to Year Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 10, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 10, 2, "Year To Year", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 10, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 11, "This Week Last Year", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 10, currentYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 11, previousYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 10, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 11, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //weekly headers (start at Column 13 M)
                columnIndex = 13;
                #region
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar calendarHistory = mediaMonitorReport.NielsenCalendar[calendarCounter];

                    string monthYearHeader = Functions.GetMonthName(calendarHistory.BookMonth) + " " + calendarHistory.BookYear;
                    string weekHeader = " Week " + calendarHistory.BookWeek;

                    cmmExcelFile.WriteCellData(3, columnIndex, monthYearHeader, "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(4, columnIndex, weekHeader, "center", "MediaMonitorMeterHeaderBlack");

                    //set the cell wideth
                    cmmExcelFile.SetCellWidth(3, columnIndex,125);

                    //increase for the next one if needed
                    columnIndex++;

                }
                #endregion

                //Station header
                #region
                cmmExcelFile.WriteCellData(3, 0, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 1, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 2, "", "", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 0, "Station", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 1, "Format", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 2, "Owner", "", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Station List
                #region
                //row starts at 5, so initialize to 4
                rowIndex = 4;
                for (int formatCounter = 0; formatCounter < mediaMonitorReport.FormatList.Length; formatCounter++)
                {
                    //get the format to work with
                    MediaMonitorFormat mediaMonitorFormat = mediaMonitorReport.FormatList[formatCounter];

                    //filter out records in that format
                    MediaMonitorMeter[] filteredData = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                    if (filteredData.Length > 0)
                    {
                        //write out format share header
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, 0, "", "", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 1, "Format Share", "", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 2, "", "", "MediaMonitorMeterCellDarkBlackFont");

                        //sort they filter list in descending our so the highest is at the top
                        filteredData = filteredData.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                        for (int stationCounter = 0; stationCounter < filteredData.Length; stationCounter++)
                        {
                            string writeStationName = "";

                            //get reference to the reocrd
                            MediaMonitorMeter meterData = filteredData[stationCounter];

                            //find the Media Monitor Station in the big list
                            CMM.MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorReport.StationList, meterData.MediaMonitorStationID);

                            //get CMM References so we can get the owner
                            CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                            CMM.Owner cmmOwner = new Owner(cmmStation.OwnerID);
                            writeStationName = mediaMonitorStation.WriteStationName();

                            if (meterData.AvgPanelists== -1)
                            {
                                writeStationName += "*";
                            }


                            if (meterData.MediaMonitorMarketID != mediaMonitorStation.MediaMonitorMarketID)
                            {
                                writeStationName += "~";
                            }
                            //Get the next row and write out the station
                            rowIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, 0, writeStationName, "", "MediaMonitorMeterCellLightBlackFont");
                            cmmExcelFile.WriteCellData(rowIndex, 1, mediaMonitorFormat.MediaMonitorFormatName, "", "MediaMonitorMeterCellLightBlackFont");
                            cmmExcelFile.WriteCellData(rowIndex, 2, cmmOwner.OwnerName, "", "MediaMonitorMeterCellLightBlackFont");                           

                        }

          
                        //create a blank row between format groups
                        rowIndex++;
                        cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");                        
                    }
                }
                #endregion

                //write the station footer section
                #region

                //create a blank line before summary
                cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");

                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 0, "Market Total", "", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "All Monitored Stations Meter Count", "", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 0, "", "", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "Difference in Meters from Previous Period", "", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 0, "", "", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "% Change in Meter Count", "", "MediaMonitorMeterCellLightBlackFont");

                #endregion
                #endregion

                //****************************************************************************************
                //***** STATION DATA
                //****************************************************************************************
                //row starts at 6, so initialize to 5
                rowIndex = 4;
                #region
                for (int formatCounter = 0; formatCounter < mediaMonitorReport.FormatList.Length; formatCounter++)
                {
                    //get the format to work with
                    MediaMonitorFormat mediaMonitorFormat = mediaMonitorReport.FormatList[formatCounter];

                    //filter out records in that format and get the stations
                    MediaMonitorMeter[] stationMeterDataList = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                    if (stationMeterDataList.Length > 0)
                    {
                        //start a new row
                        rowIndex++;
                                                
                        //get format summaries
                        //current week
                        MediaMonitorFormat currentWeekMediaMonitorFormat = Report.FindFormatFromCalendar(currentCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        //previous week
                        MediaMonitorFormat previousWeekMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        //previous month
                        MediaMonitorFormat previousMonthMediaMonitorFormat = Report.FindFormatFromCalendar(previousMonthCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        //previous year of the same week
                        MediaMonitorFormat previousWeekYearMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekYearCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        //week over week summary
                        #region
                        writeStyleName = Report.ComputeStyle(currentWeekMediaMonitorFormat.ShareTotal.TotalPercent, previousWeekMediaMonitorFormat.ShareTotal.TotalPercent, true);
                        cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekMediaMonitorFormat.ShareTotal.TotalPercent, "percentage-one-decimal", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekMediaMonitorFormat.ShareTotal.TotalPercent, "percentage-one-decimal", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //monthly summary
                        #region
                        //write the format value
                        writeStyleName = Report.ComputeStyle(currentWeekMediaMonitorFormat.MonthlyShareTotal.TotalPercent, previousMonthMediaMonitorFormat.MonthlyShareTotal.TotalPercent, true);
                        cmmExcelFile.WriteCellData(rowIndex, 7, currentWeekMediaMonitorFormat.MonthlyShareTotal.TotalPercent, "percentage-one-decimal", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthMediaMonitorFormat.MonthlyShareTotal.TotalPercent, "percentage-one-decimal", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //yealry summary
                        #region
                        //write the format value
                        writeStyleName = Report.ComputeStyle(currentWeekMediaMonitorFormat.ShareTotal.TotalPercent, previousWeekYearMediaMonitorFormat.ShareTotal.TotalPercent, true);
                        cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekMediaMonitorFormat.ShareTotal.TotalPercent, "percentage-one-decimal", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 11, previousWeekYearMediaMonitorFormat.ShareTotal.TotalPercent, "percentage-one-decimal", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //week summary
                        #region
                        columnIndex = 12; //starts at 12 so initialize one back
                        for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                        {
                            NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                            MediaMonitorFormat weekMediaMonitorFormat = Report.FindFormatFromCalendar(releaseCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                            //next calendar index
                            int nextCalendarCount = calendarCounter + 1;
                            double nextWeekValue = 0;
                            if (nextCalendarCount >= mediaMonitorReport.NielsenCalendar.Length)
                            {                                
                                nextWeekValue = weekMediaMonitorFormat.ShareTotal.TotalPercent;
                            }
                            else
                            {
                                NielsenCalendar nextReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextCalendarCount];
                                MediaMonitorFormat nextWeekMediaMonitorFormat = Report.FindFormatFromCalendar(nextReleaseCalendar, mediaMonitorFormat.MediaMonitorFormatID);
                                nextWeekValue = nextWeekMediaMonitorFormat.ShareTotal.TotalPercent;

                            }

                            writeStyleName = Report.ComputeStyle(weekMediaMonitorFormat.ShareTotal.TotalPercent, nextWeekValue, true);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekMediaMonitorFormat.ShareTotal.TotalPercent, "percentage-one-decimal", writeStyleName);
                        }
                        #endregion

                        //for each format, write out the station
                        int formatSummayRow = rowIndex;
                        //sort the station list with the highest Avg Panelists
                        stationMeterDataList = stationMeterDataList.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                        #region
                        for (int stationCounter = 0; stationCounter < stationMeterDataList.Length; stationCounter++)
                        {
                            //new row
                            rowIndex++;

                            MediaMonitorMeter currentWeekStationMeterData = stationMeterDataList[stationCounter];
                            MediaMonitorMeter previousWeekStationMeterData = MediaMonitorMeter.Find(previousWeekCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                            MediaMonitorMeter previousMonthMeterData = MediaMonitorMeter.Find(previousMonthCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                            MediaMonitorMeter previousYearMeterData = MediaMonitorMeter.Find(previousWeekYearCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                            //week over week summary
                            #region
                            //write the format value
                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousWeekStationMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 4, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                }

                                if (previousWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 5, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                }
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelistsPercentage, previousWeekStationMeterData.AvgPanelistsPercentage, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);

                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);

                            }
                            #endregion

                            //monthl summary
                            #region
                            //write the format value
                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousMonthMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 7, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 7, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                                }

                                if (previousMonthMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 8, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                                }
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.MonthlyAverage.TotalPercent, previousMonthMeterData.MonthlyAverage.TotalPercent, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 7, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);

                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthMeterData.MonthlyAverage.TotalPercent, "percentage-one-decimal", writeStyleName);
                            }


                            #endregion

                            //yearly summary
                            #region
                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousYearMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 10, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                }

                                if (previousYearMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 11, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 11, previousYearMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                }
                            }                          
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelistsPercentage, previousYearMeterData.AvgPanelistsPercentage, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);

                                cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                cmmExcelFile.WriteCellData(rowIndex, 11, previousYearMeterData.AvgPanelistsPercentage, "percentage-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                            }
                            #endregion

                            //week summary
                            #region
                            columnIndex = 12; //starts at 12 so initialize one back
                            for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                            {
                                NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                                MediaMonitorMeter weekStationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                                int nextWeekCounter = calendarCounter+1;
                                double nextWeekValue = 0;
                                if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                                {
                                    nextWeekValue = weekStationMeterData.AvgPanelistsPercentage;
                                }
                                else
                                {
                                    NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                                    MediaMonitorMeter nextWeekStationMeterData = MediaMonitorMeter.Find(nextWeekReleaseCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                                    nextWeekValue = nextWeekStationMeterData.AvgPanelistsPercentage;
                                }

                                columnIndex++;

                                if (weekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = Report.ComputeStyle(weekStationMeterData.AvgPanelistsPercentage, nextWeekValue, false);
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, weekStationMeterData.PreliminaryData);

                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekStationMeterData.AvgPanelistsPercentage, "percentage-one-decimal", writeStyleName);
                                }
                            }
                            #endregion
                          
                        }

                        #endregion

                        rowIndex++; //create a blank row
                    }

                }

                //summary row
                int summaryStartRow = rowIndex;
                //week over week summary
                #region
                //write the format value
                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 4, currentCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double wweekToWeekDifference = currentCalendar.TotalMeterCount - previousWeekCalendar.TotalMeterCount;
                cmmExcelFile.WriteCellData(rowIndex, 4, wweekToWeekDifference, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 5, "", "", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double weekToWeekDifferencePercent = 0;
                if (wweekToWeekDifference >= 0)
                {
                    weekToWeekDifferencePercent = Functions.cmm_divide(wweekToWeekDifference, currentCalendar.TotalMeterCount);
                }
                else
                {
                    weekToWeekDifferencePercent = Functions.cmm_divide(wweekToWeekDifference, previousWeekCalendar.TotalMeterCount);
                }
                cmmExcelFile.WriteCellData(rowIndex, 4, weekToWeekDifferencePercent, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 5, "", "", "MediaMonitorMeterCellLightBlackFont");


                #endregion

                //monthl summary
                #region
                rowIndex = summaryStartRow;
                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 7, currentCalendar.MonthlyMeterAverage, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 8, previousMonthCalendar.MonthlyMeterAverage, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double monthToMonthDifference = currentCalendar.MonthlyMeterAverage - previousMonthCalendar.MonthlyMeterAverage;
                cmmExcelFile.WriteCellData(rowIndex, 7, monthToMonthDifference, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 8, "", "", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double monthToMonthDifferencePercent =0;
                if (monthToMonthDifference >= 0)
                {
                    monthToMonthDifferencePercent = Functions.cmm_divide(monthToMonthDifference, currentCalendar.MonthlyMeterAverage);
                }
                else
                {
                    monthToMonthDifferencePercent = Functions.cmm_divide(monthToMonthDifference, previousMonthCalendar.MonthlyMeterAverage);
                }
                cmmExcelFile.WriteCellData(rowIndex, 7, monthToMonthDifferencePercent, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 8, "", "", "MediaMonitorMeterCellLightBlackFont");

                #endregion

                //yealry summary
                #region
                //write the format value
                rowIndex = summaryStartRow;
                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 10, currentCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 11, previousWeekYearCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double yearOverYearDifference = currentCalendar.TotalMeterCount - previousWeekYearCalendar.TotalMeterCount;
                cmmExcelFile.WriteCellData(rowIndex, 10, yearOverYearDifference, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 11, "", "", "MediaMonitorMeterCellLightBlackFont");

                rowIndex++;
                double yearOverYearDifferencePercent = 0;
                if (yearOverYearDifference >= 0)
                {
                    yearOverYearDifferencePercent = Functions.cmm_divide(yearOverYearDifference, currentCalendar.TotalMeterCount);
                }
                else
                {
                    yearOverYearDifferencePercent = Functions.cmm_divide(yearOverYearDifference, previousWeekYearCalendar.TotalMeterCount);
                }
                cmmExcelFile.WriteCellData(rowIndex, 10, yearOverYearDifferencePercent, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 11, "", "", "MediaMonitorMeterCellLightBlackFont");
                #endregion

                //week summary
                #region
                columnIndex = 12; //starts at 12 so initialize one back
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                 //   releaseCalendar.TotalMeterCount = Functions.cmm_round3(releaseCalendar.TotalMeterCount, 1);

                    int nextWeekCounter = calendarCounter + 1;
                    double nextWeekValue = 0;
                    double weeklyDifference = 0;
                    double weeklyDifferencePercent = 0;
                    bool showScore = true;

                    rowIndex = summaryStartRow;
                    rowIndex++;

                    if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                    {
                        nextWeekValue = releaseCalendar.TotalMeterCount;
                        showScore = false;
                    }
                    else
                    {
                        NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                    //    nextWeekReleaseCalendar.TotalMeterCount = Functions.cmm_round3(nextWeekReleaseCalendar.TotalMeterCount, 1);

                        nextWeekValue = nextWeekReleaseCalendar.TotalMeterCount;

                        weeklyDifference = releaseCalendar.TotalMeterCount - nextWeekReleaseCalendar.TotalMeterCount;
                        if (weeklyDifference >= 0)
                        {
                            weeklyDifferencePercent = Functions.cmm_divide(weeklyDifference, releaseCalendar.TotalMeterCount);
                        }
                        else
                        {
                            weeklyDifferencePercent = Functions.cmm_divide(weeklyDifference, nextWeekReleaseCalendar.TotalMeterCount);
                        }
                    }

                    writeStyleName = Report.ComputeStyle(releaseCalendar.TotalMeterCount, nextWeekValue, false);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, releaseCalendar.TotalMeterCount, "one-decimal-center", writeStyleName);

                    if (showScore)
                    {
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, weeklyDifference, "one-decimal-center", "MediaMonitorMeterCellLightBlackFont");
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, weeklyDifferencePercent, "percentage-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                    }
                    else
                    {
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "MediaMonitorMeterCellLightBlackFont");
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "MediaMonitorMeterCellLightBlackFont");
                    }

                }
                #endregion
                #endregion
                #endregion

                //****************************************************************************************
                //****************************************    COUNTS TAB  ********************************
                //****************************************************************************************
                #region

                #region
                worksheetCounter++;
                tabName = "Counts " + mediaMonitorMarket.MediaMonitorMarketName;
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                cmmExcelFile.FreezePane(5, 3);

                #endregion

                //****************************************************************************************
                //***** HEADERES
                //****************************************************************************************
                #region
                //build the information box
                #region
                cmmExcelFile.MergeColumnData(0, 0, 3, mediaMonitorMarket.MediaMonitorMarketName, "", "");
                cmmExcelFile.MergeColumnData(1, 0, 3, "As reported " + Report.WriteDate(Functions.Today()), "", "");
                writeDayPart = dayPart.MediaMonitorName;
                cmmExcelFile.MergeColumnData(2, 0, 3, "Total Week, Thur-Wed, " + writeDayPart, "", "");
                #endregion

                //set columns cell width
                #region
                cmmExcelFile.SetCellWidth(0, 0, 100); //station
                cmmExcelFile.SetCellWidth(0, 1, 200); //format
                cmmExcelFile.SetCellWidth(0, 2, 300); //owner

                cmmExcelFile.SetCellWidth(0, 3, 15); //Blank

                //weekly summary
                cmmExcelFile.SetCellWidth(0, 4, 155);
                cmmExcelFile.SetCellWidth(0, 5, 155);
                cmmExcelFile.SetCellWidth(0, 6, 155);

                cmmExcelFile.SetCellWidth(0, 7, 15); //blank

                //month summary
                cmmExcelFile.SetCellWidth(0, 8, 155);
                cmmExcelFile.SetCellWidth(0, 9, 155);
                cmmExcelFile.SetCellWidth(0, 10, 155);

                cmmExcelFile.SetCellWidth(0, 11, 15); //Blank (J)

                //Year to Year summary
                cmmExcelFile.SetCellWidth(0, 12, 155);
                cmmExcelFile.SetCellWidth(0, 13, 155);


                cmmExcelFile.SetCellWidth(0, 14, 15); //Blank
                #endregion

                //Weekly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 4, 3, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 4, 3, "Weekly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 4, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 5, "Last Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 6, "Avg % of Total", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 4, currentWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 5, previousWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 6, "Meters This Week", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 4, currentWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 5, previousWeekDateRange, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 6, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Monthly Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 8, 3, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 8, 3, "Monthly", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 8, "This Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 9, "Last Month", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 10, "Avg % of Total", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 8, currentMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 9, previousMonthHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 10, "Meters This Month", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 8, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 9, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 10, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Year to Year Header Block
                #region
                cmmExcelFile.MergeColumnData(0, 12, 2, "Avg Share of Meters (NOT AQH Share)", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.MergeColumnData(1, 12, 2, "Year To Year", "center", "MediaMonitorMeterHeaderRed");

                cmmExcelFile.WriteCellData(2, 12, "This Week", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(2, 13, "This Week Last Year", "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(3, 12, currentYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 13, previousYearWeekHeader, "center", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 12, "", "center", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 13, "", "center", "MediaMonitorMeterHeaderBlack");
                #endregion

                //weekly headers (start at Column 15 M)
                columnIndex = 14;
                #region
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar calendarHistory = mediaMonitorReport.NielsenCalendar[calendarCounter];

                    //increase for the next one if needed
                    columnIndex++;

                    string monthYearHeader = Functions.GetMonthName(calendarHistory.BookMonth) + " " + calendarHistory.BookYear;
                    string weekHeader = " Week " + calendarHistory.BookWeek;

                    cmmExcelFile.WriteCellData(2, columnIndex, "", "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(3, columnIndex, monthYearHeader, "center", "MediaMonitorMeterHeaderBlack");
                    cmmExcelFile.WriteCellData(4, columnIndex, weekHeader, "center", "MediaMonitorMeterHeaderBlack");

                    //set the cell wideth
                    cmmExcelFile.SetCellWidth(3, columnIndex, 125);


                }
                #endregion

                //Station header
                #region
                cmmExcelFile.WriteCellData(3, 0, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 1, "", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(3, 2, "", "", "MediaMonitorMeterHeaderBlack");

                cmmExcelFile.WriteCellData(4, 0, "Station", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 1, "Format", "", "MediaMonitorMeterHeaderBlack");
                cmmExcelFile.WriteCellData(4, 2, "Owner", "", "MediaMonitorMeterHeaderBlack");
                #endregion

                //Station List
                #region
                //row starts at 6, so initialize to 5
                rowIndex = 4;
                for (int formatCounter = 0; formatCounter < mediaMonitorReport.FormatList.Length; formatCounter++)
                {
                    //get the format to work with
                    MediaMonitorFormat mediaMonitorFormat = mediaMonitorReport.FormatList[formatCounter];

                    //filter out records in that format
                    MediaMonitorMeter[] filteredData = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                    if (filteredData.Length > 0)
                    {
                        //write out format Average header
                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, 0, "", "", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 1, "Format Average", "", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 2, "", "", "MediaMonitorMeterCellDarkBlackFont");

                        //sort they filter list in descending our so the highest is at the top
                        filteredData = filteredData.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();

                        for (int stationCounter = 0; stationCounter < filteredData.Length; stationCounter++)
                        {
                            string writeStationName = "";

                            //get reference to the reocrd
                            MediaMonitorMeter meterData = filteredData[stationCounter];

                            //find the Media Monitor Station in the big list
                            CMM.MediaMonitorStation mediaMonitorStation = MediaMonitorStation.Find(mediaMonitorReport.StationList, meterData.MediaMonitorStationID);

                            //get CMM References so we can get the owner
                            CMM.Station cmmStation = new Station(mediaMonitorStation.StationID);
                            CMM.Owner cmmOwner = new Owner(cmmStation.OwnerID);

                            writeStationName = mediaMonitorStation.WriteStationName();

                            if (meterData.AvgPanelists == -1)
                            {
                                writeStationName += "*";
                            }
                            if (meterData.MediaMonitorMarketID != mediaMonitorStation.MediaMonitorMarketID)
                            {
                                writeStationName += "~";
                            }
                            //Get the next row and write out the station
                            rowIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, 0, writeStationName, "", "MediaMonitorMeterCellLightBlackFont");
                            cmmExcelFile.WriteCellData(rowIndex, 1, mediaMonitorFormat.MediaMonitorFormatName, "", "MediaMonitorMeterCellLightBlackFont");
                            cmmExcelFile.WriteCellData(rowIndex, 2, cmmOwner.OwnerName, "", "MediaMonitorMeterCellLightBlackFont");
                        }

                        //create a blank row between format groups
                        rowIndex++;
                        cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");
                    }
                }
                #endregion

                //write the station footer section
                #region

                //create a blank line before summary
                cmmExcelFile.MergeColumnData(rowIndex, 0, 3, "", "", "");

                rowIndex++;
                cmmExcelFile.WriteCellData(rowIndex, 0, "Market Total", "", "MediaMonitorMeterCellLightBlackFont");
                cmmExcelFile.MergeColumnData(rowIndex, 1, 2, "All Monitored Stations Meter Count", "", "MediaMonitorMeterCellLightBlackFont");
                #endregion
                #endregion

                //****************************************************************************************
                //***** STATION DATA
                //****************************************************************************************
                //row starts at 5, so initialize to 4
                rowIndex = 4;
                #region
                for (int formatCounter = 0; formatCounter < mediaMonitorReport.FormatList.Length; formatCounter++)
                {
                    //get the format to work with
                    MediaMonitorFormat mediaMonitorFormat = mediaMonitorReport.FormatList[formatCounter];

                    //filter out records in that format
                    MediaMonitorMeter[] stationMeterDataList = Array.FindAll(currentDataList, x => x.MediaMonitorFormatID == mediaMonitorFormat.MediaMonitorFormatID);
                    if (stationMeterDataList.Length > 0)
                    {

                        MediaMonitorFormat currentMediaMonitorFormat = Report.FindFormatFromCalendar(currentCalendar, mediaMonitorFormat.MediaMonitorFormatID);
                        MediaMonitorFormat previousWeekMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        MediaMonitorFormat previousMonthMediaMonitorFormat = Report.FindFormatFromCalendar(previousMonthCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        MediaMonitorFormat previousWeekYearMediaMonitorFormat = Report.FindFormatFromCalendar(previousWeekYearCalendar, mediaMonitorFormat.MediaMonitorFormatID);

                        rowIndex++;

                        //week over week summary
                        #region
                        //write the format value
                        writeStyleName = Report.ComputeStyle(currentMediaMonitorFormat.FormatAveragePanelist, previousWeekMediaMonitorFormat.FormatAveragePanelist, true);
                        cmmExcelFile.WriteCellData(rowIndex, 4, currentMediaMonitorFormat.FormatAveragePanelist, "one-decimal-center", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekMediaMonitorFormat.FormatAveragePanelist, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 6, currentMediaMonitorFormat.AvgPanelistsPercentage, "percent-one-decimal", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //monthl summary
                        #region
                        //write the format value
                        writeStyleName = Report.ComputeStyle(currentMediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist, previousMonthMediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist, true);
                        cmmExcelFile.WriteCellData(rowIndex, 8, currentMediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist, "one-decimal-center", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthMediaMonitorFormat.MonthlyShareTotal.TotalAvgPanelist, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                        cmmExcelFile.WriteCellData(rowIndex, 10, currentMediaMonitorFormat.AvgPanelistsPercentage, "percent-one-decimal", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //yealry summary
                        #region
                        //write the format value
                        writeStyleName = Report.ComputeStyle(currentMediaMonitorFormat.FormatAveragePanelist, previousWeekYearMediaMonitorFormat.FormatAveragePanelist, true);
                        cmmExcelFile.WriteCellData(rowIndex, 12, currentMediaMonitorFormat.FormatAveragePanelist, "one-decimal-center", writeStyleName);
                        cmmExcelFile.WriteCellData(rowIndex, 13, previousWeekYearMediaMonitorFormat.FormatAveragePanelist, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                        #endregion

                        //week summary
                        #region
                        //sort they filter list in descending our so the highest is at the top
                        columnIndex = 14; //starts at 14 so initialize one back
                        for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                        {
                            NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                            MediaMonitorFormat weekMediaMonitorFormat = Report.FindFormatFromCalendar(releaseCalendar, mediaMonitorFormat.MediaMonitorFormatID);
                 //           weekMediaMonitorFormat.FormatAveragePanelist = Functions.cmm_round3(weekMediaMonitorFormat.FormatAveragePanelist, 1);


                            int nextWeekCounter = calendarCounter + 1;
                            double nextWeekValue = 0;

                            if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                            {
                                nextWeekValue = weekMediaMonitorFormat.FormatAveragePanelist;
                            }
                            else
                            {
                                NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                                MediaMonitorFormat nextWeekMediaMonitorFormat = Report.FindFormatFromCalendar(nextWeekReleaseCalendar, mediaMonitorFormat.MediaMonitorFormatID);
                                {
                                  //  nextWeekMediaMonitorFormat.FormatAveragePanelist = Functions.cmm_round3(nextWeekMediaMonitorFormat.FormatAveragePanelist, 1);
                                    nextWeekValue = nextWeekMediaMonitorFormat.FormatAveragePanelist;

                                }
                            }

                            writeStyleName = Report.ComputeStyle(weekMediaMonitorFormat.FormatAveragePanelist, nextWeekValue, true);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekMediaMonitorFormat.FormatAveragePanelist, "one-decimal-center", writeStyleName);
                        }
                        #endregion

                        //for each format, write out the station
                        #region
                        stationMeterDataList = stationMeterDataList.OrderByDescending(a => a.AvgPanelists).ToList().ToArray();
                        for (int dataCounter = 0; dataCounter < stationMeterDataList.Length; dataCounter++)
                        {

                            MediaMonitorMeter currentWeekStationMeterData = stationMeterDataList[dataCounter];
                            MediaMonitorMeter previousWeekStationMeterData = MediaMonitorMeter.Find(previousWeekCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                            MediaMonitorMeter previousMonthStationMeterData = MediaMonitorMeter.Find(previousMonthCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                            MediaMonitorMeter previousYearStationMeterData = MediaMonitorMeter.Find(previousWeekYearCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                            rowIndex++;

                            //week over week summary
                            #region
                            //write the format value
                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousWeekStationMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 4, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                                }

                                if (previousWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 5, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                                }
                                cmmExcelFile.WriteCellData(rowIndex, 6,"N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelists, previousWeekStationMeterData.AvgPanelists, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 4, currentWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);

                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);

                                cmmExcelFile.WriteCellData(rowIndex, 6, currentWeekStationMeterData.AvgPanelistsPercentage, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                            }
                            #endregion

                            //monthl summary
                            #region
                            //write the format value
                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousMonthStationMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 8,"N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 8, currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, "one-decimal-center", writeStyleName);
                                }

                                if (previousMonthStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 9, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, "one-decimal-center", writeStyleName);
                                }
                                cmmExcelFile.WriteCellData(rowIndex, 10, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");

                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 8, currentWeekStationMeterData.MonthlyAverage.TotalAvgPanelist, "one-decimal-center", writeStyleName);

                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousMonthStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthStationMeterData.MonthlyAverage.TotalAvgPanelist, "one-decimal-center", writeStyleName);
                                cmmExcelFile.WriteCellData(rowIndex, 10, currentWeekStationMeterData.MonthlyAverage.TotalPercent, "percent-one-decimal", "MediaMonitorMeterCellLightBlackFont");
                            }
                            #endregion

                            //yealry summary
                            #region
                            //write the format value

                            if ((currentWeekStationMeterData.AvgPanelists == -1) || (previousYearStationMeterData.AvgPanelists == -1))
                            {
                                if (currentWeekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 12, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 12, currentWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                                }

                                if (previousYearStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, 13,"N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, 13, previousYearStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                                }
                            }
                            else
                            {
                                writeStyleName = Report.ComputeStyle(currentWeekStationMeterData.AvgPanelists, previousYearStationMeterData.AvgPanelists, false);
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, currentWeekStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 12, currentWeekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);


                                writeStyleName = "MediaMonitorMeterCellLightBlackFont";
                                writeStyleName = Report.PreliminaryStyleName(writeStyleName, previousYearStationMeterData.PreliminaryData);
                                cmmExcelFile.WriteCellData(rowIndex, 13, previousYearStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                            }
                            #endregion

                            //week summary
                            #region
                            columnIndex = 14; //starts at 12 so initialize one back
                            for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                            {
                                NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];
                                MediaMonitorMeter weekStationMeterData = MediaMonitorMeter.Find(releaseCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);

                          //      weekStationMeterData.AvgPanelists = Functions.cmm_round3(weekStationMeterData.AvgPanelists,3);

                                int nextWeekCounter = calendarCounter + 1;
                                double nextWeekValue = 0;

                                if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                                {
                                    nextWeekValue = weekStationMeterData.AvgPanelists;
                                }
                                else
                                {
                                    NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];
                                    MediaMonitorMeter nextWeekStationMeterData = MediaMonitorMeter.Find(nextWeekReleaseCalendar.MediaMonitorMeterData, currentWeekStationMeterData.MediaMonitorStationID, mediaMonitorFormat.MediaMonitorFormatID);
                                    nextWeekValue = nextWeekStationMeterData.AvgPanelists;
                                }

                                columnIndex++;
                                if (weekStationMeterData.AvgPanelists == -1)
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "N/A", "center", "MediaMonitorMeterCellLightBlackFont");
                                }
                                else
                                {
                                    writeStyleName = Report.ComputeStyle(weekStationMeterData.AvgPanelists, nextWeekValue, false);
                                    writeStyleName = Report.PreliminaryStyleName(writeStyleName, weekStationMeterData.PreliminaryData);
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, weekStationMeterData.AvgPanelists, "one-decimal-center", writeStyleName);
                                }
                            }
                            #endregion

                        }

                        #endregion

                        rowIndex++; //create a blank row                        
                    }
                }

                //Week Over Week
                rowIndex++;

                cmmExcelFile.WriteCellData(rowIndex, 4, currentCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 5, previousWeekCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 6, "", "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");

                //Month Over Month
                cmmExcelFile.WriteCellData(rowIndex, 8, currentCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 9, previousMonthCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 10, "", "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");

                //Year Week over Year Week
                cmmExcelFile.WriteCellData(rowIndex, 12, currentCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");
                cmmExcelFile.WriteCellData(rowIndex, 13, previousWeekCalendar.TotalMeterCount, "one-decimal-center", "MediaMonitorMeterCellDarkBlackFont");


                //weekly
                columnIndex = 14; //starts at 12 so initialize one back
                for (int calendarCounter = 0; calendarCounter < mediaMonitorReport.NielsenCalendar.Length; calendarCounter++)
                {
                    NielsenCalendar releaseCalendar = mediaMonitorReport.NielsenCalendar[calendarCounter];

                    int nextWeekCounter = calendarCounter + 1;
                    double nextWeekValue = 0;
                    if (nextWeekCounter >= mediaMonitorReport.NielsenCalendar.Length)
                    {
                        nextWeekValue = releaseCalendar.TotalMeterCount;
                    }
                    else
                    {
                        NielsenCalendar nextWeekReleaseCalendar = mediaMonitorReport.NielsenCalendar[nextWeekCounter];

                        nextWeekValue = nextWeekReleaseCalendar.TotalMeterCount;
                    }

                    writeStyleName = Report.ComputeStyle(releaseCalendar.TotalMeterCount, nextWeekValue, false);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, releaseCalendar.TotalMeterCount, "one-decimal-center", writeStyleName);
                }

                #endregion

                #endregion


                cmmExcelFile.Save();
                

                return cmmExcelFile;
            }

            /************************************************************************************************/


        }
        /************************************************************************************************/
        /************************************************************************************************/

        public class Validate
        {

            public static CMM.TallyDayPartStandard[] GetMarketCalendarDayParts(int nielsenCalendarID, int mediaMonitorMarketID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                TallyDayPartStandard[] list = null;
                int counter = 0;
                string localFunction = "Validate.GetMarketCalendarDayParts()";

                try
                {
                    data.StoredProcedure = "MediaMonitorMeter_Process";
                    data.AddParam("@Type", "media-monitor-meter-validate-dayparts");
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
                    dt = data.GetData(true, localFunction);
                    list = new TallyDayPartStandard[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new TallyDayPartStandard();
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
                    //*****************************************************

                    //*****************************************************
                    dt.Dispose();
                    data.Dispose();
                }

                return list;
            }

            public static string ValidMarketData(int nielsenCalendarID, int mediaMonitorMarketID)
            {
                CMM.TallyDayPartStandard[] masterDayPartList = MediaMonitorMeter.GetDayPartList();
                CMM.TallyDayPartStandard[] reportDayPartList = GetMarketCalendarDayParts(nielsenCalendarID, mediaMonitorMarketID);
                string processMessage = "";

                for (int counter = 0; counter < masterDayPartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard masterDayPart = masterDayPartList[counter];
                    masterDayPart.ValidRecord = false;
                    
                    for (int reportCounter = 0; reportCounter < reportDayPartList.Length; reportCounter++)
                    {
                        CMM.TallyDayPartStandard reportDayPart = reportDayPartList[reportCounter];

                        if (masterDayPart.TallyDayPartStandardID == reportDayPart.TallyDayPartStandardID)
                        {
                            masterDayPart.ValidRecord = true ;

                        }
                    }

                }

                masterDayPartList = Array.FindAll(masterDayPartList, x => x.ValidRecord == false);
                if (masterDayPartList.Length > 0)
                {
                    CMM.MediaMonitorMarket mediaMonitorMarket = new MediaMonitorMarket(mediaMonitorMarketID);
                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(nielsenCalendarID);

                    processMessage = "<strong>" + mediaMonitorMarket.MediaMonitorMarketName + " (" + mediaMonitorMarketID + ")<br>";
                    processMessage += "<strong>" + nielsenCalendar.WriteCalendarDate() + " (" + nielsenCalendarID + ")<br>";

                    for (int counter=  0; counter < masterDayPartList.Length; counter++)
                    {
                        CMM.TallyDayPartStandard dayPart = masterDayPartList[counter];
                        processMessage += "<strong>" + dayPart.DayPartStandardName + " (" + dayPart.TallyDayPartStandardID + ")<br>";
                    }
                }
                
                
                
                return processMessage;
            }

            public static void SendEmail(string errorMessage)
            {

                //build the new email
                Email email = new Email(Email.CONNECT, 345);

                //and who to send it to
                Personnel personnel = new Personnel(36353);
                email.To = personnel.Email;

                //make updates to subject and message
                email.Message = Functions.cmm_replace(email.Message, "[ERROR_MESSAGE]", errorMessage);
                email.Send();
            }

        }
    }
}
