using System;
using System.Data;
using System.IO;
namespace CMM
{
    public class TalentGPS
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 34;
        /*************************************************************************/

        #region

        private int MasterTableID = 131;        

        public int TalentGpsID = 0;
        public int StationID = 0;       
        public int ProjectID = 0;

         public string Name = "";
         public string Email = "";
         public string EVPName = "";
         public string SVPPName = "";
         public string RegionalSVPP = "";
        public string BrandCoordinator = "";
         public string DivisionPresident = "";

         public string TalentCoach = "";
         public string NamesToIncludeWithProject = "";

         public string TestingDayPart = "";
         public string TestingShowName = "";
         public string Concerns = "";
         public string ProjectGoals = "";
         public string Notes = "";
         public string DateSubmitted = "";
         public string SubmittedBy = "";
        public int SubmittedByPersonnelID = 0;
         public string DateAdded = "";
         public string DateProcessed = "";
        public string AddedBy = "";
         public string TestingDayPartOther = "";
        public bool DemoTest = false; //7.12.21 - so they can do testing and it doesnt send to everyone
        

         public string StationFeatures = "";
         public string StationPersonalities = "";
        

         public string ScreenSpecialNotes = "";

        public string OnAirCurrentForm = "";
         public string ChangesToShow = "";

        public string ListenerProfileFilename = ""; //2.23.18

         public string SocialMediaAccountsTwitter = "";
         public string SocialMediaAccountsFacebook = "";
         public string SocialMediaAccountsInstagram = "";

         public string SocialMediaAccountUsers = "";
        public bool SocialMediaConfirmBusinessAccount = false; //4.28.19

        public bool ConcernPotentialGapBetweenMusicAndShow = false; //4.28.19

        public bool AnyCommercialFreeBlocks = false; //1.13.2020
        public string AnyCommercialFreeBlocksTime = ""; //1.13.2020


