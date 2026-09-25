using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Awaken_Result : BaseSubUI
{
    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public void SetData(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> GKMEFHBPPKM;
        EquipmentObj GStack_d0;
        EquipmentObj GStack_88;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        GStack_88 = DKEENLDPPDI;
        this.SetEquipInfo(GStack_88);
        GStack_d0 = DKEENLDPPDI;
        this.SetStatInfo(GStack_d0);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        var pUVar2_00 = pTVar1.GetComponent<UIPlayTween>();
        pUVar2_00.Play(true);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0140");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Result");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0144");
        pUVar3.text = pSVar5;
        return;
    }

    public void ClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken_Result);
        return;
    }

    public void SetEquipInfo(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar1;
        string pSVar2;
        GameObject pGVar3;
        TableManager this_00;
        UISprite pUVar4;
        UILabel this_01;
        int iVar5;
        EquipmentObj GStack_110;
        EquipmentMainStr GStack_c8;

        iVar5 = 0;
        do
        {
            pTVar1 = this.transform;
            pSVar2 = UtilityClass.StrFormat("Base/Group_Enchant/GradeGroup _Awaken/Grade{0}", iVar5);
            pTVar1 = pTVar1.Find(pSVar2);
            pGVar3 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, (iVar5) < (DKEENLDPPDI.mGrade));
            iVar5 = (iVar5) + (1);
        } while ((iVar5) != (6));
        this_00 = TableManager.Instance;
        GStack_c8 = this_00.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Item/Item");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(pUVar4, GStack_c8.mResource);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Label_Name");
        this_01 = pTVar1.GetComponent<UILabel>();
        GStack_110 = DKEENLDPPDI;
        pSVar2 = UIUtilityClass.GetEquipName(GStack_110);
        this_01.text = pSVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Item/Background");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pSVar2 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar4.spriteName = pSVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Item/SetIcon");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        UIUtilityClass.SetSprite_EquipSetOption(pUVar4, GStack_c8.mSetType);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Enchant/Item/Icon_WorldBoss");
        pGVar3 = pTVar1.gameObject;
        pGVar3.SetActive((GStack_c8.mIsWorldBoss) != (false));
        return;
    }

    public void SetStatInfo(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar2;
        UILabel pUVar3;
        UILabel this_00;
        string pSVar4;
        UILabel pUVar6;
        GameObject pGVar8;
        UILabel ppUVar11;
        int uVar13;
        EEQUIPMENT_STAT_TYPE[] pGVar14;
        int[] pIVar15;
        UILabel ppUVar17;
        int iStack_64;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat/Label_stat1/Label_data");
        this_00 = pTVar2.GetComponent<UILabel>();
        var bVar1 = DKEENLDPPDI.mMain_opt_type;
        if ((bVar1) == (EEQUIPMENT_STAT_TYPE.NONE))
        {
            pGVar8 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
        }
        else
        {
            pSVar4 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar3.text = pSVar4;
            pSVar4 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
            this_00.text = pSVar4;
        }
        var lVar5 = new Stat[4];
        uVar13 = 0;
        while (true)
        {
            if (lVar5.Length <= (uVar13))
            {
                break;
            }
            pTVar2 = this.transform;
            iStack_64 = (uVar13) + (2);
            pSVar4 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", iStack_64);
            pTVar2 = pTVar2.Find(pSVar4);
            pUVar6 = pTVar2.GetComponent<UILabel>();
            lVar5[uVar13].mLbName = pUVar6;
            pTVar2 = pTVar2.Find("Label_data");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            lVar5[uVar13].mLbValue = pUVar6;
            uVar13 = (uVar13) + (1);
        }
        var uVar10 = 0;
        while (true)
        {
            pGVar8 = lVar5[uVar10].mLbName.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = lVar5[uVar10].mLbValue.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            if ((uVar10) == (3))
            {
                break;
            }
            uVar10 = (uVar10) + (1);
        }
        uVar13 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar13))
            {
                return;
            }
            ppUVar11 = lVar5[uVar13].mLbName;
            pUVar3 = ppUVar11;
            pGVar8 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            ppUVar17 = lVar5[uVar13].mLbValue;
            pUVar3 = ppUVar17;
            pGVar8 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pGVar14 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar3 = ppUVar11;
            bVar1 = pGVar14[uVar13];
            pSVar4 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar3.text = pSVar4;
            pGVar14 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar3 = ppUVar17;
            if ((pGVar14) == (null))
            {
                break;
            }
            pIVar15 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar4 = UIUtilityClass.GetDescription_StatValue_1(pGVar14[uVar13], pIVar15[uVar13]);
            pUVar3.text = pSVar4;
            uVar13 = (uVar13) + (1);
        }
    }
}