using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalConversion
    {

        public static SurveyBengalConversion.ProjectTypeList[] GetProjectTypeList()
        {
            CMM.SurveyBengalConversion.ProjectTypeList[] projectTypeList = ProjectTypeList.List();

            return projectTypeList;
        }

        public static Project[] ProjectListByProjectTypeID(int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalConversion.ProjectListByProjectTypeID()";

            try
            {

                data.StoredProcedure = "SurveyBengal_Conversion_Process";
                data.AddParam("@Type", "survey-bengal-conversion-non-converted-project-list-by-project-type");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
                    list[counter].LoadRecord(row, localFunction);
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

            return list;
        }
        public static SurveyQuestion[] GetSurveyQuestionToConvertByProjectID(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestion[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalConversion.        ";

            try
            {

                data.StoredProcedure = "SurveyBengal_Conversion_Process";
                data.AddParam("@Type", "survey-bengal-conversion-questions-to-convert-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                list = new SurveyQuestion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestion();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public static int NumQuestionsToConvertByProjectID(int projectID)
        {
            CMM.SurveyQuestion[] surveyQuestionList = GetSurveyQuestionToConvertByProjectID(projectID);

            return surveyQuestionList.Length;
        }



        public static SurveyQuestion[] SearchOldSurveyQuestionText(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestion[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalConversion.        ";

            try
            {

                data.StoredProcedure = "SurveyBengal_Conversion_Process";
                data.AddParam("@Type", "survey-bengal-conversion-search-old-questions");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                list = new SurveyQuestion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestion();
                    list[counter].LoadRecord(row);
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

            return list;
        }


        public static CMM.ResponseList[] SearchOldSurveyResponseList(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ResponseList[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalConversion.SearchOldSurveyResponseList()";

            try
            {

                data.StoredProcedure = "SurveyBengal_Conversion_Process";
                data.AddParam("@Type", "survey-bengal-conversion-search-old-response");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                list = new ResponseList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResponseList();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public class ProjectTypeList
        {
            public int NumProjects = 0;
            public CMM.ProjectType ProjectType = new ProjectType();
            
            
            public ProjectTypeList()
            {

            }

            /*************************************************************************/
            // Loaders
            /*************************************************************************/
            #region
            
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "SurveyBengalConversion.ProjectList.LoadRecord(" + function + ")";
                try
                {
                    this.NumProjects = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumProjects", localFunction));
                    int projectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", localFunction));
                    this.ProjectType = new ProjectType(projectTypeID);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            #endregion
            /*************************************************************************/

            public static ProjectTypeList[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ProjectTypeList[] list = null;
                int counter = 0;
                string localFunction = "SurveyBengalConversion.ProjectTypeList()";

                try
                {

                    data.StoredProcedure = "SurveyBengal_Conversion_Process";
                    data.AddParam("@Type", "survey-bengal-conversion-non-converted-project-type-list");
                    dt = data.GetData(true, localFunction);
                    list = new ProjectTypeList[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ProjectTypeList();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
        }

        

     
    }
}
