using System;

namespace CMM
{
    public class ConsolidatedOMT
    {
        #region
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 129;
        /*************************************************************************/

        /*************************************************************************/
        /*                                THE PROCESS                            */
        /*************************************************************************/      
 
        public static void Process(string processingFolder = "")
        {            
            //variables to track the progress of the list of records
            #region
            int processedCount = 0;
            int fileCounter = 0;
            #endregion

            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(ConsolidatedOMT.CriticalMassMediaApplicationID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();
            #endregion

            //let's get a list of all the stations to process and then process each one
            #region
            CMM.Station[] stationList = CMM.ConsolidatedProcessing.ListOfStationsToProcess(Globals.CONSOLIDATED_OMT);
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                //get a reference to the station we are working on
                CMM.Station cmmStation = new Station(stationList[stationCounter].StationID);

                //make sure we want to run it
                if (cmmStation.CustomConsolidatedOMTRunNow)
                {
                    fileCounter++;
                    cmmProcessingApp.CurrentProcessingMessage = "Processing File: " + fileCounter + " of " + stationList.Length + " (" + cmmStation.StationName + ")";
                    cmmProcessingApp.UpdateProcessingLog();

                    //process the record and run the music lab and return the value
                    //if successful, log it
                    int numberOfDataLines = 0;
                   ConsolidatedOMT.ProcessStation(cmmStation.StationID, cmmStation.CustomConsoldiatedOMTReportDate, processingFolder, ref numberOfDataLines);
                    
                    processedCount++;
                }

                //Mark the Log, so we know it's still running
                GlobalSettings globalSettings = new GlobalSettings(229);
                globalSettings.Update("GlobalSettingValue", "getdate()", false);
            }
            #endregion

            //finish the application
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed: Processed " + processedCount + " record(s)";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion          
        }
        public static void ProcessStation(int stationID, string mondayDate, string processingFolder, ref int numberOfLines)
        {
            
            //this function will be the process taht runs a particular station
            //it will pass in the StationID and not the station class so that we can reload and make sure
            //that the process isn't running for that station
            CMM.Station cmmStation = new Station(stationID);

            //get the format for the station so we can access some of the Custom Consolidated Values
            CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);

            //get the year of the project
            int projectYear = Functions.GetYear(mondayDate);

            //set the value so we don't try and run it again
            cmmStation.Update("CustomConsolidatedOMTRunNow", 0);
            cmmStation.Update("CustomConsolidatedOMTStatus", ReportStatus.REPORT_STATUS_BEING_CREATED);

            //get a list of all the similar stations for this station
            CMM.Station[] similarStationList = SimilarStation.ListByStation(cmmStation.StationID);

            //setup the testData List for each station
            CMM.Project[] projectList = new CMM.Project[similarStationList.Length];
            for (int stationCounter = 0; stationCounter < similarStationList.Length; stationCounter++)
            {
                //get access to similar station
                CMM.Station similarStation = similarStationList[stationCounter];

                //initialize by getting the most recent test by date                
                projectList[stationCounter] = CMM.Test.GetLastOMTProject(similarStation.StationID);
                CMM.Project stationProject = projectList[stationCounter];

                //initialize filter record, and then we will validate that it's a good records
                stationProject.FilterRecord = false;

                //if we have a project ID and a test datelet's load the test data
                if ((stationProject.ProjectID > 0) && (!string.IsNullOrEmpty(stationProject.TestDate)))
                {

                    //let's check the test date is valid
                    //first get the monday of the project date
                    string projectDate = Functions.cmm_mondaysDate(stationProject.TestDate);

                    //get the number of weeks between dates
                    int weekDifference = Functions.cmm_dateDiff(mondayDate, projectDate, "w");

                    //if the validation is okey and the test isn't too old
                    if ((weekDifference <= cmmFormat.ConsolidatedOMTWithinNumWeeks) || (cmmFormat.ConsolidatedOMTWithinNumWeeks == 0))
                    {
                        //set the filter to true
                        stationProject.FilterRecord = true;
                        //load teh test data
                        stationProject.TestData = new CMM.Test.TestData(stationProject.ProjectID);

                        Test.TestData stationTestData = stationProject.TestData;

                        //if for some reasoan we don't have songs, we don't have good data
                        if (stationTestData.testSongs.Length == 0)
                        {
                            stationProject.FilterRecord = false;
                        }
                    }
                }

                //if it's stealth  it doesn't get included - DJR 7.4.22
                if (stationProject.IsStealthProject)
                {
                    stationProject.FilterRecord = false;
                }

                //if it's marked not for release
                if (!stationProject.ReleaseData)
                {
                    stationProject.FilterRecord = false;
                }
            }

            //now that we have loaded all the test data and berifird the test data is valid,
            //filter out the projects that are valid
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            string projectProcessingLog = "<br>";

            //let's find the sales order for this station and this year and make sure we have a project
            #region
            CMM.SalesOrder salesOrder = SalesOrder.FindSalesOrder(stationID, projectYear, Globals.CONSOLIDATED_OMT );

