using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class NielsenSummaryReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 205;
        /*************************************************************************/

        #region
       

        /*************************************************************************/
        public const int MasterTableID = 552;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenSummaryReportID = 0;
        public int PersonnelID = 0;
        public int ReportType = 0;
        public int CMMMarketID = 0;

        public bool CreateNow = false;
        public bool CreateNewDataAvailable = false;


        //control/monitor download usage
        public int PersonnelFileDownloadID = 0;
        public string LastDownloaded = "";
        public int TimesDownloaded = 0;

     

        public int ReportStatus = 0;
        public string ReportStatusMessage = "";
        public string ReportLastCreated = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /* Load Initial Report Settings */
        /************************************************************************************************/
        #region
        public NielsenSummaryReport()
        {

        }
        public NielsenSummaryReport(int nielsenSummaryReportID)
        {
            string localFunction = "NielsenSummaryReport()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "NielsenSummaryReport_Process";
                data.AddParam("@Type", "nielsen-summary-report-information");
                data.AddParam("@NielsenSummaryReportID", nielsenSummaryReportID);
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
            string localFunction = "NielsenSummaryReport.LoadRecord(" + function + ")";

            try
            {
                this.NielsenSummaryReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenSummaryReportID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.ReportType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportType", localFunction));
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));

                this.CreateNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CreateNow", localFunction));
                this.CreateNewDataAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CreateNewDataAvailable", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);

                //create report options
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus", localFunction));
                this.ReportStatusMessage = DatabaseConnect.DataRowField(row, "ReportStatusMessage", localFunction);
                this.ReportLastCreated = DatabaseConnect.DataRowField(row, "ReportLastCreated", localFunction);

               
                //report download options
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.LastDownloaded = DatabaseConnect.DataRowField(row, "LastDownloaded", localFunction);
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded", localFunction));


            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /* General Update Settings */
        /************************************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(NielsenSummaryReport.MasterTableID, fieldName, this.NielsenSummaryReportID, fieldValue, trackChanges);
        }
        public static void Update(int NielsenSummaryReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenSummaryReport report = new NielsenSummaryReport(NielsenSummaryReportID);
            report.Update(fieldName, fieldValue, trackChanges);
        }
        public string Update()
        {
            return CMM.JSON.jsonWrite(true, this.NielsenSummaryReportID.ToString());
        }
        public void UpdateProcessingStatus(string processingStatus, int stepNumber, int totalNumSteps, bool showSteps = true)
        {
            DateTime dateTimeNow = DateTime.Now;
            string timeStamp = Functions.cmm_time(dateTimeNow.ToString());
            string finalWrite = "";

            if (showSteps)
            {
                finalWrite = timeStamp + ": Step " + stepNumber + " of " + totalNumSteps + ": " + processingStatus;
            }
            else
            {
                finalWrite = timeStamp + ": " + processingStatus;

            }
            this.Update("ReportStatusMessage", finalWrite);
        }
        #endregion
        /************************************************************************************************/


        public static string CreateDemoAverageShare(int tallyReportID)
        {
            TallyReport tallyReport = new TallyReport(tallyReportID);

            ///TallyReport.GenerateReport.Create(tallyReport);

          //  NielsenSummaryReport.Excel.CreateExcel(tallyReport);

            return "";
        }

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenSummaryReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                //    return true;
                }

                //if they have global access the have access to everything
                if (personnel.NielsenSummaryReportAccess)
                {
                    return true;
                }


                //if they have global access the have access to everything
                if (personnel.NielsenSummaryReportAllAccess)
                {
                    return true;
                }
                //otherwise they have don't have aaccess
                return false;
            }

        }
        public class Excel
        {

        }
    }
}
