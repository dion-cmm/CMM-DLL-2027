using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace CMM
{

    public class BIAFormat
    {

        #region
        public const int MasterTableID = 502;


        public int BIAFormatID = 0;
        public string BIAFormatName = "";
        public string BIAFormatSecondaryName = "";
        public string BIAFormatTertiaryName = "";

        public string AddedBy = "";
        public string DateAdded = null;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region

        public BIAFormat()
        {

        }
        public BIAFormat(int biaFormatID, bool showRecord = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "BIAFormat_Process";
                data.AddParam("@Type", "bia-format-information");
                data.AddParam("@BIAFormatID", biaFormatID);
                dt = data.GetData(true, "Format.LoadDAta");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("BIAFormatID", biaFormatID);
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

                this.BIAFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BIAFormatID"));
                this.BIAFormatName = DatabaseConnect.DataRowField(row, "BIAFormatName");
                this.BIAFormatSecondaryName = DatabaseConnect.DataRowField(row, "BIAFormatSecondaryName");
                this.BIAFormatTertiaryName = DatabaseConnect.DataRowField(row, "BIAFormatTertiaryName");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");

            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(BIAFormat.MasterTableID, fieldName, this.BIAFormatID, fieldValue, trackChanges);
        }
        public static string Update(int biaFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            BIAFormat bIAFormat = new BIAFormat(biaFormatID);
            bIAFormat.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.BIAFormatName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the format");
            }

            try
            {

                data.StoredProcedure = "BIAFormat_Process";
                data.AddParam("@Type", "bia-format-add");
                data.AddParam("@BIAFormatName", this.BIAFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.BIAFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.BIAFormatID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.BIAFormatID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Format");
            }

        }
        public static string Remove(int biaFormatID)
        {
            CMM.BIAFormat bIAFormat = new CMM.BIAFormat(biaFormatID);
            return bIAFormat.Remove();
        }
        public string Remove()
        {

            this.Update("RemovedBy", Functions.CurrentUser());
            this.Update("DateRemoved", "getdate()");

            
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static BIAFormat[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BIAFormat[] formatList = new BIAFormat[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "BIAFormat_Process";
                data.AddParam("@Type", "bia-format-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Format.Search");
                formatList = new BIAFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    formatList[counter] = new BIAFormat();
                    formatList[counter].LoadRecord(row);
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

            return formatList;

        }

        public string WriteFullName()
        {
            string formatName = this.BIAFormatName;

            if (!string.IsNullOrEmpty(this.BIAFormatSecondaryName))
            {
                formatName += " | " + this.BIAFormatSecondaryName;
            }

            if (!string.IsNullOrEmpty(this.BIAFormatTertiaryName))
            {
                formatName += " | " + this.BIAFormatTertiaryName;
            }

            return formatName;
        }
        public static CMM.BIAFormat Find(BIAFormat[] formatList, int biaFormatID)
        {
            CMM.BIAFormat format = new BIAFormat();
            format.BIAFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.BIAFormat checkFormat = formatList[counter];
                if (checkFormat.BIAFormatID == biaFormatID)
                {
                    return checkFormat;
                }
            }

            return format;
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
                fieldID = AdminField.GetFieldID(CMM.BIAFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.BIAFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static BIAFormat[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BIAFormat[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "BIAFormat_Process";
                data.AddParam("@Type", "bia-format-list");
                dt = data.GetData(true, "Format.List");
                theList = new BIAFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new BIAFormat();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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
        
        public static DropDownData[] DropDownList(BIAFormat[] formatList = null)
        {

            if (formatList == null)
            {
                formatList = BIAFormat.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[formatList.Length];

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = formatList[counter].BIAFormatID.ToString();
                dropDownList[counter].DropDownDescription = formatList[counter].BIAFormatName;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownList(BIAFormat[] labelList = null, string headerText = "")
        {
            if (labelList == null)
            {
                labelList = BIAFormat.List();
            }
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[labelList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[labelList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < labelList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = labelList[counter].BIAFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = labelList[counter].BIAFormatName;
                recordCounter++;
            }

            return dropDownList;

        }
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.BIAFormat(this.BIAFormatID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.BIAFormat(this.BIAFormatID, this.BIAFormatName, showHref, newPage);
            }
        }

      
        public Station[] StationList()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "BIAFormat_Process";
                data.AddParam("@Type", "bia-format-stationlist");
                data.AddParam("@BIAFormatID", this.BIAFormatID);
                dt = data.GetData(true, "Format.StationList");
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.StationList", Functions.WebsiteRootLocation());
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

        #endregion

    }//Format
    
}
