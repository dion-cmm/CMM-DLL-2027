using System;
using System.Data;

namespace CMM
{
    public class TallySeason
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 588;
        /*************************************************************************/

        public int TallySeasonID = 0;
        public string TallyCode = "";
        public int Year = 0;
        public int SeasonMonthID = 0;
        public int Phase = 0;

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallySeason(int tallySeasonID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallySeason(int)";

            try
            {
                data.StoredProcedure = "TallySeason_Process";
                data.AddParam("@Type", "tally-season-information");
                data.AddParam("@TallySeasonID", tallySeasonID);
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
                log.AddNote("TallySeasonID", TallySeasonID);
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
        public TallySeason()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallySeason.LoadRecord(" + function + ")";

            try
            {
                this.TallySeasonID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallySeasonID", localFunction));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.SeasonMonthID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SeasonMonthID", localFunction));
                this.Phase = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Phase", localFunction));
                this.TallyCode = DatabaseConnect.DataRowField(row, "TallyCode", localFunction);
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
            CMM.Data.UpdateField(TallySeason.MasterTableID, fieldName, this.TallySeasonID, fieldValue, trackChanges);
        }
        public static string Update(int tallySeasonID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallySeason tallySeason = new TallySeason(tallySeasonID);
            tallySeason.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallySeason.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallySeason_Process";
                data.AddParam("@Type", "tally-season-add");
                data.AddParam("@SeasonMonthID", this.SeasonMonthID);
                data.AddParam("@Year", this.Year);
                this.TallySeasonID = data.NewID(true);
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

            if (this.TallySeasonID > 0)
            {
                //now make sure we have the quarter               
              ///  CMM.TallySeason tallySeason = CMM.TallySeason.Find(this.Month, this.Year);
             //   this.Update("TallyQuarterID", tallySeason.TallyQuarterID);

                return CMM.JSON.jsonWrite(true, this.TallySeasonID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        #endregion

        #region

        public static TallySeason[] List()
        {
            string localFunction = "TallySeason.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallySeason[] list = null;

            try
            {

                data.StoredProcedure = "TallySeason_Process";
                data.AddParam("@Type", "tally-season-list");
                dt = data.GetData(true, localFunction);
                list = new TallySeason[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallySeason();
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
        public static int MostRecentYear()
        {
            TallySeason[] monthYearList = TallySeason.List();

            return monthYearList[0].Year;
        }

        public static TallySeason[] GetMostRecent(TallySeason[] tallySeasonList, int numMostRecent)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < tallySeasonList.Length; counter++)
            {
                TallySeason tallySeason = tallySeasonList[counter];
                tallySeason.ValidRecord = false;

                if (checkCounter < numMostRecent)
                {

                    tallySeason.ValidRecord = true;
                    checkCounter++;
                }
            }
            tallySeasonList = Array.FindAll(tallySeasonList, x => x.ValidRecord == true);
            return tallySeasonList;
        }

        public static TallySeason[] GetSpecificSeason(TallySeason[] TallySeasonList, int tallySeasonID)
        {

            int checkCounter = 0;
            for (int counter = 0; counter < TallySeasonList.Length; counter++)
            {
                TallySeason TallySeason = TallySeasonList[counter];
                TallySeason.ValidRecord = false;

                if (TallySeason.TallySeasonID == tallySeasonID)
                {
                    TallySeason.ValidRecord = true;
                    checkCounter++;
                }

            }

            TallySeasonList = Array.FindAll(TallySeasonList, x => x.ValidRecord == true);
            return TallySeasonList;
        }
        public static TallySeason[] GetSeasonOverSeason(TallySeason[] tallySeasonList)
        {

            TallySeason mostRecentSeason = null; // GetMostRecent(tallySeasonList, 1);
            int currentMonth = mostRecentSeason.SeasonMonthID;
            int currentYear = mostRecentSeason.Year;
            int previousYear = currentYear - 1;

            for (int counter = 0; counter < tallySeasonList.Length; counter++)
            {
                TallySeason tallySeason = tallySeasonList[counter];
                tallySeason.ValidRecord = false;

                if ((tallySeason.Year == previousYear) && (tallySeason.SeasonMonthID == currentMonth))
                {
                    tallySeason.ValidRecord = true;
                }

                if ((tallySeason.Year == currentYear) && (tallySeason.SeasonMonthID == currentMonth))
                {
                    tallySeason.ValidRecord = true;
                }

            }

            tallySeasonList = Array.FindAll(tallySeasonList, x => x.ValidRecord == true);
            return tallySeasonList;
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

            string monthName = Functions.GetMonthName(this.SeasonMonthID);
            bookName = this.Year + "." + monthName;

            return bookName;
        }
        public static string GetYearBookName(int year, bool holidayBook, bool yearToDate, bool fullYear)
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
            string localFunction = "TallySeason.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            int[] yearList = null;

            try
            {

                data.StoredProcedure = "TallySeason_Process";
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
            string localFunction = "TallySeason.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            int[] yearList = null;

            try
            {

                data.StoredProcedure = "TallySeason_Process";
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
        public static int NumBooks(int TallySeasonID)
        {
            string localFunction = "TallySeason.NumBooks()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int numBooks = 0;

            try
            {

                data.StoredProcedure = "TallySeason_Process";
                data.AddParam("@Type", "tally-season-num-books");
                data.AddParam("@TallySeasonID", TallySeasonID);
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
        public static NielsenMarket[] MissingMarkets(int TallySeasonID)
        {
            NielsenMarket[] nielsenMarketList = NielsenMarket.ListTallyMarkets();

            TallyBook[] bookList = TallyBook.ListByMonthYear(TallySeasonID);

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                nielsenMarket.ValidRecord = false;

                for (int bookCounter = 0; bookCounter < bookList.Length; bookCounter++)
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

        public static TallySeason Find(TallySeason[] TallySeasonList, int TallySeasonID)
        {
            TallySeason findTallySeason = new TallySeason();

            for (int counter = 0; counter < TallySeasonList.Length; counter++)
            {
                TallySeason TallySeason = TallySeasonList[counter];
                if (TallySeason.TallySeasonID == TallySeasonID)
                {
                    return TallySeason;
                }
            }

            return findTallySeason;

        }

        public static TallySeason Find(TallySeason[] TallySeasonList, int month, int year)
        {
            TallySeason findTallySeason = new TallySeason();

            for (int counter = 0; counter < TallySeasonList.Length; counter++)
            {
                TallySeason tallySeason = TallySeasonList[counter];
                if ((tallySeason.SeasonMonthID == month) && (tallySeason.Year == year))
                {
                    return tallySeason;
                }
            }

            //if we get here we didn't find the station, so let's add it
        //    findTallySeason.Month = month;
            findTallySeason.Year = year;
            findTallySeason.Add();


            return findTallySeason;

        }

        #endregion
    }
}
