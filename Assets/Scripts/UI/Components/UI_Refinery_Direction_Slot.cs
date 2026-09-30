using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Refinery_Direction_Slot : MonoBehaviour
{
    public GameDefine.ManufacturingTable _GJNPFACKKMA_k__BackingField;
    private Action EIPHJCGOBPG;
    private UISprite PHLKOKIHKLC;
    private UILabel LJGPIBIDCMC;
    private UILabel GFMDDLDONNG;
    private GameObject KPFHEEEBINB;
    private GameObject PIBKPJFHJKJ;

    public void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;
        UIEventTrigger pUVar5;
        TableManager this_01;
        string LNENGBAHBKI;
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
        pTVar1 = pTVar1.Find("Select");
        pGVar4 = pTVar1.gameObject;
        this.KPFHEEEBINB = pGVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Count/Label_Data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Manufacturable");
        pGVar4 = pTVar1.gameObject;
        this.PIBKPJFHJKJ = pGVar4;
        pUVar5 = this.GetComponent<UIEventTrigger>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickThis);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Count");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("refinery_0018");
        pUVar3.text = LNENGBAHBKI;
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
        int iVar1;
        TableManager this_00;
        string pSVar2;
        UserInfo pUVar3;
        ItemObj GVar4;
        GameObject BGPFPBHEKJL;
        UISprite AFGHGGHIJIN;
        UILabel pUVar5;
        ItemObj GStack_38;

        this._GJNPFACKKMA_k__BackingField = AKIMDIEPAAG;
        this.EIPHJCGOBPG = HCEJIEGCLAG;
        AFGHGGHIJIN = this.PHLKOKIHKLC;
        JBNCBFNHGKH = AKIMDIEPAAG.mManufacturing_rsc1_common;
        UIUtilityClass.SetCommonRsc(AFGHGGHIJIN, JBNCBFNHGKH);
        pUVar5 = this.LJGPIBIDCMC;
        this_00 = TableManager.Instance;
        pSVar2 = this_00.GetDescription(AKIMDIEPAAG.mManufacturing_title);
        pUVar5.text = pSVar2;
        pUVar3 = UserInfo.Instance;
        GStack_38 = pUVar3.GetItemObj(AKIMDIEPAAG.mId);
        pUVar5 = this.GFMDDLDONNG;
        pSVar2 = Inlined.FUN_024e6208(GStack_38.mCount, "N0");
        pUVar5.text = pSVar2;
        BGPFPBHEKJL = this.PIBKPJFHJKJ;
        iVar1 = AKIMDIEPAAG.mBase_material_count;
        pUVar3 = UserInfo.Instance;
        GVar4 = pUVar3.GetItemObj(AKIMDIEPAAG.mBase_material_id);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) <= (GVar4.mCount));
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