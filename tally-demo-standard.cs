using System;
using System.Data;

namespace CMM
{

    public class TallyDemoStandard
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 484;
        /*************************************************************************/

        public int TallyDemoStandardID = 0;
        public string DemoStandardName = "";
        public string ExcelName = "";
        public string PPMName = "";
        public bool HasWeeklyData = false;
        public bool SaveWeeklyData= false;
        public bool HasHispanic = false;
        public bool AllowDiary = false; //3.28.26

        public string IHeartTrendsName = "";
        public string AlternameName = "";

        public bool Verified = false;

        //Tally Options
        public bool TallyStandardDemo = false;


        //IAC Options
        #region
        public bool IACStandardDemo = false;
        public int IACGender = 0;
        public string IACEthnic = "";
        public int IACLowAge = 0;
        public int IACHighAge = 0;
        #endregion



        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public TallyDemoStandard(int tallyDemoStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDemoStandard(int)";

            try
            {
                data.StoredProcedure = "TallyDemoStandard_Process";
                data.AddParam("@Type", "tally-demo-standard-information");
                data.AddParam("@TallyDemoStandardID", tallyDemoStandardID);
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
                log.AddNote("TallyDemoStandardID", TallyDemoStandardID);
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
        public TallyDemoStandard()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyDemoStandard.LoadRecord(" + function + ")";

            try
            {
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID", localFunction));
                this.DemoStandardName = DatabaseConnect.DataRowField(row, "DemoStandardName", localFunction);
                this.ExcelName = DatabaseConnect.DataRowField(row, "ExcelName", localFunction);
                this.IHeartTrendsName = DatabaseConnect.DataRowField(row, "IHeartTrendsName", localFunction);
                this.AlternameName = DatabaseConnect.DataRowField(row, "AlternameName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.Verified = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Verified", localFunction));
                this.HasHispanic = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasHispanic", localFunction));
                this.AllowDiary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowDiary", localFunction));
                this.PPMName = DatabaseConnect.DataRowField(row, "PPMName", localFunction);
                this.HasWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasWeeklyData", localFunction));
                this.SaveWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SaveWeeklyData", localFunction));


                this.TallyStandardDemo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TallyStandardDemo", localFunction));

                //IAC
                this.IACStandardDemo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IACStandardDemo", localFunction));
                this.IACGender = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACGender", localFunction));
                this.IACEthnic = DatabaseConnect.DataRowField(row, "IACEthnic", localFunction);
                this.IACLowAge = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACLowAge", localFunction));
                this.IACHighAge = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACHighAge", localFunction));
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
            CMM.Data.UpdateField(TallyDemoStandard.MasterTableID, fieldName, this.TallyDemoStandardID, fieldValue, trackChanges);
        }
        public static string Update(int tallyDemoStandardID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(tallyDemoStandardID);
            tallyDemoStandard.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static string UpdateForm(int tallyDemoStandardID, string demoStandardName, string excelName, bool verified, bool hasWeeklyData, string ppmName, bool saveWeeklyData)
        {
            if (string.IsNullOrEmpty(demoStandardName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a name for the filter");
            }

            TallyDemoStandard.Update(tallyDemoStandardID, "DemoStandardName", demoStandardName);
            TallyDemoStandard.Update(tallyDemoStandardID, "ExcelName", excelName);
            TallyDemoStandard.Update(tallyDemoStandardID, "Verified", verified);
            TallyDemoStandard.Update(tallyDemoStandardID, "HasWeeklyData", hasWeeklyData);
            TallyDemoStandard.Update(tallyDemoStandardID, "SaveWeeklyData", saveWeeklyData);
            TallyDemoStandard.Update(tallyDemoStandardID, "PPMName", ppmName);
            return CMM.JSON.jsonWrite(true, tallyDemoStandardID.ToString());
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyDemoStandardID)
        {
            TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(tallyDemoStandardID);
            return tallyDemoStandard.Remove();
        }
         public string Remove()
        {
            if (this.TallyDemoStandardID == 0)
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
            string localFunction = "TallyDemoStandard.Add()";

            if (string.IsNullOrEmpty(this.DemoStandardName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name");
            }
         
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyDemoStandard_Process";
                data.AddParam("@Type", "tally-demo-standard-add");
                data.AddParam("@DemoStandardName", this.DemoStandardName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDemoStandardID = data.NewID(true);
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

            if (this.TallyDemoStandardID > 0)
            {

                return CMM.JSON.jsonWrite(true, this.TallyDemoStandardID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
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
                fieldID = AdminField.GetFieldID(CMM.TallyDemoStandard.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TallyDemoStandardID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        public static TallyDemoStandard FindByPPMName(CMM.TallyDemoStandard[] standardDemoList, string ppmName)
        {
            CMM.TallyDemoStandard findTallyDemoStandard = new TallyDemoStandard();

            ppmName = Functions.LowerCase(ppmName);

            for (int counter = 0; counter < standardDemoList.Length; counter++)
            {
                CMM.TallyDemoStandard checkTallyDemoStandard = standardDemoList[counter];

                string checkPPMName = Functions.LowerCase(checkTallyDemoStandard.PPMName);

                if (!string.IsNullOrEmpty(checkPPMName))
                {
                    if (ppmName == checkPPMName)
                    {
                        return checkTallyDemoStandard;
                    }
                }
            }

            return findTallyDemoStandard;
        }
        public static TallyDemoStandard Find(CMM.TallyDemoStandard[] standardDemoList, int  demoID)
        {
            CMM.TallyDemoStandard findTallyDemoStandard = new TallyDemoStandard();

            for (int counter = 0; counter < standardDemoList.Length; counter++)
            {
                CMM.TallyDemoStandard checkTallyDemoStandard = standardDemoList[counter];

                if (checkTallyDemoStandard.TallyDemoStandardID == demoID)
                {
                    return checkTallyDemoStandard;
                }
            }

            return findTallyDemoStandard;
        }
        public static TallyDemoStandard Find(CMM.TallyDemoStandard[] standardDemoList, string demoName)
        {
            CMM.TallyDemoStandard findTallyDemoStandard = new TallyDemoStandard();

            demoName = Functions.LowerCase(demoName);

            for (int counter = 0; counter < standardDemoList.Length; counter++)
            {
                CMM.TallyDemoStandard checkTallyDemoStandard = standardDemoList[counter];


                if (!string.IsNullOrEmpty(checkTallyDemoStandard.PPMName))
                {
                    string checkPPMName = Functions.LowerCase(checkTallyDemoStandard.PPMName);

                    if (demoName == checkPPMName)
                    {
                        return checkTallyDemoStandard;
                    }
                }

                if (!string.IsNullOrEmpty(checkTallyDemoStandard.DemoStandardName))
                {
                    string checkDemoStandardName = Functions.LowerCase(checkTallyDemoStandard.DemoStandardName);
                    if (demoName == checkDemoStandardName)
                    {
                        return checkTallyDemoStandard;
                    }
                }

                if (!string.IsNullOrEmpty(checkTallyDemoStandard.ExcelName))
                {
                    string checkExcelName = Functions.LowerCase(checkTallyDemoStandard.ExcelName);
                    if (demoName == checkExcelName)
                    {
                        return checkTallyDemoStandard;
                    }
                }

                if (!string.IsNullOrEmpty(checkTallyDemoStandard.AlternameName))
                {
                    string checkAlternatelName = Functions.LowerCase(checkTallyDemoStandard.AlternameName);
                    if (demoName == checkAlternatelName)
                    {
                        return checkTallyDemoStandard;
                    }
                }


                if ((demoName == "12  all adults") && (checkTallyDemoStandard.PPMName == "Persons 12+"))
                {
                    return checkTallyDemoStandard;
                }
            }

            return findTallyDemoStandard;
        }
        #endregion

        #region
        public static TallyDemoStandard[] DIONList()
        {
            string localFunction = "TallyDemoStandard.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDemoStandard[] list = null;

            try
            {

                data.StoredProcedure = "TallyDemoStandard_Process";
                data.AddParam("@Type", "tally-demo-standard-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDemoStandard();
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
        public static TallyDemoStandard[] CompleteList()
        {
            string localFunction = "TallyDemoStandard.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDemoStandard[] list = null;

            try
            {

                data.StoredProcedure = "TallyDemoStandard_Process";
                data.AddParam("@Type", "tally-demo-standard-complete-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandard[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDemoStandard();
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

        public static TallyDemoStandard[] IACDemoList()
        {
            TallyDemoStandard[] demoList = CompleteList();
            demoList = Array.FindAll(demoList, x => x.IACStandardDemo);
            return demoList;
        }
        public static TallyDemoStandard[] TallyDemoList()
        {
            TallyDemoStandard[] demoList = CompleteList();
            demoList = Array.FindAll(demoList, x => x.TallyStandardDemo);
            return demoList;
        }

        public static TallyDemoStandard[] SetValidRecordStatus(TallyDemoStandard[] demoList, bool validRecord)
        {
            for (int counter = 0; counter < demoList.Length; counter++)
            {
                demoList[counter].ValidRecord = validRecord;
            }

            return demoList;
        }


        public static DropDownData[] DropDownList(TallyDemoStandard[] TallyDemoStandardList = null, string headerRow = "")
        {

            if (TallyDemoStandardList == null)
            {
                TallyDemoStandardList = TallyDemoStandard.TallyDemoList();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (TallyDemoStandardList != null)
            {
                dropDownList = new CMM.DropDownData[TallyDemoStandardList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Select DayPart --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < TallyDemoStandardList.Length; counter++)
                {
                    CMM.TallyDemoStandard TallyDemoStandard = TallyDemoStandardList[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = TallyDemoStandard.TallyDemoStandardID.ToString();
                    dropDownList[recordCounter].DropDownDescription = TallyDemoStandard.DemoStandardName;
                }
            }

            return dropDownList;
        }



        #endregion
    }
}
