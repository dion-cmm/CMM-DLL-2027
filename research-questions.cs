using System;
using System.Data;

namespace CMM
{
    public class ResearchQuestionPortal
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 38;
        /*************************************************************************/


        private int MasterTableID = 245;

        public int ResearchQuestionID = 0;
         public string DateAdded = "";
         public string Name = "";
         public string Email = "";
         public string Subject = "";
         public string Comments = "";

        public ResearchQuestionPortal()
        {

        }
        public ResearchQuestionPortal(int researchQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ResearchQuestionPortal_Process";
                data.AddParam("@Type", "research-question-information");
                data.AddParam("@ResearchQuestionID", researchQuestionID);
                dt = data.GetData(true, "ResearchQuestionPortal()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("ResearchQuestionID", Functions.WebsiteRootLocation());
                log.AddNote("ResearchQuestionID", researchQuestionID);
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
                this.ResearchQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchQuestionID"));
                this.Name = DatabaseConnect.DataRowField(row, "Name");
                this.Email = DatabaseConnect.DataRowField(row, "Email");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.Subject = DatabaseConnect.DataRowField(row, "Subject");
                this.Comments = DatabaseConnect.DataRowField(row, "Comments");
            }
            catch (Exception ex)
            {
                Log log = new Log("ResearchQuestionPortal.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchQuestionPortal_Process";
                data.AddParam("@Type", "research-question-add");
                 this.ResearchQuestionID = data.NewID(true);

            }
            catch (Exception ex)
            {

                Log log = new Log("ResearchQuestionPortal.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.ResearchQuestionID > 0)
            {
                this.Update("Name", this.Name);
                this.Update("Email", this.Email);
                this.Update("Subject", this.Subject);
                this.Update("Comments", this.Comments);
                return CMM.JSON.jsonWrite(true, this.ResearchQuestionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem ");
            }
        }
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ResearchQuestionID, fieldValue, false);
        }

        public static string SubmitQuestion()
        {
            ResearchQuestionPortal question = new ResearchQuestionPortal();

            //7.2.17
            question.Name = CMM.Functions.FormData("Name");
            question.Email = CMM.Functions.FormData("Email");
            question.Subject = CMM.Functions.FormData("Subject");
            question.Comments = CMM.Functions.FormData("Comments");

            question.Name = Functions.cmm_defaultValue(question.Name, "N/A");
            question.Email = Functions.cmm_defaultValue(question.Email, "N/A");

            if (string.IsNullOrEmpty(question.Subject))
            {
                return JSON.jsonWrite(false, "Please enter a subject");
            }

            if (string.IsNullOrEmpty(question.Comments))
            {
                return JSON.jsonWrite(false, "Need to enter your comments");
            }

            question.Add();

            
            Email email = new CMM.Email(CMM.Email.CONNECT, 79);
            email.EmailRequestID = 141;            
            email.Message = Functions.cmm_replace(email.Message, "{Name}", question.Name);
            email.Message = Functions.cmm_replace(email.Message, "{Email}", question.Email);
            email.Message = Functions.cmm_replace(email.Message, "{Subject}", question.Subject);
            email.Message = Functions.cmm_replace(email.Message, "{Comments}", CMM.Functions.HTMLDecode(question.Comments));            
            email.Send();

            return JSON.jsonWrite(true, "Your information has been submitted");
        }

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ResearchQuestionPortal.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion
            
            return true;


        }

        #endregion
    }
}
