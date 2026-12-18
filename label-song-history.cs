using System;
using System.Linq;
using System.Data;

namespace CMM
{
    public class LabelSongHistory
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 14;
        /*************************************************************************/

        public string ArtistName = "";
         public string SongTitle = "";
         public string StationName = "";
         public string RecordLabelName = "";
         public string RecordLabelGroupName = "";
        public string FormatName = "";
         public string TestDate = "";
        public int SongYear = 0;
        public int MediabaseSongID = 0;
        public int StationID = 0;
        public Test.TestScores TestScores = null;
         public string MarketName = "";

        public int Spins6am7pm = 0;
        public int Spins6amMid = 0;
        public int SpinsAllDay = 0;
        public int MarketSpins6am7pm = 0;
        public int MarketSpins6amMid = 0;
        public int MarketSpinsAllDay = 0;
        public string FirstMonitoredDate = "";
        public int WeeksSinceFirstMonitoredDate = 0;
         public string GRC = "";

        public int LastWeekRank = 0;
        public int ThisWeekRank = 0;
        public int PeakRank = 0;

        //for processing 
        #region
         public string StartDate = "";
         public string EndDate = "";
        public int ProjectTypeID = 0;
        public int FormatID = 0;
        public int PageID = 0;
        public int UserID = 0;
        public int LabelSongHistoryLabelOption = 0; //1-all;2=record group; 3=label
        public int RecordLabelID = 0;
        public int RecordLabelGroupID = 0;
        public int ReportType = 0;
        public bool HasTAAScore = false;
        public bool HasMediabaseSpins = false;
        public string FileName = "";
        public string FullFilePath = "";

        public bool ComputedSpins = false;
        public bool ComputedGRC = false;
        #endregion

        public void LoadRecord(DataRow row, string function)
        {

            try
            {
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                this.FormatName = DatabaseConnect.DataRowField(row, "FormatName", function);
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                this.TestDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "TestDate", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.SongYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongYear", function));

                this.TestScores = new Test.TestScores();
                this.TestScores.LoadRecord(row, function);

                this.RecordLabelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelID", function));
                this.RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName", function);
                this.RecordLabelGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelGroupID", function));
                this.RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName", function);

            }

            catch (Exception ex)
            {
                Log log = new Log("LabelSongHistory.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }


        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(LabelSongHistory.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if (personnel.GlobalAccess)
            {
                return true;
            }

            //if they are Denied access, they don't ahve access
            if (personnel.LabelHistoryAccess)
            {
                return true;
            }
            
            //otherwise they have don't have aaccess
            return false;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static Station[] StationList(string startDate, string endDate, int projectTypeID, bool hasTAA, bool hasMediabaseSpins)
        {          

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            string localFunction = "LabelSongHistory.StationList()";

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-station-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@HasMediabaseSpins", Functions.CBoolToNumber(hasMediabaseSpins));
                data.AddParam("@HasTAAScore", Functions.CBoolToNumber(hasTAA));
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row, true);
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
            {
                data.Dispose();
            }

            return list;
        }
        public static Format[] FormatList(string startDate, string endDate, int projectTypeID, bool hasTAA, bool hasMediabaseSpins)
        {
            
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] list = new Format[0];
            string localFunction = "LabelSongHistory.FormatList()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-format-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@HasMediabaseSpins", Functions.CBoolToNumber(hasMediabaseSpins));
                data.AddParam("@HasTAAScore", Functions.CBoolToNumber(hasTAA));
                dt = data.GetData(true, localFunction);
                list = new Format[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Format();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static RecordLabel[] RecordLabelList(string startDate, string endDate, int stationID, int formatID, int projectTypeID, int reportTypeID, bool hasTAA, bool hasMediabaseSpins)
        {
            RecordLabel[] projectRecordLabelList = RecordLabelListByProjects(startDate, endDate, stationID, formatID, projectTypeID, reportTypeID, hasTAA, hasMediabaseSpins);
            RecordLabel[] nonProjectRecordLabelList = RecordLabelListNonProjects(startDate, endDate, stationID, formatID, projectTypeID, reportTypeID, hasTAA, hasMediabaseSpins);

            RecordLabel[] finalRecordLabelList = RecordLabel.CompbineRecordLabelList(projectRecordLabelList, nonProjectRecordLabelList);


            return finalRecordLabelList;
        }

        public static RecordLabel[] RecordLabelListByProjects(string startDate, string endDate, int stationID, int formatID, int projectTypeID, int reportTypeID, bool hasTAA, bool hasMediabaseSpins)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabel[] list = new RecordLabel[0];
            string localFunction = "LabelSongHistory.RecordLabelList";
            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-record-label-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@StationID", stationID);
                data.AddParam("@FormatID", formatID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@ReportTypeID", reportTypeID);
                data.AddParam("@HasMediabaseSpins", Functions.CBoolToNumber(hasMediabaseSpins));
                data.AddParam("@HasTAAScore", Functions.CBoolToNumber(hasTAA));
                dt = data.GetData(true, localFunction);
                list = new RecordLabel[dt.Rows.Count];


                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new RecordLabel();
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
                data.Dispose();
            }

            return list;
        }
        public static RecordLabel[] RecordLabelListNonProjects(string startDate, string endDate, int stationID, int formatID, int projectTypeID, int reportTypeID, bool hasTAA, bool hasMediabaseSpins)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabel[] list = new RecordLabel[0];
            string localFunction = "LabelSongHistory.RecordLabelList";
            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-record-label-list-part2");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@StationID", stationID);
                data.AddParam("@FormatID", formatID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@ReportTypeID", reportTypeID);
                data.AddParam("@HasMediabaseSpins", Functions.CBoolToNumber(hasMediabaseSpins));
                data.AddParam("@HasTAAScore", Functions.CBoolToNumber(hasTAA));
                dt = data.GetData(true, localFunction);
                list = new RecordLabel[dt.Rows.Count];


                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new RecordLabel();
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
                data.Dispose();
            }

            return list;
        }


