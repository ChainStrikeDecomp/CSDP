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
        int uVar1;
        int uVar2;
        int iVar3;
        TableManager pTVar4;
        string pSVar6;
        UILabel pUVar8;
        string[] pSVar9;
        int iStack_34;

        switch (this.IJJNPDEFMJL)
        {
            case Type.SHOP:
                uVar2 = (int)this.GNMPAPDPLCM;
                uVar1 = 0;
                if ((uVar2) != (5))
                {
                    uVar1 = uVar2;
                }
                this.IJJNPDEFMJL = 0;
                this.GNMPAPDPLCM = (UI_Shop.TabType) uVar1;
                iVar3 = UnityEngine.Random.Range(0, this.GOPJGOMHLLD);
                pUVar8 = this.GMLPBOOPNCE;
                pTVar4 = TableManager.Instance;
                pSVar9 = this.OCPHLGIPHNI;
                pSVar6 = pSVar9[uVar2];
                iStack_34 = (iVar3) + (1);
                pSVar6 = UtilityClass.StrFormat_1("{0}{1:00}", pSVar6, iStack_34);
                pSVar6 = pTVar4.GetDescription(pSVar6);
                pUVar8.text = pSVar6;
                return;
            case Type.UNIQUE_SHOP:
                this.IJJNPDEFMJL = Type.UNIQUE_SHOP;
                uVar2 = UnityEngine.Random.Range(0, this.EMLKLNKBCJA.Length);
                pUVar8 = this.GMLPBOOPNCE;
                pTVar4 = TableManager.Instance;
                pSVar9 = this.EMLKLNKBCJA;
                pSVar6 = pTVar4.GetDescription(pSVar9[uVar2]);
                pUVar8.text = pSVar6;
                return;
            case Type.SKIN_SHOP:
                break;
            case Type.EVENT_SHOP:
                this.IJJNPDEFMJL = Type.EVENT_SHOP;
                uVar2 = UnityEngine.Random.Range(0, this.MOPLLDMBHMG.Length);
                pUVar8 = this.GMLPBOOPNCE;
                pTVar4 = TableManager.Instance;
                pSVar9 = this.MOPLLDMBHMG;
                pSVar6 = pTVar4.GetDescription(pSVar9[uVar2]);
                pUVar8.text = pSVar6;
                return;
            default:
                return;
        }
        uVar2 = (int)this.COMLIIJHMOK;
        uVar1 = 0;
        if ((uVar2) != (3))
        {
            uVar1 = uVar2;
        }
        this.IJJNPDEFMJL = Type.SKIN_SHOP;
        this.COMLIIJHMOK = (UI_Shop_Costume.TabType) uVar1;
        iVar3 = UnityEngine.Random.Range(0, this.GOPJGOMHLLD);
        pUVar8 = this.GMLPBOOPNCE;
        pTVar4 = TableManager.Instance;
        pSVar9 = this.IMJMEIGDMPL;
        pSVar6 = pSVar9[uVar2];
        iStack_34 = (iVar3) + (1);
        pSVar6 = UtilityClass.StrFormat_1("{0}{1:00}", pSVar6, iStack_34);
        pSVar6 = pTVar4.GetDescription(pSVar6);
        pUVar8.text = pSVar6;
        return;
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

    public void SetShop(UI_Shop.TabType JAGNGAEKOCK, int BFLCOGFLANK)
    {
        UI_Shop.TabType UVar1;
        TableManager this_00;
        UILabel this_01;
        string pSVar3;
        string[] pSVar4;
        int iStack_34;

        UVar1 = UI_Shop.TabType.ItemShop;
        if ((JAGNGAEKOCK) != (UI_Shop.TabType.Max))
        {
            UVar1 = JAGNGAEKOCK;
        }
        this.IJJNPDEFMJL = 0;
        this.GNMPAPDPLCM = UVar1;
        if (((BFLCOGFLANK) < (0)) || ((this.GOPJGOMHLLD) <= (BFLCOGFLANK)))
        {
            BFLCOGFLANK = UnityEngine.Random.Range(0, this.GOPJGOMHLLD);
        }
        this_01 = this.GMLPBOOPNCE;
        this_00 = TableManager.Instance;
        pSVar4 = this.OCPHLGIPHNI;
        pSVar3 = pSVar4[(int)JAGNGAEKOCK];
        iStack_34 = (BFLCOGFLANK) + (1);
        pSVar3 = UtilityClass.StrFormat_1("{0}{1:00}", pSVar3, iStack_34);
        pSVar3 = this_00.GetDescription(pSVar3);
        this_01.text = pSVar3;
        return;
    }

    public void SetEventShop()
    {
        int uVar1;
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        string[] pSVar3;

        this.IJJNPDEFMJL = Type.EVENT_SHOP;
        uVar1 = UnityEngine.Random.Range(0, this.MOPLLDMBHMG.Length);
        this_01 = this.GMLPBOOPNCE;
        this_00 = TableManager.Instance;
        pSVar3 = this.MOPLLDMBHMG;
        LNENGBAHBKI = this_00.GetDescription(pSVar3[uVar1]);
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void SetShopSoldOut()
    {
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;

        this_01 = this.GMLPBOOPNCE;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("shop0045");
        this_01.text = LNENGBAHBKI;
        return;
    }

    public void SetSkinShop(UI_Shop_Costume.TabType JAGNGAEKOCK, int BFLCOGFLANK)
    {
        UI_Shop_Costume.TabType UVar1;
        TableManager this_00;
        UILabel this_01;
        string pSVar3;
        string[] pSVar4;
        int iStack_34;

        UVar1 = UI_Shop_Costume.TabType.LIMIT_PACKAGE;
        if ((JAGNGAEKOCK) != (UI_Shop_Costume.TabType.MAX))
        {
            UVar1 = JAGNGAEKOCK;
        }
        this.IJJNPDEFMJL = Type.SKIN_SHOP;
        this.COMLIIJHMOK = UVar1;
        if (((BFLCOGFLANK) < (0)) || ((this.GOPJGOMHLLD) <= (BFLCOGFLANK)))
        {
            BFLCOGFLANK = UnityEngine.Random.Range(0, this.GOPJGOMHLLD);
        }
        this_01 = this.GMLPBOOPNCE;
        this_00 = TableManager.Instance;
        pSVar4 = this.IMJMEIGDMPL;
        pSVar3 = pSVar4[(int)JAGNGAEKOCK];
        iStack_34 = (BFLCOGFLANK) + (1);
        pSVar3 = UtilityClass.StrFormat_1("{0}{1:00}", pSVar3, iStack_34);
        pSVar3 = this_00.GetDescription(pSVar3);
        this_01.text = pSVar3;
        return;
    }
}