using System;
using System.Collections.Generic;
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
            pGVar12 = pUVar6.gameObject;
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
                if ((uVar24) < plVar15.Length)
                {
                    pGVar12 = plVar15[uVar24].gameObject;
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
}