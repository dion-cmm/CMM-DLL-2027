using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Pdf;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using static CMM.Reports.JimProjectStatusReport;

namespace CMM
{
    public class CMMExcel
    {
        /************************************************************************/
        public const double PixelHeightAdjustment = 1.35;
        public const double PixelWidthAdjustment = 1.16;
        /************************************************************************/

        /************************************************************************/
        /* VARIABLES
        /************************************************************************/
        #region
        public GrapeCity.Documents.Excel.Workbook CMMWorkbook;
        public GrapeCity.Documents.Excel.IWorksheet CMMCurrentWorksheet = null;
        public int CurrentRow = 0;
        public int CurrentColumn = 0;

        public string SaveFileName = "";
        public string PDFSaveFileName = "";
        public CMM.FileDownloadLog DownloadLog = new CMM.FileDownloadLog();

        public bool ProcessSuccess = false;

        //1.16.25 - used to track which ones are being used
        public CMM.AdminDocumentStyle[] AdminDocumentStyleList = new CMM.AdminDocumentStyle[0];

        //dionx public bool DION_DELETE_MacroEnabled = false;
        //dionx public string DION_DELETE_WebLink = "";
        //public GrapeCity.Documents.Excel.IPivotTables[] DION_DELETE_CMMPivotTables;
        //public GrapeCity.Documents.Excel.IWorksheets[] CMMWorksheetList;
        //        public int DION_DELETE_CurrentSheetIndex = 0;

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* Initializers */
        /*************************************************************************/
        #region
        public CMMExcel()
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            GrapeCity.Documents.Excel.Workbook.SetLicenseKey(licenseKey);
            this.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();
            this.AddDefaultStyles();
            this.SetCurrentWorksheet(0);
            this.LoadDocumentStyles();
        }
        public CMMExcel(string fileName, bool hasBorders = false, int fontStyleID = 0)
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            GrapeCity.Documents.Excel.Workbook.SetLicenseKey(licenseKey);
            this.SaveFileName = fileName;
            this.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();
            this.AddDefaultStyles(fontStyleID, hasBorders);
            this.SetCurrentWorksheet(0);
            this.LoadDocumentStyles();
        }
        public CMMExcel(string fileName, string tabName, int websiteType = CMM.AdminWebsite.WEBSITE_INTRANET, int userID = 0, int criticalMassMediaAppID = 0)
        {

            if (userID == 0)
            {
                switch (websiteType)
                {
                    case CMM.AdminWebsite.WEBSITE_INTRANET:
                        userID = CMM.Functions.IntranetUserID();
                        break;
                    case CMM.AdminWebsite.WEBSITE_CONNECT:
                        userID = CMM.Functions.ConnectUserID();
                        break;
                    case CMM.AdminWebsite.WEBSITE_PORTAL:
                        userID = CMM.Portal.GetUserID();
                        break;
                }
            }


            string savePath = Globals.ClientSaveAsPath();
            savePath += userID + "\\";
            Functions.DirectoryCreate(savePath);

            if (criticalMassMediaAppID > 0)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
                savePath += cmmApp.DownloadFileTypeFolder + "\\";
            }
            else
            {
                savePath += "TempDownloads\\";
            }
            Functions.DirectoryCreate(savePath);


            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            GrapeCity.Documents.Excel.Workbook.SetLicenseKey(licenseKey);

            //if there happens to be .xlsx, remove it and then add it.
            //this will make sure tere is only one
            fileName = Functions.cmm_replace(fileName, ".xlsx", "");
            fileName = Functions.CleanFileName(fileName);
            fileName += ".xlsx";
            this.SaveFileName = savePath + fileName;
            this.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();
            this.DownloadLog = CMM.FileDownloadLog.Add(userID);

            this.DownloadLog.CriticalMassMediaAppID = criticalMassMediaAppID;
            this.DownloadLog.Update("CriticalMassMediaAppID", criticalMassMediaAppID);

            this.DownloadLog.FileName = fileName;
            this.DownloadLog.Update("FileName", fileName);
            IWorksheet worksheet = this.CMMWorkbook.Worksheets[0];
            if (!string.IsNullOrEmpty(tabName))
            {
                worksheet.Name = tabName;
            }
            worksheet.FreezePanes(1, 0);

            this.AddDefaultStyles(0, false);
            this.SetCurrentWorksheet(0);
            this.LoadDocumentStyles();
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* OPEN FILE */
        /*************************************************************************/
        #region
        public void OpenFile(string fullFileName, bool specialOptions = false)
        {
            this.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();

            FileInfo fileInfo = new FileInfo(fullFileName);

            switch (Functions.LowerCase(fileInfo.Extension))
            {
                case "xlsm":
                case ".xlsm":
                    CMMWorkbook.Open(fullFileName, OpenFileFormat.Xlsm);
                    break;
                case "csv":
                case ".csv":
                    CMMWorkbook.Open(fullFileName, OpenFileFormat.Csv);
                    break;
                default:
                    if (specialOptions)
                    {
                        XlsxOpenOptions options1 = new XlsxOpenOptions();
                        options1.DoNotRecalculateAfterOpened = true;


                        CMMWorkbook.Open(fullFileName, options1);
                    }
                    else
                    {
                        CMMWorkbook.Open(fullFileName, OpenFileFormat.Xlsx);
                    }
                    break;
            }

            this.AddDefaultStyles();

        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* SAVE FILE */
        /*************************************************************************/
        #region
        public void Save()
        {
            this.CMMWorkbook.Save(this.SaveFileName);

            if ((this.DownloadLog.PersonnelFileDownloadID > 0) && (string.IsNullOrEmpty(this.DownloadLog.FileName)))
            {
                this.DownloadLog.Update("FileName", this.SaveFileName);
            }

            //update the Styles Used Log
            this.UpdateDocumentStyles();
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* CONVERT FILE */
        /*************************************************************************/
        #region
        public static string ConvertCSVtoXLSX(string fullFileName)
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            GrapeCity.Documents.Excel.Workbook.SetLicenseKey(licenseKey);
            CMM.CMMExcel cmmExcel = new CMMExcel();
            cmmExcel.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();

            FileInfo fileInfo = new FileInfo(fullFileName);

            string fileDirectory = fileInfo.DirectoryName;
            string fileName = fileInfo.Name;

            fileName = Functions.cmm_replace(fileName, ".csv", ".xlsx");

            string newSaveAsFilePath = fileDirectory + "\\" + fileName;

            Functions.FileRemove(newSaveAsFilePath);

            // Opening a CSV file 
            cmmExcel.CMMWorkbook.Open(fullFileName, OpenFileFormat.Csv);
            cmmExcel.CMMWorkbook.Save(newSaveAsFilePath, SaveFileFormat.Xlsx);

            return newSaveAsFilePath;
        }
        public static string ConvertXLSXtoCSV(string fullFileName, string extention = ".xlsx")
        {
            string licenseKey = CMM.CMMGrapeCityLicense.GetLicenseKey();
            GrapeCity.Documents.Excel.Workbook.SetLicenseKey(licenseKey);
            CMM.CMMExcel cmmExcel = new CMMExcel();
            cmmExcel.CMMWorkbook = new GrapeCity.Documents.Excel.Workbook();

            FileInfo fileInfo = new FileInfo(fullFileName);

            string fileDirectory = fileInfo.DirectoryName;
            string fileName = fileInfo.Name;

            fileName = Functions.cmm_replace(fileName, extention, ".csv");

            string newSaveAsFilePath = fileDirectory + "\\" + fileName;

            // Opening a CSV file 
            cmmExcel.CMMWorkbook.Open(fullFileName, OpenFileFormat.Xlsx);
            cmmExcel.CMMWorkbook.Save(newSaveAsFilePath, SaveFileFormat.Csv);

            return newSaveAsFilePath;
        }
        public static void ConvertToPDF(string fileName)
        {
            CMM.CMMExcel cmmExcel = new CMMExcel();
            cmmExcel.OpenFile(fileName);


            IWorksheet sheet = cmmExcel.CMMWorkbook.Worksheets[0];
            // Set bestFitColumns/bestFitRows as true.
            sheet.PageSetup.Orientation = PageOrientation.Landscape;




            FileInfo fileInfo = new FileInfo(fileName);

            string pdfFileName = fileInfo.Name;
            Functions.FileRemove(pdfFileName);

            pdfFileName = Functions.cmm_replace(pdfFileName, fileInfo.Extension, ".pdf");

            string fullPDFPath = fileInfo.Directory + "\\" + pdfFileName;

            //export workbook to pdf file, the exported file has two pages.
            cmmExcel.CMMWorkbook.Save(fullPDFPath, SaveFileFormat.Pdf);
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* STYLE OPTIONS */
        /*************************************************************************/
        #region
        public void AddDefaultStyles(int fontStyleID = 0, bool hasBorder = false)
        {
            this.CreateStyle("CMM_HEADER", fontStyleID, hasBorder);
            this.CreateStyle("CMM_STANDARD", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE0", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE1", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE2", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE3", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE4", fontStyleID, hasBorder);
            this.CreateStyle("QUINTILE5", fontStyleID, hasBorder);

        }
        public void AddDefaultMediaMonitorMeterStyles(int fontStyleID = 0)
        {
            this.CreateStyle("MediaMonitorMeterHeaderBlack", fontStyleID);
            this.CreateStyle("MediaMonitorMeterHeaderRed", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkBlackFont", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightBlackFont", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkRedFont", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightRedFont", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkGreenFont", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightGreenFont", fontStyleID);

            this.CreateStyle("MediaMonitorMeterHeaderBlackPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterHeaderRedPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkBlackFontPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightBlackFontPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkRedFontPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightRedFontPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellDarkGreenFontPreliminary", fontStyleID);
            this.CreateStyle("MediaMonitorMeterCellLightGreenFontPreliminary", fontStyleID);

        }
        public void AddDefaultNielsenEarlyMonitorPredictorStyles(int fontStyleID = 0)
        {
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK1_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK2_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK3_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_WEEK4_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_AVG_METERES_FORMAT_CHANGE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_METER_SHARE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_PRE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_6PLUS_CALCULATED", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1834_PRE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1834", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1834_CALCULATED", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1849_PRE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1849", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_1849_CALCULATED", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_2554_PRE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_2554", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_2554_CALCULATED", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_CLUSTER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_IHEARTSTATION", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_STATION", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_STATION_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA", fontStyleID);




            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_ODD_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_ODD_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_OD_MONTHD", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA_ODD_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_STATION_EVEN_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_IHEARTSTATION_EVEN_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_EVEN_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_AVERAGE_IHEARTMEDIA_EVEN_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_EVEN_MONTH", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER_ODD_MONTH", fontStyleID);


            this.CreateStyle("NIELSEN_EARLY_MONITOR_PREDICTOR_DAILYMETER_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_MONTHLY_AVERAGE_HEADER", fontStyleID);
            this.CreateStyle("NIELSEN_EARLY_MONITOR_MONTHLY_OWNER_HEADER", fontStyleID);


        }
        public void AddDefaultMixerPowerSheet(int fontStyleID = 0)
        {
            this.CreateStyle("MIXER_POWER_SHEET_TIME_LABEL", fontStyleID);
            this.CreateStyle("MIXER_POWER_SHEET_NO_SONG", fontStyleID);
            this.CreateStyle("MIXER_POWER_SHEET_NEW_CATEGORY", fontStyleID);
        }
        public void CreateStyle(string styleName, int fontStyleID = 0, bool hasBorder = false)
        {
            CMM.CMMExcel.Styles.CreateStyle(this.CMMWorkbook, styleName, fontStyleID, hasBorder);
        }
        public string SetStyleName(string styleName)
        {
            if (string.IsNullOrEmpty(styleName))
            {
                styleName = "CMM_STANDARD";
            }

            for (int counter = 0; counter < this.AdminDocumentStyleList.Length; counter++)
            {
                CMM.AdminDocumentStyle adminDocumentStyle = this.AdminDocumentStyleList[counter];

                if (adminDocumentStyle.AdminDocumentStyleName == styleName)
                {
                    adminDocumentStyle.ReportUsed = true;
                }
            }

            return styleName;
        }
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        /* LOAD DOCUMENT STYLE OPTIONS */
        /*************************************************************************/
        public void LoadDocumentStyles()
        {
            this.AdminDocumentStyleList = CMM.AdminDocumentStyle.List();
        }
        public void UpdateDocumentStyles()
        {
            for (int counter = 0; counter < this.AdminDocumentStyleList.Length; counter++)
            {
                CMM.AdminDocumentStyle adminDocumentStyle = this.AdminDocumentStyleList[counter];
                if (adminDocumentStyle.ReportUsed)
                {
                    //load a new one in case it was used in another report
                    adminDocumentStyle = new AdminDocumentStyle(adminDocumentStyle.AdminDocumentStyleID);
                    int timesUsed = adminDocumentStyle.TimesUsed;
                    timesUsed++;
                    adminDocumentStyle.Update("TimesUsed", timesUsed);
                    adminDocumentStyle.Update("LastUsed", "getdate()");
                }

            }
        }
        
        
        /*************************************************************************/
        /* FREEZE OPTIONS */
        /*************************************************************************/
        #region
        public void FreezePane(int rowIndex, int colIndex)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.FreezePanes(rowIndex, colIndex);
        }
        public void UnfreezePanes()
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.UnfreezePanes();

        }
        public void FreezeHeader()
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.FreezePanes(1, 0);
            worksheet.AutoFilterMode = false;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* FILTER OPTIONS */
        /*************************************************************************/
        #region
        public void SetFilter(int rowIndex, int numRows, int columnStartIndex, int numColumns, int filterIndex = -1, object filterValue = null)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            if (filterIndex > -1)
            {
                worksheet.Range[rowIndex, columnStartIndex, numRows, numColumns].AutoFilter(filterIndex, filterValue);
            }
            else
            {
                worksheet.Range[rowIndex, columnStartIndex, numRows, numColumns].AutoFilter();

            }

        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* MERGE OPTIONS */
        /*************************************************************************/
        #region

        public void MergeHeaderColumns(int rowIndex, int colStart, int colCount, string writeText)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            this.WriteCellDataHeader(rowIndex, colStart, writeText);
            worksheet.Range[rowIndex, colStart, 1, colCount].Merge();
        }
        public void MergeColumnData(int rowIndex, int colStart, int colCount, string writeText, string cellType, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //make sure we have a valid style name
            styleName = SetStyleName(styleName);
            
            this.WriteCellData(rowIndex, colStart, writeText, cellType, styleName);
            try
            {

                worksheet.Range[rowIndex, colStart, 1, colCount].Merge();
                worksheet.Range[rowIndex, colStart, 1, colCount].Style = this.CMMWorkbook.Styles[styleName];
            }
            catch
            {
                Console.WriteLine("Bad Merge");
            }
        }
        public void MergeRowData(int rowIndex, int colIndex, int rowCount, string writeText, string cellType, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            this.WriteCellData(rowIndex, colIndex, writeText, cellType, styleName);
            worksheet.Range[rowIndex, colIndex, rowCount, 1].Merge();
            worksheet.Range[rowIndex, colIndex, rowCount, 1].Orientation = -90;
            worksheet.Range[rowIndex, colIndex, rowCount, 1].VerticalAlignment = VerticalAlignment.Center;

        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* CELL, ROW, COLUMN OPTIONS */
        /*************************************************************************/
        #region
        public void SetCellWidth(int rowIndex, int columnCounter, int numPixels)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.Range[rowIndex, columnCounter].ColumnWidthInPixel = numPixels;
        }
        public void SetCellHeight(int rowIndex, int columnCounter, int numPixels)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.Range[rowIndex, columnCounter].RowHeight = numPixels;
        }
        public void SetWrapText(int rowIndex, int columnCounter)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.Range[rowIndex, columnCounter].WrapText = true;
        }
        public void HideColumn(int column)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            IRange range = worksheet.Columns[column];
            range.Columns.Hidden = true;
        }
        public void CellAlignment(int rowIndex, int columnIndex, string alignment)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            this.CurrentRow = rowIndex;
            this.CurrentColumn = columnIndex;
            this.CellAlignment(alignment);
        }
        public void CellAlignment(string alignmentType)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            switch (Functions.LowerCase(alignmentType))
            {
                case "right":
                    worksheet.Range[this.CurrentRow, this.CurrentColumn].HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Right;
                    break;
                case "center":
                    worksheet.Range[this.CurrentRow, this.CurrentColumn].HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Center;
                    break;
                default:
                    worksheet.Range[this.CurrentRow, this.CurrentColumn].HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Left;
                    break;


            }

        }
        public void CellWidth(int numPixels)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            double adjustedWidth = numPixels * CMMExcel.PixelWidthAdjustment;
            int roundedWidth = Functions.cmm_cint(adjustedWidth);


            worksheet.Columns[this.CurrentColumn].ColumnWidthInPixel = roundedWidth;
        }
        public void RowHeight(int rowIndex, int rowHeight)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            double adjustHeight = rowHeight * CMMExcel.PixelHeightAdjustment;
            int roundedHeight = Functions.cmm_cint(adjustHeight);

            worksheet.Rows[rowIndex].RowHeightInPixel = roundedHeight;

        }
        public void CellSettings(string cellType)
        {
            switch (Functions.LowerCase(cellType))
            {
                case "projecttype":
                    this.CellWidth(150);
                    this.CellAlignment("left");
                    break;
                case "name":
                    this.CellWidth(200);
                    this.CellAlignment("left");
                    break;
                case "month":
                    this.CellWidth(150);
                    this.CellAlignment("center");
                    break;
                case "email":
                    this.CellWidth(250);
                    this.CellAlignment("left");
                    break;
                case "quarter":
                    this.CellWidth(100);
                    this.CellAlignment("center");
                    break;
                case "market":
                    this.CellWidth(200);
                    this.CellAlignment("left");
                    break;
                case "market-code":
                    this.CellWidth(100);
                    this.CellAlignment("center");
                    break;
                case "diary-type":
                    this.CellWidth(125);
                    this.CellAlignment("center");
                    break;
                case "number-comma":
                    this.CellWidth(100);
                    this.CellAlignment("right");
                    break;
                case "statustype":
                case "status-type":
                    this.CellWidth(125);
                    this.CellAlignment("center");
                    break;
                case "dayofweek":
                case "dow":
                    this.CellWidth(150);
                    this.CellAlignment("center");
                    break;
                case "yesno":
                case "yn":
                case "yes":
                case "no":
                case "bool":
                    this.CellWidth(100);
                    this.CellAlignment("center");
                    break;
                case "vendor":
                    this.CellWidth(200);
                    this.CellAlignment("left");
                    break;
                case "station":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "owner":
                    this.CellWidth(355);
                    this.CellAlignment("left");
                    break;
                case "salesorder":
                case "project":
                    this.CellWidth(350);
                    this.CellAlignment("left");
                    break;
                case "format":
                    this.CellWidth(250);
                    this.CellAlignment("left");
                    break;
                case "song":
                    this.CellWidth(90);
                    this.CellAlignment("center");
                    break;
                case "song-year":
                case "songyear":
                case "year":
                    this.CellWidth(60);
                    this.CellAlignment("center");
                    break;
                case "date":
                    this.CellWidth(150);
                    this.CellAlignment("center");
                    break;
                case "id":
                    this.CellWidth(100);
                    this.CellAlignment("center");
                    break;
                case "number":
                    this.CellAlignment("center");
                    break;
                case "number-right":
                    this.CellAlignment("right");
                    break;
                case "mbsid":
                    this.CellWidth(80);
                    this.CellAlignment("center");
                    break;
                case "money":
                case "currency":
                    this.CellWidth(90);
                    this.CellAlignment("right");
                    break;
                case "crg":
                case "grc":
                    this.CellWidth(45);
                    this.CellAlignment("center");
                    break;
                case "gselector-category":
                case "cat":
                case "category":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "gselector-energy":
                case "energy":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "gselector-mood":
                case "mood":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "gselector-era":
                case "era":
                    this.CellWidth(125);
                    this.CellAlignment("left");
                    break;
                case "gselector-tempo":
                case "tempo":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "gselector-genre":
                case "genre":
                    this.CellWidth(175);
                    this.CellAlignment("left");
                    break;
                case "gselector-musicpoint":
                    this.CellWidth(100);
                    this.CellAlignment("center");
                    break;
                case "gselector-theme":
                case "theme":
                    this.CellWidth(175);
                    this.CellAlignment("left");
                    break;
                case "gselector-content":
                case "content":
                    this.CellWidth(175);
                    this.CellAlignment("left");
                    break;
                case "gselector-code":
                case "soundcode":
                case "sound-code":
                    this.CellWidth(100);
                    this.CellAlignment("left");
                    break;
                case "freq":
                case "frequency":
                    this.CellWidth(75);
                    this.CellAlignment("center");
                    break;
                case "artist":
                case "title":
                case "songtitle":
                case "artistname":
                    this.CellWidth(250);
                    this.CellAlignment("left");
                    break;
                case "project-count":
                case "projectcount":
                    this.CellWidth(95);
                    this.CellAlignment("center");
                    break;
                case "record-label":
                case "record-label-group":
                case "record label":
                case "record label group":
                    this.CellWidth(125);
                    this.CellAlignment("left");
                    break;
                case "center":
                    this.CellAlignment("center");
                    break;
                case "notes":
                case "updates":
                    this.CellAlignment("left");
                    break;
                case "slogan":
                case "branding":
                    this.CellWidth(300);
                    this.CellAlignment("left");
                    break;
                default:
                    this.CellAlignment("left");
                    break;


            }
        }
        public void CellFormat(string cellType)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            switch (cellType)
            {
                case "percentage-one-decimal":
                    worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "###0.0%";
                    break;
                case "two-decimal":
                    worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.00";
                    break;
            }

        }
        public void ActivateCell(int row, int col)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            IRange worksheetRange = worksheet.Range[row, col];

            worksheetRange.Activate();
        }
        public void SelectCell(int row, int col)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            IRange worksheetRange = worksheet.Range[row, col];

            worksheetRange.Select();
        }
        #endregion
        /*************************************************************************/

        /*********************************************************************************************/
        /* HEADER OPTIONS
        /*********************************************************************************************/
        #region
        public void WriteCellHeader(int columnNumber, string writeValue, string cellType = "", int numPixels = 0, string styleName = "CMM_HEADER")
        {
            writeValue = ReplacePipeLineBreak(writeValue);

            this.CurrentColumn = columnNumber;
            WriteCellDataHeader(0, this.CurrentColumn, CMM.Functions.cmm_cstr(writeValue), cellType, numPixels, styleName);
        }
        public void WriteCellHeader(int rowIndex, int columnNumber, string writeValue, string cellType = "", int numPixels = 0, string styleName = "CMM_HEADER")
        {
            writeValue = ReplacePipeLineBreak(writeValue);

            this.CurrentColumn = columnNumber;
            WriteCellDataHeader(rowIndex, this.CurrentColumn, CMM.Functions.cmm_cstr(writeValue), cellType, numPixels, styleName);
        }
        public void WriteCellDataHeader(int rowIndex, int columnCounter, string writeValue, string cellType = "", int numPixels = 0, string styleName = "CMM_HEADER")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            this.CurrentRow = rowIndex;
            this.CurrentColumn = columnCounter;

            //make sure we havea valid sytleName
            styleName = SetStyleName(styleName);


            writeValue = ReplacePipeLineBreak(writeValue);

            writeValue = CMM.Functions.cmm_text_excel(writeValue);
            string[] checkLines = Functions.Split(writeValue, "line");

            if (checkLines.Length > 1)
            {
                double currentRowHeight = worksheet.Rows[rowIndex].RowHeightInPixel;
                double newRowHeight = (checkLines.Length * 20);

                if (newRowHeight > currentRowHeight)
                {
                    worksheet.Rows[rowIndex].RowHeightInPixel = newRowHeight;
                }
            }

            this.CellSettings(cellType);

            if (numPixels > 0)
            {
                if (numPixels > 1785)
                {
                    numPixels = 1785;
                }
                worksheet.Range[rowIndex, columnCounter].ColumnWidthInPixel = numPixels;
            }

            //always make it centered
            this.CellAlignment("center");

            try
            {
                worksheet.Range[rowIndex, columnCounter].Style = this.CMMWorkbook.Styles[styleName];
            }
            catch
            {

            }

            //  int numLines = 
            worksheet.Range[rowIndex, columnCounter].Value = writeValue;
            worksheet.Range[rowIndex, columnCounter].WrapText = true;
            worksheet.Range[rowIndex, columnCounter].ShrinkToFit = true;

        }
        public void WriteCellDataHeader(int columnCounter, string writeValue, string cellType = "", int numPixels = 0, string styleName = "CMM_HEADER")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            this.CurrentRow = 0;
            this.CurrentColumn = columnCounter;
            //make sure we havea valid sytleName
            styleName = SetStyleName(styleName);

            writeValue = ReplacePipeLineBreak(writeValue);

            writeValue = CMM.Functions.cmm_text_excel(writeValue);
            string[] checkLines = Functions.Split(writeValue, "line");

            if (checkLines.Length > 1)
            {
                double currentRowHeight = worksheet.Rows[0].RowHeightInPixel;
                double newRowHeight = (checkLines.Length * 22);

                if (newRowHeight > currentRowHeight)
                {
                    worksheet.Rows[0].RowHeightInPixel = newRowHeight;
                }
            }
            //  int numLines = 
            worksheet.Range[0, columnCounter].Value = writeValue;
            worksheet.Range[0, columnCounter].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[0, columnCounter].WrapText = true;

            this.CellSettings(cellType);

            if (numPixels > 0)
            {
                worksheet.Range[0, columnCounter].ColumnWidthInPixel = numPixels;
            }

            //always make it centered
            this.CellAlignment("center");

        }
        #endregion
        /*********************************************************************************************/

        /*********************************************************************************************/
        /* WRITE CELL DATA
        /*********************************************************************************************/
        #region       
        public void WriteCellData(int rowCounter, int columnCounter, string writeValue, string cellType = "", string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            styleName = this.SetStyleName(styleName);

            bool dataWritten = WriteCellDataByType(rowCounter, columnCounter, writeValue, cellType, styleName);

            if (dataWritten)
            {
                return;
            }

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;


            WriteCellDataText(writeValue, cellType, styleName);


        }
        public void WriteCellData(int rowCounter, int columnCounter, int writeValue, string cellType = "", string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            styleName = this.SetStyleName(styleName);

            if (string.IsNullOrEmpty(cellType))
            {
                cellType = "number";
            }
            bool dataWritten = WriteCellDataByType(rowCounter, columnCounter, writeValue, cellType, styleName);

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;


            if (!dataWritten)
            {
                WriteCellDataNumber(writeValue, styleName);
                this.CellSettings("number");
            }


        }
        public void WriteCellData(int rowCounter, int columnCounter, double writeValue, string cellType = "", string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            styleName = this.SetStyleName(styleName);

            bool dataWritten = WriteCellDataByType(rowCounter, columnCounter, writeValue, cellType, styleName);

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;

            if (!dataWritten)
            {
                WriteCellDataNumber(writeValue, styleName);
            }

        }
        public void WriteCellDataValidation(int rowCounter, int columnCounter, string writeValue, string validationList, string cellType = "", string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            styleName = this.SetStyleName(styleName);

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;

            if (string.IsNullOrEmpty(styleName))
            {
                styleName = "CMM_STANDARD";
            }

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Validation.Add(ValidationType.List, ValidationAlertStyle.Stop, ValidationOperator.Between, validationList);
            IValidation validation = worksheet.Range[this.CurrentRow, this.CurrentColumn].Validation;
            validation.InCellDropdown = true;
            WriteCellDataText(writeValue.ToString(), cellType, styleName);
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "@";

            this.CellSettings(cellType);
        }
        public bool WriteCellDataByType(int rowCounter, int columnCounter, object writeValue, string cellType = "", string styleName = "CMM_STANDARD")
        {
            bool dataWritten = false;
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            styleName = this.SetStyleName(styleName);

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;

            //DION?
            if (writeValue == null)
            {
                writeValue = "";
            }
            switch (cellType)
            {
                case "time-format":
                    WriteCellTime(Functions.cmm_cstr(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "rank":
                    WriteCellDataRank(CMM.Functions.cmm_cint(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "rank-tie":
                    WriteCellRankTie(CMM.Functions.cmm_cint(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "money":
                case "currency":
                    WriteCellDataMoney(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "percent":
                case "percentage":
                    WriteCellDataPercent(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "percentage-one-decimal":
                case "percent-one-decimal":
                    WriteCellDataPercentOneDecimal(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "percentage-two-decimal":
                case "percent-two-decimal":
                    WriteCellDataPercentOneDecimal(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "one-decimal":
                    WriteCellOneDecimal(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "one-decimal-center":
                    WriteCellOneDecimalCenter(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "tally-time":
                    WriteCellTallyTimeCenter(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "two-decimal-center":
                    WriteCellTwoDecimalCenter(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "two-decimal":
                    WriteCellTwoDecimal(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "three-decimal":
                    WriteCellThreeDecimal(CMM.Functions.cmm_csng(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "freq":
                case "frequency":
                    if (writeValue.ToString() == "0")
                    {
                        WriteCellDataText("", cellType, styleName);
                    }
                    else
                    {
                        WriteCellDataText(writeValue.ToString(), cellType, styleName);
                    }
                    dataWritten = true;
                    break;
                case "number-comma":
                    WriteCellDataNumberWithComma(Functions.cmm_cint(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "number-no-comma":
                    WriteCellDataNumberNoComma(Functions.cmm_cint(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "datetime":
                    DateTime dateTime = Convert.ToDateTime(writeValue);
                    WriteCellDataDateTime(dateTime, styleName);
                    dataWritten = true;
                    break;
                case "date":
                    if (Functions.IsDate(writeValue))
                    {
                        DateTime dateTime2 = Convert.ToDateTime(writeValue);
                        WriteCellDataDate(dateTime2, styleName);
                        dataWritten = true;
                    }
                    else
                    {

                        WriteCellDataText(writeValue.ToString(), cellType, styleName);
                    }
                    break;
                case "time":
                case "Title":
                case "title":
                case "Artist":
                case "artist":
                case "text":
                case "string":
                case "updates":
                case "notes":
                    WriteCellDataText(writeValue.ToString(), cellType, styleName);
                    dataWritten = true;
                    break;
                case "number":
                    WriteCellDataNumber(Functions.cmm_cint(writeValue), styleName);
                    dataWritten = true;
                    break;
                case "gselector-tempo":
                case "gselector-mood":
                case "gselector-energy":
                    if (Functions.cmm_isNumeric(writeValue.ToString()))
                    {
                        WriteCellDataNumber(Functions.cmm_cint(writeValue), styleName);
                        dataWritten = true;
                    }
                    else
                    {
                        WriteCellDataText(writeValue.ToString(), cellType, styleName);
                        dataWritten = true;
                        break;
                    }
                    break;
                case "gselector-category":
                    WriteCellDataText(writeValue.ToString(), cellType, styleName);
                    dataWritten = true;
                    break;
                case "formula":
                    WriteCellDataFormula(writeValue.ToString(), cellType, styleName);
                    dataWritten = true;
                    break;

                default:
                    this.CellSettings(cellType);
                    break;

            }


            return dataWritten;
        }
        #endregion

        /*********************************************************************************************/
        /* WRITE CELL DATA - PART 2
        /*********************************************************************************************/
        #region
        private void WriteCellDataFormula(string writeValue, string cellType, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            worksheet.Range[this.CurrentRow, this.CurrentColumn].Formula = writeValue;
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];


            this.CellSettings(cellType);
        }
        private void WriteCellDataText(string writeValue, string cellType, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            writeValue = Functions.cmm_text_excel(writeValue);

            string[] checkLines = Functions.Split(writeValue, "line");

            if (checkLines.Length > 1)
            {
                double currentRowHeight = worksheet.Rows[this.CurrentRow].RowHeightInPixel;
                double newRowHeight = (checkLines.Length * 22);

                if (newRowHeight > currentRowHeight)
                {
                    worksheet.Rows[this.CurrentRow].RowHeightInPixel = newRowHeight;
                }

                worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
                worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
                worksheet.Range[this.CurrentRow, this.CurrentColumn].WrapText = true;
            }
            else
            {
                worksheet.Range[this.CurrentRow, this.CurrentColumn].WrapText = false;
                worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
                worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            }

            this.CellSettings(cellType);
        }
        private void WriteCellDataNumber(int writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellDataNumberWithComma(int writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "######,##0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number-right");
        }
        private void WriteCellDataNumberNoComma(int writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number-right");
        }
        private void WriteCellDataNumber(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.000";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellOneDecimal(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number-right");
        }
        private void WriteCellOneDecimalCenter(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("center");
        }
        private void WriteCellTallyTimeCenter(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            
            string newWriteValue = "";

            if (writeValue < 0)
            {
                newWriteValue = "";
            }
            else
            {
                //convert to time
                writeValue = writeValue * 100;
                writeValue = Functions.cmm_round(writeValue);
                writeValue = Functions.cmm_divide(writeValue, 100);

                if (writeValue == 0)
                {
                    newWriteValue = "0:00";
                }
                if (writeValue > 0)
                {
                    newWriteValue = writeValue.ToString();
                    string[] writeArray = Functions.Split(newWriteValue, ".");

                    if (writeArray.Length == 2)
                    {
                        switch (writeArray[1])
                        {
                            case "0":
                                newWriteValue = writeArray[0] + ":00";
                                break;
                            case "3":
                                newWriteValue = writeArray[0] + ":30";
                                break;
                            case "45":
                                newWriteValue = writeArray[0] + ":45";
                                break;
                            default:
                                newWriteValue = writeArray[0] + ":" + Functions.cmm_leadingZeros(writeArray[1], 2);
                                break;
                        }
                    }
                    if (writeArray.Length == 1)
                    {
                        newWriteValue = writeArray[0] + ":00";
                    }
                }
            }
            
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = newWriteValue;

            this.CellSettings("number-right");
        }
        private void WriteCellTwoDecimalCenter(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.00";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("center");
        }
        private void WriteCellTwoDecimal(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.00";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number-right");
        }
        private void WriteCellThreeDecimal(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "########0.000";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number-right");
        }
        private void WriteCellDataPercent(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "###0%";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellDataPercentOneDecimal(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "###0.0%";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellDataPercentTwoDecimal(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "###0.00%";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellDataRank(int writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //make sure we havea valid sytleName
            styleName = SetStyleName(styleName);


            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "###0";
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;

            this.CellSettings("number");
        }
        private void WriteCellDataMoney(double writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "$#,##0.00";

            this.CellSettings("money");

        }
        private void WriteCellTime(string writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "h:mm:ss AM/PM";


        }
        private void WriteCellRankTie(int writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
            worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "0\\t";

            this.CellSettings("center");
        }
        private void WriteCellDataDate(DateTime writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            if (!string.IsNullOrEmpty(Functions.cmm_date(writeValue)))
            {
                worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "mm/dd/yy";
            }
            else
            {
                this.CellAlignment("center");
            }

            try
            {
                worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;
            }
            catch
            {

            }


            this.CellSettings("date");
        }
        private void WriteCellDataDateTime(DateTime writeValue, string styleName)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            worksheet.Range[this.CurrentRow, this.CurrentColumn].Style = this.CMMWorkbook.Styles[styleName];
            if (!string.IsNullOrEmpty(Functions.cmm_date(writeValue)))
            {
                worksheet.Range[this.CurrentRow, this.CurrentColumn].NumberFormat = "mm/dd/yy hh:mm AM/PM";
            }
            else
            {
                this.CellAlignment("center");
            }
            worksheet.Range[this.CurrentRow, this.CurrentColumn].Value = writeValue;


            this.CellSettings("date");
        }
        #endregion

        /*************************************************************************/
        /*  Specific Field Type Writes
        /*************************************************************************/
        #region
        public void WriteCellDataTabLink(int rowCounter, int columnCounter, string tabName, string linkText, string styleName = "")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            styleName = SetStyleName(styleName);

            string tabLink = "'" + tabName + "'!$A$1";
            worksheet.Range[rowCounter, columnCounter].Hyperlinks.Add(worksheet.Range[rowCounter, columnCounter], null, tabLink, "Go to Tab", linkText);
            worksheet.Range[rowCounter, columnCounter].Style = this.CMMWorkbook.Styles[styleName];


            this.CellAlignment(rowCounter, columnCounter, "center");
        }

        public void WriteCellDataHyperLink(int rowCounter, int columnCounter, string hyperLink, string linkText, string styleName = "")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            styleName = SetStyleName(styleName);

            worksheet.Range[rowCounter, columnCounter].Hyperlinks.Add(worksheet.Range[rowCounter, columnCounter], hyperLink, "", "", linkText);
            worksheet.Range[rowCounter, columnCounter].Style = this.CMMWorkbook.Styles[styleName];


            this.CellAlignment(rowCounter, columnCounter, "center");
        }
        public void WriteCellDataQuintileRollUp(int rowCounter, int columnCounter, double writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //if it's zero, then don't write
            if (writeValue <= 0)
            {
                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "three-decimal", styleName);
            }
            this.CellSettings("center");
            this.CellWidth(75);

        }
        public void WriteCellDataTAAScore(int rowCounter, int columnCounter, double writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //if it's zero, then don't write
            if (writeValue <= 0)
            {
                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "two-decimal", styleName);
            }
            this.CellSettings("center");
            this.CellWidth(75);

        }
        public void WriteCellDataTAADifference(int rowCounter, int columnCounter, double writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue == 0)
            {
                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "two-decimal", styleName);
            }
            this.CellSettings("center");
            this.CellWidth(75);


        }
        public void WriteCellDataTAARank(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //if it's zero, then don't write
            if (writeValue <= 0)
            {
                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "", styleName);
            }
            this.CellSettings("center");
            this.CellWidth(75);


        }
        public void WriteCellDataSongYear(int rowCounter, int columnCounter, int songYear, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (songYear <= 0)
            {
                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, songYear, "", styleName);
            }


        }
        public void WriteCellDataSongScore(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD", bool writeZeroForNone = true)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue <= 0)
            {
                if (writeZeroForNone)
                {
                    WriteCellData(rowCounter, columnCounter, 0, "", styleName);
                }
                else
                {
                    WriteCellData(rowCounter, columnCounter, "", "", styleName);
                }
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "", styleName);
            }


        }
        public void WriteCellDataSpins(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;

            //if it's zero, then don't write
            if (writeValue < 0)
            {

                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "", styleName);
            }

            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;
            this.CellSettings("center");
            this.SetCellWidth(rowCounter, columnCounter, 85);

        }
        public void WriteCellDataSpinsRank(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue < 0)
            {

                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "", styleName);
            }
            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;
            this.CellSettings("center");
            this.CellWidth(85);

        }
        public void WriteCellDataSpinsNumStations(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue < 0)
            {

                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "", styleName);
            }
            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;
            this.CellSettings("center");
            this.SetCellWidth(rowCounter, columnCounter, 85);

        }
        public void WriteCellDataGSelectorScheduleOrder(int rowCounter, int columnCounter, int writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue == 0)
            {
                WriteCellData(rowCounter, columnCounter, "X", "", "ScheduleLog");
                this.CurrentRow = rowCounter;
                this.CurrentColumn = columnCounter;
                this.CellSettings("center");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue);
            }


        }
        public void WriteCellDataPeakWeek(int rowCounter, int columnCounter, string writeValue)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (string.IsNullOrEmpty(writeValue))
            {

                WriteCellData(rowCounter, columnCounter, "N/A", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "date");
            }
            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;
            this.CellSettings("center");
            this.CellWidth(85);

        }
        public void WriteCellDataPeakValue(int rowCounter, int columnCounter, int writeValue)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;


            //if it's zero, then don't write
            if (writeValue <= 0)
            {

                WriteCellData(rowCounter, columnCounter, "", "", "");
            }
            else
            {
                WriteCellData(rowCounter, columnCounter, writeValue, "");
            }
            this.CurrentRow = rowCounter;
            this.CurrentColumn = columnCounter;
            this.CellSettings("center");
            this.CellWidth(85);

        }
        public void WriteCellDataTurnOver(int rowCounter, int columnCounter, string writeValue, string styleName = "CMM_STANDARD")
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            WriteCellData(rowCounter, columnCounter, writeValue, "string", styleName);
            this.CellSettings("center");


        }
        #endregion
        /*************************************************************************/

        /***********************************************************************************/
        /* GET CELL DATA */
        /* this will get data from a specific cell */
        /***********************************************************************************/
        #region
        public string GetCellData(int row, int col)
        {
            return GetCellDataFromSheet(this.CMMCurrentWorksheet, row, col);
        }
        public static string GetCellData(CMM.CMMExcel cmmExcel, int row, int col)
        {
            return GetCellData(cmmExcel, row, col);
        }
        public static string GetCellDataFromSheet(IWorksheet worksheet, int row, int col)
        {
            IRange worksheetRange = worksheet.Range[row, col];

            object tempValue = worksheetRange.Value;
            string cellValue = Functions.cmm_cstr(tempValue);

            return cellValue;
        }
        #endregion


        /*************************************************************************/
        //   ADDIONTAL OPTIONS
        /*************************************************************************/
        #region
        public string ReplacePipeLineBreak(string writeValue)
        {
            writeValue = Functions.cmm_replace(writeValue, " |", "|");
            writeValue = Functions.cmm_replace(writeValue, "| ", "|");
            writeValue = Functions.cmm_replace(writeValue, "|", "\n");

            return writeValue;
        }

        public void SetDirty()
        {
            this.CMMWorkbook.DeferUpdateDirtyState = true;

        }            
       
        public void SetDownloadLog(int personnelID, string fileType)
        {
            this.DownloadLog = CMM.FileDownloadLog.Add(personnelID);
            this.DownloadLog.Update("FileType", fileType);
        }
        public void SetPage(int pageID)
        {
            this.DownloadLog.Update("PageID", pageID);
        }
        public void SetReport(string reportType, int reportID)
        {
            this.DownloadLog.Update("FileType", reportType);
        }
        public void SetUser(int userID)
        {
            this.DownloadLog = CMM.FileDownloadLog.Add(userID);
        }
        




        public void SetCurrentWorksheet(int tabIndex)
        {
            this.CMMCurrentWorksheet = this.CMMWorkbook.Worksheets[tabIndex];

        }
        public void NewWorkSheet(int counter, string tabName)
        {
            tabName = Functions.CleanTabName(tabName);

            if (counter > 0)
            {
                this.CMMWorkbook.Worksheets.Add();

            }

            IWorksheet worksheet = this.CMMWorkbook.Worksheets[counter];

            if (!string.IsNullOrEmpty(tabName))
            {
                worksheet.Name = tabName;
            }
            worksheet.FreezePanes(1, 0);
            this.SetCurrentWorksheet(counter);
        }
        public void UpdateTabName(string tabName)
        {
            tabName = Functions.CleanTabName(tabName);

            IWorksheet worksheet = this.CMMCurrentWorksheet;
            worksheet.Name = tabName;
        }
         
        public void SetZoom(int zoomValue = 100)
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            IWorksheetView worksheetView = worksheet.SheetView;
            worksheetView.Zoom = zoomValue;
        }

        public void HideGridLines()
        {
            IWorksheet worksheet = this.CMMCurrentWorksheet;
            IWorksheetView worksheetView = worksheet.SheetView;
            worksheetView.DisplayGridlines = false;
        }

        public static DataTable ConvertToDataTable(string fileName)
        {
            DataTable dataTable = new DataTable();
            CMMExcel cmmExcel = new CMM.CMMExcel();
            cmmExcel.CMMWorkbook.Open(fileName: fileName);
            cmmExcel.SetCurrentWorksheet(0);

            int numColumns = cmmExcel.CMMWorkbook.Worksheets[0].ColumnCount;

            for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
            {
                string headerCell = cmmExcel.GetCellData(0, columnCounter);
                dataTable.Columns.Add(headerCell);

            }
            for (int rowCounter = 1; rowCounter < cmmExcel.CMMCurrentWorksheet.RowCount; rowCounter++)
            {
                DataRow dataRow = dataTable.NewRow();

                for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
                {
                    dataRow[columnCounter] = cmmExcel.GetCellData(rowCounter, columnCounter);

                }
                dataTable.Rows.Add(dataRow);

            }
            return dataTable;

        }

        public static string ColumnIndexToColumnLetter(int colIndex)
        {

            //dionx?
            int div = colIndex;
            string colLetter = String.Empty;
            int mod = 0;

            while (div > 0)
            {
                mod = (div - 1) % 26;
                colLetter = (char)(65 + mod) + colLetter;
                div = (int)((div - mod) / 26);
            }
            return colLetter;
        }

        #endregion






        /*************************************************************************/
        //   TEST SEND EXCEL
        /*************************************************************************/
        public static void TestSendExcel()
        {
            CMM.Personnel personnel = new Personnel(36353);

            //setup excel
            string todayDate = Functions.Today();
            string folderPath = "";
            folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
            Functions.DirectoryCreate(folderPath);
            folderPath += "test\\";
            Functions.DirectoryCreate(folderPath);

            string excelFileName = "ExcelTest_" + Functions.DateTimeStamp(true) + ".xlsx";
            string fullPath = folderPath + excelFileName;

            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);
            cmmExcel.NewWorkSheet(0, "Test");

            int rowIndex = 0;
            int columnIndex = -1;

            //header
            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Test", "", 100);

            rowIndex++;
            cmmExcel.WriteCellData(rowIndex, columnIndex, "Here");

            rowIndex++;
            cmmExcel.WriteCellData(5, 0, 3);

            rowIndex++;
            cmmExcel.WriteCellData(5, 1, 4);

            string formula = "=A6+B6";

            rowIndex++;
            cmmExcel.WriteCellData(5, 2, formula, "formula");
           
            ComboBoxCellType cellType = new ComboBoxCellType
            {
                EditorValueType = EditorValueType.Value
            };
            ComboBoxCellItem item = new ComboBoxCellItem
            {
                Value = "US",
                Text = "United States"
            };
            cellType.Items.Add(item);
            item = new ComboBoxCellItem
            {
                Value = "CN",
                Text = "China"
            };
            cellType.Items.Add(item);
            item = new ComboBoxCellItem
            {
                Value = "JP",
                Text = "Japan"
            };
            cellType.Items.Add(item);

            cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[0];
            cmmExcel.CMMCurrentWorksheet.Range["F5:G6"].CellType = cellType;
            cmmExcel.CMMCurrentWorksheet.Range["F5"].Value = "CN";


            cmmExcel.CMMCurrentWorksheet.Range["H6"].Validation.Add(ValidationType.List, ValidationAlertStyle.Stop,ValidationOperator.Between, "CN,US,JP");
            IValidation validation = cmmExcel.CMMCurrentWorksheet.Range["H6"].Validation;
            validation.InCellDropdown = true;


            cmmExcel.Save();

            CMM.Email email = new Email(Email.INTRANET);
            //make updates to subject and message
            email.To = personnel.Email;
            email.Subject = "Test Excel";
            email.Message = "File is attached";
            email.AttachmentLocation = fullPath;
            email.Send();


        }
        /*************************************************************************/



        /*************************************************************************/
        //   ADDITIONAL CLASSES
        /*************************************************************************/
        public class Styles
        {
            private const int HORIZONTAL_LEFT = 1;
            private const int HORIZONTAL_CENTER = 2;
            private const int HORIZONTAL_RIGHT = 3;

            public string FontName1 = "Century Gothic";
            public string FontName2 = "Calibri";
            public string FontName3 = "Times New Roman";
            public int FontSize = 11;
            public bool FontBold = false;

            public int HorizontalAlignment = HORIZONTAL_LEFT;
            public System.Drawing.Color FontColor = System.Drawing.Color.FromArgb(0, 0, 0);
            public System.Drawing.Color FillColor = System.Drawing.Color.FromArgb(255, 255, 255);
            public bool Pattern = false;
            public bool HasBorder = false;
            public bool HasItalics = false;

            public Styles()
            {
            }


            

            public static CMM.CMMExcel.Styles CreateStyleFromDocumentStyle(CMM.AdminDocumentStyle adminDocumentStyle, bool hasBorder)
            {
                CMM.CMMExcel.Styles style = new CMM.CMMExcel.Styles();
                
                CMM.AdminColor fontColor = new AdminColor(adminDocumentStyle.FontAdminColorID);
                CMM.AdminColor fillColor = new AdminColor(adminDocumentStyle.FillAdminColorID);

                style.FontColor = System.Drawing.Color.FromArgb(fontColor.ColorRed, fontColor.ColorGreen, fontColor.ColorBlue);
                style.FillColor = System.Drawing.Color.FromArgb(fillColor.ColorRed, fillColor.ColorGreen, fillColor.ColorBlue);
                style.HorizontalAlignment = adminDocumentStyle.TextAlignment;
                style.FontBold = adminDocumentStyle.FontBold;
                style.HasItalics = adminDocumentStyle.FontItalics;

                if (hasBorder)
                {
                    style.HasBorder = hasBorder;
                }
                else
                {
                    style.HasBorder = adminDocumentStyle.HasBorder;
                }
               

                //return the style
                return style;
            }

            public static void CreateStyle(IWorkbook workBook, string styleName, int fontStyleID = 0, bool hasBorder = false)
            {
                //**********************************************************************
                //make sure we have a valid style name
                //**********************************************************************
                if (string.IsNullOrEmpty(styleName))
                {
                    styleName = "CMM_STANDARD";
                }

                //**********************************************************************
                //Mark Sure We havea valid font name
                //**********************************************************************
                if (fontStyleID == 0)
                {
                    fontStyleID = 1;
                }

                //**********************************************************************
                //bool to set variable to see if style exists
                //**********************************************************************
                bool styleExists = false;

                //**********************************************************************
                //see if the style already exists
                //**********************************************************************
                #region
                for (int counter = 0; counter < workBook.Styles.Count; counter++)
                {
                    GrapeCity.Documents.Excel.IStyle checkStyle = workBook.Styles[counter];
                    string checkStyleName = checkStyle.Name;

                    if (checkStyleName == styleName)
                    {
                        styleExists = true;
                        break;
                    }
                }
                #endregion

                //**********************************************************************
                //Only if we don't already have the style then we want to add it
                //**********************************************************************
                if (!styleExists)
                {
                    #region
                    try
                    {
                        //**********************************************************************
                        //see if we can find an Admin Document Style, if so, then build from that
                        //**********************************************************************
                        #region
                        CMM.CMMExcel.Styles cmmStyle = new Styles();
                        CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle(styleName);
                        if (adminDocumentStyle.AdminDocumentStyleID > 0)
                        {
                            cmmStyle = CreateStyleFromDocumentStyle(adminDocumentStyle, hasBorder);
                        }
                        else
                        {
                            styleName = "CMM_STANDARD";
                            adminDocumentStyle = new AdminDocumentStyle(styleName);
                            cmmStyle = CreateStyleFromDocumentStyle(adminDocumentStyle, hasBorder);
                        }
                        #endregion

                        //**********************************************************************
                        //only if we found the style do we want to add it
                        //**********************************************************************
                        #region
                        if (adminDocumentStyle.AdminDocumentStyleID > 0)
                        {
                            GrapeCity.Documents.Excel.IStyle newStyle = workBook.Styles.Add(styleName);

                            //**********************************************************************
                            //set the font name
                            //**********************************************************************
                            switch (fontStyleID)
                            {
                                case 1: //Century Gothic
                                    newStyle.Font.Name = cmmStyle.FontName1;
                                    break;
                                case 2: //Calibri
                                    newStyle.Font.Name = cmmStyle.FontName2;
                                    break;
                                case 3: //Times New Roman
                                    newStyle.Font.Name = cmmStyle.FontName3;
                                    break;
                            }

                            //**********************************************************************
                            //set the alignment
                            //**********************************************************************
                            switch (cmmStyle.HorizontalAlignment)
                            {
                                case HORIZONTAL_LEFT:
                                    newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Left;
                                    break;
                                case HORIZONTAL_CENTER:
                                    newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Center;
                                    break;
                                case HORIZONTAL_RIGHT:
                                    newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Right;
                                    break;

                            }

                            //**********************************************************************
                            //set other font settings
                            //**********************************************************************
                            newStyle.Font.Size = cmmStyle.FontSize;
                            newStyle.Font.Bold = cmmStyle.FontBold;
                            newStyle.Font.Color = cmmStyle.FontColor;

                            //**********************************************************************
                            //make sure we have a fill color
                            //**********************************************************************
                            if (cmmStyle.FillColor != System.Drawing.Color.FromArgb(255, 255, 255))
                            {
                                newStyle.Interior.Color = cmmStyle.FillColor;
                            }

                            //**********************************************************************
                            //set final font settings
                            //**********************************************************************                 
                            if (cmmStyle.HasBorder)
                            {
                                newStyle.Borders.Color = System.Drawing.Color.Black;
                                newStyle.Borders.LineStyle = BorderLineStyle.Thin;
                                newStyle.IncludeBorder = true;
                            }

                            if (cmmStyle.HasItalics)
                            {
                                newStyle.Font.Italic = true;
                            }

                            if (cmmStyle.Pattern)
                            {
                                newStyle.Interior.Pattern = GrapeCity.Documents.Excel.Pattern.Gray8;
                            }

                            //**********************************************************************
                            //return
                            //**********************************************************************                 
                            return;

                        }
                        else
                        {
                            return;
                        }
                        #endregion
                    }

                    catch
                    {
                        return;
                    }
                    #endregion
                }

            }
            public static GrapeCity.Documents.Excel.IStyle CreateStyle(IWorkbook workBook, string styleName, CMM.CMMExcel.Styles cmmStyle, int fontStyleID = 0, bool hasBorder = false)
            {
                //this is used for custom styles like - Moderator Notes
                try
                {
                    if (fontStyleID == 0)
                    {
                        fontStyleID = 1;
                    }
                    GrapeCity.Documents.Excel.IStyle newStyle = workBook.Styles.Add(styleName);


                    switch (fontStyleID)
                    {
                        case 1: //Century Gothic
                            newStyle.Font.Name = cmmStyle.FontName1;
                            break;
                        case 2: //Calibri
                            newStyle.Font.Name = cmmStyle.FontName2;
                            break;
                        case 3: //Times New Roman
                            newStyle.Font.Name = cmmStyle.FontName3;
                            break;
                    }


                    newStyle.Font.Size = cmmStyle.FontSize;
                    newStyle.Font.Bold = cmmStyle.FontBold;
                    newStyle.Font.Color = cmmStyle.FontColor;

                    if (cmmStyle.FillColor != System.Drawing.Color.FromArgb(255, 255, 255))
                    {
                        newStyle.Interior.Color = cmmStyle.FillColor;

                    }

                    switch (cmmStyle.HorizontalAlignment)
                    {
                        case HORIZONTAL_LEFT:
                            newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Left;
                            break;
                        case HORIZONTAL_CENTER:
                            newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Center;
                            break;
                        case HORIZONTAL_RIGHT:
                            newStyle.HorizontalAlignment = GrapeCity.Documents.Excel.HorizontalAlignment.Right;
                            break;

                    }

                    if (cmmStyle.Pattern)
                    {
                        newStyle.Interior.Pattern = GrapeCity.Documents.Excel.Pattern.Gray8;
                    }

                    if (cmmStyle.HasBorder)
                    {
                        newStyle.Borders.Color = System.Drawing.Color.Black;
                        newStyle.Borders.LineStyle = BorderLineStyle.Thin;
                        newStyle.IncludeBorder = true;
                    }

                    if (cmmStyle.HasItalics)
                    {
                        newStyle.Font.Italic = true;
                    }
                    return newStyle;
                }

                catch
                {
                    return null;
                }
            }

        }


        public class Columns
        {
            public int ColumnIndex = 0;
            public string ColumnHeader = "";
            public string ColumnName = "";
            public Columns() { }

            public static DropDownData[] DropDownList(Columns[] columnList)
            {
                //Called from CONNECT

                CMM.DropDownData[] dropDownList = new CMM.DropDownData[columnList.Length];

                for (int counter = 0; counter < columnList.Length; counter++)
                {
                    Columns column = columnList[counter];
                    dropDownList[counter] = new DropDownData();
                    dropDownList[counter].DropDownValue = column.ColumnIndex.ToString();
                    dropDownList[counter].DropDownDescription = column.ColumnHeader;
                }

                return dropDownList;

            }
            public static CMM.CMMExcel.Columns[] GetColumnList(string fileName, int sheetIndex)
            {
                CMM.CMMExcel.Columns[] columns = new CMM.CMMExcel.Columns[1];

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                GrapeCity.Documents.Excel.Workbook workBook = new GrapeCity.Documents.Excel.Workbook();
                workBook.Open(fileName);
                //Use sheet name to get worksheet.
                IWorksheet worksheet = null;

                worksheet = workBook.Worksheets[sheetIndex];


                int columnNumber = 0;

                columns[columnNumber] = new CMM.CMMExcel.Columns();
                columns[columnNumber].ColumnName = "N/A";
                columns[columnNumber].ColumnIndex = 0;
                columns[columnNumber].ColumnHeader = "";

                for (int columnCounter = 0; columnCounter < worksheet.Columns.Count; columnCounter++)
                {
                    string columnName = CMM.CMMExcel.GetCellDataFromSheet(worksheet, 0, columnCounter);

                    if (!string.IsNullOrEmpty(columnName))
                    {
                        columnNumber++;

                        Array.Resize(ref columns, columnNumber + 1);
                        columns[columnNumber] = new CMM.CMMExcel.Columns();
                        columns[columnNumber].ColumnIndex = columnCounter;
                        columns[columnNumber].ColumnHeader = columnName;
                    }



                }

                return columns;
            }
        }
        public class Tabs
        {
            public int TabIndex = 0;
            public string TabName = "";

            public static CMM.CMMExcel.Tabs[] List(string filename)
            {

                CMM.CMMExcel.Tabs[] workSheetList = null;


                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                GrapeCity.Documents.Excel.Workbook workBook = new GrapeCity.Documents.Excel.Workbook();
                workBook.Open(fileName: filename);

                workSheetList = new CMM.CMMExcel.Tabs[workBook.Worksheets.Count];
                for (int workSheetCounter = 0; workSheetCounter < workBook.Worksheets.Count; workSheetCounter++)
                {
                    //Use sheet name to get worksheet.
                    IWorksheet worksheet = workBook.Worksheets[workSheetCounter];

                    workSheetList[workSheetCounter] = new CMM.CMMExcel.Tabs();
                    workSheetList[workSheetCounter].TabIndex = workSheetCounter;
                    workSheetList[workSheetCounter].TabName = worksheet.Name;


                }


                return workSheetList;
            }

            public static DropDownData[] DropDownList(CMM.CMMExcel.Tabs[] workSheetList)
            {
                CMM.DropDownData[] dropDownList = new DropDownData[workSheetList.Length];

                for (int counter = 0; counter < workSheetList.Length; counter++)
                {
                    CMM.CMMExcel.Tabs excelTab = workSheetList[counter];
                    dropDownList[counter] = new DropDownData();
                    dropDownList[counter].DropDownValue = excelTab.TabIndex.ToString();
                    dropDownList[counter].DropDownDescription = excelTab.TabName;

                }

                return dropDownList;
            }

        }
    }


  
}

  