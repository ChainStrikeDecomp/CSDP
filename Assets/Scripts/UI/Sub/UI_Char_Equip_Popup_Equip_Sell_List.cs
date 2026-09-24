using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Equip_Sell_List : BaseSubUI
{
    private eSTATE LLADDCOAGMM;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.EquipmentObj> KODKFCOJMLM;
    private GameDefine.EquipmentObj OGNIPKAJKGG;
    private Action KPLNMFKMJKE;
    private UILabel IJNGANLJIPE;
    private UILabel PMMGHCAMOFN;

    public enum eSTATE
    {
        SELL = 0,
        DISMANTLE = 1
    }

    public void Init(List<EquipmentObj> HCHCKCGKCCE, UI_Char_Equip_Popup_Equip_Sell_List.eSTATE DJGCFHHJPLL, Action NFGONMCHGAM)
    {
        List<EquipmentObj> pLVar2;
        Transform pTVar3;
        UIButton pUVar4;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        string ppSVar10;
        List<EventDelegate> pLVar11;

        this.LLADDCOAGMM = DJGCFHHJPLL;
        this.KPLNMFKMJKE = NFGONMCHGAM;
        pLVar2 = this.GetSortedEquipObjs(HCHCKCGKCCE);
        this.KODKFCOJMLM = pLVar2;
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_List_Scroll View/UI_Char_Equip_Popup_Equip_Sell_List_Scroll View_Grid");
        var pUVar4_00 = pTVar3.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar4_00;
        pUVar4_00.InitSlots<UI_EquipSlot>(this.InitSlot);
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_List_Button_Cancel");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickCancel);
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_List_Button_Enchant");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickOk);
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_List_Button_Cancel/Label_Sell");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common0008");
        pUVar6.text = pSVar8;
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/UI_Char_Equip_Popup_Equip_Sell_List_Button_Enchant/Label_Enchant");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common0001");
        pUVar6.text = pSVar8;
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        this.IJNGANLJIPE = pUVar6;
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/Group_Text/Label_Confirm/Label_Num");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar6;
        pTVar3 = this.LOOBBJGDEEF.Find("Group_Tween/Base/Title/Label");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        if ((DJGCFHHJPLL) == (eSTATE.SELL))
        {
            pTVar7 = TableManager.Instance;
            ppSVar10 = "guardianmanage_0294";
        }
        else
        {
            pTVar7 = TableManager.Instance;
            ppSVar10 = "refinery_0010";
        }
        var pMVar9 = pTVar7.GetDescription(ppSVar10);
        pUVar6.text = pMVar9;
        this.Refresh();
        return;
    }

    public void ClickCancel()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell_List);
        return;
    }

    public void ClickOk()
    {
        if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
        {
            this.Dismantle();
            return;
        }
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            this.Sell();
            return;
        }
        return;
    }

    public List<EquipmentObj> GetSortedEquipObjs(List<EquipmentObj> GHHKDIEGJHE)
    {
        List<EquipmentObj> this_00;

        this_00 = new();
        this_00.AddRange(GHHKDIEGJHE);
        this_00.Sort((EquipmentObj NPDAACGMPPP, EquipmentObj LGLEDMMHFPE) =>
        {
            int iVar1;
            int iVar2;
            TableManager pTVar3;
            bool uVar4;
            int piVar8;
            EquipmentMainStr GStack_188;
            int iStack_44;

            iStack_44 = 0;
            pTVar3 = TableManager.Instance;
            var uStack_120 = pTVar3.GetEquipmentMainTable(NPDAACGMPPP.mID);
            var auStack_b8 = uStack_120;
            pTVar3 = TableManager.Instance;
            GStack_188 = pTVar3.GetEquipmentMainTable(LGLEDMMHFPE.mID);
            piVar8 = NPDAACGMPPP.mGrade;
            uVar4 = Inlined.FUN_024e61bc(piVar8, LGLEDMMHFPE.mGrade);
            if (!uVar4)
            {
                iVar2 = LGLEDMMHFPE.mGrade;
            }
            else
            {
                iStack_44 = NPDAACGMPPP.mSub_opt_type_list.Length;
                uVar4 = Inlined.FUN_024e61bc(iStack_44, LGLEDMMHFPE.mSub_opt_type_list.Length);
                if (!uVar4)
                {
                    iStack_44 = NPDAACGMPPP.mSub_opt_type_list.Length;
                    iVar2 = LGLEDMMHFPE.mSub_opt_type_list.Length;
                    piVar8 = iStack_44;
                }
                else
                {
                    piVar8 = NPDAACGMPPP.mEnchantLevel;
                    uVar4 = Inlined.FUN_024e61bc(piVar8, LGLEDMMHFPE.mEnchantLevel);
                    if (uVar4)
                    {
                        var uStack_120_00 = GStack_188.mSlot;
                        uVar4 = auStack_b8.mSlot.Equals(uStack_120_00);
                        if (!uVar4)
                        {
                            uStack_120_00 = GStack_188.mSlot;
                            iVar2 = auStack_b8.mSlot.CompareTo(uStack_120_00);
                            return iVar2;
                        }
                        var uStack_120_01 = GStack_188.mSetType;
                        uVar4 = auStack_b8.mSetType.Equals(uStack_120_01);
                        if (uVar4)
                        {
                            return 0;
                        }
                        uStack_120_01 = GStack_188.mSetType;
                        iVar2 = auStack_b8.mSetType.CompareTo(uStack_120_01);
                        return iVar2;
                    }
                    iVar2 = LGLEDMMHFPE.mEnchantLevel;
                }
            }
            iVar1 = Inlined.FUN_024e6118(piVar8, iVar2);
            return -(iVar1);
        });
        return this_00;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_EquipSlot this_01;
        EquipmentObj GStack_210;
        EquipmentObj GStack_180;
        EquipmentObj GStack_138;
        EquipmentObj GStack_f0;

        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_EquipSlot>();
        GStack_f0 = this.KODKFCOJMLM[nIndex];
        GStack_138 = GStack_f0;
        this_01.SetData(GStack_138, false, true, () =>
        {
            EquipmentObj GStack_78;

            GStack_78 = this.KODKFCOJMLM[nIndex];
            this.OGNIPKAJKGG = GStack_78;
            this.Refresh();
            return;
        }, 
        () =>
        {
            List<EquipmentObj> this_00;

            this_00 = this.KODKFCOJMLM;
            this_00.RemoveAt(nIndex);
            this.Refresh();
            return;
        });
        GStack_180 = this.KODKFCOJMLM[nIndex];
        var auStack_a8 = GStack_180;
        var auStack_1c8 = this.OGNIPKAJKGG;
        var bVar1 = auStack_a8.Equals(auStack_1c8);
        this_01.SetRelease(bVar1);
        GStack_210 = this.KODKFCOJMLM[nIndex];
        auStack_a8 = GStack_210;
        var auStack_258 = this.OGNIPKAJKGG;
        bVar1 = auStack_a8.Equals(auStack_258);
        this_01.SetSelect(bVar1);
        return;
    }

    public void Refresh()
    {
        int uVar1;
        int NFCBLLCLGHM;
        TableManager pTVar2;
        string pSVar3;
        string IBCMBJBAJOD;
        UI_UPGridReuse this_00;
        UILabel pUVar6;
        int iStack_4c;
        int iStack_48;
        int iStack_44;

        iStack_44 = 0;
        uVar1 = this.KODKFCOJMLM.Count;
        if ((uVar1) == (0))
        {
            this.ClickCancel();
        }
        else
        {
            this_00 = this.OKANNJAGFLH;
            NFCBLLCLGHM = this.KODKFCOJMLM.Count;
            this_00.UpdateSlotDatas(NFCBLLCLGHM);
            if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
            {
                pUVar6 = this.IJNGANLJIPE;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0149");
                iStack_4c = this.KODKFCOJMLM.Count;
                var pMVar5 = UtilityClass.StrFormat(pSVar3, iStack_4c);
                pUVar6.text = pMVar5;
                pUVar6 = this.PMMGHCAMOFN;
                iStack_44 = this.GetPrice();
                pSVar3 = Inlined.FUN_024e6208(iStack_44, "N0");
                pTVar2 = TableManager.Instance;
                IBCMBJBAJOD = pTVar2.GetDescription("guardianmanage_0137");
            }
            else
            {
                if ((this.LLADDCOAGMM) != (0))
                {
                    return;
                }
                pUVar6 = this.IJNGANLJIPE;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0079");
                iStack_48 = this.KODKFCOJMLM.Count;
                pSVar3 = UtilityClass.StrFormat(pSVar3, iStack_48);
                pUVar6.text = pSVar3;
                pUVar6 = this.PMMGHCAMOFN;
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0075");
                iStack_44 = this.GetPrice();
                IBCMBJBAJOD = Inlined.FUN_024e6208(iStack_44, "N0");
            }
            pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pSVar3, IBCMBJBAJOD);
            pUVar6.text = pSVar3;
        }
        return;
    }

    public void Dismantle()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_02;
        CommonMessageBox this_03;
        TableManager pTVar4;
        string NIALLLEJJJA;
        object IPJKHGDPJFJ;
        string pSVar5;
        string AHFAENKFOJE;
        List<EquipmentObj> this_05;
        int index;
        EquipmentObj GStack_a8;
        int iStack_54;

        iVar2 = this.GetPrice();
        iStack_54 = iVar2;
        bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar2);
        if (bVar1)
        {
            var pOVar3 = new List<int>();
            var nUids = pOVar3;
            index = 0;
            while (true)
            {
                iVar2 = this.KODKFCOJMLM.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pOVar3 = nUids;
                GStack_a8 = this.KODKFCOJMLM[index];
                pOVar3.Add(GStack_a8.mUID);
                index = (index) + (1);
            }
            Action act = () =>
            {
                NetworkManager this_00;
                HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
                List<int> KCELJOACHOP;

                this_00 = NetworkManager.Instance;
                KCELJOACHOP = nUids;
                BMNGCPCMGPJ = new(KCELJOACHOP);
                this_00.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
                {
                    bool bVar2;
                    int iVar3;
                    List<ItemObj> this_00;
                    List<ItemObj> this_01;
                    List<object> this_02;
                    Dictionary<string, object> GDCDAPAAKAG_00;
                    ItemObj item;
                    UserInfo pUVar4;
                    ItemObj item_00;
                    UIManager pUVar5;
                    UI_Refinery_Dismantle_Result this_03;
                    List<object> MGJDLBKDBCA;
                    UI_Refinery_Dismantle this_04;
                    int index;

                    this_00 = new();
                    this_01 = new();
                    bVar2 = GDCDAPAAKAG.ContainsKey("reward_item");
                    if (bVar2)
                    {
                        this_02 = GDCDAPAAKAG["reward_item"] as List<object>;
                        if (0 < this_02.Count)
                        {
                            index = 0;
                            do
                            {
                                GDCDAPAAKAG_00 = this_02[index] as Dictionary<string, object>;
                                item = ServerObjectParser.ParseItemObj(GDCDAPAAKAG_00);
                                this_00.Add(item);
                                pUVar4 = UserInfo.Instance;
                                item_00 = pUVar4.GetItemObj(item.mId);
                                this_01.Add(item_00);
                                pUVar4 = UserInfo.Instance;
                                pUVar4.UpdateItem(item);
                                index = (index) + (1);
                                iVar3 = this_02.Count;
                            } while ((index) < (iVar3));
                        }
                    }
                    pUVar5 = UIManager.Instance;
                    this_03 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result) as UI_Refinery_Dismantle_Result;
                    this_03.SetData(this_01, this_00);
                    bVar2 = GDCDAPAAKAG.ContainsKey("equipment_list");
                    if (bVar2)
                    {
                        MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                        pUVar4 = UserInfo.Instance;
                        pUVar4.UpdateEquipmentList(MGJDLBKDBCA);
                    }
                    pUVar5 = UIManager.Instance;
                    this_04 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle) as UI_Refinery_Dismantle;
                    bVar2 = this_04 != null;
                    if (bVar2)
                    {
                        this_04.SetData();
                    }
                    var this_05 = this.KPLNMFKMJKE;
                    if ((this_05) != (null))
                    {
                        this_05.Invoke();
                    }
                    this.ClickCancel();
                    return;
                }, true);
                return;
            };
            this_05 = this.KODKFCOJMLM;
            bVar1 = this_05.Exists((LGMPNDOONNL) =>
            {
                if ((4) < (LGMPNDOONNL.mGrade))
                {
                    return true;
                }
                return (2) < (LGMPNDOONNL.mSub_opt_value_list.Length);
            });
            this_02 = UserInfo.Instance;
            iVar2 = this_02.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
            if ((iStack_54) <= (iVar2))
            {
                if (!(bVar1))
                {
                    if ((act) != (null))
                    {
                        act.Invoke();
                        return;
                    }
                }
                this_03 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                NIALLLEJJJA = pTVar4.GetDescription("refinery_0022");
                IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_54, "N0");
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("guardianmanage_0137");
                pSVar5 = UtilityClass.StrFormat_1("{0} {1}", IPJKHGDPJFJ, pSVar5);
                pTVar4 = TableManager.Instance;
                if ((pTVar4) != (null))
                {
                    AHFAENKFOJE = pTVar4.GetDescription("common0003");
                    if ((this_03) != (null))
                    {
                        this_03.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar5, AHFAENKFOJE, (IHDIMAPMCNH) =>
                        {
                            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            act.Invoke();
                            return;
                        });
                        return;
                    }
                }
            }
        }
        UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
        return;
    }

    public int GetPrice()
    {
        int iVar1;
        bool uVar4;
        int iVar6;
        int iVar7;
        EquipmentObj GStack_1c8;
        EquipmentObj GStack_138;
        EquipmentObj GStack_f0;

        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            iVar7 = 0;
            iVar6 = 0;
            while (true)
            {
                iVar1 = this.KODKFCOJMLM.Count;
                if ((iVar1) <= (iVar7))
                {
                    break;
                }
                GStack_f0 = this.KODKFCOJMLM[iVar7];
                GStack_138 = GStack_f0;
                iVar1 = UIUtilityClass.GetEquipPrice(GStack_138);
                iVar6 = (iVar1) + (iVar6);
                iVar7 = (iVar7) + (1);
            }
        }
        else
        {
            iVar6 = 0;
            if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
            {
                iVar7 = 0;
                iVar6 = 0;
                while (true)
                {
                    iVar1 = this.KODKFCOJMLM.Count;
                    if ((iVar1) <= (iVar7))
                    {
                        break;
                    }
                    GStack_f0 = this.KODKFCOJMLM[iVar7];
                    var auStack_a8 = GStack_f0;
                    uVar4 = auStack_a8.Equals(new EquipmentObj());
                    if (!uVar4)
                    {
                        GStack_f0 = this.KODKFCOJMLM[iVar7];
                        GStack_1c8 = GStack_f0;
                        iVar1 = UIUtilityClass.GetEquipDismantlePrice(GStack_1c8);
                        iVar6 = (iVar1) + (iVar6);
                    }
                    iVar7 = (iVar7) + (1);
                }
            }
        }
        return iVar6;
    }

    public void Sell()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        CommonMessageBox pCVar5;
        TableManager pTVar6;
        string pSVar7;
        string pSVar8;
        string pSVar9;
        List<EquipmentObj> this_03;
        int index;
        EquipmentObj GStack_a0;
        int iStack_54;

        iStack_54 = 0;
        iStack_54 = this.GetPrice();
        var pOVar4 = new List<int>();
        var nUids = pOVar4;
        index = 0;
        while (true)
        {
            iVar2 = this.KODKFCOJMLM.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            pOVar4 = nUids;
            GStack_a0 = this.KODKFCOJMLM[index];
            pOVar4.Add(GStack_a0.mUID);
            index = (index) + (1);
        }
        this_03 = this.KODKFCOJMLM;
        bVar1 = this_03.Exists((LGMPNDOONNL) =>
        {
            if ((4) < (LGMPNDOONNL.mGrade))
            {
                return true;
            }
            return (2) < (LGMPNDOONNL.mSub_opt_value_list.Length);
        });
        this_00 = UserInfo.Instance;
        iVar2 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
        if (((iStack_54) + (iVar2)) < (999999999))
        {
            Action act = () =>
            {
                NetworkManager this_00;
                HttpData_SellEquipment BMNGCPCMGPJ;
                List<int> KCELJOACHOP;

                this_00 = NetworkManager.Instance;
                KCELJOACHOP = nUids;
                BMNGCPCMGPJ = new(KCELJOACHOP);
                this_00.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
                {
                    UIManager pUVar2;
                    List<object> MGJDLBKDBCA;

                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
                    MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                    var this_00 = UserInfo.Instance;
                    this_00.UpdateEquipmentList(MGJDLBKDBCA);
                    var this_01 = this.KPLNMFKMJKE;
                    this_01.Invoke();
                    this.ClickCancel();
                    return;
                }, true);
                return;
            };
            if (bVar1)
            {
                pCVar5 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("equip_sell06");
                pTVar6 = TableManager.Instance;
                pSVar8 = pTVar6.GetDescription("guardianmanage_0075");
                var pOVar3 = Inlined.FUN_024e6208(iStack_54, "N0");
                pSVar8 = UtilityClass.StrFormat_1("{0} {1}", pSVar8, pOVar3);
                pTVar6 = TableManager.Instance;
                pSVar9 = pTVar6.GetDescription("common0003");
                pCVar5.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar7, pSVar8, pSVar9, (IHDIMAPMCNH) =>
                {
                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    act.Invoke();
                    return;
                });
            }
            else
            {
                act.Invoke();
            }
        }
        else
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("equip_sell07");
            pTVar6 = TableManager.Instance;
            pSVar8 = pTVar6.GetDescription("common0003");
            pSVar9 = string.Empty;
            pCVar5.ShowOk(pSVar7, pSVar9, pSVar8, (_) => { });
        }
        return;
    }
}