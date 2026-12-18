using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class StationCompetitorType
    {
        public const int STATION_COMPETITOR_COUNT = 4;
        public const int STATION_COMPETITOR_TYPE_PRIMARY = 1;
        public const int STATION_COMPETITOR_TYPE_SECONDARY = 2;
        public const int STATION_COMPETITOR_TYPE_RELEVANT = 3;
        public const int STATION_COMPETITOR_TYPE_OTHER = 4;

        public StationCompetitorType()
        {

        }


        public static string GetName(int competitorType)
        {
            string competitorTypeName = "N/A";

            switch (competitorType)
            {
                case STATION_COMPETITOR_TYPE_PRIMARY:
                    competitorTypeName = "Primary";
                    break;

                case STATION_COMPETITOR_TYPE_SECONDARY:
                    competitorTypeName = "Secondary";
                    break;

                case STATION_COMPETITOR_TYPE_RELEVANT:
                    competitorTypeName = "Relevant";
                    break;
                case STATION_COMPETITOR_TYPE_OTHER:
                    competitorTypeName = "Other";
                    break;
            }

            return competitorTypeName;
        }


        public static DropDownData[] DropDownList()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[STATION_COMPETITOR_COUNT];
            int recordCounter = 0;

           

            for (int counter = 1; counter <= STATION_COMPETITOR_COUNT; counter++)
            {
                string competitorName = GetName(counter);

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = counter.ToString();
                dropDownList[recordCounter].DropDownDescription = competitorName;
                recordCounter++;
            }

            return dropDownList;

        }
    }
    public class StationCompetitor
    {


        #region
        /*************************************************************************/
        public const int MasterTableID = 285;
        /*************************************************************************/

        public int StationCompetitorID = 0;
        public int StationID = 0;
        public int CompetitorStationID = 0;
        public int CompetitorType = 0;
         public string DateAdded = "";
        public string AddedBy = "";


        //used for OMT Sort
        public CMM.Station CMMStation = null;
        public Song.SpinsToDate[] songSpinCountList = null;
        
        
        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public StationCompetitor(int stationCompetitorID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationCompetitor(int)";

            try
            {
                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-information");
                data.AddParam("@StationCompetitorID", stationCompetitorID);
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
                log.AddNote("StationCompetitorID", StationCompetitorID);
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
        public StationCompetitor()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationCompetitor.LoadRecord(" + function + ")";

            try
            {
                this.StationCompetitorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationCompetitorID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.CompetitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CompetitorStationID", localFunction));
                this.CompetitorType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CompetitorType", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationCompetitor.MasterTableID, fieldName, this.StationCompetitorID, fieldValue, trackChanges);
        }
        public static string Update(int StationCompetitorID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationCompetitor StationCompetitor = new StationCompetitor(StationCompetitorID);
            StationCompetitor.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int StationCompetitorID)
        {
            StationCompetitor StationCompetitor = new StationCompetitor(StationCompetitorID);
            StationCompetitor.Remove();
        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-remove");
                data.AddParam("@StationCompetitorID", this.StationCompetitorID);
                data.Execute();
            }
            catch (Exception ex)
            {
                

            }
            finally
            {
                data.Dispose();
            }
        }

        public static void RemoveAllForStation (int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-remove-all-for-station");
                data.AddParam("@StationID", stationID);
                data.Execute();
            }
            catch (Exception ex)
            {


            }
            finally
            {
                data.Dispose();
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "StationCompetitor.Add()";

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a station");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@CompetitorStationID", this.CompetitorStationID);
                data.AddParam("@CompetitorType", this.CompetitorType);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationCompetitorID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.StationCompetitorID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.StationCompetitorID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static StationCompetitor[] MainList(int stationID)
        {
            string localFunction = "StationCompetitor.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationCompetitor[] list = null;

            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-main-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                list = new StationCompetitor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new StationCompetitor();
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


        public static Station[] NonMainList(int stationID)
        {
            string localFunction = "StationCompetitor.NonMainList()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Station[] list = null;

            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-non-master-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new Station();
                    list[rowCounter].LoadRecord(row);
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

        public static StationCompetitor[] CompleteList()
        {
            string localFunction = "StationCompetitor.CompleteList()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationCompetitor[] list = null;

            try
            {

                data.StoredProcedure = "StationCompetitor_Process";
                data.AddParam("@Type", "station-competitor-list-complete");
                dt = data.GetData(true, localFunction);
                list = new StationCompetitor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new StationCompetitor();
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

        public static bool IsCompetitor(int stationID, StationCompetitor[] competitorList)
        {
            for (int stationCounter = 0; stationCounter < competitorList.Length; stationCounter++)
            {
                StationCompetitor stationCompetitor = competitorList[stationCounter];
                if (stationCompetitor.CompetitorStationID == stationID)
                {
                    return true;
                }
            }
            return false;
        }



        public static StationCompetitor[] GetCompetitorStationListByStation(StationCompetitor[] competitorList, int stationID)
        {
            StationCompetitor[] fiilteredList = Array.FindAll(competitorList, x => x.StationID == stationID);
            return fiilteredList;
        }
        public static CMM.Station GetCompetitorStation(StationCompetitor[] competitorList, int stationCompeitotrType)
        {
            CMM.Station station = new Station();

            for (int counter = 0; counter < competitorList.Length; counter++)
            {
                StationCompetitor stationCompetitor = competitorList[counter];

                if (stationCompetitor.CompetitorType == stationCompeitotrType)
                {
                    station = new Station(stationCompetitor.CompetitorStationID);
                    return station;
                }
            }

            return station;
        }
        #endregion

        public class Excel
        {
            public static void GenerateExcelFile(int userID = 0)
            {
                try
                {
                    int rowIndex = 0;
                    int columnIndex = 0;
                    int worksheetCounter = -1;

                    string fileName = "Station Competitor List_" + Functions.DateTimeStamp() + "_.xlsx";
                    string fullPath = Globals.TemporaryProcessingPath() + fileName;
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                    CMM.StationCompetitor[] stationCompetitorList = StationCompetitor.CompleteList();

                    //remove the file if already exists
                    CMM.Functions.FileRemove(fullPath);

                    //Set WorkSheet Tab
                    worksheetCounter++;
                    cmmExcelFile.NewWorkSheet(worksheetCounter, "The List");

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = -1; //start at -1 so we can increment to zero

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 125);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Freq", "freq", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "", 175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Owner", "", 250);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "", "", 20);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Competitor\nStation", "", 125);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Competitor\nFreq", "freq", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Competitor\nFormat", "", 175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Competitor\nOwner", "", 250);
                 
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Competitor\nType", "", 250);

                    #endregion

                    /*********************************************************************/
                    //Now loop through each record
                    /*********************************************************************/
                    int currentStationID = 0;
                    CMM.Station currentStation = new Station();
                    CMM.Format currentFormat = new Format();
                    CMM.Owner currentOwner = new Owner();

                    for (int stationCounter = 0; stationCounter < stationCompetitorList.Length; stationCounter++)
                    {
                        StationCompetitor stationCompetitor = stationCompetitorList[stationCounter];
                        columnIndex = -1;
                        
                        if (currentStationID != stationCompetitor.StationID)
                        {
                            currentStation = new CMM.Station(stationCompetitor.StationID);
                            currentFormat = new CMM.Format(currentStation.FormatID);
                            currentOwner = new CMM.Owner(currentStation.OwnerID);
                            currentStationID = currentStation.StationID;
                        }

                        CMM.Station competitorStation = new Station(stationCompetitor.CompetitorStationID);
                        CMM.Format competitorFormat = new Format(competitorStation.FormatID);
                        CMM.Owner competitorOwner = new Owner(competitorStation.OwnerID);
                        string competitorType = CMM.StationCompetitorType.GetName(stationCompetitor.CompetitorType);

                        rowIndex++;
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, currentStation.StationName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, currentStation.Frequency, "string");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, currentFormat.FormatName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, currentOwner.OwnerName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorStation.StationName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorStation.Frequency, "string");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorFormat.FormatName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorOwner.OwnerName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorType);
                    }


                    cmmExcelFile.Save();


                    //Send Email
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
                    Personnel personnel = new CMM.Personnel(userID);
                    email.To = personnel.Email;
                    email.From = "help@criticalmassmedia.com";
                    email.AttachmentLocation = fullPath;
                    email.Subject = "Station Competitor List: " + CMM.Functions.cmm_date(CMM.Functions.Today());
                    email.Message = "Here is your Station Competitor File";
                    email.Send();
                    #endregion
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
