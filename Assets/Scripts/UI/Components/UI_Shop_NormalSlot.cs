using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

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
            Callback this_00;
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
                ppUVar11 = this.OKECODHKCIO;
                ppUVar11 = pUVar6;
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
            throw new NotImplementedException();
        }
    }
}