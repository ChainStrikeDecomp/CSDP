using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_View : BaseSubUI
{
    private GameObject ECGLLMCHEDP;
    private UILabel CPACPEGOCHK;
    private UILabel PKJLHKIFCJI;
    private GameObject FMHBBJHJIKB;
    private UILabel NDJCNPAJELC;
    private UILabel IGGMMDOGJKI;
    private GameObject JIJOGKKPPPD;
    private GameObject GJJCOIMCGCD;

    public void Init()
    {
        Transform pTVar2;
        UIButton pUVar3;
        UILabel pUVar5;
        TableManager this_00;
        string pSVar6;
        UIManager this_01;
        UI_ChatBar this_02;
        GameObject pGVar7;
        RealTimePvPManager pRVar8;
        UISprite pUVar9;
        RealTimeBattleRankObj GStack_140;
        RealTimeBattleRankObj GStack_108;
        RealTimeBattleRankObj GStack_d0;
        RealTimeBattleRankObj GStack_98;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_SystemMenu/Button/Button_Quit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, ClickQuit);
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar6 = this_00.GetDescription("battleresult_0033");
        pUVar5.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_SystemMenu/Chat/Btn_Chat");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar3.transform;
        this_02.Init(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Player/Stone_00");
        pGVar7 = pTVar2.gameObject;
        this.ECGLLMCHEDP = pGVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Player/Label_Count");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.CPACPEGOCHK = pUVar5;
        pTVar2 = pUVar5.transform;
        pTVar2 = pTVar2.Find("Label_Max");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.PKJLHKIFCJI = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Enemy/Stone_00");
        pGVar7 = pTVar2.gameObject;
        this.FMHBBJHJIKB = pGVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Enemy/Label_Count");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.NDJCNPAJELC = pUVar5;
        pTVar2 = pUVar5.transform;
        pTVar2 = pTVar2.Find("Label_Max");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.IGGMMDOGJKI = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Player/Burning");
        pGVar7 = pTVar2.gameObject;
        this.JIJOGKKPPPD = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Enemy/Burning");
        pGVar7 = pTVar2.gameObject;
        this.GJJCOIMCGCD = pGVar7;
        UtilityClass.SetActiveSafe(pGVar7, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Player/Group_Name/Label_Name");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pRVar8 = RealTimePvPManager.Instance;
        GStack_98 = pRVar8.MyOrWatchUserInfo;
        pUVar5.text = GStack_98.mGameNickName;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Player/Group_Name/Label_Name/Flag");
            pUVar9 = pTVar2.GetComponent<UISprite>();
            pRVar8 = RealTimePvPManager.Instance;
            GStack_d0 = pRVar8.MyOrWatchUserInfo;
            pSVar6 = UIUtilityClass.GetFlagName(GStack_d0.mCountry);
            pUVar9.spriteName = pSVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Enemy/Group_Name/Label_Name");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            pRVar8 = RealTimePvPManager.Instance;
            GStack_108 = pRVar8.MatchingUserInfo;
            pUVar5.text = GStack_108.mGameNickName;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("UI_Battle_Ap/Group_AP_Enemy/Group_Name/Label_Name/Flag");
            if ((pTVar2) != (null))
            {
                pUVar9 = pTVar2.GetComponent<UISprite>();
                pRVar8 = RealTimePvPManager.Instance;
                GStack_140 = pRVar8.MatchingUserInfo;
                pSVar6 = UIUtilityClass.GetFlagName(GStack_140.mCountry);
                if ((pUVar9) != (null))
                {
                    pUVar9.spriteName = pSVar6;
                    return;
                }
            }
        }
    }

    public void ClickQuit()
    {
        string AACDGMKJPIM;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar1;
        RealTimePvPManager pRVar2;
        TableManager this_00;
        string NIALLLEJJJA;
        CommonMessageBox this_01;
        string ppSVar3;

        NIALLLEJJJA = string.Empty;
        pRVar2 = RealTimePvPManager.Instance;
        RVar1 = pRVar2.GetRealTimePvpState();
        if ((RVar1) == (RealTimePvPManager.EREALTIMEPVP_STATE.WATCHING))
        {
            this_00 = TableManager.Instance;
            ppSVar3 = "arena_0041";
        }
        else
        {
            pRVar2 = RealTimePvPManager.Instance;
            RVar1 = pRVar2.GetRealTimePvpState();
            if ((RVar1) != (RealTimePvPManager.EREALTIMEPVP_STATE.REPLAY))
            {
                this_01 = CommonMessageBox.Instance;
                AACDGMKJPIM = string.Empty;
                this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (LNENGBAHBKI) =>
                {
                    BattleRule this_00;
                    if ((LNENGBAHBKI) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = BattleRule.Instance;
                    this_00.NotifyBattleGiveUp();
                    return;
                });
                return;
            }
            this_00 = TableManager.Instance;
            ppSVar3 = "arena_0042";
        }
        NIALLLEJJJA = this_00.GetDescription(ppSVar3);
        this_01 = CommonMessageBox.Instance;
        AACDGMKJPIM = string.Empty;
        this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (LNENGBAHBKI) =>
        {
            BattleRule this_00;
            if ((LNENGBAHBKI) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = BattleRule.Instance;
            this_00.NotifyBattleGiveUp();
            return;
        });
        return;
    }


}