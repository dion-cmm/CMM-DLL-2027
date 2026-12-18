using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;

namespace CMM
{
    public class StationMonitorTemplate
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 548;
        /*************************************************************************/

        public int StationMonitorTemplateID = 0;
        public string StationMonitorTemplateName = "";
        public int CMMFormatID = 0;
        public int CMMStationID = 0;
        public bool HideRecord = false;
        public bool CompetitorTemplate = false;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";


        public StationMonitorTemplate.Group[] GroupList = null;

        /*************************************************************************/
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationMonitorTemplate()
        {

        }
        public StationMonitorTemplate(int stationMonitorTemplateID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorTemplate(int)";

            try
            {
                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-information");
                data.AddParam("@StationMonitorTemplateID", stationMonitorTemplateID);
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
                log.AddNote("stationMonitorTemplateID", stationMonitorTemplateID);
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
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationMonitorTemplate.LoadRecord(" + function + ")";

            try
            {
                this.StationMonitorTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateID", localFunction));
                this.StationMonitorTemplateName = DatabaseConnect.DataRowField(row, "StationMonitorTemplateName", localFunction);
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID", localFunction));
                this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", localFunction));
                this.CompetitorTemplate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CompetitorTemplate", localFunction));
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
            CMM.Data.UpdateField(StationMonitorTemplate.MasterTableID, fieldName, this.StationMonitorTemplateID, fieldValue, trackChanges);
        }
        public static string Update(int stationMonitorTemplateID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorTemplate record = new StationMonitorTemplate(stationMonitorTemplateID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int stationMonitorTemplateID)
        {
            StationMonitorTemplate record = new StationMonitorTemplate(stationMonitorTemplateID);
            return record.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "StationMonitorTemplate.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-add");
                data.AddParam("@CMMFormatID", this.CMMFormatID);
                data.AddParam("@CMMStationID", this.CMMStationID);
                data.AddParam("@StationMonitorTemplateName", this.StationMonitorTemplateName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationMonitorTemplateID = data.NewID(true);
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

            if (this.StationMonitorTemplateID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.StationMonitorTemplateID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        public static string Add(int stationID, int formatID, string templateName)
        {
            if ((stationID == 0) && (formatID == 0))
            {
                return CMM.JSON.jsonWrite(false, "Please select a station or format");
            }

            if (string.IsNullOrEmpty(templateName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a name for the template");
            }

            StationMonitorTemplate addTemplate = new StationMonitorTemplate();
            addTemplate.CMMStationID = stationID;
            addTemplate.CMMFormatID = formatID;
            addTemplate.StationMonitorTemplateName = templateName;
            return addTemplate.Add();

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
                fieldID = AdminField.GetFieldID(CMM.StationMonitorTemplate.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationMonitorTemplateID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static StationMonitorTemplate[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorTemplate[] list = null;
            int counter = 0;
            string localFunction = "StationMonitorTemplate.List()";

            try
            {

                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-list");
                dt = data.GetData(true, localFunction);
                list = new StationMonitorTemplate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorTemplate();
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
        public static StationMonitorTemplate[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorTemplate[] templateList = null;
            int counter = 0;
            string localFunction = "StationMonitorTemplate()";

            try
            {
                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                templateList = new StationMonitorTemplate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templateList[counter] = new StationMonitorTemplate();
                    templateList[counter].LoadRecord(row, localFunction);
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

            templateList = Array.FindAll(templateList, x => x.HideRecord == false);

            return templateList;

        }

        public static StationMonitorTemplate[] SuggestedList(int stationID)
        {
            CMM.Station cmmStation = new Station(stationID);

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorTemplate[] templateList = new StationMonitorTemplate[0];

            int counter = 0;
            string localFunction = "StationMonitorTemplate.SuggestedList()";

            try
            {

                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-suggested");
                data.AddParam("@CMMStationID", stationID);
                data.AddParam("@CMMFormatID", cmmStation.FormatID);
                dt = data.GetData(true, localFunction);
                templateList = new StationMonitorTemplate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templateList[counter] = new StationMonitorTemplate();
                    templateList[counter].LoadRecord(row, localFunction);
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

            templateList = Array.FindAll(templateList, x => x.HideRecord == false);

            return templateList;

        }
        public static StationMonitorTemplate[] CompetitorList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorTemplate[] templateList = new StationMonitorTemplate[0];

            int counter = 0;
            string localFunction = "StationMonitorTemplate.CompetitorList()";

            try
            {

                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-competitor");
                dt = data.GetData(true, localFunction);
                templateList = new StationMonitorTemplate[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    templateList[counter] = new StationMonitorTemplate();
                    templateList[counter].LoadRecord(row, localFunction);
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

            templateList = Array.FindAll(templateList, x => x.HideRecord == false);

            return templateList;

        }
        public static DropDownData[] DropDownList(StationMonitorTemplate[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = StationMonitorTemplate.List();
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
                StationMonitorTemplate record = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = record.StationMonitorTemplateID.ToString();
                dropDownList[recordCounter].DropDownDescription = record.StationMonitorTemplateName;
                recordCounter++;
            }

            return dropDownList;

        }
        public void GetTemplateGroupList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorTemplate.Group[] list = null;
            int counter = 0;
            string localFunction = "StationMonitorTemplate.GetTemplateGroupList()";

            try
            {

                data.StoredProcedure = "StationMonitorTemplate_Process";
                data.AddParam("@Type", "station-monitor-template-group-list");
                data.AddParam("@StationMonitorTemplateID", this.StationMonitorTemplateID);
                dt = data.GetData(true, localFunction);
                list = new StationMonitorTemplate.Group[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorTemplate.Group();
                    list[counter].LoadRecord(row, localFunction);

                    list[counter].StationMonitorGroup = new StationMonitorGroup();
                    list[counter].StationMonitorGroup.LoadRecord(row, localFunction);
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

            this.GroupList = list;
        }

        public static string AddQuestions(int stationMonitorTemplateID, string questionAddList)
        {
            //get the quewstions to add in an array
            string[] addQuestionArray = Functions.Split(questionAddList);

            //get the template to work with and the group list
            StationMonitorTemplate stationMonitorTemplate = new StationMonitorTemplate(stationMonitorTemplateID);
            stationMonitorTemplate.GetTemplateGroupList();

            //get list of groups and questions
            StationMonitorGroup[] groupList = StationMonitorGroup.List();
            StationMonitorGroup.Question[] questionList = StationMonitorGroup.Question.List(0);

            //loop through each question to add
            for (int counter = 0; counter < addQuestionArray.Length; counter++)
            {
                //geth question id and make sure it's not zero
                int stationMonitorGroupQuestionID = Functions.cmm_cint(addQuestionArray[counter]);
                if (stationMonitorGroupQuestionID > 0)
                {
                    //find the question to add from the master list
                    CMM.StationMonitorGroup.Question groupQuestion = CMM.StationMonitorGroup.Question.Find(questionList, stationMonitorGroupQuestionID);
                                        
                    //find the grojpu that question is in
                    CMM.StationMonitorGroup group = CMM.StationMonitorGroup.Find(groupList, groupQuestion.StationMonitorGroupID);

                    //let's check to see if we have the group already added to the Template
                    int stationMonitorTemplateGroupID = 0;
                    for (int groupCounter = 0; groupCounter < stationMonitorTemplate.GroupList.Length; groupCounter++)
                    {
                        StationMonitorTemplate.Group checkStationMonitorTemplateGroup = stationMonitorTemplate.GroupList[groupCounter];
                        if (checkStationMonitorTemplateGroup.StationMonitorGroupID == group.StationMonitorGroupID)
                        {
                            stationMonitorTemplateGroupID = checkStationMonitorTemplateGroup.StationMonitorTemplateGroupID;
                            break;
                        }
                    }

                    //if it wasn't found we need to add it
                    if (stationMonitorTemplateGroupID == 0)
                    {
                        StationMonitorTemplate.Group addTemplateGroup = new Group();
                        addTemplateGroup.StationMonitorGroupID = group.StationMonitorGroupID;
                        addTemplateGroup.StationMonitorTemplateID = stationMonitorTemplateID;
                        addTemplateGroup.Add();
                        addTemplateGroup.Update("ShowOrder", group.DefaultShowOrder);
                        stationMonitorTemplateGroupID = addTemplateGroup.StationMonitorTemplateGroupID;
                        //reload
                        stationMonitorTemplate.GetTemplateGroupList();
                    }

                    //now we can add the question
                    StationMonitorTemplate.Group.Question addTemplateQuestion = new Group.Question();
                    addTemplateQuestion.StationMonitorTemplateGroupID = stationMonitorTemplateGroupID;
                    addTemplateQuestion.StationMonitorGroupQuestionID = stationMonitorGroupQuestionID;
                    addTemplateQuestion.Add();
                    addTemplateQuestion.Update("ShowOrder", groupQuestion.DefaultShowOrder);
                }


            }

            return CMM.JSON.jsonWrite(true, "Success");

        }



        public class Group
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 549;
            /*************************************************************************/

            public int StationMonitorTemplateGroupID = 0;
            public int StationMonitorTemplateID = 0;
            public int StationMonitorGroupID = 0;
            public int ShowOrder = 0;
            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";

            public int DefaultShowOrder = 0;


            //non-db
            public StationMonitorGroup StationMonitorGroup = null;

            /*************************************************************************/
            public bool ValidRecord = false;
            #endregion

            #region
            public Group()
            {

            }
            public Group(int stationMonitorTemplateGroupID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "StationMonitorTemplate.Group(int)";

                try
                {
                    data.StoredProcedure = "StationMonitorTemplate_Process";
                    data.AddParam("@Type", "station-monitor-template-group-information");
                    data.AddParam("@StationMonitorTemplateGroupID", stationMonitorTemplateGroupID);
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
                    log.AddNote("stationMonitorTemplateGroupID", stationMonitorTemplateGroupID);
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
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "StationMonitorTemplate.Group.LoadRecord(" + function + ")";

                try
                {
                    this.StationMonitorTemplateGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateGroupID", localFunction));
                    this.StationMonitorTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateID", localFunction));
                    this.StationMonitorGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupID", localFunction));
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
                CMM.Data.UpdateField(StationMonitorTemplate.Group.MasterTableID, fieldName, this.StationMonitorTemplateGroupID, fieldValue, trackChanges);
            }
            public static string Update(int stationMonitorTemplateGroupID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                StationMonitorTemplate.Group record = new StationMonitorTemplate.Group(stationMonitorTemplateGroupID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static string Remove(int stationMonitorTemplateGroupID)
            {
                StationMonitorTemplate.Group record = new StationMonitorTemplate.Group(stationMonitorTemplateGroupID);
                return record.Remove();
            }
            public string Remove()
            {
                //get a list of any questions and mark them delete
                if (this.StationMonitorTemplateGroupID > 0)
                {
                    StationMonitorTemplate.Group.Question[] questionList = StationMonitorTemplate.Group.QuestionList(this.StationMonitorTemplateGroupID);
                    for (int questionCounter = 0; questionCounter < questionList.Length; questionCounter++)
                    {
                        StationMonitorTemplate.Group.Question templateQuestion = questionList[questionCounter];
                        templateQuestion.Remove();
                    }
                }

                //now remove group
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
                return CMM.JSON.jsonWrite(true, "success");
            }

            public static string Remove(string stationMonitorTemplateGroupListID)
            {
                string[] stationMonitorTemplateGroupArray = Functions.Split(stationMonitorTemplateGroupListID);
                for (int counter = 0; counter < stationMonitorTemplateGroupArray.Length; counter++)
                {
                    int stationMonitorTemplateGroupID = Functions.cmm_cint(stationMonitorTemplateGroupArray[counter]);
                    Remove(stationMonitorTemplateGroupID);
                }

                return CMM.JSON.jsonWrite(true, "success");

            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public string Add()
            {
                string localFunction = "StationMonitorTemplate.Group.Add()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "StationMonitorTemplate_Process";
                    data.AddParam("@Type", "station-monitor-template-group-add");
                    data.AddParam("@StationMonitorGroupID", this.StationMonitorGroupID);
                    data.AddParam("@StationMonitorTemplateID", this.StationMonitorTemplateID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.StationMonitorTemplateGroupID = data.NewID(true);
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

                if (this.StationMonitorTemplateGroupID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.StationMonitorTemplateGroupID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                }
            }
            #endregion

            public static StationMonitorTemplate.Group.Question[] QuestionList(int stationMonitorTemplateGroupID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationMonitorTemplate.Group.Question[] list = null;
                int counter = 0;
                string localFunction = "StationMonitorTemplate.Group.Question.List(int)";

                try
                {

                    data.StoredProcedure = "StationMonitorTemplate_Process";
                    data.AddParam("@Type", "station-monitor-template-question-list-by-group");
                    data.AddParam("@StationMonitorTemplateGroupID", stationMonitorTemplateGroupID);
                    dt = data.GetData(true, localFunction);
                    list = new StationMonitorTemplate.Group.Question[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new StationMonitorTemplate.Group.Question();
                        list[counter].LoadRecord(row, localFunction);

                        list[counter].StationMonitorGroupQuestion = new StationMonitorGroup.Question();
                        list[counter].StationMonitorGroupQuestion.LoadRecord(row, localFunction);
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


            public static string ReOrder(string stationMonitorTemplateGroupIDList)
            {
                string[] stationMonitorTemplateGroupIDArray = Functions.Split(stationMonitorTemplateGroupIDList);

                int showOrder = 0;

                for (int counter = 0; counter < stationMonitorTemplateGroupIDArray.Length; counter++)
                {
                    int stationMonitorTemplateGroupID = Functions.cmm_cint(stationMonitorTemplateGroupIDArray[counter]);
                    if (stationMonitorTemplateGroupID > 0)
                    {
                        showOrder++;
                        StationMonitorTemplate.Group.Update(stationMonitorTemplateGroupID, "ShowOrder", showOrder);
                    }
                }

                return CMM.JSON.jsonWrite(true, "Success");

            }


            public class Question
            {
                #region
                /*************************************************************************/
                public const int MasterTableID = 550;
                /*************************************************************************/

                public int StationMonitorTemplateGroupQuestionID = 0;
                public int StationMonitorTemplateGroupID = 0;
                public int StationMonitorGroupQuestionID = 0;
                public int ShowOrder = 0;
                public string DateAdded = "";
                public string AddedBy = "";
                public string DateRemoved = "";
                public string RemovedBy = "";

                /*************************************************************************/
                public StationMonitorGroup.Question StationMonitorGroupQuestion = null;

                /*************************************************************************/
                public bool ValidRecord = false;
                #endregion

                #region
                public Question()
                {

                }
                public Question(int stationMonitorTemplateGroupQuestionID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    string localFunction = "StationMonitorTemplate.Group.Question(int)";

                    try
                    {
                        data.StoredProcedure = "StationMonitorTemplate_Process";
                        data.AddParam("@Type", "station-monitor-template-group-question-information");
                        data.AddParam("@StationMonitorTemplateGroupQuestionID", stationMonitorTemplateGroupQuestionID);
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
                        log.AddNote("stationMonitorTemplateGroupQuestionID", stationMonitorTemplateGroupQuestionID);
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
                #endregion

                #region
                public void LoadRecord(DataRow row, string function)
                {
                    string localFunction = "StationMonitorTemplate.Group.Question.LoadRecord(" + function + ")";

                    try
                    {
                        this.StationMonitorTemplateGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateGroupQuestionID", localFunction));
                        this.StationMonitorTemplateGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateGroupID", localFunction));
                        this.StationMonitorGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupQuestionID", localFunction));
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
                    CMM.Data.UpdateField(StationMonitorTemplate.Group.Question.MasterTableID, fieldName, this.StationMonitorTemplateGroupQuestionID, fieldValue, trackChanges);
                }
                public static string Update(int stationMonitorTemplateGroupQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
                {
                    StationMonitorTemplate.Group.Question record = new StationMonitorTemplate.Group.Question(stationMonitorTemplateGroupQuestionID);
                    record.Update(fieldName, fieldValue, trackChanges);
                    return CMM.JSON.jsonWrite(true, "success");
                }
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
                public static string Remove(int stationMonitorTemplateGroupQuestionID)
                {
                    StationMonitorTemplate.Group.Question record = new StationMonitorTemplate.Group.Question(stationMonitorTemplateGroupQuestionID);
                    return record.Remove();
                }
                public string Remove()
                {

                    this.Update("DateRemoved", "getdate()");
                    this.Update("RemovedBy", Functions.CurrentUser());

                    //see if the group has any more questions, if not remove the group
                    StationMonitorTemplate.Group.Question[] questionList = StationMonitorTemplate.Group.QuestionList(this.StationMonitorTemplateGroupID);
                    if (questionList.Length == 0)
                    {
                        StationMonitorTemplate.Group.Remove(this.StationMonitorTemplateGroupID);
                    }
                    return CMM.JSON.jsonWrite(true, "success");
                }

                public static string Remove(string stationMonitorTemplateGroupQuestionIDList)
                {
                    string[] stationMonitorTemplateGroupQuestionArray = Functions.Split(stationMonitorTemplateGroupQuestionIDList);
                    for (int counter = 0; counter < stationMonitorTemplateGroupQuestionArray.Length; counter++)
                    {
                        int stationMonitorTemplateGroupQuestionID = Functions.cmm_cint(stationMonitorTemplateGroupQuestionArray[counter]);
                        Remove(stationMonitorTemplateGroupQuestionID);
                    }

                    return CMM.JSON.jsonWrite(true, "success");

                }
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
                public string Add()
                {
                    string localFunction = "StationMonitorTemplate.Group.Question.Add()";

                    DatabaseConnect data = new DatabaseConnect();
                    try
                    {
                        data.StoredProcedure = "StationMonitorTemplate_Process";
                        data.AddParam("@Type", "station-monitor-template-group-question-add");
                        data.AddParam("@StationMonitorGroupQuestionID", this.StationMonitorGroupQuestionID);
                        data.AddParam("@StationMonitorTemplateGroupID", this.StationMonitorTemplateGroupID);
                        data.AddParam("@UserName", Functions.CurrentUser());
                        this.StationMonitorTemplateGroupQuestionID = data.NewID(true);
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

                    if (this.StationMonitorTemplateGroupQuestionID > 0)
                    {
                        return CMM.JSON.jsonWrite(true, this.StationMonitorTemplateGroupQuestionID.ToString());
                    }
                    else
                    {
                        return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                    }


                }


                public static string ReOrder(string stationMonitorTemplateGroupQuestionIDList)
                {
                    string[] stationMonitorTemplateGroupQuestionIDArray = Functions.Split(stationMonitorTemplateGroupQuestionIDList);

                    int showOrder = 0;

                    for (int counter = 0; counter < stationMonitorTemplateGroupQuestionIDArray.Length; counter++)
                    {
                        int stationMonitorTemplateGroupQuestionID = Functions.cmm_cint(stationMonitorTemplateGroupQuestionIDArray[counter]);
                        if (stationMonitorTemplateGroupQuestionID > 0)
                        {
                            showOrder++;
                            StationMonitorTemplate.Group.Question.Update(stationMonitorTemplateGroupQuestionID, "ShowOrder", showOrder);
                        }
                    }

                    return CMM.JSON.jsonWrite(true, "Success");

                }


                #endregion
            }

        }
    }


    
}
