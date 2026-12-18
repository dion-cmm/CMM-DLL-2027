using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class ReachFrequency
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 216;
        /*************************************************************************/

        public const int MasterTableID = 520;

        public int ResearchFrequencyReportID = 0;
        public int FormatID = 0;
        public int Month = 0;
        public int Year = 0;
        public string ReportName = "";
        public string FilePath = "";
        public bool NewReport = false;
        public int PersonnelFileDownloadID = 0;

        //for Filtering
        public bool ShowReport = false;
        //******************************************************************************

        //******************************************************************************
        public ReachFrequency() { }
        public ReachFrequency(int ResearchFrequencyID)
        {
            string localFunction = "ResearchFrequency()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-information");
                data.AddParam("@ResearchFrequencyID", ResearchFrequencyID);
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
            string localFunction = "ReachFrequency.LoadRecord()";

            try
            {
                this.ResearchFrequencyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchFrequencyReportID"));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.FilePath = DatabaseConnect.DataRowField(row, "FilePath");
                this.NewReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewReport"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
            }

            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //******************************************************************************

        //******************************************************************************
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ReachFrequency.MasterTableID, fieldName, this.ResearchFrequencyReportID, fieldValue);
        }
        public static string Update(int researchFrequencyReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ReachFrequency record = new ReachFrequency(researchFrequencyReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "ResearchFrequency.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@FilePath", this.FilePath);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                this.ResearchFrequencyReportID = data.NewID();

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
        //******************************************************************************

        //******************************************************************************

        public string GetDownloadLink()
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }

            return link;

        }
        public string GetFullPath()
        {
            string reportPath = CMM.Globals.ResearchFrequencyReportFilePath();

            string fullPath = reportPath + "\\" + this.FilePath;

            return fullPath;
        }

        public bool FileExists()
        {
            string fullPath = this.GetFullPath();

            if (Functions.FileExists(fullPath))
            {
                return true;
            }

            return false;
        }
        public string DION_DELETE_DownloadLink()
        {
            string link = Globals.ResearchFrequencyReportWebPath() + this.FilePath;
            return link;
        }
        //******************************************************************************

        //******************************************************************************
        public static bool Find(ReachFrequency[] reportList, string reportName)
        {
            bool fileFound = false;

            //loop through each current record and see if file is foung
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                ReachFrequency ResearchFrequency = reportList[counter];

                if (ResearchFrequency.ReportName == reportName)
                {
                    fileFound = true;
                    break;
                }
            }
            return fileFound;
        }
        //******************************************************************************

        //******************************************************************************
        
        public static ReachFrequency[] ReportListByFormat(Personnel personnel, int formatID)
        {
            Format[] formatPermissionList = Connect.FormatPermissionList(personnel);
            formatPermissionList = Array.FindAll(formatPermissionList, x => x.FormatID == formatID);

            return FullPermissionReportList(formatPermissionList);
        }
        public static ReachFrequency[] FullReportList()
        {
            //this will load all the Reports
            string localFunction = "ResearchFrequency.FullReportList";

            ReachFrequency[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-full-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new ReachFrequency[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new ReachFrequency();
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
        public static ReachFrequency[] NewReportList()
        {
            //this will load all the Reports
            string localFunction = "ReachFrequency.NewReportList";

            ReachFrequency[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-new-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new ReachFrequency[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new ReachFrequency();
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
     
        public static ReachFrequency[] FullPermissionReportList(Format[] validFormatList)
        {
            //get all the reports
            ReachFrequency[] reportList = FullReportList();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                //get the report
                ReachFrequency report = reportList[reportCounter];
                report.ShowReport = false;

                if (report.FileExists())
                {

                    for (int formatCounter = 0; formatCounter < validFormatList.Length; formatCounter++)
                    {
                        Format cmmFormat = validFormatList[formatCounter];
                        if (report.FormatID == cmmFormat.FormatID)
                        {
                            report.ShowReport = true;
                            break;
                        }
                    }
                }

            }

            //filter out all thee rports
            reportList = Array.FindAll(reportList, x => x.ShowReport == true);

            return reportList;

        }

        public static Personnel[] PersonnelEmailList()
        {
            //this will load all the Reports
            string localFunction = "ResearchFrequency.PersonnelEmailList";

            Personnel[] personnelList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-email-list");
                dt = data.GetData(true, localFunction);
                personnelList = new Personnel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    personnelList[counter] = new Personnel();
                    personnelList[counter].LoadRecord(row);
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
            return personnelList;

        }

        public static void ResetNewReports()
        {
            string localFunction = "ResearchFrequency.ResetNewReports()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "ResearchFrequencyReport_Process";
                data.AddParam("@Type", "research-frequency-report-new-report-reset");
                data.Execute();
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
        //******************************************************************************


        public class ProcessFiles
        {
            private const int CriticalMassMediaAppID = 217;


            public static void Process()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(ReachFrequency.ProcessFiles.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion

                //tracker for bad files
                string badFileList = "";
                int numFilesProcessed = 0;
                bool processSuccess = true;

                //first get a list of folders
                string rawDataFolder = CMM.Globals.ResearchFrequencyReportRawFilePath();
                string reportFolder = CMM.Globals.ResearchFrequencyReportFilePath();

                //Get the Format List
                CMM.Format[] formatList = CMM.Format.List();

                //get full list of reports
                CMM.ReachFrequency[] fullReportList = CMM.ReachFrequency.FullReportList();
                CMM.ReachFrequency[] newReportList = null;
                CMM.Personnel[] personnelList = null;

                //filter by the Excel Files 
                string[] fileEntries = Directory.GetFiles(rawDataFolder, "*.xlsm");
                foreach (string fileName in fileEntries)
                {
                    //get the file information
                    FileInfo fileInfo = new FileInfo(fileName);

                    //clean up the file name so we can parse out information
                    string parseFileName = Functions.LowerCase(fileInfo.Name);

                    try
                    {
                        parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of the .xlsm extension
                        parseFileName = Functions.cmm_replace(parseFileName, " tsl", ""); //get rid of the .xlslx extension
                        parseFileName = Functions.cmm_replace(parseFileName, " r&f", ""); //get rid of the .xlslx extension

                        //parse out the remaining information
                        string[] fileNameSplit = Functions.Split(parseFileName, " ");

                        string dateRange = fileNameSplit[fileNameSplit.Length - 1];
                        parseFileName = Functions.cmm_replace(parseFileName, dateRange, ""); //get rid of the date range

                        //now we should have the format name
                        string formatName = parseFileName;

                        //parse out the data range
                        string[] dateRangeSplit = Functions.Split(dateRange, "-");
                        string endDateRange = dateRangeSplit[1];

                        string stringYear = Functions.cmm_right(endDateRange, 2);
                        string monthName = Functions.cmm_replace(endDateRange, stringYear, "");

                        int year = Functions.cmm_cint(stringYear);
                        year = 2000 + year;
                        int monthNumber = Functions.GetMonthNumber(monthName);

                        //get the CMM Market
                        CMM.Format format = CMM.Format.FindByName(formatList, formatName);

                        //if we can't find a market, we have a problem
                        if (format.FormatID == 0)
                        {
                            badFileList += "<strong>Can't Find CMM Format:</strong>&nbsp;" + fileInfo.Name + "<br>";
                            processSuccess = false;
                        }
                        else
                        {
                            //build the month year combo
                            string monthYearCombo = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2);

                            //build report name
                            string reportName = monthYearCombo + " Research & Frequency " + format.FormatName;

                            //make sure the file name is clean for downloading
                            string downloadFileName = fileInfo.Name;
                            downloadFileName = Functions.CleanFileNameForDownload(downloadFileName);

                            //make sure the month year folder exists
                            string monthProcessingFolder = reportFolder + monthYearCombo + "\\";
                            Functions.DirectoryCreate(monthProcessingFolder);

                            //build the folder file name combo
                            string folderFileNameCombo = monthYearCombo + "\\" + downloadFileName;

                            //add the file name to the destingation folder
                            string fullDestinationLocation = monthProcessingFolder + downloadFileName;

                            //copy the file and remove it from the source
                            Functions.FileCopy(fileInfo.FullName, fullDestinationLocation, true);
                            bool fileExists = ReachFrequency.Find(fullReportList, reportName);

                            //if the file doesn't exists, then we will add it.
                            //Otherewise the same link should work
                            if (!fileExists)
                            {
                                //build a reference, and then add the information
                                ReachFrequency researchFrequency = new ReachFrequency();
                                researchFrequency.FormatID = format.FormatID;
                                researchFrequency.ReportName = reportName;
                                researchFrequency.Month = monthNumber;
                                researchFrequency.Year = year;
                                researchFrequency.ReportName = reportName;
                                researchFrequency.FilePath = folderFileNameCombo;
                                researchFrequency.Add();

                                //if it didn't return an ID it wasn't added
                                if (researchFrequency.ResearchFrequencyReportID == 0)
                                {
                                    badFileList += "<strong>Problem Adding File:</strong>&nbsp;" + fileInfo.Name + "<br>";
                                }
                                else
                                {
                                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                    fileDownloadLog.Update("ReportID", researchFrequency.ResearchFrequencyReportID);
                                    fileDownloadLog.Update("CriticalMassMediaAppID", CMM.ReachFrequency.CriticalMassMediaAppID);
                                    researchFrequency.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                    numFilesProcessed++;
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        badFileList += "<strong>Problem With File:</strong>&nbsp;" + fileInfo.Name + "<br>";
                        badFileList += "<strong>Error:</strong>&nbsp;" + ex.Message + "<hr>";
                        processSuccess = false;
                    }
                }


                //if there is an error, then send error message
                if (!processSuccess)
                {
                    //send out error message
                    CMM.Email.SendErrorEmail("Research & Frequency", badFileList);
                }

                //otherwise let's continue thee process
                if (processSuccess)
                {
                    //now we are doing, so do the processing for sending out the bad email and the market eamils
                    #region

                    //get the personnel list who get emails
                    personnelList = CMM.ReachFrequency.PersonnelEmailList();

                    //get a list of the new reports
                    newReportList = CMM.ReachFrequency.NewReportList();

                    for (int counter = 0; counter < personnelList.Length; counter++)
                    {
                        //get the user to work with
                        CMM.Personnel personnel = personnelList[counter];

                        SendEmailCheck(personnel, newReportList);
                    }

                    //reset the ne reprot count
                    CMM.ReachFrequency.ResetNewReports();

                    #endregion
                }
                
                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion
                
            }

            public static void SendEmailCheck(Personnel personnel, CMM.ReachFrequency[] newReportList)
            {
                //get the formats they have permission to
                Format[] formatList = Connect.FormatPermissionList(personnel);
                formatList = Format.ResetValidRecord(formatList, false);

                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    Format cmmFormat = formatList[formatCounter];

                    for (int reportCounter = 0;  reportCounter < newReportList.Length; reportCounter++)
                    {
                        CMM.ReachFrequency researchFrequency = newReportList[reportCounter];

                        if (researchFrequency.FormatID == cmmFormat.FormatID)
                        {
                            cmmFormat.ValidRecord = true;
                            break;
                        }
                    }
                }

                formatList = Array.FindAll(formatList, x => x.ValidRecord == true);


                if (formatList.Length > 0)
                {
                    SendEmail(personnel);
                }
            }
            public static void SendEmail(Personnel personnel)
            {
                Email email = new Email(Email.CONNECT, 251);

                //make updates to subject and message
                email.To = personnel.Email;

                //get the download log
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.CriticalMassMediaAppID = ReachFrequency.CriticalMassMediaAppID;
                email.Send();

            }

        }

        public class Connect
        {
            //******************************************************************************
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ReachFrequency.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }


                if (personnel.ResearchFrequencyAccess)
                {
                    return true;
                }


                if (personnel.ResearchFrequencyAllAccess)
                {
                    return true;
                }


                return false;
            }
            public static Format[] FullFormatList()
            {
                //this gets all the available stations that have a report
                string localFunction = "ResearchFrequency.Connet.FullFormatList";

                Format[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchFrequencyReport_Process";
                    data.AddParam("@Type", "research-frequency-report-full-format-list");
                    dt = data.GetData(true, localFunction);
                    theList = new Format[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Format();
                        theList[counter].LoadRecord(row);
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
                return theList;
            }
            public static Format[] FormatPermissionList(Personnel personnel)
            {
                ConnectPermissions[] permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
                //dion_delete permissionList = ConnectPermissions.PermissionListByPPMOnly(personnel, personnel.ResearchFrequencyAllAccess, permissionList);

                //permissionList = ConnectPermissions.
                //first get a list of available stations for that product line
                Format[] productFormatList = FullFormatList();

                //now filter out the stations that the user has access to from the list of available stations
                Format[] filteredFormatList = ConnectPermissions.FilterListBasedOnPermission(productFormatList, personnel, personnel.ResearchFrequencyAllAccess, permissionList);
                

                //return the list
                return filteredFormatList;
            }
            //******************************************************************************


        }
    }

}