            //check if the sales order exists, and if it doesn't, then create it
            if (salesOrder.SalesOrderID == 0)
            {
                //create new sales order
                string salesOrderName = cmmStation.StationName + " " + projectYear + " Consolidated OMT";
                salesOrder.Add(cmmStation.MarketID, cmmStation.StationID, Globals.CONSOLIDATED_OMT, projectYear, salesOrderName);
            }

            //we should have a sales order now for sure
            CMM.Project consolidatedProject = new Project();
            if (salesOrder.SalesOrderID > 0)
            {
                //let's try and see if that project already exists (could be reprocessing)
                consolidatedProject = Project.FindCustomConsolidatedProject(salesOrder.SalesOrderID, mondayDate);

                //if we don't have the project let's create one
                if (consolidatedProject.ProjectID == 0)
                {
                    //let's add the project tot he sales
                    int tempProjectID = Project.AddCalloutReport(salesOrder.SalesOrderID, mondayDate);
                    consolidatedProject = new Project(tempProjectID);
                    salesOrder.RenumberReports(); //renumber the proejcts to keep things cllean
                }
            }

            //if we stilldon't have a project id, then abovrt
            if (consolidatedProject.ProjectID == 0)
            {
                return;
            }
            #endregion

            //clear out the project processing table
            CMM.ConsolidatedProcessing.ClearOutProjectProcessingTable(consolidatedProject.ProjectID);

            //reset the test information just in case it's a reprocess                  
            consolidatedProject.ResetTestInformation();

            //create the project name and test date
            consolidatedProject.Description = cmmStation.StationName + " Consolidated OMT " + Functions.cmm_date(mondayDate);
            consolidatedProject.Update("Description", consolidatedProject.Description);
            consolidatedProject.TestDate = Functions.cmm_date(mondayDate);
            consolidatedProject.Update("TestDate", consolidatedProject.TestDate);
            consolidatedProject.Update("CustomConsolidatedProjectsUsed", projectProcessingLog);


            //loop through each similar station and find and add the valid Projects
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];
                CMM.ConsolidatedProcessing.AddProjectToProcessingTable(consolidatedProject.ProjectID, project.ProjectID);
            }

            //Now Add the Test Songs
            CMM.ConsolidatedProcessing.AddTestSongs(consolidatedProject.ProjectID);

            //let's add the breakouts and load them
            #region

            //let's see if we have any projects
            SimilarStation.StationBreakout[] stationBreakoutList = SimilarStation.StationBreakout.ListByStation(cmmStation.StationID);
            

            //now loop through all the breakouts for that station and add them
            for (int breakoutCounter = 0; breakoutCounter < stationBreakoutList.Length; breakoutCounter++)
            {
                SimilarStation.StationBreakout stationBreakout = stationBreakoutList[breakoutCounter];
                Project.BreakoutAdd(consolidatedProject.ProjectID, stationBreakout.BreakoutID);
            }

            //load the test breakouts list
            Test.TestBreakouts[] testBreakoutList = Test.TestBreakouts.GetTestBreakouts(consolidatedProject.ProjectID);

            //and now loop through and add the scores
            for (int testBreakoutCounter = 0; testBreakoutCounter < testBreakoutList.Length; testBreakoutCounter++)
            {
                Test.TestBreakouts testBreakout = testBreakoutList[testBreakoutCounter];
                CMM.ConsolidatedProcessing.AddTestScores(consolidatedProject.ProjectID, testBreakout.BreakoutID);
            }
            #endregion

            //remove songs that don't meet the requirenment
            CMM.ConsolidatedProcessing.RemoveSongsWithOutMinimumProjects(consolidatedProject.ProjectID, cmmFormat.ConsolidatedOMTMinProjects);

            //let's check that we have songs.  If we don't then we will remove the project
            #region
            Test.TestSongs[] checkTestSongList = Test.TestSongs.GetTestSongs(consolidatedProject.ProjectID);
            if (checkTestSongList.Length == 0)
            {
                consolidatedProject.Remove();
                return;
            }
            #endregion

            //now let's do the quintiles
            //Test.TestData.UpdateQuintiles(consolidatedProject.ProjectID);

            //mark the data for release and other update options
            consolidatedProject.Update("ReleaseData", true);
            consolidatedProject.Update("ReleaseDate", "getdate()");
            consolidatedProject.Update("HookEnteredDate", "getdate()");
            consolidatedProject.Update("ReportPostedDate", "getdate()");
            cmmStation.Update("CustomConsolidatedOMTLastRunDate", "getdate()");
            cmmStation.Update("CustomConsolidatedOMTStatus", ReportStatus.REPORT_STATUS_FINISHED);

            //now let's do the quintiles
            Test.TestData.UpdateQuintiles(consolidatedProject.ProjectID);

            //clear out the project processing table
            CMM.ConsolidatedProcessing.ClearOutProjectProcessingTable(consolidatedProject.ProjectID);

            consolidatedProject.Update("MusicLabProcess", 1);
            consolidatedProject.Update("MusicLabProcessSuccess", 0);


            //process the MusicLab File
            #region
        //    musicLabFileProcessing = CMM.MusicLab.Process(consolidatedProject.ProjectID, ref numberOfLines, processingFolder);

            #endregion
            return;

        }
        /*************************************************************************/
        /*************************************************************************/
        #endregion
    }
}
