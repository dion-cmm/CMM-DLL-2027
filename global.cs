using System;
using System.Data;
using System.Configuration;
namespace CMM
{
     public class Globals
    {
        //Database Connection String read from app.config
        public static string DatabaseConnectionString
        {
            get
            {
                string connString = System.Configuration.ConfigurationManager.ConnectionStrings["CriticalMassMediaDB"]?.ConnectionString;
                if (string.IsNullOrEmpty(connString))
                {
                    // Fallback for backward compatibility
                    connString = "Server=CMMSQL01AWS;Database=CriticalMassMedia;User ID=ur_cmm;Password=ur_cmm2017";
                }
                return connString;
            }
        }

        //Personal globals for easiesr use
        public const string MASTER_EMAIL = "dionr@criticalmassmedia.com";
        public const int USER_ADMIN = 36353; //this is dion
        public const string USER_ADMIN_NAME = "Dion";

        public const int USER_MARC_CHASE = 39712;
        public const int USER_BETA_TESTER = 40334;


        public const int CONSOLIDATED_MARKET = 776;
        public const int NATTIONAL_MARKET = 601;
        public const int TOTAL_POP_BREAKOUT_SCALE_ID = 45721;
        public const int MARKET_STUDY_STATION = 22184;
        //-------------------------------------------------------------------------------------//







        //Below are some global variables I use to make readability easier
        #region
        //DELETED = 1.1.25 public const int QUESTIONTYPE_DIAL_3RDPARTY = 101;
        //DELETE = 1.1.25  public const int QUESTIONTYPE_COMPLIANCE = 116;
        //DELETED = 1.1.25 public const int QUESTIONTYPE_SLIDER = 62; //checked 
        //DELETED = 1.1.25 public const int QUESTIONTYPE_MARKET_ROSTER = 86;
        //DELETED = 1.1.25 public const int QUESTIONTYPE_VERBATIM_PHONE = 72; //checked
        //DELETED = 1.1.25 public const int QUESTIONTYPE_FACEOFF_3RDPARTY = 102;
        //delete = 1.2.25  public const int QUESTIONTYPE_BANNER_CHART = 110;
        //delete = 1.1.25  public const int QUESTIONTYPE_MARKET_BY_COUNTY = 88;
        //delete = 1.1.25  public const int QUESTIONTYPE_MEDIA_INTERVAL_VIDEO_RESPONSE_LIST = 96;
        //delete 1.1.25    public const int QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_VERBATIM = 99;
        //delete 1.1.25    public const int QUESTIONTYPE_MEDIA_INTERVAL_VIDEO_VERBATIM = 100;
        //delete 1.1.25    public const int QUESTIONTYPE_COUNTY_ROSTER = 82; //checked 


