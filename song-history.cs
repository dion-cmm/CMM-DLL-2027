using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class SongHistory
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 28;
        /*************************************************************************/

        public string StationName = "";
        //public string Market = "";
       // public string Format = "";
        public string TestDate = "";
        public string ReportDueDate = "";

        public CMM.Test.TestSongs TestSong = null; //djr 12/14/19
        public CMM.Test.TestScores TestScore = null;
        public CMM.Project Project = null;
        public CMM.SalesOrder SalesOrder = null;


        public int TestDateStationSpinsDP1 = 0;//midnight - 6am
        public int TestDateStationSpinsDP2 = 0;//6am - 10am
        public int TestDateStationSpinsDP3 = 0;//10am - 3pm
        public int TestDateStationSpinsDP4 = 0;//3pm - 7pm
        public int TestDateStationSpinsDP5 = 0;//7pm - midnight

        public int TestDateMarketSpinsAllDay = 0;
        public int StationID = 0;
        public int MediabaseStationID = 0;
        public int TestSongID = 0;
        //dion_delete public int CMMSongID = 0;
        public int ProjectID = 0;


        public string MarketSpinsString = "";


        public int WeekAfterMarketSpins = 0;
        public int ProjectTypeID = 0;
        public int MediabaseSongID = 0;
        public double TAAScore = 0;
        public string TAAStyleName = "";
        public string TAADate = "";
        public int TAAQuintileValue = 0;
        public int PersonnelID = 0;

        //compute fields
        #region
        public int StationSpinsAllDay = 0;                //Old StationSpins
        public string StationSpinsAllDayString = "";              //StationSpinsString

        public int StationSpins6amMid = 0;            //StationSpinsNonOvernight
        public string StationSpins6amMidString = "";

        public int StationSpins6am7p = 0;
        public string StationSpins6am7pString = "";
        #endregion


        //For Processing the report
        #region
        public int SongID = 0;
        public string StartDate = "";
        public string EndDate = "";
        public int BreakoutID = 0;
        public int PageID = 0;

        #endregion
        public SongHistory()
        {

        }

        public SongHistory[] ProcessData()
        {

            SongHistory[] list = new SongHistory[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "SongHistory.ProcessData()";

            CMM.Song song = new CMM.Song(this.SongID);

            try
            {

                data.StoredProcedure = "SongHistoryReport_Process";
                data.AddParam("@Type", "songhistory-report-v2");
                data.AddParam("@songid", this.SongID);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ConsolidatedBreakoutID", this.BreakoutID);
                dt = data.GetData(true, localFunction);
                list = new CMM.SongHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CMM.SongHistory tempRecord = new SongHistory();

                    tempRecord.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                   //dion_delete tempRecord.Market = DatabaseConnect.DataRowField(row, "MarketName", localFunction);
                    tempRecord.TestDate = DatabaseConnect.DataRowField(row, "TestDate", localFunction);
                    tempRecord.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    //dion_delete tempRecord.Format = DatabaseConnect.DataRowField(row, "Format", localFunction);
                    tempRecord.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                    tempRecord.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    tempRecord.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", localFunction));

                    tempRecord.TestSong = new Test.TestSongs();
                    tempRecord.TestSong.LoadRecord(row, localFunction);

                    tempRecord.TestScore = new Test.TestScores();
                    tempRecord.TestScore.LoadRecord(row, localFunction);



                    tempRecord.TestDateStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP1", localFunction));
                    tempRecord.TestDateStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP2", localFunction));
                    tempRecord.TestDateStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP3", localFunction));
                    tempRecord.TestDateStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP4", localFunction));
                    tempRecord.TestDateStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP5", localFunction));
                    tempRecord.TestDateMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateMarketSpinsAllDay", localFunction));

                    //compute spins
                    tempRecord.StationSpinsAllDay = CMM.Mediabase.ComputeSpinsAll(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);
                    tempRecord.StationSpins6amMid = CMM.Mediabase.ComputeSpins6aMid(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);
                    tempRecord.StationSpins6am7p = CMM.Mediabase.ComputeSpins6a7p(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);

                    CMM.TAAScore taaScore = new TAAScore(tempRecord.StationID, tempRecord.MediabaseSongID, tempRecord.TestDate);

                    tempRecord.TAAScore = taaScore.Score;
                    tempRecord.TAAStyleName = CMM.Quintile.SetQuintileStyleName(taaScore.TAAQuintile, true);
                    tempRecord.TAAQuintileValue = taaScore.TAAQuintile;
                    tempRecord.TAADate = taaScore.ScoreDate;

                    /*
                    switch (tempRecord.TestSong.StationSpinsToDateDP1)
                    {
                        case -2:
                        case -3:
                            tempRecord.StationSpinsAllDayString = "NP";
                            tempRecord.StationSpins6am7pString = "NP";
                            tempRecord.StationSpins6amMidString = "NP";
                            break;
                        case -1:
                            tempRecord.StationSpinsAllDayString = "N/A";
                            tempRecord.StationSpins6am7pString = "N/A";
                            tempRecord.StationSpins6amMidString = "N/A";
                            break;
                        default:
                            tempRecord.StationSpinsAllDayString = tempRecord.StationSpinsAllDay.ToString();
                            tempRecord.StationSpins6amMidString = tempRecord.StationSpins6amMid.ToString();
                            //djr - 4.17.18 - compute the 6a-7p
                            tempRecord.StationSpins6am7pString = tempRecord.StationSpins6am7p.ToString();
                            break;
                    }
                    */

                    tempRecord.StationSpinsAllDayString = tempRecord.StationSpinsAllDay.ToString();
                    tempRecord.StationSpins6amMidString = tempRecord.StationSpins6amMid.ToString();
                    //djr - 4.17.18 - compute the 6a-7p
                    tempRecord.StationSpins6am7pString = tempRecord.StationSpins6am7p.ToString();



                    tempRecord.MarketSpinsString = tempRecord.TestDateMarketSpinsAllDay.ToString();



                    tempRecord.Project = new Project(tempRecord.ProjectID);
                    tempRecord.SalesOrder = new SalesOrder(tempRecord.Project.SalesOrderID);

                    list[counter] = tempRecord;
                    counter++;
                }


            }
            catch (Exception ex)
            {

                Log log = new Log("SongHistory.List", Functions.WebsiteRootLocation());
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
        public SongHistory[] ProcessData_V2026()
        {

            SongHistory[] list = new SongHistory[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "SongHistory.ProcessData()";

            try
            {

                data.StoredProcedure = "SongHistoryReport_Process";
                data.AddParam("@Type", "songhistory-report-v2026");
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ConsolidatedBreakoutID", this.BreakoutID);
                dt = data.GetData(true, localFunction);
                list = new CMM.SongHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CMM.SongHistory tempRecord = new SongHistory();

                    tempRecord.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                    //dion_deletetempRecord.Market = DatabaseConnect.DataRowField(row, "MarketName", localFunction);
                    tempRecord.TestDate = DatabaseConnect.DataRowField(row, "TestDate", localFunction);
                    tempRecord.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    //dion_delete tempRecord.Format = DatabaseConnect.DataRowField(row, "Format", localFunction);
                    tempRecord.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                    tempRecord.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    tempRecord.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", localFunction));

                    tempRecord.TestSong = new Test.TestSongs();
                    tempRecord.TestSong.LoadRecord(row, localFunction);

                    tempRecord.TestScore = new Test.TestScores();
                    tempRecord.TestScore.LoadRecord(row, localFunction);



                    tempRecord.TestDateStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP1", localFunction));
                    tempRecord.TestDateStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP2", localFunction));
                    tempRecord.TestDateStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP3", localFunction));
                    tempRecord.TestDateStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP4", localFunction));
                    tempRecord.TestDateStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP5", localFunction));
                    tempRecord.TestDateMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateMarketSpinsAllDay", localFunction));

                    //compute spins
                    tempRecord.StationSpinsAllDay = CMM.Mediabase.ComputeSpinsAll(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);
                    tempRecord.StationSpins6amMid = CMM.Mediabase.ComputeSpins6aMid(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);
                    tempRecord.StationSpins6am7p = CMM.Mediabase.ComputeSpins6a7p(tempRecord.TestDateStationSpinsDP1, tempRecord.TestDateStationSpinsDP2, tempRecord.TestDateStationSpinsDP3, tempRecord.TestDateStationSpinsDP4, tempRecord.TestDateStationSpinsDP5);

                    CMM.TAAScore taaScore = new TAAScore(tempRecord.StationID, tempRecord.MediabaseSongID, tempRecord.TestDate);

                    tempRecord.TAAScore = taaScore.Score;
                    tempRecord.TAAStyleName = CMM.Quintile.SetQuintileStyleName(taaScore.TAAQuintile, true);
                    tempRecord.TAAQuintileValue = taaScore.TAAQuintile;
                    tempRecord.TAADate = taaScore.ScoreDate;

                    /*
                    switch (tempRecord.TestSong.StationSpinsToDateDP1)
                    {
                        case -2:
                        case -3:
                            tempRecord.StationSpinsAllDayString = "NP";
                            tempRecord.StationSpins6am7pString = "NP";
                            tempRecord.StationSpins6amMidString = "NP";
                            break;
                        case -1:
                            tempRecord.StationSpinsAllDayString = "N/A";
                            tempRecord.StationSpins6am7pString = "N/A";
                            tempRecord.StationSpins6amMidString = "N/A";
                            break;
                        default:
                            tempRecord.StationSpinsAllDayString = tempRecord.StationSpinsAllDay.ToString();
                            tempRecord.StationSpins6amMidString = tempRecord.StationSpins6amMid.ToString();
                            //djr - 4.17.18 - compute the 6a-7p
                            tempRecord.StationSpins6am7pString = tempRecord.StationSpins6am7p.ToString();
                            break;
                    }
                    */

                    tempRecord.StationSpinsAllDayString = tempRecord.StationSpinsAllDay.ToString();
                    tempRecord.StationSpins6amMidString = tempRecord.StationSpins6amMid.ToString();
                    //djr - 4.17.18 - compute the 6a-7p
                    tempRecord.StationSpins6am7pString = tempRecord.StationSpins6am7p.ToString();



                    tempRecord.MarketSpinsString = tempRecord.TestDateMarketSpinsAllDay.ToString();



                    tempRecord.Project = new Project(tempRecord.ProjectID);
                    tempRecord.SalesOrder = new SalesOrder(tempRecord.Project.SalesOrderID);

                    list[counter] = tempRecord;
                    counter++;
                }


            }
            catch (Exception ex)
            {

                Log log = new Log("SongHistory.List", Functions.WebsiteRootLocation());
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
        public static bool AllowCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(146));
            return allow;
        }
        public static bool AllowOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(147));
            return allow;
        }
        public static bool AllowCustomConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(148));
            return allow;

        }
        public static bool AllowCustomConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(149));
            return allow;
        }
        public static bool AllowConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(150));
            return allow;
        }
        public static bool AllowConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(151));
            return allow;
        }
        /*************************************************************************/

        public static CMM.DropDownData[] BreakoutList(int songID, int projectTypeID, string startDate, string endDate)
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SongHistoryReport_Process";
                data.AddParam("@Type", "songhistory-breakoutlist");
                data.AddParam("@songid", songID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, "SongHistory.BreakoutList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "BreakoutID", "SongHistory.BreakoutList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "BreakoutName", "SongHistory.BreakoutList");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SongHistory.BreakoutList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static string BreakoutName(int breakoutID)
        {

            DatabaseConnect data = new DatabaseConnect();
            string breakoutName = "";

            try
            {

                data.StoredProcedure = "SongHistoryReport_Process";
                data.AddParam("@Type", "songhistory-breakoutname");
                data.AddParam("@ConsolidatedBreakoutID", breakoutID);
                breakoutName = data.GetField("BreakoutName", true, "CMM.SongHistory.BreakoutName");
            }
            catch (Exception ex)
            {

                Log log = new Log("CMM.SongHistory.BreakoutName", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return breakoutName;

        }
        public class Search
        {
            public string ArtistTitle = "";
            public string ArtistName = "";
            public string SongTitle = "";
            public int NumTests = 0;
            public int ProjectTypeID = 0;
            public int MediabaseSongID = 0;
            public string ProjectType = "";

            //for filtering
            public bool ValidRecord = false;

            public Search()
            {

            }

            public static SongHistory.Search[] List(string artist, string title, string startDate, string endDate)
            {

                SongHistory.Search[] list = new SongHistory.Search[0];
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "SongHistoryReport_Process";
                    data.AddParam("@Type", "songhistory-search");
                    data.AddParam("@Artist", artist);
                    data.AddParam("@Title", title);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, "SongHistory.Search.List");
                    list = new CMM.SongHistory.Search[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        CMM.SongHistory.Search tempRecord = new SongHistory.Search();

                        tempRecord.NumTests = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTests", "SongHistory.Search.List"));
                        tempRecord.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", "SongHistory.Search.List");
                        tempRecord.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", "SongHistory.Search.List");
                        tempRecord.ArtistTitle = tempRecord.ArtistName + "-" + tempRecord.SongTitle;
                        //dion_delete                        tempRecord.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", "SongHistory.Search.List"));
                        tempRecord.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", "SongHistory.Search.List"));
                        tempRecord.ProjectTypeID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", "SongHistory.Search.List"));
                        tempRecord.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName", "SongHistory.Search.List");
                        list[counter] = tempRecord;
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("SongHistory.Search.List", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

                //need to see what is allowed
                bool allowCallout = SongHistory.AllowCallout();
                bool allowOMT = SongHistory.AllowOMT();
                bool allowCustomConsolidatedCallout = SongHistory.AllowCustomConsolidatedCallout();
                bool allowCustomConsolidatedOMT = SongHistory.AllowCustomConsolidatedOMT();
                bool allowConsolidatedCallout = SongHistory.AllowConsolidatedCallout();
                bool allowConsolidatedOMT = SongHistory.AllowConsolidatedOMT();

                for (int recordCounter = 0; recordCounter < list.Length; recordCounter++)
                {
                    SongHistory.Search record = list[recordCounter];

                    //check callout
                    if ((allowCallout) && (record.ProjectTypeID == Globals.CALLOUT))
                    {
                        record.ValidRecord = true;

                    }

                    //check omt
                    if ((allowOMT) && (record.ProjectTypeID == Globals.OMT))
                    {
                        record.ValidRecord = true;
                    }


                    //check consolidated callout
                    if ((allowConsolidatedCallout) && (record.ProjectTypeID == Globals.CONSOLIDATED_CALLOUT))
                    {
                        record.ValidRecord = true;
                    }

                    //check consolidated omt
                    if ((allowConsolidatedOMT) && (record.ProjectTypeID == Globals.CONSOLIDATED_OMT))
                    {
                        record.ValidRecord = true;
                    }
                }

                //filter out all the records not allowed
                list = Array.FindAll(list, x => x.ValidRecord == true);


                return list;
            }
            public static SongHistory.Search[] ListByTAA(string artist, string title, string startDate, string endDate)
            {

                SongHistory.Search[] list = new SongHistory.Search[0];
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "SongHistory.Search.ListByTAA";

                try
                {

                    data.StoredProcedure = "SongHistoryReport_Process";
                    data.AddParam("@Type", "songhistory-search-by-taa");
                    data.AddParam("@Artist", artist);
                    data.AddParam("@Title", title);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, localFunction);
                    list = new CMM.SongHistory.Search[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        CMM.SongHistory.Search tempRecord = new SongHistory.Search();

                        tempRecord.NumTests = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTests", localFunction));
                        tempRecord.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", localFunction);
                        tempRecord.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", localFunction);
                        tempRecord.ArtistTitle = tempRecord.ArtistName + "-" + tempRecord.SongTitle;
                        //dion_delete        tempRecord.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", localFunction));
                        tempRecord.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                        tempRecord.ProjectTypeID = 9999;
                        tempRecord.ProjectType = "TAA";
                        list[counter] = tempRecord;
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("SongHistory.Search.List", Functions.WebsiteRootLocation());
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
        }//CLASS SERACH
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongHistory.CriticalMassMediaAppID);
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
            if (personnel.SongHistoryAccess)
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }

        public class Excel
        {
            public static string GetFullFileName(int personnelID, string artistName)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongHistory.CriticalMassMediaAppID);

                artistName = CMM.Functions.CleanFileName(artistName);
                string fullPath = "";
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string excelFileName = "Song_History_" + artistName + "_" + Functions.DateTimeStamp() + ".xlsx";

                    fullPath = folderPath + excelFileName;

                }
                catch
                {
                }

                return fullPath;
            }

            public static FileDownloadLog CreateExcelFile(SongHistory songHistory, SongHistory[] songHistoryResults)
            {
                //process the data results based on the information for the SongAveraging Report
                CMM.ProjectType projectType = new ProjectType(songHistory.ProjectTypeID);
                CMM.Song cmmSong = new Song(songHistory.SongID);
                CMM.Breakout breakout = new Breakout(songHistory.BreakoutID);
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Format[] cmmFormatList = CMM.Format.List();

                //set up the Excel inforamtion
                string fullFileName = GetFullFileName(songHistory.PersonnelID, cmmSong.ArtistTitle());
                CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

                cmmExcel.SetPage(songHistory.PageID);

               
                //write out the information fields
                int rowIndex = 0;
                cmmExcel.WriteCellData(rowIndex, 0, cmmSong.ArtistTitle());

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, projectType.ProjectTypeName + ": " + songHistory.StartDate + "-" + songHistory.EndDate);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "Breakout: " + breakout.BreakoutName);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "MBSID: " + cmmSong.MediabaseSongID);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "NOTE: Spin Counts are through test date");

                //write out the header fields
                #region
                rowIndex++;
                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, 0, "Station", "Station");
                cmmExcel.WriteCellHeader(rowIndex, 1, "Market", "Market");
                cmmExcel.WriteCellHeader(rowIndex, 2, "Format", "Format");
                cmmExcel.WriteCellHeader(rowIndex, 3, "Test Date", "date");
                cmmExcel.WriteCellHeader(rowIndex, 4, "Station Spins (24hr)");
                cmmExcel.WriteCellHeader(rowIndex, 5, "Station Spins (6am-Mid)", "");
                cmmExcel.WriteCellHeader(rowIndex, 6, "Station Spins (6am-7pm)", "");
                cmmExcel.WriteCellHeader(rowIndex, 7, "Market Spins (24hr)", "number");
                cmmExcel.WriteCellHeader(rowIndex, 8, "UNF", "number");
                cmmExcel.WriteCellHeader(rowIndex, 9, "NEG", "number");
                cmmExcel.WriteCellHeader(rowIndex, 10, "DDL", "number");
                cmmExcel.WriteCellHeader(rowIndex, 11, "NOP", "number");
                cmmExcel.WriteCellHeader(rowIndex, 12, "LIK", "number");
                cmmExcel.WriteCellHeader(rowIndex, 13, "FAV", "number");
                cmmExcel.WriteCellHeader(rowIndex, 14, "POP", "number");
                cmmExcel.WriteCellHeader(rowIndex, 15, "PTL", "number");
                cmmExcel.WriteCellHeader(rowIndex, 16, "TAA", "number");
                cmmExcel.WriteCellHeader(rowIndex, 17, "TAA\nDate", "date", 60);
                #endregion

                //write out all the data
                #region
                for (int counter = 0; counter < songHistoryResults.Length; counter++)
                {
                    CMM.SongHistory record = songHistoryResults[counter];
                    double writeTAAScore = CMM.TAAScore.WriteTAAScoreByTestSongID(record.TestSongID, record.TAAScore);

                    CMM.Station cmmStation = new CMM.Station(record.StationID);
                    CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, cmmStation.FormatID);
                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, record.StationName);
                    cmmExcel.WriteCellData(rowIndex, 1, cmmMarket.MarketName);
                    cmmExcel.WriteCellData(rowIndex, 2, cmmFormat.FormatName);
                    cmmExcel.WriteCellData(rowIndex, 3, CMM.Functions.cmm_date(record.TestDate), "date");
                    cmmExcel.WriteCellData(rowIndex, 4, CMM.Functions.cmm_cint(record.StationSpinsAllDayString), "number");
                    cmmExcel.WriteCellData(rowIndex, 5, CMM.Functions.cmm_cint(record.StationSpins6amMidString), "number");
                    cmmExcel.WriteCellData(rowIndex, 6, CMM.Functions.cmm_cint(record.StationSpins6am7pString), "number");
                    cmmExcel.WriteCellData(rowIndex, 7, CMM.Functions.cmm_cint(record.MarketSpinsString), "number");

                    cmmExcel.WriteCellData(rowIndex, 8, record.TestScore.UNF, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.UNFQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 9, record.TestScore.NEG, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.NEGQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 10, record.TestScore.DDL, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.DDLQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 11, record.TestScore.NOP, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.NOPQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 12, record.TestScore.LIK, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.LIKQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 13, record.TestScore.FAV, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.FAVQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 14, record.TestScore.POP, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.POPQuintileValue, true));
                    cmmExcel.WriteCellData(rowIndex, 15, record.TestScore.PTL, "", CMM.Quintile.SetQuintileStyleName(record.TestScore.PTLQuintileValue, true));
                    cmmExcel.WriteCellDataTAAScore(rowIndex, 16, record.TAAScore, record.TAAStyleName);
                    cmmExcel.WriteCellData(rowIndex, 17, Functions.cmm_date(record.TAADate), "date");
                }

                #endregion

                //save the excel and return it
                cmmExcel.Save();

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(songHistory.PersonnelID); ;
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.SongHistory.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileInfo.Name);

                return fileDownloadLog;

            }


        }

        public class DemoTest
        {
            public static void Process()
            {
                SongHistory reportSetup = new SongHistory();

                int songID = 23493468;

                //get the report settings
                reportSetup.SongID = songID;
                reportSetup.ProjectTypeID = 4;
                reportSetup.BreakoutID = 1;
                reportSetup.PageID = 0;
                reportSetup.StartDate = "1/1/22";
                reportSetup.EndDate = "4/19/22";

                //process and return the excel file
                CMM.SongHistory[] songHistoryResults = reportSetup.ProcessData();

                CMM.SongHistory.Excel.CreateExcelFile(reportSetup, songHistoryResults);

            }
        }

    }
}
