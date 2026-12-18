using CMM.com.criticalmassmedia.dev;

using System;
using System.Data;
namespace CMM
{
    public class ActionPlan
    {
        /* dion_delete VersionNumber = 3.10.25 */
        #region
        public const int ACTION_PLAN_STATUS_ADDED_NOT_ENTERED = 0;
        public const int ACTION_PLAN_STATUS_ENTERED_NOT_SUBMITTED = 1;
        public const int ACTION_PLAN_STATUS_SUBMITTED_NOT_APPROVED = 2;
        public const int ACTION_PLAN_STATUS_APPROVED = 3;
        public const int ACTION_PLAN_STATUS_REQUEST_CHANGES = 4;
        public const int ACTION_PLAN_STATUS_COMPLETED = 5;
        public const int ACTION_PLAN_STATUS_REMOVED = 6;

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 32;
        /*************************************************************************/

        /*************************************************************************/
        private int MasterTableID = 71;
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        #region
        public int ActionPlanID = 0;
        public int ProjectID = 0;
        public int StationID = 0;
        public int MarketID = 0;
        public int ActionPlanStatus = 0;

        public int AddedByUserID = 0;

        //new fields 1.24.25
        public string IssueText = "";
        public string ActionText = "";
        public string MeasurableText = "";
        public string DueDate = "";
        public int WhoID = 0;
        public string WhoEmail = "";
        public string DateEntered = "";

        public string RequestChangeText = "";
        //dion_Delete_ public bool SendActionEmail = false;
        //dion_delete public string DateActionEmailSent = "";
        public string WeeklyReminderEmailSent = "";

        public string DateSubmittedForApproval = "";
        public string DateApproved = "";
        public int ApprovedByID = 0;
        public int dion_delete_ApprovalType = 0;

        public int EVPPID = 0;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public string DateCompleted = "";
        public int CompletedByID = 0;

        public string DueDateAlert1 = "";
        public string DueDateAlert2 = "";
        public string DueDateAlert3 = "";
        public string DateSubmittedEmailSent = "";
        public string DateCompletedEmailSent = "";
        public string CompletionNotes = "";
        public string DateLastActivity = "";


        public bool ValidRecord = false;

        //temp variables used for updating from connect
    //dion_delete    public int PersonnelID = 0;
    //dion_delete_    public int UpdateProjectID = 0; //used for moving to different project on Intranet

        //possible delete
   //dion_Delete_     public string ReminderAlertSent = "";  //this is the reminder after X days of entry
  //dion_delegte      public string PresentationDateEmailSent = ""; //this is the field that is updated after the email is sent 
     /// <summary>
     /// dion_delete_  public string OMTImplementationDate = ""; //8.13.22
     /// </summary>
      //dion_Delete_  public int ActionPlanPyramidID = 0;
      //dion_delete  public string ActionPlanText = "";
     //dion_delete_   public string ActionPlanPyramidOther = "";
      //dion_delete  public string AlertEmailSent = "";
      //dion_delete  public bool SuggestedActionPlan = false;
      //dion_delegte  public bool HideFromClient = false;
      //dion_delete  public string ExecuteByDate = "";
      //diondelete_  public string ExecuteAlertSent = "";

        //for form update 
        public bool ReSubmittForApproval = false;
        public int UserID = 0;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public ActionPlan() { }
        public ActionPlan(int actionPlanID)
        {
            string localFunction = "ActionPlan()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-information");
                data.AddParam("@ActionPlanID", actionPlanID);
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
            string localFunction = "ActionPlan.LoadRecord(" + function + ")";
            try
            {
                this.ActionPlanID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanID", function));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.RequestChangeText = DatabaseConnect.DataRowField(row, "RequestChangeText", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.AddedByUserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AddedByUserID", function));

                this.DueDateAlert1 = DatabaseConnect.DataRowField(row, "DueDateAlert1", function);
                this.DueDateAlert2 = DatabaseConnect.DataRowField(row, "DueDateAlert2", function);
                this.DueDateAlert3 = DatabaseConnect.DataRowField(row, "DueDateAlert3", function);
                this.DateSubmittedEmailSent = DatabaseConnect.DataRowField(row, "DateSubmittedEmailSent", function);
                this.DateCompletedEmailSent = DatabaseConnect.DataRowField(row, "DateCompletedEmailSent", function);
                this.CompletionNotes = DatabaseConnect.DataRowField(row, "CompletionNotes", function);
                this.DateCompleted = DatabaseConnect.DataRowField(row, "DateCompleted", function);
                this.CompletedByID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CompletedByID", function));
                this.DateLastActivity = DatabaseConnect.DataRowField(row, "DateLastActivity", function);


                this.IssueText = DatabaseConnect.DataRowField(row, "IssueText", function);

                this.ActionText = DatabaseConnect.DataRowField(row, "ActionText", function);

                this.MeasurableText = DatabaseConnect.DataRowField(row, "MeasurableText", function);

                this.DueDate = DatabaseConnect.DataRowField(row, "DueDate", function);
                this.WhoEmail = DatabaseConnect.DataRowField(row, "WhoEmail", function);
                this.WhoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WhoID", function));
                this.DateApproved = DatabaseConnect.DataRowField(row, "DateApproved", function);
                this.DateSubmittedForApproval = DatabaseConnect.DataRowField(row, "DateSubmittedForApproval", function);
                this.ApprovedByID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ApprovedByID", function));
                this.EVPPID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EVPPID", function));
                this.ActionPlanStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanStatus", function));
                this.DateEntered = DatabaseConnect.DataRowField(row, "DateEntered", function);

                this.WeeklyReminderEmailSent = DatabaseConnect.DataRowField(row, "WeeklyReminderEmailSent", function);
                //this.SendActionEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendActionEmail", function));

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
       
