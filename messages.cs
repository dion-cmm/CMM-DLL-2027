using System;
using System.Data;

namespace CMM
{
    public class Messages
    {
        //****************************************************************************************************************   
        public const int MasterTableID = 119;

        public int MessageID = 0;
         public string EnglishText = "";
         public string SpanishText = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        //****************************************************************************************************************     

        //****************************************************************************************************************       
        public Messages()
        {
        }
        public Messages(int messageID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyMessages_Process";
                data.AddParam("@Type", "surveymesssage-information");
                data.AddParam("@MessageID", messageID);
                dt = data.GetData(true, "Messages.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("MessageID", messageID);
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
                this.MessageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MessageID", "Messages"));
                this.EnglishText = DatabaseConnect.DataRowField(row, "EnglishText", "Messages");
                this.SpanishText = DatabaseConnect.DataRowField(row, "SpanishText", "Messages");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", "Messages");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", "Messages");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", "Messages");
                if (string.IsNullOrEmpty(this.SpanishText))
                {
                    this.SpanishText = this.EnglishText;
                }
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("Messages.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.Messages.MasterTableID, fieldName, this.MessageID, fieldValue, trackChanges);
        }
        public static string Update(int messageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Messages message = new Messages(messageID);
            message.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.EnglishText))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter at least english text");
            }
            
            try
            {

                data.StoredProcedure = "SurveyMessages_Process";
                data.AddParam("@Type", "surveymessage-add");
                data.AddParam("@EnglishText", this.EnglishText);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MessageID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MessageID > 0)
            {
                if (!string.IsNullOrEmpty(this.SpanishText))
                {
                    this.Update("SpanishText", this.SpanishText);
                }
                return CMM.JSON.jsonWrite(true, this.MessageID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Message");
            }

        }
        public static string Remove(int messageID)
        {
            CMM.Messages message = new CMM.Messages(messageID);
            return message.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.MessageID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this message");
            }

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }            
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {
            this.Update("EnglishText", this.EnglishText);
            this.Update("SpanishText", this.SpanishText);

            return CMM.JSON.jsonWrite(true, "success");           
        }
        /******************************************************************************************************/
        public static Messages[] List()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Messages[] list = null;

           
            data.StoredProcedure = "SurveyMessages_Process";
            data.AddParam("@Type", "surveymessage-list");
            dt = data.GetData(true, "Function: project.LoadMessages");
            numRows = dt.Rows.Count;

            list = new Messages[numRows];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new Messages();
                list[counter].LoadRecord(row);
                counter++;
            }

            
            return list;

        }

        public static string GetMessage(int messageID, int language = Globals.LANGUAGE_ENGLISH)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Messages message = new Messages();

            try
            {
               
                data.StoredProcedure = "SurveyMessages_Process";
                data.AddParam("@Type", "surveymesssage-information");
                data.AddParam("@MessageID", messageID);
                dt = data.GetData(true, "Function: Messages.GetMessage");

                foreach (DataRow row in dt.Rows)
                {
                    message.LoadRecord(row);
                    break;
                }

                switch (language)
                {
                    case Globals.LANGUAGE_SPANISH:
                        return  message.SpanishText;
                    default:
                        return  message.EnglishText;    
                }
            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("Messages.GetMessage", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return "";
        }

    }

    public class CustomMessages
    {
        #region

        private int MasterTableID = 120;
       

        public int CustomMessageID = 0;
        //    public int ProjectID = 0;
        public int ProjectID = 0;
        public int SurveyQuestionID = 0;
        public int MessageID = 0;
         public string EnglishText = "";
         public string SpanishText = "";

        #endregion
		
        #region

        public CustomMessages()
        {
        }

        public CustomMessages(int customMessageID)
        {
            this.Load(customMessageID);
        }

        #endregion        
    
         #region
        private void Load(int customMessageID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveymesssage-custom-information");
                data.AddParam("@CustomMessageID", customMessageID);
                dt = data.GetData(true, "CustomMessages.Load");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CustomMessages.Load", Functions.WebsiteRootLocation());
                log.AddNote("customMessageID", customMessageID);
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
                this.CustomMessageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomMessageID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.MessageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MessageID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.EnglishText = DatabaseConnect.DataRowField(row, "EnglishText");
                this.SpanishText = DatabaseConnect.DataRowField(row, "SpanishText");           
     
                if (string.IsNullOrEmpty(this.SpanishText))
                {
                    this.SpanishText = this.EnglishText;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Messages.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.CustomMessageID, fieldValue, trackChanges);
        }
        public static void Update(int customMessageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CustomMessages message = new CustomMessages(customMessageID);
            message.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
       
        
        public static void Add(object messageID, object surveyID, object surveyQuestionID, string englishText, string spanishText)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyMessages_Process";
                data.AddParam("@Type", "surveymessage-custom-add");
                data.AddParam("@MessageID", Functions.cmm_cint(messageID));
                data.AddParam("@ProjectID", Functions.cmm_cint(surveyID));
                data.AddParam("@SurveyQuestionID", Functions.cmm_cint(surveyQuestionID));
                data.AddParam("@EnglishText", englishText);
                data.AddParam("@SpanishText", spanishText);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CustomMessages.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }

        public static void Remove(object messageID, object surveyID, object surveyQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyMessages_Process";
                data.AddParam("@Type", "surveymessage-custom-remove");
                data.AddParam("@MessageID", Functions.cmm_cint(messageID));
                data.AddParam("@ProjectID", Functions.cmm_cint(surveyID));
                data.AddParam("@SurveyQuestionID", Functions.cmm_cint(surveyQuestionID));
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CustomMessages.Delete", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
       
        
	

        #endregion
    
    }//CustomMessages
}
