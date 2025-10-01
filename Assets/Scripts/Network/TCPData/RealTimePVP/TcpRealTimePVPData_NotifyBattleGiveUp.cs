using System.Collections.Generic;

public class TcpRealTimePVPData_NotifyBattleGiveUp : TCPRealTimePVPData
{
    public TcpRealTimePVPData_NotifyBattleGiveUp(string FHMEMCJALAA) : base()
    {
        Dictionary<string, object> this_00;

        this.KPHMNHJPJKM = 200;
        this_00 = this.KNEBDOMGANF;
        this_00["type"] = TCPRealTimePVPClient.NotifyBattleGiveUp;
        this.KNEBDOMGANF["senderUID"] = FHMEMCJALAA;
        return;
    }
}