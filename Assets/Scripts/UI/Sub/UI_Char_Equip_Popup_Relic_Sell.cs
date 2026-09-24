using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Relic_Sell : BaseSubUI
{
    private Dictionary<int, UIToggle> CHBCLNIDENB;
    private List<GameDefine.EquipmentObj> IJLDPODKIHM;
    private List<GameDefine.EquipmentObj> NABDGHBOFIP;
    private List<GameDefine.EquipmentObj> HGMEKNJOBPI;
    private List<GameDefine.EquipmentObj> PFPCJGOHDFP;
    private List<Predicate<GameDefine.EquipmentObj>> ANNALGAHPHJ;
    private List<Predicate<GameDefine.EquipmentObj>> IGAMIBFLJEJ;
    private List<Predicate<GameDefine.EquipmentObj>> NMEKPNMGBCP;
    private GameObject DKNHFFOAHLN;
    private BoxCollider LNCIKHDGKGG;
    private UIButton AEAFBGALOHI;
    private UILabel BPIKFJCLKGL;
    private UILabel GHKNPHLOIIC;
    private const int BEHFNDLGOPJ = 17;
    private const int JFPKPKHFKJD = 0;
    private const int DMDKPBODNEI = 11;
    private const int CCPCFJHGJHD = 12;
    private const int HDCEGDOOCMG = 16;
    private const int JLNCCMMFGNG = 17;
    private const int OCDIIAMKDLB = 21;
    private eSTATE LLADDCOAGMM;

    public enum eSTATE
    {
        SELL = 0,
        DISMANTLE = 1
    }

    public void Init(eSTATE DJGCFHHJPLL)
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
            pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Relic_Sell_Button_Sell/Label_Sell");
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
            pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Relic_Sell_Button_Sell/Label_Sell");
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
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Relic_Sell_Button_Sell");
        pUVar10 = pTVar4.GetComponent<UIButton>();
        this.AEAFBGALOHI = pUVar10;
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Relic_Sell_Button_Sell");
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
        pTVar4 = pTVar3.Find("UI_Char_Equip_Popup_Relic_Sell_Button_Sell/Dim");
        pGVar11 = pTVar4.gameObject;
        this.DKNHFFOAHLN = pGVar11;
        pTVar3 = pTVar3.Find("Group_Check_List/Group_List");
        this.CHBCLNIDENB.Clear();
        iVar18 = -(6);
        do
        {
            key = (iVar18) + (6);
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
            iStack_64 = (iVar18) + (7);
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
                this.CHBCLNIDENB.Add(key, toggle);
            }
            var pPVar13 = this.GetPredicate(key);
            var searchPredicate = pPVar13;
            if (iVar18 >= 6 && iVar18 < 11)
            {
                pTVar4 = toggle.transform;
                pTVar4 = pTVar4.Find("Background/Label_Num");
                pUVar5 = pTVar4.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                iStack_64 = (iVar18) + (-(5));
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
            else
            {
                if ((key) < (0xc))
                {
                    pTVar4 = toggle.transform;
                    pTVar4 = pTVar4.Find("Background/Icon");
                    DECODEPLDBM = pTVar4.GetComponent<UISprite>();
                    UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, ((EEQUIPMENT_SET_TYPE)iVar18) + 8);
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
                                var match = searchPredicate;
                                pLVar2.Add(match);
                            }
                        }
                        else
                        {
                            bVar1 = pLVar2.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                            if (bVar1)
                            {
                                pLVar2 = this.IGAMIBFLJEJ;
                                var match = searchPredicate;
                                pLVar2.Remove(match);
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
                if (iVar18 >= 11 && iVar18 < 16)
                {
                    pTVar4 = toggle.transform;
                    pTVar4 = pTVar4.Find("Background/Label_Num");
                    pUVar5 = pTVar4.GetComponent<UILabel>();
                    pTVar6 = TableManager.Instance;
                    iStack_64 = iVar18;
                    pSVar7 = string.Format("equip_sell{0:D2}", iStack_64);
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

    public UI_Char_Equip_Popup_Relic_Sell()
    {
        Dictionary<int, UIToggle> this_00;
        List<EquipmentObj> pLVar1;
        List<Predicate<EquipmentObj>> pLVar2;

        this_00 = new();
        this.CHBCLNIDENB = this_00;
        pLVar1 = new();
        this.IJLDPODKIHM = pLVar1;
        pLVar1 = new();
        this.NABDGHBOFIP = pLVar1;
        pLVar1 = new();
        this.HGMEKNJOBPI = pLVar1;
        pLVar1 = new();
        this.PFPCJGOHDFP = pLVar1;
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
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Sell);
        return;
    }

    public void DismantleChosenItem()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_02;
        CommonMessageBox this_03;
        TableManager pTVar7;
        string NIALLLEJJJA;
        string pSVar9;
        string AHFAENKFOJE;
        int OIBALPNOHPD;
        int iVar11;
        List<EquipmentObj> this_05;
        EquipmentObj GStack_180;

        iVar2 = this.PFPCJGOHDFP.Count;
        if ((0) < (iVar2))
        {
            iVar11 = 0;
            OIBALPNOHPD = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar11))
                {
                    break;
                }
                var GStack_f0 = this.PFPCJGOHDFP[iVar11];
                var auStack_a8 = GStack_f0;
                var uVar4 = auStack_a8.Equals(new EquipmentObj());
                if (!uVar4)
                {
                    GStack_f0 = this.PFPCJGOHDFP[iVar11];
                    GStack_180 = GStack_f0;
                    iVar2 = UIUtilityClass.GetEquipDismantlePrice(GStack_180);
                    OIBALPNOHPD = (iVar2) + (OIBALPNOHPD);
                }
                iVar11 = (iVar11) + (1);
            }
            bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
            if (bVar1)
            {
                var pOVar6 = new List<int>();
                var nUids = pOVar6;
                iVar11 = 0;
                while (true)
                {
                    iVar2 = this.PFPCJGOHDFP.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        break;
                    }
                    pOVar6 = nUids;
                    var GStack_f0 = this.PFPCJGOHDFP[iVar11];
                    pOVar6.Add(GStack_f0.mUID);
                    iVar11 = (iVar11) + (1);
                }
                Action act = () =>
                {
                    NetworkManager this_00;
                    HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
                    List<int> KCELJOACHOP;

                    this_00 = NetworkManager.Instance;
                    KCELJOACHOP = nUids;
                    BMNGCPCMGPJ = new(KCELJOACHOP);
                    this_00.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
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
                        this.PFPCJGOHDFP.Clear();
                        this.CheckItemData();
                        pUVar5 = UIManager.Instance;
                        this_04 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle) as UI_Refinery_Dismantle;
                        bVar2 = this_04 != null;
                        if (bVar2)
                        {
                            this_04.SetData();
                        }
                        return;
                    }, true);
                    return;
                };
                this_05 = this.PFPCJGOHDFP;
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
                if ((OIBALPNOHPD) <= (iVar2))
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
                    pTVar7 = TableManager.Instance;
                    NIALLLEJJJA = pTVar7.GetDescription("refinery_0022");
                    pTVar7 = TableManager.Instance;
                    pSVar9 = pTVar7.GetDescription("guardianmanage_0137");
                    pSVar9 = UtilityClass.StrFormat_1("{0} {1}", OIBALPNOHPD, pSVar9);
                    pTVar7 = TableManager.Instance;
                    if ((pTVar7) != (null))
                    {
                        AHFAENKFOJE = pTVar7.GetDescription("common0003");
                        if ((this_03) != (null))
                        {
                            this_03.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar9, AHFAENKFOJE, (IHDIMAPMCNH) =>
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
        }
        return;
    }

    public Predicate<EquipmentObj> GetPredicate(int LCGDOCKGKMG)
    {
        var idx = LCGDOCKGKMG;
        if ((LCGDOCKGKMG) < (0xc) || (0x10) < (LCGDOCKGKMG))
        {
            if ((-(1)) < (LCGDOCKGKMG))
            {
                if ((LCGDOCKGKMG) < (0xc))
                {
                    return (BGPFPBHEKJL) =>
                    {
                        TableManager this_00;
                        EquipmentMainStr GStack_98;
                        this_00 = TableManager.Instance;
                        GStack_98 = this_00.GetEquipmentMainTable(BGPFPBHEKJL.mID);
                        return (GStack_98.mSetType) == ((EEQUIPMENT_SET_TYPE)(idx) + (2));
                    };
                }
            }
            if ((0x10) < (LCGDOCKGKMG))
            {
                if ((LCGDOCKGKMG) < (0x16))
                {
                    return (BGPFPBHEKJL) =>
                    {
                        TableManager this_00;
                        EquipmentMainStr GStack_98;
                        this_00 = TableManager.Instance;
                        GStack_98 = this_00.GetEquipmentMainTable(BGPFPBHEKJL.mID);
                        return (GStack_98.mSkill_id) == ((idx) + (0x4dfb));
                    };
                }
            }
            return (BGPFPBHEKJL) =>
            {
                TableManager this_00;
                EquipmentMainStr GStack_88;

                this_00 = TableManager.Instance;
                GStack_88 = this_00.GetEquipmentMainTable(BGPFPBHEKJL.mID);
                return (GStack_88.mID) != (-(1));
            };
        }
        else
        {
            return (BGPFPBHEKJL) => ((idx) + (-(0xc))) == (BGPFPBHEKJL.mSub_opt_value_list.Length);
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
            OMFLOJFMKNO = LocalPlayerData.Type.DISMANTLE_CHOSEN_RELIC;
        }
        else
        {
            value = string.Empty;
            if ((this.LLADDCOAGMM) != (0))
            {
                goto LAB_00f45498;
            }
            OMFLOJFMKNO = LocalPlayerData.Type.SELL_CHOSEN_RELIC;
        }
        value = LocalPlayerData.GetString(OMFLOJFMKNO);
    LAB_00f45498:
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
        string AACDGMKJPIM;
        bool bVar1;
        int iVar2;
        UserInfo this_01;
        CommonMessageBox pCVar4;
        TableManager pTVar5;
        string pSVar6;
        string pSVar7;
        List<EquipmentObj> this_04;
        int iVar9;
        int iVar10;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        iVar2 = this.PFPCJGOHDFP.Count;
        if ((0) < (iVar2))
        {
            iVar9 = 0;
            iVar10 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar9))
                {
                    break;
                }
                GStack_a8 = this.PFPCJGOHDFP[iVar9];
                GStack_f0 = GStack_a8;
                iVar2 = UIUtilityClass.GetEquipPrice(GStack_f0);
                iVar10 = (iVar2) + (iVar10);
                iVar9 = (iVar9) + (1);
            }
            var pOVar3 = new List<int>();
            var nUids = pOVar3;
            iVar9 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar9))
                {
                    break;
                }
                pOVar3 = nUids;
                GStack_a8 = this.PFPCJGOHDFP[iVar9];
                pOVar3.Add(GStack_a8.mUID);
                iVar9 = (iVar9) + (1);
            }
            this_04 = this.PFPCJGOHDFP;
            bVar1 = this_04.Exists((LGMPNDOONNL) => (2) < (LGMPNDOONNL.mSub_opt_value_list.Length));
            this_01 = UserInfo.Instance;
            iVar2 = this_01.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
            Action act = () =>
            {
                NetworkManager this_00;
                HttpData_SellEquipment BMNGCPCMGPJ;
                List<int> KCELJOACHOP;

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
                    pUVar2 = UIManager.Instance;
                    pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Sell);
                    MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                    this_00 = UserInfo.Instance;
                    this_00.UpdateEquipmentList(MGJDLBKDBCA);
                    pUVar2 = UIManager.Instance;
                    this_01 = pUVar2.GetCurrentMainUI() as UI_Char;
                    this_01.Refresh_1();
                    this.PFPCJGOHDFP.Clear();
                    return;
                }, true);
                return;
            };
            if (((iVar2) + (iVar10)) < (999999999))
            {
                if (bVar1)
                {
                    pCVar4 = CommonMessageBox.Instance;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("equip_sell08");
                    pTVar5 = TableManager.Instance;
                    pSVar7 = pTVar5.GetDescription("guardianmanage_0075");
                    pSVar7 = UtilityClass.StrFormat_1("{0} {1}", pSVar7, iVar10);
                    pCVar4.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar6, pSVar7, string.Empty, (IHDIMAPMCNH) =>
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
                pCVar4 = CommonMessageBox.Instance;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("equip_sell09");
                pTVar5 = TableManager.Instance;
                pSVar7 = pTVar5.GetDescription("common0003");
                AACDGMKJPIM = string.Empty;
                pCVar4.ShowOk(pSVar6, AACDGMKJPIM, pSVar7, (_) => { });
            }
        }
        return;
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
                OMFLOJFMKNO = LocalPlayerData.Type.DISMANTLE_CHOSEN_RELIC;
            }
            else
            {
                if ((this.LLADDCOAGMM) != eSTATE.SELL)
                {
                    return;
                }
                pSVar3 = JsonUtility.ToJson(new SellChosen() { mChosenDatas = pLStack_48 });
                OMFLOJFMKNO = LocalPlayerData.Type.SELL_CHOSEN_RELIC;
            }
            LocalPlayerData.SetData_2(OMFLOJFMKNO, pSVar3);
        }
        else
        {
            LogClass.DebugLog("it doesn't exist value. check this out !! Save function! ", LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }

    public void CheckItemData()
    {
        bool bVar1;
        EEQUIPMENT_SET_TYPE NCAEOMEOAMK;
        int iVar2;
        int uVar3;
        UserInfo pUVar4;
        EquipmentObj[] collection;
        string pSVar12;
        GameObject this_01;
        bool uVar14;
        UILabel pUVar15;
        Collider this_02;
        List<EquipmentObj> pLVar16;
        List<Predicate<EquipmentObj>> pLVar17;
        int iVar18;
        int iVar19;
        List<EquipmentObj> pLVar20;
        EquipmentObj GStack_180;
        EquipmentObj GStack_138;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        this.IJLDPODKIHM.Clear();
        List<EquipmentObj> tempList = null;
        pUVar4 = UserInfo.Instance;
        NCAEOMEOAMK = pUVar4.LoadEquipSortType();
        pLVar16 = this.IJLDPODKIHM;
        pUVar4 = UserInfo.Instance;
        collection = pUVar4.GetUnInstalledEquips(NCAEOMEOAMK, EEQUIPMENT_SLOT.SET_STONE);
        pLVar16.AddRange(collection);
        uVar14 = false;
        iVar2 = this.ANNALGAHPHJ.Count;
        if ((iVar2) == (0))
        {
            iVar2 = this.IGAMIBFLJEJ.Count;
            if ((iVar2) == (0))
            {
                iVar2 = this.NMEKPNMGBCP.Count;
                uVar14 = (iVar2) == (0);
            }
        }
        this.NABDGHBOFIP.Clear();
        uVar3 = this.ANNALGAHPHJ.Count;
        if (uVar3 == 0 && !uVar14)
        {
            iVar18 = 0xc;
            do
            {
                var pPVar6 = this.GetPredicate(iVar18);
                var searchPredicate = pPVar6;
                pLVar17 = this.ANNALGAHPHJ;
                bVar1 = pLVar17.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.ANNALGAHPHJ.Add(searchPredicate);
                }
                iVar18 = (iVar18) + (1);
            } while ((iVar18) != (0x11));
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.ANNALGAHPHJ.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.IJLDPODKIHM;
                var pPVar6 = this.ANNALGAHPHJ[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.NABDGHBOFIP;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.NABDGHBOFIP;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
            this.ANNALGAHPHJ.Clear();
        }
        else
        {
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.ANNALGAHPHJ.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.IJLDPODKIHM;
                var pPVar6 = this.ANNALGAHPHJ[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.NABDGHBOFIP;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.NABDGHBOFIP;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
        }
        this.HGMEKNJOBPI.Clear();
        uVar3 = this.IGAMIBFLJEJ.Count;
        if (uVar3 == 0 && !uVar14)
        {
            iVar18 = 0;
            do
            {
                var pPVar6 = this.GetPredicate(iVar18);
                var searchPredicate = pPVar6;
                pLVar17 = this.IGAMIBFLJEJ;
                bVar1 = pLVar17.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.IGAMIBFLJEJ.Add(searchPredicate);
                }
                iVar18 = (iVar18) + (1);
            } while ((iVar18) != (0xc));
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.IGAMIBFLJEJ.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.NABDGHBOFIP;
                var pPVar6 = this.IGAMIBFLJEJ[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.HGMEKNJOBPI;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.HGMEKNJOBPI;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
            this.IGAMIBFLJEJ.Clear();
        }
        else
        {
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.IGAMIBFLJEJ.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.NABDGHBOFIP;
                var pPVar6 = this.IGAMIBFLJEJ[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.HGMEKNJOBPI;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.HGMEKNJOBPI;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
        }
        this.PFPCJGOHDFP.Clear();
        uVar3 = this.NMEKPNMGBCP.Count;
        if (uVar3 == 0 && !uVar14)
        {
            iVar18 = 0x11;
            do
            {
                var pPVar6 = this.GetPredicate(iVar18);
                var searchPredicate = pPVar6;
                pLVar17 = this.NMEKPNMGBCP;
                bVar1 = pLVar17.Exists((ENMOGGJJCJK) => ENMOGGJJCJK.Equals(searchPredicate));
                if (!(bVar1))
                {
                    this.NMEKPNMGBCP.Add(searchPredicate);
                }
                iVar18 = (iVar18) + (1);
            } while ((iVar18) != (0x16));
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.NMEKPNMGBCP.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.HGMEKNJOBPI;
                var pPVar6 = this.NMEKPNMGBCP[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.PFPCJGOHDFP;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.PFPCJGOHDFP;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
            this.NMEKPNMGBCP.Clear();
        }
        else
        {
            iVar18 = 0;
            while (true)
            {
                iVar2 = this.NMEKPNMGBCP.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                pLVar16 = this.HGMEKNJOBPI;
                var pPVar6 = this.NMEKPNMGBCP[iVar18];
                var pOVar7 = pLVar16.FindAll(pPVar6);
                tempList = pOVar7;
                if ((pOVar7) != (null))
                {
                    iVar19 = 0;
                    while (true)
                    {
                        var k = iVar19;
                        pLVar16 = tempList;
                        iVar2 = pLVar16.Count;
                        if ((iVar2) <= (iVar19))
                        {
                            break;
                        }
                        pLVar16 = this.PFPCJGOHDFP;
                        bVar1 = pLVar16.Exists((LGMPNDOONNL) =>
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
                            pLVar16 = this.PFPCJGOHDFP;
                            pLVar20 = tempList;
                            GStack_f0 = pLVar20[k];
                            GStack_a8 = GStack_f0;
                            pLVar16.Add(GStack_a8);
                        }
                        iVar19 = (k) + (1);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
        }
        if ((this.LLADDCOAGMM) == eSTATE.SELL)
        {
            iVar18 = 0;
            iVar19 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                GStack_a8 = this.PFPCJGOHDFP[iVar18];
                GStack_138 = GStack_a8;
                iVar2 = UIUtilityClass.GetEquipPrice(GStack_138);
                iVar19 = (iVar2) + (iVar19);
                iVar18 = (iVar18) + (1);
            }
        }
        else if (this.LLADDCOAGMM == eSTATE.DISMANTLE)
        {
            iVar18 = 0;
            iVar19 = 0;
            while (true)
            {
                iVar2 = this.PFPCJGOHDFP.Count;
                if ((iVar2) <= (iVar18))
                {
                    break;
                }
                GStack_a8 = this.PFPCJGOHDFP[iVar18];
                GStack_180 = GStack_a8;
                iVar2 = UIUtilityClass.GetEquipDismantlePrice(GStack_180);
                iVar19 = (iVar2) + (iVar19);
                iVar18 = (iVar18) + (1);
            }
        }
        else
        {
            iVar19 = 0;
        }
        pUVar15 = this.BPIKFJCLKGL;
        pSVar12 = UtilityClass.StrFormat("{0}", this.PFPCJGOHDFP.Count);
        pUVar15.text = pSVar12;
        pUVar15 = this.GHKNPHLOIIC;
        pSVar12 = "0";
        if ((iVar19) != (0))
        {
            pSVar12 = UtilityClass.StrFormat("{0:###,###}", iVar19);
        }
        pUVar15.text = pSVar12;
        this_02 = this.LNCIKHDGKGG;
        iVar2 = this.PFPCJGOHDFP.Count;
        this_02.enabled = (0) < (iVar2);
        this_01 = this.DKNHFFOAHLN;
        iVar2 = this.PFPCJGOHDFP.Count;
        if ((this_01) != (null))
        {
            this_01.SetActive((iVar2) == (0));
            return;
        }
    }
}