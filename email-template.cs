using CMM.TallyService;
using System;
using System.Data;

namespace CMM
{
  
    public class EmailTemplate
    {
       
        #region

        public const int MasterTableID = 67;
        
        //db field names
        public int EmailTemplateID = 0;
         public string Description = "";
        public string FileName = "";
        public int VersionAvailable = 0;
        public int ShowOrder = 0;
         public string TemplateText = "";
        public int ProductTypeID = 0;
         public string ProductType = "";
        public bool DoNotRemove = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion


        #region
        public EmailTemplate(){}
        public EmailTemplate(int emailTemplateID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "emailtemplate-information");
                data.AddParam("@EmailTemplateID", emailTemplateID);
                dt = data.GetData(true, "EmailTemplate.Load");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("EmailTemplate.Load", Functions.WebsiteRootLocation());
                log.AddNote("EmailTemplateID", emailTemplateID);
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

        public void LoadRecord(DataRow row, bool loadTemplateText = true)
        {
            //loadTemplateText is false for when importing lists

            try
            {
                this.EmailTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailTemplateID"));
                this.Description = DatabaseConnect.DataRowField(row, "Description");
                this.FileName = DatabaseConnect.DataRowField(row, "FileName");
                this.VersionAvailable = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VersionAvailable"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.ProductTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProductTypeID"));
                this.DoNotRemove = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DoNotRemove"));
                EmailProductType emailProductType = new EmailProductType(this.ProductTypeID);

                this.ProductType = emailProductType.EmailProductTypeName;


                if (loadTemplateText)
                {

                
                    this.TemplateText = Functions.GetEmailHTML(emailProductType.FolderName, this.FileName);
                }
               

            }
            catch (Exception ex)
            {
                Log log = new Log("EmailTemplate.LoadRecord", Functions.WebsiteRootLocation());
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
            CMM.Data.UpdateField(CMM.EmailTemplate.MasterTableID, fieldName, this.EmailTemplateID, fieldValue);
        }
        public static string Update(int emailTemplateID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EmailTemplate emailTemplate = new EmailTemplate(emailTemplateID);
            emailTemplate.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
       
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.Description))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a description");
            }

            if (string.IsNullOrEmpty(this.FileName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a file name");
            }

            try
            {
               
                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "emailtemplate-add");
                data.AddParam("@Description", this.Description);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EmailTemplateID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.EmailTemplateID > 0)
            {
                this.Update("FileName", this.FileName, false);
                this.Update("ProductTypeID", this.ProductTypeID, false);
                return CMM.JSON.jsonWrite(true, this.EmailTemplateID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Template");
            }
        }
        public static string Remove(int emailTemplateID)
        {
            CMM.EmailTemplate emailTemplate = new CMM.EmailTemplate(emailTemplateID);
            return emailTemplate.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.EmailTemplateID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this template");
            }

            if (this.DoNotRemove)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this template.  It's locked");
            }

            try
            {
               
                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "emailtemplate-remove");
                data.AddParam("@EmailTemplateID", this.EmailTemplateID);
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public static DropDownData[] DropDownList(EmailTemplate[] emailTemplateList = null, string headerText = "-- Select Template --")
        {
            DropDownData[] dropDownList = new DropDownData[0];
            int recordCounter = 0;

            if (emailTemplateList == null)
            {
                emailTemplateList = List();
            }

            dropDownList = new DropDownData[emailTemplateList.Length + 1];

            //add header
            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = headerText;
            recordCounter++;

            for (int counter = 0; counter < emailTemplateList.Length; counter++ )
            {
                EmailTemplate emailTemplate = emailTemplateList[counter];

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = emailTemplate.EmailTemplateID.ToString();
                dropDownList[recordCounter].DropDownDescription = emailTemplate.Description;
                recordCounter++;
            }

            return dropDownList;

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
                fieldID = AdminField.GetFieldID(CMM.EmailTemplate.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.EmailTemplateID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static EmailTemplate[] List(int productTypeID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailTemplate[] templates = new EmailTemplate[0];
            int counter = 0;
            try
            {
               
                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "emailtemplate-list");
                data.AddParam("@ProductTypeID", productTypeID);
                dt = data.GetData(true, "EmailTemplate.List");
                templates = new EmailTemplate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templates[counter] = new EmailTemplate();
                    templates[counter].LoadRecord(row, false);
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

            return templates;

        }
        public static DropDownData[] DropDownList(int productTypeID = 0)
        {
            CMM.EmailTemplate[] templates = EmailTemplate.List(productTypeID);
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[templates.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Select Template --";
            rowCounter++;

            for (int counter = 0; counter < templates.Length; counter++)
            {
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = templates[counter].EmailTemplateID.ToString();
                dropDownList[rowCounter].DropDownDescription = templates[counter].Description;
                rowCounter++;
            }

            return dropDownList;

        }

        #endregion
    }
   
    
}
