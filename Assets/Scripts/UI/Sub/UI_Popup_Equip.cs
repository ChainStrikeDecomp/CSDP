using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Equip : BaseSubUI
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
        Transform pTVar2;
        UILabel pUVar3;
        UILabel pUVar4;
        string pSVar6;
        GameObject pGVar7;
        TableManager pTVar8;
        UISprite pUVar9;
        UILabel pUVar10;
        UILabel[] plVar11;
        UILabel[] plVar12;
        int lVar13;
        int iVar15;
        List<EventDelegate> GKMEFHBPPKM;
        EEQUIPMENT_STAT_TYPE[] pGVar16;
        int uVar17;
        int[] pIVar18;
        EquipmentMainStr local_160;
        int local_f4;
        EquipmentObj GStack_f0;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_x");
        var pUVar3_01 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3_01.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Enchant");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        var auStack_a8 = DKEENLDPPDI;
        GStack_f0 = auStack_a8;
        local_f4 = UIUtilityClass.GetEquipEnchant(GStack_f0);
        pSVar6 = UtilityClass.StrFormat("+{0}", local_f4);
        pUVar4.text = pSVar6;
        pGVar7 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar7, (DKEENLDPPDI.mEnchantLevel) != (0));
        pTVar8 = TableManager.Instance;
        local_160 = pTVar8.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Item/Item");
        pUVar9 = pTVar2.GetComponent<UISprite>();
        UIUtilityClass.SetCommonRsc(pUVar9, local_160.mResource);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Item/Background");
        pUVar9 = pTVar2.GetComponent<UISprite>();
        pSVar6 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        if ((pUVar9) != (null))
        {
            pUVar9.spriteName = pSVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Title/Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            var bVar1 = DKEENLDPPDI.mPrefix_opt_type;
            if ((bVar1) != (EEQUIPMENT_STAT_TYPE.NONE))
            {
                pSVar6 = UIUtilityClass.GetDescription_EquipPrefix(bVar1);
                local_160.mNameDesStr = UtilityClass.StrFormat_1("{0} {1}", pSVar6, local_160.mNameDesStr);
            }
            pUVar4.text = local_160.mNameDesStr;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat_Main/Label_stat1");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar2 = pUVar4.transform;
            pTVar2 = pTVar2.Find("Label_data");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            bVar1 = DKEENLDPPDI.mMain_opt_type;
            pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
            if ((pUVar4) != (null))
            {
                pUVar4.text = pSVar6;
                pSVar6 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
                pUVar10.text = pSVar6;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Base/Group_Data/Group_stat_Main/Label_stat2");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar2 = pUVar4.transform;
                pTVar2 = pTVar2.Find("Label_data");
                pUVar10 = pTVar2.GetComponent<UILabel>();
                bVar1 = DKEENLDPPDI.mPrefix_opt_type;
                if ((bVar1) == (EEQUIPMENT_STAT_TYPE.NONE))
                {
                    pGVar7 = pUVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, false);
                }
                else
                {
                    pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
                    pUVar4.text = pSVar6;
                    pSVar6 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mPrefix_opt_type, DKEENLDPPDI.mPrefix_opt_value);
                    pUVar10.text = pSVar6;
                }
                plVar11 = new UILabel[4];
                plVar12 = new UILabel[4];
                uVar17 = 0;
                while (true)
                {
                    if ((plVar11.Length) <= (uVar17))
                    {
                        break;
                    }
                    pTVar2 = this.transform;
                    pSVar6 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", (uVar17) + (1));
                    pTVar2 = pTVar2.Find(pSVar6);
                    pUVar3 = pTVar2.GetComponent<UILabel>();
                    plVar11[(uVar17)] = pUVar3;
                    pTVar2 = pUVar3.transform;
                    pTVar2 = pTVar2.Find("Label_data");
                    pUVar3 = pTVar2.GetComponent<UILabel>();
                    plVar12[(uVar17)] = pUVar3;
                    pUVar3 = plVar11[(uVar17)];
                    pGVar7 = pUVar3.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, false);
                    uVar17 = (uVar17) + (1);
                }
                uVar17 = 0;
                while (true)
                {
                    if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar17))
                    {
                        var plVar11_00 = new UISprite[6];
                        uVar17 = 0;
                        while (true)
                        {
                            if ((plVar11_00.Length) <= (uVar17))
                            {
                                break;
                            }
                            pTVar2 = this.transform;
                            pSVar6 = UtilityClass.StrFormat("Base/Group_Data/GradeGroup/Grade{0}", uVar17);
                            pTVar2 = pTVar2.Find(pSVar6);
                            var pUVar3_00 = pTVar2.GetComponent<UISprite>();
                            plVar11_00[(uVar17)] = pUVar3_00;
                            pGVar7 = pUVar3_00.gameObject;
                            UtilityClass.SetActiveSafe(pGVar7, false);
                            uVar17 = (uVar17) + (1);
                        }
                        pTVar8 = TableManager.Instance;
                        local_160 = pTVar8.GetEquipmentMainTable(DKEENLDPPDI.mID);
                        if (((local_160.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && 0 < DKEENLDPPDI.mGrade)
                        {
                            iVar15 = DKEENLDPPDI.mGrade;
                            uVar17 = 0;
                            do
                            {
                                if ((uVar17) < (plVar11_00.Length))
                                {
                                    pUVar9 = plVar11_00[(uVar17)];
                                    pGVar7 = pUVar9.gameObject;
                                    UtilityClass.SetActiveSafe(pGVar7, true);
                                    pUVar9 = plVar11_00[(uVar17)];
                                    iVar15 = DKEENLDPPDI.mEnchantLevel;
                                    pSVar6 = UIUtilityClass.GetSpriteName_Grade((iVar15) == (0x10));
                                    pUVar9.spriteName = pSVar6;
                                    iVar15 = DKEENLDPPDI.mGrade;
                                }
                                uVar17 = (uVar17) + (1);
                            } while ((uVar17) < (iVar15));
                        }
                        pTVar2 = this.transform;
                        pTVar2 = pTVar2.Find("Base/Group_Data/Set Effect/Label_Set");
                        if ((pTVar2) != (null))
                        {
                            pUVar4 = pTVar2.GetComponent<UILabel>();
                            pSVar6 = UIUtilityClass.GetDescription_EquipSetEffect_Full(local_160.mSetType);
                            pUVar4.text = pSVar6;
                            pTVar2 = this.transform;
                            pTVar2 = pTVar2.Find("Base/Item/SetIcon");
                            if ((pTVar2) != (null))
                            {
                                pUVar9 = pTVar2.GetComponent<UISprite>();
                                UIUtilityClass.SetSprite_EquipSetOption(pUVar9, local_160.mSetType);
                                pTVar2 = this.transform;
                                pTVar2 = pTVar2.Find("Base/Item/Icon_WorldBoss");
                                if ((pTVar2) != (null))
                                {
                                    pGVar7 = pTVar2.gameObject;
                                    if ((pGVar7) != (null))
                                    {
                                        pGVar7.SetActive((local_160.mIsWorldBoss) != (false));
                                        return;
                                    }
                                }
                            }
                        }
                    }
                    lVar13 = uVar17;
                    pUVar4 = plVar11[(lVar13)];
                    pGVar16 = DKEENLDPPDI.mSub_opt_type_list;
                    bVar1 = pGVar16[lVar13];
                    pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
                    pUVar4.text = pSVar6;
                    pUVar4 = plVar12[(lVar13)];
                    pGVar16 = DKEENLDPPDI.mSub_opt_type_list;
                    if ((pGVar16.Length) <= (uVar17))
                    {
                        break;
                    }
                    pIVar18 = DKEENLDPPDI.mSub_opt_value_list;
                    pSVar6 = UIUtilityClass.GetDescription_StatValue_1((pGVar16[lVar13]), pIVar18[lVar13]);
                    pUVar4.text = pSVar6;
                    pUVar4 = plVar11[(lVar13)];
                    pGVar7 = pUVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                    uVar17 = (uVar17) + (1);
                }
            }
        }
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Equip);
        return;
    }
}