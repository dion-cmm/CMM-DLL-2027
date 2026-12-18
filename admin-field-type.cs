using System;
using System.Data;

namespace CMM
{
    public class AdminFieldType
    {
        /************************************************************************************************/
        #region
        public const int FIELD_TYPE_TEXT_SINGLE_LINE = 1;
        public const int FIELD_TYPE_NUMBER_INT = 2;
        public const int FIELD_TYPE_MONEY = 3;
        public const int FIELD_TYPE_TEXT_MULTI_LINE = 4;
        public const int FIELD_TYPE_MARKET = 5;
        public const int FIELD_TYPE_STATION = 6;
        public const int FIELD_TYPE_FORMAT = 7;
        public const int FIELD_TYPE_DATE_TIME_DATE_ONLY = 8;
        public const int FIELD_TYPE_PERSONNEL = 9;
        public const int FIELD_TYPE_PROJECTTYPE = 10;
        public const int FIELD_TYPE_YES_NO = 11;
        public const int FIELD_TYPE_PERCENTAGE = 12;
        public const int FIELD_TYPE_DAY_OF_WEEK = 13;
        public const int FIELD_TYPE_PHONE = 14;
        public const int FIELD_TYPE_OWNER = 15;
        public const int FIELD_TYPE_DATE_TIME_BOTH = 16;
        public const int FIELD_TYPE_DATE_TIME_TME_ONLY = 17;
        public const int FIELD_TYPE_LANGUAGE = 18;
        public const int FIELD_TYPE_MONTH = 20;
        public const int FIELD_TYPE_USER_TIME_STAMP = 21;
        public const int FIELD_TYPE_QUARTER = 22;
        public const int FIELD_TYPE_NUMBER_REAL = 23;
        public const int FIELD_TYPE_TEXT_RTF = 24;
        public const int FIELD_TYPE_EMAIL = 25;
        public const int FIELD_TYPE_LIST_CUSTOM = 26;
        public const int FIELD_TYPE_PASSWORD = 27;
        public const int FIELD_TYPE_PPMMARKET = 29;
        public const int FIELD_TYPE_YEAR = 30;
        public const int FIELD_TYPE_VENDOR = 31;
        public const int FIELD_EMAIL_TEMPLATE = 32;
        public const int FIELD_QUESTION_TYPE = 33;
        public const int FIELD_SUBQUESTION_TYPE = 34;
        public const int FIELD_VERBATIM_TYPE = 35;
        public const int FIELD_PROFILE_FIELD = 36;
        public const int FIELD_SURVEYQUESTION_BLOCK = 37;
        public const int FIELD_SURVEYQUESTION_RESPONSELIST = 38;
        public const int FIELD_SURVEYQUESTION_VALIDLANDING = 39;
        public const int FIELD_SURVEYQUESTION_HEADER = 40;
        public const int FIELD_SURVEYPANEL = 41;
        public const int FIELD_SURVEY_DISPOSTION_CODE = 42;
        public const int FIELD_USER_DISPOSTION_CODE = 61;
        public const int FIELD_SEX = 43;
        public const int FIELD_RACE = 44;
        public const int FIELD_CONSOLIDATED_STATION = 45;
        public const int FIELD_POD = 46;
        public const int FIELD_TIME_STAMP = 47;
        public const int FIELD_SCREEN_GROUP = 48;
        public const int FIELD_PROJECT = 49;
        public const int FIELD_SALESORDER = 50;
        public const int FIELD_DATATABLE_TYPE = 51;
        public const int FIELD_EMAIL_VERBIAGE = 52;
        public const int FIELD_CHART_TYPE = 53;
        public const int FIELD_FOCUS_GROUP_ROOM = 54;
        public const int FIELD_FOCUS_GROUP_ROOM_USERSURVEY = 55;
        public const int FIELD_USERSURVEY = 56;
        public const int FIELD_SCREEN_NAME = 57;
        public const int FIELD_SCREEN_NAME_IMAGE = 58;
        public const int FIELD_EMAIL_PRODUCT_TYPE = 59;
        public const int FIELD_TIME_ZONE = 60;
        public const int FIELD_TYPE_MONTH_WITH_TBD = 62;
        public const int FIELD_SURVEYQUESTION_SESSIONS = 63;
        public const int FIELD_MASTER_FORMAT = 64;
        public const int FIELD_COLOR = 65;
        public const int FIELD_FIELDTYPE = 66;
        public const int FIELD_SURVEYQUESTION_MULTIPLE = 67;
        public const int FIELD_GENRE = 68;
        public const int FIELD_TEMPO = 69;
        public const int FIELD_TYPE_MEDIA_TYPE = 70;
        public const int FIELD_TYPE_CONSOLIDATED_REPRT_TYPE = 71;
        public const int FIELD_TYPE_PRODUCT = 72;
        public const int FIELD_TYPE_PRIORITY_LEVEL = 73;
        public const int FIELD_TYPE_SOCIAL_MEDIA_PLATFORM = 75;
        public const int FIELD_TYPE_DATA_TYPE = 76;
        public const int FIELD_TYPE_TABLE = 77;
        public const int FIELD_TYPE_TEXT_MAIN_TABLE = 78;
        public const int FIELD_TYPE_MEDIABASE_FORMAT = 81;
        public const int FIELD_TYPE_MEDIABASE_MARKET = 82;
        public const int FIELD_TYPE_QUESTION_GROUP = 83;
        public const int FIELD_TYPE_QUESTION_GROUP_OPTION = 84;
        public const int FIELD_TYPE_QUINTILE_SETUP_TYPE = 85;
        public const int FIELD_TYPE_QUINTILE_SETUP_YEAR = 86;
        public const int FIELD_TYPE_TALENT_GPS_PURPOSE_TYPE = 87;
        public const int FIELD_TYPE_REPORT_STATUS = 88;
        public const int FIELD_TYPE_APPLICATION = 89;
        public const int FIELD_TYPE_WEBSITE_TYPE = 90;
        public const int FIELD_TYPE_RECORD_LABEL_GROUP = 91;
        public const int FIELD_TYPE_RESPONSE_LIST_SEARCH_TYPE = 92;
        public const int FIELD_TYPE_IHEARTMEDIA_PROGRAMMING_TYPE = 93;
        public const int FIELD_TYPE_HYPERLINK = 94;
        public const int FIELD_TYPE_QUINTILE_NAME = 95;
        public const int FIELD_TYPE_STATION_REVIEW_GROUP_TYPE = 96;
        public const int FIELD_TYPE_STATION_REVIEW_STATUS_TYPE = 97;
        public const int FIELD_TYPE_STATION_REVIEW_PROJECT_STATUS_TYPE = 98;
        public const int FIELD_TYPE_STATION_REVIEW_TYPE = 99;
        public const int FIELD_TYPE_GSELECTOR_DB = 100;
        public const int FIELD_TYPE_STATION_MEDIABASE = 101;
        public const int FIELD_TYPE_KNOWLEDGE_BASE = 102;
        public const int FIELD_TYPE_ACTONE_FORMAT = 103;
        public const int FIELD_TYPE_ACTONE_MARKET = 104;
        public const int FIELD_TYPE_BIA_FORMAT = 105;
        public const int FIELD_TYPE_BIA_MARKET = 106;
        public const int FIELD_TYPE_TAPSCAN_FORMAT = 107;
        public const int FIELD_TYPE_TAPSCAN_MARKET = 108;
        public const int FIELD_TYPE_NIELSEN_FORMAT = 109;
        public const int FIELD_TYPE_NIELSEN_MARKET = 110;
        public const int FIELD_TYPE_IHEART_MARKET = 111;
        public const int FIELD_TYPE_IHEART_FORMAT = 112;
        public const int FIELD_TYPE_TRITON_MARKET = 113;
        public const int FIELD_TYPE_TRITON_FORMAT = 115;
        public const int FIELD_TYPE_KNOWLEDGE_BASE_RTF = 116;
        public const int FIELD_TYPE_DOWNLOAD_FILETYPE = 117;
        public const int FIELD_TYPE_BREAKOUT = 118;
        public const int FIELD_TYPE_STATION_MONITOR_TEMPLATE_GROUP = 119;
        public const int FIELD_TYPE_STATION_MONITOR_TYPE = 120;
        public const int FIELD_TYPE_SUPERBOWL_SQUAREE = 122;
        public const int FIELD_TYPE_QUINTILE_SETUP_OMT = 123;
        public const int FIELD_GENRE_BROAD = 124;
        public const int FIELD_SURVEY_STYLE = 125;
        public const int FIELD_NIELSEN_DIARY_TYPE = 126;
        public const int FIELD_MARKET_DIVISION = 127;
        public const int FIELD_RATINGS_EMAIL_ALERT = 130;
        public const int MEDIA_MONITOR_MARKET = 131;
        public const int MEDIA_MONITOR_FORMAT = 132;
        public const int DION_DELETE_GSELECTOR_STATION_DATABASE_DION = 133;
        public const int TALLY_QUARTER_HOUR = 134;
        public const int TALLY_DAY_OF_WEEK = 135;
        public const int TALLY_ESTIMATE_DEFINITION_TYPE = 136;
        public const int FILE_TYPE_MARKET_REGION = 137;
        public const int FILE_TYPE_SPORTS_LEAGUE = 138;
        public const int FILE_TYPE_SPORTS_TEAM = 139;
        public const int FIELD_TYPE_GENRE_ANALYSIS_REPORT = 141;
        public const int FIELD_TYPE_IHEART_TREND_PDF_REQUEST_TYPE = 142;
        public const int FIELD_TYPE_TEXT_ALILGNMENT = 143;
        public const int FIELD_TYPE_ADMIN_COLOR = 144;
        public const int FIELD_TYPE_DATE_MONTH_DAY_ONLY = 145;
        public const int FIELD_TYPE_TEXT_HTML_CODE = 146;
        public const int FIELD_TYPE_ARTIST = 147;
        public const int FIELD_TYPE_NEW_SURVEY_BENGAL_QUESTION_TYPE = 148;
        public const int FIELD_TYPE_NEW_SURVEY_BENGAL_RESPONSE_GROUP_TYPE = 149;

