using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_CronusHiddenDungeonStart : HttpData
{
    private int BBFCMHFAHJH;
    private List<int> JEMMLPIMPNF;

    public HttpData_CronusHiddenDungeonStart(int BOPIODIANLI, List<int> MHGEKMPGALC) : base(true, true, true, 10.0f)
    {
        this.BBFCMHFAHJH = BOPIODIANLI;
        this.JEMMLPIMPNF = MHGEKMPGALC;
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

        this.GKKBDGHNDAL["api_name"] = "CronusHiddenDungeonStart";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.BBFCMHFAHJH;
        pDVar2["stage_id"] = iStack_10c;
        this.PBMMIGPANOB["char_uid_list"] = this.JEMMLPIMPNF;
        return;
    }

}