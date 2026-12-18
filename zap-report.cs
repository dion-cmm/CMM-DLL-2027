
using System;
using System.IO;

using GrapeCity.Documents.Excel;

namespace CMM
{
    public class ZapReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 139;
        /*************************************************************************/

        //glboal setting - zap report location = 121

        public ZapReport()
        { }
     
        /******************************************************************************/
        public static void ProcessFiles()
        {
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ZapReport.CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();       
            #endregion

            //get a list of files to process
            string[] fileList = GetfileList();
            string processingFolderLocation = ZapReport.ProcessingFolderLocation();


            //now begin processing each file
            int numRecords = 0;
            foreach (string fileName in fileList)
            {
                if (CMM.Functions.cmm_stringExists(fileName, "Music Monitor"))
                {
                    ProcessMusicMonitorFile(fileName, processingFolderLocation);
                    numRecords++;
                }

                if (CMM.Functions.cmm_stringExists(fileName, "GRC Analysis"))
                {
                      ProcessGRCAnalyasisFile(fileName, processingFolderLocation);
                    numRecords++;
                }
            }

            /********************************************************/
            /* close the processing log */
            /********************************************************/
            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed - Processed " + numRecords + " report(s)";
            cmmApp.UpdateProcessingLog(true, true);
        }
        public static void ProcessMusicMonitorFile(string fileName, string processingFolderLocation)
        {
            //get the file information
            FileInfo fileInfo = new FileInfo(fileName);

            try
            {
 
                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                GrapeCity.Documents.Excel.Workbook workBook = new GrapeCity.Documents.Excel.Workbook();
                workBook.Open(fileName: fileInfo.FullName);

                //get the first sheet to work with
                IWorksheet workSheet = workBook.Worksheets[0]; //get the first sheet
                int totalRows = workSheet.Rows.Count;

                //get the format name
                string formatName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 6, 0);

                //get target demo
                string targetDemoName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 9, 3);

