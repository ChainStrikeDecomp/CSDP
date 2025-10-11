using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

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

    private void SetNew(bool POCNBNHDDBG)
    {
        throw new NotImplementedException();
    }

    private void SetCheck(bool POCNBNHDDBG)
    {
        throw new NotImplementedException();
    }

    private void SetPlus(bool HMJKFJGNEOP)
    {
        throw new NotImplementedException();
    }

    private void DoClick()
    {
        throw new NotImplementedException();
    }

    private void DoPress()
    {
        throw new NotImplementedException();
    }

    private void DoRelease()
    {
        throw new NotImplementedException();
    }
}