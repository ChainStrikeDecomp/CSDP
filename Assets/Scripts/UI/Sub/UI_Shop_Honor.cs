using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Shop_Honor : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UI_Shop_Etc DIFCNJMLPJH;
    private bool HNKKLLAIMLE;
    private UI_Sort DBCNKGIAGDM;
    private Action MLGGBJFANOP;
    private eTYPE IJJNPDEFMJL;
    private UIButton ODKBPFMNGHB;

    public enum eTYPE
    {
        NONE = -1,
        HONOR = 0,
        CRONOUS = 1,
        GUILD = 2,
        WORLD_BOSS = 3,
        SOUL_STONE = 4
    }

    public override void Awake()
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar2;
        eMAIN_UI UVar3;
        Transform pTVar4;
        GameObject pGVar5;
        UI_Shop_Etc pUVar6;
        UIButton pUVar7;
        UILabel this_01;
        TableManager pTVar8;
        string pSVar9;
        UIManager pUVar10;
        UI_Sort this_02;
        UI_Sort.MenuData[] EEMFCPFOACA;
        UI_Lobby this_03;
        List<EventDelegate> GKMEFHBPPKM;
        Vector3 VStack_80;
        Vector3 VStack_70;

        base.Awake();
        this.HNKKLLAIMLE = false;
        pTVar4 = this.transform;
        this.JJMOAMBLDHO = pTVar4;
        pGVar5 = pTVar4.gameObject;
        pUVar6 = pGVar5.AddComponent<UI_Shop_Etc>();
        this.DIFCNJMLPJH = pUVar6;
        pTVar4 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar7 = pTVar4.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar4 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        this_01 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0075");
        this_01.text = pSVar9;
        pGVar5 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pUVar10 = UIManager.Instance;
        bVar2 = pUVar10.IsMoreThanDefaultRatio();
        if (bVar2)
        {
            pTVar4 = this.JJMOAMBLDHO.Find("3DChar/Position");
            VStack_70 = new(-9.99f, -0.35f, 0);
            value_00.z = VStack_70.z;
            value_00.x = VStack_70.x;
            value_00.y = VStack_70.y;
            pTVar4.localPosition = value_00;
            VStack_80 = new(1.2f, 1.2f, 1);
            value.z = VStack_80.z;
            value.x = VStack_80.x;
            value.y = VStack_80.y;
            pTVar4.localScale = value;
        }
        pTVar4 = this.JJMOAMBLDHO.Find("UI_Shop_Honor_Button_Sort");
        pGVar5 = pTVar4.gameObject;
        this_02 = pGVar5.AddComponent<UI_Sort>();
        this.DBCNKGIAGDM = this_02;
        EEMFCPFOACA = new UI_Sort.MenuData[5];
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0034");
        EEMFCPFOACA[0].mName = pSVar9;
        EEMFCPFOACA[0].mCallback = () => this.SetShopData(UI_Shop_Honor.eTYPE.HONOR);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0035");
        EEMFCPFOACA[1].mName = pSVar9;
        EEMFCPFOACA[1].mCallback = () => this.SetShopData(UI_Shop_Honor.eTYPE.CRONOUS);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0065");
        EEMFCPFOACA[2].mName = pSVar9;
        EEMFCPFOACA[2].mCallback = () => this.SetShopData(UI_Shop_Honor.eTYPE.GUILD);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0076");
        EEMFCPFOACA[3].mName = pSVar9;
        EEMFCPFOACA[3].mCallback = () => this.SetShopData(UI_Shop_Honor.eTYPE.WORLD_BOSS);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0074");
        EEMFCPFOACA[4].mName = pSVar9;
        EEMFCPFOACA[4].mCallback = () => this.SetShopData(UI_Shop_Honor.eTYPE.SOUL_STONE);
        this_02.Init(EEMFCPFOACA);
        this.InitGuildTotem();
        SoundHelper.Play("bgm_menu01", 0.0f);
        pTVar8 = TableManager.Instance;
        bVar2 = pTVar8.IsBlockedFunctionControl("135_7_2");
        if (!(bVar2))
        {
            pUVar10 = UIManager.Instance;
            UVar3 = pUVar10.GetCurrentMainUiType();
            if ((UVar3) == (UIManager.eMAIN_UI.UI_Lobby))
            {
                pUVar10 = UIManager.Instance;
                this_03 = pUVar10.GetCurrentMainUI() as UI_Lobby;
                this_03.SetLobbyBackGroundActive(false);
            }
        }
        return;
    }

    public void OnDisable()
    {
        bool bVar1;
        TableManager this_00;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("135_7_2");
        if (bVar1)
        {
            this.ClickBack();
            return;
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        bool bVar2;
        eMAIN_UI UVar3;
        TableManager this_00;
        UIManager pUVar4;
        UI_Lobby pUVar5;
        UI_TopInfo this_01;
        UI_WorldBoss pBVar7;
        BaseMainUI pBVar7_00;
        UI_Cronous this_02;
        UI_Guild_Battle this_03;
        UI_Pvp this_04;
        UI_Char this_05;
        UI_TopInfo.eGOODS[] pUVar8;
        GameObject this_06;
        Transform this_07;
        int uVar9;
        string ppSVar14;
        Vector3 value;

        if ((this.HNKKLLAIMLE) == (false))
        {
            return;
        }
        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("135_7_2");
        if (!(bVar2))
        {
            pUVar4 = UIManager.Instance;
            UVar3 = pUVar4.GetCurrentMainUiType();
            if ((UVar3) == (UIManager.eMAIN_UI.UI_Lobby))
            {
                pUVar4 = UIManager.Instance;
                pUVar5 = pUVar4.GetCurrentMainUI() as UI_Lobby;
                bVar2 = pUVar5 != null;
                if (bVar2)
                {
                    pUVar5.SetLobbyBackGroundActive(true);
                }
            }
        }
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Honor);
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        pUVar4 = UIManager.Instance;
        UVar3 = pUVar4.GetCurrentMainUiType();
        if ((UVar3) < UIManager.eMAIN_UI.UI_Collection)
        {
            switch (UVar3)
            {
                case UIManager.eMAIN_UI.UI_Cronous:
                    pUVar8 = new UI_TopInfo.eGOODS[1];
                    pUVar8[0] = UI_TopInfo.eGOODS.PVE;
                    this_01.ShowOtherType(pUVar8);
                    pUVar4 = UIManager.Instance;
                    this_02 = pUVar4.GetCurrentMainUI() as UI_Cronous;
                    bVar2 = this_02 != null;
                    if (bVar2)
                    {
                        this_02.SettingChatBar();
                    }
                    break;
                case UIManager.eMAIN_UI.UI_Char:
                    pUVar4 = UIManager.Instance;
                    this_05 = pUVar4.GetCurrentMainUI() as UI_Char;
                    bVar2 = this_05 != null;
                    if (bVar2)
                    {
                        this_05.Refresh_1();
                        this_05.SetTopInfo();
                    }
                    pUVar4 = UIManager.Instance;
                    pBVar7_00 = pUVar4.GetCurrentMainUI();
                    this_07 = pBVar7_00.transform;
                    value = Vector3.one;
                    this_07.localScale = value;
                    return;
                case UIManager.eMAIN_UI.UI_Goodwill_Char:
                case UIManager.eMAIN_UI.UI_Refinery:
                    pUVar4 = UIManager.Instance;
                    pBVar7_00 = pUVar4.GetCurrentMainUI();
                    this_07 = pBVar7_00.transform;
                    value = Vector3.one;
                    this_07.localScale = value;
                    return;
                case UIManager.eMAIN_UI.UI_Arena:
                    pUVar8 = new UI_TopInfo.eGOODS[1];
                    pUVar8[0] = UI_TopInfo.eGOODS.HONOR;
                    this_01.ShowOtherType(pUVar8);
                    break;
                case UIManager.eMAIN_UI.UI_Pvp:
                    pUVar8 = new UI_TopInfo.eGOODS[2];
                    uVar9 = pUVar8.Length;
                    pUVar8[0] = UI_TopInfo.eGOODS.PVP;
                    pUVar8[1] = UI_TopInfo.eGOODS.HONOR;
                    this_01.ShowOtherType(pUVar8);
                    pUVar4 = UIManager.Instance;
                    this_04 = pUVar4.GetCurrentMainUI() as UI_Pvp;
                    bVar2 = this_04 != null;
                    if (bVar2)
                    {
                        this_04.SettingChatBar();
                        this_06 = this_04.gameObject;
                        this_06.SetActive(true);
                    }
                    break;
                default:
                    if ((UVar3) != (UIManager.eMAIN_UI.UI_Lobby))
                    {
                        pUVar4 = UIManager.Instance;
                        pBVar7_00 = pUVar4.GetCurrentMainUI();
                        this_07 = pBVar7_00.transform;
                        value = Vector3.one;
                        this_07.localScale = value;
                        return;
                    }
                    this_01.ShowLobbyType();
                    pUVar4 = UIManager.Instance;
                    pUVar5 = pUVar4.GetCurrentMainUI() as UI_Lobby;
                    pUVar5.SettingChatBar();
                    ppSVar14 = "bg_main";
                    SoundHelper.Play(ppSVar14, 0.0f);
                    pUVar4 = UIManager.Instance;
                    pBVar7_00 = pUVar4.GetCurrentMainUI();
                    this_07 = pBVar7_00.transform;
                    value = Vector3.one;
                    this_07.localScale = value;
                    return;
            }
            ppSVar14 = "bg_adventure";
        }
        else
        {
            if ((UVar3) != (UIManager.eMAIN_UI.UI_Guild_Battle))
            {
                if ((UVar3) != (UIManager.eMAIN_UI.UI_WorldBoss))
                {
                    pUVar4 = UIManager.Instance;
                    pBVar7_00 = pUVar4.GetCurrentMainUI();
                    this_07 = pBVar7_00.transform;
                    value = Vector3.one;
                    this_07.localScale = value;
                    return;
                }
                pUVar4 = UIManager.Instance;
                pBVar7 = pUVar4.GetCurrentMainUI() as UI_WorldBoss;
                bVar2 = pBVar7 != null;
                if (!(bVar2))
                {
                    pUVar4 = UIManager.Instance;
                    pBVar7_00 = pUVar4.GetCurrentMainUI();
                    this_07 = pBVar7_00.transform;
                    value = Vector3.one;
                    this_07.localScale = value;
                    return;
                }
                pUVar8 = new UI_TopInfo.eGOODS[1];
                pUVar8[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY;
                this_01.ShowOtherType(pUVar8);
                ppSVar14 = "bgm_worldboss_ready";
                SoundHelper.Play(ppSVar14, 0.0f);
                pUVar4 = UIManager.Instance;
                pBVar7_00 = pUVar4.GetCurrentMainUI();
                this_07 = pBVar7_00.transform;
                value = Vector3.one;
                this_07.localScale = value;
                return;
            }
            pUVar4 = UIManager.Instance;
            this_03 = pUVar4.GetCurrentMainUI() as UI_Guild_Battle;
            bVar2 = this_03 != null;
            if (!(bVar2))
            {
                pUVar4 = UIManager.Instance;
                pBVar7_00 = pUVar4.GetCurrentMainUI();
                this_07 = pBVar7_00.transform;
                value = Vector3.one;
                this_07.localScale = value;
                return;
            }
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            this_03.SetActive_BackgroundCamera(true);
            ppSVar14 = "bgm_guildbattle";
        }
        SoundHelper.Play(ppSVar14, 0.0f);
        pUVar4 = UIManager.Instance;
        pBVar7_00 = pUVar4.GetCurrentMainUI();
        this_07 = pBVar7_00.transform;
        value = Vector3.one;
        this_07.localScale = value;
        return;
    }

    public override void OnRefreshMidNight()
    {
        bool bVar1;
        GameObject this_00;
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (!(bVar1))
        {
            return;
        }
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (IELJKKBGMEI) =>
        {
            bool bVar1;
            int iVar2;
            UserInfo this_00;
            TableManager this_01;
            List<ShopStr> pLVar3;
            Action<ShopStr> pAVar4;
            GameDefine.Shop_Type OMFLOJFMKNO;
            UI_Shop_Etc this_03;

            this_00 = UserInfo.Instance;
            this_00.SetShopObjList(IELJKKBGMEI);
            switch (this.IJJNPDEFMJL)
            {
                case eTYPE.HONOR:
                    this_01 = TableManager.Instance;
                    OMFLOJFMKNO = Shop_Type.Honor;
                    break;
                case eTYPE.CRONOUS:
                    this_01 = TableManager.Instance;
                    OMFLOJFMKNO = Shop_Type.Cronous;
                    break;
                case eTYPE.GUILD:
                    this_01 = TableManager.Instance;
                    OMFLOJFMKNO = Shop_Type.Guild;
                    break;
                case eTYPE.WORLD_BOSS:
                    this_01 = TableManager.Instance;
                    OMFLOJFMKNO = Shop_Type.WorldBoss;
                    break;
                case eTYPE.SOUL_STONE:
                    this_01 = TableManager.Instance;
                    OMFLOJFMKNO = Shop_Type.SoulStone;
                    break;
                default:
                    return;
            }
            pLVar3 = this_01.GetShopDisplayTable(OMFLOJFMKNO, Shop_Tab_Tmp.Item);
            this_03 = this.DIFCNJMLPJH;
            pAVar4 = this.BuyAction;
            this_03.Set(pLVar3, pAVar4, false);
        }, false);
        return;
    }

    public UI_Shop_Honor()
    {
        this.IJJNPDEFMJL = eTYPE.NONE;
        return;
    }

    public void InitGuildTotem()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        GameObject this_02;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Shop_Honor_Btn_Totem");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.ODKBPFMNGHB = pUVar2;
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Guild_Totem_Setting);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Shop_Honor_Btn_Totem/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("guild_default_59");
        this_00.text = LNENGBAHBKI;
        this_02 = this.ODKBPFMNGHB.gameObject;
        this_02.SetActive(false);
        return;
    }

    public void Set(UI_Shop_Honor.eTYPE EODEHPPLFGM, Action CLMJEMIFADL)
    {
        this.MLGGBJFANOP = CLMJEMIFADL;
        this.DBCNKGIAGDM.SetState((int)EODEHPPLFGM);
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
        OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type)IBGOEPGMGBN.mDetailPopup;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_01.Init(OMFLOJFMKNO, GStack_240, () =>
        {
            UIManager this_00;
            UI_Shop_Honor this_01;

            UIUtilityClass.UnlockScreen();
            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Shop_Honor) as UI_Shop_Honor;
            this_01.Set(this.IJJNPDEFMJL, null);
            return;
        });
        return;
    }

    public void SetShopData(UI_Shop_Honor.eTYPE EODEHPPLFGM)
    {
        Action this_00;
        GameObject this_01;
        GameDefine.Shop_Type BGMAEMKIPDC;
        UI_Shop_Talk this_02;
        eTYPE method_00;

        if ((EODEHPPLFGM) == (UI_Shop_Honor.eTYPE.GUILD))
        {
            this_00 = () =>
            {
                bool bVar2;
                eMAIN_UI UVar3;
                GameObject this_00;
                UIManager pUVar4;
                BaseMainUI x;
                UI_Guild_Battle this_01;
                UI_Shop_Honor this_02;

                this_00 = this.ODKBPFMNGHB.gameObject;
                this_00.SetActive(true);
                pUVar4 = UIManager.Instance;
                UVar3 = pUVar4.GetCurrentMainUiType();
                if ((UVar3) != (UIManager.eMAIN_UI.UI_Guild_Battle))
                {
                    this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.GUILD);
                    return;
                }
                pUVar4 = UIManager.Instance;
                x = pUVar4.GetCurrentMainUI();
                bVar2 = x != null;
                if (!(bVar2))
                {
                    this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.GUILD);
                    return;
                }
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.GetCurrentMainUI() as UI_Guild_Battle;
                bVar2 = this_01 != null;
                if (bVar2)
                {
                    this_01.SetActive_BackgroundCamera(false);
                }
                this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.GUILD);
                return;
            };
            method_00 = eTYPE.GUILD;
            BGMAEMKIPDC = GameDefine.Shop_Type.Guild;
        }
        else
        {
            this_01 = this.ODKBPFMNGHB.gameObject;
            method_00 = eTYPE.HONOR;
            this_01.SetActive(false);
            switch (EODEHPPLFGM)
            {
                case eTYPE.HONOR:
                    this_00 = () =>
                    {
                        bool bVar2;
                        eMAIN_UI UVar3;
                        UIManager pUVar4;
                        BaseMainUI x;

                        pUVar4 = UIManager.Instance;
                        UVar3 = pUVar4.GetCurrentMainUiType();
                        if ((UVar3) != (UIManager.eMAIN_UI.UI_Pvp))
                        {
                            this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.HONOR);
                            return;
                        }
                        pUVar4 = UIManager.Instance;
                        x = pUVar4.GetCurrentMainUI();
                        bVar2 = x != null;
                        if (bVar2)
                        {
                            x.gameObject.SetActive(false);
                        }
                        this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.HONOR);
                        return;
                    };
                    BGMAEMKIPDC = Shop_Type.Honor;
                    method_00 = eTYPE.HONOR;
                    break;
                case eTYPE.CRONOUS:
                    this_00 = () => this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.CRONOUS);
                    method_00 = eTYPE.CRONOUS;
                    BGMAEMKIPDC = Shop_Type.Cronous;
                    break;
                default:
                    this_02 = this.DIFCNJMLPJH.mTalk;
                    this_02.SetUniqueShop();
                    return;
                case eTYPE.WORLD_BOSS:
                    this_00 = () => this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.WORLD_BOSS);
                    method_00 = eTYPE.WORLD_BOSS;
                    BGMAEMKIPDC = Shop_Type.WorldBoss;
                    break;
                case eTYPE.SOUL_STONE:
                    this_00 = () => this.SetTopGoodsUI(UI_Shop_Honor.eTYPE.SOUL_STONE);
                    method_00 = eTYPE.SOUL_STONE;
                    BGMAEMKIPDC = Shop_Type.SoulStone;
                    break;
            }
        }
        this.SendShopInfo(method_00, BGMAEMKIPDC, GameDefine.Shop_Tab_Tmp.Item, this_00);
        this_02 = this.DIFCNJMLPJH.mTalk;
        this_02.SetUniqueShop();
        return;
    }

    public void SendShopInfo(UI_Shop_Honor.eTYPE EODEHPPLFGM, GameDefine.Shop_Type BGMAEMKIPDC, GameDefine.Shop_Tab_Tmp CIOLHGHMNNN, Action CLMJEMIFADL)
    {
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;

        var shop_type = BGMAEMKIPDC;
        var shop_tab_tmp = CIOLHGHMNNN;
        var eType = EODEHPPLFGM;
        var callback = CLMJEMIFADL;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (IELJKKBGMEI) =>
        {
            UserInfo pUVar1;
            TableManager this_00;
            List<ShopStr> CLPCNOCINAL;
            UIManager this_02;
            BaseMainUI this_03;
            Transform this_04;
            GameObject BGPFPBHEKJL;
            UPSceneManager this_05;
            Action this_06;
            UI_Shop_Etc this_07;
            Vector3 value;

            pUVar1 = UserInfo.Instance;
            pUVar1.SetShopObjList(IELJKKBGMEI);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopObj(IELJKKBGMEI);
            this_00 = TableManager.Instance;
            CLPCNOCINAL = this_00.GetShopDisplayTable(shop_type, shop_tab_tmp);
            this_07 = DIFCNJMLPJH;
            this_07.Set(CLPCNOCINAL, this.BuyAction, (IJJNPDEFMJL) != (eType));
            this_02 = UIManager.Instance;
            this_03 = this_02.GetCurrentMainUI();
            this_04 = this_03.transform;
            value = Vector3.zero;
            this_04.localScale = value;
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_05 = UPSceneManager.Instance;
            this_05.EndFade(null, 0.5f);
            if ((this.MLGGBJFANOP) != (null))
            {
                this_06 = this.MLGGBJFANOP;
                this_06.Invoke();
            }
            if ((callback) != (null))
            {
                callback.Invoke();
            }
            this.HNKKLLAIMLE = true;
            this.IJJNPDEFMJL = eType;
            return;
        }, false);
        return;
    }

    public void SetTopGoodsUI(UI_Shop_Honor.eTYPE EODEHPPLFGM)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        UI_TopInfo.eGOODS UVar5;

        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        bVar2 = this_00 == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        }
        switch (EODEHPPLFGM)
        {
            case eTYPE.HONOR:
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                UVar5 = UI_TopInfo.eGOODS.HONOR;
                break;
            case eTYPE.CRONOUS:
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                UVar5 = UI_TopInfo.eGOODS.ANCIENT_RUNE;
                break;
            case eTYPE.GUILD:
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                UVar5 = UI_TopInfo.eGOODS.GUILD_COIN;
                break;
            case eTYPE.WORLD_BOSS:
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                UVar5 = UI_TopInfo.eGOODS.PIECE_OF_STAR;
                break;
            case eTYPE.SOUL_STONE:
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                UVar5 = UI_TopInfo.eGOODS.SOUL_STONE;
                break;
            default:
                return;
        }
        MKIHBKGJBNC[0] = UVar5;
        this_00.ShowOtherType(MKIHBKGJBNC);
        return;
    }
}