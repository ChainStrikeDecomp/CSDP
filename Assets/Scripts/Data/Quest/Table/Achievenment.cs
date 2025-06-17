using Quest.Enum;
using System.Collections.Generic;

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
    }
}