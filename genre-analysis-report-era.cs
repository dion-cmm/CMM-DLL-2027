using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class GenreAnalysisReportEra
    {
        /**************************************************************************/
        public const int MasterTableID = 593;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportEraID = 0;
        public int GenreAnalysisReportID = 0;
        public int EraTypeID = 0;
        public int ShowOrder = 0;
        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion
        /************************************************************************************************/
        /**************************************************************************/
        public GenreAnalysisReportEra()
        {

        }
        public GenreAnalysisReportEra(int genreAnalysisReportEraID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysis()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReportEra_Process";
                data.AddParam("@Type", "genre-analysis-report-era-information");
                data.AddParam("@GenreAnalysisReportEraID", genreAnalysisReportEraID);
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
            string localFunction = "GenreAnalysisReportEra.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportEraID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportEraID"));
                this.GenreAnalysisReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportID"));
                this.EraTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraTypeID"));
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
        public static string Add(int genreAnalysisReportID, int eraTypeID)
        {
            GenreAnalysisReportEra addEra = new GenreAnalysisReportEra();
            addEra.EraTypeID = eraTypeID;
            addEra.GenreAnalysisReportID = genreAnalysisReportID;
            return addEra.Add();
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportEra_Process";
                data.AddParam("@Type", "genre-analysis-report-era-add");
                data.AddParam("@GenreAnalysisReportID", this.GenreAnalysisReportID);
                data.AddParam("@EraTypeID", this.EraTypeID);
                this.GenreAnalysisReportEraID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisReportEraID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportEraID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisReportEra.MasterTableID, fieldName, this.GenreAnalysisReportEraID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportEraID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReportEra record = new GenreAnalysisReportEra(genreAnalysisReportEraID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string Remove(int genreAnalysisReportEraID)
        {
            GenreAnalysisReportEra option = new GenreAnalysisReportEra(genreAnalysisReportEraID);
            return option.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportEra_Process";
                data.AddParam("@Type", "genre-analysis-report-era-remove");
                data.AddParam("@GenreAnalysisReportEraID", this.GenreAnalysisReportEraID);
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

            return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportID.ToString());
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static GenreAnalysisReportEra[] List(int genreAnalysisReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReportEra[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReportEra.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReportEra_Process";
                data.AddParam("@Type", "genre-analysis-report-era-list");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReportEra[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReportEra();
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

        /************************************************************************************************/

        public static void ReOrder(int genreAnalysisReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportEra_Process";
                data.AddParam("@Type", "genre-analysis-report-era-reorder");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void ReOrder(string genreAnalysisReportEraIDList)
        {
            string[] idArray = Functions.Split(genreAnalysisReportEraIDList);

            int showOrder = 0;
            for (int counter = 0; counter < idArray.Length; counter++)
            {
                int genreAnalysisReportEraID = Functions.cmm_cint(idArray[counter]);

                if (genreAnalysisReportEraID > 0)
                {
                    showOrder++;
                    CMM.GenreAnalysisReportEra.Update(genreAnalysisReportEraID, "ShowOrder", showOrder);
                }
            }

        }
    }

}
