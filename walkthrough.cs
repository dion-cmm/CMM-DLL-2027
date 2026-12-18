using System;

namespace CMM
{
	public class Walkthrough
	{

        //dion_delete - remove all things ipx

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region
        
		
        #endregion

        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region
        public static bool ByPassHooks(UserSurvey usersurvey, int surveyQuestionID)
		{
            //lets get the data for the question
            string userData = usersurvey.GetData(surveyQuestionID);

            if (userData == "BYPASS")
            {
                return true;
            }
            else
            {
                return false;
            }
		}		
		public static void SendEmail(int userSurveyID = 0)
		{
            Project project = null;
            string walkThroughNotes = Functions.FormData("WalkthroughNotes");
            int projectID = 0;
            string walkthroughBy = "";
            Personnel personnel = null;
            string individualQuestionNotes = "";

            UserSurvey userSurvey = new UserSurvey(userSurveyID);
            personnel = new Personnel(userSurvey.WalkThroughBy);
            walkthroughBy = personnel.Name;

            //get the survey record
            projectID = userSurvey.ProjectID;
            project = new Project(projectID);

		    //This will send the walkthrough notes
			try 
            {
                walkthroughBy = Functions.cmm_defaultValue(walkthroughBy, "N/A");

				//******************************************************************************
				//if we have some new notes then log it
				//******************************************************************************		
				if (!string.IsNullOrEmpty(walkThroughNotes)) 
                {
                    Project.Update(projectID, "WalkthroughNotes", walkThroughNotes);
				}


                project.LoadQuestions();
                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];

                    if (!string.IsNullOrEmpty(surveyQuestion.WalkThroughNotes))
                    {
                        if (!string.IsNullOrEmpty(individualQuestionNotes))
                        {
                            individualQuestionNotes += "<br>";
                        }

                        individualQuestionNotes += "<strong>" + surveyQuestion.StoreQuestion + ":</strong><br>";
                        individualQuestionNotes += Functions.cmm_text(surveyQuestion.WalkThroughNotes) + "<br>";

                    }
                }
				//******************************************************************************
				//reset the email values, build the email, and then send it
				//******************************************************************************		
				Email email = new Email(CMM.Email.INTRANET, 266);
                email.EmailRequestID = 122; //122 - Survey Walkthrough notes

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    email.From = personnel.Email;
                }
                else
                {
                    email.From = "no-reply@criticalmassmedia.com";
                }

                email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", project.ProjectNameFull);
                email.Message = Functions.cmm_replace(email.Message, "[WALKTHROUGH_BY_NAME]", walkthroughBy);

                //make sure there is something
                if (string.IsNullOrEmpty(walkThroughNotes))
                {
                    walkThroughNotes = "N/A";
                }
                email.Message = Functions.cmm_replace(email.Message, "[FINAL_WALKTHROUGH_NOTES]", Functions.cmm_text(walkThroughNotes));

                if (string.IsNullOrEmpty(individualQuestionNotes))
                {
                    individualQuestionNotes = "N/A";
                }
                email.Message = Functions.cmm_replace(email.Message, "[INDIVIDUAL_WALKTHROUGH_NOTES]", Functions.cmm_text(individualQuestionNotes));

                string projectLink = project.Link();
                email.Message = Functions.cmm_replace(email.Message, "[PROJECT_LINK]", projectLink);

