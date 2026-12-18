using System;
using System.Data;

namespace CMM
{
    public class MediabaseChartRank
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 195;
        /*************************************************************************/

        /**************************************************************************/
        public const int MasterTableID = 408;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int MediabaseChartRankID = 0;
        public int MediabaseFormatID = 0;
        public int MediabaseSongID = 0;
         public string GRC = "";
        public int LastWeekRank = 0;
        public int ThisWeekRank = 0;
        public int PeakRank = 0;
        public int WeeksOnChart = 0;
        public string WeekEnding = "";
        /**************************************************************************/
        #endregion

        #region
        /**************************************************************************/
        public MediabaseChartRank()
        {

        }
        public MediabaseChartRank(int mediabaseChartRankID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediabaseChartRank()";
            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-information");
                data.AddParam("@MediabaseChartRankID", mediabaseChartRankID);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediabaseChartRank.LoadRecord(" + function + ")";
            try
            {
                this.MediabaseChartRankID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseChartRankID"));
                this.GRC = DatabaseConnect.DataRowField(row, "crg");
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID"));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                this.LastWeekRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LastWeekRank"));
                this.ThisWeekRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ThisWeekRank"));
                this.PeakRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PeakRank"));
                this.WeeksOnChart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeeksOnChart"));
                this.WeekEnding = DatabaseConnect.DataRowField(row, "WeekEnding");
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /**************************************************************************/

        /**************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MediabaseChartRank.MasterTableID, fieldName, this.MediabaseChartRankID, fieldValue, trackChanges);
        }
        public static string Update(int mediabaseChartRankID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediabaseChartRank mediabaseChartRank = new MediabaseChartRank(mediabaseChartRankID);
            mediabaseChartRank.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-add");
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@ThisWeekRank", this.ThisWeekRank);
                data.AddParam("@LastWeekRank", this.LastWeekRank);
                data.AddParam("@PeakRank", this.PeakRank);
                data.AddParam("@WeeksOnChart", this.WeeksOnChart);
                data.AddParam("@GRC", this.GRC);
                data.AddParam("@WeekEnding", this.WeekEnding);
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
        public static void Remove(int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-remove-format-records");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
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
        /**************************************************************************/

        /**************************************************************************/
        public static MediabaseChartRank[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MediabaseChartRank[] theList = null;
            int counter = 0;
            string localFunction = "MediabaseChartRank.List()";

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-list");
                dt = data.GetData(true, localFunction);
                theList = new MediabaseChartRank[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MediabaseChartRank();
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
                dt.Dispose();
                data.Dispose();
            }
            return theList;
        }       
        public static Mediabase.MediabaseFormat[] GetListOfMediabaseFormatToProcess()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Mediabase.MediabaseFormat[] theList = null;
            int counter = 0;
            string localFunction = "MediabaseChartRank.GetListOfMediabaseFormatToProcess()";

