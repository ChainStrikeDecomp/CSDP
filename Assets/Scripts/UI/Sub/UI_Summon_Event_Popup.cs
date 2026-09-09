using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Summon_Event_Popup : BaseSubUI
{
    private GameDefine.SummonInfoStr _NELMHDOIJFG_k__BackingField;
    private DateTime DKCCNGAEHIF;
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel DFFBJPFIEDJ;
    private Dictionary<int, int> GINCDKKCOAG;
    private List<GameDefine.CharacterTableStr> GJIMFJJDMGE;
    private UILabel HMGMLAPEKHK;
    private GameObject LIMPKPGLDEJ;
    private GameObject HLOFFGNPIDL;
    private UI_UPGridReuse IMPNNBHEDEL;
    private UILabel LONDJCKGFNG;
    private UILabel CPJBNAHENGN;

    public class CharacterSlot : MonoBehaviour
    {
        private UISprite PHLKOKIHKLC;
        private UILabel LJGPIBIDCMC;
        private GameDefine.CharacterTableStr NGGAIBLPEGG;

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            UILabel pUVar3;
            UISprite this_00;
            GameObject this_01;
            UIEventTrigger x;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Name");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Sprite");
            this_00 = pTVar2.GetComponent<UISprite>();
            this.PHLKOKIHKLC = this_00;
            this_01 = this_00.gameObject;
            x = this_01.GetComponent<UIEventTrigger>();
            bVar1 = x != null;
            if (bVar1)
            {
                GKMEFHBPPKM = x.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.OnClick);
                return;
            }
            return;
        }

        public void OnClick()
        {
            UIManager this_00;
            UI_Collection_Info_Popup this_01;
            CharacterTableStr GStack_1a0;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
            var auStack_e8 = this.NGGAIBLPEGG;
            GStack_1a0 = auStack_e8;
            this_01.Set(GStack_1a0);
            return;
        }

        public void SetData(CharacterTableStr DMKNENCCNBM)
        {
            int BNIBFABJFMI;
            TableManager pTVar1;
            string pSVar2;
            UISprite AFGHGGHIJIN;
            UILabel this_00;
            CharRscTableStr GStack_c8;

            this.NGGAIBLPEGG = DMKNENCCNBM;
            pTVar1 = TableManager.Instance;
            pSVar2 = pTVar1.GetDescription("summon_0150");
            pSVar2 = string.Format(pSVar2, DMKNENCCNBM.mGrade);
            this_00 = this.LJGPIBIDCMC;
            pSVar2 = string.Format("{0} {1}", pSVar2, DMKNENCCNBM.mCharNameStr);
            this_00.text = pSVar2;
            pTVar1 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(DMKNENCCNBM);
            GStack_c8 = pTVar1.GetCharResourceTable(BNIBFABJFMI);
            AFGHGGHIJIN = this.PHLKOKIHKLC;
            UIUtilityClass.SetSprite(GStack_c8.mPortraitSprite, AFGHGGHIJIN);
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject pGVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        UIButton pUVar4;
        Callback this_01;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Description");
        pGVar3 = pTVar1.gameObject;
        this.LIMPKPGLDEJ = pGVar3;
        pTVar1 = pGVar3.transform;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Description02");
        pGVar3 = pTVar1.gameObject;
        this.HLOFFGNPIDL = pGVar3;
        pTVar1 = pGVar3.transform;
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("summon_0152");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Time");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.DFFBJPFIEDJ = pUVar2;
        pUVar2.text = string.Empty;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Btn_Close");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.OnButtonClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Scroll View/Grid");
        var pUVar4_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar4_1;
        pUVar4_1.InitSlots<CharacterSlot>(this.InitCharacterSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Scroll View02/Grid");
        pUVar4_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.IMPNNBHEDEL = pUVar4_1;
        pUVar4_1.InitSlots<CharacterSlot>(this.InitCharacterSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Description03");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.LONDJCKGFNG = pUVar2;
        return;
    }

    public void Update()
    {
        DateTime d2;
        TimeSpan t1;
        TableManager this_00;
        string pSVar1;
        string arg1;
        UILabel this_01;
        DateTime d1;

        d2 = ServerTimeInfo.GetServerCurrentTime(true);
        d1 = this.DKCCNGAEHIF;
        t1 = d1 - d2;
        //t1 < TimeSpan.Zero;
        this_01 = this.DFFBJPFIEDJ;
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("shop0047");
        arg1 = UIUtilityClass.GetRemainTimeText(t1);
        pSVar1 = string.Format("{0} : {1}", pSVar1, arg1);
        this_01.text = pSVar1;
        return;
    }

    public UI_Summon_Event_Popup()
    {
        Dictionary<int, int> this_00;
        List<CharacterTableStr> this_01;

        this_00 = new();
        this.GINCDKKCOAG = this_00;
        this_01 = new();
        this.GJIMFJJDMGE = this_01;
        return;
    }

    public void InitCharacterSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        int iVar1;
        CharacterSlot this_00;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this_00 = KPABBBGBLAP.GetComponent<CharacterSlot>();
        iVar1 = this.GJIMFJJDMGE.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            GStack_f8 = this.GJIMFJJDMGE[IDMNGAEOCBB];
            GStack_1b0 = GStack_f8;
            this_00.SetData(GStack_1b0);
        }
        return;
    }

    public void OnButtonClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Event_Popup);
        return;
    }

    public void SetData(UI_Summon LLHGOKOKLFA, SummonInfoStr KDKDABOMHEC)
    {
        string ppSVar1;
        int iVar3;
        bool bVar4;
        int iVar5;
        DateTime DVar6;
        List<RewardTableStr> this_00;
        TableManager pTVar7;
        UILabel pUVar8;
        UI_UPGridReuse this_01;
        int iVar9;
        string pSVar10;
        List<int> pLVar11;
        int index;
        int key;
        List<CharacterTableStr> this_02;
        Dictionary<int, int> this_03;

        this._NELMHDOIJFG_k__BackingField = KDKDABOMHEC;
        iVar5 = this._NELMHDOIJFG_k__BackingField.mEndDate;
        DVar6 = UtilityClass.GetDateTime(iVar5);
        this.DKCCNGAEHIF = DVar6;
        iVar9 = 0;
        while (true)
        {
            pLVar11 = this._NELMHDOIJFG_k__BackingField.mRewardProductList;
            iVar5 = pLVar11.Count;
            if ((iVar5) <= (iVar9))
            {
                break;
            }
            pTVar7 = TableManager.Instance;
            pLVar11 = this._NELMHDOIJFG_k__BackingField.mRewardProductList;
            iVar5 = pLVar11[iVar9];
            this_00 = pTVar7.GetRewardTable(iVar5);
            index = 0;
            while (true)
            {
                iVar5 = this_00.Count;
                if ((iVar5) <= (index))
                {
                    break;
                }
                var auStack_120 = this_00[index];
                if ((auStack_120.mEvent) != (0))
                {
                    pTVar7 = TableManager.Instance;
                    var aGStack_2a0 = this_00[index];
                    var auStack_120_1 = pTVar7.GetCharacterTable(aGStack_2a0.mRewardID);
                    iVar3 = auStack_120_1.mID;
                    if ((0) < (iVar3))
                    {
                        bVar4 = this.GINCDKKCOAG.ContainsKey(auStack_120_1.mCharacterGroupUID);
                        if (!(bVar4))
                        {
                            this_02 = this.GJIMFJJDMGE;
                            this_02.Add(auStack_120_1);
                            this_03 = this.GINCDKKCOAG;
                            iVar5 = this.GJIMFJJDMGE.Count;
                            this_03.Add(auStack_120_1.mCharacterGroupUID, (iVar5) + (-(1)));
                        }
                    }
                }
                index = (index) + (1);
            }
            iVar9 = (iVar9) + (1);
        }
        iVar9 = this._NELMHDOIJFG_k__BackingField.mId;
        ppSVar1 = "summon_0148_1";
        if ((iVar9) != (UI_Summon.EVENT_SUMMON_ID_2))
        {
            ppSVar1 = "summon_0148";
        }
        pSVar10 = ppSVar1;
        pUVar8 = this.CPJBNAHENGN;
        pTVar7 = TableManager.Instance;
        pSVar10 = pTVar7.GetDescription(pSVar10);
        pUVar8.text = pSVar10;
        this_01 = this.OKANNJAGFLH;
        iVar5 = this.GJIMFJJDMGE.Count;
        this_01.UpdateSlotDatas(iVar5);
        pUVar8 = this.HMGMLAPEKHK;
        pTVar7 = TableManager.Instance;
        pSVar10 = pTVar7.GetDescription("summon_0147");
        pUVar8.text = pSVar10;
        return;
    }
}