                email.Send();
			} 
            catch (Exception ex) 
            {
                
                Log log = new Log("Walkthrough.SendEmail", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
		
		
		}
        
		public static string Header(UserSurvey usersurvey, SurveyQuestion surveyquestion)
        {
			string walkThroughHeaderHTML = "";
            string writeFinalStatus = "";
            CMM.Project project = new CMM.Project(usersurvey.ProjectID);

            try 
            {
                walkThroughHeaderHTML += "          <div class=\"row\">";
                walkThroughHeaderHTML += "              <div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>SurveyID: </strong>" + usersurvey.ProjectID;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "              <div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>Project: </strong>" + project.ProjectNameFull;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "          <div class=\"row\">";
                walkThroughHeaderHTML += "              <div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>Current Question: </strong>" + surveyquestion.StoreQuestion;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "              <div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>SQID: </strong>" + surveyquestion.SurveyQuestionID;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "           </div>";

                //we want to see if there is a final status
                //if there isn't then we will show QUALIFIED, otherwise, show the FINALSTATUS CODE
                if (string.IsNullOrEmpty(usersurvey.FinalStatus))
                {
                    writeFinalStatus = "QUALIFIED";
                }
				else
                {
                    writeFinalStatus = usersurvey.FinalStatus;
                }

                walkThroughHeaderHTML += "              <div class=\"row\"><div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>Final Status: </strong> " + writeFinalStatus;
                walkThroughHeaderHTML += "              </div></div>";

                switch (surveyquestion.SurveyQuestionTypeID) 
                {
					
					case Globals.QUESTIONTYPE_VIDEO: //Video
                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        walkThroughHeaderHTML += "<strong>Video File: </strong>" + Project.MediaFilePath(surveyquestion.ProjectID, surveyquestion.Param_Filename) + "<br>";
                        walkThroughHeaderHTML += "<strong>Second Delay: </strong>" + surveyquestion.Param_PlayLength + "<br>";
                        walkThroughHeaderHTML += "<br><br><a class=\"btn btn-primary btn-sm\" onClick=\"showButton();\">ByPass Play Delay</a>";
						break;
					case Globals.QUESTIONTYPE_IMAGE: //Image
                    case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        walkThroughHeaderHTML += "<strong>Image File: </strong>" + Project.MediaFilePath(surveyquestion.ProjectID, surveyquestion.Param_Filename) + "<br>";
						break;
					case Globals.QUESTIONTYPE_AUDIO:   //8
                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    case Globals.QUESTIONTYPE_HOOKLIST:
                        walkThroughHeaderHTML += "<strong>Audio File: </strong>" + surveyquestion.MediaFile + "<br>";
                        walkThroughHeaderHTML += "<strong>Second Delay: </strong>" + surveyquestion.Param_PlayLength + "<br>";
                        walkThroughHeaderHTML += "<br><br><a class=\"btn btn-primary\" onClick=\"showButton();\">ByPass Play Delay</a>";
						break;
					default:
						break;
				}//switch

                walkThroughHeaderHTML += "<br>";
                walkThroughHeaderHTML += "<div class=\"row\" id=\"walkthrough-notes-message\" style=\"display: none;\">";
                walkThroughHeaderHTML += "  <div class=\"col-xl-10 offset-xl-1 text-center alert alert-success\">Notes have been updated</div>";
                walkThroughHeaderHTML += "</div>";
                walkThroughHeaderHTML += "<br>";
                walkThroughHeaderHTML += "   <div class=\"row\">";
                walkThroughHeaderHTML += "      <div class=\"col-12 col-xl-9 text-center\">";
                walkThroughHeaderHTML += "          <div class=\"card card-fgp\">";
                walkThroughHeaderHTML += "              <div class=\"card-header\">Walkthrough Notes</div>";
                walkThroughHeaderHTML += "              <div class=\"card-body\">";
                walkThroughHeaderHTML += "                  <textarea name=\"walkthrough_notes\" id=\"walkthrough_notes_" + surveyquestion.SurveyQuestionID + "\" class=\"form-control\" rows=\"5\" onChange=\"walkthroughUpdate('" + usersurvey.UserSurveyID1 + "', '" + usersurvey.UserSurveyID2 + "', " + surveyquestion.SurveyQuestionID + ");\">" + surveyquestion.WalkThroughNotes + "</textarea>";
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "      </div>";
                walkThroughHeaderHTML += "      <div class=\"col-12 col-xl-3 text-center\">";
                walkThroughHeaderHTML += "          <span class=\"d-block d-xl-none\"><br></span>";
                      walkThroughHeaderHTML += "          <div class=\"card card-fgp\">";
                walkThroughHeaderHTML += "              <div class=\"card-header\">Walkthrough Options</div>";
                walkThroughHeaderHTML += "              <div class=\"card-body text-center\">";

                if (usersurvey.WalkThroughShowOptionValues)
                {
                    walkThroughHeaderHTML += "              <button type=\"button\" class=\"btn btn-fgp\" onClick=\"walkthroughShowOptionValues(" + usersurvey.UserSurveyID + ",0);\">Hide Option Values</button>";

                }
                else
                {
                    walkThroughHeaderHTML += "              <button type=\"button\" class=\"btn btn-fgp\" onClick=\"walkthroughShowOptionValues(" + usersurvey.UserSurveyID + ",1);\">Show Option Values</button>";
                }
                walkThroughHeaderHTML += "                  <hr>";
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "      </div>";
                walkThroughHeaderHTML += "  </div>";
            }
            catch (Exception ex) 
			{
                Console.WriteLine(ex.Message);

            } 
			return walkThroughHeaderHTML;
        }

        public static string Header2023(UserSurvey userSurvey, SurveyQuestion surveyQuestion)
        {
            string walkThroughHeaderHTML = "";
            string writeFinalStatus = "";
            CMM.Project project = new CMM.Project(userSurvey.ProjectID);

            try
            {
                walkThroughHeaderHTML += "          <div class=\"row\">";
                walkThroughHeaderHTML += "              <div class=\"col-12\">";
                walkThroughHeaderHTML += "                  <strong>Project: </strong>" + project.ProjectNameFull;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "          <div class=\"row\">";
                walkThroughHeaderHTML += "              <div class=\"col-12\">";
                walkThroughHeaderHTML += "                  <strong>Current Question: </strong>" + surveyQuestion.StoreQuestion;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "          <div class=\"row\">";
                walkThroughHeaderHTML += "              <div class=\"col-12\">";
                walkThroughHeaderHTML += "                  <strong>SQID: </strong>" + surveyQuestion.SurveyQuestionID;
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "           </div>";

                //we want to see if there is a final status
                //if there isn't then we will show QUALIFIED, otherwise, show the FINALSTATUS CODE
                if (string.IsNullOrEmpty(userSurvey.FinalStatus))
                {
                    writeFinalStatus = "QUALIFIED";
                }
                else
                {
                    writeFinalStatus = userSurvey.FinalStatus;
                }

                walkThroughHeaderHTML += "              <div class=\"row\"><div class=\"col-12 col-xl-6 text-left\">";
                walkThroughHeaderHTML += "                  <strong>Final Status: </strong> " + writeFinalStatus;
                walkThroughHeaderHTML += "              </div></div>";

                switch (surveyQuestion.SurveyQuestionTypeID)
                {

                    case Globals.QUESTIONTYPE_VIDEO: //Video
                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        walkThroughHeaderHTML += "<strong>Video File: </strong>" + Project.MediaFilePath(surveyQuestion.ProjectID, surveyQuestion.Param_Filename) + "<br>";
                        walkThroughHeaderHTML += "<strong>Second Delay: </strong>" + surveyQuestion.Param_PlayLength + "<br>";
                        walkThroughHeaderHTML += "<br><br><a class=\"btn btn-primary btn-sm\" onClick=\"showButton();\">ByPass Play Delay</a>";
                        break;
                    case Globals.QUESTIONTYPE_IMAGE: //Image
                    case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        walkThroughHeaderHTML += "<strong>Image File: </strong>" + Project.MediaFilePath(surveyQuestion.ProjectID, surveyQuestion.Param_Filename) + "<br>";
                        break;
                    case Globals.QUESTIONTYPE_AUDIO:   //8
                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    case Globals.QUESTIONTYPE_HOOKLIST:
                        walkThroughHeaderHTML += "<strong>Audio File: </strong>" + surveyQuestion.MediaFile + "<br>";
                        walkThroughHeaderHTML += "<strong>Second Delay: </strong>" + surveyQuestion.Param_PlayLength + "<br>";
                        walkThroughHeaderHTML += "<br><br><a class=\"btn btn-primary\" onClick=\"showButton();\">ByPass Play Delay</a>";
                        break;
                    default:
                        break;
                }//switch

                walkThroughHeaderHTML += "<br>";
                walkThroughHeaderHTML += "<div class=\"row\" id=\"walkthrough-notes-message\" style=\"display: none;\">";
                walkThroughHeaderHTML += "  <div class=\"col-xl-10 offset-xl-1 text-center alert alert-success\">Notes have been updated</div>";
                walkThroughHeaderHTML += "</div>";
                walkThroughHeaderHTML += "<br>";
                walkThroughHeaderHTML += "   <div class=\"row\">";
                walkThroughHeaderHTML += "      <div class=\"col-12  text-center\">";
                walkThroughHeaderHTML += "          <div class=\"card card-fgp\">";
                walkThroughHeaderHTML += "              <div class=\"card-header\">Walkthrough Notes</div>";
                walkThroughHeaderHTML += "              <div class=\"card-body\">";
                walkThroughHeaderHTML += "                  <textarea name=\"walkthrough_notes\" id=\"walkthrough_notes_" + surveyQuestion.SurveyQuestionID + "\" class=\"form-control\" rows=\"5\" onChange=\"walkthroughUpdate('" + userSurvey.UserSurveyID1 + "', '" + userSurvey.UserSurveyID2 + "', " + surveyQuestion.SurveyQuestionID + ");\">" + surveyQuestion.WalkThroughNotes + "</textarea>";
                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "      </div>";
          

                walkThroughHeaderHTML += "              </div>";
                walkThroughHeaderHTML += "          </div>";
                walkThroughHeaderHTML += "      </div>";
                walkThroughHeaderHTML += "  </div>";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return walkThroughHeaderHTML;
        }
        public static string UpdateNotes(int userSurveyID, object tempSurveyQuestionID, object tempWalkthroughNotes, object tempWalkthroughNotesProjectLead)
        {
            Personnel personnel = null;
            string changedBy = "";
            int surveyQuestionID = Functions.cmm_cint(tempSurveyQuestionID);
            string walkthroughNotes = Functions.cmm_left(Functions.cmm_cstr(tempWalkthroughNotes),4000);
            string walkthroughProjectLeadNotes = Functions.cmm_left(Functions.cmm_cstr(tempWalkthroughNotesProjectLead), 4000);
            
            if ((userSurveyID == 0) | (surveyQuestionID == 0))
            {
                return "";
            }

            UserSurvey usersurvey = new UserSurvey(userSurveyID);
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

            if (usersurvey.WalkThroughBy > 0)
            {
                personnel = new Personnel(usersurvey.WalkThroughBy);
                changedBy = personnel.Name;
            }
        
            changedBy = Functions.cmm_defaultValue(changedBy,"N/A");
            surveyQuestion.Update("WalkThroughNotes",walkthroughNotes,true);
            surveyQuestion.Update("WalkThroughNotesProjectLead", walkthroughProjectLeadNotes,true);
            return "";
        }

        #endregion



    } //class Walkthrough
}	//namespcae CMM