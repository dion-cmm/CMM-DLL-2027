using System;
using System.Data;

namespace CMM
{

    public class SurveyPanel
    {

        #region
        public const int MasterTableID = 4;

        public int SurveyPanelID = 0;
       public string Name = ""; //dion_delete - need to make sure this isn't anywhere else
        public string SurveyPanelName = "";
        public string SecretHashKey = ""; //3.12.26 - New for Full Circle Panel
        public string HashKeyNumber = "";  //3.12.26 - New for Full Circle Panel
        public string Notes = "";
        public string DateAdded = null;
        public string AddedBy = "";
        public string UserTag = "";
        public string CompletedSurveyLink = "";
        public string OverQuotaSurveyLink = "";
        public string NotQualifiedSurveyLink = "";
        public string QualityFailedSurveyLink = "";
        public Boolean ShowResearchFM = false;
        public string SurveyContactEmail = "";
        public int HighSecurityKey = 0;
        public int BasicSecurityKey = 0;
        public string ResearchFM_SurveyPage = "";
        public Boolean HideSurveyPanel = false;
        public string LogoFile = "";
        public string PageTitle = "";
        public string OtherFees = "";
        public string ContactInfo = "";
        public string Address = "";
        public string City = "";
        public string State = "";
        public string Zipcode = "";
        public string SignedRecruitAgreementDate = null;
        public Boolean ClaimRewards = false;
        public string SignedRecruitAgreementName = "";
        public int SurveyPanelType = 0;
        public string RateChangeEffectiveDate = null;
        public Double CalloutProjectManagementMonthlyFee = 0;
        public string CalloutProjectManagementEffectiveDate = null;
        public Double OMTProjectManagementMonthlyFee = 0;
        public string OMTProjectManagementEffectiveDate = null;
        public Double MiscProjectManagementMonthlyFee = 0;
        public string MiscProjectManagementEffectiveDate = null;
        public string OptOutLink = "";

        public string UserTag1 = "";
        public string UserTag2 = "";
        public string UserTag3 = "";
        public string UserTag4 = "";
        public string UserTag5 = "";


        //Added functionality for API Keys
        //DJR 1.5.18
        public string APIAccessKey = "";
        public string APIAccessPasscode = "";


        //used for lists
        public bool Found = false;


        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        public SurveyPanel(int surveyPanelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-information");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, "SurveyPanel.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("SurveyPanelID", surveyPanelID);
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
        public SurveyPanel()
        {

        }
        public SurveyPanel(string apiAccessKey, string apiAccessPasscode)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyPanel(str, str)";

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-information-by-api");
                data.AddParam("@APIAccessKey", apiAccessKey);
                data.AddParam("@APIAccessPasscode", apiAccessPasscode);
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


        public SurveyPanel(string apiAccessKey)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyPanel(str)";

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-check-apikey");
                data.AddParam("@APIAccessKey", apiAccessKey);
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

        public static SurveyPanel Find(SurveyPanel[] surveyPanelList, int surveyPanelID)
        {
            SurveyPanel surveyPanel = new SurveyPanel();

            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                SurveyPanel checkSurveyPanel = surveyPanelList[counter];
                if (checkSurveyPanel.SurveyPanelID == surveyPanelID)
                {
                    return checkSurveyPanel;
                }
            }

            return surveyPanel;
        }
        #region

        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID"));
                //this.Name = DatabaseConnect.DataRowField(row, "SurveyPanel");
                this.SurveyPanelName = DatabaseConnect.DataRowField(row, "SurveyPanelName");
                this.Name = this.SurveyPanelName;
                this.Notes = DatabaseConnect.DataRowField(row, "Notes");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.UserTag = DatabaseConnect.DataRowField(row, "UserTag");
                this.CompletedSurveyLink = DatabaseConnect.DataRowField(row, "CompletedSurveyLink");
                this.OverQuotaSurveyLink = DatabaseConnect.DataRowField(row, "OverQuotaSurveyLink");
                this.NotQualifiedSurveyLink = DatabaseConnect.DataRowField(row, "NotQualifiedSurveyLink");
                this.QualityFailedSurveyLink = DatabaseConnect.DataRowField(row, "QualityFailedSurveyLink");
                this.SecretHashKey = DatabaseConnect.DataRowField(row, "SecretHashKey");
                this.HashKeyNumber = DatabaseConnect.DataRowField(row, "HashKeyNumber");

