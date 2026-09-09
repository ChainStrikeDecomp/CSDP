using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Summon_Result_Slot : MonoBehaviour
{
    public GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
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
        Action<CharacterObj> this_00;
        CharacterObj GStack_f0;

        this_00 = this.OOEDPDKLLFK;
        if ((this_00) != (null))
        {
            GStack_f0 = this._HJFDJPOFPHH_k__BackingField;
            this_00.Invoke(GStack_f0);
        }
        return;
    }

    public void SetSelecting(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.FGONILJPICI;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.FGONILJPICI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, Action<CharacterObj> NNKJNLIBJIB)
    {
        bool bVar2;
        GameObject pGVar3;
        TableManager this_00;
        Transform pTVar4;
        UI_PortraitInfo pUVar5;
        CharacterObj GStack_1c0;
        CharacterTableStr GStack_100;

        this._HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        pUVar5 = this._BLCHACJAOBB_k__BackingField;
        bVar2 = pUVar5 != null;
        if (bVar2)
        {
            pGVar3 = this._BLCHACJAOBB_k__BackingField.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pUVar5 = this._BLCHACJAOBB_k__BackingField;
            var GStack_100_1 = EANLOPNHBIE;
            GStack_1c0 = GStack_100_1;
            pUVar5.SetData(GStack_1c0, GameDefine.EPARTY_TYPE.USER, null);
        }
        this_00 = TableManager.Instance;
        GStack_100 = this_00.GetCharacterTable(this._HJFDJPOFPHH_k__BackingField.mID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Fx_4~5");
        pGVar3 = pTVar4.gameObject;
        if ((GStack_100.mGrade) < (4))
        {
            bVar2 = false;
        }
        else
        {
            bVar2 = true;
        }
        UtilityClass.SetActiveSafe(pGVar3, bVar2);
        return;
    }
}