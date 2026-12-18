using System;
using System.Data;

namespace CMM
{
    public class EraType
    {

        #region
        private const int MasterTableID = 577;

        public int EraTypeID = 0;
        public string EraTypeName = "";
        public int StartYear = 0;
        public int EndYear = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public bool Is5YearScale = false;
        public bool Is10YearScale = false;
        public bool IsCustomYearScale = false;

        //for filtering
        public bool ValidRecord = false;
        public bool HasSongs = false; //used for Genrea Anlaysis
        public int ShowOrder = 9999;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public EraType(int EraTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "EraType(int)";

            try
            {

                data.StoredProcedure = "EraType_Process";
                data.AddParam("@Type", "era-type-information");
                data.AddParam("@EraTypeID", EraTypeID);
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
                log.AddNote("EraTypeID", EraTypeID);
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
        public EraType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.EraTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraTypeID", function));
                this.StartYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StartYear", function));
                this.EndYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EndYear", function));
                this.EraTypeName = DatabaseConnect.DataRowField(row, "EraTypeName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);

                this.Is5YearScale = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Is5YearScale", function));
                this.Is10YearScale = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Is10YearScale", function));
                this.IsCustomYearScale = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsCustomYearScale", function));
            }
            catch (Exception ex)
            {
                Log log = new Log("EraType.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EraType.MasterTableID, fieldName, this.EraTypeID, fieldValue, trackChanges);
        }
        public static string Update(int EraTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EraType EraType = new EraType(EraTypeID);
            EraType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EraType.Add()";

            try
            {

                data.StoredProcedure = "EraType_Process";
                data.AddParam("@Type", "era-type-add");
                data.AddParam("@EraTypeName", this.EraTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EraTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.EraTypeID.ToString());

        }
        public static string Remove(int eraTypeID)
        {
            EraType eraType = new EraType(eraTypeID);
            return eraType.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());


            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        #endregion
        #region

        public static EraType[] SetValidRecord(EraType[] eraTypeList, bool validStatus)
        {
            for (int counter = 0; counter < eraTypeList.Length; counter++)
            {
                EraType eraType = eraTypeList[counter];
                eraType.ValidRecord = validStatus;
            }

            return eraTypeList;
        }

        public static DropDownData[] DropDownList(EraType[] eraTypeList = null, string headerRow = "")
        {

            if (eraTypeList == null)
            {
                eraTypeList = EraType.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (eraTypeList != null)
            {
                dropDownList = new CMM.DropDownData[eraTypeList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Era Type --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < eraTypeList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = eraTypeList[counter].EraTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = eraTypeList[counter].EraTypeName;
                }
            }



            return dropDownList;
        }


        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.EraType(this.EraTypeID, caption);
            }
            else
            {
                return CMM.Links.EraType(this.EraTypeID);
            }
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
                fieldID = AdminField.GetFieldID(CMM.EraType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.EraTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static EraType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            EraType[] EraTypeList = null;
            string localFunction = "EraType.List";

            try
            {

                data.StoredProcedure = "EraType_Process";
                data.AddParam("@Type", "era-type-list");
                dt = data.GetData(true, "EraType.List");
                EraTypeList = new EraType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    EraTypeList[rowCounter] = new EraType();
                    EraTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return EraTypeList;
        }
        public static EraType Find(EraType[] EraTypeList, int EraTypeID)
        {
            EraType EraType = new EraType();

            for (int counter = 0; counter < EraTypeList.Length; counter++)
            {
                EraType checkEraType = EraTypeList[counter];
                if (checkEraType.EraTypeID == EraTypeID)
                {
                    return checkEraType;
                }
            }

            return EraType;
        }
        #endregion
    }

    public class EraTypeFormat
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 433;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int EraTypeFormatID = 0;
        public int EraTypeID = 0;
        public int MediabaseFormatID = 0;
        public string DateAdded = "";
        public string AddedBy = "";

        //for filtering
        public bool ValidRecord = false;
        #endregion

        #region
        public EraTypeFormat(int EraTypeFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "EraTypeFormat(int)";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-information");
                data.AddParam("@EraTypeFormatID", EraTypeFormatID);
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
        public EraTypeFormat()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "EraTypeFormat.LoadRecord(" + function + ")";
            try
            {
                this.EraTypeFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraTypeFormatID", localFunction));
                this.EraTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraTypeID", localFunction));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", localFunction));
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EraTypeFormat.MasterTableID, fieldName, this.EraTypeFormatID, fieldValue, trackChanges);
        }
        public static string Update(int EraTypeFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EraTypeFormat EraTypeFormat = new EraTypeFormat(EraTypeFormatID);
            EraTypeFormat.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EraTypeFormat.Add()";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-add");
                data.AddParam("@EraTypeID", this.EraTypeID);
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EraTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.EraTypeFormatID.ToString());

        }
        public static void Remove(int EraTypeFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EraTypeFormat.Add()";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-remove");
                data.AddParam("@EraTypeFormatID", EraTypeFormatID);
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
        public static void Remove(int EraTypeID, int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EraTypeFormat.Add()";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-remove");
                data.AddParam("@EraTypeID", EraTypeID);
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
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

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public static EraTypeFormat[] ListByMediabaseFormat(int mediabaseFormatID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            EraTypeFormat[] EraTypeFormatList = null;
            string localFunction = "EraTypeFormat.List";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-list-by-mediabaseformat");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                dt = data.GetData(true, localFunction);
                EraTypeFormatList = new EraTypeFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    EraTypeFormatList[rowCounter] = new EraTypeFormat();
                    EraTypeFormatList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return EraTypeFormatList;
        }
        public static EraTypeFormat[] ListByEraType(int EraTypeID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            EraTypeFormat[] EraTypeFormatList = null;
            string localFunction = "EraTypeFormat.ListByMediabaseEraType";

            try
            {

                data.StoredProcedure = "EraTypeFormat_Process";
                data.AddParam("@Type", "era-type-format-list-by-EraType");
                data.AddParam("@EraTypeID", EraTypeID);
                dt = data.GetData(true, localFunction);
                EraTypeFormatList = new EraTypeFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    EraTypeFormatList[rowCounter] = new EraTypeFormat();
                    EraTypeFormatList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return EraTypeFormatList;
        }

        #endregion
    }
}
