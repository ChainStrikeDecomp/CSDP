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

public class UI_Refinery_Relic : BaseSubUI
{
    public UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.ManufacturingTable> HKEECPFHAGB;
    private Mat GGNOOIAMCLA;
    private Mat NLPOBBCNCJI;
    private GameDefine.ItemObj ICMBONFGJBE;
    private GameDefine.ItemObj AOKKJGDNJJF;
    private UI_Refinery_Relic_Slot KDFFLNDCDJG;
    private SelectedInfo MDFNBANFEGG;
    private UILabel PMMGHCAMOFN;
    private Animation GMGFKFCPIBI;
    private UIAnimationEvent GMCOLOFDKGB;
    private Dictionary<string, object> GGIGDPBNKAI;
    private bool NHIDCDKEHOE;
    private Action NDEHKMFLOPK;
    public bool _FNFKFOHBIDI_k__BackingField;

    public bool Is_Excute_Fx { get => _FNFKFOHBIDI_k__BackingField; }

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
        int NFCBLLCLGHM;
        TableManager pTVar1;
        List<ManufacturingTable> pLVar2;
        Transform pTVar3;
        UIButton pUVar4;
        UILabel pUVar5;
        UISprite pUVar6;
        string pSVar8;
        UI_UPGridReuse this_02;
        List<EventDelegate> pLVar10;

