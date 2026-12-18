using System;
using System.Data;

namespace CMM
{
    public class Audit
    {
        public class SurveyAuditHistory
        {
            public int UserID = 0;
            public int NumCompletes = 0;
             public string DispositionCode = "";
             public string StationName = "";
             public string Email = "";
             public string DataSource = "";

            public SurveyAuditHistory() { }

            public void LoadRecord(DataRow row, string function, string extraFields = "")
            {
                try
                {
                    this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", function));
                    this.NumCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumCompletes", function));
                    this.DispositionCode = DatabaseConnect.DataRowField(row, "DispositionCode", function);
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                    this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyAuditHistory.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }        
        }
        
        public class IPAddressCounts
        {
            public int NumTimes = 0;
            public string IPAddress = "";

            public IPAddressCounts()
            { }

        
           
        }

        public class DuplicateCookie
        {

            public int UserSurveyID1 = 0;
            public string FinalStatus1 = "";
            public int PassFail1 = 0;

            public int UserSurveyID2 = 0;
            public string FinalStatus2 = "";
            public int PassFail2 = 0;

       
        }

        public static string ProcessAudit()
        {
            int surveyID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            string userSurveyIDs = Functions.FormData("UserSurveyID");
            string[] userSurveyIDList = Functions.Split(userSurveyIDs);
            string processOption = Functions.FormData("option");

            for (int counter = 0; counter < userSurveyIDList.Length; counter++)
            {
                int userSurveyID = Functions.cmm_cint(userSurveyIDList[counter]);

                if (userSurveyID > 0)
                {   
                    CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
                    switch (processOption)
                    {
				        case "mark_valid":
                            userSurvey.Update("Audit_Record",0,true);
                            break;
				        case "mark_cmx":
                            userSurvey.Update("FinalStatus","CMX",true);
                            break;
				       
                    }//switch
                }//if userseruvey>0
            }//counter

            Project.UpdateQuotaCount(surveyID);
            return CMM.JSON.jsonWrite(true, "success");

        }

    }

}
