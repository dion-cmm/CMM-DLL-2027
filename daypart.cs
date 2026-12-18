using System;
using System.Data;

namespace CMM
{
    public class DayPartGeneral
    {
        //this is for names like "Morning, Evenenings"

        /*************************************************************************/
        private const int MasterTableID = 339;
        /*************************************************************************/

        /*************************************************************************/
        public int DayPartGeneralID = 0;
         public string DayPartGeneralName = "";
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public DayPartGeneral() { }
        public DayPartGeneral(int dayPartGeneralID)
        {
            string localFunction = "DayPartGeneral(dayPartGeneralID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "DayPart_Process";
                data.AddParam("@Type", "day-part-general-information");
                data.AddParam("@DayPartGeneralID", dayPartGeneralID);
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
                log.AddNote("DayPartGeneralID", DayPartGeneralID);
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
            string localFunction = "DayPartGeneral.LoadRecord(" + function + ")";
            try
            {
                this.DayPartGeneralID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPartGeneralID", function));
                this.DayPartGeneralName = DatabaseConnect.DataRowField(row, "DayPartGeneralName", function);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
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
            string localFunction = "DayPartGeneral.Add()";

            if (string.IsNullOrEmpty(this.DayPartGeneralName))
            {
                return JSON.jsonWrite(false, "No Day Part Name");
            }

            try
            {

                data.StoredProcedure = "DayPart_Process";
                data.AddParam("@Type", "day-part-general-add");
                data.AddParam("@DayPartGeneralName", this.DayPartGeneralName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.DayPartGeneralID = data.NewID(true);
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


            return JSON.jsonWrite(true, this.DayPartGeneralID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(DayPartGeneral.MasterTableID, fieldName, this.DayPartGeneralID, fieldValue);
        }
        public static void Update(int dayPartGeneralID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            DayPartGeneral dayPartGeneral = new DayPartGeneral(dayPartGeneralID);
            dayPartGeneral.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());



            return JSON.jsonWrite(true, this.DayPartGeneralID.ToString());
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
                fieldID = AdminField.GetFieldID(CMM.DayPartGeneral.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.DayPartGeneralID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /*************************************************************************/
        public static DayPartGeneral[] List()
        {
            string localFunction = "DayPartGeneral.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            DayPartGeneral[] theList = new DayPartGeneral[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "DayPart_Process";
                data.AddParam("@Type", "day-part-general-list");
                dt = data.GetData(true, localFunction);
                theList = new DayPartGeneral[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new DayPartGeneral();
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

            DayPartGeneral[] theList = DayPartGeneral.List();
            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].DayPartGeneralID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].DayPartGeneralName;
                rowCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/

    }
}
