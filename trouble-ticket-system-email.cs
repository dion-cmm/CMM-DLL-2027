using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TroubleTicketSystemEmail
    {
        /*************************************************************************/
        public const int MasterTableID = 581;
        /*************************************************************************/

        /*************************************************************************/
        public int TroubleTicketSystemEmailID = 0;
        public int TroubleTicketSystemID = 0;
        public int PersonnelID = 0;
        public string PersonnelTitle = "";
        public int AddedByPersonnelID = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/
        public TroubleTicketSystemEmail()
        {
        }
        public TroubleTicketSystemEmail(int troubleTicketSystemEmailID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemEmail(int)";
            try
            {

                data.StoredProcedure = "TroubleTicketSystemEmail_Process";
                data.AddParam("@Type", "trouble-ticket-system-email-information");
                data.AddParam("@TroubleTicketSystemEmailID", troubleTicketSystemEmailID);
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
            string localFunction = "TroubleTicketSystemEmail.LoadRecord(" + function + ")";
            try
            {
                this.TroubleTicketSystemEmailID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemEmailID", localFunction));
                this.TroubleTicketSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.AddedByPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AddedByPersonnelID", localFunction));
                this.PersonnelTitle = DatabaseConnect.DataRowField(row, "PersonnelTitle", localFunction);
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
            CMM.Data.UpdateField(TroubleTicketSystemEmail.MasterTableID, fieldName, this.TroubleTicketSystemEmailID, fieldValue);
        }
        public static void Update(int troubleTicketSystemEmailID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TroubleTicketSystemEmail record = new TroubleTicketSystemEmail(troubleTicketSystemEmailID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TroubleTicketSystemEmail_Process";
                data.AddParam("@Type", "trouble-ticket-system-email-add");
                data.AddParam("@TroubleTicketSystemID", this.TroubleTicketSystemID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@PersonnelTitle", this.PersonnelTitle);
                data.AddParam("@AddedByPersonnelID", this.AddedByPersonnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TroubleTicketSystemEmailID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemEmailID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemID.ToString());
        }
        public static string Remove(int TroubleTicketSystemEmailID)
        {
            TroubleTicketSystemEmail TroubleTicketSystemEmail = new TroubleTicketSystemEmail(TroubleTicketSystemEmailID);
            return TroubleTicketSystemEmail.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/              
        public static TroubleTicketSystemEmail[] List(int troubleTicketSystemID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystemEmail[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystemEmail.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystemEmail_Process";
                data.AddParam("@Type", "trouble-ticket-system-email-list");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystemID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemEmail[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemEmail();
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
