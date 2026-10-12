using Goto;
using hive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static hive.Promotion;
using static UI_TopInfo;
using static UIManager;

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

    // NOTE: disabled intentionally.
    public bool CanIPurchaseInappItems { get => false; }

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

        public void SetEquip_1(EquipmentMainStr OJHKLJIPLEE, EquipmentObj DKEENLDPPDI, Action LDPEOGDIKCL)
        {
            bool bVar2;
            GameObject BGPFPBHEKJL;
            string LNENGBAHBKI;
            UISprite this_00;
            int[] pIVar3;
            EquipmentMainStr GStack_98;

            GStack_98 = OJHKLJIPLEE;
            this.SetEquip(GStack_98, null);
            BGPFPBHEKJL = this.mSpEqBack.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            pIVar3 = DKEENLDPPDI.mSub_opt_value_list;
            this_00 = this.mSpEqBack;
            LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(pIVar3.Length);
            if ((this_00) != (null))
            {
                this_00.spriteName = LNENGBAHBKI;
                var x = this.mGoEqOption;
                bVar2 = x != null;
                if (bVar2)
                {
                    var bVar1 = DKEENLDPPDI.mMain_opt_type;
                    if ((EEQUIPMENT_STAT_TYPE.COOPATTACK < (bVar1)))
                    {
                        bVar2 = (bVar1) == EEQUIPMENT_STAT_TYPE.HP;
                    }
                    else
                    {
                        bVar2 = true;
                        if (bVar1 != EEQUIPMENT_STAT_TYPE.ATTACK && bVar1 != EEQUIPMENT_STAT_TYPE.DEFENSE && bVar1 != EEQUIPMENT_STAT_TYPE.COOPATTACK)
                        {
                            bVar2 = (bVar1) == EEQUIPMENT_STAT_TYPE.HP;
                        }
                    }
                    if ((this.mGoEqOption) != (null))
                    {
                        this.mGoEqOption.SetActive(bVar2);
                        return;
                    }
                }
                return;
            }
        }

        public void SetGoods(GoodsStr EDGEOEAJJGL, Action LDPEOGDIKCL)
        {
            TableManager this_00;
            UIAtlas LNENGBAHBKI;
            GameObject BGPFPBHEKJL;
            UISprite this_01;
            CommonRscStr GStack_50;

            BGPFPBHEKJL = this.mGoChar;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, false);
            UtilityClass.SetActiveSafe(this.mGoItem, true);
            this_00 = TableManager.Instance;
            GStack_50 = this_00.GetCommonRscInfo(EDGEOEAJJGL.mResourceID);
            this_01 = this.mSpItemIcon;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_50.mRsc1);
            this_01.atlas = LNENGBAHBKI;
            this.mSpItemIcon.spriteName = GStack_50.mRsc1_Sprite;
            return;
        }

        public void SetChar(CharacterTableStr HPFPEOIINDC, Action LDPEOGDIKCL)
        {
            bool bVar2;
            int BNIBFABJFMI;
            ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
            TableManager pTVar3;
            string pSVar4;
            UIGrid pUVar6;
            GameObject pGVar7;
            UISprite[] pUVar8;
            UISprite pUVar9;
            int uVar10;
            CharRscTableStr GStack_d8;

            pGVar7 = this.mGoChar;
            UtilityClass.SetActiveSafe(pGVar7, true);
            UtilityClass.SetActiveSafe(this.mGoEquip, false);
            UtilityClass.SetActiveSafe(this.mGoItem, false);
            pTVar3 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(HPFPEOIINDC);
            GStack_d8 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
            pUVar9 = this.mSpChPort;
            UIUtilityClass.SetSprite(GStack_d8.mPortraitSprite, pUVar9);
            pTVar3 = TableManager.Instance;
            OMFLOJFMKNO = pTVar3.GetAttackRangeType(HPFPEOIINDC.mAttackRangeTableID);
            pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
            pGVar7 = this.mSpChMove.gameObject;
            bVar2 = pSVar4.Equals(String.Empty);
            UtilityClass.SetActiveSafe(pGVar7, !bVar2);
            this.mSpChMove.spriteName = pSVar4;
            this.mLbChLevel.text = string.Empty;
            uVar10 = 0;
            while (true)
            {
                if ((this.mSpChGrades.Length) <= (uVar10))
                {
                    pUVar6 = this.mGridChGrade;
                    pUVar6.Reposition();
                    return;
                }
                pUVar8 = this.mSpChGrades;
                if ((pUVar8.Length) <= (uVar10))
                {
                    break;
                }
                pUVar9 = pUVar8[uVar10];
                bVar2 = HPFPEOIINDC.mIsAwaken;
                pSVar4 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
                pUVar9.spriteName = pSVar4;
                pUVar8 = this.mSpChGrades;
                pGVar7 = pUVar8[uVar10].gameObject;
                var bVar1 = HPFPEOIINDC.mGrade;
                UtilityClass.SetActiveSafe(pGVar7, (uVar10) < (bVar1));
                uVar10 = (uVar10) + (1);
            }
        }

        public void SetItem(ItemTableStr IEKHCBHNJPG, Action LDPEOGDIKCL)
        {
            TableManager pTVar2;
            UIAtlas LNENGBAHBKI;
            GameObject BGPFPBHEKJL;
            UISprite this_00;
            CommonRscStr GStack_50;

            BGPFPBHEKJL = this.mGoChar;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, false);
            UtilityClass.SetActiveSafe(this.mGoItem, true);
            if ((IEKHCBHNJPG.mTableID) == (800))
            {
                pTVar2 = TableManager.Instance;
                GStack_50 = pTVar2.GetCommonRscInfoByKeyWithLanguage(IEKHCBHNJPG.mCommonRscTableIDStr);
            }
            else
            {
                pTVar2 = TableManager.Instance;
                GStack_50 = pTVar2.GetCommonRscInfo(IEKHCBHNJPG.mCommonRscTableId);
            }
            this_00 = this.mSpItemIcon;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_50.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this.mSpItemIcon.spriteName = GStack_50.mRsc1_Sprite;
            return;
        }

        public void SetEquip(EquipmentMainStr OJHKLJIPLEE, Action LDPEOGDIKCL)
        {
            int JBNCBFNHGKH;
            int iVar1;
            GameObject pGVar4;
            UISprite pUVar5;
            UISprite[] pUVar6;
            UIGrid pUVar7;
            int uVar8;

            pGVar4 = this.mGoChar;
            UtilityClass.SetActiveSafe(pGVar4, false);
            UtilityClass.SetActiveSafe(this.mGoEquip, true);
            UtilityClass.SetActiveSafe(this.mGoItem, false);
            pUVar5 = this.mSpEqIcon;
            JBNCBFNHGKH = OJHKLJIPLEE.mResource;
            UIUtilityClass.SetCommonRsc(pUVar5, JBNCBFNHGKH);
            uVar8 = 0;
            while (true)
            {
                if ((this.mSpEqGrades.Length) <= (uVar8))
                {
                    break;
                }
                pUVar6 = this.mSpEqGrades;
                pGVar4 = pUVar6[uVar8].gameObject;
                iVar1 = OJHKLJIPLEE.mGrade;
                UtilityClass.SetActiveSafe(pGVar4, (uVar8) < (iVar1));
                uVar8 = (uVar8) + (1);
            }
            pUVar7 = this.mGridEqGrade;
            pUVar7.Reposition();
            pUVar5 = this.mSpEqSetIcon;
            var bVar2 = OJHKLJIPLEE.mSetType;
            UIUtilityClass.SetSprite_EquipSetOption(pUVar5, bVar2);
            pGVar4 = this.mSpEqBack.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            return;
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

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            GameObject pGVar3;
            GameObject pGVar4;
            UIButton pUVar5;
            UILabel pUVar6;
            GameObject this_00;
            ShopGoodsIcon pUVar7;
            UISprite pUVar8;
            UILabel pUVar9;
            UIButtonScale pUVar10;
            UISprite pUVar11;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("Goods_Open");
            pGVar3 = pTVar2.gameObject;
            pTVar2 = pTVar1.Find("Goods_Open/Group_Fx");
            pGVar4 = pTVar2.gameObject;
            pTVar2 = pTVar1.Find("Goods_Open/Btn_Buy");
            pUVar5 = pTVar2.GetComponent<UIButton>();
            pTVar2 = pTVar1.Find("Goods_Open/Label_Title");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar2 = pTVar1.Find("Goods_Open/Group_Goods");
            this_00 = pTVar2.gameObject;
            pUVar7 = this_00.AddComponent<ShopGoodsIcon>();
            pTVar2 = pTVar1.Find("Goods_Open/Btn_Buy/Icon");
            pUVar8 = pTVar2.GetComponent<UISprite>();
            pTVar2 = pTVar1.Find("Goods_Open/Btn_Buy/Label_Cost");
            pUVar9 = pTVar2.GetComponent<UILabel>();
            this.NFANDADNNMA.mGo = pGVar3;
            this.NFANDADNNMA.mSpecialItemFX = pGVar4;
            this.NFANDADNNMA.mBt = pUVar5;
            this.NFANDADNNMA.mLbTitle = pUVar6;
            this.NFANDADNNMA.mShopGoodsIcon = pUVar7;
            this.NFANDADNNMA.mSpCost = pUVar8;
            this.NFANDADNNMA.mLbCost = pUVar9;
            pTVar2 = pTVar1.Find("Goods_Soldout");
            pGVar3 = pTVar2.gameObject;
            this.ECBJLCJKJOK.mGo = pGVar3;
            pTVar2 = pTVar1.Find("Goods_Locked");
            pGVar3 = pTVar2.gameObject;
            pTVar2 = pTVar1.Find("Goods_Locked/Btn_Buy/Label_Cost");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar2 = pTVar1.Find("Goods_Locked/Btn_Buy/Icon");
            pUVar8 = pTVar2.GetComponent<UISprite>();
            pTVar2 = pTVar1.Find("Goods_Locked/Btn_Buy");
            pUVar5 = pTVar2.GetComponent<UIButton>();
            pTVar2 = pTVar1.Find("Goods_Locked/Btn_Buy");
            pUVar10 = pTVar2.GetComponent<UIButtonScale>();
            pTVar1 = pTVar1.Find("Goods_Locked/Btn_Buy/Background");
            pUVar11 = pTVar1.GetComponent<UISprite>();
            this.LNNPGMEDNJF.mGo = pGVar3;
            this.LNNPGMEDNJF.mLbCost = pUVar6;
            this.LNNPGMEDNJF.mSpIcon = pUVar8;
            this.LNNPGMEDNJF.mBtUnlock = pUVar5;
            this.LNNPGMEDNJF.mButtonScale = pUVar10;
            this.LNNPGMEDNJF.mSpBtBg = pUVar11;
            return;
        }

        public void Set(MagicShopSlotObj IEFBJBIHLOJ, int JIGAELPKPDF)
        {
            UserInfo this_00;
            MagicShopObj GVar1;
            MagicShopSlotObj GStack_90;

            this_00 = UserInfo.Instance;
            GVar1 = this_00.GetMagicshopInfo();
            if (((0) < (IEFBJBIHLOJ.mIndex)) && ((IEFBJBIHLOJ.mIndex) <= (GVar1.mOpenSlotCount)))
            {
                if ((IEFBJBIHLOJ.mType) != (0))
                {
                    GStack_90 = IEFBJBIHLOJ;
                    this.SetOpen(GStack_90);
                    return;
                }
                this.SetSoldout();
                return;
            }
            this.SetLocked(JIGAELPKPDF, ((GVar1.mOpenSlotCount) + (1)) == (JIGAELPKPDF));
            return;
        }

        public void SetLocked(int JIGAELPKPDF, bool HJNOGLOBANG)
        {
            string ppSVar1;
            Transform pTVar2;
            UILabel pUVar3;
            TableManager pTVar4;
            string pSVar5;
            TableManager this_01;
            UIAtlas LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;
            GameObject pGVar6;
            UIButton pUVar7;
            UIButtonScale this_03;
            UISprite pUVar8;
            MagicShopUnlockPriceStr GVar10;
            CommonRscStr GStack_a8;
            GoodsStr GStack_88;

            var isEnabled = HJNOGLOBANG;
            var pOVar9 = isEnabled;
            var slotNum = JIGAELPKPDF;
            pGVar6 = this.LNNPGMEDNJF.mGo;
            pTVar2 = pGVar6.transform;
            pTVar2 = pTVar2.Find("Label_Title");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("shop0038");
            pUVar3.text = pSVar5;
            pGVar6 = this.NFANDADNNMA.mGo;
            UtilityClass.SetActiveSafe(pGVar6, false);
            UtilityClass.SetActiveSafe(this.ECBJLCJKJOK.mGo, false);
            UtilityClass.SetActiveSafe(this.LNNPGMEDNJF.mGo, true);
            pTVar4 = TableManager.Instance;
            GVar10 = pTVar4.GetMagicShopUnlockPrice(slotNum);
            var unlockTb = GVar10;
            pUVar3 = this.LNNPGMEDNJF.mLbCost;
            pSVar5 = Inlined.FUN_024e6208(unlockTb.mPriceValue, "N0");
            pUVar3.text = pSVar5;
            pTVar4 = TableManager.Instance;
            this_01 = TableManager.Instance;
            GStack_88 = this_01.GetGoodsTable(unlockTb.mPriceType);
            GStack_a8 = pTVar4.GetCommonRscInfo(GStack_88.mReward_ResourceId);
            pUVar8 = this.LNNPGMEDNJF.mSpIcon;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_a8.mRsc1);
            pUVar8.atlas = LNENGBAHBKI;
            pUVar8 = this.LNNPGMEDNJF.mSpIcon;
            pUVar8.spriteName = GStack_a8.mRsc1_Sprite;
            pUVar8 = this.LNNPGMEDNJF.mSpBtBg;
            ppSVar1 = "ui_btn_3";
            if ((pOVar9) == false)
            {
                ppSVar1 = "ui_btn_1";
            }
            pUVar8.spriteName = ppSVar1;
            pUVar7 = this.LNNPGMEDNJF.mBtUnlock;
            pUVar7.enabled = (pOVar9) != false;
            this_03 = this.LNNPGMEDNJF.mButtonScale;
            this_03.enabled = (pOVar9) != false;
            pUVar7 = this.LNNPGMEDNJF.mBtUnlock;
            GKMEFHBPPKM = pUVar7.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                if ((isEnabled) == (false))
                {
                    return;
                }
                this.UnlockAction(slotNum, unlockTb);
                return;
            });
            return;
        }

        public void SetOpen(MagicShopSlotObj IEFBJBIHLOJ)
        {
            string pSVar3;
            TableManager pTVar4;
            TableManager this_02;
            UIAtlas LNENGBAHBKI;
            int[] pIVar6;
            UILabel pUVar7;
            ShopGoodsIcon pUVar8;
            GameObject pGVar9;
            UIButton pUVar10;
            List<EventDelegate> GKMEFHBPPKM;
            UISprite pUVar11;

            pGVar9 = this.NFANDADNNMA.mGo;
            UtilityClass.SetActiveSafe(pGVar9, true);
            UtilityClass.SetActiveSafe(this.ECBJLCJKJOK.mGo, false);
            UtilityClass.SetActiveSafe(this.LNNPGMEDNJF.mGo, false);
            UtilityClass.SetActiveSafe(this.NFANDADNNMA.mSpecialItemFX, false);
            var currentSlot = IEFBJBIHLOJ;
            pUVar10 = this.NFANDADNNMA.mBt;
            GKMEFHBPPKM = pUVar10.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                MagicShopSlotObj GStack_e0;

                var auStack_80 = currentSlot;
                GStack_e0 = auStack_80;
                this.ClickOpenSlot(GStack_e0);
                return;
            });
            pUVar7 = this.NFANDADNNMA.mLbCost;
            pSVar3 = Inlined.FUN_024e6208(IEFBJBIHLOJ.mCostPrice, "N0");
            pUVar7.text = pSVar3;
            pTVar4 = TableManager.Instance;
            this_02 = TableManager.Instance;
            var auStack_118 = this_02.GetGoodsTable((EGAME_GOODS_TYPE)IEFBJBIHLOJ.mCostType);
            var GStack_190 = pTVar4.GetCommonRscInfo(auStack_118.mReward_ResourceId);
            pUVar11 = this.NFANDADNNMA.mSpCost;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_190.mRsc1);
            pUVar11.atlas = LNENGBAHBKI;
            pUVar11 = this.NFANDADNNMA.mSpCost;
            pUVar11.spriteName = GStack_190.mRsc1_Sprite;
            var cVar1 = (EGAME_GOODS_TYPE)IEFBJBIHLOJ.mType;
            if ((cVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pTVar4 = TableManager.Instance;
                var auStack_118_00 = pTVar4.GetEquipmentMainTable(IEFBJBIHLOJ.mRewardId);
                var uStack_2d0 = auStack_118_00;
                pUVar8 = this.NFANDADNNMA.mShopGoodsIcon;
                var GStack_190_00 = IEFBJBIHLOJ.mEquipObj;
                var pSStack_360 = GStack_190_00;
                var auStack_3d0 = uStack_2d0;
                var GStack_418 = pSStack_360;
                pUVar8.SetEquip_1(auStack_3d0, GStack_418, null);
                pUVar7 = this.NFANDADNNMA.mLbTitle;
                pSVar3 = UtilityClass.StrFormat("{0}", auStack_118_00.mNameDesStr);
                pUVar7.text = pSVar3;
                if ((IEFBJBIHLOJ.mEquipObj.mGrade) < (6))
                {
                    return;
                }
                pIVar6 = IEFBJBIHLOJ.mEquipObj.mSub_opt_value_list;
                if ((pIVar6.Length) < (4))
                {
                    return;
                }
            }
            else
            {
                if ((cVar1) == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar4 = TableManager.Instance;
                    var auStack_118_00 = pTVar4.GetItemInfo(IEFBJBIHLOJ.mRewardId);
                    pUVar8 = this.NFANDADNNMA.mShopGoodsIcon;
                    var auStack_2a0 = auStack_118_00;
                    pUVar8.SetItem(auStack_2a0, null);
                    pUVar7 = this.NFANDADNNMA.mLbTitle;
                    pSVar3 = UtilityClass.StrFormat("{0}", auStack_118_00.mNameStr);
                    if ((pUVar7) != (null))
                    {
                        pUVar7.text = pSVar3;
                        return;
                    }
                }
                if ((cVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar4 = TableManager.Instance;
                    var auStack_118_00 = pTVar4.GetCharacterTable(IEFBJBIHLOJ.mRewardId);
                    pUVar8 = this.NFANDADNNMA.mShopGoodsIcon;
                    var uStack_310 = auStack_118_00;
                    var auStack_248 = uStack_310;
                    pUVar8.SetChar(auStack_248, null);
                    pUVar7 = this.NFANDADNNMA.mLbTitle;
                    pSVar3 = UtilityClass.StrFormat("{0}", auStack_118_00.mCharNameStr);
                    pUVar7.text = pSVar3;
                    if ((auStack_118_00.mBorn_grade) < (5))
                    {
                        return;
                    }
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    auStack_118 = pTVar4.GetGoodsTable((EGAME_GOODS_TYPE)IEFBJBIHLOJ.mType);
                    pUVar8 = this.NFANDADNNMA.mShopGoodsIcon;
                    var GStack_460 = auStack_118;
                    pUVar8.SetGoods(GStack_460, null);
                    pUVar7 = this.NFANDADNNMA.mLbTitle;
                    pSVar3 = UtilityClass.StrFormat("{0}", auStack_118.mNameDesStr);
                    pUVar7.text = pSVar3;
                    if ((IEFBJBIHLOJ.mType) != ('\x1b'))
                    {
                        return;
                    }
                }
            }
            pGVar9 = this.NFANDADNNMA.mSpecialItemFX;
            UtilityClass.SetActiveSafe(pGVar9, true);
            return;
        }

        public void SetSoldout()
        {
            Transform pTVar1;
            UILabel this_00;
            TableManager this_01;
            string LNENGBAHBKI;
            GameObject pGVar2;

            pGVar2 = this.ECBJLCJKJOK.mGo;
            pTVar1 = pGVar2.transform;
            pTVar1 = pTVar1.Find("Label_Title");
            this_00 = pTVar1.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("shop0064");
            this_00.text = LNENGBAHBKI;
            pGVar2 = this.NFANDADNNMA.mGo;
            UtilityClass.SetActiveSafe(pGVar2, false);
            UtilityClass.SetActiveSafe(this.ECBJLCJKJOK.mGo, true);
            UtilityClass.SetActiveSafe(this.LNNPGMEDNJF.mGo, false);
            return;
        }

        public void ClickOpenSlot(MagicShopSlotObj IEFBJBIHLOJ)
        {
            UIManager pUVar4;
            UI_Shop_Popup_Character this_01;
            UI_Shop_Popup_Equip this_02;
            UI_Shop_Popup_Item this_03;
            MagicShopSlotObj GStack_288;
            EquipmentObj GStack_228;
            MagicShopSlotObj GStack_1e0;
            MagicShopSlotObj GStack_138;

            var auStack_d8 = IEFBJBIHLOJ;
            var slotObj = IEFBJBIHLOJ;
            var ppMVar1 = slotObj;
            var cVar2 = (EGAME_GOODS_TYPE)slotObj.mType;
            if ((cVar2) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pUVar4 = UIManager.Instance;
                this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Equip) as UI_Shop_Popup_Equip;
                var auStack_78 = slotObj.mEquipObj;
                auStack_d8 = ppMVar1;
                var auStack_180 = auStack_78;
                GStack_1e0 = auStack_d8;
                GStack_228 = auStack_180;
                this_02.Set(GStack_1e0, GStack_228, (MagicShopSlotObj OMAAIPIHBPC) =>
                {
                    TableManager this_00;
                    EquipmentMainStr GStack_f8;

                    var auStack_90 = OMAAIPIHBPC;
                    this_00 = TableManager.Instance;
                    GStack_f8 = this_00.GetEquipmentMainTable(OMAAIPIHBPC.mRewardId);
                    var GStack_158 = auStack_90;
                    this.BuyAction(GStack_158, GStack_f8.mNameDesStr);
                    return;
                });
            }
            else if (cVar2 == EGAME_GOODS_TYPE.CHAR)
            {
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Character) as UI_Shop_Popup_Character;
                auStack_d8 = ppMVar1;
                GStack_138 = auStack_d8;
                this_01.Set(GStack_138, (MagicShopSlotObj OMAAIPIHBPC) =>
                {
                    TableManager this_00;
                    CharacterTableStr GStack_148;

                    var auStack_90 = OMAAIPIHBPC;
                    this_00 = TableManager.Instance;
                    GStack_148 = this_00.GetCharacterTable(OMAAIPIHBPC.mRewardId);
                    var GStack_1a8 = auStack_90;
                    this.BuyAction(GStack_1a8, GStack_148.mCharNameStr);
                    return;
                });
            }
            else
            {
                pUVar4 = UIManager.Instance;
                this_03 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Item) as UI_Shop_Popup_Item;
                auStack_d8 = ppMVar1;
                GStack_288 = auStack_d8;
                this_03.Set(GStack_288, (MagicShopSlotObj OMAAIPIHBPC) =>
                {
                    TableManager pTVar2;
                    string IBNNNEKJJJF;
                    MagicShopSlotObj GStack_f0;
                    ItemTableStr GStack_90;

                    if ((slotObj.mType) == (2))
                    {
                        pTVar2 = TableManager.Instance;
                        GStack_90 = pTVar2.GetItemInfo(OMAAIPIHBPC.mRewardId);
                        IBNNNEKJJJF = GStack_90.mNameStr;
                    }
                    else
                    {
                        pTVar2 = TableManager.Instance;
                        var GStack_90_00 = pTVar2.GetGoodsTable((EGAME_GOODS_TYPE)OMAAIPIHBPC.mType);
                        IBNNNEKJJJF = GStack_90_00.mNameDesStr;
                    }
                    var GStack_90_01 = OMAAIPIHBPC;
                    GStack_f0 = GStack_90_01;
                    this.BuyAction(GStack_f0, IBNNNEKJJJF);
                    return;
                });
            }
            return;
        }

        public void UnlockAction(int JIGAELPKPDF, MagicShopUnlockPriceStr EMJDKDDOLNH)
        {
            string AHFAENKFOJE;
            bool bVar1;
            UIManager pUVar2;
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            string AACDGMKJPIM;
            int OIBALPNOHPD;
            EGAME_GOODS_TYPE JMPKOIFLIHL;

            OIBALPNOHPD = EMJDKDDOLNH.mPriceValue;
            var aiStack_58 = OIBALPNOHPD;
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Character);
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Equip);
            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Item);
            JMPKOIFLIHL = EMJDKDDOLNH.mPriceType;
            bVar1 = UIUtilityClass.IsEnoughGoods(JMPKOIFLIHL, OIBALPNOHPD);
            if (!(bVar1))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(JMPKOIFLIHL, null, null);
                return;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("shop0039");
            AACDGMKJPIM = Inlined.FUN_024e6208(aiStack_58, "N0");
            AHFAENKFOJE = string.Empty;
            this_00.ShowYesNo_UseIcon(JMPKOIFLIHL, NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, (UI_MessageBox.Action JPJMAICOPIE) =>
            {
                NetworkManager this_00;
                HttpData_MagicShopSlotExpansion BMNGCPCMGPJ;

                if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_00.SendPacket<HttpData_MagicShopSlotExpansion>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    UserInfo pUVar2;
                    UIManager this_00;
                    UI_Shop this_01;

                    pUVar2 = UserInfo.Instance;
                    pUVar2.SetMagicShopObj(KPKFOPLHEJN);
                    pUVar2 = UserInfo.Instance;
                    pUVar2.AddMagicShopSlotList(KPKFOPLHEJN);
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetCurrentMainUI() as UI_Shop;
                    this_01.ResetSlot();
                    return;
                }, true);
                return;
            });
            return;
        }

        public void BuyAction(MagicShopSlotObj IEFBJBIHLOJ, string IBNNNEKJJJF)
        {
            EGAME_GOODS_TYPE OMFLOJFMKNO;
            CommonMessageBox this_01;
            TableManager this_02;
            string pSVar1;
            string AACDGMKJPIM;

            var auStack_b0 = IEFBJBIHLOJ;
            var slotObj = auStack_b0;
            this_01 = CommonMessageBox.Instance;
            OMFLOJFMKNO = (EGAME_GOODS_TYPE)slotObj.mCostType;
            this_02 = TableManager.Instance;
            pSVar1 = this_02.GetDescription("shop0042");
            pSVar1 = UtilityClass.StrFormat_1(pSVar1, IBNNNEKJJJF, slotObj.mRewardValue);
            AACDGMKJPIM = Inlined.FUN_024e6208(slotObj.mCostPrice, "N0");
            this_01.ShowYesNo_UseIcon(OMFLOJFMKNO, pSVar1, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
            {
                EGAME_GOODS_TYPE GVar1;
                int iVar2;
                int iVar3;
                string pSVar4;
                bool bVar5;
                CommonMessageBox pCVar6;
                TableManager pTVar7;
                string pSVar8;
                NetworkManager this_00;
                HttpData_MagicShopBuy BMNGCPCMGPJ;
                EquipmentMainStr GStack_a8;

                if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                GVar1 = (EGAME_GOODS_TYPE)slotObj.mCostType;
                iVar2 = slotObj.mCostPrice;
                bVar5 = UIUtilityClass.IsEnoughGoods(GVar1, iVar2);
                if (!(bVar5))
                {
                    GVar1 = (EGAME_GOODS_TYPE)slotObj.mCostType;
                    UIUtilityClass.ShowNotEnoughGoodsPopup(GVar1, null, null);
                    return;
                }
                iVar3 = slotObj.mType;
                if ((iVar3) == (3))
                {
                    pTVar7 = TableManager.Instance;
                    GStack_a8 = pTVar7.GetEquipmentMainTable(slotObj.mRewardId);
                    if ((GStack_a8.mEquipmentType) == EQUIPMENT_TYPE.RELIC)
                    {
                        iVar2 = slotObj.mRewardValue;
                        bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, iVar2);
                        if (!(bVar5))
                        {
                            pCVar6 = CommonMessageBox.Instance;
                            pTVar7 = TableManager.Instance;
                            pSVar8 = pTVar7.GetDescription("letter_sys_011");
                            pSVar4 = string.Empty;
                            pCVar6.ShowYesNo(pSVar8, pSVar4, pSVar4, (UI_MessageBox.Action DGNFOEDPDMN) =>
                            {
                                bool bVar1;
                                TableManager this_00;
                                UIManager this_01;
                                ToReverse pTVar2;

                                if ((DGNFOEDPDMN) != (UI_MessageBox.Action.Yes))
                                {
                                    return;
                                }
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                pTVar2 = ToReverse.Begin(Goto.Type.Shop_Normal);
                                pTVar2 = pTVar2.GotoType(Goto.Type.Char, 2, 1);
                                pTVar2.End();
                                return;
                            });
                            return;
                        }
                    }
                    else if (GStack_a8.mEquipmentType == EQUIPMENT_TYPE.EQUIP)
                    {
                        iVar2 = slotObj.mRewardValue;
                        bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, iVar2);
                        if (!(bVar5))
                        {
                            pCVar6 = CommonMessageBox.Instance;
                            pTVar7 = TableManager.Instance;
                            pSVar8 = pTVar7.GetDescription("letter_sys_008");
                            pSVar4 = string.Empty;
                            pCVar6.ShowYesNo(pSVar8, pSVar4, pSVar4, (UI_MessageBox.Action OEDEGHHMOKA) =>
                            {
                                bool bVar1;
                                TableManager this_00;
                                UIManager this_01;
                                ToReverse pTVar2;

                                if ((OEDEGHHMOKA) != (UI_MessageBox.Action.Yes))
                                {
                                    return;
                                }
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                pTVar2 = ToReverse.Begin(Goto.Type.Shop_Normal);
                                pTVar2 = pTVar2.GotoType(Goto.Type.Char, 2, 0);
                                pTVar2.End();
                                return;
                            });
                            return;
                        }
                    }
                }
                else if (iVar3 == 1)
                {
                    iVar2 = slotObj.mRewardValue;
                    bVar5 = UIUtilityClass.IsEnoughSlot(iVar2);
                    if (!(bVar5))
                    {
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        pSVar8 = pTVar7.GetDescription("letter_sys_009");
                        pSVar4 = string.Empty;
                        pCVar6.ShowYesNo(pSVar8, pSVar4, pSVar4, (UI_MessageBox.Action LABJNIFOOAE) =>
                        {
                            UIManager this_00;

                            if ((LABJNIFOOAE) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = UIManager.Instance;
                            this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                            return;
                        });
                        return;
                    }
                }
                this_00 = NetworkManager.Instance;
                iVar2 = slotObj.mIndex;
                BMNGCPCMGPJ = new(iVar2);
                if ((this_00) != (null))
                {
                    this_00.SendPacket<HttpData_MagicShopBuy>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        bool bVar4;
                        UserInfo pUVar5;
                        Dictionary<string, object> GDCDAPAAKAG;
                        UIManager this_00;
                        UI_Shop this_01;
                        List<RewardItemObj.Item> this_02;
                        RewardItemObj GVar6;
                        CharacterObj GStack_340;
                        EquipmentObj GStack_1c0;

                        pUVar5 = UserInfo.Instance;
                        pUVar5.ReplaceMagicShopSlotList(KPKFOPLHEJN);
                        bVar4 = KPKFOPLHEJN.ContainsKey("reward_item");
                        if (bVar4)
                        {
                            GDCDAPAAKAG = KPKFOPLHEJN["reward_item"] as Dictionary<string, object>;
                            GVar6 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                            this_02 = GVar6.mReward_item_obj_list;
                            var uVar1 = GVar6.mItemType;
                            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                pUVar5 = UserInfo.Instance;
                                var auStack_178 = this_02[0];
                                GStack_1c0 = auStack_178.mEquipObj;
                                pUVar5.AddNewEquip(GStack_1c0);
                            }
                            else
                            {
                                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                                {
                                    pUVar5 = UserInfo.Instance;
                                    var auStack_178 = this_02[0];
                                    var auStack_280 = auStack_178.mCharObj;
                                    GStack_340 = auStack_280;
                                    pUVar5.AddNewChar(GStack_340);
                                }
                                else
                                {
                                    pUVar5 = UserInfo.Instance;
                                    var auStack_178 = this_02[0];
                                    pUVar5.AddItemObj(auStack_178.mItemObj);
                                }
                            }
                        }
                        this_00 = UIManager.Instance;
                        if ((this_00) != (null))
                        {
                            this_01 = this_00.GetCurrentMainUI() as UI_Shop;
                            this_01.ResetSlot();
                            Achievement.Clear(9);
                            return;
                        }
                    }, true);
                    return;
                }
            });
            return;
        }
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
            var uStack_44 = (int)categoryTab;
            pSVar8 = UtilityClass.StrFormat("shop01{0}", uStack_44);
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

    public void ClickBack()
    {
        ChatManager this_00;
        UIManager this_01;

        this.ChcekLastShowDisplayProduct();
        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
        this_01 = UIManager.Instance;
        this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
        return;
    }

    public void AwakeTabMagical()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        UIScrollView pUVar6;
        UIGrid pUVar7;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.JJMOAMBLDHO.Find("Tab_Magical");
        this.KEFNEPFDCBN = pTVar1;
        pGVar2 = pTVar1.gameObject;
        this.DGIKMJKKHCN = pGVar2;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Btn_Refresh");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        this.JKKMGNKIHKC = pUVar3;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Btn_Refresh/Label_Cost");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.ECAJJJJLKJJ = pUVar4;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Btn_Refresh/Icon");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.IFJMNGKBCJB = pUVar5;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Timebar_Free/Label_Time");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.HJDJPJFANOL = pUVar4;
        GKMEFHBPPKM = this.JKKMGNKIHKC.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickRefresh);
        pTVar1 = this.KEFNEPFDCBN.Find("Scroll View");
        pUVar6 = pTVar1.GetComponent<UIScrollView>();
        this.EHDFAPNMNLF = pUVar6;
        pTVar1 = this.KEFNEPFDCBN.Find("Scroll View/Grid");
        this.IOKDKMOJMIB = pTVar1;
        pUVar7 = pTVar1.GetComponent<UIGrid>();
        this.BJBOCOHCCKB = pUVar7;
        pTVar1 = this.KEFNEPFDCBN.Find("Scroll View/Slot");
        pGVar2 = pTVar1.gameObject;
        this.JGDAHAAGLGB = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.KEFNEPFDCBN.Find("Group_Arrow/Arrow_Center/L");
        pGVar2 = pTVar1.gameObject;
        this.MLHICMNCGMP = pGVar2;
        pTVar1 = this.KEFNEPFDCBN.Find("Group_Arrow/Arrow_Center/R");
        pGVar2 = pTVar1.gameObject;
        this.DKHBAKBNBFH = pGVar2;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Btn_Refresh/Label_Refresh");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0036");
        pUVar4.text = pSVar9;
        pTVar1 = this.KEFNEPFDCBN.Find("UI_Tab/Sprite/Label_Remain");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("shop0047");
        pUVar4.text = pSVar9;
        return;
    }

    public void AwakeTabNormal()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIScrollView pUVar3;
        UIGrid pUVar4;
        UI_Shop_NormalSlot pUVar5;
        UI_Shop_Banner pUVar6;
        UIEventTrigger[] pUVar7;
        UIEventTrigger pUVar8;
        GameObject[] pGVar11;

        pTVar1 = this.JJMOAMBLDHO.Find("Tab_Normal");
        this.JONBPMPOIPO = pTVar1;
        pTVar1 = pTVar1.Find("Line");
        pGVar2 = pTVar1.gameObject;
        this.FIONENKDJNK = pGVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small");
        pUVar3 = pTVar1.GetComponent<UIScrollView>();
        this.JKGHIHFIJDH = pUVar3;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small/Grid");
        pUVar4 = pTVar1.GetComponent<UIGrid>();
        this.OKGHPFIPMDO = pUVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small/Grid/Goods");
        pGVar2 = pTVar1.gameObject;
        pUVar5 = pGVar2.AddComponent<UI_Shop_NormalSlot>();
        this.FIMPMHMFABK = pUVar5;
        pGVar2 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small_Thumbnail");
        pUVar3 = pTVar1.GetComponent<UIScrollView>();
        this.FECHODPADKK = pUVar3;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small_Thumbnail/Grid");
        pUVar4 = pTVar1.GetComponent<UIGrid>();
        this.OJLGAHNIKOG = pUVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Small_Thumbnail/Grid/Goods");
        pGVar2 = pTVar1.gameObject;
        pUVar5 = pGVar2.AddComponent<UI_Shop_NormalSlot>();
        this.IILPEDLDAKG = pUVar5;
        pGVar2 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Banner");
        pGVar2 = pTVar1.gameObject;
        pUVar6 = pGVar2.AddComponent<UI_Shop_Banner>();
        this.GKLMGNNOAJC = pUVar6;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Navi/Navi_Banner");
        this.LPFHKFMNHPA = pTVar1;
        pTVar1 = pTVar1.Find("Dot");
        pGVar2 = pTVar1.gameObject;
        this.KGEJMIMPOAH = pGVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Top/L");
        this.OJNKJAFKLHD = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Top/R");
        this.ALEBHBHDAJN = pTVar1;
        pUVar7 = new UIEventTrigger[2];
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Top/L_Shadow");
        pUVar8 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Top/R_Shadow");
        pUVar8 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar7[1] = pUVar8;
        this.BFGBKEBNOAC = pUVar7;
        pTVar1 = this.JONBPMPOIPO.Find("Scroll View_Banner_Big");
        pGVar2 = pTVar1.gameObject;
        pUVar6 = pGVar2.AddComponent<UI_Shop_Banner>();
        this.KOGOAMGJBFL = pUVar6;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Navi/Navi_Banner_Big");
        this.DIFGCPKNEEH = pTVar1;
        pTVar1 = pTVar1.Find("Dot");
        pGVar2 = pTVar1.gameObject;
        this.HJHEJPAHMLK = pGVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/L");
        this.ANALBHNDIBO = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/R");
        this.IKNMEBBDCOM = pTVar1;
        pUVar7 = new UIEventTrigger[2];
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/L_Shadow");
        pUVar8 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center/R_Shadow");
        pUVar8 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar7[1] = pUVar8;
        this.MPFIANKMOOG = pUVar7;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Bottom/L");
        this.NMPCEOIEEKL = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Bottom/R");
        this.NJGABGOOFFE = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb/L");
        this.DCKPPFILHCM = pTVar1;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb/R");
        this.BNDPEEIMPAH = pTVar1;
        pGVar11 = new GameObject[4];
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Top");
        pGVar2 = pTVar1.gameObject;
        pGVar11[0] = pGVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center");
        pGVar2 = pTVar1.gameObject;
        pGVar11[1] = pGVar2;
        pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Bottom");
        pGVar2 = pTVar1.gameObject;
        pGVar11[2] = pGVar2;
        if ((this.JONBPMPOIPO) != (null))
        {
            pTVar1 = this.JONBPMPOIPO.Find("Group_Arrow/Arrow_Center_Thumb");
            pGVar2 = pTVar1.gameObject;
            if ((3) < (pGVar11.Length))
            {
                pGVar11[3] = pGVar2;
                this.MPKDIDMOHHJ = pGVar11;
                this.InitNormalCategory();
                this.HLMHFHACKGG = false;
                return;
            }
        }
    }

    public void SetTopGoodsUI()
    {
        eMAIN_UI UVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        eGOODS[] MKIHBKGJBNC;
        UserInfo pUVar5;
        UserGoodsObj pGVar6;
        string pSVar7;
        UILabel pUVar8;

        pUVar3 = UIManager.Instance;
        UVar2 = pUVar3.GetCurrentMainUiType();
        if ((UVar2) != (UIManager.eMAIN_UI.UI_Shop))
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
        MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
        this_00.ShowOtherType(MKIHBKGJBNC);
        pUVar8 = this.LJDHHFPLIOM;
        pUVar5 = UserInfo.Instance;
        pGVar6 = pUVar5.Goods;
        pSVar7 = Inlined.FUN_024e6208(pGVar6.mPveTicket, "N0");
        pUVar8.text = pSVar7;
        pUVar8 = this.IIHNFDLPDDC;
        pUVar5 = UserInfo.Instance;
        pGVar6 = pUVar5.Goods;
        pSVar7 = Inlined.FUN_024e6208(pGVar6.mPvpTicket, "N0");
        pUVar8.text = pSVar7;
        pUVar8 = this.KIOLPDFJPEI;
        pUVar5 = UserInfo.Instance;
        if ((pUVar5) != (null))
        {
            pGVar6 = pUVar5.Goods;
            pSVar7 = Inlined.FUN_024e6208(pGVar6.mFriendshipPoint, "N0");
            if ((pUVar8) != (null))
            {
                pUVar8.text = pSVar7;
                return;
            }
        }
    }

    public void SetWithdrawDescriptionUI()
    {
        bool LNENGBAHBKI;
        GameInfo this_00;
        Transform pTVar1;
        GameObject pGVar2;

        this_00 = GameInfo.Instance;
        LNENGBAHBKI = this_00.IsUseWithdrawOffer();
        pTVar1 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_Notice");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        pTVar1 = this.JJMOAMBLDHO.Find("Tab_Normal/Group_nonNotice");
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, !LNENGBAHBKI);
        return;
    }

    public void ClickPercentageSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.SummonProbability, PromotionCustomType.VIEW);
        return;
    }

    public void ClickWithdrawSubscription()
    {
        HiveV4Info.CustomWebView(HiveV4Info.CONTENTS_KEY.ShopWithdrawal, PromotionCustomType.VIEW);
        return;
    }

    public void Init(TabType JAGNGAEKOCK, bool PACBHGPDICK)
    {
        var isOpenBestgoods = PACBHGPDICK;
        var tabType = JAGNGAEKOCK;
        HiveV4Info.TryInappRestore((bool PGCBADOMOKE) =>
        {
            bool bVar1;
            CommonMessageBox this_00;
            TableManager pTVar2;
            string NIALLLEJJJA;
            string AHFAENKFOJE;
            GameInfo pGVar3;
            UIManager this_01;
            string AACDGMKJPIM;

            if (PGCBADOMOKE)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("server_msg0036");
                AACDGMKJPIM = String.Empty;
                pTVar2 = TableManager.Instance;
                AHFAENKFOJE = pTVar2.GetDescription("common0003");
                this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
            }
            pGVar3 = GameInfo.Instance;
            pGVar3.LoadShopBadgeInfo();
            this.CloseDetailPopups();
            this_01 = UIManager.Instance;
            this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
            bVar1 = EditorGameOption.IsValid_HiveModule;
            if (bVar1)
            {
                pGVar3 = GameInfo.Instance;
                bVar1 = pGVar3.IsUseHiveInApp;
                if (bVar1)
                {
                    HiveV4Info.LoadIapV4ShopInfoInHive(() =>
                    {
                        this.SendShopInfo(() =>
                        {
                            TableManager this_00;
                            List<DisplayProductStr> pLVar1;
                            UPSceneManager this_01;

                            if ((isOpenBestgoods) != (false))
                            {
                                this_00 = TableManager.Instance;
                                pLVar1 = this_00.GetBestgoodsList();
                                this.DLMFALEIMGN = pLVar1;
                                this.OpenBestgoods(0);
                            }
                            this.SetUI(tabType, false);
                            this_01 = UPSceneManager.Instance;
                            this_01.EndFade(null, 0.5f);
                            return;
                        });
                        return;
                    }, () =>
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
                    });
                    return;
                }
            }
            this.SendShopInfo(() =>
            {
                TableManager this_00;
                List<DisplayProductStr> pLVar1;
                UPSceneManager this_01;

                if ((isOpenBestgoods) != (false))
                {
                    this_00 = TableManager.Instance;
                    pLVar1 = this_00.GetBestgoodsList();
                    this.DLMFALEIMGN = pLVar1;
                    this.OpenBestgoods(0);
                }
                this.SetUI(tabType, false);
                this_01 = UPSceneManager.Instance;
                this_01.EndFade(null, 0.5f);
                return;
            });
            return;
        }, false);
        return;
    }

    public void SetFocus(float MOBDIMJLPGC)
    {
        IEnumerator routine;

        routine = this.SetPbValue(MOBDIMJLPGC);
        this.StartCoroutine(routine);
        return;
    }

    public void ChcekLastShowDisplayProduct()
    {
        int uVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        GameInfo this_00;
        DisplayProductStr DLKOOCMHEEP;
        BottomTab[] pUVar6;
        UIToggle this_01;
        UI_Shop_Banner pUVar7;
        int uVar8;
        DisplayProductStr GStack_a0;
        DisplayProductStr GStack_80;
        DisplayProductStr GStack_60;

        uVar8 = -1;
        while (true)
        {
            uVar1 = (uVar8) + (1);
            if ((this.NAFGHJGGJHE.Length) <= (uVar1))
            {
                return;
            }
            pUVar6 = this.NAFGHJGGJHE;
            this_01 = pUVar6[uVar1].mTg;
            bVar2 = this_01.value;
            if (bVar2)
            {
                break;
            }
            uVar8 = (uVar8) + (1);
        }
        if ((uVar8) < (2))
        {
            pUVar7 = this.GKLMGNNOAJC;
            bVar2 = pUVar7 != null;
            if (!(bVar2))
            {
                return;
            }
            iVar3 = this.GKLMGNNOAJC.GetCurrentPageIndex();
            if ((this.CHGGKOAFEIA) == (null))
            {
                return;
            }
            iVar4 = this.CHGGKOAFEIA.Count;
            if ((iVar4) <= (iVar3))
            {
                return;
            }
            this_00 = GameInfo.Instance;
            GStack_60 = this.CHGGKOAFEIA[iVar3];
            GStack_80 = GStack_60;
            DLKOOCMHEEP = GStack_80;
        }
        else
        {
            if ((uVar8) != (2))
            {
                return;
            }
            pUVar7 = this.KOGOAMGJBFL;
            bVar2 = pUVar7 != null;
            if (!(bVar2))
            {
                return;
            }
            iVar3 = this.KOGOAMGJBFL.GetCurrentPageIndex();
            if ((this.DFMBLNCACJH) == (null))
            {
                return;
            }
            iVar4 = this.DFMBLNCACJH.Count;
            if ((iVar4) <= (iVar3))
            {
                return;
            }
            this_00 = GameInfo.Instance;
            GStack_60 = this.DFMBLNCACJH[iVar3];
            GStack_a0 = GStack_60;
            DLKOOCMHEEP = GStack_a0;
        }
        this_00.SaveLobbygoodsNewInfo(DLKOOCMHEEP);
        return;
    }

    public void ClickRefresh()
    {
        EGAME_GOODS_TYPE OMFLOJFMKNO;
        TableManager pTVar1;
        CommonMessageBox this_02;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        GameTableDataStr GVar2;

        this.CloseDetailPopups();
        pTVar1 = TableManager.Instance;
        GVar2 = pTVar1.GetGameInfo(0x30e08, 0);
        var gameTb = GVar2;
        this_02 = CommonMessageBox.Instance;
        OMFLOJFMKNO = (EGAME_GOODS_TYPE)gameTb.mValue01;
        pTVar1 = TableManager.Instance;
        NIALLLEJJJA = pTVar1.GetDescription("shop0037");
        AACDGMKJPIM = Inlined.FUN_024e6208(gameTb.mValue02, "N0");
        this_02.ShowYesNo_UseIcon(OMFLOJFMKNO, NIALLLEJJJA, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
        {
            EGAME_GOODS_TYPE GVar1;
            int OIBALPNOHPD;
            bool bVar2;

            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            GVar1 = (EGAME_GOODS_TYPE)gameTb.mValue01;
            OIBALPNOHPD = gameTb.mValue02;
            bVar2 = UIUtilityClass.IsEnoughGoods(GVar1, OIBALPNOHPD);
            if (!(bVar2))
            {
                GVar1 = (EGAME_GOODS_TYPE)gameTb.mValue01;
                UIUtilityClass.ShowNotEnoughGoodsPopup(GVar1, null, null);
                return;
            }
            this.SendMagicShopInfo(() =>
            {
                this.SetUI(UI_Shop.TabType.MagicShop, false);
                return;
            }, true);
            return;
        });
        return;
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

        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Button_Sort");
        pGVar2 = pTVar1.gameObject;
        this.AALCPIFBBLK = pGVar2;
        pUVar3 = pGVar2.GetComponent<UIButton>();
        this.ALACKOJHLEA = pUVar3;
        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Button_Sort/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.BLAOBBIPPIB = pUVar4;
        pTVar1 = this.JONBPMPOIPO.Find("Base/UI_Shop_Button_Sort/DropList");
        pGVar2 = pTVar1.gameObject;
        this.PKEDMCEJOJH = pGVar2;
        this.CIMOLCPHJAO.Clear();
        pTVar1 = this.JONBPMPOIPO;
        iVar8 = 0;
        do
        {
            iStack_64 = iVar8;
            n = UtilityClass.StrFormat("Base/UI_Shop_Button_Sort/DropList/Menu{0}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            pGVar2 = pTVar1.gameObject;
            this_00 = pGVar2.AddComponent<DropListSlot>();
            this_00.Set((iVar8) + (Shop_Tab_Tmp.Cat_Hot), Shop_Tab_Tmp.Cat_Hot, (GameDefine.Shop_Tab_Tmp ICDPGAEOIEO) =>
            {
                this.SetCategoryDropdown(ICDPGAEOIEO);
                this.SetCashShopView();
                return;
            });
            this.CIMOLCPHJAO.Add(this_00);
            pTVar1 = this.JONBPMPOIPO;
            iVar8 = (iVar8) + (1);
        } while ((iVar8) != (6));
        pTVar1 = pTVar1.Find("Base/UI_Shop_Button_Sort/DropList/BackgroundBlack");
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

    public IEnumerator SetPbValue(float MOBDIMJLPGC)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float scrollPos = MOBDIMJLPGC;

        WaitForSeconds pWVar1;
        UI_Shop pUVar2;
        pUVar2 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar2.BCPOCCGHAEP.value = scrollPos;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar2) != (null))
                {
                    pWVar1 = pUVar2.MKEMNPBIHEI;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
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

    public void CloseDetailPopups()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Character);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Equip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Item);
        return;
    }

    public void SendMagicShopInfo(Action FAAJKIOMDPE, bool EGCLLLGJOHK)
    {
        NetworkManager this_01;
        HttpData_MagicShopInfo BMNGCPCMGPJ;
        
        var endCallback = FAAJKIOMDPE;
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new(EGCLLLGJOHK);
        this_01.SendPacket<HttpData_MagicShopInfo>(BMNGCPCMGPJ, (Dictionary<string, object> FGBEBBLLMGO) =>
        {
            UserInfo pUVar1;

            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopObj(FGBEBBLLMGO);
            pUVar1 = UserInfo.Instance;
            pUVar1.SetMagicShopSlotList(FGBEBBLLMGO);
            if ((endCallback) != (null))
            {
                endCallback.Invoke();
                return;
            }
            return;
        }, false);
        return;
    }

    public void SetCashShopView()
    {
        this.HMEMPCEPEEK.SetShop(UI_Shop.TabType.ItemShop, -(1));
        var pLVar1 = TableManager.Instance.GetShopDisplayTable(GameDefine.Shop_Type.Normal, FEFDAKDGOJF);
        pLVar1 = this.SortShopStrListByOrder(pLVar1);
        this.SetTabNormal(pLVar1, TabType.ItemShop);
        return;
    }

    public void OpenBestgoods(int FGNBLEPEEJI)
    {
        UIManager pUVar3;
        UI_Bestgoods this_01;
        DisplayProductStr GStack_70;
        DisplayProductStr GStack_50;

        if (((this.DLMFALEIMGN) == (null)) || DLMFALEIMGN.Count < (FGNBLEPEEJI + 1))
        {
            this.Refresh();
            pUVar3 = UIManager.Instance;
            if ((pUVar3) != (null))
            {
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Bestgoods);
                return;
            }
        }
        var currentIndex = FGNBLEPEEJI;
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Bestgoods) as UI_Bestgoods;
            GStack_50 = this.DLMFALEIMGN[currentIndex];
            GStack_70 = GStack_50;
            this_01.Set(GStack_70, () =>
            {
                this.OpenBestgoods((currentIndex) + (1));
                return;
            });
            return;
        }
    }

    public void SetCategoryDropdown(GameDefine.Shop_Tab_Tmp ICDPGAEOIEO)
    {
        TableManager this_00;
        string pSVar1;
        UILabel this_01;
        GameObject BGPFPBHEKJL;
        GameDefine.Shop_Tab_Tmp GStack_24;

        BGPFPBHEKJL = this.PKEDMCEJOJH;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.FEFDAKDGOJF = ICDPGAEOIEO;
        this_01 = this.BLAOBBIPPIB;
        this_00 = TableManager.Instance;
        GStack_24 = ICDPGAEOIEO;
        pSVar1 = UtilityClass.StrFormat("shop01{0}", (int)GStack_24);
        pSVar1 = this_00.GetDescription(pSVar1);
        this_01.text = pSVar1;
        return;
    }

    public void SetUI(TabType FCIFNCEHKPB, bool JICCLOFAIFK)
    {
        bool bVar1;
        bool uVar2;
        UserInfo this_01;
        TimeSpan t1;
        TableManager this_02;
        GameObject pGVar5;
        BottomTab[] pUVar6;
        UIToggle pUVar7;
        List<EventDelegate> pLVar8;
        UIButton pUVar9;
        GameObject this_03;
        UIToggle pUVar10;
        BottomTab[] pUVar11;
        int uVar12;
        MagicShopObj GVar14;
        int uStack_64;

        uVar12 = 0;
        this.MKMLMDLJNEI = JICCLOFAIFK;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= (uVar12))
            {
                uVar12 = 0;
                while (true)
                {
                    if ((this.NAFGHJGGJHE.Length) <= (uVar12))
                    {
                        break;
                    }
                    pUVar6 = this.NAFGHJGGJHE;
                    pUVar10 = pUVar6[uVar12].mTg;
                    pUVar10.Set(false, false);
                    uVar12 = (uVar12) + (1);
                }
                bVar1 = this.CanIPurchaseInappItems;
                pUVar6 = this.NAFGHJGGJHE;
                if ((FCIFNCEHKPB == TabType.SpecialShop || FCIFNCEHKPB == TabType.SupportShop) && (!(bVar1)))
                {
                    FCIFNCEHKPB = UI_Shop.TabType.ItemShop;
                }
                pUVar7 = pUVar6[(int)FCIFNCEHKPB].mTg;
                if ((pUVar7) != (null))
                {
                    pUVar7.Set(true, true);
                    pGVar5 = this.AALCPIFBBLK;
                    UtilityClass.SetActiveSafe(pGVar5, (FCIFNCEHKPB) == (UI_Shop.TabType.ItemShop));
                    return;
                }
            }
            pUVar6 = this.NAFGHJGGJHE;
            pUVar7 = pUVar6[uVar12].mTg;
            bVar1 = pUVar7 != null;
            if (bVar1)
            {
                pUVar6 = this.NAFGHJGGJHE;
                pUVar7 = pUVar6[uVar12].mTg;
                pLVar8 = pUVar7.onChange;
                uStack_64 = uVar12;
                UIUtilityClass.SetEventDelegate(this, pLVar8, "ToggleBottomTab", (TabType)uStack_64, typeof(TabType));
            }
            pUVar6 = this.NAFGHJGGJHE;
            if ((pUVar6.Length) <= (uVar12))
            {
                break;
            }
            pUVar9 = pUVar6[uVar12].mBt;
            bVar1 = pUVar9 != null;
            if (bVar1)
            {
                pUVar6 = this.NAFGHJGGJHE;
                pUVar9 = pUVar6[uVar12].mBt;
                pLVar8 = pUVar9.onClick;
                EventDelegate.Set(pLVar8, () =>
                {
                    int uVar1;
                    bool bVar2;
                    int iVar3;
                    int iVar4;
                    GameInfo this_00;
                    DisplayProductStr DLKOOCMHEEP;
                    BottomTab[] pUVar6;
                    UIToggle this_01;
                    UI_Shop_Banner pUVar7;
                    int uVar8;
                    DisplayProductStr GStack_a0;
                    DisplayProductStr GStack_80;
                    DisplayProductStr GStack_60;

                    uVar8 = -1;
                    while (true)
                    {
                        uVar1 = (uVar8) + (1);
                        if ((this.NAFGHJGGJHE.Length) <= (uVar1))
                        {
                            return;
                        }
                        pUVar6 = this.NAFGHJGGJHE;
                        this_01 = pUVar6[uVar1].mTg;
                        bVar2 = this_01.value;
                        if (bVar2)
                        {
                            break;
                        }
                        uVar8 = (uVar8) + (1);
                    }
                    if ((uVar8) < (2))
                    {
                        pUVar7 = this.GKLMGNNOAJC;
                        bVar2 = pUVar7 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        iVar3 = this.GKLMGNNOAJC.GetCurrentPageIndex();
                        if ((this.CHGGKOAFEIA) == (null))
                        {
                            return;
                        }
                        iVar4 = this.CHGGKOAFEIA.Count;
                        if ((iVar4) <= (iVar3))
                        {
                            return;
                        }
                        this_00 = GameInfo.Instance;
                        GStack_60 = this.CHGGKOAFEIA[iVar3];
                        GStack_80 = GStack_60;
                        DLKOOCMHEEP = GStack_80;
                    }
                    else
                    {
                        if ((uVar8) != (2))
                        {
                            return;
                        }
                        pUVar7 = this.KOGOAMGJBFL;
                        bVar2 = pUVar7 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        iVar3 = this.KOGOAMGJBFL.GetCurrentPageIndex();
                        if ((this.DFMBLNCACJH) == (null))
                        {
                            return;
                        }
                        iVar4 = this.DFMBLNCACJH.Count;
                        if ((iVar4) <= (iVar3))
                        {
                            return;
                        }
                        this_00 = GameInfo.Instance;
                        GStack_60 = this.DFMBLNCACJH[iVar3];
                        GStack_a0 = GStack_60;
                        DLKOOCMHEEP = GStack_a0;
                    }
                    this_00.SaveLobbygoodsNewInfo(DLKOOCMHEEP);
                    return;
                });
            }
            if ((uVar12) == (4))
            {
                pUVar6 = this.NAFGHJGGJHE;
                pGVar5 = pUVar6[uVar12].mGoHot;
                UtilityClass.SetActiveSafe(pGVar5, false);
                pUVar6 = this.NAFGHJGGJHE;
                UtilityClass.SetActiveSafe(pUVar6[uVar12].mGoNew, false);
                this_01 = UserInfo.Instance;
                GVar14 = this_01.GetMagicshopInfo();
                t1 = ServerTimeInfo.TempGetRemainTimeSpan(GVar14.mNextRefreshTime);
                this_03 = this.MCPOFOHCOBH;
                uVar2 = false;
                if (((FCIFNCEHKPB) != (UI_Shop.TabType.MagicShop)) && ((GVar14.mNextRefreshTime) != (0)))
                {
                    bVar1 = t1 < TimeSpan.Zero;
                    uVar2 = bVar1;
                }
            }
            else
            {
                this_02 = TableManager.Instance;
                var pUVar10_00 = this_02.GetShopDisplayTable(Shop_Type.Normal, (Shop_Tab_Tmp)((uVar12) + 1));
                pUVar6 = this.NAFGHJGGJHE;
                pGVar5 = pUVar6[uVar12].mGoNew;
                bVar1 = this.CheckListNewBadge(pUVar10_00);
                UtilityClass.SetActiveSafe(pGVar5, bVar1);
                pUVar6 = this.NAFGHJGGJHE;
                pUVar11 = this.NAFGHJGGJHE;
                this_03 = pUVar6[uVar12].mGoHot;
                pGVar5 = pUVar11[uVar12].mGoNew;
                bVar1 = pGVar5.activeSelf;
                if (bVar1)
                {
                    uVar2 = false;
                }
                else
                {
                    bVar1 = this.CheckListHotBadge(pUVar10_00);
                    uVar2 = bVar1;
                }
            }
            UtilityClass.SetActiveSafe(this_03, uVar2);
            pUVar6 = this.NAFGHJGGJHE;
            var pUVar10_01 = pUVar6[uVar12].mGoLock;
            bVar1 = this.CanIPurchaseInappItems;
            uVar2 = uVar12 == 2 || uVar12 == 3 || bVar1;
            UtilityClass.SetActiveSafe(pUVar10_01, uVar2);
            uVar12 = (uVar12) + (1);
        }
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
            bVar1 = IsNewShop(GStack_240);
            index = (index) + (1);
        } while (!(bVar1));
        return true;
    }

    public void Refresh()
    {
        bool bVar1;
        TabType FCIFNCEHKPB;
        BottomTab[] pUVar3;
        UIToggle this_00;

        this.SetTopGoodsUI();
        FCIFNCEHKPB = UI_Shop.TabType.ItemShop;
        while (true)
        {
            if ((this.NAFGHJGGJHE.Length) <= ((int)FCIFNCEHKPB))
            {
                break;
            }
            pUVar3 = this.NAFGHJGGJHE;
            this_00 = pUVar3[(int)FCIFNCEHKPB].mTg;
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetUI(FCIFNCEHKPB, true);
                return;
            }
            FCIFNCEHKPB = (FCIFNCEHKPB) + 1;
        }
        FCIFNCEHKPB = UI_Shop.TabType.ItemShop;
        this.SetUI(FCIFNCEHKPB, true);
        return;
    }

    public List<ShopStr> SortShopStrListByOrder(List<ShopStr> GKMEFHBPPKM)
    {
        if (((this.FEFDAKDGOJF) == Shop_Tab_Tmp.Cat_Hot) || ((this.FEFDAKDGOJF) == Shop_Tab_Tmp.Item))
        {
            GKMEFHBPPKM.Sort((ShopStr LGMPNDOONNL, ShopStr OAFDACCHLCL) =>
            {
                bool bVar1;
                bool bVar2;
                int iVar3;
                UserInfo pUVar4;
                ShopObj GStack_90;
                ShopObj GStack_70;

                pUVar4 = UserInfo.Instance;
                GStack_70 = pUVar4.GetShopObj(LGMPNDOONNL.mId);
                pUVar4 = UserInfo.Instance;
                GStack_90 = pUVar4.GetShopObj(OAFDACCHLCL.mId);
                bVar1 = true;
                if (((GStack_70.mId) != (0)) && ((LGMPNDOONNL.mRepeatPurchaseLimit) != (0)))
                {
                    if ((GStack_70.mPurchaseCount) < (LGMPNDOONNL.mRepeatPurchaseCount))
                    {
                        bVar1 = true;
                    }
                    else
                    {
                        bVar1 = (LGMPNDOONNL.mOrderFix) != (false);
                    }
                }
                bVar2 = true;
                if (((GStack_90.mId) != (0)) && ((OAFDACCHLCL.mRepeatPurchaseLimit) != (0)))
                {
                    if ((GStack_90.mPurchaseCount) < (OAFDACCHLCL.mRepeatPurchaseCount))
                    {
                        bVar2 = true;
                    }
                    else
                    {
                        bVar2 = (OAFDACCHLCL.mOrderFix) != (false);
                    }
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
        else
        {
            GKMEFHBPPKM.Sort((ShopStr PNMFAPOKHCN, ShopStr PEODPIBBAEK) =>
            {
                bool bVar1;
                bool bVar2;
                int iVar3;
                UserInfo pUVar4;
                ShopObj GStack_90;
                ShopObj GStack_70;

                pUVar4 = UserInfo.Instance;
                GStack_70 = pUVar4.GetShopObj(PNMFAPOKHCN.mId);
                pUVar4 = UserInfo.Instance;
                GStack_90 = pUVar4.GetShopObj(PEODPIBBAEK.mId);
                bVar1 = true;
                if (((GStack_70.mId) != (0)) && ((PNMFAPOKHCN.mRepeatPurchaseLimit) != (0)))
                {
                    if ((GStack_70.mPurchaseCount) < (PNMFAPOKHCN.mRepeatPurchaseCount))
                    {
                        bVar1 = true;
                    }
                    else
                    {
                        bVar1 = (PNMFAPOKHCN.mOrderFix) != (false);
                    }
                }
                bVar2 = true;
                if (((GStack_90.mId) != (0)) && ((PEODPIBBAEK.mRepeatPurchaseLimit) != (0)))
                {
                    if ((GStack_90.mPurchaseCount) < (PEODPIBBAEK.mRepeatPurchaseCount))
                    {
                        bVar2 = true;
                    }
                    else
                    {
                        bVar2 = (PEODPIBBAEK.mOrderFix) != (false);
                    }
                }
                if ((bVar1) | !bVar2)
                {
                    if ((bVar2) | !bVar1)
                    {
                        if ((PEODPIBBAEK.mDisplayOrder) <= (PNMFAPOKHCN.mDisplayOrder))
                        {
                            if ((PEODPIBBAEK.mDisplayOrder) < (PNMFAPOKHCN.mDisplayOrder))
                            {
                                return 1;
                            }
                            if ((PEODPIBBAEK.mId) <= (PNMFAPOKHCN.mId))
                            {
                                return (PEODPIBBAEK.mId) < (PNMFAPOKHCN.mId) ? 1 : 0;
                            }
                        }
                    }
                    iVar3 = -(1);
                }
                else
                {
                    iVar3 = 1;
                }
                return iVar3;
            });
            return GKMEFHBPPKM;
        }
    }

    public void ToggleBottomTab(TabType OMFLOJFMKNO)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        BottomTab[] pUVar4;
        UIToggle pUVar5;

        pUVar4 = this.NAFGHJGGJHE;
        pUVar5 = pUVar4[(int)OMFLOJFMKNO].mTg;
        bVar1 = pUVar5.value;
        if (bVar1)
        {
            switch (OMFLOJFMKNO)
            {
                case TabType.ItemShop:
                    if (((this.MKMLMDLJNEI) == (false)) || (((this.FEFDAKDGOJF) != Shop_Tab_Tmp.Item) && ((this.FEFDAKDGOJF) < Shop_Tab_Tmp.Cat_Hot)))
                    {
                        this.SetCategoryDropdown(Shop_Tab_Tmp.Cat_Hot);
                    }
                    this.MKMLMDLJNEI = false;
                    this.SetCashShopView();
                    break;
                case TabType.ChargeGoods:
                    this.FEFDAKDGOJF = Shop_Tab_Tmp.Goods;
                    this.SetChargeCashView();
                    break;
                case TabType.SpecialShop:
                    this.FEFDAKDGOJF = Shop_Tab_Tmp.Special;
                    this.SetChargeGoldView();
                    break;
                case TabType.SupportShop:
                    this.FEFDAKDGOJF = Shop_Tab_Tmp.Support;
                    this.SetSpecialView();
                    break;
                case TabType.MagicShop:
                    this.FEFDAKDGOJF = Shop_Tab_Tmp.Magic;
                    this.SetMagicShopView();
                    break;
            }
            BGPFPBHEKJL = this.AALCPIFBBLK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (OMFLOJFMKNO) == (UI_Shop.TabType.ItemShop));
            return;
        }
        pUVar4 = this.NAFGHJGGJHE;
        pUVar5 = pUVar4[4].mTg;
        if ((pUVar5) != (null))
        {
            bVar1 = pUVar5.value;
            if (!(bVar1))
            {
                this.CloseDetailPopups();
                return;
            }
            return;
        }
    }

    public void SetTabNormal(List<ShopStr> CLPCNOCINAL, TabType JAGNGAEKOCK)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        UI_Shop_NormalSlot pDVar5;
        UserInfo this_00;
        UI_Shop_NormalSlot pUVar6;
        string MOBPMGIGFHI;
        OfferwallState pOVar8;
        UIPanel this_01;
        TableManager pTVar11;
        List<DisplayProductStr> pLVar12;
        GameDefine.EDISPLAY_PRODUCT_DISPLAY_TYPE OMFLOJFMKNO;
        ShopStr IBGOEPGMGBN;
        GameObject[] pGVar19;
        UIGrid pUVar20;
        List<ShopStr> pLVar21;
        UI_Shop_Banner pUVar22;
        UIEventTrigger[] pUVar23;
        List<EventDelegate> pLVar24;
        int IDMNGAEOCBB;
        int iVar25;
        List<ShopStr> this_03;
        UIScrollView pUVar27;
        float fVar29;
        ShopStr GStack_790;
        ShopStr GStack_690;
        ShopStr GStack_590;
        ShopStr GStack_490;
        ShopObj GStack_390;
        ShopStr GStack_370;
        ShopStr GStack_170;
        OfferwallState OStack_64;
        Action<ShopStr> pAVar17;
        int lVar26;

        OStack_64 = OfferwallState.ENABLED;
        pGVar4 = this.JONBPMPOIPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pGVar4 = this.KEFNEPFDCBN.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        this.HLPNNJFFNAJ = CLPCNOCINAL;
        iVar25 = 0;
        while (true)
        {
            iVar3 = this.HLOBHPHCEGP.Count;
            if ((iVar3) <= (iVar25))
            {
                break;
            }
            pDVar5 = this.HLOBHPHCEGP[iVar25];
            pGVar4 = pDVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            iVar25 = (iVar25) + (1);
        }
        iVar25 = 0;
        while (true)
        {
            iVar3 = this.HPNFGCIODAN.Count;
            if ((iVar3) <= (iVar25))
            {
                break;
            }
            pDVar5 = this.HPNFGCIODAN[iVar25];
            pGVar4 = pDVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            iVar25 = (iVar25) + (1);
        }
        this.OJCKCACDEIF.Clear();
        this.EHIIIPEMALC.Clear();
        this.CHGGKOAFEIA.Clear();
        this.DFMBLNCACJH.Clear();
        if ((JAGNGAEKOCK) == (TabType.ItemShop))
        {
            iVar25 = 0;
            while (true)
            {
                iVar3 = this.HLPNNJFFNAJ.Count;
                if ((iVar3) <= (iVar25))
                {
                    break;
                }
                pUVar6 = this.GetThumbSlot(iVar25);
                GStack_170 = this.HLPNNJFFNAJ[iVar25];
                GStack_370 = GStack_170;
                pUVar6.SetSlot(GStack_370, this.BuyAction);
                iVar25 = (iVar25) + (1);
            }
            pGVar4 = this.FIONENKDJNK;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar19 = this.MPKDIDMOHHJ;
            UtilityClass.SetActiveSafe(pGVar19[1], false);
            pGVar19 = this.MPKDIDMOHHJ;
            UtilityClass.SetActiveSafe(pGVar19[3], (0) < (iVar25));
            pUVar27 = this.FECHODPADKK;
            IDMNGAEOCBB = 0;
            pUVar27.onMomentumMove = () =>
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
            iVar25 = 0;
            IDMNGAEOCBB = 0;
            while (true)
            {
                iVar3 = this.HLPNNJFFNAJ.Count;
                if ((iVar3) <= (iVar25))
                {
                    break;
                }
                GStack_170 = this.HLPNNJFFNAJ[iVar25];
                if ((GStack_170.mProductSize) == Shop_Product_Size.Big)
                {
                    this_00 = UserInfo.Instance;
                    GStack_170 = this.HLPNNJFFNAJ[iVar25];
                    GStack_390 = this_00.GetShopObj(GStack_170.mId);
                    iVar1 = GStack_390.mPurchaseCount;
                    GStack_490 = this.HLPNNJFFNAJ[iVar25];
                    if ((GStack_490.mRepeatPurchaseLimit) == (0))
                    {
                        bVar2 = true;
                    }
                    else
                    {
                        GStack_170 = this.HLPNNJFFNAJ[iVar25];
                        bVar2 = (iVar1) < (GStack_170.mRepeatPurchaseCount);
                    }
                    GStack_170 = this.HLPNNJFFNAJ[iVar25];
                    var auStack_270 = GStack_170;
                    var uVar28 = Inlined.FUN_024e61bc(auStack_270.mId, 0x2ee2);
                    if ((bVar2) || !uVar28)
                    {
                        pLVar21 = this.HLPNNJFFNAJ;
                        this_03 = this.OJCKCACDEIF;
                        GStack_490 = pLVar21[iVar25];
                        GStack_170 = GStack_490;
                        this_03.Add(GStack_170);
                    }
                }
                else
                {
                    GStack_170 = this.HLPNNJFFNAJ[iVar25];
                    if ((GStack_170.mProductSize) == Shop_Product_Size.SpecialBig)
                    {
                        pLVar21 = this.HLPNNJFFNAJ;
                        this_03 = this.EHIIIPEMALC;
                        GStack_490 = pLVar21[iVar25];
                        GStack_170 = GStack_490;
                        this_03.Add(GStack_170);
                    }
                    else
                    {
                        GStack_170 = this.HLPNNJFFNAJ[iVar25];
                        if ((GStack_170.mProductSize) != Shop_Product_Size.Small)
                        {
                            iVar25 = (iVar25) + (1);
                            continue;
                        }
                        pUVar6 = this.GetNormalSlot(IDMNGAEOCBB);
                        GStack_170 = this.HLPNNJFFNAJ[iVar25];
                        var auStack_270 = GStack_170;
                        var uVar28 = Inlined.FUN_024e61bc(auStack_270.mId, 12000);
                        if (!uVar28)
                        {
                            GStack_170 = this.HLPNNJFFNAJ[iVar25];
                            pAVar17 = this.BuyAction;
                            GStack_790 = GStack_170;
                            IBGOEPGMGBN = GStack_790;
                        }
                        else
                        {
                            bVar2 = EditorGameOption.IsValid_HiveModule;
                            if (bVar2)
                            {
                                pTVar11 = TableManager.Instance;
                                bVar2 = pTVar11.IsBlockedFunctionControl("102002");
                                if (!(bVar2))
                                {
                                    OStack_64 = Promotion.getOfferwallState();
                                    MOBPMGIGFHI = OStack_64.ToString();
                                    UtilityClass.DeviceTestLogger("OfferwallState", MOBPMGIGFHI);
                                    if ((OStack_64) != (OfferwallState.ENABLED))
                                    {
                                        iVar25 = (iVar25) + (1);
                                        continue;
                                    }
                                    GStack_170 = this.HLPNNJFFNAJ[iVar25];
                                    pAVar17 = this.OfferwallAction;
                                    GStack_590 = GStack_170;
                                    IBGOEPGMGBN = GStack_590;
                                    goto LAB_01d018dc;
                                }
                            }
                            GStack_170 = this.HLPNNJFFNAJ[iVar25];
                            pAVar17 = this.OfferwallAction;
                            GStack_690 = GStack_170;
                            IBGOEPGMGBN = GStack_690;
                        }
                    LAB_01d018dc:
                        pUVar6.SetSlot(IBGOEPGMGBN, pAVar17);
                        IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    }
                }
                iVar25 = (iVar25) + (1);
            }
            pGVar19 = this.MPKDIDMOHHJ;
            pGVar4 = pGVar19[1];
            iVar3 = this.EHIIIPEMALC.Count;
            UtilityClass.SetActiveSafe(pGVar4, (0) < (iVar3));
            pGVar19 = this.MPKDIDMOHHJ;
            UtilityClass.SetActiveSafe(pGVar19[3], false);
            iVar25 = 0;
        }
        pUVar27 = this.FECHODPADKK;
        pGVar4 = pUVar27.gameObject;
        iVar3 = this.HPNFGCIODAN.Count;
        UtilityClass.SetActiveSafe(pGVar4, (0) < (iVar3));
        pGVar19 = this.MPKDIDMOHHJ;
        pGVar4 = pGVar19[0];
        iVar3 = this.OJCKCACDEIF.Count;
        UtilityClass.SetActiveSafe(pGVar4, (0) < (iVar3));
        pGVar19 = this.MPKDIDMOHHJ;
        UtilityClass.SetActiveSafe(pGVar19[2], (0) < (IDMNGAEOCBB));
        pGVar4 = this.FIONENKDJNK;
        if ((JAGNGAEKOCK) == (TabType.ItemShop))
        {
            bVar2 = false;
        }
        else
        {
            iVar3 = this.EHIIIPEMALC.Count;
            bVar2 = (iVar3) < (1);
        }
        UtilityClass.SetActiveSafe(pGVar4, bVar2);
        pUVar27 = this.JKGHIHFIJDH;
        pUVar27.onMomentumMove = () =>
        {
            GameObject pGVar1;
            UIProgressBar pUVar2;
            float fVar3;

            pGVar1 = this.NMPCEOIEEKL.gameObject;
            pUVar2 = this.JKGHIHFIJDH.horizontalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (0.01f) <= (fVar3));
            pGVar1 = this.NJGABGOOFFE.gameObject;
            pUVar2 = this.JKGHIHFIJDH.horizontalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (fVar3) < (0.99f));
            return;
        };
        if ((0) < (iVar25))
        {
            pUVar27 = this.FECHODPADKK;
            this_01 = pUVar27.panel;
            fVar29 = this_01.width;
            pUVar20 = this.OJLGAHNIKOG;
            iVar3 = Mathf.FloorToInt((fVar29) / (pUVar20.cellWidth));
            if (((iVar25) == ((iVar3) * (2))) || ((((iVar25) + ((iVar3) * (-(2)))) < (0)) != (Inlined.SBORROW4(iVar25, (iVar3) * (2)))))
            {
                pUVar20.arrangement = UIGrid.Arrangement.Horizontal;
                pUVar20 = this.OJLGAHNIKOG;
            }
            else
            {
                pUVar20.arrangement = UIGrid.Arrangement.Vertical;
                pUVar20 = this.OJLGAHNIKOG;
                iVar3 = 2;
            }
            pUVar20.maxPerLine = iVar3;
        }
        this.StartCoroutine("repositionTable");
        if ((JAGNGAEKOCK) == (TabType.SpecialShop))
        {
            pTVar11 = TableManager.Instance;
            pLVar21 = this.OJCKCACDEIF;
            OMFLOJFMKNO = EDISPLAY_PRODUCT_DISPLAY_TYPE.ShopChargeGold;
        }
        else
        {
            if ((JAGNGAEKOCK) != (TabType.ChargeGoods))
            {
                pUVar22 = this.GKLMGNNOAJC;
                pLVar21 = this.OJCKCACDEIF;
                pUVar22.Init(pLVar21, this.SetBanner, this.LPFHKFMNHPA, this.KGEJMIMPOAH, this.OJNKJAFKLHD, this.ALEBHBHDAJN, true, null, 0);
                pUVar22 = this.GKLMGNNOAJC;
                pUVar22.SetPageMoveAction(UI_Shop__SetTabNormal_b__114_2);
                pUVar22 = this.GKLMGNNOAJC;
                pUVar22.InitCbDisableNewTag(UI_Shop__SetTabNormal_b__114_3);
                iVar3 = this.EHIIIPEMALC.Count;
                if ((iVar3) < (1))
                {
                    pUVar22 = this.KOGOAMGJBFL;
                    pLVar21 = this.EHIIIPEMALC;
                    pUVar22.Init(pLVar21, this.SetBanner, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
                }
                else
                {
                    pTVar11 = TableManager.Instance;
                    pLVar12 = pTVar11.GetSortedDisplayProductList_1(EDISPLAY_PRODUCT_DISPLAY_TYPE.ShopSpecial, this.EHIIIPEMALC);
                    this.DFMBLNCACJH = pLVar12;
                    pUVar22 = this.KOGOAMGJBFL;
                    pUVar22.Init_1(pLVar12, this.SetBanner_DisplayList, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
                }
                pUVar22 = this.KOGOAMGJBFL;
                pUVar22.SetPageMoveAction(UI_Shop__SetTabNormal_b__114_4);
                lVar26 = 4;
                while (true)
                {
                    pUVar23 = this.BFGBKEBNOAC;
                    var uVar28 = (lVar26) - (4);
                    pLVar24 = pUVar23[(lVar26) + (-(4))].onPress;
                    EventDelegate.Set(pLVar24, () =>
                    {
                        this.GKLMGNNOAJC.StopAutoScroll();
                        return;
                    });
                    pUVar23 = this.BFGBKEBNOAC;
                    pLVar24 = pUVar23[(lVar26) + (-(4))].onRelease;
                    EventDelegate.Set(pLVar24, () =>
                    {
                        this.GKLMGNNOAJC.StartAutoScroll();
                        return;
                    });
                    pUVar23 = this.MPFIANKMOOG;
                    if ((pUVar23.Length) <= (uVar28))
                    {
                        break;
                    }
                    pLVar24 = pUVar23[(lVar26) + (-(4))].onPress;
                    EventDelegate.Set(pLVar24, () =>
                    {
                        this.KOGOAMGJBFL.StopAutoScroll();
                        return;
                    });
                    pUVar23 = this.MPFIANKMOOG;
                    pLVar24 = pUVar23[(lVar26) + (-(4))].onRelease;
                    EventDelegate.Set(pLVar24, () =>
                    {
                        this.KOGOAMGJBFL.StartAutoScroll();
                        return;
                    });
                    lVar26 = (lVar26) + (1);
                    if ((lVar26) == (6))
                    {
                        pUVar22 = this.KOGOAMGJBFL;
                        pUVar22.InitCbDisableNewTag(UI_Shop__SetTabNormal_b__114_5);
                        return;
                    }
                }
            }
            pTVar11 = TableManager.Instance;
            pLVar21 = this.OJCKCACDEIF;
            OMFLOJFMKNO = EDISPLAY_PRODUCT_DISPLAY_TYPE.ShopChargeCash;
        }
        pLVar12 = pTVar11.GetSortedDisplayProductList_1(OMFLOJFMKNO, pLVar21);
        this.CHGGKOAFEIA = pLVar12;

        var unaff_x20 = pLVar12;
        var unaff_x21 = GKLMGNNOAJC;
        var unaff_x19 = this;

        // FUN_01d02004, which is a jump to something above
        unaff_x21.Init_1(unaff_x20, this.SetBanner_DisplayListSmall, unaff_x19.LPFHKFMNHPA, unaff_x19.KGEJMIMPOAH, unaff_x19.OJNKJAFKLHD, unaff_x19.ALEBHBHDAJN, true, null, 0);
        pUVar22 = this.GKLMGNNOAJC;
        pUVar22.SetPageMoveAction(UI_Shop__SetTabNormal_b__114_2);
        pUVar22 = this.GKLMGNNOAJC;
        pUVar22.InitCbDisableNewTag(UI_Shop__SetTabNormal_b__114_3);
        iVar3 = this.EHIIIPEMALC.Count;
        if ((iVar3) < (1))
        {
            pUVar22 = this.KOGOAMGJBFL;
            pLVar21 = this.EHIIIPEMALC;
            pUVar22.Init(pLVar21, this.SetBanner, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
        }
        else
        {
            pTVar11 = TableManager.Instance;
            pLVar12 = pTVar11.GetSortedDisplayProductList_1(EDISPLAY_PRODUCT_DISPLAY_TYPE.ShopSpecial, this.EHIIIPEMALC);
            this.DFMBLNCACJH = pLVar12;
            pUVar22 = this.KOGOAMGJBFL;
            pUVar22.Init_1(pLVar12, this.SetBanner_DisplayList, this.DIFGCPKNEEH, this.HJHEJPAHMLK, this.ANALBHNDIBO, this.IKNMEBBDCOM, true, null, 0);
        }
        pUVar22 = this.KOGOAMGJBFL;
        pUVar22.SetPageMoveAction(UI_Shop__SetTabNormal_b__114_4);
        lVar26 = 4;
        while (true)
        {
            pUVar23 = this.BFGBKEBNOAC;
            var uVar28 = (lVar26) - (4);
            pLVar24 = pUVar23[(lVar26) + (-(4))].onPress;
            EventDelegate.Set(pLVar24, () =>
            {
                this.GKLMGNNOAJC.StopAutoScroll();
                return;
            });
            pUVar23 = this.BFGBKEBNOAC;
            pLVar24 = pUVar23[(lVar26) + (-(4))].onRelease;
            EventDelegate.Set(pLVar24, () =>
            {
                this.GKLMGNNOAJC.StartAutoScroll();
                return;
            });
            pUVar23 = this.MPFIANKMOOG;
            if ((pUVar23.Length) <= (uVar28))
            {
                break;
            }
            pLVar24 = pUVar23[(lVar26) + (-(4))].onPress;
            EventDelegate.Set(pLVar24, () =>
            {
                this.KOGOAMGJBFL.StopAutoScroll();
                return;
            });
            pUVar23 = this.MPFIANKMOOG;
            pLVar24 = pUVar23[(lVar26) + (-(4))].onRelease;
            EventDelegate.Set(pLVar24, () =>
            {
                this.KOGOAMGJBFL.StartAutoScroll();
                return;
            });
            lVar26 = (lVar26) + (1);
            if ((lVar26) == (6))
            {
                pUVar22 = this.KOGOAMGJBFL;
                pUVar22.InitCbDisableNewTag(UI_Shop__SetTabNormal_b__114_5);
                return;
            }
        }

        return;
    }

    private void UI_Shop__SetTabNormal_b__114_5()
    {
        int iVar1;
        int iVar2;
        GameInfo this_00;
        int index;
        DisplayProductStr GStack_90;
        DisplayProductStr GStack_70;

        if ((this.EHIIIPEMALC) != (null))
        {
            iVar1 = this.EHIIIPEMALC.Count;
            iVar2 = this.KOGOAMGJBFL.GetCurrentPageIndex();
            if ((iVar2) < (iVar1))
            {
                index = 0;
                while (true)
                {
                    iVar1 = this.KOGOAMGJBFL.GetCurrentPageIndex();
                    if ((iVar1) <= (index))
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
    }

    private void UI_Shop__SetTabNormal_b__114_3()
    {
        int iVar1;
        int iVar2;
        GameInfo this_00;
        int index;
        DisplayProductStr GStack_90;
        DisplayProductStr GStack_70;

        if ((this.OJCKCACDEIF) != (null))
        {
            iVar1 = this.OJCKCACDEIF.Count;
            iVar2 = this.GKLMGNNOAJC.GetCurrentPageIndex();
            if ((iVar2) < (iVar1))
            {
                index = 0;
                while (true)
                {
                    iVar1 = this.GKLMGNNOAJC.GetCurrentPageIndex();
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    this_00 = GameInfo.Instance;
                    GStack_70 = this.CHGGKOAFEIA[index];
                    GStack_90 = GStack_70;
                    this_00.SaveLobbygoodsNewInfo(GStack_90);
                    index = (index) + (1);
                }
            }
        }
        return;
    }

    private void UI_Shop__SetTabNormal_b__114_2(int IOBNKBIHHAE)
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

        this_00 = this.GKLMGNNOAJC.GetScrollList(IOBNKBIHHAE);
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
                        if (((this.CHGGKOAFEIA) != (null)) && IOBNKBIHHAE < CHGGKOAFEIA.Count)
                        {
                            this_01 = GameInfo.Instance;
                            GStack_80 = this.CHGGKOAFEIA[index];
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
    }

    private void UI_Shop__SetTabNormal_b__114_4(int IOBNKBIHHAE)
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
    }

    public IEnumerator repositionTable()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        object pOVar4;
        UI_Shop this_00;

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

    public UI_Shop_NormalSlot GetNormalSlot(int IDMNGAEOCBB)
    {
        Vector3 value;
        int iVar1;
        UI_Shop_NormalSlot pUVar2;
        string value_00;
        Transform pTVar3;
        Vector3 VStack_40;
        int iStack_34;

        iVar1 = this.HLOBHPHCEGP.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            pUVar2 = this.HLOBHPHCEGP[IDMNGAEOCBB];
        }
        else
        {
            pUVar2 = this.FIMPMHMFABK;
            pUVar2 = UI_Shop_NormalSlot.Instantiate<UI_Shop_NormalSlot>(pUVar2);
            var this_00 = pUVar2.gameObject;
            iStack_34 = IDMNGAEOCBB;
            value_00 = UtilityClass.StrFormat("slot_{0}", iStack_34);
            this_00.name = value_00;
            pTVar3 = this.OKGHPFIPMDO.transform;
            pUVar2.Init(pTVar3);
            pTVar3 = pUVar2.transform;
            VStack_40 = new(0.0f, 0.0f, -(300.0f));
            value.z = VStack_40.z;
            value.x = VStack_40.x;
            value.y = VStack_40.y;
            pTVar3.localPosition = value;
            this.HLOBHPHCEGP.Add(pUVar2);
        }
        return pUVar2;
    }

    public UI_Shop_NormalSlot GetThumbSlot(int IDMNGAEOCBB)
    {
        Vector3 value;
        int iVar1;
        UI_Shop_NormalSlot pUVar2;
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
            pUVar2 = UI_Shop_NormalSlot.Instantiate<UI_Shop_NormalSlot>(pUVar2);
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

    public void OfferwallAction(ShopStr IBGOEPGMGBN)
    {
        bool bVar1;
        CommonMessageBox pCVar2;
        TableManager pTVar3;
        string NIALLLEJJJA;

        bVar1 = EditorGameOption.IsValid_HiveModule;
        if (bVar1)
        {
            UtilityClass.DeviceTestLogger("calling showOfferwall", string.Empty);
            Promotion.showOfferwall((ResultAPI NOOCCCJJMLB, PromotionEventType HBPCAJHMOCA) =>
            {
                string MOBPMGIGFHI;
                MOBPMGIGFHI = NOOCCCJJMLB.toString();
                UtilityClass.DeviceTestLogger("showOfferwall", MOBPMGIGFHI);
                return;
            });
            return;
        }
        bVar1 = Application.isEditor;
        if (bVar1)
        {
            pCVar2 = CommonMessageBox.Instance;
            pCVar2.ShowDebug("Editor ì??ì??ì??ë?? Offerwall ê¸°ë?¥ì?´ ë??ì??í??ì§? ì??ì?µë??ë?¤.", "UI í??ì?¤í?¸ ëª©ì ?ì?¼ë¡?ë§? í??ì?©ë?©ë??ë?¤.");
            return;
        }
        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("102002");
        if (!(bVar1))
        {
            return;
        }
        pCVar2 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        pCVar2.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void SetChargeCashView()
    {
        TableManager this_00;
        List<ShopStr> pLVar1;

        this.HMEMPCEPEEK.SetShop(UI_Shop.TabType.ChargeGoods, -(1));
        this_00 = TableManager.Instance;
        pLVar1 = this_00.GetShopDisplayTable(Shop_Type.Normal, Shop_Tab_Tmp.Goods);
        pLVar1 = this.SortShopStrListByOrder(pLVar1);
        this.SetTabNormal(pLVar1, UI_Shop.TabType.ChargeGoods);
        return;
    }

    public void SetChargeGoldView()
    {
        TableManager this_00;
        List<ShopStr> pLVar1;

        this.HMEMPCEPEEK.SetShop(UI_Shop.TabType.SpecialShop, -(1));
        this_00 = TableManager.Instance;
        pLVar1 = this_00.GetShopDisplayTable(Shop_Type.Normal, Shop_Tab_Tmp.Special);
        pLVar1 = this.SortShopStrListByOrder(pLVar1);
        this.SetTabNormal(pLVar1, UI_Shop.TabType.SpecialShop);
        return;
    }

    public void SetMagicShopView()
    {
        this.SendMagicShopInfo(() =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.MCPOFOHCOBH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this.HMEMPCEPEEK.SetShop(UI_Shop.TabType.MagicShop, -(1));
            this.SetTabMagical();
            return;
        }, false);
        return;
    }

    public void SetSpecialView()
    {
        TableManager this_00;
        List<ShopStr> pLVar1;

        this.HMEMPCEPEEK.SetShop(UI_Shop.TabType.SupportShop, -(1));
        this_00 = TableManager.Instance;
        pLVar1 = this_00.GetShopDisplayTable(Shop_Type.Normal, Shop_Tab_Tmp.Support);
        pLVar1 = this.SortShopStrListByOrder(pLVar1);
        this.SetTabNormal(pLVar1, UI_Shop.TabType.SupportShop);
        return;
    }

    public void RepositionTable()
    {
        bool bVar1;
        int iVar2;
        GameObject pGVar4;
        UIScrollView this_00;
        UIGrid pUVar5;
        BottomTab[] pUVar6;
        UIToggle this_01;
        GameObject[] pGVar7;

        pUVar5 = this.OJLGAHNIKOG;
        pUVar5.Reposition();
        pUVar5 = this.OKGHPFIPMDO;
        pUVar5.Reposition();
        if ((this.HLMHFHACKGG) != (false))
        {
            this.HLMHFHACKGG = false;
            return;
        }
        this.FECHODPADKK.ResetPosition();
        this.JKGHIHFIJDH.ResetPosition();
        pUVar6 = this.NAFGHJGGJHE;
        this_01 = pUVar6[0].mTg;
        bVar1 = this_01.value;
        if (bVar1)
        {
            pGVar4 = this.DCKPPFILHCM.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = this.BNDPEEIMPAH.gameObject;
            iVar2 = this.HPNFGCIODAN.Count;
            if ((iVar2) < (1))
            {
                bVar1 = false;
                UtilityClass.SetActiveSafe(pGVar4, bVar1);
                return;
            }
            this_00 = this.FECHODPADKK;
        }
        else
        {
            pGVar4 = this.NMPCEOIEEKL.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = this.NJGABGOOFFE.gameObject;
            pGVar7 = this.MPKDIDMOHHJ;
            bVar1 = pGVar7[2].activeSelf;
            if (!(bVar1))
            {
                bVar1 = false;
                UtilityClass.SetActiveSafe(pGVar4, bVar1);
                return;
            }
            this_00 = this.JKGHIHFIJDH;
        }
        bVar1 = this_00.IsShouldMove();
        UtilityClass.SetActiveSafe(pGVar4, bVar1);
        return;
    }

    public void BuyAction(ShopStr IBGOEPGMGBN)
    {
        UI_Shop_Purchase_Popup.Type OMFLOJFMKNO;
        double dVar2;
        UIManager pUVar4;
        UI_Shop this_01;
        UserInfo this_03;
        UI_Shop_Purchase_Popup this_04;
        CommonMessageBox pCVar5;
        TableManager pTVar6;
        string pSVar7;
        string AHFAENKFOJE;
        string AACDGMKJPIM;
        ShopStr GStack_258;
        ShopObj aGStack_158;
        TimeSpan TStack_58;

        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetCurrentMainUI() as UI_Shop;
        var shopUI = this_01;
        if (((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.NewSale) || ((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.New))
        {
            this_01.RefreshCurrentBottomTabBadge();
        }
        if (((IBGOEPGMGBN.mPriceId) != (0)) || this.CanIPurchaseInappItems)
        {
            this_03 = UserInfo.Instance;
            aGStack_158 = this_03.GetShopObj(IBGOEPGMGBN.mId);
            if (((IBGOEPGMGBN.mRepeatPurchaseLimit) == (0)) || ((aGStack_158.mPurchaseCount) < (IBGOEPGMGBN.mRepeatPurchaseCount)))
            {
                pUVar4 = UIManager.Instance;
                this_04 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup) as UI_Shop_Purchase_Popup;
                OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type) IBGOEPGMGBN.mDetailPopup;
                var aGStack_158_00 = IBGOEPGMGBN;
                GStack_258 = aGStack_158_00;
                this_04.Init(OMFLOJFMKNO, GStack_258, () =>
                {
                    UIUtilityClass.UnlockScreen();
                    this.HLMHFHACKGG = true;
                    shopUI.Refresh();
                    return;
                });
            }
            else
            {
                if ((0) < (aGStack_158.mRefreshTime))
                {
                    TStack_58 = ServerTimeInfo.TempGetRemainTimeSpan(aGStack_158.mRefreshTime);
                    dVar2 = Inlined.FUN_00fafc54(TStack_58);
                    pCVar5 = CommonMessageBox.Instance;
                    pTVar6 = TableManager.Instance;
                    pSVar7 = pTVar6.GetDescription("shop0061");
                    var pMVar8 = UtilityClass.StrFormat(pSVar7, Mathf.CeilToInt((float)dVar2));
                    pCVar5.ShowOk(pMVar8, string.Empty, string.Empty, null);
                }
                shopUI.SetShopModelSoldOut();
            }
        }
        else
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("shop0052");
            AACDGMKJPIM = String.Empty;
            pTVar6 = TableManager.Instance;
            AHFAENKFOJE = pTVar6.GetDescription("common0003");
            pCVar5.ShowOk(pSVar7, AACDGMKJPIM, AHFAENKFOJE, null);
        }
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
        GameInfo this_05;
        GameObject BGPFPBHEKJL;
        UIAtlas LNENGBAHBKI;
        string pSVar15;
        string pSVar16;
        DateTime d2;
        List<InnerPackageDataStr> this_08;
        int iVar19;
        TimeSpan t1;
        double dVar20;
        PackageStr GVar21;
        
        this_01 = KPABBBGBLAP.transform;
        this_02 = UserInfo.Instance;
        var pSStack_2a0 = GPAENHMKAJL;
        var GStack_280 = this_02.GetShopObj_1(pSStack_2a0);
        pTVar10 = TableManager.Instance;
        iVar5 = GPAENHMKAJL.mShopIdList[0];
        var auStack_3a0 = pTVar10.GetShopTable(iVar5);
        JCCKOJJLIHL = auStack_3a0.mPackageId;
        iVar2 = auStack_3a0.mDisplayCondition;
        iVar1 = auStack_3a0.mId;
        iVar5 = (int)auStack_3a0.mShopType;
        iVar19 = (auStack_3a0.mRepeatPurchaseCount) - (GStack_280.mPurchaseCount);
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
        this_05 = GameInfo.Instance;
        var GStack_3c0 = GPAENHMKAJL;
        bVar3 = this_05.CheckLobbyShopNewBanner(GStack_3c0);
        BIFDAKIOPEM.SetNaviNewTag(IDMNGAEOCBB, bVar3);
        pTVar11 = this_01.Find("Group_New");
        bVar4 = pTVar11 != null;
        if (bVar4)
        {
            pTVar11 = this_01.Find("Group_New");
            BGPFPBHEKJL = pTVar11.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar3);
        }
        pTVar10 = TableManager.Instance;
        var auStack_3a0_00 = pTVar10.GetPackageRscTable(auStack_3a0.mPackageRsc);
        var auStack_228 = auStack_3a0_00;
        pTVar10 = TableManager.Instance;
        iVar6 = Inlined.FUN_01b27354(auStack_228);
        var auStack_260 = pTVar10.GetCommonRscInfo(iVar6);
        pSVar15 = auStack_260.mRsc1_Sprite;
        pSVar16 = auStack_260.mRsc1;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar16);
        this_03.atlas = LNENGBAHBKI;
        this_03.spriteName = pSVar15;
        pSVar15 = this_03.spriteName;
        pSVar16 = string.Concat("commonRscTb.mRsc1=", pSVar16, " / spBanner.spriteName=", pSVar15);
        LogClass.DebugLog(pSVar16, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        if (((auStack_3a0.mRepeatPurchaseLimit) == (0)) || (((iVar19) != (0)) && ((GStack_280.mPurchaseCount) <= (auStack_3a0.mRepeatPurchaseCount))))
        {
            pTVar10 = TableManager.Instance;
            pSVar16 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", auStack_3a0.mRepeatPurchaseLimit);
            pSVar16 = pTVar10.GetDescription(pSVar16);
            bVar3 = string.IsNullOrEmpty(pSVar16);
            UtilityClass.SetActiveSafe(pGVar12, !bVar3);
            bVar3 = string.IsNullOrEmpty(pSVar16);
            if (!(bVar3))
            {
                if ((iVar19) < (0))
                {
                    iVar19 = auStack_3a0.mRepeatPurchaseCount;
                }
                pSVar16 = UtilityClass.StrFormat_1(pSVar16, auStack_3a0.mRepeatPurchaseCount, iVar19);
            } 
            else
            {
                pSVar16 = string.Empty;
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
                var TStack_230 = ServerTimeInfo.TempGetRemainTimeSpan(GStack_280.mRefreshTime);
                dVar20 = Inlined.FUN_00fafc54(TStack_230);
                pTVar10 = TableManager.Instance;
                pSVar16 = pTVar10.GetDescription("common0025");
                iVar6 = Mathf.CeilToInt((float)dVar20);
                pSVar16 = UtilityClass.StrFormat(pSVar16, iVar6);
            }
        }
        this_04.text = pSVar16;
        var obj = new int[3];
        if ((iVar2) < (1))
        {
            bVar3 = auStack_3a0.mDisplayEndTime.Equals(string.Empty);
            if (bVar3)
            {
                pOVar13 = goTimeLimit;
                UtilityClass.SetActiveSafe(pOVar13, false);
                goto joined_r0x01d081ac;
            }
            pSVar16 = auStack_3a0.mDisplayEndTime.Substring(0, 4);
            iVar6 = int.Parse(pSVar16);
            pSVar16 = auStack_3a0.mDisplayEndTime.Substring(4, 2);
            iVar8 = int.Parse(pSVar16);
            pSVar16 = auStack_3a0.mDisplayEndTime.Substring(6, 2);
            uVar9 = int.Parse(pSVar16);
            DateTime auStack_3a0_01 = new();
            Inlined.FUN_013a39e8(ref auStack_3a0_01, iVar6, iVar8, 0);
            d2 = ServerTimeInfo.TempGetServerTime();
            var TStack_240 = auStack_3a0_01 - d2;
            var uVar7 = Inlined.FUN_00fafb4c(TStack_240);
            obj[0] = uVar7;
            uVar7 = Inlined.FUN_00fafb78(TStack_240);
            obj[1] = uVar7;
            uVar7 = Inlined.FUN_00fafbc0(TStack_240);
            obj[2] = uVar7;
            t1 = TStack_240;
            bVar3 = t1 < TimeSpan.Zero;
            if (bVar3)
            {
                var BGPFPBHEKJL_00 = goTimeLimit;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                goto joined_r0x01d081ac;
            }
        }
        else if (GStack_280.mId == iVar1)
        {
            var TStack_238 = ServerTimeInfo.TempGetRemainTimeSpan(GStack_280.mDisplayEndtime);
            var uVar7 = Inlined.FUN_00fafb4c(TStack_238);
            obj[0] = uVar7;
            uVar7 = Inlined.FUN_00fafb78(TStack_238);
            obj[1] = uVar7;
            uVar7 = Inlined.FUN_00fafbc0(TStack_238);
            obj[2] = uVar7;
            t1 = TStack_238;
            bVar3 = t1 < TimeSpan.Zero;
            if (bVar3)
            {
                var BGPFPBHEKJL_00 = goTimeLimit;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                goto joined_r0x01d081ac;
            }
        }
        UI_Shop_c_DisplayClass123_0__SetBanner_DisplayList_b__0(obj, goTimeLimit, lbTimeLimit);
    joined_r0x01d081ac:
        pTVar11 = this_01.Find("item_default");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        pTVar11 = this_01.Find("item_fourGroup");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        pTVar11 = this_01.Find("item_legendEquipSet");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        pTVar11 = this_01.Find("item_legendRelicSet");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        pTVar11 = this_01.Find("Item_Direction");
        pGVar12 = pTVar11.gameObject;
        pGVar12.SetActive(false);
        iVar19 = 0;
        do
        {
            iVar6 = this_01.childCount;
            if ((iVar6) <= (iVar19))
            {
                switch (GPAENHMKAJL.mBannerType)
                {
                    case 0:
                        pTVar10 = TableManager.Instance;
                        GVar21 = pTVar10.GetPackageTable(JCCKOJJLIHL);
                        this_08 = GVar21.mRewards;
                        if ((((this_08) == (null)) || this_08.Count < 1 || this_08[0].mFormType == 0))
                        {
                            var GStack_500 = GPAENHMKAJL;
                            var auStack_600 = auStack_3a0;
                            this.SetDefaultBanner(this_01, GStack_500, auStack_600);
                        }
                        else
                        {
                            var GStack_3e0 = GPAENHMKAJL;
                            var auStack_4e0 = auStack_3a0;
                            this.SetProductByTable(this_01, GStack_3e0, auStack_4e0, this_08);
                        }
                        break;
                    case 1:
                        var GStack_620 = GPAENHMKAJL;
                        this.SetFourGroupBanner(this_01, GStack_620, new());
                        break;
                    case 2:
                        var GStack_640 = GPAENHMKAJL;
                        var auStack_740 = auStack_3a0;
                        this.SetLegenEquipBanner(this_01, GStack_640, auStack_740);
                        break;
                    case 3:
                        var GStack_760 = GPAENHMKAJL;
                        var auStack_860 = auStack_3a0;
                        this.SetLegendRelicBanner(this_01, GStack_760, auStack_860);
                        break;
                    case 4:
                        var GStack_880 = GPAENHMKAJL;
                        var auStack_980 = auStack_3a0;
                        this.SetDirectionBanner(this_01, GStack_880, auStack_980);
                        break;
                }
                return;
            }
            pSVar16 = string.Format("Group_Form{0}", iVar19);
            pTVar11 = this_01.Find(pSVar16);
            bVar3 = pTVar11 != null;
            if (bVar3)
            {
                pTVar11 = this_01.Find(pSVar16);
                pGVar12 = pTVar11.gameObject;
                UtilityClass.SetActiveSafe(pGVar12, false);
            }
            iVar19 = (iVar19) + (1);
        } while (true);
    }

    private void UI_Shop_c_DisplayClass123_0__SetBanner_DisplayList_b__0(int[] OGFHHMALCKM, GameObject goTimeLimit, UILabel lbTimeLimit)
    {
        bool bVar1;
        TableManager pTVar3;
        string pSVar4;
        string pSVar8;
        UILabel this_00;
        GameObject BGPFPBHEKJL;
        int uVar9;
        int iStack_64;

        pSVar8 = string.Empty;
        var plVar2 = new String[3];
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0043");
        plVar2[0] = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0044");
        plVar2[1] = pSVar4;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0045");
        plVar2[2] = pSVar4;
        uVar9 = 0;
        while (true)
        {
            if ((plVar2.Length) <= (uVar9))
            {
                break;
            }
            if ((0) < (OGFHHMALCKM[uVar9]))
            {
                iStack_64 = OGFHHMALCKM[uVar9];
                pSVar8 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar8, iStack_64, plVar2[uVar9]);
            }
            uVar9 = (uVar9) + (1);
        }
        var uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[0], 0);
        if (uVar7)
        {
            uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[1], 0);
            if (uVar7)
            {
                uVar7 = Inlined.FUN_024e61bc(OGFHHMALCKM[2], 0);
                if (uVar7)
                {
                    pTVar3 = TableManager.Instance;
                    pSVar8 = pTVar3.GetDescription("game_option_097");
                    pSVar8 = UtilityClass.StrFormat(" {0}", pSVar8);
                }
            }
        }
        BGPFPBHEKJL = goTimeLimit;
        bVar1 = string.IsNullOrEmpty(pSVar8);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, !bVar1);
        this_00 = lbTimeLimit;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("shop0016");
        pSVar8 = UtilityClass.StrFormat_1("{0}{1}", pSVar4, pSVar8);
        this_00.text = pSVar8;
        return;
    }

    public void SetBanner(UI_Shop_Banner BIFDAKIOPEM, GameObject KPABBBGBLAP, ShopStr FFMDEOBDBOE)
    {
        UtilityClass.SetActiveSafe(KPABBBGBLAP, false);
        return;
    }

    public void SetBanner_DisplayListSmall(UI_Shop_Banner BIFDAKIOPEM, GameObject KPABBBGBLAP, DisplayProductStr GPAENHMKAJL, int IDMNGAEOCBB)
    {
        bool bVar4;
        bool bVar5;
        int iVar6;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        Transform pTVar12;
        UserInfo this_01;
        TableManager pTVar13;
        UISprite this_02;
        Transform pTVar14;
        GameObject pGVar15;
        UILabel pUVar16;
        GameInfo this_03;
        GameObject BGPFPBHEKJL;
        UIAtlas LNENGBAHBKI;
        string pSVar22;
        DateTime d2;
        Transform pTVar24;
        Transform this_06;
        string pSVar25;
        UIButton this_07;
        string pSVar26;
        string KJBEPNIOLDN;
        string pSVar27;
        TimeSpan t1;
        List<EventDelegate> pLVar31;
        string LNENGBAHBKI_00;
        double dVar32;
        
        var self = BIFDAKIOPEM;
        pTVar12 = KPABBBGBLAP.transform;
        this_01 = UserInfo.Instance;
        var pSStack_1a0 = GPAENHMKAJL;
        var GStack_180 = this_01.GetShopObj_1(pSStack_1a0);
        var shopObj = GStack_180;
        pTVar13 = TableManager.Instance;
        iVar6 = GPAENHMKAJL.mShopIdList[0];
        var auStack_2a0 = pTVar13.GetShopTable(iVar6);
        var pOVar1 = auStack_2a0;
        var shopStr = pOVar1;
        if ((shopStr.mRepeatPurchaseLimit) == (0))
        {
            bVar4 = true;
        }
        else
        {
            bVar4 = shopObj.mPurchaseCount < shopStr.mRepeatPurchaseCount;
        }
        var isAvailPurchase = bVar4;
        this_02 = pTVar12.GetComponent<UISprite>();
        pTVar14 = pTVar12.Find("Purchasing_Limit");
        pGVar15 = pTVar14.gameObject;
        pUVar16 = pGVar15.GetComponentInChildren<UILabel>();
        pTVar14 = pTVar12.Find("Time_Limit");
        var pOVar17 = pTVar14.gameObject;
        var goTimeLimit = pOVar17;
        var pMVar18 = pOVar17.GetComponentInChildren<UILabel>();
        var lbTimeLimit = pMVar18;
        var pUVar19 = pTVar12.GetComponent<UIEventTrigger>();
        pLVar31 = pUVar19.onPress;
        EventDelegate.Set(pLVar31, () =>
        {
            self.StopAutoScroll();
            return;
        });
        pLVar31 = pUVar19.onRelease;
        EventDelegate.Set(pLVar31, () =>
        {
            self.StartAutoScroll();
            return;
        });
        pTVar14 = pTVar12.Find("Group_New/Img_New");
        UIUtilityClass.SetTextImageSprite_1(pTVar14);
        this_03 = GameInfo.Instance;
        var pMStack_2c0 = GPAENHMKAJL;
        bVar4 = this_03.CheckLobbyShopNewBanner(pMStack_2c0);
        var pOVar17_00 = self;
        pOVar17_00.SetNaviNewTag(IDMNGAEOCBB, bVar4);
        pTVar14 = pTVar12.Find("Group_New");
        bVar5 = pTVar14 != null;
        if (bVar5)
        {
            pTVar14 = pTVar12.Find("Group_New");
            BGPFPBHEKJL = pTVar14.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar4);
        }
        var ppMVar2 = shopStr.mPackageRsc2;
        if (shopStr.mProductSize != Shop_Product_Size.Big)
        {
            ppMVar2 = shopStr.mPackageRsc;
        }
        iVar6 = ppMVar2;
        pTVar13 = TableManager.Instance;
        var auStack_2a0_00 = pTVar13.GetPackageRscTable(iVar6);
        var auStack_128 = auStack_2a0_00;
        pTVar13 = TableManager.Instance;
        iVar6 = Inlined.FUN_01b27354(auStack_128);
        var auStack_160 = pTVar13.GetCommonRscInfo(iVar6);
        pSVar25 = auStack_160.mRsc1_Sprite;
        pSVar22 = auStack_160.mRsc1;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar22);
        this_02.atlas = LNENGBAHBKI;
        this_02.spriteName = pSVar25;
        if (isAvailPurchase == false)
        {
            var pMVar30 = shopObj.mRefreshTime;
            if (((pMVar30) == (0)) || ((0) < shopStr.mDailyPackageId))
            {
                pTVar13 = TableManager.Instance;
                pSVar22 = pTVar13.GetDescription("shop0026");
            }
            else
            {
                var TStack_68 = ServerTimeInfo.TempGetRemainTimeSpan(pMVar30);
                dVar32 = Inlined.FUN_00fafc54(TStack_68);
                pTVar13 = TableManager.Instance;
                pSVar22 = pTVar13.GetDescription("common0025");
                iVar6 = Mathf.CeilToInt((float)dVar32);
                pSVar22 = UtilityClass.StrFormat(pSVar22, iVar6);
            }
        }
        else
        {
            if (shopStr.mRepeatPurchaseLimit == (6))
            {
                pTVar13 = TableManager.Instance;
                iVar10 = shopStr.mRepeatPurchaseLimit + 3;
            }
            else
            {
                pTVar13 = TableManager.Instance;
                iVar10 = shopStr.mRepeatPurchaseLimit;
            }
            pSVar22 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iVar10);
            pSVar22 = pTVar13.GetDescription(pSVar22);
            bVar4 = string.IsNullOrEmpty(pSVar22);
            UtilityClass.SetActiveSafe(pGVar15, !bVar4);
            bVar4 = string.IsNullOrEmpty(pSVar22);
            if (!(bVar4))
            {
                iVar10 = shopStr.mRepeatPurchaseCount;
                iVar11 = iVar10;
                if (shopObj.mId == (pOVar1.mId))
                {
                    iVar11 = (iVar10) - shopObj.mPurchaseCount;
                }
                pSVar22 = UtilityClass.StrFormat_1(pSVar22, iVar10, iVar11);
            }
            else
            {
                pSVar22 = string.Empty;
            }
        }
        pUVar16.text = pSVar22;
        var obj = new int[3];
        if ((shopStr.mDisplayCondition) < (1))
        {
            bVar4 = shopStr.mDisplayEndTime.Equals(String.Empty);
            if (!(bVar4))
            {
                pSVar22 = shopStr.mDisplayEndTime;
                pSVar26 = pSVar22.Substring(0, 4);
                iVar6 = int.Parse(pSVar26);
                pSVar26 = pSVar22.Substring(4, 2);
                iVar8 = int.Parse(pSVar26);
                pSVar22 = pSVar22.Substring(6, 2);
                iVar9 = int.Parse(pSVar22);
                DateTime auStack_2a0_01 = new();
                Inlined.FUN_013a39e8(ref auStack_2a0_01, iVar6, iVar8, iVar9);
                d2 = ServerTimeInfo.TempGetServerTime();
                var TStack_138 = auStack_2a0_01 - d2;
                var uVar7 = Inlined.FUN_00fafb4c(TStack_138);
                obj[0] = uVar7;
                uVar7 = Inlined.FUN_00fafb78(TStack_138);
                obj[1] = uVar7;
                uVar7 = Inlined.FUN_00fafbc0(TStack_138);
                obj[2] = uVar7;
                t1 = TStack_138;
                bVar4 = t1 < TimeSpan.Zero;
                if (bVar4)
                {
                    var BGPFPBHEKJL_00 = goTimeLimit;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                    goto joined_r0x01d061c8;
                }
            }
            else
            {
                if (isAvailPurchase == false)
                {
                    if ((0) < shopStr.mDailyPackageId)
                    {
                        pOVar17 = goTimeLimit;
                        UtilityClass.SetActiveSafe(pOVar17, true);
                        pTVar13 = TableManager.Instance;
                        pSVar22 = pTVar13.GetDescription("common0043");
                        pTVar13 = TableManager.Instance;
                        pSVar26 = pTVar13.GetDescription("common0044");
                        pTVar13 = TableManager.Instance;
                        KJBEPNIOLDN = pTVar13.GetDescription("common0045");
                        pTVar13 = TableManager.Instance;
                        pSVar27 = pTVar13.GetDescription("game_option_097");
                        var pMVar30 = shopObj.mRefreshTime;
                        var TStack_140 = ServerTimeInfo.GetRemainTime(pMVar30);
                        LNENGBAHBKI_00 = String.Empty;
                        iVar10 = Inlined.FUN_00fafb4c(TStack_140);
                        iVar11 = Inlined.FUN_00fafb4c(TStack_140);
                        if ((iVar10) < (1))
                        {
                            if (((iVar11) < (1)) && 0 < Inlined.FUN_00fafb78(TStack_140))
                            {
                                var uVar7 = Inlined.FUN_00fafb78(TStack_140);
                                iVar6 = Inlined.FUN_00fafbc0(TStack_140);
                                LNENGBAHBKI_00 = UtilityClass.StrFormat_3("{0}{1} {2}{3}", uVar7, pSVar26, iVar6, KJBEPNIOLDN);
                            }
                            else
                            {
                                iVar10 = Inlined.FUN_00fafb4c(TStack_140);
                                if (((iVar10) < (1)) && Inlined.FUN_00fafb78(TStack_140) < 1)
                                {
                                    var uVar7 = Inlined.FUN_00fafbc0(TStack_140);
                                    LNENGBAHBKI_00 = UtilityClass.StrFormat_1("{0}{1}", uVar7, KJBEPNIOLDN);
                                }
                                else
                                {
                                    iVar10 = Inlined.FUN_00fafb4c(TStack_140);
                                    if ((((iVar10) < (1)) && Inlined.FUN_00fafb78(TStack_140) < 1 && Inlined.FUN_00fafbc0(TStack_140) < 1))
                                    {
                                        LNENGBAHBKI_00 = pSVar27;
                                    }
                                }
                            }
                        }
                        else
                        {
                            iVar6 = Inlined.FUN_00fafb78(TStack_140);
                            LNENGBAHBKI_00 = UtilityClass.StrFormat_5("{0}{1} {2}{3} {4}{5} ", iVar11, pSVar22, iVar6, pSVar26, Inlined.FUN_00fafbc0(TStack_140), KJBEPNIOLDN);
                        }
                        lbTimeLimit.text = LNENGBAHBKI_00;
                    }
                }
                else
                {
                    pOVar17 = goTimeLimit;
                    UtilityClass.SetActiveSafe(pOVar17, false);
                }
            }
        }
        else
        {
            if (shopObj.mId == (pOVar1.mId))
            {
                var pMVar30 = shopObj.mDisplayEndtime;
                var TStack_130 = ServerTimeInfo.TempGetRemainTimeSpan(pMVar30);
                var uVar7 = Inlined.FUN_00fafb4c(TStack_130);
                obj[0] = uVar7;
                uVar7 = Inlined.FUN_00fafb78(TStack_130);
                obj[1] = uVar7;
                uVar7 = Inlined.FUN_00fafbc0(TStack_130);
                obj[2] = uVar7;
                t1 = TStack_130;
                bVar4 = t1 < TimeSpan.Zero;
                if (bVar4)
                {
                    var BGPFPBHEKJL_00 = goTimeLimit;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, false);
                    goto joined_r0x01d061c8;
                }
            }
            UI_Shop_c_DisplayClass122_0__SetBanner_DisplayListSmall_b__2(obj, goTimeLimit, lbTimeLimit, isAvailPurchase, shopObj, shopStr);
        }
    joined_r0x01d061c8:
        pTVar14 = pTVar12.Find("Price_Left");
        pTVar24 = pTVar12.Find("Price_Mid");
        this_06 = pTVar12.Find("Price_Right");
        bVar4 = pTVar14 != null;
        if (bVar4)
        {
            pGVar15 = pTVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar15, false);
        }
        bVar4 = pTVar24 != null;
        if (bVar4)
        {
            pGVar15 = pTVar24.gameObject;
            UtilityClass.SetActiveSafe(pGVar15, false);
        }
        bVar4 = this_06 != null;
        if (bVar4)
        {
            pGVar15 = this_06.gameObject;
            UtilityClass.SetActiveSafe(pGVar15, false);
        }
        bVar4 = pTVar14 != null;
        if (bVar4)
        {
            bVar4 = pTVar24 != null;
            if (bVar4)
            {
                bVar4 = this_06 != null;
                if (bVar4)
                {
                    iVar10 = shopStr.mPricePos;
                    if ((iVar10) == (3))
                    {
                        pGVar15 = this_06.gameObject;
                        UtilityClass.SetActiveSafe(pGVar15, true);
                        pTVar14 = this_06.Find("Label_Cost");
                        pUVar16 = pTVar14.GetComponent<UILabel>();
                        pSVar22 = Inlined.FUN_01b280a4(pOVar1);
                        pSVar25 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
                        pSVar22 = HiveV4Info.GetShopDisplayPrice(pSVar22, pSVar25);
                        pUVar16.text = pSVar22;
                        pTVar14 = this_06.Find("Label_Buy");
                        pUVar16 = pTVar14.GetComponent<UILabel>();
                        pTVar13 = TableManager.Instance;
                        pSVar22 = pTVar13.GetDescription("shop0046");
                        pUVar16.text = pSVar22;
                        pTVar14 = this_06.Find("Label_Cost");
                        var pUVar19_00 = pTVar14.GetComponent<UIButton>();
                        pLVar31 = pUVar19_00.onClick;
                        EventDelegate.Set(pLVar31, () =>
                        {
                            ShopStr GStack_220;

                            var auStack_120 = shopStr;
                            GStack_220 = auStack_120;
                            this.BuyAction(GStack_220);
                            return;
                        });
                    }
                    else if (iVar10 == 2)
                    {
                        pGVar15 = pTVar24.gameObject;
                        UtilityClass.SetActiveSafe(pGVar15, true);
                        pTVar14 = pTVar24.Find("Label_Cost");
                        pUVar16 = pTVar14.GetComponent<UILabel>();
                        pSVar22 = Inlined.FUN_01b280a4(pOVar1);
                        pSVar25 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
                        pSVar22 = HiveV4Info.GetShopDisplayPrice(pSVar22, pSVar25);
                        pUVar16.text = pSVar22;
                        pTVar14 = pTVar24.Find("Label_Buy");
                        pUVar16 = pTVar14.GetComponent<UILabel>();
                        pTVar13 = TableManager.Instance;
                        pSVar22 = pTVar13.GetDescription("shop0046");
                        pUVar16.text = pSVar22;
                        pTVar14 = pTVar24.Find("Label_Cost");
                        var pUVar19_00 = pTVar14.GetComponent<UIButton>();
                        pLVar31 = pUVar19_00.onClick;
                        EventDelegate.Set(pLVar31, () =>
                        {
                            ShopStr GStack_220;

                            var auStack_120 = shopStr;
                            GStack_220 = auStack_120;
                            this.BuyAction(GStack_220);
                            return;
                        });
                    }
                    else
                    {
                        if ((iVar10) != (1))
                        {
                            goto joined_r0x01d073d0;
                        }
                        pGVar15 = pTVar14.gameObject;
                        UtilityClass.SetActiveSafe(pGVar15, true);
                        pTVar24 = pTVar14.Find("Label_Cost");
                        pUVar16 = pTVar24.GetComponent<UILabel>();
                        pSVar22 = Inlined.FUN_01b280a4(pOVar1);
                        pSVar25 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
                        pSVar22 = HiveV4Info.GetShopDisplayPrice(pSVar22, pSVar25);
                        pUVar16.text = pSVar22;
                        pTVar24 = pTVar14.Find("Label_Buy");
                        pUVar16 = pTVar24.GetComponent<UILabel>();
                        pTVar13 = TableManager.Instance;
                        pSVar22 = pTVar13.GetDescription("shop0046");
                        pUVar16.text = pSVar22;
                        pTVar14 = pTVar14.Find("Label_Cost");
                        var pUVar19_00 = pTVar14.GetComponent<UIButton>();
                        pLVar31 = pUVar19_00.onClick;
                        EventDelegate.Set(pLVar31, () =>
                        {
                            ShopStr GStack_220;

                            var auStack_120 = shopStr;
                            GStack_220 = auStack_120;
                            this.BuyAction(GStack_220);
                            return;
                        });
                    }
                    goto joined_r0x01d073d0;
                }
            }
        }
        this_07 = pTVar12.GetComponent<UIButton>();
        pLVar31 = this_07.onClick;
        EventDelegate.Set(pLVar31, () =>
        {
            ShopStr GStack_220;

            var auStack_120 = shopStr;
            GStack_220 = auStack_120;
            this.BuyAction(GStack_220);
            return;
        });
        this_07.normalSprite = pSVar25;
        this_07.pressedSprite = pSVar25;
        this_07.disabledSprite = pSVar25;
        this_07.hoverSprite = pSVar25;
    joined_r0x01d073d0:
        pTVar12 = pTVar12.Find("Item_Price");
        pTVar14 = pTVar12.Find("Label");
        pUVar16 = pTVar14.GetComponent<UILabel>();
        pSVar22 = Inlined.FUN_01b280a4(pOVar1);
        pSVar25 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
        pSVar22 = HiveV4Info.GetShopDisplayPrice(pSVar22, pSVar25);
        if ((pUVar16) != (null))
        {
            pUVar16.text = pSVar22;
            pGVar15 = pTVar12.gameObject;
            if ((pGVar15) != (null))
            {
                pGVar15.SetActive(true);
                return;
            }
        }
    }

    private void UI_Shop_c_DisplayClass122_0__SetBanner_DisplayListSmall_b__2(int[] OGFHHMALCKM, GameObject goTimeLimit, UILabel lbTimeLimit, bool isAvailPurchase, ShopObj shopObj, ShopStr shopStr)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar5;
        string pSVar6;
        string pSVar10;
        string LNENGBAHBKI;
        string KJBEPNIOLDN;
        string pSVar11;
        UILabel this_00;
        GameObject pGVar14;
        long AFAOHJBKCCM;
        int uVar15;
        int iStack_6c;
        TimeSpan TStack_68;

        pSVar10 = string.Empty;
        var plVar4 = new String[3];
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0043");
        plVar4[0] = pSVar6;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0044");
        plVar4[1] = pSVar6;
        pTVar5 = TableManager.Instance;
        if ((pTVar5) != (null))
        {
            pSVar6 = pTVar5.GetDescription("common0045");
            plVar4[2] = pSVar6;
            uVar15 = 0;
            while (true)
            {
                if (plVar4.Length <= (uVar15))
                {
                    break;
                }
                if ((0) < (OGFHHMALCKM[uVar15]))
                {
                    iStack_6c = OGFHHMALCKM[uVar15];
                    pSVar10 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar10, iStack_6c, plVar4[uVar15]);
                }
                uVar15 = (uVar15) + (1);
            }
            var uVar9 = Inlined.FUN_024e61bc(OGFHHMALCKM[0], 0);
            if (uVar9)
            {
                uVar9 = Inlined.FUN_024e61bc(OGFHHMALCKM[1], 0);
                if (uVar9)
                {
                    uVar9 = Inlined.FUN_024e61bc(OGFHHMALCKM[2], 0);
                    if (uVar9)
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar10 = pTVar5.GetDescription("game_option_097");
                        pSVar10 = UtilityClass.StrFormat(" {0}", pSVar10);
                    }
                }
            }
            if ((isAvailPurchase) == (false))
            {
                if ((shopObj.mRefreshTime) < (1))
                {
                    return;
                }
                if ((shopStr.mDailyPackageId) < (1))
                {
                    return;
                }
                pGVar14 = goTimeLimit;
                UtilityClass.SetActiveSafe(pGVar14, true);
                pTVar5 = TableManager.Instance;
                pSVar10 = pTVar5.GetDescription("common0043");
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("common0044");
                pTVar5 = TableManager.Instance;
                KJBEPNIOLDN = pTVar5.GetDescription("common0045");
                pTVar5 = TableManager.Instance;
                pSVar11 = pTVar5.GetDescription("game_option_097");
                AFAOHJBKCCM = shopObj.mRefreshTime;
                TStack_68 = ServerTimeInfo.GetRemainTime(AFAOHJBKCCM);
                LNENGBAHBKI = String.Empty;
                iVar2 = Inlined.FUN_00fafb4c(TStack_68);
                iVar3 = Inlined.FUN_00fafb4c(TStack_68);
                if ((iVar2) < (1))
                {
                    if (((iVar3) < (1)) && 0 < Inlined.FUN_00fafb78(TStack_68))
                    {
                        iStack_6c = Inlined.FUN_00fafb78(TStack_68);
                        var uStack_70 = Inlined.FUN_00fafbc0(TStack_68);
                        LNENGBAHBKI = UtilityClass.StrFormat_3("{0}{1} {2}{3}", iStack_6c, pSVar6, uStack_70, KJBEPNIOLDN);
                    }
                    else
                    {
                        iVar2 = Inlined.FUN_00fafb4c(TStack_68);
                        if (((iVar2) < (1)) && Inlined.FUN_00fafb78(TStack_68) < 1)
                        {
                            iStack_6c = Inlined.FUN_00fafbc0(TStack_68);
                            LNENGBAHBKI = UtilityClass.StrFormat_1("{0}{1}", iStack_6c, KJBEPNIOLDN);
                        }
                        else
                        {
                            iVar2 = Inlined.FUN_00fafb4c(TStack_68);
                            if ((((iVar2) < (1)) && Inlined.FUN_00fafb78(TStack_68) < 1 && Inlined.FUN_00fafbc0(TStack_68) < 1))
                            {
                                LNENGBAHBKI = pSVar11;
                            }
                        }
                    }
                }
                else
                {
                    iStack_6c = iVar3;
                    var uStack_70 = Inlined.FUN_00fafb78(TStack_68);
                    var uStack_74 = Inlined.FUN_00fafbc0(TStack_68);
                    LNENGBAHBKI = UtilityClass.StrFormat_5("{0}{1} {2}{3} {4}{5} ", iStack_6c, pSVar10, uStack_70, pSVar6, uStack_74, KJBEPNIOLDN);
                }
                this_00 = lbTimeLimit;
            }
            else
            {
                pGVar14 = goTimeLimit;
                bVar1 = string.IsNullOrEmpty(pSVar10);
                UtilityClass.SetActiveSafe(pGVar14, !bVar1);
                this_00 = lbTimeLimit;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("shop0016");
                LNENGBAHBKI = UtilityClass.StrFormat_1("{0}{1}", pSVar6, pSVar10);
            }
            this_00.text = LNENGBAHBKI;
            return;
        }
    }

    public void RefreshCurrentBottomTabBadge()
    {
        bool bVar1;
        TableManager this_00;
        BottomTab[] pUVar4;
        UIToggle this_02;
        GameObject pGVar5;
        BottomTab[] pUVar6;
        GameObject this_03;
        int uVar7;

        uVar7 = 0;
        do
        {
            if ((this.NAFGHJGGJHE.Length) <= (uVar7))
            {
                return;
            }
            if ((uVar7) != (4))
            {
                pUVar4 = this.NAFGHJGGJHE;
                this_02 = pUVar4[uVar7].mTg;
                bVar1 = this_02.value;
                if (bVar1)
                {
                    this_00 = TableManager.Instance;
                    var this_01 = this_00.GetShopDisplayTable(Shop_Type.Normal, (Shop_Tab_Tmp)((uVar7) + 1));
                    pUVar4 = this.NAFGHJGGJHE;
                    pGVar5 = pUVar4[uVar7].mGoNew;
                    bVar1 = this.CheckListNewBadge(this_01);
                    UtilityClass.SetActiveSafe(pGVar5, bVar1);
                    pUVar4 = this.NAFGHJGGJHE;
                    pUVar6 = this.NAFGHJGGJHE;
                    pGVar5 = pUVar4[uVar7].mGoHot;
                    this_03 = pUVar6[uVar7].mGoNew;
                    bVar1 = this_03.activeSelf;
                    if (bVar1)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        bVar1 = this.CheckListHotBadge(this_01);
                    }
                    UtilityClass.SetActiveSafe(pGVar5, bVar1);
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void SetDefaultBanner(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        Transform pTVar5;
        GameObject pGVar6;
        string pSVar8;
        Transform this_01;
        UILabel this_02;
        UIButton pUVar9;
        UILabel this_03;
        string DHMGBMLFDAK;
        TableManager this_04;
        int iVar10;
        List<EventDelegate> GKMEFHBPPKM;

        var pMStack_80 = PHFCJHJPNFN;
        var productStr = pMStack_80;
        var uStack_180 = FFMDEOBDBOE;
        var shopStr = uStack_180;
        iVar10 = 0;
        while (true)
        {
            iVar4 = OHJPMCMDAFE.childCount;
            if ((iVar4) <= (iVar10))
            {
                break;
            }
            pSVar8 = string.Format("Group_Form{0}", iVar10);
            pTVar5 = OHJPMCMDAFE.Find(pSVar8);
            bVar3 = pTVar5 != null;
            if (bVar3)
            {
                pTVar5 = OHJPMCMDAFE.Find(pSVar8);
                pGVar6 = pTVar5.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
            }
            iVar10 = (iVar10) + (1);
        }
        pTVar5 = OHJPMCMDAFE.Find("item_default");
        pGVar6 = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pTVar5 = OHJPMCMDAFE.Find("item_fourGroup");
        pGVar6 = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pTVar5 = OHJPMCMDAFE.Find("item_legendEquipSet");
        pGVar6 = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pTVar5 = OHJPMCMDAFE.Find("item_legendRelicSet");
        pGVar6 = pTVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        iVar10 = 0;
        do
        {
            while (true)
            {
                iVar1 = (iVar10) + (1);
                pSVar8 = UtilityClass.StrFormat("item_default/Label_{0}", iVar1);
                pTVar5 = OHJPMCMDAFE.Find(pSVar8);
                this_01 = pTVar5.Find("Buy");
                this_02 = this_01.GetComponent<UILabel>();
                bVar3 = pTVar5 != null;
                if (bVar3)
                {
                    break;
                }
                iVar10 = iVar1;
                if ((2) < (iVar1))
                {
                    return;
                }
            }
            iVar2 = shopStr.mPricePos;
            pGVar6 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, (iVar1) == (iVar2));
            pGVar6 = this_02.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, (iVar1) == (iVar2));
            pUVar9 = pTVar5.GetComponent<UIButton>();
            pUVar9.enabled = (iVar1) == (iVar2);
            var pUVar9_00 = pTVar5.GetComponent<BoxCollider>();
            pUVar9_00.enabled = (iVar1) == (iVar2);
            if ((iVar1) != (iVar2))
            {
                iVar10 = iVar1;
                if ((2) < (iVar1))
                {
                    return;
                }
                continue;
            }
            this_03 = pTVar5.GetComponent<UILabel>();
            pSVar8 = Inlined.FUN_01b280a4(shopStr);
            DHMGBMLFDAK = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
            pSVar8 = HiveV4Info.GetShopDisplayPrice(pSVar8, DHMGBMLFDAK);
            this_03.text = pSVar8;
            this_04 = TableManager.Instance;
            pSVar8 = this_04.GetDescription("shop0046");
            this_02.text = pSVar8;
            pUVar9 = pTVar5.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar9.onClick;
            iVar10 = (iVar10) + (1);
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
            if ((2) < (iVar10))
            {
                return;
            }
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

    public void SetShopModelSoldOut()
    {
        this.HMEMPCEPEEK.SetShopSoldOut();
        return;
    }

    public void SetProductByTable(Transform OHJPMCMDAFE, DisplayProductStr PHFCJHJPNFN, ShopStr FFMDEOBDBOE, List<InnerPackageDataStr> FFJKAOMOAOO)
    {
        int iVar1;
        int iVar2;
        int uVar3;
        bool bVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        string pSVar11;
        Transform this_00;
        GameObject pGVar12;
        Transform pTVar13;
        Transform this_01;
        UILabel pUVar14;
        UIButton pUVar15;
        UILabel this_02;
        string pSVar16;
        TableManager pTVar17;
        List<RewardTableStr> pLVar18;
        UIAtlas LNENGBAHBKI;
        string ppSVar27;
        List<EventDelegate> pLVar28;
        UISprite this_06;
        int uVar31;

        var auStack_140 = PHFCJHJPNFN;
        var productStr = auStack_140;
        var uStack_240 = FFMDEOBDBOE;
        var shopStr = uStack_240;
        var GStack_258 = FFJKAOMOAOO[0];
        var iStack_25c = GStack_258.mFormType;
        pSVar11 = string.Format("Group_Form{0}", iStack_25c);
        this_00 = OHJPMCMDAFE.Find(pSVar11);
        pGVar12 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar12, true);
        pTVar13 = OHJPMCMDAFE.Find("item_default");
        pGVar12 = pTVar13.gameObject;
        UtilityClass.SetActiveSafe(pGVar12, true);
        iVar6 = 0;
        do
        {
            while (true)
            {
                iVar1 = (iVar6) + (1);
                pSVar11 = UtilityClass.StrFormat("item_default/Label_{0}", iVar1);
                pTVar13 = OHJPMCMDAFE.Find(pSVar11);
                this_01 = pTVar13.Find("Buy");
                pUVar14 = this_01.GetComponent<UILabel>();
                bVar5 = pTVar13 != null;
                if (bVar5)
                {
                    break;
                }
                iVar6 = iVar1;
                if ((2) < (iVar1))
                {
                    goto LAB_01d09210;
                }
            }
            iVar2 = shopStr.mPricePos;
            pGVar12 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, (iVar1) == (iVar2));
            pGVar12 = pUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, (iVar1) == (iVar2));
            pUVar15 = pTVar13.GetComponent<UIButton>();
            pUVar15.enabled = (iVar1) == (iVar2);
            var pUVar15_00 = pTVar13.GetComponent<BoxCollider>();
            pUVar15_00.enabled = (iVar1) == (iVar2);
            if ((iVar1) != (iVar2))
            {
                iVar6 = iVar1;
                if ((2) < (iVar1))
                {
                    goto LAB_01d09210;
                }
                continue;
            }
            this_02 = pTVar13.GetComponent<UILabel>();
            pSVar11 = Inlined.FUN_01b280a4(shopStr);
            pSVar16 = UtilityClass.StrFormat("${0}", shopStr.mPriceValue);
            pSVar11 = HiveV4Info.GetShopDisplayPrice(pSVar11, pSVar16);
            this_02.text = pSVar11;
            pTVar17 = TableManager.Instance;
            pSVar11 = pTVar17.GetDescription("shop0046");
            pUVar14.text = pSVar11;
            pUVar15 = pTVar13.GetComponent<UIButton>();
            pLVar28 = pUVar15.onClick;
            iVar6 = (iVar6) + (1);
            EventDelegate.Set(pLVar28, () =>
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
        } while ((iVar6) < (3));
    LAB_01d09210:
        pTVar13 = this_00.Find("product_title");
        pUVar14 = pTVar13.GetComponent<UILabel>();
        pUVar14.text = shopStr.mProductTitle;
        pTVar13 = this_00.Find("product_description");
        pUVar14 = pTVar13.GetComponent<UILabel>();
        pUVar14.text = shopStr.mProductDescription;
        pTVar13 = this_00.Find("product_description_2");
        bVar5 = pTVar13 != null;
        if (bVar5)
        {
            pTVar13 = this_00.Find("product_description_2");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pUVar14.text = shopStr.mProductDescription2;
        }
        pTVar13 = this_00.Find("product_description_3");
        bVar5 = pTVar13 != null;
        if (bVar5)
        {
            pTVar13 = this_00.Find("product_description_3");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pUVar14.text = shopStr.mProductDescription3;
        }
        if ((GStack_258.mFormType) == (0xb))
        {
            var auStack_140_00 = FFJKAOMOAOO[0];
            iVar8 = auStack_140_00.mRewardTableID;
            iVar7 = auStack_140_00.mRandomBoxId;
            pTVar17 = TableManager.Instance;
            pLVar18 = pTVar17.GetRewardTable(iVar8);
            var uStack_240_00 = pLVar18[0];
            pTVar13 = this_00.Find("Group1/Label_Name");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pTVar17 = TableManager.Instance;
            pSVar11 = pTVar17.GetDescription(uStack_240_00.mTitle);
            pUVar14.text = pSVar11;
            pTVar13 = this_00.Find("Group1/Label_Price");
            if ((uStack_240_00.mReward_value) == (0))
            {
                pGVar12 = pTVar13.gameObject;
                UtilityClass.SetActiveSafe(pGVar12, false);
            }
            else
            {
                pUVar14 = pTVar13.GetComponent<UILabel>();
                pSVar11 = UtilityClass.StrFormat("x{0}", uStack_240_00.mReward_value);
                pUVar14.text = pSVar11;
            }
            var pOVar22 = new List<RandomBoxItemInfo>();
            var list = pOVar22;
            var GKMEFHBPPKM = pOVar22;
            pTVar17 = TableManager.Instance;
            pTVar17.GetRandomboxList(iVar7, out GKMEFHBPPKM);
            iVar8 = GKMEFHBPPKM.Count;
            var plVar23 = new UIButton[8];
            uVar31 = 0;
            while (true)
            {
                iVar8 = GKMEFHBPPKM.Count;
                if ((iVar8) <= (uVar31))
                {
                    break;
                }
                var index = uVar31;
                pSVar11 = string.Format("Collider_{0}", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                pUVar15 = pTVar13.GetComponent<UIButton>();
                plVar23[uVar31] = pUVar15;
                uVar3 = index;
                pLVar28 = plVar23[uVar3].onClick;
                EventDelegate.Set(pLVar28, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    string message;
                    List<RandomBoxItemInfo> this_02;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var iStack_24 = index;
                    message = string.Format("click {0}", iStack_24);
                    Debug.Log(message);
                    this_02 = list;
                    var auStack_50 = this_02[index];
                    var auStack_70 = auStack_50;
                    this_01.SetData_2(auStack_70);
                    return;
                });
                uVar31 = (uVar31) + (1);
            }
        }
        else
        {
            iVar8 = FFJKAOMOAOO.Count;
            var plVar23 = new UISprite[iVar8];
            iVar8 = FFJKAOMOAOO.Count;
            var plVar19 = new UILabel[iVar8];
            iVar8 = FFJKAOMOAOO.Count;
            var plVar20 = new UILabel[iVar8];
            iVar6 = 0;
            while (true)
            {
                var i = iVar6;
                iVar8 = FFJKAOMOAOO.Count;
                if ((iVar8) <= (iVar6))
                {
                    break;
                }
                if (GStack_258.mFormType == 9 || GStack_258.mFormType == 10)
                {
                    ppSVar27 = "Group{0}/Group_Img/Item";
                }
                else
                {
                    ppSVar27 = "Group{0}/Item";
                }
                pSVar11 = string.Format(ppSVar27, i + 1);
                uVar31 = i;
                int lVar24;
                UISprite pUVar15_00;
                if (((GStack_258.mFormType) == (9)) && ((uVar31) == (0)))
                {
                    lVar24 = 0;
                    pUVar15_00 = null;
                }
                else
                {
                    lVar24 = uVar31;
                    var uStack_240_01 = FFJKAOMOAOO[uVar31];
                    if ((uStack_240_01.mButtonOrder) == (0))
                    {
                        pUVar15_00 = null;
                    }
                    else
                    {
                        pTVar13 = this_00.Find(pSVar11);
                        pUVar15_00 = pTVar13.GetComponent<UISprite>();
                    }
                }
                plVar23[lVar24] = pUVar15_00;
                uVar31 = i;
                pSVar11 = string.Format("Group{0}/Label_Name", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                bVar5 = pTVar13 != null;
                UILabel pUVar15_01 = null;
                if (bVar5)
                {
                    pSVar11 = string.Format("Group{0}/Label_Name", i + 1);
                    pTVar13 = this_00.Find(pSVar11);
                    pUVar15_01 = pTVar13.GetComponent<UILabel>();
                }
                plVar19[uVar31] = pUVar15_01;
                uVar31 = i;
                pSVar11 = string.Format("Group{0}/Label_Price", (uVar31) + (1));
                pTVar13 = this_00.Find(pSVar11);
                bVar5 = pTVar13 != null;
                pUVar15_01 = null;
                if (bVar5)
                {
                    pSVar11 = string.Format("Group{0}/Label_Price", i + 1);
                    pTVar13 = this_00.Find(pSVar11);
                    pUVar15_01 = pTVar13.GetComponent<UILabel>();
                }
                plVar20[uVar31] = pUVar15_01;
                var uStack_240_03 = FFJKAOMOAOO.Find((InnerPackageDataStr LGMPNDOONNL) =>
                {
                    return (LGMPNDOONNL.mButtonOrder) == ((i) + (1));
                });
                iVar6 = uStack_240_03.mRewardTableID;
                if ((uStack_240_03.mRewardTableID) != (0))
                {
                    pTVar17 = TableManager.Instance;
                    pLVar18 = pTVar17.GetRewardTable(iVar6);
                    var uStack_240_02 = pLVar18[0];
                    pSVar11 = uStack_240_02.mTitle;
                    iVar8 = uStack_240_02.mReward_value;
                    var bVar4 = uStack_240_02.mType;
                    if (((GStack_258.mFormType) != (9)) || ((i) != (0)))
                    {
                        iVar6 = uStack_240_02.mRewardID;
                        if ((uStack_240_02.mRewardID) == (0))
                        {
                            iVar6 = UIUtilityClass.GetPackageRscId(bVar4, iVar8);
                        }
                        pTVar17 = TableManager.Instance;
                        var uStack_240_04 = pTVar17.GetPackageRscTable(iVar6);
                        var auStack_118 = uStack_240_04;
                        pTVar17 = TableManager.Instance;
                        iVar7 = Inlined.FUN_01b27354(auStack_118);
                        var auStack_140_01 = pTVar17.GetCommonRscInfo(iVar7);
                        pSVar16 = auStack_140_01.mRsc1_Sprite;
                        var pOVar22 = auStack_140_01.mRsc1;
                        var pOVar29_00 = plVar23[i];
                        bVar5 = pOVar29_00 != null;
                        if (bVar5)
                        {
                            this_06 = plVar23[i];
                            LNENGBAHBKI = UIUtilityClass.LoadAtlas(pOVar22);
                            this_06.atlas = LNENGBAHBKI;
                            plVar23[i].spriteName = pSVar16;
                            var plVar30 = plVar23[i];
                            plVar30.MakePixelPerfect();
                        }
                    }
                    var pOVar29 = plVar19[i];
                    bVar5 = pOVar29 != null;
                    if (bVar5)
                    {
                        pUVar14 = plVar19[i];
                        pTVar17 = TableManager.Instance;
                        pSVar11 = pTVar17.GetDescription(pSVar11);
                        pUVar14.text = pSVar11;
                    }
                    pOVar29 = plVar20[i];
                    bVar5 = pOVar29 != null;
                    if (bVar5)
                    {
                        pUVar14 = plVar20[i];
                        pSVar11 = UtilityClass.StrFormat("x{0}", iVar8);
                        pUVar14.text = pSVar11;
                    }
                }
                iVar6 = (i) + (1);
            }
        }
        return;
    }

    public void SetTabMagical()
    {
        bool LNENGBAHBKI;
        GameObject pGVar1;
        TableManager pTVar2;
        string LNENGBAHBKI_00;
        TableManager this_01;
        UIAtlas LNENGBAHBKI_01;
        UILabel this_03;
        UISprite this_04;
        UIScrollView pUVar4;
        CommonRscStr GStack_b8;
        GoodsStr GStack_98;
        GameTableDataStr GStack_50;

        pGVar1 = this.JONBPMPOIPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        var this_00 = this.KEFNEPFDCBN.gameObject;
        UtilityClass.SetActiveSafe(this_00, true);
        this.CloseDetailPopups();
        pTVar2 = TableManager.Instance;
        GStack_50 = pTVar2.GetGameInfo(0x30e08, 0);
        this_03 = this.ECAJJJJLKJJ;
        LNENGBAHBKI_00 = Inlined.FUN_024e6208(GStack_50.mValue02, "N0");
        this_03.text = LNENGBAHBKI_00;
        pTVar2 = TableManager.Instance;
        this_01 = TableManager.Instance;
        GStack_98 = this_01.GetGoodsTable((EGAME_GOODS_TYPE)GStack_50.mValue01);
        GStack_b8 = pTVar2.GetCommonRscInfo(GStack_98.mReward_ResourceId);
        this_04 = this.IFJMNGKBCJB;
        LNENGBAHBKI_01 = UIUtilityClass.LoadAtlas(GStack_b8.mRsc1);
        this_04.atlas = LNENGBAHBKI_01;
        this.IFJMNGKBCJB.spriteName = GStack_b8.mRsc1_Sprite;
        if ((this.JEEJKBEAMJD) == (false))
        {
            this.JEEJKBEAMJD = true;
            this.StartCoroutine("MagicTabTimeCheck");
        }
        this.SetScroll(true);
        pUVar4 = this.EHDFAPNMNLF;
        pUVar4.onMomentumMove = () =>
        {
            GameObject pGVar1;
            UIProgressBar pUVar2;
            float fVar3;

            pGVar1 = this.MLHICMNCGMP;
            pUVar2 = this.EHDFAPNMNLF.horizontalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (0.01f) <= (fVar3));
            pGVar1 = this.DKHBAKBNBFH;
            pUVar2 = this.EHDFAPNMNLF.horizontalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (fVar3) < (0.99f));
            return;
        };
        pGVar1 = this.MLHICMNCGMP;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.DKHBAKBNBFH;
        LNENGBAHBKI = this.EHDFAPNMNLF.IsShouldMove();
        UtilityClass.SetActiveSafe(pGVar1, LNENGBAHBKI);
        return;
    }

    public IEnumerator MagicTabTimeCheck()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UserInfo this_00;
        TimeSpan t1;
        string LNENGBAHBKI;
        int iVar2;
        WaitForSeconds pWVar3;
        UI_Shop this_02;
        UILabel this_03;
        MagicShopObj GVar4;
        int uStack_54;
        int uStack_50;
        int uStack_4c;
        TimeSpan TStack_48;

        while (true)
        {
            iVar2 = -(1);
            if ((1) < (DKPPOLODFOJ))
            {
                bVar1 = false;
                if ((DKPPOLODFOJ) != (2))
                {
                    yield break;
                }
                DKPPOLODFOJ = iVar2;
                if (bVar1) { yield return HNDLHAEMIJF; continue; } else { yield break; }
            }
            this_02 = this;
            DKPPOLODFOJ = -(1);
            if ((this_02.JEEJKBEAMJD) == (false))
            {
                pWVar3 = null;
                iVar2 = 2;
                this_02.JEEJKBEAMJD = false;
            }
            else
            {
                bVar1 = this_02.DGIKMJKKHCN.activeSelf;
                if (!(bVar1))
                {
                    pWVar3 = null;
                    iVar2 = 2;
                    this_02.JEEJKBEAMJD = false;
                }
                else
                {
                    this_00 = UserInfo.Instance;
                    GVar4 = this_00.GetMagicshopInfo();
                    t1 = ServerTimeInfo.TempGetRemainTimeSpan(GVar4.mNextRefreshTime);
                    TStack_48 = t1;
                    bVar1 = t1 < TimeSpan.Zero;
                    if (bVar1)
                    {
                        this_02.CloseDetailPopups();
                        this_02.JEEJKBEAMJD = false;
                        this_02.SendMagicShopInfo(() =>
                        {
                            this.SetUI(UI_Shop.TabType.MagicShop, false);
                            return;
                        }, false);
                    }
                    else
                    {
                        this_03 = this_02.HJDJPJFANOL;
                        uStack_4c = Inlined.FUN_00fafb78(TStack_48);
                        uStack_50 = Inlined.FUN_00fafbc0(TStack_48);
                        uStack_54 = Inlined.FUN_00fafc08(TStack_48);
                        LNENGBAHBKI = UtilityClass.StrFormat_2("{0}:{1:00}:{2:00}", uStack_4c, uStack_50, uStack_54);
                        this_03.text = LNENGBAHBKI;
                    }
                    pWVar3 = this_02.IBPNNKLEJJA;
                    iVar2 = 1;
                }
            }
            HNDLHAEMIJF = pWVar3;
            bVar1 = true;
            DKPPOLODFOJ = iVar2;
            if (bVar1) { yield return HNDLHAEMIJF; continue; } else { yield break; }
        }
    }

    public void BuyActionSpecial(DisplayProductStr PHFCJHJPNFN, ShopStr IBGOEPGMGBN)
    {
        UI_Shop_Purchase_Popup.Type OMFLOJFMKNO;
        int iVar2;
        UIManager pUVar3;
        UserInfo this_02;
        UI_Shop_Purchase_Popup this_03;
        CommonMessageBox this_05;
        TableManager this_06;
        string BCLIJBDDECA;
        double dVar5;

        pUVar3 = UIManager.Instance;
        var this_01 = pUVar3.GetCurrentMainUI() as UI_Shop;
        var shopUI = this_01;
        if (((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.NewSale) || ((IBGOEPGMGBN.mProductBadge) == Shop_Product_Badge.New))
        {
            this_01.RefreshCurrentBottomTabBadge();
        }
        this_02 = UserInfo.Instance;
        var uStack_1a0 = PHFCJHJPNFN;
        var auStack_a0 = uStack_1a0;
        var GStack_78 = this_02.GetShopObj_1(auStack_a0);
        if (((IBGOEPGMGBN.mRepeatPurchaseLimit) == (0)) || ((GStack_78.mPurchaseCount) < (IBGOEPGMGBN.mRepeatPurchaseCount)))
        {
            pUVar3 = UIManager.Instance;
            this_03 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup) as UI_Shop_Purchase_Popup;
            OMFLOJFMKNO = (UI_Shop_Purchase_Popup.Type)IBGOEPGMGBN.mDetailPopup;
            var uStack_1a0_00 = IBGOEPGMGBN;
            var GStack_2a0 = uStack_1a0_00;
            this_03.Init(OMFLOJFMKNO, GStack_2a0, () =>
            {
                UIUtilityClass.UnlockScreen();
                this.HLMHFHACKGG = true;
                shopUI.Refresh();
                return;
            });
        }
        else
        {
            if ((0) < (GStack_78.mRefreshTime))
            {
                var TStack_58 = ServerTimeInfo.TempGetRemainTimeSpan(GStack_78.mRefreshTime);
                dVar5 = Inlined.FUN_00fafc54(TStack_58);
                this_05 = CommonMessageBox.Instance;
                this_06 = TableManager.Instance;
                BCLIJBDDECA = this_06.GetDescription("shop0061");
                iVar2 = Mathf.CeilToInt((float)dVar5);
                var pMVar4 = UtilityClass.StrFormat(BCLIJBDDECA, iVar2);
                this_05.ShowOk(pMVar4, string.Empty, string.Empty, null);
            }
            shopUI.SetShopModelSoldOut();
        }
        return;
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

        GVar4 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        GVar3 = ECHAR_ATTACK_RANGE_TYPE.NONE;
        do
        {
            n = UtilityClass.StrFormat("Group_Book_Img/Icon_{0:D2}", (int)GVar4);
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

    public void SetScroll(bool KFJKJHJKDJP)
    {
        int iVar1;
        GameObject BGPFPBHEKJL;
        TableManager this_01;
        int iVar2;
        UIGrid pUVar3;
        GameTableDataStr GVar4;

        iVar2 = 0;
        while (true)
        {
            iVar1 = this.HGDFMKGFMEA.Count;
            if ((iVar1) <= (iVar2))
            {
                break;
            }
            var this_00 = this.HGDFMKGFMEA[iVar2];
            BGPFPBHEKJL = this_00.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            iVar2 = (iVar2) + (1);
        }
        this_01 = TableManager.Instance;
        GVar4 = this_01.GetGameInfo(0x30e09, 0);
        if ((0) < (GVar4.mValue01))
        {
            iVar2 = 0;
            do
            {
                this.AddSlot(iVar2);
                iVar2 = (iVar2) + (1);
            } while ((GVar4.mValue01) != (iVar2));
        }
        pUVar3 = this.BJBOCOHCCKB;
        pUVar3.Reposition();
        if (!(KFJKJHJKDJP))
        {
            return;
        }
        this.EHDFAPNMNLF.ResetPosition();
        return;
    }

    public void AddSlot(int IDMNGAEOCBB)
    {
        int iVar1;
        MagicalSlot this_00;
        GameObject pGVar2;
        string value;
        Transform pTVar3;
        UserInfo this_02;
        GameObject pUVar4;
        Vector3 VVar5;
        MagicShopSlotObj GStack_180;
        MagicShopSlotObj GStack_c0;

        iVar1 = this.HGDFMKGFMEA.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            this_00 = this.HGDFMKGFMEA[IDMNGAEOCBB];
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pUVar4 = this.JGDAHAAGLGB;
            pUVar4 = GameObject.Instantiate<GameObject>(pUVar4);
            this_00 = pUVar4.AddComponent<MagicalSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            var this_01 = this_00.gameObject;
            value = UtilityClass.StrFormat("Slot_{0}", IDMNGAEOCBB);
            this_01.name = value;
            pTVar3 = this_00.transform;
            pTVar3.SetParent(this.IOKDKMOJMIB);
            pTVar3 = this_00.transform;
            VVar5 = Vector3.one;
            pTVar3.localScale = VVar5;
            pTVar3 = this_00.transform;
            var GStack_c0_00 = new Vector3(0.0f, 0.0f, -(300.0f));
            VVar5 = GStack_c0_00;
            pTVar3.localPosition = VVar5;
            this.HGDFMKGFMEA.Add(this_00);
        }
        this_02 = UserInfo.Instance;
        GStack_c0 = this_02.GetMagicShopSlot((IDMNGAEOCBB) + (1));
        var aiStack_120 = GStack_c0;
        GStack_180 = aiStack_120;
        this_00.Set(GStack_180, (IDMNGAEOCBB) + (1));
        return;
    }

    public void ResetSlot()
    {
        this.CloseDetailPopups();
        this.SetScroll(false);
        return;
    }
}
