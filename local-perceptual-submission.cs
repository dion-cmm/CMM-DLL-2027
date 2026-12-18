using System;
using System.Data;
using System.IO;
namespace CMM
{
    public class LocalPerceptual
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 35;
        /*************************************************************************/

        #region
        private int MasterTableID = 111;
        
        public int LocalPerceptualID = 0;
        public int StationID = 0;
        public int ProjectID = 0;

         public string Name = "";
         public string Email = "";
         public string EVPName = "";
         public string SVPPName = "";
         public string RegionalSVPP = "";
         public string StationName = "";
               
           //Screen Information
         public string ScreenDemo = "";
        public int ScreenDemoAgreeDisagree = 0;
         public string ScreenDemoChange = "";

         public string ScreenGeography = "";
        public int ScreenGeographyAgreeDisagree = 0;
         public string ScreenGeographyChange = "";

         public string ScreenRace = "";
        public int ScreenRaceAgreeDisagree = 0;
         public string ScreenRaceChange = "";

         public string ScreenListening = "";
        public int ScreenListeningAgreeDisagree = 0;
         public string ScreenListeningChange = "";
        public int ScreenListeningOptionType = 0;
         public string ScreenListeningCumeStations = "";

        //local perceptual specific information
         public string MusicBonding = "";
         public string MorningBonding = "";
         public string StationBetterWorse = "";
         public string MorningBetterWorse = "";
        public string ImageQuestions = "";
    
         public string StationPersonalities = "";
         public string CompetitorPersonalities = "";
         public string StationFeatures = "";
         public string CompetitorFeatures = "";
        public string AidedNegatives = "";
        public string AidedAMNegatives = "";

         public string Notes = "";
         public string DateSubmitted = "";
         public string SubmittedBy = "";
         public string DateAdded = "";
         public string DateProcessed = "";
        public string AddedBy = "";

         public string Montage = "";
        public int MontageAgreeDisagree = 0;
         public string MontageChange = "";
         public string Contesting = "";


         public string StationContest = "";
         public string CompetitorContest = "";
         public string StationConcerts = "";
         public string CompetitorConcerts = "";
         public string StationCommunityEvent = "";
         public string CompetitorCommunityEvent = "";

        public bool StationAllChristmas = false;
        public bool OtherStationAllChristmas = false;
        public string OtherStationAllChristmasWho = "";

        public bool StationAdvertise = false;
         public string StationAdvertiseHow = "";

         public string StationPositioner = "";
         public string CompetitorPositioner = "";

