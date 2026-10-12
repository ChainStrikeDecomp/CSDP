using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Popup_Equip : BaseSubUI
{
    private UILabel HMGMLAPEKHK;
    private UILabel OGDLCFAGKPE;
    private UISprite PHLKOKIHKLC;
    private UISprite[] IEMFBGKJJGJ;
    private UIGrid LGMENAHJBHM;
    private UISprite ELBIEHFFNCN;
    private UISprite FFNLCICBJCC;
    private UISprite[] MFHADMLGMNN;
    private UIGrid PHDJNLJCJNK;
    private Stat OAPEAJOILNP;
    private Stat JOFOCJNDPNI;
    private Stat[] OGELHBGPHBJ;
    private UIButton KDCOCEDKADD;

    private struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        UIGrid pUVar8;
        Stat[] pUVar9;
        UIButton pUVar10;
        TableManager pTVar11;
        string pSVar12;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar14;
        int iStack_64;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Base");
        pTVar2 = pTVar1.Find("Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar3;
        pTVar2 = pTVar1.Find("Label_Set");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OGDLCFAGKPE = pUVar3;
        pTVar2 = pTVar1.Find("Equip/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pUVar5 = new UISprite[6];
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade0");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade1");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade2");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade3");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade4");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar2 = pTVar1.Find("Equip/GradeGroup/Grade5");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.IEMFBGKJJGJ = pUVar5;
        pTVar2 = pTVar1.Find("Equip/GradeGroup");
        pUVar8 = pTVar2.GetComponent<UIGrid>();
        this.LGMENAHJBHM = pUVar8;
        pTVar2 = pTVar1.Find("Equip/SetIcon");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar4;
        pTVar2 = pTVar1.Find("Equip/Portrait/Back");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.FFNLCICBJCC = pUVar4;
        pUVar5 = new UISprite[6];
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade0");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade1");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade2");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade3");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade4");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade5");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.MFHADMLGMNN = pUVar5;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup");
        pUVar8 = pTVar2.GetComponent<UIGrid>();
        this.PHDJNLJCJNK = pUVar8;
        pTVar2 = pTVar1.Find("Group_Data/Group_stat_Main/Label_stat1");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OAPEAJOILNP.mLbName = pUVar3;
        pTVar2 = pTVar1.Find("Group_Data/Group_stat_Main/Label_stat1/Label_data");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.OAPEAJOILNP.mLbValue = pUVar3;
        pTVar2 = pTVar1.Find("Group_Data/Group_stat_Main/Label_stat2");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.JOFOCJNDPNI.mLbName = pUVar3;
        pTVar2 = pTVar1.Find("Group_Data/Group_stat_Main/Label_stat2/Label_data");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.JOFOCJNDPNI.mLbValue = pUVar3;
        pUVar9 = new Stat[4];
        this.OGELHBGPHBJ = pUVar9;
        uVar14 = 0;
        while (true)
        {
            if ((pUVar9.Length) <= (uVar14))
            {
                break;
            }
            pUVar9 = this.OGELHBGPHBJ;
            iStack_64 = (uVar14) + (1);
            pSVar12 = UtilityClass.StrFormat("Group_Data/Group_stat_Sub/Label_stat{0}", iStack_64);
            pTVar2 = pTVar1.Find(pSVar12);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar14].mLbName = pUVar3;
            pUVar9 = this.OGELHBGPHBJ;
            pUVar3 = pUVar9[uVar14].mLbName;
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Label_data");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar14].mLbValue = pUVar3;
            pUVar9 = this.OGELHBGPHBJ;
            uVar14 = (uVar14) + (1);
        }
        pTVar2 = pTVar1.Find("Btn_Buy");
        pUVar10 = pTVar2.GetComponent<UIButton>();
        this.KDCOCEDKADD = pUVar10;
        pTVar2 = pTVar1.Find("Btn_Cancel");
        var pUVar8_00 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar8_00.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Equip);
            return;
        });
        pTVar2 = pTVar1.Find("Btn_Buy/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("shop0046");
        pUVar3.text = pSVar12;
        pTVar1 = pTVar1.Find("Btn_Cancel/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common0008");
        pUVar3.text = pSVar12;
        return;
    }

    public void Set(MagicShopSlotObj IEFBJBIHLOJ, EquipmentObj DKEENLDPPDI, Action<MagicShopSlotObj> KECDAHMHGMD)
    {
        TableManager pTVar4;
        string pSVar5;
        GameObject pGVar6;
        UISprite[] pUVar8;
        UIGrid pUVar9;
        Stat[] pUVar10;
        List<EventDelegate> GKMEFHBPPKM;
        EEQUIPMENT_STAT_TYPE[] pGVar13;
        int uVar14;
        UISprite pUVar15;
        UILabel pUVar17;
        int[] pIVar18;
        
        var buyAction = KECDAHMHGMD;
        var auStack_c0 = IEFBJBIHLOJ;
        var slotObj = auStack_c0;
        pTVar4 = TableManager.Instance;
        var GStack_128 = pTVar4.GetEquipmentMainTable(slotObj.mRewardId);
        var bVar1 = GStack_128.mSetType;
        pUVar17 = this.HMGMLAPEKHK;
        var uStack_12c = slotObj.mRewardValue;
        pSVar5 = UtilityClass.StrFormat_1("{0} x{1}", GStack_128.mNameDesStr, uStack_12c);
        pUVar17.text = pSVar5;
        pUVar15 = this.PHLKOKIHKLC;
        UIUtilityClass.SetCommonRsc(pUVar15, GStack_128.mResource);
        UIUtilityClass.SetSprite_EquipSetOption(this.ELBIEHFFNCN, bVar1);
        pUVar15 = this.FFNLCICBJCC;
        pSVar5 = UIUtilityClass.GetSpriteName_EquipBackground(DKEENLDPPDI.mSub_opt_value_list.Length);
        pUVar15.spriteName = pSVar5;
        uVar14 = 0;
        while (true)
        {
            if ((this.MFHADMLGMNN.Length) <= (uVar14))
            {
                break;
            }
            pUVar8 = this.IEMFBGKJJGJ;
            pGVar6 = pUVar8[uVar14].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, (uVar14) < (GStack_128.mGrade));
            pUVar8 = this.MFHADMLGMNN;
            pGVar6 = pUVar8[uVar14].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, (uVar14) < (GStack_128.mGrade));
            uVar14 = (uVar14) + (1);
        }
        pUVar9 = this.LGMENAHJBHM;
        pUVar9.Reposition();
        pUVar9 = this.PHDJNLJCJNK;
        pUVar9.Reposition();
        pUVar17 = this.OAPEAJOILNP.mLbName;
        var bVar1_00 = DKEENLDPPDI.mMain_opt_type;
        pSVar5 = UIUtilityClass.GetDescription_StatName(bVar1_00);
        pUVar17.text = pSVar5;
        pUVar17 = this.OAPEAJOILNP.mLbValue;
        pSVar5 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
        pUVar17.text = pSVar5;
        pUVar17 = this.JOFOCJNDPNI.mLbName;
        var uVar2 = DKEENLDPPDI.mPrefix_opt_type;
        pGVar6 = pUVar17.gameObject;
        if ((uVar2) == (0))
        {
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar17 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar17.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar17 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar17.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar17 = this.JOFOCJNDPNI.mLbName;
            bVar1_00 = DKEENLDPPDI.mPrefix_opt_type;
            pSVar5 = UIUtilityClass.GetDescription_StatName(bVar1_00);
            pUVar17.text = pSVar5;
            pUVar17 = this.JOFOCJNDPNI.mLbValue;
            pSVar5 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mPrefix_opt_type, DKEENLDPPDI.mPrefix_opt_value);
            pUVar17.text = pSVar5;
        }
        var lVar12 = 0;
        var uVar16 = 0;
        do
        {
            pUVar10 = this.OGELHBGPHBJ;
            var pCVar11 = pUVar10[lVar12].mLbName;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar10 = this.OGELHBGPHBJ;
            pCVar11 = pUVar10[lVar12].mLbValue;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar16 = (uVar16) + (1);
            lVar12 = (lVar12) + (1);
        } while ((uVar16) != (4));
        uVar14 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar14))
            {
                GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    MagicShopSlotObj GStack_80;

                    var auStack_e0 = slotObj;
                    GStack_80 = auStack_e0;
                    buyAction.Invoke(GStack_80);
                    return;
                });
                pTVar4 = TableManager.Instance;
                GStack_128 = pTVar4.GetEquipmentMainTable(DKEENLDPPDI.mID);
                pUVar17 = this.OGDLCFAGKPE;
                pSVar5 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_128.mSetType);
                pUVar17.text = pSVar5;
                return;
            }
            pUVar10 = this.OGELHBGPHBJ;
            lVar12 = uVar14;
            pUVar17 = pUVar10[lVar12].mLbName;
            pGVar6 = pUVar17.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pUVar17 = pUVar10[lVar12].mLbValue;
            pGVar6 = pUVar17.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pGVar13 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar17 = pUVar10[lVar12].mLbName;
            bVar1_00 = pGVar13[lVar12];
            pSVar5 = UIUtilityClass.GetDescription_StatName(bVar1_00);
            pUVar17.text = pSVar5;
            pUVar10 = this.OGELHBGPHBJ;
            if ((pUVar10.Length) <= (uVar14))
            {
                break;
            }
            pGVar13 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar17 = pUVar10[lVar12].mLbValue;
            pIVar18 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar5 = UIUtilityClass.GetDescription_StatValue_1(pGVar13[lVar12], pIVar18[lVar12]);
            pUVar17.text = pSVar5;
            uVar14 = (uVar14) + (1);
        }
    }
}