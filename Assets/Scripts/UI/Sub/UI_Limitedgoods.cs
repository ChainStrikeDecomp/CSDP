using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Limitedgoods : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    private UI_Shop_Banner LJDKHLPGINF;
    private Transform CCCHPMHEDAO;
    private GameObject BPAJAJNLJDB;
    private Transform OKFLACNNHGD;
    private Transform MJMCGGEJFMF;
    private List<GameDefine.DisplayProductStr> CIMGDBMINHF;
    private List<GameDefine.ShopObj> DGMKNENNCEE;
    private int OGBHPKEHIPH;
    private bool MMDMIKLILGF;
    private UILabel HMGMLAPEKHK;
    private Action CNAMJNBMBAC;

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
        Callback pEVar8;
        GameInfo this_00;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = this.gameObject;
        this.JNBBENINIGL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Scroll View");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UI_Shop_Banner>();
        this.LJDKHLPGINF = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Indicator/Navi_Banner");
        this.CCCHPMHEDAO = pTVar1;
        pTVar1 = pTVar1.Find("Dot");
        pGVar2 = pTVar1.gameObject;
        this.BPAJAJNLJDB = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Indicator/Arrow/L");
        this.OKFLACNNHGD = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Indicator/Arrow/R");
        this.MJMCGGEJFMF = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("shop0032");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Notice/Label_Notice");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("shop0033");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Per/Label_Notice");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common2014");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Button_X");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Notice");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickWithdrawSubscription);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice/Btn_Per");
        pUVar7 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, this.ClickPercentageSubscription);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Notice");
        pGVar2 = pTVar1.gameObject;
        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        UtilityClass.SetActiveSafe(this.JNBBENINIGL, false);
        pTVar1 = this.CCCHPMHEDAO.Find("Dot/Icon_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        this.MMDMIKLILGF = false;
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

    public void Init(int HMJOONAPIGI, int IFCJKGHCNEB, bool JOFBHDFOLFB)
    {
        int iVar1;
        bool bVar2;
        TableManager this_01;
        string LNENGBAHBKI;
        GameInfo this_02;
        string ppSVar4;
        UILabel this_05;

        Action<int> action;
        int selectedId;

        var display_type = HMJOONAPIGI;
        var isLobbyPopup = JOFBHDFOLFB;
        this.OGBHPKEHIPH = HMJOONAPIGI;
        iVar1 = display_type;
        if ((iVar1) == (1))
        {
            this_05 = this.HMGMLAPEKHK;
            this_01 = TableManager.Instance;
            ppSVar4 = "shop0040";
        }
        else
        {
            if ((iVar1) == (3))
            {
                this_05 = this.HMGMLAPEKHK;
                this_01 = TableManager.Instance;
                ppSVar4 = "shop0062";
            }
            else
            {
                if ((iVar1) == (4))
                {
                    this_05 = this.HMGMLAPEKHK;
                    this_01 = TableManager.Instance;
                    ppSVar4 = "shop0063";
                }
                else
                {
                    if ((iVar1) != (0x14))
                    {
                        if ((iVar1) != (0x15))
                        {
                            action = (NCNCEADCKEJ) => UI_Limitedgoods_c_DisplayClass16_0__Init_b__0(NCNCEADCKEJ, display_type, isLobbyPopup);
                            selectedId = IFCJKGHCNEB;
                            bVar2 = EditorGameOption.IsValid_HiveModule;
                            if (bVar2)
                            {
                                this_02 = GameInfo.Instance;
                                bVar2 = this_02.IsUseHiveInApp;
                                if (bVar2)
                                {
                                    HiveV4Info.LoadIapV4ShopInfoInHive(() =>
                                    {
                                        action.Invoke(selectedId);
                                        return;
                                    }, this.ClickBack);
                                    return;
                                }
                            }
                            action.Invoke(selectedId);
                            return;
                        }
                    }
                    this_05 = this.HMGMLAPEKHK;
                    this_01 = TableManager.Instance;
                    ppSVar4 = "shop0050";
                }
            }
        }
        LNENGBAHBKI = this_01.GetDescription(ppSVar4);
        this_05.text = LNENGBAHBKI;
        action = (NCNCEADCKEJ) => UI_Limitedgoods_c_DisplayClass16_0__Init_b__0(NCNCEADCKEJ, display_type, isLobbyPopup);
        selectedId = IFCJKGHCNEB;
        bVar2 = EditorGameOption.IsValid_HiveModule;
        if (bVar2)
        {
            this_02 = GameInfo.Instance;
            bVar2 = this_02.IsUseHiveInApp;
            if (bVar2)
            {
                HiveV4Info.LoadIapV4ShopInfoInHive(() =>
                {
                    action.Invoke(selectedId);
                    return;
                }, this.ClickBack);
                return;
            }
        }
        action.Invoke(selectedId);
        return;
    }

    private void UI_Limitedgoods_c_DisplayClass16_0__Init_b__0(int NCNCEADCKEJ, int display_type, bool isLobbyPopup)
    {
        bool bVar3;
        int JOGGNNCALBL;
        int iVar4;
        eMAIN_UI UVar5;
        TableManager pTVar6;
        List<DisplayProductStr> pLVar7;
        UIManager pUVar8;
        UI_Lobby this_01;
        UserInfo this_02;
        int index;
        GameObject x;
        List<ShopObj> pLVar10;
        GameObject BGPFPBHEKJL;
        UI_Shop_Banner pUVar11;
        DisplayProductStr GStack_e0;
        ShopObj GStack_c0;
        DisplayProductStr GStack_a0;
        ShopObj GStack_80;

        var displayID = NCNCEADCKEJ;
        x = this.JNBBENINIGL;
        bVar3 = x == null;
        if (bVar3)
        {
            return;
        }
        this.CloseSubPopups();
        if ((isLobbyPopup) == (false))
        {
            pTVar6 = TableManager.Instance;
            pLVar7 = pTVar6.GetSortedDisplayProductList_2(displayID, display_type);
            JOGGNNCALBL = 0;
            CIMGDBMINHF = pLVar7;
        }
        else
        {
            pTVar6 = TableManager.Instance;
            pLVar7 = pTVar6.GetSortedDisplayProductList();
            pLVar7 = pLVar7.FindAll(UI_Limitedgoods_c_DisplayClass16_0__Init_b__3);
            CIMGDBMINHF = pLVar7;
            pLVar7 = this.CIMGDBMINHF;
            JOGGNNCALBL = pLVar7.FindIndex(UI_Limitedgoods_c_DisplayClass16_1__Init_b__4);
        }
        pLVar7 = this.CIMGDBMINHF;
        iVar4 = pLVar7.Count;
        if ((0) >= (iVar4))
        {
            pUVar8 = UIManager.Instance;
            UVar5 = pUVar8.GetCurrentMainUiType();
            if ((UVar5) == (UIManager.eMAIN_UI.UI_Lobby))
            {
                pUVar8 = UIManager.Instance;
                this_01 = pUVar8.GetCurrentMainUI() as UI_Lobby;
                bVar3 = this_01 != null;
                if (bVar3)
                {
                    this_01.LimitedgoodsSetting();
                }
            }
            this.ClickBack();
        }
        pLVar10 = this.DGMKNENNCEE;
        pLVar10.Clear();
        index = 0;
        while (true)
        {
            pLVar7 = this.CIMGDBMINHF;
            iVar4 = pLVar7.Count;
            if ((iVar4) <= (index))
            {
                break;
            }
            pLVar10 = DGMKNENNCEE;
            this_02 = UserInfo.Instance;
            pLVar7 = this.CIMGDBMINHF;
            GStack_a0 = pLVar7[index];
            GStack_e0 = GStack_a0;
            GStack_c0 = this_02.GetShopObj_1(GStack_e0);
            GStack_80 = GStack_c0;
            pLVar10.Add(GStack_80);
            index = (index) + (1);
        }
        BGPFPBHEKJL = JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pUVar11 = LJDKHLPGINF;
        pLVar7 = CIMGDBMINHF;
        pUVar11.Init_1(pLVar7, this.SetBanner, CCCHPMHEDAO, BPAJAJNLJDB, OKFLACNNHGD, MJMCGGEJFMF, false, null, JOGGNNCALBL);
        pUVar11 = this.LJDKHLPGINF;
        pUVar11.SetPageMoveAction(UI_Limitedgoods_c_DisplayClass16_0__Init_b__5);
        pUVar11 = this.LJDKHLPGINF;
        if ((pUVar11) != (null))
        {
            pUVar11.InitCbDisableNewTag(UI_Limitedgoods_c_DisplayClass16_0__Init_b__6);
            pUVar11 = this.LJDKHLPGINF;
            if ((pUVar11) != (null))
            {
                pUVar11.InitFirstPage(JOGGNNCALBL);
                return;
            }
        }
        return;
    }

    public UI_Limitedgoods()
    {
        List<ShopObj> this_00;

        this_00 = new();
        this.DGMKNENNCEE = this_00;
        return;
    }

    public void Set(int HMJOONAPIGI, int IFCJKGHCNEB, bool JOFBHDFOLFB, Action HAJDHAGNGOK)
    {
        var display_type = HMJOONAPIGI;
        var firstDisplayID = IFCJKGHCNEB;
        var isLobbyPopup = JOFBHDFOLFB;
        this.CNAMJNBMBAC = HAJDHAGNGOK;
        this.SendShopInfo(UI_Limitedgoods_c_DisplayClass14_0__Set_b__0);
        return;
    }
}