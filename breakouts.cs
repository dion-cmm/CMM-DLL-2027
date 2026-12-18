using System;
using System.Data;
namespace CMM
{
    public class Breakout
    {
        /*************************************************************************/
        public const int MasterTableID = 32;
        /*************************************************************************/

        //dion_Delete public string MusicLabBreakoutName = "";
        //dion_delete public bool NewBreakout = false;

        public int BreakoutID = 0;
        public string BreakoutName = "";
        public string AnalystBreakoutName = "";
        public bool RequiredForOMT = false;

        public bool FitBreakout =  false; //4.14.25
        public int FitMasterBreakoutID = 0; //4.14.25
        public int FitScaleTypeID = 0;  //4.14.25
        public bool FitUseInReports = false; //4.14.25
        public CMM.BreakoutScale[] BreakoutScaleList = null;

        public int TagNameID = 0;
     
        //This are used for stats
        public int TimesUsed = 0;
        public int StationsUsed = 0;
        //dion_delete 8.8.25 public string LastUsed = "";
        public int MergeToBreakoutID = 0;
        public string DateAdded = "";
        public string AddedBy = "";

        //npg
        public string BreakoutTagName = "";
        public bool ValidRecord = false;
        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        public Breakout() { }
        public Breakout(int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakokut-information");
                data.AddParam("@BreakoutID", breakoutID);
                dt = data.GetData(true, "Breakout(int)");
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Breakout(int)", Functions.WebsiteRootLocation());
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
            string localFunction = "Breakout.LoadRecord()";
            try
            {
                this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", localFunction));
                this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", localFunction);
                this.AnalystBreakoutName = DatabaseConnect.DataRowField(row, "AnalystBreakoutName", localFunction);
                this.TagNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TagNameID", localFunction));
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed", localFunction));
                this.StationsUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationsUsed", localFunction));
                this.MergeToBreakoutID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MergeToBreakoutID", localFunction));
                this.FitBreakout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FitBreakout", localFunction));
                this.FitUseInReports = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FitUseInReports", localFunction));
                this.FitMasterBreakoutID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FitMasterBreakoutID", localFunction));
                this.FitScaleTypeID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FitScaleTypeID", localFunction));
                this.RequiredForOMT = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RequiredForOMT", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);

                //*delete
                //  this.MasterBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterBreakoutID", localFunction));


            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public string Add()
        {

            int findBreakoutID = 0;
            findBreakoutID = Breakout.FindBreakout(this.BreakoutName);
                    
            //check if that field name already exists
            if (findBreakoutID > 0)
            {
                return CMM.JSON.jsonWrite(false, "That breakout name already exists");
            }

            DatabaseConnect data = new DatabaseConnect();

            try
            {                

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-add");
                data.AddParam("@BreakoutName", this.BreakoutName);
                this.BreakoutID = data.NewID();
            }
            catch (Exception ex)
            {
                Log log = new Log("Breakout.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.BreakoutID.ToString());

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
                fieldID = AdminField.GetFieldID(CMM.Breakout.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.BreakoutID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Breakout(this.BreakoutID, caption);
            }
            else
            {
                return CMM.Links.Breakout(this.BreakoutID, this.BreakoutName);
            }
        }

        public void LoadBreakoutScales()
        {
            if (this.BreakoutScaleList == null)
            {
                this.BreakoutScaleList = CMM.BreakoutScale.ListByBreakout(this.BreakoutID);
            }
        }
        public static void UpdateStats()
        {
            //DJR 5.26.18
            //Update Stats (Times Used, Last Used)
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-update-stats");
                data.Execute();                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static Breakout[] Search(string breakoutName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-search-list");
                data.AddParam("@BreakoutName", breakoutName);
                dt = data.GetData(true, "Breakout.Search");
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
         //   breakoutList = Array.FindAll(breakoutList, x => x.MainBreakout==true);

            return breakoutList;
        }
        public static Breakout[] DELETE_SearchNonSetupBreakouts(string breakoutName)
        {
            Breakout[] breakoutList = Search(breakoutName);
            breakoutList = Array.FindAll(breakoutList, x => x.TimesUsed > 0);
            breakoutList = Array.FindAll(breakoutList, x => x.MergeToBreakoutID == 0);

            return breakoutList;

        }
        public static Project[] TestList(int breakoutID)
        {
            //DJR 5.26.18
            //Get list of all the tests (last 100) that this breakout was used
            string localFunction = "Breakout.TestList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = new Project[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-test-list");
                data.AddParam("@BreakoutID", breakoutID);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row);
                    counter++;
                }
            }
            finally
            {
                data.Dispose();
            }
            return projectList;
        }
        public static Breakout[] NewBreakoutList()
        {
            //DJR 5.26.18
            //This will get a list of breakouts that are new
            string localFunction = "Breakout.NewBreakoutList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-new-record-list");
                dt = data.GetData(true, localFunction);
                breakoutList = new Breakout[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }

        public static int FindBreakout(string breakoutName)
        {
            int breakoutID = 0;
            //this will see if we already have that breakout
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-search");
                data.AddParam("@BreakoutName", breakoutName);
                breakoutID = Functions.cmm_cint(data.GetField("BreakoutID", true, "FindBreakout"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Breakout.FindBreakout", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {

                data.Dispose();
            }
            return breakoutID;
        }

        public static int FindAnalystBreakout(string breakoutName)
        {
            int breakoutID = 0;
            //this will see if we already have that breakout
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Breakout.FindAnalystBreakout";

            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-analyst-search");
                data.AddParam("@BreakoutName", breakoutName);
                breakoutID = Functions.cmm_cint(data.GetField("BreakoutID", true, localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log("Breakout.FindBreakout", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {

                data.Dispose();
            }
            return breakoutID;
        }


        public static void SendNewBreakoutEmail()
        {

            Breakout[] newBreakoutList = Breakout.NewBreakoutList();
            string writeBreakoutList = "";

            if (newBreakoutList.Length > 0)
            {
                for (int counter = 0; counter < newBreakoutList.Length; counter++)
                {
                    Breakout breakout = newBreakoutList[counter];

                    writeBreakoutList += "<br>";
                    writeBreakoutList += breakout.BreakoutName;
                }

                CMM.Email email = new Email(CMM.Email.INTRANET, 170);
                email.EmailRequestID = 162;
                email.Message = Functions.cmm_replace(email.Message, "[BREAKOUT LIST]", writeBreakoutList);
                email.Send();
            }


            //update
            Breakout.UpdateStats();

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.Breakout.MasterTableID, fieldName, this.BreakoutID, fieldValue);
            
        }
        public static string Update(int breakoutID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Breakout breakout = new Breakout(breakoutID);
            breakout.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Remove()
        {
            int userID = Functions.IntranetUserID();
            Personnel personnel = new Personnel(userID);
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", personnel.Name);

        }

        public static Breakout[] ListByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "Breakout.BreakoutList");
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }
        public static Breakout[] ListOMTRequireed()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-list-required-for-omt");
                dt = data.GetData(true, "Breakout.BreakoutList");
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }
        public static Breakout[] FitBreakoutsByBreakout(int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            string localFunction = "CMM.Breakout.FitBreakoutsByBreakout()";
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakokut-list-fit-breakouts-by-breakoutID");
                data.AddParam("@breakoutID", breakoutID);
                dt = data.GetData(true, localFunction);
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }
        public static Breakout[] BreakoutsWithFit()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] breakoutList = new Breakout[0];
            int counter = 0;
            string localFunction = "CMM.Breakout.BreakoutsWithFit()";
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakokut-list-with-fits");
                dt = data.GetData(true, localFunction);
                breakoutList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new Breakout();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }

