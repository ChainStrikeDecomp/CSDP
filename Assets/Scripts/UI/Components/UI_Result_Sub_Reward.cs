using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static GameDefine;

public class UI_Result_Sub_Reward : MonoBehaviour
{
    private Reward[] HHKMPDFEDAG;
    private UILabel LLIMFFJHENA;
    private UILabel FCDIOPONOKN;
    private UILabel KCEEOHCFJBA;
    private UISprite GEEGEJJPFEB;
    private UIGrid AOKMGKLPDOE;
    private Action PJDOFJMDGOC;
    private Action ANKIALENEAE;
    private float[] PDPPBNOMDCB;

    public struct Reward
    {
        public GameDefine.RewardItemObj mRewardItemObj;
        public UI_PortraitInfo mChar;
        public UIEventTrigger mEtChar;
        public UI_PortraitInfo_Equip mEquip;
        public UIEventTrigger mEtEquip;
        public UISprite mSpItem;
        public UILabel mLbNum;
        public UIEventTrigger mEtItem;
        public GameObject mGoThis;
        public GameObject mGoNone;
        public GameObject mGoNotOpen;
        public GameObject mGoSrank;
    }

    public UI_Result_Sub_Reward()
    {
        // note: cannot know for sure if this is correct.
        // adjust from PrivateImplementationDetails later if this is garbage.
        this.PDPPBNOMDCB = new float[] { 180, 205, 230, 255, 280 };
    }

