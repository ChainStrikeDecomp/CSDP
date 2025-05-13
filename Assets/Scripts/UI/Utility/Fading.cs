using System;
using UnityEngine;

public class Fading : MonoBehaviour
{
    public float mWaitTime;
    private Texture2D BHOFPMEGEPD;
    private int FHNKBLMMKFF;
    private float KNIDHJLOLLN;
    private int DMEIMLJKFAN;
    private bool MOEOIJJBKLF;

    public void OnDestroy()
    {
        bool bVar1;
        Texture2D x;

        x = this.BHOFPMEGEPD;
        bVar1 = x != null;
        if (bVar1)
        {
            Resources.UnloadAsset(this.BHOFPMEGEPD);
            this.BHOFPMEGEPD = null;
        }
        return;
    }

    public void Init()
    {
        Texture2D pTVar1;
        pTVar1 = Resources.Load<Texture2D>("Remain/UI/Texture/Solid_black");
        this.BHOFPMEGEPD = pTVar1;
        this.MOEOIJJBKLF = false;
        return;
    }

    public void BegineFade(int GFOIJOCPIHG, float OJGPLCECPJI)
    {
        float fVar2;

        if (DMEIMLJKFAN != GFOIJOCPIHG)
        {
            this.DMEIMLJKFAN = GFOIJOCPIHG;
            fVar2 = 1e-06f;
            if ((OJGPLCECPJI) != (0.0))
            {
                fVar2 = OJGPLCECPJI;
            }
            this.mWaitTime = fVar2;
            this.MOEOIJJBKLF = true;
        }
        return;
    }

    public void OnGUI()
    {
        Rect position;
        Color value;
        int iVar1;
        int iVar2;
        float fVar3;
        float fVar4;
        float fVar5;
        float fVar6;
        int iVar7;

        if ((this.MOEOIJJBKLF) != (false))
        {
            fVar5 = this.mWaitTime;
            fVar6 = this.KNIDHJLOLLN;
            iVar7 = this.DMEIMLJKFAN;
            fVar3 = Time.deltaTime;
            fVar5 = (1.0f) / (fVar5);
            fVar4 = iVar7;
            fVar6 = (fVar6) + ((fVar5) * ((fVar3) * (fVar4)));
            this.KNIDHJLOLLN = fVar6;
            if ((fVar6) < (0.0))
            {
                this.MOEOIJJBKLF = false;
            }
            fVar3 = Mathf.Clamp01(fVar6);
            this.KNIDHJLOLLN = fVar3;
            value = new(fVar3, fVar4, fVar5, KNIDHJLOLLN);
            GUI.color = value;
            GUI.depth = this.FHNKBLMMKFF;
            iVar1 = Screen.width;
            iVar2 = Screen.height;
            position = new(0, 0, iVar1, iVar2);
            GUI.DrawTexture(position, this.BHOFPMEGEPD);
        }
        return;
    }

    public Fading()
    {
        this.mWaitTime = 0.5f;
        this.FHNKBLMMKFF = -(1000);
        this.DMEIMLJKFAN = -(1);
        return;
    }

}