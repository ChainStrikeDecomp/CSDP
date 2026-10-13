using hive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Shop_Costume : BaseMainUI
{
    private BottomTab[] NAFGHJGGJHE;
    private UI_Shop_Talk HMEMPCEPEEK;
    private List<GameDefine.ShopStr> HLPNNJFFNAJ;
    private ICheckValidInAppPurchase AMKAMJPGMGH;
    private GameObject NELPNOHAGDB;
    private bool MKMLMDLJNEI;
    public const int HIDECODE_OFFERWALL_SHOP_ID = 12000;
    private Transform JONBPMPOIPO;
    private List<UI_Shop_NormalSlot> HLOBHPHCEGP;
    private UIGrid OJLGAHNIKOG;
    private UIScrollView FECHODPADKK;
    private UI_Shop_Costume_NormalSlot IILPEDLDAKG;
    private List<UI_Shop_Costume_NormalSlot> HPNFGCIODAN;
    private UI_Shop_Banner KOGOAMGJBFL;
    private Transform DIFGCPKNEEH;
    private GameObject HJHEJPAHMLK;
    private Transform ANALBHNDIBO;
    private Transform IKNMEBBDCOM;
    private Transform DCKPPFILHCM;
    private Transform BNDPEEIMPAH;
    private GameObject[] MPKDIDMOHHJ;
    private WaitForFixedUpdate PAEFJHGOIFG;
    private bool HLMHFHACKGG;
    private List<GameDefine.ShopStr> OJCKCACDEIF;
    private List<GameDefine.ShopStr> EHIIIPEMALC;
    private List<GameDefine.DisplayProductStr> CHGGKOAFEIA;
    private List<GameDefine.DisplayProductStr> DFMBLNCACJH;
    private GameObject AALCPIFBBLK;
    private UIButton ALACKOJHLEA;
    private UILabel BLAOBBIPPIB;
    private GameObject PKEDMCEJOJH;
    private List<DropListSlot> CIMOLCPHJAO;
    private GameDefine.Shop_Tab_Tmp FEFDAKDGOJF;
    private GameObject DDLJPOMLAMH;
    private UIInput KGPHHEINDOJ;
    private bool HCECBNAGDAI;

    // intentionally disabled.
    public bool CanIPurchaseInappItems { get => false; }

    public enum TabType
    {
        LIMIT_PACKAGE = 0,
        COSTUME = 1,
        BG = 2,
        MAX = 3
    }

    private struct BottomTab
    {
        public UIToggle mTg;
        public UIButton mBt;
        public GameObject mGoHot;
        public GameObject mGoNew;
        public GameObject mGoLock;
    }

    private class DropListSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;
        private GameDefine.Shop_Tab_Tmp PONNLKIGMLG;

        public void Set(GameDefine.Shop_Tab_Tmp FPBBKDJOOLI, GameDefine.Shop_Tab_Tmp OLLFIIKMPFC, Action<Shop_Tab_Tmp> HPKAGJKGDMC)
        {
            Transform pTVar1;
            UIButton pUVar2;
            GameObject pGVar3;
            UILabel[] pUVar4;
            UILabel pUVar5;
            TableManager this_01;
            string pSVar8;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel[] pUVar9;
            int iStack_44;
            
            var action = HPKAGJKGDMC;
            var categoryTab = FPBBKDJOOLI;
            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Block");
            pGVar3 = pTVar1.gameObject;
            this.AJFHKKHAJKB = pGVar3;
            pUVar4 = new UILabel[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Block/Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[0] = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[1] = pUVar5;
            this.DDNLDGNMECP = pUVar4;
            this.PONNLKIGMLG = categoryTab;
            pUVar5 = pUVar4[0];
            this_01 = TableManager.Instance;
            iStack_44 = (int)categoryTab + (0x31);
            pSVar8 = UtilityClass.StrFormat("shop00{0}", iStack_44);
            pSVar8 = this_01.GetDescription(pSVar8);
            pUVar5.text = pSVar8;
            pUVar4 = this.DDNLDGNMECP;
            pUVar9 = this.DDNLDGNMECP;
            pUVar5 = pUVar4[1];
            if ((pUVar9[0]) != (null))
            {
                pSVar8 = pUVar9[0].text;
                pUVar5.text = pSVar8;
                if ((this.GEEBCHFPLPA) != (null))
                {
                    GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        action.Invoke(categoryTab);
                        return;
                    });
                    this.SetBlock(OLLFIIKMPFC);
                    return;
                }
            }
        }

        public void SetBlock(GameDefine.Shop_Tab_Tmp OLLFIIKMPFC)
        {
            GameDefine.Shop_Tab_Tmp GVar1;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.AJFHKKHAJKB;
            GVar1 = this.PONNLKIGMLG;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GVar1) == (OLLFIIKMPFC));
            return;
        }
    }

    public override void Awake()
    {
        Vector3 value;
        bool bVar1;
        UPResourceManager this_00;
        CheckInapp this_01;
        Transform pTVar3;
        GameObject pGVar4;
        UI_Shop_Talk pUVar5;
        UIManager pUVar6;
        UIToggle pUVar8;
        UIButton pUVar9;
        UIButton pUVar10;
        UILabel pUVar12;
        TableManager pTVar13;
        string pSVar14;
        UI_ChatBar this_03;
        UIButton pUVar17;
        SubscribeWhisperBadge this_04;
        UPSceneManager this_05;
        List<EventDelegate> pLVar24;
        BottomTab[] pUVar25;
        ICheckValidInAppPurchase pIVar26;
        int fVar27;
        Vector3 VVar28;
        Vector3 VVar29;
        Vector3 VStack_b0;
        Vector3 VStack_a0;
        Vector3 VStack_90;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        this_01 = new();
        this.AMKAMJPGMGH = this_01;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Character");
        pGVar4 = pTVar3.gameObject;
        pUVar5 = pGVar4.AddComponent<UI_Shop_Talk>();
        this.HMEMPCEPEEK = pUVar5;
        pUVar6 = UIManager.Instance;
        bVar1 = pUVar6.IsMoreThanDefaultRatio();
        if (bVar1)
        {
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Group_Character/Character");
            VVar28 = pTVar3.localScale;
            VVar28 = VVar28 * 1.2f;
            pTVar3.localScale = VVar28;
            VVar29 = pTVar3.localPosition;
            VStack_90 = new(0.0f, -(240.0f), 0.0f);
            VVar28.y = VStack_90.y;
            VVar28.x = VStack_90.x;
            VVar28.z = VStack_90.z;
            VVar28 = VVar29 + VVar28;
            pTVar3.localPosition = VVar28;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("3DChar/Position");
            VStack_a0 = new(-(10.0f), -(0.3f), 0.0f);
            VVar29.y = VStack_a0.y;
            VVar29.x = VStack_a0.x;
            VVar29.z = VStack_a0.z;
            pTVar3.localPosition = VVar29;
            VStack_b0 = new(1.2f, 1.2f, 1.0f);
            value.y = VStack_b0.y;
            value.x = VStack_b0.x;
            value.z = VStack_b0.z;
            pTVar3.localScale = value;
        }
        fVar27 = 0;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= (fVar27))
            {
                break;
            }
            pUVar25 = this.NAFGHJGGJHE;
            pTVar3 = this.transform;
            pSVar14 = UtilityClass.StrFormat("Group_Tab/Tab_{0}", fVar27);
            pTVar3 = pTVar3.Find(pSVar14);
            pUVar8 = pTVar3.GetComponent<UIToggle>();
            pUVar25[fVar27].mTg = pUVar8;
            pUVar25 = this.NAFGHJGGJHE;
            pTVar3 = this.transform;
            pSVar14 = UtilityClass.StrFormat("Group_Tab/Tab_{0}", fVar27);
            pTVar3 = pTVar3.Find(pSVar14);
            pUVar9 = pTVar3.GetComponent<UIButton>();
            pUVar25[fVar27].mBt = pUVar9;
            pUVar25 = this.NAFGHJGGJHE;
            pTVar3 = this.transform;
            pSVar14 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Tag_Hot", fVar27);
            pTVar3 = pTVar3.Find(pSVar14);
            pGVar4 = pTVar3.gameObject;
            pUVar25[fVar27].mGoHot = pGVar4;
            pUVar25 = this.NAFGHJGGJHE;
            pTVar3 = this.transform;
            pSVar14 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Tag_New", fVar27);
            pTVar3 = pTVar3.Find(pSVar14);
            pGVar4 = pTVar3.gameObject;
            pUVar25[fVar27].mGoNew = pGVar4;
            pTVar3 = this.transform;
            pSVar14 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Lock", fVar27);
            pTVar3 = pTVar3.Find(pSVar14);
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pUVar25 = this.NAFGHJGGJHE;
                pGVar4 = pTVar3.gameObject;
                pUVar25[fVar27].mGoLock = pGVar4;
                pUVar25 = this.NAFGHJGGJHE;
                pGVar4 = pUVar25[fVar27].mGoLock;
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
            pUVar25 = this.NAFGHJGGJHE;
            pUVar8 = pUVar25[fVar27].mTg;
            pUVar8.Set(false, false);
            fVar27 = (fVar27) + (1);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Top/Btn_Back");
        pUVar10 = pTVar3.GetComponent<UIButton>();
        pLVar24 = pUVar10.onClick;
        EventDelegate.Set(pLVar24, this.ClickBack);
        this.SetWithdrawDescriptionUI();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Tab_Normal/Group_Notice/Label");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0032");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Tab_Normal/Group_Notice/Btn_Notice");
        pUVar10 = pTVar3.GetComponent<UIButton>();
        pLVar24 = pUVar10.onClick;
        EventDelegate.Set(pLVar24, this.ClickWithdrawSubscription);
        this.SetTopGoodsUI();
        this.AwakeTabNormal();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Top/Label_Title");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0067");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Tab_Normal/Group_Notice/Btn_Notice/Label_Notice");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0033");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tab/Tab_0/Label_Tab");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0068");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tab/Tab_1/Label_Tab");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0069");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tab/Tab_2/Label_Tab");
        pUVar12 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("shop0070");
        pUVar12.text = pSVar14;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Chat");
        pUVar10 = pTVar3.GetComponent<UIButton>();
        pLVar24 = pUVar10.onClick;
        EventDelegate.Set(pLVar24, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        pTVar3 = pUVar10.transform;
        pTVar3 = pTVar3.Find("Background/Badge");
        pGVar4 = pTVar3.gameObject;
        this.NELPNOHAGDB = pGVar4;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pUVar6 = UIManager.Instance;
        this_03 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar3 = pUVar10.transform;
        this_03.Init_1(pTVar3, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        SoundHelper.Play("bgm_menu01", 0.0f);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Tab_Normal/Group_Navi/Navi_Banner/Dot/Icon_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Tab_Normal/Group_Navi/Navi_Banner_Big/Dot/Icon_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pUVar25 = this.NAFGHJGGJHE;
        pIVar26 = this.AMKAMJPGMGH;
        pGVar4 = pUVar25[0].mGoLock;
        var bVar2 = pIVar26.IsPossiblePurchase();
        UtilityClass.SetActiveSafe(pGVar4, !bVar2);
        pUVar25 = this.NAFGHJGGJHE;
        pGVar4 = pUVar25[0].mGoLock;
        pUVar17 = pGVar4.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar17.onClick;
        var PDEKLKOLGOG = this.AMKAMJPGMGH;
        EventDelegate.Set(GKMEFHBPPKM, PDEKLKOLGOG.PopupCheckValidInAppPurchase);
        pGVar4 = this.NELPNOHAGDB;
        this_04 = new(pGVar4);
        this.mIWhisper = this_04;
        this_05 = UPSceneManager.Instance;
        if ((this_05) != (null))
        {
            this_05.EndFade(null, 0.5f);
            return;
        }
    }

    public UI_Shop_Costume()
    {
        BottomTab[] pUVar1;
        List<UI_Shop_NormalSlot> this_00;
        List<UI_Shop_Costume_NormalSlot> this_01;
        WaitForFixedUpdate this_02;
        List<ShopStr> pLVar2;
        List<DisplayProductStr> pLVar3;
        List<DropListSlot> this_03;

        pUVar1 = new BottomTab[3];
        this.NAFGHJGGJHE = pUVar1;
        this_00 = new();
        this.HLOBHPHCEGP = this_00;
        this_01 = new();
        this.HPNFGCIODAN = this_01;
        this_02 = new();
        this.PAEFJHGOIFG = this_02;
        pLVar2 = new();
        this.OJCKCACDEIF = pLVar2;
        pLVar2 = new();
        this.EHIIIPEMALC = pLVar2;
        pLVar3 = new();
        this.CHGGKOAFEIA = pLVar3;
        pLVar3 = new();
        this.DFMBLNCACJH = pLVar3;
        this_03 = new();
        this.CIMOLCPHJAO = this_03;
    }

    public void SetTopGoodsUI()
    {
        UIManager.eMAIN_UI UVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;

        pUVar3 = UIManager.Instance;
        UVar2 = pUVar3.GetCurrentMainUiType();
        if ((UVar2) != (UIManager.eMAIN_UI.UI_Shop_Costume))
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_00.ShowOtherType(MKIHBKGJBNC);
        return;
    }

    public void ClickBack()
    {
        UPSceneManager this_00;
        IWhisperBadge pIVar7;

        pIVar7 = this.mIWhisper;
        if ((pIVar7) != (null))
        {
            pIVar7.Unsubscribe();
        }
        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            UPSceneManager this_00;

            this_00 = UPSceneManager.Instance;
            this_00.LoadSceneLobbyOther("Lobby", null);
            return;
        }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void ClickWithdrawSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.ShopWithdrawal, PromotionCustomType.VIEW);
        return;
    }

    public void SetWithdrawDescriptionUI()
    {
        bool LNENGBAHBKI;
        GameInfo this_00;
        Transform pTVar1;
        GameObject pGVar2;

        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Tab_Normal/Group_Notice");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Tab_Normal/Group_nonNotice");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, !LNENGBAHBKI);
        return;
    }

    public void AwakeTabNormal()
    {
        Transform pTVar1;
        UIScrollView pUVar2;
        UIGrid pUVar3;
        GameObject pGVar4;
        UI_Shop_Costume_NormalSlot this_00;
        UI_Shop_Banner pUVar5;
        GameObject[] pGVar6;
        UIInput pUVar9;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Tab_Normal");
        this.JONBPMPOIPO = pTVar1;
        pTVar1 = pTVar1.Find("Scroll View_Small_Thumbnail");
        pUVar2 = pTVar1.GetComponent<UIScrollView>();
        this.FECHODPADKK = pUVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small_Thumbnail/Grid");
        pUVar3 = pTVar1.GetComponent<UIGrid>();
        this.OJLGAHNIKOG = pUVar3;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small_Thumbnail/Grid/Goods");
        pGVar4 = pTVar1.gameObject;
        this_00 = pGVar4.AddComponent<UI_Shop_Costume_NormalSlot>();
        this.IILPEDLDAKG = this_00;
        pGVar4 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Banner_Big");
        pGVar4 = pTVar1.gameObject;
        pUVar5 = pGVar4.AddComponent<UI_Shop_Banner>();
        this.KOGOAMGJBFL = pUVar5;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Navi/Navi_Banner_Big");
        this.DIFGCPKNEEH = pTVar1;
        pTVar1 = pTVar1.Find("Dot");
        pGVar4 = pTVar1.gameObject;
        this.HJHEJPAHMLK = pGVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/L");
        this.ANALBHNDIBO = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/R");
        this.IKNMEBBDCOM = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb/L");
        this.DCKPPFILHCM = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb/R");
        this.BNDPEEIMPAH = pTVar1;
        pGVar6 = new GameObject[2];
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center");
        pGVar4 = pTVar1.gameObject;
        pGVar6[0] = pGVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb");
        pGVar4 = pTVar1.gameObject;
        pGVar6[1] = pGVar4;
        this.MPKDIDMOHHJ = pGVar6;
        this.InitNormalCategory();
        pTVar1 = this.JONBPMPOIPO.Find("Base/Group_Search");
        pGVar4 = pTVar1.gameObject;
        this.DDLJPOMLAMH = pGVar4;
        pTVar1 = pGVar4.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar9 = pTVar1.GetComponent<UIInput>();
        this.KGPHHEINDOJ = pUVar9;
        if ((pUVar9) != (null))
        {
            pUVar9.selectAllTextOnFocus = false;
            this.HCECBNAGDAI = false;
            this.SetSearch(this.SearchItemAction);
            this.HLMHFHACKGG = false;
            if ((this.DDLJPOMLAMH) != (null))
            {
                this.DDLJPOMLAMH.SetActive(false);
                return;
            }
        }
    }

    public void InitNormalCategory()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UILabel pUVar4;
        string n;
        DropListSlot this_00;
        UIButton pUVar5;
        List<EventDelegate> pLVar7;
        int iVar8;
        int iStack_64;

        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Costume_Button_Sort");
        pGVar2 = pTVar1.gameObject;
        this.AALCPIFBBLK = pGVar2;
        pUVar3 = pGVar2.GetComponent<UIButton>();
        this.ALACKOJHLEA = pUVar3;
        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Costume_Button_Sort/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.BLAOBBIPPIB = pUVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Costume_Button_Sort/DropList");
        pGVar2 = pTVar1.gameObject;
        this.PKEDMCEJOJH = pGVar2;
        this.CIMOLCPHJAO.Clear();
        pTVar1 = this.JONBPMPOIPO;
        iVar8 = 0;
        do
        {
            iStack_64 = iVar8;
            n = UtilityClass.StrFormat("Base/UI_Shop_Costume_Button_Sort/DropList/Menu{0}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            pGVar2 = pTVar1.gameObject;
            this_00 = pGVar2.AddComponent<DropListSlot>();
            this_00.Set((iVar8) + (Shop_Tab_Tmp.Skin_Costume_Cat_New), Shop_Tab_Tmp.Skin_Costume_Cat_New, (GameDefine.Shop_Tab_Tmp ICDPGAEOIEO) =>
            {
                this.SetCategoryDropdown(ICDPGAEOIEO);
                this.SetCashShopView(string.Empty);
                return;
            });
            this.CIMOLCPHJAO.Add(this_00);
            pTVar1 = this.JONBPMPOIPO;
            iVar8 = (iVar8) + (1);
        } while ((iVar8) != (2));
        pTVar1 = pTVar1.Find("Base/UI_Shop_Costume_Button_Sort/DropList/BackgroundBlack");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar7 = pUVar5.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.PKEDMCEJOJH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        });
        pLVar7 = this.ALACKOJHLEA.onClick;
        EventDelegate.Set(pLVar7, () =>
        {
            int iVar1;
            DropListSlot this_00;
            int index;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.PKEDMCEJOJH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            index = 0;
            while (true)
            {
                iVar1 = this.CIMOLCPHJAO.Count;
                if ((iVar1) <= (index))
                {
                    return;
                }
                this_00 = this.CIMOLCPHJAO[index];
                if ((this_00) == (null))
                {
                    break;
                }
                this_00.SetBlock(this.FEFDAKDGOJF);
                index = (index) + (1);
            }
        });
        return;
    }

    public void SearchItemAction(string CJKIHDINGAE)
    {
        int iVar1;
        TableManager pTVar2;
        string pSVar3;
        List<ShopStr> this_00;
        CommonMessageBox pCVar4;
        UIInput this_01;
        GameTableDataStr GVar7;
        int iStack_44;

        iVar1 = CJKIHDINGAE.Length;
        pTVar2 = TableManager.Instance;
        GVar7 = pTVar2.GetGameInfo(0xc35d2, 0);
        if ((GVar7.mValue01) <= (iVar1))
        {
            pTVar2 = TableManager.Instance;
            this_00 = pTVar2.GetCostumeShopSortDisplayOrder(Shop_Type.Skin, this.FEFDAKDGOJF, CJKIHDINGAE);
            iVar1 = this_00.Count;
            if ((iVar1) != (0))
            {
                this.SetCashShopView(CJKIHDINGAE);
                return;
            }
            pCVar4 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("shop0081");
            pCVar4.ShowOk(pSVar3, string.Empty, string.Empty, null);
            return;
        }
        this_01 = this.KGPHHEINDOJ;
        pSVar3 = this_01.defaultText;
        this_01.value = pSVar3;
        this.SetCashShopView(string.Empty);
        pCVar4 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("shop0082");
        pTVar2 = TableManager.Instance;
        GVar7 = pTVar2.GetGameInfo(0xc35d2, 0);
        iStack_44 = GVar7.mValue01;
        pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_44);
        pCVar4.ShowOk(pSVar3, string.Empty, string.Empty, null);
        return;
    }

    public void SetSearch(Action<string> FLLECGFAEAH)
    {
        bool bVar1;
        string pSVar2;
        TableManager this_01;
        List<EventDelegate> GKMEFHBPPKM;
        UIInput pUVar3;
        
        var searchAction = FLLECGFAEAH;
        pUVar3 = this.KGPHHEINDOJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            pUVar3 = this.KGPHHEINDOJ;
            pSVar2 = pUVar3.defaultText;
            pUVar3.value = pSVar2;
        }
        this.HCECBNAGDAI = true;
        pUVar3 = this.KGPHHEINDOJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            pUVar3 = this.KGPHHEINDOJ;
            this_01 = TableManager.Instance;
            pSVar2 = this_01.GetDescription("shop0086");
            pUVar3.defaultText = pSVar2;
        }
        GKMEFHBPPKM = this.KGPHHEINDOJ.onSubmit;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            string pSVar2;
            UserInfo this_00;
            string value;
            CommonMessageBox this_01;
            TableManager this_02;
            UIInput pUVar3;
            UserInfoObj GStack_f8;

            pUVar3 = this.KGPHHEINDOJ;
            pSVar2 = pUVar3.value;
            pSVar2 = UIUtilityClass.TrimSearchCostumeText(pSVar2, true);
            this_00 = UserInfo.Instance;
            GStack_f8 = this_00.UserInfoObj;
            value = GStack_f8.mGameNickName.ToLower();
            bVar1 = pSVar2.Equals(value);
            if (bVar1)
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                pSVar2 = this_02.GetDescription("friend_invite_error_05");
                this_01.ShowOk(pSVar2, string.Empty, string.Empty, null);
            }
            else if (searchAction != null)
            {
                searchAction.Invoke(pSVar2);
            }
            this.HCECBNAGDAI = true;
            pUVar3 = this.KGPHHEINDOJ;
            pUVar3.RemoveFocus();
            return;
        });
        return;
    }

    public void SetCashShopView(string MIKJGPJCMEL)
    {
        bool bVar1;
        string a;
        TableManager pTVar2;
        string b;
        List<ShopStr> CLPCNOCINAL;

        this.HMEMPCEPEEK.SetSkinShop(TabType.COSTUME, -(1));
        a = this.KGPHHEINDOJ.value;
        pTVar2 = TableManager.Instance;
        b = pTVar2.GetDescription("shop0086");
        bVar1 = a == b;
        var method_00 = string.Empty;
        if (!(bVar1))
        {
            method_00 = MIKJGPJCMEL;
        }
        pTVar2 = TableManager.Instance;
        CLPCNOCINAL = pTVar2.GetCostumeShopSortDisplayOrder(Shop_Type.Skin, this.FEFDAKDGOJF, method_00);
        this.SetTabNormal(CLPCNOCINAL, TabType.COSTUME);
        return;
    }

    public void SetCategoryDropdown(GameDefine.Shop_Tab_Tmp ICDPGAEOIEO)
    {
        TableManager this_00;
        string pSVar1;
        UILabel this_01;
        GameObject BGPFPBHEKJL;
        int iStack_24;

        BGPFPBHEKJL = this.PKEDMCEJOJH;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.FEFDAKDGOJF = ICDPGAEOIEO;
        this_01 = this.BLAOBBIPPIB;
        this_00 = TableManager.Instance;
        iStack_24 = ((int)ICDPGAEOIEO) + (0x31);
        pSVar1 = UtilityClass.StrFormat("shop00{0}", iStack_24);
        pSVar1 = this_00.GetDescription(pSVar1);
        this_01.text = pSVar1;
        return;
    }

    public void SetTabNormal(List<ShopStr> CLPCNOCINAL, TabType JAGNGAEKOCK)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        GameObject pGVar4;
        UI_Shop_Costume_NormalSlot pUVar6;
        UserInfo this_01;
        bool uVar9;
        UIPanel this_02;
        TableManager this_03;
        List<DisplayProductStr> CLPCNOCINAL_00;
        List<ShopStr> pLVar12;
        int iVar13;
        GameObject[] pGVar14;
        List<ShopStr> this_09;
        UIGrid pUVar15;
        UI_Shop_Banner pUVar16;
        UIScrollView pUVar17;
        float fVar18;

        pGVar4 = this.JONBPMPOIPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        this.HLPNNJFFNAJ = CLPCNOCINAL;
        iVar13 = 0;
        while (true)
        {
            iVar3 = this.HLOBHPHCEGP.Count;
            if ((iVar3) <= (iVar13))
            {
                break;
            }
            var pDVar5 = this.HLOBHPHCEGP[iVar13];
            pGVar4 = pDVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            iVar13 = (iVar13) + (1);
        }
        iVar13 = 0;
        while (true)
        {
            iVar3 = this.HPNFGCIODAN.Count;
            if ((iVar3) <= (iVar13))
            {
                break;
            }
            var pDVar5 = this.HPNFGCIODAN[iVar13];
            pGVar4 = pDVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            iVar13 = (iVar13) + (1);
        }
        this.OJCKCACDEIF.Clear();
        this.EHIIIPEMALC.Clear();
        this.CHGGKOAFEIA.Clear();
        this.DFMBLNCACJH.Clear();
        if ((JAGNGAEKOCK) == (TabType.COSTUME))
        {
            iVar13 = 0;
            while (true)
            {
                iVar3 = this.HLPNNJFFNAJ.Count;
                if ((iVar3) <= (iVar13))
                {
                    break;
                }
                pUVar6 = this.GetThumbSlot(iVar13);
                var GStack_170 = this.HLPNNJFFNAJ[iVar13];
                var GStack_370 = GStack_170;
                pUVar6.SetSlot(GStack_370, this.BuyAction, this.InfoAction);
                iVar13 = (iVar13) + (1);
            }
            pGVar14 = this.MPKDIDMOHHJ;
            pGVar4 = pGVar14[0];
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar14 = this.MPKDIDMOHHJ;
            UtilityClass.SetActiveSafe(pGVar14[1], (0) < (iVar13));
            pUVar17 = this.FECHODPADKK;
            pUVar17.onMomentumMove = () =>
            {
                GameObject pGVar1;
                UIProgressBar pUVar2;
                float fVar3;

                pGVar1 = this.DCKPPFILHCM.gameObject;
                pUVar2 = this.FECHODPADKK.horizontalScrollBar;
                fVar3 = pUVar2.value;
                UtilityClass.SetActiveSafe(pGVar1, (0.01f) <= (fVar3));
                pGVar1 = this.BNDPEEIMPAH.gameObject;
                pUVar2 = this.FECHODPADKK.horizontalScrollBar;
                fVar3 = pUVar2.value;
                UtilityClass.SetActiveSafe(pGVar1, (fVar3) < (0.99f));
                return;
            };
        }
        else
        {
            if ((JAGNGAEKOCK) == (TabType.BG))
            {
                iVar13 = 0;
                while (true)
                {
                    iVar3 = this.HLPNNJFFNAJ.Count;
                    if ((iVar3) <= (iVar13))
                    {
                        break;
                    }
                    pUVar6 = this.GetThumbSlot(iVar13);
                    var GStack_170 = this.HLPNNJFFNAJ[iVar13];
                    var GStack_470 = GStack_170;
                    pUVar6.SetSlot(GStack_470, this.BuyAction, this.InfoAction);
                    iVar13 = (iVar13) + (1);
                }
                pGVar14 = this.MPKDIDMOHHJ;
                pGVar4 = pGVar14[0];
                UtilityClass.SetActiveSafe(pGVar4, false);
                pGVar14 = this.MPKDIDMOHHJ;
                UtilityClass.SetActiveSafe(pGVar14[1], (0) < (iVar13));
                pUVar17 = this.FECHODPADKK;
                pUVar17.onMomentumMove = () =>
                {
                    GameObject pGVar1;
                    UIProgressBar pUVar2;
                    float fVar3;

                    pGVar1 = this.DCKPPFILHCM.gameObject;
                    pUVar2 = this.FECHODPADKK.horizontalScrollBar;
                    fVar3 = pUVar2.value;
                    UtilityClass.SetActiveSafe(pGVar1, (0.01f) <= (fVar3));
                    pGVar1 = this.BNDPEEIMPAH.gameObject;
                    pUVar2 = this.FECHODPADKK.horizontalScrollBar;
                    fVar3 = pUVar2.value;
                    UtilityClass.SetActiveSafe(pGVar1, (fVar3) < (0.99f));
                    return;
                };
            }
            else
            {
                iVar13 = 0;
                while (true)
                {
                    iVar3 = this.HLPNNJFFNAJ.Count;
                    if ((iVar3) <= (iVar13))
                    {
                        break;
                    }
                    var GStack_170 = this.HLPNNJFFNAJ[iVar13];
                    if ((GStack_170.mProductSize) == Shop_Product_Size.Big)
                    {
                        this_01 = UserInfo.Instance;
                        GStack_170 = this.HLPNNJFFNAJ[iVar13];
                        var GStack_490 = this_01.GetShopObj(GStack_170.mId);
                        iVar2 = GStack_490.mPurchaseCount;
                        var GStack_590 = this.HLPNNJFFNAJ[iVar13];
                        if ((GStack_590.mRepeatPurchaseLimit) == (0))
                        {
                            bVar1 = true;
                        }
                        else
                        {
                            GStack_170 = this.HLPNNJFFNAJ[iVar13];
                            bVar1 = (iVar2) < (GStack_170.mRepeatPurchaseCount);
                        }
                        GStack_170 = this.HLPNNJFFNAJ[iVar13];
                        var auStack_270 = GStack_170;
                        uVar9 = Inlined.FUN_024e61bc(auStack_270.mId, 0x2ee2);
                        if ((bVar1) || !uVar9)
                        {
                            pLVar12 = this.HLPNNJFFNAJ;
                            this_09 = this.OJCKCACDEIF;
                            GStack_590 = pLVar12[iVar13];
                            GStack_170 = GStack_590;
                            this_09.Add(GStack_170);
                        }
                    }
                    else
                    {
                        GStack_170 = this.HLPNNJFFNAJ[iVar13];
                        if ((GStack_170.mProductSize) == Shop_Product_Size.SpecialBig)
                        {
                            pLVar12 = this.HLPNNJFFNAJ;
                            this_09 = this.EHIIIPEMALC;
                            var GStack_590 = pLVar12[iVar13];
                            GStack_170 = GStack_590;
                            this_09.Add(GStack_170);
                        }
                    }
                    iVar13 = (iVar13) + (1);
                }
                pGVar14 = this.MPKDIDMOHHJ;
                pGVar4 = pGVar14[0];
                iVar3 = this.EHIIIPEMALC.Count;
                UtilityClass.SetActiveSafe(pGVar4, (0) < (iVar3));
                pGVar14 = this.MPKDIDMOHHJ;
                UtilityClass.SetActiveSafe(pGVar14[1], false);
                iVar13 = 0;
            }
        }
        pUVar17 = this.FECHODPADKK;
        pGVar4 = pUVar17.gameObject;
        iVar3 = this.HPNFGCIODAN.Count;
        UtilityClass.SetActiveSafe(pGVar4, (0) < (iVar3));
        if ((0) < (iVar13))
        {
            pUVar17 = this.FECHODPADKK;
            this_02 = pUVar17.panel;
            fVar18 = this_02.width;
            pUVar15 = this.OJLGAHNIKOG;
            iVar3 = Mathf.FloorToInt((fVar18) / (pUVar15.cellWidth));
            if (((iVar13) == ((iVar3) * (2))) || ((((iVar13) + ((iVar3) * (-(2)))) < (0)) != (Inlined.SBORROW4(iVar13, (iVar3) * (2)))))
            {
                pUVar15.arrangement = UIGrid.Arrangement.Horizontal;
                pUVar15 = this.OJLGAHNIKOG;
            }
            else
            {
                pUVar15.arrangement = UIGrid.Arrangement.Vertical;
                pUVar15 = this.OJLGAHNIKOG;
                iVar3 = 2;
            }
            pUVar15.maxPerLine = iVar3;
        }
        this.StartCoroutine("repositionTable");
        iVar3 = this.EHIIIPEMALC.Count;
        if ((iVar3) < (1))
        {
            pUVar16 = this.KOGOAMGJBFL;
            pLVar12 = this.EHIIIPEMALC;
            pUVar16.Init(pLVar12, this.SetBanner, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
        }
        else
        {
            this_03 = TableManager.Instance;
            CLPCNOCINAL_00 = this_03.GetSortedDisplayProductList_1(EDISPLAY_PRODUCT_DISPLAY_TYPE.ShopSkin, this.EHIIIPEMALC);
            this.DFMBLNCACJH = CLPCNOCINAL_00;
            pUVar16 = this.KOGOAMGJBFL;
            pUVar16.Init_1(CLPCNOCINAL_00, this.SetBanner_DisplayList, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
        }
        pUVar16 = this.KOGOAMGJBFL;
        pUVar16.SetPageMoveAction((int IOBNKBIHHAE) =>
        {
            bool bVar1;
            int iVar2;
            List<GameObject> this_00;
            GameObject pDVar3;
            Transform pTVar4;
            GameObject BGPFPBHEKJL;
            GameInfo this_01;
            int index;
            DisplayProductStr GStack_a0;
            DisplayProductStr GStack_80;

            this_00 = this.KOGOAMGJBFL.GetScrollList(IOBNKBIHHAE);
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
                            if (((this.DFMBLNCACJH) != (null)) && IOBNKBIHHAE < DFMBLNCACJH.Count)
                            {
                                this_01 = GameInfo.Instance;
                                GStack_80 = this.DFMBLNCACJH[index];
                                GStack_a0 = GStack_80;
                                this_01.SaveLobbygoodsNewInfo(GStack_a0);
                            }
                        }
                        index = (index) + (1);
                        iVar2 = this_00.Count;
                    } while ((index) < (iVar2));
                }
            }
            return;
        });
        pUVar16 = this.KOGOAMGJBFL;
        pUVar16.DBNLIMDEJFC = () =>
        {
            int iVar1;
            GameInfo this_00;
            int index;
            DisplayProductStr GStack_90;
            DisplayProductStr GStack_70;

            if ((this.DFMBLNCACJH) != (null))
            {
                iVar1 = this.DFMBLNCACJH.Count;
                if ((this.KOGOAMGJBFL.OEFOJNFACPL) < (iVar1))
                {
                    index = 0;
                    while (true)
                    {
                        if ((this.KOGOAMGJBFL.OEFOJNFACPL) <= (index))
                        {
                            break;
                        }
                        this_00 = GameInfo.Instance;
                        GStack_70 = this.DFMBLNCACJH[index];
                        GStack_90 = GStack_70;
                        this_00.SaveLobbygoodsNewInfo(GStack_90);
                        index = (index) + (1);
                    }
                }
            }
            return;
        };
        this.KGPHHEINDOJ.value = string.Empty;
        return;
    }

    public UI_Shop_Costume_NormalSlot GetThumbSlot(int IDMNGAEOCBB)
    {
        Vector3 value;
        int iVar1;
        UI_Shop_Costume_NormalSlot pUVar2;
        string value_00;
        Transform pTVar3;
        Vector3 VStack_40;
        int iStack_34;

        iVar1 = this.HPNFGCIODAN.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            pUVar2 = this.HPNFGCIODAN[IDMNGAEOCBB];
        }
        else
        {
            pUVar2 = this.IILPEDLDAKG;
            pUVar2 = Instantiate(pUVar2);
            var this_00 = pUVar2.gameObject;
            iStack_34 = IDMNGAEOCBB;
            value_00 = UtilityClass.StrFormat("slot_{0}", iStack_34);
            this_00.name = value_00;
            pTVar3 = this.OJLGAHNIKOG.transform;
            pUVar2.Init(pTVar3);
            pTVar3 = pUVar2.transform;
            VStack_40 = new(0.0f, 0.0f, -(300.0f));
            value.z = VStack_40.z;
            value.x = VStack_40.x;
            value.y = VStack_40.y;
            pTVar3.localPosition = value;
            this.HPNFGCIODAN.Add(pUVar2);
        }
        return pUVar2;
    }

    public void InfoAction(ShopStr IBGOEPGMGBN)
    {
        UIManager this_00;
        UI_Costume_Bg_Popup this_01;
        CommonMessageBox this_02;
        TableManager pTVar3;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        if (((IBGOEPGMGBN.mPriceId) == (0)) && !this.CanIPurchaseInappItems)
        {
            this_02 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("shop0052");
            AACDGMKJPIM = String.Empty;
            pTVar3 = TableManager.Instance;
            AHFAENKFOJE = pTVar3.GetDescription("common0003");
            if ((this_02) != (null))
            {
                this_02.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                return;
            }
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Bg_Popup) as UI_Costume_Bg_Popup;
        var auStack_140 = IBGOEPGMGBN;
        var GStack_240 = auStack_140;
        this_01.Setting(GStack_240, null);
        return;
    }

    public void BuyAction(ShopStr IBGOEPGMGBN)
    {
        UIManager pUVar4;
        UI_Shop_Costume this_00;
        UserInfo this_01;
        UI_Costume_Bg_Popup this_02;
        Action pAVar5;
        UI_Costume_Char_Popup this_03;
        CommonMessageBox this_04;
        TableManager pTVar6;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        UI_Shop_Costume this_05;
        string AACDGMKJPIM;
        ShopStr GStack_360;
        ShopStr GStack_260;

        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetCurrentMainUI() as UI_Shop_Costume;
        if (((IBGOEPGMGBN.mPriceId) != (0)) || this.CanIPurchaseInappItems)
        {
            this_01 = UserInfo.Instance;
            var aGStack_160 = this_01.GetShopObj(IBGOEPGMGBN.mId);
            if (((IBGOEPGMGBN.mRepeatPurchaseLimit) == (0)) || ((aGStack_160.mPurchaseCount) < (IBGOEPGMGBN.mRepeatPurchaseCount)))
            {
                if ((IBGOEPGMGBN.mShopTabTmp) == (0x15))
                {
                    pUVar4 = UIManager.Instance;
                    this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Bg_Popup) as UI_Costume_Bg_Popup;
                    var aGStack_160_00 = IBGOEPGMGBN;
                    GStack_260 = aGStack_160_00;
                    this_02.Setting(GStack_260, this.BGEndAction);
                }
                else
                {
                    pUVar4 = UIManager.Instance;
                    this_03 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup) as UI_Costume_Char_Popup;
                    var aGStack_160_00 = IBGOEPGMGBN;
                    GStack_360 = aGStack_160_00;
                    this_03.InitPawn(GStack_360, this.CostumeEndAction);
                }
            }
            else
            {
                if ((0) < (aGStack_160.mRefreshTime))
                {
                    var TStack_58 = ServerTimeInfo.GetRemainTime(aGStack_160.mRefreshTime);
                    var unaff_d8 = Inlined.FUN_00fafc54(TStack_58);
                    var BCLIJBDDECA = TableManager.Instance.GetDescription("shop0061");
                    var stack200 = Mathf.CeilToInt((float)unaff_d8);
                    var method = UtilityClass.StrFormat(BCLIJBDDECA, stack200);
                    CommonMessageBox.Instance.ShowOk(method, string.Empty, string.Empty, null);
                }
                this.SetShopModelSoldOut();
            }
        }
        else
        {
            this_04 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            NIALLLEJJJA = pTVar6.GetDescription("shop0052");
            AACDGMKJPIM = String.Empty;
            pTVar6 = TableManager.Instance;
            AHFAENKFOJE = pTVar6.GetDescription("common0003");
            this_04.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
        }
        return;
    }

    public void SetBanner(UI_Shop_Banner BIFDAKIOPEM, GameObject KPABBBGBLAP, ShopStr FFMDEOBDBOE)
    {
        UtilityClass.SetActiveSafe(KPABBBGBLAP, false);
        return;
    }

    public void SetBanner_DisplayList(UI_Shop_Banner BIFDAKIOPEM, GameObject KPABBBGBLAP, DisplayProductStr GPAENHMKAJL, int IDMNGAEOCBB)
    {
        int iVar1;
        int iVar2;
        int JCCKOJJLIHL;
        bool bVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar8;
        int uVar9;
        Transform this_01;
        UserInfo this_02;
        TableManager pTVar10;
        UISprite this_03;
        Transform pTVar11;
        GameObject pGVar12;
        UILabel this_04;
        GameInfo pGVar15;
        GameObject BGPFPBHEKJL;
        UIAtlas LNENGBAHBKI;
        string pSVar16;
        DateTime d2;
        string pSVar19;
        List<InnerPackageDataStr> this_07;
        ShopStr FFMDEOBDBOE;
        TimeSpan t1;
        int iVar21;
        double dVar22;
        PackageStr GVar23;

        this_01 = KPABBBGBLAP.transform;
        this_02 = UserInfo.Instance;
        var GStack_2a0 = GPAENHMKAJL;
        var uStack_260 = GStack_2a0;
        var GStack_280 = this_02.GetShopObj_1(GStack_2a0);
        pTVar10 = TableManager.Instance;
        iVar5 = GPAENHMKAJL.mShopIdList[0];
        var auStack_3a0 = pTVar10.GetShopTable(iVar5);
        JCCKOJJLIHL = auStack_3a0.mPackageId;
        iVar2 = auStack_3a0.mDisplayCondition;
        iVar1 = auStack_3a0.mId;
        iVar5 = (int)auStack_3a0.mShopType;
        iVar21 = (auStack_3a0.mRepeatPurchaseCount) - (GStack_280.mPurchaseCount);
        this_03 = this_01.GetComponent<UISprite>();
        pTVar11 = this_01.Find("Purchasing_Limit");
        pGVar12 = pTVar11.gameObject;
        this_04 = pGVar12.GetComponentInChildren<UILabel>();
        pTVar11 = this_01.Find("Time_Limit");
        var pOVar13 = pTVar11.gameObject;
        var goTimeLimit = pOVar13;
        var pMVar14 = pOVar13.GetComponentInChildren<UILabel>();
        var lbTimeLimit = pMVar14;
        pTVar11 = this_01.Find("Group_New/Img_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar11);
        pGVar15 = GameInfo.Instance;
        var GStack_3c0 = GPAENHMKAJL;
        bVar3 = pGVar15.CheckLobbyShopNewBanner(GStack_3c0);
        BIFDAKIOPEM.SetNaviNewTag(IDMNGAEOCBB, bVar3);
        pTVar11 = this_01.Find("Group_New");
        bVar4 = pTVar11 != null;
        if (bVar4)
        {
            pTVar11 = this_01.Find("Group_New");
            BGPFPBHEKJL = pTVar11.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar3);
        }
        pGVar15 = GameInfo.Instance;
        var GStack_3e0 = GPAENHMKAJL;
        pGVar15.SaveLobbygoodsNewInfo(GStack_3e0);
        pTVar10 = TableManager.Instance;
        var auStack_3a0_00 = pTVar10.GetPackageRscTable(auStack_3a0.mPackageRsc);
        var auStack_228 = auStack_3a0_00;
        pTVar10 = TableManager.Instance;
        iVar6 = Inlined.FUN_01b27354(auStack_228);
        var GStack_280_00 = pTVar10.GetCommonRscInfo(iVar6);
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_280_00.mRsc1);
        this_03.atlas = LNENGBAHBKI;
        this_03.spriteName = GStack_280_00.mRsc1_Sprite;
        pSVar16 = this_03.spriteName;
        pSVar16 = string.Concat("commonRscTb.mRsc1=", GStack_280_00.mRsc1, " / spBanner.spriteName=", pSVar16);
        LogClass.DebugLog(pSVar16, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        if (((auStack_3a0.mRepeatPurchaseLimit) == (0)) || (((iVar21) != (0)) && ((GStack_280.mPurchaseCount) <= (auStack_3a0.mRepeatPurchaseCount))))
        {
            pTVar10 = TableManager.Instance;
            pSVar16 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", auStack_3a0.mRepeatPurchaseLimit);
            pSVar16 = pTVar10.GetDescription(pSVar16);
            bVar3 = string.IsNullOrEmpty(pSVar16);
            UtilityClass.SetActiveSafe(pGVar12, !bVar3);
            bVar3 = string.IsNullOrEmpty(pSVar16);
            if (bVar3)
            {
                pSVar16 = string.Empty;
            }
            else
            {
                if ((iVar21) < (0))
                {
                    iVar21 = auStack_3a0.mRepeatPurchaseCount;
                }
                pSVar16 = UtilityClass.StrFormat_1(pSVar16, auStack_3a0.mRepeatPurchaseCount, iVar21);
            }
        }
        else
        {
            if ((GStack_280.mRefreshTime) == (0))
            {
                pTVar10 = TableManager.Instance;
                pSVar16 = pTVar10.GetDescription("shop0026");
            }
            else
            {
                var TStack_230 = ServerTimeInfo.GetRemainTime(GStack_280.mRefreshTime);
                dVar22 = Inlined.FUN_00fafc54(TStack_230);
                pTVar10 = TableManager.Instance;
                pSVar16 = pTVar10.GetDescription("common0025");
                iVar6 = Mathf.CeilToInt((float)dVar22);
                pSVar16 = UtilityClass.StrFormat(pSVar16, iVar6);
            }
        }
        this_04.text = pSVar16;
        var obj = new int[3];
        if ((iVar2) < (1))
        {
            bVar3 = auStack_3a0.mDisplayEndTime.Equals(String.Empty);
            if (bVar3)
            {
                pOVar13 = goTimeLimit;
                UtilityClass.SetActiveSafe(pOVar13, false);
                goto joined_r0x01e3f220;
            }
            pSVar19 = auStack_3a0.mDisplayEndTime.Substring(0, 4);
            iVar6 = int.Parse(pSVar19);
            pSVar19 = auStack_3a0.mDisplayEndTime.Substring(4, 2);
            iVar8 = int.Parse(pSVar19);
            pSVar19 = auStack_3a0.mDisplayEndTime.Substring(6, 2);
            uVar9 = int.Parse(pSVar19);
            DateTime auStack_3a0_01 = new();
            Inlined.FUN_013a39e8(ref auStack_3a0_01, iVar6, iVar8, 0);
            d2 = ServerTimeInfo.GetServerCurrentTime(true);
            var TStack_240 = auStack_3a0_01 - d2;
            var uVar7_00 = Inlined.FUN_00fafb4c(TStack_240);
            obj[0] = uVar7_00;
            uVar7_00 = Inlined.FUN_00fafb78(TStack_240);
            obj[1] = uVar7_00;
            uVar7_00 = Inlined.FUN_00fafbc0(TStack_240);
            obj[2] = uVar7_00;
            t1 = TStack_240;
            bVar3 = t1 < TimeSpan.Zero;
            if (bVar3)
            {
                var BGPFPBHEKJL_00 = goTimeLimit;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                goto joined_r0x01e3f220;
            }
        }
        else if (GStack_280.mId == iVar1)
        {
            var TStack_238 = ServerTimeInfo.GetRemainTime(GStack_280.mDisplayEndtime);
            var uVar7_00 = Inlined.FUN_00fafb4c(TStack_238);
            obj[0] = uVar7_00;
            uVar7_00 = Inlined.FUN_00fafb78(TStack_238);
            obj[1] = uVar7_00;
            uVar7_00 = Inlined.FUN_00fafbc0(TStack_238);
            obj[2] = uVar7_00;
            t1 = TStack_238;
            bVar3 = t1 < TimeSpan.Zero;
            if (bVar3)
            {
                var BGPFPBHEKJL_00 = goTimeLimit;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                goto joined_r0x01e3f220;
            }
        }

        // UI_Shop_Costume_c_DisplayClass72_0__SetBanner_DisplayList_b__0
        bool bVar1;
        TableManager pTVar3;
        string pSVar4;
        string pSVar8;
        UILabel this_00;
        GameObject BGPFPBHEKJL_01;
        int uVar9_01;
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
        uVar9_01 = 0;
        while (true)
        {
            if (plVar2.Length <= (uVar9_01))
            {
                break;
            }
            if ((0) < (obj[uVar9_01]))
            {
                iStack_64 = obj[uVar9_01];
                pSVar8 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar8, iStack_64, plVar2[(uVar9_01)]);
            }
            uVar9_01 = (uVar9_01) + (1);
        }
        var uVar7 = Inlined.FUN_024e61bc(obj[0], 0);
        if (uVar7)
        {
            uVar7 = Inlined.FUN_024e61bc(obj[1], 0);
            if (uVar7)
            {
                uVar7 = Inlined.FUN_024e61bc(obj[2], 0);
                if (uVar7)
                {
                    pTVar3 = TableManager.Instance;
                    pSVar8 = pTVar3.GetDescription("game_option_097");
                    pSVar8 = UtilityClass.StrFormat(" {0}", pSVar8);
                }
            }
        }
        BGPFPBHEKJL_01 = goTimeLimit;
        bVar1 = string.IsNullOrEmpty(pSVar8);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL_01, !bVar1);
        this_00 = lbTimeLimit;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0016");
        pSVar8 = UtilityClass.StrFormat_1("{0}{1}", pSVar4, pSVar8);
        this_00.text = pSVar8;

    joined_r0x01e3f220:
        pTVar11 = this_01.Find("item_default");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        iVar21 = 0;
        do
        {
            iVar6 = this_01.childCount;
            if ((iVar6) <= (iVar21))
            {
                switch (GPAENHMKAJL.mBannerType)
                {
                    case 0:
                        var GStack_400 = GPAENHMKAJL;
                        var auStack_500 = auStack_3a0;
                        this.SetDefaultBanner(this_01, GStack_400, auStack_500);
                        break;
                    case 1:
                        var GStack_520 = GPAENHMKAJL;
                        this.SetFourGroupBanner(this_01, GStack_520, new());
                        break;
                    case 2:
                        var GStack_540 = GPAENHMKAJL;
                        var auStack_640 = auStack_3a0;
                        this.SetLegenEquipBanner(this_01, GStack_540, auStack_640);
                        break;
                    case 3:
                        var GStack_660 = GPAENHMKAJL;
                        var auStack_760 = auStack_3a0;
                        this.SetLegendRelicBanner(this_01, GStack_660, auStack_760);
                        break;
                    case 4:
                        var GStack_780 = GPAENHMKAJL;
                        var auStack_880 = auStack_3a0;
                        this.SetDirectionBanner(this_01, GStack_780, auStack_880);
                        break;
                    case 5:
                        pTVar10 = TableManager.Instance;
                        GVar23 = pTVar10.GetPackageTable(JCCKOJJLIHL);
                        this_07 = GVar23.mRewards;
                        if ((((this_07) == (null)) || this_07.Count < 1 || this_07[0].mFormType == 0))
                        {
                            var GStack_9c0 = GPAENHMKAJL;
                            var auStack_ac0 = auStack_3a0;
                            this.SetCostumeBanner(this_01, GStack_9c0, auStack_ac0);
                        }
                        else
                        {
                            var GStack_8a0 = GPAENHMKAJL;
                            var auStack_9a0 = auStack_3a0;
                            this.SetProductByTable(this_01, GStack_8a0, auStack_9a0, this_07);
                        }
                        break;
                }
                return;
            }
            pSVar19 = string.Format("Group_Form{0}", iVar21);
            pTVar11 = this_01.Find(pSVar19);
            bVar3 = pTVar11 != null;
            if (bVar3)
            {
                pTVar11 = this_01.Find(pSVar19);
                pGVar12 = pTVar11.gameObject;
                UtilityClass.SetActiveSafe(pGVar12, false);
            }
            iVar21 = (iVar21) + (1);
        } while (true);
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

    public void CostumeEndAction()
    {
        bool bVar1;
        TableManager this_00;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("135_7_6");
        if (bVar1)
        {
            this.SetCashShopView(string.Empty);
            return;
        }
        return;
    }

    public void SetShopModelSoldOut()
    {
        this.HMEMPCEPEEK.SetShopSoldOut();
        return;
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
        var pOVar15 = PHFCJHJPNFN;
        var uStack_80 = PHFCJHJPNFN;
        var productStr = uStack_80;
        pTVar1 = OHJPMCMDAFE.Find("item_default");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar12.Find("item_fourGroup");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar12.Find("item_legendEquipSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar12.Find("item_legendRelicSet");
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

    public void BGEndAction()
    {
        TableManager pTVar1;
        List<ShopStr> pLVar2;

        this.HMEMPCEPEEK.SetSkinShop(TabType.BG, -(1));
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetShopDisplayTable(Shop_Type.Skin, Shop_Tab_Tmp.Skin_BG);
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.SortShopStrListByDisplayOrder(pLVar2);
        this.SetTabNormal(pLVar2, TabType.BG);
        return;
    }

    public void SetCostumeBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        string ppSVar2;
        int iVar3;
        TableManager pTVar4;
        Dictionary<int, EquipmentCostumeTableStr> this_01;
        List<RewardTableStr> this_02;
        Transform pTVar6;
        GameObject BGPFPBHEKJL;
        string pSVar7;
        Transform pTVar8;
        UIButton pUVar11;
        UILabel pUVar12;
        string pSVar14;
        CheckInapp this_04;
        List<InnerPackageDataStr> this_05;
        List<EventDelegate> pLVar16;
        int index;
        int uVar17;
        PackageStr GVar18;

        var auStack_230 = PHFCJHJPNFN;
        var productStr = auStack_230;
        var aGStack_1b0 = FFMDEOBDBOE;
        var shopStr = aGStack_1b0;
        var ppIVar1 = shopStr;
        pTVar4 = TableManager.Instance;
        GVar18 = pTVar4.GetPackageTable(shopStr.mPackageId);
        this_05 = GVar18.mRewards;
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar3 = this_05.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            var aGStack_1b0_00 = this_05[index];
            if ((aGStack_1b0_00.mButtonOrder) != (0))
            {
                pTVar4 = TableManager.Instance;
                aGStack_1b0_00 = this_05[index];
                this_02 = pTVar4.GetRewardTable(aGStack_1b0_00.mRewardTableID);
                if (((this_02) != (null)) && 0 < this_02.Count)
                {
                    pTVar4 = TableManager.Instance;
                    var GStack_1d8 = this_02[0];
                    var auStack_230_00 = pTVar4.GetEquipmentCostumeTable(GStack_1d8.mRewardID);
                    var auStack_b0 = auStack_230_00;
                    var GStack_248 = this_05[index];
                    iVar3 = GStack_248.mButtonOrder;
                    var auStack_298 = auStack_b0;
                    var aGStack_1b0_01 = auStack_298;
                    this_01.Add(iVar3, aGStack_1b0_01);
                }
            }
            index = (index) + (1);
        }
        iVar3 = this_01.Count;
        var plVar5 = new UIButton[iVar3];
        iVar3 = this_01.Count;
        ppSVar2 = "Costume_Preview_Skin";
        if ((iVar3) != (1))
        {
            ppSVar2 = "Costume_Preview_Winter";
        }
        pTVar6 = OHJPMCMDAFE.Find(ppSVar2);
        BGPFPBHEKJL = pTVar6.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pTVar4 = TableManager.Instance;
        pSVar7 = pTVar4.GetDescription("guardianmanage_0611");
        uVar17 = 0;
        while (true)
        {
            if (plVar5.Length <= (uVar17))
            {
                break;
            }
            pSVar14 = UtilityClass.StrFormat("UI_Shop_Costume_Btn_Preview_{0}", (uVar17) + (1));
            pTVar8 = pTVar6.Find(pSVar14);
            pUVar11 = pTVar8.GetComponent<UIButton>();
            plVar5[uVar17] = pUVar11;
            pTVar8 = pUVar11.transform;
            pTVar8 = pTVar8.Find("Label");
            pUVar12 = pTVar8.GetComponent<UILabel>();
            pUVar12.text = pSVar7;
            var aGStack_1b0_02 = this_01[(uVar17) + (1)];
            var costumeTable = aGStack_1b0_02;
            pUVar11 = plVar5[uVar17];
            pLVar16 = pUVar11.onClick;
            EventDelegate.Set(pLVar16, () =>
            {
                UIManager this_00;
                UI_Costume_Char_Popup this_01;
                EquipmentCostumeTableStr GStack_d0;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup) as UI_Costume_Char_Popup;
                var auStack_80 = costumeTable;
                GStack_d0 = auStack_80;
                this_01.InitPawn_1(GStack_d0, this.LimitedPackageEndAction);
                return;
            });
            uVar17 = (uVar17) + (1);
        }
        pTVar6 = pTVar6.Find("UI_Shop_Costume_Btn_Buy");
        pUVar11 = pTVar6.GetComponent<UIButton>();
        pTVar6 = pUVar11.transform;
        pTVar6 = pTVar6.Find("Label");
        pUVar12 = pTVar6.GetComponent<UILabel>();
        pSVar7 = Inlined.FUN_01b280a4(ppIVar1);
        pSVar14 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
        pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, pSVar14);
        pUVar12.text = pSVar7;
        pTVar6 = pUVar11.transform;
        pTVar6 = pTVar6.Find("Label/Buy");
        pUVar12 = pTVar6.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar7 = pTVar4.GetDescription("shop0046");
        pUVar12.text = pSVar7;
        this_04 = new();
        var checkInapp = this_04;
        pLVar16 = pUVar11.onClick;
        EventDelegate.Set(pLVar16, () =>
        {
            ICheckValidInAppPurchase pIVar6;
            UI_Shop_Costume this_00;
            ShopStr GStack_270;
            DisplayProductStr GStack_170;

            pIVar6 = checkInapp;
            var uVar3 = pIVar6.CheckValidInAppPurchase();
            if (uVar3)
            {
                var uStack_50 = productStr;
                var auStack_150 = shopStr;
                GStack_170 = uStack_50;
                GStack_270 = auStack_150;
                this.BuyActionSpecial(GStack_170, GStack_270);
            }
            return;
        });
        return;
    }

    public void SetDefaultBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        Transform this_01;
        UILabel this_02;
        UILabel this_03;
        string pSVar4;
        string DHMGBMLFDAK;
        TableManager this_04;
        UIButton pUVar5;
        List<EventDelegate> GKMEFHBPPKM;

        var pMStack_70 = PHFCJHJPNFN;
        var productStr = pMStack_70;
        var apOStack_170 = FFMDEOBDBOE;
        var shopStr = apOStack_170;
        pTVar2 = OHJPMCMDAFE.Find("item_default");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pTVar2 = OHJPMCMDAFE.Find("item_default/Label_2");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            this_01 = pTVar2.Find("Buy");
            this_02 = this_01.GetComponent<UILabel>();
            this_03 = pTVar2.GetComponent<UILabel>();
            pSVar4 = Inlined.FUN_01b280a4(shopStr);
            DHMGBMLFDAK = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
            pSVar4 = HiveV4Info.GetShopDisplayPrice(pSVar4, DHMGBMLFDAK);
            this_03.text = pSVar4;
            this_04 = TableManager.Instance;
            pSVar4 = this_04.GetDescription("shop0046");
            this_02.text = pSVar4;
            pGVar3 = this_02.gameObject;
            pGVar3.SetActive(true);
            pUVar5 = pTVar2.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar5.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                ShopStr GStack_260;
                DisplayProductStr GStack_160;

                var uStack_40 = productStr;
                var auStack_140 = shopStr;
                GStack_160 = uStack_40;
                GStack_260 = auStack_140;
                this.BuyActionSpecial(GStack_160, GStack_260);
                return;
            });
        }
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
        pTVar1 = OHJPMCMDAFE.Find("item_default");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = OHJPMCMDAFE.Find("item_fourGroup");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = OHJPMCMDAFE.Find("item_legendEquipSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = OHJPMCMDAFE.Find("item_legendRelicSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        index = 0;
        while (true)
        {
            pTVar3 = TableManager.Instance;
            this_03 = productStr.mShopIdList;
            EJKBEAJPKCJ = this_03[index];
            var auStack_160_00 = pTVar3.GetShopTable(EJKBEAJPKCJ);
            var childShopStr = auStack_160_00;
            var iStack_164 = childShopStr.mPricePos + (-(3));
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
                this.BuyActionSpecial(GStack_170, GStack_270);
                return;
            });
            index = (index) + (1);
            if ((index) == (4))
            {
                return;
            }
        }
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
        var pOVar15 = PHFCJHJPNFN;
        var uStack_80 = PHFCJHJPNFN;
        var productStr = uStack_80;
        pTVar1 = OHJPMCMDAFE.Find("item_default");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar12.Find("item_fourGroup");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = ppMVar12.Find("item_legendEquipSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pTVar1 = ppMVar12.Find("item_legendRelicSet");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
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
        bool bVar3;
        int iVar4;
        int iVar5;
        int JCCKOJJLIHL;
        string pSVar7;
        Transform pTVar8;
        GameObject pGVar9;
        Transform pTVar10;
        UILabel pUVar11;
        List<InnerPackageDataStr> pLVar12;
        UISprite pUVar16;
        UIAtlas LNENGBAHBKI_00;
        TableManager pTVar17;
        Dictionary<int, EquipmentCostumeTableStr> this_01;
        List<RewardTableStr> pLVar18;
        UIButton pUVar21;
        string pSVar22;
        CheckInapp this_03;
        string ppSVar25;
        List<EventDelegate> pLVar26;
        int uVar27;
        UISprite ppUVar28;
        PackageStr GVar29;

        var auStack_2e0 = PHFCJHJPNFN;
        var productStr = auStack_2e0;
        var auStack_268 = FFMDEOBDBOE;
        var shopStr = auStack_268;
        var ppIVar1 = shopStr;
        var aGStack_348 = FFJKAOMOAOO[0];
        pSVar7 = string.Format("Group_Form{0}", aGStack_348.mFormType);
        pTVar8 = OHJPMCMDAFE.Find(pSVar7);
        pGVar9 = pTVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, true);
        pTVar10 = pTVar8.Find("product_title");
        bVar3 = pTVar10 != null;
        if (bVar3)
        {
            pTVar10 = pTVar8.Find("product_title");
            pUVar11 = pTVar10.GetComponent<UILabel>();
            pUVar11.text = shopStr.mProductTitle;
        }
        pTVar10 = pTVar8.Find("product_description");
        bVar3 = pTVar10 != null;
        if (bVar3)
        {
            pTVar10 = pTVar8.Find("product_description");
            pUVar11 = pTVar10.GetComponent<UILabel>();
            pUVar11.text = shopStr.mProductDescription;
        }
        pLVar12 = FFJKAOMOAOO.FindAll((InnerPackageDataStr LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mButtonOrder) == (0);
        });
        iVar4 = pLVar12.Count;
        var plVar13 = new UISprite[iVar4];
        iVar4 = pLVar12.Count;
        var plVar14 = new UILabel[iVar4];
        iVar4 = pLVar12.Count;
        var plVar15 = new UILabel[iVar4];
        uVar27 = 0;
        while (true)
        {
            iVar4 = pLVar12.Count;
            if ((iVar4) <= (uVar27))
            {
                break;
            }
            pSVar7 = string.Format("Group{0}/Item", (uVar27) + (1));
            pTVar10 = pTVar8.Find(pSVar7);
            pUVar16 = pTVar10.GetComponent<UISprite>();
            ppUVar28 = plVar13[uVar27];
            ppUVar28 = pUVar16;
            pSVar7 = string.Format("Group{0}/Label_Name", (uVar27) + (1));
            pTVar10 = pTVar8.Find(pSVar7);
            pUVar11 = pTVar10.GetComponent<UILabel>();
            plVar14[uVar27] = pUVar11;
            pSVar7 = string.Format("Group{0}/Label_Price", (uVar27) + (1));
            pTVar10 = pTVar8.Find(pSVar7);
            pUVar11 = pTVar10.GetComponent<UILabel>();
            plVar15[uVar27] = pUVar11;
            pTVar17 = TableManager.Instance;
            var auStack_2e0_00 = pLVar12[uVar27];
            pLVar18 = pTVar17.GetRewardTable(auStack_2e0_00.mRewardTableID);
            var auStack_268_00 = pLVar18[0];
            pSVar7 = auStack_268_00.mTitle;
            iVar4 = auStack_268_00.mReward_value;
            iVar5 = auStack_268_00.mRewardID;
            if ((auStack_268_00.mRewardID) == (0))
            {
                var bVar2 = auStack_268_00.mType;
                iVar5 = UIUtilityClass.GetPackageRscId(bVar2, iVar4);
            }
            pTVar17 = TableManager.Instance;
            var auStack_268_01 = pTVar17.GetPackageRscTable(iVar5);
            var auStack_118 = auStack_268_01;
            pTVar17 = TableManager.Instance;
            JCCKOJJLIHL = Inlined.FUN_01b27354(auStack_118);
            var auStack_2e0_01 = pTVar17.GetCommonRscInfo(JCCKOJJLIHL);
            var LNENGBAHBKI = auStack_2e0_01.mRsc1_Sprite;
            pSVar22 = auStack_2e0_01.mRsc1;
            pUVar16 = ppUVar28;
            LNENGBAHBKI_00 = UIUtilityClass.LoadAtlas(pSVar22);
            pUVar16.atlas = LNENGBAHBKI_00;
            ppUVar28.spriteName = LNENGBAHBKI;
            pUVar16 = ppUVar28;
            pUVar16.MakePixelPerfect();
            pUVar11 = plVar14[uVar27];
            pTVar17 = TableManager.Instance;
            pSVar7 = pTVar17.GetDescription(pSVar7);
            pUVar11.text = pSVar7;
            pUVar11 = plVar15[uVar27];
            pSVar7 = UtilityClass.StrFormat("x{0}", iVar4);
            pUVar11.text = pSVar7;
            uVar27 = (uVar27) + (1);
        }
        pTVar17 = TableManager.Instance;
        GVar29 = pTVar17.GetPackageTable(shopStr.mPackageId);
        pLVar12 = GVar29.mRewards;
        this_01 = new();
        iVar5 = 0;
        while (true)
        {
            iVar4 = pLVar12.Count;
            if ((iVar4) <= (iVar5))
            {
                break;
            }
            var auStack_268_00 = pLVar12[iVar5];
            if ((auStack_268_00.mButtonOrder) != (0))
            {
                pTVar17 = TableManager.Instance;
                auStack_268_00 = pLVar12[iVar5];
                pLVar18 = pTVar17.GetRewardTable(auStack_268_00.mRewardTableID);
                if (((pLVar18) != (null)) && 0 < pLVar18.Count)
                {
                    var auStack_268_01 = pLVar18[0];
                    if ((auStack_268_01.mType) == EGAME_GOODS_TYPE.COSTUME)
                    {
                        pTVar17 = TableManager.Instance;
                        var GStack_290 = pLVar18[0];
                        var auStack_2e0_01 = pTVar17.GetEquipmentCostumeTable(GStack_290.mRewardID);
                        var auStack_168 = auStack_2e0_01;
                        var GStack_2f8 = pLVar12[iVar5];
                        iVar4 = GStack_2f8.mButtonOrder;
                        var aGStack_348_00 = auStack_168;
                        var auStack_268_02 = aGStack_348_00;
                        this_01.Add(iVar4, auStack_268_02);
                    }
                }
            }
            iVar5 = (iVar5) + (1);
        }
        iVar4 = this_01.Count;
        if ((iVar4) == (0))
        {
            pSVar7 = string.Format("no costume : {0}", shopStr.mId);
            LogClass.DebugLog(pSVar7, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            return;
        }
        iVar4 = this_01.Count;
        var plVar13_00 = new UIButton[iVar4];
        iVar4 = this_01.Count;
        if ((iVar4) == (1))
        {
            ppSVar25 = "Costume_Preview_Skin";
        }
        else
        {
            var auStack_268_02 = FFJKAOMOAOO[0];
            if ((auStack_268_02.mFormType) == 14)
            {
                goto LAB_01e42b04;
            }
            ppSVar25 = "Costume_Preview_Winter";
        }
        pTVar8 = OHJPMCMDAFE.Find(ppSVar25);
    LAB_01e42b04:
        pGVar9 = pTVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, true);
        pTVar17 = TableManager.Instance;
        pSVar7 = pTVar17.GetDescription("guardianmanage_0611");
        uVar27 = 0;
        while (true)
        {
            if (plVar13_00.Length <= (uVar27))
            {
                pTVar8 = pTVar8.Find("UI_Shop_Costume_Btn_Buy");
                pUVar21 = pTVar8.GetComponent<UIButton>();
                pTVar8 = pUVar21.transform;
                pTVar8 = pTVar8.Find("Label");
                pUVar11 = pTVar8.GetComponent<UILabel>();
                pSVar7 = Inlined.FUN_01b280a4(ppIVar1);
                pSVar22 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
                pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, pSVar22);
                pUVar11.text = pSVar7;
                pTVar8 = pUVar21.transform;
                if ((pTVar8) != (null))
                {
                    pTVar8 = pTVar8.Find("Label/Buy");
                    pUVar11 = pTVar8.GetComponent<UILabel>();
                    pTVar17 = TableManager.Instance;
                    pSVar7 = pTVar17.GetDescription("shop0046");
                    pUVar11.text = pSVar7;
                    this_03 = new();
                    var checkInapp = this_03;
                    if ((pUVar21) != (null))
                    {
                        pLVar26 = pUVar21.onClick;
                        EventDelegate.Set(pLVar26, () =>
                        {
                            int piVar5;
                            ICheckValidInAppPurchase pIVar6;
                            ShopStr GStack_270;
                            DisplayProductStr GStack_170;

                            pIVar6 = checkInapp;
                            var uVar3 = pIVar6.CheckValidInAppPurchase();
                            if (uVar3)
                            {
                                var uStack_50 = productStr;
                                var auStack_150 = shopStr;
                                GStack_170 = uStack_50;
                                GStack_270 = auStack_150;
                                this.BuyActionSpecial(GStack_170, GStack_270);
                            }
                            return;
                        });
                        return;
                    }
                }
            }
            pSVar22 = UtilityClass.StrFormat("UI_Shop_Costume_Btn_Preview_{0}", (uVar27) + (1));
            pTVar10 = pTVar8.Find(pSVar22);
            pUVar21 = pTVar10.GetComponent<UIButton>();
            plVar13_00[uVar27] = pUVar21;
            pTVar10 = pUVar21.transform;
            if ((pTVar10) == (null))
            {
                break;
            }
            pTVar10 = pTVar10.Find("Label");
            pUVar11 = pTVar10.GetComponent<UILabel>();
            pUVar11.text = pSVar7;
            var auStack_268_04 = this_01[(uVar27) + (1)];
            var costumeTable = auStack_268_04;
            pUVar21 = plVar13_00[uVar27];
            pLVar26 = pUVar21.onClick;
            EventDelegate.Set(pLVar26, () =>
            {
                UIManager this_00;
                UI_Costume_Char_Popup this_01;
                EquipmentCostumeTableStr GStack_d0;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup) as UI_Costume_Char_Popup;
                var auStack_80 = costumeTable;
                GStack_d0 = auStack_80;
                this_01.InitPawn_1(GStack_d0, this.LimitedPackageEndAction);
                return;
            });
            uVar27 = (uVar27) + (1);
        }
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
                this.BuyActionSpecial(GStack_1a0, GStack_2a0);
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
        this.BuyActionSpecial(GStack_1a0, GStack_2a0);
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
                this.BuyActionSpecial(GStack_1a0, GStack_2a0);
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
        this.BuyActionSpecial(GStack_1a0, GStack_2a0);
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
                this.BuyActionSpecial(GStack_1a0, GStack_2a0);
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
        this.BuyActionSpecial(GStack_1a0, GStack_2a0);
        return;
    }

    public void BuyActionSpecial(DisplayProductStr PHFCJHJPNFN, ShopStr IBGOEPGMGBN)
    {
        UI_Shop_Purchase_Popup.Type OMFLOJFMKNO;
        int iVar2;
        UIManager pUVar3;
        UI_Shop this_01;
        UserInfo this_02;
        UI_Shop_Purchase_Popup this_03;
        CommonMessageBox this_05;
        TableManager this_06;
        string pSVar4;
        double dVar5;
        ShopStr GStack_2a0;

        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Shop;
        var shopUI = this_01;
        if (((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.NewSale) || ((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.New))
        {
            this_01.RefreshCurrentBottomTabBadge();
        }
        this_02 = UserInfo.Instance;
        var uStack_1a0 = PHFCJHJPNFN;
        var GStack_a0 = uStack_1a0;
        var GStack_78 = this_02.GetShopObj_1(GStack_a0);
        if (((IBGOEPGMGBN.mRepeatPurchaseLimit) == (0)) || ((GStack_78.mPurchaseCount) < (IBGOEPGMGBN.mRepeatPurchaseCount)))
        {
            pUVar3 = UIManager.Instance;
            this_03 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup) as UI_Shop_Purchase_Popup;
            OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type) IBGOEPGMGBN.mDetailPopup;
            var uStack_1a0_00 = IBGOEPGMGBN;
            GStack_2a0 = uStack_1a0_00;
            this_03.Init(OMFLOJFMKNO, GStack_2a0, () =>
            {
                bool bVar1;
                UI_Shop x;

                UIUtilityClass.UnlockScreen();
                this.HLMHFHACKGG = true;
                x = shopUI;
                bVar1 = x != null;
                if (bVar1)
                {
                    shopUI.Refresh();
                    return;
                }
                return;
            });
        }
        else
        {
            if ((0) < (GStack_78.mRefreshTime))
            {
                var TStack_58 = ServerTimeInfo.GetRemainTime(GStack_78.mRefreshTime);
                dVar5 = Inlined.FUN_00fafc54(TStack_58);
                this_05 = CommonMessageBox.Instance;
                this_06 = TableManager.Instance;
                pSVar4 = this_06.GetDescription("shop0061");
                iVar2 = Mathf.CeilToInt((float)dVar5);
                pSVar4 = UtilityClass.StrFormat(pSVar4, iVar2);
                this_05.ShowOk(pSVar4, string.Empty, string.Empty, null);
            }
            shopUI.SetShopModelSoldOut();
        }
        return;
    }

    public void LimitedPackageEndAction()
    {
        TableManager this_00;
        List<ShopStr> CLPCNOCINAL;

        this.HMEMPCEPEEK.SetSkinShop(UI_Shop_Costume.TabType.LIMIT_PACKAGE, -(1));
        this_00 = TableManager.Instance;
        var this_01 = this_00.GetShopDisplayTable(Shop_Type.Skin, Shop_Tab_Tmp.Skin_Package);
        CLPCNOCINAL = this.SortShopStrListByOrder(this_01);
        this.SetTabNormal(CLPCNOCINAL, UI_Shop_Costume.TabType.LIMIT_PACKAGE);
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

    public List<ShopStr> SortShopStrListByOrder(List<ShopStr> GKMEFHBPPKM)
    {
        GKMEFHBPPKM.Sort((ShopStr LGMPNDOONNL, ShopStr OAFDACCHLCL) =>
        {
            bool bVar1;
            bool bVar2;
            int iVar3;
            UserInfo pUVar5;
            ShopObj GStack_80;
            ShopObj GStack_60;

            var uVar4 = Inlined.FUN_024e61bc(LGMPNDOONNL.mDisplayOrder, OAFDACCHLCL.mDisplayOrder);
            if (!uVar4)
            {
                iVar3 = Inlined.FUN_024e6118(LGMPNDOONNL.mDisplayOrder, OAFDACCHLCL.mDisplayOrder);
                return iVar3;
            }
            pUVar5 = UserInfo.Instance;
            GStack_60 = pUVar5.GetShopObj(LGMPNDOONNL.mId);
            pUVar5 = UserInfo.Instance;
            GStack_80 = pUVar5.GetShopObj(OAFDACCHLCL.mId);
            bVar1 = true;
            if (((GStack_60.mId) != (0)) && ((LGMPNDOONNL.mRepeatPurchaseLimit) != (0)))
            {
                bVar1 = (LGMPNDOONNL.mOrderFix) != (false);
            }
            bVar2 = true;
            if (((GStack_80.mId) != (0)) && ((OAFDACCHLCL.mRepeatPurchaseLimit) != (0)))
            {
                bVar2 = (OAFDACCHLCL.mOrderFix) != (false);
            }
            if ((bVar1) || !bVar2)
            {
                if ((bVar2) || !bVar1)
                {
                    iVar3 = Inlined.FUN_024e6118(LGMPNDOONNL.mHotItemOrder, OAFDACCHLCL.mHotItemOrder);
                }
                else
                {
                    iVar3 = -(1);
                }
            }
            else
            {
                iVar3 = 1;
            }
            return iVar3;
        });
        return GKMEFHBPPKM;
    }

    public void SetMagicShopView()
    {
        TableManager pTVar1;
        List<ShopStr> pLVar2;

        this.HMEMPCEPEEK.SetSkinShop(TabType.BG, -(1));
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetShopDisplayTable(Shop_Type.Skin, Shop_Tab_Tmp.Skin_BG);
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.SortShopStrListByDisplayOrder(pLVar2);
        this.SetTabNormal(pLVar2, TabType.BG);
        return;
    }

    public void Init(TabType JAGNGAEKOCK)
    {
        bool bVar1;
        GameInfo this_01;
        UIManager this_02;
        ICheckValidInAppPurchase pIVar7;
        
        var tabType = JAGNGAEKOCK;
        pIVar7 = this.AMKAMJPGMGH;
        var auVar8 = pIVar7.IsPossiblePurchase();
        if (!auVar8)
        {
            this.FailConnectMarket();
            return;
        }
        bVar1 = Application.isEditor;
        if (!(bVar1))
        {
            HiveV4Info.TryInappRestore((bool PGCBADOMOKE) =>
            {
                CommonMessageBox this_00;
                TableManager pTVar1;
                string NIALLLEJJJA;
                string AHFAENKFOJE;
                GameInfo this_01;
                UIManager this_02;
                string AACDGMKJPIM;

                if (PGCBADOMOKE)
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar1 = TableManager.Instance;
                    NIALLLEJJJA = pTVar1.GetDescription("server_msg0036");
                    AACDGMKJPIM = String.Empty;
                    pTVar1 = TableManager.Instance;
                    AHFAENKFOJE = pTVar1.GetDescription("common0003");
                    this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                }
                this_01 = GameInfo.Instance;
                this_01.LoadShopBadgeInfo();
                this_02 = UIManager.Instance;
                this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
                HiveV4Info.LoadIapV4ShopInfoInHive(() =>
                {
                    this.SendShopInfo(() =>
                    {
                        UPSceneManager this_00;

                        this.SetUI(tabType, false);
                        this_00 = UPSceneManager.Instance;
                        this_00.EndFade(null, 0.5f);
                        return;
                    });
                    return;
                }, () =>
                {
                    this.FailConnectMarket();
                    return;
                });
                return;
            }, false);
            return;
        }
        this_01 = GameInfo.Instance;
        this_01.LoadShopBadgeInfo();
        this_02 = UIManager.Instance;
        this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
        this.SendShopInfo(() =>
        {
            UPSceneManager this_00;

            this.SetUI(tabType, false);
            this_00 = UPSceneManager.Instance;
            this_00.EndFade(null, 0.5f);
            return;
        });
        return;
    }

    public void SendShopInfo(Action FAAJKIOMDPE)
    {
        NetworkManager this_01;
        HttpData_ShopInfo BMNGCPCMGPJ;
        
        var endCallback = FAAJKIOMDPE;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_ShopInfo>(BMNGCPCMGPJ, (Dictionary<string, object> IELJKKBGMEI) =>
        {
            UserInfo pUVar1;

            pUVar1 = UserInfo.Instance;
            pUVar1.SetShopObjList(IELJKKBGMEI);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopObj(IELJKKBGMEI);
            if ((endCallback) != (null))
            {
                endCallback.Invoke();
                return;
            }
            return;
        }, false);
        return;
    }

    public void FailConnectMarket()
    {
        this.SendShopInfo(() =>
        {
            UPSceneManager this_00;

            this.SetUI(UI_Shop_Costume.TabType.COSTUME, false);
            this_00 = UPSceneManager.Instance;
            this_00.EndFade(null, 0.5f);
            return;
        });
        return;
    }

    public void SetUI(TabType FCIFNCEHKPB, bool JICCLOFAIFK)
    {
        GameDefine.Shop_Tab_Tmp HOIKKBKLGCF;
        bool bVar1;
        TableManager this_00;
        int uVar9;
        BottomTab[] pUVar10;
        UIToggle pUVar11;
        List<EventDelegate> GKMEFHBPPKM;
        GameObject pGVar12;
        ICheckValidInAppPurchase pIVar13;
        BottomTab[] pUVar14;
        GameObject this_02;
        int GVar15;

        this.MKMLMDLJNEI = JICCLOFAIFK;
        GVar15 = 0;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= (GVar15))
            {
                break;
            }
            pUVar10 = this.NAFGHJGGJHE;
            pUVar11 = pUVar10[GVar15].mTg;
            bVar1 = pUVar11 != null;
            if (bVar1)
            {
                pUVar10 = this.NAFGHJGGJHE;
                pUVar11 = pUVar10[GVar15].mTg;
                GKMEFHBPPKM = pUVar11.onChange;
                UIUtilityClass.SetEventDelegate(this, GKMEFHBPPKM, "ToggleBottomTab", (TabType)GVar15, typeof(TabType));
            }
            if ((GVar15) == 2)
            {
                pUVar10 = this.NAFGHJGGJHE;
                pGVar12 = pUVar10[GVar15].mGoHot;
                UtilityClass.SetActiveSafe(pGVar12, false);
                pUVar10 = this.NAFGHJGGJHE;
                UtilityClass.SetActiveSafe(pUVar10[GVar15].mGoNew, false);
                GVar15 = 3;
            }
            else
            {
                this_00 = TableManager.Instance;
                HOIKKBKLGCF = (GVar15) + (Shop_Tab_Tmp.Item);
                var this_01 = this_00.GetShopDisplayTable(Shop_Type.Normal, HOIKKBKLGCF);
                pUVar10 = this.NAFGHJGGJHE;
                pGVar12 = pUVar10[GVar15].mGoNew;
                bVar1 = this.CheckListNewBadge(this_01);
                UtilityClass.SetActiveSafe(pGVar12, bVar1);
                pUVar10 = this.NAFGHJGGJHE;
                pUVar14 = this.NAFGHJGGJHE;
                pGVar12 = pUVar10[GVar15].mGoHot;
                this_02 = pUVar14[GVar15].mGoNew;
                bVar1 = this_02.activeSelf;
                if (bVar1)
                {
                    bVar1 = false;
                }
                else
                {
                    bVar1 = this.CheckListHotBadge(this_01);
                }
                UtilityClass.SetActiveSafe(pGVar12, bVar1);
                GVar15 = (int)HOIKKBKLGCF;
            }
        }
        uVar9 = 0;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= (uVar9))
            {
                break;
            }
            pUVar10 = this.NAFGHJGGJHE;
            pUVar11 = pUVar10[uVar9].mTg;
            pUVar11.Set(false, false);
            uVar9 = (uVar9) + (1);
        }
        if ((FCIFNCEHKPB) == (TabType.LIMIT_PACKAGE))
        {
            pIVar13 = this.AMKAMJPGMGH;
            var uVar6 = pIVar13.IsPossiblePurchase();
            if (!uVar6)
            {
                pUVar10 = this.NAFGHJGGJHE;
                pUVar11 = pUVar10[1].mTg;
                pUVar11.Set(true, true);
                return;
            }
        }
        pUVar10 = this.NAFGHJGGJHE;
        pUVar11 = pUVar10[(int)FCIFNCEHKPB].mTg;
        pUVar11.Set(true, true);
        return;
    }

    public void ToggleBottomTab(TabType OMFLOJFMKNO)
    {
        bool bVar1;
        BottomTab[] pUVar3;
        UIToggle pUVar4;

        pUVar3 = this.NAFGHJGGJHE;
        pUVar4 = pUVar3[(int)OMFLOJFMKNO].mTg;
        bVar1 = pUVar4.value;
        if (bVar1)
        {
            if ((OMFLOJFMKNO) == (TabType.LIMIT_PACKAGE))
            {
                this.SetSpecialView();
            }
            else if (OMFLOJFMKNO == TabType.BG)
            {
                this.SetMagicShopView();
            }
            else if (OMFLOJFMKNO == TabType.COSTUME)
            {
                if (((this.MKMLMDLJNEI) == (false)) || (((this.FEFDAKDGOJF) != Shop_Tab_Tmp.Item) && ((this.FEFDAKDGOJF) < Shop_Tab_Tmp.Skin_Costume_Cat_New)))
                {
                    this.SetCategoryDropdown(Shop_Tab_Tmp.Skin_Costume_Cat_New);
                }
                this.MKMLMDLJNEI = false;
                this.SetCashShopView(string.Empty);
            }
            this.AALCPIFBBLK.SetActive((OMFLOJFMKNO) == (TabType.COSTUME));
            this.DDLJPOMLAMH.SetActive((OMFLOJFMKNO) == (TabType.COSTUME));
            return;
        }
        pUVar3 = this.NAFGHJGGJHE;
        pUVar4 = pUVar3[2].mTg;
        return;
    }

    public bool CheckListHotBadge(List<ShopStr> GKMEFHBPPKM)
    {
        int iVar1;
        int index;
        ShopStr GStack_140;

        index = 0;
        while (true)
        {
            iVar1 = GKMEFHBPPKM.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            GStack_140 = GKMEFHBPPKM[index];
            if ((GStack_140.mProductBadge) == Shop_Product_Badge.Hot)
            {
                break;
            }
            GStack_140 = GKMEFHBPPKM[index];
            index = (index) + (1);
            if ((GStack_140.mProductBadge) == Shop_Product_Badge.HotSale)
            {
                return true;
            }
        }
        return true;
    }

    public bool CheckListNewBadge(List<ShopStr> GKMEFHBPPKM)
    {
        bool bVar1;
        int iVar2;
        int index;
        ShopStr GStack_240;
        ShopStr GStack_140;

        index = 0;
        do
        {
            iVar2 = GKMEFHBPPKM.Count;
            if ((iVar2) <= (index))
            {
                return false;
            }
            GStack_140 = GKMEFHBPPKM[index];
            GStack_240 = GStack_140;
            bVar1 = UI_Shop_Costume.IsNewShop(GStack_240);
            index = (index) + (1);
        } while (!(bVar1));
        return true;
    }

    public void SetSpecialView()
    {
        TableManager this_00;
        List<ShopStr> CLPCNOCINAL;

        this.HMEMPCEPEEK.SetSkinShop(TabType.LIMIT_PACKAGE, -(1));
        this_00 = TableManager.Instance;
        var this_01 = this_00.GetShopDisplayTable(Shop_Type.Skin, Shop_Tab_Tmp.Skin_Package);
        CLPCNOCINAL = this.SortShopStrListByOrder(this_01);
        this.SetTabNormal(CLPCNOCINAL, TabType.LIMIT_PACKAGE);
        return;
    }

    public static bool IsNewShop(ShopStr JJCOHDJCEAH)
    {
        bool bVar1;
        GameInfo this_00;

        if (((JJCOHDJCEAH.mProductBadge) == Shop_Product_Badge.NewSale) || ((JJCOHDJCEAH.mProductBadge) == Shop_Product_Badge.New))
        {
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsShopNewBadge(JJCOHDJCEAH.mId);
            if (bVar1)
            {
                return true;
            }
        }
        return false;
    }

    public IEnumerator repositionTable()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        object pOVar4;
        UI_Shop_Costume this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                this_00 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.RepositionTable();
                    pOVar4 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pOVar4 = this_00.PAEFJHGOIFG;
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = pOVar4;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void RepositionTable()
    {
        bool bVar1;
        int iVar2;
        GameObject pGVar4;
        UIGrid pUVar5;
        BottomTab[] pUVar6;
        UIToggle pUVar7;

        pUVar5 = this.OJLGAHNIKOG;
        pUVar5.Reposition();
        if ((this.HLMHFHACKGG) != (false))
        {
            this.HLMHFHACKGG = false;
            return;
        }
        this.FECHODPADKK.ResetPosition();
        pUVar6 = this.NAFGHJGGJHE;
        pUVar7 = pUVar6[1].mTg;
        bVar1 = pUVar7.value;
        if (!(bVar1))
        {
            pUVar6 = this.NAFGHJGGJHE;
            pUVar7 = pUVar6[2].mTg;
            bVar1 = pUVar7.value;
            if (!(bVar1))
            {
                return;
            }
        }
        pGVar4 = this.DCKPPFILHCM.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        if ((this.BNDPEEIMPAH) != (null))
        {
            pGVar4 = this.BNDPEEIMPAH.gameObject;
            iVar2 = this.HPNFGCIODAN.Count;
            if ((iVar2) < (1))
            {
                bVar1 = false;
            }
            else
            {
                bVar1 = this.FECHODPADKK.IsShouldMove();
            }
            UtilityClass.SetActiveSafe(pGVar4, bVar1);
            return;
        }
    }
}