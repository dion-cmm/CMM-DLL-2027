
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;

namespace CMM
{
    public class Nielsen_PPMAT_Station_List
    {
        public string DavesGroupName = "";
        public string MarketName = "";
        public int MarketID = 0;
        public string OwnerName = "";
        public int OwnerID = 0;
        public string StationList = "";

        public NielsenStation[] NielsenStationList = null;


        public bool ValidRecord = false;

        public Nielsen_PPMAT_Station_List()
        {

        }

        public static string GetDropFolder()
        {
            string folderPath = "";

            folderPath = GlobalSettings.GetValue(380);

            return folderPath;
        }

        public static Nielsen_PPMAT_Station_List[] Inititalize(Nielsen_PPMAT_Station_List[] theList)
        {
            for (int counter = 0; counter < theList.Length; counter++)
            {
                theList[counter] = new Nielsen_PPMAT_Station_List();
            }

            return theList;
        }

        public static Nielsen_PPMAT_Station_List[] FilterRecords(Nielsen_PPMAT_Station_List[] theList, bool filterType)
        {
            theList = Array.FindAll(theList, x => x.ValidRecord == true);
            return theList;

        }

        public static void ReadFiles()
        {
            //get the folder
            string dropFolderPath = GetDropFolder();

            //get bad folder name and make sure it's valid
            string badFolderPath = dropFolderPath + "\\bad_files\\";
            Functions.DirectoryCreate(badFolderPath);

            //get bad folder name and make sure it's valid
            string processedFolderPath = dropFolderPath + "\\processed\\";
            Functions.DirectoryCreate(processedFolderPath);

            //filter by the .xlsx extension
            string[] fileEntries = Directory.GetFiles(dropFolderPath, "*.xlsx");
            foreach (string fullFilePath in fileEntries)
            {
                FileInfo fileInfo = new FileInfo(fullFilePath);
                string fileName = fileInfo.Name;

                bool validFile = ProcessFile(fullFilePath);

                if (validFile)
                {
                    string fullCopyFileLocation = processedFolderPath + "\\" + fileName;
                    Functions.FileCopy(fullFilePath, fullCopyFileLocation, true);
                }
                else
                {
                    string fullBadFileLocation = badFolderPath + "\\" + fileName;
                    Functions.FileCopy(fullFilePath, fullBadFileLocation, true);
                }

            }


        }

