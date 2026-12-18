using System;
using System.Data;

namespace CMM
{
    public class HighPopDateHit
    {
        public class ReportSettings
        {
            //****************************************************************************************************************
            public int PersonnelID = 0;
             public string ReportDate = "";
             public string StationList = "";
            public  bool SpinsReportDateAllDay = true;
            public bool SpinsReportDate6amMid = true;
            public bool SpinsReportDate6am7pm = true;
            public bool SpinsToDateAllDay = true;
            public bool SpinsToDate6amMid = true;
            public bool SpinsToDate6am7pm = true;
            public  bool MarketSpinsToDateAllDay = true;
            public  bool MarketSpinsToDate6amMid = true;
            public bool MarketSpinsToDate6am7pm = true;
            //****************************************************************************************************************

            //****************************************************************************************************************
            public ReportSettings() { }
            //****************************************************************************************************************
        }

        //****************************************************************************************************************
        public string ArtistName = "";
         public string SongTitle = "";
        public int MaxPop = 0;
        public string FirstDate = "";
        public int MediabaseSongID = 0;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public HighPopDateHit() { }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "HighPopDateHit.LoadRecord(" + function + ")";

            try
            {
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                this.MaxPop = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxPop", function));

                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.FirstDate = DatabaseConnect.DataRowField(row, "FirstDate", function);
            }
            catch (Exception ex)
            {                
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static HighPopDateHit[] GetReport(int stationID, string startDate)
        {
            HighPopDateHit[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "HighPopDateHit.GetReport()";

            try
            {

                data.StoredProcedure = "HighPopDateHit_Process";
                data.AddParam("@Type", "high-pop-date-hit-get-report");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new HighPopDateHit[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new HighPopDateHit();
                    theList[counter].LoadRecord(row, localFunction);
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
        //****************************************************************************************************************


        public static void CreateExcel(HighPopDateHit.ReportSettings reportSettings)
        {

            //setup excel

            string excelFileName = "High Pop Report" + "_" + Functions.DateTimeStamp();
            string tabName = "High Pop Report";
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, 1, reportSettings.PersonnelID);
            int columnIndex = 0;
            string[] stationArray = Functions.Split(reportSettings.StationList);
            string spinsStartDate = reportSettings.ReportDate;
            string spinsEndDate = Functions.DateAdd(Functions.Today(), "d", -1);

            columnIndex = 0;
            cmmExcel.WriteCellHeader(columnIndex, "Station");
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "MBSID", "MBSID");
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Artist", "Artist");
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Title", "Title");
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "MaxPop", "MaxPop");
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "First Date", "Date");

            if (reportSettings.SpinsReportDateAllDay)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nReport Date\nAll Day", "Spins");
            }
            if (reportSettings.SpinsReportDate6amMid)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nReport Date\n6am-Mid", "Spins");
            }
            if (reportSettings.SpinsReportDate6am7pm)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nReport Date\n6am-7pm", "Spins");
            }

            if (reportSettings.SpinsReportDateAllDay)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nTo Date\nAll Day", "Spins");
            }
            if (reportSettings.SpinsToDate6amMid)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nTo Date\n6am-Mid", "Spins");
            }
            if (reportSettings.SpinsToDate6am7pm)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Spins\nTo Date\n6am-7pm", "Spins");
            }

            if (reportSettings.MarketSpinsToDateAllDay)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Market\nTo Date\nAll Day", "Spins");
            }
            if (reportSettings.MarketSpinsToDate6amMid)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Market\nTo Date\n6am-Mid", "Spins");
            }
            if (reportSettings.MarketSpinsToDate6am7pm)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Market\nto Date\n6am-7pm", "Spins");
            }

            int rowIndex = 0;

            for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
            {
                int stationID = CMM.Functions.cmm_cint(stationArray[stationCounter]);
                CMM.Station station = new CMM.Station(stationID);
                HighPopDateHit[] reportList = CMM.HighPopDateHit.GetReport(stationID, reportSettings.ReportDate);

                //get the spins to date
                CMM.Song.SpinsToDate[] spinsToDateList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(station.MediabaseStationID);

                //get the airlog plays and create a list from report date
                CMM.Song.SpinsToDate[] spinsReportDateList = CMM.Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(station.MediabaseStationID, spinsStartDate, spinsEndDate);

                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    rowIndex++;

                    CMM.HighPopDateHit record = reportList[counter];
                    columnIndex = 0;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, station.StationName);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID, "number");
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.ArtistName);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongTitle); columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MaxPop); columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.FirstDate, "date");

                    CMM.Song.SpinsToDate spinsToDateRecord = CMM.Song.SpinsToDate.FindRecord(spinsToDateList, record.MediabaseSongID);
                    CMM.Song.SpinsToDate reportToDateRecord = CMM.Song.SpinsToDate.FindRecord(spinsReportDateList, record.MediabaseSongID);

                    if (reportSettings.SpinsReportDateAllDay)
                    {
                        int totalSpins = reportToDateRecord.ComputeAllDay();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }

                    if (reportSettings.SpinsReportDate6amMid)
                    {
                        int totalSpins = reportToDateRecord.Compute6aMid();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }

                    if (reportSettings.SpinsReportDate6am7pm)
                    {
                        int totalSpins = reportToDateRecord.Compute6am7pm();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }

                    if (reportSettings.SpinsToDateAllDay)
                    {
                        int totalSpins = spinsToDateRecord.ComputeAllDay();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }
                    if (reportSettings.SpinsToDate6amMid)
                    {
                        int totalSpins = spinsToDateRecord.Compute6aMid();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }
                    if (reportSettings.SpinsToDate6am7pm)
                    {
                        int totalSpins = spinsToDateRecord.Compute6am7pm();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }

                    if (reportSettings.MarketSpinsToDateAllDay)
                    {
                        int totalSpins = 0; // spinsToDateRecord.ComputeMarketAllDay();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }
                    if (reportSettings.MarketSpinsToDate6amMid)
                    {
                        int totalSpins = 0; // spinsToDateRecord.ComputeMarket6aMid();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }
                    if (reportSettings.MarketSpinsToDate6am7pm)
                    {
                        int totalSpins = 0; // spinsToDateRecord.ComputeMarket6am7pm();
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    }

                    cmmExcel.Save();
                }

               

            }
            //and attach the email;
            CMM.Email email = new Email(CMM.Email.INTRANET, 149);
            Personnel personnel = new Personnel(reportSettings.PersonnelID);

            email.To = personnel.Email;
            string subject = "Max/High Tests Report is Finished";
            email.Subject = Functions.cmm_replace(email.Subject, "[SUBJECT]", subject);
            string message = "Your report is ready and file is attached";
            email.Message = Functions.cmm_replace(email.Message, "[MESSAGE]", message);
            email.AttachmentLocation = cmmExcel.SaveFileName;
            email.Send();      

        }
    }
}
