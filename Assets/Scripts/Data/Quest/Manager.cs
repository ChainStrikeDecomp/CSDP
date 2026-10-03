using Quest.Enum;
using Quest.Struct;
using Quest.Table;
using Story;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

namespace Quest
{
    public static class Manager
    {
        private static readonly int JCNLENIGIDB;
        private static List<GameDefine.QuestAchievementObj> GINANJDKLAK;
        private static Dictionary<HighCond, List<CountSet>> PFCELJJIAIJ;
        private static GameDefine.QuestMainStr KDOPJHHICBB;

        static Manager()
        {
            JCNLENIGIDB = 0xc3b4;
            GINANJDKLAK = new();
            PFCELJJIAIJ = new();
        }

        public static int AllClearID
        {
            get => JCNLENIGIDB;
        }

        public static void Update(Dictionary<string, object> GDCDAPAAKAG)
        {
            List<object> pUVar2;

            pUVar2 = GDCDAPAAKAG["quest_achievement_update_list"] as List<object>;

            int index = 0;
            while(true)
            {
                if (pUVar2.Count <= index)
                {
                    return;
                }

                GameDefine.QuestAchievementObj questAchievementObj = new();

                var item = pUVar2[index] as Dictionary<string, object>;
                questAchievementObj.mID = Convert.ToInt32(item["id"]);
                questAchievementObj.mType = (WorkType)Convert.ToInt32(item["type"]);
                questAchievementObj.mReward_ID = Convert.ToInt32(item["reward_id"]);
                questAchievementObj.mInsert_time = Convert.ToInt64(item["insert_time"]);
                questAchievementObj.mCondition_Value = Convert.ToInt32(item["condition_value"]);
                questAchievementObj.mGoalValue = 0;

                var iVar16 = questAchievementObj.mType;
                if (iVar16 == WorkType.TrainingMission)
                {
                    GameDefine.TrainingMissionStr trainingMissionStr = TableManager.Instance.GetTrainingMission(questAchievementObj.mID);
                    questAchievementObj.mGoalValue = trainingMissionStr.mConditionValue;
                    questAchievementObj.mCondition_Mode = (HighCond)trainingMissionStr.mConditionMode;
                    questAchievementObj.mCondition_Type = trainingMissionStr.mConditionType;
                }
                else if (iVar16 == WorkType.Achievement)
                {
                    GameDefine.QuestArchievementStr questArchievementStr = Achievenment.Get(questAchievementObj.mID);
                    questAchievementObj.mGoalValue = questArchievementStr.mCondition_Value;
                    questAchievementObj.mCondition_Mode = (HighCond)questArchievementStr.mCondition_Mode;
                    questAchievementObj.mCondition_Type = questArchievementStr.mCondition_Type;
                }
                else if (iVar16 == WorkType.Quest)
                {
                    GameDefine.QuestMainStr questMainStr = Main.Get(questAchievementObj.mID);
                    questAchievementObj.mGoalValue = questMainStr.mCondition_Value;
                    questAchievementObj.mCondition_Mode = (HighCond)questMainStr.mCondition_Mode;
                    questAchievementObj.mCondition_Type = questMainStr.mCondition_Type;
                }

                var iVar16_ = 0;
                var found = false;
                while (true)
                {
                    var pLVar17 = GINANJDKLAK;
                    var iVar4 = pLVar17.Count;
                    if (iVar4 <= iVar16_) break;

                    var questAchievementObjTemp = pLVar17[iVar16_];

                    if (questAchievementObjTemp.mID == questAchievementObj.mID)
                    {
                        var in_stack100 = questAchievementObj;
                        questAchievementObjTemp = in_stack100;
                        pLVar17[iVar16_] = questAchievementObjTemp;
                        found = true;
                        break;
                    }
                    iVar16_ += 1;
                }

                if (!found)
                {
                    GINANJDKLAK.Add(questAchievementObj);

                    var args = new object[6];
                    args[0] = questAchievementObj.mID.ToString();
                    args[1] = questAchievementObj.mCondition_Mode.ToString();
                    args[2] = questAchievementObj.mCondition_Value.ToString();
                    args[3] = questAchievementObj.mGoalValue.ToString();
                    args[4] = questAchievementObj.mReward_ID.ToString();
                    DateTime DVar12 = ServerTimeInfo.GetTimeStamp(questAchievementObj.mInsert_time, true);
                    args[5] = DVar12.ToString("yyyy-MM-dd HH:mm:ss");

                    var message = string.Format("[Manager Update-New] : {0} | {1} | {2}/{3} | {4} | {5}", args);

                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NETWORK, 0, null);
                }
                index = index + 1;
            }
        }

        public static void UpdateLimited(Dictionary<string, object> GDCDAPAAKAG)
        {
            int iVar3;
            int iVar5;
            int iVar6;
            List<object> this_01;
            Dictionary<string, object> this_02;
            object pUVar10;
            object pUVar11;
            int iVar4;
            object pUVar12;
            long iVar7;
            object value;
            object[] args;
            object pOVar8;
            string message;
            string ppSVar11;
            int index;
            int index_00;
            List<QuestAchievementObj> pLVar12;
            QuestAchievementObj GStack_1a0;
            int iStack_174;
            QuestAchievementObj GStack_170;
            int iStack_144;
            QuestAchievementObj GStack_140;
            int iStack_114;
            QuestAchievementObj GStack_110;
            HighCond iStack_e4;
            QuestAchievementObj GStack_e0;
            int iStack_b4;
            QuestAchievementObj auStack_b0;
            DateTime DStack_68;
            QuestLimitedStr auStack_b1;

            this_01 = GDCDAPAAKAG["daily_quest_update_list"] as List<object>;
            if ((this_01) != (null))
            {
                iVar3 = this_01.Count;
                if (0 < iVar3)
                {
                    index_00 = 0;
                    do
                    {
                        this_02 = this_01[index_00] as Dictionary<string, object>;
                        pUVar10 = this_02["id"];
                        iVar3 = Convert.ToInt32(pUVar10);
                        pUVar11 = this_02["reward_id"];
                        iVar4 = Convert.ToInt32(pUVar11);
                        pUVar12 = this_02["insert_time"];
                        iVar7 = Convert.ToInt64(pUVar12);
                        value = this_02["condition_value"];
                        iVar5 = Convert.ToInt32(value);
                        auStack_b1 = Limited.Get(iVar3);
                        index = 0;
                        while (true)
                        {
                            pLVar12 = Manager.GINANJDKLAK;
                            iVar6 = pLVar12.Count;
                            if ((iVar6) <= (index))
                            {
                                pLVar12 = Manager.GINANJDKLAK;
                                auStack_b0 = new();
                                auStack_b0.mType = WorkType.TimeLimited;
                                auStack_b0.mID = iVar3;
                                auStack_b0.mCondition_Value = iVar5;
                                auStack_b0.mReward_ID = iVar4;
                                auStack_b0.mInsert_time = iVar7;
                                auStack_b0.mGoalValue = auStack_b1.mCondition_Value;
                                pLVar12.Add(auStack_b0);
                                args = new object[6];
                                auStack_b0.mID = iVar3;
                                pOVar8 = auStack_b0.mID.ToString();
                                args[0] = pOVar8;
                                pOVar8 = auStack_b1.mCondition_Mode.ToString();
                                args[1] = pOVar8;
                                pOVar8 = iVar5.ToString();
                                args[2] = pOVar8;
                                pOVar8 = auStack_b1.mCondition_Value.ToString();
                                args[3] = pOVar8;
                                pOVar8 = iVar4.ToString();
                                args[4] = pOVar8;
                                DStack_68 = ServerTimeInfo.GetTimeStamp(iVar7, true);
                                pOVar8 = DStack_68.ToString("yyyy-MM-dd HH:mm:ss");
                                args[5] = pOVar8;
                                ppSVar11 = "Manager UpdateLimited New : {0} | {1} | {2}/{3} | {4} | {5}";
                                message = string.Format(ppSVar11, args);
                                LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                                index_00 = (index_00) + (1);
                                iVar3 = this_01.Count;
                                continue;
                            }
                            pLVar12 = Manager.GINANJDKLAK;
                            auStack_b0 = pLVar12[index];
                            if ((auStack_b0.mID) == (iVar3))
                            {
                                break;
                            }
                            index = (index) + (1);
                        }
                        pLVar12 = Manager.GINANJDKLAK;
                        auStack_b0.mType = WorkType.TimeLimited;
                        auStack_b0.mID = iVar3;
                        auStack_b0.mCondition_Value = iVar5;
                        auStack_b0.mReward_ID = iVar4;
                        auStack_b0.mInsert_time = iVar7;
                        pLVar12[index] = auStack_b0;
                        args = new object[6];
                        pLVar12 = Manager.GINANJDKLAK;
                        auStack_b0 = pLVar12[index];
                        iStack_b4 = auStack_b0.mID;
                        pOVar8 = iStack_b4.ToString();
                        args[0] = pOVar8;
                        pLVar12 = Manager.GINANJDKLAK;
                        GStack_e0 = pLVar12[index];
                        iStack_e4 = GStack_e0.mCondition_Mode;
                        pOVar8 = iStack_e4.ToString();
                        args[1] = pOVar8;
                        pLVar12 = Manager.GINANJDKLAK;
                        GStack_110 = pLVar12[index];
                        iStack_114 = GStack_110.mCondition_Value;
                        pOVar8 = iStack_114.ToString();
                        args[2] = pOVar8;
                        pLVar12 = Manager.GINANJDKLAK;
                        GStack_140 = pLVar12[index];
                        iStack_144 = GStack_140.mGoalValue;
                        pOVar8 = iStack_144.ToString();
                        args[3] = pOVar8;
                        pLVar12 = Manager.GINANJDKLAK;
                        GStack_170 = pLVar12[index];
                        iStack_174 = GStack_170.mReward_ID;
                        pOVar8 = iStack_174.ToString();
                        args[4] = pOVar8;
                        pLVar12 = Manager.GINANJDKLAK;
                        GStack_1a0 = pLVar12[index];
                        iVar7 = GStack_1a0.mInsert_time;
                        DStack_68 = ServerTimeInfo.GetTimeStamp(iVar7, true);
                        pOVar8 = DStack_68.ToString("yyyy-MM-dd HH:mm:ss");
                        args[5] = pOVar8;
                        ppSVar11 = "Manager UpdateLimited New 2 : {0} | {1} | {2}/{3} | {4} | {5} ";
                        message = string.Format(ppSVar11, args);
                        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                        index_00 = (index_00) + (1);
                        iVar3 = this_01.Count;
                    } while ((index_00) < (iVar3));
                }
            }
            Manager.UpdateLimitedQuestTotalCount();
            return;
        }

