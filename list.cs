using System;
using System.Data;
namespace CMM
{
    public class List
    {


        public static CMM.DropDownData[] DropDownList(string type, int uniqueID = 0)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];

            switch  (type)
            {
                case "MarketList":
                    dropDownList = CMM.Market.DropDownList();
                    break;
                
                case "ProjectTypeList":
                    //ProjectType_DropDown(sValue)
                    break;
                case "YearList":
                    dropDownList = YearDropDown();
                    break;
                case "YesNo":
                    dropDownList = YesNo();
                    break;
                case "OMTQuarterlyPullYearQuarterList":
                    dropDownList = QuarterlyDataPull.QuarterlyPullYearQuarterList(Globals.OMT);
                    break;
                case "OMTQuarterlyPullFormatList":
                    dropDownList = QuarterlyDataPull.QuarterlyPullFormatList(Globals.OMT);
                   break;
                case "OMTFormatList":
                   dropDownList = OMTFormatList();
                   break;
                case "OMTMarketList":
                   dropDownList = OMTMarketList();
                   break;
                case "OMTStationList":
                   dropDownList = OMTStationList();
                   break;
                case "QuarterList":
                case "OMTQuarterList":
                   dropDownList = OMTQuarterList();
                   break;
                case "MonthList":
                    dropDownList = MonthDropDown();
                    break;
                
                case "EmailTemplates":
                    dropDownList = EmailTemplate.DropDownList(0);
                    break;
                case "Language":
                    dropDownList = Language();
                    break;
            }

