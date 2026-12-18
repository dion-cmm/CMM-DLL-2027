using System;
using System.Data;

namespace CMM
{
    public class JobTitle
    {
        /******************************************************************************************************/
        private const int MasterTableID = 287;
        public int JobTitleID = 0;
        public string JobTitleName = "";
        public string MatchUpJobTitleName = "";
        public string Notes = "";
        public bool KeepJobTitle = false;
        public bool OnIHeartMasterSheet = false;

        public bool StationOptions = false; //9.18.25 - 10192
        public bool FormatOptions = false;  //9.18.25 -10193
        public bool MarketOptions = false;  //9.18.25 -10194
        public bool ProjectOptions = false;  //9.18.25 -10195
        public bool ApplicationOptions = false;  //9.18.25 -10196
        public bool iHeartProgrammingTypeOptions = false; //9.18.25 -  10197
        public bool ConsolidatedReportOptions = false; //10.22.25
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /******************************************************************************************************/

        /******************************************************************************************************/
        public JobTitle()
        {

        }
        public JobTitle(int jobTitleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-information");
                data.AddParam("@JobTitleID", jobTitleID);
                dt = data.GetData(true, "JobTitle()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("JobTitle.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("JobtitleID", jobTitleID);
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
        public JobTitle(string jobTitleName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-information-by-name");
                data.AddParam("@JobTitleName", jobTitleName);
                dt = data.GetData(true, "JobTitle()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("JobTitle.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("jobTitleName", jobTitleName);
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
        public void LoadRecord(DataRow row)
        {
            try
            {

                this.JobTitleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "JobTitleID"));
                this.JobTitleName = DatabaseConnect.DataRowField(row, "JobTitleName");
                this.MatchUpJobTitleName = DatabaseConnect.DataRowField(row, "MatchUpJobTitleName");
                this.Notes = DatabaseConnect.DataRowField(row, "Notes");
                this.KeepJobTitle = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KeepJobTitle"));
                this.OnIHeartMasterSheet = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OnIHeartMasterSheet"));

                this.StationOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationOptions"));
                this.FormatOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FormatOptions"));
                this.MarketOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketOptions"));
                this.ProjectOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectOptions"));
                this.ApplicationOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ApplicationOptions"));
                this.iHeartProgrammingTypeOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartProgrammingTypeOptions"));
                this.ConsolidatedReportOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedReportOptions"));


                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(JobTitle.MasterTableID, fieldName, this.JobTitleID, fieldValue, trackChanges);
        }
        public static string Update(int jobTitleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            JobTitle jobTitle = new JobTitle(jobTitleID);
            jobTitle.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.JobTitleName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the job title");
            }

            JobTitle findJobtitle = new JobTitle(this.JobTitleName);
            if (findJobtitle.JobTitleID > 0)
            {
                return CMM.JSON.jsonWrite(false, "That Job Title already exists");
            }
            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-add");
                data.AddParam("@JobTitleName", this.JobTitleName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.JobTitleID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.JobTitleID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.JobTitleID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Job Title");
            }

        }
        public static string Remove(int jobTitleID)
        {
            CMM.JobTitle jobTitle = new CMM.JobTitle(jobTitleID);
            return jobTitle.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.JobTitleID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this job title");
            }

            CMM.Personnel.PersonnelJobs[] jobList = Personnel.PersonnelJobs.JobListByJobTitle(this.JobTitleID);

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }

            for (int counter = 0; counter < jobList.Length; counter++)
            {
                CMM.Personnel.PersonnelJobs job = jobList[counter];
                job.Remove();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        /******************************************************************************************************/

        /******************************************************************************************************/
        public static JobTitle Find(JobTitle[] jobTitleList, int jobTitleID)
        {
            CMM.JobTitle jobTitle = new JobTitle();

            for (int counter = 0; counter < jobTitleList.Length; counter++)
            {
                CMM.JobTitle checkJobTitle = jobTitleList[counter];
                if (checkJobTitle.JobTitleID == jobTitleID)
                {
                    return checkJobTitle;
                }
            }

            jobTitle.JobTitleName = "N/A";
            return jobTitle;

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
                fieldID = AdminField.GetFieldID(CMM.JobTitle.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.JobTitleID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static JobTitle[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            JobTitle[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-list");
                dt = data.GetData(true, "JobTitle.List");
                theList = new JobTitle[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new JobTitle();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("JobTitle.List", Functions.WebsiteRootLocation());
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
        public static DropDownData[] DropDownList()
        {
            CMM.JobTitle[] jobtitleList = JobTitle.List();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[jobtitleList.Length + 1];
            int recordCounter = -1;

            recordCounter++;
            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "-- Select Job Title --";


            for (int counter = 0; counter < jobtitleList.Length; counter++)
            {
                CMM.JobTitle jobTitle = jobtitleList[counter];

                recordCounter++;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = jobTitle.JobTitleID.ToString();

                string jobTitleName = jobTitle.JobTitleName;

                if (jobTitle.OnIHeartMasterSheet)
                {
                    jobTitleName += " (Erik T Sheet)";
                }
                dropDownList[recordCounter].DropDownDescription = jobTitleName;
            }

            return dropDownList;

        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return JobTitle.Link(this.JobTitleID, caption);
            }
            else
            {
                return JobTitle.Link(this.JobTitleID, this.JobTitleName);
            }
        }
        public static string Link(int jobTitleID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                JobTitle jobTitle = new JobTitle(jobTitleID);
                caption = jobTitle.JobTitleName;
            }

            link = Functions.WebsiteRootLocation() + "job-title/job-title-home.aspx?JobTitleID=" + jobTitleID;

            if (showHREF)
            {
                if (newPage)
                {
                    target = " target=\"_blank\"";
                }

                link = "<a href=\"" + link + "\"" + target + ">" + caption + "</a>";
            }

            return link;

        }
        public static string Merge(int fromJobTitleID, int toJobTitleID)
        {
            CMM.Personnel.PersonnelJobs[] jobList = Personnel.PersonnelJobs.JobListByJobTitle(fromJobTitleID);

            for (int counter = 0; counter < jobList.Length; counter++)
            {
                CMM.Personnel.PersonnelJobs job = jobList[counter];
                job.Update("JobTitleID", toJobTitleID);
            }

            //remove the job title
            JobTitle.Remove(fromJobTitleID);

            return JSON.jsonWrite(true, toJobTitleID.ToString());
        }
        public static int CountByJobTitleID(int jobTitleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int numRecords = 0;

            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-count-by-job-title-id");
                data.AddParam("@JobTitleID", jobTitleID);
                numRecords = CMM.Functions.cmm_cint(data.GetField("NumRecords", true, "CountByJobTitleID"));

            }
            catch (Exception ex)
            {

                Log log = new Log("CountByJobTitleID", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            return numRecords;
        }
        /******************************************************************************************************/


    }

    public class JobTitleStation
    {
        public CMM.Station Station = new CMM.Station();
        public CMM.JobTitle JobTitle = new JobTitle();
        
        public JobTitleStation() { }

        public static JobTitleStation[] DuplicateList()
        {
            //DJR 1.25.19
            //this will get a list of all the duplicate stations/jobtitle in the intranet

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            JobTitleStation[] theList = new JobTitleStation[0];
            int counter = 0;
            string localFunction = "JobTitleStation.DuplicateList";
            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-duplicate-by-station");
                dt = data.GetData(true, localFunction);
                theList = new JobTitleStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new JobTitleStation();
                    theList[counter].Station = new Station();
                    theList[counter].Station.LoadRecord(row);

                    theList[counter].JobTitle = new JobTitle();
                    theList[counter].JobTitle.LoadRecord(row);                    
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


    }

    public class JobTitleFormat
    {
        public CMM.Format Format = new CMM.Format();
        public CMM.JobTitle JobTitle = new JobTitle();

        public JobTitleFormat() { }

        public static JobTitleFormat[] DuplicateList()
        {
            //DJR 1.25.19
            //this will get a list of all the duplicate stations/jobtitle in the intranet

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            JobTitleFormat[] theList = new JobTitleFormat[0];
            int counter = 0;
            string localFunction = "JobTitleFormat.DuplicateList";
            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-duplicate-by-format");
                dt = data.GetData(true, localFunction);
                theList = new JobTitleFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new JobTitleFormat();
                    theList[counter].Format = new Format();
                    theList[counter].Format.LoadRecord(row);

                    theList[counter].JobTitle = new JobTitle();
                    theList[counter].JobTitle.LoadRecord(row);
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


    }

    public class JobTitleMarket
    {
        public CMM.Market Market = new CMM.Market();
        public CMM.JobTitle JobTitle = new JobTitle();

        public JobTitleMarket() { }

        public static JobTitleMarket[] DuplicateList()
        {
            //DJR 1.25.19
            //this will get a list of all the duplicate stations/jobtitle in the intranet

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            JobTitleMarket[] theList = new JobTitleMarket[0];
            int counter = 0;
            string localFunction = "JobTitleMarket.DuplicateList";
            try
            {

                data.StoredProcedure = "JobTitle_Process";
                data.AddParam("@Type", "job-title-duplicate-by-market");
                dt = data.GetData(true, localFunction);
                theList = new JobTitleMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new JobTitleMarket();
                    theList[counter].Market = new Market();
                    theList[counter].Market.LoadRecord(row);

                    theList[counter].JobTitle = new JobTitle();
                    theList[counter].JobTitle.LoadRecord(row);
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


    }
}
