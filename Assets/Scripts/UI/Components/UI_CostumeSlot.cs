using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CostumeSlot : MonoBehaviour
{
    private UICostumeItemBase LHALJGKIHAE;
    private Action OOEDPDKLLFK;
    private GameObject HKADFNHLCAJ;
    private GameObject PDOPKJMNBAL;
    private GameObject FEIIFGKOMDK;
    private GameObject ADMHDAAIHGK;
    private GameObject DICCKPOEMEP;
    private UI_UPScrollViewReuse ONLNGEALFHO;
    private bool CJOODFKECHI;
    private bool KMCJJOCNMLD;
    private WaitForSeconds HGMLOGGPFDB;
    private GameDefine.EquipmentCostumeStr _HOEOAKPIIHJ_k__BackingField;

    public EquipmentCostumeStr mEquipObj { get => _HOEOAKPIIHJ_k__BackingField; }

    public UI_CostumeSlot()
    {
        WaitForSeconds this_00;

        this_00 = new(0.3f);
        this.HGMLOGGPFDB = this_00;
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UICostumeItemBase pUVar3;
        UIEventTrigger pUVar4;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UI_UPScrollViewReuse pUVar6;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Costume");
        pGVar2 = pTVar1.gameObject;
        pUVar3 = pGVar2.AddComponent<UICostumeItemBase>();
        this.LHALJGKIHAE = pUVar3;
        pUVar4 = this.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4.onClick, DoClick);
        EventDelegate.Set(pUVar4.onPress, DoPress);
        EventDelegate.Set(pUVar4.onRelease, DoRelease);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Selecting");
        pGVar2 = pTVar1.gameObject;
        this.HKADFNHLCAJ = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("New");
        pGVar2 = pTVar1.gameObject;
        this.FEIIFGKOMDK = pGVar2;
        this.SetNew(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Check");
        pGVar2 = pTVar1.gameObject;
        this.ADMHDAAIHGK = pGVar2;
        this.SetCheck(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Unused");
        pGVar2 = pTVar1.gameObject;
        this.PDOPKJMNBAL = pGVar2;
        this_00 = pGVar2.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("guardianmanage_0614");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_+");
        pGVar2 = pTVar1.gameObject;
        this.DICCKPOEMEP = pGVar2;
        this.SetPlus(false);
        pGVar2 = this.gameObject;
        pUVar6 = NGUITools.FindInParents<UI_UPScrollViewReuse>(pGVar2);
        this.ONLNGEALFHO = pUVar6;
        return;
    }

    public void SetNew(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.FEIIFGKOMDK;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.FEIIFGKOMDK;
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

        x = this.ADMHDAAIHGK;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.ADMHDAAIHGK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetPlus(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject x;

        x = this.DICCKPOEMEP;
        bVar1 = x != null;
        if (bVar1)
        {
            this.DICCKPOEMEP.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void DoClick()
    {
        if (((this.CJOODFKECHI) == (false)) && ((this.OOEDPDKLLFK) != (null)))
        {
            this.OOEDPDKLLFK.Invoke();
            return;
        }
        return;
    }

    public void DoPress()
    {
        IEnumerator routine;

        routine = this.ShowToolTip();
        this.StartCoroutine(routine);
        return;
    }

    public void DoRelease()
    {
        this.StopAllCoroutines();
        return;
    }

    public void SetData(EquipmentCostumeStr DKEENLDPPDI, int MONJFKNKBEP, bool CCOOFHMMFIG, Action NNKJNLIBJIB)
    {
        bool bVar13;
        GameObject pGVar18;
        TableManager this_00;
        UICostumeItemBase this_01;
        EquipmentCostumeTableStr local_f0;
        EquipmentCostumeStr local_a0;

        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.KMCJJOCNMLD = CCOOFHMMFIG;
        this._HOEOAKPIIHJ_k__BackingField = DKEENLDPPDI;
        var uVar16 = DKEENLDPPDI.Equals(new EquipmentCostumeStr());
        this_01 = this.LHALJGKIHAE;
        if (!uVar16)
        {
            local_a0 = DKEENLDPPDI;
            this_01.SetData(local_a0);
            pGVar18 = this.LHALJGKIHAE.gameObject;
            pGVar18.SetActive(true);
            this_00 = TableManager.Instance;
            local_f0 = this_00.GetEquipmentCostumeTable(DKEENLDPPDI.mTableID);
            bVar13 = (local_f0.mCharGroup) != (MONJFKNKBEP);
        }
        else
        {
            pGVar18 = this_01.gameObject;
            pGVar18.SetActive(false);
            bVar13 = false;
        }
        this.SetUnused(bVar13);
        return;
    }

    public void SetSelect(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.HKADFNHLCAJ;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.HKADFNHLCAJ;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public IEnumerator ShowToolTip()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds pWVar2;
        UI_UPScrollViewReuse x;
        UI_CostumeSlot pUVar3;

        while (true)
        {
            pUVar3 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar3.CJOODFKECHI = true;
                x = pUVar3.ONLNGEALFHO;
                bVar1 = x == null;
                if (!(bVar1))
                {
                    //pUVar3.ONLNGEALFHO.isDragging;
                    // unknown, probably unused.
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar3) != (null))
                {
                    pUVar3.CJOODFKECHI = false;
                    pWVar2 = pUVar3.HGMLOGGPFDB;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetUnused(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject this_00;
        GameObject x;

        x = this.PDOPKJMNBAL;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.PDOPKJMNBAL.gameObject;
        this_00.SetActive(POCNBNHDDBG);
        return;
    }
}