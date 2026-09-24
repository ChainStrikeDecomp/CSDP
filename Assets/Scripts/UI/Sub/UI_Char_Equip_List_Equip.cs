using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_List_Equip : BaseSubUI
{
    private GameDefine.EquipmentObj GCCKOBDJPCF;
    private List<GameDefine.EquipmentObj> KHDDMECKBIG;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.EquipmentObj> KODKFCOJMLM;
    private UILabel GFMDDLDONNG;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private List<int> ENMJEFDCKHF;
    private UIButton GFEDCOFGJBK;
    private UIButton DHFAPLFBDMA;
    private UIButton OJBMDKHDCBI;
    private UIButton HIOEAHJDBIB;
    private GameObject JFANMLIBAMD;
    private UI_CommonSort_Equip HMPICALPJKD;
    private eSTATE LLADDCOAGMM;
    private Dictionary<GameDefine.EEQUIPMENT_SLOT, UIToggle> HDMEGJNILBK;
    public GameDefine.EEQUIPMENT_SLOT mCurSlot;

    public enum eSTATE
    {
        NORMAL = 0,
        SELL = 1
    }

    public override void Awake()
    {
        Vector3 value;
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        GameObject this_02;
        UI_CommonSort_Equip this_03;
        UserInfo this_05;
        List<int> pLVar4;
        TableManager this_06;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;
        Vector3 VStack_40;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        VStack_40 = new(1.15f, 1.15f, 1.0f);
        value.z = VStack_40.z;
        value.x = VStack_40.x;
        value.y = VStack_40.y;
        pTVar1.localScale = value;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Scroll View/Grid");
        var pUVar2_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2_00;
        pUVar2_00.InitSlots<UI_EquipSlot>(this.InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title/Count/Label_Count");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Button_Sort");
        this_02 = pTVar1.gameObject;
        this_03 = this_02.AddComponent<UI_CommonSort_Equip>();
        this.HMPICALPJKD = this_03;
        this_03.Init(() => this.SetEquipList(mCurSlot));
        this_05 = UserInfo.Instance;
        pLVar4 = this_05.GetNewEquips();
        this.ENMJEFDCKHF = pLVar4;
        this.InitTabs();
        this.InitSellBtns();
        this.InitExpand();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Label_title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_06 = TableManager.Instance;
        LNENGBAHBKI = this_06.GetDescription("equipment00");
        pUVar3.text = LNENGBAHBKI;
        return;
    }

    public void OnDisable()
    {
        UIManager this_00;
        UI_Char_Equip this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_01.TurnOn_EquipEffect(false);
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public UI_Char_Equip_List_Equip()
    {
        List<EquipmentObj> this_00;
        Dictionary<EEQUIPMENT_SLOT, UIToggle> this_01;

        this_00 = new();
        this.KHDDMECKBIG = this_00;
        this_01 = new();
        this.HDMEGJNILBK = this_01;
        return;
    }

    public void ClickClose()
    {
        bool bVar2;
        UserInfo this_00;
        UIManager pUVar3;
        UI_Char_Equip this_01;

        this_00 = UserInfo.Instance;
        this_00.ClearAllNewEquip();
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell);
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell);
        }
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_01.ShowEquipList(false);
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
        Transform pTVar1;
        UIButton pUVar2;
        GameObject pGVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> pLVar8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Group_Btn_Sell/UI_Char_Equip_List_Equip_Btn_All_Check");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.GFEDCOFGJBK = pUVar2;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickSellChosen);
        pGVar4 = this.GFEDCOFGJBK.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.GFEDCOFGJBK.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0016");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Group_Btn_Sell/UI_Char_Equip_List_Equip_Btn_Select");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.DHFAPLFBDMA = pUVar2;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickSellBatch);
        pGVar4 = this.DHFAPLFBDMA.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        pTVar1 = this.DHFAPLFBDMA.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0016");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Group_Btn_Sell/Button_Sell_Sell");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.HIOEAHJDBIB = pUVar2;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickSellConfirm);
        pGVar4 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar1 = this.HIOEAHJDBIB.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0016");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Group_Btn_Sell/Button_Sell_X");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.OJBMDKHDCBI = pUVar2;
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.ClickSellCancel);
        pGVar4 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pTVar1 = this.OJBMDKHDCBI.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0008");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info_UserCharList/Group_Btn_Sell/Dimmed");
        pGVar4 = pTVar1.gameObject;
        this.JFANMLIBAMD = pGVar4;
        pGVar4 = pGVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, false);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        List<int> this_02;
        List<EquipmentObj> this_03;
        EquipmentObj GStack_200;
        EquipmentObj GStack_1b8;
        EquipmentObj GStack_170;
        EquipmentObj GStack_128;
        EquipmentObj GStack_e0;
        EquipmentObj GStack_98;

        var nIndex = FGNBLEPEEJI;
        var pOVar4 = KPABBBGBLAP.GetComponent<UI_EquipSlot>();
        var slot = pOVar4;
        iVar1 = nIndex;
        iVar3 = this.KODKFCOJMLM.Count;
        pOVar4 = slot;
        if ((iVar1) < (iVar3))
        {
            GStack_e0 = this.KODKFCOJMLM[nIndex];
            GStack_128 = GStack_e0;
            pOVar4.SetData(GStack_128, false, false, () =>
            {
                EquipmentObj GStack_c0;
                EquipmentObj GStack_78;

                GStack_78 = this.KODKFCOJMLM[nIndex];
                GStack_c0 = GStack_78;
                this.ClickEquip(GStack_c0);
                return;
            }, null);
            pOVar4 = slot;
            this_02 = this.ENMJEFDCKHF;
            bVar2 = this_02.Exists((LGMPNDOONNL) => slot.mEquipObj.mUID == LGMPNDOONNL);
            pOVar4.SetNew(bVar2);
            pOVar4 = slot;
            iVar1 = this.GCCKOBDJPCF.mUID;
            GStack_170 = this.KODKFCOJMLM[nIndex];
            pOVar4.SetSelect((iVar1) == (GStack_170.mUID));
            pOVar4 = slot;
            this_03 = this.KHDDMECKBIG;
            GStack_1b8 = this.KODKFCOJMLM[nIndex];
            GStack_98 = GStack_1b8;
            bVar2 = this_03.Contains(GStack_98);
            pOVar4.SetCheck(bVar2);
            pOVar4 = slot;
            bVar2 = false;
        }
        else
        {
            GStack_98 = new();
            GStack_200 = GStack_98;
            pOVar4.SetData(GStack_200, false, false, this.ClickExpand, null);
            slot.SetNew(false);
            slot.SetSelect(false);
            slot.SetCheck(false);
            pOVar4 = slot;
            bVar2 = true;
        }
        pOVar4.SetPlus(bVar2);
        return;
    }

    public void InitTabs()
    {
        Transform pTVar2;
        UIToggle pUVar3;
        bool uVar4;
        Dictionary<EEQUIPMENT_SLOT, UIToggle> pDVar6;

        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab1");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.WEAPON, pUVar3);
        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab2");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.ARMOR, pUVar3);
        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab3");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.SHIELD, pUVar3);
        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab4");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.GLOVEDS, pUVar3);
        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab5");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.NECTLACE, pUVar3);
        pDVar6 = this.HDMEGJNILBK;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Info_UserCharList/Tab_Equip/Btn_Tab6");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        pDVar6.Add(EEQUIPMENT_SLOT.RING, pUVar3);
        if ((this.HDMEGJNILBK) != (null))
        {
            var auStack_88 = this.HDMEGJNILBK.GetEnumerator();
            uVar4 = auStack_88.MoveNext();
            while (true)
            {
                if (!uVar4)
                {
                    return;
                }
                var auStack_98 = auStack_88.Current;
                var uVar1 = auStack_98.Key;
                var eSlot = uVar1;
                auStack_98 = auStack_88.Current;
                var pOVar5 = auStack_98.Value;
                var tg = pOVar5;
                var GKMEFHBPPKM = tg.onChange;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    EEQUIPMENT_SLOT PNDOLNDIGDD;

                    bVar1 = tg.value;
                    if (bVar1)
                    {
                        PNDOLNDIGDD = eSlot;
                        this.SetEquipList(PNDOLNDIGDD);
                        return;
                    }
                    bVar1 = tg.value;
                    if (!(bVar1))
                    {
                        if ((this.mCurSlot) == (eSlot))
                        {
                            PNDOLNDIGDD = EEQUIPMENT_SLOT.NONE;
                            this.SetEquipList(PNDOLNDIGDD);
                            return;
                        }
                    }
                    return;
                });
                uVar4 = auStack_88.MoveNext();
            }
        }
    }

    public void SetData(CharacterObj EANLOPNHBIE, EEQUIPMENT_SLOT PNDOLNDIGDD)
    {
        UIToggle pUVar2;
        bool uVar3;
        UIManager this_00;
        UI_Char_Equip this_01;
        Dictionary<EEQUIPMENT_SLOT, UIToggle> this_02;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_02 = this.HDMEGJNILBK;
        if (PNDOLNDIGDD == EEQUIPMENT_SLOT.NONE)
        {
            var local_a8 = this_02.GetEnumerator();
            var local_70 = local_a8;
            uVar3 = local_70.MoveNext();
            while (uVar3)
            {
                var local_80 = local_70.Current;
                pUVar2 = local_80.Value;
                pUVar2.value = false;
                uVar3 = local_70.MoveNext();
            }
        }
        else
        {
            pUVar2 = this_02[PNDOLNDIGDD];
            pUVar2.value = true;
        }
        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_01.TurnOn_EquipEffect(true);
        this.SetEquipList(PNDOLNDIGDD);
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
            NIALLLEJJJA = pTVar3.GetDescription("guardianmanage_0239");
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
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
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

    public void SetEquipList(EEQUIPMENT_SLOT PNDOLNDIGDD)
    {
        EEQUIPMENT_SET_TYPE HPCKNNNILCE;
        int iVar1;
        UserInfo pUVar2;
        EquipmentObj[] pGVar3;
        List<EquipmentObj> pLVar4;
        string LNENGBAHBKI;
        int uVar6;
        UILabel this_00;
        UI_UPGridReuse this_01;
        int uVar7;
        EquipmentObj local_a8;

        this.mCurSlot = PNDOLNDIGDD;
        pUVar2 = UserInfo.Instance;
        HPCKNNNILCE = pUVar2.LoadEquipSortType();
        pGVar3 = this.GetUnInstalledEquipWithoutRelic(HPCKNNNILCE);
        pLVar4 = new();
        this.KODKFCOJMLM = pLVar4;
        uVar7 = 0;
        do
        {
            uVar6 = pGVar3.Length;
            if ((uVar6) <= (uVar7))
            {
                this_01 = this.OKANNJAGFLH;
                iVar1 = this.KODKFCOJMLM.Count;
                this_01.UpdateSlotDatas((iVar1) + (1));
                this_00 = this.GFMDDLDONNG;
                pUVar2 = UserInfo.Instance;
                pGVar3 = pUVar2.GetUnInstalledEquips_1(EQUIPMENT_TYPE.EQUIP);
                pUVar2 = UserInfo.Instance;
                LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", pGVar3.Length, pUVar2.GetMaxEquipCount());
                this_00.text = LNENGBAHBKI;
                return;
            }
            if (PNDOLNDIGDD == EEQUIPMENT_SLOT.NONE)
            {
                pLVar4 = this.KODKFCOJMLM;
                var local_f0 = pGVar3[uVar7];
                local_a8 = local_f0;
                pLVar4.Add(local_a8);
            }
            else
            {
                if ((pGVar3[uVar7].mSlot) == PNDOLNDIGDD)
                {
                    uVar6 = pGVar3.Length;
                    pLVar4 = this.KODKFCOJMLM;
                    var local_f0 = pGVar3[uVar7];
                    local_a8 = local_f0;
                    pLVar4.Add(local_a8);
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void ClickSellBatch()
    {
        GameObject pGVar1;
        UIManager pUVar2;

        pGVar1 = this.DHFAPLFBDMA.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.GFEDCOFGJBK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.JFANMLIBAMD.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.LLADDCOAGMM = eSTATE.SELL;
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        this.SetNonSelect();
        return;
    }

    public void ClickSellCancel()
    {
        GameObject pGVar1;
        UIManager this_00;

        pGVar1 = this.DHFAPLFBDMA.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.GFEDCOFGJBK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        pGVar1 = this.HIOEAHJDBIB.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.OJBMDKHDCBI.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JFANMLIBAMD.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.LLADDCOAGMM = 0;
        this.KHDDMECKBIG.Clear();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        this.SetNonSelect();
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
        GVar5 = pTVar2.GetGameInfo(0x49642, 0);
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        if ((GStack_108.mEquipmentSlotNum) < (GVar5.mValue01))
        {
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_SlotExpand) as UI_Char_SlotExpand;
            this_02.Init(UI_Char_SlotExpand.eSTATE.EQUIP);
        }
        else
        {
            this_03 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("guardianmanage_0512");
            pSVar3 = UtilityClass.StrFormat(pSVar3, GVar5.mValue01);
            this_03.ShowOk(pSVar3, string.Empty, string.Empty, null);
        }
        return;
    }

    public void ClickSellChosen()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char_Equip_Popup_Equip_Sell this_00;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar3 = UIManager.Instance;
        bVar2 = pUVar3.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell);
        if (bVar2)
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell) as UI_Char_Equip_Popup_Equip_Sell;
        this_00.Init(UI_Char_Equip_Popup_Equip_Sell.eSTATE.SELL);
        return;
    }

    public void ClickEquip(EquipmentObj DKEENLDPPDI)
    {
        int iVar2;
        bool bVar4;
        int iVar5;
        UserInfo this_01;
        TableManager pTVar6;
        UIManager this_02;
        UI_Char_Equip_Popup_Equip_Uninstalled this_03;
        CommonMessageBox this_06;
        string pSVar8;
        UI_UPGridReuse this_08;
        string AACDGMKJPIM;
        List<EquipmentObj> pLVar11;

        var aGStack_160 = DKEENLDPPDI;
        var equipObj = aGStack_160;
        var pOVar1 = equipObj;
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            pLVar11 = this.KHDDMECKBIG;
            var auStack_a0_00 = pOVar1;
            aGStack_160 = auStack_a0_00;
            bVar4 = pLVar11.Contains(aGStack_160);
            if (!(bVar4))
            {
                this_01 = UserInfo.Instance;
                aGStack_160 = this_01.GetEquip(equipObj.mUID);
                if ((aGStack_160.mIsLock) == (1))
                {
                    pTVar6 = TableManager.Instance;
                    bVar4 = pTVar6.IsBlockedFunctionControl("309006");
                    if (!(bVar4))
                    {
                        this_06 = CommonMessageBox.Instance;
                        pTVar6 = TableManager.Instance;
                        pSVar8 = pTVar6.GetDescription("equip_lock_01");
                        pSVar8 = UtilityClass.StrFormat("{0}", pSVar8);
                        AACDGMKJPIM = String.Empty;
                        if ((this_06) != (null))
                        {
                            this_06.ShowYesNo(pSVar8, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
                            {
                                int BPEEGAMCDDK;
                                NetworkManager this_00;
                                HttpData_SetEquipmentLock BMNGCPCMGPJ;

                                if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                                {
                                    return;
                                }
                                this_00 = NetworkManager.Instance;
                                BPEEGAMCDDK = equipObj.mUID;
                                BMNGCPCMGPJ = new(BPEEGAMCDDK);
                                this_00.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
                                {
                                    bool bVar2;
                                    UserInfo this_00;
                                    EquipmentObj GStack_78;

                                    bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
                                    if (!(bVar2))
                                    {
                                        return;
                                    }
                                    this_00 = UserInfo.Instance;
                                    var method_00 = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
                                    GStack_78 = this_00.UpdateEquipment(method_00);
                                    this.UpdateEquipList();
                                    return;
                                }, true);
                                return;
                            });
                            return;
                        }
                    }
                }
            }
        }
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled) as UI_Char_Equip_Popup_Equip_Uninstalled;
        var aGStack_160_00 = this.FHKHNNOKAMK;
        var auStack_a0 = pOVar1;
        iVar2 = (int) this.LLADDCOAGMM;
        var auStack_268 = auStack_a0;
        this_03.SetData(aGStack_160_00, auStack_268, (iVar2) == (1), false, false, this.SetNonSelect, this.UpdateEquipList);
        this.CheckNewEquip(equipObj.mUID);
        this.GCCKOBDJPCF = pOVar1;
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            pLVar11 = this.KHDDMECKBIG;
            auStack_a0 = pOVar1;
            aGStack_160 = auStack_a0;
            bVar4 = pLVar11.Contains(aGStack_160);
            pLVar11 = this.KHDDMECKBIG;
            if (bVar4)
            {
                auStack_a0 = pOVar1;
                aGStack_160 = auStack_a0;
                pLVar11.Remove(aGStack_160);
            }
            else
            {
                auStack_a0 = pOVar1;
                aGStack_160 = auStack_a0;
                pLVar11.Add(aGStack_160);
            }
        }
        this_08 = this.OKANNJAGFLH;
        if ((this.KODKFCOJMLM) != (null))
        {
            iVar5 = this.KODKFCOJMLM.Count;
            if ((this_08) != (null))
            {
                this_08.UpdateSlotDatas((iVar5) + (1));
                return;
            }
        }
    }

    public EquipmentObj[] GetUnInstalledEquipWithoutRelic(EEQUIPMENT_SET_TYPE HPCKNNNILCE)
    {
        int iVar1;
        List<EquipmentObj> this_00;
        UserInfo this_01;
        EquipmentObj[] pGVar2;
        int index;
        EquipmentObj GStack_88;

        this_00 = new();
        this_01 = UserInfo.Instance;
        pGVar2 = this_01.GetUnInstalledEquips(HPCKNNNILCE, EEQUIPMENT_SLOT.NONE);
        this_00.AddRange(pGVar2);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            GStack_88 = this_00[index];
            if ((GStack_88.mSlot) == EEQUIPMENT_SLOT.SET_STONE)
            {
                this_00.RemoveAt(index);
                index = (index) + (-(1));
            }
            index = (index) + (1);
        }
        pGVar2 = this_00.ToArray();
        return pGVar2;
    }

    public void SetNonSelect()
    {
        int iVar1;
        UI_UPGridReuse this_00;
        this.GCCKOBDJPCF = new();
        this_00 = this.OKANNJAGFLH;
        iVar1 = this.KODKFCOJMLM.Count;
        this_00.UpdateSlotDatas((iVar1) + (1));
        return;
    }

    public void CheckNewEquip(int AHJAPNIPEPO)
    {
        bool bVar1;
        int iVar2;
        UserInfo pUVar3;
        List<int> pLVar4;
        UI_UPGridReuse this_00;

        pUVar3 = UserInfo.Instance;
        bVar1 = pUVar3.CheckNewEquip(AHJAPNIPEPO);
        if (!(bVar1))
        {
            return;
        }
        pUVar3 = UserInfo.Instance;
        pLVar4 = pUVar3.GetNewEquips();
        this_00 = this.OKANNJAGFLH;
        this.ENMJEFDCKHF = pLVar4;
        iVar2 = this.KODKFCOJMLM.Count;
        this_00.UpdateSlotDatas((iVar2) + (1));
        return;
    }

    public void UpdateEquipList()
    {
        bool bVar1;
        EEQUIPMENT_SET_TYPE HPCKNNNILCE;
        int iVar2;
        UserInfo this_00;
        EquipmentObj[] pGVar3;
        int uVar5;
        UI_UPGridReuse this_01;
        List<EquipmentObj> pLVar6;
        int uVar7;
        EquipmentObj GStack_98;

        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            pLVar6 = this.KHDDMECKBIG;
            var auStack_e0 = this.GCCKOBDJPCF;
            GStack_98 = auStack_e0;
            bVar1 = pLVar6.Contains(GStack_98);
            if (bVar1)
            {
                pLVar6 = this.KHDDMECKBIG;
                auStack_e0 = this.GCCKOBDJPCF;
                GStack_98 = auStack_e0;
                pLVar6.Remove(GStack_98);
            }
        }
        this_00 = UserInfo.Instance;
        HPCKNNNILCE = this_00.LoadEquipSortType();
        pGVar3 = this.GetUnInstalledEquipWithoutRelic(HPCKNNNILCE);
        pLVar6 = new();
        this.KODKFCOJMLM = pLVar6;
        uVar7 = 0;
        do
        {
            uVar5 = pGVar3.Length;
            if ((uVar5) <= (uVar7))
            {
                this_01 = this.OKANNJAGFLH;
                iVar2 = this.KODKFCOJMLM.Count;
                this_01.UpdateSlotDatas((iVar2) + (1));
                return;
            }
            if ((this.mCurSlot) == (0))
            {
                pLVar6 = this.KODKFCOJMLM;
                var auStack_e0 = pGVar3[uVar7];
                GStack_98 = auStack_e0;
                pLVar6.Add(GStack_98);
            }
            else
            {
                if ((pGVar3[uVar7].mSlot) == (this.mCurSlot))
                {
                    uVar5 = pGVar3.Length;
                    pLVar6 = this.KODKFCOJMLM;
                    var auStack_e0 = pGVar3[uVar7];
                    GStack_98 = auStack_e0;
                    pLVar6.Add(GStack_98);
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }
}