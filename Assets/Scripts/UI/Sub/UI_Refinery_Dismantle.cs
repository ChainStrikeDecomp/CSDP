using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Refinery_Dismantle : BaseSubUI
{
    private GameDefine.EquipmentObj GCCKOBDJPCF;
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.EquipmentObj[] KODKFCOJMLM;
    private Slot[] DBDGKMPEALE;
    private UILabel PMMGHCAMOFN;
    private UILabel GFMDDLDONNG;
    private Effect MOLCDOICJMO;
    private GameObject FDOFJPFCKBD;
    private GameObject FFDNDJMJEEE;

    public enum eSTATE
    {
        EQUIP = 0,
        RELIC = 1
    }

    public struct Slot
    {
        public UI_EquipSlot mSlot;
        public GameObject mGoEffect;
    }

    public struct Effect
    {
        public UIPlayTween mPt;
        public ParticleSystem[] mPss;
    }

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UIButton pUVar3;
        GameObject pGVar4;
        UI_CommonSort_Equip this_01;
        UserInfo this_02;
        Action this_03;
        Slot[] pUVar5;
        UILabel pUVar6;
        TableManager pTVar8;
        string pSVar9;
        List<EventDelegate> pLVar12;
        Effect UVar14;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Scroll View/Grid");
        var pUVar3_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar3_00;
        pUVar3_00.InitSlots<UI_EquipSlot>(this.InitSlot);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Button_Sort");
        pGVar4 = pTVar2.gameObject;
        this_01 = pGVar4.AddComponent<UI_CommonSort_Equip>();
        this_02 = UserInfo.Instance;
        this_02.SaveEquipSortType(EEQUIPMENT_SET_TYPE.NONE);
        this_01.Init(this.SetEquipList);
        pUVar5 = this.InitSelectedSlots();
        this.DBDGKMPEALE = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Dismantle/Group_Cost/Label_Cost");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Dismantle/Group_Cost/Btn_Dismantle");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar3.onClick;
        EventDelegate.Set(pLVar12, this.ClickDismantle);
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label_Dismantle");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0134");
        pUVar6.text = pSVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Btn_Dismantle_All_Check");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar3.onClick;
        EventDelegate.Set(pLVar12, () =>
        {
            UIManager this_00;
            UI_Char_Equip_Popup_Equip_Sell this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Sell) as UI_Char_Equip_Popup_Equip_Sell;
            this_01.Init(UI_Char_Equip_Popup_Equip_Sell.eSTATE.DISMANTLE);
            return;
        });
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Label_Dismantle");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("equip_item_1000");
        pUVar6.text = pSVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Label_title/Count/Label_Count");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Label_title");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("equipment00");
        pUVar6.text = pSVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Dismantle/Btn_guide");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        pLVar12 = pUVar3.onClick;
        EventDelegate.Add(pLVar12, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27cb8, false, null);
            return;
        });
        UVar14 = this.InitEffect();
        this.MOLCDOICJMO = UVar14;
        pTVar8 = TableManager.Instance;
        bVar1 = pTVar8.IsBlockedFunctionControl("707001");
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("List");
            pGVar4 = pTVar2.gameObject;
            this.FFDNDJMJEEE = pGVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Dismantle/Btn_Tab/Btn_Equip");
            var pOVar10 = pTVar2.GetComponent<UIToggle>();
            var tgEquip = pOVar10;
            var GKMEFHBPPKM = pOVar10.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;

                bVar1 = tgEquip.value;
                if (bVar1)
                {
                    this.SetState(eSTATE.EQUIP);
                    return;
                }
                return;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Dismantle/Btn_Tab/Btn_Relic");
            var pUVar3_01 = pTVar2.GetComponent<UIToggle>();
            var tgRelic = pUVar3_01;
            pLVar12 = pUVar3_01.onChange;
            EventDelegate.Set(pLVar12, () =>
            {
                bool bVar1;

                bVar1 = tgRelic.value;
                if (bVar1)
                {
                    this.SetState(eSTATE.RELIC);
                    return;
                }
                return;
            });
        }
        else
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Dismantle/Base/Label_List");
            pGVar4 = pTVar2.gameObject;
            pGVar4.SetActive(true);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Dismantle/Base/Label_List");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("refinery_0012");
            pUVar6.text = pSVar9;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Dismantle/Group_Dismantle_Equip_Position");
        pGVar4 = pTVar2.gameObject;
        this.FDOFJPFCKBD = pGVar4;
        return;
    }

    public void Start()
    {
        bool bVar1;
        TableManager this_00;
        Transform pTVar2;
        UIToggle this_01;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("707001");
        if (!(bVar1))
        {
            return;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Dismantle/Btn_Tab/Btn_Equip");
        this_01 = pTVar2.GetComponent<UIToggle>();
        this_01.value = true;
        return;
    }

    public void ClickDismantle()
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        CommonMessageBox pCVar5;
        string pSVar6;
        string pSVar7;
        int iStack_48;
        int iStack_44;

        pTVar4 = TableManager.Instance;
        bVar2 = pTVar4.IsBlockedFunctionControl("RefineryDismantle");
        if (bVar2)
        {
            pCVar5 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("common_msg0052");
        }
        else
        {
            iVar3 = this.GetPrice();
            bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar3);
            if (!(bVar2))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                return;
            }
            var this_01 = this.GetValiSelectedSlots();
            var validSlots = this_01;
            iVar3 = this_01.Count;
            if ((iVar3) != (0))
            {
                pTVar4 = TableManager.Instance;
                pSVar6 = pTVar4.GetDescription("guardianmanage_0149");
                pTVar4 = TableManager.Instance;
                pSVar7 = pTVar4.GetDescription("guardianmanage_0137");
                iStack_44 = validSlots.Count;
                pSVar6 = UtilityClass.StrFormat(pSVar6, iStack_44);
                iStack_48 = this.GetPrice();
                pSVar7 = UtilityClass.StrFormat_1("{0} {1}", iStack_48, pSVar7);
                pCVar5 = CommonMessageBox.Instance;
                if ((pCVar5) != (null))
                {
                    pCVar5.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar6, pSVar7, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
                    {
                        int iVar1;
                        int iVar2;
                        UserInfo this_00;
                        List<int> this_01;
                        NetworkManager this_02;
                        HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
                        int index;
                        Slot UVar3;
                        EquipmentObj GStack_98;

                        if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = UserInfo.Instance;
                            iVar1 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                            iVar2 = this.GetPrice();
                            if ((iVar1) < (iVar2))
                            {
                                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                                return;
                            }
                            this_01 = new();
                            index = 0;
                            while (true)
                            {
                                iVar1 = validSlots.Count;
                                if ((iVar1) <= (index))
                                {
                                    break;
                                }
                                UVar3 = validSlots[index];
                                GStack_98 = UVar3.mSlot.mEquipObj;
                                this_01.Add(GStack_98.mUID);
                                index = (index) + (1);
                            }
                            this_02 = NetworkManager.Instance;
                            BMNGCPCMGPJ = new(this_01);
                            this_02.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, this.ReceiveDismatle, true);
                        }
                        return;
                    });
                    return;
                }
            }
            pTVar4 = TableManager.Instance;
            pSVar6 = pTVar4.GetDescription("guardianmanage_0148");
            pCVar5 = CommonMessageBox.Instance;
        }
        pCVar5.ShowOk(pSVar6, string.Empty, string.Empty, null);
        return;
    }

    public Effect InitEffect()
    {
        Transform pTVar1;
        GameObject this_00;
        ParticleSystem[] pUVar2;
        Effect UVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Dismantle/Group_Slot");
        UVar3.mPt = pTVar1.GetComponent<UIPlayTween>();
        this_00 = UVar3.mPt.gameObject;
        pUVar2 = this_00.GetComponentsInChildren<ParticleSystem>(true);
        UVar3.mPss = pUVar2;
        return UVar3;
    }

    public Slot[] InitSelectedSlots()
    {
        Slot[] pUVar1;
        Transform pTVar2;
        string pSVar4;
        GameObject pGVar5;
        UI_EquipSlot pUVar6;
        int uVar8;
        int uVar9;
        int iStack_68;
        int iStack_64;

        pUVar1 = new Slot[10];
        uVar9 = 0;
        while (true)
        {
            if ((pUVar1.Length) <= (uVar9))
            {
                return pUVar1;
            }
            pTVar2 = this.transform;
            iStack_64 = (uVar9) + (1);
            pSVar4 = UtilityClass.StrFormat("Group_Dismantle/Group_Slot/{0}/Item", iStack_64);
            pTVar2 = pTVar2.Find(pSVar4);
            pGVar5 = pTVar2.gameObject;
            pUVar6 = pGVar5.AddComponent<UI_EquipSlot>();
            uVar8 = pUVar1.Length;
            pUVar1[uVar9].mSlot = pUVar6;
            pUVar6.Awake();
            if ((pUVar1.Length) <= (uVar9))
            {
                break;
            }
            pUVar6 = pUVar1[uVar9].mSlot;
            pGVar5 = pUVar6.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            pTVar2 = this.transform;
            iStack_68 = (uVar9) + (1);
            pSVar4 = UtilityClass.StrFormat("Group_Dismantle/Group_Slot/{0}/Group_Fx", iStack_68);
            pTVar2 = pTVar2.Find(pSVar4);
            pGVar5 = pTVar2.gameObject;
            pUVar1[uVar9].mGoEffect = pGVar5;
            UtilityClass.SetActiveSafe(pGVar5, false);
            uVar9 = (uVar9) + (1);
        }
        return pUVar1;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_EquipSlot this_01;
        EquipmentObj[] pGVar7;
        EquipmentObj GStack_250;
        EquipmentObj GStack_208;
        EquipmentObj GStack_178;
        EquipmentObj GStack_130;
        Slot UStack_a0;

        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_EquipSlot>();
        pGVar7 = this.KODKFCOJMLM;
        var auStack_e8 = pGVar7[nIndex];
        GStack_130 = auStack_e8;
        this_01.SetData(GStack_130, false, true, () =>
        {
            EquipmentObj[] pGVar2;

            pGVar2 = this.KODKFCOJMLM;
            this.ClickEquipInList(pGVar2[nIndex]);
            return;
        }, null);
        GStack_178 = this_01.mEquipObj;
        var auStack_88 = GStack_178;
        var auStack_1c0 = this.GCCKOBDJPCF;
        var bVar1 = auStack_88.Equals(auStack_1c0);
        this_01.SetSelect(bVar1);
        GStack_208 = this_01.mEquipObj;
        GStack_250 = GStack_208;
        UStack_a0 = this.GetSelectedSlot(GStack_250);
        bVar1 = UStack_a0.Equals(new Slot());
        this_01.SetCheck(!bVar1);
        return;
    }

    public void SetData()
    {
        this.ClearAllSelectedSlots();
        this.SetEquipList();
        this.SetNonSelect();
        return;
    }

    public void SetEquipList()
    {
        EEQUIPMENT_SET_TYPE HPCKNNNILCE;
        UserInfo pUVar1;
        EquipmentObj[] pGVar2;
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_38;

        pUVar1 = UserInfo.Instance;
        HPCKNNNILCE = pUVar1.LoadEquipSortType();
        pGVar2 = this.GetUnInstalledEquipWithoutRelic(HPCKNNNILCE);
        this.KODKFCOJMLM = pGVar2;
        this.OKANNJAGFLH.UpdateSlotDatas(pGVar2.Length);
        this_00 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        pGVar2 = pUVar1.GetUnInstalledEquips_1(EQUIPMENT_TYPE.EQUIP);
        var uStack_34 = pGVar2.Length;
        pUVar1 = UserInfo.Instance;
        iStack_38 = pUVar1.GetMaxEquipCount();
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", uStack_34, iStack_38);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void ClearAllSelectedSlots()
    {
        int uVar2;
        Slot[] pUVar3;

        uVar2 = 0;
        while (true)
        {
            if ((this.DBDGKMPEALE.Length) <= (uVar2))
            {
                return;
            }
            pUVar3 = this.DBDGKMPEALE;
            if ((pUVar3.Length) <= (uVar2))
            {
                break;
            }
            this.ClearSelectedSlot(pUVar3[uVar2]);
            uVar2 = (uVar2) + (1);
        }
    }

    public int GetPrice()
    {
        int iVar1;
        int iVar7;
        Slot[] pUVar8;
        UI_EquipSlot pUVar9;
        uint uVar10;
        EquipmentObj GStack_180;
        EquipmentObj GStack_f0;

        uVar10 = 0;
        iVar7 = 0;
        while (true)
        {
            if ((this.DBDGKMPEALE.Length) <= (uVar10))
            {
                return iVar7;
            }
            pUVar8 = this.DBDGKMPEALE;
            if ((pUVar8.Length) <= (uVar10))
            {
                break;
            }
            pUVar9 = pUVar8[uVar10].mSlot;
            GStack_f0 = pUVar9.mEquipObj;
            var auStack_a8 = GStack_f0;
            var uVar5 = auStack_a8.Equals(new EquipmentObj());
            if (!uVar5)
            {
                pUVar8 = this.DBDGKMPEALE;
                pUVar9 = pUVar8[uVar10].mSlot;
                GStack_f0 = pUVar9.mEquipObj;
                GStack_180 = GStack_f0;
                iVar1 = UIUtilityClass.GetEquipDismantlePrice(GStack_180);
                iVar7 = (iVar1) + (iVar7);
            }
            uVar10 = (uVar10) + (1);
        }
        return 0;
    }

    public Slot GetSelectedSlot(EquipmentObj DKEENLDPPDI)
    {
        UI_EquipSlot pUVar6;
        GameObject pGVar7;
        Slot[] pUVar8;
        int uVar9;
        Slot UVar10;
        EquipmentObj GStack_e0;

        uVar9 = 0;
        do
        {
            if ((this.DBDGKMPEALE.Length) <= (uVar9))
            {
                pUVar6 = null;
                pGVar7 = null;
                UVar10.mGoEffect = pGVar7;
                UVar10.mSlot = pUVar6;
                return UVar10;
            }
            pUVar8 = this.DBDGKMPEALE;
            pUVar6 = pUVar8[uVar9].mSlot;
            GStack_e0 = pUVar6.mEquipObj;
            var auStack_98 = GStack_e0;
            var auStack_128 = DKEENLDPPDI;
            var uVar4 = auStack_98.Equals(auStack_128);
            if (uVar4)
            {
                pUVar8 = this.DBDGKMPEALE;
                pUVar6 = pUVar8[uVar9].mSlot;
                pGVar7 = pUVar8[uVar9].mGoEffect;
                UVar10.mGoEffect = pGVar7;
                UVar10.mSlot = pUVar6;
                return UVar10;
            }
            uVar9 = (uVar9) + (1);
        } while (true);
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
        this_00.Sort((EquipmentObj NPDAACGMPPP, EquipmentObj LGLEDMMHFPE) =>
        {
            int iVar1;
            TableManager pTVar2;
            bool uVar3;
            int piVar7;
            EquipmentMainStr GStack_188;
            int iStack_44;

            iStack_44 = 0;
            pTVar2 = TableManager.Instance;
            var uStack_120 = pTVar2.GetEquipmentMainTable(NPDAACGMPPP.mID);
            var auStack_b8 = uStack_120;
            pTVar2 = TableManager.Instance;
            GStack_188 = pTVar2.GetEquipmentMainTable(LGLEDMMHFPE.mID);
            piVar7 = NPDAACGMPPP.mGrade;
            uVar3 = Inlined.FUN_024e61bc(piVar7, LGLEDMMHFPE.mGrade);
            if (!uVar3)
            {
                iVar1 = LGLEDMMHFPE.mGrade;
            }
            else
            {
                iStack_44 = NPDAACGMPPP.mSub_opt_type_list.Length;
                uVar3 = Inlined.FUN_024e61bc(iStack_44, LGLEDMMHFPE.mSub_opt_type_list.Length);
                if (!uVar3)
                {
                    iStack_44 = NPDAACGMPPP.mSub_opt_type_list.Length;
                    iVar1 = LGLEDMMHFPE.mSub_opt_type_list.Length;
                    piVar7 = iStack_44;
                }
                else
                {
                    piVar7 = NPDAACGMPPP.mEnchantLevel;
                    uVar3 = Inlined.FUN_024e61bc(piVar7, LGLEDMMHFPE.mEnchantLevel);
                    if (uVar3)
                    {
                        var uStack_120_00 = GStack_188.mSlot;
                        uVar3 = auStack_b8.mSlot.Equals(uStack_120_00);
                        if (!uVar3)
                        {
                            uStack_120_00 = GStack_188.mSlot;
                            iVar1 = auStack_b8.mSlot.CompareTo(uStack_120_00);
                            return iVar1;
                        }
                        var uStack_120_01 = GStack_188.mSetType;
                        uVar3 = auStack_b8.mSetType.Equals(uStack_120_01);
                        if (uVar3)
                        {
                            return 0;
                        }
                        uStack_120_01 = GStack_188.mSetType;
                        iVar1 = auStack_b8.mSetType.CompareTo(uStack_120_01);
                        return iVar1;
                    }
                    iVar1 = LGLEDMMHFPE.mEnchantLevel;
                }
            }
            iVar1 = Inlined.FUN_024e6118(piVar7, iVar1);
            return iVar1;
        });
        pGVar2 = this_00.ToArray();
        return pGVar2;
    }

    public List<Slot> GetValiSelectedSlots()
    {
        List<Slot> this_00;
        Slot[] pUVar6;
        UI_EquipSlot this_01;
        int uVar7;
        EquipmentObj GStack_f0;

        this_00 = new();
        uVar7 = 0;
        while (true)
        {
            if ((this.DBDGKMPEALE.Length) <= (uVar7))
            {
                return this_00;
            }
            pUVar6 = this.DBDGKMPEALE;
            if ((pUVar6.Length) <= (uVar7))
            {
                break;
            }
            this_01 = pUVar6[uVar7].mSlot;
            GStack_f0 = this_01.mEquipObj;
            var auStack_a8 = GStack_f0;
            var uVar4 = auStack_a8.Equals(new EquipmentObj());
            if (!uVar4)
            {
                pUVar6 = this.DBDGKMPEALE;
                this_00.Add(pUVar6[uVar7]);
            }
            uVar7 = (uVar7) + (1);
        }
        return null;
    }

    public void SetNonSelect()
    {
        UIManager this_00;
        this.GCCKOBDJPCF = new();
        this.OKANNJAGFLH.UpdateSlotDatas(this.KODKFCOJMLM.Length);
        this.FDOFJPFCKBD.SetActive(false);
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        return;
    }

    public void SetState(UI_Refinery_Dismantle.eSTATE DJGCFHHJPLL)
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Char_Equip_List_Relic x;
        UI_Char_Equip_List_Relic this_00;

        this.FFDNDJMJEEE.SetActive(false);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
        if ((DJGCFHHJPLL) == (eSTATE.RELIC))
        {
            pUVar3 = UIManager.Instance;
            x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
            bVar2 = x == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
                this_00.InitData();
            }
        }
        else if (DJGCFHHJPLL == eSTATE.EQUIP)
        {
            this.FFDNDJMJEEE.SetActive(true);
            return;
        }
        return;
    }

    public void ClearSelectedSlot(Slot OMAAIPIHBPC)
    {
        GameObject BGPFPBHEKJL;
        UI_EquipSlot this_00;
        EquipmentObj GStack_c0;

        this_00 = OMAAIPIHBPC.mSlot;
        GStack_c0 = new();
        this_00.SetData(GStack_c0, false, false, null, null);
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UtilityClass.SetActiveSafe(OMAAIPIHBPC.mGoEffect, false);
        this.SetPrice();
        return;
    }

    public void ClickEquipInList(EquipmentObj DKEENLDPPDI)
    {
        bool bVar3;
        UserInfo this_00;
        TableManager pTVar5;
        UIManager this_01;
        UI_Char_Equip_Popup_Equip_Uninstalled this_02;
        Transform pTVar8;
        Transform value;
        CommonMessageBox this_05;
        string pSVar13;
        GameObject BGPFPBHEKJL;
        string AACDGMKJPIM;
        Vector3 value_00;
        EquipmentObj GStack_378;
        EquipmentObj GStack_2d8;
        EquipmentObj GStack_290;
        CharacterObj GStack_248;
        EquipmentObj GStack_c8;
        Slot UStack_80;

        var uStack_188 = DKEENLDPPDI;
        var equipObj = uStack_188;
        this_00 = UserInfo.Instance;
        GStack_c8 = this_00.GetEquip(equipObj.mUID);
        if ((GStack_c8.mIsLock) == (1))
        {
            pTVar5 = TableManager.Instance;
            bVar3 = pTVar5.IsBlockedFunctionControl("309006");
            if (!(bVar3))
            {
                this_05 = CommonMessageBox.Instance;
                pTVar5 = TableManager.Instance;
                pSVar13 = pTVar5.GetDescription("equip_lock_01");
                pSVar13 = UtilityClass.StrFormat("{0}", pSVar13);
                AACDGMKJPIM = String.Empty;
                if ((this_05) != (null))
                {
                    this_05.ShowYesNo(pSVar13, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HPKAGJKGDMC) =>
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
                        this_00.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
                        {
                            bool bVar2;
                            UserInfo this_00;
                            Dictionary<string, object> MGNOGPGEAGL;
                            UIManager this_01;
                            UI_Char_Equip_Popup_Equip_Uninstalled this_02;
                            Transform pTVar3;
                            Transform value;
                            GameObject pGVar5;
                            Vector3 value_00;
                            EquipmentObj GStack_480;

                            bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
                            if (!(bVar2))
                            {
                                return;
                            }
                            this_00 = UserInfo.Instance;
                            MGNOGPGEAGL = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
                            var aGStack_330 = this_00.UpdateEquipment(MGNOGPGEAGL);
                            pGVar5 = this.FDOFJPFCKBD;
                            pGVar5.SetActive(true);
                            this_01 = UIManager.Instance;
                            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled) as UI_Char_Equip_Popup_Equip_Uninstalled;
                            this_02.UpdateAnchor();
                            var auStack_378 = equipObj;
                            var auStack_1b0 = auStack_378;
                            var auStack_a8 = auStack_378;
                            var auStack_168 = new CharacterObj();
                            GStack_480 = auStack_a8;
                            this_02.SetData(auStack_168, GStack_480, true, true, false, this.SetNonSelect, () =>
                            {
                                this.SetItemLock();
                                return;
                            });
                            pTVar3 = this_02.transform;
                            pGVar5 = this.FDOFJPFCKBD;
                            value = pGVar5.transform;
                            pTVar3.parent = value;
                            pTVar3 = this_02.transform;
                            value_00 = Vector3.zero;
                            pTVar3.localPosition = value_00;
                            this_02.LockTimer();
                            if ((this.KODKFCOJMLM) != (null))
                            {
                                if ((this.OKANNJAGFLH) != (null))
                                {
                                    this.OKANNJAGFLH.UpdateSlotDatas(this.KODKFCOJMLM.Length);
                                    return;
                                }
                            }
                        }, true);
                        return;
                    });
                    return;
                }
            }
        }
        this.GCCKOBDJPCF = equipObj;
        this.FDOFJPFCKBD.SetActive(true);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled) as UI_Char_Equip_Popup_Equip_Uninstalled;
        this_02.UpdateAnchor();
        GStack_c8 = equipObj;
        GStack_248 = new();
        GStack_290 = GStack_c8;
        this_02.SetData(GStack_248, GStack_290, true, true, false, this.SetNonSelect, this.SetItemLock);
        pTVar8 = this_02.transform;
        value = this.FDOFJPFCKBD.transform;
        pTVar8.parent = value;
        pTVar8 = this_02.transform;
        value_00 = Vector3.zero;
        pTVar8.localPosition = value_00;
        GStack_2d8 = equipObj;
        UStack_80 = this.GetSelectedSlot(GStack_2d8);
        var uVar11 = UStack_80.Equals(new Slot());
        if (!uVar11)
        {
            this.ClearSelectedSlot(UStack_80);
        }
        else
        {
            var OVar18 = this.GetSelectedSlot(new());
            var emptySlot = OVar18;
            uVar11 = OVar18.Equals(new Slot());
            if (!uVar11)
            {
                uStack_188 = equipObj;
                GStack_378 = uStack_188;
                emptySlot.mSlot.SetData(GStack_378, false, false, () =>
                {
                    this.ClearSelectedSlot(emptySlot);
                    this.SetNonSelect();
                    return;
                }, null);
                BGPFPBHEKJL = emptySlot.mSlot.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                this.SetPrice();
            }
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.KODKFCOJMLM.Length);
            return;
        }
    }

    public void ReceiveDismatle(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager this_01;
        UIPlayTween pUVar6;
        List<EventDelegate> GKMEFHBPPKM;
        Slot[] pUVar7;
        UI_EquipSlot pUVar8;
        GameObject BGPFPBHEKJL;
        int uVar9;
        EquipmentObj GStack_f0;

        var receiveData = GDCDAPAAKAG;
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        uVar9 = 0;
        do
        {
            if ((this.DBDGKMPEALE.Length) <= (uVar9))
            {
                SoundHelper.Play("se_mon_com_light01", 0.0f);
                Inlined.FUN_01c778a4(this.MOLCDOICJMO);
                pUVar6 = this.MOLCDOICJMO.mPt;
                GKMEFHBPPKM = pUVar6.onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    UI_EquipSlot this_01;
                    Slot[] pUVar2;
                    int uVar3;

                    uVar3 = 0;
                    while (true)
                    {
                        pUVar2 = this.DBDGKMPEALE;
                        if ((pUVar2.Length) <= (uVar3))
                        {
                            this.EndEffect(receiveData);
                            this_00 = UIManager.Instance;
                            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                            return;
                        }
                        pUVar2 = this.DBDGKMPEALE;
                        this_01 = pUVar2[uVar3].mSlot;
                        if ((this_01) == (null))
                        {
                            break;
                        }
                        this_01.SetWorldBossFx(true);
                        uVar3 = (uVar3) + (1);
                    }
                });
                return;
            }
            pUVar7 = this.DBDGKMPEALE;
            pUVar8 = pUVar7[uVar9].mSlot;
            GStack_f0 = pUVar8.mEquipObj;
            var auStack_a8 = GStack_f0;
            var uVar4 = auStack_a8.Equals(new EquipmentObj());
            if (!uVar4)
            {
                pUVar7 = this.DBDGKMPEALE;
                BGPFPBHEKJL = pUVar7[uVar9].mGoEffect;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                pUVar7 = this.DBDGKMPEALE;
                pUVar8 = pUVar7[uVar9].mSlot;
                pUVar8.SetWorldBossFx(false);
            }
            uVar9 = (uVar9) + (1);
        } while (true);
    }

    public void SetItemLock()
    {
        UserInfo this_00;
        EquipmentObj GStack_d0;
        Slot UStack_40;

        this_00 = UserInfo.Instance;
        var auStack_88 = this_00.GetEquip(this.GCCKOBDJPCF.mUID);
        if ((auStack_88.mIsLock) == (1))
        {
            GStack_d0 = this.GCCKOBDJPCF;
            UStack_40 = this.GetSelectedSlot(GStack_d0);
            var uVar3 = UStack_40.Equals(new Slot());
            if (!uVar3)
            {
                this.ClearSelectedSlot(UStack_40);
                this.SetPrice();
            }
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.KODKFCOJMLM.Length);
            return;
        }
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_24;

        this_00 = this.PMMGHCAMOFN;
        iStack_24 = this.GetPrice();
        LNENGBAHBKI = Inlined.FUN_024e6208(iStack_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void EndEffect(Dictionary<string, object> GDCDAPAAKAG)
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
        UIManager this_03;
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
        this_03 = UIManager.Instance;
        var this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result) as UI_Refinery_Dismantle_Result;
        this_04.SetData(this_01, this_00);
        bVar2 = GDCDAPAAKAG.ContainsKey("equipment_list");
        if (bVar2)
        {
            var MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
            pUVar4 = UserInfo.Instance;
            pUVar4.UpdateEquipmentList(MGJDLBKDBCA);
        }
        this.SetData();
        return;
    }
}