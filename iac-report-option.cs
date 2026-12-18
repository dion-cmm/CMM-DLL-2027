

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.IO.Packaging;
using System.Linq;
using static CMM.Reports;

namespace CMM
{

    public class IACReportOption
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 12;
        /*************************************************************************/

        /*************************************************************************/
        /* GLOBAL CONST */
        /*************************************************************************/
        #region
        public const int IAC_BOOK_OPTION_TYPE_MOST_RECENT = 1;
        public const int IAC_BOOK_OPTION_TYPE_SPECIFIC = 2;

        public const int IAC_STATION_OPTION_ALL = 1;
        public const int IAC_STATION_OPTION_SPECIFIC_STATIONS = 2;
        public const int IAC_STATION_OPTION_BY_BAND = 3;
        public const int IAC_STATION_OPTION_BY_FORMAT = 4;
        public const int IAC_STATION_OPTION_BY_OWNER = 5;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* VARIABLES */
        /*************************************************************************/
        #region
        public const int MasterTableID = 109;

        public int IACReportOptionID = 0;
        public int IACReportID = 0;
        public int NielsenMarketID = 0;

        public IACReportOption() { }
        public IACReportOption(int iacReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;

            try
            {

                data.StoredProcedure = "IACReportOption_Process";
                data.AddParam("@Type", "iac-report-information");
                data.AddParam("@IACReportOptionID", iacReportID);
                dt = data.GetData(true, "PPM.IACReportOption()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "IACReportOption()");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("PPM.IACReportOption", Functions.WebsiteRootLocation());
                log.AddNote("IACReportOptionID", iacReportID);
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
                this.IACReportOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACReportOptionID"));
                this.IACReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACReportID"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));                
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReportOption.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* Add Updates */
        /*************************************************************************/
        #region
        public void Add()
        {
            

        }
        public static int Add(int marketID, int personnelID)
        {
            int iacReportID = 0;

            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "IACReportOption_Process";
                data.AddParam("@Type", "iac-report-add");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@MarketID", marketID);
                iacReportID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReportOption.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }

            return iacReportID;
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACReportOption.MasterTableID, fieldName, this.IACReportOptionID, fieldValue, trackChanges);
        }
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        /* Calendar Settings */
        /*************************************************************************/
        #region
        public static NielsenCalendar[] GetCalendarList(int iacReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenCalendar[] list = null;
            int counter = 0;
            string localFunction = "IACReport.GetCalendarList()";

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-calendar-list");
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
        public static void RemoveCalendar(int iacReportID, int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-remove-calendar");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.Execute();
            }            
            finally
            {
                data.Dispose();
            }

        }
        public static void AddCalendar(int iacReportID, int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-add-calendar");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void UpdateCalendarList(int iacReportID, string nielsenCalendarList)
        {
            string[] nielsenCalendarArray = Functions.Split(nielsenCalendarList);
            CMM.NielsenCalendar[] calendarOptionList = GetCalendarList(iacReportID);

            //let's see if it's already in the list and remove the ones that aren't
            for (int optionCounter = 0; optionCounter < calendarOptionList.Length; optionCounter++)
            {
                CMM.NielsenCalendar optionCalendar = calendarOptionList[optionCounter];
                bool calendarFound = false;

                for (int arrayCounter = 0; arrayCounter < nielsenCalendarArray.Length; arrayCounter++)
                {
                    int nielsenCalendarID = Functions.cmm_cint(nielsenCalendarArray[arrayCounter]);
                    if (nielsenCalendarID == optionCalendar.NielsenCalendarID)
                    {
                        calendarFound = true;
                        break;
                    }
                }

                //if it wasn't found, we need to remove it
                if (!calendarFound)
                {
                    RemoveCalendar(iacReportID, optionCalendar.NielsenCalendarID);
                }
            }

            //now add any in the new list
            for (int arrayCounter = 0; arrayCounter < nielsenCalendarArray.Length; arrayCounter++)
            {
                int nielseCalendarID = Functions.cmm_cint(nielsenCalendarArray[arrayCounter]);
                if (nielseCalendarID > 0)
                {
                    bool calendarFound = false;
                    for (int optionCounter = 0; optionCounter < calendarOptionList.Length; optionCounter++)
                    {
                        CMM.NielsenCalendar optionCalendar = calendarOptionList[optionCounter];
                        if (optionCalendar.NielsenCalendarID == nielseCalendarID)
                        {
                            calendarFound = true;
                            break;
                        }
                    }

                    if (!calendarFound)
                    {
                        AddCalendar(iacReportID, nielseCalendarID);
                    }
                }
            }
        }
        public static bool CalendarChecked(NielsenCalendar[] nielsenCalendarList, int nielsenCalendarID)
        {
            bool calendarFound = false;

            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                if (nielsenCalendar.NielsenCalendarID == nielsenCalendarID)
                {
                    calendarFound = true;
                    break;
                }
            }


            return calendarFound;
        }
        #endregion

        /*************************************************************************/
        /* Station Settings */
        /*************************************************************************/
        #region
        public static NielsenStation[] StationSelectedList(int iacReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenStation[] list = null;
            int counter = 0;
            string localFunction = "IACReport.GetStationList()";

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-selected-station-list");
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenStation();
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
        public static void StationRemove(int iacReportID, int internalNielsenStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-remove-station");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@InternalNielsenStationID", internalNielsenStationID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void StationAdd(int iacReportID, int internalNielsenStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-add-station");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@InternalNielsenStationID", internalNielsenStationID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }

        public static bool StationSelected(CMM.NielsenStation[] selectedStationList, int internalNielsenStationID)
        {
            bool recordSelected = false;


            for (int selectedCounter = 0; selectedCounter < selectedStationList.Length; selectedCounter++)
            {
                CMM.NielsenStation selectedStation = selectedStationList[selectedCounter];

                if (internalNielsenStationID == selectedStation.InternalNielsenStationID)
                {
                    if (selectedStation.InternalNielsenStationID != 0)
                    {
                        recordSelected = true;
                        break;
                    }
                }
            }



            return recordSelected;
        }
        #endregion

        /*************************************************************************/
        /* Format Settings */
        /*************************************************************************/
        #region
        public static CMM.Format[] FormatSelectedList(int iacReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Format[] list = null;
            int counter = 0;
            string localFunction = "IACReport.GetSelectedFormatList()";

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-selected-format-list");
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Format[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Format();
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
        public static void FormatRemove(int iacReportID, int cmmFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);

            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-remove-format");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@CMMFormatID", cmmFormatID);
                data.Execute();

            }
            finally
            {
                data.Dispose();
            }

        }
        public static void FormatAdd(int iacReportID, int cmmFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);


            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-add-format");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@CMMFormatID", cmmFormatID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static bool FormatSelected(CMM.Format[] selectedFormatList, int cmmFormatID)
        {
            bool recordSelected = false;


            for (int selectedCounter = 0; selectedCounter < selectedFormatList.Length; selectedCounter++)
            {
                CMM.Format cmmFormat = selectedFormatList[selectedCounter];

                if (cmmFormatID == cmmFormat.FormatID)
                {
                    if (cmmFormatID != 0)
                    {
                        recordSelected = true;
                        break;
                    }
                }
            }



            return recordSelected;
        }

        #endregion

        /*************************************************************************/
        /* Owner Settings */
        /*************************************************************************/
        #region
        public static CMM.Owner[] OwnerSelectedList(int iacReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Owner[] list = null;
            int counter = 0;
            string localFunction = "IACReport.OwnerSelectedList()";

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-selected-owner-list");
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Owner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Owner();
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
        public static void OwnerRemove(int iacReportID, int cmmOwnerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);


            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-remove-owner");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@CMMOwnerID", cmmOwnerID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void OwnerAdd(int iacReportID, int cmmOwnerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.IACReport iacReport = new CMM.IACReport(iacReportID);
            iacReport.Update("ReportValidated", false);


            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-option-add-owner");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@CMMOwnerID", cmmOwnerID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static bool OwnerSelected(CMM.Owner[] selectedOwnerList, int cmmOwnerID)
        {
            bool recordSelected = false;


            for (int selectedCounter = 0; selectedCounter < selectedOwnerList.Length; selectedCounter++)
            {
                CMM.Owner cmmOwner = selectedOwnerList[selectedCounter];

                if (cmmOwnerID == cmmOwner.OwnerID)
                {
                    if (cmmOwnerID != 0)
                    {
                        recordSelected = true;
                        break;
                    }
                }
            }



            return recordSelected;
        }
        #endregion

    }
}

