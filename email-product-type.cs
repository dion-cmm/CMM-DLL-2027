using CMM.TallyService;
using System;
using System.Data;

namespace CMM
{
    

    public class EmailProductType
    {
        #region

        public const int INTRANET = 2;
        public const int CONNECT = 3;
        public const int FOCUS_GROUP = 4;
        public const int PORTAL = 5;

        //private int MasterTableID = 66;


        //db field namesEmail
        public int EmailProductTypeID = 0;
         public string EmailProductTypeName = "";
        public string FolderName = "";
        
        public int DefaultEmailTemplateID = 0;
         public string DefaultFrom = "";
         public string DefaultFromName = "";

        #endregion
        #region
        public EmailProductType() { }
        public EmailProductType(int emailProductTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "email-product-type-information");
                data.AddParam("@EmailProductTypeID", emailProductTypeID);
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
        public EmailProductType(string emailProductTypeName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "email-product-type-information-by-name");
                data.AddParam("@@EmailProductTypeName", emailProductTypeName);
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
                this.EmailProductTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailProductTypeID"));
                this.EmailProductTypeName = DatabaseConnect.DataRowField(row, "EmailProductTypeName");
                this.FolderName = DatabaseConnect.DataRowField(row, "FolderName");
                this.DefaultEmailTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DefaultEmailTemplateID"));
                this.DefaultFrom = DatabaseConnect.DataRowField(row, "DefaultFrom");
                this.DefaultFromName = DatabaseConnect.DataRowField(row, "DefaultFromName");
            }
            catch (Exception ex)
            {
                Log log = new Log("EmailProductType.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }        
        public static EmailProductType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailProductType[] templates = new EmailProductType[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "EmailTemplate_Process";
                data.AddParam("@Type", "email-product-type-list");
                dt = data.GetData(true, "EmailProductType.List");
                templates = new EmailProductType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templates[counter] = new EmailProductType();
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
        public static DropDownData[] DropDownList(EmailProductType[] emailProductList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[emailProductList.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One -- ";

            for (int counter = 0; counter < emailProductList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = emailProductList[counter].EmailProductTypeID.ToString();
                dropDownList[rowCounter].DropDownDescription = emailProductList[counter].EmailProductTypeName;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownList()
        {
            CMM.EmailProductType[] emailProductList = EmailProductType.List();
            return DropDownList(emailProductList);           
        }        
        #endregion
    }
}