        public LocalPerceptual()
        {

        }
        public LocalPerceptual(int LocalPerceptualID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "LocalPerceptual()";

            try
            {
                
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@Type", "local-perceptual-information");
                data.AddParam("@LocalPerceptualID", LocalPerceptualID);
                dt = data.GetData(true, "LocalPerceptual()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("LocalPerceptual", Functions.WebsiteRootLocation());
                log.AddNote("LocalPerceptualID", LocalPerceptualID);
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
        public static LocalPerceptual FindActive(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LocalPerceptual LocalPerceptual = new LocalPerceptual();
            string localFunction = "LocalPerceptual.FindActive()";

            try
            {
                
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@Type", "local-perceptual-find");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "LocalPerceptual.Find()");

                foreach (DataRow row in dt.Rows)
                {
                    LocalPerceptual.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("LocalPerceptual", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return LocalPerceptual;
        }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.LocalPerceptualID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LocalPerceptualID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                this.EVPName = DatabaseConnect.DataRowField(row, "EVPName", function);
                this.SVPPName = DatabaseConnect.DataRowField(row, "SVPPName", function);
                this.RegionalSVPP = DatabaseConnect.DataRowField(row, "RegionalSVPP", function);
                this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);                
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateProcessed = DatabaseConnect.DataRowField(row, "DateProcessed", function);
                this.SubmittedBy = DatabaseConnect.DataRowField(row, "SubmittedBy", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

                //Montage Informarion
                this.Montage = DatabaseConnect.DataRowField(row, "Montage", function);
                this.MontageAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MontageAgreeDisagree", function));
                this.MontageChange = DatabaseConnect.DataRowField(row, "MontageChange", function);

                //screen informaiton
                this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                this.ScreenDemoAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenDemoAgreeDisagree", function));
                this.ScreenDemoChange = DatabaseConnect.DataRowField(row, "ScreenDemoChange", function);

                this.ScreenGeography = DatabaseConnect.DataRowField(row, "ScreenGeography", function);
                this.ScreenGeographyAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenGeographyAgreeDisagree", function));
                this.ScreenGeographyChange = DatabaseConnect.DataRowField(row, "ScreenGeographyChange", function);

                this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                this.ScreenListeningAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenListeningAgreeDisagree", function));
                this.ScreenListeningChange = DatabaseConnect.DataRowField(row, "ScreenListeningChange");
                this.ScreenListeningOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenListeningOptionType", function));

                this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                this.ScreenRaceAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenRaceAgreeDisagree", function));
                this.ScreenRaceChange = DatabaseConnect.DataRowField(row, "ScreenRaceChange", function);
                this.ScreenListeningCumeStations = DatabaseConnect.DataRowField(row, "ScreenListeningCumeStations", function);

                //local perceptual specifici
                this.MusicBonding = DatabaseConnect.DataRowField(row, "MusicBonding", function);
                this.MorningBonding = DatabaseConnect.DataRowField(row, "MorningBonding", function);
                this.StationBetterWorse = DatabaseConnect.DataRowField(row, "StationBetterWorse", function);
                this.MorningBetterWorse = DatabaseConnect.DataRowField(row, "MorningBetterWorse", function);
                this.ImageQuestions = DatabaseConnect.DataRowField(row, "ImageQuestions", function);
                 this.StationPersonalities = DatabaseConnect.DataRowField(row, "StationPersonalities", function);
                this.CompetitorPersonalities = DatabaseConnect.DataRowField(row, "CompetitorPersonalities", function);
                this.StationFeatures = DatabaseConnect.DataRowField(row, "StationFeatures", function);
                this.CompetitorFeatures = DatabaseConnect.DataRowField(row, "CompetitorFeatures", function);
                this.AidedAMNegatives = DatabaseConnect.DataRowField(row, "AidedAMNegatives", function);
                this.AidedNegatives = DatabaseConnect.DataRowField(row, "AidedNegatives", function);


                this.StationContest = DatabaseConnect.DataRowField(row, "StationContest", function);
                this.CompetitorContest = DatabaseConnect.DataRowField(row, "CompetitorContest", function);
                this.StationConcerts = DatabaseConnect.DataRowField(row, "StationConcerts", function);
                this.CompetitorConcerts = DatabaseConnect.DataRowField(row, "CompetitorConcerts", function);
                this.StationCommunityEvent = DatabaseConnect.DataRowField(row, "StationCommunityEvent", function);
                this.CompetitorCommunityEvent = DatabaseConnect.DataRowField(row, "CompetitorCommunityEvent", function);

                //christmas
                this.StationAllChristmas = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationAllChristmas", function));
                this.OtherStationAllChristmas = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OtherStationAllChristmas", function));
                this.OtherStationAllChristmasWho = DatabaseConnect.DataRowField(row, "OtherStationAllChristmasWho", function);

                this.StationAdvertise = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationAdvertise", function));
                this.StationAdvertiseHow = DatabaseConnect.DataRowField(row, "StationAdvertiseHow", function);


                this.StationPositioner = DatabaseConnect.DataRowField(row, "StationPositioner", function);
                this.CompetitorPositioner = DatabaseConnect.DataRowField(row, "CompetitorPositioner", function);

                //for Urban
                this.Contesting = DatabaseConnect.DataRowField(row, "Contesting", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("LocalPerceptual.LoadRecord", Functions.WebsiteRootLocation());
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
                
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@Type", "local-perceptual-add");
                data.AddParam("@StationID", this.StationID);
                this.LocalPerceptualID = data.NewID(true);

            }
            catch (Exception ex)
            {

                Log log = new Log("LocalPerceptual.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.LocalPerceptualID > 0)
            {
                this.Update("Name", this.Name);
                this.Update("Email", this.Email);

                Station station = new Station(this.StationID);
                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");               
                this.Update("EVPName", stationEVPP);
               
                string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Local SVPP");
                this.Update("SVPPName", stationSVPP);

                string regionalSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Regional SVPP");
                this.Update("RegionalSVPP", regionalSVPP);

                this.Update("StationName", station.StationBranding);

                
                Screen.ScreenByFormat screenByFormat = Screen.ScreenByFormat.GetScreenByFormat(station.FormatID, Globals.PERCEPTUAL, station.MarketID);

                //get the default
                if (string.IsNullOrEmpty(screenByFormat.ScreenDemo))
                {
                    screenByFormat.ScreenDemo = "None Available, please choose Disagree Below and enter desired screen:";
                }
                if (string.IsNullOrEmpty(screenByFormat.ScreenGeography))
                {
                    screenByFormat.ScreenGeography = "None Available, please choose Disagree Below and enter desired screen:";
                }
                if (string.IsNullOrEmpty(screenByFormat.ScreenListening))
                {
                    screenByFormat.ScreenListening = "None Available, please choose Disagree Below and enter desired screen:";
                }
                if (string.IsNullOrEmpty(screenByFormat.ScreenRace))
                {
                    screenByFormat.ScreenRace = "None Available, please choose Disagree Below and enter desired screen:";
                }
                this.Update("ScreenDemo", screenByFormat.ScreenDemo);
                this.Update("ScreenGeography", screenByFormat.ScreenGeography);
                this.Update("ScreenListening", screenByFormat.ScreenListening);
                this.Update("ScreenRace", screenByFormat.ScreenRace);


                //preset the Prizes
                string prizes = "Money" + System.Environment.NewLine;
                prizes += "Trips or vacations" + System.Environment.NewLine;
                prizes += "Concert or festival tickets" + System.Environment.NewLine;
                prizes += "Local event tickets that are not concert related" + System.Environment.NewLine;
                prizes += "Gift cards" + System.Environment.NewLine;
                prizes += "Theme Park tickets" + System.Environment.NewLine;
                prizes += "Electronics or other merchandise" + System.Environment.NewLine;
                prizes += "Special events – everything included in a grand prize" + System.Environment.NewLine;
                prizes += "Prizes that, regardless of cash value, you wouldn’t have access to buy on your own" + System.Environment.NewLine;
                this.Update("Prizes", prizes);


                //now if there is a montage upate that
                Format format = new Format(station.FormatID);
                if (!string.IsNullOrEmpty(format.LocalPerceptualMontage))
                {
                    this.Update("Montage", format.LocalPerceptualMontage);
                }

                return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem creating this project");
            }
        }
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.LocalPerceptualID, fieldValue, false);
        }
        public static void Update(int LocalPerceptualID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            LocalPerceptual LocalPerceptual = new LocalPerceptual(LocalPerceptualID);
            LocalPerceptual.Update(fieldName, fieldValue);
        }
        public static string LinkSalesOrder(int localPerceptualID, int salesOrderID, int projectID, string projectNickName)
        {
            LocalPerceptual localPerceptual = new LocalPerceptual(localPerceptualID);

            if (localPerceptual.LocalPerceptualID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find Local Perceptual Project");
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

            localPerceptual.ProjectID = project.ProjectID;
            localPerceptual.Update("ProjectID", localPerceptual.ProjectID);
            
           

            return CMM.JSON.jsonWrite(true, localPerceptual.LocalPerceptualID.ToString());
           
        }
        public string WorkFlowPath()
        {
            Project project = new Project(this.ProjectID);
            string workFlowPath = WorkFlow.CreatePath(project, "Creative Testing Media");
            return workFlowPath;
        }
        
        public string FinalMontage()
        {
            if (this.MontageAgreeDisagree == 2)
            {
                string montageChange = this.Montage;
                montageChange += "<br><strong>Changes</strong><br>" + this.MontageChange;

                return montageChange;
            }
            else
            {
                return this.Montage;
            }
        }
        public string FinalScreenDemo()
        {
            if (this.ScreenDemoAgreeDisagree == 2)
            {
                return this.ScreenDemoChange;
            }
            else
            {
                return this.ScreenDemo;
            }
        }
        public string FinalScreenRace()
        {
            if (this.ScreenRaceAgreeDisagree == 2)
            {
                return this.ScreenRaceChange;
            }
            else
            {
                return this.ScreenRace;
            }
        }
        public string FinalScreenGeography()
        {
            if (this.ScreenGeographyAgreeDisagree == 2)
            {
                return this.ScreenGeographyChange;
            }
            else
            {
                return this.ScreenGeography;
            }
        }
        public string FinalScreenListening()
        {
            string returnListening = "";

            returnListening = this.ScreenListening;
            returnListening += System.Environment.NewLine;
            returnListening += this.ScreenListeningCumeStations;

           
            return returnListening;
           
        }
        public string UpdateInitialInformation()
        {
            this.Update("Name", this.Name);
            this.Update("Email", this.Email);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }
        public string UpdateStationInfo()
        {

            if (string.IsNullOrEmpty(this.EVPName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an EVP Name");
            }

            this.Update("SVPPName", this.SVPPName);
            this.Update("RegionalSVPP", this.RegionalSVPP);
            this.Update("EVPName", this.EVPName);
            this.Update("StationName", this.StationName);


            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }
        public string UpdateScreen()
        {
            if (this.ScreenDemoAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Demo Screen");
            }
            if ((this.ScreenDemoAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenDemoChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Demo Screen. Please enter something in the box");
            }

            if (this.ScreenListeningOptionType == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a Listening Option");
            }

            if ((this.ScreenListeningOptionType == 2) & (string.IsNullOrEmpty(this.ScreenListeningChange)))
            {
                return CMM.JSON.jsonWrite(false, "Please enter something in the Listening Screen box.  Type NONE if you have no changes");
            }

            if (this.ScreenRaceAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Race/Ethnicity Screen");
            }
            if ((this.ScreenRaceAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenRaceChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Race/Ethnicity Screen. Please enter something in the box");
            }

            if (this.ScreenGeographyAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Geography Screen");
            }
            if ((this.ScreenGeographyAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenGeographyChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Geography Screen. Please enter something in the box");
            }

            string[] cumeStationArray = Functions.Split(this.ScreenListeningCumeStations, "line");
            if (cumeStationArray.Length > 3)
            {
                return CMM.JSON.jsonWrite(false, "Please enter only up to 3 Cume Stations");

            }
            this.Update("ScreenListeningCumeStations", this.ScreenListeningCumeStations);
            this.Update("ScreenDemoAgreeDisagree", this.ScreenDemoAgreeDisagree);
            this.Update("ScreenDemoChange", this.ScreenDemoChange);

            this.Update("ScreenListeningOptionType", this.ScreenListeningOptionType);
            this.Update("ScreenListeningChange", this.ScreenListeningChange);
            switch (this.ScreenListeningOptionType)
            {
                case 1:
                    this.Update("ScreenListening", "100% Cume to your station");
                    break;
                case 2:
                    this.Update("ScreenListening", "100% Cume to your station and/or other stations");
                    break;
            }

            this.Update("ScreenRaceAgreeDisagree", this.ScreenRaceAgreeDisagree);
            this.Update("ScreenRaceChange", this.ScreenRaceChange);

            this.Update("ScreenGeographyAgreeDisagree", this.ScreenGeographyAgreeDisagree);
            this.Update("ScreenGeographyChange", this.ScreenGeographyChange);

            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }       
        public string UpdateBondingInfo()
        {               
            this.Update("MusicBonding", this.MusicBonding);
            this.Update("MorningBonding", this.MorningBonding);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }
        public string UpdateBetterWorse()
        {
     

            this.Update("StationBetterWorse", this.StationBetterWorse);
            this.Update("MorningBetterWorse", this.MorningBetterWorse);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateSingleImage()
        {
            this.Update("ImageQuestions", this.ImageQuestions);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }       
        public string UpdatePersonalities()
        {
            string[] stationPersonalityArray = Functions.Split(this.StationPersonalities, "line");
            string[] competitorPersonalityArray = Functions.Split(this.CompetitorPersonalities, "line");
            int totalPersonalities = stationPersonalityArray.Length + competitorPersonalityArray.Length;

           
            if (totalPersonalities > 12)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 12 total personalities");
            }

            this.Update("StationPersonalities", this.StationPersonalities);
            this.Update("CompetitorPersonalities", this.CompetitorPersonalities);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }

        public string UpdatePersonalitiesUrban()
        {
            string[] stationPersonalityArray = Functions.Split(this.StationPersonalities, "line");
            string[] competitorPersonalityArray = Functions.Split(this.CompetitorPersonalities, "line");
            int totalPersonalities = stationPersonalityArray.Length + competitorPersonalityArray.Length;

            if (totalPersonalities > 20)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 20 total personalities");
            }

            this.Update("StationPersonalities", this.StationPersonalities);
            this.Update("CompetitorPersonalities", this.CompetitorPersonalities);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdatePersonalitiesAC()
        {
            string[] stationPersonalityArray = Functions.Split(this.StationPersonalities, "line");
            string[] competitorPersonalityArray = Functions.Split(this.CompetitorPersonalities, "line");
            int totalPersonalities = stationPersonalityArray.Length + competitorPersonalityArray.Length;

            if (totalPersonalities > 8)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 8 total personalities");
            }

            this.Update("StationPersonalities", this.StationPersonalities);
            this.Update("CompetitorPersonalities", this.CompetitorPersonalities);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }

        public string UpdateContesting()
        {            
            if (string.IsNullOrEmpty(this.Contesting))
            {
                return CMM.JSON.jsonWrite(false, "Please enter something in the box.  If you don't have any additional Contesting/Prizes, enter 'None'");
            }

            this.Update("Contesting", this.Contesting);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }

        public string UpdateChristmas()
        {
            if (this.OtherStationAllChristmas)
            {
                if (string.IsNullOrEmpty(this.OtherStationAllChristmasWho))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter the other stations");
                }
            }
          
            this.Update("StationAllChristmas", this.StationAllChristmas);
            this.Update("OtherStationAllChristmas", this.OtherStationAllChristmas);
            this.Update("OtherStationAllChristmasWho", this.OtherStationAllChristmasWho);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateFeatures()
        {
            string[] stationArray = Functions.Split(this.StationFeatures, "line");
            string[] competitorArray = Functions.Split(this.CompetitorFeatures, "line");
            int totalFeatures = stationArray.Length + competitorArray.Length;

            if (totalFeatures > 12)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 12 total features");
            }

            this.Update("StationFeatures", this.StationFeatures);
            this.Update("CompetitorFeatures", this.CompetitorFeatures);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateFeaturesAC()
        {
            string[] stationArray = Functions.Split(this.StationFeatures, "line");
            string[] competitorArray = Functions.Split(this.CompetitorFeatures, "line");
            int totalFeatures = stationArray.Length + competitorArray.Length;

            if (totalFeatures > 8)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 8 total features");
            }

            this.Update("StationFeatures", this.StationFeatures);
            this.Update("CompetitorFeatures", this.CompetitorFeatures);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateMontage()
        {
            if (this.MontageAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please agree or disagree with the Montage");
            }

            if (this.MontageAgreeDisagree == 2) //disagree
            {
                if (string.IsNullOrEmpty(this.MontageChange))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter changes to Montage");

                }
            }
            this.Update("MontageAgreeDisagree", this.MontageAgreeDisagree);
            this.Update("MontageChange", this.MontageChange);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateCluster()
        {
            if (this.MontageAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please agree or disagree with the Cluster");
            }

            if (this.MontageAgreeDisagree == 2) //disagree
            {
                if (string.IsNullOrEmpty(this.MontageChange))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter changes to Cluster");

                }
            }
            this.Update("MontageAgreeDisagree", this.MontageAgreeDisagree);
            this.Update("MontageChange", this.MontageChange);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateAidedNegatives()
        {
            string[] aidedNegativesArray = Functions.Split(this.AidedNegatives, "line");
            string[] aidedAMNegativesArray = Functions.Split(this.AidedAMNegatives, "line");
          
            if (aidedNegativesArray.Length > 8)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 8 Aided Negatives");
            }

            if (aidedAMNegativesArray.Length > 8)
            {
                return CMM.JSON.jsonWrite(false, "Please only enter up to 8 Aided AM Negatives");
            }

            this.Update("AidedNegatives", this.AidedNegatives);
            this.Update("AidedAMNegatives", this.AidedAMNegatives);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateContests()
        {          
            this.Update("StationContest", this.StationContest);
            this.Update("CompetitorContest", this.CompetitorContest);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateContestsAC()
        {
            this.Update("StationContest", this.StationContest);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateAdvertise()
        {
            if (this.StationAdvertise)
            {
                if (string.IsNullOrEmpty(this.StationAdvertiseHow))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter how you advertise");
                }
            }
            this.Update("StationAdvertise", this.StationAdvertise);
            this.Update("StationAdvertiseHow", this.StationAdvertiseHow);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }

        public string UpdatePositioner()
        {
           if (string.IsNullOrEmpty(this.StationPositioner))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your Positioner");
            }
            if (string.IsNullOrEmpty(this.CompetitorPositioner))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your Competitors Positioner, or enter 'none'");
            }
            this.Update("StationPositioner", this.StationPositioner);
            this.Update("CompetitorPositioner", this.CompetitorPositioner);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
            
        }
        public string UpdateConcerts()
        {           
            this.Update("StationConcerts", this.StationConcerts);
            this.Update("CompetitorConcerts", this.CompetitorConcerts);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateCommunityEvents()
        {

            this.Update("StationCommunityEvent", this.StationCommunityEvent);
            this.Update("CompetitorCommunityEvent", this.CompetitorCommunityEvent);
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());

        }
        public string UpdateNotes()
        {

            this.Update("Notes", this.Notes);

            //now submit
            this.Submit();
            return CMM.JSON.jsonWrite(true, this.LocalPerceptualID.ToString());
        }
        public static LocalPerceptual[] List(bool showAll = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LocalPerceptual[] theList = null;
            string localFunction = "LocalPerceptual.List";

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@Type", "local-perceptual-list");
                data.AddParam("@showAll", Functions.CBoolToNumber(showAll));
                dt = data.GetData(true, "LocalPerceptual.List()");
                data.Dispose();
                theList = new LocalPerceptual[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new LocalPerceptual();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("LocalPerceptual.List", Functions.WebsiteRootLocation());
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
        public static string DownloadCSV(int LocalPerceptualID)
        {
            LocalPerceptual localPerceptual = new LocalPerceptual(LocalPerceptualID);
            string downloadMessage = "";
            Station station = new Station(localPerceptual.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);

            string fileName = "Local Percpetual - " + station.GetCalls() + " (" + LocalPerceptualID + ").csv";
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
                    writer.Write(Functions.writeData("Notes", true));
                    writer.Write(Functions.writeData("Demo", true));
                    writer.Write(Functions.writeData("Listening", true));
                    writer.Write(Functions.writeData("Race", true));
                    writer.Write(Functions.writeData("Geography", true));
                    writer.Write(Functions.writeData("StationName", true));

                    switch (format.FormatID)
                    {
                        case 88: //chr
                        case 89: //rchr
                            writer.Write(Functions.writeData("Montage", true));
                            writer.Write(Functions.writeData("StationPersonalities", true));
                            writer.Write(Functions.writeData("CompetitorPersonalities", true));
                            writer.Write(Functions.writeData("StationFeatures", true));
                            writer.Write(Functions.writeData("CompetitorFeatures", true));
                            break;
                        case 9: //country
                            writer.Write(Functions.writeData("StationPersonalities", true));
                            writer.Write(Functions.writeData("CompetitorPersonalities", true));
                            break;
                        case 24: //Urban
                        case 32: //urban ac
                            writer.Write(Functions.writeData("Contesting", true));
                            writer.Write(Functions.writeData("StationPersonalities", true));
                            writer.Write(Functions.writeData("CompetitorPersonalities", true));
                            break;
                    }
                    writer.Write(Functions.writeData("StationConcerts", true));
                    writer.Write(Functions.writeData("CompetitorConcerts", true));
                    writer.Write(Functions.writeData("StationContest", true));
                    writer.Write(Functions.writeData("CompetitorContest", true));
                    writer.Write(Functions.writeData("StationCommunity", true));
                    writer.Write(Functions.writeData("CompetitorCommunity", true));

                    writer.WriteLine("");

                    //****************************************************************************************************************
                    //write out the data
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData(station.StationName, true));
                    writer.Write(Functions.writeData(market.MarketName, true));
                    writer.Write(Functions.writeData(format.FormatName, true));
                    writer.Write(Functions.writeData(localPerceptual.EVPName, true));
                    writer.Write(Functions.writeData(localPerceptual.SVPPName, true));
                    writer.Write(Functions.writeData(localPerceptual.RegionalSVPP, true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.Notes), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.FinalScreenDemo()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.FinalScreenListening()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.FinalScreenRace()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.FinalScreenGeography()), true));
                    writer.Write(Functions.writeData(localPerceptual.StationName, true));
                    switch (format.FormatID)
                    {
                        case 88: //chr
                        case 89: //rchr
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.FinalMontage()), true));
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationPersonalities), true));
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorPersonalities), true));
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationFeatures), true));
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorFeatures), true));
                            break;
                        case 9: //country
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationPersonalities), true));
                            writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorPersonalities), true));
                            break;
                        case 24: //Urban
                        case 32: //urban ac
                            break;
                        case 1: //ac
                        case 2: //hotac
                        case 31: //softac
                            break;
                    }
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationConcerts), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorConcerts), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationContest), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorContest), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.StationCommunityEvent), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(localPerceptual.CompetitorCommunityEvent), true));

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
        public static string MarkComplete(int LocalPerceptualID)
        {
            LocalPerceptual LocalPerceptual = new LocalPerceptual(LocalPerceptualID);

            if (LocalPerceptual.LocalPerceptualID == 0)
            {
                return JSON.jsonWrite(false, "Can't find Creative Testing Project");
            }

            LocalPerceptual.Update("DateProcessed", "getdate()");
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
                
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@Type", "local-perceptual-station-permission-list");
                dt = data.GetData(true, "CreativeTest.StationPermissionList");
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
                Log log = new Log("CreativeTest.StationPermissionList", Functions.WebsiteRootLocation());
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
        public void Submit()
        {
            Station station = new Station(this.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);

            this.Update("SubmittedBy", this.Name);
            this.Update("DateSubmitted", "getdate()");
            Email email = new Email(CMM.Email.CONNECT, 0);
            email.EmailRequestID = 137;  //Local Perceptual
            email.From = this.Email;
            email.CC = this.Email;
            email.Subject = format.FormatName + " Local Perceptual Client Submit: " + station.StationName;
            email.Message = "A request for Local Perceptual has been submitted<br><br>";
            email.Message += "<strong>Submitted By: </strong>" + this.Name + "<br>";
            email.Message += "<strong>Station: </strong>" + station.StationName + "<br>";
            email.Message += "<strong>Market: </strong>" + market.MarketName + "<br>";
            email.Message += "<strong>Format: </strong>" + format.FormatName + "<br>";
            email.Message += "<strong>EVP: </strong>" + this.EVPName + "<br>";
            email.Message += "<strong>Local SVPP: </strong>" + this.SVPPName + "<br>";
            email.Message += "<strong>Regional SVPP: </strong>" + this.RegionalSVPP + "<br>";
            email.Message += "<strong>Station Name: </strong>" + this.StationName + "<br>";
            email.Message += "<br>";

            /*SCREEN*/
            email.Message += "<strong>SCREEN</strong><hr>";
            email.Message += "<strong>Demo: </strong><br>" + Functions.cmm_text(this.FinalScreenDemo()) + "<br>";
            email.Message += "<strong>Listening: </strong><br>" + Functions.cmm_text(this.FinalScreenListening()) + "<br>";
            email.Message += "<strong>Race: </strong><br>" + Functions.cmm_text(this.FinalScreenRace()) + "<br>";
            email.Message += "<strong>Geography: </strong><br>" + Functions.cmm_text(this.FinalScreenGeography()) + "<br>";
            email.Message += "<br>";

            /*MONTAGE*/
            email.Message += "<strong>MONTAGE</strong><hr>";
            switch (this.MontageAgreeDisagree)
            {
                case 1: //agree  
                    email.Message += "<strong>Requested Changes: </strong>None<br><br>";
                    break;
                case 2://disagree
                    email.Message += "<strong>Requested Changes: </strong><br>" + Functions.cmm_text(this.MontageChange) + "<br><br>";
                    break;
            }

            /*PERSONALTIES*/
            email.Message += "<strong>PERSONALTIES</strong><hr>";
            email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationPersonalities) + "<br>";
            email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorPersonalities) + "<br>";
            email.Message += "<br>";

            switch (format.FormatID)
            {
                case 88: //CHR
                case 89: //RCHR
                    #region
                    email.Message += "<strong>FEATURES</strong><hr>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationFeatures) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorFeatures) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CONTESTING</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis<em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationContest) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorContest) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CONCERTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis<em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationConcerts) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorConcerts) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>COMMUNITY EVENTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis<em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationCommunityEvent) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorCommunityEvent) + "<br>";
                    email.Message += "<br>";
                    break;
                    #endregion
                case 24: //Urban:	
                case 32: //Urban AC
                    #region
                    email.Message += "<strong>CONCERTS AND EVENTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationConcerts) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorConcerts) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CONTESTING</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationContest) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorContest) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>COMMUNITY EVENTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationCommunityEvent) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorCommunityEvent) + "<br>";
                    email.Message += "<br>";
                    break;
                    #endregion
                case 1: //ac
                case 2://hot ac
                case 31://soft ac
                    #region
                    email.Message += "<strong>FEATURES</strong><hr>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationFeatures) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorFeatures) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CHRISTMAS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis<em><br>";
                    email.Message += "<strong>Does your station go all-Christmas during the holidays?: </strong>" + Functions.CBoolToText(this.StationAllChristmas) + "<br>";
                    email.Message += "<strong>Does any other station in the market go all-Christmas during the holidays?: </strong>" + Functions.CBoolToText(this.OtherStationAllChristmas) + "<br>";
                    email.Message += "<strong>Which ones: </strong><br>" + Functions.cmm_text(this.OtherStationAllChristmasWho) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CONTESTING</strong><hr>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationContest) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>ADVERTISE</strong><hr>";
                    email.Message += "<strong>Does you station advertise itself a lot? </strong>" + Functions.CBoolToText(this.StationAdvertise) + "<br>";
                    email.Message += "<strong>If so how?: </strong><br>" + Functions.cmm_text(this.StationAdvertiseHow) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>POSITIONER</strong><hr>";
                    email.Message += "<strong>Station: </strong>" + Functions.cmm_text(this.StationPositioner) + "<br>";
                    email.Message += "<strong>Competitor: </strong>" + Functions.cmm_text(this.CompetitorPositioner) + "<br>";
                    email.Message += "<br>";
                    break;
                    #endregion
                default:
                    #region
                    email.Message += "<strong>CONTESTING</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationContest) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorContest) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>CONCERTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationConcerts) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorConcerts) + "<br>";
                    email.Message += "<br>";

                    email.Message += "<strong>COMMUNITY EVENTS</strong><hr>";
                    email.Message += "<em>to be used for post-fielding data analysis</em><br>";
                    email.Message += "<strong>Station: </strong><br>" + Functions.cmm_text(this.StationCommunityEvent) + "<br>";
                    email.Message += "<strong>Competitor: </strong><br>" + Functions.cmm_text(this.CompetitorCommunityEvent) + "<br>";
                    email.Message += "<br>";
                    break;
                    #endregion
            }


            email.Message += "<strong>NOTES</strong><hr>";
            email.Message += Functions.cmm_text(this.Notes)+ "<br><br>";
            email.Message += "<br><br>";
            email.CriticalMassMediaAppID = LocalPerceptual.CriticalMassMediaAppID;
            email.Send();

        }

        public static LocalPerceptual[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LocalPerceptual[] theList = null;
            int counter = 0;
            string localFunction = "LocalPerceptual.AffectedByStation";
            try
            {
                data.StoredProcedure = "LocalPerceptual_Process";
                data.AddParam("@type", "local-perceptual-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new LocalPerceptual[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new LocalPerceptual();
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
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(LocalPerceptual.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if (personnel.ProjectSubmissionLocalPerceptualAccess)
            {
                return true;
            }

            return false;


        }
        #endregion


    }
}