                //get target demo
                string monitorDates = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 1, 0);

                //now loop through each row until we are done
                for (int rowCounter = 11; rowCounter < totalRows; rowCounter++)
                {
                    //get station name
                    bool processRecord = true;
                    string stationName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 0);
                    string marketName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 1);
                    string ownerName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 2);

                    //if the first column has data, but the second column does not, then we are done looking at stations
                    if ((!string.IsNullOrEmpty(stationName)) && (string.IsNullOrEmpty(marketName)))
                    {
                        break;
                    }

                    //Don't process Premium Choice Stations or if there is now station
                    if (marketName == "Premium Choice")
                    {
                        processRecord = false;
                    }

                    //if we don't have station name
                    if (string.IsNullOrEmpty(stationName))
                    {
                        processRecord = false;
                    }

                    //check and don't process if it's not an FM or AM station
                    if (processRecord)
                    {
                        if ((Functions.cmm_right(stationName, 3) != "-FM") && (Functions.cmm_right(stationName, 3) != "-AM"))
                        {
                            processRecord = false;
                        }
                    }

                    //only process records that we want
                    if (processRecord)
                    {
                        //otherwise let's get some information
                        CMM.Station station = CMM.Station.FindStationExact_V2(stationName);
                        if (station.StationID > 0)
                        {

                            //let's reset all the station data so it's blanked out so we don't have outstanding data
                            ZapReport.MusicMonitorResetData(station.StationID);

                            station.Update("TargetDemo", targetDemoName);

                            //update the file name
                            station.Update("MusicMonitorFilename", fileInfo.Name);

                            station.Update("MusicMonitorDateRange", monitorDates);


                            //get targetRank and clear out any "t" tie value, and update station information
                            string targetRank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 3);
                            targetRank = Functions.cmm_replace(targetRank, "t", "");
                            station.Update("TargetRank", CMM.Functions.cmm_cint(targetRank));

                            //get 1834Rank and clear out any "t" tie value, and update station information
                            string p1834Rank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 4);
                            p1834Rank = Functions.cmm_replace(p1834Rank, "t", "");
                            station.Update("P1834Rank", CMM.Functions.cmm_cint(p1834Rank));

                            //get p2554Rank and clear out any "t" tie value, and update station information
                            string p2554Rank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 6);
                            p2554Rank = Functions.cmm_replace(p2554Rank, "t", "");
                            station.Update("P2534Rank", CMM.Functions.cmm_cint(p2554Rank));

                            //Update AverageAGe
                            string averageAge = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 15);
                            station.Update("AverageAge", CMM.Functions.cmm_csng(averageAge));


                            string marketBlackPercentage = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 22);
                            marketBlackPercentage = Functions.cmm_replace(marketBlackPercentage, "%", "");
                            marketBlackPercentage = CMM.Functions.cmm_cstr(Functions.cmm_replace(marketBlackPercentage, " ", ""));
                            double blackPercentage = Functions.cmm_divide(marketBlackPercentage, 100);
                            station.Update("MarketBlackPercent", blackPercentage);

                            string marketHispanicPercentage = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 24);
                            marketHispanicPercentage = Functions.cmm_replace(marketHispanicPercentage, "%", "");
                            marketHispanicPercentage = CMM.Functions.cmm_cstr(Functions.cmm_replace(marketHispanicPercentage, " ", ""));
                            double hispanicPercentage = Functions.cmm_divide(marketHispanicPercentage, 100);
                            station.Update("MarketHispanicPercent", hispanicPercentage);

                            string averageEra = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 39);
                            station.Update("AverageEraYear", CMM.Functions.cmm_csng(averageEra));

                            string averageGold = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 51);
                            station.Update("AverageGoldYear", CMM.Functions.cmm_csng(averageGold));


                            //let's update the information
                            station.Update("MusicMonitorLastUpdated", "getdate()");

                        }
                        else
                        {
                            //add station
                            station = new Station();
                        }

                    }



                }


                //when done, copy the folder

                string copyFileName = processingFolderLocation + fileInfo.Name;
                Functions.FileCopy(fileName, copyFileName, true);
            }
            catch (Exception ex)
            {
                Log log = new Log("ZapReport Processing", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.AddNote("FileName", fileInfo.Name);
                log.sendEmail = true;
                log.ErrorLog();
                
            }


        }
        public static void ProcessGRCAnalyasisFile(string fileName, string processingFolderLocation)
        {
            //get the file information
            FileInfo fileInfo = new FileInfo(fileName);

            try
            {

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                GrapeCity.Documents.Excel.Workbook workBook = new GrapeCity.Documents.Excel.Workbook();
                workBook.Open(fileName: fileInfo.FullName);

                //get the first sheet to work with
                IWorksheet workSheet = workBook.Worksheets[0]; //get the first sheet
                int totalRows = workSheet.Rows.Count;

                //get the format name
                string formatName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 6, 0);

                //get target demo
                string targetDemoName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 9, 3);

                //get target demo
                string monitorDates = CMM.CMMExcel.GetCellDataFromSheet(workSheet, 1, 0);

                //now loop through each row until we are done
                for (int rowCounter = 11; rowCounter < totalRows; rowCounter++)
                {
                    //get station name
                    bool processRecord = true;
                    string stationName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 0);
                    string marketName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 1);
                    string ownerName = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 2);

                    //if the first column has data, but the second column does not, then we are done looking at stations
                    if ((!string.IsNullOrEmpty(stationName)) && (string.IsNullOrEmpty(marketName)))
                    {
                        break;
                    }

                    //Don't process Premium Choice Stations or if there is now station
                    if (marketName == "Premium Choice")
                    {
                        processRecord = false;
                    }

                    //if we don't have station name
                    if (string.IsNullOrEmpty(stationName))
                    {
                        processRecord = false;
                    }

                    //check and don't process if it's not an FM or AM station
                    if (processRecord)
                    {
                        if ((Functions.cmm_right(stationName, 3) != "-FM") && (Functions.cmm_right(stationName, 3) != "-AM"))
                        {
                            processRecord = false;
                        }
                    }

                    //only process records that we want
                    if (processRecord)
                    {
                        //otherwise let's get some information
                        int stationID = CMM.Station.FindStation(stationName);
                        CMM.Station station = new Station();
                        if (stationID > 0)
                        {
                            station = new Station(stationID);

                            //let's reset all the station data so it's blanked out so we don't have outstanding data
                            ZapReport.GRCAnalysisResetData(stationID);
                            station.Update("GRCAnalysisFilename", fileInfo.Name);
                            station.Update("GRCAnalysisDateRange", monitorDates);

                            //  station.Update("TargetDemo", targetDemoName);


                            //get targetRank and clear out any "t" tie value, and update station information
                            string targetRank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 3);
                            targetRank = Functions.cmm_replace(targetRank, "t", "");
                    //        station.Update("TargetRank", CMM.Functions.cmm_cint(targetRank));

                            //get 1834Rank and clear out any "t" tie value, and update station information
                            string p1834Rank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 4);
                            p1834Rank = Functions.cmm_replace(p1834Rank, "t", "");
                      //      station.Update("P1834Rank", CMM.Functions.cmm_cint(p1834Rank));

                            //get p2554Rank and clear out any "t" tie value, and update station information
                            string p2554Rank = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 6);
                            p2554Rank = Functions.cmm_replace(p2554Rank, "t", "");
                     //       station.Update("P2534Rank", CMM.Functions.cmm_cint(p2554Rank));
                            //
                            //Update AverageAGe
                            string averageAge = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 15);
                            station.Update("AverageAge", CMM.Functions.cmm_csng(averageAge));


                            string marketBlackPercentage = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 22);
                            marketBlackPercentage = Functions.cmm_replace(marketBlackPercentage, "%", "");
                            marketBlackPercentage = CMM.Functions.cmm_cstr(Functions.cmm_replace(marketBlackPercentage, " ", ""));
                            double blackPercentage = Functions.cmm_divide(marketBlackPercentage, 100);
                         //   station.Update("MarketBlackPercent", blackPercentage);

                            string marketHispanicPercentage = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 24);
                            marketHispanicPercentage = Functions.cmm_replace(marketHispanicPercentage, "%", "");
                            marketHispanicPercentage = CMM.Functions.cmm_cstr(Functions.cmm_replace(marketHispanicPercentage, " ", ""));
                            double hispanicPercentage = Functions.cmm_divide(marketHispanicPercentage, 100);
                        ///    station.Update("MarketHispanicPercent", hispanicPercentage);

                            string averageEra = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 39);
                      //      station.Update("AverageEraYear", CMM.Functions.cmm_csng(averageEra));

                            string averageGold = CMM.CMMExcel.GetCellDataFromSheet(workSheet, rowCounter, 51);
                       //     station.Update("AverageGoldYear", CMM.Functions.cmm_csng(averageGold));


                            //let's update the information
                            station.Update("GRCAnalysisLastUpdated", "getdate()");

                        }                      
                    }
                }



                //when done, copy the folder

                string copyFileName = processingFolderLocation + fileInfo.Name;
                Functions.FileCopy(fileName, copyFileName, true);
            }
            catch (Exception ex)
            {
                Log log = new Log("ZapReport Processing", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.AddNote("FileName", fileInfo.Name);
                log.sendEmail = true;
                log.ErrorLog();
                
            }


        }
        public static void MusicMonitorResetData(int stationID)
        {
            string localFunction = "ZapReport.MusicMonitorResetData()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ZapReport_Process";
                data.AddParam("@Type", "music-monitor-reset-data");
                data.AddParam("@StationID", stationID);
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
        public static void GRCAnalysisResetData(int stationID)
        {
            string localFunction = "ZapReport.GRCAnalysisResetData()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ZapReport_Process";
                data.AddParam("@Type", "grc-analysis-reset-data");
                data.AddParam("@StationID", stationID);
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
        public static string[] GetfileList()
        {
            //this will read the zap folder location and return a list of files
            string zapReportFolder = ZapReport.FolderLocation();

            string[] fileList = Directory.GetFiles(zapReportFolder, "*.xlsx");

            return fileList;
        }
        public static string MusicMonitorLink(CMM.Station station)
        {
            string downloadLink = "";

            if (!string.IsNullOrEmpty(station.MusicMonitorFilename))
            {
                string fileLocation = CMM.Functions.WebsiteRootLocation() + "vd-ZapReports/processed/";
                string fullFilename = fileLocation + station.MusicMonitorFilename;

                downloadLink = "<a target=\"_blank\" href=\"" + fullFilename + "\"><span class=\"bi bi-download pointer\"></span></a>";
            }

            return downloadLink;
        }

        public static string GRCAnalysisLink(CMM.Station station)
        {
            string downloadLink = "";

            if (!string.IsNullOrEmpty(station.GRCAnalysisFilename))
            {
                string fileLocation = CMM.Functions.WebsiteRootLocation() + "vd-ZapReports/processed/";
                string fullFilename = fileLocation + station.GRCAnalysisFilename;

                downloadLink = "<a target=\"_blank\" href=\"" + fullFilename + "\"><span class=\"bi bi-download pointer\"></span></a>";
            }

            return downloadLink;
        }
        /******************************************************************************/

        /******************************************************************************/
        public static string FolderLocation()
        {
            string folderLoctation = CMM.GlobalSettings.GetValue(121);
            return folderLoctation;
        }
        public static string ProcessingFolderLocation()
        {
            string folderLoctation = CMM.GlobalSettings.GetValue(121);

            //add the processed location
            folderLoctation+= "processed\\";

            //make sure the folder exists
            Functions.DirectoryCreate(folderLoctation);

            //return the value
            return folderLoctation;
        }
        /******************************************************************************/
    }
}
