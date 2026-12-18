using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{

    public class SoundCode
    {
        public string SoundCodeName = "";

        public bool ValidRecord = false;

        public SoundCode() { }
        public static SoundCode[] UnqiueSoundCodeFromGSelectorList(CMM.SongStationGSelectorSettting[] gSelectorSongList, string nonSoundCodeName)
        {
            SoundCode[] soundCodeList = new SoundCode[200];
            for (int counter = 0; counter < soundCodeList.Length; counter++)
            {
                soundCodeList[counter] = new SoundCode();
                soundCodeList[counter].ValidRecord = false;
            }


            int soundCodeIndex = -1;
            for (int counter = 0; counter < gSelectorSongList.Length; counter++)
            {
                SongStationGSelectorSettting songSetting = gSelectorSongList[counter];

                if (!string.IsNullOrEmpty(songSetting.GSelectorSoundCode))
                {
                    bool recordFound = false;
                    for (int soundCodeCounter = 0; soundCodeCounter < soundCodeList.Length; soundCodeCounter++)
                    {
                        SoundCode soundCode = soundCodeList[soundCodeCounter];

                        if (!string.IsNullOrEmpty(soundCode.SoundCodeName))
                        {
                            if (soundCode.SoundCodeName == songSetting.GSelectorSoundCode)
                            {
                                recordFound = true;
                            }

                        }
                    }

                    if (!recordFound)
                    {
                        soundCodeIndex++;
                        soundCodeList[soundCodeIndex].SoundCodeName = songSetting.GSelectorSoundCode;
                        soundCodeList[soundCodeIndex].ValidRecord = true;
                    }
                }
                

            }



            soundCodeList = Array.FindAll(soundCodeList, x => x.ValidRecord == true);

            Array.Sort(soundCodeList, delegate (SoundCode x, SoundCode y) { return x.SoundCodeName.CompareTo(y.SoundCodeName); });

            //add undefined
            soundCodeIndex = soundCodeList.Length;
            Array.Resize(ref soundCodeList, soundCodeList.Length + 1);
            soundCodeList[soundCodeIndex] = new SoundCode();
            soundCodeList[soundCodeIndex].SoundCodeName = nonSoundCodeName;
            soundCodeList[soundCodeIndex].ValidRecord = true;

            return soundCodeList;
        }
    }
}
