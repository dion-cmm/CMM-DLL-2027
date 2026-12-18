using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TroubleTicketSystemType
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 0;
        public const int MasterTableID = 575;
        /*************************************************************************/



        public int TroubleTicketSystemTypeID = 0;
        public string TroubleTicketSystemTypeName = "";
        public int ShowOrder = 0;
        public string DateAdded = "";
        public string DateRemoved = "";
        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;


        public TroubleTicketSystemType() { }
        public TroubleTicketSystemType(int troubleTicketSystemTypeID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemType(int)";

            try
            {
                data.StoredProcedure = "TroubleTicketSystemType_Process";
                data.AddParam("@Type", "trouble-ticket-system-type-information");
                data.AddParam("@TroubleTicketSystemTypeID", troubleTicketSystemTypeID);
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
                log.AddNote("TroubleTicketSystemTypeID", TroubleTicketSystemTypeID);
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
            string localFunction = "TroubleTicketSystemType.LoadRecord(" + function + ")";

            try
            {
                this.TroubleTicketSystemTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemTypeID", localFunction));
                this.TroubleTicketSystemTypeName = DatabaseConnect.DataRowField(row, "TroubleTicketSystemTypeName", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TroubleTicketSystemType.MasterTableID, fieldName, this.TroubleTicketSystemTypeID, fieldValue, trackChanges);
        }
        public static string Update(int troubleTicketSystemTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TroubleTicketSystemType troubleTicketSystemType = new TroubleTicketSystemType(troubleTicketSystemTypeID);
            troubleTicketSystemType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.TroubleTicketSystemTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Enter A Name");
            }

            try
            {

                data.StoredProcedure = "TroubleTicketSystemType_Process";
                data.AddParam("@Type", "trouble-ticket-system-type-add");
                data.AddParam("@TroubleTicketSystemTypeName", this.TroubleTicketSystemTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TroubleTicketSystemTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TroubleTicketSystemTypeID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemTypeID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Division");
            }

        }
        public static string Remove(int troubleTicketSystemTypeID)
        {
            CMM.TroubleTicketSystemType troubleTicketSystemType = new CMM.TroubleTicketSystemType(troubleTicketSystemTypeID);
            return troubleTicketSystemType.Remove();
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
                fieldID = AdminField.GetFieldID(CMM.TroubleTicketSystemType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TroubleTicketSystemTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        public static TroubleTicketSystemType[] List()
        {
            TroubleTicketSystemType[] list = new TroubleTicketSystemType[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemType.List()";

            int counter = 0;
            try
            {
                data.StoredProcedure = "TroubleTicketSystemType_Process";
                data.AddParam("@Type", "trouble-ticket-system-type-list");
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemType();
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
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TroubleTicketSystemType(this.TroubleTicketSystemTypeID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.TroubleTicketSystemType(this.TroubleTicketSystemTypeID, this.TroubleTicketSystemTypeName, showHref, newPage);
            }
        }

        public static DropDownData[] DropDownList(TroubleTicketSystemType[] theList = null)
        {
            if (theList == null)
            {
                theList = List();

            }
            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].TroubleTicketSystemTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].TroubleTicketSystemTypeName;

            }

            return dropDownList;

        }


    }
}
