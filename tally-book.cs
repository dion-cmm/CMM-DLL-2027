

using GrapeCity.Documents.DX.Direct3D11;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.IO;
using System.Xml;
using static CMM.TallyBookData.Schema;
using static CMM.TallyEstimate;
using static CMM.TallyPPMWeeklyReports.Schema;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;

namespace CMM
{
    public class TallyBook
    {
        /*************************************************************************/
        /*   TABLE SETTINGS
        /*************************************************************************/
        #region
        /*************************************************************************/
        public const int MasterTableID = 457;
        /*************************************************************************/

        public int TallyBookID = 0;
        public string ReportingDataSetID = "";
        public string MarketCode = "";
        public string MarketName = "";
        public int NielsenMarketID = 0;

        public string ReportPeriodEndDate = "";
        public string ReportPeriodName = "";
        public string SurveyCode = "";
        public string SurveyName = "";
        public bool FileProcessed = false;
        public string FileProcessedDate = "";
        public string ReportPeriodStartDate = "";
        public bool ServerFileExists = false;

        public int Year = 0;
        public int Month = 0;
        public string DateAdded = "";
        public string DateRemoved = "";
        public bool DataExpanded = false; //6.3.24
        public bool DataExpandedProcessing = false; //6/3/24
        public string ExtractProcess = ""; //7.13.24
        public int NielsenCalendarID = 0; //11.3.25
        public bool ExpandData = false; //3.18.26

        // dion_delete  public string Filename = "";
        //public int DaysInReportPeriod = 0;
        // public int SmallMarket = 0;
        //dion_delete     public int CMMMarketID = 0;
        //dion_delete - pull from month year public int TallyQuarterID = 0;
        //    public bool Qualitive = false;
        //        public string DaoCode = "";
        //      public string FullySurveyName = "";
        //        public string ServiceCode = "";
       // public int TallyMonthYearID = 0;

        /*************************************************************************/
        public bool ValidRecord = false;

