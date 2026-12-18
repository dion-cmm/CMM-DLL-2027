using System;
using System.Data;
using System.IO.Compression;
using static CMM.ExposureReportCategoryArchitecture;
using static CMM.ExposureReportCategoryArchitecture.WeeklySummary;
using static CMM.Reports.JimProjectStatusReport;

namespace CMM
{
    public class ExposureReportCategoryArchitecture
    {
        //Rename to Architecture X-Ray - 12.8/21 - Per Marc Chase

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 165;
        /*************************************************************************/

        public int StationID = 0;
        public int PersonnelID = 0;
        public string TAADate = "";
        public string SpinCountOptions = "";
        public string GSelectorDate = "";
        public int GSelectorServerDatabaseID = 0;
        public SpinCountDayPart[] CustomSpinCountDayPart = new SpinCountDayPart[0];

        public ExposureReportCategoryArchitecture.DayPartResult[] DataResults = null;
        public CMM.Station CMMStation = null;
        public int MediabaseStationID = 0;
        public string TAAImplementationStartDate = "";
        public string TAAImplementationEndDate = "";
        
        public string SongCategoryDate = "";
        public string SongCategoryDate1DayBefore = ""; 

        public string SuggestedCategoryDate = "";

        public CMM.SongStationGSelectorSettting[] SongStationGSelectorList = null;
        public CMM.SongStationGSelectorSettting[] MultipleCategoryList = null;
        public bool ProcessingSuccess = true;
        public string ProcessingMessage = "";
        public CMM.SongCategory[] SongCategoryList = null;
        public CMM.MediabaseAirPlayLogs[] AirplayLog = null;

        public int PersonnelFileDownloadID = 0;

        public bool CreatePreviousWeekReport = false;
        public bool PreviousWeekReportCreated = false;
        public ExposureReportCategoryArchitecture PreviousWeekReport = null;

        public bool ValidRecord = false;
        /*************************************************************************/
        public ExposureReportCategoryArchitecture()
        {

        }
        /*************************************************************************/

        /*************************************************************************/
        public void BuildCustomDayParts()
        {
            string[] customDayParts = Functions.Split(Functions.FormData("CustomDayPart"));
            int numDayParts = 0;

            for (int counter = 0; counter < customDayParts.Length; counter++)
            {
                int customDayPartNumber = Functions.cmm_cint(customDayParts[counter]);
                if (customDayPartNumber > 0)
                {
                    numDayParts++;
                }
            }

            this.CustomSpinCountDayPart = new SpinCountDayPart[numDayParts];
            int recordCounter = -1;

            for (int counter = 0; counter < customDayParts.Length; counter++)
            {
                int customDayPartNumber = Functions.cmm_cint(customDayParts[counter]);
                if (customDayPartNumber > 0)
                {
                    recordCounter++;
                    this.CustomSpinCountDayPart[recordCounter] = new SpinCountDayPart();
                    this.CustomSpinCountDayPart[recordCounter].SpinCountDayPartName = Functions.FormData("CustomDayPartName" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Monday = Functions.FormDataBool("CustomDayPartMonday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Tuesday = Functions.FormDataBool("CustomDayPartTuesday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Wednesday = Functions.FormDataBool("CustomDayPartWednesday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Thursday = Functions.FormDataBool("CustomDayPartThursday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Friday = Functions.FormDataBool("CustomDayPartFriday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Saturday = Functions.FormDataBool("CustomDayPartSaturday" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].Sunday = Functions.FormDataBool("CustomDayPartSunday" + customDayPartNumber);

                    this.CustomSpinCountDayPart[recordCounter].CustomDayPart = true;
                    this.CustomSpinCountDayPart[recordCounter].CustomStartHour = Functions.FormDataNumber("CustomDayPartStartTime" + customDayPartNumber);
                    this.CustomSpinCountDayPart[recordCounter].CustomEndHour = Functions.FormDataNumber("CustomDayPartEndTime" + customDayPartNumber);

                    if (this.CustomSpinCountDayPart[recordCounter].Monday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Tuesday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Wednesday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Thursday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Friday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Saturday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }
                    if (this.CustomSpinCountDayPart[recordCounter].Sunday)
                    {
                        this.CustomSpinCountDayPart[recordCounter].NumDays++;
                    }

                    int startHour = this.CustomSpinCountDayPart[recordCounter].CustomStartHour;
                    int endHour = this.CustomSpinCountDayPart[recordCounter].CustomEndHour;
                    if (endHour == 0)
                    {
                        endHour = 24;
                    }
                    int hourDifference = endHour - startHour;
                    this.CustomSpinCountDayPart[recordCounter].NumHours = hourDifference;

                }
            }

        }
        public static string GetSuggestedCategoryDate(int stationID, string taaDate)
        {
            CMM.Station cmmStation = new Station(stationID);
            
            string taaImplementationStartDate = CMM.ExposureReportWeb.GetImplementationStartDate(cmmStation, taaDate);

            //becausxe this runs every morning, the thought would be 
            string songCategoryDate = Functions.DateAdd(taaImplementationStartDate, "d", 0);

            return songCategoryDate;
        }
        public void CreateReport(bool weeklyReport = false, string reportDate = "", bool createExcel = true)
        {
            WeekOverWeek[] weekOverWeekList = new WeekOverWeek[0];

            //do validation
            #region
            if (this.StationID == 0)
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select a station";
                return;
            }

            this.CMMStation = new Station(this.StationID);

            if ((string.IsNullOrEmpty(this.TAADate)) && (this.CMMStation.HasTAAScore))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select a TAA Date";
                return;
            }

            if (!this.CMMStation.HasTAAScore)
            {
                this.TAADate = this.SongCategoryDate;
            }

            if (string.IsNullOrEmpty(this.SpinCountOptions))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select at least one Day Part option";
                return;
            }

            //get the primary database
            //new version 10.1.25
            CMM.CMMGSelectorServerStation primaryDatabase = new CMM.CMMGSelectorServerStation(this.CMMStation.GSelectorServerDatabaseID);
            this.GSelectorServerDatabaseID = primaryDatabase.GSelectorServerDatabaseID;

            this.CMMStation.FormatInformation = new Format(this.CMMStation.FormatID);

            this.MediabaseStationID = CMMStation.MediabaseStationID;
            if (this.MediabaseStationID == 0)
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Mediabase Station";
                return;
            }

           //if there isn't an implementation date, then create one
            if (string.IsNullOrEmpty(this.TAAImplementationStartDate))
            {
                this.TAAImplementationStartDate = CMM.ExposureReportWeb.GetImplementationStartDate(this.CMMStation, this.TAADate);
                this.TAAImplementationEndDate = CMM.ExposureReportWeb.GetImplementationEndDate(this.TAAImplementationStartDate);
            }

            if (string.IsNullOrEmpty(this.TAAImplementationStartDate))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Implementation Start Date";
                return;
            }

            if (string.IsNullOrEmpty(this.TAAImplementationEndDate))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Implementation End Date";
                return;
            }


            //get the suggested date
            if (string.IsNullOrEmpty(this.SuggestedCategoryDate))
            {
                string suggestedDate = CMM.ExposureReportCategoryArchitecture.GetSuggestedCategoryDate(this.StationID, this.TAADate);
                this.SuggestedCategoryDate = suggestedDate;
            }

            //song categpry date
            this.SongCategoryDate = Functions.cmm_date(this.SongCategoryDate);
            if (string.IsNullOrEmpty(this.SongCategoryDate))
            {
                this.SongCategoryDate = this.SuggestedCategoryDate;
            }
            #endregion

            //get the play logs w/ Song Information
            this.AirplayLog = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(this.MediabaseStationID, this.TAAImplementationStartDate, this.TAAImplementationEndDate, true);

            //get a list of the song categories
            this.SongCategoryList = SongCategory.List();

            //get the list of song categories for that date and and add the show order
            if (this.SongCategoryDate == "01/01/00")
            {
                this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.ListMostRecentByStationDatabase(this.GSelectorServerDatabaseID); 
                this.SongCategoryDate = Functions.cmm_date(SongStationGSelectorSettting.GetMostRecentDate(this.GSelectorServerDatabaseID));
            }
            else
            {
                this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.ListByLogDateByStationDatabase(this.GSelectorServerDatabaseID, this.SongCategoryDate);               
            }

            this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.RemoveDuplicateSongs(this.SongStationGSelectorList);

            this.SongCategoryDate1DayBefore = Functions.DateAdd(this.SongCategoryDate, "d", -1);


            this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.RemoveDuplicateHolds(this.SongStationGSelectorList);
            this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.AddShowOrder(this.SongStationGSelectorList, this.SongCategoryList);
            this.MultipleCategoryList = CMM.SongStationGSelectorSettting.GetMultipleCategoryList(this.GSelectorServerDatabaseID, this.SongCategoryDate);

            int dataResultsCount = 0;
            string[] spinCountDayPartArray = Functions.Split(this.SpinCountOptions);
            dataResultsCount = spinCountDayPartArray.Length;
            dataResultsCount += this.CustomSpinCountDayPart.Length;

            this.DataResults = new DayPartResult[dataResultsCount];

            //tag the categoryies
            this.TagCategories();

            //tag the TAA Scores
            //get a list of all the TAA Scores for that date
            CMM.TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(this.StationID, this.TAADate);
            this.TagTAAScore(taaScoreList);

            int dataResultsCounter = -1;

