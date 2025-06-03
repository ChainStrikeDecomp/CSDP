using UnityEngine;

public class XMomentumVector3
{
    public Vector3 velocity;
    public Vector3 total;
    private float JLBCFKGOEPB;
    private float BHAOAJNCAOD;
    private float IPIMPPHEBEF;
    private float OKIMJNMECPK;

    public XMomentumVector3()
    {
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.velocity = VVar1;
        VVar1 = Vector3.zero;
        this.total = VVar1;
        this.IPIMPPHEBEF = 12.0f;
        this.OKIMJNMECPK = 5.0f;
        this.JLBCFKGOEPB = 0.35f;
        this.BHAOAJNCAOD = 18.0f;
    }

    public XMomentumVector3(float OLIEMDAHPOL, float MFMBODCJCKE, float MHBMENFBNPH, float ILEEMCMJCPG)
    {
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.velocity = VVar1;
        VVar1 = Vector3.zero;
        this.total = VVar1;

        if (0.0 < OLIEMDAHPOL)
        {
            JLBCFKGOEPB = OLIEMDAHPOL;
        }
        if (0.0 < MFMBODCJCKE)
        {
            BHAOAJNCAOD = MFMBODCJCKE;
        }
        if (0.0 < MHBMENFBNPH)
        {
            IPIMPPHEBEF = MHBMENFBNPH;
        }
        if (0.0 < ILEEMCMJCPG)
        {
            OKIMJNMECPK = ILEEMCMJCPG;
        }
    }
}