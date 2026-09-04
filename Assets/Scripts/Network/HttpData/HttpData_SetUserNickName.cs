using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetUserNickName : HttpData
{
    private string GDHKNNDIAGJ;
    private bool DICICDPADMG;

    public HttpData_SetUserNickName(string JGLNJCFACOI, bool DDMNFCJNICE) : base(true, true, true, 10.0f)
    {
        GDHKNNDIAGJ = JGLNJCFACOI;
        DICICDPADMG = DDMNFCJNICE;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetUserNickname";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        this.PBMMIGPANOB["nickname"] = this.GDHKNNDIAGJ;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["new_user"] = this.DICICDPADMG;
        return;
    }
}