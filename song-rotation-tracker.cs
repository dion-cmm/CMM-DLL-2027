using System;
using System.Data;

namespace CMM
{
    public class SongRotationTracker
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 127;
        /*************************************************************************/

        /************************************************************************************************/
        /* Connect Access/Permissions */
        /************************************************************************************************/
        public static bool Access(Personnel personnel)
        {

            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongRotationTracker.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }

            #endregion


            if (personnel.GlobalAccess)
            {
                return true;
            }

            if (personnel.SongRotationTrackerAllAccess)
            {
                return true;
            }
            if (personnel.SongRotationTrackerAccess)
            {
                return true;
            }


            return false;
        }
        public static Station[] FullStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            string localFunction = "SongRotationTracker.FullStationList()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "SongRotationTracker_Process";
                data.AddParam("@Type", "song-rotation-tracker-full-station-list");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel,personnel.SongRotationTrackerAllAccess);

            //return the list
            return filteredStationList;

        }
        /*******************************************************************************************************/
        public static string GenerateReport(int personnelID, int stationID, string startDate, string endDate, int fontStyleID, int toleranceMinutes, bool dp1, bool dp2, bool dp3, bool dp4, bool dp5, int minimnumNumConflicts, int minimnumNumSameTimeConflicts)
        {
            //get the application and load the help list
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongRotationTracker.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //make sure we have a valid station
            #region
            if (stationID == 0)
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(776));
            }
            #endregion

            #region
            //make sure we have valid dates
            if ((string.IsNullOrEmpty(startDate)) || (string.IsNullOrEmpty(endDate)))
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(777));
            }
            #endregion

            ResearchAnalystReport songRotationTrackerReport = new ResearchAnalystReport();
            songRotationTrackerReport.PersonnelID = personnelID;
            songRotationTrackerReport.ResearchAnalystReportTypeID = CMM.ResearchAnalystReport.RESEARCH_ANALYST_SONG_ROTATION_TRACKER;
            songRotationTrackerReport.Add();

        //    songRotationTrackerReport.PrimaryStationID = stationID;
          //  songRotationTrackerReport.Update("PrimaryStationID", songRotationTrackerReport.PrimaryStationID);

            songRotationTrackerReport.FontStyleID = fontStyleID;
            songRotationTrackerReport.Update("FontStyleID", songRotationTrackerReport.FontStyleID);

            songRotationTrackerReport.DP1 = dp1;
            songRotationTrackerReport.DP2 = dp2;
            songRotationTrackerReport.DP3 = dp3;
            songRotationTrackerReport.DP4 = dp4;
            songRotationTrackerReport.DP5 = dp5;

            songRotationTrackerReport.ToleranceMinutes = toleranceMinutes;
            songRotationTrackerReport.MinimnumNumConflicts = minimnumNumConflicts;
            songRotationTrackerReport.MinimnumNumSameTimeConflicts = minimnumNumSameTimeConflicts;

            CMM.ResearchAnalystReport.AirplayLog airplayLog = new CMM.ResearchAnalystReport.AirplayLog();
            airplayLog.ResearchAnalystReportID = songRotationTrackerReport.ResearchAnalystReportID;
            airplayLog.Add();
            airplayLog.Update("TabName", "Song Tracker");
            int researchAnalystReportAirplayLogID = airplayLog.ResearchAnalystReportAirplayLogID;

            //get the number of days and add one because it doesn't include the last day
            int numDays = Functions.cmm_dateDiff(endDate, startDate, "d");
            numDays++;

            //now that we either have the new ID we can add the stations
            for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
            {
                int tempPrimaryStationID = 0;

                string currentDate = Functions.DateAdd(startDate, "d", dayCounter);

                CMM.ResearchAnalystReport.AirplayLogStation airplayLogStation = new CMM.ResearchAnalystReport.AirplayLogStation();
                airplayLogStation.ResearchAnalystReportAirplayLogID = researchAnalystReportAirplayLogID;
                airplayLogStation.StationID = stationID;
                airplayLogStation.AirplayLogDate = currentDate;
                airplayLogStation.AirplayLogDateYesterday = false;
                airplayLogStation.Add();

               
            }

            //get the primary station
            CMM.Station cmmStation = new Station(stationID);

            //name the report
            songRotationTrackerReport.ReportName = cmmStation.StationName + " Song Rotation Tracker: " + Functions.Today();
            songRotationTrackerReport.Update("ReportName", songRotationTrackerReport.ReportName);

            //add the station
            ResearchAnalystReport.Station.Add(songRotationTrackerReport.ResearchAnalystReportID, stationID);

            //let's create the report
            GenerateReport(songRotationTrackerReport);

            if (songRotationTrackerReport.ProcessSuccess)
            {
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(songRotationTrackerReport.PersonnelID);

                downloadLog.CriticalMassMediaAppID = SongRotationTracker.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = songRotationTrackerReport.FileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                downloadLog.ReportID = songRotationTrackerReport.ResearchAnalystReportID;
                downloadLog.Update("ReportID", downloadLog.ReportID);

                songRotationTrackerReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                songRotationTrackerReport.Update("PersonnelFileDownloadID", songRotationTrackerReport.PersonnelFileDownloadID);

                //turn of the Create Now process
                songRotationTrackerReport.Update("FrequencyTypeCreateNow", 0);

                //send out the email that it's finished
                SongRotationTracker.SendReportEmail(songRotationTrackerReport);

                return JSON.jsonWrite(true, "done");
            }

            else
            {
                return JSON.jsonWrite(false, songRotationTrackerReport.ProcessErrorMessage);
            }
        }
        public static string GenerateReport()
        {           
            int stationID = CMM.Functions.FormDataNumber("StationID");
            string startDate = CMM.Functions.FormDataDate("StartDate");
            string endDate = CMM.Functions.FormDataDate("EndDate");            
            int toleranceMinutes = CMM.Functions.FormDataNumber("ToleranceMinutes");
            int fontStyleID = CMM.Functions.FormDataNumber("FontStyleID");
            bool dp1 = CMM.Functions.FormDataBool("DP1");
            bool dp2 = CMM.Functions.FormDataBool("DP2");
            bool dp3 = CMM.Functions.FormDataBool("DP3");
            bool dp4 = CMM.Functions.FormDataBool("DP4");
            bool dp5 = CMM.Functions.FormDataBool("DP5");
            int personnelID = Functions.ConnectUserID();
            int minimnumNumConflicts = CMM.Functions.FormDataNumber("MinimnumNumConflicts");
            int minimnumNumSameTimeConflicts = CMM.Functions.FormDataNumber("MinimnumNumSameTimeConflicts");

            return GenerateReport(personnelID, stationID, startDate, endDate, fontStyleID, toleranceMinutes, dp1, dp2, dp3, dp4, dp5, minimnumNumConflicts, minimnumNumSameTimeConflicts);

        }      
        public static string GenerateReport(ResearchAnalystReport songRotationTrackerReport, bool validateSpinsDates = true)
        {
            try
            {
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(SongRotationTracker.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //initialize the processing status
                songRotationTrackerReport.ProcessSuccess = true;

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return "";
                }

                //create the folder and file name
                #region
                songRotationTrackerReport.GetFullPath();
                #endregion

                //-----------------------------------------------------------------------------------------
                //load stations
                //-----------------------------------------------------------------------------------------
                #region
                songRotationTrackerReport.LoadStations();
                if (!songRotationTrackerReport.ProcessSuccess)
                {
                    return "";
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //load the airplay logs
                //-----------------------------------------------------------------------------------------
                #region
                songRotationTrackerReport.LoadAirplayLogs(true, true); //load the stations for each log and the daily spins
                if (!songRotationTrackerReport.ProcessSuccess)
                {
                    return "";
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //now get a list of all the songs from test data and spin counts and dupe them out
                //-----------------------------------------------------------------------------------------
                #region
                songRotationTrackerReport.GetUniqueSongs(true);
                if (!songRotationTrackerReport.ProcessSuccess)
                {
                    return "";
                }
                #endregion
              
                //-----------------------------------------------------------------------------------------
                //sort by artist title
                //-----------------------------------------------------------------------------------------
                #region
                NPG.Song.SortByArtistTitle(songRotationTrackerReport.UniqueSongList);
                #endregion

                //let's compute the Station Tracker
                songRotationTrackerReport.ComputeSongRotationTracking();


                //now we have the information, let's built the file          
                cmmProcessingApp.CurrentProcessingMessage = "Step 1 of 2:  Create File";
                cmmProcessingApp.UpdateProcessingLog();
                CMM.SongRotationTracker.Excel.GenerateExcelFile(songRotationTrackerReport);


                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return "";

            }
            catch
            {

                return "";

            }


        }
        
        public static void SendReportEmail(ResearchAnalystReport songRotationTrackerReport)
        {
            //build the new email
            Email email = new Email(Email.CONNECT, 169); //airplay log

            //and who to send it to
            Personnel personnel = new Personnel(songRotationTrackerReport.PersonnelID);

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", songRotationTrackerReport.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", songRotationTrackerReport.ReportName);
            email.To = personnel.Email;

            //get the download log
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(songRotationTrackerReport.PersonnelFileDownloadID);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
            email.CriticalMassMediaAppID = SongRotationTracker.CriticalMassMediaAppID;
                email.Send();

        }
        /*******************************************************************************************************/

        //**************************************************************************************//        
        public class Excel
        {
            public static void GenerateExcelFile(ResearchAnalystReport songRotationTracker)
            {
                string localFunction = "SongRotationTracker.Excel.GenerateExcelFile";

                int rowIndex = 0;
                int columnIndex = 0;

                try
                {
                    //remove the file if already exists
                    CMM.Functions.FileRemove(songRotationTracker.FullFilePath);

                    //initializer the file
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(songRotationTracker.FullFilePath, false, songRotationTracker.FontStyleID);
                    cmmExcelFile.FreezeHeader();

                    /******************************/
                    //Header Row
                    /******************************/
                    #region

                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "Title");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Daypart");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Original\nDate","",175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Conflict\nDate","",175);                    
                    #endregion

                    //count how many options/breakouts we want to show we need               
                    for (int songCounter = 0; songCounter < songRotationTracker.UniqueSongList.Length; songCounter++)
                    {
                        #region
                        NPG.Song npgSong = songRotationTracker.UniqueSongList[songCounter];

                        string currentDateTime = "";
                        if (npgSong.RotationTrackerLog.Length > 0)
                        {
                            //check to make sure we want to show the conflicts
                            if (npgSong.RotationTrackerLog.Length >= songRotationTracker.MinimnumNumConflicts)
                            {
                                //now write out each conflict
                                bool recordWritten = false;
                                for (int trackerCounter = 0; trackerCounter < npgSong.RotationTrackerLog.Length; trackerCounter++)
                                {
                                   RotationTracker rotationTracker = npgSong.RotationTrackerLog[trackerCounter];

                                    //compute the number of same time conflicts
                                    #region
                                    int sameTimeConflictCounter = 0;
                                    for (int trackerConflictCounter = 0; trackerConflictCounter < npgSong.RotationTrackerLog.Length; trackerConflictCounter++)
                                    {
                                        RotationTracker rotationConflictTracker = npgSong.RotationTrackerLog[trackerConflictCounter];

                                        //if we have a new start date then make a new line
                                        if ((rotationTracker.OriginalDateTime == rotationConflictTracker.OriginalDateTime))
                                        {
                                            sameTimeConflictCounter++;
                                        }                                       
                                    }
                                    #endregion

                                    //only if we meet the threshold of the SameTimeConflicts
                                    if (sameTimeConflictCounter >= songRotationTracker.MinimnumNumSameTimeConflicts)
                                    {
                                        //reset values for the new row
                                        rowIndex++;

                                        //if we have a new start date then make a new line
                                        if ((currentDateTime != rotationTracker.OriginalDateTime) && (!string.IsNullOrEmpty(currentDateTime)))
                                        {
                                            rowIndex++;
                                        }

                                        recordWritten = true;
                                        //MediabaseSongID
                                        columnIndex = 0;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.MediabaseSongID);

                                        //artist
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.ArtistName());

                                        //title
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.SongTitle);

                                        //get the day part information
                                        #region
                                        string dayPartName = "";
                                        if (rotationTracker.DP1)
                                        {
                                            dayPartName = "DP1";
                                        }
                                        if (rotationTracker.DP2)
                                        {
                                            dayPartName = "DP2";
                                        }
                                        if (rotationTracker.DP3)
                                        {
                                            dayPartName = "DP3";
                                        }
                                        if (rotationTracker.DP4)
                                        {
                                            dayPartName = "DP4";
                                        }
                                        if (rotationTracker.DP5)
                                        {
                                            dayPartName = "DP5";
                                        }
                                        #endregion

                                        //DP
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayPartName);

                                        //original
                                        columnIndex++;
                                        string convertOriginalDateTime = Functions.ConvertDateTime(rotationTracker.OriginalDateTime, true);
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, convertOriginalDateTime, "time");

                                        //conflit
                                        columnIndex++;
                                        string convertConflitDateTime = Functions.ConvertDateTime(rotationTracker.ConflictDateTime, true);
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, convertConflitDateTime, "time");

                                        //keep track
                                        currentDateTime = rotationTracker.OriginalDateTime;
                                    }
                                    
                                }
                               
                                
                                //create a blank line
                                if (recordWritten)
                                {
                                    rowIndex++;
                                }
                            }                                                       
                        }





                        #endregion
                    }

                    //save the file
                    cmmExcelFile.Save();

                    //set the processing essage
                    songRotationTracker.ProcessSuccess = true;
                    songRotationTracker.ProcessErrorMessage = "Excel File Created";

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("ReportID", songRotationTracker.ResearchAnalystReportID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    


                    songRotationTracker.ProcessSuccess = false;
                    songRotationTracker.ProcessErrorMessage = ex.Message;


                }

            }
        }
        //**************************************************************************************//
    }
}
