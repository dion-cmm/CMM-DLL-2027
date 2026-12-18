using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class GenreAnalysisReportGroupStation
    {
        /**************************************************************************/
        public const int MasterTableID = 595;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportGroupStationID = 0;
        public int GenreAnalysisReportGroupID = 0;
        public int CMMStationID = 0;
        public int ShowOrder = 0;
        /**************************************************************************/

        /**************************************************************************/
        public CMM.GenreAnalysisReport.Data[] StationDataList = null;
        public CMM.Station CMMStation = null;
        public CMM.MediabaseAirPlayLogs[] AirplayLogs = null;
        public CMM.NPG.Song[] SongList = null;

        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion
        /************************************************************************************************/
        /**************************************************************************/
        public GenreAnalysisReportGroupStation()
        {

        }
        public GenreAnalysisReportGroupStation(int genreAnalysisReportGroupStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysis()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReportGroupStation_Process";
                data.AddParam("@Type", "genre-analysis-report-group-station-information");
                data.AddParam("@GenreAnalysisReportGroupStationID", genreAnalysisReportGroupStationID);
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
            string localFunction = "GenreAnalysisReportGroupStation.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportGroupStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportGroupStationID"));
                this.GenreAnalysisReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportGroupID"));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));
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

                data.StoredProcedure = "GenreAnalysisReportGroupStation_Process";
                data.AddParam("@Type", "genre-analysis-report-group-station-add");
                data.AddParam("@GenreAnalysisReportGroupID", this.GenreAnalysisReportGroupID);
                data.AddParam("@CMMStationID", this.CMMStationID);
                this.GenreAnalysisReportGroupStationID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisReportGroupStationID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportGroupStationID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }

        public static void ReOrder(int genreAnalysisReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportGroupStation_Process";
                data.AddParam("@Type", "genre-analysis-report-group-station-reorder");
                data.AddParam("@GenreAnalysisReportGroupID", genreAnalysisReportGroupID);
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
        public static void ReOrder(string genreAnalysisReportGroupStationIDList)
        {
            string[] idArray = Functions.Split(genreAnalysisReportGroupStationIDList);

            int showOrder = 0;
            for (int counter = 0; counter < idArray.Length; counter++)
            {
                int genreAnalysisReportGroupStationID = Functions.cmm_cint(idArray[counter]);

                if (genreAnalysisReportGroupStationID > 0)
                {
                    showOrder++;
                    CMM.GenreAnalysisReportGroupStation.Update(genreAnalysisReportGroupStationID, "ShowOrder", showOrder);
                }
            }

        }
        /************************************************************************************************/


        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisReportGroupStation.MasterTableID, fieldName, this.GenreAnalysisReportGroupStationID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportGroupStationID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReportGroupStation record = new GenreAnalysisReportGroupStation(genreAnalysisReportGroupStationID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string Remove(int genreAnalysisReportGroupStationID)
        {
            GenreAnalysisReportGroupStation option = new GenreAnalysisReportGroupStation(genreAnalysisReportGroupStationID);
            return option.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportGroupStation_Process";
                data.AddParam("@Type", "genre-analysis-report-group-station-remove");
                data.AddParam("@GenreAnalysisReportGroupStationID", this.GenreAnalysisReportGroupStationID);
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

            return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportGroupID.ToString());
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static GenreAnalysisReportGroupStation[] List(int genreAnalysisReportGroupID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReportGroupStation[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReportGroupStation.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReportGroupStation_Process";
                data.AddParam("@Type", "genre-analysis-report-group-station-list");
                data.AddParam("@GenreAnalysisReportGroupID", genreAnalysisReportGroupID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReportGroupStation();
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
