using System;
using System.Linq;
using System.Data;
using System.IO;
using Newtonsoft;
using Json.Net;
using static CMM.Reports;

namespace CMM
{
    [Serializable()]
    public class ExposureReportWeb
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 9;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int PersonnelID = 0;
        public string TimeStamp = "";

        public int StationID = 0;
        public int ProjectID = 0;

        public string CalloutDate = "";
        public string TAADate = "";

        public NPG.Song[] CompleteSongList = null;
        public GRCCounts grcTitleCounts = new GRCCounts();
        public GRCCounts grcSpinCounts = new GRCCounts();
        public SpinBuckets[] TAASpinBucket = null;
        public SpinBuckets[] ScoreSpinBucket = null;
        public ScoreFilterType[] ScoreFilterTypeList = null;

        public int BreakoutID = 0;
        public int BreakoutScaleNameID = 0;
        public int BreakoutScaleID = 0;
        public int ExposureReportBucketSetupID = 0;
        public int FormatID = 0;

        //for OMT
        public int LastOMTProjectID = 0;

        //Format Summary
        //TAA Quintuiles
        public string TAAImplementationStartDate = "";
        public string TAAImplementationEndDate = "";

        public int CalloutPercentageQ1 = 0;
        public int CalloutPercentageQ2 = 0;
        public int CalloutPercentageQ3 = 0;
        public int CalloutPercentageQ4 = 0;
        public int CalloutPercentageQ5 = 0;
        public int CalloutPercentageQ0 = 0;
        public int CalloutPercentageQ1and2 = 0;
        public int CalloutPercentageQ1and2and3 = 0;

        public int TAAPercentageQ1 = 0;
        public int TAAPercentageQ2 = 0;
        public int TAAPercentageQ3 = 0;
        public int TAAPercentageQ4 = 0;
        public int TAAPercentageQ5 = 0;
        public int TAAPercentageQ0 = 0;
        public int TAAPercentageQ1and2 = 0;
        public int TAAPercentageQ1and2and3 = 0;

        public bool HasCallout = false;
        public bool HasOMT = false;
        public bool OMTOlderThanYear = false;
        //   public bool SameImplementationDates = false;

        public Project[] CalloutProjectList = new Project[0];
        public Project[] OMTProjectList = new Project[0];
        public string ReportDate = "";

        //
        public int TotalSpinsForAllSongs = 0;
        public int TotalSpinsForSelectedGroup = 0;

        public int TotalTAASpinsForAllSongs = 0;
        public int TotalTAASpinsForSelectedGroup = 0;

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public ExposureReportWeb()
        {

        }
        /*************************************************************************/

