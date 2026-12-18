using System;
using System.Text;
using System.Runtime.Serialization;
using System.IO;
using System.Runtime.Serialization.Json;

namespace CMM
{

    [DataContract]
    [Serializable]
    public  class TuneOut
    {

        #region

        [DataMember]
        public int DataID = 0;
        [DataMember]
        public string Answer = "";
        [DataMember]
        public double MediaTime = 0;
       
        public TuneOut() { }

        //for data analysis
        public bool FilteredRecord = true;

        #endregion

        public static string JsonWrite(UserSurveyData[] userSurveyDataList)
        {
            TuneOut[] tuneOutList = new TuneOut[userSurveyDataList.Length];
            for (int counter = 0; counter < userSurveyDataList.Length; counter++)
            {
                UserSurveyData userSurveyData = userSurveyDataList[counter];

                tuneOutList[counter] = new TuneOut();
                tuneOutList[counter].DataID = userSurveyData.DataID;
             //   tuneOutList[counter].Answer = Functions.cmm_replace(userSurveyData.Answer2, "'", "");
                tuneOutList[counter].MediaTime = userSurveyData.MediaTime;
            }

            DataContractJsonSerializer serializer = new DataContractJsonSerializer(tuneOutList.GetType());
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.WriteObject(stream, tuneOutList);
                string result = Encoding.Default.GetString(stream.ToArray());

                return result;
            }

        }


        public class Excel
        {
            public static CMM.CMMExcel CreateExcelFile(int projectID, UserSurveyData[] userSurveyDataList)
            {              
                string excelFileName = "Tune Out Data - P" + projectID;
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, "Results", CMM.AdminWebsite.WEBSITE_CONNECT);

                //build the information rows
                #region
                int rowIndex = 0;
               
                cmmExcel.WriteCellHeader(rowIndex, 0, "Media\nTime","",150);
                cmmExcel.WriteCellHeader(rowIndex, 1, "Comments","",500);
                #endregion

                //write out all the data
                #region
                for (int counter = 0; counter < userSurveyDataList.Length; counter++)
                {
                    UserSurveyData record = userSurveyDataList[counter];

                    rowIndex++;
                    cmmExcel.WriteCellData(rowIndex, 0, CMM.Functions.cmm_cint(record.MediaTime));
                    cmmExcel.WriteCellData(rowIndex, 1, record.Answer2);

                }//counter
                #endregion


                cmmExcel.Save();
                return cmmExcel;
            }

           


        }
    }
}
