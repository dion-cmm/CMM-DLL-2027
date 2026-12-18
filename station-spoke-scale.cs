using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class StationSpokeScale
    {
        /*************************************************************************/
        public const int MasterTableID = 571;
        /*************************************************************************/

        /*************************************************************************/
        public int StationSpokeScaleID = 0;
        public string ScoreDate = "";
        public int StationID = 0;
        public string GRCCategory = "";

        public double RedLower = 0;
        public double RedUpper = 0;
        public double YellowLower = 0;
        public double YellowUpper = 0;

        public double GreenLower = 0;
        public double GreenUpper = 0;

        /*************************************************************************/
        public StationSpokeScale()
        {
        }
        public StationSpokeScale(int stationSpokeScaleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationSpokeScale(int)";
            try
            {

                data.StoredProcedure = "StationSpokeScale_Process";
                data.AddParam("@Type", "station-spole-scale-information");
                data.AddParam("@StationSpokeScaleID", stationSpokeScaleID);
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
            string localFunction = "StationSpokeScale.LoadRecord(" + function + ")";
            try
            {
                this.StationSpokeScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSpokeScaleID", localFunction));
                this.ScoreDate = DatabaseConnect.DataRowField(row, "StationSpokeScaleName", localFunction);
                this.GRCCategory = DatabaseConnect.DataRowField(row, "GRCCategory", localFunction);
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));

                this.RedLower = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "RedLower", localFunction));
                this.RedUpper = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "RedUpper", localFunction));
                this.YellowLower = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "YellowLower", localFunction));
                this.YellowUpper = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "YellowUpper", localFunction));
                this.GreenLower = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "GreenLower", localFunction));
                this.GreenUpper = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "GreenUpper", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationSpokeScale.MasterTableID, fieldName, this.StationSpokeScaleID, fieldValue);
        }
        public static void Update(int stationSpokeScaleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationSpokeScale stationSpokeScale = new StationSpokeScale(stationSpokeScaleID);
            stationSpokeScale.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "StationSpokeScale_Process";
                data.AddParam("@Type", "station-spole-scale-add");
                data.AddParam("@ScoreDate", this.ScoreDate);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@RedLower", this.RedLower);
                data.AddParam("@RedUpper", this.RedUpper);
                data.AddParam("@YellowLower", this.YellowLower);
                data.AddParam("@YellowUpper", this.YellowUpper);
                data.AddParam("@GreenLower", this.GreenLower);
                data.AddParam("@GreenUpper", this.GreenUpper);
                data.AddParam("@GRCCategory", this.GRCCategory);
                this.StationSpokeScaleID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.StationSpokeScaleID.ToString());
        }        
        /*************************************************************************/

        /*************************************************************************/
    
        public static StationSpokeScale[] List(int stationID, string scoreDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StationSpokeScale[] list = null;
            int counter = 0;
            string localFunction = "StationSpokeScale.List()";

            try
            {

                data.StoredProcedure = "StationSpokeScale_Process";
                data.AddParam("@Type", "station-spole-scale-list");
                data.AddParam("@StationID", stationID);
                data.AddParam("@ScoreDate", scoreDate);
                dt = data.GetData(true, localFunction);
                list = new StationSpokeScale[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StationSpokeScale();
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
    
        /*************************************************************************/
    }
}
