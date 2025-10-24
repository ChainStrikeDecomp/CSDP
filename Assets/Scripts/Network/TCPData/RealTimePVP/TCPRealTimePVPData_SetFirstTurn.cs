using System.Collections.Generic;

public class TCPRealTimePVPData_SetFirstTurn : TCPRealTimePVPData
{
    public TCPRealTimePVPData_SetFirstTurn() : base()
    {
        Dictionary<string, object> this_00;

        this.KPHMNHJPJKM = 200;
        this_00 = this.KNEBDOMGANF;
        this_00["type"] = TCPRealTimePVPClient.SetFirstTurn;
        return;
    }
}