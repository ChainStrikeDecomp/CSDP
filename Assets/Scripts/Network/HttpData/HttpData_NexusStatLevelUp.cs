using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_NexusStatLevelUp : HttpData
{
    private int JJILCOAGFNC;
    private int CNMNENGMGAL;

    public HttpData_NexusStatLevelUp(int OPDMCKONCHI, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD) : base(true, true, true, 10.0f)
    {
        this.JJILCOAGFNC = OPDMCKONCHI;
        this.CNMNENGMGAL = (int)HFGKJGGEGHD;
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

        this.GKKBDGHNDAL["api_name"] = "NexusStatLevelUp";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.JJILCOAGFNC;
        pDVar2["nexus_uid"] = iStack_114;
        iStack_118 = this.CNMNENGMGAL;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stat_type"] = iStack_118;
        return;
    }

}