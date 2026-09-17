using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_FriendshipPointSend : HttpData
{
    private List<long> HGACHJCHOFL;

    public HttpData_FriendshipPointSend(List<long> CPMFBCJPMFF) : base(true, true, true, 10.0f)
    {
        this.HGACHJCHOFL = CPMFBCJPMFF;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "FriendshipPointSend";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        this_01["user_id"] = iStack_38;
        this.PBMMIGPANOB["friend_user_id_list"] = this.HGACHJCHOFL;
        return;
    }

}