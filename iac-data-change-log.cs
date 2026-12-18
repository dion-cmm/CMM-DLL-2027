
using System;
using System.Collections.Generic;
using System.Data;

namespace CMM
{
    public class IACDataChangeLog
    {
        /*************************************************************************/
        public const int MasterTableID = 638;
        /*************************************************************************/

        /*************************************************************************/
        /* DATABASE FIELDS
        /*************************************************************************/
        #region
        public int IACDataChangeLogID = 0;
        public int IACDataID = 0;
        public int NielsenCalendarID = 0;
        public int NielsenMarketID = 0;
        public int InternalNielsenStationID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int TallyDayPartStandardID = 0;
        public int Age = 0;
        public int Gender = 0;
        public string Ethnicity = "";
        public int PreviousValue = 0;
        public int NewValue = 0;
        public int DataType = 0;

        //computed value
        public int DifferenceValue = 0;


        //non DB fields
        public bool ValidRecord = false;

        #endregion

        #region
        /*************************************************************************/
        public IACDataChangeLog()
        {

        }
        /*************************************************************************/
        #endregion

        #region
        /*************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "IACDataChangeLog.LoadRecord(" + function + ")";

            try
            {
                this.IACDataChangeLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACDataChangeLogID", localFunction));
                this.IACDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACDataID", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID", localFunction));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID", localFunction));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.Age = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Age", localFunction));
                this.Gender = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Gender", localFunction));
                this.Ethnicity = DatabaseConnect.DataRowField(row, "Ethnicity", localFunction);
                this.DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DataType", localFunction));
                this.PreviousValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PreviousValue", localFunction));
                this.NewValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NewValue", localFunction));


                this.DifferenceValue = this.NewValue - this.PreviousValue;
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
                

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int nielsenStationID)
        {
        }        
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Add()
        {
            string localFunction = "IACDataChangeLog.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "IACDataChangeLog_Process";
                data.AddParam("@Type", "iac-data-change-log-add");
                data.AddParam("@IACDataID", this.IACDataID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                data.AddParam("@TallyEstimateDefinitionID", this.TallyEstimateDefinitionID);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@Age", this.Age);
                data.AddParam("@Gender", this.Gender);
                data.AddParam("@Ethnicity", this.Ethnicity);
                data.AddParam("@DataType", this.DataType);
                data.AddParam("@PreviousValue", this.PreviousValue);
                data.AddParam("@NewValue", this.NewValue);
                this.IACDataChangeLogID = data.NewID(true);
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
        #endregion


        public static IACDataChangeLog[] ListByMarket(int nielsenMarketID)
        {
            string localFunction = "IACDataChangeLog.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            IACDataChangeLog[] list = null;

            try
            {

                data.StoredProcedure = "IACDataChangeLog_Process";
                data.AddParam("@Type", "iac-data-change-log-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new IACDataChangeLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new IACDataChangeLog();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
     
       
        //****************************************************************************
        // REMOVE DATA
        //****************************************************************************
        #region
       
        public static void RemoveDataByCalendar(int nielsenCalendarID, int nielsenMarketID)
        {
            string localFunction = "IACDataChangeLog.RemoveDataByCalendar()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IACDataChangeLog_Process";
                data.AddParam("@Type", "iac-data-change-log-remove-data-by-calendar-market");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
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
        #endregion
        //****************************************************************************


    }

}
