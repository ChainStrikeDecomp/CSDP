using static GameDefine;

public class BattlePawnState_Die : BattlePawnState
{
    private bool HKJMHHHHCDN;

    public BattlePawnState_Die(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.DIE;
        this.HKJMHHHHCDN = false;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE GVar3;
        BattlePawnStatus this_00;
        Stage pSVar4;
        DungeonRankMissionManager this_01;
        TableManager this_02;
        TableManager this_03;
        CharRscTableStr GStack_248;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;
        DamageStr GStack_1c0_damage;

        GStack_108 = new();
        this_00 = this.PODKGCPKEGF.GetStatus();
        this_00.SetHPValue_Zero();
        this.HKJMHHHHCDN = false;
        pSVar4 = Stage.Instance;
        iVar2 = this.PODKGCPKEGF.GetUID();
        pSVar4.HideWarningTileEffect(iVar2);
        this.PODKGCPKEGF.ResetReserveDamageState();
        GStack_1c0_damage = this.PODKGCPKEGF.GetDieDamage();
        this.ECJODJCOKML = GStack_1c0_damage;
        this.PODKGCPKEGF.PlayShader_Die();
        this.PODKGCPKEGF.ChangeBrightness();
        this.PODKGCPKEGF.SetDoingPrepareWaitingCoolSkill(false);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FAIL, false, 0, 0.0f);
        bVar1 = this.PODKGCPKEGF.IsSummoned();
        if (bVar1)
        {
            this.PODKGCPKEGF.SetSummoned(false);
            this.PODKGCPKEGF.HideTargetMarkAll();
        }
        this_01 = DungeonRankMissionManager.Instance;
        this_01.NotifyDiePawn(this.PODKGCPKEGF);
        this_02 = TableManager.Instance;
        this_03 = TableManager.Instance;
        iVar2 = this.PODKGCPKEGF.GetCharacterTableID();
        GStack_1c0 = this_03.GetCharacterTable(iVar2);
        GStack_108 = GStack_1c0;
        iVar2 = Inlined.FUN_01a25718(GStack_108);
        GStack_248 = this_02.GetCharResourceTable(iVar2);
        SoundHelper.Play(GStack_248.mSoundDead, 0.0f);
        GVar3 = this.PODKGCPKEGF.GetPartyType_Origin();
        if (GVar3 == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            pSVar4 = Stage.Instance;
            pSVar4.NotifyDiePawnForMapDirection();
        }
        return;
    }

    public override void InnerTickState()
    {
        BattlePawn pBVar1;
        bool auVar2;

        pBVar1 = this.PODKGCPKEGF;
        auVar2 = pBVar1.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.FAIL);
        if (auVar2 && ((this.HKJMHHHHCDN) == (false)))
        {
            this.EndProcess();
            return;
        }
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        bool bVar1;
        int iVar2;
        BattleRule pBVar3;
        Stage this_00;
        BattlePartyManager pBVar4;
        BattlePawn this_01;

        if ((this.HKJMHHHHCDN) != (false))
        {
            return;
        }
        this.HKJMHHHHCDN = true;
        this.PODKGCPKEGF.RemoveAppliedSpell_LimitKeepTurn(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL);
        this.PODKGCPKEGF.EndDieAnimation();
        pBVar3 = BattleRule.Instance;
        pBVar3.RemoveCounterAttackPawn(this.PODKGCPKEGF);
        bVar1 = this.PODKGCPKEGF.GetIsBoss();
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsNormalMoveAttackType();
            if (!(bVar1))
            {
                this_00 = Stage.Instance;
                iVar2 = this.PODKGCPKEGF.GetUID();
                this_00.HideWarningTileEffect(iVar2);
            }
        }
        pBVar4 = BattlePartyManager.Instance;
        bVar1 = pBVar4.IsRealFinalHit();
        if (bVar1)
        {
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetPartyUID();
            bVar1 = pBVar4.IsEnableTurnParty(iVar2);
            this_01 = this.PODKGCPKEGF;
            if (bVar1)
            {
                this_01.ResetDamageActionEachTurn();
                this_01 = this.PODKGCPKEGF;
            }
            this_01.NotifyEnd_DamageAction_Die(true);
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetUID();
            pBVar4.NotifyDiePawn(iVar2);
            pBVar3 = BattleRule.Instance;
            pBVar3.NotifyActionEnd_ReduceSpellKeepTurn(this.PODKGCPKEGF);
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        pBVar4 = BattlePartyManager.Instance;
        iVar2 = this.PODKGCPKEGF.GetUID();
        pBVar4.ResetChangeParty(iVar2);
        this.PODKGCPKEGF.HideTargetMarkAll();
        this.PODKGCPKEGF.NotifyDieToParty();
        this.PODKGCPKEGF.ResetAnimationState();
        this.PODKGCPKEGF.ResetRimLineColor_Die();
        this.PODKGCPKEGF.ResetRimColorValue_Damage();
        return;
    }

    public void EndProcess()
    {
        bool bVar1;
        int iVar2;
        BattleRule pBVar3;
        Stage this_00;
        BattlePartyManager pBVar4;
        BattlePawn this_01;

        if ((this.HKJMHHHHCDN) != (false))
        {
            return;
        }
        this.HKJMHHHHCDN = true;
        this.PODKGCPKEGF.RemoveAppliedSpell_LimitKeepTurn(GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL);
        this.PODKGCPKEGF.EndDieAnimation();
        pBVar3 = BattleRule.Instance;
        pBVar3.RemoveCounterAttackPawn(this.PODKGCPKEGF);
        bVar1 = this.PODKGCPKEGF.GetIsBoss();
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsNormalMoveAttackType();
            if (!(bVar1))
            {
                this_00 = Stage.Instance;
                iVar2 = this.PODKGCPKEGF.GetUID();
                this_00.HideWarningTileEffect(iVar2);
            }
        }
        pBVar4 = BattlePartyManager.Instance;
        bVar1 = pBVar4.IsRealFinalHit();
        if (bVar1)
        {
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetPartyUID();
            bVar1 = pBVar4.IsEnableTurnParty(iVar2);
            this_01 = this.PODKGCPKEGF;
            if (bVar1)
            {
                this_01.ResetDamageActionEachTurn();
                this_01 = this.PODKGCPKEGF;
            }
            this_01.NotifyEnd_DamageAction_Die(true);
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this.PODKGCPKEGF.GetUID();
            pBVar4.NotifyDiePawn(iVar2);
            pBVar3 = BattleRule.Instance;
            pBVar3.NotifyActionEnd_ReduceSpellKeepTurn(this.PODKGCPKEGF);
        }
        this.NotifyEndState(this.HBHJAOIMNMP);
        pBVar4 = BattlePartyManager.Instance;
        iVar2 = this.PODKGCPKEGF.GetUID();
        pBVar4.ResetChangeParty(iVar2);
        this.PODKGCPKEGF.HideTargetMarkAll();
        this.PODKGCPKEGF.NotifyDieToParty();
        this.PODKGCPKEGF.ResetAnimationState();
        this.PODKGCPKEGF.ResetRimLineColor_Die();
        this.PODKGCPKEGF.ResetRimColorValue_Damage();
        return;
    }

    public void ResetEnd()
    {
        this.HKJMHHHHCDN = false;
        return;
    }

    public bool IsEnd()
    {
        return this.HKJMHHHHCDN;
    }
}