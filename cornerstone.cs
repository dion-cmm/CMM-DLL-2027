using System;
using System.Data;

namespace CMM
{
    public class cornerstone
    {
        public cornerstone() { }

        public static string Process(int projectID)
        {

            try
            {

                CMM.Project project = new Project(projectID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Market market = new CMM.Market(station.MarketID);
                CMM.Format format = new CMM.Format(station.FormatID);
                string fileName = "";
                string testDate = "";
                Test.TestData testData = new Test.TestData(projectID);

                //helpful names
                Test.TestSongs[] testSongList = testData.testSongs;
                Test.TestScores[] testScoreList = testData.testScores;
                Test.TestBreakouts[] testBreakoutList = testData.testBreakouts;

                string projectType = "";

                //make sure we have the proper page
                string cornerstonePathFullPath = WorkFlow.CreatePath(project, "Cornerstone");

                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.CALLOUT:
                        DateTime rDate = Functions.cmm_dateNonNullable(project.TestDate);

                        testDate = Functions.cmm_date(project.ReportDueDate);
                        testDate = rDate.Month + "/" + rDate.Day + "/" + rDate.Year;
                        if (string.IsNullOrEmpty(testDate))
                        {
                            testDate = Functions.Today();
                        }

                        projectType = "Callout";
                        break;
                    default:
                        DateTime rDate2 = Functions.cmm_dateNonNullable(salesOrder.OutOfFieldDate);
                        testDate = rDate2.Month + "/" + rDate2.Day + "/" + rDate2.Year;
                        // reportDueDate = Functions.Today();
                        projectType = "Omt";
                        break;

                }

                int month = Functions.GetMonthNumber(testDate);
                int day = Functions.GetDayOfMonth(testDate);
                int year = Functions.GetYear(testDate);
                fileName += station.GetCalls() + "_" + Functions.LowerCase(Functions.cmm_left(projectType, 1)) + "_" + Functions.cmm_leadingZeros(month, 2) + Functions.cmm_leadingZeros(day, 2) + Functions.cmm_right(year, 2) + ".csv";

                CMM.CMM_CSVFile csvFile = new CMM_CSVFile();
                csvFile.Initialize(fileName, cornerstonePathFullPath);
                cornerstonePathFullPath += fileName;

                csvFile.Append("ProjectType");
                csvFile.Append("TestID");
                csvFile.Append("TestDate");
                csvFile.Append("Description");
                csvFile.Append("TotalRespondents");
                csvFile.Append("CMMSongID");
                csvFile.Append("MediabaseSongID");
                csvFile.Append("SongTitle");
                csvFile.Append("ArtistName");
                csvFile.Append("BreakoutID");
                csvFile.Append("BreakoutName");
                csvFile.Append("Num Respondents");
                csvFile.Append("UNF");
                csvFile.Append("NEG");
                csvFile.Append("DDL");
                csvFile.Append("NOP");
                csvFile.Append("LIK");
                csvFile.Append("FAV");
                csvFile.Append("POP");
                csvFile.Append("PTL");
                csvFile.Append("2POP", true, "");


                for (int counter = 0; counter < testSongList.Length; counter++)
                {
                    #region
                    CMM.Test.TestSongs testSong = testSongList[counter];
                    Song song = testData.FindSong(testSong.CMMSongID);
                    Artist artist = testData.FindArtist(song.ArtistID);

                    for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                    {
                        Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                        Breakout breakout = testData.FindBreakout(testBreakout.BreakoutID);
                        if (testBreakout.Actual > 10)
                        {
                            Test.TestScores[] testSongScores = testData.GetScoresByBreakoutTestSongID(testBreakout.BreakoutID, testSong.TestSongID);

                            csvFile.Append(projectType);
                            csvFile.Append(projectID);
                            csvFile.Append(testDate);
                            csvFile.Append(project.Description);
                            csvFile.Append(project.NumRespondents);
                            csvFile.Append(song.CMMSongID);
                            csvFile.Append(song.MediabaseSongID);
                            csvFile.Append(song.SongTitle);
                            csvFile.Append(artist.ArtistName);
                            csvFile.Append(breakout.BreakoutID);
                            csvFile.Append(breakout.BreakoutName);
                            csvFile.Append(testBreakout.Actual);
                            for (int scoreCounter = 0; scoreCounter < testSongScores.Length; scoreCounter++)
                            {
                                Test.TestScores score = testSongScores[scoreCounter];
                                csvFile.Append(Functions.cmm_round(score.UNF));
                                csvFile.Append(Functions.cmm_round(score.NEG));
                                csvFile.Append(Functions.cmm_round(score.DDL));
                                csvFile.Append(Functions.cmm_round(score.NOP));
                                csvFile.Append(Functions.cmm_round(score.LIK));
                                csvFile.Append(Functions.cmm_round(score.FAV));
                                csvFile.Append(Functions.cmm_round(score.POP));
                                csvFile.Append(Functions.cmm_round(score.PTL));
                                csvFile.Append(Functions.cmm_round(score.POP2), true, "");
                            } //score counter

                        }//actual > 10
                    }//breaoutCounter
                    #endregion
                }//counter (song)


                //temporary for batch processing
                string cinOutCornerstoneFullPath = Globals.SurveyDataDownloadPath() + "\\CornerStone\\" + csvFile.FileName;
                Functions.FileCopy(csvFile.FullPath, cinOutCornerstoneFullPath);

                return CMM.JSON.jsonWrite(true, "File has been saved to: " + csvFile.FullPath);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: Error: " + ex.Message);
            }

        }


        public static DataTable MediabaseGRCList()
        {
            /*************************************************************************/
             int CriticalMassMediaAppID = 137;
            /*************************************************************************/

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "CMM.Cornerstone.MediabaseGRCList";


            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return dt;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();
            #endregion


            try
            {

                data.StoredProcedure = "Cornerstone_Process";
                data.AddParam("@Type", "format-grc-list");
                dt = data.GetData(true, localFunction);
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

            dt.TableName = "Mediabase GRC";

            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed";
            cmmApp.UpdateProcessingLog(true, true);


            return dt;
        }

        public static DataTable SpinsToDate()
        {
            /*************************************************************************/
            int CriticalMassMediaAppID = 137;
            /*************************************************************************/

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "CMM.Cornerstone.SpinsToDate";


            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return dt;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();
            #endregion


            try
            {

                data.StoredProcedure = "Cornerstone_Process";
                data.AddParam("@Type", "station-song-spins-to-date");
                dt = data.GetData(true, localFunction);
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

            dt.TableName = "SpinsToDate";

            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed";
            cmmApp.UpdateProcessingLog(true, true);


            return dt;
        }
    }
}
