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

    private IEnumerator UpdateTime()
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }

    public void PressBtnHelp()
    {
        throw new NotImplementedException();
    }

    public void ReleaseBtnHelp()
    {
        throw new NotImplementedException();
    }

    public void BuyAction(ShopStr s)
    {
        throw new NotImplementedException();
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
        this.SendShopInfo(pPVar1.mEventGoodsType);
        this.SetShopData();
        return;
    }

    private void SetShopData()
    {
        throw new NotImplementedException();
    }

    private void SendShopInfo(int mEventGoodsType)
    {
        throw new NotImplementedException();
    }
}