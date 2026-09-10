using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Reward_Equip : BaseSubUI
{
    private Action IOHKNGGGLHK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private GameDefine.EEQUIPMENT_SET_TYPE OLHLBJKCHNK;

    public void Init(EquipmentObj DKEENLDPPDI, Action BODIMOANDDD)
    {
        int iVar1;
        EquipmentObj pGVar2;
        var uVar3;
        int iVar6;
        Transform pTVar7;
        Transform pTVar8;
        UIPlayTween pUVar9;
        ParticleSystem[] pUVar10;
        GameObject pGVar11;
        TableManager pTVar12;
        Transform pTVar13;
        UILabel pUVar14;
        string pSVar16;
        UISprite pUVar17;
        string pSVar18;
        Callback this_00;
        int uVar20;
        EEQUIPMENT_SET_TYPE GVar21;
        List<EventDelegate> GKMEFHBPPKM;
        EEQUIPMENT_STAT_TYPE[] pGVar22;
        int iVar23;
        int[] pIVar24;

        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Background");
        pGVar2 = this.IADMJNAMAEE;
        this.IOHKNGGGLHK = BODIMOANDDD;
        pGVar2 = DKEENLDPPDI;
        pTVar8 = this.transform;
        pUVar9 = pTVar8.GetComponent<UIPlayTween>();
        pUVar9.Play(true);
        pUVar10 = this.GetComponentsInChildren<ParticleSystem>();
        uVar20 = 0;
        while (true)
        {
            if ((pUVar10.Length) <= (uVar20))
            {
                break;
            }
            pUVar10[uVar20].Play();
            uVar20 = (uVar20) + (1);
        }
        var uVar4 = this.IADMJNAMAEE.mSlot;
        pTVar8 = pTVar7.Find("Equip");
        pGVar11 = pTVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, (uVar4) != EEQUIPMENT_SLOT.SET_STONE);
        pTVar8 = pTVar7.Find("Relic");
        pGVar11 = pTVar8.gameObject;
        UtilityClass.SetActiveSafe(pGVar11, (uVar4) == EEQUIPMENT_SLOT.SET_STONE);
        if ((uVar4) == EEQUIPMENT_SLOT.SET_STONE)
        {
            pTVar8 = pTVar7.Find("Relic");
            pTVar12 = TableManager.Instance;
            var auStack_e8 = pTVar12.GetEquipmentMainTable(pGVar2.mID);
            pTVar13 = pTVar7.Find("Title/Label");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pTVar12 = TableManager.Instance;
            pSVar16 = UtilityClass.StrFormat("equipment_name_3{0:D2}00", (int)auStack_e8.mSetType);
            pSVar16 = pTVar12.GetDescription(pSVar16);
            pUVar14.text = pSVar16;
            pTVar13 = pTVar7.Find("Title/Label_Enchant");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pUVar14.text = string.Empty;
            pTVar13 = pTVar8.Find("Item/SetIcon");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            UIUtilityClass.SetSprite_EquipSetOption(pUVar17, auStack_e8.mSetType);
            pTVar13 = pTVar8.Find("Item/Background");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            pIVar24 = this.IADMJNAMAEE.mSub_opt_value_list;
            pSVar16 = UIUtilityClass.GetSpriteName_EquipBackground(pIVar24.Length);
            pUVar17.spriteName = pSVar16;
            pTVar13 = pTVar8.Find("Item/Item");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            UIUtilityClass.SetCommonRsc(pUVar17, auStack_e8.mResource);
            iVar23 = 0;
            do
            {
                iVar1 = (iVar23) + (1);
                pSVar16 = UtilityClass.StrFormat("Item/Trans/{0}", iVar1);
                pTVar13 = pTVar8.Find(pSVar16);
                pGVar11 = pTVar13.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, (iVar23) < (this.IADMJNAMAEE.mEnchantLevel));
                iVar23 = iVar1;
            } while ((iVar1) != (3));
            pTVar13 = pTVar8.Find("Group_Data/Set Effect/Label_Set");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pSVar16 = UIUtilityClass.GetDescription_SetNum(auStack_e8.mSetType);
            pSVar18 = UIUtilityClass.GetDescription_EquipSetEffect_Simple(auStack_e8.mSetType);
            pSVar16 = UtilityClass.StrFormat_1("{0} {1}", pSVar16, pSVar18);
            pUVar14.text = pSVar16;
            var uVar25 = 0;
            do
            {
                uVar3 = (uVar25) + (1);
                GVar21 = uVar3;
                pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", (int)GVar21);
                pTVar13 = pTVar8.Find(pSVar16);
                pGVar11 = pTVar13.gameObject;
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                UtilityClass.SetActiveSafe(pGVar11, (uVar25) < (pGVar22.Length));
                pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", (int)GVar21);
                pTVar13 = pTVar8.Find(pSVar16);
                pGVar11 = pTVar13.gameObject;
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                UtilityClass.SetActiveSafe(pGVar11, (uVar25) < (pGVar22.Length));
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                if ((uVar25) < (pGVar22.Length))
                {
                    pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", (int)GVar21);
                    pTVar13 = pTVar8.Find(pSVar16);
                    pUVar14 = pTVar13.GetComponent<UILabel>();
                    pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                    var bVar5 = pGVar22[uVar25];
                    pSVar16 = UIUtilityClass.GetDescription_StatName(bVar5);
                    pUVar14.text = pSVar16;
                    pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", (int)GVar21);
                    pTVar13 = pTVar8.Find(pSVar16);
                    pUVar14 = pTVar13.GetComponent<UILabel>();
                    pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                    pIVar24 = this.IADMJNAMAEE.mSub_opt_value_list;
                    pSVar16 = UIUtilityClass.GetDescription_StatValue_1(pGVar22[uVar25], pIVar24[uVar25]);
                    pUVar14.text = pSVar16;
                }
                uVar25 = uVar3;
            } while ((uVar3) != (4));
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Trans/Label_Trans");
            pGVar11 = pTVar13.gameObject;
            iVar23 = this.IADMJNAMAEE.mEnchantLevel;
            UtilityClass.SetActiveSafe(pGVar11, (iVar23) != (3));
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Trans/Label_Trans");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pTVar12 = TableManager.Instance;
            pSVar16 = pTVar12.GetDescription("equipment07");
            pUVar14.text = pSVar16;
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Trans/Label_Trans/Label_data");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pTVar12 = TableManager.Instance;
            pSVar16 = pTVar12.GetDescription("equipment08");
            pUVar14.text = pSVar16;
            pTVar8 = pTVar8.Find("Group_Data/Group_stat_Trans/Label_data_Complete");
            pUVar14 = pTVar8.GetComponent<UILabel>();
            pGVar11 = pUVar14.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, (this.IADMJNAMAEE.mEnchantLevel) == (3));
            pTVar12 = TableManager.Instance;
            var auStack_e8_1 = pTVar12.GetSkillTableLevelData(auStack_e8.mSkill_id, 1);
            pUVar14.text = auStack_e8_1.mDescription;
        }
        else
        {
            pTVar8 = pTVar7.Find("Equip");
            pTVar12 = TableManager.Instance;
            var auStack_e8 = pTVar12.GetEquipmentMainTable(pGVar2.mID);
            pTVar13 = pTVar7.Find("Title/Label");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            var aGStack_130 = pGVar2;
            var GStack_178 = aGStack_130;
            pSVar16 = UIUtilityClass.GetEquipName(GStack_178);
            pUVar14.text = pSVar16;
            pTVar13 = pTVar7.Find("Title/Label_Enchant");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            var GStack_1c0 = pGVar2;
            iVar6 = UIUtilityClass.GetEquipEnchant(GStack_1c0);
            pSVar16 = string.Empty;
            if ((iVar6) != (0))
            {
                pSVar16 = UtilityClass.StrFormat("+{0}", iVar6);
            }
            pUVar14.text = pSVar16;
            pTVar13 = pTVar8.Find("Item/SetIcon");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            UIUtilityClass.SetSprite_EquipSetOption(pUVar17, auStack_e8.mSetType);
            pTVar13 = pTVar8.Find("Item/Icon_WorldBoss");
            pGVar11 = pTVar13.gameObject;
            pGVar11.SetActive((auStack_e8.mIsWorldBoss) != (false));
            pTVar13 = pTVar8.Find("Item/Background");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            pIVar24 = this.IADMJNAMAEE.mSub_opt_value_list;
            pSVar16 = UIUtilityClass.GetSpriteName_EquipBackground(pIVar24.Length);
            pUVar17.spriteName = pSVar16;
            pTVar13 = pTVar8.Find("Item/Item");
            pUVar17 = pTVar13.GetComponent<UISprite>();
            UIUtilityClass.SetCommonRsc(pUVar17, auStack_e8.mResource);
            iVar23 = 0;
            do
            {
                pSVar16 = UtilityClass.StrFormat("Group_Data/GradeGroup/Grade{0}", iVar23);
                pTVar13 = pTVar8.Find(pSVar16);
                pUVar17 = pTVar13.GetComponent<UISprite>();
                iVar1 = this.IADMJNAMAEE.mEnchantLevel;
                pSVar16 = UIUtilityClass.GetSpriteName_Grade((iVar1) == (0x10));
                pUVar17.spriteName = pSVar16;
                pGVar11 = pUVar17.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, (iVar23) < (this.IADMJNAMAEE.mGrade));
                iVar23 = (iVar23) + (1);
            } while ((iVar23) != (6));
            pTVar13 = pTVar8.Find("Group_Data/Set Effect/Label_Set");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pSVar16 = UIUtilityClass.GetDescription_SetNum(auStack_e8.mSetType);
            pSVar18 = UIUtilityClass.GetDescription_EquipSetEffect_Simple(auStack_e8.mSetType);
            pSVar16 = UtilityClass.StrFormat_1("{0} {1}", pSVar16, pSVar18);
            pUVar14.text = pSVar16;
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat1");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pSVar16 = UIUtilityClass.GetDescription_StatName(this.IADMJNAMAEE.mMain_opt_type);
            pUVar14.text = pSVar16;
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat1/Label_data");
            pUVar14 = pTVar13.GetComponent<UILabel>();
            pSVar16 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mMain_opt_type, this.IADMJNAMAEE.mMain_opt_value);
            pUVar14.text = pSVar16;
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat2");
            pGVar11 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, (this.IADMJNAMAEE.mPrefix_opt_type) != (0));
            pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat2/Label_data");
            pGVar11 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar11, (this.IADMJNAMAEE.mPrefix_opt_type) != (0));
            if ((this.IADMJNAMAEE.mPrefix_opt_type) != (0))
            {
                pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat2");
                pUVar14 = pTVar13.GetComponent<UILabel>();
                var bVar5 = this.IADMJNAMAEE.mPrefix_opt_type;
                pSVar16 = UIUtilityClass.GetDescription_StatName(bVar5);
                pUVar14.text = pSVar16;
                pTVar13 = pTVar8.Find("Group_Data/Group_stat_Main/Label_stat2/Label_data");
                pUVar14 = pTVar13.GetComponent<UILabel>();
                pSVar16 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mPrefix_opt_type, this.IADMJNAMAEE.mPrefix_opt_value);
                pUVar14.text = pSVar16;
            }
            var uVar25 = 0;
            do
            {
                uVar3 = (uVar25) + (1);
                GVar21 = uVar3;
                pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", (int)GVar21);
                pTVar13 = pTVar8.Find(pSVar16);
                pGVar11 = pTVar13.gameObject;
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                UtilityClass.SetActiveSafe(pGVar11, (uVar25) < (pGVar22.Length));
                pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", (int)GVar21);
                pTVar13 = pTVar8.Find(pSVar16);
                pGVar11 = pTVar13.gameObject;
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                UtilityClass.SetActiveSafe(pGVar11, (uVar25) < (pGVar22.Length));
                pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                if ((uVar25) < (pGVar22.Length))
                {
                    pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", (int)GVar21);
                    pTVar13 = pTVar8.Find(pSVar16);
                    pUVar14 = pTVar13.GetComponent<UILabel>();
                    pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                    var bVar5 = pGVar22[uVar25];
                    pSVar16 = UIUtilityClass.GetDescription_StatName(bVar5);
                    pUVar14.text = pSVar16;
                    pSVar16 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", (int)GVar21);
                    pTVar13 = pTVar8.Find(pSVar16);
                    pUVar14 = pTVar13.GetComponent<UILabel>();
                    pGVar22 = this.IADMJNAMAEE.mSub_opt_type_list;
                    pIVar24 = this.IADMJNAMAEE.mSub_opt_value_list;
                    pSVar16 = UIUtilityClass.GetDescription_StatValue_1(pGVar22[uVar25], pIVar24[uVar25]);
                    pUVar14.text = pSVar16;
                }
                uVar25 = uVar3;
            } while ((uVar3) != (4));
        }
        pTVar7 = pTVar7.Find("Btn_x");
        if ((pTVar7) != (null))
        {
            var pUVar9_1 = pTVar7.GetComponent<UIButton>();
            if ((pUVar9_1) != (null))
            {
                GKMEFHBPPKM = pUVar9_1.onClick;
                EventDelegate.Set(GKMEFHBPPKM, UI_Popup_Reward_Equip__Init_b__3_0);
                pGVar11 = this.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, true);
                return;
            }
        }
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;
        this.CustomBackFunction();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip);
        if ((this.IOHKNGGGLHK) != (null))
        {
            this.IOHKNGGGLHK.Invoke();
            return;
        }
        return;
    }
}