using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class MarcReports
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 220;
        /*************************************************************************/


        public class CRGReport
        {

            public int MediabaseStationID = 0;
            public DayPartResults[] ResultList = null;

            public class DayPartResults
            {
                public string DayPartName = "";
                public int StartHour = 0;
                public int EndHour = 0;

                public int G_Songs = 0;
                public int G_Spins = 0;
                
                public int R_Songs = 0;
                public int R_Spins = 0;

                public int C_Songs = 0;
                public int C_Spins = 0;

                public int TotalSpins = 0;
                public int TotalSongs = 0;

                public DayPartResults() { }


                public void GetResults(NPG.Song[] npgSongList, CMM.MediabaseAirPlayLogs[] airplayLogList, int startHour, int endHour, string dayPartName)
                {

                    this.DayPartName = dayPartName;

                    int currentMediabaseSongID = 0;
                    for (int counter = 0; counter < airplayLogList.Length; counter++)
                    {
                        MediabaseAirPlayLogs mediabaseAirPlay = airplayLogList[counter];

                        if ((mediabaseAirPlay.HourPart >= startHour) && (mediabaseAirPlay.HourPart <= endHour))
                        {
                            NPG.Song npgSong = NPG.Song.FindByMediabaseSongID(npgSongList, mediabaseAirPlay.MediabaseSongID);

                            if (currentMediabaseSongID != mediabaseAirPlay.MediabaseSongID)
                            {
                                switch (npgSong.GRC)
                                {
                                    case "G":
                                        this.G_Songs++;
                                        break;
                                    case "R":
                                        this.R_Songs++;
                                        break;
                                    case "C":
                                        this.C_Songs++;
                                        break;
                                }
                                this.TotalSongs++;

                            }


                            switch (npgSong.GRC)
                            {
                                case "G":
                                    this.G_Spins++;
                                    break;
                                case "R":
                                    this.R_Spins++;
                                    break;
                                case "C":
                                    this.C_Spins++;
                                    break;

                            }
                            this.TotalSpins++;
                        }

                        currentMediabaseSongID = mediabaseAirPlay.MediabaseSongID;
                    }
                }
            }


            public CRGReport() { }
            public static CMM.Song[] GetSongList(string startDate, string endDate, int mediabaseStationID, int cmmFormatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                CMM.Song[] list = null;

                try
                {

                    data.StoredProcedure = "MarcReport_Process";
                    data.AddParam("@Type", "marc-urban-song-list");
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@CMMFormatID", cmmFormatID);
                    dt = data.GetData(true, "Marc");

                    list = new CMM.Song[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new CMM.Song();

                        list[rowCounter].LoadRecord(row);
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.List", Functions.WebsiteRootLocation());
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

            public static CMM.MediabaseAirPlayLogs[] GetAirplayLogList(string startDate, string endDate, int mediabaseStationID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                CMM.MediabaseAirPlayLogs[] list = null;

                try
                {

                    data.StoredProcedure = "MarcReport_Process";
                    data.AddParam("@Type", "marc-urban-airplay-list");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, "Marc");

                    list = new CMM.MediabaseAirPlayLogs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new CMM.MediabaseAirPlayLogs();

                        list[rowCounter].LoadRecord(row, "Marc");
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.List", Functions.WebsiteRootLocation());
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
            public static CMM.Mediabase.MediabaseStation[] GetMediabaseStationList(string startDate, string endDate, int cmmFormatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                CMM.Mediabase.MediabaseStation[] list = null;

                try
                {

                    data.StoredProcedure = "MarcReport_Process";
                    data.AddParam("@Type", "marc-urban-station-list");
                    data.AddParam("@CMMFormatID", cmmFormatID);
                    dt = data.GetData(true, "Marc");

                    list = new CMM.Mediabase.MediabaseStation[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new CMM.Mediabase.MediabaseStation();

                        list[rowCounter].LoadRecord(row, "Marc");
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.List", Functions.WebsiteRootLocation());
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

            public static string BuildReport(int personnelID, string startDate, string endDate, int cmmFormatID)
            {
                endDate = Functions.DateAdd(endDate, "d", 1);
                CMM.Mediabase.MediabaseStation[] mediabaseStationList = GetMediabaseStationList(startDate, endDate, cmmFormatID);
                CMM.Format cmmFormat = new Format(cmmFormatID);

                
                CRGReport[] urbanReportList = new CRGReport[mediabaseStationList.Length];

                for (int stationCounter = 0; stationCounter < mediabaseStationList.Length; stationCounter++)
                {
                    CMM.Mediabase.MediabaseStation mediabaseStation = mediabaseStationList[stationCounter];
                    urbanReportList[stationCounter] = new CRGReport();
                    urbanReportList[stationCounter].MediabaseStationID = mediabaseStation.MediabaseStationID;


                    CMM.Song[] songList = GetSongList(startDate, endDate, mediabaseStation.MediabaseStationID, cmmFormatID);
                    CMM.NPG.Song[] npgsongList = new NPG.Song[songList.Length];
                    for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                    {
                        CMM.Song cmmSong = songList[songCounter];

                        npgsongList[songCounter] = new NPG.Song();
                        npgsongList[songCounter].MediabaseSongID = cmmSong.MediabaseSongID;

                    }

                    npgsongList = CMM.NPG.Song.SetGenreTempoCRG(npgsongList, cmmFormat.MediabaseFormatID);


                    CMM.MediabaseAirPlayLogs[] airplayLogs = GetAirplayLogList(startDate, endDate, mediabaseStation.MediabaseStationID);

                    airplayLogs = airplayLogs.OrderBy(a => a.MediabaseSongID).ToList().ToArray();

                    urbanReportList[stationCounter].ResultList = new DayPartResults[6];

                    urbanReportList[stationCounter].ResultList[0] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[0].GetResults(npgsongList, airplayLogs, 6, 10, "6a-10a");

                    urbanReportList[stationCounter].ResultList[1] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[1].GetResults(npgsongList, airplayLogs, 10, 14, "10a-2p");

                    urbanReportList[stationCounter].ResultList[2] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[2].GetResults(npgsongList, airplayLogs, 14, 19, "2p-7p");

                    urbanReportList[stationCounter].ResultList[3] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[3].GetResults(npgsongList, airplayLogs, 19, 23, "7p-12a");

                    urbanReportList[stationCounter].ResultList[4] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[4].GetResults(npgsongList, airplayLogs, 6, 23, "6a-12a");

                    urbanReportList[stationCounter].ResultList[5] = new DayPartResults();
                    urbanReportList[stationCounter].ResultList[5].GetResults(npgsongList, airplayLogs, 0, 23, "Mid-Mid");

                }


                CreateExcelFile(personnelID, cmmFormatID, urbanReportList);

                return CMM.JSON.jsonWrite(true, "You need to enter a name");
            }

            public static void CreateExcelFile(int personnelID, int cmmFormatID, CRGReport[] urbanReportList)
            {
                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";

                CMM.Format cmmFormat = new Format(cmmFormatID);


                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);
                folderPath += "marc-report\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = cmmFormat.FormatName + "_" + Functions.DateTimeStamp() + ".xlsx";
                string fullPath = folderPath + excelFileName;

                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;
                int worksheetCounter = -1;

                for (int stationCounter = 0; stationCounter < urbanReportList.Length; stationCounter++ )
                {
                    CRGReport urbanReport = urbanReportList[stationCounter];
                    CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(urbanReport.MediabaseStationID);


                    worksheetCounter++;

                    cmmExcel.NewWorkSheet(worksheetCounter, mediabaseStation.MediabaseStationName);
                    cmmExcel.FreezePane(1, 0);

                    columnIndex = -1; //reset the column index
                    rowIndex = -1; //reset the row index

                    //header
                    rowIndex++;
                    #region
                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "Day Part", "", 150);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "Total Songs", "", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "Total Spins", "", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "G Songs", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "G Spins", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "G %", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "R Songs", "", 75);
                    
                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "R Spins", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "R %", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "C Songs", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "C Spins", "", 75);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, "C %", "", 75);


                    #endregion

                    #region
                    //let's loop through each day part
                    for (int counter = 0; counter < urbanReport.ResultList.Length; counter++)
                    {
                        CMM.MarcReports.CRGReport.DayPartResults dayPartResults = urbanReport.ResultList[counter];

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.DayPartName);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.TotalSongs);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.TotalSpins);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.G_Songs);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.G_Spins);

                        double gPercent = Functions.cmm_divide(dayPartResults.G_Spins, dayPartResults.TotalSpins);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, gPercent, "percent-one-decimal");



                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.R_Songs);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.R_Spins);

                        double rPercent = Functions.cmm_divide(dayPartResults.R_Spins, dayPartResults.TotalSpins);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, rPercent, "percent-one-decimal");




                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.C_Songs);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayPartResults.C_Spins);

                        double cPercent = Functions.cmm_divide(dayPartResults.C_Spins, dayPartResults.TotalSpins);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, cPercent, "percent-one-decimal");


                    }
                    #endregion


                    cmmExcel.Save();

                }



                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.Email cmmEmail = new Email(Email.CONNECT, 255);
                cmmEmail.To = personnel.Email;
                cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[REPORT_NAME]", "CRG Report For " + cmmFormat.FormatName);
                cmmEmail.AttachmentLocation = fullPath;
                cmmEmail.Send(); 
                return ;
            }


        }


        public class Connect
        {
            /********************************************************************************************/
            //permissions
            /********************************************************************************************/
            #region
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {

                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MarcReports.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                if (personnel.MarcReports)
                {
                    return true;

                }
                return false;

            }

            #endregion

        }

    }
}