        public static RecordLabelGroup[] RecordLabelGroupList(string startDate, string endDate, int stationID, int formatID, int projectTypeID, int reportTypeID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabelGroup[] list = new RecordLabelGroup[0];
            string localFunction = "LabelSongHistory.RecordLabelGroupList";
            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-record-label-group-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@FormatID", formatID);
                data.AddParam("@ReportTypeID", reportTypeID);
                dt = data.GetData(true, localFunction);
                list = new RecordLabelGroup[dt.Rows.Count];


                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new RecordLabelGroup();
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
                data.Dispose();
            }

            return list;
        }
        /*************************************************************************/



        /*************************************************************************/
        public static bool AllowCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(152));
            return allow;
        }
        public static bool AllowOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(153));
            return allow;
        }
        public static bool AllowCustomConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(154));
            return allow;

        }
        public static bool AllowCustomConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(155));
            return allow;
        }
        public static bool AllowConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(156));
            return allow;
        }
        public static bool AllowConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(157));
            return allow;
        }
        /*************************************************************************/

        public void GetFullPath()
        {
           
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + this.UserID + "\\";
                folderPath += "label-song-history\\";
                Functions.DirectoryCreate(folderPath);

                string reportName = "Label Song History";
                string fileName = Functions.CleanFileName(reportName);
                string timeStamp = Functions.DateTimeStamp();
                fileName += "_" + timeStamp;
                fileName += ".xlsx";

                this.FileName = fileName;
                this.FullFilePath = folderPath + this.FileName;
           
           
        }


        public LabelSongHistory[] ProcessDataStation()
        {
            LabelSongHistory[] projectList = this.ProcessDataStationProject();
            projectList = this.ProcessDataStationNonProject(projectList);


            switch (this.LabelSongHistoryLabelOption)
            {
                case 1: //all
                    //do nothing
                    break;
                case 2: //group
                    if (this.RecordLabelGroupID > 0)
                    {
                        projectList = Array.FindAll(projectList, x => x.RecordLabelGroupID == this.RecordLabelGroupID);
                    }
                    break;
                case 3: //label                   
                    if (this.RecordLabelID > 0)
                    {
                        projectList = Array.FindAll(projectList, x => x.RecordLabelID == this.RecordLabelID);
                    }
                    break;
            }
            return projectList;
        }
        public LabelSongHistory[] ProcessDataStationNonProject(LabelSongHistory[] labelSongHistoryList)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "LabelSongHistory.ProcessDataStationNonProject()";

            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-station-report-taa-mediabase");
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@HasTAAScore", this.HasTAAScore);
                data.AddParam("@HasMediabaseSpins", this.HasMediabaseSpins);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {

                    int stationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    int mediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));

                    bool recordFound = false;
                    
                        for (int listCounter = 0; listCounter < labelSongHistoryList.Length; listCounter++ )
                    {
                        LabelSongHistory labelSongHistory = labelSongHistoryList[listCounter];
                       
                        if ((labelSongHistory.StationID == stationID) && (labelSongHistory.MediabaseSongID == mediabaseSongID))
                        {
                            recordFound = true;
                            break;
                        }
                    }

                    if (!recordFound)
                    {
                        int currentTotalRecords = labelSongHistoryList.Length;
                        Array.Resize(ref labelSongHistoryList, currentTotalRecords + 1);

                        labelSongHistoryList[currentTotalRecords] = new LabelSongHistory();
                        labelSongHistoryList[currentTotalRecords].StationID = stationID;
                        labelSongHistoryList[currentTotalRecords].MediabaseSongID = mediabaseSongID;
                        labelSongHistoryList[currentTotalRecords].SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", localFunction);
                        labelSongHistoryList[currentTotalRecords].ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", localFunction);
                        labelSongHistoryList[currentTotalRecords].StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                        labelSongHistoryList[currentTotalRecords].FormatName = DatabaseConnect.DataRowField(row, "FormatName", localFunction);
                        labelSongHistoryList[currentTotalRecords].SongYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongYear", localFunction));
                        labelSongHistoryList[currentTotalRecords].MarketName = DatabaseConnect.DataRowField(row, "MarketName", localFunction);
                        labelSongHistoryList[currentTotalRecords].RecordLabelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelID", localFunction));
                        labelSongHistoryList[currentTotalRecords].RecordLabelGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelGroupID", localFunction));
                        labelSongHistoryList[currentTotalRecords].RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName", localFunction);
                        labelSongHistoryList[currentTotalRecords].RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName", localFunction);

                    }
                 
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

            return labelSongHistoryList;
        }

        public LabelSongHistory[] ProcessDataStationProject()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LabelSongHistory[] list = new LabelSongHistory[0];
            string localFunction = "LabelSongHistory.ProcessDataStationNonProject()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-station-report-project");
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@HasTAAScore", this.HasTAAScore);
                data.AddParam("@HasMediabaseSpins", this.HasMediabaseSpins);
                dt = data.GetData(true, localFunction);
                list = new LabelSongHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new LabelSongHistory();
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
                data.Dispose();
            }

            return list;
        }

        public  LabelSongHistory[] ProcessDataFormat()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LabelSongHistory[] list = new LabelSongHistory[0];
            string localFunction = "LabelSongHistory.ProcessDataFormat()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-format-report-v2");
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                data.AddParam("@FormatID", this.FormatID);
                dt = data.GetData(true, localFunction);
                list = new LabelSongHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new LabelSongHistory();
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
                data.Dispose();
            }

            switch (this.LabelSongHistoryLabelOption)
            {
                case 1: //all
                    //do nothing
                    break;
                case 2: //group
                    if (this.RecordLabelGroupID > 0)
                    {
                        list = Array.FindAll(list, x => x.RecordLabelGroupID == this.RecordLabelGroupID);
                    }
                    break;
                case 3: //label                   
                    if (this.RecordLabelID > 0)
                    {
                        list = Array.FindAll(list, x => x.RecordLabelID == this.RecordLabelID);
                    }
                    break;
            }
                      
            return list;

        }
        public static LabelSongHistory[] ProcessOtherDataInformation(LabelSongHistory[] labelSongHistoryList)
        {
            CMM.Song.SpinsToDate[] spinsToDatelist = null;

            for (int recordCounter = 0; recordCounter < labelSongHistoryList.Length; recordCounter++)
            {
                LabelSongHistory labelSongHistory = labelSongHistoryList[recordCounter];

                if (!labelSongHistory.ComputedSpins)
                {
                    CMM.Station cmmStation = new Station(labelSongHistory.StationID);
                    spinsToDatelist = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);

                    for (int recordCounter2 = 0; recordCounter2 < labelSongHistoryList.Length; recordCounter2++)
                    {
                        LabelSongHistory labelSongHistorySongSpin = labelSongHistoryList[recordCounter2];
                        if ((!labelSongHistorySongSpin.ComputedSpins) && (labelSongHistory.StationID == labelSongHistorySongSpin.StationID))
                        {
                            CMM.Song.SpinsToDate spinRecord = CMM.Song.SpinsToDate.FindRecord(spinsToDatelist, labelSongHistorySongSpin.MediabaseSongID);
                            
                            labelSongHistorySongSpin.Spins6am7pm = Mediabase.ComputeSpins6a7p(spinRecord.SpinsDP1, spinRecord.SpinsDP2, spinRecord.SpinsDP3, spinRecord.SpinsDP4, spinRecord.SpinsDP5);
                            labelSongHistorySongSpin.Spins6amMid = Mediabase.ComputeSpins6aMid(spinRecord.SpinsDP1, spinRecord.SpinsDP2, spinRecord.SpinsDP3, spinRecord.SpinsDP4, spinRecord.SpinsDP5);
                            labelSongHistorySongSpin.SpinsAllDay = Mediabase.ComputeSpinsAll(spinRecord.SpinsDP1, spinRecord.SpinsDP2, spinRecord.SpinsDP3, spinRecord.SpinsDP4, spinRecord.SpinsDP5);

                            labelSongHistorySongSpin.MarketSpins6am7pm = -1; // Mediabase.ComputeSpins6a7p(spinRecord.MarketSpinsDP1, spinRecord.MarketSpinsDP2, spinRecord.MarketSpinsDP3, spinRecord.MarketSpinsDP4, spinRecord.MarketSpinsDP5);
                            labelSongHistorySongSpin.MarketSpins6amMid = -1; // Mediabase.ComputeSpins6aMid(spinRecord.MarketSpinsDP1, spinRecord.MarketSpinsDP2, spinRecord.MarketSpinsDP3, spinRecord.MarketSpinsDP4, spinRecord.MarketSpinsDP5);
                            labelSongHistorySongSpin.MarketSpinsAllDay = spinRecord.MarketSpinsToDate; // Mediabase.ComputeSpinsAll(spinRecord.MarketSpinsDP1, spinRecord.MarketSpinsDP2, spinRecord.MarketSpinsDP3, spinRecord.MarketSpinsDP4, spinRecord.MarketSpinsDP5);

                            labelSongHistorySongSpin.FirstMonitoredDate = CMM.Functions.cmm_date(spinRecord.FirstMonitoredDate);
                            if (!string.IsNullOrEmpty(labelSongHistorySongSpin.FirstMonitoredDate))
                            {
                                labelSongHistorySongSpin.WeeksSinceFirstMonitoredDate = CMM.Functions.cmm_dateDiff(CMM.Functions.Today(), labelSongHistorySongSpin.FirstMonitoredDate, "week");
                            }
                            labelSongHistorySongSpin.ComputedSpins = true;
                            labelSongHistory.ComputedSpins = true;
                        }
                    }
                }
            }

            //now do the CRG
            for (int recordCounter = 0; recordCounter < labelSongHistoryList.Length; recordCounter++)
            {
                LabelSongHistory labelSongHistory = labelSongHistoryList[recordCounter];

                if (!labelSongHistory.ComputedGRC)
                {
                    CMM.Station cmmStation = new Station(labelSongHistory.StationID);
                    CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

                    CMM.SongGenreTempo[] songGenreTempoList = CMM.SongGenreTempo.ListByMediabaseFormat(mediabaseStation.MediabaseFormatID);

                    for (int recordCounter2 = 0; recordCounter2 < labelSongHistoryList.Length; recordCounter2++)
                    {
                        LabelSongHistory labelSongHistorySongSpin = labelSongHistoryList[recordCounter2];
                        if ((!labelSongHistorySongSpin.ComputedGRC) && (labelSongHistory.StationID == labelSongHistorySongSpin.StationID))
                        {
                            CMM.SongGenreTempo songGenreTempo = CMM.SongGenreTempo.FindByMediabaseSongID(songGenreTempoList, labelSongHistorySongSpin.MediabaseSongID);

                            labelSongHistorySongSpin.GRC = songGenreTempo.GRC;                           
                            labelSongHistorySongSpin.ComputedGRC = true;
                            labelSongHistory.ComputedGRC = true;
                        }
                    }
                }
            }

            //now let's do Chart Ranks
            MediabaseChartRank[] mediabaseChartRankList = MediabaseChartRank.List();
            labelSongHistoryList = labelSongHistoryList.OrderBy(a => a.StationID).ToList().ToArray();

            int currentStationID = 0;
            CMM.Station cmmStationRank = new Station();
            for (int recordCounter = 0; recordCounter < labelSongHistoryList.Length; recordCounter++)
            {
                LabelSongHistory labelSongHistory = labelSongHistoryList[recordCounter];

                if (currentStationID != labelSongHistory.StationID)
                {
                    cmmStationRank = new Station(labelSongHistory.StationID);
                }

                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStationRank.MediabaseStationID);

                //find the record
                MediabaseChartRank mediabaseChartRank = MediabaseChartRank.FindRecord(mediabaseChartRankList, mediabaseStation.MediabaseFormatID, labelSongHistory.MediabaseSongID);

                //update the information
                labelSongHistory.LastWeekRank = mediabaseChartRank.LastWeekRank;
                labelSongHistory.ThisWeekRank = mediabaseChartRank.ThisWeekRank;
                labelSongHistory.PeakRank = mediabaseChartRank.PeakRank;

                //set the currebnt station
                currentStationID = labelSongHistory.StationID;
            }



            //let's sort it
            labelSongHistoryList = labelSongHistoryList.OrderBy(a => a.ArtistName).ThenBy(a => a.SongTitle).ToList().ToArray();

            return labelSongHistoryList;

        }

        public class Excel
        {
            public static CMM.CMMExcel CreateExcelFileReport(LabelSongHistory labelSongHistoryReport)
            {
                //process the data results based on the information for the LabelSongHistory Report
                LabelSongHistory[] LabelSongHistoryResults = null;

                labelSongHistoryReport.GetFullPath();
                switch (labelSongHistoryReport.ReportType)
                {
                    case 1: //station
                        LabelSongHistoryResults = labelSongHistoryReport.ProcessDataStation();
                        break;
                    case 2:
                        LabelSongHistoryResults = labelSongHistoryReport.ProcessDataFormat();
                        break;
                }

                //now let's get the other information
                LabelSongHistoryResults = LabelSongHistory.ProcessOtherDataInformation(LabelSongHistoryResults);

                CMM.ProjectType projectType = new ProjectType(labelSongHistoryReport.ProjectTypeID);

                //set up the Excel inforamtion     

                CMM.CMMExcel cmmExcel = new CMMExcel(labelSongHistoryReport.FullFilePath, false);
                cmmExcel.SetUser(labelSongHistoryReport.UserID);                
                cmmExcel.SetPage(labelSongHistoryReport.PageID);

                //write out the information fields
                int rowIndex = 0;
                switch (labelSongHistoryReport.ReportType)
                {
                    case 1: //station
                        cmmExcel.WriteCellData(rowIndex, 0, "Station:");

                        if (labelSongHistoryReport.StationID > 0)
                        {
                            CMM.Station station = new Station(labelSongHistoryReport.StationID);
                            cmmExcel.WriteCellData(rowIndex, 1, station.StationName);
                        }
                        else
                        {
                            cmmExcel.WriteCellData(rowIndex, 1, "All");
                        }

                        break;
                    case 2:
                        cmmExcel.WriteCellData(rowIndex, 0, "Format:");
                        if (labelSongHistoryReport.FormatID > 0)
                        {
                        CMM.Format cmmFormat = new Format(labelSongHistoryReport.FormatID);
                        cmmExcel.WriteCellData(rowIndex, 1, cmmFormat.FormatName);
                        }
                        else
                        {
                        cmmExcel.WriteCellData(rowIndex, 1, "All");

                        }
                        break;
                }

                switch (labelSongHistoryReport.LabelSongHistoryLabelOption)
                {
                    case 1://all
                        rowIndex++;
                        cmmExcel.WriteCellData(rowIndex, 0, "All Records");
                        break;
                    case 2://group
                        rowIndex++;
                        CMM.RecordLabelGroup recordLabelGroup = new RecordLabelGroup(labelSongHistoryReport.RecordLabelGroupID);
                        cmmExcel.WriteCellData(rowIndex, 0, "Record Label Group: ");
                        cmmExcel.WriteCellData(rowIndex, 1, recordLabelGroup.RecordLabelGroupName);
                        break;
                    case 3://lable
                        rowIndex++;
                        CMM.RecordLabel recordLabel = new RecordLabel(labelSongHistoryReport.RecordLabelID);
                        cmmExcel.WriteCellData(rowIndex, 0, "Record Label:");
                        cmmExcel.WriteCellData(rowIndex, 1, recordLabel.RecordLabelName);
                        break;
                }

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, labelSongHistoryReport.StartDate + "-" + labelSongHistoryReport.EndDate);

                //write out the header fields
                #region
                rowIndex++;
                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, 0, "MBSID", "MBSID");
                cmmExcel.WriteCellHeader(rowIndex, 1, "Artist", "Artist");
                cmmExcel.WriteCellHeader(rowIndex, 2, "Title", "Title");
                cmmExcel.WriteCellHeader(rowIndex, 3, "Record Label", "", 250);
                cmmExcel.WriteCellHeader(rowIndex, 4, "Record Label Group", "", 250);
                cmmExcel.WriteCellHeader(rowIndex, 5, "Year", "Year");
                cmmExcel.WriteCellHeader(rowIndex, 6, "Station", "Station");
                cmmExcel.WriteCellHeader(rowIndex, 7, "Format", "Format");
                cmmExcel.WriteCellHeader(rowIndex, 8, "Market", "Market");
                cmmExcel.WriteCellHeader(rowIndex, 9, "Test Date", "date");
                cmmExcel.WriteCellHeader(rowIndex, 10, "UNF", "number");
                cmmExcel.WriteCellHeader(rowIndex, 11, "NEG", "number");
                cmmExcel.WriteCellHeader(rowIndex, 12, "DDL", "number");
                cmmExcel.WriteCellHeader(rowIndex, 13, "NOP", "number");
                cmmExcel.WriteCellHeader(rowIndex, 14, "LIK", "number");
                cmmExcel.WriteCellHeader(rowIndex, 15, "FAV", "number");
                cmmExcel.WriteCellHeader(rowIndex, 16, "POP", "number");
                cmmExcel.WriteCellHeader(rowIndex, 17, "PTL", "number");
                cmmExcel.WriteCellHeader(rowIndex, 18, "2POP", "number");
                cmmExcel.WriteCellHeader(rowIndex, 19, "TAA", "number");
                cmmExcel.WriteCellHeader(rowIndex, 20, "CRG", "crg");
                cmmExcel.WriteCellHeader(rowIndex, 21, "Spins To Date\n6am-7pm", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 22, "Spins To Date\n6am-12am", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 23, "Spins To Date\nAll Day", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 24, "Market\nSpins To Date\n6am-7pm", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 25, "Market\nSpins To Date\n6am-12am", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 26, "Market\nSpins To Date\nAll Day", "spins");
                cmmExcel.WriteCellHeader(rowIndex, 27, "First\nMonitored\nDate", "date");
                cmmExcel.WriteCellHeader(rowIndex, 28, "Weeks\n\nSince\nRelease", "number");
                cmmExcel.WriteCellHeader(rowIndex, 29, "Last\nWeek\nRank", "number");
                cmmExcel.WriteCellHeader(rowIndex, 30, "This\nWeek\nRank", "number");
                cmmExcel.WriteCellHeader(rowIndex, 31, "Peak\nRank", "number");
                #endregion

                //write out all the data
                #region
                for (int counter = 0; counter < LabelSongHistoryResults.Length; counter++)
                {
                    CMM.LabelSongHistory record = LabelSongHistoryResults[counter];

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, record.MediabaseSongID);
                    cmmExcel.WriteCellData(rowIndex, 1, record.ArtistName);
                    cmmExcel.WriteCellData(rowIndex, 2, record.SongTitle);
                    cmmExcel.WriteCellData(rowIndex, 3, record.RecordLabelName);
                    cmmExcel.WriteCellData(rowIndex, 4, record.RecordLabelGroupName);
                    cmmExcel.WriteCellData(rowIndex, 5, record.SongYear);
                    cmmExcel.WriteCellData(rowIndex, 6, record.StationName);
                    cmmExcel.WriteCellData(rowIndex, 7, record.FormatName);
                    cmmExcel.WriteCellData(rowIndex, 8, record.MarketName);
                    if (record.TestScores != null)
                    {
                        cmmExcel.WriteCellData(rowIndex, 9, record.TestDate, "date");
                        cmmExcel.WriteCellData(rowIndex, 10, record.TestScores.UNF, "", record.TestScores.UNFQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 11, record.TestScores.NEG, "", record.TestScores.NEGQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 12, record.TestScores.DDL, "", record.TestScores.DDLQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 13, record.TestScores.NOP, "", record.TestScores.NOPQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 14, record.TestScores.LIK, "", record.TestScores.LIKQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 15, record.TestScores.FAV, "", record.TestScores.FAVQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 16, record.TestScores.POP, "", record.TestScores.POPQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 17, record.TestScores.PTL, "", record.TestScores.PTLQuintileStyleName);
                        cmmExcel.WriteCellData(rowIndex, 18, record.TestScores.POP2, "", "");
                    }

                    CMM.TAAScore taaScore = TAAScore.GetMostRecentScore(record.StationID, record.MediabaseSongID);
                    cmmExcel.WriteCellDataTAAScore(rowIndex, 19, taaScore.Score, Quintile.SetQuintileStyleName(taaScore.TAAQuintile, true));
                    //                    cmmExcel.WriteCellData(rowIndex, 20, CMM.Functions.cmm_date(taaScore.ScoreDate));


                    cmmExcel.WriteCellData(rowIndex, 20, record.GRC, "crg"); //spins 6am-7pm
                    cmmExcel.WriteCellData(rowIndex, 21, record.Spins6am7pm, "spins"); //spins 6am-7pm
                    cmmExcel.WriteCellData(rowIndex, 22, record.Spins6amMid, "spins"); //spins 6am-12am
                    cmmExcel.WriteCellData(rowIndex, 23, record.SpinsAllDay, "spins"); //spins - all day
                    cmmExcel.WriteCellData(rowIndex, 24, record.MarketSpins6am7pm, "spins"); //spins 6am-7pm
                    cmmExcel.WriteCellData(rowIndex, 25, record.MarketSpins6amMid, "spins"); //spins 6am-12am
                    cmmExcel.WriteCellData(rowIndex, 26, record.MarketSpinsAllDay, "spins"); //spins - all day
                    cmmExcel.WriteCellData(rowIndex, 27, record.FirstMonitoredDate, "date");    //release date
                    cmmExcel.WriteCellData(rowIndex, 28, record.WeeksSinceFirstMonitoredDate, "number"); //weeks since 
                    cmmExcel.WriteCellData(rowIndex, 29, record.LastWeekRank, "number"); //last week
                    cmmExcel.WriteCellData(rowIndex, 30, record.ThisWeekRank, "number"); //this week 
                    cmmExcel.WriteCellData(rowIndex, 31, record.PeakRank, "number"); //peak rank

                }

                #endregion

                //save the excel and return it
                cmmExcel.Save();

                return cmmExcel;
            }
         
        }
    }


}
