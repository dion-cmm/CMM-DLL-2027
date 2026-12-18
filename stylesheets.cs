using System;

namespace CMM
{
    public class Stylesheets
    {

        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public static string GetStylesheetCode(int _stylesheetID)
        {

            DatabaseConnect data = new DatabaseConnect();
            string _cssCode = "";

            try
            {
               
                data.StoredProcedure = "StyleSheets_Process";
                data.AddParam("@Type", "stylesheets-information");
                data.AddParam("@StyleSheetID", _stylesheetID);
                _cssCode = data.GetField("StyleSheetCode",true,"GetStylesheetCode");
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Stylesheets.GetStylesheetCode", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return _cssCode;
        }

        #endregion
    }
}
