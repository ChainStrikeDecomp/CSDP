using UnityEngine;

public class XMath
{
    public static Vector3 SpringDampen(ref Vector3 JPAKNBMCIMI, float BBIKEJDNDIL, float CKFEIBPGKEP)
    {
        int iVar1;
        float fVar2;
        float fVar3;
        Vector3 VVar4;
        Vector3 VVar5;

        fVar2 = Mathf.Min(CKFEIBPGKEP, 1);
        fVar3 = ((BBIKEJDNDIL) * (-(0.001f))) + (1.0f);
        iVar1 = Mathf.RoundToInt((fVar2) * (1000.0f));
        fVar2 = Inlined.FUN_00c009d0(fVar3, iVar1);
        VVar4 = JPAKNBMCIMI;
        fVar3 = Inlined.FUN_00c01a90(fVar3);
        VVar4 = VVar4 * (((fVar2) + -(1.0f)) / (fVar3));
        VVar5 = JPAKNBMCIMI * fVar2;
        JPAKNBMCIMI.x = VVar5.x;
        JPAKNBMCIMI.y = VVar5.y;
        JPAKNBMCIMI.z = VVar5.z;
        VVar4 = VVar4 * 0.06f;
        return VVar4;
    }

    public static Vector3 SpringLerp_3(Vector3 DPBAFJHLIDI, Vector3 ELLGKJNGLGF, float BBIKEJDNDIL, float CKFEIBPGKEP)
    {
        float t;
        Vector3 VVar1;

        t = XMath.SpringLerp(BBIKEJDNDIL, CKFEIBPGKEP);
        VVar1 = Vector3.Lerp(DPBAFJHLIDI, ELLGKJNGLGF, t);
        return VVar1;
    }

    public static float SpringLerp(float BBIKEJDNDIL, float CKFEIBPGKEP)
    {
        int iVar1;
        float fVar2;
        fVar2 = Mathf.Min(CKFEIBPGKEP, 1.0f);
        iVar1 = Mathf.RoundToInt((fVar2) * (1000.0f));
        if ((iVar1) < (1))
        {
            fVar2 = 0.0f;
        }
        else
        {
            fVar2 = 0.0f;
            do
            {
                fVar2 = Mathf.Lerp(fVar2, 1.0f, (BBIKEJDNDIL) * (0.001f));
                iVar1 = (iVar1) + (-(1));
            } while ((iVar1) != (0));
        }
        return fVar2;
    }
}