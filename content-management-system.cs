using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


using System.IO;
using static CMM.GSelectorCoding;

namespace CMM
{
    public class ContentManagementSystem
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 238;
        /*************************************************************************/

        public ContentManagementSystem() { }
        public static string GetLink(TroubleTicketSystem troubleTicketSystem)
        {

            string link = Functions.WebsiteConnect() + "/linear-cms/linear-cms-index.aspx?gsid=" + troubleTicketSystem.GetTicketHashCode();
            return link;

        }
        public static string EmailLink(TroubleTicketSystem troubleTicketSystem)
        {

            string link = Functions.WebsiteConnect() + "/linear-cms/lcms.aspx?gsid=" + troubleTicketSystem.GetTicketHashCode();
            return link;

        }
        public static bool ValidPermissionsForTicket(TroubleTicketSystem troubleTicketSystem, int personnelID)
        {
            CMM.Personnel personnel = new Personnel(personnelID);

            if (personnel.PersonnelID == 0)
            {
                return false;
            }
            
            if (personnel.PersonnelID == troubleTicketSystem.PersonnelID)
            {
                return true;


            }

            CMM.TroubleTicketSystemEmail[] emailList = TroubleTicketSystemEmail.List(troubleTicketSystem.TroubleTicketSystemID);
            for (int counter = 0; counter < emailList.Length; counter++)
            {
                CMM.TroubleTicketSystemEmail ticketSystemEmail = emailList[counter];
                if (ticketSystemEmail.PersonnelID == personnel.PersonnelID)
                {
                    return true;

                }
            }

            //otherwise not
            return false;
        }
        public static string AddInitial(TroubleTicketSystem troubleTicketSystem)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();


