using CMM.GSelectorCodingWebService;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using static CMM.Mediabase;
using static CMM.NPG;
using static CMM.ResearchAnalystReport;

namespace CMM
{    //**************************************************************************************//
    /* This is for the new connect version of NPG and use this class to streamline processing */
    //**************************************************************************************//

    public class NPG
    {
        public NPG()
        { }

        /*************************************************************************/
        public static void LoadAllProjectInformation(CMM.ResearchAnalystReport.Project[] npgProjectList)
        {
            for (int projectCounter = 0; projectCounter < npgProjectList.Length; projectCounter++)
            {
                CMM.ResearchAnalystReport.Project npgProject = npgProjectList[projectCounter];
                npgProject.ProjectInfo = new CMM.Project(npgProject.ProjectID);
                npgProject.ProjectInfo.LoadSalesOrder();
                npgProject.ProjectInfo.TestData = new CMM.Test.TestData(npgProject.ProjectID);
                npgProject.TestInfo = npgProject.ProjectInfo.TestData;
            }              
        }
        /*************************************************************************/

        /*************************************************************************/
        public static NPG.Song[] GetUniqueSongListFromSpinCount(CMM.Song.SpinsToDate[] spinCountList)
        {
            List<int> uniqueList = new List<int>();

            for (int counter = 0; counter < spinCountList.Length; counter++)
            {
                CMM.Song.SpinsToDate spinRecord = spinCountList[counter];
               
                uniqueList.Add(spinRecord.MediabaseSongID);
            }
            uniqueList = uniqueList.Distinct().ToList();

            NPG.Song[] songList = new NPG.Song[uniqueList.Count];

            for (int counter = 0; counter < songList.Length; counter++)
            {
                songList[counter] = new NPG.Song();
                songList[counter].MediabaseSongID = uniqueList[counter];
            }
            return songList;
        }
        public static NPG.Song[] GetUniqueSongListFromAirPlayLogs(CMM.MediabaseAirPlayLogs[] airPlayLogList)
        {
            List<int> uniqueList = new List<int>();

            for (int counter = 0; counter < airPlayLogList.Length; counter++)
            {
                CMM.MediabaseAirPlayLogs airPlayLog = airPlayLogList[counter];
               
                uniqueList.Add(airPlayLog.MediabaseSongID);

            }
            uniqueList = uniqueList.Distinct().ToList();

            NPG.Song[] songList = new NPG.Song[uniqueList.Count];

            for (int counter = 0; counter < songList.Length; counter++)
            {
                songList[counter] = new NPG.Song();
                songList[counter].MediabaseSongID = uniqueList[counter];

                
            }
            return songList;
        }
        public static NPG.Song[] GetUniqueSongListFromNPGSongList(NPG.Song[] npgSongList)
        {
            List<int> uniqueList = new List<int>();

            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];
                
                uniqueList.Add(npgSong.MediabaseSongID);

            }
            uniqueList = uniqueList.Distinct().ToList();

            NPG.Song[] songList = new NPG.Song[uniqueList.Count];