                this.ShowResearchFM = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowResearchFM"));
                this.SurveyContactEmail = DatabaseConnect.DataRowField(row, "SurveyContactEmail");
                this.HighSecurityKey = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HighSecurityKey"));
                this.BasicSecurityKey = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BasicSecurityKey"));
                this.ResearchFM_SurveyPage = DatabaseConnect.DataRowField(row, "ResearchFM_SurveyPage");
                this.HideSurveyPanel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideSurveyPanel"));
                this.OtherFees = DatabaseConnect.DataRowField(row, "OtherFees");
                this.ContactInfo = DatabaseConnect.DataRowField(row, "ContactInfo");
                this.Address = DatabaseConnect.DataRowField(row, "Address");
                this.City = DatabaseConnect.DataRowField(row, "City");
                this.State = DatabaseConnect.DataRowField(row, "State");
                this.Zipcode = DatabaseConnect.DataRowField(row, "Zipcode");
                this.SignedRecruitAgreementDate = DatabaseConnect.DataRowField(row, "SignedRecruitAgreementDate");
                this.ClaimRewards = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ClaimRewards"));
                this.SignedRecruitAgreementName = DatabaseConnect.DataRowField(row, "SignedRecruitAgreementName");
                this.SurveyPanelType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelType"));
                this.RateChangeEffectiveDate = DatabaseConnect.DataRowField(row, "RateChangeEffectiveDate");
                this.CalloutProjectManagementMonthlyFee = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CalloutProjectManagementMonthlyFee"));
                this.CalloutProjectManagementEffectiveDate = DatabaseConnect.DataRowField(row, "CalloutProjectManagementEffectiveDate");
                this.OMTProjectManagementMonthlyFee = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "OMTProjectManagementMonthlyFee"));
                this.OMTProjectManagementEffectiveDate = DatabaseConnect.DataRowField(row, "OMTProjectManagementEffectiveDate");
                this.MiscProjectManagementMonthlyFee = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MiscProjectManagementMonthlyFee"));
                this.MiscProjectManagementEffectiveDate = DatabaseConnect.DataRowField(row, "MiscProjectManagementEffectiveDate");
                this.LogoFile = DatabaseConnect.DataRowField(row, "LogoFile");
                this.PageTitle = DatabaseConnect.DataRowField(row, "PageTitle");
                this.OptOutLink = DatabaseConnect.DataRowField(row, "OptOutLink");
                this.UserTag1 = DatabaseConnect.DataRowField(row, "UserTag1"); //Used To be ExtraTag
                this.UserTag2 = DatabaseConnect.DataRowField(row, "UserTag2");
                this.UserTag3 = DatabaseConnect.DataRowField(row, "UserTag3");
                this.UserTag4 = DatabaseConnect.DataRowField(row, "UserTag4");
                this.UserTag5 = DatabaseConnect.DataRowField(row, "UserTag5");

                //API Keys
                this.APIAccessKey = DatabaseConnect.DataRowField(row, "APIAccessKey");
                this.APIAccessPasscode = DatabaseConnect.DataRowField(row, "APIAccessPasscode");


            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("SurveyPanel.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public static CMM.SurveyPanel.Rate[] GetRates(int surveyPanelID, int projectTypeID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.SurveyPanel.Rate[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-rates");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "SurveyPanel.GetRates");
                theList = new CMM.SurveyPanel.Rate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMM.SurveyPanel.Rate();
                    theList[counter].LoadRecord(row);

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
        public CMM.SurveyPanel.Quotas[] GetQuotas(int surveyID)
        {

            return CMM.SurveyPanel.Quotas.Get(this.SurveyPanelID, surveyID);
        }

        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.SurveyPanel.MasterTableID, fieldName, this.SurveyPanelID, fieldValue, trackChanges);
        }
        public static string Update(int surveyPanelID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
            surveyPanel.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }

        public string Add()
        {

            if (string.IsNullOrEmpty(this.SurveyPanelName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the survey panel");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-add");
                data.AddParam("@SurveyPanel", this.SurveyPanelName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyPanelID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyPanelID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SurveyPanelID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Survey Panel");
            }


        }


        public static DropDownData[] DropDownListAll()
        {

            int recordCounter = 0;

            CMM.SurveyPanel[] surveyPanelList = SurveyPanel.List();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[surveyPanelList.Length];

            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyPanelList[counter].SurveyPanelID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyPanelList[counter].SurveyPanelName;
                recordCounter++;
            }



            return dropDownList;
        }

        public static DropDownData[] DropDownList(Personnel.SurveyPanelList[] surveyPanelList2, string headerRow = "")
        {

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;


            dropDownList = new CMM.DropDownData[surveyPanelList2.Length + 1];
            dropDownList[recordCounter] = new CMM.DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            if (string.IsNullOrEmpty(headerRow))
            {
                headerRow = "-- Survey Panel --";
            }

            dropDownList[recordCounter].DropDownDescription = headerRow;

            for (int counter = 0; counter < surveyPanelList2.Length; counter++)
            {
                CMM.SurveyPanel surveyPanel = new CMM.SurveyPanel(surveyPanelList2[counter].SurveyPanelID);
                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyPanelList2[counter].SurveyPanelID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyPanel.SurveyPanelName;
            }



            return dropDownList;
        }
        public static DropDownData[] DropDownList(SurveyPanel[] surveyPanelList)
        {

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[surveyPanelList.Length];
            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                CMM.SurveyPanel surveyPanel = surveyPanelList[counter];
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = surveyPanelList[counter].SurveyPanelID.ToString();
                dropDownList[counter].DropDownDescription = surveyPanel.SurveyPanelName;
            }



            return dropDownList;
        }


        public static string UpdateRateChange()
        {
            int surveyPanelID = Functions.cmm_cint(Functions.FormData("SurveyPanelID"));
            int projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
            int surveyPanelRateID = Functions.cmm_cint(Functions.FormData("SurveyPanelRateID"));
            string rateEffectiveDate = Functions.cmm_date(Functions.FormData("RateChangeEffectiveDate"));
            double cpiRate = Functions.cmm_csng(Functions.FormData("CPIRate"));
            double ipiRate = Functions.cmm_csng(Functions.FormData("IPIRate"));
            string projectManagementEffectiveDate = Functions.cmm_date(Functions.FormData("ProjectManagementEffectiveDate"));
            if (string.IsNullOrEmpty(projectManagementEffectiveDate))
            {
                projectManagementEffectiveDate = rateEffectiveDate;
            }
            double projectManagementMonthlyFee = Functions.cmm_csng(Functions.FormData("ProjectManagementMonthlyFee"));

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-ratechange-update2");
                data.AddParam("@SurveyPanelRateID", surveyPanelRateID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@CPIRate", cpiRate);
                data.AddParam("@IPIRate", ipiRate);
                data.AddParam("@EffectiveDate", rateEffectiveDate);
                data.AddParam("@ManagementEffectiveDate", projectManagementEffectiveDate);
                data.AddParam("@ManagementFee", projectManagementMonthlyFee);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.UpdateRateChange", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, "success");


        }
        public static string Remove(int surveyPanelID)
        {
            CMM.SurveyPanel surveyPanel = new CMM.SurveyPanel(surveyPanelID);
            return surveyPanel.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SurveyPanelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this survey panel");
            }
            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-remove");
                data.AddParam("@SurveyPanelID", this.SurveyPanelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.SurveyPanel(this.SurveyPanelID, caption);
            }
            else
            {
                return CMM.Links.SurveyPanel(this.SurveyPanelID, this.SurveyPanelName);
            }
        }

        public Personnel[] PersonnelList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-personnel-list");
                data.AddParam("@SurveyPanelID", this.SurveyPanelID);
                dt = data.GetData(true, "SurveyPanel.PersonnelList");
                theList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Personnel();
                    theList[counter].LoadRecord(row, "WebPermissionsID");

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
        public static string PersonnelAdd(int surveyPanelID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-personnel-add");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string PersonnelRemove(int surveyPanelID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-personnel-remove");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }


        public string APIKeyGenerate()
        {

            string randomCode = "";
            bool validCode = false;
            int seedNumber = 0;

            while ((!validCode) && (seedNumber <= 15))
            {
                seedNumber++;
                randomCode = Functions.RandomCode(15, seedNumber);

                //check to make sure that doesn't exist
                SurveyPanel checkSurveyPanel = new SurveyPanel(randomCode);
                if (checkSurveyPanel.SurveyPanelID == 0)
                {

                    this.Update("APIAccessKey", randomCode);

                    seedNumber++;
                    randomCode = Functions.RandomCode(8, seedNumber);
                    this.Update("APIAccessPasscode", randomCode);

                    return CMM.JSON.jsonWrite(true, "API Codes Generated");
                }
            }

            return CMM.JSON.jsonWrite(false, "Problems Creating API Key.  Try Again");



        }
        public static string APIKeyGenerate(int surveyPanelID)
        {
            SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
            return surveyPanel.APIKeyGenerate();
        }

        public string APIKeyBlank()
        {

            this.Update("APIAccessKey", "");
            this.Update("APIAccessPasscode", "");

            return CMM.JSON.jsonWrite(true, "API Codes Have Been Cleared");

        }
        public static string APIKeyBlank(int surveyPanelID)
        {
            SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
            return surveyPanel.APIKeyBlank();
        }

        public string APILink(string functionCall)
        {
            if ((string.IsNullOrEmpty(this.APIAccessKey)) || (string.IsNullOrEmpty(this.APIAccessPasscode)))
            {
                return "API Link can't be created.  No API Keys created";
            }

            string apiLink = Functions.WebsitePortal() + "/api/function.aspx?APIKey=" + APIAccessKey + "&APIPasscode=" + APIAccessPasscode + "&fn=" + functionCall + "&pid=[PROJECTID]";
            return apiLink;
        }
        public SurveyPanel.RateHistory[] GetRateHistory()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPanel.RateHistory[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-ratechange-history");
                data.AddParam("@SurveyPanelID", this.SurveyPanelID);
                dt = data.GetData(true, "SurveyPanel.Bids.GetbyProject");
                theList = new SurveyPanel.RateHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPanel.RateHistory();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.RateHistory.GetRateHistory", Functions.WebsiteRootLocation());
                log.AddNote("SurveyPanelID", this.SurveyPanelID);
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
        public SurveyPanel.HistoryReport[] GetHistoryReport(string startDate = "", string endDate = "", string searchText = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPanel.HistoryReport[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@Type", "surveypanel-history-report");
                data.AddParam("@SurveyPanelID", this.SurveyPanelID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "SurveyPanel.Bids.GetHistoryReport");
                theList = new SurveyPanel.HistoryReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPanel.HistoryReport();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.GetHistoryReport", Functions.WebsiteRootLocation());
                log.AddNote("SurveyPanelID", this.SurveyPanelID);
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
        public static void Redirect(Project project, UserSurvey usersurvey, int surveyQuestionID = 0, bool ignoreWalkThroughOption = false)
        {

            SurveyPanel surveyPanel = new SurveyPanel(usersurvey.SurveyPanelID);

            string redirectLink = "";
            long securityKey = 0;
            string surveyQuestionID1 = "";
            string surveyQuestionID2 = "";
            string surveyQuestionLink = "";
            string userTag = "";
            string userTag1 = "";
            string userTag2 = "";
            string userTag3 = "";
            string userTag4 = "";
            string userTag5 = "";

            if (string.IsNullOrEmpty(usersurvey.FinalStatus))
            {
                return;
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag))
            {
                userTag = usersurvey.SurveyPanelUserID;
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag1))
            {
                userTag1 = usersurvey.SurveyPanelTag1;
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag2))
            {
                userTag2 = usersurvey.SurveyPanelTag2;
            }
            if (!string.IsNullOrEmpty(surveyPanel.UserTag3))
            {
                userTag3 = usersurvey.SurveyPanelTag3;
            }
            if (!string.IsNullOrEmpty(surveyPanel.UserTag4))
            {
                userTag4 = usersurvey.SurveyPanelTag4;
            }
            if (!string.IsNullOrEmpty(surveyPanel.UserTag5))
            {
                userTag5 = usersurvey.SurveyPanelTag5;
            }


            Disposition dispCode = new Disposition(usersurvey.FinalStatus);
            if (dispCode.CompleteRecord)
            {
                redirectLink = surveyPanel.CompletedSurveyLink;

                //DJR - 4.14.12 - Added just in case we add more SSI values
                if ((surveyPanel.HighSecurityKey > 0))
                {
                    //SSI PID Formulat (basic key (key1) * entity ID) - high key (key2)
                    //entityID=  SurvyPanelUserID
                    //djr 1.10.19 - formula changed med = (HighSecurity * PanelUserID) - K2;
                    securityKey = (surveyPanel.HighSecurityKey * Functions.cmm_clng(usersurvey.SurveyPanelUserID)) - CMM.Functions.cmm_cint(usersurvey.SurveyPanelTag1);
                }

            }
            else
            {
                switch (usersurvey.FinalStatus)
                {
                    case "NQF":     //Quota Full
                        redirectLink = surveyPanel.OverQuotaSurveyLink;
                        break;
                    case "NQVD":
                    case "NQVF":
                        if (!string.IsNullOrEmpty(surveyPanel.QualityFailedSurveyLink))
                        {
                            redirectLink = surveyPanel.QualityFailedSurveyLink;
                        }
                        else
                        {
                            redirectLink = surveyPanel.NotQualifiedSurveyLink;
                        }
                        break;
                    default:        //NNQ, COK, Not Qualifieds
                        redirectLink = surveyPanel.NotQualifiedSurveyLink;
                        break;
                }//switchs            
            }


            if (string.IsNullOrEmpty(redirectLink))
            {
                Error.ErrorPage("SP-550.01");

            }

            //let's build the link
            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG]", userTag);

            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG1]", userTag1);
            redirectLink = Functions.cmm_replace(redirectLink, "[EXTRATAG]", userTag1);
            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG2]", userTag2);
            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG3]", userTag3);
            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG4]", userTag4);
            redirectLink = Functions.cmm_replace(redirectLink, "[USERTAG5]", userTag5);
            redirectLink = Functions.cmm_replace(redirectLink, "[SECURITY_CODE]", securityKey);

            //HASH OPTIONS           
            if (Functions.cmm_stringExists(redirectLink, "[KEY_NUMBER]"))
            {
                //put hte hash key number
                redirectLink = Functions.cmm_replace(redirectLink, "[KEY_NUMBER]", surveyPanel.HashKeyNumber);

                //create a new variable to work with
                string hashRedirectLink = redirectLink;

                string hashValue = "";

                hashRedirectLink = Functions.cmm_replace(hashRedirectLink, "https://", "");
                if (hashRedirectLink.Length > 0)
                {
                    int firstSlash = Functions.FindStringLocation(hashRedirectLink, "/");


                    hashRedirectLink = Functions.cmm_right(hashRedirectLink, (hashRedirectLink.Length - firstSlash));

                    //decide which hash to use
                    if (Functions.cmm_stringExists(redirectLink, "[HASH_SHA1]"))
                    {
                        hashRedirectLink = Functions.cmm_replace(hashRedirectLink, "&_s=[HASH_SHA1]", "");
                        hashValue = CMM.Hashcode.GetSHA1(hashRedirectLink, surveyPanel.SecretHashKey);
                        redirectLink = Functions.cmm_replace(redirectLink, "[HASH_SHA1]", hashValue);

                    }

                    if (Functions.cmm_stringExists(redirectLink, "[HASH_SHA256]"))
                    {
                        hashRedirectLink = Functions.cmm_replace(hashRedirectLink, "&_s=[HASH_SHA256]", "");
                        hashValue = CMM.Hashcode.GetSHA256(hashRedirectLink, surveyPanel.SecretHashKey);
                        redirectLink = Functions.cmm_replace(redirectLink, "[HASH_SHA256]", hashValue);
                    }
                }
            }



            redirectLink = Functions.cmm_replace(redirectLink, "[DYNATA_CODE]", project.DynataCode);

            if (surveyPanel.SurveyPanelID == 213) //Toluna
            {
                int tolunaGIDValue = Functions.cmm_cint(userTag);
                tolunaGIDValue = tolunaGIDValue * 521;
                int tolunaGIDModValue = Functions.GetModValue(tolunaGIDValue, 5743);

                redirectLink = Functions.cmm_replace(redirectLink, "[tolunaformula]", tolunaGIDModValue);

            }

            surveyQuestionID1 = Hashcode.EncodeValue(surveyQuestionID);
            surveyQuestionID2 = Hashcode.EncodeValueSecondValue(surveyQuestionID, surveyQuestionID1);
            surveyQuestionLink = "sqid=" + surveyQuestionID1 + "&zzz=" + surveyQuestionID2 + "&usid=" + usersurvey.UserSurveyID1 + "&qqq=" + usersurvey.UserSurveyID2;
            redirectLink = Functions.cmm_replace(redirectLink, "[SQID]", surveyQuestionLink);

            //based on the project version
            int websiteTypeID = Functions.GetWebsiteID();
            if (websiteTypeID == AdminWebsite.WEBSITE_SURVEY)
            {
                redirectLink = Functions.cmm_replace(redirectLink, "www.research.fm", "survey.research.fm");
            }

            //Update the UserSurvey Record to the link
            usersurvey.Update("RedirectLink", redirectLink);
            usersurvey.RedirectLink = redirectLink;

            if ((usersurvey.WalkThrough)) // & (!ignoreWalkThroughOption))
            {
                usersurvey.WalkthroughRedirectLink = Functions.WebsiteRootLocation() + "survey/wt_finished.aspx?sqid=" + surveyQuestionID + "&usid=" + usersurvey.UserSurveyID1 + "&qqq=" + usersurvey.UserSurveyID2;
            }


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
                fieldID = AdminField.GetFieldID(CMM.SurveyPanel.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyPanelID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static CMM.SurveyPanel[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.SurveyPanel[] list = null;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-list");
                dt = data.GetData(true, "SurveyPanel.List");

                list = new CMM.SurveyPanel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new CMM.SurveyPanel();

                    list[rowCounter].LoadRecord(row);
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanel.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static SurveyPanel Get(SurveyPanel[] surveyPanelList, int surveyPanelID)
        {
            SurveyPanel surveyPanel = null;

            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                surveyPanel = surveyPanelList[counter];
                if (surveyPanelID == surveyPanel.SurveyPanelID)
                {
                    return surveyPanel;
                }
            }

            return surveyPanel;
        }
        public static SurveyPanel[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPanel[] surveyPanelList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Project.Search");
                surveyPanelList = new SurveyPanel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    surveyPanelList[counter] = new SurveyPanel();
                    surveyPanelList[counter].LoadRecord(row);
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

            return surveyPanelList;

        }


        public static SurveyPanel[] SearchByPersonnel(string searchText, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPanel[] surveyPanelList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Process";
                data.AddParam("@Type", "surveypanel-search-exclude-user-permissions");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, "Project.Search");
                surveyPanelList = new SurveyPanel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    surveyPanelList[counter] = new SurveyPanel();
                    surveyPanelList[counter].LoadRecord(row);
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

            return surveyPanelList;
        }
        #endregion


        public class Stats
        {

            public int ProjectID = 0;
            public int SurveyPanelID = 0;
            public int SurveysStarted = 0;
            public int SurveysCompleted = 0;
            public int NotQualified = 0;
            public int QuotaFull = 0;
            public int OtherNotQualified = 0;
            public int CMXRecords = 0;
            public int TotalSurveyCompletes = 0;
            public double SurveyCompletePercentage = 0;
            public string SurveyPanel = "";

            //non db
            public string Link = "";
            public string IncidenceRate = "";

            public Stats() { }
            public static SurveyPanel.Stats[] Get(int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SurveyPanel.Stats[] dataList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "SurveyPanel_Survey_Process";
                    data.AddParam("@Type", "surveypanel-stats");
                    data.AddParam("@ProjectID", surveyID);
                    dt = data.GetData(true, "SurveyPanel.Stats.Get");
                    dataList = new SurveyPanel.Stats[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        dataList[counter] = new SurveyPanel.Stats();
                        dataList[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.Stats.Get", Functions.WebsiteRootLocation());
                    log.AddNote("ProjectID", surveyID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
                return dataList;
            }
            private void LoadRecord(DataRow row)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.Stats.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanel.Stats.LoadData"));
                    this.SurveysStarted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysStarted", "SurveyPanel.Stats.LoadData"));
                    this.SurveysCompleted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysCompleted", "SurveyPanel.Stats.LoadData"));
                    this.NotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NotQualified", "SurveyPanel.Stats.LoadData"));
                    this.QuotaFull = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaFull", "SurveyPanel.Stats.LoadData"));
                    this.OtherNotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OtherNotQualified", "SurveyPanel.Stats.LoadData"));
                    this.CMXRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMXRecords", "SurveyPanel.Stats.LoadData"));
                    this.TotalSurveyCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSurveyCompletes", "SurveyPanel.Stats.LoadData"));
                    this.SurveyCompletePercentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyCompletePercentage", "SurveyPanel.Stats.LoadData"));
                    this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", "SurveyPanel.Stats.LoadData");

                    this.Link = Links.SurveyPanelSurveyLink(this.SurveyPanelID, this.ProjectID, this.SurveyPanel);
                    this.IncidenceRate = Functions.IncidenceRate(this.SurveysStarted, this.SurveysCompleted);

                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.Stats.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static void UpdateSurveyPanelStats()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "Survey_Process_SurveyPanelStats";
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.UpdateSurveyPanelStats", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    data.Dispose();
                }
            }

        }
        public class Rate
        {
            private int MasterTableID = 126;


            public int SurveyPanelRateID = 0;
            public int SurveyPanelID = 0;
            public int ProjectTypeID = 0;
            public double CPIRate = 0;
            public double IPIRate = 0;
            public string RateChangeEffectiveDate = null;
            public double ProjectManagementMonthlyFee = 0;
            public string ProjectManagementEffectiveDate = null;
            public Rate()
            {

            }
            public Rate(int surveyPanelRateID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "SurveyPanel_Process";
                    data.AddParam("@Type", "surveypanel-rates-information");
                    data.AddParam("@SurveyPanelRateID", surveyPanelRateID);
                    dt = data.GetData(true, "SurveyPanel.LoadData");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);

                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("SurveyPanelRateID", surveyPanelRateID);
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
                    this.SurveyPanelRateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelRateID", "SurveyPanel.RateHistory.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanel.RateHistory.LoadData"));
                    this.CPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.IPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "IPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", "SurveyPanel.RateHistory.LoadData"));
                    this.RateChangeEffectiveDate = DatabaseConnect.DataRowField(row, "RateChangeEffectiveDate", "SurveyPanel.RateHistory.LoadData");
                    this.ProjectManagementMonthlyFee = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ProjectManagementMonthlyFee", "SurveyPanel.RateHistory.LoadData"));
                    this.ProjectManagementEffectiveDate = DatabaseConnect.DataRowField(row, "ProjectManagementEffectiveDate", "SurveyPanel.RateHistory.LoadData");
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.Rate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyPanelID, fieldValue, trackChanges);
            }
            public static string Update(int surveyPanelRateID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                SurveyPanel.Rate surveyPanelRate = new SurveyPanel.Rate(surveyPanelRateID);
                surveyPanelRate.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");

            }

        }
        public class Bids
        {

            private int MasterTableID = 60;

            public int SurveysStarted = 0;
            public int SurveysCompleted = 0;
            public int NotQualified = 0;
            public int QuotaFull = 0;
            public int CMXRecords = 0;
            public int SurveyPanelBidID = 0;
            public double FinalCost = 0;
            public string Notes = "";
            public double CPIRate = 0;
            public double IPIRate = 0;
            public string SurveyPanel = "";
            public int SurveyPanelID = 0;
            public int ProjectID = 0;
            public string FinalizedDate = null;
            public bool FinalCostCalculated = false;
            public int SurveysBadCompletes = 0;
            public int TotalSurveyCompletes = 0;
            public int OtherNotQualified = 0;
            public int ProjectTypeID = 0;
            public string AgreementName = "";
            public string AgreementSigned = null;
            public double CalculatedTotal = 0;
            public string FinalizedCalculatedClass = "";
            public string CPICalculatedClass = "";


            public double UseCPIRate = 0;
            public double UseIPIRate = 0;
            public double CompletePercentage = 0;


            public Bids()
            { }

            public Bids(int surveyPanelBidID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "SurveyPanel_Process";
                    data.AddParam("@Type", "surveypanel-bids-information");
                    data.AddParam("@SurveyPanelBidID", surveyPanelBidID);
                    dt = data.GetData(true, "SurveyPanel.surveyPanelBids");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadDataBidOnly(row);

                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.LoadData", Functions.WebsiteRootLocation());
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
            public static SurveyPanel.Bids[] LoadbyProject(int projectID, int projectTypeID = 0, CMM.Project project = null)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SurveyPanel.Bids[] dataList = null;
                int counter = 0;

                if (project == null)
                {
                    project = new CMM.Project(projectID);
                }

                if (projectTypeID == 0)
                {

                    CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                    projectTypeID = salesOrder.ProjectTypeID;

                }

                try
                {

                    data.StoredProcedure = "Project_Process";
                    data.AddParam("@Type", "project-bids");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, "SurveyPanel.Bids.GetbyProject");
                    dataList = new SurveyPanel.Bids[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        dataList[counter] = new SurveyPanel.Bids();
                        dataList[counter].LoadRecord(row);
                        dataList[counter].ProjectTypeID = projectTypeID;
                        dataList[counter].ComputeActualCost(project);
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyPanel.Bids.GetbyProject", Functions.WebsiteRootLocation());
                    log.AddNote("ProjectID", projectID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
                return dataList;
            }

            public static SurveyPanel.Bids Get(SurveyPanel.Bids[] surveyPanelBidList, int surveyPanelID)
            {
                SurveyPanel.Bids surveyPanelBid = null;

                for (int counter = 0; counter < surveyPanelBidList.Length; counter++)
                {
                    surveyPanelBid = surveyPanelBidList[counter];

                    if (surveyPanelBid.SurveyPanelID == surveyPanelID)
                    {
                        return surveyPanelBid;
                    }
                }

                return surveyPanelBid;
            }
            public static SurveyPanel.Bids[] LoadbySurvey(int projectID = 0)
            {
                SurveyPanel.Bids[] dataList = null;
                Project project = new CMM.Project(projectID);
                dataList = LoadbyProject(project.ProjectID);

                return dataList;
            }
            public static int Add(int projectID, int surveyPanelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                int surveyPanelBidID = 0;
                try
                {

                    data.StoredProcedure = "SurveyPanel_Process";
                    data.AddParam("@Type", "surveypanel-bids-add");
                    data.AddParam("@ProjectID", projectID);
                    data.AddParam("@SurveyPanelID", surveyPanelID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    surveyPanelBidID = Functions.cmm_cint(data.NewID());
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.Bids.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    data.Dispose();
                }

                return surveyPanelBidID;
            }
            public double TotalRate(Project project)
            {
                double totalRate = 0;
                string rateDateCheck = "";

                CMM.SalesOrder salesOrder = new SalesOrder();

                if (project != null)
                {
                    salesOrder = new SalesOrder(project.SalesOrderID);
                }



                rateDateCheck = Functions.cmm_date(project.SurveyStartDate);

                if (string.IsNullOrEmpty(rateDateCheck))
                {
                    rateDateCheck = Functions.Today();
                }

                //get the rates
                CMM.SurveyPanel.Rate[] rates = CMM.SurveyPanel.GetRates(this.SurveyPanelID, this.ProjectTypeID);



                if (this.CPIRate == 0)
                {
                    this.UseCPIRate = 1000;
                    this.UseIPIRate = 500;

                    for (int counter = 0; counter < rates.Length; counter++)
                    {
                        CMM.SurveyPanel.Rate rate = rates[counter];
                        if (rate.ProjectTypeID == this.ProjectTypeID)
                        {



                            if (Functions.cmm_dateDiff(rateDateCheck, Functions.cmm_date(rate.RateChangeEffectiveDate), "d") >= 0)
                            {
                                this.UseCPIRate = rate.CPIRate;

                                this.UseIPIRate = rate.IPIRate;
                                break;
                            }

                        }
                    }



                }
                else
                {
                    this.UseCPIRate = this.CPIRate;
                    this.UseIPIRate = this.IPIRate;
                    this.CPICalculatedClass = "manual_rate";
                }


                totalRate = this.UseCPIRate + this.UseIPIRate;
                return totalRate;
            }
            public void LoadDataBidOnly(DataRow row)
            {
                try
                {
                    this.SurveyPanelBidID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelBidID", "SurveyPanel.Bids.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanel.Bids.LoadData"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.Bids.LoadData"));
                    this.FinalCost = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "FinalCost", "SurveyPanel.Bids.LoadData"));
                    this.Notes = DatabaseConnect.DataRowField(row, "Notes", "SurveyPanel.Bids.LoadData");
                    this.CPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CPIRate", "SurveyPanel.Bids.LoadData"));
                    this.IPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "IPIRate", "SurveyPanel.Bids.LoadData"));
                    this.AgreementName = DatabaseConnect.DataRowField(row, "AgreementName", "SurveyPanel.Bids.LoadData");
                    this.AgreementSigned = DatabaseConnect.DataRowField(row, "AgreementSigned", "SurveyPanel.Bids.LoadData");
                    this.FinalizedDate = DatabaseConnect.DataRowField(row, "FinalizedDate", "SurveyPanel.Bids.LoadData");

                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("SurveyPanel.Bids.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            private void LoadRecord(DataRow row, string optionFields = "")
            {
                try
                {
                    this.SurveysStarted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysStarted", "SurveyPanel.Bids.LoadData"));
                    this.SurveysCompleted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysCompleted", "SurveyPanel.Bids.LoadData"));
                    this.NotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NotQualified", "SurveyPanel.Bids.LoadData"));
                    this.QuotaFull = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaFull", "SurveyPanel.Bids.LoadData"));
                    this.CMXRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMXRecords", "SurveyPanel.Bids.LoadData"));
                    this.SurveyPanelBidID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelBidID", "SurveyPanel.Bids.LoadData"));
                    this.FinalCost = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "FinalCost", "SurveyPanel.Bids.LoadData"));
                    this.Notes = DatabaseConnect.DataRowField(row, "Notes", "SurveyPanel.Bids.LoadData");
                    this.CPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CPIRate", "SurveyPanel.Bids.LoadData"));
                    this.IPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "IPIRate", "SurveyPanel.Bids.LoadData"));
                    this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", "SurveyPanel.Bids.LoadData");
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanel.Bids.LoadData"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.Bids.LoadData"));
                    this.FinalizedDate = DatabaseConnect.DataRowField(row, "FinalizedDate", "SurveyPanel.Bids.LoadData");
                    this.SurveysBadCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysBadCompletes", "SurveyPanel.Bids.LoadData"));
                    this.TotalSurveyCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSurveyCompletes", "SurveyPanel.Bids.LoadData"));
                    this.OtherNotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OtherNotQualified", "SurveyPanel.Bids.LoadData"));
                    this.AgreementName = DatabaseConnect.DataRowField(row, "AgreementName", "SurveyPanel.Bids.LoadData");
                    this.CompletePercentage = Functions.cmm_divide(this.SurveysCompleted, this.TotalSurveyCompletes);

                    if (Functions.cmm_findValue(optionFields, "ProjectID"))
                    {
                        this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.Bids.LoadData"));
                    }
                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("SurveyPanel.Bids.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public void ComputeActualCost(Project project)
            {


                double totalRate = this.TotalRate(project);

                if (this.FinalCost > 0)
                {
                    this.CalculatedTotal = this.FinalCost;
                    //if the cost is finalized then set the class to "finalized"			
                    if (this.FinalCostCalculated)
                    {
                        this.FinalizedCalculatedClass = "finalized_rate";
                    }
                    else
                    {
                        //otherwise it was a manual rate entered
                        this.FinalizedCalculatedClass = "manual_rate";
                    }
                }
                else
                {
                    //not compute based on the total completes
                    this.CalculatedTotal = totalRate * (this.SurveysCompleted + this.SurveysBadCompletes);

                    if (((this.SurveysCompleted > 0) | (this.SurveysBadCompletes > 0)) & (this.CalculatedTotal == 0))
                    {
                        this.CPICalculatedClass = "error_rate";
                        this.FinalizedCalculatedClass = "error_rate";
                    }
                    else
                    {
                        this.CPICalculatedClass = "default_rate";
                        this.FinalizedCalculatedClass = "default_rate";

                    }
                }
            }
            public void ComputeActualCost(Project project, int numCompletes)
            {
                double totalRate = this.TotalRate(project);

                //not compute based on the total completes
                this.CalculatedTotal = totalRate * numCompletes;

            }
            //*****************************************************
            //basic update/get/delete/add information
            //*****************************************************
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyPanelBidID, fieldValue, trackChanges);
            }
            public static void Update(int surveyPanelBidID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                SurveyPanel.Bids bid = new SurveyPanel.Bids(surveyPanelBidID);
                string updateFieldValue = Functions.cmm_cstr(fieldValue);
                string tempFieldValue = Functions.cmm_cstr(fieldValue);

                if (tempFieldValue == "INTRANET-CHANGE")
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
                            break;
                        case "date":
                            updateFieldValue = Functions.cmm_date(updateFieldValue);
                            break;
                    }
                }

                bid.Update(fieldName, updateFieldValue, trackChanges);
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        }
        public class RateHistory
        {
            public int SurveyPanelRateHistoryID = 0;
            public int SurveyPanelID = 0;
            public double CalloutCPIRate = 0;
            public double CalloutIPIRate = 0;
            public double OMTCPIRate = 0;
            public double OMTIPIRate = 0;
            public double MiscCPIRate = 0;
            public double MiscIPIRate = 0;
            public string EffectiveDate = null;
            public string DateAdded = null;
            public string AddedBy = "";

            public RateHistory() { }



            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.SurveyPanelRateHistoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelRateHistoryID", "SurveyPanel.RateHistory.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanel.RateHistory.LoadData"));
                    this.CalloutCPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CalloutCPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.CalloutIPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CalloutIPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.OMTCPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "OMTCPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.OMTIPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "OMTIPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.MiscCPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MiscCPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.MiscIPIRate = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MiscIPIRate", "SurveyPanel.RateHistory.LoadData"));
                    this.EffectiveDate = DatabaseConnect.DataRowField(row, "EffectiveDate", "SurveyPanel.RateHistory.LoadData");
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", "SurveyPanel.RateHistory.LoadData");
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", "SurveyPanel.Bids.LoadData");
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.RateHistory.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

        }
        public class HistoryReport
        {
            public int ProjectID = 0;
            public string ProjectName = "";
            public int TotalSurveyCompletes = 0;
            public double SurveyCompletePercentage = 0;
            public int SurveysStarted = 0;
            public int SurveysCompleted = 0;
            public int NotQualified = 0;
            public int QuotaFull = 0;
            public int OtherNotQualified = 0;
            public string LastUpdateDate = null;

            public HistoryReport() { }



            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.HistoryReport.LoadData"));
                    this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", "SurveyPanel.HistoryReport.LoadData");
                    this.TotalSurveyCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSurveyCompletes", "SurveyPanel.HistoryReport.LoadData"));
                    this.SurveyCompletePercentage = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SurveyCompletePercentage", "SurveyPanel.HistoryReport.LoadData"));
                    this.SurveysStarted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysStarted", "SurveyPanel.HistoryReport.LoadData"));
                    this.SurveysCompleted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysCompleted", "SurveyPanel.RateHistory.LoadData"));
                    this.NotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NotQualified", "SurveyPanel.HistoryReport.LoadData"));
                    this.QuotaFull = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaFull", "SurveyPanel.HistoryReport.LoadData"));
                    this.OtherNotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OtherNotQualified", "SurveyPanel.HistoryReport.LoadData"));
                    this.LastUpdateDate = DatabaseConnect.DataRowField(row, "LastUpdateDate", "SurveyPanel.HistoryReport.LoadData");

                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.HistoryReport.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

        }
        public class Quotas
        {
            public int ProjectID = 0;
            public int QuotaID = 0;
            public int QuotaGroupID = 0;
            public string QuotaName = "";
            public int WebCompletes = 0;
            public int WebTarget = 0;
            public int NumRecords = 0;
            public string GroupName = "";

            public int NumRemaining = 0;

            public Quotas()
            {

            }

            public static SurveyPanel.Quotas[] Get(int surveyPanelID, int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SurveyPanel.Quotas[] dataList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "SurveyPanel_Survey_Process";
                    data.AddParam("@Type", "surveypanel-stats-by-quota");
                    data.AddParam("@ProjectID", surveyID);
                    data.AddParam("@SurveyPanelID", surveyPanelID);
                    dt = data.GetData(true, "SurveyPanel.Quotas.Get");
                    dataList = new SurveyPanel.Quotas[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        dataList[counter] = new SurveyPanel.Quotas();
                        dataList[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanel.Quotas.Get", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
                return dataList;
            }
            private void LoadRecord(DataRow row)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "SurveyPanel.Quotas.LoadData"));
                    this.QuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaID", "SurveyPanel.Quotas.LoadData"));
                    this.QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaGroupID", "SurveyPanel.Quotas.LoadData"));
                    this.WebCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebCompletes", "SurveyPanel.Quotas.LoadData"));
                    this.WebTarget = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebTarget", "SurveyPanel.Quotas.LoadData"));
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "SurveyPanel.Quotas.LoadData"));
                    this.GroupName = DatabaseConnect.DataRowField(row, "GroupName", "SurveyPanel.Quotas.LoadData");
                    this.QuotaName = DatabaseConnect.DataRowField(row, "QuotaName", "SurveyPanel.Quotas.LoadData");



                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("SurveyPanel.Quotas.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

        }
        public class Counts
        {
            public int NumRecords = 0;
            public string FinalStatus = "";
            public string FinalStatusDescription = "";

        }
    } //class SurveyPanel
}	//namespcae CMM