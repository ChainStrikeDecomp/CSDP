using UnityEngine;
using static UPSceneManager;

public class AdjustBackgroundByCameraMoving2 : MonoBehaviour
{
    private Transform HABACNBMAAJ;
    public float Dest;
    public float PosRatio;
    private Vector3 ANHBLDBMAAK;
    private Vector3 CGDNGMHHLNO;

    public void Awake()
    {
        bool bVar1;
        BattleCamera pAVar2;
        Object x;
        Transform this_00;
        Vector3 VVar3;

        pAVar2 = BattleCamera.Instance;
        x = pAVar2.CGAPJBPGKGO;
        bVar1 = x == null;
        if (!(bVar1))
        {
            pAVar2 = BattleCamera.Instance;
            this_00 = pAVar2.CGAPJBPGKGO;
            this.HABACNBMAAJ = this_00;
            VVar3 = this_00.localPosition;
            this.CGDNGMHHLNO.x = VVar3.x;
            this.CGDNGMHHLNO.y = VVar3.y;
            this.CGDNGMHHLNO.z = VVar3.z;
        }
        return;
    }


    public void LateUpdate()
    {
        bool bVar1;
        SceneType UVar2;
        int iVar3;
        UPSceneManager this_00;
        Transform pTVar4;
        float fVar10;
        Vector3 VVar11;
        Vector3 VVar12;
        Quaternion rotation;
        Ray RStack_88;

        pTVar4 = this.HABACNBMAAJ;
        bVar1 = pTVar4 == null;
        if (!(bVar1))
        {
            this_00 = UPSceneManager.Instance;
            UVar2 = this_00.CurrentSceneType;
            if ((UVar2) == (UPSceneManager.SceneType.Battle))
            {
                VVar11 = this.HABACNBMAAJ.localPosition;
                rotation = this.HABACNBMAAJ.rotation;
                VVar12 = Vector3.forward;
                VVar12 = rotation * VVar12;
                Inlined.FUN_02667474(VVar11.x, VVar11.y, VVar11.z, VVar12.x, VVar12.y, VVar12.z, out RStack_88);
                pTVar4 = this.transform;
                VVar11 = Inlined.FUN_026674bc(this.Dest, RStack_88);
                pTVar4.localPosition = VVar11;
                pTVar4 = this.transform;
                pTVar4.LookAt(this.HABACNBMAAJ);
                pTVar4 = this.transform;
                VVar11 = pTVar4.localPosition;
                VVar12 = this.HABACNBMAAJ.localPosition;
                VVar12 = VVar12 - this.CGDNGMHHLNO;
                fVar10 = this.PosRatio;
                iVar3 = Mathf.RoundToInt((fVar10) * (0.01f));
                VVar12 = VVar12 * iVar3;
                VVar12 = VVar12 + this.ANHBLDBMAAK;
                VVar11 = VVar11 + VVar12;
                pTVar4.localPosition = VVar11;
                VVar11 = this.ANHBLDBMAAK;
                VVar12 = this.HABACNBMAAJ.localPosition;
                VVar12 = VVar12 - this.CGDNGMHHLNO;
                iVar3 = Mathf.RoundToInt((this.PosRatio) * (0.01f));
                VVar12 = VVar12 * iVar3;
                VVar11 = VVar11 + VVar12;
                pTVar4 = this.HABACNBMAAJ;
                this.ANHBLDBMAAK.x = VVar11.x;
                this.ANHBLDBMAAK.y = VVar11.y;
                this.ANHBLDBMAAK.z = VVar11.z;
                VVar11 = pTVar4.localPosition;
                this.CGDNGMHHLNO.x = VVar11.x;
                this.CGDNGMHHLNO.y = VVar11.y;
                this.CGDNGMHHLNO.z = VVar11.z;
            }
        }
        return;
    }


    public AdjustBackgroundByCameraMoving2()
    {
        Vector3 VVar1;

        this.Dest = 30.0f;
        this.PosRatio = 50.0f;
        VVar1 = Vector3.zero;
        this.ANHBLDBMAAK.x = VVar1.x;
        this.ANHBLDBMAAK.y = VVar1.y;
        this.ANHBLDBMAAK.z = VVar1.z;
        VVar1 = Vector3.zero;
        this.CGDNGMHHLNO.x = VVar1.x;
        this.CGDNGMHHLNO.y = VVar1.y;
        this.CGDNGMHHLNO.z = VVar1.z;
        return;
    }
}