        public const int QUESTIONTYPE_GROUP = 2;
        public const int QUESTIONTYPE_ROTATE = 3;
        public const int QUESTIONTYPE_COIN_FLIP_GROUP = 97;
        public const int QUESTIONTYPE_SKIP = 5;
        public const int QUESTIONTYPE_FINISHED = 7;
        public const int QUESTIONTYPE_DATAUPDATE = 9;
        public const int QUESTIONTYPE_QUOTACHECK = 10;
        public const int QUESTIONTYPE_COIN_FLIP = 11;
        public const int QUESTIONTYPE_CHECK_AUDIO = 13;
        public const int QUESTIONTYPE_JUMP_TO_LABEL = 15;
        public const int QUESTIONTYPE_MATRIX = 16;
        public const int QUESTIONTYPE_PAGE_BLOCK = 18;
        public const int QUESTIONTYPE_JUMP_TO_LINK = 26;
        public const int QUESTIONTYPE_PROCESS_FINALSTATUS =29;
        public const int QUESTIONTYPE_HEADER = 36;
        public const int QUESTIONTYPE_FG_ROOM = 61; //check
        public const int QUESTIONTYPE_PDF_NOTES = 63; //checked
        public const int QUESTIONTYPE_FG_CLOSING = 64; //checked
        public const int QUESTIONTYPE_STAR_RATING = 65; //che3cked 
        public const int QUESTIONTYPE_FG_DAY_SESSION = 67; //che3cke3d
        public const int QUESTIONTYPE_VERBATIM_TEXT = 68; //checked
        public const int QUESTIONTYPE_VERBATIM_NUMERIC = 69; //checked
        public const int QUESTIONTYPE_VERBATIM_ZIP = 70; //checked
        public const int QUESTIONTYPE_VERBATIM_EMAIL = 71; //checked
        public const int QUESTIONTYPE_PROMPT_PAGE = 73; //checked
        public const int QUESTIONTYPE_DATA_STORE = 59; //checked
        public const int QUESTIONTYPE_HOOKLIST = 75; //checked
        public const int QUESTIONTYPE_VIDEO = 76; //7y6
        public const int QUESTIONTYPE_IMAGE = 77; //checked 
        public const int QUESTIONTYPE_AUDIO = 78; //checke
        public const int QUESTIONTYPE_RESPONSELIST = 79; //checked
        public const int QUESTIONTYPE_STATION_ROSTER = 81; //checked
        public const int QUESTIONTYPE_GLOBAL_PARAMETERS = 83; //checked
        public const int QUESTIONTYPE_LANGUAGE = 84; 
        public const int QUESTIONTYPE_VERBATIM_AGE = 85;
        public const int QUESTIONTYPE_MARKET_BY_ZIP = 87;
        public const int QUESTIONTYPE_VERBATIM_NAME = 89;
        public const int QUESTIONTYPE_FG_DISCUSSION = 91;
        public const int QUESTIONTYPE_HEATMAP_IMAGE = 92;
        public const int QUESTIONTYPE_HEATMAP_AUDIO = 93;
        public const int QUESTIONTYPE_HEATMAP_VIDEO = 94;
        public const int QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST = 95;
      
        public const int QUESTIONTYPE_FG_SCREEN_NAME = 98;
       
      
        public const int QUESTIONTYPE_IMAGE_VERBATIM = 103;
      
        public const int QUESTIONTYPE_VIDEO_VERBATIM = 104;
       public const int QUESTIONTYPE_AUDIO_VERBATIM = 105;
        public const int QUESTIONTYPE_RANKER = 106;
        public const int QUESTIONTYPE_DIAL_CMM_VIDEO = 107;
        public const int QUESTIONTYPE_DIAL_CMM_AUDIO = 108;
        public const int QUESTIONTYPE_SVPP_LIST = 112;
        public const int QUESTIONTYPE_EVPP_LIST = 113;
        public const int QUESTIONTYPE_SURVEY_LINK_VARIABLE = 114;
        public const int QUESTIONTYPE_BREAKOUT = 115;
        public const int QUESTIONTYPE_VERBATIM_COMPUTE = 118;
        public const int QUESTIONTYPE_SURVEY_PANEL_ID = 119;
        public const int QUESTIONTYPE_IP_ADDRESS = 120;
        public const int QUESTIONTYPE_DUPE_CHECK = 121;
        public const int QUESTIONTYPE_DEVICE_TYPE = 122;
        public const int QUESTIONTYPE_ENTRY_LINK_PARAMETER = 123;
        public const int QUESTIONTYPE_VERISOUL = 124;
        public const int QUESTIONTYPE_RANGE_SLIDER = 126;


        //research.fm Opption Types
        public const int OPTION_QUOTAS  = -1;
		public const int OPTION_SURVEYPANELS  = -2;
		public const int OPTION_DATASOURCE = -3;
		public const int OPTION_MARKET  = -4;
		public const int OPTION_WALKTHROUGH = -5;
		public const int OPTION_SURVEYLANGUAGE  = -6;
		public const int OPTION_MARKETBYZIP  = -9;
        public const int OPTION_ANSWER_COUNT = -16;
        public const int OPTION_TEMPLATE_QUESTION = -17;
        public const int OPTION_FOCUSBLOG_ROOM = -18;
        public const int OPTION_FOCUSBLOG_MARKET = -19;
        public const int OPTION_USER_MARKET = -20;
        public const int OPTION_VALIDATE_EMAIL = -21;
        public const int OPTION_USER_SURVEY_MARKET = -22;

