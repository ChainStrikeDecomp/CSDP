using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Reward : BaseSubUI
{
    private UI_PortraitInfo PDGIBBMGFPM;
    private UI_PortraitInfo_Equip DGBNKFAGGGI;
    private UISprite NJHPCANBICL;
    private UILabel BBKOGNLDFOP;
    private UILabel PFABKBNEAMD;
    private WaitForSeconds KDMFJOENAKA;
    private Action CMOCBFLPEFG;
    private Action<GameDefine.ShopStr> COJMJKOKPFP;

    public override void CustomBackFunction()
    {
        UIManager this_00;

        base.CustomBackFunction();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
        if ((this.CMOCBFLPEFG) != (null))
        {
            this.CMOCBFLPEFG.Invoke();
            return;
        }
        return;
    }

    public UI_Popup_Reward()
    {
        WaitForSeconds this_00;

        this_00 = new(0.3f);
        this.KDMFJOENAKA = this_00;
    }

    public void Init(string GAFAKDPMIEG, string JOPFAMBEBEI, RewardItemObj LDINNJBBFJJ, Action LBMPJHPMJKA, int PLKKJMFEJAA, string PNKODJJAHCG)
    {
        bool bVar2;
        UIEventTrigger pUVar3;
        ParticleSystem[] pUVar4;
        Transform pTVar6;
        UILabel pUVar7;
        GameObject pGVar8;
        UI_PortraitInfo pUVar9;
        UI_PortraitInfo_Equip pUVar10;
        UISprite pUVar11;
        string pSVar12;
        UIAtlas pUVar14;
        TableManager pTVar16;
        List<RewardItemObj.Item> pLVar21;
        List<EventDelegate> pLVar22;
        int uVar23;
        CommonRscStr GStack_388;
        EquipmentObj GStack_368;
        CharacterObj GStack_320;
        int iStack_94;
        int iStack_64;

        iStack_64 = 0;
        var rewardObj = LDINNJBBFJJ;
        this.CMOCBFLPEFG = LBMPJHPMJKA;
        var pUVar3_00 = this.GetComponent<UIPlayTween>();
        pUVar3_00.Play(true);
        pUVar4 = this.GetComponentsInChildren<ParticleSystem>();
        uVar23 = 0;
        while (true)
        {
            if ((pUVar4.Length) <= (uVar23))
            {
                break;
            }
            pUVar4[uVar23].Play();
            uVar23 = (uVar23) + (1);
        }
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Title/Label_Title");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        pUVar7.text = GAFAKDPMIEG;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Label_Contents");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        pUVar7.text = JOPFAMBEBEI;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Label_Quest");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        pUVar7.text = PNKODJJAHCG;
        pGVar8 = pUVar7.gameObject;
        bVar2 = string.IsNullOrEmpty(PNKODJJAHCG);
        UtilityClass.SetActiveSafe(pGVar8, !bVar2);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Reward/Slot/Char");
        pGVar8 = pTVar6.gameObject;
        pUVar9 = pGVar8.AddComponent<UI_PortraitInfo>();
        this.PDGIBBMGFPM = pUVar9;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Reward/Slot/Char/Level");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        this.PFABKBNEAMD = pUVar7;
        this.PDGIBBMGFPM.Init();
        pGVar8 = this.PDGIBBMGFPM.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Reward/Slot/Equip");
        pGVar8 = pTVar6.gameObject;
        pUVar10 = pGVar8.AddComponent<UI_PortraitInfo_Equip>();
        this.DGBNKFAGGGI = pUVar10;
        pUVar10.Init();
        pGVar8 = this.DGBNKFAGGGI.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Reward/Slot/Item");
        pUVar11 = pTVar6.GetComponent<UISprite>();
        this.NJHPCANBICL = pUVar11;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Reward/Slot/Item/Label_Info");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        this.BBKOGNLDFOP = pUVar7;
        pGVar8 = this.NJHPCANBICL.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, false);
        var cVar1 = rewardObj.mItemType;
        if ((cVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pLVar21 = rewardObj.mReward_item_obj_list;
            pUVar10 = this.DGBNKFAGGGI;
            var auStack_1a0 = pLVar21[0];
            var auStack_260 = auStack_1a0.mEquipObj;
            GStack_368 = auStack_260;
            pUVar10.SetData(GStack_368, false);
            pGVar8 = this.DGBNKFAGGGI.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pUVar3 = this.DGBNKFAGGGI.GetComponent<UIEventTrigger>();
            pLVar22 = pUVar3.onPress;
            EventDelegate.Set(pLVar22, () =>
            {
                IEnumerator routine;
                List<RewardItemObj.Item> this_01;
                EquipmentObj GStack_1f8;

                this_01 = rewardObj.mReward_item_obj_list;
                var auStack_168 = this_01[0];
                var auStack_1b0 = auStack_168.mEquipObj;
                GStack_1f8 = auStack_1b0;
                routine = this.StartEquipPopup(GStack_1f8);
                this.StartCoroutine(routine);
                return;
            });
            pLVar22 = pUVar3.onRelease;
        }
        else
        {
            if ((cVar1) == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar16 = TableManager.Instance;
                pLVar21 = rewardObj.mReward_item_obj_list;
                var auStack_1a0 = pLVar21[0];
                var auStack_260 = pTVar16.GetItemInfo(auStack_1a0.mItemObj.mId);
                var item = auStack_260;
                pTVar16 = TableManager.Instance;
                GStack_388 = pTVar16.GetCommonRscInfo(item.mCommonRscTableId);
                pUVar11 = this.NJHPCANBICL;
                pUVar14 = UIUtilityClass.LoadAtlas(GStack_388.mRsc1);
                pUVar11.atlas = pUVar14;
                this.NJHPCANBICL.spriteName = GStack_388.mRsc1_Sprite;
                pUVar7 = this.BBKOGNLDFOP;
                if ((PLKKJMFEJAA) < (1))
                {
                    pLVar21 = rewardObj.mReward_item_obj_list;
                    auStack_1a0 = pLVar21[0];
                    iStack_94 = auStack_1a0.mItemObj.mCount;
                }
                else
                {
                    iStack_94 = PLKKJMFEJAA;
                }
                pSVar12 = UtilityClass.StrFormat("x{0}", iStack_94);
                pUVar7.text = pSVar12;
                pGVar8 = this.NJHPCANBICL.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar3 = this.NJHPCANBICL.GetComponent<UIEventTrigger>();
                pLVar22 = pUVar3.onPress;
                EventDelegate.Set(pLVar22, () =>
                {
                    IEnumerator routine;
                    ItemTableStr GStack_d0;

                    var auStack_80 = item;
                    GStack_d0 = auStack_80;
                    routine = this.StartItemPopup(GStack_d0);
                    this.StartCoroutine(routine);
                    return;
                });
                pLVar22 = pUVar3.onRelease;
            }
            else
            {
                if ((cVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pLVar21 = rewardObj.mReward_item_obj_list;
                    pUVar9 = this.PDGIBBMGFPM;
                    var auStack_1a0 = pLVar21[0];
                    var auStack_260 = auStack_1a0;
                    GStack_320 = auStack_260.mCharObj;
                    pUVar9.SetData(GStack_320, GameDefine.EPARTY_TYPE.USER, null);
                    pLVar21 = rewardObj.mReward_item_obj_list;
                    pUVar7 = this.PFABKBNEAMD;
                    iStack_64 = pLVar21.Count;
                    pSVar12 = Inlined.FUN_024e61d4(iStack_64);
                    pUVar7.text = pSVar12;
                    pGVar8 = this.PDGIBBMGFPM.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pUVar3 = this.PDGIBBMGFPM.GetComponent<UIEventTrigger>();
                    pLVar22 = pUVar3.onPress;
                    EventDelegate.Set(pLVar22, () =>
                    {
                        IEnumerator routine;
                        List<RewardItemObj.Item> this_01;
                        CharacterObj GStack_2e8;
                        RewardItemObj.Item GStack_168;

                        this_01 = rewardObj.mReward_item_obj_list;
                        GStack_168 = this_01[0];
                        var auStack_228 = GStack_168;
                        GStack_2e8 = auStack_228.mCharObj;
                        routine = this.StartCharPopup(GStack_2e8);
                        this.StartCoroutine(routine);
                        return;
                    });
                    pLVar22 = pUVar3.onRelease;
                }
                else
                {
                    pTVar16 = TableManager.Instance;
                    var auStack_1a0 = pTVar16.GetGoodsTable(rewardObj.mItemType);
                    var goodsTable = auStack_1a0;
                    pTVar16 = TableManager.Instance;
                    var auStack_260 = pTVar16.GetCommonRscInfo(goodsTable.mResourceID);
                    pUVar11 = this.NJHPCANBICL;
                    pUVar14 = UIUtilityClass.LoadAtlas(auStack_260.mRsc1);
                    pUVar11.atlas = pUVar14;
                    this.NJHPCANBICL.spriteName = auStack_260.mRsc1_Sprite;
                    pSVar12 = "x{0}";
                    pUVar7 = this.BBKOGNLDFOP;
                    if ((PLKKJMFEJAA) < (1))
                    {
                        pLVar21 = rewardObj.mReward_item_obj_list;
                        PLKKJMFEJAA = pLVar21[0].mItemObj.mCount;
                    }
                    pSVar12 = UtilityClass.StrFormat(pSVar12, PLKKJMFEJAA);
                    pUVar7.text = pSVar12;
                    pGVar8 = this.NJHPCANBICL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pUVar3 = this.NJHPCANBICL.GetComponent<UIEventTrigger>();
                    pLVar22 = pUVar3.onPress;
                    EventDelegate.Set(pLVar22, () =>
                    {
                        IEnumerator routine;
                        GoodsStr GStack_c0;

                        var auStack_78 = goodsTable;
                        GStack_c0 = auStack_78;
                        routine = this.StartItemPopup_1(GStack_c0);
                        this.StartCoroutine(routine);
                        return;
                    });
                    pLVar22 = pUVar3.onRelease;
                }
            }
        }
        EventDelegate.Set(pLVar22, this.StopAllCoroutines);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Background/Button_Ok");
        var pUVar3_01 = pTVar6.GetComponent<UIButton>();
        pLVar22 = pUVar3_01.onClick;
        EventDelegate.Set(pLVar22, () =>
        {
            UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
            if (this.CMOCBFLPEFG != null)
                this.CMOCBFLPEFG.Invoke();
        });
        pTVar6 = pUVar3_01.transform;
        pTVar6 = pTVar6.Find("Label_No");
        pUVar7 = pTVar6.GetComponent<UILabel>();
        pTVar16 = TableManager.Instance;
        pSVar12 = pTVar16.GetDescription("common0001");
        pUVar7.text = pSVar12;
        SoundHelper.Play("se_ui_reward01", 0.0f);
        return;
    }

    public void Show(bool EHBAEIFKANF, Action JJLPJHIJHKJ)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        if ((JJLPJHIJHKJ) != (null))
        {
            JJLPJHIJHKJ.Invoke();
            return;
        }
        return;
    }

    public IEnumerator StartCharPopup(CharacterObj charObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int EEMBMICGNJJ;
        int OMAHPJCPLCM;
        UIManager this_00;
        UI_Popup_PlayerInfo this_01;
        WaitForSeconds pWVar3;
        CharacterObj GStack_1c0;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                EEMBMICGNJJ = charObj.mID;
                OMAHPJCPLCM = charObj.mLevel;
                var auStack_100 = charObj;
                GStack_1c0 = auStack_100;
                this_01.Init(EEMBMICGNJJ, OMAHPJCPLCM, false, GStack_1c0);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar3 = this.KDMFJOENAKA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator StartEquipPopup(EquipmentObj equipObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UI_Popup_Equip this_01;
        WaitForSeconds pWVar3;
        EquipmentObj GStack_b8;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip) as UI_Popup_Equip;
                var auStack_70 = equipObj;
                GStack_b8 = auStack_70;
                this_01.Init(GStack_b8);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar3 = this.KDMFJOENAKA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator StartItemPopup(ItemTableStr itemTable)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        byte bVar1;
        UIManager this_00;
        UI_Common_MaterialTooltip this_01;
        WaitForSeconds pWVar3;
        ItemTableStr GStack_c8;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                var auStack_78 = itemTable;
                GStack_c8 = auStack_78;
                this_01.SetData(GStack_c8);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar3 = this.KDMFJOENAKA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator StartItemPopup_1(GoodsStr GoodsTable)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIManager this_00;
        UI_Common_MaterialTooltip this_01;
        WaitForSeconds pWVar3;
        GoodsStr GStack_b8;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                var auStack_70 = GoodsTable;
                GStack_b8 = auStack_70;
                this_01.SetData_1(GStack_b8);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar3 = this.KDMFJOENAKA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetRePurchase(Action<ShopStr> DCNKHDMHMAD, ShopStr IBGOEPGMGBN)
    {
        bool bVar2;
        int JCCKOJJLIHL;
        Transform pTVar3;
        UIButton pUVar4;
        GameObject pGVar5;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        UISprite this_01;
        UserInfo pPVar11;
        TableManager this_02;
        UIAtlas LNENGBAHBKI;
        List<EventDelegate> pLVar12;

        var auStack_160 = IBGOEPGMGBN;
        var shopInfo = auStack_160;
        this.COJMJKOKPFP = DCNKHDMHMAD;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Button_Ok");
        var x = pTVar3.gameObject;
        bVar2 = x != null;
        if (bVar2)
        {
            UtilityClass.SetActiveSafe(x, false);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/UI_Popup_Reward_Btn_Ok");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        bVar2 = pUVar4 != null;
        if (bVar2)
        {
            pGVar5 = pUVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
        }
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
            if ((this.CMOCBFLPEFG) != (null))
            {
                this.CMOCBFLPEFG.Invoke();
                return;
            }
            return;
        });
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Ok");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0001");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/UI_Popup_Reward_Btn_Sell");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        bVar2 = pUVar4 != null;
        if (bVar2)
        {
            pGVar5 = pUVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
        }
        pLVar12 = pUVar4.onClick;
        EventDelegate.Set(pLVar12, () =>
        {
            UIManager this_00;
            ShopStr GStack_130;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
            if ((this.COJMJKOKPFP) != (null))
            {
                var auStack_230 = shopInfo;
                GStack_130 = auStack_230;
                this.COJMJKOKPFP.Invoke(GStack_130);
                this.COJMJKOKPFP = null;
            }
            return;
        });
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Cost");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pSVar9 = string.Format("{0}", shopInfo.mPriceValue);
        pUVar7.text = pSVar9;
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Cost/Item");
        this_01 = pTVar3.GetComponent<UISprite>();
        string pSStack_178;
        if ((EGAME_GOODS_TYPE)shopInfo.mPriceId == EGAME_GOODS_TYPE.EVENT_CASH)
        {
            pTVar8 = TableManager.Instance;
            pPVar11 = UserInfo.Instance;
            var uStack_180 = pPVar11.mEventGoodsType;
            pSVar9 = string.Format("small_event_item_{0:D2}", uStack_180);
            JCCKOJJLIHL = pTVar8.GetCommonRscUID(pSVar9);
            pTVar8 = TableManager.Instance;
            var auStack_160_00 = pTVar8.GetCommonRscInfo(JCCKOJJLIHL);
            pSVar9 = auStack_160_00.mRsc1_Sprite;
            pSStack_178 = auStack_160_00.mRsc1;
        }
        else
        {
            pTVar8 = TableManager.Instance;
            this_02 = TableManager.Instance;
            var auStack_160_00 = this_02.GetGoodsTable((EGAME_GOODS_TYPE)shopInfo.mPriceId);
            var uStack_180 = pTVar8.GetCommonRscInfo(auStack_160_00.mReward_ResourceId);
            pSVar9 = uStack_180.mRsc1_Sprite;
            pSStack_178 = uStack_180.mRsc1;
        }
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSStack_178);
        this_01.atlas = LNENGBAHBKI;
        this_01.spriteName = pSVar9;
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Buy");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0616");
        pUVar7.text = pSVar9;
        return;
    }
}