using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class SportsLeague
    {

        #region
        public const int MasterTableID = 632;


        public int SportsLeagueID = 0;
        public string SportsLeagueName = "";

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

        public SportsLeague()
        {

        }
        public SportsLeague(int sportsLeagueID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SportsLeague()";

            try
            {
                data.StoredProcedure = "SportsLeague_Process";
                data.AddParam("@Type", "sports-league-information");
                data.AddParam("@SportsLeagueID", sportsLeagueID);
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
                log.AddNote("SportsLeagueID", sportsLeagueID);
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

                this.SportsLeagueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SportsLeagueID"));
                this.SportsLeagueName = DatabaseConnect.DataRowField(row, "SportsLeagueName");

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
            CMM.Data.UpdateField(SportsLeague.MasterTableID, fieldName, this.SportsLeagueID, fieldValue, trackChanges);
        }
        public static string Update(int sportsLeagueID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SportsLeague sportsLeague = new SportsLeague(sportsLeagueID);
            sportsLeague.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SportsLeagueName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Division");
            }

            try
            {

                data.StoredProcedure = "SportsLeague_Process";
                data.AddParam("@Type", "sports-league-add");
                data.AddParam("@SportsLeagueName", this.SportsLeagueName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SportsLeagueID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SportsLeagueID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SportsLeagueID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Division");
            }

        }
        public static string Remove(int sportsLeagueID)
        {
            CMM.SportsLeague sportsLeague  = new CMM.SportsLeague(sportsLeagueID);
            return sportsLeague.Remove();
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
                fieldID = AdminField.GetFieldID(CMM.SportsLeague.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SportsLeagueID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static SportsLeague[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SportsLeague[] theList = null;
            int counter = 0;
            string localFunction = "SportsLeague.List()";

            try
            {

                data.StoredProcedure = "SportsLeague_Process";
                data.AddParam("@Type", "sports-league-list");
                dt = data.GetData(true, "SportsLeague.List");
                theList = new SportsLeague[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SportsLeague();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("SportsLeague.List", Functions.WebsiteRootLocation());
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

        public static DropDownData[] DropDownList(SportsLeague[] sportsLeagueList = null)
        {

            if (sportsLeagueList == null)
            {
                sportsLeagueList = SportsLeague.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[sportsLeagueList.Length];

            for (int counter = 0; counter < sportsLeagueList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = sportsLeagueList[counter].SportsLeagueID.ToString();
                dropDownList[counter].DropDownDescription = sportsLeagueList[counter].SportsLeagueName;
            }

            return dropDownList;

        }   
        
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.SportsLeague(this.SportsLeagueID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.SportsLeague(this.SportsLeagueID, this.SportsLeagueName, showHref, newPage);
            }
        }

        #endregion

    }
}