        public const int CALLOUT = 4;
		public const int OMT = 103;       
        public const int MUSICMAPPER = 108;
        public const int FOCUSBLOG = 96;
        public const int SCREENER = 12;
        public const int PERCEPTUAL = 9;
        public const int PERCEPTUAL_OTHER = 111;
        public const int OTHERRESEARCH = 70;
        public const int M_AND_M = 115;
        public const int CREATIVE_TESTING = 117;
        public const int TALENT_GPS_STUDY = 118;
      
        public const int DEEP_DIVES = 122;
        public const int MUSIC_MEETING = 131;
       //dion-delete    public const int CUSTOM_CONSOLIDATED_CALLOUT = 132;
       //dion-delete   public const int CUSTOM_CONSOLIDATED_OMT = 133;
        public const int CONSOLIDATED_CALLOUT = 134;
        public const int CONSOLIDATED_OMT = 135;
        public const int STATION_REVIEW = 137;
        public const int NATIONAL_STUDY = 146;
        public const int STATION_MONITOR = 145;

        //race
        public const int RACE_WHITE = 1;
        public const int RACE_BLACK = 2;
        public const int RACE_HISPANIC = 3;
        public const int RACE_ASIAN = 4;
        public const int RACE_OTHER = 5;
        public const int RACE_REFUSED = 6;

	    //language
        public const int LANGUAGE_ENGLISH = 1;
        public const int LANGUAGE_SPANISH = 2;
        public const int LANGUAGE_BOTH = 3;

        //mobile OS Type/LinkTypes
        public const int MOBILE_OS_LINK_EMAIL = 0;
        public const int MOBILE_OS_APPLE = 1;
        public const int MOBILE_OS_ANDROID = 2;
        public const int MOBILE_OS_WINDOWS = 3;
        public const int MOBILE_OS_LINK_WEBSITE = 5;
        public const int MOBILE_OS_APP_UNKNOWN = 98;
        public const int MOBILE_OS_UNKNOWN = 99;
        public const int MOBILE_OS_MFOUR = 6;
        public const int MOBILE_OS_RDG = 7;
        public const int MOBILE_OS_SURVEYPANEL = 8;
        public const int MOBILE_OS_RAWDATA = 9;


        //browsertypes
        public const int BROWSER_TYPE_UNKNOWN = 0;
        public const int BROWSER_TYPE_DESKTOP = 1;
        public const int BROWSER_TYPE_MOBILE_PHONE = 2;
        public const int BROWSER_TYPE_MOBILE_TABLET = 3;
        public const int BROWSER_TYPE_MFOUR = 4;
        public const int BROWSER_TYPE_OTHER = 5;
        public const int BROWSER_TYPE_RDG = 6;

        //disposition code types
        public const int WEB_ACTIVE = 2;
    

        //quota status
        public const int QUOTASTATUS_QUALIFIED = 1;
        public const int QUOTASTATUS_QUOTAFULL = 2;
        public const int QUOTASTATUS_NOTQUALIFIED = 3;
        public const int QUOTASTATUS_NOTPROCESSED = 4;


        //survey panels
        public const int SURVEYPANEL_DEMO = 193;
        public const int SURVEYPANEL_MFOUR = 143;
        public const int SURVEYPANEL_RESEARCHFM = 9;
        public const int SURVEYPANEL_SAMMA = 225;
        public const int SURVEYPANEL_CORNERSTONE = 224;
        public const int SURVEYPANEL_FOCUS_GROUP_PLATFORM = 250;
        public const int SURVEYPANEL_RESEARCHFM_OUTSIDE = 31;
        public const int SURVEYPANEL_WALKTHGROUGH = 10;
        public const int SURVEYPANEL_IHEARTMEDIA = 262;
        public const int SURVEYPANEL_DYNATA = 133;

