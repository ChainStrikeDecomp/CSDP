using System;
using System.Collections.Generic;

public class HttpData_GetUserInfoByPlayerId : HttpData
{
    private long DJMPGNMGKIL;

    public HttpData_GetUserInfoByPlayerId(long APDMCCFLHHK) : base(true, true, true, 10.0f)
    {
        this.DJMPGNMGKIL = APDMCCFLHHK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetUserInfoByPlayerId";
        this_00 = this.PBMMIGPANOB;
        iStack_28 = this.DJMPGNMGKIL;
        this_00["player_id"] = iStack_28;
        return;
    }
}