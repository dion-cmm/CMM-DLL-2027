using System;
using System.Data;
using System.Text.Json;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using Amazon.S3;
using Amazon.S3.Transfer;
using static CMM.Dion;

namespace CMM
{

    public class Quintile
    {

        //**************************************************************************************//
        public int ScoreValue = 0;
        public int QuintileValue = 5;
        public bool Tagged = false;
        public int Value = -1;
        //**************************************************************************************//

        public Quintile() { }

      
        public static Quintile[] SetQuintileValue(Quintile[] quintileList)
        {
            //filter out records that have a score
            quintileList = Array.FindAll(quintileList, x => x.QuintileValue >= 0);

            //now sort by score, and the reverse it so highest is first
            Array.Sort(quintileList, delegate (Quintile x, Quintile y) { return x.ScoreValue.CompareTo(y.ScoreValue); });
            Array.Reverse(quintileList);

            int numRecords = quintileList.Length;
            double recordsPerQuintile = numRecords / 5;

            int recordsTagged = 0;
            for (int quintileCounter = 1; quintileCounter <= 5; quintileCounter++)
            {
                double quintileMaxRange = recordsPerQuintile * quintileCounter;
                //get the rounded number
                int numRecordsPerQuintile = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(quintileMaxRange));


                //loop through the score cp0ounter
                for (int counter = 0; counter < quintileList.Length; counter++)
                {
                    Quintile scoreValue = quintileList[counter];

                    if ((scoreValue.ScoreValue > 0) && (!scoreValue.Tagged))
                    {
                        recordsTagged++;
                        scoreValue.QuintileValue = quintileCounter;
                        scoreValue.Tagged = true;

                        if ((recordsTagged % numRecordsPerQuintile) == 0)
                        {
                            int findValue = scoreValue.QuintileValue;
                            for (int counter2 = counter; counter2 < quintileList.Length; counter2++)
                            {
                                Quintile scoreValue2 = quintileList[counter2];
                                if ((scoreValue2.ScoreValue > 0) && ((!scoreValue.Tagged)))
                                {
                                    if (scoreValue2.ScoreValue == findValue)
                                    {
                                        recordsTagged++;
                                        scoreValue2.QuintileValue = quintileCounter;
                                    }
                                }
                            }
                            break;
                        }
                    }
                }
            }


            return quintileList;
        }
        public static Quintile FindScore(Quintile[] quintileList, int findValue)
        {
            Quintile quintile = new Quintile();

            for (int counter = 0; counter < quintileList.Length; counter++)
            {
                Quintile findQuintile = quintileList[counter];
                if (findQuintile.ScoreValue == findValue)
                {
                    return findQuintile;
                }
            }

            return quintile;
        }

        //**************************************************************************************//
        public static Quintile[] SetQuintiles(Quintile[] quintileList, double numRecordsInQuintile = 0)
        {
            //let's figure out how many records per quintile
            if (numRecordsInQuintile == 0)
            {
                numRecordsInQuintile = quintileList.Length / 5;
            }

            //sort the list, and the reverse it so the highest is first
            Array.Sort(quintileList, delegate (Quintile x, Quintile y) { return x.Value.CompareTo(y.Value); });
            Array.Reverse(quintileList);

            int currentCounter = 0;
            for (int quintileCounter = 1; quintileCounter <= 5; quintileCounter++)
            {
                //this will find the max range for that quintile (ex.  143 records total first qunitiel is 28.6 = 29, 2nd is 57.2 so 57
                int maxRange = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(numRecordsInQuintile * quintileCounter));

                //now loop through the records 
                for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
                {
                    Quintile quintile = quintileList[recordCounter];

                    //if it doesn'thave a quintile yet, then set the value
                    if (quintile.QuintileValue == 0)
                    {
                        currentCounter++;
                        quintile.QuintileValue = quintileCounter;

                        //if the current counter has hit the max, then we need to find all the other records
                        //that have the same value as the last one in the quintile
                        if (currentCounter == maxRange)
                        {
                            //from the start of the current record, loop through the other records
                            for (int subRecordCounter = (recordCounter + 1); subRecordCounter < quintileList.Length; subRecordCounter++)
                            {
                                Quintile subQuintileRecord = quintileList[subRecordCounter];

                                //double check that the the current record doesn't have a quintile, and that the sub record = the current record
                                if ((subQuintileRecord.QuintileValue == 0) && (subQuintileRecord.Value == quintile.Value))
                                {
                                    subQuintileRecord.QuintileValue = quintileCounter;
                                }
                            }
                            break;
                        }
                    }
                }
            }

            //for all the ones that don't have anything, then make it the last quuintile
            for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
            {
                Quintile qunitle = quintileList[recordCounter];
                if (qunitle.QuintileValue == 0)
                {
                    qunitle.QuintileValue = 5;
                }
            }

