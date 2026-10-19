using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_Sort;

public class UI_Pvp_Rank : BaseSubUI
{
    private UI_Pvp_Rank_Top100 PLIIPIIBJBC;
    private UI_Pvp_Rank_Grade CAAFJPPFAMM;
    private UI_Pvp_Rank_Friend DBFMMEILBJN;
    private UI_Pvp_Rank_Guild GPFGMNGAMAL;

    public enum eSTATE
    {
        TOP_100 = 0,
        GRADE = 1,
        FRIEND = 2,
        GUILD = 3
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar5;
        UI_Sort this_00;
        MenuData[] EEMFCPFOACA;
        UI_Pvp_Rank_Top100 this_01;
        UI_Pvp_Rank_Grade this_02;
        UI_Pvp_Rank_Friend this_03;
        UI_Pvp_Rank_Guild this_04;
        UIButton this_05;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Label_TabTitle");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("rankgame_0003");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Btn_DropList");
        pGVar5 = pTVar1.gameObject;
        this_00 = pGVar5.AddComponent<UI_Sort>();
        EEMFCPFOACA = new UI_Sort.MenuData[4];
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0006");
        MenuData pSStack_70 = new();
        Inlined.FUN_01db5c10(ref pSStack_70, pSVar4, () =>
        {
            this.SetState(eSTATE.TOP_100);
            return;
        });
        EEMFCPFOACA[0] = pSStack_70;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0007");
        MenuData pSStack_80 = new();
        Inlined.FUN_01db5c10(ref pSStack_80, pSVar4, () =>
        {
            this.SetState(eSTATE.GRADE);
            return;
        });
        EEMFCPFOACA[1] = pSStack_80;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0008");
        MenuData pSStack_90 = new();
        Inlined.FUN_01db5c10(ref pSStack_90, pSVar4, () =>
        {
            this.SetState(eSTATE.FRIEND);
            return;
        });
        EEMFCPFOACA[2] = pSStack_90;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("arena_0009");
        MenuData pSStack_a0 = new();
        Inlined.FUN_01db5c10(ref pSStack_a0, pSVar4, () =>
        {
            this.SetState(eSTATE.GUILD);
            return;
        });
        EEMFCPFOACA[3] = pSStack_a0;
        this_00.Init(EEMFCPFOACA);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Top 100");
        pGVar5 = pTVar1.gameObject;
        this_01 = pGVar5.AddComponent<UI_Pvp_Rank_Top100>();
        this.PLIIPIIBJBC = this_01;
        pGVar5 = this_01.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.PLIIPIIBJBC.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Grade Top 10");
        pGVar5 = pTVar1.gameObject;
        this_02 = pGVar5.AddComponent<UI_Pvp_Rank_Grade>();
        this.CAAFJPPFAMM = this_02;
        pGVar5 = this_02.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.CAAFJPPFAMM.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Friend");
        pGVar5 = pTVar1.gameObject;
        this_03 = pGVar5.AddComponent<UI_Pvp_Rank_Friend>();
        this.DBFMMEILBJN = this_03;
        pGVar5 = this_03.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.DBFMMEILBJN.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Guild");
        pGVar5 = pTVar1.gameObject;
        this_04 = pGVar5.AddComponent<UI_Pvp_Rank_Guild>();
        this.GPFGMNGAMAL = this_04;
        pGVar5 = this_04.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        this.GPFGMNGAMAL.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Btn_Reward");
        this_05 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = this_05.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            var _ = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_Reward) as UI_Pvp_Popup_Reward;
            return;
        });
        pTVar1 = this_05.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0005");
        pUVar2.text = pSVar4;
        return;
    }

    public void SetData()
    {
        this.SetState(eSTATE.TOP_100);
        return;
    }

    public void SetState(UI_Pvp_Rank.eSTATE HJPNBNKHEJO)
    {
        GameObject pGVar2;
        UI_Pvp_Rank_Top100 pUVar8;
        UI_Pvp_Rank_Grade pUVar9;
        UI_Pvp_Rank_Friend pUVar10;
        UI_Pvp_Rank_Guild pUVar11;

        pGVar2 = this.PLIIPIIBJBC.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.CAAFJPPFAMM.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.DBFMMEILBJN.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.GPFGMNGAMAL.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        switch (HJPNBNKHEJO)
        {
            case eSTATE.TOP_100:
                pGVar2 = this.PLIIPIIBJBC.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar8 = this.PLIIPIIBJBC;
                pUVar8.SetData();
                return;
            case eSTATE.GRADE:
                pGVar2 = this.CAAFJPPFAMM.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar9 = this.CAAFJPPFAMM;
                pUVar9.SetData();
                return;
            case eSTATE.FRIEND:
                break;
            case eSTATE.GUILD:
                pGVar2 = this.GPFGMNGAMAL.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pUVar11 = this.GPFGMNGAMAL;
                pUVar11.SetData();
                return;
            default:
                return;
        }
        pGVar2 = this.DBFMMEILBJN.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pUVar10 = this.DBFMMEILBJN;
        pUVar10.SetData();
        return;
    }
}