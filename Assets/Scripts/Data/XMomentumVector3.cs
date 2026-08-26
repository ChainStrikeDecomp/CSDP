using System;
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

    public void Reset()
    {
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.velocity.x = VVar1.x;
        this.velocity.y = VVar1.y;
        this.velocity.z = VVar1.z;
        return;
    }

    public bool Tick_Off(float AKCJKKAIMDF)
    {
        bool bVar1;
        float fVar2;

        fVar2 = this.velocity.sqrMagnitude;
        bVar1 = (this.BHAOAJNCAOD) <= (fVar2);
        if (bVar1)
        {
            fVar2 = this.OKIMJNMECPK;
            this.total = XMath.SpringDampen(ref this.velocity, fVar2, AKCJKKAIMDF);
        }
        return bVar1;
    }

    public void Tick_On(float AKCJKKAIMDF, Vector3 LOAFJAFLDFN)
    {
        Vector3 pVVar1;
        Vector3 DPBAFJHLIDI;
        float fVar3;
        float fVar4;
        float fVar5;
        float d;
        Vector3 b;
        Vector3 VVar6;

        pVVar1 = this.velocity;
        fVar5 = pVVar1.x;
        fVar4 = this.velocity.y;
        fVar3 = this.velocity.z;
        DPBAFJHLIDI = pVVar1;
        VVar6 = pVVar1;
        d = this.JLBCFKGOEPB;
        b = LOAFJAFLDFN * d;
        VVar6 = VVar6 + b;
        this.velocity = XMath.SpringLerp_3(DPBAFJHLIDI, VVar6, 20.0f, AKCJKKAIMDF);
        XMath.SpringDampen(ref this.velocity, this.IPIMPPHEBEF, AKCJKKAIMDF);
        return;
    }

}