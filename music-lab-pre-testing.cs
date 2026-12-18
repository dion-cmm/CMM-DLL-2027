
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.TritonDigitalLog;

namespace CMM
{
    public class MusicLabPreTesting
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 200;
        /*************************************************************************/

        //also known as SpokeAnalysis

        public int PersonnelID = 0;

        public int StationID = 0;
        public string StartDate = "";
        public string EndDate = "";
        public string TAADate = "";

        public string CalloutDate = "";
        public Test.TestData CalloutTestData = null;

        public string OMTDate = "";
        public Test.TestData OMTTestData = null;

        public string GSelectorDate = "";
        public SongStationGSelectorSettting[] PrimaryGSelectorSettings = null;
        public SongStationGSelectorSettting[] SchedulerGSelectorSettings = null;

        public DailyLog[] PrimaryDateLog = null;
        public DailyLogRecord[] PrimaryCompleteLogs = null;
        public Summary[] PrimarySummaryLogs = null;


        public DailyLog[] SchedulerDateLog = null;
        public DailyLogRecord[] SchedulerCompleteLogs = null;
        public Summary[] SchedulerSummaryLogs = null;


        public bool ProcessValid = false;
        public string ProcessMessage = "";
        public int PersonnelFileDownloadID = 0;

        //dion_delete public bool HasSecondaryServer = false;

        public MusicLabPreTesting()
        { }


        public static string GetStartDate(CMM.Station cmmStation)
        {
            string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
            string startDate = CMM.ExposureReportWeb.GetImplementationStartDate(cmmStation, mondaysDate);

            return startDate;
        }
        public static string GetEndDate(CMM.Station cmmStation)
        {
            string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
            string startDate = CMM.ExposureReportWeb.GetImplementationStartDate(cmmStation, mondaysDate);
            string endDate = CMM.ExposureReportWeb.GetImplementationEndDate(startDate);

            return endDate;

        }
        public void BuildReport()
        {
            CMM.Station cmmStation = new Station(this.StationID);
            CMM.CMMGSelectorServerStation cmmPrimarySelectorDatabase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            string todaysDate = Functions.Today();

            CMM.Quintile.QuintileSetup[] quintilSetupList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, cmmStation.FormatID);

            //get the number of days (add one because the difference)
            int numDays = Functions.cmm_dateDiff(this.EndDate, this.StartDate);
            numDays++;

            //setup the date log
            this.PrimaryDateLog = new DailyLog[numDays];
            this.SchedulerDateLog = new DailyLog[numDays];

            //get the TAA Scores
            TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(this.StationID, this.TAADate);

