using System;
using System.Data;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class Disposition
    {

        #region

        public string DispositionCode = "";
        public string Description = "";
        public int ShowOrder = 0;
        public int CodeType = 0;
        public int StatusType = 0;
        public Boolean CompleteRecord = false;
        public bool CompleteRecordPaid = false;
        public Boolean DashBoardCode = false;
        public Boolean PortalCheck = false;
        public int DupeCheck_Priority = 0;

        //non db
        public int NumRecords = 0;

        #endregion

        #region

        public Disposition()
        {

        }
        public Disposition(string code)
        {
            LoadRecord(code);
        }
        #endregion

        #region
        private void LoadRecord(DataRow row)
        {
            //------------------------------------------------------------------------------------------------------------
            //This is a one stop function that pulls in a data row full of field information and returns 
            //the data
            //------------------------------------------------------------------------------------------------------------

            try
            {
                this.DispositionCode = DatabaseConnect.DataRowField(row, "DispositionCode");
                this.Description = DatabaseConnect.DataRowField(row, "Description");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.CodeType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CodeType"));
                this.StatusType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StatusType"));
                this.CompleteRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CompleteRecord"));
                this.CompleteRecordPaid = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CompleteRecordPaid"));
                this.DashBoardCode = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DashBoardCode"));
                this.PortalCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PortalCheck"));
                this.DupeCheck_Priority = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DupeCheck_Priority"));
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("Disposition.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        private void LoadRecord(string dispCode)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "DispositionCode_Process";
                data.AddParam("@Type", "dispositioncode-information");
                data.AddParam("@DispCode", dispCode);
                dt = data.GetData(true, "Disp.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("DispositionCode.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("DISP", dispCode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
        }

        public static DropDownData[] DropDownList(Disposition[] dispList = null, string headerText = "")
        {
            if (dispList == null)
            {
                dispList = Disposition.List();
            }
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[dispList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[dispList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < dispList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = dispList[counter].DispositionCode.ToString();
                dropDownList[recordCounter].DropDownDescription = dispList[counter].Description;
                recordCounter++;
            }

            return dropDownList;

        }


        public static Disposition[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Disposition[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "DispositionCode_Process";
                data.AddParam("@Type", "dispositioncode-list-web");
                dt = data.GetData(true, "Disposition.List");
                list = new Disposition[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Disposition();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }

        public static Disposition[] UserStatusList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Disposition[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "DispositionCode_Process";
                data.AddParam("@Type", "dispositioncode-list-user-status");
                dt = data.GetData(true, "Disposition.UserStatusList");
                list = new Disposition[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Disposition();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }

        public static string BuildFinalStatus(string finalStatus, string finalStatusDescription)
        {
            string finalResult = "";

            if (string.IsNullOrEmpty(finalStatus))
            {
                finalResult = "N/A";
                return finalResult;
            }

            if (string.IsNullOrEmpty(finalStatusDescription))
            {
                return finalStatus;
            }

            //otherwise piece it together

            finalResult = finalStatus + " - " + finalStatusDescription;
            return finalResult;

        }
        #endregion

        public class Report
        {
            public int NumRecords = 0;
            public string DispositionCode = "";

            public Project ProjectInformation = null;
            public SurveyPanel SurveyPanelInformation = null;
            public SalesOrder SalesOrderInformation = null;
            public SurveyPanel.Bids SurveyPanelBid = null;
            public int NumCompletes = 0;
            public int NumStarts = 0;

            public Report() { }


            private void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                    this.DispositionCode = DatabaseConnect.DataRowField(row, "FinalStatus");
                    this.NumStarts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStarts"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Disposition.Report.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static Disposition.Report[] List(int year)
            {
                string localFunction = " Disposition.Report.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Disposition.Report[] list = null;
                int counter = 0;
                try
                {

                    data.StoredProcedure = "DispositionCode_Process";
                    data.AddParam("@Type", "disposition-code-project-report");
                    data.AddParam("@Year", year);
                    dt = data.GetData(true, localFunction);
                    list = new Disposition.Report[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Disposition.Report();
                        list[counter].LoadRecord(row);

                        list[counter].ProjectInformation = new Project();
                        list[counter].ProjectInformation.LoadRecord(row);

                        list[counter].SurveyPanelInformation = new SurveyPanel();
                        list[counter].SurveyPanelInformation.LoadRecord(row);

                        list[counter].SalesOrderInformation = new SalesOrder();
                        list[counter].SalesOrderInformation.LoadRecord(row, localFunction);

                        list[counter].SurveyPanelBid = new SurveyPanel.Bids();
                        list[counter].SurveyPanelBid.LoadDataBidOnly(row);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;

            }

            public static int GetProjectStarts(Disposition.Report[] reportList, int projectID)
            {
                int totalProjectStarts = 0;

                Disposition.Report[] filteredProjectList = Array.FindAll(reportList, x => x.ProjectInformation.ProjectID== projectID);

                int currentSurveyPanelID = -1;

                for (int counter=  0; counter < filteredProjectList.Length; counter++)
                {
                    Disposition.Report record = filteredProjectList[counter];

                    if (currentSurveyPanelID != record.SurveyPanelInformation.SurveyPanelID)
                    {
                        currentSurveyPanelID = record.SurveyPanelInformation.SurveyPanelID;
                        totalProjectStarts += record.NumStarts;
                    }


                }


                return totalProjectStarts;
            }

            public static int GetGrandTotalStarts(Disposition.Report[] reportList)
            {
                int grandTotalStarts = 0;

                int currentProjectID = 0;

                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    Disposition.Report record = reportList[counter];

                    if (currentProjectID != record.ProjectInformation.ProjectID)
                    {
                        currentProjectID = record.ProjectInformation.ProjectID;
                        int projectStarts = GetProjectStarts(reportList, currentProjectID);
                        grandTotalStarts += projectStarts;

                    }

                }
                return grandTotalStarts;
            }
            public static void CreateExcel(int year)
            {
                Disposition.Report[] reportList = List(year);
                CMM.ProjectType[] projectTypeList = ProjectType.List();

                CMM.CMMExcel cmmExcelFile = new CMMExcel();


                //7.13.25 - Get grand total starts
                int grandTotalStarts = GetGrandTotalStarts(reportList);

                try
                {
                    int rowIndex = 0;
                    int columnIndex = 0;
                    int personnelID = Functions.IntranetUserID();
                    Personnel personnel = new Personnel(personnelID);

                    string fullPath = "Disposition_Code_Report_" + Functions.DateTimeStamp() + ".xlsx";

                    cmmExcelFile = new CMMExcel(fullPath, "Report");



                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = -1; //start at -1 so we can increment to zero

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Sales Order", "", 300);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Project", "", 300);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Project Type", "", 150);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Survey Panel", "", 160);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "year", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "# Records", "number", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Disp Code", "string", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "CPI Rate", "money", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Total\nProject\nCompletes", "number", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Survey\nPanel\nStarts", "number", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Total\nProject\nStarts", "number", 75);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Grand\nTotal\nStarts", "number", 75);


                    //loop and get each station in the list
                    int currentProjectID = -1;
                    int projectStarts = 0;

                    for (int counter = 0; counter < reportList.Length; counter++)
                    {
                        CMM.Disposition.Report record = reportList[counter];
                        CMM.ProjectType projectType = CMM.ProjectType.Find(projectTypeList, record.SalesOrderInformation.ProjectTypeID);
                        
                        if (currentProjectID != record.ProjectInformation.ProjectID)
                        {
                            currentProjectID = record.ProjectInformation.ProjectID;
                            projectStarts = GetProjectStarts(reportList, currentProjectID);
                        }

                        rowIndex++;
                        columnIndex = -1; //start at -1 so we can increment to zero

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SalesOrderInformation.SalesOrderName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ProjectInformation.ProjectName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectType.ProjectTypeName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SurveyPanelInformation.SurveyPanelName);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SalesOrderInformation.Year, "number");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.NumRecords, "number");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.DispositionCode);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SurveyPanelBid.CPIRate, "money");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ProjectInformation.TotalConversions, "number-comma");

                        //num of starts
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.NumStarts, "number-comma");

                        //num of project starts
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectStarts, "number-comma");

                        //num of grand total starts
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalStarts, "number-comma");

                    }
                    #endregion

                    columnIndex++;
                    rowIndex++;
                    cmmExcelFile.SetFilter(0, rowIndex, 0, columnIndex, 0,null);

                    cmmExcelFile.Save();

                    /* send email */
                    CMM.Email email = new Email(Email.INTRANET, 316);
                    email.To = personnel.Email;
                    email.AttachmentLocation = cmmExcelFile.SaveFileName;
                    email.Send();

                }

                catch
                {
                }
            }

        }
    } //class Disposition
}//namespcae CMM