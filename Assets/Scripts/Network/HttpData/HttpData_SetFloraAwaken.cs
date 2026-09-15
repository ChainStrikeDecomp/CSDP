using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetFloraAwaken : HttpData
{
    private List<int> GLOPBNLOOKJ;

    public HttpData_SetFloraAwaken(List<int> NGDLEGNGNAP) : base(true, true, true, 10.0f)
    {
        this.GLOPBNLOOKJ = NGDLEGNGNAP;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetFloraAwaken";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        this_01["user_id"] = iStack_38;
        this.PBMMIGPANOB["uid_array"] = this.GLOPBNLOOKJ;
        return;
    }

}