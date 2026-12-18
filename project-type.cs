using System;
using System.Data;
using System.Reflection;
namespace CMM
{
    public class ProjectType
    {

        //****************************************************************************************************************
        public const int MasterTableID = 39;
        //****************************************************************************************************************

        //****************************************************************************************************************
        //                                                   VARIABLES
        //****************************************************************************************************************
        #region
        public int ProjectTypeID = 0;
        public string ProjectTypeName = "";
        public int EmailRequestID = 0;
        public string CalendarOfDeliverableProjectType = "";
        public bool AllowActionPlans = false;
        public bool AllowActionPlansAlertEmails = false; //
        public bool HideInWorkFlow = false;
        public bool IgnoreInFieldAlertEmail = false; //FID: 5788 - DRJ 6.20.19
        public bool ShowOnResearchPlanner = false; //FID: 6117 - DJR 10.16.19
        public string ResearchMashupProjectLabel = ""; //FID: 6520 - DJR 1.1.20
        public bool HideInDropDown = false;
        public bool AllowActionPlanCMMAlertEmail = false; //FID: 7388 - 6.25.21
        public int AllowActionPlanCMMAlertEmailRequestID = 0;  //FID: 7389 - 6.25.21
        public bool AllowQuickViewOption = false; //9.24.25 FID: 10205
        public bool ShowAscribeOptions = false; //2.8.26
        public bool ShowRawDataOptions = false; //2.8.26
        public bool ShowScreenOptions = false; //2.8.26
       //dion_delete public bool ShowSongCategoryOptions = false; //2.8.26
        public bool ShowSurveyOptions = false; //2.8.26
        public bool ShowMusicLabOptions = false;//2.8.26
        public bool ShowVendorOptions = false;//2.8.26
        public bool ShowVerbatimOptions = false;//2.8.26
        public bool ShowDataProcessingOptions = false;//2.8.26
        public bool ShowProjectManagerOptions = false;//2.8.26
        public bool ShowLeadAnalystOptions = false;//2.8.26
        public bool ShowOnlineInFieldDateOptions = false;
        public bool ShowAccountingOptions = false;
        public bool ShowStealthOptions = false;
        public bool ShowConversionsOptions = false;
        public bool ShowClientSideOptions = false;
        public bool ShowEmailAlertOptions = false;
        public bool ShowScreenChangeLogOptions = false;
        public bool ShowQuickViewOptions = false;
        public bool ShowQuintileColoringOptions = false;
        public bool ShowTestReportOptions = false; //2.16.26

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public ProjectType()
        {

        }
        public ProjectType(int projectTypeID)
        {
            Load(projectTypeID);
        }
        #endregion

        #region
        private void Load(int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ProjectType_Process";
                data.AddParam("@Type", "projecttype-information");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "ProjectType.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ProjectType.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("ProjectTypeID", projectTypeID);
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
                this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", "ProjectType.LoadData"));
                this.ProjectTypeName = DatabaseConnect.DataRowField(row, "ProjectTypeName", "ProjectType.LoadData");
                this.EmailRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailRequestID", "ProjectType.LoadData"));
                this.CalendarOfDeliverableProjectType = DatabaseConnect.DataRowField(row, "CalendarOfDeliverableProjectType", "ProjectType.LoadData");
                this.AllowActionPlans = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowActionPlans", "ProjectType.LoadData"));
                this.AllowActionPlansAlertEmails = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowActionPlansAlertEmails", "ProjectType.LoadData"));


                this.HideInWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkFlow", "ProjectType.LoadData"));
                this.IgnoreInFieldAlertEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreInFieldAlertEmail", "ProjectType.LoadData"));
                this.ShowOnResearchPlanner = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnResearchPlanner", "ProjectType.LoadData"));
                this.ResearchMashupProjectLabel = DatabaseConnect.DataRowField(row, "ResearchMashupProjectLabel", "ProjectType.LoadData");
                this.HideInDropDown = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInDropDown", "ProjectType.LoadData"));
                this.AllowActionPlanCMMAlertEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowActionPlanCMMAlertEmail", "ProjectType.LoadData"));
                this.AllowActionPlanCMMAlertEmailRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AllowActionPlanCMMAlertEmailRequestID", "ProjectType.LoadData"));
                this.AllowQuickViewOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowQuickViewOption", "ProjectType.LoadData"));
                this.ShowAscribeOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAscribeOptions", "ProjectType.LoadData"));
                this.ShowRawDataOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowRawDataOptions", "ProjectType.LoadData"));
                this.ShowScreenOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowScreenOptions", "ProjectType.LoadData"));
                //dion_delete this.ShowSongCategoryOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSongCategoryOptions", "ProjectType.LoadData"));
                this.ShowSurveyOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSurveyOptions", "ProjectType.LoadData"));
                this.ShowMusicLabOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMusicLabOptions", "ProjectType.LoadData"));
                this.ShowVerbatimOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowVerbatimOptions", "ProjectType.LoadData"));
                this.ShowDataProcessingOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowDataProcessingOptions", "ProjectType.LoadData"));
                this.ShowVendorOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowVendorOptions", "ProjectType.LoadData"));
                this.ShowProjectManagerOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowProjectManagerOptions", "ProjectType.LoadData"));
                this.ShowLeadAnalystOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowLeadAnalystOptions", "ProjectType.LoadData"));
                this.ShowOnlineInFieldDateOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnlineInFieldDateOptions", "ProjectType.LoadData"));
                this.ShowAccountingOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAccountingOptions", "ProjectType.LoadData"));
                this.ShowStealthOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowStealthOptions", "ProjectType.LoadData"));
                this.ShowConversionsOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowConversionsOptions", "ProjectType.LoadData"));
                this.ShowClientSideOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowClientSideOptions", "ProjectType.LoadData"));
                this.ShowEmailAlertOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowEmailAlertOptions", "ProjectType.LoadData"));
                this.ShowScreenChangeLogOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowScreenChangeLogOptions", "ProjectType.LoadData"));
                this.ShowQuickViewOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowQuickViewOptions", "ProjectType.LoadData"));
                this.ShowQuintileColoringOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowQuintileColoringOptions", "ProjectType.LoadData"));
                this.ShowTestReportOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTestReportOptions", "ProjectType.LoadData"));



            }
            catch (Exception ex)
            {
                Log log = new Log("ProjectType.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.ProjectType(this.ProjectTypeID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.ProjectType(this.ProjectTypeID, this.ProjectTypeName, true, newPage);
            }
        }

