using System;
using System.Data;

namespace CMM
{
    public class AdminDataType
    {
        /*************************************************************************/
        private const int MasterTableID = 338;
        /*************************************************************************/

        /*************************************************************************/
        public int AdminDataTypeID = 0;
        public string AdminDataTypeName = "";
        /*************************************************************************/

        /*************************************************************************/
        public AdminDataType() { }
        public AdminDataType(int adminDataTypeID)
        {
            string localFunction = "AdminDataType(fieldTypeID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminDataType_Process";
                data.AddParam("@Type", "admin-data-type-information");
                data.AddParam("@AdminDataTypeID", adminDataTypeID);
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
                log.AddNote("AdminDataTypeID", adminDataTypeID);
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
            string localFunction = "AdminDataType.LoadRecord(" + function + ")";
            try
            {
                this.AdminDataTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminDataTypeID", function));
                this.AdminDataTypeName = DatabaseConnect.DataRowField(row, "AdminDataTypeName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "AdminDataType.Add()";

            if (string.IsNullOrEmpty(this.AdminDataTypeName))
            {
                return JSON.jsonWrite(false, "No Data Type");
            }

            try
            {

                data.StoredProcedure = "AdminDataType_Process";
                data.AddParam("@Type", "admin-data-type-add");
                data.AddParam("@AdminDataTypeName", this.AdminDataTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.AdminDataTypeID = data.NewID(true);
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


            return JSON.jsonWrite(true, this.AdminDataTypeID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(AdminDataType.MasterTableID, fieldName, this.AdminDataTypeID, fieldValue);
        }
        public static void Update(int adminDataTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminDataType adminDataType = new AdminDataType(adminDataTypeID);
            adminDataType.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/

        /*************************************************************************/
        public static AdminDataType[] List()
        {
            string localFunction = "AdminDataType.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminDataType[] theList = new AdminDataType[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminDataType_Process";
                data.AddParam("@Type", "admin-data-type-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminDataType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminDataType();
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
        public static DropDownData[] DropDownList()
        {

            AdminDataType[] theList = AdminDataType.List();
            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].AdminDataTypeID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].AdminDataTypeName;
                rowCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/

    }
}
