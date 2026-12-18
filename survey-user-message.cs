using System;
using System.Data;

namespace CMM
{
    public class SurveyUserMessage
    {

        #region
        private int MasterTableID = 153;
        
        public int SurveyUserMessageID = 0;
        public int UserSurveyID = 0;
         public string MessageText = "";
         public string MessageResponseText = "";
         public string DateRead = "";
         public string DateResponded = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        public SurveyUserMessage() { }
        public SurveyUserMessage(int surveyUserMessageID)
        {
            string localFunction = "SurveyUserMessage()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyUserMessage_Process";
                data.AddParam("@Type", "survey-user-message-information");
                data.AddParam("@SurveyUserMessageID", surveyUserMessageID);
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
                this.SurveyUserMessageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyUserMessageID"));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));                
                this.MessageText = DatabaseConnect.DataRowField(row, "MessageText");
                this.MessageResponseText = DatabaseConnect.DataRowField(row, "MessageResponseText");
                this.DateRead = DatabaseConnect.DataRowField(row, "DateRead");
                this.DateResponded = DatabaseConnect.DataRowField(row, "DateResponded");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyPost.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static SurveyUserMessage[] List(int userSurveyID)
        {
            string localFunction = "SurveyUserMessage.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyUserMessage[] theList = new SurveyUserMessage[0];

            try
            {
               
                data.StoredProcedure = "SurveyUserMessage_Process";
                data.AddParam("@Type", "survey-user-message-list");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyUserMessage[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyUserMessage();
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyUserMessageID, fieldValue, trackChanges);
        }
        public static string Update(int surveyUserMessageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyUserMessage surveyUserMessage = new SurveyUserMessage(surveyUserMessageID);
            surveyUserMessage.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "SurveyUserMessage.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "SurveyUserMessage_Process";
                data.AddParam("@Type", "survey-user-message-add");
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                this.SurveyUserMessageID = data.NewID(true);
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

            if (this.SurveyUserMessageID > 0)
            {
                this.Update("MessageText", this.MessageText);
                return CMM.JSON.jsonWrite(true, this.SurveyUserMessageID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the message");

            }


        }
        public string UpdateRead()
        {
            if (string.IsNullOrEmpty(this.DateRead))
            {
                this.Update("DateRead", "getdate()");
            }           
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UpdateResponded()
        {
            if (string.IsNullOrEmpty(this.DateResponded))
            {
                this.Update("DateResponded", "getdate()");
                this.Update("MessageResponseText", this.MessageResponseText);
            }
            return CMM.JSON.jsonWrite(true, "success");
        }

         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }

        #endregion



    }
}