        //Vendors
        public const int VENDOR_CMM = 1;
       

        //alert variables
        public const int ALERT_TYPE_CREATED = 1;
        public const int ALERT_TYPE_REMOVED = 2;
        public const int ALERT_TYPE_COMPLETED = 3;
        public const int ALERT_TYPE_UPDATED = 4;
        public const int ALERT_TYPE_FIELD_CHANGE = 5;

        public const int ALERT_PRODUCT_TYPE_PROJECT = 1;  //same as table id
        public const int ALERT_PRODUCT_TYPE_SALESORDER = 16; //same as table ID (used to be 2)
        public const int ALERT_PRODUCT_TYPE_STATION = 9;//same as table ID (used to be 3)
        public const int ALERT_PRODUCT_TYPE_PERSONNEL = 8;//same as table ID (used to be 4)
        public const int ALERT_PRODUCT_TYPE_OWNER = 7;//same as table ID 
        public const int ALERT_PRODUCT_TYPE_MARKET = 5;//same as table ID 
        public const int ALERT_PRODUCT_TYPE_SURVEYQUESTION = 44;//same as table ID 

        public const int ALERT_NOTIFCATION_TYPE_TEXT = 1;
        public const int ALERT_NOTIFCATION_TYPE_EMAIL = 2;
        public const int ALERT_NOTIFCATION_TYPE_MYALERT = 3;

       

        //chart options
        public const int CHART_ANNOTATION_OPTION_NONE = 0;
        public const int CHART_ANNOTATION_OPTION_OUTSIDE = 1;
        public const int CHART_ANNOTATION_OPTION_INSIDE = 2;
        public const int CHART_DISPLAY_NUMBER_PERCENTAGE_WITHOUT_SYMBOL = 1;
        public const int CHART_DISPLAY_NUMBER_PERCENTAGE_WITH_SYMBOL = 2;
        public const int CHART_DISPLAY_NUMBER_RECORD_COUNTER = 3;
        public const int CHART_COMBINE_RECORDS_OPTION_NONE = 0;
        public const int CHART_COMBINE_RECORDS_OPTION_VALUES_UNDER_PERCENTAGE = 1;
        public const int CHART_COMBINE_RECORDS_OPTION_VALUES_UNDER_COUNT = 2;
        public const int CHART_COMBINE_RECORDS_OPTION_MANUAL = 3;

        //spins type
        public const int SPINS_TYPE_WEEKAFTER_24HR = 1;
        public const int SPINS_TYPE_WEEKAFTER_6AM_MID = 2;

        //spins coloring
        public const int GUY_COLORING_GREEN = 1;
        public const int GUY_COLORING_BLUE = 2;
        public const int GUY_COLORING_YELLOW = 3;
        public const int GUY_COLORING_ORANGE = 4;
        public const int GUY_COLORING_RED = 5;


        //owners
        public const int OWNER_IHEARTMEDIA = 895;
        public const int ONWER_PPM_IHEARTMEDIA = 3;
        //market
        public const int MARKET_CONSOLIDATED = 776;


        //stylesheet
        public const int IAC_BOOK_OPTION_TYPE_MOST_RECENT = 1;
        public const int IAC_BOOK_OPTION_TYPE_SPECIFIC = 2;

        public const int IAC_STATION_OPTION_ALL = 1;
        public const int IAC_STATION_OPTION_SPECIFIC_STATIONS = 2;
        public const int IAC_STATION_OPTION_BY_BAND = 3;
        public const int IAC_STATION_OPTION_BY_FORMAT = 4;
        public const int IAC_STATION_OPTION_BY_OWNER = 5;


