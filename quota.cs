using System;
using System.Data;
using System.Runtime.Serialization;
namespace CMM
{
    [DataContract]
    public class Quota
	{
        #region
        //****************************************************************************************************************
        public const int MasterTableID = 47;
        //****************************************************************************************************************

        //****************************************************************************************************************
       
         public string GroupName = "";
        public int QuotaID = 0;
        public int QuotaGroupID = 0;
        [DataMember]
        public string QuotaName = "";
        [DataMember(Name = "Target")]
        public int WebTarget = 0;
        [DataMember(Name = "Complete")]
        public int WebCompletes = 0;
        public int ShowOrder = 0;
        public int Copy_QuotaID = 0;
      
        public int QueueTarget = 0;
              
        public bool QuotaFull = false; //used for UserSurvey
        public bool NotQualified = false;
        public int InQueueCount = 0;
        public bool Valid = true;
        public int CheckSurveyQuestionID = 0;
  
        //non db field
     //   public int WebTargetAdjusted = 0;
        public int WebRemaining = 0;

        [DataMember(Name = "SurveyPanelComplete")]
        public int SurveyPanelCompletes = 0;

        #endregion



        //****************************************************************************************************************
        public Quota()
        {

        }
        public Quota(int quotaID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-information");
                data.AddParam("@QuotaID", quotaID);
                dt = data.GetData(true, "Quota.LoadRecord");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "CMM.Quota.Quota()");
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Quota.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("QuotaID", quotaID);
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
            try
            {
                this.QuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaID", function));
                this.QuotaName = DatabaseConnect.DataRowField(row, "QuotaName", function);
                this.QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaGroupID", function));
                this.WebTarget = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebTarget", function));
             //   this.WebAdjustment = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebAdjustment", function));
                this.WebCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebCompletes", function));
                this.Copy_QuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Copy_QuotaID", function));
              //  this.RDGCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGCompletes", function));
                this.QueueTarget = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QueueTarget", function));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                this.CheckSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CheckSurveyQuestionID", function));
                
