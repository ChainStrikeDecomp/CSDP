using static GameDefine;
using System.Collections.Generic;

public class HttpData_DBReset : HttpData
{
    public HttpData_DBReset() : base(false, true, true, 10) 
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_f8;

        this.GKKBDGHNDAL["api_name"] = "SetResetUser";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_f8 = this_00.UserInfoObj;
        this_01["user_id"] = GStack_f8.mUserId;
        return;
    }
}