using System;
using System.Data;

namespace CMM
{
    public class DialProject
    {
        /******************************************************************************************************/
        private const int MasterTableID = 447;
        /******************************************************************************************************/

        public int SurveyDialProjectID = 0;
        public int ProjectID = 0;
        public int SurveyQuestionID = 0;
         public string SurveyDialProjectName = "";
        public int AverageLine = 0;
        public string AverageLineColor = "";
        public int AverageLineWidth = 0;
        public int SeriesLineWidth = 0;

         public string SurveyAudienceDefinitionList = "";
        public int DialDisplayMax = 0;
        public int DialDisplayMin = 0;
        public bool DialDisplayVAxisTicks = false;
        public int ChartSizeHeight = 0;
        public int ChartSizeWidth = 0;
        public bool ShowFullChart = false;
        public bool ShowTuneOutStops = false;
        public bool ShowTuneOutVerbatims = false;
        public bool ChartShowBorder = false;
        public int LegendLeft = 0;
        public int LegendTop = 0;
        public int LegendOpacity = 0;
        public int LegendWidth = 0;
        public int LegendHeight = 0;
        public string LegendBackgroundColor = "";

        public AudienceDefinition[] AudienceDefinitionList = null;

        /*****/
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /******************************************************************************************************/

        /******************************************************************************************************/
        public DialProject()
        {

        }       
        public DialProject(int surveyDialProjectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "DialProject()";

            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-information");
                data.AddParam("@surveyDialProjectID", surveyDialProjectID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
                log.AddNote("surveyDialProjectID", surveyDialProjectID);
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
                this.SurveyDialProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyDialProjectID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.SurveyDialProjectName = DatabaseConnect.DataRowField(row, "SurveyDialProjectName");
                this.AverageLine = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AverageLine"));
                this.AverageLineColor = DatabaseConnect.DataRowField(row, "AverageLineColor");
                this.AverageLineWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AverageLineWidth"));
                this.SeriesLineWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SeriesLineWidth"));
                this.SurveyAudienceDefinitionList = DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionList");
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.DialDisplayMax = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialDisplayMax"));
                this.DialDisplayMin = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialDisplayMin"));
                this.DialDisplayVAxisTicks = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DialDisplayVAxisTicks"));
                this.ChartSizeHeight = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartSizeHeight"));
                this.ChartSizeWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartSizeWidth"));
                this.ShowFullChart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFullChart"));
                this.ShowTuneOutStops = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTuneOutStops"));
                this.ShowTuneOutVerbatims = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTuneOutVerbatims"));
                this.ChartShowBorder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ChartShowBorder"));

                this.LegendLeft = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LegendLeft"));
                this.LegendTop = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LegendTop"));
                this.LegendOpacity = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LegendOpacity"));
                this.LegendWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LegendWidth"));
                this.LegendHeight = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LegendHeight"));
                this.LegendBackgroundColor = DatabaseConnect.DataRowField(row, "LegendBackgroundColor");


                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(DialProject.MasterTableID, fieldName, this.SurveyDialProjectID, fieldValue, trackChanges);
        }
        public static string Update(int surveyDialProjectID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            DialProject dialProject = new DialProject(surveyDialProjectID);
            dialProject.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
           

            if (string.IsNullOrEmpty(this.SurveyDialProjectName))
            {
                return CMM.JSON.jsonWrite(false, "Need to enter a Profile Name");
            }
            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyDialProjectID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyDialProjectID > 0)
            {
                this.Update("SurveyDialProjectName", this.SurveyDialProjectName);

                //get a list of all the Audience Defintions
                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);
                CMM.AudienceDefinition[] audienceDefinitionList = CMM.AudienceDefinition.List(surveyQuestion.ProjectID);
                string audienceList = "";
                for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
                {
                    CMM.AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                    if (!string.IsNullOrEmpty(audienceList))
                    {
                        audienceList += ",";
                    }

                    audienceList += audienceDefinition.SurveyAudienceDefinitionID;
                    this.SurveyAudienceDefinitionList = audienceList;

                }
                this.Update("SurveyAudienceDefinitionList", this.SurveyAudienceDefinitionList);

                return CMM.JSON.jsonWrite(true, this.SurveyDialProjectID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding Dial Project");
            }

        }
        public static string Remove(int surveyDialProjectID)
        {
            CMM.DialProject dialProject = new CMM.DialProject(surveyDialProjectID);
            return dialProject.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }


