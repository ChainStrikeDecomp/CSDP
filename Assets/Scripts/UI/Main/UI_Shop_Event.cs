using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UPResourceManager;

public class UI_Shop_Event : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private UI_Shop_Etc DIFCNJMLPJH;
    private bool HNKKLLAIMLE;
    protected ICheckEventShop GKGLANCIDLL;
    private UILabel DFFBJPFIEDJ;
    private UISprite PHLKOKIHKLC;
    private WaitForSeconds HFLKGEIGGDM;

    public override void Awake()
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_Shop_Etc pUVar4;
        UIButton pUVar5;
        UIEventTrigger pUVar5_1;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        UIManager this_00;
        CheckEventShop this_01;
        UISprite this_02;
        UserInfo pPVar10;
        List<EventDelegate> pLVar11;
        Vector3 other;
        Vector3 VStack_70;
        Vector3 VStack_60;

        base.Awake();
        this.HNKKLLAIMLE = false;
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Shop_Etc>();
        this.DIFCNJMLPJH = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pLVar11 = pUVar5.onClick;
        EventDelegate.Set(pLVar11, this.ClickBack);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0120");
        pUVar7.text = pSVar9;
        pGVar3 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Goods/Label_Text");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("event_shop_001");
        pUVar7.text = pSVar9;
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Goods/Label_Time");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar7;
        this_00 = UIManager.Instance;
        bVar1 = this_00.IsMoreThanDefaultRatio();
        if (bVar1)
        {
            pTVar2 = this.JJMOAMBLDHO.Find("3DChar/Position");
            VStack_60 = new(-9.99f, -0.35f, 0);
            value_00.y = VStack_60.y;
            value_00.x = VStack_60.x;
            value_00.z = VStack_60.z;
            pTVar2.localPosition = value_00;
            other.z = 1.0f;
            other.x = 1.2f;
            other.y = 1.2f;
            VStack_70 = new(other.x, other.y, other.z);
            value.z = VStack_70.z;
            value.x = VStack_70.x;
            value.y = VStack_70.y;
            pTVar2.localScale = value;
        }
        SoundHelper.Play("bgm_menu01", 0.0f);
        this_01 = new(GameDefine.Shop_Type.Event);
        this.GKGLANCIDLL = this_01;
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Help/Icon");
        pUVar5_1 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar11 = pUVar5_1.onPress;
        EventDelegate.Set(pLVar11, this.PressBtnHelp);
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Help/Icon");
        pUVar5_1 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar11 = pUVar5_1.onRelease;
        EventDelegate.Set(pLVar11, this.ReleaseBtnHelp);
        pTVar2 = this.JJMOAMBLDHO.Find("Btn_Help/Icon");
        pUVar5_1 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar11 = pUVar5_1.onDragStart;
        EventDelegate.Set(pLVar11, this.ReleaseBtnHelp);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Goods/Icon");
        this_02 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = this_02;
        pPVar10 = UserInfo.Instance;
        pSVar9 = string.Format("ui_common_good_90{0:D2}", pPVar10.mEventGoodsType);
        this_02.spriteName = pSVar9;
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public override void OnRefreshMidNight()
    {
        bool bVar1;
        IEnumerator routine;
        GameObject this_01;
        string HHHAAPFAKPI;
        NetworkManager this_02;
        HttpData_ShopInfo BMNGCPCMGPJ;

        routine = this.UpdateTime();
        this.StopCoroutine(routine);
        this_01 = this.gameObject;
        bVar1 = this_01.activeSelf;
        if (bVar1)
        {
            var DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
            var uStack_3c = Inlined.FUN_013a5854(DStack_38);
            HHHAAPFAKPI = Inlined.FUN_024e61d4(uStack_3c);
            LocalPlayerData.SetData_2(LocalPlayerData.Type.EVENT_SHOP_BADGE, HHHAAPFAKPI);
            var shopType = 0;
            this_02 = NetworkManager.Instance;
            BMNGCPCMGPJ = new();
            this_02.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (IELJKKBGMEI) =>
            {
                bool bVar2;
                int iVar3;
                int iVar4;
                UserInfo pUVar5;
                Dictionary<string, object> GDCDAPAAKAG;
                object value;
                UIManager this_00;
                UI_TopInfo this_01;
                eGOODS[] MKIHBKGJBNC;
                UserInfo pPVar8;
                string pSVar9;
                TableManager pTVar10;
                List<ShopStr> CLPCNOCINAL;
                CommonMessageBox this_03;
                string AHFAENKFOJE;
                IEnumerator routine;
                bool uVar12;
                UISprite this_04;
                ICheckEventShop pIVar15;
                UI_Shop_Etc this_05;
                string AACDGMKJPIM;

                pUVar5 = UserInfo.Instance;
                pUVar5.SetShopObjList(IELJKKBGMEI);
                pUVar5 = UserInfo.Instance;
                pUVar5.SetGoodsMonthType(IELJKKBGMEI);
                bVar2 = IELJKKBGMEI.ContainsKey("goods");
                if (bVar2)
                {
                    pUVar5 = UserInfo.Instance;
                    GDCDAPAAKAG = IELJKKBGMEI["goods"] as Dictionary<string, object>;
                    pUVar5.ParseUserData(GDCDAPAAKAG);
                }
                bVar2 = IELJKKBGMEI.ContainsKey("event_end_timestamp");
                if (bVar2)
                {
                    pIVar15 = this.GKGLANCIDLL;
                    value = IELJKKBGMEI["event_end_timestamp"];
                    iVar3 = Convert.ToInt32(value);
                    pIVar15.SetEndTime(iVar3);
                }
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.EVENT_CASH;
                this_01.ShowOtherType(MKIHBKGJBNC);
                this_04 = this.PHLKOKIHKLC;
                pPVar8 = UserInfo.Instance;
                var uStack_54 = pPVar8.mEventGoodsType;
                pSVar9 = string.Format("ui_common_good_90{0:D2}", uStack_54);
                this_04.spriteName = pSVar9;
                pPVar8 = UserInfo.Instance;
                if ((pPVar8.mEventGoodsType) == (8))
                {
                    var DStack_48 = ServerTimeInfo.GetServerCurrentTime(true);
                    iVar4 = DStack_48.Year;
                    iVar3 = 0xb;
                    if ((iVar4) != (0x7e3))
                    {
                        iVar3 = 0xc;
                    }
                }
                else
                {
                    iVar3 = 0xc;
                }
                var shopType = iVar3;
                pTVar10 = TableManager.Instance;
                CLPCNOCINAL = pTVar10.GetShopTable_1((Shop_Type)shopType);
                this_05 = this.DIFCNJMLPJH;
                this_05.Set(CLPCNOCINAL, this.BuyAction, true);
                pIVar15 = this.GKGLANCIDLL;
                uVar12 = pIVar15.IsAbleToUseShop();
                if (!uVar12)
                {
                    this_03 = CommonMessageBox.Instance;
                    pTVar10 = TableManager.Instance;
                    pSVar9 = pTVar10.GetDescription("shop_0210_desc1");
                    AACDGMKJPIM = String.Empty;
                    pTVar10 = TableManager.Instance;
                    AHFAENKFOJE = pTVar10.GetDescription("common0003");
                    this_03.ShowOk(pSVar9, AACDGMKJPIM, AHFAENKFOJE, (PBFJCKMHFID) =>
                    {
                        if ((PBFJCKMHFID) != (UI_MessageBox.Action.OKorNO))
                        {
                            return;
                        }
                        this.ClickBack();
                        return;
                    });
                }
                routine = this.UpdateTime();
                this.StartCoroutine(routine);
                return;
            }, false);
        }
        return;
    }

    public UI_Shop_Event()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.HFLKGEIGGDM = this_00;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar2;
        UI_Lobby this_00;
        UI_TopInfo this_01;
        BaseMainUI this_02;
        Transform this_03;
        Vector3 value;

        if ((this.HNKKLLAIMLE) != (false))
        {
            pUVar2 = UIManager.Instance;
            this_00 = pUVar2.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby) as UI_Lobby;
            this_00.SettingChatBar();
            pUVar2 = UIManager.Instance;
            this_01 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            this_01.ShowLobbyType();
            SoundHelper.Play("bg_main", 0.0f);
            pUVar2 = UIManager.Instance;
            this_02 = pUVar2.GetCurrentMainUI();
            this_03 = this_02.transform;
            value = Vector3.one;
            this_03.localScale = value;
        }
        return;
    }

    public void PressBtnHelp()
    {
        TableManager pTVar1;

        pTVar1 = TableManager.Instance;
        var pSVar2 = pTVar1.GetDescription("lobby_0018");
        pTVar1 = TableManager.Instance;
        var pSVar3 = pTVar1.GetDescription("event_shop_004");
        var this_00 = UIManager.Instance.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
        this_00.Set_2(JJMOAMBLDHO.Find("Btn_Help/Tooltip position"), UIManager.Instance.transform, pSVar2, pSVar3);
        return;
    }

    public void ReleaseBtnHelp()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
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
            UIManager this_00;

            UIUtilityClass.UnlockScreen();
            this.Set();
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
            return;
        });
        return;
    }

    public void Set()
    {
        UserInfo pPVar1;
        DateTime DStack_28;

        pPVar1 = UserInfo.Instance;
        if ((pPVar1.mEventGoodsType) == (8))
        {
            DStack_28 = ServerTimeInfo.GetServerCurrentTime(true);
            // check Ghidra. compares the year to 2019?
            //DStack_28.Year;
            //method = extraout_x1_01;
        }
        this.SendShopInfo((Shop_Type) pPVar1.mEventGoodsType);
        this.SetShopData();
        return;
    }

    public void SetShopData()
    {
        UI_Shop_Talk this_00;

        this_00 = this.DIFCNJMLPJH.mTalk;
        this_00.SetEventShop();
        return;
    }

    public void SendShopInfo(GameDefine.Shop_Type BGMAEMKIPDC)
    {
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;
        
        var shopType = Shop_Type.None;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (Dictionary<string, object> IELJKKBGMEI) =>
        {
            bool bVar3;
            int iVar4;
            int iVar5;
            UserInfo pUVar6;
            object value;
            UserInfo pPVar8;
            TableManager pTVar9;
            List<ShopStr> CLPCNOCINAL;
            UIManager pUVar10;
            BaseMainUI this_01;
            Transform this_02;
            GameObject BGPFPBHEKJL;
            UPSceneManager this_03;
            UI_TopInfo this_04;
            eGOODS[] MKIHBKGJBNC;
            string LNENGBAHBKI;
            IEnumerator routine;
            int piVar15;
            UISprite this_05;
            ICheckEventShop pIVar16;
            UI_Shop_Etc this_06;
            Vector3 value_00;
            DateTime DStack_68;

            pUVar6 = UserInfo.Instance;
            pUVar6.SetShopObjList(IELJKKBGMEI);
            pUVar6 = UserInfo.Instance;
            pUVar6.SetMagicShopObj(IELJKKBGMEI);
            pUVar6 = UserInfo.Instance;
            pUVar6.SetGoodsMonthType(IELJKKBGMEI);
            bVar3 = IELJKKBGMEI.ContainsKey("event_end_timestamp");
            if (bVar3)
            {
                pIVar16 = this.GKGLANCIDLL;
                value = IELJKKBGMEI["event_end_timestamp"];
                iVar4 = Convert.ToInt32(value);
                pIVar16.SetEndTime(iVar4);
            }
            pPVar8 = UserInfo.Instance;
            if ((pPVar8.mEventGoodsType) == (8))
            {
                DStack_68 = ServerTimeInfo.GetServerCurrentTime(true);
                iVar5 = DStack_68.Year;
                iVar4 = 0xb;
                if ((iVar5) != (0x7e3))
                {
                    iVar4 = 0xc;
                }
            }
            else
            {
                iVar4 = 0xc;
            }
            shopType = (Shop_Type)iVar4;
            pTVar9 = TableManager.Instance;
            CLPCNOCINAL = pTVar9.GetShopTable_1(shopType);
            this_06 = this.DIFCNJMLPJH;
            this_06.Set(CLPCNOCINAL, this.BuyAction, false);
            pUVar10 = UIManager.Instance;
            this_01 = pUVar10.GetCurrentMainUI();
            this_02 = this_01.transform;
            value_00 = Vector3.one;
            this_02.localScale = value_00;
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this_03 = UPSceneManager.Instance;
            this_03.EndFade(null, 0.5f);
            pTVar9 = TableManager.Instance;
            bVar3 = pTVar9.IsBlockedFunctionControl("201_7_6");
            if (bVar3)
            {
                pUVar10 = UIManager.Instance;
                this_04 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.EVENT_CASH;
            }
            else
            {
                pUVar10 = UIManager.Instance;
                this_04 = pUVar10.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                bVar3 = this_04 == null;
                if (bVar3)
                {
                    pUVar10 = UIManager.Instance;
                    this_04 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                }
                MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
                MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.EVENT_CASH;
            }
            this_04.ShowOtherType(MKIHBKGJBNC);
            this_05 = this.PHLKOKIHKLC;
            pPVar8 = UserInfo.Instance;
            var uStack_74 = pPVar8.mEventGoodsType;
            LNENGBAHBKI = string.Format("ui_common_good_90{0:D2}", uStack_74);
            this_05.spriteName = LNENGBAHBKI;
            this.HNKKLLAIMLE = true;
            routine = this.UpdateTime();
            this.StartCoroutine(routine);
            return;
        }, false);
        return;
    }

    public IEnumerator UpdateTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        TimeSpan t1;
        TableManager this_00;
        string LNENGBAHBKI;
        WaitForSeconds pWVar4;
        ICheckEventShop pIVar8;
        UILabel this_01;
        UI_Shop_Event pUVar9;

        bool BLOJAADLLBK = false;

        while (true)
        {
            pUVar9 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((BLOJAADLLBK) != (false))
                {
                    yield break;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                BLOJAADLLBK = false;
                DKPPOLODFOJ = -(1);
            }
            pIVar8 = pUVar9.GKGLANCIDLL;
            t1 = pIVar8.GetEventShopRemainTime();
            bVar1 = t1 <= TimeSpan.Zero;
            if (bVar1)
            {
                BLOJAADLLBK = true;
                this_01 = pUVar9.DFFBJPFIEDJ;
                this_00 = TableManager.Instance;
                LNENGBAHBKI = this_00.GetDescription("event_shop_003");
            }
            else
            {
                this_01 = pUVar9.DFFBJPFIEDJ;
                LNENGBAHBKI = UIUtilityClass.GetRemainTimeShortText(t1);
            }
            this_01.text = LNENGBAHBKI;
            pWVar4 = pUVar9.HFLKGEIGGDM;
            DKPPOLODFOJ = 1;
            HNDLHAEMIJF = pWVar4;
            yield return HNDLHAEMIJF; continue;
        }
    }
}