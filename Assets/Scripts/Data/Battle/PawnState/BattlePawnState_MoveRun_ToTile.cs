public class BattlePawnState_MoveRun_ToTile : BattlePawnState_MoveRun
{
    public BattlePawnState_MoveRun_ToTile(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.MOVE_RUN_TO_TILE;
    }

    protected override void ArrivedDestination()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleRule this_01;

        this.PODKGCPKEGF.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.CHARACTER_MOVE_POSITION);
        this_00 = BattlePartyManager.Instance;
        iVar2 = this.PODKGCPKEGF.GetPartyUID();
        bVar1 = this_00.IsEnableTurnParty(iVar2);
        if (bVar1)
        {
            this_01 = BattleRule.Instance;
            iVar2 = this.PODKGCPKEGF.GetUID();
            this_01.NotifyEnd_MoveToTile(iVar2);
        }
        this.PODKGCPKEGF.GetPartyType();
        return;
    }

}