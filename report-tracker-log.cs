using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{
    public class ReportTrackerLog
    {
        /*************************************************************************/
        public const int SORT_BY_PERSONNEL = 1;
        public const int SORT_BY_MARKET = 2;
        public const int SORT_BY_FORMAT = 3;
        public const int SORT_BY_STATION = 4;

        /*************************************************************************/
        public const int MasterTableID = 598;
        /*************************************************************************/

        /*************************************************************************/
        public int ReportTrackerLogID = 0;
        public int CriticalMassMediaAppID = 0;
        public int PersonnelID = 0;
        public int MarketID = 0;
        public int FormatID = 0;
        public int StationID = 0;
        public bool ReportSummarySent = false;
        public string DateAdded = "";

        //
        CMM.Personnel Personnel = null;
        CMM.Market Market = null;
        CMM.Format Format = null;
        CMM.Station Station = null;

        public int SortOrder1 = 0;
        public int SortOrder2 = 0;

        /*************************************************************************/
        public ReportTrackerLog()
        {
        }
        public ReportTrackerLog(int reportTrackerLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ReportTrackerLog(int)";
            try
            {

                data.StoredProcedure = "ReportTrackerLog_Process";
                data.AddParam("@Type", "report-tracker-log-information");
                data.AddParam("@ReportTrackerLogID", reportTrackerLogID);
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
            string localFunction = "ReportTrackerLog.LoadRecord(" + function + ")";
            try
            {
                this.ReportTrackerLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportTrackerLogID", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.ReportSummarySent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReportSummarySent", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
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
            CMM.Data.UpdateField(ReportTrackerLog.MasterTableID, fieldName, this.ReportTrackerLogID, fieldValue);
        }
        public static void Update(int reportTrackerLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ReportTrackerLog record = new ReportTrackerLog(reportTrackerLogID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ReportTrackerLog_Process";
                data.AddParam("@Type", "report-tracker-log-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@StationID", this.StationID);
                this.ReportTrackerLogID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.ReportTrackerLogID.ToString());
        }
      
        /*************************************************************************/

        /*************************************************************************/
      
        public static ReportTrackerLog[] List(int criticalMassMediaAppID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ReportTrackerLog[] list = null;
            int counter = 0;
            string localFunction = "ReportTrackerLog.List()";

            try
            {

                data.StoredProcedure = "ReportTrackerLog_Process";
                data.AddParam("@Type", "report-tracker-log-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);
                list = new ReportTrackerLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ReportTrackerLog();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static void ResetList(int criticalMassMediaAppID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ReportTrackerLog_Process";
                data.AddParam("@Type", "report-tracker-log-reset-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
            finally
            {
                data.Dispose();
            }

            return;
        }
        public static ReportTrackerLog[] TagRecords(ReportTrackerLog[] trackerLog, int firstSort, int secondSort)
        {
            CMM.Personnel[] personnelList = Personnel.CompleteList();
            CMM.Market[] marketList = Market.List();
            CMM.Format[] formatList = Format.List();
            CMM.Station[] stationList = Station.CompleteList();

            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                ReportTrackerLog reportTrackerLog = trackerLog[counter];

                reportTrackerLog.Personnel = CMM.Personnel.Find(personnelList, reportTrackerLog.PersonnelID);

                if (reportTrackerLog.MarketID > 0)
                {
                    reportTrackerLog.Market = CMM.Market.Find(marketList, reportTrackerLog.MarketID);
                }

                if (reportTrackerLog.FormatID > 0)
                {
                    reportTrackerLog.Format = CMM.Format.Find(formatList, reportTrackerLog.FormatID);
                }


                if (reportTrackerLog.StationID > 0)
                {
                    reportTrackerLog.Station = CMM.Station.FindStation(stationList, reportTrackerLog.StationID);
                }
            }

            return trackerLog;
        }

        public static ReportTrackerLog[] SortRecords(ReportTrackerLog[] trackerLog, int firstSort, int secondSort)
        {

            trackerLog = TagSortRecords(trackerLog, firstSort, 1);
            trackerLog = TagSortRecords(trackerLog, secondSort, 2);

            trackerLog = trackerLog.OrderBy (t => t.SortOrder1).ThenBy(t => t.SortOrder2).ToArray();

            return trackerLog;

        }

        public static ReportTrackerLog[] TagSortRecords(ReportTrackerLog[] trackerLog, int sortType, int sortNumber)
        {

            if (sortType == SORT_BY_PERSONNEL)
            {
                trackerLog = trackerLog.OrderBy(t => t.Personnel.Name).ToArray();
            }

            if (sortType == SORT_BY_MARKET)
            {
                trackerLog = trackerLog.OrderBy(t => t.Market.MarketName).ToArray();
            }

            if (sortType ==SORT_BY_FORMAT)
            {
                trackerLog = trackerLog.OrderBy(t => t.Format.FormatName).ToArray();
            }


            if (sortType == SORT_BY_FORMAT)
            {
                trackerLog = trackerLog.OrderBy(t => t.Station.StationName).ToArray();
            }

            int sortOrder = 0;
            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                ReportTrackerLog reportTrackerLog = trackerLog[counter];
                sortOrder++;
                switch (sortNumber)
                {
                    case 1:
                        reportTrackerLog.SortOrder1 = sortOrder;
                        break;
                    case 2:
                        reportTrackerLog.SortOrder2 = sortOrder;
                        break;
                }
            }

            return trackerLog;
        }


        public static string GetFullFileName(CMM.CriticalMassMediaApp cmmApp, string fileName)
        {

            string fullPath = "";
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + "0" + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = fileName + "_" + Functions.DateTimeStamp() + ".xlsx";

                fullPath = folderPath + excelFileName;

            }
            catch
            {
            }

            return fullPath;
        }

        public static FileDownloadLog CreateExcelReport(ReportTrackerLog[] trackerLog, CMM.CriticalMassMediaApp cmmApp, string reportName)
        {

            bool hasMarkets = HasMarkets(trackerLog);
            bool hasFormats = HasFormats(trackerLog);
            bool hasStations = HasStations(trackerLog);


            //set up the Excel inforamtion
            string fullFileName = GetFullFileName(cmmApp, reportName);
            CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

            //write out the information fields
            int rowIndex = -1;
            int columnIndex = -1;

            //write out the header fields
            #region
            rowIndex++;

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Personnel", "Personnel",150);

            if (hasMarkets)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Market", "Market");
            }

            if (hasFormats)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "Format");
            }

            if (hasStations)
            {
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station");
            }

            #endregion

            //write out all the data
            #region
            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                CMM.ReportTrackerLog record = trackerLog[counter];
                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, record.Personnel.Name);

                if (hasMarkets)
                {
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Market.MarketName);
                }

                if (hasFormats)
                {
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Format.FormatName);
                }

                if (hasStations)
                {
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.Station.StationName);
                }
            }     
            #endregion

            //save the excel and return it
            cmmExcel.Save();

            FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0); ;
            fileDownloadLog.Update("CriticalMassMediaAppID", cmmApp.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileInfo.Name);

            return fileDownloadLog;

        }

        public static bool HasMarkets(ReportTrackerLog[] trackerLog)
        {
            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                ReportTrackerLog reportTrackerLog = trackerLog[counter];
                if (reportTrackerLog.MarketID > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool HasFormats(ReportTrackerLog[] trackerLog)
        {
            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                ReportTrackerLog reportTrackerLog = trackerLog[counter];
                if (reportTrackerLog.FormatID > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool HasStations(ReportTrackerLog[] trackerLog)
        {
            for (int counter = 0; counter < trackerLog.Length; counter++)
            {
                ReportTrackerLog reportTrackerLog = trackerLog[counter];
                if (reportTrackerLog.StationID > 0)
                {
                    return true;
                }
            }
            return false;
        }
        /*************************************************************************/
    }
}