        base.Awake();
        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetManufacturings(EMANUFACTURING_TYPE.RELIC);
        this.HKEECPFHAGB = pLVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Scroll View/Grid");
        var pUVar4_00 = pTVar3.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar4_00;
        pUVar4_00.InitSlots<UI_Refinery_Relic_Slot>(this.InitSlot);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.HKEECPFHAGB.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Base/Set_Icon/Label_Set");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.MDFNBANFEGG.mLbSelecedName = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Base/Set_Icon/Label_Set_Description");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.MDFNBANFEGG.mLbSetEffect = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Base/Set_Icon");
        pUVar6 = pTVar3.GetComponent<UISprite>();
        this.MDFNBANFEGG.mSpSetIcon = pUVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Group_Cost/Label_Cost");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar5;
        this.InitMats();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Group_Cost/Btn_Make");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, this.ClickMake);
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label_Make");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar8 = pTVar1.GetDescription("guardianmanage_0101");
        pUVar5.text = pSVar8;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Group_Slot");
        var pUVar4_01 = pTVar3.GetComponent<Animation>();
        this.GMGFKFCPIBI = pUVar4_01;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Group_Slot");
        var pUVar4_02 = pTVar3.GetComponent<UIAnimationEvent>();
        this.GMCOLOFDKGB = pUVar4_02;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Relic/Btn_guide");
        pUVar4 = pTVar3.GetComponent<UIButton>();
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
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Label_title");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar8 = pTVar1.GetDescription("refinery_0011");
        pUVar5.text = pSVar8;
        this.NDEHKMFLOPK = () =>
        {
            bool bVar1;
            NetworkManager this_00;
            HttpData_GetEquipmentMaking this_01;
            ManufacturingTable GStack_80;

            bVar1 = this.IsEnoughResourcesToMakeRelic();
            if (bVar1)
            {
                this_00 = NetworkManager.Instance;
                GStack_80 = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField;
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

    public UI_Refinery_Relic()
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
        bVar1 = pTVar2.IsBlockedFunctionControl("RefineryRelic");
        if (bVar1)
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar4 = pTVar2.GetDescription("common_msg0052");
            pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
            return;
        }
        bVar1 = this.IsEnoughResourcesToMakeRelic();
        if (!(bVar1))
        {
            return;
        }
        pCVar3 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription("refinery_0002");
        pCVar3.ShowYesNo(pSVar4, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            int JDOFLOOEIEA;
            NetworkManager this_00;
            HttpData_GetEquipmentMaking this_01;

            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            JDOFLOOEIEA = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId;
            this_01 = new(JDOFLOOEIEA);
            this_00.SendPacket<HttpData_GetEquipmentMaking>(this_01, this.ReceiveMake, true);
            return;
        });
        return;
    }

    public IEnumerator UI_Refinery_Relic_CoroutineSkipAnimation()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        UIManager pUVar2;
        UI_Refinery_Relic this_00;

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
        UI_Refinery_Relic_Slot this_01;
        ManufacturingTable GStack_d0;
        ManufacturingTable GStack_80;

        this_01 = KPABBBGBLAP.GetComponent<UI_Refinery_Relic_Slot>();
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

    public void SetSelect(UI_Refinery_Relic_Slot OMAAIPIHBPC)
    {
        int JBNCBFNHGKH;
        GameObject[] pGVar2;
        TableManager pTVar3;
        string pSVar4;
        UserInfo pUVar5;
        ItemObj GVar6;
        UISprite AFGHGGHIJIN;
        UI_Refinery_Relic_Slot pUVar7;
        UILabel pUVar8;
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
            pUVar7 = pGVar2[uVar9].GetComponent<UI_Refinery_Relic_Slot>();
            pUVar7.SetSelect(false);
            uVar9 = (uVar9) + (1);
        }
        this.KDFFLNDCDJG.SetSelect(true);
        pUVar8 = this.MDFNBANFEGG.mLbSelecedName;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription(OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mManufacturing_title);
        pUVar8.text = pSVar4;
        pUVar8 = this.MDFNBANFEGG.mLbSetEffect;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription(OMAAIPIHBPC._GJNPFACKKMA_k__BackingField.mManufacturing_info);
        pUVar8.text = pSVar4;
        AFGHGGHIJIN = this.MDFNBANFEGG.mSpSetIcon;
        JBNCBFNHGKH = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mManufacturing_rsc2_common;
        UIUtilityClass.SetCommonRsc(AFGHGGHIJIN, JBNCBFNHGKH);
        pUVar5 = UserInfo.Instance;
        GVar6 = pUVar5.GetItemObj(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mBase_material_id);
        this.ICMBONFGJBE = GVar6;
        pUVar5 = UserInfo.Instance;
        GVar6 = pUVar5.GetItemObj(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mAdditional_material_id);
        this.AOKKJGDNJJF = GVar6;
        var UStack_b0 = this.GGNOOIAMCLA;
        pUVar7 = this.KDFFLNDCDJG;
        var pUStack_80 = UStack_b0;
        this.SetMat(UStack_b0, pUVar7._GJNPFACKKMA_k__BackingField.mBase_material_id, pUVar7._GJNPFACKKMA_k__BackingField.mBase_material_count, this.ICMBONFGJBE.mCount);
        var auStack_110 = this.NLPOBBCNCJI;
        pUVar7 = this.KDFFLNDCDJG;
        this.SetMat(auStack_110, pUVar7._GJNPFACKKMA_k__BackingField.mAdditional_material_id, pUVar7._GJNPFACKKMA_k__BackingField.mAdditional_material_count, this.AOKKJGDNJJF.mCount);
        this.SetPrice();
        return;
    }

    public IEnumerator CoroutineSkipAnimation()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        UIManager pUVar2;
        UI_Refinery_Relic this_00;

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

    public void EndAni()
    {
        int FLKCJOEJJFM;
        int NFCBLLCLGHM;
        Dictionary<string, object> GDCDAPAAKAG;
        UserInfo this_00;
        UIManager this_01;
        UI_Refinery_Relic_Result this_02;
        List<RewardItemObj.Item> this_03;
        UI_UPGridReuse this_04;
        UI_Refinery_Relic_Slot pUVar4;
        Action KHEGDFADIMO;
        RewardItemObj GVar5;
        ManufacturingTable GStack_478;
        EquipmentObj GStack_428;

        this._FNFKFOHBIDI_k__BackingField = false;
        GDCDAPAAKAG = this.GGIGDPBNKAI["reward_item_obj"] as Dictionary<string, object>;
        GVar5 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
        this_03 = GVar5.mReward_item_obj_list;
        this_00 = UserInfo.Instance;
        var auStack_180 = this_03[0];
        var GStack_210 = auStack_180.mEquipObj;
        this_00.AddNewEquip(GStack_210);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Relic_Result) as UI_Refinery_Relic_Result;
        var auStack_348 = this_03[0];
        pUVar4 = this.KDFFLNDCDJG;
        FLKCJOEJJFM = pUVar4._GJNPFACKKMA_k__BackingField.mManufacturing_price;
        var auStack_3e0 = pUVar4._GJNPFACKKMA_k__BackingField;
        KHEGDFADIMO = this.NDEHKMFLOPK;
        GStack_428 = auStack_348.mEquipObj;
        GStack_478 = auStack_3e0;
        this_02.SetData(GStack_428, FLKCJOEJJFM, GStack_478, KHEGDFADIMO);
        this.SetSelect(this.KDFFLNDCDJG);
        this_04 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.HKEECPFHAGB.Count;
        if ((this_04) != (null))
        {
            this_04.UpdateSlotDatas(NFCBLLCLGHM);
            return;
        }
    }

    public bool IsEnoughResourcesToMakeRelic()
    {
        int OIBALPNOHPD;
        string AACDGMKJPIM;
        bool bVar2;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        string ppSVar6;

        OIBALPNOHPD = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mManufacturing_price;
        bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
        if (bVar2)
        {
            bVar2 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, 1);
            if (bVar2)
            {
                bVar2 = this.IsEnoughMat();
                if (bVar2)
                {
                    return true;
                }
                pCVar3 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                ppSVar6 = "refinery_0003";
            }
            else
            {
                pTVar4 = TableManager.Instance;
                bVar2 = pTVar4.IsBlockedFunctionControl("135_7_3");
                if (!(bVar2))
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("letter_sys_011");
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
                            pTVar1 = pTVar1.GotoType(Goto.Type.Char, 2, 1);
                            pTVar1.End();
                            return;
                        });
                        return false;
                    }
                }
                pCVar3 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0261";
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
        int iVar2;
        UIManager this_00;
        List<object> this_01;
        Dictionary<string, object> GDCDAPAAKAG_00;
        ItemObj EFIHBIMFICB;
        UserInfo this_02;
        UIAnimationEvent this_04;
        int index;

        this._FNFKFOHBIDI_k__BackingField = true;
        this.GGIGDPBNKAI.Clear();
        this.GGIGDPBNKAI = GDCDAPAAKAG;
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this_01 = GDCDAPAAKAG["use_item_list"] as List<object>;
        index = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                this.GMGFKFCPIBI.Play();
                this_04 = this.GMCOLOFDKGB;
                if ((this_04) != (null))
                {
                    this_04.SetEvent("EndAni", () =>
                    {
                        UIManager this_00;

                        this.EndAni();
                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                        return;
                    });
                    SoundHelper.Play("se_ui_refinery02", 73.3f);
                    Achievement.Clear(0xd);
                    return;
                }
            }
            GDCDAPAAKAG_00 = this_01[index] as Dictionary<string, object>;
            EFIHBIMFICB = ServerObjectParser.ParseItemObj(GDCDAPAAKAG_00);
            this_02 = UserInfo.Instance;
            if ((this_02) == (null))
            {
                break;
            }
            this_02.UpdateItem(EFIHBIMFICB);
            index = (index) + (1);
        }
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_24;

        iStack_24 = 0;
        this_00 = this.PMMGHCAMOFN;
        iStack_24 = this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mManufacturing_price;
        LNENGBAHBKI = Inlined.FUN_024e6208(iStack_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public bool IsEnoughMat()
    {
        bool bVar1;
        TableManager this_00;
        UserInfo pUVar2;
        ItemObj GVar3;
        ManufacturingTable GStack_a0;

        this_00 = TableManager.Instance;
        GStack_a0 = this_00.GetManufacturingTable(this.KDFFLNDCDJG._GJNPFACKKMA_k__BackingField.mId);
        pUVar2 = UserInfo.Instance;
        GVar3 = pUVar2.GetItemObj(GStack_a0.mBase_material_id);
        if ((GVar3.mCount) < (GStack_a0.mBase_material_count))
        {
            bVar1 = false;
        }
        else
        {
            pUVar2 = UserInfo.Instance;
            GVar3 = pUVar2.GetItemObj(GStack_a0.mAdditional_material_id);
            bVar1 = (GStack_a0.mAdditional_material_count) <= (GVar3.mCount);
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