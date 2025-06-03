using System;
using UnityEngine;

[ExecuteInEditMode]
public class UPSpriteAnimation : UISpriteAnimation
{
    [HideInInspector]
    [SerializeField]
    protected float mTerm;
    private float KPNDGCGAONP;
    protected float EKGCJEHIGLL;

    public new void Start()
    {
        UISprite pUVar1;
        float fVar2;

        base.Start();
        pUVar1 = this.mSprite;
        this.EKGCJEHIGLL = this.mTerm;
        fVar2 = pUVar1.alpha;
        this.KPNDGCGAONP = fVar2;
        return;
    }

    public new void Update()
    {
        throw new NotImplementedException();
    }

}