using System;
using static GameDefine;
using UnityEngine;

public class BattlePawnStatus
{
    private BattlePawn PODKGCPKEGF;
    private GameDefine.BattlePawnStatStr IPHAGELHNPP;
    private GameDefine.BattlePawnStatStr BFIPKDKNEIG;
    private GameDefine.BattlePawnStatStr GJDOHNNONPF;
    private GameDefine.BattlePawnStatStr BCAOGJKMNLG;
    private GameDefine.BattlePawnStatStr INDHPIMNILD;
    private GameDefine.BattlePawnStatStr HNIAMKDCLGB;
    private GameDefine.BattlePawnStatStr OENNBMCKICL;

    public BattlePawnStatus(ref GameDefine.JoinBattleCharacterStr KGDENFNJNOO, ref GameDefine.BattlePawnStatStr MEENPNKFCJG, BattlePawn KJJMCBFNOAG, ref GameDefine.ObjectBuffInfoStr EMIPIOCDLDA, ref GameDefine.ObjectBuffInfoStr FDPMMOGAEEH)
    {
        int iVar3;
        int iVar1;
        int iVar2;
        int iVar11;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;

        PODKGCPKEGF = KJJMCBFNOAG;
        IPHAGELHNPP = BattlePawnStatStr.New();
        BFIPKDKNEIG = BattlePawnStatStr.New();
        GJDOHNNONPF = BattlePawnStatStr.New();

        // TODO: do the 3 others get the costume, equip, etc stats? probably.
        var GStack_110 = KGDENFNJNOO.mNormalStat;
        IPHAGELHNPP.Copy(GStack_110);

        BCAOGJKMNLG = BattlePawnStatStr.New();
        var stack210 = BattleRule.Instance.GetAddStatByObjectBuff(ref FDPMMOGAEEH, KJJMCBFNOAG, ref KGDENFNJNOO);
        // unaff_x25 = stack210;

        INDHPIMNILD = BattlePawnStatStr.New();
        var stack170 = BattleRule.Instance.GetAddStatByObjectBuff(ref EMIPIOCDLDA, KJJMCBFNOAG, ref KGDENFNJNOO);
        INDHPIMNILD = stack170;

        var stackd0 = GetAddStatByStageSkill(KJJMCBFNOAG);
        HNIAMKDCLGB = stackd0;

        OENNBMCKICL = BattlePawnStatStr.New();
        if (KJJMCBFNOAG != null)
        {
            var this_01 = TableManager.Instance;
            var this_00 = TableManager.Instance;
            var GStack_1b8 = this_00.GetCharacterTable(KJJMCBFNOAG.GetCharacterTableID());
            iVar1 = this_01.GetCollectEffectAddStatPercent(GStack_1b8.mCharacterStatType, KGDENFNJNOO.mCollectionEffectApplyStatTypeEnum, KGDENFNJNOO.mCollectionEffectApplyCount);
            switch (KGDENFNJNOO.mCollectionEffectApplyStatTypeEnum)
            {
                case GameDefine.ECHARACTER_STAT_TYPE.HP:
                    OENNBMCKICL.mHPValue = iVar1;
                    break;
                case GameDefine.ECHARACTER_STAT_TYPE.ATTACK:
                    OENNBMCKICL.mAttackValue = iVar1;
                    break;
                case GameDefine.ECHARACTER_STAT_TYPE.DEFENSE:
                    OENNBMCKICL.mDefenseValue = iVar1;
                    break;
                case GameDefine.ECHARACTER_STAT_TYPE.SUPPORT:
                    OENNBMCKICL.mCoopAttackValue = iVar1;
                    break;
            }

            iVar3 = IPHAGELHNPP.mAttackValue;
            iVar1 = KGDENFNJNOO.mEquipStat.mAttackValue;
            iVar2 = KGDENFNJNOO.mSetStat.mAttackValue;
            iVar11 = KGDENFNJNOO.mCostumeStat.mAttackValue;
            iVar4 = IPHAGELHNPP.mAttackValue;
            iVar5 = MEENPNKFCJG.mAttackValue;
            iVar6 = Mathf.FloorToInt(10.0f);
            iVar4 = Mathf.FloorToInt((iVar5 * iVar4 * iVar6) * 0.001f);
            iVar5 = IPHAGELHNPP.mAttackValue;
            iVar6 = HNIAMKDCLGB.mAttackValue;
            iVar7 = Mathf.FloorToInt(10.0f);
            iVar5 = Mathf.FloorToInt((iVar6 * iVar5 * iVar7) * 0.001f);
            iVar6 = IPHAGELHNPP.mAttackValue;
            iVar7 = BCAOGJKMNLG.mAttackValue;
            iVar8 = Mathf.FloorToInt(10.0f);
            iVar6 = Mathf.FloorToInt((iVar7 * iVar6 * iVar8) * 0.001f);
            iVar7 = IPHAGELHNPP.mAttackValue;
            iVar8 = INDHPIMNILD.mAttackValue;
            iVar9 = Mathf.FloorToInt(10.0f);
            iVar7 = Mathf.FloorToInt((iVar8 * iVar7 * iVar9) * 0.001f);
            iVar8 = IPHAGELHNPP.mAttackValue;
            iVar9 = OENNBMCKICL.mAttackValue;
            iVar10 = Mathf.FloorToInt(10.0f);
            iVar8 = Mathf.FloorToInt((iVar9 * iVar8 * iVar10) * 0.001f);
            SetAttackValue_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8);
            GJDOHNNONPF.mAttackValue = BFIPKDKNEIG.mAttackValue;

            iVar3 = IPHAGELHNPP.mHPValue;
            iVar1 = KGDENFNJNOO.mEquipStat.mHPValue;
            iVar2 = KGDENFNJNOO.mSetStat.mHPValue;
            iVar11 = KGDENFNJNOO.mCostumeStat.mHPValue;
            iVar4 = IPHAGELHNPP.mHPValue;
            iVar5 = MEENPNKFCJG.mHPValue;
            iVar6 = Mathf.FloorToInt(10.0f);
            iVar4 = Mathf.FloorToInt((iVar5 * iVar4 * iVar6) * 0.001f);
            iVar5 = IPHAGELHNPP.mHPValue;
            iVar6 = HNIAMKDCLGB.mHPValue;
            iVar7 = Mathf.FloorToInt(10.0f);
            iVar5 = Mathf.FloorToInt((iVar6 * iVar5 * iVar7) * 0.001f);
            iVar6 = IPHAGELHNPP.mHPValue;
            iVar7 = BCAOGJKMNLG.mHPValue;
            iVar8 = Mathf.FloorToInt(10.0f);
            iVar6 = Mathf.FloorToInt((iVar7 * iVar6 * iVar8) * 0.001f);
            iVar7 = IPHAGELHNPP.mHPValue;
            iVar8 = INDHPIMNILD.mHPValue;
            iVar9 = Mathf.FloorToInt(10.0f);
            iVar7 = Mathf.FloorToInt((iVar8 * iVar7 * iVar9) * 0.001f);
            iVar8 = IPHAGELHNPP.mHPValue;
            iVar9 = OENNBMCKICL.mHPValue;
            iVar10 = Mathf.FloorToInt(10.0f);
            iVar8 = Mathf.FloorToInt((iVar9 * iVar8 * iVar10) * 0.001f);
            SetHPValue_Table(iVar1 + iVar3 + iVar2 + iVar11 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8);
            SetHPValue_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8);
            GJDOHNNONPF.mHPValue = BFIPKDKNEIG.mHPValue;

