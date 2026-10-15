
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Result_Repeat : BaseSubUI
{
    private eSTATE _MFMGLOBMDGH_k__BackingField;
    private List<GameDefine.RepeatReward> GMCAEAABCFN;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.RepeatReward> MFCAHDGJIBG;
    private UIButton GKMOCADMDEJ;
    private UILabel BNPMJPDIFAO;
    private UILabel OPANHAOLCHC;
    private UIButton BIPCOGONBLJ;
    private UILabel GDFGKAEMJND;
    private UILabel AMIMGFPCKDO;
    private UIButton EEONLPMOEDK;
    private UIButton GEEBCHFPLPA;
    private UILabel MBNOBAALPAG;
    private UILabel CACMBLIBJGM;
    private bool FMNNKNMGMLI;

    public eSTATE mState
    {
        get => _MFMGLOBMDGH_k__BackingField;
    }

    public enum eSTATE
    {
        ALL = 0,
        SELECT = 1
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UI_UPGridReuse pUVar5;
        UIButton pUVar6;
        IEnumerator routine;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0046");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        pUVar5 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5;
        pUVar5.InitSlots<UI_Popup_Result_Repeat_Slot>(InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Exit");
        var pUVar5_bt = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5_bt.onClick, () =>
        {
            UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat);
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Sell");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.GKMOCADMDEJ = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BNPMJPDIFAO = pUVar2;
        pTVar1 = this.GKMOCADMDEJ.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OPANHAOLCHC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Disassemble");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.BIPCOGONBLJ = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GDFGKAEMJND = pUVar2;
        pTVar1 = this.BIPCOGONBLJ.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AMIMGFPCKDO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Button_Ok");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.EEONLPMOEDK = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label_No");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0001");
            pUVar2.text = pSVar4;
            EventDelegate.Set(this.EEONLPMOEDK.onClick, () =>
            {
                UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat);
            });
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Select");
            pUVar6 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar6;
            pTVar1 = pUVar6.transform;
            pTVar1 = pTVar1.Find("Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.MBNOBAALPAG = pUVar2;
            EventDelegate.Set(this.GEEBCHFPLPA.onClick, () =>
            {
                List<RepeatReward> pLVar1;
                UI_Popup_Result_Repeat.eSTATE DJGCFHHJPLL;

                if ((this._MFMGLOBMDGH_k__BackingField) == eSTATE.SELECT)
                {
                    DJGCFHHJPLL = eSTATE.ALL;
                    this.GMCAEAABCFN = null;
                }
                else
                {
                    if ((this._MFMGLOBMDGH_k__BackingField) != eSTATE.ALL)
                    {
                        return;
                    }
                    pLVar1 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
                    DJGCFHHJPLL = UI_Popup_Result_Repeat.eSTATE.SELECT;
                    this.GMCAEAABCFN = pLVar1;
                }
                this.Refresh(DJGCFHHJPLL);
                return;
            });
            pTVar1 = this.LOOBBJGDEEF.Find("Group_Result_Battle/Label_Result_Battle");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("guild_default_48");
            pUVar2.text = pSVar4;
            pTVar1 = this.transform;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Group_Result_Battle/Label_Result_Battle_Num");
                if ((pTVar1) != (null))
                {
                    pUVar2 = pTVar1.GetComponent<UILabel>();
                    this.CACMBLIBJGM = pUVar2;
                    this._MFMGLOBMDGH_k__BackingField = 0;
                    this.FMNNKNMGMLI = false;
                    routine = this.StartVibrate();
                    this.StartCoroutine(routine);
                    return;
                }
            }
        }
    }

    public void Refresh(UI_Popup_Result_Repeat.eSTATE DJGCFHHJPLL)
    {
        int NFCBLLCLGHM;
        UI_UPGridReuse this_00;

        this._MFMGLOBMDGH_k__BackingField = DJGCFHHJPLL;
        this.SetSell();
        this.SetDismantle();
        this.SetOk();
        this.SetSelect();
        this_00 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.MFCAHDGJIBG.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public List<RepeatReward> GetRepeatRewards_Equip(List<RepeatReward> AFHDMBEDCCC)
    {
        int iVar1;
        List<RepeatReward> this_00;
        UserInfo this_01;
        int index;

        this_00 = new();
        index = 0;
        do
        {
            iVar1 = AFHDMBEDCCC.Count;
            if ((iVar1) <= (index))
            {
                return this_00;
            }
            var local_1c0 = AFHDMBEDCCC[index];
            if (local_1c0.mRewardItemObj.mItemType == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                local_1c0 = AFHDMBEDCCC[index];
                if ((local_1c0.mState) == RepeatReward.eSTATE.NONE)
                {
                    this_01 = UserInfo.Instance;
                    var GStack_80 = AFHDMBEDCCC[index];
                    var local_1c0_00 = GStack_80.mRewardItemObj.mReward_item_obj_list[0];
                    var local_208 = this_01.GetEquip(local_1c0_00.mEquipObj.mUID);
                    if ((local_208.mIsLock) != (1))
                    {
                        var local_208_00 = AFHDMBEDCCC[index];
                        local_1c0 = local_208_00;
                        this_00.Add(local_1c0);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        eSTATE IINBFAGPPKF;
        UI_Popup_Result_Repeat_Slot this_00;
        List<RepeatReward> IIPKCEKBPLB;

        this_00 = KPABBBGBLAP.GetComponent<UI_Popup_Result_Repeat_Slot>();
        IINBFAGPPKF = this._MFMGLOBMDGH_k__BackingField;
        IIPKCEKBPLB = this.GMCAEAABCFN;
        var auStack_70 = this.MFCAHDGJIBG[FGNBLEPEEJI];
        var auStack_90 = auStack_70;
        this_00.SetData(IINBFAGPPKF, IIPKCEKBPLB, auStack_90, this.RemoveAndUpdate, this.SetSell, this.SetDismantle);
        return;
    }

    public IEnumerator StartVibrate()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        int GKNKCCCADCJ = 0;

        int iVar1;
        GameInfo this_00;
        WaitForSeconds this_01;
        UI_Popup_Result_Repeat this_02;
        SaveData_RepeatOption GVar2;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_02.Vibrate();
                iVar1 = (GKNKCCCADCJ) + (1);
                GKNKCCCADCJ = iVar1;
                if ((iVar1) < (5))
                {
                    this_01 = new(60.0f);
                    HNDLHAEMIJF = this_01;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = GameInfo.Instance;
                GVar2 = this_00.LoadRepeatOption();
                if (GVar2.mVibration != false)
                {
                    this_02.Vibrate();
                    GKNKCCCADCJ = 0;
                    this_01 = new(60.0f);
                    HNDLHAEMIJF = this_01;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }

    }

    public void Vibrate()
    {
        Handheld.Vibrate();
        return;
    }

    public void SetData_CronousSeriesBattle(List<RepeatReward> AFHDMBEDCCC, int ADBLFDBCEHE, int MDKNCCLALFM, int OCPOLAHBDAN, int OIEOKCOBHNG, int OLOHLNCODGG)
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        GameObject pGVar2;

        this.FMNNKNMGMLI = true;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("continuous_battle_07");
        this_00.text = LNENGBAHBKI;
        pGVar2 = this.BIPCOGONBLJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.GEEBCHFPLPA.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.GEEBCHFPLPA.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.SetRewardsUi(AFHDMBEDCCC, ADBLFDBCEHE, MDKNCCLALFM, OCPOLAHBDAN, OIEOKCOBHNG, OLOHLNCODGG);
        return;
    }

    public void SetRewardsUi(List<RepeatReward> AFHDMBEDCCC, int ADBLFDBCEHE, int MDKNCCLALFM, int PKPGMHBPMEI, int OIEOKCOBHNG, int OLOHLNCODGG)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        string pSVar4;
        GameInfo this_00;
        GameObject this_01;
        Dictionary<int, RepeatReward> this_02;
        List<RepeatReward> this_03;
        int iVar7;
        int iVar8;
        UILabel this_04;
        List<RewardItemObj.Item> this_05;

        this_04 = this.CACMBLIBJGM;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guild_default_69");
        pSVar4 = UtilityClass.StrFormat_1(pSVar4, OIEOKCOBHNG, OLOHLNCODGG);
        this_04.text = pSVar4;
        this_00 = GameInfo.Instance;
        var auStack_1a0 = this_00.CurrentChapter;
        if ((auStack_1a0.mType) == ChapterType.Event)
        {
            this_01 = this.CACMBLIBJGM.gameObject;
            this_01.SetActive(false);
        }
        this_02 = new();
        iVar8 = 0;
        while (true)
        {
            iVar2 = AFHDMBEDCCC.Count;
            if ((iVar2) <= (iVar8))
            {
                break;
            }
            var auStack_1a0_00 = AFHDMBEDCCC[iVar8];
            if (auStack_1a0_00.mRewardItemObj.mItemType == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar3 = TableManager.Instance;
                var auStack_748 = AFHDMBEDCCC[iVar8];
                var auStack_1a0_01 = auStack_748.mRewardItemObj.mReward_item_obj_list[0];
                var uStack_5f0 = pTVar3.GetItemInfo(auStack_1a0_01.mItemObj.mId);
                if ((uStack_5f0.mType) == EITEM_TYPE.event_item)
                {
                    var uStack_5f0_00 = AFHDMBEDCCC[iVar8];
                    auStack_1a0_01 = uStack_5f0_00.mRewardItemObj.mReward_item_obj_list[0];
                    iVar2 = auStack_1a0_01.mItemObj.mId;
                    bVar1 = this_02.ContainsKey(auStack_1a0_01.mItemObj.mId);
                    if (bVar1)
                    {
                        var GStack_4b0 = this_02[iVar2];
                        var uStack_5f0_01 = GStack_4b0.mRewardItemObj.mReward_item_obj_list[0];
                        var auStack_2f0 = uStack_5f0_01;
                        iVar7 = uStack_5f0_01.mItemObj.mCount;
                        var GStack_610 = AFHDMBEDCCC[iVar8];
                        var auStack_748_00 = GStack_610.mRewardItemObj.mReward_item_obj_list[0];
                        iVar7 = (iVar7) + (auStack_748_00.mItemObj.mCount);
                        var GStack_768 = this_02[iVar2];
                        this_05 = GStack_768.mRewardItemObj.mReward_item_obj_list;
                        var aGStack_878 = auStack_2f0;
                        auStack_1a0_01 = aGStack_878;
                        auStack_1a0_01.mItemObj.mCount = iVar7;
                        this_05[0] = auStack_1a0_01;
                        GStack_768.mRewardItemObj.mReward_item_obj_list = this_05;
                        this_02[iVar2] = GStack_768;
                    }
                    else
                    {
                        uStack_5f0_00 = AFHDMBEDCCC[iVar8];
                        auStack_1a0_00 = uStack_5f0_00;
                        this_02.Add(iVar2, auStack_1a0_00);
                    }
                    AFHDMBEDCCC.RemoveAt(iVar8);
                    iVar8 = (iVar8) + (-(1));
                }
            }
            else
            {
                auStack_1a0_00 = AFHDMBEDCCC[iVar8];
                if (auStack_1a0_00.mRewardItemObj.mItemType == EGAME_GOODS_TYPE.EVENT_CASH)
                {
                    pTVar3 = TableManager.Instance;
                    var auStack_748 = AFHDMBEDCCC[iVar8];
                    var uStack_5f0 = pTVar3.GetGoodsTable(auStack_748.mRewardItemObj.mItemType);
                    iVar2 = uStack_5f0.mResourceID;
                    pTVar3 = TableManager.Instance;
                    var aGStack_878_00 = pTVar3.GetCommonRscInfo(iVar2);
                    pSVar4 = aGStack_878_00.mId;
                    pTVar3 = TableManager.Instance;
                    var auStack_1a0_01 = pTVar3.GetItemTableStr(pSVar4);
                    if (auStack_1a0_01.mType == EITEM_TYPE.event_item)
                    {
                        iVar2 = auStack_1a0_01.mTableID;
                        bVar1 = this_02.ContainsKey(auStack_1a0_01.mTableID);
                        if (!(bVar1))
                        {
                            var uStack_5f0_00 = AFHDMBEDCCC[iVar8];
                            auStack_1a0_00 = uStack_5f0_00;
                            this_02.Add(iVar2, auStack_1a0_00);
                        }
                        else
                        {
                            var GStack_4b0 = this_02[iVar2];
                            var uStack_5f0_00 = GStack_4b0.mRewardItemObj.mReward_item_obj_list[0];
                            var auStack_430 = uStack_5f0_00;
                            iVar7 = uStack_5f0_00.mItemObj.mCount;
                            var GStack_610 = AFHDMBEDCCC[iVar8];
                            var auStack_748_00 = GStack_610.mRewardItemObj.mReward_item_obj_list[0];
                            iVar7 = (iVar7) + (auStack_748_00.mItemObj.mCount);
                            var GStack_768 = this_02[iVar2];
                            this_05 = GStack_768.mRewardItemObj.mReward_item_obj_list;
                            var aGStack_878 = auStack_430;
                            var auStack_1a0_06 = aGStack_878;
                            auStack_1a0_06.mItemObj.mCount = iVar7;
                            this_05[0] = auStack_1a0_06;
                            GStack_768.mRewardItemObj.mReward_item_obj_list = this_05;
                            this_02[iVar2] = GStack_768;
                        }
                        AFHDMBEDCCC.RemoveAt(iVar8);
                        iVar8 = (iVar8) + (-(1));
                    }
                }
            }
            iVar8 = (iVar8) + (1);
        }
        var auStack_1a0_02 = this_02.GetEnumerator();
        var pDStack_1e0 = auStack_1a0_02;
        var uVar5 = pDStack_1e0.MoveNext();
        while (uVar5)
        {
            var auStack_1a0_03 = pDStack_1e0.Current;
            var pDStack_490 = auStack_1a0_03;
            var auStack_748 = pDStack_490.Value;
            var uStack_5f0 = auStack_748;
            AFHDMBEDCCC.Insert(0, uStack_5f0);
            uVar5 = pDStack_1e0.MoveNext();
        }
        iVar8 = 0;
        while (true)
        {
            iVar2 = AFHDMBEDCCC.Count;
            if ((iVar2) <= (iVar8))
            {
                break;
            }
            var auStack_1a0_03 = AFHDMBEDCCC[iVar8];
            switch (auStack_1a0_03.mRewardItemObj.mItemType)
            {
                case EGAME_GOODS_TYPE.GOLD:
                case EGAME_GOODS_TYPE.ELYON:
                case EGAME_GOODS_TYPE.PVE_TICKET:
                    AFHDMBEDCCC.RemoveAt(iVar8);
                    iVar8 = (iVar8) + (-(1));
                    break;
                case EGAME_GOODS_TYPE.PVP_TICKET:
                    break;
                default:
                    if ((auStack_1a0_03.mRewardItemObj.mItemType == EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET) && ((this.FMNNKNMGMLI) != (false)))
                    {
                        AFHDMBEDCCC.RemoveAt(iVar8);
                        iVar8 = (iVar8) + (-(1));
                        break;
                    }
                    break;
            }
            iVar8 = (iVar8) + (1);
        }
        this_03 = new();
        iVar8 = 0;
        do
        {
            iVar2 = AFHDMBEDCCC.Count;
            if ((iVar2) <= (iVar8))
            {
                AFHDMBEDCCC.AddRange(this_03);
                this.MFCAHDGJIBG = AFHDMBEDCCC;
                if ((this.FMNNKNMGMLI) == (false))
                {
                    this.SetGoodsReward(ADBLFDBCEHE, MDKNCCLALFM, PKPGMHBPMEI);
                }
                else
                {
                    this.SetGoodsReward_CronousSeriesBattle(ADBLFDBCEHE, MDKNCCLALFM, PKPGMHBPMEI);
                }
                this.Refresh(eSTATE.ALL);
                return;
            }
            var auStack_1a0_05 = AFHDMBEDCCC[iVar8];
            if ((auStack_1a0_05.mState) == RepeatReward.eSTATE.DISMANTLED)
            {
                auStack_1a0_05 = AFHDMBEDCCC[iVar8];
                if ((auStack_1a0_05.mOnRemove) != (null))
                {
                    auStack_1a0_05 = AFHDMBEDCCC[iVar8];
                    auStack_1a0_05.mOnRemove.Invoke();
                }
                var uStack_5f0 = AFHDMBEDCCC[iVar8];
                var auStack_1a0_06 = uStack_5f0;
                this_03.Add(auStack_1a0_06);
                AFHDMBEDCCC.RemoveAt(iVar8);
                iVar8 = (iVar8) + (-(1));
            }
            else
            {
                auStack_1a0_05 = AFHDMBEDCCC[iVar8];
                if ((auStack_1a0_05.mState) == RepeatReward.eSTATE.SOLD)
                {
                    auStack_1a0_05 = AFHDMBEDCCC[iVar8];
                    if ((auStack_1a0_05.mOnRemove) != (null))
                    {
                        auStack_1a0_05 = AFHDMBEDCCC[iVar8];
                        auStack_1a0_05.mOnRemove.Invoke();
                    }
                    var uStack_5f0 = AFHDMBEDCCC[iVar8];
                    var auStack_1a0_06 = uStack_5f0;
                    this_03.Add(auStack_1a0_06);
                    AFHDMBEDCCC.RemoveAt(iVar8);
                    iVar8 = (iVar8) + (-(1));
                }
            }
            iVar8 = (iVar8) + (1);
        } while (true);
    }

    public void SetData(List<RepeatReward> AFHDMBEDCCC, int ADBLFDBCEHE, int MDKNCCLALFM, int PKPGMHBPMEI, int OIEOKCOBHNG, int OLOHLNCODGG)
        => SetRewardsUi(AFHDMBEDCCC, ADBLFDBCEHE, MDKNCCLALFM, PKPGMHBPMEI, OIEOKCOBHNG, OLOHLNCODGG);

    public void SetSelect()
    {
        int iVar1;
        List<RepeatReward> this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameObject this_03;
        bool value;
        string ppSVar2;
        UILabel this_04;

        this_01 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
        iVar1 = this_01.Count;
        if ((iVar1) < (1))
        {
            this_03 = this.GEEBCHFPLPA.gameObject;
            value = false;
            this_03.SetActive(value);
            return;
        }
        if ((this._MFMGLOBMDGH_k__BackingField) == eSTATE.SELECT)
        {
            this_04 = this.MBNOBAALPAG;
            this_02 = TableManager.Instance;
            ppSVar2 = "common0008";
            LNENGBAHBKI = this_02.GetDescription(ppSVar2);
            this_04.text = LNENGBAHBKI;
        }
        else if (this._MFMGLOBMDGH_k__BackingField == eSTATE.ALL)
        {
            this_04 = this.MBNOBAALPAG;
            this_02 = TableManager.Instance;
            ppSVar2 = "battleresult_0052";
            LNENGBAHBKI = this_02.GetDescription(ppSVar2);
            this_04.text = LNENGBAHBKI;
        }
        this_03 = this.GEEBCHFPLPA.gameObject;
        value = true;
        this_03.SetActive(value);
        return;
    }

    public void RemoveAndUpdate(RepeatReward EILCMKIKNMM)
    {
        RepeatReward GStack_50;

        if ((EILCMKIKNMM.mOnRemove) != (null))
        {
            EILCMKIKNMM.mOnRemove.Invoke();
        }
        GStack_50 = EILCMKIKNMM;
        this.MFCAHDGJIBG.Remove(GStack_50);
        this.Refresh(eSTATE.ALL);
        return;
    }

    public void SetDismantle()
    {
        int iVar1;
        List<RepeatReward> this_00;
        string pSVar3;
        TableManager pTVar4;
        Transform pTVar5;
        UIButton pUVar6;
        GameObject this_03;
        bool value;
        UILabel pUVar8;
        List<EventDelegate> GKMEFHBPPKM;

        this_00 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
        iVar1 = this_00.Count;
        if ((iVar1) < (1))
        {
            this_03 = this.BIPCOGONBLJ.gameObject;
            value = false;
            this_03.SetActive(value);
            return;
        }
        if ((this._MFMGLOBMDGH_k__BackingField) == eSTATE.SELECT)
        {
            iVar1 = this.GetPrice_Dismatle(this.GMCAEAABCFN);
            var price = iVar1;
            pUVar8 = this.AMIMGFPCKDO;
            pSVar3 = Inlined.FUN_024e6208(price, "N0");
            pUVar8.text = pSVar3;
            pUVar8 = this.GDFGKAEMJND;
            pTVar4 = TableManager.Instance;
            pSVar3 = pTVar4.GetDescription("battleresult_0053");
            pUVar8.text = pSVar3;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_Popup_Result_Repeat_Btn_Disassemble");
            pUVar6 = pTVar5.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar6.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                this.SendDismantle(price, this.GMCAEAABCFN);
                return;
            });
        }
        else if (this._MFMGLOBMDGH_k__BackingField == eSTATE.ALL)
        {
            iVar1 = this.GetPrice_Dismatle(this_00);
            var price = iVar1;
            pUVar8 = this.AMIMGFPCKDO;
            pSVar3 = Inlined.FUN_024e6208(price, "N0");
            pUVar8.text = pSVar3;
            pUVar8 = this.GDFGKAEMJND;
            pTVar4 = TableManager.Instance;
            pSVar3 = pTVar4.GetDescription("equip_item_1000");
            pUVar8.text = pSVar3;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("UI_Popup_Result_Repeat_Btn_Disassemble");
            pUVar6 = pTVar5.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar6.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int FLKCJOEJJFM;
                List<RepeatReward> AFHDMBEDCCC;

                FLKCJOEJJFM = price;
                AFHDMBEDCCC = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
                this.SendDismantle(FLKCJOEJJFM, AFHDMBEDCCC);
                return;
            });
        }
        this_03 = this.BIPCOGONBLJ.gameObject;
        value = true;
        this_03.SetActive(value);
        return;
    }

    public void SetGoodsReward_CronousSeriesBattle(int ADBLFDBCEHE, int MDKNCCLALFM, int OCPOLAHBDAN)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        string pSVar4;
        int local_44;
        int local_38;
        int iStack_34;

        local_44 = OCPOLAHBDAN;
        local_38 = MDKNCCLALFM;
        iStack_34 = ADBLFDBCEHE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods_Cronous");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods_Cronous/Item_00/Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_024e6208(local_44, "N0");
        pUVar3.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods_Cronous/Item_01/Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_024e6208(iStack_34, "N0");
        pUVar3.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods_Cronous/Item_02/Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_024e6208(local_38, "N0");
        pUVar3.text = pSVar4;
        return;
    }

    public void SetGoodsReward(int ADBLFDBCEHE, int MDKNCCLALFM, int PKPGMHBPMEI)
    {
        Transform pTVar1;
        UILabel pUVar2;
        string pSVar3;
        int local_44;
        int local_38;
        int iStack_34;

        local_44 = PKPGMHBPMEI;
        local_38 = MDKNCCLALFM;
        iStack_34 = ADBLFDBCEHE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods/Item_00/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar3 = Inlined.FUN_024e6208(iStack_34, "N0");
        pUVar2.text = pSVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods/Item_01/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar3 = Inlined.FUN_024e6208(local_38, "N0");
        pUVar2.text = pSVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Goods/Item_02/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar3 = Inlined.FUN_024e6208(local_44, "N0");
        pUVar2.text = pSVar3;
        return;
    }

    public void SetOk()
    {
        int iVar1;
        List<RepeatReward> this_01;
        GameObject this_02;

        this_01 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
        this_02 = this.EEONLPMOEDK.gameObject;
        iVar1 = this_01.Count;
        this_02.SetActive((iVar1) < (1));
        return;
    }

    public void SetSell()
    {
        int iVar1;
        List<RepeatReward> this_00;
        string pSVar3;
        TableManager pTVar4;
        GameObject this_03;
        bool value;
        UILabel pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        this_00 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
        iVar1 = this_00.Count;
        if ((iVar1) < (1))
        {
            this_03 = this.GKMOCADMDEJ.gameObject;
            value = false;
            this_03.SetActive(value);
            return;
        }
        if ((this._MFMGLOBMDGH_k__BackingField) == eSTATE.ALL)
        {
            iVar1 = this.GetPrice_Sell(this_00);
            var price = iVar1;
            pUVar6 = this.OPANHAOLCHC;
            pSVar3 = Inlined.FUN_024e6208(price, "N0");
            pUVar6.text = pSVar3;
            pUVar6 = this.BNPMJPDIFAO;
            pTVar4 = TableManager.Instance;
            pSVar3 = pTVar4.GetDescription("guardianmanage_0238");
            pUVar6.text = pSVar3;
            GKMEFHBPPKM = this.GKMOCADMDEJ.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int FLKCJOEJJFM;
                List<RepeatReward> AFHDMBEDCCC;

                FLKCJOEJJFM = price;
                AFHDMBEDCCC = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
                this.SendSell(FLKCJOEJJFM, AFHDMBEDCCC);
                return;
            });
        }
        else if (this._MFMGLOBMDGH_k__BackingField == eSTATE.SELECT)
        {
            iVar1 = this.GetPrice_Sell(this.GMCAEAABCFN);
            var price = iVar1;
            pUVar6 = this.OPANHAOLCHC;
            pSVar3 = Inlined.FUN_024e6208(price, "N0");
            pUVar6.text = pSVar3;
            pUVar6 = this.BNPMJPDIFAO;
            pTVar4 = TableManager.Instance;
            pSVar3 = pTVar4.GetDescription("guardianmanage_0012");
            pUVar6.text = pSVar3;
            GKMEFHBPPKM = this.GKMOCADMDEJ.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                this.SendSell(price, this.GMCAEAABCFN);
                return;
            });
        }
        this_03 = this.GKMOCADMDEJ.gameObject;
        value = true;
        this_03.SetActive(value);
        return;
    }

    public int GetPrice_Dismatle(List<RepeatReward> GIDFALMJCDO)
    {
        int iVar1;
        int iVar6;
        int index;
        EquipmentObj GStack_290;
        RepeatReward GStack_c8;

        index = 0;
        iVar6 = 0;
        do
        {
            iVar1 = GIDFALMJCDO.Count;
            if ((iVar1) <= (index))
            {
                return iVar6;
            }
            var auStack_200 = GIDFALMJCDO[index];
            if ((auStack_200.mState) == RepeatReward.eSTATE.NONE)
            {
                GStack_c8 = GIDFALMJCDO[index];
                var auStack_200_00 = GStack_c8.mRewardItemObj.mReward_item_obj_list[0];
                var auStack_a8 = auStack_200_00.mEquipObj;
                var uVar4 = auStack_a8.Equals(new EquipmentObj());
                if (!uVar4)
                {
                    var auStack_200_01 = auStack_a8;
                    GStack_290 = auStack_200_01;
                    iVar1 = UIUtilityClass.GetEquipDismantlePrice(GStack_290);
                    iVar6 = (iVar1) + (iVar6);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public int GetPrice_Sell(List<RepeatReward> GIDFALMJCDO)
    {
        int iVar1;
        int iVar6;
        int index;
        EquipmentObj GStack_290;
        RepeatReward GStack_c8;

        index = 0;
        iVar6 = 0;
        do
        {
            iVar1 = GIDFALMJCDO.Count;
            if ((iVar1) <= (index))
            {
                return iVar6;
            }
            var auStack_200 = GIDFALMJCDO[index];
            if (auStack_200.mState == RepeatReward.eSTATE.NONE)
            {
                GStack_c8 = GIDFALMJCDO[index];
                var auStack_200_01 = GStack_c8.mRewardItemObj.mReward_item_obj_list[0];
                var auStack_a8 = auStack_200_01.mEquipObj;
                var uVar4 = auStack_a8.Equals(new EquipmentObj());
                if (!uVar4)
                {
                    var auStack_200_02 = auStack_a8;
                    GStack_290 = auStack_200_02;
                    iVar1 = UIUtilityClass.GetEquipPrice(GStack_290);
                    iVar6 = (iVar1) + (iVar6);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SendDismantle(int FLKCJOEJJFM, List<RepeatReward> AFHDMBEDCCC)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        string pSVar4;
        CommonMessageBox pCVar6;
        List<RepeatReward> this_02;
        int iStack_48;
        int iStack_44;
        
        var price = FLKCJOEJJFM;
        var repeatRewards = AFHDMBEDCCC;
        iVar1 = AFHDMBEDCCC.Count;
        if ((iVar1) != (0))
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("guardianmanage_0149");
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("guardianmanage_0137");
            this_02 = repeatRewards;
            iStack_44 = this_02.Count;
            pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
            iStack_48 = price;
            pSVar4 = UtilityClass.StrFormat_1("{0} {1}", iStack_48, pSVar4);
            pCVar6 = CommonMessageBox.Instance;
            pCVar6.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar3, pSVar4, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
            {
                int iVar1;
                UserInfo this_00;
                List<int> this_01;
                NetworkManager this_02;
                HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
                int index;
                RewardItemObj.Item GStack_1b8;
                RepeatReward GStack_80;

                if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                {
                    this_00 = UserInfo.Instance;
                    iVar1 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                    if ((iVar1) < (price))
                    {
                        UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                        return;
                    }
                    this_01 = new();
                    index = 0;
                    while (true)
                    {
                        iVar1 = repeatRewards.Count;
                        if ((iVar1) <= (index))
                        {
                            break;
                        }
                        GStack_80 = repeatRewards[index];
                        GStack_1b8 = GStack_80.mRewardItemObj.mReward_item_obj_list[0];
                        this_01.Add(GStack_1b8.mEquipObj.mUID);
                        index = (index) + (1);
                    }
                    this_02 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(this_01);
                    this_02.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        bool bVar3;
                        int iVar4;
                        List<ItemObj> this_01;
                        List<ItemObj> this_02;
                        List<object> this_03;
                        Dictionary<string, object> GDCDAPAAKAG;
                        ItemObj item;
                        UserInfo pUVar5;
                        ItemObj item_00;
                        UIManager this_04;
                        UI_Refinery_Dismantle_Result this_05;
                        List<object> MGJDLBKDBCA;
                        List<RepeatReward> this_06;
                        List<RepeatReward> pLVar8;
                        int iVar9;

                        this_01 = new();
                        this_02 = new();
                        bVar3 = KPKFOPLHEJN.ContainsKey("reward_item");
                        if (bVar3)
                        {
                            this_03 = KPKFOPLHEJN["reward_item"] as List<object>;
                            if ((this_03) != (null) && 0 < this_03.Count)
                            {
                                iVar9 = 0;
                                do
                                {
                                    GDCDAPAAKAG = this_03[iVar9] as Dictionary<string, object>;
                                    item = ServerObjectParser.ParseItemObj(GDCDAPAAKAG);
                                    this_01.Add(item);
                                    pUVar5 = UserInfo.Instance;
                                    item_00 = pUVar5.GetItemObj(item.mId);
                                    this_02.Add(item_00);
                                    pUVar5 = UserInfo.Instance;
                                    pUVar5.UpdateItem(item);
                                    iVar9 = (iVar9) + (1);
                                    iVar4 = this_03.Count;
                                } while ((iVar9) < (iVar4));
                            }
                        }
                        this_04 = UIManager.Instance;
                        this_05 = this_04.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result) as UI_Refinery_Dismantle_Result;
                        this_05.SetData(this_02, this_01);
                        bVar3 = KPKFOPLHEJN.ContainsKey("equipment_list");
                        if (bVar3)
                        {
                            MGJDLBKDBCA = KPKFOPLHEJN["equipment_list"] as List<object>;
                            if ((MGJDLBKDBCA) != (null))
                            {
                                pUVar5 = UserInfo.Instance;
                                pUVar5.UpdateEquipmentList(MGJDLBKDBCA);
                            }
                        }
                        this_06 = new();
                        iVar9 = 0;
                        while (true)
                        {
                            iVar4 = repeatRewards.Count;
                            if ((iVar4) <= (iVar9))
                            {
                                break;
                            }
                            var auStack_b0 = repeatRewards[iVar9];
                            var auStack_80 = auStack_b0;
                            this_06.Add(auStack_80);
                            iVar9 = (iVar9) + (1);
                        }
                        iVar9 = 0;
                        do
                        {
                            iVar4 = this_06.Count;
                            if ((iVar4) <= (iVar9))
                            {
                                this.Refresh(eSTATE.ALL);
                                return;
                            }
                            var auStack_80 = this_06[iVar9];
                            if ((auStack_80.mRewardItemObj.mItemType) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                var auStack_b0 = this_06[iVar9];
                                var uStack_90 = auStack_b0;
                                pLVar8 = this.MFCAHDGJIBG;
                                auStack_80 = auStack_b0;
                                pLVar8.Remove(auStack_80);
                                if ((this.GMCAEAABCFN) != (null))
                                {
                                    pLVar8 = this.GMCAEAABCFN;
                                    auStack_80 = uStack_90;
                                    pLVar8.Remove(auStack_80);
                                }
                                if ((auStack_b0.mOnRemove) != (null))
                                {
                                    auStack_b0.mOnRemove.Invoke();
                                }
                            }
                            iVar9 = (iVar9) + (1);
                        } while (true);
                    }, true);
                }
                return;
            });
            return;
        }
        pCVar6 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("guardianmanage_0148");
        pCVar6.ShowOk(pSVar3, string.Empty, string.Empty, null);
        return;
    }

    public void SendSell(int FLKCJOEJJFM, List<RepeatReward> AFHDMBEDCCC)
    {
        int iVar2;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        string pSVar7;
        List<RepeatReward> this_02;
        int iStack_48;
        int iStack_44;
        
        var repeatRewards = AFHDMBEDCCC;
        iVar2 = AFHDMBEDCCC.Count;
        if ((iVar2) != (0))
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("guardianmanage_0079");
            this_02 = repeatRewards;
            iStack_44 = this_02.Count;
            pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_44);
            pTVar4 = TableManager.Instance;
            pSVar7 = pTVar4.GetDescription("guardianmanage_0075");
            iStack_48 = FLKCJOEJJFM;
            pSVar7 = UtilityClass.StrFormat_1("{0} {1}", pSVar7, iStack_48);
            pCVar3.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar5, pSVar7, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
            {
                int iVar1;
                List<int> this_00;
                NetworkManager this_01;
                HttpData_SellEquipment BMNGCPCMGPJ;
                int index;
                RewardItemObj.Item GStack_1b8;
                RepeatReward GStack_80;

                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                {
                    this_00 = new();
                    index = 0;
                    while (true)
                    {
                        iVar1 = repeatRewards.Count;
                        if ((iVar1) <= (index))
                        {
                            break;
                        }
                        GStack_80 = repeatRewards[index];
                        GStack_1b8 = GStack_80.mRewardItemObj.mReward_item_obj_list[0];
                        this_00.Add(GStack_1b8.mEquipObj.mUID);
                        index = (index) + (1);
                    }
                    this_01 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(this_00);
                    this_01.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        int iVar4;
                        List<object> MGJDLBKDBCA;
                        UserInfo this_01;
                        List<RepeatReward> this_02;
                        int iVar5;
                        List<RepeatReward> pLVar6;
                        
                        MGJDLBKDBCA = KPKFOPLHEJN["equipment_list"] as List<object>;
                        if ((MGJDLBKDBCA) != (null))
                        {
                            this_01 = UserInfo.Instance;
                            this_01.UpdateEquipmentList(MGJDLBKDBCA);
                        }
                        this_02 = new();
                        iVar5 = 0;
                        while (true)
                        {
                            iVar4 = repeatRewards.Count;
                            if ((iVar4) <= (iVar5))
                            {
                                break;
                            }
                            var auStack_b0 = repeatRewards[iVar5];
                            var auStack_80 = auStack_b0;
                            this_02.Add(auStack_80);
                            iVar5 = (iVar5) + (1);
                        }
                        iVar5 = 0;
                        do
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar5))
                            {
                                this.Refresh(eSTATE.ALL);
                                return;
                            }
                            var auStack_80 = this_02[iVar5];
                            if ((auStack_80.mRewardItemObj.mItemType) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                var auStack_b0 = this_02[iVar5];
                                var uStack_90 = auStack_b0;
                                pLVar6 = this.MFCAHDGJIBG;
                                auStack_80 = auStack_b0;
                                pLVar6.Remove(auStack_80);
                                if ((this.GMCAEAABCFN) != (null))
                                {
                                    pLVar6 = this.GMCAEAABCFN;
                                    auStack_80 = uStack_90;
                                    pLVar6.Remove(auStack_80);
                                }
                                if ((auStack_b0.mOnRemove) != (null))
                                {
                                    auStack_b0.mOnRemove.Invoke();
                                }
                            }
                            iVar5 = (iVar5) + (1);
                        } while (true);
                    }, true);
                }
                return;
            });
            return;
        }
        pCVar3 = CommonMessageBox.Instance;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("equip_sell02");
        pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
        return;
    }
}