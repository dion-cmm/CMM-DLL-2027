using System;
using System.Data;
using System.Linq;

namespace CMM
{
    public class EmailLog
    {

        #region
        /*************************************************************************/
        public const int CriticalMassMediaApplicationID = 227;
        private const int MasterTableID = 597;
        /*************************************************************************/


        public int EmailLogID = 0;
        public string EmailSubject = "";
        public string EmailBody = "";
        public string EmailTo = "";
        public string DateAdded = "";
        public int CriticalMassMediaAppID = 0;
        public bool EmailSent = false;
        public string SendTime = "";
        public string Attachments = "";

        public bool ValidRecord = false;
        public CMM.Personnel PersonnelInformation = new Personnel();
        #endregion

        #region
        public EmailLog(int emailLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "EmailLog(int)";

            try
            {

                data.StoredProcedure = "EmailLog_Process";
                data.AddParam("@Type", "email-log-information");
                data.AddParam("@EmailLogID", emailLogID);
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
                log.AddNote("emailLogID", emailLogID);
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
        public EmailLog()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.EmailLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailLogID", function));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", function));
                this.EmailSubject = DatabaseConnect.DataRowField(row, "EmailSubject", function);
                this.EmailBody = DatabaseConnect.DataRowField(row, "EmailBody", function);
                this.EmailTo = DatabaseConnect.DataRowField(row, "EmailTo", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.SendTime = DatabaseConnect.DataRowField(row, "SendTime", function);
                this.Attachments = DatabaseConnect.DataRowField(row, "Attachments", function);
                this.EmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EmailSent", function));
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EmailLog.MasterTableID, fieldName, this.EmailLogID, fieldValue, trackChanges);
        }
        public static string Update(int emailLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EmailLog emailLog = new EmailLog(emailLogID);
            emailLog.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EmailLog.Add()";

            try
            {

                data.StoredProcedure = "EmailLog_Process";
                data.AddParam("@Type", "email-log-add");
                data.AddParam("@EmailSubject", this.EmailSubject);
                data.AddParam("@EmailBody", this.EmailBody);
                data.AddParam("@EmailTo", this.EmailTo);
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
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

            if (this.EmailLogID > 0)
            {
                string[] emailList = Functions.Split(this.EmailTo, ",");

                for (int counter =0; counter < emailList.Length; counter++)
                {
                    string email = Functions.cmm_cstr(emailList[counter]);

                    if (!string.IsNullOrEmpty(email))
                    {
                        CMM.Personnel personnel = new CMM.Personnel(email);
                        if (personnel.PersonnelID > 0)
                        {
                            EmailLogPersonnel addLog = new EmailLogPersonnel();
                            addLog.PersonnelID = personnel.PersonnelID;
                            addLog.EmailLogID = this.EmailLogID;
                            addLog.Add();

                        }
                    }
                }
            }
            return CMM.JSON.jsonWrite(true, this.EmailLogID.ToString());

        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        #endregion


        public static EmailLog[] ListByAppID(int cmmAppID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailLog[] logList = new EmailLog[0];
            int counter = 0;
            string localFunction = "CMM.EmailLog.ListByAppID()";
            try
            {

                data.StoredProcedure = "EmailLog_Process";
                data.AddParam("@Type", "email-log-list-by-app");
                data.AddParam("@CriticalMassMediaAppID", cmmAppID);
                dt = data.GetData(true, localFunction);
                logList = new EmailLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new EmailLog();
                    logList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return logList;

        }
        public static EmailLog[] ListByPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailLog[] logList = new EmailLog[0];
            int counter = 0;
            string localFunction = "CMM.EmailLog.ListByPersonnel()";
            try
            {

                data.StoredProcedure = "EmailLog_Process";
                data.AddParam("@Type", "email-log-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                logList = new EmailLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new EmailLog();
                    logList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return logList;

        }

        public static string MostRecentDate(EmailLog[] emailLog, string emailAddress)
        {
            string mostRecentDate = "";

            EmailLog[] filteredLog = Array.FindAll(emailLog, x => x.EmailTo == emailAddress); ;

            filteredLog = filteredLog.OrderByDescending(a => a.EmailLogID).ToList().ToArray();

            if (filteredLog.Length > 0)
            {
                mostRecentDate = filteredLog[0].DateAdded;
            }
            return mostRecentDate;
        }

    }

}
