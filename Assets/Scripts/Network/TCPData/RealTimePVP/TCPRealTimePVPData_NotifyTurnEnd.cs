using System.Collections.Generic;

public class TCPRealTimePVPData_NotifyTurnEnd : TCPRealTimePVPData
{
    public TCPRealTimePVPData_NotifyTurnEnd(int BFPEBJEGJGM) : base()
    {
        RealTimePvPManager this_00;
        Dictionary<string, object> pDVar2;
        int local_48;
        int local_44;

        this.KPHMNHJPJKM = 200;
        pDVar2 = this.KNEBDOMGANF;
        pDVar2["type"] = TCPRealTimePVPClient.NotifyTurnEnd;
        pDVar2 = this.KNEBDOMGANF;
        this_00 = RealTimePvPManager.Instance;
        local_44 = this_00.GetBattleCommandIndex();
        pDVar2["BC"] = local_44;
        pDVar2 = this.KNEBDOMGANF;
        local_48 = BFPEBJEGJGM;
        pDVar2["PTU"] = local_48;
        return;
    }
}