            for (int spinCounter = 0; spinCounter < spinCountDayPartArray.Length; spinCounter++)
            {
                dataResultsCounter++;

                int spinCountDayPartID = Functions.cmm_cint(spinCountDayPartArray[spinCounter]);
                SpinCountDayPart spinCountDayPart = SpinCountDayPart.GetSpinCount(spinCountDayPartID);

                this.DataResults[dataResultsCounter] = new DayPartResult();
                this.DataResults[dataResultsCounter].SpinCountDayPart = spinCountDayPart;

                string dayOfWeekString = spinCountDayPart.GetDayOfWeekString();

                CMM.MediabaseAirPlayLogs[] filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayOfWeek(this.AirplayLog, dayOfWeekString);

                
                filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayPart(filteredList, spinCountDayPart);

                this.DataResults[dataResultsCounter].SumnmaryResults = CMM.ExposureReportCategoryArchitecture.DayPartResult.SummaryResultsbyDayPart(spinCountDayPart, filteredList);

                ComputeTotalCategorySongs(this.DataResults[dataResultsCounter].SumnmaryResults, this.SongStationGSelectorList);
            }

            //now do custom
            for (int customSpinCounter = 0; customSpinCounter < this.CustomSpinCountDayPart.Length; customSpinCounter++)
            {
                dataResultsCounter++;

                SpinCountDayPart spinCountDayPart = this.CustomSpinCountDayPart[customSpinCounter];

                this.DataResults[dataResultsCounter] = new DayPartResult();
                this.DataResults[dataResultsCounter].SpinCountDayPart = spinCountDayPart;

                string dayOfWeekString = spinCountDayPart.GetDayOfWeekString();

                CMM.MediabaseAirPlayLogs[] filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayOfWeek(this.AirplayLog, dayOfWeekString);


                filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayPart(filteredList, spinCountDayPart);

                this.DataResults[dataResultsCounter].SumnmaryResults = CMM.ExposureReportCategoryArchitecture.DayPartResult.SummaryResultsbyDayPart(spinCountDayPart, filteredList);

                ComputeTotalCategorySongs(this.DataResults[dataResultsCounter].SumnmaryResults, this.SongStationGSelectorList);
            }

            //if there isn't a TAA Score
            if (!this.CMMStation.HasTAAScore)
            {
                this.TAADate = "N/A";
            }

            if (this.CreatePreviousWeekReport)
            {
                ExposureReportCategoryArchitecture previousWeekReport = new ExposureReportCategoryArchitecture();
                previousWeekReport.PersonnelID = this.PersonnelID;
                previousWeekReport.StationID = this.StationID;

                if (this.TAADate != "N/A")
                {
                    previousWeekReport.TAADate = Functions.DateAdd(this.TAADate, "d", -7);
                }
                previousWeekReport.SpinCountOptions = this.SpinCountOptions;
                previousWeekReport.SongCategoryDate = this.SongCategoryDate;
                previousWeekReport.GSelectorServerDatabaseID = this.GSelectorServerDatabaseID;
                previousWeekReport.CreateReport(false, "",false);
                this.PreviousWeekReport = previousWeekReport;
                this.PreviousWeekReportCreated = true;
            }
           

