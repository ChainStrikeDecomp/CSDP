using System;
using System.Collections;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_Appear : BattlePawnState
{
    private EffectData MMAEGAJEPBF;

    public BattlePawnState_Appear(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.APPEAR;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        BattleRule this_00;
        UI_Battle this_01;
        BattlePawnResource pBVar2;
        EffectData pEVar3;
        string ENJMEJBJNEL;
        BattlePawn this_02;
        Vector3 KPJMPKCIFPB;
        IEnumerator routine;

        this.PODKGCPKEGF.PlayShader_Appear();
        this.PODKGCPKEGF.SetActive(true);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR, false, 0, 0.0f);
        this_00 = BattleRule.Instance;
        bVar1 = this_00.IsStartTurn_Enemy();
        if (!(bVar1))
        {
            this_01 = UI_Battle.Instance;
            this_01.ShowPortraitEffect(this.PODKGCPKEGF);
        }
        bVar1 = this.PODKGCPKEGF.GetBigBossShape();
        if (!(bVar1))
        {
            SoundHelper.Play("se_battle_char_enter", 0.0f);
        }
        bVar1 = this.PODKGCPKEGF.GetIsAppearEffectPlay();
        if (bVar1)
        {
            bVar1 = this.PODKGCPKEGF.IsExistAnimationEffectData(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR);
            if (!(bVar1))
            {
                pBVar2 = this.PODKGCPKEGF.GetResourceInfo();
                pEVar3 = pBVar2.GetCommonEffect(0, 0);
                this.MMAEGAJEPBF = pEVar3;
                bVar1 = pEVar3 != null;
                if (bVar1)
                {
                    pEVar3 = this.MMAEGAJEPBF;
                    ENJMEJBJNEL = String.Empty;
                    KPJMPKCIFPB = Vector3.zero;
                    pEVar3.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, this.PODKGCPKEGF, this.PODKGCPKEGF, 1.0f, Vector3.zero, false, null);
                }
            }
        }
        this_02 = this.PODKGCPKEGF;
        routine = this.CoroutineSetLowShadowAlpha();
        this_02.StartCoroutine(routine);
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        int LAGADCPBHJG;
        bool uVar2;
        BattleRule this_00;
        BattlePawn pBVar3;
        Vector3 VVar4;
        Vector2 VVar5;

        pBVar3 = this.PODKGCPKEGF;
        uVar2 = pBVar3.IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR);
        if (uVar2)
        {
            pBVar3 = this.PODKGCPKEGF;
            VVar5 = pBVar3.GetDestTile();
            pBVar3.ChangeMyStandTile(VVar5);
            pBVar3 = this.PODKGCPKEGF;
            VVar5 = pBVar3.GetDestTile();
            VVar4 = BattleUtility.ConvertTileToWorldPos(VVar5);
            pBVar3.SetStandPosition(VVar4);
            pBVar3 = this.PODKGCPKEGF;
            VVar5 = pBVar3.GetDestTile();
            VVar4 = BattleUtility.ConvertTileToWorldPos(VVar5);
            pBVar3.SetCurrentPosition(VVar4);
            this.PODKGCPKEGF.GotoState_Stand(false);
            this.NotifyEndState(this.HBHJAOIMNMP);
            bVar1 = this.PODKGCPKEGF.GetIsDoingBossPhaseChange();
            if (bVar1)
            {
                this.PODKGCPKEGF.SetIsDoingBossPhaseChange(false);
                this_00 = BattleRule.Instance;
                LAGADCPBHJG = this.PODKGCPKEGF.GetUID();
                this_00.NotifyActiveSkillAttackerActionEnd(LAGADCPBHJG);
                return;
            }
        }
        return;
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        BattlePawn pBVar1;

        pBVar1 = this.PODKGCPKEGF;
        this.MMAEGAJEPBF = null;
        pBVar1.PlayShader_Base();
        return;
    }

    public IEnumerator CoroutineSetLowShadowAlpha()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float BCLFKKDDFOJ = 0;

        bool bVar1;
        BattlePawnState_Appear pBVar2;
        float fVar3;
        float fVar4;
        pBVar2 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                fVar4 = BCLFKKDDFOJ;
                DKPPOLODFOJ = -(1);
                if ((0.0) < (fVar4))
                {
                    fVar3 = Time.deltaTime;
                    fVar4 = (fVar4) + ((fVar3) * (-(1.5f)));
                    BCLFKKDDFOJ = fVar4;
                    if ((pBVar2.PODKGCPKEGF) != (null))
                    {
                        pBVar2.PODKGCPKEGF.SetLowShadowAlpha(fVar4);
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                pBVar2.PODKGCPKEGF.SetLowShadowAlpha(0.0f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                bVar1 = pBVar2.PODKGCPKEGF.CheckShowLowShadow();
                if (bVar1)
                {
                    BCLFKKDDFOJ = 1.0f;
                    fVar4 = 1.0f;
                    fVar3 = Time.deltaTime;
                    fVar4 = (fVar4) + ((fVar3) * (-(1.5f)));
                    BCLFKKDDFOJ = fVar4;
                    if ((pBVar2.PODKGCPKEGF) != (null))
                    {
                        pBVar2.PODKGCPKEGF.SetLowShadowAlpha(fVar4);
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    pBVar2.PODKGCPKEGF.SetLowShadowAlpha(0.0f);
                }
            }
            yield break;
        }
    }
}