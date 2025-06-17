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

    }
}