using UnityEngine;

public class PlayerInput : Object
{

    public event Delegate_OnLButtonDown OnLButtonDownEvent;
    public event Delegate_OnLButtonUp OnLButtonUpEvent;
    public event Delegate_OnLButtonDrag OnLButtonDragEvent;

    public delegate void Delegate_OnLButtonDown(Vector3 OHMIFFICBPE);
    public delegate void Delegate_OnLButtonUp(Vector3 IPMAOPJABJF);
    public delegate void Delegate_OnLButtonDrag(Vector3 DDMHDAIJANC);

    private bool MKPOBCFDLCF;

    public void Tick()
    {
        bool bVar1;
        Vector3 VVar4;
        Vector3 OHMIFFICBPE;
        Vector3 IPMAOPJABJF;
        Vector3 DDMHDAIJANC;

        bVar1 = UtilityClass.GetMouseButtonDown();
        if (bVar1)
        {
            bVar1 = UICamera.isOverUI;
            if (!(bVar1))
            {
                this.MKPOBCFDLCF = true;
                VVar4 = UtilityClass.GetMousePosition();
                OHMIFFICBPE = VVar4;
                OHMIFFICBPE.z = 0.0f;
                this.OnLButtonDownEvent.Invoke(OHMIFFICBPE);
            }
        }
        bVar1 = UtilityClass.GetMouseButtonUp();
        if (bVar1)
        {
            this.MKPOBCFDLCF = false;
            bVar1 = UICamera.isOverUI;
            if (!(bVar1))
            {
                VVar4 = UtilityClass.GetMousePosition();
                IPMAOPJABJF = VVar4;
                IPMAOPJABJF.z = 0.0f;
                this.OnLButtonUpEvent.Invoke(IPMAOPJABJF);
            }
        }
        if ((this.MKPOBCFDLCF) != (false))
        {
            bVar1 = UICamera.isOverUI;
            if (!(bVar1))
            {
                VVar4 = UtilityClass.GetMousePosition();
                DDMHDAIJANC = VVar4;
                DDMHDAIJANC.z = 0.0f;
                this.OnLButtonDragEvent.Invoke(DDMHDAIJANC);
                return;
            }
        }
        return;
    }

    public void InnerDisableInput()
    {
        this.MKPOBCFDLCF = false;
        return;
    }
}

