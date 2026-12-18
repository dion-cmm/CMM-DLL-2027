using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Excel;
using System;
using System.Data;
using System.Diagnostics;

namespace CMM
{
    public class QuarterlyDataPull
    {
        public static DataTable GetAllData()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-all-data");
                dt = data.GetData(true, "FieldList()");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
            }

            return dt;
        }

        public class FieldList
        {
            public int QuarterlyPullFieldID = 0;
            public int ProjectTypeID = 0;
            public int FormatID = 0;
             public string TableFieldName = "";
             public string SurveyFieldName = "";
            public bool HasCallLetters = false;
            public int ShowOrder = 0;

            public bool Duplicate = false;

            public FieldList() { }
            public FieldList(int quarterlyPullFieldID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-information");
                    data.AddParam("@QuarterlyPullFieldID", quarterlyPullFieldID);
                    dt = data.GetData(true, "FieldList()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "FieldList();");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ProjectType.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("QuarterlyPullFieldID", quarterlyPullFieldID);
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
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.QuarterlyPullFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuarterlyPullFieldID", function));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                    this.TableFieldName = DatabaseConnect.DataRowField(row, "TableFieldName", function);
                    this.SurveyFieldName = DatabaseConnect.DataRowField(row, "SurveyFieldName", function);
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                    this.HasCallLetters = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasCallLetters", function));

                }
                catch (Exception ex)
                {
                    Log log = new Log("QuarterlyDataPUll.fieldList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void Add(int projectTypeID, int formatID, string tableFieldName, string surveyFieldName, bool hasCallLetters)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-add");
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@TableFieldName", tableFieldName);
                    data.AddParam("@SurveyFieldName", surveyFieldName);
                    data.AddParam("@HasCallLetters", Functions.CBoolToNumber(hasCallLetters));
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("FieldList.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void AddProcess()
            {
                int projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
                int formatID = Functions.cmm_cint(Functions.FormData("FormatID"));
                string surveyFieldName = Functions.FormData("SurveyFieldName");
                string tableFieldName = Functions.FormData("TableFieldName");
                bool hasCallLetters = Functions.cmm_cbool(Functions.FormData("HasCallLetters"));
                string[] idList = Functions.Split(Functions.FormData("QuarterlyPullFieldID"));

                if (!string.IsNullOrEmpty(tableFieldName))
                {
                    if (string.IsNullOrEmpty(surveyFieldName))
                    {
                        surveyFieldName = tableFieldName;
                    }
                    Add(projectTypeID, formatID, tableFieldName, surveyFieldName, hasCallLetters);
                }


                //no
                int showOrder = 0;
                for (int counter = 0; counter < idList.Length; counter++)
                {
                    int quarterlyPullFieldID = Functions.cmm_cint(idList[counter]);

                    if (quarterlyPullFieldID > 0)
                    {
                        FieldList field = new FieldList(quarterlyPullFieldID);

                        //make sure we can change it
                        if ((field.ProjectTypeID == projectTypeID) & (field.FormatID == formatID))
                        {
                            showOrder++;
                            UpdateShowOrder(quarterlyPullFieldID, showOrder);
                        }
                    }
                }


            }
            public static void Remove(int quarterlyPullFieldID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-remove");
                    data.AddParam("@QuarterlyPullFieldID", quarterlyPullFieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("FieldList.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void UpdateShowOrder(int quarterlyPullFieldID, int showOrder)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-update-show-order");
                    data.AddParam("@QuarterlyPullFieldID", quarterlyPullFieldID);
                    data.AddParam("@ShowOrder", showOrder);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("FieldList.UpdateShowOrder", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static Boolean HasDuplicates(FieldList[] fieldList)
            {
                for (int counter = 0; counter < fieldList.Length; counter++)
                {
                    FieldList field = fieldList[counter];
                    if (field.Duplicate)
                    {
                        return true;

                    }

                }
                return false;
            }
            public static void TagDuplicates(FieldList[] fieldList)
            {
                for (int counter1 = 0; counter1 < fieldList.Length; counter1++)
                {
                    FieldList field1 = fieldList[counter1];
                    for (int counter2 = 0; counter2 < fieldList.Length; counter2++)
                    {
                        FieldList field2 = fieldList[counter2];

                        if (field1.QuarterlyPullFieldID != field2.QuarterlyPullFieldID)
                        {
                            if (field1.TableFieldName == field2.TableFieldName)
                            {
                                field1.Duplicate = true;
                                field2.Duplicate = true;
                            }
                        }
                    }
                }
            }
        }
        private class ArtistList
        {

            public string ArtistName = "";
             public string CleanArtistName = "";

            public bool AlreadyExists = false;

            public void Clean()
            {
                this.CleanArtistName = this.ArtistName;
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, " & ", "_AND_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "&", "_AND_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, " ", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "/", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, ".", "");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "!", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "\\", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "(", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, ")", "_");
                this.CleanArtistName = Functions.cmm_replace(this.CleanArtistName, "-", "_");
            }
        } 
        private class UserDataCalls
        {
            public string FieldName = "";
            public string FieldValue = "";
            public string FieldCalls = "";

            public UserDataCalls()
            {

            }
        }
        private class UserData
        {
            public int ProjectID = 0;
            public int UserSurveyID = 0;
            public UserDataCalls[] Data = null;
                       
        }

        public static Project[] GetProjectList(int projectTypeID = 0, string yearQuarterList = "", string formatIDList = "", string projectIDList = "")
        {
            CMM.Project[] projectList = new CMM.Project[1000];
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                projectList[projectCounter] = new Project();
                projectList[projectCounter].ValidRecord = false;
            }

            if (projectTypeID == 0)
            {
                projectTypeID = Functions.FormDataNumber("ProjectTypeID");
            }

            if (string.IsNullOrEmpty(yearQuarterList))
            {
                yearQuarterList = Functions.FormData("YearQuarter");
            }

            if (string.IsNullOrEmpty(formatIDList))
            {
                formatIDList = Functions.FormData("FormatID");
            }

            if (string.IsNullOrEmpty(projectIDList))
            {
                projectIDList = Functions.FormData("ProjectIDList");
            }

            string[] arrayYearQuarter = Functions.Split(yearQuarterList);
            string[] arrayFormatList = Functions.Split(formatIDList);

            int masterProjectCounter = -1;
            for (int formatCounter = 0; formatCounter < arrayFormatList.Length; formatCounter++)
            {
                int formatID = Functions.cmm_cint(arrayFormatList[formatCounter]);
                if (formatID > 0)
                {
                    for (int yearCounter = 0; yearCounter < arrayYearQuarter.Length; yearCounter++)
                    {
                        string yearQuarter = arrayYearQuarter[yearCounter];
                        if (!string.IsNullOrEmpty(yearQuarter))
                        {

                            string[] newSplit = Functions.Split(yearQuarter, "-");
                            int year = Functions.cmm_cint(newSplit[0]);
                            string quarter = newSplit[1];

                            //get the project list based on the settings
                            CMM.Project[] currentProjectList = GetProjectList(year, quarter, formatID, projectTypeID);

                            //combine with the master
                            for (int projectCounter = 0; projectCounter < currentProjectList.Length; projectCounter++)
                            {
                                CMM.Project project = currentProjectList[projectCounter];

                                masterProjectCounter++;
                                projectList[masterProjectCounter] = project;
                                projectList[masterProjectCounter].ValidRecord = true;
                            }
                        }
                    }
                    


                }
            }

            projectList = Array.FindAll(projectList, x => x.ValidRecord == true);

            return projectList;

        }

        public static Project[] GetProjectList(int year, string quarter, int formatID, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = new Project[0];
            int counter = -1;

            string localFunction = "QuarterlyDataPull.GetProjectList";
            try
            {

                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-project-list");
                data.AddParam("@Quarter", quarter);
                data.AddParam("@Year", year);
                data.AddParam("@FormatID", formatID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    counter++;
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, localFunction);
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = false;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return projectList;
        }
        public static string Begin(string yearQuarter = "", string format = "", int projectTypeID = 0, string projectIDList = "")
        {
            ArtistList[] list = new ArtistList[0];
            UserData[] userDataList = new UserData[0];

            if (string.IsNullOrEmpty(format))
            {

                format = Functions.FormData("FormatID");
            }
            string[] formatList = Functions.Split(format);

            /****************************************************************************/
            /*                Get form values and make we sure we have values to use
            /****************************************************************************/
            if (string.IsNullOrEmpty(yearQuarter))
            {
                yearQuarter = Functions.FormData("YearQuarter");
            }
            if (string.IsNullOrEmpty(yearQuarter))
            {
                return JSON.jsonWrite(false, "You need to select at least one Year-Quarter combo");
            }
           
            if (formatList.Length == 0)
            {
                return JSON.jsonWrite(false, "You need to select a Format");
            }

            if (projectTypeID == 0)
            {
                projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
            }
            if (projectTypeID == 0)
            {
                return JSON.jsonWrite(false, "Please select a Project Type");
            }

            //get the project list
            if (string.IsNullOrEmpty(projectIDList))
            {
                projectIDList = Functions.FormData("ProjectID");
            }

            /****************************************************************************/
            /*                so first thing we need to do is rebuild the table
            /****************************************************************************/
            QuarterlyDataPull.CreateTable();

            

            //first create all the data fields
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                int formatID = Functions.cmm_cint(formatList[counter]);

                /****************************************************************************/
                /* get the list of fields that we will need
                /****************************************************************************/
                FieldList[] fieldList = GetFieldList(projectTypeID, formatID);

                if (FieldList.HasDuplicates(fieldList))
                {
                    return JSON.jsonWrite(false, "You have duplicate fields setup");
                }
                /****************************************************************************/
                /* now add specific fields for that project type
                /****************************************************************************/
                QuarterlyDataPull.CreateDataFields(projectTypeID, fieldList);
            }

            //now get the artist
            ArtistList[] masterArtistList = new ArtistList[0];
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                int formatID = Functions.cmm_cint(formatList[counter]);

                /****************************************************************************/
                /*                now get a list of all the artists fields
                /****************************************************************************/
                masterArtistList = GetArtistList(masterArtistList, yearQuarter, formatID, projectTypeID);
            }


            /****************************************************************************/
            /*                now let's created the artists fields on the table
            /****************************************************************************/
            QuarterlyDataPull.CreateArtistField(masterArtistList);

            //now get the artist
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                int formatID = Functions.cmm_cint(formatList[counter]);

                /****************************************************************************/
                /* now let's run the stored procedure that will update
                 * the table with the initial data
                /****************************************************************************/
                QuarterlyDataPull.IntializeTableData(yearQuarter, formatID, projectTypeID);

                /****************************************************************************/
                /* get the list of fields that we will need
                /****************************************************************************/
                FieldList[] fieldList = GetFieldList(projectTypeID, formatID);

                /****************************************************************************/
                /* now update all the data based on the data fields
                /****************************************************************************/
                QuarterlyDataPull.UpdateDataFields(fieldList);

                /****************************************************************************/
                /* now let's try and pull the Artist Data
                /****************************************************************************/
                QuarterlyDataPull.UpdateArtistData(masterArtistList);

                /****************************************************************************/
                /* let's get all the user data
                /****************************************************************************/
                userDataList = QuarterlyDataPull.GetRosterData(fieldList);

                /****************************************************************************/
                /* let's process user data
                /****************************************************************************/
                QuarterlyDataPull.ProcessUserData(userDataList);
            }


            string[] arrayProjectList = Functions.Split(projectIDList);
            bool hasValidProjects = false;
            for (int counter = 0; counter < arrayProjectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(arrayProjectList[counter]);
                if (projectID > 0)
                {
                    hasValidProjects = true;
                    MarkValidProject(projectID);
                }
            }

            if (hasValidProjects)
            {
                RemoveInvalidProject();
            }

            //DropValidRecordColumn();

            string fileName = BuildExcelFile();
            Email email = new Email(Email.INTRANET);
            int personnelID = Functions.IntranetUserID();
            CMM.Personnel personnel = new CMM.Personnel(personnelID);
            if (!string.IsNullOrEmpty(fileName))
            {
                email.Subject = "Quarterly Pull Done";
                email.To = personnel.Email;
                email.Message = "You QuarterlyPull is Done!";
                email.AttachmentLocation = fileName;
                email.Send();
            }
            else
            {
                email.Subject = "Quarterly Pull Done - Error";
                email.To = personnel.Email;
                email.Message = "There was a problem";
                email.Send();
            }

            return JSON.jsonWrite(true, "Data is in the table [QuarterlyPullData]");
        }

        public static void MarkValidProject(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "QuarterlyPullData.MarkValidProject";

            try
            {

                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-tag-valid-project");
                data.AddParam("@ProjectID", projectID);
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
        public static void RemoveInvalidProject()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "QuarterlyPullData.RemoveInvalidProject";

            try
            {

                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-remove-invalid-projects");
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
        public static string BuildExcelFile()
        {
            string[] sqlTableFieldList = CMM.AdminSQLServer.TableFieldNameListFromSQL("QuarterlyPullData");
            DataTable dt = QuarterlyDataPull.GetAllData();

            try
            {


                int rowIndex = 0;
                int columnIndex = 0;


                string filePath = Globals.TemporaryProcessingPath();
                filePath += "quarterly-pull\\";
                Functions.DirectoryCreate(filePath);

                filePath += "quarterly-pull_" + Functions.DateTimeStamp() + ".xlsx";

                CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);

                /******************************/
                //Header Row
                /******************************/

                columnIndex = -1;

                for (int fieldCounter = 0; fieldCounter < sqlTableFieldList.Length; fieldCounter++)
                {
                    string fieldHeader = sqlTableFieldList[fieldCounter];
                    int fieldWidth = 100;
                    string fieldType = "";
                    bool showColumn = true;

                    switch (fieldHeader)
                    {
                        case "ProjectID":
                            fieldHeader = "Project ID";
                            fieldWidth = 100;
                            fieldType = "number";
                            break;
                        case "ProjectName":
                            fieldHeader = "Sales Order";
                            fieldWidth = 250;
                            break;
                        case "Age":
                        case "Race":
                        case "Sex":
                            fieldWidth = 100;
                            fieldType = "number";
                            break;
                        case "ValidProject":
                            showColumn = false;
                            break;
                        default:
                            int findArtist = Functions.FindStringLocation(fieldHeader, "Artist_");
                            if (findArtist >=0)
                            {
                                //Denis doesn't want the name changed
                                //fieldHeader = Functions.cmm_replace(fieldHeader, "Artist_", "\n");
                                //fieldHeader = Functions.cmm_replace(fieldHeader, "_", " ");
                            }
                            break;
                    }
                    if (showColumn)
                    {

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader, fieldType, fieldWidth);
                    }

                }

                //count how many options/breakouts we want to show we need               
                for (int rowCounter = 0; rowCounter < dt.Rows.Count; rowCounter++)
                {
                    DataRow row = dt.Rows[rowCounter];

                    rowIndex++;
                    columnIndex = -1;
                    for (int fieldCounter = 0; fieldCounter < sqlTableFieldList.Length; fieldCounter++)
                    {
                        string fieldHeader = sqlTableFieldList[fieldCounter];
                        string fieldData = row[fieldCounter].ToString() ;

                        switch (fieldHeader)
                        {
                            case "ProjectID":
                                columnIndex++;
                                int projectID = Functions.cmm_cint(fieldData);
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectID, "number");
                                cmmExcelFile.CellAlignment("center");
                                break;
                            case "ProjectName":
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData);
                                break;
                            case "Age":
                            case "Race":
                            case "Sex":
                                columnIndex++;
                                int writeFieldValue = Functions.cmm_cint(fieldData);
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeFieldValue, "number");
                                cmmExcelFile.CellAlignment("center");
                                break;
                            case "UserSurveyID":
                                columnIndex++;
                                int userSurveyID = Functions.cmm_cint(fieldData);
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, userSurveyID, "number");
                                cmmExcelFile.CellAlignment("center");
                                break;
                            case "ValidProject":
                                //don't do anything
                                break;
                            default:
                                int findArtist = Functions.FindStringLocation(fieldHeader, "Artist_");
                                if (findArtist >= 0)
                                {
                                    if (!string.IsNullOrEmpty(fieldData))
                                    {
                                        columnIndex++;
                                        int artistValue = Functions.cmm_cint(fieldData);
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistValue, "number");
                                        cmmExcelFile.CellAlignment("center");
                                    }
                                    else
                                    {
                                        columnIndex++;
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "");
                                    }
                                }
                                else
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "");
                                }
                                break;
                        }

                    }
                }

                //save the file
                cmmExcelFile.Save();
                return filePath;

            }

            catch
            {
                return "";
            }
        }
        private static void CreateTable()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "QuarterlyPullData.CreateTable";

            try
            {
               
                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-build-table");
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
        private static void DropValidRecordColumn()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "QuarterlyPullData.DropValidRecordColumn";

            try
            {

                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-drop-valid-record-column");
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
        private static ArtistList[] GetArtistList(ArtistList[] masterList, string yearQuarter, int formatID, int projectTypeID)
        {
            int rowCounter = 0;
            ArtistList[] list = new ArtistList[0];
            string[] splitYearQuarter = Functions.Split(yearQuarter);
            

            for (int yearCounter = 0; yearCounter < splitYearQuarter.Length; yearCounter++)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                string year = "";
                string quarter = "";
                string[] newSplit = Functions.Split(splitYearQuarter[yearCounter], "-");
                year = newSplit[0];
                quarter = newSplit[1];
                                                      
                try
                {
                   
                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-get-artist");
                    data.AddParam("@Quarter", quarter);
                    data.AddParam("@Year", year);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    dt = data.GetData(true, "GetArtistList.List");
                    int newSize = dt.Rows.Count + list.Length;
                    Array.Resize(ref list, newSize);
                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new ArtistList();
                        list[rowCounter].ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                        list[rowCounter].Clean();
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("QuarterlyPullData.GetArtistList", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = false;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }               
            }

            for (int listCounter = 0; listCounter < list.Length; listCounter++)
            {
                ArtistList checkArtistList = list[listCounter];
                checkArtistList.AlreadyExists = false;

                if (masterList != null)
                {
                    for (int masterCounter = 0; masterCounter < masterList.Length; masterCounter++)
                    {
                        ArtistList masterArtistList = masterList[masterCounter];
                        if (masterArtistList.CleanArtistName == checkArtistList.CleanArtistName)
                        {
                            checkArtistList.AlreadyExists = true;
                        }
                    }
                }                
            }

            //only get the new records
            list = Array.FindAll(list, x => x.AlreadyExists == false);

            //get the number of new records
            int totalNewRecords = list.Length + masterList.Length;

            ArtistList[] newMasterList = new ArtistList[totalNewRecords];
            int newCounter = -1;

            //add all the master mlist
            for (int masterCounter = 0; masterCounter < masterList.Length; masterCounter++)
            {
                newCounter++;
                newMasterList[newCounter] = new ArtistList();
                newMasterList[newCounter] = masterList[masterCounter];
            }

            //add all the new list
            for (int listCounter = 0; listCounter < list.Length; listCounter++)
            {
                newCounter++;
                newMasterList[newCounter] = new ArtistList();
                newMasterList[newCounter] = list[listCounter];
            }


            return newMasterList;

        }
        private static void CreateArtistField(ArtistList[] list)
        {

            for (int counter = 0; counter < list.Length; counter++)
            {
                if (!string.IsNullOrEmpty(list[counter].CleanArtistName))
                {
                    DatabaseConnect data = new DatabaseConnect();
                    string sql = "";
                    string fieldName = "Artist_" + list[counter].CleanArtistName;

                    sql = "ALTER TABLE [QuarterlyPullData] ADD [" + fieldName + "] [varchar](max) NULL";

                    try
                    {
                       
                        data.SQL = sql;
                        data.SendErrorMessage = false;
                        data.Execute(false);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("QuarterlyPullData.CreateArtistField", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = false;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
            }
        }
        private static void IntializeTableData(string yearQuarter, int formatID, int projectTypeID)
        {
            string[] splitYearQuarter = Functions.Split(yearQuarter);
            
            for (int yearCounter = 0; yearCounter < splitYearQuarter.Length; yearCounter++)
            {
                string year = "";
                string quarter = "";
                string[] newSplit = Functions.Split(splitYearQuarter[yearCounter], "-");
                year = newSplit[0];
                quarter = newSplit[1];
                DatabaseConnect data = new DatabaseConnect();
                
                try
                {
                   
                    data.StoredProcedure = "QuarterlyPull_Process";
                    data.AddParam("@Type", "quarterlypull-pull-data");
                    data.AddParam("@Quarter", quarter);
                    data.AddParam("@Year", year);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("QuarterlyPullData.IntializeTableData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                
            }

        }
        private static void UpdateArtistData(ArtistList[] list)
        {
            for (int counter = 0; counter < list.Length; counter++)
            {
                if (!string.IsNullOrEmpty(list[counter].ArtistName))
                {
                    DatabaseConnect data = new DatabaseConnect();
                    string sql = "";
                    string fieldName = "Artist_" + list[counter].CleanArtistName;
                    sql = "SET NOCOUNT ON;" + Environment.NewLine;
                    sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;" + Environment.NewLine;
                    sql += "BEGIN TRANSACTION;" + Environment.NewLine;
                    sql += "UPDATE QuarterlyPullData SET [" + fieldName + "] = UserSurveyData.Answer FROM UserSurveyData INNER JOIN SurveyQuestion ON UserSurveyData.SurveyQuestionID = SurveyQuestion.SurveyQuestionID INNER JOIN ";
                    sql += "QuarterlyPullData ON UserSurveyData.UserSurveyID = QuarterlyPullData.UserSurveyID WHERE (SurveyQuestion.EnglishText LIKE @ArtistName) AND (SurveyQuestion.DataProcessingField = 'Artist')";
                    sql += Environment.NewLine;
                    sql += "COMMIT TRANSACTION;" + Environment.NewLine;
                    

                    try
                    {
                       
                        data.SQL = sql;

                        data.AddParam("@ArtistName", list[counter].ArtistName);


                        data.Execute(false);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("QuarterlyPullData.UpdateArtistData", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = false;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
            }
        }
        private static void CreateDataFields(int projectTypeID, FieldList[] fieldList)
        {
            string localFunction = "QuarterlyDataPull.CreateDataFields";
           
            //Loop through all the               
            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                FieldList field = fieldList[counter];
                
                if (!string.IsNullOrEmpty(field.TableFieldName))
                {
                    #region
                    DatabaseConnect data = new DatabaseConnect();
                    string sql = "";
                    
                    try
                    {
                        //add the field to the table
                        sql = "ALTER TABLE [QuarterlyPullData] ADD [" + field.TableFieldName + "] [varchar](max) NULL";
                       
                        data.SendErrorMessage = false;
                        data.SQL = sql;
                        data.Execute(false);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = false;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        data.Dispose();
                    }
                   

                    //if this field has call letters, create the extra call letter field
                    if (field.HasCallLetters)
                    {
                        #region
                        try
                        {
                            string callLetterFieldName = field.TableFieldName + "_Calls";
                            sql = "ALTER TABLE [QuarterlyPullData] ADD [" + callLetterFieldName + "] [varchar](max) NULL";
                            data.SQL = sql;
                            data.Execute(false);
                        }
                        catch (Exception ex)
                        {

                            Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                            log.AddNote("Error", ex.Message);
                            log.sendEmail = false;
                            log.ErrorLog();
                            
                        }
                        finally
                        {
                            data.Dispose();
                        }
                        #endregion
                    }
                    #endregion
                }
            }
        }
        private static void UpdateDataFields(FieldList[] fieldList)
        {
            string localFunction = "QuarterlyDataPull.UpdateDataFields";
            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                FieldList field = fieldList[counter];

                DatabaseConnect data = new DatabaseConnect();
                string sql = "";
                
                try
                {
                    sql = "SET NOCOUNT ON;" + Environment.NewLine;
                    sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;" + Environment.NewLine;
                    sql += "BEGIN TRANSACTION;" + Environment.NewLine;

                    sql += "UPDATE QuarterlyPullData SET [" + field.TableFieldName + "] = UserSurveyData.Answer ";
                    sql += "FROM UserSurveyData INNER JOIN ";
                    sql += "SurveyQuestion ON UserSurveyData.SurveyQuestionID = SurveyQuestion.SurveyQuestionID INNER JOIN ";
                    sql += "QuarterlyPullData ON UserSurveyData.UserSurveyID = QuarterlyPullData.UserSurveyID ";
                    sql += "WHERE(SurveyQuestion.StoreQuestion = '" + field.SurveyFieldName + "') OR ";
                    sql += "(SurveyQuestion.DataProcessingField = '" + field.SurveyFieldName + "')";
                    sql += Environment.NewLine;
                    sql += "COMMIT TRANSACTION;" + Environment.NewLine;
                    

                   
                    data.SQL = sql;
                    data.Execute(false);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = false;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                if (field.HasCallLetters)
                {
                    try
                    {
                        sql = "SET NOCOUNT ON;" + Environment.NewLine;
                        sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;" + Environment.NewLine;
                        sql += "BEGIN TRANSACTION;" + Environment.NewLine;

                        sql += "UPDATE QuarterlyPullData SET [" + field.TableFieldName + "] = UserSurveyData.Answer ";
                        sql += "FROM UserSurveyData INNER JOIN ";
                        sql += "SurveyQuestion ON UserSurveyData.SurveyQuestionID = SurveyQuestion.SurveyQuestionID INNER JOIN ";
                        sql += "QuarterlyPullData ON UserSurveyData.UserSurveyID = QuarterlyPullData.UserSurveyID ";
                        sql += "WHERE(SurveyQuestion.StoreQuestion = '" + field.SurveyFieldName + "') OR ";
                        sql += "(SurveyQuestion.DataProcessingField = '" + field.SurveyFieldName + "')";
                        sql += Environment.NewLine;
                        sql += "COMMIT TRANSACTION;" + Environment.NewLine;
                        

                       
                        data.SQL = sql;
                        data.Execute(false);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = false;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }

            }
            
        }
        private static UserData[] GetRosterData(FieldList[] fieldList)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            UserData[] list = new UserData[0];
            string sql = "";
            int numCalls = 0;

            try
            {
                sql = "SET NOCOUNT ON;" + Environment.NewLine;
                sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;" + Environment.NewLine;
                sql += "BEGIN TRANSACTION;" + Environment.NewLine;

                sql += "SELECT ProjectID, UserSurveyID ";

                //loop through all the fields that have calls and add them to the select
                for (int counter = 0; counter < fieldList.Length; counter++)
                {
                    FieldList field = fieldList[counter];
                    if (field.HasCallLetters)
                    {
                        sql += ", " + field.TableFieldName + " ";
                        numCalls++;
                    }
                }
                sql += " FROM QuarterlyPullData  ORDER BY UserSurveyID";
                
                sql += Environment.NewLine;
                sql += "COMMIT TRANSACTION;" + Environment.NewLine;

                if (numCalls > 0)
                {
                    #region
                   
                    data.SQL = sql;
                    dt = data.GetData(true, "GetRosterData.List");
                    list = new UserData[dt.Rows.Count];                   
                    rowCounter = 0;
                    int callsCounter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        #region
                        list[rowCounter] = new UserData();
                        list[rowCounter].ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                        list[rowCounter].UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));
                        list[rowCounter].Data = new UserDataCalls[numCalls];

                        callsCounter = 0;
                        for (int fieldCounter = 0; fieldCounter < fieldList.Length; fieldCounter++)
                        {
                            #region
                            FieldList field = fieldList[fieldCounter];
                            if (field.HasCallLetters)
                            {
                                list[rowCounter].Data[callsCounter] = new UserDataCalls();
                                list[rowCounter].Data[callsCounter].FieldName = field.TableFieldName;
                                list[rowCounter].Data[callsCounter].FieldValue = DatabaseConnect.DataRowField(row, field.TableFieldName);
                                callsCounter++;
                            }
                            #endregion
                        }
                        rowCounter++;
                        #endregion
                    }
                    #endregion
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("QuarterlyPullData.UpdateArtistData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = false;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            

            return list;


        }
        private static void ProcessUserData(UserData[] list)
        {
            int currentSurveyID = 0;
            Project project = new Project();
            SurveyQuestion surveyQuestion = new SurveyQuestion();
            ResponseList[] responseList = new ResponseList[0];

            for (int counter = 0; counter < list.Length; counter++)
            {
                UserData userData = list[counter];

                //if we don't have the current survey, then load it
                if (currentSurveyID != userData.ProjectID)
                {
                    currentSurveyID = userData.ProjectID;

                    //load the survey data
                    project = new Project(userData.ProjectID, "questions,filters,quotas");

                    surveyQuestion = project.GetSurveyQuestion("CORE");
                    if (surveyQuestion != null)
                    {
                        responseList = project.GetResponseList(surveyQuestion.SurveyQuestionID);
                    }
                }

                /****************************************************************************/
                /* so at this point we shoudl ahve the repsonse list with the station roster
                /****************************************************************************/
                for (int callsCounter = 0; callsCounter < userData.Data.Length; callsCounter++)
                {
                    UserDataCalls callsData = userData.Data[callsCounter];
                    callsData.FieldCalls = QuarterlyDataPull.ConvertRosterData(callsData.FieldValue, responseList);
                }
                

                /****************************************************************************/
                /* now update the record
                /****************************************************************************/
                QuarterlyDataPull.UpdateUserData(userData);
            }
        }
        private static void UpdateUserData(UserData userData)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                string sql = "";
                sql = "SET NOCOUNT ON;" + Environment.NewLine;
                sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;" + Environment.NewLine;
                sql += "BEGIN TRANSACTION;" + Environment.NewLine;               
                sql += "UPDATE QuarterlyPullData SET ";

                 
                for (int counter = 0; counter < userData.Data.Length; counter++)
                {
                    #region
                    UserDataCalls callData = userData.Data[counter];
                    if (counter > 0)
                    {
                        sql += ", ";
                    }

                    if (string.IsNullOrEmpty(callData.FieldCalls))
                    {
                        sql += callData.FieldName + "_Calls=NULL ";
                    }
                    else
                    {
                        sql += callData.FieldName + "_Calls='" + callData.FieldCalls + "' ";
                    }
                    #endregion
                }
                sql += "WHERE(UserSurveyID = " + userData.UserSurveyID + ")";
                
                sql += Environment.NewLine;
                sql += "COMMIT TRANSACTION;" + Environment.NewLine;

                if (userData.Data.Length > 0)
                {
                   
                    data.SQL = sql;
                    data.Execute();
                }
                
            }
            catch (Exception ex)
            {

                Log log = new Log("QuarterlyPullData.UpdateUserData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = false;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }
        private static string ConvertRosterData(string fieldData, ResponseList[] responseList)
        {
            string returnData = "";
            string[] oFieldData = Functions.Split(fieldData, ",");

            //loop through each option in the users data list
            for (int fieldCounter = 0; fieldCounter < oFieldData.Length; fieldCounter++)
            {
                string tempField = oFieldData[fieldCounter];

                //make sure we have data
                if (!string.IsNullOrEmpty(tempField))
                {
                    //now loop through the response list
                    for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                    {
                        //get a shortcut for the current option
                        ResponseList option = responseList[responseCounter];

                        //if we found the right value
                        if (option.OptionValue == tempField)
                        {
                            //if we don't have the calls
                            if (string.IsNullOrEmpty(option.StationCalls))
                            {
                                Station station = new Station(option.StationID);
                                option.StationCalls = station.GetCalls();
                            }

                            //so now we should have the Calls

                            //if we already have data, add the comma
                            if (!string.IsNullOrEmpty(returnData))
                            {
                                returnData += ",";
                            }

                            //now add the station to the return
                            returnData += option.StationCalls;
                        } //if optionvalue == tempField
                    }//for responseCounter
                }
            } //for fieldCounter
            return returnData;
        }
        public static CMM.DropDownData[] QuarterlyPullYearQuarterList(int projectTypeID)
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-year-quarter-list");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "List.QuarterlyPullYearQuarterList");

                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    string yearQuarter = "";
                    yearQuarter = DatabaseConnect.DataRowField(row, "Year", "List.QuarterlyPullYearQuarterList") + "-" + DatabaseConnect.DataRowField(row, "Quarter", "List.OMTQuarterlyPullYearQuarterList");
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = yearQuarter;
                    dropDownList[counter].DropDownDescription = yearQuarter;
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("List.QuarterlyPullYearQuarterList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static CMM.DropDownData[] QuarterlyPullFormatList(int projectTypeID, string headerText = "")
        {
            CMM.DropDownData[] dropDownList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-year-format-list");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "List.QuarterlyPullFormatList");
                dropDownList = new CMM.DropDownData[dt.Rows.Count];

                if (!string.IsNullOrEmpty(headerText))
                {
                    dropDownList = new CMM.DropDownData[dt.Rows.Count + 1];
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = "0";
                    dropDownList[counter].DropDownDescription = headerText;
                    counter++;
                }


                foreach (DataRow row in dt.Rows)
                {
                    dropDownList[counter] = new CMM.DropDownData();
                    dropDownList[counter].DropDownValue = DatabaseConnect.DataRowField(row, "FormatID", "List.QuarterlyPullFormatList");
                    dropDownList[counter].DropDownDescription = DatabaseConnect.DataRowField(row, "Format", "List.QuarterlyPullFormatList");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("List.OMTQuarterlyPullFormatList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return dropDownList;
        }
        public static QuarterlyDataPull.FieldList[] GetFieldList(int projectTypeID, int formatID)
        {
            QuarterlyDataPull.FieldList[] fieldList = null;

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "QuarterlyPull_Process";
                data.AddParam("@Type", "quarterlypull-field-list");
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, "QuarterlyDataPUll.FieldList");
                fieldList = new QuarterlyDataPull.FieldList[dt.Rows.Count];                

                foreach (DataRow row in dt.Rows)
                {
                    fieldList[counter] = new FieldList();
                    fieldList[counter].LoadRecord(row, "GetFieldList");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("GetFieldList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            FieldList.TagDuplicates(fieldList);

            return fieldList;
        }
    }
}
