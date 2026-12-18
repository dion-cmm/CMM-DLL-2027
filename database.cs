using DocumentFormat.OpenXml.Office.Word;
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CMM
{
    public class Data
    {
        /************************************************************************************************/
        //GetData Options
        /************************************************************************************************/
        #region
        public static string GetData(int tableID, string fieldName, int recordID)
        {
            AdminTable table = new AdminTable(tableID);         
            string returnValue = GetData(table, fieldName, recordID);
            return returnValue;
        }
        public static string GetData(AdminTable table, string fieldName, int recordID)
        {

            //let's get a database class and set the values				
            DatabaseConnect database = new DatabaseConnect();
            string sql = "";
            string returnValue = "";

            if (!string.IsNullOrEmpty(fieldName))
            {
                //build the SQL
                sql = "SELECT " + fieldName + " FROM " + table.TableName + " WHERE (" + table.UniqueFieldID + " = @UniqueID)";
                try
                {
                    database.SQL = sql;
                    database.AddParam("@UniqueID", recordID);
                    returnValue = Functions.cmm_cstr(database.GetField(fieldName, true, "GetData(" + table.TableName + ", " + table.UniqueFieldID + ", " + fieldName + ")"));
                }
                catch (Exception ex)
                {

                    Log log = new Log("Data.GetData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.AddNote("tableID", table.TableID);
                    log.AddNote("fieldName", fieldName);
                    log.AddNote("recordID", recordID);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }
            else
            {
                returnValue = "Error!";
            }
            return returnValue;
        }
        #endregion

        /************************************************************************************************/
        //Update Data
        /************************************************************************************************/
        #region
        public static void UpdateField(AdminField field, int recordID, object oFieldValue, int tableID, string fieldName)
        {
            //tableID and fieldName are only brought in for error checking purposes
            string fieldValue = CMM.Functions.cmm_cstr(oFieldValue);
            AdminTable table = new AdminTable(field.TableID);
            bool isBoolean = false;
            string previousValue = "";
            string sql = "";

            //make sure we have a table name
            if (table.TableID == 0)
            {
                Log logNoTable = new Log("Data.UpdateField(1)", Functions.WebsiteRootLocation());
                logNoTable.AddNote("Error", "No Table Exists");
                logNoTable.AddNote("FieldID", field.FieldID);
                logNoTable.AddNote("Field.FieldName", field.FieldName);
                logNoTable.AddNote("tableID", tableID);
                logNoTable.AddNote("fieldName", fieldName);
                logNoTable.sendEmail = true;
                logNoTable.ErrorLog();
                return;

            }

            //make sure we ahvea field name
            if (string.IsNullOrEmpty(field.FieldName))
            {

                Log logNoTable = new Log("Data.UpdateField(2)", Functions.WebsiteRootLocation());
                logNoTable.AddNote("Error", "No FieldName");
                logNoTable.AddNote("field.FieldID", field.FieldID);
                logNoTable.AddNote("table.TableID", table.TableID);
                logNoTable.AddNote("tableID", tableID);
                logNoTable.AddNote("fieldName", fieldName);
                logNoTable.sendEmail = true;
                logNoTable.ErrorLog();
                return;

            }

            //if it'a a boolean convert to boolean number
            if (oFieldValue is bool)
            {
                isBoolean = true;
                fieldValue = Functions.CBoolToNumber(fieldValue);
            }

            //******************************************************************************
            //if we want to track the changes (both table and field), let's get the original value first
            //******************************************************************************
            if ((field.TrackChanges) && (table.TrackChanges))
            {
                previousValue = Data.GetData(table.TableID, field.FieldName, recordID);
                //check to see if it's a boolean value
                if (isBoolean)
                {
                    previousValue = CMM.Functions.CBoolToNumber(previousValue);
                }

                //******************************************************************************
                //if no difference then don't do anything           
                //******************************************************************************
                if (previousValue == fieldValue)
                {
                    return;
                }
            }


            //******************************************************************************
            //of the field just in case
            //******************************************************************************
            fieldValue = Functions.cmm_replace(fieldValue, "!amp!", "&");
            fieldValue = Functions.cmm_cstr(fieldValue);

            //******************************************************************************
            //now depending on the field value we want to build a little different query
            //******************************************************************************
            try
            {
                sql = "SET NOCOUNT ON;" + System.Environment.NewLine;
                sql += "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; " + System.Environment.NewLine;

                switch (fieldValue)
                {
                    case "":
                        sql += "UPDATE " + table.TableName + " SET " + field.FieldName + " = NULL WHERE (" + table.UniqueFieldID + " = @UniqueID)";
                        break;
                    case "getdate()":
                        sql += "UPDATE " + table.TableName + " SET " + field.FieldName + " = getdate() WHERE (" + table.UniqueFieldID + " = @UniqueID)";
                        break;
                    default:
                        sql += "UPDATE " + table.TableName + " SET " + field.FieldName + " = @UpdateValue WHERE (" + table.UniqueFieldID + " = @UniqueID)";
                        break;
                }



                //let's get a database class and set the values				
                DatabaseConnect database = new DatabaseConnect();
                database.SQL = sql;
                database.AddParam("@UpdateValue", fieldValue);
                database.AddParam("@UniqueID", recordID);
                database.AddParam("@FieldName", field.FieldName);
                database.Execute();

                //if all is well, let's log the changes
                if (field.TrackChanges)
                {

                    ChangeLog(field.FieldID, recordID, previousValue, fieldValue);
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Data.UpdateField", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.AddNote("FieldID", field.FieldID);
                log.sendEmail = true;
                log.ErrorLog();

            }

        }
        public static void UpdateField(int tableID, string fieldName, int recordID, object oFieldValue, bool trackChanges = true)
        {
            //get the field
            AdminField field = new AdminField(tableID, fieldName);
            UpdateField(field, recordID, oFieldValue, tableID, fieldName);
        }
        #endregion


        /************************************************************************************************/
        //Change Log
        /************************************************************************************************/
        public static void ChangeLog(int fieldID, int uniqueID, object previousValue, object newValue)
        {


            string changedBy = Functions.CurrentUser();

            //******************************************************************************
            //This run the stored procedure that tracks the changes
            //******************************************************************************
            DatabaseConnect database = new DatabaseConnect();

            try
            {

                if (previousValue.ToString() == "getdate()")
                {
                    previousValue = DateTime.Now;
                }

                if (newValue.ToString() == "getdate()")
                {
                    newValue = DateTime.Now;
                }

                database.StoredProcedure = "ChangeLog_Process";
                database.AddParam("@Type", "changelog-update");
                database.AddParam("@UniqueID", uniqueID);
                database.AddParam("@FieldID", fieldID);
                database.AddParam("@DataBefore", previousValue.ToString());
                database.AddParam("@DataAfter", newValue.ToString());
                database.AddParam("@ChangedBy", changedBy);
                database.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("Data.ChangeLog", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }

            return;
        }
    }//Data

    public class DatabaseConnect
    {

        //****************************************************************************************************************
        //                                                   VARIABLES
        //****************************************************************************************************************
        #region
        public ArrayList Params = new ArrayList();
        public bool Success;
        public string ErrorMessage;
        public string StoredProcedure;
        public string SQL;
        public string Json;
        public bool SendErrorMessage = true;
        #endregion


        //****************************************************************************************************************
        //                                                   Initializer
        //****************************************************************************************************************
        #region

        public DatabaseConnect()
        {
            StoredProcedure = "";
            SQL = "";
        }

        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region
        public void Dispose()
        {
            //1.19.26
            //doesn't do anything, but removing this causes about 2300+ errors
        }
        public static string DatabaseConnectionString()
        {
            //******************************************************************************
            //Get the database Connection string
            //******************************************************************************		
            string connectionString = Globals.DatabaseConnectionString;
            return connectionString;
        }
        public static string DataRowField(DataRow row, string fieldName, string function = "")
        {
            string _fieldData = "";

            try
            {
                _fieldData = Functions.cmm_cstr(row[fieldName]);
            }
            catch (Exception ex)
            {

                Log log = new Log("Database.DataRowField", Functions.WebsiteRootLocation());
                log.AddNote("Function", function);
                log.AddNote("Error", ex.Message);
                log.AddNote("FieldName", fieldName);
                log.sendEmail = true;
                log.ErrorLog();

            }

            return _fieldData;
        }

        #endregion

        //****************************************************************************************************************
        //                                               SQL PARAM OPTIONS
        //****************************************************************************************************************
        #region
        public void AddParam(string paramName, object paramValue)
        {
            Params.Add(new SQLParams(paramName, paramValue.ToString()));
        }
        private string ExpandParams()
        {
            string writeParams = "";

            //this will loop through any Params	
            foreach (SQLParams p in Params)
            {
                writeParams += "(" + p.ParamName + ", " + p.ParamValue + ")\n\r";
            }

            return writeParams;
        }
        #endregion

        //****************************************************************************************************************
        //                                              DATABASE CALLS
        //****************************************************************************************************************
        #region
        public void Execute(bool sendEmail = true)
        {
            //=================================================================================
            //this will bring in all the values set up for this Database Class
            //and exute it and store all the data into a DataTable and return it
            //=================================================================================

            using (SqlConnection connect = new SqlConnection(DatabaseConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {

                    //check to see if it is setup to run a stored procedure
                    //and assing the settings
                    connect.Open();
                    if (this.StoredProcedure != "")
                    {
                        cmd.CommandText = this.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                    }
                    else
                    {
                        //otherwise let's check the SQL statement
                        if (!string.IsNullOrEmpty(this.SQL))
                        {
                            cmd.CommandText = this.SQL;
                        }
                    }

                    //finish setting up the connection settings
                    cmd.Connection = connect;

                    //make sure it doesn't timeout (ZERO - means forever)
                    cmd.CommandTimeout = 0;


                    try
                    {
                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            //Do some action per ParameterTest 
                            cmd.Parameters.AddWithValue(p.ParamName, p.ParamValue);

                            //1.19.26 - Track the use of this stored procedure
                            if ((p.ParamName == "@Type") && (cmd.CommandType == CommandType.StoredProcedure))
                            {
                                CMM.AdminStoredProcedure.Add(cmd.CommandText, p.ParamValue);
                            }
                        }

                        this.Success = true;
                        cmd.ExecuteNonQuery();
                        this.Json = JSON.jsonWrite(true, "success");
                    }
                    catch (Exception ex)
                    {

                        if (SendErrorMessage)
                        {

                            Log log = new Log("Database.Execute", Functions.WebsiteRootLocation());
                            log.AddNote("Error", ex.Message);
                            this.ErrorMessage = ex.Message;
                            this.Success = false;
                            this.Json = JSON.jsonWrite(false, ex.Message);

                            //add some detail to the error log
                            if (StoredProcedure != "")
                            {
                                log.AddNote("StoredProcedure", StoredProcedure);
                            }
                            else
                            {
                                log.AddNote("SQL", SQL);
                            }
                            log.AddNote("Params:", ExpandParams());
                            log.sendEmail = sendEmail;
                            log.ErrorLog();
                        }

                    }
                    finally
                    {
                    }
                }//using command

            }//using connect

            return;

        }
       
        public DataTable GetData(bool sendEmail, string function)
        {
            //=================================================================================
            //this will bring in all the values set up for this Database Class
            //and exute it and store all the data into a DataTable and return it
            //=================================================================================


            DataTable dt = new DataTable();
            using (SqlConnection connect = new SqlConnection(DatabaseConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    if (this.StoredProcedure != "")
                    {
                        cmd.CommandText = this.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                    }
                    else
                    {
                        if (SQL != "")
                        {
                            cmd.CommandText = SQL;
                        }
                    }
                    cmd.Connection = connect;
                    cmd.CommandTimeout = 0;

                    try
                    {
                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            //Do some action per ParameterTest 
                            cmd.Parameters.AddWithValue(p.ParamName, p.ParamValue);


                            //1.19.26 - Track the use of this stored procedure
                            if ((p.ParamName == "@Type") && (cmd.CommandType == CommandType.StoredProcedure))
                            {
                                CMM.AdminStoredProcedure.Add(cmd.CommandText, p.ParamValue);
                            }
                        }

                        connect.Open();
                        // Define the data adapter and fill the dataset 
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        connect.Close();
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("Database.GetData", Functions.WebsiteRootLocation());
                        log.AddNote("CommandText", cmd.CommandText);
                        log.AddNote("Error", ex.Message);
                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            log.AddNote("Param: " + p.ParamName, p.ParamValue);
                        }
                        log.sendEmail = true;
                        log.ErrorLog();
                    }


                }//using sqlCommand
            }//using


            return dt;
        }
        public string GetField(string fieldName, bool sendEmail, string function)
        {
            //This will execute the values for the class and then it 
            //will return the value of the field name

            //first we will execute the process to get the DataTable results
            DataTable data = GetData(sendEmail, "Function: " + function);
            string fieldData = "";


            try
            {
                //this will loop through all the rows of the data
                foreach (DataRow row in data.Rows)
                {
                    fieldData = row[fieldName].ToString();
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Database.GetField", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                this.ErrorMessage = ex.Message;
                this.Success = false;
                log.sendEmail = true;
                log.ErrorLog();
                fieldData = "Error!";
            }
            finally
            {
            }

            return fieldData;
        }
        public int NewID(bool sendEmail = true)
        {
            int newID = 0;

            using (SqlConnection cnData = new SqlConnection(DatabaseConnectionString()))
            {
                using (SqlCommand cmdData = new SqlCommand())
                {
                    try
                    {
                        cnData.Open();
                        cmdData.Connection = cnData;
                        if (StoredProcedure != "")
                        {
                            cmdData.CommandText = StoredProcedure;
                            cmdData.CommandType = CommandType.StoredProcedure;
                        }
                        else
                        {
                            //otherwise let's check the SQL statement
                            if (SQL != "")
                            {
                                cmdData.CommandText = SQL;
                            }
                        }

                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            //Do some action per ParameterTest 
                            cmdData.Parameters.AddWithValue(p.ParamName, p.ParamValue);

                            //1.19.26 - Track the use of this stored procedure
                            if ((p.ParamName == "@Type") && (cmdData.CommandType == CommandType.StoredProcedure))
                            {
                                CMM.AdminStoredProcedure.Add(cmdData.CommandText, p.ParamValue);
                            }
                        }

                        SqlParameter pOutput = new SqlParameter("@new_ID", SqlDbType.Int);
                        pOutput.Direction = ParameterDirection.Output;
                        cmdData.Parameters.Add(pOutput);
                        cmdData.ExecuteNonQuery();
                        newID = Functions.cmm_cint(cmdData.Parameters["@new_id"].Value);
                        this.Json = JSON.jsonWrite(true, "success", "ID: " + newID);
                    }
                    catch (Exception ex)
                    {
                        Log errorLog = new Log("Database.NewID", Functions.WebsiteRootLocation());
                        errorLog.AddNote("Error", ex.Message);
                        errorLog.AddNote("Command", cmdData.CommandText);

                        foreach (SQLParams p in Params)
                        {
                            errorLog.AddNote(p.ParamName, p.ParamValue);
                        }
                        errorLog.sendEmail = true;
                        errorLog.ErrorLog();
                        this.Json = JSON.jsonWrite(false, ex.Message);
                    }
                }//using command
            }//using ocnnection

            return newID;
        }
        #endregion

        //****************************************************************************************************************
        //                                              DION_DELETE
        //****************************************************************************************************************
        #region
        public DataTable DION_DELETE_GetDataReader(bool sendEmail, string function)
        {
            //=================================================================================
            //this will bring in all the values set up for this Database Class
            //and exute it and store all the data into a DataTable and return it
            //=================================================================================

            DataTable dt = new DataTable();
            int numRows = 0;
            using (SqlConnection connect = new SqlConnection(DatabaseConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    if (StoredProcedure != "")
                    {
                        cmd.CommandText = this.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                    }
                    else
                    {
                        if (SQL != "")
                        {
                            cmd.CommandText = SQL;
                        }
                    }
                    cmd.Connection = connect;
                    cmd.CommandTimeout = 0;

                    try
                    {
                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            //Do some action per ParameterTest 
                            cmd.Parameters.AddWithValue(p.ParamName, p.ParamValue);

                            //1.19.26 - Track the use of this stored procedure
                            if ((p.ParamName == "@Type") && (cmd.CommandType == CommandType.StoredProcedure))
                            {
                                CMM.AdminStoredProcedure.Add(cmd.CommandText, p.ParamValue);
                            }
                        }

                        connect.Open();

                        // Read data by using Execute Reader
                        SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                        connect.Close();
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("Database.GetDataReader", Functions.WebsiteRootLocation());
                        log.AddNote("CommandText", cmd.CommandText);
                        log.AddNote("Error", ex.Message);
                        //this will loop through any Params	
                        foreach (SQLParams p in Params)
                        {
                            log.AddNote("Param: " + p.ParamName, p.ParamValue);
                        }
                        log.sendEmail = true;
                        log.ErrorLog();
                    }
                }//using sqlCommand

                numRows = dt.Rows.Count;
            }//using

            return dt;
        }
        public static DataTable DION_DELETE_FilterTable(DataTable _table, string _filter)
        {
            DataTable dtReturn = null;
            string[] _filterArray = Functions.Split(_filter, ",");

            if (_filter != "")
            {
                dtReturn = _table.Select().CopyToDataTable();

                for (int counter = 0; counter < _filterArray.Length; counter++)
                {
                    DataTable _temp = dtReturn.Select(_filterArray[counter]).CopyToDataTable();
                    dtReturn = null;
                    dtReturn = _temp.Select().CopyToDataTable();
                }

                return dtReturn;

            }
            else
            {
                //if there is no filter then just return
                return _table;
            }
        }
        public int DION_DELETE_Count(bool sendEmail = true)
        {
            //This will execute the values for the class and then it 
            //will return the value of the field name

            //first we will execute the process to get the DataTable results
            DataTable data = GetData(sendEmail, "Function: Count");
            int numRecords = 0;

            try
            {
                numRecords = data.Rows.Count;
            }
            catch (Exception ex)
            {

                Log log = new Log("Database.Count", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
            finally
            {
            }

            return numRecords;
        }
        public static bool DION_DELETE_UpdateChangeLog(string tableType, long uniqueID, string fieldName, object previousValue, object newValue, string changedBy, bool logChanges)
        {

            //if they are the same, then no sense in changing
            if (previousValue.ToString() == newValue.ToString())
            {
                return false;
            }

            // then we want to return that we still
            // want to make the change
            if (logChanges == false)
            {
                return true;
            }

            //******************************************************************************
            //This run the stored procedure that tracks the changes
            //******************************************************************************
            DatabaseConnect database = new DatabaseConnect();

            if (changedBy == "")
            {
                changedBy = "N/A";
            }
            try
            {
                database.StoredProcedure = "ChangeLog_Process";
                database.AddParam("@Type", "changelog-update");
                database.AddParam("@ChangeType", tableType);
                database.AddParam("@UniqueID", uniqueID);
                database.AddParam("@FieldName", fieldName);
                database.AddParam("@DataBefore", previousValue.ToString());
                database.AddParam("@DataAfter", newValue.ToString());
                database.AddParam("@ChangedBy", changedBy);
                database.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("Amazon.UpdateChangeLog", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }

            return true;
        }

        #endregion

        


        public struct SQLParams
        {
            public string ParamName;
            public string ParamValue;

            public SQLParams(string paramName, string paramValue)
            {
                this.ParamName = paramName;
                this.ParamValue = paramValue;
            }
        }

    } 
    
    //class DatabaseConnect
}	//namespcae CMM