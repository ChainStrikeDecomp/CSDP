using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_NexusBuffLevelUp : HttpData
{
    private int JJILCOAGFNC;
    private int DDFKFLMBLLG;

    public HttpData_NexusBuffLevelUp(int OPDMCKONCHI, int PJEEILFNMPA) : base(true, true, true, 10.0f)
    {
        this.JJILCOAGFNC = OPDMCKONCHI;
        this.DDFKFLMBLLG = PJEEILFNMPA;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_118;
        int iStack_114;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "NexusBuffLevelUp";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.JJILCOAGFNC;
        pDVar2["nexus_uid"] = iStack_114;
        iStack_118 = this.DDFKFLMBLLG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["buff_id"] = iStack_118;
        return;
    }

}