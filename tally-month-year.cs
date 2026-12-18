using System;
using System.Data;

namespace CMM
{
    public class TallyMonthYear
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 481;
        /*************************************************************************/

        public int TallyMonthYearID = 0;
        public int Year = 0;
        public int Month = 0;
        public bool Week1Available = false;
        public bool Week2Available = false;
        public bool Week3Available = false;
        public bool Week4Available = false;

        public bool FullBook = false;
        public int TallyQuarterID = 0;
      //  public bool 
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";


        //non-db
         public string MonthYearName = "";
        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyMonthYear(int tallyMonthYearID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyMonthYear(int)";

            try
            {
                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-month-year-information");
                data.AddParam("@tallyMonthYearID", tallyMonthYearID);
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
                log.AddNote("tallyMonthYearID", tallyMonthYearID);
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
        public TallyMonthYear()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyMonthYear.LoadRecord(" + function + ")";

            try
            {
                this.TallyMonthYearID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyMonthYearID", localFunction));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.TallyQuarterID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyQuarterID", localFunction));
                this.Week1Available = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Week1Available", localFunction));
                this.Week2Available = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Week2Available", localFunction));
                this.Week3Available = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Week3Available", localFunction));
                this.Week4Available = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Week4Available", localFunction));
                this.FullBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FullBook", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);

                //
                this.MonthYearName = Functions.cmm_right(this.Year,2) + "." + Functions.cmm_left(CMM.Functions.GetMonthName(this.Month), 3);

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
            CMM.Data.UpdateField(TallyMonthYear.MasterTableID, fieldName, this.TallyMonthYearID, fieldValue, trackChanges);
        }
        public static string Update(int tallyMonthYearID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyMonthYear tallyMonthYear = new TallyMonthYear(tallyMonthYearID);
            tallyMonthYear.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyMonthYearID)
        {
            TallyMonthYear tallyMonthYear = new TallyMonthYear(tallyMonthYearID);
            return tallyMonthYear.Remove();
        }
         public string Remove()
        {           
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyMonthYear.Add()";

            if ((this.Month == 0 ) || (this.Year == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a month and year");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-month-year-add");
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyMonthYearID = data.NewID(true);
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

            if (this.TallyMonthYearID > 0)
            {
                //now make sure we have the quarter               
                CMM.TallyQuarter tallyQuarter = CMM.TallyQuarter.Find(this.Month, this.Year);
                this.Update("TallyQuarterID", tallyQuarter.TallyQuarterID);

                return CMM.JSON.jsonWrite(true, this.TallyMonthYearID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }
        }

        #endregion

        #region
        public static TallyMonthYear[] FullBookList(int nielsenCalendarID)
        {
            TallyMonthYear[] tallyMonthYearList = List(nielsenCalendarID);

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.FullBook == true);

            return tallyMonthYearList;
        }
        public static TallyMonthYear[] List(int nielsenCalendarID)
        {
            if (nielsenCalendarID >0 )
            {
                return ListByNielsenCalendar(nielsenCalendarID);
            }

            string localFunction = "TallyMonthYear.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyMonthYear[] list = null;

            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-month-year-list");
                dt = data.GetData(true, localFunction);
                list = new TallyMonthYear[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyMonthYear();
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

        public static TallyMonthYear[] ListByNielsenCalendar(int nielsenCalendarID)
        {
            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(nielsenCalendarID);

            string localFunction = "TallyMonthYear.ListByNielsenCalendar()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyMonthYear[] list = null;

            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-month-year-list-since-month-year");
                data.AddParam("@Month", nielsenCalendar.BookMonth);
                data.AddParam("@Year", nielsenCalendar.BookYear);
                dt = data.GetData(true, localFunction);
                list = new TallyMonthYear[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyMonthYear();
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


        public static TallyMonthYear[] ResetValidStatus(TallyMonthYear[] monthYearList, bool validStatus)
        {
            for (int counter = 0; counter < monthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = monthYearList[counter];
                tallyMonthYear.ValidRecord = validStatus;
            }

            return monthYearList;
        }

        public static TallyMonthYear[] GetFullBooksOnly(TallyMonthYear[] monthYearList)
        {
            monthYearList = ResetValidStatus(monthYearList, false);

                return monthYearList;
        }
        public static int MostRecentYearFullBookOnly(int nielsenCalendarID)
        {
            TallyMonthYear[] monthYearList = TallyMonthYear.FullBookList(nielsenCalendarID);

            return monthYearList[0].Year;
        }
        public static int MostRecentYear(int nielsenCalendarID)
        {
            TallyMonthYear[] monthYearList = TallyMonthYear.List(nielsenCalendarID);

            return monthYearList[0].Year;
        }

        public static TallyMonthYear[] GetMostRecentMonthYear(TallyMonthYear[] tallyMonthYearList, int numMostRecent, bool includeHolidayBook, bool fullMonthOnly, int nielsenCalendarID)
        {
            CMM.NielsenCalendar nielsenCalendar = null;
            if (nielsenCalendarID > 0)
            {
                nielsenCalendar = new CMM.NielsenCalendar(nielsenCalendarID);
            }



            int checkCounter = 0; 
            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                tallyMonthYear.ValidRecord = false;

                if ((tallyMonthYear.Month != 23) || ((tallyMonthYear.Month == 23) && (includeHolidayBook)))
                {
                    if (checkCounter < numMostRecent)
                    {
                        if ((!fullMonthOnly) || ((fullMonthOnly) && (tallyMonthYear.FullBook)))
                        {
                            tallyMonthYear.ValidRecord = true;
                            checkCounter++;
                        }
                    }
                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);
            return tallyMonthYearList;
        }

        public static TallyMonthYear GetMostRecentMonthYear(TallyMonthYear[] tallyMonthYearList, bool fullMonthOnly)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
              //  tallyMonthYear.ValidRecord = true;

                if (checkCounter < 1)
                {
                    if ((!fullMonthOnly) || ((fullMonthOnly) && (tallyMonthYear.FullBook)))
                    {
                        tallyMonthYear.ValidRecord = true;
                        checkCounter++;
                    }

                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);
            return tallyMonthYearList[0];
        }

        public static TallyMonthYear GetSpecificMonthYear(TallyMonthYear[] tallyMonthYearList, int month, int year )
        {

            int checkCounter = 0;
            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                tallyMonthYear.ValidRecord = false;

                if ((tallyMonthYear.Year == year) && (month == tallyMonthYear.Month))
                {
                    tallyMonthYear.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);

            return tallyMonthYearList[0];
        }
        
        public static TallyMonthYear[] GetSpecificMonthYear(TallyMonthYear[] tallyMonthYearList, int tallyMonthYearID)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                tallyMonthYear.ValidRecord = false;

                if (tallyMonthYear.TallyMonthYearID == tallyMonthYearID)
                {
                    tallyMonthYear.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);
            return tallyMonthYearList;
        }
        public static TallyMonthYear[] GetSpecificYear(TallyMonthYear[] tallyMonthYearList, int year)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                tallyMonthYear.ValidRecord = false;

                if (tallyMonthYear.Year == year)
                {
                    tallyMonthYear.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);
            return tallyMonthYearList;
        }
        public static TallyMonthYear[] GetYearOverYear(TallyMonthYear[] tallyMonthYearList, bool fullMonthOnly, int nielsenCalendarID)
        { CMM.NielsenCalendar nielsenCalendar = null;
            TallyMonthYear mostRecentMonthYear = null;
            
            if (nielsenCalendarID > 0)
            {
                nielsenCalendar = new NielsenCalendar(nielsenCalendarID);
                mostRecentMonthYear = TallyMonthYear.Find(tallyMonthYearList, nielsenCalendar.BookMonth, nielsenCalendar.BookYear);
                           }
            else
            {
                mostRecentMonthYear = GetMostRecentMonthYear(tallyMonthYearList, fullMonthOnly);
            }
            int currentMonth = mostRecentMonthYear.Month;
            int currentYear = mostRecentMonthYear.Year;
            int previousYear = currentYear - 1;

            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                tallyMonthYear.ValidRecord = false;

                if ((tallyMonthYear.Year == previousYear) && (tallyMonthYear.Month == currentMonth))
                {
                    tallyMonthYear.ValidRecord = true;
                }

                if ((tallyMonthYear.Year == currentYear) && (tallyMonthYear.Month == currentMonth))
                {
                    tallyMonthYear.ValidRecord = true;
                }

            }

            tallyMonthYearList = Array.FindAll(tallyMonthYearList, x => x.ValidRecord == true);
            return tallyMonthYearList;
        }
        public static int[] GetMostRecentYear(int[] yearList, int numMostRecent)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < yearList.Length; counter++)
            {
                int year = yearList[counter];

                if (checkCounter < numMostRecent)
                {                    
                    checkCounter++;
                }
                else
                {
                    yearList[counter] = 0;
                }

            }

