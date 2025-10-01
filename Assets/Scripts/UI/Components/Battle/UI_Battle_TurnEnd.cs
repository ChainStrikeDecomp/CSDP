using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Battle_TurnEnd : MonoBehaviour
{
    private UIPlayTween KBAIKKALGIM;

    public void Init()
    {
        Transform pTVar1;
        UIButton this_00;
        UIWidget this_02;
        UILabel this_03;
        TableManager this_04;
        string LNENGBAHBKI;
        UIPlayTween pUVar2;
        Color LNENGBAHBKI_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Button");
        this_00 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(this_00.onClick, ClickTurnEnd);
        this_02 = this_00.GetComponent<UISprite>();
        LNENGBAHBKI_00 = this_02.color;
        this_00.defaultColor = LNENGBAHBKI_00;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Label");
        this_03 = pTVar1.GetComponent<UILabel>();
        this_04 = TableManager.Instance;
        LNENGBAHBKI = this_04.GetDescription("battle0038");
        this_03.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Button");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        return;
    }

    public void ClickTurnEnd()
    {
        bool bVar1;
        int iVar2;
        UI_Battle pUVar3;
        BattlePartyManager pBVar4;
        BattlePartyManager this_00;
        BattleParty pBVar5;
        BattleRule this_01;

        pUVar3 = UI_Battle.Instance;
        pUVar3.ShowTurnEndButton(false);
        pUVar3 = UI_Battle.Instance;
        pUVar3.DeactiveRevivalUI();
        pBVar4 = BattlePartyManager.Instance;
        this_00 = BattlePartyManager.Instance;
        pBVar5 = this_00.GetUserParty();
        iVar2 = pBVar5.GetUID();
        bVar1 = pBVar4.IsEnableTurnParty(iVar2);
        if (!(bVar1))
        {
            return;
        }
        this_01 = BattleRule.Instance;
        pBVar4 = BattlePartyManager.Instance;
        pBVar5 = pBVar4.GetUserParty();
        iVar2 = pBVar5.GetUID();
        this_01.NotifyTurnEnd(iVar2);
        return;
    }

    public void Show(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.gameObject;
        if (ONABENKMFJP)
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            this.KBAIKKALGIM.Play(true);
            return;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }
}