        public static DropDownData[] SearchDropDown(string searchText)
        {
            Breakout[] breakoutList = Breakout.Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[breakoutList.Length];

            for (int counter = 0; counter < breakoutList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = breakoutList[counter].BreakoutID.ToString();
                dropDownList[counter].DropDownDescription = breakoutList[counter].BreakoutName;

            }

            return dropDownList;

        }
        public static DropDownData[] DropDownList(Breakout[] breakoutList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[breakoutList.Length + 1];
            int recordCounter = 0;

            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "--- None ---";
            recordCounter++;

            for (int counter = 0; counter < breakoutList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = breakoutList[counter].BreakoutID.ToString();
                dropDownList[recordCounter].DropDownDescription = breakoutList[counter].BreakoutName;
                recordCounter++;
            }

            return dropDownList;

        }

        
        public static void MergeBreakout(int oldBreakoutID, int newBreakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-merge");
                data.AddParam("@OldBreakoutID", oldBreakoutID);
                data.AddParam("@NewBreakoutID", newBreakoutID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
     

        public static string MergeBreakoutProcess()
        {
            int mergeOption = CMM.Functions.cmm_cint(CMM.Functions.FormData("MergeOption"));
            int breakoutID = CMM.Functions.cmm_cint(CMM.Functions.FormData("BreakoutID"));
            int newBreakoutID = CMM.Functions.cmm_cint(CMM.Functions.FormData("mergeBreakoutID"));
            Breakout breakout = new Breakout(breakoutID);

            switch (mergeOption)
            {
                case 1: //make master
                    breakout.Update("MainBreakout", 1);
                    breakout.Update("NewBreakout", 0);
                    breakout.Update("MergeToBreakoutID", 0);

                    break;
                case 2:
                    MergeBreakout(breakoutID, newBreakoutID);
                    break;


            }
            return "";
        }

    }   

    public class BreakoutScale
    {
        public const int UNF = 1;
        public const int NEG = 2;
        public const int DDL = 3;
        public const int NOP = 4;
        public const int LIK = 5;
        public const int FAV = 6;
        public const int POP = 7;
        public const int PTL = 8;
        public const int POP2 = 9;

        public int BreakoutScaleID = 0;
        public int BreakoutID = 0;
        public int BreakoutScaleNameID = 0;
         public string ScaleName = "";
        public string BreakoutName = "";
        public bool ShowScale = true;


        public BreakoutScale() { }
        public BreakoutScale(int breakoutScaleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakokut-scale-information");
                data.AddParam("@BreakoutScaleID", breakoutScaleID);
                dt = data.GetData(true, "BreakoutScale(int)");
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Breakout(int)", Functions.WebsiteRootLocation());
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
            string localFunction = "BreakoutScale.LoadRecord()";
            try
            {
                this.BreakoutScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleID", localFunction));
                this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", localFunction));
                this.BreakoutScaleNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleNameID", localFunction));
                this.ScaleName = DatabaseConnect.DataRowField(row, "ScaleName", localFunction);
                this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static BreakoutScale[] ListByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScale[] breakoutList = new BreakoutScale[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-scale-list-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "Breakout.BreakoutList");
                breakoutList = new BreakoutScale[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutList[counter] = new BreakoutScale();
                    breakoutList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutList;
        }
        public  string WriteFullName()

        {
            return  this.BreakoutName + " " + this.ScaleName;
           
        }
        public string WriteFullNameWithLineBreaks()

        {
            return this.BreakoutName + "\n" + this.ScaleName;

        }
        public static BreakoutScale[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScale[] breakoutScaleList = new BreakoutScale[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-scale-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "BreakoutScale.Search");
                breakoutScaleList = new BreakoutScale[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleList[counter] = new BreakoutScale();
                    breakoutScaleList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return breakoutScaleList;
        }
        public static BreakoutScale[] ListByBreakout(int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScale[] breakoutScaleList = new BreakoutScale[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-scale-list-by-breakout");
                data.AddParam("@BreakoutID", breakoutID);
                dt = data.GetData(true, "Breakout.BreakoutList");
                breakoutScaleList = new BreakoutScale[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleList[counter] = new BreakoutScale();
                    breakoutScaleList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutScaleList;
        }
        public static DropDownData[] DropDownList(BreakoutScale[] breakoutScaleList )
        {
          
            DropDownData[] dropDownList = new DropDownData[breakoutScaleList.Length];
            
            for (int counter = 0; counter < breakoutScaleList.Length; counter++)
            {
                BreakoutScale breakoutScale = breakoutScaleList[counter];
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = breakoutScale.BreakoutScaleID.ToString();
                dropDownList[counter].DropDownDescription = breakoutScale.ScaleName;
            }

            return dropDownList;

        }


        //for counters
        public int NumOMTProjects = 0;
        public int NumCalloutProjects = 0;

        public bool FilterRecord = true;

    }

    public class BreakoutScaleDefault
    {

        /*************************************************************************/
        private const int MasterTableID = 341;
        /*************************************************************************/

        /*************************************************************************/
        public int BreakoutScaleDefaultID = 0;
        public int BreakoutScaleID = 0;
        public int FormatID = 0;
        public int PersonnelID = 0;
        public int StationID = 0;
        /*************************************************************************/

        /*************************************************************************/
        public BreakoutScaleDefault() { }
        public BreakoutScaleDefault(int breakoutScaleDefaultID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "BreakoutScaleDefault()";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakokut-scale-default-information");
                data.AddParam("@BreakoutScaleDefaultID", breakoutScaleDefaultID);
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
            string localFunction = "BreakoutScaleDefault.LoadRecord(" + function + ")";
            try
            {
                this.BreakoutScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleID", localFunction));
                this.BreakoutScaleDefaultID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleDefaultID", localFunction));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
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
        public static void Remove(int breakoutScaleDefaultID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-remove");
                data.AddParam("@BreakoutScaleDefaultID", breakoutScaleDefaultID);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        public void Remove()
        {
            Remove(this.BreakoutScaleDefaultID);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-add");
                data.AddParam("@BreakoutScaleID", this.BreakoutScaleID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static BreakoutScaleDefault[] ListByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleDefault[] breakoutScaleDefaultList = new BreakoutScaleDefault[0];
            int counter = 0;
            string localFunction = "BreakoutScaleDefault.ListByStation";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                breakoutScaleDefaultList = new BreakoutScaleDefault[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleDefaultList[counter] = new BreakoutScaleDefault();
                    breakoutScaleDefaultList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }


            return breakoutScaleDefaultList;
        }

        public static BreakoutScaleDefault[] List(int formatID, int stationID, int personnelID)
        {
            BreakoutScaleDefault[] breakoutScaleList = null;

            if ((formatID > 0) && (personnelID == 0))
            {
                breakoutScaleList = ListByFormat(formatID);
                return breakoutScaleList;
            }

            if ((formatID > 0) && (personnelID > 0))
            {
                breakoutScaleList = ListByPersonnelFormat(formatID, personnelID);
                return breakoutScaleList;
            }

            if ((stationID > 0) && (personnelID == 0))
            {
                breakoutScaleList = ListByStation(stationID);
                return breakoutScaleList;
            }

            if ((stationID > 0) && (personnelID > 0))
            {
                breakoutScaleList = ListByPersonnelStation(stationID, personnelID);
                return breakoutScaleList;
            }

            breakoutScaleList = ListByPersonnel(personnelID);
            return breakoutScaleList;


        }
        public static BreakoutScaleDefault[] ListByFormat(int formatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleDefault[] breakoutScaleDefaultList = new BreakoutScaleDefault[0];
            int counter = 0;
            string localFunction = "BreakoutScaleDefault.ListByFormat";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-format");
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, localFunction);
                breakoutScaleDefaultList = new BreakoutScaleDefault[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleDefaultList[counter] = new BreakoutScaleDefault();
                    breakoutScaleDefaultList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }


            return breakoutScaleDefaultList;
        }
        public static BreakoutScaleDefault[] ListByPersonnelFormat(int formatID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleDefault[] breakoutScaleDefaultList = new BreakoutScaleDefault[0];
            int counter = 0;
            string localFunction = "BreakoutScaleDefault.ListByPersonnelFormat";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-format-by-personnel");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                breakoutScaleDefaultList = new BreakoutScaleDefault[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleDefaultList[counter] = new BreakoutScaleDefault();
                    breakoutScaleDefaultList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }


            return breakoutScaleDefaultList;
        }
        public static BreakoutScaleDefault[] ListByPersonnelStation(int stationID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleDefault[] breakoutScaleDefaultList = new BreakoutScaleDefault[0];
            int counter = 0;
            string localFunction = "BreakoutScaleDefault.ListByPersonnelStation";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-station-by-personnel");
                data.AddParam("@StationID", stationID);
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                breakoutScaleDefaultList = new BreakoutScaleDefault[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleDefaultList[counter] = new BreakoutScaleDefault();
                    breakoutScaleDefaultList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }


            return breakoutScaleDefaultList;
        }
        public static BreakoutScaleDefault[] ListByPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleDefault[] breakoutScaleDefaultList = new BreakoutScaleDefault[0];
            int counter = 0;
            string localFunction = "BreakoutScaleDefault.ListByPersonnel";

            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                breakoutScaleDefaultList = new BreakoutScaleDefault[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleDefaultList[counter] = new BreakoutScaleDefault();
                    breakoutScaleDefaultList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }


            return breakoutScaleDefaultList;
        }

        /*************************************************************************/

        /*************************************************************************/
        public static void RemoveAllByPersonnelFormat(int stationID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-station");
                data.AddParam("@StationID", stationID);
                data.AddParam("@PersonnelID", personnelID);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }            
        }
        public static void RemoveAllByPersonnelStation(int stationID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-station");
                data.AddParam("@StationID", stationID);
                data.AddParam("@PersonnelID", personnelID);
                data.Execute();
           }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }            
        }
        public static void RemoveAllByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-remove-by-station");
                data.AddParam("@StationID", stationID);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        public static void RemoveAllByFormat(int formatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "BreakoutScaleDefault_Process";
                data.AddParam("@Type", "breakout-scale-default-list-by-station");
                data.AddParam("@FormatID", formatID);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
        /*************************************************************************/
    }

    public class BreakoutScaleName
    {      
        public int BreakoutScaleNameID = 0;        
         public string ScaleName = "";
        public bool QuintileDescendingOrder = false;

        public BreakoutScaleName() { }

        public BreakoutScaleName(int breakoutScaleNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakokut-scale-name-information");
                data.AddParam("@breakoutScaleNameID", breakoutScaleNameID);
                dt = data.GetData(true, "Breakout(int)");
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("BreakoutScaleName(int)", Functions.WebsiteRootLocation());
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
            string localFunction = "BreakoutScale.LoadRecord()";
            try
            {
                this.BreakoutScaleNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleNameID", localFunction));
                this.ScaleName = DatabaseConnect.DataRowField(row, "ScaleName", localFunction);
                this.QuintileDescendingOrder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QuintileDescendingOrder", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static BreakoutScaleName[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BreakoutScaleName[] breakoutScaleList = new BreakoutScaleName[0];
            string localFunction = "BreakoutScaleName.List()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "Breakout_Process";
                data.AddParam("@Type", "breakout-scale-name-list");
                dt = data.GetData(true, localFunction);
                breakoutScaleList = new BreakoutScaleName[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleList[counter] = new BreakoutScaleName();
                    breakoutScaleList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
            return breakoutScaleList;
        }

        public static BreakoutScaleName Find(BreakoutScaleName[] breakoutScaleNameList, int breakoutScaleNameID)
        {
            BreakoutScaleName findBreakoutScaleName = new BreakoutScaleName();

            for (int counter = 0; counter < breakoutScaleNameList.Length; counter++)
            {
                BreakoutScaleName breakoutScaleName = breakoutScaleNameList[counter];
                if(breakoutScaleName.BreakoutScaleNameID == breakoutScaleNameID)
                {
                    return breakoutScaleName;
                }
            }

            return findBreakoutScaleName;
        }
        public static DropDownData[] DropDownList(BreakoutScaleName[] breakoutScaleNameList = null)
        {
            if (breakoutScaleNameList == null)
            {
                breakoutScaleNameList = List();
            }

            DropDownData[] dropDownList = new DropDownData[breakoutScaleNameList.Length];

            for (int counter = 0; counter < breakoutScaleNameList.Length; counter++)
            {
                BreakoutScaleName breakoutScaleName = breakoutScaleNameList[counter];
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = breakoutScaleName.BreakoutScaleNameID.ToString();
                dropDownList[counter].DropDownDescription = breakoutScaleName.ScaleName;
            }

            return dropDownList;

        }
        public static string GetBreakoutScaleName(int breakoutScaleNameID)
        {
            BreakoutScaleName[] breakoutScaleNameList = List();
            for (int counter = 0; counter < breakoutScaleNameList.Length; counter++)
            {
                BreakoutScaleName breakoutScaleName = breakoutScaleNameList[counter];
                if (breakoutScaleNameID == breakoutScaleName.BreakoutScaleNameID)
                {
                    return breakoutScaleName.ScaleName;
                }
            }
            return "N/A";
        }

    }
}
