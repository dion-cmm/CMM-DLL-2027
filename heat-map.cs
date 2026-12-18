using System;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Runtime.Serialization;
using System.IO;
using System.Runtime.Serialization.Json;

namespace CMM
{
    [DataContract]
    [Serializable]
    public class HeatMap
    {
        #region
        private int MasterTableID = 260;

        [DataMember]
        public int HeatMapID = 0;
        [DataMember]
        public int UserSurveyID = 0;
        public int ProjectID = 0;
        public int RoomID = 0;
        public int SurveyQuestionID = 0;
        public int LikeDislike = 0;      
         public string Comment = "";
        [DataMember]
        public int YPoint = 0;
        [DataMember]
        public int XPoint = 0;
        [DataMember]
        public int TimeLoc = 0;

        //for filtering
        public bool FilteredRecord = false;
         public string HeatMapFile = "";

        public bool HideComment = false; //DJR 1.5.19

        public HeatMap() { }
        public HeatMap(int heatMapID)
        {
            string localFunction = "HeatMap()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-information");
                data.AddParam("@HeatMapID", heatMapID);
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
                this.HeatMapID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HeatMapID"));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.RoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RoomID"));
                this.LikeDislike = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LikeDislike"));
                this.XPoint = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "XPoint"));
                this.YPoint = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "YPoint"));
                this.TimeLoc = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeLoc"));
                this.Comment = DatabaseConnect.DataRowField(row, "Comment");
                this.HideComment = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideComment"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Comment.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
     
        public static bool HeatMapComplete(SurveyQuestion surveyQuestion, UserSurvey userSurvey)
        {
            HeatMap[] heatMapList = ListByUserSurvey(surveyQuestion.SurveyQuestionID, userSurvey.UserSurveyID);

            if (heatMapList.Length == 0)
            {
                return false;
            }

            int lastTime = LastTime(surveyQuestion.SurveyQuestionID, userSurvey.UserSurveyID, heatMapList);
            
            if (lastTime >= surveyQuestion.Param_PlayLength)
            {
                return true;
            }

            return false;


        }
        public static int LastTime(int surveyQuestionID, int userSurveyID, HeatMap[] heatMapList = null)
        {
            int lastTime = 0;
            if (heatMapList == null)
            {
                heatMapList = ListByUserSurvey(surveyQuestionID, userSurveyID);
            }           

            for (int counter = 0; counter < heatMapList.Length; counter++)
            {
                HeatMap heatMap = heatMapList[counter];
                if (heatMap.TimeLoc > lastTime)
                {
                    lastTime = heatMap.TimeLoc;
                }
            }

            return lastTime;

        }
        public static HeatMap[] ListByUserSurvey(int surveyQuestionID, int userSurveyID)
        {
            string localFunction = "HeatMap.ListByUserSurvey()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            HeatMap[] theList = new HeatMap[0];

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-list-by-usersurvey");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new HeatMap[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new HeatMap();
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
        public static HeatMap[] ListBySurveyQuestion(int surveyQuestionID)
        {
            string localFunction = "HeatMap.ListBySurveyQuestion()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            HeatMap[] theList = new HeatMap[0];

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-list-by-surveyquestion");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new HeatMap[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new HeatMap();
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
        public static HeatMap[] ListByProject(int projectID)
        {
            string localFunction = "HeatMap.ListByProject()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            HeatMap[] theList = new HeatMap[0];

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-verbatim-data-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new HeatMap[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new HeatMap();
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
        public static SurveyQuestion[] SurveyQuestionList(int projectID)
        {
            string localFunction = "HeatMap.SurveyQuestionList()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestion[] theList = new SurveyQuestion[0];

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-survey-question-list");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyQuestion[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyQuestion();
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.HeatMapID, fieldValue, trackChanges);
        }
        public static string Update(int heatMapID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            HeatMap heatMap = new HeatMap(heatMapID);
            heatMap.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }      
        public string Add()
        {
            string localFunction = "HeatMap.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyHeatMap_Process";
                data.AddParam("@Type", "heat-map-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                this.HeatMapID = data.NewID(true);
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

            if (this.HeatMapID > 0)
            {
                this.Update("UserSurveyID", this.UserSurveyID);
                this.Update("RoomID", this.RoomID);
                this.Update("LikeDislike", this.LikeDislike);
                this.Update("Comment", this.Comment);
                this.Update("XPoint", this.XPoint);

                this.Update("YPoint", this.YPoint);
                this.Update("TimeLoc", this.TimeLoc);
                return CMM.JSON.jsonWrite(true, this.HeatMapID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the comment");

            }




        }        
        #endregion

        public static void MarkCommentHidden(int heatMapID)
        {
            HeatMap.Update(heatMapID, "HideComment", 1);
        }
        public static string BuildHeatMap(int surveyQuestionID)
        {
            HeatMap[] heatMapList = HeatMap.ListBySurveyQuestion(surveyQuestionID);
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            string mediaFilePath = Media.SurveyMediaProjectPath(surveyQuestion.ProjectID) + "\\" + surveyQuestion.Param_Filename;
            string extension = Functions.cmm_right(mediaFilePath, 4);
            string saveAsFileName = surveyQuestion.Param_Filename;
            saveAsFileName = Functions.cmm_replace(saveAsFileName, extension, "");
            saveAsFileName += "_heatmap" + extension;

            string fullSaveAsPath = Media.SurveyMediaProjectPath(surveyQuestion.ProjectID) + "\\" + saveAsFileName; 
            BuildHeatMap(mediaFilePath, fullSaveAsPath, heatMapList);

            return saveAsFileName;
        }
        public static string BuildHeatMapByUserSurvey(int surveyQuestionID, int userSurveyID)
        {
            HeatMap[] heatMapList = HeatMap.ListByUserSurvey(surveyQuestionID, userSurveyID);
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            string mediaFilePath = Media.SurveyMediaProjectPath(surveyQuestion.ProjectID) + "\\" + surveyQuestion.Param_Filename;
            string extension = Functions.cmm_right(mediaFilePath, 4);
            string saveAsFileName = surveyQuestion.Param_Filename;
            saveAsFileName = Functions.cmm_replace(saveAsFileName, extension, "");
            saveAsFileName += "_heatmap_" + userSurveyID + extension;

            string fullSaveAsPath = Media.SurveyMediaProjectPath(surveyQuestion.ProjectID) + "\\" + saveAsFileName;
            BuildHeatMap(mediaFilePath, fullSaveAsPath, heatMapList);

            return saveAsFileName;
            
        }


        public static void BuildHeatMap(string filename, string saveAsFileName, HeatMap[] heatMapList, int radius = 10)
        {

            //get rid of the HidComment
            heatMapList = Array.FindAll(heatMapList, x => x.HideComment == false);

            // NOTE: There are several ways you can load an image
            // this is just using an existing file on disk
            var img = Image.FromFile(filename);
            using (var g = Graphics.FromImage(img))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                SolidBrush mySolidBrush = null;
          
                for (int counter = 0; counter < heatMapList.Length; counter++)
                {
                    HeatMap heatMap = heatMapList[counter];

                    int outerRadius = radius + 2;

                    int xTop = heatMap.XPoint - outerRadius; //radius outline
                    int yTop = heatMap.YPoint - outerRadius;

                    mySolidBrush = new SolidBrush(Color.Black);
                    g.FillEllipse(mySolidBrush, xTop, yTop, outerRadius*2, outerRadius * 2);


                    if (heatMap.LikeDislike == 1)
                    {
                        mySolidBrush = new SolidBrush(Color.Green);
                    }
                    else
                    {
                        mySolidBrush = new SolidBrush(Color.Red);
                    }
                    xTop = heatMap.XPoint - radius; 
                    yTop = heatMap.YPoint - radius;
                    g.FillEllipse(mySolidBrush, xTop, yTop, radius*2, radius*2);
                }

               
            }
            img.Save(saveAsFileName);

        }

        public static string JsonWrite(HeatMap[] heatMapList)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(heatMapList.GetType());
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.WriteObject(stream, heatMapList);
                string result = Encoding.Default.GetString(stream.ToArray());


                return result;
            }
           
        }
        
    }
}
