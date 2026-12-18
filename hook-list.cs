using System;
using System.Data;
using System.IO;
using Microsoft.VisualBasic.FileIO;

namespace CMM
{
    public class SurveyHook
    {
        //****************************************************************************************************************
        public const int MasterTableID = 309;

        public int SurveyHookID = 0;
        public int ProjectID = 0;
         public string SongTitle = "";
        public string ArtistName = "";
         public string MediabaseSongID = "";
         public string HookLink = "";
        public int HXID = 0;
        public int HookID = 0;
        public int Sequence = 0;
         public string SongYear = "";

        public bool RecordFound = false;

        //****************************************************************************************************************

        //****************************************************************************************************************
        public SurveyHook()
        {


        }
        public SurveyHook(int surveyHookID)
        {
            string localFunction = "SurveyHook(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyHook_Process";
                data.AddParam("@Type", "surveyhook-information");
                data.AddParam("@SurveyHookID", surveyHookID);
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
                log.AddNote("SurveyHookID", surveyHookID);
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
                this.SurveyHookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyHookID", function));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                this.MediabaseSongID = DatabaseConnect.DataRowField(row, "MediabaseSongID", function);
                this.HookLink = DatabaseConnect.DataRowField(row, "HookLink", function);
                this.HookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookID", function));
                this.Sequence = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Sequence", function));
                this.HXID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HXID", function));
                this.SongYear = DatabaseConnect.DataRowField(row, "SongYear", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("Song.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyHook.MasterTableID, fieldName, this.SurveyHookID, fieldValue, trackChanges);
        }
        public static string Update(int surveyHookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyHook surveyHook = new SurveyHook(surveyHookID);
            surveyHook.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "SurveryHook.Add()";
            DatabaseConnect data = new DatabaseConnect();
            
            try
            {

                data.StoredProcedure = "SurveyHook_Process";
                data.AddParam("@Type", "surveyhook-add");
                data.AddParam("@ProjectID", this.ProjectID);
                this.SurveyHookID = data.NewID(true);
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

            if (this.SurveyHookID > 0)
            {
                SurveyHook surveyHook = new SurveyHook(this.SurveyHookID);

                //now update the other fields
                surveyHook.Update("ArtistName", this.ArtistName);
                surveyHook.Update("SongTitle", this.SongTitle);
                surveyHook.Update("MediabaseSongID", this.MediabaseSongID);
                surveyHook.Update("HookLink", this.HookLink);
                surveyHook.Update("Sequence", this.Sequence);
                surveyHook.Update("HXID", this.HXID);
                surveyHook.Update("HookID", this.HookID);
                surveyHook.Update("SongYear", this.SongYear);
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static void RemoveHookList(int projectID)
        {
            string localFunction = "SurveryHook.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyHook_Process";
                data.AddParam("@Type", "surveyhook-remove-list");
                data.AddParam("@ProjectID", projectID);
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
        public static SurveyHook[] List(int projectID)
        {
            string localFunction = "CMM.SurveyHook.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyHook[] surveyHookList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyHook_Process";
                data.AddParam("@Type", "surveyhook-list");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                surveyHookList = new SurveyHook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    surveyHookList[counter] = new SurveyHook();
                    surveyHookList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return surveyHookList;

        }
        public static SurveyHook[] ListRandom(int projectID)
        {
            string localFunction = "CMM.SurveyHook.ListRandom()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyHook[] surveyHookList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyHook_Process";
                data.AddParam("@Type", "surveyhook-list-random");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                surveyHookList = new SurveyHook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    surveyHookList[counter] = new SurveyHook();
                    surveyHookList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return surveyHookList;

        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static string UploadHookList()
        {
            //get the project id we are working with
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            bool fileUploaded = false;
            string fullPath = "";

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string tempUploadPath = CMM.Globals.TemporaryProcessingPath();
           
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    fullPath = tempUploadPath + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        fileUploaded = true;
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (fileUploaded)
            {
                //now read the file
                ReadHookList(projectID, fullPath);
                return "File Uploaded Successfully " + projectID; ;
            }
            else
            {
                return "Upload Failed";
            }
        }
        public static void ReadHookList(int projectID, string filePath)
        {
            try
            {
                string artistName = "";
                int artistNameColumn = 0;

                string songTitle = "";
                int songTitleColumn = 0;

                string songYear = "";
                int songYearColumn = 0;

                int hookID = 0;
                int hookIDColumn = 0;

                int sequence = 0;
                int sequenceColumn = 0;

                int hxid = 0;
                int hxidColumn = 0;

                int categoryColumn = 0;

                int soundColumn = 0;

                int tempoColumn = 0;

                string mbsid = "";
                int mbsidColumn = 0;

                string hookLink = "";
                int hookLinkColumn = 0;

                int numHooks = 0;

                //remove all the hooks
                RemoveHookList(projectID);

                //read file
                TextFieldParser parser = new TextFieldParser(filePath);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                int lineNumber = 0;
                
                lineNumber = 0;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                            //get the column of the headers
                            for (int fieldCounter = 0; fieldCounter < fields.Length; fieldCounter++)
                            {
                                string fieldName = Functions.cmm_cstr(Functions.UpperCase(fields[fieldCounter]));
                                switch (fieldName)
                                {
                                    case "TITLE":
                                        songTitleColumn = fieldCounter;
                                        break;
                                    case "ARTIST":
                                        artistNameColumn = fieldCounter;
                                        break;
                                    case "YEAR":
                                        songYearColumn = fieldCounter;
                                        break;
                                    case "HOOKID":
                                        hookIDColumn = fieldCounter;
                                        break;
                                    case "SEQUENCE":
                                        sequenceColumn = fieldCounter;
                                        break;
                                    case "HXID":
                                        hxidColumn = fieldCounter;
                                        break;
                                    case "CATEGORY":
                                        categoryColumn = fieldCounter;
                                        break;
                                    case "SOUND":
                                        soundColumn = fieldCounter;
                                        break;
                                    case "TEMPO":
                                        tempoColumn = fieldCounter;
                                        break;
                                    case "MBSID":
                                        mbsidColumn = fieldCounter;
                                        break;
                                    case "HOOK LINK":
                                        hookLinkColumn = fieldCounter;
                                        break;
                                }
                            }
                            break;
                        default:
                            //blank out everything
                            artistName = "";
                            songTitle = "";
                            mbsid = "";
                            hookLink = "";
                            numHooks++;
                            hxid = 0;
                            sequence = 0;
                            hookID = 0;
                            songYear = "";

                            //get fields
                            artistName = CMM.Functions.cmm_cstr(fields[artistNameColumn]);
                            songTitle = CMM.Functions.cmm_cstr(fields[songTitleColumn]);
                            mbsid = CMM.Functions.cmm_cstr(fields[mbsidColumn]);
                            hookLink = CMM.Functions.cmm_cstr(fields[hookLinkColumn]);
                            songYear = CMM.Functions.cmm_cstr(fields[songYearColumn]);
                            hxid = CMM.Functions.cmm_cint(fields[hxidColumn]);
                            sequence = CMM.Functions.cmm_cint(fields[sequenceColumn]);
                            hookID = CMM.Functions.cmm_cint(fields[hookIDColumn]);

                            //write fields  
                            SurveyHook addSurveyHook = new SurveyHook();
                            addSurveyHook.ProjectID = projectID;
                            addSurveyHook.ArtistName = artistName;
                            addSurveyHook.SongTitle = songTitle;
                            addSurveyHook.MediabaseSongID = mbsid;
                            addSurveyHook.HookLink = hookLink;
                            addSurveyHook.HXID = hxid;
                            addSurveyHook.Sequence = sequence;
                            addSurveyHook.HookID = hookID;
                            addSurveyHook.SongYear = songYear;
                            addSurveyHook.Add();
                            break;
                    }
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyHook.ReadHookList()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                

            }
            return;

        }
        public static SurveyHook GetNextHook(CMM.SurveyHook[] surveyHookList, UserSurvey userSurvey)
        {
            if (userSurvey.Data == null)
            {
                userSurvey.LoadSurveyData();
            }

            //filter out hook data
            UserSurveyData[] userSurveyDataFiltered = Array.FindAll(userSurvey.Data, x => x.HookID > 0);

            //tag the refcords that have been answered
            for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
            {
                SurveyHook surveyHook = surveyHookList[hookCounter];

                for (int dataCounter = 0; dataCounter < userSurveyDataFiltered.Length; dataCounter++)
                {
                    UserSurveyData userSurveyData = userSurveyDataFiltered[dataCounter];
                    if (userSurveyData.HookID == surveyHook.SurveyHookID)
                    {
                        surveyHook.RecordFound = true;
                        break;
                    }
                }
            }

            //return the first one not answerd
            for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
            {
                SurveyHook surveyHook = surveyHookList[hookCounter];
                if (!surveyHook.RecordFound)
                {
                    return surveyHook;
                }               
            }

            //if we didn't find andy then return blank
            SurveyHook surveyHookBlank = new SurveyHook();
            return surveyHookBlank;

    
        }
        public static int GetHookAnsweredCount(UserSurvey userSurvey)
        {
            if (userSurvey.Data == null)
            {
                userSurvey.LoadSurveyData();
            }

            //filter out hook data
            UserSurveyData[] userSurveyDataFiltered = Array.FindAll(userSurvey.Data, x => x.HookID > 0);

            return userSurveyDataFiltered.Length;
        }
        //****************************************************************************************************************
    }

}
