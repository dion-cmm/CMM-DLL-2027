using System;
using System.Data;

namespace CMM
{
    public class AdminSQLServer
    {
        /*************************************************************************/
        public static string[] TableFieldNameListFromSQL(string tableName)
        {
            string localFunction = "AdminSQLServer.TableFieldNameListFromSQL()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string[] theList = new string[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-table-field-list-in-sql");
                data.AddParam("@TableName", tableName);
                dt = data.GetData(true, localFunction);
                theList = new string[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = DatabaseConnect.DataRowField(row, "ColumnName", localFunction);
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
        public static bool FieldExistsInSQLServer(string fieldName, string tableName, string[] fieldList = null)
        {
            fieldName = Functions.LowerCase(fieldName);

            if (fieldList == null)
            {
                fieldList = TableFieldNameListFromSQL(tableName);
            }

            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                string tableFieldName = Functions.LowerCase(fieldList[counter]);

                if (tableFieldName == fieldName)
                {
                    return true;
                }

            }

            return false;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string[] TableListFromSQL()
        {
            string localFunction = "AdminSQLServer.TableListFromSQL()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string[] theList = new string[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminTable_Process";
                data.AddParam("@Type", "admin-table-list-ing-sql");
                dt = data.GetData(true, localFunction);
                theList = new string[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = DatabaseConnect.DataRowField(row, "TableName", localFunction);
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
        public static bool TableExistsInSQLServer(string tableName, string[] tableList = null)
        {
            tableName = Functions.LowerCase(tableName);

            if (tableList == null)
            {
                tableList = TableListFromSQL();
            }

            for (int counter = 0; counter < tableList.Length; counter++)
            {
                string sqlTableName = Functions.LowerCase(tableList[counter]);

                if (tableName == sqlTableName)
                {
                    return true;
                }

            }

            return false;
        }
        /*************************************************************************/

        public class DataSpace
        {
             public string TableName = "";
            public int NumRows = 0;
            public double TotalSpaceKB = 0;
            public double TotalSpaceMB = 0;
            public double TotalSpaceGB = 0;

            public DataSpace()
            {

            }
           
           
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AdminSQLServer.DataSpace.LoadRecord()";

                try
                {
                    this.TableName = DatabaseConnect.DataRowField(row, "TableName", function);
                    this.NumRows = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RowCounts", function));
                    this.TotalSpaceKB = CMM.Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TotalSpaceKB", function));
                    this.TotalSpaceMB = CMM.Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TotalSpaceMB", function));
                    this.TotalSpaceGB = CMM.Functions.cmm_csng(Functions.ConvertKilobytesToGigabytes(this.TotalSpaceKB));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static DataSpace[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                DataSpace[] theList = null;
                string localFunction = "AdminSQLServer.DataSpace.LoadRecord()";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "AdminSQLServer_Process";
                    data.AddParam("@Type", "admin-sql-server-dataspace");
                    dt = data.GetData(true, "LocalPerceptual.List()");
                    data.Dispose();
                    theList = new DataSpace[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new DataSpace();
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
                }

                return theList;

            }
        }
        public class IndexSpace
        {
             public string TableName = "";
            public string IndexName = "";
            public int IndexID = 0;
            public double IndexSizeKB = 0;
            public double IndexSizeMB = 0;
            public double IndexSizeGB = 0;

            public IndexSpace()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AdminSQLServer.IndexSpace.LoadRecord()";

                try
                {
                    this.TableName = DatabaseConnect.DataRowField(row, "TableName", function);
                    this.IndexName = DatabaseConnect.DataRowField(row, "IndexName", function);
                    this.IndexID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IndexID", function));
                    this.IndexSizeKB = CMM.Functions.cmm_csng(DatabaseConnect.DataRowField(row, "IndexSizeKB", function));
                    this.IndexSizeMB = Functions.ConvertKilobytesToMegabytes(this.IndexSizeKB);
                    this.IndexSizeGB = Functions.ConvertKilobytesToGigabytes(this.IndexSizeKB);                    
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static IndexSpace[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                IndexSpace[] theList = null;
                string localFunction = "AdminSQLServer.IndexSpace.LoadRecord()";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "AdminSQLServer_Process";
                    data.AddParam("@Type", "admin-sql-server-index-space");
                    dt = data.GetData(true, localFunction);
                    data.Dispose();
                    theList = new IndexSpace[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new IndexSpace();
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
                    dt.Dispose();
                }

                return theList;

            }
        }

        public class ProcessesRunning
        {
            public string Query = "";
            public string ParentQuery = "";

            public ProcessesRunning()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AdminSQLServer.ProcessesRunning.LoadRecord()";

                try
                {
                    this.Query = DatabaseConnect.DataRowField(row, "Query", function);
                    this.ParentQuery = DatabaseConnect.DataRowField(row, "ParentQuery", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static ProcessesRunning[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ProcessesRunning[] theList = null;
                string localFunction = "AdminSQLServer.ProcessesRunning.List()";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "AdminSQLServer_Process";
                    data.AddParam("@Type", "admin-sql-server-current-processes");
                    dt = data.GetData(true, localFunction);
                    data.Dispose();
                    theList = new ProcessesRunning[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ProcessesRunning();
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
                    dt.Dispose();
                }

                return theList;

            }
        }
    }
}
