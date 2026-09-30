using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Refinery_Equip_Result : BaseSubUI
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
        GameObject BGPFPBHEKJL;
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
        pTVar1 = pTVar1.Find("Base/Button_Ok");
        BGPFPBHEKJL = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Refinery_Equip_Result_Btn_Ok");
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
        pTVar1 = pTVar1.Find("Base/UI_Refinery_Equip_Result_Btn_Remake");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.RemakeEquip);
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

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Equip_Result);
        return;
    }

    public void SetInfo(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar1;
        GameObject this_00;
        UI_PortraitInfo_Equip this_01;
        TableManager this_02;
        UILabel this_03;
        string pSVar2;
        string IBCMBJBAJOD;
        EquipmentObj GStack_210;
        EquipmentObj GStack_1c8;
        EquipmentMainStr GStack_138;
        EquipmentObj GStack_d0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Relic/Item");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_PortraitInfo_Equip>();
        this_01.Init();
        var auStack_88 = DKEENLDPPDI;
        GStack_d0 = auStack_88;
        this_01.SetData(GStack_d0, false);
        this_02 = TableManager.Instance;
        GStack_138 = this_02.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Relic/Label_Name");
        this_03 = pTVar1.GetComponent<UILabel>();
        this_03.text = GStack_138.mNameDesStr;
        var auStack_180 = DKEENLDPPDI;
        GStack_1c8 = auStack_180;
        pSVar2 = UIUtilityClass.GetEquipName(GStack_1c8);
        if ((this_03) != (null))
        {
            this_03.text = pSVar2;
            pSVar2 = this_03.text;
            GStack_210 = DKEENLDPPDI;
            IBCMBJBAJOD = UIUtilityClass.GetEquipQuality(GStack_210);
            pSVar2 = UtilityClass.StrFormat_1("{0}-{1}", pSVar2, IBCMBJBAJOD);
            this_03.text = pSVar2;
            return;
        }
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

    public void RemakeEquip()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Equip_Result);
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
        string pSVar4;
        Stat[] lVar5;
        Transform pTVar5;
        int iVar7;
        int uVar8;
        UILabel pUVar9;
        int uVar10;
        EEQUIPMENT_STAT_TYPE[] pGVar11;
        int[] pIVar12;
        int lVar13;
        int iVar14;
        int iStack_68;
        int iStack_64;

        lVar2 = new Stat[2];
        iVar14 = 1;
        while (true)
        {
            uVar10 = (iVar14) - (1);
            iVar7 = lVar2.Length;
            if ((iVar7) <= (uVar10))
            {
                pUVar9 = lVar2[0].mLbName;
                pGVar3 = pUVar9.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pUVar9 = lVar2[0].mLbName;
                var bVar1 = DKEENLDPPDI.mMain_opt_type;
                pSVar4 = UIUtilityClass.GetDescription_StatName(bVar1);
                pUVar9.text = pSVar4;
                pUVar9 = lVar2[0].mLbValue;
                pSVar4 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mMain_opt_type, DKEENLDPPDI.mMain_opt_value);
                pUVar9.text = pSVar4;
                if ((DKEENLDPPDI.mPrefix_opt_type) != (0))
                {
                    pUVar9 = lVar2[1].mLbName;
                    pGVar3 = pUVar9.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pUVar9 = lVar2[1].mLbName;
                    bVar1 = DKEENLDPPDI.mPrefix_opt_type;
                    pSVar4 = UIUtilityClass.GetDescription_StatName(bVar1);
                    pUVar9.text = pSVar4;
                    pUVar9 = lVar2[1].mLbValue;
                    pSVar4 = UIUtilityClass.GetDescription_StatValue_1(DKEENLDPPDI.mPrefix_opt_type, DKEENLDPPDI.mPrefix_opt_value);
                    pUVar9.text = pSVar4;
                }
                lVar5 = new Stat[4];
                uVar10 = 0;
                while (true)
                {
                    if ((lVar5.Length) <= (uVar10))
                    {
                        uVar10 = 0;
                        while (true)
                        {
                            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar10))
                            {
                                return;
                            }
                            lVar13 = uVar10;
                            pUVar9 = lVar5[lVar13].mLbName;
                            pGVar3 = pUVar9.gameObject;
                            UtilityClass.SetActiveSafe(pGVar3, true);
                            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
                            pUVar9 = lVar5[lVar13].mLbName;
                            bVar1 = pGVar11[lVar13];
                            pSVar4 = UIUtilityClass.GetDescription_StatName(bVar1);
                            pUVar9.text = pSVar4;
                            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
                            pUVar9 = lVar5[lVar13].mLbValue;
                            pIVar12 = DKEENLDPPDI.mSub_opt_value_list;
                            pSVar4 = UIUtilityClass.GetDescription_StatValue_1(pGVar11[lVar13], pIVar12[lVar13]);
                            if ((pUVar9) == (null))
                            {
                                break;
                            }
                            pUVar9.text = pSVar4;
                            uVar10 = (uVar10) + (1);
                        }
                    }
                    pTVar5 = this.transform;
                    iStack_68 = (uVar10) + (1);
                    pSVar4 = UtilityClass.StrFormat("Base/Group_Data/Group_stat2/Label_stat{0}", iStack_68);
                    pTVar5 = pTVar5.Find(pSVar4);
                    pUVar9 = pTVar5.GetComponent<UILabel>();
                    uVar8 = lVar5.Length;
                    lVar5[uVar10].mLbName = pUVar9;
                    pTVar5 = pUVar9.transform;
                    pTVar5 = pTVar5.Find("Label_data");
                    if ((pTVar5) == (null))
                    {
                        break;
                    }
                    pUVar9 = pTVar5.GetComponent<UILabel>();
                    lVar5[uVar10].mLbValue = pUVar9;
                    pUVar9 = lVar5[uVar10].mLbName;
                    pGVar3 = pUVar9.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    uVar10 = (uVar10) + (1);
                }
            }
            pTVar5 = this.transform;
            iStack_64 = iVar14;
            pSVar4 = UtilityClass.StrFormat("Base/Group_Data/Group_stat1/Label_stat{0}", iStack_64);
            pTVar5 = pTVar5.Find(pSVar4);
            pUVar9 = pTVar5.GetComponent<UILabel>();
            uVar8 = lVar2.Length;
            lVar2[uVar10].mLbName = pUVar9;
            pTVar5 = pUVar9.transform;
            pTVar5 = pTVar5.Find("Label_data");
            if ((pTVar5) == (null))
            {
                break;
            }
            pUVar9 = pTVar5.GetComponent<UILabel>();
            lVar2[uVar10].mLbValue = pUVar9;
            pUVar9 = lVar2[uVar10].mLbName;
            pGVar3 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            iVar14 = (iVar14) + (1);
        }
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