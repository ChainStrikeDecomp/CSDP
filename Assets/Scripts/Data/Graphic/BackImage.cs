using UnityEngine;

public class BackImage : MonoBehaviour
{
    public float PercentRevertMoveFromCameraDelta;
    public float BackImageMoveVelocity;
    private MeshRenderer OCPEGOJOBGN;
    private Mesh AJLDBIMIFEI;
    private CustomBillboard ICLKIGAGFJG;

    public void Awake()
    {
        GameObject pGVar1;
        MeshRenderer pMVar2;
        CustomBillboard pMVar4;
        MeshFilter this_00;
        Mesh pMVar3;
        pGVar1 = this.gameObject;
        pMVar2 = pGVar1.GetComponentInChildren<MeshRenderer>();
        this.OCPEGOJOBGN = pMVar2;
        this_00 = this.GetComponentInChildren<MeshFilter>();
        pMVar3 = this_00.mesh;
        this.AJLDBIMIFEI = pMVar3;
        pGVar1 = this.gameObject;
        pMVar4 = pGVar1.GetComponentInChildren<CustomBillboard>();
        this.ICLKIGAGFJG = pMVar4;
        return;
    }

    public void Start()
    {
        bool bVar1;
        CustomBillboard pCVar2;

        pCVar2 = this.ICLKIGAGFJG;
        bVar1 = pCVar2 != null;
        if (bVar1)
        {
            this.ICLKIGAGFJG.enabled = false;
        }
        pCVar2 = this.ICLKIGAGFJG;
        bVar1 = pCVar2 != null;
        if (bVar1)
        {
            this.ICLKIGAGFJG.enabled = true;
            return;
        }
        return;
    }


    public void OnDestroy()
    {
        this.ICLKIGAGFJG = null;
        return;
    }

    public BackImage()
    {
        this.PercentRevertMoveFromCameraDelta = 0.3f;
        this.BackImageMoveVelocity = 2.0f;
    }

    public void SetVisible(bool FMJMPNAMHEN)
    {
        this.OCPEGOJOBGN.enabled = FMJMPNAMHEN;
        return;
    }

}