        public static void Parse(Dictionary<string, object> GDCDAPAAKAG)
        {
            HighCond HVar1;
            int iVar3;
            bool bVar4;
            int iVar5;
            HighCond iVar5_1;
            List<object> pLVar6;
            List<CountSet> pLVar6_1;
            Dictionary<string, object> this_03;
            object pUVar7;
            object[] args;
            object pOVar8;
            string message;
            HighCond[] pAVar11;
            List<QuestMainStr> this_00;
            List<QuestArchievementStr> this_01;
            TableManager pTVar12;
            List<TrainingMissionStr> this_02;
            CountSet pCVar13;
            HighCond pHVar14;
            HighCond IVar15;
            int iVar16;
            HighCond iVar16_1;
            Dictionary<HighCond, List<CountSet>> pDVar17;
            int iVar18;
            uint uVar19;
            List<QuestAchievementObj> pLVar20;
            QuestMainStr GStack_190;
            QuestMainStr auStack_140;
            int iStack_f0;
            int iStack_ec;
            int iStack_e8;
            HighCond iStack_e4;
            TrainingMissionStr auStack_e0;
            QuestArchievementStr auStack_e0_1;
            QuestAchievementObj auStack_88;
            QuestMainStr auStack_e0_2;

            pLVar20 = Manager.GINANJDKLAK;
            pLVar20.Clear();
            pLVar6 = GDCDAPAAKAG["quest_achievement_list"] as List<object>;
            if ((pLVar6) != (null))
            {
                iVar5 = pLVar6.Count;
                if (0 < iVar5)
                {
                    iVar18 = 0;
                    do
                    {
                        this_03 = pLVar6[iVar18] as Dictionary<string, object>;

                        auStack_88 = new();
                        pUVar7 = this_03["id"];
                        iVar5 = Convert.ToInt32(pUVar7);
                        auStack_88.mID = iVar5;
                        pUVar7 = this_03["type"];
                        iVar5 = Convert.ToInt32(pUVar7);
                        auStack_88.mType = (WorkType)iVar5;
                        pUVar7 = this_03["reward_id"];
                        iVar5 = Convert.ToInt32(pUVar7);
                        auStack_88.mReward_ID = iVar5;
                        pUVar7 = this_03["insert_time"];
                        auStack_88.mInsert_time = Convert.ToInt64(pUVar7);
                        pUVar7 = this_03["condition_value"];
                        iVar5 = Convert.ToInt32(pUVar7);
                        auStack_88.mCondition_Value = iVar5;
                        if ((auStack_88.mType) == WorkType.TrainingMission)
                        {
                            pTVar12 = TableManager.Instance;
                            auStack_e0 = pTVar12.GetTrainingMission(auStack_88.mID);
                            auStack_88.mGoalValue = auStack_e0.mConditionValue;
                            auStack_88.mCondition_Mode = (HighCond)auStack_e0.mConditionMode;
                            auStack_88.mCondition_Type = auStack_e0.mConditionType;
                        }
                        else
                        {
                            iVar5 = auStack_88.mID;
                            if ((auStack_88.mType) == WorkType.Achievement)
                            {
                                auStack_e0_1 = Achievenment.Get(iVar5);
                                iVar5 = auStack_e0_1.mCondition_Value;
                                IVar15 = auStack_e0_1.mCondition_Mode;
                                iVar16 = auStack_e0_1.mCondition_Type;
                            }
                            else
                            {
                                if ((auStack_88.mType) != WorkType.Quest)
                                {
                                    goto LAB_0208e134;
                                }
                                auStack_e0_2 = Main.Get(iVar5);
                                iVar5 = auStack_e0_2.mCondition_Value;
                                IVar15 = auStack_e0_2.mCondition_Mode;
                                iVar16 = auStack_e0_2.mCondition_Type;
                            }
                            auStack_88.mGoalValue = iVar5;
                            auStack_88.mCondition_Mode = IVar15;
                            auStack_88.mCondition_Type = iVar16;
                        }
                    LAB_0208e134:
                        args = new object[5];
                        pOVar8 = auStack_88.mID.ToString();
                        args[0] = pOVar8;
                        iStack_e4 = auStack_88.mCondition_Mode;
                        pOVar8 = iStack_e4.ToString();
                        args[1] = pOVar8;
                        iStack_e8 = auStack_88.mCondition_Value;
                        pOVar8 = iStack_e8.ToString();
                        args[2] = pOVar8;
                        iStack_ec = auStack_88.mGoalValue;
                        pOVar8 = iStack_ec.ToString();
                        args[3] = pOVar8;
                        iStack_f0 = auStack_88.mReward_ID;
                        pOVar8 = iStack_f0.ToString();
                        args[4] = pOVar8;
                        message = string.Format("Manager Parse New Quests : {0} | {1} | {2}/{3} | {4}", args);
                        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                        pLVar20 = Manager.GINANJDKLAK;
                        pLVar20.Add(auStack_88);
                        iVar18 = (iVar18) + (1);
                        iVar5 = pLVar6.Count;
                    } while ((iVar18) < (iVar5));
                }
            }
            pDVar17 = Manager.PFCELJJIAIJ;
            pDVar17.Clear();
            pAVar11 = (HighCond[])System.Enum.GetValues(typeof(HighCond));
            uVar19 = 0;
            do
            {
                if (pAVar11.Length <= (uVar19))
                {
                    return;
                }
                pHVar14 = pAVar11[uVar19];
                HVar1 = pHVar14;
                this_00 = Main.Gets_1(HVar1);
                iVar18 = 0;
                while (true)
                {
                    iVar5 = this_00.Count;
                    if ((iVar5) <= (iVar18))
                    {
                        break;
                    }
                    auStack_e0_2 = this_00[iVar18];
                    iVar5_1 = auStack_e0_2.mCondition_Mode;
                    pDVar17 = Manager.PFCELJJIAIJ;
                    bVar4 = pDVar17.ContainsKey(iVar5_1);
                    if (!(bVar4))
                    {
                        pDVar17 = Manager.PFCELJJIAIJ;
                        pLVar6_1 = new();
                        pDVar17[iVar5_1] = pLVar6_1;
                    }
                    pDVar17 = Manager.PFCELJJIAIJ;
                    pLVar6_1 = pDVar17[iVar5_1];
                    auStack_e0_2 = this_00[iVar18];
                    iVar5 = auStack_e0_2.mID;
                    auStack_140 = this_00[iVar18];
                    iVar16 = auStack_140.mCondition_Type;
                    GStack_190 = this_00[iVar18];
                    iVar3 = GStack_190.mCondition_Value;
                    pCVar13 = new(iVar5, 0, iVar16, iVar3, WorkType.Quest);
                    pLVar6_1.Add(pCVar13);
                    iVar18 = (iVar18) + (1);
                }
                HVar1 = pHVar14;
                this_01 = Achievenment.Gets(HVar1);
                iVar18 = 0;
                while (true)
                {
                    iVar5 = this_01.Count;
                    if ((iVar5) <= (iVar18))
                    {
                        break;
                    }
                    auStack_e0_1 = this_01[iVar18];
                    IVar15 = auStack_e0_1.mCondition_Mode;
                    pDVar17 = Manager.PFCELJJIAIJ;
                    bVar4 = pDVar17.ContainsKey(IVar15);
                    if (!(bVar4))
                    {
                        pDVar17 = Manager.PFCELJJIAIJ;
                        pLVar6_1 = new();
                        pDVar17[IVar15] = pLVar6_1;
                    }
                    pDVar17 = Manager.PFCELJJIAIJ;
                    pLVar6_1 = pDVar17[IVar15];
                    auStack_e0_1 = this_01[iVar18];
                    iVar5 = auStack_e0_1.mID;
                    auStack_e0_1 = this_01[iVar18];
                    iVar16 = (int)auStack_e0_1.mCondition_Mode;
                    auStack_e0_1 = this_01[iVar18];
                    iVar3 = auStack_e0_1.mCondition_Type;
                    pCVar13 = new(iVar5, 0, iVar16, iVar3, WorkType.Achievement);
                    pLVar6_1.Add(pCVar13);
                    iVar18 = (iVar18) + (1);
                }
                pTVar12 = TableManager.Instance;
                this_02 = pTVar12.GetTrainingMissionTable((int)pHVar14);
                iVar18 = 0;
                while (true)
                {
                    iVar5 = this_02.Count;
                    if ((iVar5) <= (iVar18))
                    {
                        break;
                    }
                    auStack_e0 = this_02[iVar18];
                    iVar5_1 = (HighCond)auStack_e0.mConditionMode;
                    pDVar17 = Manager.PFCELJJIAIJ;
                    bVar4 = pDVar17.ContainsKey(iVar5_1);
                    if (!(bVar4))
                    {
                        pDVar17 = Manager.PFCELJJIAIJ;
                        pLVar6_1 = new();
                        pDVar17[iVar5_1] = pLVar6_1;
                    }
                    pDVar17 = Manager.PFCELJJIAIJ;
                    pLVar6_1 = pDVar17[iVar5_1];
                    auStack_e0 = this_02[iVar18];
                    iVar5 = auStack_e0.mId;
                    auStack_e0 = this_02[iVar18];
                    iVar16 = auStack_e0.mConditionMode;
                    auStack_e0 = this_02[iVar18];
                    iVar3 = auStack_e0.mConditionValue;
                    pCVar13 = new(iVar5, 0, iVar16, iVar3, WorkType.TrainingMission);
                    pLVar6_1.Add(pCVar13);
                    iVar18 = (iVar18) + (1);
                }
                uVar19 = (uVar19) + (1);
            } while (true);
        }

