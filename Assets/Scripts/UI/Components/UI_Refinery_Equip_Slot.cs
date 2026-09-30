using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Refinery_Equip_Slot : MonoBehaviour
{
    private GameDefine.ManufacturingTable _GJNPFACKKMA_k__BackingField;
    private Action EIPHJCGOBPG;
    private UISprite PHLKOKIHKLC;
    private UILabel LJGPIBIDCMC;
    private UISprite ELBIEHFFNCN;
    private GameObject PIBKPJFHJKJ;
    private GameObject KPFHEEEBINB;

    public ManufacturingTable mManufactureingTable { get => _GJNPFACKKMA_k__BackingField; }

    public void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;
        UIEventTrigger pUVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Port/Icon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Material");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Set_Icon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Manufacturable");
        pGVar4 = pTVar1.gameObject;
        this.PIBKPJFHJKJ = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Select");
        pGVar4 = pTVar1.gameObject;
        this.KPFHEEEBINB = pGVar4;
        pUVar5 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickThis);
        return;
    }

    public void ClickThis()
    {
        this.EIPHJCGOBPG.Invoke();
        return;
    }

    public void SetData(ManufacturingTable AKIMDIEPAAG, Action HCEJIEGCLAG)
    {
        int JBNCBFNHGKH;
        TableManager this_00;
        string LNENGBAHBKI;
        UserInfo pUVar1;
        ItemObj GVar2;
        ItemObj GVar3;
        bool LNENGBAHBKI_00;
        GameObject BGPFPBHEKJL;
        UISprite AFGHGGHIJIN;
        UILabel this_01;

        this._GJNPFACKKMA_k__BackingField = AKIMDIEPAAG;
        this.EIPHJCGOBPG = HCEJIEGCLAG;
        AFGHGGHIJIN = this.PHLKOKIHKLC;
        JBNCBFNHGKH = AKIMDIEPAAG.mManufacturing_rsc1_common;
        UIUtilityClass.SetCommonRsc(AFGHGGHIJIN, JBNCBFNHGKH);
        UIUtilityClass.SetCommonRsc(this.ELBIEHFFNCN, AKIMDIEPAAG.mManufacturing_rsc2_common);
        this_01 = this.LJGPIBIDCMC;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription(AKIMDIEPAAG.mManufacturing_title);
        this_01.text = LNENGBAHBKI;
        pUVar1 = UserInfo.Instance;
        GVar2 = pUVar1.GetItemObj(AKIMDIEPAAG.mBase_material_id);
        pUVar1 = UserInfo.Instance;
        GVar3 = pUVar1.GetItemObj(AKIMDIEPAAG.mAdditional_material_id);
        if (((GVar2.mCount) < (AKIMDIEPAAG.mBase_material_count)) || ((GVar3.mCount) < (AKIMDIEPAAG.mAdditional_material_count)))
        {
            BGPFPBHEKJL = this.PIBKPJFHJKJ;
            LNENGBAHBKI_00 = false;
        }
        else
        {
            BGPFPBHEKJL = this.PIBKPJFHJKJ;
            LNENGBAHBKI_00 = true;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI_00);
        return;
    }

    public void SetSelect(bool AEPNDFAFOOH)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.KPFHEEEBINB;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.KPFHEEEBINB.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, AEPNDFAFOOH);
            return;
        }
        return;
    }
}