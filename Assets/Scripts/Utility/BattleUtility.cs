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
        GameDefine.ESTAGE_TYPE GVar1;
        GameInfo this_01;

        this_01 = GameInfo.Instance;
        GVar1 = this_01.GetStageType();
        if (GVar1 != ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            return;
        }

        KKKFKFCOAOM.Sort((BattlePawn PCOADJCPOEN, BattlePawn EDCIMDLOCGM) =>
        {
            var iVar2 = PCOADJCPOEN.GetUID();
            var iVar3 = EDCIMDLOCGM.GetUID();
            var iVar1 = 1;
            if (iVar3 < iVar2)
            {
                iVar1 = -1;
            }
            return iVar1;
        });
        return;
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

    public static List<Vector2> GetAttackRangeTileList(Vector2 KOMIJCMCGKM, GameDefine.EDIRECTION KDKICOPMFKN, EPARTY_TYPE KJOBEDEELDL, int FGGGBHAEMIN, bool OPONOCLGPBH, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO, bool EMALFJMOCNF, bool DEIHGEOAJGE)
    {
        bool cVar2;
        Vector2 VVar3;
        bool bVar4;
        int uVar5;
        EPARTY_TYPE GVar6;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        int iVar8;
        List <Vector2> this_05;
        TableManager this_00;
        Stage this_01;
        BattlePartyManager this_02;
        BattlePawn pBVar9;
        ECHAR_ATTACK_RANGE_TYPE uVar14;
        Vector2[] pVVar15;
        int iVar16;
        int[] pIVar18;
        List<float> this_03;
        int iVar19;
        List<float> this_04;
        float fVar20;
        float fVar21;
        float fVar22;
        Vector2 VVar23;
        Vector2 local_b8;
        Vector2 local_b0;
        Vector2 local_a8;
        CharacterAttackRangeTableStr local_e8;

        if ((OPONOCLGPBH) || ((DMAOBFPEHBO) == (GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE)))
        {
            this_00 = TableManager.Instance;
            local_e8 = this_00.GetAttackRangeTable(FGGGBHAEMIN);
            uVar14 = local_e8.mAttackRangeTypeEnum;
            pIVar18 = local_e8.mCheckDirectionValue;
            this_03 = local_e8.mCheckPositionXList;
            this_04 = local_e8.mCheckPositionYList;
            cVar2 = local_e8.mIsRotThrough;
        }
        else
        {
            if ((DMAOBFPEHBO) != (GameDefine.ESKILL_RANGE_TYPE.ALL))
            {
                this_00 = TableManager.Instance;
                FGGGBHAEMIN = (int)DMAOBFPEHBO;
                local_e8 = this_00.GetAttackRangeTable(FGGGBHAEMIN);
                uVar14 = local_e8.mAttackRangeTypeEnum;
                pIVar18 = local_e8.mCheckDirectionValue;
                this_03 = local_e8.mCheckPositionXList;
                this_04 = local_e8.mCheckPositionYList;
                cVar2 = local_e8.mIsRotThrough;
            } else
            {
                uVar14 = ECHAR_ATTACK_RANGE_TYPE.NONE;
                pIVar18 = null;
                this_03 = null;
                this_04 = null;
                cVar2 = false;
            }
        }
        local_a8 = Vector2.zero;
        this_05 = new();
        if (DFJNGGIOHHO == ESKILL_TARGET_TYPE.MYSELF)
        {
            this_05.Add(KOMIJCMCGKM);
            return this_05;
        }
        uVar5 = Mathf.FloorToInt(((int)DFJNGGIOHHO) * (0.1f));
        local_b0 = Vector2.zero;
        if ((((((uVar5) == 10 || uVar5 == 2) || ((uVar14) == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_JUMP)) && (DFJNGGIOHHO != ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_ME)) && ((uVar14) != ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED)))
        {
            this_05.Add(KOMIJCMCGKM);
        }
        this_01 = Stage.Instance;
        this_02 = BattlePartyManager.Instance;
        if ((DMAOBFPEHBO) == (GameDefine.ESKILL_RANGE_TYPE.ALL))
        {
            iVar16 = 0;
            do
            {
                iVar8 = this_01.GetCurrentMapWidth();
                if ((iVar8) <= (iVar16))
                {
                    return this_05;
                }
                iVar19 = 0;
                while (true)
                {
                    iVar8 = this_01.GetCurrentMapHeight();
                    if ((iVar8) <= (iVar19))
                    {
                        break;
                    }
                    local_b0 = new(iVar16, iVar19);
                    iVar8 = this_01.GetCurrentMapTile(local_b0);
                    if ((iVar8) < (1))
                    {
                        VVar23 = local_b0;
                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                        if (!(bVar4))
                        {
                            this_05.Add(local_b0);
                        }
                    }
                    else if (iVar8 != 10000)
                    {
                        pBVar9 = this_02.GetPawnByUID(iVar8, false);
                        GVar6 = pBVar9.GetPartyType();
                        if ((EMALFJMOCNF) || ((uVar5) == (3)))
                        {
                            VVar23 = local_b0;
                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                            if (!(bVar4))
                            {
                                this_05.Add(local_b0);
                            }
                            iVar19 = (iVar19) + (1);
                            continue;
                        }
                        if ((uVar5) == (2))
                        {
                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                            if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                                iVar19 = (iVar19) + (1);
                                continue;
                            }
                        }
                        else if (uVar5 == 1)
                        {
                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                            if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                                iVar19 = (iVar19) + (1);
                                continue;
                            }
                        }
                    }
                    iVar19 = (iVar19) + (1);
                }
                iVar16 = (iVar16) + (1);
            } while (true);
        }
        if ((uVar14) < ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED)
        {
            if ((uVar14) <= ECHAR_ATTACK_RANGE_TYPE.REDUCTION)
            {
                if (new ECHAR_ATTACK_RANGE_TYPE[] {
                    ECHAR_ATTACK_RANGE_TYPE.ROOK, 
                    ECHAR_ATTACK_RANGE_TYPE.BISHOP, 
                    ECHAR_ATTACK_RANGE_TYPE.KING, 
                    ECHAR_ATTACK_RANGE_TYPE.QUEEN, 
                    ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN
                }.Contains(uVar14))
                {
                    var uVar14_1 = 0;
                    while (true)
                    {
                        if ((pIVar18.Length) <= (uVar14_1))
                        {
                            break;
                        }
                        pVVar15 = BattleUtility.mArr_Direction;
                        local_a8 = pVVar15[uVar14_1];
                        iVar16 = 0;
                        local_b0 = KOMIJCMCGKM;
                        while (true)
                        {
                            VVar3 = local_a8;
                            VVar23 = local_b0;
                            if ((pIVar18[uVar14_1]) <= (iVar16))
                            {
                                break;
                            }
                            VVar23 = VVar23 + VVar3;
                            local_b0 = BattleUtility.ConvertVector2ToInt(VVar23);
                            bVar4 = this_01.GetIsTouchInTile(local_b0);
                            if (!(bVar4))
                            {
                                break;
                            }
                            iVar8 = this_01.GetCurrentMapTile(local_b0);
                            if ((iVar8) < (1))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                            }
                            else
                            {
                                if ((iVar8) == (10000))
                                {
                                    if ((cVar2) == false)
                                    {
                                        break;
                                    }
                                    iVar16 += 1;
                                    continue;
                                }
                                pBVar9 = this_02.GetPawnByUID(iVar8, false);
                                GVar6 = pBVar9.GetPartyType();
                                if (EMALFJMOCNF)
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (!(bVar4))
                                    {
                                        this_05.Add(local_b0);
                                    }
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                                if ((DEIHGEOAJGE) && ((uVar5) != (3)))
                                {
                                    if ((uVar5) == (2))
                                    {
                                        GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                        if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                                        {
                                            VVar23 = local_b0;
                                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                            if (!(bVar4))
                                            {
                                                this_05.Add(local_b0);
                                            }
                                            if ((cVar2) == false)
                                            {
                                                break;
                                            }
                                            iVar16 = (iVar16) + (1);
                                            continue;
                                        }
                                    }
                                    else if (uVar5 == 1)
                                    {
                                        GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                        if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                        {
                                            VVar23 = local_b0;
                                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                            if (!(bVar4))
                                            {
                                                this_05.Add(local_b0);
                                            }
                                            if ((cVar2) == false)
                                            {
                                                break;
                                            }
                                            iVar16 = (iVar16) + (1);
                                            continue;
                                        }
                                    }
                                }
                                else
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (!(bVar4))
                                    {
                                        this_05.Add(local_b0);
                                    }
                                }
                                if ((cVar2) == false)
                                {
                                    break;
                                }
                            }
                            iVar16 = (iVar16) + (1);
                        }
                        uVar14_1 = (uVar14_1) + (1);
                    }
                }
                else if (new ECHAR_ATTACK_RANGE_TYPE[] {
                    ECHAR_ATTACK_RANGE_TYPE.NONE,
                    ECHAR_ATTACK_RANGE_TYPE.KNIGHT,
                    ECHAR_ATTACK_RANGE_TYPE.REDUCTION
                }.Contains(uVar14))
                {
                    iVar16 = 0;
                    while (true)
                    {
                        iVar8 = this_03.Count;
                        if ((iVar8) <= (iVar16))
                        {
                            break;
                        }
                        fVar20 = this_03[iVar16];
                        fVar21 = this_04[iVar16];
                        var local_e8_1 = new Vector2(fVar20, fVar21);
                        local_a8 = BattleUtility.ConvertVector2ToInt(local_e8_1);
                        fVar20 = local_a8.y;
                        fVar21 = local_a8.x;
                        if (uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED || uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_STRAIGHTLINE)
                        {
                            if ((KDKICOPMFKN) <= EDIRECTION.DIRECTION_RIGHT)
                            {
                                if ((KDKICOPMFKN) == (GameDefine.EDIRECTION.DIRECTION_RIGHT))
                                {
                                    fVar21 = -(fVar21);
                                    local_a8 = new(fVar20, fVar21);
                                }
                            }
                            else if (KDKICOPMFKN == GameDefine.EDIRECTION.DIRECTION_LEFT)
                            {
                                fVar20 = -(fVar20);
                                local_a8 = new(fVar20, fVar21);
                            }
                            else
                            {
                                if ((KDKICOPMFKN) == (GameDefine.EDIRECTION.DIRECTION_DOWN))
                                {
                                    fVar22 = -(fVar21);
                                    fVar21 = -(fVar20);
                                    fVar20 = fVar22;
                                    local_a8 = new(fVar20, fVar21);
                                }
                            }
                        }
                        VVar23 = local_a8;
                        VVar23 = KOMIJCMCGKM + VVar23;
                        local_b0 = BattleUtility.ConvertVector2ToInt(VVar23);
                        bVar4 = this_01.GetIsTouchInTile(local_b0);
                        if (bVar4)
                        {
                            iVar8 = this_01.GetCurrentMapTile(local_b0);
                            if ((iVar8) < (1))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                            }
                            else if (iVar8 != 10000)
                            {
                                pBVar9 = this_02.GetPawnByUID(iVar8, false);
                                GVar6 = pBVar9.GetPartyType();
                                if (((EMALFJMOCNF) || (!(DEIHGEOAJGE))) || ((uVar5) == (3)))
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (!(bVar4))
                                    {
                                        this_05.Add(local_b0);
                                    }
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                                if ((uVar5) == (2))
                                {
                                    GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                    if ((GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND)))
                                    {
                                        VVar23 = local_b0;
                                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                        if (!(bVar4))
                                        {
                                            this_05.Add(local_b0);
                                        }
                                        iVar16 = (iVar16) + (1);
                                        continue;
                                    }
                                }
                                else if (uVar5 == 1)
                                {
                                    GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                    if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                    {
                                        VVar23 = local_b0;
                                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                        if (!(bVar4))
                                        {
                                            this_05.Add(local_b0);
                                        }
                                        iVar16 = (iVar16) + (1);
                                        continue;
                                    }
                                }
                            }
                        }
                        iVar16 = (iVar16) + (1);
                    }
                }
            }
        }
        else if (uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_DIAGONAL || uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_JUMP)
        {
            var uVar14_1 = 0;
            while (true)
            {
                if ((pIVar18.Length) <= (uVar14_1))
                {
                    break;
                }
                pVVar15 = BattleUtility.mArr_Direction;
                local_a8 = pVVar15[uVar14_1];
                iVar16 = 0;
                local_b0 = KOMIJCMCGKM;
                while (true)
                {
                    VVar3 = local_a8;
                    VVar23 = local_b0;
                    if ((pIVar18[uVar14_1]) <= (iVar16))
                    {
                        break;
                    }
                    VVar23 = VVar23 + VVar3;
                    local_b0 = BattleUtility.ConvertVector2ToInt(VVar23);
                    bVar4 = this_01.GetIsTouchInTile(local_b0);
                    if (!(bVar4))
                    {
                        break;
                    }
                    iVar8 = this_01.GetCurrentMapTile(local_b0);
                    if ((iVar8) < (1))
                    {
                        VVar23 = local_b0;
                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                        if (!(bVar4))
                        {
                            this_05.Add(local_b0);
                        }
                    }
                    else
                    {
                        if ((iVar8) == (10000))
                        {
                            if ((cVar2) == false)
                            {
                                break;
                            }
                            iVar16 += 1;
                            continue;
                        }
                        pBVar9 = this_02.GetPawnByUID(iVar8, false);
                        GVar6 = pBVar9.GetPartyType();
                        if (EMALFJMOCNF)
                        {
                            VVar23 = local_b0;
                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                            if (!(bVar4))
                            {
                                this_05.Add(local_b0);
                            }
                            iVar16 = (iVar16) + (1);
                            continue;
                        }
                        if ((DEIHGEOAJGE) && ((uVar5) != (3)))
                        {
                            if ((uVar5) == (2))
                            {
                                GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (!(bVar4))
                                    {
                                        this_05.Add(local_b0);
                                    }
                                    if ((cVar2) == false)
                                    {
                                        break;
                                    }
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                            }
                            else if (uVar5 == 1)
                            {
                                GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (!(bVar4))
                                    {
                                        this_05.Add(local_b0);
                                    }
                                    if ((cVar2) == false)
                                    {
                                        break;
                                    }
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                            }
                        }
                        else
                        {
                            VVar23 = local_b0;
                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                            if (!(bVar4))
                            {
                                this_05.Add(local_b0);
                            }
                        }
                        if ((cVar2) == false)
                        {
                            break;
                        }
                    }
                    iVar16 = (iVar16) + (1);
                }
                uVar14_1 = (uVar14_1) + (1);
            }
        }
        else if (uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED)
        {
            iVar16 = 0;
            while (true)
            {
                iVar8 = this_03.Count;
                if ((iVar8) <= (iVar16))
                {
                    break;
                }
                fVar20 = this_03[iVar16];
                fVar21 = this_04[iVar16];
                var local_e8_1 = new Vector2(fVar20, fVar21);
                local_a8 = BattleUtility.ConvertVector2ToInt(local_e8_1);
                fVar20 = local_a8.y;
                fVar21 = local_a8.x;
                if (uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED || uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_STRAIGHTLINE)
                {
                    if ((KDKICOPMFKN) <= EDIRECTION.DIRECTION_RIGHT)
                    {
                        if ((KDKICOPMFKN) == (GameDefine.EDIRECTION.DIRECTION_RIGHT))
                        {
                            fVar21 = -(fVar21);
                            local_a8 = new(fVar20, fVar21);
                        }
                    }
                    else if (KDKICOPMFKN == GameDefine.EDIRECTION.DIRECTION_LEFT)
                    {
                        fVar20 = -(fVar20);
                        local_a8 = new(fVar20, fVar21);
                    }
                    else
                    {
                        if ((KDKICOPMFKN) == (GameDefine.EDIRECTION.DIRECTION_DOWN))
                        {
                            fVar22 = -(fVar21);
                            fVar21 = -(fVar20);
                            fVar20 = fVar22;
                            local_a8 = new(fVar20, fVar21);
                        }
                    }
                }
                VVar23 = local_a8;
                VVar23 = KOMIJCMCGKM + VVar23;
                local_b0 = BattleUtility.ConvertVector2ToInt(VVar23);
                bVar4 = this_01.GetIsTouchInTile(local_b0);
                if (bVar4)
                {
                    iVar8 = this_01.GetCurrentMapTile(local_b0);
                    if ((iVar8) < (1))
                    {
                        VVar23 = local_b0;
                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                        if (!(bVar4))
                        {
                            this_05.Add(local_b0);
                        }
                    }
                    else if (iVar8 != 10000)
                    {
                        pBVar9 = this_02.GetPawnByUID(iVar8, false);
                        GVar6 = pBVar9.GetPartyType();
                        if (((EMALFJMOCNF) || (!(DEIHGEOAJGE))) || ((uVar5) == (3)))
                        {
                            VVar23 = local_b0;
                            bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                            if (!(bVar4))
                            {
                                this_05.Add(local_b0);
                            }
                            iVar16 = (iVar16) + (1);
                            continue;
                        }
                        if ((uVar5) == (2))
                        {
                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                            if ((GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND)))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                                iVar16 = (iVar16) + (1);
                                continue;
                            }
                        }
                        else if (uVar5 == 1)
                        {
                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                            if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                            {
                                VVar23 = local_b0;
                                bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                if (!(bVar4))
                                {
                                    this_05.Add(local_b0);
                                }
                                iVar16 = (iVar16) + (1);
                                continue;
                            }
                        }
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        else if (uVar14 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_STRAIGHTLINE)
        {
            iVar16 = 0;
            do
            {
                local_b8 = Vector2.zero;
                switch (iVar16)
                {
                    case 1:
                    case 7:
                        local_b8 = new(-(1.0f), 0.0f);
                        if ((iVar16) == (5))
                        {
                            fVar21 = 0.0f;
                            fVar20 = 1.0f;
                            local_b8 = new(fVar21, fVar20);
                            break;
                        }
                        if ((iVar16) == (4))
                        {
                            fVar21 = 0.0f;
                            fVar20 = -(1.0f);
                        }
                        else
                        {
                            if ((iVar16) != (2))
                            {
                                break;
                            }
                            fVar20 = 0.0f;
                            fVar21 = 1.0f;
                        }
                        local_b8 = new(fVar21, fVar20);
                        break;
                    case 2:
                    case 8:
                        local_b8 = new(1.0f, 0.0f);
                        if ((iVar16) == (5))
                        {
                            fVar21 = 0.0f;
                            fVar20 = 1.0f;
                            local_b8 = new(fVar21, fVar20);
                            break;
                        }
                        if ((iVar16) == (4))
                        {
                            fVar21 = 0.0f;
                            fVar20 = -(1.0f);
                            local_b8 = new(fVar21, fVar20);
                            break;
                        }
                        break;
                    case 4:
                    case 10:
                        local_b8 = new(0.0f, -(1.0f));
                        if ((iVar16) == (5))
                        {
                            fVar21 = 0.0f;
                            fVar20 = 1.0f;
                            local_b8 = new(fVar21, fVar20);
                            break;
                        }
                        break;
                    case 5:
                    case 0xb:
                        fVar21 = 0.0f;
                        fVar20 = 1.0f;
                        local_b8 = new(fVar21, fVar20);
                        break;
                }
                var uVar14_2 = 0;
            LAB_0173c28c:
                if ((uVar14_2) < (pIVar18.Length))
                {
                    VVar23 = local_b8;
                    pVVar15 = BattleUtility.mArr_Direction;
                    local_a8 = pVVar15[uVar14_2];
                    local_b0 = KOMIJCMCGKM + VVar23;
                    iVar19 = 0;
                    do
                    {
                        VVar3 = local_a8;
                        VVar23 = local_b0;
                        if ((pIVar18[uVar14_2]) <= (iVar19))
                        {
                            uVar14_2 = (uVar14_2) + (1);
                            goto LAB_0173c28c;
                        }
                        VVar23 = VVar23 + VVar3;
                        local_b0 = BattleUtility.ConvertVector2ToInt(VVar23);
                        bVar4 = this_01.GetIsTouchInTile(local_b0);
                        if (!(bVar4))
                        {
                            uVar14_2 = (uVar14_2) + (1);
                            goto LAB_0173c28c;
                        }
                        iVar8 = this_01.GetCurrentMapTile(local_b0);
                        if ((0) < (iVar8))
                        {
                            if ((iVar8) == (10000))
                            {
                                uVar14_2 = (uVar14_2) + (1);
                                goto LAB_0173c28c;
                            }
                            pBVar9 = this_02.GetPawnByUID(iVar8, false);
                            GVar6 = pBVar9.GetPartyType();
                            VVar23 = local_b0;
                            if (!(EMALFJMOCNF))
                            {
                                if (DEIHGEOAJGE)
                                {
                                    if ((uVar5) != (3))
                                    {
                                        if ((uVar5) == (2))
                                        {
                                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                            if (GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                                            {
                                                uVar14_2 = (uVar14_2) + (1);
                                                goto LAB_0173c28c;
                                            }
                                        }
                                        else
                                        {
                                            if ((uVar5) != (1))
                                            {
                                                uVar14_2 = (uVar14_2) + (1);
                                                goto LAB_0173c28c;
                                            }
                                            GVar7 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar6);
                                            if (GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                                            {
                                                uVar14_2 = (uVar14_2) + (1);
                                                goto LAB_0173c28c;
                                            }
                                        }
                                        VVar23 = local_b0;
                                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                        if (bVar4)
                                        {
                                            uVar14_2 = (uVar14_2) + (1);
                                            goto LAB_0173c28c;
                                        }
                                        this_05.Add(local_b0);
                                        uVar14_2 = (uVar14_2) + (1);
                                        goto LAB_0173c28c;
                                    }
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (bVar4)
                                    {
                                        uVar14_2 = (uVar14_2) + (1);
                                        goto LAB_0173c28c;
                                    }
                                    fVar20 = local_b0.x;
                                    fVar21 = local_b0.y;
                                    fVar21 = (KOMIJCMCGKM.y) - (fVar21);
                                    if (((((0.0f) <= (fVar21)) && ((fVar21) < (1.0f)))))
                                    {
                                        fVar20 = KOMIJCMCGKM.x - fVar20;
                                        if (fVar20 < 1.0f)
                                        {
                                            uVar14_2 = (uVar14_2) + (1);
                                            goto LAB_0173c28c;
                                        }
                                    }
                                }
                                else
                                {
                                    VVar23 = local_b0;
                                    bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                                    if (bVar4)
                                    {
                                        uVar14_2 = (uVar14_2) + (1);
                                        goto LAB_0173c28c;
                                    }
                                }
                                this_05.Add(local_b0);
                                uVar14_2 = (uVar14_2) + (1);
                                goto LAB_0173c28c;
                            }
                        }
                        VVar23 = local_b0;
                        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, VVar23);
                        if (!(bVar4))
                        {
                            this_05.Add(local_b0);
                        }
                        iVar19 = (iVar19) + (1);
                    } while (true);
                }
                iVar16 = (iVar16) + (1);
                if ((iVar16) == (0xc))
                {
                    break;
                }
            } while (true);
        }
        if (DEIHGEOAJGE)
        {
            return this_05;
        }
        bVar4 = BattleUtility.ContainsattackRangeTileList(this_05, KOMIJCMCGKM);
        if (bVar4)
        {
            return this_05;
        }
        this_05.Add(KOMIJCMCGKM);
        return this_05;
    }


    public static List<BattlePawn> GetTargetListInRange(Vector2 KOMIJCMCGKM, GameDefine.EDIRECTION KDKICOPMFKN, EPARTY_TYPE KJOBEDEELDL, int FGGGBHAEMIN, bool OPONOCLGPBH, GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE DFJNGGIOHHO)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameDefine.EFRIEND_FOE_TYPE GVar3;
        int iVar4;
        List<Vector2> this_05;
        List<BattlePawn> KKKFKFCOAOM;
        Stage this_00;
        BattlePawnStatus this_01;
        TableManager this_02;
        BattlePartyManager pBVar5;
        List<BattlePawn> this_03;
        BattlePawn item;
        BattlePawn pBVar6;
        int index;
        int iVar8;
        float fVar9;
        float fVar10;
        Vector2 VVar11;
        CharacterAttackRangeTableStr GStack_c0;

        this_05 = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, KDKICOPMFKN, KJOBEDEELDL, FGGGBHAEMIN, OPONOCLGPBH, DMAOBFPEHBO, DFJNGGIOHHO, false, true);
        KKKFKFCOAOM = new();
        iVar8 = 0;
        while (true)
        {
            iVar4 = this_05.Count;
            if ((iVar4) <= (iVar8))
            {
                break;
            }
            this_00 = Stage.Instance;
            VVar11 = this_05[iVar8];
            iVar4 = this_00.GetCurrentMapTile(VVar11);
            if (((0) < (iVar4)) && ((iVar4) != (10000)))
            {
                pBVar5 = BattlePartyManager.Instance;
                pBVar6 = pBVar5.GetPawnByUID(iVar4, false);
                if (DFJNGGIOHHO == (ESKILL_TARGET_TYPE.MY_FRIEND_USER_ENEMY_PARTY_DEAD_MEMBER))
                {
                    this_01 = pBVar6.GetStatus();
                    iVar4 = this_01.GetHPValue_Current();
                    if ((iVar4) < (1))
                    {
                        GVar2 = pBVar6.GetPartyType();
                        GVar3 = BattleUtility.IsFriendOrFoe(KJOBEDEELDL, GVar2);
                        if (GVar3 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                        {
                            GVar2 = pBVar6.GetPartyType();
                            if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
                            {
                                GVar2 = pBVar6.GetPartyType();
                                if (GVar2 != (GameDefine.EPARTY_TYPE.ENEMY))
                                {
                                    iVar8 = (iVar8) + (1);
                                    continue;
                                }
                            }
                            bVar1 = KKKFKFCOAOM.Contains(pBVar6);
                            if (!(bVar1))
                            {
                                KKKFKFCOAOM.Add(pBVar6);
                            }
                        }
                    }
                }
                else
                {
                    bVar1 = pBVar6.IsDead();
                    if (!(bVar1))
                    {
                        bVar1 = KKKFKFCOAOM.Contains(pBVar6);
                        if (!(bVar1))
                        {
                            KKKFKFCOAOM.Add(pBVar6);
                        }
                    }
                }
            }
            iVar8 = (iVar8) + (1);
        }
        if (DMAOBFPEHBO == ESKILL_RANGE_TYPE.NONE || (int)DMAOBFPEHBO > 255)
        {
            this_02 = TableManager.Instance;
            GStack_c0 = this_02.GetAttackRangeTable((int)DMAOBFPEHBO);
            if ((GStack_c0.mAttackRangeTypeEnum) == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_JUMP)
            {
                pBVar5 = BattlePartyManager.Instance;
                this_03 = pBVar5.GetCurrentRoundAllPawnList(false);
                iVar8 = 0;
                BattlePawn item_00 = null;
                BattlePawn pMVar7 = null;
                while (true)
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (iVar8))
                    {
                        break;
                    }
                    pBVar6 = this_03[iVar8];
                    VVar11 = pBVar6.GetStandTile();
                    fVar9 = (KOMIJCMCGKM.x) - (VVar11.x);
                    fVar10 = (KOMIJCMCGKM.y) - (VVar11.y);
                    pMVar7 = this_03[iVar8];
                    if (((fVar10) < (0.0)) || (((1.0) <= (fVar10)) || (((fVar9) < (0.0)) || ((1.0) <= (fVar9)))))
                    {
                        bVar1 = KKKFKFCOAOM.Contains(pMVar7);
                        pMVar7 = item_00;
                        if (!(bVar1))
                        {
                            item = this_03[iVar8];
                            KKKFKFCOAOM.Add(item);
                        }
                    }
                    item_00 = pMVar7;
                    iVar8 = (iVar8) + (1);
                }
                bVar1 = item_00 != null;
                if (bVar1)
                {
                    bVar1 = KKKFKFCOAOM.Contains(item_00);
                    if (bVar1)
                    {
                        KKKFKFCOAOM.Remove(item_00);
                    }
                }
            }
        }
        if (DFJNGGIOHHO == ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_ME)
        {
            index = 0;
            while (true)
            {
                iVar4 = KKKFKFCOAOM.Count;
                if ((iVar4) <= (index))
                {
                    BattleUtility.SortPawnList_RealTimePvp(KKKFKFCOAOM);
                    return KKKFKFCOAOM;
                }
                pBVar6 = KKKFKFCOAOM[index];
                VVar11 = pBVar6.GetStandTile();
                bVar1 = VVar11 == KOMIJCMCGKM;
                if (bVar1)
                {
                    break;
                }
                index = (index) + (1);
            }
            if ((-(1)) < (index))
            {
                KKKFKFCOAOM.RemoveAt(index);
            }
        }
        BattleUtility.SortPawnList_RealTimePvp(KKKFKFCOAOM);
        return KKKFKFCOAOM;
    }


    public static GameDefine.EFRIEND_FOE_TYPE IsFriendOrFoe(EPARTY_TYPE FBKBDMKMEHE, EPARTY_TYPE OICJEJNOPHB)
    {
        GameDefine.EFRIEND_FOE_TYPE GVar1;

        switch (FBKBDMKMEHE)
        {
            case GameDefine.EPARTY_TYPE.NEUTRAL:
                GVar1 = GameDefine.EFRIEND_FOE_TYPE.FRIEND;
                if (FBKBDMKMEHE != OICJEJNOPHB)
                {
                    GVar1 = GameDefine.EFRIEND_FOE_TYPE.FOE;
                }
                return GVar1;
            case GameDefine.EPARTY_TYPE.USER:
            case GameDefine.EPARTY_TYPE.USER_FRIEND:
                if (OICJEJNOPHB == EPARTY_TYPE.NEUTRAL || OICJEJNOPHB == EPARTY_TYPE.ENEMY || OICJEJNOPHB == EPARTY_TYPE.ENEMY_FRIEND)
                    return EFRIEND_FOE_TYPE.FOE;
                else
                    return EFRIEND_FOE_TYPE.FRIEND;
            case GameDefine.EPARTY_TYPE.ENEMY:
            case GameDefine.EPARTY_TYPE.ENEMY_FRIEND:
                if (OICJEJNOPHB == EPARTY_TYPE.NEUTRAL || OICJEJNOPHB == EPARTY_TYPE.USER || OICJEJNOPHB == EPARTY_TYPE.USER_FRIEND)
                    return EFRIEND_FOE_TYPE.FOE;
                else
                    return EFRIEND_FOE_TYPE.FRIEND;
        }
        if (OICJEJNOPHB != (GameDefine.EPARTY_TYPE.NEUTRAL))
        {
            return GameDefine.EFRIEND_FOE_TYPE.NONE;
        }
        GVar1 = GameDefine.EFRIEND_FOE_TYPE.FRIEND;
        if (FBKBDMKMEHE != OICJEJNOPHB)
        {
            GVar1 = GameDefine.EFRIEND_FOE_TYPE.FOE;
        }
        return GVar1;
    }


    internal static Vector2 ConvertVector2ToInt(Vector2 IMPDMNPAFLN)
    {
        Vector2 local_18;

        local_18 = new(Mathf.FloorToInt(IMPDMNPAFLN.x), Mathf.FloorToInt(IMPDMNPAFLN.y));
        return local_18;
    }

    internal static Vector2 GetReversePosition(Vector2 COCDDHKLANB, GameDefine.MapTableStr KPDJLPLEEHP)
    {
        var s2 = KPDJLPLEEHP.mWidth;
        var s3 = KPDJLPLEEHP.mHeight;
        var s4 = -1.0f;
        COCDDHKLANB.x = s2 - COCDDHKLANB.x;
        COCDDHKLANB.y = s3 - COCDDHKLANB.y;
        COCDDHKLANB.x = COCDDHKLANB.x + s4;
        COCDDHKLANB.y = COCDDHKLANB.y + s4;
        return COCDDHKLANB;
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

    public static bool GetIsEqualTile(Vector2 MIMGGCNAINK, Vector2 MACPLHLJBKI)
    {
        float fVar1;
        float fVar2;

        fVar1 = (MACPLHLJBKI.x) - (MIMGGCNAINK.x);
        fVar2 = (MACPLHLJBKI.y) - (MIMGGCNAINK.y);
        return (((fVar2) < (1.0f)) && (((0.0f) <= (fVar1)) && ((fVar1) < (1.0f)))) && ((0.0f) <= (fVar2));
    }

    public static int SimulateRemainHP_ApplyDamage(BattlePawn MBNAGAINMGP, BattlePawn JKGLKJNPHNO, int CGJMPPHBDIJ, ref int LBIDILCLMFP)
    {
        int CKNCLBKBLOG;
        int iVar1;
        int iVar3;
        bool bVar4;
        ESPELL_TYPE sVar5;
        ESPELL_BASE_VALUE_TYPE bVar6;
        ESPELL_BASE_VALUE_TYPE bVar7;
        ESPELL_TYPE sVar8;
        ESPELL_CATEGORY_TYPE_02 sVar9;
        bool bVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        int iVar15;
        int iVar16;
        int iVar17;
        int iVar18;
        int iVar19;
        int iVar20;
        int iVar21;
        BattlePawnStatus pBVar22;
        BattlePartyManager this_02;
        BattleParty this_00;
        RandomClass this_01;
        List<BattlePawnSpellStr> pLVar23;
        TableManager pTVar24;
        int iVar26;
        int iVar27;
        int iVar28;
        int iVar29;
        int iVar30;
        int iVar31;
        ObscuredInt OVar32;
        GameTableDataStr GVar33;
        GameTableDataStr GVar34;
        int iStack_47c;
        SpellTableStr GStack_2a0;
        AppliedSpellStr GStack_258;
        ObscuredInt OStack_a0;
        int iStack_84;

        GStack_258 = new();
        OStack_a0 = 0;
        pBVar22 = JKGLKJNPHNO.GetStatus();
        iVar11 = pBVar22.GetHPValue_Current();
        bVar10 = JKGLKJNPHNO.IsAppliedSpell(GameDefine.ESPELL_TYPE.INVINCIBLE, false);
        if (bVar10)
        {
            OStack_a0 = 0;
        }
        else
        {
            var auStack_458 = MBNAGAINMGP.GetNormalSkill(CGJMPPHBDIJ, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this_02 = BattlePartyManager.Instance;
            iVar19 = MBNAGAINMGP.GetPartyUID();
            this_00 = this_02.GetPartyByUID(iVar19);
            iVar19 = this_00.GetCoopJoinPawnCount();
            if ((0) < (auStack_458.mTotalHitValue))
            {
                iVar28 = 0;
                if ((1) < (iVar19))
                {
                    iVar28 = (iVar19) + (-(1));
                }
                iVar27 = 0;
                do
                {
                    iVar30 = 0;
                    iStack_84 = 0;
                    bVar4 = false;
                    while (true)
                    {
                        pLVar23 = auStack_458.mSpellList[iVar27];
                        iVar19 = pLVar23.Count;
                        if ((iVar19) <= (iVar30))
                        {
                            break;
                        }
                        pLVar23 = auStack_458.mSpellList[iVar27];
                        var auStack_458_1 = pLVar23[iVar30];
                        iVar29 = auStack_458_1.mChangeValue01;
                        iVar26 = auStack_458_1.mChangeValue02;
                        sVar5 = auStack_458_1.mTypeEnum;
                        iVar19 = auStack_458_1.mTableID;
                        pTVar24 = TableManager.Instance;
                        GStack_2a0 = pTVar24.GetSpellTable(iVar19);
                        CKNCLBKBLOG = GStack_2a0.mTableID;
                        sVar9 = GStack_2a0.mCategoryTypeEnum02;
                        sVar8 = GStack_2a0.mTypeEnum;
                        bVar7 = GStack_2a0.mBaseValue02Enum;
                        bVar6 = GStack_2a0.mBaseValue01Enum;
                        GStack_258 = new();
                        GStack_258.mSourcePawnUID = MBNAGAINMGP.GetUID();
                        if ((sVar8) != ESPELL_TYPE.ADDITIONAL_DAMAGE)
                        {
                            CKNCLBKBLOG = iStack_84;
                        }
                        if ((sVar5) == ESPELL_TYPE.INVERSE_GROW_ATTACK_BY_BASE_VALUE)
                        {
                            iVar19 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar6, 1, true);
                            iVar20 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar7, 1, true);
                            iVar21 = Mathf.FloorToInt(10.0f);
                            iVar12 = Mathf.FloorToInt(((iVar26) + (iVar28)) * (1000.0f));
                            iVar19 = Mathf.FloorToInt((((iVar12) - ((iVar20) * ((iVar29) * (iVar21)))) * (iVar19)) * (0.001f));
                            iVar20 = Mathf.FloorToInt(10.0f);
                            iVar26 = (iVar20) * (iVar19);
                            iVar19 = Mathf.FloorToInt((iVar26) * (0.001f));
                            OVar32 = OStack_a0;
                            if ((sVar9) == ESPELL_CATEGORY_TYPE_02.SKIP_DAMAGE_CALCULATE_SOME)
                            {
                                iVar20 = OVar32;
                                iVar26 = (iVar20) + (iVar19);
                            }
                            else
                            {
                                if ((bVar4) || ((sVar8) == ESPELL_TYPE.PIERCING))
                                {
                                    var auStack_458_2 = JKGLKJNPHNO.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.PIERCING_DEFENSE_PERCENT);
                                    iVar20 = auStack_458_2.mSpellInfo.mChangeValue01;
                                    if ((auStack_458_2.mSpellInfo.mTableID) < (1))
                                    {
                                        iStack_47c = 0;
                                    }
                                    else
                                    {
                                        pBVar22 = JKGLKJNPHNO.GetStatus();
                                        iVar21 = pBVar22.GetDefenseValue_Current();
                                        iStack_47c = BattleUtility.CalculatePercent(iVar21, iVar20);
                                    }
                                }
                                else
                                {
                                    pBVar22 = JKGLKJNPHNO.GetStatus();
                                    iStack_47c = pBVar22.GetDefenseValue_Current();
                                }
                                iVar20 = MBNAGAINMGP.GetAppliedSpellCount();
                                if ((iVar20) < (1))
                                {
                                    iVar29 = 0;
                                    iVar26 = 0;
                                }
                                else
                                {
                                    iVar26 = 0;
                                    iVar29 = 0;
                                    iVar18 = 0;
                                    do
                                    {
                                        var auStack_458_2 = MBNAGAINMGP.GetAppliedSpell(iVar18);
                                        iVar1 = auStack_458_2.mSpellInfo.mChangeValue01;
                                        sVar5 = auStack_458_2.mSpellInfo.mTypeEnum;
                                        if ((auStack_458_2.mSpellInfo.mTypeEnum) == ESPELL_TYPE.SOURCE_DAMAGE_UP_2)
                                        {
                                            iVar26 = (auStack_458_2.mSpellInfo.mChangeValue01) + (iVar26);
                                        }
                                        else if ((auStack_458_2.mSpellInfo.mTypeEnum) == ESPELL_TYPE.SOURCE_DAMAGE_UP_BOSS)
                                        {
                                            bVar10 = JKGLKJNPHNO.GetIsBoss();
                                            iVar3 = iVar1;
                                            if (!(bVar10))
                                            {
                                                iVar3 = 0;
                                            }
                                            iVar26 = (iVar26) + (iVar3);
                                        }
                                        else if (auStack_458_2.mSpellInfo.mTypeEnum == ESPELL_TYPE.SOURCE_DAMAGE_UP)
                                        {
                                            iVar26 = (auStack_458_2.mSpellInfo.mChangeValue01) + (iVar26);
                                        }
                                        iVar18 = (iVar18) + (1);
                                        if ((sVar5) != ESPELL_TYPE.SOURCE_DAMAGE_DOWN)
                                        {
                                            iVar1 = 0;
                                        }
                                        iVar29 = (iVar29) + (iVar1);
                                    } while ((iVar20) != (iVar18));
                                }
                                pTVar24 = TableManager.Instance;
                                bVar10 = pTVar24.IsBlockedFunctionControl("201_7_4");
                                if (!(bVar10))
                                {
                                    iVar20 = MBNAGAINMGP.GetAddStatBySuddenDeath();
                                    iVar26 = (iVar20) + (iVar26);
                                }
                                iVar20 = Mathf.FloorToInt(1000.0f);
                                iVar21 = Mathf.FloorToInt(10.0f);
                                iVar12 = Mathf.FloorToInt(10.0f);
                                pBVar22 = MBNAGAINMGP.GetStatus();
                                iVar13 = pBVar22.GetCriticalRate_Current();
                                iVar13 = UtilityClass.CheckMinMax_Rate(iVar13);
                                pBVar22 = JKGLKJNPHNO.GetStatus();
                                iVar14 = pBVar22.GetCriticalDefenseRate_Current();
                                iVar14 = UtilityClass.CheckMinMax_Rate(iVar14);
                                iVar13 = UtilityClass.CheckMinMax_Rate((iVar13) - (iVar14));
                                this_01 = RandomClass.Instance;
                                iVar14 = this_01.Random_BaseInt(0, 100, false);
                                bVar10 = JKGLKJNPHNO.IsAppliedSpell(GameDefine.ESPELL_TYPE.IGNORE_CRITICAL, false);
                                if (((iVar13) <= (iVar14)) || (bVar10))
                                {
                                    iVar18 = Mathf.FloorToInt(1000.0f);
                                }
                                else
                                {
                                    pBVar22 = JKGLKJNPHNO.GetStatus();
                                    iVar13 = pBVar22.GetCriticalDamageDecreaseRate_Current();
                                    iVar14 = Mathf.FloorToInt(1000.0f);
                                    pBVar22 = MBNAGAINMGP.GetStatus();
                                    iVar15 = pBVar22.GetCriticalDamageRate_Current();
                                    iVar15 = UtilityClass.CheckMinMax_CriticalDamageRate(iVar15);
                                    iVar16 = Mathf.FloorToInt(10.0f);
                                    iVar13 = UtilityClass.CheckMinMax_CriticalDamageRate(iVar13);
                                    iVar17 = Mathf.FloorToInt(10.0f);
                                    iVar18 = ((iVar14) + ((iVar16) * (iVar15))) - ((iVar17) * (iVar13));
                                }
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927c1, 0);
                                pTVar24 = TableManager.Instance;
                                GVar33 = pTVar24.GetGameInfo(0x927de, 0);
                                iVar31 = GVar34.mValue01;
                                iVar1 = (iStack_47c) + (GVar33.mValue01);
                                iVar3 = 0;
                                if ((iVar1) != (0))
                                {
                                    iVar3 = ((iStack_47c) * (GVar33.mValue01)) / (iVar1);
                                }
                                iVar13 = Mathf.FloorToInt(((iVar31) / (float)((iVar3) + (iVar31))) * (1000.0f));
                                OVar32 = OStack_a0;
                                iVar14 = OVar32;
                                iVar19 = Mathf.FloorToInt(((((iVar20) + ((iVar21) * (iVar26))) - ((iVar12) * (iVar29))) * (iVar19)) * (0.001f));
                                iVar19 = Mathf.FloorToInt(((iVar19) * (iVar13)) * (0.001f));
                                iVar19 = Mathf.FloorToInt(((iVar19) * (iVar18)) * (0.001f));
                                OStack_a0 = (iVar19) + (iVar14);
                                if ((CKNCLBKBLOG) < (1))
                                {
                                    goto LAB_01746558;
                                }
                                pTVar24 = TableManager.Instance;
                                var auStack_458_3 = pTVar24.GetSpellTable(CKNCLBKBLOG);
                                iVar29 = auStack_458_3.mChangeValue02;
                                iVar26 = auStack_458_3.mChangeValue01;
                                bVar6 = auStack_458_3.mBaseValue02Enum;
                                iVar19 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, auStack_458_3.mBaseValue01Enum, 0, true);
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927eb, 0);
                                iVar19 = Mathf.Min(iVar19, GVar34.mValue01);
                                iVar20 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar6, 0, true);
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927eb, 0);
                                iVar20 = Mathf.Min(iVar20, GVar34.mValue01);
                                iVar21 = Mathf.FloorToInt((iVar31) * (0.01f));
                                iVar12 = Mathf.FloorToInt(iVar3);
                                iVar18 = 0;
                                if (((iVar12) + (iVar31)) != (0))
                                {
                                    iVar18 = ((iVar29) * ((iVar26) * ((iVar19) * ((iVar20) * (iVar21))))) / ((iVar12) + (iVar31));
                                }
                                iVar19 = Mathf.FloorToInt(iVar18);
                                OVar32 = OStack_a0;
                                iVar20 = OVar32;
                                iVar26 = (iVar20) + (iVar19);
                            }
                            OStack_a0 = iVar26;
                        }
                        else if (sVar5 == ESPELL_TYPE.GROW_ATTACK_BY_BASE_VALUE)
                        {
                            iVar19 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar6, 1, true);
                            iVar20 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar7, 1, true);
                            iVar21 = Mathf.FloorToInt(10.0f);
                            iVar26 = (iVar29) * (((iVar26) + (iVar28)) * ((iVar19) * ((iVar20) * (iVar21))));
                            iVar19 = Mathf.FloorToInt((iVar26) * (0.001f));
                            OVar32 = OStack_a0;
                            if ((sVar9) == ESPELL_CATEGORY_TYPE_02.SKIP_DAMAGE_CALCULATE_SOME)
                            {
                                iVar20 = OVar32;
                                iVar26 = (iVar20) + (iVar19);
                            }
                            else
                            {
                                if ((bVar4) || ((sVar8) == ESPELL_TYPE.PIERCING))
                                {
                                    var auStack_458_2 = JKGLKJNPHNO.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.PIERCING_DEFENSE_PERCENT);
                                    iVar20 = auStack_458_2.mSpellInfo.mChangeValue01;
                                    if ((auStack_458_2.mSpellInfo.mTableID) < (1))
                                    {
                                        iStack_47c = 0;
                                    }
                                    else
                                    {
                                        pBVar22 = JKGLKJNPHNO.GetStatus();
                                        iVar21 = pBVar22.GetDefenseValue_Current();
                                        iStack_47c = BattleUtility.CalculatePercent(iVar21, iVar20);
                                    }
                                }
                                else
                                {
                                    pBVar22 = JKGLKJNPHNO.GetStatus();
                                    iStack_47c = pBVar22.GetDefenseValue_Current();
                                }
                                iVar20 = MBNAGAINMGP.GetAppliedSpellCount();
                                if ((iVar20) < (1))
                                {
                                    iVar29 = 0;
                                    iVar26 = 0;
                                }
                                else
                                {
                                    iVar26 = 0;
                                    iVar29 = 0;
                                    iVar18 = 0;
                                    do
                                    {
                                        var auStack_458_2 = MBNAGAINMGP.GetAppliedSpell(iVar18);
                                        iVar1 = auStack_458_2.mSpellInfo.mChangeValue01;
                                        sVar5 = auStack_458_2.mSpellInfo.mTypeEnum;
                                        if ((auStack_458_2.mSpellInfo.mTypeEnum) == ESPELL_TYPE.SOURCE_DAMAGE_UP_2)
                                        {
                                            iVar26 = (auStack_458_2.mSpellInfo.mChangeValue01) + (iVar26);
                                        }
                                        else if ((auStack_458_2.mSpellInfo.mTypeEnum) == ESPELL_TYPE.SOURCE_DAMAGE_UP_BOSS)
                                        {
                                            bVar10 = JKGLKJNPHNO.GetIsBoss();
                                            iVar3 = iVar1;
                                            if (!(bVar10))
                                            {
                                                iVar3 = 0;
                                            }
                                            iVar26 = (iVar26) + (iVar3);
                                        }
                                        else if (auStack_458_2.mSpellInfo.mTypeEnum == ESPELL_TYPE.SOURCE_DAMAGE_UP)
                                        {
                                            iVar26 = (auStack_458_2.mSpellInfo.mChangeValue01) + (iVar26);
                                        }
                                        iVar18 = (iVar18) + (1);
                                        if ((sVar5) != ESPELL_TYPE.SOURCE_DAMAGE_DOWN)
                                        {
                                            iVar1 = 0;
                                        }
                                        iVar29 = (iVar29) + (iVar1);
                                    } while ((iVar20) != (iVar18));
                                }
                                pTVar24 = TableManager.Instance;
                                bVar10 = pTVar24.IsBlockedFunctionControl("201_7_4");
                                if (!(bVar10))
                                {
                                    iVar20 = MBNAGAINMGP.GetAddStatBySuddenDeath();
                                    iVar26 = (iVar20) + (iVar26);
                                }
                                iVar20 = Mathf.FloorToInt(1000.0f);
                                iVar21 = Mathf.FloorToInt(10.0f);
                                iVar12 = Mathf.FloorToInt(10.0f);
                                pBVar22 = MBNAGAINMGP.GetStatus();
                                iVar13 = pBVar22.GetCriticalRate_Current();
                                iVar13 = UtilityClass.CheckMinMax_Rate(iVar13);
                                pBVar22 = JKGLKJNPHNO.GetStatus();
                                iVar14 = pBVar22.GetCriticalDefenseRate_Current();
                                iVar14 = UtilityClass.CheckMinMax_Rate(iVar14);
                                iVar13 = UtilityClass.CheckMinMax_Rate((iVar13) - (iVar14));
                                this_01 = RandomClass.Instance;
                                iVar14 = this_01.Random_BaseInt(0, 100, false);
                                bVar10 = JKGLKJNPHNO.IsAppliedSpell(GameDefine.ESPELL_TYPE.IGNORE_CRITICAL, false);
                                if (((iVar13) <= (iVar14)) || (bVar10))
                                {
                                    iVar18 = Mathf.FloorToInt(1000.0f);
                                }
                                else
                                {
                                    pBVar22 = JKGLKJNPHNO.GetStatus();
                                    iVar13 = pBVar22.GetCriticalDamageDecreaseRate_Current();
                                    iVar14 = Mathf.FloorToInt(1000.0f);
                                    pBVar22 = MBNAGAINMGP.GetStatus();
                                    iVar15 = pBVar22.GetCriticalDamageRate_Current();
                                    iVar15 = UtilityClass.CheckMinMax_CriticalDamageRate(iVar15);
                                    iVar16 = Mathf.FloorToInt(10.0f);
                                    iVar13 = UtilityClass.CheckMinMax_CriticalDamageRate(iVar13);
                                    iVar17 = Mathf.FloorToInt(10.0f);
                                    iVar18 = ((iVar14) + ((iVar16) * (iVar15))) - ((iVar17) * (iVar13));
                                }
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927c1, 0);
                                pTVar24 = TableManager.Instance;
                                GVar33 = pTVar24.GetGameInfo(0x927de, 0);
                                iVar31 = GVar34.mValue01;
                                iVar1 = (iStack_47c) + (GVar33.mValue01);
                                iVar3 = 0;
                                if ((iVar1) != (0))
                                {
                                    iVar3 = ((iStack_47c) * (GVar33.mValue01)) / (iVar1);
                                }
                                iVar13 = Mathf.FloorToInt(((iVar31) / (float)((iVar3) + (iVar31))) * (1000.0f));
                                OVar32 = OStack_a0;
                                iVar14 = OVar32;
                                iVar19 = Mathf.FloorToInt(((((iVar20) + ((iVar21) * (iVar26))) - ((iVar12) * (iVar29))) * (iVar19)) * (0.001f));
                                iVar19 = Mathf.FloorToInt(((iVar19) * (iVar13)) * (0.001f));
                                iVar19 = Mathf.FloorToInt(((iVar19) * (iVar18)) * (0.001f));
                                OStack_a0 = (iVar19) + (iVar14);
                                if ((CKNCLBKBLOG) < (1))
                                {
                                    goto LAB_01746558;
                                }
                                pTVar24 = TableManager.Instance;
                                var auStack_458_3 = pTVar24.GetSpellTable(CKNCLBKBLOG);
                                iVar29 = auStack_458_3.mChangeValue02;
                                iVar26 = auStack_458_3.mChangeValue01;
                                bVar6 = auStack_458_3.mBaseValue02Enum;
                                iVar19 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, auStack_458_3.mBaseValue01Enum, 0, true);
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927eb, 0);
                                iVar19 = Mathf.Min(iVar19, GVar34.mValue01);
                                iVar20 = JKGLKJNPHNO.GetBaseValue(ref GStack_258, bVar6, 0, true);
                                pTVar24 = TableManager.Instance;
                                GVar34 = pTVar24.GetGameInfo(0x927eb, 0);
                                iVar20 = Mathf.Min(iVar20, GVar34.mValue01);
                                iVar21 = Mathf.FloorToInt((iVar31) * (0.01f));
                                iVar12 = Mathf.FloorToInt(iVar3);
                                iVar18 = 0;
                                if (((iVar12) + (iVar31)) != (0))
                                {
                                    iVar18 = ((iVar29) * ((iVar26) * ((iVar19) * ((iVar20) * (iVar21))))) / ((iVar12) + (iVar31));
                                }
                                iVar19 = Mathf.FloorToInt(iVar18);
                                OVar32 = OStack_a0;
                                iVar20 = OVar32;
                                iVar26 = (iVar20) + (iVar19);
                            }
                            OStack_a0 = iVar26;
                        }
                    LAB_01746558:
                        iVar30 = (iVar30) + (1);
                        iStack_84 = CKNCLBKBLOG;
                        bVar4 = (bVar4) || ((sVar8) == ESPELL_TYPE.PIERCING);
                    }
                    iVar27 = (iVar27) + (1);
                } while ((iVar27) != (auStack_458.mTotalHitValue));
            }
        }
        OVar32 = OStack_a0;
        iVar19 = OVar32;
        if ((-(1)) < (iVar19))
        {
            iVar19 = JKGLKJNPHNO.GetAppliedSpellCount();
            if ((iVar19) < (1))
            {
                iVar27 = 0;
                iVar28 = 0;
            }
            else
            {
                iVar28 = 0;
                iVar27 = 0;
                iVar30 = 0;
                do
                {
                    var auStack_458 = JKGLKJNPHNO.GetAppliedSpell(iVar30);
                    iVar26 = auStack_458.mSpellInfo.mChangeValue01;
                    sVar5 = auStack_458.mSpellInfo.mTypeEnum;
                    if ((auStack_458.mSpellInfo.mTypeEnum) == ESPELL_TYPE.TARGET_DAMAGE_UP_BOSS)
                    {
                        bVar10 = JKGLKJNPHNO.GetIsBoss();
                        iVar29 = iVar26;
                        if (!(bVar10))
                        {
                            iVar29 = 0;
                        }
                        iVar28 = (iVar28) + (iVar29);
                    }
                    else if (auStack_458.mSpellInfo.mTypeEnum == ESPELL_TYPE.TARGET_DAMAGE_UP)
                    {
                        iVar28 = (auStack_458.mSpellInfo.mChangeValue01) + (iVar28);
                    }
                    iVar30 = (iVar30) + (1);
                    if ((sVar5) != ESPELL_TYPE.TARGET_DAMAGE_DOWN)
                    {
                        iVar26 = 0;
                    }
                    iVar27 = (iVar27) + (iVar26);
                } while ((iVar19) != (iVar30));
            }
            iVar19 = Mathf.FloorToInt(10.0f);
            iVar20 = Mathf.FloorToInt(10.0f);
            pTVar24 = TableManager.Instance;
            GVar34 = pTVar24.GetGameInfo(0x927f2, 0);
            iVar21 = Mathf.FloorToInt(10.0f);
            iVar20 = Mathf.Min((iVar20) * (iVar27), (iVar21) * (GVar34.mValue01));
            iVar19 = Mathf.Max(((iVar19) * (iVar28)) - (iVar20), -(1000));
            OVar32 = OStack_a0;
            iVar20 = OVar32;
            iVar21 = Mathf.FloorToInt(1000.0f);
            OVar32 = ((iVar21) + (iVar19)) * (iVar20);
            iVar19 = OVar32;
            iVar19 = Mathf.FloorToInt((iVar19) * (0.001f));
            OStack_a0 = iVar19;
            iVar19 = OStack_a0;
            iVar19 = JKGLKJNPHNO.CalculateAdditionalDamageBySpellType(iVar19, GameDefine.ESPELL_TYPE.NONE);
            OStack_a0 = iVar19;
            iVar19 = OStack_a0;
            LBIDILCLMFP = iVar19;
            JKGLKJNPHNO.CalculateDamage_BossShield(ref OStack_a0, false, true, GameDefine.ESPELL_TYPE.NONE);
            iVar19 = JKGLKJNPHNO.GetShieldHP();
            bVar10 = JKGLKJNPHNO.IsAppliedSpell(GameDefine.ESPELL_TYPE.PATIENCE, false);
            OVar32 = OStack_a0;
            if (bVar10)
            {
                iVar20 = OVar32;
                if (((iVar19) + (iVar11)) <= (iVar20))
                {
                    OStack_a0 = (iVar19) + ((iVar11) + (-(1)));
                }
            }
            OVar32 = OStack_a0;
            iVar20 = (OVar32);
            OVar32 = OStack_a0;
            if (((iVar19) - (iVar20)) < (1))
            {
                iVar20 = (OVar32);
                iVar11 = ((iVar19) + (iVar11)) - (iVar20);
            }
            else
            {
                //ObscuredInt.op_Implicit_1(OVar32);
                // TODO: probably iVar11 = OVar32;
            }
        }
        return iVar11;
    }

    public static int ComparePawnSlotLow(BattlePawn PCOADJCPOEN, BattlePawn EDCIMDLOCGM)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        iVar2 = PCOADJCPOEN.GetSlotNumber();
        iVar3 = EDCIMDLOCGM.GetSlotNumber();
        iVar1 = -(1);
        if ((iVar3) <= (iVar2))
        {
            iVar1 = 1;
        }
        return iVar1;
    }

    public static bool ContainsattackRangeTileList(List<Vector2> HOANMGJKHFM, Vector2 COCDDHKLANB)
    {
        int iVar1;
        int index;
        float fVar2;
        Vector2 VVar3;

        fVar2 = COCDDHKLANB.x;
        index = 0;
        do
        {
            iVar1 = HOANMGJKHFM.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            VVar3 = HOANMGJKHFM[index];
            fVar2 = VVar3.x;
            if ((fVar2) == (COCDDHKLANB.x))
            {
                VVar3 = HOANMGJKHFM[index];
                fVar2 = VVar3.x;
                if ((VVar3.y) == (COCDDHKLANB.y))
                {
                    return true;
                }
            }
            index = (index) + (1);
        } while (true);
    }
}