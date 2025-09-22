using static GameDefine;
using System.Collections.Generic;
using System;

public class HttpData_FriendRequestAccept : HttpData
{
    private long LBEGKNCFBCD;
    private string FLBCPGHOLPP;

    public HttpData_FriendRequestAccept(long BOGMMLKOHFN, string OGMGIPMNILF) : base(true, true, true, 10) 
    {
        this.LBEGKNCFBCD = BOGMMLKOHFN;
        this.FLBCPGHOLPP = OGMGIPMNILF;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "FriendRequestAccept";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        pDVar2["target_user_id"] = this.LBEGKNCFBCD;
        return;
    }

    public String GetNicknameForErrorMsg()
    {
        return this.FLBCPGHOLPP;
    }

}