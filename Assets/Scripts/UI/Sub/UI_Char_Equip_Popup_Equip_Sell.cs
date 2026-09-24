using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Equip_Sell : BaseSubUI
{
    private Dictionary<int, UIToggle> CHBCLNIDENB;
    private List<GameDefine.EquipmentObj> IJLDPODKIHM;
    private List<GameDefine.EquipmentObj> DNEAOKOIHPP;
    private List<GameDefine.EquipmentObj> NKKKABKOGCE;
    private List<GameDefine.EquipmentObj> NABDGHBOFIP;
    private List<GameDefine.EquipmentObj> HGMEKNJOBPI;
    private List<GameDefine.EquipmentObj> PFPCJGOHDFP;
    private List<Predicate<GameDefine.EquipmentObj>> BIMDJDBGDJC;
    private List<Predicate<GameDefine.EquipmentObj>> CMDCMDKBMEB;
    private List<Predicate<GameDefine.EquipmentObj>> ANNALGAHPHJ;
    private List<Predicate<GameDefine.EquipmentObj>> IGAMIBFLJEJ;
    private List<Predicate<GameDefine.EquipmentObj>> NMEKPNMGBCP;
    private GameObject DKNHFFOAHLN;
    private BoxCollider LNCIKHDGKGG;
    private UIButton AEAFBGALOHI;
    private UILabel BPIKFJCLKGL;
    private UILabel GHKNPHLOIIC;
    private const int BEHFNDLGOPJ = 17;
    private const int EGIFFEDFLKE = 0;
    private const int PPACEPCIKBG = 5;
    private const int POGDBOPABGC = 6;
    private const int BGOAJPGOMLE = 11;
    private const int CCPCFJHGJHD = 12;
    private const int HDCEGDOOCMG = 16;
    private const int JFPKPKHFKJD = 17;
    private const int DMDKPBODNEI = 28;
    private const int JLNCCMMFGNG = 29;
    private const int OCDIIAMKDLB = 30;
    private eSTATE LLADDCOAGMM;

    public enum eSTATE
    {
        SELL = 0,
        DISMANTLE = 1
    }

    public void Init(UI_Char_Equip_Popup_Equip_Sell.eSTATE DJGCFHHJPLL)
    {
        int key;
        bool bVar1;
        int iVar2;
        Transform pTVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UIButton pUVar8;
        UIButton pUVar10;
        GameObject pGVar11;
        UIToggle this_01;
        UISprite DECODEPLDBM;
        string ppSVar15;
        List<EventDelegate> pLVar17;
        int iVar18;
        int iStack_64;

        this.LLADDCOAGMM = DJGCFHHJPLL;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Tween");
        if ((DJGCFHHJPLL) == (eSTATE.SELL))
        {
            pTVar4 = pTVar3.Find("Base/Title/Label");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("guardianmanage_0238");
            pUVar5.text = pSVar7;
            pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Equip_Sell_Button_Sell/Label_Sell");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("common0016");
            pUVar5.text = pSVar7;
            pTVar4 = pTVar3.Find("Group_Total/Label_Text02");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            ppSVar15 = "equip_sell05";
            pSVar7 = pTVar6.GetDescription(ppSVar15);
            pUVar5.text = pSVar7;
        }
        else if (DJGCFHHJPLL == eSTATE.DISMANTLE)
        {
            pTVar4 = pTVar3.Find("Base/Title/Label");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("equip_item_1000");
            pUVar5.text = pSVar7;
            pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Equip_Sell_Button_Sell/Label_Sell");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("guardianmanage_0134");
            pUVar5.text = pSVar7;
            pTVar4 = pTVar3.Find("Group_Total/Label_Text02");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            ppSVar15 = "refinery_0021";
            pSVar7 = pTVar6.GetDescription(ppSVar15);
            pUVar5.text = pSVar7;
        }
        pTVar4 = pTVar3.Find("Group_Total/Label_Text01");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("equip_sell04");
        pUVar5.text = pSVar7;
        pTVar4 = pTVar3.Find("Group_Total/Label_Text01/Label_Num");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.BPIKFJCLKGL = pUVar5;
        pTVar4 = pTVar3.Find("Group_Total/Label_Text02/Label_Num");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.GHKNPHLOIIC = pUVar5;
        pTVar4 = pTVar3.Find("Base/Btn_x");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar8.onClick;
        EventDelegate.Set(pLVar17, this.ClickClose);
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Equip_Sell_Button_Sell");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        this.AEAFBGALOHI = pUVar10;
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Equip_Sell_Button_Sell");
        var pUVar8_00 = pTVar4.GetComponent<BoxCollider>();
        this.LNCIKHDGKGG = pUVar8_00;
        if ((DJGCFHHJPLL) == (eSTATE.SELL))
        {
            pLVar17 = this.AEAFBGALOHI.onClick;
            EventDelegate.Set(pLVar17, this.SellChosenItem);
        }
        else
        {
            if ((DJGCFHHJPLL) == (eSTATE.DISMANTLE))
            {
                pLVar17 = this.AEAFBGALOHI.onClick;
                EventDelegate.Set(pLVar17, this.DismantleChosenItem);
            }
        }
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Equip_Sell_Button_Sell/Dim");
        pGVar11 = pTVar4.gameObject;
        this.DKNHFFOAHLN = pGVar11;
        pTVar3 = pTVar3.Find("Group_Check_List/Group_List");
        this.CHBCLNIDENB.Clear();
        iVar18 = -(0x1c);
        do
        {
            key = (iVar18) + (0x1c);
            iVar2 = pTVar3.childCount;
            if ((iVar2) <= (key))
            {
                pUVar5 = this.BPIKFJCLKGL;
                iStack_64 = this.PFPCJGOHDFP.Count;
                pSVar7 = UtilityClass.StrFormat("{0}", iStack_64);
                pUVar5.text = pSVar7;
                this.GHKNPHLOIIC.text = "0";
                this.Load();
                return;
            }
            iStack_64 = (iVar18) + (0x1d);
            pSVar7 = string.Format("Toggle{0:D2}", iStack_64);
            pTVar4 = pTVar3.Find(pSVar7);
            var pOVar12 = pTVar4.GetComponent<UIToggle>();
            var toggle = pOVar12;
            bVar1 = this.CHBCLNIDENB.ContainsKey(key);
            if (bVar1)
            {
                pOVar12 = toggle;
                this_01 = this.CHBCLNIDENB[key];
                bVar1 = this_01.value;
                pOVar12.value = bVar1;
            }
            else
            {
                var pOVar12_00 = this.CHBCLNIDENB;
                pOVar12_00.Add(key, toggle);
            }
            var pPVar13 = this.GetPredicate(key);
            var searchPredicate = pPVar13;
            if ((key) < (6))
            {
                var GKMEFHBPPKM = toggle.onChange;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    Transform this_00;
                    string OOMKOGPHJGG;
                    List<Predicate<EquipmentObj>> pLVar2;

                    bVar1 = toggle.value;
                    pLVar2 = this.BIMDJDBGDJC;
                    if (bVar1)
                    {
                        bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                        if (!(bVar1))
                        {
                            pLVar2 = this.BIMDJDBGDJC;
                            var this_02 = searchPredicate;
                            pLVar2.Add(this_02);
                        }
                    }
                    else
                    {
                        bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                        if (bVar1)
                        {
                            pLVar2 = this.BIMDJDBGDJC;
                            var this_02 = searchPredicate;
                            pLVar2.Remove(this_02);
                        }
                    }
                    this.CheckItemData();
                    this_00 = toggle.transform;
                    OOMKOGPHJGG = this_00.name;
                    bVar1 = toggle.value;
                    this.Save(OOMKOGPHJGG, bVar1);
                    return;
                });
            }
            else
            {
                if ((key) < (0xc))
                {
                    var GKMEFHBPPKM = toggle.onChange;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        bool bVar1;
                        Transform this_00;
                        string OOMKOGPHJGG;
                        List<Predicate<EquipmentObj>> pLVar2;

                        bVar1 = toggle.value;
                        pLVar2 = this.CMDCMDKBMEB;
                        if (bVar1)
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (!(bVar1))
                            {
                                pLVar2 = this.CMDCMDKBMEB;
                                var this_02 = searchPredicate;
                                pLVar2.Add(this_02);
                            }
                        }
                        else
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (bVar1)
                            {
                                pLVar2 = this.CMDCMDKBMEB;
                                var this_02 = searchPredicate;
                                pLVar2.Remove(this_02);
                            }
                        }
                        this.CheckItemData();
                        this_00 = toggle.transform;
                        OOMKOGPHJGG = this_00.name;
                        bVar1 = toggle.value;
                        this.Save(OOMKOGPHJGG, bVar1);
                        return;
                    });
                }
                else if ((key) < (0x11))
                {
                    pTVar4 = toggle.transform;
                    pTVar4 = pTVar4.Find("Background/Label_Num");
                    pUVar5 = pTVar4.GetComponent<UILabel>();
                    pTVar6 = TableManager.Instance;
                    iStack_64 = (iVar18) + (0x11);
                    pSVar7 = string.Format("equipment_quality_{0:D4}", iStack_64);
                    pSVar7 = pTVar6.GetDescription(pSVar7);
                    pUVar5.text = pSVar7;
                    var GKMEFHBPPKM = toggle.onChange;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        bool bVar1;
                        Transform this_00;
                        string OOMKOGPHJGG;
                        List<Predicate<EquipmentObj>> pLVar2;

                        bVar1 = toggle.value;
                        pLVar2 = this.ANNALGAHPHJ;
                        if (bVar1)
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (!(bVar1))
                            {
                                pLVar2 = this.ANNALGAHPHJ;
                                var this_02 = searchPredicate;
                                pLVar2.Add(this_02);
                            }
                        }
                        else
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (bVar1)
                            {
                                pLVar2 = this.ANNALGAHPHJ;
                                var this_02 = searchPredicate;
                                pLVar2.Remove(this_02);
                            }
                        }
                        this.CheckItemData();
                        this_00 = toggle.transform;
                        OOMKOGPHJGG = this_00.name;
                        bVar1 = toggle.value;
                        this.Save(OOMKOGPHJGG, bVar1);
                        return;
                    });
                }
                else if ((key) < (0x1d))
                {
                    pTVar4 = toggle.transform;
                    pTVar4 = pTVar4.Find("Background/Icon");
                    DECODEPLDBM = pTVar4.GetComponent<UISprite>();
                    UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, (EEQUIPMENT_SET_TYPE)((iVar18) + (0xd))); // (iVar18) + (0x10d)???? -- i suspect +0xd since the inner func clamps to 0xff
                    var GKMEFHBPPKM = toggle.onChange;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        bool bVar1;
                        Transform this_00;
                        string OOMKOGPHJGG;
                        List<Predicate<EquipmentObj>> pLVar2;

                        bVar1 = toggle.value;
                        pLVar2 = this.IGAMIBFLJEJ;
                        if (bVar1)
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (!(bVar1))
                            {
                                pLVar2 = this.IGAMIBFLJEJ;
                                var this_02 = searchPredicate;
                                pLVar2.Add(this_02);
                            }
                        }
                        else
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (bVar1)
                            {
                                pLVar2 = this.IGAMIBFLJEJ;
                                var this_02 = searchPredicate;
                                pLVar2.Remove(this_02);
                            }
                        }
                        this.CheckItemData();
                        this_00 = toggle.transform;
                        OOMKOGPHJGG = this_00.name;
                        bVar1 = toggle.value;
                        this.Save(OOMKOGPHJGG, bVar1);
                        return;
                    });
                }
                else if ((key) < (0x1f))
                {
                    pTVar4 = toggle.transform;
                    pTVar4 = pTVar4.Find("Background/Label_Num");
                    pUVar5 = pTVar4.GetComponent<UILabel>();
                    pTVar6 = TableManager.Instance;
                    iStack_64 = iVar18;
                    pSVar7 = string.Format("equip_main_option_{0:D2}", iStack_64);
                    pSVar7 = pTVar6.GetDescription(pSVar7);
                    pUVar5.text = pSVar7;
                    var GKMEFHBPPKM = toggle.onChange;
                    EventDelegate.Set(GKMEFHBPPKM, () =>
                    {
                        bool bVar1;
                        Transform this_00;
                        string OOMKOGPHJGG;
                        List<Predicate<EquipmentObj>> pLVar2;

                        bVar1 = toggle.value;
                        pLVar2 = this.NMEKPNMGBCP;
                        if (bVar1)
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (!(bVar1))
                            {
                                pLVar2 = this.NMEKPNMGBCP;
                                var this_02 = searchPredicate;
                                pLVar2.Add(this_02);
                            }
                        }
                        else
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (bVar1)
                            {
                                pLVar2 = this.NMEKPNMGBCP;
                                var this_02 = searchPredicate;
                                pLVar2.Remove(this_02);
                            }
                        }
                        this.CheckItemData();
                        this_00 = toggle.transform;
                        OOMKOGPHJGG = this_00.name;
                        bVar1 = toggle.value;
                        this.Save(OOMKOGPHJGG, bVar1);
                        return;
                    });
                }
            }
            iVar18 = (iVar18) + (1);
        } while (true);
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public UI_Char_Equip_Popup_Equip_Sell()
    {
        Dictionary<int, UIToggle> this_00;
        List<EquipmentObj> pLVar1;
        List<Predicate<EquipmentObj>> pLVar2;

        this_00 = new();
        this.CHBCLNIDENB = this_00;
        pLVar1 = new();
        this.IJLDPODKIHM = pLVar1;
        pLVar1 = new();
        this.DNEAOKOIHPP = pLVar1;
        pLVar1 = new();
        this.NKKKABKOGCE = pLVar1;
        pLVar1 = new();
        this.NABDGHBOFIP = pLVar1;
        pLVar1 = new();
        this.HGMEKNJOBPI = pLVar1;
        pLVar1 = new();
        this.PFPCJGOHDFP = pLVar1;
        pLVar2 = new();
        this.BIMDJDBGDJC = pLVar2;
        pLVar2 = new();
        this.CMDCMDKBMEB = pLVar2;
        pLVar2 = new();
        this.ANNALGAHPHJ = pLVar2;
        pLVar2 = new();
        this.IGAMIBFLJEJ = pLVar2;
        pLVar2 = new();
        this.NMEKPNMGBCP = pLVar2;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell);
        return;
    }

    public void DismantleChosenItem()
    {
        int iVar2;
        UIManager this_00;
        UI_Char_Equip_Popup_Equip_Sell_List this_01;
        List<EquipmentObj> HCHCKCGKCCE;

        iVar2 = this.PFPCJGOHDFP.Count;
        if ((iVar2) < (1))
        {
            return;
        }
        this_00 = UIManager.Instance;
        if ((this_00) != (null))
        {
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell_List) as UI_Char_Equip_Popup_Equip_Sell_List;
            HCHCKCGKCCE = this.PFPCJGOHDFP;
            this_01.Init(HCHCKCGKCCE, UI_Char_Equip_Popup_Equip_Sell_List.eSTATE.DISMANTLE, () =>
            {
                this.PFPCJGOHDFP.Clear();
                this.CheckItemData();
                return;
            });
            return;
        }
    }

    public Predicate<EquipmentObj> GetPredicate(int LCGDOCKGKMG)
    {
        var idx = LCGDOCKGKMG;

        if ((LCGDOCKGKMG) == (0))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.WEAPON);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.WEAPON))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            };
        }
        if ((LCGDOCKGKMG) == (1))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.ARMOR);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.ARMOR))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            }; ;
        }
        if ((LCGDOCKGKMG) == (2))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.SHIELD);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.SHIELD))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            }; ;
        }
        if ((LCGDOCKGKMG) == (3))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.GLOVEDS);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.GLOVEDS))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            }; ;
        }
        if ((LCGDOCKGKMG) == (4))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.NECTLACE);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.NECTLACE))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            }; ;
        }
        if ((LCGDOCKGKMG) == (5))
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;
                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (bVar2) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.RING);
                if ((!(bVar2)) && ((BGPFPBHEKJL.mSlot) == EEQUIPMENT_SLOT.RING))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            }; ;
        }
        if ((LCGDOCKGKMG) < (6) || (0xb) < (LCGDOCKGKMG))
        {
            if ((0xb) < (LCGDOCKGKMG))
            {
                if ((LCGDOCKGKMG) < (0x11))
                {
                    return (BGPFPBHEKJL) =>
                    {
                        bool bVar1;
                        TableManager this_00;
                        int[] pIVar2;

                        this_00 = TableManager.Instance;
                        if ((this_00) != (null))
                        {
                            bVar1 = this_00.IsBlockedFunctionControl("309006");
                            pIVar2 = BGPFPBHEKJL.mSub_opt_value_list;
                            if (bVar1)
                            {
                                bVar1 = ((idx) + (-(0xc))) == (pIVar2.Length);
                            }
                            else
                            {
                                if (((idx) + (-(0xc))) == (pIVar2.Length))
                                {
                                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                                }
                                else
                                {
                                    bVar1 = false;
                                }
                            }
                            return bVar1;
                        }
                        return false;
                    };
                }
            }
            if ((0x10) < (LCGDOCKGKMG))
            {
                if ((LCGDOCKGKMG) < (0x1d))
                {
                    return (BGPFPBHEKJL) =>
                    {
                        bool bVar2;
                        TableManager pTVar3;
                        EquipmentMainStr GStack_a8;

                        pTVar3 = TableManager.Instance;
                        bVar2 = pTVar3.IsBlockedFunctionControl("309006");
                        if (bVar2)
                        {
                            pTVar3 = TableManager.Instance;
                            GStack_a8 = pTVar3.GetEquipmentMainTable(BGPFPBHEKJL.mID);
                            bVar2 = (GStack_a8.mSetType) == (EEQUIPMENT_SET_TYPE)(idx - 15);
                        }
                        else
                        {
                            pTVar3 = TableManager.Instance;
                            GStack_a8 = pTVar3.GetEquipmentMainTable(BGPFPBHEKJL.mID);
                            if ((GStack_a8.mSetType) == (EEQUIPMENT_SET_TYPE)(idx - 15))
                            {
                                bVar2 = (BGPFPBHEKJL.mIsLock) == (0);
                            }
                            else
                            {
                                bVar2 = false;
                            }
                        }
                        return bVar2;
                    };
                }
            }
            if ((LCGDOCKGKMG) == (0x1d))
            {
                return (BGPFPBHEKJL) =>
                {
                    bool bVar1;
                    TableManager this_00;

                    this_00 = TableManager.Instance;
                    bVar1 = this_00.IsBlockedFunctionControl("309006");
                    var uVar2 = BGPFPBHEKJL.mMain_opt_type;
                    if (bVar1)
                    {
                        if (uVar2 >= EEQUIPMENT_STAT_TYPE.ATTACK_RATE)
                        {
                            bVar1 = new EEQUIPMENT_STAT_TYPE[] { 
                                EEQUIPMENT_STAT_TYPE.ATTACK_RATE, EEQUIPMENT_STAT_TYPE.DEFENSE_RATE, EEQUIPMENT_STAT_TYPE.HP_RATE, EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE,
                                EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE, EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE, EEQUIPMENT_STAT_TYPE.SPELL_HIT_RATE, EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE
                            }.Contains(uVar2);
                        }
                        else
                        {
                            bVar1 = false;
                        }
                    }
                    else
                    {
                        bVar1 = false;
                        if (new EEQUIPMENT_STAT_TYPE[] {
                                EEQUIPMENT_STAT_TYPE.ATTACK_RATE, EEQUIPMENT_STAT_TYPE.DEFENSE_RATE, EEQUIPMENT_STAT_TYPE.HP_RATE, EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE,
                                EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE, EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE, EEQUIPMENT_STAT_TYPE.SPELL_HIT_RATE, EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE
                            }.Contains(uVar2))
                        {
                            bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                        }
                    }
                    return bVar1;
                };
            }
            else
            {
                if ((LCGDOCKGKMG) == (0x1e))
                {
                    return (BGPFPBHEKJL) =>
                    {
                        bool bVar1;
                        TableManager this_00;

                        this_00 = TableManager.Instance;
                        bVar1 = this_00.IsBlockedFunctionControl("309006");
                        var uVar2 = BGPFPBHEKJL.mMain_opt_type;
                        bool uVar2_00 = false;
                        if (bVar1)
                        {
                            if (uVar2 > EEQUIPMENT_STAT_TYPE.COOPATTACK)
                            {
                                return false;
                            }
                            uVar2_00 = new EEQUIPMENT_STAT_TYPE[] { EEQUIPMENT_STAT_TYPE.ATTACK_RATE, EEQUIPMENT_STAT_TYPE.DEFENSE_RATE, EEQUIPMENT_STAT_TYPE.HP_RATE }.Contains(uVar2);
                        }
                        else
                        {
                            if (uVar2 > EEQUIPMENT_STAT_TYPE.COOPATTACK)
                            {
                                return false;
                            }
                            if (!new EEQUIPMENT_STAT_TYPE[] { EEQUIPMENT_STAT_TYPE.ATTACK_RATE, EEQUIPMENT_STAT_TYPE.DEFENSE_RATE, EEQUIPMENT_STAT_TYPE.HP_RATE, EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE }.Contains(uVar2))
                            {
                                return false;
                            }
                            uVar2_00 = BGPFPBHEKJL.mIsLock != 0;
                        }
                        return !uVar2_00;
                    };
                }
                else
                {
                    return null;
                }
            }
        }
        else
        {
            return (BGPFPBHEKJL) =>
            {
                bool bVar1;
                bool bVar2;
                TableManager this_00;

                this_00 = TableManager.Instance;
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                bVar1 = (BGPFPBHEKJL.mGrade) == ((idx) + (-(5)));
                if (!(bVar2) && ((bVar1) || idx == 11 && BGPFPBHEKJL.mGrade == 60))
                {
                    bVar1 = (BGPFPBHEKJL.mIsLock) == (0);
                }
                return bVar1;
            };
        }
    }

    public void Load()
    {
        bool bVar1;
        LocalPlayerData.Type OMFLOJFMKNO;
        int iVar2;
        string value;
        UIToggle pUVar3;
        SellChosen this_00;
        int iVar4;

        if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
        {
            OMFLOJFMKNO = LocalPlayerData.Type.DISMANTLE_CHOSEN_EQUIP;
        }
        else
        {
            value = string.Empty;
            if ((this.LLADDCOAGMM) != (0))
            {
                goto LAB_00f34c5c;
            }
            OMFLOJFMKNO = LocalPlayerData.Type.SELL_CHOSEN_EQUIP;
        }
        value = LocalPlayerData.GetString(OMFLOJFMKNO);
    LAB_00f34c5c:
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            iVar2 = value.Length;
            if ((0x11) < (iVar2))
            {
                this_00 = JsonUtility.FromJson<SellChosen>(value);
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this_00.mChosenDatas.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        return;
                    }
                    pUVar3 = this.CHBCLNIDENB[iVar4];
                    if ((this_00.mChosenDatas) == (null))
                    {
                        break;
                    }
                    bVar1 = this_00.mChosenDatas[iVar4];
                    pUVar3.value = bVar1;
                    iVar4 = (iVar4) + (1);
                }
            }
        }
        iVar4 = 0;
        while (true)
        {
            pUVar3 = this.CHBCLNIDENB[iVar4];
            if ((pUVar3) == (null))
            {
                break;
            }
            pUVar3.value = false;
            iVar4 = (iVar4) + (1);
            if ((iVar4) == (0x11))
            {
                return;
            }
        }
    }

    public void SellChosenItem()
    {
        int iVar2;
        UIManager this_00;
        UI_Char_Equip_Popup_Equip_Sell_List this_01;
        List<EquipmentObj> HCHCKCGKCCE;

        iVar2 = this.PFPCJGOHDFP.Count;
        if ((iVar2) < (1))
        {
            return;
        }
        this_00 = UIManager.Instance;
        if ((this_00) != (null))
        {
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell_List) as UI_Char_Equip_Popup_Equip_Sell_List;
            HCHCKCGKCCE = this.PFPCJGOHDFP;
            this_01.Init(HCHCKCGKCCE, UI_Char_Equip_Popup_Equip_Sell_List.eSTATE.SELL, () =>
            {
                UIManager this_00;
                UI_Char this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Char;
                this_01.Refresh_1();
                this.PFPCJGOHDFP.Clear();
                this.CheckItemData();
                return;
            });
            return;
        }
    }

    public void CheckItemData()
    {
        bool bVar1;
        int iVar2;
        int uVar3;
        UserInfo this_01;
        EquipmentObj[] collection;
        string pSVar11;
        GameObject this_02;
        UILabel pUVar13;
        Collider this_03;
        List<EquipmentObj> pLVar14;
        List<Predicate<EquipmentObj>> pLVar15;
        int iVar16;
        int iVar17;
        List<EquipmentObj> pLVar18;
        bool uStack_198;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        this.IJLDPODKIHM.Clear();
        List<EquipmentObj> tempList = null;
        pLVar14 = this.IJLDPODKIHM;
        this_01 = UserInfo.Instance;
        collection = this_01.GetUnInstalledEquips(EEQUIPMENT_SET_TYPE.NONE, EEQUIPMENT_SLOT.NONE);
        pLVar14.AddRange(collection);
        uStack_198 = false;
        iVar2 = this.BIMDJDBGDJC.Count;
        if ((iVar2) == (0))
        {
            iVar2 = this.CMDCMDKBMEB.Count;
            if ((iVar2) == (0))
            {
                iVar2 = this.ANNALGAHPHJ.Count;
                if ((iVar2) == (0))
                {
                    iVar2 = this.IGAMIBFLJEJ.Count;
                    if ((iVar2) == (0))
                    {
                        iVar2 = this.NMEKPNMGBCP.Count;
                        uStack_198 = (iVar2) == (0);
                    }
                }
            }
        }
        this.DNEAOKOIHPP.Clear();
        uVar3 = this.BIMDJDBGDJC.Count;
        if (uVar3 == 0 && !uStack_198)
        {
            iVar16 = 0;
            do
            {
                var pPVar5 = this.GetPredicate(iVar16);
                var searchPredicate = pPVar5;
                pLVar15 = this.BIMDJDBGDJC;
                bVar1 = pLVar15.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.BIMDJDBGDJC.Add(searchPredicate);
                }
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (6));
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.BIMDJDBGDJC.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.IJLDPODKIHM;
                var pPVar5 = this.BIMDJDBGDJC[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.DNEAOKOIHPP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.DNEAOKOIHPP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = k + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            this.BIMDJDBGDJC.Clear();
        }
        else
        {
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.BIMDJDBGDJC.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.IJLDPODKIHM;
                var pPVar5 = this.BIMDJDBGDJC[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.DNEAOKOIHPP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.DNEAOKOIHPP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = k + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        this.NKKKABKOGCE.Clear();
        uVar3 = this.CMDCMDKBMEB.Count;
        if (uVar3 == 0 && !uStack_198)
        {
            iVar16 = 6;
            do
            {
                var pPVar5 = this.GetPredicate(iVar16);
                var searchPredicate = pPVar5;
                pLVar15 = this.CMDCMDKBMEB;
                bVar1 = pLVar15.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.CMDCMDKBMEB.Add(searchPredicate);
                }
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (0xc));
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.CMDCMDKBMEB.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.DNEAOKOIHPP;
                var pPVar5 = this.CMDCMDKBMEB[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.NKKKABKOGCE;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.NKKKABKOGCE;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            this.CMDCMDKBMEB.Clear();
        }
        else
        {
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.CMDCMDKBMEB.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.DNEAOKOIHPP;
                var pPVar5 = this.CMDCMDKBMEB[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.NKKKABKOGCE;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.NKKKABKOGCE;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        this.NABDGHBOFIP.Clear();
        uVar3 = this.ANNALGAHPHJ.Count;
        if (uVar3 == 0 && !uStack_198)
        {
            iVar16 = 0xc;
            do
            {
                var pPVar5 = this.GetPredicate(iVar16);
                var searchPredicate = pPVar5;
                pLVar15 = this.ANNALGAHPHJ;
                bVar1 = pLVar15.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.ANNALGAHPHJ.Add(searchPredicate);
                }
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (0x11));
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.ANNALGAHPHJ.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.NKKKABKOGCE;
                var pPVar5 = this.ANNALGAHPHJ[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.NABDGHBOFIP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.NABDGHBOFIP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            this.ANNALGAHPHJ.Clear();
        }
        else
        {
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.ANNALGAHPHJ.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.NKKKABKOGCE;
                var pPVar5 = this.ANNALGAHPHJ[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.NABDGHBOFIP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.NABDGHBOFIP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        this.HGMEKNJOBPI.Clear();
        uVar3 = this.IGAMIBFLJEJ.Count;
        if (uVar3 == 0 && !uStack_198)
        {
            iVar16 = 0x11;
            do
            {
                var pPVar5 = this.GetPredicate(iVar16);
                var searchPredicate = pPVar5;
                pLVar15 = this.IGAMIBFLJEJ;
                bVar1 = pLVar15.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.IGAMIBFLJEJ.Add(searchPredicate);
                }
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (0x1d));
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.IGAMIBFLJEJ.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.NABDGHBOFIP;
                var pPVar5 = this.IGAMIBFLJEJ[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.HGMEKNJOBPI;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.HGMEKNJOBPI;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            this.IGAMIBFLJEJ.Clear();
        }
        else
        {
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.IGAMIBFLJEJ.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.NABDGHBOFIP;
                var pPVar5 = this.IGAMIBFLJEJ[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.HGMEKNJOBPI;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.HGMEKNJOBPI;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        this.PFPCJGOHDFP.Clear();
        uVar3 = this.NMEKPNMGBCP.Count;
        if (uVar3 == 0 && !uStack_198)
        {
            iVar16 = 0x1d;
            do
            {
                var pPVar5 = this.GetPredicate(iVar16);
                var searchPredicate = pPVar5;
                pLVar15 = this.NMEKPNMGBCP;
                bVar1 = pLVar15.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.NMEKPNMGBCP.Add(searchPredicate);
                }
                iVar16 = (iVar16) + (1);
            } while ((iVar16) != (0x1f));
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.NMEKPNMGBCP.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.HGMEKNJOBPI;
                var pPVar5 = this.NMEKPNMGBCP[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.PFPCJGOHDFP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.PFPCJGOHDFP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            this.NMEKPNMGBCP.Clear();
        }
        else
        {
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.NMEKPNMGBCP.Count;
                if ((iVar2) <= (iVar16))
                {
                    break;
                }
                pLVar14 = this.HGMEKNJOBPI;
                var pPVar5 = this.NMEKPNMGBCP[iVar16];
                var pOVar6 = pLVar14.FindAll(pPVar5);
                tempList = pOVar6;
                if ((pOVar6) != (null))
                {
                    iVar17 = 0;
                    while (true)
                    {
                        var k = iVar17;
                        pLVar14 = tempList;
                        iVar2 = pLVar14.Count;
                        if ((iVar2) <= (iVar17))
                        {
                            break;
                        }
                        pLVar14 = this.PFPCJGOHDFP;
                        bVar1 = pLVar14.Exists((LGMPNDOONNL) =>
                        {
                            int iVar1;
                            List<EquipmentObj> this_00;
                            EquipmentObj GStack_78;

                            iVar1 = LGMPNDOONNL.mUID;
                            this_00 = tempList;
                            GStack_78 = this_00[k];
                            return (iVar1) == (GStack_78.mUID);
                        });
                        if (!(bVar1))
                        {
                            pLVar14 = this.PFPCJGOHDFP;
                            pLVar18 = tempList;
                            GStack_f0 = pLVar18[k];
                            GStack_a8 = GStack_f0;
                            pLVar14.Add(GStack_a8);
                        }
                        iVar17 = (k) + (1);
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            iVar17 = 0;
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar17))
                {
                    break;
                }
                GStack_a8 = this.PFPCJGOHDFP[iVar17];
                var aGStack_180 = GStack_a8;
                iVar2 = UIUtilityClass.GetEquipPrice(aGStack_180);
                iVar16 = (iVar2) + (iVar16);
                iVar17 = (iVar17) + (1);
            }
        }
        else if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
        {
            iVar17 = 0;
            iVar16 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar17))
                {
                    break;
                }
                GStack_a8 = this.PFPCJGOHDFP[iVar17];
                var aGStack_180 = GStack_a8;
                iVar2 = UIUtilityClass.GetEquipDismantlePrice(aGStack_180);
                iVar16 = (iVar2) + (iVar16);
                iVar17 = (iVar17) + (1);
            }
        }
        else
        {
            iVar16 = 0;
        }
        pUVar13 = this.BPIKFJCLKGL;
        pSVar11 = UtilityClass.StrFormat("{0}", this.PFPCJGOHDFP.Count);
        pUVar13.text = pSVar11;
        pUVar13 = this.GHKNPHLOIIC;
        pSVar11 = "0";
        if ((iVar16) != (0))
        {
            pSVar11 = UtilityClass.StrFormat("{0:###,###}", iVar16);
        }
        pUVar13.text = pSVar11;
        this_03 = this.LNCIKHDGKGG;
        iVar2 = this.PFPCJGOHDFP.Count;
        this_03.enabled = (0) < (iVar2);
        this_02 = this.DKNHFFOAHLN;
        iVar2 = this.PFPCJGOHDFP.Count;
        if ((this_02) != (null))
        {
            this_02.SetActive((iVar2) == (0));
            return;
        }
    }

    public void Save(string OOMKOGPHJGG, bool DEABNFFNFFF)
    {
        bool bVar1;
        int iVar2;
        LocalPlayerData.Type OMFLOJFMKNO;
        string pSVar3;
        UIToggle pUVar4;
        List<bool> this_00;

        pSVar3 = OOMKOGPHJGG.Remove(0, 6);
        iVar2 = int.Parse(pSVar3);
        bVar1 = this.CHBCLNIDENB.ContainsKey((iVar2) + (-(1)));
        if (bVar1)
        {
            pUVar4 = this.CHBCLNIDENB[(iVar2) + (-(1))];
            pUVar4.value = DEABNFFNFFF;
            this_00 = new();
            var auStack_78 = this.CHBCLNIDENB.GetEnumerator();
            var uVar5 = auStack_78.MoveNext();
            while (uVar5)
            {
                var auVar7 = auStack_78.Current;
                var auStack_88 = auVar7;
                pUVar4 = auStack_88.Value;
                bVar1 = pUVar4.value;
                this_00.Add(bVar1);
                uVar5 = auStack_78.MoveNext();
            }
            var pLStack_48 = this_00;
            if ((this.LLADDCOAGMM) == eSTATE.DISMANTLE)
            {
                pSVar3 = JsonUtility.ToJson(new SellChosen() { mChosenDatas = pLStack_48 });
                OMFLOJFMKNO = LocalPlayerData.Type.DISMANTLE_CHOSEN_EQUIP;
            }
            else
            {
                if ((this.LLADDCOAGMM) != eSTATE.SELL)
                {
                    return;
                }
                pSVar3 = JsonUtility.ToJson(new SellChosen() { mChosenDatas = pLStack_48 });
                OMFLOJFMKNO = LocalPlayerData.Type.SELL_CHOSEN_EQUIP;
            }
            LocalPlayerData.SetData_2(OMFLOJFMKNO, pSVar3);
        }
        else
        {
            LogClass.DebugLog("it doesn't exist value. check this out !! Save function! ", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }
}