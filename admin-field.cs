using System;
using System.Data;
using System.Reflection;
using System.Web.Services.Description;
namespace CMM
{
    public class AdminField
    {
        //for updating
        /************************************************************************************************/
        public const int MasterTableID = 18;
        /************************************************************************************************/

        /************************************************************************************************/
        //database fields
        /************************************************************************************************/
        #region
        public int TableID = 0;
        public int FieldID = 0;
        public string FieldName = "";
        public string FieldLabel = "";
        public string ToolTipText = "";
        public int FieldTypeID = 0;
        public bool DatabaseField = false;
        public bool RequiredField = false;
        public string EditBoxText = "";
        public int MinValue = 0;
        public int MaxValue = 0;
        public int NumDecimals = 0;
        public string CustomListName = "";
        public bool AllowEdit = false;
        public int ColumnSpan = 1;
        public int MaxCharacters = 0;
        public int DropDownListID = 0;
        public bool TrackChanges = false;
        public string ProjectType = "0";
        public bool AllowAlert = false;
        public bool PopUpEdit = false;
        public bool AllowCustomReport = false;
        public bool AllowCustomReportFilter = false;
       //dion_delete - 2.15.26 public bool AllowCustomSalesOrder = false;
        public int NumColumnSpan = 1;
        public int RelationshipFieldID = 0;
        public bool AdminOverride = false; //1.16.25
        public string DateAdded = "";
        public string AddedBy = "";

        //-----------Non-DB
        public bool FilterRecord = false;

        //for rendering
        public AdminTable AdminTable = null;
        public string FieldValue = "";


        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        /************************************************************************************************/
        //Initializer/Loaders
        /************************************************************************************************/
        #region
        public AdminField() { }
        public AdminField(int fieldID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefield-information");
                data.AddParam("@FieldID", fieldID);
                dt = data.GetData(true, "Alerts.AlertField()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "Alerts.AlertField()");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Alerts.AlertField()", Functions.WebsiteRootLocation());
                log.AddNote("FieldID", fieldID);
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
        public AdminField(int tableID, string fieldName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefield-information-by-fieldname");
                data.AddParam("@TableID", tableID);
                data.AddParam("@FieldName", fieldName);
                dt = data.GetData(true, "Alerts.AlertField()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "Alerts.AlertField()");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Alerts.AlertField()", Functions.WebsiteRootLocation());
                log.AddNote("FieldName", fieldName);
                log.AddNote("TableID", tableID);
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
                this.TableID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TableID", function));
                this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                this.FieldName = DatabaseConnect.DataRowField(row, "FieldName", function);
                this.FieldLabel = DatabaseConnect.DataRowField(row, "FieldLabel", function);
                this.FieldTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldTypeID", function));
                this.ToolTipText = DatabaseConnect.DataRowField(row, "ToolTipText", function);
                this.EditBoxText = DatabaseConnect.DataRowField(row, "EditBoxText", function);
                this.DatabaseField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DatabaseField", function));
                this.RequiredField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RequiredField", function));
                this.MinValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinValue", function));
                this.MaxValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxValue", function));
                this.NumDecimals = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumDecimals", function));
                this.CustomListName = DatabaseConnect.DataRowField(row, "CustomListName", function);
                this.AllowEdit = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowEdit", function));
                this.ColumnSpan = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColumnSpan", function));
                this.MaxCharacters = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxCharacters", function));
                this.DropDownListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DropDownListID", function));
                this.TrackChanges = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackChanges", function));
                this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectType", function);
                this.AllowAlert = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowAlert", function));
                this.PopUpEdit = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PopUpEdit", function));
                this.AllowCustomReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowCustomReport", function));
                this.AllowCustomReportFilter = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowCustomReportFilter", function));
                this.NumColumnSpan = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumColumnSpan", function));
                this.RelationshipFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RelationshipFieldID", function));
                this.AdminOverride = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AdminOverride", function));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);


            }

            catch (Exception ex)
            {
                Log log = new Log("Alerts.AlertField.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion

        /************************************************************************************************/
        //Add/Update/Remove
        /************************************************************************************************/
        #region
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.FieldName))
            {
                return;
            }

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefield-add");
                data.AddParam("@TableID", this.TableID);
                data.AddParam("@FieldName", this.FieldName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.FieldID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("AdminField.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }


        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CMM.AdminField.MasterTableID, fieldName, this.FieldID, fieldValue);
        }
        public static void Update(int fieldID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminField field = new AdminField(fieldID);
            field.Update(fieldName, fieldValue, trackChanges);
        }
        public string Get(string fieldName)
        {
            return AdminField.Get(this.FieldID, fieldName);
        }
        public static string Get(int fieldID, string fieldName)
        {
            AdminField temp = new AdminField();

            return CMM.Data.GetData(CMM.AdminField.MasterTableID, fieldName, fieldID);
        }
        public static string Remove(int fieldID)
        {
            DatabaseConnect data = new DatabaseConnect();

            AdminField field = new AdminField(fieldID);
            field.Update("DateRemoved", "getdate()");
            field.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        #endregion

        /************************************************************************************************/
        //?? - dionx
        /************************************************************************************************/
        #region
        public static string AddUpdateProcess()
        {
            //used on intranet: api.aspx

            int fieldID = Functions.cmm_cint(Functions.FormData("FieldID"));
            int tableID = Functions.cmm_cint(Functions.FormData("TableID"));

            string projectType = Functions.FormData("ProjectType");
            if (string.IsNullOrEmpty(projectType))
            {
                projectType = "0"; //all
            }
            CMM.AdminField addUpdateField = new AdminField();

            if (fieldID == 0)
            {
                addUpdateField.TableID = tableID;
                addUpdateField.FieldName = CMM.Functions.FormData("FieldName");
                addUpdateField.Add();
            }
            else
            {
                addUpdateField = new CMM.AdminField(fieldID);
            }


            if (addUpdateField.FieldID > 0)
            {

                addUpdateField.Update("TableID", Functions.cmm_cint(Functions.FormData("TableID")), true);
                addUpdateField.Update("FieldTypeID", Functions.cmm_cint(Functions.FormData("FieldTypeID")), true);
                addUpdateField.Update("FieldName", Functions.FormData("FieldName"), true);


                return JSON.jsonWrite(true, "success");
            }
            else
            {
                return JSON.jsonWrite(false, "there was a problem");
            }
        }
       
        
        public DropDownData[] GetDropDownData()
        {

            //used on intranet: update-data.aspx
            DropDownData[] dropDownList = new DropDownData[0];
            switch (this.CustomListName)
            {

                case "SurveyQuestionType":
                    dropDownList = SurveyQuestionType.DropDownList("-- Choose One --");
                    break;
                case "TimeZone":
                    dropDownList = TimeZone.DropDownList();
                    break;

                default:
                    break;
            }

            return dropDownList;
        }

        #endregion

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
                fieldID = AdminField.GetFieldID(CMM.AdminField.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.FieldID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /************************************************************************************************/
        //List/Dropdown/Find
        /************************************************************************************************/
        #region
        public static AdminField[] ListComplete()
        {
            string localFunction = "AdminField.ListComplete()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminField[] theList = new AdminField[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefield-list-all");
                dt = data.GetData(true, localFunction);
                theList = new AdminField[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminField();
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
                data.Dispose();
            }

            return theList;
        }
        public static DropDownData[] DropDown(AdminField[] fieldList)
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            dropDownList = new DropDownData[fieldList.Length];
            recordCounter = 0;

            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = fieldList[counter].FieldID.ToString();
                dropDownList[recordCounter].DropDownDescription = fieldList[counter].FieldLabel;
                recordCounter++;
            }

            return dropDownList;

        }
       
        public static AdminField Find(AdminField[] fieldList, int fieldID)
        {

            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                CMM.AdminField adminField = fieldList[counter];
                if (adminField.FieldID == fieldID)
                {
                    return adminField;
                }
            }

            CMM.AdminField noAdminField = new AdminField();
            return noAdminField;
        }
        public static AdminField[] List(int tableID)
        {
            string localFunction = "AdminField.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminField[] theList = new AdminField[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "[AdminTable_Process]";
                data.AddParam("@Type", "admin-tablefield-list");
                data.AddParam("@TableID", tableID);
                dt = data.GetData(true, localFunction);
                theList = new AdminField[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminField();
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
                data.Dispose();
            }

            return theList;
        }
        
        public static AdminField[] ListFilterAlertOnly(AdminField[] fieldList)
        {
            //used on intranet for setting up user alerts: user-alert-add-fields.aspx
            fieldList = Array.FindAll(fieldList, x => x.AllowAlert == true);
            return fieldList;

        }
        public static AdminField[] ListFilterReportOnly(AdminField[] fieldList)
        {
            //used on intranet: custom-report-field-add-search.aspx
            fieldList = Array.FindAll(fieldList, x => x.AllowCustomReport == true);
            return fieldList;

        }
        public static AdminField[] ListFilterSalesOrderOnly(AdminField[] fieldList)
        {
            //used on intranet: custom-salesorder-field-add-search.aspx
            //dion_delete fieldList = Array.FindAll(fieldList, x => x.AllowCustomSalesOrder == true);
            return fieldList;

        }
        public static AdminField[] Search(string searchText)
        {
            //used on intrant
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminField[] fieldList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefield-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "AdminField.Search");
                fieldList = new AdminField[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    fieldList[counter] = new AdminField();
                    fieldList[counter].LoadRecord(row, "AdmingField.Search");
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

            return fieldList;

        }
        #endregion

