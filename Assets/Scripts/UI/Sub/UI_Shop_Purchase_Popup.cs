using System;
using System.Collections.Generic;
using System.Linq;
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
            throw new NotImplementedException();
        }

        public void ClickPurchase()
        {
            throw new NotImplementedException();
        }

        public void Set(UI_Shop_Purchase_Popup.Type LJNMLCDBPNL, ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            throw new NotImplementedException();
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

        public void Set(UI_Shop_Purchase_Popup.Type LJNMLCDBPNL, ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void ClickPurchase()
        {
            throw new NotImplementedException();
        }

        public void InitSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
        {
            throw new NotImplementedException();
        }

        public void Set(ShopStr IBGOEPGMGBN, Action HAJDHAGNGOK, Action<ShopStr> CDALOKJDOGH)
        {
            throw new NotImplementedException();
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
                throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void ClickPurchase()
        {
            throw new NotImplementedException();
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
                            this_03.Set(OMFLOJFMKNO, new(), this.CloseAction, this.PurchaseAction);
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
        throw new NotImplementedException();
    }

    public void PurchaseAction(GameDefine.ShopStr PHCIOFDAIAM)
    {
        throw new NotImplementedException();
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
}