
using Renci.SshNet.Common;
using System;
using System.Data;
using System.Runtime.Serialization;
using static CMM.AudienceDefinition;

namespace CMM
{

    public class UserSurvey
    {

        /**************************************************************************/
        public const int MasterTableID = 38;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int UserSurveyID = 0;
        public string DateStarted = null;
        public int UserID = 0;
        public int ProjectID = 0;
        public int SurveyPanelID = 0;
        public string SurveyPanelUserID = "";
        public string SurveyPanelTag1 = "";
        public string SurveyPanelTag2 = "";
        public string SurveyPanelTag3 = "";
        public string SurveyPanelTag4 = "";
        public string SurveyPanelTag5 = "";
        public int SurveyBrowserTypeID = 0;
        public int SurveyLanguage = 0;
        public int SurveyUserMarketID = 0;
        public int SurveyZipMarketID = 0;
        public string SurveyEmail = "";
        public int AudioCheckTimes = 0;
        public int SurveyPercentComplete = 0;
        public string FinalStatus = "";
        public string FinalStatusDate = null;
        public bool WalkThrough = false;
        public string LastQuestionDate = null;
        public int NumHooks = 0;
        public string Notes = "";
        public string RedirectLink = "";
        public string QuotasReprocessedFinalStatus = "";
        public string QuestionOrder = "";
        public int LinkType = 0;
        public int MessageID = 0;
        public string MessageViewed = null;
        public int SurveyAge = 0;
        public int SurveyRace = 0;
        public int SurveySex = 0;
        public string SurveyZip = "";
        public string SurveyVariable = "";
        public int SurveyCompletionLengthMins = 0;
        //dion_Delete public string RespondentMessage = "";
        //dion_delete public string RespondentMessageRead = "";
        public int WalkThroughBy = 0;
        public int ParentUserSurveyID = 0;
        public string SurveyCounty = "";
        public Boolean FinalStatusRedirect = false;
        public Boolean ShowDoneButton = false;
        public bool WalkThroughShowOptionValues = false;
        public bool DontUseInAudienceDefinitions = false; //FID: 7149
        /* Used For FGP */
        public int ScreenNameImageID = 0;
        public int ScreenNameID = 0;
        public int RoomID = 0;
        public int LastSurveyQuestionID = 0;
        public string ValidationCode = ""; //used for FGP

        public string ValidationDate = ""; //used for FGP
        public string InviteEmailSent = "";//used for FGP
        public string InviteEmailSentMessage = "";
        public bool OverRideSurveyRoomClosed = false;
        public bool ByPassVerisoul = false;///11.11.26
        public int ScreenSize = 0;

        public bool HideRecord = false; //used for FGP
        public string FirstName = ""; //used for FGP
        public string InviteReminderSent = "";//used for FGP
        public bool IgnoreProfileValidation = false;//used for FGP
        public int QualifierUserSurveyID = 0;
        public int MODGuideUserSurveyID = 0;
        public string LastActivityTime = "";
        public int TotalPosts = 0;
        public string LastPost = "";
        public int TotalSessionsPosted = 0;
        public int TotalSessionsCompleted = 0;
        public bool FocusGroupStatsShowRecord = false;
        public bool FocusGroupDuplicateRecord = false;
        public bool FocusGroupValidRecord = true;
        public string DateRemoved = "";
        public int MergeUserSurveyID = 0;

        public string MODGuideValidationLink = ""; //this is not a database field
                                                   //_delete   public string MODGuideEntryLink = ""; //this is not a database field


        //verisoul stuff - 7.10.26
        public string VerisoulResult = "";
        public string VerisoulSessionID = "";

        //non-db
        public string WalkThroughByName = "";
        public bool validRecord = false;
        private string _userSurveyID1 = "";
        private string _userSurveyID2 = "";

        //non-db FGP
        public bool ValidRecord = true;
        public string ValidRecordErrorMessage = "";
        public string HeatMapFile = "";
        public FocusGroupSessions[] FocusGroupSession = null;
        public string UserTag = "";

        //non-dp AudienceDefinition Processing
        public UserSurvey QualifierUserSurvey = null;


        //this is used for walkthroughs
        public string WalkthroughRedirectLink = "";
        /***********************************/

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        public string UserSurveyID1
        {
            get
            {
                if (string.IsNullOrEmpty(_userSurveyID1))
                {
                    _userSurveyID1 = Hashcode.EncodeValue(this.UserSurveyID);

                }

                return _userSurveyID1;
            }
            set { _userSurveyID1 = value; }
        }
        public string UserSurveyID2
        {
            get
            {
                if (string.IsNullOrEmpty(_userSurveyID2))
                {
                    _userSurveyID2 = Hashcode.EncodeValueSecondValue(this.UserSurveyID, this.UserSurveyID1);
                }

                return _userSurveyID2;
            }
            set { _userSurveyID2 = value; }
        }
        public SurveyQuestion[] SurveyQuestion = null;
        public UserSurveyData[] Data = null;
        public UserSurveyHookData[] HookData = null;
        public UserSurvey.QuotaList[] Quotas = null;
        public bool userLoaded = false;
        private string _finalStatusDescription = "";
        private string _referenceCode = "";
        public Boolean WalkThroughHide = false;
        public string FinalStatusDescription
        {
            get
            {
                Disposition _disp = new Disposition(this.FinalStatus);

                _finalStatusDescription = _disp.Description;
                return _finalStatusDescription;
            }
            set { _finalStatusDescription = value; }
        }
        public string ReferenceCode
        {
            get
            {
                _referenceCode = Functions.cmm_leadingZeros(this.SurveyPanelID, 3) + "-" + this.ProjectID + "-" + this.UserSurveyID;
                return _referenceCode;
            }
            set
            {
                _referenceCode = value;
            }
        }

        //used for downloading data
        public bool DownloadData = true;
        public string SurveyUserMarketName = "";
        public string SurveyPanel = "";
        public string SurveyZipMarketName = "";
        public bool FilteredRecord = true;  //data analysis
        public double SurveyPanelCost = 0;


        //Entry Links
        public string SurveyEntryLink = "";
        public string CopySurveyEntryLink = "";


        //verisoul
        public CMM.SessionAuthenticateResponse sessionAuthenticateResponse = new SessionAuthenticateResponse();

        //for processing
        public double WeightValue = 1;

        #endregion

        #region

        public UserSurvey()
        {
        }
        public UserSurvey(long userSurveyID)
        {
            this.Load(userSurveyID);
        }

        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************


