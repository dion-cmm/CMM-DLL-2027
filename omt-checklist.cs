using System;

using System.Runtime.Serialization;
using System.Data;
using Newtonsoft.Json;
using System.IO;

namespace CMM
{
    
    public class OMTChecklist
    {
       
        public int SalesOrderID = 0;
        public string SalesOrderName = "";

        public int ProjectID = 0;
        public string ProjectName = "";

        public int StationID = 0;
        public string StationName = "";

        public int MarketID = 0;
        public string MarketName = "";

        public int FormatID = 0;
        public string FormatName = "";
               
        public string BudgetedMonth = "";
        public string ShowOnChecklist = "";
        //dion_delete public string PreTestAnalysisSentYesNo = "";
        //dion_delete public string OMTWorksheetSentYesNo = "";
        public string ScreenExistsYesNo = "";
       //dion_dleete public string PerceptualPortionYesNo = "";
       //dion_delete public string PerceptualPortionApprovedDate = "";
        public string HookEnteredDate = "";
        public int NumHooks = 0;
        public string InFieldDate = "";
        public string OutOfFieldDate = "";
        public string MusicSortDate = "";
        public string MusicSortedBy = "";
        public string OnAirDate = "";
        public string Days30OnAir = "";
        public string PostTestAnalysisSentDate = "";
        public string MusicReportSentDate = "";
        public string PresentationDate = "";
        public string SortUploadDate = "";
        //dion_delete public string PowerSecondaryRatio = "";

        public OMTChecklist() { }

        public static string GetFullFileName(CMM.CriticalMassMediaApp cmmApp, string fileName)
        {

            string fullPath = "";
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + "0" + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = fileName + "_" + Functions.DateTimeStamp() + ".xlsx";

                fullPath = folderPath + excelFileName;

            }
            catch
            {
            }

            return fullPath;
        }
        public static FileDownloadLog ExcelFilePost(int userID)
        {
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
            SalesOrder[] omtCheckList = SalesOrder.OMTCheckList();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.Reports.CriticalMassMediaAppID);
            string fullFileName = GetFullFileName(cmmApp, "OMT_Post_CheckList");

            CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

            string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
            fileDownloadLog = CMM.FileDownloadLog.Add(0);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);

            int rowIndex = 0;
            int columnIndex = -1;

            //header
            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Project", "Project", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Budget Month", "month", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "In Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Out Of Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nBy", "text", 750);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Changes On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days PostTest\nSent Date", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Presentation\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Sort Upload\nDate", "date", 150);

          //  columnIndex++;
            //cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Powers to Secondaries\nRatio", "date", 150);

            for (int counter = 0; counter < omtCheckList.Length; counter++)
            {
                CMM.SalesOrder salesOrder = omtCheckList[counter];
                int projectID = salesOrder.GetProjectID();
                CMM.Project project = new CMM.Project(projectID);

                CMM.Station cmmStation = new Station(salesOrder.StationID);

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, project.ProjectName);


                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                columnIndex++;
                string budgetedMonth = CMM.Functions.GetMonthName(salesOrder.BudgetedMonth, true);
                cmmExcel.WriteCellData(rowIndex, columnIndex, budgetedMonth, "station");

                columnIndex++;
                string inFieldDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.InFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, inFieldDate, "date");

                columnIndex++;
                string outOfField = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OutOfFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, outOfField, "date");

                columnIndex++;
                string musicSortDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicSortDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortDate, "date");

                columnIndex++;
                string musicSortBy = salesOrder.MusicSortedBy;
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortBy, "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                columnIndex++;
                string changesOnAirDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OnAirDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, changesOnAirDate, "date");

                columnIndex++;
                string daysOnAir30 = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.Days30OnAir), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, daysOnAir30, "date");

                columnIndex++;
                string postTestSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PostTestAnalysisSentDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, postTestSentDate, "date");

                columnIndex++;
                string presentationDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PresentationDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, presentationDate, "date");

                columnIndex++;
                string sortUploadDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OMTSortUploadDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, sortUploadDate, "date");

               // columnIndex++;
                //string powersToSecondary = salesOrder.PowerSecondaryRatio;
