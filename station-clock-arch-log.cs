using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using static CMM.HighPopDateHit;

namespace CMM
{
    public class StationClockArchLog
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 236;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 560;
        /*************************************************************************/

        /*************************************************************************/
        public int StationClockArchLogID = 0;
        public int StationID = 0;
        public string Notes = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/
        public StationClockArchLog()
        {
        }
        public StationClockArchLog(int stationClockArchLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationClockArchLog(int)";
            try
            {

                data.StoredProcedure = "StationClockArchLog_Process";
                data.AddParam("@Type", "station-clock-arch-log-information");
                data.AddParam("@StationClockArchLogID", stationClockArchLogID);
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
            string localFunction = "StationClockArchLog.LoadRecord(" + function + ")";
            try
            {
                this.StationClockArchLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationClockArchLogID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(StationClockArchLog.MasterTableID, fieldName, this.StationClockArchLogID, fieldValue);
        }
        public static void Update(int stationClockArchLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationClockArchLog stationClockArchLog = new StationClockArchLog(stationClockArchLogID);
            stationClockArchLog.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.Notes))
            {
                return CMM.JSON.jsonWrite(false, "Please enter something in the Notes Field");
            }
            try
            {
                string currentUser = Functions.CurrentUser();

                data.StoredProcedure = "StationClockArchLog_Process";
                data.AddParam("@Type", "station-clock-arch-log-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", currentUser);
                data.AddParam("@Notes", this.Notes);
                this.StationClockArchLogID = data.NewID(true);

                if (this.StationClockArchLogID > 0)
                {
                    SendEmail(this.StationID, this.Notes, currentUser);
                }
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.StationClockArchLogID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.StationClockArchLogID.ToString());
        }
        public static string Remove(int stationClockArchLogID)
        {
            StationClockArchLog stationClockArchLog = new StationClockArchLog(stationClockArchLogID);
            return stationClockArchLog.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static StationClockArchLog[] List(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationClockArchLog[] list = null;
            int counter = 0;
            string localFunction = "StationClockArchLog.List()";

            try
            {
                data.StoredProcedure = "StationClockArchLog_Process";
                data.AddParam("@Type", "station-clock-arch-log-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                list = new StationClockArchLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationClockArchLog();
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
        /*************************************************************************/


        /*************************************************************************/
        public static void SendEmail(int stationID, string notes, string addedBy)
        {
            //239 message id
            //subscription 190
            CMM.Station cmmStation = new Station(stationID);

            CMM.Email email = new Email(CMM.Email.INTRANET, 239);
            email.EmailRequestID = 190;
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION_NAME]", cmmStation.StationName);
            email.Message = Functions.cmm_replace(email.Message, "[STATION_NAME]", cmmStation.StationName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", addedBy);
            email.Message = Functions.cmm_replace(email.Message, "[NOTES]", Functions.cmm_text(notes));
            email.CriticalMassMediaAppID = StationClockArchLog.CriticalMassMediaAppID;
            email.Send();



        }
        /*************************************************************************/

        public class Excel
        {

            public static string GenerateReport(int stationID)
            {
                StationClockArchLog[] logList = StationClockArchLog.List(stationID);

                //setup excel
                string excelFileName = "StationClockArchLog_" + Functions.DateTimeStamp();
                string tabName = "Main";
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, CMM.AdminWebsite.WEBSITE_INTRANET, 36353);
                cmmExcel.WriteCellHeader(0, "Station", "", 75);
                cmmExcel.WriteCellHeader(1, "Market", "market");
                cmmExcel.WriteCellHeader(2, "Format", "format");
                cmmExcel.WriteCellHeader(3, "Date Added", "date");
                cmmExcel.WriteCellHeader(4, "Notes", "", 500);

                int rowIndex = 0;

                int currentStationID = 0;
                CMM.Station cmmStation = new Station();
                CMM.Format cmmFormat = new Format();
                CMM.Market cmmMarket = new Market();

                for (int logCounter = 0; logCounter < logList.Length; logCounter++)
                {
                    StationClockArchLog logRecord = logList[logCounter];

                    if (logRecord.StationID != currentStationID)
                    {
                        cmmStation = new Station(logRecord.StationID);
                        cmmFormat = new Format(cmmStation.FormatID);
                        cmmMarket = new Market(cmmStation.MarketID);
                    }

                    rowIndex++;

                    cmmExcel.WriteCellData(rowIndex, 0, cmmStation.StationName,"station");
                    cmmExcel.WriteCellData(rowIndex, 1, cmmMarket.MarketName,"market");
                    cmmExcel.WriteCellData(rowIndex, 2, cmmFormat.FormatName, "format");
                    cmmExcel.WriteCellData(rowIndex, 3, Functions.cmm_date(logRecord.DateAdded), "date");
                    cmmExcel.WriteCellData(rowIndex, 4, Functions.cmm_text_excel(logRecord.Notes));                    
                }

                cmmExcel.Save();

                //and attach the email;
                int currentUserID = Functions.IntranetUserID();              
                CMM.Email email = new Email(CMM.Email.INTRANET, 240);
                Personnel personnel = new Personnel(currentUserID);

                email.To = personnel.Email;
                email.AttachmentLocation = cmmExcel.SaveFileName;
                email.Send();

                return CMM.JSON.jsonWrite(true, "File complete and will be sent to your email");

            }
        }
    }
}
