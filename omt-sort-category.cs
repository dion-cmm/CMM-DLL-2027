using System;
using System.Data;

namespace CMM
{
    public class OMTSortCategory
    {
        public CMM.SalesOrder SalesOrder = null;
        public int ProjectID = 0;
        public int MediabaseFormatID = 0;
        public int EVPPID = 0;
        public Project.SongCategory[] SongCategoryList = null;

        public bool FilterRecord = false;


        public OMTSortCategory() { }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "OMTSortCategory.LoadRecord(" + function + ")";
            try
            {

                this.SalesOrder = new SalesOrder();
                this.SalesOrder.LoadRecord(row, function);

                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", localFunction));
                this.EVPPID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static Mediabase.MediabaseFormat[] MediabaseFormatList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Mediabase.MediabaseFormat[] list = null;
            int counter = 0;
            string localFunction = "OMTSortCategory.MediabaseFormatList";

            try
            {

                data.StoredProcedure = "OMTSortCategory_Process";
                data.AddParam("@Type", "omt-sort-category-mediabase-format-list");
                dt = data.GetData(true, localFunction);
                list = new Mediabase.MediabaseFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Mediabase.MediabaseFormat();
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
        public static Personnel[] EVPPList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] list = null;
            int counter = 0;
            string localFunction = "OMTSortCategory.EVPPList";

            try
            {

                data.StoredProcedure = "OMTSortCategory_Process";
                data.AddParam("@Type", "omt-sort-category-evpp-list");
                dt = data.GetData(true, localFunction);
                list = new Personnel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Personnel();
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
        public static OMTSortCategory[] GetProjects(string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            OMTSortCategory[] list = null;
            int counter = 0;
            string localFunction = "OMTSortCategory.EVPPList";

            try
            {

                data.StoredProcedure = "OMTSortCategory_Process";
                data.AddParam("@Type", "omt-sort-category-project-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                list = new OMTSortCategory[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new OMTSortCategory();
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
        
        public static OMTSortCategory[] FilterMediabaseFormat(OMTSortCategory[] reportList, string[] mediabaseFormatArray)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                OMTSortCategory report = reportList[counter];
                report.FilterRecord = false;

                for (int mediabaseFormatCounter = 0; mediabaseFormatCounter < mediabaseFormatArray.Length; mediabaseFormatCounter++)
                {
                    int mediabaseFormatID = Functions.cmm_cint(mediabaseFormatArray[mediabaseFormatCounter]);
                    if (mediabaseFormatID > 0)
                    {
                        if (report.MediabaseFormatID == mediabaseFormatID)
                        {
                            report.FilterRecord = true;
                            break; //mediabaseFormatCounter
                        }
                    }
                }
    
            }
            reportList = Array.FindAll(reportList, x => x.FilterRecord == true);
            return reportList;

        }
        public static OMTSortCategory[] FilterEVPP(OMTSortCategory[] reportList, string[] evppArray)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                OMTSortCategory report = reportList[counter];
                report.FilterRecord = false;

                for (int evppCounter = 0; evppCounter < evppArray.Length; evppCounter++)
                {
                    int personnelID = Functions.cmm_cint(evppArray[evppCounter]);
                    if (personnelID > 0)
                    {
                        if (report.EVPPID == personnelID)
                        {
                            report.FilterRecord = true;
                            break; //mediabaseFormatCounter
                        }
                    }
                }

            }
            reportList = Array.FindAll(reportList, x => x.FilterRecord == true);
            return reportList;

        }
        public static OMTSortCategory[] LoadProjectSongCategory(OMTSortCategory[] reportList)
        {
            for (int counter = 0; counter <  reportList.Length; counter++)
            {
                OMTSortCategory report = reportList[counter];
                report.SongCategoryList = Project.SongCategory.List(report.ProjectID);
            }

            return reportList;
        }
        public static CMM.SongCategory[] GetUsedSogCategories(OMTSortCategory[] reportList)
        {
            CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                OMTSortCategory report = reportList[reportCounter];
                for (int projectSongCategoryCounter = 0; projectSongCategoryCounter < report.SongCategoryList.Length; projectSongCategoryCounter++)
                {
                    Project.SongCategory projectSongCategory = report.SongCategoryList[projectSongCategoryCounter];

                    for (int songCategoryCounter = 0; songCategoryCounter < songCategoryList.Length; songCategoryCounter++)
                    {
                        CMM.SongCategory songCategory = songCategoryList[songCategoryCounter];

                        if (songCategory.SongCategoryID == projectSongCategory.SongCategoryID)
                        {
                            songCategory.ValidReord = true;
                        }
                    }
                }
            }

            //now filter out the records we want
            songCategoryList = Array.FindAll(songCategoryList, x => x.ValidReord == true);
            return songCategoryList;

        }
        public static CMM.FileDownloadLog CreateReport(string startDate, string endDate, string mediabaseFormatList, string evppList, int pageID)
        {
            CMM.FileDownloadLog fileDownloadLog = null;

            string[] mediabaseFormatArray = Functions.Split(mediabaseFormatList);
            string[] evppArray = Functions.Split(evppList);

            //get the list by dates
            OMTSortCategory[] projectList = GetProjects(startDate, endDate);
 
            //let's filter out things
            projectList = FilterMediabaseFormat(projectList, mediabaseFormatArray);
            projectList = FilterEVPP(projectList, evppArray);

            //let's get the Project Song Categories for each project
            projectList = LoadProjectSongCategory(projectList);

            //now get the Song Categories that we are using
            CMM.SongCategory[] completeSongCategoryList = GetUsedSogCategories(projectList);


            //let's build excel    

            int userID = CMM.Functions.IntranetUserID();
            string reportName = "OMT_Sort_Category_Report";
            string fullFileName = CMM.Reports.GetFullNamePath(userID, reportName);
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFileName, false);
            string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
            fileDownloadLog = CMM.FileDownloadLog.Add(userID);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);
            fileDownloadLog.Update("PageID", pageID);