            if (createExcel)
            {
                CMM.FileDownloadLog downloadLog = Excel.CreateExcelFile(this, weeklyReport, reportDate);
                PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
            }

        }

        public void CreateSinglySummaryReport()
        {

            //do validation
            #region
            if (this.StationID == 0)
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select a station";
                return;
            }

            this.CMMStation = new Station(this.StationID);

            if ((string.IsNullOrEmpty(this.TAADate)) && (this.CMMStation.HasTAAScore))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select a TAA Date";
                return;
            }

            if (!this.CMMStation.HasTAAScore)
            {
                this.TAADate = this.SongCategoryDate;
            }

            if (string.IsNullOrEmpty(this.SpinCountOptions))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Please select at least one Day Part option";
                return;
            }

            //get the primary database
            //new version  10.1.25
            CMM.CMMGSelectorServerStation primaryDatabase = new CMM.CMMGSelectorServerStation(this.CMMStation.GSelectorServerDatabaseID);
            this.GSelectorServerDatabaseID = primaryDatabase.GSelectorServerDatabaseID;

            this.CMMStation.FormatInformation = new Format(this.CMMStation.FormatID);

            this.MediabaseStationID = CMMStation.MediabaseStationID;
            if (this.MediabaseStationID == 0)
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Mediabase Station";
                return;
            }

            //if there isn't an implementation date, then create one
            if (string.IsNullOrEmpty(this.TAAImplementationStartDate))
            {
                this.TAAImplementationStartDate = CMM.ExposureReportWeb.GetImplementationStartDate(this.CMMStation, this.TAADate);
                this.TAAImplementationEndDate = CMM.ExposureReportWeb.GetImplementationEndDate(this.TAAImplementationStartDate);
            }

            if (string.IsNullOrEmpty(this.TAAImplementationStartDate))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Implementation Start Date";
                return;
            }

            if (string.IsNullOrEmpty(this.TAAImplementationEndDate))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Couldn't find Implementation End Date";
                return;
            }


            //get the suggested date
            if (string.IsNullOrEmpty(this.SuggestedCategoryDate))
            {
                string suggestedDate = CMM.ExposureReportCategoryArchitecture.GetSuggestedCategoryDate(this.StationID, this.TAADate);
                this.SuggestedCategoryDate = suggestedDate;
            }

            //song categpry date
            this.SongCategoryDate = Functions.cmm_date(this.SongCategoryDate);
            if (string.IsNullOrEmpty(this.SongCategoryDate))
            {
                this.ProcessingSuccess = false;
                this.ProcessingMessage = "Select a Category Date";
                return;
            }
            #endregion

            //get the play logs w/ Song Information
            this.AirplayLog = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(this.MediabaseStationID, this.TAAImplementationStartDate, this.TAAImplementationEndDate, true);

            //get a list of the song categories
            this.SongCategoryList = SongCategory.List();

            //get the list of song categories for that date and and add the show order
            if (this.SongCategoryDate == "01/01/00")
            {
                this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.ListMostRecentByStationDatabase(this.GSelectorServerDatabaseID); ;
                this.SongCategoryDate = Functions.cmm_date(SongStationGSelectorSettting.GetMostRecentDate(this.GSelectorServerDatabaseID));
            }
            else
            {
                this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.ListByLogDateByStationDatabase(this.GSelectorServerDatabaseID, this.SongCategoryDate);
            }

            this.SongCategoryDate1DayBefore = Functions.DateAdd(this.SongCategoryDate, "d", -1);


            this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.RemoveDuplicateHolds(this.SongStationGSelectorList);
            this.SongStationGSelectorList = CMM.SongStationGSelectorSettting.AddShowOrder(this.SongStationGSelectorList, this.SongCategoryList);
            this.MultipleCategoryList = CMM.SongStationGSelectorSettting.GetMultipleCategoryList(this.GSelectorServerDatabaseID, this.SongCategoryDate);

            int dataResultsCount = 0;
            string[] spinCountDayPartArray = Functions.Split(this.SpinCountOptions);
            dataResultsCount = spinCountDayPartArray.Length;
            dataResultsCount += this.CustomSpinCountDayPart.Length;

            this.DataResults = new DayPartResult[dataResultsCount];

            //tag the categoryies
            this.TagCategories();

            //tag the TAA Scores
            //get a list of all the TAA Scores for that date
            CMM.TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(this.StationID, this.TAADate);
            this.TagTAAScore(taaScoreList);

            int dataResultsCounter = -1;

            for (int spinCounter = 0; spinCounter < spinCountDayPartArray.Length; spinCounter++)
            {
                dataResultsCounter++;

                int spinCountDayPartID = Functions.cmm_cint(spinCountDayPartArray[spinCounter]);
                SpinCountDayPart spinCountDayPart = SpinCountDayPart.GetSpinCount(spinCountDayPartID);

                this.DataResults[dataResultsCounter] = new DayPartResult();
                this.DataResults[dataResultsCounter].SpinCountDayPart = spinCountDayPart;

                string dayOfWeekString = spinCountDayPart.GetDayOfWeekString();

                CMM.MediabaseAirPlayLogs[] filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayOfWeek(this.AirplayLog, dayOfWeekString);


                filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayPart(filteredList, spinCountDayPart);

                this.DataResults[dataResultsCounter].SumnmaryResults = CMM.ExposureReportCategoryArchitecture.DayPartResult.SummaryResultsbyDayPart(spinCountDayPart, filteredList);

                ComputeTotalCategorySongs(this.DataResults[dataResultsCounter].SumnmaryResults, this.SongStationGSelectorList);
            }

            //now do custom
            for (int customSpinCounter = 0; customSpinCounter < this.CustomSpinCountDayPart.Length; customSpinCounter++)
            {
                dataResultsCounter++;

                SpinCountDayPart spinCountDayPart = this.CustomSpinCountDayPart[customSpinCounter];

                this.DataResults[dataResultsCounter] = new DayPartResult();
                this.DataResults[dataResultsCounter].SpinCountDayPart = spinCountDayPart;

                string dayOfWeekString = spinCountDayPart.GetDayOfWeekString();

                CMM.MediabaseAirPlayLogs[] filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayOfWeek(this.AirplayLog, dayOfWeekString);


                filteredList = CMM.ExposureReportCategoryArchitecture.DayPartResult.FilterByDayPart(filteredList, spinCountDayPart);

                this.DataResults[dataResultsCounter].SumnmaryResults = CMM.ExposureReportCategoryArchitecture.DayPartResult.SummaryResultsbyDayPart(spinCountDayPart, filteredList);

                ComputeTotalCategorySongs(this.DataResults[dataResultsCounter].SumnmaryResults, this.SongStationGSelectorList);
            }

            //if there isn't a TAA Score
            if (!this.CMMStation.HasTAAScore)
            {
                this.TAADate = "N/A";
            }
        }

        public static void ComputeTotalCategorySongs(DayPartResult[] dayPartResultList, CMM.SongStationGSelectorSettting[] songCategoryList)
        {
            for (int dayPartCounter = 0; dayPartCounter < dayPartResultList.Length; dayPartCounter++)
            {
                DayPartResult dayPartResult = dayPartResultList[dayPartCounter];

                string findCategory = dayPartResult.Category;
                if (findCategory == "N/A")
                {
                    findCategory = "";
                }
                SongStationGSelectorSettting[] filteredList  = Array.FindAll(songCategoryList, x => x.GSelectorCategory == findCategory);
                dayPartResult.TotalSongsInCategory = filteredList.Length;

            }

        }

        public static void CreateTestReport()
        {
            CMM.ExposureReportCategoryArchitecture exposureResults = new CMM.ExposureReportCategoryArchitecture();

            exposureResults.PersonnelID = 36353;
            exposureResults.StationID = 10997;
            exposureResults.TAADate = "10/2/23";
            exposureResults.SpinCountOptions = "1,10";
    //        exposureResults.CreatePreviousWeekReport = true;

            exposureResults.CreateReport();
        }
        /*************************************************************************/


        public static CMM.DropDownData[] SetDefaultCategoryDate(DropDownData[] dropDownList, string suggestedDate)
        {
            //convert to date
            suggestedDate = Functions.cmm_date(suggestedDate);

            //if there is no suggested date, then return
            if (string.IsNullOrEmpty(suggestedDate))
            {
                return dropDownList;
            }

            //loop through and find the exact date
            bool dateFound = false;
            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
                DropDownData dropDownData = dropDownList[counter];

                string dropDownDate = Functions.cmm_date(dropDownData.DropDownValue);

                if (!string.IsNullOrEmpty(dropDownDate))
                {
                    if (dropDownDate != "01/01/00")
                    {
                        //if we found moondays date
                        if (dropDownDate == suggestedDate)
                        {
                            dropDownData.DefaultValue = true;
                            dateFound = true;
                            break;
                        }                         
                    }                    
                }                
            }

            for (int dayCounter = 0; dayCounter <= 7; dayCounter++)
            {
                //if we found a date, we don't need to go further
                if (dateFound)
                {
                    break;
                }
                for (int counter = 0; counter < dropDownList.Length; counter++)
                {
                    //if we found a date, we don't need to go further for this round
                    if (dateFound)
                    {
                        break;
                    }

                    DropDownData dropDownData = dropDownList[counter];
                    string dropDownDate = Functions.cmm_date(dropDownData.DropDownValue);

                    if (!string.IsNullOrEmpty(dropDownDate))
                    {
                        //if we found the date
                        if (dropDownDate != "01/01/00")
                        {                           
                            int dateDiff = Functions.cmm_dateDiff(dropDownDate, suggestedDate);
                            if (dateDiff == dayCounter)
                            {
                                dropDownData.DefaultValue = true;
                                dateFound = true;
                                break;
                            }
                        }
                    }
                }
            }
            

            return dropDownList;
        }

        public void TagCategories()
        {

            for (int counter = 0; counter < this.AirplayLog.Length; counter++)
            {
                CMM.MediabaseAirPlayLogs airPlayLog = this.AirplayLog[counter];

                for  (int categoryCounter = 0; categoryCounter < this.SongStationGSelectorList.Length; categoryCounter++)
                {
                    CMM.SongStationGSelectorSettting songStationGSelector = this.SongStationGSelectorList[categoryCounter];

                    if (airPlayLog.MediabaseSongID == songStationGSelector.MediabaseSongID)
                    {
                        if (!string.IsNullOrEmpty(songStationGSelector.GSelectorCategory))
                        {
                            airPlayLog.Category = songStationGSelector.GSelectorCategory;
                            songStationGSelector.ValidRecord = true;
                            break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(airPlayLog.Category))
                {
                    airPlayLog.Category = "N/A";
                }
            }
        }

        public static ExposureReportCategoryArchitecture.DayPartResult FindPreviousWeekDayPartResult(ExposureReportCategoryArchitecture previousWeekReport, CMM.ExposureReportCategoryArchitecture.DayPartResult currentDayPartResult, CMM.ExposureReportCategoryArchitecture.DayPartResult summaryResult)
        {
            ExposureReportCategoryArchitecture.DayPartResult previousDayPart = new DayPartResult();

            for (int dayPartCounter = 0; dayPartCounter < previousWeekReport.DataResults.Length; dayPartCounter++)
            {
                CMM.ExposureReportCategoryArchitecture.DayPartResult previousDayPartResult = previousWeekReport.DataResults[dayPartCounter];

                if (previousDayPartResult.SpinCountDayPart.SpinCountDayPartID == currentDayPartResult.SpinCountDayPart.SpinCountDayPartID)
                {
                    SpinCountDayPart spinCountDayPart = previousDayPartResult.SpinCountDayPart;
                    for (int dataCounter = 0; dataCounter < previousDayPartResult.SumnmaryResults.Length; dataCounter++)
                    {
                        CMM.ExposureReportCategoryArchitecture.DayPartResult previousSummaryResult = previousDayPartResult.SumnmaryResults[dataCounter];

                        if (previousSummaryResult.Category == summaryResult.Category)
                        {
                            return previousSummaryResult;                           
                        }
                    }
                }
            }
                

            return previousDayPart;
        }
        public string WriteSuggestedDate(bool htmlVersion = true)
        {
            string writeSuggestedDate = "";
            int criticalMassMediaAppID = 165;
            CMM.CriticalMassMediaApp cmmApp = null;
            cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //new version 11.18.22
            if (htmlVersion)
            {
                writeSuggestedDate = cmmApp.GetHelpText(2796, false);
            }
            else
            {
                writeSuggestedDate = cmmApp.GetHelpText(2811, false);

            }


            return writeSuggestedDate;
        }
        public void TagTAAScore(TAAScore[] tasScoreList)
        {
            for (int counter = 0; counter < this.AirplayLog.Length; counter++)
            {
                CMM.MediabaseAirPlayLogs airPlayLog = this.AirplayLog[counter];

                for (int taaCounter = 0; taaCounter < tasScoreList.Length; taaCounter++)
                {
                    CMM.TAAScore taaScore = tasScoreList[taaCounter];

                    if (airPlayLog.MediabaseSongID == taaScore.MediabaseSongID)
                    {
                        airPlayLog.TAAScore = taaScore.Score;
                        break;
                    }

                }
            }
        }
        public static ExposureReportCategoryArchitecture.DayPartResult[] GetResults(int stationID, string taaDate, string startDate, string endDate)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ExposureReportCategoryArchitecture.DayPartResult[] theList = null;
            int counter = 0;
            string localFunction = "ExposureReportCategoryArchitecture.GetResults()";

            endDate = Functions.DateAdd(endDate, "d",1); //this ill get the next date, sine monitore reports are always 1159pm of end date;
            
            try
            {

                data.StoredProcedure = "ExposureReportCategoryArchitecture_Process";
                data.AddParam("@Type", "exposure-report-category-architecture-results");
                data.AddParam("@StationID", stationID);
                data.AddParam("@TAADate", taaDate);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                theList = new ExposureReportCategoryArchitecture.DayPartResult[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ExposureReportCategoryArchitecture.DayPartResult();
                    theList[counter].LoadRecord(row);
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

            return theList;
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

        public static string DaypartCreate()
        {
            string dayPartName = Functions.FormData("DayPartName");
            bool monday = Functions.FormDataBool("Monday");
            bool tuesday = Functions.FormDataBool("Tuesday");
            bool wednesday = Functions.FormDataBool("Wednesday");
            bool thursday = Functions.FormDataBool("Thursday");
            bool friday = Functions.FormDataBool("Friday");
            bool saturday = Functions.FormDataBool("Saturday");
            bool sunday = Functions.FormDataBool("Sunday");

            int startTime = Functions.FormDataNumber("StartTime");
            int endTime = Functions.FormDataNumber("EndTime");

            if (string.IsNullOrEmpty(dayPartName))
            {
                return JSON.jsonWrite(false, "Enter name for Daypart");
            }
            if ((!monday) && (!tuesday) && (!wednesday) && (!thursday) && (!friday) && (!saturday) && (!sunday))
            {
                return JSON.jsonWrite(false, "Need to select at one day of week option");

            }

            if (startTime == endTime)
            {
                return JSON.jsonWrite(false, "Start and End time can't be the same");
            }

            return JSON.jsonWrite(true, "success");
        }
        public static string Serialize(CMM.ExposureReportCategoryArchitecture[] weeklySummaryList, bool writeFile = false)
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(weeklySummaryList);

            return json;
        }
        public static CMM.ExposureReportCategoryArchitecture Deserialize(string json)
        {
            CMM.ExposureReportCategoryArchitecture exposureReportWeb =Newtonsoft.Json.JsonConvert.DeserializeObject<ExposureReportCategoryArchitecture>(json);

            return exposureReportWeb;
        }
        /*************************************************************************/
        /*                          ACCESS                                       */
        /*************************************************************************/
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportCategoryArchitecture.CriticalMassMediaAppID);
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

            if (personnel.CategoryArchitectureExposureReportAccess)
            {
                return true;
            }

            if (personnel.CategoryArchitectureExposureReportAllAccess)
            {
                return true;
            }
            #endregion
            return false;

        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "ExposureReporCategoryArch.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ExposureReportCategoryArchitecture_Process";
                data.AddParam("@Type", "exposure-report-category-architecture-available-stations");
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
                productStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.CategoryArchitectureExposureReportAllAccess);
            }

            //
            CMM.CMMGSelectorServerStation[] primaryStationLists = CMM.CMMGSelectorServerStation.ListOfPrimaryDatabases();
            for (int stationCounter = 0; stationCounter < productStationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = productStationList[stationCounter];
                cmmStation.ValidRecord = false;

                CMM.CMMGSelectorServerStation gSelectorServer = CMM.CMMGSelectorServerStation.Find(primaryStationLists, cmmStation.GSelectorServerDatabaseID);
                if (gSelectorServer.GSelectorServerDatabaseID > 0)
                {
                    cmmStation.ValidRecord = true;
                }
            }

            productStationList = Array.FindAll(productStationList, x => x.ValidRecord == true);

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
        
        public class WeeklySummary
        {
            /*************************************************************************/
            public const int CriticalMassMediaAppID = 184;
            /*************************************************************************/           

            #region
            /**************************************************************************/
            public static string DefaultSpinCountDayPartList()
            {
                CMM.SpinCountDayPart[] dayPartList = CMM.SpinCountDayPart.List();
                dayPartList = Array.FindAll(dayPartList, x => x.DefaultExposureCategoryArchitectureWeeklyReport == true);

                string theList = "";

                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    CMM.SpinCountDayPart spinCountDayPart = dayPartList[counter];

                    if (!string.IsNullOrEmpty(theList))
                    {
                        theList += ",";
                    }

                    theList += spinCountDayPart.SpinCountDayPartID;
                }
                return theList;
            }
            public static void BuildWeeklySummary(string mondayDate = "", bool demoTesting = false, int formatID = 0)
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(WeeklySummary.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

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
                //Clean Files
                /*******************************************************************************/
                CleanFiles.RunProcess();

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
                //Get list of stations (all)
                CMM.Station[] stationList = CMM.ExposureReportCategoryArchitecture.StationPermissionList(personnel, true);

                //if format passed in, then only do those formats (3.14.23)
                if (formatID > 0)
                {
                    stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
                }
                #endregion

                //get the defaults that we want to use
                string dayPartSpinCountLIst = DefaultSpinCountDayPartList();

                WeekOverWeek[] weekOverWeekList = new WeekOverWeek[0];

                /*******************************************************************************/
                //loop throu the stations
                /*******************************************************************************/
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    /*******************************************************************************/
                    //Get Reference to the station and assign it to the format summary
                    /*******************************************************************************/
                    CMM.Station cmmStation = stationList[stationCounter];

                    Console.WriteLine("Station: " + (stationCounter + 1) + " of " + stationList.Length + " | " + cmmStation.StationName);

                    if (((stationCounter <= 10) && (demoTesting)) || (!demoTesting))
                    {
                        #region
                        /*******************************************************************************/
                        //update the log to track the stations
                        /*******************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage = "Station " + stationCounter + " of " + (stationList.Length - 1) + "; " + cmmStation.StationName;
                        cmmProcessingApp.UpdateProcessingLog();

                        //new version 10.1.25
                        CMM.CMMGSelectorServerStation primaryDatabase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);
                        int gSelectorServerDatabaseID = primaryDatabase.GSelectorServerDatabaseID;

                        string taaDate = CMM.ExposureReportCategoryArchitecture.GetMostRecentValidTAADate(cmmStation.StationID);
                        string suggestedDate = "";
                        //now try and find the cateogry date
                        if (!string.IsNullOrEmpty(taaDate))
                        {
                            suggestedDate = CMM.ExposureReportCategoryArchitecture.GetSuggestedCategoryDate(cmmStation.StationID, taaDate);
                        }
                        if (string.IsNullOrEmpty(suggestedDate))
                        {
                            suggestedDate = "N/A";
                        }

                        CMM.DropDownData[] dateDropDownList = CMM.SongStationGSelectorSettting.AvailableDateListByGSelectorServerDatabaseDropDownList(gSelectorServerDatabaseID);
                        dateDropDownList = CMM.ExposureReportCategoryArchitecture.SetDefaultCategoryDate(dateDropDownList, suggestedDate);

                        CMM.ExposureReportCategoryArchitecture exposureResults = new ExposureReportCategoryArchitecture();
                        exposureResults.PersonnelID = 0;
                        exposureResults.StationID = cmmStation.StationID;
                        exposureResults.TAADate = taaDate;
                        exposureResults.SpinCountOptions = dayPartSpinCountLIst;
                        exposureResults.CreatePreviousWeekReport = true;
                        exposureResults.CreateReport(true, mondayDate);

                        if (exposureResults.DataResults != null) //3.1.26
                        {
                            for (int dayPartCounter = 0; dayPartCounter < exposureResults.DataResults.Length; dayPartCounter++)
                            {
                                CMM.ExposureReportCategoryArchitecture.DayPartResult dayPartResult = exposureResults.DataResults[dayPartCounter];
                                SpinCountDayPart spinCountDayPart = dayPartResult.SpinCountDayPart;

                                for (int dataCounter = 0; dataCounter < dayPartResult.SumnmaryResults.Length; dataCounter++)
                                {
                                    CMM.ExposureReportCategoryArchitecture.DayPartResult summaryResult = dayPartResult.SumnmaryResults[dataCounter];

                                    string category = summaryResult.Category;
                                    double currentPercentExposure = 0;
                                    double previousPercentExposure = 0;
                                    double percentDifference = 0;

                                    bool addRecord = false;
                                    if (exposureResults.PreviousWeekReportCreated)
                                    {
                                        CMM.ExposureReportCategoryArchitecture.DayPartResult previousSummaryResult = ExposureReportCategoryArchitecture.FindPreviousWeekDayPartResult(exposureResults.PreviousWeekReport, dayPartResult, summaryResult);

                                        currentPercentExposure = summaryResult.CalculatedPercentage;
                                        previousPercentExposure = previousSummaryResult.CalculatedPercentage;
                                        percentDifference = currentPercentExposure - previousPercentExposure;

                                        double absPercentDifference = 0;
                                        if (percentDifference < 0)
                                        {
                                            absPercentDifference = percentDifference * -1;
                                        }
                                        else
                                        {
                                            absPercentDifference = percentDifference;
                                        }

                                        absPercentDifference = absPercentDifference * 100;
                                        if (absPercentDifference >= 3)
                                        {
                                            addRecord = true;
                                        }
                                    }

                                    if (addRecord)
                                    {
                                        Array.Resize(ref weekOverWeekList, weekOverWeekList.Length + 1);
                                        int newIndex = weekOverWeekList.Length - 1;
                                        weekOverWeekList[newIndex] = new WeekOverWeek();

                                        weekOverWeekList[newIndex].Category = category;
                                        weekOverWeekList[newIndex].exposureDifference = percentDifference;
                                        weekOverWeekList[newIndex].currentWeekExposure = currentPercentExposure;
                                        weekOverWeekList[newIndex].previousWeekExposurre = previousPercentExposure;
                                        weekOverWeekList[newIndex].SpinCountDayPart = dayPartResult.SpinCountDayPart;
                                        weekOverWeekList[newIndex].CMMStationID = cmmStation.StationID;
                                    }
                                }

                            }
                        }
                        #endregion
                    }
                }


                SendWeekOverWeekEmail(weekOverWeekList, mondayDate);


                /*******************************************************************************/
                //now send out weekly emails 
                /*******************************************************************************/
                SendWeeklyPersonnelEmail(mondayDate, demoTesting);



                /*******************************************************************************/
                //Close the processing log
                /*******************************************************************************/
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

            }

            public static void BuildSingleSummary(string mondayDate = "", bool demoTesting = false)
            {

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
                //Get list of stations (all)
                CMM.Station[] stationList = CMM.ExposureReportCategoryArchitecture.StationPermissionList(personnel, true);
                #endregion

                //get the defaults that we want to use
                string dayPartSpinCountLIst = DefaultSpinCountDayPartList();

                CMM.ExposureReportCategoryArchitecture[] reportList = new ExposureReportCategoryArchitecture[stationList.Length];
                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    reportList[counter] = new ExposureReportCategoryArchitecture();
                    reportList[counter].ValidRecord = false;
                }

                /*******************************************************************************/
                //loop throu the stations
                /*******************************************************************************/
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    /*******************************************************************************/
                    //Get Reference to the station and assign it to the format summary
                    /*******************************************************************************/
                    CMM.Station cmmStation = stationList[stationCounter];
                    if (((stationCounter <= 2) && (demoTesting)) || (!demoTesting))
                    {

                        #region
                        //new version
                        CMM.CMMGSelectorServerStation primaryDatabase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);
                        int gSelectorServerDatabaseID = primaryDatabase.GSelectorServerDatabaseID;

                        string taaDate = CMM.ExposureReportCategoryArchitecture.GetMostRecentValidTAADate(cmmStation.StationID);
                        string suggestedDate = "";
                        //now try and find the cateogry date
                        if (!string.IsNullOrEmpty(taaDate))
                        {
                            suggestedDate = CMM.ExposureReportCategoryArchitecture.GetSuggestedCategoryDate(cmmStation.StationID, taaDate);
                        }
                        if (string.IsNullOrEmpty(suggestedDate))
                        {
                            suggestedDate = "N/A";
                        }

                        CMM.DropDownData[] dateDropDownList = CMM.SongStationGSelectorSettting.AvailableDateListByGSelectorServerDatabaseDropDownList(gSelectorServerDatabaseID);
                        dateDropDownList = CMM.ExposureReportCategoryArchitecture.SetDefaultCategoryDate(dateDropDownList, suggestedDate);

                        string categoryDate = "";

                        for (int dropDownCounter = 0; dropDownCounter < dateDropDownList.Length; dropDownCounter++)
                        {
                            CMM.DropDownData dropDownData = dateDropDownList[dropDownCounter];

                            if (string.IsNullOrEmpty(categoryDate))
                            {
                                categoryDate = dropDownData.DropDownValue;

                            }

                            if (dropDownData.DefaultValue)
                            {
                                categoryDate = dropDownData.DropDownValue;
                                break;

                            }
                        }

                        if (!string.IsNullOrEmpty(categoryDate))
                        {
                            CMM.ExposureReportCategoryArchitecture exposureResults = new ExposureReportCategoryArchitecture();
                            exposureResults.PersonnelID = 0;
                            exposureResults.StationID = cmmStation.StationID;
                            exposureResults.TAADate = taaDate;
                            exposureResults.SpinCountOptions = dayPartSpinCountLIst;
                            exposureResults.SongCategoryDate = categoryDate;
                            exposureResults.SuggestedCategoryDate = suggestedDate;

                            reportList[stationCounter] = exposureResults;
                            reportList[stationCounter].ValidRecord = true;
                        }

                        #endregion
                    }
                }

                reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                Excel.CreateSingleExcelFile(reportList);

            }
            /**************************************************************************/

            /**************************************************************************/
            public static void SendWeeklyPersonnelEmail(string mondaysDate, bool demoTesting)
            {
                //get list of people with permissions
                Personnel[] personnelList = WeeklyEmailPersonnelList();

                //get list of all available stations for 
                Station[] fullStationList = CMM.ExposureReportCategoryArchitecture.FullStationList();

                if (demoTesting)
                {
                    Personnel personnel = new Personnel(36353);
                    SendExcelFile(mondaysDate, personnel, fullStationList);

                }
                else
                {
                    for (int counter = 0; counter < personnelList.Length; counter++)
                    {
                        Console.WriteLine("Sending Email: " + (counter + 1) + " of " + personnelList.Length);
                        Personnel personnel = personnelList[counter];
                        SendExcelFile(mondaysDate, personnel, fullStationList);

                    }
                }
                
            }

            public static void SendWeekOverWeekEmail(WeekOverWeek[] weekOverWeekList, string mondaysDate)
            {

                FileDownloadLog fileDownloadLog = Excel.CreateWeekOverWeekReport(weekOverWeekList, mondaysDate);

                //build the new email
                Email email = new Email(Email.CONNECT, 243);
                email.CriticalMassMediaAppID = ExposureReportCategoryArchitecture.WeeklySummary.CriticalMassMediaAppID;
                email.EmailRequestID = 192;

                //make updates to subject and message
                email.Subject = Functions.cmm_replace(email.Subject, "[MONDAYS_DATE]", Functions.cmm_date(mondaysDate));
                email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                email.Send();


            }
            public static Personnel[] WeeklyEmailPersonnelList()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] theList = null;
                int counter = 0;
                string localFunction = "WeeklySummaryReport.WeeklyPeresonnelList()";

                try
                {
                    data.StoredProcedure = "ExposureReportCategoryArchitecture_Process";
                    data.AddParam("@Type", "exposure-report-category-architecture-weekly-email-list");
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
            public static void SendExcelFile(string mondaysDate, Personnel personnel, Station[] stationList)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportCategoryArchitecture.WeeklySummary.CriticalMassMediaAppID);

                //based on the full list, sort out the stations that they have access to.
                Station[] personnelStationList = StationPermissionList(personnel, stationList,false);

                //get date references and the folder where the files are located based on Mondays Date
                string datePath = Functions.GetYear(mondaysDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(mondaysDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(mondaysDate), 2);
                string dateFileName = Functions.GetYear(mondaysDate) + "_" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(mondaysDate), 2) + "_" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(mondaysDate), 2);
                string fileFolder = Globals.ArchitectureXRayPath() + datePath + "\\";

                //create the zip folder
                string zipFileFolder = fileFolder + personnel.PersonnelID + "\\";

                //remove folder if it exists
                Functions.RemoveDirectory(zipFileFolder, true);

                //create the folder
                Functions.DirectoryCreate(zipFileFolder);

                //tracker to see how many files were copied
                int numFilesCopied = 0;

                //loop through each station they have access to              
                for (int stationCounter = 0; stationCounter < personnelStationList.Length; stationCounter++)
                {
                    Station station = personnelStationList[stationCounter];
                    CMM.Format cmmFormat = new Format(station.FormatID);

                    string formatName = cmmFormat.FormatName;
                    formatName = Functions.CleanFileNameForDownload(formatName);

                    //build file name
                    string excelFileName = "Architecture_XRay_" + station.StationName + "_" + formatName + "_" + dateFileName + ".xlsx";
                    string fullFileName = fileFolder + excelFileName;

                    string fullCopyFileName = zipFileFolder + excelFileName;
                    //check if file exists
                    if (Functions.FileExists(fullFileName))
                    {
                        //if it exists, let's copy the file to the folder
                        Functions.FileCopy(fullFileName, fullCopyFileName);
                        numFilesCopied++;
                    }
                }

                //if we have more than one file copied
                if (numFilesCopied > 0)
                {
                    //build the zip location
                    string zipCompletePathFileName = Globals.ClientSaveAsPath();
                    zipCompletePathFileName += personnel.PersonnelID + "//";
                    Functions.DirectoryCreate(zipCompletePathFileName);

                    zipCompletePathFileName += cmmApp.DownloadFileTypeFolder + "/";
                    Functions.DirectoryCreate(zipCompletePathFileName);

                    string zipFileName = "Architecture_Weekly_Summary_" + dateFileName + ".zip";


                    zipCompletePathFileName += zipFileName;

                    //remove file if it exists
                    Functions.FileRemove(zipCompletePathFileName);

                    //zip up the files
                    ZipFile.CreateFromDirectory(zipFileFolder, zipCompletePathFileName);

                    //let's build the file download
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = WeeklySummary.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = zipFileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    //build the new email
                    Email email = new Email(Email.CONNECT, 199); 

                    //make updates to subject and message
                    email.Subject = Functions.cmm_replace(email.Subject, "[MONDAYS_DATE]", Functions.cmm_date(mondaysDate));
                    email.To = personnel.Email;
                    email.CriticalMassMediaAppID = ExposureReportCategoryArchitecture.WeeklySummary.CriticalMassMediaAppID;
                    
                    //get the download log
                    email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Zip File"));
                    email.Send();

                }

                //All done clean up
                Functions.RemoveDirectory(zipFileFolder, true);



            }
            public static Station[] StationPermissionList(Personnel personnel, Station[] productStationList, bool checkAllAccess = true)
            {

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = null;

                if (checkAllAccess)
                {
                    filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.CategoryArchitectureExposureReportAllAccess);
                }
                else
                {
                    filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);
                }

                //return the list
                return filteredStationList;

            }
            /**************************************************************************/

            #endregion


        }
        public class DayPartResult
        {
            public int DayPart = 0;
            public string Category = "";
            public int NumSongs = 0;
            public int TotalSongsInCategory = 0;
            public int TotalWeeklySpins = 0;
            public int DayOfWeek = 0;
            public int AverageSpins = 0;
            public double CalculatedPercentage = 0;
            public SpinCountDayPart SpinCountDayPart = null;

            public int NumTAARecords = 0;
            public DayPartResult[] SumnmaryResults = null;
            public int MediabaseSongID = 0;

            public int MinSpins = 0;
            public int MaxSpins = 0;

            public double TurnOverHours = 0;


            public double TAAMinScore = 0;
            public double TAAMaxScore = 0;
            public double TAATotalScore = 0;
            public double TAAAverageScore = 0;

            public bool ValidRecord = false;

            public DayPartResult()
            {

            }
            public void LoadRecord(DataRow row, string additionalFields = "")
            {
                string localFunction = "ExposureReportCategoryArchitecture.DayPartResult.LoadRecord()";
                try
                {
                    this.DayPart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPart", localFunction));
                    this.DayOfWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayOfWeek", localFunction));
                    this.TotalWeeklySpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSpins", localFunction));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction)); ;

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public string WriteTurnOver()
            {

                int numHours = Functions.WholeNumber(this.TurnOverHours);

                double remainingMinutes = (this.TurnOverHours - numHours) * 60;
                int numMinutes = Functions.WholeNumber(remainingMinutes);


                //get the number of days and remove those minutes from the list
                int numDays = Functions.WholeNumber(Functions.cmm_divide(numHours, 24));
                numHours = numHours - (numDays * 24);


               
                string writeTurnOver = "";

                if (numDays > 0)
                {
                    writeTurnOver += numDays + "d ";
                }

                if ((!string.IsNullOrEmpty(writeTurnOver)) || (numHours > 0))
                {
                    writeTurnOver += numHours + "h ";

                }

                writeTurnOver += numMinutes + "m ";


                return writeTurnOver;
            }

            public static CMM.MediabaseAirPlayLogs[] FilterByDayOfWeek(CMM.MediabaseAirPlayLogs[] airplayLogList, string dayOfWeekList)
            {
                string[] dayOfWeekArray = Functions.Split(dayOfWeekList);

                for (int airplayLogCounter = 0; airplayLogCounter < airplayLogList.Length; airplayLogCounter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = airplayLogList[airplayLogCounter];
                    airplayLog.ValidRecord = false;

                    for (int dayOfWeekCounter = 0; dayOfWeekCounter < dayOfWeekArray.Length; dayOfWeekCounter++)
                    {
                        int dayOfWeek = Functions.cmm_cint(dayOfWeekArray[dayOfWeekCounter]);

                        if (airplayLog.DayOfWeek == dayOfWeek)
                        {
                            airplayLog.ValidRecord = true;
                        }
                    }
                }

                CMM.MediabaseAirPlayLogs[] filteredAirplayLogList = Array.FindAll(airplayLogList, x => x.ValidRecord == true);

                return filteredAirplayLogList;
            }
            public static CMM.MediabaseAirPlayLogs[] FilterByDayPart(CMM.MediabaseAirPlayLogs[] airplayLogList, SpinCountDayPart spinCountDayPart)
            {

                if (spinCountDayPart.CustomDayPart)
                {
                    for (int airplayLogCounter = 0; airplayLogCounter < airplayLogList.Length; airplayLogCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = airplayLogList[airplayLogCounter];
                        airPlayLog.ValidRecord = false;

                        int timeHour = airPlayLog.HourPart;

                        if (spinCountDayPart.CustomEndHour == 0)
                        {
                            spinCountDayPart.CustomEndHour = 24;
                        }
                        if ((timeHour >= spinCountDayPart.CustomStartHour) && (timeHour < spinCountDayPart.CustomEndHour))
                        {
                            airPlayLog.ValidRecord = true;
                        }                        
                    }
                }
                else
                {
                    string dayPartString = spinCountDayPart.GeDayPartString();
                    string[] dayPartArray = Functions.Split(dayPartString);

                    for (int airplayLogCounter = 0; airplayLogCounter < airplayLogList.Length; airplayLogCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = airplayLogList[airplayLogCounter];
                        airPlayLog.ValidRecord = false;

                        for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                        {
                            int checkDayPart = Functions.cmm_cint(dayPartArray[dayPartCounter]);

                            if (airPlayLog.DayPart == checkDayPart)
                            {
                                airPlayLog.ValidRecord = true;
                            }
                        }
                    }
                }


                CMM.MediabaseAirPlayLogs[] filteredDayPartResult = Array.FindAll(airplayLogList, x => x.ValidRecord == true);

                return filteredDayPartResult;
            }

            public static DayPartResult[] SummaryResultsbyDayPart(SpinCountDayPart spinCountDayPart, CMM.MediabaseAirPlayLogs[] airplayLogList)
            {
                string categoryList = "";
                int totalWeeklySpins = 0;
                string mediabaseSongList = "";

                /*******************************************************************/
                //put all the categories into string and get a unique list
                /*******************************************************************/
                #region
                for (int counter = 0; counter < airplayLogList.Length; counter++)
                {
                    CMM.MediabaseAirPlayLogs airPlayLog = airplayLogList[counter];
                    if (!string.IsNullOrEmpty(categoryList))
                    {
                        categoryList += ",";
                    }
                    categoryList += airPlayLog.Category;
                }

                //now create a unique list from string
                string[] categoryArray = Functions.Split(Functions.RemoveDuplicates(categoryList));
                #endregion

                //create a number of records that there are categories
                DayPartResult[] summaryDayPartList = new DayPartResult[categoryArray.Length];
              
                //loop through each category
                for (int counter = 0; counter < categoryArray.Length; counter++)
                {
                    string category = categoryArray[counter];

                    //initiallize the day Part Result
                    summaryDayPartList[counter] = new DayPartResult();
                    DayPartResult summaryDayPartResult = summaryDayPartList[counter];
                    summaryDayPartResult.Category = category;
                    
                    //get a list of all the airplay logs with that category
                    CMM.MediabaseAirPlayLogs[] airplayCategoryList= Array.FindAll(airplayLogList, x => x.Category == category);

                    //reset some values before processing the category
                    mediabaseSongList = "";

                    for (int resultCounter = 0; resultCounter < airplayCategoryList.Length; resultCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airplayLog = airplayCategoryList[resultCounter];

                        //track a list of Mediabase Song IDs
                        if (!string.IsNullOrEmpty(mediabaseSongList))
                        {
                            mediabaseSongList += ",";
                        }
                        mediabaseSongList += airplayLog.MediabaseSongID;

                        //track the number of spins (1 per record)
                        summaryDayPartResult.TotalWeeklySpins++;
                        totalWeeklySpins++;                                           
                    }

                    //now create a unique list of MBSID from string
                    string[] mediabaseSongArray = Functions.Split(Functions.RemoveDuplicates(mediabaseSongList));
                    summaryDayPartResult.NumSongs = mediabaseSongArray.Length;
                    
                    for (int songCounter = 0; songCounter < mediabaseSongArray.Length; songCounter++)
                    {
                        int mediabaseSongID = Functions.cmm_cint(mediabaseSongArray[songCounter]);

                        //let's compute the number of spins for this song
                        int numSongSpins = 0;
                        for (int airplayCounter = 0; airplayCounter < airplayCategoryList.Length; airplayCounter++)
                        {
                            CMM.MediabaseAirPlayLogs airPlayLog = airplayCategoryList[airplayCounter];

                            if (airPlayLog.MediabaseSongID == mediabaseSongID)
                            {
                                numSongSpins++;
                            }
                        }

                       
                        //figure out min/max spins
                        if (numSongSpins > 0)
                        {
                            if ((numSongSpins < summaryDayPartResult.MinSpins) || (summaryDayPartResult.MinSpins == 0))
                            {
                                summaryDayPartResult.MinSpins = numSongSpins;
                            }

                            if (numSongSpins > summaryDayPartResult.MaxSpins)
                            {
                                summaryDayPartResult.MaxSpins = numSongSpins;
                            }
                        }

                        for (int airplayCounter = 0; airplayCounter < airplayCategoryList.Length; airplayCounter++)
                        {
                            CMM.MediabaseAirPlayLogs airPlayLog = airplayCategoryList[airplayCounter];

                            if (airPlayLog.MediabaseSongID == mediabaseSongID)
                            {
                                //only if TAA Score > 0 do we want to use it computeations
                                if (airPlayLog.TAAScore > 0)
                                {
                                    summaryDayPartResult.TAATotalScore += airPlayLog.TAAScore; ;
                                    summaryDayPartResult.NumTAARecords++;
                                    
                                    //get the min score
                                    if ((summaryDayPartResult.TAAMinScore == 0) || (airPlayLog.TAAScore < summaryDayPartResult.TAAMinScore))
                                    {

                                        summaryDayPartResult.TAAMinScore = airPlayLog.TAAScore;
                                    }

                                    //get the max score
                                    if ((summaryDayPartResult.TAAMaxScore == 0) || (airPlayLog.TAAScore > summaryDayPartResult.TAAMaxScore))
                                    {
                                        summaryDayPartResult.TAAMaxScore = airPlayLog.TAAScore;
                                    }
                                }
                                
                                break;
                            }
                        }
                    }
                }

                //now let's do the final calulations
                int totalDayPartHours = spinCountDayPart.NumDays * spinCountDayPart.NumHours;

                for (int counter = 0; counter < summaryDayPartList.Length; counter++)
                {
                    DayPartResult dayPartResult = summaryDayPartList[counter];

                    double computedAverage = Functions.cmm_divide(dayPartResult.TotalWeeklySpins, dayPartResult.NumSongs);
                    dayPartResult.AverageSpins = Functions.cmm_cint(Functions.RoundDownAt5(computedAverage, 0));
                    dayPartResult.TAAAverageScore = Functions.cmm_divide(dayPartResult.TAATotalScore, dayPartResult.NumTAARecords);

                    double tempValue = computedAverage * dayPartResult.NumSongs;
                    dayPartResult.CalculatedPercentage = Functions.cmm_divide(tempValue, totalWeeklySpins);

                    //compute turnover
                    //Total Hours/Max Spins
                    dayPartResult.TurnOverHours = Functions.cmm_divide(totalDayPartHours, dayPartResult.MaxSpins);

                }



                /* Sort the Result */
                Array.Sort(summaryDayPartList, delegate (DayPartResult x, DayPartResult y) { return x.CalculatedPercentage.CompareTo(y.CalculatedPercentage); });
                Array.Reverse(summaryDayPartList);


                return summaryDayPartList;
            }
        }
        public class Processes
        {
            public static void WeeklyProcess()
            {
                //get list of all the stations to do
                CMM.Personnel personnel = new Personnel();

                CMM.Station[] stationList = CMM.ExposureReportCategoryArchitecture.StationPermissionList(personnel, true);


            }
        }
        public class Excel
        {
            public Excel() { }

            public static CMM.FileDownloadLog CreateExcelFile(ExposureReportCategoryArchitecture exposureReportCategoryArchitecture, bool weeklyReport = false, string mondaysDate = "")
            {
                CMM.Personnel personnel = new Personnel(exposureReportCategoryArchitecture.PersonnelID);
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.ExposureReportCategoryArchitecture.CriticalMassMediaAppID);

                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";
                string excelFileName = "";
                string fullPath = "";

                if (weeklyReport)
                {
                    folderPath = Globals.ArchitectureXRayPath();
                    Functions.DirectoryCreate(folderPath);

                    //get mondays date and create a string
                    int year = Functions.GetYear(mondaysDate);
                    int month = Functions.GetMonthNumber(mondaysDate);
                    int day = Functions.GetDayOfMonth(mondaysDate);

                    string datePathString = year + "-" + Functions.cmm_leadingZeros(month, 2) + "-" + Functions.cmm_leadingZeros(day, 2);

                    folderPath += datePathString + "\\";
                    Functions.DirectoryCreate(folderPath);

                    CMM.Format cmmFormat = new Format(exposureReportCategoryArchitecture.CMMStation.FormatID);
                    string formatName = cmmFormat.FormatName;
                    formatName = Functions.CleanFileNameForDownload(formatName);

                    excelFileName = "Architecture_XRay_" + exposureReportCategoryArchitecture.CMMStation.StationName + "_" + formatName + "_" + year + "_" + Functions.cmm_leadingZeros(month, 2) + "_" + Functions.cmm_leadingZeros(day, 2) + ".xlsx";
                    excelFileName = Functions.CleanFileNameForDownload(excelFileName);
                    fullPath = folderPath + excelFileName;

                    //delete if file exists
                    Functions.FileRemove(fullPath);

                }
                else
                {
                    folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    CMM.Format cmmFormat = new Format(exposureReportCategoryArchitecture.CMMStation.FormatID);
                    string formatName = cmmFormat.FormatName;
                    formatName = Functions.CleanFileNameForDownload(formatName);
                    
                    excelFileName = "Architecture_XRay_" + exposureReportCategoryArchitecture.CMMStation.StationName + "_" + formatName  + "_" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(todayDate), 2) + "_" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(todayDate), 2) + "_" + Functions.DateTimeStamp() + ".xlsx";
                    excelFileName = Functions.CleanFileNameForDownload(excelFileName);
                    fullPath = folderPath + excelFileName;

                }


                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;
                int worksheetCounter = -1;


                //let's loop through each day part
                for (int dayPartCounter = 0; dayPartCounter < exposureReportCategoryArchitecture.DataResults.Length; dayPartCounter++)
                {
                    CMM.ExposureReportCategoryArchitecture.DayPartResult dayPartResult = exposureReportCategoryArchitecture.DataResults[dayPartCounter];
                    SpinCountDayPart spinCountDayPart = dayPartResult.SpinCountDayPart;

                    worksheetCounter++;

                    cmmExcel.NewWorkSheet(worksheetCounter, spinCountDayPart.SpinCountDayPartName);

                    columnIndex = -1; //reset the column index
                    rowIndex = -1; //reset the row index

                    int numberOfMergedColumns = 12;

                    if (exposureReportCategoryArchitecture.PreviousWeekReportCreated)
                    {
                        numberOfMergedColumns = 14;
                    }
                    //header
                    #region
                    columnIndex = 0;
                    rowIndex++;
                    string stationHeader = "Station: " + exposureReportCategoryArchitecture.CMMStation.StationName + " (" + exposureReportCategoryArchitecture.CMMStation.FormatInformation.FormatName + ")";
                    cmmExcel.MergeHeaderColumns(rowIndex, 0, numberOfMergedColumns, stationHeader);

                    rowIndex++;
                    string taaHeadaer = "TAA Date: " + exposureReportCategoryArchitecture.TAADate;
                    cmmExcel.MergeHeaderColumns(rowIndex, 0, numberOfMergedColumns, taaHeadaer);

                    rowIndex++;
                    string implementationDate = "Implementation/Airplay Dates: " + exposureReportCategoryArchitecture.TAAImplementationStartDate + "-" + exposureReportCategoryArchitecture.TAAImplementationEndDate;
                    cmmExcel.MergeHeaderColumns(rowIndex, 0, numberOfMergedColumns, implementationDate);

                    rowIndex++;
                    string categoryDate = "Category Implementation Date: " + exposureReportCategoryArchitecture.SongCategoryDate1DayBefore;
                    cmmExcel.MergeHeaderColumns(rowIndex, 0, numberOfMergedColumns, categoryDate);

                    string suggestedDate = exposureReportCategoryArchitecture.WriteSuggestedDate(false);
                    if (!string.IsNullOrEmpty(suggestedDate))
                    {
                        rowIndex++;
                        cmmExcel.MergeHeaderColumns(rowIndex, 0, numberOfMergedColumns, suggestedDate);
                        cmmExcel.FreezePane(7, 0);
                    }
                    else
                    {
                        cmmExcel.FreezePane(5, 0);
                    }



                    //blank lines
                    rowIndex++;
                    rowIndex++;

                    columnIndex = -1;

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "Category", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "% of\nCategory\nExposure", "", 100);

                    if (exposureReportCategoryArchitecture.PreviousWeekReportCreated)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Prev\n% of\nCategory\nExposure", "", 100);

                        columnIndex++;
                        cmmExcel.WriteCellHeader(rowIndex, columnIndex, "%\nDiff", "", 100);
                    }

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Total #\nSongs\nIn Category", "number", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Unique\nSongs\nPlayed", "number", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Category\nSpins\nTotal", "number", 100);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Avg\nCategory\nSpins", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Min\nCategory\nSpins", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Max\nCategory\nSpins", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Avg\nTAA\nScore", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Min\nTAA\nScore", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Max\nTAA\nScore", "number", 120);

                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Est\nTurnover", "number", 100);
                    #endregion

                    //the data loop through each summary recordy
                    #region
                    for (int dataCounter = 0; dataCounter < dayPartResult.SumnmaryResults.Length; dataCounter++)
                    {
                        CMM.ExposureReportCategoryArchitecture.DayPartResult summaryResult = dayPartResult.SumnmaryResults[dataCounter];
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.Category, "gselector-category");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.CalculatedPercentage, "percentage-one-decimal");

                        if (exposureReportCategoryArchitecture.PreviousWeekReportCreated)
                        {
                            CMM.ExposureReportCategoryArchitecture.DayPartResult previousSummaryResult = ExposureReportCategoryArchitecture.FindPreviousWeekDayPartResult(exposureReportCategoryArchitecture.PreviousWeekReport, dayPartResult, summaryResult);

                            double percentDiff = summaryResult.CalculatedPercentage - previousSummaryResult.CalculatedPercentage;

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, previousSummaryResult.CalculatedPercentage, "percentage-one-decimal");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, percentDiff, "percentage-one-decimal");
                        }

                        if (summaryResult.Category == "N/A")
                        {
                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, "N/A", "center");
                        }
                        else
                        {
                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.TotalSongsInCategory, "number");
                        }

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.NumSongs, "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.TotalWeeklySpins, "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.AverageSpins, "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.MinSpins, "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.MaxSpins, "number");

                        columnIndex++;
                        cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAAverageScore);

                        columnIndex++;
                        cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAMinScore);

                        columnIndex++;
                        cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAMaxScore);

                        columnIndex++;
                        cmmExcel.WriteCellDataTurnOver(rowIndex, columnIndex, summaryResult.WriteTurnOver());
                    }
                    #endregion
                }


                /***********************************************************************/
                //now add the gselector sheet of songs used
                /***********************************************************************/
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Songs (Played)");
                cmmExcel.FreezePane(1, 0);

                rowIndex = -1; //reset the row index
                columnIndex = -1;

                //header
                #region
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title", 300);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "gselector-category", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nScore", "score", 100);
                #endregion

                for (int categoryCounter = 0; categoryCounter < exposureReportCategoryArchitecture.SongStationGSelectorList.Length; categoryCounter++)
                {
                    CMM.SongStationGSelectorSettting songStationGSelector = exposureReportCategoryArchitecture.SongStationGSelectorList[categoryCounter];
                    if (songStationGSelector.ValidRecord)
                    {
                        CMM.Song song = CMM.Song.Find(exposureReportCategoryArchitecture.AirplayLog, songStationGSelector.MediabaseSongID);
                        CMM.MediabaseAirPlayLogs findAirplayLog = CMM.MediabaseAirPlayLogs.FindByMediabaseSongID(exposureReportCategoryArchitecture.AirplayLog, songStationGSelector.MediabaseSongID);

                        if (!string.IsNullOrEmpty(findAirplayLog.MonitorDateTime))
                        {
                            columnIndex = -1;
                            rowIndex++;

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.MediabaseSongID);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, song.ArtistName(), "artist");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, song.SongTitle, "title");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.GSelectorCategory, "gselector-category");

                            columnIndex++;
                            cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, findAirplayLog.TAAScore);
                        }
                    }

                }
                #endregion

                /***********************************************************************/
                //now add the gselector sheet of songs not sue
                /***********************************************************************/
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Songs (Not Played)");
                cmmExcel.FreezePane(1, 0);

                rowIndex = -1; //reset the row index
                columnIndex = -1;

                //header
                #region
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title", 300);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "category", 100);
                #endregion

                for (int categoryCounter = 0; categoryCounter < exposureReportCategoryArchitecture.SongStationGSelectorList.Length; categoryCounter++)
                {
                    CMM.SongStationGSelectorSettting songStationGSelector = exposureReportCategoryArchitecture.SongStationGSelectorList[categoryCounter];

                    if (songStationGSelector.MediabaseSongID == 0)
                    {
                        songStationGSelector.FindMissingMediabaseSongID();
                    }

                    if (!songStationGSelector.ValidRecord)
                    {
                        columnIndex = -1;
                        rowIndex++;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.MediabaseSongID);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.ArtistName, "artist");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.SongTitle, "title");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelector.GSelectorCategory, "gselector-category");
                    }
                }
                #endregion

                /***********************************************************************/
                //now add the play log
                /***********************************************************************/
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Airplay Log");
                cmmExcel.FreezePane(1, 0);

                rowIndex = -1; //reset the row index
                columnIndex = -1;

                //header
                #region
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Log Date", "date", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Log Time", "time", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title", 300);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "gselector-category", 85);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nScore", "score", 85);
                #endregion

                for (int logCounter = 0; logCounter < exposureReportCategoryArchitecture.AirplayLog.Length; logCounter++)
                {
                    CMM.MediabaseAirPlayLogs airPlayLog = exposureReportCategoryArchitecture.AirplayLog[logCounter];
                    CMM.Song song = airPlayLog.SongInformation;

                    columnIndex = -1;
                    rowIndex++;


                    string writeDate = CMM.Functions.cmm_date(airPlayLog.MonitorDateTime, false);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, writeDate, "date");

                    string writeDataTime = CMM.Functions.cmm_time(airPlayLog.MonitorDateTime, false);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, writeDataTime, "time");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, airPlayLog.MediabaseSongID);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, song.ArtistName(), "artist");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, song.SongTitle, "title");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, airPlayLog.Category, "gselector-category");

                    columnIndex++;
                    cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, airPlayLog.TAAScore);
                }
                #endregion

                /***********************************************************************/
                //now add the multiople category log
                /***********************************************************************/
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Songs with Multiple Categories");
                cmmExcel.FreezePane(1, 0);

                rowIndex = -1; //reset the row index
                columnIndex = -1;

                //header
                #region
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title", 300);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "gselector-category", 85);
                #endregion


                int currentMediabaseSongID = 0;
                string currentTitle = "";
                string currentArtist = "";

                for (int songCounter = 0; songCounter < exposureReportCategoryArchitecture.MultipleCategoryList.Length; songCounter++)
                {
                    CMM.SongStationGSelectorSettting songStationGSelectorSettting = exposureReportCategoryArchitecture.MultipleCategoryList[songCounter];
                    CMM.SongStationGSelectorSettting findRecord = CMM.SongStationGSelectorSettting.FindRecord(exposureReportCategoryArchitecture.SongStationGSelectorList, songStationGSelectorSettting.MediabaseSongID);

                    if (currentMediabaseSongID != songStationGSelectorSettting.MediabaseSongID)
                    {
                        int cmmSongID = CMM.Song.SongIDByMediabaseSongID(songStationGSelectorSettting.MediabaseSongID);
                        CMM.Song song = new Song(cmmSongID);
                        CMM.Artist artist = new Artist(song.ArtistID);

                        currentTitle = song.SongTitle;
                        currentArtist = artist.ArtistName;
                        currentMediabaseSongID = songStationGSelectorSettting.MediabaseSongID;
                    }

                    columnIndex = -1;
                    rowIndex++;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelectorSettting.MediabaseSongID);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, currentArtist, "artist");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, currentTitle, "title");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, songStationGSelectorSettting.GSelectorCategory, "gselector-category");
                }
                #endregion

                /***********************************************************************/
                //now add the NOTES/UPDATE
                /***********************************************************************/
                #region
                string writeNotes = "";
                string writeUpdates = "";
                int noteColumn = 0;
                int updateColumn = 1;
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Notes and Updates");
                cmmExcel.FreezePane(1, 0);

                rowIndex = -1; //reset the row index

                /*NOTES*/
                //header
                #region
                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, noteColumn, "Notes", "", 800);
                cmmExcel.WriteCellHeader(rowIndex, updateColumn, "Updates", "", 800);
                #endregion

                //notes
                rowIndex = 0;

                rowIndex++;
                writeNotes = "2.27.22: Songs with a category of N/A means the song showed up in the airplay log, but doesn't exists in the song category";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeNotes = "2.27.22: The songs in the the Songs (Not Played) tab are list be the GSelector Artist/Title and not the Mediabase Artist/Title";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeNotes = "2.27.22: % of Category Exposure is calculated by taking the Categories Spins Total and dividing it by the Sum of All Category Spin Totals";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeNotes = "2.27.22: # of Unique Songs Played is the number of songs played in the current Day Part breakout";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeNotes = "2.27.22: Total # Songs in Category is the total number of songs found with that category in the used gselector date of the report.\nNot all songs will be used in every Day Part ";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");


                rowIndex++;
                writeNotes = "2.27.22: Est Turnover is computed by taking the total hours in a day part and dividing it by the Max Category Spins column\n(example AMD Mon-Fri is 4hrs and 5days for a total of 20hrs) ";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");


                /*Updates*/
                rowIndex = 0;

                rowIndex++;
                writeNotes = "3.21.22: Added a tab 'Songs with Multiple Categories to track songs that have more than one entry in that weeks logs";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeNotes = "3.21.22: Songs that have two entries and one of the Categories is 'H' (Hold), the Hold record doesn't count in the computations";
                cmmExcel.WriteCellData(rowIndex, noteColumn, writeNotes, "notes");

                rowIndex++;
                writeUpdates = "2.27.22:  For Online report fixed the sorting of the Est Turnover column.  Excel version just works as text.";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  For Excel fixed the Category columns so numeric categories are recognized as text";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  Relabled Column # Songs to # Unique Songs Played for better clarity";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  Added Total # Songs in Category Column";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  Added Total # Songs in Category Column";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  Added Songs (Not Played) tab";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                rowIndex++;
                writeUpdates = "2.27.22:  Began Update Tracking";
                cmmExcel.WriteCellData(rowIndex, updateColumn, writeUpdates, "updates");

                #endregion


                cmmExcel.Save();

                //let's build the file download if not weekly report
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                if (!weeklyReport)
                {
                    downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = CMM.ExposureReportCategoryArchitecture.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = excelFileName;
                    downloadLog.Update("FileName", downloadLog.FileName);


                    downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                }
                #endregion


                return downloadLog;
            }
            public static CMM.FileDownloadLog CreateSingleExcelFile(ExposureReportCategoryArchitecture[] reportList)
            {
                CMM.Personnel personnel = new Personnel(0);
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportCategoryArchitecture.CriticalMassMediaAppID);

                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";
                string excelFileName = "";
                string fullPath = "";
                

                folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);
                
                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                excelFileName = "Architecture_XRay_All_Summary_" + Functions.DateTimeStamp() + ".xlsx";
                fullPath = folderPath + excelFileName;



                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;

                cmmExcel.FreezePane(5, 0);

                //header
                #region

                rowIndex = 0;
                columnIndex = -1;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "Fomrat", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Daypart", "Daypart", 175);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Category", "Category", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "% of\nCategory\nExposure", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Total #\nSongs\nIn Category", "number", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Unique\nSongs\nPlayed", "number", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Category\nSpins\nTotal", "number", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Avg\nCategory\nSpins", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Min\nCategory\nSpins", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Max\nCategory\nSpins", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Avg\nTAA\nScore", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Min\nTAA\nScore", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Max\nTAA\nScore", "number", 120);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Est\nTurnover", "number", 100);
                #endregion

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    ExposureReportCategoryArchitecture exposureReportCategoryArchitecture = reportList[reportCounter];

                    exposureReportCategoryArchitecture.CreateSinglySummaryReport();

                    CMM.Station cmmStation = new Station(exposureReportCategoryArchitecture.StationID);
                    CMM.Format cmmFormat = new Format(cmmStation.FormatID);


                    //let's loop through each day part
                    for (int dayPartCounter = 0; dayPartCounter < exposureReportCategoryArchitecture.DataResults.Length; dayPartCounter++)
                    {
                        CMM.ExposureReportCategoryArchitecture.DayPartResult dayPartResult = exposureReportCategoryArchitecture.DataResults[dayPartCounter];
                        SpinCountDayPart spinCountDayPart = dayPartResult.SpinCountDayPart;
                        string daypartName = spinCountDayPart.SpinCountDayPartName;

                        //the data loop through each summary recordy
                        #region
                        for (int dataCounter = 0; dataCounter < dayPartResult.SumnmaryResults.Length; dataCounter++)
                        {
                            CMM.ExposureReportCategoryArchitecture.DayPartResult summaryResult = dayPartResult.SumnmaryResults[dataCounter];
                            rowIndex++;
                            columnIndex = -1;

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, daypartName, "daypart");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.Category, "gselector-category");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.CalculatedPercentage, "percentage-one-decimal");

                            if (summaryResult.Category == "N/A")
                            {
                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, "N/A", "center");
                            }
                            else
                            {
                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.TotalSongsInCategory, "number");
                            }

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.NumSongs, "number");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.TotalWeeklySpins, "number");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.AverageSpins, "number");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.MinSpins, "number");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, summaryResult.MaxSpins, "number");

                            columnIndex++;
                            cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAAverageScore);

                            columnIndex++;
                            cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAMinScore);

                            columnIndex++;
                            cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, summaryResult.TAAMaxScore);

                            columnIndex++;
                            cmmExcel.WriteCellDataTurnOver(rowIndex, columnIndex, summaryResult.WriteTurnOver());
                        }
                        #endregion
                    }

                }

                cmmExcel.Save();

                //let's build the file download if not weekly report
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                downloadLog.CriticalMassMediaAppID = CMM.ExposureReportCategoryArchitecture.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);

                #endregion


                return downloadLog;
            }

            public static CMM.FileDownloadLog CreateWeekOverWeekReport(WeekOverWeek[] weekOverWeekList, string mondayDate)
            {
                CMM.Personnel personnel = new Personnel(0);
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReportCategoryArchitecture.CriticalMassMediaAppID);
                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";
                string excelFileName = "";
                string fullPath = "";
                string previousWeek = Functions.DateAdd(mondayDate, "d", -7);

                folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);
                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                excelFileName = "WeekOverWeek_ArchXRay_" + Functions.DateTimeStamp() + ".xlsx";
                fullPath = folderPath + excelFileName;



                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;

                cmmExcel.FreezePane(1, 0);

                rowIndex = 0;
                columnIndex = -1;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Market", "Station", 200);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "format", 200);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Daypart", "Daypart", 175);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Cat", "Category", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, Functions.cmm_date(mondayDate) + "\nCurrent %\nof Category\nExposure", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, Functions.cmm_date(previousWeek) + "\nPrevious %\nof Category\nExposure", "", 100);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "%\nDifference", "number", 100);

                CMM.Market[] marketList = CMM.Market.List();
                CMM.Format[] formatList = CMM.Format.List();

                for (int reportCounter = 0; reportCounter < weekOverWeekList.Length; reportCounter++)
                {
                    rowIndex++;
                    columnIndex = -1;
                    WeekOverWeek weekOverWeek = weekOverWeekList[reportCounter];

                    CMM.Station cmmStation = new Station(weekOverWeek.CMMStationID);
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                    CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);
                    SpinCountDayPart spinCountDayPart = weekOverWeek.SpinCountDayPart;
                    string daypartName = spinCountDayPart.SpinCountDayPartName;
                    
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "market");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, daypartName, "daypart");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, weekOverWeek.Category, "category");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, weekOverWeek.currentWeekExposure, "percentage-one-decimal");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, weekOverWeek.previousWeekExposurre, "percentage-one-decimal");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, weekOverWeek.exposureDifference, "percentage-one-decimal");

                }

                cmmExcel.Save();

                //let's build the file download if not weekly report
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);

                return downloadLog;
            }
        }

        public class WeekOverWeek
        {
            public string Category = "";
            public int CMMStationID = 0;
            public double currentWeekExposure = 0;
            public double previousWeekExposurre = 0;
            public double exposureDifference = 0;
            public SpinCountDayPart SpinCountDayPart = null;


            public WeekOverWeek() { }
        }



        public class CleanFiles
        {

            public static void RunProcess()
            {
                string reportDataFolder = CMM.Globals.ArchitectureXRayPath();

                int reportDataNumDays = 60;
                if (reportDataNumDays > 0)
                {
                    int reportDataHours = reportDataNumDays * 24;
                    CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(reportDataFolder, reportDataHours);
                }

            }


        }
    }
}
