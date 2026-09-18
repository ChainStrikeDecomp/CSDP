using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Popup_Equip_Result : BaseSubUI
{
    private UIToggle AFDDHFDAKBF;
    private bool NHOIOIPDFKI;
    private GameObject BBMIHHJDODE;
    private int AKNPFKMPJEB;
    private Action<int, bool> LPMLJNBLPBM;

    public void Init(EquipmentObj DKEENLDPPDI, Action MGCFOAADLMH, int LCGDOCKGKMG, Action<int, bool> KKHCMGMIKAP, bool PMPHAJDGLLF)
    {
        EEQUIPMENT_STAT_TYPE bVar2;
        int JBNCBFNHGKH;
        bool bVar4;
        Transform pTVar5;
        UIButton pUVar6;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;
        GameObject pGVar12;
        UISprite pUVar13;
        UILabel pUVar14;
        UILabel[] plVar15;
        UILabel[] plVar16;
        int lVar17;
        UIToggle pUVar19;
        UserInfo this_01;
        int uVar22;
        int uVar24;
        List<EventDelegate> pLVar25;
        GameDefine.EEQUIPMENT_STAT_TYPE EMJMHOGCCFE;
        EquipmentObj GStack_d0;
        int iStack_64;

        iStack_64 = 0;
        GStack_d0 = DKEENLDPPDI;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Ok");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        pLVar25 = pUVar6.onClick;
        EventDelegate.Set(pLVar25, this.ClickClose);
        pTVar5 = pUVar6.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common0001");
        pUVar8.text = pSVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Title/Label_Enchant");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        if ((DKEENLDPPDI.mEnchantLevel) == (0))
        {
            pSVar10 = string.Empty;
        }
        else
        {
            pSVar10 = UtilityClass.StrFormat("+{0}", DKEENLDPPDI.mEnchantLevel);
        }
        pUVar8.text = pSVar10;
        pTVar9 = TableManager.Instance;
        var GStack_d0_1 = pTVar9.GetEquipmentMainTable(DKEENLDPPDI.mID);
        JBNCBFNHGKH = GStack_d0_1.mResource;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Item/Item_Lock");
        pGVar12 = pTVar5.gameObject;
        this.BBMIHHJDODE = pGVar12;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Item/Item");
        pUVar13 = pTVar5.GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(pUVar13, JBNCBFNHGKH);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Item/Background");
        pUVar13 = pTVar5.GetComponent<UISprite>();
        pSVar10 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar13.spriteName = pSVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Title/Label");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        if (DKEENLDPPDI.mPrefix_opt_type != 0)
        {
            bVar2 = DKEENLDPPDI.mPrefix_opt_type;
            pSVar10 = UIUtilityClass.GetDescription_EquipPrefix(bVar2);
            GStack_d0_1.mNameDesStr = UtilityClass.StrFormat("{0} {1}", pSVar10, GStack_d0_1.mNameDesStr);
        }
        pUVar8.text = GStack_d0_1.mNameDesStr;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Group_Data/Group_stat_Main/Label_stat1");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar5 = pUVar8.transform;
        pTVar5 = pTVar5.Find("Label_data");
        pUVar14 = pTVar5.GetComponent<UILabel>();
        bVar2 = DKEENLDPPDI.mMain_opt_type;
        pSVar10 = UIUtilityClass.GetDescription_StatName(bVar2);
        pUVar8.text = pSVar10;
        pSVar10 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
        pUVar14.text = pSVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Group_Data/Group_stat_Main/Label_stat2");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar5 = pUVar8.transform;
        pTVar5 = pTVar5.Find("Label_data");
        pUVar14 = pTVar5.GetComponent<UILabel>();
        EMJMHOGCCFE = DKEENLDPPDI.mPrefix_opt_type;
        if ((EMJMHOGCCFE) == (GameDefine.EEQUIPMENT_STAT_TYPE.NONE))
        {
            pGVar12 = pUVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
        }
        else
        {
            pSVar10 = UIUtilityClass.GetDescription_StatName(EMJMHOGCCFE);
            pUVar8.text = pSVar10;
            pSVar10 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mPrefix_opt_type, DKEENLDPPDI.mPrefix_opt_value);
            pUVar14.text = pSVar10;
        }
        plVar15 = new UILabel[4];
        plVar16 = new UILabel[4];
        uVar22 = 0;
        while (true)
        {
            if (plVar15.Length <= (uVar22))
            {
                break;
            }
            pTVar5 = this.transform;
            pSVar10 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", uVar22 + 1);
            pTVar5 = pTVar5.Find(pSVar10);
            var pUVar6_1 = pTVar5.GetComponent<UILabel>();
            plVar15[uVar22] = pUVar6_1;
            pTVar5 = pUVar6_1.transform;
            pTVar5 = pTVar5.Find("Label_data");
            pUVar6_1 = pTVar5.GetComponent<UILabel>();
            plVar16[uVar22] = pUVar6_1;
            pUVar6_1 = plVar15[uVar22];
            pGVar12 = pUVar6_1.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            uVar22 = (uVar22) + (1);
        }
        uVar22 = 0;
        while (true)
        {
            if (DKEENLDPPDI.mSub_opt_type_list.Length <= (uVar22))
            {
                break;
            }
            lVar17 = uVar22;
            pUVar8 = plVar15[lVar17];
            var pMVar26 = DKEENLDPPDI.mSub_opt_type_list;
            var MVar3 = pMVar26[lVar17];
            pSVar10 = UIUtilityClass.GetDescription_StatName(MVar3);
            pUVar8.text = pSVar10;
            pMVar26 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar8 = plVar16[lVar17];
            var pOVar23 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar10 = UIUtilityClass.GetDescription_StatValue_1(pMVar26[lVar17], pOVar23[lVar17]);
            pUVar8.text = pSVar10;
            pUVar8 = plVar15[lVar17];
            pGVar12 = pUVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, true);
            uVar22 = (uVar22) + (1);
        }
        var plVar15_1 = new UISprite[6];
        uVar22 = 0;
        while (true)
        {
            if (plVar15_1.Length <= (uVar22))
            {
                break;
            }
            pTVar5 = this.transform;
            pSVar10 = UtilityClass.StrFormat("Base/Group_Data/GradeGroup/Grade{0}", uVar22);
            pTVar5 = pTVar5.Find(pSVar10);
            var pUVar6_1 = pTVar5.GetComponent<UISprite>();
            plVar15_1[uVar22] = pUVar6_1;
            pGVar12 = pUVar6_1.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            uVar22 = (uVar22) + (1);
        }
        pTVar9 = TableManager.Instance;
        GStack_d0_1 = pTVar9.GetEquipmentMainTable(DKEENLDPPDI.mID);
        if (((GStack_d0_1.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (GStack_d0.mGrade)))
        {
            uVar24 = 0;
            do
            {
                if ((uVar24) < plVar15_1.Length)
                {
                    pGVar12 = plVar15_1[uVar24].gameObject;
                    UtilityClass.SetActiveSafe(pGVar12, true);
                }
                uVar24 = (uVar24) + (1);
            } while ((GStack_d0.mGrade) != (uVar24));
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pSVar10 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_d0_1.mSetType);
        pUVar8.text = pSVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Sell");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        pLVar25 = pUVar6.onClick;
        EventDelegate.Set(pLVar25, () =>
        {
            EquipmentObj GStack_b0;

            var auStack_68 = DKEENLDPPDI;
            GStack_b0 = auStack_68;
            this.ClickSell(GStack_b0, MGCFOAADLMH);
            return;
        });
        pTVar5 = pUVar6.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common0016");
        pUVar8.text = pSVar10;
        pTVar5 = pUVar6.transform;
        pTVar5 = pTVar5.Find("Label_Cost");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        iStack_64 = UIUtilityClass.GetEquipPrice(DKEENLDPPDI);
        pSVar10 = Inlined.FUN_024e6208(iStack_64, "N0");
        pUVar8.text = pSVar10;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Disassemble");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        pTVar5 = pUVar6.transform;
        pTVar5 = pTVar5.Find("Label");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("guardianmanage_0134");
        pUVar8.text = pSVar10;
        pTVar5 = pUVar6.transform;
        pTVar5 = pTVar5.Find("Label_Cost");
        pUVar8 = pTVar5.GetComponent<UILabel>();
        iStack_64 = UIUtilityClass.GetEquipDismantlePrice(DKEENLDPPDI);
        pSVar10 = Inlined.FUN_024e6208(iStack_64, "N0");
        pUVar8.text = pSVar10;
        pLVar25 = pUVar6.onClick;
        EventDelegate.Set(pLVar25, () =>
        {
            EquipmentObj GStack_b0;

            var auStack_68 = DKEENLDPPDI;
            GStack_b0 = auStack_68;
            this.ClickDismantle(GStack_b0, MGCFOAADLMH);
            return;
        });
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Exit");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        pLVar25 = pUVar6.onClick;
        EventDelegate.Set(pLVar25, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result);
            return;
        });
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Popup_Equip_Result_Btn_Lock");
        pUVar19 = pTVar5.GetComponent<UIToggle>();
        this.AFDDHFDAKBF = pUVar19;
        this_01 = UserInfo.Instance;
        GStack_d0 = this_01.GetEquip(DKEENLDPPDI.mUID);
        this.NHOIOIPDFKI = (GStack_d0.mIsLock) == (1);
        this.AFDDHFDAKBF.value = (GStack_d0.mIsLock) == (1);
        pGVar12 = this.BBMIHHJDODE;
        bVar4 = this.NHOIOIPDFKI;
        UtilityClass.SetActiveSafe(pGVar12, (bVar4) != (false));
        this.AKNPFKMPJEB = LCGDOCKGKMG;
        this.LPMLJNBLPBM = KKHCMGMIKAP;
        pTVar9 = TableManager.Instance;
        bVar4 = pTVar9.IsBlockedFunctionControl("309006");
        pGVar12 = this.AFDDHFDAKBF.gameObject;
        if (bVar4)
        {
            UtilityClass.SetActiveSafe(pGVar12, false);
            UtilityClass.SetActiveSafe(this.BBMIHHJDODE, false);
        }
        else
        {
            var pUVar20_1 = pGVar12.GetComponent<UIButton>();
            EventDelegate.Set(pUVar20_1.onClick, () =>
            {
                EquipmentObj GStack_b0;

                var auStack_68 = DKEENLDPPDI;
                GStack_b0 = auStack_68;
                this.ClickLock(GStack_b0);
                return;
            });
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("UI_Popup_Equip_Result_Btn_Get");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        if (PMPHAJDGLLF)
        {
            pTVar5 = pUVar6.transform;
            pTVar5 = pTVar5.Find("Label");
            pUVar8 = pTVar5.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("battleresult_0051");
            pUVar8.text = pSVar10;
            pGVar12 = pUVar6.gameObject;
            pGVar12.SetActive(true);
            pLVar25 = pUVar6.onClick;
            EventDelegate.Set(pLVar25, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result);
                return;
            });
        }
        else
        {
            pGVar12 = pUVar6.gameObject;
            pGVar12.SetActive(false);
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Item/SetIcon");
        pUVar13 = pTVar5.GetComponent<UISprite>();
        UIUtilityClass.SetSprite_EquipSetOption(pUVar13, GStack_d0_1.mSetType);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Item/Icon_WorldBoss");
        pGVar12 = pTVar5.gameObject;
        if ((pGVar12) != (null))
        {
            pGVar12.SetActive((GStack_d0_1.mIsWorldBoss) != (false));
            return;
        }
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result);
        return;
    }

    public void ClickDismantle(EquipmentObj DKEENLDPPDI, Action MGCFOAADLMH)
    {
        bool bVar1;
        int OIBALPNOHPD;
        TableManager pTVar2;
        UserInfo this_01;
        CommonMessageBox pCVar3;
        string pSVar4;
        string pSVar7;
        EquipmentObj GStack_128;
        EquipmentObj GStack_98;

        GStack_98 = DKEENLDPPDI;
        GStack_128 = DKEENLDPPDI;
        OIBALPNOHPD = UIUtilityClass.GetEquipDismantlePrice(GStack_128);
        pTVar2 = TableManager.Instance;
        if ((pTVar2) != (null))
        {
            bVar1 = pTVar2.IsBlockedFunctionControl("309006");
            if (!(bVar1))
            {
                this_01 = UserInfo.Instance;
                GStack_98 = this_01.GetEquip(DKEENLDPPDI.mUID);
                if ((GStack_98.mIsLock) == (1))
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    if ((pTVar2) != (null))
                    {
                        pSVar4 = pTVar2.GetDescription("equip_lock_01");
                        pSVar4 = UtilityClass.StrFormat("{0}", pSVar4);
                        pSVar7 = String.Empty;
                        if ((pCVar3) != (null))
                        {
                            pCVar3.ShowYesNo(pSVar4, pSVar7, pSVar7, (HPKAGJKGDMC) =>
                            {
                                if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                                {
                                    this.ClickLock(DKEENLDPPDI);
                                }
                            });
                            return;
                        }
                    }
                }
            }
            bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.GOLD, OIBALPNOHPD);
            if (bVar1)
            {
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("guardianmanage_0149");
                pTVar2 = TableManager.Instance;
                pSVar7 = pTVar2.GetDescription("guardianmanage_0137");
                pSVar4 = UtilityClass.StrFormat(pSVar4, 1);
                pSVar7 = UtilityClass.StrFormat("{0} {1}", OIBALPNOHPD, pSVar7);
                pCVar3 = CommonMessageBox.Instance;
                pCVar3.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.GOLD, pSVar4, pSVar7, string.Empty, (HPKAGJKGDMC) =>
                {
                    List<int> this_00;
                    NetworkManager this_01;
                    HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;
                    Action<Dictionary<string, object>> this_02;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = new();
                    this_00.Add(DKEENLDPPDI.mUID);
                    this_01 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(this_00);
                    this_01.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result);
                        this.ReceiveDismatle(KPKFOPLHEJN, MGCFOAADLMH);
                        return;
                    }, true);
                    return;
                });
            }
            else
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.GOLD, null, null);
            }
            return;
        }
    }

    public void ClickLock(EquipmentObj DKEENLDPPDI)
    {
        int BPEEGAMCDDK;
        bool bVar1;
        NetworkManager this_00;
        HttpData_SetEquipmentLock BMNGCPCMGPJ;
        GameObject BGPFPBHEKJL;

        bVar1 = this.NHOIOIPDFKI;
        this.NHOIOIPDFKI = !bVar1;
        this.AFDDHFDAKBF.value = (bVar1) == (false);
        BGPFPBHEKJL = this.BBMIHHJDODE;
        bVar1 = this.NHOIOIPDFKI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (bVar1) != (false));
        this_00 = NetworkManager.Instance;
        BPEEGAMCDDK = DKEENLDPPDI.mUID;
        BMNGCPCMGPJ = new(BPEEGAMCDDK);
        this_00.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            UI_Popup_Result_Repeat.eSTATE UVar3;
            UserInfo this_00;
            Dictionary<string, object> MGNOGPGEAGL;
            UIManager pUVar4;
            UI_Popup_Result_Repeat this_01;
            UI_Expedition_Result this_02;
            EquipmentObj GStack_88;

            bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
            if (!(bVar2))
            {
                return;
            }
            this_00 = UserInfo.Instance;
            MGNOGPGEAGL = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
            GStack_88 = this_00.UpdateEquipment(MGNOGPGEAGL);
            if ((this.LPMLJNBLPBM) != (null))
            {
                this.LPMLJNBLPBM.Invoke(this.AKNPFKMPJEB, this.NHOIOIPDFKI);
            }
            pUVar4 = UIManager.Instance;
            this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat) as UI_Popup_Result_Repeat;
            bVar2 = this_01 != null;
            if (bVar2)
            {
                UVar3 = this_01.mState;
                this_01.Refresh(UVar3);
            }
            pUVar4 = UIManager.Instance;
            this_02 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Expedition_Result) as UI_Expedition_Result;
            bVar2 = this_02 != null;
            if (bVar2)
            {
                UVar3 = this_02.mState;
                this_02.Refresh(UVar3);
            }
            return;
        }, true);
        return;
    }

    public void ClickSell(EquipmentObj DKEENLDPPDI, Action MGCFOAADLMH)
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        UserInfo this_01;
        string pSVar7;
        EquipmentObj GStack_148;
        EquipmentObj GStack_100;
        EquipmentMainStr GStack_b8;
        int iStack_44;

        var GStack_b8_1 = DKEENLDPPDI;
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("CharEquipSell");
        if (!(bVar2))
        {
            pTVar3 = TableManager.Instance;
            bVar2 = pTVar3.IsBlockedFunctionControl("309006");
            if (!(bVar2))
            {
                this_01 = UserInfo.Instance;
                GStack_b8_1 = this_01.GetEquip(DKEENLDPPDI.mUID);
                if ((GStack_b8_1.mIsLock) == (1))
                {
                    pCVar4 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    pSVar5 = pTVar3.GetDescription("equip_lock_01");
                    pSVar5 = UtilityClass.StrFormat("{0}", pSVar5);
                    pSVar7 = String.Empty;
                    if ((pCVar4) != (null))
                    {
                        pCVar4.ShowYesNo(pSVar5, pSVar7, pSVar7, (HPKAGJKGDMC) =>
                        {
                            if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                            {
                                this.ClickLock(DKEENLDPPDI);
                            }
                            return;
                        });
                        return;
                    }
                }
            }
            pTVar3 = TableManager.Instance;
            GStack_b8 = pTVar3.GetEquipmentMainTable(DKEENLDPPDI.mID);
            if ((GStack_b8.mGrade) < (4))
            {
                GStack_148 = DKEENLDPPDI;
                this.Sell(GStack_148, MGCFOAADLMH);
            }
            else
            {
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0074");
                pTVar3 = TableManager.Instance;
                pSVar7 = pTVar3.GetDescription("guardianmanage_0075");
                pCVar4 = CommonMessageBox.Instance;
                GStack_b8_1 = DKEENLDPPDI;
                GStack_100 = GStack_b8_1;
                iStack_44 = UIUtilityClass.GetEquipPrice(GStack_100);
                pSVar7 = UtilityClass.StrFormat("{0} {1}", pSVar7, iStack_44);
                pCVar4.ShowYesNo_UseIcon(GameDefine.EGAME_GOODS_TYPE.GOLD, pSVar5, pSVar7, string.Empty, (HPKAGJKGDMC) =>
                {
                    if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                    {
                        this.Sell(DKEENLDPPDI, MGCFOAADLMH);
                    }
                    return;
                });
            }
            return;
        }
        pCVar4 = CommonMessageBox.Instance;
        pTVar3 = TableManager.Instance;
        if ((pTVar3) != (null))
        {
            pSVar5 = pTVar3.GetDescription("common_msg0052");
            if ((pCVar4) != (null))
            {
                pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
                return;
            }
        }
    }

    public void Sell(EquipmentObj DKEENLDPPDI, Action MGCFOAADLMH)
    {
        NetworkManager this_01;
        List<int> this_02;
        HttpData_SellEquipment BMNGCPCMGPJ;

        this_01 = NetworkManager.Instance;
        this_02 = new();
        this_02.Add(DKEENLDPPDI.mUID);
        BMNGCPCMGPJ = new(this_02);
        this_01.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            UIManager this_00;
            List<object> MGJDLBKDBCA;
            UserInfo this_01;
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result);
            bVar2 = GDCDAPAAKAG.ContainsKey("equipment_list");
            if (bVar2)
            {
                MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                this_01 = UserInfo.Instance;
                this_01.UpdateEquipmentList(MGJDLBKDBCA);
            }
            if ((MGCFOAADLMH) != (null))
            {
                MGCFOAADLMH.Invoke();
                return;
            }
            return;
        }, true);
        return;
    }

    public void ReceiveDismatle(Dictionary<string, object> GDCDAPAAKAG, Action MGCFOAADLMH)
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
        UI_Refinery_Dismantle_Result this_04;
        List<object> MGJDLBKDBCA;
        int index;

        this_00 = new();
        this_01 = new();
        bVar2 = GDCDAPAAKAG.ContainsKey("reward_item");
        if (bVar2)
        {
            this_02 = GDCDAPAAKAG["reward_item"] as List<object>;
            if ((this_02) != (null) && 0 < this_02.Count)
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
        this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result) as UI_Refinery_Dismantle_Result;
        this_04.SetData(this_01, this_00);
        bVar2 = GDCDAPAAKAG.ContainsKey("equipment_list");
        if (bVar2)
        {
            MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
            if ((MGJDLBKDBCA) != (null))
            {
                pUVar4 = UserInfo.Instance;
                pUVar4.UpdateEquipmentList(MGJDLBKDBCA);
            }
        }
        if ((MGCFOAADLMH) != (null))
        {
            MGCFOAADLMH.Invoke();
        }
        return;
    }

}