

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TallyBookData
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 215;
        /*************************************************************************/

        public int TallyBookDataID = 0;
        public int InternalNielsenStationID = 0;
        public int NielsenMarketID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int TallyDayPartStandardID = 0;
        public int TallyDemoStandardID = 0;
        public int NielsenCalendarID = 0;
        public int BookWeek = 0;
        public double EstimateValue = 0;
        public bool FromFullBook = false;
        public bool ValidRecord = false; //no in db
        public void LoadRecord(DataRow row, string localFunction)
        {
            try
            {
                this.TallyBookDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookDataID"));

                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID"));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID"));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.BookWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookWeek"));
                this.EstimateValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "EstimateValue"));
                this.FromFullBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FromFullBook"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
      
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                if (this.EstimateValue == Double.NaN)
                {
                    this.EstimateValue = -1;
                }

                if (Functions.cmm_cstr(this.EstimateValue) == "NaN")
                {
                    this.EstimateValue = -1;

                }
                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-add");
                data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@TallyEstimateDefinitionID", this.TallyEstimateDefinitionID);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@TallyDemoStandardID", this.TallyDemoStandardID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@EstimateValue", this.EstimateValue);
                data.AddParam("@BookWeek", this.BookWeek);
                data.AddParam("@FromFullBook", this.FromFullBook);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }


        public static NielsenStation[] NielsenStationListByMarket(int nielsenMarketID)
        {

            string localFunction = "TallyBook.NielsenStationListByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-station-list-from-market-id");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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
        public static TallyBook[] ListOfBooksToProcess()
        {
            string localFunction = "TallyBook.ListOfBooksToProcess()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBook[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-list-of-books-to-process");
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
            string localFunction = "TallyBookData.ListOfCalendarsByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenCalendar[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-nielsen-calendar-by-market");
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
        public static NielsenCalendar MostRecentCalendarByMarket(int nielsenMarketID)
        {
            CMM.NielsenCalendar[] nielsenCalendarList = ListOfCalendarsByMarket(nielsenMarketID);

            if (nielsenCalendarList.Length > 0)
            {
                return nielsenCalendarList[0];
            }

            CMM.NielsenCalendar noCalendar = new NielsenCalendar();
            return noCalendar;

        }


        public static void ProcessData()
        {
            //get the books to process
            TallyBook[] bookList = ListOfBooksToProcess();

            int booksProcessed = 0;


            //get the most current current full book calendar
            CMM.NielsenCalendar currentFullBookCalendar = CMM.NielsenCalendar.GetMostRecentFullBook();

            for (int bookCounter = 0; bookCounter <  bookList.Length; bookCounter++)
            {
                //get a fresh book to make sure it's not processed from a previous process
                CMM.TallyBook tallyBook = new TallyBook(bookList[bookCounter].TallyBookID);


                if (tallyBook.NielsenMarketID == 36) ///kansas city
                {
                    tallyBook.DataExpanded = true;
                    tallyBook.Update("DataExpanded", true);
                    tallyBook.Update("ExpandData", false);
                }

                CMM.NielsenMarket nielsenMarket = new NielsenMarket(tallyBook.NielsenMarketID);
                bool processBook = true;
                if (nielsenMarket.GroupNumber > 0)
                {

                    //if the data is the current book, then make sure we have processed a week 4 report
                    if (currentFullBookCalendar.NielsenCalendarID == tallyBook.NielsenCalendarID)
                    {
                        //let's see if there is a week 4 report for this station
                        CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(tallyBook.NielsenCalendarID);
                        CMM.NielsenCalendar week4Calendar = new CMM.NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth, 4);
                        CMM.IHeartTrendMarketReport heartTrendMarketReport = new IHeartTrendMarketReport(tallyBook.NielsenMarketID, week4Calendar.NielsenCalendarID);

                        if (heartTrendMarketReport.IHeartTrendMarketReportID == 0)
                        {
                            //then we don't want to run yet, because we don't have week 4 data
                            processBook = false;
                        }

                    }
                }
                //if not continue
                if (processBook)
                {
                    if ((!tallyBook.DataExpanded) && (!tallyBook.DataExpandedProcessing))
                    {
                        tallyBook.Update("DataExpandedProcessing", true);
                        bool processValid = TallyBook.ExtractData.BeginProcess(tallyBook);

                        if (processValid)
                        {
                            tallyBook.Update("DataExpanded", true);
                            tallyBook.Update("ExpandData", false);
                            booksProcessed++;
                        }
                        tallyBook.Update("DataExpandedProcessing", false);

                    }
                }
            }

            /**********************************************************************************/
            //If there was more than 1 book processed, then send out Audit Email
            /**********************************************************************************/
            if (booksProcessed > 0)
            {
                CMM.NielsenStation.SendAuditEmail();
            }
        }
        public static void RemoveData(int nielsenMarketID, int nielsenCalendarID, int tallyDayPartStandardID, int tallyDemoStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-remove-by-type");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@TallyDayPartStandardID", tallyDayPartStandardID);
                data.AddParam("@TallyDemoStandardID", tallyDemoStandardID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }
        public static void RemoveHistoricalData(CMM.NielsenMarket nielsenMarket, NielsenCalendar mostRecentFullBookCalendar)
        {
            /**********************************************************************************/
            //This will look at a Global ssettings value and figure out how many months of data
            //we want to keep
            /**********************************************************************************/

            /**********************************************************************************/
            //get the # of months to keep
            /**********************************************************************************/
            #region
            int numMonthsToKeep = 0;
            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    numMonthsToKeep = CMM.Functions.cmm_cint(GlobalSettings.GetValue(423));
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    numMonthsToKeep = CMM.Functions.cmm_cint(GlobalSettings.GetValue(462));
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                
                    numMonthsToKeep = CMM.Functions.cmm_cint(GlobalSettings.GetValue(463));
                    break;
            }
            #endregion

            /**********************************************************************************/
            //get a list of all the calendar data in the Tally Data for the current market
            /**********************************************************************************/
            NielsenCalendar[] nielsenCalendarList = TallyBookData.ListOfCalendarsByMarket(nielsenMarket.NielsenMarketID);

            /**********************************************************************************/
            //initilalize the ValidRecord Field
            /**********************************************************************************/
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;
            }

            /**********************************************************************************/
            //This will check if we need to keep weekly type data (PPM ONLY)
            /**********************************************************************************/
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                /**********************************************************************************/
                //if the book is the same month as the current calencdar, we want to keep it
                //in addition we want to keep the Weeklies, that's what we don't conmpare Week #
                /**********************************************************************************/
                if ((nielsenCalendar.BookYear == mostRecentFullBookCalendar.BookYear) && (nielsenCalendar.BookMonth == mostRecentFullBookCalendar.BookMonth))
                {
                    nielsenCalendar.ValidRecord = true;
                }
            }

            /**********************************************************************************/
            //This will check if we need to keep weekly type data (PPM ONLY)
            /**********************************************************************************/
            int numCurrencyBooks = 0;

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region
                    for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                    {
                        NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                        /**********************************************************************************/
                        //if it's a full book and the # of Currency books is less than the limit, then
                        //let's keep thebook
                        /**********************************************************************************/
                        if (nielsenCalendar.BookWeek == 99)
                        {
                            numCurrencyBooks++;
                            if (numCurrencyBooks <= numMonthsToKeep)
                            {
                                nielsenCalendar.ValidRecord = true;
                            }
                        }
                    }

                    #endregion
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    #region

                    for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                    {
                        NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                        //if the calendar is a CURRENCY BOOK
                        //then we want to track the number of books to keep
                        switch (nielsenCalendar.BookMonth)
                        {
                            case 3:
                            case 6:
                            case 9:
                            case 12:
                                numCurrencyBooks++;
                                if (numCurrencyBooks <= numMonthsToKeep)
                                {
                                    nielsenCalendar.ValidRecord = true;
                                }
                                break;


                        }

                        //based on the current fully book, see what partial month books we want to keep
                        switch (mostRecentFullBookCalendar.BookMonth)
                        {
                            case 3: //March
                                switch (nielsenCalendar.BookMonth)
                                {
                                    case 1: //Jan
                                    case 2: //Feb
                                        if (nielsenCalendar.BookYear == mostRecentFullBookCalendar.BookYear)
                                        {
                                            nielsenCalendar.ValidRecord = true;
                                        }
                                        break;                                    
                                }
                               
                                break;
                            case 6: //Jun
                                #region
                                switch (nielsenCalendar.BookMonth)
                                {
                                    case 4: //Apr
                                    case 5: //May
                                        if (nielsenCalendar.BookYear == mostRecentFullBookCalendar.BookYear)
                                        {
                                            nielsenCalendar.ValidRecord = true;
                                        }
                                        break;                                    
                                }
                                #endregion
                                break;
                            case 9: //Sept
                                #region
                                switch (nielsenCalendar.BookMonth)
                                {
                                    case 7: //July
                                    case 8: //Aug
                                        if (nielsenCalendar.BookYear == mostRecentFullBookCalendar.BookYear)
                                        {
                                            nielsenCalendar.ValidRecord = true;
                                        }
                                        break;                                    
                                }
                                #endregion
                                break;
                            case 12: //Dec
                                #region
                                switch (nielsenCalendar.BookMonth)
                                {
                                    case 10: //Oct
                                    case 11: //Nov
                                        if (nielsenCalendar.BookYear == mostRecentFullBookCalendar.BookYear)
                                        {
                                            nielsenCalendar.ValidRecord = true;
                                        }
                                        break;                                    
                                }
                                #endregion
                                break;
                            default:
                                #region
                                if (mostRecentFullBookCalendar.BookYear == nielsenCalendar.BookYear)
                                {
                                    nielsenCalendar.ValidRecord = true;
                                }
                                #endregion
                                break;
                        }                        
                    }

                  
                    #endregion
                    break;

            }
           
            /**********************************************************************************/
            //filter out the records we want to remove
            /**********************************************************************************/
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == false);

            /**********************************************************************************/
            //loop through each calendar we want to remove
            /**********************************************************************************/
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                /**********************************************************************************/
                //Remove the calendar data for the market
                /**********************************************************************************/
                CMM.TallyBookData.RemoveDataMarketCalendar(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);
                CMM.TallyBookSummaryData.RemoveDataMarketCalendar(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);

            }

        }
        public static void RemoveDataMarketCalendar(int nielsenMarketID, int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-remove-by-market-calendar");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }

        public static bool HasData(int nielsenMarketID, int nielsenCalendarID, int tallyDayPartStandardID, int tallyDemoStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TallyBookData.HasData";
            DataTable dt = null;

            bool hasData = false;
            try
            {
                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-check-has-data");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@TallyDayPartStandardID", tallyDayPartStandardID);
                data.AddParam("@TallyDemoStandardID", tallyDemoStandardID);
                dt = data.GetData(true, localFunction);

                if (dt.Rows.Count > 0)
                {
                    hasData = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return hasData;

        }

        public static TallyBookData[] GetData(int nielsenCalenderID, int nielsenMarketID)
        {
            string localFunction = "TallyBook.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookData[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-list-by-market-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalenderID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new TallyBookData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookData();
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

        public static TallyBookData[] GetDataByCalendar(int nielsenCalenderID, int bookWeek)
        {
            string localFunction = "TallyBook.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookData[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-list-by-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalenderID);
                data.AddParam("@BookWeek", bookWeek);
                dt = data.GetData(true, localFunction);
                list = new TallyBookData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookData();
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

        public static TallyBookData[] GetDataByMarket(int nielsenMarketID)
        {
            string localFunction = "TallyBookData.GetDataByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookData[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookData_Process";
                data.AddParam("@Type", "tally-book-data-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new TallyBookData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookData();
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


        //This will get the available settings like DayPart/DaySpan
        public class Schema
        {
            public string Note = "Currently this data is only provided for the 44 PPM Markets";

            public Schema.Daypart[] DayPartOptions = null;
            public Schema.Demo[] DemoOptions = null;
            public Schema.Estimate[] EstimateOptions = null;
            public Schema.NielsenMarket[] NielsenMarketOptions = null;

            public class Daypart
            {
                public int DayPartID = 0;
                public string DayPartName = "";

                public Daypart() { }
            }

            public class Demo
            {
                public int DemoID = 0;
                public string DemoName = "";

                public Demo() { }
            }

            public class Estimate

            {
                public int EstimateID = 0;
                public string EstimateName = "";

                public Estimate() { }
            }

            public class NielsenMarket
            {
                public string MarketCode = "";
                public string MarketName = "";
                public int MarketRank = 0;

                public NielsenMarket() { }
            }

            public static string GetXML()
            {
                string finalXML = "";

                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.SaveWeeklyData == true);
                dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == false); //get rid of media monitor 7.15.25

                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.TallyDemoList();
                demoList = Array.FindAll(demoList, x => x.SaveWeeklyData == true);

                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                estimateList = Array.FindAll(estimateList, x => x.SaveWeeklyData == true);

                CMM.NielsenMarket[] nielsenMarketLIst = CMM.NielsenMarket.List();
                nielsenMarketLIst = Array.FindAll(nielsenMarketLIst, x => x.GroupNumber > 0);

                Schema schema = new Schema();

                schema.DayPartOptions = new Daypart[dayPartList.Length];
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[counter];

                    schema.DayPartOptions[counter] = new Daypart();
                    schema.DayPartOptions[counter].DayPartID = dayPart.TallyDayPartStandardID;
                    schema.DayPartOptions[counter].DayPartName = dayPart.DayPartStandardName;
                }

                schema.DemoOptions = new Demo[demoList.Length];
                for (int counter = 0; counter < demoList.Length; counter++)
                {
                    CMM.TallyDemoStandard demo = demoList[counter];

                    schema.DemoOptions[counter] = new Demo();
                    schema.DemoOptions[counter].DemoName = demo.DemoStandardName;
                    schema.DemoOptions[counter].DemoID = demo.TallyDemoStandardID;
                }

                schema.EstimateOptions = new Estimate[estimateList.Length];
                for (int counter = 0; counter < estimateList.Length; counter++)
                {
                    CMM.TallyEstimateDefinition estimate = estimateList[counter];

                    schema.EstimateOptions[counter] = new Estimate();
                    schema.EstimateOptions[counter].EstimateName = estimate.PPMNameFromFile;
                    schema.EstimateOptions[counter].EstimateID = estimate.TallyEstimateDefinitionID;

                }
                schema.NielsenMarketOptions = new Schema.NielsenMarket[nielsenMarketLIst.Length];
                for (int counter = 0; counter < nielsenMarketLIst.Length; counter++)
                {
                    CMM.NielsenMarket market = nielsenMarketLIst[counter];

                    schema.NielsenMarketOptions[counter] = new NielsenMarket();
                    schema.NielsenMarketOptions[counter].MarketCode = market.NielsenMarketCode;
                    schema.NielsenMarketOptions[counter].MarketName = market.NielsenMarketName;
                    schema.NielsenMarketOptions[counter].MarketRank = market.NielsenMarketRank;
                }

                System.Xml.Serialization.XmlSerializer finalSerializer = null;


                finalSerializer = new System.Xml.Serialization.XmlSerializer(schema.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, schema);
                    finalXML = textWriter.ToString();
                }

                return finalXML;
            }
        }

        public class XML
        {
            public int StartYear = 0;
            public string StartMonth = "";
            public int EndYear = 0;
            public string EndMonth = "";
            public string WeekList = "";
            public string MarketList = "";
            public string DayPartList = "";
            public string DemoList = "";
            public string EstimateList = "";

            public XML() { }

            public string BuildCSV()
            {
                string finalXML = GetDataCSV(this.StartYear, this.StartMonth, this.EndYear, this.EndMonth, this.WeekList, this.MarketList, this.DayPartList, this.DemoList, this.EstimateList);
                return finalXML;
            }
            public string BuildReport()
            {
                string finalXML = GetData(this.StartYear, this.StartMonth, this.EndYear, this.EndMonth, this.WeekList, this.MarketList, this.DayPartList, this.DemoList, this.EstimateList);
                return finalXML;                                  
            }
            public static string GetData(int startYear, string startMonth, int endYear, string endMonth, string weekList, string marketList, string dayPartList, string demoList, string estimateList)
            {
                string finalXML = "";

                //setup the master
                CMM.TallyBookData.XML.FinalResults finalResults = new FinalResults();

                //initialize 5000 records
                #region
                finalResults.MonthValues = new MonthData[5000];
                finalResults.MonthValues = MonthData.ResetValidRecord(finalResults.MonthValues, false);

                int adjustedStartMonth = Functions.GetMonthNumber(startMonth);
                if (adjustedStartMonth == 0)
                {
                    finalResults.ProcessValid = false;
                    finalResults.ProcessMessage = "Invalid Start Month: " + startMonth;
                }

                int adjustedEndMonth = Functions.GetMonthNumber(endMonth);
                if (adjustedEndMonth == 0)
                {
                    finalResults.ProcessValid = false;
                    finalResults.ProcessMessage = "Invalid End Month: " + endMonth;
                }

                //figure out WeekList, if there is nothing then make it full book
                #region
                if (string.IsNullOrEmpty(weekList))
                {
                    weekList = "0";
                }

                string[] weekArray = Functions.Split(weekList);
                #endregion

                //figure out which months to get data
                for (int counter = 0; counter < 5000; counter++)
                {
                    for (int weekCounter = 0; weekCounter < weekArray.Length; weekCounter++)
                    {
                        int bookWeek = Functions.cmm_cint(weekArray[weekCounter]);

                        finalResults.MonthValues[counter] = new MonthData();

                        finalResults.MonthValues[counter].BookYear = startYear;
                        finalResults.MonthValues[counter].BookMonth = adjustedStartMonth;
                        finalResults.MonthValues[counter].ValidRecord = true;
                        finalResults.MonthValues[counter].MonthName = Functions.GetMonthName(adjustedStartMonth);
                        finalResults.MonthValues[counter].BookWeek = bookWeek;
                    }

                    if ((endYear == startYear) && (adjustedEndMonth == adjustedStartMonth))
                    {
                        break;
                    }

                    adjustedStartMonth++;
                    if (adjustedStartMonth == 14)
                    {
                        adjustedStartMonth = 1;
                        startYear++;
                    }

                }

                //filter out and get the remaining ones
                finalResults.MonthValues = Array.FindAll(finalResults.MonthValues, x => x.ValidRecord == true);
                #endregion

                //figure out what nielsen markets we want
                #region
                //split out the array
                string[] nielsenMarketArray = Functions.Split(marketList);

                //load the full market list
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                //filter out ppm markets
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

                //if we have values in the array, then filter out which ones to keep
                if (!string.IsNullOrEmpty(marketList))
                {
                    nielsenMarketList = NielsenMarket.ResetValidRecord(nielsenMarketList, false);

                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        for (int arrayCounter = 0; arrayCounter < nielsenMarketArray.Length; arrayCounter++)
                        {
                            string arrayValue = Functions.cmm_cstr(nielsenMarketArray[arrayCounter]);
                            if (!string.IsNullOrEmpty(arrayValue))
                            {
                                if (nielsenMarket.NielsenMarketCode == arrayValue)
                                {
                                    nielsenMarket.ValidRecord = true;
                                    break;
                                }
                            }
                        }
                    }
                    nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);
                } 
                #endregion

                //for each month, setup each market for each month
                for (int counter = 0; counter < finalResults.MonthValues.Length; counter++)
                {
                    MonthData record = finalResults.MonthValues[counter];

                    //get the nielsen calendar
                    int checkBookWeek = record.BookWeek;
                    if (checkBookWeek == 0)
                    {
                        checkBookWeek = 4;
                    }
                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(record.BookYear, record.BookMonth, checkBookWeek);

                    CMM.TallyBookData[] fullBookData = null;
                    if (nielsenMarketList.Length > 1)
                    {
                        fullBookData = CMM.TallyBookData.GetDataByCalendar(nielsenCalendar.NielsenCalendarID, record.BookWeek);
                    }

                    //setup the number of markets
                    record.MarketValues = new  MarketData[nielsenMarketList.Length];

                    //fill out all the market
                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        if (fullBookData == null)
                        {
                            fullBookData = CMM.TallyBookData.GetData(nielsenCalendar.NielsenCalendarID, nielsenMarket.NielsenMarketID);
                            fullBookData = Array.FindAll(fullBookData, x => x.BookWeek == record.BookWeek);

                        }
                        CMM.TallyBookData[] marketBookData = Array.FindAll(fullBookData, x => x.NielsenMarketID == nielsenMarket.NielsenMarketID);


                        record.MarketValues[marketCounter] = new MarketData();
                        record.MarketValues[marketCounter].MarketRank = nielsenMarket.NielsenMarketRank;
                        record.MarketValues[marketCounter].MarketName = nielsenMarket.NielsenMarketName;
                        record.MarketValues[marketCounter].MarketCode = nielsenMarket.NielsenMarketCode;

                        record.MarketValues[marketCounter].GetMarketData(marketBookData, dayPartList, demoList, estimateList);

                    }
                }

                //finalize the xml
                System.Xml.Serialization.XmlSerializer finalSerializer = null;
                finalSerializer = new System.Xml.Serialization.XmlSerializer(finalResults.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, finalResults);
                    finalXML = textWriter.ToString();
                }

                //return
                return finalXML;
            }

             public static string GetDataCSV(int startYear, string startMonth, int endYear, string endMonth, string weekList, string marketList, string dayPartList, string demoList, string estimateList)
            {
                string finalXML = "";

                //setup the master
                CMM.TallyBookData.XML.FinalResults finalResults = new FinalResults();

                //initialize 5000 records
                #region
                finalResults.MonthValues = new MonthData[5000];
                finalResults.MonthValues = MonthData.ResetValidRecord(finalResults.MonthValues, false);

                int adjustedStartMonth = Functions.GetMonthNumber(startMonth);
                if (adjustedStartMonth == 0)
                {
                    finalResults.ProcessValid = false;
                    finalResults.ProcessMessage = "Invalid Start Month: " + startMonth;
                }

                int adjustedEndMonth = Functions.GetMonthNumber(endMonth);
                if (adjustedEndMonth == 0)
                {
                    finalResults.ProcessValid = false;
                    finalResults.ProcessMessage = "Invalid End Month: " + endMonth;
                }

                //figure out WeekList, if there is nothing then make it full book
                #region
                if (string.IsNullOrEmpty(weekList))
                {
                    weekList = "0";
                }

                string[] weekArray = Functions.Split(weekList);
                #endregion

                //figure out which months to get data
                for (int counter = 0; counter < 5000; counter++)
                {
                    for (int weekCounter = 0; weekCounter < weekArray.Length; weekCounter++)
                    {
                        int bookWeek = Functions.cmm_cint(weekArray[weekCounter]);

                        finalResults.MonthValues[counter] = new MonthData();

                        finalResults.MonthValues[counter].BookYear = startYear;
                        finalResults.MonthValues[counter].BookMonth = adjustedStartMonth;
                        finalResults.MonthValues[counter].ValidRecord = true;
                        finalResults.MonthValues[counter].MonthName = Functions.GetMonthName(adjustedStartMonth);
                        finalResults.MonthValues[counter].BookWeek = bookWeek;
                    }

                    if ((endYear == startYear) && (adjustedEndMonth == adjustedStartMonth))
                    {
                        break;
                    }

                    adjustedStartMonth++;
                    if (adjustedStartMonth == 14)
                    {
                        adjustedStartMonth = 1;
                        startYear++;
                    }

                }

                //filter out and get the remaining ones
                finalResults.MonthValues = Array.FindAll(finalResults.MonthValues, x => x.ValidRecord == true);
                #endregion

                //figure out what nielsen markets we want
                #region
                //split out the array
                string[] nielsenMarketArray = Functions.Split(marketList);

                //load the full market list
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                //filter out ppm markets
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

                //if we have values in the array, then filter out which ones to keep
                if (!string.IsNullOrEmpty(marketList))
                {
                    nielsenMarketList = NielsenMarket.ResetValidRecord(nielsenMarketList, false);

                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        for (int arrayCounter = 0; arrayCounter < nielsenMarketArray.Length; arrayCounter++)
                        {
                            string arrayValue = Functions.cmm_cstr(nielsenMarketArray[arrayCounter]);
                            if (!string.IsNullOrEmpty(arrayValue))
                            {
                                if (nielsenMarket.NielsenMarketCode == arrayValue)
                                {
                                    nielsenMarket.ValidRecord = true;
                                    break;
                                }
                            }
                        }
                    }
                    nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);
                } 
                #endregion

                //for each month, setup each market for each month
                for (int counter = 0; counter < finalResults.MonthValues.Length; counter++)
                {
                    MonthData record = finalResults.MonthValues[counter];

                    //get the nielsen calendar
                    int checkBookWeek = record.BookWeek;
                    if (checkBookWeek == 0)
                    {
                        checkBookWeek = 4;
                    }
                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(record.BookYear, record.BookMonth, checkBookWeek);

                    CMM.TallyBookData[] fullBookData = null;
                    if (nielsenMarketList.Length > 1)
                    {
                        fullBookData = CMM.TallyBookData.GetDataByCalendar(nielsenCalendar.NielsenCalendarID, record.BookWeek);
                    }

                    //setup the number of markets
                    record.MarketValues = new  MarketData[nielsenMarketList.Length];

                    //fill out all the market
                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        if (fullBookData == null)
                        {
                            fullBookData = CMM.TallyBookData.GetData(nielsenCalendar.NielsenCalendarID, nielsenMarket.NielsenMarketID);
                            fullBookData = Array.FindAll(fullBookData, x => x.BookWeek == record.BookWeek);

                        }
                        CMM.TallyBookData[] marketBookData = Array.FindAll(fullBookData, x => x.NielsenMarketID == nielsenMarket.NielsenMarketID);


                        record.MarketValues[marketCounter] = new MarketData();
                        record.MarketValues[marketCounter].MarketRank = nielsenMarket.NielsenMarketRank;
                        record.MarketValues[marketCounter].MarketName = nielsenMarket.NielsenMarketName;
                        record.MarketValues[marketCounter].MarketCode = nielsenMarket.NielsenMarketCode;

                        record.MarketValues[marketCounter].GetMarketData(marketBookData, dayPartList, demoList, estimateList);

                    }
                }

                //finalize the xml
                System.Xml.Serialization.XmlSerializer finalSerializer = null;
                finalSerializer = new System.Xml.Serialization.XmlSerializer(finalResults.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, finalResults);
                    finalXML = textWriter.ToString();
                }

                //return
                return finalXML;
            }

            public class FinalResults
            {
                //processing messages
                public bool ProcessValid = true;
                public string ProcessMessage = "";

                //data
                public MonthData[] MonthValues = null;
                public FinalResults()
                {

                }
            }

            public class MonthData
            {
                public int BookYear = 0;
                public int BookMonth = 0;
                public string MonthName = "";
                public int BookWeek = 0;

                public MarketData[] MarketValues = null;

                public bool ValidRecord = false;

                public MonthData()
                {

                }

                public static MonthData[] ResetValidRecord(MonthData[] resultList, bool validRecord)
                {
                    for (int counter = 0; counter < resultList.Length; counter++)
                    {
                        resultList[counter] = new MonthData();
                        resultList[counter].ValidRecord = validRecord;
                    }

                    return resultList;
                }

            }
            public class MarketData
            {
                public string MarketCode = "";
                public string MarketName = "";
                public int MarketRank = 0;

                public TallyBookData.XML.StationData[] StationValues = null;
                public EstimateData[] EstimateValues = null;

                public void GetMarketData(TallyBookData[] bookData, string filterDayPartList, string filterDemoList, string filterEstimateList)
                {
                    CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                    dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == false);

                    CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.TallyDemoList();
                    CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                    CMM.NielsenStation[] stationList = CMM.NielsenStation.List();


                    if (!string.IsNullOrEmpty(filterDayPartList))
                    {
                        string[] dayPartArray = Functions.Split(filterDayPartList);

                        for (int bookDataCounter = 0; bookDataCounter < bookData.Length; bookDataCounter++)
                        {
                            CMM.TallyBookData bookDataRecord = bookData[bookDataCounter];
                            bookDataRecord.ValidRecord = false;

                            for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                            {
                                int dayPartID = Functions.cmm_cint(dayPartArray[dayPartCounter]);

                                if (bookDataRecord.TallyDayPartStandardID == dayPartID)
                                {
                                    bookDataRecord.ValidRecord = true;
                                    break;
                                }

                            }
                        }
                        bookData = Array.FindAll(bookData, x => x.ValidRecord == true);

                    }

                    if (!string.IsNullOrEmpty(filterDemoList))
                    {
                        string[] demoArray = Functions.Split(filterDemoList);

                        for (int bookDataCounter = 0; bookDataCounter < bookData.Length; bookDataCounter++)
                        {
                            CMM.TallyBookData bookDataRecord = bookData[bookDataCounter];
                            bookDataRecord.ValidRecord = false;

                            for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                            {
                                int demoID = Functions.cmm_cint(demoArray[demoCounter]);

                                if (bookDataRecord.TallyDemoStandardID == demoID)
                                {
                                    bookDataRecord.ValidRecord = true;
                                    break;
                                }

                            }
                        }
                        bookData = Array.FindAll(bookData, x => x.ValidRecord == true);

                    }

                    if (!string.IsNullOrEmpty(filterEstimateList))
                    {
                        string[] estimateArray = Functions.Split(filterEstimateList);

                        for (int bookDataCounter = 0; bookDataCounter < bookData.Length; bookDataCounter++)
                        {
                            CMM.TallyBookData bookDataRecord = bookData[bookDataCounter];
                            bookDataRecord.ValidRecord = false;

                            for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                            {
                                int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);

                                if (bookDataRecord.TallyEstimateDefinitionID == estimateID)
                                {
                                    bookDataRecord.ValidRecord = true;
                                    break;
                                }

                            }
                        }
                        bookData = Array.FindAll(bookData, x => x.ValidRecord == true);

                    }

                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        CMM.NielsenStation nielsenStation = stationList[stationCounter];
                        nielsenStation.ValidRecord = false;

                        for (int dataCounter = 0; dataCounter < bookData.Length; dataCounter++)
                        {
                            CMM.TallyBookData record = bookData[dataCounter];

                            if (record.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                            {
                                nielsenStation.ValidRecord = true;
                                break;
                            }
                        }
                    }

                    stationList = Array.FindAll(stationList, x => x.ValidRecord == true);






                    this.StationValues = new StationData[stationList.Length];
                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        CMM.NielsenStation nielsenStation = stationList[stationCounter];

                        this.StationValues[stationCounter] = new StationData();
                        this.StationValues[stationCounter].NielsenStationID = nielsenStation.InternalNielsenStationID;
                        this.StationValues[stationCounter].StationCalls = nielsenStation.NielsenStationName;
                        this.StationValues[stationCounter].Format = "";
                        this.StationValues[stationCounter].Owner = "";


                    }

                    this.EstimateValues = new EstimateData[bookData.Length];


                    for (int counter = 0; counter < bookData.Length; counter++)
                    {
                        CMM.TallyBookData dataRecord = bookData[counter];

                        CMM.TallyDayPartStandard dayPart = CMM.TallyDayPartStandard.Find(dayPartList, dataRecord.TallyDayPartStandardID);
                        CMM.TallyDemoStandard demo = CMM.TallyDemoStandard.Find(demoList, dataRecord.TallyDemoStandardID);
                        CMM.TallyEstimateDefinition definition = CMM.TallyEstimateDefinition.Find(estimateList, dataRecord.TallyEstimateDefinitionID);
                        CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(stationList, dataRecord.InternalNielsenStationID);



                        //now setup the data
                        this.EstimateValues[counter] = new EstimateData();

                        this.EstimateValues[counter].NielsenStationID = nielsenStation.InternalNielsenStationID;
                        this.EstimateValues[counter].StationCalls = nielsenStation.NielsenStationName;

                        this.EstimateValues[counter].DaypartID = dayPart.TallyDayPartStandardID;
                        this.EstimateValues[counter].Daypart = dayPart.DayPartStandardName;

                        this.EstimateValues[counter].DemoID = demo.TallyDemoStandardID;
                        this.EstimateValues[counter].Demo = demo.DemoStandardName;

                        this.EstimateValues[counter].EstimateID = definition.TallyEstimateDefinitionID;
                        this.EstimateValues[counter].EstimateType = definition.EstimateDefinitionCode;
                        this.EstimateValues[counter].EstimateValue = dataRecord.EstimateValue;
                    }

                }

            }           
            public class StationData
            {
                public string StationCalls = "";
                public int NielsenStationID = 0;
                public string Format = "";
                public string Owner = "";

                public StationData()
                {

                }
            }
            public class EstimateData
            {
                public int NielsenStationID = 0;
                public string StationCalls = "";

                public int DemoID = 0;
                public string Demo = "";

                public int DaypartID = 0;
                public string Daypart = "";

                public int EstimateID = 0;
                public string EstimateType = "";
                public double EstimateValue = 0;



                public EstimateData()
                {

                }

            }
        }
    }


    public class TallyBookDataUniqueSet
    {
        /*************************************************************************/
        // Variables
        /*************************************************************************/
        #region
        public NielsenCalendar NielsenCalendar = new NielsenCalendar();
        public int NielsenCalendarID = 0;
        public int NielsenMarketID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int TallyDayPartStandardID = 0;
        public int TallyDemoStandardID = 0;
        public int BookWeek = 0;
        public int BookYear = 0;
        public int BookQuarter = 0;

        public int SummaryFormatID = 0;
        public int SummaryOwnerID = 0;
        public bool SummaryData = false;

        public bool AverageData = false;
        public NielsenCalendar[] AverageDataBookList = null;

        public TallyEstimate TallyEstimateResults = new TallyEstimate();

        public bool SuccessFullData = false;


        public bool ValidRecord = false; //no in db
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public TallyBookDataUniqueSet()
        {

        }
        #endregion

        /*************************************************************************/
        // Initializers
        /*************************************************************************/
        #region
        public static TallyBookDataUniqueSet[] Initialize(int numRecords = 50000)
        {
            TallyBookDataUniqueSet[] dataList = new TallyBookDataUniqueSet[numRecords];
            for (int counter = 0; counter < dataList.Length; counter++)
            {
                dataList[counter]= new TallyBookDataUniqueSet();
                dataList[counter].ValidRecord = false;
            }
            return dataList;
        }
        #endregion

        /*************************************************************************/
        // FIND
        /*************************************************************************/
        public static TallyBookDataUniqueSet Find(TallyBookDataUniqueSet[] dataList, TallyBookDataUniqueSet findDataSet)
        {
            for (int counter = 0; counter < dataList.Length; counter++)
            {
                TallyBookDataUniqueSet dataRecord = dataList[counter];

                if (dataRecord.TallyDemoStandardID == findDataSet.TallyDemoStandardID)
                {
                    if (dataRecord.TallyEstimateDefinitionID == findDataSet.TallyEstimateDefinitionID)
                    {
                        if (dataRecord.TallyDayPartStandardID == findDataSet.TallyDayPartStandardID)
                        {
                            if (dataRecord.NielsenMarketID == findDataSet.NielsenMarketID)
                            {
                                if (dataRecord.NielsenCalendarID == findDataSet.NielsenCalendarID)
                                {

                                    if (dataRecord.SummaryOwnerID == findDataSet.SummaryOwnerID)
                                    {
                                        if (dataRecord.SummaryFormatID == findDataSet.SummaryFormatID)
                                        {
                                            if (dataRecord.BookQuarter == findDataSet.BookQuarter)
                                            {
                                                if (dataRecord.BookYear == findDataSet.BookYear)
                                                {
                                                    return dataRecord;
                                                }
                                            }

                                        }
                                    }

                                }
                            }
                        }
                    }
                }

            }

            TallyBookDataUniqueSet notFound = new TallyBookDataUniqueSet();
            return notFound;

        }

        public static TallyBookDataUniqueSet[] Add(TallyBookDataUniqueSet[] dataList, TallyBookDataUniqueSet addDataSet)
        {
            Array.Resize(ref dataList, dataList.Length + 1);

            dataList[dataList.Length - 1] = new TallyBookDataUniqueSet();

            //get the newest one
            TallyBookDataUniqueSet newDataSet = dataList[dataList.Length - 1];
            newDataSet.ValidRecord = true;

            //now add the information
            newDataSet.NielsenCalendarID = addDataSet.NielsenCalendarID;
            newDataSet.NielsenMarketID = addDataSet.NielsenMarketID;
            newDataSet.TallyEstimateDefinitionID = addDataSet.TallyEstimateDefinitionID;
            newDataSet.TallyDayPartStandardID = addDataSet.TallyDayPartStandardID;
            newDataSet.TallyDemoStandardID = addDataSet.TallyDemoStandardID;
            newDataSet.BookWeek = addDataSet.BookWeek;
            newDataSet.BookYear = addDataSet.BookYear;
            newDataSet.BookQuarter = addDataSet.BookQuarter;
            newDataSet.NielsenCalendar = new NielsenCalendar(addDataSet.NielsenCalendarID);
            newDataSet.SummaryFormatID = addDataSet.SummaryFormatID;
            newDataSet.SummaryOwnerID = addDataSet.SummaryOwnerID;
            newDataSet.SummaryData = addDataSet.SummaryData;
            newDataSet.AverageData = addDataSet.AverageData;
            newDataSet.AverageDataBookList = addDataSet.AverageDataBookList;

            return dataList;
        }
    }
}
