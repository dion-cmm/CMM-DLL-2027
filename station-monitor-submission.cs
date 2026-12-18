using DocumentFormat.OpenXml.Presentation;
using GrapeCity.Documents.Pdf.Text.CMap;
using System;
using System.Data;
using System.IO;

using System.Runtime.Serialization;

namespace CMM
{
    public class StationMonitorSubmission
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 543;
        /*************************************************************************/

        public int StationMonitorSubmissionID = 0;
        public int CMMStationID = 0;
        public string BroadcastOrStream = "";
        public int IHeartProgrammingTypeID = 0; //local, custom, etc
        public string DateSubmitted = "";

        public string MonitoredBy = "";
        public string MonitoredByEmail = "";

        public string MonitorDate = "";
        public string MonitorTime = "";

        public string MonitorActualStartTime = "";

        public string WhatDidYouHearSpecial = "";
        public string OverallEvaluation = "";

        public string ActionPlansEntered = "";

        public string SendToName = "";
        public string SendToEmail = "";
        public string AdditionalNotes = "";

        public int StationMonitorTypeID = 0; //8745

        public string DateAdded = "";
        public string AddedBy = "";
        public int PersonnelID = 0;
        public string DateRemoved = "";
        public string RemovedBy = "";

        public int StationMonitorTemplateID = 0;

        //for competitors - 4.13.23
        public string CompetitorStation = "";
        public bool IsCompetitorMonitor = false;

        public StationMonitorSubmission.Group[] GroupList = null;

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public StationMonitorSubmission()
        {

        }
        public StationMonitorSubmission(int stationMonitorSubmissionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorSubmission(int)";

            try
            {
                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-information");
                data.AddParam("@StationMonitorSubmissionID", stationMonitorSubmissionID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("stationMonitorSubmissionID", stationMonitorSubmissionID);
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
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationMonitorSubmission.LoadRecord(" + function + ")";

            try
            {
                this.StationMonitorSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.MonitorDate = DatabaseConnect.DataRowField(row, "MonitorDate", localFunction);
                this.BroadcastOrStream = DatabaseConnect.DataRowField(row, "BroadcastOrStream", localFunction);
                this.IHeartProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeID", localFunction));
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", localFunction);
                this.MonitoredBy = DatabaseConnect.DataRowField(row, "MonitoredBy", localFunction);
                this.MonitoredByEmail = DatabaseConnect.DataRowField(row, "MonitoredByEmail", localFunction);
                this.MonitorTime = DatabaseConnect.DataRowField(row, "MonitorTime", localFunction);
                this.MonitorActualStartTime = DatabaseConnect.DataRowField(row, "MonitorActualStartTime", localFunction);
                this.WhatDidYouHearSpecial = DatabaseConnect.DataRowField(row, "WhatDidYouHearSpecial", localFunction);
                this.OverallEvaluation = DatabaseConnect.DataRowField(row, "OverallEvaluation", localFunction);
                this.ActionPlansEntered = DatabaseConnect.DataRowField(row, "ActionPlansEntered", localFunction);
                this.SendToEmail = DatabaseConnect.DataRowField(row, "SendToEmail", localFunction);
                this.SendToName = DatabaseConnect.DataRowField(row, "SendToName", localFunction);
                this.AdditionalNotes = DatabaseConnect.DataRowField(row, "AdditionalNotes", localFunction);
                this.StationMonitorTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTypeID", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.StationMonitorTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorTemplateID", localFunction));
                this.CompetitorStation = DatabaseConnect.DataRowField(row, "CompetitorStation", localFunction);
                this.IsCompetitorMonitor = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsCompetitorMonitor", localFunction));
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationMonitorSubmission.MasterTableID, fieldName, this.StationMonitorSubmissionID, fieldValue, trackChanges);
        }
        public static string Update(int stationMonitorSubmissionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorSubmission record = new StationMonitorSubmission(stationMonitorSubmissionID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int stationMonitorSubmissionID)
        {
            StationMonitorSubmission record = new StationMonitorSubmission(stationMonitorSubmissionID);
            return record.Remove();
        }
        public static string Remove(string stationMonitorSubmissionHash)
        {
            int stationMonitorSubmissionID = CMM.StationMonitorSubmission.GetSubmissionID(stationMonitorSubmissionHash);
            return Remove(stationMonitorSubmissionID);

        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "StationMonitorSubmission.Add()";
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (this.CMMStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2800));
            }



