using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_EquipSlot : MonoBehaviour
{
    private UI_PortraitInfo_Equip LHALJGKIHAE;
    private Action OOEDPDKLLFK;
    private Action JOCKLPOHPGN;
    private GameObject KPFHEEEBINB;
    private GameObject LPMAADBCPKP;
    private GameObject CLGEOICJKAM;
    private GameObject DKEGPOFOJKK;
    private GameObject GMENBGIGDAE;
    private GameObject GIHOFHBHFLB;
    private UI_UPScrollViewReuse ONLNGEALFHO;
    private bool CJOODFKECHI;
    private bool KMCJJOCNMLD;
    private WaitForSeconds HGMLOGGPFDB;
    private bool MKAPDAMKIGP;
    private GameObject FGJMAIIAEPM;
    private GameObject APDMBAIPJKO;
    private GameDefine.EquipmentObj _HOEOAKPIIHJ_k__BackingField;

    public EquipmentObj mEquipObj { get => _HOEOAKPIIHJ_k__BackingField; set => _HOEOAKPIIHJ_k__BackingField = value; }

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo_Equip this_00;
        UIEventTrigger pUVar4;
        Transform this_01;
        UILabel this_02;
        TableManager this_03;
        string LNENGBAHBKI;
        UI_UPScrollViewReuse pUVar6;
        List<EventDelegate> pLVar8;

        if ((this.MKAPDAMKIGP) == (false))
        {
            this.MKAPDAMKIGP = true;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Equip");
            pGVar3 = pTVar2.gameObject;
            this_00 = pGVar3.AddComponent<UI_PortraitInfo_Equip>();
            this.LHALJGKIHAE = this_00;
            this_00.Init();
            pUVar4 = this.GetComponent<UIEventTrigger>();
            pLVar8 = pUVar4.onClick;
            EventDelegate.Set(pLVar8, this.DoClick);
            pLVar8 = pUVar4.onPress;
            EventDelegate.Set(pLVar8, this.DoPress);
            pLVar8 = pUVar4.onRelease;
            EventDelegate.Set(pLVar8, this.DoRelease);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Selecting");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                this.KPFHEEEBINB = pGVar3;
                UtilityClass.SetActiveSafe(pGVar3, false);
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Dimmed");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                this.LPMAADBCPKP = pGVar3;
                UtilityClass.SetActiveSafe(pGVar3, false);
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
            pTVar2 = pTVar2.Find("Check");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                this.DKEGPOFOJKK = pGVar3;
                this.SetCheck(false);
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
            pTVar2 = pTVar2.Find("Release");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                this.GIHOFHBHFLB = pGVar3;
                this.SetRelease(false);
                this_01 = pTVar2.Find("Label");
                this_02 = this_01.GetComponent<UILabel>();
                this_03 = TableManager.Instance;
                LNENGBAHBKI = this_03.GetDescription("common0020");
                this_02.text = LNENGBAHBKI;
                var pUVar4_00 = pTVar2.GetComponent<UIButton>();
                pLVar8 = pUVar4_00.onClick;
                EventDelegate.Set(pLVar8, () =>
                {
                    if ((this.JOCKLPOHPGN) != (null))
                    {
                        this.JOCKLPOHPGN.Invoke();
                        return;
                    }
                    return;
                });
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Equip/Icon_WorldBoss");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pGVar3 = pTVar2.gameObject;
                this.FGJMAIIAEPM = pGVar3;
                pGVar3 = pTVar2.gameObject;
                pGVar3.SetActive(false);
                pTVar2 = pTVar2.Find("Light_Fx02");
                pGVar3 = pTVar2.gameObject;
                this.APDMBAIPJKO = pGVar3;
            }
            pGVar3 = this.gameObject;
            pUVar6 = NGUITools.FindInParents<UI_UPScrollViewReuse>(pGVar3);
            this.ONLNGEALFHO = pUVar6;
        }
        return;
    }

    public UI_EquipSlot()
    {
        WaitForSeconds this_00;

        this_00 = new(0.3f);
        this.HGMLOGGPFDB = this_00;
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

    public void SetCheck(bool NOIMPEBJOKJ)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.DKEGPOFOJKK;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.DKEGPOFOJKK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, NOIMPEBJOKJ);
            return;
        }
        return;
    }

    public void SetData(EquipmentObj DKEENLDPPDI, bool EPLLLKGOCIE, bool CCOOFHMMFIG, Action NNKJNLIBJIB, Action CHCFFKDBAON)
    {
        bool bVar1;
        bool uVar4;
        GameObject pGVar6;
        UserInfo this_00;
        TableManager this_01;
        GameObject x;
        UI_PortraitInfo_Equip pUVar7;
        EquipmentMainStr GStack_148;
        EquipmentObj GStack_e0;
        EquipmentObj GStack_98;

        this._HOEOAKPIIHJ_k__BackingField = DKEENLDPPDI;
        this.KMCJJOCNMLD = CCOOFHMMFIG;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.JOCKLPOHPGN = CHCFFKDBAON;
        uVar4 = DKEENLDPPDI.Equals(new EquipmentObj());
        pUVar7 = this.LHALJGKIHAE;
        if (!uVar4)
        {
            GStack_98 = DKEENLDPPDI;
            pUVar7.SetData(GStack_98, EPLLLKGOCIE);
            pGVar6 = this.LHALJGKIHAE.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar7 = this.LHALJGKIHAE;
            this_00 = UserInfo.Instance;
            GStack_e0 = this_00.GetEquip(DKEENLDPPDI.mUID);
            pUVar7.LockItem((GStack_e0.mIsLock) == (1));
        }
        else
        {
            pGVar6 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        x = this.FGJMAIIAEPM;
        bVar1 = x != null;
        if (bVar1)
        {
            pGVar6 = this.FGJMAIIAEPM;
            this_01 = TableManager.Instance;
            GStack_148 = this_01.GetEquipmentMainTable(DKEENLDPPDI.mID);
            pGVar6.SetActive((GStack_148.mIsWorldBoss) != (false));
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

    public void SetPlus(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject x;

        x = this.GMENBGIGDAE;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GMENBGIGDAE.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void SetRelease(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject x;

        x = this.GIHOFHBHFLB;
        bVar1 = x != null;
        if (bVar1)
        {
            this.GIHOFHBHFLB.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void SetSelect(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.KPFHEEEBINB;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.KPFHEEEBINB;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }
}