        public static CMM.ProjectType Find(ProjectType[] projectTypeList, int projectTypeID)
        {
            CMM.ProjectType projectType = new ProjectType();
            projectType.ProjectTypeName = "N/A";

            for (int counter = 0; counter < projectTypeList.Length; counter++)
            {
                CMM.ProjectType checkProjectType = projectTypeList[counter];
                if (checkProjectType.ProjectTypeID == projectTypeID)
                {
                    return checkProjectType;
                }
            }

            return projectType;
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
                fieldID = AdminField.GetFieldID(CMM.ProjectType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ProjectTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static ProjectType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ProjectType[] projectTypeList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ProjectType_Process";
                data.AddParam("@Type", "projecttype-list");
                dt = data.GetData(true, "ProjectType.List");
                projectTypeList = new ProjectType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectTypeList[counter] = new ProjectType();
                    projectTypeList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ProjectType.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return projectTypeList;
        }
        public static ProjectType[] ActionPlanList()
        {
            ProjectType[] theList = List();
            theList = Array.FindAll(theList, x => x.AllowActionPlans == true);
            return theList;
        }
        public static DropDownData[] DropDownList(string headerRow = "")
        {


            ProjectType[] theList = ProjectType.List();
            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";

            if (string.IsNullOrEmpty(headerRow))
            {
                dropDownList[rowCounter].DropDownDescription = "-- Choose One --";
            }
            else
            {
                dropDownList[rowCounter].DropDownDescription = headerRow;
            }


            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].ProjectTypeID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].ProjectTypeName;
            }

            return dropDownList;

        }

        public static DropDownData[] DropDownList(ProjectType[] projectTypeList)
        {

            DropDownData[] dropDownList = new CMM.DropDownData[projectTypeList.Length];




            for (int counter = 0; counter < projectTypeList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = projectTypeList[counter].ProjectTypeID.ToString();
                dropDownList[counter].DropDownDescription = projectTypeList[counter].ProjectTypeName;
            }

            return dropDownList;

        }

        public static string Add(string projectTypeName = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            int projectTypeID = 0;
            if (string.IsNullOrEmpty(projectTypeName))
            {
                projectTypeName = Functions.FormData("ProjectTypeName");

            }
            if (string.IsNullOrEmpty(projectTypeName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Project Type");
            }

            try
            {

                data.StoredProcedure = "ProjectType_Process";
                data.AddParam("@Type", "projecttype-add");
                data.AddParam("@ProjectTypeName", projectTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                projectTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (projectTypeID > 0)
            {
                return CMM.JSON.jsonWrite(true, projectTypeID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Project Type");
            }

        }

        public static string GetProjectTypeName(int projectTypeID)
        {
            CMM.ProjectType projectType = new ProjectType(projectTypeID);
            return projectType.ProjectTypeName;
        }
        public static string GetMashupProjectTypeName(int projectTypeID)
        {
            CMM.ProjectType projectType = new ProjectType(projectTypeID);

            if (string.IsNullOrEmpty(projectType.ResearchMashupProjectLabel))
            {
                return projectType.ProjectTypeName;
            }
            else
            {
                return projectType.ResearchMashupProjectLabel;
            }
        }
        public string GetFieldValue(string fieldName)
        {
            string fieldValue = "";

            try
            {
                if (!string.IsNullOrWhiteSpace(fieldName))
                {
                    FieldInfo field = typeof(ProjectType).GetField(fieldName);
                    if (field != null)
                    {
                        fieldValue = Functions.cmm_cstr(field.GetValue(this));

                    }
                }


            }
            finally
            { }

            return Functions.cmm_cstr(fieldValue);


        }

        public static string Hide(int projectTypeID = 0)
        {
            if (projectTypeID == 0)
            {
                projectTypeID = CMM.Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
            }
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ProjectType_Process";
                data.AddParam("@Type", "projecttype-hide");
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "There was a problem Hiding Project Type");


        }
        #endregion

    }//ProjectType


}