        public void Load(long userSurveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@Type", "usersurvey-information");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, "Function UserSurvey.Load");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "CMM.UserSurvey.Load");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurvey.Load", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", userSurveyID);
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
        public void LoadRecord(DataRow row, string function, string extraFields = "")
        {
            try
            {
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", function));
                this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", function));
                this.DateStarted = DatabaseConnect.DataRowField(row, "DateStarted", function);
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", function));
                this.SurveyPanelUserID = DatabaseConnect.DataRowField(row, "SurveyPanelUserID", function);
                this.SurveyPanelTag1 = DatabaseConnect.DataRowField(row, "SurveyPanelTag1", function);
                this.SurveyPanelTag2 = DatabaseConnect.DataRowField(row, "SurveyPanelTag2", function);
                this.SurveyPanelTag3 = DatabaseConnect.DataRowField(row, "SurveyPanelTag3", function);
                this.SurveyPanelTag4 = DatabaseConnect.DataRowField(row, "SurveyPanelTag4", function);
                this.SurveyPanelTag5 = DatabaseConnect.DataRowField(row, "SurveyPanelTag5", function);

                this.SurveyBrowserTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBrowserTypeID", function));
                this.SurveyLanguage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyLanguage", function));
                this.SurveyUserMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyUserMarketID", function));
                this.SurveyZipMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyZipMarketID", function));
                this.SurveyEmail = DatabaseConnect.DataRowField(row, "SurveyEmail", function);
                this.SurveyVariable = DatabaseConnect.DataRowField(row, "SurveyVariable", function);

                this.VerisoulSessionID = DatabaseConnect.DataRowField(row, "VerisoulSessionID", function);
                this.VerisoulResult = DatabaseConnect.DataRowField(row, "VerisoulResult", function);


                this.SurveyPercentComplete = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPercentComplete", function));
                this.AudioCheckTimes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AudioCheckTimes", function));
                this.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", function);
                this.FinalStatusDate = DatabaseConnect.DataRowField(row, "FinalStatusDate", function);
                this.WalkThrough = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WalkThrough", function));
                this.LastQuestionDate = DatabaseConnect.DataRowField(row, "LastQuestionDate", function);
                this.NumHooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumHooks", function));
                this.RedirectLink = DatabaseConnect.DataRowField(row, "RedirectLink", function);
                this.QuotasReprocessedFinalStatus = DatabaseConnect.DataRowField(row, "QuotasReprocessedFinalStatus", function);
                this.QuestionOrder = DatabaseConnect.DataRowField(row, "QuestionOrder", function);
                this.LinkType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LinkType", function));
                this.MessageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MessageID", function));
                this.MessageViewed = DatabaseConnect.DataRowField(row, "MessageViewed", function);
                this.WalkThroughHide = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WalkThroughHide", function));
                this.SurveyAge = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAge", function));
                this.SurveyRace = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRace", function));
                this.SurveySex = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveySex", function));
                this.SurveyZip = DatabaseConnect.DataRowField(row, "SurveyZip", function);
                this.SurveyCompletionLengthMins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyCompletionLengthMins", function));
                this.WalkThroughBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WalkThroughBy", function));
                this.ParentUserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ParentUserSurveyID", function));
                this.FinalStatusRedirect = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FinalStatusRedirect", function));
                this.SurveyCounty = DatabaseConnect.DataRowField(row, "SurveyCounty", function);
                this.ShowDoneButton = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowDoneButton", function));
                this.ScreenNameImageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameImageID", function));
                this.ScreenNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameID", function));
                this.RoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RoomID", function));
                this.LastSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LastSurveyQuestionID", function));
                //   this.UserSurveyID1 = Hashcode.EncodeValue(this.UserSurveyID);
                //this.UserSurveyID2 = Hashcode.EncodeValueSecondValue(this.UserSurveyID, this.UserSurveyID1);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);

                //these two are updated when creating the child
                this.MODGuideUserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MODGuideUserSurveyID", function));
                this.QualifierUserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QualifierUserSurveyID", function));
                this.ValidationCode = DatabaseConnect.DataRowField(row, "ValidationCode", function);
                this.LastActivityTime = DatabaseConnect.DataRowField(row, "LastActivityTime", function);

                this.ValidationDate = DatabaseConnect.DataRowField(row, "ValidationDate", function);
                this.InviteEmailSent = DatabaseConnect.DataRowField(row, "InviteEmailSent", function);
                this.InviteEmailSentMessage = DatabaseConnect.DataRowField(row, "InviteEmailSentMessage", function);
                this.OverRideSurveyRoomClosed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OverRideSurveyRoomClosed", function));
                this.ByPassVerisoul = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ByPassVerisoul", function));
                this.InviteReminderSent = DatabaseConnect.DataRowField(row, "InviteReminderSent", function);
                this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", function));
                this.IgnoreProfileValidation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreProfileValidation", function));
                this.FirstName = DatabaseConnect.DataRowField(row, "FirstName", function);
                this.WalkThroughShowOptionValues = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WalkThroughShowOptionValues", function));
                this.DontUseInAudienceDefinitions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontUseInAudienceDefinitions", function));
                this.ScreenSize = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenSize", function));
                this.MergeUserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MergeUserSurveyID", function));
                //090818    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                if (!string.IsNullOrEmpty(extraFields))
                {
                    string[] extraFieldsList = Functions.Split(extraFields, ",");

                    for (int counter = 0; counter < extraFieldsList.Length; counter++)
                    {
                        switch (extraFieldsList[counter])
                        {
                            case "SurveyPanel":
                                this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", function);
                                break;
                        }
                    }
                }

                this.UpdateValidationCode();
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("UserSurvey.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public string Get(string fieldName)
        {
            return CMM.Data.GetData(UserSurvey.MasterTableID, fieldName, this.UserSurveyID);
        }

        public void SplitOutData(Project project)
        {

            int numRecords = 0;
            for (int counter = 0; counter < project.UserData.Length; counter++)
            {
                if (project.UserData[counter].UserSurveyID == this.UserSurveyID)
                {
                    numRecords++;
                }
            }

            this.Data = Array.FindAll(project.UserData, x => x.UserSurveyID == this.UserSurveyID);

        }


        public void LoadDataPartial(DataRow row, string function, string extraFields = "")
        {
            try
            {
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", function));
                this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", function));
                this.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", function);
                this.FinalStatusDate = DatabaseConnect.DataRowField(row, "FinalStatusDate", function);
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("UserSurvey.LoadDataPartial", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }


        public void LoadQuotas()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.UserSurvey.QuotaList[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "UserSurveyQuotas_Process";
                data.AddParam("@Type", "usersurvey-quota-list");
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                dt = data.GetData(true, "UserSurvey.LoadQuotas");
                list = new CMM.UserSurvey.QuotaList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.UserSurvey.QuotaList();
                    list[counter].LoadRecord(row, "CMM.UserSurvey.LoadQuotas");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurvey.LoadQuotas", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", this.UserSurveyID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            this.Quotas = list;
        }

        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false, bool ignoreExtras = false)
        {
            CMM.Data.UpdateField(UserSurvey.MasterTableID, fieldName, this.UserSurveyID, fieldValue, trackChanges);

            if (!ignoreExtras)
            {
                switch (fieldName)
                {
                    case "FinalStatusDate":
                        if (string.IsNullOrEmpty(fieldValue.ToString()))
                        {
                            this.Update("FinalStatus", "", true, true);
                            this.Update("RedirectLink", "", true, true);
                            this.FinalStatus = "";
                            this.RedirectLink = "";
                        }
                        break;
                    case "FinalStatus":
                        if (string.IsNullOrEmpty(fieldValue.ToString()))
                        {
                            this.Update("FinalStatusDate", "", true, true);
                            this.Update("RedirectLink", "", true, true);
                            this.FinalStatusDate = null;
                            this.RedirectLink = "";
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(Functions.cmm_date(this.FinalStatusDate)))
                            {
                                this.Update("FinalStatusDate", "getdate()", true, true);
                            }
                        }
                        break;
                    case "RoomID":
                        ChangeFocusGroupRoom(this.UserSurveyID);
                        break;

                }
            }

        }
        public bool ShowUserSurveyRecord(bool loadedRecord)
        {
            //if we loaded the record, but nothing comes up,
            //then now go
            if ((this.UserSurveyID == 0) && (loadedRecord))
            {
                return false;
            }
            if (this.WalkThrough)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(this.DateRemoved))
            {
                return false;
            }
            if (this.SurveyPanelID == Globals.SURVEYPANEL_WALKTHGROUGH)
            {
                return false;
            }

            if (this.UserSurveyID > 0)
            {
                if (this.SurveyPanelID == Globals.SURVEYPANEL_WALKTHGROUGH)
                {
                    return false;
                }
            }

            return true;



        }
        public static string Update(long userSurveyID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            try
            {


                UserSurvey usersurvey = new UserSurvey(userSurveyID);
                string updateFieldValue = Functions.cmm_cstr(fieldValue);

                if (fieldValue.ToString() == "INTRANET-CHANGE")
                {
                    updateFieldValue = Functions.FormData("FieldValue");
                    string fieldType = Functions.FormData("fieldType");
                    switch (fieldType)
                    {
                        case "datetime":
                            string tempDate = Functions.cmm_date(updateFieldValue);
                            string tempTime = Functions.BuildTime(Functions.FormData("Hour"), Functions.FormData("Minutes"), Functions.FormData("AMPM"));
                            if (!string.IsNullOrEmpty(tempDate))
                            {
                                updateFieldValue = tempDate + " " + tempTime;
                            }
                            else
                            {
                                updateFieldValue = tempDate;
                            }
                            usersurvey.Update(fieldName, updateFieldValue, trackChanges);
                            break;
                        case "date":
                            updateFieldValue = Functions.cmm_date(updateFieldValue);
                            usersurvey.Update(fieldName, updateFieldValue, trackChanges);
                            break;
                        default:
                            usersurvey.Update(fieldName, updateFieldValue, trackChanges);
                            break;
                    }
                }
                else
                {
                    usersurvey.Update(fieldName, fieldValue, trackChanges);
                }
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }


            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


        public void UpdateValidationCode()
        {
            if (string.IsNullOrEmpty(this.ValidationCode))
            {
                string validationCode = Functions.RandomCode(8);
                this.ValidationCode = validationCode;
                this.Update("ValidationCode", validationCode);
            }
        }
        public void Remove()
        {
            if (this.UserSurveyID > 0)
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@type", "usersurvey-remove");
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);

                Project.UpdateQuotaCount(this.ProjectID);
                UserSurvey.RemoveAllPostData(this.UserSurveyID);
            }

        }
        public static string Remove(int userSurveyID = 0)
        {

            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("UserSurveyID"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);

            if (userSurvey.UserSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            userSurvey.Remove();

            return CMM.JSON.jsonWrite(true, "success");

        }


        public static string RemoveSpecificDataProcess(int userSurveyID = 0, string dataIDs = "")
        {
            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (string.IsNullOrEmpty(dataIDs))
            {
                dataIDs = Functions.FormData("DataID");
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");

            }

            if (string.IsNullOrEmpty(dataIDs))
            {
                return CMM.JSON.jsonWrite(false, "You didn't select any data to remove");

            }

            string[] dataList = Functions.Split(dataIDs, ",");

            try
            {
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    int dataID = Functions.cmm_cint(dataList[counter]);
                    UserSurvey.RemoveSpecificDataByDataID(userSurveyID, dataID);
                }
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static string UpdateSpecificData(int userSurveyID = 0, int surveyQuestionID = 0, string answer = "", int ProjectID = 0)
        {
            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }
            UserSurvey userSurvey = new UserSurvey(userSurveyID);
            userSurvey.LoadSurveyData();

            if (string.IsNullOrEmpty(answer))
            {
                answer = Functions.FormData("Answer");
            }

            if (surveyQuestionID == 0)
            {
                surveyQuestionID = Functions.cmm_cint(Functions.FormData("SurveyQuestionID"));
            }


            Project project = new Project(userSurvey.ProjectID, "all");




            int dataID = userSurvey.GetDataID(surveyQuestionID, 0);

            if (dataID > 0)
            {
                UserSurvey.RemoveSpecificDataByDataID(userSurvey.UserSurveyID, dataID);
                userSurvey.LoadSurveyData();
            }


            userSurvey.WriteData(project, surveyQuestionID, 0, answer, "", 0);

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static void RemoveSpecificDataByDataID(int userSurveyID, int dataID)
        {

            DatabaseConnect data = new DatabaseConnect();


            data.StoredProcedure = "UserSurvey_Data_Process";
            data.AddParam("@type", "usersurvey-data-remove-specific-by-dataid");
            data.AddParam("@UserSurveyID", userSurveyID);
            data.AddParam("@DataID", dataID);
            data.Execute(true);

        }


        public static string ChangeFocusGroupRoom(int userSurveyID)
        {

            try
            {
                UserSurvey userSurvey = new UserSurvey(userSurveyID);

                DatabaseConnect data = new DatabaseConnect();

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@type", "usersurvey-change-focus-group-room");
                data.AddParam("@UserSurveyID", userSurveyID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }


            return CMM.JSON.jsonWrite(true, "success");

        }

        public string RemoveAllData()
        {
            return UserSurvey.RemoveAllData(this.UserSurveyID);
        }
        public static string RemoveAllData(int userSurveyID = 0)
        {

            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            try
            {
                UserSurvey userSurvey = new UserSurvey(userSurveyID);

                DatabaseConnect data = new DatabaseConnect();

                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@type", "usersurvey-data-remove-alldata");
                data.AddParam("@UserSurveyID", userSurveyID);
                data.Execute(true);

                //djr - 4.19.18: For NonWalkthrough record the process (walkthrough not neccessary)               
                if (!userSurvey.WalkThrough)
                {
                    userSurvey.Notes = Functions.AddNote(userSurvey.Notes, "All Data Removed");
                    userSurvey.Update("Notes", userSurvey.Notes, true);
                }

            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }


            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string RemoveAllPostData(int userSurveyID = 0)
        {

            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            try
            {
                UserSurvey userSurvey = new UserSurvey(userSurveyID);

                DatabaseConnect data = new DatabaseConnect();

                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@type", "usersurvey-data-remove-all-post-data");
                data.AddParam("@UserSurveyID", userSurveyID);
                data.Execute(true);

                //only for NON-Walkthrough, record the functionality
                if (!userSurvey.WalkThrough)
                {
                    userSurvey.Notes = Functions.AddNote(userSurvey.Notes, "All Post Data Removed");
                    userSurvey.Update("Notes", userSurvey.Notes, true);
                }

            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }


            return CMM.JSON.jsonWrite(true, "success");

        }

        public static string ResetQuestionOrder(int userSurveyID = 0)
        {
            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            try
            {
                UserSurvey userSurvey = new UserSurvey(userSurveyID);
                Project project = new Project(userSurvey.ProjectID, "questions");

                userSurvey.Notes = Functions.AddNote(userSurvey.Notes, "Question Order Reset");
                userSurvey.Update("Notes", userSurvey.Notes, true);
                userSurvey.Update("QuestionOrder", "", true);

                string questionOrder = CMM.SurveyQuestion.RotateSurveyQuestions(project, userSurveyID);
                userSurvey.Update("QuestionOrder", questionOrder);

            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }


            return CMM.JSON.jsonWrite(true, "success");
        }
        //*****************************************************
        //other userful options
        //*****************************************************             
        public long UserSurvey_AddNew_ChildSurvey(int newSurveyID)
        {
            //this function will first call a function to see if maybe the USID already 
            //exists for this survey

            long newUserSurveyID = this.UserSurvey_Find_ChildSurvey(newSurveyID);


            if (newUserSurveyID == 0)
            {
                DatabaseConnect data = new DatabaseConnect();
                int surveyPanelID = this.SurveyPanelID;
                string surveyPanelUserID = this.SurveyPanelUserID;


                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@type", "usersurvey-add-child-survey");
                data.AddParam("@ProjectID", newSurveyID);
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                newUserSurveyID = data.NewID();
                this.MODGuideUserSurveyID = CMM.Functions.cmm_cint(newUserSurveyID);
                this.Update("MODGuideUserSurveyID", this.MODGuideUserSurveyID);

                this.QualifierUserSurveyID = CMM.Functions.cmm_cint(this.UserSurveyID);
                this.Update("QualifierUserSurveyID", this.QualifierUserSurveyID);

                //create a validation code
                string validationCode = Functions.RandomCode(8);
                UserSurvey.Update(newUserSurveyID, "ValidationCode", validationCode);


                UserSurvey.Update(CMM.Functions.cmm_cint(newUserSurveyID), "QualifierUserSurveyID", this.UserSurveyID);
                UserSurvey.Update(CMM.Functions.cmm_cint(newUserSurveyID), "MODGuideUserSurveyID", newUserSurveyID);
            }

            return newUserSurveyID;

        }
        public long UserSurvey_Find_ChildSurvey(int newSurveyID)
        {
            //This will check to see if we already have this USID
            //in our system

            DatabaseConnect data = new DatabaseConnect();
            long newUserSurveyID = 0;
            int surveyPanelID = this.SurveyPanelID;
            string surveyPanelUserID = this.SurveyPanelUserID;


            data.StoredProcedure = "UserSurvey_Process";
            data.AddParam("@type", "usersurvey-find-child-survey");
            data.AddParam("@ProjectID", newSurveyID);
            data.AddParam("@UserSurveyID", this.UserSurveyID);
            newUserSurveyID = Functions.cmm_clng(data.GetField("UserSurveyID", true, "UserSurvey_Find_ChildSurvey"));

            return newUserSurveyID;

        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void ClearQuotas()
        {
            ClearQuotas(this.UserSurveyID);
        }
        public static void ClearQuotas(long userSurveyID)
        {
            //We want to remove any quotas for that user
            DatabaseConnect process = new DatabaseConnect();
            process.StoredProcedure = "UserSurveyQuotas_Process";
            process.AddParam("@type", "usersurvey-quota-delete-all");
            process.AddParam("@UserSurveyID", userSurveyID);
            process.Execute();
            process.Dispose();
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void ClearData(int surveyQuestionID)
        {
            ClearData(this.UserSurveyID, surveyQuestionID);
        }
        public static void ClearData(long userSurveyID, int surveyQuestionID)
        {
            DatabaseConnect process = new DatabaseConnect();

            try
            {
                process.StoredProcedure = "UserSurvey_Data_Process";
                process.AddParam("@type", "usersurvey-data-remove-specific-by-surveyquestionid");
                process.AddParam("@UserSurveyID", userSurveyID);
                process.AddParam("@SurveyQuestionID", surveyQuestionID);
                process.Execute();
                process.Dispose();
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurvey.ClearData", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", userSurveyID);
                log.AddNote("SQID", surveyQuestionID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                process.Dispose();
            }


        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public void SetFinalStatus(Project project, string finalStatus, int updateFinalStatusType = 0, int minSurveyLength = 0)
        {
            //updateFinalStatusType = 0; Final Status, Audits, Awards
            //updateFinalStatusType = 1; Final Status Only;
            DatabaseConnect process = new DatabaseConnect();

            //if we don't have a min survey length that comes in from params, then get it
            if ((minSurveyLength == 0))
            {
                minSurveyLength = project.MinSurveyLength;
            }


            process.StoredProcedure = "UserSurvey_Process";
            process.AddParam("@type", "usersurvey-set-finalstatus");
            process.AddParam("@UserSurveyID", this.UserSurveyID);
            process.AddParam("@FinalStatus", finalStatus);
            process.AddParam("@MinSurveyLength", minSurveyLength);
            process.AddParam("@UpdateFinalStatusDate", updateFinalStatusType);
            process.AddParam("@ProjectID", this.ProjectID);
            process.Execute();
            process.Dispose();

            this.FinalStatus = finalStatus;


            return;
        }


        public void LoadSurveyData(bool ignoreIfExists)
        {
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }

            if ((this.Data.Length > 0) && (ignoreIfExists))
            {
                return;
            }

            //else
            this.LoadSurveyData();

        }
        public void LoadSurveyData()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            string localFunction = "UserSurvey.LoadSurveyData()";

            data.StoredProcedure = "UserSurvey_Process";
            data.AddParam("@Type", "usersurvey-question-data");
            data.AddParam("@UserSurveyID", this.UserSurveyID);
            dt = data.GetData(true, "Function UserSurvey.LoadSurveyData");
            numRows = dt.Rows.Count;

            this.Data = new UserSurveyData[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.Data[counter] = new UserSurveyData();
                this.Data[counter].LoadRecord(row, localFunction);
                counter++;
            }
            return;

        }

        public void LoadSurveyData(UserSurveyData[] fullSurveyData)
        {
            UserSurveyData[] userSurveyData = null;

            if (fullSurveyData == null)
            {
                fullSurveyData = new UserSurveyData[0];
            }
            int recordCounter = 0;

            //****************************************************************************************************************
            //count how many records
            //****************************************************************************************************************
            for (int counter = 0; counter < fullSurveyData.Length; counter++)
            {
                if (fullSurveyData[counter].UserSurveyID == this.UserSurveyID)
                {
                    recordCounter++;
                }
            }

            userSurveyData = new UserSurveyData[recordCounter];


            recordCounter = 0;

            //****************************************************************************************************************
            //loop through all the records, and match up UserSurveyID records, and add it to the 'list'
            //****************************************************************************************************************
            for (int counter = 0; counter < fullSurveyData.Length; counter++)
            #region
            {
                if (fullSurveyData[counter].UserSurveyID == this.UserSurveyID)
                {
                    userSurveyData[recordCounter] = fullSurveyData[counter];
                    recordCounter++;
                }
            }
            #endregion

            //****************************************************************************************************************
            //assign the built list to the userdat
            //****************************************************************************************************************
            this.Data = userSurveyData;
            return;
        }

        public string WriteData(SurveyQuestion surveyQuestion, Project project, bool returnText = true, bool returnOptionValue = true)
        {
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            for (int counter = 0; counter < this.Data.Length; counter++)
            {
                UserSurveyData dataRecord = this.Data[counter];
                if (dataRecord.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    return WriteData(dataRecord, surveyQuestion, project, returnText, returnOptionValue);
                }
            }
            return GetData(surveyQuestion.SurveyQuestionID, returnText);
        }
        public string WriteData(UserSurveyData dataRecord, SurveyQuestion surveyQuestion, Project project, bool returnText = true, bool returnOptionValue = true)
        {
            string writeAnswer = "";

            //this is what is written on the intranet 
            writeAnswer = this.GetData(surveyQuestion.SurveyQuestionID, returnText, returnOptionValue);
            writeAnswer = CMM.Functions.cmm_defaultValue(writeAnswer, "N/A");
            writeAnswer = CMM.Functions.cmm_replace(writeAnswer, "|", "<br/>", true);



            if (!string.IsNullOrEmpty(dataRecord.Answer2))
            {
                writeAnswer += "<br><strong>OTHER: </strong>" + dataRecord.Answer2;
            }

            switch (surveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_FG_ROOM:
                    int surveyRoomID = Functions.cmm_cint(writeAnswer);
                    SurveyRoom surveyRoom = new SurveyRoom(surveyRoomID);
                    writeAnswer = surveyRoom.RoomName;
                    break;

            }

            return writeAnswer;

        }
        public void WriteData(Project project, int surveyQuestionID, int hookID, object userAnswer, string userVerbatim, int deleteData, string sUpdateType = "", bool allowMultipleEntries = false)
        {


            DatabaseConnect data = new DatabaseConnect();
            int dataID = 0;
            int newDataID = 0;

            try
            {
                //If the default comes in, then blank it out
                if (userVerbatim == "[VERBATIM]")
                {
                    userVerbatim = "";
                }
                //otherwise let's see if we have data for the question
                else
                {
                    if (hookID == 0)
                    {
                        dataID = this.GetDataID(surveyQuestionID);
                    }
                }


                //if we have no data (dataID = 0), or it's a walkthrough, or allowing multiple
                //entries, then add data
                //if we add data, send in the dataID, and if it's > 0 then we will remove it
                //return new data id
                if ((dataID == 0) | (this.WalkThrough) | (allowMultipleEntries) | (Functions.cmm_cbool(deleteData)))
                {

                    data.StoredProcedure = "UserSurvey_Data_Process";
                    data.AddParam("@Type", "usersurvey-data-add");
                    data.AddParam("@UserSurveyID", this.UserSurveyID);
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    data.AddParam("@HookID", hookID);
                    data.AddParam("@ProjectID", this.ProjectID);
                    data.AddParam("@Answer", userAnswer);
                    data.AddParam("@Answer2", userVerbatim);
                    data.AddParam("@DataID", dataID);
                    newDataID = data.NewID();

                    if (sUpdateType == "zip")
                    {
                        this.Update("SurveyZipMarketID", Zipcode.GetMarketID(userAnswer.ToString(), this.ProjectID));
                        string surveyCounty = Zipcode.CountyNames(userAnswer.ToString());
                        surveyCounty = Functions.cmm_left(surveyCounty, 50);

                        this.Update("SurveyCounty", surveyCounty);
                    }


                    if (this.Data != null)
                    {
                        UserSurveyData[] newData = this.Data;

                        int dataCounter = newData.Length;
                        dataCounter++;
                        Array.Resize(ref newData, dataCounter);

                        UserSurveyData userData = new UserSurveyData();

                        userData.DataID = newDataID;
                        userData.Answer = userAnswer.ToString();
                        userData.HookID = hookID;
                        userData.SurveyQuestionID = surveyQuestionID;
                        userData.ProjectID = this.ProjectID;
                        userData.Answer2 = userVerbatim;

                        newData[dataCounter - 1] = userData;

                        this.Data = newData;
                    }
                }

            }//try
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("UserSurvey.WriteData", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", this.UserSurveyID);
                log.AddNote("SQID", surveyQuestionID);
                log.AddNote("Answer", userAnswer + "; " + userVerbatim);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {


            }

            //let's check to see if this is any profile questions
            SurveyQuestion surveyQuestion = project.GetSurveyQuestion(surveyQuestionID);

            switch (surveyQuestion.StoreQuestion)
            {
                case "CORE":
                    break;
            }

        }

        public void WriteDataTuneOut(int surveyQuestionID, double mediaTime, string tuneOutMessage)
        {
            //this adds rune out dat
            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "usersurvey-data-add-tune-out");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@MediaTime", mediaTime);
                data.AddParam("@Answer", tuneOutMessage);
                data.Execute();
            }
            finally
            {

            }

        }

        public void WriteDataResponseListSearchVerbatim(int surveyQuestionID, string responseListVerbatimOptions)
        {
            //this adds rune out dat
            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "usersurvey-data-add-response-list-verbatim");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@Answer2", responseListVerbatimOptions);
                data.Execute();
            }
            finally
            {

            }

        }


        public bool HasData(int surveyQuestionID)
        {
            bool hasData = false;

            if (this.Data == null)
            {
                this.LoadSurveyData();
            }

            this.Data = Array.FindAll(this.Data, x => x.AnswerType == 0);

            for (int counter = 0; counter < this.Data.Length; counter++)
            {
                if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                {
                    if (!string.IsNullOrEmpty(this.Data[counter].Answer))
                    {
                        hasData = true;
                        break;
                    }
                }
            }

            return hasData;
        }

        public string SurveyDataAnswerUserTag(SurveyQuestion surveyQuestion, string userAnswer)
        {
            string userAnswerText = "";

            //if we don't have an answer, let's get it
            if (string.IsNullOrEmpty(userAnswer))
            {
                userAnswer = SurveyDataAnswer(surveyQuestion);
            }

            //get the surveyQuestionType and if we need to get the response list
            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
            if (questionType.HasResponseList)
            {
                if (surveyQuestion.ResponseList == null)
                {
                    surveyQuestion.GetResponseList();
                }

                string[] userAnswerArray = Functions.Split(userAnswer, ",");

                //we want to loop through each piece of user data
                for (int answerCounter = 0; answerCounter < userAnswerArray.Length; answerCounter++)
                {
                    //now loop through the reponse list and find the corresponding item
                    for (int responseCount = 0; responseCount < surveyQuestion.ResponseList.Length; responseCount++)
                    {
                        #region
                        ResponseList responseOption = surveyQuestion.ResponseList[responseCount];

                        //check to see if they match
                        if (responseOption.OptionValue == userAnswerArray[answerCounter])
                        {
                            if (userAnswerText != "")
                            {
                                userAnswerText += "|";
                            }

                            userAnswerText += responseOption.UserTagOption;
                        }//optionvalue == arrData
                        #endregion
                    } // responsecount                    
                } //dataCounter                
            }
            return userAnswerText;
        }
        public string SurveyDataAnswerOptionText(SurveyQuestion surveyQuestion, string userAnswer, bool includeOptionValue)
        {
            string userAnswerText = "";

            //if we don't have an answer, let's get it
            if (string.IsNullOrEmpty(userAnswer))
            {
                userAnswer = SurveyDataAnswer(surveyQuestion);
            }

            //get the surveyQuestionType and if we need to get the response list
            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
            if (questionType.HasResponseList)
            {
                if (surveyQuestion.ResponseList == null)
                {
                    surveyQuestion.GetResponseList();
                }

                string[] userAnswerArray = Functions.Split(userAnswer, ",");

                //we want to loop through each piece of user data
                for (int answerCounter = 0; answerCounter < userAnswerArray.Length; answerCounter++)
                {
                    string checkForAnswer = userAnswerArray[answerCounter];
                    string preAnswer = "";

                    switch (surveyQuestion.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:

                            string[] intervalAnswers = Functions.Split(checkForAnswer, ";");
                            if (intervalAnswers.Length > 2)
                            {
                                preAnswer = intervalAnswers[0];
                                preAnswer = intervalAnswers[0] + "secs: ";
                                checkForAnswer = intervalAnswers[1];
                            }
                            break;
                    }

                    //now loop through the reponse list and find the corresponding item
                    for (int responseCount = 0; responseCount < surveyQuestion.ResponseList.Length; responseCount++)
                    {
                        #region
                        ResponseList responseOption = surveyQuestion.ResponseList[responseCount];

                        //check to see if they match
                        if (responseOption.OptionValue == checkForAnswer)
                        {
                            if (userAnswerText != "")
                            {
                                userAnswerText += "|";
                            }

                            if (includeOptionValue)
                            {
                                userAnswerText += preAnswer + "(" + responseOption.OptionValue + ") " + responseOption.EnglishOptionText;
                            }
                            else
                            {
                                userAnswerText += preAnswer + responseOption.EnglishOptionText;
                            }
                        }//optionvalue == arrData
                        #endregion
                    } // responsecount                    
                } //dataCounter

                return userAnswerText;
            }

            //otherwise, let's check special question types
            switch (surveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_STAR_RATING:
                    if (userAnswer == "1")
                    {
                        userAnswerText = userAnswer + " " + FocusGroupPlatform.WriteMessage_2024(51);
                    }
                    else
                    {
                        userAnswerText = userAnswer + " " + FocusGroupPlatform.WriteMessage_2024(52);
                    }
                    return userAnswerText;
            }

            return userAnswerText;
        }

        public string SurveyDataAnswer(SurveyQuestion surveyQuestion)
        {
            CMM.ResponseList responseOption = new ResponseList();

            //if don't have the data, then load it
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }

            //get the actual answer stored in the database
            string data = this.GetData(surveyQuestion.SurveyQuestionID);

            //return the data
            return data;
        }


        public static void CopyData(int toUserSurveyID, int fromDataID, int projectID, int surveyQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "usersurvey-data-copy");
                data.AddParam("@UserSurveyID", toUserSurveyID);
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@DataID", fromDataID);
                data.Execute();
            }

            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.WriteData", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", toUserSurveyID);
                log.AddNote("SQID", surveyQuestionID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {


            }

        }

        public string GetData(int surveyQuestionID, bool returnText = false, bool returnTextOptionValue = false)
        {
            string data = "";
            string[] arrData = null;
            string expandedData = "";
            bool dataFound = false;

            try
            {
                if (this.Data == null)
                {
                    this.LoadSurveyData();
                }

                if (this.Data != null)
                {
                    for (int counter = 0; counter < this.Data.Length; counter++)
                    {
                        if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                        {
                            if (this.Data[counter].AnswerType == 0)
                            {
                                data = this.Data[counter].Answer;

                                break;

                            }

                        }
                    }
                }

                if (returnText)
                {

                    arrData = Functions.Split(data, ",");

                    if (this.SurveyQuestion == null)
                    {
                        CMM.Project project = new Project(this.ProjectID, "all");
                        this.SurveyQuestion = project.SurveyQuestions;
                    }
                    for (int questionCounter = 0; questionCounter < this.SurveyQuestion.Length; questionCounter++)
                    {
                        //find the question we are working with
                        if (this.SurveyQuestion[questionCounter].SurveyQuestionID == surveyQuestionID)
                        {
                            #region
                            SurveyQuestion tempSurveyQuestion = this.SurveyQuestion[questionCounter];

                            //we want to loop through each piece of user data
                            for (int dataCounter = 0; dataCounter < arrData.Length; dataCounter++)
                            {
                                #region
                                dataFound = false;

                                if (tempSurveyQuestion.ResponseList != null)
                                {
                                    //now loop through the reponse list and find the corresponding item
                                    for (int responseCount = 0; responseCount < tempSurveyQuestion.ResponseList.Length; responseCount++)
                                    {
                                        #region
                                        ResponseList responseOption = tempSurveyQuestion.ResponseList[responseCount];

                                        //check to see if they match
                                        if (responseOption.OptionValue == arrData[dataCounter])
                                        {
                                            #region
                                            bool checkRecord = false;
                                            if (tempSurveyQuestion.SeperateResponseListByMarket)
                                            {
                                                if (responseOption.MarketID == this.SurveyUserMarketID)
                                                {
                                                    checkRecord = true;
                                                }
                                            }
                                            else
                                            {
                                                checkRecord = true;
                                            }

                                            if (checkRecord)
                                            {
                                                dataFound = true;
                                                if (expandedData != "")
                                                {
                                                    expandedData += "|";
                                                }

                                                if (returnTextOptionValue)
                                                {
                                                    expandedData += "(" + responseOption.OptionValue + ") " + responseOption.EnglishOptionText;
                                                }
                                                else
                                                {
                                                    expandedData += responseOption.EnglishOptionText;

                                                }
                                            }

                                            #endregion
                                        }//optionvalue == arrData
                                        #endregion
                                    } // responsecount

                                    //if we didn't find the data
                                    if (dataFound == false)
                                    {
                                        if (expandedData != "")
                                        {
                                            //  expandedData += "<br>";
                                        }

                                        expandedData += arrData[dataCounter];
                                    }
                                }
                                #endregion
                            } //dataCounter

                            return expandedData;
                            #endregion
                        } //sqid = sqid
                    } //questioncounter
                }
            }
            catch // (Exception ex)
            {

            }

            return data;
        }
        public string GetData(Project project, string storeQuestion)
        {
            string data = "";
            int surveyQuestionID = 0;
            storeQuestion = Functions.LowerCase(storeQuestion);

            //we need to loop through all the questions in the survey to find the question
            //that matches the STORE QUESTION value and get the survey  question id
            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
            {
                if ((Functions.LowerCase(project.SurveyQuestions[questionCounter].StoreQuestion) == storeQuestion) | (Functions.LowerCase(project.SurveyQuestions[questionCounter].StoreQuestion) == storeQuestion))
                {
                    surveyQuestionID = project.SurveyQuestions[questionCounter].SurveyQuestionID;
                    break;
                }
            }




            //if we found a question
            if (surveyQuestionID > 0)
            {
                data = this.GetData(surveyQuestionID);
            }


            return data;
        }
        public int GetDataStationID(Project project, string answer, string questionLabel)
        {
            if (string.IsNullOrEmpty(questionLabel))
            {
                questionLabel = "CORE";
            }

            questionLabel = "CORE";
            SurveyQuestion stationQuestion = project.GetSurveyQuestion(questionLabel);

            if (stationQuestion.ResponseList == null)
            {
                stationQuestion.GetResponseList();
            }

            ResponseList option = stationQuestion.GetResponseOption(answer);

            return option.StationID;
        }
        public string UpdateData(Project project, string storeQuestion, string updateValue)
        {
            string data = "";
            int surveyQuestionID = 0;
            storeQuestion = Functions.LowerCase(storeQuestion);

            //we need to loop through all the questions in the survey to find the question
            //that matches the STORE QUESTION value and get the survey  question id
            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
            {
                if ((Functions.LowerCase(project.SurveyQuestions[questionCounter].StoreQuestion) == storeQuestion))
                {
                    surveyQuestionID = project.SurveyQuestions[questionCounter].SurveyQuestionID;
                    break;
                }
            }

            //if we found a question
            if (surveyQuestionID > 0)
            {
                this.UpdateData(surveyQuestionID, updateValue);
            }

            return data;
        }
        public void UpdateData(int surveyQuestionID, string updateValue)
        {
            try
            {
                if (this.Data != null)
                {
                    for (int counter = 0; counter < this.Data.Length; counter++)
                    {
                        if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                        {
                            this.Data[counter].Answer = updateValue;
                            break;
                        }
                    }
                }
            }
            finally { }
        }


        public string GetData(Project project, int surveyQuestionID, bool newLine = false)
        {
            //first get the data for the questions
            string userData = GetData(surveyQuestionID);
            string[] arrUserData = Functions.Split(userData, ",");
            SurveyQuestion surveyQuestion = new SurveyQuestion();
            string returnData = "";

            //find the survey question to use
            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
            {
                //we found it
                if (project.SurveyQuestions[questionCounter].SurveyQuestionID == surveyQuestionID)
                {
                    surveyQuestion = project.SurveyQuestions[questionCounter];
                    break;
                }
            }

            //now lot'sget the data

            for (int dataCounter = 0; dataCounter < arrUserData.Length; dataCounter++)
            {
                switch (surveyQuestion.SurveyQuestionTypeID)
                {
                    case Globals.QUESTIONTYPE_STAR_RATING:
                        returnData += arrUserData[dataCounter] + " " + FocusGroupPlatform.WriteMessage_2024(51, this);
                        break;
                    case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:


                        SurveyQuestionType questionTypeInterval = surveyQuestion.SurveyQuestionType;
                        if (questionTypeInterval.HasResponseList)
                        {
                            if (surveyQuestion.ResponseList == null)
                            {
                                surveyQuestion.ResponseList = new ResponseList[0];
                            }
                        }
                        string[] dataArray = Functions.Split(arrUserData[dataCounter], "|");
                        for (int arrayCounter = 0; arrayCounter < dataArray.Length; arrayCounter++)
                        {
                            string[] intervalDataArray = Functions.Split(dataArray[arrayCounter], ";");
                            string interval = intervalDataArray[0];
                            string answer = intervalDataArray[1];

                            for (int responseCount = 0; responseCount < surveyQuestion.ResponseList.Length; responseCount++)
                            {
                                if (surveyQuestion.ResponseList[responseCount].OptionValue == answer)
                                {
                                    if (returnData != "")
                                    {
                                        if (newLine)
                                        {
                                            returnData += "<br>";
                                        }
                                        else
                                        {
                                            returnData += ", ";
                                        }

                                    }

                                    if (surveyQuestion.ResponseList[responseCount].OtherOption)
                                    {
                                        returnData += GetDataVerbatim(surveyQuestionID);
                                    }
                                    else
                                    {
                                        switch (this.SurveyLanguage)
                                        {
                                            case Globals.LANGUAGE_SPANISH:
                                                if (string.IsNullOrEmpty(surveyQuestion.ResponseList[responseCount].SpanishOptionText))
                                                {
                                                    returnData += surveyQuestion.ResponseList[responseCount].EnglishOptionText;
                                                }
                                                else
                                                {
                                                    returnData += surveyQuestion.ResponseList[responseCount].SpanishOptionText;
                                                }
                                                break;
                                            default:
                                                returnData += surveyQuestion.ResponseList[responseCount].EnglishOptionText;
                                                break;
                                        }
                                    }
                                }
                            }

                        }
                        break;

                    default:
                        if (surveyQuestion.SurveyQuestionType != null)
                        {
                            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                            if (questionType.HasResponseList)
                            {
                                if (surveyQuestion.ResponseList == null)
                                {
                                    surveyQuestion.ResponseList = new ResponseList[0];
                                }
                                for (int responseCount = 0; responseCount < surveyQuestion.ResponseList.Length; responseCount++)
                                {
                                    if (surveyQuestion.ResponseList[responseCount].OptionValue == arrUserData[dataCounter])
                                    {
                                        if (returnData != "")
                                        {
                                            if (newLine)
                                            {
                                                returnData += "<br>";
                                            }
                                            else
                                            {
                                                returnData += ", ";
                                            }

                                        }

                                        if (surveyQuestion.ResponseList[responseCount].OtherOption)
                                        {
                                            returnData += GetDataVerbatim(surveyQuestionID);
                                        }
                                        else
                                        {
                                            switch (this.SurveyLanguage)
                                            {
                                                case Globals.LANGUAGE_SPANISH:
                                                    if (string.IsNullOrEmpty(surveyQuestion.ResponseList[responseCount].SpanishOptionText))
                                                    {
                                                        returnData += surveyQuestion.ResponseList[responseCount].EnglishOptionText;
                                                    }
                                                    else
                                                    {
                                                        returnData += surveyQuestion.ResponseList[responseCount].SpanishOptionText;
                                                    }
                                                    break;
                                                default:
                                                    returnData += surveyQuestion.ResponseList[responseCount].EnglishOptionText;
                                                    break;
                                            }
                                        }
                                    }
                                }
                            }
                            else //no response list
                            {
                                returnData = userData;
                            }
                        }

                        break;
                }

            }

            return returnData;

        }
        public int GetDataID(int surveyQuestionID, int answerType = 0)
        {
            int dataID = 0;

            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            if (this.Data != null)

            {
                for (int counter = 0; counter < this.Data.Length; counter++)
                {
                    if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                    {
                        if (this.Data[counter].AnswerType == answerType)
                        {
                            return this.Data[counter].DataID;
                        }
                    }
                }
            }

            return dataID;
        }
        public string GetDataSurveyHook(int surveyHookID)
        {
            string data = "";
            int tempCounter = 0;
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            try
            {
                for (int counter = 0; counter < this.Data.Length; counter++)
                {
                    tempCounter = counter;
                    if (this.Data[counter].HookID == surveyHookID)
                    {
                        data = this.Data[counter].Answer;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.GetDataSurveyHook", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            return data;
        }
        public string GetDataVerbatim(int surveyQuestionID)
        {
            string data = "";
            int tempCounter = 0;
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            try
            {
                for (int counter = 0; counter < this.Data.Length; counter++)
                {
                    tempCounter = counter;
                    if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                    {
                        data = this.Data[counter].Answer2;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.GetDataVerbatim", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            return data;
        }
        public string GetDataVerbatim2(int surveyQuestionID)
        {
            string data = "";
            int tempCounter = 0;
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            try
            {
                for (int counter = 0; counter < this.Data.Length; counter++)
                {
                    tempCounter = counter;
                    if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                    {
                        data = this.Data[counter].Answer2;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.GetDataVerbatim", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            return data;
        }

        public string GetResponseListVerbatimData(int surveyQuestionID)
        {
            string data = "";
            int tempCounter = 0;
            if (this.Data == null)
            {
                this.LoadSurveyData();
            }
            try
            {
                for (int counter = 0; counter < this.Data.Length; counter++)
                {
                    tempCounter = counter;
                    if (this.Data[counter].SurveyQuestionID == surveyQuestionID)
                    {
                        if (this.Data[counter].AnswerType == 2) //verbatim response list date
                        {
                            data = this.Data[counter].Answer2;
                            break;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.GetDataVerbatim", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            return data;
        }
        public double GetWeightValue(SurveyQuestion surveyQuestion)
        {
            double weightValue = 0;
            string data = "";

            for (int counter = 0; counter < this.Data.Length; counter++)
            {
                if (this.Data[counter].SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    data = this.Data[counter].Answer;
                    break;
                }
            }

            if (surveyQuestion.ResponseList != null)
            #region
            {
                //now loop through the reponse list and find the corresponding item
                for (int responseCount = 0; responseCount < surveyQuestion.ResponseList.Length; responseCount++)
                #region
                {
                    ResponseList responseOption = surveyQuestion.ResponseList[responseCount];

                    //check to see if they match
                    if (responseOption.OptionValue == data)
                    {
                        weightValue = responseOption.WeightValue;
                    }//optionvalue == data
                } // responsecount
                #endregion
            }
            #endregion

            return weightValue;
        }

        public string CoinFlipData(int surveyQuestionID)
        {

            //first we want to get the data location in the user arracy
            string sUserData = "";
            string[] arrData;
            string finalData = "";
            string rotatedData = "";

            //Get the user information
            sUserData = this.GetData(surveyQuestionID);

            //If there is no data, then return blank
            if (string.IsNullOrEmpty(sUserData))
            {
                return "--";
            }

            //this will rotate the data
            rotatedData = Functions.cmm_rotate(sUserData, ",");
            arrData = Functions.Split(rotatedData, ",");

            //return the first item in the rotate
            if (arrData.Length > 0)
            {
                finalData = arrData[0];
            }

            //return the data in that location
            return finalData;

        }
        public string CombineData(int nSurveyQuestionID, string addValue)
        {

            //We will get the data for this SurvyeQuestionID
            string sUserData = "";
            string[] arrData = null;
            string newData = "";

            sUserData = this.GetData(nSurveyQuestionID);


            if (!string.IsNullOrEmpty(sUserData))
            {
                arrData = Functions.Split(sUserData, ",");
            }

            //we will initialize the new data, first with the new item
            newData = addValue;

            if (arrData != null)
            {
                //we will loop through all the previous data, and if there is a value, we will add to the new data variable
                for (int counter = 0; counter < arrData.Length; counter++)
                {
                    if (!string.IsNullOrEmpty(arrData[counter]))
                    {
                        newData += ",";
                        newData += arrData[counter];
                    }
                }
            }

            //return the data
            return newData;
        }
        public void ProcessQuotas(Project project, int surveyQuestionID, bool byPassQuotaFull)
        {
            bool valid = true;

            //This function will loop through each of the QUOTA GROUPS for this QUOTA CHECK<br />
            //if the finality is that we pass the checks, then we will move on.
            for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
            {
                #region
                QuotaGroup quotaGroup = project.Quotas[groupCounter];

                //we only want to process the questions for that SQID
                if ((surveyQuestionID == 0) | (quotaGroup.CheckSurveyQuestionID == surveyQuestionID))
                {
                    //be default, the group isn't valid
                    quotaGroup.Valid = false;

                    for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                    {
                        #region
                        Quota quota = quotaGroup.Quotas[quotaCounter];

                        //if this isn't a quota counter group then we need to analyze things
                        if (!quotaGroup.CounterQuota)
                        {
                            #region
                            if (!byPassQuotaFull)
                            {
                                //We are going to see if it's full
                                if (quota.WebRemaining <= 0)
                                {
                                    quota.QuotaFull = true;
                                }

                                //DJR - 7.4.12
                                //Let's check to see if the new QUOTA QUEUE process is hit
                                if (quota.QueueTarget > 0)
                                {
                                    //If Completes and in the Queue total more than the Queue Target, then it's full
                                    if ((quota.WebCompletes + quota.InQueueCount) >= quota.QueueTarget)
                                    {
                                        quota.QuotaFull = true;
                                    }
                                } //_quota.QueueTarget
                            }
                            #endregion
                        } //if !CounterQuota

                        //Now we are going to process the options and see if it passes
                        quota.NotQualified = !ResearchFM.ValidateOptions(this, project, 0, quota.QuotaID, 0, 0);

                        //if both QuotaFull and NotQualified = false then it's a valid quota
                        if ((!quota.QuotaFull) & (!quota.NotQualified))
                        {
                            quota.Valid = true;
                        }
                        else
                        {
                            quota.Valid = false;
                        }

                        //if at any point one of the quotas passes, then the whole group passes
                        //or this is a CounterQuota
                        if ((quota.Valid) | (quotaGroup.CounterQuota))
                        {
                            quotaGroup.Valid = true;
                        }

                        this.UpdateQuotas(quota.QuotaID, quota.NotQualified, quota.QuotaFull);


                        //if at any point ONE GROUP is not valid then the whole process is NOT VALID
                        if (!quotaGroup.Valid)
                        {
                            valid = false;
                        }

                        //if we are doing SINGLE Quotas, and the quota is valid, stop processing
                        if ((quota.Valid) & (quotaGroup.SingleQuota))
                        {
                            break;
                        }

                        #endregion
                    } //for quotaCounter
                } //if surveyQuestionID ==0
                #endregion
            }//for grouptCounter


            if (!valid)
            {
                this.NotQualifiedStatus(project, surveyQuestionID);
            }
            else
            {
                this.SetFinalStatus(project, "");
            }

        }//

        public void ProcessDupeCheck(Project project, int surveyQuestionID)
        {

            //filter out only the questions that are part of the dupe check
            SurveyQuestion[] newList = Array.FindAll(project.SurveyQuestions, x => x.IncludeInDupeCheck);

            //get all the user survey data and users
            project.LoadSurveyData();
            project.LoadUserSurveyRecords();

            //loop through all the User Survey Records
            for (int userSurveyCounter = 0; userSurveyCounter < project.UserSurvey.Length; userSurveyCounter++)
            {
                CMM.UserSurvey userSurvey = project.UserSurvey[userSurveyCounter];

                //don't want to check against itself
                if (userSurvey.UserSurveyID != this.UserSurveyID)
                {
                    if (userSurvey.FinalStatus == "COM")
                    {
                        bool isDupeRecord = true;
                        for (int questionCounter = 0; questionCounter < newList.Length; questionCounter++)
                        {
                            SurveyQuestion surveyQuestion = newList[questionCounter];

                            string userData = userSurvey.GetData(project, surveyQuestion.SurveyQuestionID, false);

                            string currentUserData = this.GetData(project, surveyQuestion.SurveyQuestionID, false);

                            if (userData != currentUserData)
                            {
                                isDupeRecord = false;
                                break;
                            }
                        }

                        //if it is a dupe
                        if (isDupeRecord)
                        {
                            this.SetFinalStatus(project, "WBD");
                            //  this.NotQualifiedStatus(project, surveyQuestionID);
                            break;
                        }
                    }
                }


            }



        }//



        public void UpdateQuotas(int quotaID, bool notQualified, bool quotaFull)
        {
            DatabaseConnect data = new DatabaseConnect();

            int iNotQualified = 0;
            int iQuotaFull = 0;

            if (quotaFull)
            {
                iQuotaFull = 1;
            }

            if (notQualified)
            {
                iNotQualified = 1;
            }


            data.StoredProcedure = "UserSurveyQuotas_Process";
            data.AddParam("@type", "usersurvey-quota-update");
            data.AddParam("@UserSurveyID", this.UserSurveyID);
            data.AddParam("@QuotaID", quotaID);
            data.AddParam("@NotQualified", iNotQualified);
            data.AddParam("@QuotaFull", iQuotaFull);
            data.Execute();
            data.Dispose();
        }
        public void NotQualifiedStatus(Project project, int surveyQuestionID = 0)
        {
            int quotaNotQualifiedType = 0;

            for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
            {
                QuotaGroup quotaGroup = project.Quotas[groupCounter];

                //we only want to process the questions for that SQID
                if ((surveyQuestionID == 0) | (quotaGroup.CheckSurveyQuestionID == surveyQuestionID))
                {
                    //only check those where the quota group isn't valid
                    if (!quotaGroup.Valid)
                    {
                        #region
                        for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                        {
                            Quota quota = quotaGroup.Quotas[quotaCounter];
                            //only if the quota isn't valid
                            if (!quota.Valid)
                            {
                                //so if the QUOTA is full and not Qualified = False, then they are a NQF for THIS GROUP
                                if ((quota.QuotaFull) & (!quota.NotQualified))
                                {
                                    quotaGroup.QuotaFull = true;
                                    quotaGroup.NotQualified = false;
                                    break;
                                }

                                if (quota.NotQualified)
                                {
                                    quotaGroup.NotQualified = true;
                                }

                            } //if !Quota.Valid
                        }//for quotaCounter
                        #endregion
                    } //if !QuotaGroup.Valid
                }//surveyquestionID == 0
            } // for groupCounter

            //now that we have figured out the type of qual/qf for each GROUP
            //we will go through each one and figure out the master NQ/QF/NONE	
            //we want to check to see if any group is a NOT QUALIFIED Frist 
            for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
            {
                QuotaGroup quotaGroup = project.Quotas[groupCounter];
                //we only want to process the questions for that SQID
                if ((surveyQuestionID == 0) | (quotaGroup.CheckSurveyQuestionID == surveyQuestionID))
                {
                    if (!quotaGroup.CounterQuota)
                    {
                        if (quotaGroup.NotQualified)
                        {
                            quotaNotQualifiedType = 2;
                            break;
                        }
                    }
                }//surveyquestionid == 0
            }

            //if we still don't know, then let's check QuotaFull
            if (quotaNotQualifiedType == 0)
            {
                for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
                {
                    QuotaGroup quotaGroup = project.Quotas[groupCounter];
                    if ((surveyQuestionID == 0) | (quotaGroup.CheckSurveyQuestionID == surveyQuestionID))
                    {
                        if (!quotaGroup.CounterQuota)
                        {
                            if (quotaGroup.QuotaFull)
                            {
                                quotaNotQualifiedType = 1;
                                break;
                            }
                        }
                    }//surveyquestionid==0
                }
            }

            switch (quotaNotQualifiedType)
            {
                case 1:
                    //Quota Full
                    this.SetFinalStatus(project, "NQF");
                    break;
                case 2:
                    //Not Qualified
                    this.SetFinalStatus(project, "NNQ");
                    break;
            }

        }

        public int CheckSkipQuestion(SurveyQuestion surveyquestion)
        {
            string userData = this.GetData(surveyquestion.SurveyQuestionID);

            //let's loop through the reponse items and see if we don't find one with a skip
            //patern
            for (int counter = 0; counter < surveyquestion.ResponseList.Length; counter++)
            {
                ResponseList responseOption = null;
                responseOption = surveyquestion.ResponseList[counter];

            }

            return 0;

        }
        public void CheckResponseUpdate(SurveyQuestion surveyquestion, Project project)
        {
            string writeData = "";
            string defaultValue = "";

            //let's loop through the reponse items and see if we don't find one
            //that doesn't have a 2 type (update)
            for (int counter = 0; counter < surveyquestion.ResponseList.Length; counter++)
            {
                ResponseList responseOption = null;
                responseOption = surveyquestion.ResponseList[counter];


                //let's validate this option
                bool validateResponse = ResearchFM.ValidateOptions(this, project, surveyquestion.SurveyQuestionID, 0, responseOption.SurveyQuestionResponseID, 0);


                if ((validateResponse) & (responseOption.Param_FilterOption))
                {
                    //if it's valid, then append the data
                    if (!string.IsNullOrEmpty(writeData))
                    {
                        writeData += ",";
                    }
                    writeData += responseOption.OptionValue;
                }
            }


            //now we will see if we got data from the validate options
            if (string.IsNullOrEmpty(writeData))
            {
                //not data, then we want to set the data to be the default
                writeData = defaultValue;
            }

            //check to see if we have any data.
            //if we do,then let's write it
            if (!string.IsNullOrEmpty(writeData))
            {
                this.WriteData(project, surveyquestion.SurveyQuestionID, 0, writeData, "", 0, "", true);

                //now reload the survey data
                this.LoadSurveyData();
            }

            return;
        }

        public void CheckResponseUpdateSurveyVariable(SurveyQuestion surveyquestion, Project project)
        {
            string writeData = "";

            //get the user survey link variable
            string surveyVariable = this.SurveyVariable;

            string[] surveyVariableArray = Functions.Split(surveyVariable);

            //let's loop through the reponse items and see if we don't find one
            //that doesn't have a 2 type (update)
            for (int counter = 0; counter < surveyquestion.ResponseList.Length; counter++)
            {
                ResponseList responseOption = null;
                responseOption = surveyquestion.ResponseList[counter];

                bool responseFound = false;
                for (int variableCounter = 0; variableCounter < surveyVariableArray.Length; variableCounter++)
                {
                    string variableValue = Functions.cmm_cstr(surveyVariableArray[variableCounter]);

                    //make variables lower case to make sure there are no cas sensitive issues
                    variableValue = Functions.LowerCase(variableValue);
                    string lowerResponseOption = Functions.LowerCase(responseOption.OptionValue);

                    //compare lower case values
                    if (variableValue == lowerResponseOption)
                    {
                        responseFound = true;

                    }
                }


                if (responseFound)
                {
                    //if it's valid, then append the data
                    if (!string.IsNullOrEmpty(writeData))
                    {
                        writeData += ",";
                    }
                    writeData += responseOption.OptionValue;
                }
            }


            if (string.IsNullOrEmpty(writeData))
            {
                writeData = "---";
            }
            //check to see if we have any data.
            //if we do,then let's write it
            if (!string.IsNullOrEmpty(writeData))
            {
                this.WriteData(project, surveyquestion.SurveyQuestionID, 0, writeData, "", 0, "", true);

                //now reload the survey data
                this.LoadSurveyData();
            }

            return;
        }
        public void CheckFocusBlogRoomUpdate(SurveyQuestion surveyquestion, Project project, UserSurvey userSurvey)
        {
            string writeData = "";

            //get the rooms
            SurveyRoom[] surveyRoomList = project.GetSurveyRoomList();

            for (int counter = 0; counter < surveyRoomList.Length; counter++)
            {
                SurveyRoom surveyRoom = surveyRoomList[counter];

                //let's validate this option
                bool validateResponse = ResearchFM.ValidateSurveyRoom(this, project, surveyRoom);

                //if they qualified for the room
                if (validateResponse)
                {
                    writeData = surveyRoom.SurveyRoomID.ToString();
                    userSurvey.Update("RoomID", surveyRoom.SurveyRoomID);
                    userSurvey.RoomID = surveyRoom.SurveyRoomID;
                }
            }

            //check to see if we have any data.
            //if we do,then let's write it
            if (!string.IsNullOrEmpty(writeData))
            {
                this.WriteData(project, surveyquestion.SurveyQuestionID, 0, writeData, "", 0, "", true);

                //now reload the survey data
                this.LoadSurveyData();
            }

            return;
        }
        public void CheckMarketByZipUpdate(SurveyQuestion surveyquestion, Project project)
        {
            string writeData = "";
            string userAnswer = "";

            //check if the user survey record was updated first
            if (!string.IsNullOrEmpty(this.SurveyZip))
            {
                userAnswer = this.SurveyZip;
            }

            //if we don't have a zip, let's look elsewhwer
            if (string.IsNullOrEmpty(userAnswer))
            {
                //we need to find the "ZIP" question
                SurveyQuestion zipSurveyQuestion = project.GetSurveyQuestion("ZIP-ROSTER-DEMO");
                if (zipSurveyQuestion.SurveyQuestionID == 0)
                {
                    zipSurveyQuestion = project.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_VERBATIM_ZIP);
                }

                //check to see if we found it, if not try another way
                if (zipSurveyQuestion.SurveyQuestionID == 0)
                {
                    zipSurveyQuestion = project.GetSurveyQuestion("ZIP");
                }

                if (zipSurveyQuestion.SurveyQuestionID == 0)
                {
                    writeData = "Zip Q Not Found";
                }

                //get the answer (the zip code entered)
                if (zipSurveyQuestion.SurveyQuestionID > 0)
                {
                    userAnswer = this.GetData(zipSurveyQuestion.SurveyQuestionID);
                }
            }

            if (!string.IsNullOrEmpty(userAnswer))
            {
                //based on the zip code get the market id
                int marketID = Zipcode.GetMarketID(userAnswer.ToString(), this.ProjectID);

                //now update the usersurvey record.
                this.SurveyUserMarketID = marketID;
                this.Update("SurveyUserMarketID", marketID);

                if (marketID > 0)
                {
                    Market market = new Market(marketID);
                    writeData = market.MarketName;
                }
                else
                {
                    writeData = "No Market";
                }

            }

            //check to see if we have any data.
            //if we do,then let's write it
            if (!string.IsNullOrEmpty(writeData))
            {
                this.WriteData(project, surveyquestion.SurveyQuestionID, 0, writeData, "", 0, "", true);

                //now reload the survey data
                this.LoadSurveyData();
            }

            return;
        }
        public void DION_DELETE_CheckMarketByCountyUpdate(SurveyQuestion surveyquestion, Project project)
        {
            string writeData = "";

            SurveyQuestion countySurveyQuestion = project.GetSurveyQuestion("COUNTY-ROSTER-DEMO");

            if (countySurveyQuestion.SurveyQuestionID == 0)
            {
                // countySurveyQuestion = project.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_COUNTY_ROSTER);

            }


            //check to see if we found it, if not try another way
            if (countySurveyQuestion.SurveyQuestionID == 0)
            {
                countySurveyQuestion = project.GetSurveyQuestion("COUNTY");
            }

            if (countySurveyQuestion.SurveyQuestionID == 0)
            {
                writeData = "County Q Not Found";
            }
            else
            {
                //get the answer (the zip code entered)
                string userAnswer = this.GetData(countySurveyQuestion.SurveyQuestionID);

                int marketID = 0;
                for (int counter = 0; counter < countySurveyQuestion.ResponseList.Length; counter++)
                {
                    ResponseList response = countySurveyQuestion.ResponseList[counter];
                    if (response.OptionValue == userAnswer)
                    {
                        int countyID = response.OptionCountyID;
                        County county = new County(countyID);
                        marketID = county.MarketID;
                        break;
                    }
                }
                //based on the zip code get the market id


                //now update the usersurvey record.
                this.SurveyUserMarketID = marketID;
                this.Update("SurveyUserMarketID", marketID);

                if (marketID > 0)
                {
                    Market market = new Market(marketID);
                    writeData = market.MarketName;
                }
                else
                {
                    writeData = "No Market";
                }

            }

            //check to see if we have any data.
            //if we do,then let's write it
            if (!string.IsNullOrEmpty(writeData))
            {
                this.WriteData(project, surveyquestion.SurveyQuestionID, 0, writeData, "", 0, "", true);

                //now reload the survey data
                this.LoadSurveyData();
            }

            return;
        }

        public void CheckUserSurveyUpdateFields(Project project)
        {

            //find age
            SurveyQuestion findSurveyQuestion = project.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_VERBATIM_AGE);
            if (findSurveyQuestion.SurveyQuestionID == 0)
            {
                findSurveyQuestion = project.GetSurveyQuestion("AGE");
            }
            if (findSurveyQuestion.SurveyQuestionID > 0)
            {
                //get the answer (the zip code entered)
                string userAnswer = this.GetData(findSurveyQuestion.SurveyQuestionID);
                this.Update("SurveyAge", userAnswer);
            }

            //find sex
            findSurveyQuestion = project.GetSurveyQuestion("SEX");
            if (findSurveyQuestion.SurveyQuestionID > 0)
            {
                //get the answer (the zip code entered)
                string userAnswer = this.GetData(findSurveyQuestion.SurveyQuestionID);
                this.Update("SurveySex", userAnswer);
            }

            findSurveyQuestion = project.GetSurveyQuestion("RACE");
            if (findSurveyQuestion.SurveyQuestionID > 0)

                //find zip
                findSurveyQuestion = project.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_VERBATIM_ZIP);
            if (findSurveyQuestion.SurveyQuestionID == 0)
            {
                findSurveyQuestion = project.GetSurveyQuestion("ZIP");
            }
            if (findSurveyQuestion.SurveyQuestionID > 0)
            {
                //get the answer (the zip code entered)
                string userAnswer = this.GetData(findSurveyQuestion.SurveyQuestionID);
                this.Update("SurveyZip", userAnswer);
            }
            return;
        }

        public void CheckEmailUpdate(Project project)
        {
            //we need to find the "EMAIL" question
            SurveyQuestion findSurveyQuestion = project.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_VERBATIM_EMAIL);

            //check to see if we found it, if not try another way
            if (findSurveyQuestion.SurveyQuestionID == 0)
            {
                findSurveyQuestion = project.GetSurveyQuestion("EMAIL");
            }


            if (findSurveyQuestion.SurveyQuestionID > 0)
            {
                //get their email
                string userAnswer = this.GetData(findSurveyQuestion.SurveyQuestionID);
                this.Update("SurveyEmail", userAnswer);
                this.SurveyEmail = userAnswer;
            }
        }

        public int LoadSurveyQuestions(Project project)
        {
            //this will get all the questions and then loop through all the questions and see which one has the last piece of data
            int newQuestionCount = 0;

            //we want to put the survey questions in the user order
            //so create a temporary array of survey questions, the same length as the survey length
            SurveyQuestion[] temp = new SurveyQuestion[project.SurveyQuestions.Length];

            //take the users question order and put it in a string array
            //so we can loop through them
            String[] questionOrder = Functions.Split(this.QuestionOrder, ",");

            //now loop through all the options in the question order
            //this will rebuilt it in the proper order and put it in the temp variable
            for (int counter = 0; counter < questionOrder.Length; counter++)
            {
                int userSurveyQuestionID = Functions.cmm_cint(questionOrder[counter]);

                //now loop through all the SQs in the survey and find the one that matches
                //the one in the user Question Order
                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    //if they match up
                    int projectSurveyQuestionID = project.SurveyQuestions[questionCounter].SurveyQuestionID;
                    if (userSurveyQuestionID == projectSurveyQuestionID)
                    {
                        //increment the counter

                        temp[newQuestionCount] = new SurveyQuestion();

                        //update the temp SQ with the actual SQ
                        temp[newQuestionCount] = project.SurveyQuestions[questionCounter];
                        temp[newQuestionCount].DataChecked = false;
                        newQuestionCount++;
                        break;
                    }
                }
            }

            //now that we have looped through all of the user questions, 
            //let's resize it down to the final size            
            Array.Resize(ref temp, newQuestionCount);

            //now make the userSurvey.SurveyQuestion the temp list
            this.SurveyQuestion = temp;

            return 0;
        }

        public static void ReprocessQuotasBatch(string userSurveyIDList = "")
        {
            string[] userSurveyArray = Functions.Split(userSurveyIDList, ",");
            CMM.Project project = null;

            for (int counter = 0; counter < userSurveyArray.Length; counter++)
            {
                int userSurveyID = Functions.cmm_cint(userSurveyArray[counter]);
                if (userSurveyID > 0)
                {
                    CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
                    if (project == null)
                    {
                        project = new CMM.Project(userSurvey.ProjectID, "questions,filters,quotas");
                    }

                    int surveyQuestionID = 0;
                    for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                    {
                        if (project.SurveyQuestions[questionCounter].SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK)
                        {
                            surveyQuestionID = project.SurveyQuestions[questionCounter].SurveyQuestionID;
                            break;
                        }
                    }

                    UserSurvey.ReprocessQuotas(userSurveyID, surveyQuestionID.ToString(), false, project, false);
                }
            }

            project.UpdateQuotaCount();

        }
        public static string ReprocessQuotas(int userSurveyID = 0, string surveyQuestions = "", bool byPassQuotaFull = false, Project project = null, bool updateSurveyQuotaCounter = true)
        {
            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            if (string.IsNullOrEmpty(surveyQuestions))
            {
                surveyQuestions = Functions.FormData("SurveyQuestionID");
            }

            if (string.IsNullOrEmpty(surveyQuestions))
            {
                return CMM.JSON.jsonWrite(false, "You didn't select an Quota Checks");
            }

            if (!string.IsNullOrEmpty(Functions.FormData("ByPassQuotas")))
            {
                byPassQuotaFull = Functions.cmm_cbool(Functions.FormData("ByPassQuotas"));
            }

            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
            userSurvey.LoadSurveyData();

            if (project == null)
            {
                project = new CMM.Project(userSurvey.ProjectID, "questions,filters,quotas");
            }


            string tempFinalStatus = userSurvey.FinalStatus;
            string tempFinalStatusDate = Functions.cmm_cstr(userSurvey.FinalStatusDate);

            userSurvey.ClearQuotas();
            userSurvey.Update("FinalStatus", "", true);
            userSurvey.Update("FinalStatusDate", "", true);

            userSurvey.Notes = Functions.AddNote(userSurvey.Notes, "Reprocessed Quotas");
            userSurvey.Update("Notes", userSurvey.Notes, true);

            string[] surveyQuestionList = Functions.Split(surveyQuestions, ",");

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionList[counter]);
                if (surveyQuestionID > 0)
                {
                    CMM.SurveyQuestion surveyQuestion = project.GetSurveyQuestion(surveyQuestionID);
                    if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK)
                    {
                        //let's check to see if they qualified for the quotacheck
                        userSurvey.ProcessQuotas(project, surveyQuestion.SurveyQuestionID, byPassQuotaFull);

                        //Now write the data to the database, with the new merged data					
                        userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, "Checked", "[VERBATIM]", 1);
                    }
                }
            }

            if (updateSurveyQuotaCounter)
            {
                project.UpdateQuotaCount();
            }


            userSurvey = new CMM.UserSurvey(userSurveyID);
            if ((string.IsNullOrEmpty(userSurvey.FinalStatus)) && (tempFinalStatus == "COM"))
            {
                userSurvey.Update("FinalStatus", tempFinalStatus);
                userSurvey.Update("FinalStatusDate", tempFinalStatusDate);
            }

            return CMM.JSON.jsonWrite(true, "success");

        }


        public static string ReprocessAllUserQuotas(int userSurveyID = 0, string surveyQuestions = "", bool byPassQuotaFull = false, Project project = null, bool updateSurveyQuotaCounter = true)
        {
            if (userSurveyID == 0)
            {
                userSurveyID = Functions.cmm_cint(Functions.FormData("usid"));
            }

            if (userSurveyID == 0)
            {
                return CMM.JSON.jsonWrite(false, "This isn't a valid USID");
            }

            if (string.IsNullOrEmpty(surveyQuestions))
            {
                surveyQuestions = Functions.FormData("SurveyQuestionID");
            }

            if (string.IsNullOrEmpty(surveyQuestions))
            {
                return CMM.JSON.jsonWrite(false, "You didn't select an Quota Checks");
            }

            if (!string.IsNullOrEmpty(Functions.FormData("ByPassQuotas")))
            {
                byPassQuotaFull = Functions.cmm_cbool(Functions.FormData("ByPassQuotas"));
            }

            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
            userSurvey.LoadSurveyData();

            if (project == null)
            {
                project = new CMM.Project(userSurvey.ProjectID, "questions,filters,quotas");
            }


            string tempFinalStatus = userSurvey.FinalStatus;
            string tempFinalStatusDate = Functions.cmm_cstr(userSurvey.FinalStatusDate);

            userSurvey.ClearQuotas();
            userSurvey.Update("FinalStatus", "", true);
            userSurvey.Update("FinalStatusDate", "", true);

            userSurvey.Notes = Functions.AddNote(userSurvey.Notes, "Reprocessed Quotas");
            userSurvey.Update("Notes", userSurvey.Notes, true);

            string[] surveyQuestionList = Functions.Split(surveyQuestions, ",");

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionList[counter]);
                if (surveyQuestionID > 0)
                {
                    CMM.SurveyQuestion surveyQuestion = project.GetSurveyQuestion(surveyQuestionID);
                    if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK)
                    {
                        //let's check to see if they qualified for the quotacheck
                        userSurvey.ProcessQuotas(project, surveyQuestion.SurveyQuestionID, byPassQuotaFull);

                        //Now write the data to the database, with the new merged data					
                        userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, "Checked", "[VERBATIM]", 1);
                    }
                }
            }

            if (updateSurveyQuotaCounter)
            {
                project.UpdateQuotaCount();
            }


            userSurvey = new CMM.UserSurvey(userSurveyID);
            if ((string.IsNullOrEmpty(userSurvey.FinalStatus)) & (tempFinalStatus == "COM"))
            {
                userSurvey.Update("FinalStatus", tempFinalStatus);
                userSurvey.Update("FinalStatusDate", tempFinalStatusDate);
            }
            return CMM.JSON.jsonWrite(true, "success");

        }




        public SurveyQuestion[] NextSurveyQuestionList2023(ref Project project, int focusGroupSurveyQuestionID = 0)
        {
            bool bFinished = false;
            int trackCounter = 0;
            bool bMatrixBlock = false;
            bool bPageBlock = false;
            int nCurretPageBlockID = 0;
            int nCurrentMatrixBlockID = 0;
            string updateValue = "";

            bool validatedOptions = true;


            //initialze the questions to ask, and the first one just incase there is none
            SurveyQuestion[] askSurveyQuestion = new CMM.SurveyQuestion[1];
            askSurveyQuestion[0] = new CMM.SurveyQuestion();

            //load the Survey Questions in the USERSURVEY ORDER and then return the sqCounter where to start
            int sqCounter = this.LoadSurveyQuestions(project);
            int numQuestionsToAsk = 0;

            //mostly used for FocusGroup Projects
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            Personnel projectManager = null;
            int modGuideProjectID = 0;
            UserSurvey newUserSurvey = null;
            if (salesOrder.ProjectTypeID == Globals.FOCUSBLOG)
            {
                projectManager = new Personnel(salesOrder.ProjectManagerID);
                modGuideProjectID = salesOrder.GetMODGuideProjectID();
            }


            try
            {
                //now let's loop through each question starting at the users last question and see what step(s) we need to take
                while ((sqCounter <= this.SurveyQuestion.Length) && (!bFinished) && (trackCounter < 10000))
                {
                    //we just want to have a tracker so that if we get into an endless loop
                    //it doesn't crash the server
                    trackCounter++;

                    //create a shortcut for the current question to use
                    SurveyQuestion currentSurveyQuestion = this.SurveyQuestion[sqCounter];

                    Console.WriteLine("currentSurveyQuestion: " + currentSurveyQuestion.SurveyQuestionID);
                    if (currentSurveyQuestion.SurveyQuestionID == 771557)
                    {
                        Console.WriteLine("Here");
                    }

                    //make sure the find and replace is clear
                    currentSurveyQuestion.FindAndReplaceClear();

                    //tag the survey question language so we know what to show
                    currentSurveyQuestion.UserLanguage = this.SurveyLanguage;

                    //let's see if we ahve data for this question
                    bool hasQuestionData = this.HasData(currentSurveyQuestion.SurveyQuestionID);

                    //setup the response list
                    switch (currentSurveyQuestion.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_PROMPT_PAGE:
                        case Globals.QUESTIONTYPE_FG_DISCUSSION:
                        case Globals.QUESTIONTYPE_LANGUAGE:
                            #region


                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                            }
                            else
                            {
                                currentSurveyQuestion.ShowQuestion = true;
                                numQuestionsToAsk++;
                                bFinished = true;
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DATA_STORE:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                #region
                                //******************************************************************************
                                //if we don't have data....let's see if we have UPDATES that we can do
                                //******************************************************************************
                                if (!hasQuestionData)
                                {
                                    //******************************************************************************
                                    //if we don't have data....let's see if we have UPDATES that we can do
                                    //******************************************************************************
                                    this.CheckResponseUpdate(currentSurveyQuestion, project);
                                }

                                //******************************************************************************
                                //Data Store, We don't want to do anything so go to next question
                                //******************************************************************************
                                sqCounter++;
                                break;
                                #endregion
                            }

                            break;
                        #endregion

                        case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                #region
                                //******************************************************************************
                                //if we don't have data....let's see if we have UPDATES that we can do
                                //******************************************************************************
                                if (!hasQuestionData)
                                {
                                    //******************************************************************************
                                    //if we don't have data....let's see if we have UPDATES that we can do
                                    //******************************************************************************
                                    this.CheckResponseUpdateSurveyVariable(currentSurveyQuestion, project);
                                }

                                //******************************************************************************
                                //Data Store, We don't want to do anything so go to next question
                                //******************************************************************************
                                sqCounter++;
                                break;
                                #endregion
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_AUDIO:

                        case Globals.QUESTIONTYPE_IMAGE:
                        case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                        case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:

                        case Globals.QUESTIONTYPE_RESPONSELIST:
                        case Globals.QUESTIONTYPE_STATION_ROSTER:

                        case Globals.QUESTIONTYPE_VIDEO:
                        case Globals.QUESTIONTYPE_EVPP_LIST:
                        case Globals.QUESTIONTYPE_SVPP_LIST:

                            #region
                            currentSurveyQuestion.HideNextButton = true;
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            currentSurveyQuestion.SurveySetupResponseList(this, project);

                            switch (this.SurveyLanguage)
                            {
                                case Globals.LANGUAGE_SPANISH:
                                    string tempSpanishFile = "spanish_" + currentSurveyQuestion.Param_Filename;
                                    if (CMM.Media.SurveyMediaFileExits(this.ProjectID, tempSpanishFile))
                                    {
                                        currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, tempSpanishFile);
                                    }
                                    else
                                    {
                                        currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                    }
                                    break;
                                default:
                                    currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                    break;
                            }

                            //******************************************************************************
                            //we want to see if they have data for this question
                            //******************************************************************************
                            if (hasQuestionData)
                            {
                                sqCounter++;
                            }
                            else //no data
                            {
                                //******************************************************************************
                                //mark the question as beening needed to show 
                                //******************************************************************************
                                currentSurveyQuestion.ShowQuestion = true;

                                switch (currentSurveyQuestion.SurveyQuestionTypeID)
                                {
                                    case Globals.QUESTIONTYPE_VIDEO:
                                    case Globals.QUESTIONTYPE_AUDIO:
                                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:

                                    case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                                        project.mediaSecs = currentSurveyQuestion.Param_PlayLength;
                                        project.hasMedia = true;
                                        break;
                                }
                                //******************************************************************************
                                //if we're not within a page block, then we want to 
                                //finish looping through the questions
                                //******************************************************************************
                                if (!bMatrixBlock)
                                {

                                    //******************************************************************************
                                    //we are done looking for questions
                                    //******************************************************************************
                                    if (!bPageBlock)
                                    {
                                        //******************************************************************************
                                        //let's us know we have some questions (just not sure how many) to ask
                                        //******************************************************************************
                                        bFinished = true;
                                    }
                                    else
                                    {
                                        sqCounter++;
                                    }
                                    currentSurveyQuestion.ShowQuestion = true;
                                    numQuestionsToAsk++;

                                }
                                else
                                {

                                    currentSurveyQuestion.MatrixBlockID = nCurrentMatrixBlockID;
                                    currentSurveyQuestion.ShowQuestion = true;
                                    currentSurveyQuestion.SurveySetupResponseList(this, project);
                                    numQuestionsToAsk++;

                                    //******************************************************************************
                                    //move to the next question in the list
                                    //******************************************************************************
                                    sqCounter++;
                                } //(bMatrixBlock == false)
                            } //(hasQuestionData)
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                        case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                        case Globals.QUESTIONTYPE_VERBATIM_TEXT:

                        case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                        case Globals.QUESTIONTYPE_VERBATIM_NAME:
                        case Globals.QUESTIONTYPE_VERBATIM_AGE:
                        case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                        case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                        case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                            #region

                            currentSurveyQuestion.HideNextButton = true;
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);


                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                currentSurveyQuestion.SurveySetupResponseList(this, project);

                                switch (this.SurveyLanguage)
                                {
                                    case Globals.LANGUAGE_SPANISH:
                                        string tempSpanishFile = "spanish_" + currentSurveyQuestion.Param_Filename;
                                        if (CMM.Media.SurveyMediaFileExits(this.ProjectID, tempSpanishFile))
                                        {
                                            currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, tempSpanishFile);
                                        }
                                        else
                                        {
                                            currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                        }
                                        break;
                                    default:
                                        currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                        break;
                                }
                                switch (currentSurveyQuestion.SurveyQuestionTypeID)
                                {
                                    case Globals.QUESTIONTYPE_DATA_STORE:
                                        #region
                                        //******************************************************************************
                                        //if we don't have data....let's see if we have UPDATES that we can do
                                        //******************************************************************************
                                        if (!hasQuestionData)
                                        {
                                            //******************************************************************************
                                            //if we don't have data....let's see if we have UPDATES that we can do
                                            //******************************************************************************
                                            this.CheckResponseUpdate(currentSurveyQuestion, project);
                                        }

                                        //******************************************************************************
                                        //Data Store, We don't want to do anything so go to next question
                                        //******************************************************************************
                                        sqCounter++;
                                        break;
                                    #endregion
                                    case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                                        #region
                                        //******************************************************************************
                                        //if we don't have data....let's see if we have UPDATES that we can do
                                        //******************************************************************************
                                        if (!hasQuestionData)
                                        {
                                            //******************************************************************************
                                            //if we don't have data....let's see if we have UPDATES that we can do
                                            //******************************************************************************
                                            this.CheckResponseUpdateSurveyVariable(currentSurveyQuestion, project);
                                        }

                                        //******************************************************************************
                                        //Data Store, We don't want to do anything so go to next question
                                        //******************************************************************************
                                        sqCounter++;
                                        break;
                                    #endregion
                                    default: //Basic questions (Response List, Verbatims, etc)
                                        #region
                                        //******************************************************************************
                                        //we want to see if they have data for this question
                                        //******************************************************************************
                                        if (hasQuestionData)
                                        {
                                            sqCounter++;
                                        }
                                        else //no data
                                        {
                                            //******************************************************************************
                                            //mark the question as beening needed to show 
                                            //******************************************************************************
                                            currentSurveyQuestion.ShowQuestion = true;

                                            switch (currentSurveyQuestion.SurveyQuestionTypeID)
                                            {
                                                case Globals.QUESTIONTYPE_VIDEO:
                                                case Globals.QUESTIONTYPE_AUDIO:
                                                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                                                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                                                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:

                                                    project.mediaSecs = currentSurveyQuestion.Param_PlayLength;
                                                    project.hasMedia = true;
                                                    break;
                                            }
                                            //******************************************************************************
                                            //if we're not within a page block, then we want to 
                                            //finish looping through the questions
                                            //******************************************************************************
                                            if (!bMatrixBlock)
                                            {
                                                //******************************************************************************
                                                //we are done looking for questions
                                                //******************************************************************************
                                                if (!bPageBlock)
                                                {
                                                    bFinished = true;
                                                }
                                                else
                                                {
                                                    sqCounter++;
                                                }
                                                //******************************************************************************
                                                //let's us know we have some questions (just not sure how many) to ask
                                                //******************************************************************************
                                                currentSurveyQuestion.ShowQuestion = true;
                                                numQuestionsToAsk++;
                                            }
                                            else
                                            {
                                                //******************************************************************************
                                                //we want to continue to see if we have more questions to show
                                                //******************************************************************************
                                                if (bMatrixBlock)
                                                {
                                                    currentSurveyQuestion.MatrixBlockID = nCurrentMatrixBlockID;
                                                }

                                                //******************************************************************************
                                                //let's us know we have some questions (just not sure how many) to ask
                                                //******************************************************************************
                                                currentSurveyQuestion.ShowQuestion = true;
                                                numQuestionsToAsk++;
                                                //******************************************************************************
                                                //move to the next question in the list
                                                //******************************************************************************
                                                sqCounter++;
                                            } //(bMatrixBlock == false)
                                        } //(hasQuestionData)
                                        break;
                                        #endregion
                                }



                            }
                            else
                            {

                                //******************************************************************************
                                //move to the next question in the list
                                //******************************************************************************
                                sqCounter++;
                            }
                            //Validated
                            #endregion
                            break;
                        //the following  should just be skipped
                        case Globals.QUESTIONTYPE_GROUP:
                        case Globals.QUESTIONTYPE_ROTATE:
                        case Globals.QUESTIONTYPE_GLOBAL_PARAMETERS:
                        case Globals.QUESTIONTYPE_PDF_NOTES:
                        case Globals.QUESTIONTYPE_HEADER:
                            #region
                            //******************************************************************************
                            // this should never get here, but just in case
                            //******************************************************************************
                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_SKIP:
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);

                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //******************************************************************************
                                //let's find the location of the question to skip to
                                //******************************************************************************
                                //if we want to reset the data (of the question we are skipping to)
                                if (currentSurveyQuestion.Param_ResetData)
                                {
                                    int dataID = this.GetDataID(currentSurveyQuestion.SkipToSurveyQuestionID);
                                    if (dataID > 0)
                                    {
                                        //remove the data and refresh the data
                                        UserSurvey.RemoveSpecificDataByDataID(this.UserSurveyID, dataID);
                                        this.LoadSurveyData();
                                    }
                                }
                                sqCounter = this.SurveyQuestionLocation(currentSurveyQuestion.SkipToSurveyQuestionID);
                            }
                            else
                            {
                                //******************************************************************************
                                //move to the next question in the list
                                //******************************************************************************
                                sqCounter++;
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FINISHED: //7 RDGChecked
                            #region

                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);

                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                if (this.HasData(currentSurveyQuestion.SurveyQuestionID))
                                {
                                    //******************************************************************************
                                    //move to the next question in the list
                                    //******************************************************************************
                                    sqCounter++;
                                }
                                else
                                {
                                    bFinished = true;
                                }


                                //if we want to redirect based on the final status and we have a final status then redirect
                                if (currentSurveyQuestion.Param_RedirectFinalStatus)
                                {
                                    this.Update("FinalStatusRedirect", 1);
                                    CMM.SurveyPanel.Redirect(project, this, currentSurveyQuestion.SurveyQuestionID);
                                }


                            }

                            currentSurveyQuestion.ShowQuestion = true;
                            numQuestionsToAsk++;
                            bFinished = true;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DATAUPDATE: //9 RDGChecked
                            #region
                            string sUpdateValue = currentSurveyQuestion.UpdateValue;
                            string sNewDataAnswer = "";
                            string sExtraQuestionData = "";


                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }


                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //Check to see if there is data for this already
                                if (!this.HasData(currentSurveyQuestion.SurveyQuestionID))
                                {
                                    #region
                                    switch (sUpdateValue)
                                    {
                                        case "Blank Out Data":
                                            sNewDataAnswer = "";
                                            break;
                                        case "Answer Count":
                                            //This will get the data for the Question we want to see how many 
                                            //were answered
                                            sExtraQuestionData = this.GetData(currentSurveyQuestion.CoinFlipSurveyQuestionID);
                                            sNewDataAnswer = Functions.cmm_cstr(Functions.cmm_arraycount(sExtraQuestionData));
                                            break;
                                        default:
                                            if (project.SurveyQuestions[sqCounter].Param_AppendRecords)
                                            {
                                                //if they do, then we want to take the value and merge it with previous data (if it exists)
                                                sNewDataAnswer = this.CombineData(currentSurveyQuestion.UpdateSurveyQuestionID, sUpdateValue);
                                            }
                                            else
                                            {
                                                sNewDataAnswer = sUpdateValue;
                                            }
                                            break;
                                    }

                                    //Now write the data to the database, with the new merged data					
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "EXECUTED", "[VERBATIM]", 1);

                                    this.WriteData(project, currentSurveyQuestion.UpdateSurveyQuestionID, 0, sNewDataAnswer, "", 1, "", false);

                                    //let's get the question we want to update
                                    SurveyQuestion tempSurveyQuestion = new SurveyQuestion(currentSurveyQuestion.UpdateSurveyQuestionID);
                                    //             this.UpdateProfileData(tempSurveyQuestion, sNewDataAnswer);
                                    this.LoadSurveyData();
                                    #endregion
                                }
                            }
                            //goto the next question
                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_IP_ADDRESS:
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //******************************************************************************
                                //Check to see if there is data for this already
                                //******************************************************************************
                                if (this.HasData(currentSurveyQuestion.SurveyQuestionID) == false)
                                {
                                    //******************************************************************************
                                    //Call the function that will randomly pick one
                                    //******************************************************************************
                                    updateValue = Functions.GetIPAddress();

                                    //******************************************************************************
                                    //Now write the data to the database					
                                    //******************************************************************************
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, updateValue, "[VERBATIM]", 0);
                                }

                            }

                            //goto the next question
                            sqCounter++;

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_SURVEY_PANEL_ID:
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }


                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //******************************************************************************
                                //Check to see if there is data for this already
                                //******************************************************************************
                                if (this.HasData(currentSurveyQuestion.SurveyQuestionID) == false)
                                {
                                    //******************************************************************************
                                    //Call the function that will randomly pick one
                                    //******************************************************************************
                                    updateValue = this.SurveyPanelID.ToString();

                                    //******************************************************************************
                                    //Now write the data to the database					
                                    //******************************************************************************
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, updateValue, "[VERBATIM]", 0);
                                }

                            }

                            //goto the next question
                            sqCounter++;

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DEVICE_TYPE:
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }


                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //******************************************************************************
                                //Check to see if there is data for this already
                                //******************************************************************************
                                if (this.HasData(currentSurveyQuestion.SurveyQuestionID) == false)
                                {
                                    //******************************************************************************
                                    //Call the function that will randomly pick one
                                    //******************************************************************************
                                    updateValue = Functions.FormData("DeviceType");

                                    //******************************************************************************
                                    //Now write the data to the database					
                                    //******************************************************************************
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, updateValue, "[VERBATIM]", 0);
                                }

                            }

                            //goto the next question
                            sqCounter++;

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_ENTRY_LINK_PARAMETER:
                            #region
                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_QUOTACHECK: //10 RDGChecked
                            #region
                            //If it's a walkthrough then we want to recheck and see if there is data
                            //if there isn't user data, then we haven't checked quotas yet
                            //so let's check them.  If we have checked them, we don't want to check them 
                            //again, just in case the quotas are now full
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //Check to see if there is data for this already
                            if (!this.HasData(currentSurveyQuestion.SurveyQuestionID))
                            {

                                //if it's validated and Param_FilterOption = YES (means we want to show this question)
                                if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                                {
                                    #region

                                    if ((this.WalkThrough) | (!this.HasData(currentSurveyQuestion.SurveyQuestionID)))
                                    {

                                        //if it's a walkthrough, then we want to clear out the FINAL STATUS
                                        if (this.WalkThrough)
                                        {
                                            this.ClearQuotas();
                                            this.Update("FinalStatus", "");
                                            this.Update("FinalStatusDate", "");
                                        }


                                        //djr 1.29.2020
                                        //if it's an iHeartMedai SP and we want to bypass, do nothing, otherwise process quotas
                                        if ((currentSurveyQuestion.QuotaCheckByPassIHeart) && (this.SurveyPanelID == Globals.SURVEYPANEL_IHEARTMEDIA))
                                        {

                                        }
                                        else
                                        {
                                            //let's check to see if they qualified for the quotacheck
                                            this.ProcessQuotas(project, currentSurveyQuestion.SurveyQuestionID, false);
                                        }



                                        //Now write the data to the database, with the new merged data					
                                        this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "Checked", "[VERBATIM]", 1);


                                        //DJR - 3.30.14
                                        //if we don't want to redirect after the final status has been figured
                                        if ((!currentSurveyQuestion.Param_RedirectFinalStatus))
                                        {
                                            //then update the usersurvey record to not check final status
                                            //by default it is set to 1
                                            this.Update("FinalStatusRedirect", this.FinalStatusRedirect);
                                        }
                                    }

                                    //increment and move on
                                    sqCounter++;
                                    #endregion
                                }//if validateotpoins                                   

                                //if we want to redirect based on the final status and we have a final status then redirect
                                if ((currentSurveyQuestion.Param_RedirectFinalStatus) & (!string.IsNullOrEmpty(this.FinalStatus)))
                                {
                                    if (!this.WalkThrough)
                                    {
                                        this.Update("FinalStatusRedirect", 1);
                                        CMM.SurveyPanel.Redirect(project, this, currentSurveyQuestion.SurveyQuestionID);
                                    }
                                }
                            }
                            else
                            {
                                sqCounter++;
                                break;
                            }

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DUPE_CHECK: //10 RDGChecked
                            #region
                            //If it's a walkthrough then we want to recheck and see if there is data
                            //if there isn't user data, then we haven't checked quotas yet
                            //so let's check them.  If we have checked them, we don't want to check them 
                            //again, just in case the quotas are now full
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //Check to see if there is data for this already
                            if (!this.HasData(currentSurveyQuestion.SurveyQuestionID))
                            {
                                //if it's validated and Param_FilterOption = YES (means we want to show this question)
                                if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                                {
                                    #region

                                    if ((this.WalkThrough) | (!this.HasData(currentSurveyQuestion.SurveyQuestionID)))
                                    {
                                        this.ProcessDupeCheck(project, currentSurveyQuestion.SurveyQuestionID);

                                        //Now write the data to the database, with the new merged data					
                                        this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "Checked", "[VERBATIM]", 1);
                                    }

                                    //increment and move on
                                    sqCounter++;
                                    #endregion
                                }//if validateotpoins                                   

                                //if we want to redirect based on the final status and we have a final status then redirect
                                if ((currentSurveyQuestion.Param_RedirectFinalStatus) & (!string.IsNullOrEmpty(this.FinalStatus)))
                                {
                                    if (!this.WalkThrough)
                                    {
                                        this.Update("FinalStatusRedirect", 1);
                                        CMM.SurveyPanel.Redirect(project, this, currentSurveyQuestion.SurveyQuestionID);
                                    }
                                }
                            }
                            else
                            {
                                sqCounter++;
                                break;
                            }

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_COIN_FLIP://11 RDGChecked
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                //******************************************************************************
                                //Check to see if there is data for this already
                                //******************************************************************************
                                if (this.HasData(currentSurveyQuestion.SurveyQuestionID) == false)
                                {
                                    //******************************************************************************
                                    //Call the function that will randomly pick one
                                    //******************************************************************************
                                    updateValue = this.CoinFlipData(currentSurveyQuestion.CoinFlipSurveyQuestionID);

                                    //******************************************************************************
                                    //Now write the data to the database					
                                    //******************************************************************************
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, updateValue, "[VERBATIM]", 0);
                                }
                            }
                            //******************************************************************************
                            //move to next question
                            //******************************************************************************
                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_VERISOUL:
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //******************************************************************************
                            //Check to see if there is data for this already
                            //******************************************************************************
                            if (this.HasData(currentSurveyQuestion.SurveyQuestionID) == false)
                            {
                                if (this.WalkThrough)
                                {
                                    updateValue = "Walkthrough";
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(this.VerisoulSessionID))
                                    {
                                        updateValue = "No Session ID Found";
                                    }
                                    else
                                    {
                                        updateValue = this.VerisoulResult;
                                        if (string.IsNullOrEmpty(updateValue))
                                        {
                                            updateValue = "--";
                                        }
                                    }
                                }

                                //******************************************************************************
                                //Now write the data to the database					
                                //******************************************************************************
                                this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, updateValue, "[VERBATIM]", 0);
                                //dionx CMM.VerisoulCMM.UpdateFinalStatus(this);

                            }


                            //goto the next question
                            sqCounter++;

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_CHECK_AUDIO: //13 RDGChecked
                            #region                            
                            currentSurveyQuestion.HideNextButton = true;
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //if we have data, then move to the next question
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                numQuestionsToAsk++;
                                currentSurveyQuestion.AllowQuickAnswer = true;
                                currentSurveyQuestion.BuildResponseListCheckAudio();
                                currentSurveyQuestion.RefreshOnProcessQuestion = true;
                                currentSurveyQuestion.SurveySetupResponseList(this, project);

                                //******************************************************************************
                                //if we don't have any text in the box then use the template
                                //******************************************************************************
                                if (currentSurveyQuestion.EnglishText == "")
                                {
                                    switch (this.SurveyLanguage)
                                    {
                                        case Globals.LANGUAGE_ENGLISH:
                                            EmailTemplateVerbiage audioEnglish = new EmailTemplateVerbiage(83);
                                            currentSurveyQuestion.EnglishText = audioEnglish.EmailBody;
                                            break;
                                        case Globals.LANGUAGE_SPANISH:
                                            EmailTemplateVerbiage audioSpanish = new EmailTemplateVerbiage(84);
                                            currentSurveyQuestion.EnglishText = audioSpanish.EmailBody;
                                            break;
                                    }
                                }
                                currentSurveyQuestion.AudioRandom = Functions.RandomNumber(9, 1);
                                currentSurveyQuestion.MediaFile = Media.FileCheckAudio(currentSurveyQuestion.AudioRandom, this.SurveyLanguage, "mp3");
                                currentSurveyQuestion.ShowQuestion = true;
                                bFinished = true;
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_JUMP_TO_LABEL: //15 RDGChecked
                            #region
                            //******************************************************************************
                            //nothing to this one. No data, it's just a place holder, so move on to the
                            //next question
                            //******************************************************************************

                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_MATRIX: //16 RDGChecked
                        case Globals.QUESTIONTYPE_RANKER: //16 RDGChecked
                            #region
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //If it has, then we want increment the counter, which will mean
                                //bypass this block
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                //******************************************************************************
                                //otherwise we want to see if we are at the end of the block
                                //******************************************************************************
                                if (currentSurveyQuestion.BlockSurveyQuestionID > 0)
                                {
                                    //******************************************************************************
                                    //if we are at the end of the block, then we want to see if there 
                                    //are any questions to be marked to ask
                                    //******************************************************************************
                                    nCurrentMatrixBlockID = 0;
                                    if (!bMatrixBlock)
                                    {
                                        //******************************************************************************
                                        //we couldn't find any more questions to ask, sow we want to mark
                                        //the PAGE BLOCK as processed
                                        //******************************************************************************
                                        this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "PROCESSED", "[VERBATIM]", 1);
                                        this.WriteData(project, currentSurveyQuestion.BlockSurveyQuestionID, 0, "PROCESSED", "[VERBATIM]", 1);
                                        sqCounter++;
                                        bMatrixBlock = false;

                                    }
                                    else
                                    {
                                        //******************************************************************************
                                        //we had questions, but we are at the end of the matrix block, so let's go ask the question(s)				
                                        //******************************************************************************

                                        currentSurveyQuestion.ShowQuestion = true;
                                        numQuestionsToAsk++;
                                        bFinished = true;
                                    }
                                }
                                else
                                {
                                    //******************************************************************************
                                    //******************************************************************************
                                    nCurrentMatrixBlockID = currentSurveyQuestion.SurveyQuestionID;
                                    currentSurveyQuestion.SurveySetupResponseList(this, project);
                                    bMatrixBlock = true;
                                    currentSurveyQuestion.ShowQuestion = true;
                                    numQuestionsToAsk++;
                                    sqCounter++;
                                }
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_PAGE_BLOCK:
                            #region
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //If it has, then we want increment the counter, which will mean
                                //bypass this block
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                //******************************************************************************
                                //otherwise we want to see if we are at the end of the block
                                //******************************************************************************
                                if (currentSurveyQuestion.BlockSurveyQuestionID > 0)
                                {
                                    //******************************************************************************
                                    //if we are at the end of the block, then we want to see if there 
                                    //are any questions to be marked to ask
                                    //******************************************************************************
                                    nCurretPageBlockID = 0;

                                    //******************************************************************************
                                    //we had questions, but we are at the end of the matrix block, so let's go ask the question(s)				
                                    //******************************************************************************

                                    if (numQuestionsToAsk == 0)
                                    {
                                        //******************************************************************************
                                        //we couldn't find any more questions to ask, sow we want to mark
                                        //the PAGE BLOCK as processed
                                        //******************************************************************************
                                        this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "PROCESSED", "[VERBATIM]", 1);
                                        this.WriteData(project, currentSurveyQuestion.BlockSurveyQuestionID, 0, "PROCESSED", "[VERBATIM]", 1);
                                        sqCounter++;
                                        bPageBlock = false;
                                    }
                                    else
                                    {
                                        currentSurveyQuestion.ShowQuestion = false;
                                        bPageBlock = false;
                                        bFinished = true;
                                    }

                                }
                                else
                                {
                                    //******************************************************************************
                                    //******************************************************************************
                                    nCurretPageBlockID = currentSurveyQuestion.SurveyQuestionID;
                                    bPageBlock = true;
                                    currentSurveyQuestion.ShowQuestion = false;
                                    sqCounter++;
                                }
                            }
                            break;
                        #endregion
                        case Globals.QUESTIONTYPE_PROCESS_FINALSTATUS: //29 RDGChecked
                            #region
                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);
                            //if the options are validated and the FilterOption = No (Skip Question)
                            if ((validatedOptions) & (!currentSurveyQuestion.Param_FilterOption))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {

                                //******************************************************************************
                                //if they passed the params then redirect them based on their final status
                                //******************************************************************************
                                CMM.SurveyPanel.Redirect(project, this, currentSurveyQuestion.SurveyQuestionID);
                            }
                            else
                            {
                                //******************************************************************************
                                //move to the next question in the list
                                //******************************************************************************
                                sqCounter++;
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_STAR_RATING:
                            #region                    


                            currentSurveyQuestion.HideNextButton = true;
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //if we have data, then move to the next question
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                currentSurveyQuestion.SurveySetupResponseList(this, project);
                                currentSurveyQuestion.ShowQuestion = true;
                                numQuestionsToAsk++;
                                bFinished = true;
                            }
                            #endregion
                            break;

                        case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                        case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                            #region    

                            currentSurveyQuestion.HideNextButton = true;
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //if we have data, then move to the next question
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                switch (this.SurveyLanguage)
                                {
                                    case Globals.LANGUAGE_SPANISH:
                                        string tempSpanishFile = "spanish_" + currentSurveyQuestion.Param_Filename;
                                        if (CMM.Media.SurveyMediaFileExits(this.ProjectID, tempSpanishFile))
                                        {
                                            currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, tempSpanishFile);
                                        }
                                        else
                                        {
                                            currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                        }
                                        break;
                                    default:
                                        currentSurveyQuestion.MediaFile = Media.SurveyMediaFilePath(currentSurveyQuestion.ProjectID, this.UserSurveyID, currentSurveyQuestion.Param_Filename);
                                        break;
                                }

                                currentSurveyQuestion.SurveySetupResponseList(this, project);
                                currentSurveyQuestion.ShowQuestion = true;
                                numQuestionsToAsk++;
                                bFinished = true;
                            }
                            #endregion
                            break;

                        case Globals.QUESTIONTYPE_FG_ROOM:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }


                            #region                                   
                            //******************************************************************************
                            //if we don't have data....let's see if we have UPDATES that we can do
                            //******************************************************************************
                            this.CheckFocusBlogRoomUpdate(currentSurveyQuestion, project, this);

                            //******************************************************************************
                            //Data Store, We don't want to do anything so go to next question
                            //******************************************************************************
                            #endregion


                            sqCounter++;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_MARKET_BY_ZIP:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            validatedOptions = ResearchFM.ValidateOptions(this, project, currentSurveyQuestion.SurveyQuestionID, 0, 0, 0);

                            //if it's validated and Param_FilterOption = YES (means we want to show this question)
                            if ((validatedOptions) & (currentSurveyQuestion.Param_FilterOption))
                            {
                                #region                                   
                                //******************************************************************************
                                //if we don't have data....let's see if we have UPDATES that we can do
                                //******************************************************************************
                                this.CheckMarketByZipUpdate(currentSurveyQuestion, project);

                                //******************************************************************************
                                //Data Store, We don't want to do anything so go to next question
                                //******************************************************************************
                                sqCounter++;
                                break;
                                #endregion
                            }

                            #endregion
                            break;

                        case Globals.QUESTIONTYPE_FG_CLOSING:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //this will update the SurveyEmail
                            CheckEmailUpdate(project);


                            if (currentSurveyQuestion.SendEmail)
                            {

                                newUserSurvey = new UserSurvey(this.MODGuideUserSurveyID);

                                Market newUserMarket = new Market(newUserSurvey.SurveyUserMarketID);

                                //this will get the email
                                CMM.EmailTemplateVerbiage emailTemplateVerbiage = new CMM.EmailTemplateVerbiage(currentSurveyQuestion.EmailTemplateVerbiageID);

                                //update the verbiaghe with any custom params
                                emailTemplateVerbiage.EmailBody = ResearchFM.UpdateCustomParams(emailTemplateVerbiage.EmailBody, currentSurveyQuestion, this, project);
                                emailTemplateVerbiage.UpdateProjectManagerTags(project);

                                string validationLink = FocusGroupPlatform.ValidationLink_2024(newUserSurvey.UserSurveyID);
                                emailTemplateVerbiage.EmailBody = FocusGroupPlatform.UpdateValidationLinkTags(validationLink, emailTemplateVerbiage.EmailBody);

                                //now send the emai
                                Email focusGroupInviteEmail = new Email(CMM.Email.FOCUSGROUP, 0);

                                focusGroupInviteEmail.To = this.SurveyEmail;

                                //figure out what to put ro the name
                                if (!string.IsNullOrEmpty(projectManager.FGPEmailName))
                                {
                                    focusGroupInviteEmail.FromName = projectManager.FGPEmailName;
                                }

                                //figure out what email it shoudl come from
                                if (!string.IsNullOrEmpty(projectManager.FGPEmailFrom))
                                {
                                    focusGroupInviteEmail.From = projectManager.FGPEmailFrom;
                                }

                                focusGroupInviteEmail.Message = emailTemplateVerbiage.EmailBody;
                                focusGroupInviteEmail.Subject = emailTemplateVerbiage.EmailSubject;

                                if (newUserMarket.MarketID > 0)
                                {
                                    focusGroupInviteEmail.Subject = Functions.cmm_replace(focusGroupInviteEmail.Subject, "[MARKET]", newUserMarket.FocusGroupMarketName);
                                    focusGroupInviteEmail.Message = Functions.cmm_replace(focusGroupInviteEmail.Message, "[MARKET]", newUserMarket.FocusGroupMarketName);
                                }
                                else
                                {
                                    focusGroupInviteEmail.Subject = Functions.cmm_replace(focusGroupInviteEmail.Subject, "[MARKET]", "");
                                    focusGroupInviteEmail.Message = Functions.cmm_replace(focusGroupInviteEmail.Message, "[MARKET]", "");
                                }

                                focusGroupInviteEmail.Subject = ResearchFM.UpdateCustomParams(focusGroupInviteEmail.Subject, currentSurveyQuestion, this, project);
                                focusGroupInviteEmail.Message = ResearchFM.UpdateCustomParams(focusGroupInviteEmail.Message, currentSurveyQuestion, this, project);

                                try
                                {
                                    focusGroupInviteEmail.Send();
                                    if (focusGroupInviteEmail.SendSuccess)
                                    {
                                        newUserSurvey.Update("InviteEmailSent", "getdate()");
                                    }
                                    else
                                    {
                                        newUserSurvey.Update("InviteEmailSentMessage", focusGroupInviteEmail.SendError);

                                    }

                                }
                                catch
                                {

                                }
                            }

                            //Now write the data to the database, with the new merged data					
                            this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "CREATED: " + newUserSurvey.UserSurveyID, "[VERBATIM]", 1);

                            currentSurveyQuestion.ShowQuestion = true;
                            numQuestionsToAsk++;
                            bFinished = true;



                            #endregion

                            break;
                        case Globals.QUESTIONTYPE_FG_SCREEN_NAME:
                            #region
                            //if we already have data, move on to the next question
                            if (hasQuestionData)
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //this will update the SurveyEmail
                            CheckEmailUpdate(project);

                            CheckUserSurveyUpdateFields(project);

                            //make sure we haven't already gotten here (maybe they refreshed the screen)
                            if (this.MODGuideUserSurveyID == 0)
                            {
                                //all users will be unique in the FGP
                                bool userExists = false;

                                if (!userExists)
                                {
                                    //this will create the userSurveyID for 
                                    long newUserSurveyID = this.UserSurvey_AddNew_ChildSurvey(modGuideProjectID);
                                    newUserSurvey = new UserSurvey(newUserSurveyID);



                                    currentSurveyQuestion.ShowQuestion = true;
                                    numQuestionsToAsk++;
                                    bFinished = true;
                                }
                                else
                                {
                                    //user exists
                                    //Now write the data to the database, with the new merged data					
                                    this.WriteData(project, currentSurveyQuestion.SurveyQuestionID, 0, "Duplicate Record", "[VERBATIM]", 1);
                                    this.SetFinalStatus(project, "CMQ");
                                    CMM.SurveyPanel.Redirect(project, this, currentSurveyQuestion.SurveyQuestionID);
                                    currentSurveyQuestion.ShowQuestion = true;
                                    numQuestionsToAsk++;
                                    bFinished = true;
                                }
                            }
                            else
                            {
                                currentSurveyQuestion.ShowQuestion = true;
                                numQuestionsToAsk++;
                                bFinished = true;
                            }
                            #endregion

                            break;
                        case Globals.QUESTIONTYPE_HOOKLIST:
                            #region

                            //let' validate this question, and see if we should ask it
                            if (!ResearchFM.ValidateOptionsSurveyQuestion(this, project, currentSurveyQuestion))
                            {
                                //we just move on to the next question
                                sqCounter++;
                                break;
                            }

                            //get the randomized hook list
                            CMM.SurveyHook[] surveyHookList = SurveyHook.ListRandom(project.ProjectID);

                            //get the number of hooks they have answered
                            int numHooksAnswered = SurveyHook.GetHookAnsweredCount(this);

                            //if we have hit the limit of the group then we are done with thisoone 
                            if ((numHooksAnswered >= currentSurveyQuestion.Param_GroupHooks) && (currentSurveyQuestion.Param_GroupHooks != 0))
                            {
                                sqCounter++;
                                break;
                            }

                            //if the number answered is the total number of hooks, we are done
                            if (numHooksAnswered == surveyHookList.Length)
                            {
                                sqCounter++;
                                break;
                            }

                            //find the next hook
                            CMM.SurveyHook surveyHook = SurveyHook.GetNextHook(surveyHookList, this);

                            //if we can't find a hookd then we are probably done
                            if (surveyHook.SurveyHookID == 0)
                            {
                                sqCounter++;
                                break;
                            }


                            currentSurveyQuestion.SurveySetupResponseList(this, project);
                            currentSurveyQuestion.MediaFile = surveyHook.HookLink;
                            currentSurveyQuestion.ShowQuestion = true;
                            currentSurveyQuestion.HookID = surveyHook.SurveyHookID;
                            numQuestionsToAsk++;
                            bFinished = true;
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                            //we just move on to the next question
                            sqCounter++;
                            break;
                        case Globals.QUESTIONTYPE_RANGE_SLIDER:
                            #region    

                            currentSurveyQuestion.HideNextButton = true;
                            if (hasQuestionData)
                            {
                                //******************************************************************************
                                //if we have data, then move to the next question
                                //******************************************************************************
                                sqCounter++;
                            }
                            else
                            {
                                
                                currentSurveyQuestion.ShowQuestion = true;
                                numQuestionsToAsk++;
                                bFinished = true;
                            }
                            #endregion
                            break;
                        default:
                            #region
                            sqCounter = -1;
                            #endregion
                            break;
                    }//switch  


                }//loop


                //so now reset the askSurveyQuestion to the number of questions to ask
                //loop through all the questions and find the one to ask
                askSurveyQuestion = new CMM.SurveyQuestion[numQuestionsToAsk];
                int askQuestionCounter = 0;
                for (int counter = 0; counter < this.SurveyQuestion.Length; counter++)
                {
                    SurveyQuestion tempSurveyQuestion = this.SurveyQuestion[counter];
                    if (tempSurveyQuestion.ShowQuestion)
                    {
                        askSurveyQuestion[askQuestionCounter] = tempSurveyQuestion;
                        askSurveyQuestion[askQuestionCounter].SurveyQuestionFinalText(this, project);
                        askQuestionCounter++;
                    }
                }
            }
            catch (Exception ex)
            {
                Functions.cmm_write("Error: " + ex.Message);
            }

            return askSurveyQuestion;
        }

        private int SurveyQuestionLocation(int surveyQuestionID)
        {
            //set to -1 for SQCounter reason
            int location = -1;

            for (int counter = 0; counter < this.SurveyQuestion.Length; counter++)
            {
                if (surveyQuestionID == this.SurveyQuestion[counter].SurveyQuestionID)
                {
                    location = counter;
                    break;
                }
            }
            return location;
        }
        public static void JumpToLink(int userSurveyID)
        {
            UserSurvey userSurvey = new UserSurvey(userSurveyID);

            Functions.Redirect(userSurvey.RedirectLink, false);

        }
        public void LoadWalkThroughData()
        {
            //this will only be called when we need to load all the other information for this question

            string answerData = "";

            for (int questionCounter = 0; questionCounter < this.SurveyQuestion.Length; questionCounter++)
            {
                SurveyQuestion tempSurveyQuestion = this.SurveyQuestion[questionCounter];

                answerData = this.GetData(tempSurveyQuestion.SurveyQuestionID, true, true);


                //if we don't have any answers
                answerData = Functions.cmm_defaultValue(answerData, "N/A");
                tempSurveyQuestion.UserSurveyAnswerData = answerData;
                tempSurveyQuestion.UserSurveyAnswerData = Functions.cmm_replace(tempSurveyQuestion.UserSurveyAnswerData, "|", "<br/>", true);

            }
        }

        public SurveyQuestion GetSurveyQuestion(int surveyQuestionID)
        {
            SurveyQuestion tempSurveyQuestion = null;

            for (int counter = 0; counter < this.SurveyQuestion.Length; counter++)
            {
                if (surveyQuestionID == this.SurveyQuestion[counter].SurveyQuestionID)
                {
                    tempSurveyQuestion = this.SurveyQuestion[counter];
                    return tempSurveyQuestion;
                }
            }
            return tempSurveyQuestion;
        }

        public void FinishedProcess(Project project)
        {
            //******************************************************************************
            //Check if they have a final status.  If they do we've already run through this
            //process, otherwise, do the processing
            //******************************************************************************		
            if (string.IsNullOrEmpty(this.FinalStatus))
            {
                //******************************************************************************
                //update the FinalStatus Code
                //******************************************************************************		
                this.SetFinalStatus(project, "COM");
                this.FinalStatus = "COM";
                this.FinalStatusDate = DateTime.Now.ToString();


                project.UpdateQuotaCount();
            }//if FinalStatus
        }

        public string GetRedirectSurveyLink(int surveyQuestionID)
        {
            if ((this.WalkThrough) && (!string.IsNullOrEmpty(this.RedirectLink)))                
            {
                string walkThroughLink = Functions.WebsiteSurveyResearchFM() + "survey/wt_finished.aspx?sqid=" + surveyQuestionID + "&usid=" + this.UserSurveyID1 + "&qqq=" + this.UserSurveyID2;

                return walkThroughLink;
            }

            return this.RedirectLink;
        }


        public bool GetRedirectPageStatus()
        {
            if (this.WalkThrough)
            {
                if (!string.IsNullOrEmpty(this.RedirectLink))
                {
                    return true;
                }
                return false;
            }

            if (!string.IsNullOrEmpty(this.RedirectLink))
            {
                return true;
            }

            return false;
        }

        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(UserSurvey.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.UserSurveyID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.UserSurvey(this.UserSurveyID, caption);
            }
            else
            {
                return CMM.Links.UserSurvey(this.UserSurveyID, this.UserSurveyID.ToString());
            }

        }
        public static UserSurvey[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] userSurveyList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }
            try
            {

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@Type", "usersurvey-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "User.List");
                userSurveyList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    userSurveyList[counter] = new UserSurvey();
                    userSurveyList[counter].LoadRecord(row, "CMM.UserSurvey.Search");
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

            return userSurveyList;

        }


        public void CreateSurveyLinks(Project project = null, SurveyPanel surveyPanel = null, bool includeIPX = false, bool fgpOverride = false)
        {
            if (project == null)
            {
                project = new CMM.Project(this.ProjectID);
            }

            if (surveyPanel == null)
            {
                surveyPanel = new CMM.SurveyPanel(this.SurveyPanelID);
            }



            this.SurveyEntryLink = Project.SurveyEntryLink(project.ProjectID, surveyPanel.SurveyPanelID, this.UserID, this.UserSurveyID, project, surveyPanel, this);


            if ((!string.IsNullOrEmpty(this.SurveyEntryLink)) && (fgpOverride))
            {
                this.CopySurveyEntryLink = this.SurveyEntryLink + "&fgpo=1";
            }

            if ((!string.IsNullOrEmpty(this.SurveyVariable)))
            {
                this.CopySurveyEntryLink += "&rfmsv=" + this.SurveyVariable;
            }
            if (project.FocusGroupMODGuide)
            {
                this.MODGuideValidationLink = FocusGroupPlatform.ValidationLink_2024(this.UserSurveyID);
            }
        }


        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region



        public static int CreateUserSurveyIDV2(Project project, int surveyPanelID, string surveyPanelUserID, string userTag1, string userTag2, string userTag3, string userTag4, string userTag5, bool isWalkThrough, int userID, int nLinkType, int emailSentID, int marketID)
        {

            int userSurveyID = 0;
            string email = "";
            int nWalkThrough = 0;

            //if it's a walk through
            if (isWalkThrough)
            {
                nWalkThrough = 1;
            }

            userSurveyID = FindRecord(project.ProjectID, surveyPanelID, surveyPanelUserID);


            //if we have a userSurveyID, return it
            if (userSurveyID > 0)
            {
                return userSurveyID;
            }



            //_dataSource = Functions.cmm_defaultValue(_dataSource, "N/A");
            email = Functions.cmm_defaultValue(email, "N/A");
            userTag1 = Functions.cmm_defaultValue(userTag1, "N/A");
            userTag2 = Functions.cmm_defaultValue(userTag2, "N/A");
            userTag3 = Functions.cmm_defaultValue(userTag3, "N/A");
            userTag4 = Functions.cmm_defaultValue(userTag4, "N/A");
            userTag5 = Functions.cmm_defaultValue(userTag5, "N/A");


            //if (emailSentID > 0)
            //            {
            ////              rewardValue = EmailRecord.RewardValue(emailSentID);
            //  }



            //let's try and add it
            DatabaseConnect newRecord = new DatabaseConnect();
            try
            {
                newRecord.StoredProcedure = "UserSurvey_Process";
                newRecord.AddParam("@type", "usersurvey-add");
                newRecord.AddParam("@ProjectID", project.ProjectID);
                newRecord.AddParam("@SurveyPanelID", surveyPanelID);
                newRecord.AddParam("@SurveyPanelUserID", surveyPanelUserID);
                newRecord.AddParam("@SurveyPanelTag1", userTag1);
                newRecord.AddParam("@SurveyPanelTag2", userTag2);
                newRecord.AddParam("@SurveyPanelTag3", userTag3);
                newRecord.AddParam("@SurveyPanelTag4", userTag4);
                newRecord.AddParam("@SurveyPanelTag5", userTag5);
                newRecord.AddParam("@UserID", userID);
                newRecord.AddParam("@WalkThrough", nWalkThrough);
                newRecord.AddParam("@Email", email);
                newRecord.AddParam("@MarketID", marketID);


                userSurveyID = newRecord.NewID();
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurvey.CreateUserSurveyID", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                newRecord.Dispose();
            }


            //make it start with the default start language
            UserSurvey.Update(userSurveyID, "SurveyLanguage", project.DefaultStartLanguage, false);

            //Tag the type of Device Being Used (Apple, Android, etc)
            UserSurvey.Update(userSurveyID, "LinkType", nLinkType, false);

            return userSurveyID;
        }

        public static int FindRecord(int projectID, int _surveyPanelID, string _surveyPanelUserID)
        {
            //old name: UserSurvey_Find
            //This function will bring in all the params and see they user already exists in our data.	

            DatabaseConnect data = new DatabaseConnect();
            int _userSurveyID = 0;
            try
            {

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@type", "usersurvey-find");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@SurveyPanelID", _surveyPanelID);
                data.AddParam("@SurveyPanelUserID", _surveyPanelUserID);
                _userSurveyID = Functions.cmm_cint(data.GetField("UserSurveyID", true, "function: FindRecord"));
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurvey.FindRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return _userSurveyID;
        }
        public static void ResetData(long userSurveyID, int surveyQuestionID, bool singleQuestion)
        {
            Project project = null;
            bool foundStartingPoint = false;
            int dataID = 0;


            // if we don't have a usersurveyID
            if ((userSurveyID == 0) | (surveyQuestionID == 0))
            {
                return;
            }

            //load the user survey record
            UserSurvey usersurvey = new UserSurvey(userSurveyID);



            //if they aren't a walkthrough, then don't do it
            if (!usersurvey.WalkThrough)
            {
                if (usersurvey.SurveyPanelID != Globals.SURVEYPANEL_DEMO)
                {
                    return;
                }
            }

            //load the survey, the data, and the questions
            project = new Project(usersurvey.ProjectID);
            project.LoadQuestions();
            usersurvey.LoadSurveyData();
            usersurvey.LoadSurveyQuestions(project);

            for (int questionCounter = 0; questionCounter < usersurvey.SurveyQuestion.Length; questionCounter++)
            {
                SurveyQuestion checkSurveyQuestion = usersurvey.SurveyQuestion[questionCounter];

                //Make sure we have a number
                if (checkSurveyQuestion.SurveyQuestionID > 0)
                {
                    #region
                    //if we only want to overwrite ONE question and we found the question
                    if ((singleQuestion) & (surveyQuestionID == checkSurveyQuestion.SurveyQuestionID))
                    {

                        //So clear out any data that we have for that USID and that Question
                        usersurvey.ClearData(checkSurveyQuestion.SurveyQuestionID);
                        return;
                    }

                    //otherwise, we need to check every question until we get to the 
                    //question we click on
                    //if there is a problem finding the record
                    try
                    {
                        #region
                        //if we found the place to start, then we need to delete all data from this point forward
                        if ((surveyQuestionID == checkSurveyQuestion.SurveyQuestionID))
                        {
                            foundStartingPoint = true;
                        }


                        //We need to loop through all the user data, to see if we find 
                        //any data for that current SQID
                        dataID = usersurvey.GetDataID(checkSurveyQuestion.SurveyQuestionID);

                        //if we found some data

                        //if we didn't have DATA then we want to update the data so that it won't ask the question again
                        if ((dataID == 0) & (foundStartingPoint == false))
                        {
                            usersurvey.WriteData(project, checkSurveyQuestion.SurveyQuestionID, 0, "WT_SKIPPED", "[VERBATIM]", 1);
                        }


                        //if we found our starting point (or somewhere after) and we have data
                        if ((foundStartingPoint) & (dataID > 0))
                        {
                            usersurvey.ClearData(checkSurveyQuestion.SurveyQuestionID);
                        }
                        #endregion
                    }
                    catch
                    {

                    }
                    #endregion
                } //checkSurveyQuestion > 0
            } //for questionCounter

        }

        public static string ProcessSurveyDataTuneOut()
        {

            //this functions is called from an API on research.fm
            JSONMessage jsonMessage = new JSONMessage();
            int surveyQuestionID = CMM.Functions.FormDataNumber("process_sqid");
            int userSurveyID = 0;
            bool focusGroupPlatform = CMM.Functions.FormDataBool("process_fgp");

            if (!focusGroupPlatform)
            {
                userSurveyID = UserSurveyValidate2023();
                //                userSurveyID = UserSurvey_Validated();
                if (userSurveyID == 0)
                {
                    userSurveyID = UserSurveyValidate2023();

                }
            }
            else
            {
                userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
            }

            CMM.UserSurvey userSurvey = new UserSurvey(userSurveyID);

            string tuneOutMessage = CMM.Functions.FormData("TuneOutMessage");

            double mediaTime = CMM.Functions.cmm_csng(Functions.FormData("MediaTimeFrame"));
            if (string.IsNullOrEmpty(tuneOutMessage))
            {
                jsonMessage.success = false;
                jsonMessage.message = CMM.Messages.GetMessage(68, userSurvey.SurveyLanguage);
                return JSON.jsonWriteClass(jsonMessage);// sMessage;
            }

            userSurvey.WriteDataTuneOut(surveyQuestionID, mediaTime, tuneOutMessage);

            jsonMessage.success = true;
            jsonMessage.message = "success";
            return JSON.jsonWriteClass(jsonMessage);// sMessage;

        }



        public static string DionProcessSurveyData2023()
        {
            UserSurveyProcessData processData = new UserSurveyProcessData();

            //get the survey question list and then split it into an array
            processData.SurveyQuestionArray = Functions.Split("730904");
            processData.FocusBlog = true;
            processData.RandomNumber = 0;
            processData.UserSurveyID = 14545365;
            processData.BlogUserType = FocusGroupPlatform.USER_TYPE_WALKTHROUGH;


            processData.HeatMapPost = CMM.Functions.FormData("HeatMapPost");
            processData.HeatMapLikeDislike = CMM.Functions.FormDataNumber("HeatMapLikeDislike");
            processData.HeatMapXPoint = CMM.Functions.FormDataNumber("HeatMapLeft");
            processData.HeatMapYPoint = CMM.Functions.FormDataNumber("HeatMapTop");
            processData.HeatMapTimeLoc = CMM.Functions.FormDataNumber("HeatMapTimeLoc");


            processData.QuestionDataList = new UserSurveyProcessData.QuestionData[processData.SurveyQuestionArray.Length];

            for (int questionCounter = 0; questionCounter < processData.SurveyQuestionArray.Length; questionCounter++)
            {
                processData.QuestionDataList[questionCounter] = new UserSurveyProcessData.QuestionData();

                int surveyQuestionID = Functions.cmm_cint(processData.SurveyQuestionArray[questionCounter]);

                processData.QuestionDataList[questionCounter].SurveyQuestionID = surveyQuestionID;
                processData.QuestionDataList[questionCounter].UserAnswer = "6";
                processData.QuestionDataList[questionCounter].UserVerbatimAnswer = "";
                processData.QuestionDataList[questionCounter].HookID = 0;
            }

            return ProcessSurveyData2023(processData);
        }
        public static string ProcessSurveyData2023()
        {
            UserSurveyProcessData processData = new UserSurveyProcessData();

            //get the survey question list and then split it into an array
            processData.SurveyQuestionArray = Functions.Split(CMM.Functions.FormData("process_sqid"));
            processData.FocusBlog = CMM.Functions.FormDataBool("process_fgp");
            processData.RandomNumber = Hashcode.DecodeValue(Functions.FormData("rnd_audio_check"));

            if (!processData.FocusBlog)
            {
                processData.UserSurveyID = UserSurveyValidate2023();
            }
            else
            {
                processData.UserSurveyID =  FocusGroupPlatform.GetUserID_2024();
                processData.BlogUserType = FocusGroupPlatform.GetUserType_2024();
            }


            processData.HeatMapPost = CMM.Functions.FormData("HeatMapPost");
            processData.HeatMapLikeDislike = CMM.Functions.FormDataNumber("HeatMapLikeDislike");
            processData.HeatMapXPoint = CMM.Functions.FormDataNumber("HeatMapLeft");
            processData.HeatMapYPoint = CMM.Functions.FormDataNumber("HeatMapTop");
            processData.HeatMapTimeLoc = CMM.Functions.FormDataNumber("HeatMapTimeLoc");


            processData.QuestionDataList = new UserSurveyProcessData.QuestionData[processData.SurveyQuestionArray.Length];

            for (int questionCounter = 0; questionCounter < processData.SurveyQuestionArray.Length; questionCounter++)
            {
                processData.QuestionDataList[questionCounter] = new UserSurveyProcessData.QuestionData();

                int surveyQuestionID = Functions.cmm_cint(processData.SurveyQuestionArray[questionCounter]);

                processData.QuestionDataList[questionCounter].SurveyQuestionID = surveyQuestionID;
                processData.QuestionDataList[questionCounter].UserAnswer = Functions.FormData("sqid_" + surveyQuestionID + "_answer");
                processData.QuestionDataList[questionCounter].UserVerbatimAnswer = Functions.FormData("sqid_" + surveyQuestionID + "_verbatim");
                processData.QuestionDataList[questionCounter].HookID = Functions.FormDataNumber("sqid_" + surveyQuestionID + "_hkid");
            }

            return ProcessSurveyData2023(processData);

        }
        public static string ProcessSurveyData2023(UserSurveyProcessData processData)
        {

            //this functions is called from an API on research.fm
            string sMessage = "";
            bool bValid = true;
            string updateType = "";
            JSONMessage jsonMessage = new JSONMessage();
            string[] surveyQuestionArray = processData.SurveyQuestionArray;
            SurveyQuestion[] askSurveyQuestion = new SurveyQuestion[processData.SurveyQuestionArray.Length];
            string heatMapComment = "";
            int heatMapLikeDislike = 0;
            int heatMapXPoint = 0;
            int heatMapYPoint = 0;
            int heatMapTimeLoc = 0;


            //load the UserSurvey Record and all their data
            UserSurvey userSurvey = new UserSurvey(processData.UserSurveyID);
          //dion  userSurvey.LoadSurveyData();

            //load the project and all it's data
            CMM.Project project = new CMM.Project(userSurvey.ProjectID, "all");

            JSONMessage message = new JSONMessage();

            //****************************************************************************************************/
            //* Loop through all the questions to process and see if we have any invalid errors
            //* if we do then we want continue on
            //****************************************************************************************************/

            for (int questionCounter = 0; questionCounter < processData.QuestionDataList.Length; questionCounter++)
            {
                //if at anytime we are no longer valid then kick out of loop
                if (!bValid)
                {
                    break; //questionCounter Loop
                }

                CMM.UserSurveyProcessData.QuestionData questionData = processData.QuestionDataList[questionCounter];
                askSurveyQuestion[questionCounter] = project.GetSurveyQuestion(questionData.SurveyQuestionID);

                //use a simpler variable
                CMM.SurveyQuestion surveyQuestion = askSurveyQuestion[questionCounter];

                surveyQuestion.UserSurveyAnswer = questionData.UserAnswer;
                surveyQuestion.UserSurveyVerbatimAnswer = questionData.UserVerbatimAnswer;
                surveyQuestion.HookID = questionData.HookID;

                switch (surveyQuestion.SurveyQuestionTypeID)
                {

                    case Globals.QUESTIONTYPE_STATION_ROSTER:
                 
                    case Globals.QUESTIONTYPE_RESPONSELIST:                       
                    case Globals.QUESTIONTYPE_HOOKLIST:
                        #region                       
                        sMessage = surveyQuestion.ValidResponseOption(project, surveyQuestion.SurveyQuestionID, userSurvey, surveyQuestion.UserSurveyAnswer, surveyQuestion.UserSurveyVerbatimAnswer);
                        if (!string.IsNullOrEmpty(sMessage))
                        {
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                            bValid = false;
                        }
                        break;
                    #endregion                        
                    case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                   
                    case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                    case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                    case Globals.QUESTIONTYPE_VERBATIM_AGE:
                    case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                    case Globals.QUESTIONTYPE_VERBATIM_NAME:
                    case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                    case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                    case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                        #region
                        string[] verbatimAnswers = Functions.Split(surveyQuestion.UserSurveyAnswer, ",");
                        string newUserAnswer = "";

                        //clean up any data that doesn't have answers
                        for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                        {
                            if (!string.IsNullOrEmpty(Functions.cmm_cstr(verbatimAnswers[counter])))
                            {
                                if (!string.IsNullOrEmpty(newUserAnswer))
                                {
                                    newUserAnswer += ",";
                                }

                                newUserAnswer += Functions.cmm_cstr(verbatimAnswers[counter]);
                            }
                        }

                        //re assign
                        surveyQuestion.UserSurveyAnswer = newUserAnswer;
                        verbatimAnswers = Functions.Split(surveyQuestion.UserSurveyAnswer);

                        //if it's not required and they didn't answer anything, then move on
                        if ((!surveyQuestion.Param_Required) & (string.IsNullOrEmpty(surveyQuestion.UserSurveyAnswer)))
                        {
                            bValid = true;
                            break;
                        }

                        //if it's required and we are only doing 1 verbatim, make sure they have an answer
                        if ((surveyQuestion.Param_Required) & (string.IsNullOrEmpty(surveyQuestion.UserSurveyAnswer)) & (surveyQuestion.Param_VerbatimOptions == 1))
                        {
                            sMessage = sMessage + project.GetMessage(6, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); // msg: Please type something in the box
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                            bValid = false;
                            break;
                        } //required and options == 1

                        //if we have more than one verbatim and it's required, make sure we have the proper number of answers
                        if ((surveyQuestion.Param_VerbatimOptions > 1) & (surveyQuestion.Param_Required))
                        {
                            int verbatimAnswerCount = 0;

                            //loop through each answer, and see how many answers we have
                            for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                            {
                                string tempUserAnswer = verbatimAnswers[counter];

                                //let' track the number of valid answers
                                if (!string.IsNullOrEmpty(tempUserAnswer))
                                {
                                    verbatimAnswerCount++;
                                }
                            }

                            //if we don't have as many verbatim answers as we need
                            if (verbatimAnswerCount < surveyQuestion.Param_MinResponses)
                            {
                                string tempVerbatimMessage = project.GetMessage(21, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //min verbatim msg
                                tempVerbatimMessage = Functions.cmm_replace(tempVerbatimMessage, "[XXX]", surveyQuestion.Param_MinResponses);
                                jsonMessage.success = false;
                                jsonMessage.message = tempVerbatimMessage;
                                bValid = false;
                            }


                            //if we have an error, let's get out
                            if (!bValid)
                            {
                                break;
                            }
                        } //required and otpons > 1

                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                                #region
                                if (surveyQuestion.VerbatimSpellCheck)
                                {
                                    #region
                                    for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                                    {
                                        string tempUserAnswer1 = verbatimAnswers[counter];
                                        message = WordList.Validate(tempUserAnswer1, userSurvey.SurveyLanguage);
                                        bValid = message.success;
                                        if (message.success == false)
                                        {
                                            sMessage = sMessage + message.message + "<br>";
                                            jsonMessage.success = false;
                                            jsonMessage.message = sMessage;
                                        }
                                        if (!bValid)
                                        {
                                            break;
                                        }
                                    }
                                    break;
                                    #endregion
                                }
                                else
                                {
                                    bValid = true;
                                }
                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_VERBATIM_NAME:
                                #region
                                bValid = true;
                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                            case Globals.QUESTIONTYPE_VERBATIM_AGE:
                                #region
                                for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                                {
                                    string tempUserAnswer = verbatimAnswers[counter];

                                    //first let's make sure they have a numeric value
                                    if (Functions.IsInteger(tempUserAnswer) == false)
                                    {
                                        bValid = false;
                                        sMessage = sMessage + project.GetMessage(1, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg: Please enter a numeric value"
                                        jsonMessage.success = false;
                                        jsonMessage.message = sMessage;
                                    }
                                    else
                                    {
                                        if (surveyQuestion.Param_MaxValue > 0)
                                        {
                                            //make sure the number is withing rang
                                            double tempVerbatimNumericAnswer = Functions.cmm_csng(surveyQuestion.UserSurveyAnswer);


                                            if ((tempVerbatimNumericAnswer < surveyQuestion.Param_MinValue) | (tempVerbatimNumericAnswer > surveyQuestion.Param_MaxValue))
                                            {
                                                string tempMaxMessage = project.GetMessage(8, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg: numeric range
                                                tempMaxMessage = Functions.cmm_replace(tempMaxMessage, "[LOW]", surveyQuestion.Param_MinValue);
                                                tempMaxMessage = Functions.cmm_replace(tempMaxMessage, "[HIGH]", surveyQuestion.Param_MaxValue);
                                                bValid = false;
                                                sMessage = sMessage + tempMaxMessage;
                                                jsonMessage.success = false;
                                                jsonMessage.message = sMessage;
                                            }
                                        } //max value > 0
                                    }// if is numeric

                                    if (!bValid)
                                    {
                                        break;
                                    }
                                }//int counter

                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_VERBATIM_ZIP: //2
                                #region
                                for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                                {
                                    string tempUserAnswer = verbatimAnswers[counter];
                                    message = Functions.validateZip(tempUserAnswer, userSurvey.SurveyLanguage);
                                    bValid = message.success;
                                    if (message.success == false)
                                    {
                                        sMessage = sMessage + message.message + "<br>";
                                        jsonMessage.success = false;
                                        jsonMessage.message = sMessage;
                                    }
                                    updateType = "zip";
                                    if (!bValid)
                                    {
                                        break;
                                    }
                                }
                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_VERBATIM_EMAIL: //3
                                #region
                                for (int counter = 0; counter < verbatimAnswers.Length; counter++)
                                {
                                    string tempUserAnswer = verbatimAnswers[counter];
                                    //only if there is text do we want to check it
                                    if (!string.IsNullOrEmpty(tempUserAnswer))
                                    {
                                        message = Functions.validateEmail(tempUserAnswer, userSurvey.SurveyLanguage);
                                        bValid = message.success;
                                        if (message.success == false)
                                        {
                                            bValid = false;
                                            sMessage = sMessage + message.message + "<br>";
                                            jsonMessage.success = false;
                                            jsonMessage.message = sMessage;
                                            break;
                                        }
                                        if (!bValid)
                                        {
                                            break;
                                        }
                                    }//isnull tempUserAnswer
                                }
                                break;
                            #endregion
                            
                            default:
                                break;
                        }
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_PROMPT_PAGE:
                    case Globals.QUESTIONTYPE_FG_DISCUSSION:
                        #region
                        surveyQuestion.UserSurveyAnswer = "--";
                        bValid = true;
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_SURVEY_PANEL_ID:
                        #region
                        surveyQuestion.UserSurveyAnswer = userSurvey.SurveyPanelID.ToString();

                        bValid = true;
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_IP_ADDRESS:
                        #region
                        surveyQuestion.UserSurveyAnswer = Functions.GetIPAddress();

                        bValid = true;
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_DEVICE_TYPE:
                        #region
                        surveyQuestion.UserSurveyAnswer = Functions.FormData("DeviceType");

                        bValid = true;
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_LANGUAGE:
                        #region
                        int language = CMM.Functions.cmm_cint(Functions.FormData("Language"));
                        if (language != 0)
                        {
                            userSurvey.Update("SurveyLanguage", language);
                            surveyQuestion.UserSurveyAnswer = language.ToString();
                        }
                        surveyQuestion.UserSurveyAnswer = language.ToString();
                        bValid = true;
                        break;
                    #endregion                   
                    case Globals.QUESTIONTYPE_DATA_STORE: 
                    case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                        #region
                        //nothing to do
                        bValid = true;
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_VIDEO: //6
                    case Globals.QUESTIONTYPE_IMAGE: //77
                    case Globals.QUESTIONTYPE_AUDIO: //78
                        #region
                        sMessage = surveyQuestion.ValidResponseOption(project, surveyQuestion.SurveyQuestionID, userSurvey, surveyQuestion.UserSurveyAnswer, surveyQuestion.UserSurveyVerbatimAnswer);
                        if (!string.IsNullOrEmpty(sMessage))
                        {
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                            bValid = false;
                        }

                        if ((surveyQuestion.Param_Required) & (string.IsNullOrEmpty(surveyQuestion.UserSurveyAnswer)))
                        {
                            sMessage = sMessage + project.GetMessage(12, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg: Please select an option below
                            bValid = false;
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST: //8
                        #region

                        if ((surveyQuestion.Param_Required) & (string.IsNullOrEmpty(surveyQuestion.UserSurveyAnswer)))
                        {
                            sMessage = sMessage + project.GetMessage(12, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg: Please select an option below
                            bValid = false;
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }
                        break;
                    #endregion                      
                    case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        #region        

                        surveyQuestion.UserSurveyAnswer = "Comment Added";
                        if (string.IsNullOrEmpty(heatMapComment))
                        {
                            sMessage = "Please enter a comment in the box";
                            bValid = false;
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }

                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        #region     

                        if (string.IsNullOrEmpty(heatMapComment))
                        {
                            sMessage = "Please enter a comment in the box";
                            bValid = false;
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }

                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_CHECK_AUDIO: //13
                        #region
                        if ((processData.RandomNumber > 0) & (processData.RandomNumber == Functions.cmm_clng(surveyQuestion.UserSurveyAnswer)))
                        {
                            surveyQuestion.UserSurveyAnswer = "Checked - " + Functions.cmm_clng(surveyQuestion.UserSurveyAnswer);
                            bValid = true;
                        }
                        else
                        {
                            bValid = false;
                            sMessage = sMessage + project.GetMessage(13, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg:  The number you entered is not correct
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;

                            //Tag the type of Device Being Used
                            userSurvey.AudioCheckTimes++;
                            if (userSurvey.AudioCheckTimes > 256)
                            {
                                userSurvey.AudioCheckTimes = 255;
                            }
                            userSurvey.Update("AudioCheckTimes", userSurvey.AudioCheckTimes);
                            if (userSurvey.AudioCheckTimes >= 3)
                            {
                                userSurvey.SetFinalStatus(project, "NAC", 0, 0);
                            }
                        }
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_FINISHED: //7
                        #region
                        surveyQuestion.UserSurveyAnswer = "--";
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_FG_CLOSING:
                        #region
                        surveyQuestion.UserSurveyAnswer = "---";
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_FG_SCREEN_NAME:
                        #region

                        //first make sure they picked something
                        int screenNameID = CMM.Functions.cmm_cint(surveyQuestion.UserSurveyAnswer);
                        if (screenNameID == 0)
                        {
                            bValid = false;
                            sMessage = project.GetMessage(25, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg:  You need to select a screen nam
                            break;
                        }

                        //get the screen name image information
                        //Get the Mod Guide User Survey
                        UserSurvey modGuideUserSurvey = new UserSurvey(userSurvey.MODGuideUserSurveyID);

                        //make sure someone else didn't select it at the exact moment
                        if (FocusGroupPlatform.DuplicateScreenName(screenNameID, modGuideUserSurvey.ProjectID, modGuideUserSurvey.UserID))
                        {
                            bValid = false;
                            sMessage = project.GetMessage(26, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg:  Someone Must Have Just Selected That Name....Try Again!
                            break;
                        }

                        //we are good                        
                        modGuideUserSurvey.Update("ScreenNameID", screenNameID);
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_JUMP_TO_LINK:
                        #region
                        bValid = true;
                        surveyQuestion.UserSurveyAnswer = "--";
                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_STAR_RATING:
                        #region
                        string[] starAnswers = Functions.Split(surveyQuestion.UserSurveyAnswer, ",");
                        int maxStarValue = 0;

                        for (int counter = 0; counter < starAnswers.Length; counter++)
                        {
                            int starAnswer = Functions.cmm_cint(starAnswers[counter]);
                            if (starAnswer > maxStarValue)
                            {
                                maxStarValue = starAnswer;
                            }
                        }
                        surveyQuestion.UserSurveyAnswer = maxStarValue.ToString();
                        if ((maxStarValue == 0) && (surveyQuestion.Param_Required))
                        {
                            bValid = false;
                            sMessage = sMessage + project.GetMessage(23, surveyQuestion.SurveyQuestionID, userSurvey.SurveyLanguage); //msg:  Select at least one start
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }
                        break;
                    #endregion
                   
                    case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                    case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                        #region
                        string dialAnswer = Functions.FormData("SliderContinousValue");

                        if (string.IsNullOrEmpty(dialAnswer))
                        {
                            sMessage = "You need to to press play and use the slider";
                            jsonMessage.success = false;
                            jsonMessage.message = sMessage;
                        }
                        else
                        {
                            //check if all values are the same
                            string[] sliderValues = Functions.Split(dialAnswer, ";");
                            int currentValue = -1;
                            bool sliderChanged = false;
                            bool pastFirstScale = false;
                            for (int counter = 0; counter < sliderValues.Length; counter++)
                            {
                                string sliderValue = sliderValues[counter];
                                string[] sliderValueSplit = Functions.Split(sliderValue, ":");

                                try
                                {
                                    double timerFrame = Functions.cmm_csng(sliderValueSplit[0]);
                                    int scaleValue = Functions.cmm_cint(sliderValueSplit[1]);

                                    if (!pastFirstScale)
                                    {
                                        pastFirstScale = true;
                                        currentValue = scaleValue;
                                    }
                                    else
                                    {
                                        if (scaleValue != currentValue)
                                        {
                                            sliderChanged = true;
                                        }
                                    }
                                }

                                catch { }
                            }

                            if (!sliderChanged)
                            {
                                sMessage = "You haven't moved the scale.  Try again";
                                jsonMessage.success = false;
                                jsonMessage.message = sMessage;
                            }

                            askSurveyQuestion[questionCounter].UserSurveyAnswer = "--";
                            askSurveyQuestion[questionCounter].UserSurveyVerbatimAnswer = dialAnswer;

                        }
                        break;
                    #endregion
                   
                    case Globals.QUESTIONTYPE_MATRIX:
                        #region
                        bValid = true;
                        surveyQuestion.UserSurveyAnswer = "--";

                        break;
                    #endregion
                    case Globals.QUESTIONTYPE_RANKER:
                        #region
                        bValid = true;
                        surveyQuestion.UserSurveyAnswer = "--";
                        break;
                    #endregion
                    //these woudn't get processed from the survey as the questions aren't actually ASKED
                    case Globals.QUESTIONTYPE_FG_ROOM:
                        #region

                        break;

                        #endregion

                    case Globals.QUESTIONTYPE_RANGE_SLIDER:
                        #region
                        int sliderLowValue = Functions.FormDataNumber("RangeSliderMinValue");
                        int sliderHighValue = Functions.FormDataNumber("RangeSliderMaxValue");


                        askSurveyQuestion[questionCounter].UserSurveyAnswer = sliderLowValue + "-" + sliderHighValue;
                        break;
                    #endregion

                    case Globals.QUESTIONTYPE_MARKET_BY_ZIP:
                   
                    default:
                        #region
                        bValid = true;
                        break;
                        #endregion
                }
            }

            //****************************************************************************************************/
            //* if running through the first part and we aren't valid, then we need to send the response back to
            //* the server
            //****************************************************************************************************/
            if (!bValid)
            {
                jsonMessage.success = false;
                jsonMessage.message = sMessage;
                return JSON.jsonWriteClass(jsonMessage);// sMessage;
            }

            //****************************************************************************************************/
            //* since we came this far that means that the processing should be good, so now we'll just
            //* update the data for each question..no validatio/processing needed
            //****************************************************************************************************/
            for (int questionCounter = 0; questionCounter < askSurveyQuestion.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = askSurveyQuestion[questionCounter];
                if (surveyQuestion != null)
                {
                    switch (surveyQuestion.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                        case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                            //write later
                            break;
                        default:
                            userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, surveyQuestion.HookID, surveyQuestion.UserSurveyAnswer, surveyQuestion.UserSurveyVerbatimAnswer, 0, updateType);
                            //  userSurvey.UpdateProfileData(surveyQuestion, surveyQuestion.UserSurveyAnswer);

                            //let's se if we we have response seearch data
                            string responseListVerbatimSearch = Functions.FormData("ResponseListVerbatimSearch");
                            if (!string.IsNullOrEmpty(responseListVerbatimSearch))
                            {
                                userSurvey.WriteDataResponseListSearchVerbatim(surveyQuestion.SurveyQuestionID, responseListVerbatimSearch);
                            }
                            break;
                    }

                    

                    if (surveyQuestion.UserSurveyAnswer != "--")
                    {
                        HeatMap addHeatMap = new HeatMap();
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                                #region
                                addHeatMap.UserSurveyID = userSurvey.UserSurveyID;
                                addHeatMap.SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                                addHeatMap.LikeDislike = heatMapLikeDislike;
                                addHeatMap.RoomID = userSurvey.RoomID;
                                addHeatMap.Comment = heatMapComment;
                                addHeatMap.XPoint = heatMapXPoint;
                                addHeatMap.YPoint = heatMapYPoint;
                                addHeatMap.Add();
                                #endregion
                                break;
                            case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                            case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                                #region
                                addHeatMap.UserSurveyID = userSurvey.UserSurveyID;
                                addHeatMap.SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                                addHeatMap.LikeDislike = heatMapLikeDislike;
                                addHeatMap.RoomID = userSurvey.RoomID;
                                addHeatMap.Comment = heatMapComment;
                                addHeatMap.TimeLoc = heatMapTimeLoc;
                                addHeatMap.Add();

                                if (HeatMap.HeatMapComplete(surveyQuestion, userSurvey))
                                {
                                    surveyQuestion.UserSurveyAnswer = "Comment Added";
                                    userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, surveyQuestion.UserSurveyAnswer, surveyQuestion.UserSurveyVerbatimAnswer, 0, updateType);

                                }
                                break;
                            #endregion
                            default:
                                if (processData.FocusBlog)
                                {
                                    userSurvey.LoadSurveyData();
                                    //otherwise get the answer
                                    string userData = userSurvey.GetData(project, surveyQuestion.SurveyQuestionID, true);
                                    //if it's a reqular questions then just add the post
                                    CMM.SurveyPost addSurveyPost = new CMM.SurveyPost();
                                    addSurveyPost.SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                                    addSurveyPost.UserSurveyID = userSurvey.UserSurveyID;
                                    addSurveyPost.SurveyRoomID = userSurvey.RoomID;
                                    addSurveyPost.ProjectID = userSurvey.ProjectID;
                                    addSurveyPost.PostText = userData;
                                    addSurveyPost.ModeratorOnly = false;
                                    addSurveyPost.DataAnswer = true;
                                    addSurveyPost.Add(processData.BlogUserType);

                                }
                                break;
                        }
                    }
                }
            }

            sMessage = "success";
            jsonMessage.success = true;
            jsonMessage.message = sMessage;
            return JSON.jsonWriteClass(jsonMessage);// sMessage;

        }
        public static string ProcessSurveyDataTuneOut2023()
        {

            //this functions is called from an API on research.fm
            JSONMessage jsonMessage = new JSONMessage();
            int surveyQuestionID = CMM.Functions.FormDataNumber("process_sqid");
            int userSurveyID = 0;
            bool focusGroupPlatform = CMM.Functions.cmm_cbool(CMM.Functions.FormData("process_fgp"));

            if (!focusGroupPlatform)
            {
                userSurveyID = UserSurveyValidate2023();
            }
            else
            {
                userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
            }

            CMM.UserSurvey userSurvey = new UserSurvey(userSurveyID);

            string tuneOutMessage = CMM.Functions.FormData("TuneOutMessage");

            double mediaTime = CMM.Functions.cmm_csng(Functions.FormData("MediaTimeFrame"));
            if (string.IsNullOrEmpty(tuneOutMessage))
            {
                jsonMessage.success = false;
                jsonMessage.message = CMM.Messages.GetMessage(68, userSurvey.SurveyLanguage);
                return JSON.jsonWriteClass(jsonMessage);// sMessage;
            }

            userSurvey.WriteDataTuneOut(surveyQuestionID, mediaTime, tuneOutMessage);

            jsonMessage.success = true;
            jsonMessage.message = "success";
            return JSON.jsonWriteClass(jsonMessage);// sMessage;

        }

        public UserSurveyHookBreakdown[] HookBreakDown()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurveyHookBreakdown[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@Type", "usersurvey-hook-breakdown");
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                dt = data.GetData(true, "UserSurvey.HookBreakDown");
                theList = new UserSurveyHookBreakdown[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurveyHookBreakdown();
                    theList[counter].Answer = DatabaseConnect.DataRowField(row, "Answer", "UserSurvey.HookBreakDown");
                    theList[counter].NumResponses = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumResponses", "UserSurvey.HookBreakDown"));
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

            return theList;
        }

        public static int UserSurveyValidate2023()
        {
            string hash1 = Functions.FormData("q");
            string hash2 = Functions.FormData("w");
            return UserSurveyValidate2023(hash1, hash2);
        }
        public static int UserSurveyValidate2023(string userSurveyHash1, string userSurveyHash2)
        {
            //make sure they aren't the same
            if ((userSurveyHash1 == userSurveyHash2))
            {
                Error.ErrorPage("RFM-500.05");
                return 0;
            }

            //make sure we have hash values for both
            if (string.IsNullOrEmpty(userSurveyHash1) | string.IsNullOrEmpty(userSurveyHash2))
            {
                Error.ErrorPage("RFM-500.04");
                return 0;
            }

            int userSurveyID1 = Functions.cmm_cint(Hashcode.DecodeValue(userSurveyHash1));
            int userSurveyID2 = Functions.cmm_cint(Hashcode.DecodeValue(userSurveyHash2));


            //if either hash value converts to zero, then it's not valid
            if ((userSurveyID1 == 0) | (userSurveyID2 == 0))
            {
                Error.ErrorPage("RFM-500.06");
                return 0;
            }

            //if the hash values numeric values don't match
            if ((userSurveyID1 != userSurveyID2))
            {
                Error.ErrorPage("RFM-500.07");
                return 0;
            }

            return userSurveyID1;
        }

        public static UserSurvey[] FilterRecordsNonWalkthrough(UserSurvey[] userSurveyList)
        {
            userSurveyList = Array.FindAll(userSurveyList, x => x.WalkThrough == false);
            return userSurveyList;


        }

        public static UserSurvey[] FilterRecordsFinalStatusCOM(UserSurvey[] userSurveyList)
        {
            userSurveyList = Array.FindAll(userSurveyList, x => x.FinalStatus == "COM");
            return userSurveyList;


        }
        public static UserSurvey[] FilterRecordsHideFromAudienceDefinitions(UserSurvey[] userSurveyList)
        {
            userSurveyList = Array.FindAll(userSurveyList, x => x.DontUseInAudienceDefinitions == false);
            return userSurveyList;
        }

        public static int Find(int nSurveyID, long nSurveyPanelID, string sSurveyPanelUserID)
        {
            //This function will bring in all the params and see they user already exists in our data.	

            DatabaseConnect data = new DatabaseConnect();
            int fieldData = 0;


            data.StoredProcedure = "UserSurvey_Process";
            data.AddParam("@type", "usersurvey-find");
            data.AddParam("@ProjectID", nSurveyID.ToString());
            data.AddParam("@SurveyPanelID", nSurveyPanelID.ToString());
            data.AddParam("@SurveyPanelUserID", sSurveyPanelUserID.ToString());
            fieldData = Functions.cmm_cint(data.GetField("UserSurveyID", true, "function UserSurvey.Find()"));

            return fieldData;

        }
        public static UserSurvey Find(CMM.UserSurvey[] userSurveyList, long userSurveyID)
        {

            CMM.UserSurvey userSurvey = new UserSurvey();

            
            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                CMM.UserSurvey checkUserSurvey = userSurveyList[counter];
                if (checkUserSurvey.UserSurveyID == userSurveyID)
                {
                    return checkUserSurvey;
                }
            }

            return userSurvey;

        }
        public static void SkipData(long usersurveyID)
        {
            //**********************************************************************
            //ONLY if we are doing a WALKTHROUGH is the capability to OVERRIDE and
            //skip post questions.  Process which SQID you want to skipto and
            //And either skip or overwrite the data
            //**********************************************************************	


            //if we are doing a walkthrough, then we want to get the OVERRIDE option
            if (Functions.cmm_cint(Functions.FormData("sq_override")) > 0)
            {
                UserSurvey.ResetData(usersurveyID, Functions.cmm_cint(Functions.FormData("sq_override")), Functions.cmm_cbool(Functions.FormData("singlequestion")));
            }

        }

        #endregion

        public class HookScores
        {
            public int UNF = 0;
            public int NEG = 0;
            public int DDL = 0;
            public int NOP = 0;
            public int LIK = 0;
            public int FAV = 0;
            public double MeanScore = 0;

            public int TotalHooks = 0;
            public bool AuditPassFail = false;
            public string FinalStatus = "";
            public int UserSurveyID = 0;
            public string SurveyPanel = "";
            public int SurveyPanelID = 0;
            public double UNFPercentage = 0;
            public double NEGPercentage = 0;
            public double DDLPercentage = 0;
            public double NOPPercentage = 0;
            public double LIKPercentage = 0;
            public double FAVPercentage = 0;

            public HookScores() { }


        }
        public class QuotaList
        {
            public string GroupName = "";
            public int QuotaGroupID = 0;
            public int QuotaID = 0;
            public string QuotaName = "";
            public bool NotQualified = false;
            public bool QuotaFull = false;
            public bool CounterQuota = false;

            public QuotaList() { }

            public void LoadRecord(DataRow row, string function)
            {

                try
                {
                    this.GroupName = DatabaseConnect.DataRowField(row, "GroupName", function);
                    this.QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaGroupID", function));
                    this.QuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaID", function));
                    this.QuotaName = DatabaseConnect.DataRowField(row, "QuotaName", function);
                    this.NotQualified = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NotQualified", function));
                    this.QuotaFull = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QuotaFull", function));
                    this.CounterQuota = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CounterQuota", function));
                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("UserSurveyData.QuotaList.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static int QuotaGroupQualifiedStatus(CMM.UserSurvey.QuotaList[] quotaList, int quotaGroupID)
            {
                bool quotaFull = false;
                int quotaStatus = 0;


                //first we want to see if they qualified at any point
                //if they did, then move on, or if they have a QuotaFull
                for (int counter = 0; counter < quotaList.Length; counter++)
                {
                    CMM.UserSurvey.QuotaList userQuota = quotaList[counter];

                    if (userQuota.QuotaGroupID == quotaGroupID)
                    {
                        switch (QuotaQualifiedStatus(quotaList, userQuota.QuotaID))
                        {
                            case Globals.QUOTASTATUS_QUALIFIED:
                                //if at any point they qualified for a QUOTA then the QUALIFIED for the group
                                //and we can exit for
                                return Globals.QUOTASTATUS_QUALIFIED;
                            case Globals.QUOTASTATUS_QUOTAFULL:
                                //if at some point we hit QUOTA FULL, then we want to 
                                //tag it.  We still want to check others, just in case
                                //we got a QUALIFIED
                                quotaStatus = Globals.QUOTASTATUS_QUOTAFULL;
                                quotaFull = true;
                                break;

                        }//swiwtch
                    }//if
                }//for

                for (int counter = 0; counter < quotaList.Length; counter++)
                {
                    CMM.UserSurvey.QuotaList userQuota = quotaList[counter];

                    if (userQuota.QuotaGroupID == quotaGroupID)
                    {
                        switch (QuotaQualifiedStatus(quotaList, userQuota.QuotaID))
                        {
                            case Globals.QUOTASTATUS_NOTQUALIFIED:
                                //if we haven't hit a quota full status,
                                //then we want to tag it as NOT QUALIFIED
                                if (!quotaFull)
                                {
                                    return Globals.QUOTASTATUS_NOTQUALIFIED;
                                }
                                break;
                            case Globals.QUOTASTATUS_NOTPROCESSED:
                                if (!quotaFull)
                                {
                                    return Globals.QUOTASTATUS_NOTPROCESSED;
                                }
                                break;
                        }//swiwtch
                    }//if
                }//for

                return quotaStatus;
            }

            public static int QuotaQualifiedStatus(CMM.UserSurvey.QuotaList[] quotaList, int quotaID)
            {
                if (quotaList == null)
                {
                    return Globals.QUOTASTATUS_NOTPROCESSED;
                }

                for (int counter = 0; counter < quotaList.Length; counter++)
                {
                    CMM.UserSurvey.QuotaList userQuota = quotaList[counter];

                    if (userQuota.QuotaID == quotaID)
                    {
                        if ((!userQuota.NotQualified) & (userQuota.QuotaFull))
                        {
                            return Globals.QUOTASTATUS_QUOTAFULL;
                        }

                        if ((!userQuota.NotQualified) & (!userQuota.QuotaFull))
                        {
                            return Globals.QUOTASTATUS_QUALIFIED;
                        }

                        if ((userQuota.NotQualified) & (!userQuota.QuotaFull))
                        {
                            return Globals.QUOTASTATUS_NOTQUALIFIED;
                        }

                        if ((userQuota.NotQualified) & (userQuota.QuotaFull))
                        {
                            return Globals.QUOTASTATUS_NOTQUALIFIED;
                        }
                    }
                }

                return Globals.QUOTASTATUS_NOTPROCESSED;
            }

            public static string QualifiedStatusText(int quotaStatus)
            {
                switch (quotaStatus)
                {
                    case Globals.QUOTASTATUS_QUALIFIED:
                        return "Qualified";
                    case Globals.QUOTASTATUS_QUOTAFULL:
                        return "Quota Full";
                    case Globals.QUOTASTATUS_NOTQUALIFIED:
                        return "Not Qualified";
                    case Globals.QUOTASTATUS_NOTPROCESSED:
                        return "NOT PROCESSED";
                    default:
                        return "ERROR!";
                }
            }

            public static string QualifiedStatusStyle(int quotaStatus)
            {
                switch (quotaStatus)
                {
                    case Globals.QUOTASTATUS_QUALIFIED:
                        return "quota_qualified";
                    case Globals.QUOTASTATUS_QUOTAFULL:
                        return "quota_full";
                    case Globals.QUOTASTATUS_NOTQUALIFIED:
                        return "quota_noqualified";
                    case Globals.QUOTASTATUS_NOTPROCESSED:
                        return "quota_notprocessed";
                    default:
                        return "ERROR!";
                }
            }
        }


    } //class UserSurvey

    [DataContract]
    [Serializable]
    public class UserSurveyData
    {
        private const int MasterTableID = 232;


        #region

        [DataMember]
        public int DataID = 0;
        [DataMember]
        public int ProjectID = 0;
        [DataMember]
        public int UserSurveyID = 0;
        [DataMember]
        public int SurveyQuestionID = 0;
        [DataMember]
        public int HookID = 0;
        [DataMember]
        public string Answer = "";
        [DataMember]
        public int AnswerType = 0;  //0 - Standard; 1-TuneOut
        [DataMember]
        public double MediaTime = 0;
        [DataMember]
        public string Answer2 = ""; //Verbatim Data
        public string DateAdded = null;

        //for data analysis
        public bool FilteredRecord = true;

        #endregion

        #region
        private void Load(long userSurveyID)
        {
            string localFunction = "UserSurveyData.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "UserSurvey_Process";
                data.AddParam("@Type", "usersurvey-question-data");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, "Function UserSurveyData.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("UserSurveyData.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", userSurveyID);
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
            string localFunction = "UserSurveyData.LoadRecord(" + function + ")";
            try
            {
                this.DataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DataID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", localFunction));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", localFunction));
                this.HookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookID", localFunction));
                this.Answer = DatabaseConnect.DataRowField(row, "Answer", localFunction);
                this.Answer2 = DatabaseConnect.DataRowField(row, "Answer2", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.MediaTime = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MediaTime", localFunction));
                this.AnswerType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnswerType", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static UserSurveyData DataByDataID(int dataID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "UserSurveyData.DataByDataID()";
            CMM.UserSurveyData userSurveyData = new UserSurveyData();

            try
            {

                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "usersurvey-data-information");
                data.AddParam("@DataID", dataID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    userSurveyData.LoadRecord(row, localFunction);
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

            return userSurveyData;
        }
        #endregion

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(UserSurveyData.MasterTableID, fieldName, this.DataID, fieldValue, trackChanges);
        }
        public static string Update(int dataID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(UserSurveyData.MasterTableID, fieldName, dataID, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /******************************************************************************************************/

    }

    public class UserSurveyHookData
    {

        #region

        public int HookID = 0;
        public bool HasData = false;

        #endregion
    }
    public class UserSurveyHookBreakdown
    {

        #region

        public int NumResponses = 0;
        public string Answer = "";

        #endregion
    }
    public class UserSurveyLoginLog
    {
        //dion_delete
        //****************************************************************************************************************
        //                                                   VARIABLES
        //****************************************************************************************************************
        #region

        public int UserSurveyID = 0;
        public int ProjectID = 0;
        public int UserID = 0;
        public int LoginType = 0;
        public string IPAddress = "";
        public int SurveyBrowserTypeID = 0;
        public string FingerPrint_ColorScreen = "";
        public string FingerPrint_Navigator = "";
        public string FingerPrint_Plugins = "";
        public string FingerPrint_MimeTypes = "";
        public string FingerPrint_Referrer = "";
        public string Browser = "";
        public string DateAdded = null;

        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region

        public void LoadRecord(DataRow row)
        {

            try
            {
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", "UserSurveyLoginLog.LoadData"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "UserSurveyLoginLog.LoadData"));
                this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", "UserSurveyLoginLog.LoadData"));
                this.LoginType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LoginType", "UserSurveyLoginLog.LoadData"));
                this.SurveyBrowserTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBrowserTypeID", "UserSurveyLoginLog.LoadData"));
                this.IPAddress = DatabaseConnect.DataRowField(row, "IPAddress", "UserSurveyLoginLog.LoadData");
                this.FingerPrint_ColorScreen = DatabaseConnect.DataRowField(row, "FingerPrint_ColorScreen", "UserSurveyLoginLog.LoadData");
                this.FingerPrint_Navigator = DatabaseConnect.DataRowField(row, "FingerPrint_Navigator", "UserSurveyLoginLog.LoadData");
                this.FingerPrint_Plugins = DatabaseConnect.DataRowField(row, "FingerPrint_Plugins", "UserSurveyLoginLog.LoadData");
                this.FingerPrint_MimeTypes = DatabaseConnect.DataRowField(row, "FingerPrint_MimeTypes", "UserSurveyLoginLog.LoadData");
                this.FingerPrint_Referrer = DatabaseConnect.DataRowField(row, "FingerPrint_Referrer", "UserSurveyLoginLog.LoadData");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", "UserSurveyLoginLog.LoadData");
                this.Browser = DatabaseConnect.DataRowField(row, "Browser", "UserSurveyLoginLog.LoadData");
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurveyLoginLog.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion


    }

    public class UserSurveyProcessData
    {

        public string[] SurveyQuestionArray = null;
        public bool FocusBlog = false;
        public int UserSurveyID = 0;
        public int BlogUserType = 0;
        public string HeatMapPost = "";
        public int HeatMapLikeDislike = 0;
        public int HeatMapXPoint = 0;
        public int HeatMapYPoint = 0;
        public int HeatMapTimeLoc = 0;
        public long RandomNumber = 0;


        public QuestionData[] QuestionDataList = null;
        public UserSurveyProcessData()
        {

        }

        public static string DionTest()
        {
            UserSurveyProcessData processData = new UserSurveyProcessData();


            processData.UserSurveyID = 13752597;

            string surveyQuestionIDList = "657462";
            processData.SurveyQuestionArray = Functions.Split(surveyQuestionIDList);
            processData.RandomNumber = 3;
            processData.BlogUserType = FocusGroupPlatform.USER_TYPE_WALKTHROUGH;
            processData.QuestionDataList = new QuestionData[1];
            processData.QuestionDataList[0] = new QuestionData();
            processData.QuestionDataList[0].UserAnswer = "3";

            string result = UserSurvey.ProcessSurveyData2023(processData);
            return result;
        }

        public class QuestionData
        {
            public int SurveyQuestionID = 0;
            public CMM.SurveyQuestion SurveyQuestion = new SurveyQuestion();
            public string UserAnswer = "";
            public string UserVerbatimAnswer = "";
            public int HookID = 0;

            public QuestionData() { }
        }
    }
}	//namespcae CMM