using System.Collections.Generic;
using System;
using static GameDefine;

public class BattlePawnState_StoneDamage : BattlePawnState_Stone
{
    public BattlePawnState_StoneDamage(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.STONE_DAMAGE;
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
        Dictionary<int, int> this_00;
        BattlePawn ppBVar12;
        DamageStr GStack_4f8;
        SpellTableStr auStack_218;
        SpellTableStr pDStack_d0;
        SpellTableStr pDStack_310;
        DamageStr uStack_260;
        SpellTableStr pDStack_390;
        DamageStr GStack_3d8;
        SpellTableStr auStack_a8;
        SpellTableStr GStack_2a8;
        DamageStr GStack_2f0;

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
                    goto LAB_01e0da10;
                }
            }
            if ((0) < (this.ECJODJCOKML.mSpellTableID))
            {
                pTVar6 = TableManager.Instance;
                auStack_218 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                bVar2 = auStack_218.mTextShowTypeEnum_WhenDamageState;
                pDStack_d0 = auStack_218;
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                pDStack_310 = pDStack_d0;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                uStack_260 = OHHLEPDKMCN;
                pDStack_390 = pDStack_310;
                GStack_3d8 = uStack_260;
                pUVar7.ShowSpellTextByShowType(bVar2, pBVar11, pDStack_390, iVar4, GStack_3d8);
            }
        }
        else
        {
            pBVar5 = BattleRule.Instance;
            bVar3 = pBVar5.IsLastCoopAttacker(OHHLEPDKMCN.mSourcePawnUID);
            if (bVar3)
            {
                pTVar6 = TableManager.Instance;
                auStack_218 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                auStack_a8 = auStack_218;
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
                auStack_218 = auStack_a8;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                uStack_260 = OHHLEPDKMCN;
                GStack_2a8 = auStack_218;
                GStack_2f0 = uStack_260;
                pUVar7.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar11, GStack_2a8, iVar4, GStack_2f0);
                pBVar8 = BattlePartyManager.Instance;
                pBVar11 = pBVar8.GetPawnByUID(OHHLEPDKMCN.mSourcePawnUID, true);
                pBVar11.ShowProvocationInfo(-(1), -(1), true);
            }
        }
    LAB_01e0da10:
        if ((this.ECJODJCOKML.mIsFinalHit) != (false))
        {
            pBVar9 = this.PODKGCPKEGF.GetStatus();
            iVar4 = pBVar9.GetHPValue_Current();
            if ((iVar4) < (1))
            {
                goto LAB_01e0dc68;
            }
        }
        this_00 = this.ECJODJCOKML.mShowSpellTextDictionary;
        var auStack_218_en = this_00.GetEnumerator();
        var pDStack_120 = auStack_218_en;
        uVar10 = pDStack_120.MoveNext();
        while (uVar10)
        {
            pTVar6 = TableManager.Instance;
            var uStack_178 = pDStack_120.Current;
            iVar4 = uStack_178.Key;
            auStack_218 = pTVar6.GetSpellTable(iVar4);
            bVar2 = auStack_218.mTextShowTypeEnum_WhenDamageState;
            var pDStack_140 = auStack_218;
            pUVar7 = UI_Battle.Instance;
            pBVar11 = this.PODKGCPKEGF;
            pDStack_310 = pDStack_140;
            iVar4 = this.ECJODJCOKML.mDamageValue;
            uStack_260 = OHHLEPDKMCN;
            var pDStack_420 = pDStack_310;
            var GStack_468 = uStack_260;
            pUVar7.ShowSpellTextByShowType(bVar2, pBVar11, pDStack_420, iVar4, GStack_468);
            uVar10 = pDStack_120.MoveNext();
        }
    LAB_01e0dc68:
        ppBVar12 = this.PODKGCPKEGF;
        pBVar9 = ppBVar12.GetStatus();
        iVar4 = pBVar9.GetHPValue_Current();
        if ((iVar4) < (1))
        {
            pTVar6 = TableManager.Instance;
            auStack_218 = pTVar6.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            var pDStack_1a0 = auStack_218;
            if ((auStack_218.mTextShowTypeEnum_WhenApplySpell == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT) || (auStack_218.mTextShowTypeEnum_WhenDamageState == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT))
            {
                pUVar7 = UI_Battle.Instance;
                pBVar11 = this.PODKGCPKEGF;
                var pDStack_340 = pDStack_1a0;
                iVar4 = this.ECJODJCOKML.mDamageValue;
                var auStack_218_dmg = OHHLEPDKMCN;
                var pDStack_4b0 = pDStack_340;
                GStack_4f8 = auStack_218_dmg;
                pUVar7.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar11, pDStack_4b0, iVar4, GStack_4f8);
            }
        }
        ppBVar12.ChangeBrightness();
        ppBVar12.PlayDamageEffect(ref OHHLEPDKMCN);
        pBVar8 = BattlePartyManager.Instance;
        bVar3 = pBVar8.IsRealFinalHit();
        if (bVar3)
        {
            pBVar8 = BattlePartyManager.Instance;
            iVar4 = ppBVar12.GetPartyUID();
            pBVar8.IsEnableTurnParty(iVar4);
            ppBVar12.NotifyEnd_DamageAction_Damage(true, true);
        }
        ppBVar12.PlayShader_Stone();
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        BattlePawn pBVar1;

        base.InnerEndState(CDMMFOPLFOB);
        pBVar1 = this.PODKGCPKEGF;
        pBVar1.PlayShader_Base();
        return;
    }
}