        /*************************************************************************/
        /*                          SETUP OPTIONS  */
        /*************************************************************************/
        public static Project[] GetProjectList(int stationID, string reportDate = "")
        {
            CMM.Station cmmStation = new CMM.Station(stationID);
            Project[] projectList = CMM.Project.CalloutProjectListByStation(stationID);

            //only show the ones where we want to release the data
            projectList = Array.FindAll(projectList, x => x.ReleaseData);

            string todaysDate = Functions.Today();

            #region
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                Project project = projectList[counter];
                project.FilterRecord = false;

                if (!string.IsNullOrEmpty(project.TestDate))
                {
                    string firstSpinDate = GetSpinStartDate(cmmStation, project.TestDate);
                    string lastSpinDate = Functions.DateAdd(firstSpinDate, "d", 6);

                    int dateDiff = Functions.cmm_dateDiff(todaysDate, lastSpinDate, "d");

                    if (dateDiff >= 0)
                    {
                        project.FilterRecord = true;
                    }


                    //if we have a date that we want to filter
                    if (!string.IsNullOrEmpty(reportDate))
                    {
                        dateDiff = Functions.cmm_dateDiff(CMM.Functions.cmm_date(project.TestDate), reportDate, "d");


                        if ((dateDiff > 0) && (project.FilterRecord))
                        {
                            project.FilterRecord = false;
                        }

                    }
                }

            }

            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);
            #endregion


            if (projectList.Length >= 1)
            {
                //check to see if the most recent Callout Date is within 30 days
                CMM.Project project = projectList[0];
                int dateDiff = Functions.cmm_dateDiff(CMM.Functions.Today(), project.TestDate, "d");
                if (dateDiff <= 30)
                {
                    project.DefaultRecord = true;
                }


            }

            return projectList;
        }
        public static Project[] GetOMTProjectList(int stationID, string reportDate = "")
        {
            CMM.Station cmmStation = new CMM.Station(stationID);
            Project[] projectList = CMM.Project.CalloutProjectListByStationByProjectType(stationID, Globals.OMT);

            //only show the ones where we want to release the data
            projectList = Array.FindAll(projectList, x => x.ReleaseData);

            string todaysDate = Functions.Today();

            #region
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                Project project = projectList[counter];
                project.FilterRecord = false;

                if (!string.IsNullOrEmpty(project.TestDate))
                {
                    string firstSpinDate = GetSpinStartDate(cmmStation, project.TestDate);
                    string lastSpinDate = Functions.DateAdd(firstSpinDate, "d", 6);

                    int dateDiff = Functions.cmm_dateDiff(todaysDate, lastSpinDate, "d");

                    if (dateDiff >= 0)
                    {
                        project.FilterRecord = true;
                    }


                    //if we have a date that we want to filter
                    if (!string.IsNullOrEmpty(reportDate))
                    {
                        dateDiff = Functions.cmm_dateDiff(CMM.Functions.cmm_date(project.TestDate), reportDate, "d");


                        if ((dateDiff > 0) && (project.FilterRecord))
                        {
                            project.FilterRecord = false;
                        }

                    }
                }

            }

            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);
            #endregion


            if (projectList.Length >= 1)
            {
                //check to see if the most recent Callout Date is within 30 days
                CMM.Project project = projectList[0];
                int dateDiff = Functions.cmm_dateDiff(CMM.Functions.Today(), project.TestDate, "d");
                if (dateDiff <= 30)
                {
                    project.DefaultRecord = true;
                }


            }

            return projectList;
        }

        public static Breakout[] BreakoutList(CMM.Project calloutProject, CMM.Project omtProject)
        {
            Breakout[] breakoutList = BreakoutList(calloutProject.ProjectID, omtProject.ProjectID);
            return breakoutList;
        }

        public static Breakout[] BreakoutList(int calloutProjectID, int omtProjectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "ExposureReport_Process";
                data.AddParam("@Type", "exposure-report-format-summary-breakout-list");
                data.AddParam("@CalloutProjectID", calloutProjectID);
                data.AddParam("@OMTProjectID", omtProjectID);
                dt = data.GetData(true, "Breakout.Search");
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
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

            return breakoutList;
        }
        public static CMM.TAAScore.TAAScoreDate[] GetTAADateList(int stationID)
        {
            CMM.Station cmmStation = new CMM.Station(stationID);
            CMM.TAAScore.TAAScoreDate[] taaScoreDateList = CMM.TAAScore.TAAScoreDate.List(stationID);

            for (int counter = 0; counter < taaScoreDateList.Length; counter++)
            {
                CMM.TAAScore.TAAScoreDate taaScoreDate = taaScoreDateList[counter];
                taaScoreDate.ValidRecord = false;

                string checkDate = CMM.Functions.cmm_date(taaScoreDate.ScoreDate);
                string implementationStartDate = GetImplementationStartDate(cmmStation, checkDate);
                if (IsImplmentationDateValid(implementationStartDate))
                {
                    taaScoreDate.ValidRecord = true;
                }

            }

            taaScoreDateList = Array.FindAll(taaScoreDateList, x => x.ValidRecord == true);
            return taaScoreDateList;
        }
        public static CMM.TAAScore.TAAScoreDate[] GetTAADateList(int stationID, string reportDate)
        {
            CMM.Station cmmStation = new CMM.Station(stationID);
            CMM.TAAScore.TAAScoreDate[] taaScoreDateList = CMM.TAAScore.TAAScoreDate.List(stationID);

            for (int counter = 0; counter < taaScoreDateList.Length; counter++)
            {
                CMM.TAAScore.TAAScoreDate taaScoreDate = taaScoreDateList[counter];
                taaScoreDate.ValidRecord = false;

                string checkDate = CMM.Functions.cmm_date(taaScoreDate.ScoreDate);
                string implementationStartDate = GetImplementationStartDate(cmmStation, checkDate);
                if (IsImplmentationDateValid(implementationStartDate))
                {
                    taaScoreDate.ValidRecord = true;
                }


                //if we have a date that we want to filter
                if (!string.IsNullOrEmpty(reportDate))
                {
                    int dateDiff = Functions.cmm_dateDiff(CMM.Functions.cmm_date(taaScoreDate.ScoreDate), reportDate, "d");


                    if ((dateDiff > 0) && (taaScoreDate.ValidRecord))
                    {
                        taaScoreDate.ValidRecord = false;
                    }

                }
            }

            taaScoreDateList = Array.FindAll(taaScoreDateList, x => x.ValidRecord == true);
            return taaScoreDateList;
        }

        public static string GetMostRecentValidTAADate(int cmmStationID)
        {
            string taaDate = "";

            string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
            CMM.TAAScore.TAAScoreDate[] taaScoreDateList = CMM.ExposureReportWeb.GetTAADateList(cmmStationID, mondaysDate);
            if (taaScoreDateList.Length > 0)
            {
                CMM.TAAScore.TAAScoreDate taaScoreDate = taaScoreDateList[0]; //sget most recent valid
                taaDate = CMM.Functions.cmm_date(taaScoreDate.ScoreDate);
            }

            return Functions.cmm_date(taaDate);
        }

        public void ComputeGroupSpinPercentage(ScoreFilterType scoreFilterType)
        {
            for (int counter = 0; counter < scoreFilterType.ScoreSpinBucketVersion2.Length; counter++)
            {
                CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion2 = scoreFilterType.ScoreSpinBucketVersion2[counter];
                this.TotalSpinsForSelectedGroup += spinsBucketsVersion2.NumSpins;
            }

            for (int counter = 0; counter < scoreFilterType.ScoreSpinBucketVersion2.Length; counter++)
            {
                CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion2 = scoreFilterType.ScoreSpinBucketVersion2[counter];
                spinsBucketsVersion2.ComputeSpinGroupPercentage(this.TotalSpinsForSelectedGroup);
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        /*                        PROCESS DATA                                   */
        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public static Project[] GetValidCalloutProjects(int stationID, string taaDate)
        {
            int maxNumCalloutDays = Functions.cmm_cint(GlobalSettings.GetValue(203));
            int maxNumCalloutStations = Functions.cmm_cint(GlobalSettings.GetValue(213));

            //get all the the callout projects, since that date
            CMM.Project[] calloutProjectList = CMM.ExposureReportWeb.GetProjectList(stationID);

            //filter out the projects based on the max number of callout days           
            for (int projectCounter = 0; projectCounter < calloutProjectList.Length; projectCounter++)
            {
                CMM.Project project = calloutProjectList[projectCounter];
                project.FilterRecord = false;
                //check to see if the most recent Callout Date is within 30 days
                int dateDiff = Functions.cmm_dateDiff(taaDate, project.TestDate, "d");
                if (dateDiff <= maxNumCalloutDays)
                {
                    project.FilterRecord = true;
                }
            }

            //filter out the valid records
            calloutProjectList = Array.FindAll(calloutProjectList, x => x.FilterRecord == true);

            //loop through and get the top # of records we want to use in the report            
            int numProjects = 0;
            for (int projectCounter = 0; projectCounter < calloutProjectList.Length; projectCounter++)
            {
                CMM.Project project = calloutProjectList[projectCounter];
                project.FilterRecord = false;

                numProjects++;

                if (numProjects <= maxNumCalloutStations)
                {
                    project.FilterRecord = true;
                }
            }
            calloutProjectList = Array.FindAll(calloutProjectList, x => x.FilterRecord == true);

            return calloutProjectList;
        }
        public static Project GetMostRecentAvailableCallout(int stationID, string taaDate)
        {
            Project[] projectList = GetValidCalloutProjects(stationID, taaDate);
            return GetMostRecentAvailableCallout(projectList);
        }
        public static Project GetMostRecentAvailableCallout(Project[] projectList)
        {
            Project calloutProject = new Project();

            //Let's assign the PRIMARY CALLOUT PROJECT to the exposure report           
            if (projectList.Length > 0)
            {
                calloutProject = projectList[0]; //sget most recent valid               
            }

            return calloutProject;
        }
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public static Project[] GetValidOMTProjects(int stationID, string taaDate)
        {
            int maxNumOMTProjects = Functions.cmm_cint(GlobalSettings.GetValue(214));
            int maxOMTNumberOWeeks = Functions.cmm_cint(GlobalSettings.GetValue(212));

            //get list of OMT Projects
            CMM.Project[] omtProjectList = CMM.ExposureReportWeb.GetOMTProjectList(stationID, taaDate);

            //filter out the projects based on the max number of omt weeks            
            for (int projectCounter = 0; projectCounter < omtProjectList.Length; projectCounter++)
            {
                CMM.Project project = omtProjectList[projectCounter];
                project.FilterRecord = false;
                //check to see if the most recent Callout Date is within 30 days
                int dateDiff = Functions.cmm_dateDiff(taaDate, project.TestDate, "weeks");
                if (dateDiff <= maxOMTNumberOWeeks)
                {
                    project.FilterRecord = true;
                }
            }

            //filter out the projects that are valid 
            omtProjectList = Array.FindAll(omtProjectList, x => x.FilterRecord == true);

            //get the max omt reports
            int numProjects = 0;
            for (int projectCounter = 0; projectCounter < omtProjectList.Length; projectCounter++)
            {
                CMM.Project project = omtProjectList[projectCounter];
                project.FilterRecord = false;

                numProjects++;

                if (numProjects <= maxNumOMTProjects)
                {
                    project.FilterRecord = true;
                }
            }

            //filter out the valid omt projects based on the valid datae range
            omtProjectList = Array.FindAll(omtProjectList, x => x.FilterRecord == true);

            return omtProjectList;
        }
        public static Project GetMostRecentAvailableOMT(int stationID, string taaDate)
        {
            Project[] projectList = GetValidOMTProjects(stationID, taaDate);
            return GetMostRecentAvailableOMT(projectList);
        }
        public static Project GetMostRecentAvailableOMT(Project[] projectList)
        {
            Project omtProject = new Project();

            //Let's assign the PRIMARY OMT PROJECT to the exposure report           
            if (projectList.Length > 0)
            {
                omtProject = projectList[0]; //sget most recent valid               
            }

            return omtProject;
        }

        /*************************************************************************/
        /*************************************************************************/


        public void GetInitialData(bool writeFile = true)
        {
            /************************************************************************************************/
            /* setup variables           * /
            /************************************************************************************************/
            #region
            Genre[] genreList = Genre.List();
            Tempo[] tempoList = Tempo.List();
            this.TimeStamp = Functions.DateTimeStamp();
            this.grcSpinCounts = new GRCCounts();
            this.grcTitleCounts = new GRCCounts();
            this.IntializeSpinBuckets();
            #endregion

            /************************************************************************************************/
            //load the song Genre/Tempo/GRC list for that format
            /************************************************************************************************/
            CMM.Station cmmStation = new CMM.Station(this.StationID);
            CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);
            SongGenreTempo[] songGenreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseStation.MediabaseFormatID);

            /************************************************************************************************/
            //The Report Date is the TAA DAte
            /* get taa score date based on valid implementation dates only */
            /************************************************************************************************/
            if (string.IsNullOrEmpty(this.TAADate))
            {
                this.TAADate = GetMostRecentValidTAADate(cmmStation.StationID);
            }

            /************************************************************************************************/
            /*  GET CALLOUT PROJECTS */
            /************************************************************************************************/
            #region

            //Assign the report the callout project list
            this.CalloutProjectList = GetValidCalloutProjects(cmmStation.StationID, this.TAADate);

            //get recent callout project
            Project recentCalloutProject = GetMostRecentAvailableCallout(this.CalloutProjectList);
            this.ProjectID = recentCalloutProject.ProjectID;
            this.CalloutDate = CMM.Functions.cmm_date(recentCalloutProject.TestDate);

            #endregion

            /************************************************************************************************/
            /*  GET OMT PROJECTS */
            /************************************************************************************************/
            #region
            //get the most recent OMT Project List based on the current date
            this.OMTProjectList = GetValidOMTProjects(cmmStation.StationID, this.TAADate);
            #endregion

            /************************************************************************************************/
            //get station data
            /************************************************************************************************/
            this.GetStationData(cmmStation, songGenreTempoList, genreList, tempoList);

            /************************************************************************************************/
            //if we want to write the file
            /************************************************************************************************/
            if (writeFile)
            {
                this.Serialize();
            }
        }

        public void GetStationData(CMM.Station cmmStation, SongGenreTempo[] songGenreTempoList, Genre[] genreList, Tempo[] tempoList)
        {
            /************************************************************************************************/
            //Load the proejct and the test data
            /************************************************************************************************/
            CMM.MediabaseAirPlayLogs[] taaAirplayLogs = null;

            /************************************************************************************************/
            /* Get TAA Implmentation Date */
            /************************************************************************************************/
            if (string.IsNullOrEmpty(this.TAAImplementationStartDate))
            {
                this.TAAImplementationStartDate = GetImplementationStartDate(cmmStation, this.TAADate);
                this.TAAImplementationEndDate = GetImplementationEndDate(this.TAAImplementationStartDate);
            }

            /************************************************************************************************/
            //get TAA Implementation Dates and the airplay logs
            /************************************************************************************************/
            if (!string.IsNullOrEmpty(this.TAADate))
            {
                taaAirplayLogs = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(cmmStation.MediabaseStationID, this.TAAImplementationStartDate, this.TAAImplementationEndDate);
                CMM.NPG.Song[] uniqueSongList = NPG.GetUniqueSongListFromAirPlayLogs(taaAirplayLogs);
                this.CompleteSongList = NPG.CombineTwoNPGSongList(this.CompleteSongList, uniqueSongList, true);
            }

            /************************************************************************************************/
            //this will make sure that we add all the songs from all callout projects
            /************************************************************************************************/
            #region
            for (int projectCounter = 0; projectCounter < this.CalloutProjectList.Length; projectCounter++)
            {
                //load the projecgt and seet the callout date
                CMM.Project exposureWebProject = this.CalloutProjectList[projectCounter];
                exposureWebProject.TestData = new Test.TestData(exposureWebProject.ProjectID);

                //get NPG Song List compatible 
                NPG.Song[] npgTestSongList = NPG.GetNPGSongListFromTestSongList(exposureWebProject.TestData.testSongs);

                //combine the current Song List with the Test Song List and get unique records ("true")
                this.CompleteSongList = NPG.CombineTwoNPGSongList(this.CompleteSongList, npgTestSongList, true);

                this.HasCallout = true;
            }
            #endregion

            /************************************************************************************************/
            //this will make sure that we add all the songs from all omt projects
            /************************************************************************************************/
            #region
            for (int projectCounter = 0; projectCounter < this.OMTProjectList.Length; projectCounter++)
            {
                //load the projecgt and seet the callout date
                CMM.Project exposureWebProject = this.OMTProjectList[projectCounter];
                exposureWebProject.TestData = new Test.TestData(exposureWebProject.ProjectID);

                //get NPG Song List compatible 
                NPG.Song[] npgTestSongList = NPG.GetNPGSongListFromTestSongList(exposureWebProject.TestData.testSongs);

                //combine the current Song List with the Test Song List and get unique records ("true")
                this.CompleteSongList = NPG.CombineTwoNPGSongList(this.CompleteSongList, npgTestSongList, true);


                this.HasOMT = true;
            }
            #endregion

            /************************************************************************************************/
            //need to setup the spins count settings for each song
            /************************************************************************************************/
            for (int npgSongCounter = 0; npgSongCounter < this.CompleteSongList.Length; npgSongCounter++)
            {
                //get song to work with
                NPG.Song npgSong = this.CompleteSongList[npgSongCounter];

                //initiialize the spins (dp) for each song
                this.InitializeSongSpinCounts(npgSong);

                //now compute the spin countes
                //loope through each spin counter settings for for that song
                //and compute DP based on taa log
                for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                {
                    SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];
                    spinCount.CalculateSpinCounts(npgSong.MediabaseSongID, taaAirplayLogs);
                }

            }

            /************************************************************************************************/
            //now set the quintiles for each of the spin buckets
            /************************************************************************************************/
            SpinCountDayPart[] spinCountList = SpinCountDayPart.List();
            for (int spinCounter = 0; spinCounter < spinCountList.Length; spinCounter++)
            {
                NPG.SetQuintileBySpin(this.CompleteSongList, spinCounter);
            }

            /************************************************************************************************/
            //set the TAA Score and thee quintile            
            /************************************************************************************************/
            this.CompleteSongList = NPG.Song.TagSongsTAAByStationScoreDate(this.CompleteSongList, this.StationID, this.TAADate);

            /************************************************************************************************/
            //now let's updated the song data and initialze some other data
            /************************************************************************************************/
            CMM.GenreBroad[] genreBroadList = CMM.GenreBroad.List();
            for (int npgSongCounter = 0; npgSongCounter < this.CompleteSongList.Length; npgSongCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[npgSongCounter];

                //now load all the song information that we need
                int cmmSongID = CMM.Song.SongIDByMediabaseSongID(npgSong.MediabaseSongID);
                npgSong.SongInformation = new CMM.Song(cmmSongID);
                npgSong.SongInformation.LoadArtistInformation();
            }
            //set the genre
            this.CompleteSongList = NPG.Song.SetGenreInformation(this.CompleteSongList);

            CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

            this.CompleteSongList = NPG.Song.SetGRC(this.CompleteSongList, mediabaseStation.MediabaseFormatID);

            //if there is a callout project, get most recent score and quintile
            if (this.HasCallout)
            {
                NPG.Song.SetBreakoutScore(this.CompleteSongList, this.CalloutProjectList, this.BreakoutID, this.BreakoutScaleNameID, Globals.CALLOUT);
            }

            //if there is an omt project, get most recent score and quintile
            if (this.HasOMT)
            {
                NPG.Song.SetBreakoutScore(this.CompleteSongList, this.OMTProjectList, this.BreakoutID, this.BreakoutScaleNameID, Globals.OMT);
            }

            /* Use the most recent score regardless of OMT/Callout */
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];
                bool useOMTScore = false;

                //check if the OMT is more recent than the callout

                if (string.IsNullOrEmpty(npgSong.MostRecentCalloutDate))
                {
                    if (!string.IsNullOrEmpty(npgSong.MostRecentOMTDate))
                    {
                        useOMTScore = true;
                    }
                }

                if ((!string.IsNullOrEmpty(npgSong.MostRecentOMTDate)) && (!string.IsNullOrEmpty(npgSong.MostRecentCalloutDate)))
                {
                    int dateDiff = Functions.cmm_dateDiff(npgSong.MostRecentOMTDate, npgSong.MostRecentCalloutDate, "d");
                    if (dateDiff > 0)
                    {
                        useOMTScore = true;
                    }
                }


                //if we decided to use the OMT Score
                if (useOMTScore)
                {
                    npgSong.MostRecentOverallScore = npgSong.MostRecentOMTScore;
                    npgSong.MostRecentOverallQuintile = npgSong.MostRecentOMTQuintile;
                    npgSong.MostRecentOverallStyleName = npgSong.MostRecentOMTStyleName;
                    npgSong.MostRecentOverallScoreDate = npgSong.MostRecentOMTDate;
                }
                else
                {
                    if (npgSong.MostRecentCalloutScore >= 0)
                    {
                        npgSong.MostRecentOverallScore = npgSong.MostRecentCalloutScore;
                        npgSong.MostRecentOverallQuintile = npgSong.MostRecentCalloutQuintile;
                        npgSong.MostRecentOverallStyleName = npgSong.MostRecentCalloutStyleName;
                        npgSong.MostRecentOverallScoreDate = npgSong.MostRecentCalloutDate;
                    }
                }

            }

            //get spins to date
            this.CompleteSongList = CMM.NPG.Song.SetSpinsToDate(this.CompleteSongList, this.StationID);
        }
        public void InitializeSongSpinCounts(NPG.Song npgSong)
        {
            //get list of spin options and assign it to song
            SpinCountDayPart[] spinCountList = SpinCountDayPart.List();
            npgSong.SpinCounts = new SpinCountDayPart[spinCountList.Length];

            for (int counter = 0; counter < spinCountList.Length; counter++)
            {
                npgSong.SpinCounts[counter] = spinCountList[counter];
            }
        }
        public CMM.Station[] GetCompetitorInformation(string[] arrayCompetitorStationList)
        {
            //get the comptitor list
            CMM.Station[] competitorStationlist = new CMM.Station[arrayCompetitorStationList.Length];

            //loop through the llist
            for (int counter = 0; counter < competitorStationlist.Length; counter++)
            {
                int competitorStationID = Functions.cmm_cint(arrayCompetitorStationList[counter]);
                competitorStationlist[counter] = new Station(competitorStationID);

                CMM.Station competitorStation = competitorStationlist[counter];
                competitorStation.ValidRecord = false;
                CMM.MediabaseAirPlayLogs[] competitorAirplayLogs = null;
                //only work with a station that is true
                if (competitorStation.StationID > 0)
                {
                    //mark record as valid
                    competitorStation.ValidRecord = true;


                    //add song list to the station
                    competitorStation.SongList = new NPG.Song[this.CompleteSongList.Length];
                    if (!string.IsNullOrEmpty(this.TAADate))
                    {
                        competitorAirplayLogs = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(competitorStation.MediabaseStationID, this.TAAImplementationStartDate, this.TAAImplementationEndDate);
                    }
                    /************************************************************************************************/
                    //need to setup the spins count settings for each song
                    /************************************************************************************************/
                    for (int npgSongCounter = 0; npgSongCounter < this.CompleteSongList.Length; npgSongCounter++)
                    {
                        competitorStation.SongList[npgSongCounter] = this.CompleteSongList[npgSongCounter].DeepCopy();
                    }

                    for (int npgSongCounter = 0; npgSongCounter < competitorStation.SongList.Length; npgSongCounter++)
                    {
                        //get song to work with
                        NPG.Song npgSong = competitorStation.SongList[npgSongCounter];

                        //initiialize the spins (dp) for each song
                        this.InitializeSongSpinCounts(npgSong);

                        //now compute the spin countes
                        //loope through each spin counter settings for for that song
                        //and compute DP based on taa log
                        for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                        {
                            SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];
                            spinCount.CalculateSpinCounts(npgSong.MediabaseSongID, competitorAirplayLogs);
                        }
                    }

                    competitorStation.SongList = CMM.NPG.Song.SetSpinsToDate(competitorStation.SongList, competitorStation.StationID);

                    /************************************************************************************************/
                    //now set the quintiles for each of the spin buckets
                    /************************************************************************************************/
                    SpinCountDayPart[] spinCountList = SpinCountDayPart.List();
                    for (int spinCounter = 0; spinCounter < spinCountList.Length; spinCounter++)
                    {
                        competitorStation.SongList = NPG.SetQuintileBySpin(competitorStation.SongList, spinCounter);
                    }

                }
            }

            //filter out only those records that are valid
            competitorStationlist = Array.FindAll(competitorStationlist, x => x.ValidRecord);

            return competitorStationlist;
        }
        public void IntializeSpinBuckets()
        {
            //Spin Buckets are used for the Olde Verion
            //get the bucket settings
            ExposureReportWeb.Bucket exposureBucket = new Bucket(this.ExposureReportBucketSetupID);

            this.TAASpinBucket = new SpinBuckets[6];
            this.ScoreSpinBucket = new SpinBuckets[6];

            //bucket #1
            this.TAASpinBucket[0] = new SpinBuckets();
            this.TAASpinBucket[0].BucketName = exposureBucket.Bucket1Name;
            this.TAASpinBucket[0].MaxSpinBucket = true;
            this.TAASpinBucket[0].MaxSpins = 0;
            this.TAASpinBucket[0].MinSpins = exposureBucket.Bucket1MinSpins;

            this.ScoreSpinBucket[0] = new SpinBuckets();
            this.ScoreSpinBucket[0].BucketName = exposureBucket.Bucket1Name;
            this.ScoreSpinBucket[0].MaxSpinBucket = true;
            this.ScoreSpinBucket[0].MaxSpins = 0;
            this.ScoreSpinBucket[0].MinSpins = exposureBucket.Bucket1MinSpins;

            //Bucket #2
            this.TAASpinBucket[1] = new SpinBuckets();
            this.TAASpinBucket[1].BucketName = exposureBucket.Bucket2Name;
            this.TAASpinBucket[1].MaxSpins = exposureBucket.Bucket2MaxSpins;
            this.TAASpinBucket[1].MinSpins = exposureBucket.Bucket2MinSpins;

            this.ScoreSpinBucket[1] = new SpinBuckets();
            this.ScoreSpinBucket[1].BucketName = exposureBucket.Bucket2Name;
            this.ScoreSpinBucket[1].MaxSpins = exposureBucket.Bucket2MaxSpins;
            this.ScoreSpinBucket[1].MinSpins = exposureBucket.Bucket2MinSpins;

            //bucket #3
            this.TAASpinBucket[2] = new SpinBuckets();
            this.TAASpinBucket[2].BucketName = exposureBucket.Bucket3Name;
            this.TAASpinBucket[2].MaxSpins = exposureBucket.Bucket3MaxSpins;
            this.TAASpinBucket[2].MinSpins = exposureBucket.Bucket3MinSpins;

            this.ScoreSpinBucket[2] = new SpinBuckets();
            this.ScoreSpinBucket[2].BucketName = exposureBucket.Bucket3Name;
            this.ScoreSpinBucket[2].MaxSpins = exposureBucket.Bucket3MaxSpins;
            this.ScoreSpinBucket[2].MinSpins = exposureBucket.Bucket3MinSpins;

            //bucket #4
            this.TAASpinBucket[3] = new SpinBuckets();
            this.TAASpinBucket[3].BucketName = exposureBucket.Bucket4Name;
            this.TAASpinBucket[3].MaxSpins = exposureBucket.Bucket4MaxSpins;
            this.TAASpinBucket[3].MinSpins = exposureBucket.Bucket4MinSpins;

            this.ScoreSpinBucket[3] = new SpinBuckets();
            this.ScoreSpinBucket[3].BucketName = exposureBucket.Bucket4Name;
            this.ScoreSpinBucket[3].MaxSpins = exposureBucket.Bucket4MaxSpins;
            this.ScoreSpinBucket[3].MinSpins = exposureBucket.Bucket4MinSpins;

            //bucket #5
            this.TAASpinBucket[4] = new SpinBuckets();
            this.TAASpinBucket[4].BucketName = exposureBucket.Bucket5Name;
            this.TAASpinBucket[4].MaxSpins = exposureBucket.Bucket5MaxSpins;
            this.TAASpinBucket[4].MinSpins = exposureBucket.Bucket5MinSpins;

            this.ScoreSpinBucket[4] = new SpinBuckets();
            this.ScoreSpinBucket[4].BucketName = exposureBucket.Bucket5Name;
            this.ScoreSpinBucket[4].MaxSpins = exposureBucket.Bucket5MaxSpins;
            this.ScoreSpinBucket[4].MinSpins = exposureBucket.Bucket5MinSpins;

            //bucket #6           
            this.TAASpinBucket[5] = new SpinBuckets();
            this.TAASpinBucket[5].BucketName = exposureBucket.Bucket6Name;
            this.TAASpinBucket[5].MaxSpins = exposureBucket.Bucket6MaxSpins;
            this.TAASpinBucket[5].MinSpins = exposureBucket.Bucket6MinSpins;

            this.ScoreSpinBucket[5] = new SpinBuckets();
            this.ScoreSpinBucket[5].BucketName = exposureBucket.Bucket6Name;
            this.ScoreSpinBucket[5].MaxSpins = exposureBucket.Bucket6MaxSpins;
            this.ScoreSpinBucket[5].MinSpins = exposureBucket.Bucket6MinSpins;
        }
        public void GetSpinBucketCounts(int spinCountDayPartID = 0)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {

                NPG.Song npgSong = this.CompleteSongList[songCounter];

                //loop through the spin counters for each song and find the ones with the same spincoundaypaerttid
                for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                {
                    SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];
                    int scoreQuintile = npgSong.MostRecentOverallQuintile;

                    //if we found a match
                    if (spinCount.SpinCountDayPartID == spinCountDayPartID)
                    {
                        int numSpins = spinCount.TotalSpins;

                        for (int bucketCounter = 0; bucketCounter < this.ScoreSpinBucket.Length; bucketCounter++)
                        {
                            SpinBuckets scoreBucket = this.ScoreSpinBucket[bucketCounter];

                            if (numSpins >= scoreBucket.MinSpins)
                            {
                                if ((scoreBucket.MaxSpinBucket) || (numSpins <= scoreBucket.MaxSpins))
                                {
                                    switch (scoreQuintile)
                                    {
                                        case 1:
                                            scoreBucket.Quintile1Songs++;
                                            scoreBucket.Quintile1Spins += numSpins;
                                            break;
                                        case 2:
                                            scoreBucket.Quintile2Songs++;
                                            scoreBucket.Quintile2Spins += numSpins;
                                            break;
                                        case 3:
                                            scoreBucket.Quintile3Songs++;
                                            scoreBucket.Quintile3Spins += numSpins;
                                            break;
                                        case 4:
                                            scoreBucket.Quintile4Songs++;
                                            scoreBucket.Quintile4Spins += numSpins;
                                            break;
                                        case 5:
                                            scoreBucket.Quintile5Songs++;
                                            scoreBucket.Quintile5Spins += numSpins;
                                            break;
                                        default:
                                            scoreBucket.QuintileNoneSongs++;
                                            scoreBucket.QuintileNoneSpins += numSpins;
                                            break;
                                    }
                                }
                            }

                        }
                    }

                }

                //loop through the spin counters for each song and find the ones with the same spincountdaypatid

                for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                {
                    SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];
                    int taaQuintile = npgSong.TAAQuintile;

                    //if we found a match
                    if (spinCount.SpinCountDayPartID == spinCountDayPartID)
                    {
                        int numSpins = spinCount.TotalSpins;
                        for (int bucketCounter = 0; bucketCounter < this.TAASpinBucket.Length; bucketCounter++)
                        {
                            SpinBuckets spinBucket = this.TAASpinBucket[bucketCounter];

                            if (numSpins >= spinBucket.MinSpins)
                            {
                                if ((spinBucket.MaxSpinBucket) || (numSpins <= spinBucket.MaxSpins))
                                {
                                    switch (taaQuintile)
                                    {
                                        case 1:
                                            spinBucket.Quintile1Songs++;
                                            spinBucket.Quintile1Spins += numSpins;
                                            break;
                                        case 2:
                                            spinBucket.Quintile2Songs++;
                                            spinBucket.Quintile2Spins += numSpins;
                                            break;
                                        case 3:
                                            spinBucket.Quintile3Songs++;
                                            spinBucket.Quintile3Spins += numSpins;
                                            break;
                                        case 4:
                                            spinBucket.Quintile4Songs++;
                                            spinBucket.Quintile4Spins += numSpins;
                                            break;
                                        case 5:
                                            spinBucket.Quintile5Songs++;
                                            spinBucket.Quintile5Spins += numSpins;
                                            break;
                                        default:
                                            spinBucket.QuintileNoneSongs++;
                                            spinBucket.QuintileNoneSpins += numSpins;
                                            break;
                                    }
                                }
                            }

                        }
                    }

                }
            }
        }
        public bool IsSameImplentationDates()
        {
            /*
            if ((CMM.Functions.cmm_date(this.CalloutImplementationStartDate)) == (CMM.Functions.cmm_date(this.TAAImplementationStartDate)))
            {
                return true;
            }
            */
            return false;

        }
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        public static string GetImplementationStartDate(CMM.Station cmmStation, string checkDate)
        {
            //Day Of Week:  Monday = 3
            int implementationDayOfWeek = GetImplementationDayOfWeek(cmmStation);


            if (!Functions.IsDate(checkDate))
            {
                checkDate = Functions.cmm_mondaysDate(Functions.Today());
            }

            int testDayOfWeek = Functions.GetDayOfWeekNumber(checkDate);
            string iplementationStartDate = "";

            //none
            if (implementationDayOfWeek == 0)
            {
                iplementationStartDate = checkDate;
            }
            else
            {
                if (implementationDayOfWeek == Globals.DAY_OF_WEEK_SATURDAY)
                {
                    implementationDayOfWeek = 8;
                }
                if (implementationDayOfWeek == Globals.DAY_OF_WEEK_SUNDAY)
                {
                    implementationDayOfWeek = 8;
                }

                int numDays = implementationDayOfWeek - testDayOfWeek;
                iplementationStartDate = Functions.DateAdd(checkDate, "d", numDays);
            }

            return iplementationStartDate;
        }
        public static string GetImplementationEndDate(string implementationStartDate)
        {
            string implmentationEndDate = Functions.DateAdd(implementationStartDate, "d", 6);
            return implmentationEndDate;
        }
        public static bool IsImplmentationDateValid(string implementationStartDate)
        {
            bool isValid = false;

            //get the implmentation date and add 6 days
            string implmentationEndDate = GetImplementationEndDate(implementationStartDate);
            string todaysDate = Functions.Today();

            //get the last spins date
            //get yesterdays spin date, which would be the last date with have spin information for
            string lastSpinsProcessDate = CMM.Functions.cmm_date(GlobalSettings.GetValue(4));
            string dayBeforeSpinDate = Functions.cmm_date(lastSpinsProcessDate);
            dayBeforeSpinDate = Functions.DateAdd(dayBeforeSpinDate, "d", -1);

            int dateDiff = Functions.cmm_dateDiff(dayBeforeSpinDate, implmentationEndDate, "d");

            if (dateDiff >= 0)
            {
                isValid = true;
            }

            return isValid;
        }
        public static int GetImplementationDayOfWeek(CMM.Station cmmStation, CMM.Format format = null)
        {


            int implementationDayOfWeek = cmmStation.ResearchImplementationDOW;

            if (implementationDayOfWeek == 0)
            {
                if (format == null)
                {
                    format = new Format(cmmStation.FormatID);
                }
                switch (cmmStation.IHeartProgrammingTypeID)
                {
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekLocal;
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekFormatCenter;
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekIHeartCustom;
                        break;
                }
            }

            return implementationDayOfWeek;
        }
        public static string GetSpinStartDate(CMM.Station cmmStation, string testDate)
        {
            //Day Of Week:  Monday = 3
            int testDayOfWeek = Functions.GetDayOfWeekNumber(testDate);
            string firstSpinDate = "";
            int implementationDayOfWeek = GetImplementationDayOfWeek(cmmStation);

            //none
            if (implementationDayOfWeek == 0)
            {
                firstSpinDate = CMM.Functions.cmm_mondaysDate(testDate);
            }
            else
            {
                int numDays = implementationDayOfWeek - testDayOfWeek;
                firstSpinDate = Functions.DateAdd(testDate, "d", numDays);
            }

            return firstSpinDate;
        }


        public string FilterClassTaaBuckets(int bucketNumber, int quintile)
        {
            string writeClass = " exposure-filter-selected";
            int bucket1Q1 = Functions.FormDataNumber("TAABucket1Q1");
            int bucket1Q2 = Functions.FormDataNumber("TAABucket1Q2");
            int bucket1Q3 = Functions.FormDataNumber("TAABucket1Q3");
            int bucket1Q4 = Functions.FormDataNumber("TAABucket1Q4");
            int bucket1Q5 = Functions.FormDataNumber("TAABucket1Q5");
            int bucket1Q0 = Functions.FormDataNumber("TAABucket1Q0");

            int bucket2Q1 = Functions.FormDataNumber("TAABucket2Q1");
            int bucket2Q2 = Functions.FormDataNumber("TAABucket2Q2");
            int bucket2Q3 = Functions.FormDataNumber("TAABucket2Q3");
            int bucket2Q4 = Functions.FormDataNumber("TAABucket2Q4");
            int bucket2Q5 = Functions.FormDataNumber("TAABucket2Q5");
            int bucket2Q0 = Functions.FormDataNumber("TAABucket2Q0");

            int bucket3Q1 = Functions.FormDataNumber("TAABucket3Q1");
            int bucket3Q2 = Functions.FormDataNumber("TAABucket3Q2");
            int bucket3Q3 = Functions.FormDataNumber("TAABucket3Q3");
            int bucket3Q4 = Functions.FormDataNumber("TAABucket3Q4");
            int bucket3Q5 = Functions.FormDataNumber("TAABucket3Q5");
            int bucket3Q0 = Functions.FormDataNumber("TAABucket3Q0");

            int bucket4Q1 = Functions.FormDataNumber("TAABucket4Q1");
            int bucket4Q2 = Functions.FormDataNumber("TAABucket4Q2");
            int bucket4Q3 = Functions.FormDataNumber("TAABucket4Q3");
            int bucket4Q4 = Functions.FormDataNumber("TAABucket4Q4");
            int bucket4Q5 = Functions.FormDataNumber("TAABucket4Q5");
            int bucket4Q0 = Functions.FormDataNumber("TAABucket4Q0");

            int bucket5Q1 = Functions.FormDataNumber("TAABucket5Q1");
            int bucket5Q2 = Functions.FormDataNumber("TAABucket5Q2");
            int bucket5Q3 = Functions.FormDataNumber("TAABucket5Q3");
            int bucket5Q4 = Functions.FormDataNumber("TAABucket5Q4");
            int bucket5Q5 = Functions.FormDataNumber("TAABucket5Q5");
            int bucket5Q0 = Functions.FormDataNumber("TAABucket5Q0");

            int bucket6Q1 = Functions.FormDataNumber("TAABucket6Q1");
            int bucket6Q2 = Functions.FormDataNumber("TAABucket6Q2");
            int bucket6Q3 = Functions.FormDataNumber("TAABucket6Q3");
            int bucket6Q4 = Functions.FormDataNumber("TAABucket6Q4");
            int bucket6Q5 = Functions.FormDataNumber("TAABucket6Q5");
            int bucket6Q0 = Functions.FormDataNumber("TAABucket6Q0");

            switch (bucketNumber)
            {
                case 1:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket1Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket1Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket1Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket1Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket1Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket1Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 2:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket2Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket2Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket2Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket2Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket2Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket2Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 3:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket3Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket3Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket3Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket3Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket3Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket3Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 4:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket4Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket4Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket4Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket4Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket4Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket4Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 5:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket5Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket5Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket5Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket5Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket5Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket5Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 6:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket6Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket6Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket6Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket6Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket6Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket6Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;

            }

            writeClass = "";
            return writeClass;


        }
        public string FilterClassCalloutBuckets(int bucketNumber, int quintile)
        {
            string writeClass = " exposure-filter-selected";
            int bucket1Q1 = Functions.FormDataNumber("CalloutBucket1Q1");
            int bucket1Q2 = Functions.FormDataNumber("CalloutBucket1Q2");
            int bucket1Q3 = Functions.FormDataNumber("CalloutBucket1Q3");
            int bucket1Q4 = Functions.FormDataNumber("CalloutBucket1Q4");
            int bucket1Q5 = Functions.FormDataNumber("CalloutBucket1Q5");
            int bucket1Q0 = Functions.FormDataNumber("CalloutBucket1Q0");

            int bucket2Q1 = Functions.FormDataNumber("CalloutBucket2Q1");
            int bucket2Q2 = Functions.FormDataNumber("CalloutBucket2Q2");
            int bucket2Q3 = Functions.FormDataNumber("CalloutBucket2Q3");
            int bucket2Q4 = Functions.FormDataNumber("CalloutBucket2Q4");
            int bucket2Q5 = Functions.FormDataNumber("CalloutBucket2Q5");
            int bucket2Q0 = Functions.FormDataNumber("CalloutBucket2Q0");

            int bucket3Q1 = Functions.FormDataNumber("CalloutBucket3Q1");
            int bucket3Q2 = Functions.FormDataNumber("CalloutBucket3Q2");
            int bucket3Q3 = Functions.FormDataNumber("CalloutBucket3Q3");
            int bucket3Q4 = Functions.FormDataNumber("CalloutBucket3Q4");
            int bucket3Q5 = Functions.FormDataNumber("CalloutBucket3Q5");
            int bucket3Q0 = Functions.FormDataNumber("CalloutBucket3Q0");

            int bucket4Q1 = Functions.FormDataNumber("CalloutBucket4Q1");
            int bucket4Q2 = Functions.FormDataNumber("CalloutBucket4Q2");
            int bucket4Q3 = Functions.FormDataNumber("CalloutBucket4Q3");
            int bucket4Q4 = Functions.FormDataNumber("CalloutBucket4Q4");
            int bucket4Q5 = Functions.FormDataNumber("CalloutBucket4Q5");
            int bucket4Q0 = Functions.FormDataNumber("CalloutBucket4Q0");

            int bucket5Q1 = Functions.FormDataNumber("CalloutBucket5Q1");
            int bucket5Q2 = Functions.FormDataNumber("CalloutBucket5Q2");
            int bucket5Q3 = Functions.FormDataNumber("CalloutBucket5Q3");
            int bucket5Q4 = Functions.FormDataNumber("CalloutBucket5Q4");
            int bucket5Q5 = Functions.FormDataNumber("CalloutBucket5Q5");
            int bucket5Q0 = Functions.FormDataNumber("CalloutBucket5Q0");

            int bucket6Q1 = Functions.FormDataNumber("CalloutBucket6Q1");
            int bucket6Q2 = Functions.FormDataNumber("CalloutBucket6Q2");
            int bucket6Q3 = Functions.FormDataNumber("CalloutBucket6Q3");
            int bucket6Q4 = Functions.FormDataNumber("CalloutBucket6Q4");
            int bucket6Q5 = Functions.FormDataNumber("CalloutBucket6Q5");
            int bucket6Q0 = Functions.FormDataNumber("CalloutBucket6Q0");

            switch (bucketNumber)
            {
                case 1:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket1Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket1Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket1Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket1Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket1Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket1Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 2:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket2Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket2Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket2Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket2Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket2Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket2Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 3:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket3Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket3Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket3Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket3Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket3Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket3Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 4:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket4Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket4Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket4Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket4Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket4Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket4Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 5:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket5Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket5Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket5Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket5Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket5Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket5Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;
                case 6:
                    switch (quintile)
                    {
                        case 1:
                            if (bucket6Q1 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 2:
                            if (bucket6Q2 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 3:
                            if (bucket6Q3 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 4:
                            if (bucket6Q4 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 5:
                            if (bucket6Q5 == 2)
                            {
                                return writeClass;
                            }
                            break;
                        case 0:
                            if (bucket6Q0 == 2)
                            {
                                return writeClass;
                            }
                            break;
                    }
                    break;

            }

            writeClass = "";
            return writeClass;


        }
        public string FilterClassTaaQuintile(int quintile)
        {
            string writeClass = " exposure-filter-selected";
            int quintile1 = Functions.FormDataNumber("TAAQuintile1");
            int quintile2 = Functions.FormDataNumber("TAAQuintile2");
            int quintile3 = Functions.FormDataNumber("TAAQuintile3");
            int quintile4 = Functions.FormDataNumber("TAAQuintile4");
            int quintile5 = Functions.FormDataNumber("TAAQuintile5");
            int quintile0 = Functions.FormDataNumber("TAAQuintile0");


            switch (quintile)
            {
                case 1:
                    if (quintile1 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 2:
                    if (quintile2 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 3:
                    if (quintile3 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 4:
                    if (quintile4 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 5:
                    if (quintile5 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 0:
                    if (quintile0 == 2)
                    {
                        return writeClass;
                    }
                    break;
            }

            writeClass = "";
            return writeClass;


        }
        public string FilterClassCRGBucket(string crgValue)
        {
            string writeClass = " exposure-filter-selected";

            int filterC = Functions.FormDataNumber("FilterC");
            int filterR = Functions.FormDataNumber("FilterR");
            int filterG = Functions.FormDataNumber("FilterG");


            switch (crgValue)
            {
                case "C":
                    if (filterC == 2)
                    {
                        return writeClass;
                    }
                    break;
                case "R":
                    if (filterR == 2)
                    {
                        return writeClass;
                    }
                    break;
                case "G":
                    if (filterG == 2)
                    {
                        return writeClass;
                    }
                    break;
            }

            writeClass = "";
            return writeClass;


        }
        public bool TaaQuintileHasFilter()
        {
            int quintile1 = Functions.FormDataNumber("TAAQuintile1");
            int quintile2 = Functions.FormDataNumber("TAAQuintile2");
            int quintile3 = Functions.FormDataNumber("TAAQuintile3");
            int quintile4 = Functions.FormDataNumber("TAAQuintile4");
            int quintile5 = Functions.FormDataNumber("TAAQuintile5");
            int quintile0 = Functions.FormDataNumber("TAAQuintile0");

            int bucket1Q1 = Functions.FormDataNumber("TAABucket1Q1");
            int bucket1Q2 = Functions.FormDataNumber("TAABucket1Q2");
            int bucket1Q3 = Functions.FormDataNumber("TAABucket1Q3");
            int bucket1Q4 = Functions.FormDataNumber("TAABucket1Q4");
            int bucket1Q5 = Functions.FormDataNumber("TAABucket1Q5");
            int bucket1Q0 = Functions.FormDataNumber("TAABucket1Q0");

            int bucket2Q1 = Functions.FormDataNumber("TAABucket2Q1");
            int bucket2Q2 = Functions.FormDataNumber("TAABucket2Q2");
            int bucket2Q3 = Functions.FormDataNumber("TAABucket2Q3");
            int bucket2Q4 = Functions.FormDataNumber("TAABucket2Q4");
            int bucket2Q5 = Functions.FormDataNumber("TAABucket2Q5");
            int bucket2Q0 = Functions.FormDataNumber("TAABucket2Q0");

            int bucket3Q1 = Functions.FormDataNumber("TAABucket3Q1");
            int bucket3Q2 = Functions.FormDataNumber("TAABucket3Q2");
            int bucket3Q3 = Functions.FormDataNumber("TAABucket3Q3");
            int bucket3Q4 = Functions.FormDataNumber("TAABucket3Q4");
            int bucket3Q5 = Functions.FormDataNumber("TAABucket3Q5");
            int bucket3Q0 = Functions.FormDataNumber("TAABucket3Q0");

            int bucket4Q1 = Functions.FormDataNumber("TAABucket4Q1");
            int bucket4Q2 = Functions.FormDataNumber("TAABucket4Q2");
            int bucket4Q3 = Functions.FormDataNumber("TAABucket4Q3");
            int bucket4Q4 = Functions.FormDataNumber("TAABucket4Q4");
            int bucket4Q5 = Functions.FormDataNumber("TAABucket4Q5");
            int bucket4Q0 = Functions.FormDataNumber("TAABucket4Q0");

            int bucket5Q1 = Functions.FormDataNumber("TAABucket5Q1");
            int bucket5Q2 = Functions.FormDataNumber("TAABucket5Q2");
            int bucket5Q3 = Functions.FormDataNumber("TAABucket5Q3");
            int bucket5Q4 = Functions.FormDataNumber("TAABucket5Q4");
            int bucket5Q5 = Functions.FormDataNumber("TAABucket5Q5");
            int bucket5Q0 = Functions.FormDataNumber("TAABucket5Q0");

            int bucket6Q1 = Functions.FormDataNumber("TAABucket6Q1");
            int bucket6Q2 = Functions.FormDataNumber("TAABucket6Q2");
            int bucket6Q3 = Functions.FormDataNumber("TAABucket6Q3");
            int bucket6Q4 = Functions.FormDataNumber("TAABucket6Q4");
            int bucket6Q5 = Functions.FormDataNumber("TAABucket6Q5");
            int bucket6Q0 = Functions.FormDataNumber("TAABucket6Q0");

            if (quintile1 == 2)
            {
                return true;
            }
            if (quintile2 == 2)
            {
                return true;
            }
            if (quintile3 == 2)
            {
                return true;
            }
            if (quintile4 == 2)
            {
                return true;
            }

            if (quintile5 == 2)
            {
                return true;
            }
            if (quintile0 == 2)
            {
                return true;
            }

            if ((bucket1Q1 == 2) || (bucket1Q2 == 2) || (bucket1Q3 == 2) || (bucket1Q4 == 2) || (bucket1Q5 == 2) || (bucket1Q0 == 2))
            {
                return true;
            }

            if ((bucket2Q1 == 2) || (bucket2Q2 == 2) || (bucket2Q3 == 2) || (bucket2Q4 == 2) || (bucket2Q5 == 2) || (bucket2Q0 == 2))
            {
                return true;
            }

            if ((bucket3Q1 == 2) || (bucket3Q2 == 2) || (bucket3Q3 == 2) || (bucket3Q4 == 2) || (bucket3Q5 == 2) || (bucket3Q0 == 2))
            {
                return true;
            }

            if ((bucket4Q1 == 2) || (bucket4Q2 == 2) || (bucket4Q3 == 2) || (bucket4Q4 == 2) || (bucket4Q5 == 2) || (bucket4Q0 == 2))
            {
                return true;
            }

            if ((bucket5Q1 == 2) || (bucket5Q2 == 2) || (bucket5Q3 == 2) || (bucket5Q4 == 2) || (bucket5Q5 == 2) || (bucket5Q0 == 2))
            {
                return true;
            }

            return false;


        }
        public string FilterClassCalloutQuintile(int quintile)
        {
            string writeClass = " exposure-filter-selected";
            int quintile1 = Functions.FormDataNumber("ScoreQuintile1");
            int quintile2 = Functions.FormDataNumber("ScoreQuintile2");
            int quintile3 = Functions.FormDataNumber("ScoreQuintile3");
            int quintile4 = Functions.FormDataNumber("ScoreQuintile4");
            int quintile5 = Functions.FormDataNumber("ScoreQuintile5");
            int quintile0 = Functions.FormDataNumber("ScoreQuintile0");


            switch (quintile)
            {
                case 1:
                    if (quintile1 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 2:
                    if (quintile2 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 3:
                    if (quintile3 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 4:
                    if (quintile4 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 5:
                    if (quintile5 == 2)
                    {
                        return writeClass;
                    }
                    break;
                case 0:
                    if (quintile0 == 2)
                    {
                        return writeClass;
                    }
                    break;
            }


            writeClass = "";
            return writeClass;


        }

        public static Station[] GetCompetitorStationList(CMM.Station cmmStation)
        {
            //get a list of stations for the market
            Station[] stationList = Market.StationList(cmmStation.MarketID, false);

            //remove the current station
            stationList = Array.FindAll(stationList, x => x.StationID != cmmStation.StationID);

            //remove one's that don't have mediabase station id
            stationList = Array.FindAll(stationList, x => x.MediabaseStationID > 0);

            return stationList;


        }

        public static Station[] GetCompetitorStationListByFormat(CMM.Station cmmStation)
        {
            //get a list of stations for the market
            Station[] stationList = CMM.Format.StationList(cmmStation.FormatID);

            //remove the current station
            stationList = Array.FindAll(stationList, x => x.StationID != cmmStation.StationID);

            //remove one's that don't have mediabase station id
            stationList = Array.FindAll(stationList, x => x.MediabaseStationID > 0);

            return stationList;
        }
        /*************************************************************************/
        /*                                      SERIALIZING                      */
        /*************************************************************************/
        public void Serialize()
        {
            //clean out the folders
            CleanFolders(this.PersonnelID);

            //get the fullfilename
            string fullFileName = FullFileName(this.TimeStamp, this.PersonnelID);

            //serialize
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(this);

            //write out the file
            CMM.Functions.WriteTextFile(fullFileName, json);
        }
        public static CMM.ExposureReportWeb Deserialize(string timeStamp, int personnelID)
        {

            string fullFileName = FullFileName(timeStamp, personnelID);
            string jsonReadFile = CMM.Functions.ReadTextFile(fullFileName);
            CMM.ExposureReportWeb reportWeb = CMM.ExposureReportWeb.Deserialize(jsonReadFile);

            return reportWeb;
        }
        public static CMM.ExposureReportWeb Deserialize(string json)
        {


            CMM.ExposureReportWeb exposureReportWeb = Newtonsoft.Json.JsonConvert.DeserializeObject<ExposureReportWeb>(json);
            //    CMM.ExposureReportWeb exposureReportWeb = System.Text.Json.JsonSerializer.Deserialize<ExposureReportWeb>(json);


            //    CMM.ExposureReportWeb exposureReportWeb = System.Text.Json.JsonSerializer.Deserialize<ExposureReportWeb>(json);

            return exposureReportWeb;
        }
        public static void CleanFolders(int personnelID)
        {

            //djr 8.25.18 - look at the folders and delete and folders older than 2 days older
            string mainFolderPath = ProcessingFolder(personnelID);
            DateTime currentTime = DateTime.Now;
            currentTime = currentTime.AddDays(-2); //subtract two days

            // Make a reference to a directory.
            DirectoryInfo mainDirectory = new DirectoryInfo(mainFolderPath);

            // Get a reference to each directory in that directory.
            FileInfo[] fileList = mainDirectory.GetFiles();
            for (int counter = 0; counter < fileList.Length; counter++)
            {
                FileInfo fileInfo = fileList[counter];

                try
                {
                    if (fileInfo.CreationTime < currentTime)
                    {

                        fileInfo.Delete();
                    }
                }
                finally
                {

                }

            }

        }
        public static string ProcessingFolder(int personnelID)
        {
            string folderName = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(folderName);

            folderName += "exposure-web\\";
            Functions.DirectoryCreate(folderName);

            return folderName;

        }
        public static string FullFileName(string timeStamp, int personnelID)
        {
            string filePath = ProcessingFolder(personnelID);

            string fullFileName = filePath + timeStamp + ".txt";
            return fullFileName;


        }
        /*************************************************************************/

        public void FilterTable(bool testingMode = false)
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(ExposureReportWeb.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //the GRC filter
            int spinCountDayPartID2 = Functions.FormDataNumber("SpinCountDayPartID");
            int spinCountDayPartIndex = SpinCountDayPart.GetIndex(spinCountDayPartID2);

            bool filterG = Functions.FormDataBool("FilterG");
            bool filterR = Functions.FormDataBool("FilterR");
            bool filterC = Functions.FormDataBool("FilterC");

            bool taaQuintile1Filter = Functions.FormDataBool("TAAQuintile1");
            bool taaQuintile2Filter = Functions.FormDataBool("TAAQuintile2");
            bool taaQuintile3Filter = Functions.FormDataBool("TAAQuintile3");
            bool taaQuintile4Filter = Functions.FormDataBool("TAAQuintile4");
            bool taaQuintile5Filter = Functions.FormDataBool("TAAQuintile5");
            bool taaQuintile0Filter = Functions.FormDataBool("TAAQuintile0");

            bool scoreQuintile1Filter = Functions.FormDataBool("ScoreQuintile1");
            bool scoreQuintile2Filter = Functions.FormDataBool("ScoreQuintile2");
            bool scoreQuintile3Filter = Functions.FormDataBool("ScoreQuintile3");
            bool scoreQuintile4Filter = Functions.FormDataBool("ScoreQuintile4");
            bool scoreQuintile5Filter = Functions.FormDataBool("ScoreQuintile5");
            bool scoreQuintile0Filter = Functions.FormDataBool("ScoreQuintile0");

            string[] callout5ptArray = Functions.Split(Functions.FormData("Callout5ptRange"));
            string[] taa5ptArray = Functions.Split(Functions.FormData("TAA5ptRange"));
            string calloutRange = Functions.FormData("CalloutRange");
            string taaRange = Functions.FormData("TAARange");
            int calloutCustomRange = Functions.FormDataNumber("CalloutCustomRange");
            double taaCustomRange = Functions.cmm_csng(Functions.FormData("TAACustomRange"));

            string[] scoreFilterTypeArray = Functions.Split(Functions.FormData("ScoreFilterType"));

            this.ExposureReportBucketSetupID = Functions.FormDataNumber("ExposureReportBucketSetupID");


            int viewOptionType = Functions.FormDataNumber("ViewOptionType"); //1==original; 

            try
            {
                /*************************************************************/
                /*  If we are testing, then set valuse */
                /*************************************************************/
                if (testingMode)
                {
                    filterG = true;
                    filterR = true;
                    filterC = true;

                    taaQuintile1Filter = true;
                    taaQuintile2Filter = true;
                    taaQuintile3Filter = true;
                    taaQuintile4Filter = true;
                    taaQuintile5Filter = true;
                    taaQuintile0Filter = true;

                    scoreQuintile1Filter = true;
                    scoreQuintile2Filter = true;
                    scoreQuintile3Filter = true;
                    scoreQuintile4Filter = true;
                    scoreQuintile5Filter = true;
                    scoreQuintile0Filter = true;
                    this.ExposureReportBucketSetupID = 1; //default
                    viewOptionType = 2;
                    scoreFilterTypeArray = Functions.Split("1");
                    callout5ptArray = Functions.Split("100+,95-99");
                    spinCountDayPartIndex = 0;

                }

                /*************************************************************/
                /*  Initialize the buckets and start from scratch */
                /*************************************************************/
                this.IntializeSpinBuckets();

                /*************************************************************/
                /*  Begin the FILTER PROCESS                                 */
                /*************************************************************/
                #region
                /* Filter out the GRC Records */
                this.FilterGRC(filterG, filterR, filterC);

                switch (viewOptionType)
                {
                    case 1: //origianl
                        #region
                        /* Filter out the song list based on the TAA Quintiles */
                        this.FilterTAAQuintile(taaQuintile1Filter, taaQuintile2Filter, taaQuintile3Filter, taaQuintile4Filter, taaQuintile5Filter, taaQuintile0Filter);

                        /* Filter out the song list based on the TAA Quintiles */

                        //This is where we need to check the scores!!!!!!!! 
                        this.FilterScoreQuintile(scoreQuintile1Filter, scoreQuintile2Filter, scoreQuintile3Filter, scoreQuintile4Filter, scoreQuintile5Filter, scoreQuintile0Filter);

                        this.FilterTAABucket(spinCountDayPartIndex, spinCountDayPartID2, testingMode);

                        if ((this.HasCallout) || (this.HasOMT))
                        {
                            this.FilterCalloutBucket(spinCountDayPartID2, testingMode);
                        }

                        this.GetGRCCountsTitles();
                        this.GetGRCCountsSpins(spinCountDayPartIndex);
                        this.GetSpinBucketCounts(spinCountDayPartID2);

                        #endregion
                        break;
                    case 2: //
                        #region

                        //before we filter get total spin counts
                        this.GetTotalSpinCounts(spinCountDayPartIndex);

                        this.ScoreFilterTypeList = new ExposureReportWeb.ScoreFilterType[scoreFilterTypeArray.Length];

                        for (int scoreFilterCounter = 0; scoreFilterCounter < scoreFilterTypeArray.Length; scoreFilterCounter++)
                        {
                            int scoreFilterType = Functions.cmm_cint(scoreFilterTypeArray[scoreFilterCounter]);
                            this.ScoreFilterTypeList[scoreFilterCounter] = new ScoreFilterType();
                            this.ScoreFilterTypeList[scoreFilterCounter].SetBucketName(cmmApp, scoreFilterType);

                            switch (scoreFilterType)
                            {
                                case 1: //Callout 5pt
                                    this.Callout5ptRangeFilter(callout5ptArray, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 2: //TAa 5pt
                                    this.TAA5ptRangeFilter(taa5ptArray, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 3: //Callout Standard
                                    CalloutRangeFilter(calloutRange, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 4: //TAa Standard
                                    TAARangeFilter(taaRange, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 5: //Callout Custom Range
                                    this.CalloutCustomRangeFilter(calloutCustomRange, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 6: //TAA Custom Range
                                    this.TAACustomRangeFilter(taaCustomRange, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                            }

                        }

                        //now that we have all the songs filtered out by the types
                        //we can do the counts
                        for (int scoreFilterCounter = 0; scoreFilterCounter < scoreFilterTypeArray.Length; scoreFilterCounter++)
                        {
                            int scoreFilterType = Functions.cmm_cint(scoreFilterTypeArray[scoreFilterCounter]);
                            switch (scoreFilterType)
                            {
                                case 1: //Callout 5pt
                                    this.Callout5ptRangeComputeCounts(callout5ptArray, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 2: //TAa 5pt
                                    this.TAA5ptRangeComputeCounts(taa5ptArray, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 3: //Callout Standard
                                    this.CalloutRangeComputeCounts(calloutRange, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 4: //TAa Standard
                                    this.TAARangeComputeCounts(taaRange, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 5: //Callout Custom Range
                                    this.CalloutCustomRangeComputCounts(calloutCustomRange, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                                case 6: //TAA Custom Range
                                    this.TAACustomRangeComputeCounts(taaCustomRange, spinCountDayPartIndex, this.ScoreFilterTypeList[scoreFilterCounter]);
                                    break;
                            }

                            this.ComputeGroupSpinPercentage(this.ScoreFilterTypeList[scoreFilterCounter]);

                        }

                        this.GetGRCCountsTitles();
                        this.GetGRCCountsSpins(spinCountDayPartIndex);
                        this.GetSpinBucketCounts(spinCountDayPartID2);

                        #endregion
                        break;
                }
                #endregion

                /*************************************************************/
                /*  Sort the report by Total Spins and then reverse the list */
                /*  This will be the initial view for the table view         */
                /*************************************************************/
                // need to find the index istead of spinCountDayPartID to sort on
                Array.Sort(this.CompleteSongList, delegate (NPG.Song x, NPG.Song y) { return x.SpinCounts[spinCountDayPartIndex].TotalSpins.CompareTo(y.SpinCounts[spinCountDayPartIndex].TotalSpins); });
                Array.Reverse(this.CompleteSongList);
            }
            catch { }

        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        /*****   Callout 5pt Range   **********/
        /***********************************************************************************************************/
        public static bool Callout5ptRangeValidate(CMM.NPG.Song song, string breakoutPoint)
        {
            int breakoutScore = song.MostRecentOverallScore;
            bool validRecord = false;
            switch (breakoutPoint)
            {
                case "100+":
                    if (breakoutScore >= 100)
                    {
                        validRecord = true;
                    }
                    break;
                case "95-99":
                    if ((breakoutScore >= 95) && (breakoutScore < 100))
                    {
                        validRecord = true;
                    }
                    break;
                case "90-94":
                    if ((breakoutScore >= 90) && (breakoutScore < 95))
                    {
                        validRecord = true;
                    }
                    break;
                case "85-89":
                    if ((breakoutScore >= 85) && (breakoutScore < 90))
                    {
                        validRecord = true;
                    }
                    break;
                case "80-84":
                    if ((breakoutScore >= 80) && (breakoutScore < 85))
                    {
                        validRecord = true;
                    }
                    break;
                case "75-79":
                    if ((breakoutScore >= 75) && (breakoutScore < 80))
                    {
                        validRecord = true;
                    }
                    break;
                case "70-74":
                    if ((breakoutScore >= 70) && (breakoutScore < 75))
                    {
                        validRecord = true;
                    }
                    break;
                case "65-69":
                    if ((breakoutScore >= 65) && (breakoutScore < 70))
                    {
                        validRecord = true;
                    }
                    break;
                case "60-64":
                    if ((breakoutScore >= 60) && (breakoutScore < 65))
                    {
                        validRecord = true;
                    }
                    break;
                case "0-59":
                    if ((breakoutScore >= 0) && (breakoutScore < 60))
                    {
                        validRecord = true;
                    }
                    break;
                case "None":
                    if (breakoutScore <= -1)
                    {
                        validRecord = true;
                    }
                    break;
            }

            return validRecord;
        }
        public void Callout5ptRangeFilter(string[] breakoutPointArray, ScoreFilterType scoreFilterType)
        {
            //setup the buckets
            #region
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[breakoutPointArray.Length];
            for (int breakoutPointCounter = 0; breakoutPointCounter < breakoutPointArray.Length; breakoutPointCounter++)
            {
                string breakoutPoint = breakoutPointArray[breakoutPointCounter];
                scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
                scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = breakoutPoint;
            }
            #endregion

            //now loop through the songs and filter out the counts
            #region
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;


                for (int breakoutPointCounter = 0; breakoutPointCounter < breakoutPointArray.Length; breakoutPointCounter++)
                {
                    string breakoutPoint = breakoutPointArray[breakoutPointCounter];
                    bool songValid = Callout5ptRangeValidate(song, breakoutPoint);

                    if (songValid)
                    {
                        song.ValidRecord = true;
                    }


                }
            }
            #endregion

            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void Callout5ptRangeComputeCounts(string[] breakoutPointArray, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            //now loop through the songs
            #region
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];

                for (int breakoutPointCounter = 0; breakoutPointCounter < breakoutPointArray.Length; breakoutPointCounter++)
                {
                    string breakoutPoint = breakoutPointArray[breakoutPointCounter];

                    bool validFilter = Callout5ptRangeValidate(song, breakoutPoint);
                    if (validFilter)
                    {
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].NumSongs++;
                        int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins; 
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].NumSpins += totalSpins;
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].AssignGRC(song, totalSpins);

                    }



                }
            }
            #endregion

        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        /*****   TAA 5pt Range   **********/
        /***********************************************************************************************************/
        public static bool TAA5ptRangeValidate(CMM.NPG.Song song, string breakoutPoint)
        {
            double taaScore = song.TAAScore;
            bool validRecord = false;
            switch (breakoutPoint)
            {
                case "10+":
                    if (taaScore >= 10)
                    {
                        validRecord = true;
                    }
                    break;
                case "9.5-9.9":
                    if ((taaScore >= 9.5) && (taaScore < 10))
                    {
                        validRecord = true;
                    }
                    break;
                case "9.0-9.4":
                    if ((taaScore >= 9.0) && (taaScore < 9.5))
                    {
                        validRecord = true;
                    }
                    break;
                case "8.5-8.9":
                    if ((taaScore >= 8.5) && (taaScore < 9.0))
                    {
                        validRecord = true;
                    }
                    break;
                case "8.0-8.4":
                    if ((taaScore >= 8.0) && (taaScore < 8.5))
                    {
                        validRecord = true;
                    }
                    break;
                case "7.5-7.9":
                    if ((taaScore >= 7.5) && (taaScore < 8.0))
                    {
                        validRecord = true;
                    }
                    break;
                case "7.0-7.4":
                    if ((taaScore >= 7.0) && (taaScore < 7.5))
                    {
                        validRecord = true;
                    }
                    break;
                case "6.5-6.9":
                    if ((taaScore >= 6.5) && (taaScore < 7.0))
                    {
                        validRecord = true;
                    }
                    break;
                case "6.0-6.4":
                    if ((taaScore >= 6.0) && (taaScore < 6.5))
                    {
                        validRecord = true;
                    }
                    break;
                case "Below 6.0":
                    if ((taaScore < 6.0) && (taaScore > 0))
                    {
                        validRecord = true;
                    }

                    break;
                case "No TAA":
                    if (taaScore <= 0)
                    {
                        validRecord = true;
                    }

                    break;
            }

            return validRecord;
        }
        public void TAA5ptRangeFilter(string[] taaBreakoutPointArray, ScoreFilterType scoreFilterType)
        {
            //setup the buckets
            #region
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[taaBreakoutPointArray.Length];
            for (int breakoutPointCounter = 0; breakoutPointCounter < taaBreakoutPointArray.Length; breakoutPointCounter++)
            {
                string breakoutPoint = taaBreakoutPointArray[breakoutPointCounter];
                scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
                scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = breakoutPoint;
            }
            #endregion

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                for (int breakoutPointCounter = 0; breakoutPointCounter < taaBreakoutPointArray.Length; breakoutPointCounter++)
                {
                    string breakoutPoint = taaBreakoutPointArray[breakoutPointCounter];
                    if (TAA5ptRangeValidate(song, breakoutPoint))
                    {
                        song.ValidRecord = true;
                    }

                }
            }
            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);

        }
        public void TAA5ptRangeComputeCounts(string[] taaBreakoutPointArray, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];

                for (int breakoutPointCounter = 0; breakoutPointCounter < taaBreakoutPointArray.Length; breakoutPointCounter++)
                {
                    string breakoutPoint = taaBreakoutPointArray[breakoutPointCounter];

                    bool validRecord = TAA5ptRangeValidate(song, breakoutPoint);

                    if (validRecord)
                    {
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].NumSongs++;
                        int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins;

                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].NumSpins += totalSpins;
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                        scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].AssignGRC(song, totalSpins);

                    }
                }


            }
        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        public void CalloutRangeFilter(string calloutRange, ScoreFilterType scoreFilterType)
        {
            //setup the buckets
            #region
            int breakoutPointCounter = 0;
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[1];
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = "Callout " + calloutRange;
            #endregion

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                int breakoutScore = song.MostRecentOverallScore;

                switch (calloutRange)
                {
                    case "90+":
                        if (breakoutScore >= 90)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "85+":
                        if (breakoutScore >= 85)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "80+":
                        if (breakoutScore >= 80)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "75+":
                        if (breakoutScore >= 75)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "70+":
                        if (breakoutScore >= 70)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "65+":
                        if (breakoutScore >= 65)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "60+":
                        if (breakoutScore >= 60)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "<60":
                        if ((breakoutScore >= 0) && (breakoutScore < 60))
                        {
                            song.ValidRecord = true;
                        }
                        break;
                }
            }
            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);

        }
        public void CalloutRangeComputeCounts(string calloutRange, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSongs++;
                int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins;

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSpins += totalSpins;
                scoreFilterType.ScoreSpinBucketVersion2[0].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                scoreFilterType.ScoreSpinBucketVersion2[0].AssignGRC(song, totalSpins);

            }
        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        public void TAARangeFilter(string taaRange, ScoreFilterType scoreFilterType)
        {
            //setup the buckets
            #region
            int breakoutPointCounter = 0;
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[1];
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = "TAA " + taaRange;
            #endregion
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                double taaScore = song.TAAScore;

                switch (taaRange)
                {
                    case "10+":
                        if (taaScore >= 10)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "9.5+":
                        if (taaScore >= 9.5)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "9.0+":
                        if (taaScore >= 9.0)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "8.5+":
                        if (taaScore >= 8.5)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "8.0+":
                        if (taaScore >= 8.0)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "7.5+":
                        if (taaScore >= 7.5)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "7.0+":
                        if (taaScore >= 7.0)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "6.5+":
                        if (taaScore >= 6.5)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "6.0+":
                        if (taaScore >= 6.0)
                        {
                            song.ValidRecord = true;
                        }
                        break;
                    case "<6.0":
                        if ((taaScore < 6.0) && (taaScore > 0))
                        {
                            song.ValidRecord = true;
                        }
                        break;


                }
            }
            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);

        }
        public void TAARangeComputeCounts(string taaRange, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                scoreFilterType.ScoreSpinBucketVersion2[0].NumSongs++;
                int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins;

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSpins += totalSpins;
                scoreFilterType.ScoreSpinBucketVersion2[0].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                scoreFilterType.ScoreSpinBucketVersion2[0].AssignGRC(song, totalSpins);
            }
        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        public void CalloutCustomRangeFilter(int calloutCustomRange, ScoreFilterType scoreFilterType)
        {
            #region
            int breakoutPointCounter = 0;
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[1];
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = "Callout >= " + calloutCustomRange.ToString();
            #endregion

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                int breakoutScore = song.MostRecentOverallScore;

                if (breakoutScore >= calloutCustomRange)
                {
                    song.ValidRecord = true;
                }
            }
            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void CalloutCustomRangeComputCounts(int calloutCustomRange, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSongs++;
                int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins;

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSpins += totalSpins;
                scoreFilterType.ScoreSpinBucketVersion2[0].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                scoreFilterType.ScoreSpinBucketVersion2[0].AssignGRC(song, totalSpins);
            }
        }
        /***********************************************************************************************************/

        /***********************************************************************************************************/
        public void TAACustomRangeFilter(double taaCustomRange, ScoreFilterType scoreFilterType)
        {
            #region
            int breakoutPointCounter = 0;
            scoreFilterType.ScoreSpinBucketVersion2 = new SpinsBucketsVersion2[1];
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter] = new SpinsBucketsVersion2();
            scoreFilterType.ScoreSpinBucketVersion2[breakoutPointCounter].BucketName = "TAA >= " + taaCustomRange.ToString();
            #endregion

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                double taaScore = song.TAAScore;

                if (taaScore >= taaCustomRange)
                {
                    song.ValidRecord = true;
                }
            }
            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void TAACustomRangeComputeCounts(double taaCustomRange, int spinCountDayPartIndex, ScoreFilterType scoreFilterType)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSongs++;
                int totalSpins = song.SpinCounts[spinCountDayPartIndex].TotalSpins;

                scoreFilterType.ScoreSpinBucketVersion2[0].NumSpins += totalSpins;
                scoreFilterType.ScoreSpinBucketVersion2[0].ComputeSpinPercentage(this.TotalSpinsForAllSongs);
                scoreFilterType.ScoreSpinBucketVersion2[0].AssignGRC(song, totalSpins);
            }
        }
        /***********************************************************************************************************/
        public void FilterGRC(bool filterG, bool filterR, bool filterC)
        {

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                if ((filterG) && (song.GRC == "G"))
                {
                    song.ValidRecord = true;
                }

                if ((filterR) && (song.GRC == "R"))
                {
                    song.ValidRecord = true;
                }

                if ((filterC) && (song.GRC == "C"))
                {
                    song.ValidRecord = true;
                }

            }


            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void FilterTAAQuintile(bool taaQuintile1Filter, bool taaQuintile2Filter, bool taaQuintile3Filter, bool taaQuintile4Filter, bool taaQuintile5Filter, bool taaQuintile0Filter)
        {

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                if ((song.TAAQuintile == 1) && (taaQuintile1Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.TAAQuintile == 2) && (taaQuintile2Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.TAAQuintile == 3) && (taaQuintile3Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.TAAQuintile == 4) && (taaQuintile4Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.TAAQuintile == 5) && (taaQuintile5Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.TAAQuintile == 0) && (taaQuintile0Filter))
                {
                    song.ValidRecord = true;
                }

            }


            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void FilterTAABucket(int spinCountDayPartIndex, int spinCountDayPartID, bool testingMode = false)
        {
            bool taaBucket1Q1 = Functions.FormDataBool("TAABucket1Q1");
            bool taaBucket1Q2 = Functions.FormDataBool("TAABucket1Q2");
            bool taaBucket1Q3 = Functions.FormDataBool("TAABucket1Q3");
            bool taaBucket1Q4 = Functions.FormDataBool("TAABucket1Q4");
            bool taaBucket1Q5 = Functions.FormDataBool("TAABucket1Q5");
            bool taaBucket1Q0 = Functions.FormDataBool("TAABucket1Q0");

            bool taaBucket2Q1 = Functions.FormDataBool("TAABucket2Q1");
            bool taaBucket2Q2 = Functions.FormDataBool("TAABucket2Q2");
            bool taaBucket2Q3 = Functions.FormDataBool("TAABucket2Q3");
            bool taaBucket2Q4 = Functions.FormDataBool("TAABucket2Q4");
            bool taaBucket2Q5 = Functions.FormDataBool("TAABucket2Q5");
            bool taaBucket2Q0 = Functions.FormDataBool("TAABucket2Q0");

            bool taaBucket3Q1 = Functions.FormDataBool("TAABucket3Q1");
            bool taaBucket3Q2 = Functions.FormDataBool("TAABucket3Q2");
            bool taaBucket3Q3 = Functions.FormDataBool("TAABucket3Q3");
            bool taaBucket3Q4 = Functions.FormDataBool("TAABucket3Q4");
            bool taaBucket3Q5 = Functions.FormDataBool("TAABucket3Q5");
            bool taaBucket3Q0 = Functions.FormDataBool("TAABucket3Q0");

            bool taaBucket4Q1 = Functions.FormDataBool("TAABucket4Q1");
            bool taaBucket4Q2 = Functions.FormDataBool("TAABucket4Q2");
            bool taaBucket4Q3 = Functions.FormDataBool("TAABucket4Q3");
            bool taaBucket4Q4 = Functions.FormDataBool("TAABucket4Q4");
            bool taaBucket4Q5 = Functions.FormDataBool("TAABucket4Q5");
            bool taaBucket4Q0 = Functions.FormDataBool("TAABucket4Q0");

            bool taaBucket5Q1 = Functions.FormDataBool("TAABucket5Q1");
            bool taaBucket5Q2 = Functions.FormDataBool("TAABucket5Q2");
            bool taaBucket5Q3 = Functions.FormDataBool("TAABucket5Q3");
            bool taaBucket5Q4 = Functions.FormDataBool("TAABucket5Q4");
            bool taaBucket5Q5 = Functions.FormDataBool("TAABucket5Q5");
            bool taaBucket5Q0 = Functions.FormDataBool("TAABucket5Q0");

            bool taaBucket6Q1 = Functions.FormDataBool("TAABucket6Q1");
            bool taaBucket6Q2 = Functions.FormDataBool("TAABucket6Q2");
            bool taaBucket6Q3 = Functions.FormDataBool("TAABucket6Q3");
            bool taaBucket6Q4 = Functions.FormDataBool("TAABucket6Q4");
            bool taaBucket6Q5 = Functions.FormDataBool("TAABucket6Q5");
            bool taaBucket6Q0 = Functions.FormDataBool("TAABucket6Q0");

            if (testingMode)
            {
                taaBucket1Q1 = true;
                taaBucket1Q2 = true;
                taaBucket1Q3 = true;
                taaBucket1Q4 = true;
                taaBucket1Q5 = true;
                taaBucket1Q0 = true;

                taaBucket2Q1 = true;
                taaBucket2Q2 = true;
                taaBucket2Q3 = true;
                taaBucket2Q4 = true;
                taaBucket2Q5 = true;
                taaBucket2Q0 = true;

                taaBucket3Q1 = true;
                taaBucket3Q2 = true;
                taaBucket3Q3 = true;
                taaBucket3Q4 = true;
                taaBucket3Q5 = true;
                taaBucket3Q0 = true;

                taaBucket4Q1 = true;
                taaBucket4Q2 = true;
                taaBucket4Q3 = true;
                taaBucket4Q4 = true;
                taaBucket4Q5 = true;
                taaBucket4Q0 = true;

                taaBucket5Q1 = true;
                taaBucket5Q2 = true;
                taaBucket5Q3 = true;
                taaBucket5Q4 = true;
                taaBucket5Q5 = true;
                taaBucket5Q0 = true;

                taaBucket6Q1 = true;
                taaBucket6Q2 = true;
                taaBucket6Q3 = true;
                taaBucket6Q4 = true;
                taaBucket6Q5 = true;
                taaBucket6Q0 = true;
            }



            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];
                npgSong.ValidRecord = false;
                int taaQuintile = npgSong.TAAQuintile;

                for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                {
                    SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];

                    if ((spinCount.SpinCountDayPartID == spinCountDayPartID))
                    {
                        //Taa Buck
                        for (int bucketCounter = 0; bucketCounter < this.TAASpinBucket.Length; bucketCounter++)
                        {
                            SpinBuckets spinBucket = this.TAASpinBucket[bucketCounter];

                            int numSpins = spinCount.TotalSpins;

                            if (numSpins >= spinBucket.MinSpins)
                            {
                                if ((spinBucket.MaxSpinBucket) || (numSpins <= spinBucket.MaxSpins))
                                {
                                    switch (taaQuintile)
                                    {
                                        case 1:
                                            if ((taaBucket1Q1) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q1) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q1) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q1) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q1) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q1) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 2:
                                            if ((taaBucket1Q2) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q2) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q2) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q2) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q2) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q2) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 3:
                                            if ((taaBucket1Q3) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q3) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q3) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q3) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q3) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q3) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 4:
                                            if ((taaBucket1Q4) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q4) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q4) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q4) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q4) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q4) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 5:
                                            if ((taaBucket1Q5) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q5) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q5) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q5) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q5) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q5) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        default:
                                            if ((taaBucket1Q0) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket2Q0) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket3Q0) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket4Q0) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket5Q0) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((taaBucket6Q0) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                    }
                                }
                            }



                        }

                    }
                }

            }


            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void FilterCalloutBucket(int spinCountDayPartID, bool testingMode = false)
        {
            bool calloutBucket1Q1 = Functions.FormDataBool("CalloutBucket1Q1");
            bool calloutBucket1Q2 = Functions.FormDataBool("CalloutBucket1Q2");
            bool calloutBucket1Q3 = Functions.FormDataBool("CalloutBucket1Q3");
            bool calloutBucket1Q4 = Functions.FormDataBool("CalloutBucket1Q4");
            bool calloutBucket1Q5 = Functions.FormDataBool("CalloutBucket1Q5");
            bool calloutBucket1Q0 = Functions.FormDataBool("CalloutBucket1Q0");

            bool calloutBucket2Q1 = Functions.FormDataBool("CalloutBucket2Q1");
            bool calloutBucket2Q2 = Functions.FormDataBool("CalloutBucket2Q2");
            bool calloutBucket2Q3 = Functions.FormDataBool("CalloutBucket2Q3");
            bool calloutBucket2Q4 = Functions.FormDataBool("CalloutBucket2Q4");
            bool calloutBucket2Q5 = Functions.FormDataBool("CalloutBucket2Q5");
            bool calloutBucket2Q0 = Functions.FormDataBool("CalloutBucket2Q0");

            bool calloutBucket3Q1 = Functions.FormDataBool("CalloutBucket3Q1");
            bool calloutBucket3Q2 = Functions.FormDataBool("CalloutBucket3Q2");
            bool calloutBucket3Q3 = Functions.FormDataBool("CalloutBucket3Q3");
            bool calloutBucket3Q4 = Functions.FormDataBool("CalloutBucket3Q4");
            bool calloutBucket3Q5 = Functions.FormDataBool("CalloutBucket3Q5");
            bool calloutBucket3Q0 = Functions.FormDataBool("CalloutBucket3Q0");

            bool calloutBucket4Q1 = Functions.FormDataBool("CalloutBucket4Q1");
            bool calloutBucket4Q2 = Functions.FormDataBool("CalloutBucket4Q2");
            bool calloutBucket4Q3 = Functions.FormDataBool("CalloutBucket4Q3");
            bool calloutBucket4Q4 = Functions.FormDataBool("CalloutBucket4Q4");
            bool calloutBucket4Q5 = Functions.FormDataBool("CalloutBucket4Q5");
            bool calloutBucket4Q0 = Functions.FormDataBool("CalloutBucket4Q0");

            bool calloutBucket5Q1 = Functions.FormDataBool("CalloutBucket5Q1");
            bool calloutBucket5Q2 = Functions.FormDataBool("CalloutBucket5Q2");
            bool calloutBucket5Q3 = Functions.FormDataBool("CalloutBucket5Q3");
            bool calloutBucket5Q4 = Functions.FormDataBool("CalloutBucket5Q4");
            bool calloutBucket5Q5 = Functions.FormDataBool("CalloutBucket5Q5");
            bool calloutBucket5Q0 = Functions.FormDataBool("CalloutBucket5Q0");

            bool calloutBucket6Q1 = Functions.FormDataBool("CalloutBucket6Q1");
            bool calloutBucket6Q2 = Functions.FormDataBool("CalloutBucket6Q2");
            bool calloutBucket6Q3 = Functions.FormDataBool("CalloutBucket6Q3");
            bool calloutBucket6Q4 = Functions.FormDataBool("CalloutBucket6Q4");
            bool calloutBucket6Q5 = Functions.FormDataBool("CalloutBucket6Q5");
            bool calloutBucket6Q0 = Functions.FormDataBool("CalloutBucket6Q0");

            if (testingMode)
            {
                calloutBucket1Q1 = true;
                calloutBucket1Q2 = true;
                calloutBucket1Q3 = true;
                calloutBucket1Q4 = true;
                calloutBucket1Q5 = true;
                calloutBucket1Q0 = true;

                calloutBucket2Q1 = true;
                calloutBucket2Q2 = true;
                calloutBucket2Q3 = true;
                calloutBucket2Q4 = true;
                calloutBucket2Q5 = true;
                calloutBucket2Q0 = true;

                calloutBucket3Q1 = true;
                calloutBucket3Q2 = true;
                calloutBucket3Q3 = true;
                calloutBucket3Q4 = true;
                calloutBucket3Q5 = true;
                calloutBucket3Q0 = true;

                calloutBucket4Q1 = true;
                calloutBucket4Q2 = true;
                calloutBucket4Q3 = true;
                calloutBucket4Q4 = true;
                calloutBucket4Q5 = true;
                calloutBucket4Q0 = true;

                calloutBucket5Q1 = true;
                calloutBucket5Q2 = true;
                calloutBucket5Q3 = true;
                calloutBucket5Q4 = true;
                calloutBucket5Q5 = true;
                calloutBucket5Q0 = true;

                calloutBucket6Q1 = true;
                calloutBucket6Q2 = true;
                calloutBucket6Q3 = true;
                calloutBucket6Q4 = true;
                calloutBucket6Q5 = true;
                calloutBucket6Q0 = true;
            }

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];
                npgSong.ValidRecord = false;

                for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
                {
                    SpinCountDayPart spinCount = npgSong.SpinCounts[spinCounter];

                    if ((spinCount.SpinCountDayPartID == spinCountDayPartID))
                    {
                        for (int bucketCounter = 0; bucketCounter < this.ScoreSpinBucket.Length; bucketCounter++)
                        {
                            SpinBuckets spinBucket = this.ScoreSpinBucket[bucketCounter];
                            int quntile = npgSong.MostRecentOverallQuintile;

                            int numSpins = spinCount.TotalSpins;
                            if (numSpins >= spinBucket.MinSpins)
                            {
                                if ((spinBucket.MaxSpinBucket) || (numSpins <= spinBucket.MaxSpins))
                                {
                                    switch (quntile)
                                    {
                                        case 1:
                                            if ((calloutBucket1Q1) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q1) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q1) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q1) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q1) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q1) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 2:
                                            if ((calloutBucket1Q2) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q2) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q2) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q2) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q2) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q2) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 3:
                                            if ((calloutBucket1Q3) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q3) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q3) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q3) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q3) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q3) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 4:
                                            if ((calloutBucket1Q4) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q4) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q4) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q4) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q4) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q4) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        case 5:
                                            if ((calloutBucket1Q5) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q5) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q5) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q5) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q5) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q5) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                        default:
                                            if ((calloutBucket1Q0) && (bucketCounter == 0))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket2Q0) && (bucketCounter == 1))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket3Q0) && (bucketCounter == 2))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket4Q0) && (bucketCounter == 3))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket5Q0) && (bucketCounter == 4))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            if ((calloutBucket6Q0) && (bucketCounter == 5))
                                            {
                                                npgSong.ValidRecord = true;
                                            }
                                            break;
                                    }
                                }
                            }

                        }
                    }
                }
            }


            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void FilterScoreQuintile(bool scoreQuintile1Filter, bool scoreQuintile2Filter, bool scoreQuintile3Filter, bool scoreQuintile4Filter, bool scoreQuintile5Filter, bool scoreQuintile0Filter)
        {
            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song song = this.CompleteSongList[songCounter];
                song.ValidRecord = false;

                if ((song.MostRecentOverallQuintile == 1) && (scoreQuintile1Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.MostRecentOverallQuintile == 2) && (scoreQuintile2Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.MostRecentOverallQuintile == 3) && (scoreQuintile3Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.MostRecentOverallQuintile == 4) && (scoreQuintile4Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.MostRecentOverallQuintile == 5) && (scoreQuintile5Filter))
                {
                    song.ValidRecord = true;
                }
                if ((song.MostRecentOverallQuintile == 0) && (scoreQuintile0Filter))
                {
                    song.ValidRecord = true;
                }
            }


            this.CompleteSongList = Array.FindAll(this.CompleteSongList, x => x.ValidRecord == true);
        }
        public void GetGRCCountsTitles()
        {
            this.grcTitleCounts = new GRCCounts();

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];
                switch (npgSong.GRC)
                {
                    case "G":
                        this.grcTitleCounts.GCount++;
                        break;
                    case "R":
                        this.grcTitleCounts.RCount++;
                        break;
                    case "C":
                        this.grcTitleCounts.CCount++;
                        break;
                    case "O":
                        this.grcTitleCounts.OCount++;
                        break;
                }
            }

            //get percentages
            this.grcTitleCounts.GPercentage = Functions.cmm_divide(this.grcTitleCounts.GCount, this.CompleteSongList.Length);
            this.grcTitleCounts.RPercentage = Functions.cmm_divide(this.grcTitleCounts.RCount, this.CompleteSongList.Length);
            this.grcTitleCounts.CPercentage = Functions.cmm_divide(this.grcTitleCounts.CCount, this.CompleteSongList.Length);
            this.grcTitleCounts.OPercentage = Functions.cmm_divide(this.grcTitleCounts.OCount, this.CompleteSongList.Length);

            //get table size
            this.grcTitleCounts.GTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcTitleCounts.GPercentage), 0));
            this.grcTitleCounts.RTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcTitleCounts.RPercentage), 0));
            this.grcTitleCounts.CTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcTitleCounts.CPercentage), 0));
            this.grcTitleCounts.OTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcTitleCounts.OPercentage), 0));



        }
        public void GetTotalSpinCounts(int spinCountDayPartIndex)
        {
            this.TotalSpinsForAllSongs = 0;

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];

                switch (npgSong.GRC)
                {
                    case "G":
                    case "R":
                    case "C":
                        int totalSpins = npgSong.SpinCounts[spinCountDayPartIndex].TotalSpins;
                        this.TotalSpinsForAllSongs += totalSpins;

                        break;
                }
            }
        }
        public void GetGRCCountsSpins(int spinCountDayPartIndex)
        {
            SpinCountDayPart[] spinCountList = SpinCountDayPart.List();

            this.grcSpinCounts = new GRCCounts();

            for (int songCounter = 0; songCounter < this.CompleteSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.CompleteSongList[songCounter];

                if (npgSong.SpinCounts[spinCountDayPartIndex] != null)
                {
                    int totalSpins = npgSong.SpinCounts[spinCountDayPartIndex].TotalSpins;
                    switch (npgSong.GRC)
                    {
                        case "G":
                            this.grcSpinCounts.GCount += totalSpins;
                            break;
                        case "R":
                            this.grcSpinCounts.RCount += totalSpins;
                            break;
                        case "C":
                            this.grcSpinCounts.CCount += totalSpins;
                            break;
                        case "O":
                            this.grcSpinCounts.OCount += totalSpins;
                            break;
                    }
                }

            }


            int grandTotalSpins = this.grcSpinCounts.GCount + this.grcSpinCounts.RCount + this.grcSpinCounts.CCount;

            //get percentages
            this.grcSpinCounts.GPercentage = Functions.cmm_divide(this.grcSpinCounts.GCount, grandTotalSpins);
            this.grcSpinCounts.RPercentage = Functions.cmm_divide(this.grcSpinCounts.RCount, grandTotalSpins);
            this.grcSpinCounts.CPercentage = Functions.cmm_divide(this.grcSpinCounts.CCount, grandTotalSpins);
            this.grcSpinCounts.OPercentage = Functions.cmm_divide(this.grcSpinCounts.OCount, grandTotalSpins);

            //get table size
            this.grcSpinCounts.GTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcSpinCounts.GPercentage), 0));
            this.grcSpinCounts.RTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcSpinCounts.RPercentage), 0));
            this.grcSpinCounts.CTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcSpinCounts.CPercentage), 0));
            this.grcSpinCounts.OTableWidth = Functions.cmm_cint(Functions.RoundDownAt5((100 * this.grcSpinCounts.OPercentage), 0));



        }
        public int ComputeTotalQuintileSpins(ExposureReportWeb.SpinBuckets[] spinBucketList, int quintile)
        {
            int totalSpins = 0;

            for (int bucketCounter = 0; bucketCounter < spinBucketList.Length; bucketCounter++)
            {
                ExposureReportWeb.SpinBuckets spinBucket = spinBucketList[bucketCounter];

                switch (quintile)
                {
                    case 1:
                        totalSpins += spinBucket.Quintile1Spins;
                        break;
                    case 2:
                        totalSpins += spinBucket.Quintile2Spins;
                        break;
                    case 3:
                        totalSpins += spinBucket.Quintile3Spins;
                        break;
                    case 4:
                        totalSpins += spinBucket.Quintile4Spins;
                        break;
                    case 5:
                        totalSpins += spinBucket.Quintile5Spins;
                        break;
                    case 0:
                        totalSpins += spinBucket.QuintileNoneSpins;
                        break;
                }


            }
            return totalSpins;
        }
        public int ComputeTotalQuintileSpinsCommercial(ExposureReportWeb.SpinBuckets[] spinBucketList, int percentage)
        {
            int totalSpins = 0;

            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 1);
            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 2);
            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 3);
            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 4);
            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 5);
            totalSpins += ComputeTotalQuintileSpins(spinBucketList, 0);

            //get the percentage like 20%
            double spinSpotTotalPercentage = Functions.cmm_divide(percentage, 100);

            //divide total spins by that remaing percentage (1 - .20) to get 80%
            spinSpotTotalPercentage = Functions.cmm_divide(totalSpins, (1 - spinSpotTotalPercentage));

            //round the number
            int spinSpotTotal = Functions.cmm_cint(Functions.RoundDownAt5(spinSpotTotalPercentage, 0));

            //subtract the number from total spins
            spinSpotTotal = spinSpotTotal - totalSpins;
            return spinSpotTotal;
        }
        public int ComputeTotalQuintileSongs(ExposureReportWeb.SpinBuckets[] spinBucketList, int quintile)
        {
            int totalSongs = 0;

            for (int bucketCounter = 0; bucketCounter < spinBucketList.Length; bucketCounter++)
            {
                ExposureReportWeb.SpinBuckets spinBucket = spinBucketList[bucketCounter];

                switch (quintile)
                {
                    case 1:
                        totalSongs += spinBucket.Quintile1Songs;
                        break;
                    case 2:
                        totalSongs += spinBucket.Quintile2Songs;
                        break;
                    case 3:
                        totalSongs += spinBucket.Quintile3Songs;
                        break;
                    case 4:
                        totalSongs += spinBucket.Quintile4Songs;
                        break;
                    case 5:
                        totalSongs += spinBucket.Quintile5Songs;
                        break;
                    case 0:
                        totalSongs += spinBucket.QuintileNoneSongs;
                        break;
                }


            }
            return totalSongs;
        }
        public void ComputeSpinBucketScorePercentages()
        {
            int totalSpins = 0;

            int quintile1Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 1);
            int quintile2Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 2);
            int quintile3Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 3);
            int quintile4Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 4);
            int quintile5Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 5);
            int quintile0Spins = this.ComputeTotalQuintileSpins(this.ScoreSpinBucket, 0);

            totalSpins = quintile1Spins + quintile2Spins + quintile3Spins + quintile4Spins + quintile5Spins + quintile0Spins;
            int quintile1Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile1Spins, totalSpins) * 100, 0));
            int quintile2Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile2Spins, totalSpins) * 100, 0));
            int quintile3Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile3Spins, totalSpins) * 100, 0));
            int quintile4Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile4Spins, totalSpins) * 100, 0));
            int quintile5Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile5Spins, totalSpins) * 100, 0));
            int quintile0Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile0Spins, totalSpins) * 100, 0));

            this.CalloutPercentageQ1 = quintile1Percentage;
            this.CalloutPercentageQ2 = quintile2Percentage;
            this.CalloutPercentageQ3 = quintile3Percentage;
            this.CalloutPercentageQ4 = quintile4Percentage;
            this.CalloutPercentageQ5 = quintile5Percentage;
            this.CalloutPercentageQ0 = quintile0Percentage;
            this.CalloutPercentageQ1and2 = quintile1Percentage + quintile2Percentage;
            this.CalloutPercentageQ1and2and3 = quintile1Percentage + quintile2Percentage + quintile3Percentage;


        }
        public void ComputeSpinBucketTAAPercentages()
        {
            int totalSpins = 0;

            int quintile1Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 1);
            int quintile2Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 2);
            int quintile3Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 3);
            int quintile4Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 4);
            int quintile5Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 5);
            int quintile0Spins = this.ComputeTotalQuintileSpins(this.TAASpinBucket, 0);

            totalSpins = quintile1Spins + quintile2Spins + quintile3Spins + quintile4Spins + quintile5Spins + quintile0Spins;
            int quintile1Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile1Spins, totalSpins) * 100, 0));
            int quintile2Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile2Spins, totalSpins) * 100, 0));
            int quintile3Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile3Spins, totalSpins) * 100, 0));
            int quintile4Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile4Spins, totalSpins) * 100, 0));
            int quintile5Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile5Spins, totalSpins) * 100, 0));
            int quintile0Percentage = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(quintile0Spins, totalSpins) * 100, 0));

            this.TAAPercentageQ1 = quintile1Percentage;
            this.TAAPercentageQ2 = quintile2Percentage;
            this.TAAPercentageQ3 = quintile3Percentage;
            this.TAAPercentageQ4 = quintile4Percentage;
            this.TAAPercentageQ5 = quintile5Percentage;
            this.TAAPercentageQ0 = quintile0Percentage;
            this.TAAPercentageQ1and2 = quintile1Percentage + quintile2Percentage;
            this.TAAPercentageQ1and2and3 = quintile1Percentage + quintile2Percentage + quintile3Percentage;


        }


        public static SpinCountDayPart WebWriteSpinCount(CMM.NPG.Song npgSong, int spinCountDayPartID)
        {
            SpinCountDayPart spinCount = new SpinCountDayPart();

            for (int spinCounter = 0; spinCounter < npgSong.SpinCounts.Length; spinCounter++)
            {
                CMM.SpinCountDayPart checkSpinCount = npgSong.SpinCounts[spinCounter];

                if ((checkSpinCount.SpinCountDayPartID == spinCountDayPartID))
                {
                    return checkSpinCount;
                }
            }

            return spinCount;

        }

        /*************************************************************************/
        /*                          ACCESS                                       */
        /*************************************************************************/
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportWeb.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion


            #region

            if (personnel.GlobalAccess)
            {
                return true;
            }

            if (personnel.ExposureReportWebAllAccess)
            {
                return true;
            }

            if (personnel.ExposureReportWebAccess)
            {
                return true;
            }
            #endregion
            return false;

        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "ExposureReportWeb.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ExposureReport_Process";
                data.AddParam("@Type", "exposure-report-web-available-stations");
                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public static CMM.Station[] StationPermissionList(Personnel personnel, bool showAllStations)
        {
            //first get a list of available stations for that product line
            CMM.Station[] productStationList = FullStationList();

            if (!showAllStations)
            {
                //now filter out the stations that the user has access to from the list of available stations
                productStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.ExposureReportWebAllAccess);
            }


            //return the list
            return productStationList;
        }
        public static CMM.Format[] FormatPermissionList(Personnel personnel, bool showAllStations)
        {
            CMM.Station[] stationList = StationPermissionList(personnel, showAllStations);
            CMM.Format[] formatList = CMM.Format.ListFromStationList(stationList);


            return formatList;

        }
        /*************************************************************************/

        /*************************************************************************/
        /*                             SUMMARY    (writen to web page            */
        /*************************************************************************/
        public string SummaryStation()
        {
            string summaryStation = "";
            CMM.Station cmmStation = new CMM.Station(this.StationID);
            CMM.Format format = new Format(cmmStation.FormatID);
            CMM.Market market = new Market(cmmStation.MarketID);

            summaryStation = "<h1>" + cmmStation.StationName + "</h1>";

            return summaryStation;
        }
        public static string SummaryResearchImplentationDate(CMM.Station cmmStation)
        {
            string summaryResearchImplentationDate = "";
            int implementationDayOfTheWeek = GetImplementationDayOfWeek(cmmStation);

            string dayOfWeek = Functions.GetDayOfWeekName(implementationDayOfTheWeek);

            summaryResearchImplentationDate = dayOfWeek;
            if (string.IsNullOrEmpty(summaryResearchImplentationDate))
            {
                summaryResearchImplentationDate = "N/A (Default To Monday)";
            }


            return summaryResearchImplentationDate;
        }
        public string SummaryCalloutProjectDate()
        {
            string summaryCalloutProjectDate = "";
            CMM.Project cmmProject = new Project(this.ProjectID);
            string testDate = CMM.Functions.cmm_date(cmmProject.TestDate);

            summaryCalloutProjectDate = testDate;

            if (string.IsNullOrEmpty(summaryCalloutProjectDate))
            {
                summaryCalloutProjectDate = "N/A";
            }

            return summaryCalloutProjectDate;

        }
        public string SummaryOMTProjectDate()
        {
            string summaryCalloutProjectDate = "";
            CMM.Project cmmProject = new Project(this.LastOMTProjectID);
            string testDate = CMM.Functions.cmm_date(cmmProject.TestDate);

            summaryCalloutProjectDate = testDate;

            if (string.IsNullOrEmpty(summaryCalloutProjectDate))
            {
                summaryCalloutProjectDate = "N/A";
            }

            return summaryCalloutProjectDate;

        }
        public static string SummarySpinsDateRange(string startDate, string endDate)
        {
            string summarySpinsDateRange = "";

            if (string.IsNullOrEmpty(startDate))
            {
                summarySpinsDateRange = "N/A";
            }
            else
            {
                summarySpinsDateRange = startDate + "-" + endDate;

            }


            return summarySpinsDateRange;

        }
        public string SummaryImplementationDateRange(CMM.Station cmmStation, string checkDate)
        {
            string implementationRange = "N/A";

            string implementationStartDate = GetImplementationStartDate(cmmStation, checkDate);
            string implmentationEndDate = "";

            bool implmentationValid = IsImplmentationDateValid(implementationStartDate);
            if (implmentationValid)
            {
                implmentationEndDate = GetImplementationEndDate(implementationStartDate);
            }

            if (!string.IsNullOrEmpty(implementationStartDate))
            {
                implementationRange = implementationStartDate + "-" + implmentationEndDate;
            }

            return implementationRange;
        }
        public string SummaryImplementationDateRangeTAA()
        {
            string implementationRange = "";

            CMM.Station cmmStation = new CMM.Station(this.StationID);
            string taaDate = CMM.Functions.cmm_date(this.TAADate);
            implementationRange = SummaryImplementationDateRange(cmmStation, taaDate);
            return implementationRange;

        }
        public string SummaryImplementationDateRangeCallout()
        {
            string implementationRange = "";

            CMM.Station cmmStation = new CMM.Station(this.StationID);
            CMM.Project project = new Project(this.ProjectID);
            string testDate = CMM.Functions.cmm_date(project.TestDate);

            implementationRange = SummaryImplementationDateRange(cmmStation, testDate);

            return implementationRange;

        }
        public string SummaryBreakout()
        {
            string summaryBreakout = "";

            CMM.Breakout breakout = new Breakout(this.BreakoutID);
            string breakoutScaleName = BreakoutScaleName.GetBreakoutScaleName(this.BreakoutScaleNameID);

            summaryBreakout = breakout.BreakoutName + "-" + breakoutScaleName;
            return summaryBreakout;

        }
        public string SummaryBreakout(int breakoutID, int breakoutScaleNameID)
        {
            string summaryBreakout = "";

            CMM.Breakout breakout = new Breakout(breakoutID);
            string breakoutScaleName = BreakoutScaleName.GetBreakoutScaleName(breakoutScaleNameID);

            summaryBreakout = breakout.BreakoutName + "-" + breakoutScaleName;
            return summaryBreakout;

        }
        public string DELETE_SummarySpinBucket(int spinCountCountDayPartID)
        {
            /*Delete function*/
            string summarySpinBucket = "N/A";
            CMM.SpinCountDayPart spinCountDayPart = new SpinCountDayPart(spinCountCountDayPartID);

            if (spinCountDayPart.SpinCountDayPartID > 0)
            {
                summarySpinBucket = spinCountDayPart.SpinCountDayPartName;
            }






            return summarySpinBucket;

        }
        public string SummaryGRC()
        {
            string summaryGRC = "";

            int filterG = Functions.FormDataNumber("FilterG");
            int filterR = Functions.FormDataNumber("FilterR");
            int filterC = Functions.FormDataNumber("FilterC");

            if (filterG == 2)
            {
                summaryGRC = "Gold Only";
                return summaryGRC;
            }

            if (filterR == 2)
            {
                summaryGRC = "Recurrent Only";
                return summaryGRC;
            }

            if (filterC == 2)
            {
                summaryGRC = "Current Only";
                return summaryGRC;
            }

            summaryGRC = "All";
            return summaryGRC;

        }
        public string SummaryTAAScore()
        {
            string summaryTAAScore = "";

            int taaQuintile1Filter = Functions.FormDataNumber("TAAQuintile1");
            int taaQuintile2Filter = Functions.FormDataNumber("TAAQuintile2");
            int taaQuintile3Filter = Functions.FormDataNumber("TAAQuintile3");
            int taaQuintile4Filter = Functions.FormDataNumber("TAAQuintile4");
            int taaQuintile5Filter = Functions.FormDataNumber("TAAQuintile5");
            int taaQuintile0Filter = Functions.FormDataNumber("TAAQuintile0");

            if (taaQuintile1Filter == 2)
            {
                summaryTAAScore = "Q1 Only";
                return summaryTAAScore;
            }

            if (taaQuintile2Filter == 2)
            {
                summaryTAAScore = "Q2 Only";
                return summaryTAAScore;
            }

            if (taaQuintile3Filter == 2)
            {
                summaryTAAScore = "Q3 Only";
                return summaryTAAScore;
            }

            if (taaQuintile4Filter == 2)
            {
                summaryTAAScore = "Q4 Only";
                return summaryTAAScore;
            }

            if (taaQuintile5Filter == 2)
            {
                summaryTAAScore = "Q5 Only";
                return summaryTAAScore;
            }

            if (taaQuintile0Filter == 2)
            {
                summaryTAAScore = "No Quinitle";
                return summaryTAAScore;
            }

            summaryTAAScore = "N/A";
            return summaryTAAScore;

        }
        public string SummaryCalloutScore()
        {
            string summaryCalloutScore = "";

            int scoreQuintile1Filter = Functions.FormDataNumber("ScoreQuintile1");
            int scoreQuintile2Filter = Functions.FormDataNumber("ScoreQuintile2");
            int scoreQuintile3Filter = Functions.FormDataNumber("ScoreQuintile3");
            int scoreQuintile4Filter = Functions.FormDataNumber("ScoreQuintile4");
            int scoreQuintile5Filter = Functions.FormDataNumber("ScoreQuintile5");
            int scoreQuintile0Filter = Functions.FormDataNumber("ScoreQuintile0");

            if (scoreQuintile1Filter == 2)
            {
                summaryCalloutScore = "Q1 Only";
                return summaryCalloutScore;
            }

            if (scoreQuintile2Filter == 2)
            {
                summaryCalloutScore = "Q2 Only";
                return summaryCalloutScore;
            }

            if (scoreQuintile3Filter == 2)
            {
                summaryCalloutScore = "Q3 Only";
                return summaryCalloutScore;
            }

            if (scoreQuintile4Filter == 2)
            {
                summaryCalloutScore = "Q4 Only";
                return summaryCalloutScore;
            }

            if (scoreQuintile5Filter == 2)
            {
                summaryCalloutScore = "Q5 Only";
                return summaryCalloutScore;
            }

            if (scoreQuintile0Filter == 2)
            {
                summaryCalloutScore = "No Quinitle";
                return summaryCalloutScore;
            }

            summaryCalloutScore = "N/A";
            return summaryCalloutScore;

        }
        public string SummaryTAADate()
        {
            string summaryTAADate = CMM.Functions.cmm_date(this.TAADate);
            return summaryTAADate;
        }
        public string SummaryTAABucket()
        {
            string summaryBucket = "";

            int bucket1Q1 = Functions.FormDataNumber("TAABucket1Q1");
            int bucket1Q2 = Functions.FormDataNumber("TAABucket1Q2");
            int bucket1Q3 = Functions.FormDataNumber("TAABucket1Q3");
            int bucket1Q4 = Functions.FormDataNumber("TAABucket1Q4");
            int bucket1Q5 = Functions.FormDataNumber("TAABucket1Q5");
            int bucket1Q0 = Functions.FormDataNumber("TAABucket1Q0");

            int bucket2Q1 = Functions.FormDataNumber("TAABucket2Q1");
            int bucket2Q2 = Functions.FormDataNumber("TAABucket2Q2");
            int bucket2Q3 = Functions.FormDataNumber("TAABucket2Q3");
            int bucket2Q4 = Functions.FormDataNumber("TAABucket2Q4");
            int bucket2Q5 = Functions.FormDataNumber("TAABucket2Q5");
            int bucket2Q0 = Functions.FormDataNumber("TAABucket2Q0");

            int bucket3Q1 = Functions.FormDataNumber("TAABucket3Q1");
            int bucket3Q2 = Functions.FormDataNumber("TAABucket3Q2");
            int bucket3Q3 = Functions.FormDataNumber("TAABucket3Q3");
            int bucket3Q4 = Functions.FormDataNumber("TAABucket3Q4");
            int bucket3Q5 = Functions.FormDataNumber("TAABucket3Q5");
            int bucket3Q0 = Functions.FormDataNumber("TAABucket3Q0");

            int bucket4Q1 = Functions.FormDataNumber("TAABucket4Q1");
            int bucket4Q2 = Functions.FormDataNumber("TAABucket4Q2");
            int bucket4Q3 = Functions.FormDataNumber("TAABucket4Q3");
            int bucket4Q4 = Functions.FormDataNumber("TAABucket4Q4");
            int bucket4Q5 = Functions.FormDataNumber("TAABucket4Q5");
            int bucket4Q0 = Functions.FormDataNumber("TAABucket4Q0");

            int bucket5Q1 = Functions.FormDataNumber("TAABucket5Q1");
            int bucket5Q2 = Functions.FormDataNumber("TAABucket5Q2");
            int bucket5Q3 = Functions.FormDataNumber("TAABucket5Q3");
            int bucket5Q4 = Functions.FormDataNumber("TAABucket5Q4");
            int bucket5Q5 = Functions.FormDataNumber("TAABucket5Q5");
            int bucket5Q0 = Functions.FormDataNumber("TAABucket5Q0");

            //Bucket 1
            #region
            if (bucket1Q1 == 2)
            {
                summaryBucket = "Bucket 1 - Q1";
                return summaryBucket;
            }
            if (bucket1Q2 == 2)
            {
                summaryBucket = "Bucket 1 - Q2";
                return summaryBucket;
            }
            if (bucket1Q3 == 2)
            {
                summaryBucket = "Bucket 1 - Q3";
                return summaryBucket;
            }
            if (bucket1Q4 == 2)
            {
                summaryBucket = "Bucket 1 - Q4";
                return summaryBucket;
            }
            if (bucket1Q5 == 2)
            {
                summaryBucket = "Bucket 1 - Q5";
                return summaryBucket;
            }
            if (bucket1Q0 == 2)
            {
                summaryBucket = "Bucket 1 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 2
            #region
            if (bucket2Q1 == 2)
            {
                summaryBucket = "Bucket 2 - Q1";
                return summaryBucket;
            }
            if (bucket2Q2 == 2)
            {
                summaryBucket = "Bucket 2 - Q2";
                return summaryBucket;
            }
            if (bucket2Q3 == 2)
            {
                summaryBucket = "Bucket 2 - Q3";
                return summaryBucket;
            }
            if (bucket2Q4 == 2)
            {
                summaryBucket = "Bucket 2 - Q4";
                return summaryBucket;
            }
            if (bucket2Q5 == 2)
            {
                summaryBucket = "Bucket 2 - Q5";
                return summaryBucket;
            }
            if (bucket2Q0 == 2)
            {
                summaryBucket = "Bucket 2 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 3
            #region
            if (bucket3Q1 == 2)
            {
                summaryBucket = "Bucket 3 - Q1";
                return summaryBucket;
            }
            if (bucket3Q2 == 2)
            {
                summaryBucket = "Bucket 3 - Q2";
                return summaryBucket;
            }
            if (bucket3Q3 == 2)
            {
                summaryBucket = "Bucket 3 - Q3";
                return summaryBucket;
            }
            if (bucket3Q4 == 2)
            {
                summaryBucket = "Bucket 3 - Q4";
                return summaryBucket;
            }
            if (bucket3Q5 == 2)
            {
                summaryBucket = "Bucket 3 - Q5";
                return summaryBucket;
            }
            if (bucket3Q0 == 2)
            {
                summaryBucket = "Bucket 3 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 4
            #region
            if (bucket4Q1 == 2)
            {
                summaryBucket = "Bucket 4 - Q1";
                return summaryBucket;
            }
            if (bucket4Q2 == 2)
            {
                summaryBucket = "Bucket 4 - Q2";
                return summaryBucket;
            }
            if (bucket4Q3 == 2)
            {
                summaryBucket = "Bucket 4 - Q3";
                return summaryBucket;
            }
            if (bucket4Q4 == 2)
            {
                summaryBucket = "Bucket 4 - Q4";
                return summaryBucket;
            }
            if (bucket4Q5 == 2)
            {
                summaryBucket = "Bucket 4 - Q5";
                return summaryBucket;
            }
            if (bucket4Q0 == 2)
            {
                summaryBucket = "Bucket 4 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //bucket 5
            #region
            if (bucket5Q1 == 2)
            {
                summaryBucket = "Bucket 5 - Q1";
                return summaryBucket;
            }
            if (bucket5Q2 == 2)
            {
                summaryBucket = "Bucket 5 - Q2";
                return summaryBucket;
            }
            if (bucket5Q3 == 2)
            {
                summaryBucket = "Bucket 5 - Q3";
                return summaryBucket;
            }
            if (bucket5Q4 == 2)
            {
                summaryBucket = "Bucket 5 - Q4";
                return summaryBucket;
            }
            if (bucket5Q5 == 2)
            {
                summaryBucket = "Bucket 5 - Q5";
                return summaryBucket;
            }
            if (bucket5Q0 == 2)
            {
                summaryBucket = "Bucket 4 - No Quintile";
                return summaryBucket;
            }
            #endregion



            summaryBucket = "N/A";
            return summaryBucket;

        }
        public string SummaryCalloutBucket()
        {
            string summaryBucket = "";

            int bucket1Q1 = Functions.FormDataNumber("CalloutBucket1Q1");
            int bucket1Q2 = Functions.FormDataNumber("CalloutBucket1Q2");
            int bucket1Q3 = Functions.FormDataNumber("CalloutBucket1Q3");
            int bucket1Q4 = Functions.FormDataNumber("CalloutBucket1Q4");
            int bucket1Q5 = Functions.FormDataNumber("CalloutBucket1Q5");
            int bucket1Q0 = Functions.FormDataNumber("CalloutBucket1Q0");

            int bucket2Q1 = Functions.FormDataNumber("CalloutBucket2Q1");
            int bucket2Q2 = Functions.FormDataNumber("CalloutBucket2Q2");
            int bucket2Q3 = Functions.FormDataNumber("CalloutBucket2Q3");
            int bucket2Q4 = Functions.FormDataNumber("CalloutBucket2Q4");
            int bucket2Q5 = Functions.FormDataNumber("CalloutBucket2Q5");
            int bucket2Q0 = Functions.FormDataNumber("CalloutBucket2Q0");

            int bucket3Q1 = Functions.FormDataNumber("CalloutBucket3Q1");
            int bucket3Q2 = Functions.FormDataNumber("CalloutBucket3Q2");
            int bucket3Q3 = Functions.FormDataNumber("CalloutBucket3Q3");
            int bucket3Q4 = Functions.FormDataNumber("CalloutBucket3Q4");
            int bucket3Q5 = Functions.FormDataNumber("CalloutBucket3Q5");
            int bucket3Q0 = Functions.FormDataNumber("CalloutBucket3Q0");

            int bucket4Q1 = Functions.FormDataNumber("CalloutBucket4Q1");
            int bucket4Q2 = Functions.FormDataNumber("CalloutBucket4Q2");
            int bucket4Q3 = Functions.FormDataNumber("CalloutBucket4Q3");
            int bucket4Q4 = Functions.FormDataNumber("CalloutBucket4Q4");
            int bucket4Q5 = Functions.FormDataNumber("CalloutBucket4Q5");
            int bucket4Q0 = Functions.FormDataNumber("CalloutBucket4Q0");

            int bucket5Q1 = Functions.FormDataNumber("CalloutBucket5Q1");
            int bucket5Q2 = Functions.FormDataNumber("CalloutBucket5Q2");
            int bucket5Q3 = Functions.FormDataNumber("CalloutBucket5Q3");
            int bucket5Q4 = Functions.FormDataNumber("CalloutBucket5Q4");
            int bucket5Q5 = Functions.FormDataNumber("CalloutBucket5Q5");
            int bucket5Q0 = Functions.FormDataNumber("CalloutBucket5Q0");

            //Bucket 1
            #region
            if (bucket1Q1 == 2)
            {
                summaryBucket = "Bucket 1 - Q1";
                return summaryBucket;
            }
            if (bucket1Q2 == 2)
            {
                summaryBucket = "Bucket 1 - Q2";
                return summaryBucket;
            }
            if (bucket1Q3 == 2)
            {
                summaryBucket = "Bucket 1 - Q3";
                return summaryBucket;
            }
            if (bucket1Q4 == 2)
            {
                summaryBucket = "Bucket 1 - Q4";
                return summaryBucket;
            }
            if (bucket1Q5 == 2)
            {
                summaryBucket = "Bucket 1 - Q5";
                return summaryBucket;
            }
            if (bucket1Q0 == 2)
            {
                summaryBucket = "Bucket 1 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 2
            #region
            if (bucket2Q1 == 2)
            {
                summaryBucket = "Bucket 2 - Q1";
                return summaryBucket;
            }
            if (bucket2Q2 == 2)
            {
                summaryBucket = "Bucket 2 - Q2";
                return summaryBucket;
            }
            if (bucket2Q3 == 2)
            {
                summaryBucket = "Bucket 2 - Q3";
                return summaryBucket;
            }
            if (bucket2Q4 == 2)
            {
                summaryBucket = "Bucket 2 - Q4";
                return summaryBucket;
            }
            if (bucket2Q5 == 2)
            {
                summaryBucket = "Bucket 2 - Q5";
                return summaryBucket;
            }
            if (bucket2Q0 == 2)
            {
                summaryBucket = "Bucket 2 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 3
            #region
            if (bucket3Q1 == 2)
            {
                summaryBucket = "Bucket 3 - Q1";
                return summaryBucket;
            }
            if (bucket3Q2 == 2)
            {
                summaryBucket = "Bucket 3 - Q2";
                return summaryBucket;
            }
            if (bucket3Q3 == 2)
            {
                summaryBucket = "Bucket 3 - Q3";
                return summaryBucket;
            }
            if (bucket3Q4 == 2)
            {
                summaryBucket = "Bucket 3 - Q4";
                return summaryBucket;
            }
            if (bucket3Q5 == 2)
            {
                summaryBucket = "Bucket 3 - Q5";
                return summaryBucket;
            }
            if (bucket3Q0 == 2)
            {
                summaryBucket = "Bucket 3 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //Bucket 4
            #region
            if (bucket4Q1 == 2)
            {
                summaryBucket = "Bucket 4 - Q1";
                return summaryBucket;
            }
            if (bucket4Q2 == 2)
            {
                summaryBucket = "Bucket 4 - Q2";
                return summaryBucket;
            }
            if (bucket4Q3 == 2)
            {
                summaryBucket = "Bucket 4 - Q3";
                return summaryBucket;
            }
            if (bucket4Q4 == 2)
            {
                summaryBucket = "Bucket 4 - Q4";
                return summaryBucket;
            }
            if (bucket4Q5 == 2)
            {
                summaryBucket = "Bucket 4 - Q5";
                return summaryBucket;
            }
            if (bucket4Q0 == 2)
            {
                summaryBucket = "Bucket 4 - No Quintile";
                return summaryBucket;
            }
            #endregion

            //bucket 5
            #region
            if (bucket5Q1 == 2)
            {
                summaryBucket = "Bucket 5 - Q1";
                return summaryBucket;
            }
            if (bucket5Q2 == 2)
            {
                summaryBucket = "Bucket 5 - Q2";
                return summaryBucket;
            }
            if (bucket5Q3 == 2)
            {
                summaryBucket = "Bucket 5 - Q3";
                return summaryBucket;
            }
            if (bucket5Q4 == 2)
            {
                summaryBucket = "Bucket 5 - Q4";
                return summaryBucket;
            }
            if (bucket5Q5 == 2)
            {
                summaryBucket = "Bucket 5 - Q5";
                return summaryBucket;
            }
            if (bucket5Q0 == 2)
            {
                summaryBucket = "Bucket 4 - No Quintile";
                return summaryBucket;
            }
            #endregion



            summaryBucket = "N/A";
            return summaryBucket;

        }
        /*************************************************************************/

        /*************************************************************************/
        /*                              Excel Options                            */
        /*************************************************************************/
        public static int CreateExcelFileWebTable(CMM.ExposureReportWeb reportWeb, string timeStamp, int personnelID, int spinCountDayPartID, CMM.Station[] competitorStationList)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportWeb.CriticalMassMediaAppID);
            int stepNumber = 0;
            int worksheetNumber = -1;
            try
            {

                stepNumber = 1;
                SpinCountDayPart[] spinCountList = CMM.SpinCountDayPart.List();
                int columnIndex = -1;
                SpinCountDayPart spinCountDayPart = new SpinCountDayPart(spinCountDayPartID);

                stepNumber = 2;
                CMM.Station cmmStation = new CMM.Station(reportWeb.StationID);
                string dateTimeStamp = Functions.DateTimeStamp(true);
                string fileName = cmmStation.StationName + " Exposure_" + dateTimeStamp + ".xlsx";
                string folderName = ProcessingFolder(personnelID);
                string fullFileName = folderName + fileName;

                stepNumber = 3;
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFileName, false);
                cmmExcelFile.FreezeHeader();

                stepNumber = 4;
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                worksheetNumber++;
                downloadLog.FileName = fileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                //add headers
                stepNumber = 4;
                #region
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Rank", "Rank");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "MBSID");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "Title");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "Year");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "CRG", "crg");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA\nScore", "title", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "TAA\nDate", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Score\nUsed", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Score\nUsed\nDate", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Callout\nMost\nRecent\nScore", "", 70);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Callout\nDate\nUsed", "", 70);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "OMT\nMost\nRecent\nScore", "", 70);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "OMT\nDate\nUsed", "", 70);

                string spinCountName = CMM.Functions.cmm_replace(spinCountDayPart.SpinCountDayPartName, " ", "\n");
                string stationSpinCountName = spinCountName;

                string spinsToDateHeader = "Spins\nTo Date";
                string spinsToDateLastUpdateHeader = "Last Spins\nUpdated";
                string stationSpinsToDateHeader = spinsToDateHeader;
                string stationSpinsLastUpdateHeader = spinsToDateLastUpdateHeader;

                if (competitorStationList != null)
                {
                    if (competitorStationList.Length > 0)
                    {
                        stationSpinCountName = cmmStation.StationName + "\n" + spinCountName;
                        stationSpinsToDateHeader = cmmStation.StationName + "\n" + stationSpinsToDateHeader;
                        stationSpinsLastUpdateHeader = cmmStation.StationName + "\n" + spinsToDateLastUpdateHeader;
                    }
                }


                columnIndex++;
                cmmExcelFile.WriteCellHeader(columnIndex, stationSpinCountName, "score", 70);

                columnIndex++;
                cmmExcelFile.WriteCellHeader(columnIndex, stationSpinsToDateHeader, "score", 70);

                columnIndex++;
                cmmExcelFile.WriteCellHeader(columnIndex, stationSpinsLastUpdateHeader, "score", 70);

                if (competitorStationList != null)
                {
                    for (int stationCounter = 0; stationCounter < competitorStationList.Length; stationCounter++)
                    {
                        CMM.Station competitorStation = competitorStationList[stationCounter];

                        stationSpinCountName = competitorStation.StationName + "\n" + spinCountName;
                        stationSpinsToDateHeader = competitorStation.StationName + "\n" + spinsToDateHeader;
                        stationSpinsLastUpdateHeader = competitorStation.StationName + "\n" + spinsToDateLastUpdateHeader;

                        columnIndex++;
                        cmmExcelFile.WriteCellHeader(columnIndex, stationSpinCountName, "score", 70);

                        columnIndex++;
                        cmmExcelFile.WriteCellHeader(columnIndex, stationSpinsToDateHeader, "score", 70);

                        columnIndex++;
                        cmmExcelFile.WriteCellHeader(columnIndex, stationSpinsLastUpdateHeader, "score", 70);

                    }

                }

                #endregion

                //now write out the data
                int rowIndex = 0;
                for (int songCounter = 0; songCounter < reportWeb.CompleteSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = reportWeb.CompleteSongList[songCounter];

                    npgSong.LoadSongInformation();
                    CMM.Song songInformation = npgSong.SongInformation;
                    CMM.Artist artistInformation = songInformation.ArtistInformation;

                    //new row
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rowIndex, "rank");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.MediabaseSongID, "mbsid");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistInformation.ArtistName, "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, songInformation.SongTitle, "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, songInformation.SongYear, "year");


                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.GRC, "crg");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, npgSong.TAAScore, npgSong.TAAStyleName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(npgSong.TAADate), "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, npgSong.MostRecentOverallScore, npgSong.MostRecentOverallStyleName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.MostRecentOverallScoreDate, "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, npgSong.MostRecentCalloutScore, npgSong.MostRecentCalloutStyleName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.MostRecentCalloutDate, "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, npgSong.MostRecentOMTScore, npgSong.MostRecentOMTStyleName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.MostRecentOMTDate, "date");


                    SpinCountDayPart findSpinCount = CMM.ExposureReportWeb.WebWriteSpinCount(npgSong, spinCountDayPart.SpinCountDayPartID);
                    string qunitileStyle = findSpinCount.QuintileStyle;
                    if (!findSpinCount.ExposureColorQuintile)
                    {
                        qunitileStyle = "";
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, findSpinCount.TotalSpins, "number", qunitileStyle);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SpinsToDate, "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(npgSong.LastMonitoredDate), "date");

                    if (competitorStationList != null)
                    {
                        for (int stationCounter = 0; stationCounter < competitorStationList.Length; stationCounter++)
                        {
                            CMM.Station competitorStation = competitorStationList[stationCounter];

                            CMM.NPG.Song[] competitorSongList = competitorStation.SongList;
                            CMM.NPG.Song competitorSong = CMM.NPG.Song.FindByMediabaseSongID(competitorSongList, npgSong.MediabaseSongID);

                            SpinCountDayPart competitorFindSpinCount = CMM.ExposureReportWeb.WebWriteSpinCount(competitorSong, spinCountDayPartID);

                            qunitileStyle = competitorFindSpinCount.QuintileStyle;
                            if (!competitorFindSpinCount.ExposureColorQuintile)
                            {
                                qunitileStyle = "";
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorFindSpinCount.TotalSpins, "number", qunitileStyle);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, competitorSong.SpinsToDate, "number");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(competitorSong.LastMonitoredDate), "date");

                        }

                    }
                }




                for (int scoreTypeCounter = 0; scoreTypeCounter < reportWeb.ScoreFilterTypeList.Length; scoreTypeCounter++)
                {
                    CMM.ExposureReportWeb.ScoreFilterType scoreFilterType = reportWeb.ScoreFilterTypeList[scoreTypeCounter];

                    int totalSongs = 0; //reset
                    int totalSpins = 0; //reset

                    int totalSongs_G = 0;
                    int totalSpins_G = 0;

                    int totalSongs_R = 0;
                    int totalSpins_R = 0;

                    int totalSongs_C = 0;
                    int totalSpins_C = 0;

                    int totalSongs_X = 0;
                    int totalSpins_X = 0;

                    double totalPercentage = 0;


                    worksheetNumber++; //increment to create new sheet
                    string tabName = scoreFilterType.BucketName;
                    int endStringLcation = CMM.Functions.FindStringLocation(tabName, "</span>");
                    int tabLength = tabName.Length;
                    int totalString = endStringLcation + 7;
                    tabName = CMM.Functions.cmm_right(tabName, tabLength - totalString);
                    tabName = Functions.cmm_replace(tabName, "/", " ");

                    cmmExcelFile.NewWorkSheet(worksheetNumber, tabName);
                    rowIndex = 0;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Group", "Group");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "#\nSongs", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "#\nSpins", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "% of Total\nSpins", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "C\nSpins", "number");
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "C\nSongs", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "R\nSpins", "number");
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "R\nSongs", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "G\nSpins", "number");
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "G\nSongs", "number");


                    for (int counter = 0; counter < scoreFilterType.ScoreSpinBucketVersion2.Length; counter++)
                    {
                        CMM.ExposureReportWeb.SpinsBucketsVersion2 bucketVersion2 = scoreFilterType.ScoreSpinBucketVersion2[counter];
                        totalSongs += bucketVersion2.NumSongs;
                        totalSpins += bucketVersion2.NumSpins;
                        totalPercentage += bucketVersion2.PercentTotalSpins;

                        totalSongs_G += bucketVersion2.NumSongs_G;
                        totalSpins_G += bucketVersion2.NumSpins_G;

                        totalSongs_R += bucketVersion2.NumSongs_R;
                        totalSpins_R += bucketVersion2.NumSpins_R;

                        totalSongs_C += bucketVersion2.NumSongs_C;
                        totalSpins_C += bucketVersion2.NumSpins_C;

                        totalSongs_X += bucketVersion2.NumSongs_X;
                        totalSpins_X += bucketVersion2.NumSpins_X;


                        double spotPercentageToolTip = totalPercentage * .8;
                        string totalSpinToolTip = "Total: " + CMM.Functions.cmm_percentage(totalPercentage, 1) + "\nAdjusted: " + CMM.Functions.cmm_percentage(spotPercentageToolTip, 1);

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.BucketName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSongs, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSpins, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.PercentTotalSpins, "percent-one-decimal");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSpins_C, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSongs_C, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSpins_R, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSongs_R, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSpins_G, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, bucketVersion2.NumSongs_G, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    }
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "TOTAL");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSongs, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpins, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalPercentage, "percent-one-decimal");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpins_C, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSongs_C, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpins_R, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSongs_R, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpins_G, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSongs_G, "number");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 55);

                }
                cmmExcelFile.Save();


                return downloadLog.PersonnelFileDownloadID;
            }
            catch (Exception ex)
            {
                CMM.Functions.cmm_write("Error at Step Number #" + stepNumber);
                CMM.Functions.cmm_write("Message: " + ex.Message);

            }

            return 0;
        }
        /*************************************************************************/


        public static void DebugTesting()
        {
            CMM.ExposureReportWeb reportWeb = new CMM.ExposureReportWeb();

            reportWeb.StationID = 2635;
            reportWeb.ProjectID = 0;
            reportWeb.BreakoutID = 1;
            reportWeb.BreakoutScaleNameID = 7;
            reportWeb.PersonnelID = 36353;
            reportWeb.ExposureReportBucketSetupID = 1;
            reportWeb.GetInitialData();
        }
        public static void DebugTestingFilterTable()
        {
            string timeStamp = "202011170813";
            int personneLID = 36353;
            ExposureReportWeb reportWeb = CMM.ExposureReportWeb.Deserialize(timeStamp, personneLID);
            reportWeb.FilterTable(true);
        }

        /*************************************************************************/
        /*                              OTHER CLASSES                            */
        /*************************************************************************/
        public class GRCCounts
        {

            public int GCount = 0;
            public double GPercentage = 0;
            public int GTableWidth = 0;

            public int RCount = 0;
            public double RPercentage = 0;
            public int RTableWidth = 0;

            public int CCount = 0;
            public double CPercentage = 0;
            public int CTableWidth = 0;

            public int OCount = 0;
            public double OPercentage = 0;
            public int OTableWidth = 0;


            public GRCCounts()
            {

            }
        }
        public class SpinBuckets
        {
            public string BucketName = "";
            public int MinSpins = 0;
            public int MaxSpins = 0;
            public bool MaxSpinBucket = false;
            public int Quintile1Songs = 0;
            public int Quintile1Spins = 0;

            public int Quintile2Songs = 0;
            public int Quintile2Spins = 0;

            public int Quintile3Songs = 0;
            public int Quintile3Spins = 0;

            public int Quintile4Songs = 0;
            public int Quintile4Spins = 0;

            public int Quintile5Songs = 0;
            public int Quintile5Spins = 0;

            public int QuintileNoneSongs = 0;
            public int QuintileNoneSpins = 0;


            public SpinBuckets()
            {

            }


            public int QuintilePercentage(int quintile)
            {
                int totalSongs = 0;
                int countValue = 0;

                totalSongs += this.Quintile1Songs;
                totalSongs += this.Quintile2Songs;
                totalSongs += this.Quintile3Songs;
                totalSongs += this.Quintile4Songs;
                totalSongs += this.Quintile5Songs;
                totalSongs += this.QuintileNoneSongs;

                switch (quintile)
                {
                    case 1:
                        countValue = this.Quintile1Songs;
                        break;
                    case 2:
                        countValue = this.Quintile2Songs;
                        break;
                    case 3:
                        countValue = this.Quintile3Songs;
                        break;
                    case 4:
                        countValue = this.Quintile4Songs;
                        break;
                    case 5:
                        countValue = this.Quintile5Songs;
                        break;
                    default:
                        countValue = this.QuintileNoneSongs;
                        break;
                }


                double percentage = Functions.cmm_divide(countValue, totalSongs);
                percentage = Functions.RoundDownAt5(percentage, 2);
                percentage = percentage * 100;

                return Functions.cmm_cint(percentage);

            }

        }

        public class SpinsBucketsVersion2
        {
            public string BucketName = "";
            public int NumSongs = 0;
            public int NumSpins = 0;
            public double PercentTotalSpins = 0;
            public double PercentTotalGroupSpins = 0;

            public int NumSongs_G = 0;
            public int NumSongs_R = 0;
            public int NumSongs_C = 0;
            public int NumSongs_X = 0;

            public int NumSpins_G = 0;
            public int NumSpins_R = 0;
            public int NumSpins_C = 0;
            public int NumSpins_X = 0;

            public SpinsBucketsVersion2()
            {

            }


            public void ComputeSpinPercentage(int totalSpins)
            {
                this.PercentTotalSpins = Functions.cmm_divide(this.NumSpins, totalSpins);
            }
            public void ComputeSpinGroupPercentage(int totalSpins)
            {
                this.PercentTotalGroupSpins = Functions.cmm_divide(this.NumSpins, totalSpins);
            }


            public void AssignGRC(NPG.Song npgSong, int numSpins)
            {
                switch (npgSong.GRC)
                {
                    case "G":
                        this.NumSongs_G++;
                        this.NumSpins_G += numSpins;
                        break;
                    case "R":
                        this.NumSongs_R++;
                        this.NumSpins_R += numSpins;
                        break;
                    case "C":
                        this.NumSongs_C++;
                        this.NumSpins_C += numSpins;
                        break;
                    default:
                        this.NumSongs_X++;
                        this.NumSpins_X += numSpins;
                        break;
                }
            }
        }


        public class ScoreFilterType
        {
            public SpinsBucketsVersion2[] ScoreSpinBucketVersion2 = null;
            public string BucketName = "";

            public ScoreFilterType()
            {

            }

            public void SetBucketName(CMM.CriticalMassMediaApp cmmApp, int bucketValue)
            {
                switch (bucketValue)
                {
                    case 1: //c/o 5p5
                        this.BucketName = cmmApp.GetHelpText(1446);
                        break;
                    case 2: //taa 5pt
                        this.BucketName = cmmApp.GetHelpText(1447);
                        break;
                    case 3: //com standard
                        this.BucketName = cmmApp.GetHelpText(1448);
                        break;
                    case 4://taa standard
                        this.BucketName = cmmApp.GetHelpText(1449);
                        break;
                    case 5: //c/o custom
                        this.BucketName = cmmApp.GetHelpText(1450);
                        break;
                    case 6: //ta/custom
                        this.BucketName = cmmApp.GetHelpText(1451);
                        break;
                }

            }
        }
        public class Bucket
        {
            #region
            /*************************************************************************/
            private int MasterTableID = 381;
            /*************************************************************************/

            /*************************************************************************/
            public int ExposureReportBucketSetupID = 0;
            public string ExposureReportBucketSetupName = "";
            public int PersonnelID = 0;
            public int FormatID = 0;
            public string Bucket1Name = "";
            public int Bucket1MaxSpins = 0;
            public int Bucket1MinSpins = 0;
            public string Bucket2Name = "";
            public int Bucket2MaxSpins = 0;
            public int Bucket2MinSpins = 0;
            public string Bucket3Name = "";
            public int Bucket3MaxSpins = 0;
            public int Bucket3MinSpins = 0;
            public string Bucket4Name = "";
            public int Bucket4MaxSpins = 0;
            public int Bucket4MinSpins = 0;
            public string Bucket5Name = "";
            public int Bucket5MaxSpins = 0;
            public int Bucket5MinSpins = 0;
            public string Bucket6Name = "";
            public int Bucket6MaxSpins = 0;
            public int Bucket6MinSpins = 0;
            public bool DefaultBucket = false;
            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";
            /*************************************************************************/

            /*************************************************************************/
            public Bucket() { }
            public Bucket(int exposureReportBucketSetupID)
            {
                string localFunction = "ExposureReport.Bucket()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-bucket-information");
                    data.AddParam("@ExposureReportBucketSetupID", exposureReportBucketSetupID);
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
                    log.AddNote("exposureReportBucketSetupID", exposureReportBucketSetupID);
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
                string localFunction = "ExposureReport.Bucket.LoadRecord";

                try
                {
                    this.ExposureReportBucketSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExposureReportBucketSetupID", localFunction));
                    this.ExposureReportBucketSetupName = DatabaseConnect.DataRowField(row, "ExposureReportBucketSetupName", localFunction);
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                    this.Bucket1Name = DatabaseConnect.DataRowField(row, "Bucket1Name", localFunction);
                    this.Bucket1MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket1MaxSpins", localFunction));
                    this.Bucket1MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket1MinSpins", localFunction));
                    this.Bucket2Name = DatabaseConnect.DataRowField(row, "Bucket2Name", localFunction);
                    this.Bucket2MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket2MaxSpins", localFunction));
                    this.Bucket2MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket2MinSpins", localFunction));
                    this.Bucket3Name = DatabaseConnect.DataRowField(row, "Bucket3Name", localFunction);
                    this.Bucket3MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket3MaxSpins", localFunction));
                    this.Bucket3MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket3MinSpins", localFunction));
                    this.Bucket4Name = DatabaseConnect.DataRowField(row, "Bucket4Name", localFunction);
                    this.Bucket4MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket4MaxSpins", localFunction));
                    this.Bucket4MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket4MinSpins", localFunction));
                    this.Bucket5Name = DatabaseConnect.DataRowField(row, "Bucket5Name", localFunction);
                    this.Bucket5MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket5MaxSpins", localFunction));
                    this.Bucket5MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket5MinSpins", localFunction));
                    this.Bucket6Name = DatabaseConnect.DataRowField(row, "Bucket6Name", localFunction);
                    this.Bucket6MaxSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket6MaxSpins", localFunction));
                    this.Bucket6MinSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Bucket6MinSpins", localFunction));
                    this.DefaultBucket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultBucket", localFunction));
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            public void Add()
            {
                string localFunction = "ExposureReport.Bucket.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-bucket-add");
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    data.AddParam("@FormatID", this.FormatID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.ExposureReportBucketSetupID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }


                if (this.ExposureReportBucketSetupID > 0)
                {
                    this.Update("ExposureReportBucketSetupName", this.ExposureReportBucketSetupName);
                    this.Update("Bucket1Name", this.Bucket1Name);
                    this.Update("Bucket1MaxSpins", this.Bucket1MaxSpins);
                    this.Update("Bucket1MinSpins", this.Bucket1MinSpins);
                    this.Update("Bucket2Name", this.Bucket2Name);
                    this.Update("Bucket2MaxSpins", this.Bucket2MaxSpins);
                    this.Update("Bucket2MinSpins", this.Bucket2MinSpins);
                    this.Update("Bucket3Name", this.Bucket3Name);
                    this.Update("Bucket3MaxSpins", this.Bucket3MaxSpins);
                    this.Update("Bucket3MinSpins", this.Bucket3MinSpins);
                    this.Update("Bucket4Name", this.Bucket4Name);
                    this.Update("Bucket4MaxSpins", this.Bucket4MaxSpins);
                    this.Update("Bucket4MinSpins", this.Bucket4MinSpins);
                    this.Update("Bucket5Name", this.Bucket5Name);
                    this.Update("Bucket5MaxSpins", this.Bucket5MaxSpins);
                    this.Update("Bucket5MinSpins", this.Bucket5MinSpins);
                    this.Update("Bucket6Name", this.Bucket6Name);
                    this.Update("Bucket6MaxSpins", this.Bucket6MaxSpins);
                    this.Update("Bucket6MinSpins", this.Bucket6MinSpins);
                }


            }
            public void Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ExposureReportBucketSetupID, fieldValue, trackChanges);
            }
            /*************************************************************************/

            /*************************************************************************/
            public static ExposureReportWeb.Bucket[] List(int personnelID, int formatID)
            {
                string localFunction = "ExposureReportWeb.Bucket.List";
                ExposureReportWeb.Bucket[] list = new ExposureReportWeb.Bucket[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-bucket-list");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@FormatID", formatID);
                    dt = data.GetData(true, localFunction);
                    list = new ExposureReportWeb.Bucket[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ExposureReportWeb.Bucket();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
            public static DropDownData[] DropDownList(ExposureReportWeb.Bucket[] bucketList)
            {
                DropDownData[] dropDownList = new DropDownData[bucketList.Length + 1];

                int recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "--- Select Bucket --";
                dropDownList[recordCounter].DropDownIDName = "Bucket0";

                for (int counter = 0; counter < bucketList.Length; counter++)
                {
                    ExposureReportWeb.Bucket bucket = bucketList[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = bucket.ExposureReportBucketSetupID.ToString();
                    dropDownList[recordCounter].DropDownDescription = bucket.ExposureReportBucketSetupName;
                    dropDownList[recordCounter].DropDownIDName = "Bucket" + bucket.ExposureReportBucketSetupID.ToString();
                }

                return dropDownList;

            }
            public static DropDownData[] DropDownList(int personnelID, int formatiD)
            {

                ExposureReportWeb.Bucket[] bucketList = List(personnelID, formatiD);
                return DropDownList(bucketList);
            }
            /*************************************************************************/

            /*************************************************************************/
            public static int GetDefaultBucketSetup(int stationID)
            {
                int exposureReportBucketSetupID = 1; //default

                CMM.Station station = new Station(stationID);
                ExposureReportWeb.Bucket[] bucketList = List(0, 0);

                for (int counter = 0; counter < bucketList.Length; counter++)
                {
                    ExposureReportWeb.Bucket bucket = bucketList[counter];
                    if (bucket.FormatID == station.FormatID)
                    {
                        return bucket.ExposureReportBucketSetupID;
                    }
                }

                return exposureReportBucketSetupID;
            }
            /*************************************************************************/

            #endregion

        }
        public class FormatSummary
        {
            /*************************************************************************/
            public const int CriticalMassMediaAppID = 93;
            /*************************************************************************/

            /*************************************************************************/
            #region
            public int StationID = 0;
            public string StationName = "";

            public int FormatID = 0;
            public string FormatName = "";

            public int MarketID = 0;
            public string MarketName = "";
            public int MarketRank = 0;

            public string EVPP = "";
            public bool FormatSummaryAligned = false;

            //Format Summary
            //TAA Quintuiles
            public string TAAScoreDate = "";
            public string TAAImplementationStartDate = "";
            public string TAAImplementationEndDate = "";

            public int TAAPercentageQ1 = 0;
            public int TAAPercentageQ2 = 0;
            public int TAAPercentageQ3 = 0;
            public int TAAPercentageQ4 = 0;
            public int TAAPercentageQ5 = 0;
            public int TAAPercentageQ0 = 0;
            public int TAAPercentageQ1and2 = 0;
            public int TAAPercentageQ1and2and3 = 0;

            //Callout Quintuiles
            public string CalloutDate = "";
            //  public string CalloutImplementationStartDate = "";
            //  public string CalloutImplementationEndDate = "";
            public string OMTDate = "";

            public int CalloutPercentageQ1 = 0;
            public int CalloutPercentageQ2 = 0;
            public int CalloutPercentageQ3 = 0;
            public int CalloutPercentageQ4 = 0;
            public int CalloutPercentageQ5 = 0;
            public int CalloutPercentageQ0 = 0;
            public int CalloutPercentageQ1and2 = 0;
            public int CalloutPercentageQ1and2and3 = 0;

            public int SpinCountDayPartID = 0;

            public ScoreFilterType[] ScoreFilterTypeList = null;


            public bool ValidRecord = false;
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            public FormatSummary()
            {

            }
            /*************************************************************************/

            /*************************************************************************/
            public static string ProcessingFolder()
            {
                string folderName = Globals.TemporaryProcessingPath();
                folderName += "exposure-web\\";
                Functions.DirectoryCreate(folderName);

                return folderName;
            }
            public static string ProcessingFullPath()
            {
                string fullPath = ProcessingFolder();
                fullPath += "format-summary.txt";
                return fullPath;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static string Serialize(ExposureReportWeb.FormatSummary[] formatSummaryList, bool writeFile = false)
            {
                //  JavaScriptSerializer jss = new JavaScriptSerializer();
                //jss.MaxJsonLength = Int32.MaxValue;
                //var json = jss.Serialize(formatSummaryList);

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(formatSummaryList);

                //get the location to write
                if (writeFile)
                {
                    string fullFileName = ProcessingFullPath();
                    CMM.Functions.WriteTextFile(fullFileName, json);

                }


                return json;

            }

            public static CMM.ExposureReportWeb.FormatSummary[] Deserialize(CMM.ExposureReportWeb.FormatSummaryReport formatSummaryReport)
            {
                CMM.ExposureReportWeb.FormatSummary[] formatSummaryList = Newtonsoft.Json.JsonConvert.DeserializeObject<CMM.ExposureReportWeb.FormatSummary[]>(formatSummaryReport.ExposureReportWebFormatSummaryJSON);


                return formatSummaryList;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void BuildWeeklyFormatStudy(string mondayDate = "", bool demoTesting = false, bool sendEmails = true)
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(ExposureReportWeb.FormatSummary.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(9);
                cmmApp.LoadHelpList();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion

                /*******************************************************************************/
                //if a monday date wasn't sent in, then create the monday date, based on today's date
                /*******************************************************************************/
                if (string.IsNullOrEmpty(mondayDate))
                {
                    mondayDate = Functions.cmm_mondaysDate(Functions.Today());
                }

                /*******************************************************************************/
                /* get a list of the Complete List Of STations. */
                /* All stations are processed on the weekly process and then filtered out, during the excel generation for each user */
                /*******************************************************************************/
                #region
                //Need to create a reference to Personnel, even though it's not used, so it can be passed into the function
                CMM.Personnel personnel = new Personnel();
                //Get list of stations
                CMM.Station[] stationList = CMM.ExposureReportWeb.StationPermissionList(personnel, true);

                CMM.SpinCountDayPart[] spinCountDayPartList = CMM.SpinCountDayPart.List();
                spinCountDayPartList = Array.FindAll(spinCountDayPartList, x => x.ShowInWeeklyFormatSummary == true);

                //create a reference so there are as manay FormatSummary records are there are stations
                CMM.ExposureReportWeb.FormatSummary[] formatSummaryList = new FormatSummary[stationList.Length * spinCountDayPartList.Length];
                #endregion

                for (int counter = 0; counter < formatSummaryList.Length; counter++)
                {
                    formatSummaryList[counter] = new FormatSummary();
                }
                /*******************************************************************************/
                //loop throu the stations
                /*******************************************************************************/
                int formatSummaryCounter = -1;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    /*******************************************************************************/
                    //Get Reference to the station and assign it to the format summary
                    /*******************************************************************************/
                    CMM.Station cmmStation = stationList[stationCounter];

                    if (((stationCounter < 3) && (demoTesting)) || (!demoTesting))
                    {

                        #region
                        /*******************************************************************************/
                        //update the log to track the stations
                        /*******************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage = (stationCounter + 1) + " of " + stationList.Length + "; " + cmmStation.StationName;
                        cmmProcessingApp.UpdateProcessingLog();

                        /*******************************************************************************/
                        //Load Other Station information like Format, Market, and EVPP to put in the report 
                        /*******************************************************************************/
                        CMM.Format format = new Format(cmmStation.FormatID);
                        CMM.Market market = new Market(cmmStation.MarketID);
                        CMM.NielsenMarket nielsenMarket = new NielsenMarket(market.NielsenMarketID);

                        string stationEVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP");


                        /*******************************************************************************/
                        //Hard code teh Callout and TAA Setups 
                        /*******************************************************************************/
                        string[] callout5ptArray = Functions.Split("100+,95-99,90-94,85-89,80-84,75-79,70-74,65-69,60-64,0-59,None");
                        string[] taa5ptArray = Functions.Split("10+,9.5-9.9,9.0-9.4,8.5-8.9,8.0-8.4,7.5-7.9,7.0-7.4,6.5-6.9,6.0-6.4,Below 6.0,No TAA");
                        string[] scoreFilterTypeArray = Functions.Split("1,2");



                        /*******************************************************************************/
                        //assign all the report options and get the data
                        /*******************************************************************************/
                        #region
                        CMM.ExposureReportWeb exposureReport = new CMM.ExposureReportWeb();
                        exposureReport.ReportDate = mondayDate;
                        exposureReport.StationID = cmmStation.StationID;
                        exposureReport.FormatID = cmmStation.FormatID;
                        exposureReport.BreakoutID = 1; //Total
                        exposureReport.BreakoutScaleNameID = 7; //POP
                        exposureReport.ExposureReportBucketSetupID = 1;
                        /*******************************************************************************/
                        //get all the data needed (songs, spins, etc)
                        /*******************************************************************************/
                        exposureReport.GetInitialData(false);
                        #endregion

                        try
                        {

                            for (int spinCounter = 0; spinCounter < spinCountDayPartList.Length; spinCounter++)
                            {
                                CMM.SpinCountDayPart spinCountDayPart = spinCountDayPartList[spinCounter];

                                formatSummaryCounter++;
                                Console.WriteLine(formatSummaryCounter + " of " + formatSummaryList.Length);
                                formatSummaryList[formatSummaryCounter] = new FormatSummary();
                                CMM.ExposureReportWeb.FormatSummary formatSummary = formatSummaryList[formatSummaryCounter];


                                /*******************************************************************************/
                                //setup the station information
                                /*******************************************************************************/
                                formatSummary.StationID = cmmStation.StationID;
                                formatSummary.StationName = cmmStation.StationName;
                                formatSummary.FormatID = cmmStation.FormatID;
                                formatSummary.FormatName = format.FormatName;
                                formatSummary.MarketID = market.MarketID;
                                formatSummary.MarketName = market.MarketName;
                                formatSummary.MarketRank = nielsenMarket.NielsenMarketRank;
                                formatSummary.FormatSummaryAligned = cmmStation.FormatSummaryAligned;
                                formatSummary.EVPP = stationEVPP;

                                /*******************************************************************************/
                                //get the data, thisis the same process that Web Version
                                /*******************************************************************************/
                                /*******************************************************************************/
                                //setup and compute the Callout and TAA spin Buckets
                                /*******************************************************************************/
                                exposureReport.GetSpinBucketCounts(spinCountDayPart.SpinCountDayPartID);

                                /*******************************************************************************/
                                //Compute Spin Bucket Percentages
                                /*******************************************************************************/
                                exposureReport.ComputeSpinBucketScorePercentages();
                                exposureReport.ComputeSpinBucketTAAPercentages();


                                //  ExposureReportWeb exposureReport = FormatSummaryProcessJSON(cmmStation, mondayDate, spinCountDayPart.SpinCountDayPartID);
                                CMM.Project omtProject = CMM.ExposureReportWeb.GetMostRecentAvailableOMT(cmmStation.StationID, exposureReport.TAADate);

                                //now do the callout information
                                formatSummary.CalloutDate = exposureReport.CalloutDate;
                                formatSummary.CalloutPercentageQ1 = exposureReport.CalloutPercentageQ1;
                                formatSummary.CalloutPercentageQ2 = exposureReport.CalloutPercentageQ2;
                                formatSummary.CalloutPercentageQ3 = exposureReport.CalloutPercentageQ3;
                                formatSummary.CalloutPercentageQ4 = exposureReport.CalloutPercentageQ4;
                                formatSummary.CalloutPercentageQ5 = exposureReport.CalloutPercentageQ5;
                                formatSummary.CalloutPercentageQ0 = exposureReport.CalloutPercentageQ0;
                                formatSummary.CalloutPercentageQ1and2 = exposureReport.CalloutPercentageQ1and2;
                                formatSummary.CalloutPercentageQ1and2and3 = exposureReport.CalloutPercentageQ1and2and3;

                                formatSummary.OMTDate = omtProject.TestDate;

                                //now do the TAA information
                                formatSummary.TAAScoreDate = exposureReport.TAADate;
                                formatSummary.TAAImplementationStartDate = exposureReport.TAAImplementationStartDate;
                                formatSummary.TAAImplementationEndDate = exposureReport.TAAImplementationEndDate;

                                formatSummary.TAAPercentageQ1 = exposureReport.TAAPercentageQ1;
                                formatSummary.TAAPercentageQ2 = exposureReport.TAAPercentageQ2;
                                formatSummary.TAAPercentageQ3 = exposureReport.TAAPercentageQ3;
                                formatSummary.TAAPercentageQ4 = exposureReport.TAAPercentageQ4;
                                formatSummary.TAAPercentageQ5 = exposureReport.TAAPercentageQ5;
                                formatSummary.TAAPercentageQ0 = exposureReport.TAAPercentageQ0;
                                formatSummary.TAAPercentageQ1and2 = exposureReport.TAAPercentageQ1and2;
                                formatSummary.TAAPercentageQ1and2and3 = exposureReport.TAAPercentageQ1and2and3;


                                //now let's add the new options
                                //before we filter get total spin counts
                                // int spinCountDayPartID = 1; //6am-Mid (Mon-Sun)
                                formatSummary.SpinCountDayPartID = spinCountDayPart.SpinCountDayPartID;

                                int spinCountDayPartIndex = CMM.SpinCountDayPart.GetIndex(formatSummary.SpinCountDayPartID);
                                exposureReport.GetTotalSpinCounts(spinCountDayPartIndex);


                                /********************************************************************************/
                                /* Create two Score Filter Types, one for 5pt CAllout, one for 5Pt TAA */
                                /* and then filter out songs that fall in those ranges */
                                /********************************************************************************/
                                exposureReport.ScoreFilterTypeList = new ExposureReportWeb.ScoreFilterType[2];
                                for (int scoreFilterCounter = 0; scoreFilterCounter < scoreFilterTypeArray.Length; scoreFilterCounter++)
                                {
                                    int scoreFilterType = Functions.cmm_cint(scoreFilterTypeArray[scoreFilterCounter]);
                                    exposureReport.ScoreFilterTypeList[scoreFilterCounter] = new ScoreFilterType();
                                    exposureReport.ScoreFilterTypeList[scoreFilterCounter].SetBucketName(cmmApp, scoreFilterType);

                                    switch (scoreFilterType)
                                    {
                                        case 1: //Callout 5pt
                                            exposureReport.Callout5ptRangeFilter(callout5ptArray, exposureReport.ScoreFilterTypeList[scoreFilterCounter]);
                                            break;
                                        case 2: //TAa 5pt
                                            exposureReport.TAA5ptRangeFilter(taa5ptArray, exposureReport.ScoreFilterTypeList[scoreFilterCounter]);
                                            break;
                                    }

                                }

                                /********************************************************************************/
                                //now that we have all the songs filtered out by the types
                                //we can do the counts
                                /********************************************************************************/
                                for (int scoreFilterCounter = 0; scoreFilterCounter < scoreFilterTypeArray.Length; scoreFilterCounter++)
                                {
                                    int scoreFilterType = Functions.cmm_cint(scoreFilterTypeArray[scoreFilterCounter]);

                                    switch (scoreFilterType)
                                    {
                                        case 1: //Callout 5pt
                                            exposureReport.Callout5ptRangeComputeCounts(callout5ptArray, spinCountDayPartIndex, exposureReport.ScoreFilterTypeList[scoreFilterCounter]);
                                            break;
                                        case 2: //TAa 5pt
                                            exposureReport.TAA5ptRangeComputeCounts(taa5ptArray, spinCountDayPartIndex, exposureReport.ScoreFilterTypeList[scoreFilterCounter]);
                                            break;
                                    }

                                    //compute the percentage of the group
                                    exposureReport.ComputeGroupSpinPercentage(exposureReport.ScoreFilterTypeList[scoreFilterCounter]);

                                }

                                /********************************************************************************/
                                //Assign to the format summary
                                /********************************************************************************/
                                formatSummary.ScoreFilterTypeList = exposureReport.ScoreFilterTypeList;

                                formatSummary.ValidRecord = true;

                            }
                        }
                        catch (Exception ex)
                        {
                            Log log = new Log("ExposureReportWeb.FormatSummary.BuildWeeklyFormatStudy()", Functions.WebsiteRootLocation());
                            log.AddNote("Station", cmmStation.StationName);
                            log.AddNote("Error", ex.Message);
                            log.sendEmail = true;
                            log.ErrorLog();

                        }



                        #endregion
                    }
                }

                /*******************************************************************************/
                //filter out the good records
                /*******************************************************************************/
                formatSummaryList = Array.FindAll(formatSummaryList, x => x.ValidRecord == true);

                /*******************************************************************************/
                //now searialize it and store it
                /*******************************************************************************/
                string json = ExposureReportWeb.FormatSummary.Serialize(formatSummaryList);

                /*******************************************************************************/
                //Add the data to the daatabase and createa  report for the week
                /*******************************************************************************/
                CMM.ExposureReportWeb.FormatSummaryReport newSummaryReport = new FormatSummaryReport();
                newSummaryReport.ReportDate = mondayDate;
                newSummaryReport.ExposureReportWebFormatSummaryJSON = json;
                newSummaryReport.Add();

                /*******************************************************************************/
                //if everything was successful, then update the global setting
                /*******************************************************************************/
                CMM.GlobalSettings globalSettings = new GlobalSettings(128);
                globalSettings.Update("GlobalSettingValue", "getdate()");

                /*******************************************************************************/
                //now send out weekly emails 
                /*******************************************************************************/
                if (sendEmails)
                {
                    FormatSummaryReport.SendWeeklyPersonnelEmail(demoTesting, cmmProcessingApp);
                }

                /*******************************************************************************/
                //Close the processing log
                /*******************************************************************************/
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

            }
            public static ExposureReportWeb FormatSummaryProcessJSON(CMM.Station cmmStation, string reportDate, int spinCountDayPartID)
            {
                CMM.ExposureReportWeb reportWeb = new CMM.ExposureReportWeb();

                /*******************************************************************************/
                //assign all the report options and get the data
                /*******************************************************************************/
                #region
                reportWeb.ReportDate = reportDate;
                reportWeb.StationID = cmmStation.StationID;
                reportWeb.FormatID = cmmStation.FormatID;
                reportWeb.BreakoutID = 1; //Total
                reportWeb.BreakoutScaleNameID = 7; //POP
                reportWeb.ExposureReportBucketSetupID = 1;


                /*******************************************************************************/
                //get all the data needed (songs, spins, etc)
                /*******************************************************************************/
                reportWeb.GetInitialData(false);
                #endregion




                return reportWeb;

            }
            /*************************************************************************/

            /*************************************************************************/
            public static CMM.ExposureReportWeb.FormatSummary[] FilterPermissions(CMM.ExposureReportWeb.FormatSummary[] formatSummaryList, int personnelID)
            {
                //get the user and their station permissions
                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.Station[] permissionList = CMM.ExposureReportWeb.StationPermissionList(personnel, false);

                for (int summaryCounter = 0; summaryCounter < formatSummaryList.Length; summaryCounter++)
                {
                    //get the recod to work with an dinitialize the valid = false
                    CMM.ExposureReportWeb.FormatSummary formatSummary = formatSummaryList[summaryCounter];
                    formatSummary.ValidRecord = false;

                    //loop through station permissions
                    for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
                    {
                        CMM.Station cmmStation = permissionList[permissionCounter];
                        if (cmmStation.StationID == formatSummary.StationID)
                        {
                            formatSummary.ValidRecord = true;
                            break;
                        }
                    }

                }


                //filter out the good records
                formatSummaryList = Array.FindAll(formatSummaryList, x => x.ValidRecord == true);

                return formatSummaryList;
            }
            /*************************************************************************/

        }
        public class FormatSummaryReport
        {
            /**************************************************************************/
            public const int MasterTableID = 411;
            /**************************************************************************/

            #region
            /**************************************************************************/
            public int ExposureReportWebFormatSummaryID = 0;
            public string ReportDate = "";
            public string ExposureReportWebFormatSummaryJSON = "";
            /**************************************************************************/
            #endregion

            #region
            /**************************************************************************/
            public FormatSummaryReport()
            {

            }
            public FormatSummaryReport(int exposureReportWebFormatSummaryID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "FormatSummaryReport()";
                try
                {
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-web-format-summary-information");
                    data.AddParam("@ExposureReportWebFormatSummaryID", exposureReportWebFormatSummaryID);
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
                string localFunction = "RecordLabel.LoadRecord(" + function + ")";
                try
                {

                    this.ExposureReportWebFormatSummaryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExposureReportWebFormatSummaryID"));
                    this.ReportDate = DatabaseConnect.DataRowField(row, "ReportDate");
                    this.ExposureReportWebFormatSummaryJSON = DatabaseConnect.DataRowField(row, "ExposureReportWebFormatSummaryJSON");
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(FormatSummaryReport.MasterTableID, fieldName, this.ExposureReportWebFormatSummaryID, fieldValue, trackChanges);
            }
            public static string Update(int exposureReportWebFormatSummaryID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                FormatSummaryReport formatSummary = new FormatSummaryReport(exposureReportWebFormatSummaryID);
                formatSummary.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-web-format-summary-add");
                    data.AddParam("@ReportDate", Functions.cmm_date(this.ReportDate));
                    this.ExposureReportWebFormatSummaryID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.ExposureReportWebFormatSummaryID > 0)
                {
                    this.Update("ExposureReportWebFormatSummaryJSON", this.ExposureReportWebFormatSummaryJSON);
                    return CMM.JSON.jsonWrite(true, this.ExposureReportWebFormatSummaryID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem Adding Record Label");
                }

            }
            /**************************************************************************/

            /**************************************************************************/
            public static FormatSummaryReport[] List()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                FormatSummaryReport[] theList = null;
                int counter = 0;
                string localFunction = "FormatSummaryReport.List()";

                try
                {
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-web-format-summary-list");
                    dt = data.GetData(true, localFunction);
                    theList = new FormatSummaryReport[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new FormatSummaryReport();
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
            public static DropDownData[] DropDownList(FormatSummaryReport[] recordLabelList = null)
            {

                if (recordLabelList == null)
                {
                    recordLabelList = FormatSummaryReport.List();
                }

                CMM.DropDownData[] dropDownList = new CMM.DropDownData[recordLabelList.Length];

                for (int counter = 0; counter < recordLabelList.Length; counter++)
                {
                    dropDownList[counter] = new DropDownData();
                    dropDownList[counter].DropDownValue = recordLabelList[counter].ExposureReportWebFormatSummaryID.ToString();
                    dropDownList[counter].DropDownDescription = CMM.Functions.cmm_date(recordLabelList[counter].ReportDate);
                }

                return dropDownList;

            }
            /**************************************************************************/

            /**************************************************************************/
            public static void SendWeeklyPersonnelEmail(bool demoTesting, CMM.CriticalMassMediaApp cmmProcessingApp)
            {
                Personnel[] personnelList = WeeklyEmailPersonnelList();

                if (demoTesting)
                {
                    personnelList = new Personnel[1];
                    personnelList[0] = new Personnel(36353);
                }
                for (int counter = 0; counter < personnelList.Length; counter++)
                {

                    cmmProcessingApp.CurrentProcessingMessage = "Sending Email: " + (counter + 1) + " of " + personnelList.Length;
                    cmmProcessingApp.UpdateProcessingLog();

                    Personnel personnel = personnelList[counter];
                    SendExcelFile(personnel);

                }
            }
            public static Personnel[] WeeklyEmailPersonnelList()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] theList = null;
                int counter = 0;
                string localFunction = "WeeklyEmailPersonnelList.List()";

                try
                {
                    data.StoredProcedure = "ExposureReport_Process";
                    data.AddParam("@Type", "exposure-report-format-summary-weekly-email-user-list");
                    dt = data.GetData(true, localFunction);
                    theList = new Personnel[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel();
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
            /**************************************************************************/


            /**************************************************************************/
            public static void SendExcelFile(int personnelID, bool sendFile = true)
            {
                CMM.Personnel personnel = new Personnel(personnelID);
                SendExcelFile(personnel, sendFile);
            }
            public static void SendExcelFile(CMM.Personnel personnel, bool sendFile = true)
            {
                /*****************************************************************/
                /* DJR */
                /* 7.16.2020 */
                /* Send excel version of report */
                /*****************************************************************/
                FormatSummaryReport[] reportList = FormatSummaryReport.List();
                int exposureReportWebFormatSummaryID = 0;

                //find the most recent repor
                if (reportList.Length > 0)
                {
                    FormatSummaryReport formatSummaryReport = reportList[0];
                    exposureReportWebFormatSummaryID = formatSummaryReport.ExposureReportWebFormatSummaryID;
                }

                //if we don't have a report, then bail
                if (exposureReportWebFormatSummaryID == 0)
                {
                    return;
                }


                //generate teh Excel File
                CMM.FileDownloadLog downloadLog = CreateExcelFile(personnel.PersonnelID, exposureReportWebFormatSummaryID);

                if (downloadLog.PersonnelFileDownloadID > 0)
                {
                    Email email = null;
                    email = new Email(Email.CONNECT, 177);
                    email.CriticalMassMediaAppID = CMM.ExposureReportWeb.FormatSummary.CriticalMassMediaAppID;
                    //make updates to subject and message
                    if (downloadLog.PersonnelFileDownloadID > 0)
                    {
                        email.To = personnel.Email;
                        email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL));
                        email.Send();
                    }
                }


            }
            public static CMM.FileDownloadLog GetExcelFile(int personnelID, int exposureReportWebFormatSummaryID)
            {

                return CreateExcelFile(personnelID, exposureReportWebFormatSummaryID);
            }
            /**************************************************************************/

            public static CMM.ExposureReportWeb.FormatSummary[] SortList(CMM.ExposureReportWeb.FormatSummary[] formatSummaryList)
            {
                FormatSummary[] finalFormatSummaryList = new FormatSummary[formatSummaryList.Length];
                int counter = 0;

                var sortedFormatSummarList = formatSummaryList.OrderBy(x => x.EVPP).ThenBy(x => x.FormatName).ThenByDescending(x => x.TAAPercentageQ1and2);
                foreach (var item in sortedFormatSummarList)
                {
                    finalFormatSummaryList[counter] = new FormatSummary();
                    finalFormatSummaryList[counter] = item;
                    counter++;
                }

                return finalFormatSummaryList;
            }
            /**************************************************************************/
            public static CMM.FileDownloadLog CreateExcelFile(int personnelID, int exposureReportWebFormatSummaryID)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.ExposureReportWeb.FormatSummary.CriticalMassMediaAppID);

                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.ExposureReportWeb.FormatSummaryReport summaryReport = new CMM.ExposureReportWeb.FormatSummaryReport(exposureReportWebFormatSummaryID);
                CMM.ExposureReportWeb.FormatSummary[] formatSummaryList = CMM.ExposureReportWeb.FormatSummary.Deserialize(summaryReport);

                //filter out their permissions
                formatSummaryList = CMM.ExposureReportWeb.FormatSummary.FilterPermissions(formatSummaryList, personnel.PersonnelID);

                //let's sort
                formatSummaryList = SortList(formatSummaryList);

                //setup excel
                string todayDate = Functions.Today();




                string folderPath = "";
                int maxColumnWidth = 0;

                folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = "Format Summary-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(todayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(todayDate), 2) + "_" + Functions.DateTimeStamp() + ".xlsx";
                string fullPath = folderPath + excelFileName;
                int worksheetCounter = -1;
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);// "Format Summary"); ;
                cmmExcel.CreateStyle("EXPOSURE_FORMAT_SUMMARY_BELOW50");
                cmmExcel.CreateStyle("EXPOSURE_FORMAT_SUMMARY_BELOW40");

                //get dayparts
                CMM.SpinCountDayPart[] spinCountDayPartList = CMM.SpinCountDayPart.List();
                spinCountDayPartList = Array.FindAll(spinCountDayPartList, x => x.ShowInWeeklyFormatSummary == true);

                for (int spinCounter = 0; spinCounter < spinCountDayPartList.Length; spinCounter++)
                {
                    CMM.SpinCountDayPart spinCountDayPart = spinCountDayPartList[spinCounter];

                    FormatSummary[] filteredFormatSummaryList = Array.FindAll(formatSummaryList, x => x.SpinCountDayPartID == spinCountDayPart.SpinCountDayPartID);

                    if (filteredFormatSummaryList.Length > 0)
                    {
                        worksheetCounter++;
                        string tabName = spinCountDayPart.SpinCountDayPartName;
                        if (worksheetCounter == 0)
                        {
                            cmmExcel.UpdateTabName(tabName);

                        }
                        else
                        {
                            cmmExcel.NewWorkSheet(worksheetCounter, tabName);
                        }

                        cmmExcel.FreezePane(1, 3);
                        int rowIndex = 0;
                        int columnIndex = -1;

                        //styleing option
                        string textStyle = "";


                        //header
                        #region
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "EVPP", "EVPP", 100);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "Format");
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station");
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Market", "Market");
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Market\nRank", "number");
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "FC\nLocal\nCustom", "", 120);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Aligned", "", 85);

                        //write out the Quintile Headers
                        #region
                        //TAA Quntile
                        #region

                        columnIndex++; //blank col
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10);

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nReport\nDate", "date");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nAnalysis\nDate\nRange", "number", 125);

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\n1", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\n2", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\n3", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\n4", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\n5", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\nNo\nTAA", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\nQ1+Q2", "number");

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nQuintile\nQ1+Q2+Q3", "number");

                        columnIndex++;
                        #endregion

                        //callout quintile
                        #region
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10); //blank
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "OMT\nReport\nDate", "date", 75);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout\nReport\nDate", "date", 75);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\n1", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\n2", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\n3", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\n4", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\n5", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\nNo\nTAA", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\nQ1+Q2", "number", 110);
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\nQuintile\nQ1+Q2+3", "number", 110);

                        #endregion


                        #endregion

                        //write out 5pt Scale Headers
                        #region
                        //write the TAA Data Headaer
                        #region


                        if (formatSummaryList.Length == 0)
                        {
                            CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog();
                            return fileDownloadLog;
                        }

                        CMM.ExposureReportWeb.FormatSummary formatSummaryHeader = filteredFormatSummaryList[0];

                        CMM.ExposureReportWeb.ScoreFilterType scoreFilterTypeTAA = formatSummaryHeader.ScoreFilterTypeList[1];
                        if (scoreFilterTypeTAA != null)
                        {
                            //blank column
                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10);

                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nReport\nDate", "date");

                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nAnalysis\nDate\nRange", "number", 125);

                            for (int bucketCounter = 0; bucketCounter < scoreFilterTypeTAA.ScoreSpinBucketVersion2.Length; bucketCounter++)
                            {
                                CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion = scoreFilterTypeTAA.ScoreSpinBucketVersion2[bucketCounter];

                                //blank column
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10);

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n# Songs", "number", 100); //NumSpins

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n# Spins", "number", 100); //NumSpins

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n% of Spins", "percent", 100); //taa 9-9.4

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n# of C Spins", "number", 100);//taa 9-9.4
                                cmmExcel.HideColumn(columnIndex);

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n# of R Spins", "number", 100);//taa 8.0-8.4
                                cmmExcel.HideColumn(columnIndex);

                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\n" + spinsBucketsVersion.BucketName + "\n# of G Spins", "number", 100);//taa 7.5-7.9                       
                                cmmExcel.HideColumn(columnIndex);
                            }
                        }
                        #endregion

                        //write the Callout Data
                        #region
                        CMM.ExposureReportWeb.ScoreFilterType scoreFilterTypeCallout = formatSummaryHeader.ScoreFilterTypeList[0];
                        if (scoreFilterTypeCallout != null)
                        {
                            columnIndex++; //blank col
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10);

                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "OMT\nReport\nDate", "date", 75);

                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout\nReport\nDate", "date", 75);

                            for (int bucketCounter = 0; bucketCounter < scoreFilterTypeCallout.ScoreSpinBucketVersion2.Length; bucketCounter++)
                            {
                                CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion = scoreFilterTypeCallout.ScoreSpinBucketVersion2[bucketCounter];

                                columnIndex++; //Extra Row
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number", 10);
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n# Songs", "number", 110);
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n# Spins", "number", 110); //NumSpins
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n% of Spins", "percent", 110); //taa 9-9.4
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n# of C Spins", "number", 110);//taa 9-9.4
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n# of R Spins", "number", 110);//taa 8.0-8.4
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Callout/OMT\n" + spinsBucketsVersion.BucketName + "\n# of G Spins", "number", 110);//taa 7.5-7.9                       
                            }
                        }
                        #endregion
                        #endregion



                        #endregion

                        for (int counter = 0; counter < filteredFormatSummaryList.Length; counter++)
                        {
                            CMM.ExposureReportWeb.FormatSummary formatSummary = filteredFormatSummaryList[counter];
                            textStyle = "";

                            if (formatSummary.TAAPercentageQ1and2 < 50)
                            {
                                textStyle = "EXPOSURE_FORMAT_SUMMARY_BELOW50";
                            }
                            if (formatSummary.TAAPercentageQ1and2 < 40)
                            {
                                textStyle = "EXPOSURE_FORMAT_SUMMARY_BELOW40";

                            }
                            string calloutPercentageQ1 = formatSummary.CalloutPercentageQ1.ToString() + "%";
                            string calloutPercentageQ2 = formatSummary.CalloutPercentageQ2.ToString() + "%";
                            string calloutPercentageQ3 = formatSummary.CalloutPercentageQ3.ToString() + "%";
                            string calloutPercentageQ4 = formatSummary.CalloutPercentageQ4.ToString() + "%";
                            string calloutPercentageQ5 = formatSummary.CalloutPercentageQ5.ToString() + "%";
                            string calloutPercentageQ0 = formatSummary.CalloutPercentageQ0.ToString() + "%";
                            string calloutPercentageQ1and2 = formatSummary.CalloutPercentageQ1and2.ToString() + "%";
                            string calloutPercentageQ1and2and3 = formatSummary.CalloutPercentageQ1and2and3.ToString() + "%";
                            string taaImplementationRange = formatSummary.TAAImplementationStartDate + "-" + formatSummary.TAAImplementationEndDate;

                            if ((string.IsNullOrEmpty(formatSummary.CalloutDate)) && (string.IsNullOrEmpty(formatSummary.OMTDate)))
                            {
                                calloutPercentageQ1 = "";
                                calloutPercentageQ2 = "";
                                calloutPercentageQ3 = "";
                                calloutPercentageQ4 = "";
                                calloutPercentageQ5 = "";
                                calloutPercentageQ0 = "";
                                calloutPercentageQ1and2 = "";
                                calloutPercentageQ1and2and3 = "";

                            }    //string.IsNullOrEmpty(formatSummary.CalloutDate)

                            CMM.Station station = new Station(formatSummary.StationID);
                            IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(station.IHeartProgrammingTypeID);
                            string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;


                            /*********************************************************************************/
                            /*********************************************************************************/
                            columnIndex = -1;
                            rowIndex++;

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.EVPP, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.FormatName, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.StationName, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.MarketName, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.MarketRank, "number", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, stationStatusType, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(formatSummary.FormatSummaryAligned), "center", textStyle);

                            //write out the quintile data
                            #region
                            //blank
                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.TAAScoreDate, "date", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, taaImplementationRange, "", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ1, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ2, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ3, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ4, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ5, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ0, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ1and2, 100), "percentage", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.TAAPercentageQ1and2and3, 100), "percentage", textStyle);

                            //blank
                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.OMTDate, "date", textStyle);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.CalloutDate, "date", textStyle);

                            if ((!string.IsNullOrEmpty(formatSummary.CalloutDate)) || (!string.IsNullOrEmpty(formatSummary.OMTDate)))
                            {
                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ1, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ2, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ3, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ4, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ5, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ0, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ1and2, 100), "percentage", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_divide(formatSummary.CalloutPercentageQ1and2and3, 100), "percentage", textStyle);

                            }
                            else
                            {
                                columnIndex++;//CalloutPercentageQ1
                                columnIndex++;//CalloutPercentageQ2
                                columnIndex++;//CalloutPercentageQ3
                                columnIndex++;//CalloutPercentageQ4
                                columnIndex++;//CalloutPercentageQ5
                                columnIndex++; //CalloutPercentageQ0
                                columnIndex++; //CalloutPercentageQ1and2
                                columnIndex++; //CalloutPercentageQ1and2and3
                            }

                            #endregion

                            //Write out the 5pt Scale Data
                            #region

                            //write the TAA Data (5pt Scale)
                            #region
                            scoreFilterTypeTAA = formatSummary.ScoreFilterTypeList[1];
                            if (scoreFilterTypeTAA != null)
                            {
                                //blank
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.TAAScoreDate, "date", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, taaImplementationRange, "", textStyle);

                                for (int bucketCounter = 0; bucketCounter < scoreFilterTypeTAA.ScoreSpinBucketVersion2.Length; bucketCounter++)
                                {
                                    CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion = scoreFilterTypeTAA.ScoreSpinBucketVersion2[bucketCounter];

                                    //blank
                                    columnIndex++;
                                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                                    if (!string.IsNullOrEmpty(formatSummary.TAAScoreDate))
                                    {
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSongs, "number", textStyle); //NumSongs
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins, "number", textStyle); //NumSpins
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.PercentTotalSpins, "percent", textStyle);
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_C, "number", textStyle);//taa 9-9.4
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_R, "number", textStyle);//taa 8.0-8.4
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_G, "number", textStyle);//taa 7.5-7.9                       
                                    }
                                    else
                                    {
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;

                                    }
                                }
                            }
                            #endregion

                            //write the Callout Data (5pt Sclae)
                            #region
                            scoreFilterTypeCallout = formatSummary.ScoreFilterTypeList[0];
                            if (scoreFilterTypeCallout != null)
                            {
                                //blank
                                columnIndex++;
                                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.OMTDate, "date", textStyle);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, formatSummary.CalloutDate, "date", textStyle);


                                for (int bucketCounter = 0; bucketCounter < scoreFilterTypeCallout.ScoreSpinBucketVersion2.Length; bucketCounter++)
                                {
                                    CMM.ExposureReportWeb.SpinsBucketsVersion2 spinsBucketsVersion = scoreFilterTypeCallout.ScoreSpinBucketVersion2[bucketCounter];

                                    columnIndex++;
                                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "number"); //blank

                                    if ((!string.IsNullOrEmpty(formatSummary.CalloutDate)) || (!string.IsNullOrEmpty(formatSummary.OMTDate)))
                                    {
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSongs, "number", textStyle); //NumSongs
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins, "number", textStyle); //NumSpins
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.PercentTotalSpins, "percent", textStyle); //taa 9-9.4
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_C, "number", textStyle);//taa 9-9.4
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_R, "number", textStyle);//taa 8.0-8.4
                                        columnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, columnIndex, spinsBucketsVersion.NumSpins_G, "number", textStyle);//taa 7.5-7.9
                                    }
                                    else
                                    {
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;
                                        columnIndex++;

                                    }

                                }
                            }
                            #endregion
                            #endregion

                            maxColumnWidth = columnIndex;
                        }

                        columnIndex++;
                        cmmExcel.SetFilter(0, rowIndex+1, 0, maxColumnWidth+1);
                    }
                }


                cmmExcel.Save();

                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                #endregion


                return downloadLog;
            }
            /**************************************************************************/
            #endregion


        }
    }

}
