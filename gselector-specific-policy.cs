using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Graph.Models;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Xml;
using static CMM.GSelectorSpecificPolicy.TimeBan;
using static CMM.Reports.JimProjectStatusReport;

namespace CMM
{
    //****************************************************************************************************************       
    //****************************************************************************************************************       
    public class GSelectorSpecificPolicy
    {
        public SegueBan[] SegueBanList = null;
        public TimeBan[] TimeBanList = null;
        public AttributeMinSep[] AttributeMinSepList = null;
        public CategoryMinSep[] CategoryMinSepList = null;

        public GSelectorSpecificPolicy()
        {
        }

        public static GSelectorSpecificPolicy GetSpecificPolicy(int gSelectorServerStationDatabaseID)
        {
            CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerStationDatabaseID);

            GSelectorSpecificPolicy specificPolicy = GetSpecificPolicy(cmmGSelectorServerStation, cmmGSelectorServerStation.GSelectorStationID);

            return specificPolicy;
        }
        public static GSelectorSpecificPolicy GetSpecificPolicy(CMMGSelectorServerStation cmmGSelectorServerStation, int gSelectorStationID)
        {
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

            GSelectorSpecificPolicy specificPolicy = new GSelectorSpecificPolicy();

            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = cmmGSelectorServerStation.GSelectorServerName;
            header.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
            webService.ConnectionHeaderValue = header;

            try
            {

                string databaseXML = webService.GetSpecificPolicy(gSelectorStationID, 19);

                specificPolicy.SegueBanList = ReadSequeBan(databaseXML);
                specificPolicy.TimeBanList = ReadTimeBan(databaseXML);
                specificPolicy.AttributeMinSepList = ReadAttributeMinSep(databaseXML);
                specificPolicy.CategoryMinSepList = ReadCategoryMinSep(databaseXML);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            webService.Dispose();

            return specificPolicy;

        }


        public static CMM.GSelectorSpecificPolicy.SegueBan[] ReadSequeBan(string databaseXML)
        {
            SegueBan[] segueBanList = SegueBan.Initialize(5000);
            int masterCounter = -1;
            int childCounter = -1;

            using (StringReader stringReader = new StringReader(databaseXML))
            using (XmlTextReader reader = new XmlTextReader(stringReader))
            {
                while (reader.Read())
                {
                    try
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    #region
                                    case "gs_pol:SegueBan":

                                        masterCounter++;
                                        childCounter = -1;
                                        SegueBan segueBan = segueBanList[masterCounter];
                                        segueBan.ValidRecord = true;

                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "ID":
                                                    segueBan.ID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "Name":
                                                    segueBan.Name = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "IncludeTwofer":
                                                    segueBan.IncludeTwoFer = Functions.cmm_cbool(reader.Value);
                                                    break;
                                                case "AcrossStopSet":
                                                    segueBan.AcrossStopset = Functions.cmm_cbool(reader.Value);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "gs_pol:SegueBanItem":
                                        childCounter++;
                                        SegueBan.SegueBanItem segueBanItem = segueBanList[masterCounter].Items[childCounter];
                                        segueBanItem.ValidRecord = true;

                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "EntryType":
                                                    segueBanItem.EntryType = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "AttrID":
                                                    segueBanItem.AttrID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "AttrName":
                                                    segueBanItem.AttrName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "Value":
                                                    segueBanItem.Value = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "ValueName":
                                                    segueBanItem.ValueName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;

                                        #endregion

                                }
                                break;
                        }
                        #endregion
                    }
                    finally { }
                }

            }

            segueBanList = Array.FindAll(segueBanList, x => x.ValidRecord == true);

            for (int counter = 0; counter < segueBanList.Length; counter++)
            {
                SegueBan segueBan = segueBanList[counter];
                segueBan.Items = Array.FindAll(segueBan.Items, x => x.ValidRecord == true);

            }
            return segueBanList;
        }
        public static CMM.GSelectorSpecificPolicy.TimeBan[] ReadTimeBan(string databaseXML)
        {
            TimeBan[] timeBanList = TimeBan.Initialize(5000);
            int masterCounter = -1;
            int childCounter = -1;

            using (StringReader stringReader = new StringReader(databaseXML))
            using (XmlTextReader reader = new XmlTextReader(stringReader))
            {
                while (reader.Read())
                {
                    try
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    #region
                                    case "gs_pol:TimeBan":

                                        masterCounter++;
                                        childCounter = -1;
                                        TimeBan timeBan = timeBanList[masterCounter];
                                        timeBan.ValidRecord = true;

                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "ID":
                                                    timeBan.ID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "Name":
                                                    timeBan.Name = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "BanWindow":
                                                    timeBan.Name = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "IncludeTwofer":
                                                    timeBan.IncludeTwoFer = Functions.cmm_cbool(reader.Value);
                                                    break;
                                                case "AcrossStopSet":
                                                    timeBan.AcrossStopset = Functions.cmm_cbool(reader.Value);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "gs_pol:TimeBanItem":
                                        childCounter++;
                                        TimeBan.TimeBanItem timeBanItem = timeBanList[masterCounter].Items[childCounter];
                                        timeBanItem.ValidRecord = true;

                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "EntryType":
                                                    timeBanItem.EntryType = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "AttrID":
                                                    timeBanItem.AttrID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "AttrName":
                                                    timeBanItem.AttrName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "Value":
                                                    timeBanItem.Value = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "ValueName":
                                                    timeBanItem.ValueName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;

                                        #endregion

                                }
                                break;
                        }
                        #endregion
                    }
                    finally { }
                }

            }

            timeBanList = Array.FindAll(timeBanList, x => x.ValidRecord == true);

            for (int counter = 0; counter < timeBanList.Length; counter++)
            {
                TimeBan timeBan = timeBanList[counter];
                timeBan.Items = Array.FindAll(timeBan.Items, x => x.ValidRecord == true);

            }
            return timeBanList;
        }

        public static CMM.GSelectorSpecificPolicy.AttributeMinSep[] ReadAttributeMinSep(string databaseXML)
        {
            AttributeMinSep[] attributeMinSepList = AttributeMinSep.Initialize(5000);
            int masterCounter = -1;

            using (StringReader stringReader = new StringReader(databaseXML))
            using (XmlTextReader reader = new XmlTextReader(stringReader))
            {
                while (reader.Read())
                {
                    try
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    #region
                                    case "gs_pol:AttributeMinSep":

                                        masterCounter++;
                                        AttributeMinSep attributeMinSep = attributeMinSepList[masterCounter];
                                        attributeMinSep.ValidRecord = true;

                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "DaypartID":
                                                    attributeMinSep.DaypartID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "DaypartName":
                                                    attributeMinSep.DaypartName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "EntryType":
                                                    attributeMinSep.EntryType = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "AttrID":
                                                    attributeMinSep.AttrID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "AttrName":
                                                    attributeMinSep.AttrName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "Value":
                                                    attributeMinSep.Value = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "ValueName":
                                                    attributeMinSep.ValueName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "MinSep":
                                                    attributeMinSep.MinSep = Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                        #endregion

                                }
                                break;
                        }
                        #endregion
                    }
                    finally { }
                }

            }

            attributeMinSepList = Array.FindAll(attributeMinSepList, x => x.ValidRecord == true);

            return attributeMinSepList;
        }
        public static CMM.GSelectorSpecificPolicy.CategoryMinSep[] ReadCategoryMinSep(string databaseXML)
        {
            CategoryMinSep[] categoryMinSepList = CategoryMinSep.Initialize(5000);
            int masterCounter = -1;

            using (StringReader stringReader = new StringReader(databaseXML))
            using (XmlTextReader reader = new XmlTextReader(stringReader))
            {
                while (reader.Read())
                {
                    try
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    #region
                                    case "gs_pol:CategoryMinSep":

                                        masterCounter++;
                                        CategoryMinSep categoryMinSep = categoryMinSepList[masterCounter];
                                        categoryMinSep.ValidRecord = true;

                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "DaypartID":
                                                    categoryMinSep.DaypartID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "DaypartName":
                                                    categoryMinSep.DaypartName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "AttrID":
                                                    categoryMinSep.AttrID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "AttrName":
                                                    categoryMinSep.AttrName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "CategoryID":
                                                    categoryMinSep.CategoryID = Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "CategoryName":
                                                    categoryMinSep.CategoryName = Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "MinSep":
                                                    categoryMinSep.MinSep = Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                        #endregion

                                }
                                break;
                        }
                        #endregion
                    }
                    finally { }
                }

            }

            categoryMinSepList = Array.FindAll(categoryMinSepList, x => x.ValidRecord == true);

            return categoryMinSepList;
        }





        public class SegueBan
        {

            //****************************************************************************************************************       
            public int ID = 0;
            public string Name = "";
            public bool IncludeTwoFer = false;
            public bool AcrossStopset = false;

            public SegueBanItem[] Items = null;
            public bool ValidRecord = false;
            //****************************************************************************************************************       

            //****************************************************************************************************************       
            public SegueBan()
            {
                this.Items = SegueBanItem.Initialize(3000);

            }

            public static SegueBan[] Initialize(int numRecords)
            {
                SegueBan[] list = new SegueBan[numRecords];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    list[counter] = new SegueBan();
                    list[counter].ValidRecord = false;
                }

                return list;

            }
            //****************************************************************************************************************                   

            public class SegueBanItem
            {

                //****************************************************************************************************************       
                public string EntryType = "";
                public int AttrID = 0;
                public string AttrName = "";
                public int Value = 0;
                public string ValueName = "";

                public bool ValidRecord = false;
                //****************************************************************************************************************       

                //****************************************************************************************************************       
                public SegueBanItem() { }
                public static SegueBanItem[] Initialize(int numRecords)
                {
                    SegueBanItem[] list = new SegueBanItem[numRecords];

                    for (int counter = 0; counter < list.Length; counter++)
                    {
                        list[counter] = new SegueBanItem();
                        list[counter].ValidRecord = false;
                    }

                    return list;

                }
                //****************************************************************************************************************                   
            }
        }
        public class TimeBan
        {

            //****************************************************************************************************************       
            public int ID = 0;
            public string Name = "";
            public bool IncludeTwoFer = false;
            public bool AcrossStopset = false;
            public string BanWindow = "";

            public TimeBanItem[] Items = null;
            public bool ValidRecord = false;
            //****************************************************************************************************************       

            //****************************************************************************************************************       
            public TimeBan()
            {
                this.Items = TimeBanItem.Initialize(3000);

            }

            public static TimeBan[] Initialize(int numRecords)
            {
                TimeBan[] list = new TimeBan[numRecords];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    list[counter] = new TimeBan();
                    list[counter].ValidRecord = false;
                }

                return list;

            }
            //****************************************************************************************************************                   

            public class TimeBanItem
            {

                //****************************************************************************************************************       
                public string EntryType = "";
                public int AttrID = 0;
                public string AttrName = "";
                public int Value = 0;
                public string ValueName = "";

                public bool ValidRecord = false;
                //****************************************************************************************************************       

                //****************************************************************************************************************       
                public TimeBanItem() { }
                public static TimeBanItem[] Initialize(int numRecords)
                {
                    TimeBanItem[] list = new TimeBanItem[numRecords];

                    for (int counter = 0; counter < list.Length; counter++)
                    {
                        list[counter] = new TimeBanItem();
                        list[counter].ValidRecord = false;
                    }

                    return list;

                }
                //****************************************************************************************************************                   
            }
        }
        public class AttributeMinSep
        {

            //****************************************************************************************************************       
            public int DaypartID = 0;
            public string DaypartName = "";
            public string EntryType = "";
            public int AttrID = 0;
            public string AttrName = "";
            public int Value = 0;
            public string ValueName = "";
            public string MinSep = "";


            public bool ValidRecord = false;
            //****************************************************************************************************************       

            //****************************************************************************************************************       
            public AttributeMinSep()
            {
            }

            public static AttributeMinSep[] Initialize(int numRecords)
            {
                AttributeMinSep[] list = new AttributeMinSep[numRecords];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    list[counter] = new AttributeMinSep();
                    list[counter].ValidRecord = false;
                }

                return list;

            }


        }
        public class CategoryMinSep
        {

            //****************************************************************************************************************       
            public int DaypartID = 0;
            public string DaypartName = "";
            public int AttrID = 0;
            public string AttrName = "";
            public int CategoryID = 0;
            public string CategoryName = "";
            public string MinSep = "";


            public bool ValidRecord = false;
            //****************************************************************************************************************       

            //****************************************************************************************************************       
            public CategoryMinSep()
            {

            }

            public static CategoryMinSep[] Initialize(int numRecords)
            {
                CategoryMinSep[] list = new CategoryMinSep[numRecords];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    list[counter] = new CategoryMinSep();
                    list[counter].ValidRecord = false;
                }

                return list;

            }


        }

        public class Excel
        {

            public Excel() { }


            public static void GenerateExcelFile(int cmmStationID)
            {
                CMM.Station cmmStation = new CMM.Station(cmmStationID);
                CMM.GSelectorSpecificPolicy specificPolicy = CMM.GSelectorSpecificPolicy.GetSpecificPolicy(cmmStation.GSelectorServerDatabaseID);
                int userID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(userID);

                string filePath = "";
                string fileName = "";
                string fullFilePath = "";
                int rowIndex = 0;
                int columnIndex = 0;
                int worksheetNUmber = -1;
                string tabName = "";

                filePath = Globals.ClientSaveAsPath();
                filePath += personnel.PersonnelID.ToString() + "\\";
                Functions.DirectoryCreate(filePath);

                filePath += "gselector-policy\\";
                Functions.DirectoryCreate(filePath);

                fileName = cmmStation.StationName + " GSelector Policy Report.xlsx";

                fullFilePath = filePath + fileName;
               
                try
                {

                    Functions.FileRemove(fullFilePath);

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.FreezeHeader();                 


                    /*************************************************************************/
                    /* Segue Ban Tab */
                    /*************************************************************************/
                    #region
                    tabName = "Seque Ban";
                    rowIndex = -1;
                    if (specificPolicy.SegueBanList.Length > 0)
                    {
                        worksheetNUmber++;
                        if (worksheetNUmber > 0)
                        {
                            cmmExcelFile.NewWorkSheet(worksheetNUmber, tabName);
                        }
                        else
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }


                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Segue Ban\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex,columnIndex, "Include\nTwofer", "", 80);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex,columnIndex, "Across\nStop Set", "", 80);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex,columnIndex, "Entry\nType", "", 100);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex,columnIndex, "Attribute\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex,columnIndex, "Value\nName", "", 200);

                        #endregion

                        #region
                        //count how many options/breakouts we want to show we need               
                        for (int counter = 0; counter < specificPolicy.SegueBanList.Length; counter++)
                        {
                            CMM.GSelectorSpecificPolicy.SegueBan segueBan = specificPolicy.SegueBanList[counter];

                            for (int itemCounter = 0; itemCounter < segueBan.Items.Length; itemCounter++)
                            {
                                CMM.GSelectorSpecificPolicy.SegueBan.SegueBanItem segueBanItem = segueBan.Items[itemCounter];

                                rowIndex++;
                                columnIndex = -1;

                                //Name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, segueBan.Name);

                                //two fer
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(segueBan.IncludeTwoFer));
                                cmmExcelFile.CellAlignment("center");

                                //stope sets
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(segueBan.AcrossStopset));
                                cmmExcelFile.CellAlignment("center");

                                //item options
                                //Entery Type
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, segueBanItem.EntryType);

                                //Attr Name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, segueBanItem.AttrName);

                                //Value Name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, segueBanItem.ValueName);

                            }

                            rowIndex++; //create blank between records

                        }


                        #endregion
                    }
                    #endregion


                    /*************************************************************************/
                    /* Time Ban Tab */
                    /*************************************************************************/
                    #region
                    rowIndex = -1;
                    tabName = "Time Ban";
                    if (specificPolicy.TimeBanList.Length > 0)
                    {
                        worksheetNUmber++;
                        if (worksheetNUmber > 0)
                        {
                            cmmExcelFile.NewWorkSheet(worksheetNUmber, tabName);
                        }
                        else
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }


                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        rowIndex++;
                        columnIndex = -1;
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Time Ban\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Include\nTwofer", "", 80);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Across\nStop Set", "", 80 );
                       
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Ban\nWindow", "", 100);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Entry Type", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Attribute\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Value\nName", "",200);

                        #endregion

                        #region
                        //count how many options/breakouts we want to show we need               
                        for (int counter = 0; counter < specificPolicy.TimeBanList.Length; counter++)
                        {
                            CMM.GSelectorSpecificPolicy.TimeBan timeBan = specificPolicy.TimeBanList[counter];

                            for (int itemCounter = 0; itemCounter < timeBan.Items.Length; itemCounter++)
                            {
                                CMM.GSelectorSpecificPolicy.TimeBan.TimeBanItem timeBanItem = timeBan.Items[itemCounter];

                                rowIndex++;
                                columnIndex = -1;
                                
                                //Name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, timeBan.Name);

                                //two fer
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(timeBan.IncludeTwoFer));
                                cmmExcelFile.CellAlignment("center");

                                //stope sets
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(timeBan.AcrossStopset));
                                cmmExcelFile.CellAlignment("center");

                                //Ban Window
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(timeBan.BanWindow));

                                //item options
                                //Entery Type
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, timeBanItem.EntryType);

                                //Value ID
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, timeBanItem.Value);

                                //Value Name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, timeBanItem.ValueName);

                            }

                            rowIndex++; //blank rows between groups

                        }


                        #endregion
                    }
                    #endregion


                    /*************************************************************************/
                    /* Attribute MinSeps Ban Tab */
                    /*************************************************************************/
                    #region
                    rowIndex = -1;
                    tabName = "Attribute MinSeps";
                    if (specificPolicy.AttributeMinSepList.Length > 0)
                    {
                        worksheetNUmber++;
                        if (worksheetNUmber > 0)
                        {
                            cmmExcelFile.NewWorkSheet(worksheetNUmber, tabName);
                        }
                        else
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }


                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Daypart\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Entry\nType", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Attribute\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Value\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Min\nSep", "", 200);


                        #endregion

                        #region
                        //count how many options/breakouts we want to show we need               
                        for (int counter = 0; counter < specificPolicy.AttributeMinSepList.Length; counter++)
                        {
                            CMM.GSelectorSpecificPolicy.AttributeMinSep attributeMinSep = specificPolicy.AttributeMinSepList[counter];


                            rowIndex++;
                            columnIndex = -1;

                            //daypart name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, attributeMinSep.DaypartName);

                            //Entery Type
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, attributeMinSep.EntryType);

                            //Attr Name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, attributeMinSep.AttrName);

                            //Value Name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, attributeMinSep.ValueName);

                            //Min Ssep
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, attributeMinSep.MinSep);

                        }
                        #endregion
                    }
                    #endregion

                    /*************************************************************************/
                    /* Category MinSeps Ban Tab */
                    /*************************************************************************/
                    #region
                    rowIndex = -1;
                    tabName = "Category MinSeps";
                    if (specificPolicy.AttributeMinSepList.Length > 0)
                    {
                        worksheetNUmber++;
                        if (worksheetNUmber > 0)
                        {
                            cmmExcelFile.NewWorkSheet(worksheetNUmber, tabName);
                        }
                        else
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }


                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        rowIndex++;
                        columnIndex = -1;
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Daypart\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Attribute\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Category\nName", "", 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Min\nSep", "", 200);


                        #endregion

                        #region
                        //count how many options/breakouts we want to show we need               
                        for (int counter = 0; counter < specificPolicy.CategoryMinSepList.Length; counter++)
                        {
                            CMM.GSelectorSpecificPolicy.CategoryMinSep categoryMinSep = specificPolicy.CategoryMinSepList[counter];


                            rowIndex++;
                            columnIndex = -1;

                            //daypart name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryMinSep.DaypartName);

                            //Attr Name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryMinSep.AttrName);

                            //category Name
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryMinSep.CategoryName);

                            //Min Ssep
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryMinSep.MinSep);

                        }
                        #endregion
                    }
                    #endregion




                    //save the file
                    cmmExcelFile.Save();


                    CMM.Email email = new Email(Email.INTRANET, 355);
                    email.From = personnel.Email;
                    email.To = personnel.Email;
                    email.Subject = Functions.cmm_replace(email.Subject, "[STATION_NAME]", cmmStation.StationName);
                    email.Message = Functions.cmm_replace(email.Message, "[STATION_NAME]", cmmStation.StationName);
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);


                    email.AttachmentLocation = cmmExcelFile.SaveFileName;
                    email.Send();
                }

                catch (Exception ex)
                {
                    Console.WriteLine("Error:" + ex.Message);
                }
            }
        }
    }

}