        public TalentGPS()
        {

        }
        public TalentGPS(int talentGpsID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentGPS()";

            try
            {
                
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-information");
                data.AddParam("@TalentGpsID", talentGpsID);
                dt = data.GetData(true, "TalentGPS()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("TalentGPS", Functions.WebsiteRootLocation());
                log.AddNote("TalentGpsID", talentGpsID);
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
        public static TalentGPS FindActive(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentGPS talentGPS= new TalentGPS();
            string localFunction = "TalentGPS.FindActive()";

            try
            {
                
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-find");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "TalentGPS.Find()");

                foreach (DataRow row in dt.Rows)
                {
                    talentGPS.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("TalentGPS", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return talentGPS;
        }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.TalentGpsID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentGpsID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                this.EVPName = DatabaseConnect.DataRowField(row, "EVPName", function);
                this.SVPPName = DatabaseConnect.DataRowField(row, "SVPPName");
                this.RegionalSVPP = DatabaseConnect.DataRowField(row, "RegionalSVPP", function);
                this.DivisionPresident = DatabaseConnect.DataRowField(row, "DivisionPresident", function);
                this.BrandCoordinator = DatabaseConnect.DataRowField(row, "BrandCoordinator", function);
                this.TalentCoach = DatabaseConnect.DataRowField(row, "TalentCoach", function);
                this.NamesToIncludeWithProject = DatabaseConnect.DataRowField(row, "NamesToIncludeWithProject", function); ;
                this.TestingDayPart = DatabaseConnect.DataRowField(row, "TestingDayPart", function);
                this.TestingShowName = DatabaseConnect.DataRowField(row, "TestingShowName", function);
              //  this.CurrentContesting = DatabaseConnect.DataRowField(row, "CurrentContesting", function);
             //   this.CompetitorContesting = DatabaseConnect.DataRowField(row, "CompetitorContesting", function);
                this.Concerns = DatabaseConnect.DataRowField(row, "Concerns", function);
                this.ProjectGoals = DatabaseConnect.DataRowField(row, "ProjectGoals", function);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);
                this.TestingDayPartOther = DatabaseConnect.DataRowField(row, "TestingDayPartOther", function);
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateProcessed = DatabaseConnect.DataRowField(row, "DateProcessed", function);
                this.SubmittedBy = DatabaseConnect.DataRowField(row, "SubmittedBy", function);
                this.SubmittedByPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SubmittedByPersonnelID", function));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

                this.StationPersonalities = DatabaseConnect.DataRowField(row, "StationPersonalities", function);
                this.StationFeatures = DatabaseConnect.DataRowField(row, "StationFeatures", function);

                this.ScreenSpecialNotes = DatabaseConnect.DataRowField(row, "ScreenSpecialNotes", function);
                
                this.OnAirCurrentForm = DatabaseConnect.DataRowField(row, "OnAirCurrentForm", function);
                this.ChangesToShow = DatabaseConnect.DataRowField(row, "ChangesToShow", function);

                this.ListenerProfileFilename = DatabaseConnect.DataRowField(row, "ListenerProfileFilename", function);

                this.SocialMediaAccountsTwitter = DatabaseConnect.DataRowField(row, "SocialMediaAccountsTwitter", function);
                this.SocialMediaAccountsFacebook = DatabaseConnect.DataRowField(row, "SocialMediaAccountsFacebook", function);
                this.SocialMediaAccountsInstagram = DatabaseConnect.DataRowField(row, "SocialMediaAccountsInstagram", function);
                this.SocialMediaAccountUsers = DatabaseConnect.DataRowField(row, "SocialMediaAccountUsers", function);

                this.SocialMediaConfirmBusinessAccount = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialMediaConfirmBusinessAccount", function));
                this.ConcernPotentialGapBetweenMusicAndShow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConcernPotentialGapBetweenMusicAndShow", function));
                this.AnyCommercialFreeBlocks = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AnyCommercialFreeBlocks", function));
                this.AnyCommercialFreeBlocksTime = DatabaseConnect.DataRowField(row, "AnyCommercialFreeBlocksTime", function);

                this.DemoTest = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoTest", function));

            }
            catch (Exception ex)
            {
                Log log = new Log("TalentGPS.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.Name))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Name");

            }

            if (string.IsNullOrEmpty(this.Email))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your email addresss");

            }

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please Select a Station from the drop down box");
            }

            try
            {
                
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-add");
                data.AddParam("@StationID", this.StationID);
                this.TalentGpsID = data.NewID(true);

            }
            catch (Exception ex)
            {

                Log log = new Log("TalentGPS.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.TalentGpsID > 0)
            {
                this.Update("Name", this.Name);
                this.Update("Email", this.Email);
                this.Update("DemoTest", this.DemoTest);
                this.Update("SubmittedByPersonnelID", this.SubmittedByPersonnelID);

                //now that we have the station, let's get theEVPP and other information
                //this information will show on the next page
                Station station = new Station(this.StationID);
                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                this.Update("EVPName", stationEVPP);

                string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitleMultiple(station.StationID, station.FormatID, station.MarketID, "Local SVPP");
                this.Update("SVPPName", stationSVPP);

                string regionalSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Regional SVPP");
                this.Update("RegionalSVPP", regionalSVPP);

                string brandCoordinator = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Brand Coordinator");
                this.Update("BrandCoordinator", brandCoordinator);

                string divisionPresident = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Division President");
                this.Update("DivisionPresident", divisionPresident);
                
                return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem creating this project");
            }
        }
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.TalentGpsID,  fieldValue);
        }
        public static void Update(int talentGPSID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TalentGPS talentGPS = new TalentGPS(talentGPSID);
            talentGPS.Update(fieldName, fieldValue);
        }
        public static string LinkSalesOrder(int talentGPSID, int salesOrderID, int projectID, string projectNickName)
        {
            TalentGPS talentGPS= new TalentGPS(talentGPSID);
        
            if (talentGPS.TalentGpsID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find Talent GPS Project");
            }

            if (salesOrderID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a Sales Order");
            }

            Project project = null;
            if (projectID == 0)
            {
                if (string.IsNullOrEmpty(projectNickName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter a project name");
                }

                project = new Project();
                project.SalesOrderID = salesOrderID;
                project.ProjectNameFull = projectNickName;
                project.Add();

                if (project.ProjectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Problem adding the project");
                }                
            }
            else
            {
                project = new Project(projectID);
            }
           

            talentGPS.ProjectID = project.ProjectID;
            talentGPS.Update("ProjectID", talentGPS.ProjectID);
            

            return CMM.JSON.jsonWrite(true, talentGPS.TalentGpsID.ToString());
        }
        public static string TalentGPSUploadPath()
        {
            string path = GlobalSettings.GetValue(456);
            Functions.DirectoryCreate(path);


            return path;

        }
        public static string UploadFiles()
        {
            int iUploadedCnt = 0;
            int talentGPSID = CMM.Functions.cmm_cint(CMM.Functions.FormData("TalentGpsID"));
            int optionValue = CMM.Functions.cmm_cint(CMM.Functions.FormData("OptionValue"));


            TalentGPS talentGPS = new TalentGPS(talentGPSID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = TalentGPSUploadPath();


            sPath += talentGPSID + "\\";
            Functions.DirectoryCreate(sPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(sPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(sPath + fileName);
                        iUploadedCnt = iUploadedCnt + 1;

                        talentGPS.Update("ListenerProfileFilename", fileName);
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
        public string FullUploadFilePath()
        {
            //if there is no file
            if (string.IsNullOrEmpty(this.ListenerProfileFilename))
            {
                return  "";
            }

            //get the path, then the ID, then the file name
            string filePath = TalentGPSUploadPath();
            filePath += this.TalentGpsID + "\\";
            filePath += this.ListenerProfileFilename;

            return filePath;

        }
        public bool UploadFileExists()
        {
            string filePath = this.FullUploadFilePath();
            return File.Exists(filePath);
        }
        public string WorkFlowPath()
        {
            Project project = new Project(this.ProjectID);
            string workFlowPath = WorkFlow.CreatePath(project, "Creative Testing Media");
            return workFlowPath;
        }


        public string ListenerProfileFileLink()
        {
            string fileLink = "";

            fileLink = "<a href=\"" + Functions.WebsiteConnect() + "vd-ConnectUploads/TalentGPS/" + this.TalentGpsID + "/" + this.ListenerProfileFilename + "\" target=\"_blank\">" + this.ListenerProfileFilename + "</a>";

            return fileLink;

        }
       
        public string UpdateInitialInformation()
        {
            this.Update("Name", this.Name);
            this.Update("Email", this.Email);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
        }
        public string UpdateStationInfo()
        {

            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.EVPName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1586));
            }

            this.Update("SVPPName", this.SVPPName);
            this.Update("RegionalSVPP", this.RegionalSVPP);
            this.Update("EVPName", this.EVPName);
            this.Update("DivisionPresident", this.DivisionPresident);
            this.Update("BrandCoordinator", this.BrandCoordinator);
            this.Update("TalentCoach", this.TalentCoach);
            this.Update("NamesToIncludeWithProject", this.NamesToIncludeWithProject);

            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
        }
        public string UpdateScreen()
        {
            
            this.Update("ScreenSpecialNotes", this.ScreenSpecialNotes);

            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
        }
        public string UpdateStationTalent()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.TestingDayPart))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1584));
            }

            if ((Functions.LowerCase(this.TestingDayPart) == "other") & (string.IsNullOrEmpty(this.TestingDayPartOther)))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1585));
            }

            if (string.IsNullOrEmpty(this.TestingShowName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1583));
            }

            this.Update("TestingDayPart", this.TestingDayPart);
            this.Update("TestingDayPartOther", this.TestingDayPartOther);
            this.Update("TestingShowName", this.TestingShowName);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
        }        
        public string UpdateFeatures()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int totalFeatures = 0;
            int totalPersonalities = 0;

            string[] features = Functions.Split(this.StationFeatures, "line");
            string[] personalities = Functions.Split(this.StationPersonalities, "line");
            for (int counter = 0; counter < features.Length; counter++)
            {
                string temp = Functions.cmm_cstr(features[counter]);
                if (!string.IsNullOrEmpty(temp))
                {
                    totalFeatures++;
                }
            }
            for (int counter = 0; counter < personalities.Length; counter++)
            {
                string temp = Functions.cmm_cstr(personalities[counter]);
                if (!string.IsNullOrEmpty(temp))
                {
                    totalPersonalities++;
                }
            }


            if (totalFeatures > 10)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1563));
            }

            if (totalPersonalities > 12)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1564));
            }

            this.Update("StationFeatures", this.StationFeatures);
            this.Update("StationPersonalities", this.StationPersonalities);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
        }
        public string UpdateAdditionalInfo()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.Concerns))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1567));
            }

          

           // this.Update("CurrentContesting", this.CurrentContesting);
           // this.Update("CompetitorContesting", this.CompetitorContesting);
            this.Update("Concerns", this.Concerns);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());

        }
        public string UpdateAdditionalInfo2()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.OnAirCurrentForm))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1574));
            }

            if (string.IsNullOrEmpty(this.ChangesToShow))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1575));
            }

            if (this.AnyCommercialFreeBlocks)
            {
                if (string.IsNullOrEmpty(this.AnyCommercialFreeBlocksTime))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1575));
                }
            }
            
            this.Update("OnAirCurrentForm", this.OnAirCurrentForm);
            this.Update("ChangesToShow", this.ChangesToShow);
            this.Update("ConcernPotentialGapBetweenMusicAndShow", this.ConcernPotentialGapBetweenMusicAndShow);
            this.Update("AnyCommercialFreeBlocks", this.AnyCommercialFreeBlocks);
            this.Update("AnyCommercialFreeBlocksTime", this.AnyCommercialFreeBlocksTime);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());

        }
        public string UpdateListenerProfile()
        {
            
            if (this.UploadFileExists())
            {
                this.Submit();
                return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Need to upload Listener Profile");
            }


        }

        public string UpdateSocialMedia()
        {

            if (!this.SocialMediaConfirmBusinessAccount)
            {
                return CMM.JSON.jsonWrite(false, "Please confirm social media accounts are business accounts");

            }

            this.Update("SocialMediaAccountsInstagram", this.SocialMediaAccountsInstagram);
            this.Update("SocialMediaAccountsFacebook", this.SocialMediaAccountsFacebook);
            this.Update("SocialMediaAccountsTwitter", this.SocialMediaAccountsTwitter);

            this.Update("SocialMediaAccountUsers", this.SocialMediaAccountUsers);
            this.Update("SocialMediaConfirmBusinessAccount", this.SocialMediaConfirmBusinessAccount);
            return CMM.JSON.jsonWrite(true, this.TalentGpsID.ToString());



        }
        
        public static TalentGPS[] List(bool showAll = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentGPS[] theList = null;
            string localFunction = "TalentGPS.List";

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-list");
                data.AddParam("@showAll", Functions.CBoolToNumber(showAll));
                dt = data.GetData(true, "TalentGPS.List()");
                data.Dispose();
                theList = new TalentGPS[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new TalentGPS();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("TalentGPS.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
            }

            return theList;

        }
        public static string DownloadCSV(int talentGPSID)
        {
            TalentGPS talentGPS= new TalentGPS(talentGPSID);
            string downloadMessage = "";
            Station station = new Station(talentGPS.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);

            string fileName = "Talent GPS - " + station.StationName + " (" + talentGPSID + ").csv";
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;

            try
            {
                Functions.FileRemove(fullDownloadFilePath);
                using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                {
                    #region
                    //****************************************************************************************************************
                    //write out the headers
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData("Station", true));
                    writer.Write(Functions.writeData("Market", true));
                    writer.Write(Functions.writeData("Format", true));
                    writer.Write(Functions.writeData("EVPP", true));
                    writer.Write(Functions.writeData("Local SVPP", true));
                    writer.Write(Functions.writeData("Regional SVPP", true));
                    writer.Write(Functions.writeData("Division President", true));
                    writer.Write(Functions.writeData("Brand Coordinator", true));
                    writer.Write(Functions.writeData("Notes", true));
                    writer.Write(Functions.writeData("Screen Notes", true));

                    writer.Write(Functions.writeData("StationName", true));
                    writer.Write(Functions.writeData("TalentCoach", true));
                    writer.Write(Functions.writeData("NamesToIncludeWithProject", true));
                    writer.Write(Functions.writeData("TestingDayPart", true));
                    writer.Write(Functions.writeData("TestingShowName", true));
                    writer.Write(Functions.writeData("TestingDayPartOther", true));
                    writer.Write(Functions.writeData("CharitableCampaign", true));
                    writer.Write(Functions.writeData("Concerns", true));
                    writer.Write(Functions.writeData("SocialMediaAccountsTwitter", true));
                    writer.Write(Functions.writeData("SocialMediaAccountsInstagram", true));
                    writer.Write(Functions.writeData("SocialMediaAccountsFacebook", true));
                    writer.Write(Functions.writeData("SocialMediaAccountUsers", true));
                    writer.Write(Functions.writeData("SocialMediaConfirmBusinessAccount", true));

                    writer.WriteLine("");

                    //****************************************************************************************************************
                    //write out the data
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData(station.StationName, true));
                    writer.Write(Functions.writeData(market.MarketName, true));
                    writer.Write(Functions.writeData(format.FormatName, true));
                    writer.Write(Functions.writeData(talentGPS.EVPName, true));
                    writer.Write(Functions.writeData(talentGPS.SVPPName, true));
                    writer.Write(Functions.writeData(talentGPS.RegionalSVPP, true));
                    writer.Write(Functions.writeData(talentGPS.DivisionPresident, true));
                    writer.Write(Functions.writeData(talentGPS.BrandCoordinator, true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.Notes), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.ScreenSpecialNotes), true));
                    writer.Write(Functions.writeData(talentGPS.TalentCoach, true));
                    writer.Write(Functions.writeData(talentGPS.NamesToIncludeWithProject, true));

                    writer.Write(Functions.writeData(talentGPS.TestingDayPart, true));
                    writer.Write(Functions.writeData(talentGPS.TestingShowName, true));
                    writer.Write(Functions.writeData(talentGPS.TestingDayPartOther, true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.Concerns), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.StationFeatures), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.StationPersonalities), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.SocialMediaAccountsTwitter), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.SocialMediaAccountsInstagram), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.SocialMediaAccountsFacebook), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.SocialMediaAccountUsers), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(talentGPS.SocialMediaConfirmBusinessAccount), true));
                    writer.WriteLine("");
                    downloadMessage = "File as been downloaded to: " + fullDownloadFilePath;
                    return JSON.jsonWrite(true, downloadMessage);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                downloadMessage = "There was a problem: " + ex.Message;
                return JSON.jsonWrite(false, downloadMessage);
            }


        }
        public static string MarkComplete(int talentGPSID)
        {
            TalentGPS talentGPS= new TalentGPS(talentGPSID);

            if (talentGPS.TalentGpsID == 0)
            {
                return JSON.jsonWrite(false, "Can't find Creative Testing Project");
            }

            talentGPS.Update("DateProcessed", "getdate()");
            return JSON.jsonWrite(true, "success");
        }
        public static Station[] StationPermissionList()
        {
            
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-station-permission-list");
                dt = data.GetData(true, "TalentGPS.StationPermissionList");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row, true);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("TalentGPS.StationPermissionList", Functions.WebsiteRootLocation());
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
        public string WriteDayPart()
        {
            if (this.TestingDayPart == "Other")
            {
                return this.TestingDayPartOther;
            }
            else
            {
                return this.TestingDayPart;
            }
        }
        public void Submit()
        {
            Station station = new Station(this.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);
            Personnel personnel = new Personnel (this.SubmittedByPersonnelID);

            this.Update("SubmittedBy", this.Name);
            this.Update("DateSubmitted", "getdate()");
            Email email = new Email(CMM.Email.CONNECT, 0);

            if (this.DemoTest)
            {
                email.To = personnel.Email;
            }
            else
            {
                email.EmailRequestID = 136;  //Talent GPS
                email.From = this.Email;
                email.CC = this.Email;

            }
            
            email.Subject = "Talent GPS Client Submit: " + station.StationName;
            email.Message = "A request for Talent GPS has been submitted<br><br>";
            email.Message += "<strong>Submitted By: </strong>" + this.Name + "<br><br>";
            email.Message += "<strong>Station: </strong>" + station.StationName + "<br>";
            email.Message += "<strong>Market: </strong>" + market.MarketName + "<br>";
            email.Message += "<strong>Format: </strong>" + format.FormatName + "<hr>";
            email.Message += "<strong>COO: </strong>Brad Hardin<br>";
            email.Message += "<strong>EVP: </strong>" + this.EVPName + "<br>";
            email.Message += "<strong>Local SVPP: </strong>" + this.SVPPName + "<br>";
            email.Message += "<strong>Regional SVPP: </strong>" + this.RegionalSVPP + "<br>";
            email.Message += "<strong>Division President: </strong>" + this.DivisionPresident + "<br>";
            email.Message += "<strong>Brand Coordinator: </strong>" + this.BrandCoordinator + "<br>";
            email.Message += "<strong>Talent Coach: </strong>" + this.TalentCoach + "<br>";
            if (!string.IsNullOrEmpty(this.NamesToIncludeWithProject))
            {
                email.Message += "<br><strong>Names to include with porject: </strong><br>" + Functions.cmm_text(this.NamesToIncludeWithProject) + "<br><br>";
            }
            email.Message += "<hr>";
            email.Message += "<h3>Screen Special Notes</h3>";
            email.Message += this.ScreenSpecialNotes + "<br>";         
            email.Message += "<hr>";
            email.Message += "<h3>Additional Station Information</h3>";
            email.Message += "<strong>DayPart: </strong>" + this.WriteDayPart() + "<br>";
            email.Message += "<strong>Show Name: </strong>" + this.TestingShowName + "<br>";
            email.Message += "<hr>";
            email.Message += "<h3>Personalities</h3>" + CMM.Functions.cmm_text(this.StationPersonalities) + "<br><br>";
            email.Message += "<hr>";
            email.Message += "<h3>Features</h3>" + CMM.Functions.cmm_text(this.StationFeatures) + "<br><br>";
            email.Message += "<hr>";
            email.Message += "<h3>Additional Information</h3>";
            email.Message += "<strong>Concerns</strong><br>" + CMM.Functions.cmm_text(this.Concerns) + "<br><br>";
            email.Message += "<strong>On Air Current Form Changes</strong><br>" + CMM.Functions.cmm_text(this.OnAirCurrentForm) + "<br><br>";
            email.Message += "<strong>Changes To Show/Competition</strong><br>" + CMM.Functions.cmm_text(this.ChangesToShow) + "<br><br>";
            email.Message += "<strong>Concerned About Potential Gap Between Music and Show</strong><br>" + CMM.Functions.CBoolToText(this.ConcernPotentialGapBetweenMusicAndShow) + "<br><br>";
            email.Message += "<strong>Are there any Commercial Free Blocks on your show during the daypart in question</strong><br>" + CMM.Functions.CBoolToText(this.AnyCommercialFreeBlocks) + "<br><br>";

            if (this.AnyCommercialFreeBlocks)
            {
                email.Message += "<strong>Commercial Free Blocks - Dayparts</strong><br>" + CMM.Functions.cmm_text(this.AnyCommercialFreeBlocksTime) + "<br><br>";
            }

            if (this.UploadFileExists())
            {
                string filePath = this.FullUploadFilePath();
                email.Message += "<strong>Listener Profile File: </strong>Attached<br>";
                email.AttachmentLocation = filePath;
            }
            else
            {
                email.Message += "<strong>Listener Profile File: </strong>: Does NOT exist<br>";
            }
            email.CriticalMassMediaAppID = TalentGPS.CriticalMassMediaAppID;
            email.Send();


            SocialMediaRequest socialMediaRequest = new SocialMediaRequest();
            socialMediaRequest.StationID = station.StationID;
            socialMediaRequest.SocialMediaRequestProjectName = "Talent GPS Request: " + station.StationName;
            socialMediaRequest.Add(false,false);

            //default to two weeks - DJR 10.14.19 - per Kellan
            string requestedDueDate = Functions.DateAdd(Functions.Today(), "d", 14);
            socialMediaRequest.Update("DateRequestDue", requestedDueDate);

            if (this.DemoTest)
            {
                SocialMediaRequest.SendEmail(socialMediaRequest.SocialMediaRequestID, "Added", this.SubmittedByPersonnelID);

            }
            else
            {
                SocialMediaRequest.SendEmail(socialMediaRequest.SocialMediaRequestID, "Added");

            }


        }

        public static TalentGPS[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentGPS[] theList = null;
            int counter = 0;
            string localFunction = "TalentGPS.AffectedByStation";
            try
            {
                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@type", "talent-gps-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new TalentGPS[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new TalentGPS();
                    theList[counter].LoadRecord(row, localFunction);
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
                dt.Dispose();
            }

            return theList;
        }

        #endregion

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TalentGPS.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if (personnel.ProjectSubmissionTalentGPSAccess)
            {
                return true;
            }


            if (personnel.GlobalAccess)
            {
                return true;
            }

            return false;


        }

        #endregion
    }

    public class TalentGPSPurposeType
    {
        #region

        /************************************************************************************************/
       /// private int MasterTableID = 397;
        /************************************************************************************************/

        /************************************************************************************************/
        public int TalentGPSPurposeTypeID = 0;
         public string TalentGPSPurposeTypeName = "";
         public string DateAdded = "";
        public string AddedBy = "";
        /************************************************************************************************/

        /************************************************************************************************/
        public TalentGPSPurposeType()
        {

        }
        public TalentGPSPurposeType(int talentGPSPurposeTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentGPSPurposeType()";

            try
            {

                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-process-type-information");
                data.AddParam("@TalentGPSPurposeTypeID", talentGPSPurposeTypeID);
                dt = data.GetData(true, "TalentGPS()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("TalentGPS", Functions.WebsiteRootLocation());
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
            try
            {
                this.TalentGPSPurposeTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentGPSPurposeTypeID", function));             
                this.TalentGPSPurposeTypeName = DatabaseConnect.DataRowField(row, "TalentGPSPurposeTypeName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                 }
            catch (Exception ex)
            {
                Log log = new Log("TalentGPS.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/


        /************************************************************************************************/
        public static TalentGPSPurposeType[] List()
        {
            string localFunction = "TalentGPSPurposeType.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentGPSPurposeType[] theList = new TalentGPSPurposeType[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "TalentGPS_Process";
                data.AddParam("@Type", "talent-gps-process-type-list");
                dt = data.GetData(true, localFunction);
                theList = new TalentGPSPurposeType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new TalentGPSPurposeType();
                    theList[counter].LoadRecord(row, localFunction);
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

            return theList;
        }
        public static DropDownData[] DropDownList(TalentGPSPurposeType[] theList = null)
        {
            if (theList == null)
            {
                theList = List();
            }
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            dropDownList = new DropDownData[theList.Length];
            recordCounter = 0;

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = theList[counter].TalentGPSPurposeTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = theList[counter].TalentGPSPurposeTypeName;
                recordCounter++;
            }

            return dropDownList;

        }
        /************************************************************************************************/
        #endregion
    }
}
