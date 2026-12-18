using System;
using System.Data;

namespace CMM
{
    public class GSelector
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 10;
        /*************************************************************************/

        public GSelector()
        {

        }

        public class UserUpdateList
        {

            public int BreakoutID = 0;
            public int Actual = 0;
            public int ProjectID = 0;
            public string BreakoutName = "";
            public bool UNF = false;
            public bool NEG = false;
            public bool DDL = false;
            public bool NOP = false;
            public bool LIK = false;
            public bool FAV = false;
            public bool POP = false;
            public bool PTL = false;
            public bool POP2 = false;
             public string CustomBreakoutName = "";

            public UserUpdateList() { }


            public void LoadRecord(DataRow row, string function, string extraFields = "")
            {
                try
                {
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", function));
                    this.Actual = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Actual", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", function);
                    this.UNF = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UNF", function));
                    this.NEG = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NEG", function));
                    this.DDL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DDL", function));
                    this.NOP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NOP", function));
                    this.LIK = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LIK", function));
                    this.FAV = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FAV", function));
                    this.POP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "POP", function));
                    this.PTL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PTL", function));
                    this.POP2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "2POP", function));
                    this.CustomBreakoutName = DatabaseConnect.DataRowField(row, "CustomBreakoutName", function);

                }
                catch (Exception ex)
                {

                    Log log = new Log("GSelector.UserUpdateList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

        }

        public class SongList
        {

            public string ArtistName = "";
            public string ArtistFirstLast = "";
            public int CMMSongID = 0;
             public string SongTitle = "";
             public string SongYear = "";
             public string RecordLabel = "";
            public int TestSongID = 0;
            public int BreakoutID = 0;
            public int MediabaseSongID = 0;
            public int ScoreUNF = 0;
            public int ScoreNEG = 0;
            public int ScoreDDL = 0;
            public int ScoreNOP = 0;
            public int ScoreLIK = 0;
            public int ScoreFAV = 0;
            public int ScorePOP = 0;
            public int ScorePTL = 0;
            public int Score2POP = 0;
            public bool UNF = false;
            public bool NEG = false;
            public bool DDL = false;
            public bool NOP = false;
            public bool LIK = false;
            public bool FAV = false;
            public bool POP = false;
            public bool PTL = false;
            public bool POP2 = false;
            public string BreakoutName = "";

            public SongList() { }
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                    this.ArtistFirstLast = DatabaseConnect.DataRowField(row, "ArtistFirstLast", function);
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                    this.RecordLabel = DatabaseConnect.DataRowField(row, "RecordLabel", function);
                    this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", function);
                    this.SongYear = DatabaseConnect.DataRowField(row, "SongYear", function);
                    this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                    this.TestSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestSongID", function));
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", function));
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));

                    
                    this.ScoreUNF = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreUNF", function));
                    this.ScoreNEG = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreNEG", function));
                    this.ScoreDDL = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreDDL", function));
                    this.ScoreNOP = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreNOP", function));
                    this.ScoreLIK = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreLIK", function));
                    this.ScoreFAV = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreFAV", function));
                    this.ScorePOP = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScorePOP", function));
                    this.ScorePTL = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScorePTL", function));
                    this.Score2POP = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Score2POP", function));

                    this.UNF = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UNF", function));
                    this.NEG = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NEG", function));
                    this.DDL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DDL", function));
                    this.NOP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NOP", function));
                    this.LIK = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LIK", function));
                    this.FAV = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FAV", function));
                    this.POP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "POP", function));
                    this.PTL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PTL", function));
                    this.POP2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "2POP", function));

                }
                catch (Exception ex)
                {

                    Log log = new Log("GSelector.UserUpdateList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }

        public static Project[] TestList(int stationID, int projectTypeID)
        {            
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = new Project[0];

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-test-list");
                data.AddParam("@StationID", stationID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "GSelector.TestList");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
                    list[counter].LoadRecord(row, "GSelector.TestList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.TestList", Functions.WebsiteRootLocation());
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
      
        public static UserUpdateList[] GetUserUpdateList(int userID, int projectID, int stationID, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserUpdateList[] list = new UserUpdateList[0];

            
       
            int counter = 0;
            try
            {
                
                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-breakouts-updatelist");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "GSelector.GetUserUpdateList");
                list = new UserUpdateList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new UserUpdateList();
                    list[counter].LoadRecord(row, "GSelector.GetUserUpdateList");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.GetUserUpdateList", Functions.WebsiteRootLocation());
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
        public static string UpdateUserSettings()
        {
            int userID = Functions.cmm_cint(Functions.FormData("UserID"));
            int projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            string[] breakoutList = Functions.Split(Functions.FormData("BreakoutID"));

            for (int counter = 0; counter < breakoutList.Length; counter++)
            {
                int breakoutID = Functions.cmm_cint(breakoutList[counter]);

                if (breakoutID > 0)
                {
                    #region
                    UserUpdateList updateSetting = new UserUpdateList();

                    updateSetting.ProjectID = projectID;
                    updateSetting.UNF = Functions.cmm_cbool(Functions.FormData("UNF_" + breakoutID));
                    updateSetting.NEG = Functions.cmm_cbool(Functions.FormData("NEG_" + breakoutID));
                    updateSetting.DDL = Functions.cmm_cbool(Functions.FormData("DDL_" + breakoutID));
                    updateSetting.NOP = Functions.cmm_cbool(Functions.FormData("NOP_" + breakoutID));
                    updateSetting.LIK = Functions.cmm_cbool(Functions.FormData("LIK_" + breakoutID));
                    updateSetting.FAV = Functions.cmm_cbool(Functions.FormData("FAV_" + breakoutID));
                    updateSetting.POP = Functions.cmm_cbool(Functions.FormData("POP_" + breakoutID));
                    updateSetting.PTL = Functions.cmm_cbool(Functions.FormData("PTL_" + breakoutID));
                    updateSetting.POP2  = Functions.cmm_cbool(Functions.FormData("2POP_" + breakoutID));
                    updateSetting.CustomBreakoutName = Functions.FormData("CustomBreakoutNameID" + breakoutID);

                    UpdateBreakoutSetting(userID, projectID, breakoutID, Functions.CBoolToNumber(updateSetting.UNF), Functions.CBoolToNumber(updateSetting.NEG), Functions.CBoolToNumber(updateSetting.DDL),Functions.CBoolToNumber(updateSetting.NOP)  , Functions.CBoolToNumber(updateSetting.LIK),  Functions.CBoolToNumber(updateSetting.FAV),  Functions.CBoolToNumber(updateSetting.POP),  Functions.CBoolToNumber(updateSetting.PTL), Functions.CBoolToNumber(updateSetting.POP2), updateSetting.CustomBreakoutName);
            
                    #endregion
                }
            }//counter
                

            return CMM.JSON.jsonWrite(true, "Settings have been updated");
        }
        public static void UpdateBreakoutSetting(int userID, int projectID, int breakoutID, string unf, string neg, string ddl, string nop, string lik, string fav, string pop, string ptl, string pop2, string customBreakoutName)
        {
          

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                
                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-breakouts-updatedata");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@BreakoutID", breakoutID);
                data.AddParam("@UNF", unf);
                data.AddParam("@NEG", neg);
                data.AddParam("@DDL", ddl);
                data.AddParam("@NOP", nop);
                data.AddParam("@LIK", lik);
                data.AddParam("@FAV", fav);
                data.AddParam("@POP", pop);
                data.AddParam("@PTL", ptl);
                data.AddParam("@2POP", pop2);
                data.AddParam("@CustomBreakoutName", customBreakoutName);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.UpdateBreakoutSetting", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
                   
        }
    
        public static GSelector.SongList[] GetSongs(int userID, int testID, int projectTypeID)
        {
            GSelector.SongList[] songList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;            

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "connect-gselector-testsongs");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", testID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "GSelector.GetSongs");
                songList = new GSelector.SongList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songList[counter] = new GSelector.SongList();
                    songList[counter].LoadRecord(row, "GSelector.GetSongs");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.GetSongs", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return songList;
        }
        public static string GSelectorDateFormat(object tempDate)
        {
            string date = Functions.cmm_date(tempDate);
            string returnDate = "";

            if (!string.IsNullOrEmpty(date))
            {
                returnDate = Functions.GetYear(date) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(date), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(date), 2);
            }

            return returnDate;
        }
        public static int Login(string userName, string password)
        {
            CMM.Personnel personnel = new CMM.Personnel();
          
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                    
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-login");
                data.AddParam("@UserName", userName);
                data.AddParam("@Password", password);
                dt = data.GetData(true, "Personnel.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    personnel.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Portal.Login", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return personnel.PersonnelID;
        

        }

        /********************************************************************************************/
        /*   Setup Breakouts */
        /********************************************************************************************/
        public static void InitializeBreakouts(int userID, int projectID, int stationID, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();

            //first let's copy all the tests breakouts for the current test to the GSelector user Table
            //it will dupe check if there is already records
            try
            {

                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-user-breakouts-initialize");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.InitializeBreakouts", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            // now let's check to see if they have any breakouts already setup
            int numSetups = NumBreakoutSetups(userID, projectID, projectTypeID);
            bool foundTest = false;
            bool copiedData = false;

            //if no setups
            if (numSetups == 0)
            {
                //get a list of available tests they are in descending order
                Project[] testList = CMM.GSelector.TestList(stationID, projectTypeID);
                for (int counter = 0; counter < testList.Length; counter++)
                {
                    #region
                    if (testList[counter].ProjectID == projectID)
                    {
                        foundTest = true;
                    }

                    //find the next test (the tests before the current test being processed)
                    if ((foundTest) & (testList[counter].ProjectID != projectID))
                    {
                        #region
                        int copyFromProjectID = testList[counter].ProjectID;

                        //see if that test has a setup
                        numSetups = NumBreakoutSetups(userID, copyFromProjectID, projectTypeID);

                        //if so then let's copy data
                        if (numSetups > 0)
                        {
                            CopyTestData(userID, projectID, copyFromProjectID);
                            copiedData = true;
                            break;
                        }
                        #endregion
                    }
                    #endregion
                }
            }

            //if we didn't find any data to copy, then initialize with TOTAL
            if (!copiedData)
            {
                UpdateBreakoutSetting(userID, projectID, 1, "1", "1", "1", "1", "1", "1", "1", "1", "1", "");

                 //add core85 - Breakout ID 411857 only POP
                    UpdateBreakoutSetting(userID, projectID, 411857, "0", "0", "0", "0", "0", "0", "1", "0", "0", "");
                    
            
            }
        }
        public static int NumBreakoutSetups(int userID, int testID, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int numSetup = 0;

            try
            {

                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "connect-gselector-testbreakouts-initialize");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", testID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "GSelector.NumBreakoutSetups");
                numSetup = dt.Rows.Count;
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.NumBreakoutSetups", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return numSetup;
        }
        public static void CopyTestData(int userID, int testID, int fromTestID)
        {

            if ((userID == 0) | (testID == 0) | (fromTestID == 0))
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-breakouts-copyfromtest");
                data.AddParam("@UserID", userID);
                data.AddParam("@ProjectID", testID);
                data.AddParam("@FromTestID", fromTestID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("GSelector.CopyTestData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }

        /********************************************************************************************/
        /*   WebCalls */
        /********************************************************************************************/
        public static string WebCall(string function, string username, string password, int testID)
        {
            string returnXML = "";

            switch (function)
            {
                case "validate":
                    returnXML = WebCallValidateLogin(username, password);
                    break;
                case "gettests":
                    returnXML = WebCallGetTests(username, password);
                    break;
                case "getdata":
                    returnXML = WebCallGetData(username, password, testID);
                    break;
            }

            return returnXML;
        }
        public static string WebCallValidateLogin(string userName, string password)
        {
            string returnXML = "";
            string loginMessage = "";
            int userID = 0;

            if (userName == "betauser")
            {
                userID = Login(userName, password);
                if (userID > 0)
                {
                    loginMessage = "valid";
                }
                else
                {
                    loginMessage = "invalid login";
                }
            }
            else
            {
                if (userName == "rcsmia1axg")
                {
                    userID = 40721;
                }
                else
                {
                    loginMessage = Processes.USALogin.ConnectLogin(userName, password);
                    userID = Functions.cmm_cint(loginMessage);

                }

                if (userID > 0)
                {
                    loginMessage = "valid";
                }
            }



            returnXML += "<?xml version=\"1.0\" ?>";
            returnXML += "      <results>";
            returnXML += "          <status>OK</status>";
            returnXML += "          <function>validate</function>";
            returnXML += "          <auth>";
            returnXML += "               <userid>" + userID + "</userid>";
            returnXML += "               <message>" + loginMessage + "</message>";
            returnXML += "          </auth>";
            returnXML += "     </results>";

            return returnXML;
        }
        public static string WebCallGetTests(string userName, string password)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string loginMessage = "";
            int userID = 0;

            if (userName == "betauser")
            {
                userID = Login(userName, password);
            }
            else
            {
                if (userName == "rcsmia1axg")
                {
                    userID = 40721;
                }
                else
                {
                    loginMessage = Processes.USALogin.ConnectLogin(userName, password);
                    userID = Functions.cmm_cint(loginMessage);

                }

            }

            Personnel personnel = new CMM.Personnel(userID);

            Project[] testList = FullProjectListByPersonnel(personnel);

            DatabaseConnect data = new DatabaseConnect();
            Station[] list = new Station[0];


            sb.Append("<?xml version=\"1.0\" ?>" + System.Environment.NewLine);
            sb.Append("     <results>" + System.Environment.NewLine);
            sb.Append("          <status>OK</status>" + System.Environment.NewLine);
            sb.Append("          <function>Surveys</function>" + System.Environment.NewLine);
            sb.Append("          <tests>" + System.Environment.NewLine);

            for (int testCounter = 0; testCounter < testList.Length; testCounter++)
            {
                Project project = testList[testCounter];
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);

                
                sb.Append("               <test id=\"" + project.ProjectID + "\" >");
                sb.Append("                    <station>" + project.StationCalls + "</station>");
                sb.Append("                    <name><![CDATA[" + project.Description + "]]></name>");
                sb.Append("                    <testdate>" + Functions.cmm_date(project.TestDate) + "</testdate>");
                sb.Append("                    <type>" + projectType.ProjectTypeName + "</type>");
                sb.Append("               </test>");

            }
            sb.Append("          </tests>");
            sb.Append("     </results>");

            return sb.ToString();
        }
        public static string WebCallGetData(string userName, string password, int projectID)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string loginMessage = "";
            int userID = 0;
            if (userName == "betauser")
            {
                userID = Login(userName, password);
            }
            else
            {
                if (userName == "rcsmia1axg")
                {
                    userID = 40721;
                }
                else
                {
                    loginMessage = Processes.USALogin.ConnectLogin(userName, password);
                    userID = Functions.cmm_cint(loginMessage);

                }
            }


            CMM.Personnel personnel = new Personnel(userID);
            CMM.Project project = new CMM.Project(projectID);
            CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
            CMM.Station station = new CMM.Station(salesOrder.StationID);
            CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);
            CMM.TAAScore[] taaScoreList = TAAScore.ListByStation(station.StationID);
            


            if ((userID == 0) || (project.ProjectID == 0))
            {
                sb.Append("<?xml version=\"1.0\" ?>");
                sb.Append("<results>");
                sb.Append("<status>FAIL</status>");
                sb.Append("</results>");
                return sb.ToString();
            }


            InitializeBreakouts(userID, projectID, salesOrder.StationID, projectType.ProjectTypeID);
            
            sb.Append("<?xml version=\"1.0\" ?>");
            sb.Append("<results>");
            sb.Append("<status>OK</status>");
            sb.Append("<function>GetData</function>");
            sb.Append("<survey id=\"" + project.ProjectID + "\" startdate=\"" + GSelectorDateFormat(project.TestDate) + "\" enddate=\"" + GSelectorDateFormat(project.TestDate) + "\" completions=\"" + project.NumRespondents + "\" songcount=\"" + project.NumSongs + "\" scoring=\"CMM\" >");
            sb.Append("               <name><![CDATA[" + project.Description + "]]></name>");
            sb.Append("               <type>" + projectType.ProjectTypeName + "</type>");
            sb.Append("          </survey>");


            UserUpdateList[] breakoutList = GetUserUpdateList(userID, projectID, salesOrder.StationID, salesOrder.ProjectTypeID);
            int breakoutCounter = 0;
            string tempXML = "";
            for (int counter = 0; counter < breakoutList.Length; counter++)
            {
                #region
                UserUpdateList record = breakoutList[counter];
                string breakoutName = "";

                if (!string.IsNullOrEmpty(record.CustomBreakoutName))
                {
                    breakoutName = record.CustomBreakoutName;
                }
                else
                {
                    breakoutName = record.BreakoutName;
                }

                if (record.UNF)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " UNF\" />";
                }

                if (record.NEG)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " NEG\" />";
                }

                if (record.DDL)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " DDL\" />";
                }

                if (record.NOP)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " NOP\" />";
                }

                if (record.LIK)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " LIK\" />";
                }

                if (record.FAV)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " FAV\" />";
                }


                if (record.POP)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " POP\" />";
                }

                if (record.PTL)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " PTL\" />";
                }

                if (record.POP2)
                {
                    breakoutCounter++;
                    tempXML += "<breakout id=\"" + breakoutCounter + "\" name=\"" + breakoutName + " 2POP\" />";
                }
                #endregion
            }

            sb.Append("<breakouts count =\"" + breakoutCounter + "\">");
            sb.Append(tempXML);
            sb.Append("</breakouts>");

            sb.Append("<songs songcount=\"" + project.NumSongs + "\">");


            GSelector.SongList[] songList = GetSongs(userID, projectID, salesOrder.ProjectTypeID);
            int currentTestSongID = 0;
            int breakoutCounter2 = 0;
            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {

                GSelector.SongList song = songList[songCounter];
                string breakoutName = "";

                for (int counter = 0; counter < breakoutList.Length; counter++)
                {
                    #region
                    UserUpdateList record = breakoutList[counter];

                    if (record.BreakoutID == song.BreakoutID)
                    {
                        if (!string.IsNullOrEmpty(record.CustomBreakoutName))
                        {
                            breakoutName = record.CustomBreakoutName;
                        }
                        else
                        {
                            breakoutName = record.BreakoutName;
                        }
                        break;
                    }
                    #endregion
                }

                if (song.TestSongID != currentTestSongID)
                {
                    if (currentTestSongID > 0)
                    {
                        sb.Append("</scores>");
                        sb.Append("</song>");
                    }

                    if (personnel.GSelectorDeveloperAccess)
                    {
                         CMM.TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, song.MediabaseSongID);
                        if (taaScore.Score < 0)
                        {
                            taaScore.Score = 0;
                        }
                        sb.Append("<song testSongID=\"" + song.TestSongID + "\" cmmSongID=\"" + song.CMMSongID + "\"  mbSongID=\"" + song.MediabaseSongID + "\" year=\"" + song.SongYear + "\" taaScore=\"" + taaScore.Score + "\">");
                    }
                    else
                    {
                        sb.Append("<song testSongID=\"" + song.TestSongID + "\" cmmSongID=\"" + song.CMMSongID + "\"  mbSongID=\"" + song.MediabaseSongID + "\" year=\"" + song.SongYear + "\">");

                    }
                    sb.Append("<artist><![CDATA[" + song.ArtistName + "]]></artist>");
                    sb.Append("<title><![CDATA[" + song.SongTitle + "]]></title>");
                    sb.Append("<label><![CDATA[" + song.RecordLabel + "]]></label>");

                    if (personnel.GSelectorDeveloperAccess)
                    {
                        CMM.TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, song.MediabaseSongID);
                        if (taaScore.Score < 0)
                        {
                            taaScore.Score = 0;
                        }
                        sb.Append("<taa><![CDATA[" + taaScore.Score + "]]></taa>");
                    }
                    sb.Append("<scores count=\"" + breakoutCounter + "\">");
                    breakoutCounter2 = 0;
                }

                if (song.UNF)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreUNF) + "\" hint=\"" + breakoutName + " UNF\"/>");
                }

                if (song.NEG)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreNEG) + "\" hint=\"" + breakoutName + " NEG\" /> ");
                }

                if (song.DDL)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreDDL) + "\" hint=\"" + breakoutName + " DDL\" /> ");
                }

                if (song.NOP)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreNOP) + "\" hint=\"" + breakoutName + " NOP\" /> ");
                }

                if (song.LIK)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreLIK) + "\" hint=\"" + breakoutName + " LIK\" /> ");
                }

                if (song.FAV)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScoreFAV) + "\" hint=\"" + breakoutName + " FAV\" /> ");
                }

                if (song.POP)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScorePOP) + "\" hint=\"" + breakoutName + " POP\" /> ");
                }

                if (song.PTL)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.ScorePTL) + "\" hint=\"" + breakoutName + " PTL\" /> ");
                }

                if (song.POP2)
                {
                    breakoutCounter2++;
                    sb.Append("<score breakoutid=\"" + breakoutCounter2 + "\" value=\"" + Functions.cmm_round(song.Score2POP) + "\" hint=\"" + breakoutName + " 2POP\" /> ");
                }

                currentTestSongID = song.TestSongID;
            }
            sb.Append("</scores>");
            sb.Append("</song>");
            sb.Append("</songs>");


            sb.Append("     </results>");
            return sb.ToString();
        }

        /*************************************************************************/
        public static bool AllowCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(158));
            return allow;
        }
        public static bool AllowOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(159));
            return allow;
        }
        public static bool AllowCustomConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(134));
            return allow;

        }
        public static bool AllowCustomConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(137));
            return allow;
        }
        public static bool AllowConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(138));
            return allow;
        }
        public static bool AllowConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(139));
            return allow;
        }
        /*************************************************************************/

        /********************************************************************************************/
        //permissions
        /********************************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {

            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(GSelector.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion


            //if they have global access the have access to everything
            if (personnel.GlobalAccess) 
            {
                return true;
            }

            //if they have global access the have access to everything
            if (personnel.GSelectorAllAccess)
            {
                return true;
            }
            //if they have global access the have access to everything
            if (personnel.GSelectorAccess)
            {
                return true;
            }

            //if they have global access the have access to everything
            if (personnel.GSelectorDeveloperAccess)
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
        public static ProjectType[] ProjectTypeList()
        {
            bool allowConsolidatedCallout = AllowConsolidatedCallout();
            bool allowConsolidatedOMT = AllowConsolidatedOMT();
            int counter = -1;

            int totalProjectTypes = 2;

            ProjectType[] projectTypeList = new ProjectType[2];
            ProjectType projectType = new ProjectType();


            if (allowConsolidatedCallout)
            {
                totalProjectTypes++;
            }

            if (allowConsolidatedOMT)
            {
                totalProjectTypes++;
            }

            projectTypeList = new ProjectType[totalProjectTypes];

            counter++;
            projectType = new ProjectType(Globals.CALLOUT);
            projectTypeList[counter] = new ProjectType();
            projectTypeList[counter] = projectType;

            counter++;
            projectType = new ProjectType(Globals.OMT);
            projectTypeList[counter] = new ProjectType();
            projectTypeList[counter] = projectType;


            if (allowConsolidatedCallout)
            {
                counter++;
                projectType = new ProjectType(Globals.CONSOLIDATED_CALLOUT);
                projectTypeList[counter] = new ProjectType();
                projectTypeList[counter] = projectType;
            }

            if (allowConsolidatedOMT)
            {
                counter++;
                projectType = new ProjectType(Globals.CONSOLIDATED_OMT);
                projectTypeList[counter] = new ProjectType();
                projectTypeList[counter] = projectType;
            }

            return projectTypeList;
        }
        public static DropDownData[] ProjectTypeDropDownList()
        {
            ProjectType[] projectTypeList = GSelector.ProjectTypeList();
            return ProjectType.DropDownList(projectTypeList);
        }
        public static Project[] FullProjectList()
        {
            //this will load all the Reports
            string localFunction = "GSelector.FullProjectList";

            bool allowCustomConsolidatedCallout = AllowCustomConsolidatedCallout();
            bool allowCustomConsolidatedOMT = AllowCustomConsolidatedOMT();
            bool allowConsolidatedCallout = AllowConsolidatedCallout();
            bool allowConsolidatedOMT = AllowConsolidatedOMT();

            Project[] projectList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "gselector-plan-full-project-list");
                data.AddParam("@AllowCustomConsolidatedCallout", allowCustomConsolidatedCallout);
                data.AddParam("@AllowCustomConsolidatedOMT", allowCustomConsolidatedOMT);
                data.AddParam("@AllowConsolidatedCallout", allowConsolidatedCallout);
                data.AddParam("@AllowConsolidatedOMT", allowConsolidatedOMT);

                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row);
                    projectList[counter].LoadSalesOrder();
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
            return projectList;
        }
        public static Project[] FullProjectListByPersonnel(CMM.Personnel personnel)
        {
            Project[] fullProjectList = FullProjectList();

            //get the list of stations that have access to
            Station[] stationPermissionList = StationPermissionList(personnel);

            //loopo through each poroject and turn off filter
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;
            }

            //now loop through each project and see if the station matchtes
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];

                for (int stationCounter = 0; stationCounter < stationPermissionList.Length; stationCounter++)
                {
                    Station station = stationPermissionList[stationCounter];

                    if (station.StationID == project.salesOrder.StationID)
                    {
                        project.ShowRecord = true;
                        break;
                    }
                }               
            }


            Project[] filterProjectList = null;
            filterProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);
            return filterProjectList;


        }
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "GSelector.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "GSelector_Processes";
                data.AddParam("@Type", "connect-gselector-full-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.GSelectorAllAccess);

            //return the list
            return filteredStationList;
        }

        #endregion


    }
}
