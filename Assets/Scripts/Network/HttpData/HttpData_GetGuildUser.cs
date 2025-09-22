using static GameDefine;
using System.Collections.Generic;

public class HttpData_GetGuildUser : HttpData
{
    private long LBEGKNCFBCD;

    public HttpData_GetGuildUser(long BOGMMLKOHFN = 0) : base(true, true, true, 10)
    {
        if ((BOGMMLKOHFN) == (0))
        {
            var this_00 = UserInfo.Instance;
            var GStack_f8 = this_00.UserInfoObj;
            BOGMMLKOHFN = GStack_f8.mUserId;
        }
        this.LBEGKNCFBCD = BOGMMLKOHFN;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;

        this.GKKBDGHNDAL["api_name"] = "GetGuildUser";
        this_00 = this.PBMMIGPANOB;
        this_00["target_user_id"] = this.LBEGKNCFBCD;
        return;
    }
}