using System;
using System.Collections;
using UnityEngine;

public class UI_Battle_NoMoreTurn : BaseSubUI
{
    private Animation DJBJJOCINMO;
    private WaitForSeconds HFHNDHPMOEA;

    public UI_Battle_NoMoreTurn()
    {
        HFHNDHPMOEA = new(2.145f);
    }

    public void Init()
    {
        string ppSVar1;
        string ppSVar2;
        int iVar3;
        GameInfo this_00;
        string pSVar4;
        object pOVar5;
        UPResourceManager this_01;
        GameObject this_02;
        Transform pTVar8;
        Transform pTVar9;
        Animation this_03;
        GameObject BGPFPBHEKJL;
        int iVar11;
        int iVar12;
        Vector3 VVar13;

        this_00 = GameInfo.Instance;
        pSVar4 = this_00.CurrentLanguage;
        pOVar5 = Enum.Parse<SystemLanguage>(pSVar4);
        iVar3 = (int)pOVar5;
        iVar11 = 0x29;
        ppSVar1 = "UI/Prefab/UI_Battle_NoMoreTurn-zhtw";
        if ((iVar3) < (0x1f))
        {
            iVar11 = 0x1e;
            ppSVar1 = "UI/Prefab/UI_Battle_NoMoreTurn-rus";
        }
        iVar12 = 0x28;
        if ((iVar3) < (0x1f))
        {
            iVar12 = 6;
        }
        if ((iVar3) != (iVar11))
        {
            ppSVar1 = "UI/Prefab/UI_Battle_NoMoreTurn-default";
        }
        ppSVar2 = "UI/Prefab/UI_Battle_NoMoreTurn-zhcn";
        if ((iVar3) != (iVar12))
        {
            ppSVar2 = ppSVar1;
        }
        pSVar4 = ppSVar2;
        this_01 = UPResourceManager.Instance;
        this_02 = this_01.LoadResource<GameObject>(pSVar4, null, -(1), null, UPSoundManager.Type.None);
        pTVar8 = this_02.transform;
        pTVar9 = this.transform;
        if ((pTVar8) != (null))
        {
            pTVar8.parent = pTVar9;
            VVar13 = Vector3.zero;
            pTVar8.localPosition = VVar13;
            VVar13 = Vector3.one;
            pTVar8.localScale = VVar13;
            pTVar9 = pTVar8.Find("Text");
            if ((pTVar9) != (null))
            {
                this_03 = pTVar9.GetComponent<Animation>();
                this.DJBJJOCINMO = this_03;
                BGPFPBHEKJL = this_03.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                if ((pTVar8) != (null))
                {
                    pTVar9 = pTVar8.Find("Text/Text/Text01");
                    UIUtilityClass.SetTextImageSprite(pTVar9);
                    pTVar9 = pTVar8.Find("Text/Text/Text02");
                    UIUtilityClass.SetTextImageSprite(pTVar9);
                    pTVar8 = pTVar8.Find("Text/Text/Text03");
                    UIUtilityClass.SetTextImageSprite(pTVar8);
                    return;
                }
            }
        }
    }

    public void Show()
    {
        GameObject BGPFPBHEKJL;
        IEnumerator routine;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        routine = this.StartShow();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator StartShow()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        BattleRule this_00;
        WaitForSeconds pWVar1;
        UI_Battle_NoMoreTurn pUVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = BattleRule.Instance;
                this_00.NotifyEndDirection_TurnOverUI();
            }
            else if (DKPPOLODFOJ == 0)
            {
                pUVar2 = this;
                DKPPOLODFOJ = -(1);
                if ((pUVar2.DJBJJOCINMO) != (null))
                {
                    BGPFPBHEKJL = pUVar2.DJBJJOCINMO.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    if ((pUVar2.DJBJJOCINMO) != (null))
                    {
                        pUVar2.DJBJJOCINMO.Play();
                        pWVar1 = pUVar2.HFHNDHPMOEA;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }
}