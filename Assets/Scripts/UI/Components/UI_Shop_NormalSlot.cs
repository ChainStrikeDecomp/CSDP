using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Shop_NormalSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private Slot DMCAGBNFMMJ;
    private Slot ABMLDPIEEBI;
    private Slot BOJINENDKPB;
    private Slot KEDBMPDFBKD;

    public class Slot : MonoBehaviour
    {
        private GameObject JNBBENINIGL;
        private GameObject JHKABCACBKJ;
        private GameObject BMPBGPBIDOM;
        private GameObject OLKFKMLMPIO;
        private GameObject HDOCALKAGMP;
        private UILabel HMGMLAPEKHK;
        private UILabel OKECODHKCIO;
        private UILabel[] OMNHENDJLEL;
        private UILabel LPOEJAAIDMB;
        private GameObject KBEKFBCKIEH;
        private UILabel NLEPHNJCGPH;
        private UILabel FEDODHPHIJJ;
        private UISprite PHLKOKIHKLC;
        private UIButton KDCOCEDKADD;
        private UILabel IPCDBMLNJGI;
        private UISprite FJKNGFPCBNH;
        private UISprite MHGONPEKLOG;
        private GameDefine.ShopStr JNNODDBMNAC;
        private Action<GameDefine.ShopStr> CFBEMLFHCDL;
        private GameObject DMMFELOBPHN;
        private GameObject LBIGMBNMKCG;

        public void Awake()
        {
            bool bVar1;
            GameObject pGVar2;
            Transform pTVar3;
            UISprite pUVar4;
            Transform pTVar5;
            UILabel pUVar6;
            UILabel[] pUVar7;
            UIButton pUVar10;
            string n;
            UILabel ppUVar11;
            List<EventDelegate> GKMEFHBPPKM;

            pGVar2 = this.gameObject;
            this.JNBBENINIGL = pGVar2;
            pTVar3 = this.transform;
            pUVar4 = pTVar3.GetComponent<UISprite>();
            this.MHGONPEKLOG = pUVar4;
            pTVar5 = pTVar3.Find("Tag_New");
            pGVar2 = pTVar5.gameObject;
            this.JHKABCACBKJ = pGVar2;
            pTVar5 = pTVar3.Find("Tag_Hot");
            pGVar2 = pTVar5.gameObject;
            this.BMPBGPBIDOM = pGVar2;
            pTVar5 = pTVar3.Find("Tag_Sale");
            pGVar2 = pTVar5.gameObject;
            this.OLKFKMLMPIO = pGVar2;
            pTVar5 = pTVar3.Find("Tag_Event");
            bVar1 = pTVar5 != null;
            if (bVar1)
            {
                pTVar5 = pTVar3.Find("Tag_Event");
                pGVar2 = pTVar5.gameObject;
                this.HDOCALKAGMP = pGVar2;
            }
            pTVar5 = pTVar3.Find("Title/Label");
            pUVar6 = pTVar5.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar6;
            pTVar5 = pTVar3.Find("Cost_Type1/Label_Description");
            bVar1 = pTVar5 == null;
            if (bVar1)
            {
                pTVar5 = pTVar3.Find("Label_Description");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                this.OKECODHKCIO = pUVar6;
                ppUVar11 = this.OKECODHKCIO;
            }
            else
            {
                pTVar5 = pTVar3.Find("Cost_Type1/Label_Description");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                this.OKECODHKCIO = pUVar6;
                pUVar7 = new UILabel[2];
                pTVar5 = pTVar3.Find("Cost_Type2/Label_Description");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                pUVar7[0] = pUVar6;
                pTVar5 = pTVar3.Find("Cost_Type2/Label_Description_2");
                pUVar6 = pTVar5.GetComponent<UILabel>();
                pUVar7[1] = pUVar6;
                this.OMNHENDJLEL = pUVar7;
                pTVar5 = pTVar3.Find("Cost_Type2/Label_Description_3");
                bVar1 = pTVar5 != null;
                if (bVar1)
                {
                    pTVar5 = pTVar3.Find("Cost_Type2/Label_Description_3");
                    pUVar6 = pTVar5.GetComponent<UILabel>();
                    ppUVar11 = this.LPOEJAAIDMB;
                    ppUVar11 = pUVar6;
                }
            }
            pTVar5 = pTVar3.Find("Fx_Light");
            bVar1 = pTVar5 != null;
            if (bVar1)
            {
                pTVar5 = pTVar3.Find("Fx_Light");
                pGVar2 = pTVar5.gameObject;
                this.LBIGMBNMKCG = pGVar2;
                UtilityClass.SetActiveSafe(pGVar2, false);
            }
            pTVar5 = pTVar3.Find("Purchasing_Limit/Label");
            pUVar6 = pTVar5.GetComponent<UILabel>();
            this.NLEPHNJCGPH = pUVar6;
            pTVar5 = pTVar3.Find("Purchasing_Limit");
            pGVar2 = pTVar5.gameObject;
            this.KBEKFBCKIEH = pGVar2;
            pTVar5 = pTVar3.Find("Time_Limit");
            bVar1 = pTVar5 != null;
            pUVar6 = null;
            if (bVar1)
            {
                pTVar5 = pTVar3.Find("Time_Limit/Label");
                pUVar6 = pTVar5.GetComponent<UILabel>();
            }
            this.FEDODHPHIJJ = pUVar6;
            pTVar5 = pTVar3.Find("Icon_Goods");
            bVar1 = pTVar5 == null;
            n = "Icon_Goods";
            if (bVar1)
            {
                n = "Goods/Icon_Goods";
            }
            pTVar5 = pTVar3.Find(n);
            pUVar4 = pTVar5.GetComponent<UISprite>();
            this.PHLKOKIHKLC = pUVar4;
            pTVar5 = pTVar3.Find("Btn_Buy");
            pUVar10 = pTVar5.GetComponent<UIButton>();
            this.KDCOCEDKADD = pUVar10;
            pTVar5 = pTVar3.Find("Btn_Buy/Label_Cost");
            pUVar6 = pTVar5.GetComponent<UILabel>();
            this.IPCDBMLNJGI = pUVar6;
            pTVar5 = pTVar3.Find("Btn_Buy/Icon");
            if ((pTVar5) != (null))
            {
                pUVar4 = pTVar5.GetComponent<UISprite>();
                this.FJKNGFPCBNH = pUVar4;
                GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
                EventDelegate.Set(GKMEFHBPPKM, ClickBuy);
                pTVar5 = pTVar3.Find("Fx_Light");
                bVar1 = pTVar5 != null;
                if (!(bVar1))
                {
                    return;
                }
                pTVar3 = pTVar3.Find("Fx_Light");
                if ((pTVar3) != (null))
                {
                    pGVar2 = pTVar3.gameObject;
                    this.DMMFELOBPHN = pGVar2;
                    if ((pGVar2) != (null))
                    {
                        pGVar2.SetActive(false);
                        return;
                    }
                }
            }
        }

        public void ClickBuy()
        {
            int iVar1;
            GameInfo this_00;
            GameObject BGPFPBHEKJL;
            ShopStr GStack_140;

            iVar1 = (int)this.JNNODDBMNAC.mProductBadge;
            if (((iVar1) == (4)) || ((iVar1) == (1)))
            {
                this_00 = GameInfo.Instance;
                this_00.SetShopBadgeInfo(this.JNNODDBMNAC.mId);
                BGPFPBHEKJL = this.JHKABCACBKJ;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            var this_01 = this.CFBEMLFHCDL;
            var auStack_240 = this.JNNODDBMNAC;
            GStack_140 = auStack_240;
            this_01.Invoke(GStack_140);
            return;
        }

        public void Set(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD)
        {
            ShopStr pGVar1;
            int uVar2;
            long INDNKFEEBAG;
            long AFAOHJBKCCM;
            int iVar4;
            bool bVar5;
            int iVar6;
            int iVar7;
            int iVar9;
            int iVar10;
            UserInfo this_00;
            TableManager pTVar11;
            TableManager pTVar12;
            TableManager this_01;
            List<RewardTableStr> this_02;
            DateTime d2;
            UIAtlas pUVar15;
            UserInfo pPVar16;
            string pSVar18;
            int iVar19;
            string ppSVar20;
            string ppSVar21;
            bool uVar22;
            GameObject pGVar24;
            TimeSpan TVar25;
            UIButton pUVar26;
            UISprite pUVar27;
            UILabel pUVar28;
            UILabel[] pUVar29;
            string pSVar30;
            PackageStr GVar31;
            
            this.JNNODDBMNAC = IBGOEPGMGBN;
            pGVar1 = this.JNNODDBMNAC;
            this.CFBEMLFHCDL = KECDAHMHGMD;
            var pOVar23 = this.JNBBENINIGL;
            bVar5 = pOVar23 == null;
            if (bVar5)
            {
                this.Awake();
            }
            pGVar24 = this.JNBBENINIGL;
            UtilityClass.SetActiveSafe(pGVar24, true);
            if ((this.JNNODDBMNAC.mShopType) == Shop_Type.Normal)
            {
                bVar5 = string.IsNullOrEmpty(this.JNNODDBMNAC.mDisplayStartTime);
                if (bVar5)
                {
                    ppSVar20 = "ui_box_4";
                }
                else
                {
                    ppSVar20 = "ui_box_5";
                }
                this.MHGONPEKLOG.spriteName = ppSVar20;
            }
            this_00 = UserInfo.Instance;
            var uStack_278 = this_00.GetShopObj(pGVar1.mId);
            iVar4 = uStack_278.mId;
            iVar7 = uStack_278.mPurchaseCount;
            AFAOHJBKCCM = uStack_278.mRefreshTime;
            INDNKFEEBAG = uStack_278.mDisplayEndtime;
            if ((this.JNNODDBMNAC.mRepeatPurchaseLimit) == (0))
            {
                uVar22 = true;
            }
            else
            {
                uVar22 = (uStack_278.mPurchaseCount) < (this.JNNODDBMNAC.mRepeatPurchaseCount);
            }
            pGVar24 = this.JHKABCACBKJ;
            var GStack_178 = pGVar1;
            bVar5 = UI_Shop.IsNewShop(GStack_178);
            UtilityClass.SetActiveSafe(pGVar24, bVar5);
            iVar19 = (int)this.JNNODDBMNAC.mProductBadge;
            pGVar24 = this.BMPBGPBIDOM;
            UtilityClass.SetActiveSafe(pGVar24, ((iVar19) == (2)) || ((iVar19) == (5)));
            iVar19 = (int)this.JNNODDBMNAC.mProductBadge;
            pGVar24 = this.OLKFKMLMPIO;
            UtilityClass.SetActiveSafe(pGVar24, iVar19 == 3 || iVar19 == 4 || iVar19 == 5);
            pOVar23 = this.HDOCALKAGMP;
            bVar5 = pOVar23 != null;
            if (bVar5)
            {
                this.HDOCALKAGMP.SetActive((this.JNNODDBMNAC.mProductBadge) == Shop_Product_Badge.Event);
            }
            pOVar23 = this.DMMFELOBPHN;
            bVar5 = pOVar23 != null;
            if (bVar5)
            {
                pTVar11 = TableManager.Instance;
                var uStack_278_00 = pTVar11.GetShopTable(pGVar1.mId);
                if ((uStack_278_00.mPackageId) != (0))
                {
                    pTVar11 = TableManager.Instance;
                    pTVar12 = TableManager.Instance;
                    this_01 = TableManager.Instance;
                    uStack_278_00 = this_01.GetShopTable(pGVar1.mId);
                    GVar31 = pTVar12.GetPackageTable(uStack_278_00.mPackageId);
                    var GStack_290 = GVar31.mRewards[0];
                    this_02 = pTVar11.GetRewardTable(GStack_290.mRewardTableID);
                    var auStack_2b8 = this_02[0];
                    bVar5 = false;
                    if ((auStack_2b8.mType) == EGAME_GOODS_TYPE.PVP_TICKET)
                    {
                        bVar5 = (this.JNNODDBMNAC.mProductBadge) == Shop_Product_Badge.Event;
                    }
                    this.DMMFELOBPHN.SetActive(bVar5);
                }
            }
            if ((this.JNNODDBMNAC.mPackageId) == (0x2b00))
            {
                pTVar11 = TableManager.Instance;
                iVar6 = pTVar11.GetTableId(this.JNNODDBMNAC.mPackageId);
                pTVar11 = TableManager.Instance;
                var uStack_278_01 = pTVar11.GetItemBoostInfo(iVar6);
                pUVar28 = this.HMGMLAPEKHK;
                pSVar30 = this.JNNODDBMNAC.mProductTitle;
                pSVar30 = UtilityClass.StrFormat(pSVar30, uStack_278_01.mHourTime);
                pUVar28.text = pSVar30;
            }
            else
            {
                this.HMGMLAPEKHK.text = this.JNNODDBMNAC.mProductTitle;
            }
            ppSVar20 = this.JNNODDBMNAC.mProductDescription2;
            bVar5 = string.IsNullOrEmpty(ppSVar20);
            pUVar29 = this.OMNHENDJLEL;
            if (bVar5)
            {
                if ((pUVar29) == (null))
                {
                    pUVar28 = this.OKECODHKCIO;
                    ppSVar20 = string.Empty;
                    if ((this.JNNODDBMNAC.mPackageId) != (0x2b00))
                    {
                        ppSVar20 = this.JNNODDBMNAC.mProductDescription;
                    }
                }
                else
                {
                    pUVar29[0].text = string.Empty;
                    pUVar29 = this.OMNHENDJLEL;
                    pUVar29[1].text = string.Empty;
                    pUVar28 = this.LPOEJAAIDMB;
                    bVar5 = pUVar28 != null;
                    if (bVar5)
                    {
                        this.LPOEJAAIDMB.text = string.Empty;
                    }
                    pUVar28 = this.OKECODHKCIO;
                    ppSVar20 = string.Empty;
                    if ((this.JNNODDBMNAC.mPackageId) != (0x2b00))
                    {
                        ppSVar20 = this.JNNODDBMNAC.mProductDescription;
                    }
                }
                pUVar28.text = ppSVar20;
                if ((uVar22) == false)
                {
                    pGVar24 = this.KBEKFBCKIEH;
                    UtilityClass.SetActiveSafe(pGVar24, true);
                    if ((AFAOHJBKCCM) == (0))
                    {
                        pUVar28 = this.NLEPHNJCGPH;
                        pTVar11 = TableManager.Instance;
                        pSVar30 = pTVar11.GetDescription("shop0026");
                    }
                    else
                    {
                        var TStack_68 = ServerTimeInfo.GetRemainTime(AFAOHJBKCCM);
                        pUVar28 = this.NLEPHNJCGPH;
                        iVar7 = Inlined.FUN_00fafb4c(TStack_68);
                        TVar25 = TStack_68;
                        if ((iVar7) < (1))
                        {
                            pSVar30 = UIUtilityClass.GetRemainTimeShortText(TVar25);
                        }
                        else
                        {
                            pTVar11 = TableManager.Instance;
                            pSVar30 = pTVar11.GetDescription("common0025");
                            var uVar8 = Inlined.FUN_00fafb4c(TStack_68);
                            pSVar30 = UtilityClass.StrFormat(pSVar30, uVar8);
                        }
                    }
                }
                else
                {
                    uVar2 = (int)this.JNNODDBMNAC.mShopType;
                    if ((this.JNNODDBMNAC.mShopType == Shop_Type.Honor || this.JNNODDBMNAC.mShopType == Shop_Type.Cronous || this.JNNODDBMNAC.mShopType == Shop_Type.Guild)
                        && (this.JNNODDBMNAC.mRepeatPurchaseLimit == 2 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 3 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 4))
                    {
                        pTVar11 = TableManager.Instance;
                        iVar19 = (this.JNNODDBMNAC.mRepeatPurchaseLimit) + (4);
                    }
                    else
                    {
                        pTVar11 = TableManager.Instance;
                        iVar19 = this.JNNODDBMNAC.mRepeatPurchaseLimit;
                    }
                    pSVar30 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iVar19);
                    pSVar30 = pTVar11.GetDescription(pSVar30);
                    pGVar24 = this.KBEKFBCKIEH;
                    bVar5 = string.IsNullOrEmpty(pSVar30);
                    UtilityClass.SetActiveSafe(pGVar24, !bVar5);
                    bVar5 = string.IsNullOrEmpty(pSVar30);
                    if (bVar5)
                    {
                        pUVar28 = this.NLEPHNJCGPH;
                        pSVar30 = string.Empty;
                    }
                    else
                    {
                        iVar19 = this.JNNODDBMNAC.mRepeatPurchaseCount;
                        pUVar28 = this.NLEPHNJCGPH;
                        if ((iVar4) != (IBGOEPGMGBN.mId))
                        {
                            iVar7 = 0;
                        }
                        pSVar30 = UtilityClass.StrFormat_1(pSVar30, iVar19, (iVar19) - (iVar7));
                    }
                }
            }
            else
            {
                if ((pUVar29) == (null))
                {
                    pUVar28 = this.OKECODHKCIO;
                    ppSVar20 = string.Empty;
                    if ((this.JNNODDBMNAC.mPackageId) != (0x2b00))
                    {
                        ppSVar20 = this.JNNODDBMNAC.mProductDescription;
                    }
                    pUVar28.text = ppSVar20;
                    if ((uVar22) == false)
                    {
                        pGVar24 = this.KBEKFBCKIEH;
                        UtilityClass.SetActiveSafe(pGVar24, true);
                        if ((AFAOHJBKCCM) == (0))
                        {
                            pUVar28 = this.NLEPHNJCGPH;
                            pTVar11 = TableManager.Instance;
                            pSVar30 = pTVar11.GetDescription("shop0026");
                        }
                        else
                        {
                            var TStack_68 = ServerTimeInfo.GetRemainTime(AFAOHJBKCCM);
                            pUVar28 = this.NLEPHNJCGPH;
                            iVar7 = Inlined.FUN_00fafb4c(TStack_68);
                            TVar25 = TStack_68;
                            if ((iVar7) < (1))
                            {
                                pSVar30 = UIUtilityClass.GetRemainTimeShortText(TVar25);
                            }
                            else
                            {
                                pTVar11 = TableManager.Instance;
                                pSVar30 = pTVar11.GetDescription("common0025");
                                var uVar8 = Inlined.FUN_00fafb4c(TStack_68);
                                pSVar30 = UtilityClass.StrFormat(pSVar30, uVar8);
                            }
                        }
                    }
                    else
                    {
                        uVar2 = (int)this.JNNODDBMNAC.mShopType;
                        if ((this.JNNODDBMNAC.mShopType == Shop_Type.Honor || this.JNNODDBMNAC.mShopType == Shop_Type.Cronous || this.JNNODDBMNAC.mShopType == Shop_Type.Guild)
                            && (this.JNNODDBMNAC.mRepeatPurchaseLimit == 2 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 3 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 4))
                        {
                            pTVar11 = TableManager.Instance;
                            iVar19 = (this.JNNODDBMNAC.mRepeatPurchaseLimit) + (4);
                        }
                        else
                        {
                            pTVar11 = TableManager.Instance;
                            iVar19 = this.JNNODDBMNAC.mRepeatPurchaseLimit;
                        }
                        pSVar30 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iVar19);
                        pSVar30 = pTVar11.GetDescription(pSVar30);
                        pGVar24 = this.KBEKFBCKIEH;
                        bVar5 = string.IsNullOrEmpty(pSVar30);
                        UtilityClass.SetActiveSafe(pGVar24, !bVar5);
                        bVar5 = string.IsNullOrEmpty(pSVar30);
                        if (bVar5)
                        {
                            pUVar28 = this.NLEPHNJCGPH;
                            pSVar30 = string.Empty;
                        }
                        else
                        {
                            iVar19 = this.JNNODDBMNAC.mRepeatPurchaseCount;
                            pUVar28 = this.NLEPHNJCGPH;
                            if ((iVar4) != (IBGOEPGMGBN.mId))
                            {
                                iVar7 = 0;
                            }
                            pSVar30 = UtilityClass.StrFormat_1(pSVar30, iVar19, (iVar19) - (iVar7));
                        }
                    }
                }
                else
                {
                    pUVar29[0].text = this.JNNODDBMNAC.mProductDescription;
                    pUVar29 = this.OMNHENDJLEL;
                    pUVar29[1].text = ppSVar20;
                    iVar19 = (int)this.JNNODDBMNAC.mProductBadge;
                    pUVar28 = this.LPOEJAAIDMB;
                    bVar5 = pUVar28 != null;
                    if (bVar5)
                    {
                        pUVar29 = this.OMNHENDJLEL;
                        pGVar24 = pUVar29[1].gameObject;
                        UtilityClass.SetActiveSafe(pGVar24, (iVar19) != (6));
                        pGVar24 = this.LPOEJAAIDMB.gameObject;
                        UtilityClass.SetActiveSafe(pGVar24, (iVar19) == (6));
                        pUVar29 = this.OMNHENDJLEL;
                        ppSVar21 = ppSVar20;
                        if ((iVar19) == (6))
                        {
                            ppSVar21 = String.Empty;
                        }
                        pUVar29[1].text = ppSVar21;
                        if ((iVar19) != (6))
                        {
                            ppSVar20 = String.Empty;
                        }
                        this.LPOEJAAIDMB.text = ppSVar20;
                        pGVar24 = this.LBIGMBNMKCG;
                        UtilityClass.SetActiveSafe(pGVar24, (iVar19) == (6));
                    }
                    this.OKECODHKCIO.text = string.Empty;
                    if ((uVar22) != false)
                    {
                        uVar2 = (int)this.JNNODDBMNAC.mShopType;
                        if ((this.JNNODDBMNAC.mShopType == Shop_Type.Honor || this.JNNODDBMNAC.mShopType == Shop_Type.Cronous || this.JNNODDBMNAC.mShopType == Shop_Type.Guild)
                            && (this.JNNODDBMNAC.mRepeatPurchaseLimit == 2 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 3 || this.JNNODDBMNAC.mRepeatPurchaseLimit == 4))
                        {
                            pTVar11 = TableManager.Instance;
                            iVar19 = (this.JNNODDBMNAC.mRepeatPurchaseLimit) + (4);
                        }
                        else
                        {
                            pTVar11 = TableManager.Instance;
                            iVar19 = this.JNNODDBMNAC.mRepeatPurchaseLimit;
                        }
                        pSVar30 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iVar19);
                        pSVar30 = pTVar11.GetDescription(pSVar30);
                        pGVar24 = this.KBEKFBCKIEH;
                        bVar5 = string.IsNullOrEmpty(pSVar30);
                        UtilityClass.SetActiveSafe(pGVar24, !bVar5);
                        bVar5 = string.IsNullOrEmpty(pSVar30);
                        if (bVar5)
                        {
                            pUVar28 = this.NLEPHNJCGPH;
                            pSVar30 = string.Empty;
                        }
                        else
                        {
                            iVar19 = this.JNNODDBMNAC.mRepeatPurchaseCount;
                            pUVar28 = this.NLEPHNJCGPH;
                            if ((iVar4) != (IBGOEPGMGBN.mId))
                            {
                                iVar7 = 0;
                            }
                            pSVar30 = UtilityClass.StrFormat_1(pSVar30, iVar19, (iVar19) - (iVar7));
                        }
                    }
                    else
                    {
                        pGVar24 = this.KBEKFBCKIEH;
                        UtilityClass.SetActiveSafe(pGVar24, true);
                        if ((AFAOHJBKCCM) == (0))
                        {
                            pUVar28 = this.NLEPHNJCGPH;
                            pTVar11 = TableManager.Instance;
                            pSVar30 = pTVar11.GetDescription("shop0026");
                        }
                        else
                        {
                            var TStack_68 = ServerTimeInfo.GetRemainTime(AFAOHJBKCCM);
                            pUVar28 = this.NLEPHNJCGPH;
                            iVar7 = Inlined.FUN_00fafb4c(TStack_68);
                            TVar25 = TStack_68;
                            if ((iVar7) < (1))
                            {
                                pSVar30 = UIUtilityClass.GetRemainTimeShortText(TVar25);
                            }
                            else
                            {
                                pTVar11 = TableManager.Instance;
                                pSVar30 = pTVar11.GetDescription("common0025");
                                var uVar8 = Inlined.FUN_00fafb4c(TStack_68);
                                pSVar30 = UtilityClass.StrFormat(pSVar30, uVar8);
                            }
                        }
                    }
                }
            }
            pUVar28.text = pSVar30;
            pUVar28 = this.FEDODHPHIJJ;
            bVar5 = pUVar28 != null;
            if (bVar5)
            {
                var obj = new int[3];
                if ((this.JNNODDBMNAC.mDisplayCondition) < (1))
                {
                    pSVar30 = this.JNNODDBMNAC.mDisplayEndTime;
                    bVar5 = pSVar30.Equals(String.Empty);
                    if (!(bVar5))
                    {
                        pSVar30 = this.JNNODDBMNAC.mDisplayEndTime;
                        pSVar18 = pSVar30.Substring(0, 4);
                        iVar6 = int.Parse(pSVar18);
                        pSVar18 = pSVar30.Substring(4, 2);
                        iVar9 = int.Parse(pSVar18);
                        pSVar30 = pSVar30.Substring(6, 2);
                        iVar10 = int.Parse(pSVar30);
                        var uStack_278_02 = new DateTime();
                        Inlined.FUN_013a39e8(ref uStack_278_02, iVar6, iVar9, iVar10);
                        d2 = ServerTimeInfo.TempGetServerTime();
                        var TStack_78 = uStack_278_02 - d2;
                        var uVar8 = Inlined.FUN_00fafb4c(TStack_78);
                        obj[0] = uVar8;
                        uVar8 = Inlined.FUN_00fafb78(TStack_78);
                        obj[1] = uVar8;
                        uVar8 = Inlined.FUN_00fafbc0(TStack_78);
                        obj[2] = uVar8;
                        TVar25 = TStack_78;
                        bVar5 = TVar25 < TimeSpan.Zero;
                        if (bVar5)
                        {
                            this.FEDODHPHIJJ.text = string.Empty;
                            goto LAB_01dba74c;
                        }
                    }
                    else
                    {
                        this.FEDODHPHIJJ.text = string.Empty;
                    }
                }
                else
                {
                    if ((iVar4) == (IBGOEPGMGBN.mId))
                    {
                        var TStack_70 = ServerTimeInfo.TempGetRemainTimeSpan(INDNKFEEBAG);
                        var uVar8_00 = Inlined.FUN_00fafb4c(TStack_70);
                        obj[0] = uVar8_00;
                        uVar8_00 = Inlined.FUN_00fafb78(TStack_70);
                        obj[1] = uVar8_00;
                        uVar8_00 = Inlined.FUN_00fafbc0(TStack_70);
                        obj[2] = uVar8_00;
                        TVar25 = TStack_70;
                        bVar5 = TVar25 < TimeSpan.Zero;
                        if (bVar5)
                        {
                            this.FEDODHPHIJJ.text = string.Empty;
                            goto LAB_01dba74c;
                        }
                    }

                    // UI_Shop_NormalSlot_Slot__Set_b__22_0
                    TableManager pTVar2;
                    string pSVar3;
                    bool uVar6;
                    string pSVar7;
                    UILabel this_00_00;
                    int uVar8;
                    int iStack_64;

                    pSVar7 = string.Empty;
                    var plVar1 = new String[3];
                    pTVar2 = TableManager.Instance;
                    pSVar3 = pTVar2.GetDescription("common0043");
                    plVar1[0] = pSVar3;
                    pTVar2 = TableManager.Instance;
                    pSVar3 = pTVar2.GetDescription("common0044");
                    plVar1[1] = pSVar3;
                    pTVar2 = TableManager.Instance;
                    if ((pTVar2) != (null))
                    {
                        pSVar3 = pTVar2.GetDescription("common0045");
                        plVar1[2] = pSVar3;
                        uVar8 = 0;
                        while (true)
                        {
                            if (plVar1.Length <= (uVar8))
                            {
                                break;
                            }
                            if ((0) < (obj[uVar8]))
                            {
                                iStack_64 = obj[uVar8];
                                pSVar7 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar7, iStack_64, plVar1[uVar8]);
                            }
                            uVar8 = (uVar8) + (1);
                        }
                        uVar6 = Inlined.FUN_024e61bc(obj[0], 0);
                        if (uVar6)
                        {
                            uVar6 = Inlined.FUN_024e61bc(obj[1], 0);
                            if (uVar6)
                            {
                                uVar6 = Inlined.FUN_024e61bc(obj[2], 0);
                                if (uVar6)
                                {
                                    pTVar2 = TableManager.Instance;
                                    pSVar7 = pTVar2.GetDescription("game_option_097");
                                    pSVar7 = UtilityClass.StrFormat(" {0}", pSVar7);
                                }
                            }
                        }
                        this_00_00 = this.FEDODHPHIJJ;
                        pTVar2 = TableManager.Instance;
                        if ((pTVar2) != (null))
                        {
                            pSVar3 = pTVar2.GetDescription("shop0016");
                            pSVar7 = UtilityClass.StrFormat_1("{0}{1}", pSVar3, pSVar7);
                            if ((this_00_00) != (null))
                            {
                                this_00_00.text = pSVar7;
                                return;
                            }
                        }
                    }
                }
            }
        LAB_01dba74c:
            pTVar11 = TableManager.Instance;
            var uStack_278_03 = pTVar11.GetCommonRscInfoByKeyWithLanguage(this.JNNODDBMNAC.mProductRsc);
            pSVar18 = uStack_278_03.mRsc1_Sprite;
            pSVar30 = uStack_278_03.mRsc1;
            pUVar27 = this.PHLKOKIHKLC;
            pUVar15 = UIUtilityClass.LoadAtlas(pSVar30);
            pUVar27.atlas = pUVar15;
            this.PHLKOKIHKLC.spriteName = pSVar18;
            pUVar27 = this.PHLKOKIHKLC;
            pUVar27.MakePixelPerfect();
            pGVar24 = this.FJKNGFPCBNH.gameObject;
            iVar7 = this.JNNODDBMNAC.mPriceId;
            UtilityClass.SetActiveSafe(pGVar24, ((uVar22) != false) && ((iVar7) != (0)));
            pUVar26 = this.KDCOCEDKADD;
            pUVar26.isEnabled = uVar22;
            var this_05_00 = this.KDCOCEDKADD.GetComponent<UIButtonScale>();
            this_05_00.enabled = uVar22;
            if ((uVar22) == false)
            {
                pUVar28 = this.IPCDBMLNJGI;
                pTVar11 = TableManager.Instance;
                ppSVar20 = "shop0026";
                pSVar30 = pTVar11.GetDescription(ppSVar20);
            }
            else
            {
                iVar7 = this.JNNODDBMNAC.mPriceId;
                if ((iVar7) == (0))
                {
                    var uVar17 = Inlined.FUN_024e61bc(pGVar1.mId, 12000);
                    if (uVar17)
                    {
                        pUVar28 = this.IPCDBMLNJGI;
                        pTVar11 = TableManager.Instance;
                        ppSVar20 = "summon_0114";
                        pSVar30 = pTVar11.GetDescription(ppSVar20);
                    }
                    else
                    {
                        pSVar30 = Inlined.FUN_01b280a4(pGVar1);
                        pSVar18 = UtilityClass.StrFormat_1("{0} {1}", "$", this.JNNODDBMNAC.mPriceValue);
                        pSVar30 = HiveV4Info.GetShopDisplayPrice(pSVar30, pSVar18);
                        pUVar28 = this.IPCDBMLNJGI;
                    }
                }
                else
                {
                    string atlas = string.Empty;
                    if ((iVar7) == (0x36))
                    {
                        pTVar11 = TableManager.Instance;
                        pPVar16 = UserInfo.Instance;
                        pSVar30 = string.Format("small_event_item_{0:D2}", pPVar16.mEventGoodsType);
                        iVar6 = pTVar11.GetCommonRscUID(pSVar30);
                        pTVar11 = TableManager.Instance;
                        uStack_278_03 = pTVar11.GetCommonRscInfo(iVar6);
                        pSVar30 = uStack_278_03.mRsc1_Sprite;
                        atlas = uStack_278_03.mRsc1;
                    }
                    else
                    {
                        pTVar11 = TableManager.Instance;
                        pTVar12 = TableManager.Instance;
                        var uStack_278_04 = pTVar12.GetGoodsTable((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId);
                        var auStack_2b8 = pTVar11.GetCommonRscInfo(uStack_278_04.mReward_ResourceId);
                        pSVar30 = auStack_2b8.mRsc1_Sprite;
                        atlas = auStack_2b8.mRsc1;
                    }
                    pUVar27 = this.FJKNGFPCBNH;
                    pUVar15 = UIUtilityClass.LoadAtlas(atlas);
                    pUVar27.atlas = pUVar15;
                    this.FJKNGFPCBNH.spriteName = pSVar30;
                    pUVar28 = this.IPCDBMLNJGI;
                    pSVar30 = Inlined.FUN_010493b4(this.JNNODDBMNAC.mPriceValue);
                }
            }
            pUVar28.text = pSVar30;
            return;
        }
    }

    public void SetBig(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD)
    {
        GameObject pGVar1;
        Slot this_00;
        ShopStr GStack_240;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this_00 = this.ABMLDPIEEBI;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_00.Set(GStack_240, KECDAHMHGMD);
        pGVar1 = this.BOJINENDKPB.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.KEDBMPDFBKD.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

    public void SetSlot(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD)
    {
        GameObject BGPFPBHEKJL;
        Slot this_00;
        ShopStr GStack_240;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = this.DMCAGBNFMMJ;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_00.Set(GStack_240, KECDAHMHGMD);
        return;
    }

    public void SetSmallLeft(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD)
    {
        GameObject pGVar1;
        Slot this_00;
        ShopStr GStack_240;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.ABMLDPIEEBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_00 = this.BOJINENDKPB;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_00.Set(GStack_240, KECDAHMHGMD);
        pGVar1 = this.KEDBMPDFBKD.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

    public void SetSmallRight(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD)
    {
        GameObject pGVar1;
        Slot this_00;
        ShopStr GStack_240;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.ABMLDPIEEBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_00 = this.KEDBMPDFBKD;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_00.Set(GStack_240, KECDAHMHGMD);
        return;
    }

    public void Init(Transform DMPCKJLPPBC)
    {
        Transform pTVar1;
        GameObject this_00;
        Slot pUVar2;
        Vector3 value;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<Slot>();
        this.DMCAGBNFMMJ = pUVar2;
        this.JJMOAMBLDHO.SetParent(DMPCKJLPPBC);
        pTVar1 = this.JJMOAMBLDHO;
        value = Vector3.one;
        pTVar1.localScale = value;
        return;
    }

    public void InitVertical(Transform DMPCKJLPPBC)
    {
        Transform pTVar1;
        GameObject pGVar2;
        Slot pUVar3;
        Vector3 value;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Goods_Big");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<Slot>();
        this.ABMLDPIEEBI = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Goods_Small_Left");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<Slot>();
        this.BOJINENDKPB = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Goods_Small_Right");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<Slot>();
        this.KEDBMPDFBKD = pUVar3;
        pGVar2 = this.ABMLDPIEEBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.BOJINENDKPB.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.KEDBMPDFBKD.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.JJMOAMBLDHO.SetParent(DMPCKJLPPBC);
        pTVar1 = this.JJMOAMBLDHO;
        value = Vector3.one;
        pTVar1.localScale = value;
        return;
    }

}