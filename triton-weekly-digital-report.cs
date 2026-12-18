using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


using GrapeCity.Documents.Excel;

namespace CMM
{
    public class TritonWeeklyDigitalReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 237;
        /*************************************************************************/



        /*************************************************************************/
        public static string UploadFile()
        {
            //get the project id we are working with
            bool fileUploaded = false;
            string fullPath = "";

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string tempUploadPath = CMM.GlobalSettings.GetValue(346);        
            Functions.DirectoryCreate(tempUploadPath);

            //not get reference to the files
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    fullPath = tempUploadPath + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!System.IO.File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        fileUploaded = true;
                    }
                }
            }

            // when files are complempleted
            if (fileUploaded)
            {
                SendEmails(fullPath, false);
                return "true";
            }
            else
            {
                return "Upload Failed";
            }
        }
        /*************************************************************************/

        public static string SendEmails(string fullPath, bool demoTest)
        {

            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CMM.TritonWeeklyDigitalReport.CriticalMassMediaAppID);
            cmmProcessingApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if ((!cmmProcessingApp.AllowProcessing()) && (!demoTest))
            {
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return "";
            }

            //tag the starting process
            cmmProcessingApp.TagStartingProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process has started";
            cmmProcessingApp.UpdateProcessingLog();
            #endregion
        

            //get file infor
            FileInfo fileInfo = new FileInfo(fullPath);

            //get list of users
            CMM.Personnel[] personnelList = GetPersonnelEmailList();

            if (demoTest)
            {
                personnelList = new Personnel[1];
                personnelList[0] = new Personnel(36353); //
            }


            //get a list of all the stations
            CMM.Station[] masterStationList = CMM.Station.CompleteList();

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];

                //parse the file for theindividual user
                ParseFile(fullPath, cmmProcessingApp, personnel, masterStationList);
            }


            //server folder
            string serverFolder = GlobalSettings.GetValue(401);
            string fullServerPath = serverFolder + fileInfo.Name;

            //move the file
            Functions.FileCopy(fullPath, fullServerPath, true);

            //Close the processing log
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            return CMM.JSON.jsonWrite(true, "success");

        }

        
        public static Personnel[] GetPersonnelEmailList()
        {
            CMM.Personnel[] personnelList = Personnel.CompleteList();

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];
                personnel.ValidRecord = false;

                //if they have permissions for either all access or efilter then turn their valid record to true
                if (personnel.TritonWeeklyDigitalReportAllAccessEmail)
                {
                    personnel.ValidRecord = true;
                }

                if (personnel.TritonWeeklyDigitalReportEmail)
                {
                    personnel.ValidRecord = true;
                }

            }

            personnelList = Array.FindAll(personnelList, x => x.ValidRecord);
            return personnelList;
        }
        public static void ParseFile(string fullFilePath, CMM.CriticalMassMediaApp cmmApp, CMM.Personnel personnel, CMM.Station[] masterStationList)
        {

            //
            bool sendFile = false;

            //get list of permissions
            CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(masterStationList, personnel, false);
            CMM.Format[] filteredFormatList = CMM.Format.ListFromStationList(filteredStationList);
            CMM.Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            CMM.Format[] formatList = CMM.Format.List();

            //build the file namae and folder
            #region

            string personnelFolder = GetPersonnelFolder(personnel, cmmApp);
            FileInfo fileInfo = new FileInfo(fullFilePath);
            string fileName = fileInfo.Name;
            string personnelFullPath = personnelFolder + fileName;

            Functions.FileRemove(personnelFullPath);
            Functions.FileCopy(fullFilePath, personnelFullPath, false);
            #endregion

            CMMExcel cmmExcel = new CMM.CMMExcel();
            cmmExcel.CMMWorkbook.Open(fileName: personnelFullPath);
            cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[0];
            cmmExcel.SaveFileName = personnelFullPath;


            //get rid of any extra tabs
            #region
            for (int loopCounter =1; loopCounter <= 10; loopCounter++)
            {
                for (int tabCounter = 0; tabCounter < cmmExcel.CMMWorkbook.Worksheets.Count; tabCounter++)
                {
                    string tabName = cmmExcel.CMMWorkbook.Worksheets[tabCounter].Name;
                    tabName = Functions.LowerCase(tabName);

                    switch (tabName)
                    {
                        case "master":
                       
                            break ;
                        case "wowcalcs":
                        case "wow":
                            if (!personnel.TritonWeeklyDigitalReportAllAccessEmail)
                            {
                                cmmExcel.CMMWorkbook.Worksheets[tabCounter].Delete();
                            }
                            break;
                        default:
                            cmmExcel.CMMWorkbook.Worksheets[tabCounter].Delete();
                            break;
                    }
                }
            }
            #endregion

            //set up some variables
            for (int tabCounter = 0; tabCounter < cmmExcel.CMMWorkbook.Worksheets.Count; tabCounter++)
            {
                #region
                int headerRowIndex = 1; //0is the date row
                int stationColumn = -1;
                int marketColumn = -1;
                int formatColumn = -1;
                #endregion

                string tabName = cmmExcel.CMMWorkbook.Worksheets[tabCounter].Name;
                tabName = Functions.LowerCase(tabName);

                if (tabName == "master")
                {


                    cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[tabCounter];


                    //save the file and created download log
                    cmmExcel.SelectCell(3, 0);

                    switch (tabName)
                    {
                        case "master":
                            headerRowIndex = 1;
                            break;
                        case "wow":
                            headerRowIndex = 2;
                            break;
                    }
                    //found out which columns are where
                    for (int columnIndex = 0; columnIndex < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnIndex++)
                    {

                        string rowData = cmmExcel.GetCellData(headerRowIndex, columnIndex);

                        if (rowData == "Market")
                        {
                            marketColumn = columnIndex;
                        }

                        if ((rowData == "Station") || (rowData == "Row Labels"))
                        {
                            stationColumn = columnIndex;
                        }

                        if ((rowData == "Radio Format") || (rowData == "Format"))
                        {
                            formatColumn = columnIndex;
                        }
                    }

                    if (stationColumn >= 0)
                    {
                        //now loop through each row and find the station and if the user has access
                        for (int rowCounter = (headerRowIndex + 1); rowCounter < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowCounter++)
                        {
                            string marketName = cmmExcel.GetCellData(rowCounter, marketColumn);
                            string stationName = cmmExcel.GetCellData(rowCounter, stationColumn);

                            //if there is no station then we are done
                            if (string.IsNullOrEmpty(stationName))
                            {
                                break;
                            }

                            //find the station
                            CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationName);


                            //see if this is a valid station
                            bool validStation = ValidStation(filteredStationList, cmmStation.StationID);

                            Console.WriteLine("Station: " + stationName + " | " + validStation);

                            //if it's not a valid station, then remove the rwo
                            if ((!validStation) && (!personnel.TritonWeeklyDigitalReportAllAccessEmail))
                            {
                                cmmExcel.CMMCurrentWorksheet.Rows[rowCounter].Delete(GrapeCity.Documents.Excel.DeleteShiftDirection.Up);

                                //since we moved the row, we need to change the row counter back one
                                rowCounter--;
                            }
                            else
                            {
                                //if there is at least one row, then send file
                                sendFile = true;
                                //let's replace the format name
                                if (cmmStation.StationID > 0)
                                {
                                    if (formatColumn > 0)
                                    {
                                        CMM.Format format = CMM.Format.Find(formatList, cmmStation.FormatID);
                                        cmmExcel.WriteCellData(rowCounter, formatColumn, format.FormatName, "", "Normal");
                                    }
                                }
                            }

                        }
                    }

                    //save the file and created download log
                    cmmExcel.ActivateCell(3, 0);


                    cmmExcel.Save();
                }
            }

            if (sendFile)
            {


                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
                fileDownloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);
                fileDownloadLog.Update("CriticalMassMediaAppID", cmmApp.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileName);

                //get the download link 
                string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report", personnel.PersonnelID);

                //send the email
                CMM.Email cmmEmail = new Email(Email.INTRANET, 284);
                cmmEmail.To = personnel.Email;
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINK]", downloadLink);
                cmmEmail.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                cmmEmail.Send();
            }

        }
       
        public static string GetPersonnelFolder(CMM.Personnel personnel, CMM.CriticalMassMediaApp cmmApp)
        {
            string folderPath = Globals.ClientSaveAsPath();

            folderPath += personnel.PersonnelID + "//";
            CMM.Functions.DirectoryCreate(folderPath);

            folderPath += cmmApp.DownloadFileTypeFolder + "//";
            CMM.Functions.DirectoryCreate(folderPath);

            return folderPath;

        }      
        public static bool ValidStation(CMM.Station[] stationList, int stationID)
        {

            bool validStation = false;

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                if (cmmStation.StationID == stationID)
                {
                    validStation = true;
                    break;
                }
            }

            return validStation;
        }
    }
}
