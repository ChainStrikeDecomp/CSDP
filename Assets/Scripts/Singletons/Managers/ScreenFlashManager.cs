using System.Collections;
using UnityEngine;
using static GameDefine;

public class ScreenFlashManager : MonoSingletonT<ScreenFlashManager>
{
    private Coroutine MBKOEKDCPJI;

    public void PlayScreenFlash(DamageScreenFlashStr FNHJLFBLNKO)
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

}