        public static void ParseLimited(Dictionary<string, object> GDCDAPAAKAG)
        {
            HighCond IDGMINPAMCJ;
            HighCond IVar2;
            int iVar3;
            bool bVar4;
            int iVar5;
            int iVar6;
            int iVar7;
            List<object> pLVar8;
            List<CountSet> pLVar8_1;
            Dictionary<string, object> this_03;
            object pUVar9;
            long POLJIIDCPPP;
            object[] args;
            object pOVar10;
            string message;
            HighCond[] pAVar13;
            List<QuestLimitedStr> this_00;
            CountSet this_01;
            int iVar14;
            int uVar15;
            Dictionary<HighCond, List<CountSet>> pDVar16;
            List<QuestAchievementObj> this_02;
            int uVar17;
            QuestLimitedStr GStack_150;
            QuestAchievementObj auStack_108;
            int iStack_dc;
            int iStack_c0;
            int uStack_bc;
            int iStack_b8;
            HighCond IStack_b4;
            QuestLimitedStr GStack_b0;
            DateTime DStack_68;

            pLVar8 = GDCDAPAAKAG["daily_quest_list"] as List<object>;
            if ((pLVar8) != (null))
            {
                iVar5 = pLVar8.Count;
                if (0 < iVar5)
                {
                    iVar14 = 0;
                    do
                    {
                        this_03 = pLVar8[iVar14] as Dictionary<string, object>;
                        pUVar9 = this_03["id"];
                        iVar5 = Convert.ToInt32(pUVar9);
                        pUVar9 = this_03["reward_id"];
                        iVar6 = Convert.ToInt32(pUVar9);
                        pUVar9 = this_03["insert_time"];
                        POLJIIDCPPP = Convert.ToInt64(pUVar9);
                        pUVar9 = this_03["condition_value"];
                        iVar7 = Convert.ToInt32(pUVar9);
                        GStack_b0 = Limited.Get(iVar5);
                        uVar15 = GStack_b0.mCondition_Value;
                        iVar3 = GStack_b0.mCondition_Type;
                        IVar2 = GStack_b0.mCondition_Mode;
                        uVar17 = GStack_b0.mCondition_Value;
                        args = new object[6];
                        pOVar10 = iVar5.ToString();
                        args[0] = pOVar10;
                        IStack_b4 = IVar2;
                        pOVar10 = IStack_b4.ToString();
                        args[1] = pOVar10;
                        iStack_b8 = iVar7;
                        pOVar10 = iStack_b8.ToString();
                        args[2] = pOVar10;
                        uStack_bc = uVar15;
                        pOVar10 = uStack_bc.ToString();
                        args[3] = pOVar10;
                        iStack_c0 = iVar6;
                        pOVar10 = iStack_c0.ToString();
                        args[4] = pOVar10;
                        DStack_68 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
                        pOVar10 = DStack_68.ToString("yyyy-MM-dd HH:mm:ss");
                        args[5] = pOVar10;
                        message = string.Format("Quest Manager Parse New Limited : {0} | {1} | {2}/{3} | {4} | {5}", args);
                        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                        this_02 = Manager.GINANJDKLAK;
                        auStack_108 = new();
                        auStack_108.mCondition_Mode = IVar2;
                        auStack_108.mCondition_Type = iVar3;
                        auStack_108.mType = WorkType.TimeLimited;
                        auStack_108.mID = iVar5;
                        auStack_108.mCondition_Value = iVar7;
                        auStack_108.mReward_ID = iVar6;
                        auStack_108.mInsert_time = POLJIIDCPPP;
                        auStack_108.mGoalValue = uVar15;
                        this_02.Add(auStack_108);
                        iVar14 = (iVar14) + (1);
                        iVar5 = pLVar8.Count;
                    } while ((iVar14) < (iVar5));
                }
            }
            pAVar13 = (HighCond[])System.Enum.GetValues(typeof(HighCond));
            uVar15 = 0;
            do
            {
                if (pAVar13.Length <= (uVar15))
                {
                    Manager.UpdateLimitedQuestTotalCount();
                    return;
                }
                IDGMINPAMCJ = pAVar13[uVar15];
                this_00 = Limited.Get_1(IDGMINPAMCJ);
                iVar14 = 0;
                while (true)
                {
                    iVar5 = this_00.Count;
                    if ((iVar5) <= (iVar14))
                    {
                        break;
                    }
                    GStack_b0 = this_00[iVar14];
                    IVar2 = GStack_b0.mCondition_Mode;
                    pDVar16 = Manager.PFCELJJIAIJ;
                    bVar4 = pDVar16.ContainsKey(IVar2);
                    if (!(bVar4))
                    {
                        pDVar16 = Manager.PFCELJJIAIJ;
                        pLVar8_1 = new();
                        pDVar16[IVar2] = pLVar8_1;
                    }
                    pDVar16 = Manager.PFCELJJIAIJ;
                    pLVar8_1 = pDVar16[IVar2];
                    GStack_b0 = this_00[iVar14];
                    iVar5 = GStack_b0.mID;
                    GStack_150 = this_00[iVar14];
                    iVar6 = GStack_150.mCondition_Value;
                    this_01 = new(iVar5, 0, GStack_150.mCondition_Type, iVar6, WorkType.TimeLimited);
                    pLVar8_1.Add(this_01);
                    iVar14 = (iVar14) + (1);
                }
                uVar15 = (uVar15) + (1);
            } while (true);
        }

