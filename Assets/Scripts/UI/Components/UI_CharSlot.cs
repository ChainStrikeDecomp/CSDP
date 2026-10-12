using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CharSlot : MonoBehaviour
{
    private GameObject FGONILJPICI;
    private GameObject ODCNELJHKCA;
    private GameObject EIAPNHBCAFA;
    private GameObject AHFOLPCHPJI;
    private GameObject LPMAADBCPKP;
    private GameObject DKEGPOFOJKK;
    private GameObject CLGEOICJKAM;
    private GameObject GMENBGIGDAE;
    private GameObject KCDBEOJDCNF;
    private GameObject OLPMBDLADPD;
    private GameObject OLENICHMCMC;
    private GameObject ONAGMKAOGPF;
    private GameObject IDELCLNFDPN;
    private UIGrid MNNEDELJOGL;
    private GameObject BOJEDACNLGE;
    private GameObject PFLLGLNMGFM;
    private GameObject IDEGAJBBHIB;
    private Action<GameDefine.CharacterObj> OOEDPDKLLFK;
    private Action<GameDefine.CharacterObj> BDMIMLODFIC;
    private Action JMDBICLBDBG;
    public GameDefine.CharacterObj _HJFDJPOFPHH_k__BackingField;
    public UI_PortraitInfo _BLCHACJAOBB_k__BackingField;

    public CharacterObj mCharObj { get => _HJFDJPOFPHH_k__BackingField; }
    public UI_PortraitInfo mPortrait { get => _BLCHACJAOBB_k__BackingField; }

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UIGrid pUVar4;
        Transform pTVar5;
        UIButton pUVar6;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_PortraitInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this._BLCHACJAOBB_k__BackingField = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.FGONILJPICI = pGVar3;
            this.SetSelecting(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting1");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.ODCNELJHKCA = pGVar3;
            this.SetSelectingNumber(false, 1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting2");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.EIAPNHBCAFA = pGVar3;
            this.SetSelectingNumber(false, 2);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting3");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.AHFOLPCHPJI = pGVar3;
            this.SetSelectingNumber(false, 3);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Dimmed");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.LPMAADBCPKP = pGVar3;
            this.SetDimmed(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Check");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.DKEGPOFOJKK = pGVar3;
            this.SetCheck(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("New");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.CLGEOICJKAM = pGVar3;
            this.SetNew(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot_+");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.GMENBGIGDAE = pGVar3;
            this.SetPlus(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Skill");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.KCDBEOJDCNF = pGVar3;
            this.SetSkillUp(false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Icon_Setting");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pUVar4 = pTVar2.GetComponent<UIGrid>();
            this.MNNEDELJOGL = pUVar4;
            pTVar5 = pTVar2.Find("Icon_Leader");
            pGVar3 = pTVar5.gameObject;
            this.OLPMBDLADPD = pGVar3;
            pTVar5 = pTVar2.Find("Icon_Lock");
            pGVar3 = pTVar5.gameObject;
            this.OLENICHMCMC = pGVar3;
            pTVar5 = pTVar2.Find("Icon_Defence");
            pGVar3 = pTVar5.gameObject;
            this.ONAGMKAOGPF = pGVar3;
            pTVar5 = pTVar2.Find("Icon_Lobby");
            pGVar3 = pTVar5.gameObject;
            this.IDELCLNFDPN = pGVar3;
            pTVar2 = pTVar2.Find("Icon_Expedition");
            pGVar3 = pTVar2.gameObject;
            this.IDEGAJBBHIB = pGVar3;
            UtilityClass.SetActiveSafe(this.OLPMBDLADPD, false);
            UtilityClass.SetActiveSafe(this.OLENICHMCMC, false);
            UtilityClass.SetActiveSafe(this.ONAGMKAOGPF, false);
            UtilityClass.SetActiveSafe(this.IDELCLNFDPN, false);
            UtilityClass.SetActiveSafe(this.IDEGAJBBHIB, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Frame_Legend");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.BOJEDACNLGE = pGVar3;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Char_Conversion_Bundle_List_Scroll View_Grid_Button_Cancel");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.PFLLGLNMGFM = pGVar3;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar6 = this.PFLLGLNMGFM.GetComponent<UIButton>();
            EventDelegate.Set(pUVar6.onClick, RemoveThisFromList);
            pTVar2 = this.PFLLGLNMGFM.transform;
            pTVar2 = pTVar2.Find("Label_Sell");
            pUVar8 = pTVar2.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("common0020");
            pUVar8.text = pSVar10;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Char_Enchant_Bundle_List_Scroll View_Grid_Button_Cancel");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.PFLLGLNMGFM = pGVar3;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pUVar6 = this.PFLLGLNMGFM.GetComponent<UIButton>();
            EventDelegate.Set(pUVar6.onClick, RemoveThisFromList);
            pTVar2 = this.PFLLGLNMGFM.transform;
            pTVar2 = pTVar2.Find("Label_Sell");
            pUVar8 = pTVar2.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("common0020");
            pUVar8.text = pSVar10;
        }
        var pUVar4_ev = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4_ev.onClick, () =>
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
        });
        EventDelegate.Set(pUVar4_ev.onLongTouch, this.DoLongTouch);
        EventDelegate.Set(pUVar4_ev.onRelease, () =>
        {
            this.StopAllCoroutines();
        });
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

    public void SetCheck(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.DKEGPOFOJKK;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.DKEGPOFOJKK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, Action<CharacterObj> NNKJNLIBJIB, Action<CharacterObj> LBCOAPPDJKC)
    {
        int iVar1;
        bool bVar3;
        bool uVar6;
        GameObject pGVar8;
        UserInfo this_01;
        UIGrid pUVar9;
        UI_PortraitInfo pUVar10;
        GameObject pOVar11;
        UserInfoObj GStack_298;
        CharacterObj GStack_1d0;
        CharacterObj aEStack_110;

        this._HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.BDMIMLODFIC = LBCOAPPDJKC;
        aEStack_110 = this._HJFDJPOFPHH_k__BackingField;
        uVar6 = aEStack_110.Equals(new CharacterObj());
        pUVar10 = this._BLCHACJAOBB_k__BackingField;
        if (!uVar6)
        {
            bVar3 = pUVar10 != null;
            if (bVar3)
            {
                pGVar8 = this._BLCHACJAOBB_k__BackingField.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                UtilityClass.SetActiveSafe(this.BOJEDACNLGE, false);
                pUVar10 = this._BLCHACJAOBB_k__BackingField;
                var GStack_298_c = EANLOPNHBIE;
                GStack_1d0 = GStack_298_c;
                pUVar10.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, () =>
                {
                    GameObject BGPFPBHEKJL;

                    BGPFPBHEKJL = this.BOJEDACNLGE;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    return;
                });
            }
        }
        else
        {
            bVar3 = pUVar10 != null;
            if (bVar3)
            {
                pGVar8 = this._BLCHACJAOBB_k__BackingField.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        pOVar11 = this.OLENICHMCMC;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.OLENICHMCMC;
            bVar3 = EANLOPNHBIE.mIs_lock;
            UtilityClass.SetActiveSafe(pGVar8, (bVar3) != (false));
        }
        pOVar11 = this.ONAGMKAOGPF;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.ONAGMKAOGPF;
            if ((EANLOPNHBIE.mBattle_deck) == (false))
            {
                bVar3 = (EANLOPNHBIE.mGuild_battle_deck) != (false);
            }
            else
            {
                bVar3 = true;
            }
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
        }
        pOVar11 = this.OLPMBDLADPD;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.OLPMBDLADPD;
            this_01 = UserInfo.Instance;
            GStack_298 = this_01.UserInfoObj;
            iVar1 = EANLOPNHBIE.mUID;
            UtilityClass.SetActiveSafe(pGVar8, (GStack_298.mRepresentative) == (iVar1));
        }
        pOVar11 = this.IDELCLNFDPN;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.IDELCLNFDPN;
            iVar1 = EANLOPNHBIE.mLobbyCharNum;
            UtilityClass.SetActiveSafe(pGVar8, (0) < (iVar1));
        }
        pOVar11 = this.IDEGAJBBHIB;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.IDEGAJBBHIB;
            var iVar1_e = EANLOPNHBIE.mExpeditionState;
            UtilityClass.SetActiveSafe(pGVar8, (iVar1_e) != eEXPEDITION_STATE.NONE);
        }
        pUVar9 = this.MNNEDELJOGL;
        bVar3 = pUVar9 != null;
        if (bVar3)
        {
            pUVar9 = this.MNNEDELJOGL;
            pUVar9.Reposition();
        }
        return;
    }

    public void SetDimmed(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;
        x = this.LPMAADBCPKP;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.LPMAADBCPKP;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetNew(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;
        x = this.CLGEOICJKAM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.CLGEOICJKAM;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetPlus(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;
        x = this.GMENBGIGDAE;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.GMENBGIGDAE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetSelectingNumber(bool POCNBNHDDBG, int PEPJMDGPPAM)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject pOVar2;
        if ((PEPJMDGPPAM) == (3))
        {
            pOVar2 = this.AHFOLPCHPJI;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.AHFOLPCHPJI;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
                return;
            }
        }
        else if (PEPJMDGPPAM == 2)
        {
            pOVar2 = this.EIAPNHBCAFA;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.EIAPNHBCAFA;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
                return;
            }
        }
        else if (PEPJMDGPPAM == 1)
        {
            pOVar2 = this.ODCNELJHKCA;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.ODCNELJHKCA;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
                return;
            }
        }
        return;
    }

    public void SetSkillUp(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;
        x = this.KCDBEOJDCNF;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.KCDBEOJDCNF;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void RemoveThisFromList()
    {
        bool bVar1;
        GameObject x;
        GameObject BGPFPBHEKJL;
        if ((this.JMDBICLBDBG) != (null))
        {
            this.JMDBICLBDBG.Invoke();
            x = this.PFLLGLNMGFM;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.PFLLGLNMGFM;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this.SetSelecting(false);
                return;
            }
        }
        return;
    }

    public void DoLongTouch()
    {
        Action<CharacterObj> this_00;
        CharacterObj GStack_f0;

        this_00 = this.BDMIMLODFIC;
        if ((this_00) != (null))
        {
            GStack_f0 = this._HJFDJPOFPHH_k__BackingField;
            this_00.Invoke(GStack_f0);
        }
        return;
    }

    public bool GetSelected()
    {
        bool bVar1;
        GameObject x;

        x = this.PFLLGLNMGFM;
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.PFLLGLNMGFM.activeSelf;
            return bVar1;
        }
        return false;
    }

    public void SetData_1(CharacterObj EANLOPNHBIE, Action<CharacterObj> NNKJNLIBJIB, Action<CharacterObj> LBCOAPPDJKC, Action GBBEBKHDNJB)
    {
        int iVar1;
        bool bVar3;
        bool uVar6;
        GameObject pGVar8;
        UserInfo this_01;
        UIGrid pUVar9;
        UI_PortraitInfo pUVar10;
        GameObject pOVar11;
        UserInfoObj GStack_298;
        CharacterObj GStack_1d0;

        this._HJFDJPOFPHH_k__BackingField = EANLOPNHBIE;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.BDMIMLODFIC = LBCOAPPDJKC;
        this.JMDBICLBDBG = GBBEBKHDNJB;
        var auStack_110 = this._HJFDJPOFPHH_k__BackingField;
        GStack_298 = new();
        uVar6 = auStack_110.Equals(new CharacterObj());
        pUVar10 = this._BLCHACJAOBB_k__BackingField;
        if (!uVar6)
        {
            bVar3 = pUVar10 != null;
            if (bVar3)
            {
                pGVar8 = this._BLCHACJAOBB_k__BackingField.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                UtilityClass.SetActiveSafe(this.BOJEDACNLGE, false);
                pUVar10 = this._BLCHACJAOBB_k__BackingField;
                GStack_1d0 = EANLOPNHBIE;
                pUVar10.SetData(GStack_1d0, GameDefine.EPARTY_TYPE.USER, () =>
                {
                    GameObject BGPFPBHEKJL;
                    BGPFPBHEKJL = this.BOJEDACNLGE;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    return;
                });
            }
        }
        else
        {
            bVar3 = pUVar10 != null;
            if (bVar3)
            {
                pGVar8 = this._BLCHACJAOBB_k__BackingField.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
        }
        pOVar11 = this.OLENICHMCMC;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.OLENICHMCMC;
            bVar3 = EANLOPNHBIE.mIs_lock;
            UtilityClass.SetActiveSafe(pGVar8, (bVar3) != (false));
        }
        pOVar11 = this.ONAGMKAOGPF;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.ONAGMKAOGPF;
            if ((EANLOPNHBIE.mBattle_deck) == (false))
            {
                bVar3 = (EANLOPNHBIE.mGuild_battle_deck) != (false);
            }
            else
            {
                bVar3 = true;
            }
            UtilityClass.SetActiveSafe(pGVar8, bVar3);
        }
        pOVar11 = this.OLPMBDLADPD;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.OLPMBDLADPD;
            this_01 = UserInfo.Instance;
            GStack_298 = this_01.UserInfoObj;
            iVar1 = EANLOPNHBIE.mUID;
            UtilityClass.SetActiveSafe(pGVar8, (GStack_298.mRepresentative) == (iVar1));
        }
        pOVar11 = this.IDELCLNFDPN;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.IDELCLNFDPN;
            iVar1 = EANLOPNHBIE.mLobbyCharNum;
            UtilityClass.SetActiveSafe(pGVar8, (0) < (iVar1));
        }
        pOVar11 = this.IDEGAJBBHIB;
        bVar3 = pOVar11 != null;
        if (bVar3)
        {
            pGVar8 = this.IDEGAJBBHIB;
            iVar1 = (int)EANLOPNHBIE.mExpeditionState;
            UtilityClass.SetActiveSafe(pGVar8, (iVar1) != (0));
        }
        pUVar9 = this.MNNEDELJOGL;
        bVar3 = pUVar9 != null;
        if (bVar3)
        {
            pUVar9 = this.MNNEDELJOGL;
            pUVar9.Reposition();
        }
        return;
    }

    public void SetRemoveBtnSelecting(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject x;
        GameObject BGPFPBHEKJL;

        x = this.PFLLGLNMGFM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.PFLLGLNMGFM;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            this.SetSelecting(POCNBNHDDBG);
            return;
        }
        return;
    }
}