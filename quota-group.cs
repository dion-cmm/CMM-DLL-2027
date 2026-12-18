using System;
using System.Data;
using System.Runtime.Serialization;
namespace CMM
{
    [DataContract]
    public class QuotaGroup
    {
        #region

        public const int MasterTableID = 48;


        public int QuotaGroupID = 0;
        public int ProjectID = 0;
        [DataMember]
        public string GroupName = "";
        public int ShowOrder = 0;
        public int CheckSurveyQuestionID = 0;
        public bool CounterQuota = false;
        public bool SingleQuota = false;
        public bool Valid = true;
        [DataMember]
        public Quota[] Quotas;
        public bool NotQualified = false;
        public bool QuotaFull = false;

        //this fields are in the database but are only used for copying type processes       
        public int Copy_QuotaGroupID = 0;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        public QuotaGroup()
        { }

        public QuotaGroup(int quotaGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quotagroup-information");
                data.AddParam("@QuotaGroupID", quotaGroupID);
                dt = data.GetData(true, "QuotaGroup.LoadRecord");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("QuotaGroup.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("quotaGroupID", quotaGroupID);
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
        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaGroupID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.GroupName = DatabaseConnect.DataRowField(row, "GroupName");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.CheckSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CheckSurveyQuestionID"));
                this.CounterQuota = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CounterQuota"));
                this.SingleQuota = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SingleQuota"));
                this.Copy_QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Copy_QuotaGroupID"));

                //initialize
                this.Valid = true;
                this.NotQualified = false;
                this.QuotaFull = false;
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("QuotaGroup.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.QuotaGroup.MasterTableID, fieldName, this.QuotaGroupID, fieldValue, trackChanges);
        }
        public static string Update(int quotaGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            try
            {
                QuotaGroup quotaGroup = new QuotaGroup(quotaGroupID);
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
                quotaGroup.Update(fieldName, updateFieldValue, trackChanges);

            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public string Get(string fieldName)
        {
            return QuotaGroup.Get(this.QuotaGroupID, fieldName);
        }
        public static string Get(int quotaGroupID, string fieldName)
        {
            QuotaGroup temp = new QuotaGroup();

            return CMM.Data.GetData(CMM.QuotaGroup.MasterTableID, fieldName, quotaGroupID);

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
                fieldID = AdminField.GetFieldID(CMM.QuotaGroup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.QuotaGroupID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************



        public static string Add(int projectID = 0, string groupName = "", int counterQuota = -1)
        {
            int quotaGroupID = 0;

            if (projectID == 0)
            {
                projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No  Survey ID Provided");
            }

            if (string.IsNullOrEmpty(groupName))
            {
                groupName = Functions.FormData("GroupName");
            }

            if (string.IsNullOrEmpty(groupName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a group name");
            }

            if (counterQuota == -1)
            {
                counterQuota = Functions.cmm_cint(Functions.FormData("CounterQuota"));
            }

            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-group-add");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@GroupName", groupName);
                data.AddParam("@CounterQuota", counterQuota);
                quotaGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }

            return CMM.JSON.jsonWrite(true, quotaGroupID.ToString());
        }
        public static QuotaGroup Add(int surveyID, string groupName)
        {
            //add the group
            QuotaGroup.Add(surveyID, groupName, -1);
            QuotaGroup quotaGroup = new QuotaGroup();

            Project project = new Project(surveyID, "quotas");

            for (int counter = 0; counter < project.Quotas.Length; counter++)
            {
                QuotaGroup tempQuotaGroup = project.Quotas[counter];

                if (Functions.LowerCase(tempQuotaGroup.GroupName) == Functions.LowerCase(groupName))
                {
                    return tempQuotaGroup;
                }
            }

            return quotaGroup;
        }

        public Quota AddQuota(string quotaName)
        {
            //add the quota to this group
            Quota.Add(this.ProjectID, this.QuotaGroupID, quotaName);
            Project project = new Project(this.ProjectID, "quotas");

            return project.GetQuota(quotaName);

        }
        public static int Copy(int surveyID, int quotaGroupID)
        {
            int newQuotaGroupID = 0;
            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-group-copy");
                data.AddParam("@ProjectID", surveyID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                newQuotaGroupID = data.NewID(true);
            }
            catch
            {

            }

            return newQuotaGroupID;
        }
        public static string RemoveAllBySurvey(int projectID = 0)
        {

            if (projectID == 0)
            {
                projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No  Survey ID Provided");
            }

            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-group-delete-all-for-survey");
                data.AddParam("@ProjectID", projectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }

            Project project = new Project(projectID);
            project.Notes = Functions.AddNote(project.Notes, "Remove All Quota Groups/Quotas");
            project.Update("Notes", project.Notes, true);

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string Remove(int projectID = 0, int quotaGroupID = 0)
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

            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-group-delete");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }


            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string Move(int projectID = 0, int moveFromQuotaGroupID = 0, int moveToQuotaGroupID = 0)
        {
            if (projectID == 0)
            {
                projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Didn't provide a Survey ");
            }


            if (moveFromQuotaGroupID == 0)
            {
                moveFromQuotaGroupID = Functions.cmm_cint(Functions.FormData("MoveFromQuotaGroupID"));
            }

            if (moveFromQuotaGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Didn't provide a Quota Group to move from");
            }


            if (moveToQuotaGroupID == 0)
            {
                moveToQuotaGroupID = Functions.cmm_cint(Functions.FormData("MoveToQuotaGroupID"));
            }

            if (moveToQuotaGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Didn't provide a Quota Group to move to");
            }


            //first let's load the move to SurveyQuestion and get it's current order

            CMM.QuotaGroup moveToQuotaGroup = new CMM.QuotaGroup(moveToQuotaGroupID);
            CMM.QuotaGroup moveFromQuotaGroup = new CMM.QuotaGroup(moveFromQuotaGroupID);

            if (moveToQuotaGroup.ShowOrder > moveFromQuotaGroup.ShowOrder)
            {
                //update the new show orde
                CMM.QuotaGroup.Update(moveFromQuotaGroupID, "ShowOrder", moveToQuotaGroup.ShowOrder);
                CMM.QuotaGroup.Update(moveFromQuotaGroupID, "TempShowOrder", 1);
                CMM.QuotaGroup.Update(moveToQuotaGroupID, "TempShowOrder", 0);
            }
            else
            {
                //update the new show orde
                CMM.QuotaGroup.Update(moveFromQuotaGroupID, "ShowOrder", moveToQuotaGroup.ShowOrder);
                CMM.QuotaGroup.Update(moveFromQuotaGroupID, "TempShowOrder", 1);
                CMM.QuotaGroup.Update(moveToQuotaGroupID, "TempShowOrder", 1);

            }

            QuotaGroup.ReOrder(projectID);

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static void ReOrder(int surveyID)
        {
            if (surveyID == 0)
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-group-reorder");
                data.AddParam("@ProjectID", surveyID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("QuotaGroup.ReOrder", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }
    }//QuotaGroup

}	//namespcae CMM