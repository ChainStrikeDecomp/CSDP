using System.Collections.Generic;
using UnityEngine;

public class UI_Fade2 : BaseSubUI
{
    private readonly float CNFMKHGIJBH;
    private readonly float PPKMPEPIPEH;
    private AnimationCurve JPCCJJBBNJP;
    private AnimationCurve NGPCFANOKBP;
    private readonly float AGCPCFENINN;
    private readonly float JCOLIPEMHEB;
    private UITexture LHBJCMOBJLN;

    public override void Awake()
    {
        UI_AnimationCurve pUVar1;
        AnimationCurve pDVar2;
        Transform pTVar3;
        UITexture this_00;
        GameObject this_01;
        List<AnimationCurve> this_02;

        base.Awake();
        pUVar1 = this.GetComponent<UI_AnimationCurve>();
        this_02 = pUVar1.mAnimationCurves;
        pDVar2 = this_02[0];
        this.JPCCJJBBNJP = pDVar2;
        pDVar2 = this_02[1];
        this.NGPCFANOKBP = pDVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Texture");
        this_00 = pTVar3.GetComponent<UITexture>();
        this.LHBJCMOBJLN = this_00;
        this_01 = this_00.gameObject;
        this_01.SetActive(false);
        return;
    }

    public UI_Fade2()
    {
        this.CNFMKHGIJBH = 0.3f;
        this.PPKMPEPIPEH = 0.4f;
        this.AGCPCFENINN = 50.0f;
        this.JCOLIPEMHEB = 0.1f;
    }
}