using Goto;
using hive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Purchase_Popup : BaseSubUI
{
    private GameObject[] LEOLINFHPJO;
    private SmallType LAOFFODPBKL;
    private NormalType BLDPCCDLFJB;
    private BigType BOJNOJPLKGF;
    private BigBannerType FEBPFEPJLDE;
    private BigBannerType AIJECLKAAFE;
    private Action BIHIAPIOELA;
    private List<GameDefine.EquipmentObj> BLANLADLAAE;
    private List<GameDefine.RewardItemObj> NMEDMHLPIKE;
    private long EBOBKAHMKOI;

    public enum Type
    {
        None = 0,
        Small = 1,
        Normal = 2,
        BigBanner = 3,
        Big = 4,
        BigNoBanner = 5
    }

    private class SmallType : MonoBehaviour
    {
        protected Transform JJMOAMBLDHO;
        private UILabel JCBJKCEEDOC;
        private UILabel JPJLFHGDGDK;
        private UILabel LEHADKMPAMA;
        private UISprite LHKJFHKPHPN;
        private UILabel HMGMLAPEKHK;
        protected GameDefine.ShopStr JNNODDBMNAC;
        protected Action FIODKKOBOBK;
        protected Action<GameDefine.ShopStr> CEAPFGCMEHH;
        protected Action AKCKCOLMIGD;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            UIButton pUVar4;
            Callback pEVar5;
            TableManager pTVar6;
            string pSVar7;
            List<EventDelegate> pLVar8;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Title/Label_Title");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Contents");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.JCBJKCEEDOC = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Contents/Label_Cost/Icon");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.LHKJFHKPHPN = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Contents/Label_Cost");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.JPJLFHGDGDK = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Contents/Label_Cost_inApp");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.LEHADKMPAMA = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Button_No");
            pUVar4 = pTVar1.GetComponent<UIButton>();
            pLVar8 = pUVar4.onClick;
            EventDelegate.Set(pLVar8, this.ClickCancel);
            pTVar1 = this.JJMOAMBLDHO.Find("Button_Ok");
            pUVar4 = pTVar1.GetComponent<UIButton>();
            pLVar8 = pUVar4.onClick;
            EventDelegate.Set(pLVar8, this.ClickPurchase);
            pTVar1 = this.JJMOAMBLDHO.Find("Button_No/Label_No");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("common0008");
            pUVar2.text = pSVar7;
            pTVar1 = this.JJMOAMBLDHO.Find("Button_Ok/Label_Ok");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("shop0046");
            pUVar2.text = pSVar7;
            pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("shop0022");
            pUVar2.text = pSVar7;
            return;
        }

        public void ClickCancel()
        {
            if ((this.FIODKKOBOBK) != (null))
            {
                this.FIODKKOBOBK.Invoke();
                return;
            }
            return;
        }

        public void ClickPurchase()
        {
            string message;
            ShopStr GStack_130;

            if ((this.AKCKCOLMIGD) != (null))
            {
                this.AKCKCOLMIGD.Invoke();
                return;
            }
            message = string.Concat("UI_Shop_Purchase_Popup::ì??í?? êµ¬ë§¤ id=", this.JNNODDBMNAC.mId);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            var this_00 = this.CEAPFGCMEHH;
            if ((this_00) != (null))
            {
                var auStack_230 = this.JNNODDBMNAC;
                GStack_130 = auStack_230;
                this_00.Invoke(GStack_130);
            }
            return;
        }

        public void Set(UI_Shop_Purchase_Popup.Type LJNMLCDBPNL, ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            ShopStr pGVar1;
            int iVar2;
            int uVar3;
            int iVar5;
            int iVar6;
            TableManager pTVar7;
            List<RewardTableStr> this_00;
            GameObject BGPFPBHEKJL;
            UserInfo pPVar9;
            string pSVar10;
            UIAtlas LNENGBAHBKI;
            string pSVar11;
            UILabel pUVar12;
            UISprite this_01;
            string pSVar13;
            PackageStr GVar14;

            this.JNNODDBMNAC = IBGOEPGMGBN;
            pGVar1 = this.JNNODDBMNAC;
            this.FIODKKOBOBK = HAJDHAGNGOK;
            this.CEAPFGCMEHH = CDALOKJDOGH;
            pTVar7 = TableManager.Instance;
            GVar14 = pTVar7.GetPackageTable(this.JNNODDBMNAC.mPackageId);
            var GStack_78 = GVar14.mRewards[0];
            iVar5 = GStack_78.mRewardTableID;
            pTVar7 = TableManager.Instance;
            this_00 = pTVar7.GetRewardTable(iVar5);
            var auStack_c8 = this_00[0];
            iVar5 = auStack_c8.mReward_value;
            if (((pGVar1.mId) == (0x5211)) || ((pGVar1.mId) == (0x2b00)))
            {
                pTVar7 = TableManager.Instance;
                iVar6 = pTVar7.GetTableId(this.JNNODDBMNAC.mPackageId);
                pTVar7 = TableManager.Instance;
                var auStack_c8_00 = pTVar7.GetItemBoostInfo(iVar6);
                pUVar12 = this.HMGMLAPEKHK;
                pSVar13 = this.JNNODDBMNAC.mProductTitle;
                pSVar13 = string.Format(pSVar13, auStack_c8_00.mHourTime);
            }
            else
            {
                pUVar12 = this.HMGMLAPEKHK;
                pSVar13 = this.JNNODDBMNAC.mProductTitle;
            }
            pUVar12.text = pSVar13;
            BGPFPBHEKJL = this.LHKJFHKPHPN.gameObject;
            iVar2 = this.JNNODDBMNAC.mPriceId;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar2) != (0));
            if ((this.JNNODDBMNAC.mPriceId) != (0))
            {
                pTVar7 = TableManager.Instance;
                var auStack_c8_01 = pTVar7.GetGoodsTable((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId);
                if (((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId) == EGAME_GOODS_TYPE.EVENT_CASH)
                {
                    pTVar7 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    pSVar13 = string.Format("event_item_{0:D2}", pPVar9.mEventGoodsType);
                    iVar6 = pTVar7.GetCommonRscUID(pSVar13);
                    pTVar7 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    pSVar13 = string.Format("event_item_{0:D2}", pPVar9.mEventGoodsType);
                    pTVar7.GetDescription(pSVar13);
                    pTVar7 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    pSVar13 = string.Format("event_item_description_{0:D2}", pPVar9.mEventGoodsType);
                    pTVar7.GetDescription(pSVar13);
                    pTVar7 = TableManager.Instance;
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    iVar6 = auStack_c8_01.mReward_ResourceId;
                }
                var auStack_c8_02 = pTVar7.GetCommonRscInfo(iVar6);
                pSVar13 = auStack_c8_02.mRsc1;
                this_01 = this.LHKJFHKPHPN;
                LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar13);
                this_01.atlas = LNENGBAHBKI;
                this.LHKJFHKPHPN.spriteName = auStack_c8_02.mRsc1_Sprite;
                if (((pGVar1.mId) == (0x5211)) || ((pGVar1.mId) == (0x2b00)))
                {
                    pTVar7 = TableManager.Instance;
                    iVar6 = pTVar7.GetTableId(this.JNNODDBMNAC.mPackageId);
                    pTVar7 = TableManager.Instance;
                    var auStack_c8_03 = pTVar7.GetItemBoostInfo(iVar6);
                    pUVar12 = this.JCBJKCEEDOC;
                    pTVar7 = TableManager.Instance;
                    pSVar13 = pTVar7.GetDescription("shop0042");
                    pSVar11 = this.JNNODDBMNAC.mProductTitle;
                    pSVar11 = UtilityClass.StrFormat(pSVar11, auStack_c8_03.mHourTime);
                }
                else
                {
                    pUVar12 = this.JCBJKCEEDOC;
                    pTVar7 = TableManager.Instance;
                    pSVar13 = pTVar7.GetDescription("shop0042");
                    pTVar7 = TableManager.Instance;
                    pSVar11 = pTVar7.GetDescription(auStack_c8.mTitle);
                }
                pSVar13 = UtilityClass.StrFormat_1(pSVar13, pSVar11, iVar5);
                pUVar12.text = pSVar13;
                pUVar12 = this.JPJLFHGDGDK;
                pSVar13 = UtilityClass.StrFormat("x {0}", JNNODDBMNAC.mPriceValue);
                pUVar12.text = pSVar13;
                pUVar12 = this.LEHADKMPAMA;
                pSVar13 = string.Empty;
                pUVar12.text = pSVar13;
                return;
            }
            this.JPJLFHGDGDK.text = string.Empty;
            uVar3 = this.JNNODDBMNAC.mShopTabTmp;
            if (((uVar3) < (5)) && ((uVar3) != (1)))
            {
                if ((LJNMLCDBPNL) != (UI_Shop_Purchase_Popup.Type.Small))
                {
                    if (((pGVar1.mId) == (0x5211)) || ((pGVar1.mId) == (0x2b00)))
                    {
                        pTVar7 = TableManager.Instance;
                        iVar6 = pTVar7.GetTableId(this.JNNODDBMNAC.mPackageId);
                        pTVar7 = TableManager.Instance;
                        var auStack_c8_04 = pTVar7.GetItemBoostInfo(iVar6);
                        pUVar12 = this.JCBJKCEEDOC;
                        pTVar7 = TableManager.Instance;
                        pSVar13 = pTVar7.GetDescription("shop0042");
                        pSVar11 = this.JNNODDBMNAC.mProductTitle;
                        pSVar11 = UtilityClass.StrFormat(pSVar11, auStack_c8_04.mHourTime);
                        pSVar13 = UtilityClass.StrFormat_1(pSVar13, pSVar11, iVar5);
                        pUVar12.text = pSVar13;
                    }
                    else
                    {
                        pUVar12 = this.JCBJKCEEDOC;
                        pTVar7 = TableManager.Instance;
                        pSVar13 = pTVar7.GetDescription("shop0042");
                        pTVar7 = TableManager.Instance;
                        pSVar11 = pTVar7.GetDescription(auStack_c8.mTitle);
                        pSVar13 = UtilityClass.StrFormat_1(pSVar13, pSVar11, iVar5);
                        pUVar12.text = pSVar13;
                    }
                    pUVar12 = this.LEHADKMPAMA;
                    pTVar7 = TableManager.Instance;
                    pSVar13 = pTVar7.GetDescription("shop0048");
                    pSVar11 = Inlined.FUN_01b280a4(pGVar1);
                    pSVar10 = UtilityClass.StrFormat("${0}", JNNODDBMNAC.mPriceValue);
                    pSVar11 = HiveV4Info.GetShopDisplayPrice(pSVar11, pSVar10);
                    pSVar13 = UtilityClass.StrFormat(pSVar13, pSVar11);
                    pUVar12.text = pSVar13;
                    return;
                }
            }
            else if ((LJNMLCDBPNL != UI_Shop_Purchase_Popup.Type.Small) || (uVar3 != 0x14))
            {
                if (((pGVar1.mId) == (0x5211)) || ((pGVar1.mId) == (0x2b00)))
                {
                    pTVar7 = TableManager.Instance;
                    iVar6 = pTVar7.GetTableId(this.JNNODDBMNAC.mPackageId);
                    pTVar7 = TableManager.Instance;
                    var auStack_c8_04 = pTVar7.GetItemBoostInfo(iVar6);
                    pUVar12 = this.JCBJKCEEDOC;
                    pTVar7 = TableManager.Instance;
                    pSVar13 = pTVar7.GetDescription("shop0042");
                    pSVar11 = this.JNNODDBMNAC.mProductTitle;
                    pSVar11 = UtilityClass.StrFormat(pSVar11, auStack_c8_04.mHourTime);
                    pSVar13 = UtilityClass.StrFormat_1(pSVar13, pSVar11, iVar5);
                    pUVar12.text = pSVar13;
                }
                else
                {
                    pUVar12 = this.JCBJKCEEDOC;
                    pTVar7 = TableManager.Instance;
                    pSVar13 = pTVar7.GetDescription("shop0042");
                    pTVar7 = TableManager.Instance;
                    pSVar11 = pTVar7.GetDescription(auStack_c8.mTitle);
                    pSVar13 = UtilityClass.StrFormat_1(pSVar13, pSVar11, iVar5);
                    pUVar12.text = pSVar13;
                }
                pUVar12 = this.LEHADKMPAMA;
                pTVar7 = TableManager.Instance;
                pSVar13 = pTVar7.GetDescription("shop0048");
                pSVar11 = Inlined.FUN_01b280a4(pGVar1);
                pSVar10 = UtilityClass.StrFormat("${0}", JNNODDBMNAC.mPriceValue);
                pSVar11 = HiveV4Info.GetShopDisplayPrice(pSVar11, pSVar10);
                pSVar13 = UtilityClass.StrFormat(pSVar13, pSVar11);
                pUVar12.text = pSVar13;
                return;
            }
            pUVar12 = this.JCBJKCEEDOC;
            pTVar7 = TableManager.Instance;
            pSVar13 = pTVar7.GetDescription("shop0048");
            pSVar11 = Inlined.FUN_01b280a4(pGVar1);
            pSVar10 = UtilityClass.StrFormat("${0}", JNNODDBMNAC.mPriceValue);
            pSVar11 = HiveV4Info.GetShopDisplayPrice(pSVar11, pSVar10);
            pSVar13 = UtilityClass.StrFormat(pSVar13, pSVar11);
            pUVar12.text = pSVar13;
            pUVar12 = this.LEHADKMPAMA;
            pSVar13 = string.Empty;
            pUVar12.text = pSVar13;
            return;
        }
    }

    private class NormalType : SmallType
    {
        private UILabel CPJBNAHENGN;

        public new void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            TableManager pTVar3;
            string pSVar4;

            base.Awake();
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Goods/DescriptionBox/Label_Contents");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.CPJBNAHENGN = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Button_No/Label_No");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0008");
            pUVar2.text = pSVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Button_Ok/Label_Ok");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("shop0046");
            pUVar2.text = pSVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Title/Label_Title");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("shop0022");
            pUVar2.text = pSVar4;
            return;
        }

        public new void Set(UI_Shop_Purchase_Popup.Type LJNMLCDBPNL, ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            int iVar2;
            TableManager pTVar3;
            List<RewardTableStr> this_00;
            List<RewardTableStr> collection;
            TableManager this_01;
            List<InnerPackageDataStr> this_02;
            UILabel this_03;
            int index;
            PackageStr GVar4;
            string pSStack_210;

            var GStack_160 = IBGOEPGMGBN;
            base.Set(LJNMLCDBPNL, GStack_160, HAJDHAGNGOK, CDALOKJDOGH);
            pTVar3 = TableManager.Instance;
            GVar4 = pTVar3.GetPackageTable(this.JNNODDBMNAC.mPackageId);
            this_02 = GVar4.mRewards;
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar2 = this_02.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                var auStack_240_00 = this_02[index];
                iVar2 = auStack_240_00.mRewardTableID;
                pTVar3 = TableManager.Instance;
                collection = pTVar3.GetRewardTable(iVar2);
                this_00.AddRange(collection);
                index = (index) + (1);
            }
            var auStack_240 = this_00[0];
            if (auStack_240.mType == EGAME_GOODS_TYPE.CHAR)
            {
                this_03 = this.CPJBNAHENGN;
                pTVar3 = TableManager.Instance;
                var GStack_188 = this_00[0];
                var auStack_240_00 = pTVar3.GetCharacterTable(GStack_188.mRewardID);
                pSStack_210 = auStack_240_00.mCharInfoStr;
            }
            else
            {
                auStack_240 = this_00[0];
                if (auStack_240.mType == EGAME_GOODS_TYPE.ITEM)
                {
                    this_03 = this.CPJBNAHENGN;
                    pTVar3 = TableManager.Instance;
                    var GStack_188 = this_00[0];
                    var auStack_240_00 = pTVar3.GetItemInfo(GStack_188.mRewardID);
                    pSStack_210 = auStack_240_00.mDescriptionStr;
                }
                else
                {
                    auStack_240 = this_00[0];
                    if (auStack_240.mType == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        this_03 = this.CPJBNAHENGN;
                        pTVar3 = TableManager.Instance;
                        var GStack_188 = this_00[0];
                        var auStack_240_00 = pTVar3.GetEquipmentMainTable(GStack_188.mRewardID);
                        pSStack_210 = auStack_240_00.mNameDesStr;
                    }
                    else
                    {
                        auStack_240 = this_00[0];
                        this_03 = this.CPJBNAHENGN;
                        if (auStack_240.mType == EGAME_GOODS_TYPE.COSTUME)
                        {
                            pTVar3 = TableManager.Instance;
                            this_01 = TableManager.Instance;
                            var GStack_188 = this_00[0];
                            var auStack_240_00 = this_01.GetEquipmentCostumeTable(GStack_188.mRewardID);
                            pSStack_210 = pTVar3.GetDescription(auStack_240_00.mDescDetail);
                        }
                        else
                        {
                            pTVar3 = TableManager.Instance;
                            var GStack_188 = this_00[0];
                            var auStack_240_00 = pTVar3.GetGoodsTable(GStack_188.mType);
                            pSStack_210 = auStack_240_00.mDescriptionStr;
                        }
                    }
                }
            }
            if ((this_03) != (null))
            {
                this_03.text = pSStack_210;
                return;
            }
        }
    }

    private class BigType : MonoBehaviour
    {
        private UISprite PHLKOKIHKLC;
        private UILabel HMGMLAPEKHK;
        private UILabel CPJBNAHENGN;
        private UI_UPGridReuse KNLGJKILICE;
        private UISprite LHKJFHKPHPN;
        private UILabel JCBJKCEEDOC;
        private UILabel OBKBLLDCONM;
        protected Action FIODKKOBOBK;
        protected Action<GameDefine.ShopStr> CEAPFGCMEHH;
        private GameDefine.ShopStr JNNODDBMNAC;
        private GameDefine.PackageStr OJJJIGHDHDK;
        private List<GameDefine.RewardTableStr> NMEDMHLPIKE;

        private class Slot : MonoBehaviour
        {
            private UILabel FMCJMAKIBAM;
            private UI_Shop.ShopGoodsIcon MIEMIHOHCDJ;
            private UI_UPScrollViewReuse IHNKHGMGELB;
            private UIEventTrigger FNMCEJAGEGL;

            public void Awake()
            {
                Transform pTVar1;
                Transform this_00;
                UILabel pUVar2;
                GameObject this_01;
                UI_Shop.ShopGoodsIcon pUVar3;
                UI_UPScrollViewReuse pUVar4;
                UIEventTrigger pUVar5;

                pTVar1 = this.transform;
                this_00 = pTVar1.Find("Label_Contents");
                pUVar2 = this_00.GetComponent<UILabel>();
                this.FMCJMAKIBAM = pUVar2;
                pTVar1 = pTVar1.Find("Goods");
                this_01 = pTVar1.gameObject;
                pUVar3 = this_01.AddComponent<UI_Shop.ShopGoodsIcon>();
                this.MIEMIHOHCDJ = pUVar3;
                pUVar4 = this.GetComponentInParent<UI_UPScrollViewReuse>();
                this.IHNKHGMGELB = pUVar4;
                pUVar5 = this.MIEMIHOHCDJ.GetComponent<UIEventTrigger>();
                this.FNMCEJAGEGL = pUVar5;
                return;
            }

            public void DoLongTouch(Action CDLJJDOFOEG)
            {
                bool bVar1;
                UPTutorialManager pUVar2;
                bVar1 = this.IHNKHGMGELB.isDragging;
                if (!(bVar1))
                {
                    pUVar2 = UPTutorialManager.Instance;
                    bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                    if (bVar1)
                    {
                        pUVar2 = UPTutorialManager.Instance;
                        pUVar2.CheckToInput(Tutorial.Enum.InputType.LongTouch);
                        CDLJJDOFOEG.Invoke();
                        return;
                    }
                }
                return;
            }

            public void Set(ShopStr IBGOEPGMGBN, PackageStr FMLOIIPLKDO, RewardTableStr FGIDDIALBHN, int IDMNGAEOCBB, bool PMKIDCHCMHJ)
            {
                int iVar1;
                int iVar4;
                TableManager pTVar5;
                string pSVar6;
                List<InnerPackageDataStr> this_02;
                string pSVar7;
                string IBCMBJBAJOD;
                string pSVar8;
                int iVar9;
                List<InnerPackageDataStr> this_03;
                UILabel pUVar11;
                UI_Shop.ShopGoodsIcon pUVar12;
                List<EventDelegate> GKMEFHBPPKM;
                PackageStr GVar13;
                GoodsStr GStack_388;
                ItemTableStr GStack_340;
                EquipmentMainStr GStack_2f0;
                CharacterTableStr GStack_288;

                this_03 = FMLOIIPLKDO.mRewards;
                pSVar8 = "x";
                var uVar2 = FGIDDIALBHN.mType;
                if ((uVar2) == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118 = pTVar5.GetEquipmentMainTable(FGIDDIALBHN.mRewardID);
                    var equipTable = GStack_118;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = equipTable;
                    GStack_2f0 = aiStack_1d0;
                    pUVar12.SetEquip(GStack_2f0, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            EquipmentMainStr GStack_f0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_88 = equipTable;
                            GStack_f0 = auStack_88;
                            this_01.Set_3(GStack_f0);
                            return;
                        });
                        return;
                    });
                }
                else if (uVar2 == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118 = pTVar5.GetItemInfo(FGIDDIALBHN.mRewardID);
                    var itemTable = GStack_118;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = itemTable;
                    GStack_340 = aiStack_1d0;
                    pUVar12.SetItem(GStack_340, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            ItemTableStr GStack_c0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_70 = itemTable;
                            GStack_c0 = auStack_70;
                            this_01.Set_1(GStack_c0);
                            return;
                        });
                        return;
                    });
                }
                else if (uVar2 == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118 = pTVar5.GetCharacterTable(FGIDDIALBHN.mRewardID);
                    var charTable = GStack_118;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = charTable;
                    GStack_288 = aiStack_1d0;
                    pUVar12.SetChar(GStack_288, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            int EEMBMICGNJJ;
                            Vector3 value;
                            UIManager this_00;
                            UI_Popup_PlayerInfo this_01;
                            Transform this_02;
                            Vector3 VStack_1c0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                            EEMBMICGNJJ = charTable.mID;
                            this_01.Init(EEMBMICGNJJ, 1, false, new());
                            this_02 = this_01.transform;
                            VStack_1c0 = new(0.0f, 0.0f, -(10.0f));
                            if ((this_02) != (null))
                            {
                                value.z = VStack_1c0.z;
                                value.x = VStack_1c0.x;
                                value.y = VStack_1c0.y;
                                this_02.localPosition = value;
                                return;
                            }
                        });
                        return;
                    });
                }
                else
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118 = pTVar5.GetGoodsTable(FGIDDIALBHN.mType);
                    var goodsTable = GStack_118;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = goodsTable;
                    GStack_388 = aiStack_1d0;
                    pUVar12.SetGoods(GStack_388, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            GoodsStr GStack_b0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_68 = goodsTable;
                            GStack_b0 = auStack_68;
                            this_01.Set(GStack_b0);
                            return;
                        });
                        return;
                    });
                }
                pUVar11 = this.FMCJMAKIBAM;
                if ((IBGOEPGMGBN.mOfferCount) < (2))
                {
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                    pSVar6 = UtilityClass.StrFormat("{0}", pSVar6);
                    pUVar11.text = pSVar6;
                    if (!(PMKIDCHCMHJ))
                    {
                        this_02 = this_03;
                        iVar9 = IDMNGAEOCBB;
                        goto LAB_01dcc938;
                    }
                }
                else
                {
                    if (!(PMKIDCHCMHJ))
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                        pTVar5 = TableManager.Instance;
                        pSVar7 = pTVar5.GetDescription("shop0049");
                        pSVar6 = UtilityClass.StrFormat_1("{1} {0}", pSVar6, pSVar7);
                        pUVar11.text = pSVar6;
                        this_02 = this_03;
                        iVar9 = IDMNGAEOCBB;
                        goto LAB_01dcc938;
                    }
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription("shop0043");
                    pSVar6 = UtilityClass.StrFormat_1("{1} {0}", pSVar6, pSVar7);
                    pUVar11.text = pSVar6;
                }
                pTVar5 = TableManager.Instance;
                GVar13 = pTVar5.GetPackageTable(IBGOEPGMGBN.mDailyPackageId);
                iVar4 = this_03.Count;
                this_02 = GVar13.mRewards;
                iVar9 = (IDMNGAEOCBB) - (iVar4);
            LAB_01dcc938:
                var GStack_118_00 = this_02[iVar9];
                iVar9 = GStack_118_00.mRewardValue;
                pUVar11 = this.FMCJMAKIBAM;
                pSVar7 = pUVar11.text;
                pSVar6 = "{0}{1} x{2}";
                iVar1 = FGIDDIALBHN.mReward_value;
                if ((iVar9) == (1))
                {
                    pSVar6 = "{0} {2}{1}";
                    pSVar8 = UtilityClass.StrFormat_2(pSVar6, pSVar7, iVar1, pSVar8);
                }
                else
                {
                    IBCMBJBAJOD = string.Empty;
                    if ((iVar1) != (1))
                    {
                        IBCMBJBAJOD = Inlined.FUN_024e61d4(FGIDDIALBHN.mReward_value);
                    }
                    var GStack_118_01 = this_03[IDMNGAEOCBB];
                    pSVar8 = UtilityClass.StrFormat_2(pSVar6, pSVar7, IBCMBJBAJOD, GStack_118_01.mRewardValue);
                }
                pUVar11.text = pSVar8;
                return;
            }
        }

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            UISprite pUVar3;
            UILabel pUVar4;
            UI_UPGridReuse pUVar5;
            UIButton pUVar5_1;
            TableManager pTVar7;
            string pSVar8;
            List<EventDelegate> pLVar9;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("DescriptionBox/Icon_Goods");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.PHLKOKIHKLC = pUVar3;
            pTVar2 = pTVar1.Find("DescriptionBox/Label_Title");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar4;
            pTVar2 = pTVar1.Find("DescriptionBox/Label_Description");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.CPJBNAHENGN = pUVar4;
            pTVar2 = pTVar1.Find("Button_Ok/Icon");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.LHKJFHKPHPN = pUVar3;
            pTVar2 = pTVar1.Find("Button_Ok/Label_Cost");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.JCBJKCEEDOC = pUVar4;
            pTVar2 = pTVar1.Find("Button_Ok/Label_Cost_2");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.OBKBLLDCONM = pUVar4;
            pTVar2 = pTVar1.Find("List/Scroll View/Grid");
            pUVar5 = pTVar2.GetComponent<UI_UPGridReuse>();
            this.KNLGJKILICE = pUVar5;
            pUVar5.InitSlots<Slot>(this.InitSlots);
            pTVar2 = pTVar1.Find("Button_Ok");
            pUVar5_1 = pTVar2.GetComponent<UIButton>();
            pLVar9 = pUVar5_1.onClick;
            EventDelegate.Set(pLVar9, this.ClickPurchase);
            pTVar2 = pTVar1.Find("Button_No");
            pUVar5_1 = pTVar2.GetComponent<UIButton>();
            pLVar9 = pUVar5_1.onClick;
            EventDelegate.Set(pLVar9, this.ClickCancel);
            pTVar2 = pTVar1.Find("Button_No/Label_No");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("common0008");
            pUVar4.text = pSVar8;
            pTVar2 = pTVar1.Find("Button_Ok/Label_Ok");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("shop0046");
            pUVar4.text = pSVar8;
            pTVar1 = pTVar1.Find("Title/Label_Title");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("shop0022");
            pUVar4.text = pSVar8;
            return;
        }

        public BigType()
        {
            List<RewardTableStr> this_00;

            this_00 = new();
            this.NMEDMHLPIKE = this_00;
            return;
        }

        public void ClickCancel()
        {
            if ((this.FIODKKOBOBK) != (null))
            {
                this.FIODKKOBOBK.Invoke();
                return;
            }
            return;
        }

        public void ClickPurchase()
        {
            ShopStr GStack_130;

            var this_00 = this.CEAPFGCMEHH;
            if ((this_00) != (null))
            {
                GStack_130 = this.JNNODDBMNAC;
                this_00.Invoke(GStack_130);
            }
            return;
        }

        public void InitSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
        {
            PackageStr FMLOIIPLKDO;
            int iVar1;
            List<InnerPackageDataStr> this_01;

            var this_00 = KPABBBGBLAP.GetComponent<Slot>();
            var auStack_150 = this.JNNODDBMNAC;
            FMLOIIPLKDO = this.OJJJIGHDHDK;
            var auStack_178 = this.NMEDMHLPIKE[FGNBLEPEEJI];
            this_01 = this.OJJJIGHDHDK.mRewards;
            iVar1 = this_01.Count;
            var GStack_278 = auStack_150;
            var auStack_2a0 = auStack_178;
            this_00.Set(GStack_278, FMLOIIPLKDO, auStack_2a0, FGNBLEPEEJI, (iVar1) <= (FGNBLEPEEJI));
            return;
        }

        public void Set(ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            int iVar1;
            TableManager pTVar2;
            UIAtlas pUVar3;
            List<RewardTableStr> pLVar4;
            GameObject BGPFPBHEKJL;
            TableManager this_00;
            string pSVar6;
            string DHMGBMLFDAK;
            UILabel pUVar7;
            int iVar8;
            UI_UPGridReuse this_01;
            UISprite pUVar9;
            List<InnerPackageDataStr> pLVar10;
            List<RewardTableStr> pLVar11;
            PackageStr GVar12;
            double dStack_d0;
            CommonRscStr GStack_c8;

            this.FIODKKOBOBK = HAJDHAGNGOK;
            this.CEAPFGCMEHH = CDALOKJDOGH;
            this.JNNODDBMNAC = IBGOEPGMGBN;
            pTVar2 = TableManager.Instance;
            var auStack_a8 = pTVar2.GetCommonRscInfoByKey(this.JNNODDBMNAC.mProductRsc);
            pUVar9 = this.PHLKOKIHKLC;
            pUVar3 = UIUtilityClass.LoadAtlas(auStack_a8.mRsc1);
            pUVar9.atlas = pUVar3;
            this.PHLKOKIHKLC.spriteName = auStack_a8.mRsc1_Sprite;
            this.HMGMLAPEKHK.text = this.JNNODDBMNAC.mProductTitle;
            this.CPJBNAHENGN.text = this.JNNODDBMNAC.mProductDescription;
            pTVar2 = TableManager.Instance;
            GVar12 = pTVar2.GetPackageTable(this.JNNODDBMNAC.mPackageId);
            this.OJJJIGHDHDK = GVar12;
            this.NMEDMHLPIKE.Clear();
            iVar8 = 0;
            while (true)
            {
                pLVar10 = this.OJJJIGHDHDK.mRewards;
                iVar1 = pLVar10.Count;
                if ((iVar1) <= (iVar8))
                {
                    break;
                }
                pLVar10 = this.OJJJIGHDHDK.mRewards;
                var auStack_a8_00 = pLVar10[iVar8];
                iVar1 = auStack_a8_00.mRewardTableID;
                pLVar11 = this.NMEDMHLPIKE;
                pTVar2 = TableManager.Instance;
                pLVar4 = pTVar2.GetRewardTable(iVar1);
                pLVar11.AddRange(pLVar4);
                iVar8 = (iVar8) + (1);
            }
            if ((0) < (this.JNNODDBMNAC.mDailyPackageId))
            {
                pTVar2 = TableManager.Instance;
                GVar12 = pTVar2.GetPackageTable(this.JNNODDBMNAC.mDailyPackageId);
                pLVar10 = GVar12.mRewards;
                iVar8 = 0;
                while (true)
                {
                    iVar1 = pLVar10.Count;
                    if ((iVar1) <= (iVar8))
                    {
                        break;
                    }
                    var auStack_a8_00 = pLVar10[iVar8];
                    iVar1 = auStack_a8_00.mRewardTableID;
                    pLVar11 = this.NMEDMHLPIKE;
                    pTVar2 = TableManager.Instance;
                    pLVar4 = pTVar2.GetRewardTable(iVar1);
                    pLVar11.AddRange(pLVar4);
                    iVar8 = (iVar8) + (1);
                }
            }
            this_01 = this.KNLGJKILICE;
            iVar1 = this.NMEDMHLPIKE.Count;
            if ((this_01) != (null))
            {
                this_01.UpdateSlotDatas(iVar1);
                BGPFPBHEKJL = this.LHKJFHKPHPN.gameObject;
                iVar8 = this.JNNODDBMNAC.mPriceId;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar8) != (0));
                if ((this.JNNODDBMNAC.mPriceId) == (0))
                {
                    pSVar6 = Inlined.FUN_01b280a4(this.JNNODDBMNAC);
                    DHMGBMLFDAK = UtilityClass.StrFormat_1("{0} {1}", "$", this.JNNODDBMNAC.mPriceValue);
                    pSVar6 = HiveV4Info.GetShopDisplayPrice(pSVar6, DHMGBMLFDAK);
                    this.OBKBLLDCONM.text = pSVar6;
                    pUVar7 = this.JCBJKCEEDOC;
                }
                else
                {
                    pTVar2 = TableManager.Instance;
                    this_00 = TableManager.Instance;
                    var auStack_a8_01 = this_00.GetGoodsTable((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId);
                    GStack_c8 = pTVar2.GetCommonRscInfo(auStack_a8_01.mReward_ResourceId);
                    pUVar9 = this.LHKJFHKPHPN;
                    pUVar3 = UIUtilityClass.LoadAtlas(GStack_c8.mRsc1);
                    pUVar9.atlas = pUVar3;
                    this.LHKJFHKPHPN.spriteName = GStack_c8.mRsc1_Sprite;
                    pUVar7 = this.JCBJKCEEDOC;
                    dStack_d0 = this.JNNODDBMNAC.mPriceValue;
                    pSVar6 = UtilityClass.StrFormat("{0}", dStack_d0);
                    pUVar7.text = pSVar6;
                    pUVar7 = this.OBKBLLDCONM;
                }
                pUVar7.text = string.Empty;
                return;
            }
        }
    }

    private class BigBannerType : MonoBehaviour
    {
        private UISprite DOBGNLMNHFF;
        private UI_UPGridReuse KNLGJKILICE;
        private UISprite LHKJFHKPHPN;
        private UILabel JCBJKCEEDOC;
        private UILabel OBKBLLDCONM;
        protected Action FIODKKOBOBK;
        protected Action<GameDefine.ShopStr> CEAPFGCMEHH;
        private GameDefine.ShopStr JNNODDBMNAC;
        private GameDefine.PackageStr OJJJIGHDHDK;
        private List<GameDefine.RewardTableStr> NMEDMHLPIKE;

        private class Slot : MonoBehaviour
        {
            private UILabel FMCJMAKIBAM;
            private UI_Shop.ShopGoodsIcon MIEMIHOHCDJ;
            private UI_UPScrollViewReuse IHNKHGMGELB;
            private UIEventTrigger FNMCEJAGEGL;
            private GameObject EHFHAMOCLCK;

            public void Awake()
            {
                Transform pTVar1;
                Transform pTVar2;
                UILabel pUVar3;
                GameObject pGVar4;
                UI_Shop.ShopGoodsIcon pUVar5;
                UI_UPScrollViewReuse pUVar6;
                UIEventTrigger pUVar7;

                pTVar1 = this.transform;
                pTVar2 = pTVar1.Find("Label_Item");
                pUVar3 = pTVar2.GetComponent<UILabel>();
                this.FMCJMAKIBAM = pUVar3;
                pTVar2 = pTVar1.Find("Goods");
                pGVar4 = pTVar2.gameObject;
                pUVar5 = pGVar4.AddComponent<UI_Shop.ShopGoodsIcon>();
                this.MIEMIHOHCDJ = pUVar5;
                pUVar6 = this.GetComponentInParent<UI_UPScrollViewReuse>();
                this.IHNKHGMGELB = pUVar6;
                pUVar7 = this.MIEMIHOHCDJ.GetComponent<UIEventTrigger>();
                this.FNMCEJAGEGL = pUVar7;
                pTVar1 = pTVar1.Find("Line_End");
                pGVar4 = pTVar1.gameObject;
                this.EHFHAMOCLCK = pGVar4;
                UtilityClass.SetActiveSafe(pGVar4, false);
                return;
            }

            public void Set(ShopStr IBGOEPGMGBN, PackageStr FMLOIIPLKDO, RewardTableStr FGIDDIALBHN, int IDMNGAEOCBB, bool PMKIDCHCMHJ, bool LPIIDEALIKE)
            {
                int iVar1;
                int iVar4;
                TableManager pTVar5;
                string pSVar6;
                List<InnerPackageDataStr> this_02;
                string pSVar7;
                string IBCMBJBAJOD;
                string pSVar8;
                int iVar9;
                List<InnerPackageDataStr> this_03;
                GameObject BGPFPBHEKJL;
                UILabel pUVar11;
                UI_Shop.ShopGoodsIcon pUVar12;
                List<EventDelegate> GKMEFHBPPKM;
                PackageStr GVar13;
                GoodsStr GStack_388;
                ItemTableStr GStack_340;
                EquipmentMainStr GStack_2f0;
                CharacterTableStr GStack_288;

                this_03 = FMLOIIPLKDO.mRewards;
                pSVar8 = "x";
                var uVar2 = FGIDDIALBHN.mType;
                if ((uVar2) == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118_00 = pTVar5.GetEquipmentMainTable(FGIDDIALBHN.mRewardID);
                    var equipTable = GStack_118_00;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = equipTable;
                    GStack_2f0 = aiStack_1d0;
                    pUVar12.SetEquip(GStack_2f0, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            EquipmentMainStr GStack_f0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_88 = equipTable;
                            GStack_f0 = auStack_88;
                            this_01.Set_3(GStack_f0);
                            return;
                        });
                        return;
                    });
                }
                else if (uVar2 == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118_00 = pTVar5.GetItemInfo(FGIDDIALBHN.mRewardID);
                    var itemTable = GStack_118_00;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = itemTable;
                    GStack_340 = aiStack_1d0;
                    pUVar12.SetItem(GStack_340, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            ItemTableStr GStack_c0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_70 = itemTable;
                            GStack_c0 = auStack_70;
                            this_01.Set_1(GStack_c0);
                            return;
                        });
                        return;
                    });
                }
                else if (uVar2 == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118_00 = pTVar5.GetCharacterTable(FGIDDIALBHN.mRewardID);
                    var charTable = GStack_118_00;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = charTable;
                    GStack_288 = aiStack_1d0;
                    pUVar12.SetChar(GStack_288, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            int EEMBMICGNJJ;
                            Vector3 value;
                            UIManager this_00;
                            UI_Popup_PlayerInfo this_01;
                            Transform this_02;
                            Vector3 VStack_1c0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                            EEMBMICGNJJ = charTable.mID;
                            this_01.Init(EEMBMICGNJJ, 1, false, new());
                            this_02 = this_01.transform;
                            VStack_1c0 = new(0.0f, 0.0f, -(10.0f));
                            if ((this_02) != (null))
                            {
                                value.z = VStack_1c0.z;
                                value.x = VStack_1c0.x;
                                value.y = VStack_1c0.y;
                                this_02.localPosition = value;
                                return;
                            }
                        });
                        return;
                    });
                }
                else
                {
                    pTVar5 = TableManager.Instance;
                    var GStack_118_00 = pTVar5.GetGoodsTable(FGIDDIALBHN.mType);
                    var goodsTable = GStack_118_00;
                    pUVar12 = this.MIEMIHOHCDJ;
                    var aiStack_1d0 = goodsTable;
                    GStack_388 = aiStack_1d0;
                    pUVar12.SetGoods(GStack_388, null);
                    GKMEFHBPPKM = this.FNMCEJAGEGL.onLongTouch;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        this.DoLongTouch(() =>
                        {
                            UIManager this_00;
                            UI_Shop_Popup_Type_Detail this_01;
                            GoodsStr GStack_b0;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail) as UI_Shop_Popup_Type_Detail;
                            var auStack_68 = goodsTable;
                            GStack_b0 = auStack_68;
                            this_01.Set(GStack_b0);
                            return;
                        });
                        return;
                    });
                }
                
                pUVar11 = this.FMCJMAKIBAM;
                if ((IBGOEPGMGBN.mOfferCount) < (2))
                {
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                    pSVar6 = UtilityClass.StrFormat("{0}", pSVar6);
                    pUVar11.text = pSVar6;
                    if (!(PMKIDCHCMHJ))
                    {
                        this_02 = this_03;
                        iVar9 = IDMNGAEOCBB;
                        goto LAB_01dcac80;
                    }
                }
                else
                {
                    if (!(PMKIDCHCMHJ))
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                        pTVar5 = TableManager.Instance;
                        pSVar7 = pTVar5.GetDescription("shop0049");
                        pSVar6 = UtilityClass.StrFormat_1("{1} {0}", pSVar6, pSVar7);
                        pUVar11.text = pSVar6;
                        this_02 = this_03;
                        iVar9 = IDMNGAEOCBB;
                        goto LAB_01dcac80;
                    }
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription(FGIDDIALBHN.mTitle);
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription("shop0043");
                    pSVar6 = UtilityClass.StrFormat_1("{1} {0}", pSVar6, pSVar7);
                    pUVar11.text = pSVar6;
                }
                pTVar5 = TableManager.Instance;
                GVar13 = pTVar5.GetPackageTable(IBGOEPGMGBN.mDailyPackageId);
                iVar4 = this_03.Count;
                this_02 = GVar13.mRewards;
                iVar9 = (IDMNGAEOCBB) - (iVar4);
            LAB_01dcac80:
                var GStack_118_01 = this_02[iVar9];
                iVar9 = GStack_118_01.mRewardValue;
                pUVar11 = this.FMCJMAKIBAM;
                pSVar7 = pUVar11.text;
                pSVar6 = "{0}{1} x{2}";
                iVar1 = FGIDDIALBHN.mReward_value;
                if ((iVar9) == (1))
                {
                    pSVar6 = "{0} {2}{1}";
                    pSVar8 = UtilityClass.StrFormat_2(pSVar6, pSVar7, iVar1, pSVar8);
                }
                else
                {
                    IBCMBJBAJOD = string.Empty;
                    if ((iVar1) != (1))
                    {
                        IBCMBJBAJOD = Inlined.FUN_024e61d4(FGIDDIALBHN.mReward_value);
                    }
                    var GStack_118_02 = this_03[IDMNGAEOCBB];
                    pSVar8 = UtilityClass.StrFormat_2(pSVar6, pSVar7, IBCMBJBAJOD, GStack_118_02.mRewardValue);
                }
                pUVar11.text = pSVar8;
                if (LPIIDEALIKE)
                {
                    BGPFPBHEKJL = this.EHFHAMOCLCK;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                }
                return;
            }

            public void DoLongTouch(Action CDLJJDOFOEG)
            {
                bool bVar1;
                UPTutorialManager pUVar2;

                bVar1 = this.IHNKHGMGELB.isDragging;
                if (!(bVar1))
                {
                    pUVar2 = UPTutorialManager.Instance;
                    bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                    if (bVar1)
                    {
                        pUVar2 = UPTutorialManager.Instance;
                        pUVar2.CheckToInput(Tutorial.Enum.InputType.LongTouch);
                        CDLJJDOFOEG.Invoke();
                        return;
                    }
                }
                return;
            }

        }

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            Transform pTVar3;
            UISprite pUVar4;
            UILabel pUVar5;
            UIButton pUVar6;
            TableManager pTVar8;
            string pSVar9;
            List<EventDelegate> pLVar10;
            pTVar2 = this.transform;
            pTVar3 = pTVar2.Find("DescriptionBox");
            bVar1 = pTVar3 != null;
            pUVar4 = null;
            if (bVar1)
            {
                pTVar3 = pTVar2.Find("DescriptionBox");
                pUVar4 = pTVar3.GetComponent<UISprite>();
            }
            this.DOBGNLMNHFF = pUVar4;
            pTVar3 = pTVar2.Find("Button_Ok/Icon");
            pUVar4 = pTVar3.GetComponent<UISprite>();
            this.LHKJFHKPHPN = pUVar4;
            pTVar3 = pTVar2.Find("Button_Ok/Label_Cost");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.JCBJKCEEDOC = pUVar5;
            pTVar3 = pTVar2.Find("Button_Ok/Label_Cost_2");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.OBKBLLDCONM = pUVar5;
            pTVar3 = pTVar2.Find("List/Scroll View/Grid");
            var pUVar6_1 = pTVar3.GetComponent<UI_UPGridReuse>();
            this.KNLGJKILICE = pUVar6_1;
            pUVar6_1.InitSlots<Slot>(this.InitSlots);
            pTVar3 = pTVar2.Find("Button_Ok");
            pUVar6 = pTVar3.GetComponent<UIButton>();
            pLVar10 = pUVar6.onClick;
            EventDelegate.Set(pLVar10, this.ClickPurchase);
            pTVar3 = pTVar2.Find("Button_No");
            pUVar6 = pTVar3.GetComponent<UIButton>();
            pLVar10 = pUVar6.onClick;
            EventDelegate.Set(pLVar10, this.ClickCancel);
            pTVar3 = pTVar2.Find("Button_No/Label_No");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("common0008");
            pUVar5.text = pSVar9;
            pTVar3 = pTVar2.Find("Button_Ok/Label_Ok");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0046");
            pUVar5.text = pSVar9;
            pTVar2 = pTVar2.Find("Title/Label_Title");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("shop0022");
            pUVar5.text = pSVar9;
            return;
        }

        public BigBannerType()
        {
            List<RewardTableStr> this_00;
            
            this_00 = new();
            this.NMEDMHLPIKE = this_00;
            return;
        }

        public void ClickCancel()
        {
            if ((this.FIODKKOBOBK) != (null))
            {
                this.FIODKKOBOBK.Invoke();
                return;
            }
            return;
        }

        public void ClickPurchase()
        {
            Action<ShopStr> this_00;
            ShopStr GStack_130;

            this_00 = this.CEAPFGCMEHH;
            if ((this_00) != (null))
            {
                GStack_130 = this.JNNODDBMNAC;
                this_00.Invoke(GStack_130);
            }
            return;
        }

        public void InitSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
        {
            PackageStr FMLOIIPLKDO;
            bool LPIIDEALIKE;
            int iVar1;
            int iVar2;
            Slot this_00;
            List<InnerPackageDataStr> this_01;
            ShopStr auStack_3f0;

            this_00 = KPABBBGBLAP.GetComponent<Slot>();
            var auStack_4f0 = this.JNNODDBMNAC;
            FMLOIIPLKDO = this.OJJJIGHDHDK;
            var auStack_518 = this.NMEDMHLPIKE[FGNBLEPEEJI];
            this_01 = this.OJJJIGHDHDK.mRewards;
            if ((this_01) != (null))
            {
                iVar1 = this_01.Count;
                iVar2 = this.NMEDMHLPIKE.Count;
                var auStack_2c0 = auStack_4f0;
                if (((iVar2) + (-(1))) == (FGNBLEPEEJI))
                {
                    iVar2 = this.NMEDMHLPIKE.Count;
                    LPIIDEALIKE = ((iVar2) % (2)) == (1);
                    auStack_3f0 = auStack_2c0;
                }
                else
                {
                    var auStack_190 = auStack_4f0;
                    auStack_3f0 = auStack_190;
                    LPIIDEALIKE = false;
                }
                var GStack_618 = auStack_3f0;
                var auStack_640 = auStack_518;
                this_00.Set(GStack_618, FMLOIIPLKDO, auStack_640, FGNBLEPEEJI, (iVar1) <= (FGNBLEPEEJI), LPIIDEALIKE);
                return;
            }
        }

        public void Set(ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            bool bVar1;
            int iVar2;
            TableManager pTVar3;
            UIAtlas pUVar4;
            List<RewardTableStr> pLVar5;
            GameObject BGPFPBHEKJL;
            TableManager this_00;
            string pSVar7;
            string pSVar8;
            UILabel pUVar9;
            int iVar10;
            UISprite pUVar11;
            UI_UPGridReuse this_01;
            List<InnerPackageDataStr> pLVar12;
            List<RewardTableStr> pLVar13;
            PackageStr GVar14;
            double dStack_1f8;
            CommonRscStr GStack_1f0;

            this.FIODKKOBOBK = HAJDHAGNGOK;
            this.CEAPFGCMEHH = CDALOKJDOGH;
            this.JNNODDBMNAC = IBGOEPGMGBN;
            pUVar11 = this.DOBGNLMNHFF;
            bVar1 = pUVar11 != null;
            if (bVar1)
            {
                pTVar3 = TableManager.Instance;
                var auStack_1d0 = pTVar3.GetPackageRscTable(this.JNNODDBMNAC.mPackageRsc2);
                var auStack_118 = auStack_1d0;
                pTVar3 = TableManager.Instance;
                iVar2 = Inlined.FUN_01b27354(auStack_118);
                GStack_1f0 = pTVar3.GetCommonRscInfo(iVar2);
                pSVar8 = GStack_1f0.mRsc1_Sprite;
                pSVar7 = GStack_1f0.mRsc1;
                pUVar11 = this.DOBGNLMNHFF;
                pUVar4 = UIUtilityClass.LoadAtlas(pSVar7);
                pUVar11.atlas = pUVar4;
                this.DOBGNLMNHFF.spriteName = pSVar8;
            }
            pTVar3 = TableManager.Instance;
            GVar14 = pTVar3.GetPackageTable(this.JNNODDBMNAC.mPackageId);
            this.OJJJIGHDHDK = GVar14;
            this.NMEDMHLPIKE.Clear();
            iVar10 = 0;
            while (true)
            {
                pLVar12 = this.OJJJIGHDHDK.mRewards;
                iVar2 = pLVar12.Count;
                if ((iVar2) <= (iVar10))
                {
                    break;
                }
                pLVar12 = this.OJJJIGHDHDK.mRewards;
                var auStack_1d0 = pLVar12[iVar10];
                iVar2 = auStack_1d0.mRewardTableID;
                pLVar13 = this.NMEDMHLPIKE;
                pTVar3 = TableManager.Instance;
                pLVar5 = pTVar3.GetRewardTable(iVar2);
                pLVar13.AddRange(pLVar5);
                iVar10 = (iVar10) + (1);
            }
            if ((0) < (this.JNNODDBMNAC.mDailyPackageId))
            {
                pTVar3 = TableManager.Instance;
                GVar14 = pTVar3.GetPackageTable(this.JNNODDBMNAC.mDailyPackageId);
                pLVar12 = GVar14.mRewards;
                iVar10 = 0;
                while (true)
                {
                    iVar2 = pLVar12.Count;
                    if ((iVar2) <= (iVar10))
                    {
                        break;
                    }
                    var auStack_1d0 = pLVar12[iVar10];
                    iVar2 = auStack_1d0.mRewardTableID;
                    pLVar13 = this.NMEDMHLPIKE;
                    pTVar3 = TableManager.Instance;
                    pLVar5 = pTVar3.GetRewardTable(iVar2);
                    pLVar13.AddRange(pLVar5);
                    iVar10 = (iVar10) + (1);
                }
            }
            this_01 = this.KNLGJKILICE;
            iVar2 = this.NMEDMHLPIKE.Count;
            if ((this_01) != (null))
            {
                this_01.UpdateSlotDatas(iVar2);
                BGPFPBHEKJL = this.LHKJFHKPHPN.gameObject;
                iVar10 = this.JNNODDBMNAC.mPriceId;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar10) != (0));
                if ((this.JNNODDBMNAC.mPriceId) == (0))
                {
                    pSVar7 = Inlined.FUN_01b280a4(this.JNNODDBMNAC);
                    pSVar8 = UtilityClass.StrFormat("{0} {1}", "$", this.JNNODDBMNAC.mPriceValue);
                    pSVar7 = HiveV4Info.GetShopDisplayPrice(pSVar7, pSVar8);
                    this.OBKBLLDCONM.text = pSVar7;
                    pUVar9 = this.JCBJKCEEDOC;
                }
                else
                {
                    pTVar3 = TableManager.Instance;
                    this_00 = TableManager.Instance;
                    var auStack_1d0 = this_00.GetGoodsTable((EGAME_GOODS_TYPE)this.JNNODDBMNAC.mPriceId);
                    GStack_1f0 = pTVar3.GetCommonRscInfo(auStack_1d0.mReward_ResourceId);
                    pUVar11 = this.LHKJFHKPHPN;
                    pUVar4 = UIUtilityClass.LoadAtlas(GStack_1f0.mRsc1);
                    pUVar11.atlas = pUVar4;
                    this.LHKJFHKPHPN.spriteName = GStack_1f0.mRsc1_Sprite;
                    pUVar9 = this.JCBJKCEEDOC;
                    dStack_1f8 = this.JNNODDBMNAC.mPriceValue;
                    pSVar7 = UtilityClass.StrFormat("{0}", dStack_1f8);
                    pUVar9.text = pSVar7;
                    pUVar9 = this.OBKBLLDCONM;
                }
                pUVar9.text = string.Empty;
                return;
            }
        }
    }

    public void Init(UI_Shop_Purchase_Popup.Type OMFLOJFMKNO, ShopStr IBGOEPGMGBN, Action DJGAFAIEFOB)
    {
        int uVar2;
        bool bVar3;
        ShopStr pGVar8;
        NormalType this_00;
        BigType this_01;
        BigBannerType this_02;
        GameObject[] pGVar10;
        GameObject pGVar11;
        SmallType this_03;
        UI_Shop_Purchase_Popup.Type UVar12;
        ShopStr GStack_c50;
        ShopStr GStack_b50;
        ShopStr GStack_a50;
        ShopStr GStack_950;
        ShopStr GStack_850;
        ShopStr GStack_750;
        ShopStr GStack_650;
        ShopStr GStack_550;
        ShopStr GStack_450;
        ShopStr GStack_350;
        ShopStr GStack_250;

        this.BIHIAPIOELA = DJGAFAIEFOB;
        UVar12 = Type.Small;
        while (true)
        {
            uVar2 = ((int)UVar12) - 1;
            if ((this.LEOLINFHPJO.Length) <= (uVar2))
            {
                switch (OMFLOJFMKNO)
                {
                    case Type.Normal:
                        this_00 = this.BLDPCCDLFJB;
                        var auStack_150 = IBGOEPGMGBN;
                        GStack_250 = auStack_150;
                        this_00.Set(Type.Normal, GStack_250, this.CloseAction, this.PurchaseAction);
                        return;
                    case Type.BigBanner:
                        GStack_450 = IBGOEPGMGBN;
                        bVar3 = this.IsCharSlotExpandItem(GStack_450);
                        this_02 = this.FEBPFEPJLDE;
                        if (bVar3)
                        {
                            auStack_150 = IBGOEPGMGBN;
                            GStack_550 = auStack_150;
                            pGVar8 = GStack_550;
                            this_02.Set(pGVar8, this.CloseAction, (JMOMOGOJJCF) =>
                            {
                                CommonMessageBox this_01;
                                TableManager pTVar1;
                                string NIALLLEJJJA;
                                string pSVar2;
                                string pSVar3;
                                UserInfo pUVar4;
                                CharacterObj[] pGVar5;
                                UserInfoObj GStack_228;

                                var auStack_160 = JMOMOGOJJCF;
                                var shopParam = auStack_160;
                                this_01 = CommonMessageBox.Instance;
                                pTVar1 = TableManager.Instance;
                                NIALLLEJJJA = pTVar1.GetDescription("guardianmanage_0018");
                                pTVar1 = TableManager.Instance;
                                pSVar2 = pTVar1.GetDescription("common0018");
                                pTVar1 = TableManager.Instance;
                                pSVar3 = pTVar1.GetDescription("guardianmanage_0194");
                                pUVar4 = UserInfo.Instance;
                                pGVar5 = pUVar4.GetCharObjs();
                                var uStack_54 = pGVar5.Length;
                                pUVar4 = UserInfo.Instance;
                                GStack_228 = pUVar4.UserInfoObj;
                                var iStack_58 = GStack_228.mCharSlotNum;
                                pSVar3 = UtilityClass.StrFormat(pSVar3, uStack_54, iStack_58);
                                pSVar2 = UtilityClass.StrFormat("{0} {1}", pSVar2, pSVar3);
                                this_01.ShowOk(NIALLLEJJJA, pSVar2, string.Empty, (JPJMAICOPIE) =>
                                {
                                    this.PurchaseAction(shopParam);
                                });
                                return;
                            });
                            return;
                        }
                        else
                        {
                            auStack_150 = IBGOEPGMGBN;
                            GStack_650 = auStack_150;
                            pGVar8 = GStack_650;
                            this_02.Set(pGVar8, this.CloseAction, this.PurchaseAction);
                            return;
                        }
                    case Type.Big:
                        this_01 = this.BOJNOJPLKGF;
                        auStack_150 = IBGOEPGMGBN;
                        GStack_350 = auStack_150;
                        this_01.Set(GStack_350, this.CloseAction, this.PurchaseAction);
                        return;
                    case Type.BigNoBanner:
                        GStack_750 = IBGOEPGMGBN;
                        bVar3 = this.IsCharSlotExpandItem(GStack_750);
                        this_02 = this.AIJECLKAAFE;
                        if (bVar3)
                        {
                            auStack_150 = IBGOEPGMGBN;
                            GStack_850 = auStack_150;
                            pGVar8 = GStack_850;
                            this_02.Set(pGVar8, this.CloseAction, (JMOMOGOJJCF) =>
                            {
                                CommonMessageBox this_01;
                                TableManager pTVar1;
                                string NIALLLEJJJA;
                                string pSVar2;
                                string pSVar3;
                                UserInfo pUVar4;
                                CharacterObj[] pGVar5;
                                UserInfoObj GStack_228;

                                var auStack_160 = JMOMOGOJJCF;
                                var shopParam = auStack_160;
                                this_01 = CommonMessageBox.Instance;
                                pTVar1 = TableManager.Instance;
                                NIALLLEJJJA = pTVar1.GetDescription("guardianmanage_0018");
                                pTVar1 = TableManager.Instance;
                                pSVar2 = pTVar1.GetDescription("common0018");
                                pTVar1 = TableManager.Instance;
                                pSVar3 = pTVar1.GetDescription("guardianmanage_0194");
                                pUVar4 = UserInfo.Instance;
                                pGVar5 = pUVar4.GetCharObjs();
                                var uStack_54 = pGVar5.Length;
                                pUVar4 = UserInfo.Instance;
                                GStack_228 = pUVar4.UserInfoObj;
                                var iStack_58 = GStack_228.mCharSlotNum;
                                pSVar3 = UtilityClass.StrFormat(pSVar3, uStack_54, iStack_58);
                                pSVar2 = UtilityClass.StrFormat("{0} {1}", pSVar2, pSVar3);
                                this_01.ShowOk(NIALLLEJJJA, pSVar2, string.Empty, (JPJMAICOPIE) =>
                                {
                                    this.PurchaseAction(shopParam);
                                });
                                return;
                            });
                            return;
                        }
                        else
                        {
                            auStack_150 = IBGOEPGMGBN;
                            GStack_950 = auStack_150;
                            pGVar8 = GStack_950;
                            this_02.Set(pGVar8, this.CloseAction, this.PurchaseAction);
                            return;
                        }
                    default:
                        GStack_a50 = IBGOEPGMGBN;
                        bVar3 = this.IsCharSlotExpandItem(GStack_a50);
                        pGVar10 = this.LEOLINFHPJO;
                        pGVar11 = pGVar10[0];
                        if (bVar3)
                        {
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            this_03 = this.LAOFFODPBKL;
                            auStack_150 = IBGOEPGMGBN;
                            GStack_b50 = auStack_150;
                            pGVar8 = GStack_b50;
                            this_03.Set(OMFLOJFMKNO, pGVar8, this.CloseAction, (JMOMOGOJJCF) =>
                            {
                                CommonMessageBox this_01;
                                TableManager pTVar1;
                                string NIALLLEJJJA;
                                string pSVar2;
                                string pSVar3;
                                UserInfo pUVar4;
                                CharacterObj[] pGVar5;
                                UserInfoObj GStack_228;

                                var auStack_160 = JMOMOGOJJCF;
                                var shopParam = auStack_160;
                                this_01 = CommonMessageBox.Instance;
                                pTVar1 = TableManager.Instance;
                                NIALLLEJJJA = pTVar1.GetDescription("guardianmanage_0018");
                                pTVar1 = TableManager.Instance;
                                pSVar2 = pTVar1.GetDescription("common0018");
                                pTVar1 = TableManager.Instance;
                                pSVar3 = pTVar1.GetDescription("guardianmanage_0194");
                                pUVar4 = UserInfo.Instance;
                                pGVar5 = pUVar4.GetCharObjs();
                                var uStack_54 = pGVar5.Length;
                                pUVar4 = UserInfo.Instance;
                                GStack_228 = pUVar4.UserInfoObj;
                                var iStack_58 = GStack_228.mCharSlotNum;
                                pSVar3 = UtilityClass.StrFormat(pSVar3, uStack_54, iStack_58);
                                pSVar2 = UtilityClass.StrFormat("{0} {1}", pSVar2, pSVar3);
                                this_01.ShowOk(NIALLLEJJJA, pSVar2, string.Empty, (JPJMAICOPIE) =>
                                {
                                    this.PurchaseAction(shopParam);
                                });
                                return;
                            });
                            return;
                        }
                        else
                        {
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            this_03 = this.LAOFFODPBKL;
                            auStack_150 = IBGOEPGMGBN;
                            GStack_c50 = auStack_150;
                            this_03.Set(OMFLOJFMKNO, GStack_c50, this.CloseAction, this.PurchaseAction);
                            return;
                        }
                }
            }
            pGVar10 = this.LEOLINFHPJO;
            if ((pGVar10.Length) <= (uVar2))
            {
                break;
            }
            pGVar11 = pGVar10[uVar2];
            UtilityClass.SetActiveSafe(pGVar11, (OMFLOJFMKNO) == (UVar12));
            UVar12 = (UVar12) + (1);
        }
    }

    public void CloseAction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
        return;
    }

    public void PurchaseAction(ShopStr PHCIOFDAIAM)
    {
        EGAME_GOODS_TYPE GVar1;
        string AACDGMKJPIM;
        bool bVar4;
        int iVar5;
        NetworkManager this_01;
        UIManager this_02;
        UI_InputNickName this_03;
        UserInfo this_06;
        TableManager pTVar9;
        List<RewardTableStr> pLVar10;
        CommonMessageBox pCVar11;
        string pSVar12;
        ShopStr JJCOHDJCEAH;
        List<InnerPackageDataStr> pLVar13;
        string ppSVar16;
        int index;
        int iVar18;
        int ICCHFBBAFKP;
        int ICCHFBBAFKP_00;
        int ICCHFBBAFKP_01;
        int iVar20;
        PackageStr GVar22;
        GameTableDataStr GVar23;
        RewardTableStr GStack_298;
        ShopStr GStack_270;

        var auStack_170 = PHCIOFDAIAM;
        var info = auStack_170;
        this_01 = NetworkManager.Instance;
        bVar4 = this_01.CheckNetworkState();
        if (!(bVar4))
        {
            pCVar11 = CommonMessageBox.Instance;
            pTVar9 = TableManager.Instance;
            var pMVar8 = pTVar9.GetDescription("common_msg0022");
            pCVar11.ShowOk(pMVar8, string.Empty, string.Empty, null);
            this.CloseAction();
            return;
        }
        GStack_270 = info;
        JJCOHDJCEAH = GStack_270;
        bVar4 = this.IsNicknameCheckItem(JJCOHDJCEAH);
        if (bVar4)
        {
            this.CloseAction();
            GVar1 = (EGAME_GOODS_TYPE)info.mPriceId;
            if ((GVar1) != (EGAME_GOODS_TYPE.NONE))
            {
                var pOVar21 = info.mPriceValue;
                bVar4 = UIUtilityClass.IsEnoughGoods(GVar1, (int)pOVar21);
                if (!(bVar4))
                {
                    UIUtilityClass.ShowNotEnoughGoodsPopup(GVar1, null, null);
                    return;
                }
            }
            this_02 = UIManager.Instance;
            this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_InputNickName) as UI_InputNickName;
            this_03.InitChange(() =>
            {
                CommonMessageBox this_00;
                TableManager this_01;
                string NIALLLEJJJA;

                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                NIALLLEJJJA = this_01.GetDescription("common_msg0035");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                if ((this.BIHIAPIOELA) == (null))
                {
                    return;
                }
                var this_02 = this.BIHIAPIOELA;
                this_02.Invoke();
                return;
            });
            return;
        }
        if (info.mReceiveMail == false)
        {
            pTVar9 = TableManager.Instance;
            GVar22 = pTVar9.GetPackageTable(info.mPackageId);
            pLVar13 = GVar22.mRewards;
            iVar18 = 0;
            ICCHFBBAFKP = 0;
            ICCHFBBAFKP_00 = 0;
            ICCHFBBAFKP_01 = 0;
            iVar20 = 0;
            while (true)
            {
                iVar5 = pLVar13.Count;
                if ((iVar5) <= (iVar18))
                {
                    break;
                }
                pTVar9 = TableManager.Instance;
                var auStack_170_00 = pLVar13[iVar18];
                pLVar10 = pTVar9.GetRewardTable(auStack_170_00.mRewardTableID);
                index = 0;
                while (true)
                {
                    iVar5 = pLVar10.Count;
                    if ((iVar5) <= (index))
                    {
                        break;
                    }
                    var auStack_170_01 = pLVar10[index];
                    if ((auStack_170_01.mType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_170_01 = pLVar10[index];
                        iVar20 = (auStack_170_01.mReward_value) + (iVar20);
                    }
                    else
                    {
                        auStack_170_01 = pLVar10[index];
                        if ((auStack_170_01.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            pTVar9 = TableManager.Instance;
                            GStack_298 = pLVar10[index];
                            var auStack_170_02 = pTVar9.GetEquipmentMainTable(GStack_298.mRewardID);
                            if ((auStack_170_02.mEquipmentType) == EQUIPMENT_TYPE.RELIC)
                            {
                                auStack_170_01 = pLVar10[index];
                                ICCHFBBAFKP_00 = (auStack_170_01.mReward_value) + (ICCHFBBAFKP_00);
                            }
                            else if (auStack_170_02.mEquipmentType == EQUIPMENT_TYPE.EQUIP)
                            {
                                auStack_170_01 = pLVar10[index];
                                ICCHFBBAFKP_01 = (auStack_170_01.mReward_value) + (ICCHFBBAFKP_01);
                            }
                        }
                        else
                        {
                            auStack_170_01 = pLVar10[index];
                            if ((auStack_170_01.mType) == EGAME_GOODS_TYPE.ITEM)
                            {
                                pTVar9 = TableManager.Instance;
                                GStack_298 = pLVar10[index];
                                var auStack_170_02 = pTVar9.GetItemInfo(GStack_298.mRewardID);
                                iVar5 = auStack_170_02.mPackageId;
                                if ((auStack_170_02.mType) == EITEM_TYPE.randombox_immediately)
                                {
                                    pTVar9 = TableManager.Instance;
                                    GVar22 = pTVar9.GetPackageTable(iVar5);
                                    var auStack_170_03 = GVar22.mRewards[0];
                                    ICCHFBBAFKP_01 = (auStack_170_03.mRewardValue) + (ICCHFBBAFKP_01);
                                }
                            }
                            else
                            {
                                auStack_170_01 = pLVar10[index];
                                if ((auStack_170_01.mType) == EGAME_GOODS_TYPE.COSTUME)
                                {
                                    ICCHFBBAFKP = (ICCHFBBAFKP) + (1);
                                }
                            }
                        }
                    }
                    index = (index) + (1);
                }
                iVar18 = (iVar18) + (1);
            }
            if ((0) < (iVar20))
            {
                bVar4 = UIUtilityClass.IsEnoughSlot(iVar20);
                if (!(bVar4))
                {
                    pCVar11 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    ppSVar16 = "shop0011";
                    pSVar12 = pTVar9.GetDescription(ppSVar16);
                    pCVar11.ShowOk(pSVar12, string.Empty, string.Empty, null);
                    return;
                }
            }
            if ((0) < (ICCHFBBAFKP_01))
            {
                bVar4 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, ICCHFBBAFKP_01);
                if (!(bVar4))
                {
                    pTVar9 = TableManager.Instance;
                    bVar4 = pTVar9.IsBlockedFunctionControl("135_7_3");
                    if (bVar4)
                    {
                        pCVar11 = CommonMessageBox.Instance;
                        pTVar9 = TableManager.Instance;
                        ppSVar16 = "guardianmanage_0209";
                        pSVar12 = pTVar9.GetDescription(ppSVar16);
                        pCVar11.ShowOk(pSVar12, string.Empty, string.Empty, null);
                        return;
                    }
                    pCVar11 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar12 = pTVar9.GetDescription("letter_sys_008");
                    AACDGMKJPIM = string.Empty;
                    pCVar11.ShowYesNo(pSVar12, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        ToReverse pTVar1;
                        if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        pTVar1 = ToReverse.Begin(Goto.Type.Lobby);
                        pTVar1 = pTVar1.GotoType(Goto.Type.Char, 2, 0);
                        pTVar1.End();
                        return;
                    });
                    return;
                }
            }
            if ((0) < (ICCHFBBAFKP_00))
            {
                bVar4 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, ICCHFBBAFKP_00);
                if (!(bVar4))
                {
                    pTVar9 = TableManager.Instance;
                    bVar4 = pTVar9.IsBlockedFunctionControl("135_7_3");
                    if (bVar4)
                    {
                        pCVar11 = CommonMessageBox.Instance;
                        pTVar9 = TableManager.Instance;
                        ppSVar16 = "guardianmanage_0261";
                        pSVar12 = pTVar9.GetDescription(ppSVar16);
                        pCVar11.ShowOk(pSVar12, string.Empty, string.Empty, null);
                        return;
                    }
                    pCVar11 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar12 = pTVar9.GetDescription("letter_sys_011");
                    AACDGMKJPIM = string.Empty;
                    pCVar11.ShowYesNo(pSVar12, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        ToReverse pTVar1;
                        if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        pTVar1 = ToReverse.Begin(Goto.Type.Lobby);
                        pTVar1 = pTVar1.GotoType(Goto.Type.Char, 2, 1);
                        pTVar1.End();
                        return;
                    });
                    return;
                }
            }
            if ((0) < (ICCHFBBAFKP))
            {
                bVar4 = UIUtilityClass.IsEnoughCostumeSlot(ICCHFBBAFKP);
                if (!(bVar4))
                {
                    pCVar11 = CommonMessageBox.Instance;
                    pTVar9 = TableManager.Instance;
                    pSVar12 = pTVar9.GetDescription("shop0084");
                    AACDGMKJPIM = string.Empty;
                    pCVar11.ShowYesNo(pSVar12, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        bool bVar1;
                        TableManager this_00;
                        UIManager this_01;
                        ToReverse pTVar2;

                        if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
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
                        pTVar2 = ToReverse.Begin(Goto.Type.Lobby);
                        pTVar2 = pTVar2.GotoType(Goto.Type.Char, 2, 2);
                        pTVar2.End();
                        return;
                    });
                    return;
                }
            }
        }
        Action buyAction = () =>
        {
            ShopStr pGVar1;
            ShopStr GStack_740;
            ShopStr GStack_640;

            UIUtilityClass.LockScreen();
            pGVar1 = info;
            if ((info.mPriceId) == (0))
            {
                var auStack_540 = pGVar1;
                var auStack_140 = auStack_540;
                GStack_640 = auStack_140;
                this.SendPurchaseInappHive(GStack_640, () =>
                {
                    if ((this.BIHIAPIOELA) != (null))
                    {
                        var this_00 = this.BIHIAPIOELA;
                        this_00.Invoke();
                    }
                    this.CloseAction();
                    return;
                });
            }
            else
            {
                var auStack_540 = pGVar1;
                var auStack_340 = auStack_540;
                GStack_740 = auStack_340;
                this.SendPurchase(GStack_740, () =>
                {
                    if ((this.BIHIAPIOELA) != (null))
                    {
                        var this_00 = this.BIHIAPIOELA;
                        this_00.Invoke();
                    }
                    this.CloseAction();
                    return;
                });
            }
            return;
        };
        this_06 = UserInfo.Instance;
        var auStack_170_05 = this_06.UserInfoObj;
        pTVar9 = TableManager.Instance;
        GVar23 = pTVar9.GetGameInfo(0x49446, 0);
        if ((auStack_170_05.mCharSlotNum) >= (GVar23.mValue01))
        {
            pTVar9 = TableManager.Instance;
            GVar22 = pTVar9.GetPackageTable(info.mPackageId);
            pLVar13 = GVar22.mRewards;
            iVar18 = 0;
            while (true)
            {
                iVar5 = pLVar13.Count;
                if ((iVar5) <= (iVar18))
                {
                    break;
                }
                pTVar9 = TableManager.Instance;
                var auStack_170_06 = pLVar13[iVar18];
                pLVar10 = pTVar9.GetRewardTable(auStack_170_06.mRewardTableID);
                iVar20 = 0;
                while (true)
                {
                    iVar5 = pLVar10.Count;
                    if ((iVar5) <= (iVar20))
                    {
                        break;
                    }
                    var auStack_170_07 = pLVar10[iVar20];
                    if ((auStack_170_07.mType) == EGAME_GOODS_TYPE.ITEM)
                    {
                        pTVar9 = TableManager.Instance;
                        GStack_298 = pLVar10[iVar20];
                        var auStack_170_08 = pTVar9.GetItemInfo(GStack_298.mRewardID);
                        if ((auStack_170_08.mType) == EITEM_TYPE.slot_add)
                        {
                            pCVar11 = CommonMessageBox.Instance;
                            pTVar9 = TableManager.Instance;
                            pSVar12 = pTVar9.GetDescription("common_msg0036");
                            AACDGMKJPIM = string.Empty;
                            pCVar11.ShowYesNo(pSVar12, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                            {
                                if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                                {
                                    return;
                                }
                                buyAction.Invoke();
                                return;
                            });
                            return;
                        }
                    }
                    iVar20 = (iVar20) + (1);
                }
                iVar18 = (iVar18) + (1);
            }
        }
        if ((buyAction) != (null))
        {
            buyAction.Invoke();
            return;
        }
    }

    public override void Awake()
    {
        string n;
        GameObject pGVar1;
        SmallType pUVar3;
        NormalType pUVar4;
        BigBannerType pUVar5;
        BigType pUVar6;
        Transform pTVar7;
        GameObject[] pGVar8;
        long lVar9;
        int uVar10;
        int uStack_54;

        base.Awake();
        uVar10 = 0;
        while (true)
        {
            pGVar8 = this.LEOLINFHPJO;
            if ((pGVar8.Length) <= (uVar10))
            {
                break;
            }
            pTVar7 = this.LOOBBJGDEEF;
            uStack_54 = uVar10;
            n = UtilityClass.StrFormat("Type{0}", uStack_54);
            pTVar7 = pTVar7.Find(n);
            pGVar1 = pTVar7.gameObject;
            lVar9 = uVar10;
            uVar10 = (uVar10) + (1);
            pGVar8[lVar9] = pGVar1;
        }
        pUVar3 = pGVar8[0].AddComponent<SmallType>();
        pGVar8 = this.LEOLINFHPJO;
        this.LAOFFODPBKL = pUVar3;
        pUVar4 = pGVar8[1].AddComponent<NormalType>();
        pGVar8 = this.LEOLINFHPJO;
        this.BLDPCCDLFJB = pUVar4;
        pUVar5 = pGVar8[2].AddComponent<BigBannerType>();
        pGVar8 = this.LEOLINFHPJO;
        this.FEBPFEPJLDE = pUVar5;
        if ((pGVar8[3]) != (null))
        {
            pUVar6 = pGVar8[3].AddComponent<BigType>();
            pGVar8 = this.LEOLINFHPJO;
            this.BOJNOJPLKGF = pUVar6;
            if ((4) < (pGVar8.Length))
            {
                if ((pGVar8[4]) != (null))
                {
                    pUVar5 = pGVar8[4].AddComponent<BigBannerType>();
                    this.AIJECLKAAFE = pUVar5;
                    return;
                }
            }
        }
    }

    public UI_Shop_Purchase_Popup()
    {
        GameObject[] pGVar1;
        List<EquipmentObj> this_00;
        List<RewardItemObj> this_01;

        pGVar1 = new GameObject[5];
        this.LEOLINFHPJO = pGVar1;
        this_00 = new();
        this.BLANLADLAAE = this_00;
        this_01 = new();
        this.NMEDMHLPIKE = this_01;
        return;
    }

    public bool IsCharSlotExpandItem(ShopStr JJCOHDJCEAH)
    {
        int iVar1;
        TableManager pTVar2;
        List<RewardTableStr> this_00;
        List<InnerPackageDataStr> this_01;
        int index;
        int index_00;
        PackageStr GVar3;
        ItemTableStr GStack_d8;
        RewardTableStr GStack_88;

        pTVar2 = TableManager.Instance;
        GVar3 = pTVar2.GetPackageTable(JJCOHDJCEAH.mPackageId);
        this_01 = GVar3.mRewards;
        index = 0;
        do
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            pTVar2 = TableManager.Instance;
            var GStack_d8_1 = this_01[index];
            this_00 = pTVar2.GetRewardTable(GStack_d8_1.mRewardTableID);
            index_00 = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                var GStack_d8_2 = this_00[index_00];
                if ((GStack_d8_2.mType) == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar2 = TableManager.Instance;
                    GStack_88 = this_00[index_00];
                    GStack_d8 = pTVar2.GetItemInfo(GStack_88.mRewardID);
                    if ((GStack_d8.mType) == EITEM_TYPE.slot_add)
                    {
                        return true;
                    }
                }
                index_00 = (index_00) + (1);
            }
            index = (index) + (1);
        } while (true);
    }

    public bool IsNicknameCheckItem(ShopStr JJCOHDJCEAH)
    {
        int iVar1;
        TableManager pTVar2;
        List<RewardTableStr> this_00;
        List<InnerPackageDataStr> this_01;
        int index;
        int index_00;
        PackageStr GVar3;
        RewardTableStr GStack_88;

        pTVar2 = TableManager.Instance;
        GVar3 = pTVar2.GetPackageTable(JJCOHDJCEAH.mPackageId);
        this_01 = GVar3.mRewards;
        index = 0;
        do
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            pTVar2 = TableManager.Instance;
            var GStack_d8_00 = this_01[index];
            this_00 = pTVar2.GetRewardTable(GStack_d8_00.mRewardTableID);
            index_00 = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                var GStack_d8_02 = this_00[index_00];
                if ((GStack_d8_02.mType) == EGAME_GOODS_TYPE.ITEM)
                {
                    pTVar2 = TableManager.Instance;
                    GStack_88 = this_00[index_00];
                    var GStack_d8_03 = pTVar2.GetItemInfo(GStack_88.mRewardID);
                    if ((GStack_d8_03.mType) == EITEM_TYPE.nickname_change)
                    {
                        return true;
                    }
                }
                index_00 = (index_00) + (1);
            }
            index = (index) + (1);
        } while (true);
    }

    public void SendPurchase(ShopStr PHCIOFDAIAM, Action CLMJEMIFADL)
    {
        EGAME_GOODS_TYPE GVar2;
        int IEKAFBPOIKM;
        bool bVar3;
        UIManager this_01;
        NetworkManager this_03;
        HttpData_ShopBuy this_04;
        ShopStr GStack_240;

        var auStack_140 = PHCIOFDAIAM;
        var info = PHCIOFDAIAM;
        var ppMVar1 = info;
        var callback = CLMJEMIFADL;
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
        GVar2 = (EGAME_GOODS_TYPE)info.mPriceId;
        if ((GVar2) != (EGAME_GOODS_TYPE.NONE))
        {
            var pOVar4 = info.mPriceValue;
            bVar3 = UIUtilityClass.IsEnoughGoods(GVar2, (int)pOVar4);
            if (!(bVar3))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(GVar2, null, null);
                return;
            }
        }
        GStack_240 = ppMVar1;
        bVar3 = this.IsRandomBox(GStack_240);
        var isRandomBox = bVar3;
        this_03 = NetworkManager.Instance;
        IEKAFBPOIKM = ppMVar1.mId;
        this_04 = new(IEKAFBPOIKM);
        this_03.SendPacket<HttpData_ShopBuy>(this_04, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar2;
            int iVar3;
            List<object> this_00;
            Dictionary<string, object> GDCDAPAAKAG;
            UserInfo pUVar4;
            CommonMessageBox this_01;
            TableManager this_02;
            string NIALLLEJJJA;
            List<RewardItemObj.Item> this_03;
            string ppSVar5;
            List<EquipmentObj> pLVar7;
            List<RewardItemObj> pLVar8;
            int index;
            RewardItemObj item;
            ShopStr GStack_5e0;
            CharacterObj GStack_4b8;
            Action this_04;

            pLVar7 = this.BLANLADLAAE;
            pLVar7.Clear();
            pLVar8 = this.NMEDMHLPIKE;
            pLVar8.Clear();
            bVar2 = KPKFOPLHEJN.ContainsKey("reward_item_list");
            if (bVar2)
            {
                this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
                index = 0;
                do
                {
                    GDCDAPAAKAG = this_00[index] as Dictionary<string, object>;
                    item = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                    this_03 = item.mReward_item_obj_list;
                    switch (item.mItemType)
                    {
                        case EGAME_GOODS_TYPE.CHAR:
                            pUVar4 = UserInfo.Instance;
                            var auStack_1e0 = this_03[0];
                            var auStack_3b0 = auStack_1e0;
                            GStack_4b8 = auStack_3b0.mCharObj;
                            pUVar4.AddNewChar(GStack_4b8);
                            break;
                        case EGAME_GOODS_TYPE.ITEM:
                            pUVar4 = UserInfo.Instance;
                            auStack_1e0 = this_03[0];
                            pUVar4.AddItemObj(auStack_1e0.mItemObj);
                            pLVar8 = this.NMEDMHLPIKE;
                            pLVar8.Add(item);
                            break;
                        case EGAME_GOODS_TYPE.EQUIPMENT:
                            pUVar4 = UserInfo.Instance;
                            auStack_1e0 = this_03[0];
                            var auStack_228 = auStack_1e0.mEquipObj;
                            var GStack_270 = auStack_228;
                            pUVar4.AddNewEquip(GStack_270);
                            pLVar7 = this.BLANLADLAAE;
                            auStack_3b0 = this_03[0];
                            var auStack_3f8 = auStack_3b0.mEquipObj;
                            var GStack_a8 = auStack_3f8;
                            pLVar7.Add(GStack_a8);
                            break;
                        case EGAME_GOODS_TYPE.COSTUME:
                            pUVar4 = UserInfo.Instance;
                            auStack_1e0 = this_03[0];
                            pUVar4.AddNewCostume(auStack_1e0.mCostumeObj);
                            break;
                        default:
                            pLVar8 = this.NMEDMHLPIKE;
                            pLVar8.Add(item);
                            break;
                    }
                    index = (index) + (1);
                    iVar3 = this_00.Count;
                } while ((index) < (iVar3));
            }
            pUVar4 = UserInfo.Instance;
            pUVar4.SetShopObjList(KPKFOPLHEJN);
            if ((info.mReceiveMail) == (false))
            {
                if ((isRandomBox) != (false))
                {
                    this.CloseAction();
                    pLVar7 = this.BLANLADLAAE;
                    iVar3 = pLVar7.Count;
                    if ((iVar3) < (1))
                    {
                        iVar3 = this.NMEDMHLPIKE.Count;
                        if ((iVar3) < (1))
                        {
                            return;
                        }
                        pLVar8 = this.NMEDMHLPIKE;
                        iVar3 = this.NMEDMHLPIKE.Count;
                        GStack_5e0 = info;
                        this_04 = this.OpenRandomBox_Item(pLVar8, (iVar3) + (-(1)), GStack_5e0);
                    }
                    else
                    {
                        pLVar7 = this.BLANLADLAAE;
                        iVar3 = this.BLANLADLAAE.Count;
                        this_04 = this.OpenRandomBox_Equip(pLVar7, (iVar3) + (-(1)));
                    }
                    this_04.Invoke();
                    return;
                }
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                ppSVar5 = "shop0023";
            }
            else
            {
                this_01 = CommonMessageBox.Instance;
                this_02 = TableManager.Instance;
                ppSVar5 = "shop0024";
            }
            NIALLLEJJJA = this_02.GetDescription(ppSVar5);
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            this_04 = callback;
            this_04.Invoke();
            return;
        }, false);
        return;
    }

    public void SendPurchaseInappHive(ShopStr PHCIOFDAIAM, Action CLMJEMIFADL)
    {
        bool bVar1;
        GameInfo this_01;
        CommonMessageBox this_03;

        var auStack_140 = PHCIOFDAIAM;
        var info = auStack_140;
        var callback = CLMJEMIFADL;
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsUseHiveInApp;
        if (bVar1)
        {
            HiveV4Info.TryInappRestore((bool PGCBADOMOKE) =>
            {
                CommonMessageBox this_00;
                TableManager pTVar1;
                string pSVar2;
                string AHFAENKFOJE;
                string AACDGMKJPIM;

                if (PGCBADOMOKE)
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar1 = TableManager.Instance;
                    pSVar2 = pTVar1.GetDescription("server_msg0036");
                    AACDGMKJPIM = String.Empty;
                    pTVar1 = TableManager.Instance;
                    AHFAENKFOJE = pTVar1.GetDescription("common0003");
                    this_00.ShowOk(pSVar2, AACDGMKJPIM, AHFAENKFOJE, null);
                }
                pSVar2 = Inlined.FUN_01b280a4(info);
                HiveV4Info.PurchaseInapp(pSVar2, (IAPV4.IAPV4Receipt NNEGKLDCDKB) =>
                {
                    Action CLMJEMIFADL;
                    string pSVar1;
                    ShopStr GStack_230;

                    pSVar1 = NNEGKLDCDKB.hiveiapReceipt;
                    pSVar1 = Regex.Unescape(pSVar1);
                    UtilityClass.DeviceTestLogger("receipt to be convert", pSVar1);
                    var auStack_130 = info;
                    CLMJEMIFADL = callback;
                    GStack_230 = auStack_130;
                    this.SendPurchaseInappGameServer(GStack_230, NNEGKLDCDKB, CLMJEMIFADL);
                    return;
                }, (ResultAPI NOOCCCJJMLB) =>
                {
                    ResultAPI.ErrorCode GGENKBKPLEH;
                    CommonMessageBox this_00;
                    string NIALLLEJJJA;
                    TableManager this_01;
                    string AHFAENKFOJE;
                    string AACDGMKJPIM;

                    this_00 = CommonMessageBox.Instance;
                    GGENKBKPLEH = NOOCCCJJMLB.errorCode;
                    NIALLLEJJJA = HiveV4Info.ParseIapv4Result(GGENKBKPLEH);
                    AACDGMKJPIM = String.Empty;
                    this_01 = TableManager.Instance;
                    AHFAENKFOJE = this_01.GetDescription("common0003");
                    this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                    return;
                });
                return;
            }, false);
            return;
        }
        this_03 = CommonMessageBox.Instance;
        this_03.ShowDebug("ì?¸ì?± êµ¬ë§¤ ì??ë?? ì?¤í?¨", "ì?¸ì?± ê²°ì ?ë¥¼ í?  ì?? ì??ë?? ë¹?ë?? ì??ë??ë?¤.");
        callback.Invoke();
        return;
    }

    private void SendPurchaseInappGameServer(ShopStr gStack_230, IAPV4.IAPV4Receipt nNEGKLDCDKB, Action cLMJEMIFADL)
    {
        // this is unimplemented on purpose. this code SHOULD NOT be reachable.
        throw new NotImplementedException();
    }

    public bool IsRandomBox(ShopStr PHCIOFDAIAM)
    {
        int iVar1;
        TableManager pTVar2;
        List<RewardTableStr> this_00;
        List<InnerPackageDataStr> this_01;
        int index;
        int index_00;
        PackageStr GVar3;
        RewardTableStr GStack_88;

        if ((PHCIOFDAIAM.mReceiveMail) == (false))
        {
            pTVar2 = TableManager.Instance;
            GVar3 = pTVar2.GetPackageTable(PHCIOFDAIAM.mPackageId);
            this_01 = GVar3.mRewards;
            index = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                pTVar2 = TableManager.Instance;
                var GStack_d8_00 = this_01[index];
                this_00 = pTVar2.GetRewardTable(GStack_d8_00.mRewardTableID);
                index_00 = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index_00))
                    {
                        break;
                    }
                    var GStack_d8_01 = this_00[index_00];
                    if ((GStack_d8_01.mType) == EGAME_GOODS_TYPE.ITEM)
                    {
                        pTVar2 = TableManager.Instance;
                        GStack_88 = this_00[index_00];
                        var GStack_d8_02 = pTVar2.GetItemInfo(GStack_88.mRewardID);
                        if ((GStack_d8_02.mType) == EITEM_TYPE.randombox_immediately)
                        {
                            return true;
                        }
                    }
                    index_00 = (index_00) + (1);
                }
                index = (index) + (1);
            }
        }
        return false;
    }

    public Action OpenRandomBox_Equip(List<EquipmentObj> CBGBLKOFLDJ, int IDMNGAEOCBB)
    {
        Action action = null;
        var equipList = CBGBLKOFLDJ;
        var index = IDMNGAEOCBB;
        if ((0) < (IDMNGAEOCBB))
        {
            var pOVar1 = this.OpenRandomBox_Equip(equipList, (IDMNGAEOCBB) + (-(1)));
            action = pOVar1;
        }
        return () =>
        {
            Vector3 value;
            int iVar2;
            UIManager this_00;
            UI_Popup_Reward_Equip this_01;
            Transform this_02;
            List<EquipmentObj> this_03;
            EquipmentObj GStack_d0;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
            this_02 = this_01.transform;
            var auStack_88 = new Vector3(0.0f, 0.0f, -(100.0f));
            value = auStack_88;
            this_02.localPosition = value;
            if ((action) == (null))
            {
                action = () =>
                {
                    if ((this.BIHIAPIOELA) == (null))
                    {
                        return;
                    }
                    this.BIHIAPIOELA.Invoke();
                    return;
                };
            }
            this_03 = equipList;
            if ((this_03) != (null))
            {
                iVar2 = this_03.Count;
                if ((this_03) != (null))
                {
                    var auStack_88_00 = this_03[((iVar2) + (-(1))) - (index)];
                    GStack_d0 = auStack_88_00;
                    this_01.Init(GStack_d0, action);
                    return;
                }
            }
        };
    }

    public Action OpenRandomBox_Item(List<RewardItemObj> LDHJHDGFDKB, int IDMNGAEOCBB, ShopStr IBGOEPGMGBN)
    {
        ShopStr GStack_260;

        var itemList = LDHJHDGFDKB;
        var index = IDMNGAEOCBB;
        var auStack_160 = IBGOEPGMGBN;
        var shopInfo = IBGOEPGMGBN;
        Action action = null;

        if ((0) < (IDMNGAEOCBB))
        {
            GStack_260 = shopInfo;
            var pOVar1 = this.OpenRandomBox_Item(itemList, (IDMNGAEOCBB) + (-(1)), GStack_260);
            action = pOVar1;
        }
        return () =>
        {
            Vector3 value;
            int iVar2;
            UIManager this_00;
            UI_Popup_Reward this_01;
            Transform this_02;
            TableManager pTVar3;
            string pSVar4;
            string GAFAKDPMIEG;
            List<RewardItemObj> this_05;
            RewardItemObj LDINNJBBFJJ;
            ShopStr GStack_2e8;
            ItemTableStr GStack_1e8;
            RewardItemObj.Item GStack_198;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
            this_02 = this_01.transform;
            var GStack_198_00 = new Vector3(0.0f, 0.0f, -(100.0f));
            value = GStack_198_00;
            this_02.localPosition = value;
            if ((action) == (null))
            {
                action = () =>
                {
                    if ((this.BIHIAPIOELA) == (null))
                    {
                        return;
                    }
                    this.BIHIAPIOELA.Invoke();
                    return;
                };
            }
            this_05 = itemList;
            iVar2 = this_05.Count;
            LDINNJBBFJJ = this_05[((iVar2) + (-(1))) - (index)];
            pTVar3 = TableManager.Instance;
            if ((LDINNJBBFJJ.mReward_item_obj_list) != (null))
            {
                GStack_198 = LDINNJBBFJJ.mReward_item_obj_list[0];
                GStack_1e8 = pTVar3.GetItemInfo(GStack_198.mItemObj.mId);
                pTVar3 = TableManager.Instance;
                if ((pTVar3) != (null))
                {
                    pSVar4 = pTVar3.GetDescription("letter_present_accept_01");
                    pSVar4 = UtilityClass.StrFormat(pSVar4, GStack_1e8.mNameStr);
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        GAFAKDPMIEG = pTVar3.GetDescription("letter_sys_007");
                        this_01.Init(GAFAKDPMIEG, pSVar4, LDINNJBBFJJ, action, 0, string.Empty);
                        if ((shopInfo.mIsRePurchase) == (1))
                        {
                            var GStack_198_01 = shopInfo;
                            GStack_2e8 = GStack_198_01;
                            this_01.SetRePurchase(this.PurchaseAction, GStack_2e8);
                        }
                        return;
                    }
                }
            }
        };
    }
}