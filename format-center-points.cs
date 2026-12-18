using System;
using System.Data;

namespace CMM
{
    public class FormatCenterPointSystem
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 143;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 424;
        /************************************************************************************************/

        /*************************************************************************/
        public int FormatCenterPointSystemID = 0;
        public int StationID = 0;
        public int TopStationRankValue = 0; //0=Not Answe3re; 3=Top 3' 5: Top 5; 10 Top10; //250 - None  
        public int Top3Points = 0;
        public int Top5Points = 0;
        public int Top10Points = 0;

        public int ThreeMonthTrend = 0; //1: Positive; 2: Negative; 3: Stable; 0:  No Answer
        public int ThreeMonthPositivePoints = 0;
        public int ThreeMonthNegativePoints = 0;
        public int ThreeMonthStablePoints = 0;
        public int ThreeMonthNoAnswerPoints = 0;

        public int InFormatCompetitor = 0; //0: No Answer; 1-yes; 2-no
        public int InFormatCompetitorPoints = 0;

        public int HowMuchCalloutDoTheyGet = 0;
        public int FormatHasTAA = 0;
        public int OMTYearValue = 0;
        public int HaveMusicMapLastYear = 0;
        public int AirplayFollowMusicMap = 0;
        public int CategoriesVaryFromOtherFormats = 0;
        public int MusicStrategryVaryFromFormat = 0;
        public string AverageYear = "";
        public string AverageCRG = "";
        public int SpeakToFCLiasonBeforeMakingChange = 0;
        public int SpeakToFCLiasonOnceAMonth = 0;
        public int PrevioslyTakeCustom = 0;
         public string CustomWhichVersion = "";
         public string CustomWhichDayparts = "";
        public int HaveSyndicatedMorningShow = 0;
        public string LocalTalentDayParts = "";


