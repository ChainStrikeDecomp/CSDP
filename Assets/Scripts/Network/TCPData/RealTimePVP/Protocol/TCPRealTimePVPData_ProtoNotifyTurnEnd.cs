using static GameDefine;
using System.Text;
using Google.Protobuf;

public class TCPRealTimePVPData_ProtoNotifyTurnEnd : TCPRealTimePVPData
{
    public TCPRealTimePVPData_ProtoNotifyTurnEnd(int BFPEBJEGJGM) : base()
    {
        int LNENGBAHBKI;
        ProtoNotifyTurnEndReq this_00;
        RealTimePvPManager pRVar1;
        Encoding pEVar2;
        byte[] pBVar5;
        RealTimeBattleRankObj GStack_b0;
        RealTimeBattleRankObj GStack_78;

        this.HNILEMAKEEI = true;
        this_00 = new();
        pRVar1 = RealTimePvPManager.Instance;
        GStack_78 = pRVar1.MyOrWatchUserInfo;
        this_00.GlobalId = GStack_78.mUserId;
        pRVar1 = RealTimePvPManager.Instance;
        GStack_b0 = pRVar1.MyOrWatchUserInfo;
        this_00.BattleIdx = GStack_b0.mBattleIdx;
        pRVar1 = RealTimePvPManager.Instance;
        LNENGBAHBKI = pRVar1.GetBattleCommandIndex();
        this_00.BattleCommandIndex = LNENGBAHBKI;
        this_00.PartyUID = BFPEBJEGJGM;
        pEVar2 = Encoding.UTF8;
        pBVar5 = pEVar2.GetBytes(this_00.GetType().Name);
        this.DCGFODHMECI.mName = pBVar5;
        pBVar5 = this_00.ToByteArray();
        this.DCGFODHMECI.mData = pBVar5;
        return;
    }
}