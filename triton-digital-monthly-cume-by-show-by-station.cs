using GrapeCity.Documents.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CMM
{
    public class TritonDigitalMonthlyCumeByShowByStation
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 237;
        /*************************************************************************/

        public class Upload
        {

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
                    string successMessage = ProcessFile(fullPath);
                    return successMessage;

                }
                else
                {
                    string errorMessage = "Upload Failed";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
            }

            public static string ProcessFile(string fullFilePath)
            {
                //variables to use
                int numRowsAdded = 0;
                int month = 0;
                int year = 0;
                int showIndex = -1;
                int cumeIndex = -1;
                int stationIndex = -1;
                CMM.CMMDuplicate[] badShowLog = CMM.CMMDuplicate.Initialize(5000);
                int badShowCounter = -1;
                CMM.CMMDuplicate[] badStationLog = CMM.CMMDuplicate.Initialize(5000);
                int badStationCounter = -1;

                //get a list of all the different talent shows
                CMM.TalentShow[] talentShowList = CMM.TalentShow.List();
                CMM.Station[] cmmStationList = CMM.Station.CompleteList();

                //get file information
                FileInfo fileInfo = new FileInfo(fullFilePath);

                //get the directory name, and the file name
                string fileDirectory = fileInfo.DirectoryName;
                string fileName = fileInfo.Name;
                string originalFileName = fileInfo.Name;

                //if it's an xlsx, convert to CSV
                if (fileInfo.Extension == ".csv")
                {
                    CMM.CMMExcel.ConvertCSVtoXLSX(fullFilePath);
                    Functions.FileRemove(fullFilePath);
                    //new filename will have the .csv extentions
                    fileName = Functions.cmm_replace(fileName, ".csv", ".xlsx");
                }

                //get the month/year from the file name
                //and make sure it's valid
                #region
                string tempName = Functions.LowerCase(fileName);
                tempName = Functions.cmm_replace(tempName, ".xlsx", "");
                tempName = Functions.cmm_right(tempName, 6);
                year = Functions.cmm_cint(Functions.cmm_left(tempName, 4));
                tempName = Functions.cmm_right(tempName, 2);
                month = Functions.cmm_cint(Functions.cmm_left(tempName, 2));

                if ((month == 0) || (year == 0))
                {
                    string errorMessage = "Invalid Year (" + year + ") or Month (" + month + ")";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";

                }
                #endregion

                //creaet the processing name and the write to file name
                string finalFullProcessingName = fileDirectory + "\\" + fileName;
                string writeFileName = "triton_monthly_cume_by_show_by_station.txt";
                string writeFullPath = fileDirectory + "\\" + writeFileName;

                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: finalFullProcessingName);
                cmmExcel.SetCurrentWorksheet(0);

                //find the header columns and validate if neccessary
                #region
                for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnCounter++)
                {
                    string columnHeader = cmmExcel.GetCellData(0, columnCounter);

                    switch (Functions.LowerCase(columnHeader))
                    {
                        case "show":
                            showIndex = columnCounter;
                            break;
                        case "cume":
                            cumeIndex = columnCounter;
                            break;
                        case "station_name":
                            stationIndex = columnCounter;
                            break;
                    }

                }
                
                if (showIndex == -1)
                {
                    string errorMessage = "Can not find SHOW column";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }

                if (cumeIndex == -1)
                {
                    string errorMessage = "Can not find CUME column";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }

                if (stationIndex == -1)
                {
                    string errorMessage = "Can not find STATION column";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
                #endregion

                //read the file and write out a TEXT - PIPE file
                #region
                using (StreamWriter writetext = new StreamWriter(writeFullPath))
                {
                    for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                    {
                        string showName = Functions.cmm_cstr(cmmExcel.GetCellData(rowIndex, showIndex));
                        int cumeValue = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, cumeIndex));
                        string stationName = Functions.cmm_cstr(cmmExcel.GetCellData(rowIndex, stationIndex));

                        CMM.TalentShow talentShow = CMM.TalentShow.Find(talentShowList, showName);
                        CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, stationName);

                        if ((talentShow.TalentShowID > 0) && (cmmStation.StationID > 0))
                        {
                            string writeFullLine = year + "|" + month + "|" + cmmStation.StationID + "|" + talentShow.TalentShowID + "|" + cumeValue;
                            writetext.WriteLine(writeFullLine);
                            numRowsAdded++;
                        }
                        else
                        {
                            if (talentShow.TalentShowID == 0)
                            {
                                badShowCounter++;
                                badShowLog[badShowCounter].DataName = showName;
                                badShowLog[badShowCounter].ValidRecord = true;
                            }
                            if (cmmStation.StationID == 0)
                            {
                                badStationCounter++;
                                badStationLog[badStationCounter].DataName = stationName;
                                badStationLog[badStationCounter].ValidRecord = true;
                            }

                        }

                        if (string.IsNullOrEmpty(showName))
                        {
                            break;
                        }
                    }
                    
                    writetext.Close();
                }
                #endregion

                badShowLog = CMM.CMMDuplicate.RemoveDuplicates(badShowLog);
                badStationLog = CMM.CMMDuplicate.RemoveDuplicates(badStationLog);
                
                //remove the processing file
                Functions.FileRemove(finalFullProcessingName);

                //move the formatted text file
                string sqlServerPath = Globals.SQLServerTempUploadLocation();
                string sqlServerFullPath = sqlServerPath + writeFileName;

                //remove the text file it it already exists
                Functions.FileRemove(sqlServerFullPath);

                //copy the file 
                Functions.FileCopy(writeFullPath, sqlServerFullPath, true);

                //run the stored procecdure
                RunStoredProcedure();

                //clean up
                Functions.FileRemove(sqlServerFullPath);

                //build and send out the email
                #region
                CMM.Email cmmEmail = new CMM.Email(CMM.Email.INTRANET, 373);
                cmmEmail.EmailRequestID = 231;
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[YEAR]", year);
                string monthName = Functions.GetMonthName(month);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[MONTH]", monthName);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[NUM_RECORDS]", Functions.cmm_number(numRowsAdded));
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[FILENAME]", originalFileName);
                
                if (badShowLog.Length > 0)
                {
                    string badShowLogExtract = CMM.CMMDuplicate.ExtractDuplicates(badShowLog);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[BAD_TALENT_LOG]", badShowLogExtract);
                }
                else
                {
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[BAD_TALENT_LOG]", "No Issues");
                }

                if (badStationLog.Length > 0)
                {
                    string badStationLogExtract = CMM.CMMDuplicate.ExtractDuplicates(badStationLog);
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[BAD_STATION_LOG]", badStationLogExtract);
                }
                else
                {
                    cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[BAD_STATION_LOG]", "No Issues");
                }
                cmmEmail.Send();
                #endregion

                //return based on if any rows were added
                if (numRowsAdded > 0)
                {
                    string errorMessage = "Processed " + Functions.cmm_number(numRowsAdded) + " records";
                    return "{\"result\": true, \"message\":\"" + errorMessage + "\"}";
                }
                else
                {
                    string errorMessage = "New Records Were Processed";
                    return "{\"result\": false, \"message\":\"" + errorMessage + "\"}";
                }
            }


            public static void RunStoredProcedure()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "TritonDigitalListening.RunStoredProcedure";

                try
                {
                    data.StoredProcedure = "TritonDigitalMonthlyCumeByStationAndOrShowImport_Process";
                    data.AddParam("@Type", "triton-digital-monthly-cume-by-show-by-station-import");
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
        }
    }
}
