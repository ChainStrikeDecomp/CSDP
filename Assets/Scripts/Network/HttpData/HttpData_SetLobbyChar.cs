using System;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;

public class HttpData_SetLobbyChar : HttpData
{
    private List<int> JIGBOFHFDJB;

    public HttpData_SetLobbyChar(List<int> ONKIHBGAADL) : base(true, true, true, 10.0f)
    {
        List<int> this_00;

        this_00 = new();
        this.JIGBOFHFDJB = this_00;
        this.JIGBOFHFDJB = ONKIHBGAADL;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetLobbyChar";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        this_01["user_id"] = iStack_38;
        this.PBMMIGPANOB["char_uid_list"] = this.JIGBOFHFDJB;
        return;
    }

}