            return CMM.JSON.jsonWrite(true, "success");
        }


        public void UpdateProfile()
        {

            this.Update("SurveyDialProjectName", this.SurveyDialProjectName);
            this.Update("AverageLine", this.AverageLine);
            this.Update("AverageLineColor", this.AverageLineColor);
            this.Update("AverageLineWidth", this.AverageLineWidth);
            this.Update("SeriesLineWidth", this.SeriesLineWidth);
            this.Update("SurveyAudienceDefinitionList", this.SurveyAudienceDefinitionList);
            this.Update("DialDisplayMax", this.DialDisplayMax);
            this.Update("DialDisplayMin", this.DialDisplayMin);
            this.Update("DialDisplayVAxisTicks", this.DialDisplayVAxisTicks);
            this.Update("ChartSizeWidth", this.ChartSizeWidth);
            this.Update("ChartSizeHeight", this.ChartSizeHeight);
            this.Update("ShowTuneOutStops", this.ShowTuneOutStops);
            this.Update("ShowTuneOutVerbatims", this.ShowTuneOutVerbatims);
            this.Update("ShowFullChart", this.ShowFullChart);
            this.Update("ChartShowBorder", this.ChartShowBorder);

            this.Update("LegendBackgroundColor", this.LegendBackgroundColor);
            this.Update("LegendWidth", this.LegendWidth);
            this.Update("LegendOpacity", this.LegendOpacity);
        }
        public void UpdateLegendLocation()
        {
            this.Update("LegendTop", this.LegendTop);
            this.Update("LegendLeft", this.LegendLeft);

        }

        public void UpdateLegendSize()
        {
            this.Update("LegendWidth", this.LegendWidth);
            this.Update("LegendHeight", this.LegendHeight);

        }
        /******************************************************************************************************/

        /******************************************************************************************************/

