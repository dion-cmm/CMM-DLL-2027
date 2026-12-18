using System;
using System.Data;
namespace CMM
{
    public class Years
    {
        public const int MasterTableID = 242;

        #region                
        public int Year = 0;
        public bool ShowCalendars = false;
        public bool HideInWorkFlow = false;
        public bool HideProjects = false;
        public bool HideInCalendarOfDeliverables = false;
        public bool HideInGOST = false;
        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        public Years() { }
        public Years(int year)
        {
            string localFunction = "Year()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "Year_Process";
                data.AddParam("@Type", "year-information");
                data.AddParam("@Year", year);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.Year = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.ShowCalendars = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowCalendars"));
                this.HideInWorkFlow = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkFlow"));
                this.HideProjects = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideProjects"));
                this.HideInCalendarOfDeliverables = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInCalendarOfDeliverables"));
                this.HideInGOST = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInGOST"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Years.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {           

            //get the table ID
            CMM.AdminField adminField = new AdminField(Years.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(Years.MasterTableID, fieldName, CMM.Functions.cmm_cint(this.Year), fieldValue);            
        }
        public static string Update(int year, string fieldName, object fieldValue)
        {
            Years yearRecord = new Years(year);
            yearRecord.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "Years.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Year_Process";
                data.AddParam("@Type", "year-add");
                data.AddParam("@Year", this.Year);
                data.Execute();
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


        }

        public static string Add(int year)
        {
            if (year == 0)
            {
                return JSON.jsonWrite(false, "Enter Valid Year");
            }

            Years newYear = new Years();
            newYear.Year = year;
            newYear.Add();

            return JSON.jsonWrite(true, year.ToString());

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
                fieldID = AdminField.GetFieldID(CMM.Years.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.Year, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static Years[] List()
        {
            string localFunction = "Years.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Years[] yearList = new Years[0];

            try
            {
               
                data.StoredProcedure = "Year_Process";
                data.AddParam("@Type", "year-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                yearList = new Years[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    yearList[counter] = new Years();
                    yearList[counter].LoadRecord(row);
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

            return yearList;

        }
        public static Years[] ListWithProjects()
        {
            string localFunction = "Years.ListWithProjects()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Years[] yearList = new Years[0];

            try
            {

                data.StoredProcedure = "Year_Process";
                data.AddParam("@Type", "year-list-with-projects");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                yearList = new Years[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    yearList[counter] = new Years();
                    yearList[counter].LoadRecord(row);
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

            
            return yearList;

        }
        public static DropDownData[] DropDownList(Years[] yearList = null)
        {
            if (yearList == null)
            {
                yearList = List();
            }
            int rowCounter = 0;
            DropDownData[] dropDownList = new DropDownData[yearList.Length + 1];

            dropDownList[rowCounter] = new DropDownData();
            dropDownList[rowCounter].DropDownValue = "";
            dropDownList[rowCounter].DropDownDescription = "-- Select Year --";
            rowCounter++;

            for (int counter = 0; counter < yearList.Length; counter++)
            {
                Years year = yearList[counter];

                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = year.Year.ToString();
                dropDownList[rowCounter].DropDownDescription = year.Year.ToString();
                rowCounter++;
            }

            return dropDownList;

        }
        #endregion
    }
}
