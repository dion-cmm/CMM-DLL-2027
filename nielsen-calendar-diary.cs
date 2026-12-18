
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class NielsenCalendarDiary
    {
        /*************************************************************************/
        public const int MasterTableID = 654;
        /*************************************************************************/

        /*************************************************************************/
        /* VARIABLES */
        /*************************************************************************/
        #region
        public int NielsenCalendarDiaryID = 0;
        public int NielsenCalendarID = 0;
        public int NielsenMarketID = 0;
        public string ReleaseDateTime = "";
        public string DateAdded = "";

        //for filtering
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        /*  LOADERS
        /*************************************************************************/
        #region
        public NielsenCalendarDiary()
        {
        }
        public NielsenCalendarDiary(int nielsenCalendarDiaryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendarDiary(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendarDiary_Process";
                data.AddParam("@Type", "nielsen-calendar-diary-information");
                data.AddParam("@NielsenCalendarDiaryID", nielsenCalendarDiaryID);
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
        public NielsenCalendarDiary(int nielsenCalendarID, int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenCalendarDiary(int)";
            try
            {

                data.StoredProcedure = "NielsenCalendarDiary_Process";
                data.AddParam("@Type", "nielsen-calendar-diary-information-by-calendar-market");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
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
            string localFunction = "NielsenCalendarDiary.LoadRecord(" + function + ")";
            try
            {
                this.NielsenCalendarDiaryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarDiaryID", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.ReleaseDateTime = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ReleaseDateTime", localFunction));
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
            CMM.Data.UpdateField(NielsenCalendarDiary.MasterTableID, fieldName, this.NielsenCalendarDiaryID, fieldValue);
        }
        public static void Update(int nielsenCalendarDiaryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenCalendarDiary calendar = new NielsenCalendarDiary(nielsenCalendarDiaryID);
            calendar.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenCalendarDiary_Process";
                data.AddParam("@Type", "nielsen-calendar-diary-add");
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@ReleaseDateTime", this.ReleaseDateTime);
                this.NielsenCalendarDiaryID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenCalendarDiaryID.ToString());
        }
        /*************************************************************************/
        #endregion


        public static string NextDataReleaseForDiary(int nielsenMarketID, CMM.Market[] cmmMarketList = null)
        {
            if (cmmMarketList == null)
            {
                cmmMarketList = CMM.Market.List();
            }

            NielsenCalendarDiary nielsenCalendarDiary = NextReleaseCalendarForDiary(nielsenMarketID);

            string releaseDateTime = nielsenCalendarDiary.ReleaseDateTimeForDiary(cmmMarketList);

            return releaseDateTime;
        }
        public string ReleaseDateTimeForDiary(CMM.Market[] cmmMarketList = null)
        {
            

            if (cmmMarketList == null)
            {
                cmmMarketList = CMM.Market.List();
            }

            CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, this.NielsenMarketID);

            string releaseDate = this.ReleaseDateTime;
            int year = Functions.GetYear(releaseDate);
            int month = Functions.GetMonthNumber(releaseDate);
            int day = Functions.GetDayOfMonth(releaseDate);
            DateTime dateTime = new DateTime();
            string releaseDateTime = "";

            int hour = 12;
            CMM.TimeZone timeZone = new TimeZone(cmmMarket.TimeZoneID);
            int hourDifference = TimeZone.GetHoursBehindBasedOnEastern(cmmMarket);

            if (cmmMarket.TimeZoneID != 0)
            {
                hour = hour + hourDifference;
                dateTime = new DateTime(year, month, day, hour, 0, 0);
                releaseDateTime = dateTime.ToString();
            }
            else
            {
                releaseDateTime = "Unavailable";
            }

            return releaseDateTime;
        }
        public static NielsenCalendarDiary NextReleaseCalendarForDiary(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendarDiary releaseCalendar = new NielsenCalendarDiary();
            string localFunction = "NielsenMarket.NextReleaseCalendarForDiary()";

            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-next-release-date-by-diary-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    releaseCalendar = new NielsenCalendarDiary();
                    releaseCalendar.LoadRecord(row, localFunction);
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

            return releaseCalendar;
        }
        public static NielsenCalendarDiary[] ListByDate(string releaseDate)
        {
            //used in the intranet - Nielsen Calendar Page
            //Year = 0 gets all calendars
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendarDiary[] list = null;
            int counter = 0;
            string localFunction = "NielsenCalendarDiary.ListByDate()";

            try
            {

                data.StoredProcedure = "NielsenCalendarDiary_Process";
                data.AddParam("@Type", "nielsen-calendar-diary-list-by-release-date");
                data.AddParam("@ReleaseDateTime", releaseDate);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendarDiary[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendarDiary();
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
        /*************************************************************************/
        /* Process the Excel Files
        /* This is called from the API for check For New Tally Books
        /*************************************************************************/

        public static void ProcessFiles()
        {
            //****************************************************************************
            //Get The Drop Folder Location
            //****************************************************************************
            string folderLocation = CMM.GlobalSettings.GetValue(469);

            //****************************************************************************
            //get the location of where to put the files after successfully processing
            //make sure the folder exists
            //****************************************************************************
            string processedLocation = folderLocation + "processed\\";
            Functions.DirectoryCreate(processedLocation);

            //****************************************************************************
            //get the location of where to put the files after successfully processing
            //make sure the folder exists
            //****************************************************************************
            string badFileLocation = folderLocation + "bad_file\\";
            Functions.DirectoryCreate(badFileLocation);


            //****************************************************************************
            //get list of all files in the folder with the proper extiension
            //****************************************************************************
            string[] fileEntries = Directory.GetFiles(folderLocation, "*.csv");
            for (int counter = 0; counter < fileEntries.Length; counter++)
            {
                foreach (string fullFileName in fileEntries)
                {
                    FileInfo fileInfo = new FileInfo(fullFileName);
                    string fileName = fileInfo.Name;

                    try
                    {

                        CMM.CMMExcel.ConvertCSVtoXLSX(fileInfo.FullName);
                        Functions.FileRemove(fileInfo.FullName);
                    }
                    finally
                    {

                    }
                }
            }


            //****************************************************************************
            //get list of all files in the folder with the proper extiension
            //****************************************************************************
            fileEntries = Directory.GetFiles(folderLocation, "*.xlsx");

            //****************************************************************************
            //loop through each file, one at a time and process the file
            //****************************************************************************
            foreach (string fullFileName in fileEntries)
            {
                FileInfo fileInfo = new FileInfo(fullFileName);
                string fileName = fileInfo.Name;

                bool processSuccess = true;
                string errorMessage = "";
                string copyFullPath = "";

                if (fileInfo.Exists)
                {
                    errorMessage = ProcessFile(fullFileName);
                    if (string.IsNullOrEmpty(errorMessage))
                    {
                        processSuccess = true;
                    }
                    else
                    {
                        processSuccess = false;
                    }

                    if (processSuccess)
                    {
                        copyFullPath = processedLocation + fileName;
                        Functions.FileCopy(fullFileName, copyFullPath, true);
                    }

                    if (!processSuccess)
                    {
                        copyFullPath = badFileLocation + fileName;
                        Functions.FileCopy(fullFileName, copyFullPath, true);

                        CMM.Email cmmEmail = new Email(Email.INTRANET, 362);
                        cmmEmail.EmailRequestID = 227;
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[FILENAME]", fileName);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[ERROR_MESSAGE]", errorMessage);
                        cmmEmail.Send();
                    }
                }                                           
            }
        }
        public static string ProcessFile(string fullFilePath)
        {
            /************************************************************************************************/
            /* Variables */
            /************************************************************************************************/
            int headerRow = -1;
            int marketNameColumn = -1;
            int marketCodeColumn = -1;
            int releaseDateColumn = -1;
            int surveyColumn = -1;
            string errorLog = "";

            /************************************************************************************************/
            /* get market list for processing later, but filter out only those market*/
            /************************************************************************************************/
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            /************************************************************************************************/
            /* setup a refernce to the Excel Class and then open file and worksheet to work with */
            /************************************************************************************************/
            CMM.CMMExcel cmmExcel = new CMMExcel();
            cmmExcel.OpenFile(fullFilePath);
            GrapeCity.Documents.Excel.IWorksheet workSheet = cmmExcel.CMMWorkbook.Worksheets[0];

            /************************************************************************************************/
            /* find the header row */
            /************************************************************************************************/
            for (int rowCounter = 0; rowCounter < workSheet.Rows.Count; rowCounter++)
            {
                string cellData = Functions.cmm_cstr(workSheet.Cells[rowCounter, 0].Value);

                if (cellData == "Market")
                {
                    headerRow = rowCounter;
                    break;
                }
            }

            /************************************************************************************************/
            /* find the column numbers for data we need */
            /************************************************************************************************/
            for (int columnCounter = 0; columnCounter < workSheet.Columns.Count; columnCounter++)
            {
                string cellData = Functions.cmm_cstr(workSheet.Cells[headerRow, columnCounter].Value);

                switch (cellData)
                {
                    case "Market":
                        marketNameColumn = columnCounter;
                        break;
                    case "Market Code":
                        marketCodeColumn = columnCounter;
                        break;
                    case "Date":
                        releaseDateColumn = columnCounter;
                        break;
                    case "Survey":
                        surveyColumn = columnCounter;
                        break;
                }

                /************************************************************************************************/
                /* if we have a value for everything then we are done */
                /************************************************************************************************/
                if ((marketNameColumn > -1) && (marketCodeColumn > -1) && (releaseDateColumn > -1) && (surveyColumn > -1))
                {
                    break;
                }

            }

            /************************************************************************************************/
            /* now get the information for each market */
            /************************************************************************************************/
            for (int rowCounter = (headerRow + 1); rowCounter < workSheet.Rows.Count; ++rowCounter)
            {
                bool isValid = true;
                CMM.Market cmmMarket = new CMM.Market();
                int bookMonth = 0;
                int bookYear = 0;
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();


                /************************************************************************************************/
                /* get the data we need */
                /************************************************************************************************/
                string marketCode = Functions.cmm_cstr(workSheet.Cells[rowCounter, marketCodeColumn].Value);
                string releaseDate = Functions.cmm_date(workSheet.Cells[rowCounter, releaseDateColumn].Value);
                string surveyName = Functions.cmm_cstr(workSheet.Cells[rowCounter, surveyColumn].Value);
                string marketName = Functions.cmm_cstr(workSheet.Cells[rowCounter, marketNameColumn].Value);
                if (string.IsNullOrEmpty(marketName))
                {
                    /************************************************************************************************/
                    /* if we don't have a market then we are done */
                    /************************************************************************************************/
                    break;
                }

                /************************************************************************************************/
                /* Find the Market, and if it doesn't log the report */
                /************************************************************************************************/
                CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, marketCode);
                if (nielsenMarket.NielsenMarketID == 0)
                {
                    errorLog += "Can't Find Market: " + marketName + "<br>";
                    isValid = false;
                }

                /************************************************************************************************/
                /* See if it's a iHM Market */
                /************************************************************************************************/
                if (isValid)
                {
                    if (!nielsenMarket.IHeartMarket)
                    {
                        isValid = false;
                        //don't need a message, we just won't process this market
                    }
                }

                /************************************************************************************************/
                /* See if we got a valid date */
                /************************************************************************************************/
                if ((string.IsNullOrEmpty(releaseDate)) && (isValid))
                {
                    errorLog += "Invalid Release Date For Market: " + marketName + "<br>";
                    isValid = false;
                }

                /************************************************************************************************/
                /* get the CMM Market and check if we have a time zone for the market*/
                /************************************************************************************************/
                if (isValid)
                {
                    cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                    if (cmmMarket.TimeZoneID == 0)
                    {
                        errorLog += "Can't Find Time Zone For: " + marketName + "<br>";
                    }
                }

                /************************************************************************************************/
                /* let's try and get the bookMonth and Book Year from the Survey Name*/
                /************************************************************************************************/
                if (isValid)
                {
                    string[] surveyNameArray = Functions.Split(surveyName, " ");
                    if (surveyNameArray.Length >= 2)
                    {
                        string monthName = Functions.cmm_cstr(surveyNameArray[0]);
                        bookMonth = Functions.GetMonthNumber(monthName);
                        bookYear = Functions.cmm_cint(surveyNameArray[1]);

                        switch (bookMonth)
                        {
                            case 101: //spring
                                bookMonth = 6;
                                break;
                        }
                        if ((bookMonth <= 0) && (bookYear <= 0))
                        {
                            errorLog += "Can't Parse Survey Name: " + surveyName + " <br>";
                            isValid = false;
                        }
                    }
                    else
                    {
                        errorLog += "Can't Parse Survey Name: " + surveyName + " <br>";
                        isValid = false;
                        break;
                    }
                }

                /************************************************************************************************/
                /* Get The Nielsen Calendar */
                /************************************************************************************************/
                if (isValid)
                {
                    nielsenCalendar = new NielsenCalendar(bookYear, bookMonth);
                    if (nielsenCalendar.NielsenCalendarID == 0)
                    {
                        errorLog += "Can't Find Nielsen Calendar: " + surveyName + " <br>";
                        isValid = false;
                        break;

                    }
                }

                /************************************************************************************************/
                /* Let's add the calendar, but only if the nielsen market is ALLOW REPORT BUILD */
                /************************************************************************************************/
                if (isValid)
                {
                    if (nielsenMarket.iHeartTrendsReportAllowBuild)
                    {
                        CMM.NielsenCalendarDiary addNielsenCalendarDiary = new NielsenCalendarDiary();
                        addNielsenCalendarDiary.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addNielsenCalendarDiary.NielsenMarketID = nielsenMarket.NielsenMarketID;
                        addNielsenCalendarDiary.ReleaseDateTime = Functions.cmm_date(releaseDate);
                        addNielsenCalendarDiary.Add();
                    }

                }
            }

            return errorLog;
        }


        public class ReleaseRange
        {

            /*************************************************************************/
            /* VARIABLES */
            /*************************************************************************/
            #region
            public int NielsenCalendarID = 0;
            public int MinNielsenMarketID = 0;
            public string MinDate = "";
            public string MaxDate = "";

            //non-db
            public NielsenCalendar NielsenCalendar = new NielsenCalendar();

            //for filtering
            public bool ValidRecord = false;
            #endregion

            /*************************************************************************/
            /*  LOADERS
            /*************************************************************************/
            #region
            public ReleaseRange()
            {
            }            
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            /* LoadRecord/ADD/UPDATE
            /*************************************************************************/
            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "NielsenCalendarDiary.ReleaseRange.LoadRecord(" + function + ")";
                try
                {
                    this.MinNielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinNielsenMarketID", localFunction));
                    this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                    this.MaxDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxDate", localFunction));
                    this.MinDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MinDate", localFunction));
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


            public static ReleaseRange[] ListByTwoBook()
            {
                //used in the intranet - Nielsen Calendar Page
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ReleaseRange[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendarDiary.ReleaseRange.ListByTwoBooks()";

                try
                {
                    data.StoredProcedure = "NielsenCalendarDiary_Process";
                    data.AddParam("@Type", "nielsen-calendar-diary-release-list-by-two-book");
                    dt = data.GetData(true, localFunction);
                    list = new ReleaseRange[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ReleaseRange();
                        list[counter].LoadRecord(row, localFunction);
                        list[counter].NielsenCalendar = new NielsenCalendar(list[counter].NielsenCalendarID);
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
            public static ReleaseRange[] ListByFourBook()
            {
                //used in the intranet - Nielsen Calendar Page
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ReleaseRange[] list = null;
                int counter = 0;
                string localFunction = "NielsenCalendarDiary.ReleaseRange.ListByFourBooks()";

                try
                {
                    data.StoredProcedure = "NielsenCalendarDiary_Process";
                    data.AddParam("@Type", "nielsen-calendar-diary-release-list-by-four-book");
                    dt = data.GetData(true, localFunction);
                    list = new ReleaseRange[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ReleaseRange();
                        list[counter].LoadRecord(row, localFunction);
                        list[counter].NielsenCalendar = new NielsenCalendar(list[counter].NielsenCalendarID);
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
        }
    }
}
