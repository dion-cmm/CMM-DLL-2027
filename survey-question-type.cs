using System;
using System.Data;

namespace CMM
{
    public class SurveyQuestionType
    {
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public const int MasterTableID = 206;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public int QuestionTypeID = 0;
        public string QuestionType = "";
        public string QuestionDescription = "";
         public string Type = "";
        public int ShowOrder = 0;
        public bool HasData = false;
        public bool ShowPDFOptions = false;
        public bool ShowAscribeOptions = false;
        public bool ShowFocusGroupOptions = false;
        public bool ShowFilterOptions = false;
        public bool HasResponseList = false;
        public bool ShowVerbatimOptions = false;
        public bool ShowProfileFieldOption = false;
        public bool ShowQuestionTextOption = false;
        public bool ShowHeaderQuestionOption = false;
        public bool ShowBlockOption = false;
        public bool ShowMediaOptions = false;
        public bool ShowCustomParams = false;
        public bool ShowFocusGroupRooms = false;
        public bool DownloadCornerstone = false;
        public bool ShowChartOptions = false;
        public bool ShowSliderOptions = false;

        public bool AscribeVerbatim = false;
        public bool ShowInPresentationList = true;
        public int DefaultResponseListGroupID = 0;
         public string DefaultQuestionLabel = "";
         public string DefaultQuestionLabelEnd = "";
        public string WriteClass = "";
        public bool ShowDataTableOptions = false;  //fid: 5632
        public bool ShowDialOptions = false;  //fid: 5697
        public bool ShowTuneOutOptions = false;  //fid: 5698
        public bool ShowMediaIntervalOptions = false;  //fid: 5699
        public bool ShowMediaImageOptions = false;  //fid: 5700
        public bool AllowArchiveData = false;  //5704
        public bool ShowHooklistOptions = false; //5968
        public bool ShowBreakoutOption = false; //8572 - 12.17.22
        public bool AllowQuickViewOption = false;//9.24.25  10206

        //
        public bool HasConversionOptions = false; //for Survey Bengal Conversion 8.1.26

        public string DateAdded = "";
        public string AddedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public SurveyQuestionType() { }
        public SurveyQuestionType(int questionTypeID)
        {
            string localFunction = "QuestionType(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "survey-question-type-information");
                data.AddParam("@QuestionTypeID", questionTypeID);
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

                this.QuestionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuestionTypeID"));
                this.Type = DatabaseConnect.DataRowField(row, "QuestionType");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.HasData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasData"));
                this.ShowPDFOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowPDFOptions"));
                this.ShowAscribeOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAscribeOptions"));
                this.ShowFocusGroupOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFocusGroupOptions"));
                this.ShowFilterOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFilterOptions"));
                this.HasResponseList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasResponseList"));
                this.ShowVerbatimOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowVerbatimOptions"));
                this.ShowProfileFieldOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowProfileFieldOption"));
                this.ShowQuestionTextOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowQuestionTextOption"));
                this.ShowHeaderQuestionOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowHeaderQuestionOption"));
                this.ShowBlockOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowBlockOption"));
                this.ShowMediaOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMediaOptions"));
                this.ShowCustomParams = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowCustomParams"));
                this.ShowFocusGroupRooms = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFocusGroupRooms"));
                this.DownloadCornerstone = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DownloadCornerstone"));
                this.ShowChartOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowChartOptions"));
                this.ShowSliderOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSliderOptions"));
                this.AscribeVerbatim = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AscribeVerbatim"));
                this.ShowInPresentationList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowInPresentationList"));
                this.DefaultResponseListGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DefaultResponseListGroupID"));
                this.DefaultQuestionLabel = DatabaseConnect.DataRowField(row, "DefaultQuestionLabel");
                this.DefaultQuestionLabelEnd = DatabaseConnect.DataRowField(row, "DefaultQuestionLabelEnd");
                this.WriteClass = DatabaseConnect.DataRowField(row, "WriteClass");
                this.ShowDataTableOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowDataTableOptions"));
                this.ShowDialOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowDialOptions"));
                this.ShowTuneOutOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTuneOutOptions"));
                this.ShowMediaIntervalOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMediaIntervalOptions"));
                this.ShowMediaImageOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMediaImageOptions"));
                this.AllowArchiveData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowArchiveData"));
                this.ShowHooklistOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowHooklistOptions"));
                this.AllowQuickViewOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowQuickViewOption"));
                this.ShowBreakoutOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowBreakoutOption"));
                this.HasConversionOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasConversionOptions"));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.QuestionType = DatabaseConnect.DataRowField(row, "QuestionType");
                this.QuestionDescription = DatabaseConnect.DataRowField(row, "QuestionDescription");
                
            }
            catch (Exception ex)
            {
                Log log = new Log("ProjectHookList.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyQuestionType.MasterTableID, fieldName, this.QuestionTypeID, fieldValue);
        }
        public static void Update(int questionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyQuestionType questionType = new SurveyQuestionType(questionTypeID);
            questionType.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "QuestionType.Add()";

            if (string.IsNullOrEmpty(this.Type))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Question Type");
            }

            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "survey-question-type-add");
                data.AddParam("@QuestionType", this.Type);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                this.QuestionTypeID = data.NewID(true);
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

            return CMM.JSON.jsonWrite(true, this.QuestionTypeID.ToString());


        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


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
                fieldID = AdminField.GetFieldID(CMM.SurveyQuestionType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.QuestionTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static SurveyQuestionType[] ListExtreme(bool includeTemplate = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionType[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "survey-question-type-list-extreme");
                data.AddParam("@IncludeTemplate", Functions.CBoolToNumber(includeTemplate));
                dt = data.GetData(true, "QuestionType.List");
                list = new SurveyQuestionType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionType();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static SurveyQuestionType[] List(bool includeTemplate = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionType[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyQuestionType-list");
                data.AddParam("@IncludeTemplate", Functions.CBoolToNumber(includeTemplate));
                dt = data.GetData(true, "QuestionType.List");
                list = new SurveyQuestionType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionType();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static SurveyQuestionType[] ListConnectSurveyBuilder()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionType[] list = null;
            string localFunction = "SurveyQuestionType.ListConnectSurveyBuilder";
            int counter = 0;
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "survey-question-type-connect-survey-builder-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyQuestionType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionType();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static DropDownData[] DropDownList(string headerText = "", SurveyQuestionType[] list = null, bool includeTemplate = false)
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyQuestionType.List(includeTemplate);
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
                SurveyQuestionType questionType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = questionType.QuestionTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = questionType.Type;
                recordCounter++;
            }

            return dropDownList;

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


    }
}
