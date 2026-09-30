using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPResourceManager;

public class UI_Refinery_Equip : BaseSubUI
{
    public UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.ManufacturingTable> HKEECPFHAGB;
    private Mat GGNOOIAMCLA;
    private Mat NLPOBBCNCJI;
    private GameDefine.ItemObj ICMBONFGJBE;
    private GameDefine.ItemObj AOKKJGDNJJF;
    private UI_Refinery_Equip_Slot KDFFLNDCDJG;
    private SelectedInfo MDFNBANFEGG;
    private UILabel PMMGHCAMOFN;
    private Animation GMGFKFCPIBI;
    private UIAnimationEvent GMCOLOFDKGB;
    private Action EGNKKIDOKBN;
    private bool NHIDCDKEHOE;
    private Dictionary<string, object> GGIGDPBNKAI;
    public bool _FNFKFOHBIDI_k__BackingField;

    public struct Mat
    {
        public UISprite mSpIcon;
        public UILabel mLbCur_enough;
        public UILabel mLbCur_notEnough;
        public UILabel mLbNeed;
        public UILabel mLbName;
        public Transform mTrPos;
    }

    public struct SelectedInfo
    {
        public UILabel mLbSelecedName;
        public UILabel mLbSetEffect;
        public UISprite mSpSetIcon;
    }

