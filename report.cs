
using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class Reports
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 231; //misc reports
        /*************************************************************************/


        public static string GetFullNamePath(int personnelID, string fileName)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Reports.CriticalMassMediaAppID);


            string fullPath = "";
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = fileName;
                excelFileName += "_" + Functions.DateTimeStamp() + ".xlsx";

                fullPath = folderPath + excelFileName;

            }
            catch
            {
            }

            return fullPath;
        }
        public class SurveyDialReport
        {
            public string SurveyStartDate = "";
            public int ProjectID = 0;
            public string ProjectName = "";
            public string StoreQuestion = "";
            public string Param_Filename = "";
            public string AudienceDefinitionName = "";

            public int Sample = 0;
            public int Min = 0;
            public int Max = 0;
            public int Avg = 0;
            public int MaxSeconds = 0;

            public SurveyDialReport()
            {

            }
            public static SurveyDialReport[] LoadData(int year)
            {
                string localFunction = "Reports.SurveyDialReport.LoadData()";

                SurveyDialReport[] list = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "SurveyDialSummaryReport_Process";
                    data.AddParam("@Type", "survey-dial-summary-report");
                    data.AddParam("@Year", year);
                    dt = data.GetData(true, localFunction);
                    list = new SurveyDialReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        SurveyDialReport item = new SurveyDialReport();

                        item.SurveyStartDate = DatabaseConnect.DataRowField(row, "SurveyStartDate", localFunction);
                        item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                        item.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", localFunction);
                        item.StoreQuestion = DatabaseConnect.DataRowField(row, "StoreQuestion", localFunction);
                        item.Param_Filename = DatabaseConnect.DataRowField(row, "Param_Filename", localFunction);
                        item.AudienceDefinitionName = DatabaseConnect.DataRowField(row, "AudienceDefinitionName", localFunction);

                        item.Sample = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Sample", localFunction));
                        item.Max = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Max", localFunction));
                        item.Min = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Min", localFunction));
                        item.Avg = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Avg", localFunction));
                        item.MaxSeconds = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxSeconds", localFunction));

                        list[counter] = item;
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


            public static string CreateReport(int year, int personnelID)
            {

                string localFunction = "CMM.Reports.SurveyDialReport.CreateReport";
                SurveyDialReport[] dataList = LoadData(year);
                int rowIndex = 0;
                int columnIndex = 0;

                string fileName = "dial_summary_report.xlsx";
                string fullPath = Globals.TemporaryProcessingPath() + fileName;

                //create the reference to the file
                CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false);

                try
                {

                    //creat new sheet
                    #region
                    excelFile.NewWorkSheet(0, "Status Report");
                    #endregion

                    /**************************/
                    /*  CREATE THE HEADER ROW */
                    /**************************/
                    #region
                    columnIndex = 0;
                    excelFile.WriteCellDataHeader(columnIndex, "Survey\nDate", "date", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Project\nID", "number", 75);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Project Name", "", 250);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Question", "", 150);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "MediaFile", "", 300);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Audience\nDefinition", "", 250);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Sample", "", 75);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Max", "", 75);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Min", "", 75);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Avg", "", 75);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Max Secs", "", 75);
                    #endregion

                    /***********************************/
                    /*  now loop through all projects  */
                    /***********************************/
                    for (int counter = 0; counter < dataList.Length; counter++)
                    {
                        #region
                        SurveyDialReport record = dataList[counter];

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(record.SurveyStartDate), "date");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.ProjectID, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.ProjectName);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.StoreQuestion);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.Param_Filename);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.AudienceDefinitionName);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.Sample,"number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.Max, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.Min, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.Avg, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.MaxSeconds, "number");
                        #endregion
                    }

                    //save the file
                    excelFile.Save();

                    //Send Email
                    #region
                    CMM.Personnel personnel = new Personnel(personnelID);
                    CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);

                    email.From = "no-reply@criticalmassmedia.com";
                    email.To = personnel.Email;
                    email.AttachmentLocation = fullPath;
                    email.Subject = "Your Survey Dial Report Is Ready";
                    email.Message = "Here is your report";
                    email.Send();
                    #endregion

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, ex.Message);
                }



                return CMM.JSON.jsonWrite(true, fileName);


            }

        }


        public class SurveyPanelStats
        {
            public int SurveyPanelID = 0;
            public int ProjectID = 0;
            public int SalesOrderID = 0;
            public int NumRecords = 0;
            public string ProjectName = "";
            public string SurveyPanelName = "";
            public string FinalStatus = "";

            //
            public string StationName = "";
            public string MarketName = "";
            public string FormatName = "";
            public string ProjectTypeName = "";

            public SurveyPanelStats(){}

          
            public static SurveyPanelStats[] Load(string startDate, string endDate, string dispositionCode)
            {
                string localFunction = "Reports.SurveyPanelStats.Load()";
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SurveyPanelStats[] list = null;

                data.StoredProcedure = "SurveyPanelStats_Report";
                data.AddParam("@Type", "surveypanel-final-status-report");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@DispositionCode", dispositionCode);
                dt = data.GetData(true, "SurveyPanelStats.Load");
                list = new SurveyPanelStats[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    SurveyPanelStats item = new SurveyPanelStats();

                    item.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", localFunction));
                    item.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", localFunction));
                    item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    item.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", localFunction));
                    item.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", localFunction);
                    item.SurveyPanelName = DatabaseConnect.DataRowField(row, "SurveyPanel", localFunction);
                    item.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", localFunction);
                    list[counter] = item;
                    counter++;
                }

                CMM.Market[] marketList = CMM.Market.List();
                CMM.Format[] formatList = CMM.Format.List();
                CMM.ProjectType[] projectTypeList = CMM.ProjectType.List();

                for (int recordCounter = 0; recordCounter < list.Length; recordCounter++)
                {
                    SurveyPanelStats record = list[recordCounter];
                    CMM.SalesOrder salesOrder = new SalesOrder(record.SalesOrderID);
                    CMM.Station cmmStation = new Station(salesOrder.StationID);
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                    CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);
                    CMM.ProjectType projectType = CMM.ProjectType.Find(projectTypeList, salesOrder.ProjectTypeID);

                    record.MarketName = cmmMarket.MarketName;
                    record.StationName = cmmStation.StationName;
                    record.ProjectTypeName = projectType.ProjectTypeName;
                    record.FormatName = cmmFormat.FormatName;
                }

                 
                return list;
            }

          

        }
        public class JimCompletionReport
        {
            public int ProjectTypeID = 0;
             public string ProjectType = "";
             public string SalesOrderName = "";
             public string StationName = "";          
            public int SurveyPanelID = 0;
             public string SurveyPanel = "";
            public int NumCompletes = 0;
            public int ProjectID = 0;
             public string ProjectNameFull;
            public double TotalSurveyPanelCost = 0;

            public static string GetFullNamePath(int personnelID)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Reports.CriticalMassMediaAppID);


                string fullPath = "";
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string excelFileName = "Completion_Report_";
                    excelFileName += "_" + Functions.DateTimeStamp() + ".xlsx";

                    fullPath = folderPath + excelFileName;

                }
                catch
                {
                }

                return fullPath;
            }
            public static JimCompletionReport[] Load(int year, int month, bool yearToDate = false)
            {
                JimCompletionReport[] list = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    
                    data.StoredProcedure = "Reports_Process";
                    
                    if (yearToDate)
                    {
                        string startDate = "1/1/" + year;
                        string firstDayOfMonth = month + "/1/" + year;
                        string endDate = Functions.cmm_lastDayOfMonth(firstDayOfMonth);
                        endDate = Functions.DateAdd(endDate, "d", 1);
                        //this will add 1 day and filter on anything less than that
                        data.AddParam("@Type", "jim-completion-report-ytd");
                        data.AddParam("@Year", year);
                        data.AddParam("@StartDate", startDate);
                        data.AddParam("@EndDate", endDate);
                    }
                    else
                    {
                        data.AddParam("@Type", "jim-completion-report");
                        data.AddParam("@Year", year);
                        data.AddParam("@Month", month);
                    }
                    
                    dt = data.GetData(true, "CMM.Reports.JimCompletionReport.Load");
                    list = new JimCompletionReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        JimCompletionReport item = new JimCompletionReport();

                        item.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", "CMM.Reports.JimCompletionReport.Load"));
                        item.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName", "CMM.Reports.JimCompletionReport.Load");
                        item.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "CMM.Reports.JimCompletionReport.Load");
                        item.StationName = DatabaseConnect.DataRowField(row, "StationName", "CMM.Reports.JimCompletionReport.Load");
                        item.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "CMM.Reports.JimCompletionReport.Load"));
                        item.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", "CMM.Reports.JimCompletionReport.Load");
                        item.NumCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumCompletes", "CMM.Reports.JimCompletionReport.Load"));
                        item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "CMM.Reports.JimCompletionReport.Load"));
                        CMM.Project project = new CMM.Project(item.ProjectID);
                        item.ProjectNameFull = project.ProjectNameFull;
                        if (yearToDate)
                        {
                            item.TotalSurveyPanelCost = project.TotalSurveyPanelCost(item.SurveyPanelID);

                        }
                        else
                        {
                            item.TotalSurveyPanelCost = project.TotalSurveyPanelCost(item.SurveyPanelID, item.NumCompletes);
                        }
                       


                        list[counter] = item;
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("CMM.Reports.JimCompletionReport.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    

                }
                return list;

            }


        }



        public class MattWeeklyGenreReport
        {
            public int MediabaseSongID = 0;
            public string FormatName = "";
            public string SongTitle = "";
            public string ArtistName = "";
            public string SongYear = "";


            public static MattWeeklyGenreReport[] GetData(string reportDate)
            {
                MattWeeklyGenreReport[] list = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Genre_Process";
                    data.AddParam("@Type", "genre-weekly-report-no-genres");
                    data.AddParam("@TestDate", reportDate);
                    dt = data.GetData(true, "CMM.Reports.MattWeeklyGenreReport.Load");
                    list = new MattWeeklyGenreReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        MattWeeklyGenreReport record = new MattWeeklyGenreReport();

                        record.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", "CMM.Reports.JimCompletionReport.Load"));
                        record.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", "CMM.Reports.JimCompletionReport.Load");
                        record.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", "CMM.Reports.JimCompletionReport.Load");
                        record.FormatName = DatabaseConnect.DataRowField(row, "FormatName", "CMM.Reports.JimCompletionReport.Load");
                        record.SongYear = DatabaseConnect.DataRowField(row, "SongYear", "CMM.Reports.JimCompletionReport.Load");
                        list[counter] = record;
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("CMM.Reports.JimCompletionReport.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();


                }
                return list;

            }


            public static string CreateReport(string reportDate)
            {

                MattWeeklyGenreReport[] songList = GetData(reportDate);
                int rowIndex = 0;
                int columnIndex = 0;

                string fileName = "weekly_genre_report.xlsx";
                string fullPath = Globals.TemporaryProcessingPath() + fileName;

                //create the reference to the file
                CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false);

                try
                {

                    //creat new sheet
                    #region
                    excelFile.NewWorkSheet(0, "Song List");
                    #endregion


                    /**************************/
                    /*  CREATE THE HEADER ROW */
                    /**************************/
                    #region
                    columnIndex = 0;
                    excelFile.WriteCellDataHeader(columnIndex, "MBSID", "mbsid");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Song Title", "Song");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Format", "format", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Year", "Year", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Genre", "genre", 100);

                    #endregion

                    /***********************************/
                    /*  now loop through all songs  */
                    /***********************************/
                    for (int counter = 0; counter < songList.Length; counter++)
                    {
                        #region
                        MattWeeklyGenreReport record = songList[counter];

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.ArtistName);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.SongTitle);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.FormatName);
                        
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, record.SongYear);


                        #endregion
                    }

                    //save the file
                    excelFile.Save();

                    //Send Email
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 363);
                    email.EmailRequestID = 221;
                    email.AttachmentLocation = fullPath;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_DATE]", CMM.Functions.cmm_date(CMM.Functions.Today()));
                    email.Message = Functions.cmm_replace(email.Message, "[NUM_SONGS]", songList.Length);
                    email.Send();
                    #endregion

                }
                catch (Exception ex)
                {
                    Log log = new Log("MattWeeklyGenreReport.CreateReport", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, ex.Message);
                }


                return CMM.JSON.jsonWrite(true, fileName);


            }
        }





        public class JimProjectStatusReport
        {
            /************************************************************************************************************/
            private const int CriticalMassMediaAppID = 64;
            /************************************************************************************************************/

            public JimProjectStatusReport()
            { }
            public static Project[] GetList()
            {
                Project[] list = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                   
                    data.StoredProcedure = "Reports_Process";                    
                    data.AddParam("@Type", "jim-daily-project-status-report");                    
                    dt = data.GetData(true, "CMM.Reports.JimProjectStatusReport.Load");
                    list = new Project[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Project();
                        list[counter].LoadRecord(row);                        
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("CMM.Reports.JimProjectStatusReport.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    

                }
                return list;

            }

            /************************************************************************************************************/
            /* Excel Functionality */
            /************************************************************************************************************/
            public static string Excel()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(Reports.JimProjectStatusReport.CriticalMassMediaAppID); 
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return "";
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion
                string finished =  JimProjectStatusReport.CMMExcel.CreateReport();

                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

                return finished;
            }


            public class CMMExcel
            {
                public static string CreateReport()
                {

                    Project[] surveyList = GetList();
                    int rowIndex = 0;
                    int columnIndex = 0;

                    string fileName = "daily-project-status-report.xlsx";
                    string fullPath = Globals.TemporaryProcessingPath() + fileName;

                    //create the reference to the file
                    CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false);


                    try
                    {

                        //creat new sheet
                        #region
                        excelFile.NewWorkSheet(0, "Status Report");
                        #endregion
                        

                        /**************************/
                        /*  CREATE THE HEADER ROW */
                        /**************************/
                        #region
                        columnIndex = 0;
                        excelFile.WriteCellDataHeader(columnIndex, "Sales Order", "SalesOrder");
                        
                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Project", "Project");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Start Date", "", 100);

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Days In Field", "",100);

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Target","",100);

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Completes", "", 100);

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Total Cost", "", 100);                        
                        #endregion

                        /***********************************/
                        /*  now loop through all projects  */
                        /***********************************/
                        for (int counter = 0; counter < surveyList.Length; counter++)
                        {
                            #region
                            Project project = surveyList[counter];
                            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                            rowIndex++;
                            columnIndex = -1;

                            columnIndex++;
                            excelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderName);

                            columnIndex++;
                            excelFile.WriteCellData(rowIndex, columnIndex, project.ProjectNameFull);

                            columnIndex++;
                            excelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(project.SurveyStartDate));

                            //days in field
                            columnIndex++;
                            int numDays = Functions.cmm_dateDiff(Functions.Today(), Functions.cmm_date(project.SurveyStartDate), "d");
                            excelFile.WriteCellData(rowIndex, columnIndex, numDays);

                            //target
                            columnIndex++;
                            int target = project.TotalTarget();
                            excelFile.WriteCellData(rowIndex, columnIndex, target);

                            //# completes
                            columnIndex++;
                            int completes = project.TotalCompletes();
                            excelFile.WriteCellData(rowIndex, columnIndex, completes);

                            //cost
                            columnIndex++;
                            project.ComputeValues();
                            string cost = Functions.cmm_money(project.TotalCost);
                            excelFile.WriteCellData(rowIndex, columnIndex, cost, "money");


                            #endregion
                        }

                        //save the file
                        excelFile.Save();

                        //Send Email
                        #region
                        CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
                        email.EmailRequestID = 133;
                        email.From = "jimcalder@criticalmassmedia.com";
                        email.AttachmentLocation = fullPath;
                        email.Subject = "Project Status Report: " + CMM.Functions.cmm_date(CMM.Functions.Today());
                        email.Message = "Here is your project status report";
                        email.Send();
                        #endregion

                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("JimProjectStatusReport.Excel", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                        return CMM.JSON.jsonWrite(false, ex.Message);
                    }



                    return CMM.JSON.jsonWrite(true, fileName);

                    
                }
            }
              


        }
        
        public class OMTProjectTracker
        {
            //this is used by denis

            public int MarketID = 0;
             public string MarketName = "";
             public string MarketLink = "";

            public int SalesOrderID = 0;
             public string SalesOrderName = "";
             public string SalesOrderYear = "";
             public string SalesOrderQuarter = "";
             public string SalesOrderLink = "";

            public int StationID = 0;
             public string StationName = "";
             public string StationLink = "";

            public string Format = "";
            public string OnlineDate = "";
            public string OfflineDate = "";
//dion_delete             public string MusicReportDate = "";
             public string MusicReportDateSent = "";
            public int NumDays = 0;
             public string NumAvgDays = "N/A";
            public bool Calculated = false;
             public string DateCancelled = null;
            public bool HasArtist = false;
            public bool HasIHeart = false;
            public int ProjectID = 0;
             public string ProjectName = "";

            public static string FilterTypeList(string filterType)
            {
                CMM.DropDownData[] list = null;
                string optionList = "";

                switch (filterType)
                {
                    case "Format":
                        list = CMM.List.DropDownList("OMTFormatList");
                        break;
                    case "Market":
                        list = CMM.List.DropDownList("OMTMarketList");
                        break;
                    case "Station": 
                        list = CMM.List.DropDownList("OMTStationList");
                        break;
                    case "Quarter":
                        list = CMM.List.DropDownList("OMTQuarterList");
                        break;
                    default: //year
                         list = CMM.List.DropDownList("YearList");
                        break;
                }


                optionList = "<select name=\"FilterOption\" class=\"form-select\" id=\"FilterOption\" >";
                for (int counter = 0; counter < list.Length; counter++ )
                {

                    optionList += "<option value=\"" + list[counter].DropDownValue + "\">" + list[counter].DropDownDescription + "</option>";
                }
                optionList += "</select>";
                return optionList;


            }

            public static OMTProjectTracker[] Load(string filterType, string filterOption, int projectTypeID)
            {
                OMTProjectTracker[] list = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    
                    data.StoredProcedure = "Reports_Process";
                    data.AddParam("@Type", "robin-omt-report-results");
                    data.AddParam("@FilterType", filterType);
                    data.AddParam("@FilterOption", filterOption);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    dt = data.GetData(true, "CMM.Reports.OMTProjectTracker.Load");
                    list = new OMTProjectTracker[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        OMTProjectTracker item = new OMTProjectTracker();

                        item.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", "CMM.Reports.OMTProjectTracker.Load"));
                        item.MarketName = DatabaseConnect.DataRowField(row, "MarketName", "CMM.Reports.OMTProjectTracker.Load");
                        item.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", "CMM.Reports.OMTProjectTracker.Load"));
                        item.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "CMM.Reports.OMTProjectTracker.Load");
                        item.StationName = DatabaseConnect.DataRowField(row, "StationName", "CMM.Reports.OMTProjectTracker.Load");
                        item.Format = DatabaseConnect.DataRowField(row, "Format", "CMM.Reports.OMTProjectTracker.Load");
                        item.SalesOrderYear = DatabaseConnect.DataRowField(row, "SalesOrderYear", "CMM.Reports.OMTProjectTracker.Load");
                        item.OnlineDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "InFieldDate", "CMM.Reports.OMTProjectTracker.Load"));
                        item.OfflineDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "OutOfFieldDate", "CMM.Reports.OMTProjectTracker.Load"));
                       //dion_delete item.MusicReportDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MusicReportDueDate", "CMM.Reports.OMTProjectTracker.Load"));
                        item.SalesOrderQuarter = DatabaseConnect.DataRowField(row, "SalesOrderQuarter", "CMM.Reports.OMTProjectTracker.Load");
                        item.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "CMM.Reports.OMTProjectTracker.Load"));
                        item.MusicReportDateSent = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MusicReportSentDate", "CMM.Reports.OMTProjectTracker.Load"));
                     //   item.DateCancelled = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "CanceledDate", "CMM.Reports.OMTProjectTracker.Load"));
                        item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "CMM.Reports.OMTProjectTracker.Load"));

                        item.SalesOrderLink = CMM.Links.SalesOrder(item.SalesOrderID, item.SalesOrderName);
                        item.StationLink = CMM.Links.Station(item.StationID, item.StationName);
                        item.MarketLink = CMM.Links.Market(item.MarketID, item.MarketName);
                   
                       
                        if ((!string.IsNullOrEmpty(item.OnlineDate)) & (!string.IsNullOrEmpty(item.OfflineDate)))
                        {
                            item.NumDays = Functions.cmm_dateDiff( item.OfflineDate, item.OnlineDate);
                            item.Calculated = true;
                        }

                        if (item.NumDays != 0)
                        {
                            item.NumAvgDays = item.NumDays.ToString();
                        }

                        item.HasArtist = CMM.Project.HasArtistDPFields(item.ProjectID);
                        item.HasIHeart = CMM.Project.HasIHeartDPFields(item.ProjectID);

                        list[counter] = item;
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("CMM.Reports.OMTProjectTracker.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                 
                }
                return list;

            }


        }        
        public class ConsolidatedPush
        {
            public int StationID = 0;            
             public string StationName = "";
            public int FormatID = 0;
            public string Format = "";
            public string FormatLink = "";

            public int PersonnelID = 0;
             public string PersonnelName = "";
             public string PersonnelEmail = "";

            //non DB fields
             public string StationLink = "";
             public string PersonnelLink = "";

            public ConsolidatedPush()
            {

            }

            public static Personnel[] GlobalPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] list = null;

                
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "report-permissions-pushreport-global");
                dt = data.GetData(true, "PushReportPermissions.Load");
                list = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Personnel();
                    list[counter].LoadRecord(row, "ConsolidatedPush.GlobalPermissions");
                    counter++;
                }

                return list;
            }
            public static ConsolidatedPush[] StationFormatPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ConsolidatedPush[] list = null;

                
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "consolidated-pushreport-permissions-station-format");
                dt = data.GetData(true, "ConsolidatedPush.StationFormatPermissions");
                list = new ConsolidatedPush[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ConsolidatedPush item = new ConsolidatedPush();

                    item.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "ConsolidatedPush.StationFormatPermissions"));
                    item.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", "ConsolidatedPush.StationFormatPermissions"));
                    item.Format = DatabaseConnect.DataRowField(row, "Format", "ConsolidatedPush.StationFormatPermissions");
                    item.StationName = DatabaseConnect.DataRowField(row, "StationName", "ConsolidatedPush.StationFormatPermissions");
                    item.StationLink = CMM.Links.Station(item.StationID, item.StationName);
                    item.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "ConsolidatedPush.StationFormatPermissions"));
                    item.PersonnelName = DatabaseConnect.DataRowField(row, "Name", "ConsolidatedPush.StationFormatPermissions");
                    item.PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "ConsolidatedPush.StationFormatPermissions");


                    if (item.StationID > 0)
                    {
                        item.StationLink = Links.Station(item.StationID, item.StationName);
                    }
                    else
                    {
                        item.StationLink = "N/A";
                    }

                    if (item.FormatID > 0)
                    {
                        item.FormatLink = Links.Format(item.FormatID, item.Format);
                    }
                    else
                    {
                        item.FormatLink = "N/A";
                    }

                    item.PersonnelLink = Links.Personnel(item.PersonnelID, item.PersonnelName);
                    list[counter] = item;
                    counter++;
                }

                return list;

            }
        }
        public class SpinsScores
        {
            public int StationID = 0;
             public string StationName = "";

            public int FormatID = 0;
            public string Format = "";
            public string FormatLink = "";

            public int PersonnelID = 0;
             public string PersonnelName = "";
             public string PersonnelEmail = "";

            //non DB fields
            public string StationLink = "";
             public string PersonnelLink = "";

            public SpinsScores()
            {

            }

            public static Personnel[] GlobalPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] list = null;

                
                data.StoredProcedure = "SpinsScores_Process";
                data.AddParam("@Type", "spins-scores-all-access-list");
                dt = data.GetData(true, "SpinsScores.GlobalPermissions");
                list = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Personnel();
                    list[counter].LoadRecord(row, "SpinsScores.GlobalPermissions");
                    counter++;
                }

                return list;
            }
            public static SpinsScores[] StationFormatPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SpinsScores[] list = null;

                
                data.StoredProcedure = "SpinsScores_Process";
                data.AddParam("@Type", "spins-scores-permissions-station-format");
                dt = data.GetData(true, "SpinsScores.StationFormatPermissions");
                list = new SpinsScores[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    SpinsScores item = new SpinsScores();

                    item.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "SpinsScores.StationFormatPermissions"));
                    item.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", "SpinsScores.StationFormatPermissions"));
                    item.Format = DatabaseConnect.DataRowField(row, "Format", "SpinsScores.StationFormatPermissions");
                    item.StationName = DatabaseConnect.DataRowField(row, "StationName", "SpinsScores.StationFormatPermissions");
                    item.StationLink = CMM.Links.Station(item.StationID, item.StationName);
                    item.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "SpinsScores.StationFormatPermissions"));
                    item.PersonnelName = DatabaseConnect.DataRowField(row, "Name", "SpinsScores.StationFormatPermissions");
                    item.PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "SpinsScores.StationFormatPermissions");


                    if (item.StationID > 0)
                    {
                        item.StationLink = Links.Station(item.StationID, item.StationName);
                    }
                    else
                    {
                        item.StationLink = "N/A";
                    }

                    if (item.FormatID > 0)
                    {
                        item.FormatLink = Links.Format(item.FormatID, item.Format);
                    }
                    else
                    {
                        item.FormatLink = "N/A";
                    }

                    item.PersonnelLink = Links.Personnel(item.PersonnelID, item.PersonnelName);
                    list[counter] = item;
                    counter++;
                }

                return list;

            }
        }
        public class IACReport
        {
            public int StationID = 0;
             public string StationName = "";

            public int FormatID = 0;
            public string Format = "";
            public string FormatLink = "";

            public int PersonnelID = 0;
             public string PersonnelName = "";
             public string PersonnelEmail = "";

            //non DB fields
             public string StationLink = "";
             public string PersonnelLink = "";

            public IACReport()
            {

            }

            public static Personnel[] DION_DELETE_GlobalPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] list = null;

                
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-all-access-list");
                dt = data.GetData(true, "IACReport.GlobalPermissions");
                list = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Personnel();
                    list[counter].LoadRecord(row, "IACReport.GlobalPermissions");
                    counter++;
                }

                return list;
            }
            public static IACReport[] StationFormatPermissions()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                IACReport[] list = null;

                
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-permissions-station-format");
                dt = data.GetData(true, "IACReport.StationFormatPermissions");
                list = new IACReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    IACReport item = new IACReport();

                    item.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "IACReport.StationFormatPermissions"));
                    item.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", "IACReport.StationFormatPermissions"));
                    item.Format = DatabaseConnect.DataRowField(row, "Format", "IACReport.StationFormatPermissions");
                    item.StationName = DatabaseConnect.DataRowField(row, "StationName", "IACReport.StationFormatPermissions");
                    item.StationLink = CMM.Links.Station(item.StationID, item.StationName);
                    item.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "IACReport.StationFormatPermissions"));
                    item.PersonnelName = DatabaseConnect.DataRowField(row, "Name", "IACReport.StationFormatPermissions");
                    item.PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "IACReport.StationFormatPermissions");


                    if (item.StationID > 0)
                    {
                        item.StationLink = Links.Station(item.StationID, item.StationName);
                    }
                    else
                    {
                        item.StationLink = "N/A";
                    }

                    if (item.FormatID > 0)
                    {
                        item.FormatLink = Links.Format(item.FormatID, item.Format);
                    }
                    else
                    {
                        item.FormatLink = "N/A";
                    }

                    item.PersonnelLink = Links.Personnel(item.PersonnelID, item.PersonnelName);
                    list[counter] = item;
                    counter++;
                }

                return list;

            }
        }
        public class CalloutCompleteScreenReport
        {
            public int MarketID = 0;
             public string Market = "";
            public int StationID = 0;
             public string StationName = "";
             public string ScreenDemo = "";
             public string ScreenRace = "";
             public string ScreenMontage = "";
             public string ScreenListening = "";
             public string ScreenOther = "";
            public int ScopePercentage = 0;
            public string AddedBy = "";
             public string DateAdded = null;
           //  public string SalesOrderName = "";
            public string Format = "";
             public string SampleSize = "";
            public bool HasMontage = false;
             public string ScreenMontageDate = null;
            public int ScreenChangeLogID = 0;

            public CalloutCompleteScreenReport()
            {

            }
            public static CalloutCompleteScreenReport[] Load(string startYear, string endYear, int formatID, bool showComplete = false)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalloutCompleteScreenReport[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                if (!showComplete)
                {
                    data.AddParam("@Type", "complete-screen-report-callout");
                }
                else
                {
                    data.AddParam("@Type", "complete-screen-report-callout-complete");
                }
                data.AddParam("@Year", startYear);
                data.AddParam("@EndYear", endYear);
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, "CalloutCompleteScreenReport.Load");
                list = new CalloutCompleteScreenReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CalloutCompleteScreenReport item = new CalloutCompleteScreenReport();
                    item.LoadRecord(row, "CalloutCompleteScreenReport.Load");                    
                    list[counter] = item;
                    counter++;
                }

                return list;

            }
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.Market =DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                    this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                    this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                    this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                    this.ScreenOther  = DatabaseConnect.DataRowField(row, "ScreenOther", function);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.DateAdded = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAdded", function));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                    this.Format = DatabaseConnect.DataRowField(row, "Format", function);
                    this.SampleSize = DatabaseConnect.DataRowField(row, "SampleSize", function);
                    this.HasMontage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasMontage", function));
                    this.ScreenMontage = DatabaseConnect.DataRowField(row, "ScreenMontage", function);
                    this.ScreenMontageDate = DatabaseConnect.DataRowField(row, "ScreenMontageDate", function);
                    this.ScreenMontageDate = Functions.cmm_defaultValue(Functions.cmm_date(this.ScreenMontageDate), "N/A");
                    this.ScopePercentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScopePercentage", function));
                    this.ScreenChangeLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenChangeLogID", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Reports.CalloutCompleteScreenReport", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }            
            }
        }
        public class OMTCompleteScreenReport
        {
            public int MarketID = 0;
             public string Market = "";

            public int StationID = 0;
             public string StationName = "";
            public string Format = "";
            
            public int SalesOrderID = 0;
             public string SalesOrderName = "";

             public string ScreenDemo = "";
             public string ScreenRace = "";
             public string ScreenListening = "";
             public string ScreenGeography = "";

            public OMTCompleteScreenReport()
            {

            }
            public static OMTCompleteScreenReport[] Load(string year, int projectTypeID, int formatID)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                OMTCompleteScreenReport[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "complete-screen-report-omt");
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, "OMTCompleteScreenReport.Load");
                list = new OMTCompleteScreenReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    OMTCompleteScreenReport item = new OMTCompleteScreenReport();
                    item.LoadRecord(row, "OMTCompleteScreenReport.Load");
                    list[counter] = item;
                    counter++;
                }

                return list;

            }
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.Market = DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));

                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                    this.Format = DatabaseConnect.DataRowField(row, "Format", function);

                    this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                    this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                    this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                    this.ScreenGeography = DatabaseConnect.DataRowField(row, "ScreenGeography", function);

                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", function));
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", function);

                }
                catch (Exception ex)
                {
                    Log log = new Log("Reports.OMTCompleteScreenReport", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public static Personnel[] DION_DELETE_AllAccess()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] list = null;


            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-permissions-allaccess");
            dt = data.GetData(true, "AllAccess.Load");
            list = new Personnel[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Personnel();
                list[counter].LoadRecord(row, "AllAccess.Load");
                counter++;
            }

            return list;
        }
        public static Project[] CalloutDailyCalendarReports(string reportDate)
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "callout-day-calendar-project");
            data.AddParam("@Date", reportDate);
            dt = data.GetData(true, "CalloutDailyCalendarReports.Load");
            list = new Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Project();
                list[counter].LoadRecord(row);
                counter++;
            }

            return list;
        }
        public static Project[] CalloutDailyCalendarHooks(string reportDate)
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "callout-day-calendar-hooks");
            data.AddParam("@Date", reportDate);
            dt = data.GetData(true, "CalloutDailyCalendarHooks.Load");
            list = new Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Project();
                list[counter].LoadRecord(row);
                counter++;
            }

            return list;
        }
        public static Personnel[] SongHistoryPermissions()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-permissions-songhistory");
            dt = data.GetData(true, "SongHistoryPermissions.Load");
            list = new Personnel[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Personnel();
                list[counter].LoadRecord(row, "SongHistoryPermissions.Load");
                counter++;
            }

            return list;
        }
        public static Personnel[] LabelSongHistoryPermissions()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-permissions-labelsonghistory");
            dt = data.GetData(true, "LabelSongHistoryPermissions.Load");
            list = new Personnel[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Personnel();
                list[counter].LoadRecord(row, "LabelSongHistoryPermissions.Load");
                counter++;
            }

            return list;
        }
         public static SalesOrder[] ActiveClientsList(int year)
        {
            string localFunction = "Reports.ActiveClientsList";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-activeclient-main");
            data.AddParam("@Year", year);
            dt = data.GetData(true, "ActiveClientsList.Load");
            list = new SalesOrder[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.SalesOrder();
                list[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return list;
        }
       
         public static SalesOrder[] OMTRevenueReport(int year, int month)
         {
            string localFunction = "Reports.OMTRevenueReport";
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SalesOrder[] list = null;

             
             data.StoredProcedure = "Reports_Process";
             data.AddParam("@Type", "omt-revenue-report");
             data.AddParam("@Year", year);
             data.AddParam("@Month", month);
             dt = data.GetData(true, "OMTRevenueReport.Load");
             list = new SalesOrder[dt.Rows.Count];

             foreach (DataRow row in dt.Rows)
             {
                 list[counter] = new SalesOrder();
                 list[counter].LoadRecord(row, localFunction);
                 counter++;

             }

             return list;

         }
         public class JobTitlesReport
        {
            
            public int StationID = 0;
             public string StationName = "";

            public int StationMarketID = 0;
             public string StationMarket = "";

                        public int JobMarketID = 0;

            public int PersonnelID = 0;
             public string PersonnelName = "";
             public string PersonnelEmail = "";
             public string StationJobTitle = "";
            public string JobMarket = "";


            public JobTitlesReport()
            {

            }
            public static Personnel.PersonnelJobs[] Load()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-permissions-jobtitles");
                dt = data.GetData(true, "JobTitlesReport.Load");
                list = new Personnel.PersonnelJobs[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    
                    list[counter] = new Personnel.PersonnelJobs();
                    list[counter].LoadRecord(row);                      
                    counter++;                
                }

                return list;

            }
         
        }
        public class ActiveClientsCallout
        {

            public int SalesOrderID = 0;
             public string SalesOrder = "";
            public int NumReports = 0;


            public ActiveClientsCallout()
            {

            }
            public static ActiveClientsCallout[] Load(int year, int month)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ActiveClientsCallout[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-activeclient-callout-monthly");
                data.AddParam("@Year", year);
                data.AddParam("@Month", month);
                dt = data.GetData(true, "ActiveClientsCallout.Load");
                list = new ActiveClientsCallout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ActiveClientsCallout item = new ActiveClientsCallout();

                    item.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", "ActiveClientsCallout.Load"));
                    item.SalesOrder = DatabaseConnect.DataRowField(row, "SalesOrderName", "ActiveClientsCallout.Load");
                    item.NumReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumReports", "ActiveClientsCallout.Load"));                  
                    list[counter] = item;
                    counter++;
                }

                return list;

            }

        }
        public class CalloutByDate
        {
             public string ProjectName = "";
            public int ProjectID = 0;
             public string SurveyRandomCode = "";
             public string MarketName = "";
             public string StartDate = "";
             public string EndDate = "";

            public CalloutByDate()
            {

            }
            public static CalloutByDate[] Load()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalloutByDate[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-callout-by-date");
                dt = data.GetData(true, "CalloutByDate.Load");
                list = new CalloutByDate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CalloutByDate item = new CalloutByDate();

                    item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "CalloutByDate.Load"));
                    item.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", "CalloutByDate.Load");
                    item.SurveyRandomCode = DatabaseConnect.DataRowField(row, "SurveyRandomCode", "CalloutByDate.Load");
                    item.MarketName = DatabaseConnect.DataRowField(row, "MarketName", "CalloutByDate.Load");
                    item.StartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "StartDate", "CalloutByDate.Load"));
                    item.EndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EndDate", "CalloutByDate.Load"));
                    list[counter] = item;
                    counter++;
                }

                return list;

            }

        }
        public class ExposureReport
        {            
            public ExposureReport()
            {

            }
            public static Project[] GetList(string reportDate)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Project[] list = null;


                data.StoredProcedure = "ExposureReport_Process";
                data.AddParam("@Type", "exposure-report-list");
                data.AddParam("@Date", reportDate);
                dt = data.GetData(true, "ExposureReport.GetList");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    Project item = new Project();
                    list[counter] = item;
                    list[counter].LoadRecord(row);                   
                    counter++;
                }

                return list;

            }
            public static string MonitorDateRange(string reportDate)
            {
                string startDate = Functions.DateAdd(reportDate, "d", 1);
                string endDate = Functions.DateAdd(reportDate, "d", 7);
                return startDate + " - " + endDate;
            }

            public static string ExposureDueDate(string reportDate)
            {
                string dueDate = Functions.DateAdd(reportDate, "d", 8);
                return dueDate;
            }
        }
        public class CalloutCountByMarket
        {
             public string MarketName = "";
            public int MarketID = 0;
            public int NumStations = 0;
            public int NumReports = 0;
            public int JanReports = 0;
            public int FebReports = 0;
            public int MarReports = 0;
            public int AprReports = 0;
            public int MayReports = 0;
            public int JunReports = 0;
            public int JulReports = 0;
            public int AugReports = 0;
            public int SepReports = 0;
            public int OctReports = 0;
            public int NovReports = 0;
            public int DecReports = 0;

            public CalloutCountByMarket()
            {

            }

            public void GetMonthCounts(int year)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalloutCountByMarket[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-callout-count-by-market-part2");
                data.AddParam("@Year", year);
                data.AddParam("@MarketID", this.MarketID);
                dt = data.GetData(true, "CalloutByDate.Load");
                list = new CalloutCountByMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    int month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", "CalloutCountByMarket.Load"));
                    int numReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalReports", "CalloutCountByMarket.Load"));

                    switch (month)
                    {
                        case 1:
                            this.JanReports = numReports;
                            break;
                        case 2:
                            this.FebReports = numReports;
                            break;
                        case 3:
                            this.MarReports = numReports;
                            break;
                        case 4:
                            this.AprReports = numReports;
                            break;
                        case 5:
                            this.MayReports = numReports;
                            break;
                        case 6:
                            this.JunReports = numReports;
                            break;
                        case 7:
                            this.JulReports = numReports;
                            break;
                        case 8:
                            this.AugReports = numReports;
                            break;
                        case 9:
                            this.SepReports = numReports;
                            break;
                        case 10:
                            this.OctReports = numReports;
                            break;
                        case 11:
                            this.NovReports = numReports;
                            break;
                        case 12:
                            this.DecReports = numReports;
                            break;

                    }
                }
            }
            public static CalloutCountByMarket[] Load(int year)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalloutCountByMarket[] list = null;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-callout-count-by-market");
                data.AddParam("@Year", year);
                dt = data.GetData(true, "CalloutByDate.Load");
                list = new CalloutCountByMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CalloutCountByMarket item = new CalloutCountByMarket();

                    item.MarketName = DatabaseConnect.DataRowField(row, "MarketName", "CalloutCountByMarket.Load");
                    item.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", "CalloutCountByMarket.Load"));
                    item.NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Num_Stations", "CalloutCountByMarket.Load"));
                    item.NumReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalReports", "CalloutCountByMarket.Load"));
                    list[counter] = item;
                    list[counter].GetMonthCounts(year);
                    counter++;
                }

                return list;

            }

        }
        public class CalloutCountByMonth
        {
             public string MarketName = "";
            public int MarketID = 0;
            public int NumStations = 0;
            public int NumReports = 0;

            public CalloutCountByMonth()
            {

            }
            public static SalesOrder[] SalesOrderList(int year)
            {
            string localFunction = "Reports.CalloutCountByMonth.SalesORderList";
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SalesOrder[] list = null;

                    
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "callout-count-by-month-salesorder");
                data.AddParam("@Year", year);
                dt = data.GetData(true, "CalloutCountByMonth.SalesOrderList");
                list = new SalesOrder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SalesOrder();
                    list[counter].LoadRecord(row, localFunction);
                        
                    counter++;
                }

                return list;

            }
            public static Project[] ProjectList(int year)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Project[] list = null;

                    
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "callout-count-by-month-project");
                data.AddParam("@Year", year);
                dt = data.GetData(true, "CalloutCountByMonth.ProjectList");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
                    list[counter].LoadRecord(row);
                        
                    counter++;
                }

                return list;

            }
            public static int NumReportsScheduled(int salesOrderID, Project[] projectList)
            {
                int numReports = 0;
                for (int counter = 0; counter < projectList.Length; counter ++)
                {
                    if (projectList[counter].SalesOrderID == salesOrderID)
                    {
                        numReports++;
                    }
                }
                return numReports;
            }
            public static int NumReportsScheduledMonth(int salesOrderID, Project[] projectList, int month)
            {
                int numReports = 0;
                for (int counter = 0; counter < projectList.Length; counter++)
                {
                    if (projectList[counter].SalesOrderID == salesOrderID)
                    {
                        if (Functions.GetMonthNumber(projectList[counter].ReportDueDate) == month)
                        {
                            numReports++;
                        }
                    }
                }
                return numReports;
            }


            public static double AverageCompletions(int salesOrderID, Project[] projectList, string reportDate)
            {
                int totalCompletions = 0;
                int numReports = 0;
                for (int counter = 0; counter < projectList.Length; counter ++)
                {
                    CMM.Project project = projectList[counter];

                    if (project.SalesOrderID == salesOrderID)
                    {
                        if (!string.IsNullOrEmpty(Functions.cmm_date(project.ReportPostedDate)))
                        {
                            if (Functions.cmm_dateDiff(reportDate, Functions.cmm_date(project.ReportPostedDate), "d") >=0)
                            {
                                numReports++;
                                totalCompletions += project.TotalConversions;

                            }
                        }
                    }
                }

                return Functions.cmm_divide(totalCompletions, numReports);

            }

        }
      
        public static Project[] HookSelectorDue(string date)
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;

            
            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-hooksdue-report");
            data.AddParam("@Date", date);
            dt = data.GetData(true, "HookSelectorDue.Load");
            list = new Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.Project();
                list[counter].LoadRecord(row, "HookSelectorDue.Load");
                counter++;
            }

            return list;
        }
        public class MissingTest
        {
            
            public int SalesOrderID = 0;
            public int ProjectID = 0;
            public string SalesOrderName = "";
            public string ProjectType = "";
            public string SalesOrderYear = "";
            public string SalesOrderQuarter = "";
            public string DateReportDue = "";

            public MissingTest() { }

            public static MissingTest[] List()
            {
                string localFunction = "Reports.MissingTest()";

                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MissingTest[] list = null;
                int year = 0;

                //go back one year
                year = CMM.Functions.cmm_cint(CMM.Functions.GetYear(CMM.Functions.Today()));
                year = year - 1;

                
                data.StoredProcedure = "Reports_Process";
                data.AddParam("@Type", "report-missing-connect-test-list");
                data.AddParam("@Year", year);
                dt = data.GetData(true, localFunction);
                list = new MissingTest[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    MissingTest item = new MissingTest();

                    item.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", localFunction));
                    item.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    item.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", localFunction);
                    item.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName", localFunction);
                    item.SalesOrderYear = DatabaseConnect.DataRowField(row, "SalesOrderYear", localFunction);
                    item.SalesOrderQuarter = DatabaseConnect.DataRowField(row, "SalesOrderQuarter", localFunction);
                    item.DateReportDue = DatabaseConnect.DataRowField(row, "ReportDueDate", localFunction);
                    list[counter] = item;
                    counter++;
                }
                return list;

            }



        }
        public class RGSongTracker
        {
            public int CMMSongID = 0;
            public int MediabaseSongID = 0;
             public string GRC = "";
            public string LastTest = "";

            public RGSongTracker() { }

            public static RGSongTracker[] List(int mediabaseFormatID = 0, string testDate = "", int numTests = 0)
            {
                string localFunction = "RGSongTracker.List()";

                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                RGSongTracker[] list = null;
               
                data.StoredProcedure = "RGSongTracker_Process";
                data.AddParam("@Type", "rg-song-tracker-get-data");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                data.AddParam("@TestDate", testDate);
                dt = data.GetData(true, localFunction);
                list = new RGSongTracker[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new RGSongTracker();
                    list[counter].CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", localFunction));
                    list[counter].MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                    list[counter].LastTest = DatabaseConnect.DataRowField(row, "LastTestDate", localFunction);
                    counter++;
                }
                



               list = TagGRC(list, mediabaseFormatID);

                return list;

            }


            public static RGSongTracker[] TagGRC(RGSongTracker[] songList, int mediabaseFormatID)
            {
                SongGenreTempo[] genreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseFormatID);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    RGSongTracker song = songList[songCounter];
                    song.GRC = CMM.Song.GetGRCCode(genreTempoList, song.MediabaseSongID);

                }

                return songList;
            }


            public class Scores
            {
                public int ProjectID = 0;
                public CMM.Project Project = null;
                public int PopScore = 0;
                public bool FilterRecord = false;
                public int QuintileValue = 0;
                 public string TableClass = "";
                 public string ExcelClass = "";
                public Scores()
                {

                }

               
                public static Scores[] GetScores(int cmmSongID, int mediabaseFormatID = 0, string testDate = "", int numTests = 0)
                {
                    string localFunction = "Scores.GetScores()";

                    int counter = 0;
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Scores[] list = null;

                    data.StoredProcedure = "RGSongTracker_Process";
                    data.AddParam("@Type", "rg-song-tracker-get-song-data");
                    data.AddParam("@CMMSongID", cmmSongID);
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                    data.AddParam("@TestDate", testDate);
                    dt = data.GetData(true, localFunction);
                    list = new Scores[dt.Rows.Count];

                    int numRecords = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        numRecords++;
                        list[counter] = new Scores();
                        list[counter].ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));

                        CMM.Test.TestScores[] testScores = Test.TestScores.GetTestScores(list[counter].ProjectID);
                        CMM.Test.TestSongs[] testSongs = Test.TestSongs.GetTestSongs(list[counter].ProjectID);
                        CMM.Test.TestScores.ColorScores(testScores);

                        
                        list[counter].Project = new Project(list[counter].ProjectID);
                        list[counter].PopScore = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PopScore", localFunction));
                        list[counter].FilterRecord = true;

                        //find the score
                        for (int testSongCounter = 0; testSongCounter < testSongs.Length; testSongCounter++)
                        {
                            Test.TestSongs testSong = testSongs[testSongCounter];
                            if (testSong.CMMSongID == cmmSongID)
                            {
                                for (int testScoreCounter = 0; testScoreCounter < testScores.Length; testScoreCounter++)
                                {
                                    Test.TestScores testScore = testScores[testScoreCounter];
                                    if ((Functions.cmm_cint(testScore.POP) == list[counter].PopScore) && (testScore.BreakoutID == 1))
                                    {
                                        list[counter].QuintileValue = testScore.POPQuintileValue;
                                        switch (list[counter].QuintileValue)
                                        {
                                            case 1:
                                                list[counter].TableClass = "quintile-green";
                                                list[counter].ExcelClass = "QUINTILE1";
                                                break;
                                            case 2:
                                                list[counter].TableClass = "quintile-blue";
                                                list[counter].ExcelClass = "QUINTILE2";
                                                break;
                                            case 3:
                                                list[counter].TableClass = "quintile-yellow";
                                                list[counter].ExcelClass = "QUINTILE3";
                                                break;
                                            case 4:
                                                list[counter].TableClass = "quintile-orange";
                                                list[counter].ExcelClass = "QUINTILE4";
                                                break;
                                            case 5:
                                                list[counter].TableClass = "quintile-red";
                                                list[counter].ExcelClass = "QUINTILE5";
                                                break;

                                        }
                                        break;
                                    }
                                }
                                break;

                            }


                        }

                        counter++;

                        if (numRecords >= numTests)
                        {   break;
                        }
                    }


                    Array.Resize(ref list, numRecords);
                   

                    

                    return list;

                }

            }
        }
        
        public class ResearchImplementationDayOfWeek
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 197;
            /*************************************************************************/

            /*************************************************************************/
            public CMM.Station Station = null;
            public CMM.Format Format = null;
            public CMM.Market Market = null;
            /*************************************************************************/

            /*************************************************************************/
            public ResearchImplementationDayOfWeek() { }
            public void LoadRecord(DataRow row)
            {
                string localFunction = "CMM.Reports.ResearchImplementationDayOfWeek.LoadRecord()";

                try
                {

                    this.Station = new Station();
                    this.Station.LoadRecord(row);

                    this.Format = new Format();
                    this.Format.LoadRecord(row);

                    this.Market = new Market();
                    this.Market.LoadRecord(row);                    
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static ResearchImplementationDayOfWeek[] List()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchImplementationDayOfWeek[] list = null;
                string localFunction = "CMM.Reports.ResearchImplementationDayOfWeek.List()";

                data.StoredProcedure = "Reports_ResearchImplentationDate";
                data.AddParam("@Type", "research-implementation-date-report");
                dt = data.GetData(true, localFunction);
                list = new ResearchImplementationDayOfWeek[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResearchImplementationDayOfWeek();
                    list[counter].LoadRecord(row);                   
                    counter++;
                }                
                return list;
            }
            public static CMM.FileDownloadLog ExcelReport()
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Reports.ResearchImplementationDayOfWeek.CriticalMassMediaAppID);

                string fileName = Globals.ClientSaveAsPath() + "0\\";
                string dayOfWeek = "";
                Functions.DirectoryCreate(fileName);

                fileName += cmmApp.CriticalMassMediaAppID + "\\";
                Functions.DirectoryCreate(fileName);

                fileName += "Research_Implementation_Day_Of_Week_" + Functions.DateTimeStamp() + ".xlsx";
                ResearchImplementationDayOfWeek[] reportList = ResearchImplementationDayOfWeek.List();

                /*Setup Excel File*/
                CMM.CMMExcel cmmExcel = new CMMExcel(fileName, false);


                #region
                int worksheetCounter = 0;
                int columnIndex = -1;

                cmmExcel.NewWorkSheet(worksheetCounter, "Stations");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Statio\nID", "ID");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Market", "Market");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station", "Station", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format", "Format", 275);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station\nType", "", 175);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Actual\nImplementation\nDay Of Week", "", 175);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "", "", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nFC\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nCustom\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nLocal\nImplementation\nDay Of Week", "", 150);
                
                int rowIndex = 0; ;
                for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                {
                    ResearchImplementationDayOfWeek record = reportList[recordCounter];
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Station.StationID);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Market.MarketName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Station.StationName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Format.FormatName);

                    columnIndex++;
                    IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(record.Station.IHeartProgrammingTypeID);
                    string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, stationStatusType);

                    //actual DOW
                    columnIndex++;
                    int actualDayOfWeeekID = CMM.ExposureReportWeb.GetImplementationDayOfWeek(record.Station);
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(actualDayOfWeeekID);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);
                    
                    //blank column
                    columnIndex++;

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Station.ResearchImplementationDOW);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekFormatCenter);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekIHeartCustom);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekLocal);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);
                }
                #endregion

                cmmExcel.Save();

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(0);

                downloadLog.CriticalMassMediaAppID = Reports.ResearchImplementationDayOfWeek.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = cmmExcel.SaveFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;

            }
            public static string UploadFile()
            {
                int uploadCount = 0;

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string uploadPath = Globals.TemporaryProcessingPath();
                Functions.DirectoryCreate(uploadPath);
                uploadPath += "Format Center Comparison/";
                Functions.DirectoryCreate(uploadPath);
                string finalFullPath = "";

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        finalFullPath = uploadPath + fileName;
                        if (!string.IsNullOrEmpty(finalFullPath))
                        {
                            Functions.FileRemove(uploadPath + fileName);
                            hpf.SaveAs(finalFullPath);
                            uploadCount++;
                        }

                        break;
                    }
                }

                // RETURN A MESSAGE.
                if (uploadCount > 0)
                {
                    CMM.FileDownloadLog fileDownloadLog = UploadFileProcess(finalFullPath);
                   return CMM.JSON.jsonWrite(true, fileDownloadLog.PersonnelFileDownloadID.ToString());
                }
                else
                {
                   return CMM.JSON.jsonWrite(false, "Upload Failed");
                }
            }
            public static CMM.FileDownloadLog UploadFileProcess(string fullFileName)
            {
                int totalRecords = 0;
                int badRows = 0;

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Reports.ResearchImplementationDayOfWeek.CriticalMassMediaAppID);

                //get a reference to the current list of data
                ResearchImplementationDayOfWeek[] reportList = ResearchImplementationDayOfWeek.List();

                //get a reference to the new report
                string fileName = Globals.ClientSaveAsPath() + "0\\";
                Functions.DirectoryCreate(fileName);

                fileName += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(fileName);


                fileName += "Format_Center_Comparison_Result_" + Functions.DateTimeStamp() + ".xlsx";

                /*Setup Excel File*/
                CMM.CMMExcel cmmResultExcel = new CMMExcel(fileName, false);

              
                int worksheetCounter = 0;
                int columnIndex = -1;
                int resultRowIndex = 0;
                cmmResultExcel.NewWorkSheet(worksheetCounter, "Stations");
                columnIndex++;
                cmmResultExcel.WriteCellDataHeader(columnIndex, "Station ID", "StationID", 125);
                columnIndex++;
                cmmResultExcel.WriteCellDataHeader(columnIndex, "Station", "Station", 125);
                columnIndex++;
                cmmResultExcel.WriteCellDataHeader(columnIndex, "Station\nType", "", 175);
             
                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFileName);
                cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[0];

                //initialize some variables to track the columns numbers
                int stationCallsColumn = -1;
                int formatCenterColumn = -1;

                //get column id's
                for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnCounter++)
                {
                    string columnHeader = cmmExcel.GetCellData(0, columnCounter);

                    if (string.IsNullOrEmpty(columnHeader))
                    {
                        break;
                    }

                    switch (Functions.LowerCase(columnHeader))
                    {
                        case "station":
                        case "stationcalls":
                        case "station calls":
                            stationCallsColumn = columnCounter;
                            break;
                        case "fc, custom, local":
                        case "format center":
                            formatCenterColumn = columnCounter;
                            break;                       
                    }
                }

                //now loop through each row
                for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                {
                    string stationName = "";
                    string formatCenterValue = "";
                    string lowerFormatCenterValue = "";

                    if (stationCallsColumn > -1)
                    {
                        stationName = cmmExcel.GetCellData(rowIndex, stationCallsColumn);
                        if (!string.IsNullOrEmpty(stationName))
                        {
                            totalRecords++;
                            badRows = 0;
                        }
                        else
                        {
                            badRows++;
                        }
                    }

                    if (formatCenterColumn > -1)
                    {
                        formatCenterValue = cmmExcel.GetCellData(rowIndex, formatCenterColumn);
                        lowerFormatCenterValue = Functions.LowerCase(formatCenterValue);
                    }

                    //if we get too many
                    if (badRows > 200)
                    {
                        break;
                    }


                    //let's see if we can find the record in the previous data
                    if (!string.IsNullOrEmpty(stationName))
                    {
                        bool recordFound = false;
                        bool formatCenterValid = false;
                        string stationStatusType = "";
                        bool ingoreRecord = false;
                        CMM.Station findStation = CMM.Station.FindStationExact_V2(stationName);

                        if (findStation.StationID > 0)
                        {
                            if (findStation.HasTAAScore)
                            {
                                recordFound = true;
                                IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(findStation.IHeartProgrammingTypeID);
                                stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                                string lowerStationStatusType = Functions.LowerCase(stationStatusType);
                                if (Functions.cmm_stringExists(lowerFormatCenterValue, lowerStationStatusType))
                                {
                                    formatCenterValid = true;
                                }

                                //if they are some form of custom
                                if (!formatCenterValid)
                                {
                                    if (Functions.cmm_stringExists(lowerFormatCenterValue, "custom"))
                                    {
                                        if (Functions.cmm_stringExists(lowerStationStatusType, "custom"))
                                        {
                                            formatCenterValid = true;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ingoreRecord = true;

                            }                           
                        }
                        

                        columnIndex = -1;
                        if (!ingoreRecord)
                        {
                            if (recordFound)
                            {
                                if (!formatCenterValid)
                                {
                                    resultRowIndex++;

                                    
                                    columnIndex++;
                                    cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, findStation.StationID);
                                    columnIndex++;
                                    cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, stationName);
                                    columnIndex++;
                                    cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, formatCenterValue);
                                }
                            }
                            else
                            {
                                resultRowIndex++;
                                columnIndex++;
                                cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, findStation.StationID);
                                columnIndex++;
                                cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, stationName);
                                columnIndex++;
                                cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, formatCenterValue);
                                columnIndex++;
                                cmmResultExcel.WriteCellData(resultRowIndex, columnIndex, "Station Not Found");
                            }
                        }
                    
                    }
                   

                }

                cmmResultExcel.Save();
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(0);

                downloadLog.CriticalMassMediaAppID = Reports.ResearchImplementationDayOfWeek.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = cmmResultExcel.SaveFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;
            }
            /*************************************************************************/

        }
        public class StationTAAGSelectorReport
        {
            /*************************************************************************/
            public CMM.Station Station = null;
            public CMM.Format Format = null;
            public CMM.Market Market = null;
            public CMM.Owner Owner = null;
            public CMM.CMMGSelectorServerStation CMMGSelectorServerStation = null;
            /*************************************************************************/

            /*************************************************************************/
            public StationTAAGSelectorReport() { }
            public void LoadRecord(DataRow row)
            {
                string localFunction = "CMM.Reports.StationTAAGSelectorReport.LoadRecord()";

                try
                {

                    this.Station = new Station();
                    this.Station.LoadRecord(row);

                    this.Format = new Format();
                    this.Format.LoadRecord(row);

                    this.Market = new Market();
                    this.Market.LoadRecord(row);

                    this.Owner = new Owner();
                    this.Owner.LoadRecord(row);

                    this.CMMGSelectorServerStation = new CMMGSelectorServerStation();
                    this.CMMGSelectorServerStation.LoadRecord(row, localFunction);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static StationTAAGSelectorReport[] List()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationTAAGSelectorReport[] list = null;
                string localFunction = "CMM.Reports.StationTAAGSelectorReport.List()";

                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-taa-station-audit-report-list");
                dt = data.GetData(true, localFunction);
                list = new StationTAAGSelectorReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationTAAGSelectorReport();
                    list[counter].LoadRecord(row);
                    counter++;
                }
                return list;
            }
            public static CMM.FileDownloadLog ExcelReport()
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.Reports.CriticalMassMediaAppID);


                string fileName = Globals.ClientSaveAsPath() + "0\\";
                string dayOfWeek = "";
                Functions.DirectoryCreate(fileName);

                //create folder
                fileName += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(fileName);

                fileName += "GSelector_TAA_Audit_Report_" + Functions.DateTimeStamp() + ".xlsx";
                StationTAAGSelectorReport[] reportList = StationTAAGSelectorReport.List();
                CMM.CMMGSelectorServer[] serverList = CMM.CMMGSelectorServer.List();

                /*Setup Excel File*/
                CMM.CMMExcel cmmExcel = new CMMExcel(fileName, false);


                #region
                int worksheetCounter = 0;
                int columnIndex = -1;

                cmmExcel.NewWorkSheet(worksheetCounter, "Stations");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Market", "Market");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station", "Station", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format", "Format", 275);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station\nType", "", 175);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Calculated\nImplementation\nDay Of Week", "", 175);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "", "", 20);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nFC\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nCustom\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Format\nLocal\nImplementation\nDay Of Week", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "", "", 20);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "GSelector\nServer Name", "", 350);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "GSelector\nIP Address", "", 250);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "GSelector\nDB Name", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "GSelector\nStation Name", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "GSelector\nStation ID", "", 150);

                int rowIndex = 0; ;
                for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                {
                    StationTAAGSelectorReport record = reportList[recordCounter];
                    rowIndex++;
                    columnIndex = 0;

                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Market.MarketName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Station.StationName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Format.FormatName);

                    columnIndex++;
                    //string stationStatusType = CMM.StationStatusTypes.GetStationStatusTypeName(record.Station.IHeartProgrammingTypeID);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, ""); //dion

                    //actual DOW
                    columnIndex++;
                    int actualDayOfWeeekID = CMM.ExposureReportWeb.GetImplementationDayOfWeek(record.Station);
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(actualDayOfWeeekID);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    //blank column
                    columnIndex++;
                    cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "");

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Station.ResearchImplementationDOW);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekFormatCenter);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekIHeartCustom);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);

                    columnIndex++;
                    dayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(record.Format.ExposureImplementationDayOfWeekLocal);
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeek);


                    columnIndex++;
                    cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "");

                    if (record.CMMGSelectorServerStation.GSelectorServerDatabaseID == 0)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "N/A");

                    }
                    else
                    {
                        CMM.CMMGSelectorServer gSelectorServer = CMM.CMMGSelectorServer.Find(serverList, record.CMMGSelectorServerStation.GSelectorServerID);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.CMMGSelectorServerStation.GSelectorServerName);
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, gSelectorServer.GSelectorServerAddress);
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.CMMGSelectorServerStation.GSelectorDatabaseName);
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.CMMGSelectorServerStation.GSelectorStationName);
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.CMMGSelectorServerStation.GSelectorStationID);
                    }
                }
                #endregion

                cmmExcel.Save();

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(0);

                downloadLog.CriticalMassMediaAppID = CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = cmmExcel.SaveFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;

            }
            public static string UploadFile()
            {
                int uploadCount = 0;

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string uploadPath = Globals.TemporaryProcessingPath();
                Functions.DirectoryCreate(uploadPath);
                uploadPath += "Format Center Comparison/";
                Functions.DirectoryCreate(uploadPath);
                string finalFullPath = "";

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        finalFullPath = uploadPath + fileName;
                        if (!string.IsNullOrEmpty(finalFullPath))
                        {
                            Functions.FileRemove(uploadPath + fileName);
                            hpf.SaveAs(finalFullPath);
                            uploadCount++;
                        }

                        break;
                    }
                }

                // RETURN A MESSAGE.
                if (uploadCount > 0)
                {
                    // CMM.FileDownloadLog fileDownloadLog = UploadFileProcess(finalFullPath);
                    //   return CMM.JSON.jsonWrite(true, fileDownloadLog.PersonnelFileDownloadID.ToString());
                    return "";
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Upload Failed");
                }
            }
       
            /*************************************************************************/

        }

        public class IHeartStationCompleteReport
        {

            public static Station[] GetStationList()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Station[] list = null;
                string localFunction = "IHeartStationCompleteReport.GetStationList";

                data.StoredProcedure = "IHeartMediaStationReport_Process";
                data.AddParam("@Type", "iheartmedia-station-roster");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
                    counter++;
                }

                return list;
            }
            public static string CreateReport(int userID)
            {
                int columnIndex = 0;
                int rowIndex = 0;

                //get the station list
                CMM.Station[] stationList = GetStationList();

                //get market list
                CMM.Market[] marketList = CMM.Market.List();
                CMM.IHeartMediaMarket[] iHeartMediaMarketList = CMM.IHeartMediaMarket.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                CMM.MediabaseMarket[] mediabaseMarketList = CMM.MediabaseMarket.List();

                //get format list
                CMM.Format[] formatList = CMM.Format.List();
                CMM.IHeartMediaFormat[] iHeartMediaFormatList = CMM.IHeartMediaFormat.List();
                CMM.NielsenFormat[] nielsenFormatList = CMM.NielsenFormat.List();
                CMM.Mediabase.MediabaseFormat[] mediabaseFormatList = CMM.Mediabase.MediabaseFormat.List();
                CMM.ActOneFormat[] actOneFormatList = CMM.ActOneFormat.List();
                CMM.BIAFormat[] biaFormatList = CMM.BIAFormat.List();
                CMM.TapScanFormat[] tapScanFormatList = CMM.TapScanFormat.List();
                CMM.TritonMarket[] tritonMarketList = CMM.TritonMarket.List();
                CMM.TritonFormat[] tritonFormalList = CMM.TritonFormat.List();

                CMM.Station.StationAlternateName[] alternateStationList = CMM.Station.StationAlternateName.List();
                CMM.StationCompetitor[] completeCompetitorList = CMM.StationCompetitor.CompleteList();
                CMM.CMMGSelectorServerStation[] primaryStationList = CMM.CMMGSelectorServerStation.ListOfPrimaryDatabases();
                CMM.NielsenPPMDiaryType[] diaryTypeList = CMM.NielsenPPMDiaryType.List();



                string fileName = "iheartmedia-station-report.xlsx";
                string fullPath = Globals.TemporaryProcessingPath() + fileName;

                //create the reference to the file
                Functions.FileRemove(fullPath);
                CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false,2);
                excelFile.FreezePane(0,1);
                excelFile.SetZoom(90);

                try
                {

                    //creat new sheet
                    #region
                    excelFile.NewWorkSheet(0, "Station List");
                    #endregion


                    /**************************/
                    /*  CREATE THE HEADER ROW */
                    /**************************/
                    #region
                    columnIndex = -1;

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nStation ID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nStation", "station");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Freq", "freq");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Slogan", "slogan",300);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Branding", "branding",300);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "BIN");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Has\nTAA");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Status\nType", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Implementation\nDOW", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Alternate\nNames", "", 200);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 1");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 2");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 3");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);
                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nStationID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "",10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Triton\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Triton\nForamt", "format");


                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "",10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nStationID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMkt Code", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket\nRank", "number");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket\nPPM Type", "", 150);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMetro 12+", "number",100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nBlack 12+", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nBlack 12+\n% Metro", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nHisp 12+", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nHisp 12+\n% Metro", "number", 100);


                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "",10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Mediabase\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Mediabase\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Act One\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "BIA\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "TapScan\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "EVPP", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "SVPP", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Brand\nManager", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Program\nDirector", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Format\nCenter\nCurator", "name");
                    
                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Show\nTalent\nTracker", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nDB Name", "", 140);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nServer Name", "", 350);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nStation Name", "", 125);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nStation ID", "id");
                    #endregion

                    /***********************************/
                    /*  now loop through all stations  */
                    /***********************************/
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        CMM.Station station = stationList[stationCounter];

                        CMM.Market market = CMM.Market.Find(marketList, station.MarketID);
                        CMM.IHeartMediaMarket iheartMediaMarket = CMM.IHeartMediaMarket.Find(iHeartMediaMarketList, station.IHeartMediaMarketID);
                        
                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, market.NielsenMarketID);

                        CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(station.MediabaseStationID);

                        CMM.MediabaseMarket mediabaseMarket = CMM.MediabaseMarket.Find(mediabaseMarketList, mediabaseStation.MediabaseMarketID);
                        CMM.Mediabase.MediabaseFormat mediabaseFormat = CMM.Mediabase.MediabaseFormat.FindByID(mediabaseFormatList, mediabaseStation.MediabaseFormatID);

                        CMM.Format cmmFormat = CMM.Format.Find(formatList, station.FormatID);
                        CMM.IHeartMediaFormat iHeartMediaFormat = CMM.IHeartMediaFormat.Find(iHeartMediaFormatList, station.IHeartMediaFormatID);
                        CMM.NielsenFormat nielsenFormat = new NielsenFormat(); //dion CMM.NielsenFormat.Find(nielsenFormatList, station.NielsenFormatID);
                        CMM.ActOneFormat actOneFormat = CMM.ActOneFormat.Find(actOneFormatList, station.ActOneFormatID);
                        CMM.BIAFormat bIAFormat = CMM.BIAFormat.Find(biaFormatList, station.BIAFormatID);
                        CMM.TapScanFormat tapScanFormat = CMM.TapScanFormat.Find(tapScanFormatList, station.TapScanFormatID);
                        CMM.TritonMarket tritonMarket = CMM.TritonMarket.Find(tritonMarketList, station.TritonMarketID);
                        CMM.TritonFormat tritonFormat = CMM.TritonFormat.Find(tritonFormalList, station.TritonFormatID);

                        IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(station.IHeartProgrammingTypeID);
                        string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                        string alternateNameList = CMM.Station.StationAlternateName.WriteAlternateNameList(alternateStationList, station.StationID);

                        int actualDayOfWeeekID = station.GetImplementationDayOfWeek(cmmFormat);
                        string implementationDayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(actualDayOfWeeekID);

                        CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.GetCompetitorStationListByStation(completeCompetitorList, station.StationID);

                        CMM.Station competitorStation1 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_PRIMARY);
                        CMM.Station competitorStation2 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_SECONDARY);
                        CMM.Station competitorStation3 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_RELEVANT);

                        string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                        string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "SVPP");
                        string programDirector = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director");
                        string brandManager = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Brand Manager");

                        CMM.CMMGSelectorServerStation selectorServerStation = new CMM.CMMGSelectorServerStation(station.GSelectorServerDatabaseID);
                        CMM.NielsenPPMDiaryType nielsenPPMDiaryType = CMM.NielsenPPMDiaryType.Find(diaryTypeList, nielsenMarket.NielsenPPMDiaryTypeID);

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationID, "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationName, "station");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Freq", "freq");
                        excelFile.WriteCellData(rowIndex, columnIndex, station.Frequency, "freq");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.Slogan, "slogan");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationBranding, "branding");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(station.BINAffiliate), "bool");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(station.HasTAAScore), "bool");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationStatusType, "status-type");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, implementationDayOfWeek,"dayofweek");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, alternateNameList);

                        //competitor 1
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation1.StationName, "station");

                        //competitor 2
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation2.StationName, "station");

                        //competitor 3
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation3.StationName, "station");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, market.MarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);


                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.iHeartMediaStationID, "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, iheartMediaMarket.IHeartMediaMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, iHeartMediaFormat.IHeartMediaFormatName, "format");

                        //triton data
                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tritonMarket.TritonMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tritonFormat.TritonFormatName, "market");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        //Nielsen Data
                        #region
                        //nielsen StationiD
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, "N/A", "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketCode,"market-code");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketRank, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenPPMDiaryType.NielsenPPMDiaryTypeName, "diary-type");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenFormat.NielsenFormatName, "format");

                        columnIndex++;
                      //  excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Metro12PlusPopulation, "number-comma");

                        columnIndex++;
                      //  excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Black12PlusPopulation, "number-comma");

                        columnIndex++;
                        //excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Black12PlusPercentOfMetro, "percentage-one-decimal");

                        columnIndex++;
                       // excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Hispanic12PlusPopulation, "number-comma");

                        columnIndex++;
                       // excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Hispanic12PlusPercentOfMetro, "percentage-one-decimal");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);
                        #endregion

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, mediabaseMarket.MediabaseMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, mediabaseFormat.MediabaseFormatName, "format");


                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, actOneFormat.ActOneFormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, bIAFormat.WriteFullName(), "format");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tapScanFormat.TapScanFormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        //evpp
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationEVPP, "personal");

                        //svpp
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationSVPP, "personal");

                        //brand manager
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, brandManager, "personal");

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, programDirector, "personal");

                        //format center curator
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.FormatCenterCurator, "personal");


                        //Show tracker
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.ShowTalentTracker, "personal");


                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex,"","",15);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorDatabaseName);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorServerName);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorStationName);

                        //program director
                        columnIndex++;
                        if (selectorServerStation.GSelectorStationID == 0)
                        {
                            excelFile.WriteCellData(rowIndex, columnIndex, "");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorStationID);
                        }
                    }

                    //save the file
                    excelFile.Save();
                    

                }
                catch (Exception ex)
                {
                    Log log = new Log("iHeartStationCompleteReport.Excel", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, ex.Message);
                }


                //Send Email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 202);
                Personnel personnel = new CMM.Personnel(userID);
                email.To = personnel.Email;
                email.From = "help@criticalmassmedia.com";
                email.AttachmentLocation = fullPath;
                email.Send();
                #endregion

                return "";
            }
        }


        public class ConnectPersonnelActivityReport
        {
            //get list of all personnel
            //include last activity



            public static Station[] GetStationList()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Station[] list = null;
                string localFunction = "IHeartStationCompleteReport.GetStationList";

                data.StoredProcedure = "IHeartMediaStationReport_Process";
                data.AddParam("@Type", "iheartmedia-station-roster");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
                    counter++;
                }

                return list;
            }
            public static string CreateReport(int userID)
            {
                int columnIndex = 0;
                int rowIndex = 0;

                //get the station list
                CMM.Station[] stationList = GetStationList();

                //get market list
                CMM.Market[] marketList = CMM.Market.List();
                CMM.IHeartMediaMarket[] iHeartMediaMarketList = CMM.IHeartMediaMarket.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                CMM.MediabaseMarket[] mediabaseMarketList = CMM.MediabaseMarket.List();

                //get format list
                CMM.Format[] formatList = CMM.Format.List();
                CMM.IHeartMediaFormat[] iHeartMediaFormatList = CMM.IHeartMediaFormat.List();
                CMM.NielsenFormat[] nielsenFormatList = CMM.NielsenFormat.List();
                CMM.Mediabase.MediabaseFormat[] mediabaseFormatList = CMM.Mediabase.MediabaseFormat.List();
                CMM.ActOneFormat[] actOneFormatList = CMM.ActOneFormat.List();
                CMM.BIAFormat[] biaFormatList = CMM.BIAFormat.List();
                CMM.TapScanFormat[] tapScanFormatList = CMM.TapScanFormat.List();
                CMM.TritonMarket[] tritonMarketList = CMM.TritonMarket.List();
                CMM.TritonFormat[] tritonFormalList = CMM.TritonFormat.List();

                CMM.Station.StationAlternateName[] alternateStationList = CMM.Station.StationAlternateName.List();
                CMM.StationCompetitor[] completeCompetitorList = CMM.StationCompetitor.CompleteList();
                CMM.CMMGSelectorServerStation[] primaryStationList = CMM.CMMGSelectorServerStation.ListOfPrimaryDatabases();
                CMM.NielsenPPMDiaryType[] diaryTypeList = CMM.NielsenPPMDiaryType.List();



                string fileName = "iheartmedia-station-report.xlsx";
                string fullPath = Globals.TemporaryProcessingPath() + fileName;

                //create the reference to the file
                Functions.FileRemove(fullPath);
                CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false, 2);
                excelFile.FreezePane(0, 1);
                excelFile.SetZoom(90);

                try
                {

                    //creat new sheet
                    #region
                    excelFile.NewWorkSheet(0, "Station List");
                    #endregion


                    /**************************/
                    /*  CREATE THE HEADER ROW */
                    /**************************/
                    #region
                    columnIndex = -1;

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nStation ID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nStation", "station");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Freq", "freq");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Slogan", "slogan", 300);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Branding", "branding", 300);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "BIN");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Has\nTAA");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Status\nType", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Implementation\nDOW", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Alternate\nNames", "", 200);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 1");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 2");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Competitor 3");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);
                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "CMM\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nStationID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "iHM\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Triton\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Triton\nForamt", "format");


                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nStationID", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMkt Code", "id");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket\nRank", "number");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMarket\nPPM Type", "", 150);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nMetro 12+", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nBlack 12+", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nBlack 12+\n% Metro", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nHisp 12+", "number", 100);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Nielsen\nHisp 12+\n% Metro", "number", 100);


                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "", 10);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Mediabase\nMarket", "market");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Mediabase\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Act One\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "BIA\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "TapScan\nFormat", "format");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "EVPP", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "SVPP", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Brand\nManager", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Program\nDirector", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Format\nCenter\nCurator", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "Show\nTalent\nTracker", "name");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "", "");

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nDB Name", "", 140);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nServer Name", "", 350);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nStation Name", "", 125);

                    columnIndex++;
                    excelFile.WriteCellDataHeader(columnIndex, "GSelector\nStation ID", "id");
                    #endregion

                    /***********************************/
                    /*  now loop through all stations  */
                    /***********************************/
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        CMM.Station station = stationList[stationCounter];

                        CMM.Market market = CMM.Market.Find(marketList, station.MarketID);
                        CMM.IHeartMediaMarket iheartMediaMarket = CMM.IHeartMediaMarket.Find(iHeartMediaMarketList, station.IHeartMediaMarketID);

                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, market.NielsenMarketID);

                        CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(station.MediabaseStationID);

                        CMM.MediabaseMarket mediabaseMarket = CMM.MediabaseMarket.Find(mediabaseMarketList, mediabaseStation.MediabaseMarketID);
                        CMM.Mediabase.MediabaseFormat mediabaseFormat = CMM.Mediabase.MediabaseFormat.FindByID(mediabaseFormatList, mediabaseStation.MediabaseFormatID);

                        CMM.Format cmmFormat = CMM.Format.Find(formatList, station.FormatID);
                        CMM.IHeartMediaFormat iHeartMediaFormat = CMM.IHeartMediaFormat.Find(iHeartMediaFormatList, station.IHeartMediaFormatID);
                        CMM.NielsenFormat nielsenFormat = new NielsenFormat(); //dion CMM.NielsenFormat.Find(nielsenFormatList, station.NielsenFormatID);
                        CMM.ActOneFormat actOneFormat = CMM.ActOneFormat.Find(actOneFormatList, station.ActOneFormatID);
                        CMM.BIAFormat bIAFormat = CMM.BIAFormat.Find(biaFormatList, station.BIAFormatID);
                        CMM.TapScanFormat tapScanFormat = CMM.TapScanFormat.Find(tapScanFormatList, station.TapScanFormatID);
                        CMM.TritonMarket tritonMarket = CMM.TritonMarket.Find(tritonMarketList, station.TritonMarketID);
                        CMM.TritonFormat tritonFormat = CMM.TritonFormat.Find(tritonFormalList, station.TritonFormatID);

                        IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(station.IHeartProgrammingTypeID);
                        string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                        string alternateNameList = CMM.Station.StationAlternateName.WriteAlternateNameList(alternateStationList, station.StationID);

                        int actualDayOfWeeekID = station.GetImplementationDayOfWeek(cmmFormat);
                        string implementationDayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(actualDayOfWeeekID);

                        CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.GetCompetitorStationListByStation(completeCompetitorList, station.StationID);

                        CMM.Station competitorStation1 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_PRIMARY);
                        CMM.Station competitorStation2 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_SECONDARY);
                        CMM.Station competitorStation3 = CMM.StationCompetitor.GetCompetitorStation(stationCompetitorList, CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_RELEVANT);

                        string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                        string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "SVPP");
                        string programDirector = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director");
                        string brandManager = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Brand Manager");

                        CMM.CMMGSelectorServerStation selectorServerStation = new CMM.CMMGSelectorServerStation(station.GSelectorServerDatabaseID);
                        CMM.NielsenPPMDiaryType nielsenPPMDiaryType = CMM.NielsenPPMDiaryType.Find(diaryTypeList, nielsenMarket.NielsenPPMDiaryTypeID);

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationID, "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationName, "station");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(columnIndex, "Freq", "freq");
                        excelFile.WriteCellData(rowIndex, columnIndex, station.Frequency, "freq");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.Slogan, "slogan");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.StationBranding, "branding");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(station.BINAffiliate), "bool");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(station.HasTAAScore), "bool");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationStatusType, "status-type");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, implementationDayOfWeek, "dayofweek");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, alternateNameList);

                        //competitor 1
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation1.StationName, "station");

                        //competitor 2
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation2.StationName, "station");

                        //competitor 3
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, competitorStation3.StationName, "station");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, market.MarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);


                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.iHeartMediaStationID, "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, iheartMediaMarket.IHeartMediaMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, iHeartMediaFormat.IHeartMediaFormatName, "format");

                        //triton data
                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tritonMarket.TritonMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tritonFormat.TritonFormatName, "market");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        //Nielsen Data
                        #region
                        //nielsen StationiD
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, "N/A", "id");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketCode, "market-code");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.NielsenMarketRank, "number");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenPPMDiaryType.NielsenPPMDiaryTypeName, "diary-type");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, nielsenFormat.NielsenFormatName, "format");

                        columnIndex++;
                        //  excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Metro12PlusPopulation, "number-comma");

                        columnIndex++;
                        //  excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Black12PlusPopulation, "number-comma");

                        columnIndex++;
                        //excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Black12PlusPercentOfMetro, "percentage-one-decimal");

                        columnIndex++;
                        // excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Hispanic12PlusPopulation, "number-comma");

                        columnIndex++;
                        // excelFile.WriteCellData(rowIndex, columnIndex, nielsenMarket.Hispanic12PlusPercentOfMetro, "percentage-one-decimal");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);
                        #endregion

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, mediabaseMarket.MediabaseMarketName, "market");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, mediabaseFormat.MediabaseFormatName, "format");


                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, actOneFormat.ActOneFormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, bIAFormat.WriteFullName(), "format");

                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, tapScanFormat.TapScanFormatName, "format");

                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        //evpp
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationEVPP, "personal");

                        //svpp
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, stationSVPP, "personal");

                        //brand manager
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, brandManager, "personal");

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, programDirector, "personal");

                        //format center curator
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.FormatCenterCurator, "personal");


                        //Show tracker
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, station.ShowTalentTracker, "personal");


                        columnIndex++;
                        excelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 15);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorDatabaseName);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorServerName);

                        //program director
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorStationName);

                        //program director
                        columnIndex++;
                        if (selectorServerStation.GSelectorStationID == 0)
                        {
                            excelFile.WriteCellData(rowIndex, columnIndex, "");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnIndex, selectorServerStation.GSelectorStationID);
                        }
                    }

                    //save the file
                    excelFile.Save();


                }
                catch (Exception ex)
                {
                    Log log = new Log("iHeartStationCompleteReport.Excel", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, ex.Message);
                }


                //Send Email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 202);
                Personnel personnel = new CMM.Personnel(userID);
                email.To = personnel.Email;
                email.From = "help@criticalmassmedia.com";
                email.AttachmentLocation = fullPath;
                email.Send();
                #endregion

                return "";
            }
        }
    }
}
