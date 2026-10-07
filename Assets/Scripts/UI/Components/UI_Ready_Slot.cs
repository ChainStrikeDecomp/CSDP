using System;
using System.Collections;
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

    public void DoPress()
    {
        IEnumerator routine;
        routine = this.StartPress();
        this.StartCoroutine(routine);
        return;
    }

    public void DoDragOut()
    {
        this.BBNHMPDKGLJ = true;
        return;
    }

    public void DoRelease()
    {
        bool bVar1;
        UPTutorialManager pUVar2;

        this.StopAllCoroutines();
        if (((this.CJOODFKECHI) == (false)) && ((this.BBNHMPDKGLJ) == (false)))
        {
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar1)
            {
                pUVar2 = UPTutorialManager.Instance;
                pUVar2.PressCancel();
            }
            this.ClickAction();
            return;
        }
        return;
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

    public void ClickAction()
    {
        bool bVar1;
        UPTutorialManager this_00;
        Action<CharacterObj> this_01;
        CharacterObj GStack_f0;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsInputType(Tutorial.Enum.InputType.Click, string.Empty);
        if (bVar1)
        {
            this_01 = this.OOEDPDKLLFK;
            var auStack_1b0 = this._HJFDJPOFPHH_k__BackingField;
            GStack_f0 = auStack_1b0;
            this_01.Invoke(GStack_f0);
        }
        return;
    }

    public IEnumerator StartPress()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UPTutorialManager pUVar2;
        WaitForSeconds pWVar3;
        UI_Ready_Slot this_00;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.BBNHMPDKGLJ) == (false))
                {
                    this_00.CJOODFKECHI = true;
                    this_00.LongTouchAction();
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar2 = UPTutorialManager.Instance;
                bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                if (bVar1)
                {
                    pUVar2 = UPTutorialManager.Instance;
                    pUVar2.PressStart();
                }
                if ((this_00) != (null))
                {
                    this_00.CJOODFKECHI = false;
                    this_00.BBNHMPDKGLJ = false;
                    pWVar3 = this_00.HHCNOOGABGG;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void LongTouchAction()
    {
        bool bVar1;
        UPTutorialManager pUVar2;
        Action<CharacterObj> this_00;
        CharacterObj GStack_100;

        bVar1 = this.IHNKHGMGELB.isDragging;
        if ((!(bVar1)) && ((this.LFGIIBGILDI) != (null)))
        {
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar1)
            {
                pUVar2 = UPTutorialManager.Instance;
                pUVar2.CheckToInput(Tutorial.Enum.InputType.LongTouch);
                this_00 = this.LFGIIBGILDI;
                var auStack_1c0 = this._HJFDJPOFPHH_k__BackingField;
                GStack_100 = auStack_1c0;
                this_00.Invoke(GStack_100);
            }
        }
        return;
    }

    public void SetBan(bool EFAKPPHOECD)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.BDMAMNILJCF;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.BDMAMNILJCF;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
            return;
        }
        return;
    }

    public void SetDie(bool EFAKPPHOECD)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.JHOMHHDFJND;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.JHOMHHDFJND;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
            return;
        }
        return;
    }
}