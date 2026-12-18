using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class NielsenTShirt
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 210;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 558;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenTShirtID = 0;
        public string NielsenTShirtStory = "";
        public string NielsenTShirtNameAddress = "";
        public string NielsenTShirtSize = "";
        public bool NielsentTShirtFavorite = false;
       
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/

        /*************************************************************************/
        public NielsenTShirt()
        {
        }
        public NielsenTShirt(int nielsenTShirtID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenTShirt(int)";
            try
            {

                data.StoredProcedure = "NielsenTShirt_Process";
                data.AddParam("@Type", "nielsen-tshirt-information");
                data.AddParam("@NielsenTShirtID", nielsenTShirtID);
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
            string localFunction = "NielsenTShirt.LoadRecord(" + function + ")";
            try
            {
                this.NielsenTShirtID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenTShirtID", localFunction));
                this.NielsenTShirtStory = DatabaseConnect.DataRowField(row, "NielsenTShirtStory", localFunction);
                this.NielsenTShirtNameAddress = DatabaseConnect.DataRowField(row, "NielsenTShirtNameAddress", localFunction);
                this.NielsenTShirtSize = DatabaseConnect.DataRowField(row, "NielsenTShirtSize", localFunction);
                this.NielsentTShirtFavorite = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsentTShirtFavorite", localFunction));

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
            CMM.Data.UpdateField(NielsenTShirt.MasterTableID, fieldName, this.NielsenTShirtID, fieldValue);
        }
        public static void Update(int nielsenTShirtID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenTShirt record = new NielsenTShirt(nielsenTShirtID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenTShirt_Process";
                data.AddParam("@Type", "nielsen-tshirt-add");
                data.AddParam("@NielsenTShirtStory", this.NielsenTShirtStory);
                data.AddParam("@NielsenTShirtNameAddress", this.NielsenTShirtNameAddress);
                data.AddParam("@NielsenTShirtSize", this.NielsenTShirtSize);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenTShirtID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.NielsenTShirtID > 0)
            {
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(NielsenTShirt.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                SendEmail(this);


                return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(2995));

            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }

        public string AddForm()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(NielsenTShirt.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.NielsenTShirtStory))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2992));
            }

            if (string.IsNullOrEmpty(this.NielsenTShirtNameAddress))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2993));
            }

            if (string.IsNullOrEmpty(this.NielsenTShirtSize))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2994));
            }

            return this.Add();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.NielsenTShirtID.ToString());
        }
        public static string Remove(int nielsenTShirtID)
        {
            NielsenTShirt record = new NielsenTShirt(nielsenTShirtID);
            return record.Remove();
        }

        public static void SendEmail(NielsenTShirt nielsenTShirt)
        {
            CMM.Email email = new Email(Email.CONNECT, 237);

            email.Message = Functions.cmm_replace(email.Message, "[STORY]", Functions.cmm_text(nielsenTShirt.NielsenTShirtStory));
            email.Message = Functions.cmm_replace(email.Message, "[NAME_ADDRESS]", Functions.cmm_text(nielsenTShirt.NielsenTShirtNameAddress));
            email.Message = Functions.cmm_replace(email.Message, "[SHIRT_SIZE]", Functions.cmm_text(nielsenTShirt.NielsenTShirtSize));
            email.EmailRequestID = 189;
            email.Send();

        }
        /*************************************************************************/
        public class Connect
        {

            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenTShirt.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                return true;
            }
        }
    }
}
