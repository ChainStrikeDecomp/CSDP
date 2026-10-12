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
    }
}