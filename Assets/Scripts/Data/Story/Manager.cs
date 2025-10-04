using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using static GameDefine;
using static Story.Enum;

namespace Story
{
    public static class Manager
    {
        public static readonly string CHAR_TEXTURE_HEAD_PATH_FORMAT;
        private static Dictionary<int, Dictionary<Story.Enum.MainType, List<GameDefine.StoryTableStr>>> FLLIHNPKMPI;
        private static List<GameDefine.StoryRscTableStr> PEJICLLFFHL;
        private static Action BDCDACHIIOE;
        private static bool _HGKOLFNOMHD_k__BackingField;

        public static bool IsPlay { get => _HGKOLFNOMHD_k__BackingField; set => _HGKOLFNOMHD_k__BackingField = value; }

        static Manager()
        {
            CHAR_TEXTURE_HEAD_PATH_FORMAT = "Direction/Texture/";
            FLLIHNPKMPI = new();
            PEJICLLFFHL = new();
            BDCDACHIIOE = null;
        }

        public static void AddStory(StoryTableStr FPFPKMALOOM)
        {
            int key;
            bool bVar1;
            List<StoryTableStr> pLVar3;
            Dictionary<int, Dictionary<MainType, List<StoryTableStr>>> pDVar4;
            Dictionary<MainType, List<StoryTableStr>> pDVar2;
            StoryTableStr GStack_90;

            pDVar4 = Manager.FLLIHNPKMPI;
            bVar1 = pDVar4.ContainsKey(FPFPKMALOOM.mID);
            if (!(bVar1))
            {
                key = FPFPKMALOOM.mID;
                pDVar4 = Manager.FLLIHNPKMPI;
                pDVar2 = new();
                pDVar4[key] = pDVar2;
            }
            pDVar4 = Manager.FLLIHNPKMPI;
            pDVar2 = pDVar4[FPFPKMALOOM.mID];
            bVar1 = pDVar2.ContainsKey(FPFPKMALOOM.mMainType);
            if (!(bVar1))
            {
                pDVar4 = Manager.FLLIHNPKMPI;
                pDVar2 = pDVar4[FPFPKMALOOM.mID];
                var key_00 = FPFPKMALOOM.mMainType;
                pLVar3 = new();
                pDVar2[key_00] = pLVar3;
            }
            pDVar4 = Manager.FLLIHNPKMPI;
            pDVar2 = pDVar4[FPFPKMALOOM.mID];
            pLVar3 = pDVar2[FPFPKMALOOM.mMainType];
            var auStack_e0 = FPFPKMALOOM;
            GStack_90 = auStack_e0;
            pLVar3.Add(GStack_90);
            return;
        }

        public static void AddStoryRsc(StoryRscTableStr FPFPKMALOOM)
        {
            List<StoryRscTableStr> this_00;
            StoryRscTableStr GStack_40;

            GStack_40.mAwakenCharRscID = FPFPKMALOOM.mAwakenCharRscID;
            GStack_40.mNormalCharRscID = FPFPKMALOOM.mNormalCharRscID;
            this_00 = Manager.PEJICLLFFHL;
            GStack_40.mAwakenIDs = FPFPKMALOOM.mAwakenIDs;
            GStack_40.textID = FPFPKMALOOM.textID;
            this_00.Add(GStack_40);
            return;
        }

        public static void ClearRsc()
        {
            List<StoryRscTableStr> this_00;
            this_00 = Manager.PEJICLLFFHL;
            this_00.Clear();
            return;
        }

        public static void Release()
        {
            foreach(var kp in FLLIHNPKMPI) 
            {
                foreach(var kp2 in kp.Value)
                {
                    kp2.Value.Clear();
                }
                kp.Value.Clear();
            }
            FLLIHNPKMPI.Clear();
        }
    }
}