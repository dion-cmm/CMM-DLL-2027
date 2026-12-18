using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using GrapeCity.Documents.DX.Direct3D11;

namespace CMM
{
    public class WeeklyResearchTracker
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 211;
        /*************************************************************************/

        public SalesOrder SalesOrderData = null;
        public bool ValidRecord = false;
        public WeeklyResearchTracker()
        {

        }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "WeeklyResearchTracker.LoadRecord(" + function + ")";

            try
            {
                CMM.SalesOrder salesOrder = new SalesOrder();
                salesOrder.LoadRecord(row, function);

                this.SalesOrderData = salesOrder;
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public static WeeklyResearchTracker[] List()
        {
            string localFunction = "WeeklyResearchTracker.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            WeeklyResearchTracker[] list = null;

            try
            {
                data.StoredProcedure = "WeeklyResearchTracker_Process";
                data.AddParam("@Type", "weekly-research-tracker-report-list");
                dt = data.GetData(true, localFunction);
                list = new WeeklyResearchTracker[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new WeeklyResearchTracker();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

        public static void GenerateReport(bool demoTest = false)
        {
            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(WeeklyResearchTracker.CriticalMassMediaApplicationID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }
            #endregion


            WeeklyResearchTracker[] reportList = WeeklyResearchTracker.List();
            string todaysDate = Functions.Today();

            for (int counter = 0; counter < reportList.Length; counter++)
            {

                WeeklyResearchTracker record = reportList[counter];
                record.ValidRecord = true;

                string presentationDate = record.SalesOrderData.PresentationDate;

                if (!string.IsNullOrEmpty(presentationDate))
                {
                    int dateDiff = Functions.cmm_dateDiff(presentationDate, todaysDate);

                    if (dateDiff < 0)
                    {
                        record.ValidRecord = false;
                    }

                }


                switch (record.SalesOrderData.ProjectTypeID)
                {
                    case Globals.OMT:
                    case Globals.CONSOLIDATED_OMT:
                    case Globals.CALLOUT:
                    case Globals.CONSOLIDATED_CALLOUT:
                        record.ValidRecord = false;

                        break;
                }

            }
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //244 email verbiage
            //193 subscribption
            string fullFilePath = Excel.GenerateExcelFile(reportList);

            //build the email
            CMM.Email email = new Email(Email.CONNECT, 244);
            if (!demoTest)
            {
                email.EmailRequestID = 193;
            }
            else
            {
                email.To = Globals.MASTER_EMAIL;
            }
            email.Subject = Functions.cmm_replace(email.Subject, "[DATE]", Functions.cmm_date(todaysDate));
            email.AttachmentLocation = fullFilePath;
            email.CriticalMassMediaAppID = WeeklyResearchTracker.CriticalMassMediaApplicationID;
            email.Send();

            //finish the application
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed: Processed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion


        }
        public class Excel
        {
            public static string GenerateExcelFile(WeeklyResearchTracker[] reportList)
            {
                string fullFilePath = "";

                try
                {


                    int rowIndex = 0;
                    int columnIndex = 0;

                    //get the download type
                    CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(WeeklyResearchTracker.CriticalMassMediaApplicationID);

                    //get the initial path
                    fullFilePath = Globals.TemporaryProcessingPath();

                    //make sure the path is available
                    fullFilePath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(fullFilePath);

                    fullFilePath += "Weekly_Research_Tracker_" + Functions.DateTimeStamp() + ".xlsx";

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.FreezeHeader();

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Date Added");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Sales Order\nID", "", 80);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Sales Order", "", 450);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Locally\nFunded", "", 80);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Actual In\nField Date", "date", 80);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Actual Out\nField Data", "date", 80);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Presentation\nDate", "date", 80);
                    #endregion

                    //count how many options/breakouts we want to show we need               
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.WeeklyResearchTracker record = reportList[reportCounter];
                        CMM.SalesOrder salesOrder = record.SalesOrderData;

                        if (salesOrder.SalesOrderID == 33409)
                        {
                            Console.WriteLine("here");
                        }
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(salesOrder.DateAdded), "date");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderID, "number");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);

                        //Sales Order
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 250);

                        //locally funded
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(salesOrder.LocallyFunded), "date");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);


                        //infield date
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(salesOrder.InFieldDate), "date");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);

                        //out of field date
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(salesOrder.OutOfFieldDate), "date");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);

                        //presentation date
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(salesOrder.PresentationDate), "date");
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);

                    }

                    //save the file
                    cmmExcelFile.Save();


                }

                catch
                {

                }

                return fullFilePath;

            }
            /*************************************************************************/

        }


    }
}
