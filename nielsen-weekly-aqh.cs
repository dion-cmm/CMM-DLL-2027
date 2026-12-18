using System;
using System.Data;
using System.IO;

using System.Runtime.Serialization;
namespace CMM
{
    public class NielsenWeeklyAQH
    {
        /*************************************************************************/
        // private const int CriticalMassMediaAppID = 0;
        /*************************************************************************/

        #region
        /*************************************************************************/
        public const int MasterTableID = 524;
        /*************************************************************************/

        public int NielsenWeeklyAQHID = 0;
        public int NielsenWeeklyAQHBookID = 0;
        public int NielsenMarketID = 0;

        public string StationCalls = "";
        public int StationID = 0;

        public string ReportDate = "";
        public int WeekNum = 0;

        public int AQHValue = 0;

        public string DateAdded = "";

        //non-db
        CMM.Station CMMStation = null;
        #endregion

        #region
        public NielsenWeeklyAQH() { }
        public NielsenWeeklyAQH(int nielsenWeeklyAQHID)
        {
            string localFunction = "NielsenWeeklyAQH()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "NielsenWeeklyAQH_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-information");
                data.AddParam("@NielsenWeeklyAQHID", nielsenWeeklyAQHID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "NielsenWeeklyAQH.LoadRecord()";

            try
            {
                this.NielsenWeeklyAQHID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenWeeklyAQHID"));
                this.NielsenWeeklyAQHBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenWeeklyAQHBookID"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls");
                this.ReportDate = DatabaseConnect.DataRowField(row, "ReportDate");
                this.WeekNum = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekNum"));
                this.AQHValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AQHValue"));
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
            CMM.Data.UpdateField(NielsenWeeklyAQH.MasterTableID, fieldName, this.NielsenWeeklyAQHID, fieldValue);
        }
        public static string Update(int nielsenWeeklyAQHID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenWeeklyAQH record = new NielsenWeeklyAQH(nielsenWeeklyAQHID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "NielsenWeeklyAQH.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenWeeklyAQH_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-add");
                data.AddParam("@ReportDate", this.ReportDate);
                data.AddParam("@StationCalls", this.StationCalls);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@NielsenWeeklyAQHBookID", this.NielsenWeeklyAQHBookID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@WeekNum", this.WeekNum);
                data.AddParam("@AQHValue", this.AQHValue);
                this.NielsenWeeklyAQHID = data.NewID();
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
        #endregion

       


        public class UploadRawDataFile
        {
            public static string ProcessingFolder()
            {
                string folderName = Globals.TemporaryProcessingPath();

                folderName += "NielsenWeeklyAQH\\";
                Functions.DirectoryCreate(folderName);

                return folderName;
            }

            public static string Process()
            {
                //get the project id we are working with
                bool fileUploaded = false;
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = NielsenWeeklyAQH.UploadRawDataFile.ProcessingFolder();               
                Functions.DirectoryCreate(tempUploadPath);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];
                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        fullPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            fileUploaded = true;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (fileUploaded)
                {
                    NielsenWeeklyAQH.UploadRawDataFile.ReadFiles.ProcessFiles();
                    return "true";
                }
                else
                {
                    return "Upload Failed";
                }
            }

            public class ReadFiles
            {
                private const int CriticalMassMediaAppID = 192;

                public static string ProcessFiles()
                {
                    //check the folder first and see if there are files there.
                    //only if there is do we want to continue
                    string processingFolder = NielsenWeeklyAQH.UploadRawDataFile.ProcessingFolder();
                    string[] fileEntries = null;
                    fileEntries = Directory.GetFiles(processingFolder, "*.xlsx");
                    
                    //otherwise let's see if we want to run it
                    //setup the app settings
                    #region
                    CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(NielsenWeeklyAQH.UploadRawDataFile.ReadFiles.CriticalMassMediaAppID);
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


                    string badFiles = "";

                    //filter by the XLSX files
                    foreach (string fileName in fileEntries)
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fileName);
                        ProcessFile(fileName);
                    }

                    //if there was a file error, then send the email
                    if (!string.IsNullOrEmpty(badFiles))
                    {
                        Email email = new Email(Email.INTRANET, 189);
                        email.EmailRequestID = 170;
                        email.Message = Functions.cmm_replace(email.Message, "[BAD_FILE_LIST]", badFiles);
                       /// email.CriticalMassMediaAppID = CMM.NielsenWeeklyAQH.cr
                        email.Send();
                    }

                    //Close the processing log
                    #region
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Completed";
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    #endregion
                    return "";
                }

