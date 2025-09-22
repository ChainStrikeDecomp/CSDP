using static GameDefine;
using System.Collections.Generic;
using System;

public class HttpData_GetGuildInfo : HttpData
{
    private long IEMKGIGPGBA;

    public HttpData_GetGuildInfo(long NNMKLABDELJ) : base(true, true, true, 10)
    {
        this.IEMKGIGPGBA = NNMKLABDELJ;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "GetGuildInfo";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["guild_uid"] = this.IEMKGIGPGBA;
        return;
    }
}