using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Shop_Costume_NormalSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private Slot DMCAGBNFMMJ;
    private Slot ABMLDPIEEBI;
    private Slot BOJINENDKPB; 
    private Slot KEDBMPDFBKD;

    public class Slot : MonoBehaviour
    {
        private GameObject JNBBENINIGL;
        private UILabel HMGMLAPEKHK;
        private UILabel PDAGELDNCMF;
        private GameObject KBEKFBCKIEH;
        private UILabel NLEPHNJCGPH;
        private UISprite MPNPAMFFLOE;
        private UISprite PMEAGDLEMMJ;
        private UISprite GGDNKHGICDC;
        private UISprite ALMDDHOLFFM;
        private GameObject HKADFNHLCAJ;
        private UIButton DKPJJKCFKLM;
        private UIButton CAILMBHMNFE;
        private UIButton KKOJHDCCMFL;
        private UILabel IPCDBMLNJGI;
        private UISprite FJKNGFPCBNH;
        private UISprite MHGONPEKLOG;
        private GameDefine.ShopStr JNNODDBMNAC;
        private Action<GameDefine.ShopStr> CFBEMLFHCDL;
        private Action<GameDefine.ShopStr> IMADGLFHCCP;
        private GameObject DKGGLKFAPLH;
        private GameObject FMJDMGIJFLO;

        public void Awake()
        {
            GameObject pGVar1;
            Transform pTVar2;
            UISprite pUVar3;
            Transform pTVar4;
            UILabel pUVar5;
            UIButton pUVar6;
            TableManager pTVar8;
            string pSVar9;
            List<EventDelegate> pLVar10;

            pGVar1 = this.gameObject;
            this.JNBBENINIGL = pGVar1;
            pTVar2 = this.transform;
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.MHGONPEKLOG = pUVar3;
            pTVar4 = pTVar2.Find("Title/Label");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar5;
            pTVar4 = pTVar2.Find("Title/Label_Sub");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            this.PDAGELDNCMF = pUVar5;
            pTVar4 = pTVar2.Find("Purchasing_Limit/Label");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            this.NLEPHNJCGPH = pUVar5;
            pTVar4 = pTVar2.Find("Purchasing_Limit");
            pGVar1 = pTVar4.gameObject;
            this.KBEKFBCKIEH = pGVar1;
            pTVar4 = pTVar2.Find("Group_Goods/Costume");
            pGVar1 = pTVar4.gameObject;
            this.DKGGLKFAPLH = pGVar1;
            pTVar4 = pGVar1.transform;
            pTVar4 = pTVar4.Find("Portrait_Char");
            pUVar3 = pTVar4.GetComponent<UISprite>();
            this.MPNPAMFFLOE = pUVar3;
            pTVar4 = this.DKGGLKFAPLH.transform;
            pTVar4 = pTVar4.Find("Portrait");
            pUVar3 = pTVar4.GetComponent<UISprite>();
            this.PMEAGDLEMMJ = pUVar3;
            pTVar4 = pUVar3.transform;
            pTVar4 = pTVar4.Find("Back");
            pUVar3 = pTVar4.GetComponent<UISprite>();
            this.GGDNKHGICDC = pUVar3;
            pTVar4 = pTVar2.Find("Group_Goods/Background");
            pGVar1 = pTVar4.gameObject;
            this.FMJDMGIJFLO = pGVar1;
            pTVar4 = pGVar1.transform;
            pTVar4 = pTVar4.Find("Portrait");
            pUVar3 = pTVar4.GetComponent<UISprite>();
            this.ALMDDHOLFFM = pUVar3;
            pTVar4 = this.FMJDMGIJFLO.transform;
            pTVar4 = pTVar4.Find("Select");
            pGVar1 = pTVar4.gameObject;
            this.HKADFNHLCAJ = pGVar1;
            pTVar4 = pTVar2.Find("UI_Shop_Costume_Btn_Buy");
            pUVar6 = pTVar4.GetComponent<UIButton>();
            this.DKPJJKCFKLM = pUVar6;
            pTVar4 = pUVar6.transform;
            pTVar4 = pTVar4.Find("Label_Cost");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            this.IPCDBMLNJGI = pUVar5;
            pTVar4 = this.DKPJJKCFKLM.transform;
            pTVar4 = pTVar4.Find("Icon");
            pUVar3 = pTVar4.GetComponent<UISprite>();
            this.FJKNGFPCBNH = pUVar3;
            pLVar10 = this.DKPJJKCFKLM.onClick;
            EventDelegate.Set(pLVar10, ClickBuy);
            pTVar4 = pTVar2.Find("UI_Shop_Costume_Btn_Use");
            pUVar6 = pTVar4.GetComponent<UIButton>();
            this.CAILMBHMNFE = pUVar6;
            pTVar4 = pUVar6.transform;
            pTVar4 = pTVar4.Find("Label_Use");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0083");
            pUVar5.text = pSVar9;
            pTVar2 = pTVar2.Find("UI_Shop_Costume_Btn_Info");
            pUVar6 = pTVar2.GetComponent<UIButton>();
            this.KKOJHDCCMFL = pUVar6;
            pTVar2 = pUVar6.transform;
            pTVar2 = pTVar2.Find("Label_Info");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0073");
            pUVar5.text = pSVar9;
            pLVar10 = this.KKOJHDCCMFL.onClick;
            EventDelegate.Set(pLVar10, ClickInfo);
            return;
        }

        public void ClickBuy()
        {
            ShopStr GStack_130;

            var this_00 = this.CFBEMLFHCDL;
            var auStack_230 = this.JNNODDBMNAC;
            GStack_130 = auStack_230;
            this_00.Invoke(GStack_130);
            return;
        }

        public void ClickInfo()
        {
            ShopStr GStack_130;

            var this_00 = this.IMADGLFHCCP;
            var auStack_230 = this.JNNODDBMNAC;
            GStack_130 = auStack_230;
            this_00.Invoke(GStack_130);
            return;
        }

        public void Set(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD, Action<ShopStr> LBINFBBFDAO)
        {
            ShopStr pGVar1;
            int iVar2;
            int iVar3;
            bool bVar4;
            int iVar5;
            UserInfo this_00;
            TableManager pTVar6;
            string pSVar8;
            UserInfo pPVar9;
            List<CharacterTableStr> this_01;
            UIAtlas pUVar10;
            UIButton this_02;
            TableManager this_03;
            string DHMGBMLFDAK;
            int iVar11;
            string ppSVar12;
            GameObject pGVar15;
            UILabel pUVar16;
            UISprite pUVar17;
            UIButton pUVar18;
            double dVar19;
            BackgroundObj GVar20;
            bool uVar14;

            this.JNNODDBMNAC = IBGOEPGMGBN;
            pGVar1 = this.JNNODDBMNAC;
            this.CFBEMLFHCDL = KECDAHMHGMD;
            this.IMADGLFHCCP = LBINFBBFDAO;
            var x = this.JNBBENINIGL;
            bVar4 = x == null;
            if (bVar4)
            {
                this.Awake();
            }
            pGVar15 = this.JNBBENINIGL;
            UtilityClass.SetActiveSafe(pGVar15, true);
            if ((this.JNNODDBMNAC.mShopType) == Shop_Type.Normal)
            {
                bVar4 = string.IsNullOrEmpty(this.JNNODDBMNAC.mDisplayStartTime);
                if (bVar4)
                {
                    ppSVar12 = "ui_box_4";
                }
                else
                {
                    ppSVar12 = "ui_box_5";
                }
                this.MHGONPEKLOG.spriteName = ppSVar12;
            }
            this_00 = UserInfo.Instance;
            var uStack_380 = this_00.GetShopObj(pGVar1.mId);
            iVar3 = uStack_380.mId;
            iVar2 = uStack_380.mPurchaseCount;
            iVar11 = this.JNNODDBMNAC.mRepeatPurchaseLimit;
            if (((iVar11) == (0)) || ((uStack_380.mPurchaseCount) < (this.JNNODDBMNAC.mRepeatPurchaseCount)))
            {
                var uVar14_00 = this.JNNODDBMNAC.mShopType;
                if ((uVar14_00 == Shop_Type.Honor || uVar14_00 == Shop_Type.Cronous || uVar14_00 == Shop_Type.Guild) && (iVar11 == 2 || iVar11 == 3 || iVar11 == 4))
                {
                    pTVar6 = TableManager.Instance;
                    iVar11 = (this.JNNODDBMNAC.mRepeatPurchaseLimit) + (4);
                }
                else
                {
                    pTVar6 = TableManager.Instance;
                    iVar11 = this.JNNODDBMNAC.mRepeatPurchaseLimit;
                }
                pSVar8 = UtilityClass.StrFormat("shop_repeat_purchase_limit_{0:000}", iVar11);
                pSVar8 = pTVar6.GetDescription(pSVar8);
                pGVar15 = this.KBEKFBCKIEH;
                bVar4 = string.IsNullOrEmpty(pSVar8);
                UtilityClass.SetActiveSafe(pGVar15, !bVar4);
                bVar4 = string.IsNullOrEmpty(pSVar8);
                if (bVar4)
                {
                    pUVar16 = this.NLEPHNJCGPH;
                    pSVar8 = string.Empty;
                }
                else
                {
                    iVar11 = this.JNNODDBMNAC.mRepeatPurchaseCount;
                    pUVar16 = this.NLEPHNJCGPH;
                    if ((iVar3) != (IBGOEPGMGBN.mId))
                    {
                        iVar2 = 0;
                    }
                    var iStack_408 = (iVar11) - (iVar2);
                    pSVar8 = UtilityClass.StrFormat_1(pSVar8, iVar11, iStack_408);
                }
                pUVar16.text = pSVar8;
                uVar14 = true;
            }
            else
            {
                pGVar15 = this.KBEKFBCKIEH;
                UtilityClass.SetActiveSafe(pGVar15, true);
                if ((uStack_380.mRefreshTime) == 0)
                {
                    pUVar16 = this.NLEPHNJCGPH;
                    pTVar6 = TableManager.Instance;
                    pSVar8 = pTVar6.GetDescription("shop0026");
                }
                else
                {
                    var TStack_78 = ServerTimeInfo.TempGetRemainTimeSpan(uStack_380.mRefreshTime);
                    dVar19 = Inlined.FUN_00fafc54(TStack_78);
                    pUVar16 = this.NLEPHNJCGPH;
                    pTVar6 = TableManager.Instance;
                    pSVar8 = pTVar6.GetDescription("common0025");
                    iVar5 = Mathf.CeilToInt((float)dVar19);
                    pSVar8 = UtilityClass.StrFormat(pSVar8, iVar5);
                }
                pUVar16.text = pSVar8;
                uVar14 = false;
            }
            pTVar6 = TableManager.Instance;
            var uStack_380_00 = pTVar6.GetCommonRscInfoByKeyWithLanguage(this.JNNODDBMNAC.mProductRsc);
            pGVar15 = this.PDAGELDNCMF.gameObject;
            pGVar15.SetActive(false);
            if ((IBGOEPGMGBN.mShopTabTmp) == (0x15))
            {
                pPVar9 = UserInfo.Instance;
                bVar4 = pPVar9.mDicBackgroundObjList.ContainsKey(IBGOEPGMGBN.mBackground);
                pGVar15 = this.DKPJJKCFKLM.gameObject;
                pGVar15.SetActive(!bVar4);
                if (!bVar4 == (false))
                {
                    pPVar9 = UserInfo.Instance;
                    GVar20 = pPVar9.mDicBackgroundObjList[IBGOEPGMGBN.mBackground];
                    pGVar15 = this.CAILMBHMNFE.gameObject;
                    pGVar15.SetActive(GVar20.mUse);
                    pGVar15 = this.KKOJHDCCMFL.gameObject;
                    pGVar15.SetActive(!GVar20.mUse);
                    pGVar15 = this.HKADFNHLCAJ;
                    bVar4 = GVar20.mUse != false;
                }
                else
                {
                    pGVar15 = this.CAILMBHMNFE.gameObject;
                    pGVar15.SetActive(false);
                    pGVar15 = this.KKOJHDCCMFL.gameObject;
                    pGVar15.SetActive(false);
                    pGVar15 = this.HKADFNHLCAJ;
                    bVar4 = false;
                }
                pGVar15.SetActive(bVar4);
                pGVar15 = this.DKGGLKFAPLH.gameObject;
                pGVar15.SetActive(false);
                pUVar17 = this.ALMDDHOLFFM;
                pUVar10 = UIUtilityClass.LoadAtlas(uStack_380_00.mRsc1);
                pUVar17.atlas = pUVar10;
                this.ALMDDHOLFFM.spriteName = uStack_380_00.mRsc1_Sprite;
                pGVar15 = this.FMJDMGIJFLO.gameObject;
                pGVar15.SetActive(true);
                this.HMGMLAPEKHK.text = this.JNNODDBMNAC.mProductTitle;
            }
            else
            {
                pGVar15 = this.DKPJJKCFKLM.gameObject;
                pGVar15.SetActive(true);
                pGVar15 = this.CAILMBHMNFE.gameObject;
                pGVar15.SetActive(false);
                pGVar15 = this.KKOJHDCCMFL.gameObject;
                pGVar15.SetActive(false);
                pGVar15 = this.FMJDMGIJFLO.gameObject;
                pGVar15.SetActive(false);
                pUVar17 = this.PMEAGDLEMMJ;
                pUVar10 = UIUtilityClass.LoadAtlas(uStack_380_00.mRsc1);
                pUVar17.atlas = pUVar10;
                this.PMEAGDLEMMJ.spriteName = uStack_380_00.mRsc1_Sprite;
                pUVar17 = this.GGDNKHGICDC;
                pTVar6 = TableManager.Instance;
                var GStack_1a8 = pTVar6.GetEquipmentCostumeTable(this.JNNODDBMNAC.mCostume);
                pSVar8 = UIUtilityClass.GetSpriteName_EquipBackground((GStack_1a8.mGrade) + (-(1)));
                pUVar17.spriteName = pSVar8;
                pGVar15 = this.DKGGLKFAPLH.gameObject;
                pGVar15.SetActive(true);
                pTVar6 = TableManager.Instance;
                var auStack_1f8 = pTVar6.GetEquipmentCostumeTable(this.JNNODDBMNAC.mCostume);
                var uStack_208 = auStack_1f8;
                var auStack_2c8 = uStack_208;
                var auStack_278 = UtilityClass.ChangeToInitEquipmentCostumeStr(auStack_2c8);
                var uStack_a0 = auStack_278;
                pTVar6 = TableManager.Instance;
                this_01 = pTVar6.GetCharacterTableListByGroupId(auStack_1f8.mCharGroup);
                var uStack_380_01 = this_01[0];
                var GStack_158 = uStack_380_01;
                var auStack_430 = uStack_a0;
                CharRscTableStr iStack_408 = new();
                Inlined.FUN_01a25648(ref iStack_408, GStack_158, auStack_430);
                UIUtilityClass.SetSprite(iStack_408.mPortraitSprite, this.MPNPAMFFLOE);
                this.HMGMLAPEKHK.text = GStack_158.mCharNameStr;
                this.PDAGELDNCMF.text = this.JNNODDBMNAC.mProductTitle;
                pGVar15 = this.PDAGELDNCMF.gameObject;
                pGVar15.SetActive(true);
            }
            pGVar15 = this.FJKNGFPCBNH.gameObject;
            iVar2 = this.JNNODDBMNAC.mPriceId;
            UtilityClass.SetActiveSafe(pGVar15, ((uVar14) != false) && ((iVar2) != (0)));
            pUVar18 = this.DKPJJKCFKLM;
            pUVar18.isEnabled = uVar14;
            var this_02_00 = this.DKPJJKCFKLM.GetComponent<UIButtonScale>();
            this_02_00.enabled = uVar14;
            if ((uVar14) == false)
            {
                pUVar16 = this.IPCDBMLNJGI;
                pTVar6 = TableManager.Instance;
                ppSVar12 = "shop0026";
                pSVar8 = pTVar6.GetDescription(ppSVar12);
            }
            else
            {
                if ((this.JNNODDBMNAC.mPriceId) == (0))
                {
                    var uVar13 = Inlined.FUN_024e61bc(pGVar1.mId, 12000);
                    if (uVar13)
                    {
                        pUVar16 = this.IPCDBMLNJGI;
                        pTVar6 = TableManager.Instance;
                        ppSVar12 = "summon_0114";
                        pSVar8 = pTVar6.GetDescription(ppSVar12);
                    }
                    else
                    {
                        pSVar8 = Inlined.FUN_01b280a4(pGVar1);
                        DHMGBMLFDAK = UtilityClass.StrFormat_1("{0} {1}", "$", this.JNNODDBMNAC.mPriceValue);
                        pSVar8 = HiveV4Info.GetShopDisplayPrice(pSVar8, DHMGBMLFDAK);
                        pUVar16 = this.IPCDBMLNJGI;
                    }
                }
                else
                {
                    pTVar6 = TableManager.Instance;
                    this_03 = TableManager.Instance;
                    var uStack_380_02 = this_03.GetGoodsTable((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId);
                    var iStack_408 = pTVar6.GetCommonRscInfo(uStack_380_02.mReward_ResourceId);
                    pUVar17 = this.FJKNGFPCBNH;
                    pUVar10 = UIUtilityClass.LoadAtlas(iStack_408.mRsc1);
                    pUVar17.atlas = pUVar10;
                    this.FJKNGFPCBNH.spriteName = iStack_408.mRsc1_Sprite;
                    pUVar16 = this.IPCDBMLNJGI;
                    pSVar8 = Inlined.FUN_010493b4(this.JNNODDBMNAC.mPriceValue);
                }
            }
            pUVar16.text = pSVar8;
            return;
        }
    }

    public void SetSlot(ShopStr IBGOEPGMGBN, Action<ShopStr> KECDAHMHGMD, Action<ShopStr> KKAIJPHBLOP)
    {
        GameObject BGPFPBHEKJL;
        Slot this_00;
        ShopStr GStack_240;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = this.DMCAGBNFMMJ;
        var auStack_140 = IBGOEPGMGBN;
        GStack_240 = auStack_140;
        this_00.Set(GStack_240, KECDAHMHGMD, KKAIJPHBLOP);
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
}