            try
            {
                data.StoredProcedure = "MediabaseChartRank_Process";
                data.AddParam("@Type", "mediabase-chart-rank-list-of-formats-to-process");
                dt = data.GetData(true, localFunction);
                theList = new Mediabase.MediabaseFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Mediabase.MediabaseFormat();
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
                dt.Dispose();
                data.Dispose();
            }
            return theList;
        }
        public static MediabaseChartRank FindRecord(MediabaseChartRank[] chartRankList, int mediabaseFormatID, int mediabaseSongID)
        {
            //initialize
            CMM.MediabaseChartRank findRecord = new MediabaseChartRank();

            //let's filter out the mediabase format list
            MediabaseChartRank[] filteredList = Array.FindAll(chartRankList, x => x.MediabaseFormatID == mediabaseFormatID);

            //let's now filter out the song
            filteredList = Array.FindAll(filteredList, x => x.MediabaseSongID == mediabaseSongID);

            //if we have records then return the first one
            if (filteredList.Length > 0)
            {
                findRecord = filteredList[0];
            }
           

            return findRecord;

        }
        /**************************************************************************/

        /**************************************************************************/
        public static void ProcessWeeklyCharts(string weekEnding = "")
        {
            int totalRecords = 0;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediabaseChartRank.CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();
            string emailMessage = "";

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();

            if (string.IsNullOrEmpty(weekEnding))
            {
                weekEnding = Functions.cmm_mondaysDate(Functions.Today());
                weekEnding = Functions.DateAdd(weekEnding, "day", -2);

            }
            CMM.MediabaseWebService.GetPublishedChartFotDate[] chartRankList = null;

            //get list of formats
            Mediabase.MediabaseFormat[] mediabaseFormatList = GetListOfMediabaseFormatToProcess();

            //loop through each format
            for (int counter = 0; counter < mediabaseFormatList.Length; counter++)
            {

                Mediabase.MediabaseFormat mediabaseFormat = mediabaseFormatList[counter];

                emailMessage += "<strong>" + mediabaseFormat.MediabaseFormatName + "</strong><br>";

                //do the G
                chartRankList = CMM.MediabaseWebService.GetPublishedChartFotDate.Get(mediabaseFormat.MediabaseFormatID, "G", weekEnding);
                ProcessWeeklyChartsAddRecords(mediabaseFormat.MediabaseFormatID, "G", chartRankList);
                totalRecords += chartRankList.Length;
                emailMessage += "<strong>G: </strong>" + chartRankList.Length + "; ";

                //do the R
                chartRankList = CMM.MediabaseWebService.GetPublishedChartFotDate.Get(mediabaseFormat.MediabaseFormatID, "R", weekEnding);
                ProcessWeeklyChartsAddRecords(mediabaseFormat.MediabaseFormatID, "R", chartRankList);
                totalRecords += chartRankList.Length;
                emailMessage += "<strong>R: </strong>" + chartRankList.Length + "; ";

                //do the C
                chartRankList = CMM.MediabaseWebService.GetPublishedChartFotDate.Get(mediabaseFormat.MediabaseFormatID, "C", weekEnding);
                ProcessWeeklyChartsAddRecords(mediabaseFormat.MediabaseFormatID, "C", chartRankList);
                totalRecords += chartRankList.Length;
                emailMessage += "<strong>C: </strong>" + chartRankList.Length + "<br>";

                //update that this format has ran
                mediabaseFormat.Update("ProcessRankLastDate", weekEnding);

            }

            /********************************************************/
            /* close the processing log */
            /********************************************************/
            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed - Processed " + totalRecords + " report(s) to run";
            cmmApp.UpdateProcessingLog(true, true);

            /********************************************************/
            /* Send Email */
            /********************************************************/
            CMM.Email email = new Email(Email.INTRANET, 210);
            email.EmailRequestID = 180;
            email.Message = Functions.cmm_replace(email.Message, "[INFORMATION]", emailMessage);
            email.Send();

        }
        public static void ProcessWeeklyChartsAddRecords(int mediabaseFormatID, string grc, CMM.MediabaseWebService.GetPublishedChartFotDate[] chartRankList)
        {

            for (int counter = 0; counter < chartRankList.Length; counter++)
            {
                CMM.MediabaseWebService.GetPublishedChartFotDate chartRank = chartRankList[counter];

                MediabaseChartRank mediabaseChartRank = new MediabaseChartRank();

                mediabaseChartRank.MediabaseFormatID = mediabaseFormatID;
                mediabaseChartRank.MediabaseSongID = chartRank.MediabaseSongID;
                mediabaseChartRank.GRC = grc;
                mediabaseChartRank.LastWeekRank = chartRank.LastWeekRank;
                mediabaseChartRank.ThisWeekRank = chartRank.ThisWeekRank;
                mediabaseChartRank.WeeksOnChart = chartRank.WeeksOnChart;
                mediabaseChartRank.WeekEnding = chartRank.WeekEnding;

                //only do this if there is data to store
                if ((chartRank.LastWeekRank > 0) || (chartRank.ThisWeekRank > 0))
                {
                    mediabaseChartRank.Add();
                }


            }
        }
        /**************************************************************************/

        #endregion

        /**************************************************************************/
        /**************************************************************************/
        public class PeakWeekResults
        {
            public string RecentPeakDate = "";
            public string CRG = "";
            public int RecentPeakValue = 0;
            public int MediabaseSongID = 0;

            public PeakWeekResults() { }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "MediabaseChartRank.LoadRecord(" + function + ")";
                try
                {
                    this.RecentPeakDate = DatabaseConnect.DataRowField(row, "RecentPeakDate");
                    this.CRG = DatabaseConnect.DataRowField(row, "GRC");
                    this.RecentPeakValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecentPeakValue"));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static PeakWeekResults[] ListByMediabaseFormat(int mediabaseFormatID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                PeakWeekResults[] theList = null;
                int counter = 0;
                string localFunction = "MediabaseChartRank.PeakWeekResults.ListByMediabaseFormat()";
                try
                {
                    data.StoredProcedure = "MediabaseChartRank_Process";
                    data.AddParam("@Type", "mediabase-chart-rank-peak-week-list-by-format");
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                    dt = data.GetData(true, localFunction);
                    theList = new PeakWeekResults[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new PeakWeekResults();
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
                    dt.Dispose();
                    data.Dispose();
                }
                return theList;
            }
            public static PeakWeekResults Find(PeakWeekResults[] peakList, int mediabaseSongID, string crgValue)
            {
                PeakWeekResults peakWeekResult = new PeakWeekResults();


                //filter out only the MBSID records
                PeakWeekResults[] filteredList = Array.FindAll(peakList, x => x.MediabaseSongID == mediabaseSongID);

                for (int counter = 0; counter < filteredList.Length; counter++)
                {
                    PeakWeekResults checkResult = filteredList[counter];

                    //if we don't have CRG then give the most recent record
                    if (crgValue == "")
                    {
                        return checkResult;
                    }

                    //otherwise try and find the value
                    if (checkResult.CRG == crgValue)
                    {
                        return checkResult;
                    }
                }

                return peakWeekResult;
            }
        }
    }
}
