using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class BattleUtility
{
    public static readonly Vector2[] mArr_Direction;

    public static void SortPawnList_RealTimePvp(List<BattlePawn> KKKFKFCOAOM)
    {
        throw new NotImplementedException();
    }

    static BattleUtility()
    {
        Vector2[] pVVar1;

        pVVar1 = new Vector2[8];
        pVVar1[0] = new(0, 1);
        pVVar1[1] = new(1, 1);
        pVVar1[2] = new(1, 0);
        pVVar1[3] = new(1, -1);
        pVVar1[4] = new(0, -1);
        pVVar1[5] = new(-1, -1);
        pVVar1[6] = new(-1, 0);
        pVVar1[7] = new(-1, 1);
        BattleUtility.mArr_Direction = pVVar1;
        return;
    }

    public static int CalculatePercent(int LNENGBAHBKI, int JBJKENOOLAE)
    {
        int iVar1;
        iVar1 = Mathf.FloorToInt(((JBJKENOOLAE) * (LNENGBAHBKI)) * (0.01f));
        return iVar1;
    }

    public static BattlePawnStatStr GetAddStatByLeaderSkill(ECHAR_ATTACK_RANGE_TYPE JLBKIKHJLDE, int NJDCKGCDKJM, int FBHLFLIMMCI, int POPKGMBANNF)
    {
        int CKNCLBKBLOG;
        int uVar1;
        TableManager pTVar2;
        GameInfo this_01;
        SkillHitInfoStr this_00;
        ObscuredInt OVar3;
        ObscuredInt OVar4;
        ObscuredInt OVar5;
        ObscuredInt OVar6;
        ObscuredInt OVar7;
        ObscuredInt OVar8;
        ObscuredInt OVar9;
        ObscuredInt OVar10;
        ObscuredInt OVar11;
        ObscuredInt OVar12;
        SkillTableLevelDataStr auStack_150;
        SkillTableStr GStack_c8;
        BattlePawnStatStr __return_storage_ptr__ = new();

        if ((FBHLFLIMMCI) < (1))
        {
            OVar4 = 0;
            OVar5 = 0;
            OVar3 = 0;
            OVar6 = 0;
            OVar7 = 0;
            OVar8 = 0;
            OVar11 = 0;
            OVar12 = 0;
            OVar9 = 0;
            OVar10 = 0;
        }
        else
        {
            pTVar2 = TableManager.Instance;
            GStack_c8 = pTVar2.GetSkillTable(FBHLFLIMMCI);
            pTVar2 = TableManager.Instance;
            auStack_150 = pTVar2.GetSkillTableLevelData(FBHLFLIMMCI, POPKGMBANNF);
            if ((999) < ((int)auStack_150.mTargetTypeEnum))
            {
                uVar1 = Mathf.FloorToInt(((int)auStack_150.mTargetTypeEnum) % (1000));
                if ((0) < (uVar1))
                {
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    if (((ECHAR_ATTACK_RANGE_TYPE) uVar1) != (JLBKIKHJLDE))
                    {
                        __return_storage_ptr__.mAttackValue = OVar4;
                        __return_storage_ptr__.mDefenseValue = OVar5;
                        __return_storage_ptr__.mHPValue = OVar3;
                        __return_storage_ptr__.mCoopAttackValue = OVar6;
                        __return_storage_ptr__.mCriticalRate = OVar7;
                        __return_storage_ptr__.mCriticalDamageRate = OVar8;
                        __return_storage_ptr__.mCriticalDefenseRate = OVar11;
                        __return_storage_ptr__.mCriticalDamageDecreaseRate = OVar12;
                        __return_storage_ptr__.mSpellHitRate = OVar9;
                        __return_storage_ptr__.mSpellResistanceRate = OVar10;
                        return __return_storage_ptr__;
                    }
                }
            }
            if ((GStack_c8.mLeaderSkillActiveChapterTypeEnum) != (0))
            {
                this_01 = GameInfo.Instance;
                var auStack_150_ch = this_01.CurrentChapter;
                OVar4 = 0;
                OVar5 = 0;
                OVar3 = 0;
                OVar6 = 0;
                OVar7 = 0;
                OVar8 = 0;
                OVar11 = 0;
                OVar12 = 0;
                OVar9 = 0;
                OVar10 = 0;
                if ((GStack_c8.mLeaderSkillActiveChapterTypeEnum) != (auStack_150_ch.mLeaderSkillChapterTypeEnum))
                {
                    __return_storage_ptr__.mAttackValue = OVar4;
                    __return_storage_ptr__.mDefenseValue = OVar5;
                    __return_storage_ptr__.mHPValue = OVar3;
                    __return_storage_ptr__.mCoopAttackValue = OVar6;
                    __return_storage_ptr__.mCriticalRate = OVar7;
                    __return_storage_ptr__.mCriticalDamageRate = OVar8;
                    __return_storage_ptr__.mCriticalDefenseRate = OVar11;
                    __return_storage_ptr__.mCriticalDamageDecreaseRate = OVar12;
                    __return_storage_ptr__.mSpellHitRate = OVar9;
                    __return_storage_ptr__.mSpellResistanceRate = OVar10;
                    return __return_storage_ptr__;
                }
            }
            this_00 = auStack_150.mHitInfoList[0];
            CKNCLBKBLOG = this_00.mSpellTableIDList[0];
            pTVar2 = TableManager.Instance;
            var auStack_150_sp = pTVar2.GetSpellTable(CKNCLBKBLOG);
            switch (auStack_150_sp.mTypeEnum)
            {
                case ESPELL_TYPE.LEADER_SKILL_ORIGIN_HP_UP:
                case ESPELL_TYPE.LEADER_SKILL_ORIGIN_HP_DOWN:
                    OVar3 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_ATTACK_UP:
                case ESPELL_TYPE.LEADER_SKILL_ATTACK_DOWN:
                    OVar4 = auStack_150_sp.mChangeValue01;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_DEFENSE_UP:
                case ESPELL_TYPE.LEADER_SKILL_DEFENSE_DOWN:
                    OVar5 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_COOP_ATTACK_UP:
                case ESPELL_TYPE.LEADER_SKILL_COOP_ATTACK_DOWN:
                    OVar6 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_RATE_UP:
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_RATE_DOWN:
                    OVar7 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DAMAGE_RATE_UP:
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DAMAGE_RATE_DOWN:
                    OVar8 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_SPELL_HIT_UP:
                case ESPELL_TYPE.LEADER_SKILL_SPELL_HIT_DOWN:
                    OVar9 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_SPELL_RESISTANCE_UP:
                case ESPELL_TYPE.LEADER_SKILL_SPELL_RESISTANCE_DOWN:
                    OVar10 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DEFENSE_RATE_UP:
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DEFENSE_RATE_DOWN:
                    OVar11 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DAMAGE_DECREASE_RATE_UP:
                case ESPELL_TYPE.LEADER_SKILL_CRITICAL_DAMAGE_DECREASE_RATE_DOWN:
                    OVar12 = auStack_150_sp.mChangeValue01;
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
                default:
                    OVar4 = 0;
                    OVar5 = 0;
                    OVar3 = 0;
                    OVar6 = 0;
                    OVar7 = 0;
                    OVar8 = 0;
                    OVar11 = 0;
                    OVar12 = 0;
                    OVar9 = 0;
                    OVar10 = 0;
                    break;
            }
        }
        __return_storage_ptr__.mAttackValue = OVar4;
        __return_storage_ptr__.mDefenseValue = OVar5;
        __return_storage_ptr__.mHPValue = OVar3;
        __return_storage_ptr__.mCoopAttackValue = OVar6;
        __return_storage_ptr__.mCriticalRate = OVar7;
        __return_storage_ptr__.mCriticalDamageRate = OVar8;
        __return_storage_ptr__.mCriticalDefenseRate = OVar11;
        __return_storage_ptr__.mCriticalDamageDecreaseRate = OVar12;
        __return_storage_ptr__.mSpellHitRate = OVar9;
        __return_storage_ptr__.mSpellResistanceRate = OVar10;
        return __return_storage_ptr__;
    }

    internal static List<Vector2> GetAttackRangeTileList(Vector2 KOMIJCMCGKM, GameDefine.EDIRECTION KDKICOPMFKN, GameDefine.EPARTY_TYPE KJOBEDEELDL, int FGGGBHAEMIN, bool OPONOCLGPBH, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO, bool EMALFJMOCNF = false, bool DEIHGEOAJGE = true)
    {
        throw new NotImplementedException();
    }

    internal static List<BattlePawn> GetTargetListInRange(Vector2 KOMIJCMCGKM, GameDefine.EDIRECTION KDKICOPMFKN, GameDefine.EPARTY_TYPE KJOBEDEELDL, int FGGGBHAEMIN, bool OPONOCLGPBH, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO)
    {
        throw new NotImplementedException();
    }

    internal static EFRIEND_FOE_TYPE IsFriendOrFoe(GameDefine.EPARTY_TYPE FBKBDMKMEHE, GameDefine.EPARTY_TYPE OICJEJNOPHB)
    {
        throw new NotImplementedException();
    }

    internal static Vector2 ConvertVector2ToInt(Vector2 IMPDMNPAFLN)
    {
        throw new NotImplementedException();
    }

    internal static void GetReversePosition(Vector2 COCDDHKLANB, GameDefine.MapTableStr KPDJLPLEEHP)
    {
        throw new NotImplementedException();
    }

    public static Vector3 ConvertTileToWorldPos(Vector2 IMPDMNPAFLN)
    {
        Vector3 VVar1;
        Vector3 other;
        Vector3 local_20;

        other.x = (IMPDMNPAFLN.x) + (0.5f);
        other.z = (IMPDMNPAFLN.y) + (0.5f);
        local_20 = new(other.x, 0, other.z);
        VVar1 = local_20;
        return VVar1;
    }

    public static int CalculateAttackRangeTotalCount(int FGGGBHAEMIN, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, int JNKMCIBLHJE)
    {
        int iVar2;
        TableManager this_00;
        uint uVar4;
        long lVar5;
        int index;
        float fVar6;
        float fVar7;
        Vector2 VVar8;
        Vector2 local_90;

        if (((int)DMAOBFPEHBO) < (3))
        {
            this_00 = TableManager.Instance;
        }
        else
        {
            this_00 = TableManager.Instance;
            FGGGBHAEMIN = (int)DMAOBFPEHBO;
        }
        var local_90_range = this_00.GetAttackRangeTable(FGGGBHAEMIN);
        if (local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.ROOK
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.BISHOP
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.KING
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.QUEEN
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_DIAGONAL
            || local_90_range.mAttackRangeTypeEnum == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_JUMP)
        {
            uVar4 = 0;
            JNKMCIBLHJE = 1;
            while (true)
            {
                if ((local_90_range.mCheckDirectionValue.Length) <= (uVar4))
                {
                    break;
                }
                lVar5 = uVar4;
                uVar4 = (uVar4) + (1);
                JNKMCIBLHJE = (local_90_range.mCheckDirectionValue[lVar5]) + (JNKMCIBLHJE);
            }
        }
        else if (DMAOBFPEHBO != GameDefine.ESKILL_RANGE_TYPE.ALL)
        {
            index = 0;
            JNKMCIBLHJE = 1;
            while (true)
            {
                iVar2 = local_90_range.mCheckPositionXList.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                fVar6 = local_90_range.mCheckPositionXList[index];
                fVar7 = local_90_range.mCheckPositionYList[index];
                local_90 = new(fVar6, fVar7);
                VVar8 = BattleUtility.ConvertVector2ToInt(local_90);
                JNKMCIBLHJE = (JNKMCIBLHJE) + ((((VVar8.x) < (100.0f)) && ((VVar8.y) < (100.0f))) ? 1 : 0);
                index = (index) + (1);
            }
        }
        return JNKMCIBLHJE;
    }
}