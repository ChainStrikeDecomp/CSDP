using Quest.Enum;
using System;
using System.Collections.Generic;
using static GameDefine;

namespace Quest.Table
{
    public static class Achievenment
    {
        private static List<GameDefine.QuestArchievementStr> NPCGMCIPLPE = new();

        public static GameDefine.QuestArchievementStr Get(int DACPJPKFMAG)
        {
            List<GameDefine.QuestArchievementStr> this_01 = NPCGMCIPLPE;
            return this_01.Find((JPEPGIHBKDG) => JPEPGIHBKDG.mID == DACPJPKFMAG);
        }

        public static List<GameDefine.QuestArchievementStr> Gets(HighCond IDGMINPAMCJ)
        {
            List<GameDefine.QuestArchievementStr> this_01 = NPCGMCIPLPE;
            return this_01.FindAll((JPEPGIHBKDG) => JPEPGIHBKDG.mCondition_Mode.Equals(IDGMINPAMCJ));
        }

        public static void Add(QuestArchievementStr FPFPKMALOOM)
        {
            int iVar2;
            string message;
            List<QuestArchievementStr> pLVar3;
            QuestArchievementStr GStack_88;

            GStack_88 = FPFPKMALOOM;
            pLVar3 = Achievenment.NPCGMCIPLPE;
            iVar2 = pLVar3.FindIndex((LNENGBAHBKI) => LNENGBAHBKI.Equals(GStack_88));
            if ((iVar2) == (-(1)))
            {
                pLVar3 = Achievenment.NPCGMCIPLPE;
                pLVar3.Add(GStack_88);
            }
            else
            {
                message = UtilityClass.StrFormat("Quest achievement does not exist with id:{0}", GStack_88.mID);
                LogClass.DebugLogError(message, null);
            }
            return;
        }

        public static void Clear()
        {
            List<QuestArchievementStr> this_00;
            this_00 = Achievenment.NPCGMCIPLPE;
            this_00.Clear();
            return;
        }

    }
}