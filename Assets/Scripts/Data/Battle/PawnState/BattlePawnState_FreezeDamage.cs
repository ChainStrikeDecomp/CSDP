using System.Collections.Generic;
using System;
using static GameDefine;

public class BattlePawnState_FreezeDamage : BattlePawnState_Freeze
{
    public BattlePawnState_FreezeDamage(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.FREEZE_DAMAGE;
    }

    public override void InnerBeginState()
    {
        DamageStr pGVar1;
        ESPELL_TEXT_SHOW_TYPE bVar3;
        bool bVar4;
        int iVar5;
        BattleRule pBVar6;
        TableManager pTVar7;
        UI_Battle pUVar8;
        BattlePartyManager pBVar9;
        BattlePawnStatus pBVar10;
        bool uVar11;
        BattlePawn pBVar12;
        Dictionary<int, int> this_00;
        BattlePawn ppBVar13;
        DamageStr GStack_4f8;
        SpellTableStr auStack_218;
        DamageStr auStack_218_damage;
        SpellTableStr pDStack_d0;
        SpellTableStr pDStack_310;
        DamageStr uStack_260;
        SpellTableStr pDStack_390;
        DamageStr GStack_3d8;
        SpellTableStr auStack_a8;
        SpellTableStr GStack_2a8;
        DamageStr GStack_2f0;

        base.InnerBeginState();
        pGVar1 = this.ECJODJCOKML;
        if ((this.ECJODJCOKML.mIsRealCoopAttack) == (false))
        {
            if ((this.ECJODJCOKML.mIsFinalHit) != (false))
            {
                pBVar10 = this.PODKGCPKEGF.GetStatus();
                iVar5 = pBVar10.GetHPValue_Current();
                if ((iVar5) < (1))
                {
                    goto LAB_01e0743c;
                }
            }
            if ((0) < (this.ECJODJCOKML.mSpellTableID))
            {
                pTVar7 = TableManager.Instance;
                auStack_218 = pTVar7.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                bVar3 = auStack_218.mTextShowTypeEnum_WhenDamageState;
                pDStack_d0 = auStack_218;
                pUVar8 = UI_Battle.Instance;
                pBVar12 = this.PODKGCPKEGF;
                pDStack_310 = pDStack_d0;
                iVar5 = this.ECJODJCOKML.mDamageValue;
                uStack_260 = pGVar1;
                pDStack_390 = pDStack_310;
                GStack_3d8 = uStack_260;
                pUVar8.ShowSpellTextByShowType(bVar3, pBVar12, pDStack_390, iVar5, GStack_3d8);
            }
        }
        else
        {
            pBVar6 = BattleRule.Instance;
            bVar4 = pBVar6.IsLastCoopAttacker(pGVar1.mSourcePawnUID);
            if (bVar4)
            {
                pTVar7 = TableManager.Instance;
                auStack_218 = pTVar7.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
                auStack_a8 = auStack_218;
                if ((this.ECJODJCOKML.mIsShareDamage) == (false))
                {
                    pBVar6 = BattleRule.Instance;
                    iVar5 = pBVar6.GetCoopOverlapDamage();
                }
                else
                {
                    pBVar6 = BattleRule.Instance;
                    iVar5 = pBVar6.GetCoopOverlapShareDamage();
                }
                this.ECJODJCOKML.mDamageValue = iVar5;
                pUVar8 = UI_Battle.Instance;
                pBVar12 = this.PODKGCPKEGF;
                auStack_218 = auStack_a8;
                iVar5 = this.ECJODJCOKML.mDamageValue;
                uStack_260 = pGVar1;
                GStack_2a8 = auStack_218;
                GStack_2f0 = uStack_260;
                pUVar8.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar12, GStack_2a8, iVar5, GStack_2f0);
                pBVar9 = BattlePartyManager.Instance;
                pBVar12 = pBVar9.GetPawnByUID(pGVar1.mSourcePawnUID, true);
                pBVar12.ShowProvocationInfo(-(1), -(1), true);
            }
        }
    LAB_01e0743c:
        if ((this.ECJODJCOKML.mIsFinalHit) != (false))
        {
            pBVar10 = this.PODKGCPKEGF.GetStatus();
            iVar5 = pBVar10.GetHPValue_Current();
            if ((iVar5) < (1))
            {
                goto LAB_01e07694;
            }
        }
        this_00 = this.ECJODJCOKML.mShowSpellTextDictionary;
        var auStack_218_en = this_00.GetEnumerator();
        var pDStack_120 = auStack_218_en;
        uVar11 = pDStack_120.MoveNext();
        while (uVar11)
        {
            pTVar7 = TableManager.Instance;
            var uStack_178 = pDStack_120.Current;
            iVar5 = uStack_178.Key;
            auStack_218 = pTVar7.GetSpellTable(iVar5);
            bVar3 = auStack_218.mTextShowTypeEnum_WhenDamageState;
            var pDStack_140 = auStack_218;
            pUVar8 = UI_Battle.Instance;
            pBVar12 = this.PODKGCPKEGF;
            pDStack_310 = pDStack_140;
            iVar5 = this.ECJODJCOKML.mDamageValue;
            uStack_260 = pGVar1;
            var pDStack_420 = pDStack_310;
            var GStack_468 = uStack_260;
            pUVar8.ShowSpellTextByShowType(bVar3, pBVar12, pDStack_420, iVar5, GStack_468);
            uVar11 = pDStack_120.MoveNext();
        }
    LAB_01e07694:
        ppBVar13 = this.PODKGCPKEGF;
        pBVar10 = ppBVar13.GetStatus();
        iVar5 = pBVar10.GetHPValue_Current();
        if ((iVar5) < (1))
        {
            pTVar7 = TableManager.Instance;
            auStack_218 = pTVar7.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            var pDStack_1a0 = auStack_218;
            if (((auStack_218.mTextShowTypeEnum_WhenApplySpell) == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT) || ((auStack_218.mTextShowTypeEnum_WhenDamageState) == ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT))
            {
                pUVar8 = UI_Battle.Instance;
                pBVar12 = this.PODKGCPKEGF;
                var pDStack_340 = pDStack_1a0;
                iVar5 = this.ECJODJCOKML.mDamageValue;
                auStack_218_damage = pGVar1;
                var pDStack_4b0 = pDStack_340;
                GStack_4f8 = auStack_218_damage;
                pUVar8.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_DAMAGE, pBVar12, pDStack_4b0, iVar5, GStack_4f8);
            }
        }
        pBVar9 = BattlePartyManager.Instance;
        bVar4 = pBVar9.IsRealFinalHit();
        if (bVar4)
        {
            pBVar9 = BattlePartyManager.Instance;
            iVar5 = ppBVar13.GetPartyUID();
            pBVar9.IsEnableTurnParty(iVar5);
            ppBVar13.NotifyEnd_DamageAction_Damage(true, true);
        }
        ppBVar13.PlayShader_Freeze();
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