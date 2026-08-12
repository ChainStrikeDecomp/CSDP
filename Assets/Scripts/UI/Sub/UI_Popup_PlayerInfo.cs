using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_PlayerInfo : BaseSubUI
{
    private Transform CJLBMPLCAEL;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private int EPBJHNPBKAB;

    public void Init(int EEMBMICGNJJ, int OMAHPJCPLCM, bool JCKAKNACCCE, CharacterObj EANLOPNHBIE)
    {
        int ODIBFCIBNMM;
        int KDOKMHPKKFB;
        TableManager pTVar1;
        Transform pTVar2;
        UILabel this_00;
        CharacterTableStr GStack_3e0;
        BattlePawnStatStr GStack_328;
        BattlePawnStatStr GStack_288;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;

        pTVar1 = TableManager.Instance;
        GStack_108 = pTVar1.GetCharacterTable(EEMBMICGNJJ);
        this.NGGAIBLPEGG = GStack_108;
        this.FHKHNNOKAMK = EANLOPNHBIE;
        GStack_1c0 = GStack_108;
        this.InitCharacterInfo(GStack_1c0, OMAHPJCPLCM, JCKAKNACCCE, new());
        ODIBFCIBNMM = this.FHKHNNOKAMK.mEnchant_level;
        KDOKMHPKKFB = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        GStack_288 = UtilityClass.GetStat_Normal(EEMBMICGNJJ, OMAHPJCPLCM, ODIBFCIBNMM, KDOKMHPKKFB);
        GStack_328 = GStack_288;
        this.InitStat(GStack_328);
        GStack_3e0 = this.NGGAIBLPEGG;
        this.InitSkill(GStack_3e0, new());
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_00 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        this_00.text = pTVar1.GetDescription("battleready0020");
        this.InitCommon();
        return;
    }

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
                VStack_30 = new(0, 0, -2);
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                pTVar2.localPosition = value;
            }
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    public void InitCharacterInfo(CharacterTableStr HPFPEOIINDC, int IJFCHKBNFIN, bool JCKAKNACCCE, EquipmentCostumeStr CDFDNGMFLDD)
    {
        bool bVar1;
        byte bVar2;
        Vector3 value;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        Transform pTVar4;
        UILabel pUVar5;
        UILabel this_00;
        TableManager pTVar6;
        UISprite pUVar7;
        GameObject pGVar8;
        string pSVar9;
        int iVar11;
        Vector3 other;
        Vector3 VStack_120;
        EquipmentCostumeStr GStack_110;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Name");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pUVar5.text = HPFPEOIINDC.mCharNameStr;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Lv");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Lv_Reward");
        this_00 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        OMFLOJFMKNO = pTVar6.GetAttackRangeType(HPFPEOIINDC.mAttackRangeTableID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Moverange");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        if (JCKAKNACCCE)
        {
            pGVar8 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pTVar6 = TableManager.Instance;
            pSVar9 = pTVar6.GetDescription("common0027");
            pSVar9 = UtilityClass.StrFormat(pSVar9, IJFCHKBNFIN);
            this_00.text = pSVar9;
            pGVar8 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
        }
        else
        {
            pGVar8 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = pUVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pTVar6 = TableManager.Instance;
            pSVar9 = pTVar6.GetDescription("common0027");
            pSVar9 = UtilityClass.StrFormat(pSVar9, IJFCHKBNFIN);
            pUVar5.text = pSVar9;
            pGVar8 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pSVar9 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
            pUVar7.spriteName = pSVar9;
        }
        bVar1 = HPFPEOIINDC.mIsAwaken;
        pTVar4 = this.transform;
        iVar11 = 0;
        do
        {
            pSVar9 = string.Concat("Character/GradeGroup/Grade", iVar11);
            pTVar4 = pTVar4.Find(pSVar9);
            pUVar7 = pTVar4.GetComponent<UISprite>();
            if ((HPFPEOIINDC.mLegendType) == (0))
            {
                pSVar9 = UIUtilityClass.GetSpriteName_Grade((bVar1) != (false));
            }
            else
            {
                pSVar9 = UIUtilityClass.GetSpriteName_GradeLegend((bVar1) != (false));
            }
            pUVar7.spriteName = pSVar9;
            pGVar8 = pUVar7.gameObject;
            bVar2 = HPFPEOIINDC.mGrade;
            UtilityClass.SetActiveSafe(pGVar8, (iVar11) < (bVar2));
            iVar11 = (iVar11) + (1);
            pTVar4 = this.transform;
        } while ((iVar11) != (6));
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        pSVar9 = UIUtilityClass.GetSpriteName_Frame(GameDefine.EPARTY_TYPE.USER);
        pUVar7.spriteName = pSVar9;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Portrait");
        pUVar7 = pTVar4.GetComponent<UISprite>();
        GStack_110 = CDFDNGMFLDD;
        CharRscTableStr aiStack_e8 = new();
        Inlined.FUN_01a25648(ref aiStack_e8, HPFPEOIINDC, GStack_110);
        UIUtilityClass.SetSprite(aiStack_e8.mPortraitIngame, pUVar7);
        pUVar7.MakePixelPerfect();
        pTVar4 = pUVar7.transform;
        other.z = 1.0f;
        other.x = 1.2f;
        other.y = 1.2f;
        VStack_120 = new(other.x, other.y, other.z);
        value.z = VStack_120.z;
        value.x = VStack_120.x;
        value.y = VStack_120.y;
        pTVar4.localScale = value;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Character/Label_Value");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pSVar9 = UIUtilityClass.GetCharStatType(HPFPEOIINDC.mCharacterStatType);
        pUVar5.text = pSVar9;
        return;
    }

    public void InitCommon()
    {
        int iVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UIPanel this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            return;
        });
        pTVar2 = this.transform;
        this_01 = pTVar2.GetComponent<UIPanel>();
        iVar1 = this_01.depth;
        this.EPBJHNPBKAB = iVar1;
        return;
    }

    public void InitSkill(CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        Vector3 value;
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIGrid this_01;
        UI_Char_InfoSkill[] GDOBMJEAJEM;
        string pSVar5;
        UI_Char_InfoSkill pUVar6;
        long lVar7;
        UI_Char_InfoSkill pHVar11;
        uint uVar13;
        UI_Char_InfoSkill[] plVar14;
        Vector3 VVar15;
        CharacterTableStr GStack_218;

        var auStack_138 = HPFPEOIINDC;
        var uStack_160 = CDFDNGMFLDD;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("ToolTipPosition_Skill");
        this.CJLBMPLCAEL = pTVar2;
        if ((auStack_138.mLegendType == (0)) || ((this.NGGAIBLPEGG.mIsAwaken) == (false)) || ((this.NGGAIBLPEGG.mMaterial_type) != (0)))
        {
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Btn_Change");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.LOOBBJGDEEF.Find("Skills2");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Skills");
            this_01 = pTVar2.GetComponent<UIGrid>();
            pGVar3 = this_01.gameObject;
            pGVar3.SetActive(true);
            GDOBMJEAJEM = new UI_Char_InfoSkill[5];
            uVar13 = 0;
            while (true)
            {
                if ((GDOBMJEAJEM.Length) <= (uVar13))
                {
                    break;
                }
                pTVar2 = this.transform;
                pSVar5 = UtilityClass.StrFormat("Skills/Skill{0}", uVar13);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pUVar6 = pGVar3.AddComponent<UI_Char_InfoSkill>();
                lVar7 = uVar13;
                uVar13 = (uVar13) + (1);
                GDOBMJEAJEM[lVar7] = pUVar6;
            }
            GStack_218 = auStack_138;
            this.SetNormalSkill(GDOBMJEAJEM, GStack_218, uStack_160);
            pTVar2 = this_01.transform;
            var uStack_160_1 = new Vector3(0.8f, 0.8f, 0.8f);
            value.z = uStack_160_1.z;
            value.x = uStack_160_1.x;
            value.y = uStack_160_1.y;
            pTVar2.localScale = value;
            var iVar12 = GDOBMJEAJEM.Length;
            if ((0) < (iVar12))
            {
                uVar13 = 0;
                do
                {
                    pGVar3 = GDOBMJEAJEM[uVar13].gameObject;
                    bVar1 = pGVar3.activeSelf;
                    if (!(bVar1))
                    {
                        pTVar2 = this_01.transform;
                        VVar15 = Vector3.one;
                        pTVar2.localScale = VVar15;
                        break;
                    }
                    iVar12 = GDOBMJEAJEM.Length;
                    uVar13 = (uVar13) + (1);
                } while ((uVar13) < (iVar12));
            }
            this_01.Reposition();
        }
        else
        {
            pTVar2 = this.LOOBBJGDEEF.Find("Skills");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(false);
            pTVar2 = this.LOOBBJGDEEF.Find("Skills2");
            var pOVar9 = pTVar2.GetComponent<UIGrid>();
            pGVar3 = pOVar9.gameObject;
            pGVar3.SetActive(true);
            var pMVar10 = new UI_Char_InfoSkill[5];
            uVar13 = 0;
            while (true)
            {
                if (pMVar10.Length <= (uVar13))
                {
                    break;
                }
                plVar14 = pMVar10;
                pTVar2 = this.LOOBBJGDEEF;
                pSVar5 = UtilityClass.StrFormat("Skills2/Skill{0}", uVar13);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pHVar11 = pGVar3.AddComponent<UI_Char_InfoSkill>();
                plVar14[uVar13] = pHVar11;
                uVar13 = (uVar13) + (1);
            }
            pTVar2 = this.LOOBBJGDEEF.Find("UI_Popup_PlayerInfo_Btn_Change");
            var pOVar9_1 = pTVar2.GetComponent<UIToggle>();
            pGVar3 = pOVar9_1.gameObject;
            pGVar3.SetActive(true);
            EventDelegate.Set(pOVar9_1.onChange, () =>
            {
                bool bVar1;
                UIGrid pUVar2;
                UI_Popup_PlayerInfo this_00;
                UI_Char_InfoSkill[] GDOBMJEAJEM;

                var tg = pOVar9_1;
                var skills = pMVar10;
                var grid = pOVar9;
                var charTable = auStack_138;
                var costume = uStack_160;

                bVar1 = tg.value;
                this_00 = this;
                GDOBMJEAJEM = skills;
                if (bVar1)
                {
                    var auStack_f8 = charTable;
                    var uStack_120 = costume;
                    var GStack_1d8 = auStack_f8;
                    var auStack_200 = uStack_120;
                    this_00.SetChainSkill(GDOBMJEAJEM, GStack_1d8, auStack_200);
                }
                else
                {
                    var auStack_f8 = charTable;
                    var uStack_120 = costume;
                    var GStack_2b8 = auStack_f8;
                    var auStack_2e0 = uStack_120;
                    this_00.SetNormalSkill(GDOBMJEAJEM, GStack_2b8, auStack_2e0);
                }
                pUVar2 = grid;
                pUVar2.Reposition();
                return;
            });
        }
        return;
    }

    public void InitStat(BattlePawnStatStr NAKKKPLLKGM)
    {
        ObscuredInt value;
        int iVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Attack");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1001");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Defence");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1002");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_Coop");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1003");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Category_HP");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common1004");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Attack");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        value = NAKKKPLLKGM.mAttackValue;
        iVar1 = (value);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.ATTACK, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Defence");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mDefenseValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.DEFENSE, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_Coop");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mCoopAttackValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.COOP_ATTACK, iVar1);
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Stat/Label_Data_HP");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        iVar1 = (NAKKKPLLKGM.mHPValue);
        pSVar5 = UIUtilityClass.GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE.HP, iVar1);
        pUVar3.text = pSVar5;
        return;
    }

    public void OnClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public void SetNormalSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager pTVar6;
        bool uVar9;
        GameObject pGVar13;
        int uVar14;
        int uVar15;
        int[] pIVar16;
        UI_Char_InfoSkill pUVar17;
        SkillInfoInCharacterTableStr GVar18;

        uVar14 = 0;
        while (true)
        {
            if ((GDOBMJEAJEM.Length) <= (uVar14))
            {
                break;
            }
            pGVar13 = GDOBMJEAJEM[uVar14].gameObject;
            pGVar13.SetActive(false);
            uVar14 = (uVar14) + (1);
        }
        iVar4 = 0;
        pGVar1 = this.FHKHNNOKAMK;
        while (true)
        {
            iVar3 = HPFPEOIINDC.mSkillInfoList.Count;
            if ((iVar3) <= (iVar4))
            {
                break;
            }
            GVar18 = HPFPEOIINDC.mSkillInfoList[iVar4];
            if (GVar18.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar6 = TableManager.Instance;
                iVar3 = Inlined.FUN_01a257f8(HPFPEOIINDC);
                var auStack_1a0 = pTVar6.GetSkillTable(iVar3);
                var auStack_c8 = auStack_1a0;
                var auStack_260 = new CharacterObj();
                uVar9 = pGVar1.Equals(auStack_260);
                if (!uVar9)
                {
                    iVar3 = this.FHKHNNOKAMK.mSkill_leader_level;
                }
                else
                {
                    iVar3 = 1;
                }
                pUVar17 = GDOBMJEAJEM[0];
                var auStack_260_1 = auStack_c8;
                var auStack_1a0_1 = CDFDNGMFLDD;
                var GStack_2c8 = auStack_260_1;
                var uStack_2f0 = auStack_1a0_1;
                pUVar17.SetData(GStack_2c8, iVar3, this.ShowSkillInfo, true, uStack_2f0, false);
                pGVar13 = GDOBMJEAJEM[0].gameObject;
                UtilityClass.SetActiveSafe(pGVar13, true);
            }
            iVar4 = (iVar4) + (1);
        }
        iVar4 = Inlined.FUN_01a258dc(HPFPEOIINDC);
        if ((0) < (iVar4))
        {
            uVar15 = 0;
            uVar14 = 1;
            do
            {
                pTVar6 = TableManager.Instance;
                iVar4 = Inlined.FUN_01a259a0(HPFPEOIINDC, uVar15, out var _);
                var auStack_260 = pTVar6.GetSkillTable(iVar4);
                bVar2 = auStack_260.mIsHideSkill;
                var uStack_d8 = auStack_260;
                if ((bVar2) == (false))
                {
                    var auStack_260_1 = new CharacterObj();
                    uVar9 = pGVar1.Equals(auStack_260_1);
                    if (!uVar9)
                    {
                        pIVar16 = this.FHKHNNOKAMK.mSkillLevels;
                        iVar3 = pIVar16[uVar15];
                    }
                    else
                    {
                        iVar3 = 1;
                    }
                    pUVar17 = GDOBMJEAJEM[uVar14];
                    var uStack_300 = uStack_d8;
                    var auStack_1a0 = CDFDNGMFLDD;
                    var auStack_368 = uStack_300;
                    auStack_368.mIsHideSkill = false;
                    var uStack_390 = auStack_1a0;
                    pUVar17.SetData(auStack_368, iVar3, this.ShowSkillInfo, true, uStack_390, false);
                    pUVar17 = GDOBMJEAJEM[uVar14];
                    pGVar13 = pUVar17.gameObject;
                    UtilityClass.SetActiveSafe(pGVar13, true);
                    uVar14 = (uVar14) + (1);
                }
                iVar5 = Inlined.FUN_01a258dc(HPFPEOIINDC);
                iVar4 = (uVar15) + (2);
                uVar15 = (uVar15) + (1);
            } while ((iVar4) <= (iVar5));
        }
        return;
    }

    public void SetChainSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, EquipmentCostumeStr CDFDNGMFLDD)
    {
        int uVar1;
        bool bVar2;
        int iVar3;
        TableManager this_00;
        GameObject pGVar5;
        int uVar6;
        UI_Char_InfoSkill pUVar7;

        uVar6 = 0;
        while (true)
        {
            uVar1 = GDOBMJEAJEM.Length;
            if ((uVar1) <= (uVar6))
            {
                break;
            }
            pGVar5 = GDOBMJEAJEM[uVar6].gameObject;
            pGVar5.SetActive(false);
            uVar6 = (uVar6) + (1);
        }
        if ((0) < (uVar1))
        {
            uVar6 = 0;
            do
            {
                var auStack_2a8 = HPFPEOIINDC;
                var GStack_180 = auStack_2a8;
                iVar3 = UIUtilityClass.GetChainSkillId(GStack_180, uVar6);
                if ((iVar3) == (0))
                {
                    pGVar5 = GDOBMJEAJEM[uVar6].gameObject;
                    bVar2 = false;
                }
                else
                {
                    this_00 = TableManager.Instance;
                    var GStack_1e8 = this_00.GetSkillTable(iVar3);
                    var auStack_c8 = GStack_1e8;
                    var auStack_2a8_1 = this.FHKHNNOKAMK;
                    var GStack_368 = auStack_2a8_1;
                    iVar3 = UIUtilityClass.GetChainSkillLv(GStack_368, uVar6);
                    if ((iVar3) == (0))
                    {
                        iVar3 = 1;
                    }
                    auStack_2a8_1 = this.FHKHNNOKAMK;
                    var GStack_428 = auStack_2a8_1;
                    bVar2 = UIUtilityClass.IsOpenedChainSkill(GStack_428, uVar6);
                    pUVar7 = GDOBMJEAJEM[uVar6];
                    GStack_1e8 = auStack_c8;
                    var uStack_450 = CDFDNGMFLDD;
                    var GStack_4b8 = GStack_1e8;
                    var auStack_4e0 = uStack_450;
                    pUVar7.SetData(GStack_4b8, iVar3, this.ShowSkillInfo, true, auStack_4e0, !bVar2);
                    pUVar7 = GDOBMJEAJEM[uVar6];
                    pGVar5 = pUVar7.gameObject;
                    bVar2 = true;
                }
                pGVar5.SetActive(bVar2);
                uVar6 = (uVar6) + (1);
            } while ((uVar6) < (GDOBMJEAJEM.Length));
        }
        return;
    }

    public void ShowSkillInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        short sVar2;
        bool bVar3;
        int ABHFMFJJJKM;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar4;
        Transform pTVar6;
        UIPanel this_01;
        UnityEngine.Component this_02;
        UI_Char_InfoSkill this_03;
        UI_Char_InfoSkill y;
        UI_Popup_PlayerInfo pUVar8;
        Vector3 value;
        SkillTableStr GStack_2b0;
        CharacterTableStr GStack_248;
        SkillTableStr GStack_190;

        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Char_InfoSkill OGABLPCPKMI = null;

        while (true)
        {
            pUVar8 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                pUVar4 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                if ((pUVar4) == (null))
                {
                    IOMKFNNJCEB = null;
                }
                IOMKFNNJCEB = pUVar4;
                pUVar4.Init();
                pUVar4 = IOMKFNNJCEB;
                pTVar6 = pUVar4.transform;
                this_01 = pTVar6.GetComponent<UIPanel>();
                this_01.depth = (pUVar8.EPBJHNPBKAB) + (1);
                OGABLPCPKMI = null;
            }
            this_02 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_03 = this_02.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_03 != null;
            if (bVar3)
            {
                y = OGABLPCPKMI;
                bVar3 = this_03 != y;
                if (bVar3)
                {
                    pUVar4 = IOMKFNNJCEB;
                    var auStack_128 = pUVar8.NGGAIBLPEGG;
                    sVar2 = pUVar8.NGGAIBLPEGG.mAttackRangeTableID;
                    GStack_190 = this_03.mTableSkill;
                    ABHFMFJJJKM = this_03.mSkillLevel;
                    GStack_248 = auStack_128;
                    GStack_2b0 = GStack_190;
                    pUVar4.SetData_1(GStack_248, sVar2, GStack_2b0, ABHFMFJJJKM);
                    pTVar6 = IOMKFNNJCEB.transform;
                    value = pUVar8.CJLBMPLCAEL.position;
                    pTVar6.position = value;
                    OGABLPCPKMI = this_03;
                }
            }
            bVar3 = this_03 == null;
            if (!(bVar3))
            {
                bVar3 = UtilityClass.GetMouseButtonUp();
                if (!(bVar3))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((IOMKFNNJCEB) != (null))
            {
                IOMKFNNJCEB.FadeOut();
                yield break;
            }
        }
    }
}