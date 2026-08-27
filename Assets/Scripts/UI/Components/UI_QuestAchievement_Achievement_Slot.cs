using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_QuestAchievement_Achievement_Slot : MonoBehaviour
{
    private const float BKBDGGCIMMH = 0.86f;
    private Transform LOOBBJGDEEF;
    private GameObject CDGNLNPENGI;
    private GameObject OLINPGCFILG;
    private GameObject JFBDNCFHBFA;
    private UISprite NKBLFILBADG;
    private UISprite PHLKOKIHKLC;
    private UISprite GCGJDAFFFOA;
    private UISprite AGCPBOMLIDP;
    private UISprite JABIJBJBLNN;
    private UILabel HMGMLAPEKHK;
    private UILabel AANOLOCJADB;
    private UILabel CLBPGHHJPOK;
    private UILabel MCKBJCOECME;
    private UILabel KPONMFPNGEF;
    private UIButton GHPJNJFENKA;
    private GameDefine.QuestArchievementStr KNMJKOEKELH;

    public bool IsClear
    {
        get => Quest.Manager.IsClear(KNMJKOEKELH.mID);
    }

    public bool IsComplete
    {
        get => Quest.Manager.IsComplete(KNMJKOEKELH.mID);
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UIButton pUVar4;
        UIButton pUVar6;
        UISprite pUVar7;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pTVar1 = pTVar1.Find("Group_Enable");
        pGVar2 = pTVar1.gameObject;
        this.CDGNLNPENGI = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Reward/Btn_Clear");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.GHPJNJFENKA = pUVar4;
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            int DACPJPKFMAG;
            TableManager this_00;
            string GKPINPJNDFO;

            DACPJPKFMAG = this.KNMJKOEKELH.mID;
            this_00 = TableManager.Instance;
            GKPINPJNDFO = this_00.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
            Quest.Manager.ReqReward(DACPJPKFMAG, GKPINPJNDFO);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Base");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar6.onClick;
        EventDelegate.Set(pLVar10, this.OpenPopup);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Reward/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AANOLOCJADB = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Reward/Label_Item/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.AGCPBOMLIDP = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Gauge/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Gauge/Gauge");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.NKBLFILBADG = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Gauge/Gauge_Full");
        pGVar2 = pTVar1.gameObject;
        this.JFBDNCFHBFA = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Gauge/Count/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CLBPGHHJPOK = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Reward/Btn_Clear/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("selectstage_0016");
        pUVar3.text = pSVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Group_Reward/Label_ing");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("achievement_btn_0004");
        pUVar3.text = pSVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete");
        pGVar2 = pTVar1.gameObject;
        this.OLINPGCFILG = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.KPONMFPNGEF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MCKBJCOECME = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Item/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.JABIJBJBLNN = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Gauge/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.GCGJDAFFFOA = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Gauge/Count/Label (1)");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common2015");
        pUVar3.text = pSVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Complete");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("selectstage_0017");
        pUVar3.text = pSVar9;
        return;
    }

    public void Show(bool PDGPAHHFJCA)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, PDGPAHHFJCA);
        return;
    }

    public void OpenPopup()
    {
        byte bVar1;
        bool IPDEGEOGDEJ;
        bool FMJIFECGPAL;
        UIManager this_00;
        UI_QuestAchievement_Popup_Detail this_01;
        string AHFAENKFOJE;
        TableManager this_02;
        string OMLCFKFLPOP;
        string LJAHOKOGPHG;
        string KAENJNPENMG;
        string OHKPKKHFHNI;
        string PLKKJMFEJAA;
        float BHKJKKLIKCO;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Detail) as UI_QuestAchievement_Popup_Detail;
        IPDEGEOGDEJ = this.OLINPGCFILG.activeSelf;
        FMJIFECGPAL = this.JFBDNCFHBFA.activeSelf;
        AHFAENKFOJE = this.HMGMLAPEKHK.text;
        this_02 = TableManager.Instance;
        OMLCFKFLPOP = this_02.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
        BHKJKKLIKCO = this.NKBLFILBADG.fillAmount;
        if ((this.PHLKOKIHKLC) != (null))
        {
            LJAHOKOGPHG = this.PHLKOKIHKLC.spriteName;
            KAENJNPENMG = this.CLBPGHHJPOK.text;
            var MHIGNCEKFDC = this.AGCPBOMLIDP.atlas;
            OHKPKKHFHNI = this.AGCPBOMLIDP.spriteName;
            if ((this.AANOLOCJADB) != (null))
            {
                PLKKJMFEJAA = this.AANOLOCJADB.text;
                this_01.SetData(IPDEGEOGDEJ, FMJIFECGPAL, AHFAENKFOJE, OMLCFKFLPOP, BHKJKKLIKCO, LJAHOKOGPHG, KAENJNPENMG, MHIGNCEKFDC, OHKPKKHFHNI, PLKKJMFEJAA, this.KNMJKOEKELH.mGotoType, this.KNMJKOEKELH.mGotoValue);
                return;
            }
        }
    }

    public void SetData(QuestArchievementStr PHCIOFDAIAM)
    {
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        bool uVar6;
        List<RewardTableStr> this_00;
        string ppSVar8;
        GameObject pGVar9;
        UILabel pUVar10;
        UISprite pUVar11;
        float fVar12;
        int iStack_10c;
        RewardTableStr GStack_108;
        RewardTableStr GStack_e0;

        int pEVar7;
        int IBCMBJBAJOD;

        pGVar9 = this.CDGNLNPENGI;
        UtilityClass.SetActiveSafe(pGVar9, false);
        UtilityClass.SetActiveSafe(this.OLINPGCFILG, false);
        UtilityClass.SetActiveSafe(this.JFBDNCFHBFA, false);
        pGVar9 = this.GHPJNJFENKA.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        this.KNMJKOEKELH = PHCIOFDAIAM;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription(this.KNMJKOEKELH.mTitle);
        this.HMGMLAPEKHK.text = pSVar5;
        this.KPONMFPNGEF.text = pSVar5;
        iVar3 = this.KNMJKOEKELH.mID;
        var auStack_b8 = Quest.Manager.Get(iVar3);
        var auStack_90 = auStack_b8;
        uVar6 = Inlined.FUN_01b27b14(auStack_90);
        if (!uVar6)
        {
            uVar6 = Inlined.FUN_01b27ae4(auStack_90);
            pGVar9 = this.CDGNLNPENGI;
            if (uVar6)
            {
                UtilityClass.SetActiveSafe(pGVar9, true);
                UtilityClass.SetActiveSafe(this.JFBDNCFHBFA, true);
                pGVar9 = this.GHPJNJFENKA.gameObject;
            }
        }
        else
        {
            pGVar9 = this.OLINPGCFILG;
        }
        UtilityClass.SetActiveSafe(pGVar9, true);
        this.NKBLFILBADG.fillAmount = ((auStack_90.mCondition_Value) / ((float)this.KNMJKOEKELH.mCondition_Value)) * (0.86f);
        fVar12 = this.NKBLFILBADG.fillAmount;
        if ((0.86) < (fVar12))
        {
            this.NKBLFILBADG.fillAmount = 0.86f;
        }
        this.PHLKOKIHKLC.spriteName = this.KNMJKOEKELH.mIcon_Res;
        this.GCGJDAFFFOA.spriteName = this.KNMJKOEKELH.mIcon_Res;
        uVar6 = Inlined.FUN_01b27ae4(auStack_90);
        pUVar10 = this.CLBPGHHJPOK;
        if (!uVar6)
        {
            pEVar7 = auStack_90.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar8 = "({0} / {1})";
        }
        else
        {
            pEVar7 = this.KNMJKOEKELH.mCondition_Value;
            IBCMBJBAJOD = this.KNMJKOEKELH.mCondition_Value;
            ppSVar8 = "[20F020]({0} / {1})[-]";
        }
        pSVar5 = UtilityClass.StrFormat(ppSVar8, pEVar7, IBCMBJBAJOD);
        pUVar10.text = pSVar5;
        pTVar4 = TableManager.Instance;
        this_00 = pTVar4.GetRewardTable(this.KNMJKOEKELH.mReward_ID);
        iVar3 = this_00.Count;
        if ((iVar3) == (0))
        {
            pSVar5 = string.Concat("RewardTableì?? í?´ë?¹ ì ?ë³´ê°? ì??ë?¤ : ", this.KNMJKOEKELH.mReward_ID);
            LogClass.DebugLogError(pSVar5, null);
        }
        else
        {
            var auStack_b8_1 = this_00[0];
            GStack_e0 = this_00[0];
            UIUtilityClass.LoadUISpriteInfomationToReward(auStack_b8_1.mType, GStack_e0.mRewardID, this.AGCPBOMLIDP);
            pUVar10 = this.AANOLOCJADB;
            GStack_108 = this_00[0];
            iStack_10c = GStack_108.mReward_value;
            pSVar5 = UtilityClass.StrFormat("x {0}", iStack_10c);
            pUVar10.text = pSVar5;
        }
        pUVar11 = this.JABIJBJBLNN;
        var LNENGBAHBKI = this.AGCPBOMLIDP.atlas;
        if ((pUVar11) != (null))
        {
            pUVar11.atlas = LNENGBAHBKI;
            pUVar11 = this.JABIJBJBLNN;
            pSVar5 = this.AGCPBOMLIDP.spriteName;
            pUVar11.spriteName = pSVar5;
            pUVar10 = this.MCKBJCOECME;
            pSVar5 = this.AANOLOCJADB.text;
            pUVar10.text = pSVar5;
            return;
        }
    }
}