            if (troubleTicketSystem.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3182));
            }

            if (troubleTicketSystem.CMMStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3179));
            }

            string resultMessage = ""; // troubleTicketSystem.AddInitial();

            JSONMessage jsonMessage = JSON.Deserialize(resultMessage);

            if (!jsonMessage.success)
            {
                return resultMessage;
            }

            int troubleTicketSystemID = Functions.cmm_cint(jsonMessage.message);

            troubleTicketSystem.Update("TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);

            CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);

            CMM.TroubleTicketSystemEmail troubleTicketSystemEmail = new CMM.TroubleTicketSystemEmail();
            string sVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "SVPP", "id");
            string[] svppIDArray = Functions.Split(sVPP, ";");
            for (int counter = 0; counter < svppIDArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(svppIDArray[counter]);
                if (personnelID > 0)
                {
                    troubleTicketSystemEmail = new TroubleTicketSystemEmail();
                    troubleTicketSystemEmail.PersonnelID = personnelID;
                    troubleTicketSystemEmail.PersonnelTitle = "SVPP";
                    troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                    troubleTicketSystemEmail.Add();
                }
            }

            string programDirector = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Program Director", "id");
            string[] programDirectorArray = Functions.Split(programDirector, ";");
            for (int counter = 0; counter < programDirectorArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(programDirectorArray[counter]);
                if (personnelID > 0)
                {
                    troubleTicketSystemEmail = new TroubleTicketSystemEmail();
                    troubleTicketSystemEmail.PersonnelID = personnelID;
                    troubleTicketSystemEmail.PersonnelTitle = "Program Director";
                    troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                    troubleTicketSystemEmail.Add();
                }
            }

            string curator = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Curator", "id");
            string[] curatorArray = Functions.Split(curator, ";");
            for (int counter = 0; counter < curatorArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(curatorArray[counter]);
                if (personnelID > 0)
                {
                    troubleTicketSystemEmail = new TroubleTicketSystemEmail();
                    troubleTicketSystemEmail.PersonnelID = personnelID;
                    troubleTicketSystemEmail.PersonnelTitle = "Curator";
                    troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                    troubleTicketSystemEmail.Add();
                }
            }

            //add Log Scheduler
            string searchJobTitle = "Log Scheduler";
            string logScheduler = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, searchJobTitle, "id");
            string[] logSchedulerArray = Functions.Split(logScheduler, ";");
            for (int counter = 0; counter < logSchedulerArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(logSchedulerArray[counter]);
                if (personnelID > 0)
                {
                    troubleTicketSystemEmail = new TroubleTicketSystemEmail();
                    troubleTicketSystemEmail.PersonnelID = personnelID;
                    troubleTicketSystemEmail.PersonnelTitle = searchJobTitle ;
                    troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                    troubleTicketSystemEmail.Add();
                }
            }


            return JSON.jsonWrite(true, troubleTicketSystemID.ToString());

        }
        public static string Submit(CMM.TroubleTicketSystem troubleTicketSystem)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //verify
            #region

            if (string.IsNullOrEmpty(troubleTicketSystem.TroubleTicketSubject))
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(3324));
            }
            if (troubleTicketSystem.TroubleTicketSystemIssueID == 0)
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(3181));
            }

            if (troubleTicketSystem.TroubleTicketSystemPriorityLevelID == 0)
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(3180));
            }

            if (string.IsNullOrEmpty(troubleTicketSystem.TheIssue))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3194));
            }
            #endregion

            troubleTicketSystem.Update("TroubleTicketSystemIssueID", troubleTicketSystem.TroubleTicketSystemIssueID);
            troubleTicketSystem.Update("TroubleTicketSystemPriorityLevelID", troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
            troubleTicketSystem.Update("TheIssue", troubleTicketSystem.TheIssue);
            troubleTicketSystem.Update("TroubleTicketSubject", troubleTicketSystem.TroubleTicketSubject);
            if (!string.IsNullOrEmpty(troubleTicketSystem.AdditionalNotes))
            {
                troubleTicketSystem.Update("AdditionalNotes", troubleTicketSystem.AdditionalNotes);
            }


            CMM.TroubleTicketSystemAttachment[] attachmentList = CMM.TroubleTicketSystemAttachment.List(troubleTicketSystem.TroubleTicketSystemID);
            CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);
            CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);
            CMM.Market cmmMarket = new CMM.Market(cmmStation.MarketID);
            CMM.Personnel submittedBy = new Personnel(troubleTicketSystem.PersonnelID);

            CMM.IHeartMediaProgrammingType programmingType = new IHeartMediaProgrammingType(cmmStation.IHeartProgrammingTypeID);
            CMM.TroubleTicketSystemPriorityLevel priorityLevel = new TroubleTicketSystemPriorityLevel(troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
            CMM.TroubleTicketSystemIssue generalIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);

            string ticketID = troubleTicketSystem.GetTicketID();

            CMM.Email email = new Email(Email.CONNECT, 252);
            email.To = "no-reply@criticalmassmedia.com";
            email.BCC = troubleTicketSystem.GetEmailList();
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", cmmStation.StationName);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[STATION]", cmmStation.StationName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", submittedBy.Name);
            email.Message = Functions.cmm_replace(email.Message, "[DATE]", Functions.cmm_date(troubleTicketSystem.DateAdded));
            email.Message = Functions.cmm_replace(email.Message, "[MARKET]", cmmMarket.MarketName);
            email.Message = Functions.cmm_replace(email.Message, "[FORMAT]", cmmFormat.FormatName);
            email.Message = Functions.cmm_replace(email.Message, "[PROGRAMMING_TYPE]", programmingType.IHeartMediaProgrammingTypeName);
            email.Message = Functions.cmm_replace(email.Message, "[PRIORITY_LEVEL]", priorityLevel.TroubleTicketSystemPriorityLevelName);
            email.Message = Functions.cmm_replace(email.Message, "[GENERAL_ISSUE]", generalIssue.TroubleTicketSystemIssueName);
            email.Message = Functions.cmm_replace(email.Message, "[DETAILED_ISSUE]", Functions.cmm_text(troubleTicketSystem.TheIssue));
