using System;
using System.Data;
using System.Web;

namespace CMM
{
    public class Test
    {


        public class TestData
        {
            public int ProjectID = 0;
            public Test.TestBreakouts[] testBreakouts = null;
            public Test.TestScores[] testScores = null;
            public Test.TestSongs[] testSongs = null;
            public CMM.Song[] songList = null;
            public CMM.Artist[] artistList = null;
            public CMM.Breakout[] breakoutList = null;
            public CMM.BreakoutScale[] breakouScaleList = null;

            public TestData()
            {
                //this will be used primarily for the CustomConsolidated
                testBreakouts = new Test.TestBreakouts[0];
                testScores = new Test.TestScores[0];
                testSongs = new Test.TestSongs[0];
            }
            public TestData(int projectID)
            {
                this.ProjectID = projectID;
                testBreakouts = Test.TestBreakouts.GetTestBreakouts(projectID);
                testScores = Test.TestScores.GetTestScores(projectID);
                testSongs = Test.TestSongs.GetTestSongs(projectID);

                //now load all the breakouts
                breakoutList = new Breakout[testBreakouts.Length];
                for (int testBreakoutCounter = 0; testBreakoutCounter < testBreakouts.Length; testBreakoutCounter++)
                {
                    Test.TestBreakouts testBreakout = testBreakouts[testBreakoutCounter];
                    breakoutList[testBreakoutCounter] = new Breakout(testBreakout.BreakoutID);
                }

                //now load all the songs
                songList = new CMM.Song[testSongs.Length];
                for (int testSongCounter = 0; testSongCounter < testSongs.Length; testSongCounter++)
                {
                    Test.TestSongs testSong = testSongs[testSongCounter];
                    songList[testSongCounter] = new Song(testSong.CMMSongID);
                }

                //now load all the artists
                artistList = new CMM.Artist[testSongs.Length];
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.Song song = songList[songCounter];                    
                    artistList[songCounter] = new Artist(song.ArtistID);
                }
            }
            public Test.TestScores[] GetScoresByBreakoutTestSongID(int breakoutID, int testSongID)
            {

                //this will filter out scores based on breakout
                Test.TestScores[] breakoutScores = Array.FindAll(this.testScores, x => x.BreakoutID == breakoutID);
                //now breakout the scores by TestSongID
                Test.TestScores[] testSongScores = Array.FindAll(breakoutScores, x => x.TestSongID == testSongID);

                return testSongScores;

            }
            public Test.TestScores[] GetScoresByBreakoutMediabaseSongID(int breakoutID, int mediabaseSongID)
            {

                //this will filter out scores based on breakout
                Test.TestScores[] breakoutScores = Array.FindAll(this.testScores, x => x.BreakoutID == breakoutID);

                Test.TestSongs[] testSongList = this.testSongs;

                int testSongID = 0;
                for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++ )
                {
                    Test.TestSongs testSong = testSongList[testSongCounter];

                    if (testSong.MediabaseSongID == mediabaseSongID)
                    {
                        testSongID = testSong.TestSongID;
                        break;
                    }
                }

                //now breakout the scores by TestSongID
                Test.TestScores[] testSongScores = Array.FindAll(breakoutScores, x => x.TestSongID == testSongID);

                return testSongScores;

            }
            public int GetScoresByBreakoutScaleTestSongID(BreakoutScale breakoutScale, int testSongID)
            {

                //this will filter out scores based on breakout
                Test.TestScores[] breakoutScores = Array.FindAll(this.testScores, x => x.BreakoutID == breakoutScale.BreakoutID);
                //now breakout the scores by TestSongID
                Test.TestScores[] testSongScores = Array.FindAll(breakoutScores, x => x.TestSongID == testSongID);

                if (testSongScores.Length >= 1)
                {
                    try
                    {
                        switch (breakoutScale.BreakoutScaleNameID)
                        {
                            case 1:
                                return CMM.Functions.cmm_cint(testSongScores[0].UNF);
                            case 2:
                                return CMM.Functions.cmm_cint(testSongScores[0].NEG);
                            case 3:
                                return CMM.Functions.cmm_cint(testSongScores[0].DDL);
                            case 4:
                                return CMM.Functions.cmm_cint(testSongScores[0].NOP);
                            case 5:
                                return CMM.Functions.cmm_cint(testSongScores[0].LIK);
                            case 6:
                                return CMM.Functions.cmm_cint(testSongScores[0].FAV);
                            case 7:
                                return CMM.Functions.cmm_cint(testSongScores[0].POP);
                            case 8:
                                return CMM.Functions.cmm_cint(testSongScores[0].PTL);
                            case 9:
                               return CMM.Functions.cmm_cint(testSongScores[0].POP2);
                        }
                    }
                    finally
                    {

                    }

                }

                return -1;

            }
            public Test.TestScores[] GetScoresByBreakoutID(int breakoutID)
            {

                //this will filter out scores based on breakout
                Test.TestScores[] breakoutScores = Array.FindAll(this.testScores, x => x.BreakoutID == breakoutID);

                return breakoutScores;

            }
            public Test.TestSongs  FindTestSong(int testSongID)
            {
                Test.TestSongs foundTestSong = new Test.TestSongs();

                for (int counter = 0; counter < this.testSongs.Length; counter++)
                {
                    Test.TestSongs testSong = this.testSongs[counter];
                    if (testSong.TestSongID == testSongID)
                    {
                        return testSong;
                    }
                }

                return foundTestSong;
            }
            public Test.TestSongs FindTestSongByMediabaseSongID(int mediabaseSongID)
            {
                Test.TestSongs foundTestSong = new Test.TestSongs();

                for (int counter = 0; counter < this.testSongs.Length; counter++)
                {
                    Test.TestSongs testSong = this.testSongs[counter];
                    if (testSong.MediabaseSongID == mediabaseSongID)
                    {
                        return testSong;
                    }
                }

                return foundTestSong;
            }
            public Song FindSong(int cmmSongID)
            {
                Song foundSong = new Song();

                for (int counter = 0; counter < this.songList.Length; counter++)
                {
                    Song song = this.songList[counter];
                    if (song.CMMSongID == cmmSongID)
                    {
                        return song;
                    }
                }

                return foundSong;
            }
            public Artist FindArtist(int artistID)
            {
                Artist foundArtist = new Artist();

                for (int counter = 0; counter < this.artistList.Length; counter++)
                {
                    Artist artist = this.artistList[counter];
                    if (artist.ArtistID == artistID)
                    {
                        return artist;
                    }
                }

                return foundArtist;
            }

