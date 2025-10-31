using UnityEngine;

public class BlurControl : MonoBehaviour
{
    public float mBlurValue;
    private float LADPDKKHDEK;
    private MeshRenderer AMFGMCHHOID;
    private Camera CMOLPJLIDJE;

    public void Start()
    {
        Rect value;
        int iVar1;
        int iVar2;
        Transform pTVar3;
        MeshRenderer pUVar4;
        Camera pUVar4_00;
        Material this_00;
        RenderTexture this_01;
        Rect RStack_50;

        pTVar3 = this.transform;
        pUVar4 = pTVar3.GetComponent<MeshRenderer>();
        this.AMFGMCHHOID = pUVar4;
        this_00 = pUVar4.material;
        this_00.SetFloat("_blurSizeXY", this.mBlurValue);
        this.LADPDKKHDEK = this.mBlurValue;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.parent;
        pTVar3 = pTVar3.Find("RenderTextureCamera");
        pUVar4_00 = pTVar3.GetComponent<Camera>();
        this.CMOLPJLIDJE = pUVar4_00;
        RStack_50 = new();
        Inlined.FUN_026676e8(0.0f, 0.0f, 1.0f, 1.0f, ref RStack_50);
        value = RStack_50;
        pUVar4_00.rect = value;
        iVar1 = Screen.width;
        iVar2 = Screen.height;
        this_01 = new((int)((iVar1) * (0.5f)), (int)((iVar2) * (0.5f)), 24);
        this.CMOLPJLIDJE.targetTexture = this_01;
        return;
    }

    public void Update()
    {
        Material pMVar1;
        RenderTexture value;

        if ((this.mBlurValue) != (this.LADPDKKHDEK))
        {
            this.LADPDKKHDEK = this.mBlurValue;
            pMVar1 = this.AMFGMCHHOID.material;
            pMVar1.SetFloat("_blurSizeXY", this.mBlurValue);
        }
        pMVar1 = this.AMFGMCHHOID.material;
        if ((this.CMOLPJLIDJE) != (null))
        {
            value = this.CMOLPJLIDJE.targetTexture;
            if ((pMVar1) != (null))
            {
                pMVar1.SetTexture("_RenderTex", value);
                return;
            }
        }
    }

    public BlurControl()
    {
        this.mBlurValue = 3.0f;
        this.LADPDKKHDEK = 3.0f;
    }
}