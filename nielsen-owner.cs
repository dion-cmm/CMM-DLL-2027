using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class NielsenOwner
    {
        public const int MasterTableID = 572;


        public int NielsenOwnerID = 0;
        public string NielsenOwnerName = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        public NielsenOwner() { }
        public NielsenOwner(int nielsenOwnerID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenOwner(int)";

            try
            {
                data.StoredProcedure = "NielsenOwner_Process";
                data.AddParam("@Type", "nielsen-owner-information-by-id");
                data.AddParam("@NielsenOwnerID", nielsenOwnerID);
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
                log.AddNote("NielsenOwnerID", nielsenOwnerID);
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
        public NielsenOwner(string ownerName)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenOwner()";

            try
            {

                data.StoredProcedure = "NielsenOwner_Process";
                data.AddParam("@Type", "nielsen-owner-information-by-name");
                data.AddParam("@NielsenOwnerName", ownerName);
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
                log.AddNote("NielsenOwnerName", ownerName);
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
            string localFunction = "NielsenOwner.LoadRecord(" + function + ")";

            try
            {
                this.NielsenOwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenOwnerID", localFunction));
                this.NielsenOwnerName = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "NielsenOwnerName", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public static NielsenOwner Find(NielsenOwner[] ownerList, int nielsenOwnerID)
        {
            for (int counter = 0; counter < ownerList.Length; counter++)
            {
                CMM.NielsenOwner nielsenOwner = ownerList[counter];
                if (nielsenOwner.NielsenOwnerID == nielsenOwnerID)
                {
                    return nielsenOwner;
                }
            }

            NielsenOwner noNielsenOwner = new NielsenOwner();
            noNielsenOwner.NielsenOwnerName = "N/A";

            return noNielsenOwner;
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
                fieldID = AdminField.GetFieldID(CMM.NielsenOwner.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.NielsenOwnerID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static NielsenOwner[] List()
        {
            NielsenOwner[] list = new NielsenOwner[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenOwner.List()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "NielsenOwner_Process";
                data.AddParam("@Type", "nielsen-owner-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenOwner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenOwner();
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
        public static int Add(string owner)
        {
            owner = Functions.cmm_cstr(owner);

            if (owner == "iHeartMedia Inc")
            {
                owner = "iHeartMedia";
            }

            owner = Functions.cmm_cstr(owner);
            if (string.IsNullOrEmpty(owner))
            {
                owner = "N/A";
            }

            //check to see if it already exists
            NielsenOwner checkNielsenOwner = new NielsenOwner(owner);

            if (checkNielsenOwner.NielsenOwnerID > 0)
            {
                return checkNielsenOwner.NielsenOwnerID;
            }

            DatabaseConnect data = new DatabaseConnect();


            data.StoredProcedure = "NielsenOwner_Process";
            data.AddParam("@Type", "nielsen-owner-add");
            data.AddParam("@NielsenOwnerName", owner);
            int nielsenOwnerID = Functions.cmm_cint(data.NewID(true));

            checkNielsenOwner = new NielsenOwner(owner);
            return checkNielsenOwner.NielsenOwnerID;


        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.NielsenOwner.MasterTableID, fieldName, this.NielsenOwnerID, fieldValue);
        }
        public static string FormUpdate()
        {
            int nielsenOwnerID = Functions.cmm_cint(Functions.FormData("NielsenOwnerID"));
            NielsenOwner nielsenOwner = new NielsenOwner(nielsenOwnerID);
            int ownerID = Functions.cmm_cint(Functions.FormData("NielsenOwnerID"));

            nielsenOwner.Update("NielsenOwnerID", ownerID);

            return JSON.jsonWrite(true, "Update Successfull");
        }
    }

}
