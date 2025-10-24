using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_Damage : BattlePawnState
{
    private bool HKJMHHHHCDN;

    public BattlePawnState_Damage(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.DAMAGE;
        this.HKJMHHHHCDN = false;
    }

    public override void InnerTickState()
    {
        BattlePawn pBVar1;
        bool auVar2;
        pBVar1 = this.PODKGCPKEGF;
        auVar2 = pBVar1.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.DAMAGE);
        if (auVar2 && ((this.HKJMHHHHCDN) == (false)))
        {
            this.DoEnd_DamageAni();
            return;
        }
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        bool bVar1;
        int AGPPIFAPBJM;
        BattlePartyManager pBVar2;

        if ((this.HKJMHHHHCDN) == (false))
        {
            pBVar2 = BattlePartyManager.Instance;
            bVar1 = pBVar2.IsRealFinalHit();
            if (bVar1)
            {
                pBVar2 = BattlePartyManager.Instance;
                AGPPIFAPBJM = this.PODKGCPKEGF.GetPartyUID();
                bVar1 = pBVar2.IsEnableTurnParty(AGPPIFAPBJM);
                if ((bVar1) || ((this.ECJODJCOKML.mSpellCategoryType02Enum) == (ESPELL_CATEGORY_TYPE_02.ATTACK)))
                {
                    this.PODKGCPKEGF.NotifyEnd_DamageAction_Damage(true, false);
                    return;
                }
            }
        }
        return;
    }

    public override void InnerBeginState()
    {
        int iVar1;
        ESPELL_TEXT_SHOW_TYPE bVar2;
        bool bVar11;
        int iVar12;
        BattlePartyManager pBVar13;
        BattlePawn pBVar14;
        BattleRule pBVar15;
        TableManager pTVar16;
        UI_Battle pUVar17;
        Dictionary<int, int> pDVar18;
        bool uVar19;
        GameDefine.ESKILL_DIVIDE_TYPE KDIONFLLCFM;
        SpellTableStr JKAPBKMDFHI;
        DamageStr OHHLEPDKMCN;
        DamageStr OHHLEPDKMCN_00;
        BattlePawn pBVar20;
        Vector3 OPJNNAHODAA;
        DamageStr GStack_578;
        SpellTableStr auStack_530;
        DamageStr GStack_4e8;
        SpellTableStr auStack_4a0;
        DamageStr GStack_458;
        BattlePawnSkillStr auStack_290;
        SpellTableStr auStack_290_spell;
        SpellTableStr uStack_140;
        SpellTableStr uStack_390;
        DamageStr uStack_390_damage;
        DamageStr auStack_2d8;
        SpellTableStr auStack_c8;
        SpellTableStr GStack_320;
        SpellTableStr auStack_410;
        Dictionary<int, int>.Enumerator auStack_290_enum;

        OHHLEPDKMCN_00 = this.ECJODJCOKML;
        iVar1 = OHHLEPDKMCN_00.mSourcePawnUID;
        this.HKJMHHHHCDN = false;
        if ((0) < (iVar1))
        {
            pBVar13 = BattlePartyManager.Instance;
            pBVar14 = pBVar13.GetPawnByUID(this.ECJODJCOKML.mSkillPawnUID, true);
            bVar11 = pBVar14 != null;
            if (bVar11)
            {
                if ((this.ECJODJCOKML.mIsRealCoopAttack) == (false))
                {
                    if ((this.ECJODJCOKML.mIsPassiveSkill) == (false))
                    {
                        KDIONFLLCFM = GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE;
                    }
                    else
                    {
                        KDIONFLLCFM = GameDefine.ESKILL_DIVIDE_TYPE.ALL;
                    }
                    auStack_290 = pBVar14.GetNormalSkill(this.ECJODJCOKML.mSkillIndex, KDIONFLLCFM);
                }
                else
                {
                    auStack_290 = pBVar14.GetCoopAttackSkill();
                }
                if (((auStack_290.mTypeEnum) == ESKILL_TYPE.DAMAGE) && ((this.ECJODJCOKML.mSpellTypeEnum) != ESPELL_TYPE.KEEP_DAMAGE))
                {
                    pBVar20 = this.PODKGCPKEGF;
                    bVar11 = pBVar20 != null;
                    if (bVar11)
                    {
                        pBVar20 = this.PODKGCPKEGF;
                        OPJNNAHODAA = pBVar14.GetCurrentPosition();
                        pBVar20.LookAtPosition(OPJNNAHODAA, false);
                    }
                }
            }
        }
        if ((this.ECJODJCOKML.mIsRealCoopAttack) == (false))
        {
            if ((this.ECJODJCOKML.mSpellTableID) < (1))
            {
                goto LAB_01e05678;
            }
            pTVar16 = TableManager.Instance;
            auStack_290_spell = pTVar16.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            bVar2 = auStack_290_spell.mTextShowTypeEnum_WhenDamageState;
            uStack_140 = auStack_290_spell;
            pUVar17 = UI_Battle.Instance;
            uStack_390 = uStack_140;
            pBVar14 = this.PODKGCPKEGF;
            iVar12 = Inlined.FUN_01a25f04(OHHLEPDKMCN_00);
            auStack_2d8 = OHHLEPDKMCN_00;
            auStack_4a0 = uStack_390;
            auStack_4a0.mTextShowTypeEnum_WhenDamageState = bVar2;
            GStack_4e8 = auStack_2d8;
            JKAPBKMDFHI = auStack_4a0;
            OHHLEPDKMCN = GStack_4e8;
        }
        else
        {
            pBVar15 = BattleRule.Instance;
            bVar11 = pBVar15.IsLastCoopAttacker(OHHLEPDKMCN_00.mSourcePawnUID);
            if (bVar11)
            {
                pTVar16 = TableManager.Instance;
                auStack_290_spell = pTVar16.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                auStack_c8 = auStack_290_spell;
                if ((this.ECJODJCOKML.mIsShareDamage) == (false))
                {
                    pBVar15 = BattleRule.Instance;
                    iVar12 = pBVar15.GetCoopOverlapDamage();
                }
                else
                {
                    pBVar15 = BattleRule.Instance;
                    iVar12 = pBVar15.GetCoopOverlapShareDamage();
                }
                this.ECJODJCOKML.mDamageValue = iVar12;
                pUVar17 = UI_Battle.Instance;
                pBVar14 = this.PODKGCPKEGF;
                auStack_290_spell = auStack_c8;
                iVar12 = Inlined.FUN_01a25f04(OHHLEPDKMCN_00);
                auStack_2d8 = OHHLEPDKMCN_00;
                GStack_320 = auStack_290_spell;
                uStack_390_damage = auStack_2d8;
                pUVar17.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar14, GStack_320, iVar12, uStack_390_damage);
                pBVar13 = BattlePartyManager.Instance;
                pBVar14 = pBVar13.GetPawnByUID(OHHLEPDKMCN_00.mSourcePawnUID, true);
                bVar11 = pBVar14 != null;
                if (bVar11)
                {
                    pBVar14.ShowProvocationInfo(-(1), -(1), true);
                }
                goto LAB_01e05678;
            }
            if ((this.ECJODJCOKML.mSpellTableID) < (1))
            {
                goto LAB_01e05678;
            }
            pTVar16 = TableManager.Instance;
            auStack_290_spell = pTVar16.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            bVar2 = auStack_290_spell.mTextShowTypeEnum_WhenDamageState;
            uStack_140 = auStack_290_spell;
            auStack_410 = uStack_140;
            pUVar17 = UI_Battle.Instance;
            pBVar14 = this.PODKGCPKEGF;
            iVar12 = Inlined.FUN_01a25f04(OHHLEPDKMCN_00);
            auStack_2d8 = OHHLEPDKMCN_00;
            GStack_458 = auStack_2d8;
            JKAPBKMDFHI = auStack_410;
            OHHLEPDKMCN = GStack_458;
        }
        pUVar17.ShowSpellTextByShowType(bVar2, pBVar14, JKAPBKMDFHI, iVar12, OHHLEPDKMCN);
    LAB_01e05678:
        pDVar18 = this.ECJODJCOKML.mShowSpellTextDictionary;
        if ((pDVar18) == (null))
        {
            LogClass.DebugLogError("mDamage.mShowSpellTextDictionary is null", null);
        }
        else
        {
            auStack_290_enum = pDVar18.GetEnumerator();
            var pDStack_190 = auStack_290_enum;
            uVar19 = pDStack_190.MoveNext();
            while (uVar19)
            {
                pTVar16 = TableManager.Instance;
                var uStack_1e8 = pDStack_190.Current;
                iVar12 = uStack_1e8.Key;
                auStack_290_spell = pTVar16.GetSpellTable(iVar12);
                bVar2 = auStack_290_spell.mTextShowTypeEnum_WhenDamageState;
                pUVar17 = UI_Battle.Instance;
                uStack_390 = auStack_290_spell;
                iVar12 = Inlined.FUN_01a25f04(OHHLEPDKMCN_00);
                auStack_2d8 = OHHLEPDKMCN_00;
                pBVar14 = PODKGCPKEGF;
                auStack_530 = uStack_390;
                GStack_578 = auStack_2d8;
                pUVar17.ShowSpellTextByShowType(bVar2, pBVar14, auStack_530, iVar12, GStack_578);
                uVar19 = pDStack_190.MoveNext();
            }
        }
        pBVar14 = this.PODKGCPKEGF;
        bVar11 = pBVar14 != null;
        if (bVar11)
        {
            this.PODKGCPKEGF.ChangeBrightness();
            this.PODKGCPKEGF.PlayDamageEffect(OHHLEPDKMCN_00);
            bVar11 = this.PODKGCPKEGF.GetIsPlayDamageAni();
            if (bVar11)
            {
                this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.DAMAGE, true, 0, 0.0f);
            }
            else
            {
                this.DoEnd_DamageAni();
            }
        }
        return;
    }

    public void DoEnd_DamageAni()
    {
        short sVar1;
        bool bVar2;
        int AGPPIFAPBJM;
        BattlePartyManager pBVar3;
        BattleRule this_00;

        this.HKJMHHHHCDN = true;
        this.PODKGCPKEGF.PlayStandAnimationFromDamageState();
        pBVar3 = BattlePartyManager.Instance;
        bVar2 = pBVar3.IsRealFinalHit();
        if (bVar2)
        {
            pBVar3 = BattlePartyManager.Instance;
            AGPPIFAPBJM = this.PODKGCPKEGF.GetPartyUID();
            bVar2 = pBVar3.IsEnableTurnParty(AGPPIFAPBJM);
            if (((bVar2) || ((ECJODJCOKML.mSpellCategoryType02Enum) == ESPELL_CATEGORY_TYPE_02.SKIP_DAMAGE_CALCULATE_SOME) || ((ECJODJCOKML.mSpellCategoryType02Enum) == (ESPELL_CATEGORY_TYPE_02.ATTACK))))
            {
                this.PODKGCPKEGF.NotifyEnd_DamageAction_Damage(true, true);
            }
            this_00 = BattleRule.Instance;
            this_00.NotifyActionEnd_ReduceSpellKeepTurn(this.PODKGCPKEGF);
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }
}