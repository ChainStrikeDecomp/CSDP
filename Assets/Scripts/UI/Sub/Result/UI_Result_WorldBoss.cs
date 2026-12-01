using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPResourceManager;

[CanBack]
public class UI_Result_WorldBoss : Base_UI_Result
{
    private WaitForSeconds LHEIJMEHAKN;
    private bool EEOBOJLICMO;

    public class Slot : MonoBehaviour
    {
        public void Init(string IBNNNEKJJJF, int EFJNFCBLEFK, long OHHLEPDKMCN, int CEEJKHMKJEO)
        {
            bool value;
            GameDefine.ESTAGE_TYPE GVar2;
            Transform pTVar3;
            UILabel pUVar4;
            GameObject pGVar5;
            UserInfo this_00;
            UISprite this_01;
            string pSVar6;
            GameInfo this_02;
            TableManager this_03;
            string ppSVar7;
            UserInfoObj GStack_120;
            long iStack_58;
            int iStack_44;

            iStack_58 = OHHLEPDKMCN;
            iStack_44 = EFJNFCBLEFK;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label_Name");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pUVar4.text = IBNNNEKJJJF;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Me");
            pGVar5 = pTVar3.gameObject;
            this_00 = UserInfo.Instance;
            GStack_120 = this_00.UserInfoObj;
            value = GStack_120.mGameNickName == IBNNNEKJJJF;
            pGVar5.SetActive(value);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Grade/Icon_Num");
            this_01 = pTVar3.GetComponent<UISprite>();
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Grade/Label_Num");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            if ((iStack_44) == (3))
            {
                ppSVar7 = "ui_guild_rank_icon03";
            }
            else if (iStack_44 == 2)
            {
                ppSVar7 = "ui_guild_rank_icon02";
            }
            else
            {
                if ((iStack_44) != (1))
                {
                    pGVar5 = this_01.gameObject;
                    pGVar5.SetActive(false);
                    pSVar6 = Inlined.FUN_024e61d4(iStack_44);
                    pUVar4.text = pSVar6;
                    goto LAB_01f97420;
                }
                ppSVar7 = "ui_guild_rank_icon01";
            }
            this_01.spriteName = ppSVar7;
            pGVar5 = pUVar4.gameObject;
            pGVar5.SetActive(false);
        LAB_01f97420:
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label_Score/Label_Num");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pSVar6 = Inlined.FUN_024e6d34(iStack_58, "N0");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label_Score");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this_02 = GameInfo.Instance;
            GVar2 = this_02.GetStageType();
            if (GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                this_03 = TableManager.Instance;
                ppSVar7 = "worldboss_attack_0010";
            }
            else
            {
                if ((CEEJKHMKJEO) == (7))
                {
                    this_03 = TableManager.Instance;
                    ppSVar7 = "worldboss004";
                }
                else
                {
                    this_03 = TableManager.Instance;
                    ppSVar7 = "worldboss018";
                }
            }
            pSVar6 = this_03.GetDescription(ppSVar7);
            pUVar4.text = pSVar6;
            return;
        }
    }

    public struct Data
    {
        public string mName;
        public int mRank;
        public long mBest_damage;
    }

    public new void Awake()
    {
        Transform pTVar1;
        UIScrollView this_00;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Root/Group_List/Scroll View");
        this_00 = pTVar1.GetComponent<UIScrollView>();
        this_00.ResetPosition();
        return;
    }


    public void Init(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        UIManager pUVar3;
        IEnumerator routine;
        Transform pTVar4;
        GameInfo this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameObject pGVar5;
        WorldBossAttackManager pAVar6;

        SoundHelper.StopAll();
        pUVar3 = UIManager.Instance;
        bVar1 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        if (bVar1)
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
        }
        SoundHelper.Play("bg_battle_win", 0.0f);
        this.SetButtons();
        this.SetChars();
        this.SetReward(GDCDAPAAKAG);
        this.SetRank(GDCDAPAAKAG);
        this.SetInfo(GDCDAPAAKAG);
        routine = this.StartEffect();
        this.StartCoroutine(routine);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Root/Group_WorldBoss_Score/Label_Info");
        bVar1 = pTVar4 != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = GameInfo.Instance;
        GVar2 = this_00.GetStageType();
        if (GVar2 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = pTVar4.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("worldboss_attack_0029");
            this_01.text = LNENGBAHBKI;
            pGVar5 = pTVar4.gameObject;
            pAVar6 = WorldBossAttackManager.Instance;
            pGVar5.SetActive(pAVar6.mSynchronizationMessage);
            pGVar5 = pTVar4.gameObject;
            bVar1 = true;
        }
        else
        {
            pGVar5 = pTVar4.gameObject;
            bVar1 = false;
        }
        pGVar5.SetActive(bVar1);
        return;
    }

    public void SetInfo(Dictionary<string, object> KPKFOPLHEJN)
    {
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo this_00;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject pGVar8;
        UISprite pUVar9;
        BattlePartyManager this_01;
        int iStack_54;
        long iStack_48;

        iStack_48 = 0;
        iStack_54 = 0;
        this_00 = GameInfo.Instance;
        GVar2 = this_00.GetStageType();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Damage");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        if (GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("guild_battle_05");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Total/Label_TotalDamage");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("worldboss_attack_0026");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Total");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            var pUVar7 = KPKFOPLHEJN["damage"];
            iStack_48 = Convert.ToInt64(pUVar7);
            pSVar6 = Inlined.FUN_024e6d34(iStack_48, "N0");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score");
            pGVar8 = pTVar3.gameObject;
            pGVar8.SetActive(false);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score02");
            pGVar8 = pTVar3.gameObject;
            pGVar8.SetActive(true);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score02");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pUVar7 = KPKFOPLHEJN["last_damage"];
            iStack_48 = Convert.ToInt64(pUVar7);
            pSVar6 = Inlined.FUN_024e6d34(iStack_48, "N0");
            pUVar4.text = pSVar6;
        }
        else
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("guild_battle_05");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Total/Label_TotalDamage");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("guild_battle_05");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score/Grade");
            pUVar9 = pTVar3.GetComponent<UISprite>();
            UIUtilityClass.SetWorldBossGrade_Boss(pUVar9, null, 0);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Total");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            var pUVar7 = KPKFOPLHEJN["season_damage"];
            iStack_48 = Convert.ToInt64(pUVar7);
            pSVar6 = Inlined.FUN_024e6d34(iStack_48, "N0");
            pUVar4.text = pSVar6;
            this_01 = BattlePartyManager.Instance;
            iStack_54 = this_01.GetGuildBossAccrueDamage();
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pSVar6 = Inlined.FUN_024e6208(iStack_54, "N0");
            pUVar4.text = pSVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Root/Group_WorldBoss_Score/Label_Score/Grade");
            pUVar9 = pTVar3.GetComponent<UISprite>();
            UIUtilityClass.SetWorldBossGrade_Boss(pUVar9, null, iStack_54);
        }
        return;
    }

    public void SetRank(Dictionary<string, object> KPKFOPLHEJN)
    {
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        int iVar5;
        GameInfo pGVar6;
        Transform pTVar7;
        UILabel this_00;
        TableManager this_01;
        string pSVar8;
        GameObject pGVar9;
        Slot original;
        List<Data> this_03;
        List<object> this_04;
        Dictionary<string, object> pDVar10;
        long iVar12;
        Slot pUVar13;
        Transform pTVar14;
        string ppSVar15;
        int iVar17;
        Vector3 VVar20;
        Data UStack_c8;
        Data UStack_b0;

        pGVar6 = GameInfo.Instance;
        GVar3 = pGVar6.GetStageType();
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Root/Group_List/Back/Bar/Label_TotalDamage");
        this_00 = pTVar7.GetComponent<UILabel>();
        if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = TableManager.Instance;
            ppSVar15 = "worldboss_attack_0027";
        }
        else
        {
            this_01 = TableManager.Instance;
            ppSVar15 = "worldboss023";
        }
        pSVar8 = this_01.GetDescription(ppSVar15);
        this_00.text = pSVar8;
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Root/Group_List/Scroll View/Grid");
        var this_02 = pTVar7.GetComponent<UIGrid>();
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Root/Group_List/Scroll View/Bar00");
        pGVar9 = pTVar7.gameObject;
        original = pGVar9.AddComponent<Slot>();
        this_03 = new();
        this_04 = KPKFOPLHEJN["damage_rank"] as List<object>;
        pGVar6 = GameInfo.Instance;
        GVar3 = pGVar6.GetStageType();
        if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            iVar17 = 0;
            while (true)
            {
                iVar4 = this_04.Count;
                if ((iVar4) <= (iVar17))
                {
                    break;
                }
                pDVar10 = this_04[iVar17] as Dictionary<string, object>;
                var pUVar11 = pDVar10["nickname"];
                pSVar8 = Convert.ToString(pUVar11);
                pUVar11 = pDVar10["index"];
                iVar4 = Convert.ToInt32(pUVar11);
                pUVar11 = pDVar10["score"];
                iVar12 = Convert.ToInt64(pUVar11);
                this_03.Add(new()
                {
                    mName = pSVar8,
                    mRank = iVar4,
                    mBest_damage = iVar12
                });
                iVar17 = (iVar17) + (1);
            }
            this_03.Sort((Data LGMPNDOONNL, Data OAFDACCHLCL) =>
            {
                int iVar1;
                iVar1 = Inlined.FUN_024e6118(LGMPNDOONNL.mRank, OAFDACCHLCL.mRank);
                return iVar1;
            });
            iVar17 = 0;
            while (true)
            {
                iVar4 = this_03.Count;
                if ((iVar4) <= (iVar17))
                {
                    break;
                }
                pUVar13 = Instantiate<Slot>(original);
                pTVar7 = pUVar13.transform;
                pTVar14 = this_02.transform;
                pTVar7.parent = pTVar14;
                pTVar7 = pUVar13.transform;
                VVar20 = Vector3.one;
                pTVar7.localScale = VVar20;
                var auStack_98 = this_03[iVar17];
                pSVar8 = auStack_98.mName;
                UStack_b0 = this_03[iVar17];
                iVar4 = UStack_b0.mRank;
                UStack_c8 = this_03[iVar17];
                pUVar13.Init(pSVar8, iVar4, UStack_c8.mBest_damage, 1);
                iVar17 = (iVar17) + (1);
            }
        }
        else
        {
            iVar17 = 0;
            while (true)
            {
                iVar4 = this_04.Count;
                if ((iVar4) <= (iVar17))
                {
                    break;
                }
                pDVar10 = this_04[iVar17] as Dictionary<string, object>;
                var pUVar11 = pDVar10["nickname"];
                pSVar8 = Convert.ToString(pUVar11);
                pUVar11 = pDVar10["rank"];
                iVar4 = Convert.ToInt32(pUVar11);
                pUVar11 = pDVar10["damage"];
                iVar12 = Convert.ToInt64(pUVar11);
                this_03.Add(new()
                {
                    mName = pSVar8,
                    mRank = iVar4,
                    mBest_damage = iVar12
                });
                iVar17 = (iVar17) + (1);
            }
            this_03.Sort((Data LGMPNDOONNL, Data OAFDACCHLCL) =>
            {
                int iVar1;
                iVar1 = Inlined.FUN_024e6118(LGMPNDOONNL.mRank, OAFDACCHLCL.mRank);
                return iVar1;
            });
            var pUVar11_00 = KPKFOPLHEJN["open_day"];
            iVar4 = Convert.ToInt32(pUVar11_00);
            iVar17 = 0;
            while (true)
            {
                iVar5 = this_03.Count;
                if ((iVar5) <= (iVar17))
                {
                    break;
                }
                pUVar13 = Instantiate<Slot>(original);
                pTVar7 = pUVar13.transform;
                pTVar14 = this_02.transform;
                pTVar7.parent = pTVar14;
                pTVar7 = pUVar13.transform;
                VVar20 = Vector3.one;
                pTVar7.localScale = VVar20;
                var auStack_98 = this_03[iVar17];
                pSVar8 = auStack_98.mName;
                UStack_b0 = this_03[iVar17];
                iVar5 = UStack_b0.mRank;
                UStack_c8 = this_03[iVar17];
                pUVar13.Init(pSVar8, iVar5, UStack_c8.mBest_damage, iVar4);
                iVar17 = (iVar17) + (1);
            }
        }
        pGVar9 = original.gameObject;
        pGVar9.SetActive(false);
        pTVar7 = this_02.transform;
        pTVar7 = pTVar7.parent;
        var this_05 = pTVar7.GetComponent<UIScrollView>();
        iVar4 = this_03.Count;
        this_05.enabled = (2) < (iVar4);
        if ((this_02) != (null))
        {
            this_02.Reposition();
            return;
        }
    }

    public void SetReward(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar4;
        bool bVar5;
        GameDefine.ESTAGE_TYPE GVar6;
        int iVar7;
        GameInfo pGVar8;
        Transform pTVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        List<object> this_00;
        List<RewardItemObj> this_01;
        object pDVar13;
        Dictionary<string, object> GDCDAPAAKAG;
        UISprite this_02;
        char[] separator;
        string[] pSVar15;
        GameObject this_03;
        UserInfo this_04;
        string ppSVar16;
        int iVar17;
        int index;
        RewardItemObj GVar18;
        CharacterObj GStack_678;
        CharacterTableStr GStack_310;
        RewardItemObj.Item GStack_258;
        CharacterTableStr GStack_120;

        int uStack_68_0 = 0;
        int uStack_68_4 = 0;

        pGVar8 = GameInfo.Instance;
        GVar6 = pGVar8.GetStageType();
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Root/Reward/Label_Reward");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        if (GVar6 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            pTVar11 = TableManager.Instance;
            ppSVar16 = "worldboss_attack_0028";
        }
        else
        {
            pTVar11 = TableManager.Instance;
            ppSVar16 = "worldboss034";
        }
        pSVar12 = pTVar11.GetDescription(ppSVar16);
        pUVar10.text = pSVar12;
        bVar5 = KPKFOPLHEJN.ContainsKey("reward_item_list");
        if (bVar5)
        {
            this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
            if ((this_00) != (null))
            {
                this_01 = new();
                iVar7 = this_00.Count;
                if ((0) < (iVar7))
                {
                    iVar17 = 0;
                    do
                    {
                        pDVar13 = this_00[iVar17];
                        if ((pDVar13) != (null))
                        {
                            GDCDAPAAKAG = this_00[iVar17] as Dictionary<string, object>;
                            GVar18 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                            this_01.Add(GVar18);
                        }
                        iVar17 = (iVar17) + (1);
                        iVar7 = this_00.Count;
                    } while ((iVar17) < (iVar7));
                }
                iVar7 = this_01.Count;
                if ((0) < (iVar7))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        iVar7 = this_01.Count;
                        if ((iVar7) <= (iVar17))
                        {
                            break;
                        }
                        pGVar8 = GameInfo.Instance;
                        GVar6 = pGVar8.GetStageType();
                        if (GVar6 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                        {
                            pTVar9 = this.transform;
                            pTVar9 = pTVar9.Find("Root/Reward/Label_Score/Sprite");
                            this_02 = pTVar9.GetComponent<UISprite>();
                            GVar18 = this_01[iVar17];
                            if (GVar18.mItemType == EGAME_GOODS_TYPE.CHAR)
                            {
                                pTVar11 = TableManager.Instance;
                                GVar18 = this_01[iVar17];
                                GStack_258 = GVar18.mReward_item_obj_list[0];
                                GStack_310 = pTVar11.GetCharacterTable(GStack_258.mCharObj.mID);
                                GStack_120 = GStack_310;
                                CharRscTableStr auStack_398 = new();
                                Inlined.FUN_01a25648(ref auStack_398, GStack_120, new());
                                pSVar12 = auStack_398.mPortraitSprite;
                                separator = new Char[1];
                                separator[0] = '#';
                                pSVar15 = pSVar12.Split(separator);
                                this_02.atlas = UIUtilityClass.LoadAtlas(pSVar15[0]);
                                this_02.spriteName = pSVar15[1];
                                uStack_68_0 = 1;
                                pTVar9 = this_02.transform;
                                pTVar9 = pTVar9.Find("Group_Fx");
                                this_03 = pTVar9.gameObject;
                                this_03.SetActive(true);
                                this_04 = UserInfo.Instance;
                                GVar18 = this_01[iVar17];
                                var auStack_4f8 = GVar18.mReward_item_obj_list[0];
                                var aGStack_5b8 = auStack_4f8;
                                GStack_678 = aGStack_5b8.mCharObj;
                                this_04.AddNewChar(GStack_678);
                            }
                            else
                            {
                                pTVar11 = TableManager.Instance;
                                GVar18 = this_01[iVar17];
                                var auStack_4f8 = pTVar11.GetGoodsTable(GVar18.mItemType);
                                iVar7 = auStack_4f8.mResourceID;
                                pTVar11 = TableManager.Instance;
                                var aGStack_5b8 = pTVar11.GetCommonRscInfo(iVar7);
                                this_02.atlas = UIUtilityClass.LoadAtlas(aGStack_5b8.mRsc1);
                                this_02.spriteName = aGStack_5b8.mRsc1_Sprite;
                                GVar18 = this_01[iVar17];
                                GStack_258 = GVar18.mReward_item_obj_list[0];
                                uStack_68_0 = GStack_258.mItemObj.mCount;
                            }
                        }
                        else
                        {
                            GVar18 = this_01[iVar17];
                            if (GVar18.mItemType == EGAME_GOODS_TYPE.MOON_PIECE)
                            {
                                index = 0;
                                while (true)
                                {
                                    GVar18 = this_01[iVar17];
                                    iVar7 = GVar18.mReward_item_obj_list.Count;
                                    iVar4 = uStack_68_4;
                                    if ((iVar7) <= (index))
                                    {
                                        break;
                                    }
                                    GVar18 = this_01[iVar17];
                                    GStack_258 = GVar18.mReward_item_obj_list[index];
                                    index = (index) + (1);
                                    uStack_68_4 = (iVar4) + (GStack_258.mItemObj.mCount);
                                }
                            }
                        }
                        iVar17 = (iVar17) + (1);
                    }
                }
            }
        }
        pGVar8 = GameInfo.Instance;
        GVar6 = pGVar8.GetStageType();
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Root/Reward/Label_Score");
        if ((pTVar9) != (null))
        {
            pUVar10 = pTVar9.GetComponent<UILabel>();
            int lVar3 = 0;
            if (GVar6 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                lVar3 = uStack_68_0;
            }
            else
            {
                lVar3 = uStack_68_4;
            }
            var IPJKHGDPJFJ = Inlined.FUN_024e6208(lVar3, "N0");
            pSVar12 = UtilityClass.StrFormat("+{0}", IPJKHGDPJFJ);
            if ((pUVar10) != (null))
            {
                pUVar10.text = pSVar12;
                return;
            }
        }
    }

    public void SetChars()
    {
        int iVar1;
        int iVar2;
        string n;
        Transform pTVar5;
        UserInfo pUVar7;
        List<ArrangedChar> this_01;
        GameObject pGVar9;
        int uVar10;
        UI_Result_Char pUVar11;
        CharacterObj GStack_5e8;
        CharacterObj GStack_528;
        CharacterObj GStack_2e8;
        ArrangedChar GStack_228;

        var plVar3 = new UI_Result_Char[5];
        uVar10 = 0;
        while (true)
        {
            iVar1 = plVar3.Length;
            pTVar5 = this.transform;
            if ((iVar1) <= (uVar10))
            {
                pTVar5 = pTVar5.Find("Root/Group_Character/Base/Group_Info/Group_Character");
                var pUVar6 = pTVar5.GetComponent<UIGrid>();
                pUVar7 = UserInfo.Instance;
                this_01 = pUVar7.LoadArrangedChars(false);
                uVar10 = 0;
                while (true)
                {
                    iVar2 = this_01.Count;
                    if ((iVar2) <= (uVar10))
                    {
                        pUVar6.Reposition();
                        return;
                    }
                    pUVar7 = UserInfo.Instance;
                    GStack_228 = this_01[uVar10];
                    GStack_2e8 = pUVar7.GetCharObj(GStack_228.mCharUid);
                    var auStack_120 = GStack_2e8;
                    if (plVar3.Length <= (uVar10))
                    {
                        break;
                    }
                    pUVar11 = plVar3[uVar10];
                    var auStack_3a8 = auStack_120;
                    var auStack_468 = auStack_120;
                    GStack_528 = auStack_3a8;
                    GStack_5e8 = auStack_468;
                    pUVar11.SetData(GStack_528, GStack_5e8, false, false);
                    pUVar11 = plVar3[uVar10];
                    pGVar9 = pUVar11.gameObject;
                    UtilityClass.SetActiveSafe(pGVar9, true);
                    uVar10 = (uVar10) + (1);
                }
            }
            n = UtilityClass.StrFormat("Root/Group_Character/Base/Group_Info/Group_Character/Portrait{0}", uVar10);
            pTVar5 = pTVar5.Find(n);
            pGVar9 = pTVar5.gameObject;
            if ((pGVar9) == (null))
            {
                break;
            }
            var this_00_00 = pGVar9.AddComponent<UI_Result_Char>();
            plVar3[uVar10] = this_00_00;
            pGVar9 = this_00_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
            uVar10 = (uVar10) + (1);
        }
    }

    public void SetButtons()
    {
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo this_00;
        Transform pTVar2;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        WorldBossAttackManager pAVar8;
        GameObject this_01;
        List<EventDelegate> pLVar10;

        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root/Group_Btn/UI_Result_WorldBoss_Btn_Regame");
        var pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar10 = pUVar3.onClick;
        if (GVar1 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            EventDelegate.Set(pLVar10, () =>
            {
                bool bVar1;
                WorldBossAttackManager pWVar2;
                NetworkManager this_00;
                HttpData_GetWorldBossAttackMain BMNGCPCMGPJ;

                pWVar2 = WorldBossAttackManager.Instance;
                bVar1 = pWVar2.IsEnoughGoods();
                if (bVar1)
                {
                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_00.SendPacket<HttpData_GetWorldBossAttackMain>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        WorldBossAttackManager pAVar1;

                        pAVar1 = WorldBossAttackManager.Instance;
                        pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                        pAVar1 = WorldBossAttackManager.Instance;
                        pAVar1.mVisit = false;
                        this.ClickRetry();
                        return;
                    }, true);
                    return;
                }
                pWVar2 = WorldBossAttackManager.Instance;
                pWVar2.ShowNotEnoughPopup(null);
                return;
            });
            pUVar3.CacheDefaultColor();
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Background/Label");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("battleresult_0007");
            pUVar5.text = pSVar7;
            pAVar8 = WorldBossAttackManager.Instance;
            if (pAVar8.mSynchronizationMessage != false)
            {
                this_01 = pUVar3.gameObject;
                this_01.SetActive(false);
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Root/Group_Btn/UI_Result_WorldBoss_Btn_Exit");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar10 = pUVar3.onClick;
            EventDelegate.Set(pLVar10, () =>
            {
                NetworkManager this_00;
                HttpData_GetWorldBossAttackMain BMNGCPCMGPJ;

                this_00 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_00.SendPacket<HttpData_GetWorldBossAttackMain>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    WorldBossAttackManager pAVar1;

                    pAVar1 = WorldBossAttackManager.Instance;
                    pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                    pAVar1 = WorldBossAttackManager.Instance;
                    pAVar1.mVisit = false;
                    this.ClickDungeon();
                    return;
                }, true);
                return;
            });
            pUVar3.CacheDefaultColor();
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Background/Label");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("battleresult_0033");
            pUVar5.text = pSVar7;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Root/UI_Result_WorldBoss_Btn_Stats");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar10 = pUVar3.onClick;
            EventDelegate.Set(pLVar10, () =>
            {
                GameDefine.ESTAGE_TYPE GVar3;
                GameInfo this_00;
                UIManager pUVar4;
                UI_Result_Stats this_01;

                this_00 = GameInfo.Instance;
                GVar3 = this_00.GetStageType();
                if (GVar3 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    pUVar4 = UIManager.Instance;
                    if ((pUVar4) != (null))
                    {
                        pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RecordPopup);
                        return;
                    }
                }
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Result_Stats) as UI_Result_Stats;
                this_01.Init(UI_Result_Stats.eTYPE.NORMAL);
                return;
            });
        }
        else
        {
            EventDelegate.Set(pLVar10, () =>
            {
                bool bVar1;
                WorldBossManager pWVar2;
                NetworkManager this_00;
                HttpData_GetWorldBossMain BMNGCPCMGPJ;

                pWVar2 = WorldBossManager.Instance;
                bVar1 = pWVar2.IsEnoughGoods();
                if (bVar1)
                {
                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_00.SendPacket<HttpData_GetWorldBossMain>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        WorldBossManager pAVar1;

                        pAVar1 = WorldBossManager.Instance;
                        pAVar1.mDicWorldBossMainRecv = KPKFOPLHEJN;
                        pAVar1 = WorldBossManager.Instance;
                        pAVar1.mVisit = false;
                        this.ClickRetry();
                        return;
                    }, true);
                    return;
                }
                pWVar2 = WorldBossManager.Instance;
                pWVar2.ShowNotEnoughPopup(null);
                return;
            });
            pUVar3.CacheDefaultColor();
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Background/Label");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("battleresult_0007");
            pUVar5.text = pSVar7;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Root/Group_Btn/UI_Result_WorldBoss_Btn_Exit");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar10 = pUVar3.onClick;
            EventDelegate.Set(pLVar10, () =>
            {
                NetworkManager this_00;
                HttpData_GetWorldBossMain BMNGCPCMGPJ;

                this_00 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_00.SendPacket<HttpData_GetWorldBossMain>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    WorldBossManager pAVar1;

                    pAVar1 = WorldBossManager.Instance;
                    pAVar1.mDicWorldBossMainRecv = KPKFOPLHEJN;
                    pAVar1 = WorldBossManager.Instance;
                    pAVar1.mVisit = false;
                    this.ClickDungeon();
                    return;
                }, true);
                return;
            });
            pUVar3.CacheDefaultColor();
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Background/Label");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("battleresult_0033");
            pUVar5.text = pSVar7;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Root/UI_Result_WorldBoss_Btn_Stats");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar10 = pUVar3.onClick;
            EventDelegate.Set(pLVar10, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_WorldBoss_RecordPopup);
                return;
            });
        }
        pUVar3.CacheDefaultColor();
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("battle_stat_12");
        pUVar5.text = pSVar7;
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        GameInfo this_00;
        NetworkManager this_01;
        HttpData BMNGCPCMGPJ;
        Action<Dictionary<string, object>> this_02;
        
        bVar2 = this.CanUseBackFunction;
        if ((!(bVar2)) || ((this.EEOBOJLICMO) != (false)))
        {
            return;
        }
        this.EEOBOJLICMO = true;
        this_00 = GameInfo.Instance;
        GVar3 = this_00.GetStageType();
        if (GVar3 == GameDefine.ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new HttpData_GetWorldBossAttackMain();
            this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                WorldBossAttackManager pAVar1;

                this.EEOBOJLICMO = false;
                pAVar1 = WorldBossAttackManager.Instance;
                pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                pAVar1 = WorldBossAttackManager.Instance;
                pAVar1.mVisit = false;
                base.ClickDungeon();
                return;
            }, true);
            return;
        }
        else
        {
            this_01 = NetworkManager.Instance;
            BMNGCPCMGPJ = new HttpData_GetWorldBossMain();
            this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
            {
                WorldBossManager pAVar1;

                this.EEOBOJLICMO = false;
                pAVar1 = WorldBossManager.Instance;
                pAVar1.mDicWorldBossMainRecv = KPKFOPLHEJN;
                pAVar1 = WorldBossManager.Instance;
                pAVar1.mVisit = false;
                base.ClickDungeon();
                return;
            }, true);
            return;
        }
    }


    public UI_Result_WorldBoss() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(2.0f);
        this.LHEIJMEHAKN = this_00;
        return;
    }

    public IEnumerator StartEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UITweener[] pSVar1;
        Transform pTVar2;
        UI_Result_WorldBoss this_03;
        ParticleSystem pPVar4;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar5;
        UITweener ppSVar6;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_03 = this;
                DKPPOLODFOJ = -(1);
                pSVar1 = this_03.GetComponentsInChildren<UITweener>(true);
                uVar5 = 0;
                while (true)
                {
                    if ((pSVar1.Length) <= (uVar5))
                    {
                        break;
                    }
                    ppSVar6 = pSVar1[uVar5];
                    if (ppSVar6.style != (0))
                    {
                        ppSVar6.tweenGroup = 9999;
                    }
                    if (ppSVar6.duration == (0.0))
                    {
                        ppSVar6.PlayForward();
                        ppSVar6.tweenGroup = 9999;
                    }
                    uVar5 = (uVar5) + (1);
                }
                pTVar2 = this_03.transform;
                pTVar2 = pTVar2.Find("Root");
                var this_01 = pTVar2.GetComponent<UIPlayTween>();
                GKMEFHBPPKM = this_01.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, this.OnFxFinished);
                this_01.Play(true);
                var pSVar1_00 = this_03.GetComponentsInChildren<ParticleSystem>(true);
                uVar5 = 0;
                while (true)
                {
                    if ((pSVar1_00.Length) <= (uVar5))
                    {
                        break;
                    }
                    pPVar4 = pSVar1_00[uVar5];
                    pPVar4.playOnAwake = false;
                    pPVar4 = pSVar1_00[uVar5];
                    pPVar4.Play();
                    uVar5 = (uVar5) + (1);
                }
                SoundHelper.Play("se_ui_elevate_result_01", 35.0f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void OnFxFinished()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        this.FinishSequence();
        return;
    }

    public void FinishSequence()
    {
        bool bVar1;
        UPTutorialManager pUVar2;
        GameInfo pGVar3;
        UI_Battle this_00;

        Flag.EnumBattleResult = EBATTLE_RESULT_TYPE.SUCCESS;
        pUVar2 = UPTutorialManager.Instance;
        pUVar2.Check();
        pUVar2 = UPTutorialManager.Instance;
        bVar1 = pUVar2.IsRunning;
        if (!(bVar1))
        {
            this.CheckQuest();
        }
        this.CanUseBackFunction = true;
        pGVar3 = GameInfo.Instance;
        pGVar3.ShowRepeatBattleReward();
        pGVar3 = GameInfo.Instance;
        pGVar3.InitRepeatBattle();
        this_00 = UI_Battle.Instance;
        this_00.SetActive_RepeatBattle(false);
        return;
    }

    public void CheckQuest()
    {
        bool bVar2;
        int EPDJNLGKAGN;
        GameInfo this_00;
        TableManager this_01;
        UIManager this_02;
        UI_QuestAchievement_Popup_Clear_Inform this_03;
        IEnumerator routine;
        StageStr GStack_220;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        GStack_220 = GStack_128;
        EPDJNLGKAGN = Quest.Manager.FindStageClearQuestID(GStack_220);
        if ((EPDJNLGKAGN) < (1))
        {
            return;
        }
        this_01 = TableManager.Instance;
        bVar2 = this_01.IsBlockedFunctionControl("lobby_MainQuest");
        if (bVar2)
        {
            return;
        }
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Clear_Inform) as UI_QuestAchievement_Popup_Clear_Inform;
        bVar2 = this_03 != null;
        if (bVar2)
        {
            this_03.Show(EPDJNLGKAGN);
            routine = this.DoBlock();
            this.StartCoroutine(routine);
        }
        return;
    }

    public IEnumerator DoBlock()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager pUVar1;
        WaitForSeconds pWVar2;
        UI_Result_WorldBoss pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UIManager.Instance;
                pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar3 = this;
                pUVar1 = UIManager.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    if ((pUVar3) != (null))
                    {
                        pWVar2 = pUVar3.LHEIJMEHAKN;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }
}