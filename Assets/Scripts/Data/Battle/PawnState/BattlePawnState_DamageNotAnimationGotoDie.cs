using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_DamageNotAnimationGotoDie : BattlePawnState
{
    public BattlePawnState_DamageNotAnimationGotoDie(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.DAMAGE_NOT_ANIMATION_TO_DIE;
    }

    public override void InnerBeginState()
    {
        ESPELL_TEXT_SHOW_TYPE bVar2;
        bool bVar3;
        int iVar4;
        BattlePartyManager pBVar5;
        BattlePawn pBVar6;
        TableManager pTVar7;
        UI_Battle pUVar8;
        bool uVar9;
        BattleRule this_00;
        GameDefine.ESKILL_DIVIDE_TYPE KDIONFLLCFM;
        DamageStr OHHLEPDKMCN;
        Dictionary<int, int> this_01;
        BattlePawn this_02;
        Vector3 OPJNNAHODAA;
        DamageStr GStack_3a8;
        BattlePawnSkillStr auStack_1f0;
        SpellTableStr auStack_1f0_spell;
        SpellTableStr pDStack_c0;
        SpellTableStr pDStack_210;
        DamageStr auStack_288;
        SpellTableStr pDStack_2d0;
        DamageStr GStack_318;
        Dictionary<int, int>.Enumerator auStack_1f0_enum;

        OHHLEPDKMCN = this.ECJODJCOKML;
        if ((0) < (OHHLEPDKMCN.mSourcePawnUID))
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetPawnByUID(this.ECJODJCOKML.mSkillPawnUID, true);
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
                auStack_1f0 = pBVar6.GetNormalSkill(this.ECJODJCOKML.mSkillIndex, KDIONFLLCFM);
            }
            else
            {
                auStack_1f0 = pBVar6.GetCoopAttackSkill();
            }
            if (((auStack_1f0.mTypeEnum) == ESKILL_TYPE.DAMAGE) && ((this.ECJODJCOKML.mSpellTypeEnum) != ESPELL_TYPE.KEEP_DAMAGE))
            {
                this_02 = this.PODKGCPKEGF;
                OPJNNAHODAA = pBVar6.GetCurrentPosition();
                this_02.LookAtPosition(OPJNNAHODAA, false);
            }
        }
        if ((0) < (this.ECJODJCOKML.mSpellTableID))
        {
            pTVar7 = TableManager.Instance;
            auStack_1f0_spell = pTVar7.GetSpellTable(this.ECJODJCOKML.mSpellTableID);
            bVar2 = auStack_1f0_spell.mTextShowTypeEnum_WhenDamageState;
            pDStack_c0 = auStack_1f0_spell;
            pUVar8 = UI_Battle.Instance;
            pBVar6 = this.PODKGCPKEGF;
            pDStack_210 = pDStack_c0;
            iVar4 = this.ECJODJCOKML.mDamageValue;
            auStack_288 = OHHLEPDKMCN;
            pDStack_2d0 = pDStack_210;
            GStack_318 = auStack_288;
            pUVar8.ShowSpellTextByShowType(bVar2, pBVar6, pDStack_2d0, iVar4, GStack_318);
        }
        this_01 = this.ECJODJCOKML.mShowSpellTextDictionary;
        auStack_1f0_enum = this_01.GetEnumerator();
        var pDStack_a0 = auStack_1f0_enum;
        uVar9 = pDStack_a0.MoveNext();
        while (uVar9)
        {
            pTVar7 = TableManager.Instance;
            var uStack_148 = pDStack_a0.Current;
            iVar4 = uStack_148.Key;
            auStack_1f0_spell = pTVar7.GetSpellTable(iVar4);
            bVar2 = auStack_1f0_spell.mTextShowTypeEnum_WhenDamageState;
            var pDStack_110 = auStack_1f0_spell;
            pUVar8 = UI_Battle.Instance;
            pBVar6 = this.PODKGCPKEGF;
            pDStack_210 = pDStack_110;
            iVar4 = this.ECJODJCOKML.mDamageValue;
            auStack_288 = OHHLEPDKMCN;
            var pDStack_360 = pDStack_210;
            GStack_3a8 = auStack_288;
            pUVar8.ShowSpellTextByShowType(bVar2, pBVar6, pDStack_360, iVar4, GStack_3a8);
            uVar9 = pDStack_a0.MoveNext();
        }
        this.PODKGCPKEGF.ChangeBrightness();
        this.PODKGCPKEGF.PlayDamageEffect(ref OHHLEPDKMCN);
        pBVar5 = BattlePartyManager.Instance;
        iVar4 = this.PODKGCPKEGF.GetPartyUID();
        bVar3 = pBVar5.IsEnableTurnParty(iVar4);
        if (bVar3 || ECJODJCOKML.mSpellCategoryType02Enum == ESPELL_CATEGORY_TYPE_02.SKIP_DAMAGE_CALCULATE_SOME || ECJODJCOKML.mSpellCategoryType02Enum == ESPELL_CATEGORY_TYPE_02.ATTACK)
        {
            this.PODKGCPKEGF.NotifyEnd_DamageAction_Damage(true, true);
        }
        this_00 = BattleRule.Instance;
        this_00.NotifyActionEnd_ReduceSpellKeepTurn(this.PODKGCPKEGF);
        this.NotifyEndState(this.HBHJAOIMNMP);
        return;
    }
}