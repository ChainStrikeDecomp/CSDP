using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Battle_Notification_Repeat : MonoBehaviour
{
    private GameObject OGHGCODMBDN;
    private UIPanel DIPAEFNKOJG;
    private bool ECCEOPAOMNH;

    public void Init()
    {
        TableManager pTVar1;
        string pSVar2;
        string pSVar3;
        GameInfo this_00;
        Transform pTVar4;
        UILabel this_01;
        UIButton pUVar5;
        GameObject BGPFPBHEKJL;
        UIPanel pUVar6;
        int iStack_34;

        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battle0066");
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("guardianmanage_0114");
        this_00 = GameInfo.Instance;
        iStack_34 = this_00.GetCount_CurRepeatBattle();
        pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_34.ToString());
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Img_Bg/Label");
        this_01 = pTVar4.GetComponent<UILabel>();
        pSVar2 = UtilityClass.StrFormat("{0}\n{1}\n", pSVar2, pSVar3);
        this_01.text = pSVar2;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/UI_Battle_Repeat_Btn_X");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, TurnOff);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Block");
        BGPFPBHEKJL = pTVar4.gameObject;
        this.OGHGCODMBDN = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base");
        pUVar6 = pTVar4.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar6;
        return;
    }

    public void InitCronousSeries(bool KILNGAHNPMF)
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;
        GameObject BGPFPBHEKJL;
        UIPanel pUVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Img_Bg/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("continuous_battle_06");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Battle_Repeat_Btn_X");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, TurnOffCronousSeriesBattle);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Block");
        BGPFPBHEKJL = pTVar1.gameObject;
        this.OGHGCODMBDN = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, KILNGAHNPMF);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pUVar3 = pTVar1.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar3;
        this.ECCEOPAOMNH = KILNGAHNPMF;
        return;
    }

    public void InitPvpSeries(bool KILNGAHNPMF)
    {
        TableManager pTVar1;
        string pSVar2;
        string pSVar3;
        UserInfo this_00;
        UserGoodsObj pGVar4;
        Transform pTVar5;
        UILabel this_01;
        UIButton pUVar6;
        GameObject BGPFPBHEKJL;
        UIPanel pUVar7;
        int iStack_34;

        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("arena_0107");
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("arena_0123");
        this_00 = UserInfo.Instance;
        pGVar4 = this_00.Goods;
        iStack_34 = pGVar4.mPvpTicket;
        pSVar3 = UtilityClass.StrFormat("{0} {1}", pSVar3, iStack_34.ToString());
        pSVar2 = UtilityClass.StrFormat("{0}\n{1}\n", pSVar2, pSVar3);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Img_Bg/Label");
        this_01 = pTVar5.GetComponent<UILabel>();
        this_01.text = pSVar2;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/UI_Battle_Repeat_Btn_X");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6.onClick, TurnOffPvpSeriesBattle);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Block");
        BGPFPBHEKJL = pTVar5.gameObject;
        this.OGHGCODMBDN = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, KILNGAHNPMF);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base");
        pUVar7 = pTVar5.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar7;
        this.ECCEOPAOMNH = KILNGAHNPMF;
        return;
    }

    public void TurnOff()
    {
        GameObject BGPFPBHEKJL;
        GameInfo this_00;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = GameInfo.Instance;
        this_00.InitCount_RepeatBattle();
        return;
    }

    public void TurnOffCronousSeriesBattle()
    {
        GameObject BGPFPBHEKJL;
        GameInfo pGVar1;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pGVar1 = GameInfo.Instance;
        pGVar1.SetStopCronusSeriesBattle();
        if ((this.ECCEOPAOMNH) == (false))
        {
            return;
        }
        pGVar1 = GameInfo.Instance;
        pGVar1.ShowCronousSeriesBattleReward();
        return;
    }

    public void TurnOffPvpSeriesBattle()
    {
        GameObject BGPFPBHEKJL;
        GameInfo pGVar1;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pGVar1 = GameInfo.Instance;
        pGVar1.SetStopPvpSeriesBattle();
        if ((this.ECCEOPAOMNH) == (false))
        {
            return;
        }
        pGVar1 = GameInfo.Instance;
        pGVar1.ShowPvpSeriesBattleReward();
        return;
    }

    public void SetLayer(int NLMDKEGPCAH)
    {
        Transform AFLMBLNFPKE;
        string IBNNNEKJJJF;
        AFLMBLNFPKE = this.transform;
        IBNNNEKJJJF = LayerMask.LayerToName(NLMDKEGPCAH);
        UtilityClass.ChangeLayersRecursively(AFLMBLNFPKE, IBNNNEKJJJF);
        return;
    }

    public void SetBlock(bool HMJKFJGNEOP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.OGHGCODMBDN;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, HMJKFJGNEOP);
        return;
    }

    public void SetDepth(int MPFFGBMJENO)
    {
        this.DIPAEFNKOJG.depth = MPFFGBMJENO;
        return;
    }
}