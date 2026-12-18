using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GrapeCity.Documents.Excel;
using static CMM.OMTSortSheet;
using static CMM.ResearchAnalystReport;
using static CMM.Test;

namespace CMM
{
    public class OMTSortSheet
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 232;
        /*************************************************************************/

        //this class is used to process OMTs before the release

        public OMTSortSheet() { }

        public static string GetFullPath(string projectName)
        {
            string fullPath = "";
            try
            {
                /*create teh folder/file structure for the report*/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(OMTSortSheet.CriticalMassMediaAppID);

                string folderPath = "";
                folderPath = Globals.TemporaryProcessingPath() + "\\" + cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string fileName = Functions.CleanFileName(projectName);
                string timeStamp = Functions.DateTimeStamp();
                fileName += "_" + timeStamp;
                fileName += ".xlsx";

                fullPath = folderPath + fileName;
            }
            catch
            {
                fullPath = "";
            }

            return fullPath;

        }

        public static int GetHighRange(int breakoutID, Test.TestScores[] testScoreList, string breakoutScale, int Quintile)
        {
            int highValue = 0;

            Test.TestScores[] filteredScoreList = Array.FindAll(testScoreList, x => x.BreakoutID == breakoutID);

            switch (breakoutScale)
            {
                case "POP":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.POPQuintileValue == Quintile);
                    break;
                case "PTL":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.PTLQuintileValue == Quintile);
                    break;
                case "POP2":
                  //  filteredScoreList = Array.FindAll(filteredScoreList, x => x.POP2QuintileValue == Quintile);
                    break;
                case "FAV":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.FAVQuintileValue == Quintile);
                    break;
                case "DDL":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.DDLQuintileValue == Quintile);
                    break;
                case "UNF":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.UNFQuintileValue == Quintile);
                    break;
                case "LIK":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.LIKQuintileValue == Quintile);
                    break;
            }

            for (int counter = 0; counter < filteredScoreList.Length; counter++)
            {
                Test.TestScores testScore = filteredScoreList[counter];

                int score = 0;
                switch (breakoutScale)
                {
                    case "POP":
                        score = testScore.POP;
                        break;
                    case "PTL":
                        score = testScore.PTL;
                        break;
                    case "POP2":
                        score = testScore.POP2;
                        break;
                    case "FAV":
                        score = testScore.FAV;
                        break;
                    case "DDL":
                        score = testScore.DDL;
                        break;
                    case "UNF":
                        score = testScore.UNF;
                        break;
                    case "LIK":
                        score = testScore.LIK;
                        break;
                }

                if (score > highValue)
                {
                    highValue = score;
                }
            }
            return highValue;
        }

        public static double GetAverage(int breakoutID, Test.TestScores[] testScoreList, string breakoutScale)
        {
            int totalValue = 0;
            int numRecords = 0;

            Test.TestScores[] filteredScoreList = Array.FindAll(testScoreList, x => x.BreakoutID == breakoutID);
          
            for (int counter = 0; counter < filteredScoreList.Length; counter++)
            {
                Test.TestScores testScore = filteredScoreList[counter];
                numRecords++;

                switch (breakoutScale)
                {
                    case "POP":
                        totalValue+= testScore.POP;
                        break;
                    case "PTL":
                        totalValue += testScore.PTL;
                        break;
                    case "POP2":
                        totalValue += testScore.POP2;
                        break;
                    case "FAV":
                        totalValue +=testScore.FAV;
                        break;
                    case "DDL":
                        totalValue += testScore.DDL;
                        break;
                    case "UNF":
                        totalValue += testScore.UNF;
                        break;
                    case "LIK":
                        totalValue += testScore.LIK;
                        break;
                }                
            }

            double averageScore = Functions.cmm_divide(totalValue, numRecords);

            return averageScore;
        }
        public static int GetLowRange(int breakoutID, Test.TestScores[] testScoreList, string breakoutScale, int Quintile)
        {
            int lowValue = 1000;

            Test.TestScores[] filteredScoreList = Array.FindAll(testScoreList, x => x.BreakoutID == breakoutID);


            switch (breakoutScale)
            {
                case "POP":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.POPQuintileValue == Quintile);
                    break;
                case "PTL":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.PTLQuintileValue == Quintile);
                    break;
                case "POP2":
                  //  filteredScoreList = Array.FindAll(filteredScoreList, x => x.POP2QuintileValue == Quintile);
                    break;
                case "FAV":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.FAVQuintileValue == Quintile);
                    break;
                case "DDL":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.DDLQuintileValue == Quintile);
                    break;
                case "UNF":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.UNFQuintileValue == Quintile);
                    break;
                case "LIK":
                    filteredScoreList = Array.FindAll(filteredScoreList, x => x.LIKQuintileValue == Quintile);
                    break;
            }
            for (int counter = 0; counter < filteredScoreList.Length; counter++)
            {
                Test.TestScores testScore = filteredScoreList[counter];

                int score = 0;
                switch (breakoutScale)
                {
                    case "POP":
                        score = testScore.POP;
                        break;
                    case "PTL":
                        score = testScore.PTL;
                        break;
                    case "POP2":
                        score = testScore.POP2;
                        break;
                    case "FAV":
                        score = testScore.FAV;
                        break;
                    case "DDL":
                        score = testScore.DDL;
                        break;
                    case "UNF":
                        score = testScore.UNF;
                        break;
                    case "LIK":
                        score = testScore.LIK;
                        break;
                }

                if (score < lowValue)
                {
                    lowValue = score;
                }
            }


            if( lowValue == 1000)
            {
                lowValue = 0;
            }

            return lowValue;
        }
       
        public static string GetMissingBreakouts(CMM.Test.TestBreakouts[] testBreakoutList)
        {
            string missingBreakoutMessage = "";


            //8.8.25 - get list required for OMT and then compare them to the 
            //test breakouts and see what is missing
            #region
            CMM.Breakout[] requiredBreakouts = Breakout.ListOMTRequireed();

            //loop through
            for (int requiredCounter = 0; requiredCounter < requiredBreakouts.Length; requiredCounter++)
            {
                CMM.Breakout requiredBreakout = requiredBreakouts[requiredCounter];
                requiredBreakout.ValidRecord = false;

                for (int counter = 0; counter < testBreakoutList.Length; counter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testBreakoutList[counter];
                    if (testBreakout.BreakoutID == requiredBreakout.BreakoutID)
                    {
                        requiredBreakout.ValidRecord = true;
                    }
                }
            }

            //filter out the missing ones
            requiredBreakouts = Array.FindAll(requiredBreakouts, x => x.ValidRecord == false);
            #endregion


            //write the message depending on if there are any missing breakouts
            #region
            if (requiredBreakouts.Length == 0)
            {
                missingBreakoutMessage = "All <strong>Required Breakouts</strong> are in the report";
            }
            else
            {
                for (int counter = 0; counter < requiredBreakouts.Length; counter++)
                {
                    CMM.Breakout breakout  = requiredBreakouts[counter];
                    missingBreakoutMessage += breakout.BreakoutName + "<br>";
                }

                missingBreakoutMessage = "The Following Breakout(s) don't appear to be in the data<br><strong>" + missingBreakoutMessage + "</strong>";
            }
            #endregion

            //return the message
            return missingBreakoutMessage;

        }
        public static string GetBreakoutAuditMessage(int projectID)
        {
            //8.8.25 - This is so it's easier for me to audit when there are questions
            string breakoutAuditMessage = "";

            //get a list of all the survey questions, and filter out BREAKOUTS
            CMM.SurveyQuestion[] questionList = CMM.SurveyQuestion.SurveyQuestionList(projectID);
            questionList = Array.FindAll(questionList, x => x.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_BREAKOUT);

            //loop through the questions
            for (int counter = 0; counter < questionList.Length; counter++)
            {
                CMM.SurveyQuestion question = questionList[counter];
                CMM.Breakout breakout = new Breakout(question.BreakoutID);

                breakoutAuditMessage += question.StoreQuestion + " | " + breakout.BreakoutName + "<br>";
            }

            return breakoutAuditMessage;
        }
        public static void CreateBreakoutWorksheet(int projectID, int personnelID = 0, int stationID = 0, int numNewCategories = 3, bool ignoreSpins = false)
        {

            if (!ignoreSpins)
            {

                bool spinsProcessing = Mediabase.FileDownload.ProcessRunning();
                if (spinsProcessing)
                {
                    SpinsProcessingEmail(projectID, personnelID = 0);
                    return;
                }
            }

            CMM.Project project = new Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            CMM.Station cmmStation = new Station(salesOrder.StationID);
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(OMTSortSheet.CriticalMassMediaAppID);

            if (stationID > 0)
            {
                cmmStation = new Station(stationID);
            }

            ResearchAnalystReport[] appendReportList = ResearchAnalystReport.GetReportsByProjectID(projectID);
            for (int counter = 0; counter < appendReportList.Length; counter++)
            {
                ResearchAnalystReport researchAnalystReport = appendReportList[counter];
                appendReportList[counter] = ResearchAnalystReport.GenerateReport(researchAnalystReport.ResearchAnalystReportID, false, false);
            }

            int oldCategoryColumnIndex = 0;
            int newCategoryColumnIndex = 0;
            int songCodeColumnIndex = 0;
            int deltaColumnIndex = 0;
            string noSoundCodeName = "[NONE]";
            int blankColumn = 0;

            string projectFullName = project.ProjectNameFull;

            CMM.Test.TestData testData = new Test.TestData(project.ProjectID);

            //sort by POP total
            testData.testSongs = CMM.Test.TestSongs.SortByTotalPOP(testData);

            CMM.NPG.Song[] testSongList = CMM.NPG.GetNPGSongListFromTestSongList(testData.testSongs);

            string taaDate = TAAScore.MostRecentDateByStation(cmmStation.StationID);
            TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(cmmStation.StationID, taaDate);

            testSongList = NPG.Song.TagSongsTAAByStationScoreDate(testSongList, taaScoreList, cmmStation.StationID);
            

            testSongList = NPG.Song.LoadAllSongInformation(testSongList);

            CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

            testSongList = NPG.Song.SetGenreTempoCRG(testSongList, mediabaseStation.MediabaseFormatID);

            //get spins to date
            Song.SpinsToDate[] songSpinCountList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);

            //let's see if we are missing any Market Spins to Date
            Song.SpinsToDate[] filterSpinCountList = Array.FindAll(songSpinCountList, x => x.MarketSpinsToDate <0);

            if (filterSpinCountList.Length > 0)
            {
                for (int counter = 0; counter < filterSpinCountList.Length; counter++)
                {
                    Song.SpinsToDate filterRecord = filterSpinCountList[counter];

                    filterRecord.MarketSpinsToDate = 0;

                    //only do the songs that we need
                    for (int songCounter = 0; songCounter < testSongList.Length; songCounter++)
                    {
                        NPG.Song song = testSongList[songCounter];

                        if (filterRecord.MediabaseSongID == song.MediabaseSongID)
                        {
                            filterRecord.MarketSpinsToDate = -3;
                        }
                    }
                }

               filterSpinCountList = Array.FindAll(songSpinCountList, x => x.MarketSpinsToDate == -3);

            }

            if (filterSpinCountList.Length > 0)
            {
                CMM.SpinsToDate[] spinsToDate = new SpinsToDate[filterSpinCountList.Length];
                for (int spinCounter = 0; spinCounter < filterSpinCountList.Length; spinCounter++)
                {
                    Song.SpinsToDate filterRecord = filterSpinCountList[spinCounter];
                    spinsToDate[spinCounter] = new SpinsToDate();

                    spinsToDate[spinCounter].MediabaseSongID = filterRecord.MediabaseSongID;
                    spinsToDate[spinCounter].MediabaseStationID = mediabaseStation.MediabaseStationID;

                }
                CMM.SongSpinProcessing.MarketSpinsToDateProcess.ProcessListOFSongs(mediabaseStation, spinsToDate);

                //reload, but don't need to do all the other processes
               songSpinCountList = CMM.Song.SpinsToDate.GetSpinsToDateByStationList(mediabaseStation.MediabaseStationID);


            }


            string spinsToDateLastDate = CMM.GlobalSettings.GetValue(106);
            spinsToDateLastDate = Functions.cmm_date(Functions.DateAdd(spinsToDateLastDate, "d", -1));

            for (int songCounter = 0; songCounter < songSpinCountList.Length; songCounter++)
            {
                CMM.Song.SpinsToDate spinCount = songSpinCountList[songCounter];
                spinCount.ComputedSpinCount = Mediabase.ComputeSpinsAll(spinCount.SpinsDP1, spinCount.SpinsDP2, spinCount.SpinsDP3, spinCount.SpinsDP4, spinCount.SpinsDP5);
            }

            //compeitors
            CMM.StationCompetitor[] completeStationComeptitorList = CMM.StationCompetitor.CompleteList();
            CMM.StationCompetitor[] filterStationComeptitorList = CMM.StationCompetitor.GetCompetitorStationListByStation(completeStationComeptitorList, cmmStation.StationID);

            for (int counter= 0; counter < filterStationComeptitorList.Length; counter++)
            {
                CMM.StationCompetitor competitor = filterStationComeptitorList[counter];

                competitor.CMMStation = new Station(competitor.CompetitorStationID);

                competitor.songSpinCountList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(competitor.CMMStation.MediabaseStationID);

                for (int songCounter = 0; songCounter < competitor.songSpinCountList.Length; songCounter++)
                {
                    CMM.Song.SpinsToDate spinCount = competitor.songSpinCountList[songCounter];
                    spinCount.ComputedSpinCount = Mediabase.ComputeSpinsAll(spinCount.SpinsDP1, spinCount.SpinsDP2, spinCount.SpinsDP3, spinCount.SpinsDP4, spinCount.SpinsDP5);


                }
            }





            CMM.CMMGSelectorServerStation gSelectorDatbase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            if (gSelectorDatbase.GSelectorServerDatabaseID == 0)
            {
                gSelectorDatbase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);
            }

            string mostRecentDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(gSelectorDatbase.GSelectorServerDatabaseID);
            CMM.ResearchAnalystReport.GSelector gSelectorOption = new ResearchAnalystReport.GSelector();
            gSelectorOption.UniqueSongList = testSongList;
            gSelectorOption.GSelectorServerDatabaseID = gSelectorDatbase.GSelectorServerDatabaseID;
            gSelectorOption.GSelectorLogDate = mostRecentDate;
            gSelectorOption.StationInformation = cmmStation;
            testSongList = NPG.Song.SetGSelectorSettings(testSongList, gSelectorOption);

            CMM.SongCategory[] songCategories = CMM.SongCategory.List();
            songCategories = SongCategory.CalculateSongCount(songCategories, testSongList);

            //color the year
            testSongList = NPG.SetQuintileByYear(testSongList, cmmStation.StationID);

            string archTabName1 = "Arch Grid";
            string archTabName2 = "Arch Movement";
            string archTabName3 = "Arch Matrix";

            CMM.SongStationGSelectorSettting[] gSelectorSongList = CMM.SongStationGSelectorSettting.ListByLogDateByStationDatabase(gSelectorDatbase.GSelectorServerDatabaseID, mostRecentDate);
            songCategories = CMM.SongCategory.TagUsedCategoryFromGSelector(songCategories, gSelectorSongList, numNewCategories);
            string songCategoryStringList = CMM.SongCategory.GetStringList(songCategories);

            CMM.SoundCode[] soundCodeList = CMM.SoundCode.UnqiueSoundCodeFromGSelectorList(gSelectorSongList, noSoundCodeName);

            string breakoutScaleListToProcess = "POP,FAV,DDL,NEG,UNF,LIK";


            string[] breakoutScaleArray = Functions.Split(breakoutScaleListToProcess);

            int rowIndex = 0;
            int columnIndex = -1;
            int rankValue = 0;
            CMM.BreakoutScaleName[] completeBreakoutScaleNameList = CMM.BreakoutScaleName.List();

            //set up the Excel inforamtion
            string fullFileName = GetFullFileName(cmmApp, projectFullName);
            CMM.CMMExcel excelFile = new CMMExcel(fullFileName, false);

            excelFile.CreateStyle("OMT_SORT_SHEET_SONG_CODE_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_SONG_CODE_TOTAL_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_ROW_EVEN", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_ROW_ODD", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_ROW_EVEN_TOTAL", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_ROW_ODD_TOTAL", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_TOTAL", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_SOUND_CODE_TOTAL", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_ADDS_TO_CATEOGRY_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_TOTAL_CHANGES_TO_CATEGORY_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_PER_HOUR_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CATEGORY_TOTAL", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_SUMMARY_ORANGE", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_SUMMARY_BLUE", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_SUMMARY_GREEN", 0, true);
            excelFile.CreateStyle("ALTERNATE_ROW_ODD", 0, true);
            excelFile.CreateStyle("ALTERNATE_ROW_EVEN", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_CONDITION_YES", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_ARTIST_HEADER", 0, true);
            excelFile.CreateStyle("OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER", 0, true);
            

            int worksheetCounter = -1;

            /*************************************************************************/
            //BREAKOUT TAB
            /*************************************************************************/
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "OMT Snapshot");
            excelFile.FreezePane(0, 2);
            excelFile.SetZoom(80);

            rowIndex = 0;
            columnIndex = -1;

            //header
            #region
            columnIndex++;
            excelFile.WriteCellDataHeader(columnIndex, "Breakout", "breakout", 200);

            columnIndex++;
            excelFile.WriteCellDataHeader(columnIndex, "Actual", "number", 90);

            columnIndex++;
            excelFile.WriteCellDataHeader(columnIndex, "Avg\nPOP", "number", 90);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "POP Range", "center", "QUINTILE1");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "POP Range", "center", "QUINTILE2");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "POP Range", "center", "QUINTILE3");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "POP Range", "center", "QUINTILE4");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "POP Range", "center", "QUINTILE5");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center");
            excelFile.SetCellWidth(rowIndex, columnIndex, 10);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "PTL Range", "center", "QUINTILE1");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "PTL Range", "center", "QUINTILE2");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "PTL Range", "center", "QUINTILE3");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "PTL Range", "center", "QUINTILE4");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "PTL Range", "center", "QUINTILE5");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center");
            excelFile.SetCellWidth(rowIndex, columnIndex, 10);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "UNF Range", "center", "QUINTILE1");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "UNF Range", "center", "QUINTILE2");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "UNF Range", "center", "QUINTILE3");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "UNF Range", "center", "QUINTILE4");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "UNF Range", "center", "QUINTILE5");
            excelFile.SetCellWidth(rowIndex, columnIndex, 110);

            #endregion

            //body
            #region
            for (int testBreakoutCounter = 0; testBreakoutCounter < testData.testBreakouts.Length; testBreakoutCounter++)
            {
                CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[testBreakoutCounter];
                testBreakout.LoadBreakoutInformation();

                CMM.Breakout breakout = testBreakout.Breakout;
                breakout.LoadBreakoutScales();

                int highValue = 0;
                int lowValue = 0;
                string writeRangeLevel = "";

                rowIndex++;
                columnIndex = -1;

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, breakout.BreakoutName);
                excelFile.SetCellWidth(rowIndex, columnIndex, 200);

                columnIndex++;
                excelFile.WriteCellDataSongScore(rowIndex, columnIndex, testBreakout.Actual);
                excelFile.SetCellWidth(rowIndex, columnIndex, 90);

                columnIndex++;
                double averageScore = GetAverage(breakout.BreakoutID, testData.testScores, "POP");
                excelFile.WriteCellData(rowIndex, columnIndex, averageScore, "one-decimal");
                excelFile.SetCellWidth(rowIndex, columnIndex, 90);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "POP", 1);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "POP", 1);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE1");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "POP", 2);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "POP", 2);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE2");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "POP", 3);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "POP", 3);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE3");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "POP", 4);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "POP", 4);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE4");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "POP", 5);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "POP", 5);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE5");

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, "", "center");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "PTL", 1);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "PTL", 1);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE1");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "PTL", 2);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "PTL", 2);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE2");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "PTL", 3);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "PTL", 3);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE3");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "PTL", 4);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "PTL", 4);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE4");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "PTL", 5);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "PTL", 5);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE5");

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, "", "center");


                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "UNF", 1);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "UNF", 1);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE1");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "UNF", 2);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "UNF", 2);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE2");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "UNF", 3);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "UNF", 3);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE3");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "UNF", 4);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "UNF", 4);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE4");

                columnIndex++;
                highValue = GetHighRange(breakout.BreakoutID, testData.testScores, "UNF", 5);
                lowValue = GetLowRange(breakout.BreakoutID, testData.testScores, "UNF", 5);
                writeRangeLevel = highValue + " - " + lowValue;
                excelFile.WriteCellData(rowIndex, columnIndex, writeRangeLevel, "center", "QUINTILE5");
            }
            #endregion
            #endregion



            /*************************************************************************/
            //OMT SORT TAB
            /*************************************************************************/
            #region
            #region           
            rowIndex = -1;
            columnIndex = -1;

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "OMT Sort");
            excelFile.FreezePane(4, 3);
            excelFile.SetZoom(80);

            //reqquested three blank rows to start
            #region
            rowIndex++;
            excelFile.RowHeight(rowIndex, 40);

            rowIndex++;
            excelFile.RowHeight(rowIndex, 40);

            rowIndex++;
            excelFile.RowHeight(rowIndex, 40);

            rowIndex++;
            excelFile.RowHeight(rowIndex, 100);
            #endregion

            columnIndex++;
            int headerRowIndex = rowIndex;
            int maxColumnIndex = 0;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Rank", "rank");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "artist");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "title");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Year", "year");

            //requested by Katie V (EFGH - 4, 5, 6, 7)
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "T/O", "year");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "OLD\nCAT", "year");
            oldCategoryColumnIndex = columnIndex;

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "NEW\nCAT", "year");
            newCategoryColumnIndex = columnIndex;

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Delta", "");
            deltaColumnIndex = columnIndex;

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "GSelector\nSnd Cde", "");
            songCodeColumnIndex = columnIndex;

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "GSelector\nTempo", "");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "GSelector\nGenre", "year");

            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "CMM Genre", "year");


            //dion /? rename
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "SPINS TO DATE\n" + spinsToDateLastDate, "year");


            for (int competitorCounter = 0; competitorCounter < filterStationComeptitorList.Length; competitorCounter++)
            {
                CMM.StationCompetitor stationCompetitor = filterStationComeptitorList[competitorCounter];
                string tempHeader = stationCompetitor.CMMStation.StationName;
                tempHeader += "\nSPINS TO DATE";
                columnIndex++;
                excelFile.WriteCellDataHeader(rowIndex, columnIndex, tempHeader, "year");

            }



            //Market Spins To Date
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "Market\nSPINS TO DATE", "year");



            //requested by Katie V for MBSID to be last column
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "TAA\n" + Functions.cmm_date(taaDate), "taa");

            //do fit, if we have any
            for (int breakoutCounter = 0; breakoutCounter < testData.testBreakouts.Length; breakoutCounter++)
            {
                CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[breakoutCounter];
                testBreakout.LoadBreakoutInformation();
                CMM.Breakout breakout = testBreakout.Breakout;

                //only if it's a fit
                if (breakout.FitBreakout)
                {
                    string writeHeader = "";
                    writeHeader = breakout.BreakoutName + "\n(" + testBreakout.Actual + ")";

                    columnIndex++;
                    excelFile.WriteCellDataHeader(rowIndex, columnIndex, writeHeader, "", 75);
                }
            }

            //do the other breakouts
            for (int scaleCounter = 0; scaleCounter < breakoutScaleArray.Length; scaleCounter++)
            {
                string scaleToProcesss = breakoutScaleArray[scaleCounter];

                for (int breakoutCounter = 0; breakoutCounter < testData.testBreakouts.Length; breakoutCounter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[breakoutCounter];
                    testBreakout.LoadBreakoutInformation();
                    CMM.Breakout breakout = testBreakout.Breakout;

                    //if not a FIT breakout
                    if (!breakout.FitBreakout)
                    {

                        breakout.LoadBreakoutScales();

                        for (int breakoutScaleCounter = 0; breakoutScaleCounter < breakout.BreakoutScaleList.Length; breakoutScaleCounter++)
                        {
                            CMM.BreakoutScale breakoutScale = breakout.BreakoutScaleList[breakoutScaleCounter];
                            CMM.BreakoutScaleName breakoutScaleName = CMM.BreakoutScaleName.Find(completeBreakoutScaleNameList, breakoutScale.BreakoutScaleNameID);

                            if (breakoutScaleName.ScaleName == scaleToProcesss)
                            {
                                columnIndex++;
                                string writeHeader = "";
                                writeHeader = breakout.BreakoutName + "\n" + breakoutScaleName.ScaleName + "\n(" + testBreakout.Actual + ")";
                                excelFile.WriteCellDataHeader(rowIndex, columnIndex, writeHeader, "", 75);
                            }
                        }
                    }
                }
            }

            for (int appendReportCounter = 0; appendReportCounter < appendReportList.Length; appendReportCounter++)
            {
                try
                {
                    ResearchAnalystReport researchAnalystReport = appendReportList[appendReportCounter];
                    //blank
                    blankColumn++;
                    columnIndex++;
                    excelFile.WriteCellDataHeader(rowIndex, columnIndex, "B" + blankColumn, "");

                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBreakoutHeader(researchAnalystReport, excelFile, rowIndex, columnIndex, 0, "");
                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionAllHeaders(researchAnalystReport, excelFile, rowIndex, columnIndex, 0);
                }
                catch { }
            }
           

            //requested by Katie V for MBSID to be last column
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "mbsid");

            //Media/MusicPointID = 9.21.23
            columnIndex++;
            excelFile.WriteCellDataHeader(rowIndex, columnIndex, "MediaID", "mbsid");

            maxColumnIndex = columnIndex;
            maxColumnIndex++; //add one more for the length
            #endregion

            for (int songCounter = 0; songCounter < testSongList.Length; songCounter++)
            {
                NPG.Song song = testSongList[songCounter];


                rowIndex++;
                columnIndex = -1;
                rankValue++;

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank");

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.SongInformation.ArtistName(), "artist");

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.SongInformation.SongTitle, "title");

                columnIndex++;
                excelFile.WriteCellDataSongYear(rowIndex, columnIndex, Functions.cmm_cint(song.SongInformation.SongYear), song.YearStyleName);


                //requested by Katie V (7.18.22) E-F-G-H
                //TO
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, "", "");
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);

                string validationList = "";
                validationList = "='" + archTabName1 + "'!$A$2:$A$" + (songCategories.Length + 1);

                //OLD CAT
                columnIndex++;
                excelFile.WriteCellDataValidation(rowIndex, columnIndex, song.GSelectorCategory, validationList, "center");

                //NEW CAT
                columnIndex++;


                excelFile.WriteCellDataValidation(rowIndex, columnIndex,"", validationList, "center");
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);

                //DELTA
                columnIndex++;
                string oldColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(oldCategoryColumnIndex + 1);
                string newColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(newCategoryColumnIndex + 1);

                string formulaWrite = "=IF(" + oldColumnLetter + (rowIndex + 1) + " =" + newColumnLetter + (rowIndex + 1) + ",\" - \",\"YES\")";
                excelFile.WriteCellData(rowIndex, columnIndex, formulaWrite, "formula");
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                // Defining format rules.
                IWorksheet worksheet = excelFile.CMMCurrentWorksheet;

                GrapeCity.Documents.Excel.IFormatCondition condition = worksheet.Range[rowIndex, columnIndex].FormatConditions.Add(FormatConditionType.CellValue, FormatConditionOperator.Equal,"Yes") as IFormatCondition;
                condition.Interior.Color = System.Drawing.Color.LightGreen;

                //Sound Code
                columnIndex++;
                if (string.IsNullOrEmpty(song.GSelectorSoundCode))
                {
                    song.GSelectorSoundCode = noSoundCodeName;
                }
                excelFile.WriteCellData(rowIndex, columnIndex, song.GSelectorSoundCode, "gselector-soundcode");

                //Temp
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.GSelectorTempo, "gselector-tempo");

                //Genre
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.GSelectorGenre, "gselector-genre");

                //CMM Genree
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.GenreName, "gselector-genre");

                //SPINS
                columnIndex++;
                Song.SpinsToDate spinsToDate = Song.SpinsToDate.FindRecord(songSpinCountList, song.MediabaseSongID);
                excelFile.WriteCellDataSpins(rowIndex, columnIndex, spinsToDate.ComputedSpinCount, "");

                //Competitor
                for (int competitorCounter = 0; competitorCounter < filterStationComeptitorList.Length; competitorCounter++)
                {
                    CMM.StationCompetitor stationCompetitor = filterStationComeptitorList[competitorCounter];

                    Song.SpinsToDate competitorSpinsToDate = Song.SpinsToDate.FindRecord(stationCompetitor.songSpinCountList, song.MediabaseSongID);

                    columnIndex++;
                    excelFile.WriteCellDataSpins(rowIndex, columnIndex, competitorSpinsToDate.ComputedSpinCount, "");

                }

                //Market Spins To Date
                columnIndex++;
                excelFile.WriteCellDataSpins(rowIndex, columnIndex, spinsToDate.MarketSpinsToDate, "");





                columnIndex++;
                excelFile.WriteCellDataTAAScore(rowIndex, columnIndex, song.TAAScore, song.TAAStyleName);


                //do FIT
                for (int breakoutCounter = 0; breakoutCounter < testData.testBreakouts.Length; breakoutCounter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[breakoutCounter];
                    testBreakout.LoadBreakoutInformation();
                    CMM.Breakout breakout = testBreakout.Breakout;

                    if (breakout.FitBreakout)
                    {
                        for (int breakoutScaleCounter = 0; breakoutScaleCounter < breakout.BreakoutScaleList.Length; breakoutScaleCounter++)
                        {
                            CMM.BreakoutScale breakoutScale = breakout.BreakoutScaleList[breakoutScaleCounter];
                            CMM.BreakoutScaleName breakoutScaleName = CMM.BreakoutScaleName.Find(completeBreakoutScaleNameList, breakoutScale.BreakoutScaleNameID);
                            if (breakoutScaleName.BreakoutScaleNameID == 7) //7 POP
                            {
                                int testScore = NPG.GetTestScoreByMediabaseSongIDBreakoutScale(testData, song.MediabaseSongID, breakoutScale);
                                int QuintileValue = NPG.GetTestQuintileByMediabaseSongIDBreakoutScale(testData, song.MediabaseSongID, breakoutScale);
                                string QuintileName = Quintile.SetQuintileStyleName(QuintileValue, true);

                                columnIndex++;
                                excelFile.WriteCellDataSongScore(rowIndex, columnIndex, testScore, QuintileName);
                            }

                        }


                    }
                }
                for (int scaleCounter = 0; scaleCounter < breakoutScaleArray.Length; scaleCounter++)
                {
                    string scaleToProcesss = breakoutScaleArray[scaleCounter];

                    for (int breakoutCounter = 0; breakoutCounter < testData.testBreakouts.Length; breakoutCounter++)
                    {
                        CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[breakoutCounter];
                        testBreakout.LoadBreakoutInformation();
                        CMM.Breakout breakout = testBreakout.Breakout;
                        breakout.LoadBreakoutScales();

                        if (!breakout.FitBreakout)
                        {
                            for (int breakoutScaleCounter = 0; breakoutScaleCounter < breakout.BreakoutScaleList.Length; breakoutScaleCounter++)
                            {
                                CMM.BreakoutScale breakoutScale = breakout.BreakoutScaleList[breakoutScaleCounter];
                                CMM.BreakoutScaleName breakoutScaleName = CMM.BreakoutScaleName.Find(completeBreakoutScaleNameList, breakoutScale.BreakoutScaleNameID);

                                if (breakoutScaleName.ScaleName == scaleToProcesss)
                                {
                                    int testScore = NPG.GetTestScoreByMediabaseSongIDBreakoutScale(testData, song.MediabaseSongID, breakoutScale);
                                    int QuintileValue = NPG.GetTestQuintileByMediabaseSongIDBreakoutScale(testData, song.MediabaseSongID, breakoutScale);
                                    string QuintileName = Quintile.SetQuintileStyleName(QuintileValue, true);

                                    columnIndex++;
                                    excelFile.WriteCellDataSongScore(rowIndex, columnIndex, testScore, QuintileName);
                                }
                            }
                        }

                    }
                }

                for (int appendReportCounter = 0; appendReportCounter < appendReportList.Length; appendReportCounter++)
                {
                    try
                    {

                        ResearchAnalystReport researchAnalystReport = appendReportList[appendReportCounter];

                        //blank column
                        blankColumn++;
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, "");
                        excelFile.SetCellWidth(rowIndex, columnIndex, 15);

                        //find the song
                        CMM.NPG.Song mashupSong = NPG.Song.FindByMediabaseSongID(researchAnalystReport.UniqueSongList, song.MediabaseSongID);

                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutCell(researchAnalystReport, excelFile, mashupSong, rowIndex, columnIndex,"");
                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionCell(researchAnalystReport, excelFile, mashupSong, rowIndex, columnIndex, 0,"");
                    }
                    catch { }
                }
                

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.MediabaseSongID, "mbsid");


                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, song.MusicPointID, "mbsid");

            }


            int filterRowCount = testSongList.Length + 1;
            excelFile.SetFilter(headerRowIndex, filterRowCount, 0, maxColumnIndex);

            #endregion

            /*************************************************************************/
            //ARCH MOVEMENT TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, archTabName2);
            excelFile.SetZoom(80);
            excelFile.CMMWorkbook.EnableCalculation = true;
            excelFile.FreezePane(1, 1);
            #endregion
            rowIndex = 0;
            columnIndex = -1;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Category", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Old", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "New", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);


            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_ADDS_TO_CATEOGRY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            excelFile.WriteCellData(rowIndex, columnIndex + 1, "", "center", "OMT_SORT_SHEET_ADDS_TO_CATEOGRY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex + 1, 125);
            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Adds To\nCategory", "center", "OMT_SORT_SHEET_ADDS_TO_CATEOGRY_HEADER");
            columnIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            excelFile.WriteCellData(rowIndex, columnIndex + 1, "", "center", "OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex + 1, 125);
            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Moves From\nCategory", "center", "OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER");
            columnIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            excelFile.WriteCellData(rowIndex, columnIndex + 1, "", "center", "OMT_SORT_SHEET_MOVES_FROM_CATEGORY_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex + 1, 125);
            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Total Change\n Category", "center", "OMT_SORT_SHEET_TOTAL_CHANGES_TO_CATEGORY_HEADER");
            columnIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Per Hour", "center", "OMT_SORT_SHEET_PER_HOUR_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "T/O", "center", "OMT_SORT_SHEET_PER_HOUR_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "New Per\nHour", "center", "OMT_SORT_SHEET_PER_HOUR_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);


            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "New\nT/O", "center", "OMT_SORT_SHEET_PER_HOUR_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            string localNewColumnHeaderLetter = "";
            string localOldColumnHeaderLetter = "";
            string previousColumnHeaderLetter = "";
            string omtSortNewColumnHeaderLetter = "";
            string oldSortOldColumnHeaderLetter = "";

            for (int categoryCounter = 0; categoryCounter < songCategories.Length; categoryCounter++)
            {
                SongCategory songCategory = songCategories[categoryCounter];

                rowIndex++;

                columnIndex = -1;

                string deltaColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(deltaColumnIndex + 1);

                string writeFormula4 = "";

                string styleName = "OMT_SORT_SHEET_CATEGORY_ROW_EVEN";
                if (Functions.IsOddNumber(rowIndex))
                {
                    styleName = "OMT_SORT_SHEET_CATEGORY_ROW_ODD";
                }

                writeFormula4 = "='" + archTabName1 + "'!A" + (rowIndex + 1);

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");


                oldSortOldColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(oldCategoryColumnIndex + 1);

                writeFormula4 = "=COUNTIFS('OMT Sort'!$" + oldSortOldColumnHeaderLetter + ":$" + oldSortOldColumnHeaderLetter + ",$A" + (rowIndex + 1) + ")";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                int localOldColumnHeader = columnIndex;
                localOldColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(localOldColumnHeader + 1);


                //new
                omtSortNewColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(newCategoryColumnIndex + 1);

                writeFormula4 = "=COUNTIFS('OMT Sort'!$" + omtSortNewColumnHeaderLetter + ":$" + omtSortNewColumnHeaderLetter + ",$A" + (rowIndex + 1) + ")";

                columnIndex++;
                int localNewColumnHeader = columnIndex;
                localNewColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(localNewColumnHeader + 1);

                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                //Adds To Category
                writeFormula4 = "=COUNTIFS('OMT Sort'!" + deltaColumnLetter + ":" + deltaColumnLetter + ",\"YES\",'OMT Sort'!" + omtSortNewColumnHeaderLetter + ":" + omtSortNewColumnHeaderLetter + ",$A" + +(rowIndex + 1) + ")";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                columnIndex++;
                writeFormula4 = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + " /$" + localNewColumnHeaderLetter + (rowIndex + 1) + ",0)";
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.CellFormat("percentage-one-decimal");


                //Moves From\nCategory
                writeFormula4 = "=COUNTIFS('OMT Sort'!" + deltaColumnLetter + ":" + deltaColumnLetter + ",\"YES\",'OMT Sort'!" + oldSortOldColumnHeaderLetter + ":" + oldSortOldColumnHeaderLetter + ",$A" + (rowIndex + 1) + ")";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                writeFormula4 = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + " /$B" + (rowIndex + 1) + ",0)";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.CellFormat("percentage-one-decimal");

                //Total Change\n Category
                writeFormula4 = "=$" + localNewColumnHeaderLetter + (rowIndex + 1) + "-$" + localOldColumnHeaderLetter + (rowIndex + 1);
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                writeFormula4 = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + "/$" + localNewColumnHeaderLetter + (rowIndex + 1) + ",0)";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.CellFormat("percentage-one-decimal");

                //Per Hour
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, 0, "two-decimal", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                //T/O
                previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                writeFormula4 = "=IFERROR($" + localOldColumnHeaderLetter + (rowIndex + 1) + "/$" + previousColumnHeaderLetter + (rowIndex + 1) + ",0)";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.CellFormat("two-decimal");

                //New Per\nHour
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, 0, "two-decimal", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                //"New\nT/O"
                previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                writeFormula4 = "=IFERROR($" + localNewColumnHeaderLetter + (rowIndex + 1) + "/$" + previousColumnHeaderLetter + (rowIndex + 1) + ",0)";
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula4, "formula", styleName);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.CellFormat("two-decimal");


            }

            //cummary row
            columnIndex = -1;
            columnIndex++;
            string writeFormula;

            rowIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Totals", "center", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");

            //old
            columnIndex++;
            string currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");


            //new
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            //Adds To Category
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            columnIndex++;
            writeFormula = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + " /$" + localNewColumnHeaderLetter + (rowIndex + 1) + ",0)";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            excelFile.CellFormat("percentage-one-decimal");

            //Moves From\nCategory
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + " /$B" + (rowIndex + 1) + ",0)";
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            excelFile.CellFormat("percentage-one-decimal");

            //Total Change\n Category
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");


            previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=IFERROR($" + previousColumnHeaderLetter + (rowIndex + 1) + "/$" + localNewColumnHeaderLetter + (rowIndex + 1) + ",0)";
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            excelFile.CellFormat("percentage-one-decimal");





            //Per Hour
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            //T/O
            previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=IFERROR($" + localOldColumnHeaderLetter + (rowIndex + 1) + "/$" + previousColumnHeaderLetter + (rowIndex + 1) + ",0)";
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            //New Per\nHour
            columnIndex++;
            currentColumnINdexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=SUM($" + currentColumnINdexLetter + "2:$" + currentColumnINdexLetter + rowIndex + ")";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            //New\nT/O
            previousColumnHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            writeFormula = "=IFERROR($" + localNewColumnHeaderLetter + (rowIndex + 1) + "/$" + previousColumnHeaderLetter + (rowIndex + 1) + ",0)";
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            #endregion

            /*************************************************************************/
            //ARCH GRID TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, archTabName1);
            excelFile.SetZoom(80);
            excelFile.CMMWorkbook.EnableCalculation = true;

            excelFile.FreezePane(1, 1);
            #endregion

            //initila
            rowIndex = 0;
            columnIndex = -1;

            //build the header
            #region
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Category", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            for (int soundCodeCounter = 0; soundCodeCounter < soundCodeList.Length; soundCodeCounter++)
            {
                SoundCode soundCode = soundCodeList[soundCodeCounter];

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, soundCode.SoundCodeName, "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 100);
            }

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Total", "center", "OMT_SORT_SHEET_SONG_CODE_TOTAL_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            #endregion

            //data
            #region
            columnIndex = -1;
            columnIndex++;
            int firstCategoryColumn = -1;
            for (int categoryCounter = 0; categoryCounter < songCategories.Length; categoryCounter++)
            {
                SongCategory songCategory = songCategories[categoryCounter];
                columnIndex = -1;
                columnIndex++;
                rowIndex++;

                string styleName = "OMT_SORT_SHEET_CATEGORY_ROW_EVEN";
                if (Functions.IsOddNumber(rowIndex))
                {
                    styleName = "OMT_SORT_SHEET_CATEGORY_ROW_ODD";
                }

                excelFile.WriteCellData(rowIndex, columnIndex, songCategory.SongCategoryName, "center", styleName);
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);

                for (int soundCodeCounter = 0; soundCodeCounter < soundCodeList.Length; soundCodeCounter++)
                {
                    SoundCode soundCode = soundCodeList[soundCodeCounter];


                    columnIndex++;
                    if (firstCategoryColumn == -1)
                    {
                        firstCategoryColumn = columnIndex;
                    }
                    string oldCategoryColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(oldCategoryColumnIndex);
                    string newCategoryColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(newCategoryColumnIndex + 1);
                    string songCodeColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(songCodeColumnIndex + 1);
                    string categoryHeaderLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);

                    string formula = "=COUNTIFS('OMT Sort'!$" + newCategoryColumnLetter + ":$" + newCategoryColumnLetter + ",$A" + (rowIndex + 1) + ",'OMT Sort'!$" + songCodeColumnLetter + ":$" + songCodeColumnLetter + ", " + categoryHeaderLetter + "$1)";


                    excelFile.WriteCellData(rowIndex, columnIndex, formula, "formula", styleName);
                    excelFile.CellAlignment(rowIndex, columnIndex, "center");
                    excelFile.SetCellWidth(rowIndex, columnIndex, 80);

                }



                int lastCategoryColumn = columnIndex;
                string firstCtagoryColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(firstCategoryColumn + 1);
                string lastCtagoryColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(lastCategoryColumn + 1);
                string totalFormula = "=SUM($" + firstCtagoryColumnLetter + (rowIndex + 1) + ":$" + lastCtagoryColumnLetter + (rowIndex + 1) + ")";


                //total
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, totalFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            }

            #endregion

            //summary row
            #region
            rowIndex++;
            columnIndex = -1;
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Total", "center", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            for (int soundCodeCounter = 0; soundCodeCounter < soundCodeList.Length; soundCodeCounter++)
            {

                columnIndex++;

                string columnLeader = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                string writeFormula3 = "=SUM(" + columnLeader + "$2:" + columnLeader + "$" + (rowIndex) + ")";

                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula3, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
                excelFile.SetCellWidth(rowIndex, columnIndex, 125);
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
            }

            //total
            columnIndex++;
            string columnLeader2 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
            string writeFormula2 = "=SUM(" + columnLeader2 + "$2:" + columnLeader2 + "$" + (rowIndex) + ")";

            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula2, "formula", "OMT_SORT_SHEET_SOUND_CODE_TOTAL");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            #endregion
            #endregion

            /*************************************************************************/
            //ARCH MATRIX TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, archTabName3);
            excelFile.SetZoom(80);
            excelFile.CMMWorkbook.EnableCalculation = true;
            excelFile.FreezePane(2, 2);

            #endregion
            rowIndex = 0;
            columnIndex = -1;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "");

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Moving From");
            excelFile.MergeColumnData(rowIndex, columnIndex, songCategories.Length + 1, "Moving From", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");


            rowIndex++;
            columnIndex = -1;

            columnIndex++;
            excelFile.MergeRowData(rowIndex, columnIndex, songCategories.Length + 1, "Moving To", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Category", "center", "OMT_SORT_SHEET_SONG_CODE_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 100);
            int categoryRowIndex = 1;

            for (int counter = 0; counter < songCategories.Length; counter++)
            {
                CMM.SongCategory songCategory = songCategories[counter];
                categoryRowIndex++;
                writeFormula = "='" + archTabName1 + "'!A" + categoryRowIndex;

                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SONG_CODE_HEADER");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");
            }

            columnIndex++;
            excelFile.WriteCellData(rowIndex - 1, columnIndex, "", "center", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.WriteCellData(rowIndex, columnIndex, "New Total", "center", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 100);

            columnIndex = 1;
            categoryRowIndex = 1;

            int mainHeaderColumn = 2;
            for (int counter = 0; counter < songCategories.Length; counter++)
            {
                CMM.SongCategory songCategory = songCategories[counter];
                rowIndex++;
                columnIndex = 1;



                categoryRowIndex++;
                writeFormula = "='" + archTabName1 + "'!A" + categoryRowIndex;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SONG_CODE_HEADER");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

                for (int secondCounter = 0; secondCounter < songCategories.Length; secondCounter++)
                {
                    CMM.SongCategory songCategory2 = songCategories[secondCounter];


                    columnIndex++;
                    string currentColumnIndexLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                    writeFormula = "=COUNTIFS('OMT Sort'!$" + oldSortOldColumnHeaderLetter + ":$" + oldSortOldColumnHeaderLetter + "," + currentColumnIndexLetter + "$" + mainHeaderColumn + ",'OMT Sort'!$" + omtSortNewColumnHeaderLetter + ":$" + omtSortNewColumnHeaderLetter + ",$B" + (rowIndex + 1) + ")";

                    string styleName = "OMT_SORT_SHEET_CATEGORY_ROW_EVEN";
                    if (Functions.IsOddNumber(rowIndex))
                    {
                        styleName = "OMT_SORT_SHEET_CATEGORY_ROW_ODD";
                    }
                    if (songCategory.SongCategoryName == songCategory2.SongCategoryName)
                    {
                        styleName = "OMT_SORT_SHEET_CATEGORY_TOTAL";
                    }
                    excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", styleName);
                    excelFile.CellAlignment(rowIndex, columnIndex, "center");
                }

                columnIndex++;

                string columnLetter1 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);

                writeFormula = "=SUM($C" + (rowIndex + 1) + ":$" + columnLetter1 + (rowIndex + 1) + ")";

                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");

            }



            //summary row 1
            columnIndex = -1;
            rowIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_SUMMARY_ORANGE");

            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Old Total", "center", "OMT_SORT_SHEET_SUMMARY_ORANGE");
            excelFile.SetCellWidth(rowIndex, columnIndex, 100);
            columnIndex++;

            for (int counter = 0; counter < songCategories.Length; counter++)
            {
                CMM.SongCategory songCategory = songCategories[counter];


                string columnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);

                writeFormula = "=SUM(" + columnLetter + "$3:" + columnLetter + "$" + rowIndex + ")";


                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SUMMARY_ORANGE");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");


            }
            columnIndex++;
            string columnLetter2 = "";

            columnLetter2 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);

            writeFormula = "=SUM($C" + (rowIndex + 1) + ":$" + columnLetter2 + (rowIndex + 1) + ")";

            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");



            //summary row 2
            columnIndex = -1;
            rowIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_SUMMARY_BLUE");

            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Total Saved", "center", "OMT_SORT_SHEET_SUMMARY_BLUE");
            excelFile.SetCellWidth(rowIndex, columnIndex, 100);
            columnIndex++;

            int categoryRowCounter = 2;
            for (int counter = 0; counter < songCategories.Length; counter++)
            {
                CMM.SongCategory songCategory = songCategories[counter];




                columnIndex++;
                string columnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);
                categoryRowCounter++;
                writeFormula = "=$" + columnLetter + "$" + categoryRowCounter;

                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SUMMARY_BLUE");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");


            }

            columnIndex++;


            columnLetter2 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);

            writeFormula = "=SUM($C" + (rowIndex + 1) + ":$" + columnLetter2 + (rowIndex + 1) + ")";

            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            columnIndex++;
            columnLetter2 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);
            writeFormula = "=IFERROR($" + columnLetter2 + (rowIndex + 1) + " /$" + columnLetter2 + (rowIndex) + ",0)";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            excelFile.CellFormat("percentage-one-decimal");


            //summary row 3
            columnIndex = -1;
            rowIndex++;

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_SUMMARY_GREEN");

            excelFile.MergeColumnData(rowIndex, columnIndex, 2, "Total Moved", "center", "OMT_SORT_SHEET_SUMMARY_GREEN");
            excelFile.SetCellWidth(rowIndex, columnIndex, 100);
            columnIndex++;

            for (int counter = 0; counter < songCategories.Length; counter++)
            {
                CMM.SongCategory songCategory = songCategories[counter];

                columnIndex++;

                string columnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex + 1);


                writeFormula = "=$" + columnLetter + (rowIndex - 1) + "- $" + columnLetter + (rowIndex);



                excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_SUMMARY_GREEN");
                excelFile.CellAlignment(rowIndex, columnIndex, "center");



            }
            columnIndex++;

            string columnLetter3 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);

            writeFormula = "=SUM($C" + (rowIndex + 1) + ":$" + columnLetter3 + (rowIndex + 1) + ")";

            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");

            columnIndex++;
            columnLetter2 = CMM.CMMExcel.ColumnIndexToColumnLetter(columnIndex);
            writeFormula = "=IFERROR($" + columnLetter2 + (rowIndex + 1) + " /$" + columnLetter2 + (rowIndex - 1) + ",0)";
            excelFile.WriteCellData(rowIndex, columnIndex, writeFormula, "formula", "OMT_SORT_SHEET_CATEGORY_TOTAL_HEADER");
            excelFile.CellAlignment(rowIndex, columnIndex, "center");
            excelFile.CellFormat("percentage-one-decimal");


            #endregion




            /*************************************************************************/
            //GSELECTOR TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "G Selector Coding");
            excelFile.FreezeHeader();
            excelFile.SetZoom(80);

            #endregion


            excelFile.WriteCellHeader(0, "Category", "", 75);
            excelFile.WriteCellHeader(1, "Title", "title");
            excelFile.WriteCellHeader(2, "Artist", "artist");
            excelFile.WriteCellHeader(3, "Tempo", "", 60);
            excelFile.WriteCellHeader(4, "Energy", "", 60);
            excelFile.WriteCellHeader(5, "Mood", "", 60);
            excelFile.WriteCellHeader(6, "Sound Code", "", 200);
            excelFile.WriteCellHeader(7, "Genre", "", 125);
            excelFile.WriteCellHeader(8, "MBSID", "mbsid");
            excelFile.WriteCellHeader(9, "MusicPointID", "number", 80);
            excelFile.WriteCellHeader(10, "Last\nUpdate", "date");
            excelFile.WriteCellHeader(11, "Link\nMBSID", "", 200);

            rowIndex = 0;

            for (int songCounter = 0; songCounter < gSelectorSongList.Length; songCounter++)
            {
                string styleName = "ALTERNATE_ROW_EVEN";

                if (Functions.IsOddNumber(songCounter))
                {
                    styleName = "ALTERNATE_ROW_ODD";
                }
                SongStationGSelectorSettting record = gSelectorSongList[songCounter];
                int cmmSongID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);
                string artistName = "";
                string songTitle = "";

                if (cmmSongID > 0)
                {
                    CMM.Song cmmSong = new Song(cmmSongID);
                    CMM.Artist cmmArtist = new CMM.Artist(cmmSong.ArtistID);
                    artistName = cmmArtist.ArtistName;
                    songTitle = cmmSong.SongTitle;
                }
                else
                {
                    artistName = record.ArtistName;
                    songTitle = record.SongTitle;
                }

                rowIndex++;

                excelFile.WriteCellData(rowIndex, 0, record.GSelectorCategory, "gselector-category", styleName);
                excelFile.WriteCellData(rowIndex, 1, songTitle, "title", styleName);
                excelFile.WriteCellData(rowIndex, 2, artistName, "artist", styleName);
                excelFile.WriteCellData(rowIndex, 3, record.GSelectorTempo, "gselector-tempo", styleName);
                excelFile.WriteCellData(rowIndex, 4, record.GSelectorEnergy,"gselector-energy", styleName);
                excelFile.WriteCellData(rowIndex, 5, record.GSelectorMood, "gselector-mood", styleName);
                excelFile.WriteCellData(rowIndex, 6, record.GSelectorSoundCode,"gselector-soundcode", styleName);
                excelFile.WriteCellData(rowIndex, 7, record.GSelectorGenre, "gselector-genre", styleName);
                excelFile.WriteCellData(rowIndex, 8, record.MediabaseSongID, "mbsid", styleName);
                excelFile.WriteCellData(rowIndex, 9, record.MusicPointID, "mbsid", styleName);
                excelFile.WriteCellData(rowIndex, 10, CMM.Functions.cmm_date(record.DateAdded), "date", styleName);

                if (record.MediabaseSongID == 0)
                {
                    string hyperLink = "http://intranet.criticalmassmedia.com/music-point/music-point-index.aspx?MusicPointID=" + record.MusicPointID;
                    excelFile.WriteCellDataHyperLink(rowIndex, 11, hyperLink, "Map Song", styleName);
                }
                else
                {
                    excelFile.WriteCellData(rowIndex, 11,"","",styleName);
                }


            }
            #endregion


            /*************************************************************************/
            //ARTIST TEST DATA TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "Artist Test Data");
            excelFile.SetZoom(80);
            excelFile.FreezePane(0, 1);

            OMTSortSheet.Artist[] artistList = OMTSortSheet.GetArtistList(projectID);
            CMM.ResponseList[] responseList = OMTSortSheet.GetResponseList(artistList);
            CMM.Test.TestBreakouts[] testBreakoutList = OMTSortSheet.GetTestBreakoutList(projectID);
            artistList = CMM.OMTSortSheet.ComputeArtistDataValues(projectID, artistList, testBreakoutList, responseList);

            int numMergeColumns = testBreakoutList.Length + 1;
            rowIndex = -1;
            #endregion

            for (int artistCounter = 0; artistCounter < artistList.Length; artistCounter++)
            {
                CMM.OMTSortSheet.Artist omtSortArtist = artistList[artistCounter];
                rowIndex++;
                excelFile.WriteCellData(rowIndex, 0, omtSortArtist.ArtistName);
                excelFile.MergeColumnData(rowIndex, 0, numMergeColumns, omtSortArtist.ArtistName, "center", "OMT_SORT_SHEET_ARTIST_HEADER");

                rowIndex++;
                columnIndex = -1;
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, "Responses","center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 230);

                for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];

                    columnIndex++;
                    string writeCell = testBreakout.Breakout.BreakoutName;
                    writeCell += "\n(" + testBreakout.Actual + ")";

                    excelFile.WriteCellData(rowIndex, columnIndex, writeCell,"center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                    excelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    excelFile.SetCellHeight(rowIndex, columnIndex, 77);
                }

                for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                {
                    CMM.ResponseList responseOption = responseList[responseCounter];
                    
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, responseOption.EnglishOptionText);
                    excelFile.SetCellWidth(rowIndex, columnIndex, 211);

                    for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                    {
                        CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];

                        if (testBreakout.TestBreakoutID == 1508047)
                        {
                            Console.WriteLine("dionx");
                        }
                        int totalBreakoutRecords = GetTotalBreakoutRecords(omtSortArtist, testBreakout.TestBreakoutID);
                        int totalResponseBreakoutRecords = GetTotalBreakoutRecords(omtSortArtist, testBreakout.TestBreakoutID, responseOption.SurveyQuestionResponseID);

                        double percentValue = Functions.cmm_divide(totalResponseBreakoutRecords, totalBreakoutRecords);
                        columnIndex++;
                        excelFile.WriteCellData(rowIndex, columnIndex, percentValue, "percentage");
                        excelFile.SetCellWidth(rowIndex, columnIndex, 55);
                    }
                }

                rowIndex++; //blank row between artist

            }
            #endregion



            /*************************************************************************/
            //LIKE A LOT SUMMARY TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "Like A Lot Summary");
            excelFile.SetZoom(80);
            excelFile.FreezePane(1, 1);

            rowIndex = -1;
            columnIndex = -1;
            #endregion

            //data option 6 in response list
            int surveyQuestionResponseID = OMTSortSheet.GetSurveyQuestionResponseIDbyValue(responseList, "6");

            rowIndex++;
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Artist", "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 230);

            for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
            {
                CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];

                columnIndex++;
                string writeCell = testBreakout.Breakout.BreakoutName;
                writeCell += "\n(" + testBreakout.Actual + ")";

                excelFile.WriteCellData(rowIndex, columnIndex, writeCell, "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 55);
                excelFile.SetCellHeight(rowIndex, columnIndex, 77);
            }

            for (int artistCounter = 0; artistCounter < artistList.Length; artistCounter++)
            {
                CMM.OMTSortSheet.Artist omtSortArtist = artistList[artistCounter];
                columnIndex = -1;

                rowIndex++;
                columnIndex++;
                excelFile.WriteCellData(rowIndex, columnIndex, omtSortArtist.ArtistName);
                excelFile.SetCellWidth(rowIndex, columnIndex, 230);

                for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];


                    int totalBreakoutRecords = GetTotalBreakoutRecords(omtSortArtist, testBreakout.TestBreakoutID);
                    int totalResponseBreakoutRecords = GetTotalBreakoutRecords(omtSortArtist, testBreakout.TestBreakoutID, surveyQuestionResponseID);

                    double percentValue = Functions.cmm_divide(totalResponseBreakoutRecords, totalBreakoutRecords);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, percentValue, "percentage");
                    excelFile.SetCellWidth(rowIndex, columnIndex, 55);
                }
            }


            if (artistList.Length > 0)
            {
                excelFile.SetFilter(0, artistList.Length, 0, testBreakoutList.Length + 1);
            }

            #endregion

            /*************************************************************************/
            //BREAKOUT to BREAKOUT TAB
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "Breakout To Breakout");
            excelFile.SetZoom(80);
            excelFile.FreezePane(1, 1);
            rowIndex = -1;
            columnIndex = -1;
            #endregion

            OMTSortSheet.BreakoutData[] breakoutDataList = OMTSortSheet.ComputeBreakoutValues(projectID, testBreakoutList);

            rowIndex++;
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "", "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");

            //header
            for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
            {
                CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];

                columnIndex++;
                string writeCell = testBreakout.Breakout.BreakoutName;
                writeCell += "\n(" + testBreakout.Actual + ")";

                excelFile.WriteCellData(rowIndex, columnIndex, writeCell, "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 55);
                excelFile.SetCellHeight(rowIndex, columnIndex, 77);
            }

            //each breakout
            for (int breakoutRowCounter = 0; breakoutRowCounter < testBreakoutList.Length; breakoutRowCounter++)
            {
                CMM.Test.TestBreakouts testRowBreakout = testBreakoutList[breakoutRowCounter];

                rowIndex++;
                columnIndex = -1;

                columnIndex++;
                string writeCell = testRowBreakout.Breakout.BreakoutName;
                writeCell = Functions.cmm_replace(writeCell, "line", " ");

                excelFile.WriteCellData(rowIndex, columnIndex, writeCell, "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 150);

                for (int breakoutColumnCounter = 0; breakoutColumnCounter < testBreakoutList.Length; breakoutColumnCounter++)
                {
                    CMM.Test.TestBreakouts testColumnBreakout = testBreakoutList[breakoutColumnCounter];


                    int numRecords = OMTSortSheet.GetNumberOfCrossBreakout(breakoutDataList, testRowBreakout.TestBreakoutID, testColumnBreakout.TestBreakoutID);

                    columnIndex++;

                    excelFile.WriteCellData(rowIndex, columnIndex, numRecords, "", "");
                    excelFile.SetCellWidth(rowIndex, columnIndex, 75);

                }
            }
            #endregion

            /*************************************************************************/
            //CUME/Core Tab
            /*************************************************************************/
            #region
            #region

            worksheetCounter++;
            excelFile.NewWorkSheet(worksheetCounter, "Cume and Core");
            excelFile.SetZoom(80);
            excelFile.FreezePane(1, 1);
            rowIndex = -1;
            columnIndex = -1;
            #endregion

            OMTSortSheet.StationData[] cumeData = OMTSortSheet.ComputeCumeData(projectID);
            OMTSortSheet.StationData[] coreData = OMTSortSheet.ComputeCoreData(projectID);

            rowIndex++;
            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "Station", "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 150);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "CUME", "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);

            columnIndex++;
            excelFile.WriteCellData(rowIndex, columnIndex, "CORE", "center", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
            excelFile.SetCellWidth(rowIndex, columnIndex, 125);


            //each cume station
            for (int cumeCounter = 0; cumeCounter < cumeData.Length; cumeCounter++)
            {
                OMTSortSheet.StationData cumeStation = cumeData[cumeCounter];

                rowIndex++;
                columnIndex = -1;

                columnIndex++;
                string writeCell = cumeStation.StationName;
                excelFile.WriteCellData(rowIndex, columnIndex, writeCell, "", "OMT_SORT_SHEET_ARTIST_BREAKOUT_HEADER");
                excelFile.SetCellWidth(rowIndex, columnIndex, 150);

                columnIndex++;
                int cumeCount = cumeStation.NumRecords;
                excelFile.WriteCellData(rowIndex, columnIndex, cumeCount, "center");

                columnIndex++;
                int coreCount = 0;
                for (int coreCounter = 0; coreCounter < coreData.Length; coreCounter++)
                {
                    OMTSortSheet.StationData coreStation = coreData[coreCounter];
                    if (coreStation.StationName == cumeStation.StationName)
                    {
                        coreCount = coreStation.NumRecords;
                        break;
                    }

                }
                excelFile.WriteCellData(rowIndex, columnIndex, coreCount, "center");

            }
            #endregion




            /*************************************************************************/
            //save and move on
            /*************************************************************************/
            excelFile.CMMWorkbook.EnableCalculation = true;
            excelFile.Save();


            /*************************************************************************/
            //save and move on and send email
            /*************************************************************************/
            #region
            CMM.Quintile.QuintileSetup quintileSetup = new Quintile.QuintileSetup(project.QuintileSetupID);
            string quintileSetupName = quintileSetup.QuintileSetupName;
            if (string.IsNullOrEmpty(quintileSetupName))
            {
                quintileSetupName = "N/A";
            }

            CMM.Quintile.QuintileSetup yearQuintileSetup = new Quintile.QuintileSetup(cmmStation.QuintileYearSetupID);
            string yearQuintileSetupName = yearQuintileSetup.QuintileSetupName;
            if (string.IsNullOrEmpty(yearQuintileSetupName))
            {
                yearQuintileSetupName = "N/A";
            }


            Email email = new Email(Email.INTRANET, 209);

            if (personnelID > 0)
            {
                Personnel personnel = new Personnel(personnelID);
                email.To = personnel.Email;
            }
            else
            {
                email.EmailRequestID = 179;
            }


            FileInfo fileInfo = new FileInfo(excelFile.SaveFileName);

            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0); ;
            fileDownloadLog.Update("CriticalMassMediaAppID", cmmApp.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileInfo.Name);
            string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download File",0);

            string appendReportMessage = "";
            for (int appendReportCounter = 0; appendReportCounter < appendReportList.Length; appendReportCounter++)
            {
                ResearchAnalystReport researchAnalystReport = appendReportList[appendReportCounter];
                
                if (string.IsNullOrEmpty(appendReportMessage))
                {
                    appendReportMessage = "<hr>NOTE: The following had customized Research Mashup appeneded to report.<br>The appended data was in this order:<br>";
                }

                CMM.Personnel appendPersonnel = new Personnel(researchAnalystReport.PersonnelID);
                appendReportMessage += appendPersonnel.Name + " - " + researchAnalystReport.ReportName + "<br>";
            }

            //get the missing breakout list
            string missingBreakoutList = GetMissingBreakouts(testBreakoutList);

            //get the breakout audit
            string breakoutAuditMessage = GetBreakoutAuditMessage(projectID);


            email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", projectFullName);
            email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", projectFullName);
            email.Message = Functions.cmm_replace(email.Message, "[QUINTILE_SETUP]", quintileSetupName);
            email.Message = Functions.cmm_replace(email.Message, "[YEAR_QUINTILE_SETUP]", yearQuintileSetupName);

            
            email.Message = Functions.cmm_replace(email.Message, "[APPEND_MESSAGE]", appendReportMessage);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_REPORT]", downloadLink);
            email.Message = Functions.cmm_replace(email.Message, "[BREAKOUT_AUDIT]", breakoutAuditMessage);
            email.Message = Functions.cmm_replace(email.Message, "[REQUIRED_BREAKOUT]", missingBreakoutList);
            
            email.CriticalMassMediaAppID = OMTSortSheet.CriticalMassMediaAppID;
            email.Send();
            #endregion
        }


        public static void SpinsProcessingEmail(int projectID, int personnelID)
        {
            Email email = new Email(Email.INTRANET, 342);

            if (personnelID > 0)
            {
                Personnel personnel = new Personnel(personnelID);
                email.To = personnel.Email;
            }
            else
            {
                email.EmailRequestID = 179;
            }

            CMM.Project project = new CMM.Project(projectID);

            email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", project.ProjectNameFull);
            email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", project.ProjectNameFull);
            email.CriticalMassMediaAppID = OMTSortSheet.CriticalMassMediaAppID;
            email.Send();
        }
        public static string GetFullFileName(CMM.CriticalMassMediaApp cmmApp, string fileName)
        {

            string fullPath = "";
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + "0" + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = fileName + "_" + Functions.DateTimeStamp() + ".xlsx";

                fullPath = folderPath + excelFileName;

            }
            catch
            {
            }

            return fullPath;
        }

        public static OMTSortSheet.Artist[] GetArtistList(int projectID)
        {
            CMM.Project project = new Project(projectID);
            project.LoadQuestions();

            CMM.SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;
            CMM.OMTSortSheet.Artist[] artistList = null;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                surveyQuestion.ValidRecord = false;

                string storeQuestion = surveyQuestion.StoreQuestion;
                int findLocation = Functions.FindStringLocation(storeQuestion, ":ARTIST");
                if (findLocation >= 0)
                {
                    surveyQuestion.ValidRecord = true;
                    storeQuestion = Functions.cmm_replace(storeQuestion, ":ARTIST", "");
                    surveyQuestion.StoreQuestion = storeQuestion;
                }
            }
            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord);


            artistList = new Artist[surveyQuestionList.Length];
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];

                string storeQuestion = surveyQuestion.StoreQuestion;
                artistList[counter] = new Artist();
                artistList[counter].ArtistName = surveyQuestion.EnglishText;
                artistList[counter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;

            }
            return artistList;
        }
        public static Test.TestBreakouts[] GetTestBreakoutList(int projectID)
        {
            CMM.Test.TestBreakouts[] testBreakoutList= CMM.Test.TestBreakouts.GetTestBreakoutsShowOrder(projectID);
            testBreakoutList = Array.FindAll(testBreakoutList, x => x.IncludeInOMTSort == true);

            for (int counter = 0; counter < testBreakoutList.Length; counter++)
            {
                CMM.Test.TestBreakouts testBreakout = testBreakoutList[counter];
                testBreakout.Breakout = new Breakout(testBreakout.BreakoutID);

            }
            return testBreakoutList;

        }
        public static CMM.ResponseList[] GetResponseList(OMTSortSheet.Artist[] artistList)
        {
            CMM.ResponseList[] responseList = new CMM.ResponseList[0];

            if (artistList.Length > 0)
            {
                SurveyQuestion surveyQuestion = new SurveyQuestion(artistList[0].SurveyQuestionID);
                surveyQuestion.GetResponseList();
                responseList = surveyQuestion.ResponseList;
            }


            return responseList;

        }
        public static OMTSortSheet.Artist[] ComputeArtistDataValues(int projectID, OMTSortSheet.Artist[] artistList, Test.TestBreakouts[] testBreakoutList, CMM.ResponseList[] responseList)
        {
            Project project = new Project(projectID);
            project.LoadQuestions();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            int totalOptions = testBreakoutList.Length * responseList.Length;


            CMM.SurveyQuestion[] breakoutSurveyQuestionList = project.SurveyQuestions;
            breakoutSurveyQuestionList = Array.FindAll(breakoutSurveyQuestionList, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_BREAKOUT);

            for (int artistCounter = 0; artistCounter < artistList.Length; artistCounter++)
            {
                OMTSortSheet.Artist artist = artistList[artistCounter];

                artist.ArtistDataList = new Artist.ArtistData[totalOptions];

                int optionCounter = -1;

                for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                {
                    CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];

                    for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                    {
                        CMM.ResponseList responseOption = responseList[responseCounter];

                        optionCounter++;
                        artist.ArtistDataList[optionCounter] = new Artist.ArtistData();
                        artist.ArtistDataList[optionCounter].TestBreakoutID = testBreakout.TestBreakoutID;
                        artist.ArtistDataList[optionCounter].SurveyQuestionResponseID = responseOption.SurveyQuestionResponseID;
                    }
                }

            }

            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            for (int artistCounter = 0; artistCounter < artistList.Length; artistCounter++)
            {
                OMTSortSheet.Artist artist = artistList[artistCounter];

                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    string userAnswer = userSurvey.GetData(artist.SurveyQuestionID);

                    int surveyQuestionResponseID = 0;

                    for (int responseCounter = 0; responseCounter <  responseList.Length; responseCounter++)
                    {
                        CMM.ResponseList responseOption = responseList[responseCounter];
                        if (responseOption.OptionValue == userAnswer)
                        {
                            surveyQuestionResponseID = responseOption.SurveyQuestionResponseID;
                            break;
                        }
                    }

                    if (surveyQuestionResponseID > 0)
                    {
                        for (int breakoutSurveyQuestionCounter = 0; breakoutSurveyQuestionCounter < breakoutSurveyQuestionList.Length; breakoutSurveyQuestionCounter++)
                        {
                            CMM.SurveyQuestion breakoutSurveyQuestion = breakoutSurveyQuestionList[breakoutSurveyQuestionCounter];
                            string breakoutUserAnswer = userSurvey.GetData(breakoutSurveyQuestion.SurveyQuestionID);

                            if (breakoutUserAnswer == "1")
                            {
                                int testBreakoutID = 0;
                                for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                                {
                                    CMM.Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                                    if (breakoutSurveyQuestion.BreakoutID == testBreakout.BreakoutID)
                                    {
                                        testBreakoutID = testBreakout.TestBreakoutID;
                                        break;
                                    }
                                }

                                if (testBreakoutID > 0)
                                {
                                    for (int optionCounter = 0; optionCounter < artist.ArtistDataList.Length; optionCounter++)
                                    {
                                        OMTSortSheet.Artist.ArtistData artistData = artist.ArtistDataList[optionCounter];

                                        if ((artistData.SurveyQuestionResponseID == surveyQuestionResponseID) && (artistData.TestBreakoutID == testBreakoutID))
                                        {
                                            artistData.NumRecords++;
                                        }
                                    }
                                }
                                
                            }
                        }
                    }


                }
            }


            return artistList;
        }

    
        public static OMTSortSheet.BreakoutData[] ComputeBreakoutValues(int projectID, Test.TestBreakouts[] testBreakoutList)
        {
            Project project = new Project(projectID);
            project.LoadQuestions();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();


            int totalOptions = testBreakoutList.Length * testBreakoutList.Length;
            OMTSortSheet.BreakoutData[] breakoutDataList = new BreakoutData[totalOptions];


            CMM.SurveyQuestion[] breakoutSurveyQuestionList = project.SurveyQuestions;
            breakoutSurveyQuestionList = Array.FindAll(breakoutSurveyQuestionList, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_BREAKOUT);

            int optionCounter = -1;
            for (int breakoutCounter1 = 0; breakoutCounter1 < testBreakoutList.Length; breakoutCounter1++)
            {
                Test.TestBreakouts testBreakout1 = testBreakoutList[breakoutCounter1];

                for (int breakoutCounter2 = 0; breakoutCounter2 < testBreakoutList.Length; breakoutCounter2++)
                {
                    Test.TestBreakouts testBreakout2 = testBreakoutList[breakoutCounter2];


                    optionCounter++;
                    breakoutDataList[optionCounter] = new BreakoutData();
                    breakoutDataList[optionCounter].TestBreakoutID1 = testBreakout1.TestBreakoutID;
                    breakoutDataList[optionCounter].TestBreakoutID2 = testBreakout2.TestBreakoutID;
                }
            }

            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            for (int counter = 0; counter < breakoutDataList.Length; counter++)
            {
                OMTSortSheet.BreakoutData breakoutData = breakoutDataList[counter];

                int surveyQuestionID1 = 0;
                int surveyQuestionID2 = 0;

                for (int surveyQuestionCounter = 0; surveyQuestionCounter < breakoutSurveyQuestionList.Length; surveyQuestionCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = breakoutSurveyQuestionList[surveyQuestionCounter];

                    for (int testBreakoutCounter = 0; testBreakoutCounter < testBreakoutList.Length; testBreakoutCounter++)
                    {
                        Test.TestBreakouts testBreakout = testBreakoutList[testBreakoutCounter];

                        if (breakoutData.TestBreakoutID1 == testBreakout.TestBreakoutID)
                        {
                            if (testBreakout.BreakoutID == surveyQuestion.BreakoutID)
                            {
                                surveyQuestionID1 = surveyQuestion.SurveyQuestionID;
                            }
                        }

                        if (breakoutData.TestBreakoutID2 == testBreakout.TestBreakoutID)
                        {
                            if (testBreakout.BreakoutID == surveyQuestion.BreakoutID)
                            {
                                surveyQuestionID2 = surveyQuestion.SurveyQuestionID;
                            }
                        }

                    }
                }
                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    string userAnswer1 = userSurvey.GetData(surveyQuestionID1);
                    string userAnswer2 = userSurvey.GetData(surveyQuestionID2);

                    if ((userAnswer1 == "1") && (userAnswer2=="1"))
                    {
                        breakoutData.NumRecords++;
                    }

                }
            }


            return breakoutDataList;
        }
        public static OMTSortSheet.StationData[] ComputeCumeData(int projectID)
        {
            Project project = new Project(projectID);
            project.LoadQuestions();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();
            OMTSortSheet.StationData[] cumeStationList = null;

            CMM.SurveyQuestion[] cumeSurveyQuestionList = project.SurveyQuestions;

            for (int counter = 0; counter < cumeSurveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = cumeSurveyQuestionList[counter];
                surveyQuestion.ValidRecord = false;

                int findLocation = Functions.FindStringLocation(surveyQuestion.StoreQuestion, ":CUME");
                if (findLocation > 0)
                {
                    surveyQuestion.ValidRecord = true;

                }
            }
            cumeSurveyQuestionList = Array.FindAll(cumeSurveyQuestionList, x => x.ValidRecord);
            cumeStationList = new StationData[cumeSurveyQuestionList.Length];
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            for (int counter = 0; counter < cumeSurveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = cumeSurveyQuestionList[counter];
                cumeStationList[counter] = new StationData();
                cumeStationList[counter].StationName = surveyQuestion.EnglishText;

                cumeStationList[counter].StationName = Functions.cmm_replace(cumeStationList[counter].StationName, " - ", " ");
                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    int userAnswer = Functions.cmm_cint(userSurvey.GetData(surveyQuestion.SurveyQuestionID));

                    if ((userAnswer > 0) && (userAnswer < 90))
                    {
                        cumeStationList[counter].NumRecords++;
                    }
                }
            }
        

            return cumeStationList;
        }
        public static OMTSortSheet.StationData[] ComputeCoreData(int projectID)
        {
            Project project = new Project(projectID);
            project.LoadQuestions();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();
            OMTSortSheet.StationData[] coreStationList = new StationData[0];
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            CMM.SurveyQuestion[] coreSurveyQuestionList = project.SurveyQuestions;
            CMM.SurveyQuestion coreSurveyQuestion = null;

            for (int counter = 0; counter < coreSurveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = coreSurveyQuestionList[counter];
                if (surveyQuestion.StoreQuestion == "CORE")

                {
                    coreSurveyQuestion = surveyQuestion;
                    break;
                }

            }

            if (coreSurveyQuestion == null)
            {
                return coreStationList;
            }

            coreSurveyQuestion.GetResponseList();

            coreStationList = new StationData[coreSurveyQuestion.ResponseList.Length];

            for (int counter = 0; counter < coreSurveyQuestion.ResponseList.Length; counter++)
            {
                CMM.ResponseList responseList = coreSurveyQuestion.ResponseList[counter];
                coreStationList[counter] = new StationData();
                coreStationList[counter].StationName = responseList.EnglishOptionText;
                coreStationList[counter].StationName = Functions.cmm_replace(coreStationList[counter].StationName, " - ", " ");

                int optionValue = Functions.cmm_cint(responseList.OptionValue);

                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    int userAnswer = Functions.cmm_cint(userSurvey.GetData(coreSurveyQuestion.SurveyQuestionID));

                    if (userAnswer== optionValue)
                    {
                        coreStationList[counter].NumRecords++;
                    }
                }
            }


            return coreStationList;
        }


        public static int GetNumberOfCrossBreakout(OMTSortSheet.BreakoutData[] breakoutDataList, int testBreakoutID1, int testBreakoutID2)
        {
            int numRecords = 0;

            for (int counter =0; counter < breakoutDataList.Length; counter++)
            {
                OMTSortSheet.BreakoutData breakoutData = breakoutDataList[counter];

                if (breakoutData.TestBreakoutID1 == testBreakoutID1)
                {
                    if (breakoutData.TestBreakoutID2 == testBreakoutID2)
                    {
                        numRecords = breakoutData.NumRecords;
                        break;
                    }
                }
            }

            return numRecords;

        }
        public static int GetSurveyQuestionResponseIDbyValue(CMM.ResponseList[] responseList, string optionValue)
        {
            for (int counter = 0; counter < responseList.Length; counter++)
            {
                CMM.ResponseList responseOption = responseList[counter];

                if (responseOption.OptionValue == optionValue)
                {
                    return responseOption.SurveyQuestionResponseID;
                }
            }

            return 0;
        }
        public static int GetTotalBreakoutRecords(OMTSortSheet.Artist omtArtist, int testBreakoutID)
        {
            int totalRecords = 0;

            for (int counter = 0; counter < omtArtist.ArtistDataList.Length; counter++)
            {
                CMM.OMTSortSheet.Artist.ArtistData artistData = omtArtist.ArtistDataList[counter];

                if (artistData.TestBreakoutID == testBreakoutID)
                {
                    totalRecords += artistData.NumRecords;
                }
            }

            return totalRecords;
        }
        public static int GetTotalBreakoutRecords(OMTSortSheet.Artist omtArtist, int testBreakoutID, int surveyQuestionResponseID)
        {
            int totalRecords = 0;

            for (int counter = 0; counter < omtArtist.ArtistDataList.Length; counter++)
            {
                CMM.OMTSortSheet.Artist.ArtistData artistData = omtArtist.ArtistDataList[counter];

                if ((artistData.TestBreakoutID == testBreakoutID) && (artistData.SurveyQuestionResponseID == surveyQuestionResponseID))
                {
                    totalRecords += artistData.NumRecords;
                }
            }

            return totalRecords;
        }
        public class Artist
        {
            public string ArtistName = "";
            public int SurveyQuestionID = 0;

            public ArtistData[] ArtistDataList = null;
            public Artist() { }


            public class ArtistData
            {

                public int SurveyQuestionResponseID = 0;
                public int TestBreakoutID = 0;
                public int NumRecords = 0;

                public ArtistData() { }
            }
        }

        public class BreakoutData
        {

            public int TestBreakoutID1 = 0;
            public int TestBreakoutID2 = 0;
            public int NumRecords = 0;

            public BreakoutData() { }
        }

        public class StationData
        {

            public string StationName = "";
            public int NumRecords = 0;

            public StationData() { }
        }

        public class GenreSheet
        {
            //mainly for denis

            public const int CriticalMassMediaAppID = 240;
            public GenreSheet()
            { }


            public static void BuildReport(int projectID, string startDate = "", string endDate = "", int personnelID = 0, int mediabaseFormatID = 0)
            {
                /*************************************************************************************/
                /*  This report was requestesd by Denis in May 2023 */
                /*  This report will take the RAW data file from Samma and add a tab with Genre */
                /*************************************************************************************/

                /***********************************************************************/
                /* some variables */
                /***********************************************************************/
                string today = Functions.Today();
                int showOrder = 0;

                /***********************************************************************/
                /* Get Project Information*/
                /***********************************************************************/
                Project project = new Project(projectID);
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Station cmmStation = new Station(salesOrder.StationID);

                if (mediabaseFormatID == 0)
                {
                    CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);
                    mediabaseFormatID = mediabaseStation.MediabaseFormatID;
                }

                /***********************************************************************/
                /* look in the raw data folder and find the raw data file to use */
                /***********************************************************************/
                #region
                string rawDataFile = "";
                string workFlowPath = CMM.WorkFlow.CreatePath(project, "Raw Data Files");
                CMM.WorkFlow.Files[] fileList = CMM.WorkFlow.GetFileList(workFlowPath);

                //loop through the files in the folder and get the full file name for 
                //each type
                for (int counter = 0; counter < fileList.Length; counter++)
                {
                    #region
                    WorkFlow.Files file = fileList[counter];
                    string lowerFileName = Functions.LowerCase(file.FileName);

                    if (Functions.FindStringLocation(lowerFileName, "rawdata") > 0)
                    {
                        if (Functions.FindStringLocation(lowerFileName, ".csv") > 0)
                        {
                            rawDataFile = file.FullPath;
                            break;
                        }
                    }
                    #endregion
                }

                if (string.IsNullOrEmpty(rawDataFile))
                {
                    return;
                }
                #endregion

                /********************************************************************************/
                /* Load the test songs and sort by TestSongID, which will be the proper order */
                /********************************************************************************/
                CMM.Test.TestSongs[] testSongList = CMM.Test.TestSongs.GetTestSongs(projectID);
                testSongList = testSongList.OrderBy(t => t.TestSongID).ToArray();

                /********************************************************************************/
                /* verify the dates, make last 30 days if nothing sent in */
                /********************************************************************************/
                #region
                if (string.IsNullOrEmpty(startDate))
                {
                    endDate = Functions.DateAdd(today, "d", -1);
                    startDate = Functions.DateAdd(endDate, "d", -30);
                }

                if (string.IsNullOrEmpty(endDate))
                {
                    endDate = Functions.DateAdd(today, "d", -1);
                }
                #endregion

                /********************************************************************************/
                /* get the spins based on the  */
                /********************************************************************************/
                CMM.Song.SpinsToDate[] spinList = CMM.Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(cmmStation.MediabaseStationID, startDate, endDate);

                /********************************************************************************/
                /* get the song genre temp list in case a song doesn't have a genre set, we can get it the old way */
                /********************************************************************************/
                CMM.SongGenreTempo[] songGenreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseFormatID);

                /***********************************************************************/
                /* convert the file to XLSX */
                /***********************************************************************/
                string newFilePath = CMM.CMMExcel.ConvertCSVtoXLSX(rawDataFile);

                /***********************************************************************/
                /* get the file infor */
                /***********************************************************************/
                FileInfo fileInfo = new FileInfo(newFilePath);

                /***********************************************************************/
                /* open the file under the new file name */
                /***********************************************************************/
                #region
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.OpenFile(fileInfo.FullName);

                cmmExcel.AddDefaultStyles(0, false);
                cmmExcel.SetCurrentWorksheet(0);
                cmmExcel.NewWorkSheet(1,"Song List");
                #endregion

                /***********************************************************************/
                /* header fields*/
                /***********************************************************************/
                #region
                int rowIndex = -1;
                int columnIndex = -1;

                rowIndex++;
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Song Order", "center", 65, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "center", 65, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "artist", 150, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Title", "title", 150, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Year", "year", 150, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Genre", "genre", 150, "CMM_HEADER");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Spins\n" + Functions.cmm_date(startDate) + "-" + Functions.cmm_date(endDate), "spins", 175, "CMM_HEADER");
                #endregion

                /***********************************************************************/
                /* data fields*/
                /***********************************************************************/
                #region
                for (int counter = 0; counter < testSongList.Length; counter++)
                {
                    CMM.Test.TestSongs testSong = testSongList[counter];
                    CMM.Song cmmSong = Song.SongByMediabaseSongID(testSong.MediabaseSongID);
                    CMM.Artist cmmArtist = new CMM.Artist(cmmSong.ArtistID);
                    CMM.Genre cmmGenre = new Genre(cmmSong.GenreID);

                    rowIndex++;
                    columnIndex = -1;

                    showOrder++;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, showOrder, "rank");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, testSong.MediabaseSongID, "rank");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName, "artist");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmSong.SongYear, "year");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmGenre.GenreName, "genre");

                    int spinCounts = 0;

                    Song.SpinsToDate spintoDate =  Song.SpinsToDate.FindRecord(spinList, testSong.MediabaseSongID);

                    spinCounts = spintoDate.ComputeAllDay();

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, spinCounts, "spins");
                }
                #endregion

                /***********************************************************************/
                /* save the file*/
                /***********************************************************************/
                cmmExcel.SaveFileName = fileInfo.FullName;
                cmmExcel.Save();

                /***********************************************************************/
                /* make sure folder is structure is built and move the file */
                /***********************************************************************/
                #region
                string saveToFolder = Globals.ClientSaveAsPath() + "0\\";
                Functions.DirectoryCreate(saveToFolder);

                saveToFolder += "genre-report\\";
                Functions.DirectoryCreate(saveToFolder);

                string fullSaveAs = saveToFolder + fileInfo.Name;
                Functions.FileCopy(fileInfo.FullName, fullSaveAs, true);

                FileInfo fileInfo2 = new FileInfo(cmmExcel.SaveFileName);

                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0); ;
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.OMTSortSheet.GenreSheet.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileInfo.Name);
                string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download File", 0);

                #endregion

                /***********************************************************************/
                /* send the emaile */
                /***********************************************************************/
                #region
                string projectNameFull = project.ProjectNameFull;

                CMM.Email cmmEmail = new Email(Email.INTRANET, 245);

                if (personnelID == 0)
                {
                    cmmEmail.EmailRequestID = 195;
                }
                else
                {
                    Personnel personnel = new Personnel(personnelID);
                    cmmEmail.To = personnel.Email;
                }


                cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[PROJECT_NAME]", projectNameFull);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[PROJECT_NAME]", projectNameFull);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[START_DATE]", Functions.cmm_date(startDate));
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[END_DATE]", Functions.cmm_date(endDate));
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[DOWNLOAD_REPORT]", downloadLink);
               
                cmmEmail.AttachmentLocation = fullSaveAs;
                cmmEmail.CriticalMassMediaAppID = OMTSortSheet.GenreSheet.CriticalMassMediaAppID;
                cmmEmail.Send();
                #endregion

            }

        }
    }
}
