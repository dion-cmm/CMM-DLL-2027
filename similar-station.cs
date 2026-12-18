using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class SimilarStation
    {

        /*************************************************************************/
        public const int MasterTableID = 395;
        /*************************************************************************/

        /*************************************************************************/
        public int SimilarStationRecordID = 0;
         public string StationName = "";
        public int StationID = 0;
         public string SimilarStationName = "";
        public int SimilarStationID = 0;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public SimilarStation()
        {

        }
        public SimilarStation(int similarStationRecordID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SimilarStation()";

            try
            {

                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-information");
                data.AddParam("@SimilarStationRecordID", similarStationRecordID);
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
                log.AddNote("similarStationRecordID", similarStationRecordID);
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
            string localFunction = "SimilarStation.LoadRecord(" + function + ")";
            try
            {
                this.SimilarStationRecordID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SimilarStationRecordID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                this.SimilarStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SimilarStationID", localFunction));
                this.SimilarStationName = DatabaseConnect.DataRowField(row, "SimilarStationName", localFunction);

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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //update the data
            CMM.Data.UpdateField(SimilarStation.MasterTableID, fieldName, this.SimilarStationRecordID, fieldValue);
        }
        public static string Update(int similarStationRecordID, string fieldName, object fieldValue)
        {
            SimilarStation similarStation = new SimilarStation(similarStationRecordID);
            similarStation.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void Add(string stationName, string similarStationName)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-similar-station-add");
                data.AddParam("@StationName", stationName);
                data.AddParam("@SimilarStationName", similarStationName);
                data.Execute();
            }
            catch 
            {
            }
            finally
            {
                data.Dispose();
            }


        }
        public static void Add(int mainStationID, int similarStationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            CMM.Station mainStation = new Station(mainStationID);
            CMM.Station similarStation = new Station(similarStationID);

            try
            {

                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-similar-station-add");
                data.AddParam("@StationName", mainStation.StationName);
                data.AddParam("@SimilarStationName", similarStation.StationName);
                data.AddParam("@StationID", mainStationID);
                data.AddParam("@SimilarStationID", similarStationID);
                data.Execute();
            }
            catch 
            {
            }
            finally
            {
                data.Dispose();
            }


        }
        public static void Remove(int mainStationID, int similarStationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-similar-station-remove");
                data.AddParam("@StationID", mainStationID);
                data.AddParam("@SimilarStationID", similarStationID);
                data.Execute();
            }
            catch 
            {
            }
            finally
            {
                data.Dispose();
            }


        }
        public static void RemoveAllSimilarStationRecords()
        {
            DatabaseConnect data = new DatabaseConnect();


            try
            {

                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-similar-station-remove-all-records");
                data.Execute();
            }
            catch
            {
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void TagRecordsWithStationID()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-tag-station-ids");
                data.Execute();
            }
            catch 
            {
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void AddDefaultBreakouts(int stationID, int projectTypeID)
        {
            //this will look a Global Setting and get the ID's of the Breakouts and add them to the station

            string defaultBreakouts = "";

            switch (projectTypeID)
            {
                case Globals.OMT:
                    defaultBreakouts = CMM.GlobalSettings.GetValue(133); //Custom consolidated dfault breakouts
                    break;
                case Globals.CALLOUT:

                    defaultBreakouts = CMM.GlobalSettings.GetValue(133); //Custom consolidated dfault breakouts
                    break;
            }
            string[] defaultBreakoutArray = Functions.Split(defaultBreakouts);

            for (int breakoutCounter = 0; breakoutCounter < defaultBreakoutArray.Length; breakoutCounter++)
            {
                int breakoutID = Functions.cmm_cint(defaultBreakoutArray[breakoutCounter]);
                if (breakoutID > 0)
                {
                    SimilarStation.StationBreakout.Add(stationID, breakoutID);
                }
            }


        }
        /*************************************************************************/
        public static CMM.Station[] ListByStation(int cmmStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] list = new CMM.Station[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.List";
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-similar-station-list-by-station-id");
                data.AddParam("@StationID", cmmStationID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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

            return list;

        }
        public static CMM.Station[] ListOfMainStations()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] list = new CMM.Station[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.ListOfMainStations";
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-list-of-main-stations");
                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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

            return list;

        }
        public static string[] ListOfNonTaggedMainStations()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string[] list = new string[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.ListOfNonTaggedMainStations";
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-list-of-untagged-main-station");
                dt = data.GetData(true, localFunction);
                list = new string[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = DatabaseConnect.DataRowField(row, "StationName", localFunction);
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

            return list;

        }
        public static string[] ListOfNonTaggedSimilarStations()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string[] list = new string[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.ListOfNonTaggedSimilarStations";
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-list-of-untagged-similar-station");
                dt = data.GetData(true, localFunction);
                list = new string[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = DatabaseConnect.DataRowField(row, "SimilarStationName", localFunction);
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

            return list;

        }
        /*************************************************************************/


        /*************************************************************************/
        public class Upload
        {
            public static string FolderName()
            {
                string path = Globals.TemporaryProcessingPath();
                path += "Custom-Consolidated\\";

                return path;
            }
            public static string UploadSimilarStationList()
            {
                int iUploadedCnt = 0;
                string fullFilenamePath = "";
                string fileName = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string path = FolderName();
                Functions.DirectoryCreate(path);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        fileName = Path.GetFileName(hpf.FileName);
                        fullFilenamePath = path + fileName;

                        Functions.FileRemove(fullFilenamePath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullFilenamePath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullFilenamePath);
                            iUploadedCnt = iUploadedCnt + 1;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (iUploadedCnt > 0)
                {
                    UploadCustomConsolidatedSheet(fileName);
                    return CMM.JSON.jsonWrite(true, fileName);
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");

                }
            }
            public static string UploadCustomConsolidatedSheet(string fileName = "")
            {

                //first thing we want to to do is to remove the current data from the StationSimilar Table
                #region
                SimilarStation.RemoveAllSimilarStationRecords();
                #endregion

                //get the full fodler path
                #region
                string path = FolderName();
                string fullFileName = path += fileName;
                #endregion

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                #region
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFileName);
                cmmExcel.SetCurrentWorksheet(0);
                #endregion

                //loop through each row, start at row index 1 (row index 0 =  header row)
                int totalRecords = 0;
                for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                {
                    totalRecords++;
                    string stationName = cmmExcel.GetCellData(rowIndex, 0);
                    string similarStationName = cmmExcel.GetCellData(rowIndex, 1);

                    //add the stations
                    if (!string.IsNullOrEmpty(stationName))
                    {
                        SimilarStation.Add(stationName, similarStationName);
                    }
                    else
                    {
                        break;
                    }
                }

                //after all is run....then tag all the stations with ID
                #region
                SimilarStation.TagRecordsWithStationID();
                #endregion


                //now update the gloabl setting
                GlobalSettings.Update(268, "GlobalSettingValue", "getdate()");

                //we are done
                return JSON.jsonWrite(true, totalRecords + " Record(s) were updated");

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public class StationBreakout
        {

            #region
            /*************************************************************************/
            public const int MasterTableID = 396;
            /*************************************************************************/

            /*************************************************************************/
            public int StationCustomConsolidatedBreakoutID = 0;
            public int StationID = 0;
            public int BreakoutID = 0;
            /*************************************************************************/
            #endregion

            #region
            /*************************************************************************/
            public StationBreakout()
            {

            }
            public StationBreakout(int stationCustomConsolidatedBreakoutID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "CustomConsolidated.StationBreakouts(int)";

                try
                {

                    data.StoredProcedure = "CustomConsolidated_Process";
                    data.AddParam("@Type", "custom-consolidated-station-breakout-information");
                    data.AddParam("@stationCustomConsolidatedBreakoutID", stationCustomConsolidatedBreakoutID);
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
                string localFunction = "CustomConsolidated.StationBreakouts.LoadRecord(" + function + ")";
                try
                {
                    this.StationCustomConsolidatedBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationCustomConsolidatedBreakoutID", function));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(StationBreakout.MasterTableID, fieldName, this.StationCustomConsolidatedBreakoutID, fieldValue, trackChanges);
            }
            public static string Update(int stationCustomConsolidatedBreakoutID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                StationBreakout stationBreakout = new StationBreakout(stationCustomConsolidatedBreakoutID);
                stationBreakout.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            public static void Add(int stationID, int breakoutID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "CustomConsolidated_Process";
                    data.AddParam("@Type", "custom-consolidated-station-breakout-add");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@BreakoutID", breakoutID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute();
                }
                catch 
                {
                    return;
                }
                finally
                {
                    data.Dispose();
                }


                return;
            }
            public static void Remove(int stationCustomConsolidatedBreakoutID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "CustomConsolidated_Process";
                    data.AddParam("@Type", "custom-consolidated-station-breakout-remove");
                    data.AddParam("@StationCustomConsolidatedBreakoutID", stationCustomConsolidatedBreakoutID);
                    data.Execute(true);
                }
                catch 
                {
                    return;
                }
                finally
                {
                    data.Dispose();
                }

                return;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static StationBreakout[] ListByStation(int stationID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationBreakout[] theList = null;
                int counter = 0;
                string localFunction = "CustomConsolidated.StationBreakout.ListByStation";

                try
                {

                    data.StoredProcedure = "CustomConsolidated_Process";
                    data.AddParam("@Type", "custom-consolidated-station-breakout-list-by-station");
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    theList = new StationBreakout[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new StationBreakout();
                        theList[counter].LoadRecord(row, localFunction);
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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
            /*************************************************************************/

            #endregion

        }//StationBreakouts
         /*************************************************************************/
         /*************************************************************************/
    }
}