        //this is for the Report Pull
        public TallyEstimate EstimateData = null;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        /*************************************************************************/
        /*   LOAD SETTINGS
        /*************************************************************************/
        #region
        public TallyBook(int tallyBookID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyBook(int)";

            try
            {
                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-information");
                data.AddParam("@TallyBookID", tallyBookID);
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
                log.AddNote("tallyBookID", tallyBookID);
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
        public TallyBook(int nielsenMarketID, int month, int year)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyBook(int)";

            try
            {
                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-by-month-year-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@Month", month);
                data.AddParam("@Year", year);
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
        public TallyBook()
        {

        }


        public static TallyBook FindBookByFileName(string tallyFileName)
        {
            int nielsenMarketID = 0;
            int month = 0;
            int year = 0;
            
            //lowercase everything, so it's easier to parse
            string parseFileName = Functions.LowerCase(tallyFileName);

            //remove the zip name
            parseFileName = Functions.cmm_replace(parseFileName, ".zip", "");

            //remove the file type
            parseFileName = Functions.cmm_replace(parseFileName, "ppm", "");
            parseFileName = Functions.cmm_replace(parseFileName, "dmc", "");
            parseFileName = Functions.cmm_replace(parseFileName, "dry", "");


            //get the market ID, and remove it from the parse name
            string tempMarket = Functions.cmm_left(parseFileName, 4);
            string nielsenMarketCode = Functions.cmm_right(tempMarket, 3);

            CMM.NielsenMarket[] nielsenMarketList = NielsenMarket.List();
            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, nielsenMarketCode.ToString());

            //parse out the Month/Year
            string monthYearCombo = Functions.cmm_right(parseFileName, 6);
            year = Functions.cmm_cint(Functions.cmm_right(monthYearCombo, 4));
            month = Functions.cmm_cint(Functions.cmm_left(monthYearCombo, 2));

            switch (month)
            {
                case 13:                    
                    month = 3;
                    break;
                case 14:
                    month = 6;
                    break;
                case 15:
                    month = 9;
                    break;
                case 16:
                    month = 12;
                    break;
                case 23:
                    month = 13; //HOLIDAY
                    break;

            }
            //find the book based on Market, Month, Year
            CMM.TallyBook tallyBook = new TallyBook(nielsenMarket.NielsenMarketID, month, year);

            
            //return the book
            return tallyBook;


        }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyBookFile.LoadRecord(" + function + ")";

            try
            {
                this.TallyBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookID", localFunction));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.ReportingDataSetID = DatabaseConnect.DataRowField(row, "ReportingDataSetID", localFunction);
                this.MarketCode = DatabaseConnect.DataRowField(row, "MarketCode", localFunction);
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", localFunction);
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));

                this.ReportPeriodEndDate = DatabaseConnect.DataRowField(row, "ReportPeriodEndDate", localFunction);
                this.ReportPeriodName = DatabaseConnect.DataRowField(row, "ReportPeriodName", localFunction);
                this.SurveyCode = DatabaseConnect.DataRowField(row, "SurveyCode", localFunction);
                this.SurveyName = DatabaseConnect.DataRowField(row, "SurveyName", localFunction);
                this.FileProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FileProcessed", localFunction));
                this.ReportPeriodStartDate = DatabaseConnect.DataRowField(row, "ReportPeriodStartDate", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.DataExpanded = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DataExpanded", localFunction));
                this.DataExpandedProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DataExpandedProcessing", localFunction));
                this.ExtractProcess = DatabaseConnect.DataRowField(row, "ExtractProcess", localFunction);
                this.ExpandData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExpandData", localFunction));
                this.ServerFileExists = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ServerFileExists", localFunction));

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

        /*************************************************************************/
        /*   ACTIONS
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyBook.MasterTableID, fieldName, this.TallyBookID, fieldValue, trackChanges);
        }
        public static string Update(int tallyBookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyBook tallyBookFile = new TallyBook(tallyBookID);
            tallyBookFile.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyBookID)
        {
            TallyBook tallyBook = new TallyBook(tallyBookID);
            return tallyBook.Remove();
        }
        public string Remove()
        {
            if (this.TallyBookID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this book");
            }

            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public string Add()
        {
            string localFunction = "TallyBookFile.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-add");
                data.AddParam("@ReportingDataSetID", this.ReportingDataSetID);
                this.TallyBookID = data.NewID(true);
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

            if (this.TallyBookID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyBookID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }


        #endregion

        /*************************************************************************/
        /*   AUDIT
        /*************************************************************************/
        #region
        public static void AuditServerFiles()
        {
            /*************************************************************************/
            /*  UnTag All The Files
            /*************************************************************************/
            AuditTagBooksAsServerFileDoesntExist();

            /*************************************************************************/
            /*  Process the files on the server and return a list of bad files
            /*************************************************************************/
            string badFileList = AuditCheckServerFiles();

            /*************************************************************************/
            /*  Get List of Bad TallyBooks in SQL Server
            /*************************************************************************/
            CMM.TallyBook[] badTallBookList = AuditGetListOfInvalidTallyBooks();

        }
        public static void AuditTagBooksAsServerFileDoesntExist()
        {
            string localFunction = "TallyBookFile.AuditTagBooksAsServerFileDoesntExist()";
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-tag-server-doesnt-exists");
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
        public static string AuditCheckServerFiles()
        {
            /*************************************************************************/
            /*  variable to track bad files
            /*************************************************************************/
            string badFileList = "";

            /*************************************************************************/
            /*  Get The Server location and list of the files
            /*************************************************************************/
            string tallyServerFolder = CMM.Tally.TallyServerDataFileFolder();
            string[] fileList = Directory.GetFiles(tallyServerFolder);

            /*************************************************************************/
            /*  Loop Through all the files
            /*************************************************************************/
            for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
            {
                /*************************************************************************/
                /*  Get File Name
                /*************************************************************************/
                string fileName = fileList[fileCounter];
                FileInfo fileInfo = new FileInfo(fileName);

                /*************************************************************************/
                /*  Try and find the book, and if it exists, tag as it exists
                /*************************************************************************/
                CMM.TallyBook tallyBook = CMM.TallyBook.FindBookByFileName(fileInfo.Name);
                if (tallyBook.TallyBookID == 0)
                {
                    badFileList += fileInfo.Name + "<br>";
                }
                else
                {
                    tallyBook.Update("ServerFileExists", 1);
                }
            }

            /*************************************************************************/
            /*  Return the list
            /*************************************************************************/
            return badFileList;
        }
        public static TallyBook[] AuditGetListOfInvalidTallyBooks()
        {
            
            string localFunction = "TallyBookFile.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBook[] list = null;

            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-non-server-file-list");
                dt = data.GetData(true, localFunction);
                list = new TallyBook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBook();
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
        #endregion
        //***************************************************************
        //***************************************************************

        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.TallyBook.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TallyBookID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        #region
        public static TallyBook[] List()
        {
            string localFunction = "TallyBookFile.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBook[] list = null;

            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-list");
                dt = data.GetData(true, localFunction);
                list = new TallyBook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBook();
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

        public static NielsenCalendar[] ListOfCalendarsByMarket(int nielsenMarketID)
        {
            string localFunction = "TallyBook.ListOfCalendarsByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenCalendar[] list = null;

            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-nielsen-calendar-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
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
        public static TallyBook[] SetValidStatus(CMM.TallyBook[] tallyBookList, bool validStatus)
        {
            for (int counter = 0; counter < tallyBookList.Length; counter++)
            {
                CMM.TallyBook tallyBook = tallyBookList[counter];
                tallyBook.ValidRecord = validStatus;
            }

            return tallyBookList;
        }

        public static TallyBook[] ListByMonthYear(int tallyMonthYearID)
        {
            string localFunction = "TallyBookFile.ListByMonthYear()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBook[] list = null;

            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-list-by-month-year");
                data.AddParam("@TallyMonthYearID", tallyMonthYearID);
                dt = data.GetData(true, localFunction);
                list = new TallyBook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBook();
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
        public CMM.Tally.BookData FindDataSet(Tally.BookData[] bookDataList)
        {
            Tally.BookData findBookData = null;

            for (int counter = 0; counter < bookDataList.Length; counter++)
            {
                Tally.BookData bookData = bookDataList[counter];

                if ((bookData.id == this.ReportingDataSetID))
                {
                    return bookData;
                }
            }

            return findBookData;
        }
        public void ProcessDataSet(Tally.BookData bookData, Tally.WebService webService, CMM.NielsenMarket[] nielsenMarketList)
        {

            //if we don't have anything
            if (bookData == null)
            {
                return;
            }

            //update the record
            this.Update("MarketName", bookData.marketName);
            this.Update("ReportPeriodEndDate", bookData.reportPeriodEndDate);
            this.Update("ReportPeriodName", bookData.reportPeriodName);
            this.Update("ReportPeriodStartDate", bookData.reportPeriodStartDate);
            this.Update("SurveyCode", bookData.surveyCode);
            this.Update("MarketCode", bookData.marketCode);

            //find Tally Market
            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, bookData.marketCode);
            this.Update("NielsenMarketID", nielsenMarket.NielsenMarketID);

            //turn of the weekly check since it's a full book
            nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessed", true);


            string fullSurveyName = bookData.fullSurveyName;
            string[] fullySurveyNameArray = Functions.Split(fullSurveyName, " ");

            bool isError = false;
            string monthName = "";
            int year = 0;
            switch (Functions.LowerCase(bookData.ServiceCode))
            {
                case "ppm":
                    if (fullySurveyNameArray.Length == 2)
                    {
                        monthName = Functions.cmm_cstr(fullySurveyNameArray[0]);
                        year = Functions.cmm_cint(fullySurveyNameArray[1]);
                    }
                    else
                    {
                        isError = true;
                    }
                    break;
                case "radio":
                    isError = true;
                    int phaseNumber = 0;
                    string surveyName = bookData.surveyName;
                    switch (surveyName.Length)
                    {
                        case 6: //SP23P1, SU23P1
                            monthName = Functions.cmm_left(surveyName, 2);
                            surveyName = Functions.cmm_replace(surveyName, monthName, "");

                            year = Functions.cmm_cint(Functions.cmm_left(surveyName, 2));
                            year = 2000 + year;

                            phaseNumber = Functions.cmm_cint(Functions.cmm_right(surveyName, 1));
                            isError = false;

                            break;
                        case 4: //SP23, WI23, FA23 SU23
                            monthName = Functions.cmm_left(surveyName, 2);
                            year = Functions.cmm_cint(Functions.cmm_right(surveyName, 2));
                            year = 2000 + year;
                            isError = false;
                            break;
                    }


                    switch (monthName)
                    {
                        case "Fall":
                        case "FA":
                            switch (phaseNumber)
                            {
                                case 1:
                                    monthName = "October";
                                    break;
                                case 2:
                                    monthName = "November";
                                    break;
                                default:
                                    monthName = "December";
                                    break;
                            }
                            break;
                        case "Winter":
                        case "WI":
                            switch (phaseNumber)
                            {
                                case 1:
                                    monthName = "Jan";
                                    break;
                                case 2:
                                    monthName = "Feb";
                                    break;
                                default:
                                    monthName = "Mar";
                                    break;
                            }
                            break;
                        case "Spring":
                        case "SP":
                            switch (phaseNumber)
                            {
                                case 1:
                                    monthName = "Apr";
                                    break;
                                case 2:
                                    monthName = "May";
                                    break;
                                default:
                                    monthName = "Jun";
                                    break;
                            }
                            break;
                        case "Summer":
                        case "SU":
                            switch (phaseNumber)
                            {
                                case 1:
                                    monthName = "Jul";
                                    break;
                                case 2:
                                    monthName = "Aug";
                                    break;
                                default:
                                    monthName = "Sep";
                                    break;
                            }
                            break;
                    }

                    break;
                default:
                    isError = true;
                    //error
                    break;

            }

            if (isError)
            {
                return;
            }

            int monthNumber = Functions.GetMonthNumber(monthName);
            this.Update("Month", monthNumber);
            this.Update("Year", year);

            //get the full book calendar - 11.3.25
            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber, 99);
            this.Update("NielsenCalendarID", nielsenCalendar.NielsenCalendarID);

           
            //mark it as processed
            this.Update("FileProcessed", 1);
            this.Update("FileProcessedDate", "getdate()");
        }

        #endregion

        /**********************************************************************************/
        /**                            EXTRACT DATA */
        /**********************************************************************************/

      
        public class ExtractData
        {
            public static bool BeginProcess(TallyBook tallyBook)
            {
                /**********************************************************************************/
                //2.7.26
                //This will extract the data from the book 4 (if it doesn't already exists) and the full book (week 99)
                //it will remove Week 1-4 data from previous boooks
                //it will only extra DayParts, DaySpan, and Estimates from the Filter on the Admin sit on Connect
                /**********************************************************************************/

                /**********************************************************************************/
                //initialize some variables
                /**********************************************************************************/
                bool processValid = true;
                int totalGroups = 0;
                string expandedDefinitionList = "";
                int currentGroup = 0;

                /**********************************************************************************/
                //Get the Market of the Book
                /**********************************************************************************/
                CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(tallyBook.NielsenMarketID);

                /**********************************************************************************/
                //Let's see if we even want to do this file because of the market
                //8.8.26
                /**********************************************************************************/
                #region
                if (!nielsenMarket.iHeartTrendsReportAllowBuild)
                {
                    nielsenMarket.Update("TallyDataExtracted", true);
                    tallyBook.Update("ExpandData", false);

                    processValid = true;
                    return processValid;
                }
                #endregion

                /**********************************************************************************/
                //creat reference to Tally Server
                /**********************************************************************************/
                Tally.WebService webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);

                /**********************************************************************************/
                //let's unload any data sets, that might be running
                /**********************************************************************************/
                CMM.Tally.DION_UnloadDataSets(webService);

                /**********************************************************************************/
                //get calendars
                /**********************************************************************************/
                CMM.NielsenCalendar tallyBookCalendar = new CMM.NielsenCalendar(tallyBook.NielsenCalendarID);
                CMM.NielsenCalendar fullBookCalendar = CMM.NielsenCalendar.GetLastFullBookNielsenCalendar();
                CMM.NielsenCalendar week4Calendar = new CMM.NielsenCalendar(fullBookCalendar.BookYear, fullBookCalendar.BookMonth, 4);

                /**********************************************************************************/
                //Remove any Current data
                /**********************************************************************************/
                CMM.TallyBookData.RemoveDataMarketCalendar(nielsenMarket.NielsenMarketID, tallyBook.NielsenCalendarID);

                /**********************************************************************************/
                //if this TallyBook matches thes the current full calendar, then we want to remove 
                //historical data
                /**********************************************************************************/
                if ((tallyBook.Month == fullBookCalendar.BookMonth) && (tallyBook.Year == fullBookCalendar.BookYear))
                {
                   CMM.TallyBookData.RemoveHistoricalData(nielsenMarket, fullBookCalendar);
                }

                /**********************************************************************************/
                //get a list of demos
                /**********************************************************************************/
                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.TallyDemoList();
                demoList = Array.FindAll(demoList, x => x.SaveWeeklyData == true);

                /**********************************************************************************/
                //get a list of dayparts
                /**********************************************************************************/
                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.SaveWeeklyData == true);
                dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == false);

                /**********************************************************************************/
                //get a list of estimates
                /**********************************************************************************/
                CMM.TallyEstimateDefinition[] estimateDefintionList = CMM.TallyEstimateDefinition.List();
                estimateDefintionList = Array.FindAll(estimateDefintionList, x => x.SaveWeeklyData == true);
                estimateDefintionList = Array.FindAll(estimateDefintionList, x => x.TallyEstimateDefinitionID != 68); //Get rid of PUMM %

                /**********************************************************************************/
                //if it's not PPM, then we want to only process estimates that are DIARY only
                /**********************************************************************************/
                if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                {
                    estimateDefintionList = Array.FindAll(estimateDefintionList, x => x.Diary == true);
                }
               
                /**********************************************************************************/
                //expand the definition list, since we can process multiple definitions at a time
                /**********************************************************************************/
                for (int definitionCounter = 0; definitionCounter < estimateDefintionList.Length; definitionCounter++)
                {
                    CMM.TallyEstimateDefinition estimateDefinition = estimateDefintionList[definitionCounter];

                    if (!string.IsNullOrEmpty(expandedDefinitionList))
                    {
                        expandedDefinitionList += ",";
                    }

                    expandedDefinitionList += estimateDefinition.EstimateDefinitionCode;

                }

                /**********************************************************************************/
                //check to see if we have week 4 data
                //demo 10 - Adults 12+
                //daypart 56 - MS 6a-mID
                /**********************************************************************************/
                bool hasWeek4Data = CMM.TallyBookData.HasData(tallyBook.NielsenMarketID, week4Calendar.NielsenCalendarID, 56, 10);

                /**********************************************************************************/
                //comput the number of groups that are going to be processes
                //# Demos * # Dayparts
                /**********************************************************************************/
                totalGroups = demoList.Length * dayPartList.Length;

                /**********************************************************************************/
                //if we want to do Week 4 as well, then we'll be doing 2x as many groups
                //But only for PPM 
                /**********************************************************************************/
                if ((!hasWeek4Data) && (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM))
                {
                    totalGroups = totalGroups * 2;
                }

                /**********************************************************************************/
                //loop through each demo and dayparts
                /**********************************************************************************/
                for (int demoCounter = 0; demoCounter < demoList.Length; demoCounter++)
                {
                    /**********************************************************************************/
                    //get the demo to work with
                    /**********************************************************************************/
                    CMM.TallyDemoStandard tallyDemo = demoList[demoCounter];

                    /**********************************************************************************/
                    //loop through the day parts
                    /**********************************************************************************/
                    for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                    {
                        /**********************************************************************************/
                        //get quick reference to the day parts
                        /**********************************************************************************/
                        CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];
                        string currentProcess = "";

                        /**********************************************************************************/
                        //if we need to do week 4 and it's a PPM Market
                        /**********************************************************************************/
                        if ((!hasWeek4Data) && (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM))
                        {
                            #region
                            currentGroup++;

                            currentProcess = "Group #" + currentGroup + " of " + totalGroups + " | " + tallyDemo.DemoStandardName + "(" + tallyDemo.TallyDemoStandardID + ") | " + dayPart.DayPartStandardName + "(" + dayPart.TallyDayPartStandardID + ") | Week 4";
                            Console.WriteLine(currentProcess);
                            tallyBook.Update("ExtractProcess", currentProcess);

                            processValid = ExtractDataPPM(webService, tallyBook, tallyDemo.TallyDemoStandardID, dayPart.TallyDayPartStandardID, expandedDefinitionList, tallyBook.NielsenMarketID, week4Calendar);

                            if (!processValid)
                            {
                                break;
                            }
                            #endregion
                        }

                        /**********************************************************************************/
                        //now do the full book
                        /**********************************************************************************/
                        #region
                        currentGroup++;
                        currentProcess = "Group #" + currentGroup + " of " + totalGroups + " | " + tallyDemo.DemoStandardName + "(" + tallyDemo.TallyDemoStandardID + ") | " + dayPart.DayPartStandardName + "(" + dayPart.TallyDayPartStandardID + ") | Full Book";
                        Console.WriteLine(currentProcess);
                        /**********************************************************************************/
                        //Update the process
                        /**********************************************************************************/
                        tallyBook.Update("ExtractProcess", currentProcess);

                        /**********************************************************************************/
                        //now run the process that actually extracts the data
                        /**********************************************************************************/
                        if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                        {
                            processValid = ExtractDataPPM(webService, tallyBook, tallyDemo.TallyDemoStandardID, dayPart.TallyDayPartStandardID, expandedDefinitionList, tallyBook.NielsenMarketID, tallyBookCalendar);
                        }
                        else
                        {
                            processValid = ExtractDataDiary(webService, tallyBook, tallyDemo.TallyDemoStandardID, dayPart.TallyDayPartStandardID, expandedDefinitionList, tallyBook.NielsenMarketID, tallyBookCalendar);
                        }
                        /**********************************************************************************/
                        //if there was a problem stop the process
                        /**********************************************************************************/
                        if (!processValid)
                        {
                            break;
                        }
                        #endregion

                    }

                    /**********************************************************************************/
                    //if at some point there was a problem then break out and don't continue
                    /**********************************************************************************/
                    if (!processValid)
                    {
                        break;
                    }
                }

                /**********************************************************************************/
                //if everything went well, then let's do some final things
                /**********************************************************************************/
                if (processValid)
                {
                    /**********************************************************************************/
                    //Update that the process is completed
                    /**********************************************************************************/
                    nielsenMarket.Update("TallyDataExtracted", true);

                    /**********************************************************************************/
                    //if the market has trends reports to build, then turn on the process
                    /**********************************************************************************/
                    if (nielsenMarket.iHeartTrendsReportAllowBuild)
                    {
                        CMM.NielsenMarket.TriggerIHeartMediaReports(nielsenMarket.NielsenMarketID, tallyBook.NielsenCalendarID);

                        if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                        {
                            CMM.YourRatingsReport.ResetCurrentReportsForDiary(nielsenMarket.NielsenMarketID);
                        }
                    }

                    /**********************************************************************************/
                    //2.5.25 - This will get the most station list and update the nielsen station
                    //of last processed date
                    /**********************************************************************************/
                    CMM.Tally.Station.GetStationList(tallyBook.NielsenMarketID, tallyBook.NielsenCalendarID);
                }
                else
                {
                    CMM.Email cmmEmail = new Email(Email.INTRANET);
                    cmmEmail.To = CMM.Globals.MASTER_EMAIL;
                    cmmEmail.Subject = "Tally Book Extraction - FAILED - " + nielsenMarket.NielsenMarketName;
                    cmmEmail.Message = "<strong>Tally Book ID: </strong>" + tallyBook.TallyBookID + "<br>";
                    cmmEmail.Message += "<strong>Market: </strong>" + nielsenMarket.NielsenMarketName;
                    cmmEmail.Send();
                }

                return processValid;
            }
            public static bool ExtractDataPPM(Tally.WebService webService, CMM.TallyBook tallyBook, int tallyDemoStandardID, int tallyDayPartStandardID, string estimateDefitionList, int nielsenMarketID, CMM.NielsenCalendar currentNielsenCalendar)
            {
                /**********************************************************************************/
                //now that we have all the data let's build a Tally Estimate call to get the data
                /**********************************************************************************/

                /**********************************************************************************/
                //initialize a new TallyData
                /**********************************************************************************/
                TallyData tallyData = new TallyData();
                bool processValid = true;
                CMM.TallyBookData tallyBookData = null;

                /**********************************************************************************/
                //set the reporting date set
                /**********************************************************************************/
                CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[1];
                reportingDataSetList[0] = new CMM.TallyService.reportingDataSet();
                reportingDataSetList[0].id = tallyBook.ReportingDataSetID;

                /**********************************************************************************/
                //always metro
                /**********************************************************************************/
                tallyData.MetroSegmentOfAudience = true;

                /**********************************************************************************/
                //set the ethnic values
                //1=All
                /**********************************************************************************/
                tallyData.TallyReportGroupEthnicID = 1;
                tallyData.EthnicName = "All";

                /**********************************************************************************/
                //set the demo values
                /**********************************************************************************/
                tallyData.TallyDemoStandardID = tallyDemoStandardID;

                /**********************************************************************************/
                //set the estimate values
                /**********************************************************************************/
                tallyData.EstimateType = estimateDefitionList;

                /**********************************************************************************/
                //set the day part values
                /**********************************************************************************/
                tallyData.TallyDayPartStandardID = tallyDayPartStandardID;

                /**********************************************************************************/
                //set the book
                /**********************************************************************************/
                TallyBook[] tallyBookList = new TallyBook[1];
                tallyBookList[0] = tallyBook;
                tallyData.BookList = tallyBookList;

                /**********************************************************************************/
                //set the other settings
                /**********************************************************************************/
                tallyData.MonthNum = tallyBook.Month;
                tallyData.Year = tallyBook.Year;
                tallyData.IsFullBook = true;
                tallyData.NielsenMarketID = tallyBook.NielsenMarketID;
                tallyData.WeekNum = currentNielsenCalendar.BookWeek;

                /**********************************************************************************/
                //see if we already have data, and if so, then remove it
                /**********************************************************************************/
                #region
                bool hasData = CMM.TallyBookData.HasData(tallyData.NielsenMarketID, currentNielsenCalendar.NielsenCalendarID, tallyDayPartStandardID, tallyDemoStandardID);

                if (hasData)
                {
                    /**********************************************************************************/
                    //let's remove any previous results
                    /**********************************************************************************/
                    CMM.TallyBookData.RemoveData(tallyData.NielsenMarketID, currentNielsenCalendar.NielsenCalendarID, tallyDayPartStandardID, tallyDemoStandardID);

                }
                #endregion

                /**********************************************************************************/
                //get the results
                /**********************************************************************************/
                #region
                CMM.TallyEstimate tallyEstimate = tallyData.GetResults(webService);

                if (tallyEstimate.ErrorEstimateList != null)
                {
                    if (tallyEstimate.ErrorEstimateList.Length > 0)
                    {
                        CMM.TallyEstimate.ErrorEstimate errorEstimate = tallyEstimate.ErrorEstimateList[0];

                        switch (errorEstimate.ErrorCode)
                        {
                            case "4015": //hispanice
                                break;
                            default:
                                processValid = false;
                                break;
                        }
                    }
                }
                #endregion

                /**********************************************************************************/
                //loop through the station estimates, and add the data
                /**********************************************************************************/
                if (tallyEstimate.StationEstimateList != null)
                {
                    for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                    {
                        CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[counter];

                        /**********************************************************************************/
                        //only add if we have a Nielsen Station ID
                        /**********************************************************************************/
                        if (stationEstimate.InternalNielsenStationID > 0)
                        {
                            tallyBookData = new TallyBookData();
                            tallyBookData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID;
                            tallyBookData.NielsenMarketID = stationEstimate.NielsenMarketID;
                            tallyBookData.NielsenCalendarID = stationEstimate.NielsenCalendarID;
                            tallyBookData.TallyDayPartStandardID = stationEstimate.TallyDayPartStandardID;
                            tallyBookData.TallyDemoStandardID = stationEstimate.TallyDemoStandardID;
                            tallyBookData.FromFullBook = true;
                            tallyBookData.BookWeek = stationEstimate.BookWeek;
                            tallyBookData.TallyEstimateDefinitionID = stationEstimate.TallyEstimateDefinitionID;
                            tallyBookData.EstimateValue = stationEstimate.Value;
                            tallyBookData.Add();
                        }

                    }
                }

                /**********************************************************************************/
                //get any total estimates
                /**********************************************************************************/
                if (tallyEstimate.TotalEstimateList != null)
                {
                    for (int counter = 0; counter < tallyEstimate.TotalEstimateList.Length; counter++)
                    {
                        CMM.TallyEstimate.TotalEstimate totalEstimate = tallyEstimate.TotalEstimateList[counter];

                        /**********************************************************************************/
                        //add the data
                        /**********************************************************************************/
                        tallyBookData = new TallyBookData();
                        tallyBookData.InternalNielsenStationID = 0;
                        tallyBookData.NielsenMarketID = totalEstimate.MarketID;
                        tallyBookData.NielsenCalendarID = totalEstimate.NielsenCalendarID;
                        tallyBookData.TallyDayPartStandardID = totalEstimate.TallyDayPartStandardID;
                        tallyBookData.TallyDemoStandardID = totalEstimate.TallyDemoStandardID;
                        tallyBookData.FromFullBook = true;
                        tallyBookData.BookWeek = totalEstimate.BookWeek;
                        tallyBookData.TallyEstimateDefinitionID = totalEstimate.TallyEstimateDefinitionID;
                        tallyBookData.EstimateValue = totalEstimate.Value;
                        tallyBookData.Add();
                    }

                }

                /**********************************************************************************/
                //Finished
                /**********************************************************************************/
                return processValid;
            }
            public static bool ExtractDataDiary(Tally.WebService webService, CMM.TallyBook tallyBook, int tallyDemoStandardID, int tallyDayPartStandardID, string estimateDefitionList, int nielsenMarketID, CMM.NielsenCalendar currentNielsenCalendar)
            {
                /**********************************************************************************/
                //now that we have all the data let's build a Tally Estimate call to get the data
                /**********************************************************************************/

                /**********************************************************************************/
                //initialize a new TallyData
                /**********************************************************************************/
                TallyData tallyData = new TallyData();
                bool processValid = true;
                CMM.TallyBookData tallyBookData = null;

                /**********************************************************************************/
                //set the reporting date set
                /**********************************************************************************/
                CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[1];
                reportingDataSetList[0] = new CMM.TallyService.reportingDataSet();
                reportingDataSetList[0].id = tallyBook.ReportingDataSetID;

                /**********************************************************************************/
                //always metro
                /**********************************************************************************/
                tallyData.MetroSegmentOfAudience = true;

                /**********************************************************************************/
                //set the ethnic values
                //1=All
                /**********************************************************************************/
                tallyData.TallyReportGroupEthnicID = 1;
                tallyData.EthnicName = "All";

                /**********************************************************************************/
                //set the demo values
                /**********************************************************************************/
                tallyData.TallyDemoStandardID = tallyDemoStandardID;

                /**********************************************************************************/
                //set the estimate values
                /**********************************************************************************/
                tallyData.EstimateType = estimateDefitionList;

                /**********************************************************************************/
                //set the day part values
                /**********************************************************************************/
                tallyData.TallyDayPartStandardID = tallyDayPartStandardID;

                /**********************************************************************************/
                //set the book
                /**********************************************************************************/
                TallyBook[] tallyBookList = new TallyBook[1];
                tallyBookList[0] = tallyBook;
                tallyData.BookList = tallyBookList;

                /**********************************************************************************/
                //set the other settings
                /**********************************************************************************/
                tallyData.MonthNum = tallyBook.Month;
                tallyData.Year = tallyBook.Year;
                tallyData.IsFullBook = true;
                tallyData.NielsenMarketID = tallyBook.NielsenMarketID;
                tallyData.WeekNum = currentNielsenCalendar.BookWeek;

                /**********************************************************************************/
                //see if we already have data, and if so, then remove it
                /**********************************************************************************/
                #region
                bool hasData = CMM.TallyBookData.HasData(tallyData.NielsenMarketID, currentNielsenCalendar.NielsenCalendarID, tallyDayPartStandardID, tallyDemoStandardID);

                if (hasData)
                {
                    /**********************************************************************************/
                    //let's remove any previous results
                    /**********************************************************************************/
                    CMM.TallyBookData.RemoveData(tallyData.NielsenMarketID, currentNielsenCalendar.NielsenCalendarID, tallyDayPartStandardID, tallyDemoStandardID);

                }
                #endregion

                /**********************************************************************************/
                //get the results
                /**********************************************************************************/
                #region
                CMM.TallyEstimate tallyEstimate = tallyData.GetResultsDiary(webService);

                if (tallyEstimate.ErrorEstimateList != null)
                {
                    if (tallyEstimate.ErrorEstimateList.Length > 0)
                    {
                        CMM.TallyEstimate.ErrorEstimate errorEstimate = tallyEstimate.ErrorEstimateList[0];

                        switch (errorEstimate.ErrorCode)
                        {
                            case "4015": //hispanice
                                break;
                            default:
                                processValid = false;
                                break;
                        }
                    }
                }
                #endregion

                /**********************************************************************************/
                //loop through the station estimates, and add the data
                /**********************************************************************************/
                if (tallyEstimate.StationEstimateList != null)
                {
                    for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                    {
                        CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[counter];

                        /**********************************************************************************/
                        //only add if we have a Nielsen Station ID
                        /**********************************************************************************/
                        if (stationEstimate.InternalNielsenStationID > 0)
                        {
                            tallyBookData = new TallyBookData();
                            tallyBookData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID;
                            tallyBookData.NielsenMarketID = stationEstimate.NielsenMarketID;
                            tallyBookData.NielsenCalendarID = stationEstimate.NielsenCalendarID;
                            tallyBookData.TallyDayPartStandardID = stationEstimate.TallyDayPartStandardID;
                            tallyBookData.TallyDemoStandardID = stationEstimate.TallyDemoStandardID;
                            tallyBookData.FromFullBook = true;
                            tallyBookData.BookWeek = stationEstimate.BookWeek;
                            tallyBookData.TallyEstimateDefinitionID = stationEstimate.TallyEstimateDefinitionID;
                            tallyBookData.EstimateValue = stationEstimate.Value;
                            tallyBookData.Add();
                        }

                    }
                }

                /**********************************************************************************/
                //get any total estimates
                /**********************************************************************************/
                if (tallyEstimate.TotalEstimateList != null)
                {
                    for (int counter = 0; counter < tallyEstimate.TotalEstimateList.Length; counter++)
                    {
                        CMM.TallyEstimate.TotalEstimate totalEstimate = tallyEstimate.TotalEstimateList[counter];

                        /**********************************************************************************/
                        //add the data
                        /**********************************************************************************/
                        tallyBookData = new TallyBookData();
                        tallyBookData.InternalNielsenStationID = 0;
                        tallyBookData.NielsenMarketID = totalEstimate.MarketID;
                        tallyBookData.NielsenCalendarID = totalEstimate.NielsenCalendarID;
                        tallyBookData.TallyDayPartStandardID = totalEstimate.TallyDayPartStandardID;
                        tallyBookData.TallyDemoStandardID = totalEstimate.TallyDemoStandardID;
                        tallyBookData.FromFullBook = true;
                        tallyBookData.BookWeek = totalEstimate.BookWeek;
                        tallyBookData.TallyEstimateDefinitionID = totalEstimate.TallyEstimateDefinitionID;
                        tallyBookData.EstimateValue = totalEstimate.Value;
                        tallyBookData.Add();
                    }

                }

                /**********************************************************************************/
                //Finished
                /**********************************************************************************/
                return processValid;
            }

        }
    }

   


}