            iVar3 = IPHAGELHNPP.mDefenseValue;
            iVar1 = KGDENFNJNOO.mEquipStat.mDefenseValue;
            iVar2 = KGDENFNJNOO.mSetStat.mDefenseValue;
            iVar11 = KGDENFNJNOO.mCostumeStat.mDefenseValue;
            iVar4 = IPHAGELHNPP.mDefenseValue;
            iVar5 = MEENPNKFCJG.mDefenseValue;
            iVar6 = Mathf.FloorToInt(10.0f);
            iVar4 = Mathf.FloorToInt((iVar5 * iVar4 * iVar6) * 0.001f);
            iVar5 = IPHAGELHNPP.mDefenseValue;
            iVar6 = HNIAMKDCLGB.mDefenseValue;
            iVar7 = Mathf.FloorToInt(10.0f);
            iVar5 = Mathf.FloorToInt((iVar6 * iVar5 * iVar7) * 0.001f);
            iVar6 = IPHAGELHNPP.mDefenseValue;
            iVar7 = BCAOGJKMNLG.mDefenseValue;
            iVar8 = Mathf.FloorToInt(10.0f);
            iVar6 = Mathf.FloorToInt((iVar7 * iVar6 * iVar8) * 0.001f);
            iVar7 = IPHAGELHNPP.mDefenseValue;
            iVar8 = INDHPIMNILD.mDefenseValue;
            iVar9 = Mathf.FloorToInt(10.0f);
            iVar7 = Mathf.FloorToInt((iVar8 * iVar7 * iVar9) * 0.001f);
            iVar8 = IPHAGELHNPP.mDefenseValue;
            iVar9 = OENNBMCKICL.mDefenseValue;
            iVar10 = Mathf.FloorToInt(10.0f);
            iVar8 = Mathf.FloorToInt((iVar9 * iVar8 * iVar10) * 0.001f);
            SetDefenseValue_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8);
            GJDOHNNONPF.mDefenseValue = BFIPKDKNEIG.mDefenseValue;

            iVar3 = IPHAGELHNPP.mCoopAttackValue;
            iVar1 = KGDENFNJNOO.mEquipStat.mCoopAttackValue;
            iVar2 = KGDENFNJNOO.mSetStat.mCoopAttackValue;
            iVar11 = KGDENFNJNOO.mCostumeStat.mCoopAttackValue;
            iVar4 = IPHAGELHNPP.mCoopAttackValue;
            iVar5 = MEENPNKFCJG.mCoopAttackValue;
            iVar6 = Mathf.FloorToInt(10.0f);
            iVar4 = Mathf.FloorToInt((iVar5 * iVar4 * iVar6) * 0.001f);
            iVar5 = IPHAGELHNPP.mCoopAttackValue;
            iVar6 = HNIAMKDCLGB.mCoopAttackValue;
            iVar7 = Mathf.FloorToInt(10.0f);
            iVar5 = Mathf.FloorToInt((iVar6 * iVar5 * iVar7) * 0.001f);
            iVar6 = IPHAGELHNPP.mCoopAttackValue;
            iVar7 = BCAOGJKMNLG.mCoopAttackValue;
            iVar8 = Mathf.FloorToInt(10.0f);
            iVar6 = Mathf.FloorToInt((iVar7 * iVar6 * iVar8) * 0.001f);
            iVar7 = IPHAGELHNPP.mCoopAttackValue;
            iVar8 = INDHPIMNILD.mCoopAttackValue;
            iVar9 = Mathf.FloorToInt(10.0f);
            iVar7 = Mathf.FloorToInt((iVar8 * iVar7 * iVar9) * 0.001f);
            iVar8 = IPHAGELHNPP.mCoopAttackValue;
            iVar9 = OENNBMCKICL.mCoopAttackValue;
            iVar10 = Mathf.FloorToInt(10.0f);
            iVar8 = Mathf.FloorToInt((iVar9 * iVar8 * iVar10) * 0.001f);
            SetCoopAttackValue_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4 + iVar5 + iVar6 + iVar7 + iVar8);
            GJDOHNNONPF.mCoopAttackValue = BFIPKDKNEIG.mCoopAttackValue;

            iVar3 = IPHAGELHNPP.mCriticalRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mCriticalRate;
            iVar2 = KGDENFNJNOO.mSetStat.mCriticalRate;
            iVar11 = MEENPNKFCJG.mCriticalRate;
            iVar4 = HNIAMKDCLGB.mCriticalRate;
            SetCriticalRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mCriticalRate = BFIPKDKNEIG.mCriticalRate;

            iVar3 = IPHAGELHNPP.mCriticalDamageRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mCriticalDamageRate;
            iVar2 = KGDENFNJNOO.mSetStat.mCriticalDamageRate;
            iVar11 = MEENPNKFCJG.mCriticalDamageRate;
            iVar4 = HNIAMKDCLGB.mCriticalDamageRate;
            SetCriticalDamageRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mCriticalDamageRate = BFIPKDKNEIG.mCriticalDamageRate;

            iVar3 = IPHAGELHNPP.mCriticalDefenseRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mCriticalDefenseRate;
            iVar2 = KGDENFNJNOO.mSetStat.mCriticalDefenseRate;
            iVar11 = MEENPNKFCJG.mCriticalDefenseRate;
            iVar4 = HNIAMKDCLGB.mCriticalDefenseRate;
            SetCriticalDefenseRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mCriticalDefenseRate = BFIPKDKNEIG.mCriticalDefenseRate;

            iVar3 = IPHAGELHNPP.mCriticalDamageDecreaseRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mCriticalDamageDecreaseRate;
            iVar2 = KGDENFNJNOO.mSetStat.mCriticalDamageDecreaseRate;
            iVar11 = MEENPNKFCJG.mCriticalDamageDecreaseRate;
            iVar4 = HNIAMKDCLGB.mCriticalDamageDecreaseRate;
            SetCriticalDamageDecreaseRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mCriticalDamageDecreaseRate = BFIPKDKNEIG.mCriticalDamageDecreaseRate;

            iVar3 = IPHAGELHNPP.mSpellHitRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mSpellHitRate;
            iVar2 = KGDENFNJNOO.mSetStat.mSpellHitRate;
            iVar11 = MEENPNKFCJG.mSpellHitRate;
            iVar4 = HNIAMKDCLGB.mSpellHitRate;
            SetSpellHitRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mSpellHitRate = BFIPKDKNEIG.mSpellHitRate;

            iVar3 = IPHAGELHNPP.mSpellResistanceRate;
            iVar1 = KGDENFNJNOO.mEquipStat.mSpellResistanceRate;
            iVar2 = KGDENFNJNOO.mSetStat.mSpellResistanceRate;
            iVar11 = MEENPNKFCJG.mSpellResistanceRate;
            iVar4 = HNIAMKDCLGB.mSpellResistanceRate;
            SetSpellResistanceRate_Origin(iVar1 + iVar3 + iVar2 + iVar11 + iVar4);
            GJDOHNNONPF.mSpellResistanceRate = BFIPKDKNEIG.mSpellResistanceRate;
        }
    }

    public BattlePawnStatStr GetAddStatByStageSkill(BattlePawn KJJMCBFNOAG)
    {
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar1;
        int iVar2;
        ECHAR_ATTACK_RANGE_TYPE JLBKIKHJLDE;
        GameInfo pGVar3;
        TableManager pTVar4;
        SkillTableStr GStack_250;
        StageStr GStack_1e8;
        BattlePawnStatStr auStack_f0 = BattlePawnStatStr.New();

        pGVar3 = GameInfo.Instance;
        GStack_1e8 = pGVar3.CurrentStage;
        if ((0) < (GStack_1e8.mStageSkillTableID))
        {
            pTVar4 = TableManager.Instance;
            pGVar3 = GameInfo.Instance;
            GStack_1e8 = pGVar3.CurrentStage;
            GStack_250 = pTVar4.GetSkillTable(GStack_1e8.mStageSkillTableID);
            pTVar4 = TableManager.Instance;
            var auStack_2f0 = pTVar4.GetSkillTableLevelData(GStack_250.mTableID, 1);
            OICJEJNOPHB = KJJMCBFNOAG.GetPartyType();
            GVar1 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, OICJEJNOPHB);
            iVar2 = Mathf.FloorToInt(((int)auStack_2f0.mTargetTypeEnum) * (0.001f));
            if (((GVar1 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND)) && ((iVar2) == (1))) || ((GVar1 == (GameDefine.EFRIEND_FOE_TYPE.FOE)) && ((iVar2) == (2))))
            {
                JLBKIKHJLDE = KJJMCBFNOAG.GetAttackRangeTypeEnum();
                pGVar3 = GameInfo.Instance;
                GStack_1e8 = pGVar3.CurrentStage;
                auStack_f0 = BattleUtility.GetAddStatByLeaderSkill(JLBKIKHJLDE, 0, GStack_1e8.mStageSkillTableID, 1);
            }
        }
        return auStack_f0;
    }


    public int GetHPValue_Current() => GJDOHNNONPF.mHPValue;

    public int GetHPValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mHPValue;
        iVar1 = value;
        return iVar1;
    }

    public void CopyStatusByRate(BattlePawnStatus NMEMAMKOHOK, int JAJNOPCBFDC, bool ODDAFOIAPCC)
    {
        BattlePawnStatStr pGVar1;
        BattlePawnStatStr pGVar2;
        int iVar3;
        int iVar4;
        ObscuredInt OVar5;

        if ((NMEMAMKOHOK) != (null))
        {
            pGVar1 = this.IPHAGELHNPP;
            this.IPHAGELHNPP = NMEMAMKOHOK.IPHAGELHNPP;
            pGVar2 = this.BFIPKDKNEIG;
            this.BFIPKDKNEIG = NMEMAMKOHOK.BFIPKDKNEIG;
            this.GJDOHNNONPF = NMEMAMKOHOK.GJDOHNNONPF;
            OVar5 = pGVar1.mAttackValue;
            iVar3 = OVar5;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            pGVar1.mAttackValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mDefenseValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mDefenseValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mHPValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mHPValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mCoopAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCoopAttackValue = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDamageRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDamageRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDefenseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDefenseRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mCriticalDamageDecreaseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mCriticalDamageDecreaseRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mSpellHitRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mSpellHitRate = OVar5;
            iVar3 = this.IPHAGELHNPP.mSpellResistanceRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.IPHAGELHNPP.mSpellResistanceRate = OVar5;
            iVar3 = pGVar2.mAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            pGVar2.mAttackValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mDefenseValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mDefenseValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mHPValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mHPValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCoopAttackValue;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCoopAttackValue = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDamageRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDamageRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDefenseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDefenseRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mCriticalDamageDecreaseRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mCriticalDamageDecreaseRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mSpellHitRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mSpellHitRate = OVar5;
            iVar3 = this.BFIPKDKNEIG.mSpellResistanceRate;
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
            OVar5 = iVar3;
            this.BFIPKDKNEIG.mSpellResistanceRate = OVar5;
            if (ODDAFOIAPCC)
            {
                this.GJDOHNNONPF = pGVar2;
            }
            else
            {
                OVar5 = this.GJDOHNNONPF.mAttackValue;
                iVar3 = OVar5;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mAttackValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mDefenseValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mDefenseValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mHPValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mHPValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mCoopAttackValue;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCoopAttackValue = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDamageRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDamageRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDefenseRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDefenseRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mCriticalDamageDecreaseRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mCriticalDamageDecreaseRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mSpellHitRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mSpellHitRate = OVar5;
                iVar3 = this.GJDOHNNONPF.mSpellResistanceRate;
                iVar4 = Mathf.FloorToInt(10.0f);
                iVar3 = Mathf.FloorToInt(((iVar3) * ((JAJNOPCBFDC) * (iVar4))) * (0.001f));
                OVar5 = iVar3;
                this.GJDOHNNONPF.mSpellResistanceRate = OVar5;
            }
            return;
        }
    }

    public void SetHPValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int iVar2;
        int LNENGBAHBKI;
        int iVar3;
        GameInfo this_00;
        UI_Battle this_01;
        ObscuredInt OVar4;

        OVar4 = this.GJDOHNNONPF.mHPValue;
        LNENGBAHBKI = Math.Max(LEAMPJFHAOA, 0);
        if (9999998 < (LNENGBAHBKI))
        {
            LNENGBAHBKI = 9999999;
        }
        iVar2 = (OVar4);
        if (((LNENGBAHBKI) == (0)) && ((0) < (iVar2)))
        {
            this.PODKGCPKEGF.SetDieThisTurn(true);
        }
        OVar4 = this.BFIPKDKNEIG.mHPValue;
        iVar2 = (OVar4);
        if ((iVar2) < (LNENGBAHBKI))
        {
            OVar4 = this.BFIPKDKNEIG.mHPValue;
            LNENGBAHBKI = (OVar4);
        }
        this.PODKGCPKEGF.CheckHPSharePawn(LNENGBAHBKI);
        OVar4 = (LNENGBAHBKI);
        this.GJDOHNNONPF.mHPValue = OVar4;
        iVar2 = (OVar4);
        iVar3 = (this.BFIPKDKNEIG.mHPValue);
        if ((iVar2) == (iVar3))
        {
            this.PODKGCPKEGF.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.CHARACTER_FULL_HP);
        }
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (!(bVar1))
        {
            return;
        }
        this_01 = UI_Battle.Instance;
        this_01.ShowPortraits(true);
        return;
    }

    public int GetAttackValue_Current()
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        AppliedSpellStr GStack_1e8;

        bVar1 = this.PODKGCPKEGF.IsAppliedSpell(GameDefine.ESPELL_TYPE.FIXED_STAT_ATTACK, false);
        if (!(bVar1))
        {
            value = this.GJDOHNNONPF.mAttackValue;
            iVar2 = value;
            return iVar2;
        }
        GStack_1e8 = this.PODKGCPKEGF.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.FIXED_STAT_ATTACK);
        return GStack_1e8.mSpellInfo.mChangeValue01;
    }

    public int GetAttackValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCoopAttackValue_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCoopAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCoopAttackValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCoopAttackValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageDecreaseRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDamageDecreaseRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDamageRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDamageRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCriticalDamageRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalDefenseRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalDefenseRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mCriticalRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetCriticalRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mCriticalRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetDefenseValue_Current()
    {
        ObscuredInt value;
        bool bVar1;
        int iVar2;
        AppliedSpellStr GStack_1e8;

        bVar1 = this.PODKGCPKEGF.IsAppliedSpell(GameDefine.ESPELL_TYPE.FIXED_STAT_DEFENSE, false);
        if (!(bVar1))
        {
            value = this.GJDOHNNONPF.mDefenseValue;
            iVar2 = (value);
            return iVar2;
        }
        GStack_1e8 = this.PODKGCPKEGF.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.FIXED_STAT_DEFENSE);
        return GStack_1e8.mSpellInfo.mChangeValue01;
    }

    public int GetDefenseValue_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mDefenseValue;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellHitRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mSpellHitRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellHitRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mSpellHitRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellResistanceRate_Current()
    {
        ObscuredInt value;
        int iVar1;

        value = this.GJDOHNNONPF.mSpellResistanceRate;
        iVar1 = (value);
        return iVar1;
    }

    public int GetSpellResistanceRate_Origin()
    {
        ObscuredInt value;
        int iVar1;

        value = this.BFIPKDKNEIG.mSpellResistanceRate;
        iVar1 = (value);
        return iVar1;
    }

    public void SetAttackValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int value;
        BattlePawn x;
        ObscuredInt OVar2;

        x = this.PODKGCPKEGF;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsMutation();
            if ((0) >= (LEAMPJFHAOA) && bVar1)
            {
                value = 1;
            }
        }
        OVar2 = (value);
        this.GJDOHNNONPF.mAttackValue = OVar2;
        return;
    }

    public void SetCoopAttackValue_Current(int LEAMPJFHAOA)
    {
        bool bVar1;
        int value;
        BattlePawn x;
        ObscuredInt OVar2;
        x = this.PODKGCPKEGF;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        bVar1 = x != null;
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsMutation();
            if ((0) >= (LEAMPJFHAOA) && bVar1)
            {
                value = 1;
            }
        }
        OVar2 = (value);
        this.GJDOHNNONPF.mCoopAttackValue = OVar2;
        return;
    }

    public void SetCriticalDamageDecreaseRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalDamageDecreaseRate = OVar1;
        return;
    }

    public void SetCriticalDamageRate_Current(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = UtilityClass.CheckMinMax_CriticalDamageRate(LEAMPJFHAOA);
        OVar1 = (value);
        this.GJDOHNNONPF.mCriticalDamageRate = OVar1;
        return;
    }

    public void SetCriticalDefenseRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalDefenseRate = OVar1;
        return;
    }

    public void SetCriticalRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mCriticalRate = OVar1;
        return;
    }

    public void SetDefenseValue_Current(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = (value);
        this.GJDOHNNONPF.mDefenseValue = OVar1;
        return;
    }

    public void SetHPValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = (value);
        this.BFIPKDKNEIG.mHPValue = OVar1;
        return;
    }

    public void SetHPValue_Table(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;
        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = (value);
        this.IPHAGELHNPP.mHPValue = OVar1;
        return;
    }

    public void SetHPValue_Zero()
    {
        ObscuredInt OVar1;

        OVar1 = (0);
        this.GJDOHNNONPF.mHPValue = OVar1;
        return;
    }

    public void SetSpellHitRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mSpellHitRate = OVar1;
        return;
    }

    public void SetSpellResistanceRate_Current(int LEAMPJFHAOA)
    {
        ObscuredInt OVar1;
        OVar1 = (LEAMPJFHAOA);
        this.GJDOHNNONPF.mSpellResistanceRate = OVar1;
        return;
    }

    public void ResetWaveBattlePawnStatus(int BPFACAFDGBG, ref WaveTableStr LFFIFAEIBNB, ref int ABHFMFJJJKM)
    {
        int a;
        int iVar1;
        WaveManager this_00;
        TableManager pTVar2;
        int iVar3;
        BattlePawnStatStr GStack_2f8;
        CharacterTableStr GStack_258;
        BattlePawnStatStr local_1a0;
        BattlePawnStatStr GStack_100;

        GStack_100 = new();
        local_1a0 = new();
        this_00 = WaveManager.Instance;
        iVar1 = this_00.GetCurrentRepeatWaveCount();
        ABHFMFJJJKM = (ABHFMFJJJKM) + ((LFFIFAEIBNB.mLevelUp) * (iVar1));
        pTVar2 = TableManager.Instance;
        GStack_258 = pTVar2.GetCharacterTable(BPFACAFDGBG);
        a = ABHFMFJJJKM;
        iVar3 = (a) - (GStack_258.mMaxLevel);
        iVar1 = Mathf.Min(a, GStack_258.mMaxLevel);
        ABHFMFJJJKM = iVar1;
        pTVar2 = TableManager.Instance;
        GStack_2f8 = pTVar2.GetCharStat(BPFACAFDGBG, ABHFMFJJJKM, 0);
        GStack_100 = GStack_2f8;
        this.CopyStatusStr(ref GStack_100);
        if ((0) < (iVar3))
        {
            local_1a0 = BattlePawnStatStr.New();
            iVar1 = LFFIFAEIBNB.mStatUpAttack;
            local_1a0.mAttackValue = (iVar1);
            local_1a0.mDefenseValue = (LFFIFAEIBNB.mStatUpDefense);
            local_1a0.mHPValue = (LFFIFAEIBNB.mStatUpHp);
            local_1a0.mCoopAttackValue = (LFFIFAEIBNB.mStatUpCoopAttack);
            // SOMETHING is wrong here, but i don't know what.
            // the `ref` copies the data into `GStack_100`, but it never gets put
            // anywhere else. maybe il2cpp is doing something funky with
            // the `CopyStatusStr` above?
            do
            {
                this.PlusStat(ref GStack_100, ref local_1a0);
                iVar3 = (iVar3) + (-(1));
            } while ((iVar3) != (0));
        }
        return;
    }

    public void SetHPValue_Share(int LNENGBAHBKI)
    {
        int iVar1;
        int iVar2;
        ObscuredInt OVar3;
        OVar3 = this.GJDOHNNONPF.mHPValue;
        iVar1 = (OVar3);
        if (((LNENGBAHBKI) == (0)) && ((0) < (iVar1)))
        {
            this.PODKGCPKEGF.SetDieThisTurn(true);
        }
        OVar3 = (LNENGBAHBKI);
        this.GJDOHNNONPF.mHPValue = OVar3;
        iVar1 = (OVar3);
        iVar2 = (this.BFIPKDKNEIG.mHPValue);
        if ((iVar1) == (iVar2))
        {
            this.PODKGCPKEGF.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.CHARACTER_FULL_HP);
            return;
        }
        return;
    }

    public void CopyStatusStr(ref BattlePawnStatStr JCKLJDNOLDB)
    {
        BattlePawnStatStr GStack_210;
        BattlePawnStatStr GStack_170;
        BattlePawnStatStr GStack_d0;

        GStack_d0 = JCKLJDNOLDB;
        this.IPHAGELHNPP.Copy(GStack_d0);
        GStack_170 = JCKLJDNOLDB;
        this.BFIPKDKNEIG.Copy(GStack_170);
        GStack_210 = JCKLJDNOLDB;
        this.GJDOHNNONPF.Copy(GStack_210);
        return;
    }

    public void PlusStat(ref BattlePawnStatStr MANPOHAALAB, ref BattlePawnStatStr HMEGEAHDNAE)
    {
        int uVar1;
        int uVar2;
        int iVar3;
        int iVar4;
        ObscuredInt OVar5;

        OVar5 = MANPOHAALAB.mAttackValue;
        iVar3 = OVar5;
        iVar4 = HMEGEAHDNAE.mAttackValue;
        uVar1 = (iVar4) + (iVar3);
        uVar2 = 9999999;
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mAttackValue = OVar5;
        iVar3 = MANPOHAALAB.mDefenseValue;
        iVar4 = HMEGEAHDNAE.mDefenseValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mDefenseValue = OVar5;
        iVar3 = MANPOHAALAB.mHPValue;
        iVar4 = HMEGEAHDNAE.mHPValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = uVar1;
        MANPOHAALAB.mHPValue = OVar5;
        iVar3 = MANPOHAALAB.mCoopAttackValue;
        iVar4 = HMEGEAHDNAE.mCoopAttackValue;
        uVar1 = (iVar4) + (iVar3);
        if ((0x98967e) < (uVar1))
        {
            uVar1 = uVar2;
        }
        OVar5 = (uVar1);
        MANPOHAALAB.mCoopAttackValue = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalRate);
        iVar4 = (HMEGEAHDNAE.mCriticalRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDamageRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDamageRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDamageRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDefenseRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDefenseRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDefenseRate = OVar5;
        iVar3 = (MANPOHAALAB.mCriticalDamageDecreaseRate);
        iVar4 = (HMEGEAHDNAE.mCriticalDamageDecreaseRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mCriticalDamageDecreaseRate = OVar5;
        iVar3 = (MANPOHAALAB.mSpellHitRate);
        iVar4 = (HMEGEAHDNAE.mSpellHitRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mSpellHitRate = OVar5;
        iVar3 = (MANPOHAALAB.mSpellResistanceRate);
        iVar4 = (HMEGEAHDNAE.mSpellResistanceRate);
        OVar5 = ((iVar4) + (iVar3));
        MANPOHAALAB.mSpellResistanceRate = OVar5;
        return;
    }

    public void CopyStatusForMutation(BattlePawnStatus NMEMAMKOHOK, bool IINFILAAHMA)
    {
        this.CopyStatusForMutation_New(NMEMAMKOHOK, IINFILAAHMA);
        return;
    }

    public void CopyStatusForMutation_New(BattlePawnStatus NMEMAMKOHOK, bool IINFILAAHMA)
    {
        int LEAMPJFHAOA;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager this_00;
        GameTableDataStr GVar8;

        if (IINFILAAHMA)
        {
            this.IPHAGELHNPP = NMEMAMKOHOK.IPHAGELHNPP;
            this.BFIPKDKNEIG = NMEMAMKOHOK.BFIPKDKNEIG;
            this.GJDOHNNONPF = this.BFIPKDKNEIG;
        }
        else
        {
            this.GJDOHNNONPF = this.BFIPKDKNEIG;
        }
        this.GJDOHNNONPF.mHPValue = NMEMAMKOHOK.GJDOHNNONPF.mHPValue;
        this_00 = TableManager.Instance;
        GVar8 = this_00.GetGameInfo(0x927c9, 0);
        if (IINFILAAHMA)
        {
            iVar3 = this.GetAttackValue_Origin();
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar5 = this.GetAttackValue_Current();
            iVar3 = Mathf.FloorToInt(((iVar3) * ((GVar8.mValue01) * (iVar4))) * (0.001f));
            LEAMPJFHAOA = (iVar5) - (iVar3);
            this.SetAttackValue_Current(LEAMPJFHAOA);
            iVar3 = this.GetCoopAttackValue_Origin();
            iVar4 = Mathf.FloorToInt(10.0f);
            iVar5 = this.GetCoopAttackValue_Current();
            iVar3 = Mathf.FloorToInt(((iVar3) * ((GVar8.mValue01) * (iVar4))) * (0.001f));
            this.SetCoopAttackValue_Current((iVar5) - (iVar3));
            this.SetAttackValue_Origin(LEAMPJFHAOA);
            this.SetCoopAttackValue_Origin((iVar5) - (iVar3));
            return;
        }
        return;
    }

    public void SetAttackValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mAttackValue = OVar1;
        return;
    }

    public void SetDefenseValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mDefenseValue = OVar1;
        return;
    }

    public void SetCoopAttackValue_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCoopAttackValue = OVar1;
        return;
    }

    public void SetCriticalRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCriticalRate = OVar1;
        return;
    }

    public void SetCriticalDefenseRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCriticalDefenseRate = OVar1;
        return;
    }

    public void SetCriticalDamageRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCriticalDamageRate = OVar1;
        return;
    }

    public void SetCriticalDamageDecreaseRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mCriticalDamageDecreaseRate = OVar1;
        return;
    }

    public void SetSpellHitRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mSpellHitRate = OVar1;
        return;
    }

    public void SetSpellResistanceRate_Origin(int LEAMPJFHAOA)
    {
        int value;
        ObscuredInt OVar1;

        value = LEAMPJFHAOA;
        if ((0x98967e) < (value))
        {
            value = 9999999;
        }
        OVar1 = value;
        this.BFIPKDKNEIG.mSpellResistanceRate = OVar1;
        return;
    }

    public void ApplyHPValue_Current(int BENGKCIABPI, bool DCDDGEIFDMO)
    {
        bool bVar1;
        int iVar2;
        GameDefine.EMultiHPType GVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int LAANBJJGDPH;
        int iVar7;
        TableManager pTVar8;
        object[] args;
        string message;
        int iVar12;
        int iVar15;
        BattlePawn pBVar16;
        BattlePawn ppBVar17;
        int local_64;
        int local_58;
        int local_54;

        if ((BENGKCIABPI) == (0))
        {
            return;
        }
        iVar2 = this.GetHPValue_Current();
        iVar15 = (iVar2) + (BENGKCIABPI);
        if (DCDDGEIFDMO)
        {
            this.SetHPValue_Current(iVar15);
            if ((this.PODKGCPKEGF) != (null))
            {
                this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                return;
            }
            return;
        }
        ppBVar17 = this.PODKGCPKEGF;
        GVar3 = ppBVar17.GetMultiHPType();
        if ((GVar3) != (GameDefine.EMultiHPType.INFINITE))
        {
            if ((GVar3) == (GameDefine.EMultiHPType.COUNT))
            {
                iVar2 = ppBVar17.GetMultiHPCount_Current();
                if (((iVar2) < (2)) && GetHPValue_Current() < 1)
                {
                    if ((this.PODKGCPKEGF) != (null))
                    {
                        this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                        return;
                    }
                    return;
                }
                if ((BENGKCIABPI) < (0))
                {
                    if ((iVar15) < (0))
                    {
                        iVar2 = ppBVar17.GetMultiHPCount_Current();
                        if ((1) < (iVar2))
                        {
                            iVar2 = this.GetHPValue_Origin();
                            iVar4 = 0;
                            if ((iVar2) != (0))
                            {
                                iVar4 = (-(iVar15)) / (iVar2);
                            }
                            iVar2 = Mathf.FloorToInt(iVar4);
                            iVar5 = this.GetHPValue_Origin();
                            iVar6 = this.GetHPValue_Origin();
                            iVar7 = this.PODKGCPKEGF.GetMultiHPCount_Current();
                            pBVar16 = ppBVar17;
                            if ((0) < ((iVar7) - ((iVar2) + (1))))
                            {
                                iVar15 = (iVar5) + ((iVar15) + ((iVar6) * (iVar2)));
                                iVar5 = pBVar16.GetMultiHPCount_Current();
                                iVar4 = (iVar5) - ((iVar2) + (1));
                                pBVar16.SetMultiHPCount_Current(iVar4);
                                this.SetHPValue_Current(iVar15);
                                if ((this.PODKGCPKEGF) != (null))
                                {
                                    this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                                    return;
                                }
                                return;
                            }
                            pBVar16.SetMultiHPCount_Current(1);
                        }
                        this.SetHPValue_Current(0);
                        if ((this.PODKGCPKEGF) != (null))
                        {
                            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                            return;
                        }
                        return;
                    }
                }
                else
                {
                    iVar2 = this.GetHPValue_Origin();
                    iVar4 = 0;
                    if ((iVar2) != (0))
                    {
                        iVar4 = (iVar15) / (iVar2);
                    }
                    iVar4 = Mathf.FloorToInt(iVar4);
                    pTVar8 = TableManager.Instance;
                    bVar1 = pTVar8.IsBlockedFunctionControl("138_3_1");
                    if ((!(bVar1)) && GetHPValue_Origin() <= iVar15)
                    {
                        iVar2 = this.GetHPValue_Origin();
                        iVar12 = 0;
                        if ((iVar2) != (0))
                        {
                            iVar12 = (iVar15) / (iVar2);
                        }
                        iVar4 = (iVar4) - (((iVar15) == ((iVar12) * (iVar2))) ? 1 : 0);
                    }
                    iVar2 = this.GetHPValue_Origin();
                    iVar5 = this.PODKGCPKEGF.GetMultiHPCount_Current();
                    iVar6 = ppBVar17.GetMultiHPCount_Default();
                    pBVar16 = ppBVar17;
                    if ((iVar6) < ((iVar5) + (iVar4)))
                    {
                        LAANBJJGDPH = pBVar16.GetMultiHPCount_Default();
                        pBVar16.SetMultiHPCount_Current(LAANBJJGDPH);
                        iVar2 = this.GetHPValue_Origin();
                        this.SetHPValue_Current(iVar2);
                        if ((this.PODKGCPKEGF) != (null))
                        {
                            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                            return;
                        }
                        return;
                    }
                    iVar15 = (int)((iVar15) - ((iVar2) * (iVar4)));
                    iVar2 = pBVar16.GetMultiHPCount_Current();
                    iVar4 = (iVar2) + (iVar4);
                    pBVar16.SetMultiHPCount_Current(iVar4);
                }
            }
            else if (GVar3 != GameDefine.EMultiHPType.NONE)
            {
                if ((this.PODKGCPKEGF) != (null))
                {
                    this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                    return;
                }
                return;
            }
            this.SetHPValue_Current(iVar15);
            if ((this.PODKGCPKEGF) != (null))
            {
                this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
                return;
            }
            return;
        }
        if ((BENGKCIABPI) < (0))
        {
            if ((iVar15) < (1))
            {
                iVar4 = -(iVar15);
                if ((-(1)) < (iVar15))
                {
                    iVar4 = iVar15;
                }
                iVar2 = this.GetHPValue_Origin();
                iVar15 = 0;
                if ((iVar2) != (0))
                {
                    iVar15 = (iVar4) / (iVar2);
                }
                iVar2 = Mathf.FloorToInt(iVar15);
                iVar5 = this.GetHPValue_Origin();
                iVar6 = this.GetHPValue_Origin();
                pBVar16 = this.PODKGCPKEGF;
                iVar15 = (int)((((iVar6) * (iVar2)) - (iVar4)) + (iVar5));
                iVar4 = (iVar2) + (1);
                iVar2 = pBVar16.GetMultiHPCount_Current();
                iVar12 = (iVar2) - (iVar4);
                pBVar16.SetMultiHPCount_Current(iVar12);
                this.SetHPValue_Current(iVar15);
            } 
            else
            {
                this.SetHPValue_Current(iVar15);
                iVar4 = 0;
            }
        }
        else
        {
            iVar2 = this.GetHPValue_Origin();
            iVar4 = 0;
            if ((iVar2) != (0))
            {
                iVar4 = (iVar15) / (iVar2);
            }
            iVar4 = Mathf.FloorToInt(iVar4);
            pTVar8 = TableManager.Instance;
            bVar1 = pTVar8.IsBlockedFunctionControl("138_3_1");
            if ((!(bVar1)) && GetHPValue_Origin() <= iVar15)
            {
                iVar2 = this.GetHPValue_Origin();
                iVar12 = 0;
                if ((iVar2) != (0))
                {
                    iVar12 = (iVar15) / (iVar2);
                }
                iVar4 = (iVar4) - (((iVar15) == ((iVar12) * (iVar2))) ? 1 : 0);
            }
            iVar2 = this.GetHPValue_Origin();
            pBVar16 = this.PODKGCPKEGF;
            iVar15 = (iVar15) - ((iVar2) * (iVar4));
            iVar2 = pBVar16.GetMultiHPCount_Current();
            iVar12 = (iVar2) + (iVar4);
            pBVar16.SetMultiHPCount_Current(iVar12);
            this.SetHPValue_Current(iVar15);
        }
        args = new object[6];
        args[0] = "ApplyHPValue_Current iVar4 = ";
        local_54 = iVar4;
        args[1] = local_54;
        args[2] = ", MultiHPCount_Current = ";
        local_58 = ppBVar17.GetMultiHPCount_Current();
        args[3] = local_58;
        args[4] = ", iVar15 HP = ";
        local_64 = iVar15;
        args[5] = local_64;
        message = string.Concat(args);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, null);
        if ((this.PODKGCPKEGF) != (null))
        {
            this.PODKGCPKEGF.CheckWaitingCoolSkillCancelHP(BENGKCIABPI);
            return;
        }
        return;
    }

    public int GetHPValue_Table()
    {
        ObscuredInt value;
        int iVar1;

        value = this.IPHAGELHNPP.mHPValue;
        iVar1 = value;
        return iVar1;
    }

    public BattlePawnStatStr GetAddStatByStageSkill_1()
    {
        return this.HNIAMKDCLGB;
    }

    public BattlePawnStatStr GetAddStatByNexusSkill()
    {
        return this.BCAOGJKMNLG;
    }

    public BattlePawnStatStr GetAddStatByGuildBuff()
    {
        return this.INDHPIMNILD;
    }

    public BattlePawnStatStr GetAddStatByCollection()
    {
        return this.OENNBMCKICL;
    }

}