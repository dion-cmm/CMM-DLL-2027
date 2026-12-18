using CMM.TallyService;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Pdf;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Packaging;
using System.Linq;

namespace CMM
{
    public class CMMDuplicate
    {

        public string DataName = "";
        public bool ValidRecord = false;

        public CMMDuplicate() { }
        /*************************************************************************/
        public static CMMDuplicate[] Initialize(int numRecords)
        {
            CMM.CMMDuplicate[] recordList = new CMMDuplicate[numRecords];

            for (int counter = 0; counter < numRecords; counter++)
            {
                recordList[counter] = new CMMDuplicate();
                recordList[counter].ValidRecord = false;
            }

            return recordList;
        }

        public static CMMDuplicate[] RemoveDuplicates(CMMDuplicate[] recordList)
        {

            recordList = Array.FindAll(recordList, x => x.ValidRecord == true);

            // List with duplicate elements.
            List<string> list = new List<string>();
            for (int counter = 0; counter < recordList.Length; counter++)
            {
                CMM.CMMDuplicate record = recordList[counter];
                list.Add(Functions.cmm_cstr(record.DataName));
            }


            // Get distinct elements and convert into a list again.
            List<string> distinct = list.Distinct().ToList();
            recordList = new CMMDuplicate[distinct.Count];
            
            for (int counter = 0; counter < distinct.Count; counter++)
            {
                string newValue = distinct[counter];

                recordList[counter] = new CMMDuplicate();
                recordList[counter].ValidRecord = true;
                recordList[counter].DataName = newValue;
            }
            
            return recordList;
        }
        public static string ExtractDuplicates(CMMDuplicate[] recordList)
        {
            string extractList = "";

            for (int counter = 0; counter < recordList.Length; counter++)
            {
                CMM.CMMDuplicate record = recordList[counter];

                if (!string.IsNullOrEmpty(extractList))
                {
                    extractList += "<br>";
                }

                extractList += record.DataName;

            }
            return extractList;

        }
    }      
}

  