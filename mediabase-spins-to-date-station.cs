
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static CMM.Mediabase;
using static CMM.Song;

namespace CMM
{
    //dion_Delet - remove stored procedure "Spins_Process"- 5.9.25

    public class SpinsToDate
    {
        //this class is focused around the table "MediabaseStationSpinsToDate"
        //this table is a list of station and song id (dupecheck), so every song that has played on a station, should have a songID, stationID record
        //then it will have the SpinsToDAte for the life of that song for that station.
        //this is updated on a nightly basis by downloading a file from the MediabaseFTP called "CMM_StationSongHistoryWithMarket.csv"
        //it is imported into a tempoerary table "zStationSongHistoryWithMarket"
        //from there it is matched up to get Station ID, removes records from "MediabaseStationSpinsToDate" and then appends the most recent record
        //it then updates the TestSongs with the Most Recent Counts

        /*******************************************************************************************************/
        public int MediabaseSongID = 0;
        public int MediabaseStationID = 0;
        public int StationToDate_DP1 = 0;
        public int StationToDate_DP2 = 0;
        public int StationToDate_DP3 = 0;
        public int StationToDate_DP4 = 0;
        public int StationToDate_DP5 = 0;
        public int MarketSpinsToDate = 0;
        public string FirstMonitoredDate = "";

        public string LastUpdated = "";
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public SpinsToDate() { }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "SpinsToDate.LoadRecord";

            try
            {
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", function));
                this.StationToDate_DP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP1", function));
                this.StationToDate_DP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP2", function));
                this.StationToDate_DP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP3", function));
                this.StationToDate_DP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP4", function));
                this.StationToDate_DP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP5", function));
                this.MarketSpinsToDate = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDate", function));
                this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", function);
                this.FirstMonitoredDate = DatabaseConnect.DataRowField(row, "FirstMonitoredDate", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public void UpdateMediabase()
        {
            SpinsToDate[] list = new SpinsToDate[0];
            DatabaseConnect data = new DatabaseConnect();

            //if we have no spins to date data
            //then zero it out
            if (this.StationToDate_DP1 == -1)
            {

                this.StationToDate_DP1 = 0;
                this.StationToDate_DP2 = 0;
                this.StationToDate_DP3 = 0;
                this.StationToDate_DP4 = 0;
                this.StationToDate_DP5 = 0;
            }
            try
            {
                data.StoredProcedure = "MediabaseSpinsToDate_Process";
                data.AddParam("@Type", "mediabase-spins-to-date-add");
                data.AddParam("@MediabaseStationID", this.MediabaseStationID);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@LastUpdated", this.LastUpdated);
                data.AddParam("@StationToDate_DP1", this.StationToDate_DP1);
                data.AddParam("@StationToDate_DP2", this.StationToDate_DP2);
                data.AddParam("@StationToDate_DP3", this.StationToDate_DP3);
                data.AddParam("@StationToDate_DP4", this.StationToDate_DP4);
                data.AddParam("@StationToDate_DP5", this.StationToDate_DP5);
                data.AddParam("@FirstMonitoredDate", this.FirstMonitoredDate);
                data.AddParam("@MarketSpinsToDate", this.MarketSpinsToDate);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log("SpinsToDate.Update", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

        }
        public void RemoveRecord()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MediabaseSpinsToDate_Process";
                data.AddParam("@Type", "mediabase-spins-to-date-remove");
                data.AddParam("@MediabaseStationID", this.MediabaseStationID);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log("SpinsToDate.Update", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /* this will run through all the neccessary processes to make sure the SpinsToDate table is  */
        /* Updated with SpinsToDate, MarketspinsToDate, and firstMonitored */
        /*******************************************************************************************************/
        public static void RunAllProcesses()
        {
            //check to see if we aren't doing spins process
            bool spinsProcessRunning = Mediabase.FileDownload.ProcessRunning();
            if (spinsProcessRunning)
            {
                return;
            }





        }

    }

}