        #endregion
        /************************************************************************************************/

        //for updating
        /************************************************************************************************/
        private const int MasterTableID = 76;
        /************************************************************************************************/

        /************************************************************************************************/
        public int FieldTypeID = 0;
        public string FieldType = "";
        public int ExcelWidth = 0;
        public int TableWidth = 0;
        public int AdminDataTypeID = 0;
        public int LinkTableID = 0;

        //---------------------------------------------------------------
        public AdminDataType AdminDataType = null;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /************************************************************************************************/

        /************************************************************************************************/
        public AdminFieldType() { }
        public AdminFieldType(int fieldTypeID)
        {
            string localFunction = "AdminFieldType(fieldTypeID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefieldtype-information");
                data.AddParam("@FieldTypeID", fieldTypeID);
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
                log.AddNote("FieldTypeID", fieldTypeID);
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
                this.FieldTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldTypeID", function));
                this.FieldType = DatabaseConnect.DataRowField(row, "FieldType", function);
                this.ExcelWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExcelWidth", function));
                this.TableWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TableWidth", function));
                this.AdminDataTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminDataTypeID", function));
                this.LinkTableID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LinkTableID", function));

            }
            catch (Exception ex)
            {
                Log log = new Log("Alerts.AlertFieldType.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void LoadAdminDataType()
        {
            if (this.AdminDataType == null)
            {
                this.AdminDataType = new AdminDataType(this.AdminDataTypeID);
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "AdminFieldtype.Add()";

            if (string.IsNullOrEmpty(this.FieldType))
            {
                return JSON.jsonWrite(false, "No Field Type");
                            }

            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefieldtype-add");
                data.AddParam("@FieldType", this.FieldType);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.FieldTypeID = data.NewID(true);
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


            return JSON.jsonWrite(true, this.FieldTypeID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(AdminFieldType.MasterTableID, fieldName, this.FieldTypeID, fieldValue);
        }
        public static void Update(int fieldTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminFieldType fieldType = new AdminFieldType(fieldTypeID);
            fieldType.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {
            
            AdminFieldType fieldType = new AdminFieldType(this.FieldTypeID);
            fieldType.Update("DateRemoved", "getdate()");
            fieldType.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.AdminFieldType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.FieldTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /************************************************************************************************/
        public static AdminFieldType[] List()
        {
            string localFunction = "AdminFieldType.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminFieldType[] theList = new AdminFieldType[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-tablefieldtype-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminFieldType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminFieldType();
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
            }

            return theList;
        }
        public static DropDownData[] DropDownList()
        {

            AdminFieldType[] theList = AdminFieldType.List();
            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One --";


            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].FieldTypeID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].FieldType;
            }

            return dropDownList;

        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static  DropDownData[] DropDownListByTableType(AdminField field)
        {
            DropDownData[] dropDownList = new CMM.DropDownData[0];

            AdminFieldType adminFieldType = new AdminFieldType(field.FieldTypeID);
            int linkTableID = adminFieldType.LinkTableID;

            //if it's the main field of a table
            if (field.FieldTypeID == 78)
            {
                linkTableID = field.TableID;
            }
            switch (linkTableID)
            {
                case 242: //years
                    Years[] yearList = Years.ListWithProjects();
                    dropDownList = Years.DropDownList(yearList);
                    break;
                case 39: //Project Type
                    dropDownList = ProjectType.DropDownList();
                    break;
                case 5: //Market
                    Market[] marketList = Market.ListWithProjects();
                    dropDownList = Market.DropDownList(marketList);
                    break;
                case 9: //Station
                    Station[] stationList = Station.ListWithProjects();
                    dropDownList = Station.DropDownList(stationList);
                    break;
                case 17: //format
                    Format[] formatList = Format.ListWithProjects();
                    dropDownList = Format.DropDownList(formatList);
                    break;
                case 128: //Vendor
                    Vendor[] vendorList = Vendor.List();
                    dropDownList = Vendor.DropDownList(vendorList);
                    break;
                default:
                    dropDownList = new CMM.DropDownData[1];
                    dropDownList[0] = new DropDownData();
                    dropDownList[0].DropDownValue = "0";
                    dropDownList[0].DropDownDescription = "-- Nothing Available";
                    break;
            }


            return dropDownList;

        }
        /************************************************************************************************/

    }
}
