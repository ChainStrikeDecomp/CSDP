using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Costume_Bg_Popup : BaseSubUI
{
    private GameDefine.BG_SkinStr GBOFAKICJON;
    private GameDefine.ShopStr AGHJJONJLII;
    private UILabel OPNLBOANFPL;
    private UILabel IPCDBMLNJGI;
    private UISprite OKJOJHDAHJH;
    private UISprite JJGJFBPCPGP;
    private UILabel HMGMLAPEKHK;
    private UILabel GFMJDJDJKMC;
    private UILabel CMNFNLHNELN;
    private UIButton GHMCDHGPFDN;
    private UIButton DKPJJKCFKLM;
    private Action BIHIAPIOELA;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        UIButton pUVar7;
        UISprite pUVar8;
        Transform pTVar9;
        List<EventDelegate> pLVar10;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0071");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Costume_Bg_Popup_Btn_Help");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.ClickHelp);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Costume_Bg_Popup_Btn_Apply");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        this.GHMCDHGPFDN = pUVar7;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0085");
        pUVar2.text = pSVar4;
        pLVar10 = this.GHMCDHGPFDN.onClick;
        EventDelegate.Set(pLVar10, this.ClickApply);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Costume_Bg_Popup_Btn_Buy");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        this.DKPJJKCFKLM = pUVar7;
        pLVar10 = pUVar7.onClick;
        EventDelegate.Set(pLVar10, this.ClickBuy);
        pTVar1 = this.DKPJJKCFKLM.transform;
        pTVar1 = pTVar1.Find("Label_Ok");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0046");
        pUVar2.text = pSVar4;
        pTVar1 = this.DKPJJKCFKLM.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.IPCDBMLNJGI = pUVar2;
        pTVar1 = this.DKPJJKCFKLM.transform;
        pTVar1 = pTVar1.Find("Icon");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.OKJOJHDAHJH = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Costume_Bg_Popup_Btn_Cancel");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0008");
        pUVar2.text = pSVar4;
        pLVar10 = pUVar5.onClick;
        EventDelegate.Set(pLVar10, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Bg/Img_Bg");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.JJGJFBPCPGP = pUVar8;
        pTVar1 = this.transform;
        pTVar1.Find("Group_List");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List");
        pTVar9 = pTVar1.transform;
        pTVar9 = pTVar9.Find("Bar/Label");
        pUVar2 = pTVar9.GetComponent<UILabel>();
        this.OPNLBOANFPL = pUVar2;
        pTVar9 = pTVar1.transform;
        pTVar9 = pTVar9.Find("Scroll View/Label");
        pUVar2 = pTVar9.GetComponent<UILabel>();
        this.CMNFNLHNELN = pUVar2;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFMJDJDJKMC = pUVar2;
        return;
    }

    public void ClickApply()
    {
        int JCCKOJJLIHL;
        NetworkManager this_00;
        HttpData_SetBackground BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        JCCKOJJLIHL = this.AGHJJONJLII.mBackground;
        BMNGCPCMGPJ = new(JCCKOJJLIHL);
        this_00.SendPacket<HttpData_SetBackground>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            UserInfo this_00;
            UIManager this_01;
            UI_Shop_Costume this_02;

            this_00 = UserInfo.Instance;
            this_00.SetBackground(KPKFOPLHEJN);
            this_01 = UIManager.Instance;
            if ((this_01) != (null))
            {
                this_02 = this_01.GetCurrentMainUI() as UI_Shop_Costume;
                this_02.SetMagicShopView();
                this.ClickClose();
                return;
            }
        }, false);
        return;
    }

    public void ClickBuy()
    {
        GameInfo this_00;
        ShopStr GStack_230;

        this_00 = GameInfo.Instance;
        var auStack_130 = this.AGHJJONJLII;
        GStack_230 = auStack_130;
        this_00.SendPurchase(GStack_230, () =>
        {
            var this_00 = this.BIHIAPIOELA;
            if ((this_00) != (null))
            {
                this_00.Invoke();
            }
            this.ClickClose();
            return;
        });
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Bg_Popup);
        return;
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x29040, false, null);
        return;
    }

    public void Setting(ShopStr IBGOEPGMGBN, Action DJGAFAIEFOB)
    {
        string LNENGBAHBKI;
        bool value;
        TableManager pTVar1;
        UIAtlas pUVar2;
        UserInfo pPVar3;
        string pSVar4;
        GameObject pGVar5;
        TableManager this_00;
        UILabel pUVar6;
        UISprite pUVar7;
        BackgroundObj GVar8;
        
        this.AGHJJONJLII = IBGOEPGMGBN;
        this.BIHIAPIOELA = DJGAFAIEFOB;
        pTVar1 = TableManager.Instance;
        var auStack_c8 = pTVar1.GetBGSkin(IBGOEPGMGBN.mBackground);
        pUVar6 = this.OPNLBOANFPL;
        this.GBOFAKICJON = auStack_c8;
        pUVar6.text = this.GBOFAKICJON.mTitleStr;
        pTVar1 = TableManager.Instance;
        var GStack_80 = pTVar1.GetCommonRscInfoByKeyWithLanguage(this.GBOFAKICJON.mThumbNailRscStr);
        LNENGBAHBKI = GStack_80.mRsc1_Sprite;
        pSVar4 = GStack_80.mRsc1;
        pUVar7 = this.JJGJFBPCPGP;
        pUVar2 = UIUtilityClass.LoadAtlas(pSVar4);
        pUVar7.atlas = pUVar2;
        this.JJGJFBPCPGP.spriteName = LNENGBAHBKI;
        this.GFMJDJDJKMC.text = this.GBOFAKICJON.mTargetStr;
        this.CMNFNLHNELN.text = this.GBOFAKICJON.mDetailStr;
        pPVar3 = UserInfo.Instance;
        value = pPVar3.mDicBackgroundObjList.ContainsKey(IBGOEPGMGBN.mBackground);
        if (value)
        {
            pUVar6 = this.HMGMLAPEKHK;
            pTVar1 = TableManager.Instance;
            pSVar4 = pTVar1.GetDescription("shop0072");
            pUVar6.text = pSVar4;
            pGVar5 = this.GHMCDHGPFDN.gameObject;
            pPVar3 = UserInfo.Instance;
            GVar8 = pPVar3.mDicBackgroundObjList[IBGOEPGMGBN.mBackground];
            pGVar5.SetActive(GVar8.mUse == false);
        }
        else
        {
            pTVar1 = TableManager.Instance;
            this_00 = TableManager.Instance;
            var auStack_c8_00 = this_00.GetGoodsTable((EGAME_GOODS_TYPE)IBGOEPGMGBN.mPriceId);
            GStack_80 = pTVar1.GetCommonRscInfo(auStack_c8_00.mReward_ResourceId);
            pUVar7 = this.OKJOJHDAHJH;
            pUVar2 = UIUtilityClass.LoadAtlas(GStack_80.mRsc1);
            pUVar7.atlas = pUVar2;
            this.OKJOJHDAHJH.spriteName = GStack_80.mRsc1_Sprite;
            pUVar6 = this.IPCDBMLNJGI;
            pSVar4 = Inlined.FUN_010493b4(IBGOEPGMGBN.mPriceValue);
            pUVar6.text = pSVar4;
        }
        pGVar5 = this.DKPJJKCFKLM.gameObject;
        pGVar5.SetActive(!value);
        pGVar5 = this.GHMCDHGPFDN.gameObject;
        pGVar5.SetActive(value);
        return;
    }
}