using System;
using System.Data;

namespace CMM
{
    public class LabelSongHistoryReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 140;
        /*************************************************************************/

        /**************************************************************************/
        public const int MasterTableID = 409;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int LabelSongHistoryID = 0;
        public int MediabaseSongID = 0;
         public string ReportDate = "";
        public int StationID = 0;
        public int MediabaseFormatID = 0;
         public string GRC = "";

        public double TAAScore = 0;
         public string TAAScoreDate = "";
        public int TAAQuintile = 0;
         public string TAAStylename = ""; //non-db

         public string TestDate = "";
        public int ProjectID = 0;

        public int UNFScore = 0;
        public int UNFQuintile = 0;
        public string UNFStylename = "";

        public int NEGScore = 0;
        public int NEGQuintile = 0;
         public string NEGStylename = "";

        public int DDLScore = 0;
        public int DDLQuintile = 0;
         public string DDLStylename = "";

        public int NOPScore = 0;
        public int NOPQuintile = 0;
         public string NOPStylename = "";

        public int LIKScore = 0;
        public int LIKQuintile = 0;
        public string LIKStylename = "";

        public int FAVScore = 0;
        public int FAVQuintile = 0;
        public string FAVStylename = "";

        public int POPScore = 0;
        public int POPQuintile = 0;
         public string POPStylename = "";

        public int PTLScore = 0;
        public int PTLQuintile = 0;
         public string PTLStylename = "";

        public int POP2Score = 0;
        public int POP2Quintile = 0;
         public string POP2Stylename = "";

        public int WeekSpinsDP1 = 0;
        public int WeekSpinsDP2 = 0;
        public int WeekSpinsDP3 = 0;
        public int WeekSpinsDP4 = 0;
        public int WeekSpinsDP5 = 0;

        public int SpinsToDateDP1 = 0;
        public int SpinsToDateDP2 = 0;
        public int SpinsToDateDP3 = 0;
        public int SpinsToDateDP4 = 0;
        public int SpinsToDateDP5 = 0;

        public int MarketSpinsToDateDP1 = 0;
        public int MarketSpinsToDateDP2 = 0;
        public int MarketSpinsToDateDP3 = 0;
        public int MarketSpinsToDateDP4 = 0;
        public int MarketSpinsToDateDP5 = 0;

        public int LastWeekRank = 0;
        public int ThisWeekRank = 0;
        public int PeakRank = 0;
         public string StationFirstMonitoreDate = "";

        //non-db
         public string StationName = "";
         public string MarketName = "";
         public string SongTitle = "";
        public int SongYear = 0;
        public string ArtistName = "";
        public int RecordLabelID = 0;
         public string RecordLabelName = "";
        public int RecordLabelGroupID = 0;
         public string RecordLabelGroupName = "";

        /**************************************************************************/
        #endregion

