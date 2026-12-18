using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{

    public class NielsenCPR
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 19;
        public const int MasterTableID = 280;
        /*************************************************************************/

        #region
        public int NielsenCPRID = 0;
        public string ReportName = "";
        //dion_Delete public string FilePath = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public int NielsenCalendarID = 0;

        //
        bool ShowReport = false;
        bool ValidRecord = false;
        #endregion


        #region
        /*************************************************************************/
        public NielsenCPR() { }
        public NielsenCPR(int nielsenCPRID)
        {
            string localFunction = "NielsenCPR()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "neilsen-cpr-information");
                data.AddParam("@NielsenCPRID", nielsenCPRID);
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
                this.NielsenCPRID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCPRID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));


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
        #endregion

        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(NielsenCPR.MasterTableID, fieldName, this.NielsenCPRID, fieldValue);
        }
        public static string Update(int nielsenCPRID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenCPR record = new NielsenCPR(nielsenCPRID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "NielsenCPR.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "neilsen-cpr-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.NielsenCPRID = data.NewID();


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

        public void Remove()
        {
            string localFunction = "NielsenCPR.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "neilsen-cpr-remove-report");
                data.AddParam("@NielsenCPRID", this.NielsenCPRID);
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
        /*************************************************************************/
        #endregion

        #region
        /*************************************************************************/
        public static NielsenCPR[] GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            NielsenCPR[] reportList = CurrentReportList();
            CMM.Station[] stationList = CMM.Market.StationList(cmmMarketID);
            //filter out data
            reportList = Array.FindAll(reportList, x => x.Month == bookMonth);
            reportList = Array.FindAll(reportList, x => x.Year == bookYear);


            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                NielsenCPR report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            if (reportList.Length > 0)
            {
                return reportList;
            }
            else
            {
                NielsenCPR[] noFoundReport = new NielsenCPR[0];
                return noFoundReport;
            }

        }

        public static NielsenCPR[] CurrentReportList(int nielsenCalendarID)
        {
            NielsenCPR[] reportList = CurrentReportList();
            reportList = Array.FindAll(reportList, x => x.NielsenCalendarID == nielsenCalendarID);
            return reportList;
        }
        public static NielsenCPR[] CurrentReportList()
        {
            string localFunction = "NielsenCPR.CurrentReportList";

            NielsenCPR[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "nielsen-cpr-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new NielsenCPR[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new NielsenCPR();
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
        public static NielsenCPR[] AllReportList()
        {
            //this gets all the reports that are available for download
            //based on release time and if report has been created
            string localFunction = "NielsenCPR.AllReportList";

            NielsenCPR[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "nielsen-cpr-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new NielsenCPR[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new NielsenCPR();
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
        public static Station[] GetAvailableStationList()
        {
            //this gets all the available stations that currently have a report
            string localFunction = "NielsenCPR.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "nielsen-cpr-available-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }

        public static NielsenCPR[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID, int formatID)
        {
            NielsenCPR[] reportList = new NielsenCPR[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = NielsenCPR.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = NielsenCPR.AllReportList();
                    break;
            }

            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            //now loop through each report and give access only to the ones that are available
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                NielsenCPR report = reportList[counter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < filteredStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = filteredStationList[stationCounter];

                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (cmmStation.MarketID != marketID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (formatID > 0)
                        {
                            if (cmmStation.FormatID != formatID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if ((report.ValidRecord) && (1==2))
                        {
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

                            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
                            report.ValidRecord = reportAccessible;
                        }
                    }


                }
            }

            //filter out the good reports
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }
        public static NielsenCPR[] FilterReportListByMarket(NielsenCPR[] reportList, int cmmMarketID, CMM.Station[] cmmStationList = null)
        {

            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                NielsenCPR report = reportList[counter];
                report.ValidRecord = false;

                CMM.Station findStation = CMM.Station.FindStation(cmmStationList, report.StationID);

                if (findStation.MarketID == cmmMarketID)
                {
                    report.ValidRecord = true;
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //reportList = ValidateReports(reportList);

            return reportList;
        }
        public static NielsenCPR Find(NielsenCPR[] reportList, int stationID)
        {

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                CMM.NielsenCPR nielsenCPR = reportList[counter];
                if (nielsenCPR.StationID == stationID)
                {
                    return nielsenCPR;
                }
            }

            NielsenCPR noReport = new NielsenCPR();
            return noReport;

        }

        /*************************************************************************/
        #endregion


        #region
        /*************************************************************************/
        public static Station[] GetPermissionStationList(CMM.Personnel personnel)
        {
            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            return filteredMarketList;

        }
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);
            Format[] filteredFormatList = CMM.Format.ListFromStationList(filteredStationList);
            return filteredFormatList;

        }
        /*************************************************************************/
        #endregion





        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static NielsenCPR[] ValidateReports(NielsenCPR[] reportList = null)
        {
            //get reference to app
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            //get num months
            int numMonths = cmmApp.KeepReportsNumMonths;


            //get all the reports
            if (reportList == null)
            {
                reportList = AllReportList();
            }

            //if we don't have a number of months, then we are done
            if (numMonths <= 0)
            {
                return reportList;
            }

            //get the recent calendar
            NielsenCalendar currentCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

            //get reference
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

            //loop through each record and validate
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                NielsenCPR report = reportList[counter];
                report.ValidRecord = false;

                bool validReport = true;
                string filePath = "";
                bool fileExists = false;

                int personnelFileDownloadID = report.PersonnelFileDownloadID;
                if (personnelFileDownloadID == 0)
                {
                    validReport = false;
                }
                else
                {
                    //let's make sure the path exists
                    fileDownloadLog = new FileDownloadLog(report.PersonnelFileDownloadID);
                    filePath = fileDownloadLog.FilePath();

                    fileExists = Functions.FileExists(filePath);

                    //if the file doesn't exists then it's a bad file
                    if (!fileExists)
                    {
                        validReport = false;
                    }
                }

                //if we still think it's a valid, then check the range
                if (validReport)
                {
                    validReport = ValidateReport.IsValidReport(currentCalendar, report.Year, report.Month, numMonths);
                }

                if (!validReport)
                {

                    //remove the record
                    report.Remove();

                    //remove the file (if it exists)
                    if (fileExists)
                    {
                        Functions.FileRemove(filePath);
                    }
                }
                else
                {
                    report.ValidRecord = true;
                }

            }


            reportList = Array.FindAll(reportList, x => x.ValidRecord);

            return reportList;

        }
        #endregion
        /*************************************************************************/






        public static NielsenCPR Find(string filePath)
        {
            string localFunction = "NielsenCPR.Find()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCPR nielsenCPR = new NielsenCPR();

            try
            {

                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "neilsen-cpr-find-report");
                data.AddParam("@FilePath", filePath);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    nielsenCPR.LoadRecord(row);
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

            return nielsenCPR;



        }


        /*************************************************************************/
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

        public static string GetYourRatingsReportLink(NielsenMarket nielsenMarket, CMM.NielsenCPR[] reportList, bool fullBook, bool allowPreRelease)
        {
            //This is called from t YOUR RATINGS REPORT

            if (reportList.Length == 0)
            {
                return "";
            }


            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, true, true, allowPreRelease);

            if (allowRelease)
            {
                string writeLink = "<span class='pointer' onClick='yourRatingsReportShowStationListNielsenCPR(" + nielsenMarket.NielsenMarketID + ")'>" + reportList.Length + "</span>";
                return writeLink;
            }
            else
            {
                return "";
            }
        }


        /*************************************************************************/


        /*************************************************************************/
        /* FOLDERS */
        /*************************************************************************/
        #region
        public static string DropFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);

            return folder;
        }
        public static string ProcessedFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = DropFolder(cmmApp);
            folder += "_Processed\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string BadFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = DropFolder(cmmApp);
            folder += "_BadFiles\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string ReportFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;
        }
        public static string SkunksFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.SkunksFolderGlobalSettingID);

            return folder;
        }
        #endregion
        /*************************************************************************/





        /*************************************************************************/
        /* DION_DELETE - Do I need the stuff below */
        /*************************************************************************/

        public static string ParseStationName(string stationName)
        {

            try
            {
                //let's see if it's HD2
                string returnStationName = "";
                stationName = Functions.UpperCase(stationName);
                string hdCheck = Functions.cmm_right(stationName, 3);
                if ((hdCheck == "HD2") || (hdCheck == "HD3") || (hdCheck == "HD4") || (hdCheck == "HD5") || (hdCheck == "HD6") || (hdCheck == "HD7") || (hdCheck == "HD8"))
                {
                    //then it is hd
                    returnStationName = Functions.cmm_left(stationName, 4) + "-" + hdCheck;
                    return returnStationName;
                }

                //no HD                
                string band = CMM.Functions.cmm_right(stationName, 2);
                string calls = CMM.Functions.cmm_left(stationName, stationName.Length - 2);

                if (band == "IF")
                {
                    band = "FM Stream";
                }
                if (band == "IA")
                {
                    band = "AM Stream";
                }
                stationName = calls + "-" + band;
            }
            finally
            {

            }

            return stationName;



        }

        //permissions
        #region

        public static NielsenCPR[] FullReportList()
        {
            //this will load all the Reports
            string localFunction = "NielsenCPR.FullReportList";

            NielsenCPR[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "nielsen-cpr-full-report-list");
                dt = data.GetData(true, localFunction);
                reportList = new NielsenCPR[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new NielsenCPR();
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
        public static NielsenCPR[] FullPermissionReportList(Station[] validStationList)
        {
            //get all the reports
            NielsenCPR[] reportList = FullReportList();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                //get the report
                NielsenCPR report = reportList[reportCounter];
                for (int stationCounter = 0; stationCounter < validStationList.Length; stationCounter++)
                {
                    Station station = validStationList[stationCounter];
                    if (report.StationID == station.StationID)
                    {
                        report.ShowReport = true;
                        break;
                    }
                }

            }

            //filter out all thee rports
            reportList = Array.FindAll(reportList, x => x.ShowReport == true);

            return reportList;

        }
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "NielsenCPR.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@Type", "nielsen-cpr-full-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.NielsenDataAllAccess);

            //return the list
            return filteredStationList;
        }
        public static NielsenCPR[] GetReportList()
        {
            //get thye user
            int personnelID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(personnelID);
            NielsenCPR[] reportList = new NielsenCPR[0];

            string showType = CMM.Functions.FormData("ShowType");

            switch (showType)
            {
                case "station":
                    int stationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
                    reportList = ReportListByStation(personnel, stationID);
                    break;
                case "format":
                    int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                    reportList = ReportListByFormat(personnel, formatID);
                    break;
                case "market":
                    int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                    reportList = ReportListByMarket(personnel, marketID);
                    break;
            }

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                NielsenCPR report = reportList[reportCounter];
                report.ValidRecord = false;

            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);


            return reportList;
        }
        public static NielsenCPR[] ReportListByStation(Personnel personnel, int stationID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.StationID == stationID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static NielsenCPR[] ReportListByFormat(Personnel personnel, int formatID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.FormatID == formatID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static NielsenCPR[] ReportListByMarket(Personnel personnel, int marketID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.MarketID == marketID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static NielsenCPR[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            NielsenCPR[] theList = null;
            int counter = 0;
            string localFunction = "NielsenCPR.AffectedByStation";
            try
            {
                data.StoredProcedure = "NielsenCPR_Process";
                data.AddParam("@type", "nielsen-cpr-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new NielsenCPR[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new NielsenCPR();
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
                dt.Dispose();
            }

            return theList;
        }
        #endregion

        public static string ValidatedCPR(int year, int month, bool processFiles = false)
        {
            string processingMessasge = "";
            int numBadFiles = 0;
            int filesProcessed = 0;

            string stringMonth = Functions.cmm_leadingZeros(month, 2);
            string processingFolder = CMM.GlobalSettings.GetValue(91); //nielsen data patj
            processingFolder += "CPR/" + year + "-" + stringMonth + "/";

            //make sure the folder exists
            if (!Functions.DirectoryExists(processingFolder))
            {
                processingMessasge = "Error (Not Found): " + processingFolder;
                return processingMessasge;
            }

            //get folders in file
            string[] fileEntries = Directory.GetFiles(processingFolder);

            //get full list of data
            CMM.NielsenCPR[] nielsenList = CMM.NielsenCPR.FullReportList();

            //loop through each file in the folder
            for (int fileCounter = 0; fileCounter < fileEntries.Length; fileCounter++)
            {
                //tracker variable
                bool foundFile = false;

                //get the file information
                string fileEntry = fileEntries[fileCounter];
                FileInfo fileInfo = new FileInfo(fileEntry);

                //create a variable to check file nae
                string checkFileName = year + "-" + stringMonth + "\\" + fileInfo.Name;

                string monthName = Functions.GetMonthName(month);
                string cleanReportName = fileInfo.Name;

                cleanReportName = Functions.cmm_replace(cleanReportName, monthName, "");
                cleanReportName = Functions.cmm_replace(cleanReportName, year.ToString(), "");
                cleanReportName = Functions.cmm_replace(cleanReportName, " Audio Control Panel Report", "");
                cleanReportName = Functions.cmm_replace(cleanReportName, ".pdf", "");
                cleanReportName = Functions.cmm_cstr(cleanReportName);
                string stationName = cleanReportName;
                CMM.Station cmmStation = Station.FindStationExact_V2(stationName);


                //loop through all records in the database
                for (int recordCounter = 0; recordCounter < nielsenList.Length; recordCounter++)
                {
                    CMM.NielsenCPR nielsenCPR = nielsenList[recordCounter];

                }

                //if file doesn't exists in the database, then try and add it
                if (!foundFile)
                {
                    numBadFiles++;

                    //if we want to process files
                    if (processFiles)
                    {


                        if (cmmStation.StationID > 0)
                        {
                            //get the calendar
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, month);

                            //Add the record
                            string reportName = Functions.cmm_replace(fileInfo.Name, ".pdf", "");
                            NielsenCPR addRecord = new NielsenCPR();
                            addRecord.StationID = cmmStation.StationID;
                            addRecord.Year = year;
                            addRecord.Month = month;
                            addRecord.ReportName = reportName;
                            addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            addRecord.Add();

                            if (addRecord.NielsenCPRID == 0)
                            {
                                processingMessasge += "Couldn't Add File: " + fileInfo.Name + "<br>";

                            }
                            else
                            {
                                filesProcessed++;
                            }
                        }
                        else
                        {
                            numBadFiles++;
                            processingMessasge += fileInfo.Name + "<br>";
                        }
                    }
                }
            }


            processingMessasge = "# Bad Files: " + numBadFiles + "<br># Files Processed: " + filesProcessed + "<br>Files:<br>" + processingMessasge;
            return processingMessasge;
        }

        public static string AuditList()
        {
            NielsenCPR recentNielsenCPR = new NielsenCPR(); //   MostRecentReport();

            string recentDate = "";
            if (recentNielsenCPR.Month == 13)
            {
                recentDate = "12/31/" + recentNielsenCPR.Year;
            }
            else
            {
                recentDate = recentNielsenCPR.Month + "/1/" + recentNielsenCPR.Year;
            }

            CMM.Station[] stationList = FullStationList();

            string auditList = "";

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                NielsenCPR[] stationReportList = AffectedByStation(cmmStation.StationID);

                if (stationReportList.Length > 0)
                {
                    NielsenCPR stationReport = stationReportList[0];


                    string reportDate = "";
                    if (stationReport.Month == 13)
                    {
                        reportDate = "12/31/" + stationReport.Year;
                    }
                    else
                    {
                        reportDate = stationReport.Month + "/1/" + stationReport.Year;
                    }


                    int dateDiff = Functions.cmm_dateDiff(recentDate, reportDate, "d");

                    if ((dateDiff >= 1) && (dateDiff <= 90))
                    {
                        string monthName = Functions.GetMonthName(stationReport.Month);

                        auditList += cmmStation.StationName + " - " + monthName + " " + stationReport.Year + "<br>";
                    }

                }
            }

            return auditList;

        }
        public class ReadFiles
        {

            public static void ProcessFiles()
            {
                int monthNumber = 0;
                int year = 0;
                bool validFile = false;
                string parseFileName = "";
                string monthName = "";
                string stationName = "";
                CMM.Station cmmStation = null;
                string badFileList = "";
                string reportMonthYearFolder = "";
                string monthYearFolder = "";
                string reportFinalFullname = "";
                string badFilesFinalFolder = "";
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenCPR.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //if we don't allow processing then abort
                if (!cmmApp.AllowProcessing())
                {
                    cmmApp.TagStartingProcess();
                    cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmApp.UpdateProcessingLog();
                    cmmApp.TagFinishedProcess();
                    cmmApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process has started";
                cmmApp.UpdateProcessingLog();
                #endregion

                //get the processing folder
                string dropFolder = NielsenCPR.DropFolder(cmmApp);
                string badFilesFolder = NielsenCPR.BadFilesFolder(cmmApp);
                string reportFolder = NielsenCPR.ReportFolder(cmmApp);



                //filter by the ACPR beginning
                string[] fileEntries = Directory.GetFiles(dropFolder, "ACPR_*.pdf");

                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();

                }

                foreach (string fileName in fileEntries)
                {
                    //get the file information
                    FileInfo fileInfo = new FileInfo(fileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, "acpr_", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, ".pdf", ""); //get rid of the .pdf extension
                    parseFileName = Functions.cmm_right(parseFileName, parseFileName.Length - 6);

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, "_");

                    year = Functions.cmm_cint(fileNameSplit[0]);

                    string tempMonth = fileNameSplit[1];

                    stationName = fileNameSplit[2];

                    if (fileNameSplit.Length == 4)
                    {
                        string holidayName = fileNameSplit[3];
                        if (holidayName == "h0")
                        {
                            monthName = "Holiday";
                            tempMonth = "13";
                        }
                    }

                    monthNumber = CMM.Functions.cmm_cint(tempMonth);
                    monthName = Functions.GetMonthName(tempMonth);

                    //get the station
                    cmmStation = CMM.Station.FindStationExact_V2(stationName);

                    if (cmmStation.StationID == 0)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Invalid Station<br>";
                    }

                    if (validFile)
                    {
                        //rebuild report name
                        string reportName = monthName + " " + year + " " + cmmStation.StationName + " Audio Control Panel Report";

                        //add the month year folder
                        monthYearFolder = year + "-" + CMM.Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);
                        reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                        //get the calendar
                        CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, monthNumber);

                        //Add the record
                        NielsenCPR addRecord = new NielsenCPR();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = monthNumber;
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.NielsenCPRID > 0)
                        {
                            string fildDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.NielsenCPRID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", NielsenCPR.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fildDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);

                            /**************************************************************/
                            /* Tag Single File Build */
                            /**************************************************************/
                            #region
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion


                        }
                        else
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | No Download<br>";
                        }
                    }

                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }
                }

                //filter by the all the 
                fileEntries = Directory.GetFiles(dropFolder, "*Audio Control Panel Report.pdf");
                if ((fileEntries.Length > 0) && (cmmMarketList == null))
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();

                }
                foreach (string fileName in fileEntries)
                {
                    //get the file information
                    FileInfo fileInfo = new FileInfo(fileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "audio control panel report.pdf", "")); //get rid of that

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, " ");

                    string tempMonth = fileNameSplit[0];
                    monthNumber = Functions.GetMonthNumber(tempMonth);
                    monthName = Functions.GetMonthName(monthNumber);

                    year = Functions.cmm_cint(fileNameSplit[1]);

                    //let's figure out the station name                
                    stationName = fileNameSplit[fileNameSplit.Length - 1];
                    cmmStation = Station.FindStationExact_V2(stationName);

                    if (cmmStation.StationID == 0)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Invalid Station<br>";
                    }

                    if (validFile)
                    {
                        //rebuild report name
                        string reportName = monthName + " " + year + " " + cmmStation.StationName + " Audio Control Panel Report";

                        //build the file structure
                        monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);
                        reportFinalFullname = reportMonthYearFolder + fileInfo.Name;

                        //get the calendar
                        CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, monthNumber);

                        //add to database
                        NielsenCPR addRecord = new NielsenCPR();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = CMM.Functions.cmm_cint(monthNumber);
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.NielsenCPRID > 0)
                        {
                            string fildDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.NielsenCPRID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", NielsenCPR.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fildDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file
                            Functions.FileCopy(fileInfo.FullName, reportFinalFullname, true);

                            /**************************************************************/
                            /* Tag Single File Build */
                            /**************************************************************/
                            #region
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion

                        }
                        else
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Couldn't add download log<br>";
                        }
                    }

                    //if the file is bad, then move to bad folder
                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }
                }

                if (!string.IsNullOrEmpty(badFileList))
                {
                    #region
                    string badFiles = "";
                    string reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = cmmApp.BadFilesEmailRequestID;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", badFileList);
                    email.Message = Functions.cmm_replace(email.Message, "[NAMING_STRUCTURE]", cmmApp.FileNameStructure);
                    email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                    email.Send();
                    #endregion
                }

                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion
                return;
            }
        }

        public class Connect
        {

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {


                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                //if they have global access the have access to everything
                if (personnel.NielsenDataAllAccess)
                {
                    return true;
                }


                //if they have global access the have access to everything
                if (personnel.NielsendDataAccess)
                {
                    return true;
                }
                //otherwise they have don't have aaccess
                return false;
            }
        }
    }
}
