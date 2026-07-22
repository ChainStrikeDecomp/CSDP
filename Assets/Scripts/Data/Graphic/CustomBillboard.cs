using System;
using UnityEngine;

[ExecuteInEditMode]
public class CustomBillboard : MonoBehaviour
{
    public bool ApplyAnimation;
    private Transform DPMGGPFLIJJ;
    private Transform JCDHBMCPLCG; 
    private MeshRenderer MLMKJBGKKIG;
    public bool mRunBillboard;
    private float DAGHONOPKLF;
    private bool ILDMPEDNAKI;
    public float mSaveZValue;

    public void Awake()
    {
        bool bVar2;
        Transform pUVar3;
        MeshRenderer pUVar3_1;
        Camera pCVar4;
        Transform this_00;
        Vector3 VVar6;
        Quaternion value;

        pUVar3 = this.GetComponent<Transform>();
        this.DPMGGPFLIJJ = pUVar3;
        VVar6 = pUVar3.localEulerAngles;
        this_00 = this.DPMGGPFLIJJ;
        value = Quaternion.Euler(VVar6);
        this_00.rotation = value;
        pUVar3_1 = this.GetComponent<MeshRenderer>();
        this.MLMKJBGKKIG = pUVar3_1;
        this.mRunBillboard = true;
        pCVar4 = Camera.main;
        bVar2 = pCVar4 != null;
        if (bVar2)
        {
            pCVar4 = Camera.main;
            pUVar3 = pCVar4.GetComponent<Transform>();
            this.JCDHBMCPLCG = pUVar3;
        }
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        Transform this_00;
        MeshRenderer x;
        Vector3 VVar5;
        Vector3 VVar6;
        Quaternion QVar7;
        Vector3 VStack_60;
        Quaternion QStack_50;

        if ((this.ApplyAnimation) != (false))
        {
            x = this.MLMKJBGKKIG;
            bVar1 = x != null;
            if (bVar1)
            {
                bVar1 = this.MLMKJBGKKIG.enabled;
                if (bVar1)
                {
                    VVar5 = this.JCDHBMCPLCG.forward;
                    VVar5 = -VVar5;
                    QVar7 = Quaternion.LookRotation(VVar5);
                    QStack_50 = QVar7;
                    VVar5 = QStack_50.eulerAngles;
                    QVar7 = this.DPMGGPFLIJJ.rotation;
                    QStack_50 = QVar7;
                    VVar6 = QStack_50.eulerAngles;
                    this_00 = this.DPMGGPFLIJJ;
                    VStack_60 = new(VVar5.x, VVar5.y, VVar6.z);
                    VVar6.z = VStack_60.z;
                    VVar6.x = VStack_60.x;
                    VVar6.y = VStack_60.y;
                    QVar7 = Quaternion.Euler(VVar6);
                    this_00.rotation = QVar7;
                }
            }
        }
        return;
    }

    public void Update()
    {
        bool bVar1;
        Camera pCVar2;
        Transform pUVar3;
        Transform pTVar4;
        float fVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        Quaternion QVar11;
        Vector3 VVar12;
        Quaternion QStack_80;

        if ((this.mRunBillboard) != (false))
        {
            pCVar2 = Camera.main;
            bVar1 = pCVar2 == null;
            if ((!(bVar1)) && Application.isPlaying)
            {
                pTVar4 = this.JCDHBMCPLCG;
                bVar1 = pTVar4 == null;
                if (bVar1)
                {
                    pCVar2 = Camera.main;
                    pUVar3 = pCVar2.GetComponent<Transform>();
                    this.JCDHBMCPLCG = pUVar3;
                }
                pTVar4 = this.DPMGGPFLIJJ;
                bVar1 = pTVar4 == null;
                if (bVar1)
                {
                    pTVar4 = this.transform;
                    this.DPMGGPFLIJJ = pTVar4;
                }
                else
                {
                    pTVar4 = this.DPMGGPFLIJJ;
                }
                VVar9 = pTVar4.position;
                QVar11 = this.JCDHBMCPLCG.rotation;
                VVar10 = Vector3.back;
                VVar10 = QVar11 * VVar10;
                VVar9 = VVar9 + VVar10;
                QVar11 = this.JCDHBMCPLCG.rotation;
                VVar12 = Vector3.up;
                VVar10 = VVar12;
                VVar10 = QVar11 * VVar10;
                pTVar4.LookAt(VVar9, VVar10);
                QVar11 = this.DPMGGPFLIJJ.rotation;
                QStack_80 = QVar11;
                VVar9 = QStack_80.eulerAngles;
                fVar8 = this.mSaveZValue;
                if ((fVar8) == (0.0))
                {
                    fVar8 = this.DAGHONOPKLF;
                }
                else
                {
                    this.DAGHONOPKLF = fVar8;
                }
                pTVar4 = this.DPMGGPFLIJJ;
                VVar12.z = fVar8;
                VVar12.x = VVar9.x;
                VVar12.y = VVar9.y;
                QVar11 = Quaternion.Euler(VVar12);
                pTVar4.rotation = QVar11;
            }
        }
        return;
    }

    public void OnDestroy()
    {
        this.mRunBillboard = false;
        return;
    }
}