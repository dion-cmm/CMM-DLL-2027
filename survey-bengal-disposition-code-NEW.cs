using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalDispositionCode
    {
        /*************************************************************************/
        public const int MasterTableID = 661;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalDispositionCodeID = 0;
        public string DispositionCodeName = "";
        public string DispositionCodeDescription = "";
        public bool CompleteRecord = false;
        public bool CompleteRecordPaid = false;
        public bool PortalCheck = false;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //valid record
        public bool ValidRecord = false;

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public SurveyBengalDispositionCode()
        {
        }
        public SurveyBengalDispositionCode(int surveyDispositionCodeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalDispositionCode(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalDispositionCode_Process";
                data.AddParam("@Type", "survey-bengal-disposition-code-information");
                data.AddParam("@SurveyBengalDispositionCodeID", surveyDispositionCodeID);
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
            string localFunction = "SurveyBengalDispositionCode.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalDispositionCodeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalDispositionCodeID", localFunction));
                this.DispositionCodeName = DatabaseConnect.DataRowField(row, "DispositionCodeName", localFunction);
                this.DispositionCodeDescription = DatabaseConnect.DataRowField(row, "DispositionCodeDescription", localFunction);
                this.CompleteRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CompleteRecord", localFunction));
                this.CompleteRecordPaid = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CompleteRecordPaid", localFunction));
                this.PortalCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PortalCheck", localFunction));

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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // Add/Update/Remove
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyBengalDispositionCode.MasterTableID, fieldName, this.SurveyBengalDispositionCodeID, fieldValue);
        }
        public static void Update(int surveyDispositionCodeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalDispositionCode record = new SurveyBengalDispositionCode(surveyDispositionCodeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalDispositionCode_Process";
                data.AddParam("@Type", "survey-bengal-disposition-code-add");
                data.AddParam("@DispositionCodeName", this.DispositionCodeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalDispositionCodeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalDispositionCodeID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalDispositionCodeID.ToString());
        }
        public static string Remove(int surveyDispositionCodeID)
        {
            SurveyBengalDispositionCode record = new SurveyBengalDispositionCode(surveyDispositionCodeID);
            return record.Remove();
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // Get The Rendered Data
        /*************************************************************************/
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
                fieldID = AdminField.GetFieldID(SurveyBengalDispositionCode.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data and return
            //***************************************************************
            string renderedValue = RenderField(fieldID);

            return renderedValue;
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalDispositionCodeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }


        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        //List
        /*************************************************************************/
        public static CMM.SurveyBengalDispositionCode Find(SurveyBengalDispositionCode[] codeList, int surveyDispositionCodeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalDispositionCode checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalDispositionCodeID == surveyDispositionCodeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalDispositionCode dispositionCode = new SurveyBengalDispositionCode();
            dispositionCode.DispositionCodeName = "N/A";
            return dispositionCode;
        }
        public static SurveyBengalDispositionCode[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalDispositionCode[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalDispositionCode.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalDispositionCode_Process";
                data.AddParam("@Type", "survey-bengal-disposition-code-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalDispositionCode[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalDispositionCode();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static DropDownData[] DropDownList(SurveyBengalDispositionCode[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalDispositionCode.List();
            }


            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }


            for (int counter = 0; counter < list.Length; counter++)
            {
                SurveyBengalDispositionCode SurveyBengalDispositionCode = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalDispositionCode.SurveyBengalDispositionCodeID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalDispositionCode.DispositionCodeName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
