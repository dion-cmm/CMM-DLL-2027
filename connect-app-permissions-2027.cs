using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace CMM
{
    /// <summary>
    /// Mirrors V2027/data/apps.sample.json (Connect V2027 app list).
    /// Uses System.Web.Script.Serialization (built into .NET 4.8, System.Web.Extensions).
    /// Field names are camelCase on purpose so they match the JSON keys exactly.
    /// </summary>
    public class CriticalConnectAppPermsions2027
    {
        /**************************************************************************************************************************/
        /*    VARIABLES  */
        /**************************************************************************************************************************/
        #region
        public int version = 1;
        public string generated = DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mm:sszzz");   //2026-12-11T08:55:00-05:00
        public UserInfo user = new UserInfo();
        public List<Section> sections = new List<Section>();
        public List<App> apps = new List<App>();
        #endregion

        /**************************************************************************************************************************/
        /*    NESTED CLASSES  */
        /**************************************************************************************************************************/
        #region
        public class UserInfo
        {
            public int personnelId = 0;
            public string name = "";
            public bool isCmmEmployee = false;
            public bool isDion = false;
            public string theme = "";

        }

        public class Section
        {
            public string id = "";            //priority, ratings, additional, submit, other, cmm, dionadmin, dion
            public string title = "";         //Priority Apps, Market Ratings Reports, ...
            public int order = 0;
            public string audience = null;    //null = everyone, "cmm", "personnel:36353"
        }

        public class App
        {
            public int id = 0;                //CriticalMassMediaAppID
            public string name = "";
            public string section = "";       //Section.id
            public int order = 0;
            public string url = "";
            public string target = "_self";   //_self, _blank
            public string icon = "";          //Bootstrap icon class, e.g. bi-bar-chart-line
            public string description = "";
            public List<string> keywords = new List<string>();
            public bool favorite = false;
            public string status = "live";    //live, beta
            public string size = "normal";    //normal, wide
        }
        #endregion

        /**************************************************************************************************************************/
        /*    CONSTRUCTOR  */
        /**************************************************************************************************************************/
        #region
        public CriticalConnectAppPermsions2027() { }
        #endregion

        /**************************************************************************************************************************/
        /*    METHODS  */
        /**************************************************************************************************************************/
        #region
        public string ToJson()
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            return serializer.Serialize(this);
        }

        public static CriticalConnectAppPermsions2027 FromJson(string json)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = int.MaxValue;
            return serializer.Deserialize<CriticalConnectAppPermsions2027>(json);
        }

        public Section AddSection(string id, string title, int order, string audience = null)
        {
            Section section = new Section { id = id, title = title, order = order, audience = audience };
            sections.Add(section);
            return section;
        }

        public App AddApp1(int id, string name, string sectionID, int order, string url, string icon,
                          string target = "_self", string status = "live", string size = "normal",
                          bool favorite = false, string description = "")
        {
            App app = new App
            {
                id = id,
                name = name,
                section = sectionID,
                order = order,
                url = url,
                icon = icon,
                target = target,
                status = status,
                size = size,
                favorite = favorite,
                description = description,
                keywords = BuildKeywords(name)
            };
            apps.Add(app);
            return app;
        }

        //lower-case words from the app name, e.g. "Your Ratings Reports" -> your, ratings, reports
        public static List<string> BuildKeywords(string name)
        {
            return System.Text.RegularExpressions.Regex.Split(name.ToLower(), "[^a-z0-9]+")
                         .Where(x => x.Length > 0).ToList();
        }
        #endregion

        /**************************************************************************************************************************/
        /*    BUILD FOR A PERSON  */
        /**************************************************************************************************************************/
        #region
        //Builds the apps.json for a person using the same access checks as the Connect home page (index.aspx).
        //App details (name, url, icon, keywords, size, ...) come from the template file apps.sample.json
        //  samplePath = full path of apps.sample.json (V2027\data\apps.sample.json)
        public static CriticalConnectAppPermsions2027 BuildForPerson(int personnelID, string samplePath)
        {
            if (string.IsNullOrEmpty(samplePath))
            {
                samplePath = "N:\\Websites\\connect.criticalmassmedia.com\\V2027\\data\\apps.sample.json";
            }
            //the template: sections + every app definition
            CriticalConnectAppPermsions2027 sample = FromJson(System.IO.File.ReadAllText(samplePath));

            CMM.Personnel personnel = new CMM.Personnel(personnelID);
            CMM.ConnectPermissions[] permissionList = CMM.ConnectPermissions.GetPermissionList(personnelID);
            CMM.CriticalMassMediaApp[] favoriteList = CMM.CriticalMassMediaApp.FavoriteList(personnelID);

            CriticalConnectAppPermsions2027 result = new CriticalConnectAppPermsions2027();
            result.user.personnelId = personnel.PersonnelID;
            result.user.name = personnel.Name;
            result.user.isCmmEmployee = personnel.CMMEmployee;
            result.user.isDion = (personnel.PersonnelID == 36353);

            string webTheme = personnel.WebTheme;
            if (string.IsNullOrEmpty(webTheme))
            {
                webTheme = "ihm";   //nothing saved yet -> default theme
            }
            result.user.theme = webTheme;

            //sections this person can see
            foreach (Section section in sample.sections)
            {
                if (AudienceAllowed(section.audience, result.user))
                {
                    result.sections.Add(section);
                }
            }

            //apps this person has access to
            List<App> sampleApps = sample.apps;
            List<App> allowedApps;

            allowedApps = GetAllowedApps(personnel, permissionList, sampleApps);

            //keep only apps whose section this person can see, then mark the favorites
            foreach (App app in allowedApps)
            {
                if (result.sections.Exists(x => x.id == app.section))
                {
                    app.favorite = Array.Exists(favoriteList, x => x.CriticalMassMediaAppID == app.id);

                    switch (app.id)
                    {
                        case 255: //c5i
                        case 126: //Analysit
                        case 283: //intranet
                            app.target = "_blank";
                            break;
                    }
                                        
                    result.apps.Add(app);
                }
            }

            //sort by the section's order, then the app's order within the section
            result.apps = result.apps
                .OrderBy(x => result.sections.Find(y => y.id == x.section).order)
                .ThenBy(x => x.order)
                .ToList();
            return result;
        }

        //audience: null = everyone, "cmm" = CMM employees, "personnel:36353" = one person
        private static bool AudienceAllowed(string audience, UserInfo user)
        {
            if (string.IsNullOrEmpty(audience)) return true;
            if (audience == "cmm") return user.isCmmEmployee;
            if (audience.StartsWith("personnel:")) return audience == "personnel:" + user.personnelId;
            return false;
        }

        //runs one access check; a failing check means "no access" instead of breaking the whole list
        private static bool Check(Func<bool> access)
        {
            try { return access(); }
            catch { return false; }
        }

        private static List<App> GetAllowedApps(CMM.Personnel personnel, CMM.ConnectPermissions[] permissionList, List<App> sampleApps)
        {
            List<App> allowed = new List<App>();

            Action<bool, int> add = delegate (bool hasAccess, int appID)
            {
                if (!hasAccess) return;
                App app = sampleApps.Find(x => x.id == appID);
                if (app != null && !allowed.Exists(x => x.id == appID)) allowed.Add(app);
            };

            //PRIORITY
            add(Check(() => CMM.ActionPlan.Access(personnel,permissionList)), 32);   //Action Plans
            add(Check(() => CMM.SelectorSync.Connect.Access(personnel,permissionList)), 219);   //Selector Sync
            add(Check(() => CMM.MyStation.Access(personnel)), 174);   //myCMM

            //RATINGS
            add(Check(() => CMM.YourRatingsReport.Connect.Access(personnel)), 256);   //Your Ratings Reports
            add(Check(() => CMM.AQHGrowthChart.Connect.Access(personnel)), 254);   //AQH Growth Chart (Stations)
            add(Check(() => CMM.AQHGrowthChart.Connect.Access(personnel)), 273);   //AQH Growth Chart (Markets)
            add(Check(() => CMM.AtAGlanceReport.Connect.Access(personnel)), 261);   //At A Glance Ranker
            add(Check(() => CMM.CumeDensityReport.Connect.Access(personnel)), 160);   //Cume Density Reports
            add(Check(() => CMM.DaypartContributionDiaryReport.Connect.Access(personnel)), 278);   //Daypart Contribution For Diary
            add(Check(() => CMM.DemoBreakoutReport.Connect.Access(personnel)), 276);   //Demo Breakout Report for Diary
            add(Check(() => CMM.DemoDaypartReport.Connect.Access(personnel)), 190);   //Demo Breakout and Daypart Index Report
            add(Check(() => CMM.EarlyWarningReport.Connect.Access(personnel)), 259);   //Early Warning Reports
            add(Check(() => CMM.IACReport.Connect.Access(personnel)), 12);   //IAC Reports (Custom)
            add(Check(() => CMM.IACTrendReport.Connect.Access(personnel)), 257);   //IAC Market Trend Reports
            add(Check(() => CMM.IHeartTrendReports.Connect.Access(personnel)), 224);   //iHeartTrends Report
            add(Check(() => CMM.TallyReport.Connect.Access(personnel)), 164);   //iHeartTrends - Custom
            add(Check(() => CMM.IHeartTrendReports.Connect.Access(personnel)), 243);   //iHeartTrend Report PDF Request
            add(Check(() => CMM.IHeartTrendsFormatRollup.Connect.Access(personnel)), 272);   //iHeartTrends Format Rollup
            add(Check(() => CMM.KicksAndKissesReport.Connect.Access(personnel)), 161);   //Kicks And Kisses
            add(Check(() => CMM.MarketHighlightReport.Connect.Access(personnel)), 222);   //Market Highlight Reports
            add(Check(() => CMM.MarketTrendsReport.Connect.Access(personnel)), 275);   //Market Trends for Diary
            add(Check(() => CMM.MediaMonitorMeter.ConnectAccess.Access(personnel)), 196);   //Media Monitor Meter Reports
            add(Check(() => CMM.MonthlyCARReport.Connect.Access(personnel)), 260);   //Monthly CAR
            add(Check(() => CMM.NielsenCPR.Connect.Access(personnel,permissionList)), 19);   //Nielsen CPR
            add(Check(() => CMM.InsightReport.Connect.Access(personnel,permissionList)), 18);   //Nielsen Insight Reports
            add(Check(() => CMM.NielsenEBook.Connect.Access(personnel,permissionList)), 277);   //Nielsen eBook
            add(Check(() => CMM.NielsenEarlyMonitorPredictor.ConnectAccess.Access(personnel)), 197);   //Nielsen Early Monitor/Daily Meter
            add(Check(() => CMM.PanelTurnoverReport.Connect.Access(personnel)), 253);   //Panel Turnover Reports
            add(Check(() => CMM.PPMOccasionsReport.Connect.Access(personnel,permissionList)), 241);   //PPM Occasions Report
            add(Check(() => CMM.QuarterHourByQuarterHourDiaryReport.Connect.Access(personnel,permissionList)), 279);   //QH x QH For Diary
            add(Check(() => CMM.QHChartBuilder.Connect.Access(personnel,permissionList)), 21);   //QH Chart Builder Tool
            add(Check(() => CMM.RatingsBuilderReports.Connect.Access(personnel)), 162);   //Ratings Builder Reports
            add(Check(() => CMM.RatingsDashboard.Connect.Access(personnel)), 225);   //Ratings Dashboards
            add(Check(() => CMM.TLRStreamingToolReport.Connect.Access(personnel)), 266);   //TLR Streaming Tool
            add(Check(() => CMM.ToFromReport.Connect.Access(personnel)), 269);   //2From Report

            //ADDITIONAL
            add(Check(() => CMM.AirplayLog.Access(personnel)), 3);   //Airplay Logs
            add(Check(() => CMM.ExposureReportCategoryArchitecture.Access(personnel,permissionList)), 165);   //Architecture X-Ray
            add(Check(() => CMM.ArtistTestingReport.Access(personnel)), 163);   //Artist Testing
            add(Check(() => CMM.BINMeterReport.ConnectAccess.Access(personnel)), 201);   //BIN Meter Report
            add(Check(() => CMM.CalloutCalendar.Access(personnel)), 4);   //Callout Calendars
            add(Check(() => CMM.CalloutMontage.Access(personnel)), 5);   //Callout Montage History
            add(Check(() => CMM.CalloutScreen.Access(personnel)), 6);   //Callout Screen History
            add(Check(() => CMM.ConsolidatedReport.Access(personnel)), 7);   //Consolidated Research
            add(Check(() => CMM.ExposureReportWeb.Access(personnel,permissionList)), 9);   //Exposure Report - Web
            add(Check(() => CMM.GenreAnalysisReport.Connect.Access(personnel)), 194);   //Genre/Era Analysis Report
            add(Check(() => CMM.GSelector.Access(personnel,permissionList)), 10);   //G-Selector - Research Push
            add(Check(() => CMM.IACMashup.Connect.Access(personnel)), 13);   //IAC Mashup
            add(Check(() => CMM.LocalDigitalGoalsReport.Connect.Access(personnel)), 248);   //Local Digital Goals Report
            add(Check(() => CMM.MarcReports.Connect.Access(personnel)), 220);   //Marc Reports
            add(Check(() => CMM.MediabaseSongSpinReport.Access(personnel)), 29);   //Mediabase Song Spin Information
            add(Check(() => CMM.MusicLabPreTesting.ConnectAccess.Access(personnel)), 200);   //Music Lab Pre-Testing Report
            add(Check(() => CMM.MixerPowerSheet.Connect.Access(personnel)), 250);   //Mixer Power Sheet
            add(Check(() => CMM.HookApproval.Access(personnel)), 17);   //New Hook Approval
            add(Check(() => CMM.NielsenMarketReportList.Connect.Access(personnel)), 239);   //Nielsen Market Report Permissions Report
            add(Check(() => CMM.PresetByStationReport.Connect.Access(personnel)), 249);   //Preset By Station Report
            add(Check(() => CMM.ProjectTracker.Connect.Access(personnel)), 247);   //Project Tracker
            add(Check(() => CMM.ConsolidatedPush.Access(personnel,permissionList)), 20);   //PUSH Report - Consolidated
            add(Check(() => CMM.PushNotificationIHeart.Access(personnel)), 157);   //Push Notifications
            add(Check(() => CMM.ReachFrequency.Connect.Access(personnel)), 216);   //Reach & Frequency
            add(Check(() => CMM.ResearchMashup.Access(personnel)), 22);   //Research Mashup
            add(Check(() => CMM.SideBySideLog.Access(personnel,permissionList)), 25);   //Side By Side Logs
            add(Check(() => CMM.SocialMediaAccount.Access(personnel,permissionList)), 26);   //Social Media Accounts
            add(Check(() => CMM.SongAveraging.Access(personnel,permissionList)), 27);   //Song Averaging
            add(Check(() => CMM.SongHistory.Access(personnel)), 28);   //Song History
            add(Check(() => CMM.SongRotationTracker.Access(personnel)), 127);   //Song Rotation Tracker
            add(Check(() => CMM.SongsToBeAddedSurveyRequest.Access(personnel)), 144);   //Songs To Be Added Survey (Request/Admin)
            add(Check(() => CMM.SpinsToExcel.Access(personnel)), 31);   //Spins/Other Fields To Your Excel
            add(Check(() => CMM.StationMonitorReport.ConnectAccess.Access(personnel)), 199);   //Station Monitor Report
            add(Check(() => CMM.StationReview.Access(personnel)), 148);   //Station Review
            add(Check(() => CMM.TableauFeedbackRequest.Connect.Access(personnel)), 287);   //Tableau Feedback And Requests
            add(Check(() => CMM.Transcripts.Connect.Access(personnel)), 288);   //Transcripts
            add(Check(() => CMM.TritonDigitalListeningMonthlyReport.Access(personnel)), 186);   //Triton Digital Listening Data
            add(Check(() => CMM.TritonDigitalYOY.Access(personnel)), 188);   //Triton Digital YoY Data: All Formats
            add(Check(() => CMM.TritonDigitaTalentMonthlyComplete.Connect.Access(personnel)), 212);   //Triton Monthly Talent Complete Report
            add(Check(() => CMM.VoiceTrackReport.Connect.Access(personnel)), 223);   //Voice Tracker Report

            //SUBMIT
            add(Check(() => CMM.CreativeTesting.Access(personnel)), 33);   //Creative Testing Submission
            add(Check(() => CMM.LocalPerceptual.Access(personnel)), 35);   //Local Perceptual Submissions
            add(Check(() => CMM.OMTSubmission.Access(personnel)), 36);   //OMT Submission
            add(Check(() => CMM.TalentRenewalSubmission.Access(personnel)), 185);   //Talent Renewal Submission

            //OTHER
            add(Check(() => CMM.RequestPermissions.Access(personnel)), 80);   //Request Permissions
            add(Check(() => CMM.ResearchQuestionPortal.Access(personnel)), 38);   //Submit Your Research Questions
            add(Check(() => CMM.OurProducts.Access(personnel)), 82);   //Our Products
            add(Check(() => CMM.EventMeasurementCalendar.Connect.Access(personnel)), 280);   //Event Measurement Calendar

            //SOCIAL MEDIA SUMMARY REPORT (extra link shown under Social Media Accounts)
            add(Check(() => CMM.SocialMediaAccount.Access(personnel, permissionList) && personnel.SocialMediaSummaryReportAccess), 281);

            //CMM ONLY ACCESS
            if (personnel.CMMEmployee)
            {
                foreach (int appID in new int[] { 282, 40, 283, 126, 156, 143, 286, 285, 267, 284 }) add(true, appID);
            }

            //DION ONLY ACCESS / TEST APPS
            if (personnel.PersonnelID == 36353)
            {
                foreach (int appID in new int[] { 255, 290, 292 }) add(true, appID);
            }

            return allowed;
        }
        #endregion
    }
}
