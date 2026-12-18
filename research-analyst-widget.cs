using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.Project;
using static CMM.ResearchAnalystReport;
using static CMM.ResearchAnalystWidget;

namespace CMM
{
    public class ResearchAnalystWidget
    {
        /**************************************************************************/
        public const int MasterTableID = 640;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int ResearchAnalystWidgetID = 0;
        public string ResearchAnalystWidgetName = "";
        public string ResearchAnalystWidgetTabName = "";
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;
        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion

        #region
        /**************************************************************************/
        public ResearchAnalystWidget()
        {

        }
        public ResearchAnalystWidget(int researchAnalystWidgetID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ResearchAnalystWidget()";
            try
            {
                data.StoredProcedure = "ResearchAnalystWidget_Process";
                data.AddParam("@Type", "research-analyst-widget-information");
                data.AddParam("@ResearchAnalystWidgetID", researchAnalystWidgetID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "ResearchAnalystWidget.LoadRecord(" + function + ")";
            try
            {

                this.ResearchAnalystWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystWidgetID"));
                this.ResearchAnalystWidgetName = DatabaseConnect.DataRowField(row, "ResearchAnalystWidgetName");
                this.ResearchAnalystWidgetTabName = DatabaseConnect.DataRowField(row, "ResearchAnalystWidgetTabName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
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
            CMM.Data.UpdateField(ResearchAnalystWidget.MasterTableID, fieldName, this.ResearchAnalystWidgetID, fieldValue, trackChanges);
        }
        public static string Update(int researchAnalystWidgetID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ResearchAnalystWidget record = new ResearchAnalystWidget(researchAnalystWidgetID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchAnalystWidget_Process";
                data.AddParam("@Type", "research-analyst-widget-add");
                data.AddParam("@ResearchAnalystWidgetName", this.ResearchAnalystWidgetName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ResearchAnalystWidgetID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.ResearchAnalystWidgetID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.ResearchAnalystWidgetID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record Label");
            }

        }
        public static string Remove(int researchAnalystWidgetID)
        {
            CMM.ResearchAnalystWidget record = new CMM.ResearchAnalystWidget(researchAnalystWidgetID);
            return record.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return "";
        }
        #endregion
        /**************************************************************************/

        /**************************************************************************/
        public static ResearchAnalystWidget[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ResearchAnalystWidget[] theList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystWidget.List()";

            try
            {
                data.StoredProcedure = "ResearchAnalystWidget_Process";
                data.AddParam("@Type", "research-analyst-widget-list");
                dt = data.GetData(true, localFunction);
                theList = new ResearchAnalystWidget[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ResearchAnalystWidget();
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
        public static DropDownData[] DropDownList(ResearchAnalystWidget[] widgetList = null)
        {

            if (widgetList == null)
            {
                widgetList = ResearchAnalystWidget.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[widgetList.Length];

            for (int counter = 0; counter < widgetList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = widgetList[counter].ResearchAnalystWidgetID.ToString();
                dropDownList[counter].DropDownDescription = widgetList[counter].ResearchAnalystWidgetName;
            }

            return dropDownList;

        }
        /**************************************************************************/

        public class CategoryDataDateList
        {
            public string SpinsToDate = "";
            public int NumSpins = 0;

            public CategoryDataDateList()
            {

            }
        }
        public class CategoryData
        {
            public SongCategory SongCategory = null;
            public int[] Hour = new int[24];
            public int[] DayOfWeek = new int[CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS];
            public CategoryDataDateList[] DateList = null;
            public int DION_DELTE_NumUniqueSongs = 0;
            public NPG.Song[] CategorySongList = null;
            public CMM.MediabaseAirPlayLogs[] CategoryAirplayLog = null;

            public bool ValidRecord = false;
            public CategoryData()
            { }

            public static CategoryData[] InitializeFromCategoryList(CMM.SongCategory[] songCategoryList, string startDate, string endDate)
            {
                CMM.SongCategory[] masterSongCategoryList = CMM.SongCategory.List();

                int numDays = Functions.cmm_dateDiff(endDate, startDate);
                numDays++;

                //get a lilst of the valid categories
                for (int masterCounter = 0; masterCounter < masterSongCategoryList.Length; masterCounter++)
                {
                    CMM.SongCategory masterSongCategory = masterSongCategoryList[masterCounter];
                    masterSongCategory.ValidReord = false;

                    for (int songCategoryCounter = 0; songCategoryCounter < songCategoryList.Length; songCategoryCounter++)
                    {
                        CMM.SongCategory songCategory = songCategoryList[songCategoryCounter];

                        if (songCategory.SongCategoryName == masterSongCategory.SongCategoryName)
                        {
                            masterSongCategory.ValidReord = true;
                            break;
                        }

                    }
                }
                masterSongCategoryList = Array.FindAll(masterSongCategoryList, x => x.ValidReord);

                CategoryData[] categoryDataList = new CategoryData[masterSongCategoryList.Length];

                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    categoryDataList[counter] = new CategoryData();
                    categoryDataList[counter].SongCategory = masterSongCategoryList[counter];

                    for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                    {
                        categoryDataList[counter].Hour[hourCounter] = new int();
                        categoryDataList[counter].Hour[hourCounter] = 0;
                    }

                    for (int dayOfWeekCounter = 0; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                    {
                        categoryDataList[counter].DayOfWeek[dayOfWeekCounter] = new int();
                        categoryDataList[counter].DayOfWeek[dayOfWeekCounter] = 0;
                    }

                    categoryDataList[counter].DateList = new CategoryDataDateList[numDays];

                    for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                    {
                        string computeDate = Functions.DateAdd(startDate, "d", dayCounter);

                        categoryDataList[counter].DateList[dayCounter] = new CategoryDataDateList();
                        categoryDataList[counter].DateList[dayCounter].SpinsToDate = Functions.cmm_date(computeDate);
                        categoryDataList[counter].DateList[dayCounter].NumSpins = 0;


                    }

                }

                return categoryDataList;
            }
            public static CategoryData[] BuildCounters(CategoryData[] categoryDataList, CMM.MediabaseAirPlayLogs[] airplayLogList, CMM.NPG.Song[] npgSongList)
            {

                //this builds the song list for the category
                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData categoryData = categoryDataList[categoryCounter];

                    //create a new list based off the master song list, so we can filter on it
                    CMM.NPG.Song[] npgCategorySongList = Array.FindAll(npgSongList, x => x.MediabaseSongID > 0);
                    
                    //create a filtered airplay log off the master song list, so we can filter on it
                    CMM.MediabaseAirPlayLogs[] categoryAirplayLogs = Array.FindAll(airplayLogList, x => x.MediabaseSongID > 0);

                    //loop through the filter list and figure out what songs are in that category
                    #region
                    for (int categorySongCounter = 0; categorySongCounter < npgCategorySongList.Length; categorySongCounter++)
                    {
                        //initialize to FALSE
                        CMM.NPG.Song npgSong = npgCategorySongList[categorySongCounter];
                        npgSong.ValidRecord = false;

                        //if found, then make true
                        if (categoryData.SongCategory.SongCategoryName == npgSong.SongCategoryName)
                        {
                            npgSong.ValidRecord = true;
                        }
;                    }

                    //whe all is done, filter out the good songs
                    npgCategorySongList = Array.FindAll(npgCategorySongList, x => x.ValidRecord);

                    categoryData.CategorySongList = npgCategorySongList;

                    #endregion

                    //loop through the airplay log and figure out what airplay logs are in the category
                    for (int airplayCounter = 0; airplayCounter < categoryAirplayLogs.Length; airplayCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = categoryAirplayLogs[airplayCounter];
                        airPlayLog.ValidRecord = false;

                        CMM.NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(categoryData.CategorySongList, airPlayLog.MediabaseSongID);

                        if (npgSong.MediabaseSongID > 0)
                        {
                            airPlayLog.ValidRecord = true;
                        }

                    }

                    //whe all is done, filter out the good airplay logs
                    categoryAirplayLogs = Array.FindAll(categoryAirplayLogs, x => x.ValidRecord);
                    categoryData.CategoryAirplayLog = categoryAirplayLogs;


                }

                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData categoryData = categoryDataList[categoryCounter];

                    for (int airplayCounter = 0; airplayCounter < airplayLogList.Length; airplayCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = airplayLogList[airplayCounter];

                        CMM.NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(npgSongList, airPlayLog.MediabaseSongID);

                        if (npgSong.MediabaseSongID > 0)
                        {
                            if (categoryData.SongCategory.SongCategoryName == npgSong.SongCategoryName)
                            {
                                categoryData.Hour[airPlayLog.HourPart]++;
                                categoryData.DayOfWeek[airPlayLog.DayOfWeek]++;

                                string airPlayLogDate = Functions.cmm_date(airPlayLog.MonitorDateTime);

                                for (int dateCounter = 0; dateCounter < categoryData.DateList.Length; dateCounter++)
                                {
                                    CategoryDataDateList categoryDataDate = categoryData.DateList[dateCounter];

                                    string categoryDate = Functions.cmm_date(categoryDataDate.SpinsToDate);

                                    if (categoryDate == airPlayLogDate)
                                    {
                                        categoryDataDate.NumSpins++;
                                    }
                                }
                            }


                        }
                    }


                }



                return categoryDataList;
            }


            //**************************************************************************************//        
            public double PercentOfHour(CategoryData[] categoryDataList, int hour)
            {
                int totalSpins = 0;
                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData1 = categoryDataList[counter];
                    int hourSpins = categoryData1.Hour[hour];
                    totalSpins += hourSpins;
                }

                double percentageOfSpins = Functions.cmm_divide(this.Hour[hour], totalSpins);
                return percentageOfSpins;

            }
            public double PercentOfCategoryByHour(int hour)
            {
                int totalSpins = this.TotalByCategoryByHour();


                double percentageOfCategory = Functions.cmm_divide(this.Hour[hour], totalSpins);
                return percentageOfCategory;

            }
            public int TotalByCategoryByHour()
            {
                int totalSpins = 0;
                for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                {
                    totalSpins += this.Hour[hourCounter];
                }
                return totalSpins;
            }
            //**************************************************************************************//        

            //**************************************************************************************//        
            public double PercentOfDayOfWeek(CategoryData[] categoryDataList, int dayOfWeek)
            {
                int totalSpins = 0;
                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData1 = categoryDataList[counter];
                    int dayOfWeekSpins = categoryData1.DayOfWeek[dayOfWeek];
                    totalSpins += dayOfWeekSpins;
                }

                double percentageOfSpins = Functions.cmm_divide(this.DayOfWeek[dayOfWeek], totalSpins);
                return percentageOfSpins;

            }
            public double PercentOfCategoryByDayOfWeek(int dayOfWeek)
            {
                int totalDayOfWeekSpins = this.TotalByCategoryByDayOfWeek();


                double percentageOfCategory = Functions.cmm_divide(this.DayOfWeek[dayOfWeek], totalDayOfWeekSpins);
                return percentageOfCategory;

            }
            public double PercentOfDate(CategoryData[] categoryDataList, int dateCounter)
            {
                int totalSpins = 0;
                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData1 = categoryDataList[counter];
                    int dateSpins = categoryData1.DateList[dateCounter].NumSpins;
                    totalSpins += dateSpins;
                }

                double percentageOfSpins = Functions.cmm_divide(this.DateList[dateCounter].NumSpins, totalSpins);
                return percentageOfSpins;

            }
            public int TotalByCategoryByDayOfWeek()
            {
                int totalSpins = 0;
                for (int dayOfWeekCounter = 1; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                {
                    totalSpins += this.DayOfWeek[dayOfWeekCounter];
                }
                return totalSpins;
            }
            //**************************************************************************************//        

            //**************************************************************************************//        
            public double PercentOfCategoryByDate(int dateCounter)
            {
                int totalDateSpins = this.TotalByCategoryByDate();


                double percentageOfCategory = Functions.cmm_divide(this.DateList[dateCounter].NumSpins, totalDateSpins);
                return percentageOfCategory;

            }
            public int TotalByCategoryByDate()
            {
                int totalSpins = 0;
                for (int dayCounter = 0; dayCounter < this.DateList.Length; dayCounter++)
                {
                    totalSpins += this.DateList[dayCounter].NumSpins;
                }
                return totalSpins;
            }
            //**************************************************************************************//        


            //**************************************************************************************//        
            public static int TotalByHour(CategoryData[] categoryDataList, int hour)
            {
                int totalSpins = 0;

                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData = categoryDataList[counter];
                    totalSpins += categoryData.Hour[hour];
                }

                return totalSpins;
            }
            public static int TotalByDayOfWeek(CategoryData[] categoryDataList, int dayOfWeek)
            {
                int totalDayOfWeekSpins = 0;

                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData = categoryDataList[counter];
                    totalDayOfWeekSpins += categoryData.DayOfWeek[dayOfWeek];
                }

                return totalDayOfWeekSpins;
            }
            public static int TotalByDate(CategoryData[] categoryDataList, int dayCounter)
            {
                int totalDateSpins = 0;

                for (int counter = 0; counter < categoryDataList.Length; counter++)
                {
                    CategoryData categoryData = categoryDataList[counter];
                    totalDateSpins += categoryData.DateList[dayCounter].NumSpins;
                }

                return totalDateSpins;
            }
            //**************************************************************************************//        

            //**************************************************************************************//        
            public int UniqueSongsByHour(int hour)
            {
                CMM.NPG.Song[] filteredSongList = Array.FindAll(this.CategorySongList, x => x.MediabaseSongID > 0);
                for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = filteredSongList[songCounter];
                    npgSong.ValidRecord = false;
                }

                for (int counter = 0; counter <  this.CategoryAirplayLog.Length; counter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = this.CategoryAirplayLog[counter];
                    if (airplayLog.HourPart == hour)
                    {
                        for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                        {
                            CMM.NPG.Song npgSong = filteredSongList[songCounter];
                            if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                            {
                                npgSong.ValidRecord = true;
                            }
                        }
                    }
                }

                filteredSongList = Array.FindAll(filteredSongList, x => x.ValidRecord);
                return filteredSongList.Length;
            }
            public static int UniqueSongsByHour(CategoryData[] categoryDataList, int hour)
            {

                CMM.NPG.Song[] masterSongList = new NPG.Song[0];
                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData category = categoryDataList[categoryCounter];

                    masterSongList = CMM.NPG.CombineTwoNPGSongList(masterSongList, category.CategorySongList,true);
                }

                for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = masterSongList[songCounter];
                    npgSong.ValidRecord = false;
                }


                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData categoryData = categoryDataList[categoryCounter];

                    for (int counter = 0; counter < categoryData.CategoryAirplayLog.Length; counter++)
                    {
                        CMM.MediabaseAirPlayLogs airplayLog = categoryData.CategoryAirplayLog[counter];
                        if (airplayLog.HourPart == hour)
                        {
                            for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                            {
                                CMM.NPG.Song npgSong = masterSongList[songCounter];
                                if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                                {
                                    npgSong.ValidRecord = true;
                                }
                            }
                        }
                    }

                }

                masterSongList = Array.FindAll(masterSongList, x => x.ValidRecord);
                return masterSongList.Length;

            }

