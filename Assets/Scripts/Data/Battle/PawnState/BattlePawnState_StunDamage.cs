using System.Collections.Generic;
using System;
using static GameDefine;

public class BattlePawnState_StunDamage : BattlePawnState_Stun
{
    public BattlePawnState_StunDamage(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = EBATTLE_PAWN_STATE.STUN_DAMAGE;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }

    public override void InnerBeginState()
    {
        DamageStr OHHLEPDKMCN;
        ESPELL_TEXT_SHOW_TYPE bVar2;
        bool bVar3;
        int iVar4;
        BattleRule pBVar5;
        TableManager pTVar6;
        UI_Battle pUVar7;
        BattlePartyManager pBVar8;
        BattlePawnStatus pBVar9;
        bool uVar10;
        BattlePawn pBVar11;
        Dictionary<int, int> pDVar12;
        BattlePawn ppBVar13;
        DamageStr GStack_5f8;
        DamageStr GStack_568;
        DamageStr GStack_4d8;
        DamageStr GStack_448;
        SpellTableStr pDStack_400;
        DamageStr GStack_360;
        SpellTableStr GStack_318;
        SpellTableStr auStack_288;
        DamageStr uStack_2d0;
        Dictionary<int, int>.Enumerator auStack_288_en;
        Dictionary<int, int>.Enumerator pDStack_1a0;
        BattlePawn.Damage_EachTurnStr auStack_288_det;

        base.InnerBeginState();
        OHHLEPDKMCN = this.ECJODJCOKML;
        if ((this.ECJODJCOKML.mIsRealCoopAttack) == (false))
        {
            if ((this.ECJODJCOKML.mIsFinalHit) != (false))
            {
                pBVar9 = this.PODKGCPKEGF.GetStatus();
                iVar4 = pBVar9.GetHPValue_Current();
                if ((iVar4) < (1))
                {
                    goto LAB_01e0e7d0;
                }
            }
            if ((0) < (this.ECJODJCOKML.mSpellTableID))
            {
                pTVar6 = TableManager.Instance;
                auStack_288 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                bVar2 = auStack_288.mTextShowTypeEnum_WhenDamageState;
                var pDStack_f0 = auStack_288;
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                var pDStack_380 = pDStack_f0;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                uStack_2d0 = OHHLEPDKMCN;
                pDStack_400 = pDStack_380;
                GStack_448 = uStack_2d0;
                pUVar7.ShowSpellTextByShowType(bVar2, pBVar11, pDStack_400, iVar4, GStack_448);
            }
            pDVar12 = this.ECJODJCOKML.mShowSpellTextDictionary;
            auStack_288_en = pDVar12.GetEnumerator();
            var pDStack_d0 = auStack_288_en;
            uVar10 = pDStack_d0.MoveNext();
            while (uVar10)
            {
                pTVar6 = TableManager.Instance;
                var uStack_178 = pDStack_d0.Current;
                iVar4 = uStack_178.Key;
                auStack_288 = pTVar6.GetSpellTable(iVar4);
                bVar2 = auStack_288.mTextShowTypeEnum_WhenDamageState;
                var pDStack_140 = auStack_288;
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                var pDStack_380 = pDStack_140;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                uStack_2d0 = OHHLEPDKMCN;
                var pDStack_490 = pDStack_380;
                GStack_4d8 = uStack_2d0;
                pUVar7.ShowSpellTextByShowType(bVar2, pBVar11, pDStack_490, iVar4, GStack_4d8);
                uVar10 = pDStack_d0.MoveNext();
            }
        }
        else
        {
            pBVar5 = BattleRule.Instance;
            bVar3 = pBVar5.IsLastCoopAttacker(OHHLEPDKMCN.mSourcePawnUID);
            if (bVar3)
            {
                pTVar6 = TableManager.Instance;
                auStack_288 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                var auStack_a8 = auStack_288;
                if ((this.ECJODJCOKML.mIsShareDamage) == (false))
                {
                    pBVar5 = BattleRule.Instance;
                    iVar4 = pBVar5.GetCoopOverlapDamage();
                }
                else
                {
                    pBVar5 = BattleRule.Instance;
                    iVar4 = pBVar5.GetCoopOverlapShareDamage();
                }
                this.ECJODJCOKML.mDamageValue = iVar4;
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                auStack_288 = auStack_a8;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                uStack_2d0 = OHHLEPDKMCN;
                GStack_318 = auStack_288;
                GStack_360 = uStack_2d0;
                pUVar7.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar11, GStack_318, iVar4, GStack_360);
                pBVar8 = BattlePartyManager.Instance;
                pBVar11 = pBVar8.GetPawnByUID(OHHLEPDKMCN.mSourcePawnUID, true);
                pBVar11.ShowProvocationInfo(-(1), -(1), true);
            }
        }
    LAB_01e0e7d0:
        if ((this.ECJODJCOKML.mIsFinalHit) != (false))
        {
            pBVar9 = this.PODKGCPKEGF.GetStatus();
            iVar4 = pBVar9.GetHPValue_Current();
            if ((iVar4) < (1))
            {
                goto LAB_01e0ea38;
            }
        }
        pDVar12 = this.ECJODJCOKML.mShowSpellTextDictionary;
        auStack_288_en = pDVar12.GetEnumerator();
        pDStack_1a0 = auStack_288_en;
        uVar10 = pDStack_1a0.MoveNext();
        while (uVar10)
        {
            pTVar6 = TableManager.Instance;
            var uStack_178 = pDStack_1a0.Current;
            iVar4 = uStack_178.Key;
            auStack_288 = pTVar6.GetSpellTable(iVar4);
            bVar2 = auStack_288.mTextShowTypeEnum_WhenDamageState;
            var pDStack_1c0 = auStack_288;
            pUVar7 = UI_Battle.Instance;
            pBVar11 = this.PODKGCPKEGF;
            var pDStack_380 = pDStack_1c0;
            iVar4 = this.ECJODJCOKML.mDamageValue;
            uStack_2d0 = OHHLEPDKMCN;
            var pDStack_520 = pDStack_380;
            GStack_568 = uStack_2d0;
            pUVar7.ShowSpellTextByShowType(bVar2, pBVar11, pDStack_520, iVar4, GStack_568);
            uVar10 = pDStack_1a0.MoveNext();
        }
    LAB_01e0ea38:
        ppBVar13 = this.PODKGCPKEGF;
        pBVar9 = ppBVar13.GetStatus();
        iVar4 = pBVar9.GetHPValue_Current();
        if ((iVar4) < (1))
        {
            pTVar6 = TableManager.Instance;
            auStack_288 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            var pDStack_210 = auStack_288;
            if (((auStack_288.mTextShowTypeEnum_WhenApplySpell) == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT) || ((auStack_288.mTextShowTypeEnum_WhenDamageState) == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT))
            {
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                var pDStack_3b0 = pDStack_210;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                var auStack_288_dmg = OHHLEPDKMCN;
                var pDStack_5b0 = pDStack_3b0;
                GStack_5f8 = auStack_288_dmg;
                pUVar7.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar11, pDStack_5b0, iVar4, GStack_5f8);
            }
        }
        auStack_288_det = ppBVar13.DamageEachTurn;
        if (!auStack_288_det.mIsKeepDamage && !auStack_288_det.mIsBombDamage)
        {
            ppBVar13.ChangeBrightness();
            ppBVar13.PlayDamageEffect(ref OHHLEPDKMCN);
        }
        pBVar8 = BattlePartyManager.Instance;
        bVar3 = pBVar8.IsRealFinalHit();
        if (bVar3)
        {
            pBVar8 = BattlePartyManager.Instance;
            iVar4 = ppBVar13.GetPartyUID();
            pBVar8.IsEnableTurnParty(iVar4);
            ppBVar13.NotifyEnd_DamageAction_Damage(true, true);
        }
        return;
    }
}