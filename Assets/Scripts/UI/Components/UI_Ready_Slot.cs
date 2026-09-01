using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Ready_Slot : MonoBehaviour
{
    private GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    private GameObject LHJJKAPOCFC;
    private GameObject FGONILJPICI;
    private GameObject LPMAADBCPKP;
    private GameObject CLGEOICJKAM;
    private GameObject JHOMHHDFJND;
    private GameObject BDMAMNILJCF;
    private GameObject BOJEDACNLGE;
    private UI_PortraitInfo LHALJGKIHAE;
    private Action<GameDefine.CharacterObj> OOEDPDKLLFK;
    private Action<GameDefine.CharacterObj> LFGIIBGILDI;
    private UI_UPScrollViewReuse IHNKHGMGELB;
    private bool CJOODFKECHI;
    private bool BBNHMPDKGLJ;
    private WaitForSeconds HHCNOOGABGG;

    public CharacterObj mCharObj { get => _HJFDJPOFPHH_k__BackingField; }

    public UI_Ready_Slot()
    {
        WaitForSeconds this_00;

        this_00 = new(0.3f);
        this.HHCNOOGABGG = this_00;
        return;
    }

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIEventTrigger pUVar4;
        UI_PortraitInfo this_00;
        UI_UPScrollViewReuse pUVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selection");
        pGVar3 = pTVar2.gameObject;
        this.LHJJKAPOCFC = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting");
        pGVar3 = pTVar2.gameObject;
        this.FGONILJPICI = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Dimmed");
        pGVar3 = pTVar2.gameObject;
        this.LPMAADBCPKP = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("New");
        pGVar3 = pTVar2.gameObject;
        this.CLGEOICJKAM = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Die");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.JHOMHHDFJND = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Unchoose");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.BDMAMNILJCF = pGVar3;
        }
        pTVar2 = this.transform;
        pUVar4 = pTVar2.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4.onPress, DoPress);
        EventDelegate.Set(pUVar4.onRelease, DoRelease);
        EventDelegate.Set(pUVar4.onDragOut, DoDragOut);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        this.BOJEDACNLGE = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pUVar5 = this.GetComponentInParent<UI_UPScrollViewReuse>();
        this.IHNKHGMGELB = pUVar5;
        return;
    }

    internal void DoPress()
    {
        throw new NotImplementedException();
    }

    internal void DoDragOut()
    {
        throw new NotImplementedException();
    }

    internal void DoRelease()
    {
        throw new NotImplementedException();
    }

    public void SetData(CharacterObj AOAMHCAMHJI, Action<CharacterObj> NNKJNLIBJIB, Action<CharacterObj> PPPNKMCJEEL)
    {
        bool uVar4;
        GameObject pGVar6;
        UI_PortraitInfo this_01;
        CharacterObj GStack_1c0;

        this._HJFDJPOFPHH_k__BackingField = AOAMHCAMHJI;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.LFGIIBGILDI = PPPNKMCJEEL;
        pGVar6 = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(pGVar6, false);
        uVar4 = AOAMHCAMHJI.Equals(new CharacterObj());
        pGVar6 = this.gameObject;
        if (!uVar4)
        {
            UtilityClass.SetActiveSafe(pGVar6, true);
            this_01 = this.LHALJGKIHAE;
            var auStack_100 = AOAMHCAMHJI;
            GStack_1c0 = auStack_100;
            this_01.SetData(GStack_1c0, GameDefine.EPARTY_TYPE.USER, () =>
            {
                GameObject BGPFPBHEKJL;

                BGPFPBHEKJL = this.BOJEDACNLGE;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                return;
            });
            UtilityClass.SetActiveSafe(this.LHJJKAPOCFC, false);
            UtilityClass.SetActiveSafe(this.FGONILJPICI, false);
            UtilityClass.SetActiveSafe(this.LPMAADBCPKP, false);
            pGVar6 = this.CLGEOICJKAM;
        }
        UtilityClass.SetActiveSafe(pGVar6, false);
        return;
    }

    public void SetDimmed(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.LPMAADBCPKP;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetSelecting(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.FGONILJPICI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetSelection(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.LHJJKAPOCFC;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

}