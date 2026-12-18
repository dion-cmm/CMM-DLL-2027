using System;
using System.Data;
using static CMM.Reports.JimProjectStatusReport;

namespace CMM
{

    public class SurveyBengalUnSubscribe
    {
        #region
        //****************************************************************************************************************
        public int MasterTableID = 687;
        //****************************************************************************************************************
        public int SurveyBengalUnsubscribeID = 0;
        public string UnsubscribeEmail = "";
        public string DateAdded = "";
        #endregion

        #region
        public SurveyBengalUnSubscribe(int surveyBengalUnsubscribeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "SurveyBengalUnSubscribe_Process";
                data.AddParam("@Type", "survey-bengal-unsubscribe-information");
                data.AddParam("@SurveyBengalUnsubscribeID", surveyBengalUnsubscribeID);
                dt = data.GetData(true, "SurveyBengalUnSubscribe()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyBengalUnSubscribe()", Functions.WebsiteRootLocation());
                log.AddNote("SurveyBengalUnsubscribeID", SurveyBengalUnsubscribeID);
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
        public SurveyBengalUnSubscribe(string unsubscribeEmail)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            if (!string.IsNullOrEmpty(unsubscribeEmail))
            {
                try
                {
                    data.StoredProcedure = "SurveyBengalUnSubscribe_Process";
                    data.AddParam("@Type", "survey-bengal-unsubscribe-information-by-email");
                    data.AddParam("@UnsubscribeEmail", unsubscribeEmail);
                    dt = data.GetData(true, "SurveyBengalUnSubscribe()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);

                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyBengalUnSubscribe()", Functions.WebsiteRootLocation());
                    log.AddNote("SurveyBengalUnsubscribeID", SurveyBengalUnsubscribeID);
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
        }
        public SurveyBengalUnSubscribe()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyBengalUnsubscribeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalUnsubscribeID"));
                this.UnsubscribeEmail = DatabaseConnect.DataRowField(row, "UnsubscribeEmail");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
            }
            catch (Exception ex)
            {
                
                Log log = new Log("SurveyBengalUnSubscribe.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

         //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {          
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyBengalUnsubscribeID, fieldValue, trackChanges);
        }
        public static string Update(int surveyBengalUnsubscribeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalUnSubscribe SurveyBengalUnSubscribe = new SurveyBengalUnSubscribe(surveyBengalUnsubscribeID);
            SurveyBengalUnSubscribe.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        
        public static string Add(string unsubscribeEmail)
        {
            int surveyBengalUnsubscribeID = 0;

            if (string.IsNullOrEmpty(unsubscribeEmail))
            {
                return CMM.JSON.jsonWrite(false, "Please Enter A Valid Email Address");
            }

            if (!Functions.ValidEmailFormat(unsubscribeEmail))
            {
                return CMM.JSON.jsonWrite(false, "Please Enter A Valid Email Address");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                //make sure the email address is in lower case
                unsubscribeEmail = Functions.LowerCase(unsubscribeEmail);

                CMM.SurveyBengalUnSubscribe surveyBengalUnSubscribe = new CMM.SurveyBengalUnSubscribe(unsubscribeEmail);
                if (surveyBengalUnSubscribe.SurveyBengalUnsubscribeID > 0)
                {
                    return CMM.JSON.jsonWrite(false, "That Email Is Already Unsubsribed");
                }
                //run stored procedure
                data.StoredProcedure = "SurveyBengalUnSubscribe_Process";
                data.AddParam("@Type", "survey-bengal-unsubscribe-add");
                data.AddParam("@UnsubscribeEmail", unsubscribeEmail);
                surveyBengalUnsubscribeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyBengalUnSubscribe.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (surveyBengalUnsubscribeID > 0)
            {
                return CMM.JSON.jsonWrite(true, "You Have Been Unsubscribed");
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There Was A Problem Adding Email"); 
            }


        }
        
        public static SurveyBengalUnSubscribe[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SurveyBengalUnSubscribe[] list = null;

            try
            {
                data.StoredProcedure = "SurveyBengalUnSubscribe_Process";
                data.AddParam("@Type", "survey-bengal-unsubscribe-list");
                dt = data.GetData(true, "SurveyBengalUnSubscribe.List");

                list = new SurveyBengalUnSubscribe[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new SurveyBengalUnSubscribe();

                    list[rowCounter].LoadRecord(row);
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyBengalUnSubscribe.List", Functions.WebsiteRootLocation());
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
        public static SurveyBengalUnSubscribe Find(CMM.SurveyBengalUnSubscribe[] emailList, string emailAddress)
        {

            emailAddress = Functions.LowerCase(emailAddress);

            for (int counter = 0; counter < emailList.Length; counter++)
            {
                CMM.SurveyBengalUnSubscribe surveyBengalUnSubscribe = emailList[counter];

                if (surveyBengalUnSubscribe.UnsubscribeEmail == emailAddress)
                {
                    return surveyBengalUnSubscribe;
                }
            }

            CMM.SurveyBengalUnSubscribe noRecord = new SurveyBengalUnSubscribe();
            return noRecord;
        }

        #endregion


        public class Excel
        {

            public static CMM.FileDownloadLog CreateExcel()
            {
                string reportName = "UnsubscribeList_";
                int userID = CMM.Functions.IntranetUserID();
                string fullFileName = CMM.Reports.GetFullNamePath(userID, reportName);
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFileName);
                string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
                fileDownloadLog = CMM.FileDownloadLog.Add(userID);
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileName);
                
                CMM.SurveyBengalUnSubscribe[] emailList = CMM.SurveyBengalUnSubscribe.List();

                cmmExcel.WriteCellHeader(0, "Email Address", "email", 250);
                cmmExcel.WriteCellHeader(1, "Date Added", "date");

                int rowIndex = 0;
                for (int counter = 0; counter < emailList.Length; counter++)
                {
                    CMM.SurveyBengalUnSubscribe email = emailList[counter];

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, email.UnsubscribeEmail);
                    cmmExcel.WriteCellData(rowIndex, 1,Functions.cmm_date(email.DateAdded),"date");
                }

                cmmExcel.Save();
                return fileDownloadLog;
            }
        }
    } //class SurveyBengalUnSubscribe
}   //namespcae CMM