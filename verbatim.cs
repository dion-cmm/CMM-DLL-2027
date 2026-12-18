using System;
using System.Data;
namespace CMM
{
    public class Verbatim
    {
    }

    public class VerbatimExclude
    {

        #region
        private int MasterTableID = 235;
        

        public int VerbatimExcludeID = 0;
        public int ProjectID = 0;
        public string Word = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //for processing
        public bool MakeGlobal = false;

        public VerbatimExclude() { }
        public VerbatimExclude(int VerbatimExcludeID)
        {
            string localFunction = "VerbatimExclude()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "Verbatim_Process";
                data.AddParam("@Type", "survey-verbatim-exclude-information");
                data.AddParam("@VerbatimExcludeID", VerbatimExcludeID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public VerbatimExclude(string excludeWord)
        {
            string localFunction = "VerbatimExclude()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "Verbatim_Process";
                data.AddParam("@Type", "survey-verbatim-exclude-information-by-word");
                data.AddParam("@Word", excludeWord);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.VerbatimExcludeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VerbatimExcludeID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.Word = DatabaseConnect.DataRowField(row, "Word");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("VerbatimExclude.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static VerbatimExclude[] List(int surveyID)
        {
            string localFunction = "VerbatimExclude.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            VerbatimExclude[] theList = new VerbatimExclude[0];

            try
            {
               
                data.StoredProcedure = "Verbatim_Process";
                data.AddParam("@Type", "survey-verbatim-exclude-list");
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new VerbatimExclude[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new VerbatimExclude();
                    theList[counter].LoadRecord(row);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.VerbatimExcludeID, fieldValue, trackChanges);
        }
        public static string Update(int VerbatimExcludeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            VerbatimExclude word = new VerbatimExclude(VerbatimExcludeID);
            word.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "VerbatimExclude.Add()";


            if (string.IsNullOrEmpty(this.Word))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Word");
            }

            if (this.MakeGlobal)
            {
                this.ProjectID = 0;
            }
            this.Word = Functions.LowerCase(this.Word);
            VerbatimExclude checkWord = new VerbatimExclude(this.Word);
            if (checkWord.VerbatimExcludeID > 0)
            {
                if (this.ProjectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Word is already in the Global System");
                }

                else
                {
                    return CMM.JSON.jsonWrite(false, "Word already added for this survey");
                }

            }
            DatabaseConnect data = new DatabaseConnect();


            try
            {
               
                data.StoredProcedure = "Verbatim_Process";
                data.AddParam("@Type", "survey-verbatim-exclude-add");
                data.AddParam("@ProjectID", this.ProjectID);
                this.VerbatimExcludeID = data.NewID(true);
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

            if (this.VerbatimExcludeID > 0)
            {
                this.Update("Word", this.Word);
                return CMM.JSON.jsonWrite(true, this.VerbatimExcludeID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the word");

            }


        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }

        #endregion
    }
}
