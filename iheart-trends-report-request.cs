using DocumentFormat.OpenXml.Drawing;


using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class IHeartTrendReportRequest
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 243;
        /*************************************************************************/

        /*************************************************************************/
        public const int IHEART_TRENDS_PDF_REQUEST_NUM_OPTIONS = 5;
        public const int IHEART_TRENDS_PDF_REQUEST_NO_REPORTS = 0;
        public const int IHEART_TRENDS_PDF_REQUEST_ALL_MARKETS_ALL_REPORTS = 1;
        public const int IHEART_TRENDS_PDF_REQUEST_ALL_MARKETS_SELECT_REPORTS = 2;
        public const int IHEART_TRENDS_PDF_REQUEST_SELECT_MARKETS_ALL_REPORTS = 3;
        public const int IHEART_TRENDS_PDF_REQUEST_SELECT_MARKETS_SELECT_REPORTS = 4;


        /*************************************************************************/

        private int MasterTableID = 601;


        public int IHeartTrendReportRequestID = 0;
        public int PersonnelID = 0;
        public int MarketOptionType = 1;
        public int MarketID = 0;
        public int IHeartTrendReportSubTypeID = 0;
        public string DateAdded = "";
        public string DateRemoved = "";

        public string MarketIDList = ""; //not db but pulls in from form for multiple markets
        public string IHeartTrendReportSubTypeIDList = "";

        public bool ValidRecord = false;

        public IHeartTrendReportRequest() { }
        public IHeartTrendReportRequest(int iHeartTrendReportRequestID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartTrendReportRequest(int)";

            try
            {
                data.StoredProcedure = "IHeartTrendReportRequest_Process";
                data.AddParam("@Type", "iheart-trend-report-request-information");
                data.AddParam("@IHeartTrendReportRequestID", iHeartTrendReportRequestID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("IHeartTrendReportRequestID", IHeartTrendReportRequestID);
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
            string localFunction = "IHeartTrendReportRequest.LoadRecord(" + function + ")";

            try
            {
                this.IHeartTrendReportRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportRequestID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.MarketOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketOptionType", localFunction));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));
                this.IHeartTrendReportSubTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportSubTypeID", localFunction));
                this.DateAdded = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAdded", localFunction));
                this.DateRemoved = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateRemoved", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static IHeartTrendReportRequest[] ListByUser(int personnelID)
        {
            IHeartTrendReportRequest[] list = new IHeartTrendReportRequest[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartTrendReportRequest.List()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "IHeartTrendReportRequest_Process";
                data.AddParam("@Type", "iheart-trend-report-request-list-by-user");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new IHeartTrendReportRequest[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartTrendReportRequest();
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
                data.Dispose();
            }


            return list;
        }


        public static string PDFRequestName(int pdfRequestTypeID)
        {
            string requestName = "N/A";

            switch (pdfRequestTypeID)
            {
                case IHEART_TRENDS_PDF_REQUEST_ALL_MARKETS_ALL_REPORTS:
                    requestName = "All Markets - All Repoerts";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_NO_REPORTS:
                    requestName = "No Reports";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_ALL_MARKETS_SELECT_REPORTS:
                    requestName = "All Markets - Specific Reports";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_SELECT_MARKETS_ALL_REPORTS:
                    requestName = "Specific Markets - All Reports (within Market)";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_SELECT_MARKETS_SELECT_REPORTS:
                    requestName = "Specific Markets - Select Reports (within Market)";
                    break;
            }



            return requestName;

        }

        public static IHeartTrendReportRequest[] List()
        {
            IHeartTrendReportRequest[] theList = new IHeartTrendReportRequest[IHEART_TRENDS_PDF_REQUEST_NUM_OPTIONS];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                int pdfRequestTypeID = Functions.cmm_cint(theList[counter]);

                theList[counter] = new IHeartTrendReportRequest();
               // theList[counter].WebsiteTypeID = WEBSITE_INTRANET;
              //  theList[counter].GetMarketName = PDFRequestName(pdfRequestTypeID);

            }

            return theList;

        }
        public static Personnel[] ListOfUsers()
        {
            Personnel[] list = new Personnel[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartTrendReportRequest.ListOfUsers()";

            int counter = 0;
            try
            {

                data.StoredProcedure = "IHeartTrendReportRequest_Process";
                data.AddParam("@Type", "iheart-trend-report-request-personnel-list");
                dt = data.GetData(true, localFunction);
                list = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Personnel();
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
                data.Dispose();
            }


            return list;
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();


            data.StoredProcedure = "IHeartTrendReportRequest_Process";
            data.AddParam("@Type", "iheart-trend-report-request-add");
            data.AddParam("@PersonnelID", this.PersonnelID);
            data.AddParam("@MarketOptionType", this.MarketOptionType);
            data.AddParam("@MarketID", this.MarketID);
            data.AddParam("@IHeartTrendReportSubTypeID", this.IHeartTrendReportSubTypeID);
            this.IHeartTrendReportRequestID = Functions.cmm_cint(data.NewID(true));
        }

        public static string Remove(int iHeartTrendReportRequestID)
        {
            DatabaseConnect data = new DatabaseConnect();


            data.StoredProcedure = "IHeartTrendReportRequest_Process";
            data.AddParam("@Type", "iheart-trend-report-request-remove");
            data.AddParam("@IHeartTrendReportRequestID", iHeartTrendReportRequestID);
            data.Execute();

            return "";
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.IHeartTrendReportRequestID, fieldValue);
        }
        public static string FormAdd(IHeartTrendReportRequest request)
        {
            string[] reportTypeArray = Functions.Split(request.IHeartTrendReportSubTypeIDList);

            if (request.MarketOptionType ==2)
            {
                string[] marketArray = Functions.Split(request.MarketIDList);

                for (int counter = 0; counter < marketArray.Length; counter++)
                {
                    int marketID = Functions.cmm_cint(marketArray[counter]);
                    if (marketID > 0)
                    {
                        request.MarketID = marketID;

                        for (int optionCounter = 0; optionCounter < reportTypeArray.Length; optionCounter++)
                        {
                            int iHeartTrendReportSubTypeID = CMM.Functions.cmm_cint(reportTypeArray[optionCounter]);
                            if (iHeartTrendReportSubTypeID > 0)
                            {
                                request.IHeartTrendReportSubTypeID = iHeartTrendReportSubTypeID;
                                //let's try and add it
                                request.Add();

                            }
                        }

                    }
                }
            }
            else
            {
                for (int optionCounter = 0; optionCounter < reportTypeArray.Length; optionCounter++)
                {
                    int iHeartTrendReportSubTypeID = CMM.Functions.cmm_cint(reportTypeArray[optionCounter]);
                    if (iHeartTrendReportSubTypeID > 0)
                    {
                        request.IHeartTrendReportSubTypeID = iHeartTrendReportSubTypeID;
                        //let's try and add it
                        request.Add();

                    }
                }
            }


            return JSON.jsonWrite(true, "Update Successfull");

        }

        public static CMM.Market[] GetAvailableMarketList(int personnelID)
        {
            //get all NielsenMarkets - PPM
            CMM.NielsenMarket[] nielsenMarketList = NielsenMarket.ListWithGroupOnly();

            //get the cmm market list based on that
            //convert nielsen market list to cmm market list
            CMM.Market[] cmmMarketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

            CMM.Personnel personnel = new Personnel(personnelID);

            CMM.Market[]  userMarketPermissions = CMM.IHeartTrendReports.MarketPermissionList(cmmMarketList, personnel);

            return userMarketPermissions;
        }


        public string GetMarketName()
        {
            string marketName = "Error - Record Removed";
            if (this.MarketOptionType == 1)
            {
                marketName = "All Markets";
                return marketName;
            }

            if (this.MarketOptionType == 2)
            {
                CMM.Market market = new CMM.Market(this.MarketID);
                marketName = market.MarketName;
                return marketName;
            }

            //if we get here it's bad
            return marketName;
        }

        public static IHeartTrendReportRequest[] Initialize(IHeartTrendReportRequest[] heartTrendReportRequestList, bool validRecord)
        {
            for (int counter = 0; counter < heartTrendReportRequestList.Length; counter++)
            {
                heartTrendReportRequestList[counter] = new IHeartTrendReportRequest();
                heartTrendReportRequestList[counter].ValidRecord = validRecord;
            }

            return heartTrendReportRequestList;
        }

        public static void SendOutInitialSetupEmail()
        {

            CMM.Personnel[] personnelList = new Personnel[2];
            personnelList[0] = new Personnel(36353);
            personnelList[1] = new Personnel(39712);
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendReportRequest.CriticalMassMediaAppID);

            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];


                //build the new email based on the verbiage ID
                Email email = new CMM.Email(Email.CONNECT, 312); //iheart trends report

                //build the TO
                email.To = personnel.Email;

                string redirectLink = cmmApp.BuildConnectEntryLink(personnel.PersonnelID);
                string writeLink = "<a href='" + redirectLink + "'>Setup Request</a>";

                //make updates to subject and message
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[REDIRECT_LINK]", writeLink);
                email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;

                //schedule the log
                CMM.EmailScheduleLog.BuildFromEmail(email, "");

            }
        }

    }

}