            //**************************************************************************************//
            //
            //**************************************************************************************//        
            public int NumUniqueSongsByCategory()
            {                
                return this.CategorySongList.Length;
            }


            /**************************************************************************************/
            /*        DAY OF WEEK COUNTS */
            /**************************************************************************************/
            #region
            public int NumUniqueSongsByDayOfWeek(int dayOfWeek)
            {
                CMM.NPG.Song[] filteredSongList = Array.FindAll(this.CategorySongList, x => x.MediabaseSongID > 0);
                for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = filteredSongList[songCounter];
                    npgSong.ValidRecord = false;
                }

                for (int counter = 0; counter < this.CategoryAirplayLog.Length; counter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = this.CategoryAirplayLog[counter];
                    if (airplayLog.DayOfWeek == dayOfWeek)
                    {
                        for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                        {
                            CMM.NPG.Song npgSong = filteredSongList[songCounter];
                            if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                            {
                                npgSong.ValidRecord = true;
                            }
                        }
                    }
                }

                filteredSongList = Array.FindAll(filteredSongList, x => x.ValidRecord);
                return filteredSongList.Length;
            }
            public static int NumUniqueSongsByDayOfWeek(CategoryData[] categoryDataList, int dayOfWeek)
            {

                CMM.NPG.Song[] masterSongList = new NPG.Song[0];
                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData category = categoryDataList[categoryCounter];

                    masterSongList = CMM.NPG.CombineTwoNPGSongList(masterSongList, category.CategorySongList, true);
                }

