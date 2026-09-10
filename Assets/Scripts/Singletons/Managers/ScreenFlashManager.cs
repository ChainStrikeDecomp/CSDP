using System.Collections;
using UnityEngine;
using static GameDefine;

public class ScreenFlashManager : MonoSingletonT<ScreenFlashManager>
{
    private Coroutine MBKOEKDCPJI;

    public void PlayScreenFlash(ref DamageScreenFlashStr FNHJLFBLNKO)
    {
        ScreenFlashManager this_00;
        IEnumerator routine;
        Coroutine pCVar1;
        DamageScreenFlashStr local_50;

        if ((((0.0) < (FNHJLFBLNKO.mInTime)) || ((0.0) < (FNHJLFBLNKO.mKeepTime))) || ((0.0) < (FNHJLFBLNKO.mOutTime)))
        {
            this_00 = this;
            if ((this.MBKOEKDCPJI) != (null))
            {
                this.StopCoroutine(this.MBKOEKDCPJI);
            }
            local_50 = FNHJLFBLNKO;
            routine = this_00.CoroutinePlayScreenFlash(local_50);
            pCVar1 = this.StartCoroutine(routine);
            this.MBKOEKDCPJI = pCVar1;
        }
        return;
    }

    public IEnumerator CoroutinePlayScreenFlash(DamageScreenFlashStr damageScreenFlashStr)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UI_Battle pUVar1;
        WaitForSeconds this_00;
        float fVar2;
        float fVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UI_Battle.Instance;
                pUVar1.SetScreenFlash(damageScreenFlashStr.mColor.a, 0.0f, damageScreenFlashStr.mOutTime, damageScreenFlashStr.mColor, damageScreenFlashStr.mSpriteName);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UI_Battle.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.SetScreenFlash(0.0f, damageScreenFlashStr.mColor.a, damageScreenFlashStr.mInTime, damageScreenFlashStr.mColor, damageScreenFlashStr.mSpriteName);
                    fVar2 = damageScreenFlashStr.mInTime;
                    fVar3 = damageScreenFlashStr.mKeepTime;
                    this_00 = new((fVar2) + (fVar3));
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void StopScreenFlash()
    {
        UI_Battle this_00;

        this_00 = UI_Battle.Instance;
        this_00.StopScreenFlash();
        return;
    }

    public void StopCombinationScreenFlash()
    {
        UI_Combination this_00;
        this_00 = UI_Combination.Instance;
        this_00.StopScreenFlash();
        return;
    }

    public void PlayCombinationScreenFlash(DamageScreenFlashStr FNHJLFBLNKO)
    {
        ScreenFlashManager this_00;
        IEnumerator routine;
        Coroutine pCVar1;
        DamageScreenFlashStr GStack_50;

        if ((((0.0) < (FNHJLFBLNKO.mInTime)) || ((0.0) < (FNHJLFBLNKO.mKeepTime))) || ((0.0) < (FNHJLFBLNKO.mOutTime)))
        {
            this_00 = this;
            if ((this.MBKOEKDCPJI) != (null))
            {
                this.StopCoroutine(this.MBKOEKDCPJI);
            }
            GStack_50 = FNHJLFBLNKO;
            routine = this_00.CoroutinePlayCombinationScreenFlash(GStack_50);
            pCVar1 = this.StartCoroutine(routine);
            this.MBKOEKDCPJI = pCVar1;
        }
        return;
    }

    public IEnumerator CoroutinePlayCombinationScreenFlash(DamageScreenFlashStr damageScreenFlashStr)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UI_Combination pUVar1;
        WaitForSeconds this_00;
        float fVar2;
        float fVar3;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UI_Combination.Instance;
                pUVar1.SetScreenFlash(damageScreenFlashStr.mColor.a, 0.0f, damageScreenFlashStr.mOutTime, damageScreenFlashStr.mColor, damageScreenFlashStr.mSpriteName);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar1 = UI_Combination.Instance;
                if ((pUVar1) != (null))
                {
                    pUVar1.SetScreenFlash(0.0f, damageScreenFlashStr.mColor.a, damageScreenFlashStr.mInTime, damageScreenFlashStr.mColor, damageScreenFlashStr.mSpriteName);
                    fVar2 = damageScreenFlashStr.mInTime;
                    fVar3 = damageScreenFlashStr.mKeepTime;
                    this_00 = new((fVar2) + (fVar3));
                    HNDLHAEMIJF = this_00;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }
}