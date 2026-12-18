using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TroubleTicketSystemFollowUp
    {
        /*************************************************************************/
        public const int MasterTableID = 582;
        /*************************************************************************/

        /*************************************************************************/
        public int TroubleTicketSystemFollowUpID = 0;
        public int TroubleTicketSystemID = 0;
        public string FollowUpMessage = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public TroubleTicketSystemFollowUp()
        {
        }
        public TroubleTicketSystemFollowUp(int troubleTicketSystemFollowUpID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemFollowUp(int)";
            try
            {

                data.StoredProcedure = "TroubleTicketSystemFollowUp_Process";
                data.AddParam("@Type", "trouble-ticket-system-followup-information");
                data.AddParam("@TroubleTicketSystemFollowUpID", troubleTicketSystemFollowUpID);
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
            string localFunction = "TroubleTicketSystemFollowUp.LoadRecord(" + function + ")";
            try
            {
                this.TroubleTicketSystemFollowUpID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemFollowUpID", localFunction));
                this.TroubleTicketSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemID", localFunction));
                this.FollowUpMessage = DatabaseConnect.DataRowField(row, "FollowUpMessage", localFunction);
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TroubleTicketSystemFollowUp.MasterTableID, fieldName, this.TroubleTicketSystemFollowUpID, fieldValue);
        }
        public static void Update(int troubleTicketSystemFollowUpID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TroubleTicketSystemFollowUp record = new TroubleTicketSystemFollowUp(troubleTicketSystemFollowUpID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TroubleTicketSystemFollowUp_Process";
                data.AddParam("@Type", "trouble-ticket-system-followup-add");
                data.AddParam("@TroubleTicketSystemID", this.TroubleTicketSystemID);
                data.AddParam("@FollowUpMessage", this.FollowUpMessage);
                data.AddParam("@UserName", this.AddedBy);
                this.TroubleTicketSystemFollowUpID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemFollowUpID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static TroubleTicketSystemFollowUp[] List(int troubleTicketSystemID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystemFollowUp[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystemFollowUp.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystemFollowUp_Process";
                data.AddParam("@Type", "trouble-ticket-system-followup-list");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystemID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemFollowUp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemFollowUp();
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
    }
}
