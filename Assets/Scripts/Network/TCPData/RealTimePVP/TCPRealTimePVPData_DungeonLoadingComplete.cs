using System.Collections.Generic;

public class TCPRealTimePVPData_DungeonLoadingComplete : TCPRealTimePVPData
{
    public TCPRealTimePVPData_DungeonLoadingComplete() : base()
    {
        Dictionary<string, object> this_00;

        this.KPHMNHJPJKM = 200;
        this_00 = this.KNEBDOMGANF;
        this_00["type"] = TCPRealTimePVPClient.DungeonLoadingComplete;
        return;
    }
}