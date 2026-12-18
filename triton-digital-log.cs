using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Runtime.Serialization;
using System.Threading;
using static CMM.StationMonitorXML;
using static CMM.Tally;

namespace CMM
{
    public class TritonDigitalLog
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 186;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 452;
        /*************************************************************************/

        public int CMMStationID = 0;
        public string LogDate = "";
        public int HourPart =0;
        public double AASValue = 0;
        public double TLHValue = 0;
        public int CUMEValue = 0;
        public int SSValue = 0;
        public int MonthlyCUMEValue = 0;
        public TritonDigitalLog() { }
       
        public void LoadRecord(DataRow row)
        {
            string localFunction = "TritonDigitalLog.LoadRecord()";

            try
            {
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));
                this.HourPart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HourPart"));
                this.LogDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LogDate"));
                this.AASValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AASValue"));
                this.TLHValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TLHValue"));
                this.CUMEValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CUMEValue"));
                this.SSValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SSValue"));
                this.MonthlyCUMEValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthlyCUMEValue"));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }


        public static TritonDigitalLog[] GetListByStationByDateRange(int cmmStationID, string startDate, string endDate = "")
        {
            //this will get hour by hour logs for the date range
            string localFunction = "TritonDigitalLog.GetListByStationByDateRange";

            TritonDigitalLog[] logList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            //make sure we have a date
            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.Today();
            }

            try
            {
                data.StoredProcedure = "TritonDigitalLog_Process";
                data.AddParam("@Type", "triton-digital-log-by-station-by-date-range");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@StationID", cmmStationID);
                dt = data.GetData(true, localFunction);
                logList = new TritonDigitalLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new TritonDigitalLog();
                    logList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return logList;
        }


