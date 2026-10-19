using System;
using UnityEngine;

public class UI_Pvp_Flow : BaseSubUI
{
    private UI_Pvp_Flow_Matching KJJALNLGGGP;
    private UI_Pvp_Flow_Opening POGDEGLFAIC;

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_Pvp_Flow_Matching pUVar3;
        UI_Pvp_Flow_Opening pUVar4;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Matching");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UI_Pvp_Flow_Matching>();
        this.KJJALNLGGGP = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Anchor/Opening");
        pGVar2 = pTVar1.gameObject;
        pUVar4 = pGVar2.AddComponent<UI_Pvp_Flow_Opening>();
        this.POGDEGLFAIC = pUVar4;
        return;
    }

    public void ShowMatching(UI_Pvp_Flow_Matching.eSTATE DJGCFHHJPLL, Action MGCFOAADLMH, float JLHLHDBPGLD)
    {
        GameObject pGVar1;
        pGVar1 = this.KJJALNLGGGP.gameObject;
        pGVar1.SetActive(true);
        pGVar1 = this.POGDEGLFAIC.gameObject;
        pGVar1.SetActive(false);
        this.KJJALNLGGGP.SetState(DJGCFHHJPLL, MGCFOAADLMH, JLHLHDBPGLD);
        return;
    }

    public void ShowOpening()
    {
        GameObject pGVar1;

        pGVar1 = this.KJJALNLGGGP.gameObject;
        pGVar1.SetActive(false);
        pGVar1 = this.POGDEGLFAIC.gameObject;
        pGVar1.SetActive(true);
        this.POGDEGLFAIC.ShowOpening(null);
        return;
    }
}