        public string LastUpdated = "";

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //for filtering
        public bool ValidRecord = false;
        /*************************************************************************/

     
        /************************************************************************************************/
        public FormatCenterPointSystem() { }
        public FormatCenterPointSystem(int formatCenterPointSystemID)
        {
            string localFunction = "FormatCenterPointSystem({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            try
            {
                data.StoredProcedure = "FormatCenterPointSystem_Process";
                data.AddParam("@Type", "format-center-point-system-information");
                data.AddParam("@FormatCenterPointSystemID", formatCenterPointSystemID);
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
            string localFunction = "FormatCenterPointSystem.LoadRecord(" + function + ")";
            try
            {
                this.FormatCenterPointSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatCenterPointSystemID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.TopStationRankValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TopStationRankValue", localFunction));
                this.ThreeMonthTrend = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ThreeMonthTrend", localFunction));
                this.InFormatCompetitor = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InFormatCompetitor", localFunction));
                this.HowMuchCalloutDoTheyGet = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HowMuchCalloutDoTheyGet", localFunction));
                this.FormatHasTAA = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatHasTAA", localFunction));
                this.OMTYearValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTYearValue", localFunction));
                this.HaveMusicMapLastYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HaveMusicMapLastYear", localFunction));
                this.AirplayFollowMusicMap = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AirplayFollowMusicMap", localFunction));
                this.CategoriesVaryFromOtherFormats = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CategoriesVaryFromOtherFormats", localFunction));
                this.MusicStrategryVaryFromFormat = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicStrategryVaryFromFormat", localFunction));
                this.AverageYear = DatabaseConnect.DataRowField(row, "AverageYear", localFunction);
                this.AverageCRG = DatabaseConnect.DataRowField(row, "AverageCRG", localFunction);
                this.SpeakToFCLiasonBeforeMakingChange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpeakToFCLiasonBeforeMakingChange", localFunction));
                this.SpeakToFCLiasonOnceAMonth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpeakToFCLiasonOnceAMonth", localFunction));
                this.PrevioslyTakeCustom = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PrevioslyTakeCustom", localFunction));
                this.CustomWhichVersion = DatabaseConnect.DataRowField(row, "CustomWhichVersion", localFunction);
                this.CustomWhichDayparts = DatabaseConnect.DataRowField(row, "CustomWhichDayparts", localFunction);
                this.HaveSyndicatedMorningShow = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HaveSyndicatedMorningShow", localFunction));
                this.LocalTalentDayParts = DatabaseConnect.DataRowField(row, "LocalTalentDayParts", localFunction);
              

                this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", localFunction);


                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "FormatCenterPointSystem.Add()";

            if (this.StationID == 0)
            {
                return JSON.jsonWrite(false, "Please select a station");
            }
            

            try
            {

                data.StoredProcedure = "FormatCenterPointSystem_Process";
                data.AddParam("@Type", "format-center-point-system-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.FormatCenterPointSystemID = data.NewID(true);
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

           
            return JSON.jsonWrite(true, this.FormatCenterPointSystemID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(FormatCenterPointSystem.MasterTableID, fieldName, this.FormatCenterPointSystemID, fieldValue);
        }
        public static void Update(int formatCenterPointSystemID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FormatCenterPointSystem formatCenterPointSystem = new FormatCenterPointSystem(formatCenterPointSystemID);
            formatCenterPointSystem.Update(fieldName, fieldValue, trackChanges);
        }
        public string UpdateForm()
        {

            if (this.TopStationRankValue > 0)
            {
                this.Update("TopStationRankValue", this.TopStationRankValue);
            }
            if (this.ThreeMonthTrend > 0)
            {
                this.Update("ThreeMonthTrend", this.ThreeMonthTrend);
            }
            if (this.InFormatCompetitor > 0)
            {
                this.Update("InFormatCompetitor", this.InFormatCompetitor);
            }
            if (this.HowMuchCalloutDoTheyGet > 0)
            {
                this.Update("HowMuchCalloutDoTheyGet", this.HowMuchCalloutDoTheyGet);
            }
            if (this.FormatHasTAA > 0)
            {
                this.Update("FormatHasTAA", this.FormatHasTAA);
            }           
            if (this.OMTYearValue > 0)
            {
                this.Update("OMTYearValue", this.OMTYearValue);
            }
            if (this.HaveMusicMapLastYear > 0)
            {
                this.Update("HaveMusicMapLastYear", this.HaveMusicMapLastYear);
            }
            if (this.AirplayFollowMusicMap > 0)
            {
                this.Update("AirplayFollowMusicMap", this.AirplayFollowMusicMap);
            }
            if (this.CategoriesVaryFromOtherFormats > 0)
            {
                this.Update("CategoriesVaryFromOtherFormats", this.CategoriesVaryFromOtherFormats);
            }
            if (this.MusicStrategryVaryFromFormat > 0)
            {
                this.Update("MusicStrategryVaryFromFormat", this.MusicStrategryVaryFromFormat);
            }
            if (!string.IsNullOrEmpty(this.AverageYear))
            {
                this.Update("AverageYear", this.AverageYear);
            }
            if (!string.IsNullOrEmpty(this.AverageCRG))
            {
                this.Update("AverageCRG", this.AverageCRG);
            }
            if (this.SpeakToFCLiasonBeforeMakingChange > 0)
            {
                this.Update("SpeakToFCLiasonBeforeMakingChange", this.SpeakToFCLiasonBeforeMakingChange);
            }
            if (this.SpeakToFCLiasonOnceAMonth > 0)
            {
                this.Update("SpeakToFCLiasonOnceAMonth", this.SpeakToFCLiasonOnceAMonth);
            }
            if (this.PrevioslyTakeCustom > 0)
            {
                this.Update("PrevioslyTakeCustom", this.PrevioslyTakeCustom);

                this.Update("CustomWhichVersion", this.CustomWhichVersion);
                this.Update("CustomWhichDayparts", this.CustomWhichDayparts);
            }
            if (this.HaveSyndicatedMorningShow > 0)
            {
                this.Update("HaveSyndicatedMorningShow", this.HaveSyndicatedMorningShow);
            }


            if (!string.IsNullOrEmpty(this.LocalTalentDayParts))
            {                
                if (Functions.cmm_stringExists(this.LocalTalentDayParts, "None"))
                {
                    this.LocalTalentDayParts = "None";
                }
            }
            this.Update("LocalTalentDayParts", this.LocalTalentDayParts);
            this.Update("LastUpdated", "getdate()");

            return JSON.jsonWrite(true, this.FormatCenterPointSystemID.ToString());

        }
        public void Remove()
        {
            FormatCenterPointSystem formatCenterPointSystem = new FormatCenterPointSystem(this.FormatCenterPointSystemID);
            formatCenterPointSystem.Update("RemovedBy", Functions.CurrentUser());
            formatCenterPointSystem.Update("DateRemoved", "getdate()");
        }
        /************************************************************************************************/

        /************************************************************************************************/
         public string ShowAlertType(string alertCheck)
        {
            bool showAlert = false;
            string alertMessage = "";

            switch (alertCheck)
            {
                case "TopRank":
                    #region
                    if (this.TopStationRankValue == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "ThreeMonthTrend":
                    #region
                    if (this.ThreeMonthTrend == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "InFormatCompetitor":
                    #region
                    if (this.InFormatCompetitor == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "HowMuchCalloutDoTheyGet":
                    #region
                    if (this.HowMuchCalloutDoTheyGet == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "FormatHasTAA":
                    #region
                    if (this.FormatHasTAA == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "OMTYearValue":
                    #region
                    if (this.OMTYearValue == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion            
                case "HaveMusicMapLastYear":
                    #region
                    if (this.HaveMusicMapLastYear == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "AirplayFollowMusicMap":
                    #region
                    if (this.AirplayFollowMusicMap == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "CategoriesVaryFromOtherFormats":
                    #region
                    if (this.CategoriesVaryFromOtherFormats == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "MusicStrategryVaryFromFormat":
                    #region
                    if (this.MusicStrategryVaryFromFormat == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "AverageYear":
                    #region
                    if (string.IsNullOrEmpty(this.AverageYear))                        
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "AverageCRG":
                    #region
                    if (string.IsNullOrEmpty(this.AverageCRG))
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "SpeakToFCLiasonBeforeMakingChange":
                    #region
                    if (this.SpeakToFCLiasonBeforeMakingChange == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "SpeakToFCLiasonOnceAMonth":
                    #region
                    if (this.SpeakToFCLiasonOnceAMonth == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "PrevioslyTakeCustom":
                    #region
                    if (this.PrevioslyTakeCustom == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "CustomWhichVersion":
                    #region
                    if (this.PrevioslyTakeCustom == 1)
                    {
                        if (string.IsNullOrEmpty(this.CustomWhichVersion))
                        {
                            showAlert = true;
                        }
                    }
                    break;
                #endregion
                case "CustomWhichDayparts":
                    #region
                    if (this.PrevioslyTakeCustom == 1)
                    {
                        if (string.IsNullOrEmpty(this.CustomWhichDayparts))
                        {
                            showAlert = true;
                        }
                    }
                    break;
                #endregion
                case "HaveSyndicatedMorningShow":
                    #region
                    if (this.HaveSyndicatedMorningShow == 0)
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                #endregion
                case "LocalTalentDayParts":
                    #region
                    if (string.IsNullOrEmpty(this.LocalTalentDayParts))
                    {
                        showAlert = true;
                        break;
                    }
                    break;
                    #endregion
            }

            if (showAlert)

            {
                alertMessage = "<div class='row'><div class='col-12'><div class='alert alert-danger text-center'>Option not answered</div></div></div><hr>";

            }

            return alertMessage;
        }
        public static FormatCenterPointSystem[] List()
        {
            string localFunction = "FormatCenterPointSystem.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            FormatCenterPointSystem[] theList = new FormatCenterPointSystem[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "FormatCenterPointSystem_Process";
                data.AddParam("@Type", "format-center-point-system-list");
                dt = data.GetData(true, localFunction);
                theList = new FormatCenterPointSystem[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new FormatCenterPointSystem();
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
        /************************************************************************************************/

        /************************************************************************************************/
        public static int CalculatePoints(int formatCenterPointSystemID, string pointType)
        {
            FormatCenterPointSystem formatCenterPointSystem = new FormatCenterPointSystem(formatCenterPointSystemID);
            return formatCenterPointSystem.CalculatePoints(pointType);
        }

        public int CalculatePoints(string pointType)
        {
            int numPoints = 0;

            switch (pointType)
            {
                case "Top3":
                    #region
                    switch (this.TopStationRankValue)
                    {
                        case 3:
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "Top5":
                    #region
                    switch (this.TopStationRankValue)
                    {
                        case 3:
                        case 5:
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "Top10":
                    #region
                    switch (this.TopStationRankValue)
                    {
                        case 3:
                        case 5:
                        case 10:
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "TopRank":
                    #region
                    int top3Points = this.CalculatePoints("Top3");
                    int top5Points = this.CalculatePoints("Top5");
                    int top10Points = this.CalculatePoints("Top10");

                    numPoints = top3Points + top5Points + top10Points;
                    #endregion
                    break;
                case "ThreeMonthTrendPositive":
                 #region
                    if (this.ThreeMonthTrend  == 1)
                    {
                        numPoints = 1;

                    }
                    #endregion
                    break;
                case "ThreeMonthTrendNegative":
                    #region
                    if (this.ThreeMonthTrend == 2)
                    {
                        numPoints = 0;
                    }
                    #endregion
                    break;
                case "ThreeMonthTrendStable":
                    #region
                    if (this.ThreeMonthTrend == 3)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "ThreeMonthTrend":
                    #region
                    switch (this.ThreeMonthTrend)
                    {
                        case 1://positive
                        case 3: //stable
                            break;
                    }
                    #endregion
                    break;
                case "InFormatCompetitor":
                    #region
                    if (this.InFormatCompetitor == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "HowMuchCalloutDoTheyGet4x":
                    #region
                    switch (this.HowMuchCalloutDoTheyGet)
                    {
                        case 1:
                        case 2:
                        case 3:
                        case 4:
                            numPoints = 1; //4x month
                            break;                          
                    }
                    #endregion
                    break;
                case "HowMuchCalloutDoTheyGet2x":
                    #region
                    switch (this.HowMuchCalloutDoTheyGet)
                    {
                        case 2:
                        case 3:
                        case 4:
                            numPoints = 1; //4x month
                            break;
                    }
                    #endregion
                    break;
                case "HowMuchCalloutDoTheyGet1x":
                    #region
                    switch (this.HowMuchCalloutDoTheyGet)
                    {
                        case 3:
                        case 4:
                            numPoints = 1; //4x month
                            break;
                    }
                    #endregion
                    break;
                case "HowMuchCalloutDoTheyGet1xLess":
                    #region
                    switch (this.HowMuchCalloutDoTheyGet)
                    {
                        case 4:
                            numPoints = 1; //4x month
                            break;
                    }
                    #endregion
                    break;
                case "HowMuchCalloutDoTheyGet":
                    #region
                    numPoints += this.CalculatePoints("HowMuchCalloutDoTheyGet4x");
                    numPoints += this.CalculatePoints("HowMuchCalloutDoTheyGet2x");
                    numPoints += this.CalculatePoints("HowMuchCalloutDoTheyGet1x");
                    numPoints += this.CalculatePoints("HowMuchCalloutDoTheyGet1xLess");                   
                    #endregion
                    break;
                case "FormatHasTAA":
                    #region
                    if (this.FormatHasTAA == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "OMTYearValue2x":
                    #region
                    switch (this.OMTYearValue)
                    {
                        case 1: //2x year
                        case 2://1x year
                        case 3: //Not in the past year, but in 2018 (1pt)
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "OMTYearValue1x":
                    #region
                    switch (this.OMTYearValue)
                    {
                        case 2://1x year
                        case 3: //Not in the past year, but in 2018 (1pt)
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "OMTYearValue2018":
                    #region
                    switch (this.OMTYearValue)
                    {
                        case 3: //Not in the past year, but in 2018 (1pt)
                            numPoints = 1;
                            break;
                    }
                    #endregion
                    break;
                case "OMTYearValue":
                    #region
                    numPoints += this.CalculatePoints("OMTYearValue2x");
                    numPoints += this.CalculatePoints("OMTYearValue1x");
                    numPoints += this.CalculatePoints("OMTYearValue2018");                    
                    #endregion
                    break;
                case "HaveMusicMapLastYear":
                    #region
                    if (this.HaveMusicMapLastYear == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "AirplayFollowMusicMap":
                    #region
                    if (this.AirplayFollowMusicMap == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "CategoriesVaryFromOtherFormats":
                    #region
                    if (this.CategoriesVaryFromOtherFormats == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "MusicStrategryVaryFromFormat":
                    #region
                    if (this.MusicStrategryVaryFromFormat == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "SpeakToFCLiasonBeforeMakingChange":
                    #region
                    if (this.SpeakToFCLiasonBeforeMakingChange == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "SpeakToFCLiasonOnceAMonth":
                    #region
                    if (this.SpeakToFCLiasonOnceAMonth == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "PrevioslyTakeCustom":
                    #region
                    if (this.PrevioslyTakeCustom == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "CustomWhichDaypartsAllTheTime":
                    #region
                    if (Functions.cmm_stringExists(this.CustomWhichDayparts, "All The Time"))
                    {
                        numPoints = 1 ;
                    }                 
                    #endregion
                    break;
                case "CustomWhichDaypartsOvernights":
                    #region                   
                    if (Functions.cmm_stringExists(this.CustomWhichDayparts, "Overnights"))
                    {
                        numPoints = 1;
                    }                
                    #endregion
                    break;
                case "CustomWhichDaypartsWeekends":
                    #region               
                    if (Functions.cmm_stringExists(this.CustomWhichDayparts, "Weekends"))
                    {
                        numPoints = 1;
                    }                   
                    #endregion
                    break;
                case "CustomWhichDaypartsOther":
                    #region               
                  
                    if (Functions.cmm_stringExists(this.CustomWhichDayparts, "Others"))
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "CustomWhichDayparts":
                    #region
                    numPoints += this.CalculatePoints("CustomWhichDaypartsAllTheTime");
                    numPoints += this.CalculatePoints("CustomWhichDaypartsOvernights");
                    numPoints += this.CalculatePoints("CustomWhichDaypartsWeekends");
                    numPoints += this.CalculatePoints("CustomWhichDaypartsOther");                    
                    #endregion
                    break;
                case "HaveSyndicatedMorningShow":
                    #region
                    if (this.HaveSyndicatedMorningShow == 1)
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "LocalTalentDayPartsAMD":
                    #region
                    if (Functions.cmm_stringExists(this.LocalTalentDayParts, "AMD"))
                    {
                        numPoints = 1;
                    }                   
                    #endregion
                    break;
                case "LocalTalentDayPartsMidDay":
                    #region                   
                    if (Functions.cmm_stringExists(this.LocalTalentDayParts, "MidDay"))
                    {
                        numPoints = 1;
                    }                   
                    #endregion
                    break;
                case "LocalTalentDayPartsPMD":
                    #region                   
                    if (Functions.cmm_stringExists(this.LocalTalentDayParts, "PMD"))
                    {
                        numPoints = 1;
                    }                   
                    #endregion
                    break;
                case "LocalTalentDayPartsOther":
                    #region
                   
                    if (Functions.cmm_stringExists(this.LocalTalentDayParts, "Other"))
                    {
                        numPoints = 1;
                    }
                    #endregion
                    break;
                case "LocalTalentDayParts":
                    #region
                    numPoints += this.CalculatePoints("AMD");
                    numPoints += this.CalculatePoints("MidDay");
                    numPoints += this.CalculatePoints("PMD");
                    numPoints += this.CalculatePoints("Other");                   
                    #endregion
                    break;


            }

            return numPoints;

        }

        public int GrandTotalPoints()
        {
            int totalPoints = 0;
            int typePoints = 0;

            typePoints = this.CalculatePoints("TopRank");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("ThreeMonthTrend");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("InFormatCompetitor");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("HowMuchCalloutDoTheyGet");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("FormatHasTAA");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("OMTYearValue");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("HaveMusicMapLastYear");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("AirplayFollowMusicMap");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("CategoriesVaryFromOtherFormats");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("MusicStrategryVaryFromFormat");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("SpeakToFCLiasonBeforeMakingChange");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("SpeakToFCLiasonOnceAMonth");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("PrevioslyTakeCustom");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("CustomWhichDayparts");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("HaveSyndicatedMorningShow");
            totalPoints += typePoints;

            typePoints = this.CalculatePoints("LocalTalentDayParts");
            totalPoints += typePoints;

            return totalPoints;
        }
        public static CMM.FileDownloadLog GenerateReport(string formatCenterPointSystemList)
        {
            string writeData = "";
            CMM.FileDownloadLog fileDownloadLog = null;

            int userID = CMM.Functions.IntranetUserID();
            string reportName = "FormatCenterPointSystemReport_";
            string fullFileName = CMM.Reports.GetFullNamePath(userID, reportName);
            CMM.CMMExcel excelFile = new CMM.CMMExcel(fullFileName, false);
            string fileName = CMM.Functions.GetFileName(excelFile.SaveFileName);
            fileDownloadLog = CMM.FileDownloadLog.Add(userID);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.Reports.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);
        
            int rowIndex = 0;
            int columnIndex = 0;

            //build the left column
            #region
            rowIndex = 5;
            columnIndex = 0;
            excelFile.SetCellWidth(rowIndex, columnIndex, 350);
            


            rowIndex++;
            writeData = "Ratings intel. Prior to moving to FC, were they:";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);

            rowIndex++;
            writeData = "   Top 3 station?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "   Top 5 station?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Top 10 station?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");


            rowIndex++;
            writeData = "Was their 13-month trend:";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Positive?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Negative?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Stable?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they have a direct, in-format competitor?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they get callout:";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "4x month?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "2x month?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "1x month?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "<1x month?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "NO Callout?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Does their format get TAA?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they get OMTs: ";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "2x year?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "1x year?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Not in the past year, but in 2018?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Have they had a music map in the last year?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Does their airplay follow that music map?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do their categories vary from the rest of the format?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Does their music strategy vary from the rest of the format?\n(note: we would need to get format average/best practice\ninsights from individual brand teams)";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Average year";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Average CRG";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Did they speak with their FC liaison BEFORE making the change to FC?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they speak with their FC liaison AT LEAST once a month (since switching to FC)?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Did they previously take Custom? If so…";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Which version? ";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Which dayparts: (check all that apply)";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "All the time?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Overnights?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Weekends?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Other?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they have a Syndicated morning show?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Do they have local talent in:";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "AMD?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Middays?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "PMD?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");

            rowIndex++;
            writeData = "Other?";
            excelFile.WriteCellData(rowIndex, columnIndex, writeData);
            excelFile.CellAlignment(rowIndex, columnIndex, "right");
            #endregion


            string[] formatCenterPointStationArray = Functions.Split(formatCenterPointSystemList);

            //start at column 1 (so initialize to 0)
            columnIndex = 0;
            for (int counter = 0; counter < formatCenterPointStationArray.Length; counter++)
            {
                int formatCenterPointSystemID = Functions.cmm_cint(formatCenterPointStationArray[counter]);
                CMM.FormatCenterPointSystem formatCenterPointSystem = new FormatCenterPointSystem(formatCenterPointSystemID);

                if (formatCenterPointSystem.FormatCenterPointSystemID > 0)
                {
                    //move to next column
                    int totalPoints = 0;
                    int currentPointValue = 0;

                    columnIndex++;
                    rowIndex = -1;

                    CMM.Station cmmStation = new Station(formatCenterPointSystem.StationID);
                    CMM.Format cmmFormat = new Format(cmmStation.FormatID);
                    CMM.Market cmmMarket = new Market(cmmStation.MarketID);

                    //station header
                    #region

                    //market name
                    rowIndex++;
                    excelFile.SetCellWidth(rowIndex, columnIndex, 125);

                    excelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName);

                    //station
                    rowIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, cmmStation.StationName);

                    //format
                    rowIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName);

                    //??
                    rowIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, "");

                    //??
                    rowIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, "");

                    //??
                    rowIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, "");

                    #endregion


                    //now do the data
                    rowIndex++; //"Ratings intel. Prior to moving to FC, were they:";
                    excelFile.WriteCellData(rowIndex, columnIndex, "");

                    rowIndex++; //TOP3
                    currentPointValue = formatCenterPointSystem.CalculatePoints("Top3");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    rowIndex++; //top5
                    currentPointValue = formatCenterPointSystem.CalculatePoints("Top5");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    rowIndex++; //top10
                    currentPointValue = formatCenterPointSystem.CalculatePoints("Top10");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Was their 13-month trend:"
                    rowIndex++; 

                    //positive
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("ThreeMonthTrendPositive");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //negative
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("ThreeMonthTrendNegative");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //Stable
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("ThreeMonthTrendStable");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they have a direct, in-format competitor?"
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("InFormatCompetitor");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they get callout:"
                    rowIndex++;

                    //"4x month?"
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HowMuchCalloutDoTheyGet4x");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"2x month?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HowMuchCalloutDoTheyGet2x");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"1x month?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HowMuchCalloutDoTheyGet1x");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"<1x month?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HowMuchCalloutDoTheyGet1xLess");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    rowIndex++;
                    //  writeData = "NO Callout?";
                    excelFile.WriteCellData(rowIndex, columnIndex, 0);

                    //"Does their format get TAA?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("FormatHasTAA");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they get OMTs: ";
                    rowIndex++;

                    //"2x year?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("OMTYearValue2x");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"1x year?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("OMTYearValue1x");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Not in the past year, but in 2018?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("OMTYearValue2018");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Have they had a music map in the last year?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HaveMusicMapLastYear");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Does their airplay follow that music map?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("AirplayFollowMusicMap");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do their categories vary from the rest of the format?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("CategoriesVaryFromOtherFormats");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Does their music strategy vary from the rest of the format? 
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("MusicStrategryVaryFromFormat");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    rowIndex++;
                    writeData = formatCenterPointSystem.AverageYear;
                    excelFile.WriteCellData(rowIndex, columnIndex, writeData,"year");

                    rowIndex++;
                    writeData = formatCenterPointSystem.AverageCRG;
                    excelFile.WriteCellData(rowIndex, columnIndex, writeData);

                    //"Did they speak with their FC liaison BEFORE
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("SpeakToFCLiasonBeforeMakingChange");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they speak with their FC liaison AT LEAST
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("SpeakToFCLiasonOnceAMonth");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //Did they previously take Custom?
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("PrevioslyTakeCustom");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //what version
                    rowIndex++;
                    writeData = formatCenterPointSystem.CustomWhichVersion;
                    excelFile.WriteCellData(rowIndex, columnIndex, writeData);

                    //"Which dayparts: (check all that apply)";
                    rowIndex++;

                    //"All the time?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("CustomWhichDaypartsAllTheTime");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Overnights?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("CustomWhichDaypartsOvernights");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Weekends?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("CustomWhichDaypartsWeekends");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //other
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("CustomWhichDaypartsOther");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they have a Syndicated morning show?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("HaveSyndicatedMorningShow");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Do they have local talent in:";
                    rowIndex++;

                    //"AMD?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("LocalTalentDayPartsAMD");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"Middays?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("LocalTalentDayPartsMidDay");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //"PMD?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("LocalTalentDayPartsPMD");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                    //Other?";
                    rowIndex++;
                    currentPointValue = formatCenterPointSystem.CalculatePoints("LocalTalentDayPartsOther");
                    totalPoints += currentPointValue;
                    excelFile.WriteCellData(rowIndex, columnIndex, currentPointValue);

                }
            }

            excelFile.Save();

            return fileDownloadLog;

        }
        /************************************************************************************************/

    }
}
