using Quest.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;

namespace Quest.Table
{
    public static class Main
    {
        private static List<GameDefine.QuestMainStr> NPCGMCIPLPE;

        public static QuestMainStr Get(int DACPJPKFMAG)
        {
            List<QuestMainStr> this_01;

            this_01 = Main.NPCGMCIPLPE;
            return this_01.Find((JPEPGIHBKDG) => JPEPGIHBKDG.mID == DACPJPKFMAG);
        }

        public static List<QuestMainStr> Gets_1(HighCond EDHMHILKEAO)
        {
            List<QuestMainStr> pLVar1;

            pLVar1 = Main.NPCGMCIPLPE;
            pLVar1 = pLVar1.FindAll(x => x.mCondition_Mode.Equals(EDHMHILKEAO));
            return pLVar1;
        }

        static Main()
        {
            NPCGMCIPLPE = new();
        }

        public static void Add(QuestMainStr FPFPKMALOOM)
        {
            int iVar2;
            string message;
            List<QuestMainStr> pLVar3;
            QuestMainStr GStack_88;

            GStack_88 = FPFPKMALOOM;
            pLVar3 = Main.NPCGMCIPLPE;
            iVar2 = pLVar3.FindIndex((LNENGBAHBKI) => LNENGBAHBKI.Equals(GStack_88));
            if ((iVar2) == (-(1)))
            {
                pLVar3 = Main.NPCGMCIPLPE;
                pLVar3.Add(GStack_88);
            }
            else
            {
                message = UtilityClass.StrFormat("Quest main already exists with id:{0}", GStack_88.mID);
                LogClass.DebugLogError(message, null);
            }
            return;
        }

        public static void Clear()
        {
            List<QuestMainStr> this_00;
            this_00 = Main.NPCGMCIPLPE;
            this_00.Clear();
            return;
        }

        public static List<QuestMainStr> Gets(ChapterIndex GKMBPABFCML)
        {
            List<QuestMainStr> pLVar1;
            
            var cIndex = GKMBPABFCML;
            pLVar1 = Main.NPCGMCIPLPE;
            pLVar1 = pLVar1.FindAll((JPEPGIHBKDG) => Inlined.FUN_024e61bc(JPEPGIHBKDG.mChapter, (int)cIndex));
            return pLVar1;
        }

        public static List<QuestMainStr> GetList()
        {
            return NPCGMCIPLPE;
        }
    }
}