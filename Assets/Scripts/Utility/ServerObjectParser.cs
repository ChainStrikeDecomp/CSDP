using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

public class ServerObjectParser
{
    public static GameDefine.RewardItemObj ParseRewardItemObj(Dictionary<string, object> GDCDAPAAKAG, bool EGOLMADLLPC)
    {
        bool bVar11;
        int uVar12;
        int iVar13;
        int uVar14;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        List<object> this_03;
        object pUVar15;
        int uVar16;
        Dictionary<string, object> this_00;
        Dictionary<string, object> pDVar17;
        int uVar18;
        List<GameDefine.RewardItemObj.Item> this_01;
        int index;
        ItemObj GVar20;
        RewardItemObj GVar21;
        EquipmentCostumeStr local_340;
        EquipmentObj GStack_318;
        EquipmentCostumeStr local_2d0;
        CharacterObj GStack_2a0;
        EquipmentObj auStack_1e0;
        GameDefine.RewardItemObj.Item auStack_198;

        GStack_2a0 = new();
        GStack_318 = new();
        local_340 = new();
        GVar20 = new();
        GVar21 = new();
        ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(GDCDAPAAKAG);
        bVar11 = GDCDAPAAKAG.ContainsKey("reward_item_obj_list");
        if (!(bVar11))
        {
            UtilityClass.DeviceTestLogger("ParseRewardItemObj key error", "reward_item_obj_list missing in input.");
            uVar16 = 0;
            this_01 = null;
            GVar21.mReward_item_obj_list = this_01;
            GVar21.mItemType = (EGAME_GOODS_TYPE)uVar16;
            return GVar21;
        }
        this_03 = GDCDAPAAKAG["reward_item_obj_list"] as List<object>;
        if ((this_03) == (null))
        {
            bVar11 = GDCDAPAAKAG.ContainsKey("item_type");
            if (bVar11)
            {
                pUVar15 = GDCDAPAAKAG["item_type"];
                uVar12 = Convert.ToInt32(pUVar15);
                this_01 = null;
            }
            else
            {
                this_01 = null;
                uVar12 = 0;
            }
        }
        else
        {
            this_01 = new();
            iVar13 = this_03.Count;
            if (iVar13 >= 1)
            {
                index = 0;
                uVar12 = 0;
                do
                {
                    bVar11 = GDCDAPAAKAG.ContainsKey("item_type");
                    if (bVar11)
                    {
                        pUVar15 = GDCDAPAAKAG["item_type"];
                        uVar12 = Convert.ToInt32(pUVar15);
                        GStack_2a0 = new();
                        local_2d0 = new();
                        auStack_1e0 = new();
                        this_00 = this_03[index] as Dictionary<string, object>;
                        uVar14 = uVar12;
                        if ((uVar14) == (4))
                        {
                            pDVar17 = this_03[index] as Dictionary<string, object>;
                            local_340 = ServerObjectParser.ParseCostumeObj(pDVar17);
                            GVar20.mId = 0;
                            GVar20.mCount = 0;
                            local_2d0 = local_340;
                        }
                        else
                        {
                            if ((uVar14) == (3))
                            {
                                auStack_1e0 = new();
                                pDVar17 = this_03[index] as Dictionary<string, object>;
                                GStack_318 = ServerObjectParser.ParseEquipmentObj(pDVar17);
                                auStack_1e0 = GStack_318;
                            }
                            else
                            {
                                if ((uVar14) != (1))
                                {
                                    bVar11 = this_00.ContainsKey("item_id");
                                    if (bVar11)
                                    {
                                        pUVar15 = this_00["item_id"];
                                        uVar14 = Convert.ToInt32(pUVar15);
                                        uVar16 = uVar14;
                                    }
                                    else
                                    {
                                        uVar16 = 0;
                                    }
                                    bVar11 = this_00.ContainsKey("count");
                                    if (bVar11)
                                    {
                                        pUVar15 = this_00["count"];
                                        uVar14 = Convert.ToInt32(pUVar15);
                                        uVar18 = uVar14;
                                    }
                                    else
                                    {
                                        uVar18 = 0;
                                    }
                                    GVar20 = new();
                                    GVar20.mId = uVar16;
                                    GVar20.mCount = uVar18;

                                    auStack_198 = new();
                                    auStack_198.mCharObj = GStack_2a0;
                                    auStack_198.mEquipObj = auStack_1e0;
                                    auStack_198.mCostumeObj = local_2d0;
                                    auStack_198.mItemObj = GVar20;
                                    this_01.Add(auStack_198);
                                    index = (index) + (1);
                                    iVar13 = this_03.Count;
                                    continue;
                                }
                                GStack_2a0 = new();
                                pDVar17 = this_03[index] as Dictionary<string, object>;
                                GStack_2a0 = ServerObjectParser.ParseCharacterObj(pDVar17, ACOPOLGGMPD);
                            }
                            GVar20.mId = 0;
                            GVar20.mCount = 0;
                        }
                        auStack_198 = new();
                        auStack_198.mCharObj = GStack_2a0;
                        auStack_198.mEquipObj = auStack_1e0;
                        auStack_198.mCostumeObj = local_2d0;
                        auStack_198.mItemObj = GVar20;
                        this_01.Add(auStack_198);
                    }
                    else
                    {
                        UtilityClass.DeviceTestLogger("ParseRewardItemObj parse error", "item_type key not present.");
                    }
                    index = (index) + (1);
                    iVar13 = this_03.Count;
                } while ((index) < (iVar13));
            }
            else
            {
                uVar12 = 0;
            }
        }
        uVar16 = uVar12;
        GVar21.mReward_item_obj_list = this_01;
        GVar21.mItemType = (EGAME_GOODS_TYPE)uVar16;
        return GVar21;
    }

    public static RealTimeBattleRankObj ParseRealTimeBattleRankObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        long iVar6;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        RealTimeBattleRankObj __return_storage_ptr__ = new();

