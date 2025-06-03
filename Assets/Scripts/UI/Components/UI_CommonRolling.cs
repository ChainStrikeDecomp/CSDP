using System;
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

    private bool IsBlockRolling()
    {
        throw new NotImplementedException();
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