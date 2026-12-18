using System;
using System.Data;

namespace CMM
{
    public class AdminStoredProcedure
    {
        /*************************************************************************/
        public static void Add(string storedProcedureName, string processType)
        {
            return;
            string localFunction = "AdminStoredProcedure.Add()";

            //if there isn't a stored procedure name, then don't do anything
            if (string.IsNullOrEmpty(storedProcedureName))
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            
            try
            {              
                data.StoredProcedure = "AdminStoredProcedure_Process";
                data.AddParam("@Type", "admin-stored-procedure-add-log");
                data.AddParam("@StoredProcedureName", storedProcedureName);
                data.AddParam("@StoredProcedureProcess", processType);

                //only  if it's not the same stored procedure name
                //otherwise, it would be an infinite loop
                if (data.StoredProcedure != storedProcedureName)
                {
                   // data.Execute();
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
        }
    }
}