            if (this.StationMonitorTemplateID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2803));
            }


            if ((this.IsCompetitorMonitor) && (string.IsNullOrEmpty(this.CompetitorStation)))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3049));
            }


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-add");
                data.AddParam("@CMMStationID", this.CMMStationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.AddParam("@UserID", this.PersonnelID);
                this.StationMonitorSubmissionID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.StationMonitorSubmissionID > 0)
            {
                this.Update("StationMonitorTemplateID", this.StationMonitorTemplateID);
                this.Update("MonitorDate", this.MonitorDate);
                this.Update("MonitorTime", this.MonitorTime);
                this.Update("BroadcastOrStream", this.BroadcastOrStream);

                if (this.IsCompetitorMonitor)
                {
                    this.Update("IsCompetitorMonitor", this.IsCompetitorMonitor);
                    this.Update("CompetitorStation", this.CompetitorStation);
                }
                CreateSubmissionTemplate(this.StationMonitorSubmissionID, this.StationMonitorTemplateID);

                return CMM.JSON.jsonWrite(true, CMM.Hashcode.EncodeValue(this.StationMonitorSubmissionID));
            }
            else
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2804));
            }


        }


        public static void Reset(string stationMonitorSubmissionHash)
        {
            int stationMonitorSubmissionID = CMM.StationMonitorSubmission.GetSubmissionID(stationMonitorSubmissionHash);
            string localFunction = "StationMonitorSubmission.Reset()";


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-reset");
                data.AddParam("@StationMonitorSubmissionID", stationMonitorSubmissionID);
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
        public static string EmailCheck(string email)
        {
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();


            if (string.IsNullOrEmpty(email))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2771));
            }

            CMM.Personnel personnel = new Personnel(email);
            if (personnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2907));
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string AddSendRequest()
        {
            string localFunction = "StationMonitorSubmission.Add()";
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.SendToName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2770));
            }

            if (string.IsNullOrEmpty(this.SendToEmail))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2771));
            }
            if (this.CMMStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2800));
            }

            if (this.StationMonitorTemplateID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2803));
            }

            if ((this.IsCompetitorMonitor) && (string.IsNullOrEmpty(this.CompetitorStation)))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3049));
            }

            CMM.Personnel findPersonnel = new Personnel(this.SendToEmail);


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-add");
                data.AddParam("@CMMStationID", this.CMMStationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.AddParam("@UserID", findPersonnel.PersonnelID);
                this.StationMonitorSubmissionID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.StationMonitorSubmissionID > 0)
            {
                this.Update("StationMonitorTemplateID", this.StationMonitorTemplateID);
                this.Update("MonitorDate", this.MonitorDate);
                this.Update("MonitorTime", this.MonitorTime);
                this.Update("BroadcastOrStream", this.BroadcastOrStream);
                this.Update("SendToEmail", this.SendToEmail);
                this.Update("SendToName", this.SendToName);
                this.Update("AdditionalNotes", this.AdditionalNotes);

                if (this.IsCompetitorMonitor)
                {
                    this.Update("IsCompetitorMonitor", this.IsCompetitorMonitor);
                    this.Update("CompetitorStation", this.CompetitorStation);
                }
                CreateSubmissionTemplate(this.StationMonitorSubmissionID, this.StationMonitorTemplateID);

                //send out the email
                Personnel personnel = new Personnel(this.PersonnelID);
                CMM.Station cmmStation = new Station(this.CMMStationID);
                string monitorLink = this.GetLink();

                CMM.Email email = new Email(Email.CONNECT, 233);
                email.To = this.SendToEmail;
                email.CC = personnel.Email;
                email.From = personnel.Email;

                email.Subject = Functions.cmm_replace(email.Subject, "[STATION_NAME]", this.WriteCompetitorStationName());
                email.Message = Functions.cmm_replace(email.Message, "[STATION_NAME]", this.WriteCompetitorStationName());
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", this.SendToName);
                email.Message = Functions.cmm_replace(email.Message, "[SENDER_NAME]", personnel.Name);

                if (string.IsNullOrEmpty(this.AdditionalNotes))
                {
                    this.AdditionalNotes = "None";
                }
                email.Message = Functions.cmm_replace(email.Message, "[ADDITIONAL_INFORMATION]", this.AdditionalNotes);

                if (string.IsNullOrEmpty(this.MonitorDate))
                {
                    this.MonitorDate = "N/A";
                }
                email.Message = Functions.cmm_replace(email.Message, "[MONITOR_DATE]", Functions.cmm_date(this.MonitorDate));

                if (string.IsNullOrEmpty(this.MonitorTime))
                {
                    this.MonitorTime = "N/A";
                }
                email.Message = Functions.cmm_replace(email.Message, "[MONITOR_TIME]", this.MonitorTime);

                email.Message = Functions.cmm_replace(email.Message, "[MONITOR_LINK]", monitorLink);
                email.CriticalMassMediaAppID = StationMonitorReport.CriticalMassMediaAppID;

                email.Send();

                return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(2769));
            }
            else
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2804));
            }


        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public string GetBroadcastStreamName()
        {

            switch (this.BroadcastOrStream)
            {
                case "B":
                    return "Broadcast";
                case "S":
                    return "Stream";
                default:
                    return "N/A";

            }
        }
        public string WriteCompetitorStationName()
        {
            string writeName = "";
            CMM.Station cmmStation = new Station(this.CMMStationID);

            if (this.IsCompetitorMonitor)
            {
                writeName = this.CompetitorStation + " (competitor of " + cmmStation.StationName + ")";
            }
            else
            {
                writeName = cmmStation.StationName;
            }

            return writeName;
        }
        public string GetLink()
        {
            string link = "";

            string hashcode = Hashcode.EncodeValue(this.StationMonitorSubmissionID);

            link = Functions.WebsiteConnect() + "station-monitor-report/station-monitor-report-monitor-user.aspx";
            link += "?smsi=" + hashcode;

            return link;
        }

        public string GetViewLink(bool includeProgramDirectorLink = false)
        {
            string link = "";

            string hashcode = Hashcode.EncodeValue(this.StationMonitorSubmissionID);

            link = Functions.WebsiteConnect() + "station-monitor-report/station-monitor-report-monitor-view.aspx";
            link += "?smsi=" + hashcode;

            if (includeProgramDirectorLink)
            {
                link += "&pd=1";
            }
            return link;
        }

        public static int GetSubmissionID(string hashCode)
        {
            int stationMonitorSubmissionID = Functions.cmm_cint(Hashcode.DecodeValue(hashCode));

            return stationMonitorSubmissionID;

        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public static string CreateSubmissionTemplate(int stationMonitorSubmissionID, int StationMonitorTemplateID)
        {
            string localFunction = "StationMonitorSubmission.CreateSubmissionTemplate()";


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-create-submission-setup");
                data.AddParam("@StationMonitorSubmissionID", stationMonitorSubmissionID);
                data.AddParam("@StationMonitorTemplateID", StationMonitorTemplateID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, stationMonitorSubmissionID.ToString());

        }

        public static StationMonitorSubmission[] CurrentSubmissionList(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationMonitorSubmission[] list = null;
            int counter = 0;
            string localFunction = "StationMonitorSubmission.CurrentSubmissionList()";

            try
            {

                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-current-list");
                data.AddParam("@UserID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new StationMonitorSubmission[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationMonitorSubmission();
                    list[counter].LoadRecord(row, localFunction);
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

        public void GetGroupQuestionList(bool filterBasedOnMonitorType = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "this.GetGroupQuestionList()";

            try
            {

                data.StoredProcedure = "StationMonitorSubmission_Process";
                data.AddParam("@Type", "station-monitor-submission-group-list");
                data.AddParam("@StationMonitorSubmissionID", this.StationMonitorSubmissionID);
                dt = data.GetData(true, localFunction);
                this.GroupList = new Group[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    this.GroupList[counter] = new Group();
                    this.GroupList[counter].LoadRecord(row, localFunction);

                    this.GroupList[counter].StationMonitorGroup = new StationMonitorGroup();
                    this.GroupList[counter].StationMonitorGroup.LoadRecord(row, localFunction);

                    this.GroupList[counter].GetQuestionList();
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

            //if we want to filter based on the monitor type
            if (filterBasedOnMonitorType)
            {
                this.GroupList = FilterGroupQuestionList(this.GroupList, this);
            }

        }

        public static StationMonitorSubmission.Group[] FilterGroupQuestionList(StationMonitorSubmission.Group[] groupList, CMM.StationMonitorSubmission monitorSubmission)
        {
            StationMonitorType stationMonitorType = new StationMonitorType(monitorSubmission.StationMonitorTypeID);
            CMM.Station cmmStation = new Station(monitorSubmission.CMMStationID);

            for (int groupCounter = 0; groupCounter < groupList.Length; groupCounter++)
            {
                StationMonitorSubmission.Group submissionGroup = groupList[groupCounter];
                StationMonitorGroup stationMonitorGroup = new StationMonitorGroup(submissionGroup.StationMonitorGroupID);

                //initialize as good
                submissionGroup.ValidRecord = true;

                //if monitor type is NOT morningshow then if the group IS morning show don't show it
                if (!stationMonitorType.IncludeMorningShow)
                {
                    if (stationMonitorGroup.IsMorningShowType)
                    {
                        submissionGroup.ValidRecord = false;
                    }
                }

                switch (cmmStation.IHeartProgrammingTypeID)
                {
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC:
                        if (!stationMonitorGroup.ShowFormatCenter)
                        {
                            submissionGroup.ValidRecord = false;
                        }
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM:
                        if (!stationMonitorGroup.ShowCustom)
                        {
                            submissionGroup.ValidRecord = false;
                        }
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_MUSIC:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_SPOKEN_WORD:
                        if (!stationMonitorGroup.ShowLocal)
                        {
                            submissionGroup.ValidRecord = false;
                        }
                        break;
                    default:
                        break;

                }
            }
            groupList = Array.FindAll(groupList, x => x.ValidRecord == true);
            return groupList;
        }

        public static string UpdateEvaluationComments(int stationMonitorSubmissionGroupQuestionID, int evaluationValue, string evaluationComments)
        {
            if (stationMonitorSubmissionGroupQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }

            if (evaluationValue == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a color evaluation");
            }

            CMM.StationMonitorSubmission.Group.Question.Update(stationMonitorSubmissionGroupQuestionID, "Evaluation", evaluationValue);
            CMM.StationMonitorSubmission.Group.Question.Update(stationMonitorSubmissionGroupQuestionID, "EvaluationComments", evaluationComments);
            CMM.StationMonitorSubmission.Group.Question.Update(stationMonitorSubmissionGroupQuestionID, "EvaluationCommentsTime", "getdate()");


            return CMM.JSON.jsonWrite(true, stationMonitorSubmissionGroupQuestionID.ToString());

        }

        public static string UserCheck(int stationMonitorSubmissionID, string monitoredBy, string monitoredByEmail, string monitorDate, string monitorTime, int stationMonitorTypeID, int stationMonitorTemplateID, string broadcastStream)
        {
            //get the app and the help list
            int criticalMassMediaAppID = 199;
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get the submission
            CMM.StationMonitorSubmission stationMonitorSubmission = new StationMonitorSubmission(stationMonitorSubmissionID);

            //do some error checking
            #region
            if (stationMonitorSubmission.StationMonitorSubmissionID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2823));
            }

            if (string.IsNullOrEmpty(monitoredBy))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2824));
            }

            if (string.IsNullOrEmpty(monitoredByEmail))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2825));
            }

            if (string.IsNullOrEmpty(monitorDate))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2909));
            }

            if (string.IsNullOrEmpty(monitorTime))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2908));
            }

            #endregion

            //if there is already data, do nothing
            if (!string.IsNullOrEmpty(stationMonitorSubmission.MonitoredBy))
            {
                return CMM.JSON.jsonWrite(true, stationMonitorSubmission.StationMonitorSubmissionID.ToString());
            }

            //otherwise, let's update
            stationMonitorSubmission.Update("MonitorActualStartTime", "getdate()");
            stationMonitorSubmission.Update("MonitoredBy", monitoredBy);
            stationMonitorSubmission.Update("MonitoredByEmail", monitoredByEmail);
            stationMonitorSubmission.Update("MonitorDate", monitorDate);
            stationMonitorSubmission.Update("MonitorTime", monitorTime);
            stationMonitorSubmission.Update("StationMonitorTypeID", stationMonitorTypeID);
            stationMonitorSubmission.Update("StationMonitorTemplateID", stationMonitorTemplateID);
            stationMonitorSubmission.Update("BroadcastOrStream", broadcastStream);

            //and return
            return CMM.JSON.jsonWrite(true, stationMonitorSubmission.StationMonitorSubmissionID.ToString());


        }
        public static string SubmitMonitor(int stationMonitorSubmissionID, string whatDidYouHearSpecial, string overallEvaluation)
        {
            StationMonitorSubmission stationMonitorSubmission = new StationMonitorSubmission(stationMonitorSubmissionID);
            int currentUserID = Functions.ConnectUserID();
            CMM.Personnel currentUser = new Personnel(currentUserID);

            if (stationMonitorSubmission.StationMonitorSubmissionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "There is a problem");
            }

            if (!string.IsNullOrEmpty(stationMonitorSubmission.DateSubmitted))
            {
                return CMM.JSON.jsonWrite(false, "This monitor has already been submitted");
            }


            stationMonitorSubmission.Update("DateSubmitted", "getdate()");
            stationMonitorSubmission.Update("WhatDidYouHearSpecial", whatDidYouHearSpecial);
            stationMonitorSubmission.Update("OverallEvaluation", overallEvaluation);

            //get reference to the station 
            CMM.Station cmmStation = new Station(stationMonitorSubmission.CMMStationID);

            //update the last station monitor date
            string todaysDate = Functions.Today();
            cmmStation.Update("LastStationMonitorDate", todaysDate);

            //add submission to station monitor report
            #region
            //build the report name
            string reportDate = Functions.cmm_date(stationMonitorSubmission.MonitorDate);
            if (string.IsNullOrEmpty(reportDate))
            {
                reportDate = Functions.cmm_date(stationMonitorSubmission.DateAdded);
            }

            string reportTime = stationMonitorSubmission.MonitorTime;
            if (string.IsNullOrEmpty(reportTime))
            {
                reportTime = Functions.cmm_time(stationMonitorSubmission.DateAdded);
            }
            string reportMonth = Functions.cmm_leadingZeros(Functions.GetMonthNumber(reportDate), 2);
            string reportDay = Functions.cmm_leadingZeros(Functions.GetDayOfMonth(reportDate), 2);
            int reportYear = Functions.GetYear(reportDate);

            string monitorReportName = "";
            monitorReportName = reportMonth + "-" + reportDay + "-" + reportYear + " " + stationMonitorSubmission.WriteCompetitorStationName() + " Station Monitor (" + reportTime + ")";

            StationMonitorReport addStationMonitorReport = new StationMonitorReport();
            addStationMonitorReport.StationMonitorSubmissionID = stationMonitorSubmissionID;
            addStationMonitorReport.AddedBy = stationMonitorSubmission.AddedBy;
            addStationMonitorReport.StationMonitorReportName = monitorReportName;
            addStationMonitorReport.StationID = cmmStation.StationID;
            addStationMonitorReport.Year = reportYear;
            addStationMonitorReport.DayOfMonth = Functions.cmm_cint(reportDay);
            addStationMonitorReport.Month = Functions.cmm_cint(reportMonth);
            addStationMonitorReport.Add();
            #endregion

            //let's build the eamils
            #region
            string emailList = "";

            //get program director list
            string programDirectorEmailList = "";
            string programDirectorNameList = "";

            string programDirectorList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Program Director", "id");
            string[] personnelList = Functions.Split(programDirectorList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    if (!string.IsNullOrEmpty(programDirectorEmailList))
                    {
                        programDirectorEmailList += ";";
                    }

                    if (!string.IsNullOrEmpty(programDirectorNameList))
                    {
                        programDirectorNameList += "/";
                    }

                    emailList += personnel.Email;
                    programDirectorEmailList += personnel.Email;
                    programDirectorNameList += personnel.Name;
                }
            }

            //get evpp list
            string evppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP", "id");
            personnelList = Functions.Split(evppList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;
                }
            }

            //get svpp list
            string svppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "SVPP", "id");
            personnelList = Functions.Split(svppList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;
                }
            }

            //send out the basic email
            #region
            CMM.Email email = new Email(Email.CONNECT, 231);
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            email.Message = Functions.cmm_replace(email.Message, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            email.Message = Functions.cmm_replace(email.Message, "[DATE]", Functions.cmm_date(stationMonitorSubmission.MonitorDate));
            email.Message = Functions.cmm_replace(email.Message, "[TIME]", stationMonitorSubmission.MonitorTime);
            email.Message = Functions.cmm_replace(email.Message, "[MONITORED_BY]", stationMonitorSubmission.MonitoredBy);
            string viewLink = stationMonitorSubmission.GetViewLink();
            email.Message = Functions.cmm_replace(email.Message, "[MONITOR_LINK]", viewLink);
            email.Message = Functions.cmm_replace(email.Message, "[TEMP_EMAIL_LIST]", emailList);
            email.From = stationMonitorSubmission.MonitoredByEmail;
            email.To = emailList;
            email.Send();
            #endregion

            //send out the PD one
            #region
            CMM.Email emailProgramDirector = new Email(Email.CONNECT, 234);
            emailProgramDirector.Subject = Functions.cmm_replace(emailProgramDirector.Subject, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            emailProgramDirector.Message = Functions.cmm_replace(emailProgramDirector.Message, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            emailProgramDirector.Message = Functions.cmm_replace(emailProgramDirector.Message, "[NAME]", programDirectorNameList);
            emailProgramDirector.Message = Functions.cmm_replace(emailProgramDirector.Message, "[DATE]", Functions.cmm_date(stationMonitorSubmission.MonitorDate));
            emailProgramDirector.Message = Functions.cmm_replace(emailProgramDirector.Message, "[TIME]", stationMonitorSubmission.MonitorTime);
            string viewLinkProgramDirector = stationMonitorSubmission.GetViewLink(true);
            emailProgramDirector.Message = Functions.cmm_replace(emailProgramDirector.Message, "[MONITOR_LINK]", viewLinkProgramDirector);
            emailProgramDirector.From = stationMonitorSubmission.MonitoredByEmail;
            emailProgramDirector.To = programDirectorEmailList;
            emailProgramDirector.Send();
            #endregion
            #endregion  //emails


            //all good
            return CMM.JSON.jsonWrite(true, stationMonitorSubmission.StationMonitorSubmissionID.ToString());

        }

        public static void SendActionPlanEnteredEmail(int stationMonitorSubmissionID)
        {
            StationMonitorSubmission stationMonitorSubmission = new StationMonitorSubmission(stationMonitorSubmissionID);
            CMM.Station cmmStation = new Station(stationMonitorSubmission.CMMStationID);
            int currentUserID = Functions.ConnectUserID();
            CMM.Personnel currentUser = new Personnel(currentUserID);

            string emailList = "";

            //get program director list
            string programDirectorList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Program Director", "id");
            string[] personnelList = Functions.Split(programDirectorList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;
                }
            }

            //get evpp list
            string evppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP", "id");
            personnelList = Functions.Split(evppList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;
                }
            }

            //get svpp list
            string svppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "SVPP", "id");
            personnelList = Functions.Split(svppList, ";");
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                Personnel personnel = new Personnel(personnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;
                }
            }

            //send out the basic email
            #region
            CMM.Email email = new Email(Email.CONNECT, 232);
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            email.Message = Functions.cmm_replace(email.Message, "[STATION]", stationMonitorSubmission.WriteCompetitorStationName());
            string viewLink = stationMonitorSubmission.GetViewLink();
            email.Message = Functions.cmm_replace(email.Message, "[MONITOR_LINK]", viewLink);
            email.Message = Functions.cmm_replace(email.Message, "[TEMP_EMAIL_LIST]", emailList);
            email.From = stationMonitorSubmission.MonitoredByEmail;
            email.To = emailList;
            email.Send();
            #endregion

        }
        #endregion


        public class Group
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 544;
            /*************************************************************************/

            public int StationMonitorSubmissionGroupID = 0;
            public int StationMonitorSubmissionID = 0;
            public int StationMonitorGroupID = 0;
            public int ShowOrder = 0;

            public StationMonitorGroup StationMonitorGroup = new StationMonitorGroup();
            public StationMonitorSubmission.Group.Question[] QuestionList = null;

            /*************************************************************************/
            public bool ValidRecord = false;
            #endregion

            #region
            public Group()
            {

            }
            public Group(int stationMonitorSubmissionGroupID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "StationMonitorSubmission.Group(int)";

                try
                {
                    data.StoredProcedure = "StationMonitorSubmission_Process";
                    data.AddParam("@Type", "station-monitor-submission-group-information");
                    data.AddParam("@StationMonitorSubmissionGroupID", stationMonitorSubmissionGroupID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, localFunction);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("stationMonitorSubmissionGroupID", stationMonitorSubmissionGroupID);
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
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "StationMonitorSubmission.LoadRecord(" + function + ")";

                try
                {
                    this.StationMonitorSubmissionGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionGroupID", localFunction));
                    this.StationMonitorSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionID", localFunction));
                    this.StationMonitorGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupID", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(StationMonitorSubmission.Group.MasterTableID, fieldName, this.StationMonitorSubmissionGroupID, fieldValue, trackChanges);
            }
            public static string Update(int stationMonitorSubmissionGroupID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                StationMonitorSubmission.Group record = new StationMonitorSubmission.Group(stationMonitorSubmissionGroupID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static string Remove(int stationMonitorSubmissionGroupID)
            {
                StationMonitorSubmission.Group record = new StationMonitorSubmission.Group(stationMonitorSubmissionGroupID);
                return record.Remove();
            }
            public string Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public string Add()
            {
                string localFunction = "StationMonitorSubmission.Group.Add()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "StationMonitorSubmission_Process";
                    data.AddParam("@Type", "station-monitor-submission-group-add");
                    data.AddParam("@StationMonitorSubmissionID", this.StationMonitorSubmissionID);
                    data.AddParam("@StationMonitorGroupID", this.StationMonitorGroupID);
                    data.AddParam("@ShowOrder", this.ShowOrder);
                    this.StationMonitorSubmissionGroupID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.StationMonitorSubmissionGroupID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.StationMonitorSubmissionGroupID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                }


            }
            #endregion

            public void GetQuestionList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "this.GetQuestionList()";

                try
                {

                    data.StoredProcedure = "StationMonitorSubmission_Process";
                    data.AddParam("@Type", "station-monitor-submission-group-question-list");
                    data.AddParam("@StationMonitorSubmissionGroupID", this.StationMonitorSubmissionGroupID);
                    dt = data.GetData(true, localFunction);
                    this.QuestionList = new StationMonitorSubmission.Group.Question[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        this.QuestionList[counter] = new StationMonitorSubmission.Group.Question();
                        this.QuestionList[counter].LoadRecord(row, localFunction);

                        this.QuestionList[counter].StationMonitorGroupQuestion = new StationMonitorGroup.Question();
                        this.QuestionList[counter].StationMonitorGroupQuestion.LoadRecord(row, localFunction);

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

            }


            public class Question
            {
                #region
                /*************************************************************************/
                public const int MasterTableID = 545;
                /*************************************************************************/

                public int StationMonitorSubmissionGroupQuestionID = 0;
                public int StationMonitorSubmissionGroupID = 0;
                public int StationMonitorGroupQuestionID = 0;
                public int ShowOrder = 0;

                public int Evaluation = 0;
                public string EvaluationComments = "";
                public string EvaluationCommentsTime = "";

                public string ReviewerStatus = "";
                public string ReviewerComments = "";
                public string FollowUpComments = "";


                public int Hour1Evaluation = 0;
                public string Hour1Comments = "";
                public string Hour1CommentsTime = "";

                public StationMonitorGroup.Question StationMonitorGroupQuestion = new StationMonitorGroup.Question();

                /*************************************************************************/
                public bool ValidRecord = false;
                #endregion

                #region
                public Question()
                {

                }
                public Question(int stationMonitorSubmissionGroupQuestionID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    string localFunction = "StationMonitorSubmission.Group.Question(int)";

                    try
                    {
                        data.StoredProcedure = "StationMonitorSubmission_Process";
                        data.AddParam("@Type", "station-monitor-submission-group-question-information");
                        data.AddParam("@StationMonitorSubmissionGroupQuestionID", stationMonitorSubmissionGroupQuestionID);
                        dt = data.GetData(true, localFunction);
                        foreach (DataRow row in dt.Rows)
                        {
                            this.LoadRecord(row, localFunction);
                            break;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("stationMonitorSubmissionGroupQuestionID", stationMonitorSubmissionGroupQuestionID);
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
                #endregion

                #region
                public void LoadRecord(DataRow row, string function)
                {
                    string localFunction = "StationMonitorSubmission.Group.Question.LoadRecord(" + function + ")";

                    try
                    {
                        this.StationMonitorSubmissionGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionGroupQuestionID", localFunction));
                        this.StationMonitorSubmissionGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionGroupID", localFunction));
                        this.StationMonitorGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupQuestionID", localFunction));
                        this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                        this.Evaluation = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Evaluation", localFunction));
                        this.EvaluationComments = DatabaseConnect.DataRowField(row, "EvaluationComments", localFunction);
                        this.EvaluationCommentsTime = DatabaseConnect.DataRowField(row, "EvaluationCommentsTime", localFunction);

                        this.ReviewerStatus = DatabaseConnect.DataRowField(row, "ReviewerStatus", localFunction);
                        this.ReviewerComments = DatabaseConnect.DataRowField(row, "ReviewerComments", localFunction);

                        this.FollowUpComments = DatabaseConnect.DataRowField(row, "FollowUpComments", localFunction);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();

                    }
                }
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
                public void Update(string fieldName, object fieldValue, bool trackChanges = false)
                {
                    CMM.Data.UpdateField(StationMonitorSubmission.Group.Question.MasterTableID, fieldName, this.StationMonitorSubmissionGroupQuestionID, fieldValue, trackChanges);
                }
                public static string Update(int stationMonitorSubmissionGroupQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
                {
                    StationMonitorSubmission.Group.Question record = new StationMonitorSubmission.Group.Question(stationMonitorSubmissionGroupQuestionID);
                    record.Update(fieldName, fieldValue, trackChanges);
                    return CMM.JSON.jsonWrite(true, "success");
                }
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
                public static string Remove(int stationMonitorSubmissionGroupQuestionID)
                {
                    StationMonitorSubmission.Group.Question record = new StationMonitorSubmission.Group.Question(stationMonitorSubmissionGroupQuestionID);
                    return record.Remove();
                }
                public string Remove()
                {
                    this.Update("DateRemoved", "getdate()");
                    this.Update("RemovedBy", Functions.CurrentUser());
                    return CMM.JSON.jsonWrite(true, "success");
                }
                //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
                public string Add()
                {
                    string localFunction = "StationMonitorSubmission.Group.Question.Add()";

                    DatabaseConnect data = new DatabaseConnect();
                    try
                    {
                        data.StoredProcedure = "StationMonitorSubmission_Process";
                        data.AddParam("@Type", "station-monitor-submission-group-question-add");
                        data.AddParam("@StationMonitorSubmissionGroupID", this.StationMonitorSubmissionGroupID);
                        data.AddParam("@StationMonitorGroupQuestionID", this.StationMonitorGroupQuestionID);
                        data.AddParam("@ShowOrder", this.ShowOrder);
                        this.StationMonitorSubmissionGroupID = data.NewID(true);
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();

                        return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                    }
                    finally
                    {
                        data.Dispose();
                    }

                    if (this.StationMonitorSubmissionGroupQuestionID > 0)
                    {
                        return CMM.JSON.jsonWrite(true, this.StationMonitorSubmissionGroupQuestionID.ToString());
                    }
                    else
                    {
                        return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
                    }


                }
                #endregion




            }
        }

        public class FollowUpDues
        {   /*************************************************************************/
            private const int CriticalMassMediaAppID = 70;
            /*************************************************************************/


            public static StationMonitorSubmission[] FollowUpDataGetList()
            { //this will get a list of submissions that have been entered by the follow ups haven't been completed
                int numDays = Functions.cmm_cint(GlobalSettings.GetValue(299));

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationMonitorSubmission[] list = null;
                int counter = 0;
                string localFunction = "FollowUpDueProcess.List()";

                try
                {

                    data.StoredProcedure = "StationMonitorSubmission_Process";
                    data.AddParam("@Type", "station-monitor-submission-list-no-followups");
                    data.AddParam("@NumDays", numDays);
                    dt = data.GetData(true, localFunction);
                    list = new StationMonitorSubmission[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new StationMonitorSubmission();
                        list[counter].LoadRecord(row, localFunction);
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
            public static void FollowUpDueProcess()
            {
                DateTime startTime = DateTime.Now;
                DateTime endTime = DateTime.Now;

                //check if we should run the application
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //if we don't allow processing then abort
                if ((!cmmProcessingApp.AllowProcessing()))
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }
                #endregion
                StationMonitorSubmission[] stationMonitorSubmissionList = FollowUpDataGetList();

                for (int counter = 0; counter < stationMonitorSubmissionList.Length; counter++)
                {
                    StationMonitorSubmission stationMonitorSubmission = stationMonitorSubmissionList[counter];
                    FollowUpDueSendEmail(stationMonitorSubmission);
                }
            }
            public static void FollowUpDueSendEmail(StationMonitorSubmission stationMonitor)
            {
                //get the station
                CMM.Station cmmStation = new Station(stationMonitor.CMMStationID);

                //get program director list
                string programDirectorEmailList = "";
                string programDirectorList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Program Director", "id");
                string[] personnelList = Functions.Split(programDirectorList, ";");
                for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
                {
                    int personnelID = Functions.cmm_cint(personnelList[personnelCounter]);
                    Personnel personnel = new Personnel(personnelID);

                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        if (!string.IsNullOrEmpty(programDirectorEmailList))
                        {
                            programDirectorEmailList += ";";
                        }
                        programDirectorEmailList += personnel.Email;
                    }
                }

                //send out the basic email
                #region
                CMM.Email email = new Email(Email.CONNECT, 236);
                email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", stationMonitor.WriteCompetitorStationName());
                email.Message = Functions.cmm_replace(email.Message, "[STATION]", stationMonitor.WriteCompetitorStationName());
                email.Message = Functions.cmm_replace(email.Message, "[MONITORED_DATE]", Functions.cmm_date(stationMonitor.MonitorDate));
                email.Message = Functions.cmm_replace(email.Message, "[MONITORED_TIME]", stationMonitor.MonitorTime);
                string viewLink = stationMonitor.GetViewLink(true);
                email.Message = Functions.cmm_replace(email.Message, "[MONITOR_LINK]", viewLink);
                email.To = programDirectorEmailList;
                email.Send();
                #endregion
            }
            public static void FollowUpDueSendEmail(int stationMonitorSubmissionID)
            {
                StationMonitorSubmission stationMonitorSubmission = new StationMonitorSubmission(stationMonitorSubmissionID);
                FollowUpDueSendEmail(stationMonitorSubmission);
            }
        }
        public class Excel
        {

            public static CMM.FileDownloadLog CreateReport(int stationMonitorSubmissionID)
            {
                int personnelID = CMM.Functions.ConnectUserID();
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationMonitorReport.CriticalMassMediaAppID);
                int worksheetCounter = 0;

                CMM.StationMonitorSubmission stationMonitorSubmission = new StationMonitorSubmission(stationMonitorSubmissionID);
                stationMonitorSubmission.GetGroupQuestionList();
                CMM.Station cmmStation = new CMM.Station(stationMonitorSubmission.CMMStationID);

                //setup excel
                string excelFileName = "Station Monitor - " + cmmStation.StationName + "_" + Functions.DateTimeStamp() + ".xlsx";

                string filePath = Globals.ClientSaveAsPath() + personnelID + "//";
                Functions.DirectoryCreate(filePath);

                filePath += cmmApp.DownloadFileTypeFolder + "/";
                Functions.DirectoryCreate(filePath);

                string fullFilePathName = filePath + excelFileName;
                string tabName = cmmStation.StationName;
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFilePathName, false);
                cmmExcel.UpdateTabName("Station Monitor");
                cmmExcel.SetUser(personnelID);
                cmmExcel.CreateStyle("STATION_MONITOR_EVALUATION_0");
                cmmExcel.CreateStyle("STATION_MONITOR_EVALUATION_1");
                cmmExcel.CreateStyle("STATION_MONITOR_EVALUATION_2");
                cmmExcel.CreateStyle("STATION_MONITOR_EVALUATION_3");
                cmmExcel.CreateStyle("STATION_MONITOR_EVALUATION_4");


                int rowIndex = -1;

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 1, "Station: " + cmmStation.StationName);
                IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(cmmStation.IHeartProgrammingTypeID);
                string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                cmmExcel.WriteCellData(rowIndex, 2, "Station Type: " + stationStatusType);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 1, "Monitored Date: " + Functions.cmm_date(stationMonitorSubmission.MonitorDate));
                cmmExcel.WriteCellData(rowIndex, 2, "Actual Monitor Time: " + stationMonitorSubmission.MonitorActualStartTime);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 1, "Monitored Time: " + stationMonitorSubmission.MonitorTime);
                cmmExcel.WriteCellData(rowIndex, 2, "Broadcast/Stream: " + stationMonitorSubmission.GetBroadcastStreamName());

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 1, "Monitored By: " + stationMonitorSubmission.MonitoredBy);
                CMM.StationMonitorType stationMonitorType = new CMM.StationMonitorType(stationMonitorSubmission.StationMonitorTypeID);
                cmmExcel.WriteCellData(rowIndex, 2, "Monitor Type: " + stationMonitorType.StationMonitorTypeName);



                //two blank liknes
                rowIndex++;
                rowIndex++;

                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, 0, "", "", 75);
                cmmExcel.WriteCellHeader(rowIndex, 1, "Group", "", 325);
                cmmExcel.WriteCellHeader(rowIndex, 2, "Element", "", 550);
                cmmExcel.WriteCellHeader(rowIndex, 3, "Response", "", 550);

                for (int groupCounter = 0; groupCounter < stationMonitorSubmission.GroupList.Length; groupCounter++)
                {
                    CMM.StationMonitorSubmission.Group submissionGroup = stationMonitorSubmission.GroupList[groupCounter];

                    CMM.StationMonitorGroup groupRecord = submissionGroup.StationMonitorGroup;

                    for (int questionCounter = 0; questionCounter < submissionGroup.QuestionList.Length; questionCounter++)
                    {
                        CMM.StationMonitorSubmission.Group.Question submissionQuestion = submissionGroup.QuestionList[questionCounter];

                        CMM.StationMonitorGroup.Question questionRecord = submissionQuestion.StationMonitorGroupQuestion;

                        rowIndex++;

                        string evaluationStyle = "STATION_MONITOR_EVALUATION_" + submissionQuestion.Evaluation;
                        cmmExcel.WriteCellData(rowIndex, 0, "", "", evaluationStyle);
                        cmmExcel.WriteCellData(rowIndex, 1, groupRecord.StationMonitorGroupName);
                        cmmExcel.WriteCellData(rowIndex, 2, questionRecord.StationMonitorQuestion);
                        cmmExcel.WriteCellData(rowIndex, 3, submissionQuestion.EvaluationComments);
                    }
                }




                //now to the follow up sheet
                //creat new sheet
                CMM.StationMonitorSubmissionFollowUp[] followUpList = CMM.StationMonitorSubmissionFollowUp.List(stationMonitorSubmissionID);
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Follow Ups");
                rowIndex = -1;

                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, 0, "Follow Ups", "", 325);
                for (int counter = 0; counter < followUpList.Length; counter++)
                {
                    CMM.StationMonitorSubmissionFollowUp followUp = followUpList[counter];

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, followUp.StationMonitorSubmissionActionPlanText);

                }


                cmmExcel.Save();


                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = CMM.StationMonitorReport.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;
            }
        }



        public class XML
        {

            public int FormatID = 0;
            public string FormatName = "";

            public int StationMonitorGroupID = 0;
            public string StationMonitorGroupName = "";

            public int StationMonitorGroupQuestionID = 0;
            public string StationMonitorQuestion = "";

            public int TimesUsed = 0;

            public XML()
            {

            }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "StationMonitorSubmission.XML.LoadRecord(" + function + ")";
                try
                {
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                    this.FormatName = DatabaseConnect.DataRowField(row, "FormatName", function);

                    this.StationMonitorGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupID", function));
                    this.StationMonitorGroupName = DatabaseConnect.DataRowField(row, "StationMonitorGroupName", function);

                    this.StationMonitorGroupQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorGroupQuestionID", function));
                    this.StationMonitorQuestion = DatabaseConnect.DataRowField(row, "StationMonitorQuestion", function);

                    this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }

            public static StationMonitorSubmission.XML[] GetDataList()
            {
                string localFunction = "StationMonitorSubmission.XML.GetDataList()";
                int numRows = 0;
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                StationMonitorSubmission.XML[] theList = new StationMonitorSubmission.XML[0];

                try
                {
                    data.StoredProcedure = "StationMonitorSubmission_Process";
                    data.AddParam("@Type", "station-monitor-format-question-list");
                    dt = data.GetData(true, localFunction);
                    numRows = dt.Rows.Count;
                    theList = new StationMonitorSubmission.XML[numRows];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new StationMonitorSubmission.XML();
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
                    dt.Dispose();
                    data.Dispose();
                }

                return theList;
            }

            public static string GetData()
            {
                //get the lis
                StationMonitorSubmission.XML[] dataList = GetDataList();

                System.Xml.Serialization.XmlSerializer finalSerializer = null;
                string finalXML = "";

                finalSerializer = new System.Xml.Serialization.XmlSerializer(dataList.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, dataList);
                    finalXML = textWriter.ToString();
                }
                return finalXML;
            }
        }
    }
}