            for (int counter = 0; counter < songList.Length; counter++)
            {
                songList[counter] = new NPG.Song();
                songList[counter].MediabaseSongID = uniqueList[counter];
                
            }
            return songList;
        }
        public static NPG.Song[] GetNPGSongListFromTestSongList(Test.TestSongs[] testSongList)
        {
            NPG.Song[] npgSongList = new NPG.Song[testSongList.Length];

            for (int counter = 0; counter < testSongList.Length; counter++)
            {
                Test.TestSongs testSong = testSongList[counter];
                npgSongList[counter] = new Song();
                npgSongList[counter].MediabaseSongID = testSong.MediabaseSongID;
            }

            return npgSongList;
        }
        public static NPG.Song[] CombineTwoNPGSongList(NPG.Song[] ngpSongList1, NPG.Song[] npgSongList2, bool createUniqueList)
        {
            NPG.Song[] npgSongListTotal = null;
            int totalSongCounter = -1;

            if (ngpSongList1 == null)
            {
                npgSongListTotal = npgSongList2;
            }
            else
            {
                npgSongListTotal = new NPG.Song[ngpSongList1.Length + npgSongList2.Length];
                for (int counter = 0; counter < ngpSongList1.Length; counter++)
                {
                    totalSongCounter++;
                    npgSongListTotal[totalSongCounter] = ngpSongList1[counter];
                }

                for (int counter = 0; counter < npgSongList2.Length; counter++)
                {
                    totalSongCounter++;
                    npgSongListTotal[totalSongCounter] = npgSongList2[counter];
                }

            }

            

            if (createUniqueList)
            {
                npgSongListTotal = GetUniqueSongListFromNPGSongList(npgSongListTotal);
            }

            return npgSongListTotal;
        }
        public static NPG.Song[] MergeMasterMediabaseSongs(NPG.Song[] ngpSongList, bool createUniqueList)
        {
            //get list of master songs
            CMM.Song[] masterSongList = CMM.Song.SongsWithMasterMediabaseID();
            NPG.Song[] npgSongListTotal = null;

            //create new array
            npgSongListTotal = new NPG.Song[ngpSongList.Length];
            
            //loop
            for (int songCounter = 0; songCounter < npgSongListTotal.Length; songCounter++)
            {
                NPG.Song npgSong = npgSongListTotal[songCounter];
                for (int masterCounter = 0; masterCounter < masterSongList.Length; masterCounter++)
                {
                    CMM.Song masterSong = masterSongList[masterCounter];

                    //if we foudn a match, update it to the Masster Mediabase Song ID
                    if (npgSong.MediabaseSongID == masterSong.MediabaseSongID)
                    {
                        npgSong.MediabaseSongID = masterSong.MasterMediabaseSongID;
                    }
                }
            }
            
              
            if (createUniqueList)
            {
                npgSongListTotal = GetUniqueSongListFromNPGSongList(npgSongListTotal);
            }

            return npgSongListTotal;
        }

        public static CMM.SongCategory[] GetUniqueCategoryListFromSongList(CMM.NPG.Song[] npgSongList)
        {
            List<string> uniqueList = new List<string>();

            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                CMM.NPG.Song npgSong = npgSongList[counter];

                uniqueList.Add(npgSong.SongCategoryName);

            }
            uniqueList = uniqueList.Distinct().ToList();

            CMM.SongCategory[] songCategorieList = new CMM.SongCategory[uniqueList.Count];

            for (int counter = 0; counter < songCategorieList.Length; counter++)
            {
                songCategorieList[counter] = new CMM.SongCategory();
                songCategorieList[counter].SongCategoryName = uniqueList[counter];


            }
            return songCategorieList;
        }

        /*************************************************************************/

        /*************************************************************************/
        public static NPG.Song[] SetQuintileByAverageScore(NPG.Song[] npgSongList)
        {
            //loop through the list and get the score index and 
            CMM.Quintile[] quintileList = new CMM.Quintile[npgSongList.Length];

            //load up the array
            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];

                quintileList[counter] = new CMM.Quintile();
                quintileList[counter].Value = npgSong.AverageScore;
                quintileList[counter].QuintileValue = 0;
            }

            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList);
            
            //now loop back through and set the individual records
            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    CMM.Quintile quintile = quintileList[quintileCounter];

                   
                    if (npgSong.AverageScore == quintile.Value)
                    {
                        npgSong.AverageScoreStyleName = Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }

                }

            }


            return npgSongList;


        }
        public static NPG.Song[] SetQuintileByAverageScoreRank(NPG.Song[] npgSongList)
        {
            //loop through the list and get the score index and 
            CMM.Quintile[] quintileList = new CMM.Quintile[npgSongList.Length];

            Array.Sort(npgSongList, delegate (NPG.Song x, NPG.Song y) { return x.AverageScoreRank.CompareTo(y.AverageScoreRank); });

            //load up the array
            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];

                quintileList[counter] = new CMM.Quintile();
                quintileList[counter].Value = npgSong.AverageScoreRank;
                quintileList[counter].QuintileValue = 0;
            }

            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList, 0);

            //now loop back through and set the individual records
            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    CMM.Quintile quintile = quintileList[quintileCounter];

                    if (npgSong.AverageScoreRank == quintile.Value)
                    {
                        npgSong.AverageScoreRankStyleName = Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }
                }
            }
            return npgSongList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static NPG.Song[] SetQuintileByYear(NPG.Song[] npgSongList, int stationID)
        {
            CMM.Station station = new Station(stationID);
            
            if (station.QuintileYearSetupID > 0)
            {
                CMM.Quintile.QuintileSetup yearQuintileSetup = new CMM.Quintile.QuintileSetup(station.QuintileYearSetupID);
                npgSongList = CMM.Quintile.SetQuintileByYear(npgSongList, yearQuintileSetup);
            }
            else
            {
                for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = npgSongList[songCounter];
                    npgSong.Year = Functions.cmm_cint(npgSong.SongInformation.SongYear);
                }
            }


            return npgSongList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static NPG.Song[] SetQuintileByQuintileRollup(NPG.Song[] npgSongList)
        {            
            for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
            {
                NPG.Song npgSong = npgSongList[songCounter];
                double quintileRollupValue = npgSong.QuintileRollupValue;
               
                if (quintileRollupValue > 0)
                {
                    if (quintileRollupValue <= 1.059)
                    {
                        npgSong.QuintileRollupQuintile = 1;
                    }
                    else
                    {
                        if (quintileRollupValue <= 2.059)
                        {
                            npgSong.QuintileRollupQuintile = 2;
                        }
                        else
                        {
                            if (quintileRollupValue <= 3.059)
                            {
                                npgSong.QuintileRollupQuintile = 3;
                            }
                            else
                            {
                                if (quintileRollupValue <= 4.059)
                                {
                                    npgSong.QuintileRollupQuintile = 4;
                                }
                                else
                                {
                                    npgSong.QuintileRollupQuintile = 5;
                                }
                            }
                                                            
                        }
                            
                    }
                }
                npgSong.QuintileRollupStyleName = Quintile.SetQuintileStyleName(npgSong.QuintileRollupQuintile,false);
            }
           


            return npgSongList;
        }
        /*************************************************************************/

        public static NPG.Song[] SetQuintileBySpin(NPG.Song[] npgSongList, int spinIndex)
    {

        //loop through the list and get the score index and 
        Quintile[] quintileList = new Quintile[npgSongList.Length];

        //load up the array
        for (int counter = 0; counter < npgSongList.Length; counter++)
        {
            NPG.Song npgSong = npgSongList[counter];
                SpinCountDayPart spinCount = npgSong.SpinCounts[spinIndex];

            quintileList[counter] = new Quintile();
            quintileList[counter].Value = spinCount.TotalSpins;
            quintileList[counter].QuintileValue = 0;
        }


        //get rid of any records without a value
        quintileList = Array.FindAll(quintileList, x => x.Value > 0);

        //let's set the quintiles
        quintileList = CMM.Quintile.SetQuintiles(quintileList);

        //now loop back through and set the individual records
        for (int counter = 0; counter < npgSongList.Length; counter++)
        {
            NPG.Song npgSong = npgSongList[counter];
            SpinCountDayPart spinCount = npgSong.SpinCounts[spinIndex];

            //loop through the quintiles to find the same value
            for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
            {
                Quintile quintile = quintileList[quintileCounter];

                if (spinCount.TotalSpins == quintile.Value)
                {
                    spinCount.Quintile = quintile.QuintileValue;
                    spinCount.QuintileStyle = CMM.Quintile.SetQuintileStyleName(spinCount.Quintile, true);
                    break;
                }

            }

        }

        //now loop back through and set the individual records
        for (int counter = 0; counter < npgSongList.Length; counter++)
        {
            NPG.Song npgSong = npgSongList[counter];
                SpinCountDayPart spinCount = npgSong.SpinCounts[spinIndex];

            //loop through the quintiles to find the same value
            for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
            {
                Quintile quintile = quintileList[quintileCounter];

                if ((spinCount.TotalSpins > 0) && (spinCount.Quintile == 0))
                {
                    spinCount.Quintile = 5;
                    spinCount.QuintileStyle = CMM.Quintile.SetQuintileStyleName(spinCount.Quintile, true);
                    break;
                }

            }

        }

        return npgSongList;


    }
   

        /*************************************************************************/


        /*************************************************************************/
        public static CMM.Song.SpinsToDate[] SetQuintileBySongSpinCount(CMM.Song.SpinsToDate[] songList)
        {
            CMM.Quintile.QuintileSetup quintileSetup = new CMM.Quintile.QuintileSetup();

            //loop through the list and get the score index and 
            Quintile[] quintileList = new Quintile[songList.Length];

            //load up the array
            for (int counter = 0; counter < songList.Length; counter++)
            {
                CMM.Song.SpinsToDate spinCounter = songList[counter];

                quintileList[counter] = new Quintile();
                quintileList[counter].Value = spinCounter.ComputedSpinCount;
                quintileList[counter].QuintileValue = 0;
            }


            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList);
            
            //now loop back through and set the individual records
            for (int counter = 0; counter < songList.Length; counter++)
            {
                CMM.Song.SpinsToDate spinCount = songList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    Quintile quintile = quintileList[quintileCounter];

                    if (spinCount.ComputedSpinCount == quintile.Value)
                    {
                        spinCount.QuintileValue = quintile.QuintileValue;
                        spinCount.SpinStyleName = CMM.Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }

                }

            }

            songList = SetRankBySpinCount(songList);

            return songList;


        }
        public static CMM.Song.SpinsToDate[] SetRankBySpinCount(CMM.Song.SpinsToDate[] songList)
        {
            int rankCount = 0;

            //sort the list, and the reverse it so the highest is first
            Array.Sort(songList, delegate (CMM.Song.SpinsToDate x, CMM.Song.SpinsToDate y) { return x.ComputedSpinCount.CompareTo(y.ComputedSpinCount); });
            Array.Reverse(songList);


            //now loop back through and set the individual records
            int currentValue = -1;
            int currentRankCounter = 0;

            for (int counter = 0; counter < songList.Length; counter++)
            {
                CMM.Song.SpinsToDate spinCount = songList[counter];
                rankCount++;

                //if
                if (spinCount.ComputedSpinCount <= 0)
                {
                    break;
                }

                if (currentValue != spinCount.ComputedSpinCount)
                {
                    currentRankCounter = rankCount;
                }

                spinCount.SpinRank = currentRankCounter;
                currentValue = spinCount.ComputedSpinCount;

            }

            return songList;


        }
        public static NPG.Song[] SetRankBySpinAverageAllStations(NPG.Song[] songList)
        {
            int rankCount = 0;

            //sort the list, and the reverse it so the highest is first
            Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SpinAverageStationsAllSpinCount.CompareTo(y.SpinAverageStationsAllSpinCount); });
            Array.Reverse(songList);


            //now loop back through and set the individual records
            int currentValue = -1;
            int currentRankCounter = 0;

            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];
                rankCount++;

                //if
                if (npgSong.SpinAverageStationsAllSpinCount <= 0)
                {
                    break;
                }

                if (currentValue != npgSong.SpinAverageStationsAllSpinCount)
                {
                    currentRankCounter = rankCount;
                }

                npgSong.SpinAverageStationsAllRank = currentRankCounter;
                currentValue = npgSong.SpinAverageStationsAllSpinCount;

            }

            return songList;


        }
        public static NPG.Song[] SetRankBySpinAverageSpunStations(NPG.Song[] songList)
        {
            int rankCount = 0;

            //sort the list, and the reverse it so the highest is first
            Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SpinAverageStationsSpunSpinCount.CompareTo(y.SpinAverageStationsSpunSpinCount); });
            Array.Reverse(songList);


            //now loop back through and set the individual records
            int currentValue = -1;
            int currentRankCounter = 0;

            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];
                rankCount++;

                //if
                if (npgSong.SpinAverageStationsSpunSpinCount <= 0)
                {
                    break;
                }

                if (currentValue != npgSong.SpinAverageStationsSpunSpinCount)
                {
                    currentRankCounter = rankCount;
                }

                npgSong.SpinAverageStationsSpunRank = currentRankCounter;
                currentValue = npgSong.SpinAverageStationsSpunSpinCount;

            }

            return songList;


        }
        public static NPG.Song[] SetRankByAverageScore(NPG.Song[] songList)
        {
            int rankCount = 0;

            //sort the list, and the reverse it so the highest is first
            Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.AverageScore.CompareTo(y.AverageScore); });
            Array.Reverse(songList);


            //now loop back through and set the individual records
            int currentValue = -1;
            int currentRankCounter = 0;

            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];
                rankCount++;

                //if
                if (npgSong.AverageScore <= 0)
                {
                    break;
                }

                if (currentValue != npgSong.AverageScore)
                {
                    currentRankCounter = rankCount;
                }

                npgSong.AverageScoreRank = currentRankCounter;
                currentValue = npgSong.AverageScore;

            }

            return songList;


        }
        public static NPG.Song[] SetRankByTAAScore(NPG.Song[] songList)
        {
            int rankCount = 0;

            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                NPG.Song song = songList[songCounter];
                double scoreForRank = song.TAAScore * 100000;
                song.TAAScoreForRank = CMM.Functions.cmm_cint(scoreForRank);

            }
            //sort the list, and the reverse it so the highest is first
            Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TAAScoreForRank.CompareTo(y.TAAScoreForRank); });
            Array.Reverse(songList);


            //now loop back through and set the individual records
            double currentValue = -1;
            int currentRankCounter = 0;

            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];
                rankCount++;

                //if
                if (npgSong.TAAScoreForRank <= 0)
                {
                    break;
                }

                if (currentValue != npgSong.TAAScoreForRank)
                {
                    currentRankCounter = rankCount;
                }

                npgSong.TAARank = currentRankCounter;
                currentValue = npgSong.TAAScoreForRank;

            }

            return songList;


        }

        public static NPG.Song[] SetDifferenceByTAASCore(NPG.Song[] songListMain, NPG.Song[] songListCheck)
        {

            for (int songCounter = 0; songCounter < songListMain.Length; songCounter++)
            {
                NPG.Song song = songListMain[songCounter];
                song.TAADifference = 0;
                
                int originalScore = Functions.cmm_cint(song.TAAScore * 100);
                int secondaryScore = -1;
                int scoreDifference = 0;

                //only check if we have an original score
                if (originalScore > 0)
                {
                    //find the same 
                    for (int secondaryCounter = 0; secondaryCounter < songListCheck.Length; secondaryCounter++)
                    {
                        NPG.Song secondarySong = songListCheck[secondaryCounter];
                        if (secondarySong.MediabaseSongID == song.MediabaseSongID)
                        {

                            secondaryScore = Functions.cmm_cint(secondarySong.TAAScore * 100);
                            
                            //if both don't have score
                            if (secondaryScore == 0)
                            {
                                song.TAADifference = 0;
                            }
                            else
                            {
                                scoreDifference = originalScore - secondaryScore;
                                if (scoreDifference > 0)
                                {
                                    song.TAADifferenceStyleName = "QUINTILE1";
                                    song.TAADifference = Functions.cmm_divide(scoreDifference, 100);
                                }
                                if (scoreDifference < 0)
                                {
                                    song.TAADifferenceStyleName = "QUINTILE5";
                                    song.TAADifference = Functions.cmm_divide(scoreDifference, 100);
                          //          song.TAADifference = song.TAADifference * -1; //to make it positive
                                }



                            }

                            break; //no longer need to look for more songs
                        }


                    }
                }

            }
            


            
            return songListMain;


        }
        /*************************************************************************/

        /*************************************************************************/
        public static CMM.NPG.Song[] SetQuintileByTAAAverageScore(NPG.Song[] songList)
        {
            CMM.Quintile.QuintileSetup quintileSetup = new CMM.Quintile.QuintileSetup();

            //loop through the list and get the score index and 
            CMM.Quintile[] quintileList = new CMM.Quintile[songList.Length];

            //load up the array
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                quintileList[counter] = new Quintile();
                quintileList[counter].Value = Functions.cmm_cint(npgSong.TAAAverage * 1000);
                quintileList[counter].QuintileValue = 0;
            }


            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList);

            //now loop back through and set the individual records
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    Quintile quintile = quintileList[quintileCounter];

                    int adjustedTAAAverageScore = Functions.cmm_cint(npgSong.TAAAverage * 1000);
                    if (adjustedTAAAverageScore == quintile.Value)
                    {
                        npgSong.TAAAverageStyleName = CMM.Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }

                }

            }

            return songList;


        }
        /*************************************************************************/

            /*************************************************************************/
        public static CMM.NPG.Song[] SetQuintileBySongSpinAverageAllStations(NPG.Song[] songList)
        {
            CMM.Quintile.QuintileSetup quintileSetup = new CMM.Quintile.QuintileSetup();

            //loop through the list and get the score index and 
            CMM.Quintile[] quintileList = new CMM.Quintile[songList.Length];

            //load up the array
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                quintileList[counter] = new Quintile();
                quintileList[counter].Value = npgSong.SpinAverageStationsAllSpinCount;
                quintileList[counter].QuintileValue = 0;
            }


            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList);
            
            //now loop back through and set the individual records
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    Quintile quintile = quintileList[quintileCounter];

                    if (npgSong.SpinAverageStationsAllSpinCount == quintile.Value)
                    {
                        npgSong.SpinAverageStationsAllStyleName = CMM.Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }

                }

            }

            return songList;


        }
        public static CMM.NPG.Song[] SetQuintileBySongSpinAverageSpunStations(NPG.Song[] songList)
        {
            CMM.Quintile.QuintileSetup quintileSetup = new CMM.Quintile.QuintileSetup();

            //loop through the list and get the score index and 
            CMM.Quintile[] quintileList = new CMM.Quintile[songList.Length];

            //load up the array
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                quintileList[counter] = new Quintile();
                quintileList[counter].Value = npgSong.SpinAverageStationsSpunSpinCount;
                quintileList[counter].QuintileValue = 0;
            }


            //get rid of any records without a value
            quintileList = Array.FindAll(quintileList, x => x.Value > 0);
            quintileList = CMM.Quintile.SetQuintiles(quintileList);
            
            //now loop back through and set the individual records
            for (int counter = 0; counter < songList.Length; counter++)
            {
                NPG.Song npgSong = songList[counter];

                //loop through the quintiles to find the same value
                for (int quintileCounter = 0; quintileCounter < quintileList.Length; quintileCounter++)
                {
                    Quintile quintile = quintileList[quintileCounter];

                    if (npgSong.SpinAverageStationsSpunSpinCount == quintile.Value)
                    {
                        npgSong.SpinAverageStationsSpunStyleName = CMM.Quintile.SetQuintileStyleName(quintile.QuintileValue, true);
                        break;
                    }

                }

            }

            return songList;


        }
        /*************************************************************************/

        /*************************************************************************/
        public static NPG.Song[] SetSongScores(NPG.Song[] npgSongList, CMM.ResearchAnalystReport.Project npgProject, int breakoutScaleID, ResearchAnalystReport.BreakoutMap[] breakoutMapList)
        {
            CMM.BreakoutScale breakoutScale = new BreakoutScale(breakoutScaleID);
            npgProject.ProjectInfo.LoadSalesOrder();
            CMM.Test.TestData testData = npgProject.TestInfo;
            
            CMM.Station cmmStation = new Station(npgProject.ProjectInfo.SalesOrderInformation.StationID);
            CMM.Quintile.QuintileSetup[] formatQuintileList = new Quintile.QuintileSetup[0];

            switch (npgProject.ProjectInfo.SalesOrderInformation.ProjectTypeID)
            {
                case CMM.Globals.CALLOUT:
                    formatQuintileList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, cmmStation.FormatID);
                    break;
                case CMM.Globals.OMT:
                    formatQuintileList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(17, cmmStation.FormatID);
                    break;

            }
            


            for (int breakoutMapCounter = 0; breakoutMapCounter < breakoutMapList.Length; breakoutMapCounter++)
            {
                ResearchAnalystReport.BreakoutMap breakoutMap = breakoutMapList[breakoutMapCounter];

                //if we found a mapping
                if ((breakoutMap.ProjectID == npgProject.ProjectID) && (breakoutMap.ProjectID > 0))
                {
                    CMM.BreakoutScale[] mapBreakoutScaleList = CMM.BreakoutScale.ListByBreakout(breakoutMap.MapToBreakoutID);

                    for (int breakoutScaleCounter = 0; breakoutScaleCounter < mapBreakoutScaleList.Length; breakoutScaleCounter++)
                    {
                        CMM.BreakoutScale mapBreakoutScale = mapBreakoutScaleList[breakoutScaleCounter];
                        if (mapBreakoutScale.BreakoutScaleNameID == breakoutScale.BreakoutScaleNameID)
                        {
                            breakoutScale = new BreakoutScale(mapBreakoutScale.BreakoutScaleID);
                            break;
                        }

                    }


                }
            }
            for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
            {
                NPG.Song npgSong = npgSongList[songCounter];

                //try and get the test score
                int testScore = GetTestScoreByMediabaseSongIDBreakoutScale(testData, npgSong.MediabaseSongID, breakoutScale);
                int quintileValue = GetTestQuintileByMediabaseSongIDBreakoutScale(testData, npgSong.MediabaseSongID, breakoutScale);

                
                npgSong.SongScore = testScore;
                
                npgSong.SongScoreStyleName = Quintile.SetQuintileStyleName(quintileValue, true);
                npgSong.SongScoreQuintile = quintileValue;
                npgSong.ProjectID = npgProject.ProjectInfo.ProjectID;
                npgSong.BreakoutScaleID = breakoutScaleID;

                int formatQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(formatQuintileList, npgSong.SongScore, npgSong.GRC);
                npgSong.SongScoreFormatQuintile = formatQuintile;
                npgSong.SongScoreFormatStyleName = Quintile.SetQuintileStyleName(formatQuintile, true);

            }

            return npgSongList;
        }
        public static int GetTestScoreByMediabaseSongIDBreakoutScale(CMM.Test.TestData testData, int mediabaseSongID, CMM.BreakoutScale breakoutScale)
        {
            int testScore = -1;

            //filter out the scores by medaibase songid
            CMM.Test.TestSongs[] tempTestSongs = Array.FindAll(testData.testSongs, x => x.MediabaseSongID == mediabaseSongID);

            if (tempTestSongs.Length > 0)
            {
                CMM.Test.TestSongs testSong = tempTestSongs[0];

                //filter out all the test scores for that song
                CMM.Test.TestScores[] tempTestScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);

                //filter out the breakout scores
                CMM.Test.TestScores[] breakoutTestScoreList = Array.FindAll(tempTestScores, x => x.BreakoutID == breakoutScale.BreakoutID);

                if (breakoutTestScoreList.Length > 0)
                {
                    CMM.Test.TestScores breakoutTestScore = breakoutTestScoreList[0];

                    switch (breakoutScale.BreakoutScaleNameID)
                    {
                        case 1:  //unf
                            return Functions.cmm_cint(breakoutTestScore.UNF);
                        case 2:  //NEG
                            return Functions.cmm_cint(breakoutTestScore.NEG);
                        case 3:  //DDL
                            return Functions.cmm_cint(breakoutTestScore.DDL);
                        case 4:  //NOP
                            return Functions.cmm_cint(breakoutTestScore.NOP);
                        case 5:  //LK
                            return Functions.cmm_cint(breakoutTestScore.LIK);
                        case 6:  //FAV
                            return Functions.cmm_cint(breakoutTestScore.FAV);
                        case 7:  //POP
                            return Functions.cmm_cint(breakoutTestScore.POP);
                        case 8:  //PTL
                            return Functions.cmm_cint(breakoutTestScore.PTL);
                        case 9:  //2POP
                            return Functions.cmm_cint(breakoutTestScore.POP2);
                        default:
                            return testScore;
                    }
                }
            }

            return testScore;
        }
        public static int GetTestQuintileByMediabaseSongIDBreakoutScale(CMM.Test.TestData testData, int mediabaseSongID, CMM.BreakoutScale breakoutScale)
        {
            int quintileValue = 0;

            //filter out the scores by medaibase songid
            CMM.Test.TestSongs[] tempTestSongs = Array.FindAll(testData.testSongs, x => x.MediabaseSongID == mediabaseSongID);

            if (tempTestSongs.Length > 0)
            {
                CMM.Test.TestSongs testSong = tempTestSongs[0];

                //filter out all the test scores for that song
                CMM.Test.TestScores[] tempTestScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);

                //filter out the breakout scores
                CMM.Test.TestScores[] breakoutTestScoreList = Array.FindAll(tempTestScores, x => x.BreakoutID == breakoutScale.BreakoutID);

                if (breakoutTestScoreList.Length > 0)
                {
                    CMM.Test.TestScores breakoutTestScore = breakoutTestScoreList[0];

                    switch (breakoutScale.BreakoutScaleNameID)
                    {
                        case 1:  //unf
                            return Functions.cmm_cint(breakoutTestScore.UNFQuintileValue);
                        case 2:  //NEG
                            return Functions.cmm_cint(breakoutTestScore.NEGQuintileValue);
                        case 3:  //DDL
                            return Functions.cmm_cint(breakoutTestScore.DDLQuintileValue);
                        case 4:  //NOP
                            return Functions.cmm_cint(breakoutTestScore.NOPQuintileValue);
                        case 5:  //LK
                            return Functions.cmm_cint(breakoutTestScore.LIKQuintileValue);
                        case 6:  //FAV
                            return Functions.cmm_cint(breakoutTestScore.FAVQuintileValue);
                        case 7:  //POP
                            return Functions.cmm_cint(breakoutTestScore.POPQuintileValue);
                        case 8:  //PTL
                            return Functions.cmm_cint(breakoutTestScore.PTLQuintileValue);
                        case 9:  //2POP
                           // return Functions.cmm_cint(breakoutTestScore.POP2QuintileValue);
                        default:
                            return quintileValue;
                    }
                }
            }

            return quintileValue;
        }
        public static Test.TestScores GetTestScoreByMediabaseSongID(CMM.Test.TestData testData, int mediabaseSongID, int breakoutID)
        {
            Test.TestScores testScore = new Test.TestScores();

            //filter out the scores by medaibase songid
            CMM.Test.TestSongs[] tempTestSongs = Array.FindAll(testData.testSongs, x => x.MediabaseSongID == mediabaseSongID);

            if (tempTestSongs.Length > 0)
            {
                CMM.Test.TestSongs testSong = tempTestSongs[0];

                //filter out all the test scores for that song
                CMM.Test.TestScores[] tempTestScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);

                //filter out the breakout scores
                CMM.Test.TestScores[] breakoutTestScoreList = Array.FindAll(tempTestScores, x => x.BreakoutID == breakoutID);

                if (breakoutTestScoreList.Length > 0)
                {
                    CMM.Test.TestScores breakoutTestScore = breakoutTestScoreList[0];

                    return breakoutTestScore;
                }
            }

            return testScore;
        }

        public static int GetTestSongID(CMM.Test.TestData testData, int mediabaseSongID)
        {
            int testSongID = -1;

            //filter out the scores by medaibase songid
            CMM.Test.TestSongs[] tempTestSongs = Array.FindAll(testData.testSongs, x => x.MediabaseSongID == mediabaseSongID);

            if (tempTestSongs.Length > 0)
            {
                testSongID = tempTestSongs[0].TestSongID;
            }
            

            return testSongID;
        }
        /*************************************************************************/



        /*************************************************************************/
        /*************************************************************************/
        public class Song
        {
            /*************************************************************************/
            public int MediabaseSongID = 0;

            /*-----------------------*/
            public CMM.Song SongInformation = null;

            /*-----------------------*/
            public string GRC = "U";
            public string GRCStyleName = "";


            /*-----------------------*/
            public string ArtistTitleStyleName = ""; //9.9.25


            /*-----------------------*/
            public int GenreID = 0;
            public string GenreName = "";

            public int BroadGenreID = 0;
            public string BroadGenreName = "";

            /*-----------------------*/
            public int TempoID = 0;
            public string TempoName = "";

            /* Year */
            public int Year = 0;
            public string YearStyleName = "";

            /* Era */
            public int EraTypeID = 1;
            public string EraTypeName = "";

            //SafeList Options     
            public bool IsInSafeList = false;
            public string SafeListStyleName = "";

            //song Categoery
            public string SongCategoryName = "";
            public string SongCategoryNameByDate = "";

            //TAA Scores
            public double TAAScore = 0;
            public string TAADate = "";
            public DateTime TAADateForSort;
            public string TAAStyleName = "";
            public int TAAQuintile = 0;
            public int TAARank = 0;
            public int TAAScoreForRank = 0;  //this is only for sorting 

            public double TAAAverage = 0;
            public int TAAAverageQuintile = 0;
            public string TAAAverageStyleName = "";

            public double TAAAverageTotal = 0; //uysed for computing TAAAverage
            public double TAAAverageCounter = 0; //uysed for computing TAAAverage

            public double TAADifference = 0;
            public string TAADifferenceStyleName = "";

            /* Monitor Dates */
            public string FirstMonitoredDate = "";
            public string EarliestFistMonitoredDate = "";

            public string LastMonitoredDate = ""; ///
            public DateTime FirstMonitoredDateForSort;
            public DateTime LastMonitoredDateForSort;

            /* MOST RECENT SCORE */
            public int MostRecentScore = -1;
            public string MostRecentStyleName = "";
            public string MostRecentFormatQuintileStyleName = "";


            /*MOST RECENT SCORE - EXPOSURE WEB */
            #region
            public int MostRecentCalloutScore = -1;
            public int MostRecentCalloutQuintile = 0;
            public string MostRecentCalloutStyleName = "";
            public string MostRecentCalloutDate = "";

            public int MostRecentOMTScore = -1;
            public int MostRecentOMTQuintile = 0;
            public string MostRecentOMTStyleName = "";
            public string MostRecentOMTDate = "";

            public int MostRecentOverallScore = -1;
            public int MostRecentOverallQuintile = 0;
            public string MostRecentOverallStyleName = "";
            public string MostRecentOverallScoreDate = "";
            public int MostRecentOverallProjectTypeID = 0;
            #endregion
            /**************************************/

            /*MOST RECENT SCORE - Genre Analys */
            #region
            public int MostRecentCustomConsolidatedCalloutScore = -1;
            public int MostRecentCustomConsolidatedCalloutQuintile = 0;
            public string MostRecentCustomConsolidatedCalloutStyleName = "";
            public string MostRecentCustomConsolidatedCalloutDate = "";

            public int MostRecentCustomConsolidatedOMTScore = -1;
            public int MostRecentCustomConsolidatedOMTQuintile = 0;
            public string MostRecentCustomConsolidatedOMTStyleName = "";
            public string MostRecentCustomConsolidatedOMTDate = "";


            public int MostRecentFormatConsolidatedCalloutScore = -1;
            public int MostRecentFormatonsolidatedCalloutQuintile = 0;
            public string MostRecentFormatConsolidatedCalloutStyleName = "";
            public string MostRecentFormatConsolidatedCalloutDate = "";

            public int MostRecentFormatConsolidatedOMTScore = -1;
            public int MostRecentFormatConsolidatedOMTQuintile = 0;
            public string MostRecentFormatConsolidatedOMTStyleName = "";
            public string MostRecentFormatConsolidatedOMTDate = "";

            #endregion
            /**************************************/

            /* TOTAL SPINS */
            public int TotalSpins = 0;
            public int TotalSpinsRankStyleName = 0;
            public int SpinsToDate = 0;

            /* STATIONS SPUN */
            public string SpinNumStationsSpunStyleName = "";

            /* SPINS AVERAGE - ALL STATIONS */
            public int SpinAverageStationsAllCount = 0;
            public int SpinAverageStationsAllSpinCount = 0;
            public int SpinAverageStationsAllRank = 0;
            public string SpinAverageStationsAllStyleName = "";

            /* SPINS AVERAGE - SPUN STATIONS */
            public int SpinAverageStationsSpunCount = 0;
            public int SpinAverageStationsSpunSpinCount = 0;
            public int SpinAverageStationsSpunRank = 0;
            public string SpinAverageStationsSpunStyleName = "";

            /* SONG SCORES */
            public int SongScore = -1;
            public int SongScoreQuintile = 0;
            public string SongScoreStyleName = "";
            public int BreakoutScaleID = 0;
            public int ProjectID = 0;

            public int SongScoreFormatQuintile = 0;
            public string SongScoreFormatStyleName = "";



            /* SONG SCORE AVERAGES */
            public int AverageScoreTotal = 0; //Used to store the total scores to compute the average
            public int AverageScoreTestCount = 0; //track the number of projects
            public int AverageScoreStationCount = 0; //track the number of stations

            public int AverageScore = 0;
            public string AverageScoreStyleName = "";


            public string AverageScoreFormatQuintileStyleName = "";

            public int AverageScoreRank = 0;
            public string AverageScoreRankStyleName = "";

            /*-----------------------*/
            public int TotalProjectsTested = 0;
            public int NumStationsTested = 0;


            /*------------------- PEEAK WEEK  6.27.22 */
            public string PeakWeekMostRecent = "";
            public int PeakRankMostRecent = 0;

            //*delete old version public NPG.Song.SpinCount[] Spins = null;
            // public NPG.Song.SpinCount[] TAASpins = null;

            public SpinCountDayPart[] SpinCounts = null;


            public double QuintileRollupValue = 0;
            public int QuintileRollupQuintile = 0;
            public string QuintileRollupStyleName = "";
            public int QuintileRollupProjectCount = 0; //track the number of projects
            public int QuintileRollupTotalValue = 0;


            //DayPart Spins
            public int SpinsDP1 = 0;
            public string SpinsDP1StyleName = "";

            public int SpinsDP2 = 0;
            public string SpinsDP2StyleName = "";

            public int SpinsDP3 = 0;
            public string SpinsDP3StyleName = "";

            public int SpinsDP4 = 0;
            public string SpinsDP4StyleName = "";

            public int SpinsDP5 = 0;
            public string SpinsDP5StyleName = "";

            public int SpinsAllDay = 0;
            public string SpinsAllDayStyleName = "";

            //gselector settings

            #region
            public string GSelectorCategory = "";
            public int GSelectorCategoryQuntile = 0;
            public string GSelectorCagtegoryStyleName = "";
            public string GSelectorCategoryChangeStyleName = "";

            public string GSelectorTempo = "";
            //dion_delete    public int GSelectorTempoQuintile = 0;
            //dion_delete    public string GSelectorTempoStyleName = "";
            public string GSelectorTempoChangeStyleName = "";

            public string GSelectorMood = "";
            //dion_delete   public int GSelectorMoodQuintile = 0;
            //dion_delete   public string GSelectorMoodStyleName = "";
            public string GSelectorMoodChangeStyleName = "";

            public string GSelectorEnergy = "";
            //dion_delete  public int GSelectorEnergyQuintile = 0;
            //dion_delete  public string GSelectorEnergytyleName = "";
            public string GSelectorEnergyChangeStyleName = "";

            public string GSelectorSoundCode = "";
            //dion_delete    public int GSelectorSoundCodeQuintile = 0;
            //dion_deletepublic string GSelectorSoundCodeStyleName = "";
            public string GSelectorSoundCodeChangeStyleName = "";

            public string GSelectorGenre = "";
            //dion_delete public int GSelectorGenreQuintile = 0;
            //dion_delete   public string GSelectorGenreStyleName = "";
            public string GSelectorGenreChangeStyleName = "";

            public string GSelectorTheme = "";
            //dion_delete  public int GSelectorThemeQuintile = 0;
            //dion_delete           public string GSelectorThemeStyleName = "";
            public string GSelectorThemeChangeStyleName = "";

            public string GSselectorContent = "";

            public string MusicPointID = "";

          //  public string GSelectorLogDate = "";
            //public string GSelectorLogDateStyleName = "";
            #endregion
          
           

            //for sorting
            public int SortOrder = 0;
            public int SortValue = 0;

            //for processing Custom Consolidated
            public int TestSongID = 0;

            //for Side By Side Logs
            public SongGenreTempo GenreTempoGRC = new SongGenreTempo();

            //for Song Rotation Tracker
            public RotationTracker[] RotationTrackerLog = new RotationTracker[0];
            //for specific projects 
            public bool ValidRecord = false;
            /*************************************************************************/

            /*************************************************************************/
            public Song()
            {

            }
            /*************************************************************************/
            public NPG.Song DeepCopy()
            {
                NPG.Song song = (NPG.Song)this.MemberwiseClone();
                return song;
            }
            /*************************************************************************/
            public static NPG.Song FindByMediabaseSongID(NPG.Song[] mediabaseSongList, int mediabaseSongID)
            {
                NPG.Song findSong = new NPG.Song();

                if (mediabaseSongList == null)
                {
                    return findSong;
                }
                for (int counter = 0; counter < mediabaseSongList.Length; counter++)
                {
                    NPG.Song checkSong = mediabaseSongList[counter];
                    if (checkSong.MediabaseSongID == mediabaseSongID)
                    {
                        findSong = checkSong;
                        break;
                    }
                }

                return findSong;
            }

            /*************************************************************************/


            public static NPG.Song[] InitializeList(int numSongs)
            {
                NPG.Song[] npgSongList = new NPG.Song[numSongs];

                for (int counter = 0; (counter < numSongs); counter++)
                {
                    npgSongList[counter] = new NPG.Song();
                    npgSongList[counter].ValidRecord = false;
                }
                return npgSongList;
            }
            public static NPG.Song[] GetMostRecentPopScoreByProjectType(NPG.Song[] npgSongList, int stationID, int projectTypeID)
            {

                CMM.Test.MostRecentSongScore[] mostRecentSongScoreList = CMM.Test.MostRecentSongScore.GetMostRecentSongScores(stationID, projectTypeID, 1);

                for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++ )
                {
                    NPG.Song npgSong = npgSongList[songCounter];

                    CMM.Test.MostRecentSongScore mostRecentSong = CMM.Test.MostRecentSongScore.Find(mostRecentSongScoreList, npgSong.MediabaseSongID);

                    if (npgSong.MediabaseSongID == 3122509)
                    {
                        Console.WriteLine("dionx");
                    }
                    //initialize values
                    switch (projectTypeID)
                    {
                        case Globals.CALLOUT:
                            npgSong.MostRecentCalloutScore = -1;
                            npgSong.MostRecentCalloutQuintile = 0;
                            npgSong.MostRecentCalloutStyleName = "";
                            npgSong.MostRecentCalloutDate = "";
                            break;
                      
                        case Globals.CONSOLIDATED_CALLOUT:
                            npgSong.MostRecentFormatConsolidatedCalloutScore = -1;
                            // npgSong.MostRecentFormatConsolidatedCalloutScore = 0;
                            npgSong.MostRecentFormatConsolidatedCalloutStyleName = "";
                            npgSong.MostRecentFormatConsolidatedCalloutDate = "";
                            break;
                        case Globals.OMT:
                            npgSong.MostRecentOMTScore = -1;
                            npgSong.MostRecentOMTQuintile = 0;
                            npgSong.MostRecentOMTStyleName = "";
                            npgSong.MostRecentOMTDate = "";
                            break;
                        
                        case Globals.CONSOLIDATED_OMT:
                            npgSong.MostRecentFormatConsolidatedOMTScore = -1;
                            npgSong.MostRecentFormatConsolidatedOMTStyleName = "";
                            npgSong.MostRecentFormatConsolidatedOMTDate = "";
                            break;

                    }


                   //dionx - remove CMM.Project cmmProject = GetMostRecentProject(npgSong.MediabaseSongID, stationID, projectTypeID);

                    if (mostRecentSong.ProjectID > 0)
                    {

                        
                                if (mostRecentSong.Scores.POP > 0)
                                {
                                    switch (projectTypeID)
                                    {
                                        case Globals.CALLOUT:
                                            npgSong.MostRecentCalloutScore = mostRecentSong.Scores.POP;
                                            npgSong.MostRecentCalloutQuintile = mostRecentSong.Scores.POPQuintileValue;
                                            npgSong.MostRecentCalloutStyleName = mostRecentSong.Scores.POPQuintileStyleName;
                                            npgSong.MostRecentCalloutDate = mostRecentSong.TestDate;
                                            break;
                                       
                                        case Globals.CONSOLIDATED_CALLOUT:
                                            npgSong.MostRecentFormatConsolidatedCalloutScore = mostRecentSong.Scores.POP;
                                    // npgSong.MostRecentFormatConsolidatedCalloutScore = mostRecentSong.Scores.POPQuintileValue;
                                    npgSong.MostRecentFormatConsolidatedCalloutStyleName = mostRecentSong.Scores.POPQuintileStyleName;
                                            npgSong.MostRecentFormatConsolidatedCalloutDate = mostRecentSong.TestDate;
                                            break;
                                        case Globals.OMT:
                                            npgSong.MostRecentOMTScore = mostRecentSong.Scores.POP;
                                            npgSong.MostRecentOMTQuintile = mostRecentSong.Scores.POPQuintileValue;
                                            npgSong.MostRecentOMTStyleName = mostRecentSong.Scores.POPQuintileStyleName;
                                            npgSong.MostRecentOMTDate = mostRecentSong.TestDate;
                                            break;
                                       
                                        case Globals.CONSOLIDATED_OMT:
                                            npgSong.MostRecentFormatConsolidatedOMTScore = mostRecentSong.Scores.POP;
                                            npgSong.MostRecentFormatConsolidatedOMTStyleName = mostRecentSong.Scores.POPQuintileStyleName;
                                            npgSong.MostRecentFormatConsolidatedOMTDate = mostRecentSong.TestDate;
                                            break;

                                    }
                                }
                            
                    }

;

                }



                return npgSongList;
            }


            public static NPG.Song[] GetMostRecentOMTCallout(NPG.Song[] npgSongList, int stationID)
            {

                npgSongList = CMM.NPG.Song.GetMostRecentPopScoreByProjectType(npgSongList, stationID, Globals.CALLOUT);
                npgSongList = CMM.NPG.Song.GetMostRecentPopScoreByProjectType(npgSongList, stationID, Globals.OMT);

                for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = npgSongList[songCounter];


                    if ((string.IsNullOrEmpty(npgSong.MostRecentCalloutDate)) && (string.IsNullOrEmpty(npgSong.MostRecentOMTDate)))
                    {
                        //both are blank
                    }

                    if ((string.IsNullOrEmpty(npgSong.MostRecentCalloutDate)) && (!string.IsNullOrEmpty(npgSong.MostRecentOMTDate)))
                    {
                        //only OMT
                        npgSong.MostRecentOverallProjectTypeID = Globals.OMT;
                        npgSong.MostRecentOverallScoreDate = npgSong.MostRecentOMTDate;
                        npgSong.MostRecentOverallScore = npgSong.MostRecentOMTScore;
                    }

                    if ((!string.IsNullOrEmpty(npgSong.MostRecentCalloutDate)) && (string.IsNullOrEmpty(npgSong.MostRecentOMTDate)))
                    {
                        //only Callout
                        npgSong.MostRecentOverallProjectTypeID = Globals.CALLOUT;
                        npgSong.MostRecentOverallScoreDate = npgSong.MostRecentCalloutDate;
                        npgSong.MostRecentOverallScore = npgSong.MostRecentCalloutScore;
                    }

                    if ((!string.IsNullOrEmpty(npgSong.MostRecentCalloutDate)) && (!string.IsNullOrEmpty(npgSong.MostRecentOMTDate)))
                    {
                        //both OMT and Callout
                        string omtDate = npgSong.MostRecentOMTDate;
                        string calloutData = npgSong.MostRecentCalloutDate;
                        int dateDiff = Functions.cmm_dateDiff(calloutData, omtDate, "d");

                        if (dateDiff >= 0)
                        {
                            //only Callout
                            npgSong.MostRecentOverallProjectTypeID = Globals.CALLOUT;
                            npgSong.MostRecentOverallScoreDate = npgSong.MostRecentCalloutDate;
                            npgSong.MostRecentOverallScore = npgSong.MostRecentCalloutScore;
                        }
                        else
                        {
                            //only OMT
                            npgSong.MostRecentOverallProjectTypeID = Globals.OMT;
                            npgSong.MostRecentOverallScoreDate = npgSong.MostRecentOMTDate;
                            npgSong.MostRecentOverallScore = npgSong.MostRecentOMTScore;

                        }
                    }
                }





                return npgSongList;
            }


            public static Project GetMostRecentProject(int mediabaseSongID, int stationID, int projectTypeID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "TallyDataPull(int)";
                CMM.Project cmmProject = new CMM.Project();

                try
                {
                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "get-most-recent-project-by-mbsid");
                    data.AddParam("@MediabaseSongID", mediabaseSongID);
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {

                        cmmProject.LoadRecord(row, localFunction);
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

                return cmmProject;

            }
            /*************************************************************************/

            public static NPG.Song[] SetGenreTempoCRG(NPG.Song[] songList, int mediabaseFormatID)
            {
                //set the genre
                songList = SetGenreInformation(songList);

                //set the tempo
                songList = SetTempoInformation(songList, mediabaseFormatID);

                //set the GRC
                songList = SetGRC(songList, mediabaseFormatID);

                return songList;
            }
            public static NPG.Song[] SetTempoInformation(NPG.Song[] songList, int mediabaseFormatID)
            {
                Tempo[] tempoList = Tempo.List();
                SongGenreTempo[] songGenreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseFormatID);
            
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];
                    SongGenreTempo songGenreTempo = SongGenreTempo.FindByMediabaseSongID(songGenreTempoList, npgSong.MediabaseSongID);

                    npgSong.TempoID = songGenreTempo.TempoID;

                    CMM.Tempo tempo = CMM.Tempo.Find(tempoList, npgSong.TempoID);
                    npgSong.TempoName = tempo.TempoName;

                    if (string.IsNullOrEmpty(npgSong.TempoName))
                    {
                        npgSong.TempoName = "N/A";
                    }
                }

                return songList;
            }
            public static NPG.Song[] SetGenreInformation(NPG.Song[] songList)
            {
                CMM.Genre[] genreList = CMM.Genre.List();
                CMM.GenreBroad[] genreBroadList = CMM.GenreBroad.List();

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //find the genre
                    #region                    
                    CMM.Genre genre = Genre.Find(genreList, npgSong.GenreID);
                    if (genre.GenreID == 0)
                    {
                        //set then default genre
                        npgSong.GenreID = Globals.GENRE_NA;

                        //update the song so we have something for next time
                        CMM.Song song = CMM.Song.SongByMediabaseSongID(npgSong.MediabaseSongID);
                        //song.Update("GenreID", npgSong.GenreID);

                        //get the genre
                        genre = Genre.Find(genreList, npgSong.GenreID);
                    }
                    npgSong.GenreName = genre.GenreName;
                    #endregion

                    //find the broad genre, if not found then make it 1 - "other"
                    #region
                    CMM.GenreBroad genreBroad = GenreBroad.Find(genreBroadList, genre.GenreBroadID);
                    if (genreBroad.GenreBroadID == 0)
                    {
                        genre.GenreBroadID = Globals.BROAD_GENRE_OTHER;
                        genre.Update("GenreBroadID", genre.GenreBroadID);

                        genreBroad = new GenreBroad(Globals.BROAD_GENRE_OTHER);
                    }
                    npgSong.BroadGenreID = genreBroad.GenreBroadID;
                    npgSong.BroadGenreName = genreBroad.GenreBroadName;
                    #endregion
                }

                return songList;
            }
            public static NPG.Song[] SetGenreInformationGenreAnalysisOnly(NPG.Song[] songList)
            {
                CMM.GenreBroad[] genreBroadList = CMM.GenreBroad.List();

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];


                    //find the broad genre, if not found then make it 1 - "other"
                    #region
                    CMM.GenreBroad genreBroad = GenreBroad.Find(genreBroadList, npgSong.BroadGenreID);
                    

                    if (genreBroad.GenreAnalysisMapToBroadGenreID > 0)
                    {
                        CMM.GenreBroad mappedGenreBroadName = GenreBroad.Find(genreBroadList, genreBroad.GenreAnalysisMapToBroadGenreID);

                        npgSong.BroadGenreID = mappedGenreBroadName.GenreBroadID;
                    }
                    #endregion
                }

                return songList;
            }
            public static NPG.Song[] SetGRC(NPG.Song[] songList, int mediabaseFormatID)
            {
                SongGenreTempo[] songGenreTempoList = SongGenreTempo.ListByMediabaseFormat(mediabaseFormatID);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];

                    SongGenreTempo songGenreTempo = SongGenreTempo.FindByMediabaseSongID(songGenreTempoList, npgSong.MediabaseSongID);

                    npgSong.GRC = songGenreTempo.GRC;


                    if (string.IsNullOrEmpty(npgSong.GRC))
                    {
                        npgSong.GRC = "X";
                    }

                }

                return songList;

            }
           
            /*************************************************************************/

            /*************************************************************************/
            public static NPG.Song[] SetCategoryName(NPG.Song[] songList, int stationID, bool assingNAValue = false)
            {
                CMM.Station cmmStation = new Station(stationID);
                CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();

                //we need to go get ti
                CMM.CMMGSelectorServerStation gSelectorStationDatabase = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

                //get the most recent date
                string mostRecentDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(gSelectorStationDatabase.GSelectorServerDatabaseID);
                SongStationGSelectorSettting[] gSelectorSettingList = SongStationGSelectorSettting.ListByLogDateByStationDatabase(gSelectorStationDatabase.GSelectorServerDatabaseID, mostRecentDate);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];
                    npgSong.SongCategoryName = "";

                    //get all the settings for this song
                    SongStationGSelectorSettting[] filteredGSelectorSettingList = Array.FindAll(gSelectorSettingList, x => x.MediabaseSongID  == npgSong.MediabaseSongID);

                    //now loop through each category (because this is in priority order
                    for (int categoryCounter = 0; categoryCounter < songCategoryList.Length; categoryCounter++)
                    {
                        CMM.SongCategory songCategory = songCategoryList[categoryCounter];

                        bool categoryFound = false;
                        //loop through the settings, if at anypoint we find this category, it's the primary category
                        for (int settingsCounter = 0; settingsCounter < filteredGSelectorSettingList.Length; settingsCounter++)
                        {
                            CMM.SongStationGSelectorSettting selectorSettting = filteredGSelectorSettingList[settingsCounter];
                            if (selectorSettting.GSelectorCategory == songCategory.SongCategoryName)
                            {
                                npgSong.SongCategoryName = selectorSettting.GSelectorCategory;
                                categoryFound = true;
                                break;
                            }
                        }

                        if (categoryFound)
                        {
                            break;
                        }
                    }

                    //1.10.26 - If we want to set N/A
                    if (string.IsNullOrEmpty(npgSong.SongCategoryName))
                    {
                        if (assingNAValue)
                        {
                            npgSong.SongCategoryName = "N/A";
                        }

                    }
                }
                return songList;
            }

            public static NPG.Song[] SetCategoryNameByDate(NPG.Song[] songList, int stationID, bool assingNAValue = false, string gSelectorDate = "")
            {
                CMM.Station cmmStation = new Station(stationID);
                CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();

                //we need to go get ti
                CMM.CMMGSelectorServerStation gSelectorStationDatabase = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

                //get the most recent date
                SongStationGSelectorSettting[] gSelectorSettingList = SongStationGSelectorSettting.ListByLogDateByStationDatabase(gSelectorStationDatabase.GSelectorServerDatabaseID, gSelectorDate);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];
                    npgSong.SongCategoryNameByDate = "";

                    //get all the settings for this song
                    SongStationGSelectorSettting[] filteredGSelectorSettingList = Array.FindAll(gSelectorSettingList, x => x.MediabaseSongID == npgSong.MediabaseSongID);

                    //now loop through each category (because this is in priority order
                    for (int categoryCounter = 0; categoryCounter < songCategoryList.Length; categoryCounter++)
                    {
                        CMM.SongCategory songCategory = songCategoryList[categoryCounter];

                        bool categoryFound = false;
                        //loop through the settings, if at anypoint we find this category, it's the primary category
                        for (int settingsCounter = 0; settingsCounter < filteredGSelectorSettingList.Length; settingsCounter++)
                        {
                            CMM.SongStationGSelectorSettting selectorSettting = filteredGSelectorSettingList[settingsCounter];
                            if (selectorSettting.GSelectorCategory == songCategory.SongCategoryName)
                            {
                                npgSong.SongCategoryNameByDate = selectorSettting.GSelectorCategory;
                                categoryFound = true;
                                break;
                            }
                        }

                        if (categoryFound)
                        {
                            break;
                        }
                    }

                    //1.10.26 - If we want to set N/A
                    if (string.IsNullOrEmpty(npgSong.SongCategoryNameByDate))
                    {
                        if (assingNAValue)
                        {
                            npgSong.SongCategoryNameByDate = "N/A";
                        }

                    }
                }
                return songList;
            }
            public static NPG.Song[] SetGSelectorSettings(NPG.Song[] songList, CMM.ResearchAnalystReport.GSelector gSelectorOption)
            {

                CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();
                SongStationGSelectorSettting[] gSelectorSettingList = null;

                if (gSelectorOption.GSelectorLogDate == "01/01/00")
                {
                    //we need to go get ti
                    CMM.CMMGSelectorServerStation gSelectorStationDatabase = gSelectorOption.GSelectorDatabase;
                    //process the database
                    CMM.GSelectorCoding.ProcessStation(gSelectorStationDatabase.GSelectorServerDatabaseID);

                    //get the most recent date
                    string mostRecentDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(gSelectorOption.GSelectorServerDatabaseID);
                    gSelectorSettingList = SongStationGSelectorSettting.ListByLogDateByStationDatabase(gSelectorOption.GSelectorServerDatabaseID, mostRecentDate);
                    gSelectorOption.GSelectorLogDate = mostRecentDate;
                }
                else
                {
                    gSelectorSettingList = SongStationGSelectorSettting.ListByLogDateByStationDatabase(gSelectorOption.GSelectorServerDatabaseID, gSelectorOption.GSelectorLogDate);
                }
                gSelectorSettingList = CMM.SongStationGSelectorSettting.AddShowOrder(gSelectorSettingList, songCategoryList);

                CMM.Station cmmStation = gSelectorOption.StationInformation;
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

                //the Format Category List by the Mediabase Format
                CMM.SongCategoryFormat[] songCategoryFormatList = CMM.SongCategoryFormat.ListByMediabaseFormat(mediabaseStation.MediabaseFormatID);


                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];

                    string tempCategory = "";
                    string tempEnergy = "";
                    string tempGenre = "";
                    string tempTheme = "";
                    string tempMood = "";
                    string tempSoundCode = "";
                    string tempTempo = "";
                    //dion_delete     string tempLogDate = "";
                    string tempMusicPointID = "";
                    string tempContent = "";

                    int tempCategoryQuintile = 0;
                    string tempCategoryQuintileStyleName = "";

                    SongStationGSelectorSettting findGSelectorSetting = SongStationGSelectorSettting.FindRecord(gSelectorSettingList, song.MediabaseSongID);

                                   
                    //check if we still have an ID
                    if (findGSelectorSetting.SongStationGSelectorSettingID > 0)
                    {
                        tempCategory = findGSelectorSetting.GSelectorCategory;
                        tempEnergy = findGSelectorSetting.GSelectorEnergy;
                        tempGenre = findGSelectorSetting.GSelectorGenre;
                        tempTheme = findGSelectorSetting.GSelectorTheme;
                        tempMood = findGSelectorSetting.GSelectorMood;
                        tempSoundCode = findGSelectorSetting.GSelectorSoundCode;
                        tempTempo = findGSelectorSetting.GSelectorTempo;
                        tempMusicPointID = findGSelectorSetting.MusicPointID.ToString();
                        tempContent = findGSelectorSetting.GSselectorContent;

                        if (string.IsNullOrEmpty(tempMusicPointID))
                        {
                            tempMusicPointID = "N/A";
                            
                        }
                        tempCategoryQuintile = 0;
                        tempCategoryQuintileStyleName = "";

                        for (int categoryCounter = 0; categoryCounter < songCategoryList.Length; categoryCounter++)
                        {
                            CMM.SongCategory songCategory = songCategoryList[categoryCounter];

                            if (songCategory.SongCategoryName == tempCategory)
                            {
                                for (int formatCounter = 0; formatCounter < songCategoryFormatList.Length; formatCounter++)
                                {
                                    CMM.SongCategoryFormat songCategoryFormat = songCategoryFormatList[formatCounter];
                                    if (songCategoryFormat.SongCategoryID == songCategory.SongCategoryID)
                                    {
                                        tempCategoryQuintile = songCategoryFormat.QuintileNameID;
                                        break;
                                    }
                                }
                            }
                        }
                        tempCategoryQuintileStyleName = CMM.Quintile.SetQuintileStyleName(tempCategoryQuintile,false);
                        

                        if (string.IsNullOrEmpty(song.GSelectorCategory))
                        {
                            song.GSelectorCategory = tempCategory;
                            song.GSelectorCategoryQuntile = tempCategoryQuintile;
                            song.GSelectorCagtegoryStyleName = tempCategoryQuintileStyleName;
                            song.GSelectorEnergy = tempEnergy;
                            song.GSelectorGenre = tempGenre;
                            song.GSelectorTheme = tempTheme;
                            song.GSelectorMood = tempMood;
                            song.GSelectorSoundCode = tempSoundCode;
                            song.GSelectorTempo = tempTempo;
                            song.MusicPointID = tempMusicPointID;
                            song.GSselectorContent = tempContent;
                        }
                    }
                }
                return songList;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static NPG.Song[] LoadAllSongInformation(NPG.Song[] songList)
            {
                RecordLabel[] recordLabelList = RecordLabel.List();
                RecordLabelGroup[] recordLabelGroupList = RecordLabelGroup.List();
                Genre[] genreList = Genre.List();

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song tempSong = songList[songCounter];
                    tempSong.ValidRecord = false;

                    tempSong.LoadSongInformation();

                    RecordLabel recordLabel = RecordLabel.Find(tempSong.SongInformation.RecordLabelID, recordLabelList);
                    RecordLabelGroup recordLabelGroup = RecordLabelGroup.Find(recordLabel.RecordLabelGroupID, recordLabelGroupList);

                    tempSong.SongInformation.RecordLabel = recordLabel.RecordLabelName;
                    tempSong.SongInformation.RecordLabelGroup = recordLabelGroup.RecordLabelGroupName;

                    if (!string.IsNullOrEmpty(tempSong.SongInformation.ArtistInformation.ArtistName))
                    {
                        tempSong.ValidRecord = true;
                    }

                             
                    if (tempSong.GenreID == 0)
                    {
                        tempSong.GenreID = tempSong.SongInformation.GenreID;
                        CMM.Genre findGenre = CMM.Genre.Find(genreList, tempSong.GenreID);
                        tempSong.GenreName = findGenre.GenreName;
                    }
                }


                songList = Array.FindAll(songList, x => x.ValidRecord == true);

                return songList;
            }
            public void LoadSongInformation()
            {
                //get the cmm song id
                int cmmSongID = CMM.Song.SongIDByMediabaseSongID(this.MediabaseSongID);
                this.SongInformation = new CMM.Song(cmmSongID);
                this.SongInformation.LoadArtistInformation();

                
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void SetPeakWeekValues(NPG.Song[] songList, CMM.MediabaseChartRank.PeakWeekResults[] peakWeekList)
            {
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    npgSong.PeakRankMostRecent = 0;
                    npgSong.PeakWeekMostRecent = "";
                 
                    
                    //3.24.23
                    CMM.MediabaseChartRank.PeakWeekResults peakResult = CMM.MediabaseChartRank.PeakWeekResults.Find(peakWeekList, npgSong.MediabaseSongID, "");

                    //if we have a value
                    if (!string.IsNullOrEmpty(peakResult.RecentPeakDate))
                    {
                        npgSong.PeakRankMostRecent = peakResult.RecentPeakValue;
                        npgSong.PeakWeekMostRecent = peakResult.RecentPeakDate;
                    }

                }
            }
            /*************************************************************************/


            /*************************************************************************/
            public static NPG.Song[] SetSpinsToDate(NPG.Song[] songList, int stationID)
                
            {
                CMM.Station cmmStation = new Station(stationID);
                CMM.Song.SpinsToDate[] spinsToDateList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    CMM.Song.SpinsToDate spinToDateRecord = CMM.Song.SpinsToDate.FindRecord(spinsToDateList, song.MediabaseSongID);
                    song.SpinsToDate = spinToDateRecord.ComputeAllDay();
                    song.LastMonitoredDate = spinToDateRecord.LastUpdated;
                    song.FirstMonitoredDate = spinToDateRecord.FirstMonitoredDate;

                }

                return songList;
            }
            /*************************************************************************/

            /*************************************************************************/

            public static CMM.Song.SpinMonitorDates[] GetEarliestFirstMonitoredDateList()
            {
                string localFunction = "Song.GetEarliestFirstMonitoredDate";

                CMM.Song.SpinMonitorDates[] monitorList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-earliest-first-monitored-date");
                    dt = data.GetData(true, localFunction);
                    monitorList = new CMM.Song.SpinMonitorDates[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        monitorList[counter] = new CMM.Song.SpinMonitorDates();
                        monitorList[counter].LoadRecord(row, localFunction);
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

                return monitorList;
            }
            public static NPG.Song[] SetEarliestFirstMonitoredDate(NPG.Song[] songList)

            {
                CMM.Song.SpinMonitorDates[] monitorList = GetEarliestFirstMonitoredDateList();

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    CMM.Song.SpinMonitorDates findRecord = CMM.Song.SpinMonitorDates.FindRecord(monitorList, song.MediabaseSongID);
                    song.EarliestFistMonitoredDate = Functions.cmm_date(findRecord.FirstMonitoredDate);

                }

                return songList;
            }
            /*************************************************************************/


            /*************************************************************************/
            public static void SetBreakoutScore(NPG.Song[] songList, CMM.Project[] projectList, int breakoutID, int breakoutScaleNameID, int projectTypeID)
            {
                //loop through all the songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    //get quick record for song
                    NPG.Song npgSong = songList[songCounter];

                    //Loop through the Project List
                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        CMM.Project project = projectList[projectCounter];
                        CMM.Test.TestData testData = project.TestData;
                        if (testData == null)
                        {
                            testData = new Test.TestData(project.ProjectID);
                            project.TestData = testData;
                        }

                        //create easy to use variable
                        CMM.Test.TestSongs[] testSongList = project.TestData.testSongs;

                        //loop through all the test songs for the current project being projecess
                        for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                        {
                            CMM.Test.TestSongs testSong = testSongList[testSongCounter];

                            //find the song
                            if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                            {
                                //now that we ahve the song we need to find out if it has a breakout
                                //let's filter out the MBSID, so we only have those with the MBSID that we need                    
                                CMM.Test.TestScores[] testScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);
                                testScores = Array.FindAll(testScores, x => x.BreakoutID == breakoutID);

                                int tempSongScore = -1;
                                int tempSongScoreQuintile = 0;
                                string tempSongScoreStyleName = "";

                                //find the score based on the scale type of the breakout
                                if (testScores.Length > 0)
                                {
                                    switch (breakoutScaleNameID)
                                    {
                                        case BreakoutScale.UNF:
                                            tempSongScore = Functions.cmm_cint(testScores[0].UNF);
                                            tempSongScoreQuintile = testScores[0].UNFQuintileValue;
                                            tempSongScoreStyleName = testScores[0].UNFQuintileStyleName;
                                            break;
                                        case BreakoutScale.NEG:
                                            tempSongScore = Functions.cmm_cint(testScores[0].NEG);
                                            tempSongScoreQuintile = testScores[0].NEGQuintileValue;
                                            tempSongScoreStyleName = testScores[0].NEGQuintileStyleName;
                                            break;
                                        case BreakoutScale.DDL:
                                            tempSongScore = Functions.cmm_cint(testScores[0].DDL);
                                            tempSongScoreQuintile = testScores[0].DDLQuintileValue;
                                            tempSongScoreStyleName = testScores[0].DDLQuintileStyleName;
                                            break;
                                        case BreakoutScale.NOP:
                                            tempSongScore = Functions.cmm_cint(testScores[0].NOP);
                                            tempSongScoreQuintile = testScores[0].NOPQuintileValue;
                                            tempSongScoreStyleName = testScores[0].NOPQuintileStyleName;
                                            break;
                                        case BreakoutScale.LIK:
                                            tempSongScore = Functions.cmm_cint(testScores[0].LIK);
                                            tempSongScoreQuintile = testScores[0].LIKQuintileValue;
                                            tempSongScoreStyleName = testScores[0].LIKQuintileStyleName;
                                            break;
                                        case BreakoutScale.FAV:
                                            tempSongScore = Functions.cmm_cint(testScores[0].FAV);
                                            tempSongScoreQuintile = testScores[0].FAVQuintileValue;
                                            tempSongScoreStyleName = testScores[0].FAVQuintileStyleName;
                                            break;
                                        case BreakoutScale.POP:
                                            tempSongScore = Functions.cmm_cint(testScores[0].POP);
                                            tempSongScoreQuintile = testScores[0].POPQuintileValue;
                                            tempSongScoreStyleName = testScores[0].POPQuintileStyleName;
                                            break;
                                        case BreakoutScale.PTL:
                                            tempSongScore = Functions.cmm_cint(testScores[0].PTL);
                                            tempSongScoreQuintile = testScores[0].PTLQuintileValue;
                                            tempSongScoreStyleName = testScores[0].PTLQuintileStyleName;
                                            break;
                                        case BreakoutScale.POP2:
                                            tempSongScore = Functions.cmm_cint(testScores[0].POP2);
                                          //  tempSongScoreQuintile = testScores[0].pop;
                                          //  tempSongScoreStyleName = testScores[0].PTLQuintileStyleName;
                                            break;

                                    }

                                } //testScroes.Length > 0

                                //now that we have found the score, apply the score
                                switch (projectTypeID)
                                {
                                    case Globals.CALLOUT:
                                        //if we don't have a score yet
                                        if (npgSong.MostRecentCalloutScore < 0)
                                        {
                                            npgSong.MostRecentCalloutScore = tempSongScore;
                                            npgSong.MostRecentCalloutQuintile = tempSongScoreQuintile;
                                            npgSong.MostRecentCalloutStyleName = Quintile.SetQuintileStyleName(npgSong.MostRecentCalloutQuintile, true);
                                            npgSong.MostRecentCalloutDate = Functions.cmm_date(project.TestDate);
                                        }
                                        break;
                                    case Globals.OMT:
                                        if (npgSong.MostRecentOMTScore < 0)
                                        {
                                            npgSong.MostRecentOMTScore = tempSongScore;
                                            npgSong.MostRecentOMTQuintile = tempSongScoreQuintile;
                                            npgSong.MostRecentOMTStyleName = Quintile.SetQuintileStyleName(npgSong.MostRecentOMTQuintile, true);
                                            npgSong.MostRecentOMTDate = Functions.cmm_date(project.TestDate);
                                        }
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static NPG.Song[] CalculateNumberOfStationsTested(NPG.Song[] uniqueSongList, CMM.ResearchAnalystReport.Project[] npgProjectList)
            {
                //let's first sort by station id
                Array.Sort(npgProjectList, delegate (CMM.ResearchAnalystReport.Project x, CMM.ResearchAnalystReport.Project y) { return x.ProjectInfo.salesOrder.StationID.CompareTo(y.ProjectInfo.salesOrder.StationID); });

                //create a unique station list
                string stationList = "";
                int currentStationID = 0;

                for (int projectCounter = 0; projectCounter < npgProjectList.Length; projectCounter++)
                {
                    //get reference to project and easier stationID to work with
                    CMM.ResearchAnalystReport.Project npgProject = npgProjectList[projectCounter];
                    int checkStationID = npgProject.ProjectInfo.salesOrder.StationID;
                    if (currentStationID != checkStationID)
                    {
                        if (!string.IsNullOrEmpty(stationList))
                        {
                            stationList += ",";
                        }

                        stationList += checkStationID.ToString();
                    }

                    currentStationID = checkStationID;
                }


                //loop through each song
                string[] stationArray = Functions.Split(stationList);

                for (int songCounter = 0; songCounter < uniqueSongList.Length; songCounter++)
                {
                    //get reference to song
                    NPG.Song npgSong = uniqueSongList[songCounter];

                    for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                    {
                        int stationID = CMM.Functions.cmm_cint(stationArray[stationCounter]);

                        //this will get a list of projects for just that station
                        CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(npgProjectList, x => x.ProjectInfo.salesOrder.StationID == stationID);

                        for (int stationProjectCounter = 0; stationProjectCounter < stationProjectList.Length; stationProjectCounter++)
                        {
                            CMM.ResearchAnalystReport.Project stationProject = stationProjectList[stationProjectCounter];
                            CMM.Test.TestSongs[] testSongList = stationProject.TestInfo.testSongs;

                            //if we found the song in the station list, then updated the station count and no longer need to check the rest of the station
                            bool songFound = CalculateNumberOfStationsTested(npgSong.MediabaseSongID, testSongList);
                            if (songFound)
                            {
                                npgSong.NumStationsTested++;
                                break;
                            }
                        }
                    }


                }
                return uniqueSongList;
            }
            private static bool CalculateNumberOfStationsTested(int mediabaseSongID, CMM.Test.TestSongs[] testSongList)
            {
                bool songTested = false;
                for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                {
                    CMM.Test.TestSongs testSong = testSongList[testSongCounter];

                    if (testSong.MediabaseSongID == mediabaseSongID)
                    {
                        songTested = true;
                        break;
                    }
                }

                return songTested;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static NPG.Song[] CalculateNumberOfTestsByBreakoutScale(NPG.Song[] uniqueSongList, CMM.ResearchAnalystReport.Project[] npgProjectList, ResearchAnalystReport.Breakout reportBreakout)
            {
                CMM.BreakoutScale breakoutScale = new BreakoutScale(reportBreakout.BreakoutScaleID);

                for (int songCounter = 0; songCounter < uniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = uniqueSongList[songCounter];

                    //loop through each project
                    for (int projectCounter = 0; projectCounter < npgProjectList.Length; projectCounter++)
                    {
                        //Get the Test Data
                        CMM.ResearchAnalystReport.Project npgProject = npgProjectList[projectCounter];
                        CMM.SalesOrder salesOrder = npgProject.ProjectInfo.SalesOrderInformation;
                        CMM.Station station = salesOrder.StationInformation;

                        //see if it's the proper project Ttype
                        if ((reportBreakout.ProjectTypeID == 0) || (reportBreakout.ProjectTypeID == salesOrder.ProjectTypeID))
                        {
                            //see if it's the right station
                            if ((reportBreakout.StationID == salesOrder.StationID) || (reportBreakout.StationID == 0))
                            {
                                CMM.Test.TestData testData = npgProjectList[projectCounter].TestInfo;
                                //Get teh Song List
                                CMM.Test.TestSongs[] testSongList = testData.testSongs;

                                for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                                {
                                    CMM.Test.TestSongs testSong = testSongList[testSongCounter];


                                    //find the song
                                    if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                                    {
                                        //now that we ahve the song we need to find out if it has a breakout
                                        //let's filter out the MBSID, so we only have those with the MBSID that we need                    
                                        CMM.Test.TestScores[] testScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);
                                        testScores = Array.FindAll(testScores, x => x.BreakoutID == breakoutScale.BreakoutID);

                                        if (testScores.Length > 0)
                                        {
                                            npgSong.TotalProjectsTested++;
                                            break;
                                        } //testScroes.Length > 0
                                    } //MBSID = MBSID
                                } //testSongCounter
                            } //StationID == StationID
                        } //ProjectTYpeID

                    }
                }


                return uniqueSongList;
            }
            public static NPG.Song[] CalculateNumberOfTestsByBreakoutScale(NPG.Song[] uniqueSongList, CMM.ResearchAnalystReport.Project[] npgProjectList, ResearchAnalystReport.Breakout reportBreakout, ResearchAnalystReport report)
            {
                CMM.BreakoutScale breakoutScale = new BreakoutScale(reportBreakout.BreakoutScaleID);

                for (int songCounter = 0; songCounter < uniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = uniqueSongList[songCounter];

                    for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                    {
                        CMM.ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                        bool stationProcessed = false;

                        //loop through each project
                        for (int projectCounter = 0; projectCounter < npgProjectList.Length; projectCounter++)
                        {
                            //Get the Test Data
                            CMM.ResearchAnalystReport.Project npgProject = npgProjectList[projectCounter];
                            CMM.SalesOrder salesOrder = npgProject.ProjectInfo.SalesOrderInformation;
                            CMM.Station station = salesOrder.StationInformation;

                            //see if it's the proper project Ttype
                            if ((reportBreakout.ProjectTypeID == 0) || (reportBreakout.ProjectTypeID == salesOrder.ProjectTypeID))
                            {
                                //see if it's the right station
                                if (reportStation.StationID == salesOrder.StationID)
                                {
                                    CMM.Test.TestData testData = npgProjectList[projectCounter].TestInfo;
                                    //Get teh Song List
                                    CMM.Test.TestSongs[] testSongList = testData.testSongs;

                                    for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                                    {
                                        CMM.Test.TestSongs testSong = testSongList[testSongCounter];

                                        //find the song
                                        if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                                        {
                                            //now that we ahve the song we need to find out if it has a breakout
                                            //let's filter out the MBSID, so we only have those with the MBSID that we need                    
                                            CMM.Test.TestScores[] testScores = Array.FindAll(testData.testScores, x => x.TestSongID == testSong.TestSongID);
                                            testScores = Array.FindAll(testScores, x => x.BreakoutID == breakoutScale.BreakoutID);

                                            if (testScores.Length > 0)
                                            {
                                                npgSong.TotalProjectsTested++;
                                                stationProcessed = true;
                                                break;
                                            } //testScroes.Length > 0
                                        } //MBSID = MBSID
                                    } //testSongCounter
                                } //StationID == StationID
                            } //ProjectTYpeID

                            if (stationProcessed)
                            {
                                break; //out of projectCounter
                            }
                        }
                    }

                }


                return uniqueSongList;
            }
            public static NPG.Song[] CalculateNumberOfTestsByProject(NPG.Song[] uniqueSongList, CMM.ResearchAnalystReport.Project[] npgProjectList)
            {
                for (int songCounter = 0; songCounter < uniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = uniqueSongList[songCounter];

                    for (int projectCounter = 0; projectCounter < npgProjectList.Length; projectCounter++)
                    {
                        CMM.ResearchAnalystReport.Project npgProject = npgProjectList[projectCounter];

                        //we only want to count the number of projects we are actually showing
                        if (npgProject.ShowScores)
                        {
                            CMM.SalesOrder salesOrder = npgProject.ProjectInfo.SalesOrderInformation;
                            if (salesOrder.StationInformation == null)
                            {
                                salesOrder.StationInformation = new Station(salesOrder.StationID);
                            }
                            CMM.Station station = salesOrder.StationInformation;

                            CMM.Test.TestData testData = npgProjectList[projectCounter].TestInfo;
                            //Get teh Song List
                            CMM.Test.TestSongs[] testSongList = testData.testSongs;

                            for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                            {
                                CMM.Test.TestSongs testSong = testSongList[testSongCounter];

                                //find the song
                                if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                                {
                                    npgSong.TotalProjectsTested++;
                                } //MBSID = MBSID
                            } //testSongCounter

                        }
                    }
                }

                return uniqueSongList;
            }
            /*************************************************************************/
         
            /*************************************************************************/
            public static NPG.Song[] TagSongsSongCategory(NPG.Song[] songList, int projectID)
            {
                //get list of categories
                CMM.Test.TestSongs[] testSongs = CMM.Test.TestSongs.GetTestSongs(projectID);
                testSongs = CMM.Test.TestSongs.SetSongCategory(testSongs);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];

                    for (int testSongCounter = 0; testSongCounter < testSongs.Length; testSongCounter++)
                    {
                        CMM.Test.TestSongs testSong = testSongs[testSongCounter];

                        if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgSong.SongCategoryName = testSong.SongCategoryName;
                        }
                    }
                }
                return songList;

            }
            public static NPG.Song[] TagSongsTAA(NPG.Song[] songList, int projectID)
            {
                //get list of categories
                CMM.Test.TestSongs[] testSongs = CMM.Test.TestSongs.GetTestSongs(projectID);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];

                    for (int testSongCounter = 0; testSongCounter < testSongs.Length; testSongCounter++)
                    {
                        CMM.Test.TestSongs testSong = testSongs[testSongCounter];

                        if (testSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgSong.TAAScore = testSong.TAAScore;
                        }
                    }
                }
                return songList;

            }
            public static NPG.Song[] TagSongsTAAByStationScoreDate(NPG.Song[] songList, int stationID, string taaScoreDate)
            {
                CMM.TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(stationID, taaScoreDate);
                songList = TagSongsTAAByStationScoreDate(songList, taaScoreList, stationID);
                return songList;

            }
            public static NPG.Song[] TagSongsTAAByStationScoreDate(NPG.Song[] songList, CMM.TAAScore[] taaScoreList, int stationID)
            {
                CMM.Station cmmStation = new Station(stationID);
                Quintile.QuintileSetup[] quintileSetupList = Quintile.QuintileSetup.FormatQuintileListByFormat(16, cmmStation.FormatID);

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = songList[songCounter];

                    //reset values
                    npgSong.TAAScore = 0;
                    npgSong.TAADate = "";
                    npgSong.TAAQuintile = 0;
                    npgSong.TAAStyleName = "";
                    npgSong.TAARank = 0;


                    //based on the list get the score
                    CMM.TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, npgSong.MediabaseSongID);

                    if (taaScore.Score > 0)
                    {
                        npgSong.TAAScore = taaScore.Score;
                        npgSong.TAADate = taaScore.ScoreDate;
                        if (1 == 1)
                        {
                            npgSong.TAAQuintile = taaScore.TAAQuintile;
                            npgSong.TAAStyleName = Quintile.SetQuintileStyleName(npgSong.TAAQuintile, false);
                        }
                        else
                        {
                            int tempScore = Functions.cmm_cint(npgSong.TAAScore * 10);
                            npgSong.TAAQuintile = Quintile.QuintileSetup.GetQuintileFromScore(quintileSetupList, tempScore, npgSong.GRC);
                            npgSong.TAAStyleName = Quintile.SetQuintileStyleName(npgSong.TAAQuintile, false);
                        }
                    }
                    else
                    {
                        npgSong.TAAScore = 0;
                        npgSong.TAADate = "";
                        npgSong.TAAQuintile = taaScore.TAAQuintile;
                        npgSong.TAAStyleName = Quintile.SetQuintileStyleName(npgSong.TAAQuintile, true);
                    }
                }
                return songList;

            }
            public static NPG.Song[] TagSongsTAAAverageByStationScoreDate(NPG.Song[] averageTAASongList, TAAScore[] taaScoreList)
            {
                for (int averageSongCounter = 0; averageSongCounter < averageTAASongList.Length; averageSongCounter++)
                {
                    CMM.NPG.Song averageNPSong = averageTAASongList[averageSongCounter];

                    CMM.TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, averageNPSong.MediabaseSongID);

                    if (taaScore.Score > 0)
                    {
                        averageNPSong.TAAAverageTotal += taaScore.Score;
                        averageNPSong.TAAAverageCounter++;
                        averageNPSong.TAAAverage = Functions.cmm_divide(averageNPSong.TAAAverageTotal, averageNPSong.TAAAverageCounter);
                    }

                }
                return averageTAASongList;

            }
            public static NPG.Song[] TagSongsTAAAverageQuintiles(NPG.Song[] songList)
            {
                NPG.Song[] filteredSongList = null;

                //let's do gold
                filteredSongList = Array.FindAll(songList, x => x.GRC == "G");
                filteredSongList = NPG.SetQuintileByTAAAverageScore(filteredSongList);
                for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                {
                    NPG.Song filteredSong = filteredSongList[songCounter];

                    for (int npgSongCounter = 0; npgSongCounter < songList.Length; npgSongCounter++)
                    {
                        CMM.NPG.Song npgSong = songList[npgSongCounter];
                        if (npgSong.MediabaseSongID == filteredSong.MediabaseSongID)
                        {
                            npgSong.TAAAverageStyleName = filteredSong.TAAAverageStyleName;
                            break;
                        }
                    }
                }

                //let's do C,R
                filteredSongList = Array.FindAll(songList, x => x.GRC == "C" || x.GRC == "R");
                filteredSongList = NPG.SetQuintileByTAAAverageScore(filteredSongList);
                for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                {
                    NPG.Song filteredSong = filteredSongList[songCounter];

                    for (int npgSongCounter = 0; npgSongCounter < songList.Length; npgSongCounter++)
                    {
                        CMM.NPG.Song npgSong = songList[npgSongCounter];
                        if (npgSong.MediabaseSongID == filteredSong.MediabaseSongID)
                        {
                            npgSong.TAAAverageStyleName = filteredSong.TAAAverageStyleName;
                            break;
                        }
                    }
                }

                return songList;
            }
            /*************************************************************************/

            /*************************************************************************/
            /*                                 Sort Options                          */
            /*************************************************************************/
            //---------------------------------------------
            // Sort Helpers
            //---------------------------------------------
            public static void ResetSortValues(NPG.Song[] songList, int initialValue = 0)
            {
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];
                    npgSong.SortOrder = 0;
                    npgSong.SortValue = initialValue;
                }
            }

            public static NPG.Song[] SortBySortOrder(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SortOrder.CompareTo(y.SortOrder); });
                return songList;
            }
            public static void SortBySortValueDescending(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SortValue.CompareTo(y.SortValue); });
                Array.Reverse(songList);
            }
            public static void SortBySortValue(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SortValue.CompareTo(y.SortValue); });
            }
            //---------------------------------------------
            /**   SONG FIELDS */
            //---------------------------------------------
            #region
            public static NPG.Song[] SortByArtistTitle(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SongInformation.ArtistInformation.ArtistName.CompareTo(y.SongInformation.ArtistInformation.ArtistName); });
                return songList;
            }
            public static NPG.Song[] SortByYear(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SongInformation.SongYear.CompareTo(y.SongInformation.SongYear); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByTAA(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TAAScore.CompareTo(y.TAAScore); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByTAAAverage(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TAAScore.CompareTo(y.TAAAverage); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByTAARank(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TAAScore.CompareTo(y.TAAScore); });
                Array.Reverse(songList);
                return songList;
            }

            public static NPG.Song[] SortByTAADate(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TAADate.CompareTo(y.TAADate); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByLastMonitoredDate(NPG.Song[] songList)
            {
                DateTime dateTimeNow = DateTime.Now;

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];
                    if (string.IsNullOrEmpty(CMM.Functions.cmm_date(npgSong.LastMonitoredDate)))
                    {
                        npgSong.LastMonitoredDateForSort = dateTimeNow;
                    }
                    else
                    {
                        npgSong.LastMonitoredDateForSort = Functions.CDate(Functions.cmm_date(npgSong.LastMonitoredDate));
                    }
                }

                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.FirstMonitoredDateForSort.CompareTo(y.FirstMonitoredDateForSort); });
                return songList;
            }
            public static NPG.Song[] SortByMediabaseSongID(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.MediabaseSongID.CompareTo(y.MediabaseSongID); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByFirstMonitoredDate(NPG.Song[] songList)
            {
                DateTime dateTimeNow = DateTime.Now;

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];
                    if (string.IsNullOrEmpty(CMM.Functions.cmm_date(npgSong.FirstMonitoredDate)))
                    {
                        npgSong.FirstMonitoredDateForSort = dateTimeNow;
                    }
                    else
                    {
                        npgSong.FirstMonitoredDateForSort = Functions.CDate(Functions.cmm_date(npgSong.FirstMonitoredDate));
                    }
                }

                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.FirstMonitoredDateForSort.CompareTo(y.FirstMonitoredDateForSort); });


                return songList;


            }
            public static NPG.Song[] SortByGRCCode(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GRC.CompareTo(y.GRC); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByTempo(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.TempoName.CompareTo(y.TempoName); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByGenre(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GenreName.CompareTo(y.GenreName); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortBySongCategory(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SongCategoryName.CompareTo(y.SongCategoryName); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByRecordLabel(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SongInformation.RecordLabel.CompareTo(y.SongInformation.RecordLabel); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByRecordLabelGroup(NPG.Song[] songList)
            {
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.SongInformation.RecordLabelGroup.CompareTo(y.SongInformation.RecordLabelGroup); });
                Array.Reverse(songList);
                return songList;
            }
            public static NPG.Song[] SortByGSelectorCategory(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorCategory))
                    {
                        song.GSelectorCategory = tempReplace;
                    }
                }

                //sort it
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorCategory.CompareTo(y.GSelectorCategory); });

                //replace the value back to blank
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorCategory == tempReplace)
                    {
                        song.GSelectorCategory = "";
                    }
                }
                return songList;
            }
            public static NPG.Song[] SortByGSelectorEnergy(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorEnergy))
                    {
                        song.GSelectorEnergy = tempReplace;
                    }
                }

                //sort the array
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorEnergy.CompareTo(y.GSelectorEnergy); });

                //replace the value back to blank
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorEnergy == tempReplace)
                    {
                        song.GSelectorEnergy = "";
                    }
                }

                return songList;
            }
            public static NPG.Song[] SortByGSelectorMood(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorMood))
                    {
                        song.GSelectorMood = tempReplace;
                    }
                }

                //sort the array
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorMood.CompareTo(y.GSelectorMood); });

                //replace the value back to blank
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorMood == tempReplace)
                    {
                        song.GSelectorMood = "";
                    }
                }
                return songList;
            }
            public static NPG.Song[] SortByGSelectorTempo(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorTempo))
                    {
                        song.GSelectorTempo = tempReplace;
                    }
                }

                //sort the array
                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorTempo.CompareTo(y.GSelectorTempo); });


                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorTempo == tempReplace)
                    {
                        song.GSelectorTempo = "";
                    }
                }

                return songList;
            }
            public static NPG.Song[] SortByGSelectorSoundCode(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorSoundCode))
                    {
                        song.GSelectorSoundCode = tempReplace;
                    }
                }

                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorSoundCode.CompareTo(y.GSelectorSoundCode); });

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorSoundCode == tempReplace)
                    {
                        song.GSelectorSoundCode = "";
                    }
                }
                return songList;
            }
            public static NPG.Song[] SortByGSelectorGenre(NPG.Song[] songList)
            {
                string tempReplace = "ZZZZZZ-TEMP";
                //first we want to set any records that have nothing with something that will put it at the bottom, "ZZZZZ-TEMP"
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (string.IsNullOrEmpty(song.GSelectorGenre))
                    {
                        song.GSelectorGenre = tempReplace;
                    }
                }

                Array.Sort(songList, delegate (NPG.Song x, NPG.Song y) { return x.GSelectorGenre.CompareTo(y.GSelectorGenre); });

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song song = songList[songCounter];
                    if (song.GSelectorGenre == tempReplace)
                    {
                        song.GSelectorGenre = "";
                    }
                }
                return songList;
            }
            #endregion

            /**   Scores */
            public static NPG.Song[] SortByScoreMostRecent(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList);

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgUniqueSong.SortValue = npgSong.MostRecentScore;
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValueDescending(uniqueSongList);
                return uniqueSongList;
            }
            public static NPG.Song[] SortByScoreAverage(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList);

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgUniqueSong.SortValue = npgSong.AverageScore;
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValueDescending(uniqueSongList);
                return uniqueSongList;
            }
            public static NPG.Song[] SortByScoreAverageRank(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList, 99999999); ///make the default high

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            if (npgSong.AverageScoreRank > 0)
                            {
                                npgUniqueSong.SortValue = npgSong.AverageScoreRank;
                            }
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValue(uniqueSongList);
                return uniqueSongList;
            }



            /* spin counts */
            public static NPG.Song[] SortBySpinCount(NPG.Song[] uniqueSongList, CMM.Song.SpinsToDate[] songSpinCountList)
            {
                //reset the values
                ResetSortValues(uniqueSongList);

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songSpinCountList.Length; songCounter++)
                {
                    CMM.Song.SpinsToDate spinsToDate = songSpinCountList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == spinsToDate.MediabaseSongID)
                        {
                            npgUniqueSong.SortValue = spinsToDate.ComputedSpinCount;
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValueDescending(uniqueSongList);
                return uniqueSongList;
            }
            public static NPG.Song[] SortBySpinCountRank(NPG.Song[] uniqueSongList, CMM.Song.SpinsToDate[] songSpinCountList)
            {
                //reset the values
                ResetSortValues(uniqueSongList, 99999999);

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songSpinCountList.Length; songCounter++)
                {
                    CMM.Song.SpinsToDate spinsToDate = songSpinCountList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == spinsToDate.MediabaseSongID)
                        {
                            if (spinsToDate.SpinRank > 0)
                            {
                                npgUniqueSong.SortValue = spinsToDate.SpinRank;
                            }
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValue(uniqueSongList);
                return uniqueSongList;
            }

            public static NPG.Song[] SortBySpinAverageAllStations(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList); ///make the default high

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgUniqueSong.SortValue = npgSong.SpinAverageStationsAllSpinCount;
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValueDescending(uniqueSongList);
                return uniqueSongList;
            }
            public static NPG.Song[] SortBySpinAverageAllStationsRank(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList, 99999999); ///make the default high

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            if (npgSong.SpinAverageStationsAllRank > 0)
                            {
                                npgUniqueSong.SortValue = npgSong.SpinAverageStationsAllRank;
                            }
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValue(uniqueSongList);
                return uniqueSongList;
            }

            public static NPG.Song[] SortBySpinAverageSpunStations(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList); ///make the default high

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            npgUniqueSong.SortValue = npgSong.SpinAverageStationsSpunSpinCount;
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValueDescending(uniqueSongList);
                return uniqueSongList;
            }
            public static NPG.Song[] SortBySpinAverageSpunStationsRank(NPG.Song[] uniqueSongList, NPG.Song[] songList)
            {
                //reset the values
                ResetSortValues(uniqueSongList, 99999999); ///make the default high

                //loop through all the breakout songs
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    //now loop through the unique list and find the song and the set the score
                    for (int uniqueSongCounter = 0; uniqueSongCounter < uniqueSongList.Length; uniqueSongCounter++)
                    {
                        NPG.Song npgUniqueSong = uniqueSongList[uniqueSongCounter];
                        if (npgUniqueSong.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            if (npgSong.SpinAverageStationsAllRank > 0)
                            {
                                npgUniqueSong.SortValue = npgSong.SpinAverageStationsSpunRank;
                            }
                            break;
                        }
                    }

                }

                //Final Sort
                SortBySortValue(uniqueSongList);
                return uniqueSongList;
            }

            /**-------------------------*/
            /**         Final Sort      */
            /**-------------------------*/

            /*************************************************************************/

            /*************************************************************************/
            public static void ComputeDayPartsFromAirplayLogs(NPG.Song[] songList, CMM.MediabaseAirPlayLogs[] airPlayLogs)
            {
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    for (int airplayCounter = 0; airplayCounter < airPlayLogs.Length; airplayCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = airPlayLogs[airplayCounter];

                        if (airPlayLog.MediabaseSongID == npgSong.MediabaseSongID)
                        {
                            switch (airPlayLog.DayPart)
                            {
                                case Mediabase.DAYPART_DP1:
                                    npgSong.SpinsDP1++;
                                    break;
                                case Mediabase.DAYPART_DP2:
                                    npgSong.SpinsDP2++;
                                    break;
                                case Mediabase.DAYPART_DP3:
                                    npgSong.SpinsDP3++;
                                    break;
                                case Mediabase.DAYPART_DP4:
                                    npgSong.SpinsDP4++;
                                    break;
                                case Mediabase.DAYPART_DP5:
                                    npgSong.SpinsDP5++;
                                    break;
                            }
                            npgSong.SpinsAllDay = CMM.Mediabase.ComputeSpinsAll(npgSong.SpinsDP1, npgSong.SpinsDP2, npgSong.SpinsDP3, npgSong.SpinsDP4, npgSong.SpinsDP5);
                        }
                    }
                }


                //now set the quintiels

            }
            /*************************************************************************/
            /*************************************************************************/
            /*************************************************************************/

            

            public static NPG.Song[] UniqueSongListFromMediabaseAirplayLogs(MediabaseAirPlayLogs[] airplayLogs)
            {
                string mediabaseSongList = "";

                for (int airplayCounter = 0; airplayCounter < airplayLogs.Length; airplayCounter++)
                {
                    MediabaseAirPlayLogs airplayLog = airplayLogs[airplayCounter];

                    //track a list of Mediabase Song IDs
                    if (!string.IsNullOrEmpty(mediabaseSongList))
                    {
                        mediabaseSongList += ",";
                    }
                    mediabaseSongList += airplayLog.MediabaseSongID;

                    mediabaseSongList = Functions.RemoveDuplicates(mediabaseSongList);

                }

                string[] mediabaseSongArray = Functions.Split(mediabaseSongList);


                NPG.Song[] uniqueSongList = new Song[mediabaseSongArray.Length];

                for (int songCounter = 0; songCounter < mediabaseSongArray.Length; songCounter++)
                {
                    uniqueSongList[songCounter] = new Song();
                    uniqueSongList[songCounter].ValidRecord = false;

                    int mediabaseSongID = Functions.cmm_cint(mediabaseSongArray[songCounter]);
                    if (mediabaseSongID > 0)
                    {
                        uniqueSongList[songCounter].ValidRecord = true;
                        uniqueSongList[songCounter].MediabaseSongID = mediabaseSongID;
                    }
                }


                uniqueSongList = Array.FindAll(uniqueSongList, x => x.ValidRecord == true);

                return uniqueSongList;
            }
            public static Genre[] UniqueGenreListFromSongList(NPG.Song[] songList)
            {
                string genreStringList = "";

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    if (!string.IsNullOrEmpty(genreStringList))
                    {
                        genreStringList += ",";
                    }
                    genreStringList += npgSong.GenreID;

                    genreStringList = Functions.RemoveDuplicates(genreStringList);

                }

                string[] genreListArray = Functions.Split(genreStringList);

                CMM.Genre[] genreList = new Genre[genreListArray.Length];



                for (int genreCounter = 0; genreCounter < genreListArray.Length; genreCounter++)
                {

                    genreList[genreCounter] = new Genre();
                    genreList[genreCounter].ValidRecord = false;

                    int genreID = Functions.cmm_cint(genreListArray[genreCounter]);
                    if (genreID > 0)
                    {
                        genreList[genreCounter] = new Genre(genreID);
                        genreList[genreCounter].ValidRecord = true;
                    }
                }

                genreList = Array.FindAll(genreList, x => x.ValidRecord == true);

                return genreList;

            }

        }
    }
   
         
}
