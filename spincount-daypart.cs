using System;
using System.Data;


namespace CMM
{
    public class SpinCountDayPart
    {
        public const int MasterTableID = 500;



        public int SpinCountDayPartID = 0;
        public string SpinCountDayPartName = "";
        public bool DP1 = false;
        public bool DP2 = false;
        public bool DP3 = false;
        public bool DP4 = false;
        public bool DP5 = false;

        public bool Monday = false;
        public bool Tuesday = false;
        public bool Wednesday = false;
        public bool Thursday = false;
        public bool Friday = false;
        public bool Saturday = false;
        public bool Sunday = false;
        public int ShowOrder = 0;

        public bool BlankRecord = false;

        public int NumDays = 0;
        public int NumHours = 0;

        public bool CustomDayPart = false;
        public int CustomStartHour = 0;
        public int CustomEndHour = 0;


        //for specific reports
        public bool DefaultExposureCategoryArchitecture = false;
        public bool DefaultExposureCategoryArchitectureWeeklyReport = false;
        public bool DefaultExposureTableChecked = false;
        public bool ExposureColorQuintile = false;
        public bool ShowInWeeklyFormatSummary = false;

        //
        public int TotalSpins = 0;

        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;


        //non-db
        public int Quintile = 0;
        public string QuintileStyle = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //
        public bool ValidRecord = false;

