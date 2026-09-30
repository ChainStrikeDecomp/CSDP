using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Refinery_Relic_Result : BaseSubUI
{
    private UISprite GLLMDJPBOAB;
    private UISprite CHDHMBLCANH;
    private UILabel FPMFDMPJMEF;
    private UILabel GICNCCDPHIE;
    private GameDefine.ManufacturingTable PKPBGHDBFED;
    private Action MHGLKLHKJPI;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public void SetData(EquipmentObj DKEENLDPPDI, int FLKCJOEJJFM, ManufacturingTable KNDLIABLOHF, Action KHEGDFADIMO)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        List<EventDelegate> pLVar8;
        int iStack_f4;
        EquipmentObj GStack_f0;
        EquipmentObj GStack_a8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("equip_making_02");
        pUVar2.text = pSVar4;
        GStack_a8 = DKEENLDPPDI;
        this.SetInfo(GStack_a8);
        GStack_f0 = DKEENLDPPDI;
        this.SetStats(GStack_f0);
        this.PKPBGHDBFED = KNDLIABLOHF;
        this.SetCost();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Refinery_Relic_Result_Btn_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.ClickClose);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0001");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Refinery_Relic_Result_Btn_Remake");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.RemakeRelic);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0024");
        pUVar2.text = pSVar4;
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        iStack_f4 = FLKCJOEJJFM;
        pSVar4 = UtilityClass.StrFormat("{0:###,###}", iStack_f4);
        pUVar2.text = pSVar4;
        this.MHGLKLHKJPI = KHEGDFADIMO;
        var pUVar5_00 = this.GetComponent<UIPlayTween>();
        pUVar5_00.Play(true);
        SoundHelper.Play("se_ui_pop", 0.0f);
        return;
    }

    public void SetCost()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Cost_Left/Icon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GLLMDJPBOAB = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Cost_Left/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.FPMFDMPJMEF = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Cost_Right/Icon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.CHDHMBLCANH = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Cost_Right/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GICNCCDPHIE = pUVar3;
        this.SetMat();
        return;
    }

    public void SetInfo(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar1;
        GameObject this_00;
        UI_PortraitInfo_Relic this_01;
        TableManager this_02;
        UILabel this_03;
        EquipmentMainStr GStack_128;
        EquipmentObj GStack_c0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Relic/Item");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_PortraitInfo_Relic>();
        this_01.Init();
        var auStack_78 = DKEENLDPPDI;
        GStack_c0 = auStack_78;
        this_01.SetData(GStack_c0, false);
        this_02 = TableManager.Instance;
        GStack_128 = this_02.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Relic/Label_Name");
        this_03 = pTVar1.GetComponent<UILabel>();
        this_03.text = GStack_128.mNameDesStr;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Relic_Result);
        return;
    }

    public void RemakeRelic()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Relic_Result);
        if ((this.MHGLKLHKJPI) != (null))
        {
            this.MHGLKLHKJPI.Invoke();
            this.SetMat();
            this.MHGLKLHKJPI = null;
        }
        return;
    }

    public void SetStats(EquipmentObj DKEENLDPPDI)
    {
        Stat[] lVar2;
        GameObject pGVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        int uVar8;
        int uVar9;
        int[] pIVar10;
        EEQUIPMENT_STAT_TYPE[] pGVar11;
        int lVar12;
        SkillTableLevelDataStr GStack_150;
        EquipmentMainStr GStack_c8;

        lVar2 = new Stat[4];
        uVar9 = 0;
        while (true)
        {
            if ((lVar2.Length) <= (uVar9))
            {
                break;
            }
            pTVar4 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Label_stat{0}", (uVar9) + (1));
            pTVar4 = pTVar4.Find(pSVar7);
            pUVar5 = pTVar4.GetComponent<UILabel>();
            uVar8 = lVar2.Length;
            lVar2[uVar9].mLbName = pUVar5;
            pTVar4 = pUVar5.transform;
            pTVar4 = pTVar4.Find("Label_data");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            lVar2[uVar9].mLbValue = pUVar5;
            pUVar5 = lVar2[uVar9].mLbName;
            pGVar3 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar9 = (uVar9) + (1);
        }
        uVar9 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar9))
            {
                break;
            }
            lVar12 = uVar9;
            pUVar5 = lVar2[lVar12].mLbName;
            pGVar3 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, true);
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar5 = lVar2[lVar12].mLbName;
            var bVar1 = pGVar11[lVar12];
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar5.text = pSVar7;
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar5 = lVar2[lVar12].mLbValue;
            pIVar10 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(pGVar11[lVar12], pIVar10[lVar12]);
            pUVar5.text = pSVar7;
            uVar9 = (uVar9) + (1);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Group_Data/Label_Trans");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("equipment07");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Group_Data/Label_Trans/Label_data");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        GStack_c8 = pTVar6.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar6 = TableManager.Instance;
        GStack_150 = pTVar6.GetSkillTableLevelData(GStack_c8.mSkill_id, 1);
        pUVar5.text = GStack_150.mDescriptionStr;
        return;
    }

    public void SetMat()
    {
        int JCCKOJJLIHL;
        TableManager pTVar1;
        UserInfo pUVar2;
        ItemObj GVar3;
        ItemObj GVar4;
        UIAtlas pUVar5;
        string pSVar8;
        MethodInfo extraout_x1;
        string ppSVar9;
        UILabel pUVar10;
        UISprite pUVar11;
        CommonRscStr GStack_120;
        ManufacturingTable GStack_b0;

        pTVar1 = TableManager.Instance;
        GStack_b0 = pTVar1.GetManufacturingTable(this.PKPBGHDBFED.mId);
        pUVar2 = UserInfo.Instance;
        GVar3 = pUVar2.GetItemObj(GStack_b0.mBase_material_id);
        pUVar2 = UserInfo.Instance;
        GVar4 = pUVar2.GetItemObj(GStack_b0.mAdditional_material_id);
        pTVar1 = TableManager.Instance;
        var auStack_100 = pTVar1.GetItemInfo(GStack_b0.mBase_material_id);
        JCCKOJJLIHL = auStack_100.mCommonRscTableId;
        pTVar1 = TableManager.Instance;
        GStack_120 = pTVar1.GetCommonRscInfo(JCCKOJJLIHL);
        pUVar11 = this.GLLMDJPBOAB;
        pUVar5 = UIUtilityClass.LoadAtlas(GStack_120.mRsc1);
        pUVar11.atlas = pUVar5;
        this.GLLMDJPBOAB.spriteName = GStack_120.mRsc1_Sprite;
        pUVar10 = this.FPMFDMPJMEF;
        if ((GVar3.mCount) < (GStack_b0.mBase_material_count))
        {
            ppSVar9 = "[FF2D50FF]{0}[FFFFFFFF]/{1}";
        }
        else
        {
            ppSVar9 = "[9FF21EFF]{0}[FFFFFFFF]/{1}";
        }
        pSVar8 = UtilityClass.StrFormat_1(ppSVar9, GVar3.mCount, GStack_b0.mBase_material_count);
        pUVar10.text = pSVar8;
        pTVar1 = TableManager.Instance;
        var GStack_b0_00 = pTVar1.GetItemInfo(GStack_b0.mAdditional_material_id);
        pTVar1 = TableManager.Instance;
        var auStack_100_00 = pTVar1.GetCommonRscInfo(GStack_b0_00.mCommonRscTableId);
        pUVar11 = this.CHDHMBLCANH;
        pUVar5 = UIUtilityClass.LoadAtlas(auStack_100_00.mRsc1);
        pUVar11.atlas = pUVar5;
        this.CHDHMBLCANH.spriteName = auStack_100_00.mRsc1_Sprite;
        pUVar10 = this.GICNCCDPHIE;
        if ((GVar4.mCount) < (GStack_b0.mAdditional_material_count))
        {
            ppSVar9 = "[FF2D50FF]{0}[FFFFFFFF]/{1}";
        }
        else
        {
            ppSVar9 = "[9FF21EFF]{0}[FFFFFFFF]/{1}";
        }
        pSVar8 = UtilityClass.StrFormat_1(ppSVar9, GVar4.mCount, GStack_b0.mAdditional_material_count);
        pUVar10.text = pSVar8;
        return;
    }
}