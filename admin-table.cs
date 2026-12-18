using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class AdminTable
    {
        //for updating
        /*************************************************************************/
        private const int MasterTableID = 12;
        /*************************************************************************/

        /*************************************************************************/
        public int TableID = 0;
        public string TableName = "";
        public string UniqueFieldID = "";
        public bool TrackChanges = false;
        public bool AllowAlerts = false;
        public string DateRemoved = "";
        public string RemovedBy = "";
        public string DateAdded = "";
        public string AddedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public AdminTable() { }
        public AdminTable(int tableID)
        {
            string localFunction = "AdminTable(tableID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-table-information");
                data.AddParam("@TableID", tableID);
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
                log.AddNote("TableID", tableID);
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
            try
            {
                this.TableID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TableID", function));
                this.TrackChanges = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackChanges", function));
                this.AllowAlerts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowAlerts", function));
                this.UniqueFieldID = DatabaseConnect.DataRowField(row, "UniqueFieldID", function);
                this.TableName = DatabaseConnect.DataRowField(row, "TableName", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("AdminTable.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.AdminTable.MasterTableID, fieldName, this.TableID, fieldValue, trackChanges);
        }
        public static string Update(int tableID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminTable table = new AdminTable(tableID);
            table.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.TableName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a table name");
            }

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-table-add");
                data.AddParam("@TableName", this.TableName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TableID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TableID > 0)
            {
                if (!string.IsNullOrEmpty(this.UniqueFieldID))
                {
                    this.Update("UniqueFieldID", this.UniqueFieldID);
                }
                return CMM.JSON.jsonWrite(true, this.TableID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Table");
            }

        }
        public static string Remove(int tableID)
        {
            CMM.AdminTable table = new CMM.AdminTable(tableID);
            return table.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.TableID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this table");
            }

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {
            this.Update("TableName", this.TableName);
            this.Update("UniqueFieldID", this.UniqueFieldID);
            this.Update("TrackChanges", CMM.Functions.CBoolToNumber(this.TrackChanges));
            this.Update("AllowAlerts", CMM.Functions.CBoolToNumber(this.AllowAlerts));

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string GetData(int uniqueID, string fieldName)
        {
            return Data.GetData(this, fieldName, uniqueID);
        }



        /*************************************************************************/

        /*************************************************************************/
        public static AdminTable Find(CMM.AdminTable[] tableList, int tableID)
        {
            for (int counter = 0; counter < tableList.Length; counter++)
            {
                CMM.AdminTable adminTable = tableList[counter];
                if (adminTable.TableID == tableID)
                {
                    return adminTable;
                }
            }

            CMM.AdminTable noAdminTable = new AdminTable();
            return noAdminTable;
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
                fieldID = AdminField.GetFieldID(CMM.AdminTable.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TableID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static AdminTable[] List()
        {
            string localFunction = "AdminTable.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminTable[] theList = new AdminTable[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-table-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminTable[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminTable();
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
        public static DropDownData[] DropDownList(AdminTable[] theList = null)
        {
            if (theList == null)
            {
                theList = AdminTable.List();
            }

            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One --";


            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].TableID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].TableName;
            }

            return dropDownList;

        }
        /*************************************************************************/


    }







}
