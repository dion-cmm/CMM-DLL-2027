using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Data;

namespace CMM
{
    public class MusicPointLog
    {
        public int MusicPointLogID = 0;
        public int MusicPointID = 0; //db
        public string ArtistName = ""; //db
        public string SongTitle = ""; //db
        public int SongLength = 0;
        public int MediabaseSongID = 0;
        public string ISRC = "";
        public string DateLastModified = "";
        public string DateAdded = "";
        public bool CMMUpdated = false;

        //no-db
        public string Type = "";
        public string Number = "";
        public string MBID = "";
        public string Length = "";
        public string Category = "";
        public string Album = "";
        public string Label_ID = "";
        public string File_Name = "";
        public string iHR_Image = "";
        public string Modified_Time = "";
        public string State = "";


        //
        public int NumSecs = 0;

        public bool NewRecord = false;

        public MusicPointLog()
        {

        }
        public MusicPointLog(int musicPointLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MusicPointLog()";
            try
            {
                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-information");
                data.AddParam("@MusicPointLogID", musicPointLogID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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

        public static MusicPointLog GetByMusicPointID(int musicPointID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MusicPointLog.GetByMusicPointID()";
            MusicPointLog musicPointLog = new MusicPointLog();

            try
            {
                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-information-by-music-point-id");
                data.AddParam("@MusicPointID", musicPointID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    musicPointLog.LoadRecord(row, localFunction);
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

            return musicPointLog;
        }
        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediaMonitorLog.LoadRecord(" + function + ")";

            try
            {
                this.MusicPointLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicPointLogID", localFunction));
                this.MusicPointID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicPointID", localFunction));
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", localFunction);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", localFunction);
                this.SongLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongLength", localFunction));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                this.ISRC = DatabaseConnect.DataRowField(row, "ISRC", localFunction);
                this.DateLastModified = DatabaseConnect.DataRowField(row, "DateLastModified", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.CMMUpdated = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CMMUpdated", localFunction));
                
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
       
       
        #endregion
        public static int GetMusicPointID(string numberValue)
        {
            int musicPointID = -1;

            string[] numberArray = Functions.Split(numberValue, "-");

            try
            {
                musicPointID = Functions.cmm_cint(numberArray[0]);

            }
            catch
            {
                musicPointID = -1;
            }
            return musicPointID;

        }

        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            
            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-add");
                data.AddParam("@MusicPointID", this.MusicPointID);
                data.AddParam("@ArtistName", this.ArtistName);
                data.AddParam("@SongTitle", this.SongTitle);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@SongLength", this.NumSecs);
                data.AddParam("@ISRC", this.ISRC);
                data.AddParam("@DateLastModified", this.Modified_Time);
                this.MusicPointLogID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            finally
            {
                data.Dispose();
            }
            
        }

        public static void MapSongToMediabaseSongID(int musicPointID, int mediabaseSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "MusicPointLog.MapSongToMediabaseSongID()";

            try
            {
                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music=point-log-tag-mediabase-song-id");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@MusicPointID", musicPointID);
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
            return;
        }

        /*************************************************************************/
        public static void UpdateSongLength()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-update-average-song-length");
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);

            }
            finally
            {
                data.Dispose();
            }

        }
        public static void UpdateMissingMediabaseSongID()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-tag-non-mediabase-songs");
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }
        /*************************************************************************/

        /*************************************************************************/
        public static MusicPointLog[] List()
        {
            string localFunction = "MusicPointLog.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MusicPointLog[] list = null;

            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-list-all");
                dt = data.GetData(true, localFunction);
                list = new MusicPointLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MusicPointLog();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }
        public static MusicPointLog[] ListOfSongsNeedMapping()
        {
            string localFunction = "MusicPointLog.ListOfSongsNeedMapping()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MusicPointLog[] list = null;

            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music-point-log-list-need-mapping");
                dt = data.GetData(true, localFunction);
                list = new MusicPointLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MusicPointLog();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }
        public static MusicPointLog Find(MusicPointLog[] musicPointLogList, int musicPointID)
        {
            MusicPointLog musicPointLog = new MusicPointLog();

            if (musicPointID == 0)
            {
                return musicPointLog;
            }

            for (int counter = 0; counter < musicPointLogList.Length; counter++)
            {
                MusicPointLog checkMusicPointLog = musicPointLogList[counter];

                if (checkMusicPointLog.MusicPointID == musicPointID)
                {
                    return checkMusicPointLog;
                }
                
            }

            return musicPointLog;
        }

        public static MusicPointLog FindByMediabaseSongID(MusicPointLog[] musicPointLogList, int mediabaseSongID)
        {
            MusicPointLog musicPointLog = new MusicPointLog();

            if (mediabaseSongID == 0)
            {
                return musicPointLog;
            }

            for (int counter = 0; counter < musicPointLogList.Length; counter++)
            {
                MusicPointLog checkMusicPointLog = musicPointLogList[counter];

                if (checkMusicPointLog.MediabaseSongID == mediabaseSongID)
                {
                    return checkMusicPointLog;
                }

            }

            return musicPointLog;
        }
        public static void TagRecordAsIgnore(int musicPointLogID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MusicPointLog_Process";
                data.AddParam("@Type", "music=point-log-mark-ignored");
                data.AddParam("@MusicPointLogID", musicPointLogID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }
        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public class ImportFile
        {

            public static void RunProcess()
            {
                /*************************************************************************/
                // copy the file from the dump server to the local server quicker access
                /*************************************************************************/
                string fileName = "Musicpoint.xml";
                string fileDumpPath = GlobalSettings.GetValue(283);
                string fullDumpFullPath = fileDumpPath + fileName;

                string copyToPath = Globals.TemporaryProcessingPath();
                string fullCopyToPath = copyToPath + fileName;


                /*************************************************************************/
                // remove the source if it exists
                /*************************************************************************/
                Functions.FileRemove(fullCopyToPath);

                /*************************************************************************/
                // Copy the file
                /*************************************************************************/
                Functions.FileCopy(fullDumpFullPath, fullCopyToPath, false);

                /*************************************************************************/
                // parse the file
                /*************************************************************************/
                int numSongsProcessed = ParseXML(fullCopyToPath);
               
                /*************************************************************************/
                // if there was a problem then return, error email sent already
                /*************************************************************************/
                if (numSongsProcessed == -1)
                {
                    return;
                }

                /*************************************************************************/
                //run the song length average process
                /*************************************************************************/
                MusicPointLog.UpdateSongLength();

                /*************************************************************************/
                //run the song length average process
                /*************************************************************************/
                MusicPointLog.UpdateMissingMediabaseSongID();

                /*************************************************************************/
                // Send out completed email
                /*************************************************************************/
                CMM.Email email = new Email(Email.CONNECT, 216);
                email.EmailRequestID = 182;
                email.Subject = Functions.cmm_replace(email.Subject, "[STATUS]", "Success");

                email.Message = Functions.cmm_replace(email.Message, "[STATUS]", "Success");
                email.Message = Functions.cmm_replace(email.Message, "[NUM_SONGS]", numSongsProcessed) ;
                email.Message = Functions.cmm_replace(email.Message, "[MESSAGE]", "None");
                email.Send();

                /*************************************************************************/
                // update the value of the last processsing date
                /*************************************************************************/
                GlobalSettings globalSettings = new GlobalSettings(284);
                globalSettings.Update("GlobalSettingValue", DateTime.Now.ToString());

            }
            /*************************************************************************/
            public static int ParseXML(string fullPath)
            {
                int numSongsProcessed = -1;

                /*************************************************************************/
                // 7.31.26 - Get the master list
                /*************************************************************************/
                CMM.MusicPointLog[] masterLog = CMM.MusicPointLog.List();

                try
                {
                    /*************************************************************************/
                    // get the last processed date.  If it doesn't exists, do the last 15 
                    // days
                    /*************************************************************************/
                    string checkDate = GlobalSettings.GetValue(284);
                    if (string.IsNullOrEmpty(checkDate))
                    {
                        checkDate = Functions.Today();
                        checkDate = Functions.DateAdd(checkDate, "d", -15);
                    }

                    /*************************************************************************/
                    // open a filestream to the file
                    /*************************************************************************/
                    FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

                    XmlDataDocument xmldoc = new XmlDataDocument();
                    xmldoc.Load(fileStream);

                    /*************************************************************************/
                    // find the node list to start with
                    /*************************************************************************/
                    XmlNodeList xmlNodeList = xmldoc.GetElementsByTagName("AudioInfoDataItem");

                    /*************************************************************************/
                    // create an array for the number of records that will be read in
                    /*************************************************************************/
                    MusicPointLog[] musicPointList = new MusicPointLog[xmlNodeList.Count];

                    /*************************************************************************/
                    // loop through all the nodes and initialize MusicPointLog and load
                    // information
                    /*************************************************************************/
                    for (int nodeCounter = 0; nodeCounter < xmlNodeList.Count; nodeCounter++)
                    {
                        XmlNode xmlNode = xmlNodeList[nodeCounter];
                        musicPointList[nodeCounter] = new MusicPointLog();

                        for (int counter = 0; counter < xmlNode.Attributes.Count; counter++)
                        {
                            string attributeName = xmlNode.Attributes[counter].Name.ToLower();
                            string attributValue = xmlNode.Attributes[counter].Value.ToString();

                            switch (attributeName)
                            {
                                case "type":
                                    musicPointList[nodeCounter].Type = attributValue;
                                    break;
                                case "number":
                                    musicPointList[nodeCounter].Number = attributValue;

                                    /*************************************************************************/
                                    // music point number comes in as #####-##, get rid of the dash
                                    /*************************************************************************/
                                    int musicPointID = GetMusicPointID(musicPointList[nodeCounter].Number);
                                    musicPointList[nodeCounter].MusicPointID = musicPointID;
                                    break;
                                case "mbid":
                                    musicPointList[nodeCounter].MBID = attributValue;

                                    /*************************************************************************/
                                    // if MBID field isn't blank, convert to a number for easier processing
                                    /*************************************************************************/
                                    if (!string.IsNullOrEmpty(musicPointList[nodeCounter].MBID))
                                    {
                                        musicPointList[nodeCounter].MediabaseSongID = Functions.cmm_cint(musicPointList[nodeCounter].MBID);
                                    }
                                    break;
                                case "isrc":
                                    musicPointList[nodeCounter].ISRC = attributValue;
                                    break;
                                case "length":
                                    musicPointList[nodeCounter].Length = attributValue;

                                    /*************************************************************************/
                                    // figure out how many seconds a song is based on a time stamp 00:00:00
                                    /*************************************************************************/
                                    int numSeconds = CMM.Functions.GetSecondsFromMusicPointTime(musicPointList[nodeCounter].Length);
                                    musicPointList[nodeCounter].NumSecs = numSeconds;
                                    break;
                                case "title":
                                    musicPointList[nodeCounter].SongTitle = attributValue;
                                    break;
                                case "artist":
                                    musicPointList[nodeCounter].ArtistName = attributValue;
                                    break;
                                case "category":
                                    musicPointList[nodeCounter].Category = attributValue;
                                    break;
                                case "album":
                                    musicPointList[nodeCounter].Album = attributValue;
                                    break;
                                case "label_id":
                                    musicPointList[nodeCounter].Label_ID = attributValue;
                                    break;
                                case "file_name":
                                    musicPointList[nodeCounter].File_Name = attributValue;
                                    break;
                                case "ihr_image":
                                    musicPointList[nodeCounter].iHR_Image = attributValue;
                                    break;
                                case "modified_time":
                                    musicPointList[nodeCounter].Modified_Time = attributValue;

                                    /*************************************************************************/
                                    // if the last modified date was since the last time this was processed
                                    //then mark the record as "NewRecord' (one that needs to be processed
                                    /*************************************************************************/
                                    int numDays = Functions.cmm_dateDiff(checkDate, musicPointList[nodeCounter].Modified_Time, "d");
                                    if (numDays <= 0)
                                    {
                                        musicPointList[nodeCounter].NewRecord = true;
                                    }
                                    break;
                                case "state":
                                    musicPointList[nodeCounter].State = attributValue;
                                    break;
                            }

                        }

                        CMM.MusicPointLog findRecord = CMM.MusicPointLog.Find(masterLog, musicPointList[nodeCounter].MusicPointID);
                        if (findRecord.MusicPointLogID > 0)
                        {
                            if ((findRecord.MediabaseSongID != musicPointList[nodeCounter].MediabaseSongID) && (musicPointList[nodeCounter].MediabaseSongID != 0))
                            {
                                musicPointList[nodeCounter].NewRecord = true;
                            }
                            if (Functions.UpperCase(findRecord.ArtistName) != Functions.UpperCase(musicPointList[nodeCounter].ArtistName))
                            {
                                musicPointList[nodeCounter].NewRecord = true;
                            }
                            if (Functions.UpperCase(findRecord.SongTitle) != Functions.UpperCase(musicPointList[nodeCounter].SongTitle))
                            {
                                musicPointList[nodeCounter].NewRecord = true;
                            }
                        }
                        else
                        {
                            musicPointList[nodeCounter].NewRecord = true;
                        }
                    }

                    /*************************************************************************/
                    // filter out all the records that we want to process
                    /*************************************************************************/
                    musicPointList = Array.FindAll(musicPointList, x => x.NewRecord);

                    /*************************************************************************/
                    // loop through the records and add/update them to the system
                    /*************************************************************************/
                    for (int counter = 0; counter < musicPointList.Length; counter++)
                    {
                        MusicPointLog musicPoint = musicPointList[counter];
                        musicPoint.Add();
                    }

                    /*************************************************************************/
                    // mark # songs processed
                    /*************************************************************************/
                    numSongsProcessed = musicPointList.Length;
                }
                catch (Exception ex)
                {
                    CMM.Email email = new Email(Email.CONNECT, 216);
                    email.EmailRequestID = 182;
                    email.Subject = Functions.cmm_replace(email.Subject, "[STATUS]", "Failed");

                    email.Message = Functions.cmm_replace(email.Message, "[STATUS]", "Failed");
                    email.Message = Functions.cmm_replace(email.Message, "[NUM_SONGS]", "N/A");
                    email.Message = Functions.cmm_replace(email.Message, "[MESSAGE]", "Error: " + ex.Message);
                    email.Send();
                }

                return numSongsProcessed;


            }



        }
        
    }
}
