using System;
using System.Data;
using System.IO;
using System.Linq;
using static CMM.IHeartTrendSingleFileReport;

namespace CMM
{
    public class AnalystBadSong
    {
        /*************************************************************************/
        public const int MasterTableID = 639;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int AnalystBadSongID = 0;
        public string AnalystFileName = "";
        public int ProjectID = 0;
        public string ArtistName = "";
        public string SongTitle = "";
        public int MediabaseSongID = 0;
        public int HookExchangeID = 0;
        public bool Processed = false;
        public string DateAdded = "";
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        #region
        public AnalystBadSong() { }
        public AnalystBadSong(int analystBadSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "AnalystBadSong(int)";
            try
            {
                data.StoredProcedure = "AnalystBadSong_Process";
                data.AddParam("@Type", "analyst-bad-song-information");
                data.AddParam("@AnalystBadSongID", analystBadSongID);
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
            string localFunction = "AnalystBadSongs.LoadRecord(" + function + ")";
            try
            {
                this.AnalystBadSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnalystBadSongID", localFunction));
                this.AnalystFileName = DatabaseConnect.DataRowField(row, "AnalystFileName", localFunction);
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", localFunction);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", localFunction);
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                this.HookExchangeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookExchangeID", localFunction));
                this.Processed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Processed", localFunction));



                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(AnalystBadSong.MasterTableID, fieldName, this.AnalystBadSongID, fieldValue);
        }
        public static void Update(int analystBadSongID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenMarket nielsenMarket = new NielsenMarket(analystBadSongID);
            nielsenMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AnalystBadSong_Process";
                data.AddParam("@Type", "analyst-bad-song-add");
                data.AddParam("@AnalystFileName", this.AnalystFileName);
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@ArtistName", this.ArtistName);
                data.AddParam("@SongTitle", this.SongTitle);
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@HookExchangeID", this.HookExchangeID);
                this.AnalystBadSongID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.AnalystBadSongID.ToString());
        }
        public static void Remove(int analystBadSongID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AnalystBadSong_Process";
                data.AddParam("@Type", "analyst-bad-song-remove");
                data.AddParam("@AnalystBadSongID", analystBadSongID);
                data.Execute();
            }            
            finally
            {
                data.Dispose();
            }
        }
        public static void ProcessRecords()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AnalystBadSong_Process";
                data.AddParam("@Type", "analyst-bad-song-remove");
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }
        }
        /*************************************************************************/



    }
}
