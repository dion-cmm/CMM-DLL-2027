using System;
using System.Data;

namespace CMM
{
    public class Portal
    {
        public const int CriticalMassMediaAppID = 71;

        public static int GetUserID(bool redirect = true)
        {
            int userID = Functions.cmm_cint(CMM.Cookies.GetCookie("PortalUserID"));

            if ((userID == 0) & (redirect))
            {
                Functions.Redirect("index.aspx", true);
            }

            return userID;
        }
        public static string Login(string userName, string password)
        {
            int userID = 0;
            CMM.Personnel personnel = new CMM.Personnel();
            JSONMessage message = new JSONMessage();

            CMM.Cookies.SetCookie("PortalUserID", 0);
            CMM.Cookies.SetCookie("AllAccess", 0);


            if (string.IsNullOrEmpty(userName))
            {
                message.success = false;
                message.message = "You need to enter a username";
                return CMM.JSON.jsonWrite(message.success, message.message);
            }

            if (string.IsNullOrEmpty(password))
            {

                message.success = false;
                message.message = "You need to enter a password";
                return CMM.JSON.jsonWrite(message.success, message.message);
            }

            userID = CMM.Processes.USALogin.PortalUSALogin(userName, password);

            //if we have a USA Login userID
            if (userID > 0)
            {
                personnel = new CMM.Personnel(userID);
            }
            else
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    
                    data.StoredProcedure = "Portal_Process";
                    data.AddParam("@Type", "portal-login");
                    data.AddParam("@UserName", userName);
                    data.AddParam("@Password", password);
                    dt = data.GetData(true, "Personnel.LoadData");

                    foreach (DataRow row in dt.Rows)
                    {
                        personnel.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Portal.Login", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }

            if (personnel.PersonnelID == 0)
            {
                message.success = false;
                message.message = "Your username/password can't be found";

                return CMM.JSON.jsonWrite(message.success, message.message);
            }
            else
            {
                CMM.Cookies.SetCookie("PortalUserID", personnel.PersonnelID);
                CMM.Cookies.SetCookie("AllAccess", Functions.CBoolToNumber(personnel.CMMEmployee));
                message.success = true;
                message.message = personnel.PersonnelID.ToString();
                return CMM.JSON.jsonWrite(message.success, message.message);
            }

        }
        public static string LogOut()
        {
            JSONMessage message = new JSONMessage();

            CMM.Cookies.SetCookie("PortalUserID", 0);
            CMM.Cookies.SetCookie("AllAccess", 0);
            message.success = true;
            message.message = "You have been logged out";
            return CMM.JSON.jsonWrite(message.success, message.message);
        }
        public static ProjectList[] GetProjectList(int surveyPanelID, string searchText = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ProjectList[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-project-list");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Portal.ProjectList");
                theList = new ProjectList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ProjectList();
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
        public static SalesOrderList[] GetSalesOrderList(int surveyPanelID, string searchText = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrderList[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-salesorder-list");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Portal.SalesOrderList");
                theList = new SalesOrderList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SalesOrderList();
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
        public static CompletionReport[] GetCompletionReport(int surveyPanelID, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CompletionReport[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-completion-report");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, "Portal.GetCompletionReport");
                theList = new CompletionReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CompletionReport();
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
        public static StartsReport[] GetStartsReport(int surveyPanelID, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StartsReport[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-starts-report");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, "Portal.GetStartsReport");
                theList = new StartsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new StartsReport();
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
        public static CompletesByMonth[] GetCompletesByMonth(int surveyPanelID, int month, int year)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CompletesByMonth[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-completes-by-month-report");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@Month", month);
                data.AddParam("@Year", year);
                dt = data.GetData(true, "Portal.GetCompletesByMonth");
                theList = new CompletesByMonth[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CompletesByMonth();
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
        public static Quotas[] GetQuotas(int surveyPanelID, int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Quotas[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-quotas");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "Portal.GetQuotas");
                theList = new Quotas[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Quotas();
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
        public static UserSurvey[] GetInProgressList(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-in-progress");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetInProgressList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row,"Portal.GetInProgressList"); 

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


        public static UserSurvey[] GetFullProjecctSurveyPanelList(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;
            string localFunction = "CMM.Portal.GetFullProjecctSurveyPanelList";
            try
            {

                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-full-survey-panel-project-report");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, localFunction);
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, localFunction);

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
        public static UserSurvey[] GetCompletedList(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-completed-records");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetCompletedList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "Portal.GetCompletedList");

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
        public static UserSurvey[] GetQuotaFullList(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-quota-full");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetQuotaFullList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "Portal.GetQuotaFullList");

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
        public static UserSurvey[] GetWalkthroughList(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-walkthrough");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetWalkthroughList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "Portal.GetWalkthroughList");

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
        public static UserSurvey[] GetNotQualifiedOther(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-nq-other");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetNotQualifiedOther");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "Portal.GetNotQualifiedOther");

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
        public static UserSurvey[] GetNotQualifiedNNQ(int surveyPanelID, int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-nnq-records");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "Portal.GetNotQualifiedNNQ");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "Portal.GetNotQualifiedNNQ");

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
        public static SentNotStarted[] GetSentNotStartedList(int surveyPanelID, int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SentNotStarted[] theList = null;
            int counter = 0;
            
            try
            {
               
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-surveypanel-sent-notstarted");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "Portal.GetNotQualifiedNNQ");
                theList = new SentNotStarted[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SentNotStarted();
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
        public static int NumberValidated(int surveyPanelID, int projectID, string startDate = "", string endDate = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            int numValidated = 0;
            try
            {

                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-num-validated-focus-group");
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                numValidated = CMM.Functions.cmm_cint(data.GetField("NumRecords",false,""));
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return numValidated;

        }
      

        public class ProjectList
        {
            public int ProjectID = 0;
            public int SalesOrderID = 0;
             public string ReportDueDate = "";
             public string HooksDueDate = "";
             public string MarketName = "";
            public int SurveysStarted = 0;
            public int SurveysCompleted = 0;
            public int NotQualified = 0;
            public int OtherNotQualified = 0;
            public int QuotaFull = 0;           

            //non--db filed
            public int TotalNotQualified = 0;

            public ProjectList() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                    this.ReportDueDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ReportDueDate"));
                    this.HooksDueDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "HookDueDate"));
                    this.SurveysStarted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysStarted"));
                    this.SurveysCompleted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysCompleted"));
                    this.NotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NotQualified"));
                    this.OtherNotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OtherNotQualified"));
                    this.QuotaFull = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaFull"));
                 
                    //calculate
                    this.TotalNotQualified = this.NotQualified + this.OtherNotQualified + this.QuotaFull;
                    SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
                    Station station = new Station(salesOrder.StationID);
                    Market market = new Market(station.MarketID);
                    this.MarketName = market.MarketName;

                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.ProjectList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }



        }
        public class SalesOrderList
        {
            public int ProjectID = 0;
            public int SalesOrderID = 0;
             public string SalesOrderName = "";
             public string EstimatedOnlineDate = "";
             public string EstimatedOfflineDate = "";
             public string MarketName = "";
            public string OnLineDate = "";
            public int SurveysStarted = 0;
            public int SurveysCompleted = 0;
            public int NotQualified = 0;
            public int OtherNotQualified = 0;
            public int QuotaFull = 0;
            //non--db filed
            public int TotalNotQualified = 0;


            public SalesOrderList() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                    this.EstimatedOnlineDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EstimatedOnlineDate"));
                    this.EstimatedOfflineDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EstimatedOfflineDate"));
                    this.OnLineDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "InFieldDate"));
                    this.SurveysStarted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysStarted"));
                    this.SurveysCompleted = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveysCompleted"));
                    this.NotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NotQualified"));
                    this.OtherNotQualified = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OtherNotQualified"));
                    this.QuotaFull = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaFull"));

                    //calculate
                    this.TotalNotQualified = this.NotQualified + this.OtherNotQualified + this.QuotaFull;

                    SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
                    Station station2 = new Station(salesOrder.StationID);
                    Market market = new Market(station2.MarketID);
                    this.MarketName = market.MarketName;

                    if (!string.IsNullOrEmpty(this.OnLineDate))
                    {
                        this.EstimatedOfflineDate = Functions.DateAdd(this.OnLineDate, "d", 21);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(this.EstimatedOnlineDate))
                        {
                            this.EstimatedOfflineDate = Functions.DateAdd(this.EstimatedOnlineDate, "d", 21);
                        }

                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.ProjectList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

        }
        public class CompletionReport
        {

            public int NumCompletes = 0;
            public int SalesOrderID = 0;
            public int ProjectID = 0;
            public int NumStarts = 0;
             public string SalesOrderName = "";
             public string ProjectName = "";
             public string ProjectType = "";
            public int MarketID = 0;

            //non-db fields
             public string MarketName = "";

            public CompletionReport() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumCompletes"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.NumStarts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStarts"));
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                    this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName");
                    this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName");

                    Market market = new Market(this.MarketID);
                    this.MarketName = market.MarketName;
                                                    
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.CompletionReport.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            
        }
        public class StartsReport
        {

            public int NumStarts = 0;
             public string ProjectName = "";
            public int SalesOrderID = 0;
            public int ProjectID = 0;
             public string SalesOrderName = "";           
             public string ProjectType = "";
            
            public StartsReport() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumStarts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStarts"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName");
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                    this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName");
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.StartsReport.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

        }
        public class CompletesByMonth
        {

             public string SurveyPanelUserID = "";
            public string FinalStatusDate = "";            
             public string MarketName = "";
             public string ProjectType = "";
             public string SalesOrderName = "";
            public int ProjectID = 0;

            public CompletesByMonth() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.SurveyPanelUserID = DatabaseConnect.DataRowField(row, "SurveyPanelUserID");
                    this.FinalStatusDate = DatabaseConnect.DataRowField(row, "FinalStatusDate");                    
                    this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName");
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.CompletesByMonth.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

        }
        public class Quotas
        {
            public int WebCompletes = 0;
            public string QuotaName = "";
            public int WebTarget = 0;
            public int SurveyPanelCompletes = 0;
            public int ProjectID = 0;
            public int QuotaGroupID = 0;
            public int QuotaID = 0;
             public string GroupName = "";
            public bool CounterQuota = false;

            //non-db field
            public int TotalRemaining = 0;

            public Quotas() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.QuotaName = DatabaseConnect.DataRowField(row, "QuotaName");
                    this.WebCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebCompletes"));
                    this.WebTarget = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebTarget"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.SurveyPanelCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                    this.QuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaGroupID"));
                    this.QuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaID"));
                    this.GroupName = DatabaseConnect.DataRowField(row, "GroupName");
                    this.CounterQuota = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CounterQuota"));

                    //calculate
                    this.TotalRemaining = this.WebTarget - this.WebCompletes;
                    
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.Quotas.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
           
        }
        public class SentNotStarted
        {
            public int UserID = 0;
             public string Email = "";

            public SentNotStarted() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.Email = DatabaseConnect.DataRowField(row, "Email");
                    this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Portal.SentNotStarted.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

        }

    }
}
