using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static WorldBossManager;

[CanBack]
public class UI_Popup_Reward_Worldboss_Season_End : BaseSubUI
{
    public override void Awake()
    {
        base.Awake();
        this.InitGrade();
        this.InitReward();
        this.InitRecord();
        this.InitDamage();
        this.InitButton();
        return;
    }

    public void InitButton()
    {
        Transform pTVar1;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.LOOBBJGDEEF.Find("Background/UI_Popup_Reward_Guild_Battle_Season_End_Btn_Ok");
        var pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Worldboss_Season_End);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Label_Text");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("worldboss054");
        pUVar3.text = pSVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/UI_Popup_Reward_Guild_Battle_Season_End_Btn_Ok/Label_Ok");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        return;
    }

    public void InitDamage()
    {
        int iVar1;
        WorldBossManager this_00;
        Transform pTVar2;
        UILabel pUVar3;
        UILabel this_01;
        UILabel this_02;
        TableManager pTVar4;
        string pSVar5;
        string pSVar7;
        UILabel this_03;
        int index;

        this_00 = WorldBossManager.Instance;
        var auStack_e0 = this_00.mWorldBossMain;
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit01/Label_Num");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit02/Label_Num");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit03/Label_Num");
        this_02 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("worldboss052");
        pSVar7 = UtilityClass.StrFormat_1(pSVar5, 0, "-");
        pUVar3.text = pSVar7;
        pSVar7 = pUVar3.text;
        this_01.text = pSVar7;
        pSVar7 = pUVar3.text;
        this_02.text = pSVar7;
        index = 0;
        do
        {
            iVar1 = auStack_e0.mSeason_result.mBoss_rank_list.Count;
            if ((iVar1) <= (index))
            {
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Label_Stats");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("worldboss053");
                pUVar3.text = pSVar5;
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit01/Label_Daily_Reward");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("435");
                pUVar3.text = pSVar5;
                if ((this.LOOBBJGDEEF) != (null))
                {
                    pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit02/Label_Reward");
                    pUVar3 = pTVar2.GetComponent<UILabel>();
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("436");
                    pUVar3.text = pSVar5;
                    if ((this.LOOBBJGDEEF) != (null))
                    {
                        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Damage/Group_List/Lsit03/Label_Attack");
                        pUVar3 = pTVar2.GetComponent<UILabel>();
                        pTVar4 = TableManager.Instance;
                        if ((pTVar4) != (null))
                        {
                            pSVar5 = pTVar4.GetDescription("437");
                            if ((pUVar3) != (null))
                            {
                                pUVar3.text = pSVar5;
                                return;
                            }
                        }
                    }
                }
            }
            var auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
            if ((auStack_e0_00.mBoss_id) == (0x15f9a))
            {
                auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                if ((auStack_e0_00.mBest_damage) < (1))
                {
                    auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                    if ((auStack_e0_00.mBoss_id) == (0x15fa4))
                    {
                        auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        if ((0) < (auStack_e0_00.mBest_damage))
                        {
                            auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                            var iStack_e4_00 = auStack_e0_00.mBest_damage;
                            var WStack_100_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                            var iStack_104_00 = WStack_100_00.mRank;
                            pSVar7 = UtilityClass.StrFormat_1(pSVar5, iStack_e4_00, iStack_104_00);
                            this_03 = this_01;
                            this_03.text = pSVar7;
                            index = index + 1;
                            continue;
                        }
                    }
                    auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                    if ((auStack_e0_00.mBoss_id) == (0x15fae))
                    {
                        auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        if ((0) < (auStack_e0_00.mBest_damage))
                        {
                            auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                            var iStack_e4_00 = auStack_e0_00.mBest_damage;
                            var WStack_100_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                            var iStack_104_00 = WStack_100_00.mRank;
                            pSVar7 = UtilityClass.StrFormat_1(pSVar5, iStack_e4_00, iStack_104_00);
                            this_03 = this_02;
                            this_03.text = pSVar7;
                            index = index + 1;
                            continue;
                        }
                    }
                    index = index + 1;
                    continue;
                }
                auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                var iStack_e4 = auStack_e0_00.mBest_damage;
                var WStack_100 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                var iStack_104 = WStack_100.mRank;
                pSVar7 = UtilityClass.StrFormat_1(pSVar5, iStack_e4, iStack_104);
                this_03 = pUVar3;
                this_03.text = pSVar7;
            }
            else
            {
                auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                if ((auStack_e0_00.mBoss_id) == (0x15fa4))
                {
                    auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                    if ((0) < (auStack_e0_00.mBest_damage))
                    {
                        auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        var iStack_e4 = auStack_e0_00.mBest_damage;
                        var WStack_100 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        var iStack_104 = WStack_100.mRank;
                        pSVar7 = UtilityClass.StrFormat_1(pSVar5, iStack_e4, iStack_104);
                        this_03 = this_01;
                        this_03.text = pSVar7;
                        index = index + 1;
                        continue;
                    }
                }
                auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                if ((auStack_e0_00.mBoss_id) == (0x15fae))
                {
                    auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                    if ((0) < (auStack_e0_00.mBest_damage))
                    {
                        auStack_e0_00 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        var iStack_e4 = auStack_e0_00.mBest_damage;
                        var WStack_100 = auStack_e0.mSeason_result.mBoss_rank_list[index];
                        var iStack_104 = WStack_100.mRank;
                        pSVar7 = UtilityClass.StrFormat_1(pSVar5, iStack_e4, iStack_104);
                        this_03 = this_02;
                        this_03.text = pSVar7;
                        index = index + 1;
                        continue;
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void InitGrade()
    {
        Transform pTVar1;
        UISprite AFGHGGHIJIN;
        UILabel pUVar2;
        WorldBossManager this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        WorldBossMain WStack_c0;

        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Grade/Icon");
        AFGHGGHIJIN = pTVar1.GetComponent<UISprite>();
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Label_Class");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = WorldBossManager.Instance;
        WStack_c0 = this_00.mWorldBossMain;
        UIUtilityClass.SetWorldBossGrade_Season(AFGHGGHIJIN, pUVar2, WStack_c0.mSeason_result.mSeason_rank.mSeason_damage);
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Label_Result");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("worldboss049");
        pUVar2.text = LNENGBAHBKI;
        return;
    }

    public void InitRecord()
    {
        int iVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UILabel pUVar4;
        WorldBossManager pWVar5;
        UILabel this_00;
        TableManager pTVar6;
        string pSVar7;
        int index;
        RewardItemObj GVar8;
        RewardItemObj GVar9;
        int iStack_35c;
        WorldBossMain WStack_358;

        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Group_List/Lsit01/Label_Num_Reward1");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Group_List/Lsit01/Label_Num_Reward2");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pWVar5 = WorldBossManager.Instance;
        var auStack_2d8 = pWVar5.mWorldBossMain;
        index = 0;
        do
        {
            iVar1 = auStack_2d8.mSeason_result.mTotal_reward.Count;
            if ((iVar1) <= (index))
            {
                pWVar5 = WorldBossManager.Instance;
                auStack_2d8 = pWVar5.mWorldBossMain;
                var iStack_64 = auStack_2d8.mSeason_result.mSeason_rank.mSeason_damage;
                pWVar5 = WorldBossManager.Instance;
                WStack_358 = pWVar5.mWorldBossMain;
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Group_List/Lsit02/Label_Num");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("worldboss052");
                var IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_64, "N0");
                iStack_35c = WStack_358.mSeason_result.mSeason_rank.mRank;
                pSVar7 = UtilityClass.StrFormat_1(pSVar7, IPJKHGDPJFJ, iStack_35c);
                pUVar3.text = pSVar7;
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Label_Stats");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("guild_result_17");
                pUVar3.text = pSVar7;
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Group_List/Lsit01/Label_Daily_Reward");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("worldboss050");
                pUVar3.text = pSVar7;
                pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season_Stats/Group_List/Lsit02/Label_Reward");
                if ((pTVar2) != (null))
                {
                    pUVar3 = pTVar2.GetComponent<UILabel>();
                    pTVar6 = TableManager.Instance;
                    pSVar7 = pTVar6.GetDescription("worldboss051");
                    if ((pUVar3) != (null))
                    {
                        pUVar3.text = pSVar7;
                        return;
                    }
                }
            }
            GVar8 = auStack_2d8.mSeason_result.mTotal_reward[index];
            GVar9 = auStack_2d8.mSeason_result.mTotal_reward[index];
            if (GVar8.mItemType == EGAME_GOODS_TYPE.MOON_PIECE)
            {
                var auStack_1a0 = GVar9.mReward_item_obj_list[0];
                pSVar7 = Inlined.FUN_024e6208(auStack_1a0.mItemObj.mCount, "N0");
                this_00 = pUVar3;
                this_00.text = pSVar7;
            }
            else if (GVar9.mItemType == EGAME_GOODS_TYPE.ELYON)
            {
                GVar8 = auStack_2d8.mSeason_result.mTotal_reward[index];
                var auStack_1a0 = GVar8.mReward_item_obj_list[0];
                pSVar7 = Inlined.FUN_024e6208(auStack_1a0.mItemObj.mCount, "N0");
                this_00 = pUVar4;
                this_00.text = pSVar7;
            }
            index = (index) + (1);
        } while (true);
    }

    public void InitReward()
    {
        int iVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UILabel this_00;
        UILabel pUVar4;
        WorldBossManager pWVar5;
        UILabel this_01;
        TableManager this_02;
        string pSVar6;
        int iVar7;
        RewardItemObj GVar8;
        RewardItemObj GVar9;

        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season/Bg/Group_Reward1/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season/Bg/Group_Reward2/Label");
        this_00 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season/Bg/Group_Reward2/Label_Green");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pWVar5 = WorldBossManager.Instance;
        var auStack_2d0 = pWVar5.mWorldBossMain;
        iVar7 = 0;
        do
        {
            iVar1 = auStack_2d0.mSeason_result.mSeason_reward.mRank.Count;
            if ((iVar1) <= (iVar7))
            {
                pWVar5 = WorldBossManager.Instance;
                auStack_2d0 = pWVar5.mWorldBossMain;
                iVar7 = 0;
                do
                {
                    iVar1 = auStack_2d0.mSeason_result.mSeason_reward.mGrade.Count;
                    if ((iVar1) <= (iVar7))
                    {
                        pTVar2 = this.LOOBBJGDEEF.Find("Background/Group_Season/Label_Season");
                        if ((pTVar2) != (null))
                        {
                            pUVar3 = pTVar2.GetComponent<UILabel>();
                            this_02 = TableManager.Instance;
                            if ((this_02) != (null))
                            {
                                pSVar6 = this_02.GetDescription("guild_result_12");
                                if ((pUVar3) != (null))
                                {
                                    pUVar3.text = pSVar6;
                                    return;
                                }
                            }
                        }
                    }
                    GVar9 = auStack_2d0.mSeason_result.mSeason_reward.mGrade[iVar7];
                    if (GVar9.mItemType == EGAME_GOODS_TYPE.ELYON)
                    {
                        GVar9 = auStack_2d0.mSeason_result.mSeason_reward.mGrade[iVar7];
                        var auStack_198 = GVar9.mReward_item_obj_list[0];
                        pSVar6 = Inlined.FUN_024e6208(auStack_198.mItemObj.mCount, "N0");
                        this_00.text = pSVar6;
                    }
                    iVar7 = (iVar7) + (1);
                } while (true);
            }
            GVar9 = auStack_2d0.mSeason_result.mSeason_reward.mRank[iVar7];
            GVar8 = auStack_2d0.mSeason_result.mSeason_reward.mRank[iVar7];
            if (GVar9.mItemType == EGAME_GOODS_TYPE.MOON_PIECE)
            {
                var auStack_198 = GVar8.mReward_item_obj_list[0];
                pSVar6 = Inlined.FUN_024e6208(auStack_198.mItemObj.mCount, "N0");
                this_01 = pUVar3;
                this_01.text = pSVar6;
            }
            else if (GVar8.mItemType == EGAME_GOODS_TYPE.ELYON)
            {
                GVar9 = auStack_2d0.mSeason_result.mSeason_reward.mRank[iVar7];
                var auStack_198 = GVar9.mReward_item_obj_list[0];
                var IPJKHGDPJFJ = Inlined.FUN_024e6208(auStack_198.mItemObj.mCount, "N0");
                pSVar6 = UtilityClass.StrFormat("+{0}", IPJKHGDPJFJ);
                this_01 = pUVar4;
                this_01.text = pSVar6;
            }
            iVar7 = (iVar7) + (1);
        } while (true);
    }
}