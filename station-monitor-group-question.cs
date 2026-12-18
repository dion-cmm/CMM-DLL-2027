using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class StationMonitorGroup
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 546;
        /*************************************************************************/

        public int StationMonitorGroupID = 0;
        public string StationMonitorGroupName = "";
        public bool HideRecord = false;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int DefaultShowOrder = 0;

        public bool ShowFormatCenter = false;
        public bool ShowLocal = false;
        public bool ShowCustom = false;
        public bool IsMorningShowType = false;

        /*************************************************************************/
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationMonitorGroup()
        {

        }
        public StationMonitorGroup(int stationMonitorGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorGroup(int)";

            try
            {
                data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                data.AddParam("@Type", "station-monitor-group-information");
                data.AddParam("@StationMonitorGroupID", stationMonitorGroupID);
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
                log.AddNote("stationMonitorGroupID", stationMonitorGroupID);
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
            string localFunction = "StationMonitorGroup.LoadRecord(" + function + ")";

            try
            {
                this.StationMonitorGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupID", localFunction));
                this.StationMonitorGroupName = DatabaseConnect.DataRowField(row, "StationMonitorGroupName", localFunction);
                this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);


                this.ShowLocal = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowLocal", localFunction));
                this.ShowCustom = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowCustom", localFunction));
                this.ShowFormatCenter = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFormatCenter", localFunction));
                this.IsMorningShowType = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsMorningShowType", localFunction));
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
            CMM.Data.UpdateField(StationMonitorGroup.MasterTableID, fieldName, this.StationMonitorGroupID, fieldValue, trackChanges);
        }
        public static string Update(int stationMonitorGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorGroup record = new StationMonitorGroup(stationMonitorGroupID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int stationMonitorGroupID)
        {
            StationMonitorGroup record = new StationMonitorGroup(stationMonitorGroupID);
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
            string localFunction = "StationMonitorGroup.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                data.AddParam("@Type", "station-monitor-group-add");
                data.AddParam("@StationMonitorGroupName", this.StationMonitorGroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationMonitorGroupID = data.NewID(true);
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

            if (this.StationMonitorGroupID > 0)
            {
                //reorder the records
                ReOrder();

                return CMM.JSON.jsonWrite(true, this.StationMonitorGroupID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }
        }
        public static string Add(string groupName)
        {
            if (string.IsNullOrEmpty(groupName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a name for the group");
            }

            StationMonitorGroup addGroup = new StationMonitorGroup();
            addGroup.StationMonitorGroupName = groupName;
            return addGroup.Add();
        }


        public static void ReOrder()
        {
            string localFunction = "StationMonitorGroup.ReOrder()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                data.AddParam("@Type", "station-monitor-group-reorder");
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

        public static string ReOrder(string stationMonitorGroupIDList)
        {
            string[] stationMonitorGroupIDArray = Functions.Split(stationMonitorGroupIDList);

            int showOrder = 0;

            for (int counter = 0; counter < stationMonitorGroupIDArray.Length; counter++)
            {
                int stationMonitorGroupID = Functions.cmm_cint(stationMonitorGroupIDArray[counter]);
                if (stationMonitorGroupID > 0)
                {
                    showOrder++;
                    StationMonitorGroup.Update(stationMonitorGroupID, "DefaultShowOrder", showOrder);
                }
            }

            return CMM.JSON.jsonWrite(true, "Success");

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
                fieldID = AdminField.GetFieldID(CMM.StationMonitorGroup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationMonitorGroupID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static StationMonitorGroup[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorGroup[] list = null;
            int counter = 0;
            string localFunction = "stationMonitorGroup.List()";

            try
            {

                data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                data.AddParam("@Type", "station-monitor-group-list");
                dt = data.GetData(true, localFunction);
                list = new StationMonitorGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorGroup();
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

        public static StationMonitorGroup Find(StationMonitorGroup[] groupList, int stationMonitorGroupID)
        {
            StationMonitorGroup groupRecord = new StationMonitorGroup();

            for (int counter = 0; counter < groupList.Length; counter++)
            {
                StationMonitorGroup checkGroup = groupList[counter];
                if (checkGroup.StationMonitorGroupID == stationMonitorGroupID)
                {
                    return checkGroup;
                }
            }

            return groupRecord;

        }
        public static DropDownData[] DropDownList(StationMonitorGroup[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = StationMonitorGroup.List();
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
                StationMonitorGroup group = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = group.StationMonitorGroupID.ToString();
                dropDownList[recordCounter].DropDownDescription = group.StationMonitorGroupName;
                recordCounter++;
            }

            return dropDownList;

        }

        #endregion



        public class Question
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 547;
            /*************************************************************************/

            public int StationMonitorGroupQuestionID = 0;
            public int StationMonitorGroupID = 0;
            public string StationMonitorQuestion = "";
            public bool HideRecord = false;
            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";
            public int DefaultShowOrder = 0;
            public bool RequiredAnswer = false; //8730

            /*************************************************************************/
            public bool ValidRecord = false;

            /**************************************************************************/
            //for rendering 1.20.26
            /**************************************************************************/
            public CMM.FieldDataRendering FieldDataRendering = null;

            #endregion

            #region
            public Question()
            {
                
            }
            public Question(int stationMonitorGroupQuestionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "StationMonitorGroup.Question(int)";

                try
                {
                    data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                    data.AddParam("@Type", "station-monitor-group-question-information");
                    data.AddParam("@StationMonitorGroupQuestionID", stationMonitorGroupQuestionID);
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
                    log.AddNote("stationMonitorGroupQuestionID", stationMonitorGroupQuestionID);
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
                string localFunction = "StationMonitor.Group.Question.LoadRecord(" + function + ")";

                try
                {
                    this.StationMonitorGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupQuestionID", localFunction));
                    this.StationMonitorGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupID", localFunction));
                    this.StationMonitorQuestion = DatabaseConnect.DataRowField(row, "StationMonitorQuestion", localFunction);
                    this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", localFunction));
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                    this.DefaultShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DefaultShowOrder", localFunction));
                    this.RequiredAnswer = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RequiredAnswer", localFunction));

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
                CMM.Data.UpdateField(StationMonitorGroup.Question.MasterTableID, fieldName, this.StationMonitorGroupQuestionID, fieldValue, trackChanges);
            }
            public static string Update(int stationMonitorGroupQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                StationMonitorGroup.Question record = new StationMonitorGroup.Question(stationMonitorGroupQuestionID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static string Remove(int stationMonitorGroupQuestionID)
            {
                StationMonitorGroup.Question record = new StationMonitorGroup.Question(stationMonitorGroupQuestionID);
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
                string localFunction = "StationMonitorGroup.Question.Add()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                    data.AddParam("@Type", "station-monitor-group-question-add");
                    data.AddParam("@StationMonitorQuestion", this.StationMonitorQuestion);
                    data.AddParam("@StationMonitorGroupID", this.StationMonitorGroupID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.StationMonitorGroupQuestionID = data.NewID(true);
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

                if (this.StationMonitorGroupQuestionID > 0)
                {
                    ReOrder(this.StationMonitorGroupID);

                    return CMM.JSON.jsonWrite(true, this.StationMonitorGroupQuestionID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                }


            }
            public static string Add(int stationMonitorGroupID, string stationMonitorQuestion)
            {

                if (stationMonitorGroupID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Couldn't find the group, please go to group then add");
                }

                if (string.IsNullOrEmpty(stationMonitorQuestion))
                {
                    return CMM.JSON.jsonWrite(false, "Enter Question Text");
                }

                StationMonitorGroup.Question addGroupQuestion = new Question();
                addGroupQuestion.StationMonitorGroupID = stationMonitorGroupID;
                addGroupQuestion.StationMonitorQuestion = stationMonitorQuestion;
                return addGroupQuestion.Add();

            }

            public static void ReOrder(int stationMonitorGroupID)
            {
                string localFunction = "StationMonitorGroup.Question.ReOrder()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                    data.AddParam("@Type", "station-monitor-group-question-reorder");
                    data.AddParam("@StationMonitorGroupID", stationMonitorGroupID);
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

            public static string ReOrder(string stationMonitorGroupQuestionIDList)
            {
                string[] stationMonitorGroupQuestionIDArray = Functions.Split(stationMonitorGroupQuestionIDList);

                int showOrder = 0;

                for (int counter = 0; counter < stationMonitorGroupQuestionIDArray.Length; counter++)
                {
                    int stationMonitorGroupQuestionID = Functions.cmm_cint(stationMonitorGroupQuestionIDArray[counter]);
                    if (stationMonitorGroupQuestionID > 0)
                    {
                        showOrder++;
                        StationMonitorGroup.Question.Update(stationMonitorGroupQuestionID, "DefaultShowOrder", showOrder);
                    }
                }

                return CMM.JSON.jsonWrite(true, "Success");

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
                    fieldID = AdminField.GetFieldID(CMM.StationMonitorGroup.Question.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationMonitorGroupQuestionID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************

            public static StationMonitorGroup.Question[] List(int stationMonitorGroupID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationMonitorGroup.Question[] list = null;
                int counter = 0;
                string localFunction = "StationMonitorGroup.Question.List(int)";

                try
                {

                    data.StoredProcedure = "StationMonitorGroupQuestion_Process";
                    data.AddParam("@Type", "station-monitor-group-question-list");
                    data.AddParam("@StationMonitorGroupID", stationMonitorGroupID);
                    dt = data.GetData(true, localFunction);
                    list = new StationMonitorGroup.Question[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new StationMonitorGroup.Question();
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

            public static StationMonitorGroup.Question[] AvailableList(int stationMonitorTemplateID, int stationMonitorGroupID)
            {
                //get all the questions for the Group
                StationMonitorGroup.Question[] stationMonitorGroupQuestionList = StationMonitorGroup.Question.List(stationMonitorGroupID);

                StationMonitorTemplate stationMonitorTemplate = new StationMonitorTemplate(stationMonitorTemplateID);
                stationMonitorTemplate.GetTemplateGroupList();

                //try and find the template group id
                int stationMonitorTemplateGroupID = 0;
                for (int counter = 0; counter < stationMonitorTemplate.GroupList.Length; counter++)
                {
                    StationMonitorTemplate.Group stationMonitorTemplateGroup = stationMonitorTemplate.GroupList[counter];
                    if (stationMonitorTemplateGroup.StationMonitorGroupID == stationMonitorGroupID)
                    {
                        stationMonitorTemplateGroupID = stationMonitorTemplateGroup.StationMonitorTemplateGroupID;
                        break;
                    }
                }

                StationMonitorTemplate.Group.Question[] stationMonitorTemplateQuestionList = StationMonitorTemplate.Group.QuestionList(stationMonitorTemplateGroupID);

                for (int questionCounter = 0; questionCounter < stationMonitorGroupQuestionList.Length; questionCounter++)
                {
                    StationMonitorGroup.Question groupQuestion = stationMonitorGroupQuestionList[questionCounter];
                    groupQuestion.ValidRecord = true;

                    for (int templateQuestionCounter = 0; templateQuestionCounter < stationMonitorTemplateQuestionList.Length; templateQuestionCounter++)
                    {
                        StationMonitorTemplate.Group.Question templateQuestion = stationMonitorTemplateQuestionList[templateQuestionCounter];

                        if (templateQuestion.StationMonitorGroupQuestionID == groupQuestion.StationMonitorGroupQuestionID)
                        {
                            groupQuestion.ValidRecord = false;
                        }
                    }
                }
                stationMonitorGroupQuestionList = Array.FindAll(stationMonitorGroupQuestionList, x => x.ValidRecord == true);



                return stationMonitorGroupQuestionList;
            }
            public static StationMonitorGroup.Question Find(StationMonitorGroup.Question[] questionList, int stationMonitorGroupQuestionID)
            {
                StationMonitorGroup.Question groupQuestion = new Question();

                for (int counter = 0; counter < questionList.Length; counter++)
                {
                    StationMonitorGroup.Question checkGroupQuestion = questionList[counter];
                    if (checkGroupQuestion.StationMonitorGroupQuestionID == stationMonitorGroupQuestionID)
                    {
                        return checkGroupQuestion;
                    }
                }

                return groupQuestion;

            }

            public static DropDownData[] DropDownList(StationMonitorGroup.Question[] list = null, string headerText = "")
            {
                DropDownData[] dropDownList = null;
                int recordCounter = 0;
                if (list == null)
                {
                    list = StationMonitorGroup.Question.List(0);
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
                    StationMonitorGroup.Question groupQuestion = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = groupQuestion.StationMonitorGroupQuestionID.ToString();
                    dropDownList[recordCounter].DropDownDescription = groupQuestion.StationMonitorQuestion;
                    recordCounter++;
                }

                return dropDownList;

            }
            #endregion
        }

    }
}
