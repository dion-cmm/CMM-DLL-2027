using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Data;
namespace CMM
{
    public class ModeratorNote
    {
        #region

        private int MasterTableID = 121;
    
        public int SurveyModeratorNoteID = 0;
        public int SalesOrderID = 0;
         public string NoteHeader = "";
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public bool AllRooms = true;


        //for form processing
         public string SurveyRooms = "";

        //for printing
        public bool HeaderPrinted = false;

        public ModeratorNote() { }

        public ModeratorNote(int surveyModeratorNoteID)
        {
            string localFunction = "ModeratorNote()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-information");
                data.AddParam("@SurveyModeratorNoteID", surveyModeratorNoteID);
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
                this.SurveyModeratorNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteID"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.NoteHeader = DatabaseConnect.DataRowField(row, "NoteHeader");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.AllRooms = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllRooms"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyQuestion.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static ModeratorNote[] List(int SalesOrderID)
        {
            string localFunction = "ModeratorNote(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNote[] theList = new ModeratorNote[0];

            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-list");
                data.AddParam("@SalesOrderID", SalesOrderID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNote[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNote();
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyModeratorNoteID, fieldValue, trackChanges);
        }
        public static string Update(int surveyModeratorNoteID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ModeratorNote notes = new ModeratorNote(surveyModeratorNoteID);
            notes.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ModeratorNote.Add()";

            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.NoteHeader))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Header name for quick reference");
            }
         

            if (!this.AllRooms)
            {
                if (string.IsNullOrEmpty(this.SurveyRooms))
                {
                    return CMM.JSON.jsonWrite(false, "Please select at least one room");
                }
            }
            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-add");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyModeratorNoteID = data.NewID(true);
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

