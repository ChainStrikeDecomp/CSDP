using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Evolution_Complete : BaseSubUI
{
    private UI_PortraitInfo LHALJGKIHAE;
    private Stat ALPHFFEPNIC;

    public struct Stat
    {
        public Dictionary<GameDefine.ECHAR_STAT_TYPE, UILabel> mDicStats;
        public UILabel mLbLv;
        public UISprite[] mSpGrades;
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_PortraitInfo this_01;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar5;
        UILabel pUVar6;
        UISprite[] pUVar7;
        UISprite pUVar8;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar12;
        int uStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot/Common_CharacterInfo");
        this_00 = pTVar1.gameObject;
        this_01 = this_00.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Star/Label_Level");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0125");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat1");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1001");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat2");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1002");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat3");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1003");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat4");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1004");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat5");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1005");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat6");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1006");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat7");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1007");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat8");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common1008");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Star/Label_Level/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.ALPHFFEPNIC.mLbLv = pUVar2;
        pDVar5 = new();
        this.ALPHFFEPNIC.mDicStats = pDVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat1/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.ATTACK, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat2/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat3/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat4/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.HP, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat5/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat6/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pDVar5.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar6);
        pDVar5 = this.ALPHFFEPNIC.mDicStats;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat7/Label_data");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        if ((pDVar5) != (null))
        {
            pDVar5.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar6);
            pDVar5 = this.ALPHFFEPNIC.mDicStats;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Stat/Group_stat/Label_stat8/Label_data");
            pUVar6 = pTVar1.GetComponent<UILabel>();
            pDVar5.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar6);
            pUVar7 = new UISprite[6];
            this.ALPHFFEPNIC.mSpGrades = pUVar7;
            uVar12 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar12))
                {
                    break;
                }
                uStack_64 = uVar12;
                pSVar4 = UtilityClass.StrFormat("Group_Star/Group_Grade/Recent/Star{0}", uStack_64);
                pUVar7 = this.ALPHFFEPNIC.mSpGrades;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find(pSVar4);
                pUVar8 = pTVar1.GetComponent<UISprite>();
                pUVar7[uVar12] = pUVar8;
                pUVar7 = this.ALPHFFEPNIC.mSpGrades;
                uVar12 = (uVar12) + (1);
            }
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Star/Btn_guide");
            var pUVar6_00 = pTVar1.GetComponent<UIButton>();
            GKMEFHBPPKM = pUVar6_00.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                UIManager this_00;
                UI_Settings_Help this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                this_01.Init(0x271c8, false, null);
                return;
            });
            pTVar1 = this.transform;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Complete/Label");
                pUVar2 = pTVar1.GetComponent<UILabel>();
                pTVar3 = TableManager.Instance;
                if ((pTVar3) != (null))
                {
                    pSVar4 = pTVar3.GetDescription("guardianmanage_0048");
                    if ((pUVar2) != (null))
                    {
                        pUVar2.text = pSVar4;
                        return;
                    }
                }
            }
        }
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        UI_PortraitInfo this_00;
        CharacterObj GStack_270;
        CharacterObj GStack_1b0;

        this_00 = this.LHALJGKIHAE;
        var auStack_f0 = EANLOPNHBIE;
        GStack_1b0 = auStack_f0;
        this_00.SetData(GStack_1b0, GameDefine.EPARTY_TYPE.USER, null);
        GStack_270 = EANLOPNHBIE;
        this.SetStats(GStack_270);
        return;
    }

    public void SetStats(CharacterObj EANLOPNHBIE)
    {
        Stat pUVar1;
        int ABHFMFJJJKM;
        int ODIBFCIBNMM;
        int KDOKMHPKKFB;
        int uVar3;
        string pSVar4;
        TableManager this_00;
        UILabel this_01;
        UISprite[] pUVar6;
        Stat local_2d0;
        Stat local_2b0;
        Stat local_290;
        Stat local_270;
        Stat local_250;
        Stat local_230;
        Stat local_210;
        Stat local_1f0;
        Dictionary<ECHAR_STAT_TYPE, UILabel> local_1d0;
        UILabel pUStack_1c8;
        UISprite[] local_1c0;
        CharacterTableStr GStack_118;

        this_01 = this.ALPHFFEPNIC.mLbLv;
        pSVar4 = Inlined.FUN_024e61d4(EANLOPNHBIE.mLevel);
        this_01.text = pSVar4;
        this_00 = TableManager.Instance;
        pUVar1 = this.ALPHFFEPNIC;
        GStack_118 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        ABHFMFJJJKM = EANLOPNHBIE.mLevel;
        ODIBFCIBNMM = EANLOPNHBIE.mEnchant_level;
        KDOKMHPKKFB = EANLOPNHBIE.mUltimate_transcendence_level;
        var local_1b8 = UtilityClass.GetStat_Normal(GStack_118.mID, ABHFMFJJJKM, ODIBFCIBNMM, KDOKMHPKKFB);
        local_1c0 = this.ALPHFFEPNIC.mSpGrades;
        pUStack_1c8 = this.ALPHFFEPNIC.mLbLv;
        local_1d0 = pUVar1.mDicStats;
        uVar3 = local_1b8.mAttackValue;
        local_1f0.mSpGrades = local_1c0;
        local_1f0.mLbLv = pUStack_1c8;
        local_1f0.mDicStats = local_1d0;
        this.SetStat(local_1f0, ECHAR_STAT_TYPE.ATTACK, uVar3);
        local_210.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_210.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_210.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mDefenseValue;
        this.SetStat(local_210, ECHAR_STAT_TYPE.DEFENSE, uVar3);
        local_230.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_230.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_230.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mCoopAttackValue;
        this.SetStat(local_230, ECHAR_STAT_TYPE.COOP_ATTACK, uVar3);
        local_250.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_250.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_250.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mHPValue;
        this.SetStat(local_250, ECHAR_STAT_TYPE.HP, uVar3);
        local_270.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_270.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_270.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mCriticalRate;
        this.SetStat(local_270, ECHAR_STAT_TYPE.CRITICAL_HIT, uVar3);
        local_290.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_290.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_290.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mCriticalDamageRate;
        this.SetStat(local_290, ECHAR_STAT_TYPE.CRITICAL_DAMAGE, uVar3);
        local_2b0.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_2b0.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_2b0.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mSpellHitRate;
        this.SetStat(local_2b0, ECHAR_STAT_TYPE.SPELL_HIT, uVar3);
        local_2d0.mSpGrades = this.ALPHFFEPNIC.mSpGrades;
        local_2d0.mLbLv = this.ALPHFFEPNIC.mLbLv;
        local_2d0.mDicStats = pUVar1.mDicStats;
        uVar3 = local_1b8.mSpellResistanceRate;
        this.SetStat(local_2d0, ECHAR_STAT_TYPE.SPELL_RESISTANCE, uVar3);
        if ((GStack_118.mLegendType) == (0))
        {
            pSVar4 = UIUtilityClass.GetSpriteName_Grade((GStack_118.mIsAwaken) != (false));
        }
        else
        {
            pSVar4 = UIUtilityClass.GetSpriteName_GradeLegend((GStack_118.mIsAwaken) != (false));
        }
        uVar3 = 0;
        while (true)
        {
            pUVar6 = this.ALPHFFEPNIC.mSpGrades;
            if ((pUVar6.Length) <= (uVar3))
            {
                return;
            }
            pUVar6 = this.ALPHFFEPNIC.mSpGrades;
            if ((pUVar6.Length) <= (uVar3))
            {
                break;
            }
            pUVar6[uVar3].spriteName = pSVar4;
            uVar3 = (uVar3) + (1);
        }
    }

    public void SetStat(Stat MANPOHAALAB, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int GJFGDJHLAGM)
    {
        UILabel this_00;
        string LNENGBAHBKI;

        this_00 = MANPOHAALAB.mDicStats[HFGKJGGEGHD];
        LNENGBAHBKI = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, GJFGDJHLAGM);
        this_00.text = LNENGBAHBKI;
        return;
    }

}