using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Relic_Result : BaseSubUI
{
    public void Init(EquipmentObj DKEENLDPPDI, Action NMFGCGAFKFI)
    {
        int iVar1;
        Transform pTVar4;
        UIButton pUVar5;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        UISprite pUVar10;
        GameObject pGVar12;
        int uVar16;
        int iVar19;
        List<EventDelegate> pLVar20;
        GameDefine.EEQUIPMENT_STAT_TYPE CILHICBJAPH;
        
        var GStack_c8 = DKEENLDPPDI;
        var equipObj = DKEENLDPPDI;
        var ppMVar2 = equipObj;
        var onCallback_sell = NMFGCGAFKFI;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Ok");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        pLVar20 = pUVar5.onClick;
        EventDelegate.Set(pLVar20, this.ClickClose);
        pTVar4 = pUVar5.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar7 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0001");
        pUVar7.text = pSVar9;
        pTVar8 = TableManager.Instance;
        var auStack_150 = pTVar8.GetEquipmentMainTable(ppMVar2.mID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Item/Item");
        pUVar10 = pTVar4.GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(pUVar10, auStack_150.mResource);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Item/Background");
        pUVar10 = pTVar4.GetComponent<UISprite>();
        pSVar9 = UIUtilityClass.GetSpriteName_EquipBackground(equipObj.mSub_opt_value_list.Length);
        pUVar10.spriteName = pSVar9;
        pTVar4 = this.transform;
        iVar19 = 0;
        do
        {
            iVar1 = (iVar19) + (1);
            pSVar9 = UtilityClass.StrFormat("Base/Item/Trans/{0}", iVar1);
            pTVar4 = pTVar4.Find(pSVar9);
            pGVar12 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, (iVar19) < equipObj.mEnchantLevel);
            pTVar4 = this.transform;
            iVar19 = iVar1;
        } while ((iVar1) != (3));
        pTVar4 = pTVar4.Find("Base/Item/SetIcon");
        pUVar10 = pTVar4.GetComponent<UISprite>();
        UIUtilityClass.SetSprite_EquipSetOption(pUVar10, auStack_150.mSetType);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Title/Label");
        pUVar7 = pTVar4.GetComponent<UILabel>();
        CILHICBJAPH = equipObj.mPrefix_opt_type;
        if ((CILHICBJAPH) != (EEQUIPMENT_STAT_TYPE.NONE))
        {
            pSVar9 = UIUtilityClass.GetDescription_EquipPrefix(CILHICBJAPH);
            auStack_150.mNameDesStr = UtilityClass.StrFormat_1("{0} {1}", pSVar9, auStack_150.mNameDesStr);
        }
        pUVar7.text = auStack_150.mNameDesStr;
        var plVar13 = new UILabel[4];
        var plVar14 = new UILabel[4];
        uVar16 = 0;
        while (true)
        {
            if (plVar13.Length <= (uVar16))
            {
                break;
            }
            pTVar4 = this.transform;
            pSVar9 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", (uVar16) + (1));
            pTVar4 = pTVar4.Find(pSVar9);
            var pUVar5_00 = pTVar4.GetComponent<UILabel>();
            plVar13[uVar16] = pUVar5_00;
            pTVar4 = pUVar5_00.transform;
            pTVar4 = pTVar4.Find("Label_data");
            pUVar5_00 = pTVar4.GetComponent<UILabel>();
            plVar14[uVar16] = pUVar5_00;
            pUVar5_00 = plVar13[uVar16];
            pGVar12 = pUVar5_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            uVar16 = (uVar16) + (1);
        }
        uVar16 = 0;
        while (true)
        {
            if (equipObj.mSub_opt_type_list.Length <= (uVar16))
            {
                break;
            }
            var lVar21 = uVar16;
            pUVar7 = plVar13[lVar21];
            var pMVar17 = equipObj.mSub_opt_type_list;
            var MVar3 = pMVar17[lVar21];
            pSVar9 = UIUtilityClass.GetDescription_StatName(MVar3);
            pUVar7.text = pSVar9;
            pMVar17 = equipObj.mSub_opt_type_list;
            pUVar7 = plVar14[lVar21];
            pSVar9 = UIUtilityClass.GetDescription_StatValue_1(pMVar17[lVar21], equipObj.mSub_opt_value_list[lVar21]);
            pUVar7.text = pSVar9;
            pUVar7 = plVar13[lVar21];
            pGVar12 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, true);
            uVar16 = (uVar16) + (1);
        }
        pTVar8 = TableManager.Instance;
        var GStack_c8_00 = pTVar8.GetEquipmentMainTable(ppMVar2.mID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar7 = pTVar4.GetComponent<UILabel>();
        pSVar9 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_c8_00.mSetType);
        pUVar7.text = pSVar9;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Sell");
        pUVar5 = pTVar4.GetComponent<UIButton>();
        pLVar20 = pUVar5.onClick;
        EventDelegate.Set(pLVar20, () =>
        {
            EquipmentObj GStack_b0;

            var auStack_68 = equipObj;
            NMFGCGAFKFI = onCallback_sell;
            GStack_b0 = auStack_68;
            this.ClickSell(GStack_b0, NMFGCGAFKFI);
            return;
        });
        pTVar4 = pUVar5.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar7 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0016");
        pUVar7.text = pSVar9;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Item/SetIcon");
        pUVar10 = pTVar4.GetComponent<UISprite>();
        UIUtilityClass.SetSprite_EquipSetOption(pUVar10, GStack_c8_00.mSetType);
        pTVar8 = TableManager.Instance;
        var auStack_150_00 = pTVar8.GetSkillTableLevelData(auStack_150.mSkill_id, 1);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pGVar12 = pTVar4.gameObject;
        iVar19 = equipObj.mEnchantLevel;
        UtilityClass.SetActiveSafe(pGVar12, (iVar19) != (3));
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pUVar7 = pTVar4.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        if ((pTVar8) != (null))
        {
            pSVar9 = pTVar8.GetDescription("equipment07");
            pUVar7.text = pSVar9;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Base/Group_Data/Group_stat_Trans/Label_Trans/Label_data");
            pUVar7 = pTVar4.GetComponent<UILabel>();
            if ((pUVar7) != (null))
            {
                pUVar7.text = auStack_150_00.mDescriptionStr;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Base/Group_Data/Group_stat_Trans/Label_data_Complete");
                if ((pTVar4) != (null))
                {
                    pUVar7 = pTVar4.GetComponent<UILabel>();
                    pGVar12 = pUVar7.gameObject;
                    UtilityClass.SetActiveSafe(pGVar12, equipObj.mEnchantLevel == (3));
                    pUVar7.text = auStack_150_00.mDescriptionStr;
                    return;
                }
            }
        }
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result);
        return;
    }

    public void ClickSell(EquipmentObj DKEENLDPPDI, Action NMFGCGAFKFI)
    {
        TableManager pTVar1;
        string NIALLLEJJJA;
        string pSVar2;
        CommonMessageBox this_01;
        int iStack_11c;
        EquipmentObj GStack_118;

        var auStack_88 = DKEENLDPPDI;
        var equipObj = auStack_88;
        var onCallback_sell = NMFGCGAFKFI;
        pTVar1 = TableManager.Instance;
        NIALLLEJJJA = pTVar1.GetDescription("guardianmanage_0245");
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("guardianmanage_0075");
        this_01 = CommonMessageBox.Instance;
        var auStack_d0 = equipObj;
        GStack_118 = auStack_d0;
        iStack_11c = UIUtilityClass.GetEquipPrice(GStack_118);
        pSVar2 = UtilityClass.StrFormat_1("{0} {1}", pSVar2, iStack_11c);
        this_01.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar2, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
        {
            NetworkManager this_00;
            List<int> this_01;
            HttpData_SellEquipment BMNGCPCMGPJ;

            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            this_01 = new();
            this_01.Add(equipObj.mUID);
            BMNGCPCMGPJ = new(this_01);
            this_00.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
            {
                UIManager this_00;
                List<object> MGJDLBKDBCA;
                UserInfo this_01;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result);
                MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
                if ((MGJDLBKDBCA) != (null))
                {
                    this_01 = UserInfo.Instance;
                    this_01.UpdateEquipmentList(MGJDLBKDBCA);
                }
                if ((onCallback_sell) != (null))
                {
                    onCallback_sell.Invoke();
                    return;
                }
                return;
            }, true);
            return;
        });
        return;
    }
}