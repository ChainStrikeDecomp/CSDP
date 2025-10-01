using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Battle_RevivalSlot : MonoBehaviour
{
    public int _BMEKKHBMEKE_k__BackingField;
    public UIToggle _MHBODJMJMGK_k__BackingField;
    public TweenScale[] mTsEffects;
    private UISprite ADPGKHJFOIO;
    private UISprite[] MCAHEPGLOOO;
    private UISprite GBACGFILNNI;
    private UILabel JNOCGLGJCKH;
    private GameObject LKELEBALAOA;
    private BoxCollider CCLLAOJHONO;
    private bool OIGJDBCJMKP;

    public void Init()
    {
        Transform pTVar1;
        TweenScale[] pTVar2;
        UIToggle pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        string n;
        UILabel pUVar8;
        BoxCollider pUVar9;
        GameObject pGVar10;
        uint uVar11;
        uint uStack_54;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Effect_select");
        pTVar2 = pTVar1.GetComponents<TweenScale>();
        this.mTsEffects = pTVar2;
        pUVar3 = this.GetComponent<UIToggle>();
        this._MHBODJMJMGK_k__BackingField = pUVar3;
        EventDelegate.Set(pUVar3.onChange, () =>
        {
            bool POCNBNHDDBG;

            POCNBNHDDBG = this._MHBODJMJMGK_k__BackingField.value;
            this.DoClick(POCNBNHDDBG);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Image");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar4;
        pUVar5 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar5;
        uVar11 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar11))
            {
                break;
            }
            pUVar5 = this.MCAHEPGLOOO;
            pTVar1 = this.transform;
            uStack_54 = uVar11;
            n = UtilityClass.StrFormat("Info/Group_Grade/Grade{0}", uStack_54.ToString());
            pTVar1 = pTVar1.Find(n);
            pUVar4 = pTVar1.GetComponent<UISprite>();
            pUVar5[uVar11] = pUVar4;
            pUVar5 = this.MCAHEPGLOOO;
            uVar11 = (uVar11) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Label-Name (1)");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Area");
        if ((pTVar1) != (null))
        {
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.GBACGFILNNI = pUVar4;
            pUVar9 = this.GetComponent<BoxCollider>();
            this.CCLLAOJHONO = pUVar9;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Spell/Die_Cantrevive");
            if ((pTVar1) != (null))
            {
                pGVar10 = pTVar1.gameObject;
                this.LKELEBALAOA = pGVar10;
                this.OIGJDBCJMKP = false;
                return;
            }
        }
    }

    public void DoClick(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        TweenScale[] pTVar5;

        pTVar5 = this.mTsEffects;
        bVar1 = this.OIGJDBCJMKP;
        BGPFPBHEKJL = pTVar5[0].gameObject;
        if ((bVar1) == (false))
        {
            if (!(POCNBNHDDBG))
            {
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                return;
            }
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            uVar4 = 0;
            while (true)
            {
                if ((this.mTsEffects.Length) <= (uVar4))
                {
                    break;
                }
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].ResetToBeginning();
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].PlayForward();
                uVar4 = (uVar4) + (1);
            }
        }
        else
        {
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            uVar4 = 0;
            while (true)
            {
                if ((this.mTsEffects.Length) <= (uVar4))
                {
                    break;
                }
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].ResetToBeginning();
                pTVar5 = this.mTsEffects;
                pTVar5[uVar4].PlayForward();
                uVar4 = (uVar4) + (1);
            }
        }
        return;
    }

}