            //return the result
            return quintileList;
        }
        public static Quintile[] SetQuintiles(Quintile[] quintileList, QuintileSetup quintileSetup)
        {

            //sort the list, and the reverse it so the highest is first
            Array.Sort(quintileList, delegate (Quintile x, Quintile y) { return x.Value.CompareTo(y.Value); });
            Array.Reverse(quintileList);

            //now loop through the records 
            for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
            {
                Quintile quintile = quintileList[recordCounter];

                if (quintile.Value >= quintileSetup.Quintile1LowRange)
                {
                    quintile.QuintileValue = 1;
                }
                else
                {
                    if ((quintile.Value >= quintileSetup.Quintile2LowRange) && (quintile.Value <= quintileSetup.Quintile2HighRange))
                    {
                        quintile.QuintileValue = 2;
                    }
                    else
                    {
                        if ((quintile.Value >= quintileSetup.Quintile3LowRange) && (quintile.Value <= quintileSetup.Quintile3HighRange))
                        {
                            quintile.QuintileValue = 3;
                        }
                        else
                        {
                            if ((quintile.Value >= quintileSetup.Quintile4LowRange) && (quintile.Value <= quintileSetup.Quintile4HighRange))
                            {
                                quintile.QuintileValue = 4;
                            }
                            else
                            {
                                quintile.QuintileValue = 5;
                            }
                        }
                    }
                }

            }

            //return the result


            return quintileList;
        }
        //**************************************************************************************//

        //**************************************************************************************//
        public static Quintile[] SetQuintileSpokeBaseline(Quintile[] quintileList)
        {
            //
            QuintileSetup quintileSetup = new QuintileSetup();
            int numTotalRecords = quintileList.Length;
            int numHalfRecords = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(numTotalRecords / 2));
            int highestValue = 0;
            int lowestValue = 0;

            //sort the list, and the reverse it so the highest is first
            Array.Sort(quintileList, delegate (Quintile x, Quintile y) { return x.Value.CompareTo(y.Value); });
            Array.Reverse(quintileList);

            //now loop through the records 
            int recordNumber = 0;
            for (int counter = 0; counter < quintileList.Length; counter++)
            {
                Quintile quintile = quintileList[counter];
                recordNumber++;

                if (quintile.Value > highestValue)
                {
                    highestValue = quintile.Value;
                }

                lowestValue = quintile.Value;

                //if we got to the bottom, then let's kick out
                if (recordNumber == numHalfRecords)
                {
                    break;
                }


            }

            //figure out the ranges for the top tier
            //tag the difference between the highest value and lowest value and find the middle of the range (divide by 2)
            //then subtract that from highestValue
            int topTierSplitValue = highestValue - CMM.Functions.cmm_cint(CMM.Functions.cmm_round(Functions.cmm_divide((highestValue - lowestValue), 2)));

            //set the lowest value for the Quintiel 1
            quintileSetup.Quintile1LowRange = topTierSplitValue;
            quintileSetup.Quintile2HighRange = topTierSplitValue - 1; //subtractr one
            quintileSetup.Quintile2LowRange = lowestValue;
            quintileSetup.Quintile3HighRange = lowestValue - 1;//subtractr one

            //find out how many songs are in the top two quintiles
            int numRecordsTopSection = 0;
            for (int counter = 0; counter < quintileList.Length; counter++)
            {
                Quintile quintile = quintileList[counter];
                if (quintile.Value >= lowestValue)
                {
                    numRecordsTopSection++;
                }
            }

            int remainingRecords = numTotalRecords - numRecordsTopSection;

            double recordsPerQuintileBottomHalf = Functions.cmm_divide(remainingRecords, 3);


            //let's find Quiutnel 3
            int numRecordsInEachQuintile = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(recordsPerQuintileBottomHalf));
            //let's find the the quintile 3 low range
            recordNumber = 0;
            bool foundFirstValue = false;
            for (int counter = 0; counter < quintileList.Length; counter++)
            {
                Quintile quintile = quintileList[counter];
                if (quintile.Value <= quintileSetup.Quintile3HighRange)
                {
                    foundFirstValue = true;
                }

                if (foundFirstValue)
                {
                    recordNumber++;
                }

                if (recordNumber == numRecordsInEachQuintile)
                {
                    quintileSetup.Quintile3LowRange = quintile.Value;
                    quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                    break;
                }
            }

            //let's find Quiutnel 4

            numRecordsInEachQuintile = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(recordsPerQuintileBottomHalf * 2));
            //let's find the the quintile 4 low range
            recordNumber = 0;
            foundFirstValue = false;
            for (int counter = 0; counter < quintileList.Length; counter++)
            {
                Quintile quintile = quintileList[counter];
                if (quintile.Value <= quintileSetup.Quintile3HighRange)
                {
                    foundFirstValue = true;
                }

                if (foundFirstValue)
                {
                    recordNumber++;
                }

                if (recordNumber == numRecordsInEachQuintile)
                {
                    quintileSetup.Quintile4LowRange = quintile.Value;
                    quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                    break;
                }
            }


            quintileList = SetQuintiles(quintileList, quintileSetup);

            //return the result
            return quintileList;
        }
        //**************************************************************************************//

        //**************************************************************************************//
        public static Quintile[] SetQuintilesByCount(Quintile[] quintileList, CMM.Quintile.QuintileSetup quintileSetup)
        {
            //sort the list, and the reverse it so the highest is first
            Array.Sort(quintileList, delegate (Quintile x, Quintile y) { return x.Value.CompareTo(y.Value); });
            Array.Reverse(quintileList);

            int currentCounter = 0;
            int maxRange = 0;
            //only need to the first 4, because all the rest will be 5
            for (int quintileCounter = 1; quintileCounter <= 4; quintileCounter++)
            {
                switch (quintileCounter)
                {
                    case 1:
                        maxRange = quintileSetup.Quintile1LowRange;
                        break;
                    case 2:
                        maxRange = quintileSetup.Quintile1LowRange + quintileSetup.Quintile2LowRange;
                        break;
                    case 3:
                        maxRange = quintileSetup.Quintile1LowRange + quintileSetup.Quintile2LowRange + quintileSetup.Quintile3LowRange;
                        break;
                    case 4:
                        maxRange = quintileSetup.Quintile1LowRange + quintileSetup.Quintile2LowRange + quintileSetup.Quintile3LowRange + quintileSetup.Quintile4LowRange;
                        break;
                }

                //now loop through the records 
                for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
                {
                    Quintile quintile = quintileList[recordCounter];

                    //if it doesn'thave a quintile yet, then set the value
                    if (quintile.QuintileValue == 0)
                    {
                        currentCounter = recordCounter + 1;

                        quintile.QuintileValue = quintileCounter;

                        //if the current counter has hit the max, then we need to find all the other records
                        //that have the same value as the last one in the quintile
                        if (currentCounter == maxRange)
                        {
                            //from the start of the current record, loop through the other records
                            for (int subRecordCounter = (recordCounter + 1); subRecordCounter < quintileList.Length; subRecordCounter++)
                            {
                                Quintile subQuintileRecord = quintileList[subRecordCounter];

                                //double check that the the current record doesn't have a quintile, and that the sub record = the current record
                                if ((subQuintileRecord.QuintileValue == 0) && (subQuintileRecord.Value == quintile.Value))
                                {
                                    subQuintileRecord.QuintileValue = quintileCounter;
                                }
                            }
                            break;
                        }
                    }
                }
            }

            //for all the ones that don't have anything, then make it the last quuintile
            for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
            {
                Quintile qunitle = quintileList[recordCounter];
                if (qunitle.QuintileValue == 0)
                {
                    qunitle.QuintileValue = 5;
                }
            }

            //return the result
            return quintileList;
        }
        public static Quintile[] SetQuintilesByValue(Quintile[] quintileList, CMM.Quintile.QuintileSetup quintileSetup)
        {

            //now loop through the records 
            for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
            {
                Quintile quintileRecord = quintileList[recordCounter];

                if (quintileRecord.Value >= quintileSetup.Quintile1LowRange)
                {
                    quintileRecord.QuintileValue = 1;
                }
                else
                {
                    if ((quintileRecord.Value <= quintileSetup.Quintile2HighRange) && (quintileRecord.Value >= quintileSetup.Quintile2LowRange))
                    {
                        quintileRecord.QuintileValue = 2;
                    }
                    else
                    {
                        if ((quintileRecord.Value <= quintileSetup.Quintile3HighRange) && (quintileRecord.Value >= quintileSetup.Quintile3LowRange))
                        {
                            quintileRecord.QuintileValue = 3;
                        }
                        else
                        {
                            if ((quintileRecord.Value <= quintileSetup.Quintile4HighRange) && (quintileRecord.Value >= quintileSetup.Quintile4LowRange))
                            {
                                quintileRecord.QuintileValue = 4;
                            }
                        }
                    }
                }
            }


            //for all the ones that don't have anything, then make it the last quuintile
            for (int recordCounter = 0; recordCounter < quintileList.Length; recordCounter++)
            {
                Quintile qunitle = quintileList[recordCounter];
                if (qunitle.QuintileValue == 0)
                {
                    qunitle.QuintileValue = 5;
                }
            }

            //return the result
            return quintileList;
        }
        //**************************************************************************************//


        //**************************************************************************************//
        public static NPG.Song[] SetQuintileByYear(NPG.Song[] npgSongList, CMM.Quintile.QuintileSetup quintileSetup)
        {
            //loop through all the songs and setup the years
            for (int counter = 0; counter < npgSongList.Length; counter++)
            {
                NPG.Song npgSong = npgSongList[counter];
                int yearQuintile = 0;

                //conver to integer
                npgSong.Year = CMM.Functions.cmm_cint(npgSong.SongInformation.SongYear);

                //quintile 1
                if ((npgSong.Year >= quintileSetup.Quintile1LowRange) && (npgSong.Year <= quintileSetup.Quintile1HighRange))
                {
                    yearQuintile = 1;
                    npgSong.YearStyleName = CMM.Quintile.SetQuintileStyleName(yearQuintile,false);
                }

                //quintile 2
                if ((npgSong.Year >= quintileSetup.Quintile2LowRange) && (npgSong.Year <= quintileSetup.Quintile2HighRange))
                {
                    yearQuintile = 2;
                    npgSong.YearStyleName = CMM.Quintile.SetQuintileStyleName(yearQuintile,false);
                }

                //quintile 3
                if ((npgSong.Year >= quintileSetup.Quintile3LowRange) && (npgSong.Year <= quintileSetup.Quintile3HighRange))
                {
                    yearQuintile = 3;
                    npgSong.YearStyleName = CMM.Quintile.SetQuintileStyleName(yearQuintile, false);
                }

                //quintile 4
                if ((npgSong.Year >= quintileSetup.Quintile4LowRange) && (npgSong.Year <= quintileSetup.Quintile4HighRange))
                {
                    yearQuintile = 4;
                    npgSong.YearStyleName = CMM.Quintile.SetQuintileStyleName(yearQuintile, false);
                }

                //quintile 5
                if ((npgSong.Year >= quintileSetup.Quintile5LowRange) && (npgSong.Year <= quintileSetup.Quintile5HighRange))
                {
                    yearQuintile = 5;
                    npgSong.YearStyleName = CMM.Quintile.SetQuintileStyleName(yearQuintile, false);
                }
            }
            return npgSongList;
        }
        //**************************************************************************************//

       

        //**************************************************************************************//
        public static string QuintileStyleHTML(int quintileValue)
        {
            switch (quintileValue)
            {
                case 1:
                    return "quintile-green";
                case 2:
                    return "quintile-blue";
                case 3:
                    return "quintile-yellow";
                case 4:
                    return "quintile-orange";
                case 5:
                    return "quintile-red";
                default:
                    return "";

            }
        }
        public static string QuintileStyleExcel(int quintileValue)
        {
            switch (quintileValue)
            {
                case 1: //Green
                    return "QUINTILE1";
                case 2: //Blue
                    return "QUINTILE2";
                case 3: //Yellow
                    return "QUINTILE3";
                case 4: //ORANGE
                    return "QUINTILE4";
                case 5: //RED
                    return "QUINTILE5";
            }

            return "";

        }
        public static Project[] ListOfProjectsWithNoQuintiles()
        {
            string localFunction = "QuintileSetupType.ListOfProjectsWithNoQuintiles()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Quintile_Process";
                data.AddParam("@Type", "quintile-list-of-projects-with-no-quintile");
                dt = data.GetData(true, "localFunction");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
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
        public static Project[] ListOfProjectsWithNoQuintilesByFormat()
        {
            string localFunction = "QuintileSetupType.ListOfProjectsWithNoQuintilesByFormat()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Quintile_Process";
                data.AddParam("@Type", "quintile-list-of-projects-with-no-quintile");
                dt = data.GetData(true, "localFunction");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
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
        public static Station[] ListOfStationsWithNoYearQuintileSetup()
        {
            string localFunction = "QuintileSetupType.ListOfStationsWithNoYearQuintileSetup()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Quintile_Process";
                data.AddParam("@Type", "quintile-list-of-stations-with-no-year-quintile");
                dt = data.GetData(true, "localFunction");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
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
        public static void QuintileSetupAlert()
        {
            Project[] projectList = ListOfProjectsWithNoQuintiles();
            Station[] stationList = ListOfStationsWithNoYearQuintileSetup();

            if ((projectList.Length > 0) || (stationList.Length > 0))
            {
                Email email = new Email(CMM.Email.INTRANET, 151);
                email.EmailRequestID = 159; 
                email.Message = Functions.cmm_replace(email.Message, "[NUM_PROJECTS]", projectList.Length);
                email.Message = Functions.cmm_replace(email.Message, "[NUM_STATIONS]", stationList.Length);
                email.Send();
            }
        }
        //**************************************************************************************//


        //**************************************************************************************//
        public static string SetGRCStyleName(string grc)
        {
            switch (grc)
            {
                case "G": //
                    return "QUINTILE1";
                case "R": //Blue
                    return "QUINTILE2";
                case "C": //Yellow
                    return "QUINTILE3";
                default:
                    return "QUINTILE5";
            }

        }
        //**************************************************************************************//

        //**************************************************************************************//
        public static string SetQuintileStyleName(int quintileValue, bool doQuintile0 = false)
        {
            switch (quintileValue)
            {
                case 1: //Green
                    return "QUINTILE1";
                case 2: //Blue
                    return "QUINTILE2";
                case 3: //Yellow
                    return "QUINTILE3";
                case 4: //ORANGE
                    return "QUINTILE4";
                case 5: //RED
                    return "QUINTILE5";
                case 0: //none
                    if (doQuintile0)
                    {
                        return "QUINTILE0";
                    }
                    break;
            }

            return "";

        }
        public static string SetQuintileStyleNameSpokeCluster(int quintileValue, bool doQuintile0 = false)
        {
            switch (quintileValue)
            {
                case 1: //red
                    return "QUINTILE5";
                case 2: //yellow
                    return "QUINTILE3";
                case 3: //Green
                    return "QUINTILE1";
                default: //none
                    if (doQuintile0)
                    {
                        return "QUINTILE0";
                    }
                    break;
            }

            return "";

        }
        //**************************************************************************************//

        //**************************************************************************************//
        public class QuintileSetup
        {
            /*************************************************************************/
            public const int MasterTableID = 345;
            /*************************************************************************/

            /*************************************************************************/
            public int QuintileSetupID = 0;
            public string QuintileSetupName = "";
            public string QuintileSetupDescription = "";
            public int PersonnelID = 0;
            public int QuintileSetupTypeID = 0;

            public bool AllowEdit = false;

            public int Quintile1HighRange = 0;
            public int Quintile1LowRange = 0;
            public int Quintile1Percentage = 0;
            public int Quintile1RecordCount = 0;

            public int Quintile2HighRange = 0;
            public int Quintile2LowRange = 0;
            public int Quintile2Percentage = 0;
            public int Quintile2RecordCount = 0;

            public int Quintile3HighRange = 0;
            public int Quintile3LowRange = 0;
            public int Quintile3Percentage = 0;
            public int Quintile3RecordCount = 0;

            public int Quintile4HighRange = 0;
            public int Quintile4LowRange = 0;
            public int Quintile4Percentage = 0;
            public int Quintile4RecordCount = 0;

            public int Quintile5HighRange = 0;
            public int Quintile5LowRange = 0;
            public int Quintile5Percentage = 0;
            public int Quintile5RecordCount = 0;

            public bool DoNotColorZeroValue = false;

            //dion_delete public string Quintile1Color = "";
            //dion_delete public string Quintile2Color = "";
            //dion_delete public string Quintile3Color = "";
            //dion_delete public string Quintile4Color = "";
            //dion_delete public string Quintile5Color = "";
            public string Quintile1Value = "";
            public string Quintile2Value = "";
            public string Quintile3Value = "";
            public string Quintile4Value = "";
            public string Quintile5Value = "";

            public int FormatID = 0;
            public bool CRGCurrent = false;
            public bool CRGRecurrent = false;
            public bool CRGGold = false;

            public string DateAdded = "";
            public string AddedBy = "";

            //for rendering 1.20.26
            public CMM.FieldDataRendering FieldDataRendering = null;

            /*************************************************************************/

            /*************************************************************************/
            public QuintileSetup() { }
            public QuintileSetup(int quintileSetupID)
            {
                string localFunction = "QuintileSetup()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-information");
                    data.AddParam("@QuintileSetupID", quintileSetupID);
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
                    log.AddNote("QuintileSetupID", quintileSetupID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "QuintileSetup.LoadRecord";

                try
                {
                    this.QuintileSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupID", function));
                    this.QuintileSetupName = DatabaseConnect.DataRowField(row, "QuintileSetupName", function);
                    this.QuintileSetupDescription = DatabaseConnect.DataRowField(row, "QuintileSetupDescription", function);
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.AllowEdit = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowEdit", function));
                    this.QuintileSetupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupTypeID", function));
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));

                    this.Quintile1HighRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile1HighRange", function));
                    this.Quintile1LowRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile1LowRange", function));
                    this.Quintile1Percentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile1Percentage", function));
                    this.Quintile1RecordCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile1RecordCount", function));

                    this.Quintile2HighRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile2HighRange", function));
                    this.Quintile2LowRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile2LowRange", function));
                    this.Quintile2Percentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile2Percentage", function));
                    this.Quintile2RecordCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile2RecordCount", function));


                    this.Quintile3HighRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile3HighRange", function));
                    this.Quintile3LowRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile3LowRange", function));
                    this.Quintile3Percentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile3Percentage", function));
                    this.Quintile3RecordCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile3RecordCount", function));


                    this.Quintile4HighRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile4HighRange", function));
                    this.Quintile4LowRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile4LowRange", function));
                    this.Quintile4Percentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile4Percentage", function));
                    this.Quintile4RecordCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile4RecordCount", function));

                    this.Quintile5HighRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile5HighRange", function));
                    this.Quintile5LowRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile5LowRange", function));
                    this.Quintile5Percentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile5Percentage", function));
                    this.Quintile5RecordCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Quintile5RecordCount", function));


                    //dion_delete this.Quintile1Color = DatabaseConnect.DataRowField(row, "Quintile1Color", function);
                    //dion_delete this.Quintile2Color = DatabaseConnect.DataRowField(row, "Quintile2Color", function);
                    //dion_delete this.Quintile3Color = DatabaseConnect.DataRowField(row, "Quintile3Color", function);
                    //dion_delete //dion_delete  this.Quintile4Color = DatabaseConnect.DataRowField(row, "Quintile4Color", function);
                    //dion_delete  this.Quintile5Color = DatabaseConnect.DataRowField(row, "Quintile5Color", function);

                    this.Quintile1Value = DatabaseConnect.DataRowField(row, "Quintile1Value", function);
                    this.Quintile2Value = DatabaseConnect.DataRowField(row, "Quintile2Value", function);
                    this.Quintile3Value = DatabaseConnect.DataRowField(row, "Quintile3Value", function);
                    this.Quintile4Value = DatabaseConnect.DataRowField(row, "Quintile4Value", function);
                    this.Quintile5Value = DatabaseConnect.DataRowField(row, "Quintile5Value", function);

                    this.CRGCurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CRGCurrent", function));
                    this.CRGRecurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CRGRecurrent", function));
                    this.CRGGold = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CRGGold", function));

                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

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
            /* Data Update/Save/Remove
            /*************************************************************************/
            #region
            public string Add()
            {
                string localFunction = "QuintileSetup.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-add");
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.QuintileSetupID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }

                if (this.QuintileSetupID > 0)
                {
                    this.Update("QuintileSetupName", this.QuintileSetupName);
                    this.Update("QuintileSetupTypeID", this.QuintileSetupTypeID);
                    return CMM.JSON.jsonWrite(true, this.QuintileSetupID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Couldn't Add Quintile Setup");
                }
            }
            public void AddYearDefaultColoring()
            {
                Quintile.QuintileSetup yearDefaultColoring = new CMM.Quintile.QuintileSetup(18);

                string localFunction = "QuintileSetup.AddYearDefaultColoring()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-add");
                    this.QuintileSetupID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }

                this.Update("Quintile1LowRange", yearDefaultColoring.Quintile1LowRange);
                this.Update("Quintile2HighRange", yearDefaultColoring.Quintile2HighRange);
                this.Update("Quintile2LowRange", yearDefaultColoring.Quintile2LowRange);
                this.Update("Quintile3HighRange", yearDefaultColoring.Quintile3HighRange);
                this.Update("Quintile3LowRange", yearDefaultColoring.Quintile3LowRange);
                this.Update("Quintile4HighRange", yearDefaultColoring.Quintile4HighRange);
                this.Update("Quintile4LowRange", yearDefaultColoring.Quintile4LowRange);
                this.Update("Quintile5HighRange", yearDefaultColoring.Quintile5HighRange);

            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(QuintileSetup.MasterTableID, fieldName, this.QuintileSetupID, fieldValue, trackChanges);
            }
             public string Remove()
            {
                string localFunction = "QuintileSetup.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-remove");
                    data.AddParam("@QuintileSetupID", this.QuintileSetupID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }

                return CMM.JSON.jsonWrite(true, this.QuintileSetupID.ToString());

            }
            #endregion
            /*************************************************************************/

            //***************************************************************
            // Get The Rendered Data
            //***************************************************************
            #region
            public string RenderField(string fieldName)
            {
                //***************************************************************
                // If the FieldDataRendering class isn't loaded then load values
                //***************************************************************
                if (this.FieldDataRendering == null)
                {
                    this.FieldDataRendering = new FieldDataRendering();
                }

                //***************************************************************
                // let's get the field name, if it's numeric, then that's the ID
                //***************************************************************
                int fieldID = Functions.cmm_cint(fieldName);
                if (fieldID == 0)
                {
                    fieldID = AdminField.GetFieldID(CMM.Quintile.QuintileSetup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
                }

                //***************************************************************
                // Let's render the data
                //***************************************************************
                string renderValue = RenderField(fieldID);

                return renderValue;
            }
            public string RenderField(int fieldID, string fieldName = "")
            {
                //***************************************************************
                // If the FieldDataRendering class isn't loaded then load values
                //***************************************************************
                if (this.FieldDataRendering == null)
                {
                    this.FieldDataRendering = new FieldDataRendering();
                }

                //***************************************************************
                // Get the rendered value
                //***************************************************************
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.QuintileSetupID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************
            /*************************************************************************/
            public static QuintileSetup[] List()
            {
                string localFunction = "QuintileSetup.List()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetup[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-list");
                    dt = data.GetData(true, localFunction);
                    list = new QuintileSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetup();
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
            public static QuintileSetup[] YearList(int personnelID = 0)
            {
                string localFunction = "QuintileSetup.YearList()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetup[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-year-list");
                    dt = data.GetData(true, localFunction);
                    list = new QuintileSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetup();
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
            public static QuintileSetup[] OMTList(int personnelID = 0)
            {
                string localFunction = "QuintileSetup.OMTList()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetup[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-omt-list");
                    dt = data.GetData(true, localFunction);
                    list = new QuintileSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetup();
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

            public static Format[] AvailableFormatListByType(int quintileSetupTypeID)
            {
                string localFunction = "QuintileSetup.AvailableFormatListByType()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Format[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "format-list-by-type");
                    data.AddParam("@QuintileSetupTypeID", quintileSetupTypeID);
                    dt = data.GetData(true, localFunction);
                    list = new Format[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Format();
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
            /*************************************************************************/

            /*************************************************************************/
            public static QuintileSetup FormatYearQuintile(int formatID)
            {
                string localFunction = "QuintileSetup()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                QuintileSetup quintileSetup = new QuintileSetup();

                try
                {
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-year-by-format");
                    data.AddParam("@FormatID", formatID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        quintileSetup.LoadRecord(row, localFunction);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("formatID", formatID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

                return quintileSetup;

            }

            public static QuintileSetup[] DION_FormatScoreQuintileListByFormat(int formatID)
            {
                string localFunction = "QuintileSetup.FormatQuintileByFormatCRG()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetup[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "format-quintile-setup-by-format-by-crg");
                    data.AddParam("@FormatID", formatID);
                    dt = data.GetData(true, localFunction);
                    list = new QuintileSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetup();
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
            
            public static QuintileSetup[] FormatQuintileListByFormat(int quintileSetupTypeID, int formatID)
            {
                string localFunction = "QuintileSetup.FormatQuintileByFormatCRG()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetup[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "format-quintile-setup-by-format-by-crg");
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@QuintileSetupTypeID", quintileSetupTypeID);
                    dt = data.GetData(true, localFunction);
                    list = new QuintileSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetup();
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
            public static QuintileSetup FormatQuintileListByGRC(QuintileSetup[] quintileSetupList, string grc)
            {
                for (int counter = 0; counter < quintileSetupList.Length; counter++)
                {
                    QuintileSetup quintileSetup = quintileSetupList[counter];

                    switch (grc)
                    {
                        case "G":
                            if (quintileSetup.CRGGold)
                            {
                                return quintileSetup;
                            }
                            break;
                        case "R":
                            if (quintileSetup.CRGRecurrent)
                            {
                                return quintileSetup;
                            }
                            break;
                        case "C":
                            if (quintileSetup.CRGCurrent)
                            {
                                return quintileSetup;
                            }
                            break;
                    }
                }
                QuintileSetup noQuintileSetup = new QuintileSetup();
                return noQuintileSetup;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static DropDownData[] DropDownList(QuintileSetup[] list = null, int personnelID = 0, string headerText = "")
            {
                DropDownData[] dropDownList = null;
                int recordCounter = 0;
                if (list == null)
                {
                    list = QuintileSetup.List();
                }

                if (!string.IsNullOrEmpty(headerText))
                {
                    dropDownList = new DropDownData[list.Length + 1];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerText;
                    recordCounter++;
                }
                else
                {
                    dropDownList = new DropDownData[list.Length];
                }

                for (int counter = 0; counter < list.Length; counter++)
                {
                    QuintileSetup quintileSetup = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = quintileSetup.QuintileSetupID.ToString();
                    dropDownList[recordCounter].DropDownDescription = quintileSetup.QuintileSetupName;
                    recordCounter++;
                }

                return dropDownList;

            }
            /*************************************************************************/

            /*************************************************************************/
            public static void ProcessProjects()
            {

                //get the sales orders from the form
                string[] projectArray = Functions.Split(Functions.FormData("ProjectID"));

                //loop through each sales order
                for (int counter = 0; counter < projectArray.Length; counter++)
                {
                    //get the sales order iD and the Quintilie Setup
                    int projectID = Functions.cmm_cint(projectArray[counter]);
                    int quintileSetupID = Functions.FormDataNumber("QuintileSetupID_" + projectID);
                    //if we have a slaes order id
                    if ((projectID > 0) && (quintileSetupID > 0))
                    {
                        //process the sales order
                        ProcessProject(projectID, quintileSetupID);
                    }
                }
            }
            public static string ProcessProject(int projectID, int quintileSetupID, int numTries = 0)
            {
                //this will process the speicifc project

                if (projectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Not a valid Project");
                }

                if (quintileSetupID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Need to select a Quintile");
                }

                //Get the test and the quintile setup
                CMM.Project project = new Project(projectID);
                CMM.Test.TestData testData = new Test.TestData(projectID);
                QuintileSetup quintileSetup = new QuintileSetup(quintileSetupID);
                BreakoutScaleName[] breakoutScaleNameList = BreakoutScaleName.List();

                numTries++;
                //loop through each breakout of the test data and run the process for each one
                for (int testBreakoutCounter = 0; testBreakoutCounter < testData.testBreakouts.Length; testBreakoutCounter++)
                {
                    //get the test breakout to processs and process it
                    CMM.Test.TestBreakouts testBreakout = testData.testBreakouts[testBreakoutCounter];
                    CMM.Breakout breakout = new Breakout(testBreakout.BreakoutID);

                    ProcessTestBreakout(quintileSetup, testBreakout.TestBreakoutID, breakoutScaleNameList);
                }

                //check if something didn't go right - 5.17.24
                CMM.Test.TestScores[] testScores = CMM.Test.TestScores.GetTestScores(projectID);
                bool quintileSuccess = true;
                for (int counter = 0; counter < testScores.Length; counter++)
                {
                    CMM.Test.TestScores score = testScores[counter];

                    if (score.DDLQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.FAVQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.LIKQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.NEGQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.NOPQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.PTLQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }
                    if (score.UNFQuintileValue == 0)
                    {
                        quintileSuccess = false;
                    }                    
                }
                if ((!quintileSuccess) && (numTries <=1))
                {
                    CMM.Quintile.QuintileSetup.ProcessProject(project.ProjectID, project.QuintileSetupID, numTries);
                }

                project.Update("QuintileColoringBy", Functions.CurrentUser());
                project.Update("QuintileColoringDate", "getdate()");
                project.Update("QuintileColoringType", quintileSetup.QuintileSetupName);
                project.Update("QuintileSetupID", quintileSetupID);

                return CMM.JSON.jsonWrite(true, "success");

            }
            public static void ProcessStations()
            {

                //get the sales orders from the form
                string[] stationArray = Functions.Split(Functions.FormData("StationID"));

                //loop through each sales order
                for (int counter = 0; counter < stationArray.Length; counter++)
                {
                    //get the sales order iD and the Quintilie Setup
                    int stationID = Functions.cmm_cint(stationArray[counter]);
                    int quintileYearSetupID = Functions.FormDataNumber("QuintileYearSetupID" + stationID);
                    //if we have a slaes order id
                    if (quintileYearSetupID > 0)
                    {
                        //process the sales order
                        CMM.Station.Update(stationID, "QuintileYearSetupID", quintileYearSetupID);
                    }
                }
            }
            public static void ProcessTestBreakout(QuintileSetup quintileSetup, int testBreakoutID, BreakoutScaleName[] breakoutScaleNameList)
            {

                DatabaseConnect data = new DatabaseConnect();


                switch (quintileSetup.QuintileSetupTypeID)
                {
                    case 12:        //Score Count
                        #region
                        for (int scaleCounter = 0; scaleCounter < breakoutScaleNameList.Length; scaleCounter++)
                        {
                            BreakoutScaleName breakoutScaleName = breakoutScaleNameList[scaleCounter];
                            string scaleName = Functions.cmm_cstr(breakoutScaleName.ScaleName);
                            string sortOrder = "";

                            if (breakoutScaleName.QuintileDescendingOrder)
                            {
                                sortOrder = "DESC";
                            }

                            //Set all to Zero
                            string sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=0  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (100) PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID";
                            data.SQL = sqlStatement;
                            data.Execute();


                            //Q1
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=1  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile1RecordCount + ") WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q2
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=2  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile2RecordCount + ") WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q3
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=3  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile3RecordCount + ") WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q4
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=4  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile4RecordCount + ") WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q5
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=5  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (100) PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();
                        }
                        #endregion
                        break;
                    case 1:  //STandard 20%
                        break;
                    case 13: //custom %
                        #region
                        for (int scaleCounter = 0; scaleCounter < breakoutScaleNameList.Length; scaleCounter++)
                        {
                            BreakoutScaleName breakoutScaleName = breakoutScaleNameList[scaleCounter];
                            string scaleName = Functions.cmm_cstr(breakoutScaleName.ScaleName);
                            string sortOrder = "";

                            if (breakoutScaleName.QuintileDescendingOrder)
                            {
                                sortOrder = "DESC";
                            }

                            //Set all to Zero
                            string sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=0  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (100) PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID";
                            data.SQL = sqlStatement;
                            data.Execute();


                            //Q1
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=1  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile1Percentage + ") PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q2
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=2  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile2Percentage + ") PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q3
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=3  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile3Percentage + ") PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q4
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=4  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (" + quintileSetup.Quintile4Percentage + ") PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();

                            //Q5
                            sqlStatement = "UPDATE TestScores SET Quintile" + scaleName + "=5  FROM TestScores INNER JOIN " +
                                " (SELECT TOP (100) PERCENT WITH TIES tScores1.TestScoreID, tScores1.Score" + scaleName + " FROM TestScores AS tScores1 INNER JOIN " +
                                " TestBreakouts ON tScores1.ProjectID = TestBreakouts.ProjectID AND tScores1.BreakoutID = TestBreakouts.BreakoutID " +
                                " WHERE(TestBreakouts.TestBreakoutID = " + testBreakoutID + ")" +
                                " ORDER BY tScores1.Score" + scaleName + " " + sortOrder + ") AS derivedtbl_1 ON TestScores.TestScoreID = derivedtbl_1.TestScoreID" +
                                " WHERE(TestScores.Quintile" + scaleName + " = 0)";
                            data.SQL = sqlStatement;
                            data.Execute();
                        }
                        #endregion
                        break;
                }


            }
            /*************************************************************************/


            /*************************************************************************/
            public static int GetQuintileFromScore(QuintileSetup[] quintileSetupList, int scoreValue, string crg)
            {
                int quintileValue = 0;

                for (int counter = 0; counter < quintileSetupList.Length; counter++)
                {
                    QuintileSetup quintileSetup = quintileSetupList[counter];

                    bool validCRG = false;

                    if ((crg == "C") && (quintileSetup.CRGCurrent))
                    {
                        validCRG = true;
                    }

                    if ((crg == "R") && (quintileSetup.CRGRecurrent))
                    {
                        validCRG = true;
                    }

                    if ((crg == "G") && (quintileSetup.CRGGold))
                    {
                        validCRG = true;
                    }

                    if (validCRG)
                    {
                        if ((scoreValue <= quintileSetup.Quintile1HighRange) && (scoreValue >=quintileSetup.Quintile1LowRange))
                        {
                            quintileValue = 1;
                            break;
                        }

                        if ((scoreValue <= quintileSetup.Quintile2HighRange) && (scoreValue >= quintileSetup.Quintile2LowRange))
                        {
                            quintileValue = 2;
                            break;
                        }

                        if ((scoreValue <= quintileSetup.Quintile3HighRange) && (scoreValue >= quintileSetup.Quintile3LowRange))
                        {
                            quintileValue = 3;
                            break;
                        }

                        if ((scoreValue <= quintileSetup.Quintile4HighRange) && (scoreValue >= quintileSetup.Quintile4LowRange))
                        {
                            quintileValue = 4;
                            break;
                        }

                        if ((scoreValue <= quintileSetup.Quintile5HighRange) && (scoreValue >= quintileSetup.Quintile5LowRange))
                        {
                            quintileValue = 5;
                            break;
                        }
                    }

                }


                return quintileValue;
            }
        }
        //**************************************************************************************//

        //**************************************************************************************//
        public class QuintileSetupType
        {
            /*************************************************************************/
            public const int MasterTableID = 343;
            /*************************************************************************/

            /*************************************************************************/
            public int QuintileSetupTypeID = 0;
            public string QuintileSetupTypeName = "";
            public string QuintileSetupTypeDescription = "";
            public bool YearQuintile = false;

            /*************************************************************************/

            /*************************************************************************/
            public QuintileSetupType() { }
            public QuintileSetupType(int quintileSetupTypeID)
            {
                string localFunction = "QuintileSetupType()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-information");
                    data.AddParam("@QuintileSetupTypeID", quintileSetupTypeID);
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
                    log.AddNote("quintileSetupTypeID", quintileSetupTypeID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "QuintileSetupType.LoadRecord";

                try
                {
                    this.QuintileSetupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupTypeID", function));
                    this.QuintileSetupTypeName = DatabaseConnect.DataRowField(row, "QuintileSetupTypeName");
                    this.QuintileSetupTypeDescription = DatabaseConnect.DataRowField(row, "QuintileSetupTypeDescription");
                    this.YearQuintile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "YearQuintile", function));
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
            /* Data Update/Save/Remove
            /*************************************************************************/
            #region
            public void Add()
            {
                string localFunction = "QuintileSetupType.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-add");
                    data.AddParam("@QuintileSetupTypeName", this.QuintileSetupTypeName);
                    this.QuintileSetupTypeID = Functions.cmm_cint(data.NewID(true));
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
                CMM.Data.UpdateField(QuintileSetupType.MasterTableID, fieldName, this.QuintileSetupTypeID, fieldValue, trackChanges);
            }

            #endregion
            /*************************************************************************/

            /*************************************************************************/
            public static QuintileSetupType[] List()
            {
                string localFunction = "QuintileSetupType.List()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetupType[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-list");
                    dt = data.GetData(true, "localFunction");
                    list = new QuintileSetupType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetupType();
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

            public static QuintileSetupType[] ScoreList()
            {
                string localFunction = "QuintileSetupType.ScoreList()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetupType[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-score-list");
                    dt = data.GetData(true, "localFunction");
                    list = new QuintileSetupType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetupType();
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
            public static QuintileSetupType[] SpinList()
            {
                string localFunction = "QuintileSetupType.SpinList()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetupType[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-spin-list");
                    dt = data.GetData(true, "localFunction");
                    list = new QuintileSetupType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetupType();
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
            public static QuintileSetupType[] YearList()
            {
                string localFunction = "QuintileSetupType.YearList()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuintileSetupType[] list = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "Quintile_Process";
                    data.AddParam("@Type", "quintile-setup-type-year-list");
                    dt = data.GetData(true, "localFunction");
                    list = new QuintileSetupType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new QuintileSetupType();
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

            public static DropDownData[] DropDownList(QuintileSetupType[] list = null, string headerText = "")
            {
                DropDownData[] dropDownList = null;
                int recordCounter = 0;
                if (list == null)
                {
                    list = QuintileSetupType.List();
                }

                dropDownList = new DropDownData[list.Length];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    QuintileSetupType quintileSetupType = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = quintileSetupType.QuintileSetupTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = quintileSetupType.QuintileSetupTypeName;
                    recordCounter++;
                }

                return dropDownList;

            }

            

        }
        //**************************************************************************************//

        //**************************************************************************************//
        public class QuintileName
        {

            //**************************************************************************************//
            public const int REPORT_QUINTILE_NAME_OPTIONS = 6;

            public const int REPORT_QUINTILE_NONE = 0;
            public const int REPORT_QUINTILE_GREEN = 1;
            public const int REPORT_QUINTILE_BLUE = 2;
            public const int REPORT_QUINTILE_YELLOW = 3;
            public const int REPORT_QUINTILE_ORANGE = 4;
            public const int REPORT_QUINTILE_RED = 5;

            public int QuintileNameID = 0;
            public string QuintileDescription = "";
            //**************************************************************************************//

            //**************************************************************************************//
            public QuintileName()
            {

            }
            public static QuintileName[] List()
            {
                QuintileName[] theList = new QuintileName[REPORT_QUINTILE_NAME_OPTIONS];

                theList[0] = new QuintileName();
                theList[0].QuintileNameID = REPORT_QUINTILE_NONE;
                theList[0].QuintileDescription = GetQuintileDescription(theList[0].QuintileNameID);

                theList[1] = new QuintileName();
                theList[1].QuintileNameID = REPORT_QUINTILE_GREEN;
                theList[1].QuintileDescription = GetQuintileDescription(theList[1].QuintileNameID);

                theList[2] = new QuintileName();
                theList[2].QuintileNameID = REPORT_QUINTILE_BLUE;
                theList[2].QuintileDescription = GetQuintileDescription(theList[2].QuintileNameID);


                theList[3] = new QuintileName();
                theList[3].QuintileNameID = REPORT_QUINTILE_YELLOW;
                theList[3].QuintileDescription = GetQuintileDescription(theList[3].QuintileNameID);

                theList[4] = new QuintileName();
                theList[4].QuintileNameID = REPORT_QUINTILE_ORANGE;
                theList[4].QuintileDescription = GetQuintileDescription(theList[4].QuintileNameID);

                theList[5] = new QuintileName();
                theList[5].QuintileNameID = REPORT_QUINTILE_RED;
                theList[5].QuintileDescription = GetQuintileDescription(theList[5].QuintileNameID);

                return theList;

            }
            public static DropDownData[] DropDownList()
            {

                QuintileName[] theList = QuintileName.List();

                DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


                for (int counter = 0; counter < theList.Length; counter++)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = theList[counter].QuintileNameID.ToString();
                    dropDownList[counter].DropDownDescription = theList[counter].QuintileDescription;
                }

                return dropDownList;

            }
            public static string GetQuintileDescription(int QuintileNameID)
            {
                switch (QuintileNameID)
                {
                    case REPORT_QUINTILE_NONE:
                        return "None";
                    case REPORT_QUINTILE_BLUE:
                        return "Blue";
                    case REPORT_QUINTILE_GREEN:
                        return "Green";
                    case REPORT_QUINTILE_YELLOW:
                        return "Yellow";
                    case REPORT_QUINTILE_ORANGE:
                        return "Orange";
                    case REPORT_QUINTILE_RED:
                        return "Red";
                }

                return "N/A";
            }

        }
    }
    


    public class QuintileRange
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 214;
        /*************************************************************************/

        public static void DownloadScoreRangeFiles()
        {
            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(QuintileRange.CriticalMassMediaApplicationID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }
            #endregion

            string calloutBadFormatList = "";
            string taaBadFormatList = "";
            string omtBadFormatList = "";
            bool calloutSuccess = false;
            bool taaSuccess = false;
            bool omtSuccess = false;

            string completionError = "None";
            try
            {

                calloutSuccess = DownloadScoreRangeFile("callout.json");
                taaSuccess = DownloadScoreRangeFile("taa.json");
                omtSuccess = DownloadScoreRangeFile("omt.json");

                if (calloutSuccess)
                {
                   calloutBadFormatList = ProcessQuintileRange(15, "callout.json");
                }
                if (taaSuccess)
                {
                    taaBadFormatList = ProcessQuintileRange(16, "taa.json");
                }
                if (omtSuccess)
                {
                    omtBadFormatList = ProcessQuintileRange(17, "omt.json");
                }


                if (string.IsNullOrEmpty(calloutBadFormatList))
                {
                    calloutBadFormatList = "None";
                }
                if (string.IsNullOrEmpty(taaBadFormatList))
                {
                    taaBadFormatList = "None";
                }
                if (string.IsNullOrEmpty(omtBadFormatList))
                {
                    omtBadFormatList = "None";
                }


            }
            catch (Exception ex)
            {
                completionError = ex.Message;
            }
           
       
            //finish the application
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed: Processed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion


            //build the email
            CMM.Personnel personnel = new Personnel(36353);
            CMM.Email email = new Email(Email.CONNECT, 249);
            email.To = personnel.Email;

            email.Message = Functions.cmm_replace(email.Message, "[CALLOUT_SUCCESS]", Functions.CBoolToText(calloutSuccess));
            email.Message = Functions.cmm_replace(email.Message, "[OMT_SUCCESS]", Functions.CBoolToText(omtSuccess));
            email.Message = Functions.cmm_replace(email.Message, "[TAA_SUCCESS]", Functions.CBoolToText(taaSuccess));
            email.Message = Functions.cmm_replace(email.Message, "[CALLOUT_FORMATS]", calloutBadFormatList);
            email.Message = Functions.cmm_replace(email.Message, "[OMT_FORMATS]", omtBadFormatList);
            email.Message = Functions.cmm_replace(email.Message, "[TAA_FORMATS]", taaBadFormatList);
            email.Message = Functions.cmm_replace(email.Message, "[OTHER_MESSAGE]", completionError);

            email.Send();



        }
        public static bool DownloadScoreRangeFile(string fileName)
        {
            bool downloadSuccess = true;

            string localFunction = "CMM.QuintileRange.DownloadScoreRangeFile()";

            //the location on the local network to save the file as
            string downloadFilePath = CMM.Globals.SQLServerTempUploadLocation();
            downloadFilePath += "quintile_ranges\\";
            Functions.DirectoryCreate(downloadFilePath);
            downloadFilePath += fileName;

            //let's remove the local file if it exists
            Functions.FileRemove(downloadFilePath);

            string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
            string awsKeyID = MusicLab.GetAWSKeyID();

            try
            {
                //make an amzazon connection
                AmazonS3Client client = new AmazonS3Client(awsKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);
                TransferUtility fileTransferUtility = new TransferUtility(client);

                //download the file
                fileTransferUtility.Download(downloadFilePath, "research-color-ranges-prod", fileName);
                downloadSuccess = true;
            }
            catch (AmazonS3Exception s3Exception)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", s3Exception.Message);
                log.sendEmail = true;
                log.ErrorLog();

                downloadSuccess = false;
            }

            if (downloadSuccess)
            {
                string moveFilePath = CMM.Globals.TemporaryProcessingPath();
                moveFilePath += "quintile_ranges\\";
                Functions.DirectoryCreate(moveFilePath);
                moveFilePath += fileName;

                try
                {
                    Functions.FileRemove(moveFilePath);
                    Functions.FileCopy(downloadFilePath, moveFilePath);
                }
                catch

                {
                    downloadSuccess = false;
                }

            }
            return downloadSuccess;
        }


        public static string ProcessQuintileRange(int quintileSetupTypeID, string fileName)
        {
            //get list of all formats
            Format[] formatList = Format.List();

            string badFormatList = "";

            //the location on the local network to save the file as
            string downloadFilePath = CMM.Globals.TemporaryProcessingPath();
            downloadFilePath += "quintile_ranges\\";
            Functions.DirectoryCreate(downloadFilePath);
            downloadFilePath += fileName;

            if (!Functions.FileExists(downloadFilePath))
            {
                badFormatList = fileName + " File Doesn't Exists";
                return badFormatList;
            }

            try
            {

                // read JSON directly from a file
                using (StreamReader file = File.OpenText(downloadFilePath))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JObject jobject = (JObject)JToken.ReadFrom(reader);

                    string quintileText = File.ReadAllText(downloadFilePath);

                    JObject jParse = JObject.Parse(quintileText);

                    foreach (JProperty property in jParse.Properties())
                    {
                        string formatName = property.Name;
                        string formatData = property.Value.ToString();
                        CMM.Format findFormat = CMM.Format.FindByName(formatList, formatName);
                        if (findFormat.FormatID > 0)
                        {
                            JObject crgObject = JObject.Parse(formatData);

                            foreach (JProperty crgProperty in crgObject.Properties())
                            {
                                string grcName = crgProperty.Name;
                                string crgData = crgProperty.Value.ToString();

                                crgData = Functions.cmm_replace(crgData, "\r", "");
                                crgData = Functions.cmm_replace(crgData, "\n", "");
                                crgData = Functions.cmm_replace(crgData, "[", "");
                                crgData = Functions.cmm_replace(crgData, "]", "");
                                crgData = Functions.cmm_cstr(crgData);

                                string[] scoreRange = Functions.Split(crgData, ",");


                                CMM.Quintile.QuintileSetup[] quintileListByFormat = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(quintileSetupTypeID, findFormat.FormatID);

                                //find
                                CMM.Quintile.QuintileSetup quintileSetup = CMM.Quintile.QuintileSetup.FormatQuintileListByGRC(quintileListByFormat, grcName);

                                if (quintileSetup.QuintileSetupID == 0)
                                {                                    
                                    quintileSetup = new Quintile.QuintileSetup();
                                    quintileSetup.QuintileSetupTypeID = quintileSetupTypeID;
                                    quintileSetup.QuintileSetupName = "Format " + formatName + " (" + grcName + ")";
                                    quintileSetup.Add();
                                    quintileSetup.Update("FormatID", findFormat.FormatID);
                                }

                                quintileSetup.CRGCurrent = false;
                                quintileSetup.CRGRecurrent = false;
                                quintileSetup.CRGGold = false;
                                switch (grcName)
                                {
                                    case "C":
                                        quintileSetup.CRGCurrent = true;
                                        break;
                                    case "R":
                                        quintileSetup.CRGRecurrent = true;
                                        break;
                                    case "G":
                                        quintileSetup.CRGGold = true;
                                        break;


                                }

                                string value4 = scoreRange[1].ToString();
                                string value3 = scoreRange[2].ToString();
                                string value2 = scoreRange[3].ToString();
                                string value1 = scoreRange[4].ToString();
                                string value0 = scoreRange[5].ToString();


                                switch (quintileSetupTypeID)
                                {
                                    case 16: //TAAScore
                                        quintileSetup.Quintile1HighRange = 999;
                                        quintileSetup.Quintile1LowRange = Functions.cmm_cint(Functions.cmm_csng(value1) * 10);

                                        quintileSetup.Quintile2HighRange = quintileSetup.Quintile1LowRange - 1;
                                        quintileSetup.Quintile2LowRange = Functions.cmm_cint(Functions.cmm_csng(value2) * 10);

                                        quintileSetup.Quintile3HighRange = quintileSetup.Quintile2LowRange - 1;
                                        quintileSetup.Quintile3LowRange = Functions.cmm_cint(Functions.cmm_csng(value3) * 10);

                                        quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                                        quintileSetup.Quintile4LowRange = Functions.cmm_cint(Functions.cmm_csng(value4) * 10);

                                        quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                                        quintileSetup.Quintile5LowRange = 0;
                                        break;
                                    default:
                                        quintileSetup.Quintile1HighRange = 999;
                                        quintileSetup.Quintile1LowRange = Functions.cmm_cint(value1);

                                        quintileSetup.Quintile2HighRange = quintileSetup.Quintile1LowRange - 1;
                                        quintileSetup.Quintile2LowRange = Functions.cmm_cint(value2);

                                        quintileSetup.Quintile3HighRange = quintileSetup.Quintile2LowRange - 1;
                                        quintileSetup.Quintile3LowRange = Functions.cmm_cint(value3);

                                        quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                                        quintileSetup.Quintile4LowRange = Functions.cmm_cint(value4);

                                        quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                                        quintileSetup.Quintile5LowRange = 0;
                                        break;
                                }
                                
                                quintileSetup.Update("CRGCurrent", quintileSetup.CRGCurrent);
                                quintileSetup.Update("CRGGold", quintileSetup.CRGGold);
                                quintileSetup.Update("CRGRecurrent", quintileSetup.CRGRecurrent);

                                quintileSetup.Update("Quintile5LowRange", quintileSetup.Quintile5LowRange);
                                quintileSetup.Update("Quintile5HighRange", quintileSetup.Quintile5HighRange);

                                quintileSetup.Update("Quintile4LowRange", quintileSetup.Quintile4LowRange);
                                quintileSetup.Update("Quintile4HighRange", quintileSetup.Quintile4HighRange);

                                quintileSetup.Update("Quintile3LowRange", quintileSetup.Quintile3LowRange);
                                quintileSetup.Update("Quintile3HighRange", quintileSetup.Quintile3HighRange);

                                quintileSetup.Update("Quintile2LowRange", quintileSetup.Quintile2LowRange);
                                quintileSetup.Update("Quintile2HighRange", quintileSetup.Quintile2HighRange);

                                quintileSetup.Update("Quintile1LowRange", quintileSetup.Quintile1LowRange);
                                quintileSetup.Update("Quintile1HighRange", quintileSetup.Quintile1HighRange);


                            }

                        }
                        else
                        {
                            badFormatList += "Can't Find Format: <strong>" + formatName + "</strong><br>";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                badFormatList = "Error on file: " + fileName + "<br>" + ex.Message;

            }




            return badFormatList;
        }
        public static string ProcessCalloutQuintileRange(string fileName)
        {
            //get list of all formats
            Format[] formatList = Format.List();

            string badFormatList = "";
           
            //the location on the local network to save the file as
            string downloadFilePath = CMM.Globals.TemporaryProcessingPath();
            downloadFilePath += "quintile_ranges\\";
            Functions.DirectoryCreate(downloadFilePath);
            downloadFilePath += fileName;

            if (!Functions.FileExists(downloadFilePath))
            {
                badFormatList = fileName + " File Doesn't Exists";
                return badFormatList;
            }

            try
            {

                // read JSON directly from a file
                using (StreamReader file = File.OpenText(downloadFilePath))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JObject jobject = (JObject)JToken.ReadFrom(reader);

                    string quintileText = File.ReadAllText(downloadFilePath);

                    JObject jParse = JObject.Parse(quintileText);

                    foreach (JProperty property in jParse.Properties())
                    {
                        string formatName = property.Name;
                        string formatData = property.Value.ToString();
                        CMM.Format findFormat = CMM.Format.FindByName(formatList, formatName);
                        if (findFormat.FormatID > 0)
                        {
                            JObject crgObject = JObject.Parse(formatData);

                            foreach (JProperty crgProperty in crgObject.Properties())
                            {
                                string grcName = crgProperty.Name;
                                string crgData = crgProperty.Value.ToString();

                                crgData = Functions.cmm_replace(crgData, "\r", "");
                                crgData = Functions.cmm_replace(crgData, "\n", "");
                                crgData = Functions.cmm_replace(crgData, "[", "");
                                crgData = Functions.cmm_replace(crgData, "]", "");
                                crgData = Functions.cmm_cstr(crgData);

                                string[] scoreRange = Functions.Split(crgData, ",");


                                CMM.Quintile.QuintileSetup[] quintileListByFormat = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, findFormat.FormatID);

                                //find
                                CMM.Quintile.QuintileSetup quintileSetup = CMM.Quintile.QuintileSetup.FormatQuintileListByGRC(quintileListByFormat, grcName);

                                if (quintileSetup.QuintileSetupID == 0)
                                {
                                    quintileSetup = new Quintile.QuintileSetup();
                                    quintileSetup.QuintileSetupTypeID = 15;
                                    quintileSetup.QuintileSetupName = "Format " + findFormat.FormatName + " (" + grcName + ")";
                                    quintileSetup.Add();
                                    quintileSetup.Update("FormatID", findFormat.FormatID);
                                }

                                quintileSetup.CRGCurrent = false;
                                quintileSetup.CRGRecurrent = false;
                                quintileSetup.CRGGold = false;
                                switch (grcName)
                                {
                                    case "C":
                                        quintileSetup.CRGCurrent = true;
                                        break;
                                    case "R":
                                        quintileSetup.CRGRecurrent = true;
                                        break;
                                    case "G":
                                        quintileSetup.CRGGold = true;
                                        break;


                                }

                                string value4 = scoreRange[1].ToString();
                                string value3 = scoreRange[2].ToString();
                                string value2 = scoreRange[3].ToString();
                                string value1 = scoreRange[4].ToString();
                                string value0 = scoreRange[5].ToString();


                                quintileSetup.Quintile1HighRange = 999;
                                quintileSetup.Quintile1LowRange = Functions.cmm_cint(value1);

                                quintileSetup.Quintile2HighRange = quintileSetup.Quintile1LowRange - 1;
                                quintileSetup.Quintile2LowRange = Functions.cmm_cint(value2);

                                quintileSetup.Quintile3HighRange = quintileSetup.Quintile2LowRange - 1;
                                quintileSetup.Quintile3LowRange = Functions.cmm_cint(value3);

                                quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                                quintileSetup.Quintile4LowRange = Functions.cmm_cint(value4);

                                quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                                quintileSetup.Quintile5LowRange = 0;




                                quintileSetup.Update("CRGCurrent", quintileSetup.CRGCurrent);
                                quintileSetup.Update("CRGGold", quintileSetup.CRGGold);
                                quintileSetup.Update("CRGRecurrent", quintileSetup.CRGRecurrent);

                                quintileSetup.Update("Quintile5LowRange", quintileSetup.Quintile5LowRange);
                                quintileSetup.Update("Quintile5HighRange", quintileSetup.Quintile5HighRange);

                                quintileSetup.Update("Quintile4LowRange", quintileSetup.Quintile4LowRange);
                                quintileSetup.Update("Quintile4HighRange", quintileSetup.Quintile4HighRange);

                                quintileSetup.Update("Quintile3LowRange", quintileSetup.Quintile3LowRange);
                                quintileSetup.Update("Quintile3HighRange", quintileSetup.Quintile3HighRange);

                                quintileSetup.Update("Quintile2LowRange", quintileSetup.Quintile2LowRange);
                                quintileSetup.Update("Quintile2HighRange", quintileSetup.Quintile2HighRange);

                                quintileSetup.Update("Quintile1LowRange", quintileSetup.Quintile1LowRange);
                                quintileSetup.Update("Quintile1HighRange", quintileSetup.Quintile1HighRange);


                            }

                        }
                        else
                        {
                            badFormatList += "Can't Find Format: <strong>" + formatName + "</strong><br>";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                badFormatList = "Error on file: " + fileName + "<br>" + ex.Message;

            }


            

            return badFormatList;
        }
        public static string ProcessOMTQuintileRange(string fileName)
        {
            //get list of all formats
            Format[] formatList = Format.List();

            string badFormatList = "";

            //the location on the local network to save the file as
            string downloadFilePath = CMM.Globals.TemporaryProcessingPath();
            downloadFilePath += "quintile_ranges\\";
            Functions.DirectoryCreate(downloadFilePath);
            downloadFilePath += fileName;

            if (!Functions.FileExists(downloadFilePath))
            {
                badFormatList = fileName + " File Doesn't Exists";
                return badFormatList;
            }

            try
            {

                // read JSON directly from a file
                using (StreamReader file = File.OpenText(downloadFilePath))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JObject jobject = (JObject)JToken.ReadFrom(reader);

                    string quintileText = File.ReadAllText(downloadFilePath);

                    JObject jParse = JObject.Parse(quintileText);

                    foreach (JProperty property in jParse.Properties())
                    {
                        string formatName = property.Name;
                        string formatData = property.Value.ToString();
                        CMM.Format findFormat = CMM.Format.FindByName(formatList, formatName);
                        if (findFormat.FormatID > 0)
                        {
                            JObject crgObject = JObject.Parse(formatData);

                            foreach (JProperty crgProperty in crgObject.Properties())
                            {
                                string grcName = crgProperty.Name;
                                string crgData = crgProperty.Value.ToString();

                                crgData = Functions.cmm_replace(crgData, "\r", "");
                                crgData = Functions.cmm_replace(crgData, "\n", "");
                                crgData = Functions.cmm_replace(crgData, "[", "");
                                crgData = Functions.cmm_replace(crgData, "]", "");
                                crgData = Functions.cmm_cstr(crgData);

                                string[] scoreRange = Functions.Split(crgData, ",");


                                CMM.Quintile.QuintileSetup[] quintileListByFormat = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(17, findFormat.FormatID);

                                //find
                                CMM.Quintile.QuintileSetup quintileSetup = CMM.Quintile.QuintileSetup.FormatQuintileListByGRC(quintileListByFormat, grcName);

                                if (quintileSetup.QuintileSetupID == 0)
                                {
                                    quintileSetup = new Quintile.QuintileSetup();
                                    quintileSetup.QuintileSetupTypeID = 15;
                                    quintileSetup.QuintileSetupName = "Format " + findFormat.FormatName + " (" + grcName + ")";
                                    quintileSetup.Add();
                                    quintileSetup.Update("FormatID", findFormat.FormatID);
                                }

                                quintileSetup.CRGCurrent = false;
                                quintileSetup.CRGRecurrent = false;
                                quintileSetup.CRGGold = false;
                                switch (grcName)
                                {
                                    case "C":
                                        quintileSetup.CRGCurrent = true;
                                        break;
                                    case "R":
                                        quintileSetup.CRGRecurrent = true;
                                        break;
                                    case "G":
                                        quintileSetup.CRGGold = true;
                                        break;


                                }

                                string value4 = scoreRange[1].ToString();
                                string value3 = scoreRange[2].ToString();
                                string value2 = scoreRange[3].ToString();
                                string value1 = scoreRange[4].ToString();
                                string value0 = scoreRange[5].ToString();


                                
                                quintileSetup.Quintile1HighRange = 999;
                                quintileSetup.Quintile1LowRange = Functions.cmm_cint(value1);

                                quintileSetup.Quintile2HighRange = quintileSetup.Quintile1LowRange - 1;
                                quintileSetup.Quintile2LowRange = Functions.cmm_cint(value2);

                                quintileSetup.Quintile3HighRange = quintileSetup.Quintile2LowRange - 1;
                                quintileSetup.Quintile3LowRange = Functions.cmm_cint(value3);

                                quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                                quintileSetup.Quintile4LowRange = Functions.cmm_cint(value4);

                                quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                                quintileSetup.Quintile5LowRange = 0;




                                quintileSetup.Update("CRGCurrent", quintileSetup.CRGCurrent);
                                quintileSetup.Update("CRGGold", quintileSetup.CRGGold);
                                quintileSetup.Update("CRGRecurrent", quintileSetup.CRGRecurrent);

                                quintileSetup.Update("Quintile5LowRange", quintileSetup.Quintile5LowRange);
                                quintileSetup.Update("Quintile5HighRange", quintileSetup.Quintile5HighRange);

                                quintileSetup.Update("Quintile4LowRange", quintileSetup.Quintile4LowRange);
                                quintileSetup.Update("Quintile4HighRange", quintileSetup.Quintile4HighRange);

                                quintileSetup.Update("Quintile3LowRange", quintileSetup.Quintile3LowRange);
                                quintileSetup.Update("Quintile3HighRange", quintileSetup.Quintile3HighRange);

                                quintileSetup.Update("Quintile2LowRange", quintileSetup.Quintile2LowRange);
                                quintileSetup.Update("Quintile2HighRange", quintileSetup.Quintile2HighRange);

                                quintileSetup.Update("Quintile1LowRange", quintileSetup.Quintile1LowRange);
                                quintileSetup.Update("Quintile1HighRange", quintileSetup.Quintile1HighRange);


                            }

                        }
                        else
                        {
                            badFormatList += "Can't Find Format: <strong>" + formatName + "</strong><br>";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                badFormatList = "Error on file: " + fileName + "<br>" + ex.Message;

            }




            return badFormatList;
        }
        public static string ProcessTAAQuintileRange(string fileName)
        {
            //get list of all formats
            Format[] formatList = Format.List();

            string badFormatList = "";

            //the location on the local network to save the file as
            string downloadFilePath = CMM.Globals.TemporaryProcessingPath();
            downloadFilePath += "quintile_ranges\\";
            Functions.DirectoryCreate(downloadFilePath);
            downloadFilePath += fileName;

            if (!Functions.FileExists(downloadFilePath))
            {
                badFormatList = fileName + " File Doesn't Exists";
                return badFormatList;
            }

            try
            {

                // read JSON directly from a file
                using (StreamReader file = File.OpenText(downloadFilePath))
                using (JsonTextReader reader = new JsonTextReader(file))
                {
                    JObject jobject = (JObject)JToken.ReadFrom(reader);

                    string quintileText = File.ReadAllText(downloadFilePath);

                    JObject jParse = JObject.Parse(quintileText);

                    foreach (JProperty property in jParse.Properties())
                    {
                        string formatName = property.Name;
                        string formatData = property.Value.ToString();
                        CMM.Format findFormat = CMM.Format.FindByName(formatList, formatName);
                        if (findFormat.FormatID > 0)
                        {
                            JObject crgObject = JObject.Parse(formatData);

                            foreach (JProperty crgProperty in crgObject.Properties())
                            {
                                string grcName = crgProperty.Name;
                                string crgData = crgProperty.Value.ToString();

                                crgData = Functions.cmm_replace(crgData, "\r", "");
                                crgData = Functions.cmm_replace(crgData, "\n", "");
                                crgData = Functions.cmm_replace(crgData, "[", "");
                                crgData = Functions.cmm_replace(crgData, "]", "");
                                crgData = Functions.cmm_cstr(crgData);

                                string[] scoreRange = Functions.Split(crgData, ",");
                                

                                CMM.Quintile.QuintileSetup[] quintileListByFormat = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(16, findFormat.FormatID);

                                //find
                                CMM.Quintile.QuintileSetup quintileSetup = CMM.Quintile.QuintileSetup.FormatQuintileListByGRC(quintileListByFormat, grcName);

                                if (quintileSetup.QuintileSetupID == 0)
                                {
                                    quintileSetup = new Quintile.QuintileSetup();
                                    quintileSetup.QuintileSetupTypeID = 16;
                                    quintileSetup.QuintileSetupName = "Format TAA " + findFormat.FormatName + " (" + grcName + ")";
                                    quintileSetup.Add();
                                    quintileSetup.Update("FormatID", findFormat.FormatID);
                                }

                                quintileSetup.CRGCurrent = false;
                                quintileSetup.CRGRecurrent = false;
                                quintileSetup.CRGGold = false;
                                switch (grcName)
                                {
                                    case "C":
                                        quintileSetup.CRGCurrent = true;
                                        break;
                                    case "R":
                                        quintileSetup.CRGRecurrent = true;
                                        break;
                                    case "G":
                                        quintileSetup.CRGGold = true;
                                        break;


                                }

                                string value4 = scoreRange[1].ToString();
                                string value3 = scoreRange[2].ToString();
                                string value2 = scoreRange[3].ToString();
                                string value1 = scoreRange[4].ToString();
                                string value0 = scoreRange[5].ToString();


                                quintileSetup.Quintile1HighRange = 999;
                                quintileSetup.Quintile1LowRange = Functions.cmm_cint(Functions.cmm_csng(value1) * 10);

                                quintileSetup.Quintile2HighRange = quintileSetup.Quintile1LowRange - 1;
                                quintileSetup.Quintile2LowRange = Functions.cmm_cint(Functions.cmm_csng(value2) * 10);

                                quintileSetup.Quintile3HighRange = quintileSetup.Quintile2LowRange - 1;
                                quintileSetup.Quintile3LowRange = Functions.cmm_cint(Functions.cmm_csng(value3) * 10);

                                quintileSetup.Quintile4HighRange = quintileSetup.Quintile3LowRange - 1;
                                quintileSetup.Quintile4LowRange = Functions.cmm_cint(Functions.cmm_csng(value4) * 10);

                                quintileSetup.Quintile5HighRange = quintileSetup.Quintile4LowRange - 1;
                                quintileSetup.Quintile5LowRange = 0;




                                quintileSetup.Update("CRGCurrent", quintileSetup.CRGCurrent);
                                quintileSetup.Update("CRGGold", quintileSetup.CRGGold);
                                quintileSetup.Update("CRGRecurrent", quintileSetup.CRGRecurrent);

                                quintileSetup.Update("Quintile5LowRange", quintileSetup.Quintile5LowRange);
                                quintileSetup.Update("Quintile5HighRange", quintileSetup.Quintile5HighRange);

                                quintileSetup.Update("Quintile4LowRange", quintileSetup.Quintile4LowRange);
                                quintileSetup.Update("Quintile4HighRange", quintileSetup.Quintile4HighRange);

                                quintileSetup.Update("Quintile3LowRange", quintileSetup.Quintile3LowRange);
                                quintileSetup.Update("Quintile3HighRange", quintileSetup.Quintile3HighRange);

                                quintileSetup.Update("Quintile2LowRange", quintileSetup.Quintile2LowRange);
                                quintileSetup.Update("Quintile2HighRange", quintileSetup.Quintile2HighRange);

                                quintileSetup.Update("Quintile1LowRange", quintileSetup.Quintile1LowRange);
                                quintileSetup.Update("Quintile1HighRange", quintileSetup.Quintile1HighRange);
                                

                            }

                        }
                        else
                        {
                            badFormatList += "Can't Find Format: <strong>" + formatName + "</strong><br>";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                badFormatList = "Error on file: " + fileName + "<br>" + ex.Message;

            }
            return badFormatList;
        }

    }
}
