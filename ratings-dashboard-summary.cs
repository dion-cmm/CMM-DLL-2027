
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class Ratings_Dashboard_Summary
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 252;
        /*************************************************************************/
        public static string GetDropFolder()
        {
            string dropFolder = GlobalSettings.GetValue(368);

            return dropFolder;

        }
        public static string GetFinalFolder()
        {
            string dropFolder = GlobalSettings.GetValue(369);

            return dropFolder;

        }
        /*************************************************************************/

        /*************************************************************************/
        public static string GetPPMSummaryLink()
        {
            int dowloadID = Functions.cmm_cint(GlobalSettings.GetValue(370));
            string downloadLink = "";

            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(dowloadID);

            string serverPath = GlobalSettings.GetValue(369);
            string fullServerPath = serverPath + fileDownloadLog.FileName;

            if (!Functions.FileExists(fullServerPath))
            {
                downloadLink = "PPM - Summary File Not Available";
            }
            else
            {
                FileInfo fileInfo =  new FileInfo(fullServerPath);
                string lastModified = CMM.Functions.cmm_date(fileInfo.LastWriteTime);

                if (fileDownloadLog.PersonnelFileDownloadID > 0)
                {
                    downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_BUTTON, "PPM Dashboard Summary File");
                    downloadLink += "<br><br><strong>Last Updated: </strong>" + lastModified;
                }

            }


            return downloadLink;
        }
        public static string GetDiarySummaryLink()
        {
            int dowloadID = Functions.cmm_cint(GlobalSettings.GetValue(371));
            string downloadLink = "";


            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(dowloadID);

            string serverPath = GlobalSettings.GetValue(369);
            string fullServerPath = serverPath + fileDownloadLog.FileName;

            if (!Functions.FileExists(fullServerPath))
            {
                downloadLink = "";
            }
            else
            {
                if (fileDownloadLog.PersonnelFileDownloadID > 0)
                {
                    FileInfo fileInfo = new FileInfo(fullServerPath);
                    string lastModified = CMM.Functions.cmm_date(fileInfo.LastWriteTime);

                    downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_BUTTON, "Diary Dashbaord Summary File");
                    downloadLink += "<br><br><strong>Last Updated: </strong>" + lastModified;
                }
            }

            return downloadLink;
        }
        /*************************************************************************/

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(QHChartBuilder.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //this will use the same permissions as iHeartTrends
                return IHeartTrendReports.Connect.Access(personnel);
            }


        }
        public class ReadFiles
        {
            //example file name RATINGS DASHBOARD PPM OCT-24-ALL.xlsb

            private const int CriticalMassMediaAppID = 226; //same as dashboard

            public static void ProcessFiles(bool demoTest = false)
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(Ratings_Dashboard_Summary.ReadFiles.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion


                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                string processingFolder = Ratings_Dashboard_Summary.GetDropFolder();
                string finalFolder = Ratings_Dashboard_Summary.GetFinalFolder();

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(processingFolder, "*.xlsb");

                //if we found files
                if (fileEntries.Length > 0)
                {
                    //loop through each file name
                    foreach (string fullFileName in fileEntries)
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fullFileName);

                        bool isPPM = false;
                        bool isDiary = false;
                        bool fileProcessSuccess = false;

                        string finalServerLocation = finalFolder;

                        int findLocation = -1;
                        try
                        {
                            //get the filename and convert to CAPS
                            string fileName = fileInfo.Name;
                            string upperFileName = Functions.UpperCase(fileInfo.Name);

                            //get the final server location
                            finalServerLocation += fileName;                            

                            

                            findLocation = Functions.FindStringLocation(0, upperFileName, " DIARY ");
                            if (findLocation >= 0)
                            {
                                isDiary = true;
                                fileProcessSuccess = true;
                            }

                            if (!fileProcessSuccess)
                            {
                                //let's find out if it's a market file
                                findLocation = Functions.FindStringLocation(0, upperFileName, "-ALL");
                                if (findLocation >= 0)
                                {
                                    isPPM = true;
                                    fileProcessSuccess = true;
                                }
                            }

                            //if we have a valid file
                            if (fileProcessSuccess)
                            {
                                //remove if it already exists
                                Functions.FileRemove(finalServerLocation);

                                //copy file and remove it from drop folder
                                Functions.FileCopy(fileInfo.FullName, finalServerLocation, true);

                                string databaseFileName = fileName;

                                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                                downloadLog = CMM.FileDownloadLog.Add(0);

                                downloadLog.CriticalMassMediaAppID = CMM.Ratings_Dashboard_Summary.CriticalMassMediaAppID;
                                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                                downloadLog.FileName = databaseFileName;
                                downloadLog.Update("FileName", downloadLog.FileName);
                                downloadLog.Update("ReportID", -1); //-1 so it doesn't look for a report folder

                                if (isPPM)
                                {
                                    GlobalSettings.Update(370, "GlobalSettingValue", downloadLog.PersonnelFileDownloadID);
                                }
                                if (isDiary)
                                {
                                    GlobalSettings.Update(371, "GlobalSettingValue", downloadLog.PersonnelFileDownloadID);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                }


                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion
            }

        }
    }
}
