using System;
using System.IO;
using static System.Net.WebRequestMethods;


namespace CMM
{
    
	public class Media
	{
        //****************************************************************************************************************
        public static string FileCheckAudio(int randomNumber, int language, string audioType)
		{
			//******************************************************************************
			//This will return the randomized file for the AudioCheck
			//******************************************************************************		
			
			string fileExtension = "";
			string languagePrefix = "";
            string blurbName = "";

			switch (audioType) 
			{
				case "ogg":
					fileExtension = ".ogg";
					break;
				default:
					fileExtension = ".mp3";
					break;
			}
			
			switch (language) 
			{
				case 2:
					languagePrefix = "sp_";
					break;
				default:
					languagePrefix = "en_";
					break;
			}
			
			switch (randomNumber) 
			{
				case 1:
					blurbName = "blurbasfea21dsda";
					break;
				case 2:
					blurbName = "blurboiauso32dfd";
					break;
				case 3:
					blurbName = "blurbyyadidiadi43dfa";
					break;
				case 4:
					blurbName = "blurbyolkasd54dad";
					break;
				case 5:
					blurbName = "blurbuoaodod65dfd";
					break;
				case 6:
					blurbName = "blurbikjndjdj76fjjf";
					break;
				case 7:
					blurbName = "blurbmmnndjdu87iud";
					break;
				case 8:
					blurbName = "blurb8kgjkjdkj3kjdf98dsk";
					break;
				case 9:
					blurbName = "blurbnndsdijdad89fdd";
					break;                        
			}

            return Globals.ResearchFMAudioCheckURL() + languagePrefix + blurbName + fileExtension; 
		}
        public static string CleanFileName(string hookFile)
        {

            hookFile = Functions.cmm_replace(hookFile, ",", "_");
            hookFile = Functions.cmm_replace(hookFile, "!", "_");
            hookFile = Functions.cmm_replace(hookFile, "/", "_");
            hookFile = Functions.cmm_replace(hookFile, "\\", "_");
            return hookFile;

        }
        public static string HookNameConvert(string hookFileName, string fileType)
        {
        
    hookFileName = CleanFileName(hookFileName);
            switch (fileType)
            {
                case "wav":
                    hookFileName = Functions.cmm_replace(hookFileName, ".wav", ".wav");
                    break;
                case "mp3":
                    hookFileName = Functions.cmm_replace(hookFileName, ".wav", ".mp3");
                    break;
                case "ogg":
                    hookFileName = Functions.cmm_replace(hookFileName, ".wav", ".ogg");
                    break;
                case "prts":
                    hookFileName = "8_" + hookFileName;
                    break;
            }

            return hookFileName;
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static string DELETE_SurveyImageLink(int projectID, string filename)
        { 
            return "<img src=\"" + SurveyMediaFilePath(projectID, filename) + "\"></img>";
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        private static void CopyMediaFiles1(int projectID, int userSurveyID)
        {
            string projectPath = SurveyMediaProjectPath(projectID);
            string userSurveyProjectPath = SurveyMediaProjectPath(projectID, userSurveyID);

            //make sure we have a project folder
            if (Functions.DirectoryExists(projectPath))
            {
                //let's create a user surveuy folder if it doesn't exists already
                if (!Functions.DirectoryExists(userSurveyProjectPath))
                {
                    Functions.DirectoryCreate(userSurveyProjectPath);

                    //copy any media files
                    string[] fileEntries = Directory.GetFiles(projectPath);
                    foreach (string fileName in fileEntries)
                    {
                        FileInfo info = new FileInfo(fileName);

                        string copyFileName = userSurveyProjectPath + "\\" + info.Name;
                        Functions.FileCopy(fileName, copyFileName);
                    }
                }

            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static string SurveyMediaFilePath(int projectID, string fileName)
        {
            string mediaURL = CMM.Functions.WebsiteRootLocation();
            mediaURL += "vd-SurveyMediaFiles/";

            if (string.IsNullOrEmpty(fileName))
            {
                return mediaURL + "sample/test_montage.mp3";
            }
            else
            {
                return mediaURL + "project" + projectID + "/" + fileName;
            }

        }
        public static string SurveyMediaFilePath(int projectID, int userSurveyID, string fileName)
        {

            string mediaURL = CMM.Functions.WebsiteRootLocation();
            mediaURL += "vd-SurveyMediaFiles/";

            if (string.IsNullOrEmpty(fileName))
            {
                return mediaURL + "sample/test_montage.mp3";
            }
            else
            {
                //CopyMediaFiles(projectID, userSurveyID);
                return SurveyMediaFilePath(projectID, fileName);

            }

        }
        //****************************************************************************************************************
       
        //****************************************************************************************************************
        public static string SurveyMediaProjectPath(int projectID)
        {
            string fullPath = Globals.SurveyMediaPath() + "project" + projectID;
            return fullPath;
        }
        public static string SurveyMediaProjectPath(int projectID, int userSurveyID)
        {
           string fullPath = SurveyMediaProjectPath(projectID) + "\\" + userSurveyID;
           return fullPath;
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static Boolean SurveyMediaFileExits(int projectID, string fileName)
        {

            if (string.IsNullOrEmpty(fileName))
            {
                return true;
            }
            
            string fullPath = Globals.SurveyMediaPath() + "project" + projectID + "\\" + fileName;
            if (System.IO.File.Exists(fullPath))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public static Boolean SurveyMediaFileExits(int projectID, int userSurveyID, string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return true;
            }
        
            string fullPath = Globals.SurveyMediaPath() + "project" + projectID + "\\" + userSurveyID + "\\" + fileName;
            if (System.IO.File.Exists(fullPath))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        //****************************************************************************************************************




    } //class Media
}	//namespcae CMM