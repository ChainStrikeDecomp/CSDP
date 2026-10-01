using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Common_PlayIdle : MonoBehaviour
{
    private ViewPawn NIJLCLJGDBC;

    public void Awake()
    {
        UIButton pUVar1;

        pUVar1 = this.GetComponent<UIButton>();
        EventDelegate.Set(pUVar1.onClick, PlayIdle);
        return;
    }

    public void PlayIdle()
    {
        bool bVar1;
        IEnumerator routine;
        ViewPawn x;

        x = this.NIJLCLJGDBC;
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.NIJLCLJGDBC.IsAnimationTransition();
            if (!(bVar1))
            {
                this.NIJLCLJGDBC.StartAnimation_Idle();
                routine = this.EndCharAnimation();
                this.StartCoroutine(routine);
                return;
            }
        }
        return;
    }

    public IEnumerator EndCharAnimation()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool uVar1;
        ViewPawn pVVar2;
        UI_Common_PlayIdle pUVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                pUVar3 = this;
                DKPPOLODFOJ = -(1);
                pVVar2 = pUVar3.NIJLCLJGDBC;
                uVar1 = pVVar2.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
                if (!uVar1)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                pUVar3.NIJLCLJGDBC.StartAnimation_Stand();
            }
            yield break;
        }
    }

    public void SetViewPawn(ViewPawn EFMKCBFLOGN)
    {
        int BPFMJAGIOGM;
        this.NIJLCLJGDBC = EFMKCBFLOGN;
        if ((EFMKCBFLOGN) != (null))
        {
            BPFMJAGIOGM = EFMKCBFLOGN.GetCharacterTableID();
            EFMKCBFLOGN.SetCharacterTable(BPFMJAGIOGM, false);
            return;
        }
    }

    public void PauseAnimation()
    {
        bool bVar1;
        ViewPawn x;

        x = this.NIJLCLJGDBC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NIJLCLJGDBC.PauseAnimation();
            return;
        }
        return;
    }

    public void ResumeAnimation()
    {
        bool bVar1;
        ViewPawn x;

        x = this.NIJLCLJGDBC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NIJLCLJGDBC.ResumeAnimation();
            return;
        }
        return;
    }
}