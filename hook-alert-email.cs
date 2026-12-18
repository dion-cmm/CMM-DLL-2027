using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class HookAlertEmail
    {
        /***************************************************************************************/
        public const int CriticalMassMediaAppID = 289;
        /***************************************************************************************/

        public string PersonnelName = "";
        public string PersonnelEmail = "";
        public string StationName = "";
        public int PersonnelID = 0;
        public string JobTitle = "";
        public string DateHooksDue = "";

        public HookAlertEmail() { }


        public static string SendEmails()
        {           
                string startDate = Functions.cmm_date(Functions.FormData("StartDate"));
                string endDate = Functions.cmm_date(Functions.FormData("EndDate"));
                string subject = Functions.FormData("Subject");
                string message = Functions.FormData("Message");
                string[] uploadImageList = Functions.Split(Functions.FormData("ImageFile"));

                SendEmails(startDate, endDate, subject, message, uploadImageList);
           
            return CMM.JSON.jsonWrite(true, "Emails have been sent!");
        }
        public static string SendEmails(string startDate, string endDate, string emailSubjectText, string message, string[] uploadImageList)
        {
            /* Revamped on 9.14.26 */
            try
            {
                /***********************************************************************************/
                /* Variables and current user  */
                /***********************************************************************************/
                string processingFolder = Globals.TemporaryProcessingPath();
                processingFolder += "Hook_Alert_Email/";
                string emailTracker = "";
                int currentUserID = Functions.IntranetUserID();
                CMM.Personnel currentPersonnel = new CMM.Personnel(currentUserID);

                /***********************************************************************************/
                /* Get List of emails to send (Duped by Station, Name,   */
                /***********************************************************************************/
                CMM.HookAlertEmail[] theList = HookAlertEmail.ReportList(startDate, endDate);

                /***********************************************************************************/
                /* process through all the options and send the email */
                /***********************************************************************************/
                for (int counter = 0; counter < theList.Length; counter++)
                {
                    HookAlertEmail record = theList[counter];

                    /***********************************************************************************/
                    /* Build the Email  and send it*/
                    /***********************************************************************************/
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 371);
                    email.To = record.PersonnelEmail;
                    email.From = currentPersonnel.Email;
                    email.Subject = CMM.Functions.cmm_replace(email.Subject, "[STATION_NAME]", record.StationName);
                    email.Subject = CMM.Functions.cmm_replace(email.Subject, "[SUBJECT]", emailSubjectText);
                    email.Message = CMM.Functions.cmm_replace(email.Message, "[NAME]", record.PersonnelName);
                    email.Message = CMM.Functions.cmm_replace(email.Message, "[CUSTOM_MESSAGE]", Functions.cmm_text(message));
                    email.CriticalMassMediaAppID = CMM.HookAlertEmail.CriticalMassMediaAppID;
                    if (uploadImageList != null)
                    {
                        for (int fileCounter = 0; fileCounter < uploadImageList.Length; fileCounter++)
                        {
                            string imageFile = uploadImageList[fileCounter];
                            if (!string.IsNullOrEmpty(imageFile))
                            {
                                string fullPath = processingFolder + imageFile;


                                if (!string.IsNullOrEmpty(email.AttachmentLocation))
                                {
                                    email.AttachmentLocation += ",";
                                }

                                email.AttachmentLocation += fullPath;
                            }
                        }
                    }
                    email.Send();
                    #endregion

                    /***********************************************************************************/
                    /* build the email tracker */
                    /***********************************************************************************/
                    emailTracker += record.PersonnelName + "&nbsp;(" + record.PersonnelEmail + ") @ " + record.StationName + "<br/>";
                }

                /***********************************************************************************/
                /* Send out Summary Email */
                /***********************************************************************************/
                #region
                CMM.Email summaryEmail = new CMM.Email(CMM.Email.INTRANET, 372);
                summaryEmail.EmailRequestID = 230;
                summaryEmail.From = currentPersonnel.Email;
                summaryEmail.CC = currentPersonnel.Email;
                summaryEmail.Subject = CMM.Functions.cmm_replace(summaryEmail.Subject, "[START_DATE]", startDate);
                summaryEmail.Subject = CMM.Functions.cmm_replace(summaryEmail.Subject, "[END_DATE]", endDate);
                summaryEmail.Message = CMM.Functions.cmm_replace(summaryEmail.Message, "[START_DATE]", startDate);
                summaryEmail.Message = CMM.Functions.cmm_replace(summaryEmail.Message, "[END_DATE]", endDate);
                summaryEmail.Message = CMM.Functions.cmm_replace(summaryEmail.Message, "[EMAIL_TRACKER_LIST]", emailTracker);
                summaryEmail.Send();
                #endregion
            }
            catch (Exception ex)
            {
                Log log = new Log("HookAlertEmail.SendEmail", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, ex.Message);
            }

            return CMM.JSON.jsonWrite(true, "Emails have been sent!");
        }

        public static HookAlertEmail[] DION_DELETE_EmailList(string startDate, string endDate)
        {

            
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            HookAlertEmail[] list = null;


            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-callout-hook-alert-email-unique");
            data.AddParam("@StartDate", startDate);
            data.AddParam("@EndDate", endDate);
            dt = data.GetData(true, "HookAlertEmail.EmailList");
            list = new HookAlertEmail[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.HookAlertEmail();
                list[counter].PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "HookAlertEmail.EmailList");
                list[counter].PersonnelName = DatabaseConnect.DataRowField(row, "Name", "HookAlertEmail.EmailList");
                list[counter].StationName = DatabaseConnect.DataRowField(row, "StationName", "HookAlertEmail.EmailList");
                counter++;
            }

            return list;
        }

        public static HookAlertEmail[] ReportList(string startDate, string endDate)
        {

            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            HookAlertEmail[] list = null;


            data.StoredProcedure = "Reports_Process";
            data.AddParam("@Type", "report-callout-hook-alert-email-all");
            data.AddParam("@StartDate", startDate);
            data.AddParam("@EndDate", endDate);
            dt = data.GetData(true, "HookAlertEmail.ReportList");
            list = new HookAlertEmail[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new CMM.HookAlertEmail();
                list[counter].PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Email", "HookAlertEmail.ReportList"));
                list[counter].PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "HookAlertEmail.ReportList");
                list[counter].PersonnelName = DatabaseConnect.DataRowField(row, "Name", "HookAlertEmail.ReportList");
                list[counter].StationName = DatabaseConnect.DataRowField(row, "StationName", "HookAlertEmail.ReportList");
                list[counter].DateHooksDue = Functions.cmm_date(DatabaseConnect.DataRowField(row, "HookDueDate", "HookAlertEmail.ReportList"));
                counter++;
            }

            return list;
        }

        public static string UploadFile()
        {
            string tempProcessingPath = Globals.TemporaryProcessingPath();

            tempProcessingPath += "Hook_Alert_Email/";
            Functions.DirectoryCreate(tempProcessingPath);

            //get the file list
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            //if we don't have any files
            if (hfc.Count == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Files Found");
            }

            //get the file (single file)            
            System.Web.HttpPostedFile hpf = hfc[0];
            string fileName = "";
            if (hpf.ContentLength > 0)
            {
                //get the file name and add to the full path name
                fileName = Path.GetFileName(hpf.FileName);
                fileName = Functions.DateTimeStamp() + "_" + fileName;
                fileName = Functions.cmm_replace(fileName, " ", "_");

                string fullPath = tempProcessingPath + fileName;

                // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                if (!File.Exists(fullPath))
                {
                    // SAVE THE FILES IN THE FOLDER.
                    hpf.SaveAs(fullPath);
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "That file already exists");
                }
            }

            return CMM.JSON.jsonWrite(true, fileName);
        }

    }
}
