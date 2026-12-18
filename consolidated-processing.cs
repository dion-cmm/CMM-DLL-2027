using System;
using System.Data;

namespace CMM
{
    public class ConsolidatedProcessing
    {
        #region                        
        /*************************************************************************/
        public static void TagRecordsToProcess(int projectTypeID, string reportDate, int stationID = 0)
        {
            if (string.IsNullOrEmpty(reportDate))
            {
                string todaysDate = Functions.Today();
                reportDate = Functions.cmm_mondaysDate(todaysDate);
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ConsolidatedProcessing_Process";
                data.AddParam("@Type", "consolidated-processing-tag-stations-to-run-consolidated");
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@ReportDate", reportDate);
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
        public static CMM.Station[] ListOfStationsToProcess(int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] list = new CMM.Station[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.ListOfStationsToProcess";
            try
            {
                data.StoredProcedure = "ConsolidatedProcessing_Process";
                data.AddParam("@Type", "consolidated-processing-list-of-stations-to-process");
                data.AddParam("@ProjectTypeID", projectTypeID);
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
        public static CMM.Station[] ListOfAvailableStations(int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] list = new CMM.Station[0];
            int counter = 0;
            string localFunction = "CustomConsolidated.ListOfAvailableStations";
            try
            {
                data.StoredProcedure = "ConsolidatedProcessing_Process";
                data.AddParam("@Type", "consolidated-processing-list-of-stations");
                data.AddParam("@ProjectTypeID", projectTypeID);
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
        /*************************************************************************/

        /*************************************************************************/
        public static void ClearOutProjectProcessingTable(int consolidatedProjectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-clearout-project-table");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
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

        public static void MonthlyCleanUp()
        {
            int numMonths = Functions.cmm_cint(CMM.GlobalSettings.GetValue(267)); //num months to keep
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ConsolidatedProcessing_Process";
                data.AddParam("@Type", "consolidated-processing-archive-old-data");
                data.AddParam("@NumMonthsArchive", numMonths);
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
        public static void AddProjectToProcessingTable(int consolidatedProjectID, int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-add-project-to-table");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
                data.AddParam("@projectID", projectID);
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
        public static void AddTestSongs(int consolidatedProjectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-add-testsongs-to-table");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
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
        public static void AddTestScores(int consolidatedProjectID, int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-add-scores-to-table");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
                data.AddParam("@BreakoutID", breakoutID);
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
        public static void RemoveSongsWithOutMinimumStations(int consolidatedProjectID, int minStations)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-remove-songs-without-minumum-stations");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
                data.AddParam("@MinStations", minStations);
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
        public static void RemoveSongsWithOutMinimumProjects(int consolidatedProjectID, int minProjects)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "CustomConsolidated_Process";
                data.AddParam("@Type", "custom-consolidated-remove-songs-without-minumum-projects");
                data.AddParam("@ConsolidatedProjectID", consolidatedProjectID);
                data.AddParam("@MinProjects", minProjects);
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
        /*************************************************************************/


        #endregion
    }
}
