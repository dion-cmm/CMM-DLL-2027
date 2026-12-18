using DocumentFormat.OpenXml.Drawing.Charts;
using GrapeCity.Documents.DX;
using GrapeCity.Documents.Excel;
using Org.BouncyCastle.Asn1.Esf;
using System;
using System.Data;
using static CMM.Reports;
using static CMM.StationMonitorXML;

namespace CMM
{
    public class IACMashup
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 13;
        /*************************************************************************/

        /*************************************************************************/
        //dion_delete public int MarketType = 0;
        //dion_delete public string[] MarketList = null;
        //dion_delete public int PPMDayPartID = 0;
        //dion_delete public int PPMDaySpanID = 0;
        //dion_delete public int PPMEstimateID = 0;
        //dion_delete public string[] RaceList = null;
        //dion_delete public int Year = 0;
        //dion_delete public int Month = 0;
        //dion_deletepublic bool ShowStationOwner = false;
        //dion_deletepublic bool ShowStationFormat = false;
        //dion_deletepublic bool ShowXValue = false;
        //dion_deletepublic bool ShowZeroValue = false;

        /*************************************************************************/

        /*************************************************************************/
        //New Version stuff
        /*************************************************************************/
        #region
        public int PersonnelID = 0;
        public int NielsenCalendarID = 0;
        public int TallyDayPartStandardID = 0;
        public int TallyEstimateDefinitionID = 0;
        public bool EthnicAll = false;
        public bool EthnicBlack = false;
        public bool EthnicHispanic = false;
        public bool EthnicOther = false;
        public bool ShowMale = false;
        public bool ShowFemale = false;
        public int LowAge = 0;
        public int HighAge = 0;
        public bool FreezeHeaderRow = false;
        public bool FreezeStationColumn = false;
        public bool MakeFilterable = false;
        public int MarketOptionType = 0;
        public string NielsenMarketIDList = "";
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        public IACMashup()
        {
        }
        /*************************************************************************/

        /*************************************************************************/
        // Build The Report
        /*************************************************************************/
        #region
        public static NielsenCalendar GetMostRecentCalendar()
        {
            CMM.NielsenCalendar[] calendarList = CMM.IACData.AvailableNielsenCalendarListByAllMarkets();

            CMM.NielsenCalendar recentCalendar = calendarList[0];
            return recentCalendar;

        }
        public static void CheckAutoBuild()
        {
            //turn off all markets
            CMM.NielsenCalendar nielsenCalendar = GetMostRecentCalendar();
            //we only want to do FULL weeks
            if (nielsenCalendar.BookWeek != 99)
            {
                return;
            }
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();

            for (int groupNumber = 1; groupNumber <= 4; groupNumber++)
            {
                CMM.NielsenMarket[] filterNielsenMarket = Array.FindAll(nielsenMarketList, x => x.GroupNumber == groupNumber);

                int numMissingMarkets = 0;

                for (int marketCounter = 0; marketCounter < filterNielsenMarket.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = filterNielsenMarket[marketCounter];
                    if (!nielsenMarket.SendIACMashup)
                    {
                        numMissingMarkets++;
                    }
                }

                //if there are no missing markets, then we want to build the report
                if (numMissingMarkets == 0)
                {

                    for (int marketCounter = 0; marketCounter < filterNielsenMarket.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = filterNielsenMarket[marketCounter];
                        nielsenMarket.Update("SendIACMashup", false);
                    }
                    BuildAutoReport(nielsenCalendar.NielsenCalendarID, groupNumber, 0);
                }
            }
        }
       

