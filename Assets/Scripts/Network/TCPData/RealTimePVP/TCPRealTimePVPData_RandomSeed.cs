using System.Collections.Generic;

public class TCPRealTimePVPData_RandomSeed : TCPRealTimePVPData
{
    public TCPRealTimePVPData_RandomSeed(int GNDEMAOKOAP) : base()
    {
        Dictionary<string, object> pDVar1;
        int iStack_34;

        this.KPHMNHJPJKM = 200;
        pDVar1 = this.KNEBDOMGANF;
        pDVar1["type"] = TCPRealTimePVPClient.RandomSeed;
        pDVar1 = this.KNEBDOMGANF;
        iStack_34 = GNDEMAOKOAP;
        pDVar1["randomSeed"] = iStack_34;
        return;
    }
}