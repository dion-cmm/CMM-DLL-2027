using CMM.TallyService;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class SelectorSync
    {
        /*************************************************************************/
        /* Changed From GSelectorTicketSystem to SelectorSync - 7.11.25 */
        /*  Table Names, and Procedures didn't change name */
        /*************************************************************************/

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 219;
        /*************************************************************************/

        /*************************************************************************/
        public const int SELECTOR_SYNC_TICKET_TYPE_SINGLE_STATION = 1;
        public const int SELECTOR_SYNC_TICKET_TYPE_MULTIPLE_STATION = 2;
        public const int SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION = 3;
        /*************************************************************************/

        public SelectorSync() { }

        public static string TicketTypeName(int selectorSyncTicketTypeID)
        {
            string ticketTypeName = "";

            switch (selectorSyncTicketTypeID)
            {
                case SELECTOR_SYNC_TICKET_TYPE_SINGLE_STATION:
                    ticketTypeName = "Single Station";
                    break;
                case SELECTOR_SYNC_TICKET_TYPE_MULTIPLE_STATION:
                    ticketTypeName = "Multiple Station (Seperate Ticket for Each Station)";
                    break;
                case SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION:
                    ticketTypeName = "Combo Station (One Ticket)";
                    break;
            }

            return ticketTypeName;
        }
        public static string GetLink(TroubleTicketSystem troubleTicketSystem)
        {

            string link = Functions.WebsiteConnect() + "/selector-sync/selector-sync-index.aspx?ssid=" + troubleTicketSystem.GetTicketHashCode();
            return link;

        }
        public static string EmailLink(TroubleTicketSystem troubleTicketSystem)
        {

            string link = Functions.WebsiteConnect() + "/selector-sync/ss.aspx?ssid=" + troubleTicketSystem.GetTicketHashCode();
            return link;

        }
        public static bool ValidPermissionsForTicket(TroubleTicketSystem troubleTicketSystem, int personnelID)
        {
            CMM.Personnel personnel = new Personnel(personnelID);

            if (personnel.PersonnelID == 0)
            {
                return false;
            }

            if (personnel.GSelectorTicketSystemAdminAccess)
            {
                return true;
            }

            if (personnel.PersonnelID == troubleTicketSystem.PersonnelID)
            {
                return true;


            }

            CMM.TroubleTicketSystemUserList[] permissionList = troubleTicketSystem.GetUserList(); ;

            for (int counter = 0; counter < permissionList.Length; counter++)
            {
                CMM.TroubleTicketSystemUserList permission = permissionList[counter];
                if (permission.Personnel.PersonnelID == personnelID)
                {
                    return true;

                }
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
        public static TroubleTicketSystem AddInitial(TroubleTicketSystem troubleTicketSystem)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            troubleTicketSystem.AddInitial();
            troubleTicketSystem.Update("TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
            troubleTicketSystem.Update("TemporaryTicket", true);

            return troubleTicketSystem;

        }

        public static string InitialSubmit(TroubleTicketSystem troubleTicketSystem)
        {
            switch (troubleTicketSystem.SelectorSyncTicketTypeID)
            {
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_SINGLE_STATION:
                    if (troubleTicketSystem.CMMStationID == 0)
                    {
                        return JSON.jsonWrite(false, "Please Select a Station");
                    }
                    else
                    {
                        troubleTicketSystem.Update("CMMStationID", troubleTicketSystem.CMMStationID);
                        troubleTicketSystem.Update("SelectorSyncTicketTypeID", troubleTicketSystem.SelectorSyncTicketTypeID);
                        troubleTicketSystem.Update("TemporaryTicket", false);
                        return JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());
                    }
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION:
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_MULTIPLE_STATION:
                    CMM.TroubleTicketSystemStation[] stationList = CMM.TroubleTicketSystemStation.List(troubleTicketSystem.TroubleTicketSystemID);
                    if (stationList.Length==0)
                    {
                        return JSON.jsonWrite(false, "Please Select at least one station");
                    }
                    else
                    {
                        troubleTicketSystem.Update("SelectorSyncTicketTypeID", troubleTicketSystem.SelectorSyncTicketTypeID);
                        return JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());
                    }                   
            }
            return JSON.jsonWrite(false, "There was a problem");


        }
       
        public static string Submit(CMM.TroubleTicketSystem troubleTicketSystem)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();
            CMM.TroubleTicketSystemStation[] stationList = CMM.TroubleTicketSystemStation.List(troubleTicketSystem.TroubleTicketSystemID);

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

            //12.2.25
            if (troubleTicketSystem.QueueTicket)
            {
                string queueDate = Functions.cmm_date(troubleTicketSystem.QueueDate);
                if (string.IsNullOrEmpty(queueDate))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4521));
                }
            }

            if (troubleTicketSystem.SelectorSyncTicketTypeID == CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_MULTIPLE_STATION)
            {
                if (stationList.Length == 0)
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4530));
                }
            }

            if (troubleTicketSystem.SelectorSyncTicketTypeID == CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION)
            {
                if (stationList.Length == 0)
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4530));
                }

                if (string.IsNullOrEmpty(troubleTicketSystem.SelectorSyncComboName))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4533));
                }
            }
            #endregion

            switch (troubleTicketSystem.SelectorSyncTicketTypeID)
            {
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_SINGLE_STATION:
                    #region
                    troubleTicketSystem.Update("TroubleTicketSystemIssueID", troubleTicketSystem.TroubleTicketSystemIssueID);
                    troubleTicketSystem.Update("TroubleTicketSystemPriorityLevelID", troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
                    troubleTicketSystem.Update("TheIssue", troubleTicketSystem.TheIssue);
                    troubleTicketSystem.Update("TroubleTicketSubject", troubleTicketSystem.TroubleTicketSubject);
                    troubleTicketSystem.Update("TargetDate", troubleTicketSystem.TargetDate);
                    troubleTicketSystem.Update("QueueTicket", troubleTicketSystem.QueueTicket);
                    troubleTicketSystem.Update("QueueDate", troubleTicketSystem.QueueDate);
                    if (!string.IsNullOrEmpty(troubleTicketSystem.AdditionalNotes))
                    {
                        troubleTicketSystem.Update("AdditionalNotes", troubleTicketSystem.AdditionalNotes);
                    }

                    if (!troubleTicketSystem.QueueTicket)
                    {
                        SendEmail(troubleTicketSystem.TroubleTicketSystemID);
                    }
                    else
                    {
                        SendQueuedEmail(troubleTicketSystem.TroubleTicketSystemID);
                    }

                    return JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());
                    #endregion
                   
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_MULTIPLE_STATION:
                    #region
                    int firstTicketID = 0;
                    CMM.TroubleTicketSystemEmail[] emailList = CMM.TroubleTicketSystemEmail.List(troubleTicketSystem.TroubleTicketSystemID);
                    CMM.TroubleTicketSystemAttachment[] attachmentList = CMM.TroubleTicketSystemAttachment.List(troubleTicketSystem.TroubleTicketSystemID);

                    for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                    {
                        CMM.TroubleTicketSystemStation ticketStation = stationList[stationCounter];

                        CMM.TroubleTicketSystem addSelectorSync = new CMM.TroubleTicketSystem();
                        addSelectorSync.CMMStationID = ticketStation.CMMStationID;
                        addSelectorSync.PersonnelID = troubleTicketSystem.PersonnelID;
                        addSelectorSync = CMM.SelectorSync.AddInitial(addSelectorSync);
                        addSelectorSync.Update("TemporaryTicket", false);
                        addSelectorSync.Update("SelectorSyncTicketTypeID", CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_SINGLE_STATION); ;

                        //now - update all the other settings
                        addSelectorSync.Update("TroubleTicketSystemIssueID", troubleTicketSystem.TroubleTicketSystemIssueID);
                        addSelectorSync.Update("TroubleTicketSystemPriorityLevelID", troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
                        addSelectorSync.Update("TheIssue", troubleTicketSystem.TheIssue);
                        addSelectorSync.Update("TroubleTicketSubject", troubleTicketSystem.TroubleTicketSubject);
                        addSelectorSync.Update("TargetDate", troubleTicketSystem.TargetDate);
                        addSelectorSync.Update("QueueTicket", troubleTicketSystem.QueueTicket);
                        addSelectorSync.Update("QueueDate", troubleTicketSystem.QueueDate);
                        if (!string.IsNullOrEmpty(addSelectorSync.AdditionalNotes))
                        {
                            addSelectorSync.Update("AdditionalNotes", troubleTicketSystem.AdditionalNotes);
                        }

                        if (!addSelectorSync.QueueTicket)
                        {
                            SendEmail(addSelectorSync.TroubleTicketSystemID);
                        }
                        else
                        {
                            SendQueuedEmail(addSelectorSync.TroubleTicketSystemID);
                        }

                        if (firstTicketID == 0)
                        {
                            firstTicketID = addSelectorSync.TroubleTicketSystemID;
                        }

                        //copy over email list
                        for (int emailCounter = 0; emailCounter < emailList.Length; emailCounter++)
                        {
                            CMM.TroubleTicketSystemEmail ticketEmail = emailList[emailCounter];

                            CMM.SelectorSync.AddNewUser(addSelectorSync.TroubleTicketSystemID, ticketEmail.PersonnelID);

                        }

                        //copy over attachment list
                        for (int attachementCounter = 0; attachementCounter < attachmentList.Length; attachementCounter++)
                        {
                            CMM.TroubleTicketSystemAttachment ticketAttachment = attachmentList[attachementCounter];

                            CopyAttachment(ticketAttachment.TroubleTicketSystemAttachmentID, addSelectorSync.TroubleTicketSystemID);

                        }
                    }

                    //after doing all of them, we want to remove the original one, because it's not longer needed
                    troubleTicketSystem.Update("DateRemoved", "getdate()");
                    troubleTicketSystem.Update("RemovedBy", "Multi Station Add");

                    return JSON.jsonWrite(true, firstTicketID.ToString());

                    #endregion
                case CMM.SelectorSync.SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION:
                    #region
                    troubleTicketSystem.Update("TroubleTicketSystemIssueID", troubleTicketSystem.TroubleTicketSystemIssueID);
                    troubleTicketSystem.Update("TroubleTicketSystemPriorityLevelID", troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
                    troubleTicketSystem.Update("TheIssue", troubleTicketSystem.TheIssue);
                    troubleTicketSystem.Update("TroubleTicketSubject", troubleTicketSystem.TroubleTicketSubject);
                    troubleTicketSystem.Update("TargetDate", troubleTicketSystem.TargetDate);
                    troubleTicketSystem.Update("QueueTicket", troubleTicketSystem.QueueTicket);
                    troubleTicketSystem.Update("QueueDate", troubleTicketSystem.QueueDate);
                    troubleTicketSystem.Update("SelectorSyncComboName", troubleTicketSystem.SelectorSyncComboName);
                    if (!string.IsNullOrEmpty(troubleTicketSystem.AdditionalNotes))
                    {
                        troubleTicketSystem.Update("AdditionalNotes", troubleTicketSystem.AdditionalNotes);
                    }

                    if (!troubleTicketSystem.QueueTicket)
                    {
                        SendEmail(troubleTicketSystem.TroubleTicketSystemID);
                    }
                    else
                    {
                        SendQueuedEmail(troubleTicketSystem.TroubleTicketSystemID);
                    }



                    return JSON.jsonWrite(true, troubleTicketSystem.TroubleTicketSystemID.ToString());
                    #endregion
            }

            return JSON.jsonWrite(false, "There was a problem");

        }

        /***************************************************************************************/
        /*  EMAIL OPTIONS */
        /***************************************************************************************/
        public static TroubleTicketSystem[] GetQueuedEmailList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.GetQueuedEmailList()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-queued-email-list");
                data.AddParam("@TroubleTicketSystemTypeID", TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);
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
        public static void SendQueuedEmails()
        {
            //this will run from API every morning at 5a
            TroubleTicketSystem[] troubleTicketList = GetQueuedEmailList();

            for (int counter = 0; counter <  troubleTicketList.Length; counter++)
            {
                CMM.TroubleTicketSystem troubleTicketSystem = troubleTicketList[counter];
                SendEmail(troubleTicketSystem.TroubleTicketSystemID);
            }
        }
        public static void SendEmail(int troubleTicketSystemID)
        {
            //load it up
            CMM.TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);

            //get the station, so we can get job  titles
            CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);

            //based on the type, add emails
            CMM.TroubleTicketSystemIssue ticketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);
            CMM.TroubleTicketSystemEmail troubleTicketSystemEmail = new CMM.TroubleTicketSystemEmail();


            CMM.TroubleTicketSystemAttachment[] attachmentList = CMM.TroubleTicketSystemAttachment.List(troubleTicketSystem.TroubleTicketSystemID);
            CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);
            CMM.Market cmmMarket = new CMM.Market(cmmStation.MarketID);
            CMM.Personnel submittedBy = new Personnel(troubleTicketSystem.PersonnelID);

            CMM.IHeartMediaProgrammingType programmingType = new IHeartMediaProgrammingType(cmmStation.IHeartProgrammingTypeID);
            CMM.TroubleTicketSystemPriorityLevel priorityLevel = new TroubleTicketSystemPriorityLevel(troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
            CMM.TroubleTicketSystemIssue generalIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);

            string ticketID = troubleTicketSystem.GetTicketID();

            CMM.Email email = new Email(Email.CONNECT, 252);
            email.To = "no-reply@criticalmassmedia.com";
            email.CC = submittedBy.Email; ///add 7.18.25 - per marc/eric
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
            email.Message = Functions.cmm_replace(email.Message, "[TARGET_DATE]", Functions.cmm_date(troubleTicketSystem.TargetDate));
            email.CriticalMassMediaAppID = CMM.SelectorSync.CriticalMassMediaAppID;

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
            troubleTicketSystem.Update("TroubleTicketEmailSent", "getdate()");
        }
        public static void SendQueuedEmail(int troubleTicketSystemID)
        {
            //load it up
            CMM.TroubleTicketSystem troubleTicketSystem = new TroubleTicketSystem(troubleTicketSystemID);

            //get the station, so we can get job  titles
            CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);

            //based on the type, add emails
            CMM.TroubleTicketSystemIssue ticketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);
            CMM.TroubleTicketSystemEmail troubleTicketSystemEmail = new CMM.TroubleTicketSystemEmail();

            CMM.TroubleTicketSystemAttachment[] attachmentList = CMM.TroubleTicketSystemAttachment.List(troubleTicketSystem.TroubleTicketSystemID);
            CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);
            CMM.Market cmmMarket = new CMM.Market(cmmStation.MarketID);
            CMM.Personnel submittedBy = new Personnel(troubleTicketSystem.PersonnelID);

            CMM.IHeartMediaProgrammingType programmingType = new IHeartMediaProgrammingType(cmmStation.IHeartProgrammingTypeID);
            CMM.TroubleTicketSystemPriorityLevel priorityLevel = new TroubleTicketSystemPriorityLevel(troubleTicketSystem.TroubleTicketSystemPriorityLevelID);
            CMM.TroubleTicketSystemIssue generalIssue = new TroubleTicketSystemIssue(troubleTicketSystem.TroubleTicketSystemIssueID);

            string ticketID = troubleTicketSystem.GetTicketID();

            CMM.Email email = new Email(Email.CONNECT, 352);
            email.To = submittedBy.Email;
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
            email.Message = Functions.cmm_replace(email.Message, "[TARGET_DATE]", Functions.cmm_date(troubleTicketSystem.TargetDate));
            email.Message = Functions.cmm_replace(email.Message, "[TRIGGER_DATE]", Functions.cmm_date(troubleTicketSystem.QueueDate));
            email.CriticalMassMediaAppID = CMM.SelectorSync.CriticalMassMediaAppID;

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
        public static string AddAttachment(int troubleTicketSystemID)
        {
            int iUploadedCnt = 0;
            string uploadPath = GlobalSettings.GetValue(424);
            Functions.DirectoryCreate(uploadPath);

            string folderPath = troubleTicketSystemID + "\\";
            uploadPath += folderPath;
            Functions.DirectoryCreate(uploadPath);

            
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    fileName = Functions.CleanFileNameForDownload(fileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(uploadPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(uploadPath + fileName);
                        iUploadedCnt = iUploadedCnt + 1;

                        CMM.TroubleTicketSystemAttachment attachment = new TroubleTicketSystemAttachment();
                        attachment.TroubleTicketSystemID = troubleTicketSystemID;
                        attachment.FileName = fileName;
                        attachment.Add();



                        string fildDownloadPath = folderPath + fileName;
                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("CriticalMassMediaAppID", CMM.SelectorSync.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", fildDownloadPath);
                        attachment.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);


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


            return JSON.jsonWrite(true, troubleTicketSystemID.ToString());

        }

        public static void CopyAttachment(int troubleTicketSystemAttachmentID, int newTroubleTicketSystemID)
        {
            CMM.TroubleTicketSystemAttachment troubleTicketSystemAttachment = new TroubleTicketSystemAttachment(troubleTicketSystemAttachmentID);

            //get the original path
            string originalFilePath = troubleTicketSystemAttachment.FullFilePath();

            //make sure the file exists
            if (!Functions.FileExists(originalFilePath)) 
            {
                return;
            }

            //get refrence to the file
            FileInfo fileInfo = new FileInfo(originalFilePath);

            //build the new folder path
            string folderPath = GlobalSettings.GetValue(424);
            Functions.DirectoryCreate(folderPath);
            folderPath += newTroubleTicketSystemID + "\\";
            Functions.DirectoryCreate(folderPath);

            //copy file to new folder
            string copyFullFilePath = folderPath + fileInfo.Name;
            Functions.FileCopy(originalFilePath, copyFullFilePath, false);

            //add to the attchmanet
            CMM.TroubleTicketSystemAttachment attachment = new TroubleTicketSystemAttachment();
            attachment.TroubleTicketSystemID = newTroubleTicketSystemID;
            attachment.FileName = fileInfo.Name;
            attachment.Add();


            string fildDownloadPath = newTroubleTicketSystemID + "\\" + fileInfo.Name;
            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.SelectorSync.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fildDownloadPath);
            attachment.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);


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
            email.CriticalMassMediaAppID = SelectorSync.CriticalMassMediaAppID;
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
            troubleTicketSystem.Update("DateClosed","");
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

            //update the activity tracker
            troubleTicketSystem.Update("LastActivityDate", "getdate()");

            //return the ID
            return CMM.JSON.jsonWrite(true, troubleTicketSystemID.ToString()) ;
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

        public static TroubleTicketSystem[] GetListSinceDate(int troubleTicketSystemTypeID, string searchDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystem[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystem.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-list-by-date");
                data.AddParam("@TroubleTicketSystemTypeID", troubleTicketSystemTypeID);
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

            return list;
        }
        public static TroubleTicketSystem[] ListByUser(int personnelID, string searchDate)
        {
            //
            CMM.Personnel.PersonnelJobs[] personnelJobList = CMM.Personnel.PersonnelJobs.JobListByPersonnel(personnelID);

            //get a list of the issues
            CMM.TroubleTicketSystemIssue[] ticketSystemIssueList = CMM.TroubleTicketSystemIssue.List(CMM.TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC);

            //get a list of all the Trouble Tickets since date
            TroubleTicketSystem[] troubleTicketSystemList = GetListSinceDate(CMM.TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC, searchDate);


            for (int counter = 0; counter < troubleTicketSystemList.Length; counter++)
            {
                CMM.TroubleTicketSystem troubleTicketSystem = troubleTicketSystemList[counter];
                troubleTicketSystem.ValidRecord = false;

                CMM.TroubleTicketSystemIssue systemIssue = CMM.TroubleTicketSystemIssue.Find(ticketSystemIssueList, troubleTicketSystem.TroubleTicketSystemIssueID);

                //if they are the owner
                if (troubleTicketSystem.PersonnelID == personnelID)
                {
                    troubleTicketSystem.ValidRecord = true;
                }

                //if they are the one that claimed it
                if (troubleTicketSystem.ClaimedBy == personnelID)
                {
                    troubleTicketSystem.ValidRecord = true;
                }

                if (!troubleTicketSystem.ValidRecord)
                {
                    CMM.Station cmmStation = new Station(troubleTicketSystem.CMMStationID);
                    
                    for (int jobTitleCounter = 0; jobTitleCounter < personnelJobList.Length; jobTitleCounter++)
                    {
                        CMM.Personnel.PersonnelJobs personnelJob = personnelJobList[jobTitleCounter];

                        if (personnelJob.StationID == troubleTicketSystem.CMMStationID)
                        {
                            if (personnelJob.JobTitleID == Personnel.PersonnelJobs.JOB_TITLE_LOG_SCHEDULER)
                            {
                                if (systemIssue.IncludeScheduler)
                                {
                                    troubleTicketSystem.ValidRecord = true;
                                }
                            }

                            if (personnelJob.JobTitleID == Personnel.PersonnelJobs.JOB_TITLE_PROGRAM_DIRECTOR)
                            {
                                if (systemIssue.IncludeProgramDirector)
                                {
                                    troubleTicketSystem.ValidRecord = true;
                                }
                            }

                            if (personnelJob.JobTitleID == Personnel.PersonnelJobs.JOB_TITLE_BUILDER)
                            {
                                if (systemIssue.IncludeBuilder)
                                {
                                    troubleTicketSystem.ValidRecord = true;
                                }
                            }
                        }

                        //if it's still not validated, let's check SVPP and EVPP
                        if ((!troubleTicketSystem.ValidRecord) && (personnelJob.MarketID > 0))
                        {

                            if (personnelJob.MarketID == cmmStation.MarketID)
                            {
                                if (personnelJob.JobTitleID == Personnel.PersonnelJobs.JOB_TITLE_EVPP)
                                {
                                    troubleTicketSystem.ValidRecord = true;

                                }

                                if (personnelJob.JobTitleID == Personnel.PersonnelJobs.JOB_TITLE_SVPP)
                                {
                                    troubleTicketSystem.ValidRecord = true;

                                }
                            }
                        }

                    }
                }

                //if it's still not validated, then let's check the email thread
                if (!troubleTicketSystem.ValidRecord)
                {
                    CMM.TroubleTicketSystemEmail[] ticketEmailList = CMM.TroubleTicketSystemEmail.List(troubleTicketSystem.TroubleTicketSystemID);

                    for (int emailCounter = 0; emailCounter < ticketEmailList.Length; emailCounter++)
                    {
                        CMM.TroubleTicketSystemEmail ticketEmail = ticketEmailList[emailCounter];
                        if (ticketEmail.PersonnelID == personnelID)
                        {
                            troubleTicketSystem.ValidRecord = true;
                        }
                    }
                }

                //12.2.25 - if it's queued, then make sure that the email has been sent
                //if it hasn't then only the submitter can show it
                if ((troubleTicketSystem.QueueTicket) && (troubleTicketSystem.ValidRecord))
                {
                    //if the email hasn't been sent then it's not valid, except for the person
                    //who submittted it
                    if (string.IsNullOrEmpty(troubleTicketSystem.TroubleTicketEmailSent))
                    {
                        troubleTicketSystem.ValidRecord = false;

                        if (troubleTicketSystem.PersonnelID == personnelID)
                        {
                            troubleTicketSystem.ValidRecord = true;

                        }
                    }
                }
            }

            //filter out the good records
            troubleTicketSystemList = Array.FindAll(troubleTicketSystemList, x => x.ValidRecord);

            //
            return troubleTicketSystemList;
        }
        public static TroubleTicketSystem[] DION_DELETE_ListByUser(int personnelID, string searchDate, int stationID)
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
            //get list of tickets (from the last time an email was sent out)
            TroubleTicketSystem[] ticketList = ListNonCompletedTickets(numDays);
            string todaysDate = Functions.Today();

            for (int counter = 0; counter < ticketList.Length; counter++)
            {
                TroubleTicketSystem troubleTicketSystem = ticketList[counter];
                string emailList = "";

                //get the number of days active
                int activeDays = Functions.cmm_dateDiff(todaysDate, Functions.cmm_date(troubleTicketSystem.DateAdded), "d");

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
                email.Message = Functions.cmm_replace(email.Message, "[DATE_ADDED]", Functions.cmm_date(troubleTicketSystem.DateAdded));
                email.Message = Functions.cmm_replace(email.Message, "[NUM_DAYS]", activeDays);
                email.CriticalMassMediaAppID = SelectorSync.CriticalMassMediaAppID;

                email.Send();
                #endregion

                //7.11.25 - Update last time email sent
                troubleTicketSystem.Update("LastNotCompleteEmail", "getdate()");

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

                if (!personnel.GSelectorTicketSystemOptOutOfWeeklyEmails)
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
            for (int personnelCounter = 0; personnelCounter < evppPersonnelList.Length; personnelCounter++)
            {
                Personnel personnel = evppPersonnelList[personnelCounter];

                if (!personnel.GSelectorTicketSystemOptOutOfWeeklyEmails)
                {
                    TroubleTicketSystem[] filteredTicketList = Array.FindAll(ticketList, x => x.evppID == personnel.PersonnelID);

                    if (filteredTicketList.Length > 0)
                    {
                        fullExcelFileName = Excel.CreateExcel(filteredTicketList, personnel.PersonnelID);

                        if (!string.IsNullOrEmpty(fullExcelFileName))
                        {
                            #region
                            cmmEmail = new Email(Email.CONNECT, 264);
                            cmmEmail.To = personnel.Email;
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                            cmmEmail.AttachmentLocation = fullExcelFileName;
                            cmmEmail.CriticalMassMediaAppID = SelectorSync.CriticalMassMediaAppID;
                            cmmEmail.Send();
                            #endregion
                        }

                    }
                }

            }


            Personnel[] fullWeeklyList = Personnel.CompleteList();
            fullWeeklyList = Array.FindAll(fullWeeklyList, x => x.GSelectorTicketSystemReceiveFullWeeklyReport == true);
            for (int personnelCounter = 0; personnelCounter < fullWeeklyList.Length; personnelCounter++)
            {
                Personnel personnel = fullWeeklyList[personnelCounter];

                if (!personnel.GSelectorTicketSystemOptOutOfWeeklyEmails)
                {

                    if (ticketList.Length > 0)
                    {
                        fullExcelFileName = Excel.CreateExcel(ticketList, personnel.PersonnelID);

                        if (!string.IsNullOrEmpty(fullExcelFileName))
                        {
                            #region
                            cmmEmail = new Email(Email.CONNECT, 264);
                            cmmEmail.To = personnel.Email;
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[START_DATE]", Functions.cmm_date(startDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[END_DATE]", Functions.cmm_date(endDate));
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                            cmmEmail.AttachmentLocation = fullExcelFileName;
                            cmmEmail.CriticalMassMediaAppID = SelectorSync.CriticalMassMediaAppID;

                            cmmEmail.Send();
                            #endregion
                        }
                    }
                }

            }

        }
        /*************************************************************************/
        public static string GetDefaultSearchDate(string searchDate)
        {
            if (string.IsNullOrEmpty(searchDate))
            {
                string todaysDate = Functions.Today();
                searchDate = Functions.DateAdd(todaysDate, "d", - 60);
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
            cmmEmail.CriticalMassMediaAppID = SelectorSync.CriticalMassMediaAppID;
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

                if (personnel.GSelectorTicketSystemAdminAccess)
                {
                    return true;
                }


                if ((personnel.GSelectorTicketSystemAllAccess) || (personnel.GSelectorTicketSystemAccess))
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
                    CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SelectorSync.CriticalMassMediaAppID);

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