        public static int UpdateLimitedQuestTotalCount()
        {
            int iVar1;
            int iVar2;
            long lVar4;
            long lVar5;
            TableManager this_01;
            object pOVar6;
            string pSVar7;
            int index;
            List<QuestAchievementObj> pLVar11;
            int iVar12;
            GameDefine.GameTableDataStr GVar13;
            QuestAchievementObj local_118;
            DateTime local_c8;
            QuestAchievementObj local_c0;
            QuestAchievementObj local_90;

            index = 0;
            iVar12 = 0;
            while (true)
            {
                pLVar11 = Manager.GINANJDKLAK;
                iVar1 = pLVar11.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                pLVar11 = Manager.GINANJDKLAK;
                local_90 = pLVar11[index];
                local_c0 = local_90;
                if (0 < local_c0.mID && ((local_c0.mType) == WorkType.TimeLimited))
                {
                    local_c8 = ServerTimeInfo.GetDateTimeMidNightInToday();
                    lVar4 = local_c8.Ticks;
                    local_c8 = ServerTimeInfo.GetTimeStamp(local_c0.mInsert_time, true);
                    lVar5 = local_c8.Ticks;
                    if ((0) < ((lVar4) - (lVar5)))
                    {
                        iVar1 = local_c0.mID;
                        if ((iVar1) != (Manager.JCNLENIGIDB))
                        {
                            iVar12 = (iVar12) + (1);
                        }
                    }
                }
                index = (index) + (1);
            }
            this_01 = TableManager.Instance;
            GVar13 = this_01.GetGameInfo(0xc36f4, 0);
            pLVar11 = Manager.GINANJDKLAK;
            iVar1 = pLVar11.FindIndex((LBMMGPPOFME) => LBMMGPPOFME.mID == JCNLENIGIDB);
            if ((-(1)) < (iVar1))
            {
                pLVar11 = Manager.GINANJDKLAK;
                iVar2 = pLVar11.Count;
                if ((iVar1) < (iVar2))
                {
                    pLVar11 = Manager.GINANJDKLAK;
                    local_118 = pLVar11[iVar1];
                    pLVar11 = Manager.GINANJDKLAK;
                    local_90 = local_118;
                    local_90.mGoalValue = (iVar12) - (GVar13.mValue01);
                    pLVar11[iVar1] = local_90;
                    pOVar6 = iVar12.ToString();
                    pSVar7 = string.Format("Quest Manager LimitedQuestTotalCount : {0}", pOVar6);
                    LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                }
            }
            pOVar6 = iVar12.ToString();
            pSVar7 = string.Format("Quest Manager LimitedQuestTotalCount : {0}", pOVar6);
            LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
            return (iVar12) - (GVar13.mValue01);
        }

        public static void InitCounter()
        {
            int iVar1;
            bool uVar2;
            CountSet this_01;
            List<CountSet> pLVar3;
            int index;
            Dictionary<HighCond, List<CountSet>> this_00;

            this_00 = PFCELJJIAIJ;
            var auStack_78 = this_00.GetEnumerator();
            uVar2 = auStack_78.MoveNext();
            do
            {
                if (!uVar2)
                {
                    return;
                }
                index = 0;
                while (true)
                {
                    var auVar4 = auStack_78.Current;
                    var auStack_88 = auVar4;
                    pLVar3 = auStack_88.Value;
                    iVar1 = pLVar3.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    auVar4 = auStack_78.Current;
                    auStack_88 = auVar4;
                    pLVar3 = auStack_88.Value;
                    this_01 = pLVar3[index];
                    this_01.ResetValue();
                    index = (index) + (1);
                }
                uVar2 = auStack_78.MoveNext();
            } while (true);
        }

