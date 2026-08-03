using System;
using System.Collections;
using UnityEngine;

public class UI_Battle_Portraits : MonoBehaviour
{
    private UI_Battle_PortraitSlot[] CIOICHDIEAK;
    private UI_Popup_Buff_Tooltip KBAMNEAGJED;
    private Coroutine HANNGHDINAM;
    private WaitForSeconds MHCCNLKNHBJ;
    private WaitForSeconds EDHOLMPIDOC;

    public void OnDisable()
    {
        if ((this.HANNGHDINAM) != (null))
        {
            this.StopCoroutine(this.HANNGHDINAM);
            this.HANNGHDINAM = null;
        }
        return;
    }

    public UI_Battle_Portraits()
    {
        CIOICHDIEAK = new UI_Battle_PortraitSlot[5];
        MHCCNLKNHBJ = new(1.0f);
        EDHOLMPIDOC = new(0.0f);
    }

    public void Init()
    {
        Transform pTVar2;
        UIManager this_00;
        UI_Popup_Buff_Tooltip this_01;
        Transform this_02;
        string n;
        GameObject this_03;
        UI_Battle_PortraitSlot pUVar3;
        uint uVar6;
        UI_Popup_Buff_Tooltip ppUVar7;
        UI_Battle_PortraitSlot[] pUVar8;
        Vector3 value;
        uint uStack_74;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Tooltip_Position");
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Buff_Tooltip) as UI_Popup_Buff_Tooltip;
        if ((this_01) != (null))
        {
            this.KBAMNEAGJED = this_01;
            ppUVar7 = this.KBAMNEAGJED;
            this_01.Init();
            this_02 = ppUVar7.transform;
            this_02.parent = pTVar2;
            pTVar2 = ppUVar7.transform;
            value = Vector3.zero;
            pTVar2.localPosition = value;
            uVar6 = 0;
            while (true)
            {
                if ((this.CIOICHDIEAK.Length) <= (uVar6))
                {
                    return;
                }
                pUVar8 = this.CIOICHDIEAK;
                pTVar2 = this.transform;
                uStack_74 = uVar6;
                n = UtilityClass.StrFormat("Base/Portrait{0}", uStack_74.ToString());
                pTVar2 = pTVar2.Find(n);
                this_03 = pTVar2.gameObject;
                pUVar3 = this_03.AddComponent<UI_Battle_PortraitSlot>();
                pUVar8[uVar6] = pUVar3;
                pUVar8 = this.CIOICHDIEAK;
                if ((pUVar8) == (null))
                {
                    break;
                }
                pUVar8[uVar6].Init(this);
                uVar6 = (uVar6) + (1);
            }
        }
        this.KBAMNEAGJED = null;
    }

    public void SetData()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn IGBLBAECHJP;
        GameObject pGVar3;
        int uVar4;
        UI_Battle_PortraitSlot[] pUVar5;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        uVar4 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar4))
            {
                break;
            }
            pUVar5 = this.CIOICHDIEAK;
            pGVar3 = pUVar5[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar4 = (uVar4) + (1);
        }
        uVar4 = 0;
        while (true)
        {
            iVar1 = this_01.GetMemberCount(true, true);
            if ((iVar1) <= (uVar4))
            {
                return;
            }
            IGBLBAECHJP = this_01.GetMemberByIndex(uVar4, true, true);
            pUVar5 = this.CIOICHDIEAK;
            pUVar5[uVar4].SetData(IGBLBAECHJP);
            pUVar5 = this.CIOICHDIEAK;
            if ((pUVar5.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = pUVar5[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            uVar4 = (uVar4) + (1);
        }
    }

    public void TurnOffTooltip()
    {
        UI_Popup_Buff_Tooltip this_01;

        if ((this.HANNGHDINAM) != (null))
        {
            this.StopCoroutine(this.HANNGHDINAM);
        }
        this_01 = this.KBAMNEAGJED;
        this_01.Hide(() =>
        {
            if ((this.HANNGHDINAM) != (null))
            {
                this.HANNGHDINAM = null;
            }
            return;
        });
        return;
    }

    public void TurnOnTooltip(int MKNMIOGMMGI)
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;
        Coroutine pCVar2;
        WaitForSeconds ppWVar3;

        if ((this.HANNGHDINAM) != (null))
        {
            this_00 = this.KBAMNEAGJED.gameObject;
            bVar1 = this_00.activeSelf;
            pCVar2 = this.HANNGHDINAM;
            if (bVar1)
            {
                if ((pCVar2) != (null))
                {
                    this.StopCoroutine(pCVar2);
                }
                ppWVar3 = this.EDHOLMPIDOC;
                routine = this.ShowTooltip(MKNMIOGMMGI, ppWVar3);
                pCVar2 = this.StartCoroutine(routine);
                this.HANNGHDINAM = pCVar2;
                return;
            }
            if ((pCVar2) != (null))
            {
                this.StopCoroutine(pCVar2);
                this.HANNGHDINAM = null;
            }
        }
        ppWVar3 = this.MHCCNLKNHBJ;
        routine = this.ShowTooltip(MKNMIOGMMGI, ppWVar3);
        pCVar2 = this.StartCoroutine(routine);
        this.HANNGHDINAM = pCVar2;
        return;
    }


    public void ShowPortraitEffect(BattlePawn IGBLBAECHJP)
    {
        int iVar1;
        int iVar2;
        int uVar4;
        UI_Battle_PortraitSlot[] pUVar5;

        uVar4 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar4))
            {
                return;
            }
            pUVar5 = this.CIOICHDIEAK;
            if ((pUVar5.Length) <= (uVar4))
            {
                break;
            }
            iVar1 = pUVar5[uVar4]._BMEKKHBMEKE_k__BackingField;
            iVar2 = IGBLBAECHJP.GetUID();
            if ((iVar1) == (iVar2))
            {
                pUVar5 = this.CIOICHDIEAK;
                pUVar5[uVar4].ShowEffect();
            }
            uVar4 = (uVar4) + (1);
        }
    }

    public void UpdatePortraitSkill(BattlePawn IGBLBAECHJP)
    {
        int iVar1;
        int iVar2;
        int uVar4;
        UI_Battle_PortraitSlot[] pUVar5;

        uVar4 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar4))
            {
                return;
            }
            pUVar5 = this.CIOICHDIEAK;
            if ((pUVar5.Length) <= (uVar4))
            {
                break;
            }
            iVar1 = pUVar5[uVar4]._BMEKKHBMEKE_k__BackingField;
            iVar2 = IGBLBAECHJP.GetUID();
            if ((iVar1) == (iVar2))
            {
                pUVar5 = this.CIOICHDIEAK;
                pUVar5[uVar4].UpdateSkillGroup(IGBLBAECHJP);
            }
            uVar4 = (uVar4) + (1);
        }
    }

    public void ReadyEffect()
    {
        GameObject pGVar1;
        UI_Battle_PortraitSlot[] pUVar3;
        uint uVar4;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        uVar4 = 0;
        while (true)
        {
            if ((this.CIOICHDIEAK.Length) <= (uVar4))
            {
                return;
            }
            pUVar3 = this.CIOICHDIEAK;
            if ((pUVar3.Length) <= (uVar4))
            {
                break;
            }
            pGVar1 = pUVar3[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            uVar4 = (uVar4) + (1);
        }
    }

    public IEnumerator ShowTooltip(int pawnUid, WaitForSeconds waitForSeconds)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattlePartyManager this_00;
        BattlePawn IGBLBAECHJP;
        UI_Popup_Buff_Tooltip this_01;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01 = this.KBAMNEAGJED;
                this_00 = BattlePartyManager.Instance;
                IGBLBAECHJP = this_00.GetPawnByUID(pawnUid, false);
                this_01.Show(IGBLBAECHJP);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = waitForSeconds;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }

    }
}