            return dropDownList;
        }
   
        public static CMM.DropDownData[] YearDropDown(string zeroValue = "--Select Year--")
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[101];
            int year = DateTime.Now.Year;

            if (DateTime.Now.Month > 9)
            {
                year++;
            }

            
            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = zeroValue;

            for (int counter = 1; counter <= 100; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                int tempValue = (year - counter + 1);

                dropDownList[counter].DropDownValue = tempValue.ToString();
                dropDownList[counter].DropDownDescription = tempValue.ToString();
            }

            return dropDownList;


        }
        public static CMM.DropDownData[] MonthDropDown(string zeroValue = "-- Select Month --")
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[13];
            int year = DateTime.Now.Year;

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = zeroValue;

            for (int counter = 1; counter <=12; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();

                System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
                string tempMonthName = mfi.GetMonthName(counter);
                dropDownList[counter].DropDownValue = counter.ToString();
                dropDownList[counter].DropDownDescription = tempMonthName;
            }

            return dropDownList;


        }

        public static CMM.DropDownData[] MonthDropDownWithHoliday(string zeroValue = "-- Select Month --")
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[14];
            int year = DateTime.Now.Year;

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = zeroValue;

            for (int counter = 1; counter <= 13; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();

                System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
                dropDownList[counter].DropDownValue = counter.ToString();

                if (counter == 13)
                {
                    dropDownList[counter].DropDownDescription = "Holiday";

                }
                else

                {
                    string tempMonthName = mfi.GetMonthName(counter);

                    dropDownList[counter].DropDownDescription = tempMonthName;
                }
            }

            return dropDownList;


        }

        public static CMM.DropDownData[] IACWeekDropDownList()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[6];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "99";
            dropDownList[0].DropDownDescription = "-- Full Month --";

            for (int counter = 1; counter <= 5; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = counter.ToString();
                dropDownList[counter].DropDownDescription = counter.ToString();

            }

            return dropDownList;


        }
        public static CMM.DropDownData[] YesNo()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[2];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "1";
            dropDownList[0].DropDownDescription = "Yes";
            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "0";
            dropDownList[1].DropDownDescription = "No";
            return dropDownList;



        }

        public static CMM.DropDownData[] MediaType()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[3];
            int recordCounter = 0;

            for (int counter = 1; counter <=3; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = counter.ToString();
                dropDownList[recordCounter].DropDownDescription = CMM.Functions.MediaType(counter);
                recordCounter++;

            }
            
            return dropDownList;



        }
        public static CMM.DropDownData[] Language()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[3];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = Globals.LANGUAGE_ENGLISH.ToString();
            dropDownList[0].DropDownDescription = "English";

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = Globals.LANGUAGE_SPANISH.ToString();
            dropDownList[1].DropDownDescription = "Spanish";

            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = Globals.LANGUAGE_BOTH.ToString();
            dropDownList[2].DropDownDescription = "English and Spanish";
            
            return dropDownList;



        }
        public static CMM.DropDownData[] SurveyOnlineListTypes()

        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "SurveyActive_List";
                data.AddParam("@Type", "project-type");
                dt = data.GetData(true, "List.SurveyOnlineListTypes");

                dropDownList = new CMM.DropDownData[dt.Rows.Count + 5];

                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "0";
                dropDownList[counter].DropDownDescription = "-- All Active Projects --";
                counter++;

                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "ProjectTypeID","List.SurveyOnlineListTypes");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "ProjectTypeName", "List.SurveyOnlineListTypes");
                    counter++;                   
                }
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "-1";
                dropDownList[counter].DropDownDescription = "Research.FM Only (No Intranet Project)";
                counter++;

                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "-2";
                dropDownList[counter].DropDownDescription = "Templates";
                counter++;

                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "-4";
                dropDownList[counter].DropDownDescription = "Project Templates";
                counter++;

                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "-5";
                dropDownList[counter].DropDownDescription = "Template (Modules)";
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.SurveyOnlineListTypes", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
       
        public static CMM.DropDownData[] OMTFormatList()
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "DropDown_Process";
                data.AddParam("@Type", "omt-format-list");
                dt = data.GetData(true, "List.OMTFormatList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "FormatID", "List.OMTFormatList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "Format", "List.OMTFormatList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.OMTFormatList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] OMTMarketList()
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "DropDown_Process";
                data.AddParam("@Type", "omt-market-list");
                dt = data.GetData(true, "List.OMTMarketList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "MarketID", "List.OMTMarketList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "MarketName", "List.OMTMarketList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.OMTMarketList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] OMTStationList()
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "DropDown_Process";
                data.AddParam("@Type", "omt-station-list");
                dt = data.GetData(true, "List.OMTStationList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "StationID", "List.OMTStationList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "StationName", "List.OMTStationList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.OMTStationList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] CalloutStationList()
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "DropDown_Process";
                data.AddParam("@Type", "callout-station-list");
                dt = data.GetData(true, "List.CalloutStationList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count + 1];

                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = "0";
                dropDownList[counter].DropDownDescription = "-- None --";
                counter++;
                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "StationID", "List.CalloutStationList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "StationName", "List.CalloutStationList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.CalloutStationList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] OMTQuarterList()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[5];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "";
            dropDownList[0].DropDownDescription = "N/A";
            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "Q1";
            dropDownList[1].DropDownDescription = "Q1";
            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = "Q2";
            dropDownList[2].DropDownDescription = "Q2";
            dropDownList[3] = new CMM.DropDownData();
            dropDownList[3].DropDownValue = "Q3";
            dropDownList[3].DropDownDescription = "Q3";
            dropDownList[4] = new CMM.DropDownData();
            dropDownList[4].DropDownValue = "Q4";
            dropDownList[4].DropDownDescription = "Q4";
            return dropDownList;



        }
        public static CMM.DropDownData[] QuarterList()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[5];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "";
            dropDownList[0].DropDownDescription = "All";
            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "Q1";
            dropDownList[1].DropDownDescription = "Q1";
            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = "Q2";
            dropDownList[2].DropDownDescription = "Q2";
            dropDownList[3] = new CMM.DropDownData();
            dropDownList[3].DropDownValue = "Q3";
            dropDownList[3].DropDownDescription = "Q3";
            dropDownList[4] = new CMM.DropDownData();
            dropDownList[4].DropDownValue = "Q4";
            dropDownList[4].DropDownDescription = "Q4";
            return dropDownList;



        }
        public static CMM.DropDownData[] MarketStationList(int marketID)
        {
            CMM.Station[] stationList = CMM.Market.StationList(marketID,true);

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[stationList.Length];

            for (int counter = 0; counter < stationList.Length;counter++ )
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = stationList[counter].StationID.ToString();
                dropDownList[counter].DropDownDescription = stationList[counter].StationName;
            }
                
            return dropDownList;



        }

        public static CMM.DropDownData[] TimeHourList()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[24];

            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = counter.ToString();
                string hourlyName = Functions.HourlyName(counter);
                dropDownList[counter].DropDownDescription = hourlyName;

            }


            return dropDownList;



        }
        public static CMM.DropDownData[] ProjectType(bool showAllOption = false)
        {
            CMM.ProjectType[] projectTypeList = CMM.ProjectType.List();
            CMM.DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (showAllOption)
            {
                dropDownList = new CMM.DropDownData[projectTypeList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "-- All Project Types --";
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[projectTypeList.Length];
            }

            for (int counter = 0; counter < projectTypeList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = projectTypeList[counter].ProjectTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = projectTypeList[counter].ProjectTypeName;
                recordCounter++;
           }

            return dropDownList;



        }
        public static CMM.DropDownData[] SalesOrderByProjectType(int year, int projectTypeID)
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-by-projecttype");
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "List.SalesOrderByProjectType");
                dropDownList = new CMM.DropDownData[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "SalesOrderID", "List.SalesOrderByProjectType");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "SalesOrderName", "List.SalesOrderByProjectType");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("List.OMTMarketList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] Market()
        {
            CMM.DropDownData[] dropDownList = CMM.Market.DropDownList();
            return dropDownList;
        }
        public static CMM.DropDownData[] DayOfWeek()
        {

            CMM.DropDownData[] dropDownList = null;

            int optionCounter = -1;
            dropDownList = new CMM.DropDownData[8];

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_NA.ToString();
            dropDownList[optionCounter].DropDownDescription = "N/A";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_SATURDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Saturday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_SUNDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Sunday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_MONDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Monday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_TUESDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Tuesday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_WEDNESDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Wednesday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_THURSDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Thursday";

            optionCounter++;
            dropDownList[optionCounter] = new CMM.DropDownData();
            dropDownList[optionCounter].DropDownValue = Globals.DAY_OF_WEEK_FRIDAY.ToString();
            dropDownList[optionCounter].DropDownDescription = "Friday";

            return dropDownList;

        }
        public static CMM.DropDownData[] AuditPassFailList()
        {

            CMM.DropDownData[] dropDownList = null;

            dropDownList = new CMM.DropDownData[3];
            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = Functions.PassFail(0);
            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "1";
            dropDownList[1].DropDownDescription = Functions.PassFail(1);
            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = "2";
            dropDownList[2].DropDownDescription = Functions.PassFail(2);
          
            return dropDownList;

        }
      
        public static CMM.DropDownData[] ResponseList(ResponseList[] responseList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[responseList.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- None --";

            for (int counter = 0; counter < responseList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = responseList[counter].OptionValue;
                dropDownList[rowCounter].DropDownDescription = responseList[counter].EnglishOptionText;
            }

            return dropDownList;



        }
        public static CMM.DropDownData[] SurveyQuestionType()
        {
            CMM.DropDownData[] dropDownList = null;

            CMM.SurveyQuestionType[] questionTypeList = CMM.SurveyQuestionType.List();

            dropDownList = new CMM.DropDownData[questionTypeList.Length];

            for (int counter = 0; counter < questionTypeList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = questionTypeList[counter].QuestionTypeID.ToString();
                dropDownList[counter].DropDownDescription = questionTypeList[counter].Type;

            }
            
            return dropDownList;


        }
     
        public static CMM.DropDownData[] DispositionCodeList(int statusType)
        {
            CMM.DropDownData[] dropDownList = null;

            CMM.Disposition[] theList = null;
            int recordCounter = 0;

            switch (statusType)
            {
                case 1:
                    theList = CMM.Disposition.UserStatusList();
                    break;
                case 2:
                    theList = CMM.Disposition.List();
                  break;
                default:
                    dropDownList = new CMM.DropDownData[0];
                    return dropDownList;
            }

            dropDownList = new CMM.DropDownData[theList.Length + 1];


            dropDownList[recordCounter] = new CMM.DropDownData();
            dropDownList[recordCounter].DropDownValue = "";
            dropDownList[recordCounter].DropDownDescription = "--None--";
            
            for (int counter = 0; counter < theList.Length; counter++)
            {
                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = theList[counter].DispositionCode;
                dropDownList[recordCounter].DropDownDescription = theList[counter].DispositionCode + "-" + theList[counter].Description;
            }

            return dropDownList;


        }
        public static CMM.DropDownData[] SurveyPanelList(bool showAllOption = false)
        {
            CMM.DropDownData[] dropDownList = null;
            int recordCounter = 0;
            CMM.SurveyPanel[] theList = CMM.SurveyPanel.List();

            if (showAllOption)
            {
                dropDownList = new CMM.DropDownData[theList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "-- All Survey Panels --";
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[theList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = theList[counter].SurveyPanelID.ToString();
                dropDownList[recordCounter].DropDownDescription = theList[counter].SurveyPanelName;
                recordCounter++;
            }

            return dropDownList;


        }
        public static CMM.DropDownData[] SurveySurveyPanelList(int surveyID, bool showAllOption = false)
        {
            CMM.SurveyPanel[] surveyPanelList = CMM.Project.SurveyReprocessQuotas.SurveySurveyPanelList(surveyID);

            CMM.DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (showAllOption)
            {
                dropDownList = new CMM.DropDownData[surveyPanelList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "-- All Survey Panels --";
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[surveyPanelList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyPanelList[counter].SurveyPanelID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyPanelList[counter].SurveyPanelName;
                recordCounter++;
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] Race()
        {
            CMM.DropDownData[] dropDownList = null;

            dropDownList = new CMM.DropDownData[6];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = "N/A";

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = Globals.RACE_WHITE.ToString();
            dropDownList[1].DropDownDescription = Functions.cmm_race(Globals.RACE_WHITE);

            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = Globals.RACE_BLACK.ToString();
            dropDownList[2].DropDownDescription = Functions.cmm_race(Globals.RACE_BLACK);

            dropDownList[3] = new CMM.DropDownData();
            dropDownList[3].DropDownValue = Globals.RACE_HISPANIC.ToString();
            dropDownList[3].DropDownDescription = Functions.cmm_race(Globals.RACE_HISPANIC);

            dropDownList[4] = new CMM.DropDownData();
            dropDownList[4].DropDownValue = Globals.RACE_ASIAN.ToString();
            dropDownList[4].DropDownDescription = Functions.cmm_race(Globals.RACE_ASIAN);

            dropDownList[5] = new CMM.DropDownData();
            dropDownList[5].DropDownValue = Globals.RACE_OTHER.ToString();
            dropDownList[5].DropDownDescription = Functions.cmm_race(Globals.RACE_OTHER);



            return dropDownList;
        }
        public static CMM.DropDownData[] Sex()
        {
            CMM.DropDownData[] dropDownList = null;

            dropDownList = new CMM.DropDownData[3];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = "N/A";

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "1";
            dropDownList[1].DropDownDescription = "Male";

            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = "2";
            dropDownList[2].DropDownDescription = "Female";

            return dropDownList;


        }
        public static CMM.DropDownData[] FontSize()
        {
            CMM.DropDownData[] dropDownList = null;

            dropDownList = new CMM.DropDownData[3];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "0";
            dropDownList[0].DropDownDescription = Functions.FontSize(0);

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "1";
            dropDownList[1].DropDownDescription = Functions.FontSize(1);

            dropDownList[2] = new CMM.DropDownData();
            dropDownList[2].DropDownValue = "2";
            dropDownList[2].DropDownDescription = Functions.FontSize(2);

            return dropDownList;


        }
        
        public static CMM.DropDownData[] SurveyQuotaList(int projectID, Project project = null)
        {

            if (project == null)
            {
                project = new CMM.Project(projectID);
            }

            project.LoadQuotas();

            int numQuotas = 0;


            for (int counter = 0; counter < project.Quotas.Length; counter++)
            {
                CMM.QuotaGroup quotaGroup = project.Quotas[counter];
                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                {
                    numQuotas++;
                }
            }

            int recordCounter = 0;
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[numQuotas];
            for (int counter = 0; counter < project.Quotas.Length; counter++)
            {
                CMM.QuotaGroup quotaGroup = project.Quotas[counter];
                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++ )
                {
                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = quota.QuotaID.ToString();
                    dropDownList[recordCounter].DropDownDescription = quota.QuotaName;
                    recordCounter++;
                }
            }
            
            return dropDownList;

        }
        public static CMM.DropDownData[] ClusterRenumberType()

        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[3];

            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
              
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = counter.ToString();
                dropDownList[counter].DropDownDescription = Functions.ClusterRenumberType(counter);
            }
            return dropDownList;
            
        }
       public static CMM.DropDownData[] DELETE_HookLinkType()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[2];
                        
            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "1";
            dropDownList[0].DropDownDescription = "CMM";

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "2";
            dropDownList[1].DropDownDescription = "HookExchange";


            return dropDownList;


        }
    }
}
