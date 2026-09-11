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
            pLVar7 = pLVar7.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mType == display_type);
            CIMGDBMINHF = pLVar7;
            pLVar7 = this.CIMGDBMINHF;
            JOGGNNCALBL = pLVar7.FindIndex((LGMPNDOONNL) => LGMPNDOONNL.mId == displayID);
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
        pUVar11.SetPageMoveAction((IOBNKBIHHAE) =>
        {
            bool bVar1;
            int iVar2;
            List<GameObject> this_00;
            GameObject pDVar3;
            Transform pTVar4;
            GameObject BGPFPBHEKJL;
            GameInfo this_01;
            UI_Shop_Banner this_02;
            int index;
            List<DisplayProductStr> pLVar5;
            DisplayProductStr GStack_a0;
            DisplayProductStr GStack_80;

            this_02 = this.LJDKHLPGINF;
            this_00 = this_02.GetScrollList(IOBNKBIHHAE);
            if ((this_00) != (null))
            {
                iVar2 = this_00.Count;
                if ((0) < (iVar2))
                {
                    index = 0;
                    do
                    {
                        pDVar3 = this_00[index];
                        pTVar4 = pDVar3.transform;
                        pTVar4 = pTVar4.Find("Group_New");
                        bVar1 = pTVar4 != null;
                        if (bVar1)
                        {
                            pDVar3 = this_00[index];
                            pTVar4 = pDVar3.transform;
                            pTVar4 = pTVar4.Find("Group_New");
                            BGPFPBHEKJL = pTVar4.gameObject;
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                            if ((this.CIMGDBMINHF) != (null))
                            {
                                pLVar5 = this.CIMGDBMINHF;
                                iVar2 = pLVar5.Count;
                                if ((IOBNKBIHHAE) < (iVar2))
                                {
                                    this_01 = GameInfo.Instance;
                                    pLVar5 = this.CIMGDBMINHF;
                                    GStack_80 = pLVar5[index];
                                    GStack_a0 = GStack_80;
                                    this_01.SaveLobbygoodsNewInfo(GStack_a0);
                                }
                            }
                        }
                        index = (index) + (1);
                        iVar2 = this_00.Count;
                    } while ((index) < (iVar2));
                }
            }
            return;
        });
        pUVar11 = this.LJDKHLPGINF;
        if ((pUVar11) != (null))
        {
            pUVar11.InitCbDisableNewTag(() =>
            {
                int iVar1;
                int iVar2;
                GameInfo this_00;
                int index;
                List<DisplayProductStr> pLVar3;
                UI_Shop_Banner pUVar4;
                DisplayProductStr GStack_90;
                DisplayProductStr GStack_70;

                if ((this.CIMGDBMINHF) != (null))
                {
                    pLVar3 = this.CIMGDBMINHF;
                    iVar1 = pLVar3.Count;
                    pUVar4 = this.LJDKHLPGINF;
                    iVar2 = pUVar4.GetCurrentPageIndex();
                    if ((iVar2) < (iVar1))
                    {
                        index = 0;
                        while (true)
                        {
                            pUVar4 = this.LJDKHLPGINF;
                            iVar1 = pUVar4.GetCurrentPageIndex();
                            if ((iVar1) <= (index))
                            {
                                break;
                            }
                            this_00 = GameInfo.Instance;
                            pLVar3 = this.CIMGDBMINHF;
                            GStack_70 = pLVar3[index];
                            GStack_90 = GStack_70;
                            this_00.SaveLobbygoodsNewInfo(GStack_90);
                            index = (index) + (1);
                        }
                    }
                }
                return;
            });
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
        this.SendShopInfo(() => this.Init(display_type, firstDisplayID, (isLobbyPopup) != (false)));
        return;
    }

    public void CloseSubPopups()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Equip_Popup);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Relic_Popup);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Direction_Popup);
        return;
    }

    public void SendShopInfo(Action FAAJKIOMDPE)
    {
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;

        var endCallback = FAAJKIOMDPE;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (IELJKKBGMEI) =>
        {
            UserInfo pUVar1;
            pUVar1 = UserInfo.Instance;
            pUVar1.SetShopObjList(IELJKKBGMEI);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopObj(IELJKKBGMEI);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetGoodsMonthType(IELJKKBGMEI);
            if ((endCallback) != (null))
            {
                endCallback.Invoke();
                return;
            }
            return;
        }, false);
        return;
    }

    public void SetBanner(UI_Shop_Banner BIFDAKIOPEM, GameObject KPABBBGBLAP, DisplayProductStr PHFCJHJPNFN, int IDMNGAEOCBB)
    {
        throw new NotImplementedException();
    }

    public void SetDaily(int HMJOONAPIGI, int IFCJKGHCNEB, Action HAJDHAGNGOK)
    {
        var display_type = HMJOONAPIGI;
        var firstDisplayID = IFCJKGHCNEB;
        this.CNAMJNBMBAC = HAJDHAGNGOK;
        this.SendShopInfo(() => this.InitDaily(display_type, firstDisplayID));
        return;
    }

    public void InitDaily(int HMJOONAPIGI, int IFCJKGHCNEB)
    {
        bool bVar1;
        TableManager this_01;
        string LNENGBAHBKI;
        GameInfo this_03;
        UILabel this_06;

        this.OGBHPKEHIPH = HMJOONAPIGI;
        this.MMDMIKLILGF = true;
        this_06 = this.HMGMLAPEKHK;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("shop0050");
        this_06.text = LNENGBAHBKI;
        Action<int> action = (NCNCEADCKEJ) =>
        {
            bool bVar2;
            int iVar3;
            eMAIN_UI UVar4;
            TableManager this_00;
            List<DisplayProductStr> pLVar5;
            UIManager pUVar6;
            UI_Lobby this_01;
            GameObject BGPFPBHEKJL;
            UI_Shop_Banner pUVar8;

            var x = this.JNBBENINIGL;
            bVar2 = x == null;
            if (bVar2)
            {
                return;
            }
            this.CloseSubPopups();
            this_00 = TableManager.Instance;
            pLVar5 = this_00.GetDailyProductList();
            this.CIMGDBMINHF = pLVar5;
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
            BGPFPBHEKJL = this.JNBBENINIGL;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            pUVar8 = this.LJDKHLPGINF;
            pLVar5 = this.CIMGDBMINHF;
            pUVar8.Init_1(pLVar5, this.SetBanner, this.CCCHPMHEDAO, this.BPAJAJNLJDB, this.OKFLACNNHGD, this.MJMCGGEJFMF, false, null, 0);
            pUVar8 = this.LJDKHLPGINF;
            pUVar8.SetPageMoveAction((IOBNKBIHHAE) =>
            {
                bool bVar1;
                int iVar2;
                List<GameObject> this_00;
                GameObject pDVar3;
                Transform pTVar4;
                GameObject BGPFPBHEKJL;
                GameInfo this_01;
                UI_Shop_Banner this_02;
                int index;
                List<DisplayProductStr> pLVar5;
                DisplayProductStr GStack_a0;
                DisplayProductStr GStack_80;

                this_02 = this.LJDKHLPGINF;
                this_00 = this_02.GetScrollList(IOBNKBIHHAE);
                if ((this_00) != (null))
                {
                    iVar2 = this_00.Count;
                    if (((0) < (iVar2)) && 0 < this_00.Count)
                    {
                        index = 0;
                        do
                        {
                            pDVar3 = this_00[index];
                            pTVar4 = pDVar3.transform;
                            pTVar4 = pTVar4.Find("Group_New");
                            bVar1 = pTVar4 != null;
                            if (bVar1)
                            {
                                pDVar3 = this_00[index];
                                pTVar4 = pDVar3.transform;
                                pTVar4 = pTVar4.Find("Group_New");
                                BGPFPBHEKJL = pTVar4.gameObject;
                                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                                if ((this.CIMGDBMINHF) != (null))
                                {
                                    pLVar5 = this.CIMGDBMINHF;
                                    iVar2 = pLVar5.Count;
                                    if ((IOBNKBIHHAE) < (iVar2))
                                    {
                                        this_01 = GameInfo.Instance;
                                        pLVar5 = this.CIMGDBMINHF;
                                        GStack_80 = pLVar5[index];
                                        GStack_a0 = GStack_80;
                                        this_01.SaveLobbygoodsNewInfo(GStack_a0);
                                    }
                                }
                            }
                            index = (index) + (1);
                            iVar2 = this_00.Count;
                        } while ((index) < (iVar2));
                    }
                }
                return;
            });
            pUVar8 = this.LJDKHLPGINF;
            pUVar8.InitCbDisableNewTag(() =>
            {
                int iVar1;
                int iVar2;
                GameInfo this_00;
                int index;
                List<DisplayProductStr> pLVar3;
                UI_Shop_Banner pUVar4;
                DisplayProductStr GStack_90;
                DisplayProductStr GStack_70;

                if ((this.CIMGDBMINHF) != (null))
                {
                    pLVar3 = this.CIMGDBMINHF;
                    iVar1 = pLVar3.Count;
                    pUVar4 = this.LJDKHLPGINF;
                    iVar2 = pUVar4.GetCurrentPageIndex();
                    if ((iVar2) < (iVar1))
                    {
                        index = 0;
                        while (true)
                        {
                            pUVar4 = this.LJDKHLPGINF;
                            iVar1 = pUVar4.GetCurrentPageIndex();
                            if ((iVar1) < (index))
                            {
                                break;
                            }
                            this_00 = GameInfo.Instance;
                            pLVar3 = this.CIMGDBMINHF;
                            GStack_70 = pLVar3[index];
                            GStack_90 = GStack_70;
                            this_00.SaveLobbygoodsNewInfo(GStack_90);
                            index = (index) + (1);
                        }
                    }
                }
                return;
            });
            return;
        };
        var selectedId = IFCJKGHCNEB;
        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            this_03 = GameInfo.Instance;
            bVar1 = this_03.IsUseHiveInApp;
            if (bVar1)
            {
                HiveV4Info.LoadIapV4ShopInfoInHive(() => action.Invoke(selectedId), () => this.ClickBack());
                return;
            }
        }
        action.Invoke(selectedId);
        return;
    }
}