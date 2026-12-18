using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class SportsTeam
    {

        #region
        public const int MasterTableID = 633;


        public int SportsTeamID = 0;
        public string SportsTeamName = "";
        public int MarketID = 0;
        public bool WithIHeartMedia = false;
        public int SportsLeagueID = 0;

        public string AddedBy = "";
        public string DateAdded = "";

        public string RemovedBy = "";
        public string DateRemoved = "";

        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region

        public SportsTeam()
        {

        }
        public SportsTeam(int sportsTeamID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SportsTeam()";

            try
            {
                data.StoredProcedure = "SportsTeam_Process";
                data.AddParam("@Type", "sports-team-information");
                data.AddParam("@SportsTeamID", sportsTeamID);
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
                log.AddNote("SportsTeamID", sportsTeamID);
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

                this.SportsTeamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SportsTeamID"));
                this.SportsTeamName = DatabaseConnect.DataRowField(row, "SportsTeamName");
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.WithIHeartMedia = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WithIHeartMedia"));
                this.SportsLeagueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SportsLeagueID"));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SportsTeam.MasterTableID, fieldName, this.SportsTeamID, fieldValue, trackChanges);
        }
        public static string Update(int sportsTeamID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SportsTeam sportsTeam = new SportsTeam(sportsTeamID);
            sportsTeam.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SportsTeamName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Division");
            }

            try
            {

                data.StoredProcedure = "SportsTeam_Process";
                data.AddParam("@Type", "sports-team-add");
                data.AddParam("@SportsTeamName", this.SportsTeamName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SportsTeamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SportsTeamID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SportsTeamID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Division");
            }

        }
        public static string Remove(int sportsTeamID)
        {
            CMM.SportsTeam sportsTeam  = new CMM.SportsTeam(sportsTeamID);
            return sportsTeam.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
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
                fieldID = AdminField.GetFieldID(CMM.SportsTeam.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SportsTeamID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static SportsTeam[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SportsTeam[] theList = null;
            int counter = 0;
            string localFunction = "SportsTeam.List()";

            try
            {

                data.StoredProcedure = "SportsTeam_Process";
                data.AddParam("@Type", "sports-team-list");
                dt = data.GetData(true, "SportsTeam.List");
                theList = new SportsTeam[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SportsTeam();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("SportsTeam.List", Functions.WebsiteRootLocation());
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

        public static SportsTeam[] ListByMarket(int cmmMarketID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SportsTeam[] theList = null;
            int counter = 0;
            string localFunction = "SportsTeam.List()";

            try
            {

                data.StoredProcedure = "SportsTeam_Process";
                data.AddParam("@Type", "sports-team-list-by-market");
                data.AddParam("@MarketID", cmmMarketID);
                dt = data.GetData(true, "SportsTeam.List");
                theList = new SportsTeam[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SportsTeam();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("SportsTeam.List", Functions.WebsiteRootLocation());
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

        public static SportsTeam[] ListByLeague(int sportsLeagueID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SportsTeam[] theList = null;
            int counter = 0;
            string localFunction = "SportsTeam.List()";

            try
            {

                data.StoredProcedure = "SportsTeam_Process";
                data.AddParam("@Type", "sports-team-list-by-league");
                data.AddParam("@SportsLeagueID", sportsLeagueID);
                dt = data.GetData(true, "SportsTeam.List");
                theList = new SportsTeam[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SportsTeam();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("SportsTeam.List", Functions.WebsiteRootLocation());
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


        public static DropDownData[] DropDownList(SportsTeam[] sportsTeamList = null)
        {

            if (sportsTeamList == null)
            {
                sportsTeamList = SportsTeam.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[sportsTeamList.Length];

            for (int counter = 0; counter < sportsTeamList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = sportsTeamList[counter].SportsTeamID.ToString();
                dropDownList[counter].DropDownDescription = sportsTeamList[counter].SportsTeamName;
            }

            return dropDownList;

        }   
        
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.SportsTeam(this.SportsTeamID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.SportsTeam(this.SportsTeamID, this.SportsTeamName, showHref, newPage);
            }
        }

        #endregion

    }
}