        public static void Counting(HighCond JFJENMNBEAN, int LNENGBAHBKI)
        {
            short sVar1;
            bool bVar2;
            int iVar3;
            bool uVar6;
            CountSet pDVar8;
            TableManager pTVar9;
            CountSet pCVar11;
            List<CountSet> pLVar12;
            int index;
            Dictionary<HighCond, List<CountSet>> pDVar13;
            HighCond local_64;

            local_64 = JFJENMNBEAN;
            pDVar13 = PFCELJJIAIJ;
            bVar2 = pDVar13.ContainsKey(JFJENMNBEAN);
            if (bVar2)
            {
                index = 0;
                while (true)
                {
                    pDVar13 = Manager.PFCELJJIAIJ;
                    pLVar12 = pDVar13[local_64];
                    iVar3 = pLVar12.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    uVar6 = local_64.Equals(HighCond._103);
                    if (!uVar6)
                    {
                        uVar6 = local_64.Equals(HighCond._124);
                        if (uVar6)
                        {
                            pDVar13 = Manager.PFCELJJIAIJ;
                            pLVar12 = pDVar13[local_64];
                            pCVar11 = pLVar12[index];
                            iVar3 = 1;
                            pCVar11.Count(iVar3);
                            index = (index) + (1);
                            continue;
                        }
                        uVar6 = local_64.Equals(HighCond._142);
                        if (!uVar6)
                        {
                            uVar6 = local_64.Equals(HighCond._144);
                            if (!uVar6)
                            {
                                uVar6 = local_64.Equals(HighCond._145);
                                if (!uVar6)
                                {
                                    uVar6 = local_64.Equals(HighCond._189);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    uVar6 = local_64.Equals(HighCond._200);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    uVar6 = local_64.Equals(HighCond._201);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    uVar6 = local_64.Equals(HighCond._202);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    uVar6 = local_64.Equals(HighCond._203);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    uVar6 = local_64.Equals(HighCond._188);
                                    if (uVar6)
                                    {
                                        pDVar13 = Manager.PFCELJJIAIJ;
                                        pLVar12 = pDVar13[local_64];
                                        pCVar11 = pLVar12[index];
                                        iVar3 = 1;
                                        pCVar11.Count(iVar3);
                                        index = (index) + (1);
                                        continue;
                                    }
                                    local_64.Equals(HighCond._187);
                                    pDVar13 = Manager.PFCELJJIAIJ;
                                    pLVar12 = pDVar13[local_64];
                                    pCVar11 = pLVar12[index];
                                    iVar3 = LNENGBAHBKI;
                                    pCVar11.Count(iVar3);
                                    index = (index) + (1);
                                    continue;
                                }
                                pDVar13 = Manager.PFCELJJIAIJ;
                                pLVar12 = pDVar13[local_64];
                                pCVar11 = pLVar12[index];
                                pCVar11.Update(LNENGBAHBKI);
                            }
                            else
                            {
                                pDVar13 = Manager.PFCELJJIAIJ;
                                pLVar12 = pDVar13[local_64];
                                pDVar8 = pLVar12[index];
                                if ((pDVar8.mCondType) <= (LNENGBAHBKI))
                                {
                                    pDVar13 = Manager.PFCELJJIAIJ;
                                    pLVar12 = pDVar13[local_64];
                                    pCVar11 = pLVar12[index];
                                    iVar3 = 1;
                                    pCVar11.Count(iVar3);
                                    index = (index) + (1);
                                    continue;
                                }
                            }
                        }
                        else
                        {
                            pDVar13 = Manager.PFCELJJIAIJ;
                            pLVar12 = pDVar13[local_64];
                            pDVar8 = pLVar12[index];
                            if ((0) < pDVar8.mCondValue)
                            {
                                pTVar9 = TableManager.Instance;
                                var local_1d8 = pTVar9.GetCharacterTable(LNENGBAHBKI);
                                var auStack_120 = local_1d8;
                                uVar6 = auStack_120.mCharacterTypeEnum.Equals(ECHARACTER_TYPE.GIMMICK_TOWER);
                                if (uVar6)
                                {
                                    pDVar13 = Manager.PFCELJJIAIJ;
                                    pLVar12 = pDVar13[local_64];
                                    pCVar11 = pLVar12[index];
                                    iVar3 = 1;
                                    pCVar11.Count(iVar3);
                                    index = (index) + (1);
                                    continue;
                                }
                            }
                        }
                    }
                    else
                    {
                        pDVar13 = Manager.PFCELJJIAIJ;
                        pLVar12 = pDVar13[local_64];
                        pDVar8 = pLVar12[index];
                        if ((0) < (pDVar8.mCondType))
                        {
                            pTVar9 = TableManager.Instance;
                            var local_1d8 = pTVar9.GetCharacterTable(LNENGBAHBKI);
                            sVar1 = local_1d8.mCharacterGroupUID;
                            pDVar13 = Manager.PFCELJJIAIJ;
                            pLVar12 = pDVar13[local_64];
                            pDVar8 = pLVar12[index];
                            if ((pDVar8.mCondType) != (sVar1))
                            {
                                index = (index) + (1);
                                continue;
                            }
                        }
                        pDVar13 = Manager.PFCELJJIAIJ;
                        pLVar12 = pDVar13[local_64];
                        pCVar11 = pLVar12[index];
                        iVar3 = 1;
                        pCVar11.Count(iVar3);
                    }
                    index = (index) + (1);
                }
            }
            return;
        }

