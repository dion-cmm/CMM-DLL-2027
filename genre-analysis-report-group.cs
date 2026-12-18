using CMM.GSelectorCodingWebService;
using CMM.TallyService;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class GenreAnalysisReportGroup
    {
        /**************************************************************************/
        public const int MasterTableID = 594;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportGroupID = 0;
        public int GenreAnalysisReportID = 0;
        public string GroupName = "";
        public int GroupTypeID = 1;
        public int ShowOrder = 0;
        /**************************************************************************/

        /**************************************************************************/
        public CMM.GenreAnalysisReportGroupStation[] GroupStationList = null;
        public CMM.GenreAnalysisReport.DateRange DateRange = null;
        public CMM.NPG.Song[] GroupSongList = null;
        public GenreAnalysisReport.GenreData[] GenreDataList = null;
        public GenreAnalysisReport.BroadGenreData[] GenreBroadDataList = null;
        public GenreAnalysisReport.EraData[] EraDataList = null;
        /**************************************************************************/

        /**************************************************************************/
        public int MasterGroup = 0;
        public int SubGroup = 0;
        public int ChartColumnStart = 0;
        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion
        /************************************************************************************************/
        /**************************************************************************/
        public GenreAnalysisReportGroup()
        {

        }
        public GenreAnalysisReportGroup(int genreAnalysisReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysis()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReportGroup_Process";
                data.AddParam("@Type", "genre-analysis-report-group-information");
                data.AddParam("@GenreAnalysisReportGroupID", genreAnalysisReportGroupID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "GenreAnalysisReportGroup.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportGroupID"));
                this.GenreAnalysisReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportID"));
                this.GroupName = DatabaseConnect.DataRowField(row, "GroupName");
                this.GroupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GroupTypeID"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        /**************************************************************************/

        /**************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportGroup_Process";
                data.AddParam("@Type", "genre-analysis-report-group-add");
                data.AddParam("@GenreAnalysisReportID", this.GenreAnalysisReportID);
                data.AddParam("@GroupTypeID", this.GroupTypeID);
                data.AddParam("@GroupName", this.GroupName);
                this.GenreAnalysisReportGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisReportGroupID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportGroupID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }
        public static string AddForm()
        {
            int groupTypeID = CMM.Functions.FormDataNumber("StationGroupType");
            int genreAnalysisReportID = CMM.Functions.FormDataNumber("GenreAnalysisReportID");
            int genreAnalysisReportGroupID = CMM.Functions.FormDataNumber("GenreAnalysisReportGroupID");
            CMM.GenreAnalysisReportGroup reportGroup = new GenreAnalysisReportGroup();
            CMM.GenreAnalysisReportGroupStation addGroupStation = null;

            if (genreAnalysisReportGroupID > 0)
            {
                reportGroup = new GenreAnalysisReportGroup(genreAnalysisReportGroupID);
            }

            switch (groupTypeID)
            {               
                case CMM.GenreAnalysisReport.STATION_GROUP_TYPE_COMBINED:
                case CMM.GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                    #region
                    string groupName = Functions.FormData("GroupName");
                    if (string.IsNullOrEmpty(groupName))
                    {
                        return CMM.JSON.jsonWrite(false, "You need to end a Group Name");
                    }

                    //get the station list
                    string[] stationArray = Functions.Split(Functions.FormData("AddStationID"));
                    bool validStation = false;
                    for (int counter = 0; counter < stationArray.Length; counter++ )
                    {
                        int addStationID = Functions.cmm_cint(stationArray[counter]);
                        if (addStationID > 0)
                        {
                            validStation = true;
                            break;
                        }
                    }

                    if (!validStation)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to have at least one station");
                    }

                    if (reportGroup.GenreAnalysisReportGroupID == 0)
                    {
                        reportGroup = new GenreAnalysisReportGroup();
                        reportGroup.GroupTypeID = groupTypeID;
                        reportGroup.GenreAnalysisReportID = genreAnalysisReportID;
                        reportGroup.GroupName = groupName;
                        reportGroup.Add();
                        genreAnalysisReportGroupID = reportGroup.GenreAnalysisReportGroupID;
                    }
                    else
                    {
                        if (groupName != reportGroup.GroupName)
                        {
                            reportGroup.Update("GroupName", groupName);
                        }
                    }

                    //now add the stations
                    for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                    {
                        int addStationID = Functions.cmm_cint(stationArray[stationCounter]);
                        if (addStationID > 0)
                        {
                            addGroupStation = new GenreAnalysisReportGroupStation();
                            addGroupStation.GenreAnalysisReportGroupID = genreAnalysisReportGroupID;
                            addGroupStation.CMMStationID = addStationID;
                            addGroupStation.Add();

                        }
                    }

                    #endregion
                    break;
            }


            //reorder the group list
            CMM.GenreAnalysisReportGroup.ReOrder(genreAnalysisReportID);
            CMM.GenreAnalysisReportGroupStation.ReOrder(genreAnalysisReportGroupID);
            return CMM.JSON.jsonWrite(true, genreAnalysisReportGroupID.ToString());

        }
        /**************************************************************************/


        public static int GetMaxGroups(CMM.GenreAnalysisReportGroup[] groupList)
        {
            int maxGroup = 0;

            for (int counter = 0; counter < groupList.Length; counter++)
            {
                GenreAnalysisReportGroup group = groupList[counter];

                if (group.MasterGroup > maxGroup)
                {
                    maxGroup= group.MasterGroup;
                }
            }

            return maxGroup;
        }
        public static CMM.GenreAnalysisReportGroup[] GetGroupsByMasterGroupNumber(CMM.GenreAnalysisReportGroup[] groupList, int masterGroupNumber)
        {
            CMM.GenreAnalysisReportGroup[] filteredGroupList = Array.FindAll(groupList, x => x.MasterGroup == masterGroupNumber);

            return filteredGroupList;
        }

        public static CMM.GenreAnalysisReportGroup[] GetGroupsByStationID(CMM.GenreAnalysisReportGroup[] groupList, int stationID)
        {
            CMM.GenreAnalysisReportGroup[] filteredGroupList = null;
            filteredGroupList = Array.FindAll(groupList, x => x.GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL);
            filteredGroupList = Array.FindAll(filteredGroupList, x => x.GroupStationList[0].CMMStationID == stationID);



            return filteredGroupList;
        }

        public static CMM.GenreAnalysisReportGroup[] GetGroupsByReportGroupID(CMM.GenreAnalysisReportGroup[] groupList, int genreAnalysisReportGroupID)
        {
            CMM.GenreAnalysisReportGroup[] filteredGroupList = null;
            filteredGroupList = Array.FindAll(groupList, x => x.GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_COMBINED);
            filteredGroupList = Array.FindAll(filteredGroupList, x => x.GenreAnalysisReportGroupID == genreAnalysisReportGroupID);



            return filteredGroupList;
        }


        public string GetStationList()
        {
            string stationList = "";


            for (int stationCounter = 0; stationCounter < this.GroupStationList.Length; stationCounter++)
            {
                CMM.GenreAnalysisReportGroupStation groupStation = this.GroupStationList[stationCounter];
                CMM.Station cmmStation = new Station(groupStation.CMMStationID);

                if (!string.IsNullOrEmpty(stationList))
                {
                    stationList += ";";
                }


                stationList += cmmStation.StationName;
            }
            
            
            return stationList;
        }

        public string WriteGroupHeader()
        {
            string groupHeader = "";

            if (this.GroupStationList.Length > 1)
            {
                groupHeader = this.GroupName;
            }
            else
            {
                CMM.GenreAnalysisReportGroupStation groupStation = this.GroupStationList[0];
                CMM.Station cmmStation = new Station(groupStation.CMMStationID);
                groupHeader = cmmStation.StationName;

            }

            return groupHeader;
        }
        public GenreAnalysisReportGroup DeepCopy()
        {
            GenreAnalysisReportGroup reportGroup = (GenreAnalysisReportGroup)this.MemberwiseClone();
            return reportGroup;
        }
        public string GetGroupType()
        {
            string groupType = "";

            switch (this.GroupTypeID)
            {
               
                case CMM.GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                    groupType = "Single Station";
                    break;
                case CMM.GenreAnalysisReport.STATION_GROUP_TYPE_COMBINED:
                    groupType = "Combined Station Breakout";
                    break;

            }
            return groupType;
        }
        public static void ReOrder(int genreAnalysisReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportGroup_Process";
                data.AddParam("@Type", "genre-analysis-report-group-reorder");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void ReOrder(string genreAnalysisReportGroupIDList)
        {
            string[] idArray = Functions.Split(genreAnalysisReportGroupIDList);

            int showOrder = 0;
            for (int counter =0; counter < idArray.Length; counter++)
            {
                int genreAnalysisReportGroupID = Functions.cmm_cint(idArray[counter]);

                if (genreAnalysisReportGroupID > 0)
                {
                    showOrder++;
                    CMM.GenreAnalysisReportGroup.Update(genreAnalysisReportGroupID, "ShowOrder", showOrder);
                }
            }
                
        }
        public static CMM.Station[] BuildStationList()
        {
            CMM.Station[] stationList = CMM.Station.MediabaseStationlist();

            bool researchOnly = Functions.FormDataBool("FilterTypeResearchOnly");
            int marketID = Functions.FormDataNumber("MarketID");
            int ownerID = Functions.FormDataNumber("OwnerID");
            int formatID = Functions.FormDataNumber("FormatID");
            int evppID =  Functions.FormDataNumber("PersonnelID");
            int stationID = Functions.FormDataNumber("StationID");

            if (stationID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.StationID == stationID);
            }

            if (formatID > 0 )
            {
                stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            }

            if (ownerID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.OwnerID == ownerID);
            }

            if (marketID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            }

            if (researchOnly)
            {
                CMM.Station[] researchStationList = CMM.Station.ListWithResearch();

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    cmmStation.ValidRecord = false;

                    for (int researchCounter = 0; researchCounter < researchStationList.Length; researchCounter++)
                    {
                        CMM.Station researchStation = researchStationList[researchCounter];

                        if (cmmStation.StationID == researchStation.StationID)
                        {
                            cmmStation.ValidRecord = true;
                        }
                    }
                }

                stationList = Array.FindAll(stationList, x => x.ValidRecord);

            }

            if (evppID > 0)
            {
                CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.JobListByPersonnel(evppID);
                jobList = Array.FindAll(jobList, x => x.MarketID > 0);
                jobList = Array.FindAll(jobList, x => x.JobTitleID > 10); //10 = eVPP

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    cmmStation.ValidRecord = false;

                    for (int jobCounter = 0; jobCounter < jobList.Length; jobCounter++)
                    {
                        CMM.Personnel.PersonnelJobs personnelJob = jobList[jobCounter];

                        if (cmmStation.MarketID == personnelJob.MarketID)
                        {
                            cmmStation.ValidRecord = true;
                        }
                    }
                }

                stationList = Array.FindAll(stationList, x => x.ValidRecord);
            }

            return stationList;




        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisReportGroup.MasterTableID, fieldName, this.GenreAnalysisReportGroupID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReportGroup report = new GenreAnalysisReportGroup(genreAnalysisReportGroupID);
            report.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string Remove(int genreAnalysisReportGroupID)
        {
            GenreAnalysisReportGroup option = new GenreAnalysisReportGroup(genreAnalysisReportGroupID);
            return option.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportGroup_Process";
                data.AddParam("@Type", "genre-analysis-report-group-remove");
                data.AddParam("@GenreAnalysisReportGroupID", this.GenreAnalysisReportGroupID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportID.ToString());
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static GenreAnalysisReportGroup[] List(int genreAnalysisReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReportGroup[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReportGroup.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReportGroup_Process";
                data.AddParam("@Type", "genre-analysis-report-group-list");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReportGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReportGroup();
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
                data.Dispose();
            }
            return theList;
        }
        /************************************************************************************************/


        public string GetDateRange()
        {
            string dateRange = "";
            dateRange = this.DateRange.StartDate + "-" + this.DateRange.EndDate;
            return dateRange;
        }
    }

}
