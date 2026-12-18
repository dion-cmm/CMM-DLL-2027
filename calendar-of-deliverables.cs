using System;
using System.Linq;
using System.Data;

namespace CMM
{
    public class CalendarOfDeliverables
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 61;
        /*************************************************************************/

        /*************************************************************************/
        #region
         public string MarketName = "";
         public string StationName = "";
        public string Format = "";
         public string ProjectType = "";
        public int ProjectTypeID = 0;
        public string Year = "";
        public string Quarter = "";
        public string ActualInFieldDate = "";
        public string ActualOutofFieldDate = "";
        public string BloggingStartDate = "";
        public string BloggingEndDate = "";
        public string OMTDateReportDelivered = "";
        public string FocusBlogReviewDate = "";
         public string EstimatedOnlineDate = "";
         public string EstimatedOfflineDate = "";
         public string PresentationDate = "";
         public string CalendarOfDeliverableProjectType = "";
        public bool LocallyFunded = false;
        public int SalesOrderRevenue = 0;
         public string SalesOrderName = "";
         public string SalesOrderYear = "";
        public int SalesOrderID = 0;
        public int BudgetedMonth = 0;
        public string OnAirDate = "";
         public string MusicSortDate = "";
         public string MusicReportSentDate = "";
         public string PostTestAnalysis = "";
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public CalendarOfDeliverables() { }
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SalesOrderYear = DatabaseConnect.DataRowField(row, "SalesOrderYear");
                this.ActualInFieldDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "InFieldDate"));
                this.ActualOutofFieldDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "OutOfFieldDate"));
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName");
                this.ProjectTypeID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID"));
                this.Format = DatabaseConnect.DataRowField(row, "Format");
                this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                this.SalesOrderRevenue = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ContractAmount"));
                this.SalesOrderID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.Quarter = DatabaseConnect.DataRowField(row, "SalesOrderQuarter");
                this.OMTDateReportDelivered = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "MusicReportSentDate"));
                this.FocusBlogReviewDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "PresentationDate"));
                this.EstimatedOnlineDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "EstimatedOnlineDate"));
                this.EstimatedOfflineDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "EstimatedOfflineDate"));
                this.PresentationDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "PresentationDate"));
                this.CalendarOfDeliverableProjectType = DatabaseConnect.DataRowField(row, "CalendarOfDeliverableProjectType");
                this.LocallyFunded = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LocallyFunded"));
                this.BudgetedMonth = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BudgetedMonth"));
                this.OnAirDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "OnAirDate"));
                this.MusicSortDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "MusicSortDate"));
                this.MusicReportSentDate = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "MusicReportSentDate"));
                this.PostTestAnalysis = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "Days30OnAir"));
            }


            catch (Exception ex)
            {
                Log log = new Log("CalendarOfDeliverables.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string UpdateStatus()
        {
            string[] salesOrderList = Functions.Split(Functions.FormData("SalesOrderID"));

            for (int counter = 0; counter < salesOrderList.Length; counter++)
            {
                int salesOrderID = Functions.cmm_cint(salesOrderList[counter]);
                if (salesOrderID > 0)
                {
                    SalesOrder.Update(salesOrderID, "ShowOnDeliverablesReport", 0);
                }
            }
            return "";
        }
        public static CalendarOfDeliverables[] GetData(int year = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalendarOfDeliverables[] theList = null;
            int counter = 0;
            try
            {
                
                data.StoredProcedure = "CalendarOfDeliverables_Process";
                if (year > 0)
                {
                    data.AddParam("@Type", "calendar-of-deliverables-by-project-type-by-year");
                    data.AddParam("@Year", year);
                }
                else
                {
                    data.AddParam("@Type", "calendar-of-deliverables-by-project-type");
                }                
                dt = data.GetData(true, "CalendarOfDeliverables.GetData");
                theList = new CalendarOfDeliverables[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CalendarOfDeliverables();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("CalendarOfDeliverables.LoadData", Functions.WebsiteRootLocation());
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
        public static string[] GetProjectTypes(CalendarOfDeliverables[] reportList)
        {
            string[] projectTypeList = null;
            string[] theList = new string[reportList.Length + 1];
            int recordCounter = 0;

            theList[recordCounter] = "All";
            

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                CalendarOfDeliverables report = reportList[counter];

              
                    recordCounter++;
                    theList[recordCounter] = report.CalendarOfDeliverableProjectType;
               
            }

            var result = theList.Distinct();

            int numProjectTypes = 0;
            int projectCounter = 0;

            foreach (string value in result)
            {
                numProjectTypes++;
            }

            projectTypeList = new string[numProjectTypes];
            foreach (string value in result)
            {
                projectTypeList[projectCounter] = value;

                projectCounter++;
            }

            return projectTypeList;


        }
        public static string GenerateReport(int userID = 0, int year = 0)
        {
            return CalendarOfDeliverables.Excel.GenerateReport(userID, year);
        }
        /*************************************************************************/

        /*************************************************************************/
        public class Excel
        {
            public static string GenerateReport(int userID, int year = 0)
            {
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CalendarOfDeliverables.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return "";
                }

                CMM.CalendarOfDeliverables[] reportList = CMM.CalendarOfDeliverables.GetData(year);

                string fileName = "Calendar Of Deliverables.xlsx";
                string fullPath = Globals.TemporaryProcessingPath() + fileName;
                int worksheetCounter = -1;
                CMM.CMMExcel excelFile = new CMMExcel(fullPath, false);
                CMM.CalendarOfDeliverables.EVPPList[] evppList = null;

                try
                {
                    //remove the file if already exists
                    CMM.Functions.FileRemove(fullPath);

                    string[] projectTypeList = GetProjectTypes(reportList);

                    //let's write out all the Project Types
                    for (int projectTypeCounter = 0; projectTypeCounter < projectTypeList.Length; projectTypeCounter++)
                    {
                        #region
                        string projectType = projectTypeList[projectTypeCounter];

                        if (!string.IsNullOrEmpty(projectType))
                        {
                            //creat new sheet
                            worksheetCounter++;
                            excelFile.NewWorkSheet(worksheetCounter, projectType);

                            //write out the header
                            WriteHeaderRow(excelFile);

                            /***********************************/
                            /*  now loop through all projects  */
                            /***********************************/
                            int rowIndex = 0;
                            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                            {
                                #region
                                CMM.CalendarOfDeliverables salesOrder = reportList[reportCounter];
                                if ((salesOrder.CalendarOfDeliverableProjectType == projectType) || (projectType == "All"))
                                {
                                    CMM.SalesOrder currentSalesOrder = new CMM.SalesOrder(salesOrder.SalesOrderID);
                                    CMM.Station station = new CMM.Station(currentSalesOrder.StationID);

                                    string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(currentSalesOrder.StationID, station.FormatID, station.MarketID, "EVPP");
                                    evppList = CalendarOfDeliverables.EVPPList.Add(evppList, stationEVPP);

                                    //write the row, and pass in the evppList array to populat it
                                    WriteRow(excelFile, salesOrder, ref rowIndex);
                                }
                                #endregion
                            }
                        }
                        
                        #endregion
                    }

                    //let's write out all the EVPP
                    for (int evppCounter = 0; evppCounter < evppList.Length; evppCounter++)
                    {
                        #region
                        string evppName = evppList[evppCounter].Name;

                        if (!string.IsNullOrEmpty(evppName))
                        {
                            //creat new sheet
                            worksheetCounter++;
                            evppName = Functions.cmm_right(Functions.CleanTabName(evppName), 25);
                            excelFile.NewWorkSheet(worksheetCounter, evppName);

                            //write out the header
                            WriteHeaderRow(excelFile);

                            /***********************************/
                            /*  now loop through all projects  and find */
                            /***********************************/
                            int rowIndex = 0;
                            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                            {
                                #region
                                CMM.CalendarOfDeliverables salesOrder = reportList[reportCounter];
                                CMM.SalesOrder currentSalesOrder = new CMM.SalesOrder(salesOrder.SalesOrderID);
                                CMM.Station station = new CMM.Station(currentSalesOrder.StationID);
                                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(currentSalesOrder.StationID, station.FormatID, station.MarketID, "EVPP");

                                if (evppName == stationEVPP)
                                {
                                    //write the row, and pass in the evppList array to populat it
                                    WriteRow(excelFile, salesOrder, ref rowIndex);
                                }
                                #endregion
                            }
                        }
                        
                        #endregion
                    }

                    excelFile.Save();


                    //Send Email
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
                    if (userID == 0)
                    {
                        email.EmailRequestID = 127; //calendar of deliverables
                    }
                    else
                    {
                        Personnel personnel = new CMM.Personnel(userID);
                        email.To = personnel.Email;
                    }
                    email.From = "jimcalder@criticalmassmedia.com";
                    email.AttachmentLocation = fullPath;
                    email.Subject = "Calendar of Deliverables: " + CMM.Functions.cmm_date(CMM.Functions.Today());
                    email.Message = "Here is this weeks Calendar of Deliverables";
                    email.CriticalMassMediaAppID = CalendarOfDeliverables.CriticalMassMediaAppID;
                    email.Send();
                    #endregion

                }
                catch (Exception ex)
                {
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Failed";
                    cmmProcessingApp.UpdateProcessingLog(true, true);


                    Log log = new Log("ExcelCalendarOfDeliverables", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    return CMM.JSON.jsonWrite(false, ex.Message);
                }

                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);


                return CMM.JSON.jsonWrite(true, fileName);
            }

            public static void WriteHeaderRow(CMM.CMMExcel excelFile)
            {
                //create header
                #region
                excelFile.WriteCellDataHeader(0, "Year", "Year");
                excelFile.WriteCellDataHeader(1, "Quarter", "Quarter");
                excelFile.WriteCellDataHeader(2, "EVPP", "Name");
                excelFile.WriteCellDataHeader(3, "Project Type", "ProjectType");
                excelFile.WriteCellDataHeader(4, "Market", "Market");
                excelFile.WriteCellDataHeader(5, "Station", "Station");
                excelFile.WriteCellDataHeader(6, "Format", "", 400);
                excelFile.WriteCellDataHeader(7, "Vendor", "Vendor");
                excelFile.WriteCellDataHeader(8, "Locally\nFunded", "", 150);
                excelFile.WriteCellDataHeader(9, "Budgeted\nMonth", "Month");
                excelFile.WriteCellDataHeader(10, "In Field\nor\nBlogging\nStart Date", "", 200);
                excelFile.WriteCellDataHeader(11, "Out of Field\nor\nBlogging\nEnd Date", "", 200);
                excelFile.WriteCellDataHeader(12, "Presentation\nOn/After", "", 200);
                excelFile.WriteCellDataHeader(13, "Music Report\nSent Date", "", 200);
                excelFile.WriteCellDataHeader(14, "Music Sorted\nDate", "", 200);
                excelFile.WriteCellDataHeader(15, "Change\nOn\nAir Date", "", 200);
                excelFile.WriteCellDataHeader(16, "30 Day\nPost Test\nAnalysis", "", 200);
                #endregion
            }

            public static void WriteRow(CMM.CMMExcel excelFile, CMM.CalendarOfDeliverables salesOrder, ref int rowIndex)
            {
                #region
                CMM.SalesOrder currentSalesOrder = new CMM.SalesOrder(salesOrder.SalesOrderID);
                CMM.Station station = new CMM.Station(currentSalesOrder.StationID);

                rowIndex++;
                int columnCounter = 0;

                //year
                excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_cint(salesOrder.SalesOrderYear), "year");

                //quarter
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.Quarter, "quarter");

                //evpp
                columnCounter++;
                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(currentSalesOrder.StationID, station.FormatID, station.MarketID, "EVPP");
                excelFile.WriteCellData(rowIndex, columnCounter, stationEVPP, "name");

                //project type
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.ProjectType, "ProjectType");

                //market
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.MarketName, "Market");

                //station
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.StationName, "Station");

                //fomrat
                columnCounter++;
                if (station.MarketID == 601)
                {
                    excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.SalesOrderName);
                }
                else
                {
                    excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.Format);
                }

                //vendor
                columnCounter++;
                Vendor vendor = new Vendor(currentSalesOrder.VendorID);
                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.PERCEPTUAL:
                        #region
                        excelFile.WriteCellData(rowIndex, columnCounter, vendor.VendorName, "Vendor");
                        break;
                    #endregion
                    default:
                        excelFile.WriteCellData(rowIndex, columnCounter, "CMM", "Station");
                        break;
                }

                //locally funded
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, Functions.CBoolToText(salesOrder.LocallyFunded), "YesNo");

                //Month
                columnCounter++;
                excelFile.WriteCellData(rowIndex, columnCounter, Functions.GetMonthName(salesOrder.BudgetedMonth), "Month");

                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.DEEP_DIVES:
                        #region

                        //infield
                        columnCounter++;
                        if (string.IsNullOrEmpty(CMM.Functions.cmm_date(currentSalesOrder.InFieldDate)))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(currentSalesOrder.InFieldDate), "date");
                        }

                        //out of field                            
                        columnCounter++;
                        if (string.IsNullOrEmpty(CMM.Functions.cmm_date(currentSalesOrder.OutOfFieldDate)))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(currentSalesOrder.OutOfFieldDate), "date");
                        }

                        //presentation
                        columnCounter++;
                        excelFile.WriteCellData(rowIndex, columnCounter, currentSalesOrder.EstimatedPresentationDate(true), "date");
                        break;
                    #endregion
                    case Globals.FOCUSBLOG:
                        #region

                        //infield
                        columnCounter++;
                        if (string.IsNullOrEmpty(CMM.Functions.cmm_date(currentSalesOrder.InFieldDate)))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(currentSalesOrder.InFieldDate), "date");
                        }

                        //out of field                            
                        columnCounter++;
                        if (string.IsNullOrEmpty(CMM.Functions.cmm_date(currentSalesOrder.OutOfFieldDate)))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(currentSalesOrder.OutOfFieldDate), "date");
                        }

                        //presentation
                        columnCounter++;
                        excelFile.WriteCellData(rowIndex, columnCounter, currentSalesOrder.EstimatedPresentationDate(true), "date");
                        break;
                    #endregion
                    case Globals.OMT:
                    case Globals.M_AND_M:
                        #region
                        //recruiting in field data        
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualInFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.ActualInFieldDate), "date");
                        }

                        //recruting out of field date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualOutofFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.ActualOutofFieldDate), "date");
                        }

                        //presentation
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.PresentationDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.PresentationDate), "date");
                        }

                        //Music report sent date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.MusicReportSentDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.MusicReportSentDate), "date");
                        }

                        //Music sorted date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.MusicSortDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.MusicSortDate), "date");
                        }

                        //Change on air date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.OnAirDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, CMM.Functions.cmm_date(salesOrder.OnAirDate), "date");
                        }

                        //30 day post test analysis
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.PostTestAnalysis))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.PostTestAnalysis, "date");
                        }
                        break;
                    #endregion
                 
                    case Globals.PERCEPTUAL:
                        #region
                        //recruiting in field data        
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualInFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.ActualInFieldDate, "date");
                        }

                        //recruting out of field date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualOutofFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.ActualOutofFieldDate, "date");
                        }


                        //presentation date
                        columnCounter++;
                        excelFile.WriteCellData(rowIndex, columnCounter, currentSalesOrder.EstimatedPresentationDate(true), "date");
                        break;
                    #endregion
                    default:
                        #region
                        //recruiting in field data        
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualInFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.ActualInFieldDate, "date");

                        }
                        //recruting out of field date
                        columnCounter++;
                        if (string.IsNullOrEmpty(salesOrder.ActualOutofFieldDate))
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, "TBD", "string");
                        }
                        else
                        {
                            excelFile.WriteCellData(rowIndex, columnCounter, salesOrder.ActualOutofFieldDate, "date");

                        }


                        //presentation date
                        columnCounter++;
                        excelFile.WriteCellData(rowIndex, columnCounter, currentSalesOrder.EstimatedPresentationDate(true), "date");
                        break;
                        #endregion
                }
                #endregion

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public class EVPPList
        {
            /*************************************************************************/
             public string Name = "";
            /*************************************************************************/

            /*************************************************************************/
            public EVPPList() { }
            /*************************************************************************/

            /*************************************************************************/
            public static EVPPList[] Add(EVPPList[] evppList, string name)
            {
                //if it's the first time we are adding name, create the array
                //and assign the name
                if (evppList == null)
                {
                    evppList = new EVPPList[1];
                    evppList[0] = new EVPPList();
                    evppList[0].Name = name;
                    return evppList;
                }

                //otherwise, let's loop through and see if we already have it
                for (int counter = 0; counter < evppList.Length; counter++)
                {
                    string checkName = evppList[counter].Name;

                    //if we found the name, then we already have it
                    //so nothing to do, so return list
                    if (checkName == name)
                    {
                        return evppList;
                    }                   
                }

                //if we get this far then we don't have them in the list
                //so we need to make the array bigger and add the record
                Array.Resize(ref evppList, evppList.Length + 1);
                evppList[evppList.Length - 1] = new EVPPList();
                evppList[evppList.Length - 1].Name = name;

                //let's return 
                return evppList;
            }
            /*************************************************************************/

        }
        /*************************************************************************/

    }
}
