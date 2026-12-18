using System;
using System.Data;

namespace CMM
{
    public class TallyColumnStandard
    {
        /*************************************************************************/
        public const int MasterTableID = 489;
        /*************************************************************************/

        //fields setup
        /**********************************************************d***************/
        public int TallyColumnStandardID = 0;
        public string ColumnName = "";
        public string ColumnDataType = "";
        public string ExcelHeaderName = "";
        public int ShowOrder = 0;
        public bool DefaultColumn = false;
        public int ColumnWidth = 0;
        public string ExcelFieldType = "";
        //dion_delete_  public string ExcelFielName = "";
        public bool AllowSorting = false;
        public bool AllowSortAscendingDescending = false;
        public bool SortNumeric = false;


        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyColumnStandard() { }
        public TallyColumnStandard(int tallyColumnStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyColumnStandard(int)";
            try
            {
                data.StoredProcedure = "TallyColumnStandard_Process";
                data.AddParam("@Type", "tally-column-standard-information");
                data.AddParam("@TallyColumnStandardID", tallyColumnStandardID);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyColumnStandard.LoadRecord(" + function + ")";
            try
            {
                this.TallyColumnStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyColumnStandardID", localFunction));
                this.ColumnName = DatabaseConnect.DataRowField(row, "ColumnName", localFunction);
                this.ExcelHeaderName = DatabaseConnect.DataRowField(row, "ExcelHeaderName", localFunction);
                this.ColumnDataType = DatabaseConnect.DataRowField(row, "ColumnDataType", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DefaultColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultColumn", localFunction));
                this.AllowSorting = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowSorting", localFunction));
                this.AllowSortAscendingDescending = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowSortAscendingDescending", localFunction));
                this.SortNumeric = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortNumeric", localFunction));

                this.ColumnWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColumnWidth", localFunction));
                this.ExcelFieldType = DatabaseConnect.DataRowField(row, "ExcelFieldType", localFunction);

                //
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyColumnStandard.MasterTableID, fieldName, this.TallyColumnStandardID, fieldValue);
        }
        public static void Update(int tallyColumnStandardID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyColumnStandard tallyColumnStandard = new TallyColumnStandard(tallyColumnStandardID);
            tallyColumnStandard.Update(fieldName, fieldValue, trackChanges);
        }
        public string UpdateForm()
        {
            if (string.IsNullOrEmpty(this.ColumnName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter column name");
            }

            this.Update("ColumnName", this.ColumnName);
            this.Update("ColumnDataType", this.ColumnDataType);
            this.Update("DefaultColumn", this.DefaultColumn);
            this.Update("ColumnWidth", this.ColumnWidth);
            this.Update("ExcelFieldType", this.ExcelFieldType);
            this.Update("AllowSorting", this.AllowSorting);
            this.Update("AllowSortAscendingDescending", this.AllowSortAscendingDescending);
            this.Update("SortNumeric", this.SortNumeric) ;
            this.Update("ExcelHeaderName", this.ExcelHeaderName);
            return CMM.JSON.jsonWrite(true, "Success");

        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ColumnName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter column name");
            }


            try
            {
                data.StoredProcedure = "TallyColumnStandard_Process";
                data.AddParam("@Type", "tally-column-standard-add");
                data.AddParam("@ColumnName", this.ColumnName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyColumnStandardID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TallyColumnStandardID > 0)
            {
                if (!string.IsNullOrEmpty(this.ColumnDataType))
                {
                    this.Update("ColumnDataType", this.ColumnDataType);
                }
                this.Update("ColumnWidth", this.ColumnWidth);
                this.Update("ExcelFieldType", this.ExcelFieldType);
            }
            return CMM.JSON.jsonWrite(true, this.TallyColumnStandardID.ToString());
        }
       
        /*************************************************************************/
        public static string Remove(int tallyColumnStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyColumnStandard_Process";
                data.AddParam("@Type", "tally-column-standard-remove");
                data.AddParam("@TallyColumnStandardID", tallyColumnStandardID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyColumnStandard[] List( )
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyColumnStandard[] list = null;
            int counter = 0;
            string localFunction = "TallyColumnStandard.List()";

            try
            {
                data.StoredProcedure = "TallyColumnStandard_Process";
                data.AddParam("@Type", "tally-column-standard-list");
                dt = data.GetData(true, localFunction);
                list = new TallyColumnStandard[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyColumnStandard();
                    list[counter].LoadRecord(row, localFunction);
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
                //*****************************************************
                
                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string ReOrder(string tallyColumnStandardList)
        {
            string[] tallyColumnStandardArray = Functions.Split(tallyColumnStandardList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyColumnStandardArray.Length; counter++)
            {
                int tallyColumnStandardID = Functions.cmm_cint(tallyColumnStandardArray[counter]);
                if (tallyColumnStandardID > 0)
                {
                    showOrder++;
                    TallyColumnStandard.Update(tallyColumnStandardID, "ShowOrder", showOrder);
                }
            }
            return CMM.JSON.jsonWrite(true, "done");

        }
        /*************************************************************************/

        /*************************************************************************/
         public string GetExcelColumnName()
        {
            if (string.IsNullOrEmpty(this.ExcelHeaderName))
            {
                return this.ColumnName;
            }
            else
            {
                return this.ExcelHeaderName;
            }
        }
    }
}
