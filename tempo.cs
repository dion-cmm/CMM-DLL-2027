using System;
using System.Data;

namespace CMM
{
    public class Tempo
    {

        #region
        private const int MasterTableID = 319;

        public int TempoID = 0;
         public string TempoValue = "";
         public string TempoName = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //non-db
         public string TempoFullName = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public Tempo(int tempoID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "Tempo(int)";

            try
            {

                data.StoredProcedure = "Tempo_Process";
                data.AddParam("@Type", "tempo-information");
                data.AddParam("@TempoID", tempoID);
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
                log.AddNote("tempoID", tempoID);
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
        public Tempo()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {           
            try
            {
                this.TempoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TempoID", function));
                this.TempoValue = DatabaseConnect.DataRowField(row, "TempoValue", function);
                this.TempoName = DatabaseConnect.DataRowField(row, "TempoName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);

                //build name
                this.TempoFullName = this.TempoValue + "-" + this.TempoName;
            }
            catch (Exception ex)
            {
                Log log = new Log("Tempo.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Tempo.MasterTableID, fieldName, this.TempoID, fieldValue, trackChanges);
        }
        public static string Update(int tempoID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Tempo tempo = new Tempo(tempoID);
            tempo.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public string Add()
        {           
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Tempo.Add()";

            try
            {

                data.StoredProcedure = "Tempo_Process";
                data.AddParam("@Type", "tempo-add");
                data.AddParam("@TempoValue", this.TempoValue);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TempoID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }            

            if (this.TempoID > 0)
            {
                this.Update("TempoName", this.TempoName);

            }
            return CMM.JSON.jsonWrite(true, this.TempoID.ToString());

        }

        public static DropDownData[] DropDownList(Tempo[] tempoList =  null, string headerRow = "")
        {

            if (tempoList == null)
            {
                tempoList = Tempo.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tempoList != null)
            {
                dropDownList = new CMM.DropDownData[tempoList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Tempo --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < tempoList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tempoList[counter].TempoID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tempoList[counter].TempoValue + "-" + tempoList[counter].TempoName;
                }
            }



            return dropDownList;
        }
        public static DropDownData[] DropDown(string headerRow = "")
        {
            Tempo[] tempoList = Tempo.List();
            return DropDownList(tempoList, headerRow);
        }
        public static string Remove(int tempoID)
        {
            Tempo tempo = new Tempo(tempoID);
            return tempo.Remove();
        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
                       

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Tempo(this.TempoID, caption);
            }
            else
            {
                return CMM.Links.Tempo(this.TempoID);
            }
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
                fieldID = AdminField.GetFieldID(CMM.Tempo.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TempoID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static Tempo[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Tempo[] tempoList = null;
            string localFunction = "Tempo.List";

            try
            {

                data.StoredProcedure = "Tempo_Process";
                data.AddParam("@Type", "tempo-list");
                dt = data.GetData(true, "Tempo.List");
                tempoList = new Tempo[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    tempoList[rowCounter] = new Tempo();
                    tempoList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
            

            return tempoList;
        }

        public static Tempo Find(Tempo[] tempoList, int tempID)
        {
            Tempo tempo = new Tempo();

            for (int counter = 0; counter < tempoList.Length; counter++)
            {
                Tempo checkTempo = tempoList[counter];
                if (checkTempo.TempoID == tempID)
                {
                    return checkTempo;
                }
            }

            return tempo;
        }

        #endregion
    }
}
