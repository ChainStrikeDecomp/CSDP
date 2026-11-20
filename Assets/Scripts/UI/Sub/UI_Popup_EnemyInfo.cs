using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_EnemyInfo : BaseSubUI
{
    private GameDefine.CharacterPlacementTableStr FNEDCPPCJAL;
    private Transform CJLBMPLCAEL;

    public void Init(CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ)
    {
        TableManager pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel this_01;
        string LNENGBAHBKI;
        CharacterPlacementTableStr GStack_620;
        CharacterTableStr GStack_4a8;
        CharacterPlacementTableStr GStack_3f0;
        CharacterTableStr GStack_278;
        CharacterTableStr GStack_1c0;
        CharacterTableStr auStack_108;

        auStack_108 = new();
        FNEDCPPCJAL = IKCKKINPFMC;
        pTVar1 = TableManager.Instance;
        GStack_1c0 = pTVar1.GetCharacterTable(IKCKKINPFMC.mCharacterTableID);
        auStack_108 = GStack_1c0;
        GStack_278 = GStack_1c0;
        GStack_3f0 = IKCKKINPFMC;
        this.Refresh(GStack_278, GStack_3f0, OAEBEAEAGNJ, false);
        GStack_4a8 = auStack_108;
        GStack_620 = IKCKKINPFMC;
        this.SetWidesprea(GStack_4a8, GStack_620, OAEBEAEAGNJ);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, OnClickClose);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        LNENGBAHBKI = pTVar1.GetDescription("battleready0011");
        this_01.text = LNENGBAHBKI;
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    public void OnClickClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_EnemyInfo);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }


    public void SetWidesprea(CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        Transform pTVar3;
        UIToggle pUVar5;
        GameInfo this_00;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        GameObject pGVar9;
        UIToggle pUVar12;
        List<EventDelegate> pLVar14;

        var auStack_118 = HPFPEOIINDC;
        var charTable = auStack_118;
        var aGStack_290 = IKCKKINPFMC;
        var placementTable = aGStack_290;
        var bShowLv = OAEBEAEAGNJ;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Popup_EnemyInfo_Btn_Toggle");
        var pOVar4 = pTVar3.GetComponent<UIToggle>();
        var tg1 = pOVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Popup_EnemyInfo_Btn_Toggle2");
        pUVar5 = pTVar3.GetComponent<UIToggle>();
        var tg2 = pUVar5;
        this_00 = GameInfo.Instance;
        GVar1 = this_00.GetStageType();
        if ((GVar1 != ESTAGE_TYPE.GUILD_WAR_BOSS && GVar1 != ESTAGE_TYPE.WORLD_BOSS && GVar1 != ESTAGE_TYPE.WORLD_BOSS_ATTACK) || (charTable.mCharacterTypeEnum != ECHARACTER_TYPE.BOSS))
        {
            pGVar9 = tg1.gameObject;
            pGVar9.SetActive(false);
            pGVar9 = tg2.gameObject;
            pGVar9.SetActive(false);
            return;
        }
        var pCVar11 = tg1;
        pTVar3 = pCVar11.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss046");
        pUVar6.text = pSVar8;
        pCVar11 = tg1;
        pTVar3 = pCVar11.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss046");
        pUVar6.text = pSVar8;
        pCVar11 = tg2;
        pTVar3 = pCVar11.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss013");
        pUVar6.text = pSVar8;
        pCVar11 = tg2;
        pTVar3 = pCVar11.transform;
        pTVar3 = pTVar3.Find("Checkmark/Label");
        pUVar6 = pTVar3.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("worldboss013");
        pUVar6.text = pSVar8;
        pCVar11 = tg1;
        pGVar9 = pCVar11.gameObject;
        pGVar9.SetActive(true);
        pUVar12 = tg1;
        pUVar12.value = true;
        pCVar11 = tg2;
        pGVar9 = pCVar11.gameObject;
        pGVar9.SetActive(true);
        pUVar12 = tg2;
        pUVar12.value = false;
        pTVar7 = TableManager.Instance;
        var aGStack_290_00 = pTVar7.GetCharacterTable(charTable.mCharacterTableID_Upgrade);
        var charTable_upgrade = aGStack_290_00;
        var lVar13 = tg1;
        pLVar14 = lVar13.onChange;
        EventDelegate.Set(tg1.onChange, () =>
        {
            bool bVar1;
            CharacterPlacementTableStr GStack_490;
            CharacterTableStr GStack_318;

            bVar1 = tg1.value;
            if (bVar1)
            {
                var auStack_e8 = charTable;
                var auStack_260 = placementTable;
                bVar1 = bShowLv;
                GStack_318 = auStack_e8;
                GStack_490 = auStack_260;
                this.Refresh(GStack_318, GStack_490, (bVar1) != (false), false);
            }
            return;
        });
        lVar13 = tg2;
        pLVar14 = lVar13.onChange;
        EventDelegate.Set(tg2.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;
            CharacterPlacementTableStr GStack_4a0;
            CharacterTableStr GStack_328;

            this_00 = tg2;
            bVar1 = this_00.value;
            if (bVar1)
            {
                var auStack_f8 = charTable_upgrade;
                var auStack_270 = placementTable;
                bVar1 = bShowLv;
                GStack_328 = auStack_f8;
                GStack_4a0 = auStack_270;
                this.Refresh(GStack_328, GStack_4a0, (bVar1) != (false), true);
            }
            return;
        });
        return;
    }

    public void Refresh(CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ, bool KGLIHKFOEGA)
    {
        CharacterPlacementTableStr GStack_6d0;
        CharacterTableStr GStack_558;
        CharacterPlacementTableStr GStack_4a0;
        CharacterTableStr GStack_328;
        CharacterPlacementTableStr GStack_270;
        CharacterTableStr GStack_f8;

        GStack_f8 = HPFPEOIINDC;
        GStack_270 = IKCKKINPFMC;
        this.SetCharacterInfo(GStack_f8, GStack_270, OAEBEAEAGNJ);
        GStack_328 = HPFPEOIINDC;
        GStack_4a0 = IKCKKINPFMC;
        this.SetSkill(GStack_328, GStack_4a0, OAEBEAEAGNJ, KGLIHKFOEGA);
        GStack_558 = HPFPEOIINDC;
        GStack_6d0 = IKCKKINPFMC;
        this.SetStats(GStack_558, GStack_6d0);
        return;
    }

    public void SetCharacterInfo(CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ)
    {
        bool bVar2;
        Vector3 value;
        GameDefine.ESTAGE_TYPE GVar4;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        Transform pTVar5;
        UILabel pUVar6;
        GameInfo this_00;
        TableManager pTVar7;
        string pSVar8;
        GameObject pGVar9;
        UISprite pUVar11;
        int iVar12;
        Vector3 VStack_2a0;

        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Character/Label_Name");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pUVar6.text = HPFPEOIINDC.mCharNameStr;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Character/Label_Lv");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        this_00 = GameInfo.Instance;
        GVar4 = this_00.GetStageType();
        if (GVar4 < ESTAGE_TYPE.GUILD_WAR_STONE)
        {
            if (GVar4 != ESTAGE_TYPE.PVP_STAGE && GVar4 != ESTAGE_TYPE.RIVAL)
            {
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("common0027");
                pSVar8 = UtilityClass.StrFormat(pSVar8, IKCKKINPFMC.mLevel);
                pUVar6.text = pSVar8;
                pGVar9 = pUVar6.gameObject;
            }
            else
            {
                if ((IKCKKINPFMC.mIsNexus) == (false))
                {
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("common0027");
                    pSVar8 = UtilityClass.StrFormat(pSVar8, IKCKKINPFMC.mLevel);
                    pUVar6.text = pSVar8;
                    pGVar9 = pUVar6.gameObject;
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("common0027");
                    pSVar8 = UtilityClass.StrFormat(pSVar8, "????");
                    pUVar6.text = pSVar8;
                    pGVar9 = pUVar6.gameObject;
                    OAEBEAEAGNJ = true;
                }
            }
        }
        else
        {
            if (GVar4 != ESTAGE_TYPE.GUILD_WAR_BOSS && GVar4 != ESTAGE_TYPE.WORLD_BOSS && GVar4 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("common0027");
                pSVar8 = UtilityClass.StrFormat(pSVar8, IKCKKINPFMC.mLevel);
                pUVar6.text = pSVar8;
                pGVar9 = pUVar6.gameObject;
            }
            else
            {
                if ((HPFPEOIINDC.mCharacterTypeEnum) == ECHARACTER_TYPE.BOSS)
                {
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("common0027");
                    pSVar8 = UtilityClass.StrFormat(pSVar8, "????");
                    pUVar6.text = pSVar8;
                    goto LAB_01be30c0;
                }
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("common0027");
                pSVar8 = UtilityClass.StrFormat(pSVar8, IKCKKINPFMC.mLevel);
                pUVar6.text = pSVar8;
                pGVar9 = pUVar6.gameObject;
            }
        }
        UtilityClass.SetActiveSafe(pGVar9, OAEBEAEAGNJ);
    LAB_01be30c0:
        var bVar1 = HPFPEOIINDC.mGrade;
        bVar2 = HPFPEOIINDC.mIsAwaken;
        pTVar5 = this.transform;
        iVar12 = 0;
        do
        {
            pSVar8 = string.Concat("Character/GradeGroup/Grade", iVar12);
            pTVar5 = pTVar5.Find(pSVar8);
            pUVar11 = pTVar5.GetComponent<UISprite>();
            if ((HPFPEOIINDC.mLegendType) == (0))
            {
                pSVar8 = UIUtilityClass.GetSpriteName_Grade((bVar2) != (false));
            }
            else
            {
                pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend((bVar2) != (false));
            }
            pUVar11.spriteName = pSVar8;
            pGVar9 = pUVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, (iVar12) < (bVar1));
            iVar12 = (iVar12) + (1);
            pTVar5 = this.transform;
        } while ((iVar12) != (6));
        pTVar5 = pTVar5.Find("Character/Moverange");
        pUVar11 = pTVar5.GetComponent<UISprite>();
        pTVar7 = TableManager.Instance;
        OMFLOJFMKNO = pTVar7.GetAttackRangeType(HPFPEOIINDC.mAttackRangeTableID);
        pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.ENEMY, true);
        pUVar11.spriteName = pSVar8;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Character/Portrait");
        pUVar11 = pTVar5.GetComponent<UISprite>();
        var aiStack_1d8 = IKCKKINPFMC;
        CharRscTableStr auStack_260 = new();
        Inlined.FUN_01a25648(ref auStack_260, HPFPEOIINDC, new());
        UIUtilityClass.SetSprite(auStack_260.mPortraitSprite, pUVar11);
        pUVar11.MakePixelPerfect();
        pTVar5 = pUVar11.transform;
        VStack_2a0 = new(1.2f, 1.2f, 1.0f);
        value.z = VStack_2a0.z;
        value.x = VStack_2a0.x;
        value.y = VStack_2a0.y;
        pTVar5.localScale = value;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Character/Label_Value");
        if ((pTVar5) != (null))
        {
            pUVar6 = pTVar5.GetComponent<UILabel>();
            pSVar8 = UIUtilityClass.GetCharStatType(HPFPEOIINDC.mCharacterStatType);
            if ((pUVar6) != (null))
            {
                pUVar6.text = pSVar8;
                return;
            }
        }
    }

    public void SetSkill(CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool MPMDDIDBIDG, bool KGLIHKFOEGA)
    {
        bool bVar1;
        Transform pTVar3;
        TableManager this_01;
        GameObject pGVar4;
        UIGrid pUVar5;
        UI_Char_InfoSkill[] GDOBMJEAJEM;
        string pSVar7;
        UI_Char_InfoSkill pUVar8;
        UI_Char_InfoSkill pHVar13;
        int uVar14;
        UI_Char_InfoSkill ppUVar15;
        UI_Char_InfoSkill[] plVar16;
        Char_Chainskill GVar17;
        CharacterPlacementTableStr GStack_4c0;
        CharacterTableStr GStack_348;

        var auStack_118 = HPFPEOIINDC;
        var charTable = auStack_118;
        var auStack_290 = IKCKKINPFMC;
        var placementTable = auStack_290;
        var showLv = MPMDDIDBIDG;
        if (KGLIHKFOEGA)
        {
            charTable.mIsAwaken = true;
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("ToolTipPosition_Skill");
        this.CJLBMPLCAEL = pTVar3;
        this_01 = TableManager.Instance;
        GVar17 = this_01.GetChainSkillTable(charTable.mCharacterGroupUID);
        if ((((charTable.mLegendType == (0)) || ((GVar17.mListChainSkill) == (null))) || GVar17.mListChainSkill.Count < 1 || charTable.mIsAwaken == false || charTable.mMaterial_type != EMATERIAL_TYPE.NORMAL))
        {
            pTVar3 = this.LOOBBJGDEEF.Find("UI_Popup_EnemyInfo_Btn_Change");
            pGVar4 = pTVar3.gameObject;
            pGVar4.SetActive(false);
            pTVar3 = this.LOOBBJGDEEF.Find("Skills2");
            pGVar4 = pTVar3.gameObject;
            pGVar4.SetActive(false);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Skills");
            pUVar5 = pTVar3.GetComponent<UIGrid>();
            GDOBMJEAJEM = new UI_Char_InfoSkill[5];
            uVar14 = 0;
            while (true)
            {
                if ((GDOBMJEAJEM.Length) <= (uVar14))
                {
                    break;
                }
                pSVar7 = UtilityClass.StrFormat("Skills/Skill{0}", uVar14);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find(pSVar7);
                pGVar4 = pTVar3.gameObject;
                pUVar8 = pGVar4.GetComponent<UI_Char_InfoSkill>();
                GDOBMJEAJEM[uVar14] = pUVar8;
                bVar1 = pUVar8 == null;
                if (bVar1)
                {
                    pTVar3 = this.transform;
                    pTVar3 = pTVar3.Find(pSVar7);
                    pGVar4 = pTVar3.gameObject;
                    pUVar8 = pGVar4.AddComponent<UI_Char_InfoSkill>();
                    GDOBMJEAJEM[uVar14] = pUVar8;
                }
                pGVar4 = GDOBMJEAJEM[uVar14].gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                uVar14 = (uVar14) + (1);
            }
            auStack_118 = charTable;
            auStack_290 = placementTable;
            bVar1 = showLv;
            GStack_348 = auStack_118;
            GStack_4c0 = auStack_290;
            this.SetNormalSkill(GDOBMJEAJEM, GStack_348, GStack_4c0, bVar1);
            pUVar5.Reposition();
        }
        else
        {
            pTVar3 = this.LOOBBJGDEEF.Find("Skills");
            pGVar4 = pTVar3.gameObject;
            pGVar4.SetActive(false);
            pTVar3 = this.LOOBBJGDEEF.Find("Skills2");
            var pOVar11 = pTVar3.GetComponent<UIGrid>();
            var grid = pOVar11;
            pGVar4 = pOVar11.gameObject;
            pGVar4.SetActive(true);
            var pMVar12 = new UI_Char_InfoSkill[5];
            var skills = pMVar12;
            uVar14 = 0;
            while (true)
            {
                if (pMVar12.Length <= (uVar14))
                {
                    break;
                }
                plVar16 = skills;
                pTVar3 = this.transform;
                pSVar7 = UtilityClass.StrFormat("Skills2/Skill{0}", uVar14);
                pTVar3 = pTVar3.Find(pSVar7);
                pGVar4 = pTVar3.gameObject;
                pHVar13 = pGVar4.AddComponent<UI_Char_InfoSkill>();
                plVar16[uVar14] = pHVar13;
                pMVar12 = skills;
                uVar14 = (uVar14) + (1);
            }
            pTVar3 = this.LOOBBJGDEEF.Find("UI_Popup_EnemyInfo_Btn_Change");
            var pOVar11_00 = pTVar3.GetComponent<UIToggle>();
            var tg = pOVar11_00;
            pGVar4 = pOVar11.gameObject;
            pGVar4.SetActive(true);
            tg.value = false;
            var GKMEFHBPPKM = tg.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;
                UIGrid pUVar2;
                UI_Char_InfoSkill[] GDOBMJEAJEM;
                CharacterPlacementTableStr GStack_6e0;
                CharacterTableStr GStack_568;
                CharacterPlacementTableStr GStack_4b0;
                CharacterTableStr GStack_338;

                bVar1 = tg.value;
                GDOBMJEAJEM = skills;
                if (bVar1)
                {
                    var auStack_108 = charTable;
                    var auStack_280 = placementTable;
                    bVar1 = showLv;
                    GStack_338 = auStack_108;
                    GStack_4b0 = auStack_280;
                    this.SetChainSkill(GDOBMJEAJEM, GStack_338, GStack_4b0, (bVar1) != (false));
                }
                else
                {
                    var auStack_108 = charTable;
                    var auStack_280 = placementTable;
                    bVar1 = showLv;
                    GStack_568 = auStack_108;
                    GStack_6e0 = auStack_280;
                    this.SetNormalSkill(GDOBMJEAJEM, GStack_568, GStack_6e0, (bVar1) != (false));
                }
                pUVar2 = grid;
                pUVar2.Reposition();
                return;
            });
        }
        return;
    }

    public void SetStats(CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC)
    {
        int iVar1;
        int iVar2;
        ObscuredInt OVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        int iVar6;
        int iVar7;
        List<EquipmentObj> this_00;
        GameInfo pGVar8;
        Transform pTVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UILabel this_01;
        UILabel this_02;
        UILabel this_03;
        int LNENGBAHBKI;
        ECHARACTER_STAT_TYPE bVar3;
        BattlePawnStatStr auStack_2a0;

        this_00 = new();
        pGVar8 = GameInfo.Instance;
        GVar5 = pGVar8.GetStageType();
        if (GVar5 != ESTAGE_TYPE.PVP_STAGE)
        {
            this_00 = IKCKKINPFMC.mEquipmentList;
        }
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Category_Attack");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common1001");
        pUVar10.text = pSVar12;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Category_Defence");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common1002");
        pUVar10.text = pSVar12;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Category_Coop");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common1003");
        pUVar10.text = pSVar12;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Category_HP");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common1004");
        pUVar10.text = pSVar12;
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Data_Attack");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Data_Defence");
        this_01 = pTVar9.GetComponent<UILabel>();
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Data_Coop");
        this_02 = pTVar9.GetComponent<UILabel>();
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Label_Stat/Label_Data_HP");
        this_03 = pTVar9.GetComponent<UILabel>();
        pGVar8 = GameInfo.Instance;
        GVar5 = pGVar8.GetStageType();
        if (GVar5 < ESTAGE_TYPE.GUILD_WAR_STONE)
        {
            if (GVar5 == ESTAGE_TYPE.PVP_STAGE || GVar5 == ESTAGE_TYPE.RIVAL)
            {
                if ((IKCKKINPFMC.mIsNexus) != (false))
                {
                    pUVar10.text = "????";
                    this_01.text = "????";
                    this_02.text = "????";
                    pSVar12 = "????";
                    this_03.text = pSVar12;
                    return;
                }
                iVar6 = IKCKKINPFMC.mLevel;
                iVar7 = IKCKKINPFMC.mEnchantLevel;
                iVar1 = HPFPEOIINDC.mID;
                bVar3 = HPFPEOIINDC.mCharacterStatType;
                var auStack_1d8 = IKCKKINPFMC;
                iVar2 = IKCKKINPFMC.mUltimate_Transcendence_Level;
                auStack_2a0 = UtilityClass.GetStat_Total(iVar1, iVar6, iVar7, this_00, bVar3, 0, auStack_1d8.mEquipmentCostume, iVar2);
                iVar6 = auStack_2a0.mAttackValue;
                iVar7 = IKCKKINPFMC.mAddEquipmentStat_Attack;
                pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, (iVar7) + (iVar6));
                pUVar10.text = pSVar12;
            }
            else
            {
                if ((IKCKKINPFMC.mIsNexus) != (false))
                {
                    pTVar11 = TableManager.Instance;
                    OVar4 = IKCKKINPFMC.mNexusStatLevel_Attack;
                    var bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = OVar4;
                    iVar6 = pTVar11.GetNexusAttack(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, iVar6);
                    pUVar10.text = pSVar12;
                    pTVar11 = TableManager.Instance;
                    bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = IKCKKINPFMC.mNexusStatLevel_Defense;
                    iVar6 = pTVar11.GetNexusDefense(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, iVar6);
                    this_01.text = pSVar12;
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, 0);
                    this_02.text = pSVar12;
                    pTVar11 = TableManager.Instance;
                    bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = IKCKKINPFMC.mNexusStatLevel_HP;
                    iVar6 = pTVar11.GetNexusHP(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, iVar6);
                    this_03.text = pSVar12;
                    return;
                }
                iVar6 = IKCKKINPFMC.mLevel;
                iVar7 = IKCKKINPFMC.mEnchantLevel;
                iVar1 = HPFPEOIINDC.mID;
                bVar3 = HPFPEOIINDC.mCharacterStatType;
                var auStack_1d8 = IKCKKINPFMC;
                var uStack_200 = auStack_1d8.mEquipmentCostume;
                iVar2 = IKCKKINPFMC.mUltimate_Transcendence_Level;
                var auStack_330 = uStack_200;
                auStack_2a0 = UtilityClass.GetStat_Total(iVar1, iVar6, iVar7, this_00, bVar3, 0, auStack_330, iVar2);
                iVar6 = auStack_2a0.mAttackValue;
                iVar7 = IKCKKINPFMC.mAddEquipmentStat_Attack;
                pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, (iVar7) + (iVar6));
                pUVar10.text = pSVar12;
            }
            iVar6 = auStack_2a0.mDefenseValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_Defense;
            pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, (iVar7) + (iVar6));
            this_01.text = pSVar12;
            iVar6 = auStack_2a0.mCoopAttackValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_CoopAttack;
            pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, (iVar7) + (iVar6));
            this_02.text = pSVar12;
            iVar6 = auStack_2a0.mHPValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_HP;
            LNENGBAHBKI = (iVar7) + (iVar6);
        }
        else
        {
            if (GVar5 != ESTAGE_TYPE.GUILD_WAR_BOSS && GVar5 != ESTAGE_TYPE.WORLD_BOSS && GVar5 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                if ((IKCKKINPFMC.mIsNexus) != (false))
                {
                    pTVar11 = TableManager.Instance;
                    OVar4 = IKCKKINPFMC.mNexusStatLevel_Attack;
                    var bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = OVar4;
                    iVar6 = pTVar11.GetNexusAttack(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, iVar6);
                    pUVar10.text = pSVar12;
                    pTVar11 = TableManager.Instance;
                    bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = IKCKKINPFMC.mNexusStatLevel_Defense;
                    iVar6 = pTVar11.GetNexusDefense(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, iVar6);
                    this_01.text = pSVar12;
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, 0);
                    this_02.text = pSVar12;
                    pTVar11 = TableManager.Instance;
                    bVar3_00 = HPFPEOIINDC.mGrade;
                    iVar6 = IKCKKINPFMC.mNexusStatLevel_HP;
                    iVar6 = pTVar11.GetNexusHP(bVar3_00, iVar6);
                    pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, iVar6);
                    this_03.text = pSVar12;
                    return;
                }
            }
            iVar6 = IKCKKINPFMC.mLevel;
            iVar7 = IKCKKINPFMC.mEnchantLevel;
            iVar1 = HPFPEOIINDC.mID;
            bVar3 = HPFPEOIINDC.mCharacterStatType;
            var auStack_1d8 = IKCKKINPFMC;
            var uStack_200 = auStack_1d8.mEquipmentCostume;
            iVar2 = IKCKKINPFMC.mUltimate_Transcendence_Level;
            var auStack_300 = uStack_200;
            auStack_2a0 = UtilityClass.GetStat_Total(iVar1, iVar6, iVar7, this_00, bVar3, 0, auStack_300, iVar2);
            iVar6 = auStack_2a0.mAttackValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_Attack;
            pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, (iVar7) + (iVar6));
            pUVar10.text = pSVar12;
            iVar6 = auStack_2a0.mDefenseValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_Defense;
            pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, (iVar7) + (iVar6));
            this_01.text = pSVar12;
            iVar6 = auStack_2a0.mCoopAttackValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_CoopAttack;
            pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, (iVar7) + (iVar6));
            this_02.text = pSVar12;
            if ((HPFPEOIINDC.mCharacterTypeEnum) == ECHARACTER_TYPE.BOSS)
            {
                pSVar12 = "????";
                this_03.text = pSVar12;
                return;
            }
            iVar6 = auStack_2a0.mHPValue;
            iVar7 = IKCKKINPFMC.mAddEquipmentStat_HP;
            LNENGBAHBKI = (iVar7) + (iVar6);
        }
        pSVar12 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, LNENGBAHBKI);
        this_03.text = pSVar12;
        return;
    }

    public void SetNormalSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool MPMDDIDBIDG)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int ABHFMFJJJKM;
        TableManager this_01;
        GameObject pGVar5;
        int iVar6;
        int index;
        UI_Char_InfoSkill pUVar8;

        iVar3 = Inlined.FUN_01a258dc(HPFPEOIINDC);
        var iVar7 = GDOBMJEAJEM.Length;
        iVar6 = iVar7;
        iVar1 = iVar6;
        if ((iVar3) <= (iVar6))
        {
            iVar1 = iVar3;
        }
        if ((0) < (iVar6))
        {
            index = 0;
            do
            {
                if ((index) < (iVar1))
                {
                    this_01 = TableManager.Instance;
                    iVar3 = Inlined.FUN_01a259a0(HPFPEOIINDC, index, out _);
                    var auStack_2b0 = this_01.GetSkillTable(iVar3);
                    bVar2 = auStack_2b0.mIsHideSkill;
                    var uStack_70 = auStack_2b0;
                    pUVar8 = GDOBMJEAJEM[index];
                    if ((bVar2) != (false))
                    {
                        pGVar5 = pUVar8.gameObject;
                        pGVar5.SetActive(false);
                        iVar7 = GDOBMJEAJEM.Length;
                        index = (index) + (1);
                        continue;
                    }
                    var uStack_d8 = uStack_70;
                    ABHFMFJJJKM = IKCKKINPFMC.mNormalSkillLevelList[index];
                    var auStack_2b0_00 = IKCKKINPFMC;
                    var uStack_2e0 = auStack_2b0_00.mEquipmentCostume;
                    var auStack_348 = uStack_d8;
                    var auStack_370 = uStack_2e0;
                    pUVar8.SetData(auStack_348, ABHFMFJJJKM, this.ShowSkillInfo, MPMDDIDBIDG, auStack_370, false);
                    pUVar8 = GDOBMJEAJEM[index];
                    pGVar5 = pUVar8.gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                }
                else
                {
                    pUVar8 = GDOBMJEAJEM[index];
                    pGVar5 = pUVar8.gameObject;
                    pGVar5.SetActive(false);
                }
                iVar7 = GDOBMJEAJEM.Length;
                index = (index) + (1);
            } while ((index) < (iVar7));
        }
        return;
    }

    public void SetChainSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, CharacterTableStr HPFPEOIINDC, CharacterPlacementTableStr IKCKKINPFMC, bool MPMDDIDBIDG)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        TableManager this_00;
        GameObject pGVar5;
        bool bVar6;
        int uVar7;
        UI_Char_InfoSkill pUVar8;

        uVar7 = 0;
        while (true)
        {
            uVar1 = GDOBMJEAJEM.Length;
            if ((uVar1) <= (uVar7))
            {
                break;
            }
            pGVar5 = GDOBMJEAJEM[uVar7].gameObject;
            pGVar5.SetActive(false);
            uVar7 = (uVar7) + (1);
        }
        if ((0) < (uVar1))
        {
            uVar7 = 0;
            do
            {
                var aGStack_360 = HPFPEOIINDC;
                var GStack_180 = aGStack_360;
                iVar2 = UIUtilityClass.GetChainSkillId(GStack_180, uVar7);
                if ((iVar2) == (0))
                {
                    pGVar5 = GDOBMJEAJEM[uVar7].gameObject;
                    bVar6 = false;
                }
                else
                {
                    this_00 = TableManager.Instance;
                    var auStack_c8 = this_00.GetSkillTable(iVar2);
                    if ((IKCKKINPFMC.mChainSkillLevelList) == (null))
                    {
                    LAB_01be5380:
                        bVar6 = false;
                        iVar2 = 0;
                    }
                    else
                    {
                        iVar2 = IKCKKINPFMC.mChainSkillLevelList.Count;
                        if ((iVar2) <= (uVar7))
                        {
                            bVar6 = false;
                            iVar2 = 0;
                        }
                        else
                        {
                            iVar2 = IKCKKINPFMC.mChainSkillLevelList[uVar7];
                            if ((iVar2) == (0))
                            {
                                iVar2 = 1;
                            }
                            iVar3 = IKCKKINPFMC.mChainSkillLevelList[uVar7];
                            bVar6 = (0) < (iVar3);
                        }
                    }
                    pUVar8 = GDOBMJEAJEM[uVar7];
                    var auStack_1e8 = auStack_c8;
                    var uStack_390 = IKCKKINPFMC.mEquipmentCostume;
                    var GStack_3f8 = auStack_1e8;
                    var auStack_420 = uStack_390;
                    pUVar8.SetData(GStack_3f8, iVar2, this.ShowSkillInfo, MPMDDIDBIDG, auStack_420, !bVar6);
                    pUVar8 = GDOBMJEAJEM[uVar7];
                    pGVar5 = pUVar8.gameObject;
                    bVar6 = true;
                }
                pGVar5.SetActive(bVar6);
                uVar7 = (uVar7) + (1);
            } while ((uVar7) < (GDOBMJEAJEM.Length));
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
        TableManager this_01;
        UI_Char_InfoSkill this_03;
        Transform this_04;
        UI_Char_InfoSkill y;
        UI_Popup_EnemyInfo pUVar7;
        Vector3 value;
        SkillTableStr GStack_2b0;
        CharacterTableStr GStack_248;
        SkillTableStr GStack_190;
        CharacterTableStr GStack_128;

        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Char_InfoSkill OGABLPCPKMI = null;
        CharacterTableStr ALKKDFDMEJB = new();

        while (true)
        {
            pUVar7 = this;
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
                OGABLPCPKMI = null;
                this_01 = TableManager.Instance;
                GStack_128 = this_01.GetCharacterTable(pUVar7.FNEDCPPCJAL.mCharacterTableID);
                ALKKDFDMEJB = GStack_128;
            }
            var this_02 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_03 = this_02.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_03 != null;
            if (bVar3)
            {
                y = OGABLPCPKMI;
                bVar3 = this_03 != y;
                if (bVar3)
                {
                    pUVar4 = IOMKFNNJCEB;
                    GStack_128 = ALKKDFDMEJB;
                    sVar2 = ALKKDFDMEJB.mAttackRangeTableID;
                    GStack_190 = this_03.mTableSkill;
                    ABHFMFJJJKM = this_03.mSkillLevel;
                    GStack_248 = GStack_128;
                    GStack_2b0 = GStack_190;
                    pUVar4.SetData_1(GStack_248, sVar2, GStack_2b0, ABHFMFJJJKM);
                    this_04 = IOMKFNNJCEB.transform;
                    value = pUVar7.CJLBMPLCAEL.position;
                    this_04.position = value;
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