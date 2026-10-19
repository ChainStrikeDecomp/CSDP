using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetBattleInfo : HttpData
{
    private GameDefine.EBATTLE_RANK_REQUEST_TYPE EPOPKBIGNHM;

    public HttpData_GetBattleInfo(GameDefine.EBATTLE_RANK_REQUEST_TYPE AHBOBHCBDAO) : base(true, false, true, 10.0f)
    {
        this.EPOPKBIGNHM = AHBOBHCBDAO;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int uStack_118;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "GetBattleInfo";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        var uStack_114 = 100;
        pDVar2["end_rank"] = uStack_114;
        pDVar2 = this.PBMMIGPANOB;
        uStack_118 = (int)this.EPOPKBIGNHM;
        pDVar2["request_type"] = uStack_118;
        return;
    }

}