        public static bool ProcessFile(string filePath)
        {
            int columnOutlet = -1;
            int rowOutlet = -1;
            int columnOwner = -1;
            int rowOwner = -1;

            //get a list and initialize it
            Nielsen_PPMAT_Station_List[] groupList = new Nielsen_PPMAT_Station_List[1000];
            groupList = Inititalize(groupList);

            //make sure the file exists (example...two processes running at once
            if (!Functions.FileExists(filePath))
            {
                return false;
            }

            //open up reference to GrapeCity WorkBook and get the worksheet we want to work
            //and some other information
            CMMExcel cmmExcel = new CMM.CMMExcel();
            cmmExcel.CMMWorkbook.Open(fileName: filePath);
            cmmExcel.SetCurrentWorksheet(0);
            
            //get column header information
            bool continueProcessing = false;

            for (int rowIndex = 0; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
            {
                for (int columnIndex = 0; columnIndex < cmmExcel.CMMCurrentWorksheet.Columns.Count; columnIndex++)
                {
                    //get the value of the header row cell
                    string rowData = cmmExcel.GetCellData(rowIndex, columnIndex);

                    //make it lower case so easier to compare
                    rowData = Functions.cmm_cstr(Functions.LowerCase(rowData));

                    //find out the locations of the data
                    switch (rowData)
                    {
                        case "outlet":
                        case "station groups":
                            columnOutlet = columnIndex;
                            rowOutlet = rowIndex;
                            break;
                        case "owner":
                            columnOwner = columnIndex;
                            rowOwner = rowIndex;
                            break;
                    }

                    //see if we've found what we are looking for
                    if ((columnOutlet >= 0) && (columnOwner >= 0) && (rowOutlet >= 0))
                    {
                        continueProcessing = true;
                        break;
                    }
                }
            }

            if (!continueProcessing)
            {
                return false;
            }

            //otherwise lets do stuff
            #region
            //the data starts at two rows after
            int startRow = rowOwner + 2;
            int lastOwnerRow = 0;

            int recordCounter = -1;
            for (int rowIndex = startRow; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
            {
                string davesGroupName = cmmExcel.GetCellData(rowIndex, columnOutlet);
                string ownerName = cmmExcel.GetCellData(rowIndex, columnOwner);

                if (string.IsNullOrEmpty(davesGroupName))
                {
                    break;
                }

                //we are good, so let's start
                recordCounter++;
                groupList[recordCounter].ValidRecord = true;

                groupList[recordCounter].OwnerName = ownerName;
                groupList[recordCounter].DavesGroupName = davesGroupName;
                groupList[recordCounter].NielsenStationList = new NielsenStation[500];
                groupList[recordCounter].NielsenStationList = NielsenStation.InitializeList(groupList[recordCounter].NielsenStationList);

                string[] splitOutletName = Functions.Split(davesGroupName, "-");
                if (splitOutletName.Length > 1)
                {
                    groupList[recordCounter].MarketName = Functions.cmm_cstr(splitOutletName[1]);
                }
                // CMM.Owner owner = CMM.Owner.Find()

                Console.WriteLine("Dave: " + davesGroupName + " | OwnerName: " + ownerName);


                lastOwnerRow = rowIndex;


                //firstDataRow = false;
            }
            Console.WriteLine("Last Row: " + lastOwnerRow);

            //filter out
            groupList = FilterRecords(groupList, true);

            //now let's start which is blank row then the data
            lastOwnerRow = lastOwnerRow + 2;

            int numBlanksInARow = 0;
            for (int rowIndex = lastOwnerRow; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
            {
                string stationList = cmmExcel.GetCellData(rowIndex, 0);

                //if we no longer have data, we oare done
                if (string.IsNullOrEmpty(stationList))
                {
                    numBlanksInARow++;

                    if (numBlanksInARow >=3)
                    {
                        break;
                    }
                }
                else
                {
                    numBlanksInARow = 0;
                    //loop through the list and see if we can't find a match
                    for (int groupCounter = 0; groupCounter < groupList.Length; groupCounter++)
                    {
                        CMM.Nielsen_PPMAT_Station_List groupRecord = groupList[groupCounter];

                        int findLocation = Functions.FindStringLocation(stationList, groupRecord.DavesGroupName);
                        if (findLocation >= 0)
                        {
                            stationList = Functions.cmm_replace(stationList, groupRecord.DavesGroupName, "");
                            stationList = Functions.cmm_cstr(stationList);

                            //find "from"
                            int findFromLocation = Functions.FindStringLocation(stationList, " from ");
                            if (findFromLocation >= 0)
                            {
                                stationList = Functions.cmm_left(stationList, findFromLocation);
                            }

                            stationList = Functions.cmm_replace(stationList, "Note:", "");
                            stationList = Functions.cmm_replace(stationList, "(", "");
                            stationList = Functions.cmm_replace(stationList, ")", "");
                            stationList = Functions.cmm_cstr(stationList);

                            groupRecord.StationList = stationList;
                            break;
                        }
                    }

                }

                //firstDataRow = false;
            }


            CMM.NielsenStation[] nielsenStationList = NielsenStation.List();
            CMM.Owner[] ownerList = Owner.List();
            CMM.Market[] cmmMarketList = Market.List();

            string errorList = "";
            bool hasErrors = false;
            string ownerChangLog = "";
            string marketChangLog = "";

            //dion
            for (int groupCounter = 0; groupCounter < groupList.Length; groupCounter++)
            {
                Nielsen_PPMAT_Station_List group = groupList[groupCounter];
                group.ValidRecord = true;
                bool firstErrorFound = false;

                //dion
                //-find the owner id
                #region
                CMM.Owner findOwner = CMM.Owner.Find(ownerList, group.OwnerName);
                if (findOwner.OwnerID == 0)
                {
                    if (!firstErrorFound)
                    {
                        firstErrorFound = true;
                        errorList += "<hr>";
                    }
                    hasErrors = true;
                    errorList += "Owner Not Found: " + group.OwnerName + "<br>";
                    Console.WriteLine("Bad Owner: " + group.OwnerName);
                }
                else
                {
                    group.OwnerID = findOwner.OwnerID;
                }
                #endregion

                //-find the market
                #region
                CMM.Market findMarket = CMM.Market.Find(cmmMarketList, group.MarketName);
                if (findMarket.MarketID == 0)
                {
                    hasErrors = true;
                    if (!firstErrorFound)
                    {
                        firstErrorFound = true;
                        errorList += "<hr>";
                    }
                    if (!string.IsNullOrEmpty(group.MarketName))
                    {
                        errorList += "Bad Market: " + group.MarketName + "<br>";
                        Console.WriteLine("Bad Market: " + group.MarketName);
                    }
                    else
                    {
                        errorList += "Bad Market - NONE: " + group.DavesGroupName + "<br>";
                        Console.WriteLine("Bad Market - NONE: " + group.DavesGroupName);
                    }
                }
                else
                {
                    group.MarketID = findMarket.MarketID;
                }
                #endregion

                //-find the stations
                #region
                string[] stationArray = Functions.Split(group.StationList);

                for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                {
                    string nielsenStationName = Functions.cmm_cstr(stationArray[stationCounter]);

                    NielsenStation findNielsenStation = NielsenStation.Find(nielsenStationList, nielsenStationName);

                    group.NielsenStationList[stationCounter] = new NielsenStation();
                    group.NielsenStationList[stationCounter].ValidRecord = false;

                    if (findNielsenStation.NielsenStationID == 0)
                    {
                        if (!firstErrorFound)
                        {
                            firstErrorFound = true;
                            errorList += "<hr>";
                        }
                        hasErrors = true;
                        errorList += "Can't Find Station: " + nielsenStationName + " (" + group.DavesGroupName + ")<br>";
                        group.NielsenStationList[stationCounter].ValidRecord = false;
                    }
                    else
                    {
                        group.NielsenStationList[stationCounter] = findNielsenStation;
                        group.NielsenStationList[stationCounter].ValidRecord = true;

                        //let's see if it matches the Owner/Market
                        CMM.Station cmmStation = new CMM.Station(findNielsenStation.CMMStationID);

                        CMM.Market compareMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                        if (compareMarket.MarketID != group.MarketID)
                        {
                            Console.WriteLine("PROBLEM 1");
                            marketChangLog += nielsenStationName + " | " + compareMarket.MarketName + " --> " + group.MarketName + "<br>";
                        }

                        CMM.Owner compareOwner = new CMM.Owner(cmmStation.OwnerID);
                        if (compareOwner.OwnerID == 0)
                        {
                            cmmStation.Update("OwnerID", group.OwnerID);
                        }
                        else
                        {
                            if (compareOwner.OwnerID != group.OwnerID)
                            {
                                ownerChangLog += group.MarketName + " - " + nielsenStationName + " | " + compareOwner.OwnerName + " --> " + group.OwnerName + "<br>";

                                cmmStation.Update("OwnerID", group.OwnerID);

                                Console.WriteLine("PROBLEM 2");
                            }
                        }

                    }

                }

                group.NielsenStationList = Array.FindAll(group.NielsenStationList, x => x.ValidRecord == true);
                #endregion

            }


            #endregion


            //if there is an error, then send email
            #region
            bool finalResultSuccess = false;
            string resultText = "NOT SUCCESSFUL";

            if (!hasErrors)
            {
                errorList = "No Issues";
                finalResultSuccess = true;
                resultText = "FILE UPLOADED SUCCESSFULLY";
            }
            #endregion


            if (finalResultSuccess) 
            {
                ProcessRecords(groupList);
            }

            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 319);
            email.EmailRequestID = 209;

            email.Message = CMM.Functions.cmm_replace(email.Message, "[FINAL_RESULT]", resultText);
            email.Message = CMM.Functions.cmm_replace(email.Message, "[ERROR_LIST]", errorList);
            email.Message = CMM.Functions.cmm_replace(email.Message, "[MARKET_LOG]", marketChangLog);
            email.Message = CMM.Functions.cmm_replace(email.Message, "[OWNER_LOG]", ownerChangLog);
            email.Send();

            return finalResultSuccess;
        }

        public static void ProcessRecords(Nielsen_PPMAT_Station_List[] groupList)
        {
            //first we want to reset the values
            NielsenStation.ResetWeeklyProcessingValue();

            //now loop through all the stations and update the value to use Weekly
            for (int groupCounter = 0; groupCounter < groupList.Length; groupCounter++)
            {
                Nielsen_PPMAT_Station_List group = groupList[groupCounter];

                for (int stationCounter = 0; stationCounter < group.NielsenStationList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = group.NielsenStationList[stationCounter];
                    nielsenStation.Update("UseInWeeklyData", true);


                }
            }
        }
    }
}
