using static GameDefine;
using System.Collections.Generic;
using System;

public class HttpData_FriendRequestSend : HttpData
{
    private long LBEGKNCFBCD;
    private string FLBCPGHOLPP;
    private string BOMEKNPGEDF;

    public HttpData_FriendRequestSend(long BOGMMLKOHFN, string CMBOGGHNNOH) : base(true, true, true, 10)
    {
        this.FLBCPGHOLPP = string.Empty;
        this.BOMEKNPGEDF = string.Empty;
        this.LBEGKNCFBCD = BOGMMLKOHFN;
        this.BOMEKNPGEDF = CMBOGGHNNOH;
        base.Init();
    }

    public HttpData_FriendRequestSend(string CMBOGGHNNOH) : base(true, true, true, 10)
    {
        this.FLBCPGHOLPP = CMBOGGHNNOH;
        this.LBEGKNCFBCD = 0;
        this.BOMEKNPGEDF = CMBOGGHNNOH;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "FriendRequestSend";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["target_user_id"] = this.LBEGKNCFBCD;
        this.PBMMIGPANOB["target_nickname"] = this.FLBCPGHOLPP;
        return;
    }

    public String GetNicknameForErrorMsg()
    {
        return this.BOMEKNPGEDF;
    }

}