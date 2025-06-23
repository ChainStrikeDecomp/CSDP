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

    }
}