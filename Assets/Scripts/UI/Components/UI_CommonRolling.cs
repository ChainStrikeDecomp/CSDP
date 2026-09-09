using System;
using System.ComponentModel;
using UnityEngine;

public class UI_CommonRolling : MonoBehaviour
{
    private bool EIAALICJDGK;
    private Vector3 AGALCLCJIBP;
    private float FMEDNIFHDEK;
    private Vector3 NHGEOINDGLL;

    public enum eSTATE
    {
        ENABLE = 0,
        DISABLE = 1
    }

    public void Update()
    {
        Transform this_00;
        Vector3 VVar8;
        Vector3 VVar9;

        if ((this.EIAALICJDGK) != (false))
        {
            VVar9 = UtilityClass.GetMousePosition();
            this.NHGEOINDGLL.y = ((VVar9.x) - (this.AGALCLCJIBP.x)) * (this.FMEDNIFHDEK);
            this_00 = this.transform;
            VVar8 = this.NHGEOINDGLL;
            VVar8 = -VVar8;
            this_00.Rotate(VVar8);
            this.AGALCLCJIBP = VVar9;
        }
        return;
    }

    public void OnMouseDown()
    {
        bool bVar1;
        Vector3 VVar2;

        bVar1 = this.IsBlockRolling();
        if (bVar1)
        {
            this.EIAALICJDGK = false;
        }
        else
        {
            this.EIAALICJDGK = true;
            VVar2 = UtilityClass.GetMousePosition();
            this.AGALCLCJIBP = VVar2;
        }
        return;
    }

    public void OnMouseUp()
    {
        this.EIAALICJDGK = false;
        return;
    }

    public bool IsBlockRolling()
    {
        RaycastHit pRVar1;
        bool bVar2;
        int uVar3;
        int iVar4;
        int iVar5;
        UIManager pUVar6;
        UICamera this_00;
        Camera this_01;
        RaycastHit[] pRVar7;
        Collider x;
        string this_02;
        Transform pTVar10;
        UIPanel this_03;
        UIPanel this_04;
        BaseSubUI pBVar11;
        GameObject this_05;
        Vector3 VVar15;
        Vector3 pos;
        Ray RStack_a0;
        Ray RStack_88;

        VVar15 = UtilityClass.GetMousePosition();
        pUVar6 = UIManager.Instance;
        this_00 = pUVar6.mUiCamera;
        this_01 = this_00.GetComponent<Camera>();
        pos.z = -(5.0f);
        pos.x = VVar15.x;
        pos.y = (VVar15.y);
        RStack_88 = this_01.ScreenPointToRay(pos);
        uVar3 = LayerMask.GetMask("UI");
        RStack_a0 = RStack_88;
        pRVar7 = Physics.RaycastAll(RStack_a0, 100.0f, uVar3);
        if ((((pRVar7) != (null)) && pRVar7.Length != 0))
        {
            var iVar12 = pRVar7.Length;
            uVar3 = 0;
            do
            {
                pRVar1 = pRVar7[uVar3];
                x = Inlined.FUN_0161ee04(pRVar1);
                bVar2 = x != null;
                if (bVar2)
                {
                    var pCVar9 = Inlined.FUN_0161ee04(pRVar1);
                    this_02 = pCVar9.tag;
                    bVar2 = this_02.Equals("BLOCKPICKING");
                    if (bVar2)
                    {
                        pCVar9 = Inlined.FUN_0161ee04(pRVar1);
                        pTVar10 = pCVar9.transform;
                        this_03 = pTVar10.GetComponentInParent<UIPanel>();
                        pTVar10 = this.transform;
                        this_04 = pTVar10.GetComponentInParent<UIPanel>();
                        bVar2 = null != this_03;
                        if (!(bVar2))
                        {
                            return true;
                        }
                        bVar2 = null != this_04;
                        if (!(bVar2))
                        {
                            return true;
                        }
                        iVar4 = this_03.depth;
                        iVar5 = this_04.depth;
                        if ((iVar5) <= (iVar4))
                        {
                            return true;
                        }
                    }
                }
                uVar3 = (uVar3) + (1);
            } while ((uVar3) < (iVar12));
        }
        pUVar6 = UIManager.Instance;
        pBVar11 = pUVar6.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
        bVar2 = pBVar11 != null;
        if (bVar2)
        {
            pUVar6 = UIManager.Instance;
            pBVar11 = pUVar6.GetSubUI(UIManager.eSUB_UI.UI_MessageBox);
            bVar2 = pBVar11 != null;
            if (bVar2)
            {
                this_05 = pBVar11.gameObject;
                bVar2 = this_05.activeSelf;
                if (bVar2)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public UI_CommonRolling()
    {
        Vector3 VVar1;

        VVar1 = Vector3.zero;
        this.AGALCLCJIBP = VVar1;
        this.FMEDNIFHDEK = 0.7f;
        VVar1 = Vector3.zero;
        this.NHGEOINDGLL = VVar1;
    }
}