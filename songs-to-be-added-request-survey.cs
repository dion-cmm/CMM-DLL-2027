using System;
using System.Data;

namespace CMM
{
    public class SongsToBeAddedSurvey
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 143;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 421;
        /************************************************************************************************/

        /*************************************************************************/
        public int SongsToBeAddedSurveyID = 0;
         public string ProgramDirector = "";
         public string StationCalls = "";
        public int FormatID = 0;
         public string SongPriority1 = "";
         public string SongPriority2 = "";
         public string SongPriority3 = "";
        public string OtherSongs = "";
        public string AdditionalNotes = "";
         public string DateAdded = "";
        public int VersionType = 0;


        public string CategoryChangeA = "";
        public string CategoryChangeB = "";
        public string CategoryChangeC = "";
        public string CategoryChangeR1 = "";


        //for filtering
        public bool ValidRecord = false;
        /*************************************************************************/

        /************************************************************************************************/
        public SongsToBeAddedSurvey() { }
        public SongsToBeAddedSurvey(int songsToBeAddedSurveyID)
        {
            string localFunction = "SongsToBeAddedSurvey({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            
            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-information");
                data.AddParam("@SongsToBeAddedSurveyID", songsToBeAddedSurveyID);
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
            string localFunction = "SongsToBeAdded.LoadRecord(" + function + ")";
            try
            {
                this.SongsToBeAddedSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsToBeAddedSurveyID", localFunction));
                this.ProgramDirector = DatabaseConnect.DataRowField(row, "ProgramDirector", localFunction);
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", localFunction);
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.SongPriority1 = DatabaseConnect.DataRowField(row, "SongPriority1", localFunction);
                this.SongPriority2 = DatabaseConnect.DataRowField(row, "SongPriority2", localFunction);
                this.SongPriority3 = DatabaseConnect.DataRowField(row, "SongPriority3", localFunction);
                this.OtherSongs = DatabaseConnect.DataRowField(row, "OtherSongs", localFunction);
                this.AdditionalNotes = DatabaseConnect.DataRowField(row, "AdditionalNotes", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);


                this.VersionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VersionType", localFunction));
                this.CategoryChangeA = DatabaseConnect.DataRowField(row, "CategoryChangeA", localFunction);
                this.CategoryChangeB = DatabaseConnect.DataRowField(row, "CategoryChangeB", localFunction);
                this.CategoryChangeC = DatabaseConnect.DataRowField(row, "CategoryChangeC", localFunction);
                this.CategoryChangeR1 = DatabaseConnect.DataRowField(row, "CategoryChangeR1", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongsToBeAddedSurvey.Add()";

            if (string.IsNullOrEmpty(this.ProgramDirector))
            {
                return JSON.jsonWrite(false, "Please enter a Program Director");
            }

            if (string.IsNullOrEmpty(this.StationCalls))
            {
                return JSON.jsonWrite(false, "Please enter a Station");
            }

            try
            {

                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-add");
                data.AddParam("@ProgramDirector", this.ProgramDirector);
                this.SongsToBeAddedSurveyID = data.NewID(true);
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

            if (this.SongsToBeAddedSurveyID > 0)
            {
                this.Update("FormatID", this.FormatID);
                this.Update("StationCalls", this.StationCalls);
                this.Update("SongPriority1", this.SongPriority1);
                this.Update("SongPriority2", this.SongPriority2);
                this.Update("SongPriority3", this.SongPriority3);
                this.Update("OtherSongs", this.OtherSongs);
                this.Update("AdditionalNotes", this.AdditionalNotes);
            }

            return JSON.jsonWrite(true, this.SongsToBeAddedSurveyID.ToString());
        }
        public string AddAlternative()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongsToBeAddedSurvey.AddAlternative()";

            if (string.IsNullOrEmpty(this.ProgramDirector))
            {
                return JSON.jsonWrite(false, "Please enter a Program Director");
            }

            if (string.IsNullOrEmpty(this.StationCalls))
            {
                return JSON.jsonWrite(false, "Please enter a Station");
            }

            try
            {

                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-add");
                data.AddParam("@ProgramDirector", this.ProgramDirector);
                this.SongsToBeAddedSurveyID = data.NewID(true);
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

            if (this.SongsToBeAddedSurveyID > 0)
            {
                this.Update("FormatID", this.FormatID);
                this.Update("StationCalls", this.StationCalls);
                this.Update("VersionType", 2);
                this.Update("CategoryChangeA", this.CategoryChangeA);
                this.Update("CategoryChangeB", this.CategoryChangeB);
                this.Update("CategoryChangeC", this.CategoryChangeC);
                this.Update("CategoryChangeR1", this.CategoryChangeR1);
                this.Update("AdditionalNotes", this.AdditionalNotes);
            }

            return JSON.jsonWrite(true, this.SongsToBeAddedSurveyID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(SongsToBeAddedSurvey.MasterTableID, fieldName, this.SongsToBeAddedSurveyID, fieldValue);
        }
        public static void Update(int songsToBeAddedSurveyID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongsToBeAddedSurvey songsToBeAddedSurvey = new SongsToBeAddedSurvey(songsToBeAddedSurveyID);
            songsToBeAddedSurvey.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            SongsToBeAddedSurvey songsToBeAddedSurvey = new SongsToBeAddedSurvey(this.SongsToBeAddedSurveyID);
            songsToBeAddedSurvey.Update("DateRemoved", "getdate()");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static Format[] GetAvailableFormatList()
        {
            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.AllowForSongsToBeAddedSurvey == true);
            return formatList;
        }
        public static SongsToBeAddedSurvey[] List()
        {
            string localFunction = "SongsToBeAddedSurvey.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsToBeAddedSurvey[] theList = new SongsToBeAddedSurvey[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-list");
                dt = data.GetData(true, localFunction);
                theList = new SongsToBeAddedSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongsToBeAddedSurvey();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
        public static SongsToBeAddedSurvey[] ListByDate(string filterDate)
        {
            string localFunction = "SongsToBeAddedSurvey.ListByDate";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsToBeAddedSurvey[] theList = new SongsToBeAddedSurvey[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-list-by-date");
                data.AddParam("@FilterDate", filterDate);
                dt = data.GetData(true, localFunction);
                theList = new SongsToBeAddedSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongsToBeAddedSurvey();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/


        

       
    }
    public class SongsToBeAddedSurveyRequest
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 144;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 422;
        /************************************************************************************************/

        /*************************************************************************/
        public int SongsToBeAddedSurveyRequestID = 0;
         public string SongsToBeAddedSurveyRequestName = "";
        public int PersonnelID = 0;
        public string FormatList = "";

        public int TimeFrameTypeID = 0;
        public int TimeFrame = 0;

        public int FrequencyType = 0;
        public int FrequencyTypeSub = 0;
        public string FrequencyTypeDayOfMonth = "";
        public string FrequencyTypeDayOfWeek = "";
        public string FrequencyTypeMonthDayOfWeek = "";
        public int FrequencyTypeEverWeekNum = 0;
        public string FrequencyTypeWeek = "";
        public bool FrequencyTypeCreateNow = false;
        public int ReportStatus = 0;

        public string FrequencyNextRunDate = "";
        public string FrequencyLastRunDate = "";
        public int PersonnelFileDownloadID = 0;
        public int TimesDownloaded = 0;
        public string LastDownloaded = "";
        public string OtherEmails = "";

        public int MaxSongsToBeAddedSurveyID = 0;

         public string DateAdded = "";
        public string AddedBy = "";
         public string RemovedBy = "";
         public string DateRemoved = "";

        public int SurveyRequestType = 0; //1-Songs To Be Added; 2-Early Indictor

        //for filtering
        public bool ValidRecord = false;

        //for sending
        public string Filename = "";
        public string FullFilePath = "";
        public bool ProcessSuccess = false;
         public string ProcessErrorMessage = "";

        /*************************************************************************/

        /************************************************************************************************/
        public SongsToBeAddedSurveyRequest() { }
        public SongsToBeAddedSurveyRequest(int songsToBeAddedSurveyRequestID)
        {
            string localFunction = "SongsToBeAddedSurveyRequest({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-request-information");
                data.AddParam("@SongsToBeAddedSurveyRequestID", songsToBeAddedSurveyRequestID);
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
            string localFunction = "SongsToBeAddedSurveyRequest.LoadRecord(" + function + ")";
            try
            {
                this.SongsToBeAddedSurveyRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsToBeAddedSurveyRequestID", localFunction));
                this.SongsToBeAddedSurveyRequestName = DatabaseConnect.DataRowField(row, "SongsToBeAddedSurveyRequestName", localFunction);
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.FormatList = DatabaseConnect.DataRowField(row, "FormatList", localFunction);
                this.TimeFrameTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeFrameTypeID", localFunction));
                this.TimeFrame = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeFrame", localFunction));
                this.FrequencyType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyType", localFunction));
                this.FrequencyTypeSub = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyTypeSub", localFunction));
                this.FrequencyTypeDayOfMonth = DatabaseConnect.DataRowField(row, "FrequencyTypeDayOfMonth", localFunction);
                this.FrequencyTypeDayOfWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeDayOfWeek", localFunction);
                this.FrequencyTypeMonthDayOfWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeMonthDayOfWeek", localFunction);
                this.FrequencyTypeEverWeekNum = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyTypeEverWeekNum", localFunction));
                this.FrequencyTypeWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeWeek", localFunction);
                this.FrequencyTypeMonthDayOfWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeMonthDayOfWeek", localFunction);
                this.FrequencyNextRunDate = DatabaseConnect.DataRowField(row, "FrequencyNextRunDate", localFunction);
                this.FrequencyLastRunDate = DatabaseConnect.DataRowField(row, "FrequencyLastRunDate", localFunction);
                this.FrequencyTypeCreateNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FrequencyTypeCreateNow", localFunction));
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus", localFunction));
                this.MaxSongsToBeAddedSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxSongsToBeAddedSurveyID", localFunction));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded", localFunction));
                this.LastDownloaded = DatabaseConnect.DataRowField(row, "LastDownloaded", localFunction);
                this.OtherEmails = DatabaseConnect.DataRowField(row, "OtherEmails", localFunction);

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.SurveyRequestType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRequestType", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongsToBeAddedSurveyRequest.Add()";

            
            try
            {

                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-request-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SongsToBeAddedSurveyRequestID = data.NewID(true);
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

            if (this.SongsToBeAddedSurveyRequestID > 0)
            {
           
            }

            return JSON.jsonWrite(true, this.SongsToBeAddedSurveyRequestID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(SongsToBeAddedSurveyRequest.MasterTableID, fieldName, this.SongsToBeAddedSurveyRequestID, fieldValue);
        }
        public static void Update(int songsToBeAddedSurveyRequestID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(songsToBeAddedSurveyRequestID);
            songsToBeAddedSurveyRequest.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(this.SongsToBeAddedSurveyRequestID);
            songsToBeAddedSurveyRequest.Update("DateRemoved", "getdate()");
            songsToBeAddedSurveyRequest.Update("RemovedBy", Functions.CurrentUser());
        }
        public static void Remove(int songsToBeAddedSurveyRequestID)
        {
            SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(songsToBeAddedSurveyRequestID);
            songsToBeAddedSurveyRequest.Remove();
        }
        public static string UpdateSettings()
        {
            int stepNumber = CMM.Functions.FormDataNumber("SongsToBeAddedSurveyRequestStepNumber");
            int songsToBeAddedSurveyRequestID = CMM.Functions.FormDataNumber("SongsToBeAddedSurveyRequestID");
            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            CMM.SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(songsToBeAddedSurveyRequestID);
            CMM.Personnel personnel = new Personnel(personnelID);
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongsToBeAddedSurveyRequest.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            /**********************************************/
            /*  Report Name */
            /**********************************************/
            #region
            //make sure we have a report name
            string songsToBeAddedSurveyRequestName = Functions.FormData("SongsToBeAddedSurveyRequestName");
            int surveyRequestType = Functions.FormDataNumber("SurveyRequestType");

            if (string.IsNullOrEmpty(songsToBeAddedSurveyRequestName))
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(1232));
            }

            if (songsToBeAddedSurveyRequestID == 0)
            {
                songsToBeAddedSurveyRequest.PersonnelID = personnelID;
                songsToBeAddedSurveyRequest.Add();
            }
            else
            {
                //grab the one we are working on
                songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(songsToBeAddedSurveyRequestID);
            }


            if (songsToBeAddedSurveyRequest.SongsToBeAddedSurveyRequestID == 0)
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(1233));
            }
            //let's update the report name and move on
            songsToBeAddedSurveyRequest.Update("SongsToBeAddedSurveyRequestName", songsToBeAddedSurveyRequestName);
            songsToBeAddedSurveyRequest.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
            songsToBeAddedSurveyRequest.Update("SurveyRequestType", surveyRequestType);
            #endregion

            /**********************************************/
            /*  Format Name */
            /**********************************************/
            #region
            int formatTypeID = Functions.FormDataNumber("FormatTypeID");
            string formatList = "";
            switch (formatTypeID)
            {
                case 0: //all
                    formatList = "0";
                    break;
                case 1: //specific
                    formatList = Functions.FormData("FormatID");
                    break;
            }
            songsToBeAddedSurveyRequest.Update("FormatList", formatList);
            #endregion

            /**********************************************/
            /*  Time Frame */
            /**********************************************/
            #region
            int timeFrameTypeID = Functions.FormDataNumber("TimeFrameTypeID");
            int timeFrame = Functions.FormDataNumber("TimeFrame");            
            songsToBeAddedSurveyRequest.Update("TimeFrameTypeID", timeFrameTypeID);
            songsToBeAddedSurveyRequest.Update("TimeFrame", timeFrame);

            #endregion

            /**********************************************/
            /*  Frequency Settings */
            /**********************************************/
            #region
            int frequencyType = CMM.Functions.FormDataNumber("FrequencyType");
            int frequencyTypeSub = CMM.Functions.FormDataNumber("FrequencyTypeSub");
            string frequencyTypeDayOfMonth = Functions.FormData("FrequencyTypeDayOfMonth");
            string frequencyTypeDayOfWeek = Functions.FormData("FrequencyTypeDayOfWeek");
            string frequencyTypeMonthDayOfWeek = Functions.FormData("FrequencyTypeMonthDayOfWeek");
            string frequencyDateToRun = CMM.Functions.cmm_date(Functions.FormData("FrequencyDateToRun"));
            int frequencyTypeEverWeekNum = CMM.Functions.FormDataNumber("FrequencyTypeEverWeekNum");
            int frequencyTypeCreateNow = CMM.Functions.FormDataNumber("FrequencyTypeCreateNow");
            string frequencyTypeWeek = Functions.FormData("FrequencyTypeWeek");
            
            switch (frequencyType)
            {
                case 1: //one time
                    #region                  
                    //we are good, so blank out the other options
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeEverWeekNum = 0;
                    frequencyTypeWeek = "";
                    frequencyTypeCreateNow = 1;
                    break;
                #endregion
                case 2: //Every Week
                    #region                    
                    //we are good, so reset the other variables
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";

                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 3: //Every Month
                    #region
                    switch (frequencyTypeSub)
                    {
                        case 1: //specific days
                            #region                            
                            //we are good, so blank out the other options
                            frequencyTypeWeek = "";
                            frequencyTypeDayOfWeek = "";
                            frequencyTypeMonthDayOfWeek = "";
                            frequencyTypeEverWeekNum = 0;
                            #endregion
                            break;
                        case 2: //SpecificWeeks
                            #region                            
                            frequencyTypeEverWeekNum = 0;
                            #endregion
                            break;
                    }
                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 4: //right now
                    #region
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeEverWeekNum = 0;
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 5: //Whenever Project is Ready
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeEverWeekNum = 0;
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    break;
            }
            songsToBeAddedSurveyRequest.Update("FrequencyType", frequencyType);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeSub", frequencyTypeSub);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeDayOfMonth", frequencyTypeDayOfMonth);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeDayOfWeek", frequencyTypeDayOfWeek);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeEverWeekNum", frequencyTypeEverWeekNum);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeWeek", frequencyTypeWeek);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeMonthDayOfWeek", frequencyTypeMonthDayOfWeek);
            songsToBeAddedSurveyRequest.Update("FrequencyTypeCreateNow", frequencyTypeCreateNow);
            #endregion;



            /**********************************************/
            /*  Other Emails */
            /**********************************************/
            string emailList = Functions.FormData("OtherEmails");
            songsToBeAddedSurveyRequest.Update("OtherEmails", emailList);

            /**********************************************/
            /**********************************************/
            songsToBeAddedSurveyRequest.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);

            return JSON.jsonWrite(true, songsToBeAddedSurveyRequest.SongsToBeAddedSurveyRequestID.ToString());

        }
        
        
            /************************************************************************************************/
        public static SongsToBeAddedSurveyRequest[] ListByPersonnel(int personnelID)
        {
            string localFunction = "SongsToBeAddedSurveyRequest.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsToBeAddedSurveyRequest[] theList = new SongsToBeAddedSurveyRequest[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-request-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new SongsToBeAddedSurveyRequest[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongsToBeAddedSurveyRequest();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
        public static SongsToBeAddedSurveyRequest[] ListToProcess()
        {
            string localFunction = "ListToProcess.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsToBeAddedSurveyRequest[] theList = new SongsToBeAddedSurveyRequest[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "SongsToBeAddedSurvey_Process";
                data.AddParam("@Type", "songs-to-be-added-survey-request-list-to-process");
                dt = data.GetData(true, localFunction);
                theList = new SongsToBeAddedSurveyRequest[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongsToBeAddedSurveyRequest();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongsToBeAddedSurveyRequest.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion


            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.SongsToBeAddedSurveyRequestAccess))
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
        /************************************************************************************************/

        /************************************************************************************************/
         public string DownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON)
        {
            string link = "";

            if ((this.PersonnelFileDownloadID > 0) && (this.ReportStatus == CMM.ReportStatus.REPORT_STATUS_DOWNLOAD))
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType);
                
            }

            return link;
        }
        public void ComputeNextRunDate()
        {
            bool createNow = this.FrequencyTypeCreateNow;
            CMM.FrequencyRun frequencyRun = CMM.FrequencyRun.ComputeNextRunDate(this);
            this.FrequencyNextRunDate = frequencyRun.FrequencyNextRunDate;
            this.Update("FrequencyNextRunDate", this.FrequencyNextRunDate);

            if (createNow)
            {
                SongsToBeAddedSurveyRequest.ProcessRequest(this.SongsToBeAddedSurveyRequestID);
            }

        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static void ProcessRequestList()
        {
            SongsToBeAddedSurveyRequest[] requestList = ListToProcess();

            for (int counter = 0; counter < requestList.Length; counter++)
            {
                SongsToBeAddedSurveyRequest request = requestList[counter];
                request.ProcessRequest();
            }

        }
        public static void ProcessRequest(int songsToBeAddedSurveyRequestID)
        {
            SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest = new SongsToBeAddedSurveyRequest(songsToBeAddedSurveyRequestID);

            switch (songsToBeAddedSurveyRequest.SurveyRequestType)
            {
                case 1:
                    songsToBeAddedSurveyRequest.ProcessRequestSongsToBeAdded();
                    break;
                case 2:
                    songsToBeAddedSurveyRequest.ProcessRequestEarlyIndicatorProgram();
                    break;
            }
        }
        public void ProcessRequest()
        {
            ProcessRequestSongsToBeAdded(); //songs to be added
            ProcessRequestEarlyIndicatorProgram(); //early indic
        }
        public void ProcessRequestSongsToBeAdded()
        {
            //let's get a list of all the entries
            SongsToBeAddedSurvey[] songsToBeAddedSurveyList = SongsToBeAddedSurvey.List();

            //now let's filter based on format
            #region
            if (this.FormatList != "0") //not all
            {
                for (int counter = 0; counter < songsToBeAddedSurveyList.Length; counter++)
                {
                    SongsToBeAddedSurvey songsToBeAddedSurvey = songsToBeAddedSurveyList[counter];
                    songsToBeAddedSurvey.ValidRecord = false;

                    string[] formatArray = Functions.Split(this.FormatList);
                    for (int formatCounter =0; formatCounter < formatArray.Length; formatCounter++)
                    {
                        int formatID = Functions.cmm_cint(formatArray[formatCounter]);
                        if (songsToBeAddedSurvey.FormatID == formatID)
                        {
                            songsToBeAddedSurvey.ValidRecord = true;
                        }
                    }
                }

                songsToBeAddedSurveyList = Array.FindAll(songsToBeAddedSurveyList, x => x.ValidRecord == true);
            }
            #endregion

            //now let's filter on time frame
            #region
            switch (this.TimeFrameTypeID)
            {
                case 0:  //new records since
                    //get the records that are greater than the last
                    songsToBeAddedSurveyList = Array.FindAll(songsToBeAddedSurveyList, x => x.SongsToBeAddedSurveyID > this.MaxSongsToBeAddedSurveyID);
                    break;
                case 1: //all records
                    //do nothing
                    break;
                case 2: //records in last week
                    string lastDate = Functions.DateAdd(Functions.Today(), "w", -this.TimeFrame);

                    for (int counter = 0; counter < songsToBeAddedSurveyList.Length; counter++)
                    {
                        SongsToBeAddedSurvey songsToBeAddedSurvey = songsToBeAddedSurveyList[counter];
                        songsToBeAddedSurvey.ValidRecord = false;

                        int dateDiff = Functions.cmm_dateDiff(Functions.cmm_date(songsToBeAddedSurvey.DateAdded), lastDate, "d");

                        if (dateDiff > 0)
                        {
                            songsToBeAddedSurvey.ValidRecord = true;

                        }
                    }
                    songsToBeAddedSurveyList = Array.FindAll(songsToBeAddedSurveyList, x => x.ValidRecord == true);

                    break;
            }
            #endregion


            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongsToBeAddedSurvey.CriticalMassMediaAppID) ;
            this.GetFullPath(1, cmmApp.DownloadFileTypeFolder);


          
            SongsToBeAddedSurveyRequest.Excel.GenerateExcelFile(this, songsToBeAddedSurveyList);


            this.FrequencyLastRunDate = DateTime.Now.ToString();
            this.Update("FrequencyLastRunDate", "getdate()");
            this.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
            this.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD);

            //let's build the file download
            #region
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(this.PersonnelID);

            downloadLog.CriticalMassMediaAppID = SongsToBeAddedSurvey.CriticalMassMediaAppID;
            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);


            downloadLog.FileName = this.Filename;
            downloadLog.Update("FileName", downloadLog.FileName);
            downloadLog.ReportID = this.SongsToBeAddedSurveyRequestID;
            downloadLog.Update("ReportID", downloadLog.ReportID);

            this.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
            this.Update("PersonnelFileDownloadID", this.PersonnelFileDownloadID);


            //turn of the Create Now process
            this.FrequencyTypeCreateNow = false;
            this.Update("FrequencyTypeCreateNow", 0);

            if (this.FrequencyType == 1)
            {
                this.FrequencyType = 0;
                this.Update("FrequencyType", this.FrequencyType);
            }

            //compute the next run date
            this.ComputeNextRunDate();

            //send out the email that it's finished
            SongsToBeAddedSurveyRequest.SendReportEmail(this);
            #endregion                      
        }
        public void ProcessRequestEarlyIndicatorProgram()
        {
            //let's get a list of all the entries
            EarlyIndicatorProgramSurvey[] earlyIndicatorProgramSurveyList = EarlyIndicatorProgramSurvey.List();

            //now let's filter based on format
            #region
            if (this.FormatList != "0") //not all
            {
                for (int counter = 0; counter < earlyIndicatorProgramSurveyList.Length; counter++)
                {
                    EarlyIndicatorProgramSurvey earlyIndicatorProgramSurvey = earlyIndicatorProgramSurveyList[counter];
                    earlyIndicatorProgramSurvey.ValidRecord = false;

                    string[] formatArray = Functions.Split(this.FormatList);
                    for (int formatCounter = 0; formatCounter < formatArray.Length; formatCounter++)
                    {
                        int formatID = Functions.cmm_cint(formatArray[formatCounter]);
                        if (earlyIndicatorProgramSurvey.FormatID == formatID)
                        {
                            earlyIndicatorProgramSurvey.ValidRecord = true;
                        }
                    }
                }

                earlyIndicatorProgramSurveyList = Array.FindAll(earlyIndicatorProgramSurveyList, x => x.ValidRecord == true);
            }
            #endregion

            //now let's filter on time frame
            #region
            switch (this.TimeFrameTypeID)
            {
                case 0:  //new records since
                    //get the records that are greater than the last
                    earlyIndicatorProgramSurveyList = Array.FindAll(earlyIndicatorProgramSurveyList, x => x.EarlyIndicatorProgramSurveyID > this.MaxSongsToBeAddedSurveyID);
                    break;
                case 1: //all records
                    //do nothing
                    break;
                case 2: //records in last week
                    string lastDate = Functions.DateAdd(Functions.Today(), "w", -this.TimeFrame);

                    for (int counter = 0; counter < earlyIndicatorProgramSurveyList.Length; counter++)
                    {
                        EarlyIndicatorProgramSurvey earlyIndicatorProgramSurvey = earlyIndicatorProgramSurveyList[counter];
                        earlyIndicatorProgramSurvey.ValidRecord = false;

                        int dateDiff = Functions.cmm_dateDiff(Functions.cmm_date(earlyIndicatorProgramSurvey.DateAdded), lastDate, "d");

                        if (dateDiff > 0)
                        {
                            earlyIndicatorProgramSurvey.ValidRecord = true;

                        }
                    }
                    earlyIndicatorProgramSurveyList = Array.FindAll(earlyIndicatorProgramSurveyList, x => x.ValidRecord == true);

                    break;
            }
            #endregion

            if (earlyIndicatorProgramSurveyList.Length > 0)  //djr 2.8.22
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongsToBeAddedSurvey.CriticalMassMediaAppID);

                this.GetFullPath(2, cmmApp.DownloadFileTypeFolder);

                EarlyIndicatorProgramSurvey.Excel.GenerateExcelFile(this, earlyIndicatorProgramSurveyList);


                this.FrequencyLastRunDate = DateTime.Now.ToString();
                this.Update("FrequencyLastRunDate", "getdate()");
                this.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                this.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD); 

                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(this.PersonnelID);

                downloadLog.CriticalMassMediaAppID = CMM.SongsToBeAddedSurvey.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);


                downloadLog.FileName = this.Filename;
                downloadLog.Update("FileName", downloadLog.FileName);
                downloadLog.ReportID = this.SongsToBeAddedSurveyRequestID;
                downloadLog.Update("ReportID", downloadLog.ReportID);

                this.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                this.Update("PersonnelFileDownloadID", this.PersonnelFileDownloadID);


                //turn of the Create Now process
                this.FrequencyTypeCreateNow = false;
                this.Update("FrequencyTypeCreateNow", 0);

                if (this.FrequencyType == 1)
                {
                    this.FrequencyType = 0;
                    this.Update("FrequencyType", this.FrequencyType);
                }

                //compute the next run date
                this.ComputeNextRunDate();

                //send out the email that it's finished
                SongsToBeAddedSurveyRequest.SendReportEmail(this);
                #endregion
            }

        }

        public static void SendReportEmail(SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest)
        {
            //and who to send it to
            Personnel personnel = new Personnel(songsToBeAddedSurveyRequest.PersonnelID);

            string fullEmailList = personnel.Email;
            string[] otherEmailList = Functions.Split(songsToBeAddedSurveyRequest.OtherEmails, "line");
            for (int emailCounter = 0; emailCounter < otherEmailList.Length; emailCounter++)
            {
                string otherEmail = Functions.cmm_cstr(otherEmailList[emailCounter]);
                if (!string.IsNullOrEmpty(otherEmail))
                {
                    fullEmailList += ";" + otherEmail;
                }
            }

            string[] sendEmailList = Functions.Split(fullEmailList, ";");
            for (int emailCounter= 0; emailCounter < sendEmailList.Length; emailCounter++)
            {
                string sendEmail = sendEmailList[emailCounter];

                Email email = null;

                switch (songsToBeAddedSurveyRequest.SurveyRequestType)
                {
                    case 1:
                        //build the new email
                        email = new Email(Email.CONNECT, 174);
                        break;
                    case 2:
                        //build the new email
                        email = new Email(Email.CONNECT, 185);
                        break;

                }
                email.To = sendEmail;

                //make updates to subject and message
                email.Subject = Functions.cmm_replace(email.Subject, "[REQUEST_NAME]", songsToBeAddedSurveyRequest.SongsToBeAddedSurveyRequestName);
                email.Message = Functions.cmm_replace(email.Message, "[REQUEST_NAME]", songsToBeAddedSurveyRequest.SongsToBeAddedSurveyRequestName);

                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(songsToBeAddedSurveyRequest.PersonnelFileDownloadID);

                string downloadLink = fileDownloadLog.CreateDownloadLink(CMM.FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report");
                email.Message = Functions.cmm_replace(email.Message, "[REPORT_LINK]", downloadLink);

                //send to individual user
                email.CriticalMassMediaAppID = SongsToBeAddedSurveyRequest.CriticalMassMediaAppID;
                email.Send();
            }
           

           
        }

        public void GetFullPath(int requestType, string fileType)
        {
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += fileType + "\\";
                Functions.DirectoryCreate(folderPath);
                       

                folderPath += this.SongsToBeAddedSurveyRequestID + "\\";
                Functions.DirectoryCreate(folderPath);

                string fileName = "";

                switch (requestType)
                {
                    case 1: //songs to be added
                        fileName = "Songs_To_Be_Added_";
                        break;
                    case 2: //eip
                        fileName = "Early_Indicator_";
                        break;
                }
                fileName += this.SongsToBeAddedSurveyRequestName;
                fileName = Functions.CleanFileName(fileName);

                
                string timeStamp = Functions.DateTimeStamp();
                fileName += "_" + timeStamp;
                fileName += ".xlsx";

                this.Filename = fileName;
                this.FullFilePath = folderPath + this.Filename;
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the folder structure";
            }


        }
        /************************************************************************************************/

        //**************************************************************************************//        
        public class Excel
        {
            public static void GenerateExcelFile(SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest, SongsToBeAddedSurvey[] songsToBeAddedList)
            {
                string localFunction = "SongsToBeAddedSurveyRequest.Excel.GenerateExcelFile";

                int rowIndex = 0;
                int columnIndex = 0;
                int maxSongsToBeAddedSurveyID = 0;
                int worksheetCounter = -1;
                try
                {
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(songsToBeAddedSurveyRequest.FullFilePath, false);
                    cmmExcelFile.FreezeHeader();

                    worksheetCounter++;
                    string tabName = "Songs To Be Added - Main";
                    cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);

                    /******************************/
                    //Header Row
                    /******************************/
                    #region

                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Entry\nDate", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Program Director", "", 175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");


                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 1", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 2", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 3", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Other\nSongs", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Additional\nNotes", "", 400);


                    #endregion

                    //count how many options/breakouts we want to show we need               
                    for (int recordCounter = 0; recordCounter < songsToBeAddedList.Length; recordCounter++)
                    {
                        #region
                        SongsToBeAddedSurvey record = songsToBeAddedList[recordCounter];

                        if (record.VersionType == 1)
                        {
                            if (maxSongsToBeAddedSurveyID == 0)
                            {
                                maxSongsToBeAddedSurveyID = record.SongsToBeAddedSurveyID;
                            }
                            CMM.Format cmmFormat = new Format(record.FormatID);

                            rowIndex++;

                            //rank
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cstr(CMM.Functions.cmm_datetime(record.DateAdded)), "datetime");

                            //program director
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ProgramDirector);

                            //station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.StationCalls);

                            //format
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName);


                            //SongPriority1
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority1);

                            //SongPriority2
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority2);

                            //SongPriority3
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority3);

                            //Other Songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.OtherSongs);

                            //Additioan
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.AdditionalNotes, "", "");


                        }
                        #endregion
                    }


                    /******************************/
                    /* SECOND TAB */
                    /******************************/
                    worksheetCounter++;
                    tabName = "Songs To Be Added - Alternate";
                    cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);

                    /******************************/
                    //Header Row
                    /******************************/
                    #region

                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Entry\nDate", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Program Director", "", 175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");


                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Category A", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Category B", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Category C", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Category R1", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Additional\nNotes", "", 400);


                    #endregion
                    rowIndex = 0;

                    //count how many options/breakouts we want to show we need               
                    for (int recordCounter = 0; recordCounter < songsToBeAddedList.Length; recordCounter++)
                    {
                        #region
                        SongsToBeAddedSurvey record = songsToBeAddedList[recordCounter];

                        if (record.VersionType == 2)
                        {
                            CMM.Format cmmFormat = new Format(record.FormatID);

                            rowIndex++;

                            //rank
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cstr(CMM.Functions.cmm_datetime(record.DateAdded)), "datetime");

                            //program director
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ProgramDirector);

                            //station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.StationCalls);

                            //format
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName);


                            //SongPriority1
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.CategoryChangeA);

                            //SongPriority2
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.CategoryChangeB);

                            //SongPriority3
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.CategoryChangeC);

                            //Other Songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.CategoryChangeR1);

                            //Additioan
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.AdditionalNotes, "", "");

                        }
                        if (maxSongsToBeAddedSurveyID == 0)
                        {
                            maxSongsToBeAddedSurveyID = record.SongsToBeAddedSurveyID;
                        }
                        
                        #endregion
                    }

                    //upate the max
                    songsToBeAddedSurveyRequest.Update("MaxSongsToBeAddedSurveyID", maxSongsToBeAddedSurveyID);

                    //save the file
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();


                }

            }
        }
        //**************************************************************************************//
    }
}