        /************************************************************************************************/
        //Saving/Updateing/Getting Field Data
        /************************************************************************************************/
        #region
        public static string GetFieldData(int recordUniqueID, int fieldID, bool formatData = true)
        {
            //also used from intranet API
            AdminField adminField = new AdminField(fieldID);
            AdminTable adminTable = new AdminTable(adminField.TableID);
            string fieldValue = adminTable.GetData(recordUniqueID, adminField.FieldName);

            if (formatData)
            {
                fieldValue = adminField.FormatData(fieldValue, recordUniqueID);
                return fieldValue;
            }
            else
            {
                return fieldValue;
            }

        }
        public static string SaveFieldData(int uniqueID, int fieldID, string fieldValue)
        {
            //used in intranet API to update changes
            string returnResponse = "";
            AdminField field = new AdminField(fieldID);
            AdminTable table = new AdminTable(field.TableID);

            if (string.IsNullOrEmpty(fieldValue) && (field.RequiredField))
            {
                returnResponse = JSON.jsonWrite(false, "This field is required, please enter a value");
                return returnResponse;
            }

            //check if the data is valid
            returnResponse = ValidateFieldData(field, fieldValue);
            JSONMessage validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(returnResponse);
            if (!validData.success)
            {
                return returnResponse;
            }

            //if we want specific changes to field types
            switch (field.FieldTypeID)
            {
                case AdminFieldType.FIELD_TYPE_EMAIL:
                    fieldValue = Functions.cmm_cstr(fieldValue);
                    fieldValue = Functions.cmm_replace(fieldValue, " ", "");
                    fieldValue = Functions.LowerCase(fieldValue);
                    break;
                case AdminFieldType.FIELD_TIME_STAMP:
                    //let's see if we want to blank it out
                    bool blankOutData = Functions.FormDataBool("BlankOutValue");
                    if (blankOutData)
                    {
                        fieldValue = "";
                    }
                    break;
            }

            switch (field.FieldID)
            {
                case 994:   //personnel - networklogin
                    //get rid of spaces
                    fieldValue = Functions.cmm_cstr(fieldValue);
                    fieldValue = Functions.cmm_replace(fieldValue, " ", "");
                    fieldValue = Functions.LowerCase(fieldValue);
                    fieldValue = Functions.cmm_replace(fieldValue, "usa\\", "");
                    fieldValue = Functions.cmm_replace(fieldValue, "usa//", "");
                    if (!string.IsNullOrEmpty(fieldValue))
                    {
                        fieldValue = "usa\\" + fieldValue;
                    }

                    break;
            }

            //passed validation
            switch (field.TableID)
            {

                case Personnel.MasterTableID:
                    Personnel.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case Station.MasterTableID:
                    Station.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case Market.MasterTableID: //Market
                    Market.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case Owner.MasterTableID:
                    Owner.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case Format.MasterTableID: //Format
                    Format.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                case SalesOrder.MasterTableID:
                    SalesOrder.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case SurveyQuestion.MasterTableID: //
                    SurveyQuestion.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                case Project.MasterTableID: //
                    Project.Update(uniqueID, field.FieldName, fieldValue);
                    break;
                case UserSurvey.MasterTableID:
                    UserSurvey.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                case AdminColor.MasterTableID:
                    AdminColor.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                case CMM.StationReviewCategorySetup.MasterTableID:
                    StationReviewCategorySetup.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                case CMM.StationReviewGroupSetup.MasterTableID:
                    StationReviewGroupSetup.Update(uniqueID, field.FieldName, fieldValue, true);
                    break;
                default:
                    CMM.Data.UpdateField(field.TableID, field.FieldName, uniqueID, fieldValue);

                    break;
            }

            if (string.IsNullOrEmpty(returnResponse))
            {
                returnResponse = JSON.jsonWrite(false, "There was a problem");
            }

            return returnResponse;
        }
        public static string UpdateGlobals(string fieldData)
        {
            //used for the Documents folder
            if (Functions.cmm_stringExists(fieldData, "[DOCUMENT]"))
            {
                fieldData = CMM.Links.DocumentLink(fieldData);
            }

            return fieldData;
        }
        public static int GetFieldID(int masterTableID, string fieldName, AdminField[] adminFieldList)
        {
            //*************************************************************************************
            //this is called from each individual class (like Project, SalesOrder) and is used
            //if a FieldName (string) is passed in instead of FieldID
            //1.20.26
            //*************************************************************************************

            int fieldID = 0;
            fieldName = Functions.UpperCase(fieldName);
            AdminField[] filteredAdminFieldList = Array.FindAll(adminFieldList, x => x.TableID == masterTableID);

            for (int counter = 0; counter < filteredAdminFieldList.Length; counter++)
            {
                CMM.AdminField adminField = filteredAdminFieldList[counter];
                if (Functions.UpperCase(adminField.FieldName) == fieldName)
                {
                    fieldID = adminField.FieldID;
                    break;
                }
            }

            return fieldID;
        }
        public static string GetFieldValue(object recordObject, string fieldName)
        {
            //*************************************************************************************
            //this brings in a class individual class (like Project, SalesOrder) and the name of
            //field (string) and gets the value using the System.Reflection concept
            //1.20.26
            //*************************************************************************************

            string fieldValue = "";

            try
            {
                if (!string.IsNullOrWhiteSpace(fieldName))
                {
                    System.Reflection.FieldInfo field = recordObject.GetType().GetField(fieldName);
                    if (field != null)
                    {
                        fieldValue = Functions.cmm_cstr(field.GetValue(recordObject));
                    }
                    else
                    {
                        fieldValue = "DION ERROR: " + fieldName;
                    }
                }
            }
            catch
            {
                fieldValue = "DION ERROR: " + fieldName;
            }
            finally
            { }

            return Functions.cmm_cstr(fieldValue);


        }
        #endregion

        /************************************************************************************************/
        /* Rendering Options - For Intranet Updating
        /************************************************************************************************/
        #region
        public static string GetRenderFieldValue(int recordUniqueID, int fieldID, string note = "", bool allowEdit = true, bool justText = false, bool hideLabel = false, Alerts.AlertUserSetting[] alertUserSetting = null, int website = CMM.AdminWebsite.WEBSITE_INTRANET)
        {
            //this currently called from the intranet and is slow need of change
            //to the newest version 1.20.26

            AdminField field = new AdminField(fieldID);
            AdminTable table = new AdminTable(field.TableID);

            string fieldValue = table.GetData(recordUniqueID, field.FieldName);

            field.AdminTable = table;
            field.FieldValue = fieldValue;
            //
            string returnRender = field.GetRenderFieldValueDION(recordUniqueID, allowEdit, justText, hideLabel, alertUserSetting);

            return returnRender;
        }

