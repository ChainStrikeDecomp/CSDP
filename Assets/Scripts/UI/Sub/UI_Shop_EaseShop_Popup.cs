using hive;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_EaseShop_Popup : BaseSubUI
{
    private UILabel[] JFLLCNJCMJL;
    private UIGrid HFNCHNGGCHP;
    private Transform EKJOPBPIPDN;
    private GameObject LLJPLIMGGHF;
    private List<UI_Shop_NormalSlot.Slot> ADDKAAINAKP;
    private Action ILNEMNLBJMO;

    public UI_Shop_EaseShop_Popup() : base()
    {
        List<UI_Shop_NormalSlot.Slot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    public override void Awake()
    {
        bool LNENGBAHBKI;
        Transform pTVar1;
        UILabel[] pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIGrid pUVar7;
        GameObject pGVar8;
        TableManager pTVar9;
        string pSVar10;
        GameInfo this_00;
        List<EventDelegate> pLVar12;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Background");
        pUVar2 = new UILabel[4];
        pTVar3 = pTVar1.Find("Group_Goods/Gold_12/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[0] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/Cash_13/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[1] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/PVE_15/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[2] = pUVar4;
        pTVar3 = pTVar1.Find("Group_Goods/Heart_18/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pUVar2[3] = pUVar4;
        this.JFLLCNJCMJL = pUVar2;
        pTVar3 = pTVar1.Find("Scroll View/Grid");
        this.EKJOPBPIPDN = pTVar3;
        pUVar7 = pTVar3.GetComponent<UIGrid>();
        this.HFNCHNGGCHP = pUVar7;
        pTVar3 = pTVar1.Find("Scroll View/Goods_Small");
        pGVar8 = pTVar3.gameObject;
        this.LLJPLIMGGHF = pGVar8;
        UtilityClass.SetActiveSafe(pGVar8, false);
        pTVar3 = pTVar1.Find("Label_Title");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("lobby_0004");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0032");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Notice/Label_Notice");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0033");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Per/Label_Notice");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common2014");
        pUVar4.text = pSVar10;
        pTVar3 = pTVar1.Find("Button_X");
        var pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup);
            return;
        });
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Notice");
        pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, ClickWithdrawSubscription);
        pTVar3 = pTVar1.Find("Group_Notice/Btn_Per");
        pUVar7_1 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7_1.onClick, ClickPercentageSubscription);
        pTVar1 = pTVar1.Find("Group_Notice");
        pGVar8 = pTVar1.gameObject;
        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        UtilityClass.SetActiveSafe(pGVar8, LNENGBAHBKI);
        return;
    }

    public void ClickWithdrawSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.ShopWithdrawal, PromotionCustomType.VIEW);
        return;
    }

    public void ClickPercentageSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.SummonProbability, PromotionCustomType.VIEW);
        return;
    }

    public void Set(GameDefine.Shop_Tab_Tmp EDIJJKAHHHC, Action MGCFOAADLMH)
    {
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;

        var shopType = EDIJJKAHHHC;
        this.ILNEMNLBJMO = MGCFOAADLMH;
        this.SetTopGoodsUI();
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (Dictionary<string, object> IELJKKBGMEI) =>
        {
            UserInfo pUVar1;
            TableManager this_00;
            List<ShopStr> PHMDPGMDMMG;

            pUVar1 = UserInfo.Instance;
            pUVar1.SetShopObjList(IELJKKBGMEI);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopObj(IELJKKBGMEI);
            this_00 = TableManager.Instance;
            PHMDPGMDMMG = this_00.GetShopDisplayTable(Shop_Type.Ease, shopType);
            this.SetScroll(PHMDPGMDMMG);
            return;
        }, false);
        return;
    }

    public void SetTopGoodsUI()
    {
        int GJFGDJHLAGM;
        int iVar1;
        UserInfo pUVar2;
        TableManager pTVar4;
        string pSVar5;
        UserGoodsObj pGVar6;
        UILabel[] pUVar8;
        UILabel pUVar9;
        GameTableDataStr GVar10;
        int iStack_54;

        iStack_54 = 0;
        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
        pUVar8 = this.JFLLCNJCMJL;
        iStack_54 = iVar1;
        pUVar9 = pUVar8[0];
        pTVar4 = TableManager.Instance;
        GVar10 = pTVar4.GetGameInfo(0x186a6, 0);
        if ((GVar10.mValue01) < (iVar1))
        {
            pSVar5 = UtilityClass.ChangeNumber(iVar1);
        }
        else
        {
            pSVar5 = Inlined.FUN_024e6208(iStack_54, "N0");
        }
        pUVar9.text = pSVar5;
        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetGoodsCount(EGAME_GOODS_TYPE.ELYON);
        pUVar8 = this.JFLLCNJCMJL;
        iStack_54 = iVar1;
        pUVar9 = pUVar8[1];
        pTVar4 = TableManager.Instance;
        GVar10 = pTVar4.GetGameInfo(0x186a6, 0);
        GJFGDJHLAGM = iStack_54;
        if ((GVar10.mValue01) < (iVar1))
        {
            pSVar5 = UtilityClass.ChangeNumber(GJFGDJHLAGM);
        }
        else
        {
            pSVar5 = Inlined.FUN_024e6208(iStack_54, "N0");
        }
        pUVar9.text = pSVar5;
        pUVar8 = this.JFLLCNJCMJL;
        pUVar9 = pUVar8[2];
        pUVar2 = UserInfo.Instance;
        pGVar6 = pUVar2.Goods;
        pSVar5 = Inlined.FUN_024e6208(pGVar6.mPveTicket, "N0");
        pUVar9.text = pSVar5;
        pUVar8 = this.JFLLCNJCMJL;
        pUVar9 = pUVar8[3];
        pUVar2 = UserInfo.Instance;
        pGVar6 = pUVar2.Goods;
        pSVar5 = Inlined.FUN_024e6208(pGVar6.mFriendshipPoint, "N0");
        pUVar9.text = pSVar5;
        return;
    }

    public void SetScroll(List<ShopStr> PHMDPGMDMMG)
    {
        int iVar1;
        UI_Shop_NormalSlot.Slot this_00;
        GameObject BGPFPBHEKJL;
        UIGrid pUVar2;
        int iVar3;
        ShopStr GStack_250;
        ShopStr GStack_150;

        iVar3 = 0;
        while (true)
        {
            iVar1 = this.ADDKAAINAKP.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            this_00 = this.ADDKAAINAKP[iVar3];
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = PHMDPGMDMMG.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            GStack_150 = PHMDPGMDMMG[iVar3];
            GStack_250 = GStack_150;
            this.AddSlot(GStack_250, iVar3);
            iVar3 = (iVar3) + (1);
        }
        pUVar2 = this.HFNCHNGGCHP;
        pUVar2.Reposition();
        return;
    }

    public void AddSlot(ShopStr FFMDEOBDBOE, int IDMNGAEOCBB)
    {
        int iVar1;
        UI_Shop_NormalSlot.Slot this_00;
        Transform pTVar2;
        string value;
        GameObject BGPFPBHEKJL;
        GameObject pUVar3;
        Vector3 VVar4;
        ShopStr GStack_260;

        iVar1 = this.ADDKAAINAKP.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            this_00 = this.ADDKAAINAKP[IDMNGAEOCBB];
        }
        else
        {
            pUVar3 = this.LLJPLIMGGHF;
            pUVar3 = Instantiate<GameObject>(pUVar3);
            this_00 = pUVar3.AddComponent<UI_Shop_NormalSlot.Slot>();
            pTVar2 = this_00.transform;
            pTVar2.SetParent(this.EKJOPBPIPDN);
            pTVar2 = this_00.transform;
            VVar4 = Vector3.one;
            VVar4 = VVar4 * 0.9f;
            pTVar2.localScale = VVar4;
            var this_01 = this_00.gameObject;
            value = UtilityClass.StrFormat("slot_{0}", IDMNGAEOCBB);
            this_01.name = value;
            this.ADDKAAINAKP.Add(this_00);
        }
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        var aiStack_160 = FFMDEOBDBOE;
        GStack_260 = aiStack_160;
        this_00.Set(GStack_260, this.BuyAction);
        return;
    }

    public void BuyAction(ShopStr IBGOEPGMGBN)
    {
        UI_Shop_Purchase_Popup.Type OMFLOJFMKNO;
        UIManager this_00;
        UI_Shop_Purchase_Popup this_01;
        ShopStr GStack_240;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup) as UI_Shop_Purchase_Popup;
        OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type) IBGOEPGMGBN.mDetailPopup;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_01.Init(OMFLOJFMKNO, GStack_240, () =>
        {
            TableManager this_00;

            UIUtilityClass.UnlockScreen();
            this_00 = TableManager.Instance;
            var method_00 = this_00.GetShopDisplayTable(Shop_Type.Ease, Shop_Tab_Tmp.Item);
            this.SetScroll(method_00);
            this.SetTopGoodsUI();
            if ((this.ILNEMNLBJMO) != (null))
            {
                this.ILNEMNLBJMO.Invoke();
                return;
            }
            return;
        });
        return;
    }
}