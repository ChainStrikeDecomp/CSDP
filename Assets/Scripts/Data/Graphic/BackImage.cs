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

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE CEFMLIPDCCP)
    {
        GameDefine.ESCREEN_DIRECTION_TYPE GVar1;
        Color MHKJKPCCFEC;
        Color MHKJKPCCFEC_00;

        GVar1 = CEFMLIPDCCP;
        if ((GVar1) == (GameDefine.ESCREEN_DIRECTION_TYPE.NONE))
        {
            this.OCPEGOJOBGN.enabled = true;
            MHKJKPCCFEC_00 = GameDefine.BRIGHTNESS_NORMAL;
        }
        else
        {
            if ((GVar1) != (GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED))
            {
                if ((GVar1) != (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
                {
                    return;
                }
                this.OCPEGOJOBGN.enabled = false;
                return;
            }
            MHKJKPCCFEC_00 = GameDefine.BRIGHTNESS_HALF;
        }
        MHKJKPCCFEC = MHKJKPCCFEC_00;
        this.ChangeVertexColor(MHKJKPCCFEC);
        return;
    }

    public void ChangeVertexColor(Color MHKJKPCCFEC)
    {
        int iVar1;
        Color[] value;
        Mesh this_00;
        int uVar3;

        this_00 = this.AJLDBIMIFEI;
        iVar1 = this_00.vertexCount;
        value = new Color[iVar1];
        uVar3 = 0;
        while (true)
        {
            iVar1 = this_00.vertexCount;
            if ((iVar1) <= (uVar3))
            {
                this_00.colors = value;
                this.AJLDBIMIFEI = this_00;
                return;
            }
            if ((value.Length) <= (uVar3))
            {
                break;
            }
            value[uVar3] = MHKJKPCCFEC;
            uVar3 = (uVar3) + (1);
        }
    }

}