        public static QuestAchievementObj Get_1(WorkType ANCPINIMGLI, int DACPJPKFMAG)
        {
            List<QuestAchievementObj> this_01;

            this_01 = GINANJDKLAK;
            return this_01.Find((JPEPGIHBKDG) =>
            {
                bool bVar1;
                WorkType iStack_24;

                if ((JPEPGIHBKDG.mID) == DACPJPKFMAG)
                {
                    iStack_24 = ANCPINIMGLI;
                    bVar1 = JPEPGIHBKDG.mType.Equals(iStack_24);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
        }

        public static int[] GetArrayCountByWorkType()
        {
            int iVar2;
            int[] pIVar3;
            List<QuestArchievementStr> pLVar4;
            UPSceneManager this_06;
            long IAMCPHFLFLO;
            List<QuestAchievementObj> this_00;
            List<QuestMainStr> this_01;
            int index;
            List<QuestAchievementObj> pLVar7;
            List<QuestArchievementStr> pLStack_68;

            pIVar3 = new int[5];
            pLVar4 = new();
            pLStack_68 = pLVar4;
            Achievenment.GetValidAchievementsInTable(pLStack_68);
            this_06 = UPSceneManager.Instance;
            var DStack_70 = this_06.RefreshTime;
            IAMCPHFLFLO = Inlined.FUN_013a57a8(DStack_70);
            this_00 = Manager.GetsForTemp(WorkType.TimeLimited, IAMCPHFLFLO);
            this_01 = Main.GetList();
            index = 0;
            do
            {
                pLVar7 = GINANJDKLAK;
                iVar2 = pLVar7.Count;
                if ((iVar2) <= (index))
                {
                    return pIVar3;
                }
                pLVar7 = GINANJDKLAK;
                var auStack_98 = pLVar7[index];
                var quest_item = auStack_98;
                if ((quest_item.mType) != (WorkType.TrainingMission))
                {
                    iVar2 = this_00.FindIndex((LBMMGPPOFME) => Inlined.FUN_024e61bc(LBMMGPPOFME.mID, quest_item.mID));
                    if ((iVar2) == (-(1)))
                    {
                        iVar2 = this_01.FindIndex((LBMMGPPOFME) => Inlined.FUN_024e61bc(LBMMGPPOFME.mID, quest_item.mID));
                        pLVar4 = pLStack_68;
                        if ((iVar2) == (-(1)))
                        {
                            iVar2 = pLVar4.FindIndex((LBMMGPPOFME) => Inlined.FUN_024e61bc(LBMMGPPOFME.mID, quest_item.mID));
                            if ((iVar2) == (-(1)))
                            {
                                index = (index) + (1);
                                continue;
                            }
                        }
                    }
                    if (((quest_item.mGoalValue) != (0)) && Inlined.FUN_01b27ae4(quest_item))
                    {
                        var uVar1 = quest_item.mType;
                        if (uVar1 != WorkType.None && uVar1 != WorkType.MAX)
                        {
                            pIVar3[(int)uVar1] = (pIVar3[(int)uVar1]) + (1);
                        }
                        else
                        {
                            LogClass.DebugLogWarning("New ì¹´ì?´í?? í?  ë?? ì??ì?¸ì??í?­ ë°?ì??! ì?¬ê¸°í??ë©´ ì??ë?¨! ì²´í?¬ì??ë§?", null);
                        }
                    }
                }
                index = (index) + (1);
            } while (true);
        }

        public static List<CountSet> GetCountedList()
        {
            HighCond EDHMHILKEAO;
            int LNENGBAHBKI;
            int DACPJPKFMAG;
            WorkType BJNMJLJEPAF;
            bool bVar1;
            int iVar2;
            List<CountSet> this_02;
            bool uVar3;
            CountSet pDVar4;
            object[] args;
            string message;
            CountSet this_00;
            List<CountSet> pLVar8;
            int index;
            Dictionary<HighCond, List<CountSet>> this_01;

            this_02 = new();
            this_01 = Manager.PFCELJJIAIJ;
            var local_f8 = this_01.GetEnumerator();
            var local_90 = local_f8;
            uVar3 = local_90.MoveNext();
            do
            {
                if (!uVar3)
                {
                    return this_02;
                }
                index = 0;
                while (true)
                {
                    var local_a0 = local_90.Current;
                    pLVar8 = local_a0.Value;
                    iVar2 = pLVar8.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    local_a0 = local_90.Current;
                    pLVar8 = local_a0.Value;
                    pDVar4 = pLVar8[index];
                    if ((0) < (pDVar4.mValue))
                    {
                        EDHMHILKEAO = (HighCond) pDVar4.mCondType;
                        LNENGBAHBKI = (pDVar4.mCondValue);
                        bVar1 = Manager.CheckCondition(EDHMHILKEAO, LNENGBAHBKI);
                        if (bVar1)
                        {
                            if ((pDVar4.mWorkType) == WorkType.Quest)
                            {
                                iVar2 = (pDVar4.mID);
                                var local_f8_1 = Manager.Get(iVar2);
                                var local_d0 = local_f8_1;
                                bVar1 = Inlined.FUN_01b27aa8(local_d0);
                                if (!(bVar1))
                                {
                                    index = (index) + (1);
                                    continue;
                                }
                            }
                            args = new object[4];
                            args[0] = pDVar4.mID;
                            local_a0 = local_90.Current;
                            var local_fc = local_a0.Key;
                            args[1] = local_fc;
                            var local_100 = pDVar4.mValue;
                            args[2] = local_100;
                            var local_104 = (pDVar4.mCondValue);
                            args[3] = local_104;
                            message = string.Format("�?�?� 결과 카�?��?? �?보 : {0} | {1} | {2}/{3}", args);
                            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_QUEST, 0, null);
                            iVar2 = pDVar4.mValue;
                            DACPJPKFMAG = (pDVar4.mID);
                            BJNMJLJEPAF = pDVar4.mWorkType;
                            this_00 = new(DACPJPKFMAG, iVar2, 0, 0, BJNMJLJEPAF);
                            this_02.Add(this_00);
                        }
                    }
                    index = (index) + (1);
                }
                uVar3 = local_90.MoveNext();
            } while (true);
        }

        public static QuestAchievementObj Get(int DACPJPKFMAG)
        {
            return GINANJDKLAK.Find((JPEPGIHBKDG) => JPEPGIHBKDG.mID == DACPJPKFMAG);
        }

        public static bool CheckCondition(HighCond EDHMHILKEAO, int LNENGBAHBKI)
        {
            bool bVar1;
            GameInfo this_01;
            bool uVar2;
            UserInfo this_00;

            if ((EDHMHILKEAO) == (HighCond) 150)
            {
                var local_138 = Manager.Get(LNENGBAHBKI);
                var local_70 = local_138;
                uVar2 = Inlined.FUN_01b27b14(local_70);
                if (!uVar2)
                {
                    return false;
                }
            }
            else if (EDHMHILKEAO == (HighCond) 129)
            {
                this_00 = UserInfo.Instance;
                var local_138 = this_00.UserInfoObj;
                if ((local_138.mLevel) < (LNENGBAHBKI))
                {
                    return false;
                }
            }
            else if (EDHMHILKEAO == (HighCond) 102)
            {
                this_01 = GameInfo.Instance;
                bVar1 = this_01.IsClearedStage(LNENGBAHBKI, true);
                if (!(bVar1))
                {
                    return false;
                }
            }
            return true;
        }

        public static int FindStageClearQuestID(StageStr KGLIBNHAPHA)
        {
            bool uVar1;
            List<QuestAchievementObj> this_01;

            var auStack_158 = KGLIBNHAPHA;
            var stage = auStack_158;
            this_01 = Manager.GINANJDKLAK;
            var auStack_180 = this_01.Find((JPEPGIHBKDG) =>
            {
                if (((JPEPGIHBKDG.mType) == WorkType.Quest) && ((JPEPGIHBKDG.mCondition_Mode) == (HighCond)102))
                {
                    return (JPEPGIHBKDG.mCondition_Type) == (stage.mID);
                }
                return false;
            });
            var uStack_60 = auStack_180;
            uVar1 = Inlined.FUN_01b27ae4(uStack_60);
            if (!uVar1)
            {
                uStack_60.mID = 0;
            }
            return uStack_60.mID;
        }

        public static void CaptureProgressingMainQuest()
        {
            QuestMainStr GStack_70;

            GStack_70 = Manager.GetFocusedQuest(false);
            KDOPJHHICBB = GStack_70;
            return;
        }

        public static QuestMainStr GetCapturedMainQuest()
        {
            return KDOPJHHICBB;
        }

        public static QuestMainStr GetFocusedQuest(bool PBNNNGJCKJI)
        {
            bool bVar1;
            int iVar2;
            List<QuestMainStr> pLVar3;
            ChapterIndex GKMBPABFCML;
            int index;
            QuestMainStr local_b0;

            GKMBPABFCML = GameDefine.ChapterIndex.Chapter1;
            do
            {
                pLVar3 = Main.Gets(GKMBPABFCML);
                pLVar3 = pLVar3.FindAll((JPEPGIHBKDG) =>
                {
                    bool bVar1;

                    bVar1 = JPEPGIHBKDG.mType.Equals(MainQuestType.Main);
                    return bVar1;
                });
                index = 0;
                while (true)
                {
                    iVar2 = pLVar3.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    local_b0 = pLVar3[index];
                    iVar2 = local_b0.mID;
                    bVar1 = Manager.IsIng(iVar2);
                    if (bVar1)
                    {
                        return pLVar3[index];
                    }
                    index = (index) + (1);
                }
                GKMBPABFCML = (GKMBPABFCML) + 1;
            } while ((GKMBPABFCML) != (GameDefine.ChapterIndex.MAX));
            if (PBNNNGJCKJI)
            {
                pLVar3 = Main.Gets(GameDefine.ChapterIndex.Chapter8);
                pLVar3 = pLVar3.FindAll((JPEPGIHBKDG) =>
                {
                    bool bVar1;

                    bVar1 = JPEPGIHBKDG.mType.Equals(MainQuestType.Main);
                    return bVar1;
                });
                if (((pLVar3) != (null)) && pLVar3.Count != 0)
                {
                    index = 0;
                    return pLVar3[index];
                }
            }
            return new();
        }

        public static bool IsComplete(int DACPJPKFMAG)
        {
            bool bVar1;

            if ((DACPJPKFMAG) == (0))
            {
                bVar1 = true;
            }
            else
            {
                var local_78 = Get(DACPJPKFMAG);
                var local_50 = local_78;
                bVar1 = Inlined.FUN_01b27b14(local_50);
            }
            return bVar1;
        }

        public static bool IsIng(int DACPJPKFMAG)
        {
            bool bVar1;

            if ((DACPJPKFMAG) == (0))
            {
                bVar1 = true;
            }
            else
            {
                var local_78 = Manager.Get(DACPJPKFMAG);
                var local_50 = local_78;
                bVar1 = Inlined.FUN_01b27aa8(local_50);
            }
            return bVar1;
        }

        public static List<QuestAchievementObj> GetsForTemp(WorkType ANCPINIMGLI, long IAMCPHFLFLO)
        {
            List<QuestAchievementObj> pLVar1;
            
            var wType = ANCPINIMGLI;
            var ValidDateTick = IAMCPHFLFLO;
            pLVar1 = GINANJDKLAK;
            pLVar1 = pLVar1.FindAll((JPEPGIHBKDG) =>
            {
                bool bVar1;
                bool uVar4;
                long lVar6;
                long POLJIIDCPPP;
                long lVar7;
                DateTime DStack_38;

                var iStack_44 = wType;
                uVar4 = JPEPGIHBKDG.mType.Equals(iStack_44);
                if (!uVar4)
                {
                    bVar1 = false;
                }
                else
                {
                    lVar7 = ValidDateTick;
                    if ((lVar7) == (0))
                    {
                        bVar1 = true;
                    }
                    else
                    {
                        POLJIIDCPPP = JPEPGIHBKDG.mInsert_time;
                        DStack_38 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
                        lVar6 = Inlined.FUN_013a57a8(DStack_38);
                        bVar1 = (0) < ((lVar7) - (lVar6));
                    }
                }
                return bVar1;
            });
            return pLVar1;
        }

        public static void ReqRewardLimited(int DACPJPKFMAG, string GKPINPJNDFO)
        {
            NetworkManager this_00;
            HttpData_GetDailyQuestReward this_01;
            
            var goal_desc = GKPINPJNDFO;
            this_00 = NetworkManager.Instance;
            this_01 = new(DACPJPKFMAG);
            this_00.SendPacket<HttpData_GetDailyQuestReward>(this_01, (GDCDAPAAKAG) =>
            {
                bool bVar4;
                int iVar5;
                Dictionary<string, object> GDCDAPAAKAG_00;
                UIManager pUVar6;
                UI_Popup_Reward this_00;
                UI_Popup_Reward_Simple this_01;
                TableManager pTVar7;
                string GAFAKDPMIEG;
                string JOPFAMBEBEI;
                UserInfo pUVar8;
                CommonMessageBox pCVar9;
                List<RewardItemObj.Item> this_02;
                int index;
                RewardItemObj LDINNJBBFJJ;

                if (((GDCDAPAAKAG) == (null)) || !GDCDAPAAKAG.ContainsKey("reward_obj"))
                {
                    pCVar9 = CommonMessageBox.Instance;
                    if ((pCVar9) != (null))
                    {
                        pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "dictionary ê°? null ì?´ê±°ë?? reward_obj í?¤ê°?ì?? ì??ë²?ì??ì?? ì??ì¤¬ë?¤.");
                        return;
                    }
                }
                GDCDAPAAKAG_00 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
                LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
                this_02 = LDINNJBBFJJ.mReward_item_obj_list;
                var uVar1 = (LDINNJBBFJJ.mItemType);
                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar7 = TableManager.Instance;
                    var auStack_198 = this_02[0];
                    var GStack_258 = pTVar7.GetCharacterTable(auStack_198.mCharObj.mUID);
                    if ((GStack_258.mMaterial_type) != (0))
                    {
                        pUVar6 = UIManager.Instance;
                        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                        this_01.Init(LDINNJBBFJJ, false, 0, null);
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = LDINNJBBFJJ.mItemType;
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        var GStack_360 = auStack_198_2.mEquipObj;
                                        pUVar8.AddNewEquip(GStack_360);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198_2.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        var GStack_258_2 = auStack_198_2;
                                        var GStack_318 = GStack_258_2;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                    pUVar6 = UIManager.Instance;
                    this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    bVar4 = this_00 != null;
                    if (!(bVar4))
                    {
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = LDINNJBBFJJ.mItemType;
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        var GStack_360 = auStack_198_1.mEquipObj;
                                        pUVar8.AddNewEquip(GStack_360);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198_1.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        var GStack_258_1 = auStack_198_1;
                                        var GStack_318 = GStack_258_1;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                }
                else
                {
                    if ((uVar1) != EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pUVar6 = UIManager.Instance;
                        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                        this_01.Init(LDINNJBBFJJ, false, 0, null);
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = LDINNJBBFJJ.mItemType;
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_360 = auStack_198.mEquipObj;
                                        pUVar8.AddNewEquip(GStack_360);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_258 = auStack_198;
                                        var GStack_318 = GStack_258;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                    pUVar6 = UIManager.Instance;
                    this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    bVar4 = this_00 != null;
                    if (!(bVar4))
                    {
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = LDINNJBBFJJ.mItemType;
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_360 = auStack_198.mEquipObj;
                                        pUVar8.AddNewEquip(GStack_360);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_258 = auStack_198;
                                        var GStack_318 = GStack_258;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                }
                pTVar7 = TableManager.Instance;
                GAFAKDPMIEG = pTVar7.GetDescription("quest_btn_0003");
                pTVar7 = TableManager.Instance;
                JOPFAMBEBEI = pTVar7.GetDescription("quest_txt_0007");
                this_00.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, null, 0, goal_desc);
            LAB_017e0a2c:
                if (((this_02) == (null)) || this_02.Count == 0)
                {
                    pCVar9 = CommonMessageBox.Instance;
                    pCVar9.ShowDebug("HttpData_GetDailyQuestReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                }
                else
                {
                    iVar5 = this_02.Count;
                    if ((0) < (iVar5))
                    {
                        index = 0;
                        do
                        {
                            uVar1 = LDINNJBBFJJ.mItemType;
                            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                var GStack_360 = auStack_198.mEquipObj;
                                pUVar8.AddNewEquip(GStack_360);
                            }
                            else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                pUVar8.AddItemObj(auStack_198.mItemObj);
                            }
                            else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                var GStack_258 = auStack_198;
                                var GStack_318 = GStack_258;
                                pUVar8.AddNewChar(GStack_318.mCharObj);
                            }
                            index = (index) + (1);
                            iVar5 = this_02.Count;
                        } while ((index) < (iVar5));
                    }
                }
                return;
            }, true);
            return;
        }

        public static bool IsClear(int DACPJPKFMAG)
        {
            bool bVar1;

            if ((DACPJPKFMAG) == (0))
            {
                bVar1 = true;
            }
            else
            {
                var local_78 = Manager.Get(DACPJPKFMAG);
                var local_50 = local_78;
                bVar1 = Inlined.FUN_01b27ae4(local_50);
            }
            return bVar1;
        }

        public static int ProcessRate(int DACPJPKFMAG)
        {
            int iVar1;
            int iVar2;
            int iVar3;
            bool uVar4;

            var auStack_78 = Manager.Get(DACPJPKFMAG);
            var uStack_50 = auStack_78;
            uVar4 = Inlined.FUN_01b27a98(uStack_50);
            if (!uVar4)
            {
                iVar3 = 0;
            }
            else
            {
                iVar1 = uStack_50.mCondition_Value;
                iVar2 = uStack_50.mGoalValue;
                iVar3 = Mathf.RoundToInt(((iVar1) / ((float)iVar2)) * (100.0f));
            }
            return iVar3;
        }

        public static void ReqReward(int DACPJPKFMAG, string GKPINPJNDFO)
        {
            NetworkManager this_00;
            HttpData_GetQuestAchievementReward this_01;
            
            var goal_desc = GKPINPJNDFO;
            if ((DACPJPKFMAG) < (1))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            this_01 = new(DACPJPKFMAG);
            this_00.SendPacket<HttpData_GetQuestAchievementReward>(this_01, (GDCDAPAAKAG) =>
            {
                bool bVar4;
                int iVar5;
                Dictionary<string, object> GDCDAPAAKAG_00;
                UIManager pUVar6;
                UI_Popup_Reward this_00;
                UI_Popup_Reward_Simple this_01;
                TableManager pTVar7;
                string GAFAKDPMIEG;
                string JOPFAMBEBEI;
                UserInfo pUVar8;
                CommonMessageBox pCVar9;
                List<RewardItemObj.Item> this_02;
                int index;
                RewardItemObj LDINNJBBFJJ;

                if (((GDCDAPAAKAG) == (null)) || !GDCDAPAAKAG.ContainsKey("reward_obj"))
                {
                    pCVar9 = CommonMessageBox.Instance;
                    if ((pCVar9) != (null))
                    {
                        pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "dictionary ê°? null ì?´ê±°ë?? reward_obj í?¤ê°?ì?? ì??ë²?ì??ì?? ì??ì¤¬ë?¤.");
                        return;
                    }
                }
                GDCDAPAAKAG_00 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
                LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG_00, false);
                this_02 = LDINNJBBFJJ.mReward_item_obj_list;
                var uVar1 = (LDINNJBBFJJ.mItemType);
                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar7 = TableManager.Instance;
                    var auStack_198 = this_02[0];
                    var GStack_258 = pTVar7.GetCharacterTable(auStack_198.mCharObj.mUID);
                    if ((GStack_258.mMaterial_type) != (0))
                    {
                        pUVar6 = UIManager.Instance;
                        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                        this_01.Init(LDINNJBBFJJ, false, 0, null);
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = (LDINNJBBFJJ.mItemType);
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        pUVar8.AddNewEquip(auStack_198_2.mEquipObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198_2.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_2 = this_02[index];
                                        var GStack_258_2 = auStack_198_2;
                                        var GStack_318 = GStack_258_2;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                    pUVar6 = UIManager.Instance;
                    this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    bVar4 = this_00 != null;
                    if (!(bVar4))
                    {
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = (LDINNJBBFJJ.mItemType);
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        pUVar8.AddNewEquip(auStack_198_1.mEquipObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198_1.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198_1 = this_02[index];
                                        var GStack_258_1 = auStack_198_1;
                                        var GStack_318 = GStack_258_1;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                }
                else
                {
                    if ((uVar1) != EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pUVar6 = UIManager.Instance;
                        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                        this_01.Init(LDINNJBBFJJ, false, 0, null);
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = (LDINNJBBFJJ.mItemType);
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddNewEquip(auStack_198.mEquipObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_258 = auStack_198;
                                        var GStack_318 = GStack_258;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                    pUVar6 = UIManager.Instance;
                    this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    bVar4 = this_00 != null;
                    if (!(bVar4))
                    {
                        if (((this_02) == (null)) || this_02.Count == 0)
                        {
                            pCVar9 = CommonMessageBox.Instance;
                            pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                        }
                        else
                        {
                            iVar5 = this_02.Count;
                            if ((0) < (iVar5))
                            {
                                index = 0;
                                do
                                {
                                    uVar1 = (LDINNJBBFJJ.mItemType);
                                    if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddNewEquip(auStack_198.mEquipObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        pUVar8.AddItemObj(auStack_198.mItemObj);
                                    }
                                    else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                                    {
                                        pUVar8 = UserInfo.Instance;
                                        var auStack_198 = this_02[index];
                                        var GStack_258 = auStack_198;
                                        var GStack_318 = GStack_258;
                                        pUVar8.AddNewChar(GStack_318.mCharObj);
                                    }
                                    index = (index) + (1);
                                    iVar5 = this_02.Count;
                                } while ((index) < (iVar5));
                            }
                        }
                        return;
                    }
                }
                pTVar7 = TableManager.Instance;
                GAFAKDPMIEG = pTVar7.GetDescription("quest_btn_0003");
                pTVar7 = TableManager.Instance;
                JOPFAMBEBEI = pTVar7.GetDescription("quest_txt_0007");
                this_00.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, null, 0, goal_desc);
                if (((this_02) == (null)) || this_02.Count == 0)
                {
                    pCVar9 = CommonMessageBox.Instance;
                    pCVar9.ShowDebug("HttpData_GetQuestAchievementReward ì??ë?µ ì?¤ë¥?", "ë³´ì?? ì??ì?´í?? ì ?ë³´ê°? ì??ë?¤");
                }
                else
                {
                    iVar5 = this_02.Count;
                    if ((0) < (iVar5))
                    {
                        index = 0;
                        do
                        {
                            uVar1 = (LDINNJBBFJJ.mItemType);
                            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                pUVar8.AddNewEquip(auStack_198.mEquipObj);
                            }
                            else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                pUVar8.AddItemObj(auStack_198.mItemObj);
                            }
                            else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                            {
                                pUVar8 = UserInfo.Instance;
                                var auStack_198 = this_02[index];
                                var GStack_258 = auStack_198;
                                var GStack_318 = GStack_258;
                                pUVar8.AddNewChar(GStack_318.mCharObj);
                            }
                            index = (index) + (1);
                            iVar5 = this_02.Count;
                        } while ((index) < (iVar5));
                    }
                }
                return;
            }, true);
            return;
        }

        public static QuestMainStr GetFirstClearedQuest()
        {
            ChapterIndex IDMNGAEOCBB;
            QuestMainStr GStack_d0;
            QuestMainStr auStack_80;

            IDMNGAEOCBB = ChapterIndex.Chapter1;
            while (true)
            {
                GStack_d0 = Manager.FindClearQuest(IDMNGAEOCBB);
                auStack_80 = GStack_d0;
                var auVar1 = Inlined.FUN_01b27ce8(auStack_80);
                if (auVar1)
                {
                    break;
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + 1;
                if ((IDMNGAEOCBB) == (ChapterIndex.MAX))
                {
                    return new();
                }
            }
            return auStack_80;
        }

        public static QuestMainStr FindClearQuest(ChapterIndex IDMNGAEOCBB)
        {
            bool bVar1;
            int iVar2;
            List<QuestMainStr> pLVar3;
            int index;
            QuestMainStr GStack_a0;

            pLVar3 = Main.Gets(IDMNGAEOCBB);
            pLVar3 = pLVar3.FindAll((QuestMainStr JPEPGIHBKDG) =>
            {
                bool bVar2;
                bool uVar5;

                uVar5 = JPEPGIHBKDG.mType.Equals(MainQuestType.Main);
                if (!uVar5)
                {
                    uVar5 = JPEPGIHBKDG.mType.Equals(MainQuestType.Sub);
                    if (!uVar5)
                    {
                        bVar2 = JPEPGIHBKDG.mType.Equals(MainQuestType.Hidden);
                        return bVar2;
                    }
                }
                bVar2 = true;
                return bVar2;
            });
            index = 0;
            while (true)
            {
                iVar2 = pLVar3.Count;
                if ((iVar2) <= (index))
                {
                    return new();
                }
                GStack_a0 = pLVar3[index];
                iVar2 = GStack_a0.mID;
                bVar1 = Manager.IsClear(iVar2);
                if (bVar1)
                {
                    break;
                }
                index = (index) + (1);
            }
            return pLVar3[index];
        }

        public static int GetCompleteCount(ChapterIndex GKMBPABFCML)
        {
            bool bVar1;
            int iVar2;
            List<QuestMainStr> this_00;
            bool uVar5;
            int iVar7;
            int index;
            QuestMainStr GStack_100;

            this_00 = Main.Gets(GKMBPABFCML);
            index = 0;
            iVar7 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    return iVar7;
                }
                GStack_100 = this_00[index];
                var auStack_b0 = GStack_100;
                uVar5 = auStack_b0.mType.Equals(MainQuestType.Hidden);
                if (!uVar5)
                {
                    GStack_100 = this_00[index];
                    iVar2 = GStack_100.mID;
                    bVar1 = Manager.IsComplete(iVar2);
                    iVar7 = (iVar7) + (bVar1 ? 1 : 0);
                }
                index = (index) + (1);
            }
        }


    }
}