        public static void BuildAutoReport(int nielsenCalendarID, int groupNumber, int personnelID)
        {
            CMM.IACMashup iacMashupReport = new IACMashup();

            iacMashupReport.PersonnelID = personnelID;


            iacMashupReport.TallyDayPartStandardID = 56; //MS 6a-MID
            iacMashupReport.TallyEstimateDefinitionID = 2; //AQH Persons
            iacMashupReport.NielsenCalendarID = nielsenCalendarID;

            iacMashupReport.EthnicAll = false;
            iacMashupReport.EthnicBlack = true;
            iacMashupReport.EthnicOther = true;
            iacMashupReport.EthnicHispanic = true;

            switch (groupNumber)
            {
                case 1:
                    iacMashupReport.MarketOptionType = 2;
                    break;
                case 2:
                    iacMashupReport.MarketOptionType = 3;
                    break;
                case 3:
                    iacMashupReport.MarketOptionType = 4;
                    break;
                case 4:
                    iacMashupReport.MarketOptionType = 5;
                    break;
            }
            iacMashupReport.NielsenMarketIDList = "";

            iacMashupReport.ShowFemale = true;
            iacMashupReport.ShowMale = true;

            iacMashupReport.LowAge = 12;
            iacMashupReport.HighAge = 74;

            iacMashupReport.FreezeHeaderRow = true;
            iacMashupReport.FreezeStationColumn = true;
            iacMashupReport.MakeFilterable = true;

            BuildReport(iacMashupReport);

        }
        public static void BuildReport()
        {
            //this will build based on the information submitted from Connect Website
            CMM.IACMashup iacMashupReport = new IACMashup();

            iacMashupReport.PersonnelID = CMM.Functions.FormDataNumber("PersonnelID"); 
            if (iacMashupReport.PersonnelID == 0)
            {
                iacMashupReport.PersonnelID = CMM.Functions.IntranetUserID();
            }

            iacMashupReport.TallyDayPartStandardID = CMM.Functions.FormDataNumber("TallyDayPartStandardID");
            iacMashupReport.TallyEstimateDefinitionID=  CMM.Functions.FormDataNumber("TallyEstimateDefinitionID");
            iacMashupReport.NielsenCalendarID = CMM.Functions.FormDataNumber("NielsenCalendarID");

            iacMashupReport.EthnicAll = CMM.Functions.FormDataBool("EthnicAll");
            iacMashupReport.EthnicBlack = CMM.Functions.FormDataBool("EthnicBlack");
            iacMashupReport.EthnicOther = CMM.Functions.FormDataBool("EthnicOther");
            iacMashupReport.EthnicHispanic = CMM.Functions.FormDataBool("EthnicHispanic");

            iacMashupReport.MarketOptionType = CMM.Functions.FormDataNumber("MarketOptionType");
            iacMashupReport.NielsenMarketIDList = CMM.Functions.FormData("NielsenMarketID");

            iacMashupReport.ShowFemale = CMM.Functions.FormDataBool("ShowFemale");
            iacMashupReport.ShowMale = CMM.Functions.FormDataBool("ShowMale");

            iacMashupReport.LowAge = CMM.Functions.FormDataNumber("LowAge");
            iacMashupReport.HighAge = CMM.Functions.FormDataNumber("HighAge");

            iacMashupReport.FreezeHeaderRow = CMM.Functions.FormDataBool("FreezeHeaderRow");
            iacMashupReport.FreezeStationColumn = CMM.Functions.FormDataBool("FreezeStationColumn");
            iacMashupReport.MakeFilterable = CMM.Functions.FormDataBool("MakeFilterable");



            BuildReport(iacMashupReport);

        }
        public static void BuildReport(CMM.IACMashup iacMashupReport)
        {
            //****************************************************************************
            //some variables
            //****************************************************************************
            #region
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(IACMashup.CriticalMassMediaAppID);

            CMM.Personnel personnel = new Personnel(iacMashupReport.PersonnelID);
            CMM.Email email = null;
            CMM.CMMExcel cmmExcelFile = new CMMExcel();
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(iacMashupReport.NielsenCalendarID);
            CMM.Market[] cmmMarketList = CMM.Market.List();
            string writeNielsenCalendar = nielsenCalendar.WriteCalendarDate();
            string[] nielsenMarketArray = Functions.Split(iacMashupReport.NielsenMarketIDList);
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
            CMM.IACData.Ethnic[] ethnicList = CMM.IACData.Ethnic.GetEthnicList();
            CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
            CMM.IACData.Gender[] genderList = CMM.IACData.Gender.GetGenderListFM();
            CMM.Station[] cmmStationList = CMM.Station.CompleteList();
            CMM.Format[] cmmFormatList = CMM.Format.List();
            CMM.Owner[] cmmOwnerList = CMM.Owner.List();
            CMM.TallyDayPartStandard tallyDayPart = new TallyDayPartStandard(iacMashupReport.TallyDayPartStandardID);
            CMM.TallyEstimateDefinition tallyEstimateDefinition = new TallyEstimateDefinition(iacMashupReport.TallyEstimateDefinitionID);
            int columnIndex = 0;
            int rowIndex = 0;
            int nielsenCalendarID = iacMashupReport.NielsenCalendarID;
            int maxColumnIndex = 0;

            //make sure we have some valid ages
            #region
            int lowAge = iacMashupReport.LowAge;
            if (lowAge < 12)
            {
                lowAge = 12;
            }

            int highAge = iacMashupReport.HighAge;
            if ((highAge < 75) || (highAge < 12))
            {
                highAge = 74;
            }
            highAge = 75;
            #endregion

            #endregion


            try
            {
                //****************************************************************************
                //figure out which nielsen markets to use
                //****************************************************************************
                #region
                switch (iacMashupReport.MarketOptionType)
                {
                    case 1: //all markets
                        //Just make sure it's only the ones with group > 0
                        nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);
                        break;
                    case 2: //Group 1
                        nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber == 1);
                        break;
                    case 3: //Group 2
                        nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber == 2);
                        break;
                    case 4: //Group 3
                        nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber == 3);
                        break;
                    case 5: //Group 4
                        nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber == 4);
                        break;
                    case 6://
                        for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                        {
                            CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];
                            nielsenMarket.ValidRecord = false;

                            for (int arrayCounter = 0; arrayCounter < nielsenMarketArray.Length; arrayCounter++)
                            {
                                int arrayNielsenMarketID = CMM.Functions.cmm_cint(nielsenMarketArray[arrayCounter]);
                                if (arrayNielsenMarketID == nielsenMarket.NielsenMarketID)
                                {
                                    nielsenMarket.ValidRecord = true;
                                }

                            }
                            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);

                        }


                        break;
                }
                #endregion

                //****************************************************************************
                //figure out what Ethnics to use
                //****************************************************************************
                #region
                for (int ethnicCounter = 0; ethnicCounter < ethnicList.Length; ethnicCounter++)
                {
                    CMM.IACData.Ethnic ethnic = ethnicList[ethnicCounter];
                    ethnic.ValidRecord = false;

                    switch (ethnic.EthnicValue)
                    {
                        case "A":
                            if (iacMashupReport.EthnicAll)
                            {
                                ethnic.ValidRecord = true;
                            }
                            break;
                        case "B":
                            if (iacMashupReport.EthnicBlack)
                            {
                                ethnic.ValidRecord = true;
                            }
                            break;
                        case "H":
                            if (iacMashupReport.EthnicHispanic)
                            {
                                ethnic.ValidRecord = true;
                            }
                            break;
                        case "O":
                            if (iacMashupReport.EthnicOther)
                            {
                                ethnic.ValidRecord = true;
                            }
                            break;
                    }
                }
                ethnicList = Array.FindAll(ethnicList, x => x.ValidRecord);
                #endregion

                //****************************************************************************
                //create path and file name
                //****************************************************************************
                #region
                string fileName = "IACMashup_"; 

                fileName += nielsenCalendar.WriteCalendarDate() + "_";
                fileName += tallyDayPart.PPMNameFromFile + "_";
                fileName += tallyEstimateDefinition.PPMNameFromFile;
                fileName += ".xlsx";


                string fullPath = Globals.ClientSaveAsPath() + iacMashupReport.PersonnelID + "\\";
                Functions.DirectoryCreate(fullPath);

                fullPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(fullPath);

                fullPath = fullPath + fileName;

                Functions.FileRemove(fullPath);
                #endregion

                //****************************************************************************
                //setup the excel file
                //****************************************************************************
                #region
                cmmExcelFile = new CMMExcel(fullPath, false);
                IWorksheet worksheet = cmmExcelFile.CMMWorkbook.Worksheets[0];
                string worksheetName = nielsenCalendar.WriteCalendarDate();

                worksheetName += "_";
                worksheetName += tallyDayPart.PPMNameFromFile;

                worksheetName += "_";
                worksheetName += tallyEstimateDefinition.PPMNameFromFile;

                //worksheetName = Functions.cmm_left(worksheetName, 25);
                worksheet.Name = "IAC";

                //figure out what to freeze
                if (iacMashupReport.FreezeStationColumn)
                {
                    cmmExcelFile.FreezePane(1, 2);
                }
                else
                {
                    if (iacMashupReport.FreezeHeaderRow)
                    {
                        cmmExcelFile.FreezeHeader();
                    }
                }
                #endregion

                //****************************************************************************
                //write out headers
                //****************************************************************************
                #region
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Market", "Market");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Station", "Station", 175);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Ethnicity", "ethnic");


                if (iacMashupReport.ShowFemale)
                {
                    for (int counter = lowAge; counter <= highAge; counter++)
                    {
                        string writeDemo = "F" + counter;
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeDemo, "", 65);
                    }
                }

                if (iacMashupReport.ShowMale)
                {
                    for (int counter = lowAge; counter <= highAge; counter++)
                    {
                        string writeDemo = "M" + counter;
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeDemo, "", 65);
                    }

                }
                #endregion

                //****************************************************************************
                //loop through each market
                //****************************************************************************
                for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++) 
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                    CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                    Console.WriteLine("Market: " + cmmMarket.MarketName + " | #" + (marketCounter + 1) + " of " + nielsenMarketList.Length);

                    //get the iac data for the market and calendar
                    CMM.IACData[] iacDataList = CMM.IACData.ListByCalendarMarket(nielsenCalendarID, nielsenMarket.NielsenMarketID);
                    //Filter out the Daypart
                    iacDataList = Array.FindAll(iacDataList, x => x.TallyDayPartStandardID == iacMashupReport.TallyDayPartStandardID);

                    //get list of stations for that market/calendar
                    CMM.NielsenStation[] iacNielsenStationList = CMM.IACData.NielsenStationListByMarketCalendar(nielsenCalendarID, nielsenMarket.NielsenMarketID);

                    for (int stationCounter = 0; stationCounter < iacNielsenStationList.Length; stationCounter++ )
                    {
                        CMM.NielsenStation nielsenStation = iacNielsenStationList[stationCounter];
                        CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, nielsenStation.CMMStationID);
                        CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, cmmStation.FormatID);
                        CMM.Owner cmmOwner = CMM.Owner.Find(cmmOwnerList, cmmStation.OwnerID);

                        Console.WriteLine("----Station: " + nielsenStation.NielsenStationName + " | #" + (stationCounter + 1) + " of " + iacNielsenStationList.Length);

                        CMM.IACData[] iacStationDataList = Array.FindAll(iacDataList, x => x.InternalNielsenStationID == nielsenStation.InternalNielsenStationID);

                        //loop through all the ethnic and see which ones we want to write
                        for (int ethnicCounter = 0; ethnicCounter < ethnicList.Length; ethnicCounter++)
                        {
                            CMM.IACData.Ethnic ethnic = ethnicList[ethnicCounter];

                            //reset the starting points
                            rowIndex++;
                            columnIndex = -1;

                            //write out the market
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName);

                            //write out the station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.NielsenStationName);


                            //write out the ethnic value
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, ethnic.EthnicName);

                            //loop through the genders
                            for (int genderCounter = 0; genderCounter < genderList.Length; genderCounter++)
                            {
                                CMM.IACData.Gender iacGender = genderList[genderCounter];

                                if (((iacGender.GenderValue == 1) && (iacMashupReport.ShowMale)) || ((iacGender.GenderValue == 2) && (iacMashupReport.ShowFemale)))
                                {
                                    for (int ageCounter = lowAge; ageCounter <= highAge; ageCounter++)
                                    {
                                        CMM.IACData[] iacStationDemoList = Array.FindAll(iacStationDataList, x => x.Age == ageCounter);
                                        columnIndex++;

                                        if (iacStationDemoList.Length == 1)
                                        {
                                            CMM.IACData iacData = iacStationDemoList[0];
                                            int dataType = 0;
                                            int estimateValue = iacData.GetValue(iacGender.GenderValue, ethnic.EthnicValue, iacMashupReport.TallyEstimateDefinitionID, ref dataType);

                                            if (estimateValue > 0)
                                            {
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, "center");
                                            }
                                            if (estimateValue == 0)
                                            {
                                                //cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, "center");
                                            }
                                            if (estimateValue < 0)
                                            {
                                                //cmmExcelFile.WriteCellData(rowIndex, columnIndex, "X", "center");
                                            }

                                        }
                                    }
                                }
                            }

                            if (maxColumnIndex < columnIndex)
                            { 
                                maxColumnIndex = columnIndex; 
                            }


                        }

                    }


                }

                //****************************************************************************
                //if we want to make it filterable
                //****************************************************************************
                if (iacMashupReport.MakeFilterable)
                {
                   // cmmExcelFile.SetFilter(0, (rowIndex + 1), 0, (maxColumnIndex + 1));
                }

                //****************************************************************************
                //save file
                //****************************************************************************
                cmmExcelFile.Save();


                //****************************************************************************
                //Build the file download
                //****************************************************************************
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(iacMashupReport.PersonnelID);

                downloadLog.CriticalMassMediaAppID = IACMashup.CriticalMassMediaAppID; ;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = fileName;
                downloadLog.Update("FileName", downloadLog.FileName);
                #endregion

                //****************************************************************************
                //send email
                //****************************************************************************
                #region
                personnel = new Personnel(iacMashupReport.PersonnelID);
                email = new Email(Email.CONNECT, 351);

                if (iacMashupReport.PersonnelID > 0)
                {
                    email.To = personnel.Email;
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                }
                else
                {
                    email.EmailRequestID = 197;
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", "Everyone");
                }

                string groupNum = "";
                switch (iacMashupReport.MarketOptionType)
                {
                    case 1:
                        groupNum = "All Markets";
                        break;
                    case 2:
                        groupNum = "Group 1";
                        break;
                    case 3:
                        groupNum = "Group 2";
                        break;
                    case 4:
                        groupNum = "Group 3";
                        break;
                    case 5:
                        groupNum = "Group 4";
                        break;
                    case 6:
                        groupNum = "Specific Markets";
                        break;


                }

                email.Subject = Functions.cmm_replace(email.Subject, "[BOOK_NAME]", nielsenCalendar.WriteCalendarDate());
                email.Subject = Functions.cmm_replace(email.Subject, "[GROUP_NUM]", groupNum);

                email.Message = Functions.cmm_replace(email.Message, "[GROUP_NUM]", groupNum);
                email.Message = Functions.cmm_replace(email.Message, "[BOOK_NAME]", nielsenCalendar.WriteCalendarDate());
                email.Message = Functions.cmm_replace(email.Message, "[BOOK_NAME]", nielsenCalendar.WriteCalendarDate());
                email.Message = Functions.cmm_replace(email.Message, "[DAYPART]", tallyDayPart.DisplayName);
                email.Message = Functions.cmm_replace(email.Message, "[ESTIMATE]", tallyEstimateDefinition.DisplayName);
                email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download IAC Report"));
                email.CriticalMassMediaAppID = IACMashup.CriticalMassMediaAppID;
                email.AttachmentLocation = fullPath;
                email.Send();
                #endregion
            }

            catch (Exception ex)
            {
                //send email
                #region
                email = new Email(Email.CONNECT, 124);
                email.To = personnel.Email;
                email.CC = Globals.MASTER_EMAIL;
                email.CriticalMassMediaAppID = IACMashup.CriticalMassMediaAppID;
                email.Message = Functions.cmm_replace(email.Message, "[ERROR_MESSAGE]", ex.Message);
                email.Send();
                #endregion

            }
        }
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /*************************************************************************/
        public class Excel
        {

          
        }

        /*************************************************************************/
        /*************************************************************************/
        public class Connect
        {
            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(IACMashup.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.IACMashupAccess))
                {
                    return true;
                }

                return false;
            }

        }

        /*************************************************************************/
        /*************************************************************************/
        public class DionTest
        {
            public static void CreateReport()
            {

                CMM.IACMashup iacMashupReport = new IACMashup();
                iacMashupReport.PersonnelID = 36353;

                //set the values
                iacMashupReport.NielsenCalendarID = 639;
                iacMashupReport.TallyDayPartStandardID = 56; //6a-Mid Mon-Sun
                iacMashupReport.TallyEstimateDefinitionID = 2;//2-AQH Persons, 8-CUME
                
                iacMashupReport.EthnicAll = false;
                iacMashupReport.EthnicBlack = true;
                iacMashupReport.EthnicHispanic = true;
                iacMashupReport.EthnicOther = true;

                iacMashupReport.ShowFemale = true;
                iacMashupReport.ShowMale = true;

                iacMashupReport.LowAge = 12;
                iacMashupReport.HighAge = 75;

                iacMashupReport.MarketOptionType = 2; //all markets; 2-Group 1, 3-Group 2 ; 4-group 3; 5-Gropu 4; 6-Specific Markets

                CMM.IACMashup.BuildReport(iacMashupReport);


            }
        }
    }
}
