using System;
using System.IO;
using System.Data;

namespace CMM
{
    public class EarlyIndicatorProgramSurvey
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 156;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 446;
        /************************************************************************************************/

        /*************************************************************************/
        public int EarlyIndicatorProgramSurveyID = 0;
        public string ProgramDirector = "";
        public string StationCalls = "";
        public int FormatID = 0;
        public string SongPriority1 = "";
        public string SongPriority2 = "";
        public string SongPriority3 = "";
        public string SongPriority4 = "";
        public string SongTracking1 = "";
        public string SongTracking2 = "";
        public string SongTracking3 = "";
        public string SongTracking4 = "";
        public string SongTracking5 = "";
        public string SongTracking6 = "";
        public string SongTracking7 = "";
        public string SongTracking8 = "";
        public string SongTracking9 = "";
        public string SongTracking10 = "";
        public string AdditionalNotes = "";
        public string DateAdded = "";


        //for filtering
        public bool ValidRecord = false;
        /*************************************************************************/

        /************************************************************************************************/
        public EarlyIndicatorProgramSurvey() { }
        public EarlyIndicatorProgramSurvey(int earlyIndicatorProgramSurveyID)
        {
            string localFunction = "EarlyIndicatorProgramSurvey({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            try
            {
                data.StoredProcedure = "EarlyIndicatorProgram_Process";
                data.AddParam("@Type", "early-indicator-program-survey-information");
                data.AddParam("@EarlyIndicatorProgramSurveyID", earlyIndicatorProgramSurveyID);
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
            string localFunction = "EarlyIndicatorProgramSurvey.LoadRecord(" + function + ")";
            try
            {
                this.EarlyIndicatorProgramSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EarlyIndicatorProgramSurveyID", localFunction));
                this.ProgramDirector = DatabaseConnect.DataRowField(row, "ProgramDirector", localFunction);
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", localFunction);
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.SongPriority1 = DatabaseConnect.DataRowField(row, "SongPriority1", localFunction);
                this.SongPriority2 = DatabaseConnect.DataRowField(row, "SongPriority2", localFunction);
                this.SongPriority3 = DatabaseConnect.DataRowField(row, "SongPriority3", localFunction);
                this.SongPriority4 = DatabaseConnect.DataRowField(row, "SongPriority4", localFunction);
                this.SongTracking1 = DatabaseConnect.DataRowField(row, "SongTracking1", localFunction);
                this.SongTracking2 = DatabaseConnect.DataRowField(row, "SongTracking2", localFunction);
                this.SongTracking3 = DatabaseConnect.DataRowField(row, "SongTracking3", localFunction);
                this.SongTracking4 = DatabaseConnect.DataRowField(row, "SongTracking4", localFunction);
                this.SongTracking5 = DatabaseConnect.DataRowField(row, "SongTracking5", localFunction);
                this.SongTracking6 = DatabaseConnect.DataRowField(row, "SongTracking6", localFunction);
                this.SongTracking7 = DatabaseConnect.DataRowField(row, "SongTracking7", localFunction);
                this.SongTracking8 = DatabaseConnect.DataRowField(row, "SongTracking8", localFunction);
                this.SongTracking9 = DatabaseConnect.DataRowField(row, "SongTracking9", localFunction);
                this.SongTracking10 = DatabaseConnect.DataRowField(row, "SongTracking10", localFunction);
                this.AdditionalNotes = DatabaseConnect.DataRowField(row, "AdditionalNotes", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EarlyIndicatorProgramSurvey.Add()";

            if (string.IsNullOrEmpty(this.ProgramDirector))
            {
                return JSON.jsonWrite(false, "Please enter a Program Director");
            }

            if (string.IsNullOrEmpty(this.StationCalls))
            {
                return JSON.jsonWrite(false, "Please enter a Station");
            }

            try
            {

                data.StoredProcedure = "EarlyIndicatorProgram_Process";
                data.AddParam("@Type", "early-indicator-program-survey-add");
                data.AddParam("@ProgramDirector", this.ProgramDirector);
                this.EarlyIndicatorProgramSurveyID = data.NewID(true);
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

            if (this.EarlyIndicatorProgramSurveyID > 0)
            {
                this.Update("FormatID", this.FormatID);
                this.Update("StationCalls", this.StationCalls);
                this.Update("SongPriority1", this.SongPriority1);
                this.Update("SongPriority2", this.SongPriority2);
                this.Update("SongPriority3", this.SongPriority3);
                this.Update("SongPriority4", this.SongPriority3);
                this.Update("SongTracking1", this.SongTracking1);
                this.Update("SongTracking2", this.SongTracking2);
                this.Update("SongTracking3", this.SongTracking3);
                this.Update("SongTracking4", this.SongTracking4);
                this.Update("SongTracking5", this.SongTracking5);
                this.Update("SongTracking6", this.SongTracking6);
                this.Update("SongTracking7", this.SongTracking7);
                this.Update("SongTracking8", this.SongTracking8);
                this.Update("SongTracking9", this.SongTracking9);
                this.Update("SongTracking10", this.SongTracking10);
                this.Update("AdditionalNotes", this.AdditionalNotes);
            }

            return JSON.jsonWrite(true, this.EarlyIndicatorProgramSurveyID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(EarlyIndicatorProgramSurvey.MasterTableID, fieldName, this.EarlyIndicatorProgramSurveyID, fieldValue);
        }
        public static void Update(int earlyIndicatorProgramSurveyID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EarlyIndicatorProgramSurvey earlyIndicatorProgramSurvey = new EarlyIndicatorProgramSurvey(earlyIndicatorProgramSurveyID);
            earlyIndicatorProgramSurvey.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            EarlyIndicatorProgramSurvey earlyIndicatorProgramSurvey = new EarlyIndicatorProgramSurvey(this.EarlyIndicatorProgramSurveyID);
            earlyIndicatorProgramSurvey.Update("DateRemoved", "getdate()");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static Format[] GetAvailableFormatList()
        {
            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.AllowForEarlyIndicatorProgramSurvey == true);
            return formatList;
        }
        public static EarlyIndicatorProgramSurvey[] List()
        {
            string localFunction = "EarlyIndicatorProgramSurvey.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EarlyIndicatorProgramSurvey[] theList = new EarlyIndicatorProgramSurvey[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "EarlyIndicatorProgram_Process";
                data.AddParam("@Type", "early-indicator-program-survey-list");
                dt = data.GetData(true, localFunction);
                theList = new EarlyIndicatorProgramSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EarlyIndicatorProgramSurvey();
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
                data.Dispose();
            }

            return theList;
        }
        public static EarlyIndicatorProgramSurvey[] ListByDate(string filterDate)
        {
            string localFunction = "EarlyIndicatorProgramSurvey.ListByDate";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EarlyIndicatorProgramSurvey[] theList = new EarlyIndicatorProgramSurvey[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "EarlyIndicatorProgram_Process";
                data.AddParam("@Type", "early-indicator-program-survey-list-by-date");
                data.AddParam("@FilterDate", filterDate);
                dt = data.GetData(true, localFunction);
                theList = new EarlyIndicatorProgramSurvey[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EarlyIndicatorProgramSurvey();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/

        public class Excel
        {
            public static void GenerateExcelFile(SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest, EarlyIndicatorProgramSurvey[] earlyIndicatorProgramSurveyLists)
            {
                string localFunction = "EarlyIndicatorProgramSurvey.Excel.GenerateExcelFile";

                int rowIndex = 0;
                int columnIndex = 0;
                int maxSongsToBeAddedSurveyID = 0;
                try
                {

                    //initializer the file

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(songsToBeAddedSurveyRequest.FullFilePath, false);
                    cmmExcelFile.FreezeHeader();
                    string tabName = "Early Indicator";
                    cmmExcelFile.UpdateTabName(tabName);

                    /******************************/
                    //Header Row
                    /******************************/
                    #region

                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Entry\nDate", "date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Program Director", "", 175);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 1", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 2", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 3", "", 400);
            
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nPriority 4", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 1", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 2", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 3", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 4", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 5", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 6", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 7", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 8", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 9", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Song\nTracking 10", "", 400);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Additional\nNotes", "", 400);


                    #endregion

                    //count how many options/breakouts we want to show we need               
                    for (int recordCounter = 0; recordCounter < earlyIndicatorProgramSurveyLists.Length; recordCounter++)
                    {
                        #region
                        EarlyIndicatorProgramSurvey record = earlyIndicatorProgramSurveyLists[recordCounter];

                        if (maxSongsToBeAddedSurveyID == 0)
                        {
                            maxSongsToBeAddedSurveyID = record.EarlyIndicatorProgramSurveyID;
                        }
                        CMM.Format cmmFormat = new Format(record.FormatID);

                        rowIndex++;

                        //rank
                        columnIndex = 0;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cstr(CMM.Functions.cmm_datetime(record.DateAdded)), "datetime");

                        //program director
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ProgramDirector);

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.StationCalls);

                        //format
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName);

                        //SongPriority1
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority1);

                        //SongPriority2
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority2);

                        //SongPriority3
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority3);

                        //SongPriority4
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongPriority4);
                      
                        //Tracking 1
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking1);

                        //Tracking 2
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking2);

                        //Tracking 3
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking3);

                        //Tracking 4
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking4);

                        //Tracking 5
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking5);

                        //Tracking 6
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking6);

                        //Tracking 7
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking7);

                        //Tracking 8
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking8);

                        //Tracking 9
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking9);

                        //Tracking 10
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTracking10);


                        //Additioan
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.AdditionalNotes, "", "");


                        #endregion
                    }

                    //upate the max
                    songsToBeAddedSurveyRequest.Update("MaxSongsToBeAddedSurveyID", maxSongsToBeAddedSurveyID);

                    //save the file
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    

                }

            }
        }
        //**************************************************************************************//
    }
}