            public static TestBreakouts FindBreakout(int projectID, int breakoutID)
            {
                Test.TestData testData = new TestData(projectID);

                CMM.Test.TestBreakouts testBreakout = testData.FindTestBreakout(breakoutID);
                return testBreakout;

            }
            public Breakout FindBreakout(int breakoutID)
            {
                Breakout foundBreakout = new Breakout();

                for (int counter = 0; counter < this.breakoutList.Length; counter++)
                {
                    Breakout breakout = this.breakoutList[counter];
                    if (breakout.BreakoutID == breakoutID)
                    {
                        return breakout;
                    }
                }

                return foundBreakout;
            }
            public TestBreakouts FindTestBreakout(int breakoutID)
            {
                TestBreakouts foundTestBreakout = new TestBreakouts();

                for (int counter = 0; counter < this.testBreakouts.Length; counter++)
                {
                    TestBreakouts testBreakout = this.testBreakouts[counter];
                    if (testBreakout.BreakoutID == breakoutID)
                    {
                        return testBreakout;
                    }
                }

                return foundTestBreakout;
            }
            public static void UpdateQuintiles(int projectID)
            {
                Test.TestBreakouts[] testBreakoutList = Test.TestBreakouts.GetTestBreakouts(projectID);


                for (int counter = 0; counter < testBreakoutList.Length; counter++)
                {
                    Test.TestBreakouts testBreakout = testBreakoutList[counter];
                    Test.TestBreakouts.UpdateQuintiles(testBreakout.TestBreakoutID);
                }
            }

      

        }
        public class TestBreakouts
        {
            private int MasterTableID = 143;
            

            public int TestBreakoutID = 0;
            public int ProjectID = 0;
            public int BreakoutID = 0;
            public int Target = 0;
            public int Actual = 0;
            public int ShowOrder = 0;
            public int TagNameID = 0;
            public bool ExportBreakout = false;
            public bool MusicLabExportBreakout = false;
            public bool IncludeInOMTSort = false; //10.18.22

            public CMM.Breakout Breakout = null;

            //for OMT Sort
            public int TotalRecords = 0;

            public TestBreakouts() { }
            public TestBreakouts(int testBreakoutID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-breakout-information");
                    data.AddParam("@TestBreakoutID", testBreakoutID);
                    dt = data.GetData(true, "TestBreakouts");
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "TestBreakouts()");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("TestBreakouts()", Functions.WebsiteRootLocation());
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

                try
                {
                    this.TestBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestBreakoutID", function));
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.Target = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Target", function));
                    this.Actual = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Actual", function));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                    this.TagNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TagNameID", function));
                    this.ExportBreakout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExportBreakout", function));
                    this.MusicLabExportBreakout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabExportBreakout", function));
                    this.IncludeInOMTSort = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeInOMTSort", function));


                }
                catch (Exception ex)
                {
                    Log log = new Log("TestBreakouts", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.TestBreakoutID, fieldValue, trackChanges);
            }
            public static Test.TestBreakouts[] GetTestBreakouts(int projectID)
            {
                Test.TestBreakouts[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "TestBreakouts.GetTestBreakouts()";

                try
                {

                    data.StoredProcedure = "ProjectTest_Process";                   
                    data.AddParam("@Type", "project-breakout-list");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, localFunction);
                    theList = new Test.TestBreakouts[dt.Rows.Count];

                    counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Test.TestBreakouts();
                        theList[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("ProjectID", projectID);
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
            public static Test.TestBreakouts[] GetTestBreakoutsShowOrder(int projectID)
            {
                Test.TestBreakouts[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "TestBreakouts.GetTestBreakoutsShowOrder()";

                try
                {

                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "project-breakout-list-show-order");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, localFunction);
                    theList = new Test.TestBreakouts[dt.Rows.Count];

                    counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Test.TestBreakouts();
                        theList[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("ProjectID", projectID);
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
            public static DropDownData[] BreakoutDropDownList(TestBreakouts[] testBreakoutList)
            {

                DropDownData[] dropDownList = new DropDownData[testBreakoutList.Length + 1];
                int recordCounter = 0;


                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription ="--  Choose One --";
                recordCounter++;
           

                for (int counter = 0; counter < testBreakoutList.Length; counter++)
                {
                    TestBreakouts testBreakout = testBreakoutList[counter];
                    Breakout breakout = new Breakout(testBreakout.BreakoutID);

                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = breakout.BreakoutID.ToString();
                    dropDownList[recordCounter].DropDownDescription = breakout.BreakoutName ;
                    recordCounter++;
                }

                return dropDownList;

            }
            public static void UpdateQuintiles(int testBreakoutID)
            {
                DatabaseConnect data = new DatabaseConnect();
               
                try
                {

                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-scores-set-quintiles");
                    data.AddParam("@TestBreakoutID", testBreakoutID);
                    data.Execute();                  
                }
                catch (Exception ex)
                {
                    Log log = new Log("Test.TestBreakouts.UpdateQuintiles", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {                  
                    data.Dispose();
                }
            }

            public static void ReOrder(int projectID, string testBreakoutList)
            {
                string[] testBreakoutArray = Functions.Split(testBreakoutList);

                int showOrder = 0;
                for (int counter = 0; counter < testBreakoutArray.Length; counter++)
                {
                    int testBreakoutID = Functions.cmm_cint(testBreakoutArray[counter]);
                    if (testBreakoutID > 0)
                    {
                        showOrder++;
                        CMM.Test.TestBreakouts testBreakout = new TestBreakouts(testBreakoutID);
                        testBreakout.Update("ShowOrder", showOrder);

                        int includeInOMT = Functions.cmm_cint(Functions.FormDataNumber("IncludeInOMTSort_" + testBreakoutID));
                        testBreakout.Update("IncludeInOMTSort", includeInOMT);

                    }
                }
            }


            public static TestBreakouts FindByBreakoutID(TestBreakouts[] testBreakoutList, int breakoutID)
            {
                CMM.Test.TestBreakouts findTestBreakkout = new TestBreakouts();

                for (int counter = 0; counter < testBreakoutList.Length; counter++)
                {
                    CMM.Test.TestBreakouts checkTestBreakout = testBreakoutList[counter];
                    if (checkTestBreakout.BreakoutID == breakoutID)
                    {
                        return checkTestBreakout;
                    }
                }

                return findTestBreakkout;
            }
    

            public void LoadBreakoutInformation()
            {
                if (this.Breakout == null)
                {
                    this.Breakout = new Breakout(this.BreakoutID);
                    this.Breakout.LoadBreakoutScales();
                }
            }
        }
        public class TestScores
        {
            public int TestScoreID = 0;
            public int ProjectID = 0;
            public int TestSongID = 0;
            public int BreakoutID = 0;

            //scale 1
            public int UNF = 0;
            public uint UNFColorCode = 0;
            public int UNFQuintileValue = 0;
            public string UNFQuintileStyleName = "";
            public int BandQuintileUNF = 0;

            //scale2
            public int NEG = 0;
            public uint NEGColorCode = 0;
            public int NEGQuintileValue = 0;
             public string NEGQuintileStyleName = "";
            public int BandQuintileNEG = 0;

            //scale3
            public int DDL = 0;
            public uint DDLColorCode = 0;
            public int DDLQuintileValue = 0;
             public string DDLQuintileStyleName = "";
            public int BandQuintileDDL = 0;

            //scale4
            public int NOP = 0;
            public uint NOPColorCode = 0;
            public int NOPQuintileValue = 0;
             public string NOPQuintileStyleName = "";
            public int BandQuintileNOP = 0;

            //scale5
            public int LIK = 0;
            public uint LIKColorCode = 0;
            public int LIKQuintileValue = 0;
            public string LIKQuintileStyleName = "";
            public int BandQuintileLIK = 0;

            //scale6
            public int FAV = 0;
            public uint FAVColorCode = 0;
            public int FAVQuintileValue = 0;
            public string FAVQuintileStyleName = "";
            public int BandQuintileFAV = 0;

            //scale7
            public int POP = 0;
            public uint POPColorCode = 0;
            public int POPQuintileValue = 0;
             public string POPQuintileStyleName = "";
            public int BandQuintilePOP = 0;

            //scale8
            public int PTL = 0;
            public uint PTLColorCode = 0;
            public int PTLQuintileValue = 0;
             public string PTLQuintileStyleName = "";
            public int BandQuintilePTL = 0;

            //scale9
            public int POP2 = 0;
           // public int POP2Rank = 0;
           // public uint POP2ColorCode = 0;
         //   public int POP2QuintileValue = 0;
             //public string POP2QuintileStyleName = "";
         //   public int BandQuintile2POP = 0;
            
            public TestScores() { }
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.TestScoreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestScoreID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.TestSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestSongID", function));
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", function));



                    this.UNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreUNF", function))));
                    this.NEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNEG", function))));
                    this.DDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreDDL", function))));
                    this.NOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNOP", function))));
                    this.LIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreLIK", function))));
                    this.FAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreFAV", function))));
                    this.POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePOP", function))));
                    this.PTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePTL", function))));
                  this.POP2 = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Score2POP", function))));

                    this.UNFQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileUNF", function));
                    this.NEGQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileNEG", function));
                    this.DDLQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileDDL", function));
                    this.NOPQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileNOP", function));
                    this.LIKQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileLIK", function));
                    this.FAVQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileFAV", function));
                    this.POPQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintilePOP", function));
                    this.PTLQuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintilePTL", function));
//dion_delete                    this.POP2QuintileValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile2POP", function));

                    //load styles
                    this.UNFQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.UNFQuintileValue,true);
                    this.NEGQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.NEGQuintileValue, true);
                    this.DDLQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.DDLQuintileValue, true);
                    this.NOPQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.NOPQuintileValue, true);
                    this.LIKQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.LIKQuintileValue, true);
                    this.FAVQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.FAVQuintileValue, true);
                    this.POPQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.POPQuintileValue, true);
                    this.PTLQuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.PTLQuintileValue, true);
          //dionm_delete          this.POP2QuintileStyleName = CMM.Quintile.SetQuintileStyleName(this.POP2QuintileValue, true);

                }
                catch (Exception ex)
                {
                    Log log = new Log("Test.TestScores.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static Test.TestScores[] GetTestScores(int projectID)
            {
                Test.TestScores[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-scores");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, "Test.TestScores.GetScores");
                    theList = new Test.TestScores[dt.Rows.Count];

                    counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Test.TestScores();
                        theList[counter].LoadRecord(row, "Test.TestScores.GetScores");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("Test.TestScores.GetScores", Functions.WebsiteRootLocation());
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
            public static void AddScores(int projectID, int breakoutID, int testSongID, int scoreUNF, int scoreNEG, int scoreDDL, int scoreNOP, int scoreLIK, int scoreFAV, int scorePOP, int scorePTL, int score2POP)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-add-scores");
                    data.AddParam("@ProjectID", projectID);
                    data.AddParam("@BreakoutID", breakoutID);
                    data.AddParam("@TestSongID", testSongID);
                    data.AddParam("@ScoreUNF", scoreUNF);
                    data.AddParam("@ScoreNEG", scoreNEG);
                    data.AddParam("@ScoreDDL", scoreDDL);
                    data.AddParam("@ScoreNOP", scoreNOP);
                    data.AddParam("@ScoreLIK", scoreLIK);
                    data.AddParam("@ScoreFAV", scoreFAV);
                    data.AddParam("@ScorePOP", scorePOP);
                    data.AddParam("@ScorePTL", scorePTL);
                    data.AddParam("@Score2POP", score2POP);
                    data.Execute(true);
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

            }

            public static void AddFitScore(int projectID, int breakoutID, int testSongID, int fitScore)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-add-score-fit");
                    data.AddParam("@ProjectID", projectID);
                    data.AddParam("@BreakoutID", breakoutID);
                    data.AddParam("@TestSongID", testSongID);
                    data.AddParam("@ScorePOP", fitScore);
                    data.Execute(true);
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

            }

            public static void ColorScores(TestScores[] testScoresList)
            {
                testScoresList = Array.FindAll(testScoresList, x => x.BreakoutID == 1);


                Quintile[] unfQuintileList = new Quintile[testScoresList.Length];
                Quintile[] negQuintileList = new Quintile[testScoresList.Length];
                Quintile[] ddlQuintileList = new Quintile[testScoresList.Length];
                Quintile[] nopQuintileList = new Quintile[testScoresList.Length];
                Quintile[] likQuintileList = new Quintile[testScoresList.Length];
                Quintile[] favQuintileList = new Quintile[testScoresList.Length];
                Quintile[] popQuintileList = new Quintile[testScoresList.Length];
                Quintile[] ptlQuintileList = new Quintile[testScoresList.Length];
                Quintile[] pop2QuintileList = new Quintile[testScoresList.Length];

                for (int counter = 0; counter < testScoresList.Length; counter++)
                {
                    TestScores testScore = testScoresList[counter];

                    unfQuintileList[counter] = new Quintile();
                    unfQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.UNF);

                    negQuintileList[counter] = new Quintile();
                    negQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.NEG);

                    ddlQuintileList[counter] = new Quintile();
                    ddlQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.DDL);

                    nopQuintileList[counter] = new Quintile();
                    nopQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.NOP);

                    likQuintileList[counter] = new Quintile();
                    likQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.LIK);

                    favQuintileList[counter] = new Quintile();
                    favQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.FAV);

                    popQuintileList[counter] = new Quintile();
                    popQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.POP);

                    ptlQuintileList[counter] = new Quintile();
                    ptlQuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.PTL);

                  pop2QuintileList[counter] = new Quintile();
                pop2QuintileList[counter].ScoreValue = CMM.Functions.cmm_cint(testScore.POP2);
                }

                unfQuintileList = Quintile.SetQuintileValue(unfQuintileList);
                negQuintileList = Quintile.SetQuintileValue(negQuintileList);
                ddlQuintileList = Quintile.SetQuintileValue(ddlQuintileList);
                nopQuintileList = Quintile.SetQuintileValue(nopQuintileList);
                likQuintileList = Quintile.SetQuintileValue(likQuintileList);
                favQuintileList = Quintile.SetQuintileValue(favQuintileList);
                popQuintileList = Quintile.SetQuintileValue(popQuintileList);
                ptlQuintileList = Quintile.SetQuintileValue(ptlQuintileList);
                pop2QuintileList = Quintile.SetQuintileValue(pop2QuintileList);

                for (int counter = 0; counter < testScoresList.Length; counter++)
                {
                    TestScores testScore = testScoresList[counter];

                    Quintile findQuintile = null;

                    findQuintile = Quintile.FindScore(unfQuintileList, CMM.Functions.cmm_cint(testScore.UNF));
                    testScore.UNFQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(negQuintileList, CMM.Functions.cmm_cint(testScore.NEG));
                    testScore.NEGQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(ddlQuintileList, CMM.Functions.cmm_cint(testScore.DDL));
                    testScore.DDLQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(nopQuintileList, CMM.Functions.cmm_cint(testScore.NOP));
                    testScore.NOPQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(likQuintileList, CMM.Functions.cmm_cint(testScore.LIK));
                    testScore.LIKQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(popQuintileList, CMM.Functions.cmm_cint(testScore.POP));
                    testScore.POPQuintileValue = findQuintile.QuintileValue;

                    findQuintile = Quintile.FindScore(ptlQuintileList, CMM.Functions.cmm_cint(testScore.PTL));
                    testScore.PTLQuintileValue = findQuintile.QuintileValue;

                   findQuintile = Quintile.FindScore(pop2QuintileList, CMM.Functions.cmm_cint(testScore.POP2));
                  //testScore.POP2QuintileValue = findQuintile.QuintileValue;

                }
            }
        }
        public class TestSongs
        {
            public const int MasterTableID = 226;

            public int TestSongID = 0;
            public int CMMSongID = 0;
            public int MediabaseSongID = 0;
            public int ProjectID = 0;
            public int HookExchangeSongID = 0;
            public int HookExchangeHookID = 0;
            public bool NewHookExchangeHook = false;

            public int TotalPOPRank = 0; 


            //spins from beginning of time to test date
            //this is primarily used for SongHistory Report
            #region
            public int TestDateStationSpinsDP1 = 0; //renamed 5.12.19 StationSpinsDP1 = 0;//midnight - 6am
            public int TestDateStationSpinsDP2 = 0;//6am - 10am
            public int TestDateStationSpinsDP3 = 0;//10am - 3pm
            public int TestDateStationSpinsDP4 = 0;//3pm - 7pm
            public int TestDateStationSpinsDP5 = 0;//7pm - midnight

            public int TestDateMarketSpinsAllDay = 0; //renamed from MarketSpins 5.12.19
            #endregion

       
            //DION_DELETE???
            //week after spins
            //this is primariily used for spins-scores report
            #region
                /*
            public string WeekAfterDateRange = "";

            public int WeekAfterMarketSpinsAllDay = 0; //renamed 5.12.19 from WeekAfterMarket Spin
            public int WeekAfterMarketSpinsRank = 0;
            public uint WeekAfterMarketSpinsColor = 0;

            public int WeekAfterStationSpinsDP1 = 0;
            public int WeekAfterStationSpinsDP1Rank = 0;
            public uint WeekAfterStationSpinsDP1Color = 0;

            public int WeekAfterStationSpinsDP2 = 0;
            public int WeekAfterStationSpinsDP2Rank = 0;
            public uint WeekAfterStationSpinsDP2Color = 0;

            public int WeekAfterStationSpinsDP3 = 0;
            public int WeekAfterStationSpinsDP3Rank = 0;
            public uint WeekAfterStationSpinsDP3Color = 0;

            public int WeekAfterStationSpinsDP4 = 0;
            public int WeekAfterStationSpinsDP4Rank = 0;
            public uint WeekAfterStationSpinsDP4Color = 0;

            public int WeekAfterStationSpinsDP5 = 0;
            public int WeekAfterStationSpinsDP5Rank = 0;
            public uint WeekAfterStationSpinsDP5Color = 0;
            */
            #endregion

            public int MarketSpinsRank = 0;
            public uint MarketSpinsColor = 0;

             public string StationSpinsRange = "";


            //Compute Spins Values
            public int StationSpinsAllDay = 0;
            public uint StationSpinsAllDayColor = 0;

            public int StationSpins6amMid = 0;
            public uint StationSpins6amMidColor = 0;

            //DION_DELET   public int WeekAfterStationSpinsAllDay = 0;
            //DION_DELET     public uint WeekAfterStationSpinsAllDayColor = 0;

            //DION_DELET    public int WeekAfterStationSpins6amMid = 0;
            //DION_DELET    public uint WeekAfterStationSpins6amMidColor = 0;

            //total spins to date to current date(today)
            /* DION_DELETE_
              public int DION_StationSpinsToDateDP1 = 0;
              public int StationSpinsToDateDP2 = 0;
              public int StationSpinsToDateDP3 = 0;
              public int StationSpinsToDateDP4 = 0;
              public int StationSpinsToDateDP5 = 0;

              public int MarketSpinsToDateDP1 = 0;
              public int MarketSpinsToDateDP2 = 0;
              public int MarketSpinsToDateDP3 = 0;
              public int MarketSpinsToDateDP4 = 0;
              public int MarketSpinsToDateDP5 = 0;
              public string SpinsToDateLastDate = ""; 
            */
            public int DuplicateMediabaseSongID = 0;
            public string FirstMonitoredDate = "";

             public string GRC = "";
            public int StationCount = 0;
            public int NumProjects = 0;


            //non-db field
            public int DayTimeSpins = 0; //6a-7p            

            //use rank for SpinsScores
            //DION_DELET    public double TotalPOP = 0;
            //DION_DELET    public int SpinsRank = 0;
            //DION_DELET    public int TotalRank = 0;

            public int SongCategoryID = 0;      //3.6.19
            public string SongCategoryName = "";    //this is pulled in using the SongCategoryID
            public double TAAScore = 0;

         
   
            /*************************************************************************/
            public TestSongs() { }
            public TestSongs(int testSongID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "TestSong_Process";
                    data.AddParam("@Type", "testsong-information");
                    data.AddParam("@TestSongID", testSongID);
                    dt = data.GetData(true, "TestSongs.Load()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "TestSongs.Load()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.Load()", Functions.WebsiteRootLocation());
                    log.AddNote("AlertTypeID", 0);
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
                try
                {
                    this.TestSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestSongID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.HookExchangeHookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookExchangeHookID", function));
                    this.HookExchangeSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookExchangeSongID", function));
                    this.NewHookExchangeHook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewHookExchangeHook", function));

                 //DION_DELETE   this.WeekAfterDateRange = DatabaseConnect.DataRowField(row, "WeekAfterDateRange", function);
                    this.StationSpinsRange = DatabaseConnect.DataRowField(row, "StationSpinsRange", function);


                    this.TestDateStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP1", function));
                    this.TestDateStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP2", function));
                    this.TestDateStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP3", function));
                    this.TestDateStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP4", function));
                    this.TestDateStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP5", function));

                    this.TestDateMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateMarketSpinsAllDay", function));


                    //DION_DELETE  this.WeekAfterStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterStationSpinsDP1", function));
                    //DION_DELETE  this.WeekAfterStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterStationSpinsDP2", function));
                    //DION_DELETE  this.WeekAfterStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterStationSpinsDP3", function));
                    //DION_DELETE  this.WeekAfterStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterStationSpinsDP4", function));
                    //DION_DELETE  this.WeekAfterStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterStationSpinsDP5", function));

                    //DION_DELETE  this.WeekAfterMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekAfterMarketSpinsAllDay", function));

                    //computer
                    this.DayTimeSpins = CMM.Mediabase.ComputeSpins6a7p(TestDateStationSpinsDP1, TestDateStationSpinsDP2, TestDateStationSpinsDP3, TestDateStationSpinsDP4, TestDateStationSpinsDP5);
                    this.StationSpins6amMid = CMM.Mediabase.ComputeSpins6aMid(TestDateStationSpinsDP1, TestDateStationSpinsDP2, TestDateStationSpinsDP3, TestDateStationSpinsDP4, TestDateStationSpinsDP5);
                    this.StationSpinsAllDay = CMM.Mediabase.ComputeSpinsAll(TestDateStationSpinsDP1, TestDateStationSpinsDP2, TestDateStationSpinsDP3, TestDateStationSpinsDP4, TestDateStationSpinsDP5);

                    //DION_DELETE       this.WeekAfterStationSpins6amMid = CMM.Mediabase.ComputeSpins6aMid(WeekAfterStationSpinsDP1, WeekAfterStationSpinsDP2, WeekAfterStationSpinsDP3, WeekAfterStationSpinsDP4, WeekAfterStationSpinsDP5);
                    //DION_DELETE        this.WeekAfterStationSpinsAllDay = CMM.Mediabase.ComputeSpinsAll(WeekAfterStationSpinsDP1, WeekAfterStationSpinsDP2, WeekAfterStationSpinsDP3, WeekAfterStationSpinsDP4, WeekAfterStationSpinsDP5);


                    //spins to date DION_DELETE
                    // this.StationSpinsToDateDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpinsToDateDP1", function));
                    //  this.StationSpinsToDateDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpinsToDateDP2", function));
                    //this.StationSpinsToDateDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpinsToDateDP3", function));
                    //this.StationSpinsToDateDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpinsToDateDP4", function));
                    //this.StationSpinsToDateDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpinsToDateDP5", function));

                    //this.MarketSpinsToDateDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP1", function));
                    //this.MarketSpinsToDateDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP2", function));
                    //this.MarketSpinsToDateDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP3", function));
                    //this.MarketSpinsToDateDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP4", function));
                    //this.MarketSpinsToDateDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDateDP5", function));

                    //   this.SpinsToDateLastDate = DatabaseConnect.DataRowField(row, "SpinsToDateLastDate", function);
                    this.DuplicateMediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DuplicateMediabaseSongID", function));
                    this.GRC = DatabaseConnect.DataRowField(row, "GRC", function);
                    this.StationCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationCount", function));
                    this.NumProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumProjects", function));
                    this.FirstMonitoredDate = DatabaseConnect.DataRowField(row, "FirstMonitoredDate", function);
                    this.SongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryID", function));
                    this.TAAScore = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TAAScore", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Test.TestSongs.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static Test.TestSongs[] GetTestSongs(int projectID)
            {
                Test.TestSongs[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "test-song-list");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, "Test.TestSongs.GetTestSongs");
                    theList = new Test.TestSongs[dt.Rows.Count];

                    counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Test.TestSongs();
                        theList[counter].LoadRecord(row, "Test.TestSongs.GetSongs");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("TestSongs.GetTestSongs", Functions.WebsiteRootLocation());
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
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(TestSongs.MasterTableID, fieldName, this.TestSongID, fieldValue, trackChanges);
            }
     
          
            public static void SongCategoryReset(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "Test.TestSongs.SongCategoryReset";
                try
                {

                    data.StoredProcedure = "TestSong_Process";
                    data.AddParam("@Type", "testsong-song-category-reset");
                    data.AddParam("@ProjectID", projectID);
                    data.Execute(true);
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
            }
            public static void SongCategoryCreateSummary(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "Test.TestSongs.SongCategoryCreateSummary";
                try
                {

                    data.StoredProcedure = "TestSong_Process";
                    data.AddParam("@Type", "testsong-song-category-summary");
                    data.AddParam("@ProjectID", projectID);
                    data.Execute(true);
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
            }
     
            /*************************************************************************/
            public static void UpdateSpinsWeekAfter(int testSongID, CMM.MediabaseWebService.GetHistoricalSpinsByStation spinHistory)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "TestSong_Process";
                    data.AddParam("@Type", "testsong-update-spins-weekafter-v2");
                    data.AddParam("@TestSongID", testSongID);
                    data.AddParam("@StationSpins", spinHistory.TotalSpinsToDate);
                    data.AddParam("@MarketSpins", spinHistory.MarketSpinsToDate);
                    data.AddParam("@DateRange", spinHistory.DateRange);
                    data.AddParam("@StationSpinsDP1", spinHistory.DP1);
                    data.AddParam("@StationSpinsDP2", spinHistory.DP2);
                    data.AddParam("@StationSpinsDP3", spinHistory.DP3);
                    data.AddParam("@StationSpinsDP4", spinHistory.DP4);
                    data.AddParam("@StationSpinsDP5", spinHistory.DP5);
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("UpdateSpinsWeekAfter", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

            }
            /*************************************************************************/

            

            /*************************************************************************/
            public static TestSongs[] SetSongCategory(TestSongs[] testSongList)
            {
                CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();

                for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                {
                    Test.TestSongs testSong = testSongList[testSongCounter];
                    
                    for (int songCategoryCounter = 0; songCategoryCounter < songCategoryList.Length; songCategoryCounter++)
                    {
                        CMM.SongCategory songCategory = songCategoryList[songCategoryCounter];
                        if (songCategory.SongCategoryID == testSong.SongCategoryID)
                        {
                            testSong.SongCategoryName = songCategory.SongCategoryName;
                        }

                    }
                }

                return testSongList;
            }
            public static string GetSongCategory(TestSongs[] testSongList, int mediabaseSongID)
            {
                for (int songCounter = 0; songCounter < testSongList.Length; songCounter++)
                {
                    TestSongs testSong = testSongList[songCounter];
                    if (testSong.MediabaseSongID == mediabaseSongID)
                    {
                        return testSong.SongCategoryName;
                    }
                }

                return "";
            }

            public static TestSongs[] SortByTotalPOP(TestData testData)
            {
                TestSongs[] testSongs = testData.testSongs;

                Test.TestScores[] sortTestScores = testData.testScores;

                //filter out only the breakout ID = total
                sortTestScores = Array.FindAll(sortTestScores, x => x.BreakoutID == 1);

                
                Array.Sort(sortTestScores, delegate (Test.TestScores x, Test.TestScores y) { return x.POP.CompareTo(y.POP); });
                Array.Reverse(sortTestScores);

                int rankValue = 0;
                for (int counter = 0; counter < sortTestScores.Length; counter++)
                {
                    Test.TestScores testScore = sortTestScores[counter];
                    int testSongID = testScore.TestSongID;

                    for (int testSongCounter = 0; testSongCounter < testSongs.Length; testSongCounter++)
                    {

                        Test.TestSongs testSong = testSongs[testSongCounter];

                        if (testSong.TestSongID == testSongID)
                        {
                            rankValue++;
                            testSong.TotalPOPRank = rankValue;
                        }
                    }
                }


                Array.Sort(testSongs, delegate (Test.TestSongs x, Test.TestSongs y) { return x.TotalPOPRank.CompareTo(y.TotalPOPRank); });

                return testSongs;



            }
            /*************************************************************************/


            /*************************************************************************/
            /*  Get TAA Score */
            /*************************************************************************/
            public void GetTAASCore()
            {
                this.TAAScore = CMM.TAAScore.GetTAASCoreByTestSongID(this.TestSongID);
                
            }           
            public double WriteTAAScore()
            {
                double writeScore = 0;
                writeScore = CMM.TAAScore.WriteTAAScoreByTestSongID(this.TestSongID, this.TAAScore);
                return writeScore;

            }
            public static TestSongs[] GetTAAScore(TestSongs[] testSongList)
            {
                int stationID = 0;
                string testDate = "";

                for (int counter = 0; counter < testSongList.Length; counter++)
                {
                    TestSongs testSong = testSongList[counter];

                    if (stationID == 0)
                    {
                        CMM.Project project = new Project(testSong.ProjectID);
                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                        stationID = salesOrder.StationID;
                        testDate = project.TestDate;
                    }
                    testSong.TAAScore = CMM.TAAScore.GetScore(stationID, testSong.MediabaseSongID, testDate);

                }

                return testSongList;
            }
        }

        public class MostRecentSongScore
        {
            public string TestDate = "";
            public int ProjectID = 0;
            public int MediabaseSongID = 0;
            public TestScores Scores = new TestScores();

            public MostRecentSongScore()
            {

            }

            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.TestDate = DatabaseConnect.DataRowField(row, "TestDate", function);

                    this.Scores.LoadRecord(row, function); 
                
                }
                catch (Exception ex)
                {
                    Log log = new Log("EraType.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static MostRecentSongScore[] GetMostRecentSongScores(int stationID, int projectTypeID, int breakoutID = 1)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MostRecentSongScore";
                MostRecentSongScore[] mostRecentSongScoreList = new MostRecentSongScore[0];

                try
                {
                    data.StoredProcedure = "ProjectTest_Process";
                    data.AddParam("@Type", "get-most-recent-song-scores");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.AddParam("@BreakoutID", breakoutID);
                    dt = data.GetData(true, localFunction);
                    mostRecentSongScoreList = new MostRecentSongScore[dt.Rows.Count];

                    int rowCounter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        mostRecentSongScoreList[rowCounter] = new MostRecentSongScore();
                        mostRecentSongScoreList[rowCounter].LoadRecord(row, localFunction);
                        rowCounter++;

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

                return mostRecentSongScoreList;

            }
            public static MostRecentSongScore Find(MostRecentSongScore[] scoreList, int mediabaseSongID)
            {
                for (int counter=  0; counter < scoreList.Length; counter++)
                {
                    MostRecentSongScore mostRecentSongScore = scoreList[counter];
                    if ((mostRecentSongScore.MediabaseSongID == mediabaseSongID) && (mediabaseSongID > 0))
                    {
                        return mostRecentSongScore;
                    }
                }

                MostRecentSongScore noScore = new MostRecentSongScore();
                return noScore;

            }
        }
        public static int CoreBreakoutID(string stationCalls, Breakout[] breakoutList)
        {
            string stationCoreBreakoutName = stationCalls + " Core";

            for (int breakoutCounter = 0; breakoutCounter < breakoutList.Length; breakoutCounter++)
            {
                Breakout breakout = breakoutList[breakoutCounter];

                if (Functions.LowerCase(breakout.BreakoutName) == Functions.LowerCase(stationCoreBreakoutName))
                {
                    return breakout.BreakoutID;
                }
            }
            return 0;
        }
        public static Project GetLastCalloutProject(int stationID, int projectTypeID = Globals.CALLOUT)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project project = new Project();
            
            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "most-recent-test-by-station");
            data.AddParam("@StationID", stationID);
            data.AddParam("@ProjectTypeID", projectTypeID);
            dt = data.GetData(true, "ActiveClientsCallout.Load");
          
            foreach (DataRow row in dt.Rows)
            {
                project = new Project();
                project.LoadRecord(row);
            }

            return project;

        }
        public static Project GetLastCalloutProject(int stationID, string testDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project project = new Project();

            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "most-recent-test-by-station-since-date");
            data.AddParam("@StationID", stationID);
            data.AddParam("@TestDate", testDate);
            dt = data.GetData(true, "ActiveClientsCallout.Load");

            foreach (DataRow row in dt.Rows)
            {
                project = new Project();
                project.LoadRecord(row);
            }

            return project;

        }
        public static Project GetLastOMTProject(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project project = new Project();

            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "most-recent-omt-test-by-station");
            data.AddParam("@StationID", stationID);
            dt = data.GetData(true, "CMM.Test.GetLastOMTProject");

            foreach (DataRow row in dt.Rows)
            {
                project = new Project();
                project.LoadRecord(row);
            }

            return project;

        }
        public static Project[] GetLastTestByProjectTypeSinceDate(int stationID, int projectTypeID, string sinceDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = new Project[0];
            string localFunction = "CMM.Test.GetLastTestByProjectTypeSinceDate()";

            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "all-test-by-station-since-date");
            data.AddParam("@ProjectTypeID", projectTypeID);
            data.AddParam("@StationID", stationID);
            data.AddParam("@TestDate", sinceDate);
            dt = data.GetData(true, localFunction);
            projectList = new Project[dt.Rows.Count];
            int counter = 0;
            foreach (DataRow row in dt.Rows)
            {
                projectList[counter] = new Project();
                projectList[counter].LoadRecord(row, localFunction);
                counter++;
            }            

            return projectList;

        }
        public static DropDownData[] TestDateDropDownList(int stationID)
        {
                   
            DropDownData[] dropDownList = new DropDownData[10];

            string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());

            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
                
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = mondaysDate;
                dropDownList[counter].DropDownDescription = mondaysDate;
            mondaysDate = Functions.DateAdd(mondaysDate, "d", -7);

            }

            return dropDownList;

        }



        public class CleanUp
        {

            public static void Process()
            {

                //this will attempt to clean up any Test Data Records that might be rogue
                int[] projectIDList = GetListOfProjectsThatDontExist();

                for (int counter = 0; counter < projectIDList.Length; counter ++)
                {
                    int projectID = projectIDList[counter];
                    CMM.Project.ResetTestInformation(projectID);
                }


                //now get a list of projects that have been removed
                CMM.Project[] projectList = GetListOfProjectsThatHaveBeenRemoved();
                for (int counter = 0; counter < projectList.Length; counter++)
                {
                    Console.WriteLine(counter + " of " + projectList.Length);
                    CMM.Project project = projectList[counter];
                    CMM.Project.ResetTestInformation(project.ProjectID);

                }

                //here

            }


            public static int[] GetListOfProjectsThatDontExist()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "CMM.Test.GetListOfProjectsThatDontExist()";

                data.StoredProcedure = "ProjectTest_Process";
                data.AddParam("@Type", "clean-up-list-of-test-projects-with-no-project");
                dt = data.GetData(true, localFunction);
                int[] projectIDList = new int[dt.Rows.Count];
                int counter = 0;
                foreach (DataRow row in dt.Rows)
                {
                    projectIDList[counter] = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    counter++;
                }

                return projectIDList;

            }

            public static Project[] GetListOfProjectsThatHaveBeenRemoved()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "CMM.Test.GetListOfProjectsThatDontExist()";

                data.StoredProcedure = "ProjectTest_Process";
                data.AddParam("@Type", "clean-up-list-of-test-projects-that-have-been-removed");
                dt = data.GetData(true, localFunction);
                Project[] projectList = new Project[dt.Rows.Count];
                int counter = 0;
                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row);

                    counter++;
                }

                return projectList;

            }

        }
        /***********************************************************************/

    }

}
