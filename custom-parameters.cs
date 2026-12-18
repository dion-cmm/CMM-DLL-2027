using System;
using System.Data;

namespace CMM
{
    public class CustomParam
    {
        #region
        private int MasterTableID = 51;



        public int SurveyQuestionParamID = 0;
        public int SurveyQuestionID = 0;
        public int ParamTypeID = 0;
         public string ParamName = "";
         public string ParamValue = "";
         public string SpanishParamValue = "";
        public int ParamSurveyQuestionID = 0;
        public int SurveyQuestionResponseID = 0;
        public int ShowOrder = 0;
        public bool Param_FilterOption = false;

        //for copying
        public int TempCopySurveyQuestionParamID = 0;

        #endregion

        public CustomParam()
        {

        }
        public CustomParam(int surveyQuestionParamID)
        {
            LoadRecord(surveyQuestionParamID);
        }
        public void LoadRecord(int surveyQuestionParamID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyCustomParams_Process";
                data.AddParam("@Type", "surveyparams-information");
                data.AddParam("@SurveyQuestionParamID", surveyQuestionParamID);
                dt = data.GetData(true, "Function: ResearchFMParams.LoadRecord");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    //this will make sure it breaks out after the first one
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("@SurveyQuestionParamID", surveyQuestionParamID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
            return;
        }
        public void LoadRecord(DataRow row)
        {
            //------------------------------------------------------------------------------------------------------------
            //This is a one stop function that pulls in a data row full of field information and returns 
            //the data
            //------------------------------------------------------------------------------------------------------------

            try
            {
                this.SurveyQuestionParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionParamID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.ParamTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ParamTypeID"));
                this.ParamName = DatabaseConnect.DataRowField(row, "ParamName");
                this.ParamValue = DatabaseConnect.DataRowField(row, "ParamValue");
                this.SpanishParamValue = DatabaseConnect.DataRowField(row, "SpanishParamValue");
                this.ParamSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ParamSurveyQuestionID"));
                this.SurveyQuestionResponseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionResponseID"));
                this.Param_FilterOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_FilterOption"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));

                //if the spanish is blank, then automatically update it to the english version
                //                if (string.IsNullOrEmpty(this.SpanishParamValue))
                //              {
                //                this.SpanishParamValue = this.ParamValue;
                //          }
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("ResearchFMParams.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Remove()
        {
            CustomParam.Remove(this.SurveyQuestionParamID);

        }
        public static void Remove(int surveyQuestionParamID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyCustomParams_Process";
                data.AddParam("@Type", "surveyparams-remove");
                data.AddParam("@SurveyQuestionParamID", surveyQuestionParamID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.Remove", Functions.WebsiteRootLocation());
                log.AddNote("@SurveyQuestionParamID", surveyQuestionParamID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void UpdateField(int surveyQuestionParamID, string fieldName, object fieldValue)
        {
            CMM.CustomParam temp = new CustomParam();
            CMM.Data.UpdateField(temp.MasterTableID, fieldName, surveyQuestionParamID, fieldValue);
        }
        public void Update()
        {
            //this will update all the fields in the record

            //first let's get a copy of the record so we can compare answers and see what we
            //really need to update
            CustomParam copyParam = new CustomParam(this.SurveyQuestionParamID);

            //if it's a QUESTION then we wan to blank out the text
            if (this.ParamTypeID == 2)
            {
                this.ParamValue = "";
                this.SpanishParamValue = "";
            }
            else
            {
                this.ParamSurveyQuestionID = 0;
            }

            //see if ParamTypeID is diff
            if (copyParam.ParamTypeID != this.ParamTypeID)
            {
                CustomParam.UpdateField(this.SurveyQuestionParamID, "ParamTypeID", this.ParamTypeID);
            }

            //see if ParamValue is diff
            if (copyParam.ParamName != this.ParamName)
            {
                CustomParam.UpdateField(this.SurveyQuestionParamID, "ParamName", this.ParamName);
            }

            //see if ParamValue is diff
            if (copyParam.ParamValue != this.ParamValue)
            {
                CustomParam.UpdateField(this.SurveyQuestionParamID, "ParamValue", this.ParamValue);
            }

            //see if SpanishParamValue is diff
            if (copyParam.SpanishParamValue != this.SpanishParamValue)
            {
                CustomParam.UpdateField(this.SurveyQuestionParamID, "SpanishParamValue", this.SpanishParamValue);
            }

            //see if SpanishParamValue is diff
            if (copyParam.ParamSurveyQuestionID != this.ParamSurveyQuestionID)
            {
                CustomParam.UpdateField(this.SurveyQuestionParamID, "ParamSurveyQuestionID", this.ParamSurveyQuestionID);
            }

        }
        public void Add()
        {

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyCustomParams_Process";
                data.AddParam("@Type", "surveyparams-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@ParamName", this.ParamName);
                data.AddParam("@ParamTypeID", this.ParamTypeID);
                data.AddParam("@ParamValue", this.ParamValue);
                data.AddParam("@ParamSurveyQuestionID", this.ParamSurveyQuestionID);
                data.AddParam("@SurveyQuestionResponseID", this.SurveyQuestionResponseID);
                data.AddParam("@SpanishParamValue", this.SpanishParamValue);
                data.AddParam("@ShowOrder", 999);
                this.ParamSurveyQuestionID = data.NewID(true);
           }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMParams.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static int Copy(int surveyQuestionParamID)
        {
            int newSurveyQuestionParamID = 0;

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyCustomParams_Process";
                data.AddParam("@Type", "surveyparams-copy");
                data.AddParam("@SurveyQuestionParamID", surveyQuestionParamID);
                newSurveyQuestionParamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMParams.Copy", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return newSurveyQuestionParamID;
        }
        public static void UpdateShowOrder(string newOrder)
        {
            //this will bring in a string of IDs and we will split them into 
            //and array and then we will update the ORDER based on the order 
            //they come in
            string[] splitOrder = Functions.Split(newOrder,",");
            int surveyQuestionParamID = 0;
            int showOrder = 0;

            for (int counter = 0; counter < splitOrder.Length; counter++)
            {
                surveyQuestionParamID = Functions.cmm_cint(splitOrder[counter]);
                if (surveyQuestionParamID > 0)
                {
                    showOrder++;
                    CustomParam.UpdateField(surveyQuestionParamID, "ShowOrder", showOrder);

                }
            }

        }
        public CustomParam DeepCopy()
        {
            CustomParam other = (CustomParam)this.MemberwiseClone();
            return other;
        }
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField( this.MasterTableID, fieldName, this.SurveyQuestionParamID, fieldValue, trackChanges);
        }
        public static void Update(int surveyQuestionParamID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CustomParam param = new CustomParam(surveyQuestionParamID);
            param.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
         public string Get(string fieldName)
        {
            return CustomParam.Get(this.SurveyQuestionParamID, fieldName);
        }
        public static string Get(int surveyQuestionParamID, string fieldName)
        {
            CustomParam temp = new CustomParam();

            return CMM.Data.GetData(temp.MasterTableID, fieldName, surveyQuestionParamID);
        }

        public static CustomParam[] FindCustomParamBySurveyQuestionID(CustomParam[] customParams, int surveyQuestionID)
        {
            CustomParam[] customParamsList = Array.FindAll(customParams, x => x.SurveyQuestionID == surveyQuestionID);
            return customParamsList;
        }

        public static CustomParam FindCustomParamByParamName(CustomParam[] customParams, string paramName)
        {
            CustomParam customParam = new CustomParam();
            for (int counter = 0; counter < customParams.Length; counter++)
            {
                CustomParam checkCustomParam = customParams[counter];
                if (checkCustomParam.ParamName == paramName)
                {
                    return checkCustomParam;
                }

            }
            return customParam;
        }
    }
}