    public void Init()
    {
        int iVar1;
        bool bVar2;
        Reward[] pUVar3;
        string pSVar5;
        GameObject pGVar6;
        Transform pTVar8;
        UITweener[] pUVar9;
        UI_PortraitInfo pUVar10;
        UIEventTrigger pUVar11;
        UI_PortraitInfo_Equip pUVar12;
        TableManager this_00;
        Transform pTVar13;
        UIGrid pUVar14;
        UILabel pUVar15;
        UISprite pUVar16;
        GameObject pUVar17;
        uint uVar18;
        UITweener pUVar19;
        float[] pSVar20;
        uint uVar21;
        Vector3 value;
        uint local_88;
        uint local_84;

        pUVar3 = new Reward[5];
        this.HHKMPDFEDAG = pUVar3;
        pUVar17 = null;
        uVar21 = 0;
        while (true)
        {
            iVar1 = pUVar3.Length;
            pTVar13 = this.transform;
            if ((iVar1) <= (uVar21))
            {
                pTVar13 = pTVar13.Find("Base/Group_BonusReward");
                pUVar14 = pTVar13.GetComponent<UIGrid>();
                this.AOKMGKLPDOE = pUVar14;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_00/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.LLIMFFJHENA = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_01/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.FCDIOPONOKN = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_02/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.KCEEOHCFJBA = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_02");
                pUVar16 = pTVar13.GetComponent<UISprite>();
                this.GEEGEJJPFEB = pUVar16;
                return;
            }
            local_84 = uVar21;
            pSVar5 = UtilityClass.StrFormat("Base/Group_BonusReward/Reward_{0}", local_84.ToString());
            pTVar13 = pTVar13.Find(pSVar5);
            bVar2 = pTVar13 != null;
            pUVar3 = this.HHKMPDFEDAG;
            if (bVar2)
            {
                pTVar13 = this.transform;
                local_88 = uVar21;
                pSVar5 = UtilityClass.StrFormat("Base/Group_BonusReward/Reward_{0}", local_88.ToString());
                pTVar13 = pTVar13.Find(pSVar5);
                pGVar6 = pTVar13.gameObject;
                pUVar3[uVar21].mGoThis = pGVar6;
            }
            else
            {
                pUVar17 = GameObject.Instantiate<GameObject>(pUVar17);
                pUVar3[uVar21].mGoThis = pUVar17;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoThis;
                pTVar13 = pGVar6.transform;
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find("Base/Group_BonusReward");
                pTVar13.parent = pTVar8;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoThis;
                pTVar13 = pGVar6.transform;
                value = Vector3.one;
                pTVar13.localScale = value;
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pUVar9 = pGVar6.GetComponentsInChildren<UITweener>(true);
            uVar18 = 0;
            while (true)
            {
                if ((pUVar9.Length) <= (uVar18))
                {
                    break;
                }
                pUVar19 = pUVar9[uVar18];
                if ((pUVar19.duration) != (0.0))
                {
                    pSVar20 = this.PDPPBNOMDCB;
                    pUVar19 = pUVar9[uVar18];
                    pUVar19.delay = (pSVar20[uVar21]) / (100.0f);
                }
                uVar18 = (uVar18) + (1);
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Char");
            pGVar6 = pTVar13.gameObject;
            pUVar10 = pGVar6.AddComponent<UI_PortraitInfo>();
            pUVar3[uVar21].mChar = pUVar10;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pUVar10.Init();
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pGVar6 = pUVar10.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pUVar11 = pUVar10.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtChar = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Equip");
            pGVar6 = pTVar13.gameObject;
            pUVar12 = pGVar6.AddComponent<UI_PortraitInfo_Equip>();
            pUVar3[uVar21].mEquip = pUVar12;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pUVar12.Init();
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pGVar6 = pUVar12.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pUVar11 = pUVar12.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtEquip = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            if ((pUVar3.Length) <= (uVar21))
            {
                break;
            }
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Item/Item");
            pUVar16 = pTVar13.GetComponent<UISprite>();
            pUVar3[uVar21].mSpItem = pUVar16;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Item/Label_Info");
            pGVar6 = pTVar13.gameObject;
            pUVar15 = pGVar6.GetComponent<UILabel>();
            pUVar3[uVar21].mLbNum = pUVar15;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar16 = pUVar3[uVar21].mSpItem;
            pTVar13 = pUVar16.transform;
            pTVar13 = pTVar13.parent;
            pGVar6 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar16 = pUVar3[uVar21].mSpItem;
            pTVar13 = pUVar16.transform;
            pTVar13 = pTVar13.parent;
            pUVar11 = pTVar13.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtItem = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Defeat");
            pGVar6 = pTVar13.gameObject;
            pUVar3[uVar21].mGoNone = pGVar6;
            pUVar3 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar3[uVar21].mGoNone, false);
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Not Open");
            pGVar6 = pTVar13.gameObject;
            pUVar3[uVar21].mGoNotOpen = pGVar6;
            pUVar3 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar3[uVar21].mGoNotOpen, false);
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("S rank Title");
            bVar2 = pTVar13 != null;
            if (bVar2)
            {
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pTVar13.gameObject;
                pUVar3[uVar21].mGoSrank = pGVar6;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoSrank;
                pTVar13 = pGVar6.transform;
                pTVar13 = pTVar13.Find("Label_Srank");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this_00 = TableManager.Instance;
                pSVar5 = this_00.GetDescription("battleresult_0041");
                pUVar15.text = pSVar5;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoSrank;
                UtilityClass.SetActiveSafe(pGVar6, false);
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar17 = pUVar3[uVar21].mGoThis;
            pUVar3 = this.HHKMPDFEDAG;
            uVar21 = (uVar21) + (1);
        }
    }

    public void SetRewards(Dictionary<string, object> GDCDAPAAKAG, EBATTLE_RESULT_TYPE ABGAJNCDLLL)
    {
        int iVar3;
        bool bVar4;
        bool bVar5;
        int iVar6;
        UserInfo pPVar7;
        object value;
        List<object> pLVar8;
        Dictionary<string, object> pDVar10;
        TimeController pTVar12;
        UITweener[] pUVar13;
        bool uVar16;
        List<object> this_02;
        TableManager pTVar19;
        string pSVar20;
        GameInfo pGVar21;
        List<RewardItemObj.Item> pLVar22;
        uint uVar24;
        Reward[] pUVar25;
        float[] pSVar26;
        EGAME_GOODS_TYPE MONLJJHCJDM;
        GameObject pGVar27;
        UIGrid pUVar28;
        UILabel pUVar29;
        int iVar30;
        int uVar31;
        int iVar32;
        UITweener pUVar34;
        float fVar35;
        float fVar36;
        object OVar37;
        RewardItemObj GVar38;
        Dictionary<string, object> local_2f8;
        UI_Result_Sub_Reward.Reward UStack_2e8;
        UI_Result_Sub_Reward.Reward UStack_280;

        bVar4 = GDCDAPAAKAG.ContainsKey("event_goods_type");
        if (bVar4)
        {
            pPVar7 = UserInfo.Instance;
            value = GDCDAPAAKAG["event_goods_type"];
            iVar6 = Convert.ToInt32(value);
        }
        else
        {
            pPVar7 = UserInfo.Instance;
            var local_90 = ServerTimeInfo.GetServerCurrentTime(true);
            iVar6 = local_90.Month;
        }
        pPVar7.mEventGoodsType = iVar6;
        bVar4 = GDCDAPAAKAG.ContainsKey("additional_reward_list");
        if (bVar4)
        {
            pLVar8 = GDCDAPAAKAG["additional_reward_list"] as List<object>;
            if (pLVar8 == null)
            {
                bVar4 = false;
                uVar31 = 0;
                pUVar25 = this.HHKMPDFEDAG;
                pGVar27 = pUVar25[0].mGoThis;
                UtilityClass.SetActiveSafe(pGVar27, true);
                pUVar25 = this.HHKMPDFEDAG;
                UtilityClass.SetActiveSafe(pUVar25[0].mGoNone, true);
                pUVar25 = this.HHKMPDFEDAG;
                UtilityClass.SetActiveSafe(pUVar25[0].mGoNotOpen, false);
            }
            else
            {
                iVar6 = pLVar8.Count;
                if ((iVar6) < (1))
                {
                    uVar31 = 0;
                }
                else
                {
                    uVar31 = 0;
                    iVar30 = 0;
                    do
                    {
                        pDVar10 = pLVar8[iVar30] as Dictionary<string, object>;
                        GVar38 = ServerObjectParser.ParseRewardItemObj(pDVar10, false);
                        if (GVar38.mItemType == EGAME_GOODS_TYPE.ITEM)
                        {
                            pTVar19 = TableManager.Instance;
                            var local_1c8 = GVar38.mReward_item_obj_list[0];
                            var local_218_3 = pTVar19.GetItemInfo(local_1c8.mItemObj.mId);
                            if ((local_218_3.mTableID) != (0))
                            {
                                this.InsertToInven(GVar38);
                                pUVar25 = this.HHKMPDFEDAG;
                                UStack_280 = pUVar25[uVar31];
                                this.SetReward(UStack_280, GVar38, false, uVar31);
                                pGVar21 = GameInfo.Instance;
                                pGVar21.AddReward_RepeatBattle(GVar38, UI_Result_Sub_Reward_c_DisplayClass11_0__SetRewards_b__0);
                                pSVar26 = this.PDPPBNOMDCB;
                                fVar36 = pSVar26[uVar31];
                                pTVar12 = TimeController.Instance;
                                fVar35 = pTVar12.GetCurrentGameSpeed();
                                SoundHelper.Play("se_battle_result_02", (fVar36) / (fVar35));
                                uVar31 = (uVar31) + (1);
                            }
                        }
                        else
                        {
                            this.InsertToInven(GVar38);
                            pUVar25 = this.HHKMPDFEDAG;
                            UStack_280 = pUVar25[uVar31];
                            this.SetReward(UStack_280, GVar38, false, uVar31);
                            pGVar21 = GameInfo.Instance;
                            pGVar21.AddReward_RepeatBattle(GVar38, UI_Result_Sub_Reward_c_DisplayClass11_0__SetRewards_b__0);
                            pSVar26 = this.PDPPBNOMDCB;
                            fVar36 = pSVar26[uVar31];
                            pTVar12 = TimeController.Instance;
                            fVar35 = pTVar12.GetCurrentGameSpeed();
                            SoundHelper.Play("se_battle_result_02", (fVar36) / (fVar35));
                            uVar31 = (uVar31) + (1);
                        }
                        iVar30 = (iVar30) + (1);
                        iVar6 = pLVar8.Count;
                    } while ((iVar30) < (iVar6));
                }
                iVar6 = pLVar8.Count;
                bVar4 = true;
                if ((iVar6) == (0))
                {
                    pUVar25 = this.HHKMPDFEDAG;
                    pGVar27 = pUVar25[0].mGoThis;
                    UtilityClass.SetActiveSafe(pGVar27, true);
                    pUVar25 = this.HHKMPDFEDAG;
                    UtilityClass.SetActiveSafe(pUVar25[0].mGoNone, true);
                    pUVar25 = this.HHKMPDFEDAG;
                    UtilityClass.SetActiveSafe(pUVar25[0].mGoNotOpen, false);
                }
            }
        }
        else
        {
            pLVar8 = null;
            bVar4 = false;
            uVar31 = 0;
            pUVar25 = this.HHKMPDFEDAG;
            pGVar27 = pUVar25[0].mGoThis;
            UtilityClass.SetActiveSafe(pGVar27, true);
            pUVar25 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar25[0].mGoNone, true);
            pUVar25 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar25[0].mGoNotOpen, false);
        }
        bVar5 = GDCDAPAAKAG.ContainsKey("s_rank_reward_item");
        if (bVar5)
        {
            local_2f8 = GDCDAPAAKAG["s_rank_reward_item"] as Dictionary<string, object>;
            GVar38 = ServerObjectParser.ParseRewardItemObj(local_2f8, false);
            var pAVar23_1 = GVar38.mReward_item_obj_list;
            this.InsertToInven(GVar38);
            pUVar25 = this.HHKMPDFEDAG;
            UStack_2e8 = pUVar25[uVar31];
            this.SetReward(UStack_2e8, GVar38, true, uVar31);
            pSVar26 = this.PDPPBNOMDCB;
            fVar36 = pSVar26[uVar31];
            pTVar12 = TimeController.Instance;
            fVar35 = pTVar12.GetCurrentGameSpeed();
            SoundHelper.Play("se_battle_result_02", (fVar36) + ((25.0f) / (fVar35)));
            pUVar25 = this.HHKMPDFEDAG;
            pGVar27 = pUVar25[uVar31].mGoThis;
            pUVar13 = pGVar27.GetComponentsInChildren<UITweener>(true);
            uVar24 = 0;
            while (true)
            {
                if ((pUVar13.Length) <= (uVar24))
                {
                    break;
                }
                pUVar34 = pUVar13[uVar24];
                if ((pUVar34.duration) != (0.0))
                {
                    pSVar26 = this.PDPPBNOMDCB;
                    pUVar34 = pUVar13[uVar24];
                    pUVar34.delay = ((pSVar26[uVar31]) + (25.0f)) / (100.0f);
                }
                uVar24 = (uVar24) + (1);
            }
        } 
        else
        {
            local_2f8 = null;
        }
        pUVar28 = this.AOKMGKLPDOE;
        pUVar28.Reposition();
        bVar5 = GDCDAPAAKAG.ContainsKey("first_clear_reward");
        if (bVar5)
        {
            pDVar10 = GDCDAPAAKAG["first_clear_reward"] as Dictionary<string, object>;
            OVar37 = ServerObjectParser.ParseRewardItemObj(pDVar10, false);
            RewardItemObj pOVar33_1 = (RewardItemObj) OVar37;
            uVar16 = pOVar33_1.Equals(new RewardItemObj());
            if (!uVar16)
            {
                this.InsertToInven(pOVar33_1);
                this.PJDOFJMDGOC = UI_Result_Sub_Reward_c_DisplayClass11_1__SetRewards_b__1;
            }
        }
        bVar5 = GDCDAPAAKAG.ContainsKey("daily_mission_reward_list");
        if (bVar5)
        {
            this_02 = GDCDAPAAKAG["daily_mission_reward_list"] as List<object>;
            var pOVar18 = new List<RewardItemObj>();
            iVar6 = this_02.Count;
            if ((0) < (iVar6))
            {
                iVar30 = 0;
                do
                {
                    pDVar10 = this_02[iVar30] as Dictionary<string, object>;
                    GVar38 = ServerObjectParser.ParseRewardItemObj(pDVar10, false);
                    if (GVar38.mItemType == EGAME_GOODS_TYPE.ITEM)
                    {
                        pTVar19 = TableManager.Instance;
                        var local_1c8 = GVar38.mReward_item_obj_list[0];
                        var local_218_3 = pTVar19.GetItemInfo(local_1c8.mItemObj.mId);
                        if ((local_218_3.mTableID) != (0))
                        {
                            this.InsertToInven(GVar38);
                            pOVar18.Add(GVar38);
                        }
                    }
                    else
                    {
                        this.InsertToInven(GVar38);
                        pOVar18.Add(GVar38);
                    }
                    iVar30 = (iVar30) + (1);
                    iVar6 = this_02.Count;
                } while ((iVar30) < (iVar6));
            }
            this.ANKIALENEAE = UI_Result_Sub_Reward_c_DisplayClass11_2__SetRewards_b__2;
        }
        iVar30 = 0;
        int local_78 = 0;
        int local_78_4 = 0;
        int local_84 = 0;
        EGAME_GOODS_TYPE uVar31_1 = 0;
        if (bVar4)
        {
            iVar32 = 0;
            iVar30 = 0;
            while (true)
            {
                iVar6 = pLVar8.Count;
                if ((iVar6) <= (iVar32))
                {
                    break;
                }
                pDVar10 = pLVar8[iVar32] as Dictionary<string, object>;
                GVar38 = ServerObjectParser.ParseRewardItemObj(pDVar10, false);
                iVar3 = local_84;
                pLVar22 = GVar38.mReward_item_obj_list;
                uVar31_1 = (GVar38.mItemType);
                if ((uVar31_1) < EGAME_GOODS_TYPE.PVP_TICKET)
                {
                    if ((uVar31_1) == EGAME_GOODS_TYPE.GOLD)
                    {
                        iVar3 = local_78;
                        var local_1c8 = pLVar22[0];
                        local_78 = (iVar3) + (local_1c8.mItemObj.mCount);
                    }
                    else if (uVar31_1 == EGAME_GOODS_TYPE.ELYON)
                    {
                        iVar3 = local_78_4;
                        var local_1c8 = pLVar22[0];
                        local_78_4 = (iVar3) + (local_1c8.mItemObj.mCount);
                    }
                }
                else if (uVar31_1 == EGAME_GOODS_TYPE.PVP_TICKET || uVar31_1 == EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    var local_1c8 = pLVar22[0];
                    local_84 = (iVar3) + (local_1c8.mItemObj.mCount);
                }
                else if (uVar31_1 == EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET)
                {
                    var local_1c8 = pLVar22[0];
                    iVar30 = (iVar30) + (local_1c8.mItemObj.mCount);
                }
                iVar32 = (iVar32) + (1);
            }
        }
        if ((local_2f8) != (null))
        {
            GVar38 = ServerObjectParser.ParseRewardItemObj(local_2f8, false);
            iVar32 = local_84;
            pLVar22 = GVar38.mReward_item_obj_list;
            uVar31_1 = (GVar38.mItemType);
            if ((uVar31_1) < (EGAME_GOODS_TYPE.PVP_TICKET))
            {
                if ((uVar31_1) == (EGAME_GOODS_TYPE.GOLD))
                {
                    iVar32 = local_78;
                    var local_1c8 = pLVar22[0];
                    local_78 = (iVar32) + (local_1c8.mItemObj.mCount);
                }
                else if (uVar31_1 == EGAME_GOODS_TYPE.ELYON)
                {
                    iVar32 = local_78_4;
                    var local_1c8 = pLVar22[0];
                    local_78_4 = (iVar32) + (local_1c8.mItemObj.mCount);
                }
            }
            else if (uVar31_1 == EGAME_GOODS_TYPE.PVP_TICKET || uVar31_1 == EGAME_GOODS_TYPE.PVE_TICKET)
            {
                var local_1c8 = pLVar22[0];
                local_84 = (iVar32) + (local_1c8.mItemObj.mCount);
            }
            else if (uVar31_1 == EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET)
            {
                var local_1c8 = pLVar22[0];
                iVar30 = (iVar30) + (local_1c8.mItemObj.mCount);
            }
        }
        bVar4 = GDCDAPAAKAG.ContainsKey("reward_item_list");
        if (bVar4)
        {
            pLVar8 = GDCDAPAAKAG["reward_item_list"] as List<object>;
            if ((pLVar8) != (null))
            {
                iVar6 = pLVar8.Count;
                if (0 < iVar6)
                {
                    iVar32 = 0;
                    do
                    {
                        pDVar10 = pLVar8[iVar32] as Dictionary<string, object>;
                        GVar38 = ServerObjectParser.ParseRewardItemObj(pDVar10, false);
                        iVar3 = local_84;
                        pLVar22 = GVar38.mReward_item_obj_list;
                        uVar31_1 = (GVar38.mItemType);
                        if ((uVar31_1) < EGAME_GOODS_TYPE.PVP_TICKET)
                        {
                            if ((uVar31_1) == (EGAME_GOODS_TYPE.GOLD))
                            {
                                iVar3 = local_78;
                                var local_1c8 = pLVar22[0];
                                local_78 = (iVar3) + (local_1c8.mItemObj.mCount);
                            }
                            else if (uVar31_1 == EGAME_GOODS_TYPE.ELYON)
                            {
                                iVar3 = local_78_4;
                                var local_1c8 = pLVar22[0];
                                local_78_4 = (iVar3) + (local_1c8.mItemObj.mCount);
                            }
                        }
                        else if (uVar31_1 == EGAME_GOODS_TYPE.PVP_TICKET || uVar31_1 == EGAME_GOODS_TYPE.PVE_TICKET)
                        {
                            var local_1c8 = pLVar22[0];
                            local_84 = (iVar3) + (local_1c8.mItemObj.mCount);
                        }
                        else if (uVar31_1 == EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET)
                        {
                            var local_1c8 = pLVar22[0];
                            iVar30 = (iVar30) + (local_1c8.mItemObj.mCount);
                        }
                        iVar32 = (iVar32) + (1);
                        iVar6 = pLVar8.Count;
                    } while ((iVar32) < (iVar6));
                }
            }
        }
        pUVar29 = this.LLIMFFJHENA;
        pSVar20 = Inlined.FUN_024e6208((local_78) + (4), "N0");
        pUVar29.text = pSVar20;
        pUVar29 = this.FCDIOPONOKN;
        pSVar20 = Inlined.FUN_024e6208(local_78, "N0");
        pUVar29.text = pSVar20;
        pUVar29 = this.KCEEOHCFJBA;
        pSVar20 = Inlined.FUN_024e6208(local_84, "N0");
        pUVar29.text = pSVar20;
        pGVar21 = GameInfo.Instance;
        // TODO: 78_4 vs 78 for moonstone/gold
        pGVar21.AddReward_RepeatBattle_1(local_78_4, local_78, local_84, iVar30, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS) ? 1 : 0, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.FAIL) ? 1 : 0, 0, 0, 0);
        pGVar21 = GameInfo.Instance;
        var local_1c8_1 = pGVar21.CurrentStage;
        if ((local_1c8_1.mTicket_type) == EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
        {
            MONLJJHCJDM = GameDefine.EGAME_GOODS_TYPE.PVE_TICKET;
        }
        else
        {
            pGVar21 = GameInfo.Instance;
            local_1c8_1 = pGVar21.CurrentStage;
            MONLJJHCJDM = local_1c8_1.mTicket_type;
        }
        pTVar19 = TableManager.Instance;
        var local_1c8_2 = pTVar19.GetGoodsTable(MONLJJHCJDM);
        pTVar19 = TableManager.Instance;
        var local_218 = pTVar19.GetCommonRscInfo(local_1c8_2.mReward_ResourceId);
        this.GEEGEJJPFEB.spriteName = local_218.mRsc1_Sprite;
        return;
    }
}