        #region
        /**************************************************************************/
        public LabelSongHistoryReport()
        {

        }
        public LabelSongHistoryReport(int labelSongHistoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "LabelSongHistoryReport()";
            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-information");
                data.AddParam("@LabelSongHistoryID", labelSongHistoryID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "LabelSongHistoryReport.LoadRecord(" + function + ")";
            try
            {
                this.LabelSongHistoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LabelSongHistoryID"));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                this.ReportDate = DatabaseConnect.DataRowField(row, "ReportDate");
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID"));
                this.GRC = DatabaseConnect.DataRowField(row, "GRC");
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.TestDate = DatabaseConnect.DataRowField(row, "TestDate");

                this.TAAScore = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TAAScore"));
                this.TAAScoreDate = DatabaseConnect.DataRowField(row, "TAAScoreDate");
                this.TAAQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TAAQuintile"));
                this.TAAStylename = Quintile.SetQuintileStyleName(this.TAAQuintile, true);

                this.UNFScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UNFScore"));
                this.UNFQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UNFQuintile"));
                this.UNFStylename = Quintile.SetQuintileStyleName(this.UNFQuintile, true);

                this.NEGScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NEGScore"));
                this.NEGQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NEGQuintile"));
                this.NEGStylename = Quintile.SetQuintileStyleName(this.NEGQuintile, true);

                this.DDLScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DDLScore"));
                this.DDLQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DDLQuintile"));
                this.DDLStylename = Quintile.SetQuintileStyleName(this.DDLQuintile, true);

                this.NOPScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NOPScore"));
                this.NOPQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NOPQuintile"));
                this.NOPStylename = Quintile.SetQuintileStyleName(this.NOPQuintile, true);

                this.LIKScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LIKScore"));
                this.LIKQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LIKQuintile"));
                this.LIKStylename = Quintile.SetQuintileStyleName(this.LIKQuintile, true);

                this.FAVScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FAVScore"));
                this.FAVQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FAVQuintile"));
                this.FAVStylename = Quintile.SetQuintileStyleName(this.FAVQuintile, true);

                this.POPScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "POPScore"));
                this.POPQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "POPQuintile"));
                this.POPStylename = Quintile.SetQuintileStyleName(this.POPQuintile, true);

                this.PTLScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PTLScore"));
                this.PTLQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PTLQuintile"));
                this.PTLStylename = Quintile.SetQuintileStyleName(this.PTLQuintile, true);

                this.POP2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "POP2Score"));
                this.POP2Quintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "POP2Quintile"));
                this.POP2Stylename = Quintile.SetQuintileStyleName(this.POP2Quintile, true);

                this.WeekSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekSpinsDP1"));
                this.WeekSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekSpinsDP2"));
                this.WeekSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekSpinsDP3"));
                this.WeekSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekSpinsDP4"));
                this.WeekSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekSpinsDP5"));

                this.SpinsToDateDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsToDateDP1"));
                this.SpinsToDateDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsToDateDP2"));
                this.SpinsToDateDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsToDateDP3"));
                this.SpinsToDateDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsToDateDP4"));
                this.SpinsToDateDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsToDateDP5"));

                this.MarketSpinsToDateDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP1"));
                this.MarketSpinsToDateDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP2"));
                this.MarketSpinsToDateDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP3"));
                this.MarketSpinsToDateDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP4"));
                this.MarketSpinsToDateDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP5"));

                this.LastWeekRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LastWeekRank"));
                this.ThisWeekRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ThisWeekRank"));
                this.PeakRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PeakRank"));

                this.StationFirstMonitoreDate = DatabaseConnect.DataRowField(row, "StationFirstMonitoreDate");
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void LoadFullRecord(DataRow row, string function)
        {
            string localFunction = "LabelSongHistoryReport.LoadFullRecord(" + function + ")";
            try
            {
                this.LoadRecord(row, function);

                this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                this.SongYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongYear"));
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle");
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                this.RecordLabelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelID"));
                this.RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName");
                this.RecordLabelGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelGroupID"));
                this.RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName");
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(LabelSongHistoryReport.MasterTableID, fieldName, this.LabelSongHistoryID, fieldValue, trackChanges);
        }
        public static string Update(int labelSongHistoryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            LabelSongHistoryReport labelSongHistoryReport = new LabelSongHistoryReport(labelSongHistoryID);
            labelSongHistoryReport.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-add");
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@LastWeekRank", this.LastWeekRank);
                data.AddParam("@PeakRank", this.PeakRank);
                data.AddParam("@GRC", this.GRC);
                data.Execute();
            }
            catch 
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        public static void Remove(int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-remove-format-records");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                data.Execute();
            }
            catch
            {
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void ProcessReport(int mediabaseFormatID, string reportDate)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-report-build-by-format");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                data.AddParam("@ReportDate", reportDate);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        public static void ProcessWeeklyReports(string reportDate = "")
        {
            //if we don't hage a report date, then let's get mondays date
            if (string.IsNullOrEmpty(reportDate))
            {
                reportDate = Functions.cmm_mondaysDate(Functions.Today());
            }

            //get the format list and filter out only those that do Label Song History Repots
            Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.AllowLabelSongHiistoryReport == true);

            //now loop through each format and run the report
            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
            {
                CMM.Format format = formatList[formatCounter];
                CMM.LabelSongHistoryReport.Excel.CreateExcelFileReport(format.MediabaseFormatID, reportDate);
                format.Update("LabelSongHistoryReportLastRun", reportDate);
            }

        }
        /**************************************************************************/

        /**************************************************************************/
        public static LabelSongHistoryReport[] GetReportData(int mediabaseFormatID, string reportDate)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LabelSongHistoryReport[] theList = null;
            int counter = 0;
            string localFunction = "LabelSongHistoryReport.GetReportData()";

            try
            {
                data.StoredProcedure = "LabelSongHistory_Process";
                data.AddParam("@Type", "label-song-history-report-final-results");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                data.AddParam("@ReportDate", reportDate);
                dt = data.GetData(true, localFunction);
                theList = new LabelSongHistoryReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new LabelSongHistoryReport();
                    theList[counter].LoadFullRecord(row, localFunction);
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
            return theList;
        }
        /**************************************************************************/

        /**************************************************************************/
        public static string InitialPath()
        {
            string initialPath = CMM.GlobalSettings.GetValue(199);
            return initialPath;
        }
        /**************************************************************************/

        #endregion


        public class Excel
        {
            public static void CreateExcelFileReport(int mediabaseFormatID, string reportDate)
            {
                int rowIndex = 0;
                int columnIndex = -1;

                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);


                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.LabelSongHistoryReport.CriticalMassMediaAppID);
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
                cmmApp.CurrentProcessingMessage = "Processing: " + mediabaseFormat.MediabaseFormatName + " for " + reportDate;
                cmmApp.UpdateProcessingLog();
                #endregion

                //Run the Stored Procedure
                LabelSongHistoryReport.ProcessReport(mediabaseFormatID, reportDate);

                //process the data results based on the information for the LabelSongHistory Report
                LabelSongHistoryReport[] LabelSongHistoryResults = LabelSongHistoryReport.GetReportData(mediabaseFormatID, reportDate);

                //set up the Excel inforamtion   

                string fullFilePath = LabelSongHistoryReport.InitialPath() + CMM.Functions.GetYear(reportDate) + "\\";
                Functions.DirectoryCreate(fullFilePath);

                string fileName = "Label Song History Report - " + mediabaseFormat.MediabaseFormatName + "-" + Functions.cmm_replace(Functions.cmm_date(reportDate), "/","-") + ".xlsx";
                fullFilePath += fileName;

                CMM.CMMExcel cmmExcel = new CMMExcel(fullFilePath, false);

                //write out the header fields
                #region
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record Label", "", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record Label Group", "", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Year", "Year");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Market", "Market");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "CRG", "crg");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "UNF", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "NEG", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "DDL", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "NOP", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "LIK", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "FAV", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "POP", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "PTL", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "2POP", "number", 50);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Test\nDate", "date");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nDate", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "STD\n6am-7pm", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "STD\n6am-12am", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "STD\nAll Day", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Mkt\nSTD\n6am-7pm", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Mkt\nSTD\n6am-12am", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Mt\nSTD\nAll Day", "spins", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "First\nMonitored\nDate", "date", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Weeks\n\nSince\nRelease", "number",75);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Last\nWeek\nRank", "number",75);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "This\nWeek\nRank", "number",75);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Peak\nRank", "number",75);
                #endregion

                //write out all the data
                #region               
                for (int counter = 0; counter < LabelSongHistoryResults.Length; counter++)
                {
                    CMM.LabelSongHistoryReport record = LabelSongHistoryResults[counter];
                    columnIndex = -1;

                    rowIndex++;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.ArtistName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongTitle);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelGroupName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongYear);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.StationName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MarketName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.GRC, "grc"); //spins 6am-7pm

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.UNFScore, record.UNFStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.NEGScore, record.NEGStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.DDLScore, record.DDLStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.NOPScore, record.NOPStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.LIKScore, record.LIKStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.FAVScore, record.FAVStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.POPScore, record.POPStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.PTLScore, record.PTLStylename);

                    columnIndex++;
                    cmmExcel.WriteCellDataSongScore(rowIndex, columnIndex, record.POP2Score, record.POP2Stylename);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.TestDate, "date");

                    columnIndex++;
                    cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, record.TAAScore, record.TAAStylename);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.TAAScoreDate);

                    columnIndex++;
                    int spinsToDate6am7pm = Mediabase.ComputeSpins6a7p(record.SpinsToDateDP1, record.SpinsToDateDP2, record.SpinsToDateDP3, record.SpinsToDateDP4, record.SpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, spinsToDate6am7pm, "spins"); //spins 6am-7pm

                    columnIndex++;
                    int spinsToDate6amMid = Mediabase.ComputeSpins6aMid(record.SpinsToDateDP1, record.SpinsToDateDP2, record.SpinsToDateDP3, record.SpinsToDateDP4, record.SpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, spinsToDate6amMid, "spins"); //spins 6am-12am

                    columnIndex++;
                    int spinsToDateAllDay= Mediabase.ComputeSpinsAll(record.SpinsToDateDP1, record.SpinsToDateDP2, record.SpinsToDateDP3, record.SpinsToDateDP4, record.SpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, spinsToDateAllDay, "spins"); //spins - all day

                    columnIndex++;
                    int marketSpinsToDate6am7pm = Mediabase.ComputeSpins6a7p(record.MarketSpinsToDateDP1, record.MarketSpinsToDateDP2, record.MarketSpinsToDateDP3, record.MarketSpinsToDateDP4, record.MarketSpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, marketSpinsToDate6am7pm, "spins"); //spins 6am-7pm

                    columnIndex++;
                    int marketSpinsToDate6amMid = Mediabase.ComputeSpins6aMid(record.MarketSpinsToDateDP1, record.MarketSpinsToDateDP2, record.MarketSpinsToDateDP3, record.MarketSpinsToDateDP4, record.MarketSpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, marketSpinsToDate6amMid, "spins"); //spins 6am-7pm

                    columnIndex++;
                    int marketSpinsToDateAllDay = Mediabase.ComputeSpins6aMid(record.MarketSpinsToDateDP1, record.MarketSpinsToDateDP2, record.MarketSpinsToDateDP3, record.MarketSpinsToDateDP4, record.MarketSpinsToDateDP5);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, marketSpinsToDateAllDay, "spins"); //spins - all day

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.StationFirstMonitoreDate, "date");    //release date

                    columnIndex++;
                    if (!string.IsNullOrEmpty(record.StationFirstMonitoreDate))
                    {
                        int weeksSinceFirstMonitored = CMM.Functions.cmm_dateDiff(CMM.Functions.Today(), record.StationFirstMonitoreDate, "week");
                        cmmExcel.WriteCellData(rowIndex, columnIndex, weeksSinceFirstMonitored, "number"); //weeks since 
                    }

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.LastWeekRank, "number"); //last week

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.ThisWeekRank, "number"); //this week 

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, 31, record.PeakRank, "number"); //peak rank

                    if (counter >= 5000)
                    {
                     //   break;

                    }
                }

                #endregion

                //save the excel and return it
                cmmExcel.Save();

                //mark app finished
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);


                return;
            }

        }
    }
}