        public void Add()
        {
            string localFunction = "ActionPlan.AddV2()";

            DatabaseConnect data = new DatabaseConnect();
            CMM.Personnel personnel = new Personnel(this.AddedByUserID);
            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-add-by-project");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@UserName", personnel.Name);
                data.AddParam("@PersonnelID", this.AddedByUserID);
                this.ActionPlanID = data.NewID(true);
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


        }
        public static string Add(int projectID = 0, int stepNumber = 0, string fieldValue = "")
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ActionPlan.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.ActionPlan actionPlan = new ActionPlan();
            string errorMessage = "";
            int userID = Functions.FormDataNumber("UserID");
            int actionPlanID = Functions.FormDataNumber("ActionPlanID"); ;

            /*************************************/
            /* make sure we have a valid project */
            /*************************************/
            #region
            if (projectID == 0)
            {
                //try to get from form
                projectID = CMM.Functions.FormDataNumber("ProjectID");
                if (projectID == 0)
                {
                    errorMessage = cmmApp.GetHelpText(3624);
                    return CMM.JSON.jsonWrite(false, errorMessage);
                }
            }
            #endregion

            /*************************************/
            /* based on the step, do different things */
            /*************************************/
            #region
            if (stepNumber == 0)
            {
                stepNumber = Functions.FormDataNumber("StepNumber");
            }

            switch (stepNumber)
            {
                case 1: //Issue
                    #region
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        fieldValue = Functions.FormData("IssueText");
                    }
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        errorMessage = cmmApp.GetHelpText(3625);
                        return CMM.JSON.jsonWrite(false, errorMessage);
                    }

                    //otherwise we are good, so create the initial ADD
                    actionPlan = new ActionPlan();
                    actionPlan.AddedByUserID = userID;
                    actionPlan.ProjectID = projectID;
                    actionPlan.Add();

                    if (actionPlan.ActionPlanID == 0)
                    {
                        errorMessage = cmmApp.GetHelpText(3626);
                        return CMM.JSON.jsonWrite(false, errorMessage);

                    }

                    actionPlan.Update("IssueText", fieldValue);
                    return CMM.JSON.jsonWrite(true, actionPlan.ActionPlanID.ToString());
                #endregion
                case 2: //Action
                    #region
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        fieldValue = Functions.FormData("ActionText");
                    }
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        errorMessage = cmmApp.GetHelpText(3625);
                        return CMM.JSON.jsonWrite(false, errorMessage);
                    }

                    //otherwise we are good, so create the initial ADD
                    actionPlan = new ActionPlan(actionPlanID);
                    actionPlan.Update("ActionText", fieldValue);

                    return CMM.JSON.jsonWrite(true, actionPlan.ActionPlanID.ToString());
                #endregion
                case 3: //Measurable
                    #region
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        fieldValue = Functions.FormData("MeasurableText");
                    }
                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        errorMessage = cmmApp.GetHelpText(3625);
                        return CMM.JSON.jsonWrite(false, errorMessage);
                    }

                    //otherwise we are good, so create the initial ADD
                    actionPlan = new ActionPlan(actionPlanID);
                    actionPlan.Update("MeasurableText", fieldValue);

                    return CMM.JSON.jsonWrite(true, actionPlan.ActionPlanID.ToString());
                #endregion
                case 4: //Who
                    #region
                    int whoID = Functions.FormDataNumber("WhoID");
                    if (whoID == 0)
                    {
                        fieldValue = Functions.FormData("WhoEmail");
                        if (string.IsNullOrEmpty(fieldValue))
                        {
                            errorMessage = cmmApp.GetHelpText(3627);
                            return CMM.JSON.jsonWrite(false, errorMessage);
                        }
                    }

                    //otherwise we are good, so create the initial ADD
                    actionPlan = new ActionPlan(actionPlanID);
                    if (whoID > 0)
                    {
                        actionPlan.Update("WhoID", whoID);
                    }
                    else
                    {
                        actionPlan.Update("WhoEmail", fieldValue);
                    }

                    return CMM.JSON.jsonWrite(true, actionPlan.ActionPlanID.ToString());
                #endregion

                case 5: //Target Completion Date
                    #region

                    if (string.IsNullOrEmpty(fieldValue))
                    {
                        fieldValue = Functions.cmm_date(Functions.FormData("DueDate"));
                        if (string.IsNullOrEmpty(fieldValue))
                        {
                            errorMessage = cmmApp.GetHelpText(3628);
                            return CMM.JSON.jsonWrite(false, errorMessage);
                        }
                    }

                    //otherwise we are good, so create the initial ADD
                    actionPlan = new ActionPlan(actionPlanID);
                    actionPlan.Update("DueDate", fieldValue);


                    return CMM.JSON.jsonWrite(true, actionPlan.ActionPlanID.ToString());
                #endregion
                case 6: //Entered
                    #region
                    actionPlan = new ActionPlan(actionPlanID);
                    actionPlan.Update("DateEntered", "getdate()");
                    actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_ENTERED_NOT_SUBMITTED);

                    return CMM.JSON.jsonWrite(true, "sucesss");
                    #endregion
            }

            #endregion



            return CMM.JSON.jsonWrite(false, "Problems .... lot of Problems..");

        }

        public string RemovePerEVPP()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                int currentUserID = Functions.ConnectUserID();
                Email.SendEVPPRemovalOfActionItem(this.ActionPlanID, currentUserID);


                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Remove()
        {

            if (string.IsNullOrEmpty(this.DateRemoved))
            {

                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ActionPlanID, fieldValue);
        }
        public static string Update(int actionPLanID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ActionPlan actionPlan = new ActionPlan(actionPLanID);
            actionPlan.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UpdateFromForm()
        {

            if (string.IsNullOrEmpty(this.IssueText))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text for the Action Plan");
            }

            if (string.IsNullOrEmpty(this.ActionText))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text for the Action Plan");
            }

            if (string.IsNullOrEmpty(this.MeasurableText))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text for the Action Plan");
            }

            this.DueDate = CMM.Functions.cmm_date(this.DueDate);

            if (string.IsNullOrEmpty(this.DueDate))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text for the Action Plan");
            }


            this.Update("IssueText", this.IssueText);
            this.Update("ActionText", this.ActionText);
            this.Update("MeasurableText", this.MeasurableText);
            this.Update("DueDate", this.DueDate);

            //chheck old action plan
            if (this.WhoID != 0)
            {
                ActionPlan oldActionPlan = new ActionPlan(this.ActionPlanID);

                if (oldActionPlan.WhoID != this.WhoID)
                {
                    this.Update("WhoID", this.WhoID);
                }

                if (!string.IsNullOrEmpty(this.WhoEmail))
                {
                    this.Update("WhoEmail", this.WhoEmail);
                }
            }
            
            switch (this.ActionPlanStatus)
            {
                case ActionPlan.ACTION_PLAN_STATUS_REQUEST_CHANGES:
                    this.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_ENTERED_NOT_SUBMITTED);

                    if (this.ReSubmittForApproval)
                    {
                        Email.SendSubmitForApprovalEmailBySpecificActionPlan(this.ActionPlanID, this.UserID);                   
                    }
                   
                    break;
            }


            //set the last activity
            this.SetLastActivity();

            return CMM.JSON.jsonWrite(true, this.ActionPlanID.ToString());
        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static bool AllowAddActionPlans(bool isProgramDirector, bool isSVPP, bool isEVPP)
        {
            if ((isProgramDirector) || (isEVPP) || (isSVPP))
            {
                return true;
            }

            return false;
        }
        public static bool AllowAddActionPlans(int personneLID)
        {
            bool isProgramDirector = false;
            bool isSVPP = false;
            bool isEVPP = false;

            isProgramDirector = CMM.Personnel.IsProgramDirector(personneLID);
            if (isProgramDirector)
            {
                return AllowAddActionPlans(isProgramDirector, isSVPP, isEVPP);
            }

            //check if an assistant - 11.15.25
            if (!isProgramDirector)
            {
                isProgramDirector = CMM.Personnel.IsActionPlanUser(personneLID);
                return AllowAddActionPlans(isProgramDirector, isSVPP, isEVPP);
            }

            isSVPP = CMM.Personnel.IsSVPP(personneLID);
            if (isProgramDirector)
            {
                return AllowAddActionPlans(isProgramDirector, isSVPP, isEVPP);
            }

            isEVPP = CMM.Personnel.IsEVPP(personneLID);
            if (isProgramDirector)
            {
                return AllowAddActionPlans(isProgramDirector, isSVPP, isEVPP);
            }

            return false;

        }
        public void SetLastActivity()
        {
            //dion_delete this.Update("SendActionEmail", true);
            this.Update("WeeklyReminderEmailSent", "");
            this.Update("DateLastActivity", "getdate()");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] SetValidRecord(ActionPlan[] actionPlanList, bool validRecord)
        {
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];
                actionPlan.ValidRecord = validRecord;
            }

            return actionPlanList;
        }
        /*************************************************************************/


        /*************************************************************************/
        public static string MarkComplete(int actionPlanID, int userID, string completionNotes)
        {
            CMM.ActionPlan actionPlan = new ActionPlan(actionPlanID);

            if (string.IsNullOrEmpty(actionPlan.DateCompleted))
            {
                actionPlan.Update("DateCompleted", "getdate()");
                actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_COMPLETED);
                actionPlan.Update("CompletedByID", userID);

                if (!string.IsNullOrEmpty(completionNotes))
                {
                    actionPlan.Update("CompletionNotes", completionNotes);

                }
                //dion - send email
            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string GetResult(int actionPlanID, int stepNumber)
        {
            string finalResult = "";
            CMM.ActionPlan actionPlan = new ActionPlan(actionPlanID);

            switch (stepNumber)
            {
                case 1: //issue
                    finalResult = actionPlan.IssueText;
                    break;
                case 2: //action
                    finalResult = actionPlan.ActionText;
                    break;
                case 3: //measurable
                    finalResult = actionPlan.MeasurableText;
                    break;
                case 4: //Who
                    #region
                    int whoID = actionPlan.WhoID;
                    Personnel personnel = new Personnel();
                    if (whoID > 0)
                    {
                        personnel = new Personnel(whoID);
                        finalResult = personnel.Name + " (" + personnel.Email + ")";
                    }
                    else
                    {
                        personnel = new Personnel(personnel.Email);
                        if (personnel.PersonnelID > 0)
                        {
                            finalResult = personnel.Name + " (" + personnel.Email + ")";
                        }
                        else
                        {
                            finalResult = actionPlan.WhoEmail;
                        }
                    }
                    break;
                #endregion
                case 5: //DueDate
                    #region
                    finalResult = Functions.cmm_date(actionPlan.DueDate);
                    #endregion
                    break;
                
            }

            return finalResult;
        }
        public static string GetStatus(int actionPlanStatus)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(32);
            cmmApp.LoadHelpList();

            string statusName = "";

            switch (actionPlanStatus)
            {
                case ActionPlan.ACTION_PLAN_STATUS_ENTERED_NOT_SUBMITTED:
                    statusName = cmmApp.GetHelpText(3699, false);
                    break;
                case ActionPlan.ACTION_PLAN_STATUS_SUBMITTED_NOT_APPROVED:
                    statusName = cmmApp.GetHelpText(3700, false);
                    break;
                case ActionPlan.ACTION_PLAN_STATUS_APPROVED:
                    statusName = cmmApp.GetHelpText(3701, false);
                    break;
                case ActionPlan.ACTION_PLAN_STATUS_REQUEST_CHANGES:
                    statusName = cmmApp.GetHelpText(3702, false);
                    break;
                case ActionPlan.ACTION_PLAN_STATUS_COMPLETED:
                    statusName = cmmApp.GetHelpText(3703, false);
                    break;
                default:
                    statusName = cmmApp.GetHelpText(3704, false);
                    break;
            }

            return statusName;
        }
        public static string SetApprovalSetting(int actionPlanID = 0, int userID = 0)
        {
            CMM.ActionPlan actionPlan = new CMM.ActionPlan();
           

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(32);
            cmmApp.LoadHelpList();

            if (actionPlanID == 0)
            {
                actionPlanID = Functions.FormDataNumber("ActionPlanID");
            }

            if (userID == 0)
            {
                userID = Functions.FormDataNumber("UserID");
            }

            if (actionPlanID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Action Plan ID - 1");

            }

            actionPlan = new ActionPlan(actionPlanID);
            if (actionPlan.ActionPlanID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Action Plan ID - 2 - " + actionPlanID);

            }

            int actionPlanOption = CMM.Functions.FormDataNumber("ActionPlanOption" + actionPlanID);
            string requestChangeText = CMM.Functions.FormData("RequestChangeText" + actionPlanID);

            switch (actionPlanOption)
            {
                case 1://approved
                    actionPlan.Update("DateApproved", "getdate()");
                    actionPlan.Update("ApprovedByID", userID);
                    actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_APPROVED);

                    actionPlan = new ActionPlan(actionPlanID);
                    Email.SendEVPPRequestApproved(actionPlan.ActionPlanID);

                    return CMM.JSON.jsonWrite(true, "Action Item Updated");
                case 2:
                    if (string.IsNullOrEmpty(requestChangeText))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3749, false));
                    }

                    actionPlan.Update("RequestChangeText", requestChangeText);
                    actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_REQUEST_CHANGES);

                    //reload to recogincze the changes
                    actionPlan = new ActionPlan(actionPlanID);
                    Email.SendEVPPRequestForChange(actionPlan.ActionPlanID);

                    return CMM.JSON.jsonWrite(true, "Action Item Updated");

                case 3:
                    return CMM.JSON.jsonWrite(true, "See You Soon");
                case 4: //remove - 4.30.25 - Per Elizabeth
                    actionPlan.RemovePerEVPP();
                    return CMM.JSON.jsonWrite(true, "Action Item Removed");
                default:
                    return CMM.JSON.jsonWrite(false, "Select an option");

            }
           

        }
        
        /*************************************************************************/

        /*************************************************************************/
        public static bool HasAddedByRecords(int personnelID)
        {
            CMM.ActionPlan[] actionPlanList =ListByAddedBy(personnelID);

            if (actionPlanList.Length > 0)
            {
                return true;
            }

            return false;
        }
        public static bool HasResponsiblePartyRecords(int personnelID)
        {
            CMM.ActionPlan[] actionPlanList = ListByResponsibleParty(personnelID);

            if (actionPlanList.Length > 0)
            {
                return true;
            }

            return false;
        }
        /*************************************************************************/

    
        public static string GetEVPPLoginLink(int projectID, CMM.Personnel personnel)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(32);
            cmmApp.LoadHelpList();


            string link = "";
            string finalLink = "";

            string website = CMM.Functions.WebsiteConnect();
            
            link = website + "action-plan/action-plan-index.aspx?";

            //Add the project id
            link += "pid=" + projectID;

            string hashCode1 = CMM.Hashcode.EncodeValue(personnel.PersonnelID);
            string hashCode2 = CMM.Hashcode.EncodeValueSecondValue(personnel.PersonnelID, hashCode1);
            link += "&qqq=" + hashCode1 + "&zzz=" + hashCode2;
            link += "&LoginType=evpp_approval";

            string linkMessage = cmmApp.GetHelpText(3650);

            finalLink = "<a href='" + link + "'>" + linkMessage + "</a>";


            return finalLink;
        }
        public static string GetUserLoginLink(int projectID, CMM.Personnel personnel, string linkMessage)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(32);
            cmmApp.LoadHelpList();


            string link = "";
            string finalLink = "";

            string website = CMM.Functions.WebsiteConnect();

            link = website + "action-plan/action-plan-index.aspx?";

            //Add the project id
            link += "pid=" + projectID;

            string hashCode1 = CMM.Hashcode.EncodeValue(personnel.PersonnelID);
            string hashCode2 = CMM.Hashcode.EncodeValueSecondValue(personnel.PersonnelID, hashCode1);
            link += "&qqq=" + hashCode1 + "&zzz=" + hashCode2;
            link += "&LoginType=enter_action_plan";


            finalLink = "<a href='" + link + "'>" + linkMessage + "</a>";


            return finalLink;
        }
        public static string GetIntranetLink(int projectID, int userID, string linkMessage)
        {

            string link = "";
            string finalLink = "";

            string website = CMM.Functions.WebsiteConnect();

            link = website + "action-plan/action-plan-index.aspx?";

            //Add the project id
            link += "pid=" + projectID;

            string hashCode1 = CMM.Hashcode.EncodeValue(userID);
            string hashCode2 = CMM.Hashcode.EncodeValueSecondValue(userID, hashCode1);
            link += "&qqq=" + hashCode1 + "&zzz=" + hashCode2;
            link += "&LoginType=intranet";


            finalLink = link;


            return finalLink;
        }
        public static int GetNumEnteredNoSubmittedByUserByProject(int projectID, int personnelID)
        {
            int numEntered = 0;

            ActionPlan[] actionPlanList = ListEnteredNotSubmittedByUserByProject(projectID, personnelID);
            numEntered = actionPlanList.Length;

            return numEntered;
        }
        public static int GetHashID(string qqqCode, string zzzCode)
        {
            int userID = 0;

            int hashCodeID1 = Functions.cmm_cint(Hashcode.DecodeValue(qqqCode));
            int hashCodeID2 = Functions.cmm_cint(Hashcode.DecodeValue(qqqCode));

            if (hashCodeID1 == hashCodeID2)
            {
                userID = hashCodeID1;
            }
            return userID;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] ListByAddedBy(int personnelID)
        {
            string localFunction = "ActionPlan.ListByAddedBy()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-added-by-id");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        public static ActionPlan[] ListByEVPP(int personnelID)
        {
            string localFunction = "ActionPlan.ListByEVPP()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-evpp");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        public static ActionPlan[] ListByAllAccess(int personnelID)
        {
            string localFunction = "ActionPlan.ListByAllAccess()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-all-access");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        public static ActionPlan[] ListByResponsibleParty(int personnelID)
        {
            string localFunction = "ActionPlan.ListByResponsibleParty()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-responsible-party");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        public static ActionPlan[] ListByGeneral(int personnelID)
        {
            string localFunction = "ActionPlan.ListByGeneral()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-general");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        /*************************************************************************/
        public static ActionPlan[] ListByProject(int projectID)
        {
            string localFunction = "ActionPlan.ListByProject()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] theList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlan[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlan();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        
        public static ActionPlan[] ListEnteredNotSubmittedByUserByProject(int projectID, int personnelID)
        {

            string localFunction = "ActionPlan.ListEnteredNotSubmitted";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-entered-not-submitted-user-project");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }


        public static ActionPlan[] ListEnteredNotSubmitted7Days()
        {

            string localFunction = "ActionPlan.ListEnteredNotSubmitted";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-entered-not-submitted-x-days");
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static ActionPlan[] ListWeeklyNewSubmissions()
        {

            string localFunction = "ActionPlan.ListWeeklyNewSubmissions";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-weekly-email-new-submission-list");
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static CMM.ActionPlanFollowUp[] ListWeeklyNewFollowUpEntries()
        {

            string localFunction = "ActionPlan.ListWeeklyNewFollowUpEntries";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlanFollowUp[] followUpList = new ActionPlanFollowUp[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-weekly-email-new-followups-list");
                dt = data.GetData(true, localFunction);
                followUpList = new ActionPlanFollowUp[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    followUpList[counter] = new ActionPlanFollowUp();
                    followUpList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return followUpList;

        }
        public static ActionPlan[] ListWeeklyOverdueActionPlans()
        {

            string localFunction = "ActionPlan.ListWeeklyOverdueActionPlans";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-weekly-email-overdue");
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }

        public static ActionPlan[] ListSubmittedNoApproved(int projectID, int evppID)
        {

            string localFunction = "ActionPlan.ListSubmittedNoApproved";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-submitted-not-approved");
                data.AddParam("@PersonnelID", evppID);
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static ActionPlan[] ListEVPPActionPlansNeedApprovalByProject(int projectID, int evppID)
        {

            string localFunction = "ActionPlan.ListEVPPActionPlansNeedApprovalByProject";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-evpp-need-approval-by-project");
                data.AddParam("@PersonnelID", evppID);
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static Project[] ListEVPPProjectsNotApproved(int evppID)
        {

            string localFunction = "ActionPlan.ListEVPPProjectsNotApproved";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            Project[] projectList = new Project[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-evpp-submitted-not-approved-project-list");
                data.AddParam("@PersonnelID", evppID);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, localFunction);

                    projectList[counter].NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));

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
                dt.Dispose();
                data.Dispose();
            }

            return projectList;

        }
        public static ActionPlan[] ListByYearByProjectType(int year, int projectTypeID)
        {

            string localFunction = "ActionPlan.List(year, showAll)";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-year-by-project-type-id");
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static ActionPlan[] CompletedListByYearByProjectType(int year, int projectTypeID)
        {

            string localFunction = "ActionPlan.CompletedListByYearByProjectType";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            ActionPlan[] actionPlanList = new ActionPlan[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-completed-by-year-by-project-type-id");
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                actionPlanList = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    actionPlanList[counter] = new ActionPlan();
                    actionPlanList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return actionPlanList;

        }
        public static Station[] StationListByYearByProjectType(int year, int projectTypeID)
        {

            string localFunction = "ActionPlan.StationListByYearByProjectType()";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null; ;
            Station[] stationList = new Station[0];

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-list-by-station-by-year-by-project-type-id");
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
                dt.Dispose();
                data.Dispose();
            }

            return stationList;

        }
        public ActionPlanFollowUp[] GetFollowUp()
        {
            return ActionPlanFollowUp.List(this.ActionPlanID);
        }   
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] FilterByActionPlanStatus(ActionPlan[] actionPlanList, string actionPlanStatus)
        {
            string[] actionPlanStatusArray = Functions.Split(actionPlanStatus);

            //set all action plans to false
            actionPlanList = ActionPlan.SetValidRecord(actionPlanList, false);

            //based on the Action PLan Status array, filter out
            for (int statusCounter = 0; statusCounter < actionPlanStatusArray.Length; statusCounter++)
            {
                int actionPlanStatusValue = Functions.cmm_cint(actionPlanStatusArray[statusCounter]);

                for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length;  actionPlanCounter++)
                {
                    ActionPlan actionPlan = actionPlanList[actionPlanCounter];

                    if (actionPlan.ActionPlanStatus == actionPlanStatusValue)
                    {
                        actionPlan.ValidRecord = true;
                    }

                }
            }

            //filter out the good
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            return actionPlanList;
        }
        public static ActionPlan[] FilterByDateRange(ActionPlan[] actionPlanList, string filterDate, bool filterDateAll)
        {
            //set all action plans to false
            actionPlanList = ActionPlan.SetValidRecord(actionPlanList, false);

            for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length; actionPlanCounter++)
            {
                ActionPlan actionPlan = actionPlanList[actionPlanCounter];

                if (filterDateAll)
                {
                    actionPlan.ValidRecord = true;
                }
                else
                {
                    string dateEntered = actionPlan.DateEntered;

                    int dateDiff = Functions.cmm_dateDiff(dateEntered, filterDate);
                    if (dateDiff >= 0)
                    {
                        actionPlan.ValidRecord = true;
                    }
                }
            }


            //filter out the good
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            return actionPlanList;
        }
        public static ActionPlan[] FilterByProjectOption(ActionPlan[] actionPlanList, int filterProjectOption, string filterProjectList)
        {
            //set all action plans to false
            actionPlanList = ActionPlan.SetValidRecord(actionPlanList, false);

            //put into array
            string[] filterProjectListArray = Functions.Split(filterProjectList);

            //look to see if it's all projects or specific projects and filter out
            for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length; actionPlanCounter++)
            {
                ActionPlan actionPlan = actionPlanList[actionPlanCounter];

                if (filterProjectOption == 1)//all
                {
                    actionPlan.ValidRecord = true;
                }
                else //filter by project
                {
                    //loop projects
                    for (int projectCounter=  0; projectCounter < filterProjectListArray.Length; projectCounter++)
                    {
                        int projectID = Functions.cmm_cint(filterProjectListArray[projectCounter]);

                        if (actionPlan.ProjectID == projectID)
                        {
                            actionPlan.ValidRecord = true;
                            break;
                        }
                    }
                }
               

            }

            //filter out the good
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            return actionPlanList;
        }
        /*************************************************************************/




        /*************************************************************************/
        public static ActionPlan[] GetUserFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get a list of action plans for that user that added
            ActionPlan[] actionPlanList = ListByAddedBy(userID);

            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetUserFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetUserFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter= 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GetResponsbilePartyFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get a list of action plans for that user that added
            ActionPlan[] actionPlanList = ListByResponsibleParty(userID);

            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetResponsiblePartyFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetResponsbilePartyFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GetGeneralFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get the user
            CMM.Personnel personnel = new CMM.Personnel(userID);

            //get a list of all action plans
            ActionPlan[] actionPlanList = ListByGeneral(userID);

            //get the users permission station list
            Station[] permissionStationList = StationPermissionList(personnel);


            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //now that all the filtering is out, let's filter out by permissions
            for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length; actionPlanCounter++)
            {
                CMM.ActionPlan actionPlan = actionPlanList[actionPlanCounter];
                actionPlan.ValidRecord = false;

                CMM.Project project = new Project(actionPlan.ProjectID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                for (int stationCounter = 0; stationCounter < permissionStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = permissionStationList[stationCounter];

                    if (cmmStation.StationID == salesOrder.StationID)
                    {
                        actionPlan.ValidRecord = true;
                    }
                }
            }

            //filter out only the good ones
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetGeneralFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetGeneralFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GetProgramDirectorFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get the user
            CMM.Personnel personnel = new CMM.Personnel(userID);

            //get a list of all action plans
            ActionPlan[] actionPlanList = ListByGeneral(userID);

            //get the users permission station list
            Station[] permissionStationList = StationPermissionList(personnel);


            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //now that all the filtering is out, let's filter out by permissions
            for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length; actionPlanCounter++)
            {
                CMM.ActionPlan actionPlan = actionPlanList[actionPlanCounter];
                actionPlan.ValidRecord = false;

                CMM.Project project = new Project(actionPlan.ProjectID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                for (int stationCounter = 0; stationCounter < permissionStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = permissionStationList[stationCounter];

                    if (cmmStation.StationID == salesOrder.StationID)
                    {
                        actionPlan.ValidRecord = true;
                    }
                }
            }

            //filter out only the good ones
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetProgramDirectorFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetProgramDirectorFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GetSVPPFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get the user
            CMM.Personnel personnel = new CMM.Personnel(userID);

            //get a list of all action plans
            ActionPlan[] actionPlanList = ListByGeneral(userID);

            //get the users permission station list
            Station[] permissionStationList = StationPermissionList(personnel);


            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //now that all the filtering is out, let's filter out by permissions
            for (int actionPlanCounter = 0; actionPlanCounter < actionPlanList.Length; actionPlanCounter++)
            {
                CMM.ActionPlan actionPlan = actionPlanList[actionPlanCounter];
                actionPlan.ValidRecord = false;

                CMM.Project project = new Project(actionPlan.ProjectID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                for (int stationCounter = 0; stationCounter < permissionStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = permissionStationList[stationCounter];

                    if (cmmStation.StationID == salesOrder.StationID)
                    {
                        actionPlan.ValidRecord = true;
                    }
                }
            }

            //filter out only the good ones
            actionPlanList = Array.FindAll(actionPlanList, x => x.ValidRecord == true);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetSVPPFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetSVPPFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GeEVPPFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get a list of action plans for that user that added
            ActionPlan[] actionPlanList = ListByEVPP(userID);

            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetEVPPFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GeEVPPFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ActionPlan[] GetAllAccessFilteredList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll, int filterProjectOption, string filterProjectList)
        {
            //get a list of action plans for that user that added
            ActionPlan[] actionPlanList = ListByAllAccess(userID);

            //first let's filter out the Action Plan Status
            actionPlanList = FilterByActionPlanStatus(actionPlanList, actionPlanStatus);

            //filter out by the date or date all option
            actionPlanList = FilterByDateRange(actionPlanList, filterDate, filterDateAll);

            //filter out by project option
            actionPlanList = FilterByProjectOption(actionPlanList, filterProjectOption, filterProjectList);

            //return the list
            return actionPlanList;
        }
        public static Project[] GetAllAccessFilteredProjectList(int userID, string actionPlanStatus, string filterDate, bool filterDateAll)
        {
            //we will get the action plans, for the filter but for all projects first (option 1
            ActionPlan[] actionPlanList = GetAllAccessFilteredList(userID, actionPlanStatus, filterDate, filterDateAll, 1, "");

            //now that we have all the Action Plans get a unique project ID list
            string projectIDList = "";
            for (int counter = 0; counter < actionPlanList.Length; counter++)
            {
                ActionPlan actionPlan = actionPlanList[counter];

                if (!string.IsNullOrEmpty(projectIDList))
                {
                    projectIDList += ",";
                }

                projectIDList += actionPlan.ProjectID;
            }

            //get rid of duplicates
            string uniqueProjectIDList = Functions.RemoveDuplicates(projectIDList);

            string[] uniqueProjectIDArray = Functions.Split(uniqueProjectIDList);

            //setup a project list
            CMM.Project[] projectList = new Project[uniqueProjectIDArray.Length];

            //now build a project list from the filter
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(uniqueProjectIDArray[counter]);

                projectList[counter] = new Project(projectID);
                projectList[counter].FilterRecord = false;
                if (projectList[counter].ProjectID > 0)
                {
                    projectList[counter].FilterRecord = true;

                }
            }

            //just in case filter out the bad projects
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return projects
            return projectList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public string WriteDateEntered()
        {
            string dateEntered = Functions.cmm_date(this.DateEntered);

            if (string.IsNullOrEmpty(dateEntered))
            {
                dateEntered = "N/A";
            }

            return dateEntered;

        }
        public string WriteEnteredBy()
        {
            string enteredBy = "";

            CMM.Personnel personnel = new Personnel(this.AddedByUserID);
            enteredBy = personnel.Name;

            if (string.IsNullOrEmpty(enteredBy))
            {
                enteredBy = "N/A";
            }

            return enteredBy;

        }
        public string WriteStatus()
        {
            string status = "";

            status = ActionPlan.GetStatus(this.ActionPlanStatus);

            return status;

        }
        public string WriteEvPP()
        {
            string evppName = "";

            CMM.Personnel personnel = new Personnel(this.EVPPID);
            evppName = personnel.Name;

            if (string.IsNullOrEmpty(evppName))
            {
                evppName = "N/A";
            }

            return evppName;

        }
        public string WriteDateSubmitted()
        {
            string dateSubmitted = Functions.cmm_date(this.DateSubmittedForApproval);

            if (string.IsNullOrEmpty(dateSubmitted))
            {
                dateSubmitted = "N/A";
            }

            return dateSubmitted;

        }
        public string WriteDateApproved()
        {
            string dateApproved = Functions.cmm_date(this.DateApproved);

            if (string.IsNullOrEmpty(dateApproved))
            {
                dateApproved = "N/A";
            }

            return dateApproved;

        }
        public string WriteDateCompleted()
        {
            string dateCompleted = Functions.cmm_date(this.DateCompleted);

            if (string.IsNullOrEmpty(dateCompleted))
            {
                dateCompleted = "N/A";
            }

            return dateCompleted;

        }
        public string WriteCompletedBy()
        {
            string completedBy = "N/A";

            if (this.CompletedByID > 0)
            {
                CMM.Personnel personnel = new Personnel(this.CompletedByID);
                completedBy = personnel.Name;
            }
            

            return completedBy;

        }
        public string WriteDueDate()
        {
            string dueDate = Functions.cmm_date(this.DueDate);

            if (string.IsNullOrEmpty(dueDate))
            {
                dueDate = "N/A";
            }

            return dueDate;

        }
        public string WriteDaysTillDueDate()
        {
            string daysTillDueDate = "";
            string todaysDate = Functions.Today();              
            string dueDate = Functions.cmm_date(this.DueDate);

            if (string.IsNullOrEmpty(dueDate))
            {
                return "";
            }

            int dateDiff = Functions.cmm_dateDiff(dueDate, todaysDate);

            if (dateDiff == 0)
            {
                daysTillDueDate = " (Due Today)";
            }

            if (dateDiff == 1)
            {
                daysTillDueDate = " (Due Tomorrow)";
            }

            if (dateDiff > 1)
            {
                daysTillDueDate = " (Due in " + dateDiff + " days)";
            }


            if (dateDiff == -1)
            {
                daysTillDueDate = " (Due Yesterday)";
            }

            if (dateDiff < -1)
            {
                int adjustedDateDiff = dateDiff * (-1);

                daysTillDueDate = " (Was due " + adjustedDateDiff + " days ago)";
            }

            return daysTillDueDate;
        }
        public bool AllowAddFollowUps()
        {
            bool allowFollowUps = true;

            if (!string.IsNullOrEmpty(this.DateCompleted))
            {
                allowFollowUps = false;
            }
            return allowFollowUps;
        }
        public bool ShowMarkCompletedButton(int userID)
        {
            bool showMarkCompleted = false;

            //if it's already completed, don't show
            if (!string.IsNullOrEmpty(this.DateCompleted))
            {
                return false;
            }

            //if it's in approved status
            if (this.ActionPlanStatus == ActionPlan.ACTION_PLAN_STATUS_APPROVED)
            {
                //if it's the ResponsibleParty
                if (this.WhoID == userID)
                {
                    return true;
                }

                //the person that entered it
                if (this.AddedByUserID == userID)
                {
                    return true;

                }
            }

            return showMarkCompleted;
        }
        public bool ShowRevisionChangesText()
        {
            bool showText = false;


            if (!string.IsNullOrEmpty(this.RequestChangeText))
            {
                showText = true;

            }
            return showText;
        }
        public bool ShowCompletionNotesText()
        {
            bool showText = false;


            if (!string.IsNullOrEmpty(this.CompletionNotes))
            {
                showText = true;

            }
            return showText;
        }
        public bool AllowForEdit(int userID = 0, string userType = "")
        {
            bool allowEdit = false;

            //based on user
            if (userID > 0)
            {
                if (this.AddedByUserID == userID)
                {
                    allowEdit = true;

                }
                if (this.WhoID == userID) //response part
                {
                    allowEdit = true;
                }

                if (this.EVPPID == userID)
                {
                    allowEdit = true;
                }

                if (userType == "svpp")
                {
                    allowEdit = true;

                }
                if (userType == "evpp")
                {
                    allowEdit = true;

                }
            }
            switch (this.ActionPlanStatus)
            {
                case ActionPlan.ACTION_PLAN_STATUS_APPROVED:
                case ActionPlan.ACTION_PLAN_STATUS_COMPLETED:
                    allowEdit = false;
                    break;
            }

            

            return allowEdit;
        }
        public string WriteResponsibleParty(bool showEmail = false)
        {
            string responsibleParty = "";

            if (this.WhoID > 0)
            {
                Personnel personnel = new Personnel(this.WhoID);

                responsibleParty = personnel.Name;

                if (showEmail)
                {
                    responsibleParty += " (" + personnel.Email + ")";
                }
            }
            else
            {
                responsibleParty = this.WhoEmail;
            }


            return responsibleParty;

        }

        public string WriteFullActionPlan()
        {
            string fullWrite = "";
            CMM.Project cmmProject = new Project(this.ProjectID);
            CMM.ActionPlanFollowUp[] followUpList = this.GetFollowUp();

            //write out the project name
            fullWrite = "<h2>" + cmmProject.ClientProjectName() + "</h2>";

            fullWrite += "<ul>";
            fullWrite += "     <li><strong>Date Entered:</strong> " + this.WriteDateEntered();
            fullWrite += "          <ul>";
            fullWrite += "               <li><strong>Target Completion Date: </strong>" + this.WriteDueDate() + "</li>";
            fullWrite += "          </ul>";
            fullWrite += "      </li>";
            fullWrite += "     <li><strong>Entered By:</strong> " + this.WriteEnteredBy();
            fullWrite += "          <ul>";
            fullWrite += "             <li><strong>Who's Responsible: </strong>" + this.WriteResponsibleParty() + "</li>";
            fullWrite += "          </ul>";
            fullWrite += "      </li>";
            
            fullWrite += "     <li><strong>Status:</strong> " + this.WriteStatus() + "</li>";
            if (this.ActionPlanStatus == ActionPlan.ACTION_PLAN_STATUS_COMPLETED)
            {
                fullWrite += "     <li><strong>Date Completed:</strong> " + this.WriteDateCompleted() + "</li>";
            }
            fullWrite += "     <li><strong>Issue: </strong>" + CMM.Functions.cmm_text(this.IssueText);
            fullWrite += "          <ul>";
            fullWrite += "               <li><strong>Action: </strong>" + CMM.Functions.cmm_text(this.ActionText) + "</li>";
            fullWrite += "               <li><strong>Measurable: </strong>" + CMM.Functions.cmm_text(this.MeasurableText) + "</li>";
            fullWrite += "          </ul>"; //end of action
            fullWrite += "     </li>"; //end of issue
        
            if (followUpList.Length > 0)
            {
                fullWrite += "     <li><strong>Follow-Upds: </strong>";
                fullWrite += "     <ul>";
                for (int counter = 0; counter < followUpList.Length; counter++)
                {
                    CMM.ActionPlanFollowUp followUp = followUpList[counter];
                    fullWrite += "          <li>" + CMM.Functions.cmm_text(followUp.ActionPlanFollowUpText);
                    fullWrite += "               <ul>";
                    fullWrite += "                    <li><strong>Date Added: </strong>" + CMM.Functions.cmm_date(followUp.DateAdded) + "</li>";
                    fullWrite += "                    <li><strong>Added By: </strong>" + followUp.AddedBy + "</li>";
                    fullWrite += "               </ul>";
                    fullWrite += "          </li>";
                }


                fullWrite += "     </ul>";
                fullWrite += "     </li>";
            }
            fullWrite += "</ul>"; //the main

            return fullWrite;

        }
        public static string WriteFullActionPlan(int actionPlanID)
        {
            ActionPlan actionPlan = new ActionPlan(actionPlanID);

            return actionPlan.WriteFullActionPlan();
        }
        /*************************************************************************/


        /******************************************************************************************************/
        /* Permission */
        /******************************************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ActionPlan.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }

            #endregion
            
            
            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.ActionPlanAccess) || (personnel.ActionPlanAllAccess) || (personnel.ActionPlanAdminAccess))
            {
                return true;
            }           
            
            return false;
        }
        public static Project[] FullProjectList()
        {
            //this will load all the Reports
            string localFunction = "ActionPlan.FullProjectList";
            string salesOrderYear = GlobalSettings.GetValue(233);

            Project[] projectList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-full-project-list");
                data.AddParam("@SinceYear", salesOrderYear);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row);
                    projectList[counter].LoadSalesOrder();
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
            return projectList;
        }
        public static Project[] FullProjectListByPersonnel(CMM.Personnel personnel)
        {
            Project[] fullProjectList = FullProjectList();

            //get the list of stations that have access to
            Station[] stationPermissionList = StationPermissionList(personnel);
           
            //loop through each poroject and turn off filter
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;
            }

            //now loop through each project and see if the station matchtes
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];

                for (int stationCounter = 0; stationCounter < stationPermissionList.Length; stationCounter++)
                {
                    Station station = stationPermissionList[stationCounter];

                    if (station.StationID == project.salesOrder.StationID)
                    {
                        project.ShowRecord = true;
                        break;
                    }
                }                
            }


            Project[] filterProjectList = null;
            filterProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);
            return filterProjectList;


        }
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "ActionPlan_Process.FullStationList";
            string showSinceYear = GlobalSettings.GetValue(233);

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-full-station-list");
                data.AddParam("@SinceYear", showSinceYear);
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.ActionPlanAllAccess);

                   
            //return the list
            return filteredStationList;
        }
        public static DropDownData[] ProjectStationPermissionList(CMM.Personnel personnel, int stationID, ref bool deepDiveOnly)
        {
            Project[] fullProjectList = FullProjectList();
            Project[] filterProjectList = null;

            
            if ((stationID == CMM.Globals.MARKET_STUDY_STATION) && (!personnel.ActionPlanAllAccess) && (!personnel.AllAccess))
            {
                CMM.ConnectPermissions[] permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);

                for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
                {
                    Project project = fullProjectList[projectCounter];
                    project.FilterRecord = false;

                    for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
                    {
                        CMM.ConnectPermissions connectPermissions = permissionList[permissionCounter];
                        if (connectPermissions.ProjectID > 0)
                        {
                            if (connectPermissions.ProjectID == project.ProjectID)
                            {
                                project.FilterRecord = true;
                            }
                        }
                    }

                }

                fullProjectList = Array.FindAll(fullProjectList, x => x.FilterRecord == true);

            }
            else
            {
                fullProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.StationID == stationID);
            }

            //remove deep dives
            filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID != Globals.DEEP_DIVES);

            filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID != Globals.DEEP_DIVES);
            if (filterProjectList.Length == 0)
            {
                deepDiveOnly = true;
                filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID == Globals.DEEP_DIVES);
            }

            return Project.DropDownByClientName(filterProjectList, "-- Select Project--");
        }
        public static DropDownData[] ProjectFormatPermissionList(CMM.Personnel personnel, int formatID, ref bool deepDiveOnly)
        {
            //get the ufull projecdt list
            Project[] fullProjectList = FullProjectList();
            Project[] filterProjectList = null;

            //get their station list
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            //filter out the market

            //now loop through each project and 
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    if (project.salesOrder.StationID == station.StationID)
                    {
                        project.ShowRecord = true;
                    }
                }
            }

            fullProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);

            if (deepDiveOnly)
            {
                filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID == Globals.DEEP_DIVES);
            }
            else
            {
                filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID != Globals.DEEP_DIVES);
                if (filterProjectList.Length == 0)
                {
                    deepDiveOnly = true;
                    filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID == Globals.DEEP_DIVES);
                }
            }

            return Project.DropDownByClientName(filterProjectList, "-- Select Project --");
        }
        public static DropDownData[] ProjectMarketPermissionList(CMM.Personnel personnel, int marketID, ref bool deepDiveOnly)
        {
            //get the ufull projecdt list
            Project[] fullProjectList = FullProjectList();
            Project[] filterProjectList = null;

            //get their station list
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            //filter out the market

            //now loop through each project and 
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    if (project.salesOrder.StationID == station.StationID)
                    {
                        project.ShowRecord = true;
                    }
                }
            }

            fullProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);

            if (deepDiveOnly)
            {
                filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID == Globals.DEEP_DIVES);
            }
            else
            {
                filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID != Globals.DEEP_DIVES);
                if (filterProjectList.Length == 0)
                {
                    deepDiveOnly = true;
                    filterProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.ProjectTypeID == Globals.DEEP_DIVES);
                }
            }
            return Project.DropDownByClientName(filterProjectList, "-- Select Project --");
        }
        #endregion

        /******************************************************************************************************/
        /* Email Sending */
        /******************************************************************************************************/
        #region
        /***************************************************************************/
        /* these two are the user configured that sends out as EXCEL */
    

        /***************************************************************************/
        /***************************************************************************/
        public static string SendEmailsNow()
        {
            string localFunction = "Cmm.ActionPlan.SendEmailsNow";
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(50); //50 = AppID
            cmmProcessingApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return "";
            }

            //tag the starting process
            cmmProcessingApp.TagStartingProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process has started";
            cmmProcessingApp.UpdateProcessingLog();
            #endregion

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] list = new Personnel[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-email-list-to-send-now");
                dt = data.GetData(true, localFunction);
                list = new Personnel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Personnel();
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
                //test
                data.Dispose();
            }

            for (int recordCounter = 0; recordCounter < list.Length; recordCounter++)
            {
                Personnel personnel = list[recordCounter];
                if (personnel.ActionPlanDeliverySendNow)
                {
                   // ActionPlan.Excel.CreateMorningReport(personnel);
                    personnel.Update("ActionPlanDeliverySendNow", 0);
                    personnel.Update("ActionPlanDeliveryLastSent", "getdate()");
                }

            }

            //Close the processing log
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            return "";
        }
        /***************************************************************************/
        /***************************************************************************/








        /***************************************************************************/
        /***************************************************************************/
         
        /***************************************************************************/
        /***************************************************************************/
  
        public static ActionPlan[] FollowUpReminderList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlan[] list = new ActionPlan[0];
            int numDays = Functions.cmm_cint(GlobalSettings.GetValue(49));
            int counter = 0;
            string localFunction = "ActionPlan.FollowUpReminderList()";

            try
            {
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-follow-up-reminder-list");
                data.AddParam("@NumDaysAfterInitialEntry", numDays);
                dt = data.GetData(true, localFunction);
                list = new ActionPlan[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ActionPlan();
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
        public static string SendFollowUpToActionPlanInitialEntry()
        {
            string localFunction = "CMM.SendFollowUpToActionPlanInitialEntry()";

            //DJR - 7.20.18.  This is set to send out a X day email after initial Action Plan Entry (if no followup)
            //DJR - 12.03.19 Added the processing by Application functionality

            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(47); //47 = AppID
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                return "";
            }

            //tag the starting process
            cmmApp.TagStartingProcess();

            cmmApp.CurrentProcessingMessage = "Step 1 of 2:  Loading records from SQL Server";
            cmmApp.UpdateProcessingLog();
            #endregion

            try
            {
                ActionPlan[] list = FollowUpReminderList();
                int currentProjectID = 0;
                int totalRecordsSent = 0;
                int numDays = Functions.cmm_cint(GlobalSettings.GetValue(49));

                cmmApp.CurrentProcessingMessage = "Step 2 of 2:  Processing " + list.Length + " record(s)";
                cmmApp.UpdateProcessingLog();

               
                for (int recordCounter = 0; recordCounter < list.Length; recordCounter++)
                {
                    ActionPlan actionPlan = list[recordCounter];
                    Project project = new Project(actionPlan.ProjectID);
                    SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                    //only do fresh sales orders
                    if (currentProjectID != project.ProjectID)
                    {
                        Station station = new CMM.Station(salesOrder.StationID);
                        Personnel addedByPersonnel = new CMM.Personnel(actionPlan.AddedByUserID);

                        string programDirectorList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director", "id");
                        string programDirectorName = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director");
                        string[] personnelList = Functions.Split(programDirectorList);
                        string[] stationEVPPList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id"));

                        string emailList = "";

                        //get the email of the user who entered it
                        if (!string.IsNullOrEmpty(addedByPersonnel.Email))
                        {
                            emailList = addedByPersonnel.Email;
                        }

                        //get program directors
                        for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
                        {
                            int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                            Personnel personnel = new Personnel(personnelID);

                            if (!string.IsNullOrEmpty(personnel.Email))
                            {
                                if (!string.IsNullOrEmpty(emailList))
                                {
                                    emailList += ";";
                                }

                                emailList += personnel.Email;
                            }
                        }

                        //get evvp list
                        for (int personnelCounter = 0; personnelCounter < stationEVPPList.Length; personnelCounter++)
                        {
                            int personnelID = CMM.Functions.cmm_cint(stationEVPPList[personnelCounter]);
                            Personnel evpp = new Personnel(personnelID);

                            if (evpp.ActionPlanEVPPGetReminderEmails)
                            {
                                if (!string.IsNullOrEmpty(evpp.Email))
                                {
                                    if (!string.IsNullOrEmpty(emailList))
                                    {
                                        emailList += ";";
                                    }

                                    emailList += evpp.Email;
                                }
                            }


                        }

                        try
                        {
                            CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 75);
                            email.Message = Functions.cmm_replace(email.Message, "{ProgramDirector}", programDirectorName);
                            email.Message = Functions.cmm_replace(email.Message, "{PROJECT}", project.ClientProjectName());
                            email.Message = Functions.cmm_replace(email.Message, "{NUMDAYS}", numDays);
                            string tempLink = "<a href=\"" + Functions.WebsiteConnect() + "strategic-action-plan/strategic-action-plan-index.aspx.aspx?ActionPlanID=" + actionPlan.ActionPlanID + "\">Goto Action Plan</a>";
                            email.Message = Functions.cmm_replace(email.Message, "{ACTION_PLAN_LINK}", tempLink);
                            email.To = emailList;
                            email.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                            email.Send();
                            totalRecordsSent++;
                        }
                        catch (Exception ex)
                        {
                            Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                            log.AddNote("Error", ex.Message);
                            log.AddNote("Project", project.ProjectID);
                            log.sendEmail = true;
                            log.ErrorLog();
                            
                        }
                    }

                    currentProjectID = project.ProjectID;
                    actionPlan.Update("ReminderAlertSent", "getdate()");
                }
            }
            catch (Exception ex)
            {
                //tag the app as being finished
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Error: " + ex.Message;
                cmmApp.UpdateProcessingLog(true, false);
                return "";
            }



            //tag the app as being finished
            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed - Successfully";
            cmmApp.UpdateProcessingLog(true, true);

            return "";
        }
        #endregion

        public class Email
        {
            #region
            public string ProgramDirectorID = "";
            public string SVPPID = "";
            public string EVPPID = "";
            public int ResponsiblePartyID = 0;
            public ActionPlan ActionPlan = null;
            public Project CMMProject = null;

            public bool ValidRecord = false;

            public Email()
            {

            }
            #endregion

            /*************************************************************************/
            public static ActionPlan.Email[] InitializeList(int numRecords = 500)
            {
                ActionPlan.Email[] actionPlanEmailList = new ActionPlan.Email[500];

                for (int counter = 0; counter < actionPlanEmailList.Length; counter++)
                {
                    actionPlanEmailList[counter] = new ActionPlan.Email();
                    actionPlanEmailList[counter].ValidRecord = false;
                }

                return actionPlanEmailList;
            }
            public static ActionPlan.Email[] SetValidStatus(ActionPlan.Email[] actionPlanEmailList, bool validRecord)
            {
                for (int counter = 0; counter < actionPlanEmailList.Length; counter++ )
                {
                    ActionPlan.Email record = actionPlanEmailList[counter];
                    record.ValidRecord = validRecord;
                }

                return actionPlanEmailList;
            }
            public static ActionPlan.Email[] AssignSettings(Project[] projectList)
            {
                ActionPlan.Email[] recordList = new Email[projectList.Length];

                //intialize
                for (int counter = 0; counter < recordList.Length; counter++)
                {
                    recordList[counter] = new Email();
                    recordList[counter].ActionPlan = new ActionPlan();
                    recordList[counter].CMMProject = projectList[counter];
                }

                //now get the settings
                for (int counter = 0; counter < recordList.Length; counter++)
                {
                    ActionPlan.Email record = recordList[counter];

                    //get the station
                    CMM.Station cmmStation = new Station(record.CMMProject.SalesOrderInformation.StationID);

                    string programDirectorList = GetPersonnelID(cmmStation, "Program Director");
                    record.ProgramDirectorID = programDirectorList;

                    string svppList = GetPersonnelID(cmmStation, "SVPP");
                    record.SVPPID = svppList;

                    string evppList = GetPersonnelID(cmmStation, "EVPP");
                    record.EVPPID = evppList;
                }

                return recordList;


            }
            /*************************************************************************/

            /*************************************************************************/
            public static string GetPersonnelID(CMM.Station cmmStation, string jobTitle)
            {
                string personnelList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, jobTitle, "id");

                return personnelList;
            }
            public static int GetAlertNumDays(int alertNumber)
            {
                int alertNumDays = 0;

                switch (alertNumber)
                {
                    case 1: //Program Director -  alert 1
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(383));
                        break;
                    case 2: //program drector - alert 2
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(384));
                        break;
                    case 3: //program director - Alert 3
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(385));
                        break;
                    case 4://SVPP - Alert 4
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(386));
                        break;
                    case 5://SVPP - Alert 5
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(387));
                        break;
                    case 6://EVPP - Alert 6
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(388));
                        break;
                    case 7://Internal - Alert 7
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(389));
                        break;
                    case 8://Internal - Alert 8
                        alertNumDays = Functions.cmm_cint(GlobalSettings.GetValue(390));
                        break;
                }

                return alertNumDays;
            }
            public static int GetEmailTemplate(int alertNumber)
            {
                int emailTemplateID = 0;

                switch (alertNumber)
                {
                    case 1: //Program Director -  alert 1
                        emailTemplateID = 76;
                        break;
                    case 2: //program drector - alert 2
                        emailTemplateID = 324;
                        break;
                    case 3: //program director - Alert 3
                        emailTemplateID = 325;
                        break;
                    case 4: //svpp -  Alert 4
                        emailTemplateID = 321;
                        break;
                    case 5: //svpp -  Alert 5
                        emailTemplateID = 326;
                        break;
                    case 6: //EVPP -  Alert 6
                        emailTemplateID = 327;
                        break;
                    case 7: //Internal -  Alert 7
                        emailTemplateID = 322;
                        break;
                    case 8: //Internal -  Alert 8
                        emailTemplateID = 322;
                        break;

                }

                return emailTemplateID;
            }
            /*************************************************************************/


            /*************************************************************************/
            public static Project[] PresentationProjectList()
            {
                //this will load all the Reports
                string localFunction = "ActionPlan.PresentationProjectList";
                string salesOrderYear = GlobalSettings.GetValue(233);

                Project[] projectList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ActionPlan_Process";
                    data.AddParam("@Type", "action-plan-presentation-date-project-list");
                    data.AddParam("@SinceYear", salesOrderYear);
                    dt = data.GetData(true, localFunction);
                    projectList = new Project[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        projectList[counter] = new Project();
                        projectList[counter].LoadRecord(row);
                        projectList[counter].SalesOrderInformation.LoadRecord(row, localFunction);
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
                return projectList;
            }
            public static Project[] FilterOutProjectAlerts(Project[] projectList, int alertNumber, int numAlertDays)
            {
                string todaysDate = Functions.Today();
                bool demoTest = CMM.Functions.cmm_cbool(GlobalSettings.GetValue(381));

                //just get a filterd list
                Project[] filteredProjectList = Array.FindAll(projectList, x => x.ProjectID > 0);
                filteredProjectList = Project.InitializeValidRecord(projectList, false);

                for (int counter = 0; counter < filteredProjectList.Length; counter++)
                {
                    Project project = filteredProjectList[counter];
                    int projectTypeID = project.SalesOrderInformation.ProjectTypeID;
                    string actionPlanPresentationDate = Functions.cmm_date(project.SalesOrderInformation.ActionPlanTriggerDate); //1.23.26
                    string alertSentDate = "";

                    //figure out what alert we are looking at, and see if it's already been sent
                    switch (alertNumber)
                    {
                        case 1: //1 day
                            alertSentDate = CMM.Functions.cmm_date(project.ActionPlanAlertEmailSent1);
                            break;
                        case 2: //7 day
                            alertSentDate = CMM.Functions.cmm_date(project.ActionPlanAlertEmailSent2);
                            break;
                        case 3: //14 day
                            alertSentDate = CMM.Functions.cmm_date(project.ActionPlanAlertEmailSent3);
                            break;
                        case 4: //30 day
                            alertSentDate = CMM.Functions.cmm_date(project.ActionPlanAlertEmailSent4);
                            break;
                    }

                    //only if it's blank do we want to continue with that one
                    if ((string.IsNullOrEmpty(alertSentDate)) && (!string.IsNullOrEmpty(actionPlanPresentationDate)))
                    {
                        int dateDiff = Functions.cmm_dateDiff(todaysDate, actionPlanPresentationDate);

                        //if the number of days exceed the requirements 
                        if (dateDiff >= numAlertDays)
                        {
                            project.FilterRecord = true;
                        }
                    }


                }

                //filter out the records we want to keep
                filteredProjectList = Array.FindAll(filteredProjectList, x => x.FilterRecord);

                //update the alerts sent date
                for (int counter = 0; counter < filteredProjectList.Length; counter++)
                {
                    CMM.Project project = filteredProjectList[counter];

                    //if it's not a demo, then want to uipdate
                    if (!demoTest)
                    {
                        switch (alertNumber)
                        {
                            case 1: //1 day
                                project.Update("ActionPlanAlertEmailSent1", "getdate()");
                                break;
                            case 2: //7 day
                                project.Update("ActionPlanAlertEmailSent2", "getdate()");
                                break;
                            case 3: //21 day
                                project.Update("ActionPlanAlertEmailSent3", "getdate()");
                                break;                   
                        }
                    }
                }
                //return the list
                return filteredProjectList;
            }
            public static ActionPlan.Email[] FilterByUserType(ActionPlan.Email[] actionPlanEmailList, string userType, int userID)
            {
                //create a sepearate filter as to no hurt the maste list
                ActionPlan.Email[] filteredList = Array.FindAll(actionPlanEmailList, x => x.CMMProject.ProjectID > 0);

                //make sure they are all set to false
                filteredList = SetValidStatus(filteredList, false);

                //loop through and see which ones are for the user
                for (int counter = 0; counter < filteredList.Length; counter++)
                {
                    ActionPlan.Email record = filteredList[counter];
                    string userList = "";

                    switch (userType)
                    {
                        case "Program Director":
                            userList = record.ProgramDirectorID;
                            break;
                        case "EVPP":
                            userList = record.EVPPID;
                            break;
                        case "SVPP":
                            userList = record.SVPPID;
                            break;
                        case "Responsible Party":
                            userList = "";
                            break;
                    }

                    string[] userArray = Functions.Split(userList);

                    for (int arrayCounter = 0; arrayCounter < userArray.Length; arrayCounter++)
                    {
                        int arrayUserID = Functions.cmm_cint(userArray[arrayCounter]);
                        if ((arrayUserID > 0) && (arrayUserID == userID))
                        {
                            record.ValidRecord = true;
                        }
                    }
                }

                filteredList = Array.FindAll(filteredList, x => x.ValidRecord==true);


                return filteredList;

            }
            public static string GetUniqueList(ActionPlan.Email[] actionPlanEmailList, string userType)
            {
                string userList = "";

                for (int counter = 0; counter < actionPlanEmailList.Length; counter++)
                {
                    ActionPlan.Email record = actionPlanEmailList[counter];
                    string tempList = "";

                    switch (userType)
                    {
                        case "Program Director":
                            tempList = record.ProgramDirectorID;
                            break;
                        case "SVPP":
                            tempList = record.SVPPID;
                            break;
                        case "EVPP":
                            tempList = record.EVPPID;
                            break;
                    }

                    if (!string.IsNullOrEmpty(userList))
                    {
                        userList += ",";
                    }

                    userList += tempList;
                }

                //get unique list
                string uniqueList = Functions.RemoveDuplicates(userList);

                return uniqueList;
            }
            /*************************************************************************/


            /*************************************************************************/
            /*  EMAILS */
            /*************************************************************************/
            public static void SendEmails()
            {
                string todaysDate = Functions.Today();
                int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);
                bool demoTest = Functions.cmm_cbool(GlobalSettings.GetValue(381));

                //if it's thursday
                if (dayOfWeek == Globals.DAY_OF_WEEK_THURSDAY)
                {                
                    //subscription 211 - Internal Weekly
                    SendCMMWeeklyEmail(demoTest);
                }

                //let's send out the presentation emails
                SendPresentationAlertEmails(demoTest);

                //send out Entered Not Submitted Emails (daily)
                SendEnteredNotSubmitted();
            }
            /*************************************************************************/

            /*************************************************************************/
            public static string SendEnteredNotSubmitted()
            {
                //get list of action plans entered not submitted
                ActionPlan[] actionPlanList = ActionPlan.ListEnteredNotSubmitted7Days();

                if (actionPlanList.Length == 0)
                {
                    return "";
                }

                //now that we have the remaining list,
                //loop through and mark finalized
                int currentPersonnelID = 0;
                int currentProjectID = 0;
                for (int counter = 0; counter < actionPlanList.Length; counter++)
                {
                    CMM.ActionPlan actionPlan = actionPlanList[counter];

                    int personnelID = actionPlan.AddedByUserID;
                    int projectID = actionPlan.ProjectID;

                    if ((personnelID != currentPersonnelID) || (currentProjectID != projectID))
                    {
                        SendEnteredNotSubmitted(projectID, personnelID);

                    }

                    currentPersonnelID = personnelID;
                    currentProjectID = projectID;
                }

                return "success";
            }
            public static string SendEnteredNotSubmitted(int projectID, int personnelID)
            {
                //get the project information and the user information
                CMM.Project project = new CMM.Project(projectID);
                CMM.Personnel personnel = new Personnel(personnelID);

                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 339);
                cmmEmail.To = personnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT_NAME]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT_NAME]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }
            /*************************************************************************/

            public static string SendSubmitForApprovalEmailByProject(int projectID = 0, int personnelID = 0)
            {
                //get the project information and the user information
                CMM.Project project = new CMM.Project(projectID);
                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Personnel evppPersonnel = new Personnel();

                //get the evpp list (by id)
                string[] stationEVPPList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id"), ";");
                if (stationEVPPList.Length > 0)
                {
                    int evppID = CMM.Functions.cmm_cint(stationEVPPList[0]);
                    evppPersonnel = new Personnel(evppID);
                }

                //get list of all the ones for that project by that person that haven't been "Finalized"
                //and make the valid record is set
                ActionPlan[] actionPlanList = ActionPlan.ListEnteredNotSubmittedByUserByProject(projectID, personnelID);

                if (actionPlanList.Length == 0)
                {
                    return "";
                }

                //now that we have the remaining list,
                //loop through and mark finalized
                for (int counter = 0; counter < actionPlanList.Length; counter++)
                {
                    CMM.ActionPlan actionPlan = actionPlanList[counter];
                    actionPlan.Update("DateSubmittedForApproval", "getdate()");
                    actionPlan.Update("EVPPID", evppPersonnel.PersonnelID);
                    actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_SUBMITTED_NOT_APPROVED);

                    //set the last activity
                    actionPlan.SetLastActivity();
                }

                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 317);

                cmmEmail.To = evppPersonnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", evppPersonnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ENTERED_BY]", personnel.Name);

                string entryLink = GetEVPPLoginLink(projectID, evppPersonnel);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[APPROVAL_LINK]", entryLink);
                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }
            public static string SendSubmitForApprovalEmailBySpecificActionPlan(int actionPlanID = 0, int personnelID = 0)
            {
                //get the project information and the user information
                CMM.ActionPlan actionPlan = new CMM.ActionPlan(actionPlanID);
                CMM.Project project = new CMM.Project(actionPlan.ProjectID);
                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Personnel evppPersonnel = new Personnel();

                //get the evpp list (by id)
                string[] stationEVPPList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id"));
                if (stationEVPPList.Length > 0)
                {
                    int evppID = CMM.Functions.cmm_cint(stationEVPPList[0]);
                    evppPersonnel = new Personnel(evppID);
                }

                //get list of all the ones for that project by that person that haven't been "Finalized"
                //and make the valid record is set
                ActionPlan[] actionPlanList = ActionPlan.ListEnteredNotSubmittedByUserByProject(actionPlan.ProjectID, personnelID);

                //for this one, we want to filter out just the action plans
                actionPlanList = Array.FindAll(actionPlanList, x => x.ActionPlanID == actionPlanID);

                //if we don't have anything, nothing will happen
                if (actionPlanList.Length == 0)
                {
                    return "";
                }

                //Resubmitt
                actionPlan.Update("DateSubmittedForApproval", "getdate()");
                actionPlan.Update("ActionPlanStatus", ActionPlan.ACTION_PLAN_STATUS_SUBMITTED_NOT_APPROVED);

                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 318);

                cmmEmail.To = evppPersonnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[EVPP]", evppPersonnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ENTERED_BY]", personnel.Name);

                string entryLink = GetEVPPLoginLink(actionPlan.ProjectID, evppPersonnel);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[APPROVAL_LINK]", entryLink);
                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }

            public static string SendEVPPRemovalOfActionItem(int actionPlanID, int evppPersonnelID)
            {
                //get the project information and the user information
                CMM.ActionPlan actionPlan = new CMM.ActionPlan(actionPlanID);
                CMM.Project project = new CMM.Project(actionPlan.ProjectID);
                CMM.Personnel personnel = new Personnel(actionPlan.AddedByUserID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Personnel evppPersonnel = new Personnel(evppPersonnelID);


                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 331);

                cmmEmail.To = personnel.Email;
                cmmEmail.CC = evppPersonnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[EVPP]", evppPersonnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ACTION_ITEM]", actionPlan.IssueText);

                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }


            public static string SendEVPPRequestForChange(int actionPlanID)
            {
                //get the project information and the user information
                CMM.ActionPlan actionPlan = new CMM.ActionPlan(actionPlanID);
                CMM.Project project = new CMM.Project(actionPlan.ProjectID);
                CMM.Personnel personnel = new Personnel(actionPlan.WhoID);
                if (personnel.PersonnelID == 0)
                {
                    personnel = new Personnel(actionPlan.AddedByUserID);
                }
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Personnel evppPersonnel = new Personnel(actionPlan.EVPPID);


                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 337);

                cmmEmail.To = personnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[EVPP]", evppPersonnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ACTION_ITEM]", actionPlan.IssueText);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[REQUEST_FOR_CHANGE]", actionPlan.RequestChangeText);

                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }
            public static string SendEVPPRequestApproved(int actionPlanID)
            {
                //get the project information and the user information
                CMM.ActionPlan actionPlan = new CMM.ActionPlan(actionPlanID);
                CMM.Project project = new CMM.Project(actionPlan.ProjectID);
                CMM.Personnel personnel = new Personnel(actionPlan.WhoID);
                if (personnel.PersonnelID == 0)
                {
                    personnel = new Personnel(actionPlan.AddedByUserID);
                }
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Personnel evppPersonnel = new Personnel(actionPlan.EVPPID);


                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 338);

                cmmEmail.To = personnel.Email;
                cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[PROJECT]", project.ClientProjectName());
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[EVPP]", evppPersonnel.Name);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ACTION_ITEM]", actionPlan.IssueText);

                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();

                return "success";
            }


            /*************************************************************************/
            public static void SendCMMWeeklyEmail(bool demoTest)
            {

                //subscription 211 - Internal Weekly
                //verbiage 323
                string actionPlansSubmitted = "";
                string followUpsSubmitted = "";
                string overDueActionPlans = "";

                //this will run every Thursday Morning and will have a Subscription ID on who gets it
                //this is generally used by CMM

                //there will be one email for Submitted
                //those submitted in the past week
                CMM.ActionPlan[] listSubmittedThisWeek = CMM.ActionPlan.ListWeeklyNewSubmissions();
                if (listSubmittedThisWeek.Length == 0)
                {
                    actionPlansSubmitted = "No New Submissions";
                }
                else
                {
                    for (int counter=  0; counter < listSubmittedThisWeek.Length; counter++)
                    {
                        CMM.ActionPlan actionPlan = listSubmittedThisWeek[counter];

                        string writeActionPlan = actionPlan.WriteFullActionPlan();
                        writeActionPlan += "<hr>";

                        actionPlansSubmitted += writeActionPlan;

                        //update that it was sent
                        if (!demoTest)
                        {
                            //update the weekly reminder
                            actionPlan.Update("WeeklyReminderEmailSent", "getdate()");
                        }

                    }
                }


                //there will be one email for Deliqunets
                //not completed but overdue
                CMM.ActionPlan[] listOfOverDueRecords = CMM.ActionPlan.ListWeeklyOverdueActionPlans();
                if (listOfOverDueRecords.Length == 0)
                {
                    overDueActionPlans = "No Action Plans Overdue";
                }
                else
                {
                    for (int counter = 0; counter < listSubmittedThisWeek.Length; counter++)
                    {
                        CMM.ActionPlan actionPlan = listSubmittedThisWeek[counter];

                        string writeActionPlan = actionPlan.WriteFullActionPlan();
                        writeActionPlan += "<hr>";

                        overDueActionPlans += writeActionPlan;

                    }
                }

                //there will be one email for Follow-Ups
                //only follows that were added in the past week
                //only show project, issue, and followup (that one only)
                CMM.ActionPlanFollowUp[] listFollowUpThisWeek = CMM.ActionPlan.ListWeeklyNewFollowUpEntries();
                if (listFollowUpThisWeek.Length == 0)
                {
                    followUpsSubmitted = "No Follow Ups entered the past week";
                }
                else
                {
                    for (int counter = 0; counter < listFollowUpThisWeek.Length; counter++)
                    {
                        CMM.ActionPlanFollowUp actionPlanFollowUp = listFollowUpThisWeek[counter];

                        string writeFollowUp = actionPlanFollowUp.WriteFullFollowUp();
                        writeFollowUp += "<hr>";

                        followUpsSubmitted += writeFollowUp;


                        //update that it was sent
                        if (!demoTest)
                        {
                            //update the weekly reminder
                            actionPlanFollowUp.Update("WeeklyReminderEmailSent", "getdate()");
                        }
                    }
                }


                /********************************************************************/
                /* SEND EMAIL */
                /********************************************************************/
                #region
                //send an email to the EVPP
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 323);

                if (demoTest)
                {
                    cmmEmail.To = Globals.MASTER_EMAIL;
                }
                else
                {
                    cmmEmail.EmailRequestID = 211;
                }
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ACTION_PLAN_SUBMITTED_PAST_WEEK]", actionPlansSubmitted);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[FOLLOW_UPS_PAST_WEEK]", followUpsSubmitted);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[OVER_DUE_ACTION_PLANS]", overDueActionPlans);

                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NUM_SUBMITTED]", listSubmittedThisWeek.Length);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NUM_FOLLOW_UPS]", listFollowUpThisWeek.Length);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NUM_OVER_DUE]", listOfOverDueRecords.Length);

                
                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();
                #endregion

            }

            /*************************************************************************/
            public static CMM.Project[] IntranetAlertScreen()
            {
                int alertNumber = 8;

                //need to get a list of all the projects (just bring in the whole list and filter out)
                CMM.Project[] projectList = ActionPlan.Email.PresentationProjectList();

                //get the number of days for the alert
                int alertNumDays = GetAlertNumDays(alertNumber);

                //get a list of projects that match the requirements
                CMM.Project[] filteredProjectList = FilterOutProjectAlerts(projectList, alertNumber, alertNumDays);

                return filteredProjectList;
            }

            /*************************************************************************/
            public static void SendPresentationAlertEmails(bool demoTest)
            {
                string todaysDate = Functions.Today();
                int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);

                //need to get a list of all the projects (just bring in the whole list and filter out)
                CMM.Project[] projectList = ActionPlan.Email.PresentationProjectList();

                //EMAILS TO PD
                #region
                //one day after presentation date for for proejct types that have action plans
                SendPresentationAlertEmail(projectList, "Program Director", 1, "link", demoTest);

                //one week after presentation date if no action plans entered
                SendPresentationAlertEmail(projectList, "Program Director", 2, "link", demoTest);

                //two weeks after presentation date if no acton plans entered
                SendPresentationAlertEmail(projectList, "Program Director", 3, "link", demoTest);
                #endregion

                //EMAILS TO SVPP 
                #region
                //one week after presentation date if no action plans entered
                SendPresentationAlertEmail(projectList, "SVPP", 4, "link", demoTest);

                //one month after presentation date
                SendPresentationAlertEmail(projectList, "SVPP", 5, "link", demoTest);

                #endregion

                //EMAILS TO EVPP 
                #region
                //one month after presentation date
                SendPresentationAlertEmail(projectList, "EVPP", 6, "link", demoTest);
                #endregion

                //EMAILS TO Elizabeth
                #region
                if (dayOfWeek == Globals.DAY_OF_WEEK_MONDAY)
                {

                    //one week after presentation date if no action plans entered
                    SendPresentationAlertEmail(projectList, "Subscribe", 7, "link", demoTest);

                    //one month after presentation date
                    SendPresentationAlertEmail(projectList, "Subscribe", 8, "link", demoTest);
                }
                #endregion
            }
            public static void SendPresentationAlertEmail(Project[] projectList, string jobTitle, int alertNumber, string emailType, bool demoTest)
            {
                //get the number of days for the alert
                int alertNumDays = GetAlertNumDays(alertNumber);
                
                //if we have less than a day, then we aren't doing it
                if (alertNumDays <= 0)
                {
                    return;
                }

                //get a list of projects that match the requirements
                CMM.Project[] filteredProjectList = FilterOutProjectAlerts(projectList, alertNumber, alertNumDays);

                ActionPlan.Email[] actionPlanEmailList = AssignSettings(filteredProjectList);

                if (jobTitle == "Subscribe")
                {
                    SendPresentationAlertEmail(actionPlanEmailList, jobTitle, null, alertNumber, demoTest);
                }
                else
                {
                    //this will get a list of unique program directors
                    string userList = ActionPlan.Email.GetUniqueList(actionPlanEmailList, jobTitle);
                    string[] userArray = Functions.Split(userList);

                    for (int counter = 0; counter < userArray.Length; counter++)
                    {
                        int personnelID = Functions.cmm_cint(userArray[counter]);
                        if (personnelID > 0)
                        {
                            CMM.Personnel personnel = new Personnel(personnelID);

                            ActionPlan.Email[] filteredActionPlanEmailList = FilterByUserType(actionPlanEmailList, jobTitle, personnel.PersonnelID);

                            SendPresentationAlertEmail(filteredActionPlanEmailList, jobTitle, personnel, alertNumber, demoTest);

                            //if it's a demo, just sent one email per
                            if (demoTest)
                            {
                                break;

                            }
                        }
                    }
                }
               

            }
            public static void SendPresentationAlertEmail(ActionPlan.Email[] actionPlanEmailList, string jobTitle, Personnel personnel, int alertNumber, bool demoTest)
            {

                string projectLinkList = "";
                CMM.Email cmmEmail = null;

                //if we don't have anything to send, then we are done here
                if (actionPlanEmailList.Length == 0)
                {
                    return;
                }

                //build the project list
                for (int counter = 0; counter < actionPlanEmailList.Length; counter++)
                {
                    ActionPlan.Email record = actionPlanEmailList[counter];
                    int projectID = record.CMMProject.ProjectID;
                    string projectName = record.CMMProject.ClientProjectName();
                    string linkMessage = "";
                    string tempLinkList = "";

                    linkMessage = projectName + " (" + Functions.cmm_date(record.CMMProject.SalesOrderInformation.ActionPlanTriggerDate) + ")"; //1.23.26
                    switch (jobTitle)
                    {                       
                        case "Program Director":
                            tempLinkList = ActionPlan.GetUserLoginLink(projectID, personnel, linkMessage);
                            projectLinkList += tempLinkList + "<br>";
                            break;
                        default:
                            projectLinkList += linkMessage + "<br>";
                            break;
                    }
                }


                //based on the user type, build the email
                int emailTemplateID = GetEmailTemplate(alertNumber);
                switch (jobTitle)
                {
                    case "Program Director":
                        cmmEmail = new CMM.Email(CMM.Email.CONNECT, emailTemplateID);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[PROJECT_LIST]", projectLinkList);
                        cmmEmail.To = personnel.Email;
                        break;                    
                    case "Subscribe":
                        int numDays = GetAlertNumDays(alertNumber);
                        cmmEmail = new CMM.Email(CMM.Email.CONNECT, emailTemplateID);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[PROJECT_LIST]", projectLinkList);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NUM_DAY]", numDays);
                        cmmEmail.EmailRequestID = 210;
                        break;
                    default:
                        cmmEmail = new CMM.Email(CMM.Email.CONNECT, emailTemplateID);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[PROJECT_LIST]", projectLinkList);
                        cmmEmail.To = personnel.Email;
                        break;
                }


                //if we don't have anything, then don't send
                if (string.IsNullOrEmpty(cmmEmail.To) && (cmmEmail.EmailRequestID == 0))
                {
                    return;
                }

                //othersise, send away
                cmmEmail.CriticalMassMediaAppID = ActionPlan.CriticalMassMediaAppID;
                cmmEmail.Send();





            }
            /*************************************************************************/




        }
        public class Excel
        {
            public static string GetFullNamePath(int personnelID, string mainName = "")
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ActionPlan.CriticalMassMediaAppID);


                string fullPath = "";
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string excelFileName = "";
                    if (string.IsNullOrEmpty(mainName))
                    {
                        excelFileName = "Action_Plans";
                    }
                    else
                    {
                        excelFileName = "Action_Plans_" + CMM.Functions.cmm_replace(mainName, "-", "_");
                    }
                    excelFileName += "_" + Functions.DateTimeStamp() + ".xlsx";

                    fullPath = folderPath + excelFileName;

                }
                catch
                {
                }

                return fullPath;
            }

            public static string ActionPlanRecentUpdates(bool scheduledReport, ActionPlan actionPlan, Personnel personnel, Station station, Project project, string logInformation, bool firstRecord)
            {
                string todaysDate = Functions.Today();
                string lastSentDate = personnel.ActionPlanDeliveryLastSent;

                if (!scheduledReport)
                {
                    return logInformation;
                }

                //if we don't have a last sent date,
                //then it will use it as the first day of the previosu month 
                if (string.IsNullOrEmpty(lastSentDate))
                {
                    lastSentDate = Functions.cmm_firstDayOfMonth(todaysDate);
                    lastSentDate = Functions.DateAdd(lastSentDate, "month", -1);
                }

                //see if the most recent record is entered since the last sent date
                int dateDiff = Functions.cmm_dateDiff(actionPlan.DateAdded, lastSentDate, "d");
                if (dateDiff >= 0)
                {
                    string writeInformation = "";

                    if (firstRecord)
                    {
                        writeInformation = "<strong>NEW ACTION ITEMS FOR " + Functions.UpperCase(project.ClientProjectName()) + "</strong><br>";
                    }
                    writeInformation += "ACTION ITEM<br>";
                    writeInformation += "<em>Date Added: " + Functions.cmm_date(actionPlan.DateAdded) + "</em><br>";
                   // writeInformation += CMM.Functions.cmm_text(actionPlan.ActionPlanText) + "<br>";
                    if (!string.IsNullOrEmpty(logInformation))
                    {
                        logInformation += "<hr><br>";
                    }

                    logInformation += writeInformation;
                }

                return logInformation;

            }
            public static string ActionPlanFollupRecentUpdates(bool scheduledReport, ActionPlan actionPlan, ActionPlanFollowUp actionPlanFollowUp,   Personnel personnel, Station station, Project project, string logInformation)
            {
                string todaysDate = Functions.Today();
                string lastSentDate = personnel.ActionPlanDeliveryLastSent;

                if (!scheduledReport)
                {
                    return logInformation;
                }

                //if we don't have a last sent date,
                //then it will use it as the first day of the previosu month 
                if (string.IsNullOrEmpty(lastSentDate))
                {
                    lastSentDate = Functions.cmm_firstDayOfMonth(todaysDate);
                    lastSentDate = Functions.DateAdd(lastSentDate, "month", -1);
                }

                //see if the most recent record is entered since the last sent date
                int dateDiff = Functions.cmm_dateDiff(actionPlanFollowUp.DateAdded, lastSentDate, "d");
                if (dateDiff >= 0)
                {
                    string writeInformation = "";

                    writeInformation = "<strong>NEW FOLLOW-UP FOR " + Functions.UpperCase(project.ClientProjectName()) + "</strong><br>";
                    writeInformation += "<strong><em>Action Plan</em></strong><br>";
                   // writeInformation += CMM.Functions.cmm_text(actionPlan.ActionPlanText) + "<br>";
                    writeInformation += "<strong><em>Follow-Up</em></strong><br>";
                    writeInformation += "<em>Date Added: " + Functions.cmm_date(actionPlanFollowUp.DateAdded) + "</em><br>";
                    writeInformation += CMM.Functions.cmm_text(actionPlanFollowUp.ActionPlanFollowUpText) + "<br>";


                    if (!string.IsNullOrEmpty(logInformation))
                    {
                        logInformation += "<br><hr>";
                    }

                    logInformation += writeInformation;
                }

                return logInformation;

            }
            public static string ActionPlanFollupReminderRecentUpdates(bool scheduledReport, ActionPlan actionPlan, Personnel personnel, Station station, Project project, string logInformation)
            {
                string todaysDate = Functions.Today();
                string lastSentDate = personnel.ActionPlanDeliveryLastSent;
                int numDaysFollowUP = Functions.cmm_cint(GlobalSettings.GetValue(49));


                if (!scheduledReport)
                {
                    return logInformation;
                }

                //if we don't have a last sent date,
                //then it will use it as the first day of the previosu month 
                if (string.IsNullOrEmpty(lastSentDate))
                {
                    lastSentDate = Functions.cmm_firstDayOfMonth(todaysDate);
                    lastSentDate = Functions.DateAdd(lastSentDate, "month", -1);
                }


                string followUpDate = Functions.DateAdd(actionPlan.DateAdded, "d", numDaysFollowUP);

                //see if the most recent record is entered since the last sent date
                int dateDiff = Functions.cmm_dateDiff(followUpDate, lastSentDate, "d");
                if (dateDiff >= 0)
                {
                    string writeInformation = "";

                    writeInformation = "<strong>FOLLOWUP PAST DUE FOR " + Functions.UpperCase(project.ClientProjectName()) + "</strong><br>";
                    writeInformation += "<strong><em>Action Plan</em></strong><br>";
                   // writeInformation += CMM.Functions.cmm_text(actionPlan.ActionPlanText) + "<br>";
                    writeInformation += "<em>Date Added: " + Functions.cmm_date(actionPlan.DateAdded) + "</em><br>";


                    if (!string.IsNullOrEmpty(logInformation))
                    {
                        logInformation += "<br><hr>";
                    }

                    logInformation += writeInformation;
                }

                return logInformation;

            }

     

            public static FileDownloadLog CreateExcelFile(int userID, ActionPlan[] actionPlanList, int projectID = 0)
            {
                //get the app help list
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ActionPlan.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                //get the user who's getting the email
                CMM.Personnel personnel = new Personnel(userID);
                
                
                //initialize variables
                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

                //create the file name and download id and lable (specific if a projecT)
                #region
                string mainName = "";
                if (projectID > 0)
                {
                    CMM.Project project = new CMM.Project(projectID);
                    mainName = project.ClientProjectName();
                }
                string fullFileName = CMM.ActionPlan.Excel.GetFullNamePath(userID, mainName);
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFileName, false);

                string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
                fileDownloadLog = CMM.FileDownloadLog.Add(userID); ;
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.ActionPlan.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileName);
                #endregion


                //build the header column
                #region              
                int columnIndex = -1;

                //if we don't have a specific project, then add the project column
                if (projectID == 0)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3755, false), "market"); //market

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3756, false), "station"); //station

                    columnIndex++;
                    cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3711, false), "project");
                }


                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3637, false), "text", 400); //issue

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3638, false), "text", 400); //action

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3639, false), "text", 400); //measureable
                
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3640, false), "text", 150); //responsible part

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3641, false), "Date", 80); //Target Completion Date

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3698, false), "text", 145); //status

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3641, false), "Date", 80); //due entered

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3754, false), "Name", 150); //entered by

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3709, false), "Date", 80); //date sent for approval

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3705, false), "Date", 80); //date approved

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3738, false), "Date", 80); //date completed

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3760, false), "Date", 400); //Completion Notes

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3712, false), "number", 50); //number of followuups


                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up Added By", "name", 150);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up Date", "date", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up", "", 400);
                #endregion


                int rowCounter = 0;
                for (int counter = 0; counter < actionPlanList.Length; counter++)
                {
                    CMM.ActionPlan actionPlan = actionPlanList[counter];
                    CMM.ActionPlanFollowUp[] followUpList = actionPlan.GetFollowUp();

                    rowCounter++;
                    columnIndex = -1;

                    if (projectID == 0)
                    {
                        CMM.Project project = new Project(actionPlan.ProjectID);
                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                        CMM.Station station = new CMM.Station(salesOrder.StationID);
                        CMM.Market market = new CMM.Market(station.MarketID);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, market.MarketName, "market");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, station.StationName, "station");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, project.ClientProjectName(), "Project");
                    }

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, actionPlan.IssueText, "text"); //issuse

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, actionPlan.ActionText, "text"); //action

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, actionPlan.MeasurableText, "text"); //action

                    columnIndex++;
                    string responsibleParty = actionPlan.WriteResponsibleParty();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, responsibleParty, "text"); //responsible party

                    columnIndex++;
                    string dueDate = actionPlan.WriteDueDate();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, dueDate, "date"); //Target Completion Date

                    columnIndex++;
                    string status = actionPlan.WriteStatus();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, status, ""); //status

                    columnIndex++;
                    string dateEntered = actionPlan.WriteDateEntered();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, dateEntered, "date"); //date entered

                    columnIndex++;
                    string enteredBy = actionPlan.WriteEnteredBy();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, enteredBy, "name"); //entered by

                    columnIndex++;
                    string dateSubmitted = actionPlan.WriteDateSubmitted();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, dateSubmitted, "date"); //date submitted

                    columnIndex++;
                    string dateApproved = actionPlan.WriteDateApproved();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, dateApproved, "date"); //date approved

                    columnIndex++;
                    string dateCompleted = actionPlan.WriteDateCompleted();
                    cmmExcel.WriteCellData(rowCounter, columnIndex, dateCompleted, "date"); //date completed


                    columnIndex++;
                    string completionNotes = actionPlan.CompletionNotes;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, completionNotes, "text"); //completion notes

                    columnIndex++;
                    int numFollowUps = followUpList.Length;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, numFollowUps, "number"); //# Followups

                    columnIndex++;
                    string followUpName = "Coming";
                    cmmExcel.WriteCellData(rowCounter, columnIndex, followUpName, "text"); //follow added by name

                    columnIndex++;
                    string followUpDateEntered = "N/A";
                    cmmExcel.WriteCellData(rowCounter, columnIndex, followUpDateEntered, "date"); //followup date

                    columnIndex++;
                    string followUpText = "";
                    cmmExcel.WriteCellData(rowCounter, columnIndex, followUpText, "text"); //followup text
                }

                //set the filter
                cmmExcel.SetFilter(0, rowCounter + 1, 0, columnIndex + 1);

                cmmExcel.Save();

                return fileDownloadLog;


            }
        }
    }
    public class ActionPlanFollowUp
    {      
        /******************************************************************************************************/
        private int MasterTableID = 72;
        /******************************************************************************************************/

        //fields in db
        /******************************************************************************************************/
        public int ActionPlanFollowUpID = 0;
        public int ActionPlanID = 0;
        public string ActionPlanFollowUpText = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public string AlertEmailSent = "";
        public string WeeklyReminderEmailSent = "";

        //temp variables used for updating from connect
        public int PersonnelID = 0;
        /******************************************************************************************************/

        /******************************************************************************************************/
        #region
        public ActionPlanFollowUp() { }
        public ActionPlanFollowUp(int actionPlanFollowUpID)
        {
            string localFunction = "ActionPlanFollowUp()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-followup-information");
                data.AddParam("@ActionPlanFollowUpID", actionPlanFollowUpID);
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
        public void LoadRecord(DataRow row, string fuction)        
        {
            string localFunction = "ActionPlanFollowUp.LoadRecord(" + fuction + ")";
            try
            {
                this.ActionPlanFollowUpID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanFollowUpID", fuction));
                this.ActionPlanID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanID", fuction));
                this.ActionPlanFollowUpText = DatabaseConnect.DataRowField(row, "ActionPlanFollowUpText", fuction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", fuction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", fuction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", fuction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", fuction);
                this.AlertEmailSent = DatabaseConnect.DataRowField(row, "AlertEmailSent", fuction);
                this.WeeklyReminderEmailSent = DatabaseConnect.DataRowField(row, "WeeklyReminderEmailSent", fuction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /******************************************************************************************************/

        /******************************************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ActionPlanFollowUpID, fieldValue);
        }
        public static string Update(int actionPlanFollowUpID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ActionPlanFollowUp actionPlanFollowUp = new ActionPlanFollowUp(actionPlanFollowUpID);
            actionPlanFollowUp.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ActionPlanFollowUp.Add()";

            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ActionPlanFollowUpText))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text for the Action Plan");
            }

            Personnel personnel = new CMM.Personnel(this.PersonnelID);

            try
            {
                
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-followup-add");
                data.AddParam("@ActionPlanID", this.ActionPlanID);
                data.AddParam("@UserName", personnel.Name);
                this.ActionPlanFollowUpID = data.NewID(true);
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
           

            if (this.ActionPlanFollowUpID > 0)
            {
                this.Update("ActionPlanFollowUpText", this.ActionPlanFollowUpText);
                  this.Update("AlertEmailSent", this.AlertEmailSent);
                return CMM.JSON.jsonWrite(true, this.ActionPlanFollowUpID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the Action Plan");

            }


        }
        public string Update()
        {
            this.Update("ActionPlanFollowUpText", this.ActionPlanFollowUpText);
            return CMM.JSON.jsonWrite(true, this.ActionPlanFollowUpID.ToString());

        }       
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion
        /******************************************************************************************************/

        /******************************************************************************************************/
        /******************************************************************************************************/
        public string WriteDateAdded()
        {
            string dateAdded = "";

            dateAdded = Functions.cmm_date(this.DateAdded);
            return dateAdded;
        }

        public string WriteEnteredBy()
        {
            string enteredBy = "";

            enteredBy = this.AddedBy;
            return enteredBy;
        }

        public string WriteFollowUpText()
        {
            string followUpText = "";

            followUpText = CMM.Functions.cmm_text(this.ActionPlanFollowUpText);
            return followUpText;
        }
        /******************************************************************************************************/

        public static ActionPlanFollowUp[] List(int actionPlanID)
        {
            string localFunction = "ActionPlanFollowUp.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActionPlanFollowUp[] theList = new ActionPlanFollowUp[0];

            try
            {
                
                data.StoredProcedure = "ActionPlan_Process";
                data.AddParam("@Type", "action-plan-followup-list");
                data.AddParam("@ActionPlanID", actionPlanID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ActionPlanFollowUp[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ActionPlanFollowUp();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
                data.Dispose();
            }

            return theList;

        }
        public string WriteFullFollowUp()
        {
            string fullWrite = "";
            CMM.ActionPlan actionPlan = new ActionPlan(this.ActionPlanID);
            CMM.Project cmmProject = new Project(actionPlan.ProjectID);

            //write out the project name
            fullWrite = "<h2>" + cmmProject.ClientProjectName() + " - Follow Up</h2>";

            fullWrite += "<ul>";
            fullWrite += "     <li><strong>Date Entered:</strong> " + this.WriteDateAdded() + "</li>";
            fullWrite += "     <li><strong>Entered By:</strong> " + this.WriteEnteredBy() + "</li>";
            fullWrite += "     <li><strong>Follow-Up Text: </strong>" + this.WriteFollowUpText() + "</li>";
            fullWrite += "</ul>"; //end of issue

            return fullWrite;

        }
        /******************************************************************************************************/
    }
}