    public override void Awake()
    {
        TableManager this_00;
        List<ManufacturingTable> pLVar1;
        Transform pTVar2;
        UI_UPGridReuse this_01_00;

        base.Awake();
        this_00 = TableManager.Instance;
        pLVar1 = this_00.GetManufacturings(EMANUFACTURING_TYPE.EQUIP);
        this.HKEECPFHAGB = pLVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Scroll View/Grid");
        this_01_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_01_00;
        this_01_00.InitSlots<UI_Refinery_Equip_Slot>(this.InitSlot);

        int NFCBLLCLGHM;
        Transform pTVar1;
        UILabel pUVar2;
        UISprite pUVar3;
        UIButton pUVar4;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> pLVar10;

        NFCBLLCLGHM = this.HKEECPFHAGB.Count;
        this_01_00.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Base/Set_Icon/Label_Set");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MDFNBANFEGG.mLbSelecedName = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Base/Set_Icon/Label_Set_Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MDFNBANFEGG.mLbSetEffect = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Base/Set_Icon");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.MDFNBANFEGG.mSpSetIcon = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Cost/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        this.InitMats();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Cost/Btn_Make");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, this.ClickMake);
        pTVar1 = pUVar4.transform;
        pTVar1 = pTVar1.Find("Label_Make");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0101");
        pUVar2.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot");
        var pUVar4_00 = pTVar1.GetComponent<Animation>();
        this.GMGFKFCPIBI = pUVar4_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot");
        var pUVar4_01 = pTVar1.GetComponent<UIAnimationEvent>();
        this.GMCOLOFDKGB = pUVar4_01;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Btn_guide");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Add(pLVar10, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x27cb8, false, null);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Label_title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("refinery_0015");
        pUVar2.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("refinery_0016");
        pUVar2.text = pSVar7;
        this.EGNKKIDOKBN = () =>
        {
            bool bVar1;
            NetworkManager this_00;
            HttpData_GetEquipmentMaking this_01;
            ManufacturingTable GStack_80;

            bVar1 = this.IsEnoughResourcesToMakeEquip();
            if (bVar1)
            {
                this_00 = NetworkManager.Instance;
                GStack_80 = this.KDFFLNDCDJG.mManufactureingTable;
                this_01 = new(GStack_80.mId);
                this_00.SendPacket<HttpData_GetEquipmentMaking>(this_01, this.ReceiveMake, true);
            }
            return;
        };
        return;
    }

    public void Update()
    {
        bool bVar1;
        IEnumerator routine;

        if ((this._FNFKFOHBIDI_k__BackingField) != (false))
        {
            bVar1 = UtilityClass.GetMouseButton();
            if (bVar1)
            {
                routine = this.CoroutineSkipAnimation();
                this.StartCoroutine(routine);
                return;
            }
        }
        return;
    }

    public UI_Refinery_Equip()
    {
        Dictionary<string, object> this_00;

        this_00 = new();
        this.GGIGDPBNKAI = this_00;
        return;
    }

    public void ClickMake()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string pSVar4;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("RefineryEquip");
        if (bVar1)
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("common_msg0052");
            pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
        bVar1 = this.IsEnoughResourcesToMakeEquip();
        if (!(bVar1))
        {
            return;
        }
        pCVar3 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription("refinery_0019");
        pCVar3.ShowYesNo(pSVar4, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            NetworkManager this_00;
            HttpData_GetEquipmentMaking this_01;
            ManufacturingTable GStack_80;

            if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
            {
                this_00 = NetworkManager.Instance;
                GStack_80 = this.KDFFLNDCDJG.mManufactureingTable;
                this_01 = new(GStack_80.mId);
                this_00.SendPacket<HttpData_GetEquipmentMaking>(this_01, this.ReceiveMake, true);
            }
            return;
        });
        return;
    }

    public IEnumerator CoroutineSkipAnimation()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        UIManager pUVar2;
        UI_Refinery_Equip this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                this_00.GMGFKFCPIBI.Stop();
                pUVar2 = UIManager.Instance;
                pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00.GMGFKFCPIBI) != (null))
                    {
                        this_00.GMGFKFCPIBI.Play();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar2 = UIManager.Instance;
                    pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    SoundHelper.Stop_1("se_ui_refinery02");
                    if ((this_00.GMGFKFCPIBI) != (null))
                    {
                        this_00.GMGFKFCPIBI.Stop();
                        if ((this_00.GMCOLOFDKGB) != (null))
                        {
                            this_00.GMCOLOFDKGB.StopAndInactive_ParticlesAll();
                            this_00.EndAni();
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                }
            }
            yield break;
        }
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Base1/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GGNOOIAMCLA.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Base1/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCur_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Base1/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCur_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Base1/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbNeed = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Tooltip_Position");
        this.GGNOOIAMCLA.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot1/Base1");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            this.ShowTooltip(this.GGNOOIAMCLA.mTrPos, this.ICMBONFGJBE);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Base2/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.NLPOBBCNCJI.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Base2/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCur_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Base2/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCur_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Base2/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbNeed = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Tooltip_Position");
        this.NLPOBBCNCJI.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Relic/Group_Slot/Slot2/Base2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        if ((pUVar4) != (null))
        {
            pLVar7 = pUVar4.onPress;
            EventDelegate.Set(pLVar7, () =>
            {
                this.ShowTooltip(this.NLPOBBCNCJI.mTrPos, this.AOKKJGDNJJF);
                return;
            });
            pLVar7 = pUVar4.onRelease;
            EventDelegate.Set(pLVar7, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
                return;
            });
            return;
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        ManufacturingTable GStack_d0;
        ManufacturingTable GStack_80;

        var this_01 = KPABBBGBLAP.GetComponent<UI_Refinery_Equip_Slot>();
        var slot = this_01;
        GStack_80 = this.HKEECPFHAGB[FGNBLEPEEJI];
        GStack_d0 = GStack_80;
        this_01.SetData(GStack_d0, () =>
        {
            this.SetSelect(slot);
            return;
        });
        return;
    }

    public void SetSelect(UI_Refinery_Equip_Slot OMAAIPIHBPC)
    {
        UI_Refinery_Equip_Slot this_00;
        GameObject[] pGVar2;
        TableManager pTVar3;
        string pSVar4;
        UserInfo pUVar5;
        ItemObj GVar6;
        UISprite AFGHGGHIJIN;
        UILabel pUVar7;
        UI_Refinery_Equip_Slot pUVar8;
        int uVar9;

        this.KDFFLNDCDJG = OMAAIPIHBPC;
        uVar9 = 0;
        while (true)
        {
            pGVar2 = this.OKANNJAGFLH.Slots;
            if ((pGVar2.Length) <= (uVar9))
            {
                break;
            }
            pGVar2 = this.OKANNJAGFLH.Slots;
            this_00 = pGVar2[uVar9].GetComponent<UI_Refinery_Equip_Slot>();
            this_00.SetSelect(false);
            uVar9 = (uVar9) + (1);
        }
        this.KDFFLNDCDJG.SetSelect(true);
        pUVar7 = this.MDFNBANFEGG.mLbSelecedName;
        pTVar3 = TableManager.Instance;
        var GStack_a0 = OMAAIPIHBPC.mManufactureingTable;
        pSVar4 = pTVar3.GetDescription(GStack_a0.mManufacturing_title);
        pUVar7.text = pSVar4;
        pUVar7 = this.MDFNBANFEGG.mLbSetEffect;
        pTVar3 = TableManager.Instance;
        var GStack_f0 = OMAAIPIHBPC.mManufactureingTable;
        pSVar4 = pTVar3.GetDescription(GStack_f0.mManufacturing_info);
        pUVar7.text = pSVar4;
        AFGHGGHIJIN = this.MDFNBANFEGG.mSpSetIcon;
        var GStack_140 = this.KDFFLNDCDJG.mManufactureingTable;
        UIUtilityClass.SetCommonRsc(AFGHGGHIJIN, GStack_140.mManufacturing_rsc2_common);
        pUVar5 = UserInfo.Instance;
        var GStack_190 = this.KDFFLNDCDJG.mManufactureingTable;
        GVar6 = pUVar5.GetItemObj(GStack_190.mBase_material_id);
        this.ICMBONFGJBE = GVar6;
        pUVar5 = UserInfo.Instance;
        var GStack_1e0 = this.KDFFLNDCDJG.mManufactureingTable;
        GVar6 = pUVar5.GetItemObj(GStack_1e0.mAdditional_material_id);
        this.AOKKJGDNJJF = GVar6;
        var pUStack_210 = this.GGNOOIAMCLA;
        var GStack_260 = this.KDFFLNDCDJG.mManufactureingTable;
        pUVar8 = this.KDFFLNDCDJG;
        var GStack_2b0 = pUVar8.mManufactureingTable;
        var UStack_2e0 = pUStack_210;
        this.SetMat(UStack_2e0, GStack_260.mBase_material_id, GStack_2b0.mBase_material_count, this.ICMBONFGJBE.mCount);
        var pUStack_310 = this.NLPOBBCNCJI;
        var GStack_360 = this.KDFFLNDCDJG.mManufactureingTable;
        pUVar8 = this.KDFFLNDCDJG;
        var GStack_3b0 = pUVar8.mManufactureingTable;
        var auStack_3e0 = pUStack_310;
        this.SetMat(auStack_3e0, GStack_360.mAdditional_material_id, GStack_3b0.mAdditional_material_count, this.AOKKJGDNJJF.mCount);
        this.SetPrice();
        return;
    }

    public void EndAni()
    {
        int iVar2;
        int FLKCJOEJJFM;
        Dictionary<string, object> pDVar3;
        UserInfo pUVar4;
        List<object> this_00;
        ItemObj EFIHBIMFICB;
        UIManager this_01;
        UI_Refinery_Equip_Result this_02;
        List<RewardItemObj.Item> this_03;
        UI_UPGridReuse this_04;
        int index;
        Action KHEGDFADIMO;
        RewardItemObj GVar7;
        ManufacturingTable GStack_318;
        EquipmentObj GStack_2c8;
        ManufacturingTable GStack_280;
        EquipmentObj GStack_1e8;

        this._FNFKFOHBIDI_k__BackingField = false;
        pDVar3 = this.GGIGDPBNKAI["reward_item_obj"] as Dictionary<string, object>;
        GVar7 = ServerObjectParser.ParseRewardItemObj(pDVar3, false);
        this_03 = GVar7.mReward_item_obj_list;
        pUVar4 = UserInfo.Instance;
        var auStack_1a0 = this_03[0];
        GStack_1e8 = auStack_1a0.mEquipObj;
        pUVar4.AddNewEquip(GStack_1e8);
        this_00 = this.GGIGDPBNKAI["use_item_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            pDVar3 = this_00[index] as Dictionary<string, object>;
            EFIHBIMFICB = ServerObjectParser.ParseItemObj(pDVar3);
            pUVar4 = UserInfo.Instance;
            pUVar4.UpdateItem(EFIHBIMFICB);
            index = (index) + (1);
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Equip_Result) as UI_Refinery_Equip_Result;
        auStack_1a0 = this_03[0];
        FLKCJOEJJFM = this.GetPrice();
        if ((this.KDFFLNDCDJG) != (null))
        {
            GStack_280 = this.KDFFLNDCDJG.mManufactureingTable;
            KHEGDFADIMO = this.EGNKKIDOKBN;
            GStack_2c8 = auStack_1a0.mEquipObj;
            GStack_318 = GStack_280;
            this_02.SetData(GStack_2c8, FLKCJOEJJFM, GStack_318, KHEGDFADIMO);
            this.SetSelect(this.KDFFLNDCDJG);
            this_04 = this.OKANNJAGFLH;
            iVar2 = this.HKEECPFHAGB.Count;
            if ((this_04) != (null))
            {
                this_04.UpdateSlotDatas(iVar2);
                return;
            }
        }
    }

    public bool IsEnoughResourcesToMakeEquip()
    {
        string AACDGMKJPIM;
        bool bVar2;
        int OIBALPNOHPD;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        string ppSVar6;

        OIBALPNOHPD = this.GetPrice();
        bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
        if (bVar2)
        {
            bVar2 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, 1);
            if (bVar2)
            {
                bVar2 = this.IsEnoughMat();
                if (bVar2)
                {
                    return true;
                }
                pCVar3 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                ppSVar6 = "refinery_0020";
            }
            else
            {
                pTVar4 = TableManager.Instance;
                bVar2 = pTVar4.IsBlockedFunctionControl("135_7_3");
                if (!(bVar2))
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("letter_sys_008");
                    AACDGMKJPIM = string.Empty;
                    if ((pCVar3) != (null))
                    {
                        pCVar3.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                        {
                            ToReverse pTVar1;

                            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            pTVar1 = ToReverse.Begin(Goto.Type.Lobby);
                            pTVar1 = pTVar1.GotoType(Goto.Type.Char, 2, 0);
                            pTVar1.End();
                            return;
                        });
                        return false;
                    }
                }
                pCVar3 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0209";
            }
            pSVar5 = pTVar4.GetDescription(ppSVar6);
            pCVar3.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        else
        {
            UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
        }
        return false;
    }

    public void ReceiveMake(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager this_00;
        UIAnimationEvent this_02;

        this._FNFKFOHBIDI_k__BackingField = true;
        this.GGIGDPBNKAI.Clear();
        this.GGIGDPBNKAI = GDCDAPAAKAG;
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this.GMGFKFCPIBI.Play();
        this_02 = this.GMCOLOFDKGB;
        this_02.SetEvent("EndAni", () =>
        {
            UIManager this_00;

            this.EndAni();
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            return;
        });
        SoundHelper.Play("se_ui_refinery02", 73.3f);
        return;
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

    public int GetPrice()
    {
        ManufacturingTable GStack_70;
        GStack_70 = this.KDFFLNDCDJG.mManufactureingTable;
        return GStack_70.mManufacturing_price;
    }

    public bool IsEnoughMat()
    {
        bool bVar1;
        TableManager this_00;
        UserInfo pUVar2;
        ItemObj GVar3;
        ManufacturingTable GStack_f0;
        ManufacturingTable GStack_a0;

        this_00 = TableManager.Instance;
        GStack_a0 = this.KDFFLNDCDJG.mManufactureingTable;
        GStack_f0 = this_00.GetManufacturingTable(GStack_a0.mId);
        pUVar2 = UserInfo.Instance;
        GVar3 = pUVar2.GetItemObj(GStack_f0.mBase_material_id);
        if ((GVar3.mCount) < (GStack_f0.mBase_material_count))
        {
            bVar1 = false;
        }
        else
        {
            pUVar2 = UserInfo.Instance;
            GVar3 = pUVar2.GetItemObj(GStack_f0.mAdditional_material_id);
            bVar1 = (GStack_f0.mAdditional_material_count) <= (GVar3.mCount);
        }
        return bVar1;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemObj EFIHBIMFICB)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;
        TableManager this_02;
        ItemTableStr GStack_90;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_02 = TableManager.Instance;
        GStack_90 = this_02.GetItemInfo(EFIHBIMFICB.mId);
        this_01.Set_1(OHJPMCMDAFE, GStack_90.mNameStr, GStack_90.mDrop_infoStr);
        return;
    }

    public void SetMat(Mat JKOLEPDJMCF, int FHNACPOCGOJ, int GOEAKPMCFMJ, int CCCCDKEKCLO)
    {
        TableManager pTVar1;
        string pSVar2;
        GameObject pGVar3;
        UIAtlas LNENGBAHBKI;
        UISprite this_00;
        UILabel pUVar4;
        CommonRscStr GStack_c0;
        ItemTableStr GStack_a0;
        int iStack_48;
        int iStack_44;

        iStack_44 = CCCCDKEKCLO;
        pTVar1 = TableManager.Instance;
        GStack_a0 = pTVar1.GetItemInfo(FHNACPOCGOJ);
        pUVar4 = JKOLEPDJMCF.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar2 = UtilityClass.StrFormat("{0}_enter", GStack_a0.mNameDescriptionIDStr);
        pSVar2 = pTVar1.GetDescription(pSVar2);
        pUVar4.text = pSVar2;
        pUVar4 = JKOLEPDJMCF.mLbCur_notEnough;
        pSVar2 = Inlined.FUN_024e6208(iStack_44, "N0");
        pUVar4.text = pSVar2;
        pGVar3 = JKOLEPDJMCF.mLbCur_notEnough.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (iStack_44) < (GOEAKPMCFMJ));
        pUVar4 = JKOLEPDJMCF.mLbCur_enough;
        pSVar2 = Inlined.FUN_024e6208(iStack_44, "N0");
        pUVar4.text = pSVar2;
        pGVar3 = JKOLEPDJMCF.mLbCur_enough.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GOEAKPMCFMJ) <= (iStack_44));
        pUVar4 = JKOLEPDJMCF.mLbNeed;
        iStack_48 = GOEAKPMCFMJ;
        pSVar2 = UtilityClass.StrFormat("/{0}", iStack_48);
        pUVar4.text = pSVar2;
        pTVar1 = TableManager.Instance;
        GStack_c0 = pTVar1.GetCommonRscInfo(GStack_a0.mCommonRscTableId);
        this_00 = JKOLEPDJMCF.mSpIcon;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_c0.mRsc1);
        this_00.atlas = LNENGBAHBKI;
        JKOLEPDJMCF.mSpIcon.spriteName = GStack_c0.mRsc1_Sprite;
        return;
    }
}