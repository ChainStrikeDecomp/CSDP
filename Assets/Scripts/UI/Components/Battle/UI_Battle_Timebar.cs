using UnityEngine;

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

}