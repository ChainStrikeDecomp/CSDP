using Quest.Table;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_QuestAchievement_TimeLimited_Slot : MonoBehaviour
{
    private const float BKBDGGCIMMH = 0.86f;
    private Transform LOOBBJGDEEF;
    private GameObject CDGNLNPENGI;
    private GameObject OLINPGCFILG;
    private GameObject JFBDNCFHBFA;
    private UILabel HMGMLAPEKHK;
    private UILabel AANOLOCJADB;
    private UILabel CLBPGHHJPOK;
    private UILabel MCKBJCOECME;
    private UILabel KPONMFPNGEF;
    private UISprite AGCPBOMLIDP;
    private UISprite NKBLFILBADG;
    private UISprite PHLKOKIHKLC;
    private UISprite GCGJDAFFFOA;
    private UISprite JABIJBJBLNN;
    private UIButton GHPJNJFENKA;
    private GameDefine.QuestLimitedStr KNMJKOEKELH;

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
            Quest.Manager.ReqRewardLimited(DACPJPKFMAG, GKPINPJNDFO);
            return;
        });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Enable/Base/Deco");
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
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Title/Label_Title/Text");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common2015");
        pUVar3.text = pSVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Item");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MCKBJCOECME = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Item/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.JABIJBJBLNN = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Gauge/Icon");
        pUVar7 = pTVar1.GetComponent<UISprite>();
        this.GCGJDAFFFOA = pUVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_Complete/Group_Reward/Label_Complete");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("selectstage_0017");
        pUVar3.text = pSVar9;
        return;
    }

    public void OpenPopup()
    {
        int iVar1;
        bool IPDEGEOGDEJ;
        bool FMJIFECGPAL;
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        UIManager this_00;
        UI_QuestAchievement_Popup_Detail this_01;
        string AHFAENKFOJE;
        string LJAHOKOGPHG;
        string KAENJNPENMG;
        string OHKPKKHFHNI;
        string PLKKJMFEJAA;
        float BHKJKKLIKCO;
        int iStack_64;

        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
        iVar1 = this.KNMJKOEKELH.mID;
        iVar3 = Quest.Manager.AllClearID;
        if ((iVar1) == (iVar3))
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription(this.KNMJKOEKELH.mCondition_Desc);
            iStack_64 = Quest.Manager.UpdateLimitedQuestTotalCount();
            pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_64);
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Detail) as UI_QuestAchievement_Popup_Detail;
        IPDEGEOGDEJ = this.OLINPGCFILG.activeSelf;
        FMJIFECGPAL = this.JFBDNCFHBFA.activeSelf;
        AHFAENKFOJE = this.HMGMLAPEKHK.text;
        BHKJKKLIKCO = this.NKBLFILBADG.fillAmount;
        LJAHOKOGPHG = this.PHLKOKIHKLC.spriteName;
        if ((this.CLBPGHHJPOK) != (null))
        {
            KAENJNPENMG = this.CLBPGHHJPOK.text;
            var MHIGNCEKFDC = this.AGCPBOMLIDP.atlas;
            OHKPKKHFHNI = this.AGCPBOMLIDP.spriteName;
            PLKKJMFEJAA = this.AANOLOCJADB.text;
            this_01.SetData(IPDEGEOGDEJ, FMJIFECGPAL, AHFAENKFOJE, pSVar5, BHKJKKLIKCO, LJAHOKOGPHG, KAENJNPENMG, MHIGNCEKFDC, OHKPKKHFHNI, PLKKJMFEJAA, this.KNMJKOEKELH.mGotoType, this.KNMJKOEKELH.mGotoValue);
            return;
        }
    }

    public void SetData(QuestAchievementObj AEBECPIPKMK)
    {
        int iVar2;
        int iVar4;
        TableManager pTVar5;
        string pSVar6;
        bool uVar7;
        List<RewardTableStr> this_00;
        string ppSVar9;
        UISprite pUVar10;
        GameObject pGVar11;
        UILabel pUVar12;
        float fVar13;
        RewardTableStr GStack_f8;
        RewardTableStr GStack_d0;
        int iStack_54;

        int IBCMBJBAJOD;
        int pEVar8;

        pGVar11 = this.CDGNLNPENGI;
        UtilityClass.SetActiveSafe(pGVar11, false);
        UtilityClass.SetActiveSafe(this.OLINPGCFILG, false);
        UtilityClass.SetActiveSafe(this.JFBDNCFHBFA, false);
        pGVar11 = this.GHPJNJFENKA.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, false);
        iVar4 = AEBECPIPKMK.mID;
        var auStack_a8 = Limited.Get(iVar4);
        this.KNMJKOEKELH = auStack_a8;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription(this.KNMJKOEKELH.mTitle);
        this.HMGMLAPEKHK.text = pSVar6;
        this.KPONMFPNGEF.text = pSVar6;
        uVar7 = Inlined.FUN_01b27b14(AEBECPIPKMK);
        if (!uVar7)
        {
            uVar7 = Inlined.FUN_01b27ae4(AEBECPIPKMK);
            pGVar11 = this.CDGNLNPENGI;
            if (uVar7)
            {
                UtilityClass.SetActiveSafe(pGVar11, true);
                UtilityClass.SetActiveSafe(this.JFBDNCFHBFA, true);
                pGVar11 = this.GHPJNJFENKA.gameObject;
            }
        }
        else
        {
            pGVar11 = this.OLINPGCFILG;
        }
        UtilityClass.SetActiveSafe(pGVar11, true);
        this.PHLKOKIHKLC.spriteName = this.KNMJKOEKELH.mIcon_Res;
        this.GCGJDAFFFOA.spriteName = this.KNMJKOEKELH.mIcon_Res;
        iVar2 = AEBECPIPKMK.mGoalValue;
        this.NKBLFILBADG.fillAmount = ((AEBECPIPKMK.mCondition_Value) / ((float)iVar2)) * (0.86f);
        fVar13 = this.NKBLFILBADG.fillAmount;
        if ((0.86) < (fVar13))
        {
            this.NKBLFILBADG.fillAmount = 0.86f;
        }
        uVar7 = Inlined.FUN_01b27ae4(AEBECPIPKMK);
        pUVar12 = this.CLBPGHHJPOK;
        GStack_d0.mID = iVar2;
        if (!uVar7)
        {
            pEVar8 = AEBECPIPKMK.mCondition_Value;
            IBCMBJBAJOD = GStack_d0.mID;
            ppSVar9 = "({0} / {1})";
        }
        else
        {
            pEVar8 = iVar2;
            IBCMBJBAJOD = GStack_d0.mID;
            ppSVar9 = "[20F020]({0} / {1})[-]";
        }
        pSVar6 = UtilityClass.StrFormat(ppSVar9, pEVar8, IBCMBJBAJOD);
        pUVar12.text = pSVar6;
        pTVar5 = TableManager.Instance;
        this_00 = pTVar5.GetRewardTable(this.KNMJKOEKELH.mReward_ID);
        iVar4 = this_00.Count;
        if ((iVar4) == (0))
        {
            pEVar8 = this.KNMJKOEKELH.mReward_ID;
            pSVar6 = string.Concat("ë³´ì?? í??ì?´ë¸?ì??ì?? ë?¤ì?? IDë¥¼ ì°¾ì?? ì?? ì??ë?¤ : ", pEVar8);
            LogClass.DebugLogError(pSVar6, null);
        }
        else
        {
            var auStack_a8_1 = this_00[0];
            GStack_d0 = this_00[0];
            UIUtilityClass.LoadUISpriteInfomationToReward(auStack_a8_1.mType, GStack_d0.mRewardID, this.AGCPBOMLIDP);
            pUVar12 = this.AANOLOCJADB;
            GStack_f8 = this_00[0];
            iStack_54 = GStack_f8.mReward_value;
            pSVar6 = UtilityClass.StrFormat("x {0}", iStack_54);
            pUVar12.text = pSVar6;
        }
        pUVar10 = this.JABIJBJBLNN;
        var LNENGBAHBKI = this.AGCPBOMLIDP.atlas;
        if ((pUVar10) != (null))
        {
            pUVar10.atlas = LNENGBAHBKI;
            pUVar10 = this.JABIJBJBLNN;
            pSVar6 = this.AGCPBOMLIDP.spriteName;
            pUVar10.spriteName = pSVar6;
            pUVar12 = this.MCKBJCOECME;
            pSVar6 = this.AANOLOCJADB.text;
            pUVar12.text = pSVar6;
            return;
        }
    }
}