        pUVar5 = GDCDAPAAKAG["rank"];
        iVar1 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["score"];
        iVar2 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["successive"];
        iVar3 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["successive_time"];
        iVar6 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["nickname"];
        pSVar7 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["user_id"];
        pSVar8 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["country"];
        pSVar9 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["battle_code"];
        iVar4 = Convert.ToInt32(pUVar5);
        __return_storage_ptr__.mRank = iVar1;
        __return_storage_ptr__.mScore = iVar2;
        __return_storage_ptr__.mSuccessive = iVar3;
        __return_storage_ptr__.mSuccessiveTime = iVar6;
        __return_storage_ptr__.mGameNickName = pSVar7;
        __return_storage_ptr__.mUserId = pSVar8;
        __return_storage_ptr__.mCountry = pSVar9;
        __return_storage_ptr__.mBattleCode = iVar4;
        __return_storage_ptr__.mBattleIdx = 0;
        return __return_storage_ptr__;
    }

    public static CharacterObj ParseCharacterObj(Dictionary<string, object> GDCDAPAAKAG, Dictionary<int, List<int>> ACOPOLGGMPD)
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;
        bool bVar4;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar10;
        int[] pIVar11;
        StringBuilder this_04;
        string pSVar12;
        List<int> this_00;
        List<object> pLVar14;
        TableManager this_01;
        List<int> this_02;
        object pDVar15;
        UserInfo this_03;
        List<UserCharacterSkillStr> pLVar16;
        long POLJIIDCPPP;
        long uVar17;
        int iVar18;
        int local_2a4;
        int local_2a0;
        int local_29c;
        int local_298;
        int local_294;
        int local_290;
        int local_28c;
        int local_288;
        int local_280;
        int local_27c;
        int local_270;
        int local_26c;
        int local_268;
        int local_264;
        int local_260;
        int local_25c;
        CharacterObj local_258;
        CharacterTableStr local_180;
        DateTime local_b8;
        DateTime local_b0;

        CharacterObj __return_storage_ptr__ = new();

        bVar1 = GDCDAPAAKAG.ContainsKey("uid");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["uid"];
            iVar6 = Convert.ToInt32(pUVar10);
        }
        else
        {
            iVar6 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("id");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["id"];
            local_25c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_25c = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("level");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["level"];
            local_260 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_260 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("char_type");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["char_type"];
            local_264 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_264 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("awaken");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["awaken"];
            local_268 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_268 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("exp");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["exp"];
            local_26c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_26c = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("upgrade_state");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["upgrade_state"];
            iVar7 = Convert.ToInt32(pUVar10);
            local_270 = iVar7;
        }
        else
        {
            local_270 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("battle_deck");
        if (bVar1)
        {
            pUVar10 = GDCDAPAAKAG["battle_deck"];
            iVar7 = Convert.ToInt32(pUVar10);
            bVar1 = Convert.ToBoolean(iVar7);
        }
        else
        {
            bVar1 = false;
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("guild_battle_deck");
        if (bVar2)
        {
            pUVar10 = GDCDAPAAKAG["guild_battle_deck"];
            iVar7 = Convert.ToInt32(pUVar10);
            bVar2 = Convert.ToBoolean(iVar7);
        }
        else
        {
            bVar2 = false;
        }
        pIVar11 = new int[7];
        this_04 = new();
        uVar17 = 0;
        do
        {
            iVar7 = this_04.Length;
            this_04.Remove(0, iVar7);
            var local_180_1 = (int)((uVar17) + (1));
            this_04.AppendFormat("skill_{0}_level", local_180_1.ToString());
            pSVar12 = this_04.ToString();
            bVar3 = GDCDAPAAKAG.ContainsKey(pSVar12);
            if (bVar3)
            {
                pSVar12 = this_04.ToString();
                pUVar10 = GDCDAPAAKAG[pSVar12];
                iVar7 = Convert.ToInt32(pUVar10);
                pIVar11[uVar17] = iVar7;
            }
            uVar17 = (uVar17) + (1);
        } while ((uVar17) != (7));
        bVar3 = GDCDAPAAKAG.ContainsKey("skill_leader");
        if (bVar3)
        {
            pUVar10 = GDCDAPAAKAG["skill_leader"];
            local_27c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_27c = 0;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("skill_leader_level");
        if (bVar3)
        {
            pUVar10 = GDCDAPAAKAG["skill_leader_level"];
            local_280 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_280 = 0;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("is_lock");
        if (bVar3)
        {
            pUVar10 = GDCDAPAAKAG["is_lock"];
            iVar7 = Convert.ToInt32(pUVar10);
            bVar3 = Convert.ToBoolean(iVar7);
        }
        else
        {
            bVar3 = false;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("enchant_exp");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["enchant_exp"];
            local_288 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_288 = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("enchant_level");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["enchant_level"];
            local_28c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_28c = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("cronus_die");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["cronus_die"];
            local_290 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_290 = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("cronus_hard_die");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["cronus_hard_die"];
            local_294 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_294 = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("guild_battle_die");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["guild_battle_die"];
            local_298 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_298 = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("lobby_char_num");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["lobby_char_num"];
            local_29c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_29c = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("stat_type");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["stat_type"];
            iVar7 = Convert.ToInt32(pUVar10);
            local_2a0 = iVar7;
        }
        else
        {
            local_2a0 = 0;
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("expedition_state");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["expedition_state"];
            local_2a4 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_2a4 = 0;
        }
        this_00 = new();
        bVar4 = GDCDAPAAKAG.ContainsKey("character_collection_range");
        if (bVar4)
        {
            pLVar14 = GDCDAPAAKAG["character_collection_range"] as List<object>;
            iVar18 = 0;
            while (true)
            {
                iVar7 = pLVar14.Count;
                if ((iVar7) <= (iVar18))
                {
                    break;
                }
                pDVar15 = pLVar14[iVar18];
                iVar7 = Convert.ToInt32(pDVar15);
                this_00.Add(iVar7);
                iVar18 = (iVar18) + (1);
            }
        }
        if (((ACOPOLGGMPD) != (null)))
        {
            iVar7 = ACOPOLGGMPD.Count;
            if (0 < iVar7)
            {
                this_01 = TableManager.Instance;
                local_180 = this_01.GetCharacterTable(local_25c);
                bVar4 = ACOPOLGGMPD.ContainsKey(local_180.mCharacterGroupUID);
                if (bVar4)
                {
                    this_00 = ACOPOLGGMPD[local_180.mCharacterGroupUID];
                }
            }
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("ultimate_transcendence_level");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["ultimate_transcendence_level"];
            iVar7 = Convert.ToInt32(pUVar10);
        }
        else
        {
            iVar7 = 0;
        }
        this_02 = new();
        bVar4 = GDCDAPAAKAG.ContainsKey("chain_skill_level_list");
        if (bVar4)
        {
            pLVar14 = GDCDAPAAKAG["chain_skill_level_list"] as List<object>;
            if ((pLVar14) != (null))
            {
                iVar8 = pLVar14.Count;
                if (0 < iVar8)
                {
                    iVar18 = 0;
                    do
                    {
                        pDVar15 = pLVar14[iVar18];
                        pSVar12 = pDVar15.ToString();
                        bVar4 = string.IsNullOrEmpty(pSVar12);
                        if (bVar4)
                        {
                            iVar8 = 0;
                        }
                        else
                        {
                            pDVar15 = pLVar14[iVar18];
                            iVar8 = Convert.ToInt32(pDVar15);
                        }
                        this_02.Add(iVar8);
                        iVar18 = (iVar18) + (1);
                        iVar8 = pLVar14.Count;
                    } while ((iVar18) < (iVar8));
                }
            }
        }
        this_03 = UserInfo.Instance;
        local_258 = new();
        local_258.mGrade = 0;
        local_258.mExpeditionState = (eEXPEDITION_STATE)local_2a4;
        local_258.mColor_1_type = 0;
        local_258.mColor_2_type = 0;
        local_258.mSkillInfoList = null;
        local_258.mIsFriendChar = false;
        local_258.mAbleToWeekDungeon = false;
        local_258.mEquipmentCostume = new();
        local_258.mUID = iVar6;
        local_258.mID = local_25c;
        local_258.mLevel = local_260;
        local_258.mExp = local_26c;
        local_258.mAwaken = local_268;
        local_258.mUpgrade_state = (ECHARACTER_UPGRADE_TYPE)local_270;
        local_258.mChar_type = (EPvPCharacterType)local_264;
        local_258.mBattle_deck = bVar1;
        local_258.mGuild_battle_deck = bVar2;
        local_258.mSkillLevels = pIVar11;
        local_258.mSkill_leader = local_27c;
        local_258.mSkill_leader_level = local_280;
        local_258.mIs_lock = bVar3;
        local_258.mEnchant_exp = local_288;
        local_258.mEnchant_level = local_28c;
        local_258.mCronusDie = local_290;
        local_258.mCronusHardDie = local_294;
        local_258.mGuildBattleDie = local_298;
        local_258.mLobbyCharNum = local_29c;
        local_258.mCharacterStatType = (ECHARACTER_STAT_TYPE)local_2a0;
        local_258.mDirectionList = this_00;
        local_258.mUltimate_transcendence_level = iVar7;
        local_258.mChain_skill_level_list = this_02;
        pLVar16 = this_03.GetSkillInfos(local_258);
        bVar4 = GDCDAPAAKAG.ContainsKey("daydungeon_used_time");
        if (bVar4)
        {
            pUVar10 = GDCDAPAAKAG["daydungeon_used_time"];
            POLJIIDCPPP = Convert.ToInt64(pUVar10);
            bVar4 = true;
            local_b0 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
            local_b8 = ServerTimeInfo.GetServerCurrentTime(true);
            var local_bc = local_b8.Year;
            var uVar9 = local_b0.Year;
            bool uVar17_1 = local_bc == uVar9;
            if (!uVar17_1)
            {
                goto LAB_017ebc24;
            }
            local_bc = local_b8.Month;
            uVar9 = local_b0.Month;
            uVar17_1 = local_bc == uVar9;
            if (uVar17_1)
            {
                var local_c8 = local_b8.Date;
                var uVar13 = local_b0.Date;
                bVar4 = !local_c8.Equals(uVar13);
                goto LAB_017ebc24;
            }
        }
        bVar4 = true;
    LAB_017ebc24:
        __return_storage_ptr__.mEnchant_exp = local_288;
        __return_storage_ptr__.mID = local_25c;
        __return_storage_ptr__.mGrade = 0;
        __return_storage_ptr__.mChar_type = (EPvPCharacterType)local_264;
        __return_storage_ptr__.mEnchant_level = local_28c;
        __return_storage_ptr__.mLevel = local_260;
        __return_storage_ptr__.mCronusDie = local_290;
        __return_storage_ptr__.mExp = local_26c;
        __return_storage_ptr__.mSkill_leader = local_27c;
        __return_storage_ptr__.mCronusHardDie = local_294;
        __return_storage_ptr__.mAwaken = local_268;
        __return_storage_ptr__.mGuildBattleDie = local_298;
        __return_storage_ptr__.mBattle_deck = bVar1;
        __return_storage_ptr__.mSkill_leader_level = local_280;
        __return_storage_ptr__.mLobbyCharNum = local_29c;
        __return_storage_ptr__.mEquipmentCostume = new();
        __return_storage_ptr__.mUpgrade_state = (ECHARACTER_UPGRADE_TYPE)local_270;
        __return_storage_ptr__.mGuild_battle_deck = bVar2;
        __return_storage_ptr__.mIs_lock = bVar3;
        __return_storage_ptr__.mCharacterStatType = (ECHARACTER_STAT_TYPE)local_2a0;
        __return_storage_ptr__.mExpeditionState = (eEXPEDITION_STATE)local_2a4;
        __return_storage_ptr__.mUID = iVar6;
        __return_storage_ptr__.mSkillLevels = pIVar11;
        __return_storage_ptr__.mColor_1_type = 0;
        __return_storage_ptr__.mColor_2_type = 0;
        __return_storage_ptr__.mSkillInfoList = pLVar16;
        __return_storage_ptr__.mIsFriendChar = false;
        __return_storage_ptr__.mDirectionList = this_00;
        __return_storage_ptr__.mAbleToWeekDungeon = bVar4;
        __return_storage_ptr__.mUltimate_transcendence_level = iVar7;
        __return_storage_ptr__.mChain_skill_level_list = this_02;
        return __return_storage_ptr__;
    }

    public static GameDefine.NexusObj ParseNexusObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int uVar1;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        object pUVar12;
        int[] pIVar13;
        StringBuilder this_02;
        string pSVar14;
        Dictionary<int, NexusBuffObj> this_00;
        Dictionary<string, object> this_01;
        int uVar16;
        Dictionary<string, object> GDCDAPAAKAG_00;
        KeyValuePair<string, object> auVar17;
        KeyValuePair<string, object> KVar17;
        GameDefine.NexusBuffObj value;
        int local_9c;
        KeyValuePair<string, object> local_98;
        Dictionary<string, object>.Enumerator local_88;

        NexusObj __return_storage_ptr__ = new();

        pUVar12 = GDCDAPAAKAG["uid"];
        iVar3 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["id"];
        iVar4 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["attack_level"];
        iVar5 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["defense_level"];
        iVar6 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["hp_level"];
        iVar7 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["critical_rate_level"];
        iVar8 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["critical_damage_rate_level"];
        iVar9 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["spell_resistance_rate_level"];
        iVar10 = Convert.ToInt32(pUVar12);
        pIVar13 = new int[7];
        this_02 = new();
        uVar16 = 0;
        while (true)
        {
            iVar11 = this_02.Length;
            this_02.Remove(0, iVar11);
            uVar1 = (uVar16) + (1);
            local_9c = uVar1;
            this_02.AppendFormat("skill_{0}_level", local_9c.ToString());
            pSVar14 = this_02.ToString();
            pUVar12 = GDCDAPAAKAG[pSVar14];
            iVar11 = Convert.ToInt32(pUVar12);
            if ((pIVar13) == (null))
            {
                break;
            }
            pIVar13[uVar16] = iVar11;
            uVar16 = uVar1;
            if ((uVar1) == (7))
            {
                this_00 = new();
                this_01 = GDCDAPAAKAG["buff_list"] as Dictionary<string, object>;
                if ((this_01) != (null))
                {
                    local_88 = this_01.GetEnumerator();
                    var uVar16_1 = local_88.MoveNext();
                    while (uVar16_1)
                    {
                        auVar17 = local_88.Current;
                        local_98 = auVar17;
                        pSVar14 = local_98.Key;
                        iVar11 = Convert.ToInt32(pSVar14);
                        KVar17 = local_88.Current;
                        local_98 = KVar17;
                        GDCDAPAAKAG_00 = local_98.Value as Dictionary<string, object>;
                        value = ServerObjectParser.ParseNexusBuffObj(GDCDAPAAKAG_00);
                        this_00.Add(iVar11, value);
                        uVar16_1 = local_88.MoveNext();
                    }
                }
                __return_storage_ptr__.mSkillLevels = pIVar13;
                __return_storage_ptr__.mBuff_list = this_00;
                __return_storage_ptr__.mUid = iVar3;
                __return_storage_ptr__.mId = iVar4;
                __return_storage_ptr__.mAttack_level = iVar5;
                __return_storage_ptr__.mDefense_level = iVar6;
                __return_storage_ptr__.mHp_level = iVar7;
                __return_storage_ptr__.mCritical_rate_level = iVar8;
                __return_storage_ptr__.mCritical_damage_rate_level = iVar9;
                __return_storage_ptr__.mSpell_resistance_rate_level = iVar10;
                return __return_storage_ptr__;
            }
        }
        return new();
    }

    public static EquipmentCostumeStr ParseCostumeObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int value;
        object pUVar8;
        long iVar9;
        EquipmentCostumeStr __return_storage_ptr__ = new();

        if ((GDCDAPAAKAG) == (null))
        {
            iVar9 = 0;
            __return_storage_ptr__ = new();
        }
        else
        {
            pUVar8 = GDCDAPAAKAG["uid"];
            iVar2 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["id"];
            iVar3 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["stat_type"];
            iVar4 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["use_char_uid"];
            iVar5 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["change_cnt"];
            iVar6 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["is_visible"];
            iVar7 = Convert.ToInt32(pUVar8);
            pUVar8 = GDCDAPAAKAG["is_lock"];
            value = Convert.ToInt32(pUVar8);
            bVar1 = Convert.ToBoolean(value);
            pUVar8 = GDCDAPAAKAG["insert_time"];
            iVar9 = Convert.ToInt64(pUVar8);
            __return_storage_ptr__.mUID = iVar2;
            __return_storage_ptr__.mTableID = iVar3;
            __return_storage_ptr__.mMainOptionType = (EEQUIPMENT_STAT_TYPE)iVar4;
            __return_storage_ptr__.mOwnerCharUID = iVar5;
            __return_storage_ptr__.mChangeCount = iVar6;
            __return_storage_ptr__.mVisibleType = (ECOSTUME_VISIBLE_TYPE)iVar7;
            __return_storage_ptr__.mLock = bVar1;
        }
        __return_storage_ptr__.mInsertTime = iVar9;
        return __return_storage_ptr__;
    }

    public static EquipmentObj ParseEquipmentObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int uVar5;
        object pUVar6;
        List<object> pLVar7;
        EEQUIPMENT_STAT_TYPE[] pGVar8;
        int[] pIVar9;
        object pDVar10;
        int uVar12;
        int local_a4;
        int local_a0;
        int local_9c;
        int local_98;
        int local_94;
        int local_90;
        int local_8c;
        int local_88;
        int local_84;
        int local_80;

        EquipmentObj __return_storage_ptr__ = new();

        if ((GDCDAPAAKAG) == (null))
        {
            UtilityClass.DeviceTestLogger("ParseEquipmentObj", "receiveData null");
            return new();
        }
        else
        {
            bVar2 = GDCDAPAAKAG.ContainsKey("id");
            iVar3 = 0;
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["id"];
                iVar3 = Convert.ToInt32(pUVar6);
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("uid");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["uid"];
                local_80 = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_80 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("type");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["type"];
                iVar4 = Convert.ToInt32(pUVar6);
                local_84 = iVar4;
            }
            else
            {
                local_84 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("grade");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["grade"];
                local_88 = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_88 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("level");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["level"];
                local_8c = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_8c = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("use_char_uid");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["use_char_uid"];
                local_90 = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_90 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("locked");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["locked"];
                local_94 = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_94 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("main_opt_type");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["main_opt_type"];
                iVar4 = Convert.ToInt32(pUVar6);
                local_98 = iVar4;
            }
            else
            {
                local_98 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("main_opt_value");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["main_opt_value"];
                local_9c = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_9c = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("prefix_opt_type");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["prefix_opt_type"];
                iVar4 = Convert.ToInt32(pUVar6);
                local_a0 = iVar4;
            }
            else
            {
                local_a0 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("prefix_opt_value");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["prefix_opt_value"];
                local_a4 = Convert.ToInt32(pUVar6);
            }
            else
            {
                local_a4 = 0;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("sub_opt_type_list");
            if (bVar2)
            {
                pLVar7 = GDCDAPAAKAG["sub_opt_type_list"] as List<object>;
                iVar4 = pLVar7.Count;
                pGVar8 = new EEQUIPMENT_STAT_TYPE[iVar4];
                for (uVar5 = 0; uVar5 < iVar4; uVar5 = uVar5 + 1)
                {
                    pDVar10 = pLVar7[uVar5];
                    var iVar4_00 = Convert.ToInt32(pDVar10);
                    pGVar8[uVar5] = (EEQUIPMENT_STAT_TYPE)iVar4_00;
                }
            }
            else
            {
                pGVar8 = null;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("sub_opt_value_list");
            if (bVar2)
            {
                pLVar7 = GDCDAPAAKAG["sub_opt_value_list"] as List<object>;
                iVar4 = pLVar7.Count;
                pIVar9 = new int[iVar4];
                for (uVar5 = 0; uVar5 < iVar4; uVar5 = uVar5 + 1)
                {
                    pDVar10 = pLVar7[uVar5];
                    var iVar4_00 = Convert.ToInt32(pDVar10);
                    pIVar9[uVar5] = iVar4_00;
                }
            }
            else
            {
                pIVar9 = null;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("enchant_correction");
            if (bVar2)
            {
                pUVar6 = GDCDAPAAKAG["enchant_correction"];
                uVar5 = Convert.ToInt32(pUVar6);
                uVar12 = uVar5;
            }
            else
            {
                uVar12 = 0;
            }
            __return_storage_ptr__.mGrade = local_88;
            __return_storage_ptr__.mID = iVar3;
            __return_storage_ptr__.mMain_opt_value = local_9c;
            __return_storage_ptr__.mEnchantLevel = local_8c;
            __return_storage_ptr__.mUID = local_80;
            __return_storage_ptr__.mUse_char_uid = local_90;
            __return_storage_ptr__.mSlot = (EEQUIPMENT_SLOT)local_84;
            __return_storage_ptr__.mIsLock = local_94;
            __return_storage_ptr__.mPrefix_opt_type = (EEQUIPMENT_STAT_TYPE)local_a0;
            __return_storage_ptr__.mMain_opt_type = (EEQUIPMENT_STAT_TYPE)local_98;
            __return_storage_ptr__.mSub_opt_type_list = pGVar8;
            __return_storage_ptr__.mSub_opt_value_list = pIVar9;
            __return_storage_ptr__.mPrefix_opt_value = local_a4;
            __return_storage_ptr__.mEnchant_correction = uVar12;
        }
        return __return_storage_ptr__;
    }

    public static BattleDeckObj ParseBattleDeckObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        BattleDeckObj __return_storage_ptr__ = new();

        pUVar6 = GDCDAPAAKAG["uid"];
        iVar2 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["x_location"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["y_location"];
        iVar4 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["is_leader"];
        iVar5 = Convert.ToInt32(pUVar6);
        bVar1 = Convert.ToBoolean(iVar5);
        pUVar6 = GDCDAPAAKAG["type"];
        iVar5 = Convert.ToInt32(pUVar6);
        __return_storage_ptr__.mCharUID = iVar2;
        __return_storage_ptr__.mLocation.x = iVar3;
        __return_storage_ptr__.mLocation.y = iVar4;
        __return_storage_ptr__.mIsLeader = bVar1;
        __return_storage_ptr__.mType = (EPvPCharacterType)iVar5;
        return __return_storage_ptr__;
    }

    public static TotalBattleStatsObj ParseTotalBattleStatsObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        object pUVar11;
        TotalBattleStatsObj __return_storage_ptr__ = new();

        pUVar11 = GDCDAPAAKAG["type"];
        iVar1 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["start_score"];
        iVar2 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["win_count"];
        iVar3 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["gain_score"];
        iVar4 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["lose_count"];
        iVar5 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["nexus_win_count"];
        iVar6 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["nexus_lose_count"];
        iVar7 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["enemy_kill_count"];
        iVar8 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["army_kill_count"];
        iVar9 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["gain_honor_point"];
        iVar10 = Convert.ToInt32(pUVar11);
        __return_storage_ptr__.mGain_score = iVar4;
        __return_storage_ptr__.mLose_count = iVar5;
        __return_storage_ptr__.mNexus_win_count = iVar6;
        __return_storage_ptr__.mNexus_lose_count = iVar7;
        __return_storage_ptr__.mEnemy_kill_count = iVar8;
        __return_storage_ptr__.mArmy_kill_count = iVar9;
        __return_storage_ptr__.mType = iVar1;
        __return_storage_ptr__.mGain_honor_point = iVar10;
        __return_storage_ptr__.mStart_score = iVar2;
        __return_storage_ptr__.mWin_count = iVar3;
        return __return_storage_ptr__;
    }

    public static RealTimeBattleDailyMissionObj ParseRealTimeBattleDailyMissionObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        long iVar4;
        GameDefine.RealTimeBattleDailyMissionObj __return_storage_ptr__ = new();

        pUVar3 = GDCDAPAAKAG["battle_win_count"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["reset_time"];
        iVar4 = Convert.ToInt64(pUVar3);
        pUVar3 = GDCDAPAAKAG["reward_id"];
        iVar2 = Convert.ToInt32(pUVar3);
        __return_storage_ptr__.mBattle_win_count = iVar1;
        __return_storage_ptr__.mReset_time = iVar4;
        __return_storage_ptr__.mReward_id = iVar2;
        return __return_storage_ptr__;
    }

    public static UserBattleRankObj ParseUserBattleRankObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        object pUVar4;
        long iVar5;
        long iVar6;
        GameDefine.UserBattleRankObj __return_storage_ptr__ = new();

        pUVar4 = GDCDAPAAKAG["rank"];
        iVar1 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["score"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["successive"];
        iVar3 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["successive_time"];
        iVar5 = Convert.ToInt64(pUVar4);
        pUVar4 = GDCDAPAAKAG["battle_list_reset_time"];
        iVar6 = Convert.ToInt64(pUVar4);
        __return_storage_ptr__.mRank = iVar1;
        __return_storage_ptr__.mScore = iVar2;
        __return_storage_ptr__.mSuccessive = iVar3;
        __return_storage_ptr__.mSuccessiveTime = iVar5;
        __return_storage_ptr__.mBattle_list_reset_time = iVar6;
        __return_storage_ptr__.mGuild_name = null;
        return __return_storage_ptr__;
    }

    public static GameDefine.UserGoodsObj ParseUserGoodsObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        UserGoodsObj this_00;
        object pUVar3;

        this_00 = new();
        bVar1 = GDCDAPAAKAG.ContainsKey("gold");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["gold"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mGold = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("gold_free");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["gold_free"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mGoldFree = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("elyon");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["elyon"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mElyon = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("elyon_free");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["elyon_free"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mElyonFree = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("pvp_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["pvp_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mPvpTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("pve_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["pve_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mPveTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("normal_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["normal_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mNormalSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("high_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["high_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mHighSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("legend_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["legend_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mLegendSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("challenge_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["challenge_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mChallenge = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("honor_point");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["honor_point"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mHonorPoint = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("pvp_calculation_time");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["pvp_calculation_time"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mPvpCalculationTime = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("pve_calculation_time");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["pve_calculation_time"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mPveCalculationTime = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("friendship_point");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["friendship_point"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mFriendshipPoint = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("rook_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["rook_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mRookSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("bishop_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["bishop_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mBishopSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("king_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["king_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mKingSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("knight_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["knight_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mKnightSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("queen_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["queen_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mQueenSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("ancient_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["ancient_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mAncientSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("fourstar_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["fourstar_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mFourstarSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("friend_pvp_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["friend_pvp_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mFriendlyMatchTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("rune_point");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["rune_point"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mAncientRunePoint = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("mystery_key");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["mystery_key"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEquipChallenge = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("seal_of_moonlight");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["seal_of_moonlight"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSealOfMoonlightTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("seal_of_flame");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["seal_of_flame"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSealOfFlameTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("seal_of_aqua");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["seal_of_aqua"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSealOfAquaTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("seal_of_plant");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["seal_of_plant"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSealOfPlantTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("seal_of_sun");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["seal_of_sun"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSealOfSunTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("guild_coin");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["guild_coin"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mGuildWarCoin = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("moria_piece");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["moria_piece"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mMoriaPiece = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("fivestar_select_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["fivestar_select_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mFiveStarSelectSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("piece_of_star");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["piece_of_star"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mPieceOfStar = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("soul_stone");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["soul_stone"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mSoulStone = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("fourstar_select_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["fourstar_select_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mFourStarSelectSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("legendary_select_summon_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["legendary_select_summon_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mLegendarySelectSummonTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("energy_of_dimension");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["energy_of_dimension"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEnergyOfDimension = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("energy_of_dimension_free");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["energy_of_dimension_free"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEnergyOfDimensionFree = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("legend_moria_piece");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["legend_moria_piece"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mLegendMoriaPiece = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("kirke_piece");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["kirke_piece"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mKirkePiece = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("event_goods");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["event_goods"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEventCash = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("basic_arena_reward_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["basic_arena_reward_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mBasicArenaRewardTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("event_arena_reward_ticket");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["event_arena_reward_ticket"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEventArenaRewardTicket = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("basic_pvp_ticket_time");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["basic_pvp_ticket_time"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mBasicPvpTicketTime = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("event_pvp_ticket_time");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["event_pvp_ticket_time"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEventPvpTicketTime = iVar2;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("dimension_energy_attack");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["dimension_energy_attack"];
            iVar2 = Convert.ToInt32(pUVar3);
            this_00.mEnergyOfDimensionAttack = iVar2;
        }
        return this_00;
    }

    public static BattleRankObj ParseBattleRankObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        string pSVar6;
        string pSVar7;
        BattleRankObj __return_storage_ptr__ = new();

        pUVar5 = GDCDAPAAKAG["user_id"];
        iVar1 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["nickname"];
        pSVar6 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["rank"];
        iVar2 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["score"];
        iVar3 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["level"];
        iVar4 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["guild_name"];
        pSVar7 = Convert.ToString(pUVar5);
        __return_storage_ptr__.mUser_id = iVar1;
        __return_storage_ptr__.mGameNickname = pSVar6;
        __return_storage_ptr__.mRank = iVar2;
        __return_storage_ptr__.mScore = iVar3;
        __return_storage_ptr__.mLevel = iVar4;
        __return_storage_ptr__.mGuild_name = pSVar7;
        return __return_storage_ptr__;
    }

    public static BattleDefenseLogObj ParseBattleDefenseLogObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        string pSVar10;
        List<int> this_05;
        List<object> pLVar11;
        List<int> this_00;
        List<int> this_01;
        List<int> this_02;
        List<int> this_03;
        List<int> this_04;
        object pDVar12;
        int iVar13;
        BattleDefenseLogObj __return_storage_ptr__ = new();

        pUVar9 = GDCDAPAAKAG["idx"];
        iVar2 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["offense_id"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["offense_nickname"];
        pSVar10 = Convert.ToString(pUVar9);
        this_05 = new();
        pLVar11 = GDCDAPAAKAG["offense_char_list"] as List<object>;
        iVar13 = 0;
        while (true)
        {
            iVar4 = pLVar11.Count;
            if ((iVar4) <= (iVar13))
            {
                break;
            }
            pDVar12 = pLVar11[iVar13];
            iVar4 = Convert.ToInt32(pDVar12);
            this_05.Add(iVar4);
            iVar13 = (iVar13) + (1);
        }
        this_00 = new();
        pLVar11 = GDCDAPAAKAG["offense_char_level"] as List<object>;
        iVar13 = 0;
        while (true)
        {
            iVar4 = pLVar11.Count;
            if ((iVar4) <= (iVar13))
            {
                break;
            }
            pDVar12 = pLVar11[iVar13];
            iVar4 = Convert.ToInt32(pDVar12);
            this_00.Add(iVar4);
            iVar13 = (iVar13) + (1);
        }
        this_01 = new();
        pLVar11 = GDCDAPAAKAG["offense_costume_list"] as List<object>;
        iVar13 = 0;
        while (true)
        {
            iVar4 = this_05.Count;
            if ((iVar4) <= (iVar13))
            {
                break;
            }
            iVar4 = pLVar11.Count;
            if ((iVar13) < (iVar4))
            {
                pDVar12 = pLVar11[iVar13];
                iVar4 = Convert.ToInt32(pDVar12);
                this_01.Add(iVar4);
            }
            else
            {
                this_01.Add(0);
            }
            iVar13 = (iVar13) + (1);
        }
        pUVar9 = GDCDAPAAKAG["offense_score"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["defense_id"];
        iVar5 = Convert.ToInt32(pUVar9);
        this_02 = new();
        pLVar11 = GDCDAPAAKAG["defense_char_list"] as List<object>;
        iVar13 = 0;
        while (true)
        {
            iVar6 = pLVar11.Count;
            if ((iVar6) <= (iVar13))
            {
                break;
            }
            pDVar12 = pLVar11[iVar13];
            iVar6 = Convert.ToInt32(pDVar12);
            this_02.Add(iVar6);
            iVar13 = (iVar13) + (1);
        }
        this_03 = new();
        pLVar11 = GDCDAPAAKAG["defense_char_level"] as List<object>;
        iVar13 = 0;
        while (true)
        {
            iVar6 = pLVar11.Count;
            if ((iVar6) <= (iVar13))
            {
                break;
            }
            pDVar12 = pLVar11[iVar13];
            iVar6 = Convert.ToInt32(pDVar12);
            this_03.Add(iVar6);
            iVar13 = (iVar13) + (1);
        }
        this_04 = new();
        pLVar11 = GDCDAPAAKAG["defense_costume_list"] as List<object>;
        iVar13 = 0;
        do
        {
            iVar6 = this_02.Count;
            if ((iVar6) <= (iVar13))
            {
                pUVar9 = GDCDAPAAKAG["defense_score"];
                iVar6 = Convert.ToInt32(pUVar9);
                if ((GDCDAPAAKAG) != (null))
                {
                    pUVar9 = GDCDAPAAKAG["winner_id"];
                    iVar7 = Convert.ToInt32(pUVar9);
                    if ((GDCDAPAAKAG) != (null))
                    {
                        pUVar9 = GDCDAPAAKAG["defense_honor_point"];
                        iVar8 = Convert.ToInt32(pUVar9);
                        __return_storage_ptr__.mDefense_char_list = this_02;
                        __return_storage_ptr__.mDefense_char_level = this_03;
                        __return_storage_ptr__.mIdx = iVar2;
                        __return_storage_ptr__.mDefense_costume_list = this_04;
                        __return_storage_ptr__.mDefense_score = iVar6;
                        __return_storage_ptr__.mWinner_id = iVar7;
                        __return_storage_ptr__.mOffense_id = iVar3;
                        __return_storage_ptr__.mDefense_honor_point = iVar8;
                        __return_storage_ptr__.mOffense_nickname = pSVar10;
                        __return_storage_ptr__.mOffense_char_list = this_05;
                        __return_storage_ptr__.mOffense_char_level = this_00;
                        __return_storage_ptr__.mOffense_costume_list = this_01;
                        __return_storage_ptr__.mOffense_score = iVar4;
                        __return_storage_ptr__.mDefense_id = iVar5;
                        return __return_storage_ptr__;
                    }
                }
            }
            iVar6 = pLVar11.Count;
            if ((iVar13) < (iVar6))
            {
                pDVar12 = pLVar11[iVar13];
                iVar6 = Convert.ToInt32(pDVar12);
                this_04.Add(iVar6);
            }
            else
            {
                this_04.Add(0);
            }
            iVar13 = (iVar13) + (1);
        } while (true);
    }

    public static CharEquipmentObj ParseCharEquipmentObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        int local_64;
        GameDefine.CharEquipmentObj __return_storage_ptr__ = new();

        if ((GDCDAPAAKAG) == (null))
        {
            iVar9 = 0;
            iVar8 = 0;
            iVar7 = 0;
            iVar6 = 0;
            iVar5 = 0;
            iVar4 = 0;
            iVar3 = 0;
            iVar2 = 0;
            local_64 = 0;
        }
        else
        {
            bVar1 = GDCDAPAAKAG.ContainsKey("uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["uid"];
                local_64 = Convert.ToInt32(pUVar10);
            }
            else
            {
                local_64 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_1_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_1_uid"];
                iVar2 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar2 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_2_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_2_uid"];
                iVar3 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar3 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_3_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_3_uid"];
                iVar4 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar4 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_4_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_4_uid"];
                iVar5 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar5 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_5_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_5_uid"];
                iVar6 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar6 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_6_uid");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_6_uid"];
                iVar7 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar7 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_awaken_1");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_awaken_1"];
                iVar8 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar8 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("equipment_awaken_2");
            if (bVar1)
            {
                pUVar10 = GDCDAPAAKAG["equipment_awaken_2"];
                iVar9 = Convert.ToInt32(pUVar10);
            }
            else
            {
                iVar9 = 0;
            }
        }
        __return_storage_ptr__.mUid = local_64;
        __return_storage_ptr__.mEquipment1Uid = iVar2;
        __return_storage_ptr__.mEquipment2Uid = iVar3;
        __return_storage_ptr__.mEquipment3Uid = iVar4;
        __return_storage_ptr__.mEquipment4Uid = iVar5;
        __return_storage_ptr__.mEquipment5Uid = iVar6;
        __return_storage_ptr__.mEquipment6Uid = iVar7;
        __return_storage_ptr__.mEquipmentAwaken_1 = iVar8;
        __return_storage_ptr__.mEquipmentAwaken_2 = iVar9;
        return __return_storage_ptr__;
    }

    public static DungeonStageObj ParseDungeonStageObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        string pSVar10;
        DungeonStageObj __return_storage_ptr__ = new();

        pUVar9 = GDCDAPAAKAG["dungeon_unique_key"];
        pSVar10 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["chapter_id"];
        iVar1 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["stage_id"];
        iVar2 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["stage_grade"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["best_turn_count"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["clear_rank"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["best_clear_time"];
        iVar6 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["start_time"];
        iVar7 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["end_time"];
        iVar8 = Convert.ToInt32(pUVar9);
        __return_storage_ptr__.mChapterID = iVar1;
        __return_storage_ptr__.mStageId = iVar2;
        __return_storage_ptr__.mStageGrade = (ComplexType)iVar3;
        __return_storage_ptr__.mBestTurnCount = iVar4;
        __return_storage_ptr__.mDungeonUniqueID = pSVar10;
        __return_storage_ptr__.mRank = (BattleRank)iVar5;
        __return_storage_ptr__.mBestTime = iVar6;
        __return_storage_ptr__.mBeginTime = iVar7;
        __return_storage_ptr__.mEndTime = iVar8;
        return __return_storage_ptr__;
    }

    public static UserInfoObj ParseUserInfoObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        object pUVar14;
        string pSVar15;
        string pSVar16;
        string pSVar17;
        long iVar18;
        string pSVar19;
        string pSVar20;
        string pSVar21;
        long iVar22;
        long iVar23;
        string pSVar24;
        long iVar25;
        string pSVar26;
        int local_e0;
        int local_dc;
        UserInfoObj __return_storage_ptr__ = new();

        pUVar14 = GDCDAPAAKAG["user_id"];
        iVar2 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["real_time_battle_user_id"];
        pSVar15 = Convert.ToString(pUVar14);
        pUVar14 = GDCDAPAAKAG["channel"];
        pSVar16 = Convert.ToString(pUVar14);
        pUVar14 = GDCDAPAAKAG["exp"];
        iVar3 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["level"];
        iVar4 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["last_app_version"];
        pSVar17 = Convert.ToString(pUVar14);
        pUVar14 = GDCDAPAAKAG["last_login_time"];
        iVar18 = Convert.ToInt64(pUVar14);
        pUVar14 = GDCDAPAAKAG["game_language"];
        pSVar19 = Convert.ToString(pUVar14);
        pUVar14 = GDCDAPAAKAG["network_type"];
        iVar5 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["game_index"];
        iVar6 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["hub_picture"];
        pSVar20 = Convert.ToString(pUVar14);
        pUVar14 = GDCDAPAAKAG["char_slot_cnt"];
        iVar7 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["equipment_slot_cnt"];
        iVar8 = Convert.ToInt32(pUVar14);
        pUVar14 = GDCDAPAAKAG["relic_slot_cnt"];
        iVar9 = Convert.ToInt32(pUVar14);
        bVar1 = GDCDAPAAKAG.ContainsKey("costume_slot_cnt");
        if (bVar1)
        {
            pUVar14 = GDCDAPAAKAG["costume_slot_cnt"];
            local_dc = Convert.ToInt32(pUVar14);
        }
        else
        {
            local_dc = 0;
        }
        if ((GDCDAPAAKAG) != (null))
        {
            pUVar14 = GDCDAPAAKAG["user_state"];
            iVar10 = Convert.ToInt32(pUVar14);
            pUVar14 = GDCDAPAAKAG["representative"];
            iVar11 = Convert.ToInt32(pUVar14);
            pUVar14 = GDCDAPAAKAG["representative_id"];
            iVar12 = Convert.ToInt32(pUVar14);
            bVar1 = GDCDAPAAKAG.ContainsKey("representative_costume_id");
            if (bVar1)
            {
                pUVar14 = GDCDAPAAKAG["representative_costume_id"];
                local_e0 = Convert.ToInt32(pUVar14);
            }
            else
            {
                local_e0 = 0;
            }
            pUVar14 = GDCDAPAAKAG["nickname"];
            pSVar21 = Convert.ToString(pUVar14);
            pUVar14 = GDCDAPAAKAG["player_id"];
            iVar22 = Convert.ToInt64(pUVar14);
            pUVar14 = GDCDAPAAKAG["channel_did"];
            iVar23 = Convert.ToInt64(pUVar14);
            pUVar14 = GDCDAPAAKAG["channel_id"];
            pSVar24 = Convert.ToString(pUVar14);
            pUVar14 = GDCDAPAAKAG["push_state"];
            iVar13 = Convert.ToInt32(pUVar14);
            pUVar14 = GDCDAPAAKAG["insert_time"];
            iVar25 = Convert.ToInt64(pUVar14);
            pUVar14 = GDCDAPAAKAG["country"];
            pSVar26 = Convert.ToString(pUVar14);
            __return_storage_ptr__.mUserGlobalId = pSVar15;
            __return_storage_ptr__.mHubPicture = pSVar20;
            __return_storage_ptr__.mUserId = iVar2;
            __return_storage_ptr__.mChannel = pSVar16;
            __return_storage_ptr__.mCharSlotNum = iVar7;
            __return_storage_ptr__.mChannel_id = pSVar24;
            __return_storage_ptr__.mChannel_did = iVar23;
            __return_storage_ptr__.mExp = iVar3;
            __return_storage_ptr__.mEquipmentSlotNum = iVar8;
            __return_storage_ptr__.mChannel_vid = iVar22;
            __return_storage_ptr__.mGameNickName = pSVar21;
            __return_storage_ptr__.mLevel = iVar4;
            __return_storage_ptr__.mRelicSlotNum = iVar9;
            __return_storage_ptr__.mLastAppVersion = pSVar17;
            __return_storage_ptr__.mCostumeSlotNum = local_dc;
            __return_storage_ptr__.mLastLoginTime = iVar18;
            __return_storage_ptr__.mUserState = iVar10;
            __return_storage_ptr__.mDeviceModel = null;
            __return_storage_ptr__.mOsVersion = null;
            __return_storage_ptr__.mLanguage = pSVar19;
            __return_storage_ptr__.mRepresentative = iVar11;
            __return_storage_ptr__.mNetworkType = iVar5;
            __return_storage_ptr__.mRepresentativeID = iVar12;
            __return_storage_ptr__.mCreateTime = iVar25;
            __return_storage_ptr__.mCountry = pSVar26;
            __return_storage_ptr__.mRepresentativeCostumeID = local_e0;
            __return_storage_ptr__.mPushState = iVar13;
            __return_storage_ptr__.mGameIndex = iVar6;
            return __return_storage_ptr__;
        }
        return __return_storage_ptr__;
    }

    public static GameDefine.ItemObj ParseItemObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        ItemObj GVar1;
        int iVar2;
        int iVar3;
        object pUVar4;

        pUVar4 = GDCDAPAAKAG["item_id"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["count"];
        iVar3 = Convert.ToInt32(pUVar4);
        GVar1 = new();
        GVar1.mCount = iVar3;
        GVar1.mId = iVar2;
        return GVar1;
    }

    public static BattleDailyMissionObj ParseBattleDailyMissionObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        long iVar4;
        GameDefine.BattleDailyMissionObj __return_storage_ptr__ = new();

        pUVar3 = GDCDAPAAKAG["battle_win_count"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["reset_time"];
        iVar4 = Convert.ToInt64(pUVar3);
        pUVar3 = GDCDAPAAKAG["reward_id"];
        iVar2 = Convert.ToInt32(pUVar3);
        __return_storage_ptr__.mBattle_win_count = iVar1;
        __return_storage_ptr__.mReset_time = iVar4;
        __return_storage_ptr__.mReward_id = iVar2;
        return __return_storage_ptr__;
    }

    public static RealTimePvpBattleInfo ParseRealTimeBattleObj(Dictionary<string, object> GDCDAPAAKAG, Dictionary<string, object> MNNPIHJELEB, List<object> CNHEKHKDKCJ)
    {
        int iVar2;
        int iVar3;
        object pUVar4;
        Dictionary<string, object> this_00;
        int index;
        int iStack_a4;
        string pSStack_a0;
        string pSStack_98;
        int iStack_90;
        bool bStack_8c;
        int iStack_7c;
        string pSStack_78;
        string pSStack_70;
        GameDefine.RealTimePvpBattleInfo __return_storage_ptr__ = new();

        bStack_8c = false;
        if (((GDCDAPAAKAG) == (null)))
        {
            bStack_8c = true;
            GDCDAPAAKAG = MNNPIHJELEB;
        }

        if (((MNNPIHJELEB) == (null)))
        {
            iStack_90 = 0;
            bStack_8c = true;
            iStack_a4 = 0;
            pSStack_a0 = null;
            pSStack_98 = null;
        }
        else
        {
            pUVar4 = GDCDAPAAKAG["state"];
            iStack_90 = Convert.ToInt32(pUVar4);
            pUVar4 = GDCDAPAAKAG["battle_room_name"];
            pSStack_98 = Convert.ToString(pUVar4);
            pUVar4 = GDCDAPAAKAG["battle_server_ip"];
            pSStack_a0 = Convert.ToString(pUVar4);
            pUVar4 = GDCDAPAAKAG["battle_server_port"];
            iStack_a4 = Convert.ToInt32(pUVar4);
        }
        iStack_7c = 0;
        pSStack_78 = null;
        pSStack_70 = null;
        iVar2 = 0;
        index = 0;
        while (true)
        {
            iVar3 = CNHEKHKDKCJ.Count;
            if ((iVar3) <= (index))
            {
                __return_storage_ptr__.mMatchingServerPort = iVar2;
                __return_storage_ptr__.mBattleState = (REAL_TIME_BATTLE_STATE)iStack_90;
                __return_storage_ptr__.mMatchingServerIP = pSStack_78;
                __return_storage_ptr__.mBattleRoomName = pSStack_98;
                __return_storage_ptr__.mBattleServerIP = pSStack_a0;
                __return_storage_ptr__.mWatchingServerIP = pSStack_70;
                __return_storage_ptr__.mBattleServerPort = iStack_a4;
                __return_storage_ptr__.mIsFriendShipBattle = bStack_8c;
                __return_storage_ptr__.mWatchingServerPort = iStack_7c;
                return __return_storage_ptr__;
            }
            this_00 = CNHEKHKDKCJ[index] as Dictionary<string, object>;
            if ((this_00) == (null))
            {
                break;
            }
            pUVar4 = this_00["type"];
            iVar3 = Convert.ToInt32(pUVar4);
            if ((iVar3) == (1))
            {
                pUVar4 = this_00["server_domain"];
                pSStack_70 = Convert.ToString(pUVar4);
                pUVar4 = this_00["port"];
                iStack_7c = Convert.ToInt32(pUVar4);
            }
            else if (iVar3 == 2)
            {
                pUVar4 = this_00["server_domain"];
                pSStack_78 = Convert.ToString(pUVar4);
                pUVar4 = this_00["port"];
                iVar2 = Convert.ToInt32(pUVar4);
            }
            index = (index) + (1);
        }
        return new();
    }

    public static RealtimeBattleLogObj ParseRealTimeBattleLogObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        byte bVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        string pSVar10;
        string pSVar11;
        string pSVar12;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        string pSVar16;
        List<int> this_03;
        List<object> pLVar17;
        object pDVar18;
        List<int> this_00;
        List<int> this_01;
        List<int> this_02;
        int iVar19;
        RealtimeBattleLogObj __return_storage_ptr__ = new();

        pUVar9 = GDCDAPAAKAG["battle_code"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["battle_user_id_1"];
        pSVar10 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["battle_user_id_2"];
        pSVar11 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["battle_room_name"];
        pSVar12 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["win_user_id"];
        pSVar13 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["user_score_1"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["user_score_2"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["start_time"];
        pSVar14 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["end_time"];
        pSVar15 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["state"];
        iVar6 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["battle_server_ip"];
        pSVar16 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["battle_server_port"];
        iVar7 = Convert.ToInt32(pUVar9);
        this_03 = new();
        pLVar17 = GDCDAPAAKAG["battle_user_char_list_1"] as List<object>;
        if ((pLVar17) != (null))
        {
            iVar8 = pLVar17.Count;
            if ((0) < (iVar8))
            {
                iVar19 = 0;
                do
                {
                    pDVar18 = pLVar17[iVar19];
                    if ((pDVar18) != (null))
                    {
                        pDVar18 = pLVar17[iVar19];
                        iVar8 = Convert.ToInt32(pDVar18);
                        this_03.Add(iVar8);
                    }
                    iVar19 = (iVar19) + (1);
                    iVar8 = pLVar17.Count;
                } while ((iVar19) < (iVar8));
            }
        }
        this_00 = new();
        pLVar17 = GDCDAPAAKAG["battle_user_char_list_2"] as List<object>;
        if ((pLVar17) != (null))
        {
            iVar8 = pLVar17.Count;
            if ((0) < (iVar8))
            {
                iVar19 = 0;
                do
                {
                    pDVar18 = pLVar17[iVar19];
                    if ((pDVar18) != (null))
                    {
                        pDVar18 = pLVar17[iVar19];
                        iVar8 = Convert.ToInt32(pDVar18);
                        this_00.Add(iVar8);
                    }
                    iVar19 = (iVar19) + (1);
                    iVar8 = pLVar17.Count;
                } while ((iVar19) < (iVar8));
            }
        }
        this_01 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_user_costume_list_1");
        if (bVar2)
        {
            pLVar17 = GDCDAPAAKAG["battle_user_costume_list_1"] as List<object>;
            if ((pLVar17) != (null))
            {
                iVar8 = pLVar17.Count;
                if (0 < iVar8)
                {
                    iVar19 = 0;
                    do
                    {
                        pDVar18 = pLVar17[iVar19];
                        iVar8 = Convert.ToInt32(pDVar18);
                        this_01.Add(iVar8);
                        iVar19 = (iVar19) + (1);
                        iVar8 = pLVar17.Count;
                    } while ((iVar19) < (iVar8));
                }
            }
        }
        this_02 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_user_costume_list_2");
        if (bVar2)
        {
            pLVar17 = GDCDAPAAKAG["battle_user_costume_list_2"] as List<object>;
            if ((pLVar17) != (null))
            {
                iVar8 = pLVar17.Count;
                if (0 < iVar8)
                {
                    iVar19 = 0;
                    do
                    {
                        pDVar18 = pLVar17[iVar19];
                        iVar8 = Convert.ToInt32(pDVar18);
                        this_02.Add(iVar8);
                        iVar19 = (iVar19) + (1);
                        iVar8 = pLVar17.Count;
                    } while ((iVar19) < (iVar8));
                }
            }
        }
        __return_storage_ptr__.mBattle_user_char_list_1 = this_03;
        __return_storage_ptr__.mBattle_user_char_list_2 = this_00;
        __return_storage_ptr__.mBattle_user_costume_list_1 = this_01;
        __return_storage_ptr__.mBattle_user_costume_list_2 = this_02;
        __return_storage_ptr__.mbattle_code = iVar3;
        __return_storage_ptr__.mBattle_user_id_1 = pSVar10;
        __return_storage_ptr__.mBattle_user_id_2 = pSVar11;
        __return_storage_ptr__.mBattle_room_name = pSVar12;
        __return_storage_ptr__.mWin_user_id = pSVar13;
        __return_storage_ptr__.mUser_score_1 = iVar4;
        __return_storage_ptr__.mUser_score_2 = iVar5;
        __return_storage_ptr__.mStart_time = pSVar14;
        __return_storage_ptr__.mEnd_time = pSVar15;
        __return_storage_ptr__.mState = (REAL_TIME_BATTLE_STATE)iVar6;
        __return_storage_ptr__.mBattle_server_ip = pSVar16;
        __return_storage_ptr__.mBattle_server_port = iVar7;
        return __return_storage_ptr__;
    }

    public static CronusSeasonObj ParseCronusSeasonObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        object pUVar2;
        long iVar3;
        long iVar4;
        GameDefine.CronusSeasonObj __return_storage_ptr__ = new();

        pUVar2 = GDCDAPAAKAG["season"];
        iVar1 = Convert.ToInt32(pUVar2);
        pUVar2 = GDCDAPAAKAG["start_time"];
        iVar3 = Convert.ToInt64(pUVar2);
        pUVar2 = GDCDAPAAKAG["end_time"];
        iVar4 = Convert.ToInt64(pUVar2);
        __return_storage_ptr__.mSeason = iVar1;
        __return_storage_ptr__.mStartTime = iVar3;
        __return_storage_ptr__.mEndTime = iVar4;
        return __return_storage_ptr__;
    }

    public static CronusRecordObj ParseCronusRecordObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        long iVar7;
        CronusRecordObj __return_storage_ptr__ = new();

        pUVar6 = GDCDAPAAKAG["season_best_floor"];
        iVar1 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["grade"];
        iVar2 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["prev_season_best_floor"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["total_best_floor"];
        iVar4 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["revive_count"];
        iVar5 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["next_revive_charge_time"];
        iVar7 = Convert.ToInt64(pUVar6);
        __return_storage_ptr__.mCurrentFloor = iVar1;
        __return_storage_ptr__.mGrade = iVar2;
        __return_storage_ptr__.mLastFloor = iVar3;
        __return_storage_ptr__.mBestFloor = iVar4;
        __return_storage_ptr__.mReviveCount = iVar5;
        __return_storage_ptr__.mReviveChargeTime = iVar7;
        return __return_storage_ptr__;
    }

    public static CronusHiddenStageObj ParseCronusHiddenStageObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        object pUVar8;
        CronusHiddenStageObj __return_storage_ptr__ = new();

        pUVar8 = GDCDAPAAKAG["stage_id"];
        iVar1 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["state"];
        iVar2 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["wave"];
        iVar3 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["remain_enter_count"];
        iVar4 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["best_clear_time"];
        iVar5 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["start_time"];
        iVar6 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["end_time"];
        iVar7 = Convert.ToInt32(pUVar8);
        __return_storage_ptr__.mId = iVar1;
        __return_storage_ptr__.mState = iVar2;
        __return_storage_ptr__.mWave = iVar3;
        __return_storage_ptr__.mRemainCount = iVar4;
        __return_storage_ptr__.mBestTime = iVar5;
        __return_storage_ptr__.mBeginTime = iVar6;
        __return_storage_ptr__.mEndTime = iVar7;
        return __return_storage_ptr__;
    }

    public static CronusSeasonHiddenObj ParseCronusSeasonHiddenObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        string pSVar4;
        CronusSeasonHiddenObj __return_storage_ptr__ = new();

        pUVar3 = GDCDAPAAKAG["stage_id"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["discoverer_nick_name"];
        pSVar4 = Convert.ToString(pUVar3);
        pUVar3 = GDCDAPAAKAG["state"];
        iVar2 = Convert.ToInt32(pUVar3);
        __return_storage_ptr__.mStageId = iVar1;
        __return_storage_ptr__.mDiscoverNickname = pSVar4;
        __return_storage_ptr__.mState = iVar2;
        return __return_storage_ptr__;
    }

    public static GameDefine.CharacterRankObj ParseCharacterRankObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        object pUVar3;
        string s;
        float fVar4;
        CharacterRankObj GVar5 = new();

        pUVar3 = GDCDAPAAKAG["id"];
        GVar5.mId = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["percent"];
        s = Convert.ToString(pUVar3);
        fVar4 = float.Parse(s, NumberStyles.Any, CultureInfo.InvariantCulture);
        bVar1 = GDCDAPAAKAG.ContainsKey("stage_id");
        if (bVar1)
        {
            pUVar3 = GDCDAPAAKAG["stage_id"];
            iVar2 = Convert.ToInt32(pUVar3);
        }
        else
        {
            iVar2 = 0;
        }
        GVar5.mPercent = fVar4;
        GVar5.mStageId = iVar2;
        return GVar5;
    }

    public static FriendCronusInfoObj ParseFriendCronusInfoObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        object pUVar4;
        long iVar5;
        string pSVar6;
        FriendCronusInfoObj __return_storage_ptr__ = new();

        pUVar4 = GDCDAPAAKAG["user_id"];
        iVar5 = Convert.ToInt64(pUVar4);
        pUVar4 = GDCDAPAAKAG["level"];
        iVar1 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["hub_picture"];
        pSVar6 = Convert.ToString(pUVar4);
        pUVar4 = GDCDAPAAKAG["season_best_floor"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["representative_id"];
        iVar3 = Convert.ToInt32(pUVar4);
        __return_storage_ptr__.mUserId = iVar5;
        __return_storage_ptr__.mLevel = iVar1;
        __return_storage_ptr__.mHubPictureURL = pSVar6;
        __return_storage_ptr__.mBestFloor = iVar2;
        __return_storage_ptr__.mRepresentCharId = iVar3;
        return __return_storage_ptr__;
    }

    public static GameDefine.NexusBuffObj ParseNexusBuffObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        GameDefine.NexusBuffObj GVar4 = new();

        pUVar3 = GDCDAPAAKAG["nexus_uid"];
        GVar4.mNexus_uid = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["id"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["level"];
        iVar2 = Convert.ToInt32(pUVar3);
        GVar4.mId = iVar1;
        GVar4.mLevel = iVar2;
        return GVar4;
    }

    public static GameDefine.ObjectBuffObj ParseObjectBuffObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        ObjectBuffObj GVar1 = new();
        int iVar2;
        int iVar3;
        object pUVar4;

        pUVar4 = GDCDAPAAKAG["id"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["level"];
        iVar3 = Convert.ToInt32(pUVar4);
        GVar1.mLevel = iVar3;
        GVar1.mId = iVar2;
        return GVar1;
    }

    public static QuestAchievementObj ParseQuestObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        return new();
    }

    public static MailBoxObj ParseMailBoxObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        object pUVar11;
        string pSVar12;
        long iVar13;
        long iVar14;
        string pSVar15;
        long iVar16;
        TableManager this_00;
        string pSStack_78;
        MailBoxObj __return_storage_ptr__ = new();

        pUVar11 = GDCDAPAAKAG["idx"];
        iVar2 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["msg_id"];
        pSVar12 = Convert.ToString(pUVar11);
        bVar1 = GDCDAPAAKAG.ContainsKey("msg");
        if (bVar1)
        {
            pUVar11 = GDCDAPAAKAG["msg"];
            pSStack_78 = Convert.ToString(pUVar11);
        }
        else
        {
            pSStack_78 = null;
        }
        pUVar11 = GDCDAPAAKAG["user_id"];
        iVar13 = Convert.ToInt64(pUVar11);
        pUVar11 = GDCDAPAAKAG["item_id"];
        iVar3 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["item_type"];
        iVar4 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["item_count"];
        iVar5 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["state"];
        iVar6 = Convert.ToInt32(pUVar11);
        pUVar11 = GDCDAPAAKAG["sender_id"];
        iVar14 = Convert.ToInt64(pUVar11);
        bVar1 = GDCDAPAAKAG.ContainsKey("mail_type");
        if (bVar1)
        {
            pUVar11 = GDCDAPAAKAG["mail_type"];
            iVar7 = Convert.ToInt32(pUVar11);
        }
        else
        {
            iVar7 = 0;
        }
        pUVar11 = GDCDAPAAKAG["sender_nickname"];
        pSVar15 = Convert.ToString(pUVar11);
        pUVar11 = GDCDAPAAKAG["mail_limit_time"];
        iVar16 = Convert.ToInt64(pUVar11);
        bVar1 = GDCDAPAAKAG.ContainsKey("sender_representative_id");
        if (bVar1)
        {
            pUVar11 = GDCDAPAAKAG["sender_representative_id"];
            iVar8 = Convert.ToInt32(pUVar11);
        }
        else
        {
            iVar8 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("shop_id");
        if (bVar1)
        {
            pUVar11 = GDCDAPAAKAG["shop_id"];
            iVar9 = Convert.ToInt32(pUVar11);
        }
        else
        {
            iVar9 = 0;
        }
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("201_7_7");
        if (!(bVar1))
        {
            bVar1 = GDCDAPAAKAG.ContainsKey("representative_costume_id");
            if (bVar1)
            {
                pUVar11 = GDCDAPAAKAG["representative_costume_id"];
                iVar10 = Convert.ToInt32(pUVar11);
                goto LAB_017fe784;
            }
        }
        iVar10 = 0;
    LAB_017fe784:
        __return_storage_ptr__.mId = iVar2;
        __return_storage_ptr__.mDescId = pSVar12;
        __return_storage_ptr__.mMsg = pSStack_78;
        __return_storage_ptr__.mUserId = iVar13;
        __return_storage_ptr__.mSenderId = iVar14;
        __return_storage_ptr__.mMailType = (MAIL_TYPE)iVar7;
        __return_storage_ptr__.mSenderNickname = pSVar15;
        __return_storage_ptr__.mShopID = iVar9;
        __return_storage_ptr__.mGoodsType = (EGAME_GOODS_TYPE)iVar4;
        __return_storage_ptr__.mItemId = iVar3;
        __return_storage_ptr__.mItemCount = iVar5;
        __return_storage_ptr__.mLimitTime = iVar16;
        __return_storage_ptr__.mRepresentativeCharId = iVar8;
        __return_storage_ptr__.mRepresentativeCostumeId = iVar10;
        return __return_storage_ptr__;
    }

    public static FriendObj ParseFriendObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        long iVar6;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        long iVar10;
        long iVar11;
        string pSVar12;
        FriendObj __return_storage_ptr__ = new();

        pUVar5 = GDCDAPAAKAG["user_id"];
        iVar6 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["friend_global_id"];
        pSVar7 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["nickname"];
        pSVar8 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["level"];
        iVar1 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["hub_picture"];
        pSVar9 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["score"];
        iVar2 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["last_login_time"];
        iVar10 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["fp_last_send_time"];
        iVar11 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["representative_id"];
        iVar3 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["representative_costume_id"];
        iVar4 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["guild_name"];
        pSVar12 = Convert.ToString(pUVar5);
        __return_storage_ptr__.mLevel = iVar1;
        __return_storage_ptr__.mHubPicture = pSVar9;
        __return_storage_ptr__.mUserId = iVar6;
        __return_storage_ptr__.mScore = iVar2;
        __return_storage_ptr__.mLastLoginTime = iVar10;
        __return_storage_ptr__.mLastGiftTime = iVar11;
        __return_storage_ptr__.mUserGlobalId = pSVar7;
        __return_storage_ptr__.mRepresentativeCharId = iVar3;
        __return_storage_ptr__.mRepresentativeCostumeId = iVar4;
        __return_storage_ptr__.mLatestWhisperTimeStamp = 0;
        __return_storage_ptr__.message_count = 0;
        __return_storage_ptr__.mGuild_name = pSVar12;
        __return_storage_ptr__.mNickname = pSVar8;
        return __return_storage_ptr__;
    }

    public static CollectionBoardObj ParseCollectionBoardObj(Dictionary<string, object> GNBGAECDLEP)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        long iVar10;
        string pSVar11;
        string pSVar12;
        long iVar13;
        CollectionBoardObj __return_storage_ptr__ = new();

        pUVar9 = GNBGAECDLEP["idx"];
        iVar1 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["char_group"];
        iVar2 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["attack_range_id"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["user_id"];
        iVar10 = Convert.ToInt64(pUVar9);
        pUVar9 = GNBGAECDLEP["nickname"];
        pSVar11 = Convert.ToString(pUVar9);
        pUVar9 = GNBGAECDLEP["user_level"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["char_uid"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["comment"];
        pSVar12 = Convert.ToString(pUVar9);
        pUVar9 = GNBGAECDLEP["like_count"];
        iVar6 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["like_rank"];
        iVar7 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["like_state"];
        iVar8 = Convert.ToInt32(pUVar9);
        pUVar9 = GNBGAECDLEP["insert_time"];
        iVar13 = Convert.ToInt64(pUVar9);
        __return_storage_ptr__.mLevel = iVar4;
        __return_storage_ptr__.mCharUId = iVar5;
        __return_storage_ptr__.mComment = pSVar12;
        __return_storage_ptr__.mLikeCount = iVar6;
        __return_storage_ptr__.mLikeRank = iVar7;
        __return_storage_ptr__.mIdx = iVar1;
        __return_storage_ptr__.mLikeState = iVar8;
        __return_storage_ptr__.mInsertTime = iVar13;
        __return_storage_ptr__.mCharGroup = iVar2;
        __return_storage_ptr__.mAttackRange = iVar3;
        __return_storage_ptr__.mUserId = iVar10;
        __return_storage_ptr__.mNickname = pSVar11;
        return __return_storage_ptr__;
    }

    public static GameDefine.CharCollectionStoryObj ParseCharCollectionStoryObj(Dictionary<string, object> GNBGAECDLEP)
    {
        CharCollectionStoryObj GVar1 = new();
        int iVar2;
        int iVar3;
        object pUVar4;

        pUVar4 = GNBGAECDLEP["id"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = GNBGAECDLEP["state"];
        iVar3 = Convert.ToInt32(pUVar4);
        GVar1.mState = iVar3;
        GVar1.mId = iVar2;
        return GVar1;
    }

    public static FriendRepresentativeObj ParseFriendRepresentativeList(Dictionary<string, object> GNBGAECDLEP)
    {
        bool bVar2;
        int iVar3;
        object pUVar4;
        Dictionary<string, object> pDVar5;
        Dictionary<int, List<int>> ACOPOLGGMPD;
        List<object> GDCDAPAAKAG;
        List <EquipmentObj> this_01;
        List<object> this_00;
        int index;
        EquipmentObj GStack_318;
        GameDefine.CharEquipmentObj GStack_2d0;
        CharacterObj GStack_2a8;
        EquipmentCostumeStr auStack_1e8;
        long iStack_1c0;
        string pSStack_1b8;
        int iStack_1b0;
        CharacterObj auStack_1a8;
        EquipmentObj GStack_a8;
        FriendRepresentativeObj __return_storage_ptr__ = new();

        auStack_1e8 = new();
        iStack_1c0 = new();
        pUVar4 = GNBGAECDLEP["user_id"];
        iStack_1c0 = Convert.ToInt64(pUVar4);
        pUVar4 = GNBGAECDLEP["nickname"];
        pSStack_1b8 = Convert.ToString(pUVar4);
        pUVar4 = GNBGAECDLEP["state"];
        iStack_1b0 = Convert.ToInt32(pUVar4);
        pDVar5 = GNBGAECDLEP["char"] as Dictionary<string, object>;
        ACOPOLGGMPD = ServerObjectParser.CharGroupIDDirectionSetting(GNBGAECDLEP);
        GStack_2a8 = ServerObjectParser.ParseCharacterObj(pDVar5, ACOPOLGGMPD);
        auStack_1a8 = GStack_2a8;
        auStack_1a8.mIsFriendChar = true;
        pDVar5 = GNBGAECDLEP["char_equipment"] as Dictionary<string, object>;
        GStack_2d0 = ServerObjectParser.ParseCharEquipmentObj(pDVar5);
        bVar2 = GNBGAECDLEP.ContainsKey("costume_list");
        if (bVar2)
        {
            GDCDAPAAKAG = GNBGAECDLEP["costume_list"] as List<object>;
            auStack_1e8 = ServerObjectParser.ParseCostumeObj_1(GDCDAPAAKAG);
        }
        this_01 = new();
        this_00 = GNBGAECDLEP["equipment_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                __return_storage_ptr__.mUser_id = iStack_1c0;
                __return_storage_ptr__.mNickname = pSStack_1b8;
                __return_storage_ptr__.mState = (EFREIND_STATE)iStack_1b0;
                __return_storage_ptr__.mCharObj = auStack_1a8;
                __return_storage_ptr__.mCharEquipObj = GStack_2d0;
                __return_storage_ptr__.mEquipObjs = this_01;
                __return_storage_ptr__.mCharCollectionRangeObj = new();
                return __return_storage_ptr__;
            }
            pDVar5 = this_00[index] as Dictionary<string, object>;
            GStack_318 = ServerObjectParser.ParseEquipmentObj(pDVar5);
            if ((this_01) == (null))
            {
                break;
            }
            GStack_a8 = GStack_318;
            this_01.Add(GStack_a8);
            index = (index) + (1);
        }

        return __return_storage_ptr__;
    }

    public static EquipmentCostumeStr ParseCostumeObj_1(List<object> GDCDAPAAKAG)
    {
        Dictionary<string, object> GDCDAPAAKAG_00;
        EquipmentCostumeStr __return_storage_ptr__ = new();

        if (((GDCDAPAAKAG) == (null)) || GDCDAPAAKAG.Count < 1)
        {
            __return_storage_ptr__.mInsertTime = 0;
            __return_storage_ptr__.mMainOptionType = 0;
            __return_storage_ptr__.mOwnerCharUID = 0;
            __return_storage_ptr__.mUID = 0;
            __return_storage_ptr__.mTableID = 0;
            __return_storage_ptr__.mLock = false;
            __return_storage_ptr__.mChangeCount = 0;
            __return_storage_ptr__.mVisibleType = 0;
        }
        else
        {
            GDCDAPAAKAG_00 = GDCDAPAAKAG[0] as Dictionary<string, object>;
            return ServerObjectParser.ParseCostumeObj(GDCDAPAAKAG_00);
        }
        return __return_storage_ptr__;
    }

    public static GuildInfoObj ParseGuildInfoObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        long iVar10;
        string pSVar11;
        string pSVar12;
        string pSVar13;
        string pSVar14;
        GuildInfoObj __return_storage_ptr__ = new();

        pUVar9 = LKOBEGMOCCD["uid"];
        iVar10 = Convert.ToInt64(pUVar9);
        pUVar9 = LKOBEGMOCCD["name"];
        pSVar11 = Convert.ToString(pUVar9);
        pUVar9 = LKOBEGMOCCD["mark_1"];
        iVar2 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["mark_2"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["mark_3"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["mark_4"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["max_member"];
        iVar6 = Convert.ToInt32(pUVar9);
        if ((LKOBEGMOCCD) != (null))
        {
            pUVar9 = LKOBEGMOCCD["introduction"];
            pSVar12 = Convert.ToString(pUVar9);
            pUVar9 = LKOBEGMOCCD["notice"];
            pSVar13 = Convert.ToString(pUVar9);
            bVar1 = LKOBEGMOCCD.ContainsKey("master_name");
            if (bVar1)
            {
                pUVar9 = LKOBEGMOCCD["master_name"];
                pSVar14 = Convert.ToString(pUVar9);
            }
            else
            {
                pSVar14 = null;
            }
            pUVar9 = LKOBEGMOCCD["member_count"];
            iVar7 = Convert.ToInt32(pUVar9);
            bVar1 = LKOBEGMOCCD.ContainsKey("join_type");
            if (bVar1)
            {
                pUVar9 = LKOBEGMOCCD["join_type"];
                iVar8 = Convert.ToInt32(pUVar9);
            }
            else
            {
                iVar8 = 0;
            }
            __return_storage_ptr__.mEmblem.mSymbol = iVar4;
            __return_storage_ptr__.mEmblem.mSymbolColor = iVar5;
            __return_storage_ptr__.mEmblem.mFrame = iVar2;
            __return_storage_ptr__.mEmblem.mFrameColor = iVar3;
            __return_storage_ptr__.mUid = iVar10;
            __return_storage_ptr__.mName = pSVar11;
            __return_storage_ptr__.mMaxMember = iVar6;
            __return_storage_ptr__.mIntro = pSVar12;
            __return_storage_ptr__.mNotice = pSVar13;
            __return_storage_ptr__.mMasterName = pSVar14;
            __return_storage_ptr__.mMemberCount = iVar7;
            __return_storage_ptr__.mJoinType = (UI_Community.eGUILD_JOIN_TYPE) iVar8;
        }
        return __return_storage_ptr__;
    }

    public static GuildUserObj ParseGuildUserObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        long iVar11;
        long iVar12;
        string pSVar13;
        string pSVar14;
        string pSVar15;
        long iVar16;
        long iVar17;
        GuildUserObj __return_storage_ptr__ = new();

        pUVar10 = LKOBEGMOCCD["user_id"];
        iVar11 = Convert.ToInt64(pUVar10);
        pUVar10 = LKOBEGMOCCD["guild_grade"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = LKOBEGMOCCD["last_login_time"];
        iVar12 = Convert.ToInt64(pUVar10);
        pUVar10 = LKOBEGMOCCD["battle_score"];
        iVar4 = Convert.ToInt32(pUVar10);
        pUVar10 = LKOBEGMOCCD["nickname"];
        pSVar13 = Convert.ToString(pUVar10);
        pUVar10 = LKOBEGMOCCD["hub_picture"];
        pSVar14 = Convert.ToString(pUVar10);
        pUVar10 = LKOBEGMOCCD["level"];
        iVar5 = Convert.ToInt32(pUVar10);
        if ((LKOBEGMOCCD) != (null))
        {
            pUVar10 = LKOBEGMOCCD["real_time_battle_user_id"];
            pSVar15 = Convert.ToString(pUVar10);
            pUVar10 = LKOBEGMOCCD["guild_uid"];
            iVar16 = Convert.ToInt64(pUVar10);
            bVar1 = LKOBEGMOCCD.ContainsKey("guild_withdraw_reservation");
            if (bVar1)
            {
                pUVar10 = LKOBEGMOCCD["guild_withdraw_reservation"];
                bVar1 = Convert.ToBoolean(pUVar10);
            }
            else
            {
                bVar1 = false;
            }
            if ((LKOBEGMOCCD) != (null))
            {
                pUVar10 = LKOBEGMOCCD["guild_withdraw_time"];
                iVar17 = Convert.ToInt64(pUVar10);
                pUVar10 = LKOBEGMOCCD["representative_id"];
                iVar6 = Convert.ToInt32(pUVar10);
                pUVar10 = LKOBEGMOCCD["representative_costume_id"];
                iVar7 = Convert.ToInt32(pUVar10);
                if ((LKOBEGMOCCD) != (null))
                {
                    bVar2 = LKOBEGMOCCD.ContainsKey("state");
                    if (bVar2)
                    {
                        pUVar10 = LKOBEGMOCCD["state"];
                        iVar8 = Convert.ToInt32(pUVar10);
                    }
                    else
                    {
                        iVar8 = 0;
                    }
                    bVar2 = LKOBEGMOCCD.ContainsKey("is_battle_deck");
                    if (bVar2)
                    {
                        pUVar10 = LKOBEGMOCCD["is_battle_deck"];
                        iVar9 = Convert.ToInt32(pUVar10);
                    }
                    else
                    {
                        iVar9 = 0;
                    }
                    __return_storage_ptr__.mUserId = iVar11;
                    __return_storage_ptr__.mGrade = iVar3;
                    __return_storage_ptr__.mLastLoginTime = iVar12;
                    __return_storage_ptr__.mBattleScore = iVar4;
                    __return_storage_ptr__.mNickname = pSVar13;
                    __return_storage_ptr__.mProfileURL = pSVar14;
                    __return_storage_ptr__.mLevel = iVar5;
                    __return_storage_ptr__.mUserGlobalId = pSVar15;
                    __return_storage_ptr__.mGuildUID = iVar16;
                    __return_storage_ptr__.mGuildWithdrawReservation = bVar1;
                    __return_storage_ptr__.mWithdrawTime = iVar17;
                    __return_storage_ptr__.mRepresentativeCharId = iVar6;
                    __return_storage_ptr__.mRepresentativeCostumeId = iVar7;
                    __return_storage_ptr__.mLatestWhisperTimeStamp = 0;
                    __return_storage_ptr__.message_count = 0;
                    __return_storage_ptr__.mState = iVar8;
                    __return_storage_ptr__.mIsBattleDeck = iVar9;
                }
            }
        }
        return __return_storage_ptr__;
    }

    public static GameDefine.GuildAttendanceObj ParseGuildAttendanceObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar1;
        bool bVar2;
        int iVar3;
        object pUVar4;
        GameDefine.GuildAttendanceObj GVar5;

        pUVar4 = LKOBEGMOCCD["attend_count_yesterday"];
        GVar5.mYesterdayAttendCount = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["attend_count_today"];
        iVar3 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["has_attend"];
        bVar1 = Convert.ToBoolean(pUVar4);
        pUVar4 = LKOBEGMOCCD["has_reward"];
        bVar2 = Convert.ToBoolean(pUVar4);
        GVar5.mIsReward = bVar2;
        GVar5.mIsAttend = bVar1;
        GVar5.mTodayAttendCount = iVar3;
        return GVar5;
    }

    public static List<GameDefine.UserBoosterObj> ParseUserBoosterObj(List<object> GKMEFHBPPKM)
    {
        int iVar2;
        List<GameDefine.UserBoosterObj> this_01;
        Dictionary<string, object> this_00;
        object pUVar3;
        long iVar4;
        DateTime DVar5;
        DateTime DVar6;
        int index;
        UserBoosterObj auStack_78;

        this_01 = new();
        index = 0;
        while (true)
        {
            iVar2 = GKMEFHBPPKM.Count;
            if ((iVar2) <= (index))
            {
                return this_01;
            }
            this_00 = GKMEFHBPPKM[index] as Dictionary<string, object>;
            if ((this_00) == (null))
            {
                break;
            }
            pUVar3 = this_00["booster_type"];
            iVar2 = Convert.ToInt32(pUVar3);
            pUVar3 = this_00["start_time"];
            iVar4 = Convert.ToInt64(pUVar3);
            DVar5 = ServerTimeInfo.TempTimestampToDateTime(iVar4);
            pUVar3 = this_00["end_time"];
            iVar4 = Convert.ToInt64(pUVar3);
            DVar6 = ServerTimeInfo.TempTimestampToDateTime(iVar4);
            auStack_78.mBoosterType = (UserBoosterObj.eBOOST_TYPE)iVar2;
            auStack_78.mStart_time = DVar5;
            auStack_78.mEnd_time = DVar6;
            this_01.Add(auStack_78);
            index = (index) + (1);
        }

        return this_01;
    }

    public static SpecialAttendanceRewardObj ParseSpecialAttendanceObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        object pUVar4;
        long iVar5;
        long iVar6;
        SpecialAttendanceRewardObj __return_storage_ptr__ = new();

        pUVar4 = LKOBEGMOCCD["type_id"];
        iVar1 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["attendance_day"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["attendance_time"];
        iVar5 = Convert.ToInt64(pUVar4);
        pUVar4 = LKOBEGMOCCD["reward_id"];
        iVar3 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["update_time"];
        iVar6 = Convert.ToInt64(pUVar4);
        __return_storage_ptr__.mUserType = iVar1;
        __return_storage_ptr__.mAttandanceDay = iVar2;
        __return_storage_ptr__.mAttandanceTime = iVar5;
        __return_storage_ptr__.mRewardId = iVar3;
        __return_storage_ptr__.mUpdateTime = iVar6;
        return __return_storage_ptr__;
    }

    public static ShopObj ParseShopObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        long iVar4;
        long iVar5;
        long iVar6;
        ShopObj __return_storage_ptr__ = new();

        pUVar3 = LKOBEGMOCCD["id"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["purchase_count"];
        iVar2 = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["display_end_time"];
        iVar4 = Convert.ToInt64(pUVar3);
        pUVar3 = LKOBEGMOCCD["last_purchase_time"];
        iVar5 = Convert.ToInt64(pUVar3);
        pUVar3 = LKOBEGMOCCD["next_renewal_time"];
        iVar6 = Convert.ToInt64(pUVar3);
        __return_storage_ptr__.mId = iVar1;
        __return_storage_ptr__.mPurchaseCount = iVar2;
        __return_storage_ptr__.mDisplayEndtime = iVar4;
        __return_storage_ptr__.mLastPurchaseTime = iVar5;
        __return_storage_ptr__.mRefreshTime = iVar6;
        return __return_storage_ptr__;
    }

    public static GameDefine.MagicShopObj ParseMagicShopObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        object pUVar1;
        long iVar2;
        GameDefine.MagicShopObj GVar3;

        pUVar1 = LKOBEGMOCCD["open_slot_count"];
        GVar3.mOpenSlotCount = Convert.ToInt32(pUVar1);
        pUVar1 = LKOBEGMOCCD["next_update_time"];
        iVar2 = Convert.ToInt64(pUVar1);
        GVar3.mNextRefreshTime = iVar2;
        return GVar3;
    }

    public static MagicShopSlotObj ParseMagicShopSlotObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        Dictionary<string, object> GDCDAPAAKAG;
        EquipmentObj GStack_a8;
        MagicShopSlotObj __return_storage_ptr__ = new();

        GStack_a8 = new();
        pUVar9 = LKOBEGMOCCD["slot_number"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["type"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["reward_id"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["reward_value"];
        iVar6 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["goods_type"];
        iVar7 = Convert.ToInt32(pUVar9);
        pUVar9 = LKOBEGMOCCD["goods_price"];
        iVar8 = Convert.ToInt32(pUVar9);
        GStack_a8 = new();
        if ((iVar4) == (3))
        {
            bVar2 = LKOBEGMOCCD.ContainsKey("equipment");
            if (bVar2)
            {
                pUVar9 = LKOBEGMOCCD["equipment"];
                if ((pUVar9) != (null))
                {
                    GDCDAPAAKAG = LKOBEGMOCCD["equipment"] as Dictionary<string, object>;
                    GStack_a8 = ServerObjectParser.ParseEquipmentObj(GDCDAPAAKAG);
                }
            }
        }
        __return_storage_ptr__.mIndex = iVar3;
        __return_storage_ptr__.mType = iVar4;
        __return_storage_ptr__.mRewardId = iVar5;
        __return_storage_ptr__.mRewardValue = iVar6;
        __return_storage_ptr__.mCostType = iVar7;
        __return_storage_ptr__.mCostPrice = iVar8;
        __return_storage_ptr__.mEquipObj = GStack_a8;
        return __return_storage_ptr__;
    }

    public static GameDefine.DungeonEnterLimitLogObj ParseDungeonEnterLimitLogObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        object pUVar4;
        long iVar5;
        GameDefine.DungeonEnterLimitLogObj __return_storage_ptr__ = new();

        pUVar4 = LKOBEGMOCCD["limit_id"];
        iVar1 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["limit_count"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["purchase_count"];
        iVar3 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["reset_time"];
        iVar5 = Convert.ToInt64(pUVar4);
        __return_storage_ptr__.mId = iVar1;
        __return_storage_ptr__.mLimitCount = iVar2;
        __return_storage_ptr__.mPurchaseCount = iVar3;
        __return_storage_ptr__.mResetTime = iVar5;
        return __return_storage_ptr__;
    }

    public static GameDefine.SpecialMissionLogObj ParseSpecialMissionLogObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        SpecialMissionLogObj GVar4;

        pUVar3 = LKOBEGMOCCD["mission_id"];
        GVar4.mId = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["clear_value"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["reward_id"];
        iVar2 = Convert.ToInt32(pUVar3);
        GVar4.mClearValue = iVar1;
        GVar4.mRewardId = iVar2;
        return GVar4;
    }

    public static GameDefine.GmsNoticeObj ParseGmsNoticeObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        object pUVar7;
        string pSVar8;
        long iVar9;
        long iVar10;
        GameInfo this_00;
        SystemLanguage pOVar11;
        string pSVar14;
        GameDefine.GmsNoticeObj __return_storage_ptr__ = new();

        pUVar7 = LKOBEGMOCCD["color"];
        pSVar8 = Convert.ToString(pUVar7);
        pUVar7 = LKOBEGMOCCD["end_date"];
        iVar9 = Convert.ToInt64(pUVar7);
        pUVar7 = LKOBEGMOCCD["acquireType"];
        iVar3 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["market"];
        iVar4 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["repeat_type"];
        iVar5 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["start_date"];
        iVar10 = Convert.ToInt64(pUVar7);
        bVar2 = LKOBEGMOCCD.ContainsKey("status");
        if (bVar2)
        {
            pUVar7 = LKOBEGMOCCD["status"];
            iVar6 = Convert.ToInt32(pUVar7);
        }
        else
        {
            iVar6 = 0;
        }
        bVar2 = LKOBEGMOCCD.ContainsKey("message");
        if (bVar2)
        {
            pUVar7 = LKOBEGMOCCD["message"];
            pSVar14 = Convert.ToString(pUVar7);
        }
        else
        {
            this_00 = GameInfo.Instance;
            pSVar14 = this_00.CurrentLanguage;
            pOVar11 = Enum.Parse<SystemLanguage>(pSVar14);
            pSVar14 = UtilityClass.GetSystemLanguage_To_ISO639Code(pOVar11);
            pSVar14 = pSVar14.Replace('-', '_');
            bVar2 = LKOBEGMOCCD.ContainsKey(pSVar14);
            if (!(bVar2))
            {
                pUVar7 = LKOBEGMOCCD["en"];
                pSVar14 = Convert.ToString(pUVar7);
            } else
            {
                pUVar7 = LKOBEGMOCCD[pSVar14];
                pSVar14 = Convert.ToString(pUVar7);
            }
        }
        __return_storage_ptr__.mStartTime = iVar10;
        __return_storage_ptr__.mRepeatType = iVar5;
        __return_storage_ptr__.mColor = pSVar8;
        __return_storage_ptr__.mMessage = pSVar14;
        __return_storage_ptr__.mEndtime = iVar9;
        __return_storage_ptr__.mStatus = iVar6;
        __return_storage_ptr__.mPlatform = iVar4;
        __return_storage_ptr__.mNoticeType = (TCPDefine.CHAT_ACQUIRE_TYPE)iVar3;
        return __return_storage_ptr__;
    }

    public static SeasonObj ParseSeasonObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        object pUVar4;
        long iVar5;
        long iVar6;
        SeasonObj __return_storage_ptr__ = new();

        pUVar4 = LKOBEGMOCCD["idx"];
        iVar1 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["id"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["season"];
        iVar3 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["start_time"];
        iVar5 = Convert.ToInt64(pUVar4);
        pUVar4 = LKOBEGMOCCD["end_time"];
        iVar6 = Convert.ToInt64(pUVar4);
        __return_storage_ptr__.mIdx = iVar1;
        __return_storage_ptr__.mId = iVar2;
        __return_storage_ptr__.mSeason = iVar3;
        __return_storage_ptr__.mStart_time = iVar5;
        __return_storage_ptr__.mEnd_time = iVar6;
        return __return_storage_ptr__;
    }

    public static GmsHotTimeEventObj ParseGmsHotTimeEventObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        long iVar4;
        long iVar5;
        DateTime DVar6;
        DateTime DVar7;
        GmsHotTimeEventObj __return_storage_ptr__ = new();

        pUVar3 = LKOBEGMOCCD["idx"];
        iVar4 = Convert.ToInt64(pUVar3);
        pUVar3 = LKOBEGMOCCD["dungeon_chapter_type"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["event_type"];
        iVar2 = Convert.ToInt32(pUVar3);
        pUVar3 = LKOBEGMOCCD["start_time"];
        iVar5 = Convert.ToInt64(pUVar3);
        DVar6 = ServerTimeInfo.TempTimestampToDateTime(iVar5);
        pUVar3 = LKOBEGMOCCD["end_time"];
        iVar5 = Convert.ToInt64(pUVar3);
        DVar7 = ServerTimeInfo.TempTimestampToDateTime(iVar5);
        __return_storage_ptr__.mIdx = iVar4;
        __return_storage_ptr__.mDungeon_chapter_type = (ChapterType)iVar1;
        __return_storage_ptr__.mEvent_type = (GmsHotTimeEventObj.eEVENT_TYPE)iVar2;
        __return_storage_ptr__.mStart_time = DVar6;
        __return_storage_ptr__.mEnd_time = DVar7;
        return __return_storage_ptr__;
    }

    public static BattleRankStatsObj ParseBattleRankStatsObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        long iVar7;
        GameDefine.BattleRankStatsObj __return_storage_ptr__ = new();

        pUVar6 = LKOBEGMOCCD["type"];
        iVar1 = Convert.ToInt32(pUVar6);
        pUVar6 = LKOBEGMOCCD["prev_score"];
        iVar2 = Convert.ToInt32(pUVar6);
        pUVar6 = LKOBEGMOCCD["prev_rank"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = LKOBEGMOCCD["top_score"];
        iVar4 = Convert.ToInt32(pUVar6);
        pUVar6 = LKOBEGMOCCD["top_rank"];
        iVar5 = Convert.ToInt32(pUVar6);
        pUVar6 = LKOBEGMOCCD["update_time"];
        iVar7 = Convert.ToInt64(pUVar6);
        __return_storage_ptr__.mType = iVar1;
        __return_storage_ptr__.mPrev_score = iVar2;
        __return_storage_ptr__.mPrev_rank = iVar3;
        __return_storage_ptr__.mTop_score = iVar4;
        __return_storage_ptr__.mTop_rank = iVar5;
        __return_storage_ptr__.mUpdate_time = iVar7;
        return __return_storage_ptr__;
    }

    public static GameDefine.CharCollectionRangeObj ParseCharCollectionRangeObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar2;
        int iVar3;
        object pUVar4;
        List<int> this_01;
        List<object> this_00;
        object value;
        int index;
        GameDefine.CharCollectionRangeObj GVar5 = new();

        pUVar4 = LKOBEGMOCCD["user_id"];
        GVar5.mUserID = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["char_group_id"];
        iVar2 = Convert.ToInt32(pUVar4);
        this_01 = new();
        this_00 = LKOBEGMOCCD["collection_range"] as List<object>;
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                GVar5.mCharGroupID = iVar2;
                GVar5.mCollectionRangeList = this_01;
                return GVar5;
            }
            value = this_00[index];
            iVar3 = Convert.ToInt32(value);
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Add(iVar3);
            index = (index) + (1);
        }
        return GVar5;
    }

    public static GameDefine.LevelupPackageObj ParseLevelupPackageObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        LevelupPackageObj GVar1;
        int iVar2;
        int iVar3;
        object pUVar4;

        pUVar4 = LKOBEGMOCCD["shop_id"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar4 = LKOBEGMOCCD["level"];
        iVar3 = Convert.ToInt32(pUVar4);
        GVar1.mLevel = iVar3;
        GVar1.mShopId = iVar2;
        return GVar1;
    }

    public static GuildBattleCommonInfo ParseGuildBattleCommonInfoObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        object pUVar12;
        long iVar13;
        string pSVar14;
        string local_b8;
        int local_ac;
        int local_a8;
        int local_a4;
        int local_a0;
        int local_9c;
        long local_98;
        int local_90;
        int local_8c;
        int local_88;
        GameDefine.GuildBattleCommonInfo __return_storage_ptr__ = new();

        pUVar12 = GDCDAPAAKAG["season_id"];
        iVar2 = Convert.ToInt32(pUVar12);
        bVar1 = GDCDAPAAKAG.ContainsKey("guild_rank");
        if (bVar1)
        {
            pUVar12 = GDCDAPAAKAG["day"];
            local_88 = Convert.ToInt32(pUVar12);
        }
        else
        {
            local_88 = 0;
        }
        pUVar12 = GDCDAPAAKAG["current_step"];
        iVar3 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["next_step"];
        iVar4 = Convert.ToInt32(pUVar12);
        pUVar12 = GDCDAPAAKAG["next_step_remain_second"];
        iVar13 = Convert.ToInt64(pUVar12);
        pUVar12 = GDCDAPAAKAG["guild_grade"];
        iVar5 = Convert.ToInt32(pUVar12);
        bVar1 = GDCDAPAAKAG.ContainsKey("guild_winpoint");
        if (bVar1)
        {
            pUVar12 = GDCDAPAAKAG["guild_winpoint"];
            local_8c = Convert.ToInt32(pUVar12);
        }
        else
        {
            local_8c = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("guild_rank");
        if (bVar1)
        {
            pUVar12 = GDCDAPAAKAG["guild_rank"];
            local_90 = Convert.ToInt32(pUVar12);
        }
        else
        {
            local_90 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("next_winpoint_reset_time");
        if (bVar1)
        {
            pUVar12 = GDCDAPAAKAG["next_winpoint_reset_time"];
            local_98 = Convert.ToInt64(pUVar12);
        }
        else
        {
            local_98 = 0;
        }
        bVar1 = GDCDAPAAKAG.ContainsKey("reserve_auto_flag");
        if (bVar1)
        {
            pUVar12 = GDCDAPAAKAG["reserve_auto_flag"];
            local_9c = Convert.ToInt32(pUVar12);
        }
        else
        {
            local_9c = 0;
        }
        if ((GDCDAPAAKAG) != (null))
        {
            bVar1 = GDCDAPAAKAG.ContainsKey("entry_users");
            if (bVar1)
            {
                pUVar12 = GDCDAPAAKAG["entry_users"];
                local_a0 = Convert.ToInt32(pUVar12);
            }
            else
            {
                local_a0 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("blue_sword");
            if (bVar1)
            {
                pUVar12 = GDCDAPAAKAG["blue_sword"];
                local_a4 = Convert.ToInt32(pUVar12);
            }
            else
            {
                local_a4 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("red_sword");
            if (bVar1)
            {
                pUVar12 = GDCDAPAAKAG["red_sword"];
                local_a8 = Convert.ToInt32(pUVar12);
            }
            else
            {
                local_a8 = 0;
            }
            bVar1 = GDCDAPAAKAG.ContainsKey("is_entry_guild");
            if (bVar1)
            {
                pUVar12 = GDCDAPAAKAG["is_entry_guild"];
                local_ac = Convert.ToInt32(pUVar12);
            }
            else
            {
                local_ac = 0;
            }
            if ((GDCDAPAAKAG) != (null))
            {
                pUVar12 = GDCDAPAAKAG["my_guild_name"];
                pSVar14 = Convert.ToString(pUVar12);
                pUVar12 = GDCDAPAAKAG["my_guild_mark_3"];
                iVar6 = Convert.ToInt32(pUVar12);
                pUVar12 = GDCDAPAAKAG["my_guild_mark_4"];
                iVar7 = Convert.ToInt32(pUVar12);
                pUVar12 = GDCDAPAAKAG["my_guild_mark_1"];
                iVar8 = Convert.ToInt32(pUVar12);
                pUVar12 = GDCDAPAAKAG["my_guild_mark_2"];
                iVar9 = Convert.ToInt32(pUVar12);
                bVar1 = GDCDAPAAKAG.ContainsKey("latest_records");
                if (bVar1)
                {
                    pUVar12 = GDCDAPAAKAG["latest_records"];
                    local_b8 = Convert.ToString(pUVar12);
                }
                else
                {
                    local_b8 = null;
                }
                if ((GDCDAPAAKAG) != (null))
                {
                    bVar1 = GDCDAPAAKAG.ContainsKey("clear_character");
                    if (bVar1)
                    {
                        pUVar12 = GDCDAPAAKAG["clear_character"];
                        iVar10 = Convert.ToInt32(pUVar12);
                    }
                    else
                    {
                        iVar10 = 0;
                    }
                    bVar1 = GDCDAPAAKAG.ContainsKey("in_finish");
                    if (bVar1)
                    {
                        pUVar12 = GDCDAPAAKAG["in_finish"];
                        iVar11 = Convert.ToInt32(pUVar12);
                    }
                    else
                    {
                        iVar11 = 0;
                    }
                    __return_storage_ptr__.mSeason_id = iVar2;
                    __return_storage_ptr__.mDay = local_88;
                    __return_storage_ptr__.mCurrentStep = iVar3;
                    __return_storage_ptr__.mNextStep = iVar4;
                    __return_storage_ptr__.mNextStepRemainSecond = iVar13;
                    __return_storage_ptr__.mGuildGrade = iVar5;
                    __return_storage_ptr__.mGuildWinPoint = local_8c;
                    __return_storage_ptr__.mGuildRank = local_90;
                    __return_storage_ptr__.mNextWinpointResetTime = local_98;
                    __return_storage_ptr__.mReserveAutoFlag = local_9c;
                    __return_storage_ptr__.mEntryUsers = local_a0;
                    __return_storage_ptr__.mStoneTicket = local_a4;
                    __return_storage_ptr__.mGodTicket = local_a8;
                    __return_storage_ptr__.mIsEntryGuild = local_ac;
                    __return_storage_ptr__.mMyGuildName = pSVar14;
                    __return_storage_ptr__.mMyGuildMark.mSymbol = iVar6;
                    __return_storage_ptr__.mMyGuildMark.mSymbolColor = iVar7;
                    __return_storage_ptr__.mMyGuildMark.mFrame = iVar8;
                    __return_storage_ptr__.mMyGuildMark.mFrameColor = iVar9;
                    __return_storage_ptr__.mLatestRecords = local_b8;
                    __return_storage_ptr__.mClearCharacter = iVar10;
                    __return_storage_ptr__.mInFinish = iVar11;
                    return __return_storage_ptr__;
                }
            }
        }
        return __return_storage_ptr__;
    }

    public static GuildBattleStepReserve ParseGuildBattleStepReserveObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        Dictionary<string, object> pDVar7;
        GameDefine.BattleResultDaily local_110 = new();
        GameDefine.BattleResultSeason GStack_e0;
        GameDefine.GuildBattleStepReserve __return_storage_ptr__ = new();

        GStack_e0 = new();
        pUVar6 = GDCDAPAAKAG["reserved"];
        iVar3 = Convert.ToInt32(pUVar6);
        bVar2 = GDCDAPAAKAG.ContainsKey("entry_users");
        if (bVar2)
        {
            pUVar6 = GDCDAPAAKAG["entry_users"];
            iVar4 = Convert.ToInt32(pUVar6);
        }
        else
        {
            iVar4 = 0;
        }
        pUVar6 = GDCDAPAAKAG["entry_changes"];
        iVar5 = Convert.ToInt32(pUVar6);
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_result_daily");
        if (bVar2)
        {
            pUVar6 = GDCDAPAAKAG["battle_result_daily"];
            if ((pUVar6) != (null))
            {
                pDVar7 = GDCDAPAAKAG["battle_result_daily"] as Dictionary<string, object>;
                local_110 = ServerObjectParser.ParseBattleResultDailyObj(pDVar7);
            }
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("battle_result_season");
        if (bVar2)
        {
            pUVar6 = GDCDAPAAKAG["battle_result_season"];
            if ((pUVar6) != (null))
            {
                pDVar7 = GDCDAPAAKAG["battle_result_season"] as Dictionary<string, object>;
                GStack_e0 = ServerObjectParser.ParseBattleResultSeasonObj(pDVar7);
            }
        }
        __return_storage_ptr__.mReserved = iVar3;
        __return_storage_ptr__.mEntryUsers = iVar4;
        __return_storage_ptr__.mEntryChanges = iVar5;
        __return_storage_ptr__.mBattleResultDaily = local_110;
        __return_storage_ptr__.mBattleResultSeason = GStack_e0;
        return __return_storage_ptr__;
    }

    public static BattleResultDaily ParseBattleResultDailyObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        List<object> DAGLJNGDEAO;
        List<RewardItemObj> pLVar11;
        int local_70;
        int local_6c;
        GameDefine.BattleResultDaily __return_storage_ptr__ = new();

        pUVar10 = GDCDAPAAKAG["result"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["guild_winpoint"];
        iVar4 = Convert.ToInt32(pUVar10);
        bVar2 = GDCDAPAAKAG.ContainsKey("guild_score");
        if (bVar2)
        {
            pUVar10 = GDCDAPAAKAG["guild_score"];
            local_70 = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_70 = 0;
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("my_score");
        if (bVar2)
        {
            pUVar10 = GDCDAPAAKAG["my_score"];
            local_6c = Convert.ToInt32(pUVar10);
        }
        else
        {
            local_6c = 0;
        }
        pUVar10 = GDCDAPAAKAG["basic_winpoint"];
        iVar5 = Convert.ToInt32(pUVar10);
        bVar2 = GDCDAPAAKAG.ContainsKey("adjusted_level");
        if (bVar2)
        {
            pUVar10 = GDCDAPAAKAG["adjusted_level"];
            iVar6 = Convert.ToInt32(pUVar10);
        }
        else
        {
            iVar6 = 0;
        }
        pUVar10 = GDCDAPAAKAG["adjusted_winpoint"];
        iVar7 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["winpoint_gap"];
        iVar8 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["winning_streak_bonus"];
        iVar9 = Convert.ToInt32(pUVar10);
        bVar2 = GDCDAPAAKAG.ContainsKey("reward_item_list");
        if (bVar2)
        {
            DAGLJNGDEAO = GDCDAPAAKAG["reward_item_list"] as List<object>;
            pLVar11 = ServerObjectParser.ParseRewardItemObjList(DAGLJNGDEAO);
        }
        else
        {
            pLVar11 = null;
        }
        __return_storage_ptr__.mResult = iVar3;
        __return_storage_ptr__.mGuildWinPoint = iVar4;
        __return_storage_ptr__.mBasicWinPoint = iVar5;
        __return_storage_ptr__.mAdjustedLevel = iVar6;
        __return_storage_ptr__.mAdjustedWinPoint = iVar7;
        __return_storage_ptr__.mWinPointGap = iVar8;
        __return_storage_ptr__.mGuildScore = local_70;
        __return_storage_ptr__.mMyScore = local_6c;
        __return_storage_ptr__.mWinningStreakBonus = iVar9;
        __return_storage_ptr__.mRewardItemList = pLVar11;
        return __return_storage_ptr__;
    }

    public static BattleResultSeason ParseBattleResultSeasonObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        byte bVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        string pSVar11;
        List<object> pLVar12;
        List<RewardItemObj> pLVar13;
        List<RewardItemObj> pLVar14;
        List<RewardItemObj> pLVar15;
        List<RewardItemObj> local_80;
        GameDefine.BattleResultSeason __return_storage_ptr__ = new();

        pUVar10 = GDCDAPAAKAG["guild_grade"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_attempt"];
        iVar4 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_success"];
        iVar5 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["defense_attempt"];
        iVar6 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["defense_success"];
        iVar7 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["contribution_rank"];
        iVar8 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["contribution_score"];
        iVar9 = Convert.ToInt32(pUVar10);
        if ((GDCDAPAAKAG) != (null))
        {
            pUVar10 = GDCDAPAAKAG["contribution_percent"];
            pSVar11 = Convert.ToString(pUVar10);
            bVar2 = GDCDAPAAKAG.ContainsKey("season_reward_item_list");
            if (bVar2)
            {
                pLVar12 = GDCDAPAAKAG["season_reward_item_list"] as List<object>;
                local_80 = ServerObjectParser.ParseRewardItemObjList(pLVar12);
            }
            else
            {
                local_80 = null;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("season_bonus_reward_item_list");
            if (bVar2)
            {
                pLVar12 = GDCDAPAAKAG["season_bonus_reward_item_list"] as List<object>;
                pLVar13 = ServerObjectParser.ParseRewardItemObjList(pLVar12);
            }
            else
            {
                pLVar13 = null;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("daily_reward_item_list");
            if (bVar2)
            {
                pLVar12 = GDCDAPAAKAG["daily_reward_item_list"] as List<object>;
                pLVar14 = ServerObjectParser.ParseRewardItemObjList(pLVar12);
            }
            else
            {
                pLVar14 = null;
            }
            bVar2 = GDCDAPAAKAG.ContainsKey("contribution_reward_item_list");
            if (bVar2)
            {
                pLVar12 = GDCDAPAAKAG["contribution_reward_item_list"] as List<object>;
                pLVar15 = ServerObjectParser.ParseRewardItemObjList(pLVar12);
            }
            else
            {
                pLVar15 = null;
            }
            __return_storage_ptr__.mGuildGrade = iVar3;
            __return_storage_ptr__.mOffenseAttempt = iVar4;
            __return_storage_ptr__.mOffenseSuccess = iVar5;
            __return_storage_ptr__.mDefenseAttempt = iVar6;
            __return_storage_ptr__.mDefenseSuccess = iVar7;
            __return_storage_ptr__.mContributionRank = iVar8;
            __return_storage_ptr__.mContributionScore = iVar9;
            __return_storage_ptr__.mContributionPercent = pSVar11;
            __return_storage_ptr__.mSeasonRewardItemList = local_80;
            __return_storage_ptr__.mSeasonBonusRewardItemList = pLVar13;
            __return_storage_ptr__.mDailyRewardItemList = pLVar14;
            __return_storage_ptr__.mContributionRewardItemList = pLVar15;
            return __return_storage_ptr__;
        }
        return __return_storage_ptr__;
    }

    public static GameDefine.GuildBattleStepReady ParseGuildBattleStepReadyObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        object pUVar4;
        List<object> GJAGLLCDNOL;
        List<GuardStone> pLVar5 = null;
        GameDefine.GuildBattleStepReady GVar6;

        pUVar4 = GDCDAPAAKAG["win_by_default"];
        GVar6.mWinByDefault = Convert.ToInt32(pUVar4);
        pUVar4 = GDCDAPAAKAG["additional_winpoint"];
        iVar3 = Convert.ToInt32(pUVar4);
        bVar2 = GDCDAPAAKAG.ContainsKey("guardstone_obj_list");
        if (bVar2)
        {
            GJAGLLCDNOL = GDCDAPAAKAG["guardstone_obj_list"] as List<object>;
            if ((GJAGLLCDNOL) != (null))
            {
                pLVar5 = ServerObjectParser.ParseGuardStoneList(GJAGLLCDNOL);
            }
        }
        GVar6.mAdditionalWinPoint = iVar3;
        GVar6.GuardStoneList = pLVar5;
        return GVar6;
    }

    public static List<GuardStone> ParseGuardStoneList(List<object> GJAGLLCDNOL)
    {
        int iVar2;
        List<GuardStone> this_01;
        Dictionary<string, object> this_00;
        object pUVar3;
        Dictionary<string, object> JPGAJLBEAJI;
        int index;
        GuardUserInfo local_b8 = new();
        GuardStone local_80 = new();

        this_01 = new();
        index = 0;
        while (true)
        {
            iVar2 = GJAGLLCDNOL.Count;
            if ((iVar2) <= (index))
            {
                return this_01;
            }
            this_00 = GJAGLLCDNOL[index] as Dictionary<string, object>;
            if ((this_00) == (null))
            {
                break;
            }
            pUVar3 = this_00["id"];
            iVar2 = Convert.ToInt32(pUVar3);
            pUVar3 = this_00["guard_user_info_obj"];
            if ((pUVar3) != (null))
            {
                JPGAJLBEAJI = this_00["guard_user_info_obj"] as Dictionary<string, object>;
                local_b8 = ServerObjectParser.ParseGuardUserInfo(JPGAJLBEAJI);
            }
            local_80.mID = iVar2;
            local_80.mGuardUserInfo = local_b8;
            this_01.Add(local_80);
            index = (index) + (1);
        }
        return this_01;
    }

    public static GuardUserInfo ParseGuardUserInfo(Dictionary<string, object> JPGAJLBEAJI)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        string pSVar7;
        GuardUserInfo __return_storage_ptr__ = new();

        pUVar6 = JPGAJLBEAJI["user_id"];
        iVar2 = Convert.ToInt32(pUVar6);
        pUVar6 = JPGAJLBEAJI["level"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = JPGAJLBEAJI["nickname"];
        pSVar7 = Convert.ToString(pUVar6);
        bVar1 = JPGAJLBEAJI.ContainsKey("char_representative_id");
        if (bVar1)
        {
            pUVar6 = JPGAJLBEAJI["char_representative_id"];
            iVar4 = Convert.ToInt32(pUVar6);
        }
        else
        {
            iVar4 = 0;
        }
        bVar1 = JPGAJLBEAJI.ContainsKey("char_representative_costume_id");
        if (bVar1)
        {
            pUVar6 = JPGAJLBEAJI["char_representative_costume_id"];
            iVar5 = Convert.ToInt32(pUVar6);
        }
        else
        {
            iVar5 = 0;
        }
        __return_storage_ptr__.mUserID = iVar2;
        __return_storage_ptr__.mLevel = iVar3;
        __return_storage_ptr__.mNickName = pSVar7;
        __return_storage_ptr__.mChar_representative_id = iVar4;
        __return_storage_ptr__.mChar_costume_id = iVar5;
        return __return_storage_ptr__;
    }

    public static GuildBattleStepBattle ParseGuildBattleStepBattleObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        object pUVar6;
        Dictionary<string, object> pDVar7;
        List<object> pLVar8;
        List<OpponentGuardStone> this_01 = null;
        List<OpponentGuardStone> this_00 = null;
        int uVar10;
        int local_11c;
        OpponentGuardStone local_118;
        GameDefine.TopBannerInfo local_e8;
        GameDefine.GuildBattleStepBattle __return_storage_ptr__ = new();

        bVar2 = GDCDAPAAKAG.ContainsKey("guildbattle_member");
        if (bVar2)
        {
            pUVar6 = GDCDAPAAKAG["guildbattle_member"];
            local_11c = Convert.ToInt32(pUVar6);
        }
        else
        {
            local_11c = 0;
        }
        pUVar6 = GDCDAPAAKAG["win_by_default"];
        iVar3 = Convert.ToInt32(pUVar6);
        pUVar6 = GDCDAPAAKAG["additional_winpoint"];
        iVar4 = Convert.ToInt32(pUVar6);
        pDVar7 = GDCDAPAAKAG["top_banner_info_obj"] as Dictionary<string, object>;
        local_e8 = ServerObjectParser.ParseTopBannerInfoObj(pDVar7);
        bVar2 = GDCDAPAAKAG.ContainsKey("opponent_guardstone_obj_list");
        if (bVar2)
        {
            pLVar8 = GDCDAPAAKAG["opponent_guardstone_obj_list"] as List<object>;
            if ((pLVar8) != (null))
            {
                this_01 = new();
                iVar5 = pLVar8.Count;
                if ((0) < (iVar5))
                {
                    uVar10 = 0;
                    do
                    {
                        pDVar7 = pLVar8[uVar10] as Dictionary<string, object>;
                        local_118 = ServerObjectParser.ParseOpponentGuardStone(pDVar7);
                        this_01.Add(local_118);
                        uVar10 = (uVar10) + (1);
                        iVar5 = pLVar8.Count;
                    } while ((uVar10) < (iVar5));
                }
            }
        }
        else
        {
            this_01 = null;
        }
        bVar2 = GDCDAPAAKAG.ContainsKey("my_guardstone_obj_list");
        if (bVar2)
        {
            pLVar8 = GDCDAPAAKAG["my_guardstone_obj_list"] as List<object>;
            if ((pLVar8) != (null))
            {
                this_00 = new();
                iVar5 = pLVar8.Count;
                if ((0) < (iVar5))
                {
                    uVar10 = 0;
                    do
                    {
                        pDVar7 = pLVar8[uVar10] as Dictionary<string, object>;
                        local_118 = ServerObjectParser.ParseOpponentGuardStone(pDVar7);
                        this_00.Add(local_118);
                        uVar10 = (uVar10) + (1);
                        iVar5 = pLVar8.Count;
                    } while ((uVar10) < (iVar5));
                }
            }
        }
        __return_storage_ptr__.mAdditionalWinPoint = iVar4;
        __return_storage_ptr__.mGuildBattleMember = local_11c;
        __return_storage_ptr__.mWinByDefault = iVar3;
        __return_storage_ptr__.mTopBannerInfo = local_e8;
        __return_storage_ptr__.mOpponentGuardStoneList = this_01;
        __return_storage_ptr__.mMyGuardStoneList = this_00;
        return __return_storage_ptr__;
    }

    public static TopBannerInfo ParseTopBannerInfoObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        long iVar6;
        string pSVar7;
        long iVar8;
        GameDefine.TopBannerInfo __return_storage_ptr__ = new();

        pUVar5 = GDCDAPAAKAG["my_guild_score"];
        iVar6 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_name"];
        pSVar7 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_score"];
        iVar8 = Convert.ToInt64(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_mark_3"];
        iVar1 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_mark_4"];
        iVar2 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_mark_1"];
        iVar3 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["opponent_guild_mark_2"];
        iVar4 = Convert.ToInt32(pUVar5);
        __return_storage_ptr__.mMyGuildScore = iVar6;
        __return_storage_ptr__.mOpponentGuildName = pSVar7;
        __return_storage_ptr__.mOpponentGuildScore = iVar8;
        __return_storage_ptr__.mOppenentGuildMark.mSymbol = iVar1;
        __return_storage_ptr__.mOppenentGuildMark.mSymbolColor = iVar2;
        __return_storage_ptr__.mOppenentGuildMark.mFrame = iVar3;
        __return_storage_ptr__.mOppenentGuildMark.mFrameColor = iVar4;
        return __return_storage_ptr__;
    }

    public static OpponentGuardStone ParseOpponentGuardStone(Dictionary<string, object> JNNBOOFEKKM)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        object pUVar8;
        Dictionary<string, object> JPGAJLBEAJI;
        GuardUserInfo local_98 = new();
        OpponentGuardStone __return_storage_ptr__ = new();

        pUVar8 = JNNBOOFEKKM["id"];
        iVar3 = Convert.ToInt32(pUVar8);
        pUVar8 = JNNBOOFEKKM["state"];
        iVar4 = Convert.ToInt32(pUVar8);
        pUVar8 = JNNBOOFEKKM["current_hp"];
        iVar5 = Convert.ToInt32(pUVar8);
        if ((JNNBOOFEKKM) != (null))
        {
            pUVar8 = JNNBOOFEKKM["max_hp"];
            iVar6 = Convert.ToInt32(pUVar8);
            bVar2 = JNNBOOFEKKM.ContainsKey("clear_rank");
            if (bVar2)
            {
                pUVar8 = JNNBOOFEKKM["clear_rank"];
                iVar7 = Convert.ToInt32(pUVar8);
            }
            else
            {
                iVar7 = 0;
            }
            bVar2 = JNNBOOFEKKM.ContainsKey("guard_user_info_obj");
            if (bVar2)
            {
                pUVar8 = JNNBOOFEKKM["guard_user_info_obj"];
                if ((pUVar8) != (null))
                {
                    JPGAJLBEAJI = JNNBOOFEKKM["guard_user_info_obj"] as Dictionary<string, object>;
                    local_98 = ServerObjectParser.ParseGuardUserInfo(JPGAJLBEAJI);
                }
            }
            __return_storage_ptr__.mID = iVar3;
            __return_storage_ptr__.mState = (eGuardStoneState)iVar4;
            __return_storage_ptr__.mCurrentHP = iVar5;
            __return_storage_ptr__.mMaxHP = iVar6;
            __return_storage_ptr__.mClearRank = (BattleRank)iVar7;
            __return_storage_ptr__.mGuardUserInfo = local_98;
            return __return_storage_ptr__;
        }
        return __return_storage_ptr__;
    }

    public static List<RewardItemObj> ParseRewardItemObjList(List<object> DAGLJNGDEAO)
    {
        int iVar2;
        List<RewardItemObj> this_00;
        object pDVar3;
        Dictionary<string, object> GDCDAPAAKAG;
        int index;
        RewardItemObj item;

        this_00 = new();
        if (((DAGLJNGDEAO) != (null)) && DAGLJNGDEAO.Count > 0)
        {
            index = 0;
            do
            {
                pDVar3 = DAGLJNGDEAO[index];
                if ((pDVar3) != (null))
                {
                    GDCDAPAAKAG = DAGLJNGDEAO[index] as Dictionary<string, object>;
                    item = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                    this_00.Add(item);
                }
                index = (index) + (1);
                iVar2 = DAGLJNGDEAO.Count;
            } while ((index) < (iVar2));
        }
        return this_00;
    }

    public static GameDefine.GuildBattleReserveLineup ParseBattleReserveLineupObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar2;
        List<object> this_01;
        List<GuildUserObj> this_00;
        Dictionary<string, object> LKOBEGMOCCD;
        int index;
        GuildUserObj auStack_1c8;
        GuildUserObj GStack_150;
        GuildUserObj GStack_d8;

        GStack_150 = new();
        this_01 = GDCDAPAAKAG["member_obj_list"] as List<object>;
        this_00 = new();
        if (((this_01) != (null)) && this_01.Count > 0)
        {
            index = 0;
            do
            {
                LKOBEGMOCCD = this_01[index] as Dictionary<string, object>;
                GStack_150 = ServerObjectParser.ParseGuildUserObj(LKOBEGMOCCD);
                auStack_1c8 = GStack_150;
                GStack_d8 = auStack_1c8;
                this_00.Add(GStack_d8);
                index = (index) + (1);
                iVar2 = this_01.Count;
            } while ((index) < (iVar2));
        }
        return new() { mMemberList = this_00 };
    }

    public static BattleListData ParseBattleListObj(Dictionary<string, object> GDCDAPAAKAG, string OAENDIPDFCM, string NDAMGPMPPPJ)
    {
        BattleListData __return_storage_ptr__ = new();
        bool bVar2;
        int iVar3;
        List<object> this_03;
        List<PvPBattleCharacterInfoStr> this_00;
        Dictionary<string, object> this_01;
        Dictionary<string, object> pDVar4;
        List<object> GDCDAPAAKAG_00;
        List<object> this_02;
        List<EquipmentObj> pLVar5 = new();
        int index;
        int index_00;
        Dictionary<int, List<int>> pDStack_640;
        BattleDeckObj auStack_510 = new();
        EquipmentObj GStack_438 = new();
        CharacterObj auStack_3c8;
        EquipmentCostumeStr auStack_170 = new();

        auStack_3c8 = new();
        GStack_438 = new();
        bVar2 = NDAMGPMPPPJ.Equals(String.Empty);
        if (bVar2)
        {
            pDStack_640 = new();
        }
        else
        {
            pDStack_640 = ServerObjectParser.CharGroupIDDirectionSetting(GDCDAPAAKAG);
        }
        bVar2 = GDCDAPAAKAG.ContainsKey(OAENDIPDFCM);
        if (!(bVar2))
        {
            return new();
        }
        this_03 = GDCDAPAAKAG[OAENDIPDFCM] as List<object>;
        this_00 = new();
        index = 0;
        while (true)
        {
            iVar3 = this_03.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            this_01 = this_03[index] as Dictionary<string, object>;
            auStack_3c8 = new();
            bVar2 = this_01.ContainsKey("char");
            if (bVar2)
            {
                pDVar4 = this_01["char"] as Dictionary<string, object>;
                auStack_3c8 = ServerObjectParser.ParseCharacterObj(pDVar4, pDStack_640);
            }
            bVar2 = this_01.ContainsKey("costume_list");
            if (bVar2)
            {
                GDCDAPAAKAG_00 = this_01["costume_list"] as List<object>;
                auStack_170 = ServerObjectParser.ParseCostumeObj_1(GDCDAPAAKAG_00);
            }
            auStack_3c8.mEquipmentCostume = auStack_170;
            bVar2 = this_01.ContainsKey("equipment");
            if (bVar2)
            {
                this_02 = this_01["equipment"] as List<object>;
                pLVar5 = new();
                index_00 = 0;
                while (true)
                {
                    iVar3 = this_02.Count;
                    if ((iVar3) <= (index_00))
                    {
                        break;
                    }
                    pDVar4 = this_02[index_00] as Dictionary<string, object>;
                    GStack_438 = ServerObjectParser.ParseEquipmentObj(pDVar4);
                    pLVar5.Add(GStack_438);
                    index_00 = (index_00) + (1);
                }
            }
            bVar2 = this_01.ContainsKey("deck_location");
            if (bVar2)
            {
                pDVar4 = this_01["deck_location"] as Dictionary<string, object>;
                auStack_510 = ServerObjectParser.ParseBattleDeckObj(pDVar4);
            }
            this_00.Add(new() { mCharObj = auStack_3c8, mDeckLocation = auStack_510, mEquipments = pLVar5, mNexusObj = new() });
            index = (index) + (1);
        }
        __return_storage_ptr__ = new();
        __return_storage_ptr__.mCharacterInfos = this_00; // TODO: anything else need to be written here?
        return __return_storage_ptr__;
    }

    public static GameDefine.GuildBattleStart ParseGuildBattleStartObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        object value;
        string pSVar2;

        value = GDCDAPAAKAG["dungeon_unique_key"];
        pSVar2 = Convert.ToString(value);

        return new() { mDungeonUniqueKey = pSVar2, mStageID = 0 };
    }

    public static GuildBattleEnd ParseGuildBattleEndObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar2;
        int iVar3;
        int iVar4;
        int FDJGGHMGLID;
        int IOBILIFMAEN;
        List<object> pLVar5;
        List<RewardItemObj> pLVar6;
        List<RewardItemObj> pLVar7;
        object pUVar8;
        long iVar9;
        long iVar10;
        long iVar11;
        long iVar12;
        GuildWarManager this_00;
        GameDefine.GuildBattleEnd __return_storage_ptr__ = new();

        ServerObjectParser.UpdateChars(GDCDAPAAKAG);
        pLVar5 = GDCDAPAAKAG["reward_item_list"] as List<object>;
        pLVar6 = ServerObjectParser.ParseRewardItemObjList(pLVar5);
        pLVar5 = GDCDAPAAKAG["additional_reward_item_list"] as List<object>;
        pLVar7 = ServerObjectParser.ParseRewardItemObjList(pLVar5);
        pUVar8 = GDCDAPAAKAG["dungeon_clear_rank"];
        iVar2 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["guardstone_hp_info1"];
        iVar3 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["guardstone_hp_info2"];
        iVar4 = Convert.ToInt32(pUVar8);
        if ((GDCDAPAAKAG) != (null))
        {
            pUVar8 = GDCDAPAAKAG["guardian_attack_score"];
            iVar9 = Convert.ToInt64(pUVar8);
            pUVar8 = GDCDAPAAKAG["guardian_today_attack_score"];
            iVar10 = Convert.ToInt64(pUVar8);
            pUVar8 = GDCDAPAAKAG["guardian_total_attack_score"];
            iVar11 = Convert.ToInt64(pUVar8);
            pUVar8 = GDCDAPAAKAG["guardian_guild_total_attack_score"];
            iVar12 = Convert.ToInt64(pUVar8);
            if ((GDCDAPAAKAG) != (null))
            {
                pUVar8 = GDCDAPAAKAG["blue_sword"];
                FDJGGHMGLID = Convert.ToInt32(pUVar8);
                pUVar8 = GDCDAPAAKAG["red_sword"];
                IOBILIFMAEN = Convert.ToInt32(pUVar8);
                this_00 = GuildWarManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.UpdateSword(FDJGGHMGLID, IOBILIFMAEN);
                    __return_storage_ptr__.mGuardStoneHPInfo2 = iVar4;
                    __return_storage_ptr__.mGuardianAttackScore = iVar9;
                    __return_storage_ptr__.mGuardianTodayAttackScore = iVar10;
                    __return_storage_ptr__.mGuardianTotalAttackScore = iVar11;
                    __return_storage_ptr__.mGuardianGuildTotalAttackScore = iVar12;
                    __return_storage_ptr__.mRewardItemList = pLVar6;
                    __return_storage_ptr__.mBlueSword = FDJGGHMGLID;
                    __return_storage_ptr__.mRedSword = IOBILIFMAEN;
                    __return_storage_ptr__.mAdditionalRewardList = pLVar7;
                    __return_storage_ptr__.mDungeonClearRank = iVar2;
                    __return_storage_ptr__.mGuardStoneHPInfo1 = iVar3;
                    return __return_storage_ptr__;
                }
            }
        }
        return __return_storage_ptr__;
    }

    public static GuildMatchResultObj ParseGuildMatchResultObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        GuildMatchResultObj __return_storage_ptr__ = new();
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        long iVar11;
        string pSVar12;
        List<object> pLVar13;
        List<int> this_05;
        List<int> this_00;
        List<int> this_01;
        long iVar14;
        List<int> this_02;
        List<int> this_03;
        List<int> this_04;
        object pDVar15;
        string pSVar16;
        long iVar17;
        int iVar18;

        pUVar10 = GDCDAPAAKAG["season_id"];
        iVar2 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["day"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_guild_uid"];
        iVar4 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_user_id"];
        iVar11 = Convert.ToInt64(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_nickname"];
        pSVar12 = Convert.ToString(pUVar10);
        pUVar10 = GDCDAPAAKAG["offense_gain_guild_coin"];
        iVar5 = Convert.ToInt32(pUVar10);
        pLVar13 = GDCDAPAAKAG["offense_char_list"] as List<object>;
        this_05 = new();
        iVar18 = 0;
        while (true)
        {
            iVar6 = pLVar13.Count;
            if ((iVar6) <= (iVar18))
            {
                break;
            }
            pDVar15 = pLVar13[iVar18];
            if ((pDVar15) != (null))
            {
                pDVar15 = pLVar13[iVar18];
                iVar6 = Convert.ToInt32(pDVar15);
                this_05.Add(iVar6);
            }
            iVar18 = (iVar18) + (1);
        }
        pLVar13 = GDCDAPAAKAG["offense_char_level_list"] as List<object>;
        this_00 = new();
        iVar18 = 0;
        while (true)
        {
            iVar6 = pLVar13.Count;
            if ((iVar6) <= (iVar18))
            {
                break;
            }
            pDVar15 = pLVar13[iVar18];
            if ((pDVar15) != (null))
            {
                pDVar15 = pLVar13[iVar18];
                iVar6 = Convert.ToInt32(pDVar15);
                this_00.Add(iVar6);
            }
            iVar18 = (iVar18) + (1);
        }
        pLVar13 = GDCDAPAAKAG["offense_costume_list"] as List<object>;
        this_01 = new();
        iVar18 = 0;
        do
        {
            iVar6 = this_05.Count;
            if ((iVar6) <= (iVar18))
            {
                pUVar10 = GDCDAPAAKAG["defense_guild_uid"];
                iVar6 = Convert.ToInt32(pUVar10);
                pUVar10 = GDCDAPAAKAG["defense_gain_guild_coin"];
                iVar7 = Convert.ToInt32(pUVar10);
                pUVar10 = GDCDAPAAKAG["defense_user_id"];
                iVar14 = Convert.ToInt64(pUVar10);
                this_02 = new();
                pLVar13 = GDCDAPAAKAG["defense_char_list"] as List<object>;
                iVar18 = 0;
                while (true)
                {
                    iVar8 = pLVar13.Count;
                    if ((iVar8) <= (iVar18))
                    {
                        break;
                    }
                    pDVar15 = pLVar13[iVar18];
                    iVar8 = Convert.ToInt32(pDVar15);
                    this_02.Add(iVar8);
                    iVar18 = (iVar18) + (1);
                }
                pLVar13 = GDCDAPAAKAG["defense_char_level_list"] as List<object>;
                this_03 = new();
                iVar18 = 0;
                while (true)
                {
                    iVar8 = pLVar13.Count;
                    if ((iVar8) <= (iVar18))
                    {
                        break;
                    }
                    pDVar15 = pLVar13[iVar18];
                    iVar8 = Convert.ToInt32(pDVar15);
                    this_03.Add(iVar8);
                    iVar18 = (iVar18) + (1);
                }
                pLVar13 = GDCDAPAAKAG["defense_costume_list"] as List<object>;
                this_04 = new();
                iVar18 = 0;
                while (true)
                {
                    iVar8 = this_02.Count;
                    if ((iVar8) <= (iVar18))
                    {
                        break;
                    }
                    iVar8 = pLVar13.Count;
                    if ((iVar18) < (iVar8))
                    {
                        pDVar15 = pLVar13[iVar18];
                        iVar8 = Convert.ToInt32(pDVar15);
                        this_04.Add(iVar8);
                    }
                    else
                    {
                        this_04.Add(0);
                    }
                    iVar18 = (iVar18) + (1);
                }
                pUVar10 = GDCDAPAAKAG["defense_nickname"];
                pSVar16 = Convert.ToString(pUVar10);
                pUVar10 = GDCDAPAAKAG["clear_rank"];
                iVar8 = Convert.ToInt32(pUVar10);
                pUVar10 = GDCDAPAAKAG["winner_user_id"];
                iVar17 = Convert.ToInt64(pUVar10);
                if ((GDCDAPAAKAG) != (null))
                {
                    pUVar10 = GDCDAPAAKAG["insert_time"];
                    iVar9 = Convert.ToInt32(pUVar10);
                    __return_storage_ptr__.mOffense_char_list = this_05;
                    __return_storage_ptr__.mSeason_id = iVar2;
                    __return_storage_ptr__.mDefense_char_level_list = this_03;
                    __return_storage_ptr__.mDefense_char_costume_list = this_04;
                    __return_storage_ptr__.mDefense_nickname = pSVar16;
                    __return_storage_ptr__.mClear_rank = (BattleRank)iVar8;
                    __return_storage_ptr__.mDay = iVar3;
                    __return_storage_ptr__.mWinner_user_id = iVar17;
                    __return_storage_ptr__.mInsert_time = iVar9;
                    __return_storage_ptr__.mOffense_guild_uid = iVar4;
                    __return_storage_ptr__.mOffense_user_id = iVar11;
                    __return_storage_ptr__.mOffense_nickname = pSVar12;
                    __return_storage_ptr__.mOffense_gain_guild_coin = iVar5;
                    __return_storage_ptr__.mOffense_char_level_list = this_00;
                    __return_storage_ptr__.mOffense_char_costume_list = this_01;
                    __return_storage_ptr__.mDefense_guild_uid = iVar6;
                    __return_storage_ptr__.mDefense_gain_guild_coin = iVar7;
                    __return_storage_ptr__.mDefense_user_id = iVar14;
                    __return_storage_ptr__.mDefense_char_list = this_02;
                    return __return_storage_ptr__;
                }
            }
            iVar6 = pLVar13.Count;
            if ((iVar18) < (iVar6))
            {
                pDVar15 = pLVar13[iVar18];
                if ((pDVar15) == (null))
                {
                    this_01.Add(0);
                    iVar18 = (iVar18) + (1);
                    continue;
                }
                pDVar15 = pLVar13[iVar18];
                iVar6 = Convert.ToInt32(pDVar15);
                this_01.Add(iVar6);
            }
            else
            {
                this_01.Add(0);
            }
            iVar18 = (iVar18) + (1);
        } while (true);
    }

    public static GuildBattleGuardianMatchResultObj ParseGuildBattleGuardianMatchResultObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        GuildBattleGuardianMatchResultObj __return_storage_ptr__ = new();
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        string pSVar11;
        List<int> this_02;
        List<object> pLVar12;
        List<int> this_00;
        List<int> this_01;
        object pDVar13;
        int iVar14;

        pUVar10 = GDCDAPAAKAG["season_id"];
        iVar2 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["day"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["guild_uid"];
        iVar4 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["defense_guild_uid"];
        iVar5 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["user_id"];
        iVar6 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["nickname"];
        pSVar11 = Convert.ToString(pUVar10);
        this_02 = new();
        pLVar12 = GDCDAPAAKAG["char_list"] as List<object>;
        iVar14 = 0;
        while (true)
        {
            iVar7 = pLVar12.Count;
            if ((iVar7) <= (iVar14))
            {
                break;
            }
            pDVar13 = pLVar12[iVar14];
            iVar7 = Convert.ToInt32(pDVar13);
            this_02.Add(iVar7);
            iVar14 = (iVar14) + (1);
        }
        this_00 = new();
        pLVar12 = GDCDAPAAKAG["char_level_list"] as List<object>;
        iVar14 = 0;
        while (true)
        {
            iVar7 = pLVar12.Count;
            if ((iVar7) <= (iVar14))
            {
                break;
            }
            pDVar13 = pLVar12[iVar14];
            iVar7 = Convert.ToInt32(pDVar13);
            this_00.Add(iVar7);
            iVar14 = (iVar14) + (1);
        }
        this_01 = new();
        pLVar12 = GDCDAPAAKAG["costume_list"] as List<object>;
        iVar14 = 0;
        do
        {
            iVar7 = this_02.Count;
            if ((iVar7) <= (iVar14))
            {
                pUVar10 = GDCDAPAAKAG["stage_id"];
                iVar7 = Convert.ToInt32(pUVar10);
                if ((GDCDAPAAKAG) != (null))
                {
                    pUVar10 = GDCDAPAAKAG["attack_score"];
                    iVar8 = Convert.ToInt32(pUVar10);
                    if ((GDCDAPAAKAG) != (null))
                    {
                        pUVar10 = GDCDAPAAKAG["insert_time"];
                        iVar9 = Convert.ToInt32(pUVar10);
                        __return_storage_ptr__.mChar_level_list = this_00;
                        __return_storage_ptr__.mChar_costume_list = this_01;
                        __return_storage_ptr__.mSeason_id = iVar2;
                        __return_storage_ptr__.mStage_id = iVar7;
                        __return_storage_ptr__.mAttack_score = iVar8;
                        __return_storage_ptr__.mDay = iVar3;
                        __return_storage_ptr__.mInsert_time = iVar9;
                        __return_storage_ptr__.mGuild_uid = iVar4;
                        __return_storage_ptr__.mDefense_guild_uid = iVar5;
                        __return_storage_ptr__.mUser_id = iVar6;
                        __return_storage_ptr__.mNickname = pSVar11;
                        __return_storage_ptr__.mChar_list = this_02;
                        return __return_storage_ptr__;
                    }
                }
            }
            iVar7 = pLVar12.Count;
            if ((iVar14) < (iVar7))
            {
                pDVar13 = pLVar12[iVar14];
                iVar7 = Convert.ToInt32(pDVar13);
            }
            else
            {
                iVar7 = 0;
            }
            this_01.Add(iVar7);
            iVar14 = (iVar14) + (1);
        } while (true);
    }

    public static GuildBattleRankingObj ParseGuildBattleRankingObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        object pUVar9;
        string pSVar10;
        GuildBattleRankingObj __return_storage_ptr__ = new();

        pUVar9 = GDCDAPAAKAG["rank"];
        iVar1 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["grade"];
        iVar2 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["name"];
        pSVar10 = Convert.ToString(pUVar9);
        pUVar9 = GDCDAPAAKAG["point"];
        iVar3 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["delta_grade"];
        iVar4 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["mark_1"];
        iVar5 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["mark_2"];
        iVar6 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["mark_3"];
        iVar7 = Convert.ToInt32(pUVar9);
        pUVar9 = GDCDAPAAKAG["mark_4"];
        iVar8 = Convert.ToInt32(pUVar9);
        __return_storage_ptr__.mRank = iVar1;
        __return_storage_ptr__.mGrade = iVar2;
        __return_storage_ptr__.mName = pSVar10;
        __return_storage_ptr__.mPoint = iVar3;
        __return_storage_ptr__.mDelta_grade = iVar4;
        __return_storage_ptr__.mGuildEmblemObj.mSymbol = iVar7;
        __return_storage_ptr__.mGuildEmblemObj.mSymbolColor = iVar8;
        __return_storage_ptr__.mGuildEmblemObj.mFrame = iVar5;
        __return_storage_ptr__.mGuildEmblemObj.mFrameColor = iVar6;
        return __return_storage_ptr__;
    }

    public static GuildBattleLogObj ParseGuildBattleLogObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        object pUVar8;
        string pSVar9;
        GuildBattleLogObj __return_storage_ptr__ = new();

        pUVar8 = GDCDAPAAKAG["result"];
        iVar2 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["opponent_guild_name"];
        pSVar9 = Convert.ToString(pUVar8);
        pUVar8 = GDCDAPAAKAG["win_by_default"];
        bVar1 = Convert.ToBoolean(pUVar8);
        pUVar8 = GDCDAPAAKAG["opponent_guild_mark_1"];
        iVar3 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["opponent_guild_mark_2"];
        iVar4 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["opponent_guild_mark_3"];
        iVar5 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["opponent_guild_mark_4"];
        iVar6 = Convert.ToInt32(pUVar8);
        pUVar8 = GDCDAPAAKAG["delta_point"];
        iVar7 = Convert.ToInt32(pUVar8);
        __return_storage_ptr__.mResult = iVar2;
        __return_storage_ptr__.mOpponent_guild_name = pSVar9;
        __return_storage_ptr__.mGuildEmblemObj.mSymbol = iVar5;
        __return_storage_ptr__.mGuildEmblemObj.mSymbolColor = iVar6;
        __return_storage_ptr__.mGuildEmblemObj.mFrame = iVar3;
        __return_storage_ptr__.mGuildEmblemObj.mFrameColor = iVar4;
        __return_storage_ptr__.mDelta_point = iVar7;
        __return_storage_ptr__.mWin_by_default = bVar1;
        return __return_storage_ptr__;
    }

    public static GuildBattleMyLogObj ParseGuildBattleMyLogObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        object pUVar10;
        string pSVar11;
        GuildBattleMyLogObj __return_storage_ptr__ = new();

        pUVar10 = GDCDAPAAKAG["season"];
        iVar1 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["daily_reward"];
        iVar2 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["contribution_reward"];
        iVar3 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["attack_success_count"];
        iVar4 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["attack_fail_count"];
        iVar5 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["defend_success_count"];
        iVar6 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["defend_fail_count"];
        iVar7 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["contribution_score"];
        iVar8 = Convert.ToInt32(pUVar10);
        pUVar10 = GDCDAPAAKAG["contribution_percentage"];
        pSVar11 = Convert.ToString(pUVar10);
        pUVar10 = GDCDAPAAKAG["rank"];
        iVar9 = Convert.ToInt32(pUVar10);
        __return_storage_ptr__.mContribution_percentage = pSVar11;
        __return_storage_ptr__.mContribution_reward = iVar3;
        __return_storage_ptr__.mAttack_success_count = iVar4;
        __return_storage_ptr__.mSeason = iVar1;
        __return_storage_ptr__.mAttack_fail_count = iVar5;
        __return_storage_ptr__.mDefend_success_count = iVar6;
        __return_storage_ptr__.mDefend_fail_count = iVar7;
        __return_storage_ptr__.mRank = iVar9;
        __return_storage_ptr__.mDaily_reward = iVar2;
        __return_storage_ptr__.mContribution_score = iVar8;
        return __return_storage_ptr__;
    }

    public static GameDefine.GuildBattleGuardstoneState ParseGuildBattleGuardstoneState(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        object pUVar2;
        GameDefine.GuildBattleGuardstoneState GVar3;

        pUVar2 = GDCDAPAAKAG["opponent_user_id"];
        GVar3.mOpponentUserID = Convert.ToInt64(pUVar2);
        pUVar2 = GDCDAPAAKAG["state"];
        iVar1 = Convert.ToInt32(pUVar2);
        GVar3.mState = iVar1;
        return GVar3;
    }

    public static GuildBattleMatchUserResultObj ParseGuildBattleMatchUserResultObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        object pUVar5;
        string pSVar6;
        GuildBattleMatchUserResultObj __return_storage_ptr__ = new();

        pUVar5 = GDCDAPAAKAG["user_id"];
        iVar1 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["level"];
        iVar2 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["nickname"];
        pSVar6 = Convert.ToString(pUVar5);
        pUVar5 = GDCDAPAAKAG["representative_id"];
        iVar3 = Convert.ToInt32(pUVar5);
        pUVar5 = GDCDAPAAKAG["clear_rank"];
        iVar4 = Convert.ToInt32(pUVar5);
        __return_storage_ptr__.mUser_id = iVar1;
        __return_storage_ptr__.mLevel = iVar2;
        __return_storage_ptr__.mNickname = pSVar6;
        __return_storage_ptr__.mRepresentative_id = iVar3;
        __return_storage_ptr__.mClear_rank = (BattleRank)iVar4;
        return __return_storage_ptr__;
    }

    public static GameDefine.DayDungeonMissionObj ParseDayDungeonMissionObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar1;
        int iVar2;
        object pUVar3;
        GameDefine.DayDungeonMissionObj GVar4;

        pUVar3 = GDCDAPAAKAG["count"];
        GVar4.mCount = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["reward_id"];
        iVar1 = Convert.ToInt32(pUVar3);
        pUVar3 = GDCDAPAAKAG["update_time"];
        iVar2 = Convert.ToInt32(pUVar3);
        GVar4.mReward_id = iVar1;
        GVar4.mUpdate_time = iVar2;
        return GVar4;
    }

    public static List<ExpeditionObj> ParseExpeditionList(Dictionary<string, object> GDCDAPAAKAG)
    {
        int iVar2;
        List<ExpeditionObj> this_01;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD;
        int index;
        ExpeditionObj auStack_c8;

        auStack_c8 = new();
        this_01 = new();
        this_00 = GDCDAPAAKAG["expedition_list"] as List<object>;
        if ((this_00) != (null))
        {
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                LKOBEGMOCCD = this_00[index] as Dictionary<string, object>;
                auStack_c8 = ServerObjectParser.ParseExpeditionObj(LKOBEGMOCCD);
                this_01.Add(auStack_c8);
                index = (index) + (1);
            }
        }
        return this_01;
    }

    public static ExpeditionObj ParseExpeditionObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        ExpeditionObj __return_storage_ptr__ = new();
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        object pUVar7;
        long iVar8;
        List<int> this_01;
        List<object> this_00;
        object value;
        long iVar9;
        long iVar10;
        int index;

        pUVar7 = LKOBEGMOCCD["user_id"];
        iVar8 = Convert.ToInt64(pUVar7);
        pUVar7 = LKOBEGMOCCD["slot_num"];
        iVar2 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["stage_id"];
        iVar3 = Convert.ToInt32(pUVar7);
        this_01 = new();
        this_00 = LKOBEGMOCCD["char_uid_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (index))
            {
                break;
            }
            value = this_00[index];
            iVar4 = Convert.ToInt32(value);
            this_01.Add(iVar4);
            index = (index) + (1);
        }
        pUVar7 = LKOBEGMOCCD["battle_count"];
        iVar4 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["victory_probability"];
        iVar5 = Convert.ToInt32(pUVar7);
        pUVar7 = LKOBEGMOCCD["state"];
        iVar6 = Convert.ToInt32(pUVar7);
        if ((LKOBEGMOCCD) != (null))
        {
            pUVar7 = LKOBEGMOCCD["start_time"];
            iVar9 = Convert.ToInt64(pUVar7);
            if ((LKOBEGMOCCD) != (null))
            {
                pUVar7 = LKOBEGMOCCD["finish_time"];
                iVar10 = Convert.ToInt64(pUVar7);
                __return_storage_ptr__.mCharUIDList = this_01;
                __return_storage_ptr__.mBattleCount = iVar4;
                __return_storage_ptr__.mVictoryProbability = iVar5;
                __return_storage_ptr__.mState = (eEXPEDITION_STATE)iVar6;
                __return_storage_ptr__.mUserID = iVar8;
                __return_storage_ptr__.mStartTime = iVar9;
                __return_storage_ptr__.mFinishTime = iVar10;
                __return_storage_ptr__.mSlotNum = iVar2;
                __return_storage_ptr__.mStageID = iVar3;
                return __return_storage_ptr__;
            }
        }
        return __return_storage_ptr__;
    }

    public static Dictionary<int, List<int>> CharGroupIDDirectionSetting(Dictionary<string, object> DKKDMENOGNE)
    {
        bool bVar2;
        int iVar3;
        Dictionary<int, List<int>> this_03;
        List<object> this_00;
        Dictionary<string, object> LKOBEGMOCCD;
        List<int> this_01;
        List<int> this_02;
        int index;
        int index_00;
        GameDefine.CharCollectionRangeObj GVar4;

        this_03 = new();
        bVar2 = DKKDMENOGNE.ContainsKey("char_collection_range_list");
        if (!(bVar2))
        {
            return this_03;
        }
        this_00 = DKKDMENOGNE["char_collection_range_list"] as List<object>;
        index = 0;
        do
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                return this_03;
            }
            LKOBEGMOCCD = this_00[index] as Dictionary<string, object>;
            GVar4 = ServerObjectParser.ParseCharCollectionRangeObj(LKOBEGMOCCD);
            this_02 = GVar4.mCollectionRangeList;
            this_01 = new();
            index_00 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (index_00))
                {
                    break;
                }
                iVar3 = this_02[index_00];
                this_01.Add(iVar3);
                index_00 = (index_00) + (1);
            }
            iVar3 = GVar4.mCharGroupID;
            bVar2 = this_03.ContainsKey(iVar3);
            if (bVar2)
            {
                this_03[iVar3] = this_01;
            }
            else
            {
                this_03.Add(iVar3, this_01);
            }
            index = (index) + (1);
        } while (true);
    }

    public static void UpdateChars(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<object> this_01;
        Dictionary<string, object> DGHADNOFDPD;
        UserInfo this_00;
        int index;
        CharacterObj GStack_120;

        bVar2 = GDCDAPAAKAG.ContainsKey("stage_char_list");
        if (!(bVar2))
        {
            return;
        }
        this_01 = GDCDAPAAKAG["stage_char_list"] as List<object>;
        index = 0;
        do
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            DGHADNOFDPD = this_01[index] as Dictionary<string, object>;
            this_00 = UserInfo.Instance;
            GStack_120 = this_00.UpdateCharacter(DGHADNOFDPD);
            index = (index) + (1);
        } while (true);
    }

    public static DungeonGoodsBuyLogObj DungeonGoodsBuyLogObj(Dictionary<string, object> LKOBEGMOCCD)
    {
        int iVar2;
        object pUVar4;
        object pUVar5;
        int iVar3;
        object value;
        long iVar4;
        DungeonGoodsBuyLogObj GVar5;

        pUVar4 = LKOBEGMOCCD["type"];
        iVar2 = Convert.ToInt32(pUVar4);
        pUVar5 = LKOBEGMOCCD["try_count"];
        iVar3 = Convert.ToInt32(pUVar5);
        value = LKOBEGMOCCD["update_time"];
        iVar4 = Convert.ToInt64(value);
        GVar5.mUpdateTime = iVar4;
        GVar5.mGoodsType = (EGAME_GOODS_TYPE)iVar2;
        GVar5.mTryCount = iVar3;
        return GVar5;
    }

    public static List<List<BattleDeckObj>> ParsDeckGroupListObj(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        List<List<BattleDeckObj>> this_03;
        object pUVar4;
        List<object> this_00;
        List<BattleDeckObj> this_01;
        List<object> this_02;
        Dictionary<string, object> GDCDAPAAKAG_00;
        int index;
        int index_00;
        BattleDeckObj auStack_98;
        BattleDeckObj auStack_80;

        this_03 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("deck_list");
        if (bVar2)
        {
            pUVar4 = GDCDAPAAKAG["deck_list"];
            if ((pUVar4) != (null))
            {
                this_00 = GDCDAPAAKAG["deck_list"] as List<object>;
                if ((this_00) != (null))
                {
                    index = 0;
                    while (true)
                    {
                        iVar3 = this_00.Count;
                        if ((iVar3) <= (index))
                        {
                            break;
                        }
                        this_01 = new();
                        this_02 = this_00[index] as List<object>;
                        index_00 = 0;
                        while (true)
                        {
                            iVar3 = this_02.Count;
                            if ((iVar3) <= (index_00))
                            {
                                break;
                            }
                            GDCDAPAAKAG_00 = this_02[index_00] as Dictionary<string, object>;
                            auStack_98 = ServerObjectParser.ParseBattleDeckObj(GDCDAPAAKAG_00);
                            auStack_80 = auStack_98;
                            this_01.Add(auStack_80);
                            index_00 = (index_00) + (1);
                        }
                        this_03.Add(this_01);
                        index = (index) + (1);
                    }
                }
            }
        }
        return this_03;
    }
}