//            email.CriticalMassMediaAppID = CMM

            if (!string.IsNullOrEmpty(troubleTicketSystem.AdditionalNotes))
            {
                email.Message = Functions.cmm_replace(email.Message, "[NOTES]", Functions.cmm_text(troubleTicketSystem.AdditionalNotes));
            }
            else
            {
                email.Message = Functions.cmm_replace(email.Message, "[NOTES]", "None");
            }

            string attachmentWriteList = "";
            if (attachmentList.Length == 0)
            {
                attachmentWriteList = "None";
            }
            else
            {
                for (int attachmentCounter = 0; attachmentCounter < attachmentList.Length; attachmentCounter++)
                {
                    CMM.TroubleTicketSystemAttachment ticketSystemAttachment = attachmentList[attachmentCounter];
                    attachmentWriteList += ticketSystemAttachment.DownloadLink() + "<br>";
                }
            }
            email.Message = Functions.cmm_replace(email.Message, "[ATTACHMENTS]", attachmentWriteList);

            string link = EmailLink(troubleTicketSystem);
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();


            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            return JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());

        }
        public static string AddNewUser(int troubleTicketSystemID, int personnelID)
        {
            int connectUserID = Functions.ConnectUserID(false);
            CMM.Personnel personnel = new Personnel(connectUserID);

            CMM.TroubleTicketSystemEmail troubleTicketSystemEmail = new TroubleTicketSystemEmail();
            troubleTicketSystemEmail.PersonnelID = personnelID;
            troubleTicketSystemEmail.PersonnelTitle = "Added By: " + personnel.Name + " on " + Functions.Today();
            troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystemID;
            troubleTicketSystemEmail.AddedByPersonnelID = connectUserID;
            troubleTicketSystemEmail.Add();

            return JSON.jsonWrite(true, troubleTicketSystemID.ToString());

        }
        public static string AddAttachmentt(int troubleTicketSystemID)
        {
            int iUploadedCnt = 0;

            string userUploadPath = Globals.ClientSaveAsPath();
            userUploadPath += "linear-cms/";
            Functions.DirectoryCreate(userUploadPath);

            userUploadPath += troubleTicketSystemID + "/";
            Functions.DirectoryCreate(userUploadPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(userUploadPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(userUploadPath + fileName);
                        iUploadedCnt = iUploadedCnt + 1;

                        CMM.TroubleTicketSystemAttachment attachment = new TroubleTicketSystemAttachment();
                        attachment.TroubleTicketSystemID = troubleTicketSystemID;
                        attachment.FileName = fileName;
                        attachment.Add();
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }

        }

        /*************************************************************************/
        public static bool CheckIsClosed(TroubleTicketSystem troubleTicketSystem)
        {
            bool isClosed = false;

            if (!string.IsNullOrEmpty(troubleTicketSystem.DateClosed))
            {
                isClosed = true;

            }

            return isClosed;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string TransferOwnership(int troubleTicketSystemID, int toPersonnelID, bool stayOnThread)
        {
            //get access to the app and  the help list
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get access to the ticket and make sure it's valid
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystem.TroubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3287));
            }

            //make sure we have a proper person to transfer to
            CMM.Personnel newPersonnel = new CMM.Personnel(toPersonnelID);
            if (newPersonnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3345));
            }

            //get the original submitter of the tikcet
            CMM.Personnel originalPersonnel = new CMM.Personnel(troubleTicketSystem.PersonnelID);

            //update the ticket system
            troubleTicketSystem.Update("PersonnelID", toPersonnelID);

            //if they want to stay on the thread
            if (stayOnThread)
            {
                CMM.TroubleTicketSystemEmail troubleTicketSystemEmail = new TroubleTicketSystemEmail();
                troubleTicketSystemEmail.PersonnelID = troubleTicketSystem.PersonnelID;
                troubleTicketSystemEmail.PersonnelTitle = "Original Owner";
                troubleTicketSystemEmail.TroubleTicketSystemID = troubleTicketSystemID;
                troubleTicketSystemEmail.Add();

            }

            //add the transfer log
            CMM.TroubleTicketSystemFollowUp troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
            troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
            troubleTicketSystemFollowUp.FollowUpMessage = "Ownership changed from: " + originalPersonnel.Name;
            troubleTicketSystemFollowUp.AddedBy = originalPersonnel.Name;
            troubleTicketSystemFollowUp.Add();

            //send out the email.
            string ticketID = troubleTicketSystem.GetTicketID();
            CMM.Email email = new Email(Email.CONNECT, 259);
            email.To = originalPersonnel.Email + ";" + newPersonnel.Email;
            email.From = "no-reply@criticalmassmedia.com";
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[FROM_NAME]", originalPersonnel.Name);
            string link = EmailLink(troubleTicketSystem);
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();

            //update last activity
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //retrn
            return CMM.JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString()); ;

        }
        public static string FollowUpAdd(int troubleTicketSystemID, string followUPMessage)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get the trouble ticket and make sure we ahve a valid one
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystem.TroubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3287));
            }

            //maket sure that we have a follow up message entered
            if (string.IsNullOrEmpty(followUPMessage))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3200));
            }

            //get reference to person who entered followup
            int currentUserID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(currentUserID);

            //add the follow up 
            TroubleTicketSystemFollowUp addFollowUp = new TroubleTicketSystemFollowUp();
            addFollowUp.TroubleTicketSystemID = troubleTicketSystemID;
            addFollowUp.FollowUpMessage = followUPMessage;
            addFollowUp.AddedBy = personnel.Name;
            addFollowUp.Add();



            #region
            string ticketID = troubleTicketSystem.GetTicketID();
            string link = EmailLink(troubleTicketSystem);

            //build the email and send it
            CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
            CMM.Email cmmEmail = new Email(Email.CONNECT, 254);
            cmmEmail.To = "no-reply@criticalmassmedia.com";
            cmmEmail.BCC = submitPersonnel.Email;
            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[TICKET_ID]", ticketID);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[TICKET_ID]", ticketID);
            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[FOLLOW_UP_BY]", personnel.Name);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[FOLLOW_UP_DATE_TIME]", Functions.Now());
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[FOLLOW_UP_MESSAGE]", Functions.cmm_text(followUPMessage));
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[LINK]", link);
            cmmEmail.Send();
            #endregion

            //tag last activity
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //return the ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString()); ;

        }
        public static string ClaimTicket(int troubleTicketSystemID)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get reference to the ticket and make sure it's valid
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystem.TroubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3346));
            }

            //get reference to the user that clicked the option and make sure they are valid
            #region
            int currentUserID = Functions.ConnectUserID();
            CMM.Personnel claimedByPersonnel = new Personnel(currentUserID);
            if (claimedByPersonnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3347));
            }
            #endregion

            //update the system to say it's been claimed
            troubleTicketSystem.Update("ClaimedBy", claimedByPersonnel.PersonnelID);

            //Add the log to the follow up/activity log
            #region
            TroubleTicketSystemFollowUp troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
            troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
            troubleTicketSystemFollowUp.FollowUpMessage = "Claimed By: " + claimedByPersonnel.Name;
            troubleTicketSystemFollowUp.AddedBy = claimedByPersonnel.Name;
            troubleTicketSystemFollowUp.Add();
            #endregion


            //build and send the email
            #region
            string ticketID = troubleTicketSystem.GetTicketID();
            string link = EmailLink(troubleTicketSystem);

            //build the email and send it
            CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
            CMM.Email email = new Email(Email.CONNECT, 260);
            email.BCC = submitPersonnel.Email;
            email.To = "no-reply@criticalmassmedia.com";
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", claimedByPersonnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();
            #endregion

            //update the activity date
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //return the ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());

        }
        public static string CloseTicket(int troubleTicketSystemID)
        {
            //get access to the app and the help list
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get the trouble ticket and make sure it's valid
            #region
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3346));
            }
            #endregion

            //get the current user
            int currentUserID = Functions.ConnectUserID();
            CMM.Personnel closedByPersonnel = new Personnel(currentUserID);

            //mark it closed
            troubleTicketSystem.Update("DateClosed", "getdate()");
            troubleTicketSystem.Update("ClosedBy", currentUserID);

            //add the activty to the follow up log
            #region
            TroubleTicketSystemFollowUp addFollowUp = new TroubleTicketSystemFollowUp();
            addFollowUp.TroubleTicketSystemID = troubleTicketSystemID;
            addFollowUp.FollowUpMessage = "Ticket Closed";
            addFollowUp.AddedBy = closedByPersonnel.Name;
            addFollowUp.Add();
            #endregion

            //build the email and send it
            #region
            string ticketID = troubleTicketSystem.GetTicketID();
            string link = EmailLink(troubleTicketSystem);

            CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
            CMM.Email email = new Email(Email.CONNECT, 253);
            email.BCC = submitPersonnel.Email;
            email.To = "no-reply@criticalmassmedia.com";

            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[CLOSED_BY]", closedByPersonnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[DATE_TIME_CLOSED]", Functions.Now());
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();
            #endregion

            //update the activity date
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //return the ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());

        }
        public static string CancelTicket(int troubleTicketSystemID)
        {
            //simple just marke it removed
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            troubleTicketSystem.Update("DateRemoved", "getdate()");
            troubleTicketSystem.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string ReOpenTicket(int troubleTicketSystemID)
        {
            //get access to the app and the help list
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get the trouble ticket and make sure it's valid
            #region
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3346));
            }
            #endregion

            //get the user
            int connectUserID = Functions.ConnectUserID();
            CMM.Personnel personnel = new Personnel(connectUserID);

            //update the record so that the closed date is blank, and take reopened date
            #region
            troubleTicketSystem.Update("DateClosed", "");
            troubleTicketSystem.Update("ClosedBy", 0);
            troubleTicketSystem.Update("DateReOpened", "getdate()");
            #endregion

            //add the activty to the follow up log
            #region
            TroubleTicketSystemFollowUp addFollowUp = new TroubleTicketSystemFollowUp();
            addFollowUp.TroubleTicketSystemID = troubleTicketSystemID;
            addFollowUp.FollowUpMessage = "Ticket Re-Opened";
            addFollowUp.AddedBy = personnel.Name;
            addFollowUp.Add();
            #endregion

            //build and send email
            #region
            CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);

            string ticketID = troubleTicketSystem.GetTicketID();
            string link = EmailLink(troubleTicketSystem);
            CMM.Email email = new Email(Email.CONNECT, 258);
            email.BCC = submitPersonnel.Email;
            email.To = "no-reply@criticalmassmedia.com";

            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();
            #endregion

            //update the activity tracker
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //return the ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystemID.ToString());
        }
        public static string EditTicket(int troubleTicketSystemID)
        {
            //get access to the app and the help list
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get the trouble ticket and make sure it's valid
            #region
            TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);
            if (troubleTicketSystemID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3346));
            }
            #endregion

            //get the user that is editing
            int currentUserID = Functions.ConnectUserID();
            CMM.Personnel editPersonnel = new Personnel(currentUserID);

            //initialize some varaibles
            bool changesMade = false;
            bool subjectChange = false;
            bool issueChange = false;
            bool detailChange = false;
            bool additionalChange = false;

            TroubleTicketSystemFollowUp troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
            CMM.TroubleTicketSystemIssue troubleTicketSystemIssue = new TroubleTicketSystemIssue();
            //check if nned to change subject
            #region
            string troubleTicketSubject = CMM.Functions.FormData("TroubleTicketSubject");
            if (troubleTicketSubject != troubleTicketSystem.TroubleTicketSubject)
            {
                troubleTicketSystem.Update("TroubleTicketSubject", troubleTicketSubject);
                changesMade = true;
                subjectChange = true;

                troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
                troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                troubleTicketSystemFollowUp.FollowUpMessage = "Subject changed from: " + troubleTicketSystem.TroubleTicketSubject;
                troubleTicketSystemFollowUp.AddedBy = editPersonnel.Name;
                troubleTicketSystemFollowUp.Add();
            }
            #endregion;

            //check if nned to change issue
            #region
            int troubleTicketSystemIssueID = CMM.Functions.FormDataNumber("TroubleTicketSystemIssueID");
            if (troubleTicketSystemIssueID != troubleTicketSystem.TroubleTicketSystemIssueID)
            {
                troubleTicketSystem.Update("TroubleTicketSystemIssueID", troubleTicketSystemIssueID);
                changesMade = true;
                issueChange = true;
                troubleTicketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);

                troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
                troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                troubleTicketSystemFollowUp.FollowUpMessage = "Issue changed from: " + troubleTicketSystemIssue.TroubleTicketSystemIssueName;
                troubleTicketSystemFollowUp.AddedBy = editPersonnel.Name;
                troubleTicketSystemFollowUp.Add();
            }
            #endregion;

            //check if nned to change details
            #region
            string theIssue = CMM.Functions.FormData("TheIssue");
            if (theIssue != troubleTicketSystem.TheIssue)
            {
                troubleTicketSystem.Update("theIssue", theIssue);
                changesMade = true;
                detailChange = true;

                troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
                troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                troubleTicketSystemFollowUp.FollowUpMessage = "Issue Details changed from:<br> " + Functions.cmm_text(troubleTicketSystem.TheIssue);
                troubleTicketSystemFollowUp.AddedBy = editPersonnel.Name;
                troubleTicketSystemFollowUp.Add();
            }
            #endregion;

            //check if nned to change additional issues
            #region
            string additionalNotes = CMM.Functions.FormData("AdditionalNotes");
            if (additionalNotes != troubleTicketSystem.AdditionalNotes)
            {
                troubleTicketSystem.Update("AdditionalNotes", additionalNotes);
                changesMade = true;
                additionalChange = true;
                troubleTicketSystemFollowUp = new TroubleTicketSystemFollowUp();
                troubleTicketSystemFollowUp.TroubleTicketSystemID = troubleTicketSystem.TroubleTicketSystemID;
                troubleTicketSystemFollowUp.FollowUpMessage = "Additional Notes changed from:<br " + Functions.cmm_text(troubleTicketSystem.AdditionalNotes);
                troubleTicketSystemFollowUp.AddedBy = editPersonnel.Name;
                troubleTicketSystemFollowUp.Add();
            }
            #endregion;

            //if there were changes mark activfity
            if (changesMade)
            {
                troubleTicketSystem.Update("LastActivityDate", "getdate()");
            }

            //build and send email
            #region
            string ticketID = troubleTicketSystem.GetTicketID();
            string link = EmailLink(troubleTicketSystem);

            CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);

            CMM.Email email = new Email(Email.CONNECT, 261);
            email.BCC = submitPersonnel.Email;
            email.To = "no-reply@criticalmassmedia.com";

            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
            email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSubject);
            email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);

            if (subjectChange)
            {
                string subjectChangeMessage = "<strong>Subject: </strong>:" + troubleTicketSubject + "<br>";
                email.Message = Functions.cmm_replace(email.Message, "[SUBJECT_CHANGE]", subjectChangeMessage);
            }
            else
            {
                email.Message = Functions.cmm_replace(email.Message, "[SUBJECT_CHANGE]", "");
            }

            if (issueChange)
            {
                string issueChangeMessage = "<br><strong>Issue: </strong>:" + troubleTicketSystemIssue.TroubleTicketSystemIssueName + "<br>";
                troubleTicketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystemIssueID);
                email.Message = Functions.cmm_replace(email.Message, "[ISSUE_CHANGE]", issueChangeMessage);
            }
            else
            {
                email.Message = Functions.cmm_replace(email.Message, "[ISSUE_CHANGE]", "");
            }

            if (detailChange)
            {
                string detailChangeMessage = "<br><strong>Details: </strong><br>:" + Functions.cmm_text(theIssue) + "<br>";
                email.Message = Functions.cmm_replace(email.Message, "[DETAILS_CHANGE]", detailChangeMessage);
            }
            else
            {
                email.Message = Functions.cmm_replace(email.Message, "[DETAILS_CHANGE]", "");
            }

            if (additionalChange)
            {
                string additionalChangeMessage = "<br><strong>Additional Information: </strong><br>:" + Functions.cmm_text(additionalNotes) + "<br>";
                email.Message = Functions.cmm_replace(email.Message, "[ADDITIONAL_CHANGE]", additionalChangeMessage);
            }
            else
            {
                email.Message = Functions.cmm_replace(email.Message, "[ADDITIONAL_CHANGE]", "");
            }

            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();
            #endregion

            //return ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());
        }
        /*************************************************************************/


        /*************************************************************************/
        public static TroubleTicketSystem[] ListByAdmin(string searchDate, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-list-by-admin");
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                data.AddParam("@SearchDate", searchDate);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystem[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystem();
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

            if (stationID > 0)
            {
                list = Array.FindAll(list, x => x.CMMStationID == stationID);

            }
            return list;
        }
        public static TroubleTicketSystem[] ListByUser(int personnelID, string searchDate, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-list-by-user");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                data.AddParam("@SearchDate", searchDate);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystem[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystem();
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

            if (stationID > 0)
            {
                list = Array.FindAll(list, x => x.CMMStationID == stationID);

            }
            return list;
        }
        public static Station[] StationListByUser(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.StationListByUser()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-station-list-by-user");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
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
        public static Station[] StationListByAdmin()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.StationListByAdmin()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-station-list-by-admin");
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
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

        /*************************************************************************/
        public static TroubleTicketSystem[] ListNonCompletedTickets(int numDays)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-non-complete");
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                data.AddParam("@NumDays", numDays);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystem[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystem();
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


        public static void SendNonCompletedTicketAlert()
        {
            //get the number of days
            int numDays = Functions.cmm_cint(GlobalSettings.GetValue(322));

            if (numDays <= 0)
            {
                return;

            }
            //get list of tickets
            TroubleTicketSystem[] ticketList = ListNonCompletedTickets(numDays);


            for (int counter = 0; counter < ticketList.Length; counter++)
            {
                TroubleTicketSystem troubleTicketSystem = ticketList[counter];

                string emailList = "";

                Personnel submittedPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
                Personnel claimedPersonnel = new Personnel(troubleTicketSystem.ClaimedBy);

                if (!string.IsNullOrEmpty(submittedPersonnel.Email))
                {
                    emailList += submittedPersonnel.Email;
                }

                if (!string.IsNullOrEmpty(claimedPersonnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += claimedPersonnel.Email;
                }


                //build the email and send it
                #region
                string ticketID = troubleTicketSystem.GetTicketID();
                string link = EmailLink(troubleTicketSystem);

                CMM.Personnel submitPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
                CMM.Email email = new Email(Email.CONNECT, 262);
                email.BCC = emailList;
                email.To = "no-reply@criticalmassmedia.com";

                email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_ID]", ticketID);
                email.Subject = Functions.cmm_replace(email.Subject, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
                email.Message = Functions.cmm_replace(email.Message, "[TICKET_SUBJECT]", troubleTicketSystem.TroubleTicketSubject);
                email.Message = Functions.cmm_replace(email.Message, "[TICKET_ID]", ticketID);
                email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
                email.Message = Functions.cmm_replace(email.Message, "[NUM_DAYS]", numDays);
                email.Send();
                #endregion

            }


        }

        /*************************************************************************/


        /*************************************************************************/
        public static TroubleTicketSystem[] ListOfClosedTicketsByDateRange(string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.ListOfClosedTicketsByDateRange()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-completed-between-dates");
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystem[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystem();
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
        public static void SendWeeklyCompletedTicketsEmail()
        {
            string todaysDate = Functions.Today();
            int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);

            if (dayOfWeek != Globals.DAY_OF_WEEK_SATURDAY)
            {
                return;

            }
            string endDate = Functions.DateAdd(todaysDate, "d", -1);

            string startDate = Functions.DateAdd(todaysDate, "d", -7);
            CMM.Email cmmEmail = null;
            string fullExcelFileName = "";

            //get list of tickets
            TroubleTicketSystem[] ticketList = ListOfClosedTicketsByDateRange(startDate, endDate);

            for (int counter = 0; counter < ticketList.Length; counter++)
            {
                TroubleTicketSystem troubleTicketSystem = ticketList[counter];

                CMM.Station cmmStation = new CMM.Station(troubleTicketSystem.CMMStationID);
                int svppID = 0;
                int evppID = 0;

                string sVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "SVPP", "id");
                string[] svppIDArray = Functions.Split(sVPP, ";");
                if (svppIDArray.Length > 0)
                {
                    svppID = Functions.cmm_cint(svppIDArray[0]);
                }

                string evPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP", "id");
                string[] evppIDArray = Functions.Split(evPP, ";");
                if (evppIDArray.Length > 0)
                {
                    evppID = Functions.cmm_cint(evppIDArray[0]);
                }

                troubleTicketSystem.evppID = evppID;
                troubleTicketSystem.svppID = svppID;


            }

            Personnel[] svppPersonnelList = CMM.Personnel.ListByJobTitle("SVPP");
            for (int personnelCounter = 0; personnelCounter < svppPersonnelList.Length; personnelCounter++)
            {
                Personnel personnel = svppPersonnelList[personnelCounter];

                if (1==2) //(!personnel.ContentManagementSystemOptOutOfWeeklyEmails)
                {
                    TroubleTicketSystem[] filteredTicketList = Array.FindAll(ticketList, x => x.svppID == personnel.PersonnelID);
                    if (filteredTicketList.Length > 0)
                    {
                        fullExcelFileName = Excel.CreateExcel(filteredTicketList, personnel.PersonnelID);

                        if (!string.IsNullOrEmpty(fullExcelFileName))
                        {
                            //build the email and send it
                            #region
                            cmmEmail = new Email(Email.CONNECT, 264);
                            cmmEmail.To = personnel.Email;
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                            cmmEmail.AttachmentLocation = fullExcelFileName;
                            cmmEmail.Send();
                            #endregion
                        }

                    }
                }

            }

            Personnel[] evppPersonnelList = CMM.Personnel.ListByJobTitle("EVPP");
            


            Personnel[] fullWeeklyList = Personnel.CompleteList();
            //fullWeeklyList = Array.FindAll(fullWeeklyList, x => x.ContentManagementSystemReceiveFullWeeklyReport == true);
            for (int personnelCounter = 0; personnelCounter < fullWeeklyList.Length; personnelCounter++)
            {
                Personnel personnel = fullWeeklyList[personnelCounter];


            }

        }
        /*************************************************************************/
        public static string GetDefaultSearchDate(string searchDate)
        {
            if (string.IsNullOrEmpty(searchDate))
            {
                string todaysDate = Functions.Today();
                searchDate = Functions.DateAdd(todaysDate, "d", -60);
            }

            return searchDate;
        }

        /*************************************************************************/
        public static string FeedbackEmail(int personnelID, string feedbackMessage)
        {
            CMM.Personnel personnel = new Personnel(personnelID);

            if (personnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find valid user");
            }

            if (string.IsNullOrEmpty(feedbackMessage))
            {
                return CMM.JSON.jsonWrite(false, "You didn't provide any feedback");
            }

            CMM.Email cmmEmail = new Email(Email.CONNECT, 257);
            cmmEmail.From = personnel.Email;
            cmmEmail.EmailRequestID = 199;
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MESSAGE]", Functions.cmm_text(feedbackMessage));
            cmmEmail.Send();

            return CMM.JSON.jsonWrite(true, "Feedback has been sent");

        }
        /*************************************************************************/
        public class Connect
        {
            /********************************************************************************************/
            //permissions
            /********************************************************************************************/
            #region
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {

                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                return false;

            }

            #endregion

        }

        public class Excel
        {

            public static string CreateExcel(CMM.TroubleTicketSystem[] troubleTicketSystemList, int personellID)
            {
                int rowIndex = 0;
                int columnIndex = 0;
                string fullFilePath = "";

                try
                {
                    //get the download type
                    CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ContentManagementSystem.CriticalMassMediaAppID);

                    //get the initial path
                    fullFilePath = Globals.ClientSaveAsPath();

                    fullFilePath += personellID + "\\";
                    Functions.DirectoryCreate(fullFilePath);

                    //make sure the path is available
                    fullFilePath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(fullFilePath);

                    fullFilePath += "Selector_Sync_Report_" + Functions.DateTimeStamp() + ".xlsx";

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.FreezeHeader();

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "Format");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "market");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Ticket ID", "id");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Date Submitted", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Submitted By", "date");

                    //   columnIndex++;
                    // cmmExcelFile.WriteCellDataHeader(columnIndex, "Date Claimed", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Claimed By", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Priority", "text");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Subject", "subject", 250);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Details", "details", 1000);

                    #endregion


                    /********************************************************************************/
                    /* get the spins based on the  */
                    /********************************************************************************/

                    for (int ticketCounter = 0; ticketCounter < troubleTicketSystemList.Length; ticketCounter++)
                    {
                        CMM.TroubleTicketSystem troubleTicketSystem = troubleTicketSystemList[ticketCounter];
                        CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);
                        CMM.Format cmmFormat = new Format(cmmStation.FormatID);
                        CMM.Market cmmMarket = new Market(cmmStation.MarketID);
                        string ticketID = troubleTicketSystem.GetTicketID();
                        CMM.Personnel submittedPersonnel = new Personnel(troubleTicketSystem.PersonnelID);
                        CMM.Personnel claimedPersonnel = new Personnel(troubleTicketSystem.ClaimedBy);
                        CMM.TroubleTicketSystemPriorityLevel troubleTicketSystemPriorityLevel = new TroubleTicketSystemPriorityLevel(troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
                        CMM.TroubleTicketSystemIssue troubleTicketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);

                        rowIndex++;
                        columnIndex = -1;

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                        //format
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                        //market
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "market");

                        //ticketID
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, ticketID, "ticketid");

                        //date submitted
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(troubleTicketSystem.DateAdded), "date");

                        //submitted by
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, submittedPersonnel.Name, "name");

                        //claimed by
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, claimedPersonnel.Name, "name");

                        //priority
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, troubleTicketSystemPriorityLevel.TroubleTicketSystemPriorityLevelName, "name");

                        //subject
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, troubleTicketSystem.TroubleTicketSubject, "name");

                        //issue
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, troubleTicketSystemIssue.TroubleTicketSystemIssueName, "name");

                        //details
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, troubleTicketSystem.AdditionalNotes, "name");
                    }

                    //save the file
                    cmmExcelFile.Save();
                }

                catch
                {
                    fullFilePath = "";
                    return fullFilePath;

                }
                return fullFilePath;

            }
        }
    }

}
