using System;
using System.Data;

namespace CMM
{

    public class KnowledgeBase
    {

        #region
        public const int MasterTableID = 26;


        public int KnowledgeBaseID = 0;
        public string Tags = "";
        public string Title = "";
        public string Article = "";
        public string AddedBy = "";
        public string DateAdded = "";
        public int ProductID = 0;
        public bool ProductUpdate = false;
        public string ChangeRequests = ""; //3.24.22 - 8090
        public int KnowledgeBaseType = 1; //2 is Bourbon

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion


        #region
        public KnowledgeBase()
        {

        }
        public KnowledgeBase(int articleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-information");
                data.AddParam("@ArticleID", articleID);
                dt = data.GetData(true, "KnowledgeBase()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("KnowledgeBase()", Functions.WebsiteRootLocation());
                log.AddNote("Format", articleID);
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
        #endregion


        #region

        private void LoadRecord(DataRow row)
        {

            try
            {

                this.KnowledgeBaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KnowledgeBaseID"));
                this.Tags = DatabaseConnect.DataRowField(row, "tags");
                this.Title = DatabaseConnect.DataRowField(row, "Title");
                this.Article = DatabaseConnect.DataRowField(row, "Article");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.ProductID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProductID"));
                this.ProductUpdate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProductUpdate"));
                this.ChangeRequests = DatabaseConnect.DataRowField(row, "ChangeRequests");
                this.KnowledgeBaseType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KnowledgeBaseType"));
            }
            catch (Exception ex)
            {
                Log log = new Log("KnowledgeBase.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.KnowledgeBase.MasterTableID, fieldName, this.KnowledgeBaseID, fieldValue, trackChanges);
        }
        public static string Update(int articleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            KnowledgeBase kb = new KnowledgeBase(articleID);
            kb.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.Article))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter some text");
            }

            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-add");
                data.AddParam("@tags", this.Tags);
                data.AddParam("@title", this.Title);
                data.AddParam("@article", this.Article);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.KnowledgeBaseID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.KnowledgeBaseID > 0)
            {
                this.Update("ProductID", this.ProductID);
                this.Update("ProductUpdate", this.ProductUpdate);
                this.Update("KnowledgeBaseType", this.KnowledgeBaseType);
                return CMM.JSON.jsonWrite(true, this.KnowledgeBaseID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Article");
            }

        }
        public static string Remove(int articleID)
        {
            CMM.KnowledgeBase kb = new CMM.KnowledgeBase(articleID);
            return kb.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.KnowledgeBaseID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this article");
            }
            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-remove");
                data.AddParam("@ArticleID", this.KnowledgeBaseID);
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
        public static KnowledgeBase[] Search(string searchText, int articleID, int knowledgeBaseType)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            KnowledgeBase[] searchList = new KnowledgeBase[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@ArticleID", articleID);
                data.AddParam("@KnowledgeBaseType", knowledgeBaseType);
                dt = data.GetData(true, "KnowledgeBase.Search");
                searchList = new KnowledgeBase[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    searchList[counter] = new KnowledgeBase();
                    searchList[counter].LoadRecord(row);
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

            return searchList;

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
                fieldID = AdminField.GetFieldID(CMM.KnowledgeBase.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.KnowledgeBaseID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static KnowledgeBase[] List(int knowledgeBaseType)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            KnowledgeBase[] kbList = new KnowledgeBase[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-list");
                data.AddParam("@KnowledgeBaseType", knowledgeBaseType);
                dt = data.GetData(true, "KnowledgeBase.List");
                kbList = new KnowledgeBase[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    kbList[counter] = new KnowledgeBase();
                    kbList[counter].LoadRecord(row);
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

            return kbList;

        }

        public static CMM.CriticalMassMediaApp[] CMMAppList(int articleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaApp[] appList = new CriticalMassMediaApp[0];
            int counter = 0;
            string localFunction = "KnowledgeBase.CMMAppList";
            try
            {

                data.StoredProcedure = "Knowledgebase_Processes";
                data.AddParam("@Type", "kb-application-list");
                data.AddParam("@ArticleID", articleID);
                dt = data.GetData(true, localFunction);
                appList = new CriticalMassMediaApp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    appList[counter] = new CriticalMassMediaApp();
                    appList[counter].LoadRecord(row, localFunction);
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

            return appList;

        }

        public static DropDownData[] DropDownList(int knowledgeBaseType = 1)
        {
            CMM.KnowledgeBase[] kbList = KnowledgeBase.List(knowledgeBaseType);
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[kbList.Length + 1];

            int recordCounter = 0;

            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "-- NONE -- ";
            recordCounter++;

            for (int counter = 0; counter < kbList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = kbList[counter].KnowledgeBaseID.ToString();
                dropDownList[recordCounter].DropDownDescription = kbList[counter].Title;
                recordCounter++;
            }

            return dropDownList;

        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.KnowledgeBase(this.KnowledgeBaseID, caption);
            }
            else
            {
                return CMM.Links.KnowledgeBase(this.KnowledgeBaseID, this.Title);
            }
        }

        #endregion

    }//Format
}