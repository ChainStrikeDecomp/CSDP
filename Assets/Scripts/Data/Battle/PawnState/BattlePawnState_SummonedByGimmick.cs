using UnityEngine;
using static GameDefine;

public class BattlePawnState_SummonedByGimmick : BattlePawnState
{
    private bool JPJEGFMPCKA;

    public BattlePawnState_SummonedByGimmick(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.SUMMONED_BY_GIMMICK;
        this.JPJEGFMPCKA = false;
    }

    public override void InnerBeginState()
    {
        bool bVar1;
        int GIEFNOMKNBA;
        Stage this_00;
        BattlePawnResource pBVar2;
        EffectData this_01;
        BattlePawn pBVar3;
        Vector3 VVar4;
        Vector3 VVar5;
        Vector2 VVar6;
        Vector2 FHMIJAOPFBK;

        this_00 = Stage.Instance;
        GIEFNOMKNBA = this.PODKGCPKEGF.GetUID();
        this_00.HideWarningTileEffect(GIEFNOMKNBA);
        bVar1 = this.PODKGCPKEGF.IsSummoned();
        pBVar3 = this.PODKGCPKEGF;
        this.JPJEGFMPCKA = bVar1;
        if (!(bVar1))
        {
            pBVar3.SetSummoned(true);
            this.PODKGCPKEGF.PlayShader_Appear();
            pBVar3 = this.PODKGCPKEGF;
            VVar6 = pBVar3.GetDestTile();
            VVar4 = VVar6;
            pBVar3.SetStandPosition(VVar4);
            VVar6 = this.PODKGCPKEGF.GetDestTile();
            VVar4 = BattleUtility.ConvertTileToWorldPos(VVar6);
            this.PODKGCPKEGF.SetCurrentPosition(VVar4);
            this.PODKGCPKEGF.SetStandPosition(VVar4);
            pBVar3 = this.PODKGCPKEGF;
            if ((pBVar3) != (null))
            {
                VVar6 = pBVar3.GetDestTile();
                pBVar3.ChangeMyStandTile(VVar6);
                this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR, false, 0, 0.0f);
                return;
            }
        }
        VVar4 = pBVar3.GetCurrentPosition();
        pBVar3 = this.PODKGCPKEGF;
        VVar6 = pBVar3.GetDestTile();
        VVar5 = VVar6;
        pBVar3.SetStandPosition(VVar5);
        VVar6 = this.PODKGCPKEGF.GetDestTile();
        VVar5 = BattleUtility.ConvertTileToWorldPos(VVar6);
        this.PODKGCPKEGF.SetCurrentPosition(VVar5);
        this.PODKGCPKEGF.SetStandPosition(VVar5);
        pBVar3 = this.PODKGCPKEGF;
        VVar6 = pBVar3.GetDestTile();
        FHMIJAOPFBK = VVar6;
        pBVar3.ChangeMyStandTile(FHMIJAOPFBK);
        this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR, false, 0, 0.0f);
        pBVar2 = this.PODKGCPKEGF.GetResourceInfo();
        this_01 = pBVar2.GetCommonEffect(PawnResource.EEffectType.SummonGimmickTowerChangePosition, 0);
        bVar1 = this_01 != null;
        if (bVar1)
        {
            this_01.Play_1(null, string.Empty, VVar4, 1.0f, Vector3.zero, false);
            return;
        }
        return;
    }

    public override void InnerTickState()
    {
        bool bVar1;
        int DHKPGIGNAHD;
        bool uVar2;
        BattleRule this_00;
        BattlePawn pBVar3;
        Vector3 VVar4;
        Vector2 VVar5;

        pBVar3 = this.PODKGCPKEGF;
        if ((this.JPJEGFMPCKA) == (false))
        {
            bVar1 = pBVar3.IsExistAnimationState(GameDefine.EPAWN_ANIMATION_TYPE.APPEAR);
            pBVar3 = this.PODKGCPKEGF;
            if (bVar1)
            {
                uVar2 = pBVar3.IsEndPlayAnimation(0);
                if (!uVar2)
                {
                    return;
                }
                pBVar3 = this.PODKGCPKEGF;
            }
        }
        VVar5 = pBVar3.GetDestTile();
        VVar4 = VVar5;
        pBVar3.SetStandPosition(VVar4);
        VVar5 = this.PODKGCPKEGF.GetDestTile();
        VVar4 = BattleUtility.ConvertTileToWorldPos(VVar5);
        this.PODKGCPKEGF.SetCurrentPosition(VVar4);
        this.PODKGCPKEGF.SetStandPosition(VVar4);
        pBVar3 = this.PODKGCPKEGF;
        if ((pBVar3) != (null))
        {
            VVar5 = pBVar3.GetDestTile();
            pBVar3.ChangeMyStandTile(VVar5);
            this.PODKGCPKEGF.GotoState_Stand(false);
            this.NotifyEndState(this.HBHJAOIMNMP);
            this_00 = BattleRule.Instance;
            DHKPGIGNAHD = this.PODKGCPKEGF.GetUID();
            this_00.NotifySummonGimmickTowerEnd(DHKPGIGNAHD);
            return;
        }
    }

    public override void InnerEndState(EBATTLE_PAWN_STATE CDMMFOPLFOB)
    {
        BattlePawn pBVar1;

        pBVar1 = this.PODKGCPKEGF;
        pBVar1.PlayShader_Base();
        return;
    }
}