            /******************************************************/
            /* now do the primary log * /
            /******************************************************/
            for (int dayCounter = 0; dayCounter < this.PrimaryDateLog.Length; dayCounter++)
            {
                string currentDate = Functions.DateAdd(this.StartDate, "d", dayCounter);

                this.PrimaryDateLog[dayCounter] = new DailyLog();
                this.PrimaryDateLog[dayCounter].Date = currentDate;

                //decide if we want to use a scheduler log or a airplay log
                int dateDiff = Functions.cmm_dateDiff(todaysDate, currentDate, "d");
                if (dateDiff <=0)
                {
                    this.PrimaryDateLog[dayCounter].UseSchedulerLog = true;
                    GSelectorScheduleLog[] schedulerLog = CMM.GSelectorScheduleLog.GetDataByGSelectorServerALL(cmmPrimarySelectorDatabase.GSelectorServerDatabaseID, currentDate);
                    this.PrimaryDateLog[dayCounter].Logs = DailyLogRecord.ConvertSchedulerLog(currentDate, schedulerLog);
                }                
                else
                {
                    MediabaseAirPlayLogs[] airplayLogList = MediabaseAirPlayLogs.GetStationDailySpinsMediabase(cmmStation.MediabaseStationID, currentDate, currentDate, true);
                    this.PrimaryDateLog[dayCounter].Logs = DailyLogRecord.ConvertAirplayLog(currentDate, airplayLogList);
                }


                //get TA
                for (int counter = 0; counter < this.PrimaryDateLog[dayCounter].Logs.Length; counter++)
                {
                    DailyLogRecord record = this.PrimaryDateLog[dayCounter].Logs[counter];

                    if (record.MediabaseSongID > 0)
                    {
                        TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, record.MediabaseSongID);
                        if (taaScore.Score > 0)
                        {
                            record.TAAScore = taaScore.Score;
                            record.SpokeCluster = taaScore.SpokeCluster;
                        }
                        else
                        {
                            record.TAAScore = 0.0001;
                            record.SpokeCluster = 0;
                        }
                    }
                    else
                    {
                        record.SpokeCluster = 0;
                    }
                }
            }



            /******************************************************/
            /* PRIMARY * /
            /******************************************************/
            //combine into one big reocrd 
            int totalRecords = 0;
            for (int dayCounter = 0; dayCounter < this.PrimaryDateLog.Length; dayCounter++)
             {
                 DailyLog dailyLog = this.PrimaryDateLog[dayCounter];
                 totalRecords += dailyLog.Logs.Length;
             }

             this.PrimaryCompleteLogs = new DailyLogRecord[totalRecords];
             int recordCounter = -1;
             for (int dayCounter = 0; dayCounter < this.PrimaryDateLog.Length; dayCounter++)
             {
                 DailyLog dailyLog = this.PrimaryDateLog[dayCounter];

                 for (int logCounter= 0; logCounter < dailyLog.Logs.Length; logCounter++)
                 {
                     DailyLogRecord dailyLogRecord = dailyLog.Logs[logCounter];

                     recordCounter++;
                     this.PrimaryCompleteLogs[recordCounter] = new DailyLogRecord();
                     this.PrimaryCompleteLogs[recordCounter] = dailyLogRecord;

                 }
             }

             //compute spokes
             this.TagSpoke(this.PrimaryCompleteLogs);


            /******************************************************/
            /* SCHEDULER * /
            /******************************************************/
           
            CMM.Project calloutProject = CMM.Test.GetLastCalloutProject(this.StationID, Globals.CALLOUT);
            if (calloutProject.ProjectID > 0)
            {
                this.CalloutDate = calloutProject.TestDate;
                this.CalloutTestData = new Test.TestData(calloutProject.ProjectID);
                this.TagCalloutScore(this.CalloutTestData, this.PrimaryCompleteLogs, quintilSetupList);
                
            }

            CMM.Project omtProject = CMM.Test.GetLastCalloutProject(this.StationID, Globals.OMT);
            if (omtProject.ProjectID > 0)
            {
                this.OMTDate = omtProject.TestDate;
                this.OMTTestData = new Test.TestData(omtProject.ProjectID);
                this.TagOMTScore(this.OMTTestData, this.PrimaryCompleteLogs, quintilSetupList);
                
            }


            this.GSelectorDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(cmmPrimarySelectorDatabase.GSelectorServerDatabaseID);
            if (!string.IsNullOrEmpty(this.GSelectorDate))
            {
                SongStationGSelectorSettting[] gSelectorSettingList = SongStationGSelectorSettting.ListByLogDateByStationDatabase(cmmPrimarySelectorDatabase.GSelectorServerDatabaseID, this.GSelectorDate);
                this.PrimaryGSelectorSettings = gSelectorSettingList;
                this.TagGSelectorCategory(this.PrimaryCompleteLogs);
                
            }

            this.TagGRC(this.PrimaryCompleteLogs);

           
            this.PrimarySummaryLogs = CreateSummaryLogs(this.PrimaryCompleteLogs);
            

            //get rid of mid-6am - Primary
            for (int counter =0; counter < this.PrimaryCompleteLogs.Length; counter++)
             {
                 DailyLogRecord dailyLogRecord = this.PrimaryCompleteLogs[counter];
                 dailyLogRecord.ValidRecord = true;

                 if (dailyLogRecord.HourTime < 5)
                 {
                     dailyLogRecord.ValidRecord = false;

                 }
             }
            this.PrimaryCompleteLogs = Array.FindAll(this.PrimaryCompleteLogs, x => x.ValidRecord);

            

            Excel.GenerateExcel(this);

         }

         public void ValidateReport()
         {
             //get the app information
             CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(MusicLabPreTesting.CriticalMassMediaAppID);
             cmmApp.LoadHelpList();

             if (this.StationID == 0)
             {
                 this.ProcessValid = false;
                 this.ProcessMessage = cmmApp.GetHelpText(2735);
                 return;
             }

             if (string.IsNullOrEmpty(CMM.Functions.cmm_date(this.StartDate)))
             {
                 this.ProcessValid = false;
                 this.ProcessMessage = cmmApp.GetHelpText(2737);
                 return;
             }

             if (string.IsNullOrEmpty(CMM.Functions.cmm_date(this.EndDate)))
             {
                 this.ProcessValid = false;
                 this.ProcessMessage = cmmApp.GetHelpText(2737);
                 return;
             }

             if (string.IsNullOrEmpty(CMM.Functions.cmm_date(this.TAADate)))
             {
                 this.ProcessValid = false;
                 this.ProcessMessage = cmmApp.GetHelpText(2736);
                 return;
             }

             this.ProcessValid = true;
             this.ProcessMessage = cmmApp.GetHelpText(2738);

         }
         public void TagSpoke(DailyLogRecord[] logList)
         {

             int totalLength = logList.Length;
             for (int counter = 0; counter < logList.Length; counter++)
             {
                 DailyLogRecord dailyLogRecord = logList[counter];
                 bool nonSpokeSong = false;
                 int nextCounter = counter + 1;
                 int nextCounter2 = nextCounter + 1;
                 DailyLogRecord nextDailyLogRecord = null;

                 int spokeClusterCutoff = 2; //1-red, 2-yellow, 3-green

                 //only look for songs
                 if (dailyLogRecord.MediabaseSongID > 0)
                 {
                     if ((dailyLogRecord.SpokeCluster <= spokeClusterCutoff) && (dailyLogRecord.SpokeCluster != 0))
                     {
                         nonSpokeSong = true;
                         if (nextCounter < totalLength)
                         {
                             nextDailyLogRecord = logList[nextCounter];
                             if (nextDailyLogRecord.MediabaseSongID > 0)
                             {
                                 if ((nextDailyLogRecord.SpokeCluster <= spokeClusterCutoff) && (nextDailyLogRecord.SpokeCluster != 0))
                                 {
                                     dailyLogRecord.B2BNonSpoke = true;
                                     nextDailyLogRecord.B2BNonSpoke = true;
                                     dailyLogRecord.B2BNonSpokeBlockStart = true;

                                     if (nextCounter2 < totalLength)
                                     {
                                         DailyLogRecord next2DailyLogRecord = logList[nextCounter2];
                                         if (next2DailyLogRecord.MediabaseSongID > 0)
                                         {
                                             if ((next2DailyLogRecord.SpokeCluster <= spokeClusterCutoff) && (next2DailyLogRecord.SpokeCluster != 0))
                                             {
                                                 dailyLogRecord.B2B2BNonSpoke = true;
                                                 nextDailyLogRecord.B2B2BNonSpoke = true;
                                                 next2DailyLogRecord.B2B2BNonSpoke = true;
                                                 dailyLogRecord.B2B2BNonSpokeBlockStart = true;
                                             }
                                         }
                                     }
                                 }
                             }

                         }
                     }
                 }


                 //now do the Non-Spoke Before Spot
                 if (nonSpokeSong)
                 {
                     if (nextCounter < totalLength)
                     {
                         nextDailyLogRecord = logList[nextCounter];
                         if (nextDailyLogRecord.SpotSet)
                         {
                             dailyLogRecord.NonSpokeBeforeSpot = true;
                             nextDailyLogRecord.NonSpokeBeforeSpot = true;
                             dailyLogRecord.NonSpokeBeforeSpotBlockStart = true;
                         }
                     }
                 }


                 //now do the NonSpoke After Spot
                 if (dailyLogRecord.SpotSet)
                 {
                     if (nextCounter < totalLength)
                     {
                         nextDailyLogRecord = logList[nextCounter];
                         if (nextDailyLogRecord.MediabaseSongID > 0)
                         {
                             if ((nextDailyLogRecord.SpokeCluster <= spokeClusterCutoff)  && (nextDailyLogRecord.SpokeCluster != 0))
                             {
                                 dailyLogRecord.NonSpokeAfterSpot = true;
                                 nextDailyLogRecord.NonSpokeAfterSpot = true;
                                 dailyLogRecord.NonSpokeAfterSpotBlockStart = true;
                             }
                         }
                     }
                 }
             }
         }
         public void TagCalloutScore(Test.TestData calloutTestData, DailyLogRecord[] logList, CMM.Quintile.QuintileSetup[] quintilSetupList)
         {

             for (int counter = 0; counter < logList.Length; counter++)
             {
                 DailyLogRecord logRecord = logList[counter];
                 if (logRecord.MediabaseSongID > 0)
                 {
                     CMM.Test.TestScores testScore = CMM.NPG.GetTestScoreByMediabaseSongID(calloutTestData, logRecord.MediabaseSongID, 1);
                     logRecord.CalloutScore = testScore.POP;

                    int quintileValue = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, logRecord.CalloutScore, logRecord.GRC);

                    //logRecord.CalloutQuintile = testScore.POPQuintileValue;
                    logRecord.CalloutQuintile = quintileValue;
                 }
             }
         }
         public void TagOMTScore(Test.TestData omtTestData, DailyLogRecord[] logList, CMM.Quintile.QuintileSetup[] quintilSetupList)
         {

             for (int counter = 0; counter < logList.Length; counter++)
             {
                 DailyLogRecord logRecord = logList[counter];
                 if (logRecord.MediabaseSongID > 0)
                 {
                     CMM.Test.TestScores testScore = CMM.NPG.GetTestScoreByMediabaseSongID(omtTestData, logRecord.MediabaseSongID, 1);
                     logRecord.OMTScore = testScore.POP;

                    int quintileValue = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, logRecord.OMTScore, logRecord.GRC);
                    logRecord.OMTQuintile = quintileValue;

                    //logRecord.OMTQuintile = testScore.POPQuintileValue;
                }
            }
         }
         public void TagGRC(DailyLogRecord[] logList)
         {
             CMM.Station cmmStation = new Station(this.StationID);
             CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);


             SongGenreTempo[] songGenreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseStation.MediabaseFormatID);

             for (int counter = 0; counter < logList.Length; counter++)
             {
                 DailyLogRecord dailyLogRecord = logList[counter];

                 for (int logCounter = 0; logCounter < songGenreTempoList.Length; logCounter++)
                 {
                     SongGenreTempo songGenreTempo = songGenreTempoList[logCounter];
                     if (songGenreTempo.MediabaseSongID == dailyLogRecord.MediabaseSongID)
                     {
                         dailyLogRecord.GRC = songGenreTempo.GRC;
                     }
                 }

             }
         }

         public void TagGSelectorCategory(DailyLogRecord[] logList)
         {

             for (int counter = 0; counter < logList.Length; counter++)
             {
                 DailyLogRecord logRecord = logList[counter];
                 if (logRecord.MediabaseSongID > 0)
                 {
                     for (int logCounter=  0; logCounter < this.PrimaryGSelectorSettings.Length; logCounter++)
                     {
                         SongStationGSelectorSettting gSelectorSettting = this.PrimaryGSelectorSettings[logCounter];

                         if (gSelectorSettting.MediabaseSongID ==logRecord.MediabaseSongID)
                         {
                            if (string.IsNullOrEmpty(logRecord.GSelectoryCategory))
                            {
                                logRecord.GSelectoryCategory = gSelectorSettting.GSelectorCategory;
                            }

                            if (string.IsNullOrEmpty(logRecord.Tempo))
                            {
                                logRecord.Tempo = gSelectorSettting.GSelectorTempo;
                            }

                            if (string.IsNullOrEmpty(logRecord.Era))
                            {
                                logRecord.Era = gSelectorSettting.GSelectorEra;
                            }
                            if (string.IsNullOrEmpty(logRecord.SoundCode))
                            {
                                logRecord.SoundCode = gSelectorSettting.GSelectorSoundCode;
                            }
                            if (string.IsNullOrEmpty(logRecord.Genre))
                            {
                                logRecord.Genre = gSelectorSettting.GSelectorGenre;
                            }
                            if (string.IsNullOrEmpty(logRecord.Energy))
                            {
                                logRecord.Energy = gSelectorSettting.GSelectorEnergy;
                            }
                            if (string.IsNullOrEmpty(logRecord.Mood))
                            {
                                logRecord.Mood = gSelectorSettting.GSelectorMood;
                            }
                            if (string.IsNullOrEmpty(logRecord.Theme))
                            {
                                logRecord.Theme = gSelectorSettting.GSelectorTheme;
                            }
                            if (string.IsNullOrEmpty(logRecord.Content))
                            {
                                logRecord.Content = gSelectorSettting.GSselectorContent;
                            }

                            
                        }
                     }                   
                 }
             }
         }

         public static string WriteSpokeValue(bool spokeValue)
         {
             string writeValue = "";

             if (spokeValue)
             {
                 writeValue = "X";
             }
             return writeValue;
         }

        public static MusicLabPreTesting.Summary[] CreateSummaryLogs(MusicLabPreTesting.DailyLogRecord[] dailyLogRecordList)
        {
            MusicLabPreTesting.Summary[] summaryLogs = new Summary[0];

            int summaryCounter = -1;

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6a-10a", 6, 9, true, true, true, true, true, true, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "10a-3p", 10, 14, true, true, true, true, true, true, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "3p-7p", 15, 18, true, true, true, true, true, true, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "7p-Mid", 19, 23, true, true, true, true, true, true, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6a-7pm (Mon-Fri)", 6, 18, true, true, true, true, true, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "10a-7pm (Mon-Fri)", 10, 18, true, true, true, true, true, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "10a-Mid (Mon-Fri)", 10, 23, true, true, true, true, true, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Monday)", 6, 23, true, false, false, false, false, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Tuesday)", 6, 23, false, true, false, false, false, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Wednesday)", 6, 23, false, false, true, false, false, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Thursday)", 6, 23, false, false, false, true, false, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Friday)", 6, 23, false, false, false, false, true, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Saturday)", 6, 23, false, false, false, false, false, true, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Sunday)", 6, 23, false, false, false, false, false, false, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Mon-Fri)", 6, 23, true, true, true, true, true, false, false);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Weekend)", 6, 23, false, false, false, false, false, true, true);

            summaryCounter++;
            Array.Resize(ref summaryLogs, summaryLogs.Length + 1);
            summaryLogs[summaryCounter] = new Summary();
            summaryLogs[summaryCounter] = Summary.CalculateSummary(dailyLogRecordList, "6am-Mid (Full Week)", 6, 23, true, true, true, true, true, true, true);

            return summaryLogs;
        }
      /*  public void CreateSummaryLogs()
         {
            
            this.PrimarySummaryLogs = new Summary[0];

             int summaryCounter = -1;

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6a-10a", 6, 9, true, true, true, true, true, true, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "10a-3p", 10, 14, true, true, true, true, true, true, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "3p-7p", 14, 18, true, true, true, true, true, true, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "7p-Mid", 19, 23, true, true, true, true, true, true, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6a-7pm (Mon-Fri)", 6, 18, true, true, true, true, true, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "10a-7pm (Mon-Fri)", 10, 18, true, true, true, true, true, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "10a-Mid (Mon-Fri)", 10, 23, true, true, true, true, true, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Monday)", 6, 23,true, false, false, false, false, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Tuesday)", 6, 23, false, true, false, false, false, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Wednesday)", 6, 23, false, false, true, false, false, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Thursday)", 6, 23, false, false,false, true, false, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Friday)", 6, 23, false, false, false, false,true, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Saturday)", 6, 23, false, false, false, false, false, true, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Sunday)", 6, 23, false, false, false, false, false, false, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Mon-Fri)", 6, 23, true, true, true, true, true, false, false);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Weekend)", 6, 23, false, false, false, false, false, true, true);

             summaryCounter++;
             Array.Resize(ref this.SummaryLogs, this.SummaryLogs.Length + 1);
             this.SummaryLogs[summaryCounter] = new Summary();
             this.SummaryLogs[summaryCounter] = Summary.CalculateSummary(this.PrimaryCompleteLogs, "6am-Mid (Full Week)", 6, 23, true, true, true, true, true, true, true);
         }
      */
         public class DailyLog
         {
             public string Date = "";
             public DailyLogRecord[] Logs = null;
             public bool UseSchedulerLog = false;

         }
         public class DailyLogRecord
         {
             //setup the fields
             public int MediabaseSongID = 0;
             public int MusicPointID = 0;  //MediaID
             public string SongTitle = "";
             public string ArtistName = "";
            public string Year = ""; 
             public double TAAScore = 0;
             public int SpokeCluster = 0;

             //full time
             public string StartDateTime = "";
             public string EndDateTime = "";


             //write out the time
             public string WriteLogDate = "";
             public string WriteLogStartTime = "";
             public string WriteLogEndTime = "";
             public double RunTime = 0;
             public int HourTime = 0;


             public bool SpotSet = false;

             public bool B2BNonSpoke = false;
             public bool B2B2BNonSpoke = false;
             public bool NonSpokeBeforeSpot = false;
             public bool NonSpokeAfterSpot = false;

             public bool B2BNonSpokeBlockStart = false;
             public bool B2B2BNonSpokeBlockStart = false;
             public bool NonSpokeBeforeSpotBlockStart = false;
             public bool NonSpokeAfterSpotBlockStart = false;


             public int CalloutScore = 0;
             public int CalloutQuintile = 0;

             public int OMTScore = 0;
             public int OMTQuintile = 0;

             public string GSelectoryCategory = "";

             public string GRC = "";

            //gselector values
            public string Tempo = "";
            public string Era = "";
            public string SoundCode = "";
            public string Genre = "";
            public string Energy = "";
            public string Mood = "";
            public string Theme = "";
            public string Content = "";


             public bool ValidRecord = false;

             public DailyLogRecord() { }


             public static DailyLogRecord[] ConvertSchedulerLog(string logDate, CMM.GSelectorScheduleLog[] schedulerLogList)
             {
                 DailyLogRecord[] dailLogRecords = new DailyLogRecord[schedulerLogList.Length];

                 for (int counter = 0; counter < dailLogRecords.Length; counter++)
                 {
                     dailLogRecords[counter] = new DailyLogRecord();
                     DailyLogRecord logRecord = dailLogRecords[counter];

                     CMM.GSelectorScheduleLog schedulerLog = schedulerLogList[counter];

                     logRecord.ArtistName = schedulerLog.ArtistName;
                     logRecord.SongTitle = schedulerLog.SongTitle;
                     logRecord.MediabaseSongID = schedulerLog.MediabaseSongID;
                     logRecord.MusicPointID = schedulerLog.MediaID;

                     logRecord.RunTime = Functions.cmm_csng(schedulerLog.RunTime);

                     logRecord.WriteLogDate = logDate;

                     //for scheduler logs, need to add the date to the DateTime
                     logRecord.StartDateTime = logRecord.WriteLogDate + " " + schedulerLog.ScheduledTime;
                     logRecord.WriteLogStartTime = CMM.Functions.cmm_time(schedulerLog.ScheduledTime, true);
                     logRecord.HourTime = Functions.GetHour(logRecord.WriteLogStartTime);

                     int runTime = Functions.cmm_cint(logRecord.RunTime);
                     logRecord.EndDateTime = Functions.DateAdd(logRecord.StartDateTime, "seconds", runTime);
                     logRecord.WriteLogEndTime = CMM.Functions.cmm_time(logRecord.EndDateTime, true);




                     string entityType = Functions.LowerCase(schedulerLog.EntryType);
                     switch (entityType)
                         {
                         case "song":
                             logRecord.ValidRecord = true;

                            logRecord.Tempo = schedulerLog.Tempo;
                            logRecord.Era = schedulerLog.Era;
                            logRecord.SoundCode = schedulerLog.SoundCode;
                            logRecord.Genre = schedulerLog.Genre;
                            logRecord.Energy = schedulerLog.Energy;
                            logRecord.Mood = schedulerLog.Mood;
                            logRecord.Theme = schedulerLog.Themee;
                            logRecord.Content = schedulerLog.Content;
                            logRecord.GSelectoryCategory = schedulerLog.Category;
                            break;
                         case "spotset":
                             logRecord.ValidRecord = true;
                             logRecord.SpotSet = true;
                             logRecord.ArtistName = "-- SpotSet --";
                             logRecord.SongTitle = "-- SpotSet --";
                             break;
                         case "spotblockstart":
                             logRecord.ValidRecord = true;
                             logRecord.SpotSet = true;
                             logRecord.ArtistName = "-- SpotSet --";
                             logRecord.SongTitle = "-- SpotSet --";
                             break;
                         case "spotblockend":
                             break;
                         case "voicetrack": //breaknotes
                            break;
                         case "flyinlink":
                         case "exacttimemarker":
                         case "specificlink":
                         case "link":
                            break;
                         default:
                             Console.WriteLine(entityType);
                             break;
                     }



                 }

                 dailLogRecords = Array.FindAll(dailLogRecords, x => x.ValidRecord == true);

                 return dailLogRecords;
             }
             public static DailyLogRecord[] ConvertAirplayLog(string logDate, CMM.MediabaseAirPlayLogs[] airplayLogList)
             {
                 DailyLogRecord[] dailLogRecords = new DailyLogRecord[airplayLogList.Length];


                 string previousEndTime = "";
                 int currentLogCounter = -1;

                for (int counter = 0; counter < airplayLogList.Length; counter++)
                {
                    MediabaseAirPlayLogs airPlayLog = airplayLogList[counter];

                    int songLength = 180;
                    string startDateTime = airPlayLog.MonitorDateTime;
                    string endDateTime = "";

                    if (airPlayLog.MediabaseSongID > 0)
                    {
                        songLength = airPlayLog.SongInformation.AverageSongLength;
                        if (songLength <= 0)
                        {
                            songLength = 180; //3 minutes
                        }

                        endDateTime = Functions.DateAdd(startDateTime, "seconds", songLength);
                    }

                    int secondDifference = -1;


                    if (!string.IsNullOrEmpty(previousEndTime))
                    {
                        secondDifference = Functions.cmm_timeDiff(airPlayLog.MonitorDateTime, previousEndTime, "seconds");
                    }

                    if (secondDifference > 30)
                    {
                        Array.Resize(ref dailLogRecords, dailLogRecords.Length + 1);
                        currentLogCounter++;
                        dailLogRecords[currentLogCounter] = new DailyLogRecord();
                        dailLogRecords[currentLogCounter].SpotSet = true;
                        dailLogRecords[currentLogCounter].ArtistName = "-- Est SpotSet --";
                        dailLogRecords[currentLogCounter].SongTitle = "-- Est SpotSet --";
                        dailLogRecords[currentLogCounter].RunTime = secondDifference;
                        dailLogRecords[currentLogCounter].WriteLogDate = logDate;

                        dailLogRecords[currentLogCounter].StartDateTime = previousEndTime;
                        dailLogRecords[currentLogCounter].WriteLogStartTime = CMM.Functions.cmm_time(dailLogRecords[currentLogCounter].StartDateTime, true);
                        dailLogRecords[currentLogCounter].HourTime = Functions.GetHour(dailLogRecords[currentLogCounter].WriteLogStartTime);

                        int runTime2 = Functions.cmm_cint(dailLogRecords[currentLogCounter].RunTime);
                        dailLogRecords[currentLogCounter].EndDateTime = Functions.DateAdd(dailLogRecords[currentLogCounter].StartDateTime, "seconds", runTime2);

                        dailLogRecords[currentLogCounter].WriteLogEndTime = CMM.Functions.cmm_time(dailLogRecords[currentLogCounter].EndDateTime, true);
                    }

                    currentLogCounter++;
                    dailLogRecords[currentLogCounter] = new DailyLogRecord();
                    DailyLogRecord record = dailLogRecords[currentLogCounter];

                    record.MediabaseSongID = airPlayLog.MediabaseSongID;
                    record.ArtistName = airPlayLog.SongInformation.ArtistName();
                    record.SongTitle = airPlayLog.SongInformation.SongTitle;
                    record.Year = airPlayLog.SongInformation.SongYear;

                    record.RunTime = songLength;
                    record.StartDateTime = airPlayLog.MonitorDateTime;
                    int runTime = Functions.cmm_cint(record.RunTime);
                    record.EndDateTime = Functions.DateAdd(record.StartDateTime, "seconds", runTime);

                    record.WriteLogDate = logDate;
                    record.WriteLogStartTime = CMM.Functions.cmm_time(record.StartDateTime, true);
                    record.HourTime = Functions.GetHour(record.WriteLogStartTime);

                    record.WriteLogEndTime = CMM.Functions.cmm_time(record.EndDateTime, true);




                    previousEndTime = endDateTime;
                }
                return dailLogRecords;
             }
         }

         public class Summary
         {
             public string SummaryName = "";
             public int NumSongs = 0;
             public int NumSpots = 0;

             public int NumB2BNonSpokeSongBlocks = 0;
             public double NumB2BNonSpokeSongBlocksPercentage = 0;

             public int NumB2B2BNonSpokeSongBlocks = 0;
             public double NumB2B2BNonSpokeSongBlocksPercentage = 0;

             public int NumNonSpokeBeforeSpotBlocks = 0;
             public double NumNonSpokeBeforeSpotBlocksPercentage = 0;

             public int NumNonSpokeAfterSpotBlocks = 0;
             public double NumNonSpokeAfterSpotBlocksPercentage = 0;


             public Summary() { }


             public static Summary CalculateSummary(DailyLogRecord[] completeLogList, string summaryName, int startHour, int endHour, bool monday, bool tuesday, bool wednesday, bool thursday, bool friday, bool saturday, bool sunday)
             {
                 Summary newSummary = new Summary();
                 newSummary.SummaryName = summaryName;

                 for (int counter = 0; counter < completeLogList.Length; counter++)
                 {
                     DailyLogRecord dailyLogRecord = completeLogList[counter];
                     bool validRecord = true;

                     if ((dailyLogRecord.HourTime >= startHour) && (dailyLogRecord.HourTime <=endHour))
                     {
                         //we are good
                     }
                     else
                     {
                         validRecord = false;
                     }

                     if (validRecord)
                     {
                         int dayOfWeek = Functions.GetDayOfWeekNumber(dailyLogRecord.WriteLogDate);

                         switch (dayOfWeek)
                         {
                             case 1: //saturday
                                 if (!saturday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 2: //sunday
                                 if (!sunday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 3: //monday
                                 if (!monday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 4: //tuesday
                                 if (!tuesday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 5: //wednesday
                                 if (!wednesday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 6: //thursday
                                 if (!thursday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             case 7: //friday
                                 if (!friday)
                                 {
                                     validRecord = false;
                                 }
                                 break;
                             default:
                                 validRecord = false;
                                 break;
                         }

                     }

                     //process
                     if (validRecord)
                     {
                         if (dailyLogRecord.MediabaseSongID > 0)
                         {
                             newSummary.NumSongs++;
                         }

                         if (dailyLogRecord.SpotSet)
                         {
                             newSummary.NumSpots++;
                         }
                         if (dailyLogRecord.B2BNonSpokeBlockStart)
                         {
                             newSummary.NumB2BNonSpokeSongBlocks++;
                         }

                         if (dailyLogRecord.B2B2BNonSpokeBlockStart)
                         {
                             newSummary.NumB2B2BNonSpokeSongBlocks++;
                         }


                         if (dailyLogRecord.NonSpokeBeforeSpotBlockStart)
                         {
                             newSummary.NumNonSpokeBeforeSpotBlocks++;
                         }

                         if (dailyLogRecord.NonSpokeAfterSpotBlockStart)
                         {
                             newSummary.NumNonSpokeAfterSpotBlocks++;
                         }
                     }

                 }


                 newSummary.NumB2BNonSpokeSongBlocksPercentage = Functions.cmm_divide( newSummary.NumB2BNonSpokeSongBlocks, newSummary.NumSongs);
                 newSummary.NumB2B2BNonSpokeSongBlocksPercentage = Functions.cmm_divide(newSummary.NumB2B2BNonSpokeSongBlocks, newSummary.NumSongs);
                 newSummary.NumNonSpokeBeforeSpotBlocksPercentage = Functions.cmm_divide( newSummary.NumNonSpokeBeforeSpotBlocks, newSummary.NumSpots);
                 newSummary.NumNonSpokeAfterSpotBlocksPercentage = Functions.cmm_divide(newSummary.NumNonSpokeAfterSpotBlocks, newSummary.NumSpots);


                 return newSummary;

             }
         }

         public class Excel
         {

           
            public static string GetWriteStyle(CMM.MusicLabPreTesting.DailyLogRecord logRecord, CMM.Quintile.QuintileSetup[] quintilSetupList)
             {
                 string writeStyleName = "";

                 if (logRecord.SpotSet)
                 {
                     writeStyleName = "SPOKE_ANALYSIS_SPOT_BREAK";
                     return writeStyleName;
                 }

                 if (logRecord.TAAScore <= 0)
                 {
                     return writeStyleName;
                 }
                 int spokeCluster = logRecord.SpokeCluster;
                 int calloutScore = logRecord.CalloutScore;
                 int calloutQuintile = 0;

                 int omtScore = logRecord.OMTScore;
                 int omtQuintile = logRecord.OMTQuintile;

                 if ((logRecord.B2BNonSpoke) || (logRecord.NonSpokeBeforeSpot))
                 {
                     writeStyleName = "SPOKE_ANALYSIS_YELLOW_BOLD_RED";
                     if (calloutScore > 0)
                     {
                         calloutQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, calloutScore, logRecord.GRC);

                         if ((calloutQuintile == 1) || (calloutQuintile == 2))
                         {
                             writeStyleName = "SPOKE_ANALYSIS_BOLD_RED";
                             return writeStyleName;
                         }
                     }

                     if (omtScore > 0)
                     {
                         omtQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, omtScore, logRecord.GRC);

                         if ((omtQuintile == 1) || (omtQuintile == 2))

                         {
                             writeStyleName = "SPOKE_ANALYSIS_BOLD_RED";
                             return writeStyleName;
                         }
                     }
                 }
                 //see if we want to write a differnt color
                 return writeStyleName;
             }

            public static string GetTempoStyle(string tempoValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (tempoValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetEnergyStyle(string energyValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (energyValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetMoodStyle(string moodValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (moodValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }

            public static string GetGenreStyle(string genreValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (genreValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                       // styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                       // styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetThemeStyle(string themeValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (themeValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        // styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        // styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetSoundCodeStyle(string soundCodeValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (soundCodeValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        // styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        // styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetEraStyle(string eraValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (eraValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        // styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        // styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }
            public static string GetContentStyle(string contentValue, string currentStyleName)
            {
                string styleName = currentStyleName;

                switch (contentValue)
                {
                    case "":
                        styleName = "SPOKE_ANALYSIS_BLACK_BLACK";
                        break;
                    case "1":
                        // styleName = "SPOKE_ANALYSIS_RED_WHITE";
                        break;
                    case "2":
                        // styleName = "SPOKE_ANALYSIS_ORANGE_BLACK";
                        break;
                    default:
                        styleName = currentStyleName;
                        break;
                }

                return styleName;
            }


            public static string BuildReRunLink(MusicLabPreTesting report)
            {
                string link = "";

                link = "https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/musiclab-pretesting/musiclab-pretesting-rerun.aspx?";
                link += "uid=" + report.PersonnelID;
                link += "&StationID=" + report.StationID;
                link += "&StartDate=" + Functions.cmm_date(report.StartDate);
                link += "&EndDate=" + Functions.cmm_date(report.EndDate);
                link += "&TAADate=" + Functions.cmm_date(report.TAADate);
                return link;

            }
            public static void GenerateExcel(MusicLabPreTesting report)
             {


                 try
                 {
                     CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MusicLabPreTesting.CriticalMassMediaAppID);

                     int rowIndex = 0;
                     int columnIndex = 0;
                     int worksheetNumber = -1;
                     CMM.Station cmmStation = new Station(report.StationID);
                     CMM.Quintile.QuintileSetup[] quintilSetupList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, cmmStation.FormatID);///callout

                     string filePath = Globals.ClientSaveAsPath();

                     filePath += report.PersonnelID + "//";
                     Functions.DirectoryCreate(filePath);

                     filePath += cmmApp.DownloadFileTypeFolder + "//";
                     Functions.DirectoryCreate(filePath);

                     string fileName = cmmStation.StationName + "_MusicLab_PreTesting_" + Functions.DateTimeStamp() + ".xlsx";
                     fileName = Functions.CleanFileNameForDownload(fileName);
                     string fullFilePath = filePath + fileName;

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_SPOT_BREAK");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_YELLOW_BOLD_RED");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_BOLD_RED");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_RED_WHITE");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_BLACK_BLACK");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_ORANGE_BLACK");
                    cmmExcelFile.CreateStyle("SPOKE_ANALYSIS_GRAY_GRAY");

                    /***************************************************************************/
                    // Link Rab
                    /***************************************************************************/
                    worksheetNumber++; //increment to create new sheet
                    cmmExcelFile.UpdateTabName("ReCreate Report");

                    string rerunLink = BuildReRunLink(report);
                    cmmExcelFile.WriteCellDataHeader(0, 0, "Notes", "", 500);
                    cmmExcelFile.WriteCellData(1, 0, "To re-run this report click the link below");
                    cmmExcelFile.WriteCellDataHyperLink(2, 0, rerunLink, "ReCreate Report");


                    /***************************************************************************/
                    // WEEKOY TOTALS
                    /***************************************************************************/
                    #region
                    int numSheets = 1;

                    for (int sheetCounter = 0; sheetCounter < numSheets; sheetCounter++)
                    {
                        CMM.MusicLabPreTesting.DailyLogRecord[] logRecordList = null;

                        switch (sheetCounter )
                        {
                            case 0:     //primary
                                logRecordList = report.PrimaryCompleteLogs;
                                worksheetNumber++;
                                if (numSheets == 1)
                                {
                                    cmmExcelFile.NewWorkSheet(worksheetNumber, "Weekly Log");

                                }
                                else
                                {
                                    cmmExcelFile.NewWorkSheet(worksheetNumber, "Current - Weekly Log");
                                }
                                cmmExcelFile.FreezeHeader();

                                break;
                            case 1:     //scheduler test
                                logRecordList = report.SchedulerCompleteLogs;

                                worksheetNumber++; //increment to create new sheet
                                cmmExcelFile.NewWorkSheet(worksheetNumber, "New - Weekly Log");

                                cmmExcelFile.FreezeHeader();
                                rowIndex = 0;

                                break;  
                        }


                        rowIndex = 0;
                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        columnIndex = 0;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Log\nStart Time", "", 190);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Date", "Date");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Hour", "hour");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Run\nTime", "number");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "MBSID");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "Title");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "GRC", "GRC");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "Year");

                        if (!string.IsNullOrEmpty(report.GSelectorDate))
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Category\n" + Functions.cmm_date(report.GSelectorDate), "category");
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Tempo", "gselector-tempo");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Era", "Era");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Sound Code", "SoundCode");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre", "genre");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Energy", "energy");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Mood", "mood");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Theme", "theme");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Content", "content");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA", "");

                        //   columnIndex++;
                        // cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA\nQtl", "");

                        if (!string.IsNullOrEmpty(report.CalloutDate))
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Callout\nScore\n" + Functions.cmm_date(report.CalloutDate), "");
                        }

                        if (!string.IsNullOrEmpty(report.OMTDate))
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "OMT\nScore\n" + Functions.cmm_date(report.OMTDate), "");
                        }


                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Back-to-Back\nNon-Spoke Songs", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Back-to-Back-to-Back\nNon-Spoke Songs", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Non-Spoke Songs\nBefore Spots", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Non-Spoke Songs\nAfter Spots", "");
                        #endregion

                        /******************************/
                        //Data
                        /******************************/
                        #region
                        for (int logCounter = 0; logCounter < logRecordList.Length; logCounter++)
                        {
                            CMM.MusicLabPreTesting.DailyLogRecord logRecord = logRecordList[logCounter];

                            string writeStyleName = GetWriteStyle(logRecord, quintilSetupList);

                            rowIndex++;

                            //rank
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.WriteLogStartTime, "time", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "right");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.WriteLogDate, "date", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.HourTime, "", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            string writeStringTime = CMM.Functions.cmm_timeString(logRecord.RunTime);
                            // cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.RunTime, "one-decimal", writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeStringTime, "", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            if (logRecord.MediabaseSongID > 0)
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.MediabaseSongID, "", writeStyleName);
                            }
                            else
                            {
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", writeStyleName);
                            }

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.ArtistName, "artist", writeStyleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.SongTitle, "title", writeStyleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.GRC, "grc", writeStyleName); //GRC
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            string writeYear = logRecord.Year;

                            if ((string.IsNullOrEmpty(writeYear) && (logRecord.MediabaseSongID > 0)))
                                {
                                CMM.Song cmmSong = CMM.Song.SongByMediabaseSongID(logRecord.MediabaseSongID);
                                writeYear = cmmSong.SongYear;
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeYear, "year", writeStyleName); //GRC
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            if (!string.IsNullOrEmpty(report.GSelectorDate))
                            {
                                columnIndex++;

                                //if there is no category
                                if ((string.IsNullOrEmpty(logRecord.GSelectoryCategory)) && (!logRecord.SpotSet))
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.GSelectoryCategory, "gselector-category", "SPOKE_ANALYSIS_RED_WHITE"); //category

                                }
                                else
                                {
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.GSelectoryCategory, "gselector-category", writeStyleName); //category

                                }
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);
                            }

                            columnIndex++;
                            string tempStyle = GetTempoStyle(logRecord.Tempo, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Tempo, "gselector-tempo", tempStyle); //Tempo

                            columnIndex++;
                            string eraStyle = GetEraStyle(logRecord.Era, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Era, "era", eraStyle); //Era

                            columnIndex++;
                            string soundcodeStyle = GetSoundCodeStyle(logRecord.SoundCode, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.SoundCode, "soundcode", soundcodeStyle); //SoundCode

                            columnIndex++;
                            string genreStyle = GetGenreStyle(logRecord.Genre, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Genre, "genre", genreStyle); //Genre

                            columnIndex++;
                            string energyStyle = GetEnergyStyle(logRecord.Energy, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Energy, "energy", energyStyle); //Energy
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            string moodStyle = GetMoodStyle(logRecord.Mood, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Mood, "mood", moodStyle); //Mood
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            string themeStyle = GetThemeStyle(logRecord.Theme, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Theme, "theme", themeStyle); //Theme

                            columnIndex++;
                            string contentStyle = GetContentStyle(logRecord.Content, writeStyleName);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.Content, "content", contentStyle); //content


                            // reset the style type for the scores
                            writeStyleName = "";
                            if (logRecord.SpotSet)
                            {
                                writeStyleName = "SPOKE_ANALYSIS_SPOT_BREAK";
                            }


                            columnIndex++;
                            if (logRecord.TAAScore > 0)
                            {
                                string quintileStyleName = CMM.Quintile.SetQuintileStyleNameSpokeCluster(logRecord.SpokeCluster, true);
                                cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, logRecord.TAAScore, quintileStyleName);
                            }
                            else
                            {
                                string taaStyleName = "SPOKE_ANALYSIS_GRAY_GRAY";
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", taaStyleName);
                            }


                            if (!string.IsNullOrEmpty(report.CalloutDate))
                            {
                                columnIndex++;
                                if (logRecord.CalloutScore > 0)
                                {
                                    logRecord.CalloutQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, logRecord.CalloutScore, logRecord.GRC);

                                    string calloutQuintileStyleName = CMM.Quintile.SetQuintileStyleName(logRecord.CalloutQuintile, true);
                                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, logRecord.CalloutScore, calloutQuintileStyleName);
                                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                                }
                                else
                                {
                                    string caloutStyle = "SPOKE_ANALYSIS_GRAY_GRAY";
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", caloutStyle);
                                }
                            }

                            if (!string.IsNullOrEmpty(report.OMTDate))
                            {
                                columnIndex++;
                                if (logRecord.OMTScore > 0)
                                {
                                    logRecord.OMTQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(quintilSetupList, logRecord.OMTScore, logRecord.GRC);

                                    string omtQuintileStyleName = CMM.Quintile.SetQuintileStyleName(logRecord.OMTQuintile, true);
                                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, logRecord.OMTScore, omtQuintileStyleName);
                                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                                }
                                else
                                {
                                    string omtStyle = "SPOKE_ANALYSIS_GRAY_GRAY";
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", omtStyle);
                                }
                            }




                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, WriteSpokeValue(logRecord.B2BNonSpoke), "center", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 140);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, WriteSpokeValue(logRecord.B2B2BNonSpoke), "center", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 190);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, WriteSpokeValue(logRecord.NonSpokeBeforeSpot), "center", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 155);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, WriteSpokeValue(logRecord.NonSpokeAfterSpot), "center", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 155);
                        }
                        #endregion
                    }
                    #endregion

                    /***************************************************************************/
                    // Daypart Tab
                    /***************************************************************************/
                    #region
                    for (int sheetCounter = 0; sheetCounter < numSheets; sheetCounter++)
                    {
                        CMM.MusicLabPreTesting.Summary[] summaryLogList = null;

                        switch (sheetCounter)
                        {
                            case 0:     //primary
                                summaryLogList = report.PrimarySummaryLogs;
                                worksheetNumber++;
                                if (numSheets == 1)
                                {
                                    cmmExcelFile.NewWorkSheet(worksheetNumber, "Daypart Analysis");
                                }
                                else
                                {
                                    cmmExcelFile.NewWorkSheet(worksheetNumber, "Current - Daypart Analysis");
                                }
                                cmmExcelFile.FreezeHeader();
                                break;
                            case 1:     //scheduler test
                                summaryLogList = report.SchedulerSummaryLogs;
                                worksheetNumber++; //increment to create new sheet
                                cmmExcelFile.NewWorkSheet(worksheetNumber, "New - Daypart Analysis");
                                cmmExcelFile.FreezeHeader();
                                break;
                        }

                        rowIndex = 0;

                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        columnIndex = 0;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "View", "", 190);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# Songs", "", 190);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# Spots", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# B2B\nNon-Spoke Songs", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# B2B2B\nNon-Spoke\nSong Blocks", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# Non-Spoke\nSongs Before Spots", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "# Non-Spoke\nSongs After Spots", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "% B2B Non-Spoke Song Blocks", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "% B2B2B Non-Spoke Song Blocks", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "% Non-Spoke Songs Before Spots", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "% Non-Spoke Songs After Spots", "");

                        #endregion


                        for (int summaryCounter = 0; summaryCounter < summaryLogList.Length; summaryCounter++)
                        {
                            CMM.MusicLabPreTesting.Summary summaryRecord = summaryLogList[summaryCounter];

                            rowIndex++;

                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.SummaryName, "");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumSongs, "number");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumSpots, "number");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2BNonSpokeSongBlocks, "number");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2B2BNonSpokeSongBlocks, "numnber");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeBeforeSpotBlocks, "number");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeAfterSpotBlocks, "number");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2BNonSpokeSongBlocksPercentage, "percent-one-decimal");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2B2BNonSpokeSongBlocksPercentage, "percent-one-decimal");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");


                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeBeforeSpotBlocksPercentage, "percent-one-decimal");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeAfterSpotBlocksPercentage, "percent-one-decimal");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                        }


                    }
                    #endregion

                    /***************************************************************************/
                    // week day log
                    /***************************************************************************/
                    for (int dayCounter = 0; dayCounter < report.PrimaryDateLog.Length; dayCounter++)
                    {
                        DailyLogRecord[] logRecordList = null;

                        for (int sheetCounter = 0; sheetCounter < numSheets; sheetCounter++)
                        {
                            string gselectorType = "";
                            switch (sheetCounter)
                            {
                                case 0:     //primary
                                    logRecordList = report.PrimaryCompleteLogs;
                                    if (numSheets == 1)
                                    {
                                        gselectorType = "";
                                    }
                                    else
                                    {
                                        gselectorType = "Current - ";
                                    }
                                    break;
                                case 1:     //scheduler test
                                    logRecordList = report.SchedulerCompleteLogs;
                                    gselectorType = "New - ";
                                    break;
                            }
                            
                            
                            DailyLog dailyLog = report.PrimaryDateLog[dayCounter];
                            int dayOfWeek = Functions.GetDayOfWeekNumber(dailyLog.Date);

                            string weekDay = Functions.GetDayOfWeekName(dailyLog.Date);
                            weekDay = Functions.cmm_left(weekDay, 3);

                            bool monday = false;
                            bool tuesday = false;
                            bool wednesday = false;
                            bool thursday = false;
                            bool friday = false;
                            bool saturday = false;
                            bool sunday = false;

                            switch (dayOfWeek)
                            {
                                case 1: //saturday
                                    saturday = true;
                                    break;
                                case 2: //sunday
                                    sunday = true;
                                    break;
                                case 3: //monday
                                    monday = true;
                                    break;
                                case 4: //tuesday
                                    tuesday = true;
                                    break;
                                case 5: //wednesday
                                    wednesday = true;
                                    break;
                                case 6: //thursday
                                    thursday = true;
                                    break;
                                case 7: //friday
                                    friday = true;
                                    break;
                            }

                            //setup excel and create the tab
                            #region
                            worksheetNumber++; //increment to create new sheet
                            string tabName = gselectorType + weekDay;
                            cmmExcelFile.NewWorkSheet(worksheetNumber, tabName);
                            #endregion

                            rowIndex = 0;

                            /******************************/
                            //Header Row
                            /******************************/
                            #region
                            columnIndex = 0;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Date", "", 190);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Hour", "", 190);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# Songs", "", 190);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# Spots", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# B2B\nNon-Spoke Songs", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# B2B2B\nNon-Spoke\nSong Blocks", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# Non-Spoke\nSongs Before Spots", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "# Non-Spoke\nSongs After Spots", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "% B2B Non-Spoke Song Blocks", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "% B2B2B Non-Spoke Song Blocks", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "% Non-Spoke Songs Before Spots", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "% Non-Spoke Songs After Spots", "");

                            #endregion

                            for (int hourCounter = 6; hourCounter <= 23; hourCounter++)
                            {
                                CMM.MusicLabPreTesting.Summary summaryRecord = Summary.CalculateSummary(logRecordList, "Hour " + hourCounter, hourCounter, hourCounter, monday, tuesday, wednesday, thursday, friday, saturday, sunday);

                                rowIndex++;

                                columnIndex = 0;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(dailyLog.Date), "date");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");


                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourCounter, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");


                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumSongs, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumSpots, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2BNonSpokeSongBlocks, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2B2BNonSpokeSongBlocks, "numnber");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeBeforeSpotBlocks, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeAfterSpotBlocks, "number");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2BNonSpokeSongBlocksPercentage, "percent-one-decimal");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumB2B2BNonSpokeSongBlocksPercentage, "percent-one-decimal");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");


                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeBeforeSpotBlocksPercentage, "percent-one-decimal");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, summaryRecord.NumNonSpokeAfterSpotBlocksPercentage, "percent-one-decimal");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            }
                        }
                    }
                    
                   



                    /***************************************************************************/
                    // NOTES
                    /***************************************************************************/
                    worksheetNumber++; //increment to create new sheet
                    cmmExcelFile.NewWorkSheet(worksheetNumber, "Notes");
                    columnIndex = 0;
                    rowIndex = -1;

                    rowIndex++;
                    string writeMessage = "Notes";
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeMessage, "", 500);

                    rowIndex++;
                    writeMessage = "OMT and Callout Quintiles are colored using the Format Threshold Range";
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeMessage, "");

                    rowIndex++;
                    writeMessage = "TAA Quinitles are colored using the Spoke Cluster value";
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeMessage, "");



                    //save the file
                    cmmExcelFile.Save();


                    /***************************************************************************/
                    //send email
                    /***************************************************************************/
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(report.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = MusicLabPreTesting.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = fileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    report.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    SendReportEmail(report);
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public static void SendReportEmail(MusicLabPreTesting report)
            {
                //and who to send it to
                Personnel personnel = new Personnel(report.PersonnelID);
                CMM.Station cmmStation = new Station(report.StationID);

                //build the new email
                Email email = new Email(Email.CONNECT, 219);
                email.To = personnel.Email;


                //make updates to subject and message
                email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", cmmStation.StationName);

                //get the download log
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(report.PersonnelFileDownloadID);
                email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                email.CriticalMassMediaAppID = MusicLabPreTesting.CriticalMassMediaAppID;
                email.Send();
            }

        }


        public class ConnectAccess
        {
            //****************************************************************************************************************
            //                                             ACCESS AND PERMISSIONS
            //****************************************************************************************************************
            #region

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MusicLabPreTesting.CriticalMassMediaAppID);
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

                //if they have access
                if ((personnel.MusicLabPreTestingAccess))
                {
                    return true;
                }

                //if they have access to the app, then they don't get access
                if (personnel.MusicLabPreTestingAllAccess)
                {
                    return true;
                }

                return false;
            }
          
            public static Station[] FullStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Station[] list = new Station[0];
                string localFunction = "MusicLabPreTesting.FullStationList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "MusicLabPreTesting_Processes";
                    data.AddParam("@Type", "musiclab-pretesting-full-station-list");
                    dt = data.GetData(true, localFunction);
                    list = new Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Station();
                        list[counter].LoadRecord(row);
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

                return list;
            }
            public static Station[] StationPermissionList(Personnel personnel, Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.MusicLabPreTestingAllAccess);

                //return the list
                return filteredStationList;

            }
            #endregion

        }
        public static void DionTest()
        {
            int personnelID = 36353;
            int stationID = 8413; 

            string startDate = "3/6/24";
            string endDate = "3/8/24";
            string taaDate = "3/4/24";


            MusicLabPreTesting report = new MusicLabPreTesting();
            report.PersonnelID = personnelID;
            report.EndDate = endDate;
            report.StartDate = startDate;
            report.TAADate = taaDate;
            report.StationID = stationID;
            report.BuildReport();
        }
    }
}
