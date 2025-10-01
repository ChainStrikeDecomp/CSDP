using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetMailBoxItemReward : HttpData
{
    private List<int> HGACHJCHOFL;
    private List<int> AEKFCHEGDIL;

    public HttpData_GetMailBoxItemReward(List<int> CPMFBCJPMFF, List<int> NOFANGLEKFE) : base(true, true, true, 10f)
    {
        this.HGACHJCHOFL = CPMFBCJPMFF;
        this.AEKFCHEGDIL = NOFANGLEKFE;
        this.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "GetMailBoxItemReward";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        this_01["user_id"] = iStack_38.ToString();
        this.PBMMIGPANOB["mail_index_list"] = this.HGACHJCHOFL;
        this.PBMMIGPANOB["switch_reward_id_list"] = this.AEKFCHEGDIL;
        return;
    }
}