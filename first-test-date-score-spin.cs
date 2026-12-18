using System;
using System.Data;

namespace CMM
{
    public class FirstTestDateScoreSpin
    {
        //****************************************************************************************************************
        public string ArtistName = "";
         public string SongTitle = "";
        public int MediabaseSongID = 0;
        public string FirstTestDate = "";
        public int ScorePOP = 0;
        public int ScorePTL = 0;
        public int TestDateStationSpinsDP1 = 0;
        public int TestDateStationSpinsDP2 = 0;
        public int TestDateStationSpinsDP3 = 0;
        public int TestDateStationSpinsDP4 = 0;
        public int TestDateStationSpinsDP5 = 0;
        public int TestDateMarketSpinsAllDay = 0;

        //calculated spins
        public int TestDateStationSpins6a7p = 0;
        public int TestDateStationSpins6aMid = 0;
        public int TestDateStationSpinsAllDay = 0;

        //****************************************************************************************************************

        //****************************************************************************************************************
        public FirstTestDateScoreSpin() { }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "FirstTestDateScoreSpin.LoadRecord(" + function + ")";

            try
            {
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.FirstTestDate = DatabaseConnect.DataRowField(row, "FirstTestDate", function);

                this.ScorePOP = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScorePOP", function));
                this.ScorePTL = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScorePTL", function));

                this.TestDateStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP1", function));
                this.TestDateStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP2", function));
                this.TestDateStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP3", function));
                this.TestDateStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP4", function));
                this.TestDateStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP5", function));
                this.TestDateMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateMarketSpinsAllDay", function));

                //calculate
                this.TestDateStationSpins6a7p = Mediabase.ComputeSpins6a7p(this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);
                this.TestDateStationSpins6aMid = Mediabase.ComputeSpins6aMid (this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);
                this.TestDateStationSpinsAllDay = Mediabase.ComputeSpinsAll(this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static FirstTestDateScoreSpin[] GetReport(int stationID, string startDate)
        {
            FirstTestDateScoreSpin[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "FirstTestDateScoreSpin.GetReport()";

            try
            {

                data.StoredProcedure = "Report_FirstTestDateScoreSpinReport";
                data.AddParam("@Type", "first-test-date-score-spin-report");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new FirstTestDateScoreSpin[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new FirstTestDateScoreSpin();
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
        //****************************************************************************************************************

    }
}
