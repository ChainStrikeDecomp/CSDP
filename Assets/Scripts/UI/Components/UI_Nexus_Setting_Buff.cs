using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Nexus_Setting_Buff : MonoBehaviour
{
    private const float CLOKAHLLIFI = 16f;
    private const float GPGCJDDIGNA = 144f;
    private const int HFHEIMFFADH = 11;
    private GameDefine.ECHAR_ATTACK_RANGE_TYPE AAKBCBHGGMN;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, UIToggle> PFENGCLAGCC;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, StatGraph> OHOBPFKBMEM;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, Buttons> AALIOLBHEDH;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, Dictionary<GameDefine.ECHAR_STAT_TYPE, int>> AJAIKLMHLNN;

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
    }

    public void Init()
    {
        this.InitTabs();
        this.InitBuffGraph();
        this.InitBuffButtons();
        this.InitBuffIds();
        return;
    }

    public UI_Nexus_Setting_Buff()
    {
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, UIToggle> this_00;
        Dictionary<ECHAR_STAT_TYPE, StatGraph> this_01;
        Dictionary<ECHAR_STAT_TYPE, Buttons> this_02;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, Dictionary<ECHAR_STAT_TYPE, int>> this_03;

        this.AAKBCBHGGMN = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        this_00 = new();
        this.PFENGCLAGCC = this_00;
        this_01 = new();
        this.OHOBPFKBMEM = this_01;
        this_02 = new();
        this.AALIOLBHEDH = this_02;
        this_03 = new();
        this.AJAIKLMHLNN = this_03;
        return;
    }

    public void InitBuffGraph()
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

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data1/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat0/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data1");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.HP);
        pUVar4.text = pSVar5;
        value.mTrStat = pTVar1;
        value.mLbLevel = pUVar2;
        this.OHOBPFKBMEM.Add(ECHAR_STAT_TYPE.HP, value);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data2/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat1/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data2");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.ATTACK);
        pUVar4.text = pSVar5;
        value_00.mTrStat = pTVar1;
        value_00.mLbLevel = pUVar2;
        this.OHOBPFKBMEM.Add(ECHAR_STAT_TYPE.ATTACK, value_00);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data3/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat2/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data3");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.DEFENSE);
        pUVar4.text = pSVar5;
        value_01.mTrStat = pTVar1;
        value_01.mLbLevel = pUVar2;
        this.OHOBPFKBMEM.Add(ECHAR_STAT_TYPE.DEFENSE, value_01);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Data/Label_data4/Label_lv");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stats/Stat3/Guage");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Data/Label_data4");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pSVar5 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.COOPATTACK);
        pUVar4.text = pSVar5;
        value_02.mTrStat = pTVar1;
        value_02.mLbLevel = pUVar2;
        this.OHOBPFKBMEM.Add(ECHAR_STAT_TYPE.COOP_ATTACK, value_02);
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
        this.OHOBPFKBMEM.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, value_03);
        return;
    }

    public void InitBuffIds()
    {
        Dictionary<ECHAR_STAT_TYPE, int> pDVar1;
        ECHAR_ATTACK_RANGE_TYPE key;
        int value;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, Dictionary<ECHAR_STAT_TYPE, int>> this_00;

        key = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        value = 0x501e;
        while (true)
        {
            this_00 = this.AJAIKLMHLNN;
            pDVar1 = new();
            this_00.Add(key, pDVar1);
            pDVar1 = this.AJAIKLMHLNN[key];
            pDVar1.Add(ECHAR_STAT_TYPE.HP, value);
            pDVar1 = this.AJAIKLMHLNN[key];
            pDVar1.Add(ECHAR_STAT_TYPE.ATTACK, (value) + (1));
            pDVar1 = this.AJAIKLMHLNN[key];
            pDVar1.Add(ECHAR_STAT_TYPE.DEFENSE, (value) + (2));
            if ((this.AJAIKLMHLNN) == (null))
            {
                break;
            }
            pDVar1 = this.AJAIKLMHLNN[key];
            pDVar1.Add(ECHAR_STAT_TYPE.COOP_ATTACK, (value) + (3));
            pDVar1 = this.AJAIKLMHLNN[key];
            pDVar1.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, (value) + (4));
            key = (key) + (1);
            value = (value) + (5);
            if ((key) == ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN)
            {
                return;
            }
        }
    }

    public void InitTabs()
    {
        Transform pTVar1;
        UIToggle pUVar2;
        UIToggle pUVar5;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, UIToggle> pDVar6;

        pDVar6 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Tab_1");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pDVar6.Add(ECHAR_ATTACK_RANGE_TYPE.ROOK, pUVar2);
        var pOVar3 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.ROOK];
        var pOVar7 = pOVar3.onChange;
        EventDelegate.Add(pOVar7, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.ROOK];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetState(ECHAR_ATTACK_RANGE_TYPE.ROOK);
                return;
            }
            return;
        });
        pDVar6 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Tab_2");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pDVar6.Add(ECHAR_ATTACK_RANGE_TYPE.BISHOP, pUVar2);
        pOVar3 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.BISHOP];
        pOVar7 = pOVar3.onChange;
        EventDelegate.Add(pOVar7, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.BISHOP];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetState(ECHAR_ATTACK_RANGE_TYPE.BISHOP);
                return;
            }
            return;
        });
        pDVar6 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Tab_3");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pDVar6.Add(ECHAR_ATTACK_RANGE_TYPE.KING, pUVar2);
        pOVar3 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KING];
        pOVar7 = pOVar3.onChange;
        EventDelegate.Add(pOVar7, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KING];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetState(ECHAR_ATTACK_RANGE_TYPE.KING);
                return;
            }
            return;
        });
        pDVar6 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Tab_4");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pDVar6.Add(ECHAR_ATTACK_RANGE_TYPE.KNIGHT, pUVar2);
        pOVar3 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KNIGHT];
        pOVar7 = pOVar3.onChange;
        EventDelegate.Add(pOVar7, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KNIGHT];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetState(ECHAR_ATTACK_RANGE_TYPE.KNIGHT);
                return;
            }
            return;
        });
        pDVar6 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tab/Tab_5");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pDVar6.Add(ECHAR_ATTACK_RANGE_TYPE.QUEEN, pUVar2);
        pOVar3 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.QUEEN];
        pOVar7 = pOVar3.onChange;
        EventDelegate.Add(pOVar7, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.QUEEN];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.SetState(ECHAR_ATTACK_RANGE_TYPE.QUEEN);
                return;
            }
            return;
        });
        pUVar5 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.ROOK];
        pUVar5.value = true;
        pUVar5 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.BISHOP];
        pUVar5.value = false;
        pUVar5 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KING];
        pUVar5.value = false;
        pUVar5 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.KNIGHT];
        pUVar5.value = false;
        pUVar5 = this.PFENGCLAGCC[ECHAR_ATTACK_RANGE_TYPE.QUEEN];
        pUVar5.value = false;
        return;
    }

    public void SetBuffGraph(NexusObj MMHECMHAGNH)
    {
        int iVar1;
        Vector3 value;
        int key;
        TableManager this_01;
        string pSVar4;
        Dictionary<int, NexusBuffObj> this_02;
        Dictionary<ECHAR_STAT_TYPE, StatGraph> pDVar5;
        StatGraph UVar6;
        NexusBuffObj GVar7;
        Vector3 VStack_a8;

        var this_00 = this.AJAIKLMHLNN[this.AAKBCBHGGMN];
        var auStack_90 = this_00.GetEnumerator();
        var uVar3 = auStack_90.MoveNext();
        while (true)
        {
            if (!uVar3)
            {
                return;
            }
            this_02 = MMHECMHAGNH.mBuff_list;
            var uStack_98 = auStack_90.Current;
            key = uStack_98.Value;
            GVar7 = this_02[key];
            pDVar5 = this.OHOBPFKBMEM;
            uStack_98 = auStack_90.Current;
            var BVar2 = uStack_98.Key;
            UVar6 = pDVar5[BVar2];
            this_01 = TableManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            pSVar4 = this_01.GetDescription("battleready0021");
            iVar1 = (GVar7.mLevel) + (-(1));
            var iStack_9c = iVar1;
            pSVar4 = UtilityClass.StrFormat(pSVar4, iStack_9c);
            UVar6.mLbLevel.text = pSVar4;
            pDVar5 = this.OHOBPFKBMEM;
            uStack_98 = auStack_90.Current;
            BVar2 = uStack_98.Key;
            UVar6 = pDVar5[BVar2];
            VStack_a8 = new(0.0f, ((iVar1) * (12.8f)) + (16.0f), 0.0f);
            value.z = VStack_a8.z;
            value.x = VStack_a8.x;
            value.y = VStack_a8.y;
            UVar6.mTrStat.localPosition = value;
            uVar3 = auStack_90.MoveNext();
        }
    }

    public void InitBuffButtons()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar3;
        UILabel pUVar5;
        string pSVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        List<EventDelegate> pLVar9;
        Buttons UStack_78;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ClickBuff(ECHAR_STAT_TYPE.HP);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable/Label_Cost");
        UStack_78.mLbUpgradeValue = pTVar1.GetComponent<UILabel>();
        UStack_78.mBtUpgrade = pUVar3;
        UStack_78.mBtMax = pUVar2;
        this.AALIOLBHEDH.Add(ECHAR_STAT_TYPE.HP, UStack_78);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Enable/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.HP);
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pSVar6 = pUVar5.text;
        pUVar7.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_1/Btn_Complete/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar6 = pTVar8.GetDescription("battleresult_0014");
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ClickBuff(ECHAR_STAT_TYPE.ATTACK);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        UStack_78.mBtUpgrade = pUVar3;
        UStack_78.mLbUpgradeValue = pUVar5;
        UStack_78.mBtMax = pUVar2;
        this.AALIOLBHEDH.Add(ECHAR_STAT_TYPE.ATTACK, UStack_78);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Enable/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.ATTACK);
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pSVar6 = pUVar5.text;
        pUVar7.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_2/Btn_Complete/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar6 = pTVar8.GetDescription("battleresult_0014");
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ClickBuff(ECHAR_STAT_TYPE.DEFENSE);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        UStack_78.mBtUpgrade = pUVar3;
        UStack_78.mLbUpgradeValue = pUVar5;
        UStack_78.mBtMax = pUVar2;
        this.AALIOLBHEDH.Add(ECHAR_STAT_TYPE.DEFENSE, UStack_78);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Enable/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.DEFENSE);
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pSVar6 = pUVar5.text;
        pUVar7.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_3/Btn_Complete/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar6 = pTVar8.GetDescription("battleresult_0014");
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ClickBuff(ECHAR_STAT_TYPE.COOP_ATTACK);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        UStack_78.mBtUpgrade = pUVar3;
        UStack_78.mLbUpgradeValue = pUVar5;
        UStack_78.mBtMax = pUVar2;
        this.AALIOLBHEDH.Add(ECHAR_STAT_TYPE.COOP_ATTACK, UStack_78);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Enable/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.COOPATTACK);
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pSVar6 = pUVar5.text;
        pUVar7.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_4/Btn_Complete/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar6 = pTVar8.GetDescription("battleresult_0014");
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar3.onClick;
        EventDelegate.Set(pLVar9, () =>
        {
            this.ClickBuff(ECHAR_STAT_TYPE.CRITICAL_DAMAGE);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        UStack_78.mBtUpgrade = pUVar3;
        UStack_78.mLbUpgradeValue = pUVar5;
        UStack_78.mBtMax = pUVar2;
        this.AALIOLBHEDH.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, UStack_78);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Enable/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pSVar6 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE);
        pUVar5.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pSVar6 = pUVar5.text;
        pUVar7.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Group_Btn_5/Btn_Complete/Label_Cost");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar6 = pTVar8.GetDescription("battleresult_0014");
        pUVar5.text = pSVar6;
        return;
    }

    public void SetBuffButtons(NexusObj MMHECMHAGNH)
    {
        UILabel this_00;
        int iVar1;
        int iVar2;
        TableManager this_02;
        GameObject pGVar5;
        string LNENGBAHBKI;
        int ABHFMFJJJKM;
        Dictionary<int, NexusBuffObj> this_03;
        Dictionary<ECHAR_STAT_TYPE, Buttons> pDVar6;
        NexusBuffObj GVar7;
        Buttons UStack_e0;
        Buttons UStack_c8;
        Buttons UStack_b0;

        var this_01 = this.AJAIKLMHLNN[this.AAKBCBHGGMN];
        var auStack_80 = this_01.GetEnumerator();
        var uVar4 = auStack_80.MoveNext();
        if (uVar4)
        {
            do
            {
                this_03 = MMHECMHAGNH.mBuff_list;
                var uStack_98 = auStack_80.Current;
                iVar2 = uStack_98.Value;
                GVar7 = this_03[iVar2];
                ABHFMFJJJKM = GVar7.mLevel;
                this_02 = TableManager.Instance;
                uStack_98 = auStack_80.Current;
                iVar2 = uStack_98.Value;
                var auStack_90 = this_02.GetObjectBuffTable(iVar2, ABHFMFJJJKM);
                pDVar6 = this.AALIOLBHEDH;
                uStack_98 = auStack_80.Current;
                var BVar3 = uStack_98.Key;
                UStack_b0 = pDVar6[BVar3];
                pGVar5 = UStack_b0.mBtMax.gameObject;
                iVar1 = auStack_90.mMax_level;
                UtilityClass.SetActiveSafe(pGVar5, (iVar1) == (ABHFMFJJJKM));
                pDVar6 = this.AALIOLBHEDH;
                uStack_98 = auStack_80.Current;
                BVar3 = uStack_98.Key;
                UStack_c8 = pDVar6[BVar3];
                pGVar5 = UStack_c8.mBtUpgrade.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, (ABHFMFJJJKM) < (auStack_90.mMax_level));
                pDVar6 = this.AALIOLBHEDH;
                uStack_98 = auStack_80.Current;
                BVar3 = uStack_98.Key;
                UStack_e0 = pDVar6[BVar3];
                this_00 = UStack_e0.mLbUpgradeValue;
                LNENGBAHBKI = Inlined.FUN_024e6208(auStack_90.mLvup_price, "N0");
                this_00.text = LNENGBAHBKI;
                uVar4 = auStack_80.MoveNext();
            } while (uVar4);
        }
        return;
    }

    public void SetState(ECHAR_ATTACK_RANGE_TYPE EODEHPPLFGM)
    {
        UserInfo this_00;
        NexusObj GStack_c0;
        NexusObj GStack_90;
        NexusObj GStack_60;

        this.AAKBCBHGGMN = EODEHPPLFGM;
        this_00 = UserInfo.Instance;
        GStack_c0 = this_00.mNexusObj;
        GStack_60 = GStack_c0;
        this.SetBuffGraph(GStack_60);
        GStack_90 = GStack_c0;
        this.SetBuffButtons(GStack_90);
        return;
    }

    public void ClickBuff(GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD)
    {
        int key;
        TableManager pTVar2;
        UserInfo pUVar3;
        UserGoodsObj pGVar4;
        string pSVar5;
        CommonMessageBox pCVar6;
        object[] BHHJNHCDMPF;
        string AACDGMKJPIM;
        NexusBuffObj GVar7;
        NexusObj GStack_90;
        
        var eStat = HFGKJGGEGHD;
        var this_01 = this.AJAIKLMHLNN[this.AAKBCBHGGMN];
        key = this_01[eStat];
        pTVar2 = TableManager.Instance;
        pUVar3 = UserInfo.Instance;
        GStack_90 = pUVar3.mNexusObj;
        GVar7 = GStack_90.mBuff_list[key];
        var auStack_60 = pTVar2.GetObjectBuffTable(key, GVar7.mLevel);
        pUVar3 = UserInfo.Instance;
        pGVar4 = pUVar3.Goods;
        if ((pGVar4.mHonorPoint) < (auStack_60.mLvup_price))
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
            BHHJNHCDMPF = Array.Empty<object>();
            pSVar5 = UtilityClass.StrFormat_6(pSVar5, BHHJNHCDMPF);
            pCVar6 = CommonMessageBox.Instance;
            AACDGMKJPIM = Inlined.FUN_024e6208(auStack_60.mLvup_price, "N0");
            pCVar6.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.HONOR_POINT, pSVar5, AACDGMKJPIM, string.Empty, (UI_MessageBox.Action HPKAGJKGDMC) =>
            {
                int iVar1;
                UserInfo this_00;
                NexusObj GStack_70;

                if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this_00 = UserInfo.Instance;
                GStack_70 = this_00.mNexusObj;
                var this_01 = this.AJAIKLMHLNN[this.AAKBCBHGGMN];
                iVar1 = this_01[eStat];
                var this_02 = new HttpData_NexusBuffLevelUp(GStack_70.mUid, iVar1);
                NetworkManager.Instance.SendPacket(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
                {
                    bool bVar2;
                    Dictionary<string, object> GDCDAPAAKAG;
                    UserInfo this_00;
                    UIManager this_01;
                    UI_Nexus_Setting this_02;
                    
                    GDCDAPAAKAG = IHDIMAPMCNH["nexus"] as Dictionary<string, object>;
                    GStack_90 = ServerObjectParser.ParseNexusObj(GDCDAPAAKAG);
                    var uStack_60 = GStack_90;
                    this_00 = UserInfo.Instance;
                    var uStack_c0 = uStack_60;
                    if ((this_00) != (null))
                    {
                        var GStack_f0 = uStack_60;
                        this_00.UpdateNexus(GStack_f0);
                        this_01 = UIManager.Instance;
                        if ((this_01) != (null))
                        {
                            this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
                            bVar2 = this_02 != null;
                            if (bVar2)
                            {
                                var GStack_120 = uStack_60;
                                this_02.Refresh(GStack_120);
                            }
                            return;
                        }
                    }
                }, true);
                return;
            });
        }
        return;
    }
}