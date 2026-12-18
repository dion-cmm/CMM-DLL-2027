using System;
using System.Data;
namespace CMM
{
 
    public class GlobalSettings
    {

        #region
        public const int MasterTableID = 108;
        

        public int GlobalSettingID = 0;
        public string GlobalSettingName = "";
        public string GlobalSettingValue = "";
        public string GlobalSettingDescription = "";
        public bool SystemStatus = false;
        public string AddedBy = "";
        public string DateAdded = null;
        public string LastChangedDate = "";
        public string LastChangedBy = "";
        public int TimesLookedUp = 0;
        public string LastLookUpDate = "";
        public string SystemStatusNextRunDateTime = "";
        public string SystemStatusLastRunDateTime = "";
        public string SystemStatusLastCompletedDateTime = "";
        public int SystemStatusMinutesBetweenRunTimes = 0;
        public int CritcalMassMediaAppID = 0;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public GlobalSettings()
        {

        }
        public GlobalSettings(int globalSettingID, bool logCounter = true)
        {
            string localFunction = "GlobalSettings(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "GlobalSetting_Process";
                data.AddParam("@Type", "globalsetting-information-by-id");
                data.AddParam("@GlobalSettingID", globalSettingID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
                if (logCounter)
                {
                    UpdateCounter(GlobalSettingID);
                }
                
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("globalSettingID", globalSettingID);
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
        public GlobalSettings(string globalSettingName, bool logCounter = true)
        {
            string localFunction = "GlobalSettings(string)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "GlobalSetting_Process";
                data.AddParam("@Type", "globalsetting-information-by-name");
                data.AddParam("@GlobalSettingName", globalSettingName);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }

                if (logCounter)
                {
                    UpdateCounter(this.GlobalSettingID);
                }
                
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("globalSettingName", globalSettingName);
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
    
        public static void UpdateCounter(int globalSettingID)
        {
            string localFunction = "GlobalSettings.UpdateCounter";
            DatabaseConnect data = new DatabaseConnect();
         
            try
            {
                data.StoredProcedure = "GlobalSetting_Process";
                data.AddParam("@Type", "globalsetting-update-counter");
                data.AddParam("@GlobalSettingID", globalSettingID);
                data.Execute(true);
                
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("globalSettingID", globalSettingID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                
                data.Dispose();
            }
        }
        
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "GlobalSettings.LoadRecord()";
            try
            {

                this.GlobalSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GlobalSettingID", function));
                this.GlobalSettingName = DatabaseConnect.DataRowField(row, "GlobalSettingName", function);
                this.GlobalSettingValue = DatabaseConnect.DataRowField(row, "GlobalSettingValue", function);
                this.GlobalSettingDescription = DatabaseConnect.DataRowField(row, "GlobalSettingDescription", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.LastChangedDate = DatabaseConnect.DataRowField(row, "LastChangedDate", function);
                this.LastChangedBy = DatabaseConnect.DataRowField(row, "LastChangedBy", function);
                this.SystemStatus = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SystemStatus", function));
                this.TimesLookedUp = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesLookedUp", function));
                this.LastLookUpDate = DatabaseConnect.DataRowField(row, "LastLookUpDate", function);
                this.SystemStatusLastRunDateTime = DatabaseConnect.DataRowField(row, "SystemStatusLastRunDateTime", function);
                this.SystemStatusNextRunDateTime = DatabaseConnect.DataRowField(row, "SystemStatusNextRunDateTime", function);
                this.SystemStatusLastCompletedDateTime = DatabaseConnect.DataRowField(row, "SystemStatusLastCompletedDateTime", function);
                this.SystemStatusMinutesBetweenRunTimes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SystemStatusMinutesBetweenRunTimes", function));
                this.CritcalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CritcalMassMediaAppID", function));

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GlobalSettings.MasterTableID, fieldName, this.GlobalSettingID, fieldValue, trackChanges);
        }
        public static string Update(int globalSettingID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GlobalSettings temp = new GlobalSettings(globalSettingID);
            temp.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UpdateFormData()
        {
            this.Update("GlobalSettingValue", this.GlobalSettingValue);
            this.Update("LastChangedDate", "getdate()");
            this.Update("LastChangedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "done");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();            

            try
            {

                data.StoredProcedure = "GlobalSetting_Process";
                data.AddParam("@Type", "globalsetting-add");
                data.AddParam("@UserName", Functions.CurrentUser());
                this.GlobalSettingID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GlobalSettingID > 0)
            {
                this.Update("GlobalSettingName", this.GlobalSettingName);
                this.Update("GlobalSettingValue", this.GlobalSettingValue);
                this.Update("GlobalSettingDescription", this.GlobalSettingDescription);

                return CMM.JSON.jsonWrite(true, this.GlobalSettingID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Global Setting");
            }

        }
        
        public static string Remove(int globalSettingID)
        {
            CMM.GlobalSettings globalSetting = new CMM.GlobalSettings(globalSettingID);
            return globalSetting.Remove();
        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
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
                fieldID = AdminField.GetFieldID(CMM.GlobalSettings.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GlobalSettingID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static GlobalSettings[] List()
        {
            string localFunction = "GlobalSettings.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GlobalSettings[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "[GlobalSetting_Process]";
                data.AddParam("@Type", "globalsetting-list");
                dt = data.GetData(true, localFunction);
                theList = new GlobalSettings[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GlobalSettings();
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
        public static string GetValue(int globalSettingID)
        {
            GlobalSettings globalSetting = new GlobalSettings(globalSettingID);
            return globalSetting.GlobalSettingValue;
        }
        #endregion
    }
    
}	//namespcae CMM
                   
                   
                   
                   
                   
                   
                   
                   
                   
                   