using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class TalentShowDesignation
    {
        /*************************************************************************/
        public const int MasterTableID = 537;
        /*************************************************************************/

        /*************************************************************************/
        public int TalentShowDesignationID = 0;
        public string TalentShowDesignationName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public TalentShowDesignation()
        {
        }
        public TalentShowDesignation(int talentShowDesignationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentShowDesignation(int)";
            try
            {

                data.StoredProcedure = "TalentShowDesignation_Process";
                data.AddParam("@Type", "talent-show-designation-information");
                data.AddParam("@TalentShowDesignationID", talentShowDesignationID);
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
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TalentShowDesignation.LoadRecord(" + function + ")";
            try
            {
                
                this.TalentShowDesignationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentShowDesignationID", localFunction));
                this.TalentShowDesignationName = DatabaseConnect.DataRowField(row, "TalentShowDesignationName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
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
            CMM.Data.UpdateField(TalentShowDesignation.MasterTableID, fieldName, this.TalentShowDesignationID, fieldValue);
        }
        public static void Update(int talentShowDesignationID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TalentShowDesignation talentShowDesignation = new TalentShowDesignation(talentShowDesignationID);
            talentShowDesignation.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TalentShowDesignation_Process";
                data.AddParam("@Type", "talent-show-designation-add");
                data.AddParam("@TalentShowDesignationName", this.TalentShowDesignationName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TalentShowDesignationID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TalentShowDesignationID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TalentShowDesignationID.ToString());
        }
        public static string Remove(int talentShowDesignationID)
        {
            TalentShowDesignation talentShowDesignation = new TalentShowDesignation(talentShowDesignationID);
            return talentShowDesignation.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static CMM.TalentShowDesignation Find(TalentShowDesignation[] talentShowDesignationList, int talentShowDesignationID)
        {
            CMM.TalentShowDesignation talentShowDesignation = new TalentShowDesignation();
            talentShowDesignation.TalentShowDesignationName = "N/A";

            for (int counter = 0; counter < talentShowDesignationList.Length; counter++)
            {
                CMM.TalentShowDesignation checkTalentShowDesignation = talentShowDesignationList[counter];
                if (checkTalentShowDesignation.TalentShowDesignationID == talentShowDesignationID)
                {
                    return checkTalentShowDesignation;
                }
            }
            return talentShowDesignation;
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
                fieldID = AdminField.GetFieldID(CMM.TalentShowDesignation.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TalentShowDesignationID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TalentShowDesignation[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShowDesignation[] list = null;
            int counter = 0;
            string localFunction = "TalentShowDesignation.List()";

            try
            {

                data.StoredProcedure = "TalentShowDesignation_Process";
                data.AddParam("@Type", "talent-show-designation-list");
                dt = data.GetData(true, localFunction);
                list = new TalentShowDesignation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShowDesignation();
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

        public static DropDownData[] DropDownList(TalentShowDesignation[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TalentShowDesignation.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                TalentShowDesignation talentShowDesignation = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = talentShowDesignation.TalentShowDesignationID.ToString();
                dropDownList[recordCounter].DropDownDescription = talentShowDesignation.TalentShowDesignationName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }

}
