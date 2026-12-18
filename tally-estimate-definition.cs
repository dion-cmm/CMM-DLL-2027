using System;
using System.Data;

namespace CMM
{
    public class TallyEstimateDefinition
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 460;
        /*************************************************************************/



        public int TallyEstimateDefinitionID = 0;
        public string EstimateDefinitionCode = "";
        public string EstimateDefinitionDescription = "";
        public bool StandardDefinition = false;
        public bool HideRecord = false;
        public int DisplayFormat = 0;
        public bool TotalRecord = false;
        public string DisplayName = "";
        public int RoundToforAverage = 0;
        public bool AllowAverages = false;
        public string PPMNameFromFile = "";
        public bool HasWeeklyData = false;
        public bool SaveWeeklyData = false;

        public bool Diary = false;
        public bool PPM = false;
        public bool DMC = false;
        public bool NRD = false;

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
        public TallyEstimateDefinition(int tallyEstimateDefinitionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyEstimateDefinition(int)";

            try
            {
                data.StoredProcedure = "TallyEstimateDefinition_Process";
                data.AddParam("@Type", "tally-estimate-definition-information");
                data.AddParam("@TallyEstimateDefinitionID", tallyEstimateDefinitionID);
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
                log.AddNote("TallyEstimateDefinitionID", tallyEstimateDefinitionID);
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
        public TallyEstimateDefinition()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyEstimateDefinition.LoadRecord(" + function + ")";

            try
            {
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID", localFunction));
                this.EstimateDefinitionCode = DatabaseConnect.DataRowField(row, "EstimateDefinitionCode", localFunction);
                this.EstimateDefinitionDescription = DatabaseConnect.DataRowField(row, "EstimateDefinitionDescription", localFunction);
                this.StandardDefinition = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StandardDefinition", localFunction));
                this.DisplayName = DatabaseConnect.DataRowField(row, "DisplayName", localFunction);
                this.PPMNameFromFile = DatabaseConnect.DataRowField(row, "PPMNameFromFile", localFunction);


                this.Diary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Diary", localFunction));
                this.PPM = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PPM", localFunction));
                this.DMC = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DMC", localFunction));
                this.NRD = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NRD", localFunction));
                this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", localFunction));
                this.DisplayFormat = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DisplayFormat", localFunction));
                this.TotalRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TotalRecord", localFunction));
                this.RoundToforAverage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RoundToforAverage", localFunction));
                this.AllowAverages = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowAverages", localFunction));
                this.HasWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasWeeklyData", localFunction));
                this.SaveWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SaveWeeklyData", localFunction));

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
            CMM.Data.UpdateField(TallyEstimateDefinition.MasterTableID, fieldName, this.TallyEstimateDefinitionID, fieldValue, trackChanges);
        }
        public static string Update(int TallyEstimateDefinitionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyEstimateDefinition tallyEstimateDefinition = new TallyEstimateDefinition(TallyEstimateDefinitionID);
            tallyEstimateDefinition.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyEstimateDefinitionID)
        {
            TallyEstimateDefinition tallyEstimateDefinition = new TallyEstimateDefinition(tallyEstimateDefinitionID);
            return tallyEstimateDefinition.Remove();
        }
        public string Remove()
        {
            if (this.TallyEstimateDefinitionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this Definition");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyEstimateDefinition.Add()";

            if (string.IsNullOrEmpty(this.EstimateDefinitionCode))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a CODE");
            }

            if (string.IsNullOrEmpty(this.EstimateDefinitionDescription))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a DESCRIPTION");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyEstimateDefinition_Process";
                data.AddParam("@Type", "tally-estimate-definition-add");
                data.AddParam("@EstimateDefinitionCode", this.EstimateDefinitionCode);
                data.AddParam("@EstimateDefinitionDescription", this.EstimateDefinitionDescription);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyEstimateDefinitionID = data.NewID(true);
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

            if (this.TallyEstimateDefinitionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyEstimateDefinitionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion



        public static TallyEstimateDefinition Find(TallyEstimateDefinition[] tallyEstimateDefinitionList, int tallyEstimateDefinitionID)
        {
            TallyEstimateDefinition findTallyEstimateDefinition = new TallyEstimateDefinition();

            for (int counter = 0; counter < tallyEstimateDefinitionList.Length; counter++)
            {
                TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateDefinitionList[counter];
                if (tallyEstimateDefinition.TallyEstimateDefinitionID == tallyEstimateDefinitionID)
                {
                    return tallyEstimateDefinition;
                }
            }


            return findTallyEstimateDefinition;

        }
        public static TallyEstimateDefinition FindByPPMName(TallyEstimateDefinition[] tallyEstimateDefinitionList, string ppmName)
        {
            TallyEstimateDefinition findTallyEstimateDefinition = new TallyEstimateDefinition();

            ppmName = Functions.LowerCase(ppmName);

            for (int counter = 0; counter < tallyEstimateDefinitionList.Length; counter++)
            {
                TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateDefinitionList[counter];
                string checkPPMName = Functions.LowerCase(tallyEstimateDefinition.PPMNameFromFile);

                if (!string.IsNullOrEmpty(checkPPMName))
                {
                    if (checkPPMName == ppmName)
                    {
                        return tallyEstimateDefinition;
                    }
                }

            }


            return findTallyEstimateDefinition;

        }

        public static TallyEstimateDefinition FindByCode(TallyEstimateDefinition[] tallyEstimateDefinitionList, string definitionCode)
        {
            TallyEstimateDefinition findTallyEstimateDefinition = new TallyEstimateDefinition();

            definitionCode = Functions.LowerCase(definitionCode);

            for (int counter = 0; counter < tallyEstimateDefinitionList.Length; counter++)
            {
                TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateDefinitionList[counter];
                string checkCode = Functions.LowerCase(tallyEstimateDefinition.EstimateDefinitionCode);

                if (!string.IsNullOrEmpty(checkCode))
                {
                    if (checkCode == definitionCode)
                    {
                        return tallyEstimateDefinition;
                    }
                }

            }


            return findTallyEstimateDefinition;

        }
        #region
        public string GetDisplayName()
        {
            if (!string.IsNullOrEmpty(this.DisplayName))
            {
                return this.DisplayName;
            }

            //otherwise return the code
            return this.EstimateDefinitionCode;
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
                fieldID = AdminField.GetFieldID(CMM.TallyEstimateDefinition.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TallyEstimateDefinitionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TallyEstimateDefinition[] List()
        {
            string localFunction = "TallyEstimateDefinition.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyEstimateDefinition[] list = null;

            try
            {

                data.StoredProcedure = "TallyEstimateDefinition_Process";
                data.AddParam("@Type", "tally-estimate-definition-list");
                dt = data.GetData(true, localFunction);
                list = new TallyEstimateDefinition[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyEstimateDefinition();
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
        public static TallyEstimateDefinition[] ListStandard()
        {

            TallyEstimateDefinition[] list = ListByPPM();
            list = Array.FindAll(list, x => x.StandardDefinition == true);

            return list;
        }
        public static TallyEstimateDefinition[] ListNonStandard()
        {

            TallyEstimateDefinition[] list = ListByPPM();
            list = Array.FindAll(list, x => x.StandardDefinition == false);

            return list;
        }

        public static TallyEstimateDefinition[] ListByPPM()
        {
            TallyEstimateDefinition[] tallyEstimateDefinitionList = List();
            tallyEstimateDefinitionList = Array.FindAll(tallyEstimateDefinitionList, x => x.PPM == true);

            return tallyEstimateDefinitionList;
        }

        public static TallyEstimateDefinition[] SetValidRecordStatus(TallyEstimateDefinition[] estimateDefinitionList, bool validRecord)
        {
            for (int counter = 0; counter < estimateDefinitionList.Length; counter++)
            {
                estimateDefinitionList[counter].ValidRecord = validRecord;
            }

            return estimateDefinitionList;
        }
        #endregion
    }
}
