using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetWorldBossCommunityRanking : HttpData
{
    private int PLDKOJHFFHA;

    public HttpData_GetWorldBossCommunityRanking(int KNDBPBKEGJA) : base(true, true, true, 10.0f)
    {
        this.PLDKOJHFFHA = KNDBPBKEGJA;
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

        this.GKKBDGHNDAL["api_name"] = "GetWorldBossCommunityRanking";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.PLDKOJHFFHA;
        pDVar2["boss_id"] = iStack_10c;
        return;
    }
}