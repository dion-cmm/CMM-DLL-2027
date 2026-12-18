using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.IO;

namespace CMM
{
    
    public class ConsolidatedReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 7;
        public const int MasterTableID = 90;
        /*************************************************************************/


        public int ReportID = 0;
         public string ReportName = "";
        public int ReportType = 0;
        public string AddedBy = "";
         public string DateAdded = null;

        public bool ShowRecord = false;

        //variables for processing
         public string StartDate = "";
         public string EndDate = "";
         public string ReportTypeName = "";
        public ConsolidatedReport.Results[] ResultList = null;
        public CMM.Station[] StationList = null;
        public int BreakoutID = 1;
        public int MinStations = 3;
         public string ProjectIDList = "";
        public int UserID = 0;
        public int PageID = 0;
        public bool ShowMediabaseSongID = false;
        public bool ShowRecordLabel = false;
        public bool ShowRecordLabelGroup = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;


        public ConsolidatedReport() { }
        public ConsolidatedReport(int reportID)
		{
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-information");
                data.AddParam("@ReportID", reportID);
                dt = data.GetData(true, "ConsolidatedReport()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row,"ConsolidatedReport()");
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Function","ConsolidatedReport()");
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
         public string ConsolidateReportType()
        {
            switch (this.ReportType)
            {
                case 1: //callout
                    return "Callout";
                case 2:
                    return "OMT";
            }
            return "N/A";
        }
        public static DropDownData[] ConsolidatedReportTypeDropDown()
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[2];

            dropDownList[0] = new CMM.DropDownData();
            dropDownList[0].DropDownValue = "1";
            dropDownList[0].DropDownDescription = "Callout";

            dropDownList[1] = new CMM.DropDownData();
            dropDownList[1].DropDownValue = "2";
            dropDownList[1].DropDownDescription = "OMT";

            return dropDownList;

        }
        public void LoadRecord(DataRow row, string function)
        {

            try
            {

                this.ReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportID", function));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.ReportType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportType", function));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.Load", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.ConsolidatedReport.MasterTableID, fieldName,this.ReportID, fieldValue, trackChanges);
        }
        public static string Update(int reportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ConsolidatedReport report = new ConsolidatedReport(reportID);
            report.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }        
        public static ConsolidatedReport[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ConsolidatedReport[] theList = new ConsolidatedReport[0];
            int counter = 0;
            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "ConsolidatedReport.Search");
                theList = new ConsolidatedReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ConsolidatedReport();
                    theList[counter].LoadRecord(row, "ConsolidatedReport.Search");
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

