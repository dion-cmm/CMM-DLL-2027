using System;
using System.Data;

namespace CMM
{
    public class EmailLogPersonnel
    {

        #region
        /*************************************************************************/
        // public const int CriticalMassMediaApplicationID = 227;
        //private const int MasterTableID = 597;
        //EmailLogPersonnel
        /*************************************************************************/

        public int EmailLogPersonnelID = 0;
        public int EmailLogID = 0;
        public int PersonnelID = 0;
        #endregion

        #region
        
        public EmailLogPersonnel()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.EmailLogPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailLogPersonnelID", function));
                this.EmailLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailLogID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
            }
            catch (Exception ex)
            {
                Log log = new Log("EmailLog.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EmailLog.Add()";

            try
            {

                data.StoredProcedure = "EmailLogPersonnel_Process";
                data.AddParam("@Type", "email-log-personnel-add");
                data.AddParam("@EmailLogID", this.EmailLogID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                this.EmailLogID = data.NewID(true);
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

            return CMM.JSON.jsonWrite(true, this.EmailLogPersonnelID.ToString());

        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        #endregion


    }

}
