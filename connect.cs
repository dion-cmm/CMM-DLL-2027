using System;
using System.Data;

namespace CMM
{
    public class Connect
    {
        
        public class BreakoutSummary
        {
            public BreakoutSummary() { }
            public class Breakouts
            {
                public int BreakoutID;
                public string BreakoutName = "";

                public void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", "Connect.BreakoutSummary.Breakouts.LoadRecord"));
                        this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", "Connect.BreakoutSummary.Breakouts.LoadRecord");
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("Connect.BreakoutSummary.Breakouts.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }

                public static BreakoutSummary.Breakouts[] GetBreakouts(int stationID, string startDate, string endDate)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Connect.BreakoutSummary.Breakouts[] theList = null;
                    int counter = 0;

                    try
                    {
                        
                        data.StoredProcedure = "ConnectBreakoutSummary_Process";
                        data.AddParam("@Type", "connect-breakout-breakout-list");
                        data.AddParam("@StationID", stationID);
                        data.AddParam("@StartDate", startDate);
                        data.AddParam("@EndDate", endDate);
                        dt = data.GetData(true, "Connect.BreakoutSummary.Breakouts.GetBreakouts");
                        theList = new Connect.BreakoutSummary.Breakouts[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            theList[counter] = new Connect.BreakoutSummary.Breakouts();
                            theList[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch
                    {

                    }
                    finally
                    {
                        data.Dispose();
                    }

                    return theList;
                }
            }
            public class Tests
            {

                public int TestID;
                 public string TestDate = "";
                 public string Description = "";

                public Tests() { }

                public void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.TestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestID", "Connect.BreakoutSummary.Tests.LoadRecord"));
                        this.Description = DatabaseConnect.DataRowField(row, "Description", "Connect.BreakoutSummary.Tests.LoadRecord");
                        this.TestDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "TestDate", "Connect.BreakoutSummary.Tests.LoadRecord"));
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("Connect.BreakoutSummary.Tests.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }

                public static BreakoutSummary.Tests[] GetTests(int stationID, string startDate, string endDate)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Connect.BreakoutSummary.Tests[] theList = null;
                    int counter = 0;

                    try
                    {
                        
                        data.StoredProcedure = "ConnectBreakoutSummary_Process";
                        data.AddParam("@Type", "connect-breakout-test-list");
                        data.AddParam("@StationID", stationID);
                        data.AddParam("@StartDate", startDate);
                        data.AddParam("@EndDate", endDate);
                        dt = data.GetData(true, "Connect.BreakoutSummary.Tests.GetBreakouts");
                        theList = new Connect.BreakoutSummary.Tests[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            theList[counter] = new Connect.BreakoutSummary.Tests();
                            theList[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch
                    {

                    }
                    finally
                    {
                        data.Dispose();
                    }

                    return theList;
                }
            }
            public class Data
            {
                public int TestID = 0;
                public int BreakoutID = 0;
                public int Actual = 0;

                public Data() { }

                public void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.TestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestID", "Connect.BreakoutSummary.Data.LoadRecord"));
                        this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", "Connect.BreakoutSummary.Data.LoadRecord"));
                        this.Actual = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Actual", "Connect.BreakoutSummary.Data.LoadRecord"));
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("Connect.BreakoutSummary.Data.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }
                public static BreakoutSummary.Data[] GetData(int stationID, string startDate, string endDate)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Connect.BreakoutSummary.Data[] theList = null;
                    int counter = 0;

                    try
                    {
                        
                        data.StoredProcedure = "ConnectBreakoutSummary_Process";
                        data.AddParam("@Type", "connect-breakout-data-list");
                        data.AddParam("@StationID", stationID);
                        data.AddParam("@StartDate", startDate);
                        data.AddParam("@EndDate", endDate);
                        dt = data.GetData(true, "Connect.BreakoutSummary.Data.GetBreakouts");
                        theList = new Connect.BreakoutSummary.Data[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            theList[counter] = new Connect.BreakoutSummary.Data();
                            theList[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch
                    {

                    }
                    finally
                    {
                        data.Dispose();
                    }

                    return theList;
                }
            }

        }
        public class Intranet
        {                    
            public class PageViews
            {

                public int PersonnelID = 0;
                 public string PersonnelName = "";
                public string LastViewDate = null;
                public int NumViews = 0;

                public PageViews() { }
                public void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                        this.PersonnelName = DatabaseConnect.DataRowField(row, "Name");
                        this.LastViewDate = DatabaseConnect.DataRowField(row, "LastViewDate");
                        this.NumViews = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumViews"));
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("Intranet.PageViews.LoadRecord", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                }
                public static PageViews[] GetList(int pageID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    PageViews[] theList = null;
                    int counter = 0;

                    try
                    {
                        
                        data.StoredProcedure = "Connect_PageTracker_Process";
                        data.AddParam("@Type", "connect-pagetracker-views");
                        data.AddParam("@PageID", pageID);
                        dt = data.GetData(true, "Connect.PageViews.GetList");
                        theList = new PageViews[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            theList[counter] = new PageViews();
                            theList[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch (Exception ex)
                    {
                        //*****************************************************
                        Log log = new Log("Intranet.PageViews.GetList", Functions.WebsiteRootLocation());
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
            }
        }
        
        
    }
}
