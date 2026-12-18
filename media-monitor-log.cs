using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class MediaMonitorLog
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 230;
        /*************************************************************************/

        #region
        /*************************************************************************/
        public const int MasterTableID = 488;
        /*************************************************************************/

        public int MediaMonitorLogID = 0;
        public int MediaMonitorStationID = 0;
        public int CMMStationID = 0;
        public int MediabaseSongID = 0;

        public string Type = "";
        public string StartTime = "";
        public string EndTime = "";
        public int TitleID = 0;
        public int AircheckID = 0;
        public int MetaTitleID = 0;
        public string CreativeID = "";
        public int MMICreativeID = 0;
        public int ClassID = 0;
        public string Class = "";
        public string AccountTitle = "";
        public string ParentArtist = "";
        public string BuyType = "";


        //for generating report
        public string TAAScore = "";
        public string TAADate = "";
        public string TAAStation = "";
        //non-db
        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public MediaMonitorLog(int mediaMonitorLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorLog(int)";

            try
            {
                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-information");
                data.AddParam("@MediaMonitorLogID", mediaMonitorLogID);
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
                log.AddNote("mediaMonitorLogID", mediaMonitorLogID);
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
        public MediaMonitorLog()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediaMonitorLog.LoadRecord(" + function + ")";

            try
            {
                this.MediaMonitorLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorLogID", localFunction));
                this.MediaMonitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorStationID", localFunction));
                this.Type = DatabaseConnect.DataRowField(row, "Type", localFunction);
                this.StartTime = DatabaseConnect.DataRowField(row, "StartTime", localFunction);
                this.EndTime = DatabaseConnect.DataRowField(row, "EndTime", localFunction);
                this.TitleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TitleID", localFunction));
                this.AircheckID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AircheckID", localFunction));
                this.MetaTitleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MetaTitleID", localFunction));
                this.MMICreativeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MMICreativeID", localFunction));
                this.ClassID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ClassID", localFunction));
                this.CreativeID = DatabaseConnect.DataRowField(row, "CreativeID", localFunction);
                this.Class = DatabaseConnect.DataRowField(row, "Class", localFunction);
                this.AccountTitle = DatabaseConnect.DataRowField(row, "AccountTitle", localFunction);
                this.ParentArtist = DatabaseConnect.DataRowField(row, "ParentArtist", localFunction);
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MediaMonitorLog.MasterTableID, fieldName, this.MediaMonitorLogID, fieldValue, trackChanges);
        }
        public static string Update(int mediaMonitorLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediaMonitorLog mediaMonitorLog = new MediaMonitorLog(mediaMonitorLogID);
            mediaMonitorLog.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int mediaMonitorLogID)
        {
            MediaMonitorLog mediaMonitorLog = new MediaMonitorLog(mediaMonitorLogID);
            return mediaMonitorLog.Remove();
        }
        public string Remove()
        {
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void RemoveByStationAndDate(int mediaMonitorStationID, string startTime, string endTime)
        {
            string localFunction = "MediaMonitorLog.RemoveByStationAndDate()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-remove-by-station-date");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                data.AddParam("@StartTime", Functions.cmm_cstr(Functions.cmm_datetime(startTime)));
                data.AddParam("@EndTime", Functions.cmm_cstr(Functions.cmm_datetime(endTime)));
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "MediaMonitorLog.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-add");
                data.AddParam("@MediaMonitorStationID", this.MediaMonitorStationID);
                data.AddParam("@MediaMonitorType", this.Type);
                data.AddParam("@StartTime", this.StartTime);
                data.AddParam("@EndTime", this.EndTime);
                data.AddParam("@TitleID", this.TitleID);
                data.AddParam("@AircheckID", this.AircheckID);
                data.AddParam("@MetaTitleID", this.MetaTitleID);
                data.AddParam("@CreativeID", this.CreativeID);
                data.AddParam("@MMICreativeID", this.MMICreativeID);
                data.AddParam("@ClassID", this.ClassID);
                data.AddParam("@Class", this.Class);
                data.AddParam("@AccountTitle", this.AccountTitle);
                data.AddParam("@ParentArtist", this.ParentArtist);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                this.MediaMonitorLogID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MediaMonitorLogID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MediaMonitorLogID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        public static void UpdateLastUpdated(int mediaMonitorStationID)
        {
            string localFunction = "MediaMonitorLog.UpdateLastUpdated()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-update-last-updated");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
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

        #region
        public static MediaMonitorLog[] ListByStationTime(int mediaMonitorStationID, string startTime, string endTime)
        {
            string localFunction = "MediaMonitorLog.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorLog[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-list-by-station-by-time");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                data.AddParam("@StartTime", startTime);
                data.AddParam("@EndTime", endTime);
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorLog();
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

        public static void CleanUp()
        {
            string localFunction = "MediaMonitorLog.CleanUp()";
            DatabaseConnect data = new DatabaseConnect();
            int cleanUpMonths = CMM.Functions.cmm_cint(GlobalSettings.GetValue(250));

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-clean-up");
                data.AddParam("@CleanUpMonths", cleanUpMonths);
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

        public static Personnel FindUserByApi(string apiToken)
        {
            string localFunction = "MediaMonitorLog.FindUserByApi";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel personnel = new Personnel();

            if (!string.IsNullOrEmpty(apiToken))
            {
                try
                {

                    data.StoredProcedure = "Personnel_Process";
                    data.AddParam("@Type", "personnel-mediamonitor-apitoken");
                    data.AddParam("@APItoken", apiToken);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        personnel.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("APItoken", apiToken);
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

            return personnel;
        }
        public static string FullTypeName(string type)
        {
            switch (type)
            {
                case "S":
                    return "Spots";
                case "O":
                    return "Other";
                case "M":
                    return "Music";
                default:
                    return type;


            }
        }
       
        public class GenerateReport
        {
            public string StationCalls = "";
            public string StartDate = "";
            public string EndDate = "";
            public bool SeperateTab = false;
            public int PersonnelID = 0;
            public string APIToken = "";
            public bool SendEmail = false;
            public bool CreateExcel = false;
            public bool ForcePullLog = false;

            //for processing
            public Logs[] MediaMonitorStationLog = null;
            public string FullStartDateTime = "";
            public string FullEndDateTime = "";

            //
            public string FileName = "";
            public string FullFilePath = "";
            public int PersonnelFileDownloadID = 0;
            public GenerateReport()
            {

            }

            public void GetFullPath()
            {
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    //getthe foldoer
                    CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorLog.CriticalMassMediaAppID);
                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string fileName = "media-monitor-log";
                    string timeStamp = Functions.DateTimeStamp();
                    fileName += "_" + timeStamp;
                    fileName += ".xlsx";

                    this.FileName = fileName;
                    this.FullFilePath = folderPath + this.FileName;
                }
                catch
                {
                }


            }
            public string DownloadLink()
            {
                string link = "";
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL);                

                return link;
            }

            public string BuildLink()
            {
                string apiLink = "http://api.criticalmassmedia.com/api/denis.aspx?fn=mediaMonitorGenerateReport&StationCalls=[STATIONCALL_VALUE]&StartDate=[STARTDATE_VALUE]&EndDate=[ENDDATE_VALUE]&SeperateTab=[SEPERATETAB_VALUE]&APIToken=[APITOKEN_VALUE]&CreateExcel=[CREATEEXCEL_VALUE]&ForcePull=[FORCEPULL_VALUE]";

                int userID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(userID);

                apiLink = Functions.cmm_replace(apiLink, "[STATIONCALL_VALUE]", this.StationCalls);
                apiLink = Functions.cmm_replace(apiLink, "[STARTDATE_VALUE]", Functions.cmm_date(this.StartDate));
                apiLink = Functions.cmm_replace(apiLink, "[ENDDATE_VALUE]", Functions.cmm_date(this.EndDate));
                apiLink = Functions.cmm_replace(apiLink, "[SEPERATETAB_VALUE]", Functions.CBoolToNumber(this.SeperateTab));
                apiLink = Functions.cmm_replace(apiLink, "[APITOKEN_VALUE]", personnel.MediaMonitorAPIToken);
                apiLink = Functions.cmm_replace(apiLink, "[CREATEEXCEL_VALUE]", Functions.CBoolToNumber(this.CreateExcel));
                apiLink = Functions.cmm_replace(apiLink, "[FORCEPULL_VALUE]", Functions.CBoolToNumber(this.ForcePullLog));

                string fullLink = "<a href='" + apiLink + "' target=\"_blank\">" + apiLink + "</a>";

                return fullLink;

            }
            public string BuildReport()
            {
                CMM.Personnel personnel = new Personnel();
                CMM.MediaMonitorStation[] stationList = CMM.MediaMonitorStation.List();
                System.Xml.Serialization.XmlSerializer errorSerializer = null;
                string errorXML = "";

                //Get the record the we will want to 
                MediaMonitorLog.MediaMonitorData mediaMonitorData = new MediaMonitorLog.MediaMonitorData();
                mediaMonitorData.ProcessSuccess = true;

                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorsWebService.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    mediaMonitorData.ProcessSuccess = false;
                    mediaMonitorData.ProcessMessage = "System is currently Turned Off";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());                    
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }
                #endregion

                //validate
                #region
                this.StationCalls = Functions.UpperCase(this.StationCalls);
                if (string.IsNullOrEmpty(this.StationCalls))
                {
                    mediaMonitorData.ProcessSuccess = false;
                    mediaMonitorData.ProcessMessage = "No Stations were entered";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                this.StartDate = Functions.cmm_date(this.StartDate);

                if (string.IsNullOrEmpty(this.StartDate))
                {
                    mediaMonitorData.ProcessSuccess = false;
                    mediaMonitorData.ProcessMessage = "Please enter a valid Start Date (MM/DD/YY)";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                if (!string.IsNullOrEmpty(this.EndDate))
                {
                    this.EndDate = Functions.cmm_date(this.EndDate);
                    if (string.IsNullOrEmpty(this.EndDate))
                    {
                        mediaMonitorData.ProcessSuccess = false;
                        mediaMonitorData.ProcessMessage = "Please enter a valid End Date (MM/DD/YY)";

                        errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                        using (StringWriter textWriter = new StringWriter())
                        {
                            errorSerializer.Serialize(textWriter, mediaMonitorData);
                            errorXML = textWriter.ToString();
                        }
                        return errorXML;
                    }
                }
                else
                {
                    this.EndDate = this.StartDate;
                }

                if (this.PersonnelID > 0)
                {
                    personnel = new Personnel(this.PersonnelID);
                    if (personnel.PersonnelID == 0)
                    {
                        {
                            mediaMonitorData.ProcessSuccess = false;
                            mediaMonitorData.ProcessMessage = "Invalid User ID";

                            errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                            using (StringWriter textWriter = new StringWriter())
                            {
                                errorSerializer.Serialize(textWriter, mediaMonitorData);
                                errorXML = textWriter.ToString();
                            }
                            return errorXML;
                        }
                    }
                }
                else
                {
                    personnel = MediaMonitorLog.FindUserByApi(this.APIToken);
                    if (personnel.PersonnelID == 0)
                    {
                        mediaMonitorData.ProcessSuccess = false;
                        mediaMonitorData.ProcessMessage = "Invalid API Token";

                        errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                        using (StringWriter textWriter = new StringWriter())
                        {
                            errorSerializer.Serialize(textWriter, mediaMonitorData);
                            errorXML = textWriter.ToString();
                        }
                        return errorXML;
                    }
                }

                //5.2.22
                if (!personnel.MediaMonitorAPIAccess)
                {
                    mediaMonitorData.ProcessSuccess = false;
                    mediaMonitorData.ProcessMessage = "You don't have access to Media Monitors";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                string[] stationArray = Functions.Split(this.StationCalls);
                this.MediaMonitorStationLog = new MediaMonitorLog.GenerateReport.Logs[stationArray.Length];

                for (int counter= 0; counter < stationArray.Length; counter++)
                {
                    string findStation = CMM.Functions.cmm_cstr(stationArray[counter]);
                    CMM.MediaMonitorStation mediaMonitorStation = CMM.MediaMonitorStation.Find(stationList, findStation);

                    this.MediaMonitorStationLog[counter] = new Logs();

                    this.MediaMonitorStationLog[counter].MediabaseMonitorStationID = mediaMonitorStation.MediaMonitorStationID;

                }

                #endregion

                //if we have an issue, then return that
                if (!mediaMonitorData.ProcessSuccess)
                {
                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());
                    errorXML = "";
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                //get easy variables to work with for the date
                int processStartYear = Functions.GetYear(this.StartDate);
                int processStartMonth = Functions.GetMonthNumber(this.StartDate);
                int processStartDay = Functions.GetDayOfMonth(this.StartDate);
                int processEndYear = Functions.GetYear(this.EndDate);
                int processEndMonth = Functions.GetMonthNumber(this.EndDate);
                int processEndDay = Functions.GetDayOfMonth(this.EndDate);

                //create the start/end variables based on the dates above
                DateTime startDate = new DateTime(processStartYear, processStartMonth, processStartDay, 00, 00, 0);
                DateTime endDate = new DateTime(processEndYear, processEndMonth, processEndDay, 23, 59, 59);

                //get the formatted date that works best with MediaMonitors 
                string formatStartDate = CMM.MediaMonitorsWebService.FormatDate(startDate);
                string formatEndDate = CMM.MediaMonitorsWebService.FormatDate(endDate);

                this.FullStartDateTime = formatStartDate;
                this.FullEndDateTime = formatEndDate;


                
                //we need to load the logs
                for (int stationCounter = 0; stationCounter < this.MediaMonitorStationLog.Length; stationCounter++)
                {
                    GenerateReport.Logs reportLog = this.MediaMonitorStationLog[stationCounter];
                    if (reportLog.MediabaseMonitorStationID > 0 )
                    {
                        MediaMonitorLog[] monitorLogList = CMM.MediaMonitorLog.ListByStationTime(reportLog.MediabaseMonitorStationID, this.FullStartDateTime, this.FullEndDateTime);
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.GetByStationID(reportLog.MediabaseMonitorStationID);
                        reportLog.MediaMonitorStation = mediaMonitorStation;

                        //we need to manaully get the data
                        if ((monitorLogList.Length == 0) || (this.ForcePullLog))
                        {
                            string startLogDate = CMM.Functions.cmm_date(this.StartDate);
                            string endLogDate = CMM.Functions.cmm_date(this.EndDate);

                            MediaMonitorLog.ProcessLog processLog = new ProcessLog();
                            processLog.MediaMonitorStationID = reportLog.MediabaseMonitorStationID;
                            processLog.PersonnelID = personnel.PersonnelID;
                            processLog.StartDate = startLogDate;
                            processLog.EndDate = endLogDate;
                            processLog.Add();

                            //let'es make sure it's not on the list of stations to get
                            CMM.Station cmmStation = new Station(reportLog.MediaMonitorStation.StationID);
                            if (!mediaMonitorStation.TrackLogs)
                            {
                                mediaMonitorStation.Update("TrackLogs", true);
                            }
                            cmmStation.Update("MediaMonitorLastRequested", "getdate()");
                            int numRequested = cmmStation.MediaMonitorRequestedCount;
                            numRequested++;
                            cmmStation.Update("MediaMonitorRequestedCount", numRequested);
                            mediaMonitorData.ProcessSuccess = false;

                            if (!string.IsNullOrEmpty(mediaMonitorData.ProcessMessage))
                            {
                                mediaMonitorData.ProcessMessage += ";";
                            }
                            if (this.ForcePullLog)
                            {
                                mediaMonitorData.ProcessMessage += "Data being Re-Downloaded " + reportLog.MediaMonitorStation.WriteStationName() + " request has been made";
                            }
                            else
                            {
                                mediaMonitorData.ProcessMessage += "Data not found for " + reportLog.MediaMonitorStation.WriteStationName() + " request has been made";
                            }
                        }
                        else
                        {
                            reportLog.MediaMonitorLogList = monitorLogList;

                            //get the TAA
                            string mondayDate = Functions.cmm_mondaysDate(this.StartDate);

                            reportLog.TAAScoreList = CMM.TAAScore.ListByStationByDate(mediaMonitorStation.StationID, mondayDate);

                            if (reportLog.TAAScoreList.Length > 0)
                            {
                                reportLog.TAAStation = reportLog.MediaMonitorStation.StationCalls;
                            }
                        }
                    }
                    else
                    {
                        reportLog.Message = "Not a Media Monitor Station";
                    }
                                                        
                }

                //if we have an issue, then return that
                if (!mediaMonitorData.ProcessSuccess)
                {
                    errorSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());                   
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, mediaMonitorData);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                //after all is said and done let's
                //if we don't have any taa scores, then let's try and get it from another station
                for (int stationCounter = 0; stationCounter < this.MediaMonitorStationLog.Length; stationCounter++)
                {
                    GenerateReport.Logs reportLog1 = this.MediaMonitorStationLog[stationCounter];

                    if (reportLog1.TAAScoreList.Length == 0)
                    {
                        for (int stationCounter2 = 0; stationCounter2 < this.MediaMonitorStationLog.Length; stationCounter2++)
                        {
                            GenerateReport.Logs reportLogCheck = this.MediaMonitorStationLog[stationCounter2];
                            if (reportLogCheck.TAAScoreList.Length > 0)
                            {
                                reportLog1.TAAScoreList = reportLogCheck.TAAScoreList;
                                reportLog1.TAAStation = reportLogCheck.TAAStation;
                                break;
                            }

                        }
                    }



                }

                //let's update the TAA Scores/Date, Station
                for (int stationCounter = 0; stationCounter < this.MediaMonitorStationLog.Length; stationCounter++)
                {
                    GenerateReport.Logs reportStation = this.MediaMonitorStationLog[stationCounter];

                    for (int logCounter = 0; logCounter < reportStation.MediaMonitorLogList.Length; logCounter++)
                    {
                        MediaMonitorLog monitorLog = reportStation.MediaMonitorLogList[logCounter];

                        if (monitorLog.MediabaseSongID > 0)
                        {
                            CMM.TAAScore tAAScore = CMM.TAAScore.GetScore(reportStation.TAAScoreList, monitorLog.MediabaseSongID);

                            monitorLog.TAAScore = tAAScore.Score.ToString();
                            monitorLog.TAADate = Functions.cmm_date(tAAScore.ScoreDate);
                            monitorLog.TAAStation = reportStation.TAAStation;
                        }
                    }                   
                }

                //we made it this far so we shoudl be ready to build
                //now write this to the serializer
                mediaMonitorData.ProcessSuccess = true;
                mediaMonitorData.ProcessMessage = "success";

                mediaMonitorData.Stations = new MediaMonitorData.StationData[this.MediaMonitorStationLog.Length];
                for (int stationCounter = 0; stationCounter < this.MediaMonitorStationLog.Length; stationCounter++)
                {
                    mediaMonitorData.Stations[stationCounter] = new MediaMonitorData.StationData();
                    CMM.MediaMonitorLog.MediaMonitorData.StationData monitorDataStation = mediaMonitorData.Stations[stationCounter];

                    GenerateReport.Logs stationLog = this.MediaMonitorStationLog[stationCounter];
                    monitorDataStation.StationName = stationLog.MediaMonitorStation.StationCalls;
                    monitorDataStation.StationLog = new MediaMonitorData.LogRecord[stationLog.MediaMonitorLogList.Length];


                    /*************************************************************/
                    //10.3.25 - Let's try and get the CRG Value
                    /*************************************************************/
                    #region
                    //build  Song List, so we can get the CRG
                    CMM.NPG.Song[] songList = new NPG.Song[stationLog.MediaMonitorLogList.Length];
                    for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                    {
                        MediaMonitorLog logRecord = stationLog.MediaMonitorLogList[songCounter];
                        songList[songCounter] = new NPG.Song();
                        songList[songCounter].MediabaseSongID = logRecord.MediabaseSongID;
                    }

                    //get reid of any that have no MBSID
                    songList = Array.FindAll(songList, x => x.MediabaseSongID > 0);

                    //get the cmm station
                    CMM.Station cmmStation = new CMM.Station(stationLog.MediaMonitorStation.StationID);
                    CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

                    //set the CRG
                    songList = CMM.NPG.Song.SetGenreTempoCRG(songList, mediabaseStation.MediabaseFormatID);
                    songList = CMM.NPG.Song.SetCategoryName(songList, cmmStation.StationID);

                    //11.17.25 - get the most recent Research Dates
                    songList = CMM.NPG.Song.GetMostRecentOMTCallout(songList, cmmStation.StationID);

                    #endregion
                    /*************************************************************/

                    //dionx
                    int recordCounter = -1;
                    string lastTime = "";
                    MediaMonitorData.LogRecord previousLogRecord = null;

                    for (int logCounter = 0; logCounter < stationLog.MediaMonitorLogList.Length; logCounter++)
                    {

                        MediaMonitorLog logRecord = stationLog.MediaMonitorLogList[logCounter];
                        MediaMonitorData.LogRecord monitorDataStationLog = null;


                        //if we have a gap in time
                        if ((logRecord.StartTime != lastTime) && (!string.IsNullOrEmpty(lastTime)))
                        {

                            Array.Resize(ref monitorDataStation.StationLog, monitorDataStation.StationLog.Length + 1);

                            recordCounter++;
                            monitorDataStation.StationLog[recordCounter] = new MediaMonitorData.LogRecord();
                            monitorDataStationLog = monitorDataStation.StationLog[recordCounter];

                            monitorDataStationLog.Type = "O";
                            monitorDataStationLog.StartTime = lastTime;
                            monitorDataStationLog.EndTime = logRecord.StartTime;
                            monitorDataStationLog.TitleID = "0";
                            monitorDataStationLog.Title = "Other";
                            monitorDataStationLog.Artist = "Content";
                            monitorDataStationLog.StationCalls = stationLog.MediaMonitorStation.StationCalls;
                            monitorDataStationLog.MediabaseSongID = "0";
                            monitorDataStationLog.TAAScore = "0";
                            monitorDataStationLog.TAADate = "";
                            monitorDataStationLog.TAAStation = "";
                            monitorDataStationLog.CRG = "X";
                            monitorDataStationLog.Category = "N/A";
                        }

                        //if it's the first record
                        if (string.IsNullOrEmpty(lastTime))
                        {
                            Array.Resize(ref monitorDataStation.StationLog, monitorDataStation.StationLog.Length + 1);

                            recordCounter++;
                            monitorDataStation.StationLog[recordCounter] = new MediaMonitorData.LogRecord();
                            monitorDataStationLog = monitorDataStation.StationLog[recordCounter];

                            DateTime firstDateTime = new DateTime(Functions.GetYear(logRecord.StartTime), Functions.GetMonthNumber(logRecord.StartTime), Functions.GetDayOfMonth(logRecord.StartTime), 0, 0, 0);

                            monitorDataStationLog.Type = "O";
                            monitorDataStationLog.StartTime = firstDateTime.ToString();
                            monitorDataStationLog.EndTime = logRecord.StartTime;
                            monitorDataStationLog.TitleID = "0";
                            monitorDataStationLog.Title = "Other";
                            monitorDataStationLog.Artist = "Content";
                            monitorDataStationLog.StationCalls = stationLog.MediaMonitorStation.StationCalls;
                            monitorDataStationLog.MediabaseSongID = "0";
                            monitorDataStationLog.TAAScore = "0";
                            monitorDataStationLog.TAADate = "";
                            monitorDataStationLog.TAAStation = "";
                            monitorDataStationLog.CRG = "X";
                            monitorDataStationLog.Category = "N/A";

                        }

                        //add the record to the log
                        recordCounter++;

                        string crgValue = "X";
                        string songCategory = "N/A";

                        string omtResearchDate = "N/A";
                        int omtResearchScore = 0;

                        string calloutResearchDate = "N/A";
                        int calloutResearchScore = 0;
                        
                        if (logRecord.MediabaseSongID > 0)
                        {
                            CMM.NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(songList, logRecord.MediabaseSongID);

                            //10.3.25 - Lets get the song - crg
                            #region
                            crgValue = npgSong.GRC;
                            if (string.IsNullOrEmpty(crgValue))
                            {
                                crgValue = "U";
                            }
                            #endregion

                            //10.3.25 - Lets get the song category
                            #region
                            songCategory = npgSong.SongCategoryName;
                            if (string.IsNullOrEmpty(songCategory))
                            {
                                songCategory = "N/A";
                            }
                            #endregion

                            //11.17.25 - Set Most Recent OMT/Callout
                            #region
                            if (!string.IsNullOrEmpty(npgSong.MostRecentOMTDate))
                            {
                                omtResearchDate = CMM.Functions.cmm_date(npgSong.MostRecentOMTDate);
                                omtResearchScore = npgSong.MostRecentOMTScore;
                            }

                            if (!string.IsNullOrEmpty(npgSong.MostRecentCalloutDate))
                            {
                                calloutResearchDate = CMM.Functions.cmm_date(npgSong.MostRecentCalloutDate);
                                calloutResearchScore = npgSong.MostRecentCalloutScore;
                            }
                            
                            #endregion
                        }



                        monitorDataStation.StationLog[recordCounter] = new MediaMonitorData.LogRecord();
                        monitorDataStationLog = monitorDataStation.StationLog[recordCounter];
                        monitorDataStationLog.Type = logRecord.Type;
                        monitorDataStationLog.StartTime = logRecord.StartTime;
                        monitorDataStationLog.EndTime = logRecord.EndTime;
                        monitorDataStationLog.TitleID = logRecord.TitleID.ToString();
                        monitorDataStationLog.Title = logRecord.AccountTitle;
                        monitorDataStationLog.Artist = logRecord.ParentArtist;
                        monitorDataStationLog.StationCalls = stationLog.MediaMonitorStation.StationCalls;
                        monitorDataStationLog.MediabaseSongID = logRecord.MediabaseSongID.ToString();
                        monitorDataStationLog.TAAScore = logRecord.TAAScore;
                        monitorDataStationLog.TAADate = logRecord.TAADate;
                        monitorDataStationLog.TAAStation = logRecord.TAAStation;
                        monitorDataStationLog.CRG = crgValue;
                        monitorDataStationLog.Category = songCategory;

                        //monitorDataStationLog.ResearchDate = mostRecentResearchDate;
                        //monitorDataStationLog.ResearchType = mostRecentResearchType;

                        monitorDataStationLog.OMTDate = omtResearchDate;
                        monitorDataStationLog.OMTScore = omtResearchScore;

                        monitorDataStationLog.CalloutDate = calloutResearchDate;
                        monitorDataStationLog.CalloutScore = calloutResearchScore;


                        //compare to see if they are the same
                        MediaMonitorData.LogRecord.CombineLogRecords(previousLogRecord, monitorDataStationLog);

                        lastTime = monitorDataStationLog.EndTime;
                    }

                    //this will add time on to the very last record to get it to 11:59:59 for the day
                    if (!string.IsNullOrEmpty(lastTime))
                    {
                        Array.Resize(ref monitorDataStation.StationLog, monitorDataStation.StationLog.Length + 1);

                        recordCounter++;
                        monitorDataStation.StationLog[recordCounter] = new MediaMonitorData.LogRecord();
                        MediaMonitorData.LogRecord monitorDataStationLog = monitorDataStation.StationLog[recordCounter];
                        monitorDataStationLog.Type = "O";
                        monitorDataStationLog.StartTime = lastTime;

                        DateTime lastRecordDateTime = new DateTime(Functions.GetYear(lastTime), Functions.GetMonthNumber(lastTime), Functions.GetDayOfMonth(lastTime), 23, 59, 59);
                        lastRecordDateTime = lastRecordDateTime.AddSeconds(1);

                        monitorDataStationLog.EndTime = lastRecordDateTime.ToString();
                        monitorDataStationLog.TitleID = "0";
                        monitorDataStationLog.Title = "Other";
                        monitorDataStationLog.Artist = "Content";
                        monitorDataStationLog.StationCalls = stationLog.MediaMonitorStation.StationCalls;
                        monitorDataStationLog.MediabaseSongID = "0";
                        monitorDataStationLog.TAAScore = "0";
                        monitorDataStationLog.TAADate = "";
                        monitorDataStationLog.TAAStation = "";
                        monitorDataStationLog.CRG = "X";
                        monitorDataStationLog.Category = "N/A";
                    }

                    //filter out the recordds
                    if (monitorDataStation.StationLog != null)
                    {
                        monitorDataStation.StationLog = Array.FindAll(monitorDataStation.StationLog, x => x.ValidRecord == true);
                    }


                    //now that we have all the gaps in the logs, let's loop through again and see if we can find quarter wraps
                    MediaMonitorData.LogRecord[] newLogRecordList = new MediaMonitorData.LogRecord[monitorDataStation.StationLog.Length];
                    int newRecordCounter = -1;
                    for (int logCounter = 0; logCounter < monitorDataStation.StationLog.Length; logCounter++)
                    {
                        MediaMonitorData.LogRecord logRecord = monitorDataStation.StationLog[logCounter];

                        newRecordCounter++;
                        newLogRecordList[newRecordCounter] = logRecord;
                        MediaMonitorData.LogRecord newLogRecord = newLogRecordList[newRecordCounter];

                        if (logCounter > 0)
                        {
                            int newMinute = newLogRecord.LogWrapsQuarterHours();

                            if (newMinute != -1)
                            {
                                DateTime convertDateTime = Functions.GetDateTime(newLogRecord.StartTime);
                                DateTime newDateTime;

                                if (newMinute == 0)
                                {
                                    newDateTime = new DateTime(convertDateTime.Year, convertDateTime.Month, convertDateTime.Day, convertDateTime.Hour, newMinute, 0);
                                    newDateTime = newDateTime.AddHours(1);
                                }
                                else
                                {
                                    newDateTime = new DateTime(convertDateTime.Year, convertDateTime.Month, convertDateTime.Day, convertDateTime.Hour, newMinute, 0);
                                }

                                string endTime = newLogRecord.EndTime;
                                newLogRecord.EndTime = newDateTime.ToString();

                                Array.Resize(ref newLogRecordList, newLogRecordList.Length + 1);

                                newRecordCounter++;
                                newLogRecordList[newRecordCounter] = new MediaMonitorData.LogRecord();
                                newLogRecordList[newRecordCounter] = newLogRecord.DeepCopy();

                                newLogRecordList[newRecordCounter].StartTime = newDateTime.ToString();
                                newLogRecordList[newRecordCounter].EndTime = endTime;
                            }
                        }
                    }


                    monitorDataStation.StationLog = newLogRecordList;

                }
                

                if (!this.SeperateTab)
                {
                    int totalLogs = 0;
                    for (int stationCounter = 0; stationCounter < mediaMonitorData.Stations.Length; stationCounter++)
                    {
                        MediaMonitorData.StationData stationData = mediaMonitorData.Stations[stationCounter];
                        stationData.AllStation = false;
                        totalLogs += stationData.StationLog.Length;
                    }


                    int numStations = mediaMonitorData.Stations.Length;
                    Array.Resize(ref mediaMonitorData.Stations, numStations + 1);

                    mediaMonitorData.Stations[numStations] = new MediaMonitorData.StationData();
                    mediaMonitorData.Stations[numStations].AllStation = true;
                    mediaMonitorData.Stations[numStations].StationLog = new MediaMonitorData.LogRecord[totalLogs];

                    int recordCounter = -1;
                    for (int stationCounter = 0; stationCounter < mediaMonitorData.Stations.Length - 1; stationCounter++)
                    {
                        MediaMonitorData.StationData stationData = mediaMonitorData.Stations[stationCounter];

                        for (int counter = 0; counter < stationData.StationLog.Length; counter++)
                        {
                            MediaMonitorData.LogRecord logRecord = stationData.StationLog[counter];


                            recordCounter++;
                            mediaMonitorData.Stations[numStations].StationLog[recordCounter] = logRecord;
                        }
                    }

                    mediaMonitorData.Stations = Array.FindAll(mediaMonitorData.Stations, x => x.AllStation == true);

                }

                string finalXML = "";


                //if we want to create the excel file
                if (this.CreateExcel)
                {
                    MediaMonitorLog.Excel.GenerateExcelFile(this, mediaMonitorData);

                    MediaMonitorLog.MediaMonitorData mediaMonitorDataExcel = new MediaMonitorLog.MediaMonitorData();
                    mediaMonitorDataExcel.FileName = this.FileName;
                    mediaMonitorDataExcel.DownloadLink = this.DownloadLink();
                    mediaMonitorDataExcel.ProcessSuccess = true;
                    mediaMonitorDataExcel.ProcessMessage = "success";

                    //write out the data
                    System.Xml.Serialization.XmlSerializer xmlSerializerExcel = new System.Xml.Serialization.XmlSerializer(mediaMonitorDataExcel.GetType());

                    using (StringWriter textWriter = new StringWriter())
                    {
                        xmlSerializerExcel.Serialize(textWriter, mediaMonitorDataExcel);
                        finalXML = textWriter.ToString();
                    }

                }
                else
                {

                    //write out the data
                    System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(mediaMonitorData.GetType());

                    using (StringWriter textWriter = new StringWriter())
                    {
                        xmlSerializer.Serialize(textWriter, mediaMonitorData);
                        finalXML = textWriter.ToString();
                    }
                }

                return finalXML;
            }
            
            public static void Test()
            {
                CMM.MediaMonitorLog.GenerateReport mediaMonitorLogReport = new CMM.MediaMonitorLog.GenerateReport();
                mediaMonitorLogReport.StationCalls = "KASE-FM";
                mediaMonitorLogReport.StartDate = "10/31/25";
                mediaMonitorLogReport.EndDate = "11/15/25";
                mediaMonitorLogReport.PersonnelID = 36353;
                mediaMonitorLogReport.SeperateTab = false;
                mediaMonitorLogReport.APIToken = "";
                mediaMonitorLogReport.SendEmail = false;
                mediaMonitorLogReport.CreateExcel = true;
                string resultMessage = mediaMonitorLogReport.BuildReport();
            }

            public class Logs
            {
                public int MediabaseMonitorStationID = 0;
                public int CMMStationID = 0;
                public MediaMonitorLog[] MediaMonitorLogList = new MediaMonitorLog[0];
                public CMM.TAAScore[] TAAScoreList = new TAAScore[0];
                public string TAAStation = "";
                public string Message = "";

                public MediaMonitorStation MediaMonitorStation = new MediaMonitorStation();

                public Logs()
                {

                }
            }
        }

        public class Excel
        {

            public Excel() { }
           
            
            public static void GenerateExcelFile(GenerateReport report, MediaMonitorLog.MediaMonitorData mediaMonitorData)
            {
                try
                {
                    int rowIndex = 0;
                    int columnIndex = 0;
                    int worksheetCounter = 0;

                    string filePath = Globals.ClientSaveAsPath();
                    string dateTimeStamp = Functions.DateTimeStamp();

                    report.GetFullPath();

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(report.FullFilePath, false);
                    cmmExcelFile.SetUser(report.PersonnelID);

                    for (int stationCounter = 0; stationCounter < mediaMonitorData.Stations.Length; stationCounter++)
                    {
                        CMM.MediaMonitorLog.GenerateReport.Logs reportLog = report.MediaMonitorStationLog[stationCounter];
                        CMM.MediaMonitorLog.MediaMonitorData.StationData mediaMonitorStation = mediaMonitorData.Stations[stationCounter];

                        bool writeHeaderRow = false;


                        if ((stationCounter == 0) || (report.SeperateTab))
                        {
                            writeHeaderRow = true;                            
                        }

                        if (writeHeaderRow)
                        {
                            if (stationCounter == 0)
                            {
                                if (!report.SeperateTab)
                                {
                                    cmmExcelFile.UpdateTabName("Report");
                                }
                                else
                                {
                                    cmmExcelFile.UpdateTabName(mediaMonitorStation.StationName);
                                }
                            }
                            else
                            {
                                worksheetCounter++;
                                cmmExcelFile.NewWorkSheet(worksheetCounter, mediaMonitorStation.StationName);
                                rowIndex = 0;
                            }


                            /******************************/
                            //Header Row
                            /******************************/
                            #region
                            columnIndex = -1;

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Type", "", 125);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Start", "time", 200);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "End", "time", 200);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "TitleID", "", 100);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "", 500);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "", 400);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 100);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "", 100);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA", "", 100);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA\nDate", "", 100);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA\nStation", "", 100);
                            #endregion
                        }

                        for (int counter = 0; counter < mediaMonitorStation.StationLog.Length; counter++)
                        {
                            MediaMonitorData.LogRecord mediaMonitorLog = mediaMonitorStation.StationLog[counter];

                            columnIndex = -1;
                            rowIndex++;

                            columnIndex++;
                            string fullTypeName = CMM.MediaMonitorLog.FullTypeName(mediaMonitorLog.Type);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, fullTypeName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_datetime(mediaMonitorLog.StartTime).ToString(), "time");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_datetime(mediaMonitorLog.EndTime).ToString(), "time");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(mediaMonitorLog.TitleID));

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.Title);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.Artist);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.StationCalls);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(mediaMonitorLog.MediabaseSongID));
                            
                            double taaScore = Functions.cmm_csng(mediaMonitorLog.TAAScore);

                            if (taaScore > 0)
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, taaScore);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.TAADate, "date");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, reportLog.TAAStation, "station");
                            }
                        }
                    }
              
                    //save the file
                    cmmExcelFile.Save();

                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(report.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = MediaMonitorLog.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = report.FileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    report.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                }

                catch (Exception ex)
                {
                    CMM.Functions.cmm_write(ex);
                }
            }



            public static void GenerateExcelFile(int mediaMonitorStationID, string startDateTime, string endDateTime)
            {
                MediaMonitorLog[] monitorLogList = CMM.MediaMonitorLog.ListByStationTime(mediaMonitorStationID, startDateTime, endDateTime);
                MediaMonitorStation mediaMonitorStation = MediaMonitorStation.GetByStationID(mediaMonitorStationID);

                GenerateExcelFile(monitorLogList, mediaMonitorStation);

            }
            public static void GenerateExcelFile(MediaMonitorLog[] monitorLog, MediaMonitorStation mediaMonitorStation)
            {
                try
                {
                    int rowIndex = 0;
                    int columnIndex = 0;
                    string filePath = Globals.TemporaryProcessingPath() + "media-monitor-log_" + Functions.DateTimeStamp() + ".xls";                      
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);

                    /******************************/
                    //Header Row
                    /******************************/
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Type","",125);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Start", "time",200);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "End", "time",200);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "TitleID", "",100);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "",500);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "",400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "", 100);

                    for (int counter = 0; counter  < monitorLog.Length; counter++)
                    {
                        MediaMonitorLog mediaMonitorLog = monitorLog[counter];

                        columnIndex = -1;
                        rowIndex++;

                        columnIndex++;
                        string fullTypeName = CMM.MediaMonitorLog.FullTypeName(mediaMonitorLog.Type);
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, fullTypeName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_datetime(mediaMonitorLog.StartTime).ToString(),"time");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_datetime(mediaMonitorLog.EndTime).ToString(), "time");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.TitleID);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.AccountTitle);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.ParentArtist);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorStation.StationCalls);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediaMonitorLog.MediabaseSongID);
                    }


                    //save the file
                    cmmExcelFile.Save();
                }

                catch
                {

                }
            }
        }

        public class LogHistory
        {
            public int Year = 0;
            public int Month = 0;
            public int Day = 0;
            public int NumLogs = 0;

            public string LogDate = "";

            public LogHistory()
            {

            }

            public static LogHistory[] GetLogHistory(int mediaMonitorStationID)
            {
                string localFunction = "MediaMonitorLog.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                LogHistory[] list = null;

                try
                {

                    data.StoredProcedure = "MediaMonitorLog_Process";
                    data.AddParam("@Type", "media-monitor-log-date-list-by-station");
                    data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                    dt = data.GetData(true, localFunction);
                    list = new LogHistory[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new LogHistory();

                        list[rowCounter].Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                        list[rowCounter].Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                        list[rowCounter].Day = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Day", localFunction));
                        list[rowCounter].NumLogs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumLogs", localFunction));

                        string writeDate = list[rowCounter].Month + "/" + list[rowCounter].Day + "/" + list[rowCounter].Year;
                        list[rowCounter].LogDate = writeDate;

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

        }

        public class ProcessLog
        {
            /*************************************************************************/
            public const int MasterTableID = 493;
            /*************************************************************************/

            public int MediaMonitorProcessLogID = 0;
            public int MediaMonitorStationID = 0;
            public string StartDate = "";
            public string EndDate = "";
            public int PersonnelID = 0;
            public string ProcessStartedTime = "";
            public string ProcessCompleted = "";
            public string DateAdded = "";

            public ProcessLog()
            {

            }

            #region
            public ProcessLog(int mediaMonitorProcessLogID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "ProcessLog(int)";

                try
                {
                    data.StoredProcedure = "MediaMonitorProcessLog_Process";
                    data.AddParam("@Type", "media-monitor-process-log-information");
                    data.AddParam("@MediaMonitorProcessLogID", mediaMonitorProcessLogID);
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
                    log.AddNote("mediaMonitorProcessLogID", mediaMonitorProcessLogID);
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
            #endregion

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "MediaMonitorLog.ProcessLog.LoadRecord(" + function + ")";

                try
                {
                    this.MediaMonitorProcessLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorProcessLogID", localFunction));
                    this.MediaMonitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorStationID", localFunction));
                    this.StartDate = DatabaseConnect.DataRowField(row, "StartDate", localFunction);
                    this.EndDate = DatabaseConnect.DataRowField(row, "EndDate", localFunction);
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                    this.ProcessStartedTime = DatabaseConnect.DataRowField(row, "ProcessStartedTime", localFunction);
                    this.ProcessCompleted = DatabaseConnect.DataRowField(row, "ProcessCompleted", localFunction);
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
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MediaMonitorLog.ProcessLog.MasterTableID, fieldName, this.MediaMonitorProcessLogID, fieldValue, trackChanges);
            }
            public static string Update(int mediaMonitorProcessLogID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ProcessLog processLog = new ProcessLog(mediaMonitorProcessLogID);
                processLog.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            public string Add()
            {
                string localFunction = "MediaMonitorLog.ProcessLog.Add()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MediaMonitorProcessLog_Process";
                    data.AddParam("@Type", "media-monitor-process-log-add");
                    data.AddParam("@MediaMonitorStationID", this.MediaMonitorStationID);
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    this.MediaMonitorProcessLogID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.MediaMonitorProcessLogID > 0)
                {
                    this.Update("StartDate", this.StartDate);
                    this.Update("EndDate", this.EndDate);
                    return CMM.JSON.jsonWrite(true, this.MediaMonitorProcessLogID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                }


            }
            public static ProcessLog[] ListToProcess()
            {
                string localFunction = "MediaMonitorLog.ProcessLog.ListToProcess()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                ProcessLog[] list = null;

                try
                {

                    data.StoredProcedure = "MediaMonitorProcessLog_Process";
                    data.AddParam("@Type", "media-monitor-process-log-list-to-process");
                    dt = data.GetData(true, localFunction);
                    list = new ProcessLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new ProcessLog();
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

        }
        public class MediaMonitorData
        {
            public bool ProcessSuccess = false;
            public string ProcessMessage = "";
            public string FileName = "";
            public string DownloadLink = "";
            public StationData[] Stations = null;

            bool ValidRecord = true;

            public MediaMonitorData()
            {

            }

            public class StationData
            {
                public string StationName = "";
                public LogRecord[] StationLog = null;
                public bool AllStation = false;

                public StationData()
                {

                }
            }
            public class LogRecord
            {
                public string Type = "";
                public string StartTime = "";
                public string EndTime = "";
                public string TitleID = "";
                public string OMTDate = "N/A"; //11.17.125
                public int OMTScore = 0;
                public string CalloutDate = "N/A"; //11.17.125
                public int CalloutScore = 0;
                public string Title = "";
                public string Artist = "";
                public string StationCalls = "";
                public string MediabaseSongID = "0";
                public string CRG = "";
                public string Category = "";
                public string TAAScore = "";
                public string TAADate = "";
                public string TAAStation = "";

                public bool ValidRecord = true;

                public LogRecord()
                {

                }

                public static void CombineLogRecords(LogRecord record1, LogRecord record2)
                {
                    if (record1 == null)
                    {
                        return;
                    }
                    if (record1.Type == record2.Type)
                    {
                        if (record1.Title == record2.Title)
                        {

                            if (record1.Artist == record2.Artist)
                            {
                                record1.EndTime = record2.EndTime;
                                record2.ValidRecord = false;
                            }
                        }
                    }

                }
                public MediaMonitorData.LogRecord DeepCopy()
                {
                    MediaMonitorData.LogRecord newLog = (MediaMonitorData.LogRecord)this.MemberwiseClone();
                    return newLog;
                }
                public int LogWrapsQuarterHours()
                {
                    int newMinute = -1;

                    int startMinute = Functions.cmm_cint(Functions.TimeMinute(this.StartTime));
                    int endMinute = Functions.cmm_cint(Functions.TimeMinute(this.EndTime));
                    int startHour = Functions.cmm_cint(Functions.TimeHour(this.StartTime));
                    int endHour = Functions.cmm_cint(Functions.TimeHour(this.EndTime));
                    int endSeconds = Functions.cmm_cint(Functions.TimeSecond(this.EndTime));

                    if (startHour != endHour)
                    {
                        if ((endMinute != 0) || (endSeconds != 0))
                        {
                            return 0;

                        }
                    }
                    if ((startMinute < 15) &&  (endMinute >=15))
                    {
                        return 15;
                    }
                    if ((startMinute < 30) && (endMinute >= 30))
                    {
                        return 30;
                    }
                    if ((startMinute < 45) && (endMinute >= 45))
                    {
                        return 45;
                    }


                    return newMinute;
                }
            }
           
            
        }
    }
}
