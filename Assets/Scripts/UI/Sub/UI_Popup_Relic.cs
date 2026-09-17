using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Relic : BaseSubUI
{
    public void Start()
    {
        Vector3 value;
        bool bVar1;
        TableManager this_00;
        ChatManager this_01;
        Transform pTVar2;
        Vector3 VStack_30;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar1)
        {
            this_01 = ChatManager.Instance;
            bVar1 = this_01.IsActive();
            if (bVar1)
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Background");
                VStack_30 = new(0.0f, 0.0f, -(2.0f));
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                pTVar2.localPosition = value;
            }
        }
        return;
    }

    public void Init(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;
        Transform pTVar3;
        UIButton pUVar4;
        TableManager pTVar5;
        UISprite pUVar6;
        string pSVar7;
        UILabel pUVar8;
        UILabel[] plVar9;
        UILabel[] plVar10;
        GameObject pGVar13;
        int uVar14;
        EEQUIPMENT_STAT_TYPE[] pGVar15;
        int[] pIVar16;
        int iVar17;
        List<EventDelegate> GKMEFHBPPKM;
        int lVar18;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_x");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar5 = TableManager.Instance;
        var local_150 = pTVar5.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/Item");
        pUVar6 = pTVar3.GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(pUVar6, local_150.mResource);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/Background");
        pUVar6 = pTVar3.GetComponent<UISprite>();
        pSVar7 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar6.spriteName = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Title/Label");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        var bVar2 = DKEENLDPPDI.mPrefix_opt_type;
        if ((bVar2) != (EEQUIPMENT_STAT_TYPE.NONE))
        {
            pSVar7 = UIUtilityClass.GetDescription_EquipPrefix(bVar2);
            local_150.mNameDesStr = UtilityClass.StrFormat_1("{0} {1}", pSVar7, local_150.mNameDesStr);
        }
        pUVar8.text = local_150.mNameDesStr;
        plVar9 = new UILabel[4];
        plVar10 = new UILabel[4];
        uVar14 = 0;
        while (true)
        {
            if ((plVar9.Length) <= (uVar14))
            {
                break;
            }
            pTVar3 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", (uVar14) + (1));
            pTVar3 = pTVar3.Find(pSVar7);
            var pUVar4_00 = pTVar3.GetComponent<UILabel>();
            plVar9[uVar14] = pUVar4_00;
            pTVar3 = pUVar4_00.transform;
            pTVar3 = pTVar3.Find("Label_data");
            pUVar4_00 = pTVar3.GetComponent<UILabel>();
            plVar10[uVar14] = pUVar4_00;
            pUVar4_00 = plVar9[uVar14];
            pGVar13 = pUVar4_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar13, false);
            uVar14 = (uVar14) + (1);
        }
        uVar14 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar14))
            {
                break;
            }
            lVar18 = uVar14;
            pUVar8 = plVar9[lVar18];
            pGVar15 = DKEENLDPPDI.mSub_opt_type_list;
            bVar2 = pGVar15[lVar18];
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar8.text = pSVar7;
            pGVar15 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar8 = plVar10[lVar18];
            pIVar16 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(pGVar15[lVar18], pIVar16[lVar18]);
            pUVar8.text = pSVar7;
            pUVar8 = plVar9[lVar18];
            pGVar13 = pUVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar13, true);
            uVar14 = (uVar14) + (1);
        }
        iVar17 = 0;
        do
        {
            pTVar3 = this.transform;
            iVar1 = (iVar17) + (1);
            pSVar7 = UtilityClass.StrFormat("Base/Item/Trans/{0}", iVar1);
            pTVar3 = pTVar3.Find(pSVar7);
            pGVar13 = pTVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar13, (iVar17) < (DKEENLDPPDI.mEnchantLevel));
            iVar17 = iVar1;
        } while ((iVar1) != (3));
        pTVar5 = TableManager.Instance;
        var GStack_c8 = pTVar5.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_c8.mSetType);
        pUVar8.text = pSVar7;
        pTVar5 = TableManager.Instance;
        var local_150_00 = pTVar5.GetSkillTableLevelData(local_150.mSkill_id, 1);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pGVar13 = pTVar3.gameObject;
        iVar17 = DKEENLDPPDI.mEnchantLevel;
        UtilityClass.SetActiveSafe(pGVar13, (iVar17) != (3));
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar7 = pTVar5.GetDescription("equipment07");
        pUVar8.text = pSVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Trans/Label_Trans/Label_data");
        pUVar8 = pTVar3.GetComponent<UILabel>();
        if ((pUVar8) != (null))
        {
            pUVar8.text = local_150_00.mDescriptionStr;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Trans/Label_data_Complete");
            pUVar8 = pTVar3.GetComponent<UILabel>();
            pGVar13 = pUVar8.gameObject;
            UtilityClass.SetActiveSafe(pGVar13, (DKEENLDPPDI.mEnchantLevel) == (3));
            pUVar8.text = local_150_00.mDescriptionStr;
            pTVar3 = this.transform;
            if ((pTVar3) != (null))
            {
                pTVar3 = pTVar3.Find("Base/Item/SetIcon");
                if ((pTVar3) != (null))
                {
                    pUVar6 = pTVar3.GetComponent<UISprite>();
                    UIUtilityClass.SetSprite_EquipSetOption(pUVar6, local_150.mSetType);
                    return;
                }
            }
        }
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic);
        return;
    }
}