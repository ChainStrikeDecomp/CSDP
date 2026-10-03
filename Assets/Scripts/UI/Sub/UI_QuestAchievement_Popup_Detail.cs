using Goto;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPSceneManager;

[CanBack]
public class UI_QuestAchievement_Popup_Detail : BaseSubUI
{
    private UILabel BACOHOIGLEM;
    private UILabel HMGMLAPEKHK;
    private UISprite AGCPBOMLIDP;
    private UILabel AANOLOCJADB;
    private UISprite NKBLFILBADG;
    private UILabel CLBPGHHJPOK;
    private UISprite PHLKOKIHKLC;
    private UIButton CGDNGPGGFHD;
    private UIButton NIHBBLMEHNN;
    private GameObject JFBDNCFHBFA;
    private int JFNGPHLLBLD;
    private int FPFBMDBOHOH;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar4;
        UILabel pUVar5;
        UISprite pUVar6;
        GameObject pGVar7;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar10;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Ok");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.CGDNGPGGFHD = pUVar2;
        pLVar10 = pUVar2.onClick;
        EventDelegate.Set(pLVar10, this.Close);
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Goto");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.NIHBBLMEHNN = pUVar2;
        pLVar10 = pUVar2.onClick;
        EventDelegate.Set(pLVar10, this.OnGoto);
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Close");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, this.Close);
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Detail/Label_Contents");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.BACOHOIGLEM = pUVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Title/Label_Title");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Reward/Group Item/Item 1");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.AANOLOCJADB = pUVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Reward/Group Item/Item 1/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.AGCPBOMLIDP = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Detail/Group_Gauge/Gauge");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.NKBLFILBADG = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Detail/Group_Gauge/Count/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.CLBPGHHJPOK = pUVar5;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Detail/Group_Gauge/Gauge_Full");
        pGVar7 = pTVar1.gameObject;
        this.JFBDNCFHBFA = pGVar7;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Detail/Group_Gauge/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Ok/Label_No");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("quest_btn_0005");
        pUVar5.text = pSVar9;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Goto/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("quest_btn_0001");
        pUVar5.text = pSVar9;
        return;
    }

    public void Close()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_QuestAchievement_Popup_Detail);
        return;
    }

    public void OnGoto()
    {
        UPSceneManager this_00;

        this_00 = UPSceneManager.Instance;
        this_00.BeginFade(() =>
        {
            SceneType UVar2;
            UPSceneManager this_00;
            UIManager pUVar3;

            this_00 = UPSceneManager.Instance;
            UVar2 = this_00.CurrentSceneType;
            if ((UVar2) == (UPSceneManager.SceneType.Lobby))
            {
                pUVar3 = UIManager.Instance;
                pUVar3.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
            }
            else
            {
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_MainQuest);
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Achievement);
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
            }
            ToMove.Excute((Goto.Type)this.JFNGPHLLBLD, true, this.FPFBMDBOHOH, 0);
            return;
        }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void SetData(bool IPDEGEOGDEJ, bool FMJIFECGPAL, string AHFAENKFOJE, string OMLCFKFLPOP, float BHKJKKLIKCO, string LJAHOKOGPHG, string KAENJNPENMG, UIAtlas MHIGNCEKFDC, string OHKPKKHFHNI, string PLKKJMFEJAA, int ODBMLEFAAFB, int DGFPNGNLGBM)
    {
        Transform this_00;
        Transform this_01;
        GameObject pGVar2;
        Vector3 VVar3;
        Vector3 VStack_70;

        pGVar2 = this.JFBDNCFHBFA;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.HMGMLAPEKHK.text = AHFAENKFOJE;
        this.BACOHOIGLEM.text = OMLCFKFLPOP;
        UtilityClass.SetActiveSafe(this.JFBDNCFHBFA, (IPDEGEOGDEJ) || (FMJIFECGPAL));
        this.NKBLFILBADG.fillAmount = BHKJKKLIKCO;
        this.PHLKOKIHKLC.spriteName = LJAHOKOGPHG;
        this.CLBPGHHJPOK.text = KAENJNPENMG;
        this.AGCPBOMLIDP.atlas = MHIGNCEKFDC;
        this.AGCPBOMLIDP.spriteName = OHKPKKHFHNI;
        this.AANOLOCJADB.text = PLKKJMFEJAA;
        this.JFNGPHLLBLD = ODBMLEFAAFB;
        this.FPFBMDBOHOH = DGFPNGNLGBM;
        pGVar2 = this.NIHBBLMEHNN.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (ODBMLEFAAFB) != (0));
        if ((ODBMLEFAAFB) == (0))
        {
            this_00 = this.CGDNGPGGFHD.transform;
            this_01 = this.CGDNGPGGFHD.transform;
            VVar3 = this_01.localPosition;
            VStack_70 = new(0, VVar3.y, 0);
            VVar3.z = VStack_70.z;
            VVar3.x = VStack_70.x;
            VVar3.y = VStack_70.y;
            this_00.localPosition = VVar3;
        }
        return;
    }
}