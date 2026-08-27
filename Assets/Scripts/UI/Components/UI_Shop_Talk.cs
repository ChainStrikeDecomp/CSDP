using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Shop_Talk : MonoBehaviour
{
    private readonly string[] OCPHLGIPHNI;
    private readonly string[] EMLKLNKBCJA;
    private readonly string[] IMJMEIGDMPL;
    private readonly string[] MOPLLDMBHMG;
    private readonly int GOPJGOMHLLD;
    private UILabel GMLPBOOPNCE;
    private UI_Shop.TabType GNMPAPDPLCM;
    private UI_Shop_Costume.TabType COMLIIJHMOK;
    private UIEventTrigger FNMCEJAGEGL;
    private Type IJJNPDEFMJL;

    private enum Type
    {
        SHOP = 0,
        UNIQUE_SHOP = 1,
        SKIN_SHOP = 2,
        EVENT_SHOP = 3
    }

    public void Awake()
    {
        Transform pTVar1;
        Transform this_00;
        UILabel pUVar2;
        UIEventTrigger pUVar3;
        Callback this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        this_00 = pTVar1.Find("Box/Label_Title");
        pUVar2 = this_00.GetComponent<UILabel>();
        this.GMLPBOOPNCE = pUVar2;
        pTVar1 = pTVar1.Find("Character/Collider");
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar3;
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, ClickChar);
        this.GNMPAPDPLCM = 0;
        return;
    }

    public UI_Shop_Talk()
    {
        string[] pSVar1;
        pSVar1 = new string[5];
        pSVar1[0] = "shop_npc_cashshop_";
        pSVar1[1] = "shop_npc_cashcharge_";
        pSVar1[2] = "shop_npc_goldcharge_";
        pSVar1[3] = "shop_npc_special_";
        pSVar1[4] = "shop_npc_magicshop_";
        this.OCPHLGIPHNI = pSVar1;
        pSVar1 = new string[2];
        pSVar1[0] = "shop_npc_honor_02";
        pSVar1[1] = "shop_npc_honor_03";
        this.EMLKLNKBCJA = pSVar1;
        pSVar1 = new string[3];
        pSVar1[0] = "shop_npc_skinpack_";
        pSVar1[1] = "shop_npc_costume_";
        pSVar1[2] = "shop_npc_bg_skin_";
        this.IMJMEIGDMPL = pSVar1;
        pSVar1 = new string[4];
        pSVar1[0] = "shop_npc_event_01";
        pSVar1[1] = "shop_npc_event_02";
        pSVar1[2] = "shop_npc_event_03";
        pSVar1[3] = "shop_npc_event_04";
        this.MOPLLDMBHMG = pSVar1;
        this.GOPJGOMHLLD = 3;
    }

    public void ClickChar()
    {
        throw new NotImplementedException();
    }

    public void SetUniqueShop()
    {
        int uVar1;
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        string[] pSVar3;

        this.IJJNPDEFMJL = Type.UNIQUE_SHOP;
        uVar1 = UnityEngine.Random.Range(0, this.EMLKLNKBCJA.Length);
        this_01 = this.GMLPBOOPNCE;
        this_00 = TableManager.Instance;
        pSVar3 = this.EMLKLNKBCJA;
        LNENGBAHBKI = this_00.GetDescription(pSVar3[uVar1]);
        this_01.text = LNENGBAHBKI;
        return;
    }
}