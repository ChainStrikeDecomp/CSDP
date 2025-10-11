using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetCharTranscendence : HttpData
{
    private int GGMNCOBOAAD;
    private List<int> BFGGKHDCDEB;

    public HttpData_SetCharTranscendence(int GIJEBHDJGDL, List<int> KONCPDAKEEJ) : base(true, true, true, 10.0f)
    {
        this.GGMNCOBOAAD = GIJEBHDJGDL;
        this.BFGGKHDCDEB = KONCPDAKEEJ;
        base.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetCharTranscendence";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.GGMNCOBOAAD;
        pDVar2["char_uid"] = iStack_10c;
        this.PBMMIGPANOB["use_char_uid_list"] = this.BFGGKHDCDEB;
        return;
    }
}