        #region
        public SpinCountDayPart()
        {

        }
        public SpinCountDayPart(long spinCountDayPartID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SpinCountDayPart(id)";

            try
            {

                data.StoredProcedure = "SpinCountDayPart_Process";
                data.AddParam("@Type", "spincount-daypart-information");
                data.AddParam("@SpinCountDayPartID", spinCountDayPartID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("spinCountDayPartID", spinCountDayPartID);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SpinCountDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinCountDayPartID"));
                this.SpinCountDayPartName = DatabaseConnect.DataRowField(row, "SpinCountDayPartName");
                this.DP1 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP1"));
                this.DP2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP2"));
                this.DP3 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP3"));
                this.DP4 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP4"));
                this.DP5 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP5"));

                this.Monday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Monday"));
                this.Tuesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Tuesday"));
                this.Wednesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Wednesday"));
                this.Thursday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Thursday"));
                this.Friday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Friday"));
                this.Saturday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Saturday"));
                this.Sunday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Sunday"));

                this.BlankRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BlankRecord"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));

                this.NumDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumDays"));
                this.NumHours = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumHours"));

                this.DefaultExposureCategoryArchitecture = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultExposureCategoryArchitecture"));
                this.DefaultExposureCategoryArchitectureWeeklyReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultExposureCategoryArchitectureWeeklyReport"));
                this.DefaultExposureTableChecked = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultExposureTableChecked"));
                this.ExposureColorQuintile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureColorQuintile"));

                this.ShowInWeeklyFormatSummary= Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowInWeeklyFormatSummary"));


                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");

                this.CustomDayPart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomDayPart"));
                this.CustomStartHour = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomStartHour"));
                this.CustomEndHour = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomEndHour"));

            }
            catch (Exception ex)
            {
                Log log = new Log("Owner.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion

        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            CMM.Data.UpdateField(SpinCountDayPart.MasterTableID, fieldName, this.SpinCountDayPartID, fieldValue);           
        }
        public static string Update(int spinCountDayPartID, string fieldName, object fieldValue)
        {
            SpinCountDayPart spinCountDayPart = new SpinCountDayPart(spinCountDayPartID);
            spinCountDayPart.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SpinCountDayPartName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the SpinCount Day Part");
            }

            try
            {

                data.StoredProcedure = "SpinCountDayPart_Process";
                data.AddParam("@Type", "spincount-daypart-add");
                data.AddParam("@SpinCountDayPartName", this.SpinCountDayPartName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SpinCountDayPartID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SpinCountDayPartID.ToString());


        }
        public static string Remove(int spinCountDayPartID)
        {
            CMM.SpinCountDayPart spinCountDayPart = new CMM.SpinCountDayPart(spinCountDayPartID);
            return spinCountDayPart.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SpinCountDayPartID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this record");
            }


            this.Update("RemovedBy", Functions.CurrentUser());
            this.Update("DateRemoved", "getdate()");

            return CMM.JSON.jsonWrite(true, "success");
        }

        #endregion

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
                fieldID = AdminField.GetFieldID(CMM.SpinCountDayPart.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SpinCountDayPartID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static SpinCountDayPart[] List( )
        {
            SpinCountDayPart[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "SpinCounDayPart.List()";

            try
            {

                data.StoredProcedure = "SpinCountDayPart_Process";
                data.AddParam("@Type", "spincount-daypart-list");
                dt = data.GetData(true, localFunction);
                theList = new SpinCountDayPart[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SpinCountDayPart();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner.MarketList", Functions.WebsiteRootLocation());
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

        public static DropDownData[] DropDownList(SpinCountDayPart[] spinCountList = null)
        {
            //if it's not sent in, then get the this list
            if (spinCountList == null)
            {
                spinCountList = List();
            }

            DropDownData[] dropDownList = new DropDownData[spinCountList.Length];

            for (int counter = 0; counter < spinCountList.Length; counter++)
            {
                SpinCountDayPart spinCount = spinCountList[counter];

                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = spinCount.SpinCountDayPartID.ToString();
                dropDownList[counter].DropDownDescription = spinCount.SpinCountDayPartName;
                dropDownList[counter].disable = spinCount.BlankRecord;
            }

            return dropDownList;
        }

        public void CalculateSpinCounts(int mediabaseSongID, CMM.MediabaseAirPlayLogs[] airPlayLogs)
        {
            if (airPlayLogs != null)
            {
                //let's filter out the MBSID, so we only have those with the MBSID that we need                    
                CMM.MediabaseAirPlayLogs[] filteredAirPlayLogs = Array.FindAll(airPlayLogs, x => x.MediabaseSongID == mediabaseSongID);

                //loop through the airplay logs
                for (int airplayCounter = 0; airplayCounter < filteredAirPlayLogs.Length; airplayCounter++)
                {
                    //get a single reference to the log and then initiate the ValidRecord to false
                    CMM.MediabaseAirPlayLogs airplayLog = filteredAirPlayLogs[airplayCounter];
                    airplayLog.ValidRecord = false;

                    //check to see if it qualifies for the day of the week filter
                    #region
                    bool validDaySpan = false;
                    switch (airplayLog.DayOfWeek)
                    {
                        case 0: //Sunday
                            if (this.Sunday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 1: //Monday
                            if (this.Monday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 2: //Tuesday
                            if (this.Tuesday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 3: //Wednesday
                            if (this.Wednesday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 4: //Thursday
                            if (this.Thursday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 5: //Friday
                            if (this.Friday)
                            {
                                validDaySpan = true;
                            }
                            break;
                        case 6: //Saturdya
                            if (this.Saturday)
                            {
                                validDaySpan = true;
                            }
                            break;

                    }
                    #endregion

                    //if the day of the week is valid, then we want to continue
                    //and try the day parts
                    if (validDaySpan)
                    {
                        bool validDayPart = false;
                        switch (airplayLog.DayPart)
                        {
                            case 1:
                                if (this.DP1)
                                {
                                    validDayPart = true;
                                }
                                break;
                            case 2:
                                if (this.DP2)
                                {
                                    validDayPart = true;
                                }
                                break;
                            case 3:
                                if (this.DP3)
                                {
                                    validDayPart = true;
                                }
                                break;
                            case 4:
                                if (this.DP4)
                                {
                                    validDayPart = true;
                                }
                                break;
                            case 5:
                                if (this.DP5)
                                {
                                    validDayPart = true;
                                }
                                break;
                        }

                        //if they pass the valid day part as well, then they are goo
                        if (validDayPart)
                        {
                            airplayLog.ValidRecord = true;
                        }
                    }
                }

                //after tagging the proper records, filter out the good ones
                filteredAirPlayLogs = Array.FindAll(filteredAirPlayLogs, x => x.ValidRecord == true);
                //the remaining result is the number of spins
                this.TotalSpins = filteredAirPlayLogs.Length;
            }

        }
        public static SpinCountDayPart GetSpinCount(int spinCountDayPartID)
        {
            SpinCountDayPart[] spinCountList = SpinCountDayPart.List();
            SpinCountDayPart checkSpinCount = new SpinCountDayPart();
            for (int counter = 0; counter < spinCountList.Length; counter++)
            {
                SpinCountDayPart findSpinCountDayPart = spinCountList[counter];
                if (findSpinCountDayPart.SpinCountDayPartID == spinCountDayPartID)
                {
                    return findSpinCountDayPart;
                }
            }

            return checkSpinCount;
        }
        public string GeDayPartString()
        {
            string dayPartString = "";

            if (this.DP1)
            {
                if (!string.IsNullOrEmpty(dayPartString))
                {
                    dayPartString += ",";
                }
                dayPartString += "1";
            }
            if (this.DP2)
            {
                if (!string.IsNullOrEmpty(dayPartString))
                {
                    dayPartString += ",";
                }
                dayPartString += "2";
            }
            if (this.DP3)
            {
                if (!string.IsNullOrEmpty(dayPartString))
                {
                    dayPartString += ",";
                }
                dayPartString += "3";
            }
            if (this.DP4)
            {
                if (!string.IsNullOrEmpty(dayPartString))
                {
                    dayPartString += ",";
                }
                dayPartString += "4";
            }
            if (this.DP5)
            {
                if (!string.IsNullOrEmpty(dayPartString))
                {
                    dayPartString += ",";
                }
                dayPartString += "5";
            }


            return dayPartString;
        }
        public string GetDayOfWeekString()
        {
            string dayOfWeekString = "";

            if (this.Sunday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_SUNDAY.ToString();
            }
            if (this.Monday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_MONDAY.ToString();
            }
            if (this.Tuesday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_TUESDAY.ToString();
            }
            if (this.Wednesday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_WEDNESDAY.ToString();
            }
            if (this.Thursday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_THURSDAY.ToString();
            }
            if (this.Friday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_FRIDAY.ToString();

            }
            if (this.Sunday)
            {
                if (!string.IsNullOrEmpty(dayOfWeekString))
                {
                    dayOfWeekString += ",";
                }
                dayOfWeekString += Globals.DAY_OF_WEEK_SUNDAY.ToString();
            }

            return dayOfWeekString;
        }
      
        public static int GetIndex(int spinCountDayPartID)
        {
            SpinCountDayPart[] spinCountDayPartList = List();

            for (int counter = 0; counter < spinCountDayPartList.Length; counter++)
            {
                SpinCountDayPart spinCountDayPart = spinCountDayPartList[counter];
                if (spinCountDayPart.SpinCountDayPartID == spinCountDayPartID)
                {
                    return counter;
                }
            }

            return 0;
        }
    }
}
