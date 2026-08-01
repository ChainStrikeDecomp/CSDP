using UnityEngine;
using static GameDefine;

public class UI_Battle_Timebar : MonoBehaviour
{
    private Bar FIALGCEHOBO;
    private Bar CGPLNADMPBB;
    private TweenAlpha CJFHKOCHLFA;

    public struct Bar
    {
        public UIProgressBar mPb1;
        public UIProgressBar mPb2;
    }

    public void Init()
    {
        Transform pTVar1;
        UIProgressBar pUVar2;
        TweenAlpha pTVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Gauge_Player");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.FIALGCEHOBO.mPb1 = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Gauge_Player/Light");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.FIALGCEHOBO.mPb2 = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Gauge_Enemy");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.CGPLNADMPBB.mPb1 = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Gauge_Enemy/Light");
        pUVar2 = pTVar1.GetComponent<UIProgressBar>();
        this.CGPLNADMPBB.mPb2 = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Fx_light");
        pTVar3 = pTVar1.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar3;
        return;
    }

    public void SetGauge(EPARTY_TYPE KEKGGPKAPND, float IJMABHLMILL)
    {
        bool bVar1;
        GameObject pGVar2;
        AnimationCurve this_00;
        UIProgressBar pUVar3;
        TweenAlpha pTVar4;
        float fVar5;

        if (KEKGGPKAPND == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            pUVar3 = this.CGPLNADMPBB.mPb1;
            pGVar2 = pUVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (!(bVar1))
            {
                pUVar3 = this.CGPLNADMPBB.mPb1;
                pGVar2 = pUVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
            }
            pUVar3 = this.FIALGCEHOBO.mPb1;
            pGVar2 = pUVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (bVar1)
            {
                pUVar3 = this.FIALGCEHOBO.mPb1;
                pGVar2 = pUVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, false);
            }
            pUVar3 = this.CGPLNADMPBB.mPb1;
            pUVar3.value = IJMABHLMILL;
            pUVar3 = this.CGPLNADMPBB.mPb2;
        }
        else
        {
            if (KEKGGPKAPND != (GameDefine.EPARTY_TYPE.USER))
            {
                this_00 = UPTweenHelper.Get(UPTweenHelper.EasingType.EaseOut);
                pTVar4 = this.CJFHKOCHLFA;
                fVar5 = this_00.Evaluate((1.0f) - (IJMABHLMILL));
                pTVar4.duration = ((1.0f) - (fVar5)) + (0.2f);
                return;
            }
            pUVar3 = this.FIALGCEHOBO.mPb1;
            pGVar2 = pUVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (!(bVar1))
            {
                pUVar3 = this.FIALGCEHOBO.mPb1;
                pGVar2 = pUVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
            }
            pUVar3 = this.CGPLNADMPBB.mPb1;
            pGVar2 = pUVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (bVar1)
            {
                pUVar3 = this.CGPLNADMPBB.mPb1;
                pGVar2 = pUVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, false);
            }
            pUVar3 = this.FIALGCEHOBO.mPb1;
            pUVar3.value = IJMABHLMILL;
            pUVar3 = this.FIALGCEHOBO.mPb2;
        }
        pUVar3.value = IJMABHLMILL;
        this_00 = UPTweenHelper.Get(UPTweenHelper.EasingType.EaseOut);
        pTVar4 = this.CJFHKOCHLFA;
        fVar5 = this_00.Evaluate((1.0f) - (IJMABHLMILL));
        pTVar4.duration = ((1.0f) - (fVar5)) + (0.2f);
        return;
    }
}