        public static TritonDigitalLog.SummaryRecords[] GetListByDateRange(string startDate, string endDate = "")
        {
            //this will load all the Reports
            string localFunction = "TritonDigitalLog.GetListByDateRange";

            TritonDigitalLog.SummaryRecords[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            //make sure we have a date
            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.Today();
            }

            try
            {
                data.StoredProcedure = "TritonDigitalLog_Process";
                data.AddParam("@Type", "triton-digital-log-by-date-range");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                reportList = new TritonDigitalLog.SummaryRecords[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new TritonDigitalLog.SummaryRecords();
                    reportList[counter].LoadRecord(row);                    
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
                data.Dispose();
            }
            return reportList;
        }


        public class XML
        {

            public static void DionTest()
            {
                CMM.TritonDigitalLog.XML.GenerateReport tritonSummaryReport = new CMM.TritonDigitalLog.XML.GenerateReport();
                tritonSummaryReport.StartDate = "1/1/24";
                tritonSummaryReport.EndDate = "1/20/24";
                tritonSummaryReport.BuildExactDateReport();

            }
            public class Book
            {
                public bool ValidBook = false;
                public string StartDate = "";
                public string EndDate = "";
                public string NielsenBook = "N/A";

                public StationData[] BookData = null;


                public void GetNielsenBookDates(int bookMonth, int bookYear)
                {
                    CMM.NielsenCalendar nielsenCalendar = null;

                    nielsenCalendar = new NielsenCalendar(bookYear, bookMonth, 1);
                    this.StartDate = nielsenCalendar.WeekStartDate;


                    nielsenCalendar = new NielsenCalendar(bookYear, bookMonth, 5);
                    if (nielsenCalendar.NielsenCalendarID == 0)
                    {
                        nielsenCalendar = new NielsenCalendar(bookYear, bookMonth, 4);
                        this.EndDate = nielsenCalendar.WeekEndDate;
                    }
                    else
                    {
                        this.EndDate = nielsenCalendar.WeekEndDate;
                    }
                }
            }
            public class StationData
            {
                //Report data is used to grabe the Triton Data and add additional information like Ids, Format and Market
                public int CMMStationID = 0;
                public string StationName = "";
                public int CMMFormatID = 0;
                public string CMMFormatName = "";
                public int CMMMarketID = 0;
                public string CMMMarketName = "";

                public string ReportDate = "";
                public double AASValue = 0;
                public double TLHValue = 0;
                public int CUMEValue = 0;
                public int SSValue = 0;

                public StationData()
                {

                }

                public static StationData BuildFromTritonData(TritonDigitalLog.SummaryRecords summaryRecord, CMM.Market[] marketList, CMM.Format[] formatList)
                {
                    StationData reportData = new StationData();

                    reportData.CMMStationID = summaryRecord.CMMStationID;
                    reportData.StationName = summaryRecord.StationName;

                    CMM.Format findFormat = CMM.Format.Find(formatList, summaryRecord.FormatID);
                    reportData.CMMFormatID = findFormat.FormatID;
                    reportData.CMMFormatName = findFormat.FormatName;

                    CMM.Market findMarket = CMM.Market.Find(marketList, summaryRecord.MarketID);
                    reportData.CMMMarketID = findMarket.MarketID;
                    reportData.CMMMarketName = findMarket.MarketName;

                    reportData.AASValue = 0;
                    reportData.TLHValue = summaryRecord.SumTLHValue;
                    reportData.CUMEValue = summaryRecord.SumCumeValue;
                    reportData.SSValue = summaryRecord.SumSSValue;

                    return reportData;

                }
            }

            public class GenerateReport
            {
                public string StartDate = "";
                public string EndDate = "";
                //
                public string StartBookMonth = "";
                public int StartBookYear = 0;
                public int StartBookWeek = 0;

                public string EndBookMonth = "";
                public int EndBookYear = 0;
                public int EndBookWeek = 0;


                public GenerateReport()
                {

                }

                public string BuildReport()
                {
                    return TritonDataReport.BuildReport(this);
                }

                public string BuildExactDateReport()
                {
                    return TritonDataReport.BuildExactDateReport(this);
                }

                public static void Test()
                {
                    CMM.TritonDigitalLog.XML.GenerateReport report = new CMM.TritonDigitalLog.XML.GenerateReport();
                    report.StartDate = "";
                    report.EndDate = "";
                    report.StartBookYear = 2021;
                    report.StartBookMonth = "Dec";
                    report.StartBookWeek = 0;
                    report.EndBookYear = 2022;
                    report.EndBookMonth = "Feb";
                    report.EndBookWeek = 0;
                    string resultMessage = report.BuildReport();
                }
            }
            public class TritonDataReport
            {
                public bool ProcessSuccess = false;
                public string ProcessMessage = "";

                public Book[] Books = null;

                public TritonDataReport()
                { }

                public static string BuildReport(GenerateReport reportSetup)
                {
                    TritonDataReport dataReport = new TritonDataReport();

                    dataReport.ProcessSuccess = true; //so far

                    System.Xml.Serialization.XmlSerializer errorSerializer = null;
                    System.Xml.Serialization.XmlSerializer finalSerializer = null;
                    string errorXML = "";
                    string finalXML = "";

                    //initialize 400 ooks
                    dataReport.Books = new Book[400];
                    for (int counter = 0; counter < dataReport.Books.Length; counter++)
                    {
                        dataReport.Books[counter] = new Book();
                        dataReport.Books[counter].ValidBook = false;
                    }

                    //validate
                    #region
                    if (reportSetup.StartBookYear > 0)
                    {
                        bool findNextBook = true;
                        int bookIndex = -1;

                        int startMonthNumber = Functions.GetMonthNumber(reportSetup.StartBookMonth);
                        int endMonthNumber = Functions.GetMonthNumber(reportSetup.EndBookMonth);

                        int currentMonth = startMonthNumber;
                        int currentYear = reportSetup.StartBookYear;

                        while (findNextBook)
                        {
                            bookIndex++;
                            Book reportBook = dataReport.Books[bookIndex];
                            reportBook.ValidBook = true;

                            reportBook.GetNielsenBookDates(currentMonth, currentYear);

                            //format dates
                            reportBook.StartDate = Functions.cmm_date(reportBook.StartDate);
                            reportBook.EndDate = Functions.cmm_date(reportBook.EndDate);

                            if (string.IsNullOrEmpty(reportBook.StartDate))
                            {
                                reportBook.StartDate = currentMonth + "/1/" + currentYear;
                            }

                            if (string.IsNullOrEmpty(reportBook.EndDate))
                            {
                                string tempMonth = currentMonth + "/1/" + currentYear;
                                reportBook.EndDate = Functions.cmm_lastDayOfMonth(tempMonth);
                            }


                            string bookMonthName = Functions.GetMonthName(currentMonth);
                            bookMonthName = Functions.UpperCase(bookMonthName);
                            bookMonthName = Functions.cmm_left(bookMonthName, 3);
                            string bookYearName = Functions.GetYear("1/1/" + currentYear).ToString();
                            reportBook.NielsenBook = bookMonthName + "-" + bookYearName;


                            if (bookIndex == 0)
                            {
                                reportSetup.StartDate = reportBook.StartDate;
                            }

                            reportSetup.EndDate = reportBook.EndDate;
                            if ((currentMonth == endMonthNumber) && (currentYear == reportSetup.EndBookYear))
                            {
                                findNextBook = false;
                                break;
                            }

                            currentMonth++;
                            if (currentMonth == 14)
                            {
                                currentMonth = 1;
                                currentYear++;
                            }
                        }


                    }
                    else
                    {

                        //make sure we have a start date
                        if (string.IsNullOrEmpty(reportSetup.StartDate))
                        {
                            dataReport.ProcessSuccess = false;
                            dataReport.ProcessMessage = "Please enter a start date (MM/DD/YY)";
                        }

                        //make sure we have valid start date
                        if (!string.IsNullOrEmpty(reportSetup.EndDate))
                        {
                            if (!Functions.IsDate(reportSetup.EndDate))
                            {
                                dataReport.ProcessSuccess = false;
                                dataReport.ProcessMessage = "Please enter a valid end date (MM/DD/YY)";
                            }
                        }

                        //make sure the start date doesn't come after the end date
                        if (((!string.IsNullOrEmpty(reportSetup.StartDate)) && (!string.IsNullOrEmpty(reportSetup.EndDate))) && (dataReport.ProcessSuccess))
                        {
                            int dateDiff = Functions.cmm_dateDiff(reportSetup.StartDate, reportSetup.EndDate);

                            if (dateDiff > 0)
                            {
                                dataReport.ProcessSuccess = false;
                                dataReport.ProcessMessage = "End Date can't come before Start Date";

                            }
                        }

                        dataReport.Books[0].ValidBook = true;
                        dataReport.Books[0].StartDate = reportSetup.StartDate;
                        dataReport.Books[0].EndDate = reportSetup.EndDate;
                        dataReport.Books[0].NielsenBook = "N/A";
                    }

                    //filter out the bad books
                    dataReport.Books = Array.FindAll(dataReport.Books, x => x.ValidBook == true);
                    #endregion


                    //if we have an issue, then return that
                    if (!dataReport.ProcessSuccess)
                    {
                        errorSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                        using (StringWriter textWriter = new StringWriter())
                        {
                            errorSerializer.Serialize(textWriter, dataReport);
                            errorXML = textWriter.ToString();
                        }
                        return errorXML;
                    }

                    CMM.Market[] marketList = CMM.Market.List();
                    CMM.Format[] formatList = CMM.Format.List();

                    for (int bookCounter = 0; bookCounter < dataReport.Books.Length; bookCounter++)
                    {
                        Book reportBook = dataReport.Books[bookCounter];


                        //after all is said and done let's go get the data
                        CMM.TritonDigitalLog.SummaryRecords[] summaryRecords = CMM.TritonDigitalLog.GetListByDateRange(reportBook.StartDate, reportBook.EndDate);

                        //make sure we have data
                        if (summaryRecords.Length == 0)
                        {
                            dataReport.ProcessSuccess = false;
                            dataReport.ProcessMessage = "No records could be pull";

                            errorSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                            using (StringWriter textWriter = new StringWriter())
                            {
                                errorSerializer.Serialize(textWriter, dataReport);
                                errorXML = textWriter.ToString();
                            }
                            return errorXML;
                        }

                        //looks like we have data so we need to map the data to the report data
                        reportBook.BookData = new StationData[summaryRecords.Length];
                        for (int counter = 0; counter < summaryRecords.Length; counter++)
                        {
                            TritonDigitalLog.SummaryRecords summaryRecord = summaryRecords[counter];

                            reportBook.BookData[counter] = new StationData();
                            reportBook.BookData[counter] = CMM.TritonDigitalLog.XML.StationData.BuildFromTritonData(summaryRecord, marketList, formatList);
                            //        reportBook.BookData[counter]. = reportSetup.StartDate;
                        }
                    }
                    dataReport.ProcessMessage = "success";


                    finalSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        finalSerializer.Serialize(textWriter, dataReport);
                        finalXML = textWriter.ToString();
                    }
                    return finalXML;
                }

                public static string BuildExactDateReport(GenerateReport reportSetup)
                {
                    TritonDataReport dataReport = new TritonDataReport();

                    dataReport.ProcessSuccess = true; //so far

                    System.Xml.Serialization.XmlSerializer errorSerializer = null;
                    System.Xml.Serialization.XmlSerializer finalSerializer = null;
                    string errorXML = "";
                    string finalXML = "";

                    //initialize 400 ooks
                    dataReport.Books = new Book[1];

                    dataReport.Books[0] = new Book();

                    dataReport.Books[0].ValidBook = true;
                    dataReport.Books[0].StartDate = reportSetup.StartDate;
                    dataReport.Books[0].EndDate = reportSetup.EndDate;
                    dataReport.Books[0].NielsenBook = "N/A";


                    //filter out the bad books
                    dataReport.Books = Array.FindAll(dataReport.Books, x => x.ValidBook == true);


                    //if we have an issue, then return that
                    if (!dataReport.ProcessSuccess)
                    {
                        errorSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                        using (StringWriter textWriter = new StringWriter())
                        {
                            errorSerializer.Serialize(textWriter, dataReport);
                            errorXML = textWriter.ToString();
                        }
                        return errorXML;
                    }

                    CMM.Market[] marketList = CMM.Market.List();
                    CMM.Format[] formatList = CMM.Format.List();

                    for (int bookCounter = 0; bookCounter < dataReport.Books.Length; bookCounter++)
                    {
                        Book reportBook = dataReport.Books[bookCounter];


                        //after all is said and done let's go get the data
                        CMM.TritonDigitalLog.SummaryRecords[] summaryRecords = CMM.TritonDigitalLog.GetListByDateRange(reportBook.StartDate, reportBook.EndDate);

                        //make sure we have data
                        if (summaryRecords.Length == 0)
                        {
                            dataReport.ProcessSuccess = false;
                            dataReport.ProcessMessage = "No records could be pull";

                            errorSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                            using (StringWriter textWriter = new StringWriter())
                            {
                                errorSerializer.Serialize(textWriter, dataReport);
                                errorXML = textWriter.ToString();
                            }
                            return errorXML;
                        }

                        //looks like we have data so we need to map the data to the report data
                        reportBook.BookData = new StationData[summaryRecords.Length];
                        for (int counter = 0; counter < summaryRecords.Length; counter++)
                        {
                            TritonDigitalLog.SummaryRecords summaryRecord = summaryRecords[counter];

                            reportBook.BookData[counter] = new StationData();
                            reportBook.BookData[counter] = CMM.TritonDigitalLog.XML.StationData.BuildFromTritonData(summaryRecord, marketList, formatList);
                            //        reportBook.BookData[counter]. = reportSetup.StartDate;
                        }
                    }
                    dataReport.ProcessMessage = "success";


                    finalSerializer = new System.Xml.Serialization.XmlSerializer(dataReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        finalSerializer.Serialize(textWriter, dataReport);
                        finalXML = textWriter.ToString();
                    }
                    return finalXML;
                }



            }

            public class TritonStationHourlyLog
            {
                public bool ProcessSuccess = false;
                public string ProcessMessage = "";

                public string StationName = "";
                public string StartDate = "";
                public string EndDate = "";

                public TritonDigitalLog[] Log = new TritonDigitalLog[0];

                public TritonStationHourlyLog() { }

                public static string GenerateReport(string stationName, string startDate, string endDate)
                {
                    string finalXML = "";
                    System.Xml.Serialization.XmlSerializer finalSerializer = null;

                    //initialize 
                    TritonStationHourlyLog tritonDataReport = new TritonStationHourlyLog();
                    tritonDataReport.ProcessSuccess = true;
                    tritonDataReport.StationName = stationName;
                    tritonDataReport.StartDate = startDate; 
                    tritonDataReport.EndDate = endDate;

                    //find the station id and validated
                    CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationName);
                    bool validStartDate = CMM.Functions.IsDate(startDate);
                    bool validEndDate = CMM.Functions.IsDate(endDate);


                    if (cmmStation.StationID == 0)
                    {
                        tritonDataReport.ProcessSuccess = false;
                        tritonDataReport.ProcessMessage = "Station Not Found";
                    }

                    if ((tritonDataReport.ProcessSuccess) && (!validStartDate))
                    {
                        tritonDataReport.ProcessSuccess = false;
                        tritonDataReport.ProcessMessage = "Invalid Start Date";
                    }

                    if ((tritonDataReport.ProcessSuccess) && (!validEndDate))
                    {
                        tritonDataReport.ProcessSuccess = false;
                        tritonDataReport.ProcessMessage = "Invalid End Date";
                    }

                    if (tritonDataReport.ProcessSuccess)
                    {
                        CMM.TritonDigitalLog[] logData = CMM.TritonDigitalLog.GetListByStationByDateRange(cmmStation.StationID, startDate, endDate);
                        
                        if (logData.Length == 0)
                        {
                            tritonDataReport.ProcessSuccess = false;
                            tritonDataReport.ProcessMessage = "No Data Found";
                        }
                        else
                        {
                            tritonDataReport.ProcessSuccess = true;
                            tritonDataReport.ProcessMessage = logData.Length + " record(s)";

                            tritonDataReport.Log = logData;
                        }

                    }


                    finalSerializer = new System.Xml.Serialization.XmlSerializer(tritonDataReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        finalSerializer.Serialize(textWriter, tritonDataReport);
                        finalXML = textWriter.ToString();
                    }
                    return finalXML;


                }
                public static string DionTest()
                {
                    string stationName = "KAJA-FM";
                    string startDate = "12/1/25";
                    string endDate = "12/2/25";

                    return GenerateReport(stationName, startDate, endDate);
                }
            }
        }

      


        public class UploadRawDataFile
        {
            public static string Process()
            {
                //get variables to work with
                string fullUploadPath = "";
                int filesUploaded = 0;

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = CMM.Globals.TemporaryProcessingPath();
                Functions.DirectoryCreate(tempUploadPath);

                tempUploadPath += "triton-log//";
                Functions.DirectoryCreate(tempUploadPath);

                //get reference to files that were uploaded
                System.Web.HttpFileCollection uploadFileList = System.Web.HttpContext.Current.Request.Files;

                // loop through all the files in the list
                for (int fileCount = 0; fileCount < uploadFileList.Count; fileCount++)
                {
                    System.Web.HttpPostedFile uploadedFile = uploadFileList[fileCount];

                    if (uploadedFile.ContentLength > 0)
                    {
                        //get just the name (no path)
                        string fileName = Path.GetFileName(uploadedFile.FileName);

                        //get the full upload path name
                        fullUploadPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullUploadPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullUploadPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            uploadedFile.SaveAs(fullUploadPath);
                        }
                    }
                }

                Thread.Sleep(5000);

                //after files are upload
                int fileSuccessCount = 0;
                FileInfo[] fileList = new DirectoryInfo(tempUploadPath).GetFiles();
                for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                {
                    Thread.Sleep(2000);

                    FileInfo fileInfo = fileList[fileCounter];
                    bool processSuccss = ProcessFile(fileInfo.FullName);                   
                    if (processSuccss)
                    {
                        fileSuccessCount++;
                    }
                }

                // RETURN A MESSAGE.
                if (fileSuccessCount > 0)
                {
                    string successMessage = fileSuccessCount + " file(s) were uploaded";
                    return "{\"result\": true, \"message\":\"" + successMessage + "\"}";
                }
                else
                {
                    string errorMessage = "Upload Failed";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
            }


            public static bool ProcessFile(string fullFilePath)
            {
                //get the temporary path to convert file
                string temporaryPath = Globals.TemporaryProcessingPath();

                //get file information
                FileInfo fileInfo = new FileInfo(fullFilePath);

                //get the directory name, and the file name
                string fileDirectory = fileInfo.DirectoryName;
                string fileName = fileInfo.Name;

                int numRowsAdded = 0;

                //if it's an xlsx, convert to CSV
                if (fileInfo.Extension == ".xlsx")
                {
                    CMM.CMMExcel.ConvertXLSXtoCSV(fullFilePath);
                    Functions.FileRemove(fullFilePath);
                }

                //new filename will have the .csv extentions
                fileName = Functions.cmm_replace(fileName, ".xlsx", ".csv");

                //creat the processing name
                string finalFullProcessingName = fileDirectory + "\\" + fileName;

                //create the file to write to
                string writeFullPath = temporaryPath + "triton_historical.txt";

                using (StreamWriter writetext = new StreamWriter(writeFullPath))
                {
                    using (StreamReader file = new StreamReader(finalFullProcessingName))
                    {
                        string lineRead;

                        int stationIndex = -1;
                        int dateIndex = -1;
                        int ssIndex = -1;
                        int tlhIndex = -1;
                        int aasIndex = -1;
                        int cumeIndex = -1;
                        while (((lineRead = file.ReadLine()) != null))
                        {
                            string[] lineArray = Functions.Split(lineRead);

                            //increase the counter
                            if (numRowsAdded == 0)
                            {
                                //for the first line only parse out the data and figure out which line 
                                for (int lineCounter = 0; lineCounter < lineArray.Length; lineCounter++)
                                {
                                    string lineHeader = Functions.cmm_cstr(lineArray[lineCounter]);

                                    switch (Functions.LowerCase(lineHeader))
                                    {
                                        case "station":
                                            stationIndex = lineCounter;
                                            break;
                                        case "date hour":
                                            dateIndex = lineCounter;
                                            break;
                                        case "aas":
                                            aasIndex = lineCounter;
                                            break;
                                        case "tlh":
                                            tlhIndex = lineCounter;
                                            break;
                                        case "ss":
                                            ssIndex = lineCounter;
                                            break;
                                        case "cume":
                                            cumeIndex = lineCounter;
                                            break;
                                    }
                                }

                                numRowsAdded++;
                            }
                            else
                            {
                                string stationName = lineArray[stationIndex];
                                string dateTimeString = lineArray[dateIndex];
                                if (Functions.IsDate(dateTimeString))
                                {
                                    string dateValue = Functions.cmm_date(dateTimeString);
                                    DateTime dateTime = Functions.GetDateTime(dateTimeString);

                                    int dayHour = dateTime.Hour;



                                    string ss = lineArray[ssIndex];
                                    int ssValue = Functions.cmm_cint(ss);

                                    string tlh = lineArray[tlhIndex];
                                    double tlhValue = Functions.cmm_csng(tlh);

                                    string cume = lineArray[cumeIndex];
                                    int cumeValue = Functions.cmm_cint(cume);


                                    string writeFullLine = stationName + "|" + dateValue + "|" + dayHour + "|" + ssValue + "|" + tlhValue + "|" + cumeValue + "|0";


                                    writetext.WriteLine(writeFullLine);
                                    numRowsAdded++;
                                }
                            }
                        }
                        file.Close();


                    }
                    writetext.Close();
                }

                //remove the processing file
                Functions.FileRemove(finalFullProcessingName);

                //move the formatted text file
                string sqlServerPath = Globals.SQLServerTempUploadLocation();
                string sqlServerFullPath = sqlServerPath + "triton_historical.txt";

                //remove the text file it it already exists
                Functions.FileRemove(sqlServerFullPath);

                //copy the file 
                Functions.FileCopy(writeFullPath, sqlServerFullPath, true);

                //run the stored procecdure
                RunStoredProcedure();

                //clean up
                Functions.FileRemove(sqlServerFullPath);


                if (numRowsAdded == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

            
            public static void RunStoredProcedure()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "TritonDigitalListening.RunStoredProcedure";

                try
                {
                    data.StoredProcedure = "TritonBulkImport_Process";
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

        }

        public class UploadMonthlyCumeRawDataFile
        {
            public static string Process()
            {
                //get variables to work with
                string fullUploadPath = "";
                int filesUploaded = 0;
                int bookYear = Functions.FormDataNumber("Year");
                int bookMonth = Functions.FormDataNumber("Month");

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = CMM.Globals.TemporaryProcessingPath();
                Functions.DirectoryCreate(tempUploadPath);

                tempUploadPath += "triton-log//";
                Functions.DirectoryCreate(tempUploadPath);

                //get reference to files that were uploaded
                System.Web.HttpFileCollection uploadFileList = System.Web.HttpContext.Current.Request.Files;

                // loop through all the files in the list
                for (int fileCount = 0; fileCount < uploadFileList.Count; fileCount++)
                {
                    System.Web.HttpPostedFile uploadedFile = uploadFileList[fileCount];

                    if (uploadedFile.ContentLength > 0)
                    {
                        //get just the name (no path)
                        string fileName = Path.GetFileName(uploadedFile.FileName);

                        //get the full upload path name
                        fullUploadPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullUploadPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullUploadPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            uploadedFile.SaveAs(fullUploadPath);
                        }
                    }
                }

                Thread.Sleep(5000);

                //after files are upload
                int fileSuccessCount = 0;
                FileInfo[] fileList = new DirectoryInfo(tempUploadPath).GetFiles();
                for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                {
                    Thread.Sleep(2000);

                    FileInfo fileInfo = fileList[fileCounter];
                    bool processSuccss = ProcessFile(fileInfo.FullName, bookYear, bookMonth);
                    if (processSuccss)
                    {
                        fileSuccessCount++;
                    }
                }

                // RETURN A MESSAGE.
                if (fileSuccessCount > 0)
                {
                    string successMessage = fileSuccessCount + " file(s) were uploaded";
                    return "{\"result\": true, \"message\":\"" + successMessage + "\"}";
                }
                else
                {
                    string errorMessage = "Upload Failed";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
            }


            public static bool ProcessFile(string fullFilePath, int bookYear, int bookMonth)
            {
                //get the temporary path to convert file
                string temporaryPath = Globals.TemporaryProcessingPath();

                //get file information
                FileInfo fileInfo = new FileInfo(fullFilePath);

                //get the directory name, and the file name
                string fileDirectory = fileInfo.DirectoryName;
                string fileName = fileInfo.Name;

                int numRowsAdded = 0;

                //if it's an xlsx, convert to CSV
                if (fileInfo.Extension == ".xlsx")
                {
                    CMM.CMMExcel.ConvertXLSXtoCSV(fullFilePath);
                    Functions.FileRemove(fullFilePath);
                }

                //new filename will have the .csv extentions
                fileName = Functions.cmm_replace(fileName, ".xlsx", ".csv");

                //creat the processing name
                string finalFullProcessingName = fileDirectory + "\\" + fileName;

                //create the file to write to
                string writeFullPath = temporaryPath + "triton_historical_cume.txt";

                using (StreamWriter writetext = new StreamWriter(writeFullPath))
                {
                    using (StreamReader file = new StreamReader(finalFullProcessingName))
                    {
                        string lineRead;

                        int stationIndex = -1;
                        int dateIndex = -1;
                        int cumeIndex = -1;
                       
                        while (((lineRead = file.ReadLine()) != null))
                        {
                            string[] lineArray = Functions.Split(lineRead);

                            //increase the counter
                            if (numRowsAdded == 0)
                            {
                                //for the first line only parse out the data and figure out which line 
                                for (int lineCounter = 0; lineCounter < lineArray.Length; lineCounter++)
                                {
                                    string lineHeader = Functions.cmm_cstr(lineArray[lineCounter]);

                                    switch (Functions.LowerCase(lineHeader))
                                    {
                                        case "station":
                                            stationIndex = lineCounter;
                                            break;
                                        case "month":
                                            dateIndex = lineCounter;
                                            break;                                      
                                        case "cume":
                                            cumeIndex = lineCounter;
                                            break;
                                    }
                                }

                                numRowsAdded++;
                            }
                            else
                            {
                                string stationName = lineArray[stationIndex];

                                CMM.NielsenCalendar nielsenCalender = new NielsenCalendar(bookYear, bookMonth, 1);
                                string dateValue = Functions.cmm_date(nielsenCalender.WeekStartDate);


                                string cume = lineArray[cumeIndex];
                                int cumeValue = Functions.cmm_cint(cume);

                                string writeFullLine = stationName + "|" + dateValue + "|" + cumeValue + "|0";


                                writetext.WriteLine(writeFullLine);
                                numRowsAdded++;

                            }
                        }
                        file.Close();


                    }
                    writetext.Close();
                }

                //remove the processing file
                Functions.FileRemove(finalFullProcessingName);

                //move the formatted text file
                string sqlServerPath = Globals.SQLServerTempUploadLocation();
                string sqlServerFullPath = sqlServerPath + "triton_historical_cume.txt";

                //remove the text file it it already exists
                Functions.FileRemove(sqlServerFullPath);

                //copy the file 
                Functions.FileCopy(writeFullPath, sqlServerFullPath, true);

                //run the stored procecdure
                RunStoredProcedure();

                //clean up
                Functions.FileRemove(sqlServerFullPath);


                if (numRowsAdded == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }


            public static void RunStoredProcedure()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "TritonDigitalListening.RunStoredProcedure";

                try
                {
                    data.StoredProcedure = "TritonBulkImport_Process";
                    data.AddParam("@Type", "triton-bulk-import-cume");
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

            public static void DionTest()
            {

                CMM.TritonDigitalLog.XML.GenerateReport tritonSummaryReportExact = new CMM.TritonDigitalLog.XML.GenerateReport();
                tritonSummaryReportExact.StartDate = "1/1/24";
                tritonSummaryReportExact.EndDate = "1/20/24";
                string resultMessage = tritonSummaryReportExact.BuildExactDateReport();
            }

        }
        public class SummaryRecords
        {
            public  int CMMStationID = 0;
            public  int MarketID = 0;
            public  int FormatID = 0;
            public  string StationName = "";

            public double SumTLHValue = 0;
            public int SumSSValue = 0;
            public int SumCumeValue = 0;
            public int SumMonthlyCUMEValue = 0;


            //non-database pull
            public string MarketName = "";
            public string FormatName = "";
            public SummaryRecords()
            {

            }

            public void LoadRecord(DataRow row)
            {
                string localFunction = "TritonDigitalLog.SummaryRecords.LoadRecord()";

                try
                {
                    this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));
                    this.SumSSValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SumSSValue"));
                    this.SumCumeValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SumCumeValue"));
                    this.SumTLHValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SumTLHValue"));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }

        public class SummaryRecordsByHour
        {
            public int CMMStationID = 0;
            public string LogDate = "";
            public int HourPart = 0;

            public double SumTLHValue = 0;
            public int SumSSValue = 0;
            public int SumCumeValue = 0;
            public int SumMonthlyCUMEValue = 0;

            public bool ValidRecord = false;

            public SummaryRecordsByHour()
            {

            }

            public void LoadRecord(DataRow row)
            {
                string localFunction = "TritonDigitalLog.SummaryRecordsByHour.LoadRecord()";

                try
                {
                    this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));
                    this.SumSSValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SumSSValue"));
                    this.SumCumeValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SumCumeValue"));
                    this.SumTLHValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SumTLHValue"));
                    this.LogDate = DatabaseConnect.DataRowField(row, "LogDate");
                    this.HourPart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HourPart"));
                    this.SumMonthlyCUMEValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SumMonthlyCUMEValue"));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }


        public class DailyLog
        {
            public int NumRecords = 0;
            public string LogDate = "";


            public DailyLog()
            {

            }
            public void LoadRecord(DataRow row)
            {
                string localFunction = "TritonDigitalLog.DailyLog.LoadRecord()";

                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                    this.LogDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LogDate"));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static TritonDigitalLog.DailyLog[] GetLogHistory()
            {
                //this will load all the Reports
                string localFunction = "TritonDigitalLog.DailyLog.GetLogHistory";

                TritonDigitalLog.DailyLog[] dailyLogList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                
                try
                {
                    data.StoredProcedure = "TritonDigitalLog_Process";
                    data.AddParam("@Type", "triton-digital-log-daily-count");
                    dt = data.GetData(true, localFunction);
                    dailyLogList = new TritonDigitalLog.DailyLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        dailyLogList[counter] = new TritonDigitalLog.DailyLog();
                        dailyLogList[counter].LoadRecord(row);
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
                    data.Dispose();
                }
                return dailyLogList;
            }
        }
    }
    
}
