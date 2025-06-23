using static GameDefine;
using static UPResourceManager;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Text;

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
        bool bVar5;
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
                    iVar4 = Convert.ToInt32(pDVar10);
                    pGVar8[uVar5] = (EEQUIPMENT_STAT_TYPE)iVar4;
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
                    iVar4 = Convert.ToInt32(pDVar10);
                    pIVar9[uVar5] = iVar4;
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
        fVar4 = float.Parse(s);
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
                __return_storage_ptr__.mCharObj = GStack_2a8;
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
    }


}