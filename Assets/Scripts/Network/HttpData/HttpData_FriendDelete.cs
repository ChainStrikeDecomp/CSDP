using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_FriendDelete : HttpData
{
    private List<long> BKFMFICMPDF;
    private int IJJNPDEFMJL;

    public HttpData_FriendDelete(List<long> ALJLBKKCLKN, int OMFLOJFMKNO) : base(true, true, true, 10.0f)
    {
        this.IJJNPDEFMJL = 2;
        this.BKFMFICMPDF = ALJLBKKCLKN;
        this.IJJNPDEFMJL = OMFLOJFMKNO;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "FriendDelete";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        this.PBMMIGPANOB["target_user_id_list"] = this.BKFMFICMPDF;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.IJJNPDEFMJL;
        pDVar2["type"] = iStack_10c;
        return;
    }

}