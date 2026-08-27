using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Shop : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private BottomTab[] NAFGHJGGJHE;
    private UI_Shop_Talk HMEMPCEPEEK;
    private UILabel LJDHHFPLIOM;
    private UILabel IIHNFDLPDDC;
    private UILabel KIOLPDFJPEI;
    private GameObject MCPOFOHCOBH;
    private GameObject NELPNOHAGDB;
    private List<GameDefine.ShopStr> HLPNNJFFNAJ;
    private List<GameDefine.DisplayProductStr> DLMFALEIMGN;
    private UIProgressBar BCPOCCGHAEP;
    private WaitForSeconds MKEMNPBIHEI;
    private bool MKMLMDLJNEI;
    private Transform KEFNEPFDCBN;
    private GameObject DGIKMJKKHCN;
    private UIButton JKKMGNKIHKC;
    private UILabel ECAJJJJLKJJ;
    private UISprite IFJMNGKBCJB;
    private UILabel HJDJPJFANOL;
    private UIScrollView EHDFAPNMNLF;
    private bool JEEJKBEAMJD;
    private Transform IOKDKMOJMIB;
    private UIGrid BJBOCOHCCKB;
    private GameObject JGDAHAAGLGB;
    private List<MagicalSlot> HGDFMKGFMEA;
    private WaitForSeconds IBPNNKLEJJA;
    private GameObject MLHICMNCGMP;
    private GameObject DKHBAKBNBFH;
    public const int HIDECODE_OFFERWALL_SHOP_ID = 12000;
    private Transform JONBPMPOIPO;
    private GameObject FIONENKDJNK;
    private UIGrid OKGHPFIPMDO;
    private UIScrollView JKGHIHFIJDH;
    private UI_Shop_NormalSlot FIMPMHMFABK;
    private List<UI_Shop_NormalSlot> HLOBHPHCEGP;
    private UIGrid OJLGAHNIKOG;
    private UIScrollView FECHODPADKK;
    private UI_Shop_NormalSlot IILPEDLDAKG;
    private List<UI_Shop_NormalSlot> HPNFGCIODAN;
    private UI_Shop_Banner GKLMGNNOAJC;
    private Transform LPFHKFMNHPA;
    private GameObject KGEJMIMPOAH;
    private Transform OJNKJAFKLHD;
    private Transform ALEBHBHDAJN;
    private UIEventTrigger[] BFGBKEBNOAC;
    private UI_Shop_Banner KOGOAMGJBFL;
    private Transform DIFGCPKNEEH;
    private GameObject HJHEJPAHMLK;
    private Transform ANALBHNDIBO;
    private Transform IKNMEBBDCOM;
    private UIEventTrigger[] MPFIANKMOOG;
    private Transform NMPCEOIEEKL;
    private Transform NJGABGOOFFE;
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

    public enum TabType
    {
        ItemShop = 0,
        ChargeGoods = 1,
        SpecialShop = 2,
        SupportShop = 3,
        MagicShop = 4,
        Max = 5
    }

    private struct BottomTab
    {
        public UIToggle mTg;
        public UIButton mBt;
        public GameObject mGoHot;
        public GameObject mGoNew;
        public GameObject mGoLock;
    }

    public class ShopGoodsIcon : MonoBehaviour
    {
        public GameObject mGoEquip;
        public UISprite[] mSpEqGrades;
        public UIGrid mGridEqGrade;
        public UISprite mSpEqSetIcon;
        public UISprite mSpEqIcon;
        public UISprite mSpEqBack;
        public GameObject mGoEqOption;
        public GameObject mGoChar;
        public UISprite mSpChMove;
        public UILabel mLbChLevel;
        public UISprite mSpChPort;
        public UISprite[] mSpChGrades;
        public UIGrid mGridChGrade;
        public GameObject mGoItem;
        public UISprite mSpItemIcon;

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            Transform pTVar3;
            GameObject pGVar4;
            UISprite[] pUVar5;
            UISprite pUVar6;
            UIGrid pUVar9;
            UILabel pUVar10;

            pTVar2 = this.transform;
            pTVar3 = pTVar2.Find("Equip");
            pGVar4 = pTVar3.gameObject;
            this.mGoEquip = pGVar4;
            pUVar5 = new UISprite[6];
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade0");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[0] = pUVar6;
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade1");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[1] = pUVar6;
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade2");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[2] = pUVar6;
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade3");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[3] = pUVar6;
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade4");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[4] = pUVar6;
            pTVar3 = pTVar2.Find("Equip/GradeGroup/Grade5");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[5] = pUVar6;
            this.mSpEqGrades = pUVar5;
            pTVar3 = pTVar2.Find("Equip/GradeGroup");
            pUVar9 = pTVar3.GetComponent<UIGrid>();
            this.mGridEqGrade = pUVar9;
            pTVar3 = pTVar2.Find("Equip/SetIcon");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.mSpEqSetIcon = pUVar6;
            pTVar3 = pTVar2.Find("Equip/Portrait");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.mSpEqIcon = pUVar6;
            pTVar3 = pTVar2.Find("Equip/Portrait/Back");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.mSpEqBack = pUVar6;
            pTVar3 = pTVar2.Find("Equip/Portrait/Item_Option");
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pTVar3 = pTVar2.Find("Equip/Portrait/Item_Option");
                pGVar4 = pTVar3.gameObject;
                this.mGoEqOption = pGVar4;
            }
            pTVar3 = pTVar2.Find("Char");
            pGVar4 = pTVar3.gameObject;
            this.mGoChar = pGVar4;
            pTVar3 = pTVar2.Find("Char/Moverange");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.mSpChMove = pUVar6;
            pTVar3 = pTVar2.Find("Char/Level");
            pUVar10 = pTVar3.GetComponent<UILabel>();
            this.mLbChLevel = pUVar10;
            pTVar3 = pTVar2.Find("Char/Portrait");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            this.mSpChPort = pUVar6;
            pUVar5 = new UISprite[6];
            pTVar3 = pTVar2.Find("Char/GradeGroup/Grade0");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[0] = pUVar6;
            pTVar3 = pTVar2.Find("Char/GradeGroup/Grade1");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[1] = pUVar6;
            pTVar3 = pTVar2.Find("Char/GradeGroup/Grade2");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[2] = pUVar6;
            pTVar3 = pTVar2.Find("Char/GradeGroup/Grade3");
            pUVar6 = pTVar3.GetComponent<UISprite>();
            pUVar5[3] = pUVar6;
            if ((pTVar2) != (null))
            {
                pTVar3 = pTVar2.Find("Char/GradeGroup/Grade4");
                pUVar6 = pTVar3.GetComponent<UISprite>();
                pUVar5[4] = pUVar6;
                pTVar3 = pTVar2.Find("Char/GradeGroup/Grade5");
                pUVar6 = pTVar3.GetComponent<UISprite>();
                pUVar5[5] = pUVar6;
                this.mSpChGrades = pUVar5;
                if ((pTVar2) != (null))
                {
                    pTVar3 = pTVar2.Find("Char/GradeGroup");
                    pUVar9 = pTVar3.GetComponent<UIGrid>();
                    this.mGridChGrade = pUVar9;
                    pTVar3 = pTVar2.Find("Item");
                    pGVar4 = pTVar3.gameObject;
                    this.mGoItem = pGVar4;
                    if ((pTVar2) != (null))
                    {
                        pTVar2 = pTVar2.Find("Item/Icon");
                        if ((pTVar2) != (null))
                        {
                            pUVar6 = pTVar2.GetComponent<UISprite>();
                            this.mSpItemIcon = pUVar6;
                            return;
                        }
                    }
                }
            }
        }
    }

    private class MagicalSlot : MonoBehaviour
    {
        private OpenSlot NFANDADNNMA;
        private SoldSlot ECBJLCJKJOK;
        private LockSlot LNNPGMEDNJF;

        private struct OpenSlot
        {
            public GameObject mGo;
            public GameObject mSpecialItemFX;
            public UIButton mBt;
            public UILabel mLbTitle;
            public ShopGoodsIcon mShopGoodsIcon;
            public UISprite mSpCost;
            public UILabel mLbCost;
        }

        private struct SoldSlot
        {
            public GameObject mGo;
        }

        private struct LockSlot
        {
            public GameObject mGo;
            public UILabel mLbCost;
            public UISprite mSpIcon;
            public UIButton mBtUnlock;
            public UIButtonScale mButtonScale;
            public UISprite mSpBtBg;
        }
    }

    private class DropListSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;
        private GameDefine.Shop_Tab_Tmp PONNLKIGMLG;
    }

    public override void Awake()
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar2;
        UPResourceManager this_00;
        Transform pTVar3;
        GameObject pGVar4;
        UI_Shop_Talk pUVar5;
        UIManager pUVar6;
        object pOVar7;
        UIToggle pUVar8;
        UIButton pUVar10;
        UIButton x;
        UIButton pUVar11;
        UIProgressBar pUVar12;
        Callback pEVar12;
        UILabel pUVar13;
        TableManager pTVar14;
        string pSVar15;
        UI_ChatBar this_01;
        SubscribeWhisperBadge this_02;
        List<EventDelegate> GKMEFHBPPKM;
        List<EventDelegate> pLVar17;
        BottomTab[] pUVar18;
        int fVar20;
        float uVar21;
        float uVar22;
        float uVar23;
        Vector3 VVar24;
        Vector3 VVar25;
        Vector3 value_01;
        Vector3 other;
        float fStack_b8;
        float fStack_b4;
        Vector3 VStack_b0;
        Vector3 VStack_a0;
        Vector3 VStack_90;

        base.Awake();
        this_00 = UPResourceManager.Instance;
        this_00.PreLoadBattlePawnResource_SaveData();
        pTVar3 = this.transform;
        this.JJMOAMBLDHO = pTVar3;
        pTVar3 = pTVar3.Find("Group_Character");
        pGVar4 = pTVar3.gameObject;
        pUVar5 = pGVar4.AddComponent<UI_Shop_Talk>();
        this.HMEMPCEPEEK = pUVar5;
        pUVar6 = UIManager.Instance;
        bVar2 = pUVar6.IsMoreThanDefaultRatio();
        if (bVar2)
        {
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Character/Character");
            VVar24 = pTVar3.localScale;
            uVar23 = VVar24.z;
            uVar22 = VVar24.y;
            uVar21 = VVar24.x;
            VVar24 *= 1.2f;
            VVar25.x = uVar21;
            VVar25.y = uVar22;
            VVar25.z = uVar23;
            pTVar3.localScale = VVar25;
            VVar25 = pTVar3.localPosition;
            VStack_90.z = 0.0f;
            VStack_90.x = 0.0f;
            VStack_90.y = -240f;
            VVar24.y = VStack_90.y;
            VVar24.x = VStack_90.x;
            VVar24.z = VStack_90.z;
            uVar23 = VVar25.z;
            uVar22 = VVar25.y;
            uVar21 = VVar25.x;
            VVar25 += VVar24;
            value_01.x = uVar21;
            value_01.y = uVar22;
            value_01.z = uVar23;
            pTVar3.localPosition = value_01;
            pTVar3 = this.JJMOAMBLDHO.Find("3DChar/Position");
            VStack_a0.z = 0.0f;
            VStack_a0.x = -0.6f;
            VStack_a0.y = -10f;
            value_00.y = VStack_a0.y;
            value_00.x = VStack_a0.x;
            value_00.z = VStack_a0.z;
            pTVar3.localPosition = value_00;
            VStack_b0.z = 0.0f;
            VStack_b0.x = 0.0f;
            VStack_b0.y = 0.0f;
            other.z = 1.0f;
            other.x = 1.2f;
            other.y = 1.2f;
            VStack_b0 = other;
            value.y = VStack_b0.y;
            value.x = VStack_b0.x;
            value.z = VStack_b0.z;
            pTVar3.localScale = value;
        }
        fVar20 = 0;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= (fVar20))
            {
                break;
            }
            pUVar18 = this.NAFGHJGGJHE;
            pTVar3 = this.JJMOAMBLDHO;
            VStack_90.x = fVar20;
            pOVar7 = VStack_90.x.ToString();
            pSVar15 = UtilityClass.StrFormat("Group_Tab/Tab_{0}", pOVar7);
            pTVar3 = pTVar3.Find(pSVar15);
            pUVar8 = pTVar3.GetComponent<UIToggle>();
            pUVar18[fVar20].mTg = pUVar8;
            pUVar18 = this.NAFGHJGGJHE;
            pTVar3 = this.JJMOAMBLDHO;
            VStack_a0.x = fVar20;
            pOVar7 = fVar20.ToString();
            pSVar15 = UtilityClass.StrFormat("Group_Tab/Tab_{0}", pOVar7);
            pTVar3 = pTVar3.Find(pSVar15);
            pUVar10 = pTVar3.GetComponent<UIButton>();
            pUVar18[fVar20].mBt = pUVar10;
            pUVar18 = this.NAFGHJGGJHE;
            pTVar3 = this.JJMOAMBLDHO;
            VStack_b0.x = fVar20;
            pOVar7 = fVar20.ToString();
            pSVar15 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Tag_Hot", pOVar7);
            pTVar3 = pTVar3.Find(pSVar15);
            pGVar4 = pTVar3.gameObject;
            pUVar18[fVar20].mGoHot = pGVar4;
            pUVar18 = this.NAFGHJGGJHE;
            pTVar3 = this.JJMOAMBLDHO;
            fStack_b4 = fVar20;
            pOVar7 = fVar20.ToString();
            pSVar15 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Tag_New", pOVar7);
            pTVar3 = pTVar3.Find(pSVar15);
            pGVar4 = pTVar3.gameObject;
            pUVar18[fVar20].mGoNew = pGVar4;
            pTVar3 = this.JJMOAMBLDHO;
            fStack_b8 = fVar20;
            pOVar7 = fVar20.ToString();
            pSVar15 = UtilityClass.StrFormat("Group_Tab/Tab_{0}/Lock", pOVar7);
            pTVar3 = pTVar3.Find(pSVar15);
            bVar2 = pTVar3 != null;
            if (bVar2)
            {
                pUVar18 = this.NAFGHJGGJHE;
                pGVar4 = pTVar3.gameObject;
                pUVar18[fVar20].mGoLock = pGVar4;
                pUVar18 = this.NAFGHJGGJHE;
                pGVar4 = pUVar18[fVar20].mGoLock;
                x = pGVar4.GetComponent<UIButton>();
                bVar2 = x != null;
                if (bVar2)
                {
                    GKMEFHBPPKM = x.onClick;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        CommonMessageBox.Instance.ShowOk(TableManager.Instance.GetDescription("shop0052"), string.Empty, TableManager.Instance.GetDescription("common0003"), null);
                    });
                }
                pUVar18 = this.NAFGHJGGJHE;
                pGVar4 = pUVar18[fVar20].mGoLock;
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
            pUVar18 = this.NAFGHJGGJHE;
            pUVar8 = pUVar18[fVar20].mTg;
            pUVar8.Set(false, false);
            fVar20 = (fVar20) + (1);
        }
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        pLVar17 = pUVar11.onClick;
        pEVar12 = ClickBack;
        EventDelegate.Set(pLVar17, pEVar12);
        this.SetWithdrawDescriptionUI();
        pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice/Label");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("shop0032");
        pUVar13.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice/Btn_Notice");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        pLVar17 = pUVar11.onClick;
        pEVar12 = ClickWithdrawSubscription;
        EventDelegate.Set(pLVar17, pEVar12);
        pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice/Btn_Per");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        pLVar17 = pUVar11.onClick;
        pEVar12 = ClickPercentageSubscription;
        EventDelegate.Set(pLVar17, pEVar12);
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Goods/PVE_15/Label");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        this.LJDHHFPLIOM = pUVar13;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Goods/PVP_14/Label");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        this.IIHNFDLPDDC = pUVar13;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Goods/Heart_18/Label");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        this.KIOLPDFJPEI = pUVar13;
        this.SetTopGoodsUI();
        this.AwakeTabNormal();
        this.AwakeTabMagical();
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_4/Badge");
        pGVar4 = pTVar3.gameObject;
        this.MCPOFOHCOBH = pGVar4;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("lobby_0004");
        pUVar13.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice/Btn_Notice/Label_Notice");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("shop0033");
        pUVar13.text = pSVar15;
        pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice/Btn_Per/Label_Notice");
        pUVar13 = pTVar3.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        if ((pTVar14) != (null))
        {
            pSVar15 = pTVar14.GetDescription("common2014");
            pUVar13.text = pSVar15;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_0/Label_Tab");
            pUVar13 = pTVar3.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar15 = pTVar14.GetDescription("shop0116");
            pUVar13.text = pSVar15;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_1/Label_Tab");
            pUVar13 = pTVar3.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar15 = pTVar14.GetDescription("shop0117");
            pUVar13.text = pSVar15;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_2/Label_Tab");
            pUVar13 = pTVar3.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar15 = pTVar14.GetDescription("shop0118");
            pUVar13.text = pSVar15;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_3/Label_Tab");
            pUVar13 = pTVar3.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar15 = pTVar14.GetDescription("shop0119");
            pUVar13.text = pSVar15;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Tab/Tab_4/Label_Tab");
            pUVar13 = pTVar3.GetComponent<UILabel>();
            pTVar14 = TableManager.Instance;
            pSVar15 = pTVar14.GetDescription("shop0031");
            pUVar13.text = pSVar15;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Btn_Chat");
            pGVar4 = pTVar3.gameObject;
            pGVar4.SetActive(true);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Btn_Chat");
            pUVar11 = pTVar3.GetComponent<UIButton>();
            pLVar17 = pUVar11.onClick;
            EventDelegate.Set(pLVar17, () =>
            {
                ChatManager.Instance.OpenMainUI();
            });
            pTVar3 = pUVar11.transform;
            pTVar3 = pTVar3.Find("Background/Badge");
            pGVar4 = pTVar3.gameObject;
            this.NELPNOHAGDB = pGVar4;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pUVar6 = UIManager.Instance;
            this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
            pTVar3 = pUVar11.transform;
            this_01.Init_1(pTVar3, UI_ChatBar.eCHAT_TYPE.TYPE_A);
            SoundHelper.Play("bgm_menu01", 0.0f);
            pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Navi/Navi_Banner/Dot/Icon_New");
            UIUtilityClass.SetTextImageSprite(pTVar3);
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar3 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Navi/Navi_Banner_Big/Dot/Icon_New");
                UIUtilityClass.SetTextImageSprite(pTVar3);
                pTVar3 = this.JJMOAMBLDHO.Find("DummyScrollBar");
                if ((pTVar3) != (null))
                {
                    pUVar12 = pTVar3.GetComponent<UIProgressBar>();
                    this.BCPOCCGHAEP = pUVar12;
                    pGVar4 = this.NELPNOHAGDB;
                    this_02 = new(pGVar4);
                    this.mIWhisper = this_02;
                    return;
                }
            }
        }
    }

    public void OnDestroy()
    {
        this.JEEJKBEAMJD = false;
        return;
    }

    public UI_Shop()
    {
        BottomTab[] pUVar1;
        WaitForSeconds pWVar2;
        List<MagicalSlot> this_00;
        List<UI_Shop_NormalSlot> pLVar3;
        WaitForFixedUpdate this_01;
        List<ShopStr> pLVar4;
        List<DisplayProductStr> pLVar5;
        List<DropListSlot> this_02;
        pUVar1 = new BottomTab[5];
        this.NAFGHJGGJHE = pUVar1;
        pWVar2 = new(0.3f);
        this.MKEMNPBIHEI = pWVar2;
        this_00 = new();
        this.HGDFMKGFMEA = this_00;
        pWVar2 = new(1.0f);
        this.IBPNNKLEJJA = pWVar2;
        pLVar3 = new();
        this.HLOBHPHCEGP = pLVar3;
        pLVar3 = new();
        this.HPNFGCIODAN = pLVar3;
        this_01 = new();
        this.PAEFJHGOIFG = this_01;
        pLVar4 = new();
        this.OJCKCACDEIF = pLVar4;
        pLVar4 = new();
        this.EHIIIPEMALC = pLVar4;
        pLVar5 = new();
        this.CHGGKOAFEIA = pLVar5;
        pLVar5 = new();
        this.DFMBLNCACJH = pLVar5;
        this_02 = new();
        this.CIMOLCPHJAO = this_02;
    }

    private void ClickBack()
    {
        throw new NotImplementedException();
    }

    private void AwakeTabMagical()
    {
        throw new NotImplementedException();
    }

    private void AwakeTabNormal()
    {
        throw new NotImplementedException();
    }

    private void SetTopGoodsUI()
    {
        throw new NotImplementedException();
    }

    private void SetWithdrawDescriptionUI()
    {
        throw new NotImplementedException();
    }

    private void ClickPercentageSubscription()
    {
        throw new NotImplementedException();
    }

    private void ClickWithdrawSubscription()
    {
        throw new NotImplementedException();
    }

    public void Init(TabType JAGNGAEKOCK = TabType.ItemShop, bool PACBHGPDICK = false)
    {
        throw new NotImplementedException();
    }

    internal void SetFocus(float v)
    {
        throw new NotImplementedException();
    }
}