        //styleshhet
        public const uint FONT_COLOR_BLACK = 2;
        public const uint FONT_COLOR_WHITE = 3;
        public const uint FONT_COLOR_BLACK_BOLD = 3;
        public const uint FONT_COLOR_WHITE_BOLD = 4;
        public const uint FONT_COLOR_RED = 5;
        public const uint FONT_COLOR_RED_BOLD = 6;

        public const uint FILL_NONE = 0;
        public const uint FILL_GRAY = 1;
        public const uint FILL_GREEN = 2;
        public const uint FILL_BLUE = 3;
        public const uint FILL_YELLOW = 4;
        public const uint FILL_DARK_GRAY = 5;
        public const uint FILL_LIGHT_GRAY = 6;
        public const uint FILL_DARK_BLUE = 7;
        public const uint FILL_DARK_GREEN = 8;
        public const uint FILL_DARK_BROWN = 9;
        public const uint FILL_LIGHT_BROWN = 10;


        public const uint STYLE_BASIC = 0;
        public const uint STYLE_BLACK_NONE_TEXT_LEFT = 1;
        public const uint STYLE_BLACK_NONE_TEXT_CENTER = 2;
        public const uint STYLE_BLACK_NONE_NUMBER_LEFT = 3;
        public const uint STYLE_BLACK_NONE_NUMBER_CENTER = 4;

        public const uint STYLE_BLACK_GREEN_TEXT_LEFT = 5;
        public const uint STYLE_BLACK_GREEN_TEXT_CENTER = 6;
        public const uint STYLE_BLACK_GREEN_NUMBER_LEFT = 7;
        public const uint STYLE_BLACK_GREEN_NUMBER_CENTER = 8;

        public const uint STYLE_BLACK_BLUE_TEXT_LEFT = 9;
        public const uint STYLE_BLACK_BLUE_TEXT_CENTER = 10;
        public const uint STYLE_BLACK_BLUE_NUMBER_LEFT = 11;
        public const uint STYLE_BLACK_BLUE_NUMBER_CENTER = 12;

        public const uint STYLE_BLACK_YELLOW_TEXT_LEFT = 13;
        public const uint STYLE_BLACK_YELLOW_TEXT_CENTER = 14;
        public const uint STYLE_BLACK_YELLOW_NUMBER_LEFT = 15;
        public const uint STYLE_BLACK_YELLOW_NUMBER_CENTER = 16;

        public const uint STYLE_BLACK_NONE_TEXT_LEFT_BOLD = 17;
        public const uint STYLE_BLACK_NONE_TEXT_CENTER_BOLD = 18;
        public const uint STYLE_BLACK_NONE_NUMBER_LEFT__BOLD = 19;
        public const uint STYLE_BLACK_NONE_NUMBER_CENTER_BOLD = 20;

        public const uint STYLE_BLACK_GREEN_TEXT_LEFT_BOLD = 21;
        public const uint STYLE_BLACK_GREEN_TEXT_CENTER_BOLD = 22;
        public const uint STYLE_BLACK_GREEN_NUMBER_LEFT_BOLD = 23;
        public const uint STYLE_BLACK_GREEN_NUMBER_CENTER_BOLD = 24;

        public const uint STYLE_BLACK_BLUE_TEXT_LEFT_BOLD = 25;
        public const uint STYLE_BLACK_BLUE_TEXT_CENTER_BOLD = 26;
        public const uint STYLE_BLACK_BLUE_NUMBER_LEFT_BOLD = 27;
        public const uint STYLE_BLACK_BLUE_NUMBER_CENTER_BOLD = 2;

        public const uint STYLE_BLACK_YELLOW_TEXT_LEFT_BOLD = 29;
        public const uint STYLE_BLACK_YELLOW_TEXT_CENTER_BOLD = 30;
        public const uint STYLE_BLACK_YELLOW_NUMBER_LEFT_BOLD = 32;
        public const uint STYLE_BLACK_YELLOW_NUMBER_CENTER_BOLD = 32;

