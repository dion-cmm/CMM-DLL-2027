using System;
using System.Data;

namespace CMM
{
    public class Screen
    {
        public class ScreenByFormat
        {

            private int MasterTableID = 117;
            
            
            public int ScreenByFormatID = 0;           
            public int FormatID = 0;
            public int ProjectTypeID = 0;
             public string ScreenDemo = "";
             public string ScreenRace = "";
             public string ScreenGeography = "";
             public string ScreenListening = "";
            public int MarketID = 0;
            public string AddedBy = "";
             public string DateAdded = "";
             public string DateRemoved = "";
             public string RemovedBy = "";


            #region
            public ScreenByFormat()
            {

            }
            public ScreenByFormat(int screenByFormatID)
            {
                string internalFunctionName = "ScreenByFormat()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenByFormat_Process";
                    data.AddParam("@Type", "screenbyformat-information");
                    data.AddParam("@ScreenByFormatID", screenByFormatID);
                    dt = data.GetData(true, internalFunctionName);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, internalFunctionName);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(internalFunctionName, Functions.WebsiteRootLocation());
                    log.AddNote("screenByFormatID", screenByFormatID);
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
            public ScreenByFormat(int formatID, int projectTypeID, int marketID)
            {
                string internalFunctionName = "ScreenByFormat()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenByFormat_Process";
                    data.AddParam("@Type", "screenbyformat-information-by-format-projecttype");
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.AddParam("@MarketID", marketID);
                    dt = data.GetData(true, internalFunctionName);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, internalFunctionName);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(internalFunctionName, Functions.WebsiteRootLocation());
                    log.AddNote("formatID", formatID);
                    log.AddNote("projectTypeID", projectTypeID);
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
                string internalFunctionName = "ScreenByFormat.LoadRecord()";
                try
                {
                    this.ScreenByFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenByFormatID", function));
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                    this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                    this.ScreenGeography = DatabaseConnect.DataRowField(row, "ScreenGeography", function);
                    this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                    this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(internalFunctionName, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ScreenByFormatID, fieldValue, trackChanges);
            }
            public static string Update(int screenByFormatID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ScreenByFormat screenByFormat = new ScreenByFormat(screenByFormatID);
                screenByFormat.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            #endregion

            public static ScreenByFormat GetScreenByFormat(int formatID, int projectTypeID, int marketID)
            {
                ScreenByFormat screenByFormat = new ScreenByFormat(formatID, projectTypeID, marketID);
                if (screenByFormat.ScreenByFormatID == 0)
                {
                    //see if you can get a default
                    screenByFormat = new ScreenByFormat(0, projectTypeID, marketID);
                }

                return screenByFormat;
            }
            public static ScreenByFormat[] ListByFormat(int formatID)
            {
                string localFunction = "ScreenByFormat.ListByFormat";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                ScreenByFormat[] list = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenByFormat_Process";
                    data.AddParam("@Type", "screenbyformat-list-by-format");
                    data.AddParam("@FormatID", formatID);
                    dt = data.GetData(true, localFunction);

                    list = new ScreenByFormat[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new ScreenByFormat();

                        list[rowCounter].LoadRecord(row, localFunction);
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

                return list;
            }
            public static ScreenByFormat[] ListByProjecType(int projectTypeID)
            {
                string localFunction = "ScreenByFormat.ListByFormat";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                ScreenByFormat[] list = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenByFormat_Process";
                    data.AddParam("@Type", "screenbyformat-list-by-projecttype");
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    dt = data.GetData(true, localFunction);

                    list = new ScreenByFormat[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new ScreenByFormat();

                        list[rowCounter].LoadRecord(row, localFunction);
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

                return list;
            }

            public static string Remove(int screenByFormatID)
            {
               
                ScreenByFormat screenByFormat = new ScreenByFormat(screenByFormatID);
                return screenByFormat.Remove();               
            }
             public string Remove()
            {
                if (string.IsNullOrEmpty(this.DateRemoved))
                {
                    this.Update("DateRemoved", "getdate()");
                    this.Update("RemovedBy", Functions.CurrentUser());                  
                }

                return CMM.JSON.jsonWrite(true, "Record has been removed");
            }

            public static string Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                int screenByFormatID = 0;
                int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                int projectTypeID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectTypeID"));
                string screenDemo = CMM.Functions.FormData("ScreenDemo");
                string screenListening = CMM.Functions.FormData("ScreenListening");
                string screenGeography = CMM.Functions.FormData("ScreenGeography");
                string screenRace = CMM.Functions.FormData("ScreenRace");


                try
                {
                    
                    data.StoredProcedure = "ScreenByFormat_Process";
                    data.AddParam("@Type", "screenbyformat-add");
                    data.AddParam("@UserName", Functions.CurrentUser());
                    screenByFormatID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (screenByFormatID > 0)
                {
                    ScreenByFormat screenByFormat = new ScreenByFormat(screenByFormatID);
                    screenByFormat.Update("MarketID", marketID);
                    screenByFormat.Update("FormatID", formatID);
                    screenByFormat.Update("ProjectTypeID", projectTypeID);
                    screenByFormat.Update("ScreenDemo", screenDemo);
                    screenByFormat.Update("ScreenListening", screenListening);
                    screenByFormat.Update("ScreenRace", screenRace);
                    screenByFormat.Update("ScreenGeography", screenGeography);

                    return CMM.JSON.jsonWrite(true, screenByFormatID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem Adding this record");
                }

            }
            public static string Update()
            {
                DatabaseConnect data = new DatabaseConnect();
                int screenByFormatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ScreenByFormatID"));
                int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                int projectTypeID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectTypeID"));
                string screenDemo = CMM.Functions.FormData("ScreenDemo");
                string screenListening = CMM.Functions.FormData("ScreenListening");
                string screenGeography = CMM.Functions.FormData("ScreenGeography");
                string screenRace = CMM.Functions.FormData("ScreenRace");

                ScreenByFormat screenByFormat = new ScreenByFormat(screenByFormatID);                
                screenByFormat.Update("MarketID", marketID);
                screenByFormat.Update("FormatID", formatID);
                screenByFormat.Update("ProjectTypeID", projectTypeID);
                screenByFormat.Update("ScreenDemo", screenDemo);
                screenByFormat.Update("ScreenListening", screenListening);
                screenByFormat.Update("ScreenRace", screenRace);
                screenByFormat.Update("ScreenGeography", screenGeography);

                return CMM.JSON.jsonWrite(true, "Record Updated");

            }
        }
    }
}
