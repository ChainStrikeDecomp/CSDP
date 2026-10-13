using System;
using System.Collections.Generic;
using System.Linq;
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
        int uVar3;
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
        this.IADMJNAMAEE = DKEENLDPPDI;
        pGVar2 = this.IADMJNAMAEE;
        this.IOHKNGGGLHK = BODIMOANDDD;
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
                GVar21 = (EEQUIPMENT_SET_TYPE)uVar3;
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
                GVar21 = (EEQUIPMENT_SET_TYPE)uVar3;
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
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip);
                    if ((this.IOHKNGGGLHK) != (null))
                    {
                        this.IOHKNGGGLHK.Invoke();
                        return;
                    }
                    return;
                });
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

    public void InitSelectEquipPackage(int DACPJPKFMAG, int MEOPKJCPHEK, EEQUIPMENT_SET_TYPE OGDMNBKFDAK, Action KHEGDFADIMO)
    {
        int iVar1;
        string ppSVar2;
        bool bVar5;
        Transform pTVar7;
        UIButton pUVar8;
        GameObject pGVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UISprite pUVar13;
        UIAtlas x;
        string value;
        object[] pGVar15;
        List<EventDelegate> pLVar17;
        int iVar18;
        int iStack_90;
        int iStack_8c;
        CommonRscStr GStack_88;
        int iStack_64;
        List<int> pOVar6;

        var id = DACPJPKFMAG;
        this.IOHKNGGGLHK = KHEGDFADIMO;
        this.OLHLBJKCHNK = 0;
        pOVar6 = new();
        var idxList = pOVar6;
        pOVar6.Add(MEOPKJCPHEK);
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Background");
        var tr = pTVar7;
        pTVar7 = this.transform;
        var pUVar8_1 = pTVar7.GetComponent<UIPlayTween>();
        pUVar8_1.Play(true);
        pTVar7 = tr.Find("Group_Fx");
        pGVar9 = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pTVar7 = tr.Find("Equip");
        pGVar9 = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, true);
        pTVar7 = tr.Find("Relic");
        pGVar9 = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        var eqTr = tr.Find("Equip");
        pTVar7 = pTVar7.Find("Title/Label");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("legend_equip_box_0001");
        pUVar10.text = pSVar12;
        pTVar7 = tr.Find("Title/Label_Enchant");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        pUVar10.text = String.Empty;
        pTVar7 = eqTr.Find("Item/SetIcon");
        bVar5 = pTVar7 != null;
        if (bVar5)
        {
            pTVar7 = eqTr.Find("Item/SetIcon");
            pGVar9 = pTVar7.gameObject;
            var uVar3 = this.OLHLBJKCHNK;
            UtilityClass.SetActiveSafe(pGVar9, (uVar3) != (0));
            pTVar7 = eqTr.Find("Item/SetIcon");
            pUVar13 = pTVar7.GetComponent<UISprite>();
            UIUtilityClass.SetSprite_EquipSetOption(pUVar13, OGDMNBKFDAK);
        }
        pTVar7 = eqTr.Find("Item/Icon_WorldBoss");
        bVar5 = pTVar7 != null;
        if (bVar5)
        {
            pTVar7 = eqTr.Find("Item/Icon_WorldBoss");
            pGVar9 = pTVar7.gameObject;
            pGVar9.SetActive(false);
        }
        iStack_64 = id;
        pSVar12 = string.Format("equip_{0}", iStack_64);
        pTVar7 = eqTr.Find("Item/Item");
        pUVar13 = pTVar7.GetComponent<UISprite>();
        pTVar11 = TableManager.Instance;
        GStack_88 = pTVar11.GetCommonRscInfoByKey(pSVar12);
        x = UIUtilityClass.LoadAtlas(GStack_88.mRsc1);
        var x_00 = pUVar13.atlas;
        bVar5 = x != null;
        if (bVar5)
        {
            bVar5 = x_00 != null;
            if (bVar5)
            {
                pSVar12 = x_00.name;
                value = x.name;
                bVar5 = pSVar12.Equals(value);
                if (!(bVar5))
                {
                    pUVar13.atlas = x;
                }
            }
        }
        pSVar12 = pUVar13.spriteName;
        bVar5 = pSVar12.Equals(GStack_88.mRsc1_Sprite);
        if (!(bVar5))
        {
            pUVar13.spriteName = GStack_88.mRsc1_Sprite;
        }
        pTVar7 = eqTr.Find("Item/Background");
        pUVar13 = pTVar7.GetComponent<UISprite>();
        pSVar12 = UIUtilityClass.GetSpriteName_EquipBackground(4);
        pUVar13.spriteName = pSVar12;
        var pOVar6_1 = eqTr;
        bVar5 = true;
        iVar18 = 0;
        do
        {
            pSVar12 = UtilityClass.StrFormat("Group_Data/GradeGroup/Grade{0}", iVar18);
            pTVar7 = pOVar6_1.Find(pSVar12);
            pUVar13 = pTVar7.GetComponent<UISprite>();
            pSVar12 = UIUtilityClass.GetSpriteName_Grade(false);
            pUVar13.spriteName = pSVar12;
            pGVar9 = pUVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, bVar5);
            pOVar6_1 = eqTr;
            iVar1 = (iVar18) + (1);
            bVar5 = (iVar18) < (5);
            iVar18 = iVar1;
        } while ((iVar1) != (6));
        pTVar7 = pOVar6_1.Find("Group_Data/Set Effect");
        bVar5 = pTVar7 != null;
        if (bVar5)
        {
            pTVar7 = eqTr.Find("Group_Data/Set Effect");
            pGVar9 = pTVar7.gameObject;
            pGVar9.SetActive(false);
        }
        pTVar7 = eqTr.Find("Group_Data/Group_stat_Main/Label_stat1");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("legend_equip_box_0002");
        pUVar10.text = pSVar12;
        pTVar7 = eqTr.Find("Group_Data/Group_stat_Main/Label_stat1/Label_data");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        pGVar15 = Array.Empty<object>();
        pSVar12 = string.Format("?? [FFFF1A]%", pGVar15);
        pUVar10.text = pSVar12;
        pTVar7 = eqTr.Find("Group_Data/Group_stat_Main/Label_stat2");
        bVar5 = pTVar7 != null;
        if (bVar5)
        {
            pTVar7 = eqTr.Find("Group_Data/Group_stat_Main/Label_stat2");
            pGVar9 = pTVar7.gameObject;
            pGVar9.SetActive(false);
        }
        iVar18 = 1;
        do
        {
            pOVar6_1 = eqTr;
            pSVar12 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", iVar18);
            pTVar7 = pOVar6_1.Find(pSVar12);
            pGVar9 = pTVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pOVar6_1 = eqTr;
            iStack_64 = iVar18;
            pSVar12 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", iStack_64);
            pTVar7 = pOVar6_1.Find(pSVar12);
            pGVar9 = pTVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, true);
            pOVar6_1 = eqTr;
            iStack_8c = iVar18;
            pSVar12 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", iStack_8c);
            pTVar7 = pOVar6_1.Find(pSVar12);
            pUVar10 = pTVar7.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("legend_equip_box_0003");
            pUVar10.text = pSVar12;
            pOVar6_1 = eqTr;
            iStack_90 = iVar18;
            pSVar12 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}/Label_data", iStack_90);
            pTVar7 = pOVar6_1.Find(pSVar12);
            pUVar10 = pTVar7.GetComponent<UILabel>();
            iVar1 = id;
            pGVar15 = Array.Empty<object>();
            ppSVar2 = "??";
            if ((iVar1) != (0x2ee1))
            {
                ppSVar2 = "?? [FFFF1A]%";
            }
            pSVar12 = string.Format(ppSVar2, pGVar15);
            pUVar10.text = pSVar12;
            iVar18 = (iVar18) + (1);
        } while ((iVar18) != (5));
        pTVar7 = tr.Find("Btn_x");
        pUVar8 = pTVar7.GetComponent<UIButton>();
        pLVar17 = pUVar8.onClick;
        EventDelegate.Set(pLVar17, () =>
        {
            UIManager this_00;
            Action this_01;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip);
            if ((this.IOHKNGGGLHK) != (null))
            {
                this_01 = this.IOHKNGGGLHK;
                this_01.Invoke();
                return;
            }
            return;
        });
        var pUVar8_2 = tr.GetComponent<TweenScale>();
        pLVar17 = pUVar8_2.onFinished;
        EventDelegate.Set(pLVar17, () =>
        {
            Transform pTVar1;
            GameObject pGVar2;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("UI_Popup_Reward_Equip_Btn_Set");
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("UI_Popup_Reward_Equip_Btn_Ok");
            pGVar2 = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            return;
        });
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("UI_Popup_Reward_Equip_Btn_Set");
        pUVar8 = pTVar7.GetComponent<UIButton>();
        if ((pUVar8) != (null))
        {
            pTVar7 = pUVar8.transform;
            pTVar7 = pTVar7.Find("Type_Label1");
            pUVar10 = pTVar7.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("legend_equip_box_0004");
            pUVar10.text = pSVar12;
            pLVar17 = pUVar8.onClick;
            EventDelegate.Set(pLVar17, () =>
            {
                GameObject BGPFPBHEKJL;
                UIManager this_00;
                UI_Limitedgoods_Equip_Popup this_01;

                BGPFPBHEKJL = this.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this_00 = UIManager.Instance;
                if ((this_00) != (null))
                {
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Equip_Popup) as UI_Limitedgoods_Equip_Popup;
                    this_01.SetChooseType(id, this.OLHLBJKCHNK, this.IOHKNGGGLHK);
                    return;
                }
            });
            pTVar7 = this.transform;
            pTVar7 = pTVar7.Find("UI_Popup_Reward_Equip_Btn_Ok");
            pUVar8 = pTVar7.GetComponent<UIButton>();
            pTVar7 = pUVar8.transform;
            if ((pTVar7) != (null))
            {
                pTVar7 = pTVar7.Find("Type_Label1");
                pUVar10 = pTVar7.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                pSVar12 = pTVar11.GetDescription("legend_equip_box_0005");
                pUVar10.text = pSVar12;
                if ((pUVar8) != (null))
                {
                    pLVar17 = pUVar8.onClick;
                    EventDelegate.Set(pLVar17, () =>
                    {
                        int item;
                        string pSVar1;
                        List<int> this_00;
                        NetworkManager this_01;
                        HttpData_GetMailBoxItemReward this_02;
                        CommonMessageBox this_03;
                        TableManager this_04;
                        List<int> CPMFBCJPMFF;
                        int iStack_38;
                        int iStack_34;

                        if ((this.OLHLBJKCHNK) == (0))
                        {
                            this_03 = CommonMessageBox.Instance;
                            this_04 = TableManager.Instance;
                            pSVar1 = this_04.GetDescription("legend_equip_box_0020");
                            this_03.ShowOk(pSVar1, string.Empty, string.Empty, null);
                            return;
                        }
                        iStack_34 = id;
                        iStack_38 = ((int)this.OLHLBJKCHNK) - (1);
                        pSVar1 = string.Format("{0}{1:D2}01", iStack_34, iStack_38);
                        item = int.Parse(pSVar1);
                        this_00 = new();
                        this_00.Add(item);
                        this_01 = NetworkManager.Instance;
                        CPMFBCJPMFF = idxList;
                        this_02 = new(CPMFBCJPMFF, this_00);
                        this_01.SendPacket<HttpData_GetMailBoxItemReward>(this_02, (HGHKHGHPLOG) =>
                        {
                            bool bVar2;
                            UserInfo pUVar4;
                            List<object> LCGELDNLNJM;
                            List<object> this_00;
                            TweenScale pUVar5;
                            Transform pTVar6;
                            GameObject pGVar7;
                            Dictionary<string, object> GDCDAPAAKAG;
                            List<RewardItemObj.Item> this_01;
                            List<EventDelegate> this_02;
                            RewardItemObj GVar8;
                            EquipmentObj GStack_3d0;

                            bVar2 = HGHKHGHPLOG.ContainsKey("mail_box_list");
                            if (bVar2)
                            {
                                pUVar4 = UserInfo.Instance;
                                LCGELDNLNJM = HGHKHGHPLOG["mail_box_list"] as List<object>;
                                pUVar4.UpdateMailBoxList(LCGELDNLNJM);
                            }
                            bVar2 = HGHKHGHPLOG.ContainsKey("reward_item_list");
                            if (bVar2)
                            {
                                this_00 = HGHKHGHPLOG["reward_item_list"] as List<object>;
                            }
                            else
                            {
                                this_00 = new();
                            }
                            if (((this_00) != (null)) && 0 < this_00.Count)
                            {
                                pUVar5 = tr.GetComponent<TweenScale>();
                                this_02 = pUVar5.onFinished;
                                this_02.Clear();
                                pTVar6 = this.transform;
                                pTVar6 = pTVar6.Find("UI_Popup_Reward_Equip_Btn_Set");
                                pGVar7 = pTVar6.gameObject;
                                UtilityClass.SetActiveSafe(pGVar7, false);
                                pTVar6 = this.transform;
                                pTVar6 = pTVar6.Find("UI_Popup_Reward_Equip_Btn_Ok");
                                pGVar7 = pTVar6.gameObject;
                                UtilityClass.SetActiveSafe(pGVar7, false);
                                pTVar6 = tr.Find("Group_Fx");
                                pGVar7 = pTVar6.gameObject;
                                UtilityClass.SetActiveSafe(pGVar7, true);
                                pTVar6 = eqTr.Find("Group_Data/Set Effect");
                                pGVar7 = pTVar6.gameObject;
                                UtilityClass.SetActiveSafe(pGVar7, true);
                                pTVar6 = eqTr.Find("Group_Data/Group_stat_Main/Label_stat2");
                                pGVar7 = pTVar6.gameObject;
                                UtilityClass.SetActiveSafe(pGVar7, true);
                                GDCDAPAAKAG = this_00[0] as Dictionary<string, object>;
                                GVar8 = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                                this_01 = GVar8.mReward_item_obj_list;
                                pUVar4 = UserInfo.Instance;
                                var auStack_178 = this_01[0];
                                var auStack_1c0 = auStack_178.mEquipObj;
                                var GStack_208 = auStack_1c0;
                                pUVar4.AddNewEquip(GStack_208);
                                var auStack_340 = this_01[0];
                                var auStack_388 = auStack_340.mEquipObj;
                                var BODIMOANDDD = this.IOHKNGGGLHK;
                                GStack_3d0 = auStack_388;
                                this.Init(GStack_3d0, BODIMOANDDD);
                            }
                            return;
                        }, false);
                        return;
                    });
                    pGVar9 = this.gameObject;
                    UtilityClass.SetActiveSafe(pGVar9, true);
                    return;
                }
            }
        }
    }

    public void SetChangeSetType(EEQUIPMENT_SET_TYPE OGDMNBKFDAK)
    {
        bool bVar3;
        Transform pTVar4;
        GameObject BGPFPBHEKJL;
        UISprite DECODEPLDBM;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Equip/Item/SetIcon");
        bVar3 = pTVar4 != null;
        if (bVar3)
        {
            this.OLHLBJKCHNK = OGDMNBKFDAK;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Equip/Item/SetIcon");
            BGPFPBHEKJL = pTVar4.gameObject;
            var uVar1 = this.OLHLBJKCHNK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar1) != (0));
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Equip/Item/SetIcon");
            DECODEPLDBM = pTVar4.GetComponent<UISprite>();
            var bVar2 = this.OLHLBJKCHNK;
            UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, bVar2);
            return;
        }
        return;
    }
}