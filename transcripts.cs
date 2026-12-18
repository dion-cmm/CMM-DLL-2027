using CMM.TallyService;
using DocumentFormat.OpenXml.Drawing;
//using TranscriptDump;
using MediaMonitors.Transcripts;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices.ComTypes;


namespace CMM
{
    public class Transcripts
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 288;
        public const int MasterTableID = 637;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int transcriptsID = 0;
        public string ReportName = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int Day = 0;
        public int Week = 0;
        public int NielsenCalendarID = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public string DemoDaypartCombo = "";

        public bool ValidRecord = false;
        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public Transcripts() { }
        public Transcripts(int transcriptsID)
        {
            string localFunction = "Transcripts()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Transcripts_Process";
                data.AddParam("@Type", "transcripts-information");
                data.AddParam("@transcriptsID", transcriptsID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "Transcripts.LoadRecord()";

            try
            {
                this.transcriptsID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "transcriptsID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.DemoDaypartCombo = DatabaseConnect.DataRowField(row, "DemoDaypartCombo");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Day = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Day"));
                this.Week = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Week"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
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
        #endregion

        /*************************************************************************/
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Transcripts.MasterTableID, fieldName, this.transcriptsID, fieldValue);
        }
        public static string Update(int transcriptsID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Transcripts record = new Transcripts(transcriptsID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "Transcripts.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Transcripts_Process";
                data.AddParam("@Type", "transcripts-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Day", this.Day);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@DemoDaypartCombo", this.DemoDaypartCombo);
                this.transcriptsID = data.NewID();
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

        public void Remove()
        {
            string localFunction = "Transcripts.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "Transcripts_Process";
                data.AddParam("@Type", "transcripts-remove-report");
                data.AddParam("@transcriptsID", this.transcriptsID);
                data.Execute();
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
        /*************************************************************************/
        #endregion




        public class GenerateReport
        {
            /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
            /*  VARIAGBLES */
            /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
            #region
            public int PersonnelID = 0;
            public Personnel Personnel = new Personnel();
            public int StationID = 0;
            public Station Station = new Station();
            public string StartDate = "";
            public string EndDate = "";
            public int TimeOption = 1;
            public string StartTime = "";
            public string EndTime = "";
            public string TalentScheduleList = "";

            public bool Monday = true;
            public bool Tuesday = true;
            public bool Wednesday = true;
            public bool Thursday = true;
            public bool Friday = true;
            public bool Saturday = true;
            public bool Sunday = true;
            
            

            public Transcripts.GenerateReport.Options[] OptionList = new Options[0];

            public bool ProcessSuccess = true;
            public string ProcessMessage = "";
            #endregion

            public GenerateReport()
            {

            }
            public static string FromWebForm()
            {
                GenerateReport report = new GenerateReport();
                report.PersonnelID = CMM.Functions.FormDataNumber("UserID");

                report.StartDate = CMM.Functions.cmm_date(CMM.Functions.FormData("StartDate"));
                report.EndDate = CMM.Functions.cmm_date(CMM.Functions.FormData("EndDate"));
                report.TimeOption = CMM.Functions.FormDataNumber("TimeOption");
                report.StartTime = CMM.Functions.cmm_time(CMM.Functions.FormData("StartTime"));
                report.EndTime = CMM.Functions.cmm_time(CMM.Functions.FormData("EndTime"));
                report.TalentScheduleList = CMM.Functions.FormData("TalentShowScheduleID");
                report.StationID = CMM.Functions.FormDataNumber("StationID");

                report.Monday = CMM.Functions.FormDataBool("Monday");
                report.Tuesday = CMM.Functions.FormDataBool("Tuesday");
                report.Wednesday = CMM.Functions.FormDataBool("Wednesday");
                report.Thursday = CMM.Functions.FormDataBool("Thursday");
                report.Friday = CMM.Functions.FormDataBool("Friday");
                report.Saturday = CMM.Functions.FormDataBool("Saturday");
                report.Sunday = CMM.Functions.FormDataBool("Sunday");

                return report.BuildReport();


            }

            public static void KellanReports()
            {
                int personnelID = 39842; ///39842 Kellan
                string todaysDate = Functions.Today();
                int currentMonth = Functions.GetMonthNumber(todaysDate);
                int currentYear = Functions.GetYear(todaysDate);

                string startDate = currentMonth + "/1/" + currentYear;
                startDate = Functions.DateAdd(startDate, "month", -1);
                string endDate = Functions.cmm_lastDayOfMonth(startDate);

                int timeOption = 2;

                bool includeMonday = true;
                bool includeTuesday = true;
                bool includeWednesday = true;
                bool includeThursday = true;
                bool includeFriday= true;
                bool includeSaturday = false;
                bool includeSunday = false;

                string startTime = "6:00";
                string endTime = "10:00";

                string stationList = "KIIS-FM, WHTZ-FM, WKSC-FM, KHKS-FM, KYLD-FM,WWPR-FM, KRRL-FM, WGCI-FM, KQBT-FM, KMEL-FM,WSIX-FM, KNIX-FM, KEEY-FM, WPOC-FM, WKKT-FM,WKTU-FM, KBIG-FM, KDMX-FM, KIOI-FM, KMXP-FM,WLTW-FM, KOST-FM, WLIT-FM, KDGE-FM, KODA-FM,KYSR-FM, KTBZ-FM, WWDC-FM, KTCL-FM, WEND-FM,WBZW-FM, WMIA-FM, WZTU-FM, KZEP-FM, WRUM-FM,WOR-AM, KEIB-AM, KFI-AM, KPRC-AM, KTRH-AM, WBZ-AM, WXKS-AM,\r\nKOA-AM, KFBK-AM, KFBK-FM, KOGO-AM, WLW-AM, KFYI-AM,WAXQ-FM, WCHI-FM, KZPS-FM, WBIG-FM, WZLX-FM,KLAC-AM, KBME-AM, WDAS-AM, KJR-AM, KJR-FM, WINZ-AM, KFXN-FM";
                string[] stationArray = Functions.Split(stationList);

                for (int counter = 0; counter < stationArray.Length; counter++)
                {
                    string stationName = Functions.cmm_cstr(stationArray[counter]);

                    CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationName);

                    if (cmmStation.StationID == 0)
                    {
                        Console.WriteLine("Can't Find Station: " + stationName + " | " + counter);
                    }
                    else
                    {
                        KellanRunReport(personnelID, cmmStation.StationID, timeOption, startDate, endDate, startTime, endTime, includeMonday, includeTuesday, includeWednesday, includeThursday, includeFriday, includeSaturday, includeSunday);
                    }

                }


            }
            public static string KellanRunReport(int personnelID, int stationID, int timeOption, string startDate, string endDate, string startTime, string endTime, bool doMonday, bool doTueesday, bool doWednesday, bool doThursday, bool doFriday, bool doSaturday, bool doSunday)
            {
                GenerateReport report = new GenerateReport();

                report.PersonnelID = personnelID;
                report.StationID = stationID;
                report.TimeOption = timeOption;
                report.StartDate = startDate;
                report.EndDate = endDate;
                report.StartTime = startTime;
                report.EndTime = endTime;
                report.Monday= doMonday;
                report.Tuesday= doTueesday;
                report.Wednesday = doWednesday;
                report.Thursday= doThursday;
                report.Friday = doFriday;
                report.Saturday = doSaturday;
                report.Sunday = doSunday;


                return report.BuildReport();


            }
            public static string DionTest()
            {
                GenerateReport report = new GenerateReport();

                report.PersonnelID = 36353;
                report.StationID = 7561;
                report.TimeOption = 2;
                report.StartDate = "11/02/2026";
                report.EndDate = "11/30/2026";
                report.StartTime = "06:00";
                report.EndTime = "10:00";

                return report.BuildReport();

            }

            public string BuildReport()
            {
                /*************************************/
                /* Load The App */
                /*************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.Transcripts.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                /*************************************/
                /* Validate */
                /*************************************/
                #region

                /*************************************/
                /* Validate - PERSONNEL */
                /*************************************/
                #region
                this.Personnel = new Personnel(this.PersonnelID);
                if (this.Personnel.PersonnelID == 0)
                {
                    this.ProcessSuccess = false;
                    this.ProcessMessage = cmmApp.GetHelpText(4957, false);
                    return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                }
                #endregion

                /*************************************/
                /* Validate - Station */
                /*************************************/
                #region
                this.Station = new Station(this.StationID);
                if (this.Station.StationID == 0)
                {
                    this.ProcessSuccess = false;
                    this.ProcessMessage = cmmApp.GetHelpText(4958, false);
                    return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                }
                #endregion

                /*************************************/
                /* Validate - DATES */
                /*************************************/
                #region
                this.StartDate = CMM.Functions.cmm_date(this.StartDate);
                this.EndDate = CMM.Functions.cmm_date(this.EndDate);

                if (string.IsNullOrEmpty(this.StartDate) || string.IsNullOrEmpty(this.EndDate))
                {
                    this.ProcessSuccess = false;
                    this.ProcessMessage = cmmApp.GetHelpText(4959, false);
                    return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                }

                if (Functions.cmm_date(this.StartDate) == CMM.Functions.cmm_date(this.EndDate))
                {
                    this.ProcessSuccess = false;
                    this.ProcessMessage = cmmApp.GetHelpText(4964, false);
                    return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                }
                #endregion

                /*************************************/
                /* Validate - TIME  - if TIME OPTION 2*/
                /*************************************/
                #region
                if (this.TimeOption == 2)
                {
                    this.StartTime = CMM.Functions.cmm_time(this.StartTime);
                    this.EndTime = CMM.Functions.cmm_time(this.EndTime);

                    if (string.IsNullOrEmpty(this.StartDate) || string.IsNullOrEmpty(this.EndDate))
                    {
                        this.ProcessSuccess = false;
                        this.ProcessMessage = cmmApp.GetHelpText(4960, false);
                        return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                    }
                }
                #endregion

                /*************************************/
                /* Validate - SHOWS  - if TIME OPTION 1 */
                /*************************************/
                #region
                if (this.TimeOption == 1)
                {
                    string[] talentShowArray = Functions.Split(this.TalentScheduleList);

                    int numSchedules = 0;
                    for (int counter = 0; counter < talentShowArray.Length; counter++)
                    {

                        int talentScheduleID = Functions.cmm_cint(talentShowArray[counter]);
                        if (talentScheduleID > 0)
                        {
                            numSchedules++;
                        }
                    }

                    if (numSchedules == 0)
                    {
                        this.ProcessSuccess = false;
                        this.ProcessMessage = cmmApp.GetHelpText(4961, false);
                        return CMM.JSON.jsonWrite(this.ProcessSuccess, this.ProcessMessage);
                    }
                }
                #endregion


                /*************************************/
                /* Build The Options*/
                /*************************************/
                this.BuildOutOptions();


                /*************************************/
                /* Process Options*/
                /*************************************/
                for (int optionCounter = 0; optionCounter < this.OptionList.Length; optionCounter++)
                {
                    CMM.Transcripts.GenerateReport.Options reportOption = this.OptionList[optionCounter];
                    reportOption.ProcessOptions();
                }
                #endregion

                /*************************************/
                /* Build Excel */
                /*************************************/
                CMM.FileDownloadLog fileDownloadLog = Transcripts.Excel.CreateExcelFile(cmmApp, this);






                if (this.ProcessSuccess)
                {
                    /*************************************/
                    /*Send Email */
                    /*************************************/
                    CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 368);
                    cmmEmail.To = this.Personnel.Email;
                    cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[STATION]", this.Station.StationName);
                    cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[START_DATE]", this.StartDate);
                    cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[END_DATE]", this.EndDate);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NAME]", this.Personnel.Name);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[STATION]", this.Station.StationName);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[START_DATE]", this.StartDate);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[END_DATE]", this.EndDate);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[DOWNLOAD_LINK]", fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Transcript Log"));

                    cmmEmail.Send();

                    return CMM.JSON.jsonWrite(true, fileDownloadLog.PersonnelFileDownloadID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Error");
                }
            }
            public void BuildOutOptions()
            {
                if (this.TimeOption == 2) //Specific
                {
                    this.OptionList = new Transcripts.GenerateReport.Options[1];
                    this.OptionList[0] = new Options();
                    this.OptionList[0].StationCalls = this.Station.StationName;
                    this.OptionList[0].StartDate = this.StartDate;
                    this.OptionList[0].EndDate = this.EndDate;
                    this.OptionList[0].StartTime = this.StartTime;
                    this.OptionList[0].EndTime = this.EndTime;

                    this.OptionList[0].Monday = this.Monday;
                    this.OptionList[0].Tuesday = this.Tuesday;
                    this.OptionList[0].Wednesday = this.Wednesday;
                    this.OptionList[0].Thursday = this.Thursday;
                    this.OptionList[0].Friday = this.Friday;
                    this.OptionList[0].Saturday = this.Saturday;
                    this.OptionList[0].Sunday = this.Sunday;

                }

                if (this.TimeOption == 1)
                {
                    string[] talentScheduleArray = Functions.Split(this.TalentScheduleList);

                    int numTalentSchedules = 0;
                    for (int counter = 0; counter < talentScheduleArray.Length; counter++)
                    {
                        int talentScheduleID = Functions.cmm_cint(talentScheduleArray[counter]);
                        if (talentScheduleID > 0)
                        {
                            numTalentSchedules++;
                        }
                    }

                    this.OptionList = new Transcripts.GenerateReport.Options[numTalentSchedules];

                    int arrayIndex = -1;
                    for (int counter = 0; counter < talentScheduleArray.Length; counter++)
                    {
                        int talentScheduleID = Functions.cmm_cint(talentScheduleArray[counter]);
                        if (talentScheduleID > 0)
                        {
                            CMM.TalentShowSchedule talentShowSchedule = new CMM.TalentShowSchedule(talentScheduleID);

                            arrayIndex++;
                            this.OptionList[arrayIndex] = new Options();
                            this.OptionList[arrayIndex].StationCalls = this.Station.StationName;
                            this.OptionList[arrayIndex].StartDate = this.StartDate;
                            this.OptionList[arrayIndex].EndDate = this.EndDate;
                            this.OptionList[arrayIndex].StartTime = talentShowSchedule.StartTime;
                            this.OptionList[arrayIndex].EndTime = talentShowSchedule.EndTime;

                            this.OptionList[arrayIndex].TalentShowSchedule = talentShowSchedule;
                            this.OptionList[arrayIndex].Monday = talentShowSchedule.Monday;
                            this.OptionList[arrayIndex].Tuesday = talentShowSchedule.Tuesday;
                            this.OptionList[arrayIndex].Wednesday = talentShowSchedule.Wednesday;
                            this.OptionList[arrayIndex].Thursday = talentShowSchedule.Thursday;
                            this.OptionList[arrayIndex].Friday = talentShowSchedule.Friday;
                            this.OptionList[arrayIndex].Saturday = talentShowSchedule.Saturday;
                            this.OptionList[arrayIndex].Sunday = talentShowSchedule.Sunday;

                        }
                    }



                }
            }




            public class Options
            {
                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                /*  VARIAGBLES */
                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                #region
                public string StationCalls = "";
                public string StartDate = "";
                public string EndDate = "";
                public string StartTime = "";
                public string EndTime = "";

                public CMM.TalentShowSchedule TalentShowSchedule = new TalentShowSchedule();
                public bool Monday = true;
                public bool Tuesday = true;
                public bool Wednesday = true;
                public bool Thursday = true;
                public bool Friday = true;
                public bool Saturday = true;
                public bool Sunday = true;

                public Transcripts.JsonData[] TheData = null;

                #endregion

                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                /*  CLASS INITIALIZER */
                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                public Options()
                {

                }


                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                /*  CLASS INITIALIZER */
                /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
                public void ProcessOptions()
                {

                    int startHour = Functions.GetHour(this.StartTime);
                    int startMinute = Functions.GetMinute(this.StartTime);
                    int startMonth = Functions.GetMonthNumber(this.StartDate);
                    int startDay = Functions.GetDayOfMonth(this.StartDate);
                    int startYear = Functions.GetYear(this.StartDate);

                    DateTime startDateTime = new DateTime(startYear, startMonth, startDay, startHour, startMinute, 0);
                    string formattedStartTime = startDateTime.ToString("HH:mm");
                    string formattedStartDate = startDateTime.ToString("yyyy-MM-dd");


                    int endHour = Functions.GetHour(this.EndTime);
                    int endMinute = Functions.GetMinute(this.EndTime);
                    int endMonth = Functions.GetMonthNumber(this.EndDate);
                    int endDay = Functions.GetDayOfMonth(this.EndDate);
                    int endYear = Functions.GetYear(this.EndDate);

                    DateTime endDateTime = new DateTime(endYear, endMonth, endDay, endHour, endMinute, 0);
                    string formattedEndTime = endDateTime.ToString("HH:mm");
                    string formattedEndDate = endDateTime.ToString("yyyy-MM-dd");

                    /*********************************************************************************************************************************************************************/
                    // FOR TESTING ...need to configure local account (dionr@iheartmedia.com)
                    // saml2aws configure --idp-account default --idp-provider AzureAD --app-id "166173d4-2eb6-4868-8509-c4b75b724e80" --url "https://account.activedirectory.windowsazure.com" --username "dionr@iheartmedia.com" --mfa Auto --aws-urn "urn:amazon:webservices" --session-duration 3600 --profile default
                    //
                    // Then login
                    // saml2aws login
                    /*********************************************************************************************************************************************************************/


                    var result = MediaMonitors.Transcripts.TranscriptExtractor.Fetch(new ExtractRequest
                    {
                        Station = this.StationCalls,
                        From = formattedStartDate,
                        To = formattedEndDate,
                        TimeOfDayStart = formattedStartTime,
                        TimeOfDayEnd = formattedEndTime
                    });

                    string jsonLine = result.Ndjson;

                    string[] jsonArray = Functions.Split(jsonLine, "line");

                    this.TheData = new JsonData[jsonArray.Length];
                    for (int counter = 0; counter < jsonArray.Length; counter++)
                    {
                        string singleJson = jsonArray[counter];

                        CMM.Transcripts.JsonData validData = new CMM.Transcripts.JsonData();
                        validData = Newtonsoft.Json.JsonConvert.DeserializeObject<CMM.Transcripts.JsonData>(singleJson);

                        this.TheData[counter] = validData;

                        string tempDate = CMM.Functions.cmm_date(validData._source.aired_date_time.lt);

                        int dayOfWeek = Functions.GetDayOfWeekNumber(tempDate);


                        if ((this.Monday) && ( dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_MONDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Tuesday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_TUESDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Wednesday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_WEDNESDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Thursday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_THURSDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Friday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_FRIDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Saturday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_SATURDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }

                        if ((this.Sunday) && (dayOfWeek == CMM.DayOfWeek.DAY_OF_WEEK_SUNDAY))
                        {
                            this.TheData[counter].ValidRecord = true;
                        }
                    }

                    this.TheData = Array.FindAll(this.TheData, x => x.ValidRecord ==true);

                }

                

            }
        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/

        /********************************************************************************************/
        /********************************************************************************************/
        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Transcripts.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.TranscriptAccess, personnel.TranscriptAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }
            public static Station[] FullStationList()
            {
                /*************************************************************************/
                // Get Full Station List
                /*************************************************************************/
                CMM.Station[] fullStationList = CMM.Station.CompleteList();

                /*************************************************************************/
                // Filter out the stations with the HasAvailableTranscripts
                /*************************************************************************/
                fullStationList = Array.FindAll(fullStationList, x => x.HasAvailableTranscripts == true);

                /*************************************************************************/
                // Return the list
                /*************************************************************************/
                return fullStationList;
            }
            public static Station[] StationPermissionList(Personnel personnel, Station[] masterStationList = null)
            {
                /*************************************************************************/
                //first get a list of available stations (all iHM)
                /*************************************************************************/
                if (masterStationList == null)
                {
                    masterStationList = FullStationList();
                }

                /*************************************************************************/
                //now filter out the stations that the user has access to from the list of available stations
                /*************************************************************************/
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(masterStationList, personnel, personnel.TranscriptAllAccess);

                /*************************************************************************/
                //return the list
                /*************************************************************************/
                return filteredStationList;

            }


        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/

        public class JsonData
        {
            public string _id = "";
            public JsonDataSource _source = null;

            public bool ValidRecord = false;

            public JsonData()
            {

            }
            public class JsonDataSource
            {
                public string market = "";
                public string station = "";
                public string time_of_day = "";
                public string day_of_week = "";
                public string body = "";

                public JsonDataAirTime aired_date_time = null;

                public JsonDataSource()
                {

                }

                public class JsonDataAirTime
                {
                    public string lt = "";
                    public string gte = "";

                    public JsonDataAirTime()
                    {

                    }
                }
            }


        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/

        public class Excel
        {
            public Excel() { }

            public static CMM.FileDownloadLog CreateExcelFile(CMM.CriticalMassMediaApp cmmApp, CMM.Transcripts.GenerateReport report)
            {
               
                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";

                folderPath = Globals.ClientSaveAsPath() + report.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                //clean out the folder
                Functions.CleanFilesFromFolder(folderPath, 168); //168hrs = 7 days

                CMM.Station cmmStation = new CMM.Station(report.StationID);
                CMM.Market cmmMarket = new Market(cmmStation.MarketID);
                string startDate = CMM.Functions.cmm_date(report.StartDate);
                startDate = Functions.cmm_replace(startDate, "/", "-");

                string endDate = CMM.Functions.cmm_date(report.EndDate);
                endDate = Functions.cmm_replace(endDate, "/", "-");
                string excelFileName = cmmStation.StationName + "_" + startDate + "_" + endDate + "_DS" + Functions.DateTimeStamp() + ".xlsx";
                string fullPath = folderPath + excelFileName;

                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;
                int worksheetCounter = -1;
                worksheetCounter++;

                cmmExcel.NewWorkSheet(worksheetCounter, "Transcript Logs");
                cmmExcel.FreezePane(1, 0);

                columnIndex = -1; //reset the column index
                rowIndex = -1; //reset the row index

                //header
                rowIndex++;
                #region
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Station", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Market", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Date", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Day Of Week", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Start Date Time\nFull", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "End Date TimeTime\nFull", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Start Time", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "End Time", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Transcript Body", "", 5000);

                #endregion

                //the data loop through each summary recordy
                #region


                //let's loop through each day part
                for (int optionCounter = 0; optionCounter < report.OptionList.Length; optionCounter++)
                {
                    CMM.Transcripts.GenerateReport.Options reportOption = report.OptionList[optionCounter];

                    for (int logCounter = 0; logCounter < reportOption.TheData.Length; logCounter++)
                    {
                        CMM.Transcripts.JsonData jsonData = reportOption.TheData[logCounter];

                        string logDate = CMM.Functions.cmm_date(jsonData._source.aired_date_time.lt);
                        string logStartTime = CMM.Functions.cmm_time(jsonData._source.aired_date_time.gte);
                        string logEndTime = CMM.Functions.cmm_time(jsonData._source.aired_date_time.lt);
                        string bodyText = CMM.Functions.cmm_cstr(jsonData._source.body);
                        int dayOfWeek = Functions.GetDayOfWeekNumber(logDate);
                        string dayOfWeekName = Functions.GetDayOfWeekName(dayOfWeek);

                        int month = Functions.GetMonthNumber(jsonData._source.aired_date_time.lt);
                        int day = Functions.GetDayOfMonth(jsonData._source.aired_date_time.lt);
                        int year = Functions.GetYear(jsonData._source.aired_date_time.lt);

                        int hour = Functions.GetHour(jsonData._source.aired_date_time.lt);
                        int minute = Functions.GetMinute(jsonData._source.aired_date_time.lt);
                        int seconds = Functions.GetSeconds(jsonData._source.aired_date_time.lt);

                        DateTime startDateTime = new DateTime(year, month, day, hour, minute, seconds);
                        string tempStartDate = startDateTime.ToLongTimeString();


                         month = Functions.GetMonthNumber(jsonData._source.aired_date_time.gte);
                         day = Functions.GetDayOfMonth(jsonData._source.aired_date_time.gte);
                         year = Functions.GetYear(jsonData._source.aired_date_time.gte);

                         hour = Functions.GetHour(jsonData._source.aired_date_time.gte);
                         minute = Functions.GetMinute(jsonData._source.aired_date_time.gte);
                         seconds = Functions.GetSeconds(jsonData._source.aired_date_time.gte);

                        DateTime endDateTime = new DateTime(year, month, day, hour, minute, seconds);
                        string tempEndDate = endDateTime.ToLongTimeString();


                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "market");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, logDate, "date");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 110);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, dayOfWeekName, "");
                        cmmExcel.CellAlignment("center");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 140);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, jsonData._source.aired_date_time.gte, "");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, jsonData._source.aired_date_time.lt, "");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);



                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, tempEndDate, "time-format");
                        cmmExcel.CellAlignment("right");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 110);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, tempStartDate, "time-format");
                        cmmExcel.CellAlignment("right");
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 110);


                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, bodyText, "text");
                    }


                }
                #endregion


                cmmExcel.Save();

                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(report.PersonnelID);

                downloadLog.CriticalMassMediaAppID = CMM.Transcripts.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                #endregion


                return downloadLog;
            }
        }
    }
}
