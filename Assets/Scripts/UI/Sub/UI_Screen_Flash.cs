using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Screen_Flash : BaseSubUI
{
    private UISprite CKNDHLGGLNC;
    private TweenAlpha GGNLNENJHKN;

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        TweenAlpha pTVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("sprScreenFlash");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.CKNDHLGGLNC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("sprScreenFlash");
        pTVar3 = pTVar1.GetComponent<TweenAlpha>();
        this.GGNLNENJHKN = pTVar3;
        return;
    }

    public void DoFade(float FLPFOMNADLJ, float MJAFHDDBMID, float BEJJHEMFKDB, Color EBABLLOEBML, string DAJPGGGHDHI)
    {
        string LNENGBAHBKI;
        bool bVar1;
        List<EventDelegate> this_01;

        bVar1 = string.IsNullOrEmpty(DAJPGGGHDHI);
        LNENGBAHBKI = "10x10";
        if (!(bVar1))
        {
            LNENGBAHBKI = DAJPGGGHDHI;
        }
        this.CKNDHLGGLNC.spriteName = LNENGBAHBKI;
        this.CKNDHLGGLNC.color = EBABLLOEBML;
        this.GGNLNENJHKN.from = FLPFOMNADLJ;
        this.GGNLNENJHKN.to = MJAFHDDBMID;
        this.GGNLNENJHKN.duration = BEJJHEMFKDB;
        this.GGNLNENJHKN.ResetToBeginning();
        this.GGNLNENJHKN.PlayForward();
        this_01 = this.GGNLNENJHKN.onFinished;
        this_01.Clear();
        if ((MJAFHDDBMID) != (0.0f))
        {
            return;
        }
        this.GGNLNENJHKN.AddOnFinished(EndFade);
        return;
    }

    public void EndFade()
    {
        GameObject BGPFPBHEKJL;
        UISprite this_00;
        Color CVar3;
        Color CVar4;
        Color CVar5;
        Color CStack_50;

        this_00 = this.CKNDHLGGLNC;
        CVar3 = this_00.color;
        CVar4 = this.CKNDHLGGLNC.color;
        CVar5 = this.CKNDHLGGLNC.color;
        CStack_50 = new(CVar3.r, CVar4.g, CVar5.b, 1.0f);
        CVar3 = CStack_50;
        this_00.color = CVar3;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }
}