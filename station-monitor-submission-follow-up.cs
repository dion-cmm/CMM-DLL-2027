using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Amazon.S3.Model;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace CMM
{
    public class StationMonitorSubmissionFollowUp
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 551;
        /*************************************************************************/

        public int StationMonitorSubmissionActionPlanID = 0;
        public int StationMonitorSubmissionID = 0;
        public string StationMonitorSubmissionActionPlanText = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";


        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public StationMonitorSubmissionFollowUp()
        {

        }
        public StationMonitorSubmissionFollowUp(int stationMonitorSubmissionActionPlanID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorSubmission(int)";

            try
            {
                data.StoredProcedure = "StationMonitorSubmissionFollowUp_Process";
                data.AddParam("@Type", "station-monitor-submission-follow-up-information");
                data.AddParam("@StationMonitorSubmissionActionPlanID", stationMonitorSubmissionActionPlanID);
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
                log.AddNote("StationMonitorSubmissionActionPlanID", stationMonitorSubmissionActionPlanID);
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
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationMonitorSubmission.LoadRecord(" + function + ")";

            try
            {
                this.StationMonitorSubmissionActionPlanID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionActionPlanID", localFunction));
                this.StationMonitorSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionID", localFunction));
                this.StationMonitorSubmissionActionPlanText = DatabaseConnect.DataRowField(row, "StationMonitorSubmissionActionPlanText", localFunction);                
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationMonitorSubmissionFollowUp.MasterTableID, fieldName, this.StationMonitorSubmissionActionPlanID, fieldValue, trackChanges);
        }
        public static string Update(int stationMonitorSubmissionActionPlanID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorSubmissionFollowUp record = new StationMonitorSubmissionFollowUp(stationMonitorSubmissionActionPlanID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int stationMonitorSubmissionActionPlanID)
        {
            StationMonitorSubmissionFollowUp record = new StationMonitorSubmissionFollowUp(stationMonitorSubmissionActionPlanID);
            return record.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Add(int stationMonitorSubmissionID, string actionPlanText)
        {
            string localFunction = "StationMonitorSubmission.Add()";
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (stationMonitorSubmissionID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2847));
            }

            if (string.IsNullOrEmpty(actionPlanText))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2849));
            }

            if (actionPlanText.Length > 150)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2848));
            }

            int stationMonitorSubmissionActionPlan = 0;
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorSubmissionFollowUp_Process";
                data.AddParam("@Type", "station-monitor-submission-follow-up-add");
                data.AddParam("@StationMonitorSubmissionID", stationMonitorSubmissionID);
                data.AddParam("@StationMonitorSubmissionActionPlanText", actionPlanText);
                data.AddParam("@UserName", Functions.CurrentUser());
                stationMonitorSubmissionActionPlan = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (stationMonitorSubmissionActionPlan > 0)
            {
                return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(2850));
            }
            else
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2851));
            }


        }
        public static string MarkComplete(int stationMonitorSubmissionID)
        {
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //update
            StationMonitorSubmission.Update(stationMonitorSubmissionID, "ActionPlansEntered", "getdate()");

            //send email
            StationMonitorSubmission.SendActionPlanEnteredEmail(stationMonitorSubmissionID);

            return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(2857));

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             



        public static StationMonitorSubmissionFollowUp[] List(int stationMonitorSubmissionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorSubmissionFollowUp[] list = null;
            int counter = 0;
            string localFunction = "StationMonitorSubmissionFollowUp.List()";

            try
            {

                data.StoredProcedure = "StationMonitorSubmissionFollowUp_Process";
                data.AddParam("@Type", "station-monitor-submission-follow-up-list");
                data.AddParam("@StationMonitorSubmissionID", stationMonitorSubmissionID);
                dt = data.GetData(true, localFunction);
                list = new StationMonitorSubmissionFollowUp[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorSubmissionFollowUp();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
  #endregion

    }
}
