using System;
using System.Data;
using System.IO;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace CMM
{
    public class MusicLab
    {
        /**************************************************************************/
        private const int CriticalMassMediaAppID = 76;
        /**************************************************************************/

        /**************************************************************************/
        #region
        //credentials for AWS
       /* public const string awwAccessKeyID = "AKIAYRPPAZODKMGQL2VL";
        public const string awsSecretAccessKey = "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";
       */

        //public const string awwAccessKeyID = "AKIAYRPPAZODKBZDC6QT";
        //public const string awsSecretAccessKey = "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";

        public const string awsBucketName = "musiclab-sources/cmm";
        public const string awsBucketNameTAAData = "musiclab-sources/rr/";
        public const string awsBucketNameProbabilityData = "musiclab-sources/ei/";
        #endregion
        /**************************************************************************/

        /**************************************************************************/

        public static string GetAWSSecretAccessKey()
        {
            CMM.GlobalSettings globalSetting = new GlobalSettings(348);
            return globalSetting.GlobalSettingValue;
        }

        public static string GetAWSKeyID()
        {
            CMM.GlobalSettings globalSetting = new GlobalSettings(347);
            return globalSetting.GlobalSettingValue;
        }
        public static string MusicLabProcessingFolder()
        {
            string musicLabFolder = Globals.TemporaryProcessingPath();
            musicLabFolder += "MusicLab\\";
            Functions.DirectoryCreate(musicLabFolder);

            return musicLabFolder;
        }
        public static Project[] ProjectsToProcessByProjectType(int projectTypeID)
        {
            //6.19.22: Added isStealth and PreRelease data to query
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = new Project[0];
            int counter = 0;
            string localFunction = "MusicLab.ProjectsToProcessByProjectType";
            try
            {

                data.StoredProcedure = "MusicLab_Process";
                data.AddParam("@Type", "musiclab-project-files-to-process");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row);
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


            return projectList;
        }

        public static string Process(int projectID, string exportFolder = "")
        {
            int numberOfLines = 0;
            return Process(projectID, ref numberOfLines, exportFolder);

        }
        public static string Process(int projectID, ref int numberOfLines, string exportFolder = "", int exportVersionType = 2 )
        {

            CMM.Project project = new Project(projectID);
            string fileName = "";
            string processMessage = "";

            if (project.MusicLabDontProcess)
            {
                project.Update("MusicLabProcess", 0);
                project.Update("MusicLabProcessSuccess", 0);
                project.Update("MusicLabProcessMessage", "Marked Don't Process");
                return fileName;
            }
            

            //initialize/reset the settings
            project.Update("MusicLabProcess", 0);
            project.Update("MusicLabProcessSuccess", 0);
            project.Update("MusicLabProcessMessage", "");
            
                     
            try
            {
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station station = new Station(salesOrder.StationID);
                CMM.Market market = new CMM.Market(station.MarketID);
                CMM.Format format = new CMM.Format(station.FormatID);
                string projectType = "";
                string testDate = "";
                string preFileHeaderName = "";
                string preFileHeaderNameNewVersion = "";
                Test.TestData testData = new Test.TestData(projectID);

                //easier names
                Test.TestSongs[] testSongList = testData.testSongs;
                Test.TestBreakouts[] testBreakoutList = testData.testBreakouts;

                //so let's figure out which ones to export
                for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                {
                    Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                    testBreakout.MusicLabExportBreakout = false;
                    if (testBreakout.ExportBreakout)
                    {
                        testBreakout.MusicLabExportBreakout = true;
                    }
                    else
                    {
                        Breakout breakout = new Breakout(testBreakout.BreakoutID);
                        if ((Functions.cmm_left(breakout.BreakoutName, 1) == "*") && ((Functions.cmm_right(breakout.BreakoutName, 1) == "*")))
                        {
                            testBreakout.MusicLabExportBreakout = true;
                        }
                    }
                }


                //create the folder structure (changed 9.4.18)
                string processingPath = MusicLab.MusicLabProcessingFolder();
                Functions.DirectoryCreate(processingPath);


                int month = 0;
                int day = 0;
                int year = 0;

                DateTime rDate = DateTime.Now;

                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.CALLOUT:
                        #region
                        projectType = "Callout";

                        //changed to TestDate from ReportDueDeate = 2.22.18 DJR
                        rDate = Functions.cmm_dateNonNullable(project.TestDate);
                        testDate = Functions.cmm_date(project.TestDate, false, false);
                        testDate = rDate.Month + "/" + rDate.Day + "/" + rDate.Year;
                        if (string.IsNullOrEmpty(testDate))
                        {
                            testDate = Functions.Today();
                        }

                        //version 1                 
                        preFileHeaderName = "";

                        //version 2                 
                        preFileHeaderNameNewVersion = "C_";
                        #endregion
                        break;
                    case Globals.OMT:
                        #region
                        projectType = "Omt";

                        testDate = project.TestDate;

                        //version 1
                        preFileHeaderName = "";

                        //version 2                 
                        preFileHeaderNameNewVersion = "O_";
                        #endregion
                        break;
                    case Globals.CONSOLIDATED_CALLOUT:
                        #region
                        projectType = "Callout";

                        //changed to TestDate from ReportDueDeate = 2.22.18 DJR
                        DateTime consolidatedDate = Functions.cmm_dateNonNullable(project.TestDate);
                        testDate = Functions.cmm_date(project.TestDate, false, false);
                        testDate = consolidatedDate.Month + "/" + consolidatedDate.Day + "/" + consolidatedDate.Year;
                        if (string.IsNullOrEmpty(testDate))
                        {
                            testDate = Functions.Today();
                        }

                        //version 1
                        preFileHeaderName = "";

                        //version 2                 
                        preFileHeaderNameNewVersion = "CC_";
                        #endregion
                        break;
                    case Globals.CONSOLIDATED_OMT:
                        #region
                        projectType = "Omt";

                        testDate = project.TestDate;

                        //version 1
                        preFileHeaderName = "CO_";

                        //version 2                 
                        preFileHeaderNameNewVersion = "CO_";

                        #endregion
                        break;                  
                    
                }

                //get the month day year (from the test date)
                #region
                month = Functions.GetMonthNumber(testDate);
                day = Functions.GetDayOfMonth(testDate);
                year = Functions.GetYear(testDate);
                #endregion

                switch (exportVersionType)
                {
                    case 1: //origianl                        
                        fileName += preFileHeaderName + station.GetCalls() + "_" + Functions.cmm_leadingZeros(month, 2) + Functions.cmm_leadingZeros(day, 2) + Functions.cmm_right(year, 2) + ".csv";
                        break;
                    case 2: //new version
                        fileName += Functions.cmm_leadingZeros(month, 2) + Functions.cmm_leadingZeros(day, 2) + Functions.cmm_right(year, 2) + "_" + preFileHeaderNameNewVersion + station.GetCalls() + ".csv";
                        break;
                }
               
                CMM.CMM_CSVFile csvFile = new CMM_CSVFile();
                csvFile.Initialize(fileName, processingPath);
                if (!string.IsNullOrEmpty(exportFolder))
                {
                    exportFolder += fileName;
                }

                csvFile.Append("CMMMarketID");
                csvFile.Append("CMMMarketName");
                csvFile.Append("CMMStationID");
                csvFile.Append("CMMStationCalls");
                csvFile.Append("ProjectType");
                csvFile.Append("TestID");
                csvFile.Append("TestDate");
                csvFile.Append("Description");
                csvFile.Append("TotalRespondents");
                csvFile.Append("CMMSongID");
                csvFile.Append("MediabaseSongID");
                csvFile.Append("SongTitle");
                csvFile.Append("ArtistName");
                csvFile.Append("StationSpinsNonOvernight");
                csvFile.Append("MarketSpinsNonOvernight");
                csvFile.Append("StationSpins");
                csvFile.Append("MarketSpins");
                csvFile.Append("BreakoutID");
                csvFile.Append("BreakoutName");
                csvFile.Append("BreaoutRespondents");
                csvFile.Append("UNF");
                csvFile.Append("NEG");
                csvFile.Append("DDL");
                csvFile.Append("NOP");
                csvFile.Append("LIK");
                csvFile.Append("FAV");
                csvFile.Append("POP");
                csvFile.Append("PTL");
                csvFile.Append("2POP");
                csvFile.Append("CMMFormatID");
                csvFile.Append("Format");
                csvFile.Append("CRG", true);   //keep as CRG because of MusicLab


                int numBreakoutsToExport = 0;
                for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                {
                    #region
                    Test.TestSongs testSong = testSongList[testSongCounter];

                        Song song = testData.FindSong(testSong.CMMSongID);
                    Artist artist = testData.FindArtist(song.ArtistID);

                    numBreakoutsToExport = 0;

                    for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                    {
                        Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                        Breakout breakout = testData.FindBreakout(testBreakout.BreakoutID);

                        string breakoutName = breakout.BreakoutName;

                        switch (Functions.LowerCase(breakoutName))
                        {
                            case "core":
                                breakoutName = "*Core*";
                                break;
                            case "young":
                                breakoutName = "*Young*";
                                break;
                            case "old":
                                breakoutName = "*Old*";
                                break;

                        }
                                       
                        if ((testBreakout.Actual > 10) | (testBreakout.Actual == 0))
                        {
                            //this will filter out scores basd on breakout
                            Test.TestScores[] testSongScores = testData.GetScoresByBreakoutTestSongID(testBreakout.BreakoutID, testSong.TestSongID);

                            numBreakoutsToExport++;

                            csvFile.Append(market.MarketID);
                            csvFile.Append(market.MarketName);
                            csvFile.Append(station.StationID);
                            csvFile.Append(station.StationName);
                            csvFile.Append(projectType);
                            csvFile.Append(projectID);
                            csvFile.Append(CMM.Functions.cmm_date(testDate, false, false));
                            csvFile.Append(project.Description);
                            csvFile.Append(project.NumRespondents);
                            csvFile.Append(song.CMMSongID);
                            csvFile.Append(testSong.MediabaseSongID);
                            csvFile.Append(song.SongTitle);
                            csvFile.Append(artist.ArtistName);
                            csvFile.Append(testSong.StationSpins6amMid);
                            csvFile.Append("-2");  //-2
                            csvFile.Append(testSong.StationSpinsAllDay);
                            csvFile.Append(testSong.TestDateMarketSpinsAllDay);
                            csvFile.Append(breakout.BreakoutID);
                            csvFile.Append(breakoutName);
                            csvFile.Append(testBreakout.Actual);                            

                            if (testSongScores.Length > 0)
                            {
                                //we only need one set

                                Test.TestScores score = testSongScores[0];

                                csvFile.Append(Functions.cmm_round(score.UNF));
                                csvFile.Append(Functions.cmm_round(score.NEG));
                                csvFile.Append(Functions.cmm_round(score.DDL));
                                csvFile.Append(Functions.cmm_round(score.NOP));
                                csvFile.Append(Functions.cmm_round(score.LIK));
                                csvFile.Append(Functions.cmm_round(score.FAV));
                                csvFile.Append(Functions.cmm_round(score.POP));
                                csvFile.Append(Functions.cmm_round(score.PTL));
                                csvFile.Append(Functions.cmm_round(score.POP2));
                            }

                            csvFile.Append(station.FormatID);
                            csvFile.Append(format.FormatName);


                            csvFile.Append(testSong.GRC, true);

                        }//actual > 10
                    }//breaoutCounter
                    #endregion
                }//counter (song)


                //djr 5.25.18
                //added to check to see if the number of files match
                int totalLines = (numBreakoutsToExport * testSongList.Length) + 1; //+1 is for header
                //now read the file
                int numLinesInFile = Functions.cmm_readFileLineCount(csvFile.FullPath);

                //and make sure there is more than one row
                if ((totalLines == numLinesInFile) && (numLinesInFile > 1))
                {
                    if (!string.IsNullOrEmpty(exportFolder))
                    {
                        Functions.FileCopy(csvFile.FullPath, exportFolder);
                    }
                    else
                    {
                        processMessage = UploadFileToAWS(csvFile.FullPath); //Added 5.31.17 - DJR
                    }

                    project.Update("MusicLabProcessSuccess", 1);
                    project.Update("MusicLabProcessMessage", DateTime.Now);
                    numberOfLines = totalLines - 1;//get rid of header row
                }
                else
                {
                    project.Update("MusicLabProcessSuccess", 0);
                    project.Update("MusicLabProcessMessage", fileName);

                    Email emailError = new Email(EmailProductType.INTRANET, 118);
                    emailError.EmailRequestID = 147;
                    emailError.Subject = Functions.cmm_replace(emailError.Subject, "[PROJECT]", project.ProjectNameFull);
                    emailError.Message = Functions.cmm_replace(emailError.Message, "[ERROR_MESSAGE]", fileName);
                    emailError.Message = Functions.cmm_replace(emailError.Message, "[PROJECT]", project.ProjectNameFull);
                    emailError.Send();
                }
                return fileName;
            }
            catch (Exception ex)
            {
                fileName = "";
                processMessage = ex.Message;
                project.Update("MusicLabProcessSuccess", 0);
                project.Update("MusicLabProcessMessage", ex.Message);

                if (!Functions.cmm_stringExists(ex.Message, "Access to the path"))
                {
                    Email emailError = new Email(EmailProductType.INTRANET, 118);
                    emailError.EmailRequestID = 147;
                    emailError.Subject = Functions.cmm_replace(emailError.Subject, "[PROJECT]", project.ProjectNameFull);
                    emailError.Message = Functions.cmm_replace(emailError.Message, "[ERROR_MESSAGE]", fileName);
                    emailError.Message = Functions.cmm_replace(emailError.Message, "[PROJECT]", project.ProjectNameFull);
                    emailError.Send();
                }
              

                return fileName;
            }


        }
        /**************************************************************************/

        /**************************************************************************/
        public static  string UploadFileToAWS(string fileName, string awwAccessKeyID = "", string awsSecretAccessKey = "")
        {
            if (string.IsNullOrEmpty(awsSecretAccessKey))
            {
                awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
            }

            if (string.IsNullOrEmpty(awwAccessKeyID))
            {
                awwAccessKeyID = MusicLab.GetAWSKeyID();
            }
            try
            {
                FileInfo fileInfo = new FileInfo(fileName);

                AmazonS3Client client = new AmazonS3Client(awwAccessKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);

                string bucketName = "musiclab-sources";
                string keyName = "cmm/" + fileInfo.Name; 

                TransferUtility fileTransferUtility = new TransferUtility(client);
                // fileTransferUtility.Download()
                fileTransferUtility.Upload(fileName, bucketName, keyName);
            }
            catch (AmazonS3Exception s3Exception)
            {

                Log log = new Log("UploadFileToAWS", Functions.WebsiteRootLocation());
                log.AddNote("Error", s3Exception.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }

            return "";
        }
        /**************************************************************************/

        /**************************************************************************/
        public static void ProcessFilesbyProjectType(int projectTypeID, string exportFolder = "")
        {

            //get aws codes
            string awsKeyID = MusicLab.GetAWSKeyID();
            string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();

            int numberOfLines = 0;
            Project[] projectList = ProjectsToProcessByProjectType(projectTypeID);

            GlobalSettings musicLabProcessingLog = new GlobalSettings(215);
            string processingLog = "";

            processingLog = "<strong>" + ProjectType.GetProjectTypeName(projectTypeID) + "</strong><hr>";

            string todaysDate = Functions.Today();
            int dayOfWeek1 = Functions.GetDayOfWeekNumber(todaysDate);
            string mondaysDate = "";


            switch (dayOfWeek1)
            {
                case Globals.DAY_OF_WEEK_FRIDAY:
                case Globals.DAY_OF_WEEK_SATURDAY:
                case Globals.DAY_OF_WEEK_SUNDAY: //Saturday Sunday, friday
                    todaysDate = Functions.DateAdd(todaysDate, "d", 3);
                    break;
            }
            mondaysDate = Functions.cmm_mondaysDate(todaysDate);

            string processingPath = MusicLab.MusicLabProcessingFolder();
            Functions.DirectoryCreate(processingPath);

            string logFileName = "";
            int month = Functions.GetMonthNumber(mondaysDate);
            int day = Functions.GetDayOfMonth(mondaysDate);
            int year = Functions.GetYear(mondaysDate);
            string writeProjectType = ProjectType.GetProjectTypeName(projectTypeID);
            writeProjectType = Functions.LowerCase(writeProjectType);
            writeProjectType = Functions.cmm_replace(writeProjectType, " ", "_");

            logFileName = Functions.cmm_leadingZeros(month, 2) + Functions.cmm_leadingZeros(day, 2) + Functions.cmm_right(year, 2) + "_" + writeProjectType + "_metadata.csv";
            CMM.CMM_CSVFile csvFile = new CMM_CSVFile();

            string fullFilePathName = processingPath + logFileName;
            if (CMM.Functions.FileExists(fullFilePathName))
            {
                csvFile.OpenFile(logFileName, processingPath);
            }
            else
            {
                csvFile.Initialize(logFileName, processingPath);
                csvFile.Append("Filename");
                csvFile.Append("Rows", true);
            }

            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                Project project = projectList[projectCounter];
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);


                int projectNumberOfLines = 0;
                string fileName = MusicLab.Process(project.ProjectID, ref projectNumberOfLines, exportFolder);

                if (!string.IsNullOrEmpty(fileName))
                {
                    processingLog += fileName + "<br>";
                    numberOfLines += projectNumberOfLines;

                    csvFile.Append(fileName);
                    csvFile.AppendNoQuotes(numberOfLines, true);
                }

                string consolidatedTestDate = "";
                bool processNPGToolKit = false;

                switch (projectTypeID)
                {
                    case Globals.CALLOUT:
                        consolidatedTestDate = project.TestDate; //should always bee the monday date
                        CMM.ConsolidatedProcessing.TagRecordsToProcess(Globals.CONSOLIDATED_CALLOUT, consolidatedTestDate, salesOrder.StationID);
                        processNPGToolKit = true;
                        break;
                    case Globals.OMT:
                        consolidatedTestDate = project.TestDate; //should always bee the monday date
                        CMM.ConsolidatedProcessing.TagRecordsToProcess(Globals.CONSOLIDATED_OMT, consolidatedTestDate, salesOrder.StationID);
                        processNPGToolKit = true;
                        break;
                }

                if (processNPGToolKit)
                {
                    project.Update("NPGToolkitProcess", 1);
                    project.Update("NPGToolkitProcessSuccess", 0);
                    project.Update("NPGToolKitProcessMessage", "");

                    #region
                    CMM.ConsolidatedPush.TagProjectsToCreate(project.ProjectID);
                    project.Update("ConsolidatedPushMessage", "getdate()", true);
                    #endregion
                }
            }

            if (numberOfLines > 0)
            {
                //add the number of lines
                processingLog += "# Lines: " + numberOfLines + "<br><br>";

                //add to the main log

                musicLabProcessingLog.GlobalSettingValue += processingLog;
                musicLabProcessingLog.Update("GlobalSettingValue", musicLabProcessingLog.GlobalSettingValue);

                //upload the file

                string processMessage = UploadFileToAWS(csvFile.FullPath, awsKeyID, awsSecretAccessKey); //Added 3.22.21

            }
        }
        public static void ProcessMusicLabFiles(string exportFolder = "")
        {
            //get the current time
            string dateTimeNow = DateTime.Now.ToString();

            //Mark the Log, so we know it's still running
            GlobalSettings globalSettings = new GlobalSettings();

            //clear out old music lab folders
            #region
            string musicLabFolder = MusicLab.MusicLabProcessingFolder();
            Functions.CleanFolder(musicLabFolder, 120);
            CMM.Functions.CleanFilesFromFolder(musicLabFolder, 120);
            #endregion

            //now run Consolidated Callout
            #region
            GlobalSettings calloutConsolidatedtValue = new GlobalSettings(204);
            //if we have a value, let's see if it's time
            if (!string.IsNullOrEmpty(calloutConsolidatedtValue.GlobalSettingValue))
            {
                //see if the time is in the past
                int minuteDifference = Functions.cmm_dateDiff(calloutConsolidatedtValue.GlobalSettingValue, dateTimeNow, "m");

                //if <0 then in the past so run
                if (minuteDifference <= 0)
                {
                    GlobalSettings calloutConsolidatedAllowProcessing = new GlobalSettings(217);
                    if (calloutConsolidatedAllowProcessing.GlobalSettingValue == "1")
                    {
                        //turn off the setting
                        calloutConsolidatedtValue.Update("GlobalSettingValue", "");
                        calloutConsolidatedAllowProcessing.Update("GlobalSettingValue", "0");

                        //process the files
                        MusicLab.ProcessFilesbyProjectType(Globals.CONSOLIDATED_CALLOUT, exportFolder);

                        //when all the projects have been processed, trigger the next set (Consolidated OMT)
                        GlobalSettings globalSetting = new GlobalSettings(205);
                        DateTime timeNow = DateTime.Now;
                        timeNow = timeNow.AddMinutes(15); //add 15 minutes
                        globalSetting.Update("GlobalSettingValue", timeNow.ToString());
                        MusicLab.SendOutProcessedEmail();

                        //update the processing log timer
                        globalSettings = new GlobalSettings(229);
                        globalSettings.Update("GlobalSettingValue", "getdate()", false);
                    }
                }
            }
            #endregion

            //now run Consolidated OMT
            #region
            GlobalSettings omtConsolidatedValue = new GlobalSettings(205);
            //if we have a value, let's see if it's time
            if (!string.IsNullOrEmpty(omtConsolidatedValue.GlobalSettingValue))
            {
                //see if the time is in the past
                int minuteDifference = Functions.cmm_dateDiff(omtConsolidatedValue.GlobalSettingValue, dateTimeNow, "m");

                //if <0 then in the past so run
                if (minuteDifference <= 0)
                {
                    GlobalSettings omtConsolidatedAllowProcessing = new GlobalSettings(220);
                    if (omtConsolidatedAllowProcessing.GlobalSettingValue == "1")
                    {
                        //turn off setting
                        omtConsolidatedValue.Update("GlobalSettingValue", "");
                        omtConsolidatedAllowProcessing.Update("GlobalSettingValue", "0");

                        //process files
                        MusicLab.ProcessFilesbyProjectType(Globals.CONSOLIDATED_OMT, exportFolder);

                        //when all the projects have been processed, trigger the next set (Callout - Consolidated)
                        GlobalSettings globalSetting = new GlobalSettings(207);
                        DateTime timeNow = DateTime.Now;
                        timeNow = timeNow.AddMinutes(15); //add 30 minutes
                        globalSetting.Update("GlobalSettingValue", timeNow.ToString());
                        MusicLab.SendOutProcessedEmail();

                        //update the processing log timer
                        globalSettings = new GlobalSettings(229);
                        globalSettings.Update("GlobalSettingValue", "getdate()", false);

                    }
                }
            }
            #endregion


        }
        public static void SendOutProcessedEmail()
        {
            GlobalSettings finalProcessingLog = new GlobalSettings(215);

            //only send email if there is something
            if (!string.IsNullOrEmpty(finalProcessingLog.GlobalSettingValue))
            {
                CMM.Email musicLabEmail = new Email(Email.INTRANET, 171);
                musicLabEmail.EmailRequestID = 164; //MusicLab Processing Log
                musicLabEmail.Subject = Functions.cmm_replace(musicLabEmail.Subject, "[DATE]", Functions.Today());
                musicLabEmail.Message = Functions.cmm_replace(musicLabEmail.Message, "[DATE]", Functions.Today());
                musicLabEmail.Message = Functions.cmm_replace(musicLabEmail.Message, "[MESSAGE]", finalProcessingLog.GlobalSettingValue);
                musicLabEmail.Send();

                //Blank out the message
                finalProcessingLog.Update("GlobalSettingValue", "");
            }

        }
        /**************************************************************************/
        
     
    }

}
