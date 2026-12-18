using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class EmailScheduleLog
    {
        /*************************************************************************/
        //This was built in July 26, 2022 to schedule emails as opposed to them
        //going out right away.  Requested by Corinne
        /*************************************************************************/

        #region
        /*************************************************************************/
        public const int MasterTableID = 534;
        /*************************************************************************/


        /*************************************************************************/
        public int EmailScheduleLogID = 0;
        public string EmailTo = "";
        public string EmailSubject = "";
        public string EmailMessage = "";
        public string EmailFrom = "";
        public string EmailBCC = "";
        public string SendTime = "";
        public bool EmailSent = false;
        public string DateTimeSent = "";
        public int EmailType = 0;
        public string EmailFromName = "";
        public string AddedBy = "";
        public string DateAdded = null;
        public int ProjectID = 0;
        public int CriticalMassMediaAppID = 0;
        public string AttachmentList = "";
        /*************************************************************************/


        #endregion

        #region
        public EmailScheduleLog()
        {

        }
        public EmailScheduleLog(int emailScheduleLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "EmailScheduleLog()";

            try
            {
                data.StoredProcedure = "EmailScheduleLog_Process";
                data.AddParam("@Type", "email-schedule-log-information");
                data.AddParam("@EmailScheduleLogID", emailScheduleLogID);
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

            try
            {
                this.EmailScheduleLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailScheduleLogID"));
                this.EmailTo = DatabaseConnect.DataRowField(row, "EmailTo");
                this.EmailSubject = DatabaseConnect.DataRowField(row, "EmailSubject");
                this.EmailMessage = DatabaseConnect.DataRowField(row, "EmailMessage");
                this.EmailFrom = DatabaseConnect.DataRowField(row, "EmailFrom");
                this.EmailBCC = DatabaseConnect.DataRowField(row, "EmailBCC");
                this.SendTime = DatabaseConnect.DataRowField(row, "SendTime");
                this.DateTimeSent = DatabaseConnect.DataRowField(row, "DateTimeSent");
                this.EmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EmailSent"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.AttachmentList = DatabaseConnect.DataRowField(row, "AttachmentList");
                this.EmailFromName = DatabaseConnect.DataRowField(row, "EmailFromName");
                this.EmailType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailType"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID"));

            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EmailScheduleLog.MasterTableID, fieldName, this.EmailScheduleLogID, fieldValue, trackChanges);
        }
        public static string Update(int emailScheduleLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EmailScheduleLog record = new EmailScheduleLog(emailScheduleLogID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "EmailScheduleLog_Process";
                data.AddParam("@Type", "email-schedule-log-add");
                data.AddParam("@EmailTo", this.EmailTo);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EmailScheduleLogID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.EmailScheduleLogID > 0)
            {
                
                this.Update("EmailFrom", this.EmailFrom);
                this.Update("EmailFrom", this.EmailFrom);
                this.Update("EmailFromName", this.EmailFromName);
                this.Update("EmailSubject", this.EmailSubject);
                this.Update("EmailMessage", this.EmailMessage);
                this.Update("EmailBCC", this.EmailBCC);
                this.Update("SendTime", this.SendTime);
                this.Update("EmailType", this.EmailType);
                this.Update("CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                if (!string.IsNullOrEmpty(this.AttachmentList))
                {
                    this.Update("AttachmentList", this.AttachmentList);
                }

                return CMM.JSON.jsonWrite(true, this.EmailScheduleLogID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Recod");
            }

        }
        #endregion

        #region
        public static void BuildFromEmail(CMM.Email cmmEmail, string sendTime ="")
        {
            //9.22.24
            //this is a simple function that will take a CMM.Email and convert it to a 
            //Schedule Log

            //if we don't have a send time, then make it now
            if (string.IsNullOrWhiteSpace(sendTime))
            {
                sendTime = Functions.Now();
            }

            //build the schedule log
            CMM.EmailScheduleLog emailScheduleLog = new EmailScheduleLog();

            emailScheduleLog.EmailTo = cmmEmail.To;
            emailScheduleLog.EmailSubject = cmmEmail.Subject;
            emailScheduleLog.EmailFrom = cmmEmail.From;
            emailScheduleLog.EmailFromName = cmmEmail.FromName;
            emailScheduleLog.EmailType = cmmEmail.EmailType;
            emailScheduleLog.EmailMessage = cmmEmail.Message;
            emailScheduleLog.CriticalMassMediaAppID = cmmEmail.CriticalMassMediaAppID;
            emailScheduleLog.SendTime = sendTime;
            emailScheduleLog.AttachmentList = cmmEmail.AttachmentLocation;
            //add the log
            emailScheduleLog.Add();
        }
        public static EmailScheduleLog[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailScheduleLog[] emailList = new EmailScheduleLog[0];
            int counter = 0;
            string localFunction = "EmailScheduleLog.List()";
            try
            {
                data.StoredProcedure = "EmailScheduleLog_Process";
                data.AddParam("@Type", "email-schedule-log-list");
                dt = data.GetData(true, localFunction);
                emailList = new EmailScheduleLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    emailList[counter] = new EmailScheduleLog();
                    emailList[counter].LoadRecord(row);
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

            return emailList;

        }

        public static void SendEmails()
        {
            /*************************************************************************/
            // Get list ofemails to send
            /*************************************************************************/
            EmailScheduleLog[] emailList = List();

            /*************************************************************************/
            // loop through each record and send
            /*************************************************************************/
            for (int counter = 0; counter < emailList.Length; counter++)
            {
                EmailScheduleLog emailLog = emailList[counter];

                //in case there are two processes running at the same time, reload
                //to see if it hasn't been sent yet
                EmailScheduleLog checkEmailLog = new EmailScheduleLog(emailLog.EmailScheduleLogID);
                if (!checkEmailLog.EmailSent)
                {
                    //mark as sent
                    emailLog.Update("EmailSent", 1);
                    emailLog.Update("DateTimeSent", "getdate()");

                    //now send
                    CMM.Email emailSend = new CMM.Email(emailLog.EmailType, 0);
                    emailSend.Subject = emailLog.EmailSubject;
                    emailSend.Message = emailLog.EmailMessage;
                    emailSend.To = emailLog.EmailTo;
                    emailSend.From = emailLog.EmailFrom;
                    emailSend.CriticalMassMediaAppID = emailLog.CriticalMassMediaAppID;

                    if (!string.IsNullOrEmpty(emailLog.EmailFromName))
                    {
                        emailSend.FromName = emailLog.EmailFromName;
                    }
                    emailSend.BCC = emailLog.EmailBCC;

                    if (!string.IsNullOrEmpty(emailLog.AttachmentList))
                    {
                        emailSend.AttachmentLocation = emailLog.AttachmentList;
                    }
                    emailSend.Send();

                }

            }


        }
        #endregion

    }//Forma
}
