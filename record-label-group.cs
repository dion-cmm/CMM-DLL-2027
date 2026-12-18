using System;
using System.Data;

namespace CMM
{
    public class RecordLabelGroup
    {
        /**************************************************************************/
        public const int MasterTableID = 406;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int RecordLabelGroupID = 0;
        public string RecordLabelGroupName = "";
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;
        /**************************************************************************/

        /**************************************************************************/
        public bool ValidRecord = false;
        /**************************************************************************/

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        /**************************************************************************/
        public RecordLabelGroup()
        {

        }
        public RecordLabelGroup(int recordLabelGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "RecordLabelGroup()";
            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-group-information");
                data.AddParam("@RecordLabelGroupID", recordLabelGroupID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "RecordLabelGroup.LoadRecord(" + function + ")";
            try
            {

                this.RecordLabelGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelGroupID"));
                this.RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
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
            CMM.Data.UpdateField(RecordLabelGroup.MasterTableID, fieldName, this.RecordLabelGroupID, fieldValue, trackChanges);
        }
        public static string Update(int recordLabelGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            RecordLabelGroup recordLabelGroup = new RecordLabelGroup(recordLabelGroupID);
            recordLabelGroup.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-group-add");
                data.AddParam("@RecordLabelGroupName", this.RecordLabelGroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.RecordLabelGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.RecordLabelGroupID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.RecordLabelGroupID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record Label Group");
            }

        }
        public static string Remove(int recordLabelGroupID)
        {
            CMM.RecordLabelGroup recordLabelGroup = new CMM.RecordLabelGroup(recordLabelGroupID);
            return recordLabelGroup.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return "";
        }
        /**************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.RecordLabelGroup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.RecordLabelGroupID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /**************************************************************************/
        public static RecordLabelGroup[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabelGroup[] theList = null;
            int counter = 0;
            string localFunction = "RecordLabelGroup.List()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-group-list");
                dt = data.GetData(true, localFunction);
                theList = new RecordLabelGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new RecordLabelGroup();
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
        public static RecordLabelGroup[] Search(string searchText)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabelGroup[] theList = null;
            int counter = 0;
            string localFunction = "RecordLabelGroup.Search()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-group-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                theList = new RecordLabelGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new RecordLabelGroup();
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
        public static DropDownData[] DropDownList(RecordLabelGroup[] recordLabelGroupList = null)
        {

            if (recordLabelGroupList == null)
            {
                recordLabelGroupList = RecordLabelGroup.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[recordLabelGroupList.Length];

            for (int counter = 0; counter < recordLabelGroupList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = recordLabelGroupList[counter].RecordLabelGroupID.ToString();
                dropDownList[counter].DropDownDescription = recordLabelGroupList[counter].RecordLabelGroupName;
            }

            return dropDownList;

        }
        public static RecordLabelGroup[] CreateUniqueListFromRecordLabelList(RecordLabel[] recordLabelList)
        {
            RecordLabelGroup[] recordLabelGroups = new RecordLabelGroup[recordLabelList.Length];

            for (int counter = 0; counter < recordLabelGroups.Length; counter++)
            {
                recordLabelGroups[counter] = new RecordLabelGroup();
            }

            int newGroupRecord = 0;
            for (int labelCounter = 0; labelCounter < recordLabelList.Length; labelCounter++)
            {
                RecordLabel recordLabel = recordLabelList[labelCounter];

                bool recordFound = false;
                for (int groupCounter = 0; groupCounter < recordLabelGroups.Length; groupCounter++)
                {
                    RecordLabelGroup recordLabelGroup = recordLabelGroups[groupCounter];
                    if (recordLabelGroup.RecordLabelGroupID == recordLabel.RecordLabelGroupID)
                    {
                        recordFound = true;
                        break;
                    }
                }

                if (!recordFound)
                {
                    recordLabelGroups[newGroupRecord] = new RecordLabelGroup(recordLabel.RecordLabelGroupID);
                    recordLabelGroups[newGroupRecord].ValidRecord = true;
                    newGroupRecord++;
                }
            }

            recordLabelGroups = Array.FindAll(recordLabelGroups, x => x.ValidRecord == true);
            Array.Sort(recordLabelGroups, delegate (CMM.RecordLabelGroup x, CMM.RecordLabelGroup y) { return x.RecordLabelGroupName.CompareTo(y.RecordLabelGroupName); });

            return recordLabelGroups;

        }
        public static RecordLabelGroup Find(int recordLabelGroupID, RecordLabelGroup[] recordLabelGroupList)
        {
            RecordLabelGroup recordLabelGroup = new RecordLabelGroup();

            for (int counter = 0; counter < recordLabelGroupList.Length; counter++)
            {
                RecordLabelGroup checkRecordLabelGroup = recordLabelGroupList[counter];
                if (checkRecordLabelGroup.RecordLabelGroupID == recordLabelGroupID)
                {
                    return checkRecordLabelGroup;
                }
            }

            return recordLabelGroup;
        }
        /**************************************************************************/

        /**************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.RecordLabelGroup(this.RecordLabelGroupID, caption);
            }
            else
            {
                return CMM.Links.RecordLabelGroup(this.RecordLabelGroupID, this.RecordLabelGroupName);
            }
        }
        /**************************************************************************/
        #endregion

    }//RecordLabelGroup
}
