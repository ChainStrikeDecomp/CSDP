using Google.Protobuf;
using System.Text;
using UnityEngine;
using static GameDefine;

public class TCPRealTimePVPData_ProtoNotifyMoveDecideEnd : TCPRealTimePVPData
{
    public TCPRealTimePVPData_ProtoNotifyMoveDecideEnd(int BFPEBJEGJGM, int GIEFNOMKNBA, Vector2 ADHOAFACOOF) : base()
    {
        int LNENGBAHBKI;
        EPARTY_TYPE GVar1;
        ProtoNotifyMoveDecideEndReq this_00;
        RealTimePvPManager pRVar2;
        BattlePartyManager this_01;
        BattleParty this_02;
        TableManager this_03;
        Encoding pEVar3;
        byte[] pBVar6;
        float fVar8;
        float fVar9;
        MapTableStr GStack_128;
        RealTimeBattleRankObj GStack_e0;
        RealTimeBattleRankObj GStack_98;

        fVar9 = ADHOAFACOOF.y;
        fVar8 = ADHOAFACOOF.x;
        this.HNILEMAKEEI = true;
        this_00 = new();
        pRVar2 = RealTimePvPManager.Instance;
        GStack_e0 = pRVar2.MyOrWatchUserInfo;
        this_00.GlobalId = GStack_e0.mUserId;
        pRVar2 = RealTimePvPManager.Instance;
        GStack_98 = pRVar2.MyOrWatchUserInfo;
        this_00.BattleIdx = GStack_98.mBattleIdx;
        pRVar2 = RealTimePvPManager.Instance;
        LNENGBAHBKI = pRVar2.GetBattleCommandIndex();
        this_00.BattleCommandIndex = LNENGBAHBKI;
        this_00.PartyUID = BFPEBJEGJGM;
        this_00.PawnUID = GIEFNOMKNBA;
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPartyByUID(BFPEBJEGJGM);
        GVar1 = this_02.GetPartyType();
        if (GVar1 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar1 = this_02.GetPartyType();
            if ((((0.0f) <= (fVar9)) && ((0.0f) <= (fVar8))) && (GVar1 != (GameDefine.EPARTY_TYPE.USER_FRIEND)))
            {
                this_03 = TableManager.Instance;
                GStack_128 = this_03.GetMapTableByRound(0);
                // TODO: this is WRONG, it returns a vector
                BattleUtility.GetReversePosition(ADHOAFACOOF, GStack_128);
            }
        }
        this_00.TileX = (int) fVar8;
        this_00.TileY = (int) fVar9;
        pEVar3 = Encoding.UTF8;
        pBVar6 = pEVar3.GetBytes(this_00.GetType().Name);
        this.DCGFODHMECI.mName = pBVar6;
        pBVar6 = this_00.ToByteArray();
        this.DCGFODHMECI.mData = pBVar6;
        return;
    }

}