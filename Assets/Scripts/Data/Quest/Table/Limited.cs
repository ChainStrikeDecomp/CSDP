using Quest.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;

namespace Quest.Table
{
    public static class Limited
    {
        private static List<GameDefine.QuestLimitedStr> NPCGMCIPLPE = new();

        public static QuestLimitedStr Get(int DACPJPKFMAG)
        {
            List<QuestLimitedStr> this_01;
            this_01 = Limited.NPCGMCIPLPE;
            return this_01.Find((JPEPGIHBKDG) => JPEPGIHBKDG.mID == DACPJPKFMAG);
        }

        public static List<QuestLimitedStr> Get_1(HighCond IDGMINPAMCJ)
        {
            List<QuestLimitedStr> pLVar1;

            pLVar1 = Limited.NPCGMCIPLPE;
            pLVar1 = pLVar1.FindAll((JPEPGIHBKDG) => JPEPGIHBKDG.mCondition_Mode.Equals(IDGMINPAMCJ));
            return pLVar1;
        }

        public static void Add(QuestLimitedStr FPFPKMALOOM)
        {
            int iVar2;
            string message;
            List<QuestLimitedStr> pLVar3;
            QuestLimitedStr GStack_88;

            GStack_88 = FPFPKMALOOM;
            pLVar3 = Limited.NPCGMCIPLPE;
            iVar2 = pLVar3.FindIndex((LNENGBAHBKI) => LNENGBAHBKI.Equals(GStack_88));
            if ((iVar2) == (-(1)))
            {
                pLVar3 = Limited.NPCGMCIPLPE;
                pLVar3.Add(GStack_88);
            }
            else
            {
                message = UtilityClass.StrFormat("Quest limited already exists with id:{0}", GStack_88.mID);
                LogClass.DebugLogError(message, null);
            }
            return;
        }

        public static void Clear()
        {
            List<QuestLimitedStr> this_00;
            this_00 = Limited.NPCGMCIPLPE;
            this_00.Clear();
            return;
        }
    }
}