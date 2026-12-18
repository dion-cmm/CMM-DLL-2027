using System;
using System.Data;

namespace CMM
{
    public class SurveyQuestionGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 375;
        /*************************************************************************/

        /*************************************************************************/
        public int SurveyQuestionGroupID = 0;
         public string SurveyQuestionGroupName = "";
        public bool HasOptions = false;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public SurveyQuestionGroup()
        {
        }
        public SurveyQuestionGroup(int surveyQuestionGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyQuestionGroup(int)";
            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-information");
                data.AddParam("@SurveyQuestionGroupID", surveyQuestionGroupID);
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
            string localFunction = "SurveyQuestionGroup.LoadRecord(" + function + ")";

            try
            {
                this.SurveyQuestionGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionGroupID", localFunction));
                this.SurveyQuestionGroupName = DatabaseConnect.DataRowField(row, "SurveyQuestionGroupName", localFunction);
                this.HasOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasOptions", localFunction));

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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyQuestionGroup.MasterTableID, fieldName, this.SurveyQuestionGroupID, fieldValue);
        }
        public static void Update(int surveyQuestionGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyQuestionGroup surveyQuestionGroup = new SurveyQuestionGroup(surveyQuestionGroupID);
            surveyQuestionGroup.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SurveyQuestionGroupName))
            {
                return CMM.JSON.jsonWrite(false, "Please provide a name");
            }
            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-add");
                data.AddParam("@SurveyQuestionGroupName", this.SurveyQuestionGroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyQuestionGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyQuestionGroupID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SurveyQuestionGroupID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding Question Group");
            }

        }
        public static string Remove(int surveyQuestionGroupID)
        {
            CMM.SurveyQuestionGroup surveyQuestionGroup = new CMM.SurveyQuestionGroup(surveyQuestionGroupID);
            return surveyQuestionGroup.Remove();
        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static SurveyQuestionGroup[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionGroup[] list = null;
            int counter = 0;
            string localFunction = "SurveyQuestionGroup.List()";

            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyQuestionGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionGroup();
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
        public static DropDownData[] DropDownList(SurveyQuestionGroup[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyQuestionGroup.List();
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
                SurveyQuestionGroup surveyQuestionGroup = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyQuestionGroup.SurveyQuestionGroupID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyQuestionGroup.SurveyQuestionGroupName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }

    public class SurveyQuestionGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 376;
        /*************************************************************************/

        /*************************************************************************/
        public int SurveyQuestionGroupOptionID = 0;
        public int SurveyQuestionGroupID = 0;
         public string SurveyQuestionGroupOptionName = "";
        public bool HasOptions = false;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public SurveyQuestionGroupOption()
        {
        }
        public SurveyQuestionGroupOption(int surveyQuestionGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyQuestionGroupOption(int)";
            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-option-information");
                data.AddParam("@SurveyQuestionGroupOptionID", surveyQuestionGroupOptionID);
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
            string localFunction = "SurveyQuestionGroupOption.LoadRecord(" + function + ")";

            try
            {
                this.SurveyQuestionGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionGroupOptionID", localFunction));
                this.SurveyQuestionGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionGroupID", localFunction));
                this.SurveyQuestionGroupOptionName = DatabaseConnect.DataRowField(row, "SurveyQuestionGroupOptionName", localFunction);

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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyQuestionGroupOption.MasterTableID, fieldName, this.SurveyQuestionGroupOptionID, fieldValue);
        }
        public static void Update(int surveyQuestionGroupOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyQuestionGroupOption surveyQuestionGroupOption = new SurveyQuestionGroupOption(surveyQuestionGroupOptionID);
            surveyQuestionGroupOption.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SurveyQuestionGroupOptionName))
            {
                return CMM.JSON.jsonWrite(false, "Enter a name");

            }
            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-option-add");
                data.AddParam("@SurveyQuestionGroupOptionName", this.SurveyQuestionGroupOptionName);
                data.AddParam("@SurveyQuestionGroupID", this.SurveyQuestionGroupID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyQuestionGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyQuestionGroupID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SurveyQuestionGroupID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding Question Group");
            }

        }
        public static string Remove(int surveyQuestionGroupOptionID)
        {
            CMM.SurveyQuestionGroupOption surveyQuestionGroupOption = new CMM.SurveyQuestionGroupOption(surveyQuestionGroupOptionID);
            return surveyQuestionGroupOption.Remove();
        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static SurveyQuestionGroupOption[] List(int surveyQuestionGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionGroupOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyQuestionGroupOption.List()";

            try
            {

                data.StoredProcedure = "SurveyQuestionGroup_Process";
                data.AddParam("@Type", "survey-question-group-option-list");
                data.AddParam("@SurveyQuestionGroupID", surveyQuestionGroupID);
                dt = data.GetData(true, localFunction);
                list = new SurveyQuestionGroupOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionGroupOption();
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
        public static DropDownData[] DropDownList(int surveyQuestionGroupID = 0, SurveyQuestionGroupOption[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyQuestionGroupOption.List(surveyQuestionGroupID);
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
                SurveyQuestionGroupOption surveyQuestionGroupOption = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyQuestionGroupOption.SurveyQuestionGroupOptionID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyQuestionGroupOption.SurveyQuestionGroupOptionName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
