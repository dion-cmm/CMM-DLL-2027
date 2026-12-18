using CMM.TallyService;
using System;
using System.Data;

namespace CMM
{


    public class EmailTemplateVerbiage
    {
        #region

        public const int MasterTableID = 66;


        //db field names
        public int EmailTemplateVerbiageID = 0;
        public string Description = "";
        public string EmailSubject = "";
        public string EmailBody = "";
        //    public string TextMessage = "";
        //  public string PushNotificationMessage = "";
        public int ProductTypeID = 0;
        //  public string ProductType = "";
        public int EmailTemplateID = 0;
        public string DefaultEmailFrom = "";
        public string TemplateNotes = "";
        public string LastUsed = "";
        public int TimesUsed = 0;
        public int CriticalMassMediaAppID = 0;
        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;


        #endregion
        #region
        public EmailTemplateVerbiage() { }
        public EmailTemplateVerbiage(int emailTemplateVerbiageID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "default-text-information");
                data.AddParam("@EmailTemplateVerbiageID", emailTemplateVerbiageID);
                dt = data.GetData(true, "DefaultText()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("DefaultText()", Functions.WebsiteRootLocation());
                log.AddNote("EmailTemplateVerbiageID", EmailTemplateVerbiageID);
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


        public void LoadRecord(DataRow row)
        {
            try
            {
                this.EmailTemplateVerbiageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailTemplateVerbiageID"));
                this.Description = DatabaseConnect.DataRowField(row, "Description");
                this.EmailSubject = DatabaseConnect.DataRowField(row, "EmailSubject");
                this.EmailBody = DatabaseConnect.DataRowField(row, "EmailBody");
                this.EmailBody = CMM.Functions.cmm_text(this.EmailBody);
                //    this.TextMessage = DatabaseConnect.DataRowField(row, "TextMessageBody");
                this.DefaultEmailFrom = DatabaseConnect.DataRowField(row, "DefaultEmailFrom");
                //    this.PushNotificationMessage = DatabaseConnect.DataRowField(row, "PushNotificationMessage");
                this.ProductTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProductTypeID"));
                this.EmailTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailTemplateID"));
                this.TemplateNotes = DatabaseConnect.DataRowField(row, "TemplateNotes");
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed"));
                this.LastUsed = DatabaseConnect.DataRowField(row, "LastUsed");
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("DefaultText.LoadData", Functions.WebsiteRootLocation());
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
            CMM.Data.UpdateField(CMM.EmailTemplateVerbiage.MasterTableID, fieldName, this.EmailTemplateVerbiageID, fieldValue);
        }
        public static string Update(int EmailTemplateVerbiageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EmailTemplateVerbiage defaultText = new EmailTemplateVerbiage(EmailTemplateVerbiageID);
            defaultText.Update(fieldName, fieldValue, trackChanges);

            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Get(string fieldName)
        {
            return EmailTemplateVerbiage.Get(this.EmailTemplateID, fieldName);
        }
        public static string Get(int emailTemplateID, string fieldName)
        {
            EmailTemplateVerbiage temp = new EmailTemplateVerbiage();

            return CMM.Data.GetData(CMM.EmailTemplateVerbiage.MasterTableID, fieldName, emailTemplateID);
        }
        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.EmailTemplateVerbiage(this.EmailTemplateVerbiageID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.EmailTemplateVerbiage(this.EmailTemplateVerbiageID, this.Description, true, newPage);
            }
        }
        public string Preview()
        {
            string emailHTML = "";

            EmailTemplate template = new EmailTemplate(this.EmailTemplateID);
            emailHTML = template.TemplateText;
            emailHTML = Functions.cmm_replace(emailHTML, "[MESSAGE]", this.EmailBody);
            emailHTML = Functions.cmm_replace(emailHTML, "[YEAR]", Functions.GetYear());
            emailHTML = Functions.HTMLDecode(emailHTML);
            return emailHTML;

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.Description))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a description");
            }

            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "default-text-add");
                data.AddParam("@Description", this.Description);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EmailTemplateVerbiageID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.EmailTemplateVerbiageID > 0)
            {
                this.Update("EmailSubject", this.EmailSubject, false);
                this.Update("EmailBody", this.EmailBody, false);
                //      this.Update("TextMessageBody", this.TextMessage, false);
                //      this.Update("PushNotificationMessage", this.PushNotificationMessage, false);
                this.Update("ProductTypeID", this.ProductTypeID, false);
                this.Update("EmailTemplateID", this.EmailTemplateID, false);
                this.Update("DefaultEmailFrom", this.DefaultEmailFrom, false);
                return CMM.JSON.jsonWrite(true, this.EmailTemplateVerbiageID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Verbiage");
            }
        }
        public static string Remove(int defaultTextID)
        {
            CMM.EmailTemplateVerbiage defaultText = new CMM.EmailTemplateVerbiage(defaultTextID);
            return defaultText.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.EmailTemplateVerbiageID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this verbiage");
            }
            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "default-text-remove");
                data.AddParam("@EmailTemplateVerbiageID", this.EmailTemplateVerbiageID);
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
                fieldID = AdminField.GetFieldID(CMM.EmailTemplateVerbiage.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.EmailTemplateVerbiageID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static EmailTemplateVerbiage[] List(int productTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailTemplateVerbiage[] templates = new EmailTemplateVerbiage[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "default-text-list");
                data.AddParam("@ProductTypeID", productTypeID);
                dt = data.GetData(true, "DefaultText.List");
                templates = new EmailTemplateVerbiage[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templates[counter] = new EmailTemplateVerbiage();
                    templates[counter].LoadRecord(row);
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


        public static DropDownData[] DropDownListSendEmails()
        {
            CMM.EmailTemplateVerbiage[] templates = EmailTemplateVerbiage.List(0);

            for (int counter = 0; counter < templates.Length; counter++)
            {
                CMM.EmailTemplateVerbiage template = templates[counter];
                template.ValidRecord = false;

                if ((template.ProductTypeID == 7) || (template.ProductTypeID == 4))
                {
                    template.ValidRecord = true;
                }
            }
            templates = Array.FindAll(templates, x => x.ValidRecord == true);


            CMM.DropDownData[] dropDownList = new CMM.DropDownData[templates.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One -- ";

            for (int counter = 0; counter < templates.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = templates[counter].EmailTemplateVerbiageID.ToString();
                dropDownList[rowCounter].DropDownDescription = templates[counter].Description;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownList(int messageType)
        {
            CMM.EmailTemplateVerbiage[] templates = EmailTemplateVerbiage.List(messageType);
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[templates.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One -- ";

            for (int counter = 0; counter < templates.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = templates[counter].EmailTemplateVerbiageID.ToString();
                dropDownList[rowCounter].DropDownDescription = templates[counter].Description;
            }

            return dropDownList;

        }


        public void UpdateProjectManagerTags(Project project)
        {
            this.EmailBody = FocusGroupPlatform.UpdateProjectManagerTags(project, this.EmailBody);
            this.EmailSubject = FocusGroupPlatform.UpdateProjectManagerTags(project, this.EmailSubject);
        }


        public void UpdateFocusGroupMarketTags(SalesOrder salesOrder)
        {
            if (!salesOrder.MultiMarketProject)
            {
                Station station = new Station(salesOrder.StationID);
                Market market = new Market(station.MarketID);

                this.EmailBody = FocusGroupPlatform.UpdateMarketEmailTags(market, this.EmailBody);
                this.EmailSubject = FocusGroupPlatform.UpdateMarketEmailTags(market, this.EmailSubject);
            }


        }


        #endregion
    }

    
}