        public const uint STYLE_WHITE_DARKGRAY_TEXT_CENTER_BOLD = 33;
        public const uint STYLE_BLACK_LIGHTGRAY_TEXT_CENTER = 34;

        public const uint STYLE_WHITE_DARKBLUE_TEXT_CENTER_BOLD = 35;
        public const uint STYLE_BLACK_LIGHTBLUE_TEXT_CENTER = 36;

        public const uint STYLE_WHITE_DARKGREEN_TEXT_CENTER_BOLD = 37;

        public const uint STYLE_WHITE_DARKBROWN_TEXT_CENTER_BOLD = 38;
        public const uint STYLE_BLACK_LIGHTBROWN_TEXT_CENTER = 39;

        public const uint STYLE_RED_NONE_NUMBER_CENTER = 40;
        public const uint STYLE_RED_NONE_NUMBER_CENTER_BOLD = 41;

        public const uint STYLE_RED_YELLOW_NUMBER_CENTER = 42;
        public const uint STYLE_RED_YELLOW_NUMBER_CENTER_BOLD = 43;

        public const uint STYLE_BLACK_LIGHTBLUE_TEXT_CENTER_BOLD = 44;
        public const uint STYLE_BLACK_LIGHTGRAY_TEXT_CENTER_BOLD = 45;
        public const uint STYLE_BLACK_LIGHTBROWN_TEXT_CENTER_BOLD = 46;



        public const int DAY_OF_WEEK_NA = 0;
        public const int DAY_OF_WEEK_SATURDAY = 1;
        public const int DAY_OF_WEEK_SUNDAY = 2;
        public const int DAY_OF_WEEK_MONDAY = 3;
        public const int DAY_OF_WEEK_TUESDAY = 4;
        public const int DAY_OF_WEEK_WEDNESDAY = 5;
        public const int DAY_OF_WEEK_THURSDAY = 6;
        public const int DAY_OF_WEEK_FRIDAY = 7;


        public const int GENRE_NA = 2153;
        public const int BROAD_GENRE_OTHER = 1;
        #endregion

        public static string EmailTemplatePath()
        {
            GlobalSettings emailTemplatePath = new GlobalSettings(22);
            return emailTemplatePath.GlobalSettingValue;
        }
        public static string DJSoftwarePath1()
        {
            GlobalSettings emailTemplatePath = new GlobalSettings(23);
            return emailTemplatePath.GlobalSettingValue;
        }
        public static string WorkFlowPath()
        {
            GlobalSettings emailTemplatePath = new GlobalSettings(24);
            return emailTemplatePath.GlobalSettingValue;
        }
        public static string AnalystFiles()
        {
            GlobalSettings analystFilePath = new GlobalSettings(27);
            return analystFilePath.GlobalSettingValue;
        }



        /********************************************************/
        /*                        SCOPE */
        /********************************************************/
        public static string PPMDataPath()
        {
            GlobalSettings ppmDataPath = new GlobalSettings(97);
            return ppmDataPath.GlobalSettingValue;
        }               
        public static string PPMDataPathProcessed()
        {
            GlobalSettings ppmDataPathProcessed = new GlobalSettings(119);
            return ppmDataPathProcessed.GlobalSettingValue;
        }

        public static string PPMDataPathNewVersion()
        {
            GlobalSettings ppmDataPath = new GlobalSettings(120);
            return ppmDataPath.GlobalSettingValue;
        }
        /********************************************************/
        /*                        SCOPE */
        /********************************************************/
        public static string ScopeRawFilesAWS()
        {
            GlobalSettings scopeRawFiles = new GlobalSettings(101);
            return scopeRawFiles.GlobalSettingValue;
        }
        public static string ScopeRawFilesProcessedAWS()
        {
            GlobalSettings scopeRawFilesProcessed = new GlobalSettings(102);
            return scopeRawFilesProcessed.GlobalSettingValue;
        }
        public static string ScopeRawFilesBadAWS()
        {
            GlobalSettings scopeRawFilesBad = new GlobalSettings(103);
            return scopeRawFilesBad.GlobalSettingValue;
        }






