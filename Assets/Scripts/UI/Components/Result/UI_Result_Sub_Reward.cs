using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static GameDefine;
using static UI_Battle_Timebar;

public class UI_Result_Sub_Reward : MonoBehaviour
{
    private Reward[] HHKMPDFEDAG;
    private UILabel LLIMFFJHENA;
    private UILabel FCDIOPONOKN;
    private UILabel KCEEOHCFJBA;
    private UISprite GEEGEJJPFEB;
    private UIGrid AOKMGKLPDOE;
    private Action PJDOFJMDGOC;
    public Action ANKIALENEAE;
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
                                pGVar21.AddReward_RepeatBattle(GVar38, () =>
                                {
                                    UI_Result_Sub_Reward this_00;
                                    UI_Result_Sub_Reward.Reward UStack_f0;
                                    Reward auStack_88;

                                    this_00 = this;
                                    auStack_88 = UStack_280;
                                    UStack_f0 = auStack_88;
                                    this_00.RemoveSlot(UStack_f0);
                                    return;
                                });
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
                            pGVar21.AddReward_RepeatBattle(GVar38, () =>
                            {
                                UI_Result_Sub_Reward this_00;
                                UI_Result_Sub_Reward.Reward UStack_f0;
                                Reward auStack_88;

                                this_00 = this;
                                auStack_88 = UStack_280;
                                UStack_f0 = auStack_88;
                                this_00.RemoveSlot(UStack_f0);
                                return;
                            });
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
                this.PJDOFJMDGOC = () =>
                {
                    UIManager this_00;
                    UI_Popup_Reward this_01;
                    TableManager pTVar2;
                    string GAFAKDPMIEG;
                    string JOPFAMBEBEI;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    pTVar2 = TableManager.Instance;
                    if ((pTVar2) != (null))
                    {
                        GAFAKDPMIEG = pTVar2.GetDescription("battleresult_0106");
                        pTVar2 = TableManager.Instance;
                        JOPFAMBEBEI = pTVar2.GetDescription("battleresult_0107");
                        this_01.Init(GAFAKDPMIEG, JOPFAMBEBEI, pOVar33_1, null, 0, string.Empty);
                        return;
                    }
                };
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
            this.ANKIALENEAE = () =>
            {
                this.ShowRewardRecursive(pOVar18);
            };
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
        pSVar20 = Inlined.FUN_024e6208(local_78, "N0");
        pUVar29.text = pSVar20;
        pUVar29 = this.FCDIOPONOKN;
        pSVar20 = Inlined.FUN_024e6208(local_78_4, "N0");
        pUVar29.text = pSVar20;
        pUVar29 = this.KCEEOHCFJBA;
        pSVar20 = Inlined.FUN_024e6208(local_84, "N0");
        pUVar29.text = pSVar20;
        pGVar21 = GameInfo.Instance;
        pGVar21.AddReward_RepeatBattle_1(local_78, local_78_4, local_84, iVar30, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.SUCCESS) ? 1 : 0, (ABGAJNCDLLL) == (GameDefine.EBATTLE_RESULT_TYPE.FAIL) ? 1 : 0, 0, 0, 0);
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

    public void InsertToInven(RewardItemObj EOLKNNEFNDK)
    {
        EGAME_GOODS_TYPE uVar1;
        int iVar2;
        UserInfo pUVar3;
        List<RewardItemObj.Item> this_00;
        int index;
        EquipmentObj GStack_360;
        CharacterObj GStack_318;

        this_00 = EOLKNNEFNDK.mReward_item_obj_list;
        index = 0;
        uVar1 = (EOLKNNEFNDK.mItemType);
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                var auStack_258 = auStack_198.mEquipObj;
                GStack_360 = auStack_258;
                pUVar3.AddNewEquip(GStack_360);
            }
            else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                pUVar3.AddItemObj(auStack_198.mItemObj);
            }
            else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                var auStack_258 = auStack_198.mCharObj;
                GStack_318 = auStack_258;
                pUVar3.AddNewChar(GStack_318);
            }
            index = (index) + (1);
        }
        return;
    }

    public void SetReward(Reward FGIDDIALBHN, RewardItemObj LDINNJBBFJJ, bool EFLFOODCBJI, int LCGDOCKGKMG)
    {
        EGAME_GOODS_TYPE uVar1;
        bool bVar2;
        TableManager pTVar4;
        UserInfo pPVar5;
        string pSVar7;
        UIAtlas LNENGBAHBKI;
        Transform pTVar8;
        List<EventDelegate> GKMEFHBPPKM_00;
        UILabel this_01;
        UISprite this_02;
        GameObject pGVar11;
        CommonRscStr GStack_2c0;
        EquipmentObj GStack_2a0;
        CharacterObj GStack_258;
        RewardItemObj.Item GStack_198;
        List<EventDelegate> GKMEFHBPPKM;

        UtilityClass.SetActiveSafe(FGIDDIALBHN.mGoThis, true);
        UtilityClass.SetActiveSafe(FGIDDIALBHN.mGoNotOpen, true);
        if (EFLFOODCBJI)
        {
            var pOVar10 = FGIDDIALBHN.mGoSrank;
            bVar2 = pOVar10 != null;
            if (bVar2)
            {
                pOVar10 = FGIDDIALBHN.mGoSrank;
                UtilityClass.SetActiveSafe(pOVar10, true);
            }
        }
        GStack_198 = LDINNJBBFJJ.mReward_item_obj_list[0];
        uVar1 = (LDINNJBBFJJ.mItemType);
        if (EGAME_GOODS_TYPE.EQUIPMENT < (uVar1))
        {
            if ((uVar1) != (EGAME_GOODS_TYPE.EVENT_CASH))
            {
                Inlined.FUN_01fa4b2c(LDINNJBBFJJ.mItemType, ref FGIDDIALBHN, GStack_198);
                return;
            }
            pTVar4 = TableManager.Instance;
            pPVar5 = UserInfo.Instance;
            pSVar7 = string.Format("event_item_{0:D2}", pPVar5.mEventGoodsType);
            var rscID = pTVar4.GetCommonRscUID(pSVar7);
            pTVar4 = TableManager.Instance;
            if ((pTVar4) != (null))
            {
                var GStack_198_1 = pTVar4.GetGoodsTable(GameDefine.EGAME_GOODS_TYPE.EVENT_CASH);
                Inlined.FUN_01f91214(rscID, ref FGIDDIALBHN, GStack_198, GStack_198_1);
                return;
            }
        }
        switch (LDINNJBBFJJ.mItemType)
        {
            case EGAME_GOODS_TYPE.NONE:
                return;
            case EGAME_GOODS_TYPE.CHAR:
                GStack_258 = GStack_198.mCharObj;
                FGIDDIALBHN.mChar.SetData(GStack_258, GameDefine.EPARTY_TYPE.USER, null);
                pGVar11 = FGIDDIALBHN.mChar.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, true);
                GKMEFHBPPKM_00 = FGIDDIALBHN.mEtChar.onPress;
                EventDelegate.Set(GKMEFHBPPKM_00, () =>
                {
                    int EEMBMICGNJJ;
                    int OMAHPJCPLCM;
                    UIManager this_00;
                    UI_Popup_PlayerInfo this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                    EEMBMICGNJJ = GStack_198.mCharObj.mID;
                    OMAHPJCPLCM = GStack_198.mCharObj.mLevel;
                    var auStack_1c0 = GStack_198.mCharObj;
                    this_01.Init(EEMBMICGNJJ, OMAHPJCPLCM, false, auStack_1c0);
                    return;
                });
                GKMEFHBPPKM = FGIDDIALBHN.mEtChar.onRelease;
                EventDelegate.Set(GKMEFHBPPKM, this.StopAllCoroutines);
                break;
            case EGAME_GOODS_TYPE.ITEM:
                pTVar4 = TableManager.Instance;
                var GStack_198_1 = pTVar4.GetItemInfo(GStack_198.mItemObj.mId);
                pTVar4 = TableManager.Instance;
                GStack_2c0 = pTVar4.GetCommonRscInfo(GStack_198_1.mCommonRscTableId);
                this_02 = FGIDDIALBHN.mSpItem;
                LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_2c0.mRsc1);
                this_02.atlas = LNENGBAHBKI;
                FGIDDIALBHN.mSpItem.spriteName = GStack_2c0.mRsc1_Sprite;
                this_01 = FGIDDIALBHN.mLbNum;
                var local_2c4 = GStack_198.mItemObj.mCount;
                pSVar7 = UtilityClass.StrFormat("x{0}", local_2c4);
                this_01.text = pSVar7;
                pTVar8 = FGIDDIALBHN.mSpItem.transform;
                pTVar8 = pTVar8.parent;
                pGVar11 = pTVar8.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, true);
                GKMEFHBPPKM = FGIDDIALBHN.mEtItem.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    this_01.SetData(GStack_198_1);
                    return;
                });
                break;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                var pOVar10 = FGIDDIALBHN.mEquip;
                var GStack_198_2 = GStack_198.mEquipObj;
                GStack_2a0 = GStack_198_2;
                pOVar10.SetData(GStack_2a0, false);
                pGVar11 = FGIDDIALBHN.mEtEquip.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, true);
                GKMEFHBPPKM = FGIDDIALBHN.mEtEquip.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    TableManager this_00;
                    UIManager pUVar3;
                    UI_Popup_Equip_Result this_01;
                    UI_Popup_Relic_Result this_02;
                    EquipmentObj pGVar7;
                    EquipmentMainStr GStack_1c8;

                    this_00 = TableManager.Instance;
                    pGVar7 = GStack_198.mEquipObj;
                    GStack_1c8 = this_00.GetEquipmentMainTable(pGVar7.mID);
                    if ((GStack_1c8.mEquipmentType) != EQUIPMENT_TYPE.RELIC)
                    {
                        if ((GStack_1c8.mEquipmentType) != EQUIPMENT_TYPE.EQUIP)
                        {
                            return;
                        }
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result) as UI_Popup_Equip_Result;
                        if ((this_01) != (null))
                        {
                            this_01.Init(pGVar7, () =>
                            {
                                UI_Result_Sub_Reward.Reward UStack_f0;

                                var auStack_88 = FGIDDIALBHN;
                                UStack_f0 = auStack_88;
                                this.RemoveSlot(UStack_f0);
                                return;
                            }, LCGDOCKGKMG, this.SetEquipLock, false);
                            return;
                        }
                    }
                    pUVar3 = UIManager.Instance;
                    this_02 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result) as UI_Popup_Relic_Result;
                    if ((this_02) != (null))
                    {
                        this_02.Init(pGVar7, () =>
                        {
                            UI_Result_Sub_Reward.Reward UStack_f0;

                            var auStack_88 = FGIDDIALBHN;
                            UStack_f0 = auStack_88;
                            this.RemoveSlot(UStack_f0);
                            return;
                        });
                        return;
                    }
                });
                break;
        }
        return;
    }

    public void RemoveSlot(UI_Result_Sub_Reward.Reward FGIDDIALBHN)
    {
        bool bVar1;
        UIGrid pUVar2;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = FGIDDIALBHN.mGoThis;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = FGIDDIALBHN.mGoThis;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            pUVar2 = this.AOKMGKLPDOE;
            pUVar2.Reposition();
            return;
        }
        return;
    }

    public void ShowRewardRecursive(List<RewardItemObj> BMGJAIKDNCB)
    {
        int iVar2;
        UIManager this_01;
        UI_Popup_Reward this_02;
        TableManager pTVar3;
        string GAFAKDPMIEG;
        string JOPFAMBEBEI;
        string PNKODJJAHCG;
        RewardItemObj LDINNJBBFJJ;

        iVar2 = BMGJAIKDNCB.Count;
        if ((iVar2) < (1))
        {
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
        pTVar3 = TableManager.Instance;
        if ((pTVar3) != (null))
        {
            GAFAKDPMIEG = pTVar3.GetDescription("day_daily_reward_02");
            pTVar3 = TableManager.Instance;
            JOPFAMBEBEI = pTVar3.GetDescription("day_daily_reward_04");
            LDINNJBBFJJ = BMGJAIKDNCB[0];
            pTVar3 = TableManager.Instance;
            if ((pTVar3) != (null))
            {
                PNKODJJAHCG = pTVar3.GetDescription("day_daily_reward_03");
                this_02.Init(GAFAKDPMIEG, JOPFAMBEBEI, LDINNJBBFJJ, () =>
                {
                    this.ShowRewardRecursive(BMGJAIKDNCB);
                }, 0, PNKODJJAHCG);
                if ((BMGJAIKDNCB) != (null))
                {
                    BMGJAIKDNCB.RemoveAt(0);
                    return;
                }
            }
        }
    }

    public void SetEquipLock(int LCGDOCKGKMG, bool FBLHDFJALGJ)
    {
        bool bVar1;
        Reward[] pUVar3;
        UI_PortraitInfo_Equip pUVar4;
        GameObject this_00;

        pUVar3 = this.HHKMPDFEDAG;
        pUVar4 = pUVar3[LCGDOCKGKMG].mEquip;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            pUVar3 = this.HHKMPDFEDAG;
            this_00 = pUVar3[LCGDOCKGKMG].mGoThis;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                pUVar3 = this.HHKMPDFEDAG;
                pUVar4 = pUVar3[LCGDOCKGKMG].mEquip;
                pUVar4.LockItem(FBLHDFJALGJ);
                return;
            }
        }
        return;
    }

    public void ShowDailyReward()
    {
        if ((this.ANKIALENEAE) != (null))
        {
            this.ANKIALENEAE.Invoke();
            return;
        }
        return;
    }

    public void ShowFirstReward()
    {
        if ((this.PJDOFJMDGOC) != (null))
        {
            this.PJDOFJMDGOC.Invoke();
            return;
        }
        return;
    }
}