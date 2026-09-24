using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Relic_Trans_Result : BaseSubUI
{
    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
        public UIPlayTween mPt;
        public GameObject mFx;
    }

    public void SetData(EquipmentObj IOHOELNJJKO, EquipmentObj FLDJNIDHDFD)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        List<EventDelegate> GKMEFHBPPKM;
        EquipmentObj GStack_128;
        EquipmentObj GStack_e0;
        EquipmentObj GStack_98;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0214");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Result");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0258");
        pUVar2.text = pSVar4;
        GStack_98 = IOHOELNJJKO;
        this.SetEnchant(GStack_98);
        GStack_e0 = IOHOELNJJKO;
        GStack_128 = FLDJNIDHDFD;
        this.SetStats(GStack_e0, GStack_128);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        var pUVar5_00 = this.GetComponent<UIPlayTween>();
        pUVar5_00.Play(true);
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Relic_Trans_Result);
        return;
    }

    public void SetStats(EquipmentObj IOHOELNJJKO, EquipmentObj FLDJNIDHDFD)
    {
        UITweener[] pSVar4;
        string pSVar6;
        Transform pTVar7;
        GameObject pGVar8;
        TableManager pTVar9;
        UILabel pUVar10;
        UILabel pUVar11;
        int uVar12;
        int uVar13;
        Stat ppUVar14;
        EEQUIPMENT_STAT_TYPE[] pGVar15;
        int[] pIVar16;
        int[] pIVar17;
        UIPlayTween this_00;
        UILabel ppUVar18;
        Stat ppUVar20;
        SkillTableLevelDataStr GStack_150;
        EquipmentMainStr GStack_c8;

        var lVar3 = new Stat[4];
        uVar13 = 0;
        while (true)
        {
            if (lVar3.Length <= (uVar13))
            {
                break;
            }
            pTVar7 = this.transform;
            pSVar6 = UtilityClass.StrFormat("Base/Group_Data/Group_stat/Stat{0}/Label_stat", (uVar13) + (1));
            pTVar7 = pTVar7.Find(pSVar6);
            pUVar11 = pTVar7.GetComponent<UILabel>();
            var lVar19 = uVar13;
            uVar12 = lVar3.Length;
            ppUVar14 = lVar3[uVar13];
            ppUVar14.mLbName = pUVar11;
            pTVar7 = pUVar11.transform;
            pTVar7 = pTVar7.Find("Label_data");
            pUVar11 = pTVar7.GetComponent<UILabel>();
            lVar3[uVar13].mLbValue = pUVar11;
            var pUVar11_00 = ppUVar14.mLbName.GetComponent<UIPlayTween>();
            ppUVar20 = lVar3[uVar13];
            ppUVar20.mPt = pUVar11_00;
            pSVar4 = pUVar11_00.GetComponentsInChildren<UITweener>(true);
            uVar12 = 0;
            while (true)
            {
                if ((pSVar4.Length) <= (uVar12))
                {
                    break;
                }
                pSVar4[uVar12].enabled = false;
                uVar12 = (uVar12) + (1);
            }
            pUVar11 = ppUVar20.mLbName;
            pTVar7 = pUVar11.transform;
            pTVar7 = pTVar7.Find("Group_Fx");
            pGVar8 = pTVar7.gameObject;
            lVar3[uVar13].mFx = pGVar8;
            pGVar8.SetActive(false);
            pTVar7 = ppUVar14.mLbName.transform;
            pTVar7 = pTVar7.parent;
            pGVar8 = pTVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            uVar13 = (uVar13) + (1);
        }
        uVar13 = 0;
        do
        {
            if ((IOHOELNJJKO.mSub_opt_type_list.Length) <= (uVar13))
            {
                pTVar7 = this.transform;
                pTVar7 = pTVar7.Find("Base/Trans_Stat");
                pGVar8 = pTVar7.gameObject;
                if ((IOHOELNJJKO.mEnchantLevel) == (3))
                {
                    UtilityClass.SetActiveSafe(pGVar8, true);
                    pTVar9 = TableManager.Instance;
                    GStack_c8 = pTVar9.GetEquipmentMainTable(IOHOELNJJKO.mID);
                    pTVar9 = TableManager.Instance;
                    GStack_150 = pTVar9.GetSkillTableLevelData(GStack_c8.mSkill_id, 1);
                    pTVar7 = this.transform;
                    pTVar7 = pTVar7.Find("Base/Trans_Stat/Label_data");
                    pUVar10 = pTVar7.GetComponent<UILabel>();
                    pUVar10.text = GStack_150.mDescriptionStr;
                    pTVar7 = this.transform;
                    pTVar7 = pTVar7.Find("Base/Trans_Stat");
                    var pUVar11_01 = pTVar7.GetComponent<UIPlayTween>();
                    pUVar11_01.Play(true);
                }
                else
                {
                    UtilityClass.SetActiveSafe(pGVar8, false);
                }
                return;
            }
            ppUVar18 = lVar3[uVar13].mLbName;
            pUVar10 = ppUVar18;
            pTVar7 = pUVar10.transform;
            pTVar7 = pTVar7.parent;
            pGVar8 = pTVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pGVar15 = IOHOELNJJKO.mSub_opt_type_list;
            pUVar10 = ppUVar18;
            var bVar1 = pGVar15[uVar13];
            pSVar6 = UIUtilityClass.GetDescription_StatName(bVar1);
            pUVar10.text = pSVar6;
            pGVar15 = IOHOELNJJKO.mSub_opt_type_list;
            pUVar10 = lVar3[uVar13].mLbName;
            pIVar16 = IOHOELNJJKO.mSub_opt_value_list;
            pSVar6 = UIUtilityClass.GetDescription_StatValue_1(pGVar15[uVar13], pIVar16[uVar13]);
            pUVar10.text = pSVar6;
            if ((uVar13) < (FLDJNIDHDFD.mSub_opt_value_list.Length))
            {
                pIVar16 = FLDJNIDHDFD.mSub_opt_value_list;
                pIVar17 = IOHOELNJJKO.mSub_opt_value_list;
                if ((pIVar16[uVar13]) != (pIVar17[uVar13]))
                {
                    pGVar8 = lVar3[uVar13].mFx;
                    pGVar8.SetActive(true);
                    this_00 = lVar3[uVar13].mPt;
                    this_00.Play(true);
                }
            }
            else
            {
                pGVar8 = lVar3[uVar13].mFx;
                pGVar8.SetActive(true);
                this_00 = lVar3[uVar13].mPt;
                this_00.Play(true);
            }
            uVar13 = (uVar13) + (1);
        } while (true);
    }

    public void SetEnchant(EquipmentObj DKEENLDPPDI)
    {
        Transform pTVar2;
        string n;
        GameObject BGPFPBHEKJL;
        int uVar5;
        int iStack_64;

        var plVar1 = new GameObject[3];
        uVar5 = 0;
        while (true)
        {
            if (plVar1.Length <= (uVar5))
            {
                return;
            }
            pTVar2 = this.transform;
            iStack_64 = (uVar5) + (1);
            n = UtilityClass.StrFormat("Base/Group_Trans/Base/{0}", iStack_64);
            pTVar2 = pTVar2.Find(n);
            BGPFPBHEKJL = pTVar2.gameObject;
            plVar1[uVar5] = BGPFPBHEKJL;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar5) < (DKEENLDPPDI.mEnchantLevel));
            uVar5 = (uVar5) + (1);
        }
    }
}