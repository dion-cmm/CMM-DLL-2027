using GrapeCity.Documents.Pdf.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using GrapeCity.Documents.Excel;

namespace CMM
{
    public class TritonCoreReport
    {
        public static string GetLastUploadDate()
        {
            string lastUploadDate = CMM.GlobalSettings.GetValue(363);

            if (string.IsNullOrEmpty(lastUploadDate))
            {
                lastUploadDate = "N/A";
            }

            return lastUploadDate;
        }
        public class UploadFile
        {
            public static string Process()
            {
                //get the project id we are working with
                bool fileUploaded = false;
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = Globals.TemporaryProcessingPath();
                Functions.DirectoryCreate(tempUploadPath);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {

                        string fileName = Path.GetFileName(hpf.FileName);
                       
                        fileName = Functions.CleanFileNameForDownload(fileName);
                        fullPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);

                            //check the extension
                            FileInfo fileInfo = new FileInfo(fullPath);
                            string fileExtension = fileInfo.Extension;
                            fileExtension = Functions.LowerCase(Functions.cmm_replace(fileExtension, ".", ""));

                            if (fileExtension != "xlsx")
                            {
                                return CMM.JSON.jsonWrite(false, "File must be XSLX extension");
                            }

                            fileUploaded = true;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (fileUploaded)
                {
                    return ConvertToPipeDelimeted(fullPath);
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");
                }
            }

            public static bool ImportFile()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "TalentShowCoreImport_Process";
                    data.AddParam("@Type", "talent-show-core-import-file");
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("TritonCoreReport.ImportFile", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return false;
                }
                finally
                {
                    data.Dispose();
                }

                return true;

            }
            public static bool ProcessFile()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "TalentShowCoreImport_Process";
                    data.AddParam("@Type", "talent-show-core-import-process-file");
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("TritonCoreReport.ProcessFile", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return false;
                }
                finally
                {
                    data.Dispose();
                }

                return true;

            }
            public static string ConvertToPipeDelimeted(string fileName)
            {
                FileInfo fileInfo = new FileInfo(fileName);

                CMM.CMMExcel cmmExcel = new CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName, OpenFileFormat.Xlsx);
                cmmExcel.SetCurrentWorksheet(0);
                
                CMM.CMM_CSVFile csvFile = new CMM_CSVFile();
                string saveDirectory = fileInfo.DirectoryName + "\\";
                csvFile.Initialize("TritonCore.csv", saveDirectory);
                bool foundDayOfWeek = false;

                int lastRowWithData = 0;  //start at -1 will eliminate the header row
                for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                {
                    string rowData = cmmExcel.GetCellData(rowIndex, 0);

                    if (!string.IsNullOrEmpty(rowData))
                    {
                        lastRowWithData = rowIndex;
                    }
                }

                int lastColumnWithData = 0;  //start at -1 will eliminate the header row
                for (int columnCounter = 1; columnCounter < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnCounter++)
                {
                    string columnHeader = cmmExcel.GetCellData(0, columnCounter);

                    if (!string.IsNullOrEmpty(columnHeader))
                    {
                        lastColumnWithData = columnCounter;
                    }
                }

                for (int rowCounter = 1; rowCounter <= lastRowWithData; rowCounter++)
                {
                    string rowLineData = "";
                    string callLetters = "";
                    string talentID = "";
                    string talentName = "";
                    string startTime = "";
                    string endTime = "";
                    string talentDesignation = "";
                    string monday = "";
                    string tuesday = "";
                    string wednesday = "";
                    string thursday = "";
                    string friday = "";
                    string saturday = "";
                    string sunday = "";

                    for (int columnCounter = 0; columnCounter <= lastColumnWithData; columnCounter++)
                    {
                        string columnHeader = cmmExcel.GetCellData(0, columnCounter);
                        columnHeader = Functions.LowerCase(columnHeader);

                        string cellData = cmmExcel.GetCellData(rowCounter, columnCounter);


                        switch (columnHeader)
                        {
                            case "call letters":  //old
                            case "call sign":      //new - 5.13.26
                                callLetters = cellData;
                                break;
                            case "talent id":
                                talentID = cellData;
                                break;
                            case "talent name":
                            case "show name"://new - 5.13.26
                                talentName = cellData;
                                break;
                            case "start time":
                                startTime = cellData;
                                break;
                            case "end time":
                                endTime = cellData;
                                break;
                            case "talent designation":
                                talentDesignation = cellData;
                                break;
                            case "mon":
                            case "on monday": //new - 5.13.26
                                foundDayOfWeek = true;
                                monday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "tue":
                            case "on tuesday": //new - 5.13.26
                                foundDayOfWeek = true;
                                tuesday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "wed":
                            case "on wednesday": //new - 5.13.26
                                foundDayOfWeek = true;
                                wednesday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "thu":
                            case "on thursday": //new - 5.13.26
                                foundDayOfWeek = true;
                                thursday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "fri":
                            case "on friday": //new - 5.13.26
                                foundDayOfWeek = true;
                                friday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "sat":
                            case "on saturday": //new - 5.13.26
                                foundDayOfWeek = true;
                                saturday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;
                            case "sun":
                            case "on sunday": //new - 5.13.26
                                foundDayOfWeek = true;
                                sunday = Functions.CBoolToNumber(Functions.cmm_cbool(cellData));
                                break;

                        }

                    }

                    rowLineData = callLetters + "|" + talentID + "|" + talentName + "|" + startTime + "|" + endTime + "|" + talentDesignation;
                    rowLineData += "|" + monday + "|" + tuesday + "|" + wednesday + "|" + thursday + "|" + friday + "|" + saturday + "|" + sunday + "|";


                    csvFile.AppendNoQuotes(rowLineData,true);   //keep as CRG because of MusicLab

                }

                //copy file
                string finalDestinationPath = Globals.SQLServerTempUploadLocation() + "TritonCore.csv";
                Functions.FileRemove(finalDestinationPath);

                Functions.FileCopy(csvFile.FullPath, finalDestinationPath);

                if (!foundDayOfWeek)
                {
                    return CMM.JSON.jsonWrite(false, "File doesn't have Day Of Week Names");
                }

                bool importFile = ImportFile();
                if (!importFile)
                {
                    return CMM.JSON.jsonWrite(false, "Problem importing the file");

                }

                bool processFile = ProcessFile();
                if (!processFile)
                {
                    return CMM.JSON.jsonWrite(false, "Problem processing the file");

                }

                //update the variables 
                CMM.GlobalSettings globalSetting = new GlobalSettings(363);
                string today = Functions.Today();
                globalSetting.Update("GlobalSettingValue", today);

                return CMM.JSON.jsonWrite(true, "Process Complete");
            }
        }
    }
}