            yearList = Array.FindAll(yearList, x => x > 0);
            return yearList;
        }

        public string GetBookName(int weekNumber = 0, bool holidayBook = false)
        {
            string bookName = "";

            bookName = this.MonthYearName;

            if (weekNumber > 0)
            {
                bookName += ".W" + weekNumber;
            }
           
            if (holidayBook)
            {
                bookName += "(H)";
            }
            return bookName;
        }
        public static string GetYearBookName(int year, bool holidayBook, bool yearToDate , bool fullYear)
        {
            string bookName = "";

            bookName = year.ToString();

            if (fullYear)
            {
                bookName += ".FY";
            }
            if (yearToDate)
            {
                bookName += ".YTD";
            }
            if (holidayBook)
            {
                bookName += "(H)";
            }
            return bookName;
        }
        public static int[] GeSpecificYear(int[] yearList, int findYear)
        {
            for (int counter = 0; counter < yearList.Length; counter++)
            {
                int year = yearList[counter];

                if (year != findYear)
                {
                    yearList[counter] = 0;
                }
            }

            yearList = Array.FindAll(yearList, x => x > 0);
            return yearList;
        }




        public static int[] YearList()
        {
            string localFunction = "TallyMonthYear.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            int[] yearList = null;

            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-year-list");
                dt = data.GetData(true, localFunction);
                yearList = new int[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    yearList[rowCounter] = new int();
                    yearList[rowCounter] = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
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

            return yearList;
        }
        public static int[] FullYearList()
        {
            string localFunction = "TallyMonthYear.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            int[] yearList = null;

            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-full-year-list");
                dt = data.GetData(true, localFunction);
                yearList = new int[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    yearList[rowCounter] = new int();
                    yearList[rowCounter] = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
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

            return yearList;
        }
        public static int NumBooks(int tallyMonthYearID)
        {
            string localFunction = "TallyMonthYear.NumBooks()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int numBooks = 0;

            try
            {

                data.StoredProcedure = "TallyMonthYear_Process";
                data.AddParam("@Type", "tally-month-year-num-books");
                data.AddParam("@TallyMonthYearID", tallyMonthYearID);
                dt = data.GetData(true, localFunction);
                numBooks = dt.Rows.Count;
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

            return numBooks;
        }
        public static NielsenMarket[] MissingMarkets(int tallyMonthYearID)
        {
            NielsenMarket[] nielsenMarketList = NielsenMarket.ListTallyMarkets();

            TallyBook[] bookList = TallyBook.ListByMonthYear(tallyMonthYearID);

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                nielsenMarket.ValidRecord = false;

                for (int bookCounter = 0;  bookCounter < bookList.Length; bookCounter++)
                {
                    TallyBook tallyBook = bookList[bookCounter];
                    if (tallyBook.NielsenMarketID == nielsenMarket.NielsenMarketID)
                    {
                        nielsenMarket.ValidRecord = true;

                    }
                }
            }

            //return the ones that didn't have data
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            return nielsenMarketList;

        }

        public static TallyMonthYear Find(TallyMonthYear[] tallyMonthYearList, int tallyMonthYearID)
        {
            TallyMonthYear findTallyMonthYear = new TallyMonthYear();

            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                if (tallyMonthYear.TallyMonthYearID == tallyMonthYearID)
                {
                    return tallyMonthYear;
                }
            }

            return findTallyMonthYear;

        }

        public static TallyMonthYear Find(TallyMonthYear[] tallyMonthYearList, int month, int year)
        {
            TallyMonthYear findTallyMonthYear = new TallyMonthYear();

            for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
            {
                TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                if ((tallyMonthYear.Month == month) && (tallyMonthYear.Year == year))
                {
                    return tallyMonthYear;
                }
            }

            //if we get here we didn't find the station, so let's add it
            findTallyMonthYear.Month = month;
            findTallyMonthYear.Year = year;
            findTallyMonthYear.Add();


            return findTallyMonthYear;

        }
        public static DropDownData[] DropDownList(TallyMonthYear[] tallyMonthYearList, string headerRow = "")
        {

            if (tallyMonthYearList == null)
            {
                tallyMonthYearList = TallyMonthYear.List(0);
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tallyMonthYearList != null)
            {
                dropDownList = new CMM.DropDownData[tallyMonthYearList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Select Station --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < tallyMonthYearList.Length; counter++)
                {
                    CMM.TallyMonthYear tallyMonthYear = tallyMonthYearList[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tallyMonthYear.TallyMonthYearID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tallyMonthYear.MonthYearName;
                }
            }

            return dropDownList;
        }




        #endregion
    }
}
