using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_List_Relic : BaseSubUI
{
    private GameDefine.EquipmentObj GCCKOBDJPCF;
    private List<GameDefine.EquipmentObj> KHDDMECKBIG;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.EquipmentObj[] KODKFCOJMLM;
    private UILabel GFMDDLDONNG;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private List<int> ENMJEFDCKHF;
    private UIButton DHFAPLFBDMA;
    private UIButton OJBMDKHDCBI;
    private UIButton HIOEAHJDBIB;
    private GameObject JFANMLIBAMD;
    private eSTATE LLADDCOAGMM;
    private UIButton ONPDMJGEBCO;
    private UIButton CHDKDLFOFFF;

    public enum eSTATE
    {
        NORMAL = 0,
        SELL = 1
    }

    public override void Awake()
    {
        Transform this_00;

        base.Awake();
        Debug.Log("UI_Char_Equip_List_Relic::Awake");
        this_00 = this.transform;
        this_00 = this_00.Find("Info_UserCharList/Scroll View/Grid/Slot/New");

        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        GameObject this_03;
        UI_CommonSort_Equip this_04;
        UserInfo this_06;
        List<int> pLVar4;
        TableManager this_07;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;

        UIUtilityClass.SetTextImageSprite_1(this_00);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Scroll View/Grid");
        var pUVar2_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2_00;
        pUVar2_00.InitSlots<UI_RelicSlot>(this.InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title/Count/Label_Count");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Button_Sort");
        this_03 = pTVar1.gameObject;
        this_04 = this_03.AddComponent<UI_CommonSort_Equip>();
        this_04.Init(this.SetEquipList);
        this_06 = UserInfo.Instance;
        pLVar4 = this_06.GetNewEquips();
        this.ENMJEFDCKHF = pLVar4;
        this.InitSellBtns();
        this.InitExpand();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_07 = TableManager.Instance;
        LNENGBAHBKI = this_07.GetDescription("equipment05");
        pUVar3.text = LNENGBAHBKI;

        return;
    }

    public void OnDisable()
    {
        bool bVar2;
        TableManager this_00;
        bool uVar5;
        UIManager pUVar7;
        UI_Char_Equip this_01;

        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("707001");
        if (bVar2)
        {
            uVar5 = this.FHKHNNOKAMK.Equals(new CharacterObj());
            if (uVar5)
            {
                return;
            }
            pUVar7 = UIManager.Instance;
            this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        }
        else
        {
            pUVar7 = UIManager.Instance;
            this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        }
        this_01.TurnOn_RelicEffect(false);
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public UI_Char_Equip_List_Relic()
    {
        List<EquipmentObj> this_00;

        this_00 = new();
        this.KHDDMECKBIG = this_00;
        return;
    }

    public void ClickClose()
    {
        UserInfo this_00;
        UIManager this_01;
        UI_Char_Equip this_02;

        this_00 = UserInfo.Instance;
        this_00.ClearAllNewEquip();
        this_01 = UIManager.Instance;
        this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_02.ShowRelicList(false);
        return;
    }

    public void InitExpand()
    {
        Transform pTVar1;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title/Count/Button_plus");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickExpand);
        return;
    }

    public void InitSellBtns()
    {
        bool bVar1;
        Transform pTVar2;
        UIButton pUVar3;
        TableManager pTVar4;
        GameObject pGVar5;
        UILabel pUVar7;
        string pSVar8;
        List<EventDelegate> pLVar9;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/Button_Sell");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.DHFAPLFBDMA = pUVar3;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("607004");
        pGVar5 = this.DHFAPLFBDMA.gameObject;
        if (bVar1)
        {
            pGVar5.SetActive(true);
            pLVar9 = this.DHFAPLFBDMA.onClick;
            EventDelegate.Set(pLVar9, this.ClickSellBatch);
            pGVar5 = this.DHFAPLFBDMA.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar2 = this.DHFAPLFBDMA.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar8 = "guardianmanage_0238";
        }
        else
        {
            pGVar5.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/UI_Char_Equip_List_Relic_Btn_Select");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            this.ONPDMJGEBCO = pUVar3;
            pLVar9 = pUVar3.onClick;
            EventDelegate.Set(pLVar9, this.ClickSellBatch);
            pGVar5 = this.ONPDMJGEBCO.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar2 = this.ONPDMJGEBCO.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar8 = pTVar4.GetDescription("common0016");
            pUVar7.text = pSVar8;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/UI_Char_Equip_List_Relic_Btn_All_Check");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            this.CHDKDLFOFFF = pUVar3;
            pLVar9 = pUVar3.onClick;
            EventDelegate.Set(pLVar9, this.ClickSellAll);
            pGVar5 = this.CHDKDLFOFFF.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar2 = this.CHDKDLFOFFF.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar8 = "common0016";
        }
        pSVar8 = pTVar4.GetDescription(pSVar8);
        pUVar7.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/Button_Sell_Sell");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.HIOEAHJDBIB = pUVar3;
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, this.ClickSellConfirm);
        pGVar5 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar2 = this.HIOEAHJDBIB.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar7 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar8 = pTVar4.GetDescription("common0016");
        pUVar7.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/Button_Sell_X");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this.OJBMDKHDCBI = pUVar3;
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, this.ClickSellCancel);
        pGVar5 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        if ((this.OJBMDKHDCBI) != (null))
        {
            pTVar2 = this.OJBMDKHDCBI.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar7 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar8 = pTVar4.GetDescription("common0008");
            if ((pUVar7) != (null))
            {
                pUVar7.text = pSVar8;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Info_UserCharList/Group_Btn_Sell/Dimmed");
                if ((pTVar2) != (null))
                {
                    pGVar5 = pTVar2.gameObject;
                    this.JFANMLIBAMD = pGVar5;
                    if ((pGVar5) != (null))
                    {
                        pGVar5 = pGVar5.gameObject;
                        UtilityClass.SetActiveSafe(pGVar5, false);
                        return;
                    }
                }
            }
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        EquipmentObj[] pGVar9;
        List<int> this_02;
        List<EquipmentObj> this_03;

        var nIndex = FGNBLEPEEJI;
        var pOVar3 = KPABBBGBLAP.GetComponent<UI_RelicSlot>();
        var slot = pOVar3;
        if ((nIndex) < (this.KODKFCOJMLM.Length))
        {
            pGVar9 = this.KODKFCOJMLM;
            var auStack_e0 = pGVar9[nIndex];
            var GStack_128 = auStack_e0;
            pOVar3.SetData(GStack_128, false, false, () =>
            {
                EquipmentObj[] pGVar2;
                EquipmentObj GStack_78;

                pGVar2 = this.KODKFCOJMLM;
                GStack_78 = pGVar2[nIndex];
                this.ClickEquip(GStack_78);
                return;
            });
            pOVar3 = slot;
            this_02 = this.ENMJEFDCKHF;
            bVar1 = this_02.Exists((LGMPNDOONNL) => slot.mEquipObj.mUID == LGMPNDOONNL);
            pOVar3.SetNew(bVar1);
            pOVar3 = slot;
            pGVar9 = this.KODKFCOJMLM;
            var auStack_170 = pGVar9[nIndex];
            var bVar2 = this.GCCKOBDJPCF.Equals(auStack_170);
            pOVar3.SetSelect(bVar2);
            pOVar3 = slot;
            this_03 = this.KHDDMECKBIG;
            pGVar9 = this.KODKFCOJMLM;
            var auStack_1b8 = pGVar9[nIndex];
            var GStack_98 = auStack_1b8;
            bVar1 = this_03.Contains(GStack_98);
            pOVar3.SetCheck(bVar1);
            pOVar3 = slot;
            bVar1 = false;
        }
        else
        {
            pOVar3.SetData(new(), false, false, this.ClickExpand);
            slot.SetNew(false);
            slot.SetSelect(false);
            slot.SetCheck(false);
            pOVar3 = slot;
            bVar1 = true;
        }
        pOVar3.SetPlus(bVar1);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        UIManager this_00;
        UI_Char_Equip this_01;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_01.TurnOn_RelicEffect(true);
        this.SetEquipList();
        return;
    }

    public void SetEquipList()
    {
        EEQUIPMENT_SET_TYPE HPCKNNNILCE;
        UserInfo pUVar1;
        EquipmentObj[] pGVar2;
        string LNENGBAHBKI;
        UILabel this_00;
        int local_38;

        pUVar1 = UserInfo.Instance;
        HPCKNNNILCE = pUVar1.LoadEquipSortType();
        pGVar2 = this.GetUnInstalledRelic(HPCKNNNILCE);
        this.KODKFCOJMLM = pGVar2;
        this.OKANNJAGFLH.UpdateSlotDatas((pGVar2.Length) + (1));
        this_00 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        pGVar2 = pUVar1.GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE.RELIC);
        var local_34 = pGVar2.Length;
        pUVar1 = UserInfo.Instance;
        local_38 = pUVar1.GetMaxRelicCount();
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", local_34, local_38);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void ClickExpand()
    {
        TableManager pTVar2;
        UserInfo this_00;
        UIManager this_01;
        UI_Char_SlotExpand this_02;
        CommonMessageBox this_03;
        string pSVar3;
        GameTableDataStr GVar5;
        UserInfoObj GStack_108;

        pTVar2 = TableManager.Instance;
        GVar5 = pTVar2.GetGameInfo(0x49643, 0);
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        if ((GStack_108.mRelicSlotNum) < (GVar5.mValue01))
        {
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand) as UI_Char_SlotExpand;
            this_02.Init(UI_Char_SlotExpand.eSTATE.RELIC);
        }
        else
        {
            this_03 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("guardianmanage_0513");
            pSVar3 = UtilityClass.StrFormat(pSVar3, GVar5.mValue01);
            this_03.ShowOk(pSVar3, string.Empty, string.Empty, null);
        }
        return;
    }

    public void ClickSellAll()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char_Equip_Popup_Relic_Sell this_00;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Sell);
        if (!(bVar2))
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Sell) as UI_Char_Equip_Popup_Relic_Sell;
            this_00.Init(UI_Char_Equip_Popup_Relic_Sell.eSTATE.SELL);
            return;
        }
        return;
    }

    public void ClickSellCancel()
    {
        bool bVar1;
        TableManager this_00;
        GameObject pGVar2;
        UIManager this_01;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("607004");
        if (bVar1)
        {
            pGVar2 = this.DHFAPLFBDMA.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pGVar2 = this.ONPDMJGEBCO.gameObject;
            pGVar2.SetActive(true);
            pGVar2 = this.CHDKDLFOFFF.gameObject;
            pGVar2.SetActive(true);
        }
        pGVar2 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.JFANMLIBAMD.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        this.LLADDCOAGMM = 0;
        this.KHDDMECKBIG.Clear();
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        this.SetNonSelect();
        return;
    }

    public void ClickSellBatch()
    {
        bool bVar1;
        TableManager this_00;
        GameObject pGVar2;
        UIManager pUVar3;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("607004");
        if (bVar1)
        {
            pGVar2 = this.DHFAPLFBDMA.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
        }
        else
        {
            pGVar2 = this.ONPDMJGEBCO.gameObject;
            pGVar2.SetActive(false);
            pGVar2 = this.CHDKDLFOFFF.gameObject;
            pGVar2.SetActive(false);
        }
        pGVar2 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pGVar2 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pGVar2 = this.JFANMLIBAMD.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        this.LLADDCOAGMM = eSTATE.SELL;
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        this.SetNonSelect();
        return;
    }

    public void ClickSellConfirm()
    {
        int iVar1;
        CommonMessageBox this_01;
        TableManager pTVar3;
        string NIALLLEJJJA;
        string pSVar4;
        int iVar5;
        int iVar6;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        iVar1 = this.KHDDMECKBIG.Count;
        if ((0) < (iVar1))
        {
            iVar5 = 0;
            iVar6 = 0;
            while (true)
            {
                iVar1 = this.KHDDMECKBIG.Count;
                if ((iVar1) <= (iVar5))
                {
                    break;
                }
                GStack_a8 = this.KHDDMECKBIG[iVar5];
                GStack_f0 = GStack_a8;
                iVar1 = UIUtilityClass.GetEquipPrice(GStack_f0);
                iVar6 = (iVar1) + (iVar6);
                iVar5 = (iVar5) + (1);
            }
            var pOVar2 = new List<int>();
            var nUids = pOVar2;
            iVar5 = 0;
            while (true)
            {
                iVar1 = this.KHDDMECKBIG.Count;
                if ((iVar1) <= (iVar5))
                {
                    break;
                }
                pOVar2 = nUids;
                GStack_a8 = this.KHDDMECKBIG[iVar5];
                pOVar2.Add(GStack_a8.mUID);
                iVar5 = (iVar5) + (1);
            }
            this_01 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("guardianmanage_0246");
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("guardianmanage_0075");
            pSVar4 = UtilityClass.StrFormat_1("{0} {1}", pSVar4, iVar6);
            this_01.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar4, string.Empty, (IHDIMAPMCNH) =>
            {
                NetworkManager this_00;
                HttpData_SellEquipment BMNGCPCMGPJ;
                List<int> KCELJOACHOP;

                if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = NetworkManager.Instance;
                KCELJOACHOP = nUids;
                BMNGCPCMGPJ = new(KCELJOACHOP);
                this_00.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
                {
                    UIManager pUVar2;
                    List<object> MGJDLBKDBCA;
                    UserInfo this_00;
                    UI_Char this_01;

                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
                    MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                    this_00 = UserInfo.Instance;
                    this_00.UpdateEquipmentList(MGJDLBKDBCA);
                    pUVar2 = UIManager.Instance;
                    this_01 = pUVar2.GetCurrentMainUI() as UI_Char;
                    this_01.Refresh_1();
                    this.KHDDMECKBIG.Clear();
                    return;
                }, true);
                return;
            });
        }
        return;
    }

    public EquipmentObj[] GetUnInstalledRelic(EEQUIPMENT_SET_TYPE HPCKNNNILCE)
    {
        UserInfo this_00;
        EquipmentObj[] pGVar1;

        this_00 = UserInfo.Instance;
        pGVar1 = this_00.GetUnInstalledEquips(HPCKNNNILCE, EEQUIPMENT_SLOT.SET_STONE);
        return pGVar1;
    }

    public void ClickEquip(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;
        bool bVar3;
        UIManager this_00;
        UI_Char_Equip_Popup_Relic_Uninstalled this_01;
        List<EquipmentObj> pLVar7;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled) as UI_Char_Equip_Popup_Relic_Uninstalled;
        var aGStack_110 = this.FHKHNNOKAMK;
        var auStack_158 = DKEENLDPPDI;
        iVar1 = (int) this.LLADDCOAGMM;
        var auStack_260 = auStack_158;
        this_01.SetData(aGStack_110, auStack_260, (iVar1) == (1), this.SetNonSelect);
        this.CheckNewEquip(DKEENLDPPDI.mUID);
        this.GCCKOBDJPCF = DKEENLDPPDI;
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            pLVar7 = this.KHDDMECKBIG;
            auStack_158 = DKEENLDPPDI;
            var aGStack_110_00 = auStack_158;
            bVar3 = pLVar7.Contains(aGStack_110_00);
            pLVar7 = this.KHDDMECKBIG;
            if (bVar3)
            {
                auStack_158 = DKEENLDPPDI;
                aGStack_110_00 = auStack_158;
                pLVar7.Remove(aGStack_110_00);
            }
            else
            {
                auStack_158 = DKEENLDPPDI;
                aGStack_110_00 = auStack_158;
                pLVar7.Add(aGStack_110_00);
            }
        }
        if ((this.KODKFCOJMLM) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas((this.KODKFCOJMLM.Length) + (1));
                return;
            }
        }
    }

    public void SetNonSelect()
    {
        this.GCCKOBDJPCF = new();
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas((this.KODKFCOJMLM.Length) + (1));
            return;
        }
    }

    public void CheckNewEquip(int AHJAPNIPEPO)
    {
        bool bVar1;
        UserInfo pUVar2;
        List<int> pLVar3;

        pUVar2 = UserInfo.Instance;
        bVar1 = pUVar2.CheckNewEquip(AHJAPNIPEPO);
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UserInfo.Instance;
        pLVar3 = pUVar2.GetNewEquips();
        this.ENMJEFDCKHF = pLVar3;
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas((this.KODKFCOJMLM.Length) + (1));
            return;
        }
    }

    public void InitData()
    {
        EEQUIPMENT_SET_TYPE HPCKNNNILCE;
        UserInfo pUVar1;
        EquipmentObj[] pGVar2;
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_38;

        pUVar1 = UserInfo.Instance;
        HPCKNNNILCE = pUVar1.LoadEquipSortType();
        pGVar2 = this.GetUnInstalledRelic(HPCKNNNILCE);
        this.KODKFCOJMLM = pGVar2;
        this.OKANNJAGFLH.UpdateSlotDatas((pGVar2.Length) + (1));
        this_00 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        pGVar2 = pUVar1.GetUnInstalledEquips_1(EQUIPMENT_TYPE.RELIC);
        var uStack_34 = pGVar2.Length;
        pUVar1 = UserInfo.Instance;
        iStack_38 = pUVar1.GetMaxRelicCount();
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", uStack_34, iStack_38);
        this_00.text = LNENGBAHBKI;
        return;
    }
}