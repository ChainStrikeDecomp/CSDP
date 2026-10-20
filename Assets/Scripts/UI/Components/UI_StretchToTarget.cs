using UnityEngine;

[ExecuteInEditMode]
public class UI_StretchToTarget : MonoBehaviour
{
    [SerializeField]
    private Transform mTrFrom;
    [SerializeField]
    private Transform mTrTo;
    private UISprite KHFHJMEDDKB;

    public void Update()
    {
        bool bVar1;
        UISprite pUVar3;
        Transform pTVar4;
        float fVar5;
        float fVar6;
        Vector3 VVar7;
        Vector3 VVar8;
        Quaternion QVar9;
        Quaternion rhs;
        Vector3 VStack_80;
        Vector3 VStack_70;

        pUVar3 = this.KHFHJMEDDKB;
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            pUVar3 = this.GetComponent<UISprite>();
            this.KHFHJMEDDKB = pUVar3;
        }
        else
        {
            pUVar3 = this.KHFHJMEDDKB;
        }
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            pTVar4 = this.mTrFrom;
            bVar1 = pTVar4 != null;
            if (bVar1)
            {
                pTVar4 = this.mTrTo;
                bVar1 = pTVar4 != null;
                if (bVar1)
                {
                    VVar7 = this.mTrFrom.position;
                    VVar8 = this.mTrTo.position;
                    bVar1 = VVar7 != VVar8;
                    if (bVar1)
                    {
                        pTVar4 = this.transform;
                        VVar7 = this.mTrTo.position;
                        VVar8 = this.mTrFrom.position;
                        VVar7 = VVar7 - VVar8;
                        VStack_70 = new(0.0f, 0.0f, 1.0f);
                        VVar8.z = VStack_70.z;
                        VVar8.x = VStack_70.x;
                        VVar8.y = VStack_70.y;
                        QVar9 = Quaternion.LookRotation(VVar7, VVar8);
                        VStack_80 = new(-(90.0f), -(90.0f), 0.0f);
                        VVar7.z = VStack_80.z;
                        VVar7.x = VStack_80.x;
                        VVar7.y = VStack_80.y;
                        rhs = Quaternion.Euler(VVar7);
                        QVar9 = QVar9 * rhs;
                        pTVar4.rotation = QVar9;
                    }
                    pTVar4 = this.transform;
                    VVar7 = this.mTrFrom.position;
                    pTVar4.position = VVar7;
                    pUVar3 = this.KHFHJMEDDKB;
                    VVar7 = this.mTrFrom.position;
                    VVar8 = this.mTrTo.position;
                    fVar5 = Vector3.Distance(VVar7, VVar8);
                    fVar6 = fVar5;
                    pTVar4 = this.transform;
                    VVar7 = pTVar4.lossyScale;
                    pUVar3.width = (int)(((fVar5) / (VVar7.x)) + (2));
                }
            }
        }
        return;
    }
}