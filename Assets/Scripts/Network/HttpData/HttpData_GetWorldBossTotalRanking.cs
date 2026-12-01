using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetWorldBossTotalRanking : HttpData
{
    public HttpData_GetWorldBossTotalRanking() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_f8;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetWorldBossTotalRanking";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_f8 = this_00.UserInfoObj;
        iStack_28 = GStack_f8.mUserId;
        this_01["user_id"] = iStack_28;
        return;
    }
}