//                cmmExcel.WriteCellData(rowIndex, columnIndex, powersToSecondary, "date");

            }

            //save the excel and return it
            cmmExcel.Save();

            FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileInfo.Name);


            return fileDownloadLog;
        }
        public static FileDownloadLog ExcelFileMain(int userID)
        {
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
            SalesOrder[] omtCheckList = SalesOrder.OMTCheckList();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.Reports.CriticalMassMediaAppID);
            string fullFileName = GetFullFileName(cmmApp, "OMT_Main_CheckList");

            CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

            string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
            fileDownloadLog = CMM.FileDownloadLog.Add(0);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);

            int rowIndex = 0;
            int columnIndex = -1;

            //header
            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Project", "Project", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "Format", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Budget Month", "month", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Show On\nChecklist", "bool", 100);

          //  columnIndex++;
            //cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Pre-Test\nAnalysis Sent", "bool", 125);

            //columnIndex++;
            //cmmExcel.WriteCellHeader(rowIndex, columnIndex, "OMT Worksheet\nSent", "bool", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Screen\nExists", "bool", 125);

           // columnIndex++;
           // cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Perceptual\nPortion", "bool", 125);

           // columnIndex++;
            //dion_delete cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Perceptual\nPortion\nApproved Date", "date", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Hooks Submitted\nDate", "date", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Hooks\nSubmitted", "number", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "In Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Out Of Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nBy", "text", 750);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Report\nSent Date", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Changes On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days PostTest\nSent Date", "date", 150);

            for (int counter = 0; counter < omtCheckList.Length; counter++)
            {
                CMM.SalesOrder salesOrder = omtCheckList[counter];
                int projectID = salesOrder.GetProjectID();
                CMM.Project project = new CMM.Project(projectID);

                CMM.Station cmmStation = new Station(salesOrder.StationID);
                CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, project.ProjectName);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                columnIndex++;
                string budgetedMonth = CMM.Functions.GetMonthName(salesOrder.BudgetedMonth, true);
                cmmExcel.WriteCellData(rowIndex, columnIndex, budgetedMonth, "station");

                columnIndex++;
                string showOnChecklist = Functions.CBoolToText(salesOrder.ShowOnOMTChecklist);
                cmmExcel.WriteCellData(rowIndex, columnIndex, showOnChecklist, "bool");

            //    columnIndex++;
              //  string preTestAnalysisSent = Functions.CBoolToText(salesOrder.PreTestAnalysisSentYesNo);
                //cmmExcel.WriteCellData(rowIndex, columnIndex, preTestAnalysisSent, "bool");

               //dion_delete columnIndex++;
               // string omtWorksheetSent = Functions.CBoolToText(salesOrder.OMTWorksheetSentYesNo);
               //cmmExcel.WriteCellData(rowIndex, columnIndex, omtWorksheetSent, "bool");

                columnIndex++;
                string screenExists = Functions.CBoolToText(salesOrder.ScreenExistsYesNo);
                cmmExcel.WriteCellData(rowIndex, columnIndex, screenExists, "bool");

               // columnIndex++;
               // string perceptualPortion = Functions.CBoolToText(salesOrder.PerceptualPortionYesNo);
                //cmmExcel.WriteCellData(rowIndex, columnIndex, perceptualPortion, "bool");

            //    columnIndex++;
              //  string perceptualPortionApprovedDate = Functions.cmm_date(salesOrder.PerceptualPortionApprovedDate);
                //dion_delete cmmExcel.WriteCellData(rowIndex, columnIndex, perceptualPortionApprovedDate, "date");

                columnIndex++;
                string hooksSubmittedDate = Functions.cmm_date(project.HookEnteredDate);
                cmmExcel.WriteCellData(rowIndex, columnIndex, hooksSubmittedDate, "date");

                columnIndex++;
                int numHooks = project.NumSongs;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numHooks, "number");

                columnIndex++;
                string inFieldDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.InFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, inFieldDate, "date");

                columnIndex++;
                string outOfField = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OutOfFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, outOfField, "date");

                columnIndex++;
                string musicSortDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicSortDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortDate, "date");

                columnIndex++;
                string musicSortBy = salesOrder.MusicSortedBy;
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortBy, "text");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                columnIndex++;
                string musicReportSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicReportSentDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicReportSentDate, "date");


                columnIndex++;
                string changesOnAirDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OnAirDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, changesOnAirDate, "date");

                columnIndex++;
                string daysOnAir30 = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.Days30OnAir), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, daysOnAir30, "date");

                columnIndex++;
                string postTestSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PostTestAnalysisSentDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, postTestSentDate, "date");


            }

            //save the excel and return it
            cmmExcel.Save();

            FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileInfo.Name);


            return fileDownloadLog;
        }
        public static FileDownloadLog ExcelFilePre(int userID)
        {
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
            SalesOrder[] omtCheckList = SalesOrder.OMTCheckList();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.Reports.CriticalMassMediaAppID);
            string fullFileName = GetFullFileName(cmmApp, "OMT_Pre_CheckList");

            CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

            string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
            fileDownloadLog = CMM.FileDownloadLog.Add(0);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);

            int rowIndex = 0;
            int columnIndex = -1;

            //header
            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Project", "Project", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station", "Station", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Format", "Format", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Budget Month", "month", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Show On\nChecklist", "bool", 100);

          //dion_delete  columnIndex++;
           // cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Pre-Test\nAnalysis Sent", "bool", 125);

          //dion_delete  columnIndex++;
          //  cmmExcel.WriteCellHeader(rowIndex, columnIndex, "OMT Worksheet\nSent", "bool", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Screen\nExists", "bool", 125);

         //   columnIndex++;
            //cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Perceptual\nPortion", "bool", 125);

          //  columnIndex++;
            //dion_delete cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Perceptual\nPortion\nApproved Date", "date", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Hooks Submitted\nDate", "date", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "# Hooks\nSubmitted", "number", 125);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "In Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Out Of Field\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Sort\nBy", "text", 750);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Music Report\nSent Date", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Changes On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days On Air\nDate", "date", 150);

            columnIndex++;
            cmmExcel.WriteCellHeader(rowIndex, columnIndex, "30 Days PostTest\nSent Date", "date", 150);

            for (int counter = 0; counter < omtCheckList.Length; counter++)
            {
                CMM.SalesOrder salesOrder = omtCheckList[counter];
                int projectID = salesOrder.GetProjectID();
                CMM.Project project = new CMM.Project(projectID);

                CMM.Station cmmStation = new Station(salesOrder.StationID);
                CMM.Format cmmFormat = new CMM.Format(cmmStation.FormatID);

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderName);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                columnIndex++;
                string budgetedMonth = CMM.Functions.GetMonthName(salesOrder.BudgetedMonth, true);
                cmmExcel.WriteCellData(rowIndex, columnIndex, budgetedMonth, "station");

                columnIndex++;
                string showOnChecklist = Functions.CBoolToText(salesOrder.ShowOnOMTChecklist);
                cmmExcel.WriteCellData(rowIndex, columnIndex, showOnChecklist, "bool");

              //  columnIndex++;
                //string preTestAnalysisSent = Functions.CBoolToText(salesOrder.PreTestAnalysisSentYesNo);
               // cmmExcel.WriteCellData(rowIndex, columnIndex, preTestAnalysisSent, "bool");

               // columnIndex++;
               // string omtWorksheetSent = Functions.CBoolToText(salesOrder.OMTWorksheetSentYesNo);
               // cmmExcel.WriteCellData(rowIndex, columnIndex, omtWorksheetSent, "bool");

                columnIndex++;
                string screenExists = Functions.CBoolToText(salesOrder.ScreenExistsYesNo);
                cmmExcel.WriteCellData(rowIndex, columnIndex, screenExists, "bool");

                //columnIndex++;
                //string perceptualPortion = Functions.CBoolToText(salesOrder.PerceptualPortionYesNo);
                //dion_delete cmmExcel.WriteCellData(rowIndex, columnIndex, perceptualPortion, "bool");

               //dion_delete columnIndex++;
               // string perceptualPortionApprovedDate = Functions.cmm_date(salesOrder.PerceptualPortionApprovedDate);
               // cmmExcel.WriteCellData(rowIndex, columnIndex, perceptualPortionApprovedDate, "date");

                columnIndex++;
                string hooksSubmittedDate = Functions.cmm_date(project.HookEnteredDate);
                cmmExcel.WriteCellData(rowIndex, columnIndex, hooksSubmittedDate, "date");

                columnIndex++;
                int numHooks = project.NumSongs;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numHooks, "number");

                columnIndex++;
                string inFieldDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.InFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, inFieldDate, "date");

                columnIndex++;
                string outOfField = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OutOfFieldDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, outOfField, "date");

                columnIndex++;
                string musicSortDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicSortDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortDate, "date");

                columnIndex++;
                string musicSortBy = salesOrder.MusicSortedBy;
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicSortBy, "text");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                columnIndex++;
                string musicReportSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicReportSentDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, musicReportSentDate, "date");


                columnIndex++;
                string changesOnAirDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OnAirDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, changesOnAirDate, "date");

                columnIndex++;
                string daysOnAir30 = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.Days30OnAir), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, daysOnAir30, "date");

                columnIndex++;
                string postTestSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PostTestAnalysisSentDate), "N/A");
                cmmExcel.WriteCellData(rowIndex, columnIndex, postTestSentDate, "date");


            }

            //save the excel and return it
            cmmExcel.Save();

            FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileInfo.Name);


            return fileDownloadLog;
        }
        public static string JSON()
        {

            SalesOrder[] omtCheckList = SalesOrder.OMTCheckList();
            OMTChecklist[] theList = new OMTChecklist[omtCheckList.Length];
          

            for (int counter = 0; counter < omtCheckList.Length; counter++)
            {
                SalesOrder salesOrder = omtCheckList[counter];

                theList[counter] = new OMTChecklist();
                theList[counter].SalesOrderID = salesOrder.SalesOrderID;
                theList[counter].SalesOrderName = salesOrder.SalesOrderName;

                CMM.Station station = new CMM.Station(salesOrder.StationID);
                theList[counter].StationID = station.StationID;
                theList[counter].StationName = station.StationName;

                CMM.Market market = new CMM.Market(station.MarketID);
                theList[counter].MarketID = market.MarketID;
                theList[counter].MarketName = market.MarketName;

                CMM.Format format = new CMM.Format(station.FormatID);
                theList[counter].FormatID = format.FormatID;
                theList[counter].FormatName = format.FormatName;

                int projectID = salesOrder.GetProjectID();
                CMM.Project project = new CMM.Project(projectID);
                theList[counter].ProjectID = project.ProjectID;
                theList[counter].ProjectName = project.ProjectNameFull;

                int numHooks = 0;
                if (projectID > 0)
                {
               //     numHooks = project.GetNumHooks();
                }
                theList[counter].NumHooks = numHooks;


                theList[counter].BudgetedMonth = CMM.Functions.GetMonthName(salesOrder.BudgetedMonth, true);
                theList[counter].ShowOnChecklist = CMM.Functions.CBoolToText(salesOrder.ShowOnOMTChecklist);
                //dion_delete theList[counter].PreTestAnalysisSentYesNo = CMM.Functions.CBoolToText(salesOrder.PreTestAnalysisSentYesNo);
               //dion_delete theList[counter].OMTWorksheetSentYesNo = CMM.Functions.CBoolToText(salesOrder.OMTWorksheetSentYesNo);
                theList[counter].ScreenExistsYesNo = CMM.Functions.CBoolToText(salesOrder.ScreenExistsYesNo);
               //dion_delete theList[counter].PerceptualPortionYesNo = CMM.Functions.CBoolToText(salesOrder.PerceptualPortionYesNo);
//dion_delete                theList[counter].PerceptualPortionApprovedDate = CMM.Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PerceptualPortionApprovedDate), "N/A");
                theList[counter].InFieldDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.InFieldDate), "N/A");
                theList[counter].OutOfFieldDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OutOfFieldDate), "N/A");
                theList[counter].MusicSortDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicSortDate), "N/A");
                theList[counter].MusicSortedBy = Functions.cmm_defaultValue(salesOrder.MusicSortedBy, "N/A");
                theList[counter].OnAirDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OnAirDate), "N/A");
                theList[counter].Days30OnAir = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.Days30OnAir), "N/A");
                theList[counter].PostTestAnalysisSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PostTestAnalysisSentDate), "N/A");
                theList[counter].MusicReportSentDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.MusicReportSentDate), "N/A");
                theList[counter].PresentationDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.PresentationDate), "N/A");
                theList[counter].SortUploadDate = Functions.cmm_defaultValue(Functions.cmm_date(salesOrder.OMTSortUploadDate), "N/A");
                //dion_delete theList[counter].PowerSecondaryRatio = salesOrder.PowerSecondaryRatio;
                


            }//

            string jss = JsonConvert.SerializeObject(theList);

           return jss;

        }

        public class Fields
        {
            public int OMTCheckListFieldID = 0;
            public int FieldID = 0;
            public int ShowOrder = 0;

            public Fields()
            { }
            public void LoadRecord(DataRow row, string function)
            {

                try
                {
                    this.OMTCheckListFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTCheckListFieldID", function));
                    this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));                   
                }
                catch (Exception ex)
                {
                    Log log = new Log("OMTChecklist.Fields.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Function", function);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static Fields[] List()
            {
                string localFunction = "OMTChecklist.Fields.List[]";

                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Fields[] list = null;

                
                data.StoredProcedure = "OMT_Checklist_Process";
                data.AddParam("@Type", "omt-checklist-default-field-list");
                dt = data.GetData(true, localFunction);
                list = new Fields[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Fields();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }

                return list;
            }
        }
        public class UserFields
        {
            public int OMTCheckListUserID = 0;
            public int OMTCheckListFieldID = 0;
            public int PersonnelID = 0;
            public int ShowOrder = 0;

            public UserFields()
            { }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "OMTChecklist.UserFields.LoadRecord()";

                try
                {
                    this.OMTCheckListUserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTCheckListUserID", function));
                    this.OMTCheckListFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTCheckListFieldID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Function", function);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static UserFields[] List(int personnelID)
            {
                string localFunction = "OMTChecklist.UserFields.List[]";
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                UserFields[] list = null;

                
                data.StoredProcedure = "OMT_Checklist_Process";
                data.AddParam("@Type", "omt-checklist-user-field-list-by-projecttype");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new UserFields[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new UserFields();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }

                return list;
            }
            
        }

    }

}
