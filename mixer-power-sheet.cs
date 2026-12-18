using Microsoft.Graph.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.NPG;
using static System.Windows.Forms.LinkLabel;

namespace CMM
{
    public class MixerPowerSheet
    {
        //this is a project for DJ A-OH and uses Connect to manager reports for him

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 250;
        /*************************************************************************/

        /************************************************************************************************/
        public const int MasterTableID = 609;
        /************************************************************************************************/

        //the dateabase files
        public int MixerPowerReportID = 0;
        public int StationID = 0;
        public int PersonnelFileDownloadID = 0;
        public string DateAdded = "";
        public string AddedBy = "";


        public MixerPowerSheet.ScheduleDate[] ScheduleDateLog = null;
        public FinalMixerEvent[] ConsolidatedList = null;

        public CMM.Station CMMStation = null;

        public bool ValidRecord = false;

        public MixerPowerSheet()
        {
            this.ScheduleDateLog = new ScheduleDate[50];
            this.ScheduleDateLog = ScheduleDate.InitializeRecords(this.ScheduleDateLog);

            this.ConsolidatedList = new FinalMixerEvent[1000];
            this.ConsolidatedList = FinalMixerEvent.InitializeRecords(this.ConsolidatedList);

        }

        public MixerPowerSheet(int mixerPowerReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MixerPowerSheet()";

            try
            {
                data.StoredProcedure = "MixerPowerReport_Process";
                data.AddParam("@Type", "mixer-power-report-information");
                data.AddParam("@MixerPowerReportID", mixerPowerReportID);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MixerPowerSheet.LoadRecord(" + function + ")";

            try
            {
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.MixerPowerReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MixerPowerReportID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }

        /******************************************************************************************************/
        public static int Add(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "FileDownloadLog.Add()";
            FileDownloadLog fileDownloadLog = new FileDownloadLog();
            int mixerPowerReportID = 0;

            try
            {
                data.StoredProcedure = "MixerPowerReport_Process";
                data.AddParam("@Type", "mixer-power-report-add");
                data.AddParam("@StationID", stationID);
                mixerPowerReportID = data.NewID(true);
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

            return mixerPowerReportID;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MixerPowerSheet.MasterTableID, fieldName, this.MixerPowerReportID, fieldValue, trackChanges);
        }
        public static string Update(int mixerPowerReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MixerPowerSheet record = new MixerPowerSheet(mixerPowerReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /******************************************************************************************************/
        /******************************************************************************************************/


        /******************************************************************************************************/
        public static MixerPowerSheet[] ReportList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MixerPowerSheet[] reportList = new MixerPowerSheet[0];
            int counter = 0;
            string localFunction = "CMM.MixerPowerSheet.ReportList()";
            try
            {

                data.StoredProcedure = "MixerPowerReport_Process";
                data.AddParam("@Type", "mixer-power-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new MixerPowerSheet[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MixerPowerSheet();
                    reportList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return reportList;

        }

        public static Station[] StationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "CMM.MixerPowerSheet.StationList()";
            try
            {

                data.StoredProcedure = "MixerPowerReport_Process";
                data.AddParam("@Type", "mixer-power-report-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return stationList;

        }

        public static MixerPowerSheet FindReport(MixerPowerSheet[] reportList, int stationID)
        {
            CMM.MixerPowerSheet mixerPowerSheet = new MixerPowerSheet();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.MixerPowerSheet checkReport = reportList[reportCounter];
                if (checkReport.StationID == stationID)
                {
                    return checkReport;
                }
            }

            return mixerPowerSheet;
        }

        /******************************************************************************************************/

        /******************************************************************************************************/
        public string GetFieldData(string fieldName)
        {
            string returnValue = "";

            switch (fieldName)
            {
                case "DownloadLink":
                    returnValue = this.GetDownloadLink();
                    break;
                case "LastRunDate":
                    returnValue = this.WriteLastRunDate();
                    break;


            }

            return returnValue;

        }
        public string WriteLastRunDate()
        {
            string lastRunDate = "";

            if (this.MixerPowerReportID == 0)
            {
                lastRunDate = "N/A";
            }
            else
            {
                lastRunDate = Functions.cmm_date(this.DateAdded);
            }

            return lastRunDate;
        }
        public static string WriteNextRunDate(CMM.Station cmmStation)
        {
            string todaysDate = Functions.Today();

            int implementationDayOfWeek = cmmStation.GetImplementationDayOfWeek();
            int todayDayOfWeek = Functions.GetDayOfWeekNumber(implementationDayOfWeek);

            if (todayDayOfWeek == implementationDayOfWeek)
            {
                return todaysDate;
            }

            //otherwise
            for (int counter = 0; counter < 7; counter++)
            {
                string checkDate = Functions.DateAdd(todaysDate, "d", counter);
                int checkDayOfWeek = Functions.GetDayOfWeekNumber(checkDate);

                if (checkDayOfWeek == implementationDayOfWeek)
                {
                    return Functions.cmm_date(checkDate);
                }

            }

            return "N/A";
        }
        public string GetDownloadLink()
        {
            string downloadLink = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }

            return downloadLink;
        }

        /******************************************************************************************************/


        public static string GetServerFolder()
        {
            string folder = CMM.GlobalSettings.GetValue(395);
            return folder;

        }
        public static string GetMixerReport(int stationID, string startDate, string endDate, bool sendEmail = false)
        {
            MixerPowerSheet mixerPowerList = new MixerPowerSheet();
            mixerPowerList.StationID = stationID;
            mixerPowerList.CMMStation = new Station(mixerPowerList.StationID);

            int dateDiff = Functions.cmm_dateDiff(endDate, startDate);
            dateDiff++;

            CMM.Station cmmStation = new Station(stationID);

            CMM.CMMGSelectorServerStation gselectorServer = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            for (int counter = 0; counter < dateDiff; counter++)
            {
                string scheduleDate = Functions.DateAdd(startDate, "d", counter);
                Console.WriteLine(scheduleDate);
                mixerPowerList.ScheduleDateLog[counter].Date = scheduleDate;
                mixerPowerList.ScheduleDateLog[counter].ValidRecord = true;

                //get the log
                GSelectorScheduleLog[] eventLog = CMM.GSelectorScheduleLog.GetDataByGSelectorDJAH(gselectorServer.GSelectorServerDatabaseID, scheduleDate);
                mixerPowerList.ScheduleDateLog[counter].ParseOutEvent(eventLog);
            }


            //get rid of the the bad date logs
            mixerPowerList.ScheduleDateLog = Array.FindAll(mixerPowerList.ScheduleDateLog, x => x.ValidRecord);


            mixerPowerList = FinalMixerEvent.BuildFinalMixerEvent(mixerPowerList);



            string resultMessage = GenerateExcel(mixerPowerList, sendEmail);
            return resultMessage;
        }
        public static string GenerateExcel(MixerPowerSheet mixerPowerSheet, bool sendEmail)
        {
            FileDownloadLog fileDownloadLog = new FileDownloadLog();
            string errorMessage = "";
            CMM.MixerPowerSheet newReport = new MixerPowerSheet();

            try
            {
                int rowIndex = 0;
                int columnIndex = 0;
                int numColumnsPerDay = 4;
                int totalColumns = numColumnsPerDay * mixerPowerSheet.ScheduleDateLog.Length;
                string serverFolder = MixerPowerSheet.GetServerFolder();
                CMM.Station cmmStation = new CMM.Station(mixerPowerSheet.StationID);

                string filePath = serverFolder;
                filePath += cmmStation.StationName + "\\";
                Functions.DirectoryCreate(filePath);
                
                string fileName = cmmStation.StationName + "_MixerPowerSheet_" + Functions.DateTimeStamp() + ".xlsx";
                filePath += fileName;

                string stationFilePath = cmmStation.StationName + "\\" + fileName;

                CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);
                cmmExcelFile.AddDefaultMixerPowerSheet();

                /**************************************/
                /* Initializer Start Row  */
                /**************************************/
                rowIndex = -1;

                /**************************************/
                /*Station Call Letters Header Row */
                /**************************************/
                rowIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, 0, mixerPowerSheet.CMMStation.StationName);
                cmmExcelFile.MergeHeaderColumns(rowIndex, 0, totalColumns, mixerPowerSheet.CMMStation.StationName);

                /**************************************/
                /*Write Out the Date Headers */
                /**************************************/
                columnIndex = -1;
                rowIndex++; //increase the row
                for (int dayCounter= 0; dayCounter < mixerPowerSheet.ScheduleDateLog.Length; dayCounter++)
                {
                    MixerPowerSheet.ScheduleDate scheduleDate = mixerPowerSheet.ScheduleDateLog[dayCounter];

                    int dayStartColumn = columnIndex + 1;
                    int dateHeaderRow = rowIndex;
                    int endHeaderColumn = columnIndex + numColumnsPerDay - 1;

                    string dayOfWeek = Functions.GetDayOfWeekName(scheduleDate.Date);
                    string writeDayOfWeek = dayOfWeek + " - " + Functions.cmm_date(scheduleDate.Date);

                    //write out three blank columns
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(dateHeaderRow, columnIndex, "", "", 125); //time

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(dateHeaderRow, columnIndex, "", "", 200); //title

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(dateHeaderRow, columnIndex, "", "", 350); //artist

                    //write out the merge columns
                    cmmExcelFile.MergeHeaderColumns(dateHeaderRow, dayStartColumn, (numColumnsPerDay-1), writeDayOfWeek);

                    //write out blank column
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(dateHeaderRow, columnIndex, "","", 10);
                }

                /**************************************/
                /*Loop through each day and write out the data */
                /**************************************/
                columnIndex = -1;
                int eventStarterRow = rowIndex;

                for (int dayCounter = 0; dayCounter < mixerPowerSheet.ScheduleDateLog.Length; dayCounter++)
                {
                    MixerPowerSheet.ScheduleDate scheduleDate = mixerPowerSheet.ScheduleDateLog[dayCounter];

                    int day = Functions.GetDayOfMonth(scheduleDate.Date);
                    int month = Functions.GetMonthNumber(scheduleDate.Date);
                    int year = Functions.GetYear(scheduleDate.Date);

                    //for each day start back at the top
                    rowIndex = eventStarterRow;

                    for (int finalCounter = 0; finalCounter < mixerPowerSheet.ConsolidatedList.Length; finalCounter++)
                    {
                        MixerPowerSheet.FinalMixerEvent finalMixerEvent = mixerPowerSheet.ConsolidatedList[finalCounter];
                        int hour = finalMixerEvent.MixerHour;
                        DateTime dateTime = new DateTime(year, month, day, hour, 0, 0);


                        //new row
                        rowIndex++;

                        int startDayColumn = (dayCounter * numColumnsPerDay) - 1;

                        columnIndex = startDayColumn;
                        //write out the time
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, dateTime.ToString(), "datetime", "MIXER_POWER_SHEET_TIME_LABEL");

                        //title - but we will write mixer name
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalMixerEvent.MixerName, "", "MIXER_POWER_SHEET_TIME_LABEL");

                        //artist - but make it a blank
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "" , "", "MIXER_POWER_SHEET_TIME_LABEL");

                        //blank column
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10);

                        cmmExcelFile.Save();

                        //track if wrote any songs
                        int numSongsWritten = 0;

                        //find the daily event that matches the final event
                        for (int eventCounter = 0; eventCounter < scheduleDate.EventList.Length; eventCounter++)
                        {
                            MixerPowerSheet.MixerEvent mixerEvent = scheduleDate.EventList[eventCounter];

                            bool continueProcess = false;

                            if (mixerEvent.MixerNumber == finalMixerEvent.MixerName)
                            {
                                if (mixerEvent.Hour == finalMixerEvent.MixerHour)
                                {
                                    continueProcess = true;
                                }

                            }

                            if (continueProcess)
                            {
                                for (int songCounter = 0; songCounter < mixerEvent.SongList.Length; songCounter++)
                                {
                                    MixerPowerSheet.MixerSongs song = mixerEvent.SongList[songCounter];

                                    rowIndex++;
                                    columnIndex = startDayColumn;
                                    numSongsWritten++;

                                    string writeClass = "";


                                    switch (song.Category)
                                    {
                                        case "B":
                                        case "M":
                                        case "N":
                                            writeClass = "MIXER_POWER_SHEET_NEW_CATEGORY";
                                            break;
                                    }
                                    //write out the time (which for this row is nothing)
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "");

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, song.SongTitle, "", writeClass);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, song.ArtistName, "", writeClass);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10);

                                }
                                break; //breakout out of event counter
                            }
                        }
                       
                        //if we need to write out more rows, becasue we have more over all songs, then that one has
                        for (int additionalCounter = (numSongsWritten + 1); additionalCounter <= finalMixerEvent.MaxSongs; additionalCounter++)
                        {

                            rowIndex++;
                            columnIndex = startDayColumn;

                            //write out the time (which for this row is nothing)
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "MIXER_POWER_SHEET_NO_SONG");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "MIXER_POWER_SHEET_NO_SONG");

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10);

                        }

                        cmmExcelFile.Save();



                    }

                    //add the end of the day, write a blank column
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10); //time

                }

                //save the file
                cmmExcelFile.Save();

                int newMixerPowerSheetReportID = CMM.MixerPowerSheet.Add(mixerPowerSheet.StationID);
                newReport = new MixerPowerSheet(newMixerPowerSheetReportID);


                fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", newReport.MixerPowerReportID);
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.MixerPowerSheet.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", stationFilePath);
                newReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                if (sendEmail)
                {
                    int userID = Functions.ConnectUserID();
                    Personnel personnel = new Personnel(userID);

                    CMM.Email cmmEmail = new Email(Email.CONNECT, 328);
                    cmmEmail.To = personnel.Email;
                    cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[STATION]", cmmStation.StationName);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[STATION]", cmmStation.StationName);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                    cmmEmail.AttachmentLocation = filePath;
                    cmmEmail.Send();
                }
            }

            catch
            {
                errorMessage = "There was a problem";
            }

            if (newReport.MixerPowerReportID > 0)
            {
                return CMM.JSON.jsonWrite(true, newReport.MixerPowerReportID.ToString());
            }
            else
            {
                if (string.IsNullOrEmpty(errorMessage))
                {
                    errorMessage = "There was a problem";
                }
                return CMM.JSON.jsonWrite(false, errorMessage);
            }


        }

        public class ScheduleDate
        {
            public string Date = "";
            public MixerEvent[] EventList = null;

            public bool ValidRecord = false;
            public ScheduleDate()
            {
                this.EventList = new MixerEvent[50];
                this.EventList = MixerEvent.InitializeRecords(this.EventList);
            }

            public static MixerPowerSheet.ScheduleDate[] InitializeRecords(MixerPowerSheet.ScheduleDate[] dateList)
            {
                for (int counter = 0; counter < dateList.Length; counter++)
                {
                    dateList[counter] = new MixerPowerSheet.ScheduleDate();
                    dateList[counter].ValidRecord = false;
                }

                return dateList;
            }

            public void ParseOutEvent(GSelectorScheduleLog[] eventLog)
            {
                int eventCounter = -1;
                for (int counter = 0; counter < eventLog.Length; counter++)
                {
                    GSelectorScheduleLog eventRecord = eventLog[counter];

                    bool isMixStart = false;

                    if ((eventRecord.ProgramElement_Category == "MX1") || (eventRecord.ProgramElement_Category == "MX2"))
                    {
                        isMixStart = true;
                    }
                    if ((eventRecord.BreakTitle == "MIX 1 START") || (eventRecord.BreakTitle == "MIX 2 START"))
                    {
                        isMixStart = true;
                    }

                    Console.WriteLine("Event Type: #" + counter + " | " + eventRecord.EntryType + " | CATEGORY " + eventRecord.ProgramElement_Category);
                    if (isMixStart)
                    {
                        eventCounter++;
                        this.EventList[eventCounter] = new MixerEvent();
                        this.EventList[eventCounter].ValidRecord = true;
                        this.EventList[eventCounter].MixerTime = eventRecord.ScheduledTime;
                        this.EventList[eventCounter].MixerNumber = eventRecord.ProgramElement_Category;
                        if (string.IsNullOrEmpty(this.EventList[eventCounter].MixerNumber))
                        {
                            this.EventList[eventCounter].MixerNumber = eventRecord.BreakTitle;
                        }

                        this.EventList[eventCounter].Hour = Functions.GetHour(eventRecord.ScheduledTime) ;


                        int songIndex = -1;
                        for (int songCounter= (counter +1); songCounter < eventLog.Length; songCounter++)
                        {
                            GSelectorScheduleLog subEventRecord = eventLog[songCounter];

                            string elementType = subEventRecord.EntryType;
                            Console.WriteLine("--" + elementType + " |  CATEGORY: " + subEventRecord.ProgramElement_Category);

                            if (elementType == "Song")
                            {
                                songIndex++;
                                this.EventList[eventCounter].SongList[songIndex] = new MixerSongs();
                                this.EventList[eventCounter].SongList[songIndex].ValidRecord = true;
                                this.EventList[eventCounter].SongList[songIndex].ArtistName = subEventRecord.ArtistName;
                                this.EventList[eventCounter].SongList[songIndex].SongTitle = subEventRecord.SongTitle;
                                this.EventList[eventCounter].SongList[songIndex].Category = subEventRecord.Category;

                                Console.WriteLine("SONG --" + subEventRecord.ArtistName + " | " + subEventRecord.SongTitle);

                            }

                            //then we are done
                            bool isMixEnd = false;

                            if (subEventRecord.BreakTitle == "END OF MIX")
                            {
                                isMixEnd = true;
                            }
                            if (isMixEnd)
                            {
                                this.EventList[eventCounter].SongList = Array.FindAll(this.EventList[eventCounter].SongList, x => x.ValidRecord);

                                counter = songCounter-1;
                                break;
                            }
                        }

                    }
                }


                this.EventList = Array.FindAll(this.EventList, x => x.ValidRecord);

            }
        }
        public class FinalMixerEvent
        {
            public int MixerHour = 0;
            public string MixerName = "";
            public int MaxSongs = 0;

            public bool ValidRecord = false;

            public FinalMixerEvent()
            {

            }

            public static MixerPowerSheet.FinalMixerEvent[] InitializeRecords(MixerPowerSheet.FinalMixerEvent[] list)
            {
                for (int counter = 0; counter < list.Length; counter++)
                {
                    list[counter] = new MixerPowerSheet.FinalMixerEvent();
                    list[counter].ValidRecord = false;
                }

                return list;
            }

            public static MixerPowerSheet BuildFinalMixerEvent(MixerPowerSheet mixerPowerSheet)
            {
                int finalIndex = -1;

                for (int dateCounter= 0; dateCounter < mixerPowerSheet.ScheduleDateLog.Length; dateCounter++)
                {
                    MixerPowerSheet.ScheduleDate scheduleDate = mixerPowerSheet.ScheduleDateLog[dateCounter];

                    for (int eventCounter= 0; eventCounter < scheduleDate.EventList.Length; eventCounter++)
                    {
                        MixerPowerSheet.MixerEvent mixerEvent = scheduleDate.EventList[eventCounter];
                        int numEventSongs = mixerEvent.SongList.Length;

                        bool finalFound = false;

                        for (int finalCounter = 0; finalCounter < mixerPowerSheet.ConsolidatedList.Length; finalCounter++)
                        {
                            MixerPowerSheet.FinalMixerEvent finalEvent = mixerPowerSheet.ConsolidatedList[finalCounter];


                            if (finalEvent.MixerHour == mixerEvent.Hour)
                            {
                                if (finalEvent.MixerName == mixerEvent.MixerNumber)
                                {
                                    if (finalEvent.MaxSongs < numEventSongs)
                                    {
                                        finalEvent.MaxSongs = numEventSongs;
                                    }
                                    finalFound = true;
                                    break;
                                }
                            }
                        }

                        if (!finalFound)
                        {
                            finalIndex++;
                            mixerPowerSheet.ConsolidatedList[finalIndex].ValidRecord = true;
                            mixerPowerSheet.ConsolidatedList[finalIndex].MaxSongs = numEventSongs;
                            mixerPowerSheet.ConsolidatedList[finalIndex].MixerName = mixerEvent.MixerNumber;
                            mixerPowerSheet.ConsolidatedList[finalIndex].MixerHour = mixerEvent.Hour;

                            if (1 == 2)
                            {

                                if (mixerEvent.Hour == 0)
                                {
                                    mixerPowerSheet.ConsolidatedList[finalIndex].MixerHour = 24;
                                }
                            }
                        }
                    }
                }

                //get rid of records
                mixerPowerSheet.ConsolidatedList = Array.FindAll(mixerPowerSheet.ConsolidatedList, x => x.ValidRecord);


                //now sort
                mixerPowerSheet.ConsolidatedList = mixerPowerSheet.ConsolidatedList.OrderBy(t => t.MixerHour).ThenBy(t => t.MixerName).ToArray();

                return mixerPowerSheet;
            }

        }
        public class MixerEvent
        {
            public string MixerTime = "";
            public string MixerNumber = ""; //MX1 MX2
            public MixerSongs[] SongList = null;

            public int Hour = 0;


            public bool ValidRecord = false;

            public MixerEvent()
            {
                this.SongList = new MixerSongs[500];
                this.SongList = MixerSongs.InitializeRecords(this.SongList);
            }

            public static MixerPowerSheet.MixerEvent[] InitializeRecords(MixerPowerSheet.MixerEvent[] mixerList)
            {
                for (int counter = 0; counter < mixerList.Length; counter++)
                {
                    mixerList[counter] = new MixerPowerSheet.MixerEvent();
                    mixerList[counter].ValidRecord = false;
                }

                return mixerList;
            }


        }
        public class MixerSongs
        {
            public string ArtistName = "";
            public string SongTitle = "";
            public string Category = "";

            public bool ValidRecord = false;

            public MixerSongs()
            {
              


           
            }

            public static MixerSongs[] InitializeRecords(MixerSongs[] mixerSongList)
            {
                for (int counter=  0; counter < mixerSongList.Length; counter++)
                {
                    mixerSongList[counter] = new MixerSongs();
                    mixerSongList[counter].ValidRecord = false;
                }

                return mixerSongList;
            }
        }
        
        
        /******************************************************************************************************/
        /******************************************************************************************************/
        public class Connect
        {

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MixerPowerSheet.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }

                #endregion


                //if they have global access the have access to everything
                if (personnel.MixerPowerSheetAccess) 
                {
                    return true;
                }

                return false;
            }
        }
        /******************************************************************************************************/
        /******************************************************************************************************/

        public class MusicSheet
        {

            public MusicSheet() { }

            public static void UpdateFile(int stationID)
            {
                CMM.Station station = new CMM.Station(stationID);
                string fileName = "KRRL Master Music List 2024.xlsx";

                string uploadPath = Globals.TemporaryProcessingPath();

                CMM.Project project = CMM.Test.GetLastCalloutProject(stationID);
                CMM.Test.TestData testData = new CMM.Test.TestData(project.ProjectID);

            }
        }
    }
}
