using System.Collections.Generic;

public class TCPRealTimePVPData_SetNextCurrentSkillPatternIndex : TCPRealTimePVPData
{
    public TCPRealTimePVPData_SetNextCurrentSkillPatternIndex(int GIEFNOMKNBA) : base()
    {
        Dictionary<string, object> pDVar1;
        int iStack_34;

        this.KPHMNHJPJKM = 200;
        pDVar1 = this.KNEBDOMGANF;
        pDVar1["type"] = TCPRealTimePVPClient.SetNextCurrentSkillPatternIndex;
        pDVar1 = this.KNEBDOMGANF;
        iStack_34 = GIEFNOMKNBA;
        pDVar1["PNU"] = iStack_34;
        return;
    }
}