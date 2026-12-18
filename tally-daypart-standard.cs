using System;
using System.Data;

namespace CMM
{
    public class TallyDayPartStandard
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 480;
        /*************************************************************************/

        public int TallyDayPartStandardID = 0;
        public string DayPartStandardName = "";
        public int StartTallyDayPartDefinitionDayOfWeekID = 0;
        public int EndTallyDayPartDefinitionDayOfWeekID = 0;
        public int StartTallyDayPartQuarterHourID = 0;
        public int EndTallyDayPartQuarterHourID = 0;
        public int ShowOrder = 0;
        public bool Verified = false;
        public string DisplayName = "";
        public string PPMNameFromFile = "";
        public bool HasWeeklyData = false;
         public bool SaveWeeklyData = false;
        public bool MediaMonitor = false; //7.6.25
        public string MediaMonitorName = ""; //7.12.25
        public int MediaMonitorOrder = 0; //7.18.25

       
        //dion_delete public bool AllowDiary = false; //3.28.26

        public bool IAC = false; //8.19/25
        public int IACKeepNumBooks = 0; //11.5.25

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;
        public bool AddOverride = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public TallyDayPartStandard(int tallyDayPartStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDayPartStandard(int)";

            try
            {
                data.StoredProcedure = "[TallyDayPartStandard_Process]";
                data.AddParam("@Type", "tally-daypart-standard-information");
                data.AddParam("@TallyDayPartStandardID", tallyDayPartStandardID);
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
                log.AddNote("TallyDayPartStandardID", TallyDayPartStandardID);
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
        public TallyDayPartStandard()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyDayPartStandard.LoadRecord(" + function + ")";

            try
            {
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DayPartStandardName = DatabaseConnect.DataRowField(row, "DayPartStandardName", localFunction);
                this.DisplayName = DatabaseConnect.DataRowField(row, "DisplayName", localFunction);
                this.PPMNameFromFile = DatabaseConnect.DataRowField(row, "PPMNameFromFile", localFunction);
                this.StartTallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StartTallyDayPartDefinitionDayOfWeekID", localFunction));
                this.EndTallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EndTallyDayPartDefinitionDayOfWeekID", localFunction));
                this.StartTallyDayPartQuarterHourID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StartTallyDayPartQuarterHourID", localFunction));
                this.EndTallyDayPartQuarterHourID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EndTallyDayPartQuarterHourID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.Verified = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Verified", localFunction));
                this.HasWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasWeeklyData", localFunction));


                this.SaveWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SaveWeeklyData", localFunction));
                this.MediaMonitor = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitor", localFunction));
                this.MediaMonitorName = DatabaseConnect.DataRowField(row, "MediaMonitorName", localFunction);
                this.MediaMonitorOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorOrder", localFunction));

                this.IAC = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IAC", localFunction));
                this.IACKeepNumBooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACKeepNumBooks", localFunction));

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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyDayPartStandard.MasterTableID, fieldName, this.TallyDayPartStandardID, fieldValue, trackChanges);
        }
        public static string Update(int TallyDayPartStandardID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDayPartStandard tallyDataPullDayPartStandard = new TallyDayPartStandard(TallyDayPartStandardID);
            tallyDataPullDayPartStandard.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UpdateForm()
        {
            this.Update("DayPartStandardName", this.DayPartStandardName);
            this.Update("DisplayName", this.DisplayName);
            this.Update("HasWeeklyData", this.HasWeeklyData);
            this.Update("SaveWeeklyData", this.SaveWeeklyData);
            this.Update("Verified", this.Verified);
            this.Update("StartTallyDayPartDefinitionDayOfWeekID", this.StartTallyDayPartDefinitionDayOfWeekID);
            this.Update("EndTallyDayPartDefinitionDayOfWeekID", this.EndTallyDayPartDefinitionDayOfWeekID);
            this.Update("StartTallyDayPartQuarterHourID", this.StartTallyDayPartQuarterHourID);
            this.Update("EndTallyDayPartQuarterHourID", this.EndTallyDayPartQuarterHourID);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int TallyDayPartStandardID)
        {
            TallyDayPartStandard tallyDataPullDayPartStandard = new TallyDayPartStandard(TallyDayPartStandardID);
            return tallyDataPullDayPartStandard.Remove();
        }
        public string Remove()
        {
            if (this.TallyDayPartStandardID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this recod");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyDayPartStandard.Add()";

            if (string.IsNullOrEmpty(this.DayPartStandardName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name");
            }

            if (!this.AddOverride)
            {


                if ((this.StartTallyDayPartDefinitionDayOfWeekID == 0) || (this.EndTallyDayPartDefinitionDayOfWeekID == 0))
                {
                    return CMM.JSON.jsonWrite(false, "Please select a start and end day of week (if single day, make both the same)");
                }

                if (this.StartTallyDayPartDefinitionDayOfWeekID > this.EndTallyDayPartDefinitionDayOfWeekID)
                {
                    return CMM.JSON.jsonWrite(false, "Start Day Of Week can't be after End Day Of Week");
                }

                if ((this.StartTallyDayPartQuarterHourID == 0) || (this.EndTallyDayPartQuarterHourID == 0))
                {
                    return CMM.JSON.jsonWrite(false, "Please select a start and end quarter hour");
                }

                if (this.StartTallyDayPartQuarterHourID > this.EndTallyDayPartQuarterHourID)
                {
                    return CMM.JSON.jsonWrite(false, "Start Quarter Hour can't be after End Quarter Hour");
                }
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyDayPartStandard_Process";
                data.AddParam("@Type", "tally-daypart-standard-add");
                data.AddParam("@DayPartStandardName", this.DayPartStandardName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDayPartStandardID = data.NewID(true);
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

            if (this.TallyDayPartStandardID > 0)
            {
                this.Update("StartTallyDayPartDefinitionDayOfWeekID", this.StartTallyDayPartDefinitionDayOfWeekID);
                this.Update("EndTallyDayPartDefinitionDayOfWeekID", this.EndTallyDayPartDefinitionDayOfWeekID);
                this.Update("StartTallyDayPartQuarterHourID", this.StartTallyDayPartQuarterHourID);
                this.Update("EndTallyDayPartQuarterHourID", this.EndTallyDayPartQuarterHourID);

                return CMM.JSON.jsonWrite(true, this.TallyDayPartStandardID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        #endregion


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
                fieldID = AdminField.GetFieldID(CMM.TallyDayPartStandard.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TallyDayPartStandardID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        #region
        public static TallyDayPartStandard[] List()
        {
            string localFunction = "TallyDayPartStandard.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDayPartStandard[] list = null;

            try
            {

                data.StoredProcedure = "TallyDayPartStandard_Process";
                data.AddParam("@Type", "tally-daypart-standard-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDayPartStandard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDayPartStandard();
                    list[rowCounter].LoadRecord(row, localFunction);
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

            return list;
        }

        public static TallyDayPartStandard[] SetValidRecordStatus(TallyDayPartStandard[] tallyDaypartList, bool validRecord)
        {
            for (int counter = 0; counter < tallyDaypartList.Length; counter++)
            {
                tallyDaypartList[counter].ValidRecord = validRecord;
            }

            return tallyDaypartList;
        }
        public static DropDownData[] DropDownList(TallyDayPartStandard[] tallyDataPullDayPartStandardList = null, string headerRow = "")
        {

            if (tallyDataPullDayPartStandardList == null)
            {
                tallyDataPullDayPartStandardList = TallyDayPartStandard.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tallyDataPullDayPartStandardList != null)
            {
                dropDownList = new CMM.DropDownData[tallyDataPullDayPartStandardList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Select DayPart --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < tallyDataPullDayPartStandardList.Length; counter++)
                {
                    CMM.TallyDayPartStandard tallyDataPullDayPartStandard = tallyDataPullDayPartStandardList[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tallyDataPullDayPartStandard.TallyDayPartStandardID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tallyDataPullDayPartStandard.DayPartStandardName;
                }
            }

            return dropDownList;
        }


        public static TallyDayPartStandard Find(TallyDayPartStandard[] dayPartList, int dayPartID)
        {
            TallyDayPartStandard findDayPart = new TallyDayPartStandard();

            for (int counter = 0; counter < dayPartList.Length; counter++)
            {
                TallyDayPartStandard checkDayPart = dayPartList[counter];

                if (checkDayPart.TallyDayPartStandardID == dayPartID)
                {
                    return checkDayPart;
                }

            }


            return findDayPart;

        }


        public static TallyDayPartStandard FindByPPMName(TallyDayPartStandard[] dayPartList, string ppmName)
        {
            TallyDayPartStandard findDayPart = new TallyDayPartStandard();

            ppmName = Functions.LowerCase(ppmName);

            for (int counter = 0; counter < dayPartList.Length; counter++)
            {
                TallyDayPartStandard checkDayPart = dayPartList[counter];

                string checkPPMName = Functions.LowerCase(checkDayPart.PPMNameFromFile);

                if (!string.IsNullOrEmpty(checkPPMName))
                {
                    if (checkPPMName == ppmName)
                    {
                        return checkDayPart;
                    }
                }

            }


            return findDayPart;

        }



        #endregion
    }
    public class TallyDayPartDayOfWeek
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 458;
        /*************************************************************************/

        public int TallyDayPartDefinitionDayOfWeekID = 0;
        public string DayOfWeek = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int ShowOrder = 0;

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyDayPartDayOfWeek(int tallyDayPartDayOfWeekID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDayPartDayOfWeek(int)";

            try
            {
                data.StoredProcedure = "TallyDayPartDayOfWeek_Process";
                data.AddParam("@Type", "tally-daypart-dayofweek-information");
                data.AddParam("@TallyDayPartDayOfWeekID", tallyDayPartDayOfWeekID);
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
                log.AddNote("tallyDayPartDayOfWeekID", tallyDayPartDayOfWeekID);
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
        public TallyDayPartDayOfWeek()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyDayPartDayOfWeek.LoadRecord(" + function + ")";

            try
            {
                this.TallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartDefinitionDayOfWeekID", localFunction));
                this.DayOfWeek = DatabaseConnect.DataRowField(row, "DayOfWeek", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyDayPartDayOfWeek.MasterTableID, fieldName, this.TallyDayPartDefinitionDayOfWeekID, fieldValue, trackChanges);
        }
        public static string Update(int tallyDayPartDayOfWeekID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDayPartDayOfWeek tallyDayPartDayOfWeek = new TallyDayPartDayOfWeek(tallyDayPartDayOfWeekID);
            tallyDayPartDayOfWeek.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyDayPartDayOfWeekID)
        {
            TallyDayPartDayOfWeek tallyDayPartDayOfWeek = new TallyDayPartDayOfWeek(tallyDayPartDayOfWeekID);
            return tallyDayPartDayOfWeek.Remove();
        }
         public string Remove()
        {
            if (this.TallyDayPartDefinitionDayOfWeekID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this dayPartDayOfWeek");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyDayPartDayOfWeek.Add()";

            if (string.IsNullOrEmpty(this.DayOfWeek))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the day of week");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyDayPartDayOfWeek_Process";
                data.AddParam("@Type", "tally-daypart-dayofweek-add");
                data.AddParam("@DayOfWeek", this.DayOfWeek);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDayPartDefinitionDayOfWeekID = data.NewID(true);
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

            if (this.TallyDayPartDefinitionDayOfWeekID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyDayPartDefinitionDayOfWeekID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the day of the week");
            }


        }

        #endregion

        #region
        public static TallyDayPartDayOfWeek[] List()
        {
            string localFunction = "TallyDayPartDayOfWeek.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDayPartDayOfWeek[] list = null;

            try
            {

                data.StoredProcedure = "TallyDayPartDayOfWeek_Process";
                data.AddParam("@Type", "tally-daypart-dayofweek-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDayPartDayOfWeek[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDayPartDayOfWeek();
                    list[rowCounter].LoadRecord(row, localFunction);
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

            return list;
        }


        public static TallyDayPartDayOfWeek Find(TallyDayPartDayOfWeek[] tallyDayPartDayOfWeekList, int dayOfWeekID)
        {

            for (int counter = 0; counter < tallyDayPartDayOfWeekList.Length; counter++)
            {
                TallyDayPartDayOfWeek tallyDayPartDayOfWeek = tallyDayPartDayOfWeekList[counter];

                if (tallyDayPartDayOfWeek.TallyDayPartDefinitionDayOfWeekID == dayOfWeekID)
                {
                    return tallyDayPartDayOfWeek;
                }
            }


            TallyDayPartDayOfWeek noTallyDayPartDayOfWeek = new TallyDayPartDayOfWeek();


            return noTallyDayPartDayOfWeek;

        }


        public static TallyDayPartDayOfWeek Find(TallyDayPartDayOfWeek[] tallyDayPartDayOfWeekList, int nielsenyDayPartDayOfWeekID, string dayPartDayOfWeekName)
        {
            TallyDayPartDayOfWeek findTallyDayPartDayOfWeek = new TallyDayPartDayOfWeek();

            for (int counter = 0; counter < tallyDayPartDayOfWeekList.Length; counter++)
            {
                TallyDayPartDayOfWeek tallyDayPartDayOfWeek = tallyDayPartDayOfWeekList[counter];
                if (tallyDayPartDayOfWeek.DayOfWeek == dayPartDayOfWeekName)
                {
                    return tallyDayPartDayOfWeek;
                }
            }

            //if we get here we didn't find the dayPartDayOfWeek, so let's add it
            findTallyDayPartDayOfWeek.DayOfWeek = dayPartDayOfWeekName;
            findTallyDayPartDayOfWeek.Add();


            return findTallyDayPartDayOfWeek;

        }
        public static DropDownData[] DropDownList(TallyDayPartDayOfWeek[] tallyDayPartDayOfWeekList, string headerRow = "")
        {

            if (tallyDayPartDayOfWeekList == null)
            {
                tallyDayPartDayOfWeekList = TallyDayPartDayOfWeek.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tallyDayPartDayOfWeekList != null)
            {
                if (!string.IsNullOrEmpty(headerRow))
                {
                    dropDownList = new CMM.DropDownData[tallyDayPartDayOfWeekList.Length + 1];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerRow;
                    recordCounter++;
                }
                else
                {
                    dropDownList = new CMM.DropDownData[tallyDayPartDayOfWeekList.Length];
                }
                for (int counter = 0; counter < tallyDayPartDayOfWeekList.Length; counter++)
                {
                    CMM.TallyDayPartDayOfWeek tallyDayPartDayOfWeek = tallyDayPartDayOfWeekList[counter];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tallyDayPartDayOfWeek.TallyDayPartDefinitionDayOfWeekID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tallyDayPartDayOfWeek.DayOfWeek;
                    recordCounter++;
                }
            }

            return dropDownList;
        }




        #endregion
    }

    public class TallyDayPartQuarterHour
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 459;
        /*************************************************************************/

        public int TallyDayPartQuarterHourID = 0;
        public string QuarterHour = "";
        public string QuarterHourStartTime = "";
      //  public stringQuarterHourEndTime = "";
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyDayPartQuarterHour(int tallyDayPartQuarterHourID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "DayPartDefinitionQuarterHour(int)";

            try
            {
                data.StoredProcedure = "TallyDayPartQuarterHour_Process";
                data.AddParam("@Type", "tally-daypart-quarterhour-information");
                data.AddParam("@TallyDayPartQuarterHourID", tallyDayPartQuarterHourID);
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
                log.AddNote("tallyDayPartQuarterHourID", tallyDayPartQuarterHourID);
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
        public TallyDayPartQuarterHour()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "DayPartDefinitionQuarterHour.LoadRecord(" + function + ")";

            try
            {
                this.TallyDayPartQuarterHourID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartQuarterHourID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.QuarterHour = DatabaseConnect.DataRowField(row, "QuarterHour", localFunction);
                this.QuarterHourStartTime = DatabaseConnect.DataRowField(row, "QuarterHourStartTime", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyDayPartQuarterHour.MasterTableID, fieldName, this.TallyDayPartQuarterHourID, fieldValue, trackChanges);
        }
        public static string Update(int tallyDayPartQuarterHourID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDayPartQuarterHour tallyDayPartQuarterHour = new TallyDayPartQuarterHour(tallyDayPartQuarterHourID);
            tallyDayPartQuarterHour.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyDayPartQuarterHourID)
        {
            TallyDayPartQuarterHour tallyDayPartQuarterHour = new TallyDayPartQuarterHour(tallyDayPartQuarterHourID);
            return tallyDayPartQuarterHour.Remove();
        }
         public string Remove()
        {
            if (this.TallyDayPartQuarterHourID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this Quarter Hour");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyDayPartDefinitionQuarterHour.Add()";

            if (string.IsNullOrEmpty(this.QuarterHour))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for quarter hour");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyDayPartQuarterHour_Process";
                data.AddParam("@Type", "tally-daypart-quarterhour-add");
                data.AddParam("@QuarterHour", this.QuarterHour);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDayPartQuarterHourID = data.NewID(true);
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

            if (this.TallyDayPartQuarterHourID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyDayPartQuarterHourID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static TallyDayPartQuarterHour[] List()
        {
            string localFunction = "TallyDayPartDayOfWeek.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDayPartQuarterHour[] list = null;

            try
            {

                data.StoredProcedure = "TallyDayPartQuarterHour_Process";
                data.AddParam("@Type", "tally-daypart-quarterhour-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDayPartQuarterHour[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDayPartQuarterHour();
                    list[rowCounter].LoadRecord(row, localFunction);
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

            return list;
        }

        public static TallyDayPartDayOfWeek Find(TallyDayPartDayOfWeek[] tallyDayPartDayOfWeekList, int nielsenyDayPartDayOfWeekID, string dayPartDayOfWeekName)
        {
            TallyDayPartDayOfWeek findTallyDayPartDayOfWeek = new TallyDayPartDayOfWeek();

            for (int counter = 0; counter < tallyDayPartDayOfWeekList.Length; counter++)
            {
                TallyDayPartDayOfWeek tallyDayPartDayOfWeek = tallyDayPartDayOfWeekList[counter];
                if (tallyDayPartDayOfWeek.DayOfWeek == dayPartDayOfWeekName)
                {
                    return tallyDayPartDayOfWeek;
                }
            }

            //if we get here we didn't find the dayPartDayOfWeek, so let's add it
            findTallyDayPartDayOfWeek.DayOfWeek = dayPartDayOfWeekName;
            findTallyDayPartDayOfWeek.Add();


            return findTallyDayPartDayOfWeek;

        }
        public static DropDownData[] DropDownList(TallyDayPartQuarterHour[] tallyDayPartQuarterHourList, string headerRow = "")
        {

            if (tallyDayPartQuarterHourList == null)
            {
                tallyDayPartQuarterHourList = TallyDayPartQuarterHour.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tallyDayPartQuarterHourList != null)
            {
                if (!string.IsNullOrEmpty(headerRow))
                {
                    dropDownList = new CMM.DropDownData[tallyDayPartQuarterHourList.Length + 1];
                    
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerRow;
                    recordCounter++;
                }
                else
                {
                    dropDownList = new CMM.DropDownData[tallyDayPartQuarterHourList.Length];
                }
               


                for (int counter = 0; counter < tallyDayPartQuarterHourList.Length; counter++)
                {
                    CMM.TallyDayPartQuarterHour tallyDayPartQuarterHour = tallyDayPartQuarterHourList[counter];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tallyDayPartQuarterHour.TallyDayPartQuarterHourID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tallyDayPartQuarterHour.QuarterHourStartTime;
                    recordCounter++;
                }
            }

            return dropDownList;
        }

        public DateTime CreateDate()
        {

            string buildTime = "2/1/25 " + this.QuarterHourStartTime;

            DateTime dateTime = DateTime.Parse(buildTime);


            return dateTime;
        }

   


        #endregion
    }

   
}
