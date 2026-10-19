using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Nexus_Setting_Stat : MonoBehaviour
{
    private const float ELCFIJAOLDI = 14f;
    private const float PDDPHOIPACD = 155f;
    private const int HAIHABGEIKL = 19;
    private const int KMBKCNKNMJE = 205060;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, StatGraph> DBDOPIKELPK;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, Buttons> DFOFBAEMLMG;
    private UIButton CIPDBIMPCDG;

    public struct StatGraph
    {
        public UILabel mLbLevel;
        public Transform mTrStat;
    }

    public struct Buttons
    {
        public UIButton mBtUpgrade;
        public UILabel mLbUpgradeValue;
        public UIButton mBtMax;
        public UIButton mBtNeedUpgrade;
    }

    public void Init()
    {
        this.InitStatGraph();
        this.InitStatButtons();
        return;
    }

    public UI_Nexus_Setting_Stat()
    {
        Dictionary<ECHAR_STAT_TYPE, StatGraph> this_00;
        Dictionary<ECHAR_STAT_TYPE, Buttons> this_01;

        this_00 = new();
        this.DBDOPIKELPK = this_00;
        this_01 = new();
        this.DFOFBAEMLMG = this_01;
        return;
    }

    public void InitStatButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar3;
        UIButton pUVar4;
        UILabel pUVar6;
        string pSVar7;
        UILabel pUVar8;
        TableManager pTVar9;
        List<EventDelegate> pLVar10;
        Buttons UStack_80;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.ATTACK, GStack_50.mAttack_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable/Label_Cost");
        UStack_80.mLbUpgradeValue = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.ATTACK, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.ATTACK);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.DEFENSE, GStack_50.mDefense_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mLbUpgradeValue = pUVar6;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.DEFENSE, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.DEFENSE);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.HP, GStack_50.mHp_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mLbUpgradeValue = pUVar6;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.HP, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.HP);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.CRITICAL_HIT, GStack_50.mCritical_rate_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mLbUpgradeValue = pUVar6;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, GStack_50.mCritical_damage_rate_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mLbUpgradeValue = pUVar6;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Disable");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Complete");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Enable");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            UserInfo this_00;
            NexusObj GStack_50;

            this_00 = UserInfo.Instance;
            GStack_50 = this_00.mNexusObj;
            this.ClickStat(ECHAR_STAT_TYPE.SPELL_RESISTANCE, GStack_50.mSpell_resistance_rate_level);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Enable/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        UStack_80.mBtUpgrade = pUVar4;
        UStack_80.mLbUpgradeValue = pUVar6;
        UStack_80.mBtMax = pUVar3;
        UStack_80.mBtNeedUpgrade = pUVar2;
        this.DFOFBAEMLMG.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, UStack_80);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Enable/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pSVar7 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE);
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Disable/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Complete/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pSVar7 = pUVar6.text;
        pUVar8.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_6/Btn_Complete/Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("battleresult_0014");
        pUVar6.text = pSVar7;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("nexus_txt_0004");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Evolution");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        this.CIPDBIMPCDG = pUVar2;
        pLVar10 = pUVar2.onClick;
        EventDelegate.Set(pLVar10, this.ClickEvolution);
        pTVar1 = this.CIPDBIMPCDG.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar7 = pTVar9.GetDescription("guardianmanage_0047");
        pUVar6.text = pSVar7;
        return;
    }

    public void InitStatGraph()
    {
        Transform pTVar1;
        UILabel pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        string pSVar5;
        StatGraph value;
        StatGraph value_00;
        StatGraph value_01;
        StatGraph value_02;
        StatGraph value_03;
        StatGraph value_04;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data1/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat0/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data1");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.ATTACK);
        pUVar4.text = pSVar5;
        value.mTrStat = pTVar1;
        value.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.ATTACK, value);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data2/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat1/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.DEFENSE);
        pUVar4.text = pSVar5;
        value_00.mTrStat = pTVar1;
        value_00.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.DEFENSE, value_00);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data3/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat2/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data3");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.HP);
        pUVar4.text = pSVar5;
        value_01.mTrStat = pTVar1;
        value_01.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.HP, value_01);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data4/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat3/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data4");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE);
        pUVar4.text = pSVar5;
        value_02.mTrStat = pTVar1;
        value_02.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, value_02);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data5/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat4/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data5");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE);
        pUVar4.text = pSVar5;
        value_03.mTrStat = pTVar1;
        value_03.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, value_03);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data6/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat5/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data6");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE);
        pUVar4.text = pSVar5;
        value_04.mTrStat = pTVar1;
        value_04.mLbLevel = pUVar2;
        this.DBDOPIKELPK.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, value_04);
        return;
    }

    public void SetStatButtons(NexusObj MMHECMHAGNH)
    {
        int iVar1;
        bool LNENGBAHBKI;
        int uVar2;
        TableManager this_00;
        GameObject BGPFPBHEKJL;
        CharacterTableStr GStack_218;
        NexusObj GStack_160;
        NexusObj GStack_130;
        NexusObj GStack_100;
        NexusObj GStack_d0;
        NexusObj GStack_a0;
        NexusObj GStack_70;

        GStack_70 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_70, ECHAR_STAT_TYPE.ATTACK, MMHECMHAGNH.mAttack_level);
        GStack_a0 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_a0, ECHAR_STAT_TYPE.DEFENSE, MMHECMHAGNH.mDefense_level);
        GStack_d0 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_d0, ECHAR_STAT_TYPE.HP, MMHECMHAGNH.mHp_level);
        GStack_100 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_100, ECHAR_STAT_TYPE.CRITICAL_HIT, MMHECMHAGNH.mCritical_rate_level);
        GStack_130 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_130, ECHAR_STAT_TYPE.CRITICAL_DAMAGE, MMHECMHAGNH.mCritical_damage_rate_level);
        GStack_160 = MMHECMHAGNH;
        this.SetStatButtons_1(GStack_160, ECHAR_STAT_TYPE.SPELL_RESISTANCE, MMHECMHAGNH.mSpell_resistance_rate_level);
        this_00 = TableManager.Instance;
        GStack_218 = this_00.GetCharacterTable(MMHECMHAGNH.mId);
        uVar2 = Inlined.FUN_01b27328(MMHECMHAGNH);
        BGPFPBHEKJL = this.CIPDBIMPCDG.gameObject;
        if ((uVar2) == (GStack_218.mMaxLevel))
        {
            iVar1 = MMHECMHAGNH.mId;
            LNENGBAHBKI = (iVar1) != (0x32104);
        }
        else
        {
            LNENGBAHBKI = false;
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
        return;
    }

    public void SetStatGraph(NexusObj MMHECMHAGNH)
    {
        Vector3 value;
        Vector3 value_00;
        Vector3 value_01;
        Vector3 value_02;
        Vector3 value_03;
        Vector3 value_04;
        TableManager pTVar1;
        string pSVar2;
        StatGraph UVar4;
        Vector3 VStack_d0;
        int iStack_c4;
        Vector3 VStack_c0;
        int iStack_b4;
        Vector3 VStack_b0;
        int iStack_a4;
        Vector3 VStack_a0;
        int iStack_94;
        Vector3 VStack_90;
        Vector3 VStack_80;
        int iStack_58;
        int iStack_54;

        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.ATTACK];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_54 = (MMHECMHAGNH.mAttack_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_54);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.ATTACK];
        VStack_80 = new(0.0f, (((MMHECMHAGNH.mAttack_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value_04.z = VStack_80.z;
        value_04.x = VStack_80.x;
        value_04.y = VStack_80.y;
        UVar4.mTrStat.localPosition = value_04;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.DEFENSE];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_58 = (MMHECMHAGNH.mDefense_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_58);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.DEFENSE];
        VStack_90 = new(0.0f, (((MMHECMHAGNH.mDefense_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value_03.z = VStack_90.z;
        value_03.x = VStack_90.x;
        value_03.y = VStack_90.y;
        UVar4.mTrStat.localPosition = value_03;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.HP];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_94 = (MMHECMHAGNH.mHp_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_94);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.HP];
        VStack_a0 = new(0.0f, (((MMHECMHAGNH.mHp_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value_02.z = VStack_a0.z;
        value_02.x = VStack_a0.x;
        value_02.y = VStack_a0.y;
        UVar4.mTrStat.localPosition = value_02;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.CRITICAL_HIT];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_a4 = (MMHECMHAGNH.mCritical_rate_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_a4);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.CRITICAL_HIT];
        VStack_b0 = new(0.0f, (((MMHECMHAGNH.mCritical_rate_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value_01.z = VStack_b0.z;
        value_01.x = VStack_b0.x;
        value_01.y = VStack_b0.y;
        UVar4.mTrStat.localPosition = value_01;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_b4 = (MMHECMHAGNH.mCritical_damage_rate_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_b4);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        VStack_c0 = new(0.0f, (((MMHECMHAGNH.mCritical_damage_rate_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value_00.z = VStack_c0.z;
        value_00.x = VStack_c0.x;
        value_00.y = VStack_c0.y;
        UVar4.mTrStat.localPosition = value_00;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("battleready0021");
        iStack_c4 = (MMHECMHAGNH.mSpell_resistance_rate_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_c4);
        UVar4.mLbLevel.text = pSVar2;
        UVar4 = this.DBDOPIKELPK[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        VStack_d0 = new(0.0f, (((MMHECMHAGNH.mSpell_resistance_rate_level) + (-(1))) * (7.833333f)) + (14.0f), 0.0f);
        value.z = VStack_d0.z;
        value.x = VStack_d0.x;
        value.y = VStack_d0.y;
        UVar4.mTrStat.localPosition = value;
        return;
    }

    public void ClickEvolution()
    {
        TableManager pTVar1;
        UserInfo pUVar2;
        string pSVar3;
        object[] BHHJNHCDMPF;
        CommonMessageBox this_01;
        string AACDGMKJPIM;
        NexusObj GStack_a0;
        NexusObj GStack_70;

        pTVar1 = TableManager.Instance;
        pUVar2 = UserInfo.Instance;
        GStack_70 = pUVar2.mNexusObj;
        pUVar2 = UserInfo.Instance;
        GStack_a0 = pUVar2.mNexusObj;
        var pOStack_c0 = pTVar1.GetNexusLevelTable(GStack_70.mId, GStack_a0.mAttack_level, ECHAR_STAT_TYPE.ATTACK);
        var table = pOStack_c0;
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("nexus_txt_0006");
        BHHJNHCDMPF = Array.Empty<object>();
        pSVar3 = UtilityClass.StrFormat_6(pSVar3, BHHJNHCDMPF);
        this_01 = CommonMessageBox.Instance;
        AACDGMKJPIM = Inlined.FUN_024e6208(table.mEvo_price, "N0");
        this_01.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.HONOR_POINT, pSVar3, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
        {
            UserInfo pUVar1;
            UserGoodsObj pGVar2;
            TableManager this_00;
            string NIALLLEJJJA;
            CommonMessageBox this_01;
            NetworkManager this_02;
            HttpData_NexusEvolution BMNGCPCMGPJ;
            NexusObj GStack_70;

            if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
            {
                pUVar1 = UserInfo.Instance;
                pGVar2 = pUVar1.Goods;
                if ((pGVar2.mHonorPoint) < (table.mEvo_price))
                {
                    this_00 = TableManager.Instance;
                    NIALLLEJJJA = this_00.GetDescription("common0047");
                    this_01 = CommonMessageBox.Instance;
                    this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
                this_02 = NetworkManager.Instance;
                pUVar1 = UserInfo.Instance;
                GStack_70 = pUVar1.mNexusObj;
                BMNGCPCMGPJ = new(GStack_70.mUid);
                this_02.SendPacket<HttpData_NexusEvolution>(BMNGCPCMGPJ, (Dictionary<string, object> IHDIMAPMCNH) =>
                {
                    Dictionary<string, object> GDCDAPAAKAG;
                    UserInfo this_00;
                    UIManager this_01;
                    
                    GDCDAPAAKAG = IHDIMAPMCNH["nexus"] as Dictionary<string, object>;
                    var GStack_90 = ServerObjectParser.ParseNexusObj(GDCDAPAAKAG);
                    var uStack_60 = GStack_90;
                    this_00 = UserInfo.Instance;
                    var uStack_c0 = uStack_60;
                    var GStack_f0 = uStack_60;
                    this_00.UpdateNexus(GStack_f0);
                    this_01 = UIManager.Instance;
                    var this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
                    var uStack_120 = uStack_60;
                    var GStack_150 = uStack_60;
                    this_02.Refresh(GStack_150);
                    return;
                }, true);
            }
            return;
        });
        return;
    }

    public void SetStatButtons_1(NexusObj MMHECMHAGNH, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int BIIGDMAJPNI)
    {
        UILabel this_00;
        bool bVar1;
        TableManager this_02;
        GameObject pGVar2;
        string LNENGBAHBKI;
        List<EventDelegate> GKMEFHBPPKM;
        Buttons UStack_170;
        Buttons UStack_150;
        Buttons UStack_130;
        Buttons UStack_110;
        Buttons UStack_f0;
        NexusLevelTable GStack_d0;
        Buttons UStack_b0;

        var nexusObj = MMHECMHAGNH;
        var nCurLevel = BIIGDMAJPNI;
        var ppMVar3 = HFGKJGGEGHD;
        var eStat = ppMVar3;
        this_02 = TableManager.Instance;
        GStack_d0 = this_02.GetNexusLevelTable(nexusObj.mId, nCurLevel, ppMVar3);
        var uStack_80 = GStack_d0;
        UStack_f0 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_f0.mBtUpgrade.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UStack_110 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_110.mBtNeedUpgrade.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UStack_130 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_130.mBtMax.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UStack_150 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_150.mBtUpgrade.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, nCurLevel < uStack_80.mMax_stat_level);
        UStack_170 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_170.mBtNeedUpgrade.gameObject;
        if (nexusObj.mId == (0x32104))
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = nCurLevel == (uStack_80.mMax_stat_level);
        }
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        UStack_b0 = this.DFOFBAEMLMG[ppMVar3];
        GKMEFHBPPKM = UStack_b0.mBtNeedUpgrade.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            NexusObj GStack_80;

            GStack_80 = nexusObj;
            this.ClickNeedUpgrade(GStack_80, eStat, nCurLevel);
            return;
        });
        UStack_f0 = this.DFOFBAEMLMG[ppMVar3];
        pGVar2 = UStack_f0.mBtMax.gameObject;
        if (nexusObj.mId == (0x32104))
        {
            bVar1 = nCurLevel == (uStack_80.mMax_stat_level);
        }
        else
        {
            bVar1 = false;
        }
        UtilityClass.SetActiveSafe(pGVar2, bVar1);
        UStack_b0 = this.DFOFBAEMLMG[ppMVar3];
        this_00 = UStack_b0.mLbUpgradeValue;
        LNENGBAHBKI = Inlined.FUN_024e6208(uStack_80.mStat_lvup_price, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void ClickNeedUpgrade(NexusObj MMHECMHAGNH, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int BIIGDMAJPNI)
    {
        TableManager pTVar1;
        string pSVar2;
        CommonMessageBox this_00;
        NexusLevelTable GStack_60;
        int iStack_34;

        pTVar1 = TableManager.Instance;
        GStack_60 = pTVar1.GetNexusLevelTable(MMHECMHAGNH.mId, BIIGDMAJPNI, HFGKJGGEGHD);
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("rankgame_0047");
        iStack_34 = (GStack_60.mMax_stat_level) + (-(1));
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_34);
        this_00 = CommonMessageBox.Instance;
        this_00.ShowOk(pSVar2, string.Empty, string.Empty, null);
        return;
    }

    public void ClickStat(GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int HOBAECHIJCC)
    {
        TableManager pTVar2;
        UserInfo pUVar3;
        UserGoodsObj pGVar4;
        string pSVar5;
        CommonMessageBox pCVar6;
        string AACDGMKJPIM;
        NexusLevelTable GStack_c0;
        NexusObj GStack_a0;
        
        var eStat = HFGKJGGEGHD;
        pTVar2 = TableManager.Instance;
        pUVar3 = UserInfo.Instance;
        GStack_a0 = pUVar3.mNexusObj;
        GStack_c0 = pTVar2.GetNexusLevelTable(GStack_a0.mId, HOBAECHIJCC, eStat);
        var uStack_70 = GStack_c0;
        pUVar3 = UserInfo.Instance;
        pGVar4 = pUVar3.Goods;
        if ((pGVar4.mHonorPoint) < uStack_70.mStat_lvup_price)
        {
            pTVar2 = TableManager.Instance;
            pSVar5 = pTVar2.GetDescription("common0047");
            pCVar6 = CommonMessageBox.Instance;
            pCVar6.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        else
        {
            pTVar2 = TableManager.Instance;
            pSVar5 = pTVar2.GetDescription("nexus_txt_0005");
            pCVar6 = CommonMessageBox.Instance;
            AACDGMKJPIM = Inlined.FUN_024e6208(uStack_70.mStat_lvup_price, "N0");
            pCVar6.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.HONOR_POINT, pSVar5, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
            {
                NetworkManager this_00;
                UserInfo this_01;
                HttpData_NexusStatLevelUp this_02;
                NexusObj GStack_70;

                if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                {
                    this_00 = NetworkManager.Instance;
                    this_01 = UserInfo.Instance;
                    GStack_70 = this_01.mNexusObj;
                    var bVar1 = eStat;
                    this_02 = new(GStack_70.mUid, bVar1);
                    this_00.SendPacket<HttpData_NexusStatLevelUp>(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
                    {
                        bool bVar2;
                        Dictionary<string, object> GDCDAPAAKAG;
                        UserInfo this_00;
                        UIManager this_01;
                        UI_Nexus_Setting this_02;

                        bVar2 = IHDIMAPMCNH.ContainsKey("nexus");
                        if (bVar2)
                        {
                            GDCDAPAAKAG = IHDIMAPMCNH["nexus"] as Dictionary<string, object>;
                            var GStack_90 = ServerObjectParser.ParseNexusObj(GDCDAPAAKAG);
                            var uStack_60 = GStack_90;
                            this_00 = UserInfo.Instance;
                            var uStack_c0 = uStack_60;
                            var GStack_f0 = uStack_60;
                            this_00.UpdateNexus(GStack_f0);
                            this_01 = UIManager.Instance;
                            this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
                            var uStack_120 = uStack_60;
                            var GStack_150 = uStack_60;
                            this_02.Refresh(GStack_150);
                        }
                        return;
                    }, true);
                }
                return;
            });
        }
        return;
    }
}