        public static string HookFilePath()
        {
            GlobalSettings data = new GlobalSettings(55);
            return data.GlobalSettingValue;
        }

        public static string MP3HooksPath()
        {
            GlobalSettings data = new GlobalSettings(56);
            return data.GlobalSettingValue;             
        }
        public static string MP3ConvertParth()
        {
            GlobalSettings data = new GlobalSettings(57);
            return data.GlobalSettingValue;

        }

        public static string ArchitectureXRayPath()
        {
            GlobalSettings data = new GlobalSettings(260);
            return data.GlobalSettingValue;
        }
        public static string OGGHooksPath()
        {
            GlobalSettings data = new GlobalSettings(58);
            return data.GlobalSettingValue;
        }
        public static string OGGConvertParth()
        {
            GlobalSettings data = new GlobalSettings(59);
            return data.GlobalSettingValue;
        }

        public static string ClientSideFileDownloads()
        {
            GlobalSettings data = new GlobalSettings(60);
            return data.GlobalSettingValue;
        }

        public static string NielsenCPRWebPath()
        {
            GlobalSettings data = new GlobalSettings(88);
            return data.GlobalSettingValue;
        }

        public static string StationMonitorReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(290);
            return data.GlobalSettingValue;
        }



        public static string ZipCodePerformanceReports()
        {
            GlobalSettings data = new GlobalSettings(226);
            return data.GlobalSettingValue;
        }

       
        /**************************************************************************/
       
        /**************************************************************************/

        /**************************************************************************/
        /**************************************************************************/
        public static string TritonDigitalYoYWebPath()
        {
            GlobalSettings data = new GlobalSettings(311);
            return data.GlobalSettingValue;
        }
        public static string TritonDigitalYoYFilePath()
        {
            GlobalSettings data = new GlobalSettings(312);
            return data.GlobalSettingValue;
        }
        /**************************************************************************/

