using hive;
using System;
using System.Collections.Generic;
using System.Linq;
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
            pUVar17.onMomentumMove = UI_Shop_Costume__SetTabNormal_b__65_0;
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
                pUVar17.onMomentumMove = UI_Shop_Costume__SetTabNormal_b__65_1;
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
        pUVar16.SetPageMoveAction(UI_Shop_Costume__SetTabNormal_b__65_2);
        pUVar16 = this.KOGOAMGJBFL;
        pUVar16.DBNLIMDEJFC = UI_Shop_Costume__SetTabNormal_b__65_3;
        this.KGPHHEINDOJ.value = string.Empty;
        return;
    }
}