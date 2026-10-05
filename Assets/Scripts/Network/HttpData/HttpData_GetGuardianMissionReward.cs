using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetGuardianMissionReward : HttpData
{
    private int BDAEJHHGMPP;

    public HttpData_GetGuardianMissionReward(int DACPJPKFMAG) : base(true, true, true, 10.0f)
    {
        this.BDAEJHHGMPP = DACPJPKFMAG;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "GetGuardianMissionReward";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.BDAEJHHGMPP;
        pDVar2["mission_id"] = iStack_10c;
        return;
    }
}