        /**************************************************************************/
        public static string TritonDigitalTalentMonthlyReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(315);
            return data.GlobalSettingValue;
        }
        public static string TritonDigitalTalentMonthlyReportFilesPath()
        {
            GlobalSettings data = new GlobalSettings(316);
            return data.GlobalSettingValue;
        }
        /**************************************************************************/

        public static string DION_DELTE_TritonDigitalFilePath()
        {
            GlobalSettings data = new GlobalSettings(265); //remove this option from Global Settings
            return data.GlobalSettingValue;
        }
        public static string DION_DELETE_TritonDigitalListeningProcessingFilePath()
        {
            GlobalSettings data = new GlobalSettings(0);//was 270
            return data.GlobalSettingValue;
        }
        public static string DION_DELETE_TritonDigitalListeningMonthlyReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(0); //was 272
            return data.GlobalSettingValue;
        }
        /**************************************************************************/

        /**************************************************************************/
       

        /**************************************************************************/
        public static string KicksAndKissesReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(238);
            return data.GlobalSettingValue;
        }
        public static string KicksAndKissesReporFilePath()
        {
            GlobalSettings data = new GlobalSettings(237);
            return data.GlobalSettingValue;
        }
        /**************************************************************************/

        /**************************************************************************/
        public static string PPMOccasionstWebPath()
        {
            GlobalSettings data = new GlobalSettings(355);
            return data.GlobalSettingValue;
        }
        public static string PPMOccasionsFilePath()
        {
            GlobalSettings data = new GlobalSettings(352);
            return data.GlobalSettingValue;
        }
        /**************************************************************************/


        /**************************************************************************/
        public static string ResearchFrequencyReportRawFilePath()
        {
            GlobalSettings data = new GlobalSettings(306);
            return data.GlobalSettingValue;
        }
        public static string ResearchFrequencyReportFilePath()
        {
            GlobalSettings data = new GlobalSettings(307);
            return data.GlobalSettingValue;
        }
        public static string ResearchFrequencyReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(308);
            return data.GlobalSettingValue;
        }
        /**************************************************************************/

        public static string QHChartBuilderWebPath()
        {
            GlobalSettings data = new GlobalSettings(112);
            return data.GlobalSettingValue;
        }
        public static string QHChartBuilderServerPath()
        {
            GlobalSettings data = new GlobalSettings(111);
            return data.GlobalSettingValue;
        }


        public static string InsightReportWebPath()
        {
            GlobalSettings data = new GlobalSettings(90);
            return data.GlobalSettingValue;
        }

        public static string SurveyMediaPath()
        {
            GlobalSettings data = new GlobalSettings(61);
            return data.GlobalSettingValue;
        }

        public static string StationLogos()
        {
            GlobalSettings data = new GlobalSettings(62);
            return data.GlobalSettingValue;            
        }

        public static string NationalMusicOutputPath()
        {
            GlobalSettings data = new GlobalSettings(63);
            string path = data.GlobalSettingValue;

            Functions.DirectoryCreate(path);

            return path;
            
    }
        public static string SurveyDataDownloadPath()
        {
            GlobalSettings data = new GlobalSettings(64);
            return data.GlobalSettingValue;


        }

        public static string EMTDataFilePath()
        {
            GlobalSettings data = new GlobalSettings(65);
            return data.GlobalSettingValue;


        }

        public static string ClientSaveAsPath()
        {
            GlobalSettings data = new GlobalSettings(66);
            return data.GlobalSettingValue;


        }

        public static string CreativeTestingUploadClientPath()
        {
            GlobalSettings data = new GlobalSettings(67);
            return data.GlobalSettingValue;
        }

        public static string ConnectImageRotatePath()
        {
            GlobalSettings data = new GlobalSettings(202);
            return data.GlobalSettingValue;
        }

        public static string ConnectUploadWebPath()
        {
            GlobalSettings data = new GlobalSettings(105);
            return data.GlobalSettingValue;

        }
        public static string DION_DELETE_ConnectUploadFilePath()
        {
            GlobalSettings data = new GlobalSettings(78);
            return data.GlobalSettingValue;

        }

        public static string DION_DELETE_NPGToolKitFilesSteveCaseyVersion()
        {
            GlobalSettings data = new GlobalSettings(68);
            return data.GlobalSettingValue;

        }

        public static string DION_DELETE_NPGToolkitFileLocation()
        {
            GlobalSettings data = new GlobalSettings(69);
            return data.GlobalSettingValue;

        }

        public static string SQLServerTempUploadLocation()
        {
            GlobalSettings data = new GlobalSettings(83);
            return data.GlobalSettingValue;

        }

        public static string PushConsolidatedSaveAsPath()
        {
            GlobalSettings data = new GlobalSettings(70);
            return data.GlobalSettingValue;            
        }

        public static string TemporaryProcessingPath()
        {
            GlobalSettings data = new GlobalSettings(455);
            return data.GlobalSettingValue;

        }

        

        public static string ResearchFMHookURL()
        {
            GlobalSettings data = new GlobalSettings(72);
            return data.GlobalSettingValue;            
        }

        public static string DION_DELETE_ResearchFMMediaURL()
        {
            GlobalSettings data = new GlobalSettings(73);
            return data.GlobalSettingValue;
        }

        public static string ResearchFMAudioCheckURL()
        {
            GlobalSettings data = new GlobalSettings(76);
            return data.GlobalSettingValue;
        }


        public static string IntranetDocumentsPath()
        {
            GlobalSettings data = new GlobalSettings(75);
            return data.GlobalSettingValue;
        }      
        

    } //class Globals


}	//namespcae CMM
                   
                   
                   
                   
                   
                   
                   
                   
                   
                   
