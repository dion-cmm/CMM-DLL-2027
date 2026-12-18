using CMM.TallyService;
using System;

using System.Data;
namespace CMM
{
    public class HookApproval
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 17;
        /*************************************************************************/

        /***************************************************************************************/
        public const int MasterTableID = 316;
        /***************************************************************************************/

        public int HookApprovalID = 0;
        public int HookID = 0;
        public int MediabaseSongID = 0;
        public int MediabaseFormatID = 0;
        public int CMMSongID = 0;
         public string StationName = "";
        public string OrderDate = "";
        public string Link = "";
        //dion_delete public int OrderID = 0;



        /***************************************************************************************/

        #region
        /***************************************************************************************/
        public HookApproval()
        {

        }
        public HookApproval(long hookApprovalID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "HookApproval()";
            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-information");
                data.AddParam("@HookApprovalID", hookApprovalID);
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
                log.AddNote("HookApprovalID", hookApprovalID);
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
        /***************************************************************************************/
        #endregion

        /***************************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "HookApproval.LoadRecord()";
            try
            {
                this.HookApprovalID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookApprovalID", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.HookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookID", function));
                this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", function));
                this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                this.OrderDate = DatabaseConnect.DataRowField(row, "OrderDate", function);
                this.Link = DatabaseConnect.DataRowField(row, "Link", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction + ": " + function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /***************************************************************************************/

        /***************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            CMM.Data.UpdateField(HookApproval.MasterTableID, fieldName, this.HookApprovalID, fieldValue);
        }
        public static string Update(int hookApprovalID, string fieldName, object fieldValue)
        {
            HookApproval hookApproval = new HookApproval(hookApprovalID);
            hookApproval.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static HookApproval Find(int mediabaseSongID, int mediabaseFormatID, int hookID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "HookApproval.Find()";
            CMM.HookApproval hookApproval = new HookApproval();

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-find");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                data.AddParam("@HookID", hookID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    hookApproval.LoadRecord(row, localFunction);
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

            return hookApproval;
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-add");
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@HookID", this.HookID);
                data.AddParam("@OrderDate", this.OrderDate);
                data.AddParam("@Link", this.Link);
                this.HookApprovalID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.HookApprovalID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.HookApprovalID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Hook");
            }

        }
        public static string Remove(int hookApprovalID)
        {
            CMM.HookApproval hookApproval = new CMM.HookApproval(hookApprovalID);
            return hookApproval.Remove();
        }
         public string Remove()
        {
            this.Update("DateArchived", "getdate()");
            return CMM.JSON.jsonWrite(true, "");
        }       
        /***************************************************************************************/

        /***************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(HookApproval.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if (personnel.GlobalAccess)
            {
                return true;
            }

            //if they are Denied access, they don't ahve access
            if (personnel.HookApprovalAccess)
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
        /***************************************************************************************/

        /***************************************************************************************/
        public static CMM.Mediabase.MediabaseFormat[] MediabaseFormatList()
        {
            string localFunction = "HookApproval.MediabaseFormatList()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.Mediabase.MediabaseFormat[] list = null;

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-mediabase-format-list");
                dt = data.GetData(true, localFunction);
                list = new CMM.Mediabase.MediabaseFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new CMM.Mediabase.MediabaseFormat();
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
        
        public static CMM.HookApproval[] List()
        {
            string localFunction = "HookApproval.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.HookApproval[] list = null;

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-list");
                dt = data.GetData(true, localFunction);
                list = new CMM.HookApproval[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new CMM.HookApproval();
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
        public static CMM.HookApproval[] ListAll()
        {
            string localFunction = "HookApproval.ListAll()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.HookApproval[] list = null;
           
            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-list-all");
                dt = data.GetData(true, localFunction);
                list = new CMM.HookApproval[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new CMM.HookApproval();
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
       
        public static CMM.HookApproval[] ListByFormat(int mediabaseFormatID)
        {
            string localFunction = "HookApproval.ListByFormat()";


            CMM.HookApproval[] list = HookApproval.List();
            list = Array.FindAll(list, x => x.MediabaseFormatID == mediabaseFormatID);



            return list;
        }
        public static CMM.HookApproval[] DION_DELETE_EmailSongList()
        {
            string localFunction = "ListByUniqueSong.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.HookApproval[] songList = null;

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-list-by-unique-song");
                dt = data.GetData(true, localFunction);
                songList = new CMM.HookApproval[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    songList[rowCounter] = new CMM.HookApproval();
                    songList[rowCounter].LoadRecord(row, localFunction);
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

            return songList;
        }
        public static CMM.Personnel[] EmailPermissionList()
        {
            string localFunction = "EmailPermissionList.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.Personnel[] personnelList = null;

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-personnel-email-list");
                dt = data.GetData(true, localFunction);
                personnelList = new CMM.Personnel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    personnelList[rowCounter] = new CMM.Personnel();
                    personnelList[rowCounter].LoadRecord(row);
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

            return personnelList;
        }
        /***************************************************************************************/

        /***************************************************************************************/
        public static void ArchiveCurrentRecords()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-archive");
                data.Execute();

            }
            finally { }
        }
        public static void LoadHookExchangeList(int numDays)
        {
            //this will get the list of current songs
            CMM.HookExchangeWebAPI[] hookExchangeList = CMM.HookExchangeWebAPI.GetData(numDays);

            //let's archive all the current records
             ArchiveCurrentRecords();

            for (int counter = 0; counter < hookExchangeList.Length; counter++)
            {
                CMM.HookExchangeWebAPI hook = hookExchangeList[counter];

                //create a reference to new record                
                if (hook.MBSID > 0)
                {
                    HookApproval newHookApproval = new HookApproval();
                    newHookApproval.HookID = hook.Hookid;
                    newHookApproval.MediabaseSongID = hook.MBSID;
                    newHookApproval.StationName = hook.Station;

                    CMM.Station station = Station.FindStationExact_V2(newHookApproval.StationName + "-FM");
                    CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(station.MediabaseStationID);                    
                    newHookApproval.MediabaseFormatID = mediabaseStation.MediabaseFormatID;
                    
                    newHookApproval.OrderDate = hook.Orderdate;
                    newHookApproval.Link = hook.Link;

                    HookApproval findHookApproval = HookApproval.Find(newHookApproval.MediabaseSongID, newHookApproval.MediabaseFormatID, newHookApproval.HookID);
                    if (findHookApproval.HookApprovalID == 0)
                    {
                        newHookApproval.Add();
                    }                    
                }
               
            }
        }
        
        /***************************************************************************************/

        public class Alerts
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 66;
            /*************************************************************************/

            /***************************************************************************************/
            public static void Process(int numDays = 21)
            {
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(HookApproval.Alerts.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return ;
                }
                #endregion

                //first thing is to load the HookExchnage List (which will archive the previous ones)
                LoadHookExchangeList(numDays); //7Days

                //load new songs only and build the text
                CMM.HookApproval[] hookApprovalList = List();
                string songListText = "";

                CMM.Mediabase.MediabaseFormat[] mediabaseFormatList = CMM.Mediabase.MediabaseFormat.List();
                for (int counter = 0; counter < mediabaseFormatList.Length; counter++)
                {
                    CMM.Mediabase.MediabaseFormat mediabaseFormat = mediabaseFormatList[counter];
                    mediabaseFormat.ValidRecord = false;

                    for (int songCounter = 0; songCounter < hookApprovalList.Length; songCounter++)
                    {
                        CMM.HookApproval hookApproval = hookApprovalList[songCounter];
                        if (hookApproval.MediabaseFormatID == mediabaseFormat.MediabaseFormatID)
                        {
                            mediabaseFormat.ValidRecord = true;
                        }
                    }
                }

                mediabaseFormatList = Array.FindAll(mediabaseFormatList, x => x.ValidRecord == true);

                for (int formatCounter =0;  formatCounter < mediabaseFormatList.Length; formatCounter++)
                {
                    CMM.Mediabase.MediabaseFormat mediabaseFormat = mediabaseFormatList[formatCounter];

                    CMM.HookApproval[] filteredList = Array.FindAll(hookApprovalList, x => x.MediabaseFormatID == mediabaseFormat.MediabaseFormatID);

                    songListText += "<br>";
                    songListText += "<table border='0'>";
                    songListText += "<tr><th colspan=\"4\" align=\"center\"><h3>" + mediabaseFormat.MediabaseFormatName + "</h3></th></tr>";

                    songListText += "<tr>";
                    songListText += "<th width='150'>Date Ordered</th>";
                    songListText += "<th width='250'>Artist</th>";
                    songListText += "<th width='250'>Title</th>";
                    songListText += "<th width='150'>HXID</th>";
                    songListText += "</tr>";
                    songListText += "<tbody>";

                    for (int songCounter = 0; songCounter < filteredList.Length; songCounter++)
                    {
                        CMM.HookApproval hookApproval = filteredList[songCounter];
                        CMM.Song song = CMM.Song.SongByMediabaseSongID(hookApproval.MediabaseSongID);
                        CMM.Artist artist = new Artist(song.ArtistID);                       

                        songListText += "<tr>";
                        songListText += "<td width='150' align='center'>" + CMM.Functions.cmm_date(hookApproval.OrderDate) + "</td>";
                        songListText += "<td width='250'>" + artist.ArtistName + "</td>";
                        songListText += "<td width='250'>" + song.SongTitle + "</td>";
                        songListText += "<td width='150'  align='center'>" + hookApproval.HookID + "</td>";
                        songListText += "</tr>";
                    }
                    songListText += "</tbody>";
                    songListText += "</table>";
                    songListText += "<hr>";

                }




                //load the email permissions
                CMM.Personnel[] personnelList = EmailPermissionList();
                string emailToList = "";
                for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
                {
                    Personnel personnel = personnelList[personnelCounter];


                    if (!string.IsNullOrEmpty(emailToList))
                    {
                        emailToList += ";";
                    }
                    emailToList += personnel.Email;
                }

                //begin building the email to send
                CMM.Email email = new Email(Email.CONNECT, 132);
                email.To = emailToList;
                email.Message = Functions.cmm_replace(email.Message, "[SONG_LIST]", songListText);
                email.CriticalMassMediaAppID = HookApproval.CriticalMassMediaAppID;
                email.Send();


                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
            }
            /***************************************************************************************/

        }
    }

    public class HookApprovalComment
    {
        /***************************************************************************************/
        public const int MasterTableID = 317;

        public int HookApprovalCommentID = 0;
        public int HookApprovalID = 0;
        public int MediabaseSongID = 0;
        public int MediabaseFormatID = 0;
         public string Comment = "";
         public string CommentBy = "";
         public string DateAdded = "";
        public bool HookApproved = false;
        /***************************************************************************************/

        #region
        /***************************************************************************************/
        public HookApprovalComment()
        {

        }
        public HookApprovalComment(long hookApprovalCommentID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "HookApprovalComment(int)";

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "market-information");
                data.AddParam("@HookApprovalCommentID", hookApprovalCommentID);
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
                log.AddNote("HookApprovalCommentID", hookApprovalCommentID);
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
        /***************************************************************************************/
        #endregion

        /***************************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "HookApprovalComment.LoadRecord()";
            try
            {
                this.HookApprovalCommentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookApprovalCommentID", function));
                this.HookApprovalID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookApprovalID", function));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.Comment = DatabaseConnect.DataRowField(row, "Comment", function);
                this.CommentBy = DatabaseConnect.DataRowField(row, "CommentBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.HookApproved = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HookApproved", function));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction + ": " + function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /***************************************************************************************/

        /***************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            CMM.Data.UpdateField(HookApprovalComment.MasterTableID, fieldName, this.HookApprovalCommentID, fieldValue);
        }
        public static string Update(int hookApprovalCommentID, string fieldName, object fieldValue)
        {
            HookApprovalComment hookApprovalComment = new HookApprovalComment(hookApprovalCommentID);
            hookApprovalComment.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-comment-add");
                data.AddParam("@HookApprovalID", this.HookApprovalID);
                this.HookApprovalCommentID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.HookApprovalCommentID > 0)
            {
                HookApproval hookApproval = new HookApproval(this.HookApprovalID);

                this.Update("Comment", this.Comment);
                this.Update("CommentBy", this.CommentBy);
                this.Update("HookApproved", this.HookApproved);
                this.Update("MediabaseFormatID", hookApproval.MediabaseFormatID);
                this.Update("MediabaseSongID", hookApproval.MediabaseSongID);
                return CMM.JSON.jsonWrite(true, this.HookApprovalCommentID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Comment");
            }

        }
        public static string Remove(int hookApprovalCommentID)
        {
            CMM.HookApprovalComment hookApprovalComment = new CMM.HookApprovalComment(hookApprovalCommentID);
            return hookApprovalComment.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.HookApprovalCommentID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this market");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            
            return CMM.JSON.jsonWrite(true, "success");
        }
        /***************************************************************************************/

        /***************************************************************************************/
        public static CMM.HookApprovalComment[] List(int hookApprovalID)
        {
            string localFunction = "HookApprovalComment.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            CMM.HookApprovalComment[] list = null;

            try
            {

                data.StoredProcedure = "HookApproval_Process";
                data.AddParam("@Type", "hook-approval-comment-list");
                data.AddParam("@HookApprovalID", hookApprovalID);
                dt = data.GetData(true, localFunction);
                list = new CMM.HookApprovalComment[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new CMM.HookApprovalComment();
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
        public static string SubmitComment(int hookApprovalID, string comment, bool hookApproved)
        {
            int userID = Functions.ConnectUserID();
            CMM.Personnel personnel = new Personnel(userID);

            if ((string.IsNullOrEmpty(comment)) && (!hookApproved))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a comment");
            }

            CMM.HookApprovalComment newApprovalComment = new HookApprovalComment();
            newApprovalComment.HookApprovalID = hookApprovalID;
            newApprovalComment.CommentBy = personnel.Name;
            newApprovalComment.Comment = comment;
            newApprovalComment.HookApproved = hookApproved;
            newApprovalComment.Add();


            if (!string.IsNullOrEmpty(comment))
            {
                CMM.HookApproval hookApproval = new HookApproval(hookApprovalID);
                CMM.Song song = new Song(hookApproval.CMMSongID);
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(hookApproval.MediabaseFormatID);
                CMM.Email email = new Email(Email.CONNECT, 133);

                email.EmailRequestID = 151;
                email.Subject = Functions.cmm_replace(email.Subject, "[SONG]", song.ArtistTitle());
                email.Message = Functions.cmm_replace(email.Message, "[SONG]", song.ArtistTitle());
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[COMMENT]", comment);
                email.Message = Functions.cmm_replace(email.Message, "[FORMAT]", mediabaseFormat.MediabaseFormatName);
                email.Message = Functions.cmm_replace(email.Message, "[HOOKID]", hookApproval.HookID);
                email.CriticalMassMediaAppID = HookApproval.CriticalMassMediaAppID;
                email.Send();
            }
           

            return CMM.JSON.jsonWrite(true, "Your comment/approval has been submitted");
        }
        /***************************************************************************************/


    }
}
