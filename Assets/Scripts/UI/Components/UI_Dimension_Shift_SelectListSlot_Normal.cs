using UnityEngine;

public class UI_Dimension_Shift_SelectListSlot_Normal : UI_Dimension_Shift_SelectListSlotBase
{
    private GameObject _KMOMOCEDLCO_k__BackingField;
    private UISprite JBEBMNLOEAA;
    private GameDefine.DimensionShiftTableDataStr _EADOMJALBKL_k__BackingField;

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UISprite this_00;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pGVar2 = pTVar1.gameObject;
        this._KMOMOCEDLCO_k__BackingField = pGVar2;
        pGVar2.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Moverange");
        this_00 = pTVar1.GetComponent<UISprite>();
        this.JBEBMNLOEAA = this_00;
        pGVar2 = this_00.gameObject;
        pGVar2.SetActive(false);
        return;
    }
}