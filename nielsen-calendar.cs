
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CMM
{
    public class NielsenCalendar
    {
        /*************************************************************************/
        public const int MasterTableID = 573;
        /*************************************************************************/

        /*************************************************************************/
        /* VARIABLES */
        /*************************************************************************/
        #region
        public int NielsenCalendarID = 0;
        public int BookWeek = 0;
        public int BookMonth = 0;
        public int BookYear = 0;
        public string WeekStartDate = "";
        public string WeekEndDate = "";
        public string Group1ReleaseDate = "";
        public string Group2ReleaseDate = "";
        public string Group3ReleaseDate = "";
        public string Group4ReleaseDate = "";
        public string ReleaseDateChangeNotes = "";
        public bool T50Reconciled = false;  //11.21.25
        public bool FullBook = false; //1.24.26

        //for quarters - not importeed
        public int BookQuarter = 0;

        //for filtering
        public bool ValidRecord = false;

        //for MediaMonitorMeters
        public MediaMonitorMeter[] MediaMonitorMeterData = null;
        public MediaMonitorMeter[] MediaMonitorMeterDataFormat = null;

        public MediaMonitorFormat[] FormatList = null;
        public MediaMonitorMarket[] MarketList = null; //for the format report

        public int OriginalOrder = 0;

        //for weekly
        public double TotalMeterCount = 0;
        public double TotalMeterStationCount = 0;
        public double TotalMeterAverage = 0;

        //for the monthly average
        public double MonthlyMeterCount = 0;
        public double MonthlyMeterPanelistCount = 0;
        public double MonthlyMeterAverage = 0;

        //for iHeartGroup
        public double IHeartMediaTotalMeterCount = 0;
        public double IHeartMediaTotalMeterPercentage = 0;

        public double IHeartMediaTotal6Plus = 0;
        public double IHeartMediaTotal1834 = 0;
        public double IHeartMediaTotal1849 = 0;
        public double IHeartMediaTotal2554 = 0;
        public double IHeartMediaTotal6PlusPre = 0;
        public double IHeartMediaTotal1834Pre = 0;
        public double IHeartMediaTotal1849Pre = 0;
        public double IHeartMediaTotal2554Pre = 0;



        public MediaMonitorMeter.OwnerTotals[] OwnerMonthlyTotals = null;

        //other stuff
        public int NumRecords = 0;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        /*************************************************************************/
        /*  LOADERS
        /*************************************************************************/
        #region
        public NielsenCalendar()
        {
        }
        public NielsenCalendar(int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-information");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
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

        public NielsenCalendar(string singleDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-by-one-date");
                data.AddParam("@StartDate", singleDate);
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
        public NielsenCalendar(int bookYear, int bookMonth, int bookWeek)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-information-by-book");
                data.AddParam("@BookYear", bookYear);
                data.AddParam("@BookMonth", bookMonth);
                data.AddParam("@BookWeek", bookWeek);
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
        public NielsenCalendar(int bookYear, int bookMonth)
        {
            //this gets the FULL BOOK
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-information-by-full-book");
                data.AddParam("@BookYear", bookYear);
                data.AddParam("@BookMonth", bookMonth);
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
        public NielsenCalendar(string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar(date, date)";
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-by-start-end-date");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDAte", endDate);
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


        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LoadRecord/ADD/UPDATE
        /*************************************************************************/
        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NielsenCalendar.LoadRecord(" + function + ")";
            try
            {
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.BookMonth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookMonth", localFunction));
                this.BookWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookWeek", localFunction));
                this.BookYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookYear", localFunction));
                this.WeekStartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "WeekStartDate", localFunction));
                this.WeekEndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "WeekEndDate", localFunction));
                this.Group1ReleaseDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Group1ReleaseDate", localFunction));
                this.Group2ReleaseDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Group2ReleaseDate", localFunction));
                this.Group3ReleaseDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Group3ReleaseDate", localFunction));
                this.Group4ReleaseDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Group4ReleaseDate", localFunction));
                this.ReleaseDateChangeNotes = DatabaseConnect.DataRowField(row, "ReleaseDateChangeNotes", localFunction);
                this.T50Reconciled = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "T50Reconciled", localFunction));
                this.FullBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FullBook", localFunction));

                this.BookQuarter = this.GetQuarter();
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(NielsenCalendar.MasterTableID, fieldName, this.NielsenCalendarID, fieldValue);
        }
        public static void Update(int nielsenCalendarID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenCalendar calendar = new NielsenCalendar(nielsenCalendarID);
            calendar.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-add");
                data.AddParam("@BookYear", this.BookYear);
                data.AddParam("@BookMonth", this.BookMonth);
                data.AddParam("@BookWeek", this.BookWeek);
                this.NielsenCalendarID = data.NewID(true);

                if (this.NielsenCalendarID > 0)
                {
                    this.Update("WeekStartDate", this.WeekStartDate);
                    this.Update("WeekEndDate", this.WeekEndDate);
                    this.Update("Group1ReleaseDate", this.Group1ReleaseDate);
                    this.Update("Group2ReleaseDate", this.Group2ReleaseDate);
                    this.Update("Group3ReleaseDate", this.Group3ReleaseDate);
                    this.Update("Group4ReleaseDate", this.Group4ReleaseDate);
                    this.Update("ReleaseDateChangeNotes", this.ReleaseDateChangeNotes);

                    //if it's week 99, then make full book
                    if (this.BookWeek == 99)
                    {
                        this.Update("FullBook", true);
                    }
                }
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenCalendarID.ToString());
        }
        /*************************************************************************/
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* YEAR LIST */
        /*************************************************************************/
        #region
        public static int[] YearList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.YearList()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-year-list");
                dt = data.GetData(true, localFunction);
                list = new int[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookYear", localFunction));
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

            return list;

        }
        public static DropDownData[] YearDropDownList()
        {
            int[] yearList = YearList();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[yearList.Length];

            for (int counter = 0; counter < yearList.Length; counter++)
            {
                int year = yearList[counter];

                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = year.ToString();
                dropDownList[counter].DropDownDescription = year.ToString();
            }

            return dropDownList;

        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*     */
        /*************************************************************************/
        #region
        public static NielsenCalendar[] SetValidRecord(NielsenCalendar[] calendarList, bool validRecord)
        {
            for (int calendarCounter = 0; calendarCounter < calendarList.Length; calendarCounter++)
            {
                NielsenCalendar releaseCalendar = calendarList[calendarCounter];
                releaseCalendar.ValidRecord = validRecord;
            }

            return calendarList;
        }
        public static NielsenCalendar Find(NielsenCalendar[] calendarList, int nielsenCalendarID)
        {
            NielsenCalendar releaseCalendar = new NielsenCalendar();

            for (int counter = 0; counter < calendarList.Length; counter++)
            {
                NielsenCalendar checkCalendar = calendarList[counter];
                if (checkCalendar.NielsenCalendarID == nielsenCalendarID)
                {
                    return checkCalendar;
                }
            }

            return releaseCalendar;

        }
        public static NielsenCalendar Find(NielsenCalendar[] calendarList, int year, int month, int week)
        {
            NielsenCalendar releaseCalendar = new NielsenCalendar();

            for (int counter = 0; counter < calendarList.Length; counter++)
            {
                NielsenCalendar checkCalendar = calendarList[counter];
                if (checkCalendar.BookYear == year)
                {
                    if (checkCalendar.BookMonth == month)
                    {
                        if (checkCalendar.BookWeek == week)
                        {
                            return checkCalendar;
                        }
                    }
                }
            }

            return releaseCalendar;

        }
        public static DropDownData[] DropDownList(NielsenCalendar[] calendarList = null)
        {

            if (calendarList == null)
            {
                NielsenCalendar recentCalendar = CMM.MediaMonitorMeter.GetMostRecentNielsenDataCalendar();
                calendarList = NielsenCalendar.ListFromDate(recentCalendar.BookYear, recentCalendar.BookMonth, recentCalendar.BookWeek, 226);
            }
            DropDownData[] dropDownList = new DropDownData[calendarList.Length];
            int rowCounter = 0;

            for (int counter = 0; counter < calendarList.Length; counter++)
            {
                NielsenCalendar calendar = calendarList[counter];
                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = calendar.NielsenCalendarID.ToString();
                dropDownList[rowCounter].DropDownDescription = calendar.WriteCalendarDate();
                rowCounter++;
            }

            return dropDownList;


        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*  LIST MANIPULATION   */
        /*************************************************************************/
        #region
        public static NielsenCalendar[] OrderByYearDescMonthDescWeekAsc(NielsenCalendar[] calendarList)
        {
            //Used in BIN METER

            /*************************************************************************************************/
            //Remove FULL BOOK
            /*************************************************************************************************/
            calendarList = Array.FindAll(calendarList, x => x.BookWeek != 99);

            /*************************************************************************************************/
            //In order to do the demos we need to convert to a different order where it's not in Month/Week,
            //put in actual descdending order, so we can do easy refercnes back a month with the -4 idea
            /*************************************************************************************************/
            calendarList = calendarList.OrderByDescending(a => a.BookYear).ThenByDescending(a => a.BookMonth).ThenBy(a => a.BookWeek).ToList().ToArray();

            return calendarList;
        }
        public static NielsenCalendar[] OrderByYearDescMonthDescWeekDesc(NielsenCalendar[] calendarList)
        {
            //Used in BIN METER

            /*************************************************************************************************/
            //Remove FULL BOOK
            /*************************************************************************************************/
            calendarList = Array.FindAll(calendarList, x => x.BookWeek != 99);

            /*************************************************************************************************/
            //In order to do the demos we need to convert to a different order where it's not in Month/Week,
            //put in actual descdending order, so we can do easy refercnes back a month with the -4 idea
            /*************************************************************************************************/
            calendarList = calendarList.OrderByDescending(a => a.BookYear).ThenByDescending(a => a.BookMonth).ThenByDescending(a => a.BookWeek).ToList().ToArray();

            return calendarList;
        }
        public static NielsenCalendar[] RemoveFullBooks(NielsenCalendar[] calendarList)
        {
            calendarList = Array.FindAll(calendarList, x => x.BookWeek != 99);

            return calendarList;
        }
        #endregion
        /*************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.NielsenCalendar.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.NielsenCalendarID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /*************************************************************************/
        /*  LIST    */
        /*************************************************************************/
        #region

        public static NielsenCalendar[] List(int year)
        {
            //used in the intranet - Nielsen Calendar Page
            //Year = 0 gets all calendars
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.List()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-list");
                data.AddParam("@Year", year);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static NielsenCalendar[] ListDescendingWeekDescending()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.ListDescending()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-list-descending");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static NielsenCalendar[] ListDescendingWeekAscending()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.ListDescendingWeekAscending()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-list-descending-week-ascending");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static NielsenCalendar[] ListFromDate(int bookYear, int bookMonth, int bookWeek, int numBooks)
        {
            //get the full list
            NielsenCalendar[] calendarList = ListDescendingWeekDescending();


            //initialize all records
            for (int counter = 0; counter < calendarList.Length; counter++)
            {
                NielsenCalendar calendar = calendarList[counter];
                calendar.ValidRecord = false;
            }

            //now loop and try to find the current match
            bool recordFound = false;
            int recordCount = 0;
            for (int counter = 0; counter < calendarList.Length; counter++)
            {
                NielsenCalendar calendar = calendarList[counter];

                if (calendar.BookWeek != 99)
                {
                    if (!recordFound)
                    {
                        if ((calendar.BookYear == bookYear) && (calendar.BookMonth == bookMonth) && (calendar.BookWeek == bookWeek))
                        {
                            calendar.ValidRecord = true;
                            recordFound = true;
                            recordCount++;
                        }
                    }
                    else
                    {
                        calendar.ValidRecord = true;
                        recordCount++;
                        if ((recordCount >= numBooks) && (numBooks != 0))
                        {
                            break;
                        }
                    }
                }

            }

            //now filter out
            calendarList = Array.FindAll(calendarList, x => x.ValidRecord == true);

            return calendarList;

        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*  ???    */
        /*************************************************************************/
        public bool IsFullBook(string nothing)
        {
            //string nothign, is temporay, because I was getting two of the same IsFullBook
            if (this.BookWeek == 99)
            {
                return true;
            }

            if (this.BookWeek == 4)
            {
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(this.BookYear, this.BookMonth);
                string group1Date = CMM.Functions.cmm_date(nielsenCalendar.Group1ReleaseDate);
                group1Date = Functions.DateAdd(group1Date, "d", -1);

                int dateDiff = Functions.cmm_dateDiff(group1Date, Functions.Today(), "d");
                if (dateDiff <= 0)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool IsFullBook()
        {
            //get the current calendar
            CMM.NielsenCalendar nielsenCalendar = GetCurrentNielsenCalendar();

            //otherwise it's not a full book
            return nielsenCalendar.IsFullBook("");
        }

        public NielsenCalendar GetFullBookCalendarFromWeeklyBook()
        {
            //whatever the current calendard is, get the full book of that month/year
            //this is used on Connect
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(this.BookYear, this.BookMonth);
            return nielsenCalendar;
        }
        public static NielsenCalendar GetNielsenCalendarByWeekEndDate(string weekEndDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.GetNielsenCalendarByWeekEndDate";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-by-end-week");
                data.AddParam("@EndDate", weekEndDate);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;

        }

        public static NielsenCalendar GetWeeklyCalendarByDate(string groupDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.GetWeeklyCalendarByDate";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-by-single-date-weekly");
                data.AddParam("@StartDate", groupDate);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;

        }
        public static NielsenCalendar GetFullBookCalendarByDate(string groupDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.GetFullBookCalendarByDate";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-by-single-date-fullbook");
                data.AddParam("@StartDate", groupDate);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;

        }

        public static NielsenCalendar GetCurrentNielsenCalendar()
        {
            //this will look at the release date/time of group 1 and compare it to the nielsen calendar
            //if we are in week 4 then it's a full book
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(3); //New York

            string releaseDate = Functions.cmm_date(nielsenMarket.iHeartTrendReportSendTime);
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(releaseDate);

            return nielsenCalendar;

        }

        public int GetQuarter()
        {
            int quarter = -1;

            switch (this.BookMonth)
            {
                case 1:
                case 2:
                case 3:
                    quarter = 1;
                    break;
                case 4:
                case 5:
                case 6:
                    quarter = 2;
                    break;
                case 7:
                case 8:
                case 9:
                    quarter = 3;
                    break;
                case 10:
                case 11:
                case 12:
                    quarter = 4;
                    break;
            }

            return quarter;
        }
        public NielsenCalendar GetNextNielsenCalendar(bool checkWeeklyData)
        {
            //based on the current calendar, it will get the next calendar
            CMM.NielsenCalendar nextNielsenCalendar = new NielsenCalendar();

            //some initial variables
            int checkBookMonth = 0;
            int checkBookYear = 0;
            int checkBookWeek = 0;

            //if we are only looking for full books
            if (!checkWeeklyData)
            {
                switch (this.BookWeek)
                {
                    case 99:
                        switch (this.BookMonth)
                        {
                            case 13:
                                //if current book is holiday, then next month, is January (1)
                                //and increase the year
                                checkBookMonth = 1;
                                checkBookYear = this.BookYear + 1;
                                break;
                            default:
                                //increate the month
                                checkBookMonth = this.BookMonth + 1;
                                checkBookYear = this.BookYear;
                                break;
                        }
                        break;
                    default:
                        //if we are in weeklies, then we just want to return this months book
                        checkBookMonth = this.BookMonth;
                        checkBookYear = this.BookYear;
                        break;
                }
                

                //get the calendar and return it
                nextNielsenCalendar = new NielsenCalendar(checkBookYear, checkBookMonth);
                return nextNielsenCalendar;
            }
            
            //otherwise we are doing weekly
            switch (this.BookWeek)
            {
                case 3: //week 
                case 4:
                    //for weeks 3 and 4, we will go to the next MONTHS book
                    checkBookMonth = this.BookMonth;
                    checkBookYear = this.BookYear;
                    if (checkBookMonth == 13)
                    {
                        checkBookMonth = 1;
                        checkBookYear = this.BookYear + 1;
                    }
                    nextNielsenCalendar = new NielsenCalendar(checkBookYear, checkBookMonth);
                    break;
                default:
                    //otherwise, just increase the week for the current month
                    checkBookYear = this.BookYear;
                    checkBookMonth = this.BookMonth;
                    checkBookWeek = this.BookWeek + 1;
                    nextNielsenCalendar = new NielsenCalendar(checkBookYear, checkBookMonth, checkBookWeek);
                    break;
            }

            return nextNielsenCalendar;
        }
        public static NielsenCalendar GetLastFullBookNielsenCalendar()
        {
            CMM.NielsenCalendar nielsenCalendar = CMM.NielsenCalendar.LastFullBookCalendar();

            return nielsenCalendar;

        }
        public static NielsenCalendar GetPreviousCalendar(NielsenCalendar currentCalendar)
        {
            int calendarMonth = currentCalendar.BookMonth;
            int calendarYear = currentCalendar.BookYear;
            int calendarWeek = currentCalendar.BookWeek;

            //let's get the previous calendar so we can get data

            switch (calendarWeek)
            {
                case 1:
                    calendarWeek = 4;
                    calendarMonth--;
                    break;
                case 2:
                case 3:
                case 4:
                    calendarMonth--;
                    break;
            }

            if (calendarMonth == 0)
            {
                calendarMonth = 13;
                calendarYear--;
            }


                CMM.NielsenCalendar previousNielsenCalendar = new NielsenCalendar(calendarYear, calendarMonth, calendarWeek);
            

            return previousNielsenCalendar;
        }
        public static NielsenCalendar GetPreviousCalendar(NielsenCalendar currentCalendar, NielsenCalendar[] fullNielsenCalendarList = null)
        {
            int calendarMonth = currentCalendar.BookMonth;
            int calendarYear = currentCalendar.BookYear;
            int calendarWeek = currentCalendar.BookWeek;
            CMM.NielsenCalendar previousNielsenCalendar = new NielsenCalendar();

            //let's get the previous calendar so we can get data

            switch (calendarWeek)
            {
                case 1:
                    //for week 1, we don't have a previous calendar
                    return previousNielsenCalendar;
                case 2:
                case 3:
                case 4:
                    calendarWeek--;                    
                    break;
                case 99: //full book
                    calendarMonth--;
                    if (calendarMonth == 0)
                    {
                        calendarMonth = 13;
                        calendarYear--;
                    }
                    break;
            }

           
            if (fullNielsenCalendarList != null)
            {
                for (int calendarCounter = 0; calendarCounter < fullNielsenCalendarList.Length; calendarCounter++)
                {
                    CMM.NielsenCalendar fullNielsenCalendar = fullNielsenCalendarList[calendarCounter];

                    if (fullNielsenCalendar.BookYear == calendarYear)
                    {
                        if (fullNielsenCalendar.BookMonth == calendarMonth)
                        {
                            if (fullNielsenCalendar.BookWeek == calendarWeek)
                            {
                                return fullNielsenCalendar;
                            }
                        }
                    }
                }
            }
           
            return previousNielsenCalendar;
        }
        public static NielsenCalendar LastFullBookCalendar()
        {
            //used in iHeartTrends Validation
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.LastFullBookCalendar";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-last-full-book");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;
        }
        public static NielsenCalendar FullCalendarBasedOnEndDate(string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendar.CalendarBasedOnEndDate";
            NielsenCalendar currentCalendar = new NielsenCalendar();
            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-full-book-on-end-date");
                data.AddParam("@CheckDate", endDate);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    currentCalendar.LoadRecord(row, localFunction);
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

            return currentCalendar;
        }

        public static NielsenCalendar[] GetCalendarsBasedOnReleaseDate(string releaseDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.ListBetweenDates()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-list-by-release-date");
                data.AddParam("@CheckDate", releaseDate);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static NielsenCalendar[] ListBetweenDates(string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendar.ListBetweenDates()";

            try
            {

                data.StoredProcedure = "NielsenCalendar_Process";
                data.AddParam("@Type", "nielsen-calendar-between-start-end-date");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;

        }
        public static bool Has5Weeks()
        {
            //this will look at the release date/time of group 1 and compare it to the nielsen calendar
            //if we are in week 4 then it's a full book
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(3); //New York

            string releaseDate = Functions.cmm_date(nielsenMarket.iHeartTrendReportSendTime);
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(releaseDate);


            //let's see if therre is a week 5
            CMM.NielsenCalendar week5Calendar = new NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth, 5);

            if (week5Calendar.NielsenCalendarID > 0)
            {
                if (nielsenCalendar.BookWeek == 5)
                {
                    return true;
                }
            }


            return false;
        }
        public static bool Has5Weeks(NielsenCalendar nielsenCalendar)
        {
            //let's see if therre is a week 5
            CMM.NielsenCalendar week5Calendar = new NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth, 5);

            //if we fouind a week 5, then YES
            if (week5Calendar.NielsenCalendarID > 0)
            {
                return true;
            }


            return false;
        }
        /*************************************************************************/
        public static NielsenCalendar GetMostRecentFullBook()
        {
            //this will get the current calendar
            CMM.NielsenCalendar currentNielsenCalendar = GetCurrentNielsenCalendar();
            return GetMostRecentFullBook(currentNielsenCalendar);
        }
        public static NielsenCalendar GetMostRecentFullBook(NielsenCalendar nielsenCalendar)
        {
            CMM.NielsenCalendar fullBookCalendar = new NielsenCalendar();

            if (nielsenCalendar.BookWeek == 99)
            {
                return nielsenCalendar;
            }

            //if it's week 4 and we don't havea week 5, then it's a full book
            if (nielsenCalendar.BookWeek == 4)
            {
                CMM.NielsenCalendar week5Calendar = new CMM.NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth, 5);
                if (week5Calendar.NielsenCalendarID == 0)
                {
                    fullBookCalendar = new CMM.NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth);
                    return fullBookCalendar;
                }
            }
            
            int month = nielsenCalendar.BookMonth;
            int year = nielsenCalendar.BookYear;

            if (month == 1)
            {
                month = 13;
                year--;
            }
            else
            {
                month--;
            }

            fullBookCalendar = new NielsenCalendar(year, month);
            return fullBookCalendar;

        }
        /*************************************************************************/


        /*************************************************************************/
        /*  WRITE CALENDAR    */
        /*************************************************************************/
        #region
        public string WriteDateRange(int nielsenMarketID, bool includeYear = true)
        {
            string startDate = "";
            string endDate = "";
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    startDate = this.WeekStartDate;
                    endDate = this.WeekEndDate;
                    break;
                default:
                    CMM.TallyBook tallyBook = new CMM.TallyBook(nielsenMarketID, this.BookMonth, this.BookYear);
                    startDate = tallyBook.ReportPeriodStartDate;
                    endDate = tallyBook.ReportPeriodEndDate;
                    break;

            }
            string writeDateRange = WriteDateRange(startDate, endDate, includeYear);
            return writeDateRange;
        }
        public static string WriteDateRange(string startDate, string endDate, bool includeYear)
        {
            string writeDateRange = "";
            if (includeYear)
            {
                writeDateRange = Functions.cmm_date(startDate) + "-" + Functions.cmm_date(endDate);
            }
            else
            {
                int startMonth = Functions.GetMonthNumber(startDate);
                int startDay = Functions.GetDayOfMonth(startDate);
                string writeStartDate = Functions.cmm_leadingZeros(startMonth, 2) + "/" + Functions.cmm_leadingZeros(startDay, 2);

                int endMonth = Functions.GetMonthNumber(endDate);
                int endDay = Functions.GetDayOfMonth(endDate);
                string writeEndDate = Functions.cmm_leadingZeros(endMonth, 2) + "/" + Functions.cmm_leadingZeros(endDay, 2);

                writeDateRange = writeStartDate + "-" + writeEndDate;

            }

            return writeDateRange;
        }
        /*************************************************************************/

        /*************************************************************************/
        public string WriteCalendarFullDate(int nielsenMarketID = 3)
        {
            string calendarWrite = "";
            string monthName = "";
            string monthYearCombo = "";

            if (this.NielsenCalendarID == 0)
            {
                return "Not Known";
            }

            //get the market we are working with and the Diary Type
            //nielsenMarketID =3 = NEW YORK
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            int nielsenPPMDiaryTypeID = nielsenMarket.NielsenPPMDiaryTypeID;

            //based on the diary type, get the book name 
            monthName = CMM.NielsenPPMDiaryType.GetBookMonthName(nielsenPPMDiaryTypeID, this.BookMonth,false);

            //combine the year and month
            monthYearCombo = monthName + " " + this.BookYear;

            //based on the diary type, get the book name 
            switch (nielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region
                    switch (this.BookWeek)
                    {
                        case 99: //full book
                            calendarWrite = monthYearCombo;
//                            calendarWrite += " Full Book";
                            break;
                        default:
                            calendarWrite = monthYearCombo + " Week " + this.BookWeek;
                            break;
                    }
                    #endregion
                    break;
                default:
                    #region
                //for all others
                    calendarWrite = monthYearCombo;
                    #endregion
                    break;
            }

            //return the option
            return calendarWrite;
        }
        public string WriteCalendarQuarterDate(int nielsenMarketID = 3)
        {
            string calendarWrite = "";
            string monthName = "";
            string monthYearCombo = "";

            if (this.NielsenCalendarID == 0)
            {
                return "Not Known";
            }

            //get the market we are working with and the Diary Type
            //nielsenMarketID =3 = NEW YORK
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            int nielsenPPMDiaryTypeID = nielsenMarket.NielsenPPMDiaryTypeID;

            string quarterName = "";
            int quarterNumber = this.GetQuarter();

            quarterName = "Q" + quarterNumber;

            //combine the year and month
            calendarWrite = quarterName + "." + Functions.cmm_right(this.BookYear, 2);

            //return the option
            return calendarWrite;
        }


        public string WriteCalendarShortDate(int nielsenMarketID, bool shortMonth, bool monthThenYear, bool ignoreFullBook)
        {
            string calendarWrite = "";
            string monthName = "";
            string monthYearCombo = "";


            //if we don't have a nielsen market, then we will make it New York (3)
            if (nielsenMarketID == 0)
            {
                nielsenMarketID = 3;
            }

            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            int nielsenPPMDiaryTypeID = nielsenMarket.NielsenPPMDiaryTypeID;

            //based on the diary type, get the book name 
            monthName = CMM.NielsenPPMDiaryType.GetBookMonthName(nielsenPPMDiaryTypeID, this.BookMonth, shortMonth);

            //add the year on to it
            if (monthThenYear)
            {
                monthYearCombo = monthName + " " + Functions.cmm_right(this.BookYear, 2);
            }
            else
            {
                monthYearCombo = Functions.cmm_right(this.BookYear, 2) + "." + monthName;
            }

            //based on the diary type, get the book name 
            switch (nielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region

                    if (this.FullBook)
                    {
                        calendarWrite = monthYearCombo;

                        if (!ignoreFullBook)
                        {
                            calendarWrite += ".FB";
                        }
                    }
                    else
                    {
                        calendarWrite = monthYearCombo + ".W" + this.BookWeek;
                    }
                    #endregion
                    break;
                default:

                    #region
                    calendarWrite = monthYearCombo;
                    calendarWrite = monthYearCombo;
                    #endregion
                    break;
            }

            //return the option
            return calendarWrite;
        }
        public string WriteCalendarDate(int nielsenMarketID, bool shortMonth, bool monthThenYear, bool ignoreFullBook)
        {
            string calendarWrite = "";
            string monthName = "";
            string monthYearCombo = "";


            //if we don't have a nielsen market, then we will make it New York (3)
            if (nielsenMarketID == 0)
            {
                nielsenMarketID = 3;
            }

            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            int nielsenPPMDiaryTypeID = nielsenMarket.NielsenPPMDiaryTypeID;

            //based on the diary type, get the book name 
            monthName = CMM.NielsenPPMDiaryType.GetBookMonthName(nielsenPPMDiaryTypeID, this.BookMonth, shortMonth);

            //add the year on to it
            if (monthThenYear)
            {
                monthYearCombo = monthName + " " + Functions.cmm_right(this.BookYear, 2);
            }
            else
            {
                monthYearCombo = Functions.cmm_right(this.BookYear,2) + "." + monthName;
            }

            //based on the diary type, get the book name 
            switch (nielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region

                    if (this.FullBook)
                    {
                        calendarWrite = monthYearCombo;

                        if (!ignoreFullBook)
                        {
                            calendarWrite += ".FB";
                        }                       
                    }
                    else
                    {
                        calendarWrite = monthYearCombo + ".W" + this.BookWeek;
                    }
                    #endregion
                    break;
                default:
                
                    #region
                    calendarWrite = monthYearCombo;
                    calendarWrite = monthYearCombo;
                    #endregion
                    break;
            }

            //return the option
            return calendarWrite;
        }
        public string WriteCalendarDate()
        {
            return WriteCalendarDate(0, true, true, false);
        }
        /*************************************************************************/


        public string GetGroupDate(int groupNumber)
        {
            string groupDate = "N/A";

            switch (groupNumber)
            {
                case 1:
                    groupDate = this.Group1ReleaseDate;
                    break;
                case 2:
                    groupDate = this.Group2ReleaseDate;
                    break;
                case 3:
                    groupDate = this.Group3ReleaseDate;
                    break;
                case 4:
                    groupDate = this.Group4ReleaseDate;
                    break;
            }

            return groupDate;
        }
        public int GetGroupBasedOnDate(string releaseDate)
        {
            int groupNumber = 0;
            releaseDate = Functions.cmm_date(releaseDate);

            if (Functions.cmm_date(this.Group1ReleaseDate) == releaseDate)
            {
                return 1;
               
            }

            if (Functions.cmm_date(this.Group2ReleaseDate) == releaseDate)
            {
                return 2;

            }

            if (Functions.cmm_date(this.Group3ReleaseDate) == releaseDate)
            {
                return 3;

            }

            if (Functions.cmm_date(this.Group4ReleaseDate) == releaseDate)
            {
                return 4;

            }

            return groupNumber;
        }
        public bool GetGroupBasedOnDate(string releaseDate, int groupNumber)
        {
            releaseDate = Functions.cmm_date(releaseDate);

            switch (groupNumber)
            {
                case 1:
                    if (Functions.cmm_date(this.Group1ReleaseDate) == releaseDate)
                    {
                        return true;
                    }
                    break;
                        case 2:
                    if (Functions.cmm_date(this.Group2ReleaseDate) == releaseDate)
                    {
                        return true;
                    }
                    break;
                case 3:
                    if (Functions.cmm_date(this.Group3ReleaseDate) == releaseDate)
                    {
                        return true;
                    }
                    break;
                case 4:
                    if (Functions.cmm_date(this.Group4ReleaseDate) == releaseDate)
                    {
                        return true;
                    }
                    break;
            }
            
            return false;
        }

        public string TallyReportDateFileName(int nielsenMarketID = 0)
        {
            string reportDateName = "";
            string monthName = "";
            string monthYearCombo = "";
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region
                    monthName = CMM.Functions.GetMonthName(this.BookMonth);
                    monthYearCombo = monthName + " " + this.BookYear;

                    if (this.BookWeek == 99)
                    {
                        reportDateName = monthYearCombo + "-FB";
                    }
                    else
                    {
                        reportDateName = monthYearCombo + "-Wk" + this.BookWeek;
                    }
                    #endregion
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    #region
                    monthName = CMM.Functions.GetMonthName(this.BookMonth);
                    monthYearCombo = monthName + " " + this.BookYear;
                    reportDateName = monthYearCombo;
                    #endregion
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                
                    #region
                    switch (this.BookMonth)
                    {
                        case 6:
                            monthName = "Spring";
                            monthYearCombo = monthName + " " + this.BookYear;
                            reportDateName = monthYearCombo;
                            break;
                        case 12:
                            monthName = "Fall";
                            monthYearCombo = monthName + " " + this.BookYear;
                            reportDateName = monthYearCombo;
                            break;
                    }                   
                    #endregion
                    break;
            }

            return reportDateName;
        }
        /*************************************************************************/


       

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* CREATE CALENDAR */
        /*************************************************************************/
        #region
        public static void CreateCalendar(int year, string firstDate)
        {

            bool firstRecord = true;
            string weekEndDate = "";
            string weekStartDate = "";

            string monthStartDate = "";

            for (int monthCounter = 1; monthCounter <= 13; monthCounter++)
            {
                for (int weekCounter = 1; weekCounter <= 4; weekCounter++)
                {
                    string group1ReleaseDate = "";
                    string group2ReleaseDate = "";
                    string group3ReleaseDate = "";
                    string group4ReleaseDate = "";

                    if (firstRecord)
                    {
                        firstRecord = false;
                        weekStartDate = firstDate;
                        weekEndDate = Functions.DateAdd(weekStartDate, "d", 6);
                    }
                    else
                    {
                        weekStartDate = Functions.DateAdd(weekEndDate, "d", 1);
                        weekEndDate = Functions.DateAdd(weekStartDate, "d", 6);
                    }

                    if (weekCounter==1)
                    {
                        monthStartDate = weekStartDate;
                    }

                    NielsenCalendar addCalendar = new NielsenCalendar();
                    addCalendar.BookMonth = monthCounter;
                    addCalendar.BookYear = year;
                    addCalendar.BookWeek = weekCounter;
                    addCalendar.WeekStartDate = weekStartDate;
                    addCalendar.WeekEndDate = weekEndDate;

                    group1ReleaseDate = Functions.DateAdd(weekEndDate, "d", 16);
                    group2ReleaseDate = Functions.DateAdd(group1ReleaseDate, "d", 3);
                    group3ReleaseDate = Functions.DateAdd(group2ReleaseDate, "d", 1);
                    group4ReleaseDate = Functions.DateAdd(group3ReleaseDate, "d", 1);

                    addCalendar.Group1ReleaseDate = group1ReleaseDate;
                    addCalendar.Group2ReleaseDate = group2ReleaseDate;
                    addCalendar.Group3ReleaseDate = group3ReleaseDate;
                    addCalendar.Group4ReleaseDate = group4ReleaseDate;
                    addCalendar.Add();


                    //add the full book
                    if (addCalendar.BookWeek == 4)
                    {
                        addCalendar = new NielsenCalendar();
                        addCalendar.BookMonth = monthCounter;
                        addCalendar.BookYear = year;
                        addCalendar.BookWeek = 99; //FULL BOOK

                        //dionx - get week 1 start date
                        addCalendar.WeekStartDate = monthStartDate;
                        addCalendar.WeekEndDate = weekEndDate;

                        group1ReleaseDate = Functions.DateAdd(group1ReleaseDate, "d", 3); //group 4 is friday, this moves to onday
                        group2ReleaseDate = Functions.DateAdd(group1ReleaseDate, "d", 1);
                        group3ReleaseDate = Functions.DateAdd(group2ReleaseDate, "d", 1);
                        group4ReleaseDate = Functions.DateAdd(group3ReleaseDate, "d", 1);


                        addCalendar.Group1ReleaseDate = group1ReleaseDate;
                        addCalendar.Group2ReleaseDate = group2ReleaseDate;
                        addCalendar.Group3ReleaseDate = group3ReleaseDate;
                        addCalendar.Group4ReleaseDate = group4ReleaseDate;
                        addCalendar.Add();

                    }

                }


            }

        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* TALLY COMPUTATIONS */
        /*************************************************************************/
        #region
        public static NielsenCalendar[] LastNumberOfCalendars(NielsenCalendar[] masterNielsenCalendarList, CMM.TallyReportGroupBook tallyReportGroupBook)
        {
            bool includeHolidayBook = tallyReportGroupBook.IncludeHolidayBook;
            int numCalendarsToKeep = tallyReportGroupBook.NumBooks;
            bool includeWeekly = false;
            bool lastYearMonth = false;
            int tagCalendarCounter = 0;
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();
            CMM.NielsenCalendar secondCaledar = new NielsenCalendar();
            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);

            switch (tallyReportGroupBook.WeeklyDataOption)
            {
                case 0:
                    includeWeekly = false;
                    break;
                case 1: //Weekly Data + Current Month
                    includeWeekly = true;
                    break;               
            }


            //if we don't want holiday books, filter them out
            if (!includeHolidayBook)
            {
                nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookMonth != 13);
            }

            if (!includeWeekly)
            {
                nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);
            }


            //initiliaze and get the first calendar in the list
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;

                //get the first calendar, so we can decided if we need to keep weekly
                if (firstCalendar.NielsenCalendarID == 0)
                {
                    firstCalendar = nielsenCalendar;
                }
            }

            //do wthe weeklyies
            if (includeWeekly)
            {
                for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                    if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                    {
                        if (nielsenCalendar.BookYear == firstCalendar.BookYear)
                        {
                            nielsenCalendar.ValidRecord = true;
                        }
                    }

                }
            }

            if (lastYearMonth)
            {
                int previousYear = firstCalendar.BookYear - 1;
                for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                    if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                    {
                        if (nielsenCalendar.BookYear == previousYear)
                        {
                            if (nielsenCalendar.BookWeek == 99)
                            {
                                nielsenCalendar.ValidRecord = true;
                            }
                        }
                    }

                }
            }


            if ((firstCalendar.BookWeek != 99) && (includeWeekly))
            {
                numCalendarsToKeep--;
            }
            //only check number of books, based on full books
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                if (nielsenCalendar.BookWeek == 99)
                {
                    tagCalendarCounter++;
                    if (tagCalendarCounter <= numCalendarsToKeep)
                    {
                        nielsenCalendar.ValidRecord = true;
                    }
                }
            }
            


            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }
        public static NielsenCalendar[] LastNumberOfCalendars(NielsenCalendar[] masterNielsenCalendarList, int numBooks, bool includeHolidayBook, int weeklyDataOption)
        {
            bool lastYearMonth = false;
            int tagCalendarCounter = 0;
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();
            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);


            //if we don't want holiday books, filter them out
            if (!includeHolidayBook)
            {
                nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookMonth != 13);
            }

            if (weeklyDataOption == CMM.TallyReportGroupBook.WEEKLY_DATA_OPTION_NONE)
            {
                nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);
            }

            //initiliaze and get the first calendar in the list
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;

                //get the first calendar, so we can decided if we need to keep weekly
                if (firstCalendar.NielsenCalendarID == 0)
                {
                    firstCalendar = nielsenCalendar;
                }
            }

            if (lastYearMonth)
            {
                int previousYear = firstCalendar.BookYear - 1;
                for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                    if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                    {
                        if (nielsenCalendar.BookYear == previousYear)
                        {
                            if (nielsenCalendar.BookWeek == 99)
                            {
                                nielsenCalendar.ValidRecord = true;
                            }
                        }
                    }

                }
            }
            
            //only check number of books, based on full books
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                tagCalendarCounter++;
                if (tagCalendarCounter <= numBooks)
                {
                    nielsenCalendar.ValidRecord = true;
                }
            }



            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }

        public static CMM.TallyReport.Quarters[] LastNumberOfQuarters(NielsenCalendar[] masterNielsenCalendarList, CMM.TallyReportGroupBook tallyReportGroupBook)
        {
            int numQuartersToKeep = tallyReportGroupBook.NumBooks;

            //get rid of HOLIDAY BOOK and only get FULL BOOK
            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookMonth != 13);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);

            //initialize the quarter list
            CMM.TallyReport.Quarters[] quarterList = new TallyReport.Quarters[0];

            //loop through all the calendars and create a quarter list
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                quarterList = CMM.TallyReport.Quarters.AddQuarter(quarterList, nielsenCalendar.BookQuarter, nielsenCalendar.BookYear);
            }

            //now loop through all the quarters and keep as many as we got
            int quarterCounter = 0;
            for (int counter = 0; counter < quarterList.Length; counter++)
            {
                TallyReport.Quarters quarter = quarterList[counter];
                quarter.ValidRecord = false;

                if (quarterCounter < numQuartersToKeep)
                {
                    quarter.ValidRecord = true;
                    quarterCounter++;
                }
            }

            //keep on the quarters we want
            quarterList = Array.FindAll(quarterList, x => x.ValidRecord);
            
            //now for each quarter add the calendars
            for (int counter = 0; counter <quarterList.Length; counter++)
            {
                CMM.TallyReport.Quarters quarter = quarterList[counter];
                quarter.InitializeCalendars();
                quarter.AddCalendars(nielsenCalendarList);
            }

            return quarterList;
        }
        public static CMM.TallyReport.Quarters[] GetBackToBackQuarters(NielsenCalendar[] masterNielsenCalendarList, CMM.TallyReportGroupBook tallyReportGroupBook)
        {
            int numQuartersToKeep = tallyReportGroupBook.NumBooks;

            //get rid of HOLIDAY BOOK and only get FULL BOOK
            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookMonth != 13);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);

            //initialize the quarter list
            CMM.TallyReport.Quarters[] quarterList = new TallyReport.Quarters[0];                        
            if (nielsenCalendarList.Length > 0)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[0];
                
                int bookQuarter = nielsenCalendar.BookQuarter;
                int bookYear = nielsenCalendar.BookYear;
                quarterList = CMM.TallyReport.Quarters.AddQuarter(quarterList, bookQuarter, bookYear);


                //setup the second one
                bookQuarter--;
                if (bookQuarter == 0)
                {
                    bookQuarter = 4;
                    bookYear--;
                }

                quarterList = CMM.TallyReport.Quarters.AddQuarter(quarterList, bookQuarter, bookYear);

            }

            //now for each quarter add the calendars
            for (int counter = 0; counter < quarterList.Length; counter++)
            {
                CMM.TallyReport.Quarters quarter = quarterList[counter];
                quarter.InitializeCalendars();
                quarter.AddCalendars(nielsenCalendarList);
            }

            return quarterList;
        }
        public static CMM.TallyReport.Quarters[] GetYearOverYearQuarters(NielsenCalendar[] masterNielsenCalendarList, CMM.TallyReportGroupBook tallyReportGroupBook)
        {
            int numQuartersToKeep = tallyReportGroupBook.NumBooks;

            //get rid of HOLIDAY BOOK and only get FULL BOOK
            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookMonth != 13);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);

            //initialize the quarter list
            CMM.TallyReport.Quarters[] quarterList = new TallyReport.Quarters[0];            
            if (nielsenCalendarList.Length > 0)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[0];
                int bookQuarter = nielsenCalendar.BookQuarter;
                int bookYear = nielsenCalendar.BookYear;
                quarterList = CMM.TallyReport.Quarters.AddQuarter(quarterList, bookQuarter, bookYear);

                //setup the second one
                bookYear--;
                quarterList = CMM.TallyReport.Quarters.AddQuarter(quarterList, bookQuarter, bookYear);


            }

            //now for each quarter add the calendars
            for (int counter = 0; counter < quarterList.Length; counter++)
            {
                CMM.TallyReport.Quarters quarter = quarterList[counter];
                quarter.InitializeCalendars();
                quarter.AddCalendars(nielsenCalendarList);
            }

            return quarterList;
        }


        public static NielsenCalendar[] GetBackToBackBooks(NielsenMarket nielsenMarket, NielsenCalendar[] masterNielsenCalendarList)
        {
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();

            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);
            nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.BookWeek == 99);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    //nothing to do
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                    {
                        CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                        nielsenCalendar.ValidRecord = false;

                        //only keep currentcy months
                        switch (nielsenCalendar.BookMonth)
                        {
                            case 3:
                            case 6:
                            case 9:
                            case 12:
                                nielsenCalendar.ValidRecord = true;
                                break;
                        }

                    }
                    nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);

                    break;

            }

            //initiliae
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;                
            }

            if (nielsenCalendarList.Length >= 2)
            {
                nielsenCalendarList[0].ValidRecord = true;
                nielsenCalendarList[1].ValidRecord = true;

            }

            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }

        public static NielsenCalendar[] GetYearOverYearBooks(NielsenMarket nielsenMarket, NielsenCalendar[] masterNielsenCalendarList, CMM.TallyReportGroup tallyReportGroup, CMM.TallyReportGroupBook tallyReportGroupBook)
        {
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();

            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    //nothing to do
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                    {
                        CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                        nielsenCalendar.ValidRecord = false;

                        //only keep currentcy months
                        switch (nielsenCalendar.BookMonth)
                        {
                            case 3:
                            case 6:
                            case 9:
                            case 12:
                                nielsenCalendar.ValidRecord = true;
                                break;
                        }

                    }
                    nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                    break;

            }


            //if it's not none, then we have to get rid of WEEKS
            if (tallyReportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
            {
               nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);
            }

            //initiliae
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;

                //get the first calendar, so we can decided if we need to keep weekly
                if (firstCalendar.NielsenCalendarID == 0)
                {
                    firstCalendar = nielsenCalendar;
                    nielsenCalendar.ValidRecord = true;                    
                }
            }

            int previousYear = firstCalendar.BookYear - 1;
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                {
                    if (nielsenCalendar.BookYear == previousYear)
                    {
                        if (nielsenCalendar.BookWeek == 99)
                        {
                            nielsenCalendar.ValidRecord = true;
                        }
                    }
                }

            }

            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }
        public static NielsenCalendar[] GetYearOverYearBooks(NielsenMarket nielsenMarket, NielsenCalendar[] masterNielsenCalendarList)
        {
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();

            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);

            switch (nielsenMarket.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    //nothing to do
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                    {
                        CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                        nielsenCalendar.ValidRecord = false;

                        //only keep currentcy months
                        switch (nielsenCalendar.BookMonth)
                        {
                            case 3:
                            case 6:
                            case 9:
                            case 12:
                                nielsenCalendar.ValidRecord = true;
                                break;
                        }

                    }
                    nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                    break;

            }


            //initiliae
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;

                //get the first calendar, so we can decided if we need to keep weekly
                if (firstCalendar.NielsenCalendarID == 0)
                {
                    firstCalendar = nielsenCalendar;
                    nielsenCalendar.ValidRecord = true;
                }
            }

            int previousYear = firstCalendar.BookYear - 1;
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                {
                    if (nielsenCalendar.BookYear == previousYear)
                    {
                        if (nielsenCalendar.BookWeek == 99)
                        {
                            nielsenCalendar.ValidRecord = true;
                        }
                    }
                }

            }

            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }

        public static NielsenCalendar[] GetLastYearCurrentBook(CMM.NielsenMarket nielsenMarket, NielsenCalendar[] masterNielsenCalendarList)
        {
            int findMonth = 0;
            int findYear = 0;
            
            CMM.NielsenCalendar firstCalendar = new NielsenCalendar();

            CMM.NielsenCalendar[] nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.NielsenCalendarID > 0);


            //initiliae
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;

                //get the first calendar, so we can decided if we need to keep weekly
                switch (nielsenMarket.NielsenPPMDiaryTypeID)
                {
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                        #region
                        if (firstCalendar.NielsenCalendarID == 0)
                        {
                            firstCalendar = nielsenCalendar;
                            nielsenCalendar.ValidRecord = false;
                        }
                        #endregion
                        break;
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                        #region
                        findMonth = 0;
                        findYear = 0;

                        switch (nielsenCalendar.BookMonth)
                        {
                            case 1:
                            case 2:
                            case 3:
                                findMonth = 3;
                                findYear = nielsenCalendar.BookYear;
                                break;
                            case 4:
                            case 5:
                            case 6:
                                findMonth = 6;
                                findYear = nielsenCalendar.BookYear;
                                break;
                            case 7:
                            case 8:
                            case 9:
                                findMonth = 9;
                                findYear = nielsenCalendar.BookYear;
                                break;
                            case 10:
                            case 11:
                            case 12:
                                findMonth = 12;
                                findYear = nielsenCalendar.BookYear;
                                break;
                        }

                        if (firstCalendar.NielsenCalendarID == 0)
                        {
                            firstCalendar = new CMM.NielsenCalendar(findYear, findMonth, 99);
                        }
                        #endregion
                        break;
                    
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                        #region
                        findMonth = nielsenCalendar.BookMonth;
                        findYear = nielsenCalendar.BookYear;

                        if (firstCalendar.NielsenCalendarID == 0)
                        {
                            firstCalendar = new CMM.NielsenCalendar(findYear, findMonth, 99);
                        }
                        #endregion
                        break;
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                        #region
                        findMonth = nielsenCalendar.BookMonth;
                        findYear = nielsenCalendar.BookYear;

                        if (firstCalendar.NielsenCalendarID == 0)
                        {
                            firstCalendar = new CMM.NielsenCalendar(findYear, findMonth, 99);

                            
                        }


                        #endregion
                        break;
                }

            }

            nielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.BookWeek == 99);


            int previousYear = firstCalendar.BookYear - 1;
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                if (nielsenCalendar.BookMonth == firstCalendar.BookMonth)
                {
                    if (nielsenCalendar.BookYear == previousYear)
                    {
                        nielsenCalendar.ValidRecord = true;

                    }
                }
            }

            

            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);
            return nielsenCalendarList;
        }

        
       
        #endregion



        public class DiaryCalendar
        {

            public DiaryCalendar() { }

            public static void UploadCalendar(string fileName)
            {
                string fullPath = Globals.TemporaryProcessingPath();
                fullPath += fileName;

                FileInfo fileInfo = new FileInfo(fullPath);
                string newFileName = "";
                if (fileInfo.Extension == ".csv")
                {
                    newFileName = CMM.CMMExcel.ConvertCSVtoXLSX(fullPath);
                }
                else
                {
                    newFileName = fullPath;
                }

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: newFileName);
                cmmExcel.SetCurrentWorksheet(0);
                
                int headerRow = 0;
                for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                {
                    string rowData = cmmExcel.GetCellData(rowIndex, 0);

                    rowData = Functions.LowerCase(rowData);

                    if (rowData == "market")
                    {
                        headerRow = rowIndex;
                        break;
                    }
                   
                }

                NielsenMarket[] nielsenMarketList = NielsenMarket.List();
                CMM.Market[] cmmMarketList = CMM.Market.List();

                headerRow++;
                for (int rowIndex = headerRow; rowIndex < 1000; rowIndex++)
                {
                    string marketName = cmmExcel.GetCellData( rowIndex, 0);
                    string marketCode = cmmExcel.GetCellData(rowIndex, 1);
                    marketCode = Functions.cmm_leadingZeros(marketCode, 3);
                    string releaseDate = cmmExcel.GetCellData(rowIndex, 4);

                    //if we have data
                    if (!string.IsNullOrEmpty(marketName))
                    {
                        NielsenMarket nielsenMarket = NielsenMarket.Find(nielsenMarketList, marketCode);

                        if (nielsenMarket.NielsenMarketID != 0)
                        {
                            string actualReleaseDate = CMM.IHeartTrendReports.MasterReports.ComputeNextRunDate(nielsenMarket, releaseDate, cmmMarketList);
                            nielsenMarket.Update("iHeartTrendReportSendTime", actualReleaseDate);
                        }
                        else
                        {
                            Console.WriteLine(marketName + " : " + marketCode);
                        }
                    }

                }

            }
        }
    }
}