                //compute
              //  this.WebTargetAdjusted = this.WebTarget + this.WebAdjustment;
                this.WebRemaining = WebTarget - WebCompletes;
            }
            catch (Exception ex)
            {
                Log log = new Log("Quota.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.Quota.MasterTableID, fieldName, this.QuotaID, fieldValue, trackChanges);
        }
        public static string Update(int quotaID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            try
            {
                Quota quota = new Quota(quotaID);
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

                quota.Update(fieldName, updateFieldValue, trackChanges);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
         public string Get(string fieldName)
        {
            return Quota.Get(this.QuotaID, fieldName);
        }
        public static string Get(int quotaID, string fieldName)
        {
            Quota temp = new Quota();

            return CMM.Data.GetData(CMM.Quota.MasterTableID, fieldName, quotaID);

        }

        public static string Add(int projectID = 0, int quotaGroupID = 0, string quotaName = "")
        {
            int quotaID = 0;
            if (projectID == 0)
            {
                projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No  Survey ID Provided");
            }

            if (quotaGroupID == 0)
            {
                quotaGroupID = Functions.cmm_cint(Functions.FormData("QuotaGroupID"));
            }

            if (quotaGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Quota Group supplied");
            }


            if (string.IsNullOrEmpty(quotaName))
            {
                quotaName = Functions.FormData("QuotaName");
            }

            if (string.IsNullOrEmpty(quotaName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a quota name");
            }
        
            try
            {
                DatabaseConnect data = new DatabaseConnect();

               
                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-add");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                data.AddParam("@QuotaName", quotaName);
                quotaID = data.NewID();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }

            return CMM.JSON.jsonWrite(true, quotaID.ToString());
        }
        public static int Copy(int quotaID, int quotaGroupID)
        {
            int newQuotaID = 0;
            try
            {
                DatabaseConnect data = new DatabaseConnect();

               
                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-copy");
                data.AddParam("@QuotaID", quotaID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                newQuotaID = data.NewID(true);
            }
            catch 
            {

            }

            return newQuotaID;
        }
        
        public static string Remove(int projectID = 0, int quotaGroupID = 0, int quotaID = 0)
        {

            if (projectID == 0)
            {
                projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No  Survey ID Provided");
            }

            if (quotaGroupID == 0)
            {
                quotaGroupID = Functions.cmm_cint(Functions.FormData("QuotaGroupID"));
            }

            if (quotaGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Group Selected");
            }

            if (quotaID == 0)
            {
                quotaID = Functions.cmm_cint(Functions.FormData("QuotaID"));
            }

            if (quotaID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Quota Selected");
            }


            try
            {
                DatabaseConnect data = new DatabaseConnect();

               
                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-delete");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                data.AddParam("@QuotaID", quotaID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string Move(int moveFromQuotaID = 0, int moveToQuotaID = 0)
        {

            if (moveFromQuotaID == 0)
            {
                moveFromQuotaID = Functions.cmm_cint(Functions.FormData("MoveFromQuotaID"));
            }

            if (moveFromQuotaID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Didn't provide a Quota to move from");
            }


            if (moveToQuotaID == 0)
            {
                moveToQuotaID = Functions.cmm_cint(Functions.FormData("MoveToQuotaID"));
            }

            if (moveToQuotaID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Didn't provide a Quota to move to");
            }
            
            
            //first let's load the move to SurveyQuestion and get it's current order

            CMM.Quota moveToQuota = new CMM.Quota(moveToQuotaID);
            CMM.Quota moveFromQuota = new CMM.Quota(moveFromQuotaID);

            if (moveToQuota.ShowOrder > moveFromQuota.ShowOrder)
            {
                //update the new show orde
                CMM.Quota.Update(moveFromQuotaID, "ShowOrder", moveToQuota.ShowOrder);
                CMM.Quota.Update(moveFromQuotaID, "TempShowOrder", 1);
                CMM.Quota.Update(moveToQuotaID, "TempShowOrder", 0);
                CMM.Quota.Update(moveFromQuotaID, "QuotaGroupID", moveToQuota.QuotaGroupID);
            }
            else
            {
                //update the new show orde
                CMM.Quota.Update(moveFromQuotaID, "ShowOrder", moveToQuota.ShowOrder);
                CMM.Quota.Update(moveFromQuotaID, "TempShowOrder", 1);
                CMM.Quota.Update(moveToQuotaID, "TempShowOrder", 1);
                CMM.Quota.Update(moveFromQuotaID, "QuotaGroupID", moveToQuota.QuotaGroupID);

            }

            if (moveToQuota.QuotaGroupID != moveFromQuota.QuotaGroupID)
            {
                Quota.ReOrder(moveFromQuota.QuotaGroupID);
            }
            
            Quota.ReOrder(moveToQuota.QuotaGroupID);

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static void ReOrder(int quotaGroupID)
        {
            if (quotaGroupID == 0)
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-reorder");
                data.AddParam("@QuotaGroupID", quotaGroupID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Quota.ReOrder", Functions.WebsiteRootLocation());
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
    [DataContract]
    public class QuotaJSON
    {

        [DataMember]
        public bool success = false;

        [DataMember]
        public string message = "";

        [DataMember]
        int ProjectID = 0;
        [DataMember]
        string ProjectName = "";
        [DataMember]
        QuotaGroup[] QuotaGroup = new CMM.QuotaGroup[0];


        public QuotaJSON()
        {
        }

        public static string GetQuotas(int projectID, int userID)
        {
            QuotaJSON quotaJSON = new QuotaJSON();

            if (userID == 0)
            {
                quotaJSON.success = false;
                quotaJSON.message = "Invalid User Name";                
            }
            else
            {
                Project project = new Project(projectID);
                project.LoadQuotas();

                quotaJSON.success = true;
                quotaJSON.ProjectID = project.ProjectID;
                quotaJSON.ProjectName = project.ProjectNameFull;
                quotaJSON.QuotaGroup = project.Quotas;
            }
            

            return CMM.JSON.jsonWriteClass(quotaJSON);

        }
        public static string QuotasBySurveyPanel(int projectID, int surveyPanelID)
        {
            QuotaJSON quotaJSON = new QuotaJSON();

            if (surveyPanelID == 0)
            {
                quotaJSON.success = false;
                quotaJSON.message = "Invalid Survey Panel";
                return CMM.JSON.jsonWriteClass(quotaJSON);
            }

            Project project = new Project(projectID);
            if (project.ProjectID == 0)
            {
                quotaJSON.success = false;
                quotaJSON.message = "Invalid Project ID";
                return CMM.JSON.jsonWriteClass(quotaJSON);
            }

            else
            {               
                project.LoadQuotas();

                //get the quotas from the portal call
                CMM.Portal.Quotas[] portalQuotaList = CMM.Portal.GetQuotas(surveyPanelID, projectID);

                for (int quotaCounter = 0; quotaCounter < portalQuotaList.Length; quotaCounter++)
                {
                    CMM.Portal.Quotas portalQuota = portalQuotaList[quotaCounter];

                    CMM.Quota quota = project.GetQuota(portalQuota.QuotaID);
                    quota.SurveyPanelCompletes = portalQuota.SurveyPanelCompletes;
                }


                quotaJSON.success = true;
                quotaJSON.ProjectID = project.ProjectID;
                quotaJSON.ProjectName = project.ProjectNameFull;
                quotaJSON.QuotaGroup = project.Quotas;
            }


            return CMM.JSON.jsonWriteClass(quotaJSON);

        }

    }
}	//namespcae CMM