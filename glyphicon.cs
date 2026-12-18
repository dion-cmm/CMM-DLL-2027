using System;
using System.Data;

namespace CMM
{
    public class Glyphicon
    {

        /*************************************************************************/
        public const int MasterTableID = 312;
        /*************************************************************************/

        /*************************************************************************/
        public int GlyphiconID = 0;
         public string GlyphiconName = "";
         public string GlyphiconClass = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public Glyphicon()
        {
        }
        public Glyphicon(int glyphiconID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "Glyphicon()";
            try
            {

                data.StoredProcedure = "AdminGlyphicon_Process";
                data.AddParam("@Type", "admin-glyphicon-information");
                data.AddParam("@GlyphiconID", glyphiconID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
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
        private void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.GlyphiconID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GlyphiconID", function));
                this.GlyphiconName = DatabaseConnect.DataRowField(row, "GlyphiconName", function);
                this.GlyphiconClass = DatabaseConnect.DataRowField(row, "GlyphiconClass", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);                
            }
            catch (Exception ex)
            {
                Log log = new Log("Glyphicon.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Glyphicon.MasterTableID, fieldName, this.GlyphiconID, fieldValue);
        }
        public static void Update(int glyphiconID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Glyphicon glyphicon = new Glyphicon(glyphiconID);
            glyphicon.Update(fieldName, fieldValue, trackChanges);            
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.GlyphiconName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name");
            }

            if (string.IsNullOrEmpty(this.GlyphiconName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a class");
            }

            try
            {

                data.StoredProcedure = "AdminGlyphicon_Process";
                data.AddParam("@Type", "admin-glyphicon-add");
                data.AddParam("@GlyphiconName", this.GlyphiconName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.GlyphiconID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GlyphiconID > 0)
            {

                this.Update("GlyphiconClass", this.GlyphiconClass);
                return CMM.JSON.jsonWrite(true, this.GlyphiconID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Glyphicon");
            }

        }
        public static string Remove(int glyphiconID)
        {
            CMM.Glyphicon glyphicon = new CMM.Glyphicon(glyphiconID);
            return glyphicon.Remove();
        }
         public string Remove()
        {
         
            if (this.GlyphiconID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this glyphicon");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.Glyphicon.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GlyphiconID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /*************************************************************************/
        public static Glyphicon[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Glyphicon[] list = null;
            int counter = 0;
            string localFunction = "Glyphicon.List";
            try
            {

                data.StoredProcedure = "AdminGlyphicon_Process";
                data.AddParam("@Type", "admin-glyphicon-list");
                dt = data.GetData(true, localFunction);
                list = new Glyphicon[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    //*****************************************************
                    //call the function to load the data into the fields
                    //*****************************************************
                    Glyphicon glyphicon = new Glyphicon();
                    glyphicon.LoadRecord(row, localFunction);
                    list[counter] = glyphicon;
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

            return list;
        }
         public string Example()
        {
            string example = "<span class=\"" + this.GlyphiconClass + "\"></span>";
            return example;
        }
        /*************************************************************************/

    }
}
