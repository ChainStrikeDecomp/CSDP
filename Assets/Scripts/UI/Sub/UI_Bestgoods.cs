using hive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Bestgoods : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private Action MLGGBJFANOP;
    private GameDefine.DisplayProductStr GKNICAHDADA;

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameInfo this_00;
        GameObject pGVar8;
        List<EventDelegate> pLVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        Vector3 VVar13;
        Vector3 VVar14;
        Vector3 VStack_90;

        pTVar2 = this.transform;
        VStack_90 = new(0.0f, 0.0f, -(300.0f));
        VVar13.y = VStack_90.y;
        VVar13.x = VStack_90.x;
        VVar13.z = VStack_90.z;
        pTVar2.localPosition = VVar13;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background");
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Button_X");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Notice");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, this.ClickWithdrawSubscription);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Per");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, this.ClickPercentageSubscription);
        pTVar2 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0050");
        pUVar5.text = pSVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice/Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0032");
        pUVar5.text = pSVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Notice/Label_Notice");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0033");
        pUVar5.text = pSVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Per/Label_Notice");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common2014");
        pUVar5.text = pSVar7;
        pTVar2 = this.JJMOAMBLDHO.Find("Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("event_chapterclear_10");
        pUVar5.text = pSVar7;
        pTVar6 = TableManager.Instance;
        bVar1 = pTVar6.IsBlockedFunctionControl("Disable_Bestgoods_Toggle");
        if (!(bVar1))
        {
            pTVar2 = this.JJMOAMBLDHO.Find("Label/Hide");
            var pUVar3_00 = pTVar2.GetComponent<UIToggle>();
            pLVar9 = pUVar3_00.onChange;
            EventDelegate.Set(pLVar9, () =>
            {
                bool bVar1;
                Transform this_00;
                UIToggle this_01;

                this_00 = this.JJMOAMBLDHO.Find("Label/Hide");
                this_01 = this_00.GetComponent<UIToggle>();
                bVar1 = this_01.value;
                if (bVar1)
                {
                    this.ClickBack();
                    return;
                }
                return;
            });
        }
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsUseWithdrawOffer();
        var pUVar3_01 = this.JJMOAMBLDHO.GetComponent<UISprite>();
        pUVar3_01.enabled = bVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Background2");
        pGVar8 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, !bVar1);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Notice");
        pGVar8 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar8, bVar1);
        pTVar2 = this.JJMOAMBLDHO.Find("Label");
        pTVar2 = pTVar2.transform;
        VVar13 = pTVar2.localPosition;
        if (bVar1)
        {
            VVar14 = Vector3.zero;
            fVar10 = VVar14.x;
            fVar11 = VVar14.y;
            fVar12 = VVar14.z;
        }
        else
        {
            VStack_90 = new(0.0f, 70.0f, 0.0f);
            fVar10 = VStack_90.x;
            fVar11 = VStack_90.y;
            fVar12 = VStack_90.z;
        }
        VVar14.y = fVar11;
        VVar14.x = fVar10;
        VVar14.z = fVar12;
        VVar13 = VVar13 + VVar14;
        pTVar2.localPosition = VVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("Goods/Group_New/Img_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickPercentageSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.SummonProbability, PromotionCustomType.VIEW);
        return;
    }

    public void ClickBack()
    {
        GameInfo this_00;
        UIManager this_01;

        this_00 = GameInfo.Instance;
        var pIStack_60 = this.GKNICAHDADA;
        this_00.SaveLobbygoodsNewInfo(pIStack_60);
        this.CheckHideToggle();
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Bestgoods);
        if ((this.MLGGBJFANOP) != (null))
        {
            this.MLGGBJFANOP.Invoke();
        }
        return;
    }

    public void ClickWithdrawSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.ShopWithdrawal, PromotionCustomType.VIEW);
        return;
    }

    public void Set(DisplayProductStr PHFCJHJPNFN, Action CLMJEMIFADL)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        bool bVar5;
        int iVar6;
        int iVar7;
        int iVar9;
        int uVar10;
        GameObject BGPFPBHEKJL;
        TableManager pTVar12;
        UserInfo this_01;
        UISprite this_02;
        UIAtlas LNENGBAHBKI;
        string pSVar14;
        GameObject pGVar15;
        UILabel this_03;
        int[] obj;
        DateTime d2;
        GameInfo this_05;
        List<InnerPackageDataStr> this_06;
        TimeSpan t1;
        Transform pTVar17;
        List<int> pLVar18;
        int iVar20;
        PackageStr GVar21;
        DisplayProductStr GStack_b70;
       
        iVar6 = PHFCJHJPNFN.mOrder;
        iVar7 = PHFCJHJPNFN.mType;
        iVar9 = PHFCJHJPNFN.mId;
        iVar1 = PHFCJHJPNFN.mBannerType;
        pLVar18 = PHFCJHJPNFN.mShopIdList;
        iVar2 = PHFCJHJPNFN.mLobbyOrder;
        iVar3 = PHFCJHJPNFN.mNewIconId;
        pTVar17 = this.JJMOAMBLDHO;
        this.MLGGBJFANOP = CLMJEMIFADL;
        this.GKNICAHDADA.mOrder = iVar6;
        this.GKNICAHDADA.mType = iVar7;
        this.GKNICAHDADA.mId = iVar9;
        this.GKNICAHDADA.mBannerType = iVar1;
        this.GKNICAHDADA.mShopIdList = pLVar18;
        this.GKNICAHDADA.mLobbyOrder = iVar2;
        this.GKNICAHDADA.mNewIconId = iVar3;
        var pOVar11 = pTVar17.Find("Goods");
        var subTr = pOVar11;
        pTVar17 = pOVar11.Find("Group_New");
        BGPFPBHEKJL = pTVar17.gameObject;
        pTVar12 = TableManager.Instance;
        pLVar18 = this.GKNICAHDADA.mShopIdList;
        iVar6 = pLVar18[0];
        var auStack_330 = pTVar12.GetShopTable(iVar6);
        iVar4 = auStack_330.mId;
        iVar6 = (int)auStack_330.mShopType;
        this_01 = UserInfo.Instance;
        var GStack_390 = PHFCJHJPNFN;
        var uStack_350 = GStack_390;
        var GStack_370 = this_01.GetShopObj_1(GStack_390);
        pTVar12 = TableManager.Instance;
        var GStack_448 = pTVar12.GetPackageRscTable(auStack_330.mPackageRsc);
        var auStack_218 = GStack_448;
        pTVar12 = TableManager.Instance;
        iVar7 = Inlined.FUN_01b27354(auStack_218);
        var GStack_468 = pTVar12.GetCommonRscInfo(iVar7);
        this_02 = subTr.GetComponent<UISprite>();
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_468.mRsc1);
        this_02.atlas = LNENGBAHBKI;
        this_02.spriteName = GStack_468.mRsc1_Sprite;
        pTVar12 = TableManager.Instance;
        var iStack_46c = auStack_330.mRepeatPurchaseLimit;
        pSVar14 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iStack_46c);
        pSVar14 = pTVar12.GetDescription(pSVar14);
        pTVar17 = subTr.Find("Purchasing_Limit");
        pGVar15 = pTVar17.gameObject;
        bVar5 = string.IsNullOrEmpty(pSVar14);
        UtilityClass.SetActiveSafe(pGVar15, !bVar5);
        bVar5 = string.IsNullOrEmpty(pSVar14);
        if (bVar5)
        {
            pTVar17 = subTr.Find("Purchasing_Limit/Label");
            this_03 = pTVar17.GetComponent<UILabel>();
            pSVar14 = string.Empty;
        }
        else
        {
            iVar20 = 0;
            if ((GStack_370.mId) != (0))
            {
                iVar20 = GStack_370.mPurchaseCount;
            }
            pTVar17 = subTr.Find("Purchasing_Limit/Label");
            this_03 = pTVar17.GetComponent<UILabel>();
            pSVar14 = UtilityClass.StrFormat_1(pSVar14, auStack_330.mRepeatPurchaseCount, (auStack_330.mRepeatPurchaseCount) - (iVar20));
        }
        this_03.text = pSVar14;
        obj = new int[3];
        if ((auStack_330.mDisplayCondition) < (1))
        {
            bVar5 = auStack_330.mDisplayEndTime.Equals(String.Empty);
            if (!(bVar5))
            {
                pSVar14 = auStack_330.mDisplayEndTime.Substring(0, 4);
                iVar7 = int.Parse(pSVar14);
                pSVar14 = auStack_330.mDisplayEndTime.Substring(4, 2);
                iVar9 = int.Parse(pSVar14);
                pSVar14 = auStack_330.mDisplayEndTime.Substring(6, 2);
                uVar10 = int.Parse(pSVar14);
                DateTime auStack_330_00 = new();
                Inlined.FUN_013a39e8(ref auStack_330_00, iVar7, iVar9, 0);
                d2 = ServerTimeInfo.GetServerCurrentTime(true);
                var TStack_228 = auStack_330_00 - d2;
                var uVar8 = Inlined.FUN_00fafb4c(TStack_228);
                obj[0] = uVar8;
                uVar8 = Inlined.FUN_00fafb78(TStack_228);
                obj[1] = uVar8;
                uVar8 = Inlined.FUN_00fafbc0(TStack_228);
                obj[2] = uVar8;
                t1 = TStack_228;
                bVar5 = t1 < TimeSpan.Zero;
                if (!(bVar5))
                {
                    UI_Bestgoods_c_DisplayClass4_0__Set_b__0(obj, subTr);
                    goto joined_r0x01999b30;
                }
            }
        }
        else if (GStack_370.mId == iVar4)
        {
            var TStack_220 = ServerTimeInfo.GetRemainTime(GStack_370.mDisplayEndtime);
            var uVar8 = Inlined.FUN_00fafb4c(TStack_220);
            obj[0] = uVar8;
            uVar8 = Inlined.FUN_00fafb78(TStack_220);
            obj[1] = uVar8;
            uVar8 = Inlined.FUN_00fafbc0(TStack_220);
            obj[2] = uVar8;
            t1 = TStack_220;
            bVar5 = t1 < TimeSpan.Zero;
            if (!(bVar5))
            {
                UI_Bestgoods_c_DisplayClass4_0__Set_b__0(obj, subTr);
                goto joined_r0x01999b30;
            }
        }
        pTVar17 = subTr.Find("Time_Limit");
        pGVar15 = pTVar17.gameObject;
        UtilityClass.SetActiveSafe(pGVar15, false);
    joined_r0x01999b30:
        pTVar17 = subTr.Find("item_default");
        pGVar15 = pTVar17.gameObject;
        pGVar15.SetActive(false);
        pTVar17 = subTr.Find("item_fourGroup");
        pGVar15 = pTVar17.gameObject;
        pGVar15.SetActive(false);
        pTVar17 = subTr.Find("item_legendEquipSet");
        pGVar15 = pTVar17.gameObject;
        pGVar15.SetActive(false);
        pTVar17 = subTr.Find("item_legendRelicSet");
        pGVar15 = pTVar17.gameObject;
        if ((pGVar15) != (null))
        {
            pGVar15.SetActive(false);
            pTVar17 = subTr.Find("item_Char");
            pGVar15 = pTVar17.gameObject;
            pGVar15.SetActive(false);
            iVar20 = 0;
            while (true)
            {
                iVar7 = subTr.childCount;
                if ((iVar7) <= (iVar20))
                {
                    break;
                }
                pSVar14 = string.Format("Group_Form{0}", iVar20);
                pTVar17 = subTr.Find(pSVar14);
                bVar5 = pTVar17 != null;
                if (bVar5)
                {
                    pTVar17 = subTr.Find(pSVar14);
                    pGVar15 = pTVar17.gameObject;
                    UtilityClass.SetActiveSafe(pGVar15, false);
                }
                iVar20 = (iVar20) + (1);
            }
            switch (PHFCJHJPNFN.mBannerType)
            {
                case 0:
                    pTVar12 = TableManager.Instance;
                    GVar21 = pTVar12.GetPackageTable(auStack_330.mPackageId);
                    this_06 = GVar21.mRewards;
                    if ((((this_06) == (null)) || this_06.Count < 1 || this_06[0].mFormType == 0))
                    {
                        var GStack_5b0 = PHFCJHJPNFN;
                        pOVar11 = subTr;
                        var auStack_6b0 = auStack_330;
                        this.SetDefaultBanner(pOVar11, GStack_5b0, auStack_6b0);
                    }
                    else
                    {
                        var GStack_490 = PHFCJHJPNFN;
                        pOVar11 = subTr;
                        var auStack_590 = auStack_330;
                        this.SetProductByTable(pOVar11, GStack_490, auStack_590, this_06);
                    }
                    break;
                case 1:
                    var GStack_6d0 = PHFCJHJPNFN;
                    // TODO: not confirmed if the third param here is correct.
                    // it might be intended to be null/new().
                    this.SetFourGroupBanner(subTr, GStack_6d0, new());
                    break;
                case 2:
                    var GStack_6f0 = PHFCJHJPNFN;
                    pOVar11 = subTr;
                    var auStack_7f0 = auStack_330;
                    this.SetLegenEquipBanner(pOVar11, GStack_6f0, auStack_7f0);
                    break;
                case 3:
                    var GStack_810 = PHFCJHJPNFN;
                    pOVar11 = subTr;
                    var auStack_910 = auStack_330;
                    this.SetLegendRelicBanner(pOVar11, GStack_810, auStack_910);
                    break;
                case 4:
                    var GStack_930 = PHFCJHJPNFN;
                    pOVar11 = subTr;
                    var auStack_a30 = auStack_330;
                    this.SetDirectionBanner(pOVar11, GStack_930, auStack_a30);
                    break;
                case 6:
                    var GStack_a50 = PHFCJHJPNFN;
                    pOVar11 = subTr;
                    var auStack_b50 = auStack_330;
                    this.SetCharBanner(pOVar11, GStack_a50, auStack_b50);
                    break;
            }
            this_05 = GameInfo.Instance;
            GStack_b70 = PHFCJHJPNFN;
            bVar5 = this_05.CheckLobbyShopNewBanner(GStack_b70);
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar5);
            return;
        }
    }

    private void UI_Bestgoods_c_DisplayClass4_0__Set_b__0(int[] OGFHHMALCKM, Transform subTr)
    {
        bool bVar1;
        TableManager pTVar3;
        string pSVar4;
        string pSVar8;
        Transform pTVar9;
        GameObject BGPFPBHEKJL;
        UILabel this_00;
        int uVar10;
        int iStack_64;

        pSVar8 = string.Empty;
        var plVar2 = new string[3];
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0043");
        plVar2[0] = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0044");
        plVar2[1] = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0045");
        plVar2[2] = pSVar4;
        uVar10 = 0;
        while (true)
        {
            if ((plVar2.Length) <= (uVar10))
            {
                break;
            }
            if ((0) < (OGFHHMALCKM[uVar10]))
            {
                iStack_64 = OGFHHMALCKM[uVar10];
                pSVar8 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar8, iStack_64, plVar2[uVar10]);
            }
            uVar10 = (uVar10) + (1);
        }
        var uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[0], 0);
        if (uVar7)
        {
            uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[1], 0);
            if (uVar7)
            {
                uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[2], 0);
                if (uVar7)
                {
                    pTVar3 = TableManager.Instance;
                    pSVar8 = pTVar3.GetDescription("game_option_097");
                    pSVar8 = UtilityClass.StrFormat(" {0}", pSVar8);
                }
            }
        }
        pTVar9 = subTr.Find("Time_Limit");
        BGPFPBHEKJL = pTVar9.gameObject;
        bVar1 = string.IsNullOrEmpty(pSVar8);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
        pTVar9 = subTr.Find("Time_Limit/Label");
        this_00 = pTVar9.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0016");
        pSVar8 = UtilityClass.StrFormat_1("{0}{1}", pSVar4, pSVar8);
        this_00.text = pSVar8;
        return;
    }

    public void CheckHideToggle()
    {
        bool bVar1;
        Transform this_00;
        UIToggle this_01;
        GameInfo this_02;
        MethodInfo extraout_x1;

        this_00 = this.JJMOAMBLDHO.Find("Label/Hide");
        this_01 = this_00.GetComponent<UIToggle>();
        bVar1 = this_01.value;
        if (!(bVar1))
        {
            return;
        }
        this_02 = GameInfo.Instance;
        this_02.SetHideBestgoods(this.GKNICAHDADA.mId);
        return;
    }

    public void SetDefaultBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        Transform pTVar4;
        GameObject pGVar5;
        string pSVar7;
        Transform this_01;
        UILabel this_02;
        UIButton pUVar8;
        UILabel this_03;
        string DHMGBMLFDAK;
        TableManager this_04;
        List<EventDelegate> GKMEFHBPPKM;
        int iVar9;

        var pMStack_80 = PHFCJHJPNFN;
        var productStr = pMStack_80;
        var uStack_180 = FFMDEOBDBOE;
        var shopStr = uStack_180;
        pTVar4 = OHJPMCMDAFE.Find("item_default");
        pGVar5 = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        iVar9 = 0;
        do
        {
            while (true)
            {
                iVar1 = (iVar9) + (1);
                pSVar7 = UtilityClass.StrFormat("item_default/Label_{0}", iVar1);
                pTVar4 = OHJPMCMDAFE.Find(pSVar7);
                this_01 = pTVar4.Find("Buy");
                this_02 = this_01.GetComponent<UILabel>();
                bVar3 = pTVar4 != null;
                if (bVar3)
                {
                    break;
                }
                iVar9 = iVar1;
                if ((2) < (iVar1))
                {
                    return;
                }
            }
            iVar2 = shopStr.mPricePos;
            pGVar5 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, (iVar1) == (iVar2));
            pGVar5 = this_02.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, (iVar1) == (iVar2));
            pUVar8 = pTVar4.GetComponent<UIButton>();
            pUVar8.enabled = (iVar1) == (iVar2);
            var pUVar8_00 = pTVar4.GetComponent<BoxCollider>();
            pUVar8_00.enabled = (iVar1) == (iVar2);
            if ((iVar1) != (iVar2))
            {
                iVar9 = iVar1;
                if ((2) < (iVar1))
                {
                    return;
                }
                continue;
            }
            this_03 = pTVar4.GetComponent<UILabel>();
            pSVar7 = Inlined.FUN_01b280a4(shopStr);
            DHMGBMLFDAK = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
            pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, DHMGBMLFDAK);
            this_03.text = pSVar7;
            this_04 = TableManager.Instance;
            pSVar7 = this_04.GetDescription("shop0046");
            this_02.text = pSVar7;
            pUVar8 = pTVar4.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar8.onClick;
            iVar9 = (iVar9) + (1);
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                ShopStr GStack_260;
                DisplayProductStr GStack_160;

                var uStack_40 = productStr;
                var auStack_140 = shopStr;
                GStack_160 = uStack_40;
                GStack_260 = auStack_140;
                this.BuyAction(GStack_160, GStack_260);
                return;
            });
            if ((2) < (iVar9))
            {
                return;
            }
        } while (true);
    }

    public void SetCharBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton this_01;
        UIButton this_02;
        UILabel pUVar3;
        string pSVar4;
        string DHMGBMLFDAK;
        TableManager pTVar5;
        List<EventDelegate> pLVar7;

        var uStack_70 = PHFCJHJPNFN;
        var tr = OHJPMCMDAFE;
        var ppMVar8 = tr;
        var productStr = PHFCJHJPNFN;
        pTVar1 = OHJPMCMDAFE.Find("item_Char");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = ppMVar8.Find("item_Char/Group_Char_Slot");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar8.Find("item_Char/UI_Shop_Btn_Select");
        this_01 = pTVar1.GetComponent<UIButton>();
        pTVar1 = ppMVar8.Find("item_Char/UI_Shop_Btn_Buy");
        this_02 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this_02.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_01b280a4(FFMDEOBDBOE);
        var dStack_78 = FFMDEOBDBOE.mPriceValue;
        DHMGBMLFDAK = UtilityClass.StrFormat("${0}", dStack_78);
        pSVar4 = HiveV4Info.GetShopDisplayPrice(pSVar4, DHMGBMLFDAK);
        pUVar3.text = pSVar4;
        pTVar1 = this_02.transform;
        pTVar1 = pTVar1.Find("Label/Buy");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("shop0046");
        pUVar3.text = pSVar4;
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar4 = pTVar5.GetDescription("shop_10051_desc_2");
        pUVar3.text = pSVar4;
        var ShopStr_Selected = new ShopStr();
        pLVar7 = this_01.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            Transform OHJPMCMDAFE;
            DisplayProductStr GStack_b0;

            GStack_b0 = productStr;
            OHJPMCMDAFE = tr;
            this.OpenCharSelectAction(GStack_b0, OHJPMCMDAFE, (ShopStr IHDIMAPMCNH) =>
            {
                ShopStr_Selected = IHDIMAPMCNH;
                return;
            });
            return;
        });
        pLVar7 = this_02.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            ShopStr GStack_260;
            DisplayProductStr GStack_160;

            var uStack_40 = productStr;
            var auStack_140 = ShopStr_Selected;
            GStack_160 = uStack_40;
            GStack_260 = auStack_140;
            this.BuyCharAction(GStack_160, GStack_260);
            return;
        });
        return;
    }

    public void SetDirectionBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        Transform pTVar1;
        GameObject pGVar2;
        string pSVar4;
        UIButton this_01;
        UIButton this_02;
        UILabel pUVar5;
        TableManager pTVar6;
        string DHMGBMLFDAK;
        List<EventDelegate> pLVar8;
        int iVar9;

        var uStack_80 = PHFCJHJPNFN;
        var productStr = uStack_80;
        pTVar1 = OHJPMCMDAFE.Find("Item_Direction");
        var tfParent = pTVar1;
        pGVar2 = pTVar1.gameObject;
        iVar9 = 1;
        pGVar2.SetActive(true);
        pTVar1 = tfParent;
        do
        {
            pSVar4 = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", iVar9);
            pTVar1 = pTVar1.Find(pSVar4);
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pTVar1 = tfParent;
            iVar9 = (iVar9) + (1);
        } while ((iVar9) != (6));
        pTVar1 = pTVar1.Find("Group_Book_Img");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(false);
        pTVar1 = tfParent.Find("UI_Limitedgoods_Direction_Btn_Select");
        this_01 = pTVar1.GetComponent<UIButton>();
        pTVar1 = tfParent.Find("UI_Limitedgoods_Direction_Btn_Buy");
        this_02 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Group_Direction");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(false);
        pTVar1 = this_01.transform;
        pTVar1 = pTVar1.Find("Label_Select");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar4 = pTVar6.GetDescription("shop0059");
        pUVar5.text = pSVar4;
        pTVar1 = this_02.transform;
        pTVar1 = pTVar1.Find("Label_Price");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_01b280a4(FFMDEOBDBOE);
        DHMGBMLFDAK = UtilityClass.StrFormat("${0}", FFMDEOBDBOE.mPriceValue);
        pSVar4 = HiveV4Info.GetShopDisplayPrice(pSVar4, DHMGBMLFDAK);
        pUVar5.text = pSVar4;
        pTVar1 = this_02.transform;
        pTVar1 = pTVar1.Find("Label_Buy");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar4 = pTVar6.GetDescription("shop0046");
        pUVar5.text = pSVar4;
        pLVar8 = this_01.onClick;
        EventDelegate.Set(pLVar8, () =>
        {
            this.OpenDirectionSelectAction(tfParent);
            return;
        });
        pLVar8 = this_02.onClick;
        EventDelegate.Set(pLVar8, () =>
        {
            DisplayProductStr GStack_60;

            GStack_60 = productStr;
            this.BuyDirectionAction(GStack_60, tfParent);
            return;
        });
        return;
    }

    public void SetFourGroupBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        int EJKBEAJPKCJ;
        Transform pTVar1;
        GameObject pGVar2;
        TableManager pTVar3;
        string pSVar5;
        Transform pTVar6;
        UILabel pUVar7;
        string DHMGBMLFDAK;
        UIButton pUVar8;
        int index;
        List<EventDelegate> GKMEFHBPPKM;
        List<int> this_03;

        var auStack_160 = PHFCJHJPNFN;
        var productStr = auStack_160;
        pTVar1 = OHJPMCMDAFE.Find("item_fourGroup");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        index = 0;
        while (true)
        {
            pTVar3 = TableManager.Instance;
            this_03 = productStr.mShopIdList;
            EJKBEAJPKCJ = this_03[index];
            var auStack_160_00 = pTVar3.GetShopTable(EJKBEAJPKCJ);
            var childShopStr = auStack_160_00;
            var iStack_164 = auStack_160_00.mPricePos + (-(3));
            pSVar5 = UtilityClass.StrFormat("item_fourGroup/Btn_Buy0{0}", iStack_164);
            pTVar1 = OHJPMCMDAFE.Find(pSVar5);
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pTVar6 = pTVar1.Find("Label_Notice");
            pUVar7 = pTVar6.GetComponent<UILabel>();
            pSVar5 = Inlined.FUN_01b280a4(childShopStr);
            DHMGBMLFDAK = UtilityClass.StrFormat("${0}", childShopStr.mPriceValue);
            pSVar5 = HiveV4Info.GetShopDisplayPrice(pSVar5, DHMGBMLFDAK);
            pUVar7.text = pSVar5;
            pTVar6 = pTVar1.Find("Label_Notice/Buy");
            if ((pTVar6) == (null))
            {
                break;
            }
            pGVar2 = pTVar6.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pTVar6 = pTVar1.Find("Label_Notice/Buy");
            pUVar7 = pTVar6.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("shop0046");
            pUVar7.text = pSVar5;
            pUVar8 = pTVar1.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar8.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                ShopStr GStack_270;
                DisplayProductStr GStack_170;

                var uStack_50 = productStr;
                var auStack_150 = childShopStr;
                GStack_170 = uStack_50;
                GStack_270 = auStack_150;
                this.BuyAction(GStack_170, GStack_270);
                return;
            });
            index = (index) + (1);
            if ((index) == (4))
            {
                return;
            }
        }
    }

    public void SetLegendRelicBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        string DHMGBMLFDAK;
        List<EventDelegate> pLVar10;
        int iVar11;
        
        var tr = OHJPMCMDAFE;
        var ppMVar12 = tr;
        var uStack_80 = PHFCJHJPNFN;
        var productStr = uStack_80;
        pTVar1 = OHJPMCMDAFE.Find("item_legendRelicSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = ppMVar12.Find("item_legendRelicSet/Group_Relic_Slot");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        iVar11 = 1;
        while (true)
        {
            pTVar1 = ppMVar12;
            if ((0xb) < ((iVar11) + (-(1))))
            {
                break;
            }
            pSVar7 = UtilityClass.StrFormat("item_legendRelicSet/Group_Relic_Slot/Icon_Relic{0:D2}", iVar11);
            pTVar1 = pTVar1.Find(pSVar7);
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            iVar11 = (iVar11) + (1);
        }
        pTVar1 = pTVar1.Find("item_legendRelicSet/Btn_Select");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = ppMVar12.Find("item_legendRelicSet/Btn_Buy");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pTVar1 = ppMVar12.Find("item_legendRelicSet/Btn_Select/Label_Notice");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0041");
        pUVar5.text = pSVar7;
        pTVar1 = ppMVar12.Find("item_legendRelicSet/Btn_Buy/Label_Notice");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar7 = Inlined.FUN_01b280a4(FFMDEOBDBOE);
        DHMGBMLFDAK = UtilityClass.StrFormat("${0}", FFMDEOBDBOE.mPriceValue);
        pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, DHMGBMLFDAK);
        pUVar5.text = pSVar7;
        pTVar1 = ppMVar12.Find("item_legendRelicSet/Btn_Buy/Label_Notice/Buy");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0046");
        pUVar5.text = pSVar7;
        pLVar10 = pUVar3.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            this.OpenRelicSelectAction(tr);
            return;
        });
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            DisplayProductStr GStack_60;

            GStack_60 = productStr;
            this.BuySetRelicAction(GStack_60, tr);
            return;
        });
        return;
    }

    public void SetLegenEquipBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        string DHMGBMLFDAK;
        List<EventDelegate> pLVar10;
        int iVar11;
        
        var tr = OHJPMCMDAFE;
        var ppMVar12 = tr;
        var uStack_80 = PHFCJHJPNFN;
        var productStr = uStack_80;
        pTVar1 = OHJPMCMDAFE.Find("item_legendEquipSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = ppMVar12.Find("item_legendEquipSet/Icon_Equip_Active");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        iVar11 = 1;
        while (true)
        {
            pTVar1 = ppMVar12;
            if ((0xb) < ((iVar11) + (-(1))))
            {
                break;
            }
            pSVar7 = UtilityClass.StrFormat("item_legendEquipSet/Icon_Equip_Active/Icon_Set{0:D2}", iVar11);
            pTVar1 = pTVar1.Find(pSVar7);
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            iVar11 = (iVar11) + (1);
        }
        pTVar1 = pTVar1.Find("item_legendEquipSet/Btn_Select");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = ppMVar12.Find("item_legendEquipSet/Btn_Buy");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pTVar1 = ppMVar12.Find("item_legendEquipSet/Btn_Select/Label_Notice");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0041");
        pUVar5.text = pSVar7;
        pTVar1 = ppMVar12.Find("item_legendEquipSet/Btn_Buy/Label_Notice");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar7 = Inlined.FUN_01b280a4(FFMDEOBDBOE);
        DHMGBMLFDAK = UtilityClass.StrFormat("${0}", FFMDEOBDBOE.mPriceValue);
        pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, DHMGBMLFDAK);
        pUVar5.text = pSVar7;
        pTVar1 = ppMVar12.Find("item_legendEquipSet/Btn_Buy/Label_Notice/Buy");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("shop0046");
        pUVar5.text = pSVar7;
        pLVar10 = pUVar3.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            this.OpenEquipSelectAction(tr);
            return;
        });
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            DisplayProductStr GStack_60;

            GStack_60 = productStr;
            this.BuySetEquipAction(GStack_60, tr);
            return;
        });
        return;
    }

    public void SetProductByTable(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE, List<InnerPackageDataStr> FFJKAOMOAOO)
    {
        int iVar1;
        int iVar2;
        int uVar3;
        bool bVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string pSVar11;
        Transform this_00;
        GameObject pGVar12;
        Transform pTVar13;
        Transform this_01;
        UILabel pUVar14;
        UIButton pUVar15;
        UILabel this_02;
        string pSVar16;
        TableManager pTVar17;
        List<RewardTableStr> pLVar18;
        UIAtlas LNENGBAHBKI;
        string ppSVar27;
        List<EventDelegate> pLVar28;
        UISprite this_05;
        int uVar31;

        var auStack_140 = PHFCJHJPNFN;
        var productStr = auStack_140;
        var uStack_240 = FFMDEOBDBOE;
        var shopStr = uStack_240;
        var GStack_258 = FFJKAOMOAOO[0];
        var iStack_25c = GStack_258.mFormType;
        pSVar11 = string.Format("Group_Form{0}", iStack_25c);
        this_00 = OHJPMCMDAFE.Find(pSVar11);
        pGVar12 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar12, true);
        pTVar13 = OHJPMCMDAFE.Find("item_default");
        pGVar12 = pTVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar12, true);
        iVar6 = 0;
        do
        {
            while (true)
            {
                iVar1 = (iVar6) + (1);
                pSVar11 = UtilityClass.StrFormat("item_default/Label_{0}", iVar1);
                pTVar13 = OHJPMCMDAFE.Find(pSVar11);
                this_01 = pTVar13.Find("Buy");
                pUVar14 = this_01.GetComponent<UILabel>();
                bVar5 = pTVar13 != null;
                if (bVar5)
                {
                    break;
                }
                iVar6 = iVar1;
                if ((2) < (iVar1))
                {
                    goto LAB_0199a6d4;
                }
            }
            iVar2 = shopStr.mPricePos;
            pGVar12 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, (iVar1) == (iVar2));
            pGVar12 = pUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, (iVar1) == (iVar2));
            pUVar15 = pTVar13.GetComponent<UIButton>();
            pUVar15.enabled = (iVar1) == (iVar2);
            var pUVar15_00 = pTVar13.GetComponent<BoxCollider>();
            pUVar15_00.enabled = (iVar1) == (iVar2);
            if ((iVar1) != (iVar2))
            {
                iVar6 = iVar1;
                if ((2) < (iVar1))
                {
                    goto LAB_0199a6d4;
                }
                continue;
            }
            this_02 = pTVar13.GetComponent<UILabel>();
            pSVar11 = Inlined.FUN_01b280a4(shopStr);
            pSVar16 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
            pSVar11 = HiveV4Info.GetShopDisplayPrice(pSVar11, pSVar16);
            this_02.text = pSVar11;
            pTVar17 = TableManager.Instance;
            pSVar11 = pTVar17.GetDescription("shop0046");
            pUVar14.text = pSVar11;
            pUVar15 = pTVar13.GetComponent<UIButton>();
            pLVar28 = pUVar15.onClick;
            iVar6 = (iVar6) + (1);
            EventDelegate.Set(pLVar28, () =>
            {
                ShopStr GStack_260;
                DisplayProductStr GStack_160;

                var uStack_40 = productStr;
                var auStack_140 = shopStr;
                GStack_260 = auStack_140;
                GStack_160 = uStack_40;
                this.BuyAction(GStack_160, GStack_260);
                return;
            });
        } while ((iVar6) < (3));
    LAB_0199a6d4:
        pTVar13 = this_00.Find("product_title");
        pUVar14 = pTVar13.GetComponent<UILabel>();
        pUVar14.text = shopStr.mProductTitle;
        pTVar13 = this_00.Find("product_description");
        pUVar14 = pTVar13.GetComponent<UILabel>();
        pUVar14.text = shopStr.mProductDescription;
        pTVar13 = this_00.Find("product_description_2");
        bVar5 = pTVar13 != null;
        if (bVar5)
        {
            pTVar13 = this_00.Find("product_description_2");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pUVar14.text = shopStr.mProductDescription2;
        }
        pTVar13 = this_00.Find("product_description_3");
        bVar5 = pTVar13 != null;
        if (bVar5)
        {
            pTVar13 = this_00.Find("product_description_3");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pUVar14.text = shopStr.mProductDescription3;
        }
        if ((GStack_258.mFormType) == (0xb))
        {
            var auStack_140_00 = FFJKAOMOAOO[0];
            iVar8 = auStack_140_00.mRewardTableID;
            iVar7 = auStack_140_00.mRandomBoxId;
            pTVar17 = TableManager.Instance;
            pLVar18 = pTVar17.GetRewardTable(iVar8);
            var uStack_240_00 = pLVar18[0];
            pTVar13 = this_00.Find("Group1/Label_Name");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pTVar17 = TableManager.Instance;
            pSVar11 = pTVar17.GetDescription(uStack_240_00.mTitle);
            pUVar14.text = pSVar11;
            pTVar13 = this_00.Find("Group1/Label_Price");
            if ((uStack_240_00.mReward_value) == (0))
            {
                pGVar12 = pTVar13.gameObject;
                UtilityClass.SetActiveSafe(pGVar12, false);
            }
            else
            {
                pUVar14 = pTVar13.GetComponent<UILabel>();
                pSVar11 = UtilityClass.StrFormat("x{0}", uStack_240_00.mReward_value);
                pUVar14.text = pSVar11;
            }
            var pOVar22 = new List<RandomBoxItemInfo>();
            var list = pOVar22;
            var GKMEFHBPPKM = list;
            pTVar17 = TableManager.Instance;
            pTVar17.GetRandomboxList(iVar7, out GKMEFHBPPKM);
            iVar8 = GKMEFHBPPKM.Count;
            var plVar23 = new UIButton[iVar8];
            uVar31 = 0;
            while (true)
            {
                iVar8 = GKMEFHBPPKM.Count;
                if ((iVar8) <= (uVar31))
                {
                    break;
                }
                var index = uVar31;
                pSVar11 = string.Format("Collider_{0}", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                pUVar15 = pTVar13.GetComponent<UIButton>();
                plVar23[uVar31] = pUVar15;
                uVar3 = index;
                pLVar28 = plVar23[uVar3].onClick;
                EventDelegate.Set(pLVar28, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    List<RandomBoxItemInfo> this_02;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    this_02 = list;
                    if ((this_02) != (null))
                    {
                        var auStack_50 = this_02[index];
                        var auStack_70 = auStack_50;
                        this_01.SetData_2(auStack_70);
                        return;
                    }
                });
                uVar31 = (uVar31) + (1);
            }
        }
        else
        {
            iVar8 = FFJKAOMOAOO.Count;
            var plVar23 = new UISprite[iVar8];
            iVar8 = FFJKAOMOAOO.Count;
            var plVar19 = new UILabel[iVar8];
            iVar8 = FFJKAOMOAOO.Count;
            var plVar20 = new UILabel[iVar8];
            iVar6 = 0;
            while (true)
            {
                var i = iVar6;
                iVar8 = FFJKAOMOAOO.Count;
                if ((iVar8) <= (iVar6))
                {
                    break;
                }
                if (GStack_258.mFormType == 9 || GStack_258.mFormType == 10)
                {
                    ppSVar27 = "Group{0}/Group_Img/Item";
                }
                else
                {
                    ppSVar27 = "Group{0}/Item";
                }
                pSVar11 = string.Format(ppSVar27, i + 1);
                uVar31 = i;
                int lVar24;
                UISprite pUVar15_00 = null;
                if (((GStack_258.mFormType) == (9)) && ((uVar31) == (0)))
                {
                    lVar24 = 0;
                    pUVar15_00 = null;
                }
                else
                {
                    lVar24 = uVar31;
                    var uStack_240_00 = FFJKAOMOAOO[uVar31];
                    if ((uStack_240_00.mButtonOrder) == (0))
                    {
                        pUVar15_00 = null;
                    }
                    else
                    {
                        pTVar13 = this_00.Find(pSVar11);
                        pUVar15_00 = pTVar13.GetComponent<UISprite>();
                    }
                }
                plVar23[lVar24] = pUVar15_00;
                uVar31 = i;
                pSVar11 = string.Format("Group{0}/Label_Name", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                bVar5 = pTVar13 != null;
                UILabel pUVar15_01 = null;
                if (bVar5)
                {
                    pSVar11 = string.Format("Group{0}/Label_Name", i + 1);
                    pTVar13 = this_00.Find(pSVar11);
                    pUVar15_01 = pTVar13.GetComponent<UILabel>();
                }
                plVar19[uVar31] = pUVar15_01;
                uVar31 = i;
                pSVar11 = string.Format("Group{0}/Label_Price", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                bVar5 = pTVar13 != null;
                pUVar15_01 = null;
                if (bVar5)
                {
                    pSVar11 = string.Format("Group{0}/Label_Price", i + 1);
                    pTVar13 = this_00.Find(pSVar11);
                    pUVar15_01 = pTVar13.GetComponent<UILabel>();
                }
                plVar20[(uVar31) + (4)] = pUVar15_01;
                var uStack_240_01 = FFJKAOMOAOO.Find((InnerPackageDataStr LGMPNDOONNL) =>
                {
                    return (LGMPNDOONNL.mButtonOrder) == ((i) + (1));
                });
                iVar1 = uStack_240_01.mQuantity;
                iVar6 = uStack_240_01.mRewardTableID;
                if ((uStack_240_01.mRewardTableID) != (0))
                {
                    pTVar17 = TableManager.Instance;
                    pLVar18 = pTVar17.GetRewardTable(iVar6);
                    var uStack_240_02 = pLVar18[0];
                    pSVar11 = uStack_240_02.mTitle;
                    iVar8 = uStack_240_02.mReward_value;
                    var bVar4 = uStack_240_02.mType;
                    if (((GStack_258.mFormType) != (9)) || ((i) != (0)))
                    {
                        iVar6 = uStack_240_02.mRewardID;
                        if ((uStack_240_02.mRewardID) == (0))
                        {
                            iVar6 = UIUtilityClass.GetPackageRscId(bVar4, iVar8);
                        }
                        pTVar17 = TableManager.Instance;
                        var uStack_240_03 = pTVar17.GetPackageRscTable(iVar6);
                        var auStack_118 = uStack_240_03;
                        pTVar17 = TableManager.Instance;
                        iVar7 = Inlined.FUN_01b27354(auStack_118);
                        var auStack_140_00 = pTVar17.GetCommonRscInfo(iVar7);
                        pSVar16 = auStack_140_00.mRsc1_Sprite;
                        var pOVar22 = auStack_140_00.mRsc1;
                        var pOVar29_00 = plVar23[i];
                        bVar5 = pOVar29_00 != null;
                        if (bVar5)
                        {
                            this_05 = plVar23[i];
                            LNENGBAHBKI = UIUtilityClass.LoadAtlas(pOVar22);
                            this_05.atlas = LNENGBAHBKI;
                            plVar23[i].spriteName = pSVar16;
                            var plVar30 = plVar23[i];
                            plVar30.MakePixelPerfect();
                        }
                    }
                    var pOVar29 = plVar19[i];
                    bVar5 = pOVar29 != null;
                    if (bVar5)
                    {
                        pUVar14 = plVar19[i];
                        pTVar17 = TableManager.Instance;
                        pSVar11 = pTVar17.GetDescription(pSVar11);
                        pUVar14.text = pSVar11;
                    }
                    pOVar29 = plVar20[i];
                    bVar5 = pOVar29 != null;
                    if (bVar5)
                    {
                        pUVar14 = plVar20[i];
                        pSVar11 = UtilityClass.StrFormat("x{0}", (iVar8) * (iVar1));
                        pUVar14.text = pSVar11;
                    }
                }
                iVar6 = (i) + (1);
            }
        }
        return;
    }

    public void BuySetEquipAction(DisplayProductStr PHFCJHJPNFN, Transform OHJPMCMDAFE)
    {
        bool bVar1;
        int EJKBEAJPKCJ;
        Transform pTVar2;
        GameObject pGVar3;
        string pSVar4;
        CommonMessageBox this_00;
        TableManager pTVar5;
        int index;
        ShopStr GStack_2a0;
        DisplayProductStr GStack_1a0;
        ShopStr GStack_180;

        pTVar2 = OHJPMCMDAFE.Find("item_legendEquipSet/Icon_Equip_Active");
        pGVar3 = pTVar2.gameObject;
        bVar1 = pGVar3.activeSelf;
        if (!(bVar1))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar4 = pTVar5.GetDescription("shop0044");
            this_00.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
        index = -(1);
        do
        {
            if ((0xb) < ((index) + (1)))
            {
                EJKBEAJPKCJ = 0;
                var uStack_80_00 = PHFCJHJPNFN;
                pTVar5 = TableManager.Instance;
                GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
                GStack_1a0 = uStack_80_00;
                GStack_2a0 = GStack_180;
                this.BuyAction(GStack_1a0, GStack_2a0);
                return;
            }
            pSVar4 = UtilityClass.StrFormat("item_legendEquipSet/Icon_Equip_Active/Icon_Set{0:D2}", (index) + (2));
            pTVar2 = OHJPMCMDAFE.Find(pSVar4);
            pGVar3 = pTVar2.gameObject;
            bVar1 = pGVar3.activeSelf;
            index = (index) + (1);
        } while (!(bVar1));
        EJKBEAJPKCJ = PHFCJHJPNFN.mShopIdList[index];
        var uStack_80 = PHFCJHJPNFN;
        pTVar5 = TableManager.Instance;
        GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
        GStack_1a0 = uStack_80;
        GStack_2a0 = GStack_180;
        this.BuyAction(GStack_1a0, GStack_2a0);
        return;
    }

    public void OpenDirectionSelectAction(Transform OHJPMCMDAFE)
    {
        ECHAR_ATTACK_RANGE_TYPE OGDMNBKFDAK;
        bool bVar2;
        string n;
        Transform this_00;
        GameObject this_01;
        UIManager this_02;
        UI_Limitedgoods_Direction_Popup this_03;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        ECHAR_ATTACK_RANGE_TYPE GVar4;
        ECHAR_ATTACK_RANGE_TYPE GStack_44;

        GVar4 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        GVar3 = ECHAR_ATTACK_RANGE_TYPE.NONE;
        do
        {
            GStack_44 = GVar4;
            n = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", (int)GStack_44);
            this_00 = OHJPMCMDAFE.Find(n);
            this_01 = this_00.gameObject;
            bVar2 = this_01.activeSelf;
            OGDMNBKFDAK = GVar4;
            if (!(bVar2))
            {
                OGDMNBKFDAK = GVar3;
            }
            GVar4 = (GVar4) + 1;
            GVar3 = OGDMNBKFDAK;
        } while ((GVar4) != (ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN));
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Direction_Popup) as UI_Limitedgoods_Direction_Popup;
        this_03.Set(OHJPMCMDAFE, OGDMNBKFDAK);
        return;
    }

    public void OpenEquipSelectAction(Transform OHJPMCMDAFE)
    {
        EEQUIPMENT_SET_TYPE OGDMNBKFDAK;
        bool bVar2;
        string n;
        Transform this_00;
        GameObject this_01;
        UIManager this_02;
        UI_Limitedgoods_Equip_Popup this_03;
        EEQUIPMENT_SET_TYPE GVar3;
        EEQUIPMENT_SET_TYPE GVar4;
        EEQUIPMENT_SET_TYPE GStack_44;

        GVar4 = EEQUIPMENT_SET_TYPE.AWAKEN;
        GVar3 = EEQUIPMENT_SET_TYPE.NONE;
        do
        {
            GStack_44 = GVar4;
            n = UtilityClass.StrFormat("item_legendEquipSet/Icon_Equip_Active/Icon_Set{0:D2}", (int)GStack_44);
            this_00 = OHJPMCMDAFE.Find(n);
            this_01 = this_00.gameObject;
            bVar2 = this_01.activeSelf;
            OGDMNBKFDAK = GVar4;
            if (!(bVar2))
            {
                OGDMNBKFDAK = GVar3;
            }
            GVar4 = (GVar4) + 1;
            GVar3 = OGDMNBKFDAK;
        } while ((GVar4) != (EEQUIPMENT_SET_TYPE.SWOON));
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Equip_Popup) as UI_Limitedgoods_Equip_Popup;
        this_03.Set(OHJPMCMDAFE, OGDMNBKFDAK);
        return;
    }

    public void BuyCharAction(DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        ShopStr GStack_260;
        DisplayProductStr GStack_160;

        var uVar3 = FFMDEOBDBOE.Equals(new ShopStr());
        if (!uVar3)
        {
            GStack_160 = PHFCJHJPNFN;
            GStack_260 = FFMDEOBDBOE;
            this.BuyAction(GStack_160, GStack_260);
        }
        else
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("shop_10051_desc_4");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void BuySetRelicAction(DisplayProductStr PHFCJHJPNFN, Transform OHJPMCMDAFE)
    {
        bool bVar1;
        int EJKBEAJPKCJ;
        Transform pTVar2;
        GameObject pGVar3;
        string pSVar4;
        CommonMessageBox this_00;
        TableManager pTVar5;
        int index;
        ShopStr GStack_2a0;
        DisplayProductStr GStack_1a0;
        ShopStr GStack_180;

        pTVar2 = OHJPMCMDAFE.Find("item_legendRelicSet/Group_Relic_Slot");
        pGVar3 = pTVar2.gameObject;
        bVar1 = pGVar3.activeSelf;
        if (!(bVar1))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar4 = pTVar5.GetDescription("shop0044");
            this_00.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
        index = -(1);
        do
        {
            if ((0xb) < ((index) + (1)))
            {
                EJKBEAJPKCJ = 0;
                var uStack_80_00 = PHFCJHJPNFN;
                pTVar5 = TableManager.Instance;
                GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
                GStack_1a0 = uStack_80_00;
                GStack_2a0 = GStack_180;
                this.BuyAction(GStack_1a0, GStack_2a0);
                return;
            }
            pSVar4 = UtilityClass.StrFormat("item_legendRelicSet/Group_Relic_Slot/Icon_Relic{0:D2}", (index) + (2));
            pTVar2 = OHJPMCMDAFE.Find(pSVar4);
            pGVar3 = pTVar2.gameObject;
            bVar1 = pGVar3.activeSelf;
            index = (index) + (1);
        } while (!(bVar1));
        EJKBEAJPKCJ = PHFCJHJPNFN.mShopIdList[index];
        var uStack_80 = PHFCJHJPNFN;
        pTVar5 = TableManager.Instance;
        GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
        GStack_1a0 = uStack_80;
        GStack_2a0 = GStack_180;
        this.BuyAction(GStack_1a0, GStack_2a0);
        return;
    }

    public void BuyDirectionAction(DisplayProductStr PHFCJHJPNFN, Transform OHJPMCMDAFE)
    {
        bool bVar1;
        int EJKBEAJPKCJ;
        Transform pTVar2;
        GameObject pGVar3;
        string pSVar4;
        CommonMessageBox this_00;
        TableManager pTVar5;
        int index;
        ShopStr GStack_2a0;
        DisplayProductStr GStack_1a0;
        ShopStr GStack_180;

        pTVar2 = OHJPMCMDAFE.Find("Group_Book_Img");
        pGVar3 = pTVar2.gameObject;
        bVar1 = pGVar3.activeSelf;
        if (!(bVar1))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar4 = pTVar5.GetDescription("shop0060");
            this_00.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
        index = -(1);
        do
        {
            if ((4) < ((index) + (1)))
            {
                EJKBEAJPKCJ = 0;
                var uStack_80_00 = PHFCJHJPNFN;
                pTVar5 = TableManager.Instance;
                GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
                GStack_1a0 = uStack_80_00;
                GStack_2a0 = GStack_180;
                this.BuyAction(GStack_1a0, GStack_2a0);
                return;
            }
            pSVar4 = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", (index) + (2));
            pTVar2 = OHJPMCMDAFE.Find(pSVar4);
            pGVar3 = pTVar2.gameObject;
            bVar1 = pGVar3.activeSelf;
            index = (index) + (1);
        } while (!(bVar1));
        EJKBEAJPKCJ = PHFCJHJPNFN.mShopIdList[index];
        var uStack_80 = PHFCJHJPNFN;
        pTVar5 = TableManager.Instance;
        GStack_180 = pTVar5.GetShopTable(EJKBEAJPKCJ);
        GStack_1a0 = uStack_80;
        GStack_2a0 = GStack_180;
        this.BuyAction(GStack_1a0, GStack_2a0);
        return;
    }

    public void OpenCharSelectAction(DisplayProductStr PHFCJHJPNFN, Transform OHJPMCMDAFE, Action<ShopStr> LKPEJKPAIPB)
    {
        UIManager this_00;
        UI_Shop_Select_Character this_01;
        DisplayProductStr GStack_70;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Select_Character) as UI_Shop_Select_Character;
        GStack_70 = PHFCJHJPNFN;
        this_01.Set(GStack_70, OHJPMCMDAFE, LKPEJKPAIPB);
        return;
    }

    public void OpenRelicSelectAction(Transform OHJPMCMDAFE)
    {
        EEQUIPMENT_SET_TYPE OGDMNBKFDAK;
        bool bVar2;
        string n;
        Transform this_00;
        GameObject this_01;
        UIManager this_02;
        UI_Limitedgoods_Relic_Popup this_03;
        EEQUIPMENT_SET_TYPE GVar3;
        EEQUIPMENT_SET_TYPE GVar4;
        EEQUIPMENT_SET_TYPE GStack_44;

        GVar4 = EEQUIPMENT_SET_TYPE.AWAKEN;
        GVar3 = EEQUIPMENT_SET_TYPE.NONE;
        do
        {
            GStack_44 = GVar4;
            n = UtilityClass.StrFormat("item_legendRelicSet/Group_Relic_Slot/Icon_Relic{0:D2}", (int)GStack_44);
            this_00 = OHJPMCMDAFE.Find(n);
            this_01 = this_00.gameObject;
            bVar2 = this_01.activeSelf;
            OGDMNBKFDAK = GVar4;
            if (!(bVar2))
            {
                OGDMNBKFDAK = GVar3;
            }
            GVar4 = (GVar4) + 1;
            GVar3 = OGDMNBKFDAK;
        } while ((GVar4) != (EEQUIPMENT_SET_TYPE.SWOON));
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Relic_Popup) as UI_Limitedgoods_Relic_Popup;
        this_03.Set(OHJPMCMDAFE, OGDMNBKFDAK);
        return;
    }

    public void BuyAction(DisplayProductStr PHFCJHJPNFN, ShopStr IBGOEPGMGBN)
    {
        UI_Shop_Purchase_Popup.Type OMFLOJFMKNO;
        UserInfo this_00;
        UIManager this_01;
        UI_Shop_Purchase_Popup this_02;
        CommonMessageBox this_04;
        ShopStr GStack_280;
        DisplayProductStr GStack_80;
        ShopObj GStack_60;

        this_00 = UserInfo.Instance;
        var uStack_180 = PHFCJHJPNFN;
        GStack_80 = uStack_180;
        GStack_60 = this_00.GetShopObj_1(GStack_80);
        if (((IBGOEPGMGBN.mRepeatPurchaseLimit) == (0)) || ((GStack_60.mPurchaseCount) < (IBGOEPGMGBN.mRepeatPurchaseCount)))
        {
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup) as UI_Shop_Purchase_Popup;
            OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type)IBGOEPGMGBN.mDetailPopup;
            var uStack_180_00 = IBGOEPGMGBN;
            GStack_280 = uStack_180_00;
            this_02.Init(OMFLOJFMKNO, GStack_280, () =>
            {
                GameInfo this_00;
                DisplayProductStr GStack_60;

                UIUtilityClass.UnlockScreen();
                this_00 = GameInfo.Instance;
                GStack_60 = this.GKNICAHDADA;
                this_00.SaveLobbygoodsNewInfo(GStack_60);
                this.MLGGBJFANOP.Invoke();
                return;
            });
        }
        else
        {
            this_04 = CommonMessageBox.Instance;
            this_04.ShowDebug("êµ¬ ë§¤ ë¶? ê°? !!", string.Empty);
        }
        return;
    }
}