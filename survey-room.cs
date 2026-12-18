using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace CMM
{
    public class SurveyRoom
    {

        #region
        private int MasterTableID = 152;


        public int SurveyRoomID = 0;
        public int SalesOrderID = 0;
        public int RoomNumber = 0;
         public string RoomFontColor = "";
         public string RoomBackGroundColor = "";
        
        public bool RoomBackGroundColorNone = false;
         public string RoomName = "";
        //   public string RoomNameAdmin = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public bool AllMarkets = true;
         public string RoomDescription = "";
        public int ModeratorID = 0;
         public string DiscussionBoardHeader = "";
        //dion delete public bool StopRecruiting = false;

        //this is only used for form processing
        public bool MakeDefault = false;
         public string SurveyMarketID = "";
        public bool SameForAllRooms = false;

        //this is for Stats Count Logging
        public int TotalRecords = 0;
        public int TotalRecordsFiltered = 0;
        public int TotalRecordsValidated = 0;
        public int TotalRecordsValidatedFiltered = 0;


        //for filtering
        public bool ShowRoom = true;
        public string ExcelStyleName = "";


        public SurveyRoom() { }
        public SurveyRoom(int surveyRoomID)
        {
            string localFunction = "SurveyRoomID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-information");
                data.AddParam("@SurveyRoomID", surveyRoomID);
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
                this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.RoomNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RoomNumber"));
                this.RoomFontColor = DatabaseConnect.DataRowField(row, "RoomFontColor");
                this.RoomBackGroundColor = DatabaseConnect.DataRowField(row, "RoomBackGroundColor");
                this.RoomBackGroundColorNone = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RoomBackGroundColorNone"));
                this.RoomName = DatabaseConnect.DataRowField(row, "RoomName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.AllMarkets = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllMarkets"));
                this.RoomDescription = DatabaseConnect.DataRowField(row, "RoomDescription");
                this.ModeratorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ModeratorID"));
                this.DiscussionBoardHeader = DatabaseConnect.DataRowField(row, "DiscussionBoardHeader");
               //dion this.StopRecruiting = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StopRecruiting"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyPost.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static void Copy(int fromSalesOrderID, int toSalesOrderID)
        {
            string localFunction = "SurveyRoom.Copy()";
            DatabaseConnect data = new DatabaseConnect();

            if ((fromSalesOrderID == 0) || (toSalesOrderID == 0))
            {
                return;
            }
            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-copy-to-project");
                data.AddParam("@FromSalesOrderID", fromSalesOrderID);
                data.AddParam("@ToSalesOrderID", toSalesOrderID);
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
        public static void CopyResetValues(int toSalesOrderID)
        {
            string localFunction = "SurveyRoom.CopyResetValues()";
            DatabaseConnect data = new DatabaseConnect();

            if (toSalesOrderID == 0)
            {
                return;
            }
            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-copy-to-project-reset");
                data.AddParam("@ToSalesOrderID", toSalesOrderID);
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
        public static SurveyRoom[] List(int salesOrderID)
        {
            string localFunction = "SurveyRoom.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyRoom[] theList = new SurveyRoom[0];

            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-list");
                data.AddParam("@SalesOrderID", salesOrderID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyRoom[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyRoom();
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
        public static SurveyRoom[] List(int salesOrderID, int moderatorID)
        {
            string localFunction = "SurveyRoom.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyRoom[] theList = new SurveyRoom[0];

            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-list-by-moderator");
                data.AddParam("@SalesOrderID", salesOrderID);
                data.AddParam("@ModeratorID", moderatorID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyRoom[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyRoom();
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
        public static SurveyRoom[] ListBySureyQuestion(int surveyQuestionID)
        {
            string localFunction = "SurveyRoom.ListBySureyQuestion()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyRoom[] theList = new SurveyRoom[0];

            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-list-by-surveyquestion");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyRoom[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyRoom();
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
        public static DropDownData[] DropDownList(SurveyRoom[] roomList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[roomList.Length + 1];
            int recordCounter = 0;

            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "--- None ---";
            recordCounter++;

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = roomList[counter].SurveyRoomID.ToString();
                dropDownList[recordCounter].DropDownDescription = roomList[counter].RoomName;
                recordCounter++;
            }

            return dropDownList;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyRoomID, fieldValue, trackChanges);
        }
        public static string Update(int surveyRoomID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyRoom surveyRoom = new SurveyRoom(surveyRoomID);
            surveyRoom.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static int MaxDefaultRoomNumber()
        {
            SurveyRoom[] defaultRoomList = SurveyRoom.List(0);

            int maxRoomNumber = 0;
            for (int counter = 0; counter < defaultRoomList.Length; counter++)
            {
                SurveyRoom room = defaultRoomList[counter];
                maxRoomNumber = room.RoomNumber;
            }

            return maxRoomNumber;
        }
        public static string CreateDefault(int surveyRoomID)
        {
            SurveyRoom copyFromRoom = new CMM.SurveyRoom(surveyRoomID);
            SurveyRoom newRoom = new CMM.SurveyRoom();
            int maxRoomNumber = MaxDefaultRoomNumber();
            maxRoomNumber++;

            newRoom.SalesOrderID = 0;  //default
            newRoom.RoomFontColor = copyFromRoom.RoomFontColor;
            newRoom.RoomBackGroundColorNone = copyFromRoom.RoomBackGroundColorNone;
            newRoom.RoomBackGroundColor = copyFromRoom.RoomBackGroundColor;
            newRoom.RoomNumber = maxRoomNumber;
            newRoom.RoomName = "Room " + newRoom.RoomNumber;
            newRoom.Add();
            return "";

        }
        public string Add(bool defaultRoom = false)
        {
            string localFunction = "SurveyRoom.Add()";

            string[] surveyMarketIDList = Functions.Split(this.SurveyMarketID);

            if (string.IsNullOrEmpty(this.RoomName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Room Name");
            }


            if (!defaultRoom)
            {
                if (this.SalesOrderID > 0)
                {
                    SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
                    if (salesOrder.MultiMarketProject)
                    {
                        bool validMarket = false;
                        for (int counter = 0; counter < surveyMarketIDList.Length; counter++)
                        {
                            int surveyMarketID = Functions.cmm_cint(surveyMarketIDList[counter]);

                            if (surveyMarketID > 0)
                            {
                                validMarket = true;
                            }
                        }

                        if (!validMarket)
                        {
                            return CMM.JSON.jsonWrite(false, "Please select at least one market for this room");
                        }
                    }

                }
            }

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@Type", "survey-room-add");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                this.SurveyRoomID = data.NewID(true);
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

            if (this.SurveyRoomID > 0)
            {
                this.Update("RoomNumber", this.RoomNumber);
                this.Update("RoomFontColor", this.RoomFontColor);
                this.Update("RoomBackGroundColor", this.RoomBackGroundColor);
                this.Update("RoomBackGroundColorNone", this.RoomBackGroundColorNone);
                this.Update("RoomName", this.RoomName);
                this.Update("RoomDescription", this.RoomDescription);
                this.Update("ModeratorID", this.ModeratorID);
                this.Update("DiscussionBoardHeader", this.DiscussionBoardHeader);

                //if we want to make it a default as well
                if (this.MakeDefault)
                {
                    CreateDefault(this.SurveyRoomID);
                }


                for (int counter = 0; counter < surveyMarketIDList.Length; counter++)
                {
                    int surveyMarketID = Functions.cmm_cint(surveyMarketIDList[counter]);
                    SurveyRoomMarket surveyRoomMarket = new CMM.SurveyRoomMarket();
                    surveyRoomMarket.SurveyMarketID = surveyMarketID;
                    surveyRoomMarket.SurveyRoomID = this.SurveyRoomID;
                    surveyRoomMarket.Add();
                }

                if (this.SameForAllRooms)
                {
                    MakeSameForAllRooms(this.SalesOrderID, this.ModeratorID);
                }

                return CMM.JSON.jsonWrite(true, this.SurveyRoomID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the room");

            }




        }
        public static void MakeSameForAllRooms(int salesOrderID, int moderatorID)
        {
            SurveyRoom[] roomList = List(salesOrderID);

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom room = roomList[counter];
                room.Update("ModeratorID", moderatorID);
            }

        }
        public string Update()
        {
            string[] surveyMarketIDList = Functions.Split(this.SurveyMarketID);

            if (this.SalesOrderID > 0)
            {
                SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
                if (salesOrder.MultiMarketProject)
                {
                    bool validMarket = false;
                    for (int counter = 0; counter < surveyMarketIDList.Length; counter++)
                    {
                        int surveyMarketID = Functions.cmm_cint(surveyMarketIDList[counter]);

                        if (surveyMarketID > 0)
                        {
                            validMarket = true;
                        }
                    }

                    if (!validMarket)
                    {
                        return CMM.JSON.jsonWrite(false, "Please select at least one market for this room");
                    }
                }

            }

            this.Update("RoomNumber", this.RoomNumber);
            this.Update("RoomFontColor", this.RoomFontColor);
            this.Update("RoomBackGroundColor", this.RoomBackGroundColor);
            this.Update("RoomBackGroundColorNone", this.RoomBackGroundColorNone);
            this.Update("RoomName", this.RoomName);
            this.Update("RoomDescription", this.RoomDescription);
            this.Update("ModeratorID", this.ModeratorID);
            this.Update("DiscussionBoardHeader", this.DiscussionBoardHeader);
            //dionthis.Update("StopRecruiting", this.StopRecruiting);
            SurveyRoomMarket.RemoveAllBySurveyRoomID(this.SurveyRoomID);

            for (int counter = 0; counter < surveyMarketIDList.Length; counter++)
            {
                int surveyMarketID = Functions.cmm_cint(surveyMarketIDList[counter]);
                SurveyRoomMarket surveyRoomMarket = new CMM.SurveyRoomMarket();
                surveyRoomMarket.SurveyMarketID = surveyMarketID;
                surveyRoomMarket.SurveyRoomID = this.SurveyRoomID;
                surveyRoomMarket.Add();
            }

            if (this.SameForAllRooms)
            {
                MakeSameForAllRooms(this.SalesOrderID, this.ModeratorID);
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }



            return CMM.JSON.jsonWrite(true, "success");
        }
         public string Example()
        {
            string example = "";

            if (this.RoomBackGroundColorNone)
            {
                example = "<span style=\"padding: 5px; color: " + this.RoomFontColor + ";\">Example</span>";
            }
            else
            {
                example = "<span style=\"padding: 5px; color: " + this.RoomFontColor + "; background-color: " + this.RoomBackGroundColor + ";\">Example</span>";
            }
            return example;
        }
        public string WriteText(string writeText)
        {
            string example = "";

            if (this.RoomBackGroundColorNone)
            {

                example = "<span style=\"padding: 5px; color: " + this.RoomFontColor + ";\">" + writeText + "</span>";
            }
            else
            {
                example = "<span style=\"padding: 5px; color: " + this.RoomFontColor + "; background-color: " + this.RoomBackGroundColor + ";\">" + writeText + "</span>";

            }
            return example;
        }
        public static string CopyDefaultRooms()
        {
            int salesOrderID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SalesOrderID"));
            string[] surveyRoomList = CMM.Functions.Split(CMM.Functions.FormData("SurveyRoomID"));

            if (salesOrderID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find Sales Order");
            }

            for (int counter = 0; counter < surveyRoomList.Length; counter++)
            {
                int surveyRoomID = CMM.Functions.cmm_cint(surveyRoomList[counter]);
                if (surveyRoomID > 0)
                {

                    SurveyRoom surveyRoom = new SurveyRoom(surveyRoomID);

                    SurveyRoom addSurveyRoom = new SurveyRoom();
                    addSurveyRoom.SalesOrderID = salesOrderID;
                    addSurveyRoom.RoomName = surveyRoom.RoomName;
                    addSurveyRoom.RoomBackGroundColor = surveyRoom.RoomBackGroundColor;
                    addSurveyRoom.RoomBackGroundColorNone = surveyRoom.RoomBackGroundColorNone;
                    addSurveyRoom.RoomFontColor = surveyRoom.RoomFontColor;
                    addSurveyRoom.Add(true);

                }
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string RenumberRooms(int salesOrderID)
        {
            SurveyRoom[] roomList = SurveyRoom.List(salesOrderID);
            int roomNumber = 0;

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom room = roomList[counter];

                roomNumber++;

                room.Update("RoomNumber", roomNumber);
                string roomName = room.RoomName;
                roomName = Functions.cmm_replace(roomName, room.RoomNumber.ToString(), roomNumber.ToString());
                room.Update("RoomName", roomName);


            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string UploadDefaults(int salesOrderID)
        {
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            string returnMessage = "";

            //if we don't have a valid project
            if (salesOrder.SalesOrderID == 0)
            {
                return "";
            }

            SurveyRoom[] defaultRoomList = List(0);

            //for the number of rooms, add the default rooms

            returnMessage = "";
            //for each room, create one for the project
            for (int counter = 1; counter <= salesOrder.NumStudies; counter++)
            {
                SurveyRoom defaultRoom = FindRoomInList(defaultRoomList, counter);

                if (defaultRoom.SurveyRoomID == 0)
                {
                    returnMessage += "Could not create <strong>Room #" + counter + "</strong>, There is no default Room #" + counter + "<br>";
                }
                else
                {
                    SurveyRoom newRoom = new SurveyRoom();

                    newRoom.SalesOrderID = salesOrder.SalesOrderID;
                    newRoom.RoomNumber = defaultRoom.RoomNumber;
                    newRoom.RoomFontColor = defaultRoom.RoomFontColor;
                    newRoom.RoomBackGroundColor = defaultRoom.RoomBackGroundColor;
                    newRoom.RoomBackGroundColorNone = defaultRoom.RoomBackGroundColorNone;
                    newRoom.RoomName = defaultRoom.RoomName;

                    newRoom.Add();
                }
            }


            return returnMessage;
        }
        public static string CheckForValidRoomCounter(int salesOrderID, bool showFullMessage = false)
        {
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            SurveyRoom[] projectRoomList = List(salesOrderID);
            SurveyRoom[] defaultRoomList = List(0);

            string returnMessage = "";


            if (salesOrder.NumStudies < projectRoomList.Length)
            {
                returnMessage = "You have More Rooms (" + projectRoomList.Length + ") setup then you have assigned in the Sales Order (" + salesOrder.NumStudies + ")";
                return returnMessage;
            }

            if (salesOrder.NumStudies > projectRoomList.Length)
            {
                returnMessage = "<div class=\"alert alert-danger\">You only have " + projectRoomList.Length + " rooms setup, but the Sales Order is setup for " + salesOrder.NumStudies + " rooms</div></div>";

                if (showFullMessage)
                {
                    //let's loop through and see if there is one that exists
                    for (int counter = 1; counter <= salesOrder.NumStudies; counter++)
                    {
                        //check to see if we have one for this project and this room
                        SurveyRoom currentRoom = FindRoomInList(projectRoomList, counter);

                        //if the room doesn't exists, then let's see if there is a default room
                        if (currentRoom.SurveyRoomID == 0)
                        {
                            SurveyRoom findDefaultRoom = FindRoomInList(defaultRoomList, counter);

                            //a default room exists
                            if (findDefaultRoom.SurveyRoomID > 0)
                            {
                                returnMessage += "<hr>";
                                returnMessage += "<br>Room #" + counter + " isn't setup for the project.<br>";
                                returnMessage += "But there is a Default Room #" + counter + "<br>";
                                returnMessage += "If you would like to create Room #" + counter + " using this Default Room<bR>";
                                returnMessage += "Press Button Below<bR>";
                                returnMessage += "<button type=\"button\" class=\"btn btn-cmm\" onClick=\"surveyRoomCreateFromDefault(" + salesOrderID + ", " + counter + ");\">Create Room #" + counter + "</button>";

                            }
                        }



                    }
                    return returnMessage;
                }

            }



            return returnMessage;

        }
        public static SurveyRoom FindRoomInList(SurveyRoom[] roomList, int roomNumber)
        {
            SurveyRoom surveyRoom = new SurveyRoom();

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom tempSurveyRoom = roomList[counter];
                if (tempSurveyRoom.RoomNumber == roomNumber)
                {
                    return tempSurveyRoom;
                }
            }

            return surveyRoom;

        }
        public static SurveyRoom FindRoomByID(SurveyRoom[] roomList, int surveyRoomID)
        {
            SurveyRoom surveyRoom = new SurveyRoom();

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom tempSurveyRoom = roomList[counter];
                if (tempSurveyRoom.SurveyRoomID == surveyRoomID)
                {
                    return tempSurveyRoom;
                }
            }

            return surveyRoom;

        }

         
        public bool MarketSelectedFoRoom(int marketID, CMM.SurveyRoomMarket[] surveyRoomMarketList = null)
        {

            for (int counter = 0; counter < surveyRoomMarketList.Length; counter++)
            {
                SurveyRoomMarket surveyRoomMarket = surveyRoomMarketList[counter];
                SurveyMarket surveyMarket = new SurveyMarket(surveyRoomMarket.SurveyMarketID);

                if (surveyMarket.MarketID == marketID)
                {
                    return true;
                }

            }

            return false;

        }
        public string WriteOutMarkets()
        {
            SurveyRoomMarket[] surveyRoomMarketList = SurveyRoomMarket.ListBySurveyRoom(this.SurveyRoomID);
            string writeOutList = "";

            for (int counter = 0; counter < surveyRoomMarketList.Length; counter++)
            {
                SurveyRoomMarket surveyRoomMarket = surveyRoomMarketList[counter];
                SurveyMarket surveyMarket = new SurveyMarket(surveyRoomMarket.SurveyMarketID);
                Market market = new Market(surveyMarket.MarketID);

                writeOutList += market.MarketName + "<br>";

            }

            if (string.IsNullOrEmpty(writeOutList))
            {
                SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
                Station station = new Station(salesOrder.StationID);
                Market market = new Market(station.MarketID);

                writeOutList = market.MarketName;
            }
            return writeOutList;
        }
        public static void UpdateRecordCount(SurveyRoom[] roomList, UserSurvey userSurvey, bool filteredRecord)
        {
            //tag if the record has been validated
            bool recordValidated = false;
            string inviteValidated = CMM.Functions.cmm_date(userSurvey.ValidationDate);
            if (!string.IsNullOrEmpty(inviteValidated))
            {
                recordValidated = true;
            }

            //find the room and update the counters
            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom surveyRoom = roomList[counter];
                if (surveyRoom.SurveyRoomID == userSurvey.RoomID)
                {
                    if (filteredRecord)
                    {
                        surveyRoom.TotalRecordsFiltered++;
                        if (recordValidated)
                        {
                            surveyRoom.TotalRecordsValidatedFiltered++;
                        }
                    }
                    else
                    {
                        surveyRoom.TotalRecords++;
                        if (recordValidated)
                        {
                            surveyRoom.TotalRecordsValidated++;
                        }
                    }
                }
            }
        }
        public static SurveyRoom[] FilterTagRoomList(SurveyRoom[] surveyRoomList, string showFilterRoomList)
        {
            //this function simply tags the rooms, but doesn't filter off of them            
            for (int surveyRoomCounter = 0; surveyRoomCounter < surveyRoomList.Length; surveyRoomCounter++)
            {
                SurveyRoom surveyRoom = surveyRoomList[surveyRoomCounter];
                //reset 
                surveyRoom.ShowRoom = false;
                if (Functions.cmm_findValue(surveyRoom.SurveyRoomID, showFilterRoomList))
                {
                    surveyRoom.ShowRoom = true;
                }
            }

            return surveyRoomList;
        }
        public static SurveyRoom[] FilterRoomList(SurveyRoom[] surveyRoomList, string showFilterRoomList)
        {
            surveyRoomList = FilterTagRoomList(surveyRoomList, showFilterRoomList);
            surveyRoomList = Array.FindAll(surveyRoomList, x => x.ShowRoom == true);
            return surveyRoomList;

        }


        public static SurveyRoom[] AffectedByPersonnel(int moderatorID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            SurveyRoom[] theList = null;
            int counter = 0;
            string localFunction = "SurveyRoom.AffectedByPersonnel";
            try
            {
                data.StoredProcedure = "SurveyRoom_Process";
                data.AddParam("@type", "survey-room-moderator-affected-by-personnel");
                data.AddParam("@ModeratorID", moderatorID);
                dt = data.GetData(true, localFunction);
                theList = new SurveyRoom[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyRoom();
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
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }
        #endregion
    }

    public class SurveyRoomMarket
    {

        #region
        private int MasterTableID = 249;


        public int SurveyRoomMarketID = 0;
        public int SurveyRoomID = 0;
        public int SurveyMarketID = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public bool AllMarkets = true;

        //this is only used for form processing
        public bool MakeDefault = false;

       


        public SurveyRoomMarket() { }
        public SurveyRoomMarket(int surveyRoomMarketID)
        {
            string localFunction = "SurveyRoomMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyRoomMarket_Process";
                data.AddParam("@Type", "survey-room-market-information");
                data.AddParam("@SurveyRoomMarketID", surveyRoomMarketID);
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
                this.SurveyRoomMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomMarketID"));
                this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID"));
                this.SurveyMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyMarketID"));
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
        public static SurveyRoomMarket[] ListBySurveyRoom(int surveyRoomID)
        {
            string localFunction = "SurveyRoomMarket.ListBySurveyRoom()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyRoomMarket[] theList = new SurveyRoomMarket[0];

            try
            {

                data.StoredProcedure = "SurveyRoomMarket_Process";
                data.AddParam("@Type", "survey-room-market-list-by-survey-room");
                data.AddParam("@SurveyRoomID", surveyRoomID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyRoomMarket[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyRoomMarket();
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
        public static void Copy(int toSalesOrderID)
        {
            string localFunction = "SurveyRoomMarket.Copy()";
            DatabaseConnect data = new DatabaseConnect();

            if (toSalesOrderID == 0)
            {
                return;
            }
            try
            {

                data.StoredProcedure = "SurveyRoomMarket_Process";
                data.AddParam("@Type", "survey-room-market-copy-to-project");
                data.AddParam("@ToSalesOrderID", toSalesOrderID);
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
        public static DropDownData[] DropDownList(SurveyRoomMarket[] surveyRoomMarketLIst)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[surveyRoomMarketLIst.Length + 1];
            int recordCounter = 0;

            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "--- None ---";
            recordCounter++;

            for (int counter = 0; counter < surveyRoomMarketLIst.Length; counter++)
            {
                SurveyRoomMarket surveyRoomMarket = surveyRoomMarketLIst[counter];
                SurveyRoom surveyRoom = new SurveyRoom(surveyRoomMarket.SurveyRoomID);
                SurveyMarket surveyMarket = new SurveyMarket(surveyRoomMarket.SurveyMarketID);
                Market market = new CMM.Market(surveyMarket.MarketID);

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyRoomMarket.SurveyRoomMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyRoom.RoomName + ": " + market.MarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyRoomMarketID, fieldValue, trackChanges);
        }
        public static string Update(int surveyRoomMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyRoomMarket surveyRoomMarket = new SurveyRoomMarket(surveyRoomMarketID);
            surveyRoomMarket.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }       
        public string Add()
        {
            string localFunction = "SurveyRoomMarket.Add()";           

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyRoomMarket_Process";
                data.AddParam("@Type", "survey-room-market-add");
                data.AddParam("@SurveyRoomID", this.SurveyRoomID);
                data.AddParam("@SurveyMarketID", this.SurveyMarketID);
                this.SurveyRoomID = data.NewID(true);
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

            if (this.SurveyRoomMarketID > 0)
            {                
                return CMM.JSON.jsonWrite(true, this.SurveyRoomMarketID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the Room/Market Combo");

            }




        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }            

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static void RemoveAllBySurveyRoomID(int surveyRoomID)
        {
            string localFunction = "SurveyRoomMarket.RemoveAllBySurveyRoomID()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyRoomMarket_Process";
                data.AddParam("@Type", "survey-room-market-remove-all-by-survey-room");
                data.AddParam("@SurveyRoomID", surveyRoomID);
                data.AddParam("@UserName", Functions.CurrentUser());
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

       
        #endregion
    }
}
