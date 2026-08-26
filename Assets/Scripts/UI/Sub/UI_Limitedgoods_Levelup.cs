using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Limitedgoods_Levelup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    private UI_Shop_Banner LJDKHLPGINF;
    private Transform CCCHPMHEDAO;
    private GameObject BPAJAJNLJDB;
    private Transform OKFLACNNHGD;
    private Transform MJMCGGEJFMF;
    private List<GameDefine.ShopStr> CIMGDBMINHF;
    private int OGBHPKEHIPH;
    private UILabel HMGMLAPEKHK;

    public override void Awake()
    {
        bool LNENGBAHBKI;
        Transform pTVar1;
        GameObject pGVar2;
        UI_Shop_Banner pUVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIButton pUVar7;
        GameInfo this_00;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Limitedgoods_Levelup_Background");
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = this.gameObject;
        this.JNBBENINIGL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Scroll View");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UI_Shop_Banner>();
        this.LJDKHLPGINF = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Indicator/UI_Limitedgoods_Levelup_Navi_Banner");
        this.CCCHPMHEDAO = pTVar1;
        pTVar1 = pTVar1.Find("UI_Limitedgoods_Levelup_Dot");
        pGVar2 = pTVar1.gameObject;
        this.BPAJAJNLJDB = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Indicator/UI_Limitedgoods_Levelup_Arrow/UI_Limitedgoods_Levelup_L");
        this.OKFLACNNHGD = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Indicator/UI_Limitedgoods_Levelup_Arrow/UI_Limitedgoods_Levelup_R");
        this.MJMCGGEJFMF = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Title/UI_Limitedgoods_Levelup_Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("shop0032");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice/Btn_Notice/Label_Notice");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("shop0033");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice/Btn_Per/Label_Notice");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common2014");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Button_X");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice/Btn_Notice");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickWithdrawSubscription);
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice/Btn_Per");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickPercentageSubscription);
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Limitedgoods_Levelup_Group_Notice");
        pGVar2 = pTVar1.gameObject;
        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        UtilityClass.SetActiveSafe(this.JNBBENINIGL, false);
        return;
    }

    public void ClickBack()
    {
        throw new NotImplementedException();
    }

    public void ClickWithdrawSubscription()
    {
        throw new NotImplementedException();
    }

    public void ClickPercentageSubscription()
    {
        throw new NotImplementedException();
    }

    public void Init(int CEPEAFOHCHB)
    {
        bool bVar1;
        TableManager this_01;
        string LNENGBAHBKI;
        GameInfo this_03;
        UILabel this_06;

        var shopStrId = CEPEAFOHCHB;
        this_06 = this.HMGMLAPEKHK;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("lobby_0030");
        this_06.text = LNENGBAHBKI;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            this_03 = GameInfo.Instance;
            bVar1 = this_03.IsUseHiveInApp;
            if (bVar1)
            {
                HiveV4Info.LoadIapV4ShopInfoInHive(() => UI_Limitedgoods_Levelup_c_DisplayClass12_0__Init_b__0(shopStrId), this.ClickBack);
                return;
            }
        }
        UI_Limitedgoods_Levelup_c_DisplayClass12_0__Init_b__0(shopStrId);
        return;
    }

    public void UI_Limitedgoods_Levelup_c_DisplayClass12_0__Init_b__0(int shopStrId)
    {
        bool bVar2;
        int iVar3;
        eMAIN_UI UVar4;
        TableManager this_00;
        List<ShopStr> pLVar5;
        UIManager pUVar6;
        UI_Lobby this_01;
        UI_Shop_Banner this_04;
        Transform FIDOMIANJPJ;
        Transform NJMMJHDKHIF;
        GameObject DIBKGHDNFEI;
        Transform CEKFDJPGKGD;
        List<ShopStr> this_08;

        this_00 = TableManager.Instance;
        pLVar5 = this_00.GetShopDisplayTable(GameDefine.Shop_Type.Levelup, GameDefine.Shop_Tab_Tmp.None);
        CIMGDBMINHF = pLVar5;
        pLVar5 = this.CIMGDBMINHF;
        iVar3 = pLVar5.Count;
        if ((0) >= (iVar3))
        {
            pUVar6 = UIManager.Instance;
            UVar4 = pUVar6.GetCurrentMainUiType();
            if ((UVar4) == (UIManager.eMAIN_UI.UI_Lobby))
            {
                pUVar6 = UIManager.Instance;
                this_01 = pUVar6.GetCurrentMainUI() as UI_Lobby;
                bVar2 = this_01 != null;
                if (bVar2)
                {
                    this_01.LimitedgoodsSetting();
                }
            }
            this.ClickBack();
        }
        pLVar5 = this.CIMGDBMINHF;
        pLVar5.Sort(UI_Limitedgoods_Levelup_c__Init_b__12_3);
        this_04 = LJDKHLPGINF;
        pLVar5 = CIMGDBMINHF;
        NJMMJHDKHIF = CCCHPMHEDAO;
        DIBKGHDNFEI = BPAJAJNLJDB;
        FIDOMIANJPJ = OKFLACNNHGD;
        CEKFDJPGKGD = MJMCGGEJFMF;
        if ((shopStrId) == (0))
        {
            iVar3 = -(1);
        }
        else
        {
            this_08 = this.CIMGDBMINHF;
            iVar3 = this_08.FindIndex(UI_Limitedgoods_Levelup_c_DisplayClass12_0__Init_b__5);
        }
        this_04.Init(pLVar5, this.SetBanner, NJMMJHDKHIF, DIBKGHDNFEI, FIDOMIANJPJ, CEKFDJPGKGD, false, UI_Limitedgoods_Levelup_c_DisplayClass12_0__Init_b__4, iVar3);
        return;
    }

    public void Set()
    {
        this.SendShopInfo(UI_Limitedgoods_Levelup__Set_b__11_0);
        return;
    }

}