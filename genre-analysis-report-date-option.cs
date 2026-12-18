using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Graph.Models;

namespace CMM
{
    public class GenreAnalysisReportDateOption
    {
        /**************************************************************************/
        public const int MasterTableID = 625;
        /**************************************************************************/


        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportDateOptionID = 0;
        public string GenreAnalysisReportDateOptionName = "";
        public string EndDate = "";
        public int ShowOrder = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        /**************************************************************************/


        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion
        /************************************************************************************************/
        /**************************************************************************/
        public GenreAnalysisReportDateOption()
        {

        }
        public GenreAnalysisReportDateOption(int genreAnalysisReportDateOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysisReportDateOption()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReportDateOption_Process";
                data.AddParam("@Type", "genre-analysis-report-date-option-information");
                data.AddParam("@GenreAnalysisReportDateOptionID", genreAnalysisReportDateOptionID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "GenreAnalysisReportDateOption.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportDateOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportDateOptionID"));
                this.GenreAnalysisReportDateOptionName = DatabaseConnect.DataRowField(row, "GenreAnalysisReportDateOptionName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        /**************************************************************************/

        /**************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportDateOption_Process";
                data.AddParam("@Type", "genre-analysis-report-date-option-add");
                data.AddParam("@GenreAnalysisReportDateOptionName", this.GenreAnalysisReportDateOptionName);
                this.GenreAnalysisReportDateOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisReportDateOptionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportDateOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }

        public static string AddForm()
        {
            int groupTypeID = CMM.Functions.FormDataNumber("StationGroupType");
            int genreAnalysisReportID = CMM.Functions.FormDataNumber("GenreAnalysisReportID");
            int genreAnalysisReportDateOptionID = CMM.Functions.FormDataNumber("GenreAnalysisReportDateOptionID");
            CMM.GenreAnalysisReportDateOption reportGroup = new GenreAnalysisReportDateOption();

            if (genreAnalysisReportDateOptionID > 0)
            {
                reportGroup = new GenreAnalysisReportDateOption(genreAnalysisReportDateOptionID);
            }

           


            //reorder the group list
            return CMM.JSON.jsonWrite(true, genreAnalysisReportDateOptionID.ToString());

        }


        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisReportDateOption.MasterTableID, fieldName, this.GenreAnalysisReportDateOptionID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportDateOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReportDateOption report = new GenreAnalysisReportDateOption(genreAnalysisReportDateOptionID);
            report.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string Remove(int genreAnalysisReportDateOptionID)
        {
            GenreAnalysisReportDateOption option = new GenreAnalysisReportDateOption(genreAnalysisReportDateOptionID);
            return option.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportDateOption_Process";
                data.AddParam("@Type", "genre-analysis-report-date-option-remove");
                data.AddParam("@GenreAnalysisReportDateOptionID", this.GenreAnalysisReportDateOptionID);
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

            return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportDateOptionID.ToString());
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static GenreAnalysisReportDateOption[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReportDateOption[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReportDateOption.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReportDateOption_Process";
                data.AddParam("@Type", "genre-analysis-report-date-option-list");
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReportDateOption[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReportDateOption();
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
        /************************************************************************************************/


    }

}
