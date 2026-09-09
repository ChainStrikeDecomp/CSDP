using UnityEngine;

[CanBack]
public class UI_Tutorial_BackBoard : BaseSubUI
{
    private UIPanel DIPAEFNKOJG;

    public override void Awake()
    {
        Transform this_00;
        UIPanel pUVar1;

        base.Awake();
        this_00 = this.transform;
        pUVar1 = this_00.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar1;
        return;
    }
}