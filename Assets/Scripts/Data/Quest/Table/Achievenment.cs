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

        public static void GetValidAchievementsInTable(List<QuestArchievementStr> BHAILGKDLED)
        {
            bool bVar2;
            int iVar3;
            bool uVar4;
            int index;
            List<QuestArchievementStr> pLVar5;
            QuestArchievementStr GStack_a8;

            if ((BHAILGKDLED) != (null))
            {
                index = 0;
                while (true)
                {
                    pLVar5 = Achievenment.NPCGMCIPLPE;
                    iVar3 = pLVar5.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pLVar5 = Achievenment.NPCGMCIPLPE;
                    GStack_a8 = pLVar5[index];
                    var item = GStack_a8;
                    if (item.mGroupID < (1))
                    {
                        pLVar5 = BHAILGKDLED;
                        var auStack_138 = item;
                        GStack_a8 = auStack_138;
                        pLVar5.Add(GStack_a8);
                    }
                    else
                    {
                        pLVar5 = BHAILGKDLED;
                        GStack_a8 = pLVar5.Find((LBMMGPPOFME) =>
                        {
                            return Inlined.FUN_024e61bc(LBMMGPPOFME.mGroupID, item.mGroupID);
                        });
                        var aiStack_f0 = GStack_a8;
                        uVar4 = Inlined.FUN_01b27b38(aiStack_f0);
                        iVar3 = aiStack_f0.mID;
                        if (!uVar4)
                        {
                            pLVar5 = BHAILGKDLED;
                            var auStack_138 = item;
                            GStack_a8 = auStack_138;
                            pLVar5.Add(GStack_a8);
                            index = (index) + (1);
                            continue;
                        }
                        bVar2 = Manager.IsComplete(iVar3);
                        if (bVar2)
                        {
                            pLVar5 = BHAILGKDLED;
                            var auStack_138 = aiStack_f0;
                            GStack_a8 = auStack_138;
                            pLVar5.Remove(GStack_a8);
                            pLVar5 = BHAILGKDLED;
                            auStack_138 = item;
                            GStack_a8 = auStack_138;
                            pLVar5.Add(GStack_a8);
                            index = (index) + (1);
                            continue;
                        }
                    }
                    index = (index) + (1);
                }
            }
            return;
        }

        public static QuestAchievementSubjectStr GetSubjectByID(int DACPJPKFMAG)
        {
            TableManager this_00;

            this_00 = TableManager.Instance;
            return this_00.GetQuestArchievementSubject(DACPJPKFMAG);
        }

    }
}