            int columnIndex = 0;
            cmmExcel.WriteCellHeader(columnIndex, "Station", "Station");

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Market", "Market");

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Format", "Format");

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "EVPP", "name");

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "OMT Sort Date", "date");

            for (int categoryCounter = 0; categoryCounter < completeSongCategoryList.Length; categoryCounter++)
            {
                CMM.SongCategory songCategory = completeSongCategoryList[categoryCounter];

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, songCategory.SongCategoryName + " #", "",90);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, songCategory.SongCategoryName + " % In","",90);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, songCategory.SongCategoryName + " % Out", "",90);

            }

            int rowIndex = 0; //header = 0 so first increment will be row 1

            for (int reportCounter = 0; reportCounter < projectList.Length; reportCounter++)
            {
                OMTSortCategory report = projectList[reportCounter];
                CMM.Station station = new CMM.Station(report.SalesOrder.StationID);
                CMM.Market market = new Market(report.SalesOrder.MarketID);
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(report.MediabaseFormatID);
                CMM.Personnel personnel = new Personnel(report.EVPPID);

                rowIndex++;
                columnIndex = 0;
                cmmExcel.WriteCellData(rowIndex, columnIndex, station.StationName, "Station");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, market.MarketName, "Market");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, mediabaseFormat.MediabaseFormatName, "Format");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name, "name");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, report.SalesOrder.MusicSortDate, "date");

                for (int categoryCounter = 0; categoryCounter < completeSongCategoryList.Length; categoryCounter++)
                {
                    CMM.SongCategory songCategory = completeSongCategoryList[categoryCounter];

                    double numberInPercent = 0;
                    double numberOutPercent = 0;
                    string numberSongs = "";

                    for (int projectSongCategoryCounter = 0; projectSongCategoryCounter < report.SongCategoryList.Length; projectSongCategoryCounter++)
                    {
                        Project.SongCategory projectSongCategory = report.SongCategoryList[projectSongCategoryCounter];

                        if (projectSongCategory.SongCategoryID == songCategory.SongCategoryID)
                        {
                            numberInPercent = projectSongCategory.MovedInPercentage;
                            numberInPercent = CMM.Functions.RoundDownAt5(numberInPercent * 100, 2);

                            numberOutPercent = projectSongCategory.MovedOutPercentage;
                            numberOutPercent = CMM.Functions.RoundDownAt5(numberOutPercent * 100, 2);

                            numberSongs = projectSongCategory.NumSongs.ToString();
                            break;
                        }

                    }

                    if (numberSongs != "0")

                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(numberSongs), "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(numberInPercent), "number");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(numberOutPercent), "number");
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "", "text");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "", "text");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "", "text");
                    }
                }

            }

            cmmExcel.Save();

            return fileDownloadLog;
        }
    }
}
