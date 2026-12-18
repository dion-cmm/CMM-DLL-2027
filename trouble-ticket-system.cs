using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TroubleTicketSystem
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 219;
        /*************************************************************************/

        /*************************************************************************/
        public const int TROUBLE_TICKET_TYPE_SELECTOR_SYNC = 1;
        /*************************************************************************/

        private int MasterTableID = 574;

        public int TroubleTicketSystemID = 0;
        public int TroubleTicketSystemTypeID = 0;
        public int CMMStationID = 0;
        public int PersonnelID = 0;
        public int CMMFormatID = 0;
        public int IHeartProgrammingTypeID = 0;
        public int TroubleTicketSystemPriorityLevelID = 0;
        public int TroubleTicketSystemIssueID = 0;
        public string TheIssue = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public string DateClosed = "";
        public string DateReOpened = "";
        public string TroubleTicketSubject = "";
        public string AdditionalNotes = "";
        public string LastActivityDate = "";
        public bool RequestForClose = false;
        public int ClaimedBy = 0;
        public string TargetDate = "";
        public string LastNotCompleteEmail = ""; //by default this will also be the date added
        public string SharedLink = ""; //7.18.25 - per Eric R
        public string TroubleTicketEmailSent = ""; //12.2.25

        public string QueueDate = ""; //12.2.25
        public bool QueueTicket = false;//12.2.25
        public int SelectorSyncTicketTypeID = 0; //12.2.25
        public string SelectorSyncComboName = ""; //12.6.25
        public bool TemporaryTicket = false;    //12.2.25 - This is used for the initial process

        //dion_delete_    public string FollowUpLog = "";
        public int ClosedBy = 0;
        //dion_delete_  public int TicketSubmittedToID = 0;



        //used for reports
        public int svppID = 0;
        public int evppID = 0;


        public bool ValidRecord = false;

        public TroubleTicketSystem() { }
        public TroubleTicketSystem(int troubleTicketSystem)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystem(int)";

            try
            {
                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-information");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystem);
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
                log.AddNote("TroubleTicketSystemID", troubleTicketSystem);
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
            string localFunction = "TroubleTicketSystem.LoadRecord(" + function + ")";

            try
            {
                this.TroubleTicketSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemID", localFunction));
                this.TroubleTicketSystemTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemTypeID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID", localFunction));
                this.IHeartProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeID", localFunction));
                this.TroubleTicketSystemPriorityLevelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemPriorityLevelID", localFunction));
                this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID", localFunction));
                this.TroubleTicketSystemIssueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemIssueID", localFunction));
                this.TheIssue = DatabaseConnect.DataRowField(row, "TheIssue", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.LastNotCompleteEmail = DatabaseConnect.DataRowField(row, "LastNotCompleteEmail", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.DateClosed = DatabaseConnect.DataRowField(row, "DateClosed", localFunction);
                this.DateReOpened = DatabaseConnect.DataRowField(row, "DateReOpened", localFunction);
                this.ClosedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ClosedBy", localFunction));
                this.ClaimedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ClaimedBy", localFunction));
                this.TroubleTicketSubject = DatabaseConnect.DataRowField(row, "TroubleTicketSubject", localFunction);
                this.AdditionalNotes = DatabaseConnect.DataRowField(row, "AdditionalNotes", localFunction);
                this.LastActivityDate = DatabaseConnect.DataRowField(row, "LastActivityDate", localFunction);
                this.TargetDate = DatabaseConnect.DataRowField(row, "TargetDate", localFunction);
                this.RequestForClose = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RequestForClose", localFunction));
                this.SharedLink = DatabaseConnect.DataRowField(row, "SharedLink", localFunction);
                this.QueueDate = DatabaseConnect.DataRowField(row, "QueueDate", localFunction);
                this.QueueTicket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QueueTicket", localFunction));
                this.TroubleTicketEmailSent = DatabaseConnect.DataRowField(row, "TroubleTicketEmailSent", localFunction);
                this.SelectorSyncTicketTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SelectorSyncTicketTypeID", localFunction));
                this.TemporaryTicket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemporaryTicket", localFunction));
                this.SelectorSyncComboName = DatabaseConnect.DataRowField(row, "SelectorSyncComboName" +
                    "", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static TroubleTicketSystem[] List(int troubleTicketSystemTypeID)
        {
            TroubleTicketSystem[] list = new TroubleTicketSystem[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystem.List()";

            int counter = 0;
            try
            {
                data.StoredProcedure = "TroubleTicketSystem_Process";
                data.AddParam("@Type", "trouble-ticket-system-list");
                data.AddParam("@TroubleTicketSystemTypeID", troubleTicketSystemTypeID);                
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
                data.Dispose();
            }


            return list;
        }
        public string GetTicketID()
        { 
            string ticketID = "";       
            switch (this.TroubleTicketSystemTypeID)
            {
                case TroubleTicketSystem.TROUBLE_TICKET_TYPE_SELECTOR_SYNC:
                    ticketID = "SS";
                    break;
            }
            ticketID += Functions.cmm_leadingZeros(this.TroubleTicketSystemID,4);
            return ticketID;
        }

        public bool IsClosed()
        {
            if (!string.IsNullOrEmpty(this.DateClosed))
            {
                return true;
            }

            return false;
        }
        public string GetTicketHashCode()
        {
            string hashTicketID = Hashcode.EncodeValue(this.TroubleTicketSystemID);
            return hashTicketID;
        }
        public static int  UnHashTicketCode(string hashCode)
        {
            long ticketID = 0;

            if (!string.IsNullOrEmpty(hashCode))
            {
                ticketID = Hashcode.DecodeValue(hashCode);
            }

            return Functions.cmm_cint(ticketID);
        }
        public string GetEmailList()
        {

            //SubmittedBy
            CMM.Personnel personnel = new Personnel(this.PersonnelID);
            string emailTo = personnel.Email;

            CMM.TroubleTicketSystemEmail[] emailList = CMM.TroubleTicketSystemEmail.List(this.TroubleTicketSystemID);
            for (int emailCounter = 0; emailCounter  < emailList.Length; emailCounter++)
            {
                CMM.TroubleTicketSystemEmail ticketEmail = emailList[emailCounter];
                personnel = new Personnel(ticketEmail.PersonnelID);

                if (personnel.PersonnelID > 0)
                {
                    if (!string.IsNullOrEmpty(emailTo))
                    {
                        emailTo += ";";

                    }
                    emailTo += personnel.Email;
                }
            }

            //now get the other users based on Job Titles for the issue
            TroubleTicketSystemUserList[] jobTitleUserList = this.GetUserList();

            for (int counter = 0; counter < jobTitleUserList.Length; counter++)
            {
                TroubleTicketSystemUserList userRecord = jobTitleUserList[counter];

                if (!string.IsNullOrEmpty(emailTo))
                {
                    emailTo += ";";

                }
                emailTo += userRecord.Personnel.Email;
            }


            emailTo = Functions.RemoveDuplicatesSemiColon(emailTo);

            return emailTo;
        }

      
        public TroubleTicketSystemUserList[] GetUserList()
        {
            //get the station
            CMM.Station cmmStation = new Station(this.CMMStationID);
            CMM.TroubleTicketSystemIssue ticketSystemIssue = new TroubleTicketSystemIssue(this.TroubleTicketSystemIssueID);

            TroubleTicketSystemUserList[] masterJobTitlePermissionList = new TroubleTicketSystemUserList[100];
            int recordCounter = -1;
            //initiallize somes record
            for (int counter = 0; counter < masterJobTitlePermissionList.Length; counter++)
            {
                masterJobTitlePermissionList[counter] = new TroubleTicketSystemUserList();
                masterJobTitlePermissionList[counter].ValidRecord = false;
                masterJobTitlePermissionList[counter].Personnel = new Personnel();
            }

            switch (this.SelectorSyncTicketTypeID)
            {
                case SelectorSync.SELECTOR_SYNC_TICKET_TYPE_COMBO_STATION:
                    recordCounter++;
                    masterJobTitlePermissionList[recordCounter] = new TroubleTicketSystemUserList();
                    masterJobTitlePermissionList[recordCounter].JobTitleName = "Ticket Creator";
                    masterJobTitlePermissionList[recordCounter].Personnel = new Personnel(this.PersonnelID);
                    masterJobTitlePermissionList[recordCounter].ValidRecord = true;

                    break;
                default:
                    #region

                    //let's try and get the EVPP
                    if (ticketSystemIssue.IncludeEVPP)
                    {
                        CMM.TroubleTicketSystemUserList[] jobTitleUserList = JobTitlePermissionList(cmmStation, "EVPP");

                        for (int counter = 0; counter < jobTitleUserList.Length; counter++)
                        {
                            recordCounter++;
                            masterJobTitlePermissionList[recordCounter] = jobTitleUserList[counter];
                        }
                    }

                    //let's try and get the SVPP
                    if (ticketSystemIssue.IncludeSVPP)
                    {
                        CMM.TroubleTicketSystemUserList[] jobTitleUserList = JobTitlePermissionList(cmmStation, "SVPP");

                        for (int counter = 0; counter < jobTitleUserList.Length; counter++)
                        {
                            recordCounter++;
                            masterJobTitlePermissionList[recordCounter] = jobTitleUserList[counter];
                        }
                    }

                    //let's try and get the Program Director
                    if (ticketSystemIssue.IncludeProgramDirector)
                    {
                        CMM.TroubleTicketSystemUserList[] jobTitleUserList = JobTitlePermissionList(cmmStation, "Program Director");

                        for (int counter = 0; counter < jobTitleUserList.Length; counter++)
                        {
                            recordCounter++;
                            masterJobTitlePermissionList[recordCounter] = jobTitleUserList[counter];
                        }
                    }

                    if (ticketSystemIssue.IncludeBuilder)
                    {
                        CMM.TroubleTicketSystemUserList[] jobTitleUserList = JobTitlePermissionList(cmmStation, "Builder");

                        for (int counter = 0; counter < jobTitleUserList.Length; counter++)
                        {
                            recordCounter++;
                            masterJobTitlePermissionList[recordCounter] = jobTitleUserList[counter];
                        }
                    }

                    if (ticketSystemIssue.IncludeScheduler)
                    {
                        CMM.TroubleTicketSystemUserList[] jobTitleUserList = JobTitlePermissionList(cmmStation, "Log Scheduler");

                        for (int counter = 0; counter < jobTitleUserList.Length; counter++)
                        {
                            recordCounter++;
                            masterJobTitlePermissionList[recordCounter] = jobTitleUserList[counter];
                        }
                    }

                    #endregion

                    break;
            }

            masterJobTitlePermissionList = Array.FindAll(masterJobTitlePermissionList, x => x.ValidRecord);

            return masterJobTitlePermissionList;
        }

        public static TroubleTicketSystemUserList[] JobTitlePermissionList(CMM.Station cmmStation, string jobTitle)
        {
            TroubleTicketSystemUserList[] troubleTicketSystemUserList = new TroubleTicketSystemUserList[50];
            int recordCounter = -1;

            //initialize
            for (int counter = 0; counter < troubleTicketSystemUserList.Length; counter++)
            {
                troubleTicketSystemUserList[counter] = new TroubleTicketSystemUserList();
                troubleTicketSystemUserList[counter].ValidRecord = false;
                troubleTicketSystemUserList[counter].Personnel = new Personnel();
            }

            //get list of IDs
            string userList = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, jobTitle, "id");

            //split out the Array
            string[] userArray = Functions.Split(userList, ";");

            //loop through them all and find legit ones
            for (int counter = 0; counter < userArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(userArray[counter]);
                if (personnelID > 0)
                {
                    recordCounter++;
                    troubleTicketSystemUserList[recordCounter] = new TroubleTicketSystemUserList();
                    troubleTicketSystemUserList[recordCounter].JobTitleName = jobTitle;
                    troubleTicketSystemUserList[recordCounter].Personnel = new Personnel(personnelID);
                    troubleTicketSystemUserList[recordCounter].ValidRecord = true;
                }

            }

            //now filter out the bad ones
            troubleTicketSystemUserList = Array.FindAll(troubleTicketSystemUserList, x => x.ValidRecord);


            return troubleTicketSystemUserList;
        }
       





        public static void UpdateSharedLink(int troubleTicketSystemID, string sharedLink)
        {
            CMM.TroubleTicketSystem troubleTicket = new TroubleTicketSystem(troubleTicketSystemID);
            troubleTicket.Update("SharedLink", sharedLink);
        }
        public string CreateSharedLink()
        {
            if (string.IsNullOrEmpty(this.SharedLink))
            {
                return "N/A";
            }

            string link = "<a href='" + this.SharedLink + "' target='_blank' class='pointer'>" + this.SharedLink + "</a>";
            return link;
        }

        public string ShowQueueInformation()
        {
            string queueInformation = "";

            if ((string.IsNullOrEmpty(this.TroubleTicketEmailSent)) && (this.QueueTicket))
            {
                queueInformation = "&nbsp;(Scheduled for " + Functions.cmm_date(this.QueueDate) + ")";
            }


            return queueInformation;


        }
        public void AddInitial()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TroubleTicketSystem.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            DatabaseConnect data = new DatabaseConnect();
            data.StoredProcedure = "TroubleTicketSystem_Process";
            data.AddParam("@Type", "trouble-ticket-system-add-initial");
            data.AddParam("@PersonnelID", this.PersonnelID);
            data.AddParam("@CMMStationID", this.CMMStationID);
            this.TroubleTicketSystemID = Functions.cmm_cint(data.NewID(true));

        }

        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.TroubleTicketSystemID, fieldValue);
        }
        public static string FormUpdate()
        {
            int troubleTicketSystem = Functions.cmm_cint(Functions.FormData("TroubleTicketSystemID"));
            TroubleTicketSystem nielsenOwner = new TroubleTicketSystem(troubleTicketSystem);
            int ownerID = Functions.cmm_cint(Functions.FormData("TroubleTicketSystemID"));

            nielsenOwner.Update("TroubleTicketSystemID", ownerID);

            return JSON.jsonWrite(true, "Update Successfull");
        }


        /*************************************************************************/
        public bool CheckIsClosed()
        {
            bool isClosed = false;

            if (!string.IsNullOrEmpty(this.DateClosed))
            {
                isClosed = true;

            }
            return isClosed;
        }
        public bool CheckIsClaimed()
        {
            bool isClaimed = false;

            if (this.ClaimedBy > 0)
            {
                isClaimed = true;

            }
            return isClaimed;
        }

        public bool CheckAllowToBeClaimed(int userID)
        {
            bool allowToBeClaimed = false;

            //if it's already claimed you can't reclaim it
            if (this.CheckIsClaimed())
            {
                allowToBeClaimed = false;
                return allowToBeClaimed;
            }
            
            if (this.CheckIsClosed())
            {
                allowToBeClaimed = false;
                return allowToBeClaimed;
            }
            allowToBeClaimed = true;

            return allowToBeClaimed;
        }
        public bool CheckAllowToBeClosed(int userID)
        {
            bool allowToBeClosed = false;

            //if it's already closed you can't reclose it
            if (this.CheckIsClosed())
            {
                allowToBeClosed = false;
                return allowToBeClosed;
            }

            //if they are the submitter
            if (this.PersonnelID == userID)
            {
                allowToBeClosed = true;
                return allowToBeClosed;
            }

            //if they are the claimer
            if (this.ClaimedBy == userID)
            {
                allowToBeClosed = true;
                return allowToBeClosed;
            }
            return allowToBeClosed;
        }

        public bool CheckAllowToTransfer(int userID)
        {
            bool allowToTransfer = false;

            //if it's already closed you can't transfer it
            if (this.CheckIsClosed())
            {
                allowToTransfer = false;
                return allowToTransfer;
            }

            //if they are the submitter
            if (this.PersonnelID == userID)
            {
                allowToTransfer = true;
                return allowToTransfer;
            }

            return allowToTransfer;
        }
        public bool CheckAllowToReOpen(int userID)
        {
            bool allowToReOpen = false;

            //if it's not clsed you can't reopen
            if (!this.CheckIsClosed())
            {
                allowToReOpen = false;
                return allowToReOpen;
            }

            //if they closed it
            if (this.ClosedBy == userID)
            {
                allowToReOpen = true;
                return allowToReOpen;
            }

            //if they owne it
            if (this.PersonnelID == userID)
            {
                allowToReOpen = true;
                return allowToReOpen;
            }

            return allowToReOpen;
        }

        public bool CheckAllowToEdit(int userID)
        {
            bool allowToEdit = false;

            //if it's not clsed you can't reopen
            if (this.CheckIsClosed())
            {
                allowToEdit = false;
                return allowToEdit;
            }


            //if they owne it
            if (this.PersonnelID == userID)
            {
                allowToEdit = true;
                return allowToEdit;
            }

            return allowToEdit;
        }
        public bool CheckIsTicketOwner(int userID)
        {
            bool isTicketOwner = false;

            if (this.PersonnelID == userID)
            {
                isTicketOwner = true;

            }

            return isTicketOwner;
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


                if (personnel.PersonnelID == 36353)
                {
                    return true;

                }
                return false;

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                return true;
            }
       
            #endregion

        }
    }

    

    public class TroubleTicketSystemPriorityLevel
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 0;
        /*************************************************************************/

        private int MasterTableID = 0;


        public int TroubleTicketSystemPriorityLevelID = 0;
        public string TroubleTicketSystemPriorityLevelName = "";
        public int ShowOrder = 0;
        public string DateAdded = "";
        public string DateRemoved = "";


        public TroubleTicketSystemPriorityLevel() { }
        public TroubleTicketSystemPriorityLevel(int TroubleTicketSystemPriorityLevelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemPriorityLevel(int)";

            try
            {
                data.StoredProcedure = "TroubleTicketSystemPriorityLevel_Process";
                data.AddParam("@Type", "trouble-ticket-system-priority-level-information");
                data.AddParam("@TroubleTicketSystemPriorityLevelID", TroubleTicketSystemPriorityLevelID);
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
                log.AddNote("TroubleTicketSystemPriorityLevelID", TroubleTicketSystemPriorityLevelID);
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
            string localFunction = "TroubleTicketSystemPriorityLevel.LoadRecord(" + function + ")";

            try
            {
                this.TroubleTicketSystemPriorityLevelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemPriorityLevelID", localFunction));
                this.TroubleTicketSystemPriorityLevelName = DatabaseConnect.DataRowField(row, "TroubleTicketSystemPriorityLevelName", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static TroubleTicketSystemPriorityLevel[] List(int troubleTicketSystemTypeID)
        {
            TroubleTicketSystemPriorityLevel[] list = new TroubleTicketSystemPriorityLevel[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemPriorityLevel.List(int)";

            int counter = 0;
            try
            {
                data.StoredProcedure = "TroubleTicketSystemPriorityLevel_Process";
                data.AddParam("@Type", "trouble-ticket-system-priority-level-list");
                data.AddParam("@TroubleTicketSystemTypeID", troubleTicketSystemTypeID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemPriorityLevel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemPriorityLevel();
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
                data.Dispose();
            }


            return list;
        }

        public static DropDownData[] DropDownList(int troubleTicketSystemTypeID, TroubleTicketSystemPriorityLevel[] theList = null)
        {
            if (theList == null)
            {
                theList = List(troubleTicketSystemTypeID);

            }
            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].TroubleTicketSystemPriorityLevelID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].TroubleTicketSystemPriorityLevelName;

            }

            return dropDownList;

        }


    }

    public class TroubleTicketSystemUserList
    {
        public string JobTitleName = "";
        public Personnel Personnel = new Personnel();

        public bool ValidRecord = false;

        public TroubleTicketSystemUserList()
        {

        }
    }

}
