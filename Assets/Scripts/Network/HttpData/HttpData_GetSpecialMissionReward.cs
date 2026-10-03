using System.Collections.Generic;

public class HttpData_GetSpecialMissionReward : HttpData
{
    private int GPMHPNJCEFK;
    private int EJFHJNOPMDN;

    public HttpData_GetSpecialMissionReward(int GMNPHEEIOKJ, int JLCOIJBJMIH) : base(true, true, true, 10.0f)
    {
        this.GPMHPNJCEFK = GMNPHEEIOKJ;
        this.EJFHJNOPMDN = JLCOIJBJMIH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "GetSpecialMissionReward";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.GPMHPNJCEFK;
        pDVar2["mission_id"] = iStack_34;
        iStack_38 = this.EJFHJNOPMDN;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["clear_value"] = iStack_38;
        return;
    }

}