                for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = masterSongList[songCounter];
                    npgSong.ValidRecord = false;
                }


                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData categoryData = categoryDataList[categoryCounter];

                    for (int counter = 0; counter < categoryData.CategoryAirplayLog.Length; counter++)
                    {
                        CMM.MediabaseAirPlayLogs airplayLog = categoryData.CategoryAirplayLog[counter];
                        if (airplayLog.DayOfWeek == dayOfWeek)
                        {
                            for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                            {
                                CMM.NPG.Song npgSong = masterSongList[songCounter];
                                if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                                {
                                    npgSong.ValidRecord = true;
                                }
                            }
                        }
                    }

                }

                masterSongList = Array.FindAll(masterSongList, x => x.ValidRecord);
                return masterSongList.Length;

            }
            #endregion

            /**************************************************************************************/
            /*        DATE COUNTS */
            /**************************************************************************************/
            #region
            public int NumUniqueSongsByDate(string reportDate)
            {
                //make sure it's in proper format
                reportDate = Functions.cmm_date(reportDate);

                CMM.NPG.Song[] filteredSongList = Array.FindAll(this.CategorySongList, x => x.MediabaseSongID > 0);
                for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = filteredSongList[songCounter];
                    npgSong.ValidRecord = false;
                }

                for (int counter = 0; counter < this.CategoryAirplayLog.Length; counter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = this.CategoryAirplayLog[counter];
                    string airplayLogDate = Functions.cmm_date(airplayLog.MonitorDateTime);
                    if (airplayLogDate == reportDate)
                    {
                        for (int songCounter = 0; songCounter < filteredSongList.Length; songCounter++)
                        {
                            CMM.NPG.Song npgSong = filteredSongList[songCounter];
                            if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                            {
                                npgSong.ValidRecord = true;
                            }
                        }
                    }
                }

                filteredSongList = Array.FindAll(filteredSongList, x => x.ValidRecord);
                return filteredSongList.Length;
            }
            public static int NumUniqueSongsByDate(CategoryData[] categoryDataList, string reportDate)
            {
                reportDate = Functions.cmm_date(reportDate);

                CMM.NPG.Song[] masterSongList = new NPG.Song[0];
                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData category = categoryDataList[categoryCounter];

                    masterSongList = CMM.NPG.CombineTwoNPGSongList(masterSongList, category.CategorySongList, true);
                }

                for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                {
                    CMM.NPG.Song npgSong = masterSongList[songCounter];
                    npgSong.ValidRecord = false;
                }


                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData categoryData = categoryDataList[categoryCounter];

                    for (int counter = 0; counter < categoryData.CategoryAirplayLog.Length; counter++)
                    {
                        CMM.MediabaseAirPlayLogs airplayLog = categoryData.CategoryAirplayLog[counter];
                        string airplayLogDate = Functions.cmm_date(airplayLog.MonitorDateTime);
                        if (airplayLogDate == reportDate)
                        {
                            for (int songCounter = 0; songCounter < masterSongList.Length; songCounter++)
                            {
                                CMM.NPG.Song npgSong = masterSongList[songCounter];
                                if (npgSong.MediabaseSongID == airplayLog.MediabaseSongID)
                                {
                                    npgSong.ValidRecord = true;
                                }
                            }
                        }
                    }

                }

                masterSongList = Array.FindAll(masterSongList, x => x.ValidRecord);
                return masterSongList.Length;

            }
            #endregion

            //**************************************************************************************//        
            //**************************************************************************************//        
            public static int TotalUniqueSongs(CategoryData[] categoryDataList)
            {

                CMM.NPG.Song[] masterSongList = new NPG.Song[0];
                for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                {
                    CategoryData category = categoryDataList[categoryCounter];

                    masterSongList = CMM.NPG.CombineTwoNPGSongList(masterSongList, category.CategorySongList, true);
                }

                return masterSongList.Length;

            }

            //**************************************************************************************//  

        }
    }

   
}
