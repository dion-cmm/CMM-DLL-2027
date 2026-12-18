using System;
using System.Data;

namespace CMM
{
    public class MusicMeetingSurvey
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 16;
        /*************************************************************************/

        /************************************************************************************************/
        public const int MasterTableID = 302;

        public int MusicMeetingSurveyID = 0;
        public string SurveyName = "";
        public int FormatID = 0;
        public string InformationMessage = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        /************************************************************************************************/

        /************************************************************************************************/
        public MusicMeetingSurvey() { }
        public MusicMeetingSurvey(int musicMeetingSurveyID)
        {
            this.Load(musicMeetingSurveyID);
        }
        private void Load(int musicMeetingSurveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MusicMeetingSurvey.Load()";

            try
            {
                data.StoredProcedure = "MusicMeetingSurvey_Process";
                data.AddParam("@Type", "music-meeting-survey-information");
                data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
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
            try
            {
                this.MusicMeetingSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveyID", function));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                this.InformationMessage = DatabaseConnect.DataRowField(row, "InformationMessage", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.SurveyName = DatabaseConnect.DataRowField(row, "SurveyName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(MusicMeetingSurvey.MasterTableID, fieldName, this.MusicMeetingSurveyID, fieldValue);
        }
        public static void Update(int musicMeetingSurveyID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MusicMeetingSurvey musicMeetingSurvey = new MusicMeetingSurvey(musicMeetingSurveyID);
            musicMeetingSurvey.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            string localFunction = "MusicMeetingSurvey.Add";
            int personnelID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(personnelID);

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "MusicMeetingSurvey_Process";
                data.AddParam("@Type", "music-meeting-survey-add");
                data.AddParam("@SurveyName", this.SurveyName);
                data.AddParam("@UserName", personnel.Name);
                this.MusicMeetingSurveyID = Functions.cmm_cint(data.NewID(true));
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
        public string AddProcess()
        {
            //validate
            #region
            if (string.IsNullOrEmpty(this.SurveyName))
            {
                return JSON.jsonWrite(false, "Need to enter a Survey Name");
            }            
            #endregion

            //add the record
            this.Add();

            //validate
            if (this.MusicMeetingSurveyID == 0)
            {
                return JSON.jsonWrite(false, "Problem Adding Survey");
            }

            //update rest of the data
            this.Update("InformationMessage", this.InformationMessage);
            this.Update("SurveyName", this.SurveyName);

            return JSON.jsonWrite(true, this.MusicMeetingSurveyID.ToString());

        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            return JSON.jsonWrite(true, "");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static MusicMeetingSurvey[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MusicMeetingSurvey[] theList = new MusicMeetingSurvey[0];
            int counter = 0;
            string localFunction = "MusicMeetingSurvey.List";
            try
            {

                data.StoredProcedure = "MusicMeetingSurvey_Process";
                data.AddParam("@Type", "music-meeting-survey-list");
                dt = data.GetData(true, localFunction);
                theList = new MusicMeetingSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MusicMeetingSurvey();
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
        public static MusicMeetingSurvey[] ListByPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MusicMeetingSurvey[] theList = new MusicMeetingSurvey[0];
            int counter = 0;
            string localFunction = "MusicMeetingSurveyPersonnel.List";
            try
            {

                data.StoredProcedure = "MusicMeetingSurvey_Process";
                data.AddParam("@Type", "music-meeting-survey-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new MusicMeetingSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MusicMeetingSurvey();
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
        public static DropDownData[] RankList(MusicMeetingSurveySong[] songList)
        {
            int optionCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[songList.Length + 2];

            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = "0";
            dropDownList[optionCounter].DropDownDescription = "Rank";
            optionCounter++;


            for (int rankCounter = 1; rankCounter <= songList.Length; rankCounter++)
            {

                dropDownList[optionCounter] = new CMM.DropDownData();
                dropDownList[optionCounter].DropDownValue = rankCounter.ToString();
                dropDownList[optionCounter].DropDownDescription = rankCounter.ToString();
                optionCounter++;
            }

            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = "99";
            dropDownList[optionCounter].DropDownDescription = "Not Interested";
            optionCounter++;
            return dropDownList;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        
        public static bool Access(Personnel personnel)
        {

            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MusicMeetingSurvey.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            MusicMeetingSurvey[] musicMeetingSurveyList = ListByPersonnel(personnel.PersonnelID);
            if (musicMeetingSurveyList.Length > 0)
            {
                return true;
            }

            return false;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string ProcessRanks()
        {
            int musicMeetingSurveyID = CMM.Functions.cmm_cint(Functions.FormData("MusicMeetingSurveyID"));
            int personnelID = CMM.Functions.cmm_cint(Functions.FormData("PersonnelID"));
            MusicMeetingSurveySong[] surveySongList = MusicMeetingSurveySong.List(musicMeetingSurveyID);
            MusicMeetingSurveyPersonnel musicMeetingSurveyPersonnel = new MusicMeetingSurveyPersonnel(musicMeetingSurveyID, personnelID);

            //get all the ranks
            for (int counter = 0; counter < surveySongList.Length; counter++)
            {
                MusicMeetingSurveySong surveySong = surveySongList[counter];
                int rankScore = CMM.Functions.cmm_cint(CMM.Functions.FormData("Rank" + surveySong.MusicMeetingSurveySongID));
                surveySong.RankScore = rankScore;
            }

            //let's see if they all have a rank
            for (int counter = 0; counter < surveySongList.Length; counter++)
            {
                MusicMeetingSurveySong surveySong = surveySongList[counter];
                if (surveySong.RankScore == 0)
                {
                    return JSON.jsonWrite(false, "You must select a Rank or Not Intersted for each song");
                }
            }

            //let's see if there are any duplicates (other than not intersted)
            //lets sort first
            Array.Sort(surveySongList, delegate (MusicMeetingSurveySong x, MusicMeetingSurveySong y) { return x.RankScore.CompareTo(y.RankScore); });

            //see if there are duplicates
            int currentRank = 0;

            for (int counter = 0; counter < surveySongList.Length; counter++)
            {
                MusicMeetingSurveySong surveySong = surveySongList[counter];

                if (surveySong.RankScore != 99)
                {
                    if (currentRank == surveySong.RankScore)
                    {
                        return JSON.jsonWrite(false, "You must select a different Rank for each song");
                    }
                }
                currentRank = surveySong.RankScore;
            }


            if (musicMeetingSurveyPersonnel.MusicMeetingPersonnelID == 0)
            {
                return JSON.jsonWrite(false, "Can't find User Record");
            }
            //let's add the scores
            for (int counter = 0; counter < surveySongList.Length; counter++)
            {
                MusicMeetingSurveySong surveySong = surveySongList[counter];

                MusicMeetingSurveyResult musicSurveyResult = new MusicMeetingSurveyResult();
                musicSurveyResult.MusicMeetingPersonnelID = musicMeetingSurveyPersonnel.MusicMeetingPersonnelID;
                musicSurveyResult.MusicMeetingSurveySongID = surveySong.MusicMeetingSurveySongID;
                musicSurveyResult.SongRank = surveySong.RankScore;
                musicSurveyResult.Add();


            }


            return JSON.jsonWrite(true, "Success");

        }
        public static string WriteRank(int rank)
        {
            switch (rank)
            {
                case 99:
                    return "N/I";
                default:
                    return rank.ToString();
               
            }
        }
        /************************************************************************************************/

        public class MusicMeetingSurveyPersonnel
        {
            /************************************************************************************************/
            public const int MasterTableID = 303;

            public int MusicMeetingPersonnelID = 0;
            public int MusicMeetingSurveyID = 0;
            public int PersonnelID = 0;            
            /************************************************************************************************/

            /************************************************************************************************/
            public MusicMeetingSurveyPersonnel() { }
            public MusicMeetingSurveyPersonnel(int musicMeetingPersonnelID)
            {
                this.Load(musicMeetingPersonnelID);
            }
            public MusicMeetingSurveyPersonnel(int musicMeetingSurveyID, int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MusicMeetingSurveyPersonnel.Load()";

                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-personnel-information-by-surveyid");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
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
            private void Load(int musicMeetingPersonnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MusicMeetingSurveyPersonnel.Load()";

                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-personnel-information");
                    data.AddParam("@MusicMeetingPersonnelID", musicMeetingPersonnelID);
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
                try
                {
                    this.MusicMeetingPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingPersonnelID", function));
                    this.MusicMeetingSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveyID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));                   
                }
                catch (Exception ex)
                {
                    Log log = new Log("LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/            
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(MusicMeetingSurveyPersonnel.MasterTableID, fieldName, this.MusicMeetingPersonnelID, fieldValue);
            }
            public static void Update(int musicMeetingPersonnelID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MusicMeetingSurveyPersonnel musicMeetingSurveyPersonnel = new MusicMeetingSurveyPersonnel(musicMeetingPersonnelID);
                musicMeetingSurveyPersonnel.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                string localFunction = "MusicMeetingSurveyPersonnel.Add";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-personnel-add");
                    data.AddParam("@MusicMeetingSurveyID", this.MusicMeetingSurveyID);
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    this.MusicMeetingPersonnelID = Functions.cmm_cint(data.NewID(true));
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
            public string AddProcess()
            {
                //validate
                #region
                if (this.MusicMeetingSurveyID == 0)
                {
                    return JSON.jsonWrite(false, "Invalid Music Meeting Survey");
                }

                if (this.PersonnelID == 0)
                {
                    return JSON.jsonWrite(false, "You need to select a Program Director");
                }
                #endregion

                //add the record
                this.Add();

                //validate
                if (this.MusicMeetingPersonnelID == 0)
                {
                    return JSON.jsonWrite(false, "Problem Adding Program Director");
                }


                return JSON.jsonWrite(true, this.MusicMeetingPersonnelID.ToString());

            }
            public static string Remove(int musicMeetingPersonnelID)
            {
                string localFunction = "MusicMeetingSurveyPersonnel.Remove";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-personnel-remove");
                    data.AddParam("@MusicMeetingPersonnelID", musicMeetingPersonnelID);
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

                return JSON.jsonWrite(true, "Record Removed");

            }
             public string Remove()
            {
                return Remove(this.MusicMeetingPersonnelID);
            }
            /************************************************************************************************/

            /************************************************************************************************/          
            public static MusicMeetingSurveyPersonnel[] List(int musicMeetingSurveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MusicMeetingSurveyPersonnel[] theList = new MusicMeetingSurveyPersonnel[0];
                int counter = 0;
                string localFunction = "MusicMeetingSurveyPersonnel.List";
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-personnel-list");
                    data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
                    dt = data.GetData(true, localFunction);
                    theList = new MusicMeetingSurveyPersonnel[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new MusicMeetingSurveyPersonnel();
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
        public class MusicMeetingSurveySong
        {
            /************************************************************************************************/
            public const int MasterTableID = 305;

            public int MusicMeetingSurveySongID = 0;
            public int MusicMeetingSurveyID = 0;
            public int MediabaseSongID = 0;

            //for processing
            public int RankScore = 0;
            /************************************************************************************************/

            /************************************************************************************************/
            public MusicMeetingSurveySong() { }
            public MusicMeetingSurveySong(int musicMeetingSurveySongID)
            {
                this.Load(musicMeetingSurveySongID);
            }
            private void Load(int musicMeetingSurveySongID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MusicMeetingSurveySong.Load()";

                try
                {
                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-song-information");
                    data.AddParam("@MusicMeetingSurveySongID", musicMeetingSurveySongID);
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
                try
                {
                    this.MusicMeetingSurveySongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveySongID", function));
                    this.MusicMeetingSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveyID", function));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(MusicMeetingSurveySong.MasterTableID, fieldName, this.MusicMeetingSurveySongID, fieldValue);
            }
            public static void Update(int musicMeetingSurveySongID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MusicMeetingSurveySong musicMeetingSurveySong = new MusicMeetingSurveySong(musicMeetingSurveySongID);
                musicMeetingSurveySong.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                string localFunction = "MusicMeetingSurveySong.Add";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-song-add");
                    data.AddParam("@MusicMeetingSurveyID", this.MusicMeetingSurveyID);
                    data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                    this.MusicMeetingSurveySongID = Functions.cmm_cint(data.NewID(true));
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
            public string AddProcess()
            {
                //validate
                #region
                if (this.MusicMeetingSurveyID == 0)
                {
                    return JSON.jsonWrite(false, "Invalid Music Meeting Survey");
                }

                if (this.MediabaseSongID == 0)
                {
                    return JSON.jsonWrite(false, "You need to select a Song");
                }
                #endregion

                //add the record
                this.Add();

                //validate
                if (this.MusicMeetingSurveySongID == 0)
                {
                    return JSON.jsonWrite(false, "Problem Adding Song");
                }

                return JSON.jsonWrite(true, this.MusicMeetingSurveySongID.ToString());

            }
            public static string Remove(int musicMeetingSurveySongID)
            {
                string localFunction = "MusicMeetingSurveySong.Remove";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-song-remove");
                    data.AddParam("@MusicMeetingSurveySongID", musicMeetingSurveySongID);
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

                return JSON.jsonWrite(true, "Record Removed");

            }
             public string Remove()
            {
                return Remove(this.MusicMeetingSurveySongID);
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static MusicMeetingSurveySong[] List(int musicMeetingSurveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MusicMeetingSurveySong[] theList = new MusicMeetingSurveySong[0];
                int counter = 0;
                string localFunction = "MusicMeetingSurveySong.List";
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-song-list");
                    data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
                    dt = data.GetData(true, localFunction);
                    theList = new MusicMeetingSurveySong[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new MusicMeetingSurveySong();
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
            public static MusicMeetingSurveySong[] ListRandom(int musicMeetingSurveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MusicMeetingSurveySong[] theList = new MusicMeetingSurveySong[0];
                int counter = 0;
                string localFunction = "MusicMeetingSurveySong.List";
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-song-list-random");
                    data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
                    dt = data.GetData(true, localFunction);
                    theList = new MusicMeetingSurveySong[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new MusicMeetingSurveySong();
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
        public class MusicMeetingSurveyResult
        {
            /************************************************************************************************/
            public const int MasterTableID = 304;

            public int MusicMeetingSurveyResultID = 0;
            public int MusicMeetingSurveySongID = 0;
            public int MusicMeetingPersonnelID = 0;
            public int SongRank = 0;
            /************************************************************************************************/

            /************************************************************************************************/
            public MusicMeetingSurveyResult() { }
            public MusicMeetingSurveyResult(int musicMeetingSurveyResultID)
            {
                this.Load(musicMeetingSurveyResultID);
            }
            private void Load(int musicMeetingSurveyResultID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MusicMeetingSurveyResult.Load()";

                try
                {
                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-result-information");
                    data.AddParam("@MusicMeetingSurveyResultID", musicMeetingSurveyResultID);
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
                try
                {
                    this.MusicMeetingSurveyResultID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveyResultID", function));
                    this.MusicMeetingSurveySongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveySongID", function));
                    this.MusicMeetingPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingPersonnelID", function));
                    this.SongRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongRank", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(MusicMeetingSurveyResult.MasterTableID, fieldName, this.MusicMeetingSurveyResultID, fieldValue);
            }
            public static void Update(int musicMeetingSurveyResultID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MusicMeetingSurveyResult musicMeetingSurveyResult = new MusicMeetingSurveyResult(musicMeetingSurveyResultID);
                musicMeetingSurveyResult.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                string localFunction = "MusicMeetingSurveyResult.Add";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-result-add");
                    data.AddParam("@MusicMeetingPersonnelID", this.MusicMeetingPersonnelID);
                    data.AddParam("@MusicMeetingSurveySongID", this.MusicMeetingSurveySongID);
                    data.AddParam("@SongRank", this.SongRank);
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
            public static string Remove(int musicMeetingSurveyResultID)
            {
                string localFunction = "MusicMeetingSurveySong.Remove";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-result-remove");
                    data.AddParam("@MusicMeetingSurveyResultID", musicMeetingSurveyResultID);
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

                return JSON.jsonWrite(true, "Record Removed");

            }
             public string Remove()
            {
                return Remove(this.MusicMeetingSurveyResultID);
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static MusicMeetingSurveyResult[] ListByPersonnel(int musicMeetingSurveyPersonnelID)
            {                
                MusicMeetingSurveyPersonnel musicMeetingSurveyPersonnel = new MusicMeetingSurveyPersonnel(musicMeetingSurveyPersonnelID);
                return ListByPersonnel(musicMeetingSurveyPersonnel.MusicMeetingSurveyID, musicMeetingSurveyPersonnel.PersonnelID);
                
            }
            public static MusicMeetingSurveyResult[] ListByPersonnel(int musicMeetingSurveyID, int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MusicMeetingSurveyResult[] theList = new MusicMeetingSurveyResult[0];
                int counter = 0;
                string localFunction = "MusicMeetingSurveySong.List";
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-result-list-by-personnel");
                    data.AddParam("@MusicMeetingSurveyID", musicMeetingSurveyID);
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, localFunction);
                    theList = new MusicMeetingSurveyResult[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new MusicMeetingSurveyResult();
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
            public static MusicMeetingSurveyResult[] ListBySong(int musicMeetingSurveySongID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MusicMeetingSurveyResult[] theList = new MusicMeetingSurveyResult[0];
                int counter = 0;
                string localFunction = "MusicMeetingSurveySong.List";
                try
                {

                    data.StoredProcedure = "MusicMeetingSurvey_Process";
                    data.AddParam("@Type", "music-meeting-survey-result-list-by-song");
                    data.AddParam("@MusicMeetingSurveySongID", musicMeetingSurveySongID);
                    dt = data.GetData(true, localFunction);
                    theList = new MusicMeetingSurveyResult[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new MusicMeetingSurveyResult();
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
        public class MusicMeetingSurveyResultTotal
        {
            /************************************************************************************************/           
            public int NumRecords = 0;
            public int MusicMeetingSurveySongID = 0;
            public int SongRank = 0;            
            /************************************************************************************************/

            /************************************************************************************************/
            public MusicMeetingSurveyResultTotal() { }           
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", function));
                    this.MusicMeetingSurveySongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicMeetingSurveySongID", function));
                    this.SongRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongRank", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/            
        }



    }

    public class MusicMeetingSurveyAdmin
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 15;
        /*************************************************************************/

        /************************************************************************************************/
        public MusicMeetingSurveyAdmin() { }
        /************************************************************************************************/

        /************************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MusicMeetingSurveyAdmin.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;

            }
            #endregion

            if (personnel.MusicMeetingSurveyAdmin)
            {
                return true;
            }

            return false;
        }
        /************************************************************************************************/

    }
}