        public void LoadViewAudienceDefinitionList()
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);

            AudienceDefinition[] audienceDefinitionList = AudienceDefinition.List(surveyQuestion.ProjectID);
            string[] audienceDefinitionArray = Functions.Split(this.SurveyAudienceDefinitionList);

            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];
                audienceDefinition.ValidRecord = false;

                for (int counter2 = 0; counter2 < audienceDefinitionArray.Length; counter2++)
                {
                    int checkAudienceDefinitionID = Functions.cmm_cint(audienceDefinitionArray[counter2]);

                    if (audienceDefinition.SurveyAudienceDefinitionID == checkAudienceDefinitionID)
                    {
                        audienceDefinition.ValidRecord = true;
                    }
                }

            }

            audienceDefinitionList = Array.FindAll(audienceDefinitionList, x => x.ValidRecord == true);

            this.AudienceDefinitionList = audienceDefinitionList;
        }
        public static DialProject[] List( int surveyQuestionID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            DialProject[] theList = null;
            int counter = 0;
            string localFunction = "DialProject.List()";

            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-list");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                dt = data.GetData(true, localFunction);
                theList = new DialProject[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new DialProject();
                    theList[counter].LoadRecord(row);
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
            return theList;
        }


        public static DropDownData[] DropDownList(int surveyQuestionID)
        {
            DialProject[] dialProjectList = List(surveyQuestionID);
            int recordCounter = 0;
            DropDownData[] dropDownList = null;

            if (dialProjectList.Length == 0)
            {
                dropDownList = new CMM.DropDownData[1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "--- Add Prfile ---";
                return dropDownList;
            }

            dropDownList = new CMM.DropDownData[dialProjectList.Length];            
            for (int counter = 0; counter < dialProjectList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = dialProjectList[counter].SurveyDialProjectID.ToString();
                dropDownList[recordCounter].DropDownDescription = dialProjectList[counter].SurveyDialProjectName;
                recordCounter++;
            }

            return dropDownList;

        }
        /******************************************************************************************************/



    }

    public class DialProjectNote
    {
        /******************************************************************************************************/
        private const int MasterTableID = 448;
        /******************************************************************************************************/

        public int SurveyDialProjectNoteID = 0;
        public int SurveyDialProjectID = 0;
         public string Note = "";
        public int DialogLeft = 0;
        public int DialogTop = 0;
        public int DialogWidth = 0;
        public int DialogHeight = 0;
        public string BorderColor = "";
        public string BackgroundColor = "";
        public int Opacity = 0;
        public int ShowAtTimeFrame = 0;

        /*--------*/
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /******************************************************************************************************/

        /******************************************************************************************************/
        public DialProjectNote()
        {

        }
        public DialProjectNote(int surveyDialProjectNoteID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "DialProjectNote()";

            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-note-information");
                data.AddParam("@SurveyDialProjectNoteID", surveyDialProjectNoteID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
                log.AddNote("surveyDialProjectID", surveyDialProjectNoteID);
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
                this.SurveyDialProjectNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyDialProjectNoteID"));
                this.SurveyDialProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyDialProjectID"));
                this.Note = DatabaseConnect.DataRowField(row, "Note");
                this.DialogLeft = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialogLeft"));
                this.DialogTop = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialogTop"));
                this.DialogWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialogWidth"));
                this.DialogHeight = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialogHeight"));
                this.Opacity = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Opacity"));
                this.ShowAtTimeFrame = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowAtTimeFrame"));
                this.BorderColor = DatabaseConnect.DataRowField(row, "BorderColor");
                this.BackgroundColor = DatabaseConnect.DataRowField(row, "BackgroundColor");



                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(DialProjectNote.MasterTableID, fieldName, this.SurveyDialProjectNoteID, fieldValue, trackChanges);
        }
        public static string Update(int surveyDialProjectNoteID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            DialProjectNote dialProjectNote = new DialProjectNote(surveyDialProjectNoteID);
            dialProjectNote.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SurveyDialProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't get the profile to add to");
            }

            if (string.IsNullOrEmpty(this.Note))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a note");
            }

            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-note-add");
                data.AddParam("@SurveyDialProjectID", this.SurveyDialProjectID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyDialProjectNoteID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyDialProjectNoteID > 0)
            {
                this.Update("Note", this.Note);

                

              

                return CMM.JSON.jsonWrite(true, this.SurveyDialProjectNoteID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding Dial Project Note");
            }

        }
        public static string Remove(int surveyDialProjectNoteID)
        {
            CMM.DialProjectNote dialProjectNote = new CMM.DialProjectNote(surveyDialProjectNoteID);
            return dialProjectNote.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }


            return CMM.JSON.jsonWrite(true, "success");
        }

        public string UpdateFormData()
        {
            this.Update("Note", this.Note);
            this.Update("Opacity", this.Opacity);
            this.Update("ShowAtTimeFrame", this.ShowAtTimeFrame);
            this.Update("BorderColor", this.BorderColor);
            this.Update("BackgroundColor", this.BackgroundColor);


            return CMM.JSON.jsonWrite(true, "Finished");

        }
        /******************************************************************************************************/

        public string UpdateFormDataPosition()
        {
            this.Update("DialogTop", this.DialogTop);
            this.Update("DialogLeft", this.DialogLeft);
            return CMM.JSON.jsonWrite(true, "Finished");
        }
        public string UpdateFormDataSize()
        {
            this.Update("DialogWidth", this.DialogWidth);
            this.Update("DialogHeight", this.DialogHeight);
            return CMM.JSON.jsonWrite(true, "Finished");

        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public static DialProjectNote[] List(int surveyDialProjectID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            DialProjectNote[] theList = null;
            int counter = 0;
            string localFunction = "DialProjectNote.List()";

            try
            {

                data.StoredProcedure = "DialProject_Process";
                data.AddParam("@Type", "dial-project-note-list");
                data.AddParam("@SurveyDialProjectID", surveyDialProjectID);
                dt = data.GetData(true, localFunction);
                theList = new DialProjectNote[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new DialProjectNote();
                    theList[counter].LoadRecord(row);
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
            return theList;
        }
        /******************************************************************************************************/


    }
}
