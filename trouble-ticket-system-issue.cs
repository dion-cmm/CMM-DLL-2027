using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TroubleTicketSystemIssue
    {
        /*************************************************************************/
        public const int MasterTableID = 634;
        public const int CriticalMassMediaAppID = 0;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int TroubleTicketSystemIssueID = 0;
        public int TroubleTicketSystemTypeID = 0;
        public string TroubleTicketSystemIssueShortName = "";
        public string TroubleTicketSystemIssueName = "";
        public string TroubleTicketSystemIssueNotes = "";
        public int ShowOrder = 0;

        public bool IncludeScheduler = false;
        public bool IncludeProgramDirector = false;
        public bool IncludeBuilder = false;
        public bool IncludeSVPP = false;
        public bool IncludeEVPP = false;

        public string DateAdded = "";
        public string DateRemoved = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public TroubleTicketSystemIssue() { }
        public TroubleTicketSystemIssue(int troubleTicketSystemIssueID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemIssue(int)";

            try
            {
                data.StoredProcedure = "TroubleTicketSystemIssue_Process";
                data.AddParam("@Type", "trouble-ticket-system-issue-information");
                data.AddParam("@TroubleTicketSystemIssueID", troubleTicketSystemIssueID);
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
                log.AddNote("TroubleTicketSystemIssueID", troubleTicketSystemIssueID);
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
            string localFunction = "TroubleTicketSystemIssue.LoadRecord(" + function + ")";

            try
            {
                this.TroubleTicketSystemIssueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemIssueID", localFunction));
                this.TroubleTicketSystemTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemTypeID", localFunction));
                this.TroubleTicketSystemIssueShortName = DatabaseConnect.DataRowField(row, "TroubleTicketSystemIssueShortName", localFunction);
                this.TroubleTicketSystemIssueName = DatabaseConnect.DataRowField(row, "TroubleTicketSystemIssueName", localFunction);
                this.TroubleTicketSystemIssueNotes = DatabaseConnect.DataRowField(row, "TroubleTicketSystemIssueNotes", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);

                this.IncludeScheduler = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeScheduler", localFunction));
                this.IncludeProgramDirector = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeProgramDirector", localFunction));
                this.IncludeBuilder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeBuilder", localFunction));
                this.IncludeSVPP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeSVPP", localFunction));
                this.IncludeEVPP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeEVPP", localFunction));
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
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TroubleTicketSystemIssue.MasterTableID, fieldName, this.TroubleTicketSystemIssueID, fieldValue, trackChanges);
        }
        public static string Update(int troubleTicketSystemIssueID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TroubleTicketSystemIssue troubleTicketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystemIssueID);
            troubleTicketSystemIssue.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.TroubleTicketSystemIssueName))
            {
                return CMM.JSON.jsonWrite(false, "Enter A Name");
            }

            try
            {

                data.StoredProcedure = "TroubleTicketSystemIssue_Process";
                data.AddParam("@Type", "trouble-ticket-system-issue-add");
                data.AddParam("@TroubleTicketSystemTypeID", this.TroubleTicketSystemTypeID);
                data.AddParam("@TroubleTicketSystemIssueName", this.TroubleTicketSystemIssueName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TroubleTicketSystemIssueID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TroubleTicketSystemIssueID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemIssueID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record");
            }

        }
        public static string Remove(int troubleTicketSystemIssueID)
        {
            CMM.TroubleTicketSystemIssue troubleTicketSystemIssue = new CMM.TroubleTicketSystemIssue(troubleTicketSystemIssueID);
            return troubleTicketSystemIssue.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion
        /*************************************************************************/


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
                fieldID = AdminField.GetFieldID(CMM.TroubleTicketSystemIssue.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TroubleTicketSystemIssueID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        /*************************************************************************/
        public static TroubleTicketSystemIssue[] List(int troubleTicketSystemTypeID)
        {
            TroubleTicketSystemIssue[] list = new TroubleTicketSystemIssue[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemIssue.List()";

            int counter = 0;
            try
            {
                data.StoredProcedure = "TroubleTicketSystemIssue_Process";
                data.AddParam("@Type", "trouble-ticket-system-issue-list");
                data.AddParam("@TroubleTicketSystemTypeID", troubleTicketSystemTypeID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemIssue[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemIssue();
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
                data.Dispose();
            }


            return list;
        }
        public static TroubleTicketSystemIssue Find(CMM.TroubleTicketSystemIssue[] systemIssueList, int troubleTicketSystemIssueID)
        {
            for (int counter = 0; counter < systemIssueList.Length; counter++)
            {
                TroubleTicketSystemIssue systemIssue = systemIssueList[counter];
                if (systemIssue.TroubleTicketSystemIssueID == troubleTicketSystemIssueID)
                {
                    return systemIssue;
                }
            }

            CMM.TroubleTicketSystemIssue noSystemIssue = new TroubleTicketSystemIssue();
            return noSystemIssue;
        }
        public static DropDownData[] DropDownList(int troubleTicketSystemTypeID, TroubleTicketSystemIssue[] theList = null)
        {
            if (theList == null)
            {
                theList = List(troubleTicketSystemTypeID);

            }
            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].TroubleTicketSystemIssueID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].TroubleTicketSystemIssueName;

            }

            return dropDownList;

        }        /*************************************************************************/
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TroubleTicketSystemIssue(this.TroubleTicketSystemIssueID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.TroubleTicketSystemIssue(this.TroubleTicketSystemIssueID, this.TroubleTicketSystemIssueShortName, showHref, newPage);
            }
        }


    }
}
