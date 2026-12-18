using System;
using System.Data;

namespace CMM
{
    public class RecordLabel
    {
        /**************************************************************************/
        public const int MasterTableID = 407;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int RecordLabelID = 0;
        public string RecordLabelName = "";
        public int RecordLabelGroupID = 0;
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;
        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        /**************************************************************************/
        public RecordLabel()
        {

        }
        public RecordLabel(int recordLabelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "RecordLabel()";
            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-information");
                data.AddParam("@RecordLabelID", recordLabelID);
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
            string localFunction = "RecordLabel.LoadRecord(" + function + ")";
            try
            {

                this.RecordLabelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelID"));
                this.RecordLabelGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelGroupID"));
                this.RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName");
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
            CMM.Data.UpdateField(RecordLabel.MasterTableID, fieldName, this.RecordLabelID, fieldValue, trackChanges);
        }
        public static string Update(int recordLabelID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            RecordLabel recordLabel = new RecordLabel(recordLabelID);
            recordLabel.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-add");
                data.AddParam("@RecordLabelName", this.RecordLabelName);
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
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record Label");
            }

        }
        public static string Remove(int recordLabelID)
        {
            CMM.RecordLabel recordLabel = new CMM.RecordLabel(recordLabelID);
            return recordLabel.Remove();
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
                fieldID = AdminField.GetFieldID(CMM.RecordLabel.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.RecordLabelID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /**************************************************************************/
        public static RecordLabel[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabel[] theList = null;
            int counter = 0;
            string localFunction = "RecordLabel.List()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-list");
                dt = data.GetData(true, localFunction);
                theList = new RecordLabel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new RecordLabel();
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
        public static RecordLabel[] Search(string searchText)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabel[] theList = null;
            int counter = 0;
            string localFunction = "RecordLabel.Search()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                theList = new RecordLabel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new RecordLabel();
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
        public static Song[] SongList(int recordLabelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song[] songList = null;
            int counter = 0;
            string localFunction = "RecordLabel.SongList()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-song-list");
                data.AddParam("@RecordLabelID", recordLabelID);
                dt = data.GetData(true, localFunction);
                songList = new Song[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    songList[counter] = new Song();
                    songList[counter].LoadRecord(row);
                    songList[counter].ArtistInformation = new Artist();
                    songList[counter].ArtistInformation.LoadRecord(row);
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
            return songList;
        }
        public static RecordLabel[] ListByRecordGroup(int recordLabelGroupID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RecordLabel[] theList = null;
            int counter = 0;
            string localFunction = "RecordLabel.ListByRecordGroup()";

            try
            {
                data.StoredProcedure = "RecordLabel_Process";
                data.AddParam("@Type", "record-label-information-list-by-group");
                data.AddParam("@RecordLabelGroupID", recordLabelGroupID);
                dt = data.GetData(true, localFunction);
                theList = new RecordLabel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new RecordLabel();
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
        public static DropDownData[] DropDownList(RecordLabel[] recordLabelList = null)
        {

            if (recordLabelList == null)
            {
                recordLabelList = RecordLabel.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[recordLabelList.Length];

            for (int counter = 0; counter < recordLabelList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = recordLabelList[counter].RecordLabelID.ToString();
                dropDownList[counter].DropDownDescription = recordLabelList[counter].RecordLabelName;
            }

            return dropDownList;

        }
        public static RecordLabel Find(int recordLabelID, RecordLabel[] recordLabelList)
        {
            RecordLabel recordLabel = new RecordLabel();

            for (int counter = 0; counter < recordLabelList.Length; counter++)
            {
                RecordLabel checkRecordLabel = recordLabelList[counter];
                if (checkRecordLabel.RecordLabelID == recordLabelID)
                {
                    return checkRecordLabel;
                }
            }

            return recordLabel;
        }
        /**************************************************************************/

        /**************************************************************************/
        public static RecordLabel[] CompbineRecordLabelList(RecordLabel[] recordLabelList1, RecordLabel[] recordLabelList2)
        {
            int totalRecords = recordLabelList1.Length + recordLabelList2.Length;
            RecordLabel[] finalRecordLabelList = new RecordLabel[totalRecords];
            for (int counter = 0; counter < finalRecordLabelList.Length; counter++)
            {
                finalRecordLabelList[counter] = new RecordLabel();
            }

            int finalLabelCounter = 0;
            for (int counter = 0; counter < recordLabelList1.Length; counter++)
            {
                RecordLabel recordLabel = recordLabelList1[counter];
                finalRecordLabelList[finalLabelCounter] = recordLabel;
                finalRecordLabelList[finalLabelCounter].ValidRecord = true;
                finalLabelCounter++;
            }

            for (int counter = 0; counter < recordLabelList2.Length; counter++)
            {
                RecordLabel recordLabel = recordLabelList2[counter];

                bool recordFound = false;

                for (int counter2 = 0; counter2 < finalRecordLabelList.Length; counter2++)
                {
                    RecordLabel recordLabelFinal = finalRecordLabelList[counter2];

                    if (recordLabelFinal.RecordLabelID == recordLabel.RecordLabelID)
                    {
                        recordFound = true;
                        break;
                    }
                }

                if (!recordFound)
                {
                    finalRecordLabelList[finalLabelCounter] = recordLabel;
                    finalRecordLabelList[finalLabelCounter].ValidRecord = true;
                    finalLabelCounter++;
                }
            }


            finalRecordLabelList = Array.FindAll(finalRecordLabelList, x => x.ValidRecord == true);
            Array.Sort(finalRecordLabelList, delegate (CMM.RecordLabel x, CMM.RecordLabel y) { return x.RecordLabelName.CompareTo(y.RecordLabelName); });


            return finalRecordLabelList;
        }
        /**************************************************************************/

        /**************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.RecordLabel(this.RecordLabelID, caption);
            }
            else
            {
                return CMM.Links.RecordLabel(this.RecordLabelID, this.RecordLabelName);
            }
        }
        /**************************************************************************/

        #endregion
    }

}