        public static string GetRenderFieldValueDION(object recordObject, CMM.FieldDataRendering fieldDataRendering, int recordUniqueID, int fieldID, string note = "", bool allowEdit = true, bool justText = false, bool hideLabel = false, Alerts.AlertUserSetting[] alertUserSetting = null, int website = CMM.AdminWebsite.WEBSITE_INTRANET)
        {
            AdminField adminField = AdminField.Find(fieldDataRendering.AdminFieldList, fieldID);
            AdminTable adminTable = AdminTable.Find(fieldDataRendering.AdminTableList, adminField.TableID);

            string fieldValue = GetFieldValue(recordObject, adminField.FieldName);

            adminField.AdminTable = adminTable;
            adminField.FieldValue = fieldValue;


            string returnRender = adminField.GetRenderFieldValueDION(recordUniqueID, allowEdit, justText, hideLabel, alertUserSetting);

            return returnRender;
        }
        public string GetRenderFieldValueDION(int recordUniqueID, bool allowEdit = true, bool justText = false, bool hideLabel = false, Alerts.AlertUserSetting[] alertUserSetting = null)
        {
            //currently this is 
            string returnRender = "";
            bool hasAlert = false;
            string editProcessType = "prompt";
            int userID = 0;
            CMM.AdminTable adminTable = this.AdminTable;
            bool showFieldOptions = true;

            int webServerID = Functions.GetWebsiteID();
            switch (webServerID)
            {
                case AdminWebsite.WEBSITE_CONNECT:
                    showFieldOptions = false;
                    userID = Functions.ConnectUserID(false);
                    break;
                case AdminWebsite.WEBSITE_INTRANET:
                    userID = Functions.IntranetUserID();

                    break;
                default:
                    userID = 0;
                    break;
            }

            string fieldData = this.FormatData(this.FieldValue, recordUniqueID, justText);

            if (this.PopUpEdit)
            {
                editProcessType = "popup";
            }

            if (justText)
            {
                return fieldData;
            }
            else
            {
                if ((!this.AllowEdit) || (!allowEdit))
                {
                    if (showFieldOptions)
                    {
                        returnRender += "<span class=\"label_header non-edit\" onMouseOut=\"showFieldOptions(" + this.FieldID + ", 'hide');\" onMouseOver=\"showFieldOptions(" + this.FieldID + ", 'show');\">" + this.FieldLabel + "</span>: <span id =\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span></span>";
                    }
                    else
                    {
                        returnRender += "<span class=\"label_header non-edit\">" + this.FieldLabel + "</span>: <span id =\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span></span>";
                    }
                    return returnRender;
                }

                //otherwise, bulid the edit box
                #region
                if ((this.AllowAlert) && (adminTable.AllowAlerts))
                {
                    if (alertUserSetting == null)
                    {
                        alertUserSetting = Alerts.AlertUserSetting.ListByUser(userID);
                    }
                    CMM.Alerts.AlertUserSetting[] filteredAlertUserSetting = Array.FindAll(alertUserSetting, x => x.FieldID == this.FieldID);
                    filteredAlertUserSetting = Array.FindAll(filteredAlertUserSetting, x => x.AlertTypeID == 5); //field changes

                    for (int checkCounter = 0; checkCounter < filteredAlertUserSetting.Length; checkCounter++)
                    {
                        CMM.Alerts.AlertUserSetting tempSetting = filteredAlertUserSetting[checkCounter];

                        switch (tempSetting.ProjectTypeID)
                        {
                            case 0: //all
                                hasAlert = true;
                                break;
                            case 1://specific project
                                if (tempSetting.UniqueID == recordUniqueID)
                                {
                                    hasAlert = true;
                                }
                                break;
                            default: //
                                switch (this.TableID)
                                {
                                    case 1: //project
                                        Project project = new Project(recordUniqueID);
                                        SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                                        if (salesOrder.ProjectTypeID == tempSetting.ProjectTypeID)
                                        {
                                            hasAlert = true;
                                            break;
                                        }
                                        break;
                                    case 16: //salesorder
                                        SalesOrder salesOrder2 = new SalesOrder(recordUniqueID);
                                        if (salesOrder2.ProjectTypeID == tempSetting.ProjectTypeID)
                                        {
                                            hasAlert = true;
                                            break;
                                        }
                                        break;
                                    case 9: //station
                                    case 7: //oiwn er
                                    case 5: //Market
                                    case 8: //personnel
                                        break;

                                }
                                break;
                        }


                    }


                    if (hasAlert)
                    {
                        if (showFieldOptions)
                        {
                            returnRender += "<span class=\"label_header field-alert\" onMouseOut=\"showFieldOptions(" + this.FieldID + ", 'hide');\" onMouseOver=\"showFieldOptions(" + this.FieldID + ", 'show');\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                        }
                        else
                        {
                            returnRender += "<span class=\"label_header field-alert\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                        }
                    }
                    else
                    {
                        if (showFieldOptions)
                        {
                            returnRender += "<span class=\"label_header edit\" onMouseOut=\"showFieldOptions(" + this.FieldID + ", 'hide');\" onMouseOver=\"showFieldOptions(" + this.FieldID + ", 'show');\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                        }
                        else
                        {
                            returnRender += "<span class=\"label_header edit\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                        }
                    }
                }
                else
                {
                    if (showFieldOptions)
                    {
                        returnRender += "<span class=\"label_header edit\" onMouseOut=\"showFieldOptions(" + this.FieldID + ", 'hide');\" onMouseOver=\"showFieldOptions(" + this.FieldID + ", 'show');\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                    }
                    else
                    {
                        returnRender += "<span class=\"label_header edit\" onclick=\"editFieldData('" + editProcessType + "'," + this.FieldID + "," + recordUniqueID + ");\">";
                    }
                }

                returnRender += this.FieldLabel + "<span id=\"field_" + this.FieldID + "_options\" style=\"display: none;\"><sup>";

                //only me gets the option to update

                if (userID == Globals.USER_ADMIN)
                {
                    returnRender += "&nbsp;&nbsp;&nbsp;<span class=\"bi bi-flower1 pointer\" onClick=\"adminFieldUpdate(event," + this.FieldID + ", " + recordUniqueID + ")\";></span>";
                }
            
                

                //heart/favorite alert
                if ((this.AllowAlert) && (!hasAlert) && (adminTable.AllowAlerts))
                {
                    returnRender += "&nbsp;&nbsp;&nbsp;<span class=\"bi bi-heart-fill pointer\" onClick=\"personnelMyAlertAdd(event, 'prompt'," + this.FieldID + ", " + recordUniqueID + "," + Globals.ALERT_TYPE_FIELD_CHANGE + ")\";></span>";
                }

                if (this.TrackChanges)
                {
                    returnRender += "&nbsp;&nbsp;<span class=\"bi bi-clock-history pointer\" onClick=\"changeLog(event, 'show'," + this.FieldID + ", " + recordUniqueID + ");\"></span>";
                }

                returnRender += "</sup></span>: </span>";
                fieldData = UpdateGlobals(fieldData);

                switch (this.FieldTypeID)
                {

                    case AdminFieldType.FIELD_TYPE_TEXT_RTF:
                        if (!string.IsNullOrEmpty(fieldData))
                        {
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\"><div class=\"text-edit-box\">" + fieldData + "</div></span>";
                        }
                        else
                        {
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span>";
                        }
                        break;
                    case AdminFieldType.FIELD_TYPE_KNOWLEDGE_BASE_RTF:
                        if (!string.IsNullOrEmpty(fieldData))
                        {
                            fieldData = CMM.KnowledgeBaseImage.EmbedImage(fieldData);
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\"><div class=\"text-edit-box\">" + fieldData + "</div></span>";
                        }
                        else
                        {
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span>";
                        }
                        break;
                    case AdminFieldType.FIELD_TYPE_TEXT_MULTI_LINE:
                        fieldData = CMM.Functions.cmm_text(fieldData);
                        if (!string.IsNullOrEmpty(fieldData))
                        {
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\"><div class=\"text-edit-box\">" + fieldData + "</div></span>";
                        }
                        else
                        {
                            returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span>";
                        }
                        break;
                    default:
                        returnRender += "<span id=\"field" + this.FieldID + "_" + recordUniqueID + "_value\">" + fieldData + "</span>";
                        break;

                }

                returnRender += "<div id=\"field" + this.FieldID + "_" + recordUniqueID + "_edit\" style=\"display: none;\"></div>";
                returnRender += "<div id=\"field" + this.FieldID + "_" + recordUniqueID + "_history\" style=\"display: none;\"></div>";
                #endregion
            
            }

            return returnRender;
        }
        public string FormatData(string fieldData, int recordUniqueID, bool justText = false)
        {
            //**************************************************************************
            //This takes the field and based on the field type, makes the display of 
            //of the information.
            //Example Market, would take the market ID and get the Market name and link
            //Updated. 1.20.26
            //**************************************************************************


            //**************************************************************************
            //Based On Field Type
            //**************************************************************************
            switch (this.FieldTypeID)
            {
                case AdminFieldType.FIELD_TYPE_DATE_TIME_DATE_ONLY:
                    return Functions.cmm_date(fieldData);
                case AdminFieldType.FIELD_TYPE_DATE_TIME_TME_ONLY:
                    return Functions.cmm_time(fieldData);
                case AdminFieldType.FIELD_TYPE_DATE_TIME_BOTH:
                    return Functions.cmm_cstr(Functions.cmm_cstr(fieldData));
                case AdminFieldType.FIELD_TIME_STAMP:
                    return Functions.cmm_cstr(Functions.cmm_cstr(fieldData));
                case AdminFieldType.FIELD_TYPE_YES_NO:
                    return Functions.CBoolToText(fieldData);
                case AdminFieldType.FIELD_TYPE_USER_TIME_STAMP:
                    return Functions.CBoolToText(fieldData);
                case AdminFieldType.FIELD_TYPE_PASSWORD:
                    return "*****";
                case AdminFieldType.FIELD_TYPE_TEXT_MULTI_LINE:
                    return Functions.cmm_text(fieldData);
                case AdminFieldType.FIELD_TYPE_TEXT_RTF:
                    return Functions.cmm_text(fieldData);
                case AdminFieldType.FIELD_TYPE_KNOWLEDGE_BASE_RTF:
                    return  Functions.cmm_text(fieldData);
                case AdminFieldType.FIELD_TYPE_PHONE:
                    return Functions.cmm_phone(fieldData);
                case AdminFieldType.FIELD_TYPE_MARKET:
                    int marketID = Functions.cmm_cint(fieldData);
                    Market market = new Market(marketID);
                    return market.Link();
                case AdminFieldType.FIELD_TYPE_STATION_MEDIABASE:
                    int mediabaseStationID = Functions.cmm_cint(fieldData);
                    Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(mediabaseStationID);
                    return mediabaseStation.Link();
                case AdminFieldType.FIELD_SEX:
                    int sexID = Functions.cmm_cint(fieldData);
                    return Functions.cmm_sex(sexID);
                case AdminFieldType.FIELD_FIELDTYPE:
                    int fieldTypeID = Functions.cmm_cint(fieldData);
                    AdminFieldType adminFieldType = new AdminFieldType(fieldTypeID);
                    return adminFieldType.FieldType;
                case AdminFieldType.FIELD_PROJECT:
                    int projectID = Functions.cmm_cint(fieldData);
                    Project project = new Project(projectID);
                    return project.ProjectNameFull;
                case AdminFieldType.FIELD_SALESORDER:
                    int salesOrderID = Functions.cmm_cint(fieldData);
                    SalesOrder salesOrder = new CMM.SalesOrder(salesOrderID);
                    return salesOrder.Link();
                case AdminFieldType.FIELD_DATATABLE_TYPE:
                    int dataTableTypeID = Functions.cmm_cint(fieldData);
                    DataTableType dataTableType = new CMM.DataTableType(dataTableTypeID);
                    return dataTableType.DataTableTypeName;
                case AdminFieldType.FIELD_TYPE_PRIORITY_LEVEL:
                    int priorityLevelID = Functions.cmm_cint(fieldData);
                    PriorityLevel priorityLevel = new CMM.PriorityLevel(priorityLevelID);
                    return priorityLevel.PriorityLevelName;
                case AdminFieldType.FIELD_TYPE_DATA_TYPE:
                    int adminDataTypeID = Functions.cmm_cint(fieldData);
                    AdminDataType adminDataType = new CMM.AdminDataType(adminDataTypeID);
                    return adminDataType.AdminDataTypeName;
                case AdminFieldType.FIELD_TYPE_TABLE:
                    int tableID = Functions.cmm_cint(fieldData);
                    AdminTable adminTable = new CMM.AdminTable(tableID);
                    return adminTable.TableName;
                case AdminFieldType.FIELD_RACE:
                    int raceID = Functions.cmm_cint(fieldData);
                    return Functions.cmm_race(raceID);
                case AdminFieldType.FIELD_SURVEY_DISPOSTION_CODE:
                case AdminFieldType.FIELD_USER_DISPOSTION_CODE:
                    string dispCode = CMM.Functions.cmm_cstr(fieldData);
                    Disposition disp = new Disposition(dispCode);
                    return disp.DispositionCode + ": " + disp.Description;
                case AdminFieldType.FIELD_SURVEYPANEL:
                    int surveyPanelID = Functions.cmm_cint(fieldData);
                    SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
                    return surveyPanel.Link();
                case AdminFieldType.FIELD_SCREEN_GROUP:
                    int screenGroupID = Functions.cmm_cint(fieldData);
                    ScreenNames.Groups screenNameGroup = new ScreenNames.Groups(screenGroupID);

                    return CMM.Functions.cmm_defaultValue(screenNameGroup.ScreenNameGroupName, "N/A");
                case AdminFieldType.FIELD_SURVEYQUESTION_BLOCK:
                case AdminFieldType.FIELD_SURVEYQUESTION_RESPONSELIST:
                case AdminFieldType.FIELD_SURVEYQUESTION_VALIDLANDING:
                case AdminFieldType.FIELD_SURVEYQUESTION_SESSIONS:
                case AdminFieldType.FIELD_SURVEYQUESTION_HEADER:
                    int surveyQuestionBlockID = Functions.cmm_cint(fieldData);
                    SurveyQuestion surveyQuestionBlock = new SurveyQuestion(surveyQuestionBlockID);
                    if (surveyQuestionBlock.SurveyQuestionID == 0)
                    {
                        return "N/A";
                    }
                    return surveyQuestionBlock.StoreQuestion;
                case AdminFieldType.FIELD_EMAIL_TEMPLATE:
                    int emailTemplateID = Functions.cmm_cint(fieldData);
                    EmailTemplate emailTemplate = new EmailTemplate(emailTemplateID);
                    return emailTemplate.Description;
                case AdminFieldType.FIELD_EMAIL_VERBIAGE:
                    int emailTemplateVerbiageID = Functions.cmm_cint(fieldData);
                    EmailTemplateVerbiage emailTemplateVerbiage = new EmailTemplateVerbiage(emailTemplateVerbiageID);
                    return emailTemplateVerbiage.Description;
                case AdminFieldType.FIELD_CHART_TYPE:
                    int chartTypeID = Functions.cmm_cint(fieldData);
                    ChartType chartType = new ChartType(chartTypeID);
                    return chartType.ChartTypeName;
                case AdminFieldType.FIELD_EMAIL_PRODUCT_TYPE:
                    int emailProductTypeID = Functions.cmm_cint(fieldData);
                    EmailProductType emailProductType = new EmailProductType(emailProductTypeID);
                    return emailProductType.EmailProductTypeName;
                case AdminFieldType.FIELD_TIME_ZONE:
                    int timeZoneID = Functions.cmm_cint(fieldData);
                    TimeZone timeZone = new TimeZone(timeZoneID);
                    return timeZone.TimeZoneName;
                case AdminFieldType.FIELD_FOCUS_GROUP_ROOM:
                case AdminFieldType.FIELD_FOCUS_GROUP_ROOM_USERSURVEY:
                    int surveyRoomID = Functions.cmm_cint(fieldData);
                    SurveyRoom surveyRoom = new SurveyRoom(surveyRoomID);
                    return surveyRoom.RoomName;
                case AdminFieldType.FIELD_USERSURVEY:
                    int userSurveyID = Functions.cmm_cint(fieldData);
                    return CMM.Links.UserSurvey(userSurveyID, userSurveyID.ToString(), true);
                case AdminFieldType.FIELD_SCREEN_NAME:
                    int screenNameID = Functions.cmm_cint(fieldData);
                    ScreenNames screenName = new ScreenNames(screenNameID);
                    return screenName.ScreenName;

                case AdminFieldType.FIELD_TYPE_PROJECTTYPE:
                    int projectTypeID = Functions.cmm_cint(fieldData);
                    ProjectType projectType = new CMM.ProjectType(projectTypeID);
                    return projectType.Link();
                case AdminFieldType.FIELD_TYPE_PERCENTAGE:
                    string percentageValue = Functions.cmm_percentage(fieldData, 2);
                    return percentageValue;

                case AdminFieldType.FIELD_TYPE_YEAR:
                    return fieldData;
                case AdminFieldType.FIELD_TYPE_QUARTER:
                    return fieldData;
                case AdminFieldType.FIELD_TYPE_MONTH:
                case AdminFieldType.FIELD_TYPE_MONTH_WITH_TBD:
                    int month = Functions.cmm_cint(fieldData);
                    string monthName = Functions.GetMonthName(fieldData);
                    return monthName;

                case AdminFieldType.FIELD_TYPE_LANGUAGE:
                    int languageValue = Functions.cmm_cint(fieldData);
                    string language = Functions.cmm_language(languageValue);
                    return language;
                case AdminFieldType.FIELD_TYPE_CONSOLIDATED_REPRT_TYPE:
                    int consolidatedReportID = Functions.cmm_cint(fieldData);
                    string consolidatedReport = ConsolidatedReportType.GetReportType(consolidatedReportID);
                    return consolidatedReport;
                case AdminFieldType.FIELD_TYPE_MEDIA_TYPE:
                    int mediateTypeID = Functions.cmm_cint(fieldData);
                    string mediaeType = Functions.MediaType(mediateTypeID);
                    return mediaeType;

                case AdminFieldType.FIELD_QUESTION_TYPE:
                    int questionTypeID = Functions.cmm_cint(fieldData);
                    SurveyQuestionType questionType = new SurveyQuestionType(questionTypeID);
                    return questionType.Type;
                case AdminFieldType.FIELD_PROFILE_FIELD:
                    return fieldData;

                case AdminFieldType.FIELD_TYPE_FORMAT:
                    int formatID = Functions.cmm_cint(fieldData);
                    Format format = new Format(formatID);
                    return format.Link();
                case AdminFieldType.FIELD_TYPE_MEDIABASE_FORMAT:
                    int mediabaseForamtID = Functions.cmm_cint(fieldData);
                    Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseForamtID);
                    return mediabaseFormat.Link();
                case AdminFieldType.FIELD_TYPE_MEDIABASE_MARKET:
                    int mediabaseMarketID = Functions.cmm_cint(fieldData);
                    MediabaseMarket mediabaseMarket = new MediabaseMarket(mediabaseMarketID);
                    return mediabaseMarket.Link();
                case AdminFieldType.FIELD_MASTER_FORMAT:
                    int masterFormatID = Functions.cmm_cint(fieldData);
                    MasterFormat masterFormat = new MasterFormat(masterFormatID);
                    return masterFormat.Link();
                case AdminFieldType.FIELD_COLOR:
                    string colorValue = fieldData;
                    string colorSpan = "<span class=\"color-sample\" style=\"background-color: " + fieldData + "\">" + fieldData + "</span>";
                    return colorSpan;
                case AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_TYPE:
                    int quintileSetupTypeID = Functions.cmm_cint(fieldData);
                    CMM.Quintile.QuintileSetupType quintileSetupType = new Quintile.QuintileSetupType(quintileSetupTypeID);
                    return quintileSetupType.QuintileSetupTypeName;
                case AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_YEAR:
                    int quintileSetupYearID = Functions.cmm_cint(fieldData);
                    CMM.Quintile.QuintileSetup quintileSetupYear = new Quintile.QuintileSetup(quintileSetupYearID);
                    return quintileSetupYear.QuintileSetupName;
                case AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_OMT:
                    int quintileSetupOMTID = Functions.cmm_cint(fieldData);
                    CMM.Quintile.QuintileSetup quintileSetupOMT = new Quintile.QuintileSetup(quintileSetupOMTID);
                    return quintileSetupOMT.QuintileSetupName;
                case AdminFieldType.FIELD_TYPE_TALENT_GPS_PURPOSE_TYPE:
                    int talentGPSPurposeTypeID = Functions.cmm_cint(fieldData);
                    CMM.TalentGPSPurposeType talentGPSPurpose = new TalentGPSPurposeType(talentGPSPurposeTypeID);
                    return talentGPSPurpose.TalentGPSPurposeTypeName;
                case AdminFieldType.FIELD_TYPE_STATION:
                case AdminFieldType.FIELD_CONSOLIDATED_STATION:
                    int stationID = Functions.cmm_cint(fieldData);
                    Station station = new Station(stationID);
                    return station.Link();
                case AdminFieldType.FIELD_TYPE_VENDOR:
                    int vendorID = Functions.cmm_cint(fieldData);
                    Vendor vendor = new Vendor(vendorID);
                    return vendor.Link(vendor.VendorName);
                case AdminFieldType.FIELD_TYPE_OWNER:
                    int ownerID = Functions.cmm_cint(fieldData);
                    Owner owner = new Owner(ownerID);
                    return owner.Link();
                case AdminFieldType.FIELD_TYPE_PERSONNEL:
                    int personnelID = Functions.cmm_cint(fieldData);
                    Personnel personnel = new Personnel(personnelID);
                    return personnel.Link();
                case AdminFieldType.FIELD_TYPE_DAY_OF_WEEK:
                    int dayOfWeek = Functions.cmm_cint(fieldData);
                    return CMM.Functions.GetDayOfWeekName(dayOfWeek);

                case AdminFieldType.FIELD_TYPE_MONEY:
                    return CMM.Functions.cmm_money(fieldData, 2);
                case AdminFieldType.FIELD_TYPE_TEXT_HTML_CODE:
                    fieldData = Functions.cmm_replace(fieldData, "<", "&lt;");
                    fieldData = Functions.cmm_replace(fieldData, ">", "&gt;");
                    string htmlCode = "<code>" + fieldData + "</code>";
                    return htmlCode;
                case AdminFieldType.FIELD_SURVEYQUESTION_MULTIPLE:
                    string[] fieldDataLIst = Functions.Split(fieldData);
                    string returnFieldDataList = "";

                    for (int counter = 0; counter < fieldDataLIst.Length; counter++)
                    {
                        int tempSurveyQuestionID = Functions.cmm_cint(fieldDataLIst[counter]);
                        SurveyQuestion tempSurveyQuestion = new SurveyQuestion(tempSurveyQuestionID);

                        if (!string.IsNullOrEmpty(returnFieldDataList))
                        {
                            returnFieldDataList += "; ";
                        }
                        returnFieldDataList += tempSurveyQuestion.StoreQuestion;
                    }
                    return returnFieldDataList;
                case AdminFieldType.FIELD_TYPE_QUESTION_GROUP:
                    int surveyQuestionGroupID = Functions.cmm_cint(fieldData);
                    SurveyQuestionGroup surveyQuestionGroup = new SurveyQuestionGroup(surveyQuestionGroupID);
                    return surveyQuestionGroup.SurveyQuestionGroupName;
                case AdminFieldType.FIELD_TYPE_QUESTION_GROUP_OPTION:
                    int surveyQuestionGroupOptionID = Functions.cmm_cint(fieldData);
                    SurveyQuestionGroupOption surveyQuestionGroupOption = new SurveyQuestionGroupOption(surveyQuestionGroupOptionID);
                    return surveyQuestionGroupOption.SurveyQuestionGroupOptionName;
                case AdminFieldType.FIELD_TYPE_REPORT_STATUS:
                    int reportStatusID = Functions.cmm_cint(fieldData);
                    return CMM.ReportStatus.GetReportStatusName(reportStatusID);
                case AdminFieldType.FIELD_TYPE_RESPONSE_LIST_SEARCH_TYPE:
                    int responseSearchTypeID = Functions.cmm_cint(fieldData);
                    return CMM.ResponseListSearchType.GetSearchTypeNameName(responseSearchTypeID);
                case AdminFieldType.FIELD_TYPE_STATION_REVIEW_GROUP_TYPE:
                    int stationReviewGroupTypeID = Functions.cmm_cint(fieldData);
                    StationReviewGroupType stationReviewGroupType = new StationReviewGroupType(stationReviewGroupTypeID);
                    return stationReviewGroupType.StationReviewGroupTypeName;
                case AdminFieldType.FIELD_TYPE_STATION_REVIEW_STATUS_TYPE:
                    int stationReviewStatusTypeID = Functions.cmm_cint(fieldData);
                    StationReviewStatusCodeType stationReviewStatusCodeType = new StationReviewStatusCodeType(stationReviewStatusTypeID);

                    string stationReviewStatusCodeTypeWrite = "<span style=\"color: " + stationReviewStatusCodeType.StationReviewStatusCodeTypeColor + "\" class=\"bi bi-circle-fill pointer\"></span>&nbsp;" + stationReviewStatusCodeType.StationReviewStatusCodeTypeName;
                    return stationReviewStatusCodeTypeWrite;
                case AdminFieldType.FIELD_TYPE_STATION_REVIEW_PROJECT_STATUS_TYPE:
                    int stationReviewProjectStatusTypeID = Functions.cmm_cint(fieldData);
                    StationReviewProjectStatusType stationReviewProjectStatusCodeType = new StationReviewProjectStatusType(stationReviewProjectStatusTypeID);

                    return stationReviewProjectStatusCodeType.StationReviewProjectStatusTypeName;
                case AdminFieldType.FIELD_TYPE_STATION_REVIEW_TYPE:
                    int stationReviewTypID = Functions.cmm_cint(fieldData);
                    StationReviewType stationReviewType = new StationReviewType(stationReviewTypID);

                    return stationReviewType.StationReviewTypeName;
                case AdminFieldType.FIELD_TYPE_GSELECTOR_DB:
                    int gSelectorDatabaseID = Functions.cmm_cint(fieldData);
                    return Links.GSelectorDatabase(gSelectorDatabaseID);

                case AdminFieldType.FIELD_TYPE_IHEARTMEDIA_PROGRAMMING_TYPE:
                    int iHeartMediaProgrammingTypeID = Functions.cmm_cint(fieldData);
                    IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(iHeartMediaProgrammingTypeID);

                    return heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                case AdminFieldType.FIELD_RATINGS_EMAIL_ALERT:
                    int ratingsEmailAlertTypeID = Functions.cmm_cint(fieldData);
                    RatingsEmailAlertType ratingsEmailAlertType = new RatingsEmailAlertType(ratingsEmailAlertTypeID);

                    return ratingsEmailAlertType.RatingsEmailAlertTypeName;
                case AdminFieldType.FIELD_TYPE_QUINTILE_NAME:
                    int quintileNameID = Functions.cmm_cint(fieldData);
                    return CMM.Quintile.QuintileName.GetQuintileDescription(quintileNameID);

                case AdminFieldType.FIELD_TYPE_HYPERLINK:
                    string hyperLinkData = "";
                    if (!string.IsNullOrEmpty(fieldData))
                    {
                        hyperLinkData = "<a href='" + fieldData + "' target='_blank'>" + fieldData + "</a>";
                    }

                    return hyperLinkData;
                case AdminFieldType.FIELD_TYPE_APPLICATION:
                    int applicationID = Functions.cmm_cint(fieldData);
                    CMM.CriticalMassMediaApp criticalMassMediaApp = new CriticalMassMediaApp(applicationID);
                    return criticalMassMediaApp.AppName;
                case AdminFieldType.FIELD_TYPE_WEBSITE_TYPE:
                    int websiteTypeID = Functions.cmm_cint(fieldData);
                    CMM.AdminWebsite adminWebsite = new AdminWebsite(websiteTypeID);
                    return adminWebsite.AdminWebsiteName;
                case AdminFieldType.FIELD_TYPE_KNOWLEDGE_BASE:
                    int knowledgeBaseID = Functions.cmm_cint(fieldData);
                    CMM.KnowledgeBase knowledgeBase = new KnowledgeBase(knowledgeBaseID);
                    return knowledgeBase.Link(knowledgeBase.Title);
                case AdminFieldType.FIELD_TYPE_RECORD_LABEL_GROUP:
                    int recordLabelGroupID = Functions.cmm_cint(fieldData);
                    CMM.RecordLabelGroup recordLabelGroup = new RecordLabelGroup(recordLabelGroupID);
                    return recordLabelGroup.Link();

                case AdminFieldType.FIELD_TYPE_ACTONE_FORMAT:
                    int actOneFormatID = Functions.cmm_cint(fieldData);
                    ActOneFormat actOneFormat = new ActOneFormat(actOneFormatID);
                    if (actOneFormat.ActOneFormatID > 0)
                    {
                        return actOneFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_ACTONE_MARKET:
                    int actOneMarketID = Functions.cmm_cint(fieldData);
                    ActOneMarket actOneMarket = new ActOneMarket(actOneMarketID);
                    if (actOneMarket.ActOneMarketID > 0)
                    {
                        return actOneMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_BIA_FORMAT:
                    int biaFormatID = Functions.cmm_cint(fieldData);
                    BIAFormat biaFormat = new BIAFormat(biaFormatID);
                    if (biaFormat.BIAFormatID > 0)
                    {
                        return biaFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_BIA_MARKET:
                    int biaMarketID = Functions.cmm_cint(fieldData);
                    BIAMarket bIAMarket = new BIAMarket(biaMarketID);
                    if (bIAMarket.BIAMarketID > 0)
                    {
                        return bIAMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_ARTIST:
                    int artistID = Functions.cmm_cint(fieldData);
                    CMM.Artist artist = new Artist(artistID);
                    if (artist.ArtistID > 0)
                    {
                        return artist.ArtistName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_TAPSCAN_FORMAT:
                    int tapScanFormatID = Functions.cmm_cint(fieldData);
                    TapScanFormat tapScanFormat = new TapScanFormat(tapScanFormatID);
                    if (tapScanFormat.TapScanFormatID > 0)
                    {
                        return tapScanFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_TAPSCAN_MARKET:
                    int tapScanMarketID = Functions.cmm_cint(fieldData);
                    TapScanMarket tapScanMarket = new TapScanMarket(tapScanMarketID);
                    if (tapScanMarket.TapScanMarketID > 0)
                    {
                        return tapScanMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_TRITON_MARKET:
                    int tritonMarketID = Functions.cmm_cint(fieldData);
                    TritonMarket tritonMarket = new TritonMarket(tritonMarketID);
                    if (tritonMarket.TritonMarketID > 0)
                    {
                        return tritonMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_TRITON_FORMAT:
                    int tritonFormatID = Functions.cmm_cint(fieldData);
                    TritonFormat tritonFormat = new TritonFormat(tritonFormatID);
                    if (tritonFormat.TritonFormatID > 0)
                    {
                        return tritonFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_NEW_SURVEY_BENGAL_QUESTION_TYPE:
                    int surveyBengalsMasterQuestionTypeID = Functions.cmm_cint(fieldData);
                    CMM.SurveyBengalMasterQuestionType surveyBengalMasterQuestionType = new SurveyBengalMasterQuestionType(surveyBengalsMasterQuestionTypeID);
                    if (surveyBengalMasterQuestionType.SurveyBengalMasterQuestionTypeID > 0)
                    {
                        return surveyBengalMasterQuestionType.QuestionTypeName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_NEW_SURVEY_BENGAL_RESPONSE_GROUP_TYPE:
                    int surveyBengalMasterResponseGroupID = Functions.cmm_cint(fieldData);
                    CMM.SurveyBengalMasterResponseGroup surveyBengalMasterResponseGroup = new SurveyBengalMasterResponseGroup(surveyBengalMasterResponseGroupID);
                    if (surveyBengalMasterResponseGroup.SurveyBengalMasterResponseGroupID > 0)
                    {
                        return surveyBengalMasterResponseGroup.GroupName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_NIELSEN_FORMAT:
                    int nielsenFormatID = Functions.cmm_cint(fieldData);
                    NielsenFormat nielsenFormat = new NielsenFormat(nielsenFormatID);
                    if (nielsenFormat.NielsenFormatID > 0)
                    {
                        return nielsenFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_NIELSEN_MARKET:
                    int nielsenMarketID = Functions.cmm_cint(fieldData);
                    NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
                    if (nielsenMarket.NielsenMarketID > 0)
                    {
                        return nielsenMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_IHEART_FORMAT:
                    int iHeartFormatID = Functions.cmm_cint(fieldData);
                    IHeartMediaFormat heartMediaFormat = new IHeartMediaFormat(iHeartFormatID);
                    if (heartMediaFormat.IHeartMediaFormatID > 0)
                    {
                        return heartMediaFormat.Link();
                    }
                    else
                    {
                        return "N/A";
                    }

                case AdminFieldType.FIELD_TYPE_IHEART_MARKET:
                    int iHeartMediaMarketID = Functions.cmm_cint(fieldData);
                    IHeartMediaMarket heartMediaMarket = new IHeartMediaMarket(iHeartMediaMarketID);
                    if (heartMediaMarket.IHeartMediaMarketID > 0)
                    {
                        return heartMediaMarket.Link();
                    }
                    else
                    {
                        return "N/A";
                    }

                case AdminFieldType.FIELD_TYPE_BREAKOUT:
                    int breakoutID = Functions.cmm_cint(fieldData);
                    Breakout breakout = new Breakout(breakoutID);
                    if (breakout.BreakoutID > 0)
                    {
                        return breakout.BreakoutName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_STATION_MONITOR_TEMPLATE_GROUP:
                    int stationMonitorTemplateGroupID = Functions.cmm_cint(fieldData);
                    StationMonitorGroup stationMonitorTemplateGroup = new StationMonitorGroup(stationMonitorTemplateGroupID);
                    if (stationMonitorTemplateGroup.StationMonitorGroupID > 0)
                    {
                        return stationMonitorTemplateGroup.StationMonitorGroupName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_STATION_MONITOR_TYPE:
                    int stationMonitorTypeID = Functions.cmm_cint(fieldData);
                    StationMonitorType stationMonitorType = new StationMonitorType(stationMonitorTypeID);
                    if (stationMonitorType.StationMonitorTypeID > 0)
                    {
                        return stationMonitorType.StationMonitorTypeName;
                    }
                    else
                    {
                        return "All";
                    }
                case AdminFieldType.FIELD_GENRE:
                    int genreID = Functions.cmm_cint(fieldData);
                    CMM.Genre genre = new Genre(genreID);
                    if (!string.IsNullOrEmpty(genre.GenreName))
                    {
                        return genre.Link(genre.GenreName);
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_GENRE_BROAD:
                    int genreBroadID = Functions.cmm_cint(fieldData);
                    CMM.GenreBroad genreBroad = new GenreBroad(genreBroadID);
                    if (!string.IsNullOrEmpty(genreBroad.GenreBroadName))
                    {
                        return genreBroad.Link(genreBroad.GenreBroadName);
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_SURVEY_STYLE:
                    int surveyStyleID = Functions.cmm_cint(fieldData);
                    CMM.SurveyStyle surveyStyle = new SurveyStyle(surveyStyleID);
                    if (!string.IsNullOrEmpty(surveyStyle.SurveyStyleName))
                    {
                        return surveyStyle.SurveyStyleName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_NIELSEN_DIARY_TYPE:
                    int nielsenDiaryTypeID = Functions.cmm_cint(fieldData);
                    CMM.NielsenPPMDiaryType nielsenPPMDiaryType = new NielsenPPMDiaryType(nielsenDiaryTypeID);
                    if (!string.IsNullOrEmpty(nielsenPPMDiaryType.NielsenPPMDiaryTypeName))
                    {
                        return nielsenPPMDiaryType.NielsenPPMDiaryTypeName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_MARKET_DIVISION:
                    int marketDivisionID = Functions.cmm_cint(fieldData);
                    CMM.MarketDivision marketDivision = new MarketDivision(marketDivisionID);
                    if (!string.IsNullOrEmpty(marketDivision.MarketDivisionName))
                    {
                        return marketDivision.MarketDivisionName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FILE_TYPE_MARKET_REGION:
                    int marketRegionID = Functions.cmm_cint(fieldData);
                    CMM.MarketRegion marketRegion = new MarketRegion(marketRegionID);
                    if (!string.IsNullOrEmpty(marketRegion.MarketRegionName))
                    {
                        return marketRegion.MarketRegionName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FILE_TYPE_SPORTS_LEAGUE:
                    int sportsLeagueID = Functions.cmm_cint(fieldData);
                    CMM.SportsLeague sportsLeague = new SportsLeague(sportsLeagueID);
                    if (!string.IsNullOrEmpty(sportsLeague.SportsLeagueName))
                    {
                        return sportsLeague.SportsLeagueName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FILE_TYPE_SPORTS_TEAM:
                    int sportsTeamID = Functions.cmm_cint(fieldData);
                    CMM.SportsTeam sportsTeam = new SportsTeam(sportsTeamID);
                    if (!string.IsNullOrEmpty(sportsTeam.SportsTeamName))
                    {
                        return sportsTeam.SportsTeamName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_GENRE_ANALYSIS_REPORT:
                    int genreAnalysisReportID = Functions.cmm_cint(fieldData);
                    CMM.GenreAnalysisReport genreAnalysisReport = new GenreAnalysisReport(genreAnalysisReportID);
                    CMM.Personnel genreAnalysisPersonnel = new CMM.Personnel(genreAnalysisReport.PersonnelID);
                    if (!string.IsNullOrEmpty(genreAnalysisReport.ReportName))
                    {
                        string genreAnalysisReportName = genreAnalysisReport.GenreAnalysisReportID + ": " + genreAnalysisReport.ReportName + " (" + genreAnalysisPersonnel.Name + ")";
                        return genreAnalysisReportName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_IHEART_TREND_PDF_REQUEST_TYPE:
                    int iHeartTrendPDFRequestTypeID = Functions.cmm_cint(fieldData);
                    CMM.IHeartTrendReportRequestType iHeartTrendPDFRequestType = new IHeartTrendReportRequestType(iHeartTrendPDFRequestTypeID);
                    if (!string.IsNullOrEmpty(iHeartTrendPDFRequestType.IHeartTrendPDFRequestTypeName))
                    {
                        string iHeartTrendPDFRequestTypeName = iHeartTrendPDFRequestType.IHeartTrendPDFRequestTypeName;
                        return iHeartTrendPDFRequestTypeName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_TEXT_ALILGNMENT:
                    int textAlignmentID = Functions.cmm_cint(fieldData);
                    CMM.TextAlignment textAlignment = new CMM.TextAlignment(textAlignmentID);
                    if (!string.IsNullOrEmpty(textAlignment.AlignmentName))
                    {
                        return textAlignment.AlignmentName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_ADMIN_COLOR:
                    int adminColorID = Functions.cmm_cint(fieldData);
                    CMM.AdminColor adminColor = new CMM.AdminColor(adminColorID);
                    if (!string.IsNullOrEmpty(adminColor.ColorName))
                    {
                        return adminColor.Link();
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.MEDIA_MONITOR_FORMAT:
                    int mediaMonitorFormatID = Functions.cmm_cint(fieldData);
                    CMM.MediaMonitorFormat mediaMonitorFormat = new MediaMonitorFormat(mediaMonitorFormatID);
                    if (!string.IsNullOrEmpty(mediaMonitorFormat.MediaMonitorFormatName))
                    {
                        return mediaMonitorFormat.MediaMonitorFormatName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.TALLY_QUARTER_HOUR:
                    int tallyDayPartQuarterHourID = Functions.cmm_cint(fieldData);
                    CMM.TallyDayPartQuarterHour tallyDayPartQuarterHour = new TallyDayPartQuarterHour(tallyDayPartQuarterHourID);
                    if (!string.IsNullOrEmpty(tallyDayPartQuarterHour.QuarterHourStartTime))
                    {
                        return tallyDayPartQuarterHour.QuarterHourStartTime;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.TALLY_DAY_OF_WEEK:
                    int tallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(fieldData);
                    CMM.TallyDayPartDayOfWeek tallyDayPartDayOfWeek = new TallyDayPartDayOfWeek(tallyDayPartDefinitionDayOfWeekID);
                    if (!string.IsNullOrEmpty(tallyDayPartDayOfWeek.DayOfWeek))
                    {
                        return tallyDayPartDayOfWeek.DayOfWeek;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.TALLY_ESTIMATE_DEFINITION_TYPE:
                    int tallyEstimateDefinitionDisplayID = Functions.cmm_cint(fieldData);
                    CMM.TallyEstimateDefintionDisplayType tallyEstimateDefintionDisplayType = new CMM.TallyEstimateDefintionDisplayType(tallyEstimateDefinitionDisplayID);
                    if (!string.IsNullOrEmpty(tallyEstimateDefintionDisplayType.TallyEstimateDefintionDisplayTypeName))
                    {
                        return tallyEstimateDefintionDisplayType.TallyEstimateDefintionDisplayTypeName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.MEDIA_MONITOR_MARKET:
                    int mediaMonitorMarketID = Functions.cmm_cint(fieldData);
                    CMM.MediaMonitorMarket mediaMonitorMarket = new MediaMonitorMarket(mediaMonitorMarketID);
                    if (!string.IsNullOrEmpty(mediaMonitorMarket.MediaMonitorMarketName))
                    {
                        return mediaMonitorMarket.MediaMonitorMarketName;
                    }
                    else
                    {
                        return "N/A";
                    }
                case AdminFieldType.FIELD_TYPE_DATE_MONTH_DAY_ONLY:
                    string dateMonthOnly = Functions.cmm_date(fieldData);
                    string dateMonthOnlyValue = CMM.MonthDay.GetMonthDayName(dateMonthOnly);

                    if (!string.IsNullOrEmpty(dateMonthOnlyValue))
                    {
                        return dateMonthOnlyValue;
                    }
                    else
                    {
                        return "N/A";
                    }
                default:
                    return fieldData;
            }
        }

        #endregion

        /************************************************************************************************/

        /************************************************************************************************/
        /* Search Options Used on Intranet
        /************************************************************************************************/
        #region
        public static string BuildEditFormSearch(string searchText, int adminFieldTypeID, int recordUniqueID)
        {
            DropDownData[] dropDownList = new DropDownData[0];
            string editBox = "";

            switch (adminFieldTypeID)
            {
                case AdminFieldType.FIELD_TYPE_PERSONNEL:
                    dropDownList = Personnel.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_TYPE_STATION:
                    dropDownList = Station.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_TYPE_ARTIST:
                    dropDownList = Artist.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_TYPE_BREAKOUT:
                    dropDownList = Breakout.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_TYPE_GSELECTOR_DB:
                    dropDownList = CMM.CMMGSelectorServerStation.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_TYPE_OWNER:
                    dropDownList = Owner.SearchDropDown(searchText);
                    break;
                case AdminFieldType.FIELD_SURVEYQUESTION_RESPONSELIST:
                    SurveyQuestion surveyQuestionResponse = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionResponseList = SurveyQuestion.SurveyQuestionList(surveyQuestionResponse.ProjectID, "responselist");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionResponseList);
                    break;

            }
            editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
            editBox += CMM.Functions.WriteDropDownList(dropDownList, recordUniqueID.ToString());
            editBox += "</select>";
            return editBox;
        }
        public static string BuildEditFormSearchDropDown(int adminFieldTypeID, int fieldID, int recordUniqueID, string fieldValue)
        {
            DropDownData[] dropDownList = new DropDownData[0];
            string editBox = "";

            switch (adminFieldTypeID)
            {
                case AdminFieldType.FIELD_SURVEYQUESTION_RESPONSELIST:
                    SurveyQuestion surveyQuestionResponse = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionResponseList = SurveyQuestion.SurveyQuestionList(surveyQuestionResponse.ProjectID, "responselist");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionResponseList);
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MARKET:
                    dropDownList = Market.DropDownList();
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_MEDIABASE:
                    dropDownList = Mediabase.MediabaseStation.DropDownList();
                    break;
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_BLOCK:
                    SurveyQuestion surveyQuestionBlock = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionBlockList = SurveyQuestion.SurveyQuestionList(surveyQuestionBlock.ProjectID, "blocks");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionBlockList);
                    break;
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_HEADER:
                    SurveyQuestion surveyQuestionHeader = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionHeaderList = SurveyQuestion.SurveyQuestionList(surveyQuestionHeader.ProjectID, "header");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionHeaderList);
                    break;
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_VALIDLANDING:
                    SurveyQuestion surveyQuestionLanding = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionLandingList = SurveyQuestion.SurveyQuestionList(surveyQuestionLanding.ProjectID, "valid-landing");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionLandingList);
                    break;
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_SESSIONS:
                    SurveyQuestion surveyQuestionSessions = new SurveyQuestion(recordUniqueID);
                    SurveyQuestion[] surveyQuestionSessionsList = SurveyQuestion.SurveyQuestionList(surveyQuestionSessions.ProjectID, "sessions");
                    dropDownList = SurveyQuestion.DropDownList(surveyQuestionSessionsList);
                    break;

            }
            editBox += "<select name=\"FieldValue\" id=\"FieldValue" + fieldID + "\" class=\"form-select\">";
            editBox += CMM.Functions.WriteDropDownList(dropDownList, fieldValue, "search-drop-down");
            editBox += "</select>";
            editBox += "<select name=\"MasterFieldValue\" id=\"MasterFieldValue" + fieldID + "\" style=\"display: none;\">";
            editBox += CMM.Functions.WriteDropDownList(dropDownList, fieldValue, "search-drop-down");
            editBox += "</select>";
            return editBox;
        }
        public static string BuildEditForm(int recordUniqueID, int fieldID)
        {
            AdminField field = new AdminField(fieldID);
            string editBox = "";
            string fieldValue = "";

            /************************************************************************************************/
            /* if we have a uinque ID, then get the value of it
            /************************************************************************************************/
            if (recordUniqueID > 0)
            {
                fieldValue = GetFieldData(recordUniqueID, fieldID, false);
            }

            /************************************************************************************************/
            /* build the beginning of the form setup, with the hidden fields
            /************************************************************************************************/
            #region
            editBox += "<form id=\"fUpdateFieldData" + field.FieldID + "\" class=\"form\" onSubmit=\"return false;\">";
            editBox += "<input type=\"hidden\" name=\"UniqueID\" value=\"" + recordUniqueID + "\">";
            editBox += "<input type=\"hidden\" name=\"FieldID\" value=\"" + field.FieldID + "\">";
            editBox += "<input type=\"hidden\" name=\"fn\" value=\"saveFieldData\">";
            #endregion


            /************************************************************************************************/
            /* build the card panel header
            /************************************************************************************************/
            #region
            editBox += "<div class=\"card card-cmm\">";
            editBox += "     <div class=\"card-header text-center\">Update<span class=\"float-end\">";
            editBox += "          <span class=\"bi bi-x-circle pointer\" onClick=\"editFieldData('close'," + field.FieldID + "," + recordUniqueID + ");\"></span>";
            editBox += "      </div>";
            editBox += "      <div class=\"card-body\">";
            #endregion

            /************************************************************************************************/
            /* show the Field Name/label
            /************************************************************************************************/
            #region
            editBox += "               <div class=\"row\">";
            editBox += "                    <div class=\"col-12 text-center\">";
            editBox += "                         <strong>" + field.FieldLabel + "</strong><br><br>";
            if (!string.IsNullOrEmpty(field.EditBoxText))
            {
                editBox += "                          <strong><div class=\"alert alert-cmm text-left\">" + Functions.HTMLDecode(field.EditBoxText) + "</div></strong><br><br>";

            }
            editBox += "                    </div>"; //row
            editBox += "               </div>";
            #endregion

            /************************************************************************************************/
            /* Create the Edit Entry Box
            /************************************************************************************************/           
            string buildEditBox = GetEditBox(field, fieldValue, recordUniqueID);

            /************************************************************************************************/
            /*Finishe off the Edit Entry Box
            /************************************************************************************************/
            #region
            editBox += "               <div class=\"row\">";
            editBox += "                    <div class=\"col-12 text-center\">";
            editBox += buildEditBox;          
            editBox += "                    </div>";
            editBox += "               </div>";
            editBox += "               <br>";
            editBox += "               <div class=\"row\">";
            editBox += "                    <div class=\"col-12 text-center\">";
            editBox += "                         <button type=\"button\" class=\"btn btn-cmm\" onClick=\"localProcessForm" + field.FieldID + "_" + recordUniqueID + "();\">Save Changes</button>";
            editBox += "                    </div>";
            editBox += "               </div>";
            editBox += "               <br>";
            editBox += "               <div class=\"row\">";
            editBox += "                     <div class=\"col-12 text-center\">";
            editBox += "                           <div id=\"edit_field_" + field.FieldID + "_" + recordUniqueID + "_msg\"></div>";
            editBox += "                     </div>";
            editBox += "               </div>";
            editBox += "          </div>";
            #endregion

            /************************************************************************************************/
            /* close out the panel header/card
            /************************************************************************************************/
            #region
            editBox += "     </div>"; //header
            editBox += "</div>";//cmm-card
            #endregion

            /************************************************************************************************/
            /* Finishe out the FORM tag and the function script
            /************************************************************************************************/
            #region
            editBox += "</form>";
            editBox += "<script>";
            editBox += "function localProcessForm" + field.FieldID + "_" + recordUniqueID + "()";
            editBox += "     {editFieldData('process', " + field.FieldID + "," + recordUniqueID + ");}";
            editBox += "</script>";
            #endregion


            return editBox;
        }
        public static string GetEditBox(CMM.AdminField field, string fieldValue, int recordUniqueID)
        {
            string editBox = "";
            switch (field.FieldTypeID)
            {
                case CMM.AdminFieldType.FIELD_TYPE_YES_NO:
                    #region
                    editBox += "       <div class=\"form-check\">";
                    editBox += "            <label>";
                    editBox += "                 <input type=\"radio\" name=\"FieldValue\" id=\"FieldValue1\" onClick=\"localProcessForm" + field.FieldID + "_" + recordUniqueID + "();\" value=\"1\"" + CMM.Functions.Checked("1", CMM.Functions.CBoolToNumber(fieldValue)) + "/>&nbsp; Yes";
                    editBox += "            </label>";
                    editBox += "       </div>";
                    editBox += "       <div class=\"form-check\">";
                    editBox += "            <label>";
                    editBox += "                 <input type=\"radio\" name=\"FieldValue\" id=\"FieldValue2\" onClick=\"localProcessForm" + field.FieldID + "_" + recordUniqueID + "();\" value=\"0\"" + CMM.Functions.Checked("0", CMM.Functions.CBoolToNumber(fieldValue)) + "/>&nbsp; No";
                    editBox += "            </label>";
                    editBox += "       </div>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_SINGLE_LINE:
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_MAIN_TABLE:
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_HTML_CODE:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"text\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_NUMBER_INT:
                case CMM.AdminFieldType.FIELD_TYPE_NUMBER_REAL:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"number\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_MONEY:
                    #region
                    editBox += "<div class=\"input-group\">";
                    editBox += "     <div class=\"input-group-prepend\"><span class=\"input-group-text\">$</span></div>";
                    editBox += "     <input type=\"text\" class=\"form-control text-right\" id=\"FieldValue\" placeholder=\"Amount\" name=\"FieldValue\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\" >";
                    editBox += "</div>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_MULTI_LINE:
                    #region
                    editBox += "<div class=\"form-group\">";
                    editBox += "     <textarea id=\"FieldValue\" name=\"FieldValue\" rows=\"10\" class=\"form-control\" autofocus>" + fieldValue + "</textarea>";
                    editBox += "</div>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_EMAIL:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"text\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_PHONE:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"text\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_DATE_TIME_DATE_ONLY:
                    #region
                    fieldValue = CMM.Functions.cmm_date(fieldValue);
                    editBox += "<input type=\"text\" class=\"text-center\" style=\"width: 100%\" id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" value=\"" + CMM.Functions.cmm_date(fieldValue) + "\"  onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\" >";
                    editBox += "<script>";
                    editBox += "     $(\"#FieldValue" + field.FieldID + "\").kendoDatePicker();";
                    editBox += "</script>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_DATE_TIME_BOTH:
                    #region
                    fieldValue = CMM.Functions.cmm_cstr(CMM.Functions.cmm_cstr(fieldValue));
                    editBox += "<input type=\"text\" class=\"text-center\" style=\"width: 100%\" id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" value=\"" + CMM.Functions.cmm_cstr(fieldValue) + "\"  onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\" >";
                    editBox += "<script>";
                    editBox += "     $(\"#FieldValue" + field.FieldID + "\").kendoDateTimePicker();";
                    editBox += "</script>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_COLOR:
                    #region
                    fieldValue = CMM.Functions.cmm_cstr(CMM.Functions.cmm_cstr(fieldValue));
                    editBox += "<input type=\"text\" class=\"text-center\" style=\"width: 100%\" id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" value=\"" + CMM.Functions.cmm_cstr(fieldValue) + "\"  onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\" >";
                    editBox += "<script>";
                    editBox += "    $(\"#FieldValue" + field.FieldID + "\").kendoColorPicker(); ";
                    editBox += "</script>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_DATE_TIME_TME_ONLY:
                    #region
                    fieldValue = CMM.Functions.cmm_date(fieldValue);
                    editBox += "<input type=\"text\" class=\"text-center\" style=\"width: 100%\" id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" value=\"" + CMM.Functions.cmm_time(fieldValue) + "\"  onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\" >";
                    editBox += "<script>";
                    editBox += "     $(\"#FieldValue" + field.FieldID + "\").kendoDatePicker();";
                    editBox += "</script>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_USER_TIME_STAMP:
                    #region
                    editBox += "<div class=\"alert alert-cmm\">To claim this, hit \"Save Changes\" and your name a date will be applied</div>";
                    editBox += "<br>";
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"hidden\" value=\"" + CMM.Functions.CurrentUser() + " - " + CMM.Functions.Today() + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\"/>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TIME_STAMP:
                    #region
                    editBox += "<input name=\"BlankOutValue\" id=\"BlankOutValue\" type=\"checkbox\" value=\"1\"/> <strong>Blank out Time Stamp Value</strong><br><br>";
                    editBox += "<div class=\"alert alert-cmm\">To mark this, hit \"Save Changes\"</div>";
                    editBox += "<br>";
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"hidden\" value=\"" + CMM.Functions.Today() + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "('process');}\"/>";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_PASSWORD:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"text\" value=\"\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_SEX:
                    DropDownData[] sexList = CMM.List.Sex();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(sexList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_FIELDTYPE:
                    DropDownData[] fieldTypeList = AdminFieldType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(fieldTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_PROJECT:
                    Project[] projectList = new CMM.Project[0];
                    DropDownData[] projectDropDownList = CMM.Project.DropDownList(projectList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(projectDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_SALESORDER:
                    SalesOrder[] salesOrderList = new CMM.SalesOrder[0];
                    DropDownData[] salesOrderDropDownList = CMM.SalesOrder.DropDownList(salesOrderList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(salesOrderDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_DATATABLE_TYPE:
                    DataTableType[] dataTableTypeList = DataTableType.List();
                    DropDownData[] dataTableDrownDownList = CMM.DataTableType.DropDownList(dataTableTypeList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(dataTableDrownDownList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_PRIORITY_LEVEL:
                    PriorityLevel[] priorityLevelList = PriorityLevel.List();
                    DropDownData[] priorityLevelDropDownList = CMM.PriorityLevel.DropDownList(priorityLevelList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(priorityLevelDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_DATA_TYPE:
                    DropDownData[] dateTypeDropDown = CMM.AdminDataType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(dateTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TABLE:
                    DropDownData[] tableDropDown = CMM.AdminTable.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tableDropDown, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_RACE:
                    DropDownData[] raceList = CMM.List.Race();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(raceList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_SURVEY_DISPOSTION_CODE:
                    Disposition[] surveyDispList = Disposition.List();
                    DropDownData[] surveyDispDropDownList = Disposition.DropDownList(surveyDispList, "--N/A--");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyDispDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_USER_DISPOSTION_CODE:
                    Disposition[] userDispList = Disposition.UserStatusList();
                    DropDownData[] userDispDropDownList = Disposition.DropDownList(userDispList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(userDispDropDownList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_SURVEYPANEL:
                    DropDownData[] surveyPanelList = SurveyPanel.DropDownListAll();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyPanelList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_SCREEN_GROUP:
                    DropDownData[] screenGroupList = ScreenNames.Groups.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(screenGroupList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_EMAIL_TEMPLATE:
                    DropDownData[] emailTemplateList = EmailTemplate.DropDownList(0);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(emailTemplateList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_EMAIL_VERBIAGE:
                    DropDownData[] emailVerbiageList = EmailTemplateVerbiage.DropDownList(0);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(emailVerbiageList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_CHART_TYPE:
                    DropDownData[] chartTypeList = ChartType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(chartTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_EMAIL_PRODUCT_TYPE:
                    DropDownData[] emailProductTypeList = EmailProductType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(emailProductTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TIME_ZONE:
                    DropDownData[] timeZoneList = TimeZone.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(timeZoneList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_FOCUS_GROUP_ROOM:
                    SurveyRoom[] surveyRoomList = SurveyRoom.List(recordUniqueID);
                    DropDownData[] surveyRoomDropDownList = SurveyRoom.DropDownList(surveyRoomList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyRoomDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_FOCUS_GROUP_ROOM_USERSURVEY:
                    UserSurvey userSurveyRoom = new UserSurvey(recordUniqueID);
                    Project projectUserSurveyRoom = new Project(userSurveyRoom.ProjectID);
                    SurveyRoom[] surveyRoomUserSurveyList = SurveyRoom.List(projectUserSurveyRoom.SalesOrderID);
                    DropDownData[] surveyRoomUserSurveyDropDownList = SurveyRoom.DropDownList(surveyRoomUserSurveyList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyRoomUserSurveyDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_USERSURVEY:
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"number\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "();}\" autofocus />";
                    break;
                case CMM.AdminFieldType.FIELD_SCREEN_NAME:
                    ScreenNames screenName = new ScreenNames(recordUniqueID);
                    DropDownData[] screenNameList = ScreenNames.DropDownList(screenName.ScreenNameGroupID);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(screenNameList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_VENDOR:
                    DropDownData[] vendorList = Vendor.DropDownList(null, "-- Choose Vendor --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(vendorList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_YEAR:
                    DropDownData[] yearList = CMM.List.YearDropDown();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(yearList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_PROJECTTYPE:
                    DropDownData[] projectTypeList = CMM.ProjectType.DropDownList("-- Project Type--");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(projectTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MONTH:
                    DropDownData[] monthList = CMM.List.MonthDropDown("-- Month--");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(monthList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MONTH_WITH_TBD:
                    DropDownData[] monthTBDList = CMM.List.MonthDropDown("TBD");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(monthTBDList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_LANGUAGE:
                    DropDownData[] languageList = CMM.List.Language();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(languageList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MEDIA_TYPE:
                    DropDownData[] mediatTypeList = CMM.List.MediaType();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(mediatTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_CONSOLIDATED_REPRT_TYPE:
                    DropDownData[] consolidateReportType = CMM.ConsolidatedReportType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(consolidateReportType, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_CONSOLIDATED_STATION:
                    Station[] consolidateStationList = Station.ConsolidatedList();
                    DropDownData[] consolidateStationDropDownList = Station.DropDownList(consolidateStationList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(consolidateStationDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_QUESTION_TYPE:
                    DropDownData[] questionTypeList = SurveyQuestionType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(questionTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_FORMAT:
                    DropDownData[] formatList = Format.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(formatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MEDIABASE_FORMAT:
                    DropDownData[] mediabaseFormatLIst = Mediabase.MediabaseFormat.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(mediabaseFormatLIst, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_RECORD_LABEL_GROUP:
                    DropDownData[] recordLabelGroupDropDownList = RecordLabelGroup.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(recordLabelGroupDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MEDIABASE_MARKET:
                    DropDownData[] mediabaseMarketList = MediabaseMarket.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(mediabaseMarketList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_MASTER_FORMAT:
                    DropDownData[] masterFormatList = MasterFormat.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(masterFormatList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_QUARTER:
                    DropDownData[] quarterList = CMM.List.DropDownList("QuarterList");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(quarterList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_RTF:
                    #region
                    editBox += "<div class=\"form-group\" id=\"oCreateExcelTable\">";
                    editBox += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"createExcelTable('prompt');\">Create Excel Table</button>";
                    editBox += "<br></div>";


                    editBox += "<div class=\"form-group\">";
                    editBox += "     <textarea id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" rows=\"10\" style=\"display: none\"> " + fieldValue + " </textarea>";
                    editBox += "</div>";
                    editBox += "<div class=\"form-group\">";
                    editBox += "     <div id=\"FieldValue" + field.FieldID + "_rtf\">" + fieldValue + "</div>";
                    editBox += "</div>";

                    editBox += "<script>";
                    editBox += "cmmTextEditor(\"#FieldValue" + field.FieldID + "\");";

                    editBox += " </script>" + System.Environment.NewLine;
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_KNOWLEDGE_BASE_RTF:
                    #region
                    //editBox += "<div class=\"form-group\" id=\"oCreateExcelTable\">";
//                    editBox += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"createExcelTable('prompt');\">Create Excel Table</button>";
  //                  editBox += "<br></div>";

                    editBox += "<div class=\"form-group\">";
                    editBox += "     <textarea id=\"FieldValue" + field.FieldID + "\" name=\"FieldValue\" rows=\"10\" style=\"display: none\"> " + fieldValue + " </textarea>";
                    editBox += "</div>";
                    editBox += "<div class=\"form-group\">";
                    editBox += "     <div id=\"FieldValue" + field.FieldID + "_rtf\">" + fieldValue + "</div>";
                    editBox += "</div>";
                    editBox += "<script>";
                    editBox += "cmmTextEditor(\"#FieldValue" + field.FieldID + "\");";
                    editBox += " </script>" + System.Environment.NewLine;
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_PERSONNEL:
                case CMM.AdminFieldType.FIELD_TYPE_OWNER:
                case CMM.AdminFieldType.FIELD_TYPE_STATION:
                case CMM.AdminFieldType.FIELD_TYPE_GSELECTOR_DB:
                case CMM.AdminFieldType.FIELD_TYPE_BREAKOUT:
                case CMM.AdminFieldType.FIELD_TYPE_ARTIST:
                    //sopecial search types
                    editBox += "<div class=\"form-group\">";
                    editBox += "<input name=\"SearchText" + field.FieldID + "\" class=\"form-control\" type=\"text\" id=\"SearchText" + field.FieldID + "\" size=\"50\" maxlength=\"100\" onkeyup=\"editFieldDataSearch(" + field.FieldID + "," + field.FieldTypeID + ", '" + recordUniqueID + "');\" autofocus placeholder=\"Search\" />";
                    editBox += "</div>";
                    editBox += "<div class=\"form-group\" id=\"edit-search-list-" + field.FieldID + "\"></div>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_MARKET:
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_RESPONSELIST:
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_BLOCK:
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_HEADER:
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_VALIDLANDING:
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_SESSIONS:
                case CMM.AdminFieldType.FIELD_TYPE_STATION_MEDIABASE:

                    //sopecial search types
                    editBox += "<div class=\"form-group\">";
                    editBox += "<input name=\"SearchText" + field.FieldID + "\" class=\"form-control\" type=\"text\" id=\"SearchText" + field.FieldID + "\" size=\"50\" maxlength=\"100\" onkeyup=\"editFieldDataSearchDropDown(" + field.FieldID + ");\" autofocus placeholder=\"Search\" />";
                    editBox += "</div>";
                    editBox += "<div class=\"form-group\" id=\"edit-search-list-" + field.FieldID + "\">" + BuildEditFormSearchDropDown(field.FieldTypeID, field.FieldID, recordUniqueID, fieldValue) + "</div>";

                    break;
                case CMM.AdminFieldType.FIELD_TYPE_PERCENTAGE:
                    editBox += "OOPS!  Contact Admin!  Field Type: " + field.FieldTypeID + " is not setup:  FieldName: " + field.FieldName;
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_DAY_OF_WEEK:
                    DropDownData[] dayOfWeekList = CMM.List.DayOfWeek();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(dayOfWeekList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_SURVEYQUESTION_MULTIPLE:
                    SurveyQuestion surveyQuestionMultiple = new SurveyQuestion(recordUniqueID);
                    Project multipleProject = new Project(surveyQuestionMultiple.ProjectID);
                    SalesOrder salesOrderMultiple = new SalesOrder(multipleProject.SalesOrderID);
                    SurveyQuestion[] surveyQuestionMultipleList = null;
                    DropDownData[] surveyQuestionList = null;
                    DropDownData[] qualiferSurveyQuestionDropDown = null;
                    if (multipleProject.FocusGroupMODGuide)
                    {
                        //we need to get qualifer id
                        int multipleQualifierProjectID = salesOrderMultiple.GetQualifierProjectID();
                        surveyQuestionMultipleList = SurveyQuestion.SurveyQuestionList(multipleQualifierProjectID);
                        qualiferSurveyQuestionDropDown = SurveyQuestion.DropDownList(surveyQuestionMultipleList, false, "Qualifier Questions");

                        surveyQuestionMultipleList = SurveyQuestion.SurveyQuestionList(surveyQuestionMultiple.ProjectID);
                        surveyQuestionList = SurveyQuestion.DropDownList(surveyQuestionMultipleList, false, "MOD Guide");
                        surveyQuestionList = Functions.Combine(qualiferSurveyQuestionDropDown, surveyQuestionList);
                    }
                    else
                    {
                        surveyQuestionMultipleList = SurveyQuestion.SurveyQuestionList(surveyQuestionMultiple.ProjectID);
                        surveyQuestionList = SurveyQuestion.DropDownList(surveyQuestionMultipleList, false);
                    }


                    string optionList = CMM.Functions.WriteOptionList(surveyQuestionList, "FieldValue", fieldValue, "checkbox");

                    //now add the conatiner
                    optionList = "<div class=\"text-left\"><div class=\"option_container\">" + optionList + "</div></div>";
                    editBox += optionList;
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUESTION_GROUP:
                    DropDownData[] surveyQuestionGroupList = SurveyQuestionGroup.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyQuestionGroupList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUESTION_GROUP_OPTION:
                    SurveyQuestion surveyQuestion = new SurveyQuestion(recordUniqueID);
                    DropDownData[] surveyQuestionGroupOptionList = SurveyQuestionGroupOption.DropDownList(surveyQuestion.SurveyQuestionGroupID);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyQuestionGroupOptionList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_TYPE:
                    Quintile.QuintileSetupType[] quintileSetupTypeList = Quintile.QuintileSetupType.List();
                    DropDownData[] quintileSetupTypeDropDownlist = CMM.Quintile.QuintileSetupType.DropDownList(quintileSetupTypeList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(quintileSetupTypeDropDownlist, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_YEAR:
                    Quintile.QuintileSetup[] quintileSetupYearList = Quintile.QuintileSetup.YearList();
                    DropDownData[] quintileSetupYearDropDownlist = CMM.Quintile.QuintileSetup.DropDownList(quintileSetupYearList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(quintileSetupYearDropDownlist, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUINTILE_SETUP_OMT:
                    Quintile.QuintileSetup[] quintileSetupOMTList = Quintile.QuintileSetup.OMTList();
                    DropDownData[] quintileSetupOMTDropDownlist = CMM.Quintile.QuintileSetup.DropDownList(quintileSetupOMTList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(quintileSetupOMTDropDownlist, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TALENT_GPS_PURPOSE_TYPE:
                    CMM.TalentGPSPurposeType[] talentGPSPurposeTypeList = TalentGPSPurposeType.List();
                    DropDownData[] talentGPSPurposeTypeDropDownList = CMM.TalentGPSPurposeType.DropDownList(talentGPSPurposeTypeList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(talentGPSPurposeTypeDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_REPORT_STATUS:
                    DropDownData[] reportStatusDropDownList = CMM.ReportStatus.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(reportStatusDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_RESPONSE_LIST_SEARCH_TYPE:
                    DropDownData[] responseListSearchTypeDropDown = CMM.ResponseListSearchType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(responseListSearchTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_REVIEW_GROUP_TYPE:
                    DropDownData[] stationReviewGroupTypeDropDown = CMM.StationReviewGroupType.DropDownList(0);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationReviewGroupTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_REVIEW_STATUS_TYPE:
                    // StationReview stationReview = new StationReview(recordUniqueID);

                    StationReviewStatusCodeType[] stationReviewStatusCodeTypeList = StationReviewStatusCodeType.List(1);
                    DropDownData[] stationReviewStatusCodeTypeDropDown = CMM.StationReviewStatusCodeType.DropDownList(stationReviewStatusCodeTypeList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationReviewStatusCodeTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_REVIEW_PROJECT_STATUS_TYPE:
                    CMM.Project stationReviewProjectStatusTypeProject = new Project(recordUniqueID);
                    StationReviewProjectStatusType[] stationReviewProjectStatusTypeList = StationReviewProjectStatusType.List(stationReviewProjectStatusTypeProject.StationReviewTypeID);

                    DropDownData[] stationReviewProjectStatusTypeDropDown = CMM.StationReviewProjectStatusType.DropDownList(stationReviewProjectStatusTypeList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationReviewProjectStatusTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_REVIEW_TYPE:
                    DropDownData[] stationReviewTypeDropDown = CMM.StationReviewType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationReviewTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_IHEARTMEDIA_PROGRAMMING_TYPE:
                    DropDownData[] iHeartMediaProgrammingTypeList = CMM.IHeartMediaProgrammingType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(iHeartMediaProgrammingTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_RATINGS_EMAIL_ALERT:
                    DropDownData[] ratingsEmailAlertTypeList = CMM.RatingsEmailAlertType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(ratingsEmailAlertTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_QUINTILE_NAME:
                    DropDownData[] quintileNameDropDownList = CMM.Quintile.QuintileName.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(quintileNameDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_APPLICATION:
                    CMM.CriticalMassMediaApp[] applicationList = CriticalMassMediaApp.List();
                    DropDownData[] applicationDropDownList = CMM.CriticalMassMediaApp.DropDownList(applicationList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(applicationDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_WEBSITE_TYPE:
                    DropDownData[] adminWebsiteDropDownList = CMM.AdminWebsite.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(adminWebsiteDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_KNOWLEDGE_BASE:
                    DropDownData[] knowledgeBaseList = CMM.KnowledgeBase.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(knowledgeBaseList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_HYPERLINK:
                    #region
                    editBox += "<input name=\"FieldValue\" class=\"form-control text-center\" id=\"FieldValue\" type=\"text\" value=\"" + fieldValue + "\" onkeypress=\"if (event.keyCode == 13){localProcessForm" + field.FieldID + "_" + recordUniqueID + "();}\" autofocus />";
                    break;
                #endregion
                case CMM.AdminFieldType.FIELD_TYPE_BIA_FORMAT:
                    DropDownData[] biaFormatList = BIAFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(biaFormatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_BIA_MARKET:
                    DropDownData[] biaMarketList = BIAMarket.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(biaMarketList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TAPSCAN_FORMAT:
                    DropDownData[] tapScanFormatList = TapScanFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tapScanFormatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TAPSCAN_MARKET:
                    DropDownData[] tapScanMarketList = TapScanMarket.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tapScanMarketList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TRITON_MARKET:
                    DropDownData[] tritonDropDownList = TritonMarket.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tritonDropDownList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_TRITON_FORMAT:
                    DropDownData[] tritonFormatDropDownList = TritonFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tritonFormatDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_NEW_SURVEY_BENGAL_QUESTION_TYPE:
                    DropDownData[] surveyBengalQuestionTypeList = CMM.SurveyBengalMasterQuestionType.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyBengalQuestionTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_NEW_SURVEY_BENGAL_RESPONSE_GROUP_TYPE:
                    DropDownData[] surveyBengalResponseGroupTypeList = CMM.SurveyBengalMasterResponseGroup.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyBengalResponseGroupTypeList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_ACTONE_FORMAT:
                    DropDownData[] actOneFormatList = ActOneFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(actOneFormatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_ACTONE_MARKET:
                    DropDownData[] actOneMarketList = ActOneMarket.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(actOneMarketList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_NIELSEN_FORMAT:
                    DropDownData[] nielsenFormatList = NielsenFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(nielsenFormatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_NIELSEN_MARKET:
                    DropDownData[] nielsenMarketList = NielsenMarket.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(nielsenMarketList, fieldValue);
                    editBox += "</select>";
                    break;

                case CMM.AdminFieldType.FIELD_TYPE_IHEART_FORMAT:
                    DropDownData[] iHeartFormatList = IHeartMediaFormat.DropDownList(null, "-- N/A --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(iHeartFormatList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_IHEART_MARKET:
                    DropDownData[] iHeartMarketList = IHeartMediaMarket.DropDownList(null, " -- N/A -- ");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(iHeartMarketList, fieldValue);
                    editBox += "</select>";
                    break;


                case CMM.AdminFieldType.FIELD_TYPE_STATION_MONITOR_TEMPLATE_GROUP:
                    DropDownData[] stationMonitorGroupDropDown = StationMonitorGroup.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationMonitorGroupDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_STATION_MONITOR_TYPE:
                    DropDownData[] stationMonitorTypeDropDown = StationMonitorType.DropDownList(null, "-- All --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(stationMonitorTypeDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_GENRE:
                    DropDownData[] genreDropDownList = Genre.DropDownList(null, "-- Select Genre --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(genreDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_GENRE_BROAD:
                    DropDownData[] genreBroadDropDownList = GenreBroad.DropDownList(null, "-- Select Broad Genre --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(genreBroadDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_SURVEY_STYLE:
                    DropDownData[] surveyStyleDropDown = SurveyStyle.DropDownList(null, "-- Select Survey Style --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(surveyStyleDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_NIELSEN_DIARY_TYPE:
                    DropDownData[] nielsenDiaryDropDown = NielsenPPMDiaryType.DropDownList(null, "-- Select Type --");
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(nielsenDiaryDropDown, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_MARKET_DIVISION:
                    DropDownData[] marketDivisionDropDownList = MarketDivision.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(marketDivisionDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FILE_TYPE_MARKET_REGION:
                    DropDownData[] marketRegionDropDownList = MarketRegion.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(marketRegionDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FILE_TYPE_SPORTS_LEAGUE:
                    DropDownData[] sportsLeagueDropDownList = SportsLeague.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(sportsLeagueDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FILE_TYPE_SPORTS_TEAM:
                    DropDownData[] sportsTeamDropDownList = SportsTeam.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(sportsTeamDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_GENRE_ANALYSIS_REPORT:
                    CMM.GenreAnalysisReport[] genreAnalysisReportTemplateList = CMM.GenreAnalysisReport.FullTemplateList();
                    DropDownData[] genreAnalysisReportList = GenreAnalysisReport.DropDownList(genreAnalysisReportTemplateList);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(genreAnalysisReportList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_IHEART_TREND_PDF_REQUEST_TYPE:
                    DropDownData[] iHeartTrendReportRequestTypeList = CMM.IHeartTrendReportRequestType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(iHeartTrendReportRequestTypeList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_TEXT_ALILGNMENT:
                    DropDownData[] textAlignmentDropDownList = CMM.TextAlignment.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(textAlignmentDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_ADMIN_COLOR:
                    DropDownData[] adminColorDropDownList = CMM.AdminColor.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(adminColorDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.MEDIA_MONITOR_FORMAT:
                    DropDownData[] mediaMonitorFormatDropDownList = MediaMonitorFormat.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(mediaMonitorFormatDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.TALLY_DAY_OF_WEEK:
                    DropDownData[] tallyDayOfWeekDropDownList = CMM.TallyDayPartDayOfWeek.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tallyDayOfWeekDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.TALLY_ESTIMATE_DEFINITION_TYPE:
                    DropDownData[] tallyEstimateDefinitionTypeDrownDownList = CMM.TallyEstimateDefintionDisplayType.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tallyEstimateDefinitionTypeDrownDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.TALLY_QUARTER_HOUR:
                    DropDownData[] tallyQuarterHourDropDownList = CMM.TallyDayPartQuarterHour.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(tallyQuarterHourDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.MEDIA_MONITOR_MARKET:
                    DropDownData[] mediaMonitorMarketDropDownList = MediaMonitorMarket.DropDownList(null);
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(mediaMonitorMarketDropDownList, fieldValue);
                    editBox += "</select>";
                    break;
                case CMM.AdminFieldType.FIELD_TYPE_DATE_MONTH_DAY_ONLY:
                    DropDownData[] monthDayOnlyList = CMM.MonthDay.DropDownList();
                    editBox += "<select name=\"FieldValue\" id=\"FieldValue\" class=\"form-select\">";
                    editBox += CMM.Functions.WriteDropDownList(monthDayOnlyList, fieldValue);
                    editBox += "</select>";
                    break;
            }

            return editBox;
        }
        #endregion

        /************************************************************************************************/

        /************************************************************************************************/
        public static string ValidateFieldData(AdminField field, string fieldValue)
        {
            string returnResponse = "";
            switch (field.FieldTypeID)
            {
                case AdminFieldType.FIELD_TYPE_NUMBER_INT:
                    #region
                    int checkValue = 0;
                    try
                    {
                        checkValue = Int32.Parse(fieldValue);
                    }
                    catch (FormatException)
                    {
                        returnResponse = JSON.jsonWrite(false, "Please enter a whole number, with no decimals or text");
                        return returnResponse;
                    }

                    //now let's check the range
                    if ((field.MinValue != 0) && (field.MaxValue != 0))
                    {
                        if ((checkValue < field.MinValue) || (checkValue > field.MaxValue))
                        {
                            returnResponse = JSON.jsonWrite(false, "Please enter a number between " + field.MinValue + " and " + field.MaxValue);
                            return returnResponse;
                        }
                    }

                    break;
                #endregion
                case AdminFieldType.FIELD_TYPE_TEXT_SINGLE_LINE:
                case AdminFieldType.FIELD_TYPE_TEXT_MAIN_TABLE:
                    #region
                    if (field.MaxCharacters != 0)
                    {
                        if (fieldValue.Length > field.MaxCharacters)
                        {
                            returnResponse = JSON.jsonWrite(false, "You entered " + field.MaxCharacters + " chars...Please keep it under " + field.MaxCharacters);
                            return returnResponse;
                        }

                    }
                    break;
                #endregion
                case AdminFieldType.FIELD_TYPE_TEXT_MULTI_LINE:
                    #region
                    if (field.MaxCharacters != 0)
                    {
                        if (fieldValue.Length > field.MaxCharacters)
                        {
                            returnResponse = JSON.jsonWrite(false, "You entered " + field.MaxCharacters + " chars...Please keep it under " + field.MaxCharacters);
                            return returnResponse;
                        }

                    }

                    #endregion
                    break;
                case AdminFieldType.FIELD_TYPE_MONEY:
                    #region
                    double checkMoneyValue = 0;
                    try
                    {
                        checkMoneyValue = Double.Parse(fieldValue);
                    }
                    catch (FormatException)
                    {
                        returnResponse = JSON.jsonWrite(false, "Please enter a numeric value");
                        return returnResponse;
                    }

                    //now let's check the range
                    if ((field.MinValue != 0) && (field.MaxValue != 0))
                    {
                        if ((checkMoneyValue < field.MinValue) || (checkMoneyValue > field.MaxValue))
                        {
                            returnResponse = JSON.jsonWrite(false, "Please enter a number between " + field.MinValue + " and " + field.MaxValue);
                            return returnResponse;
                        }
                    }

                    break;
                #endregion
                case AdminFieldType.FIELD_TYPE_EMAIL:
                    #region
                    bool validEmail = Functions.ValidEmailFormat(fieldValue);

                    if ((string.IsNullOrEmpty(fieldValue)) && (!field.RequiredField))
                    {
                        returnResponse = JSON.jsonWrite(true, "Email Blank");
                        return returnResponse;
                    }
                    if (!validEmail)

                    {
                        returnResponse = JSON.jsonWrite(false, "Email not in a valid format");
                        return returnResponse;
                    }
                    break;
                #endregion
                case AdminFieldType.FIELD_TYPE_PHONE:
                    #region
                    bool validPhone = Functions.ValidPhoneFormat(fieldValue);
                    if (!validPhone)

                    {
                        returnResponse = JSON.jsonWrite(false, "Phone is not in proper format");
                        return returnResponse;
                    }
                    break;
                    #endregion
            }

            returnResponse = JSON.jsonWrite(true, "succeess");
            return returnResponse;


        }
        /************************************************************************************************/



    }
    public class FieldDataRendering
    {
        public AdminField[] AdminFieldList = null;
        public AdminTable[] AdminTableList = null;

        public FieldDataRendering() 
        {
            this.AdminFieldList = CMM.AdminField.ListComplete();
            this.AdminTableList = CMM.AdminTable.List();

        }
    }
}
