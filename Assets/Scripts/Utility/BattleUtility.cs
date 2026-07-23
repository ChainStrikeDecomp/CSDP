using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public static class BattleUtility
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
        BattlePawnStatStr __return_storage_ptr__ = BattlePawnStatStr.New();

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

    public static Vector2 GetClosestTargetTile(BattlePawn PCOADJCPOEN, BattlePawn EDCIMDLOCGM)
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        List<Vector2> this_01;
        List<Vector2> this_00;
        int iVar5;
        float fVar6;
        float fVar7;
        float uVar8;
        float uVar10;
        float fVar11;
        Vector2 VVar12;
        Vector2 VVar13;
        Vector2 VVar14;
        Vector3 VVar15;
        Vector2 local_88;
        float fVar9;

        bVar3 = PCOADJCPOEN == null;
        if (!(bVar3))
        {
            bVar3 = EDCIMDLOCGM == null;
            if (!(bVar3))
            {
                VVar15 = PCOADJCPOEN.GetCurrentPosition();
                VVar12 = BattleUtility.ConvertWorldPosToTile(VVar15);
                VVar15 = EDCIMDLOCGM.GetCurrentPosition();
                VVar13 = BattleUtility.ConvertWorldPosToTile(VVar15);
                uVar10 = VVar13.y;
                uVar8 = VVar13.x;
                this_01 = EDCIMDLOCGM.GetShape();
                this_00 = new();
                iVar4 = this_01.Count;
                if ((iVar4) < (2))
                {
                    iVar5 = 0;
                    while (true)
                    {
                        iVar4 = this_01.Count;
                        if ((iVar4) <= (iVar5))
                        {
                            break;
                        }
                        VVar14 = this_01[iVar5];
                        VVar14 = VVar13 + VVar14;
                        this_00.Add(VVar14);
                        iVar5 = (iVar5) + (1);
                    }
                }
                else
                {
                    iVar5 = 0;
                    while (true)
                    {
                        iVar4 = this_01.Count;
                        if ((iVar4) <= (iVar5))
                        {
                            break;
                        }
                        VVar14 = this_01[iVar5];
                        VVar14 = VVar13 + VVar14;
                        this_00.Add(VVar14);
                        iVar5 = (iVar5) + (1);
                    }
                }
                iVar5 = 0;
                fVar11 = 1000.0f;
                while (true)
                {
                    fVar9 = uVar10;
                    fVar6 = uVar8;
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (iVar5))
                    {
                        break;
                    }
                    VVar13 = this_00[iVar5];
                    local_88 = VVar12 - VVar13;
                    fVar7 = Inlined.FUN_031e90b0(local_88);
                    fVar1 = VVar13.x;
                    fVar2 = fVar7;
                    if ((fVar11) <= (fVar7))
                    {
                        fVar1 = fVar6;
                        fVar2 = fVar11;
                    }
                    uVar8 = fVar1;
                    fVar6 = VVar13.y;
                    if ((fVar11) <= (fVar7))
                    {
                        fVar6 = fVar9;
                    }
                    uVar10 = fVar6;
                    iVar5 = (iVar5) + (1);
                    fVar11 = fVar2;
                }
                VVar12.y = fVar9;
                VVar12.x = fVar6;
                return VVar12;
            }
        }
        VVar12 = Vector2.zero;
        fVar9 = VVar12.y;
        fVar6 = VVar12.x;
        VVar12.y = fVar9;
        VVar12.x = fVar6;
        return VVar12;
    }

    public static int ClampShieldHP(int EJMHNPHBIGB, int IAKGLOBBFMN)
    {
        int iVar1;
        TableManager this_00;
        GameTableDataStr GVar3;

        this_00 = TableManager.Instance;
        if ((this_00) != (null))
        {
            GVar3 = this_00.GetGameInfo(0x927f0, 0);
            iVar1 = IAKGLOBBFMN;
            if ((GVar3.mValue01) != (0))
            {
                iVar1 = BattleUtility.CalculatePercent(EJMHNPHBIGB, GVar3.mValue01);
                if ((IAKGLOBBFMN) <= (iVar1))
                {
                    iVar1 = IAKGLOBBFMN;
                }
            }
            return iVar1;
        }
        return 0;
    }

    public static Vector2 ConvertWorldPosToTile(Vector3 COCDDHKLANB)
    {
        int iVar1;
        int iVar2;
        Vector2 local_38;

        iVar1 = Mathf.RoundToInt((COCDDHKLANB.x) + (-(0.5f)));
        iVar2 = Mathf.RoundToInt((COCDDHKLANB.z) + (-(0.5f)));
        local_38 = new(iVar1, iVar2);
        return local_38;
    }

    public static List<Vector2> GetTilePositionList()
    {
        float fVar1;
        float fVar2;
        int iVar3;
        int iVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        RealTimePvPManager.ETURN_ORDER RVar6;
        Stage pSVar7;
        List<Vector2> this_03;
        GameInfo this_00;
        RealTimePvPManager this_01;
        TableManager this_02;
        int iVar8;
        int iVar9;
        MapTableStr GStack_d0;
        Vector2 local_88;

        pSVar7 = Stage.Instance;
        iVar3 = pSVar7.GetCurrentMapWidth();
        pSVar7 = Stage.Instance;
        iVar4 = pSVar7.GetCurrentMapHeight();
        this_03 = new();
        if ((0) < (iVar3))
        {
            iVar8 = 0;
            do
            {
                if ((0) < (iVar4))
                {
                    iVar9 = 0;
                    do
                    {
                        local_88 = new(iVar8, iVar9);
                        this_00 = GameInfo.Instance;
                        GVar5 = this_00.GetStageType();
                        if (GVar5 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                        {
                            this_01 = RealTimePvPManager.Instance;
                            RVar6 = this_01.GetTurnOrder();
                            if ((RVar6) == (RealTimePvPManager.ETURN_ORDER.SECOND))
                            {
                                fVar1 = local_88.x;
                                fVar2 = local_88.y;
                                this_02 = TableManager.Instance;
                                GStack_d0 = this_02.GetMapTableByRound(0);
                                local_88.y = ((GStack_d0.mHeight) - (fVar2)) + (-(1.0f));
                                local_88.x = ((GStack_d0.mWidth) - (fVar1)) + (-(1.0f));
                            }
                        }
                        this_03.Add(local_88);
                        iVar9 = (iVar9) + (1);
                    } while ((iVar4) != (iVar9));
                }
                iVar8 = (iVar8) + (1);
            } while ((iVar8) != (iVar3));
        }
        return this_03;
    }

    public static List<BattlePawn> GetDeadPawnList(GameDefine.EFRIEND_FOE_TYPE PIPGNBENFIO)
    {
        bool bVar1;
        int iVar2;
        List<BattlePawn> this_00;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        BattlePawn pBVar5;
        int iVar6;

        this_00 = new();
        if (PIPGNBENFIO == (GameDefine.EFRIEND_FOE_TYPE.FOE))
        {
            pBVar3 = BattlePartyManager.Instance;
            pBVar4 = pBVar3.GetEnemyParty();
            iVar2 = pBVar4.GetDeadMemberCount(false);
            if ((0) < (iVar2))
            {
                iVar6 = 0;
                do
                {
                    pBVar3 = BattlePartyManager.Instance;
                    pBVar4 = pBVar3.GetEnemyParty();
                    pBVar5 = pBVar4.GetDeadMemberByIndex(iVar6, false);
                    bVar1 = this_00.Contains(pBVar5);
                    if (!(bVar1))
                    {
                        this_00.Add(pBVar5);
                    }
                    iVar6 = (iVar6) + (1);
                } while ((iVar2) != (iVar6));
            }
        }
        else if (PIPGNBENFIO == GameDefine.EFRIEND_FOE_TYPE.FRIEND)
        {
            pBVar3 = BattlePartyManager.Instance;
            pBVar4 = pBVar3.GetUserParty();
            iVar2 = pBVar4.GetDeadMemberCount(false);
            if ((0) < (iVar2))
            {
                iVar6 = 0;
                do
                {
                    pBVar3 = BattlePartyManager.Instance;
                    pBVar4 = pBVar3.GetUserParty();
                    pBVar5 = pBVar4.GetDeadMemberByIndex(iVar6, false);
                    bVar1 = this_00.Contains(pBVar5);
                    if (!(bVar1))
                    {
                        this_00.Add(pBVar5);
                    }
                    iVar6 = (iVar6) + (1);
                } while ((iVar2) != (iVar6));
            }
        }
        return this_00;
    }

    public static bool GetChainSkillTersmCharGroup(int PFAAEAHEDPE, out GameDefine.EFRIEND_FOE_TYPE PIPGNBENFIO, out int MMOEECFLHLF)
    {
        bool bVar1;

        bVar1 = false;
        PIPGNBENFIO = 0;
        MMOEECFLHLF = 0;
        if ((99999) < (PFAAEAHEDPE))
        {
            if ((((PFAAEAHEDPE) - (110000U)) >> (4)) < (0x271))
            {
                bVar1 = true;
                PIPGNBENFIO = EFRIEND_FOE_TYPE.FRIEND;
                MMOEECFLHLF = (PFAAEAHEDPE) % (110000);
            }
            else if (PFAAEAHEDPE < 120000)
            {
                bVar1 = false;
            }
            else
            {
                PIPGNBENFIO = EFRIEND_FOE_TYPE.FOE;
                MMOEECFLHLF = (PFAAEAHEDPE) % (120000);
                bVar1 = true;
            }
        }
        return bVar1;
    }

    public static bool IsTargetInRange(Vector2 KOMIJCMCGKM, GameDefine.EDIRECTION KDKICOPMFKN, EPARTY_TYPE KJOBEDEELDL, int FGGGBHAEMIN, bool OPONOCLGPBH, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO, BattlePawn JKGLKJNPHNO)
    {
        bool bVar1;
        List<BattlePawn> this_00;

        this_00 = BattleUtility.GetTargetListInRange(KOMIJCMCGKM, KDKICOPMFKN, KJOBEDEELDL, FGGGBHAEMIN, OPONOCLGPBH, DMAOBFPEHBO, DFJNGGIOHHO);
        bVar1 = this_00.Contains(JKGLKJNPHNO);
        return bVar1;
    }

    public static bool IsApplySpellBySpellType(ESPELL_TYPE NCCMDKNEAPN)
    {
        if (NCCMDKNEAPN == ESPELL_TYPE.CURRENT_AP_UP)
        {
            return true;
        }
        return NCCMDKNEAPN == ESPELL_TYPE.DEFAULT_AP_DOWN;
    }


}