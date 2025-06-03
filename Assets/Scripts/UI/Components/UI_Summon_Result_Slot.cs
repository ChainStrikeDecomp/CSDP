using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Summon_Result_Slot : MonoBehaviour
{
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private UI_PortraitInfo _BLCHACJAOBB_k__BackingField;
    private GameObject FGONILJPICI;
    private Action<GameDefine.CharacterObj> OOEDPDKLLFK;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UIEventTrigger pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_PortraitInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this._BLCHACJAOBB_k__BackingField = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Select");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.FGONILJPICI = pGVar3;
            this.SetSelecting(false);
        }
        pUVar4 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, DoClick);
        return;
    }

    public void DoClick()
    {
        throw new NotImplementedException();
    }

    public void SetSelecting(bool POCNBNHDDBG)
    {
        throw new NotImplementedException();
    }
}