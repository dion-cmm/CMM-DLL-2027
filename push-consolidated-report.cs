using System;
using System.Linq;
using System.Data;

namespace CMM
{
    public class ConsolidatedRollUpExcelSend
    {
        public int PersonnelID = 0;
        public int ProfileID = 0;
         public string ProfileName = "";
         public string Email = "";

        public ConsolidatedRollUpExcelSend() { }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                this.ProfileName = DatabaseConnect.DataRowField(row, "ProfileName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedRollUpExcelSend.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
    }
    
    public class ConsolidatedPush
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 20;
        /*************************************************************************/

        public static string UpdateSettings()
        {
            int stepNumber = CMM.Functions.FormDataNumber("PushReportConsolidatedStepNumber");
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            string reportName = Functions.FormData("ReportName");
            CMM.ResearchAnalystReport pushReportConsolidated = new ResearchAnalystReport(researchAnalystReportID);
            CMM.Personnel personnel = new Personnel(personnelID);

            switch (stepNumber)
            {
                case 1: //report name
                    #region
                    //make sure we have a report name
                    if (string.IsNullOrEmpty(reportName))
                    {
                        return JSON.jsonWrite(false, "You need to enter a name for the report");
                    }

                    if (researchAnalystReportID == 0)
                    {
                        pushReportConsolidated.PersonnelID = personnelID;
                        pushReportConsolidated.ResearchAnalystReportTypeID = ResearchAnalystReport.RESEARCH_ANALYST_PUSH_CONSOLIDATED;
                        pushReportConsolidated.Add();
                    }
                    else
                    {
                        //grab the one we are working on
                        pushReportConsolidated = new ResearchAnalystReport(researchAnalystReportID);
                    }

                    if (pushReportConsolidated.ResearchAnalystReportID == 0)
                    {
                        return JSON.jsonWrite(false, "There was a problem initializing your PUSH Report - Consolidated");
                    }
                    //let's update the report name and move on
                    pushReportConsolidated.Update("ReportName", reportName);
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
                case 2: //station
                    #region
                    int stationID = CMM.Functions.FormDataNumber("StationID");
                    if (stationID == 0)
                    {
                        return JSON.jsonWrite(false, "Please Select A Station");
                    }

                    //if the primary station has changed
                    if (stationID != stationID) //dion??
                    {
                        //update the report information
                        pushReportConsolidated.Update("PrimaryStationID", stationID);

                        //remove the previous primary
                        CMM.ResearchAnalystReport.Station.RemovePrimaryStation(researchAnalystReportID);

                        //add it to the Station List, and make it the primary
                        CMM.ResearchAnalystReport.Station addStation = new ResearchAnalystReport.Station();
                        addStation.ResearchAnalystReportID = researchAnalystReportID;
                        addStation.StationID = stationID;
                        addStation.Add();
                        addStation.Update("IsPrimaryStation", 1);
                        addStation.Update("ShowOrder", 1);
                    }

                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion
                case 3: //additional station(s)
                    #region
                    //this is all done via sub forms

                    if (!pushReportConsolidated.ReportDefaultSettingsInitialized)
                    {
                        pushReportConsolidated.Update("ReportDefaultSettingsInitialized", 1);
                        pushReportConsolidated.Update("ProjectsByTypeDate", 7);
                    }

                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
                case 4: //Projects
                    #region
                    pushReportConsolidated.ProjectSettingsUpdate();
                    pushReportConsolidated.ProjectsUpdateShowOrder();
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;
                case 5: //Breakouts
                    #region
                    //this is all done via-subforms
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion
                case 6: //Airplay Log Dates
                    #region
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                //this is all done via sub-forms
                #endregion
                case 7: //Spins Information
                    #region
                    //this is all done by sub-forms
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;

                case 8: //Aditional Settingss
                    #region
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;
                case 9: //Delivery
                    #region
                    //use the research analyst settings
                    pushReportConsolidated.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
             //dion_Delete       pushReportConsolidated.Update("WaitForSpinsProcessToRun", 0);
                    ResearchAnalystReport.UpdateFrequencySetttings();

                    break;
                #endregion;
                case 10: //Finsihed
                    #region
                    break;
                    #endregion;
            }


            return JSON.jsonWrite(true, pushReportConsolidated.ResearchAnalystReportID.ToString());

        }
        //permissions
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ConsolidatedPush.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion
            

            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.ConsolidatedPushReportAccess))
            {
                return true;
            }
            
            return false;
        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "ConsolidatedPush.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "consolidated-pushreport-full-station-list");
                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static CMM.Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            CMM.Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.ConsolidatedPushReportAccess);

            //return the list
            return filteredStationList;
        }
        #endregion

        public static void TagProjectsToCreate(int projectID)
        {

            //this is called from the cmmweb005cin 
            DatabaseConnect data = new DatabaseConnect();
            CMM.Project project = new CMM.Project(projectID);
            CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
            CMM.Station station = new CMM.Station(salesOrder.StationID);

            int projectTypeID = 0;

            switch(salesOrder.ProjectTypeID)
            {
                case Globals.CALLOUT:
                    projectTypeID = 1;
                    break;
                default:
                    projectTypeID  = 2;
                    break;

            }
            
                try
                {
             
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-mark-profile-send-excel");
                    data.AddParam("@StationID", station.StationID);
                    data.AddParam("@FormatID", station.FormatID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TagProjectsToCreate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
           
        }

        public static bool AllowSpecificStations(int personnelID)
        {
            GlobalSettings globalSetting = new CMM.GlobalSettings("ConsolidatedPushReport - Show Station");
            bool showSpecificStationReports = Functions.cmm_cbool(globalSetting.GlobalSettingValue);
            Personnel personnel = new CMM.Personnel(personnelID);

            if (personnel.ConsolidatedPushReportStationBreakout)               
            {
                showSpecificStationReports = true;
            }

            return showSpecificStationReports;
        }
        public static void SendEmails()
        {
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(62);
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

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ConsolidatedRollUpExcelSend[] theList = null;
            int rowCounter = 0;
            string emailHistory = "";
            int emailCount = 0;

            try
            {
                
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "consolidated-pushreport-send-excel-list");
                dt = data.GetData(true, "ConsolidatedPush.Profile.LoadFields");
                theList = new ConsolidatedRollUpExcelSend[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    ConsolidatedRollUpExcelSend tempField = new ConsolidatedRollUpExcelSend();
                    tempField.LoadRecord(row, "SendEmails");
                    theList[rowCounter] = tempField;
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedRollUp.SendEmails", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            //this will loop through each profile and then decide if we need to send it
            for (int counter = 0; counter < theList.Length; counter++)
            {
                ConsolidatedRollUpExcelSend emailSend = theList[counter];

                try
                {
                    //  string message = CMM.ExcelApp.CreateRollUp(emailSend.PersonnelID, emailSend.ProfileID, null, true);
                    string message = "";
                    JSONMessage validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(message);


                    if (Functions.cmm_cbool(validData.success))
                    {
                        //5.2.15 - DJR, added this to track the number of emails/profiles being sent out
                        emailCount++;
                        emailHistory += emailSend.Email + ": " + emailSend.ProfileName + "<br>";


                        string fileName = Globals.PushConsolidatedSaveAsPath() + emailSend.PersonnelID + "\\";
                        Functions.DirectoryCreate(fileName);
                        fileName += validData.message;

                        CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 0);
                        email.To = emailSend.Email;
                        email.From = "carolinethyen@criticalmassmedia.com";
                        email.AttachmentLocation = fileName;
                        email.Message = "Your push report delivered as scheduled";
                        email.Subject = "Critical Mass Media Consolidate Rollup - " + emailSend.ProfileName;
                        email.CriticalMassMediaAppID = ConsolidatedPush.CriticalMassMediaAppID;
                        email.Send();
                        //reset teh send excel
                        CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "SendExcel", 0);
                        CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSent", "getdate()");

                        switch (DateTime.Now.DayOfWeek)
                        {
                            case System.DayOfWeek.Monday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentMonday", "getdate()");
                                break;
                            case System.DayOfWeek.Tuesday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentTuesday", "getdate()");
                                break;
                            case System.DayOfWeek.Wednesday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentWednesday", "getdate()");
                                break;
                            case System.DayOfWeek.Thursday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentThursday", "getdate()");
                                break;
                                case System.DayOfWeek.Friday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentFriday", "getdate()");
                                break;
                            case System.DayOfWeek.Saturday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentSaturday", "getdate()");
                                break;
                            case System.DayOfWeek.Sunday:
                                CMM.ConsolidatedPush.Profile.Update(emailSend.ProfileID, "DateLastSentSunday", "getdate()");
                                break;
                        }//switch

                    }
                }
                catch
                {

                }
                finally
                {

                }



            }

            //send summary email
            DateTime date = DateTime.Now;
            DateTime newDate = date.AddDays(-7);

            SendSummaryEmail(emailCount, emailHistory, Functions.cmm_date(newDate));

            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);

        }
        public static void SendSummaryEmail(int emailCount, string emailHistory, string reportDate, int userID = 0)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string pageHitLog = "";
            string reportLog = "";

            if (string.IsNullOrEmpty(reportDate))
            {
                DateTime date = DateTime.Now;
                DateTime newDate = date.AddDays(-7);
                reportDate = Functions.cmm_date(newDate);
            }
            try
            {
                pageHitLog = "Below is a list of the page hits in since " + reportDate + "<br><br>";
                pageHitLog += "<table border=\"1\" cellspacing=\"5\" cellpadding=\"5\"><tr><th>Date</th><th>#<br>Hits<Br>(approx)</th><th>Name</th></tr>";
                
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "consolidated-pushreport-page-hit-log");
                data.AddParam("@ReportDate", reportDate);
                dt = data.GetData(true, "ConsolidatedPush.SendSummaryEmail");
                foreach (DataRow row in dt.Rows)
                {
                    string viewedDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateViewed"));
                    int numViews = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumPageHits"));
                    string name = DatabaseConnect.DataRowField(row, "Name");

                    pageHitLog += "<tr><td align=\"right\">" + viewedDate + "</td><td align=\"right\">" + numViews + "</td><td>" + name + "</td></tr>";
                }
                pageHitLog += "</table>";

            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedPush.SendEmails", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            try
            {
                data = new DatabaseConnect();
                reportLog = "Below is a list of the reports created (not temporary reports)<br><br>";
                reportLog += "<table border=\"1\" cellspacing=\"5\" cellpadding=\"5\"><tr><th>#<br>Reports</th><th>Name</th></tr>";
                
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@Type", "consolidated-pushreport-complete-user-profile-list");
                dt = data.GetData(true, "ConsolidatedRollUp.SendSummaryEmail");
                foreach (DataRow row in dt.Rows)
                {
                    int numReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumProfiles"));
                    string name = DatabaseConnect.DataRowField(row, "Name");

                    reportLog += "<tr><td align=\"right\">" + numReports + "</td><td>" + name + "</td></tr>";
                }
                reportLog += "</table>";

            }
            catch (Exception ex)
            {
                Log log = new Log("ConsolidatedRollUp.SendEmails", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


            //now send the summary
            if (emailCount == -1)
            {
                emailHistory = "";
            }
            else
            {
                emailHistory = "<strong># of reports sent: " + emailCount + "<br><br><strong>Email/Profile Name</strong><br><br>" + emailHistory + "<hr>";
            }
            emailHistory += pageHitLog;
            emailHistory += "<hr>" + reportLog;


            CMM.Email summaryEmail = new CMM.Email(CMM.Email.CONNECT, 0);
            if (userID == 0)
            {
                summaryEmail.To = "daveallen@criticalmassmedia.com";
            }
            else
            {
                CMM.Personnel personnel = new CMM.Personnel(userID);
                summaryEmail.To = personnel.Email;
            }
            summaryEmail.From = CMM.Globals.MASTER_EMAIL;
            summaryEmail.Message = emailHistory;
            summaryEmail.Subject = "CPR Email Summary for " + Functions.cmm_date(Functions.Today());
         //   summaryEmail.Send();
        }
        public static string ColoringClass(ConsolidatedPush.Profile profile, int fieldID, string value)
        {
            string returnClass = "";

            if (!profile.GuyColoring)
            {
                return returnClass;
            }

            switch (fieldID)
            {
                case 13://pop
                case 14://ptl
                case 36://core pop
                case 37://core ptl
                case 50: //2POP
                case 52:  //Core 2POP
                    double scoreValue = Functions.cmm_csng(value);

                    if (scoreValue >= 85)
                    {
                        returnClass = " consolidated-push-report-green";
                        break;
                    }

                    if (scoreValue >= 78)
                    {
                        returnClass = " consolidated-push-report-blue";
                        break;
                    }

                    if (scoreValue >= 72)
                    {
                        returnClass = " consolidated-push-report-yellow";
                        break;
                    }

                    if (scoreValue >= 65)
                    {
                        returnClass = " consolidated-push-report-orange";
                        break;
                    }

                    //otherwise
                    returnClass = " consolidated-push-report-red";
                    break;
            }


            return returnClass;

        }

        public static ConsolidatedPush.Profile[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ConsolidatedPush.Profile[] theList = null;
            int counter = 0;
            string localFunction = "ConsolidatedPush.AffectedByStation";
            try
            {
                data.StoredProcedure = "Consolidated_PushReport_Process";
                data.AddParam("@type", "consolidate-pushreport-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new ConsolidatedPush.Profile[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ConsolidatedPush.Profile();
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
        public class Tests
        {
            public int ProjectID = 0;
             public string StationCalls = "";
             public string TestDate = null;
             public string TestName = "";
             public string TabName = "";
             public string TestType = "";

            public ConsolidatedPush.Data[] SongData = null;

            public Tests() { }

            public void RankData()
            {
                this.RankField("UNF");
                this.RankField("NEG");
                this.RankField("DDL");
                this.RankField("NOP");
                this.RankField("LIK");
                this.RankField("FAV");
                this.RankField("POP");
                this.RankField("PTL");
                this.RankField("POP2");

                this.RankField("CoreUNF");
                this.RankField("CoreNEG");
                this.RankField("CoreDDL");
                this.RankField("CoreNOP");
                this.RankField("CoreLIK");
                this.RankField("CoreFAV");
                this.RankField("CorePOP");
                this.RankField("CorePTL");
                this.RankField("CorePOP2");
            }
            public void SortOrder(ConsolidatedPush.Profile profile)
            {
                int fieldID = 0;

                //don't sort
                if (this.TestType == "roll-up")
                {
                    this.SongData = this.SongData.OrderBy(a => a.ArtistName).ThenBy(a => a.SongTitle).ThenBy(a => a.TestDate).ToList().ToArray();
                    return;
                }
                //find the sort field
                for (int counter = 0; counter < profile.Fields.Length; counter++)
                {
                    if (profile.Fields[counter].SortOrder == 1)
                    {
                        fieldID = profile.Fields[counter].FieldID;
                        break;
                    }
                }

                if (fieldID == 0)
                {
                    fieldID = 13; //POP

                }

                try
                {
                    switch (fieldID)
                    {
                        case 1: //station
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.StationName.CompareTo(y.StationName); });
                            break;
                        case 2: //market
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.MarketName.CompareTo(y.MarketName); });
                            break;
                        case 3: //format
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.Format.CompareTo(y.Format); });
                            break;
                        case 4: //test date
                     //       Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.TestDate.ToString().CompareTo(y.TestDate.ToString()); });
                            break;
                        case 5: //artist
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.ArtistName.CompareTo(y.ArtistName); });
                            break;
                        case 6: //title
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.SongTitle.CompareTo(y.SongTitle); });
                            break;
                        case 7: //UNF
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.UNF.CompareTo(y.UNF); });
                            Array.Reverse(this.SongData);
                            break;
                        case 8: //NEG
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NEG.CompareTo(y.NEG); });
                            Array.Reverse(this.SongData);
                            break;
                        case 9: //DDL
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.DDL.CompareTo(y.DDL); });
                            Array.Reverse(this.SongData);
                            break;
                        case 10: //NOP
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NOP.CompareTo(y.NOP); });
                            Array.Reverse(this.SongData);
                            break;
                        case 11: //LIK
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.LIK.CompareTo(y.LIK); });
                            Array.Reverse(this.SongData);
                            break;
                        case 12: //FAV
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.FAV.CompareTo(y.FAV); });
                            Array.Reverse(this.SongData);
                            break;
                        case 13: //POP
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.POP.CompareTo(y.POP); });
                            Array.Reverse(this.SongData);
                            break;
                        case 14: //PTL
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.PTL.CompareTo(y.PTL); });
                            Array.Reverse(this.SongData);
                            break;
                        case 16: //sation spins
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.StationSpinsAllDay.CompareTo(y.StationSpinsAllDay); });
                            Array.Reverse(this.SongData);
                            break;
                        case 18: //market spins
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.TestDateMarketSpinsAllDay.CompareTo(y.TestDateMarketSpinsAllDay); });
                            Array.Reverse(this.SongData);
                            break;
                        case 19: //# of tests
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NumTests.CompareTo(y.NumTests); });
                            Array.Reverse(this.SongData);
                            break;
                        case 20: //# of stations
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NumStations.CompareTo(y.NumStations); });
                            Array.Reverse(this.SongData);
                            break;
                        case 21: //year
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.SongYear.CompareTo(y.SongYear); });
                            break;
                        case 22: //UNF Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.UNFRank.CompareTo(y.UNFRank); });
                            break;
                        case 23: //NEG Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NEGRank.CompareTo(y.NEGRank); });
                            break;
                        case 24: //DDL Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.DDLRank.CompareTo(y.DDLRank); });
                            break;
                        case 25: //NOP Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.NOPRank.CompareTo(y.NOPRank); });
                            break;
                        case 26: //LIK Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.LIKRank.CompareTo(y.LIKRank); });
                            break;
                        case 27: //FAV Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.FAVRank.CompareTo(y.FAVRank); });
                            break;
                        case 28: //POP Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.POPRank.CompareTo(y.POPRank); });
                            break;
                        case 29: //PTL Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.PTLRank.CompareTo(y.PTLRank); });
                            break;
                        case 30: //Core UNF
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreUNF.CompareTo(y.CoreUNF); });
                            Array.Reverse(this.SongData);
                            break;
                        case 31: //Core NEG
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreNEG.CompareTo(y.CoreNEG); });
                            Array.Reverse(this.SongData);
                            break;
                        case 32: //Core DDL
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreDDL.CompareTo(y.CoreDDL); });
                            Array.Reverse(this.SongData);
                            break;
                        case 33: //Core NOP
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreNOP.CompareTo(y.CoreNOP); });
                            Array.Reverse(this.SongData);
                            break;
                        case 34: //Core LIK
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreLIK.CompareTo(y.CoreLIK); });
                            Array.Reverse(this.SongData);
                            break;
                        case 35: //Core FAV
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreFAV.CompareTo(y.CoreFAV); });
                            Array.Reverse(this.SongData);
                            break;
                        case 36: //Core POP
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePOP.CompareTo(y.CorePOP); });
                            Array.Reverse(this.SongData);
                            break;
                        case 37: //Core PTL
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePTL.CompareTo(y.CorePTL); });
                            Array.Reverse(this.SongData);
                            break;
                        case 38: //Core UNF Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreUNFRank.CompareTo(y.CoreUNFRank); });
                            break;
                        case 39: //Core NEG Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreNEGRank.CompareTo(y.CoreNEGRank); });
                            break;
                        case 40: //Core DDL Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreDDLRank.CompareTo(y.CoreDDLRank); });
                            break;
                        case 41: //Core NOP Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreNOPRank.CompareTo(y.CoreNOPRank); });
                            break;
                        case 42: //Core LIK Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreLIKRank.CompareTo(y.CoreLIKRank); });
                            break;
                        case 43: //Core FAV Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CoreFAVRank.CompareTo(y.CoreFAVRank); });
                            break;
                        case 44: //Core POP Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePOPRank.CompareTo(y.CorePOPRank); });
                            break;
                        case 45: //Core PTL Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePTLRank.CompareTo(y.CorePTLRank); });
                            break;
                        case 50: //POP2
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.POP2.CompareTo(y.POP2); });
                            Array.Reverse(this.SongData);
                            break;
                        case 51: //POP2 Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.POP2Rank.CompareTo(y.POP2Rank); });
                            break;
                        case 52: //CORE POP2
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePOP2.CompareTo(y.CorePOP2); });
                            Array.Reverse(this.SongData);
                            break;
                        case 53: //CORE POP2 Rank
                            Array.Sort(this.SongData, delegate (ConsolidatedPush.Data x, ConsolidatedPush.Data y) { return x.CorePOP2Rank.CompareTo(y.CorePOP2Rank); });
                            break;
                    }
                }
              catch
                {

                }
                return;
            }
            public void RankField(string fieldToSort)
            {
                int[] values = new int[this.SongData.Length];

                for (int counter = 0; counter < this.SongData.Length; counter++)
                {
                    ConsolidatedPush.Data currentRecord = this.SongData[counter];

                    switch (fieldToSort)
                    {
                        case "UNF":
                            values[counter] = currentRecord.UNF;
                            break;
                        case "NEG":
                            values[counter] = currentRecord.NEG;
                            break;
                        case "DDL":
                            values[counter] = currentRecord.DDL;
                            break;
                        case "NOP":
                            values[counter] = currentRecord.NOP;
                            break;
                        case "LIK":
                            values[counter] = currentRecord.LIK;
                            break;
                        case "FAV":
                            values[counter] = currentRecord.FAV;
                            break;
                        case "POP":
                            values[counter] = currentRecord.POP;
                            break;
                        case "PTL":
                            values[counter] = currentRecord.PTL;
                            break;
                        case "CoreUNF":
                            values[counter] = currentRecord.CoreUNF;
                            break;
                        case "CoreNEG":
                            values[counter] = currentRecord.CoreNEG;
                            break;
                        case "CoreDDL":
                            values[counter] = currentRecord.CoreDDL;
                            break;
                        case "CoreNOP":
                            values[counter] = currentRecord.CoreNOP;
                            break;
                        case "CoreLIK":
                            values[counter] = currentRecord.CoreLIK;
                            break;
                        case "CoreFAV":
                            values[counter] = currentRecord.CoreFAV;
                            break;
                        case "CorePOP":
                            values[counter] = currentRecord.CorePOP;
                            break;
                        case "CorePTL":
                            values[counter] = currentRecord.CorePTL;
                            break;
                        case "POP2":
                            values[counter] = currentRecord.POP2;
                            break;
                        case "CorePOP2":
                            values[counter] = currentRecord.CorePOP2;
                            break;
                    }
                }

                int rankCounter = 0;
                int currentRank = 0;
                Array.Sort(values);
                Array.Reverse(values);

                for (int arrayCounter = 0; arrayCounter < values.Length; arrayCounter++)
                {
                    int rankValue = values[arrayCounter];
                    rankCounter++;

                    if (rankValue != currentRank)
                    {
                        #region
                        for (int counter = 0; counter < this.SongData.Length; counter++)
                        {
                            ConsolidatedPush.Data currentRecord = this.SongData[counter];
                            switch (fieldToSort)
                            {
                                case "UNF":
                                    if (rankValue == currentRecord.UNF)
                                    {
                                        currentRecord.UNFRank = rankCounter;
                                    }
                                    break;
                                case "NEG":
                                    if (rankValue == currentRecord.NEG)
                                    {
                                        currentRecord.NEGRank = rankCounter;
                                    }
                                    break;
                                case "DDL":
                                    if (rankValue == currentRecord.DDL)
                                    {
                                        currentRecord.DDLRank = rankCounter;
                                    }
                                    break;
                                case "NOP":
                                    if (rankValue == currentRecord.NOP)
                                    {
                                        currentRecord.NOPRank = rankCounter;
                                    }
                                    break;
                                case "LIK":
                                    if (rankValue == currentRecord.LIK)
                                    {
                                        currentRecord.LIKRank = rankCounter;
                                    }
                                    break;
                                case "FAV":
                                    if (rankValue == currentRecord.FAV)
                                    {
                                        currentRecord.FAVRank = rankCounter;
                                    }
                                    break;
                                case "POP":
                                    if (rankValue == currentRecord.POP)
                                    {
                                        currentRecord.POPRank = rankCounter;
                                    }
                                    break;
                                case "PTL":
                                    if (rankValue == currentRecord.PTL)
                                    {
                                        currentRecord.PTLRank = rankCounter;
                                    }
                                    break;
                                case "CoreUNF":
                                    if (rankValue == currentRecord.CoreUNF)
                                    {
                                        currentRecord.CoreUNFRank = rankCounter;
                                    }
                                    break;
                                case "CoreNEG":
                                    if (rankValue == currentRecord.CoreNEG)
                                    {
                                        currentRecord.CoreNEGRank = rankCounter;
                                    }
                                    break;
                                case "CoreDDL":
                                    if (rankValue == currentRecord.CoreDDL)
                                    {
                                        currentRecord.CoreDDLRank = rankCounter;
                                    }
                                    break;
                                case "CoreNOP":
                                    if (rankValue == currentRecord.CoreNOP)
                                    {
                                        currentRecord.CoreNOPRank = rankCounter;
                                    }
                                    break;
                                case "CoreLIK":
                                    if (rankValue == currentRecord.CoreLIK)
                                    {
                                        currentRecord.CoreLIKRank = rankCounter;
                                    }
                                    break;
                                case "CoreFAV":
                                    if (rankValue == currentRecord.CoreFAV)
                                    {
                                        currentRecord.CoreFAVRank = rankCounter;
                                    }
                                    break;
                                case "CorePOP":
                                    if (rankValue == currentRecord.CorePOP)
                                    {
                                        currentRecord.CorePOPRank = rankCounter;
                                    }
                                    break;
                                case "CorePTL":
                                    if (rankValue == currentRecord.CorePTL)
                                    {
                                        currentRecord.CorePTLRank = rankCounter;
                                    }
                                    break;
                                case "POP2":
                                    if (rankValue == currentRecord.POP2)
                                    {
                                        currentRecord.POP2Rank = rankCounter;
                                    }
                                    break;
                                case "CorePOP2":
                                    if (rankValue == currentRecord.CorePOP2)
                                    {
                                        currentRecord.CorePOP2Rank = rankCounter;
                                    }
                                    break;
                            }//switch
                        }//counter
                        #endregion
                    } //rankValue

                    currentRank = rankValue;

                }


                return;


            }
        }
        public class HiddenTests
        {
            public int ProfileTestID = 0;
            public int ProfileID = 0;
            public int ProjectID = 0;
             public string Description = "";

            public HiddenTests() { }

            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.ProfileTestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileTestID", function));
                    this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.Description = DatabaseConnect.DataRowField(row, "Description", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.HiddenTests.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public class Songs
        {
            public int SongID = 0;
        }
        public class ProfileSongs
        {
            public int ProfileSongID = 0;
            public int ProfileID = 0;
            public int CMMSongID = 0;
            public string ArtistName = "";
             public string SongTitle = "";
             public string RecordLabel = "";
             public string GRC = "";

            public ProfileSongs()
            {
            }

            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.ProfileSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileSongID", function));
                    this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                    this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                    this.RecordLabel = DatabaseConnect.DataRowField(row, "RecordLabel", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.ProfileSongs.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }


        }
        public class Fields
        {
            

            public int FieldID = 0;
            public string FieldName = "";
            public bool DefaultField = false;

            public Fields() { }

            public static Fields[] LoadFields(int profileID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Fields[] theList = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-load-fields");
                    data.AddParam("@ProfileID", profileID);
                    dt = data.GetData(true, "ConsolidatedPus.LoadFields");
                    theList = new Fields[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        Fields tempField = new Fields();
                        tempField.LoadRecord(row, "LoadFields");
                        theList[rowCounter] = tempField;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.LoadFields", Functions.WebsiteRootLocation());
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
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                    this.FieldName = DatabaseConnect.DataRowField(row, "FieldName", function);
                    this.DefaultField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultField", function));


                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedRollUpFields.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public class Profile
        {

            private int MasterTableID = 85;
            

            public int ProfileID = 0;
            public int PersonnelID = 0;
             public string ProfileName = "";
            public int DeliveryMethodType = 0;
             public string DateAdded = null;
             public string DateLastModified = null;
            public int TestRangeType = 1;
            public int TimeFrameType = 1;
            public int StationFormatType = 1;
            public int ShowFieldType = 1;
            public bool Monday = false;
            public bool Tuesday = false;
            public bool Wednesday = false;
            public bool Thursday = false;
            public bool Friday = false;
            public bool Saturday = false;
            public bool Sunday = false;
             public string StartDate = Functions.cmm_cstr(Functions.cmm_firstDayOfMonth(Functions.Today()));
             public string EndDate = Functions.cmm_cstr(Functions.Today());
            public int NumWeeks = 3;
            public int NumTests = 3;
            public bool TempProfile = false;
            public bool DefaultProfile = false;
            public bool SendExcel = false;
            public bool GuyColoring = false;
            public int RecursCount = 1;
            public int DayOfMonth = 1;
             public string DateLastSent = null;
            public Boolean DontShowMessage = false;
            public int ProjectTypeID = 1;       //1=Callout, 2=OMT Types

             public string DateLastSentMonday = null;
             public string DateLastSentTuesday = null;
             public string DateLastSentWednesday = null;
             public string DateLastSentThursday = null;
             public string DateLastSentFriday = null;
             public string DateLastSentSaturday = null;
             public string DateLastSentSunday = null;

            public ProfileFields[] Fields = null;
            public ProfileStations[] Stations = null;
            public ProfileStations[] Formats = null;
            public ProfileSongs[] Songs = null;
            public HiddenTests[] HiddenTests = null;

            public Profile() { }
            public Profile(int profileID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-information");
                    data.AddParam("@ProfileID", profileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "ConsolidatedPush.Profile()");

                        break;
                    }
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("ConsolidatedPush.Profile()", Functions.WebsiteRootLocation());
                    log.AddNote("ProfileID", profileID);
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
                    this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.ProfileName = DatabaseConnect.DataRowField(row, "ProfileName", function);
                    this.DeliveryMethodType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DeliveryMethodType", function));
                    this.DateAdded = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAdded", function));
                    this.DateLastModified = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastModified", function));
                    this.TestRangeType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestRangeType", function));
                    this.TimeFrameType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeFrameType", function));
                    this.ShowFieldType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowFieldType", function));
                    this.StationFormatType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationFormatType", function));
                    this.Monday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Monday", function));
                    this.Tuesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Tuesday", function));
                    this.Wednesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Wednesday", function));
                    this.Thursday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Thursday", function));
                    this.Friday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Friday", function));
                    this.Saturday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Saturday", function));
                    this.Sunday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Sunday", function));
                    this.StartDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "StartDate", function));
                    this.EndDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "EndDate", function));
                    this.NumWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumWeeks", function));
                    this.NumTests = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTests", function));
                    this.TempProfile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TempProfile", function));
                    this.DefaultProfile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultProfile", function));
                    this.SendExcel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendExcel", function));
                    this.GuyColoring = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GuyColoring", function));
                    this.RecursCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecursCount", function));
                    this.DayOfMonth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayOfMonth", function));
                    this.DateLastSent = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSent", function));
                    this.DontShowMessage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowMessage", function));
                    this.DateLastSentMonday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentMonday", function));
                    this.DateLastSentTuesday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentTuesday", function));
                    this.DateLastSentWednesday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentWednesday", function));
                    this.DateLastSentThursday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentThursday", function));
                    this.DateLastSentFriday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentFriday", function));
                    this.DateLastSentSaturday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentSaturday", function));
                    this.DateLastSentSunday = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateLastSentSunday", function));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));


                    if (string.IsNullOrEmpty(Functions.cmm_date(this.StartDate)))
                    {
                        this.StartDate = Functions.cmm_cstr(Functions.cmm_firstDayOfMonth(Functions.Today()));
                    }

                    if (string.IsNullOrEmpty(Functions.cmm_date(this.EndDate)))
                    {
                        this.EndDate = Functions.cmm_cstr(Functions.Today());
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static DropDownData[] ProfileDropDownList(int personnelID = 0, int profileID = 0)
            {
                if (personnelID == 0)
                {
                    personnelID = Functions.cmm_cint(Functions.FormData("PersonnelID"));
                }

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                DropDownData[] theList = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-list");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@ProfileID", profileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.ProfileList");
                    theList = new DropDownData[dt.Rows.Count + 1];

                    theList[rowCounter] = new DropDownData();
                    theList[rowCounter].DropDownValue = "0";
                    theList[rowCounter].DropDownDescription = "-- Select a Report --";
                    rowCounter++;

                    foreach (DataRow row in dt.Rows)
                    {
                        Profile tempProfile = new Profile();
                        tempProfile.LoadRecord(row, "ProfileList");

                        theList[rowCounter] = new DropDownData();
                        theList[rowCounter].DropDownValue = tempProfile.ProfileID.ToString();
                        theList[rowCounter].DropDownDescription = tempProfile.ProfileName;
                        if (tempProfile.DefaultProfile)
                        {
                            theList[rowCounter].DefaultValue = true;
                        }
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ProfileList", Functions.WebsiteRootLocation());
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
            public static Profile[] ProfileList(int personnelID = 0)
            {
                if (personnelID == 0)
                {
                    personnelID = Functions.cmm_cint(Functions.FormData("PersonnelID"));
                }

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Profile[] theList = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-list");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.ProfileList");
                    theList = new Profile[dt.Rows.Count];


                    foreach (DataRow row in dt.Rows)
                    {
                        Profile tempProfile = new Profile();
                        tempProfile.LoadRecord(row, "ProfileList");
                        theList[rowCounter] = tempProfile;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ProfileList", Functions.WebsiteRootLocation());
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
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField( this.MasterTableID, fieldName, this.ProfileID, fieldValue, trackChanges);
            }
            public static void Update(int profileID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                Profile profile = new Profile(profileID);
                profile.Update(fieldName, fieldValue, trackChanges);
            }
             public string Get(string fieldName)
            {
                return Profile.Get(this.ProfileID, fieldName);
            }
            public static string Get(int profileID, string fieldName)
            {
                Profile temp = new Profile();

                return CMM.Data.GetData(temp.MasterTableID, fieldName, profileID);
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add");
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    this.ProfileID = data.NewID();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void Remove()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.Remove", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void Remove(int profileID)
            {
                Profile profile = new Profile(profileID);
                profile.Remove();

            }
            public static void RemoveTempProfiles(int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-temp-profiles");
                    data.AddParam("@PersonnelID", personnelID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.RemoveTempProfiles", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void ResetDefaultProfiles(int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-reset-default");
                    data.AddParam("@PersonnelID", personnelID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ResetDefaultProfiles", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

            }
            public static void MakeDefaultProfile(int personnelID, int profileID)
            {
                int setDefaultProfile = 1;

                Profile profile = new Profile(profileID);
                if (profile.DefaultProfile)
                {
                    setDefaultProfile = 0;
                }

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-make-default");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@SetDefaultProfile", setDefaultProfile);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.MakeDefaultProfile", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

            }
            public void AddStationFormat(int stationID, int formatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add-station-format");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@FormatID", formatID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.AddStationFormat", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void RemoveStationFormat(int stationID, int formatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-station-format");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@FormatID", formatID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.RemoveStationFormat", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void RemoveStationFormatAll()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-station-format-all");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.RemoveStationFormat", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void TestsRemoveAll()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-test");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestsRemoveAll", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                //now update the reorder
                this.FieldReOrder();
            }
            public void TestAdd(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add-test");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@ProjectID", projectID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAdd", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

            }
            public void TestAddByStationByDate()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-append-test-by-station-by-date");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@StartDate", Functions.cmm_date(this.StartDate));
                    data.AddParam("@EndDate", Functions.cmm_date(this.EndDate));
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByStationByDate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void TestAddByFormatByDate()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-append-test-by-format-by-date");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@StartDate", Functions.cmm_date(this.StartDate));
                    data.AddParam("@EndDate", Functions.cmm_date(this.EndDate));
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByFormatByDate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void TestAddByStationByTests()
            {
                //we want to find all the test sorted by descending order
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-get-tests-by-station");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.TestAddByStationByTests");
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByStationByTests", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }


                //loop through each record
                int currentStationID = 0;
                int recordsAdded = 0;
                foreach (DataRow row in dt.Rows)
                {
                    int tempStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "TestAddByStationByTests"));
                    int projectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "TestAddByStationByTests"));
                    if (tempStationID != currentStationID)
                    {
                        //reset this
                        recordsAdded = 0;
                    }

                    if (recordsAdded < this.NumTests)
                    {

                        this.TestAdd(projectID);
                        recordsAdded++;
                    }

                    //reset
                    currentStationID = tempStationID;
                }
            }
            public void TestAddByFormatByTests()
            {
                //we want to find all the test sorted by descending order
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-get-tests-by-format");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.TestAddByFormatByTests");
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByFormatByTests", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }


                //loop through each record
                int currentStationID = 0;
                int recordsAdded = 0;
                foreach (DataRow row in dt.Rows)
                {
                    int tempStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "TestAddByFormatByTests"));
                    int projectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "TestAddByFormatByTests"));
                    if (tempStationID != currentStationID)
                    {
                        //reset this
                        recordsAdded = 0;
                    }

                    if (recordsAdded < this.NumTests)
                    {

                        this.TestAdd(projectID);
                        recordsAdded++;
                    }

                    //reset
                    currentStationID = tempStationID;
                }
            }
            public void TestAddByStationByWeeks()
            {
                //we want to find all the test sorted by descending order
                DatabaseConnect data = new DatabaseConnect();

                //get mondays date
                string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
                DateTime dtMonday;
                DateTime newDate;
                bool isDate = false;
                double numDays = 0;

                numDays = this.NumWeeks * -7;

                isDate = DateTime.TryParse(mondaysDate, out dtMonday);
                newDate = dtMonday.AddDays(numDays);

                try
                {
                 
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-append-test-by-station-by-date");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@StartDate", Functions.cmm_date(newDate));
                    data.AddParam("@EndDate", mondaysDate);
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByStationByWeeks", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }


            }
            public void TestAddByFormatByWeeks()
            {
                //we want to find all the test sorted by descending order
                DatabaseConnect data = new DatabaseConnect();

                //get mondays date
                string mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
                DateTime dtMonday;
                DateTime newDate;
                bool isDate = false;
                double numDays = 0;

                numDays = this.NumWeeks * -7;

                isDate = DateTime.TryParse(mondaysDate, out dtMonday);
                newDate = dtMonday.AddDays(numDays);

                try
                {
                 
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-append-test-by-format-by-date");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@StartDate", Functions.cmm_date(newDate));
                    data.AddParam("@EndDate", mondaysDate);
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestAddByStationByWeeks", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }


            }
            public void FieldAdd(int fieldID, int showOrder, int sortOrder)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add-field");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@FieldID", fieldID);
                    data.AddParam("@ShowOrder", showOrder);
                    data.AddParam("@SortOrder", sortOrder);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.FieldAdd", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                //now update the reorder
                this.FieldReOrder();
            }
            public void FieldRemove(int fieldID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-field");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@FieldID", fieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.FieldRemove", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                //now update the reorder
                this.FieldReOrder();
            }
            public void SongAdd(int songID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add-song");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@SongID", songID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.SongAdd", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void SongRemove(int songID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-song");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@SongID", songID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.SongRemove", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void TestHideAdd(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-add-hiddentest");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@ProjectID", projectID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.SongAdd", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void TestHideRemove(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-remove-hiddentest");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.AddParam("@ProjectID", projectID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.TestHideRemove", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }

        
            public void FieldReOrder()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-reorder-field");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.FieldReOrder", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void LoadStations()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-stations");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadStations");
                    this.Stations = new ConsolidatedPush.Profile.ProfileStations[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        ConsolidatedPush.Profile.ProfileStations tempStation = new ConsolidatedPush.Profile.ProfileStations();
                        tempStation.LoadRecord(row, "LoadStations", "station");
                        this.Stations[rowCounter] = tempStation;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadStations", Functions.WebsiteRootLocation());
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
            public void LoadFormats()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-formats");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadFormats");
                    this.Formats = new ConsolidatedPush.Profile.ProfileStations[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        ConsolidatedPush.Profile.ProfileStations tempFormat = new ConsolidatedPush.Profile.ProfileStations();
                        tempFormat.LoadRecord(row, "LoadFormats", "format");
                        this.Formats[rowCounter] = tempFormat;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadFormats", Functions.WebsiteRootLocation());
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
            public void LoadFieldsProfile()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-fields");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadFields");
                    this.Fields = new ConsolidatedPush.Profile.ProfileFields[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        ConsolidatedPush.Profile.ProfileFields tempField = new ConsolidatedPush.Profile.ProfileFields();
                        tempField.LoadRecord(row, "LoadFields");
                        this.Fields[rowCounter] = tempField;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadFields", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

                //if no fields are selected, then we want to load the 
                //default fields
                if (this.Fields.Length == 0)
                {
                    this.LoadDefaultFields();
                }
            }
            public void LoadHiddenTestsProfile()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-hidden-tests");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadHiddenTestsProfile");
                    this.HiddenTests = new CMM.ConsolidatedPush.HiddenTests[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        CMM.ConsolidatedPush.HiddenTests tempTests = new CMM.ConsolidatedPush.HiddenTests();
                        tempTests.LoadRecord(row, "LoadHiddenTestsProfile");
                        this.HiddenTests[rowCounter] = tempTests;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadSongsProfile", Functions.WebsiteRootLocation());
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
            public void LoadSongsProfile()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-songs");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadSongsProfile");
                    this.Songs = new CMM.ConsolidatedPush.ProfileSongs[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        CMM.ConsolidatedPush.ProfileSongs tempSong = new CMM.ConsolidatedPush.ProfileSongs();
                        tempSong.LoadRecord(row, "LoadFields");
                        this.Songs[rowCounter] = tempSong;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadSongsProfile", Functions.WebsiteRootLocation());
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
            public void LoadFieldsAvailable()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-fields");
                    data.AddParam("@ProfileID", this.ProfileID);
                    dt = data.GetData(true, "ConsolidatedPush.Profile.LoadFields");
                    this.Fields = new ConsolidatedPush.Profile.ProfileFields[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        ConsolidatedPush.Profile.ProfileFields tempField = new ConsolidatedPush.Profile.ProfileFields();
                        tempField.LoadRecord(row, "LoadFields");
                        this.Fields[rowCounter] = tempField;
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadFields", Functions.WebsiteRootLocation());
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
            public static void ProfileRemoveSong(int profileID, int songID)
            {
                Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.SongRemove(songID);
            }
            public static void ProfileAddSong(int profileID, int songID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.SongAdd(songID);
            }
            public static void ProfileAddHiddenTest(int profileID, int projectID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.TestHideAdd(projectID);
            }
            public static void ProfileRemoveHiddenTest(int profileID, int projectID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.TestHideRemove(projectID);
            }
            public static void MarkeDefaultSortField(int profileID, int fieldID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-field-mark-default-sort");
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@FieldID", fieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.MarkeDefaultSortField", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void ProfileRemoveField(int profileID, int fieldID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.FieldRemove(fieldID);
            }
            public static void ProfileAddField(int profileID, int fieldID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);
                profile.FieldAdd(fieldID, 99, 0);
            }

            public static void ProfileMoveField(int profileID, int fieldID, int order)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-field-move");
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@FieldID", fieldID);
                    data.AddParam("@ShowOrder", order);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ProfileMoveField", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }

            public static void ProfileMoveFieldUp(int profileID, int fieldID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-field-move-up");
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@FieldID", fieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ProfileMoveFieldUp", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                //now update the reorder
                profile.FieldReOrder();
            }
            public static void ProfileMovieFieldDown(int profileID, int fieldID)
            {
                CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-field-move-down");
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@FieldID", fieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.ProfileMoveFieldDown", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                //now update the reorder
                profile.FieldReOrder();
            }
            public void LoadDefaultFields()
            {

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-default-fields");
                    data.AddParam("@ProfileID", this.ProfileID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadDefaultFields", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                this.FieldReOrder();

            }
            public static string UpdateProfile()
            {
                int personnelID = Functions.cmm_cint(Functions.FormData("UserID"));
                string startDate = "";
                string endDate = "";
                int numTests = 0;
                int numWeeks = 0;
                string stationList = "";
                string formatList = "";
                string fieldList = "";
                int profileID = Functions.cmm_cint(Functions.FormData("ProfileID"));
                string profileName = Functions.FormData("ProfileName");
                bool saveProfile = Functions.cmm_cbool(Functions.FormData("SaveProfile"));
                bool defaultProfile = Functions.cmm_cbool(Functions.FormData("DefaultProfile"));
                int projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));

                if (personnelID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Can't get a user id");
                }

                int testRangeType = Functions.cmm_cint(Functions.FormData("TestRangeType"));
                switch (testRangeType)
                {
                    case 1: //date range
                        startDate = Functions.cmm_date(Functions.FormData("StartDate"));
                        endDate = Functions.cmm_date(Functions.FormData("EndDate"));

                        if (string.IsNullOrEmpty(startDate))
                        {
                            return CMM.JSON.jsonWrite(false, "Please enter a valid Start Date");
                        }

                        if (string.IsNullOrEmpty(endDate))
                        {
                            return CMM.JSON.jsonWrite(false, "Please enter a valid End Date");
                        }
                        break;
                    case 2: //# tests
                        numTests = Functions.cmm_cint(Functions.FormData("NumTests"));
                        if (numTests == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Please enter a # higher than 0 for the # of Tests");
                        }
                        break;
                    case 3: //# weeks
                        numWeeks = Functions.cmm_cint(Functions.FormData("NumWeeks"));
                        if (numWeeks == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Please enter a # higher than 0 for the # of Weeks");
                        }
                        break;
                    default:
                        return CMM.JSON.jsonWrite(false, "Please select a Test Date Option");

                }

                int stationFormatType = Functions.cmm_cint(Functions.FormData("StationFormatType"));
               
                    switch (stationFormatType)
                    {
                        case 1: //station
                            stationList = Functions.FormData("StationID");
                            if (string.IsNullOrEmpty(stationList))
                            {
                                return CMM.JSON.jsonWrite(false, "You need to select at least one station");
                            }
                            break;
                        case 2://format
                            formatList = Functions.FormData("FormatID");
                            if (string.IsNullOrEmpty(formatList))
                            {
                                return CMM.JSON.jsonWrite(false, "You need to select at least one format");
                            }
                            break;
                        default:
                            return CMM.JSON.jsonWrite(false, "Please select if you would like to filter by station or format");
                    }
               
               


               



                //now create a new one

                ConsolidatedPush.Profile profile = new ConsolidatedPush.Profile();

                profile = new ConsolidatedPush.Profile(profileID);

                if (saveProfile)
                {
                    if (defaultProfile)
                    {
                        CMM.ConsolidatedPush.Profile.MakeDefaultProfile(personnelID, profile.ProfileID);
                    }
                    else
                    {
                        profile.Update("DefaultProfile", 0);
                    }

                    profile.Update("TempProfile", 0);
                }

                if ((string.IsNullOrEmpty(profileName)) | (profileName == "Temporary Report"))
                {
                    if (saveProfile)
                    {
                        return CMM.JSON.jsonWrite(false, "Please enter a profile name");
                    }
                    else
                    {
                        profileName = "Temporary Report";
                    }
                }

                profile.Update("TestRangeType", testRangeType);
                profile.Update("ProfileName", profileName);
                switch (testRangeType)
                {
                    case 1: //date range
                        profile.Update("StartDate", startDate);
                        profile.Update("EndDate", endDate);
                        profile.Update("NumTests", 0);
                        profile.Update("NumWeeks", 0);
                        break;
                    case 2: //# tests
                        profile.Update("NumTests", numTests);
                        break;
                    case 3: //# weeks
                        profile.Update("NumWeeks", numWeeks);
                        break;
                }

                profile.Update("StationFormatType", stationFormatType);
                profile.RemoveStationFormatAll();
                switch (stationFormatType)
                {
                    case 1: //station
                        string[] stationArray = Functions.Split(stationList);
                        for (int counter = 0; counter < stationArray.Length; counter++)
                        {
                            int tempStationID = Functions.cmm_cint(stationArray[counter]);
                            if (tempStationID > 0)
                            {
                                profile.AddStationFormat(tempStationID, 0);
                            }
                        }
                        break;
                    case 2://format
                        string[] formatArray = Functions.Split(formatList);
                        for (int counter = 0; counter < formatArray.Length; counter++)
                        {
                            int tempFormatID = Functions.cmm_cint(formatArray[counter]);
                            if (tempFormatID > 0)
                            {
                                profile.AddStationFormat(0, tempFormatID);
                            }
                        }
                        break;
                }

                        int formSortOrder = Functions.cmm_cint(Functions.FormData("SortOrder"));

                        string[] fieldArray = Functions.Split(fieldList);
                        for (int counter = 0; counter < fieldArray.Length; counter++)
                        {
                            int tempFieldID = Functions.cmm_cint(fieldArray[counter]);
                            if (tempFieldID > 0)
                            {
                                int showOrder = Functions.cmm_cint(Functions.FormData("ShowOrder_" + tempFieldID));
                                if (showOrder == 0)
                                {
                                    showOrder = 99;
                                }

                                int sortOrder = 0;
                                if (formSortOrder == tempFieldID)
                                {
                                    sortOrder = 1;
                                }
                                profile.FieldAdd(tempFieldID, showOrder, sortOrder);
                            }
                        
                }

                int timeFrameType = Functions.cmm_cint(Functions.FormData("TimeFrameType"));
                if (timeFrameType == 0)
                {
                    timeFrameType = 1;
                }
                profile.Update("TimeFrameType", timeFrameType);
                profile.Update("RecursCount", Functions.cmm_cint(Functions.FormData("RecursCount")));
                profile.Update("DayOfMonth", Functions.cmm_cint(Functions.FormData("DayOfMonth")));
                switch (timeFrameType)
                {
                    case 1: //no delv
                    case 2: //test posted
                        profile.Update("Monday", 0);
                        profile.Update("Tuesday", 0);
                        profile.Update("Wednesday", 0);
                        profile.Update("Thursday", 0);
                        profile.Update("Friday", 0);
                        profile.Update("Saturday", 0);
                        profile.Update("Sunday", 0);
                        break;
                    case 3://daily
                        profile.Update("Monday", Functions.cmm_cint(Functions.FormData("Monday")));
                        profile.Update("Tuesday", Functions.cmm_cint(Functions.FormData("Tuesday")));
                        profile.Update("Wednesday", Functions.cmm_cint(Functions.FormData("Wednesday")));
                        profile.Update("Thursday", Functions.cmm_cint(Functions.FormData("Thursday")));
                        profile.Update("Friday", Functions.cmm_cint(Functions.FormData("Friday")));
                        profile.Update("Saturday", Functions.cmm_cint(Functions.FormData("Saturday")));
                        profile.Update("Sunday", Functions.cmm_cint(Functions.FormData("Sunday")));
                        break;
                }

                profile.Update("GuyColoring", Functions.cmm_cint(Functions.FormData("GuyColoring")));
                profile.Update("ProjectTypeID", projectTypeID);

                return CMM.JSON.jsonWrite(true, profile.ProfileID.ToString());




            }
            public static bool StationSelected(ConsolidatedPush.Profile profile, int stationID)
            {

                for (int counter = 0; counter < profile.Stations.Length; counter++)
                {
                    if (profile.Stations[counter].StationID == stationID)
                    {
                        return true;
                    }
                }

                return false;
            }
            public static bool FormatSelected(ConsolidatedPush.Profile profile, int formatID)
            {

                for (int counter = 0; counter < profile.Formats.Length; counter++)
                {
                    if (profile.Formats[counter].FormatID == formatID)
                    {
                        return true;
                    }
                }

                return false;
            }
            public bool FieldSelected(ConsolidatedPush.Profile profile, int fieldID)
            {

                for (int counter = 0; counter < profile.Fields.Length; counter++)
                {
                    if (profile.Fields[counter].FieldID == fieldID)
                    {
                        return true;
                    }
                }

                return false;
            }
            public bool ShowColumn(ConsolidatedPush.Fields[] fieldList, int fieldID)
            {

                if (this.ShowFieldType == 1)
                {
                    for (int counter = 0; counter < fieldList.Length; counter++)
                    {
                        if (fieldList[counter].FieldID == fieldID)
                        {
                            if (fieldList[counter].DefaultField)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                    return false;
                }
                else
                {
                    for (int counter = 0; counter < this.Fields.Length; counter++)
                    {
                        if (this.Fields[counter].FieldID == fieldID)
                        {
                            return true;
                        }
                    }

                    return false;
                }

            }
            public static string SaveProfile()
            {
                int profileID = Functions.cmm_cint(Functions.FormData("ProfileID"));
                string profileName = Functions.FormData("ProfileName");
                bool defaultProfile = Functions.cmm_cbool(Functions.FormData("DefaultProfile"));
                int timeFrameType = Functions.cmm_cint(Functions.FormData("TimeFrameType"));

                if (profileID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem saving the profile");
                }

                if (string.IsNullOrEmpty(profileName))
                {
                    return CMM.JSON.jsonWrite(false, "Enter a Profile Name");
                }



                ConsolidatedPush.Profile profile = new ConsolidatedPush.Profile(profileID);

                profile.Update("TempProfile", 0);
                profile.Update("ProfileName", profileName);
                profile.Update("TimeFrameType", timeFrameType);

                if (defaultProfile)
                {
                    ConsolidatedPush.Profile.ResetDefaultProfiles(profile.PersonnelID);
                    profile.Update("DefaultProfile", 1);
                }

                return CMM.JSON.jsonWrite(true, "success");

            }
            public static string CopyProfile(int profileID, string profileName)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";
                    data.AddParam("@Type", "consolidated-pushreport-profile-copy");
                    data.AddParam("@ProfileID", profileID);
                    data.AddParam("@ProfileName", profileName);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.CopyProfile", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return "";

            }
            //****************************************************************************************************************
            //****************************************************************************************************************
            public class ProfileStations
            {
                ///  
                // private string TableName = "tConsolidatedRollUp_ProfileStations";
                //private string UniqueFieldID = "ProfileStationID";

                public int ProfileStationID = 0;
                public int ProfileID = 0;
                public int StationID = 0;
                public int FormatID = 0;

                //non-db fields
                 public string StationName = "";
                 public string MarketName = "";
                public string Format = "";

                public ProfileStations() { }


                public void LoadRecord(DataRow row, string function, string type)
                {
                    try
                    {
                        this.ProfileStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileStationID", function));
                        this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                        this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                        this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));

                        switch (type)
                        {
                            case "format":
                                this.Format = DatabaseConnect.DataRowField(row, "Format", function);
                                break;
                            case "station":
                                this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                                break;
                        }

                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("ConsolidatedPush.Profile.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }
            }
            public class ProfileFields
            {
                //  
                //   private string TableName = "ConsolidatedPush_ProfileFields";
                //   private string UniqueFieldID = "ProfileFieldID";

                public int ProfileFieldID = 0;
                public int ProfileID = 0;
                public int FieldID = 0;
                public int ShowOrder = 0;
                public int SortOrder = 0;

                //non-db 
                public string FieldName = "";

                public ProfileFields() { }
                public void LoadRecord(DataRow row, string function)
                {
                    try
                    {
                        this.ProfileFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileFieldID", function));
                        this.ProfileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProfileID", function));
                        this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                        this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                        this.SortOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortOrder", function));
                        this.FieldName = DatabaseConnect.DataRowField(row, "FieldName", function);


                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("ConsolidatedPush.ProfileFields.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }
            }
        }
        public class Data
        {
            public int CMMSongID = 0;
            public int MediabaseSongID = 0;
             public string SongTitle = "";
             public string SongYear = "";
             public string RecordLabel = "";
            public string ArtistName = "";
            public int ArtistID = 0;
             public string StationName = "";
             public string GRC = "";

            public int StationID = 0;
            public int FormatID = 0;
            public string Format = "";
            public int MarketID = 0;
             public string MarketName = "";
            public int ProjectID = 0;
             public string TestDate = null;
            public int UNF = 0; //value = 1
            public int UNFRank = 0;
            public int NEG = 0; //value = 2
            public int NEGRank = 0;
            public int DDL = 0; //value = 3
            public int DDLRank = 0;
            public int NOP = 0; //value = 4
            public int NOPRank = 0;
            public int LIK = 0; //value = 5
            public int LIKRank = 0;
            public int FAV = 0; //value = 6
            public int FAVRank = 0;
            public int POP = 0; //value = 7
            public int POPRank = 0;
            public int PTL = 0; //value = 8
            public int PTLRank = 0;
            public int CoreUNF = 0; //value = 1
            public int CoreUNFRank = 0;
            public int CoreNEG = 0; //value = 2
            public int CoreNEGRank = 0;
            public int CoreDDL = 0; //value = 3
            public int CoreDDLRank = 0;
            public int CoreNOP = 0; //value = 4
            public int CoreNOPRank = 0;
            public int CoreLIK = 0; //value = 5
            public int CoreLIKRank = 0;
            public int CoreFAV = 0; //value = 6
            public int CoreFAVRank = 0;
            public int CorePOP = 0; //value = 7
            public int CorePOPRank = 0;
            public int CorePTL = 0; //value = 8
            public int CorePTLRank = 0;

            public int POP2 = 0;
            public int POP2Rank = 0;

            public int CorePOP2 = 0;
            public int CorePOP2Rank = 0;

            public double TAA = 0;
            public int TAARank = 0;

            public double CoreTAA = 0;
            public int CoreTAARank = 0;

            //public int StationSpins = 0;
            public int TestDateMarketSpinsAllDay = 0;  
            public int TestDateStationSpinsDP1 = 0; //mid - 6am
            public int TestDateStationSpinsDP2 = 0; //6am - 10
            public int TestDateStationSpinsDP3 = 0; //10 - 3 
            public int TestDateStationSpinsDP4 = 0; //3 - 7
            public int TestDateStationSpinsDP5 = 0; //7 - mid
            public int DayTimeSpins = 0; //6am - 7 (DP2, DP3, Dp4)

            /*computed spins field*/
            public int StationSpinsAllDay = 0;
            public int StationSpins6amMid = 0;

            public bool ValidRollUp = false;

            public bool ShowSong = true;

            //non-db summary fields
            public int NumStations = 0;
            public int NumTests = 0;
            public int ShowOrder = 0;


            public Data() { }

            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                    this.RecordLabel = DatabaseConnect.DataRowField(row, "RecordLabel", function);
                    this.SongYear = DatabaseConnect.DataRowField(row, "SongYear", function);
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                    this.ArtistID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ArtistID", function));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                    this.Format = DatabaseConnect.DataRowField(row, "Format", function);
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.TestDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "TestDate", function));
                    this.TestDateMarketSpinsAllDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateMarketSpinsAllDay", function));

                    //2.11.18 - DayTiemSpins Filter
                    #region
                    this.TestDateStationSpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP1", function));
                    this.TestDateStationSpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP2", function));
                    this.TestDateStationSpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP3", function));
                    this.TestDateStationSpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP4", function));
                    this.TestDateStationSpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestDateStationSpinsDP5", function));

                    //compute spins

                    this.StationSpinsAllDay = Mediabase.ComputeSpinsAll(this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);
                    this.DayTimeSpins = Mediabase.ComputeSpins6a7p(this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);
                    this.StationSpins6amMid = Mediabase.ComputeSpins6aMid(this.TestDateStationSpinsDP1, this.TestDateStationSpinsDP2, this.TestDateStationSpinsDP3, this.TestDateStationSpinsDP4, this.TestDateStationSpinsDP5);
                    if (this.DayTimeSpins >= 75) //cghanged from 150 to 75 per lainie 5.11.18
                    {
                        this.ValidRollUp = true;
                    }
                    this.ValidRollUp = true;
                    #endregion

                    this.UNF = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreUNF", function))));
                    this.NEG = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNEG", function))));
                    this.DDL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreDDL", function))));
                    this.NOP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNOP", function))));
                    this.LIK = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreLIK", function))));
                    this.FAV = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreFAV", function))));
                    this.POP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePOP", function))));
                    this.PTL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePTL", function))));
                    this.POP2 = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Score2POP", function))));

                    this.CoreUNF = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreUNF", function))));
                    this.CoreNEG = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreNEG", function))));
                    this.CoreDDL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreDDL", function))));
                    this.CoreNOP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreNOP", function))));
                    this.CoreLIK = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreLIK", function))));
                    this.CoreFAV = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CoreFAV", function))));
                    this.CorePOP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CorePOP", function))));
                    this.CorePTL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "CorePTL", function))));
                    this.CorePOP2 = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Core2POP", function))));
                }
                catch (Exception ex)
                {
                    Log log = new Log("ConsolidatedPush.Profile.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static ConsolidatedPush.Data ComputeAverage(ConsolidatedPush.Data[] dataList)
            {
                ConsolidatedPush.Data record = new ConsolidatedPush.Data();

                int numTests = 0;
                int totalUNF = 0;
                int totalNEG = 0;
                int totalDDL = 0;
                int totalNOP = 0;
                int totalLIK = 0;
                int totalFAV = 0;
                int totalPOP = 0;
                int totalPTL = 0;
                int totalPOP2 = 0;

                int totalCoreUNF = 0;
                int totalCoreNEG = 0;
                int totalCoreDDL = 0;
                int totalCoreNOP = 0;
                int totalCoreLIK = 0;
                int totalCoreFAV = 0;
                int totalCorePOP = 0;
                int totalCorePTL = 0;
                int totalCorePOP2 = 0;

                string stationList = "";


                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    //only on the first record, update the master record

                    ConsolidatedPush.Data currentRecord = dataList[counter];

                    if (counter == 0)
                    {
                        record.CMMSongID = currentRecord.CMMSongID;
                        record.SongTitle = currentRecord.SongTitle;
                        record.ArtistID = currentRecord.ArtistID;
                        record.SongYear = currentRecord.SongYear;
                        record.MediabaseSongID = currentRecord.MediabaseSongID;
                        record.ArtistName = currentRecord.ArtistName;
                        record.RecordLabel = currentRecord.RecordLabel;
                        record.GRC = currentRecord.GRC;

                    }
                    numTests++;

                    totalUNF += currentRecord.UNF;
                    totalNEG += currentRecord.NEG;
                    totalDDL += currentRecord.DDL;
                    totalNOP += currentRecord.NOP;
                    totalLIK += currentRecord.LIK;
                    totalFAV += currentRecord.FAV;
                    totalPOP += currentRecord.POP;
                    totalPTL += currentRecord.PTL;
                    totalPOP2 += currentRecord.POP2;

                    totalCoreUNF += currentRecord.CoreUNF;
                    totalCoreNEG += currentRecord.CoreNEG;
                    totalCoreDDL += currentRecord.CoreDDL;
                    totalCoreNOP += currentRecord.CoreNOP;
                    totalCoreLIK += currentRecord.CoreLIK;
                    totalCoreFAV += currentRecord.CoreFAV;
                    totalCorePOP += currentRecord.CorePOP;
                    totalCorePTL += currentRecord.CorePTL;
                    totalCorePOP2 += currentRecord.CorePOP2;


                    int tempStationID = currentRecord.StationID;

                    if (!Functions.cmm_findValue(tempStationID, stationList))
                    {
                        if (!string.IsNullOrEmpty(stationList))
                        {
                            stationList += ",";
                        }
                        stationList += tempStationID.ToString();
                    }
                }

                //now compute the averages
                record.UNF = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalUNF, numTests)));
                record.NEG = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalNEG, numTests)));
                record.DDL = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalDDL, numTests)));
                record.NOP = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalNOP, numTests)));
                record.LIK = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalLIK, numTests)));
                record.FAV = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalFAV, numTests)));
                record.POP = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalPOP, numTests)));
                record.PTL = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalPTL, numTests)));
                record.POP2 = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalPOP2, numTests)));

                record.CoreUNF = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreUNF, numTests)));
                record.CoreNEG = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreNEG, numTests)));
                record.CoreDDL = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreDDL, numTests)));
                record.CoreNOP = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreNOP, numTests)));
                record.CoreLIK = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreLIK, numTests)));
                record.CoreFAV = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCoreFAV, numTests)));
                record.CorePOP = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCorePOP, numTests)));
                record.CorePTL = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalCorePTL, numTests)));
                record.CorePOP2 = Convert.ToInt32(Functions.cmm_round(Functions.cmm_divide(totalPOP2, numTests)));

                record.NumTests = numTests;

                string[] stationArray = Functions.Split(stationList);
                record.NumStations = stationArray.Length;

                return record;

            }
            public static ConsolidatedPush.Data FilterOnSong(ConsolidatedPush.Data[] dataList, int cmmSongID)
            {

                ConsolidatedPush.Data[] theList = null;
                int rowCounter = 0;
                int numRecords = 0;

                //loop through all the loaded data and find the ones that match the song
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    if (dataList[counter].ValidRollUp)
                    {
                        if (dataList[counter].CMMSongID == cmmSongID)
                        {
                            numRecords++;
                        }
                    }
                    
                }

                theList = new ConsolidatedPush.Data[numRecords];

                //now load up all the records into a temporay array
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    if (dataList[counter].ValidRollUp)
                    {
                        if (dataList[counter].CMMSongID == cmmSongID)
                        {
                            theList[rowCounter] = dataList[counter];
                            rowCounter++;
                        }
                    }
                   
                }


                return CMM.ConsolidatedPush.Data.ComputeAverage(theList);


            }
            public static ConsolidatedPush.Tests[] BreakoutTestData(ConsolidatedPush.Data[] dataList)
            {

                string testList = "";
                ConsolidatedPush.Tests[] tests = null;

                //first lets' loop through all the data and see how many tests we have
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    ConsolidatedPush.Data tempRecord = dataList[counter];

                    if (!Functions.cmm_findValue(testList, tempRecord.ProjectID))
                    {
                        if (!string.IsNullOrEmpty(testList))
                        {
                            testList += ",";
                        }

                        testList += tempRecord.ProjectID;
                    }
                }

                string[] testArray = Functions.Split(testList);
                int numTests = testArray.Length;

                tests = new ConsolidatedPush.Tests[numTests + 2];

                //first we want to create the summary test
                #region
                int testCounter = 0;
                tests[testCounter] = new ConsolidatedPush.Tests();
                tests[testCounter].ProjectID = 0;
                tests[testCounter].TestName = "Summary";
                tests[testCounter].TestType = "summary";
                ConsolidatedPush.Songs[] songs = CMM.ConsolidatedPush.Data.BreakoutSongData(dataList);
                tests[testCounter].SongData = new ConsolidatedPush.Data[songs.Length];
                for (int counter = 0; counter < songs.Length; counter++)
                {
                    int tempSongID = songs[counter].SongID;
                    CMM.ConsolidatedPush.Data summaryRecord = ConsolidatedPush.Data.FilterOnSong(dataList, tempSongID);
                    tests[testCounter].SongData[counter] = summaryRecord;
                }
                #endregion

                #region
                //first we want to create the summary test
                testCounter++;
                tests[testCounter] = new ConsolidatedPush.Tests();
                tests[testCounter].ProjectID = 1;
                tests[testCounter].TestName = "RollUp";
                tests[testCounter].TestType = "roll-up";

                //check how many valid RollUp We Have
                int numValidRollUp = 0;
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    if (dataList[counter].ValidRollUp)
                    {
                        numValidRollUp++;
                    }                   
                }

                tests[testCounter].SongData = new ConsolidatedPush.Data[numValidRollUp];
                numValidRollUp = 0; //use this as the counter
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    if (dataList[counter].ValidRollUp)
                    {
                        tests[testCounter].SongData[numValidRollUp] = dataList[counter];
                        numValidRollUp++;
                    }
                }

                testCounter++;
                for (int counter = 0; counter < testArray.Length; counter++)
                {
                    //get the test id
                    int projectID = Functions.cmm_cint(testArray[counter]);

                    //initialize the tests information
                    tests[testCounter] = new ConsolidatedPush.Tests();
                    tests[testCounter].ProjectID = projectID;
                    int numRecords = 0;

                    //loop through all records to see how many records are in this test
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        //let's count how many Records are in this test
                        if (dataList[dataCounter].ProjectID == projectID)
                        {
                          numRecords++;                           
                        }
                    }

                    //initialize the array for data
                    tests[testCounter].SongData = new ConsolidatedPush.Data[numRecords];

                    int songCounter = 0;
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        //create an easy to work with variable
                        ConsolidatedPush.Data songData = dataList[dataCounter];

                       if (songData.ProjectID == projectID)
                        {
                            tests[testCounter].TestDate = songData.TestDate;
                            tests[testCounter].StationCalls = songData.StationName;
                            tests[testCounter].TestName = songData.StationName + " (" + Functions.cmm_date(songData.TestDate) + ")";
                            tests[testCounter].TestType = "testdata";

                            tests[testCounter].SongData[songCounter] = songData;
                            songCounter++;
                        }
                        
                        
                    }

                    testCounter++;
                }
                #endregion


                return tests;
            }
            public static ConsolidatedPush.Songs[] BreakoutSongData(ConsolidatedPush.Data[] dataList)
            {

                string songList = "";
                ConsolidatedPush.Songs[] songs = null;

                //first lets' loop through all the data and see how many tests we have
                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    ConsolidatedPush.Data tempRecord = dataList[counter];

                    //2.133.18 -DayTime Spins Limit
                    if (tempRecord.ValidRollUp)
                    {
                        if (!Functions.cmm_findValue(songList, tempRecord.CMMSongID))
                        {
                            if (!string.IsNullOrEmpty(songList))
                            {
                                songList += ",";
                            }

                            songList += tempRecord.CMMSongID;
                        }
                    }
                    
                }



                string[] songArray = Functions.Split(songList);
                int numSongs = songArray.Length;

                songs = new ConsolidatedPush.Songs[numSongs];

                for (int songCounter = 0; songCounter < songArray.Length; songCounter++)
                {
                    //get the test id
                    int songID = Functions.cmm_cint(songArray[songCounter]);

                    //initialize the tests information
                    songs[songCounter] = new ConsolidatedPush.Songs();
                    songs[songCounter].SongID = songID;
                }



                return songs;
            }
            public static ConsolidatedPush.Data[] LoadData(int profileID, bool computeSpins = false)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ConsolidatedPush.Data[] theList = null;
                int rowCounter = 0;
                ConsolidatedPush.Profile profile = new ConsolidatedPush.Profile(profileID);

                //we want to remov all the tests 
                profile.TestsRemoveAll();

                try
                {
                    
                    data.StoredProcedure = "Consolidated_PushReport_Process";

                    switch (profile.TestRangeType)
                    {
                        case 1: //date range
                            switch (profile.StationFormatType)
                            {
                                case 1: //station
                                    profile.TestAddByStationByDate();
                                    break;
                                case 2: //format
                                    profile.TestAddByFormatByDate();
                                    break;
                            }
                            break;
                        case 2: //last X Tests
                            switch (profile.StationFormatType)
                            {
                                case 1: //station
                                    profile.TestAddByStationByTests();
                                    break;
                                case 2: //format
                                    profile.TestAddByFormatByTests();
                                    break;
                            }
                            break;
                        case 3: //last X Weeks
                            switch (profile.StationFormatType)
                            {
                                case 1: //station
                                    profile.TestAddByStationByWeeks();
                                    break;
                                case 2: //format
                                    profile.TestAddByFormatByWeeks();
                                    break;
                            }
                            break;
                    }
                    data.AddParam("@Type", "consolidated-pushreport-profile-load-data");
                    data.AddParam("@ProfileID", profile.ProfileID);
                    data.AddParam("@ProjectTypeID", profile.ProjectTypeID);
                    dt = data.GetData(true, "ConsolidatedPush.Data.LoadRecord()");
                    theList = new ConsolidatedPush.Data[dt.Rows.Count];
                    
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[rowCounter] = new ConsolidatedPush.Data();
                        theList[rowCounter].LoadRecord(row, "LoadData");
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("LoadData()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }


                theList = TagGRC(theList);

                //let's look for songs they don't want to show
                profile.LoadSongsProfile();



                int numToHide = 0;

                //loop through all the data and the songs and hide the ones you don't want to show
                for (int counter = 0; counter < theList.Length; counter++)
                {
                    int tempSongID = theList[counter].CMMSongID;

                    for (int songCount = 0; songCount < profile.Songs.Length; songCount++)
                    {
                        if (profile.Songs[songCount].CMMSongID == tempSongID)
                        {
                            theList[counter].ShowSong = false;
                            numToHide++;
                        }
                    }
                }

                int numNewRecords = theList.Length - numToHide;
                ConsolidatedPush.Data[] finalList = new ConsolidatedPush.Data[0];
                if (numNewRecords > 0)
                {
                    finalList = new ConsolidatedPush.Data[numNewRecords];
                }

                int newRecordCounter = 0;

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    if (theList[counter].ShowSong)
                    {
                        finalList[newRecordCounter] = theList[counter];
                        newRecordCounter++;
                    }
                }

                //now that we have the data, let's compute ranks
                CMM.ConsolidatedPush.Tests[] testData = CMM.ConsolidatedPush.Data.BreakoutTestData(finalList);

                for (int counter = 0; counter < testData.Length; counter++)
                {
                    CMM.ConsolidatedPush.Tests currentTest = testData[counter];
                    currentTest.RankData();
                }

                return finalList;
            }

            public static ConsolidatedPush.Data[] TagGRC(ConsolidatedPush.Data[] dataList)
            {

                for (int counter = 0; counter < dataList.Length; counter++)
                {
                    ConsolidatedPush.Data dataRecord = dataList[counter];

                    if (string.IsNullOrEmpty(dataRecord.GRC))
                    {
                        CMM.Station cmmStation = new Station(dataRecord.StationID);
                        CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

                        CMM.SongGenreTempo[] songGenreTempoList = CMM.SongGenreTempo.ListByMediabaseFormat(mediabaseStation.MediabaseFormatID);

                        for (int counter2 = 0; counter2 < dataList.Length; counter2++)
                        {
                            ConsolidatedPush.Data dataRecord2 = dataList[counter2];

                            if (dataRecord2.StationID == dataRecord.StationID)
                            {
                                if (string.IsNullOrEmpty(dataRecord2.GRC))
                                {
                                    CMM.SongGenreTempo songGenreTempo = CMM.SongGenreTempo.FindByMediabaseSongID(songGenreTempoList, dataRecord2.MediabaseSongID);

                                    string grcCode = songGenreTempo.GRC;
                                    if (string.IsNullOrEmpty(grcCode))
                                    {
                                        grcCode = "X";
                                    }
                                    dataRecord2.GRC = grcCode;
                                }
                            }

                        }

                        

                    }



                }

                return dataList;
            }

            
            public static DataTable ConvertData(ConsolidatedPush.Profile profile, ConsolidatedPush.Tests testData)
            {
                DataTable dt = new DataTable();

                CMM.ConsolidatedPush.Data[] testSongData = testData.SongData;

                for (int fieldCounter = 0; fieldCounter < profile.Fields.Length; fieldCounter++)
                {
                    CMM.ConsolidatedPush.Profile.ProfileFields field = profile.Fields[fieldCounter];
                    string cellData = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, testData.TestType, "header", null, "excel");

                    if (!string.IsNullOrEmpty(cellData))
                    {
                        DataColumn col = dt.Columns.Add();

                        col.ColumnName = field.FieldName;

                    }
                }
                dt.TableName = testData.TestName;
                dt.TableName = Functions.cmm_replace(dt.TableName, "/", "-", true);

                for (int counter = 0; counter < testSongData.Length; counter++)
                {
                    CMM.ConsolidatedPush.Data record = testSongData[counter];

                    DataRow row = dt.Rows.Add();

                    for (int fieldCounter = 0; fieldCounter < profile.Fields.Length; fieldCounter++)
                    {
                        CMM.ConsolidatedPush.Profile.ProfileFields field = profile.Fields[fieldCounter];
                        string cellData = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, testData.TestType, "data", record, "excel");
                        string columnName = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, testData.TestType, "header", null, "excel");

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            row[field.FieldName] = cellData;
                        }


                    }

                }

                return dt;
            }
            public static DataTable ConvertDataRollUp1(ConsolidatedPush.Profile profile, ConsolidatedPush.Data[] reportData)
            {
                DataTable dt = new DataTable();
                dt.TableName = "Rollup";

                for (int fieldCounter = 0; fieldCounter < profile.Fields.Length; fieldCounter++)
                {
                    CMM.ConsolidatedPush.Profile.ProfileFields field = profile.Fields[fieldCounter];

                    string columnName = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, "roll-up", "header", null, "excel");

                    if (!string.IsNullOrEmpty(columnName))
                    {
                        DataColumn col = dt.Columns.Add();
                        col.ColumnName = columnName;
                    }
                }

                for (int counter = 0; counter < reportData.Length; counter++)
                {
                    CMM.ConsolidatedPush.Data record = reportData[counter];

                    DataRow row = dt.Rows.Add();

                    for (int fieldCounter = 0; fieldCounter < profile.Fields.Length; fieldCounter++)
                    {
                        CMM.ConsolidatedPush.Profile.ProfileFields field = profile.Fields[fieldCounter];
                        string columnName = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, "roll-up", "header", null, "excel");
                        if (!string.IsNullOrEmpty(columnName))
                        {
                            string cellData = CMM.ConsolidatedPush.Data.WriteField(profile, field.FieldID, "roll-up", "data", record, "excel");

                            row[columnName] = cellData;
                        }


                    }

                }

                return dt;
            }
            public static string WriteField(ConsolidatedPush.Profile profile, int fieldID, string reportType, string fieldType, ConsolidatedPush.Data dataRecord = null, string writeType = "excel")
            {
                string returnValue = "";
                switch (fieldID)
                {
                    case 1: //station
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th>Station</th>";
                                            default: //excel
                                                return "Station";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td>" + dataRecord.StationName + "</td>";
                                            default: //excel
                                                return dataRecord.StationName;
                                        }
                                }
                        }
                    #endregion
                    case 2: //market
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th>Market</th>";
                                            default: //excel
                                                return "Market";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td>" + dataRecord.MarketName + "</td>";
                                            default: //excel
                                                return dataRecord.MarketName;
                                        }
                                }
                        }
                    #endregion
                    case 3: //format
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th>Format</th>";
                                            default: //excel
                                                return "Format";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td>" + dataRecord.Format + "</td>";
                                            default: //excel
                                                return dataRecord.Format;
                                        }
                                }
                        }
                    #endregion
                    case 4: //test-date
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th width=\"125\" class=\"text-center\">Test<br>Date</th>";
                                            default: //excel
                                                return "Test Date";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td width=\"125\" class=\"text-right\">" + Functions.cmm_date(dataRecord.TestDate) + "</td>";
                                            default: //excel
                                                return Functions.cmm_date(dataRecord.TestDate);
                                        }
                                }
                        }
                    #endregion
                    case 5: //artist
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th>Artist</th>";
                                    default: //excel
                                        return "Artist";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td>" + dataRecord.ArtistName + "</td>";
                                    default: //excel
                                        return dataRecord.ArtistName;
                                }
                        }
                    #endregion
                    case 6: //title
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th>Title</th>";
                                    default: //excel
                                        return "Title";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td>" + dataRecord.SongTitle + "</td>";
                                    default: //excel
                                        return dataRecord.SongTitle;
                                }
                        }
                    #endregion
                    case 54: //Record Label
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th>Label</th>";
                                    default: //excel
                                        return "Label";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td>" + dataRecord.RecordLabel + "</td>";
                                    default: //excel
                                        return dataRecord.RecordLabel;
                                }
                        }
                    #endregion
                    case 7: //unf
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">UNF</th>";
                                    default: //excel
                                        return "UNF";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.UNF.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.UNF.ToString();
                                }
                        }
                    #endregion
                    case 8: //NEG
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-right\" width=\"50\">NEG</th>";
                                    default: //excel
                                        return "NEG";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.NEG.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.NEG.ToString();
                                }
                        }
                    #endregion
                    case 9: //DDL
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">DDL</th>";
                                    default: //excel
                                        return "DDL";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.DDL.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.DDL.ToString();
                                }
                        }
                    #endregion
                    case 10: //NOP1
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">NOP</th>";
                                    default: //excel
                                        return "NOP";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td  class=\"text-center\" width=\"50\">" + dataRecord.NOP.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.NOP.ToString();
                                }
                        }
                    #endregion
                    case 11: //LIK
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">LIK</th>";
                                    default: //excel
                                        return "LIK";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.LIK.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.LIK.ToString();
                                }
                        }
                    #endregion
                    case 12: //FAV
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">FAV</th>";
                                    default: //excel
                                        return "FAV";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.FAV.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.FAV.ToString();
                                }
                        }
                    #endregion
                    case 13: //POP
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">POP</th>";
                                    default: //excel
                                        return "POP";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.POP.ToString());
                                        return "<td  class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.POP.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.POP.ToString();
                                }
                        }
                    #endregion
                    case 14: //PTL
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">PTL</th>";
                                    default: //excel
                                        return "PTL";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.PTL.ToString());
                                        return "<td class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.PTL.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.PTL.ToString();
                                }
                        }
                    #endregion
                    case 16: //Station Spins
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">Station<br>Spins</th>";
                                            default: //excel
                                                return "Station Spins (24hr)";
                                        }
                                    default: //data
                                        string numSpins = dataRecord.TestDateStationSpinsDP1.ToString();
                                        if (numSpins == "-1")
                                        {
                                            numSpins = "N/A";
                                        }
                                        if ((numSpins == "-2") | (numSpins == "-3"))
                                        {
                                            numSpins = "NP";
                                        }
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.StationSpinsAllDay + "</td>";
                                            default: //excel
                                                return numSpins;
                                        }
                                }
                        }
                    #endregion
                    case 18: //Market Spins
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">Market<br>Spins</th>";
                                            default: //excel
                                                return "Market Spins (24hr)";
                                        }
                                    default: //data
                                        string numSpins = dataRecord.TestDateMarketSpinsAllDay.ToString();
                                        if (numSpins == "-1")
                                        {
                                            numSpins = "N/A";
                                        }
                                        if ((numSpins == "-2") | (numSpins == "-3"))
                                        {
                                            numSpins = "NP";
                                        }
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + numSpins + "</td>";
                                            default: //excel
                                                return numSpins;
                                        }
                                }
                        }
                    #endregion
                    case 19: //# Of Tests
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\"># Of<br>Tests</th>";
                                            default: //excel
                                                return "Station Spins (24hr)";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.NumTests.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.NumTests.ToString();
                                        }
                                }
                            default:
                                return "";
                        }
                    #endregion
                    case 20: //Num Stations
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\"># Of<br>Stations</th>";
                                            default: //excel
                                                return "# Of Stations";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.NumStations.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.NumStations.ToString();
                                        }
                                }
                            default:
                                return "";
                        }
                    #endregion
                    case 21://Song Year
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">Song<br>Year</th>";
                                    default: //excel
                                        return "Song Year";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.SongYear.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.SongYear.ToString();
                                }
                        }
                    #endregion
                    case 22: //UNF Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th  class=\"text-center\" width=\"50\">UNF<br>Rank</th>";
                                            default: //excel
                                                return "UNF Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-center\" width=\"50\">" + dataRecord.UNFRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.UNFRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 23:  //NEG Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">NEG<br>Rank</th>";
                                            default: //excel
                                                return "NEG Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.NEGRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.NEGRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 24: //ddl rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">DDL<br>Rank</th>";
                                            default: //excel
                                                return "DDL Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.DDLRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.DDLRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 25: //NOP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">NOP<br>Rank</th>";
                                            default: //excel
                                                return "NOP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-center\" width=\"50\">" + dataRecord.NOPRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.NOPRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 26: //LIK Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">LIK<br>Rank</th>";
                                            default: //excel
                                                return "LIK Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.LIKRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.LIKRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 27: //FAV Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">FAV<br>Rank</th>";
                                            default: //excel
                                                return "FAV Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-right\" width=\"50\">" + dataRecord.FAVRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.FAVRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 28: //POP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-right\" width=\"50\">POP<br>Rank</th>";
                                            default: //excel
                                                return "POP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.POPRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.POPRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 29: //PTL Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">PTL<br>Rank</th>";
                                            default: //excel
                                                return "PTL Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.PTLRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.PTLRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 30: //Core UNF
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>UNF</th>";
                                    default: //excel
                                        return "CORE UNF";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreUNF.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreUNF.ToString();
                                }
                        }
                    #endregion
                    case 31: //Core NEG
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-right\" width=\"50\">CORE<br>NEG</th>";
                                    default: //excel
                                        return "CORE NEG";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreNEG.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreNEG.ToString();
                                }
                        }
                    #endregion
                    case 32: //Core DDL
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>DDL</th>";
                                    default: //excel
                                        return "CORE DDL";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreDDL.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreDDL.ToString();
                                }
                        }
                    #endregion
                    case 33: //Core NOP
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>NOP</th>";
                                    default: //excel
                                        return "CORE NOP";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td  class=\"text-center\" width=\"50\">" + dataRecord.CoreNOP.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreNOP.ToString();
                                }
                        }
                    #endregion
                    case 34: //Core LIK
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>LIK</th>";
                                    default: //excel
                                        return "CORE LIK";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreLIK.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreLIK.ToString();
                                }
                        }
                    #endregion
                    case 35: //Core FAV
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>FAV</th>";
                                    default: //excel
                                        return "CORE FAV";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreFAV.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CoreFAV.ToString();
                                }
                        }
                    #endregion
                    case 36: //Core POP
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>POP</th>";
                                    default: //excel
                                        return "CORE POP";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.CorePOP.ToString());
                                        return "<td  class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.CorePOP.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CorePOP.ToString();
                                }
                        }
                    #endregion
                    case 37: //Core PTL
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>PTL</th>";
                                    default: //excel
                                        return "CORE PTL";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.CorePTL.ToString());
                                        return "<td class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.CorePTL.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CorePTL.ToString();
                                }
                        }
                    #endregion
                    case 38: //Core UNF Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th  class=\"text-center\" width=\"50\">CORE<br>UNF<br>Rank</th>";
                                            default: //excel
                                                return "CORE UNF Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-center\" width=\"50\">" + dataRecord.CoreUNFRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreUNFRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 39:  //Core NEG Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>NEG<br>Rank</th>";
                                            default: //excel
                                                return "CORE NEG Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreNEGRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreNEGRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 40: //Core DDL rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>DDL<br>Rank</th>";
                                            default: //excel
                                                return "CORE DDL Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreDDLRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreDDLRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 41: //Core NOP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>NOP<br>Rank</th>";
                                            default: //excel
                                                return "CORE NOP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-center\" width=\"50\">" + dataRecord.CoreNOPRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreNOPRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 42: //Core LIK Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>LIK<br>Rank</th>";
                                            default: //excel
                                                return "CORE LIK Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CoreLIKRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreLIKRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 43: //Core FAV Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>FAV<br>Rank</th>";
                                            default: //excel
                                                return "CORE FAV Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td  class=\"text-center\" width=\"50\">" + dataRecord.CoreFAVRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CoreFAVRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 44: //Core POP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-right\" width=\"50\">CORE<br>POP<br>Rank</th>";
                                            default: //excel
                                                return "CORE POP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CorePOPRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CorePOPRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 45: //PTL Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-right\" width=\"50\">CORE<br>PTL<br>Rank</th>";
                                            default: //excel
                                                return "CORE PTL Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CorePTLRank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CorePTLRank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 46: //Station Spins (Non Overnight
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">Station<br>Spins<br>Non Overnight</th>";
                                            default: //excel
                                                return "Station Spins Non Overnight";
                                        }
                                    default: //data
                                        string numSpins = dataRecord.TestDateStationSpinsDP2.ToString();
                                        if (numSpins == "-1")
                                        {
                                            numSpins = "N/A";
                                        }
                                        if ((numSpins == "-2") | (numSpins == "-3"))
                                        {
                                            numSpins = "NP";
                                        }
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.StationSpins6amMid + "</td>";
                                            default: //excel
                                                return numSpins;
                                        }
                                }
                        }
                    #endregion
                 
                    case 49: //Mediabase Song ID
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">Mediabase<br>Song<br>ID</th>";
                                    default: //excel
                                        return "Mediabase Song ID";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class=\"text-center\" width=\"50\">" + dataRecord.MediabaseSongID.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.MediabaseSongID.ToString();
                                }
                        }
                    #endregion
                    case 50: //2POP
                        #region
                        

                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">2POP</th>";
                                    default: //excel
                                        return "2POP";
                                }
                            default: //data
                                
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.POP2.ToString());
                                        return "<td class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.POP2.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.POP2.ToString();
                                }
                        }
                    #endregion
                    case 51: //2POP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">2POP<br>Rank</th>";
                                            default: //excel
                                                return "2POP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.POP2Rank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.POP2Rank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 52: //CORE 2POP
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class=\"text-center\" width=\"50\">CORE<br>2POP</th>";
                                    default: //excel
                                        return "CORE 2POP";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        string colorClass = CMM.ConsolidatedPush.ColoringClass(profile, fieldID, dataRecord.CorePOP2.ToString());
                                        return "<td class=\"text-center" + colorClass + "\" width=\"50\">" + dataRecord.CorePOP2.ToString() + "</td>";
                                    default: //excel
                                        return dataRecord.CorePOP2.ToString();
                                }
                        }
                    #endregion
                    case 53: //CORE 2POP Rank
                        #region
                        switch (reportType)
                        {
                            case "summary":
                                return "";
                            default:
                                switch (fieldType)
                                {
                                    case "header":
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<th class=\"text-center\" width=\"50\">CORE<br>2POP<br>Rank</th>";
                                            default: //excel
                                                return "CORE 2POP Rank";
                                        }
                                    default: //data
                                        switch (writeType)
                                        {
                                            case "table":
                                                return "<td class=\"text-center\" width=\"50\">" + dataRecord.CorePOP2Rank.ToString() + "</td>";
                                            default: //excel
                                                return dataRecord.CorePOP2Rank.ToString();
                                        }
                                }
                        }
                    #endregion
                    case 55: //GRC
                        #region
                        switch (fieldType)
                        {
                            case "header":
                                switch (writeType)
                                {
                                    case "table":
                                        return "<th class='text-center'>CRG</th>";
                                    default: //excel
                                        return "CRG";
                                }
                            default: //data
                                switch (writeType)
                                {
                                    case "table":
                                        return "<td class='text-center'>" + dataRecord.GRC + "</td>";
                                    default: //excel
                                        return dataRecord.GRC;
                                }
                        }
                        #endregion

                }

                return returnValue;

            }

        }

        public class Excel
        {
            public static string CreateRollUpV2(int userID, int profileID, CMM.ConsolidatedPush.Data[] reportData = null, bool emailProcess = false)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ConsolidatedPush.CriticalMassMediaAppID);
                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();
                
                try
                {
                    if (userID == 0)
                    {
                        userID = CMM.Functions.ConnectUserID(false);
                    }

                    CMM.ConsolidatedPush.Profile profile = new CMM.ConsolidatedPush.Profile(profileID);

                    //if it's emailProcess, then we want to see if we actually want to send it
                    if (emailProcess)
                    {
                        #region
                        bool continueProcess = false;
                        //if it's been tagged to send, then continue on
                        if (profile.SendExcel)
                        {
                            continueProcess = true;
                        }

                        //if it's not been tagged then let's look at other variables
                        if (!continueProcess)
                        {
                            switch (profile.TimeFrameType)
                            {
                                #region
                                case 1: //web only
                                    continueProcess = false;
                                    break;
                                case 2: //when test posted
                                    if (profile.SendExcel)
                                    {
                                        continueProcess = true;
                                    }
                                    break;
                                case 3: //weekly
                                        //if it's a weekly thing, then check to see
                                        //if TODAYS day of the week matches the 
                                    switch (DateTime.Now.DayOfWeek)
                                    {
                                        #region
                                        case System.DayOfWeek.Monday:
                                            if (profile.Monday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentMonday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentMonday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Tuesday:
                                            if (profile.Tuesday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentTuesday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentTuesday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Wednesday:
                                            if (profile.Wednesday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentWednesday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.Wednesday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Thursday:
                                            if (profile.Thursday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentThursday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentThursday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Friday:
                                            if (profile.Friday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentFriday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentFriday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Saturday:
                                            if (profile.Saturday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentSaturday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentSaturday);

                                                    int numDays = ts.Days;

                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                        case System.DayOfWeek.Sunday:
                                            if (profile.Sunday)
                                            {
                                                continueProcess = false;
                                                //if a report hasn't beeen sent out, then we want to send it out
                                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(profile.DateLastSentSunday)))
                                                {
                                                    continueProcess = true;
                                                }
                                                else
                                                {
                                                    TimeSpan ts = DateTime.Now - CMM.Functions.cmm_dateNonNullable(profile.DateLastSentSunday);

                                                    int numDays = ts.Days;
                                                    if (numDays >= (profile.RecursCount * 7))
                                                    {
                                                        continueProcess = true;
                                                    }
                                                }
                                            }
                                            break;
                                            #endregion
                                    }//switch                               
                                    break;
                                case 4: //monthly
                                        //if today is the day of the month they want the report,
                                        //the let's send it
                                    if (DateTime.Now.Day == profile.DayOfMonth)
                                    {
                                        continueProcess = true;
                                    }
                                    break;
                                    #endregion
                            }

                        }

                        if (!continueProcess)
                        {
                            return fileDownloadLog.PersonnelFileDownloadID.ToString();
                        }
                        #endregion
                    }

                    profile.LoadFieldsProfile();

                    if (reportData == null)
                    {
                        reportData = CMM.ConsolidatedPush.Data.LoadData(profileID);
                    }

                    DateTime today = DateTime.Now;

                    string fileName = profile.ProfileName + "_" + Functions.DateTimeStamp(true) + ".xlsx";
                    fileName = CMM.Functions.cmm_replace(fileName, " ", "", true);
                    fileName = CMM.Functions.cmm_replace(fileName, "\\", "_");
                    fileName = CMM.Functions.cmm_replace(fileName, "/", "_");

                    string fullPath = Globals.ClientSaveAsPath() + userID + "\\";
                    CMM.Functions.DirectoryCreate(fullPath);

                    fullPath += cmmApp.DownloadFileTypeFolder + "\\";
                    CMM.Functions.DirectoryCreate(fullPath);

                    fullPath += profile.ProfileID + "\\";
                    CMM.Functions.DirectoryCreate(fullPath);

                    fullPath += fileName;

                    try
                    {
                        CMM.Functions.FileRemove(fullPath);
                        CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);

                        cmmExcelFile.SetUser(userID);
                        cmmExcelFile.SetReport("roll-up", profileID);

                        bool showSpecificStationReports = ConsolidatedPush.AllowSpecificStations(profile.PersonnelID);

                        CMM.ConsolidatedPush.Tests[] testData = CMM.ConsolidatedPush.Data.BreakoutTestData(reportData);
                        for (int counter = 0; counter < testData.Length; counter++)
                        {

                            testData[counter].SortOrder(profile);
                            DataTable dt = CMM.ConsolidatedPush.Data.ConvertData(profile, testData[counter]);

                            if ((dt.TableName == "Summary") || (showSpecificStationReports))
                            {
                                #region

                                string tabName = dt.TableName;
                                cmmExcelFile.NewWorkSheet(counter, tabName);
                                cmmExcelFile.FreezeHeader();

                                int rowIndex = 0;
                                int columnIndex = -1;

                                for (int columnCounter = 0; columnCounter < dt.Columns.Count; columnCounter++)
                                {
                                    DataColumn column = dt.Columns[columnCounter];

                                    columnIndex++;
                                    cmmExcelFile.WriteCellHeader(columnIndex, column.ColumnName, "market"); //market
                                }

                                for (int rowCounter = 0; rowCounter < dt.Rows.Count; rowCounter++)
                                {
                                    DataRow row = dt.Rows[rowCounter];
                                    columnIndex = -1;

                                    rowIndex++;
                                    for (int columnCounter = 0; columnCounter < dt.Columns.Count; columnCounter++)
                                    {
                                        DataColumn column = dt.Columns[columnCounter];

                                        string fieldData = row[columnCounter].ToString();
                                        columnIndex++;

                                        switch (column.ColumnName)
                                        {
                                            case "Station":
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "station");
                                                break;
                                            case "Market":
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "market");
                                                break;
                                            case "Artist":
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "artist");
                                                break;
                                            case "Title":
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "title");
                                                break;
                                            case "Test Date":
                                                string testDate = Functions.cmm_date(fieldData);
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, testDate, "date");
                                                break;
                                            case "Medibase Song ID":
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, "mbsid");
                                                break;
                                            case "POP":
                                            case "POP Rank":
                                            case "2POP Rank":
                                            case "PTL Rank":
                                            case "CORE POP Rank":
                                            case "PTL":
                                            case "UNF":
                                            case "NEG":
                                            case "DDL":
                                            case "NOP":
                                            case "LIK":
                                            case "CORE POP":
                                            case "CORE PTL":
                                            case "2POP":
                                            case "FAV":
                                                int score = Functions.cmm_cint(fieldData);
                                                cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, score); //market
                                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                                break;
                                            case "Station Spins (24hr)":
                                            case "Station Spins (Non Overnight)":
                                            case "Market Spins (24hr)":
                                            default:
                                                int spins = Functions.cmm_cint(fieldData);
                                                cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, spins); //market
                                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                                break; ;
                                        }
                                    }
                                }


                                #endregion
                            }
                        }

                        cmmExcelFile.Save();



                        string downloadFileName = CMM.Functions.GetFileName(cmmExcelFile.SaveFileName);
                        fileDownloadLog = CMM.FileDownloadLog.Add(profile.PersonnelID);
                        fileDownloadLog.Update("CriticalMassMediaAppID", cmmApp.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", downloadFileName);
                        fileDownloadLog.Update("ReportID", profile.ProfileID);

                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("ExcelApp.CreateRollUp-1", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.AddNote("UserID", userID);
                        log.AddNote("ProfileID", profileID);
                        log.sendEmail = true;
                        log.ErrorLog();

                        return fileDownloadLog.PersonnelFileDownloadID.ToString();
                    }
                    return fileDownloadLog.PersonnelFileDownloadID.ToString();
                }
                catch (Exception ex)
                {
                    Log log = new Log("ExcelApp.CreateRollUp-2", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.AddNote("UserID", userID);
                    log.AddNote("ProfileID", profileID);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return fileDownloadLog.PersonnelFileDownloadID.ToString();
                }


            }

        }
    }
    
    
}