            if (this.SurveyModeratorNoteID > 0)
            {
                this.Update("NoteHeader", this.NoteHeader);
                this.Update("ShowOrder", 999);
                this.Update("AllRooms", this.AllRooms);

                if (!this.AllRooms)
                {
                    string[] surveyRoomList = Functions.Split(this.SurveyRooms);

                    for (int counter = 0; counter < surveyRoomList.Length; counter++)
                    {
                        int surveyRoomID = Functions.cmm_cint(surveyRoomList[counter]);
                        if (surveyRoomID > 0)
                        {
                            ModeratorNoteRoom room = new ModeratorNoteRoom();
                            room.SurveyModeratorNoteID = this.SurveyModeratorNoteID;
                            room.SurveyRoomID = surveyRoomID;
                            room.Add();
                        }
                    }
                }
                return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the notes");

            }


        }
        public static string BulkLoad(int salesOrderID, string noteText)
        {
            string[] noteTextList = Functions.Split(noteText, "line");
            ModeratorNote addNote = new ModeratorNote();
            string moderatorNoteText = "";
            bool moderatorTitle = false;
            bool moderatorText = false;
            bool moderatorCategories = false;

            for (int counter = 0; counter < noteTextList.Length; counter++)
            {
                string noteLine = Functions.cmm_cstr(noteTextList[counter]);
                switch (noteLine)
                {
                    case "MOD_NOTE_TITLE":
                        moderatorTitle = true;
                        moderatorText = false;
                        moderatorCategories = false;
                        moderatorNoteText = "";
                        addNote = new ModeratorNote();
                        addNote.SalesOrderID = salesOrderID;
                        addNote.AllRooms = true;
                        addNote.NoteHeader = "Temp";
                        addNote.Add();
                        break;
                    case "MOD_NOTE_TEXT":
                        moderatorTitle = false;
                        moderatorText = true;
                        moderatorCategories = false;
                       moderatorNoteText = "";
                        break;
                    case "MOD_NOTE_CATEGORIES":
                        moderatorCategories = true;
                        moderatorTitle = false;
                        moderatorText = false;
                        moderatorNoteText = "";
                        break;
                    default:
                        if (moderatorTitle)
                        {
                            addNote.NoteHeader = noteLine;
                            addNote.Update("NoteHeader", addNote.NoteHeader);
                            moderatorTitle = false;
                        }

                        if (moderatorText)
                        {
                            if (!string.IsNullOrEmpty(moderatorNoteText))
                            {
                                moderatorNoteText += System.Environment.NewLine;
                            }
                            moderatorNoteText += noteLine;
                            addNote.Update("NoteText", moderatorNoteText);                           
                        }

                        if (moderatorCategories)
                        {
                            if (!string.IsNullOrEmpty(noteLine))
                            {
                                ModeratorNoteSub subNote = new ModeratorNoteSub();
                                subNote.SurveyModeratorNoteID = addNote.SurveyModeratorNoteID;
                                subNote.SubNoteHeader = noteLine;
                                subNote.Add();
                            }
                                                                                   
                        }
                        break;

                }
            }


            ModeratorNote[] noteList = ModeratorNote.List(salesOrderID);
            for (int noteCounter = 0; noteCounter < noteList.Length; noteCounter++)
            {
                ModeratorNote modNote = noteList[noteCounter];
                ModeratorNoteSub[] subNoteList = ModeratorNoteSub.List(modNote.SurveyModeratorNoteID);
                if (subNoteList.Length == 0)
                {
                    ModeratorNoteSub subNote = new ModeratorNoteSub();
                    subNote.SurveyModeratorNoteID = modNote.SurveyModeratorNoteID;
                    subNote.SubNoteHeader = modNote.NoteHeader;
                    subNote.Add();
                }
            }
           

            return JSON.jsonWrite(true, "a");
        }
        public string WriteOutRooms()
        {
            string returnString = "";

            if (this.AllRooms)
            {
                return "All";
            }
            else
            {
                ModeratorNoteRoom[] noteRoomList = ModeratorNoteRoom.List(this.SurveyModeratorNoteID);
                for (int counter = 0; counter < noteRoomList.Length; counter++)
                {
                    ModeratorNoteRoom noteRoom = noteRoomList[counter];
                    SurveyRoom room = new SurveyRoom(noteRoom.SurveyRoomID);

                    if (!string.IsNullOrEmpty(returnString))
                    {
                        returnString += "<br>";
                    }

                    returnString += room.RoomName;
                }
            }

            return returnString;
        }
        public string Update()
        {
            if (string.IsNullOrEmpty(this.NoteHeader))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Header name for quick reference");
            }

        /*delete    if (string.IsNullOrEmpty(this.NoteText))
            {
                return CMM.JSON.jsonWrite(false, "You didn't enter any Text.");

            }
            */
            if (!this.AllRooms)
            {
                if (string.IsNullOrEmpty(this.SurveyRooms))
                {
                    return CMM.JSON.jsonWrite(false, "Please select at least one room");
                }
            }

            this.Update("NoteHeader", this.NoteHeader);
            this.Update("AllRooms", this.AllRooms);

            if (!this.AllRooms)
            {
                ModeratorNoteRoom.DeleteAll(this.SurveyModeratorNoteID);

                string[] surveyRoomList = Functions.Split(this.SurveyRooms);

                for (int counter = 0; counter < surveyRoomList.Length; counter++)
                {
                    int surveyRoomID = Functions.cmm_cint(surveyRoomList[counter]);
                    if (surveyRoomID > 0)
                    {
                        ModeratorNoteRoom room = new ModeratorNoteRoom();
                        room.SurveyModeratorNoteID = this.SurveyModeratorNoteID;
                        room.SurveyRoomID = surveyRoomID;
                        room.Add();
                    }
                }
            }
            else
            {
                ModeratorNoteRoom.DeleteAll(this.SurveyModeratorNoteID);
            }
            return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteID.ToString());       
        }

        public ModeratorNoteSubTagged[] GetTaggedRecords()
        {
            ModeratorNoteSubTagged[] theList = ModeratorNoteSubTagged.ListByModeratorNote(this.SurveyModeratorNoteID);
            return theList;
        }
        
         public string CreatePDF()
        {
            string pdfText = "";
            ModeratorNoteSubTagged[] taggedRecords = this.GetTaggedRecords();

            pdfText += "<strong>" + this.NoteHeader + "</strong><br><br>";
            for (int counter = 0; counter < taggedRecords.Length; counter++)
            {
                ModeratorNoteSubTagged record = taggedRecords[counter];
                SurveyPost surveyPost = new SurveyPost(record.SurveyPostID);
                UserSurvey userSurvey = new CMM.UserSurvey(surveyPost.UserSurveyID);
                SurveyQuestion surveyQuestion = new SurveyQuestion(surveyPost.SurveyQuestionID);
           //     User user = new User(userSurvey.UserID);
                ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
                SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);

                //get survey post
                //get user
                //get format

                pdfText += surveyRoom.WriteText(screenName.ScreenName + " - " + surveyRoom.RoomName + " " + surveyQuestion.StoreQuestion) + "<br>";

                if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
                {
                    pdfText += "<i>" + surveyPost.PostTextFormatted + "</i>";
                }
                else
                {
                    pdfText += "<i>" + surveyPost.PostText + "</i>";
                }
                
                pdfText += "<br><hr>";
            }

            return pdfText;
        }
         public string Remove()
        {            
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }            
            return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteID.ToString());
        }
        public static void ReOrder(int salesOrderID)
        {
            string localFunction = "ModeratorNote.ReOrder()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-reorder");
                data.AddParam("@SalesOrderID", salesOrderID);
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
        public int NumTagged()
        {
            ModeratorNoteSubTagged[] taggedRecords = this.GetTaggedRecords();
            return taggedRecords.Length;
        }
        public static string Move()
        {
            string[] idArray = Functions.Split(Functions.FormData("FocusGroupModeratorNoteID"));
            int salesOrderID = Functions.cmm_cint(Functions.FormData("SalesOrderID"));
            int showOrder = 0;
            for (int counter = 0; counter < idArray.Length; counter++)
            {
                int focusGroupModeratorNoteID = Functions.cmm_cint(idArray[counter]);
                if (focusGroupModeratorNoteID > 0)
                {
                    showOrder++;

                    ModeratorNote.Update(focusGroupModeratorNoteID, "ShowOrder", showOrder);
                }
            }
            ModeratorNote.ReOrder(salesOrderID);
            return CMM.JSON.jsonWrite(true, "success");

        }

        #endregion
    }

    public class ModeratorNoteSub
    {
        #region

        private int MasterTableID = 257;

        public int SurveyModeratorSubNoteID = 0;
        public int SurveyModeratorNoteID = 0;
        public string SubNoteHeader = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public bool ValidRecord = false;

        public ModeratorNoteSub() { }

        public ModeratorNoteSub(int surveyModeratorSubNoteID)
        {
            string localFunction = "ModeratorNoteSub()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-sub-note-information");
                data.AddParam("@SurveyModeratorSubNoteID", surveyModeratorSubNoteID);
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
                this.SurveyModeratorNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteID"));
                this.SurveyModeratorSubNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorSubNoteID"));
                this.SubNoteHeader = DatabaseConnect.DataRowField(row, "SubNoteHeader");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("ModeratorNoteSub.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static ModeratorNoteSub[] List(int surveyModeratorNoteID)
        {
            string localFunction = "ModeratorNoteSub(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSub[] theList = new ModeratorNoteSub[0];

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-sub-note-list");
                data.AddParam("@SurveyModeratorNoteID", surveyModeratorNoteID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSub[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSub();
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyModeratorSubNoteID, fieldValue, trackChanges);
        }
        public static string Update(int surveyModeratorSubNoteID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ModeratorNoteSub notes = new ModeratorNoteSub(surveyModeratorSubNoteID);
            notes.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ModeratorNoteSub.Add()";

            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SubNoteHeader))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Sub Category");
            }

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-sub-note-add");
                data.AddParam("@SurveyModeratorNoteID", this.SurveyModeratorNoteID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyModeratorSubNoteID = data.NewID(true);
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

            if (this.SurveyModeratorSubNoteID > 0)
            {
                this.Update("SubNoteHeader", this.SubNoteHeader);
                return CMM.JSON.jsonWrite(true, this.SurveyModeratorSubNoteID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the Category");

            }


        }
        public static string BulkAdd(int surveyModeratorNoteID, string subCategories)
        {
            string[] subCategoryList = Functions.Split(subCategories, "line");
            for (int counter = 0; counter < subCategoryList.Length; counter++)
            {
                string subCategory = Functions.cmm_cstr(subCategoryList[counter]);
                if (!string.IsNullOrEmpty(subCategory))
                {
                    ModeratorNoteSub newNoteSub = new ModeratorNoteSub();
                    newNoteSub.SurveyModeratorNoteID = surveyModeratorNoteID;
                    newNoteSub.SubNoteHeader = subCategory;
                    newNoteSub.Add();
                }
            }

            return JSON.jsonWrite(true, "done");
        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteID.ToString());
        }
        public string Update()
        {
            this.Update("SubNoteHeader", this.SubNoteHeader);
            return JSON.jsonWrite(true, "done");
        }
        public ModeratorNoteSubTagged[] GetTaggedRecords()
        {
            ModeratorNoteSubTagged[] theList = ModeratorNoteSubTagged.ListByModeratorSubNote(this.SurveyModeratorSubNoteID);
            return theList;
        }
        public ModeratorNoteSubTagged[] GetTaggedRecordsSortRoomUser()
        {
            ModeratorNoteSubTagged[] theList = ModeratorNoteSubTagged.ListByModeratorSubNoteSortRoomUser(this.SurveyModeratorSubNoteID);
            return theList;
        }
        public int NumTagged()
        {
            ModeratorNoteSubTagged[] taggedRecords = this.GetTaggedRecords();
            return taggedRecords.Length;
        }


         public string CreatePDF(ModeratorNote moderatorNote)
        {
            string pdfText = "";

            if (!moderatorNote.HeaderPrinted)
            {
                pdfText += "<h2>" + moderatorNote.NoteHeader + "</h2><br>";
                moderatorNote.HeaderPrinted = true;
            }

            ModeratorNoteSubTagged[] taggedRecords = this.GetTaggedRecords();

            pdfText += "<h3><i>" + this.SubNoteHeader + "</i></h3>";
            if (taggedRecords.Length > 0)
            {
                for (int counter = 0; counter < taggedRecords.Length; counter++)
                {
                    ModeratorNoteSubTagged record = taggedRecords[counter];
                    SurveyPost surveyPost = new SurveyPost(record.SurveyPostID);
                    UserSurvey userSurvey = new CMM.UserSurvey(surveyPost.UserSurveyID);
                    SurveyQuestion surveyQuestion = new SurveyQuestion(surveyPost.SurveyQuestionID);
//User user = new User(userSurvey.UserID);
                    ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
                    SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);

                    //get survey post
                    //get user
                    //get format

                    string userTagData = SurveyPostUserTag.WriteOutUserTagData(userSurvey);
                    string writeText = userTagData + "<br>" + screenName.ScreenName + " - " + surveyRoom.RoomName + " " + surveyQuestion.StoreQuestion;

                    pdfText += surveyRoom.WriteText(writeText) + "<br>";

                    if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
                    {
                        pdfText += "<i>" + surveyPost.PostTextFormatted + "</i>";
                    }
                    else
                    {
                        pdfText += "<i>" + surveyPost.PostText + "</i>";
                    }

                    pdfText += "<hr>";
                }
            }
            else
            {
                pdfText += "&nbsp;&nbsp;&nbsp;&nbsp;Nothing Tagged";

            }


            return pdfText;
        }

        public static string WriteOutTaggedRecord(ModeratorNoteSubTagged taggedRecord)
        {
            
            SurveyPost surveyPost = new SurveyPost(taggedRecord.SurveyPostID);
            UserSurvey userSurvey = new CMM.UserSurvey(surveyPost.UserSurveyID);
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyPost.SurveyQuestionID);
         //   User user = new User(userSurvey.UserID);
            ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
            SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);
            string writeResult = "";

            string userTagData = SurveyPostUserTag.WriteOutUserTagData(userSurvey);
            string writeText = userTagData + "<br>" + screenName.ScreenName + " - " + surveyRoom.RoomName + " " + surveyQuestion.StoreQuestion;

            writeResult += surveyRoom.WriteText(writeText) + "<br>";

            if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
            {
                writeResult += "<i>" + surveyPost.PostTextFormatted + "</i>";
            }
            else
            {
                writeResult += "<i>" + surveyPost.PostText + "</i>";
            }

            return writeResult;
        }

   
        public static string PrintNotes(int salesOrderID, string surveyRoomPrintList = "", string subNotePrintList = "", int printOptionType = 2, bool emailWhenDone = false)
        {
            string fontName = GlobalSettings.GetValue(117);

            /*************************************************************/
            //get the Sales Order To Work With and load other variables
            /*************************************************************/
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int modProjectID = salesOrder.GetMODGuideProjectID();
            CMM.Project modProject = new Project(modProjectID);
            
            modProject.LoadUserSurveyRecords();
            modProject.LoadQuestions();
            SurveyPostUserTag[] tagList = SurveyPostUserTag.List(salesOrder.SalesOrderID);
            CMM.ScreenNames[] screenNameList = ScreenNames.ListAll();
            SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrderID);
            ModeratorNote[] modNoteList = ModeratorNote.List(salesOrderID);

            /*************************************************************/
            //create easy reference to user survey list
            /*************************************************************/
            UserSurvey[] modUserSurveyList = modProject.UserSurvey;

            /*************************************************************/
            //get UserTag
            /*************************************************************/
            CMM.UserSurvey_UserTag[] userSurveyTagList = CMM.UserSurvey_UserTag.List(modProjectID);
            
            /*************************************************************/
            //pre-build all the user tag names
            /*************************************************************/
            modUserSurveyList = CMM.UserSurvey_UserTag.AssignUserTags(modUserSurveyList, userSurveyTagList);
            
            /*************************************************************/
            //split out options into arrays
            /*************************************************************/
            string[] surveyRoomPrintListArray = Functions.Split(surveyRoomPrintList);
            string[] subNotePrintListArray = Functions.Split(subNotePrintList);

            /*************************************************************/
            //Tag the rooms that we want to process
            /*************************************************************/
            #region
            for (int surveyRoomCounter = 0; surveyRoomCounter < surveyRoomList.Length; surveyRoomCounter++)
            {
                CMM.SurveyRoom surveyRoom = surveyRoomList[surveyRoomCounter];
                surveyRoom.ShowRoom = false;

                if (surveyRoomPrintListArray.Length == 0)
                {
                    surveyRoom.ShowRoom = true;
                }
                else
                {
                    for (int checkCounter = 0; checkCounter < surveyRoomPrintListArray.Length; checkCounter++)
                    {
                        int checkSurveyRoomID = Functions.cmm_cint(surveyRoomPrintListArray[checkCounter]);
                        if (checkSurveyRoomID == surveyRoom.SurveyRoomID)
                        {
                            surveyRoom.ShowRoom = true;
                        }
                    }
                }
            }
            #endregion


            //initialize some variralbes bor later
            string styleID = "";
            string writeText = "";
            //get the UserID
            int userID = 0;

            //if This is a moderator request, then get the ModeratorID
            #region
           
                if (FocusGroupPlatform.IsModerator_2024())
                {
                    userID = FocusGroupPlatform.GetUserID_2024();
                }
                else
                {
                    //otherwise get the INtranet USerID
                    userID = Functions.IntranetUserID();
                }
           
            
            #endregion

            //create the document name
            #region
            string fileName = "";
            string subFolder = "";

            
            fileName = salesOrder.SalesOrderName;           
            //clean it up
            fileName = Functions.cmm_replace(fileName, "/", "_");
            fileName = Functions.cmm_replace(fileName, "\\", "_");   
            //add userID and ModeratorNotes
            fileName += "_ModeratorNotes_" + Functions.DateTimeStamp() + ".docx";
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath();
            fullDownloadFilePath += "ModeratorNotes\\";
            subFolder = "ModeratorNotes\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += userID + "\\";
            subFolder += userID + "\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += fileName;
            #endregion

            /************************************************************************/
            /* Get Reference To Word Class
            /************************************************************************/
            Functions.FileRemove(fullDownloadFilePath);
            CMM.CMMWord cmmWord = new CMMWord(fullDownloadFilePath);


            try
            {
                /************************************************************************/
                /* Write the title
                /************************************************************************/
                writeText = salesOrder.SalesOrderName + "\nModeratore Notes";
                cmmWord.AddTitle(writeText);

                for (int noteCounter = 0; noteCounter < modNoteList.Length; noteCounter++)
                {

                    ModeratorNote modNote = modNoteList[noteCounter];
                    ModeratorNoteSub[] subNoteList = ModeratorNoteSub.List(modNote.SurveyModeratorNoteID);
                    ModeratorNoteCustom[] moderatorCustomNoteList = ModeratorNoteCustom.List(modNote.SurveyModeratorNoteID, userID);

                    if (moderatorCustomNoteList.Length > 0)
                    {
                        cmmWord.WriteText("Summaries", "FOCUS_BLOG_QUESTION_HEADER", true);

                        for (int summaryCounter = 0; summaryCounter < moderatorCustomNoteList.Length; summaryCounter++)
                        {
                            ModeratorNoteCustom customNote = moderatorCustomNoteList[summaryCounter];

                            cmmWord.WriteText(customNote.ModeratorSummary, "FOCUS_BLOG_MODERATOR_NOTE", true);
                        }
                    }

                    for (int subCounter = 0; subCounter < subNoteList.Length; subCounter++)
                    {
                        bool printSubNote = false;
                        bool atLeastOnePostPrinted = false;

                        ModeratorNoteSub subNote = subNoteList[subCounter];

                        if (subNotePrintListArray.Length == 0)
                        {
                            printSubNote = true;
                        }
                        else
                        {
                            for (int checkCounter = 0; checkCounter < subNotePrintListArray.Length; checkCounter++)
                            {
                                int checkSubNoteID = Functions.cmm_cint(subNotePrintListArray[checkCounter]);
                                if (checkSubNoteID == subNote.SurveyModeratorSubNoteID)
                                {
                                    printSubNote = true;
                                    break;
                                }
                            }
                        }

                        //dionx
                        printSubNote = true;
                        if (printSubNote)
                        {

                            cmmWord.WriteText(modNote.NoteHeader, "FOCUS_BLOG_MODERATOR_NOTE_HEADER", true);
                            writeText = "\n" + subNote.SubNoteHeader;
                            cmmWord.WriteText(writeText, "FOCUS_BLOG_MODERATOR_SUBNOTE_HEADER");

                            //get tagged records
                            ModeratorNoteSubTagged[] taggedRecords = new ModeratorNoteSubTagged[0];
                            switch (printOptionType)
                            {
                                case 1: //cat, room, post time
                                    taggedRecords = subNote.GetTaggedRecords();
                                    break;
                                case 2: //cat, room, user
                                    taggedRecords = subNote.GetTaggedRecordsSortRoomUser();
                                    break;

                            }
                            if (taggedRecords.Length > 0)
                            {
                                for (int counter = 0; counter < taggedRecords.Length; counter++)
                                {

                                    ModeratorNoteSubTagged record = taggedRecords[counter];
                                    SurveyPost surveyPost = new SurveyPost(record.SurveyPostID);

                                    //let's check if we want to do that room
                                    bool printRoom = false;
                                    if (surveyRoomPrintListArray.Length == 0)
                                    {
                                        printRoom = true;
                                    }
                                    else
                                    {
                                        for (int checkCounter = 0; checkCounter < surveyRoomPrintListArray.Length; checkCounter++)
                                        {
                                            int checkSurveyRoomID = Functions.cmm_cint(surveyRoomPrintListArray[checkCounter]);
                                            if (checkSurveyRoomID == surveyPost.SurveyRoomID)
                                            {
                                                printRoom = true;
                                                break;
                                            }
                                        }
                                    }

                                    if (printRoom)
                                    {
                                        UserSurvey userSurvey = CMM.UserSurvey.Find(modUserSurveyList, surveyPost.UserSurveyID);
                                        SurveyQuestion surveyQuestion = CMM.SurveyQuestion.Find(modProject.SurveyQuestions, surveyPost.SurveyQuestionID);
                                        ScreenNames screenName = CMM.ScreenNames.Find(screenNameList, userSurvey.ScreenNameID);
                                        SurveyRoom surveyRoom = CMM.SurveyRoom.FindRoomByID(surveyRoomList, userSurvey.RoomID);
                                        CMM.UserSurvey_UserTag userTag = CMM.UserSurvey_UserTag.Find(userSurveyTagList, userSurvey.UserSurveyID); ;
                                        string userTagData = userTag.UserTagValue;

                                        string roomStyleName = "FOCUS_BLOG_STANDARD_" + surveyRoom.SurveyRoomID;

                                        CreateRoomStyle(cmmWord, surveyRoom, roomStyleName);

                                        //get the quesiton number (ex. 1.2_SessionGreetings, returns 1.2)
                                        string[] questionLabelList = Functions.Split(surveyQuestion.StoreQuestion, "_");
                                        string questionLabel = questionLabelList[0];


                                        //write the screen name )in bold)
                                        writeText = screenName.ScreenName + " (" + userTagData + ") " + questionLabel;
                                        cmmWord.WriteText(writeText, roomStyleName, true);

                                        
                                        if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
                                        {
                                            writeText = surveyPost.PostTextFormatted;
                                        }
                                        else
                                        {
                                            writeText = surveyPost.PostText;
                                        }

                                        //let's format the write text and get rid of HTML
                                        writeText = Functions.HTMLDecode(writeText);
                                        writeText = Functions.cmm_text_moderator_notes(writeText);

                                        cmmWord.WriteText(writeText, "FOCUS_BLOG_QUESTION_TEXT", true);
                                        cmmWord.LinBreak();
                                        atLeastOnePostPrinted = true;
                                    }
                                }
                            }

                            if (!atLeastOnePostPrinted)
                            {
                                writeText = "Nothing Tagged";
                                cmmWord.WriteText(writeText, "FOCUS_BLOG_QUESTION_TEXT", true);
                                cmmWord.LinBreak();
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                return "There was a problem: " + ex.Message;
            }

            /************************************************************************/
            /* Get Reference To Word Class
            /************************************************************************/
            Functions.FileRemove(fullDownloadFilePath);
            cmmWord.Save(true);

            if (emailWhenDone)
            {
                CMM.Station station = new Station(salesOrder.StationID);

                //Send Email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 203);
                Personnel personnel = new CMM.Personnel(userID);
                email.To = personnel.Email;
                email.From = "help@criticalmassmedia.com";

                email.Subject = Functions.cmm_replace(email.Subject, "[STATION_CALLS]", station.StationName);
                email.Message = Functions.cmm_replace(email.Message, "[STATION_CALLS]", station.StationName);
                email.AttachmentLocation = fullDownloadFilePath;
                email.Send();
                #endregion
            }
            string returnValue = "Your Notes Have Been Downloaded<br><br>Click Here: <a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + subFolder + fileName + "\">" + fileName + "</a>";
            return returnValue;
        }

        public static void CreateRoomStyle(CMM.CMMWord cmmWord, CMM.SurveyRoom surveyRoom, string roomStyleName)
        {
            /*********************************************************/
            //check if style exists
            /*********************************************************/
            bool styleExists = CMMWord.Styles.StyleExists(cmmWord.CMMWordDocument, roomStyleName);

            if (styleExists)
            {
                return;
            }
            CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle("FOCUS_BLOG_STANDARD");
            CMM.CMMWord.Styles cmmStyle = CMM.CMMWord.Styles.CreateStyleFromDocumentStyle(adminDocumentStyle);
            System.Drawing.Color fontColor = AdminColor.ColorFromHex(surveyRoom.RoomFontColor);

            /*********************************************************/
            //convert it to Word Documetn Style and add it to the document
            /*********************************************************/
            GrapeCity.Documents.Word.Style gcWordStyle = cmmWord.CMMWordDocument.Styles.Add(roomStyleName, GrapeCity.Documents.Word.StyleType.Character);


            //**********************************************************************
            //set other font settings
            //**********************************************************************
            gcWordStyle.Font.Size = cmmStyle.FontSize;
            gcWordStyle.Font.Bold = cmmStyle.FontBold;


            if (cmmStyle.Underline)
            {
                gcWordStyle.Font.Underline = GrapeCity.Documents.Word.Underline.Single;
            }

            System.Drawing.Color newFontColor = System.Drawing.Color.FromArgb(fontColor.R, fontColor.G, fontColor.B);

            gcWordStyle.Font.Color.RGB = newFontColor;

            CMM.AdminFont adminFont = new CMM.AdminFont(cmmWord.DefaultFontID);
            gcWordStyle.Font.Name = adminFont.AdminFontName;

        }


        public static string PrintNotesExcel(int salesOrderID, string surveyRoomPrintList = "", string subNotePrintList = "", int printOptionType = 2, bool emailWhenDone = false)
        {
            /*************************************************************/
            //get the Sales Order To Work With and load other variables
            /*************************************************************/
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int modProjectID = salesOrder.GetMODGuideProjectID();
            CMM.Project modProject = new Project(modProjectID);
            modProject.LoadUserSurveyRecords();
            modProject.LoadQuestions();
            CMM.ScreenNames[] screenNameList = ScreenNames.ListAll();
            SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrderID);
            ModeratorNote[] modNoteList = ModeratorNote.List(salesOrderID);

            /*************************************************************/
            //create easy reference to user survey list
            /*************************************************************/
            UserSurvey[] modUserSurveyList = modProject.UserSurvey;

            /*************************************************************/
            //get the tag list
            /*************************************************************/
            CMM.UserSurvey_UserTag[] userSurveyTagList = CMM.UserSurvey_UserTag.List(modProjectID);

            /*************************************************************/
            //pre-build all the user tag names
            /*************************************************************/
            modUserSurveyList = CMM.UserSurvey_UserTag.AssignUserTags(modUserSurveyList, userSurveyTagList);

            /*************************************************************/
            //split out options into arrays
            /*************************************************************/
            string[] surveyRoomPrintListArray = Functions.Split(surveyRoomPrintList);
            string[] subNotePrintListArray = Functions.Split(subNotePrintList);

            /*************************************************************/
            //Tag the rooms that we want to process
            /*************************************************************/
            #region
            for (int surveyRoomCounter = 0; surveyRoomCounter < surveyRoomList.Length; surveyRoomCounter++)
            {
                CMM.SurveyRoom surveyRoom = surveyRoomList[surveyRoomCounter];
                surveyRoom.ShowRoom = false;

                if (surveyRoomPrintListArray.Length == 0)
                {
                    surveyRoom.ShowRoom = true;
                }
                else
                {
                    for (int checkCounter = 0; checkCounter < surveyRoomPrintListArray.Length; checkCounter++)
                    {
                        int checkSurveyRoomID = Functions.cmm_cint(surveyRoomPrintListArray[checkCounter]);
                        if (checkSurveyRoomID == surveyRoom.SurveyRoomID)
                        {
                            surveyRoom.ShowRoom = true;
                        }
                    }
                }
            }
            #endregion

            /*************************************************************/
            //get the user to generate file for
            /*************************************************************/
            #region
            int userID = 0;
            if (FocusGroupPlatform.IsModerator_2024())
            {
                userID = FocusGroupPlatform.GetUserID_2024();
            }
            else
            {
                //otherwise get the INtranet USerID
                userID = Functions.IntranetUserID();
            }
            #endregion


            /*************************************************************/
            //create the document name
            /*************************************************************/
            #region
            string fileName = "";
            string subFolder = "";

            fileName = salesOrder.SalesOrderName;
            //clean it up
            fileName = Functions.cmm_replace(fileName, "/", "_");
            fileName = Functions.cmm_replace(fileName, "\\", "_");
            //add userID and ModeratorNotes
            fileName += "_ModeratorNotes_" + Functions.DateTimeStamp() + ".xlsx";
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath();
            fullDownloadFilePath += "ModeratorNotes\\";
            subFolder = "ModeratorNotes\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += userID + "\\";
            subFolder += userID + "\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += fileName;
            #endregion

            /*************************************************************/
            /*variables to use for writing the data*/
            /*************************************************************/
            int rowIndex = 0;
            int columnIndex = -1;

            try
            {
                /*************************************************************/
                //initialize the file
                /*************************************************************/
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullDownloadFilePath, false);

                for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                {
                    CMM.SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                    surveyRoom.ExcelStyleName = "Room" + surveyRoom.SurveyRoomID;

                    CMM.CMMExcel.Styles style = new CMM.CMMExcel.Styles();

                    int fontRed = Functions.GetRedColorFromHex(surveyRoom.RoomFontColor);
                    int fontGreen = Functions.GetGreenColorFromHex(surveyRoom.RoomFontColor);
                    int fontBlue= Functions.GetBlueColorFromHex(surveyRoom.RoomFontColor);
                    style.FontColor = System.Drawing.Color.FromArgb(fontRed, fontGreen, fontBlue);

                    if (!surveyRoom.RoomBackGroundColorNone)
                    {
                        int fillRed = Functions.GetRedColorFromHex(surveyRoom.RoomBackGroundColor);
                        int fillGreen = Functions.GetGreenColorFromHex(surveyRoom.RoomBackGroundColor);
                        int fillBlue = Functions.GetBlueColorFromHex(surveyRoom.RoomBackGroundColor);
                        style.FillColor = System.Drawing.Color.FromArgb(fillRed, fillGreen, fillBlue);
                    }
                    style.FontBold = true;

                    CMM.CMMExcel.Styles.CreateStyle(cmmExcelFile.CMMWorkbook, surveyRoom.ExcelStyleName, style);

                }




                /*************************************************************/
                /*initialize header can column*/
                /*************************************************************/
                rowIndex = -1;
                columnIndex = -1;


                /*************************************************************/
                /*Write hour header*/
                /*************************************************************/
                #region

                rowIndex++;

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Main Header");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Category");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Room");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 300);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Screen Name");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Question Label");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 100);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "User Tag");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 400);


                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Post");
                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 500);

                #endregion

                /*************************************************************/
                /*loop though all the main note headers*/
                /*************************************************************/
                for (int noteCounter = 0; noteCounter < modNoteList.Length; noteCounter++)
                {

                    ModeratorNote modNote = modNoteList[noteCounter];

                    /*************************************************************/
                    /*get sub note groups*/
                    /*************************************************************/
                    ModeratorNoteSub[] subNoteList = ModeratorNoteSub.List(modNote.SurveyModeratorNoteID);
                    ModeratorNoteCustom[] moderatorCustomNoteList = ModeratorNoteCustom.List(modNote.SurveyModeratorNoteID, userID);

                    /*************************************************************/
                    /*decide which ones to process*/
                    /*************************************************************/
                    #region
                    for (int subCounter = 0; subCounter < subNoteList.Length; subCounter++)
                    {

                        ModeratorNoteSub subNote = subNoteList[subCounter];
                        subNote.ValidRecord = false;

                        if (subNotePrintListArray.Length == 0)
                        {
                            subNote.ValidRecord = true;
                        }
                        else
                        {
                            for (int checkCounter = 0; checkCounter < subNotePrintListArray.Length; checkCounter++)
                            {
                                int checkSubNoteID = Functions.cmm_cint(subNotePrintListArray[checkCounter]);
                                if (checkSubNoteID == subNote.SurveyModeratorSubNoteID)
                                {
                                    subNote.ValidRecord = true;
                                    break;
                                }
                            }
                        }
                    }

                    subNoteList = Array.FindAll(subNoteList, x => x.ValidRecord);

                    #endregion

                    /*************************************************************/
                    /*loop though the sub note categories*/
                    /*************************************************************/
                    for (int subCounter = 0; subCounter < subNoteList.Length; subCounter++)
                    {
                        ModeratorNoteSub subNote = subNoteList[subCounter];

                        /*************************************************************/
                        //get tagged records
                        /*************************************************************/
                        ModeratorNoteSubTagged[] taggedRecords = new ModeratorNoteSubTagged[0];
                        switch (printOptionType)
                        {
                            case 1: //cat, room, post time
                                taggedRecords = subNote.GetTaggedRecords();
                                break;
                            case 2: //cat, room, user
                                taggedRecords = subNote.GetTaggedRecordsSortRoomUser();
                                break;

                        }

                        /*************************************************************/
                        //loop through the tagged records
                        /*************************************************************/
                        for (int counter = 0; counter < taggedRecords.Length; counter++)
                        {

                            ModeratorNoteSubTagged record = taggedRecords[counter];
                            SurveyPost surveyPost = new SurveyPost(record.SurveyPostID);
                            UserSurvey postUserSurvey = CMM.UserSurvey.Find(modUserSurveyList, surveyPost.UserSurveyID);
                            SurveyRoom surveyRoom = CMM.SurveyRoom.FindRoomByID(surveyRoomList, postUserSurvey.RoomID);
                            SurveyQuestion surveyQuestion = CMM.SurveyQuestion.Find(modProject.SurveyQuestions, surveyPost.SurveyQuestionID);
                            ScreenNames screenName = CMM.ScreenNames.Find(screenNameList, postUserSurvey.ScreenNameID);

                            /*************************************************************/
                            //only if we want to show this room
                            /*************************************************************/
                            if (surveyRoom.ShowRoom)
                            {
                                //get the quesiton number (ex. 1.2_SessionGreetings, returns 1.2)
                                string[] questionLabelList = Functions.Split(surveyQuestion.StoreQuestion, "_");
                                string questionLabel = questionLabelList[0];

                                /***************************************************************/
                                // Format The Post Text
                                /***************************************************************/
                                #region
                                string postText = surveyPost.PostTextFormatted;
                                if (!string.IsNullOrEmpty(postText))
                                {
                                    postText = surveyPost.PostTextFormatted;
                                }
                                else
                                {
                                    postText = surveyPost.PostText;
                                }

                                //let's format the write text and get rid of HTML
                                postText = Functions.HTMLDecode(postText);
                                postText = Functions.cmm_text_moderator_notes(postText);
                                #endregion

                                rowIndex++;
                                columnIndex = -1;

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, modNote.NoteHeader);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, subNote.SubNoteHeader);

                                //room name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, surveyRoom.RoomName,"", surveyRoom.ExcelStyleName);

                                //screen name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, screenName.ScreenName);

                                //question label
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, questionLabel, "center");

                                //user tag
                                string fullUserTag = screenName.ScreenName + " | " + postUserSurvey.UserTag + " | " + questionLabel;
                                fullUserTag = Functions.UpperCase(fullUserTag); ;

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fullUserTag, "", surveyRoom.ExcelStyleName);


                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, postText);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 500);
                                cmmExcelFile.SetWrapText(rowIndex, columnIndex);

                            }
                        }
                    }

                }

                cmmExcelFile.Save();


            }
            catch (Exception ex)
            {
                return "There was a problem: " + ex.Message;
            }

            if (emailWhenDone)
            {
                CMM.Station station = new Station(salesOrder.StationID);

                //Send Email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 203);
                Personnel personnel = new CMM.Personnel(userID);
                email.To = personnel.Email;
                email.From = "help@criticalmassmedia.com";

                email.Subject = Functions.cmm_replace(email.Subject, "[STATION_CALLS]", station.StationName);
                email.Message = Functions.cmm_replace(email.Message, "[STATION_CALLS]", station.StationName);
                email.AttachmentLocation = fullDownloadFilePath;
                email.Send();
                #endregion
            }
            string returnValue = "Your Notes Have Been Downloaded<br><br>Click Here: <a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + subFolder + fileName + "\">" + fileName + "</a>";
            return returnValue;
        }
        #endregion
    }

    public class ModeratorNoteSubTagged
    {
        private int MasterTableID = 122;
        

        public int SurveyModeratorNoteTaggedID = 0;
        public int SurveyModeratorSubNoteID = 0;
        public int SurveyPostID = 0;
         public string DateAdded = "";
        public string AddedBy = "";

        public ModeratorNoteSubTagged() { }

        public ModeratorNoteSubTagged(int surveyModeratorNoteTaggedID)
        {
            string localFunction = "ModeratorNote()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-information");
                data.AddParam("@SurveyModeratorNoteTaggedID", surveyModeratorNoteTaggedID);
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
                this.SurveyModeratorNoteTaggedID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteTaggedID"));
                this.SurveyModeratorSubNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorSubNoteID"));
                this.SurveyPostID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPostID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("ModeratorNoteTagged.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }        
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyModeratorNoteTaggedID, fieldValue, trackChanges);
        }
        public static string Update(int surveyModeratorNoteTaggedID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ModeratorNoteSubTagged taggedNote = new ModeratorNoteSubTagged(surveyModeratorNoteTaggedID);
            taggedNote.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ModeratorNoteTagged.Add()";

            DatabaseConnect data = new DatabaseConnect();
            
            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-add");
                data.AddParam("@SurveyModeratorSubNoteID", this.SurveyModeratorSubNoteID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyModeratorNoteTaggedID = data.NewID(true);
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

            if (this.SurveyModeratorNoteTaggedID > 0)
            {
                this.Update("SurveyPostID", this.SurveyPostID);
                return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteTaggedID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't tag the record");

            }


        }
        public static void RemoveAllBySurveyPost(int surveyPostID)
        {
            string localFunction = "ModeratorNoteTagged.RemoveAllBySurveyPost()";

            DatabaseConnect data = new DatabaseConnect();

            if (surveyPostID == 0 )
            {
                return;
            }

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-remove-all");
                data.AddParam("@SurveyPostID", surveyPostID);
                data.Execute(true);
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

        public static void Remove(int surveyModeratorNoteTaggedID)
        {
            string localFunction = "ModeratorNoteTagged.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            if (surveyModeratorNoteTaggedID == 0)
            {
                return;
            }

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-remove");
                data.AddParam("@SurveyModeratorNoteTaggedID", surveyModeratorNoteTaggedID);
                data.Execute(true);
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
        public static void Remove(int surveyPostID, int subNoteID)
        {
            string localFunction = "ModeratorNoteTagged.Remove(int, int)";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tag-remove-by-post-by-note");
                data.AddParam("@SurveyPostID", surveyPostID);
                data.AddParam("@SurveyModeratorSubNoteID", subNoteID);
                data.Execute(true);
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
        public static string AddTaggedNotes()
        {

            int surveyPostID = Functions.cmm_cint(Functions.FormData("SurveyPostID"));
            string[] moderatorSuNotesList = Functions.Split(Functions.FormData("SurveyModeratorSubNoteID"));

            //remove all post
            RemoveAllBySurveyPost(surveyPostID);

            for (int counter = 0; counter < moderatorSuNotesList.Length; counter++)
            {
                int surveyModeratorSubNoteID = Functions.cmm_cint(moderatorSuNotesList[counter]);
                if (surveyModeratorSubNoteID > 0)
                {
                    ModeratorNoteSubTagged addTag = new ModeratorNoteSubTagged();
                    addTag.SurveyPostID = surveyPostID;
                    addTag.SurveyModeratorSubNoteID = surveyModeratorSubNoteID;
                    addTag.Add();
                }
            }

            //tage that the post was tagged
            SurveyPost.Update(surveyPostID, "ModeratorActivity", 1);
            return CMM.JSON.jsonWrite(false, "Tags have been saved");
            


        }

        public static string AddTaggedNote_2024(int surveyPostID, int subNoteID, int checkedValue)
        {

            ModeratorNoteSubTagged.Remove(surveyPostID, subNoteID);

            switch (checkedValue)
            {
                case 0: //unchecked
                    //do onothing
                    break;
                case 1://checked
                    ModeratorNoteSubTagged addTag = new ModeratorNoteSubTagged();
                    addTag.SurveyPostID = surveyPostID;
                    addTag.SurveyModeratorSubNoteID = subNoteID;
                    addTag.Add();

                    //tage that the post was tagged
                    SurveyPost.Update(surveyPostID, "ModeratorActivity", 1);

                    break;
            }


            return CMM.JSON.jsonWrite(true, "Tags have been saved");



        }
        public static ModeratorNoteSubTagged[] ListByModeratorNote(int surveyModeratorNoteID)
        {
            string localFunction = "ModeratorNoteTagged.List(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSubTagged[] theList = new ModeratorNoteSubTagged[0];

            try
            {
               
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-list");
                data.AddParam("@SurveyModeratorNoteID", surveyModeratorNoteID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSubTagged[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSubTagged();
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

        public static ModeratorNoteSubTagged[] ListByModeratorSubNote(int surveyModeratorNoteSubID)
        {
            string localFunction = "ListByModeratorSubNote.List(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSubTagged[] theList = new ModeratorNoteSubTagged[0];

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-sub-note-tagged-list");
                data.AddParam("@SurveyModeratorSubNoteID", surveyModeratorNoteSubID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSubTagged[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSubTagged();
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

        public static ModeratorNoteSubTagged[] ListByModeratorSubNoteSortRoomUser(int surveyModeratorNoteSubID)
        {
            string localFunction = "ListByModeratorSubNoteSortRoomUser.List(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSubTagged[] theList = new ModeratorNoteSubTagged[0];

            try
            {
              
                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-sub-note-tagged-list-sort-room-user");
                data.AddParam("@SurveyModeratorSubNoteID", surveyModeratorNoteSubID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSubTagged[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSubTagged();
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

        public static ModeratorNoteSubTagged[] ListBySurveyPostID(int surveyPostID)
        {
            string localFunction = "ModeratorNoteTagged.ListBySurveyPostID(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSubTagged[] theList = new ModeratorNoteSubTagged[0];

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-list-by-surveypostid");
                data.AddParam("@SurveyPostID", surveyPostID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSubTagged[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSubTagged();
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
        public static ModeratorNoteSubTagged[] ListByUserSurveyID(int userSurveyID)
        {
            string localFunction = "ModeratorNoteTagged.ListByUserSurveyID(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteSubTagged[] theList = new ModeratorNoteSubTagged[0];

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-tagged-list-by-usersurveyid");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteSubTagged[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteSubTagged();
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
        public static bool IsTaggedByModerator(int surveyModeratorSubNoteID, ModeratorNoteSubTagged[] taggedList)
        {
            for (int counter = 0; counter < taggedList.Length; counter++)
            {
                ModeratorNoteSubTagged tagged = taggedList[counter];
                if (tagged.SurveyModeratorSubNoteID == surveyModeratorSubNoteID)
                {
                    return true;
                }
            }

            return false;
        }

    }

    public class ModeratorNoteRoom
    {

        #region

        private const int MasterTableID = 251;


        public int SurveyModeratorNoteRoomID = 0;
        public int SurveyRoomID = 0;
        public int SurveyModeratorNoteID = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        //this is only used for form processing
        public bool MakeDefault = false;

        public ModeratorNoteRoom() { }
        public ModeratorNoteRoom(int surveyModeratorNoteRoomID)
        {
            string localFunction = "ModeratorNoteRoom()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ModeratorNoteRoom_Process";
                data.AddParam("@Type", "moderator-note-room-information");
                data.AddParam("@SurveyModeratorNoteRoomID", surveyModeratorNoteRoomID);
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
                this.SurveyModeratorNoteRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteRoomID"));
                this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID"));
                this.SurveyModeratorNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyRoomMarket.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public string Add()
        {
            string localFunction = "ModeratorNoteRoom.Add()";

            DatabaseConnect data = new DatabaseConnect();
                        
            try
            {

                data.StoredProcedure = "ModeratorNoteRoom_Process";
                data.AddParam("@Type", "moderator-note-room-add");
                data.AddParam("@SurveyModeratorNoteID", this.SurveyModeratorNoteID);
                data.AddParam("@SurveyRoomID", this.SurveyRoomID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyModeratorNoteRoomID = data.NewID(true);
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
            
            return CMM.JSON.jsonWrite(false, this.SurveyModeratorNoteRoomID.ToString());
            
        }
        public static ModeratorNoteRoom[] List(int surveyModeratorNoteID)
        {
            string localFunction = "ModeratorNoteRoom.List(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteRoom[] theList = new ModeratorNoteRoom[0];

            try
            {

                data.StoredProcedure = "ModeratorNoteRoom_Process";
                data.AddParam("@Type", "moderator-note-room-list");
                data.AddParam("@SurveyModeratorNoteID", surveyModeratorNoteID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteRoom[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteRoom();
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
            CMM.Data.UpdateField(ModeratorNoteRoom.MasterTableID, fieldName, this.SurveyModeratorNoteRoomID, fieldValue, trackChanges);
        }
        public static string Update(int surveyModeratorNoteRoomID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ModeratorNoteRoom roomNote = new ModeratorNoteRoom(surveyModeratorNoteRoomID);
            roomNote.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        public static void DeleteAll(int surveyModeratorNoteID)
        {
            ModeratorNoteRoom[] noteRoomList = List(surveyModeratorNoteID);
            for (int counter = 0; counter < noteRoomList.Length; counter++)
            {
                ModeratorNoteRoom noteRoom = noteRoomList[counter];
                noteRoom.Remove();
            }

        }
        public static bool RoomExists(int surveyRoomID, ModeratorNoteRoom[] noteRoomList)
        {
            for (int counter = 0; counter < noteRoomList.Length; counter++)
            {
                ModeratorNoteRoom noteRoom = noteRoomList[counter];
                if (noteRoom.SurveyRoomID == surveyRoomID)
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

    }

    public class ModeratorNoteCustom
    {
        #region

        public const int MasterTableID = 272;

        public int SurveyModeratorNoteCustomID = 0;
        public int SurveyModeratorNoteID = 0;
        public int ModeratorID = 0;
         public string ModeratorSummary = "";
         public string DateAdded = "";
         public string DateRemoved = "";

        public ModeratorNoteCustom() { }

        public ModeratorNoteCustom(int surveyModeratorNoteCustomID)
        {
            string localFunction = "ModeratorNoteCustom()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-custom-information");
                data.AddParam("@SurveyModeratorNoteCustomID", surveyModeratorNoteCustomID);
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
                this.SurveyModeratorNoteCustomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteCustomID"));
                this.SurveyModeratorNoteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyModeratorNoteID"));
                this.ModeratorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ModeratorID"));
                this.ModeratorSummary = DatabaseConnect.DataRowField(row, "ModeratorSummary");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
            }
            catch (Exception ex)
            {
                Log log = new Log("ModeratorNoteCustom.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static ModeratorNoteCustom[] List(int surveyModeratorNoteID, int moderatorID)
        {
            string localFunction = "ModeratorNoteCustom.List(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ModeratorNoteCustom[] theList = new ModeratorNoteCustom[0];

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-custom-list");
                data.AddParam("@SurveyModeratorNoteID", surveyModeratorNoteID);
                data.AddParam("@ModeratorID", moderatorID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ModeratorNoteCustom[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ModeratorNoteCustom();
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
            CMM.Data.UpdateField(ModeratorNoteCustom.MasterTableID, fieldName, this.SurveyModeratorNoteCustomID, fieldValue, trackChanges);
        }
        public static string Update(int surveyModeratorNoteCustomID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ModeratorNoteCustom notes = new ModeratorNoteCustom(surveyModeratorNoteCustomID);
            notes.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "ModeratorNoteCustom.Add()";

            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ModeratorSummary))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Summary");
            }

            try
            {

                data.StoredProcedure = "ModeratorNote_Process";
                data.AddParam("@Type", "moderator-note-custom-add");
                data.AddParam("@SurveyModeratorNoteID", this.SurveyModeratorNoteID);
                this.SurveyModeratorNoteCustomID = data.NewID(true);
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

            if (this.SurveyModeratorNoteCustomID > 0)
            {
                this.Update("ModeratorSummary", this.ModeratorSummary);
                this.Update("ModeratorID", this.ModeratorID);
                return CMM.JSON.jsonWrite(true, this.SurveyModeratorNoteCustomID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the Note");

            }


        }        
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
            }
            return CMM.JSON.jsonWrite(true, "success");
        }       
        #endregion
    }
}
