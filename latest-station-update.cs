
using GrapeCity.DataVisualization.Chart;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using static CMM.Reports.JimProjectStatusReport;


namespace CMM
{
    public class LatestStationUpdate
    {
        public static void SendLatestStationUpdateEmail()
        {
            //number of datys
            int numDays = Functions.cmm_cint(GlobalSettings.GetValue(318));
            string daveVersion = Functions.cmm_date(GlobalSettings.GetValue(305));
            string erikVersion = Functions.cmm_date(GlobalSettings.GetValue(304));
            int dateDiff = 0;
            int newDateDifff = numDays - 8;
            
            string todaysDate = Functions.Today();
            bool sendEmail = false;

            if (string.IsNullOrEmpty(erikVersion))
            {
                sendEmail = true;
                erikVersion = "Never";
            }
            else
            {
                dateDiff = Functions.cmm_dateDiff(todaysDate, erikVersion);
                if (dateDiff >= numDays)
                {
                    sendEmail = true;
                    
                    string newDate = Functions.DateAdd(todaysDate, "d", -newDateDifff);
                    GlobalSettings.Update(304, "GlobalSettingValue", newDate);
                }
            }

            if (string.IsNullOrEmpty(daveVersion))
            {
                sendEmail = true;
                daveVersion = "Never";
            }
            else
            {
                dateDiff = Functions.cmm_dateDiff(todaysDate, daveVersion);
                if (dateDiff >= numDays)
                {
                    sendEmail = true;
                    string newDate = Functions.DateAdd(todaysDate, "d", -newDateDifff);
                    GlobalSettings.Update(305, "GlobalSettingValue", newDate);

                }
            }


            if (sendEmail)
            {
                CMM.Email cmmEmail = new Email(Email.INTRANET, 256);
                cmmEmail.EmailRequestID = 198;
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NUM_DAYS]", numDays);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[DAVE_DATE]", daveVersion);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[ERIK_DATE]", erikVersion);
                cmmEmail.Send();
            }
        }
        public class ErikVersion
        {
            #region
            private int MasterTableID = 296; //zTemp_LatestStationUpdateErik

            public int IHeartMediaUpdateID = 0;
            public string StationName = "";
            public int StationID = 0;

            public string DialPosition = "";

            public string StationBrand = "";
            public string StationSlogan = "";

            public string MarketName = "";
            public int MarketID = 0;
            public int MarketRank = 0;

             public string StationFormat = "";
            public int IHeartMediaFormatID = 0;

            public string BrandManager = "";
            public int BrandManagerID = 0;

            public string DivisionPresident = "";
            public int DivisionPresidentID = 0;

            public string EVPProgramming = "";
            public int EVPProgrammingID = 0;

            public string MarketPresident = "";
            public int MarketPresidentID = 0;

            public string ProgramDirector = "";
            public int ProgramDirectorID = 0;

            public string RegionalPresident = "";
            public int RegionalPresidentID = 0;

            public string SVPProgramming = "";
            public int SVPProgrammingID = 0;

            public string Curator = "";
            public int CuratorID = 0;

            public string Builder = "";
            public int BuilderID = 0;



            public string NielsenMarketName = "";
            public int NielsenMarketID = 0;
          
            public string ProgrammingType = "";
            public int ProgrammingTypeID = 0;

            public string StationLogo = "";

            public string IHeartAnalysisFormat = "";
            public int IHeartAnalysisFormatID = 0;

            public string IHeartUploadNotes = "";
            #endregion


            /**************************************************************************************************************/
            public ErikVersion() { }
            public ErikVersion(int iHeartMediaUpdateID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-information");
                    data.AddParam("@IHeartMediaUpdateID", iHeartMediaUpdateID);
                    dt = data.GetData(true, "LatestStations(int)");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("LatestStations(int)", Functions.WebsiteRootLocation());
                    log.AddNote("iHeartMediaUpdateID", iHeartMediaUpdateID);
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
                    this.IHeartMediaUpdateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaUpdateID"));

                    this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));

                    this.DialPosition = DatabaseConnect.DataRowField(row, "DialPosition");

                    this.StationBrand = DatabaseConnect.DataRowField(row, "StationBrand");

                    this.StationSlogan = DatabaseConnect.DataRowField(row, "StationSlogan");

                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.MarketRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketRank"));

                    this.StationFormat = DatabaseConnect.DataRowField(row, "StationFormat");
                    this.IHeartMediaFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaFormatID"));

                    this.DivisionPresident = DatabaseConnect.DataRowField(row, "DivisionPresident");
                    this.DivisionPresidentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DivisionPresidentID"));

                   
                    this.BrandManager = DatabaseConnect.DataRowField(row, "BrandManager");
                    this.BrandManagerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BrandManagerID"));

                    this.EVPProgramming = DatabaseConnect.DataRowField(row, "EVPProgramming");
                    this.EVPProgrammingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EVPProgrammingID"));

                    this.SVPProgramming = DatabaseConnect.DataRowField(row, "SVPProgramming");
                    this.SVPProgrammingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SVPProgrammingID"));

                    this.ProgramDirector = DatabaseConnect.DataRowField(row, "ProgramDirector");
                    this.ProgramDirectorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProgramDirectorID"));

                    this.NielsenMarketName = DatabaseConnect.DataRowField(row, "NielsenMarketName");
                    this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));

                    this.RegionalPresident = DatabaseConnect.DataRowField(row, "RegionalPresident");
                    this.RegionalPresidentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RegionalPresidentID"));

                    this.MarketPresident = DatabaseConnect.DataRowField(row, "MarketPresident");
                    this.MarketPresidentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketPresidentID"));

                    this.ProgrammingType = DatabaseConnect.DataRowField(row, "ProgrammingType");
                    this.ProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProgrammingTypeID"));

                    this.Curator = DatabaseConnect.DataRowField(row, "Curator");
                    this.CuratorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CuratorID"));

                    this.Builder = DatabaseConnect.DataRowField(row, "Builder");
                    this.BuilderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BuilderID"));

                    this.StationLogo = DatabaseConnect.DataRowField(row, "StationLogo");


                    this.IHeartAnalysisFormat = DatabaseConnect.DataRowField(row, "IHeartAnalysisFormat");
                    this.IHeartAnalysisFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartAnalysisFormatID"));

                    this.IHeartUploadNotes = DatabaseConnect.DataRowField(row, "IHeartUploadNotes");

                }
                catch (Exception ex)
                {
                    Log log = new Log("Song.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /**************************************************************************************************************/

            /**************************************************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MasterTableID, fieldName, this.IHeartMediaUpdateID, fieldValue, trackChanges);
            }
            public static string Update(int iHeartMediaUpdateID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ErikVersion station = new ErikVersion(iHeartMediaUpdateID);
                station.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                
                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-add-record");
                    data.AddParam("@StationName", this.StationName);
                    data.AddParam("@DialPosition", this.DialPosition);
                    data.AddParam("@StationBrand", this.StationBrand);
                    data.AddParam("@StationSlogan", this.StationSlogan);
                    data.AddParam("@MarketRank", this.MarketRank);
                    data.AddParam("@NielsenMarketName", this.NielsenMarketName);
                    data.AddParam("@MarketName", this.MarketName);
                    data.AddParam("@StationFormat", this.StationFormat);
                    data.AddParam("@DivisionPresident", this.DivisionPresident);
                    data.AddParam("@BrandManager", this.BrandManager);
                    data.AddParam("@EVPProgramming", this.EVPProgramming);
                    data.AddParam("@SVPProgramming", this.SVPProgramming);
                    data.AddParam("@ProgramDirector", this.ProgramDirector);
                    data.AddParam("@RegionalPresident", this.RegionalPresident);
                    data.AddParam("@MarketPresident", this.MarketPresident);
                    data.AddParam("@ProgrammingType", this.ProgrammingType);
                    data.AddParam("@IHeartAnalysisFormat", this.IHeartAnalysisFormat);
                    data.AddParam("@IHeartUploadNotes", this.IHeartUploadNotes);
                    data.AddParam("@StationLogo", this.StationLogo);
                    data.AddParam("@Curator", this.Curator);
                    data.AddParam("@Builder", this.Builder);
                    this.IHeartMediaUpdateID = data.NewID(true);
                }
                catch (Exception)
                {
                    
                }
                finally
                {
                    data.Dispose();
                }                

            }
            public static ErikVersion[] List()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                LatestStationUpdate.ErikVersion[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-list");
                    dt = data.GetData(true, "LatestStations.List");
                    theList = new LatestStationUpdate.ErikVersion[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new LatestStationUpdate.ErikVersion();
                        theList[counter].LoadRecord(row);
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("LatestStations.List", Functions.WebsiteRootLocation());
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
            /**************************************************************************************************************/

            /*******************************************************************************/
            public static string LastUpdateDate()
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(304);

                string returnValue = Functions.cmm_date(globalSettings.GlobalSettingValue);
                if (string.IsNullOrEmpty(returnValue))
                {
                    returnValue = "N/A";
                }

                return returnValue;
            }

            public static void UpdateLastRunDate()
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(304);
                globalSettings.Update("GlobalSettingValue", "getdate()");
            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadMarketList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-market-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "MarketName");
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
            public static int GetBadMarketCount()
            {
                string[] theList = GetBadMarketList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadNielsenMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadNielsenMarketList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-nielsen-market-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "NielsenMarketName");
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
            public static int GetBadNielsenMarketCount()
            {
                string[] theList = GetBadNielsenMarketList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadStationList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-station-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetBadStationCount()
            {
                string[] theList = GetBadStationList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadFormatList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadFormatList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-format-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationFormat");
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
            public static int GetBadFormatCount()
            {
                string[] theList = GetBadFormatList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadAnalysisFormatList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadAnalysisFormatList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-analysis-format-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "IHeartAnalysisFormat");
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
            public static int GetBadAnalysisFormatCount()
            {
                string[] theList = GetBadAnalysisFormatList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadBrandManagerList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadBrandManagerList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-brand-manager-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "BrandManager");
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
            public static int GetBadBrandManagerCount()
            {
                string[] theList = GetBadBrandManagerList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadDivisionPresidentList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadDivisionPresidentList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-division-president-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "DivisionPresident");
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
            public static int GetBadDivisionPresidentCount()
            {
                string[] theList = GetBadDivisionPresidentList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadEVPPList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadEVPPList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-evpp-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "EVPProgramming");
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
            public static int GetBadEVPPCount()
            {
                string[] theList = GetBadEVPPList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadMarketPresidentList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadMarketPresidentList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-market-president-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "MarketPresident");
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
            public static int GetBadMarketPresidentCount()
            {
                string[] theList = GetBadMarketPresidentList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadProgramDirectorList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadProgramDirectorList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-program-director-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "ProgramDirector");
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
            public static int GetBadProgramDirectorCount()
            {
                string[] theList = GetBadProgramDirectorList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadRegionalPresidentList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadRegionalPresidentList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-regional-president-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "RegionalPresident");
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
            public static int GetBadRegionalPresidentCount()
            {
                string[] theList = GetBadRegionalPresidentList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadSVPPList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadSVPPList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-svpp-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "SVPProgramming");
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
            public static int GetBadSVPPCount()
            {
                string[] theList = GetBadSVPPList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadCuratorList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadCuratorList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-curator-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "Curator");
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
            public static int GetBadCuratorCount()
            {
                string[] theList = GetBadCuratorList();
                return theList.Length;

            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static string[] GetBadBbuilderList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetBadBbuilderList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-builder-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "Builder");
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
            public static int GetBadBuilderCount()
            {
                string[] theList = GetBadBbuilderList();
                return theList.Length;

            }
            /*******************************************************************************/



            /**************************************************************************************************************/
            public static void ClearTable()
            {
                string localFunction = "IHeartMedia.LastestStation.ClearTable()";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-clear-data");
                    data.Execute();                    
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
            }
            public static void ProcessTable()
            {
                string localFunction = "IHeartMedia.LastestStation.ProcessTable()";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-validation-process");
                    data.Execute();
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
            }
            /**************************************************************************************************************/



            /*******************************************************************************/
            public static void FinalProcess(bool assignPermissions = false)
            {
                //1.11.25 - first we want to initialize all the Personnel Records
                FinalProcessInitializePermssions();

                //then let's process the table
                FinalProcessTable();


                string filePath = BuildExcelFile(assignPermissions);

                //send email
                FinalProcessSendEmail(filePath, assignPermissions);

                //update the last time the report was processed
                ErikVersion.UpdateLastRunDate();

            }
            public static void FinalProcessInitializePermssions()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "LatestStationUpdate.ErikVersion.InitializePermssions()";

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-initialize-user-records");
                    data.Execute();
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
            }
            public static void FinalProcessTable()
            {
                string localFunction = "IHeartMedia.LastestStation.FinalProcessTable()";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-final-process");
                    data.Execute();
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
            }            
            public static void FinalProcessAssignPermissions()
            {
                string localFunction = "IHeartMedia.LastestStation.FinalProcessTable()";
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-assign-permissions");
                    data.Execute();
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

            }
            public static void FinalProcessSendEmail(string filePath, bool assignPermissions)
            {
                CMM.Email email = null;
                int personnelID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(personnelID);

                //if didn't build an excel then don't send fil
                email = new CMM.Email(Email.INTRANET, 247);
                email.EmailRequestID = 196;
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[ASSIGN_PERMISSIONS]", Functions.CBoolToText(assignPermissions));
                
                email.AttachmentLocation = filePath;
                email.Send();
            }
            /**************************************************************************************************************/
            public static string UploadFile()
            {
                int iUploadedCnt = 0;
                string fileName = "";
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string sUploadPath = CMM.GlobalSettings.GetValue(447);

                //remove all files in folder
                Functions.CleanFilesFromFolderIncludingSubDirectories(sUploadPath, 0);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        fileName = Path.GetFileName(hpf.FileName);
                        fullPath = sUploadPath + fileName;

                        /* remove if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            iUploadedCnt++;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (iUploadedCnt > 0)               
                {                    
                    return "";
                }
                else
                {
                    return "Upload Failed";
                }
            }
            public static void ProcessFile(string fileName = "")
            {                

                if (string.IsNullOrEmpty(fileName))
                {
                    string sUploadPath = CMM.GlobalSettings.GetValue(447);
                    string file = Functions.GetFileNameFromDirectory(sUploadPath, true);
                    fileName = sUploadPath + file;

                }

                DataTable dataTable = CMM.CMMExcel.ConvertToDataTable(fileName);

                //clear out the table
                ClearTable();

                //loop through all the data and load it into the table
                for (int rowCounter = 0; rowCounter < dataTable.Rows.Count; rowCounter++)
                {
                    //create a new temp record
                    LatestStationUpdate.ErikVersion currentRecord = new LatestStationUpdate.ErikVersion();

                    //get the row
                    DataRow row = dataTable.Rows[rowCounter];
                    string[] arrayBrandManager = null;
                    string tempBrandManager = "";

                    string[] arrayEVPProgramming = null;
                    string tempEVPProgramming = "";

                    string[] arraySVPProgramming = null;
                    string tempSVPProgramming = "";

                    string[] arrayProgramDirector = null;
                    string tempProgramDirector = "";

                    string[] arrayRegionalPresident = null;
                    string tempRegionalPresident = "";

                    string[] arrayMarketPresident = null;
                    string tempMarketPresident = "";

                    string[] arrayDivisionPresident = null;
                    string tempDivisionPresident = "";

                    string[] arrayCurator = null;
                    string tempCurator = "";

                    string[] arrayBuilder = null;
                    string tempBuilder = "";

                    for (int columnCounter = 0; columnCounter < dataTable.Columns.Count; columnCounter++)
                    {
                        DataColumn column = dataTable.Columns[columnCounter];

                        string cellData = row[column].ToString();

                        switch (Functions.cmm_cstr(Functions.UpperCase(column.ColumnName)))
                        {
                            case "STATION":
                                currentRecord.StationName = cellData;
                                break;
                            case "DIAL POSITION":
                                currentRecord.DialPosition = cellData;
                                break;
                            case "STATION NAME (FROM IHR SCRIPT)":
                                currentRecord.StationBrand = cellData;
                                break;
                            case "STATION SLOGAN (FROM IHR SCRIPT)":
                                currentRecord.StationSlogan = cellData;
                                break;
                            case "IHM MARKET":
                                currentRecord.MarketName = cellData;
                                break;
                            case "NIELSEN MARKET":
                                currentRecord.NielsenMarketName = cellData;
                                break;
                            case "NIELSEN RANK":
                                currentRecord.MarketRank = CMM.Functions.cmm_cint(cellData);
                                break;
                            case "STATION FORMAT":
                                currentRecord.StationFormat = cellData;
                                break;
                            case "DIVISION PRESIDENT":
                                tempDivisionPresident = CleanPersonnelName(cellData);
                                break;                            
                            case "BRAND MANAGER":
                                tempBrandManager = CleanPersonnelName(cellData);
                                break;
                            case "EVP PROGRAMMING":
                                tempEVPProgramming = CleanPersonnelName(cellData); 
                                break;
                            case "SVP PROGRAMMING": //New
                                tempSVPProgramming = CleanPersonnelName(cellData);
                                break;
                            case "STATION PD":
                                tempProgramDirector = CleanPersonnelName(cellData);
                                break;
                            case "FC CURATOR":
                                tempCurator = CleanPersonnelName(cellData);
                                break;
                            case "BUILDER":
                                tempBuilder = CleanPersonnelName(cellData);
                                break;
                            case "AREA/REGION/METRO PRESIDENT": //New
                                tempRegionalPresident = CleanPersonnelName(cellData);                                
                                break;
                            case "MARKET PRESIDENT": //New
                                tempMarketPresident = CleanPersonnelName(cellData);
                                break;                          
                            case "STATION LOGO": //New
                                currentRecord.StationLogo = cellData;
                                break;
                            case "PROGRAMMING TYPE": //New
                                currentRecord.ProgrammingType = cellData;
                                break;
                            case "IHEARTANALYSIS FORMAT": //New
                                currentRecord.IHeartAnalysisFormat = cellData;
                                break;
                            case "NOTES": //New
                                currentRecord.IHeartUploadNotes = cellData;
                                break;
                            default:
                                break;

                        }

                    }

                    arrayDivisionPresident = Functions.Split(tempDivisionPresident, "/");
                    if ((arrayDivisionPresident.Length == 1) && (!string.IsNullOrEmpty(tempDivisionPresident)))
                    {
                        arrayDivisionPresident = Functions.Split(tempDivisionPresident, "line");
                    }

                    arrayBrandManager = Functions.Split(tempBrandManager, "/");
                    if ((arrayBrandManager.Length == 1) && (!string.IsNullOrEmpty(tempBrandManager)))
                    {
                        arrayBrandManager = Functions.Split(tempBrandManager, "line");
                    }

                    arrayEVPProgramming = Functions.Split(tempEVPProgramming, "/");
                    if ((arrayEVPProgramming.Length == 1) && (!string.IsNullOrEmpty(tempEVPProgramming)))
                    {
                        arrayEVPProgramming = Functions.Split(tempEVPProgramming, "line");
                    }

                    arraySVPProgramming = Functions.Split(tempSVPProgramming, "/");
                    if ((arraySVPProgramming.Length == 1) && (!string.IsNullOrEmpty(tempSVPProgramming)))
                    {
                        arraySVPProgramming = Functions.Split(tempSVPProgramming, "line");
                    }

                    arrayProgramDirector = Functions.Split(tempProgramDirector, "/");
                    if ((arrayProgramDirector.Length == 1) && (!string.IsNullOrEmpty(tempProgramDirector)))
                    {
                        arrayProgramDirector = Functions.Split(tempProgramDirector, "line");
                    }

                    arrayRegionalPresident = Functions.Split(tempRegionalPresident, "/");
                    if ((arrayRegionalPresident.Length == 1) && (!string.IsNullOrEmpty(tempRegionalPresident)))
                    {
                        arrayRegionalPresident = Functions.Split(tempRegionalPresident, "line");
                    }

                    arrayMarketPresident = Functions.Split(tempMarketPresident, "/");
                    if ((arrayMarketPresident.Length == 1) && (!string.IsNullOrEmpty(tempMarketPresident)))
                    {
                        arrayMarketPresident = Functions.Split(tempMarketPresident, "line");
                    }

                    arrayCurator = Functions.Split(tempCurator, "/");
                    if ((arrayCurator.Length == 1) && (!string.IsNullOrEmpty(tempCurator)))
                    {
                        arrayCurator = Functions.Split(tempCurator, "line");
                    }


                    arrayBuilder = Functions.Split(tempBuilder, "/");
                    if ((arrayBuilder.Length == 1) && (!string.IsNullOrEmpty(tempBuilder)))
                    {
                        arrayBuilder = Functions.Split(tempBuilder, "line");
                    }

                    for (int brandManagerCounter = 0; brandManagerCounter < arrayBrandManager.Length; brandManagerCounter++)
                    {
                        string brandManager = Functions.cmm_cstr(arrayBrandManager[brandManagerCounter]);
                        currentRecord.BrandManager = brandManager;

                        for (int evpProgrammingCounter = 0; evpProgrammingCounter < arrayEVPProgramming.Length; evpProgrammingCounter++)
                        {
                            string evpProgramming = Functions.cmm_cstr(arrayEVPProgramming[evpProgrammingCounter]);
                            currentRecord.EVPProgramming = evpProgramming;

                            for (int svpProgrammingCounter = 0; svpProgrammingCounter < arraySVPProgramming.Length; svpProgrammingCounter++)
                            {
                                string svpProgramming = Functions.cmm_cstr(arraySVPProgramming[svpProgrammingCounter]);
                                currentRecord.SVPProgramming = svpProgramming;

                                for (int programDirectorCounter = 0; programDirectorCounter < arrayProgramDirector.Length; programDirectorCounter++)
                                {
                                    string programDirector = Functions.cmm_cstr(arrayProgramDirector[programDirectorCounter]);
                                    currentRecord.ProgramDirector = programDirector;

                                    for (int regionalPresidentCounter = 0; regionalPresidentCounter < arrayRegionalPresident.Length; regionalPresidentCounter++)
                                    {
                                        string regionalPresident = Functions.cmm_cstr(arrayRegionalPresident[regionalPresidentCounter]);
                                        currentRecord.RegionalPresident = regionalPresident;

                                        for (int marketPresidentCounter = 0; marketPresidentCounter < arrayMarketPresident.Length; marketPresidentCounter++)
                                        {
                                            string marketPresident = Functions.cmm_cstr(arrayMarketPresident[marketPresidentCounter]);
                                            currentRecord.MarketPresident = marketPresident;

                                            for (int divisionPresidentCounter = 0; divisionPresidentCounter < arrayDivisionPresident.Length; divisionPresidentCounter++)
                                            {
                                                string divisionPresident = Functions.cmm_cstr(arrayDivisionPresident[divisionPresidentCounter]);
                                                currentRecord.DivisionPresident = divisionPresident;

                                                for (int curatorCounter = 0; curatorCounter < arrayCurator.Length; curatorCounter++)
                                                {
                                                    string curator = Functions.cmm_cstr(arrayCurator[curatorCounter]);
                                                    currentRecord.Curator = curator;

                                                    for (int builderCounter = 0; builderCounter < arrayBuilder.Length; builderCounter++)
                                                    {
                                                        string builder = Functions.cmm_cstr(arrayBuilder[builderCounter]);
                                                        currentRecord.Builder = builder;

                                                        //now add
                                                        currentRecord.Add();
                                                    }
                                                }

                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }


                }

                //run the Process Part
                ProcessTable();
            }
            public static string CleanPersonnelName(string personnelName)
            {
                switch (personnelName)
                {
                    case "0":
                    case "None":
                    case "NONE":
                    case "N/A":
                        personnelName = "";
                        break;
                }

                return personnelName;
            }
            /**************************************************************************************************************/

            public static string GetCallsFromStation(string stationName)
            {
                try
                {
                    string[] stationArray = Functions.Split(stationName, "-");
                    return stationArray[0];
                }
                catch
                {

                }

                return "";

            }
            public static string GetBandFromStation(string stationName)
            {
                try
                {
                    string[] stationArray = Functions.Split(stationName, "-");
                    return stationArray[1];
                }
                catch
                {

                }

                return "";

            }
            public static string GetFormattedName(string personnelName)
            {
                string newValue = "";

                try
                {
                    string[] nameArray = Functions.Split(personnelName);
                    newValue = nameArray[1] + " " + nameArray[0];
                    newValue = Functions.cmm_cstr(newValue);
                }
                catch
                {

                }

                return newValue;
            }
            public static Personnel FindPersonnel(string personnelName)
            {
                Personnel personnel = new Personnel();

                if (string.IsNullOrEmpty(personnelName))
                {
                    return personnel;
                }

                Personnel[] personnelList = Personnel.Search(personnelName);
                if (personnelList.Length > 0)
                {
                    Personnel tempPersonnel = personnelList[0];
                    return tempPersonnel;
                   
                }

                return personnel;
            }
            /**************************************************************************************************************/

            /**************************************************************************************************************/
            /*    EXCEL */
            /**************************************************************************************************************/
            public static string BuildExcelFile(bool assignPermissions)
            {
                //get all the list
                #region
                CMM.Personnel.PersonnelJobs[] badJobList = GetPersonnelJobList();
                //dionx CMM.ConnectPermissions[] badPermissionsList = GetConnectPermissionList();
                CMM.ConnectPermissions[] badPermissionsList = new ConnectPermissions[0];

                CMM.Personnel[] personnelList = CMM.Personnel.CompleteList();
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Format[] cmmFormatList = CMM.Format.List();
                CMM.Station[] cmmStationList = CMM.Station.CompleteList();
                CMM.JobTitle[] jobTitleList = CMM.JobTitle.List();
                #endregion

                string filePath = "";
                try
                {
                    int rowIndex = 0;
                    int columnIndex = 0;


                    filePath = Globals.TemporaryProcessingPath() + "erik_tomlin_bad_list_" + Functions.DateTimeStamp() + ".xlsx";

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.FreezePane(1, 7); //freeze                  
                    cmmExcelFile.UpdateTabName("Bad Job Titles");

                    /******************************/
                    /* First do Job Tites */
                    /******************************/
                    #region

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Record ID", "number", 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Personnel ID", "number", 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Personnel");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Job Title","text",280);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "Format");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "Market");
                    #endregion

                    /******************************/
                    //count how many options/breakouts we want to show we need               
                    /******************************/
                    #region
                    for (int counter = 0; counter < badJobList.Length; counter++)
                    {
                        CMM.Personnel.PersonnelJobs personnelJobTitle = badJobList[counter];

                        string stationName = "";
                        string formatName = "";
                        string marketName = "";

                        //find the stuff
                        CMM.Personnel personnel = CMM.Personnel.Find(personnelList, personnelJobTitle.PersonnelID);
                        CMM.JobTitle jobTitle = CMM.JobTitle.Find(jobTitleList, personnelJobTitle.JobTitleID);

                        //only show job title for those titles that are on the Master sheet
                        if (jobTitle.OnIHeartMasterSheet)
                        {

                            if (personnelJobTitle.StationID > 0)
                            {
                                CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, personnelJobTitle.StationID);
                                if (cmmStation.StationID == 0)
                                {
                                    stationName = "Error!";
                                }
                                else
                                {
                                    stationName = cmmStation.StationName;
                                }

                            }

                            if (personnelJobTitle.FormatID > 0)
                            {
                                CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, personnelJobTitle.FormatID);
                                if (cmmFormat.FormatID == 0)
                                {
                                    formatName = "Error!";
                                }
                                else
                                {
                                    formatName = cmmFormat.FormatName;
                                }

                            }

                            if (personnelJobTitle.MarketID > 0)
                            {
                                CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, personnelJobTitle.MarketID);
                                if (cmmMarket.MarketID == 0)
                                {
                                    marketName = "Error!";
                                }
                                else
                                {
                                    marketName = cmmMarket.MarketName;
                                }

                            }

                            //now begin
                            rowIndex++;


                            //record id
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, personnelJobTitle.PersonnelJobID, "number");

                            //personnel id
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, personnel.PersonnelID, "number");

                            //name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, personnel.Name, "name");

                            //job title
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, jobTitle.JobTitleName);

                            //station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationName, "station");

                            //format
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, formatName, "format");

                            //market
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, marketName, "market");
                        }
                    }
                    #endregion

                    #endregion
                    /******************************/
                    //end of first tab            
                    /******************************/

                    /******************************/
                    /* ONly show permissions tab, if permsisions button was set to yes */
                    /* 7.11.25 */
                    /******************************/
                    if (assignPermissions)
                    {


                        /******************************/
                        /* Now Permissions Tab */
                        /******************************/
                        #region
                        cmmExcelFile.NewWorkSheet(1, "Bad Permission");

                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        columnIndex = 0;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Record ID", "number", 100);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Personnel ID", "number", 100);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Personnel");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "Format");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "Market");
                        #endregion

                        /******************************/
                        //count how many options/breakouts we want to show we need               
                        /******************************/
                        #region
                        rowIndex = 0;
                        for (int counter = 0; counter < badPermissionsList.Length; counter++)
                        {
                            CMM.ConnectPermissions connectPermission = badPermissionsList[counter];

                            string stationName = "";
                            string formatName = "";
                            string marketName = "";

                            //find the stuff
                            CMM.Personnel personnel = CMM.Personnel.Find(personnelList, connectPermission.PersonnelID);

                            if (connectPermission.StationID > 0)
                            {
                                CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, connectPermission.StationID);
                                if (cmmStation.StationID == 0)
                                {
                                    stationName = "Error!";
                                }
                                else
                                {
                                    stationName = cmmStation.StationName;
                                }

                            }

                            if (connectPermission.FormatID > 0)
                            {
                                CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, connectPermission.FormatID);
                                if (cmmFormat.FormatID == 0)
                                {
                                    formatName = "Error!";
                                }
                                else
                                {
                                    formatName = cmmFormat.FormatName;
                                }

                            }

                            if (connectPermission.MarketID > 0)
                            {
                                CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, connectPermission.MarketID);
                                if (cmmMarket.MarketID == 0)
                                {
                                    marketName = "Error!";
                                }
                                else
                                {
                                    marketName = cmmMarket.MarketName;
                                }

                            }

                            //now begin
                            rowIndex++;

                            //record id
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, connectPermission.ConnectPermissionID, "number");

                            //personnelid
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, personnel.PersonnelID, "number");

                            //name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, personnel.Name, "name");

                            //station
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationName, "station");

                            //format
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, formatName, "format");

                            //market
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, marketName, "market");
                        }
                        #endregion

                        #endregion
                        /******************************/
                        //end of secon tab            
                        /******************************/
                    }

                    //save the file
                    cmmExcelFile.Save();


                }

                catch
                {

                }




                return filePath;
            }


            public static CMM.Personnel.PersonnelJobs[] GetPersonnelJobList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Personnel.PersonnelJobs[] theList = null;
                string localFunction = "LatestStationUpdate.ErikVersion.GetPersonnelJobList()";

                int counter = 0;

                try
                {
                    data.StoredProcedure = "LatestStationUpdateErik_Process";
                    data.AddParam("@Type", "latest-station-update-erik-bad-job-titles");
                    dt = data.GetData(true, localFunction);
                    theList = new CMM.Personnel.PersonnelJobs[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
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
        }
        public class DaveVersion
        {
            #region
            private int MasterTableID = 296; //??

            public int UniqueID = 0;
            public string MarketCode = "";
            public int InternalNielsenStationID = 0;
            public int MarketRank = 0;
            public string MarketName = "";
            public int CMMMarketID = 0;

            public string MarketType = "";
            public int NielsenPPMDiaryTypeID = 0;

            public string StationName = "";
            public int CMMStationID = 0;

            public string OwnerName = "";
            public int OwnerID = 0;

            public string IHeartProgrammingTypeName = "";
            public int IHeartProgrammingTypeID = 0;

            public string FormatName = "";
            public int CMMFormatID = 0;

            public string StationShortName = "";

            public string IHeartCompetitor1 = "";
            public int IHeartCompetitor1ID = 0;

            public string IHeartCompetitor2 = "";
            public int IHeartCompetitor2ID = 0;

            public string IHeartCompetitor3 = "";
            public int IHeartCompetitor3ID = 0;


            public double MarketBlackComp12Plus = 0;
            public double MarketHispanicComp12Plus = 0;
            public double StationBlackAQHPercent1849 = 0;
            public double StationHispanicAQHPercent1849 = 0;
            public double StationOtherAQHPercent1849 = 0;

            public bool RemoveFromAnalysis = false;
            #endregion

            /**************************************************************************************************************/
            public DaveVersion() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.UniqueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UniqueID"));

                    this.MarketCode = DatabaseConnect.DataRowField(row, "MarketCode");
                    this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID"));

                    this.MarketRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketRank"));

                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID"));

                    this.MarketType = DatabaseConnect.DataRowField(row, "MarketType");
                    this.NielsenPPMDiaryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenPPMDiaryTypeID"));

                    this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                    this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));

                    this.OwnerName = DatabaseConnect.DataRowField(row, "OwnerName");
                    this.OwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID"));

                    this.IHeartProgrammingTypeName = DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeName");
                    this.IHeartProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeID"));

                    this.FormatName = DatabaseConnect.DataRowField(row, "FormatName");
                    this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID"));

                    this.StationShortName = DatabaseConnect.DataRowField(row, "StationShortName");

                    this.IHeartCompetitor1 = DatabaseConnect.DataRowField(row, "IHeartCompetitor1");
                    this.IHeartCompetitor1ID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartCompetitor1ID"));

                    this.IHeartCompetitor2 = DatabaseConnect.DataRowField(row, "IHeartCompetitor2");
                    this.IHeartCompetitor2ID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartCompetitor2ID"));

                    this.IHeartCompetitor3 = DatabaseConnect.DataRowField(row, "IHeartCompetitor3");
                    this.IHeartCompetitor3ID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartCompetitor3ID"));

                    this.RemoveFromAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RemoveFromAnalysis"));

                    this.MarketBlackComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketBlackComp12Plus"));
                    this.MarketHispanicComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketHispanicComp12Plus"));
                    this.StationBlackAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationBlackAQHPercent1849"));
                    this.StationHispanicAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationHispanicAQHPercent1849"));
                    this.StationOtherAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationOtherAQHPercent1849"));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Song.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            /**************************************************************************************************************/

            /**************************************************************************************************************/
            public static void ClearTable()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-clear-table");
                    data.Execute();
                }
                catch (Exception)
                {

                }
                finally
                {
                    data.Dispose();
                }

            }
            public static string UploadFile()
            {
                int iUploadedCnt = 0;
                string fileName = "";
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string sUploadPath = CMM.GlobalSettings.GetValue(448);

                //remove all files in folder
                Functions.CleanFilesFromFolderIncludingSubDirectories(sUploadPath, 0);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        fileName = Path.GetFileName(hpf.FileName);
                        fullPath = sUploadPath + fileName;

                        /* remove if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            iUploadedCnt++;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (iUploadedCnt > 0)
                {
                    return "";
                }
                else
                {
                    return "Upload Failed";
                }
            }
            public static void ProcessFile(string fileName = "")
            {

                if (string.IsNullOrEmpty(fileName))
                {
                    string sUploadPath = CMM.GlobalSettings.GetValue(448);

                    string file = Functions.GetFileNameFromDirectory(sUploadPath, true);
                    fileName = sUploadPath + file;

                }

                CMM.CMMExcel cmmExcel = new CMMExcel();
                cmmExcel.OpenFile(fileName);

                DataTable dataTable = CMM.CMMExcel.ConvertToDataTable(fileName);
                int startRow = -1;

                int marketCodeColumn = -1;
                int neilsenStationIDColumn = -1;
                int marketRankColumn = -1;
                int marketNameColumn = -1;
                int marketTypeColumn = -1;
                int stationNameColumn = -1;
                int ownerNameColumn = 1;
                int programmingTypeColumn = -1;
                int formatNameColumn = -1;
                int shortNameColumn = -1;
                int iheartCompetitor1Column = -1;
                int iheartCompetitor2Column = -1;
                int iheartCompetitor3Column = -1;

                int marketBlackComp12PlusColumn = -1;
                int marketHispanicComp12PlusColumn = -1;
                int stationBlackAQHPercent1849Column = -1;
                int stationHispanicAQHPercent1849Column = -1;
                int stationOtherAQHPercent1849Column = -1;

                bool hasCompetitorColumns = false;

                //clear out the table
                ClearTable();

                cmmExcel.SetCurrentWorksheet(0);
                
                bool foundMarketCode = false; ;
                for (int rowCounter = 0; rowCounter < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowCounter++)
                {
                    for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnCounter++)
                    {
                        string songTitle = cmmExcel.GetCellData(rowCounter, columnCounter);

                        if (songTitle == "Mkt Code")
                        {
                            Console.Write("");
                            startRow = rowCounter;
                            marketCodeColumn = columnCounter;
                            foundMarketCode = true;
                            break;
                        }
                    }

                    if (foundMarketCode)
                    {
                        break;
                    }

                }

                //loop through all the data and load it into the table
                for (int rowCounter = startRow; rowCounter < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowCounter++)
                {
                    for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnCounter++)
                    {
                        string cellHeader = cmmExcel.GetCellData(rowCounter, columnCounter);
                        cellHeader = Functions.UpperCase(cellHeader);

                        switch (cellHeader)
                        {
                            case "MKT CODE":
                                marketCodeColumn = columnCounter;
                                break;
                            case "STATION ID":
                                neilsenStationIDColumn = columnCounter;
                                break;
                            case "MKT RANK":
                                marketRankColumn = columnCounter;
                                break;
                            case "MARKET":
                                marketNameColumn = columnCounter;
                                break;
                            case "MKT TYPE":
                                marketTypeColumn = columnCounter;
                                break;
                            case "STATION":
                                stationNameColumn = columnCounter;
                                break;
                            case "OWNER":
                                ownerNameColumn = columnCounter;
                                break;
                            case "FORMAT CENTER-CUSTOM-LOCAL":
                            case "PROGRAMMING TYPE":
                                programmingTypeColumn = columnCounter;
                                break;
                            case "FORMAT":
                            case "IHEART ANALYSIS FORMAT":
                                formatNameColumn = columnCounter;
                                break;
                            case "STATION SHORT NAME":
                                shortNameColumn = columnCounter;
                                break;
                            case "IHEART COMPETITOR 1":
                                iheartCompetitor1Column = columnCounter;
                                hasCompetitorColumns = true;
                                break;
                            case "IHEART COMPETITOR 2":
                                iheartCompetitor2Column = columnCounter;
                                hasCompetitorColumns = true;
                                break;
                            case "IHEART COMPETITOR 3":
                                iheartCompetitor3Column = columnCounter;
                                hasCompetitorColumns = true;
                                break;
                            case "MARKET BLACK COMP 12+":
                                marketBlackComp12PlusColumn = columnCounter;
                                break;
                            case "MARKET HISPANIC COMP 12+":
                                marketHispanicComp12PlusColumn = columnCounter;
                                break;
                            case "STATION BLACK AQH % 18-49":
                                stationBlackAQHPercent1849Column = columnCounter;
                                break;
                                break;
                            case "STATION HISPANIC AQH % 18-49":
                                stationHispanicAQHPercent1849Column = columnCounter;
                                break;
                                break;
                            case "STATION OTHER AQH % 18-49":
                                stationOtherAQHPercent1849Column = columnCounter;
                                break;
                        }

                    }
                    break;
                }

                for (int rowCounter = startRow + 1; rowCounter < dataTable.Rows.Count; rowCounter++)
                {
                    LatestStationUpdate.DaveVersion record = new LatestStationUpdate.DaveVersion();

                    string cellData = "";

                    if (marketCodeColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, marketCodeColumn);
                        record.MarketCode = cellData;
                    }

                    if (neilsenStationIDColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, neilsenStationIDColumn);
                        record.InternalNielsenStationID = Functions.cmm_cint(cellData);
                    }

                    if (marketRankColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, marketRankColumn);
                        record.MarketRank = Functions.cmm_cint(cellData);
                    }

                    if (marketNameColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, marketNameColumn);
                        record.MarketName = cellData;
                    }

                    if (marketTypeColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, marketTypeColumn);
                        record.MarketType = cellData;
                    }

                    if (stationNameColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, stationNameColumn);
                        record.StationName = cellData;
                    }

                    if (ownerNameColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, ownerNameColumn);
                        cellData = Functions.cmm_replace(cellData, "  ", " ");
                        record.OwnerName = cellData;
                    }

                    if (programmingTypeColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, programmingTypeColumn);


                        int findString = Functions.FindStringLocation(cellData, "RFA ");
                        if (findString >= 0)
                        {
                            record.RemoveFromAnalysis = true;
                            cellData = Functions.cmm_replace(cellData, "RFA - ", "");
                            cellData = Functions.cmm_replace(cellData, "RFA ", "");
                            cellData = Functions.cmm_cstr(cellData);
                        }

                        record.IHeartProgrammingTypeName = cellData;
                    }

                    if (formatNameColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, formatNameColumn);

                        int findString = Functions.FindStringLocation(cellData, "RFA ");
                        if (findString >= 0)
                        {
                            record.RemoveFromAnalysis = true;
                            cellData = Functions.cmm_replace(cellData, "RFA - ", "");
                            cellData = Functions.cmm_replace(cellData, "RFA ", "");
                            cellData = Functions.cmm_cstr(cellData);
                        }
                        record.FormatName = cellData;
                    }

          

                    if (shortNameColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, shortNameColumn);
                        record.StationShortName = cellData;
                    }

                    if (iheartCompetitor1Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, iheartCompetitor1Column);
                        record.IHeartCompetitor1 = cellData;
                    }


                    if (iheartCompetitor2Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, iheartCompetitor2Column);
                        record.IHeartCompetitor2 = cellData;
                    }


                    if (iheartCompetitor3Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, iheartCompetitor3Column);
                        record.IHeartCompetitor3 = cellData;
                    }

                    if (marketBlackComp12PlusColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData( rowCounter, marketBlackComp12PlusColumn);

                        record.MarketBlackComp12Plus = Functions.cmm_csng(cellData);
                    }

                    if (marketHispanicComp12PlusColumn >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, marketHispanicComp12PlusColumn);
                        record.MarketHispanicComp12Plus = Functions.cmm_csng(cellData);
                    }

                    if (stationBlackAQHPercent1849Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, stationBlackAQHPercent1849Column);
                        record.StationBlackAQHPercent1849 = Functions.cmm_csng(cellData);
                    }

                    if (stationHispanicAQHPercent1849Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, stationHispanicAQHPercent1849Column);
                        record.StationHispanicAQHPercent1849 = Functions.cmm_csng(cellData);
                    }


                    if (stationOtherAQHPercent1849Column >= 0)
                    {
                        cellData = cmmExcel.GetCellData(rowCounter, stationOtherAQHPercent1849Column);
                        record.StationOtherAQHPercent1849 = Functions.cmm_csng(cellData);
                    }


                    record.Add();

                }
                //run the Process Part
                ProcessTable();
            }
            public static void ProcessTable()
            {
                string localFunction = "IHeartMedia.LastestStation.ProcessTable()";
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-process-records");
                    data.Execute();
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
            }
            public static void FinalProcessTable()
            {
                DaveVersion[] completeList = List();
                CMM.Format[] formatList = CMM.Format.List();
                CMM.Owner[] ownerList = CMM.Owner.List();
                CMM.Market[] marketList = CMM.Market.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();

                string changeLog = "";
                string nielsenChangeLog = "";


                int currentMarketID = 0;

                for (int counter = 0; counter < completeList.Length; counter++)
                {
                    Console.WriteLine(counter + " of " + completeList.Length);

                    DaveVersion record = completeList[counter];
                    string stationChangeLog = "";
                    bool hasChanges = false;
                    CMM.Station cmmStation = new Station(record.CMMStationID);
                    if (cmmStation.StationID > 0)
                    {

                        //let's check market
                        if (cmmStation.MarketID != record.CMMMarketID)
                        {
                            hasChanges = true;
                            CMM.Market oldMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                            CMM.Market newMarket = CMM.Market.Find(marketList, record.CMMMarketID);

                            stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Market Change:</strong>&nbsp;" + oldMarket.MarketName + " --> " + newMarket.MarketName + "<bR>";

                            //update
                            cmmStation.Update("MarketID", record.CMMMarketID);
                            cmmStation.MarketID = record.CMMMarketID;
                        }

                        //let's check format
                        if (cmmStation.FormatID != record.CMMFormatID)
                        {
                            hasChanges = true;

                            CMM.Format oldFormat = CMM.Format.Find(formatList, cmmStation.FormatID);
                            CMM.Format newFormat = CMM.Format.Find(formatList, record.CMMFormatID);

                            stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Format Change:</strong>&nbsp;" + oldFormat.FormatName + " --> " + newFormat.FormatName + "<bR>";

                            //update
                            cmmStation.Update("FormatID", record.CMMFormatID);
                        }

                        //let's check owner
                        if (cmmStation.OwnerID != record.OwnerID)
                        {
                            Console.WriteLine(counter);
                            hasChanges = true;
                            CMM.Owner oldOwner = CMM.Owner.Find(ownerList, cmmStation.OwnerID);
                            CMM.Owner newOnwer = CMM.Owner.Find(ownerList, record.OwnerID);

                            stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Owner Change:</strong>&nbsp;" + oldOwner.OwnerName + " --> " + newOnwer.OwnerName + "<br>";

                            //update
                            cmmStation.Update("OwnerID", record.OwnerID);
                        }

                        //let's check nielsen information
                        #region
                        CMM.NielsenStation nielsenStation = null;
                        if (record.InternalNielsenStationID > 0)
                        {
                            nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, record.InternalNielsenStationID);

                            //if we don't have one, then add it
                            if (nielsenStation.NielsenStationID == 0)
                            {
                                nielsenStation.InternalNielsenStationID = record.InternalNielsenStationID;
                                nielsenStation.NielsenStationName = record.StationName;
                                nielsenStation.Add();

                                //reload the newly added record
                                nielsenStation = new NielsenStation(nielsenStation.NielsenStationID);
                                stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Station Added:</strong>&nbsp;" + record.StationName + "<br>";

                            }

                            //now make sure we stil lhave one
                            if (nielsenStation.NielsenStationID > 0)
                            {
                                if (nielsenStation.CMMStationID != record.CMMStationID)
                                {
                                    CMM.Station oldNielseCMMStation = new Station(nielsenStation.CMMStationID);
                                    if (oldNielseCMMStation.StationID == 0)
                                    {
                                        oldNielseCMMStation.StationName = "None";
                                    }
                                    nielsenStation.Update("CMMStationID", record.CMMStationID);

                                    hasChanges = true;
                                    stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Station Changed From:</strong>&nbsp;" + oldNielseCMMStation.StationName + "<br>";
                                }

                                if (nielsenStation.RemoveFromAnalysis != record.RemoveFromAnalysis)
                                {
                                    nielsenStation.Update("RemoveFromAnalysis", record.RemoveFromAnalysis);
                                }

                                //update ratings
                                nielsenStation.Update("StationBlackAQHPercent1849", record.StationBlackAQHPercent1849);
                                nielsenStation.Update("StationHispanicAQHPercent1849", record.StationHispanicAQHPercent1849);
                                nielsenStation.Update("StationOtherAQHPercent1849", record.StationOtherAQHPercent1849);
                                nielsenStation.Update("NielsenRatingsLastUpdated", "getdate()");

                            }
                            else
                            {
                                hasChanges = true;

                                stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Station Not Found:</strong>&nbsp;" + record.InternalNielsenStationID + "<br>";
                            }                        
                        }
                        #endregion

                        //let's do programming type
                        if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            if (record.IHeartProgrammingTypeID > 0)
                            {
                                if (cmmStation.IHeartProgrammingTypeID != record.IHeartProgrammingTypeID)
                                {
                                    hasChanges = true;
                                    CMM.IHeartMediaProgrammingType oldProgrammingType = new IHeartMediaProgrammingType(cmmStation.IHeartProgrammingTypeID);
                                    CMM.IHeartMediaProgrammingType newProgrammingType = new IHeartMediaProgrammingType(record.IHeartProgrammingTypeID);

                                    //update
                                    cmmStation.Update("IHeartProgrammingTypeID", record.IHeartProgrammingTypeID);

                                    //write to log
                                    stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Programming Type:</strong>&nbsp;" + oldProgrammingType.IHeartMediaProgrammingTypeName + " --> " + newProgrammingType.IHeartMediaProgrammingTypeName + "<bR>";
                                }
                            }
                           
                        }
                        else
                        {
                            if (cmmStation.IHeartProgrammingTypeID > 1)
                            {
                                hasChanges = true;
                                stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Programming Type:</strong>&nbsp;Removed (Non-IHeart)<bR>";

                                //update
                                cmmStation.Update("IHeartProgrammingTypeID", record.IHeartProgrammingTypeID);
                            }
                            if (cmmStation.IHeartProgrammingTypeID != 1)
                            {
                                hasChanges = true;
                                stationChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Programming Type:</strong>&nbsp;Removed (Non-IHeart)<bR>";

                                //update
                                cmmStation.Update("IHeartProgrammingTypeID", 1);
                            }

                        }

                        //let's do competitros
                        //dion
                        if (record.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.MainList(cmmStation.StationID);

                            bool recordsRemoved = false;

                            //loop through and remove all the bad records
                            for (int competitorCounter = 0; competitorCounter < competitorList.Length; competitorCounter++)
                            {
                                CMM.StationCompetitor stationCompetitor = competitorList[competitorCounter];
                                if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_PRIMARY)
                                {
                                    if (stationCompetitor.CompetitorStationID != record.IHeartCompetitor1ID)
                                    {
                                        //remove
                                        stationCompetitor.Remove();
                                        recordsRemoved = true;
                                    }
                                }
                                if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_SECONDARY)
                                {
                                    if (stationCompetitor.CompetitorStationID != record.IHeartCompetitor2ID)
                                    {
                                        //remove
                                        stationCompetitor.Remove();
                                        recordsRemoved = true;
                                    }
                                }
                                if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_RELEVANT)
                                {
                                    if (stationCompetitor.CompetitorStationID != record.IHeartCompetitor3ID)
                                    {
                                        //remove
                                        stationCompetitor.Remove();
                                        recordsRemoved = true;
                                    }
                                }
                            }

                            //reload if needed
                            if (recordsRemoved)
                            {
                                competitorList = CMM.StationCompetitor.MainList(cmmStation.StationID);
                            }

                            bool recordFound = false;
                            CMM.StationCompetitor addStationCompetitor = new StationCompetitor();

                            //only do if we have a record Competitor #1
                            if (record.IHeartCompetitor1ID > 0)
                            {
                                recordFound = false;

                                for (int competitorCounter = 0; competitorCounter < competitorList.Length; competitorCounter++)
                                {
                                    CMM.StationCompetitor stationCompetitor = competitorList[competitorCounter];

                                    if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_PRIMARY)
                                    {
                                        if (stationCompetitor.CompetitorStationID == record.IHeartCompetitor1ID)
                                        {
                                            recordFound = true;
                                        }
                                    }
                                }

                                if (!recordFound)
                                {
                                    hasChanges = true;
                                    addStationCompetitor = new StationCompetitor();
                                    addStationCompetitor.StationID = cmmStation.StationID;
                                    addStationCompetitor.CompetitorStationID = record.IHeartCompetitor1ID;
                                    addStationCompetitor.CompetitorType = CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_PRIMARY;
                                    addStationCompetitor.Add();
                                }
                            }

                            //only do if we have a record Competitor #2
                            if (record.IHeartCompetitor2ID > 0)
                            {
                                recordFound = false;

                                for (int competitorCounter = 0; competitorCounter < competitorList.Length; competitorCounter++)
                                {
                                    CMM.StationCompetitor stationCompetitor = competitorList[competitorCounter];

                                    if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_SECONDARY)
                                    {
                                        if (stationCompetitor.CompetitorStationID == record.IHeartCompetitor2ID)
                                        {
                                            recordFound = true;
                                        }
                                    }
                                }

                                if (!recordFound)
                                {
                                    hasChanges = true;
                                    addStationCompetitor = new StationCompetitor();
                                    addStationCompetitor.StationID = cmmStation.StationID;
                                    addStationCompetitor.CompetitorStationID = record.IHeartCompetitor2ID;
                                    addStationCompetitor.CompetitorType = CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_SECONDARY;
                                    addStationCompetitor.Add();
                                }
                            }
                            
                            //only do if we have a record Competitor #3
                            if (record.IHeartCompetitor3ID > 0)
                            {
                                recordFound = false;

                                for (int competitorCounter = 0; competitorCounter < competitorList.Length; competitorCounter++)
                                {
                                    CMM.StationCompetitor stationCompetitor = competitorList[competitorCounter];

                                    if (stationCompetitor.CompetitorType == CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_RELEVANT)
                                    {
                                        if (stationCompetitor.CompetitorStationID == record.IHeartCompetitor3ID)
                                        {
                                            recordFound = true;
                                        }
                                    }
                                }

                                if (!recordFound)
                                {
                                    hasChanges = true;
                                    addStationCompetitor = new StationCompetitor();
                                    addStationCompetitor.StationID = cmmStation.StationID;
                                    addStationCompetitor.CompetitorStationID = record.IHeartCompetitor3ID;
                                    addStationCompetitor.CompetitorType = CMM.StationCompetitorType.STATION_COMPETITOR_TYPE_RELEVANT;
                                    addStationCompetitor.Add();
                                }
                            }

                        }

                        //let's check nielsen market information
                        #region
                        CMM.Market cmmStationMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                        CMM.NielsenMarket stationNielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmStationMarket.NielsenMarketID);

                        bool nielsenMarketChange = false;
                        if (stationNielsenMarket.NielsenMarketID == 0)
                        {
                            nielsenMarketChange = true;
                            nielsenChangeLog += "<strong>Can't Find Nielsen Market For CMM Market:</strong>&nbsp;" + cmmStationMarket.MarketName + "<bR>";
                        }
                        else
                        {
                            if (stationNielsenMarket.NielsenMarketID > 0)
                            {
                                if (stationNielsenMarket.NielsenMarketCode != record.MarketCode)
                                {
                                    nielsenMarketChange = true;
                                    nielsenChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Market Code:</strong>&nbsp;" + cmmStationMarket.MarketName + ": " + stationNielsenMarket.NielsenMarketCode + " --> " + record.MarketCode + "<bR>";

                                    //update
                                    stationNielsenMarket.Update("NielsenMarketCode", record.MarketCode);

                                }
                                if (stationNielsenMarket.NielsenMarketRank != record.MarketRank)
                                {
                                    nielsenMarketChange = true;
                                    nielsenChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Market Rank:</strong>&nbsp;" + stationNielsenMarket.NielsenMarketName + ": " + stationNielsenMarket.NielsenMarketRank + " --> " + record.MarketRank + "<bR>";

                                    //update
                                    stationNielsenMarket.Update("NielsenMarketRank", record.MarketRank);
                                }
                                if (stationNielsenMarket.NielsenPPMDiaryTypeID != record.NielsenPPMDiaryTypeID)
                                {
                                    nielsenMarketChange = true;
                                    CMM.NielsenPPMDiaryType firstType = new NielsenPPMDiaryType(stationNielsenMarket.NielsenPPMDiaryTypeID);
                                    CMM.NielsenPPMDiaryType secondType = new NielsenPPMDiaryType(record.NielsenPPMDiaryTypeID);

                                    nielsenChangeLog += "&nbsp;&nbsp;&nbsp;<strong>Nielsen Market Type:</strong>&nbsp;" + stationNielsenMarket.NielsenMarketName + ": " + firstType.NielsenPPMDiaryTypeName + " --> " + secondType.NielsenPPMDiaryTypeName + "<bR>";

                                    //update
                                    stationNielsenMarket.Update("NielsenPPMDiaryTypeID", record.NielsenPPMDiaryTypeID);
                                }
                            }
                            //if there were changes, then reolad the list to get new changes in the list
                            if (nielsenMarketChange)
                            {
                                nielsenMarketList = CMM.NielsenMarket.List();
                            }
                        }
                        #endregion


                        //
                        if (currentMarketID != record.CMMMarketID)
                        {
                            if (stationNielsenMarket.NielsenMarketID > 0)
                            {
                                stationNielsenMarket.Update("MarketBlackComp12Plus", record.MarketBlackComp12Plus);
                                stationNielsenMarket.Update("MarketHispanicComp12Plus", record.MarketHispanicComp12Plus);
                                stationNielsenMarket.Update("NielsenRatingsLastUpdated", "getdate()");
                            }
                        }
                        currentMarketID = record.CMMMarketID;


                        if (hasChanges)
                        {
                            changeLog += "<hr>";
                            changeLog += "<strong>" + cmmStation.StationName + "</strong><br>";
                            changeLog += stationChangeLog;
                        }

                    }
                    
                }

               
                //update last run date
                DaveVersion.UpdateLastRunDate();

                string finalChangeLog = changeLog;

                if (!string.IsNullOrEmpty(nielsenChangeLog))
                {
                    finalChangeLog += "<hr>";
                    finalChangeLog += "<strong>Nielsen Market Changes</strong><hr>";
                    finalChangeLog += nielsenChangeLog;
                }
                CMM.Email email = new CMM.Email(Email.INTRANET, 248);
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", Functions.CurrentUser());
                email.Message = Functions.cmm_replace(email.Message, "[CHANGE_LOG]", finalChangeLog);

                email.EmailRequestID = 196;
                email.Send();
            }

            /**************************************************************************************************************/


            /**************************************************************************************************************/
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-add-record");
                    data.AddParam("@MarketCode", this.MarketCode);
                    data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                    data.AddParam("@MarketRank", this.MarketRank);
                    data.AddParam("@MarketName", this.MarketName);
                    data.AddParam("@MarketType", this.MarketType);
                    data.AddParam("@StationName", this.StationName);
                    data.AddParam("@OwnerName", this.OwnerName);
                    data.AddParam("@IHeartProgrammingTypeName", this.IHeartProgrammingTypeName);
                    data.AddParam("@FormatName", this.FormatName);
                    data.AddParam("@StationShortName", this.StationShortName);
                    data.AddParam("@IHeartCompetitor1", this.IHeartCompetitor1);
                    data.AddParam("@IHeartCompetitor2", this.IHeartCompetitor2);
                    data.AddParam("@IHeartCompetitor3", this.IHeartCompetitor3);
                    data.AddParam("@RemoveFromAnalysis", Functions.CBoolToNumber(this.RemoveFromAnalysis));
                    data.AddParam("@MarketBlackComp12Plus", this.MarketBlackComp12Plus);
                    data.AddParam("@MarketHispanicComp12Plus", this.MarketHispanicComp12Plus);
                    data.AddParam("@StationBlackAQHPercent1849", this.StationBlackAQHPercent1849);
                    data.AddParam("@StationHispanicAQHPercent1849", this.StationHispanicAQHPercent1849);
                    data.AddParam("@StationOtherAQHPercent1849", this.StationOtherAQHPercent1849);
                    data.Execute();
                }
                catch (Exception)
                {

                }
                finally
                {
                    data.Dispose();
                }

            }
            public static DaveVersion[] List()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                LatestStationUpdate.DaveVersion[] theList = null;
                int counter = 0;
                string localFunction = "LatestStationUpdate.DaveVersionList";

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-list");
                    dt = data.GetData(true, localFunction);
                    theList = new LatestStationUpdate.DaveVersion[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new LatestStationUpdate.DaveVersion();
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
            /**************************************************************************************************************/
            /**************************************************************************************************************/


            /*******************************************************************************/
            public static string LastUpdateDate()
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(305);

                string returnValue = Functions.cmm_date(globalSettings.GlobalSettingValue);
                if (string.IsNullOrEmpty(returnValue))
                {
                    returnValue = "N/A";
                }

                return returnValue;
            }

            public static void UpdateLastRunDate()
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(305);
                globalSettings.Update("GlobalSettingValue", "getdate()");

                //update the email date as well so it's blank
                UpdateLastEmailDate("");
            }

            public static string LastUpdateEmailDate()
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(364);

                string returnValue = Functions.cmm_date(globalSettings.GlobalSettingValue);
                

                return returnValue;
            }
            public static void UpdateLastEmailDate(string updateTime = "getdate()")
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(364);
                globalSettings.Update("GlobalSettingValue", updateTime);
            }
            /*******************************************************************************/

            /*******************************************************************************/
            public static void SendEmailWarningCheck()
            {
                string lastUpdated = LastUpdateDate();
                string lastEmailDate = LastUpdateEmailDate();
                string today = Functions.Today();
                int numDays = Functions.cmm_cint(GlobalSettings.GetValue(365));
                bool sendEmail = false;

                int dateDiff = Functions.cmm_dateDiff(today, lastUpdated, "d");

                //if it's been over two weeks, then let's check # days of emails
                if (dateDiff >= numDays)
                {
                    if (string.IsNullOrEmpty(lastEmailDate))
                    {
                        sendEmail = true;
                    }
                    else
                    {
                        int emailDateDiff = Functions.cmm_dateDiff(today, lastEmailDate, "d");
                        if (emailDateDiff >= 2)
                        {
                            sendEmail = true;
                        }
                    }
                }

                //if we want to send email
                if (sendEmail)
                {
                    SendEmailWarning(lastUpdated, dateDiff);
                }
            }

            public static void SendEmailWarning(string lastUpdated, int dateDiff)
            {
                CMM.Email email = new Email(Email.INTRANET, 313);
                email.EmailRequestID = 198;

                email.Message = Functions.cmm_replace(email.Message, "[UPLOAD_DATE]", lastUpdated);
                email.Message = Functions.cmm_replace(email.Message, "[NUM_DAYS]", dateDiff);
                email.Send();

                UpdateLastEmailDate();
            }

            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadMarketList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-market-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "MarketName");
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
            public static int GetBadMarketCount()
            {
                string[] theList = GetBadMarketList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadStationList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-station-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetBadStationCount()
            {
                string[] theList = GetBadStationList();
                return theList.Length;

            }
            /*******************************************************************************/



            /*******************************************************************************/
            public static string[] GetBadFormatList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadFormatList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-format-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "FormatName");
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
            public static int GetBadFormatCount()
            {
                string[] theList = GetBadFormatList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadOwnerList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadOwnerList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-owner-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "OwnerName");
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
            public static int GetBadOwnerCount()
            {
                string[] theList = GetBadOwnerList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadCompetitor1List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadCompetitor1List()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-competitor-station1-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetBadCompetitor1Count()
            {
                string[] theList = GetBadCompetitor1List();
                return theList.Length;

            }

            public static string[] GetValidCompetitor1ListCounter()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetValidCompetitor1ListCounter()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-valid-competitor-station1-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetHasCompetitorsCounter()
            {
                string[] theList = GetValidCompetitor1ListCounter();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadCompetitor2List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadCompetitor2List()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-competitor-station2-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetBadCompetitor2Count()
            {
                string[] theList = GetBadCompetitor2List();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadCompetitor3List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadCompetitor3List()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-competitor-station3-list");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "StationName");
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
            public static int GetBadCompetitor3Count()
            {
                string[] theList = GetBadCompetitor3List();
                return theList.Length;

            }

            /*******************************************************************************/
            public static string[] GetBadMarketTypetList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadMarketTypetList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-market-type");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "MarketType");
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
            public static int GetBadMarketTypeCount()
            {
                string[] theList = GetBadMarketTypetList();
                return theList.Length;

            }
            /*******************************************************************************/


            /*******************************************************************************/
            public static string[] GetBadProgrammingTypeList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string[] theList = null;
                string localFunction = "LatestStationUpdate.DaveVersion.GetBadProgrammingTypetList()";

                int counter = 0;

                try
                {

                    data.StoredProcedure = "LatestStationUpdateDave_Process";
                    data.AddParam("@Type", "latest-station-update-dave-bad-programming-type");
                    dt = data.GetData(true, localFunction);
                    theList = new string[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeName");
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
            public static int GetBadProgrammingTypeCount()
            {
                string[] theList = GetBadProgrammingTypeList();
                return theList.Length;

            }
            /*******************************************************************************/


            public static void DionTempOwner()

            {
                string[] ownerList = DaveVersion.GetBadOwnerList();

                for (int counter = 0; counter < ownerList.Length; counter++)
                {
                    string ownerName = ownerList[counter];

                    CMM.Owner newOwner = new CMM.Owner();
                    newOwner.OwnerName = ownerName;
                    newOwner.Add(false);

                }

                DaveVersion.ProcessTable();
            }
            public static void DionTempStations()

            {
                string[] stationList = DaveVersion.GetBadStationList();

                for (int counter = 0; counter < stationList.Length; counter++)
                {
                    string stationName = stationList[counter];

                    CMM.Station newStation = new CMM.Station();
                    newStation.StationName = stationName;
                    newStation.Add(false);

                }
            }
        }

    }
}

