using static GameDefine;
using System.Collections.Generic;

public class HttpData_GetRecommendGuildInfo : HttpData
{
    private int HCFGAIMGMNB;

    public HttpData_GetRecommendGuildInfo(int BEHCDJMPLOH) : base(true, true, true, 10)
    {
        this.HCFGAIMGMNB = BEHCDJMPLOH;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "GetRecommendGuildInfo";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["member_count"] = this.HCFGAIMGMNB;
        return;
    }
}