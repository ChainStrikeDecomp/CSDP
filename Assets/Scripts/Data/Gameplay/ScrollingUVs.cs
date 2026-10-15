using System;
using UnityEngine;

public class ScrollingUVs : MonoBehaviour
{
    public int materialIndex;
    public Vector2 uvAnimationRate;
    public string textureName;
    private Material OEDGELKENPL;
    private Vector2 AGBCEILJNGP;

    public void Awake()
    {
        GameObject this_00;
        MeshRenderer this_01;
        Material pMVar1;

        this_00 = this.gameObject;
        this_01 = this_00.GetComponentInChildren<MeshRenderer>();
        pMVar1 = this_01.material;
        this.OEDGELKENPL = pMVar1;
        return;
    }

    public void LateUpdate()
    {
        Vector2 a;
        bool bVar1;
        Renderer this_00;
        float fVar2;
        Vector2 VVar3;

        a = this.AGBCEILJNGP;
        VVar3 = this.uvAnimationRate;
        fVar2 = Time.deltaTime;
        VVar3 = VVar3 * fVar2;
        VVar3 = a + VVar3;
        this.AGBCEILJNGP.x = VVar3.x;
        this.AGBCEILJNGP.y = VVar3.y;
        fVar2 = Inlined.FUN_00c00e50(VVar3.x, 1.0f);
        this.AGBCEILJNGP.x = fVar2;
        fVar2 = Inlined.FUN_00c00e50(this.AGBCEILJNGP.y, 1.0f);
        this.AGBCEILJNGP.y = fVar2;
        this_00 = this.GetComponent<Renderer>();
        bVar1 = this_00.enabled;
        if (!(bVar1))
        {
            return;
        }
        this.OEDGELKENPL.SetTextureOffset(this.textureName, this.AGBCEILJNGP);
        return;
    }

    public ScrollingUVs()
    {
        Vector2 VVar1;
        Vector2 VStack_28;

        VStack_28 = new(1.0f, 0.0f);
        this.uvAnimationRate.x = VStack_28.x;
        this.uvAnimationRate.y = VStack_28.y;
        this.textureName = "_MainTex";
        VVar1 = Vector2.zero;
        this.AGBCEILJNGP = VVar1;
        return;
    }
}