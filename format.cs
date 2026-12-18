using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace CMM
{

    public class Format
    {

        #region
        public const int MasterTableID = 17;


        public int FormatID = 0;
        public int MasterFormatID = 0;
        public string FormatName = "";
        public string FormatNameIHeartMedia = "";

        public string AddedBy = "";
        public string DateAdded = null;
        public string MediabaseFormatName = ""; //used for mediabase national music
        public bool AllowLocalPerceptual = false;
        public string LocalPerceptualMontage = "";
        public int NationalMusicMinStations = 0;
        public bool OMTSubmissionPhoneOnly = false; //FID: 5578 - DJR 4.28.19
        public bool AllowLabelSongHiistoryReport = false; //fid:  6668
        public string LabelSongHistoryReportLastRun = ""; //fid:   6669
        public bool AllowForSongsToBeAddedSurvey = false; //fid: 6826  6.17.20
        public bool AllowForEarlyIndicatorProgramSurvey = false;  //fid 7285
        public int MediabaseFormatID = 0;
        public bool UsedForConsolidated = false;       //8.27.26

        //consolidated (format)
        public int ConsolidatedCalloutMinProjects = 0;
        public int ConsolidatedCalloutWithinNumWeeks = 0;
        public bool ConsolidatedCalloutAllowProcessing = false;

        public int ConsolidatedOMTMinProjects = 0;
        public int ConsolidatedOMTWithinNumWeeks = 0;
        public bool ConsolidatedOMTAllowProcessing = false;

        //exposure reports
        public int ExposureImplementationDayOfWeekFormatCenter = 0; //fid6683
        public int ExposureImplementationDayOfWeekIHeartCustom = 0; //fid6685
        public int ExposureImplementationDayOfWeekLocal = 0; //fid6686

        //iheart trend reports
        public bool IHeartMediaFormatRollupAllowBuild = false; //9537 1.10.24


        //Genre Analysis Automated Reports
        public bool GenreAnalysisAllowBuild = false;    //10207 - 9.29.25
        public int GenreAnalysisDaysBetweenReport = 0; //10208 - 9.29.25
        public string GenreAnalysisLastReportBuildDate = ""; //10209 - 9.29.25
        public int GenreAnalysisReportTemplateID = 0; //10211 - 9.29.25

        public double GenreAnalysisGenrePlusMinusAlertRange = 0; //10221 - 9.29.25
        public double GenreAnalysisBroadGenrePlusMinusAlertRange = 0; //10222 - 9.29.25
        public double GenreAnalysisEraPlusMinusAlertRange = 0; //10210 - 9.29.25
        public int GenreAnalysisReportCompareWeeksPrior = 0; //10223 - 10.4.25
        public int GenreAnalysisReportDownloadID = 0; //12.31.25

        public bool HasArtistTestingReports = false; //7449
        public bool ValidRecord = false;



        public int NumStations = 0; //used if the right pull

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;


        //dion_delete
        //dion_deletepublic bool AllowForMarketingPromotionsSurvey = false; //fid: 6978
        //custom consolidated (station)
        //dion_deletepublic int CustomConsolidatedMinProjects = 0; //fid: 6333
        //dion_deletepublic int CustomConsolidatedWithinNumWeeks = 0;//fid: 6332
        //dion_deletepublic bool CustomConsolidatedCalloutAllowProcessing = false;

        //dion_deletepublic int CustomConsolidatedOMTMinProjects = 0; //fid: 6436
        //dion_deletepublic int CustomConsolidatedOMTWithinNumWeeks = 0;//fid: 6437
        //dion_deletepublic bool CustomConsolidatedOMTAllowProcessing = false;
        //dion_deletepublic string IHeartMediaFormatRollupLastBuilt = ""; //9538 1.10.24 - Use To Track if we need to build
        //dion_delete  public string iHeartMediaFormatRollupFilename = ""; //9550
        //dion_delete public int iHeartMediaFormatRollupDownloadID = 0; //1.24.26


        #endregion

        #region

        public Format()
        {

        }
        public Format(int formatID, bool showRecord = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-information");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@ShowRecord", CMM.Functions.CBoolToNumber(showRecord));
                dt = data.GetData(true, "Format.LoadDAta");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Format", formatID);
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
        public Format(string formatName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-information-by-name");
                data.AddParam("@FormatName", formatName);
                dt = data.GetData(true, "Format.LoadDAta");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("FormatName", formatName);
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

                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.FormatName = DatabaseConnect.DataRowField(row, "FormatName");
                this.MediabaseFormatName = DatabaseConnect.DataRowField(row, "MediabaseFormatName");
                this.NationalMusicMinStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NationalMusicMinStations"));
                this.AllowLocalPerceptual = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowLocalPerceptual"));
                this.LocalPerceptualMontage = DatabaseConnect.DataRowField(row, "LocalPerceptualMontage");
                this.FormatNameIHeartMedia = DatabaseConnect.DataRowField(row, "FormatNameIHeartMedia");
                this.MasterFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterFormatID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");


                this.AllowForSongsToBeAddedSurvey = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForSongsToBeAddedSurvey"));
                this.AllowForEarlyIndicatorProgramSurvey = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForEarlyIndicatorProgramSurvey"));
                //dion_deletethis.AllowForMarketingPromotionsSurvey = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForMarketingPromotionsSurvey"));
                this.OMTSubmissionPhoneOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OMTSubmissionPhoneOnly"));
                this.AllowLabelSongHiistoryReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowLabelSongHiistoryReport"));
                this.LabelSongHistoryReportLastRun = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LabelSongHistoryReportLastRun"));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID"));
                this.UsedForConsolidated = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UsedForConsolidated"));

                // consolidated (format)
                this.ConsolidatedCalloutMinProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedCalloutMinProjects"));
                this.ConsolidatedCalloutWithinNumWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedCalloutWithinNumWeeks"));
                this.ConsolidatedCalloutAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedCalloutAllowProcessing"));
                this.ConsolidatedOMTMinProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedOMTMinProjects"));
                this.ConsolidatedOMTWithinNumWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedOMTWithinNumWeeks"));
                this.ConsolidatedOMTAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedOMTAllowProcessing"));

                //custom consolidated
                //dion_deletethis.CustomConsolidatedMinProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedMinProjects"));
                //dion_delete  this.CustomConsolidatedWithinNumWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedWithinNumWeeks"));
                //dion_delete  this.CustomConsolidatedOMTMinProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTMinProjects"));
                //dion_delete   this.CustomConsolidatedOMTWithinNumWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTWithinNumWeeks"));
                //dion_delete   this.CustomConsolidatedCalloutAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomConsolidatedCalloutAllowProcessing"));
                //dion_delete   this.CustomConsolidatedOMTAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTAllowProcessing"));

                this.HasArtistTestingReports = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasArtistTestingReports"));

                //exposure reports
                this.ExposureImplementationDayOfWeekFormatCenter = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExposureImplementationDayOfWeekFormatCenter"));
                this.ExposureImplementationDayOfWeekIHeartCustom = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExposureImplementationDayOfWeekIHeartCustom"));
                this.ExposureImplementationDayOfWeekLocal = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExposureImplementationDayOfWeekLocal"));

                //iheart
                this.IHeartMediaFormatRollupAllowBuild = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartMediaFormatRollupAllowBuild"));
                //dion_delete    this.IHeartMediaFormatRollupLastBuilt = DatabaseConnect.DataRowField(row, "IHeartMediaFormatRollupLastBuilt");
                //genre analysis
                this.GenreAnalysisAllowBuild = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GenreAnalysisAllowBuild"));
                this.GenreAnalysisDaysBetweenReport = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisDaysBetweenReport"));
                this.GenreAnalysisLastReportBuildDate = DatabaseConnect.DataRowField(row, "GenreAnalysisLastReportBuildDate");
                this.GenreAnalysisReportTemplateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportTemplateID"));

                this.GenreAnalysisGenrePlusMinusAlertRange = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "GenreAnalysisGenrePlusMinusAlertRange"));
                this.GenreAnalysisBroadGenrePlusMinusAlertRange = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "GenreAnalysisBroadGenrePlusMinusAlertRange"));
                this.GenreAnalysisEraPlusMinusAlertRange = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "GenreAnalysisEraPlusMinusAlertRange"));
                this.GenreAnalysisReportCompareWeeksPrior = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportCompareWeeksPrior"));
                this.GenreAnalysisReportDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportDownloadID"));

            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Format.MasterTableID, fieldName, this.FormatID, fieldValue, trackChanges);
        }
        public static string Update(int formatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Format format = new Format(formatID);
            format.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.FormatName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the format");
            }

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-add");
                data.AddParam("@Format", this.FormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.FormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.FormatID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.FormatID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Format");
            }

        }
        public static string Remove(int formatID)
        {
            CMM.Format format = new CMM.Format(formatID);
            return format.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            //get a station list
            Station[] stationList = this.StationList();

            if (this.FormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this format");
            }

            if (this.UsedForConsolidated)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this Format.  Used For Consolidated");
            }

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-remove");
                data.AddParam("@FormatID", this.FormatID);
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


            //remove previous formats
            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.Station station = stationList[counter];
                station.Update("FormatID", 0);
            }
            return CMM.JSON.jsonWrite(true, "success");
        }


        public static Format[] ResetValidRecord(Format[] formatList, bool validRecordSetting)
        {
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                formatList[counter].ValidRecord = validRecordSetting;
            }

            return formatList;
        }
        public static string Merge(int fromFormatID, int toFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (fromFormatID == 0)
            {
                return JSON.jsonWrite(false, "Need to select the FORMAT that you want to MERGE FROM");
            }

            if (toFormatID == 0)
            {
                return JSON.jsonWrite(false, "Need to select the FORMAT that you want to MERGE TO");
            }

            CMM.Format format = new Format(fromFormatID);
            if (format.UsedForConsolidated)
            {
                return JSON.jsonWrite(false, "You can not Merge....Used For Consolidated");
            }

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "format-merge");
                data.AddParam("@FormatID", fromFormatID);
                data.AddParam("@ToFormatID", toFormatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            Format.Remove(fromFormatID);

            return JSON.jsonWrite(true, toFormatID.ToString());

        }

        public static Format[] SetValidStatus(CMM.Format[] formatList, bool validStatus)
        {
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.Format cmmFormat = formatList[counter];
                cmmFormat.ValidRecord = validStatus;
            }

            return formatList;
        }
        public static Format[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] formatList = new Format[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Format.Search");
                formatList = new Format[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    formatList[counter] = new Format();
                    formatList[counter].LoadRecord(row);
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

            return formatList;

        }

        public static DropDownData[] SearchDropDown(string searchText)
        {
            Format[] formatList = Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[formatList.Length];

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = formatList[counter].FormatID.ToString();
                dropDownList[counter].DropDownDescription = formatList[counter].FormatName;

            }

            return dropDownList;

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
                fieldID = AdminField.GetFieldID(CMM.Format.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.FormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static Format[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-list");
                dt = data.GetData(true, "Format.List");
                theList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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

        public static Format[] ListWithProjects()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-list-with-projects");
                dt = data.GetData(true, "Format.List");
                theList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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

        public static Format[] ListWithStationCount()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "station-list-with-station-count");
                dt = data.GetData(true, "Format.List");
                theList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
                    theList[counter].LoadRecord(row);
                    theList[counter].NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStations"));

                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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
        public void CreateBlankFormat()
        {
            this.FormatID = -1;
            this.FormatName = "N/A";
        }

        public static DropDownData[] DropDownList(Format[] formatList = null)
        {

            if (formatList == null)
            {
                formatList = Format.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[formatList.Length];

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = formatList[counter].FormatID.ToString();
                dropDownList[counter].DropDownDescription = formatList[counter].FormatName;
            }

            return dropDownList;

        }
        public static Format[] ListFromStationList(Station[] stationList)
        {
            // List with duplicate elements.
            List<int> list = new List<int>();

            Format[] formatList = new Format[0];

            //make sure we only have those stations we want to show
            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            //loop through each station
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];

                //add the format to the list

                list.Add(station.FormatID);
            }

            // no get the distinct list
            List<int> distinctList = list.Distinct().ToList();

            formatList = new Format[distinctList.Count];

            int formatCounter = 0;
            foreach (int formatID in distinctList)
            {
                formatList[formatCounter] = new Format(formatID);
                formatCounter++;
            }

            //sort by Survey Panel ID
            Array.Sort(formatList, delegate (Format x, Format y) { return x.FormatName.CompareTo(y.FormatName); });

            return formatList;

        }

        public static DropDownData[] DropDownList(Format[] labelList = null, string headerText = "")
        {
            if (labelList == null)
            {
                labelList = Format.List();
            }
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[labelList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[labelList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < labelList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = labelList[counter].FormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = labelList[counter].FormatName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static CMM.Format FindByName(Format[] formatList, string formatName)
        {
            CMM.Format format = new Format();

            formatName = Functions.LowerCase(formatName);

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.Format checkFormat = formatList[counter];

                if (Functions.LowerCase(checkFormat.FormatName) == formatName)
                {
                    return checkFormat;
                }

                FormatAlternateName[] alternameList = FormatAlternateName.List(checkFormat.FormatID);
                for (int alternateCounter = 0; alternateCounter < alternameList.Length; alternateCounter++)
                {
                    FormatAlternateName formatAlternateName = alternameList[alternateCounter];
                    if (Functions.LowerCase(formatAlternateName.AlternateName) == formatName)
                    {
                        return checkFormat;
                    }
                }
            }

            return format;
        }
        public static CMM.Format Find(Format[] formatList, int cmmFormatID)
        {
            CMM.Format format = new Format();
            format.FormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.Format checkFormat = formatList[counter];
                if (checkFormat.FormatID == cmmFormatID)
                {
                    return checkFormat;
                }
            }

            return format;
        }
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Format(this.FormatID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.Format(this.FormatID, this.FormatName, showHref, newPage);
            }
        }

        public static Station[] StationList(int formatID)
        {
            Format format = new Format(formatID);
            return format.StationList();
        }

        public Station[] StationList()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "stationformat-stationlist");
                data.AddParam("@FormatID", FormatID);
                dt = data.GetData(true, "Format.StationList");
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.StationList", Functions.WebsiteRootLocation());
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

        #endregion

    }//Format


}
