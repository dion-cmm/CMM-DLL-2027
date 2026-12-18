using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class ConnectSingleFileReport
    {
        /*************************************************************************/
        private int MasterTableID = 607;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int ConnectSingleReportFileID = 0;
        public int CriticalMassMediaAppID = 0;
        public int PersonnelFileDownloadID = 0;
        public string ReportName = "";
        public string FileName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public ConnectSingleFileReport() { }
        public ConnectSingleFileReport(int connectSingleReportFileID)
        {
            string localFunction = "ConnectSingleFileReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "ConnectSingleFileReport_Process";
                data.AddParam("@Type", "connect-single-file-report-information");
                data.AddParam("@ConnectSingleReportFileID", connectSingleReportFileID);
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
            string localFunction = "ActionPlan.LoadRecord(" + function + ")";
            try
            {
                this.ConnectSingleReportFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConnectSingleReportFileID", function));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", function));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", function));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", function);
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ConnectSingleReportFileID, fieldValue);
        }
        public static string Update(int connectSingleReportFileID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ConnectSingleFileReport record = new ConnectSingleFileReport(connectSingleReportFileID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ConnectSingleFileReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ConnectSingleFileReport_Process";
                data.AddParam("@Type", "connect-single-file-report-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                data.AddParam("@PersonnelFileDownloadID", this.PersonnelFileDownloadID);
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@FileName", this.FileName);
                data.AddParam("@UserName", this.AddedBy);
                this.ConnectSingleReportFileID = data.NewID(true);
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

            if (this.ConnectSingleReportFileID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.ConnectSingleReportFileID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Problem Adding The File");

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ConnectSingleFileReport GetReportByApp(int criticalMassMediaAppID)
        {
            string localFunction = "ConnectSingleFileReport.GetReportByApp()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ConnectSingleFileReport connectSingleFileReport = new ConnectSingleFileReport();

            try
            {
                data.StoredProcedure = "ConnectSingleFileReport_Process";
                data.AddParam("@Type", "connect-single-file-report-by-app-id");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    connectSingleFileReport.LoadRecord(row, localFunction);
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

            return connectSingleFileReport;
        }
        /*************************************************************************/

    }
}
