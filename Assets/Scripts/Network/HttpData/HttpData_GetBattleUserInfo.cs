using System;
using System.Collections.Generic;

public class HttpData_GetBattleUserInfo : HttpData
{
    private long PKCPCMBDMCL;

    public HttpData_GetBattleUserInfo(int BBCJJLPGJBM) : base(true, true, true, 10.0f)
    {
        this.PKCPCMBDMCL = BBCJJLPGJBM;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetBattleUserInfo";
        this_00 = this.PBMMIGPANOB;
        iStack_28 = this.PKCPCMBDMCL;
        this_00["battle_user_id"] = iStack_28;
        return;
    }

}