                public static bool ProcessFile(string filePath)
                {
                    int columnNumberStationCalls = -1;
                    int columnNumberReportDate = -1;
                    int columnNumberWeekNum = -1;
                    int columnNumberBookName = -1;
                    int columnNumberAQHValue = -1;
                    int columnNumberMarket = -1;

                    //make sure the file exists (example...two processes running at once
                    if (!Functions.FileExists(filePath))
                    {
                        //if it doesn't exists, just mark it as true
                        return true;
                    }

                    //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                    //and some other information
                    CMMExcel cmmExcel = new CMM.CMMExcel();
                    cmmExcel.CMMWorkbook.Open(fileName: filePath);
                    cmmExcel.SetCurrentWorksheet(0);
                    
                    //get column header information
                    for (int columnIndex = 0; columnIndex < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnIndex++)
                    {
                        int rowIndex = 0; //header
                                          //get the value of the header row cell
                        string rowData = cmmExcel.GetCellData(rowIndex, columnIndex);

                        //make it lower case so easier to compare
                        rowData = Functions.cmm_cstr(Functions.LowerCase(rowData));

                        //find out the locations of the data
                        switch (rowData)
                        {
                            case "station":
                                columnNumberStationCalls = columnIndex;
                                break;
                            case "month":
                            case "week":
                                columnNumberWeekNum = columnIndex;
                                break;
                            case "book":
                                columnNumberBookName = columnIndex;
                                break;
                            case "market":
                                columnNumberMarket = columnIndex;
                                break;
                            case "aqh":
                                columnNumberAQHValue = columnIndex;
                                break;
                            case "date":
                                columnNumberReportDate = columnIndex;
                                break;
                        }

                        //if all of them have been found we can stop
                        if ((columnNumberBookName >= 0) && (columnNumberWeekNum >= 0) && (columnNumberMarket >= 0) && (columnNumberStationCalls >= 0) && (columnNumberAQHValue >= 0) && (columnNumberReportDate >= 0))
                        {
                            break;
                        }

                    }

                    //get initial book list
                    CMM.NielsenWeeklyAQHBook[] bookList = CMM.NielsenWeeklyAQHBook.List();
                    CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                    //get data
                    bool firstDataRow = true; //to check for dates
                    for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                    {
                        NielsenWeeklyAQH addNielsenWeeklyAQH = new NielsenWeeklyAQH();
                        string rowData = "";

                        //check if we have station calls.  If we don't, we are done
                        string stationCalls = cmmExcel.GetCellData(rowIndex, columnNumberStationCalls);
                        stationCalls = Functions.cmm_cstr(stationCalls);
                        addNielsenWeeklyAQH.StationCalls = stationCalls;

                        if (string.IsNullOrEmpty(stationCalls))
                        {
                            break;
                        }

                        //see if we can find the station
                        CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationCalls);
                        addNielsenWeeklyAQH.StationID = cmmStation.StationID;

                        //get the other fields
                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberReportDate);
                        addNielsenWeeklyAQH.ReportDate = Functions.cmm_date(rowData);

                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberBookName);
                        string bookName = rowData;
                        CMM.NielsenWeeklyAQHBook findBook = CMM.NielsenWeeklyAQHBook.Find(bookList, bookName);
                        if (findBook.NielsenWeeklyAQHBookID == 0)
                        {
                            NielsenWeeklyAQHBook addNielsenWeeklyAQHBook = new NielsenWeeklyAQHBook();
                            addNielsenWeeklyAQHBook.NielsenWeeklyAQHBookName = bookName;
                            addNielsenWeeklyAQHBook.Add();
                            
                            findBook.NielsenWeeklyAQHBookID = addNielsenWeeklyAQHBook.NielsenWeeklyAQHBookID;
                            //reload the book list
                            bookList = NielsenWeeklyAQHBook.List();

                        }
                        addNielsenWeeklyAQH.NielsenWeeklyAQHBookID = findBook.NielsenWeeklyAQHBookID;

                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberWeekNum);
                        addNielsenWeeklyAQH.WeekNum = Functions.cmm_cint(rowData);

                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberMarket);
                        CMM.NielsenMarket nielsenMarket = NielsenMarket.Find(nielsenMarketList, rowData);
                        addNielsenWeeklyAQH.NielsenMarketID = nielsenMarket.NielsenMarketID;

                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberAQHValue);
                        addNielsenWeeklyAQH.AQHValue = Functions.cmm_cint(rowData);

                        rowData = cmmExcel.GetCellData(rowIndex, columnNumberReportDate);
                        addNielsenWeeklyAQH.ReportDate = Functions.cmm_date(rowData);

                        //add the record
                        addNielsenWeeklyAQH.Add();

                        firstDataRow = false;
                    }

                    //if we get this far is was a success
                    #region
                    FileInfo fileInfo = new FileInfo(filePath);

                    string processedFolder = Globals.TemporaryProcessingPath();
                    processedFolder += "ProcessedFiles\\";
                    Functions.DirectoryCreate(processedFolder);
                    processedFolder += fileInfo.Name;

                    Functions.FileCopy(filePath, processedFolder, true);
                    #endregion


                    return true;
                }
            }
        }


    }

    public class NielsenWeeklyAQHReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 192;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 505;
        /*************************************************************************/

        public int NielsenWeeklyAQHReportID = 0;
        public int StationID = 0;
        public int FormatID = 0;
        public int MarketID = 0;
        public string ReportName = "";
        public string LastReportDate = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int Month = 0;
        public int Year = 0;
        public string FilePath = "";

        //
        public bool ValidRecord = false;

        public NielsenWeeklyAQHReport() { }
        public NielsenWeeklyAQHReport(int nielsenWeeklyAQHReportID)
        {
            string localFunction = "NielsenWeeklyAQHReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "NielsenWeeklyAQHReport_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-report-information");
                data.AddParam("@NielsenWeeklyAQHReportID", nielsenWeeklyAQHReportID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "NielsenCPR.LoadRecord()";

            try
            {
                this.NielsenWeeklyAQHReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenWeeklyAQHReportID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.LastReportDate = DatabaseConnect.DataRowField(row, "LastReportDate");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.FilePath = DatabaseConnect.DataRowField(row, "FilePath");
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
            CMM.Data.UpdateField(NielsenWeeklyAQHReport.MasterTableID, fieldName, this.NielsenWeeklyAQHReportID, fieldValue);
        }
        public static string Update(int nielsenWeeklyAQHReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenWeeklyAQHReport record = new NielsenWeeklyAQHReport(nielsenWeeklyAQHReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "NielsenWeeklyAQHReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenWeeklyAQHReport_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@FilePath", this.FilePath);
                this.NielsenWeeklyAQHReportID = data.NewID();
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
        public string DownloadLink()
        {
            string link = "";
            string cleanReportName = Functions.CleanFileName(this.ReportName);

            link = Globals.TemporaryProcessingPath() + this.FilePath;

            link = Functions.cmm_replace(link, "\\", "/");

            return link;
        }
        

        
        public class UploadReportFiles
        {
            //when the PDF files are generated using the macro from Denis, then this routine will run to store them in the catabase
            //so they can be pulled down
            private const int CriticalMassMediaAppID_DION_DELETE_ = 999999;

            public static string Process()
            {
                //get the project id we are working with
                bool fileUploaded = false;
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = NielsenWeeklyAQH.UploadRawDataFile.ProcessingFolder();

                //not get reference to the files
                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        fullPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            fileUploaded = true;
                        }
                    }
                }

                // when files are complempleted
                if (fileUploaded)
                {
                    CMM.NielsenWeeklyAQHReport.UploadReportFiles.ProcessFiles();
                    return "true";
                }
                else
                {
                    return "Upload Failed";
                }
            }
            public static string ProcessFiles()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CMM.NielsenWeeklyAQHReport.UploadReportFiles.CriticalMassMediaAppID_DION_DELETE_);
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

                //first get a list of folders
                string processingFolder = GlobalSettings.GetValue(270); //Monthly Processing Folder

                string reportFilesFolder = GlobalSettings.GetValue(271); //ReportFiles File Path

                //get list of PDF files int hat folder
                string[] fileEntries = Directory.GetFiles(processingFolder, "*.pdf");
                foreach (string fileName in fileEntries)
                {
                    try
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fileName);

                        //only upload it the file exists
                        if (Functions.FileExists(fileName))
                        {
                            //clean up the file name so we can parse out information
                            string reportFileName = fileInfo.Name;
                            reportFileName = Functions.cmm_replace(fileInfo.Name, ".pdf", ""); //get rid of extension

                            string[] nameSplit = Functions.Split(reportFileName, "-");

                            //only do this if name is bigger than zero
                            if (nameSplit.Length > 0)
                            {
                                //get the values of the split
                                string monthSplit = nameSplit[0];
                                string yearSplit = nameSplit[1];
                                string stationSplit = nameSplit[2];
                                string bandSplit = nameSplit[3];

                                //get values to work with
                                string stationName = stationSplit + "-" + bandSplit;
                                int year = Functions.cmm_cint(yearSplit);
                                int month = Functions.GetMonthNumber(monthSplit);

                                //try and find the station
                                CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationName);
                                if (cmmStation.StationID > 0)
                                {
                                    //and create the full name of the final location
                                    string yearMonth = year.ToString() + "-" + Functions.cmm_leadingZeros(month.ToString(), 2);

                                    //iniatee the fileFolderPath for DB Storage
                                    string filePath = "";

                                    //Build report name
                                    string reportName = cmmStation.StationName + " " + yearMonth + " " + "Triton Digital Monthly Report";

                                    //start the folder name and
                                    string destinationFolderPath = reportFilesFolder;

                                    //add the monthly
                                    destinationFolderPath += "Monthly\\";
                                    Functions.DirectoryCreate(destinationFolderPath);
                                    filePath += "Monthly\\";

                                    //add the month year
                                    destinationFolderPath += yearMonth + "\\";
                                    Functions.DirectoryCreate(destinationFolderPath);
                                    filePath += yearMonth + "\\";


                                    string finalDestinationFolder = destinationFolderPath + fileInfo.Name;
                                    filePath += fileInfo.Name;

                                    //copy the file
                                    Functions.FileCopy(fileInfo.FullName, finalDestinationFolder, true);

                                    //build a reference, and then add the information
                                    NielsenWeeklyAQHReport report = new NielsenWeeklyAQHReport();
                                    report.StationID = cmmStation.StationID;
                                    report.MarketID = 0;
                                    report.FormatID = 0;
                                    report.Month = month;
                                    report.Year = year;
                                    report.ReportName = reportName;
                                    report.FilePath = filePath;
                                    report.Add();
                                }
                            }
                        }
                    }
                    finally
                    {
                        //move on
                    }


                }

                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

                return CMM.JSON.jsonWrite(true, "success");

            }
        }


    }
}