            return theList;

        }
        public static ConsolidatedReport[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ConsolidatedReport[] list = null;
            int counter = 0;
            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-list");
                dt = data.GetData(true, "ConsolidatedReport.List");
                list = new ConsolidatedReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ConsolidatedReport();
                    list[counter].LoadRecord(row,"ConsoldiatedReport.List");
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

        //****************************************************************************************************************
        //                                             ACCESS AND PERMISSIONS
        //****************************************************************************************************************
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ConsolidatedReport.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if (personnel.GlobalAccess)
            {
                return true;
            }

            if (personnel.ConsolidatedReportAllAccess)
            {
                return true;
            }

            if (personnel.ConsolidatedReportAccess)
            {
                return true;
            }

            return false;
           
        }
        #endregion

        public Personnel[] DION_DELTE_PersonnelList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-personnel-list");
                data.AddParam("@ReportID", this.ReportID);
                dt = data.GetData(true, "ConsolidatedReport.PersonnelList");
                theList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMM.Personnel();
                    theList[counter].LoadRecord(row, "PersonnelList");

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

            return theList;
        }
        public Station[] GetStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-station-list");
                data.AddParam("@ReportID", this.ReportID);
                dt = data.GetData(true, "ConsolidatedReport.StationList");
                theList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row, false, "MarketName, Format");

                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.StationList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return theList;
        }
       
        public static string PersonnelRemove(int reportID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-personnel-remove");
                data.AddParam("@ReportID", reportID);
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string StationAdd(int reportID, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-stations-add");
                data.AddParam("@ReportID", reportID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string StationRemove(int reportID, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-stations-remove");
                data.AddParam("@ReportID", reportID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ReportName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the report");
            }

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.ReportID > 0)
            {
                CMM.ConsolidatedReport.Update(this.ReportID, "ReportType", this.ReportType,false);
                return CMM.JSON.jsonWrite(true, this.ReportID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Report");
            }

        }
        public static string Remove(int reportID)
        {
            CMM.ConsolidatedReport report = new CMM.ConsolidatedReport(reportID);
            return report.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.ReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this report");
            }
            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidatedreport-remove");
                data.AddParam("@ReportID", this.ReportID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.ConsolidatedReport.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ReportID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.ConsolidatedReport(this.ReportID, caption);
            }
            else
            {
                return CMM.Links.ConsolidatedReport(this.ReportID, this.ReportName);
            }
        }
        public static DropDownData[] DropDownList(ConsolidatedReport[] reportList)
        {
            CMM.DropDownData[] dropDownList = null;
            int recordCounter = 0;

            dropDownList = new CMM.DropDownData[reportList.Length + 1];
            dropDownList[recordCounter] = new CMM.DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "-- Select Report --";

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = reportList[counter].ReportID.ToString();
                dropDownList[recordCounter].DropDownDescription = reportList[counter].ReportName;
            }


            return dropDownList;
        }
        public static Station[] StationNoReports()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-stations-no-report");
                dt = data.GetData(true, "ConsolidatedReport.StationNoResearchList");
                theList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "ConsolidatedReport"));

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

            return theList;
        }
        public static int NumProjects(int stationID, int reportType, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            int numProjects = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-projectlist-count");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@StationID", stationID);
                data.AddParam("@ReportType", reportType);
                numProjects = Functions.cmm_cint(data.GetField("NumProjects",true,"ConsolidatedReport.NumProjects"));
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.NumProjects", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return numProjects;
        }
        public static StationsNoResearch[] StationNoResearchList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationsNoResearch[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-stations-no-research");
                dt = data.GetData(true, "ConsolidatedReport.StationNoResearchList");
                theList = new StationsNoResearch[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new StationsNoResearch();
                    theList[counter].LoadRecord(row);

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

            return theList;
        }
        public static Project[] TestList(int stationID, int reportType, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-projectlist");
                data.AddParam("@StationID", stationID);
                data.AddParam("@ReportType", reportType);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, "ConsolidatedReport.TestList");
                theList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Project();
                    theList[counter].LoadRecord(row, "ConsolidatedReport.TestList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.TestList", Functions.WebsiteRootLocation());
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
        public static ConsolidatedReport.Results[] DELETE_ProcessData(int minStations, string testList, int userID, int breakoutID, ref Station[] stationList)
        {
            ConsolidatedReport.Results[] finalResults = new ConsolidatedReport.Results[0];
            stationList = new Station[0];

            string[] testArray = Functions.Split(testList);

            //clear out the list
            ProcessClearUserTestList(userID);


            for (int testCounter = 0; testCounter < testArray.Length; testCounter++)
            {
                int projectID = Functions.cmm_cint(testArray[testCounter]);

                if (projectID > 0)
                {
                    ProcessAddUserTestList(userID, projectID);
                }
            }
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-project-data");
                data.AddParam("@BreakoutID", breakoutID);
                data.AddParam("@MinimumStations", minStations);
                data.AddParam("@PersonnelID", userID);
                dt = data.GetData(true, "ConsolidatedReport.ProcessData");
                finalResults = new ConsolidatedReport.Results[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    finalResults[counter] = new ConsolidatedReport.Results();
                    finalResults[counter].LoadRecord(row, "ConsolidatedReport.ProcessData");
                    counter++;
                }
                stationList = ProcessDataStationList(userID);
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.ProcessData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
                //clear out the list
                ProcessClearUserTestList(userID);
            }

            
            

            return finalResults;
        }

        public void  ProcessData()
        {
          
            //initialize soem values
            this.ResultList = new ConsolidatedReport.Results[0];
            this.StationList = new Station[0];

            string[] testArray = Functions.Split(this.ProjectIDList);

            //clear out the list
            ProcessClearUserTestList(this.UserID);

            for (int testCounter = 0; testCounter < testArray.Length; testCounter++)
            {
                int projectID = Functions.cmm_cint(testArray[testCounter]);

                if (projectID > 0)
                {
                    ProcessAddUserTestList(this.UserID, projectID);
                }
            }
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            int counter = 0;

            try
            {
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-project-data");
                data.AddParam("@BreakoutID", this.BreakoutID);
                data.AddParam("@MinimumStations", this.MinStations);
                data.AddParam("@PersonnelID", this.UserID);
                dt = data.GetData(true, "ConsolidatedReport.ProcessData");
                this.ResultList = new ConsolidatedReport.Results[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    this.ResultList[counter] = new ConsolidatedReport.Results();
                    this.ResultList[counter].LoadRecord(row, "ConsolidatedReport.ProcessData");
                    counter++;
                }
                this.StationList = ProcessDataStationList(this.UserID);
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.ProcessData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
                //clear out the list
                ProcessClearUserTestList(this.UserID);
            }

            switch (this.ReportType)
            {
                case 1:
                    this.ReportTypeName = "Callout";
                    break;
                case 2:
                    this.ReportTypeName = "OMT";
                    break;
            }
            
            return;
        }
        public static void ProcessClearUserTestList(int userID)
        {            
            DatabaseConnect data = new DatabaseConnect();
         
            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-project-clear-user-test-list");
                data.AddParam("@PersonnelID", userID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.ProcessClearUserTestList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void ProcessAddUserTestList(int userID, int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-project-add-user-test-list");
                data.AddParam("@PersonnelID", userID);
                data.AddParam("@ProjectID", projectID);

                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("ConsolidatedReport.ProcessAddrUserTestList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static Station[] ProcessDataStationList(int userID)
        {
            Station[] stationList = new Station[0];
            
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-project-data-station-list");
                data.AddParam("@PersonnelID", userID);
                dt = data.GetData(true, "ConsolidatedReport.ProcessDataStationList");
                stationList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row, true);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedReport.ProcessDataStationList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            return stationList;
        }

        public static ConsolidatedReport[] ListByUserPermissions(Personnel personnel)
        {            
            //get all the reports
            ConsolidatedReport[] fullReportList = List();

            //get their permissions and filter out only consolidated reports
            CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.JobListByPersonnel(personnel.PersonnelID);
            jobList = Array.FindAll(jobList, x => x.ConsolidatedReportID > 0);


            //get report list after filterd
            ConsolidatedReport[] userReportList = FilterListBasedOnPermission(fullReportList, personnel, personnel.ConsolidatedReportAllAccess, jobList);

            return userReportList;



        }
        public static ConsolidatedReport[] ListByUserPermissions(int personnelID)
        {
            Personnel personnel = new Personnel(personnelID);
            return ListByUserPermissions(personnel);
        }


        public static ConsolidatedReport[] FilterListBasedOnPermission(ConsolidatedReport[] fullReportList, Personnel personnel, bool productAllAcess, CMM.Personnel.PersonnelJobs[] jobList = null)
        {

            //loop through all stations and turn off ShowRecord
            for (int reportCounter = 0; reportCounter < fullReportList.Length; reportCounter++)
            {
                ConsolidatedReport report = fullReportList[reportCounter];
                report.ShowRecord = false;
            }

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int reportCounter = 0; reportCounter < fullReportList.Length; reportCounter++)
                {
                    ConsolidatedReport report = fullReportList[reportCounter];
                    report.ShowRecord = true;
                }
                return fullReportList;
            }

            //if they aren't all access, let's load their permissions
            if (jobList == null)
            {
                jobList = Personnel.PersonnelJobs.JobListByPersonnel(personnel.PersonnelID);
                jobList = Array.FindAll(jobList, x => x.ConsolidatedReportID > 0);
            }


            //now loop through the permission list
            for (int permissionCounter = 0; permissionCounter < jobList.Length; permissionCounter++)
            {
                CMM.Personnel.PersonnelJobs permission = jobList[permissionCounter];

                //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                for (int reportCounter = 0; reportCounter < fullReportList.Length; reportCounter++)
                {
                    ConsolidatedReport report = fullReportList[reportCounter];

                    //check station
                    if (permission.ConsolidatedReportID == report.ReportID)
                    {
                        report.ShowRecord = true;
                    }

                }
            }

            //now that we have tagged all the valid stations, filgter them
            fullReportList = Array.FindAll(fullReportList, x => x.ShowRecord == true);

            //return the lsit

            return fullReportList;
        }







        public static ConsolidatedReport[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            ConsolidatedReport[] theList = null;
            int counter = 0;
            string localFunction = "ConsolidatedReport.AffectedByStation";
            try
            {
                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@type", "consolidated-report-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new ConsolidatedReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ConsolidatedReport();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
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
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }
        public class StationsNoResearch
        {
            public int MarketID = 0;
            public int StationID = 0;
            public int ReportID = 0;


            public StationsNoResearch() { }

            public void LoadRecord(DataRow row)
            {

                try
                {

                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", "StationsNoResearch"));
                    this.ReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportID", "StationsNoResearch"));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "StationsNoResearch"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("StationsNoResearch.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }


        }
        public class Results
       {
         
            public int MediabaseSongID = 0;
            public string ArtistName = "";
            public string SongTitle = "";
            public string SongYear = "";
            public double ScoreUNF_Avg = 0;
            public double ScoreNEG_Avg = 0;
            public double ScoreDDL_Avg = 0;
            public double ScoreNOP_Avg = 0;
            public double ScoreLIK_Avg = 0;
            public double ScoreFAV_Avg = 0;
            public double ScorePOP_Avg = 0;
            public double ScorePTL_Avg = 0;
            public double Score2POP_Avg = 0;
            public double ScoreTAA_Avg = 0;
            public int NumStations = 0;
            public int TotalTests = 0;
            public string RecordLabelName = "";
            public string RecordLabelGroupName = "";

            public Results() { }

            public void LoadRecord(DataRow row, string function)
            {

                try
                {

                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStations", function));
                    this.TotalTests = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalTests", function));
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                    this.SongYear = DatabaseConnect.DataRowField(row, "SongYear", function);
                    this.RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName", function);
                    this.RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName", function);

                    this.ScoreUNF_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreUNF_Avg", function));
                    this.ScoreNEG_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNEG_Avg", function));
                    this.ScoreDDL_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreDDL_Avg", function));
                    this.ScoreNOP_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNOP_Avg", function));
                    this.ScoreLIK_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreLIK_Avg", function));
                    this.ScoreFAV_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreFAV_Avg", function));
                    this.ScorePOP_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePOP_Avg", function));
                    this.ScorePTL_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePTL_Avg", function));
                    this.Score2POP_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Score2POP_Avg", function));
                    this.ScoreTAA_Avg = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreTAA_Avg", function));
                    
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedReport.Results.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public class PermissionsReport
        {
            public int PersonnelID = 0;
             public string Email = "";
             public string Name = "";
            public int ReportID = 0;
             public string ReportName = "";
            public bool AllAccess = false;

            public PermissionsReport()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {

                try
                {

                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.Name = DatabaseConnect.DataRowField(row, "Name");
                    this.Email = DatabaseConnect.DataRowField(row, "Email");
                    this.ReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportID", function));
                    this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", function);
                    this.AllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllAccess", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedReport.Load", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static PermissionsReport[] DION_DELETE_PermissionList()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                PermissionsReport[] list = null;
                string localFunction = "PermissionsReport.PermissionList";

                data.StoredProcedure = "ConsolidatedReport_Process";
                data.AddParam("@Type", "consolidated-report-complete-permission-list");
                dt = data.GetData(true, localFunction);
                list = new PermissionsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.ConsolidatedReport.PermissionsReport();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }

                return list;
            }
           
        }
        public class Excel
        {
            public static CMM.FileDownloadLog CreateExcelFile(ConsolidatedReport consolidatedReport)
            {
                //process the data results based on the informaiton in  the consolidate report 
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ConsolidatedReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();
                cmmApp.TagStartingProcess();

                cmmApp.CurrentProcessingMessage = "Processing Data...";
                cmmApp.UpdateProcessingLog();
                consolidatedReport.ProcessData();

                //set up the Excel inforamtion
                cmmApp.CurrentProcessingMessage = "Creating Excel File...";
                cmmApp.UpdateProcessingLog();

                string filePath = Globals.ClientSaveAsPath();

                filePath += consolidatedReport.UserID + "\\";
                Functions.DirectoryCreate(filePath);
                
                filePath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(filePath);

                string excelFileName = "Consolidated_Report_" + consolidatedReport.ReportName + "_" + Functions.DateTimeStamp() + ".xlsx";
                string fullFilePath = filePath + excelFileName;

                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFilePath, false);               
                cmmExcel.SetPage(consolidatedReport.PageID);

                //build the information rows
                #region
                int rowIndex = 0;
                int columnIndex = 0;
                cmmExcel.WriteCellData(rowIndex, 0, "Report: " + consolidatedReport.ReportName);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "Date Range: " + consolidatedReport.StartDate + "-" + consolidatedReport.EndDate);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "Minimum Stations: " + consolidatedReport.MinStations);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "Report Type: " + consolidatedReport.ReportTypeName);

                //add some blanks
                rowIndex++;
                rowIndex++;
                #endregion

                //write out the header fields
                #region
                columnIndex = -1;
                if (consolidatedReport.ShowMediabaseSongID)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID");
                }

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Year", "year");

                if (consolidatedReport.ShowRecordLabelGroup)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record\nLabel\nGroup", "Record Label");
                }

                if (consolidatedReport.ShowRecordLabel)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record\nLabel", "Record Label");
                }

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "UNF", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "NEG", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "DDL", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "NOP", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "LIK", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "FAV", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "POP", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "PTL", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "2POP", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Num Tests", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Num Stations", "number");
                #endregion

                //write out all the data
                #region
                for (int counter = 0; counter < consolidatedReport.ResultList.Length; counter++)
                {
                    CMM.ConsolidatedReport.Results record = consolidatedReport.ResultList[counter];

                    rowIndex++;
                    columnIndex = -1;

                    if (consolidatedReport.ShowMediabaseSongID)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);

                    }

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.ArtistName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongTitle);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(record.SongYear), "number");

                    if (consolidatedReport.ShowRecordLabelGroup)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelGroupName);
                    }

                    if (consolidatedReport.ShowRecordLabel)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelName);
                    }

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreUNF_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreNEG_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreDDL_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreNOP_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreLIK_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScoreFAV_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScorePOP_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.ScorePTL_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.Score2POP_Avg)));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.TotalTests);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.NumStations);

                }//counter
                #endregion

                //write out the station summary
                #region
                rowIndex++;
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, "Stations/Markets");
                for (int counter = 0; counter < consolidatedReport.StationList.Length; counter++)
                {
                    CMM.Station station = consolidatedReport.StationList[counter];
                    CMM.Market market = new CMM.Market(station.MarketID);

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, station.StationName + "(" + market.MarketName + ")");

                }
                #endregion

                //save the excel and return it
                cmmExcel.Save();

                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);

                //file download

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(consolidatedReport.UserID);

                downloadLog.CriticalMassMediaAppID = CMM.ConsolidatedReport.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = fileInfo.Name;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;
            }

           
        }
           
    }

    public class ConsolidatedReportType
    {

        public const int CONSOLIDATE_REPORT_TYPE_CALLOUT = 1;
        public const int CONSOLIDATE_REPORT_TYPE_OMT = 2;

        public int ReportTypeID = 0;
         public string ReportType = "";


        public ConsolidatedReportType()
        {

        }


        public static ConsolidatedReportType[] List()
        {
            ConsolidatedReportType[] typeList = new ConsolidatedReportType[2];
            int recordCounter = 0;

            for (int counter = 1; counter <= 2; counter++)
            {
                typeList[recordCounter] = new ConsolidatedReportType();
                typeList[recordCounter].ReportTypeID = counter;
                typeList[recordCounter].ReportType = GetReportType(counter);
                recordCounter++;

            }

            return typeList;

        }

        public static string GetReportType(int reportTypeID)
        {
            switch (reportTypeID)
            {
                case 1:
                    return "Callout";
                case 2:
                    return "OMT";
                default:
                    return "Unknown";
            }
        }

        public static CMM.DropDownData[] DropDownList(ConsolidatedReportType[] typeList = null)
        {
            if (typeList == null)
            {
                typeList = ConsolidatedReportType.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[typeList.Length];

            for (int counter = 0; counter < typeList.Length; counter++)
            {
                ConsolidatedReportType reportType = typeList[counter];


                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = reportType.ReportTypeID.ToString();
                dropDownList[counter].DropDownDescription = reportType.ReportType;


            }


            return dropDownList;



        }
    }


}

