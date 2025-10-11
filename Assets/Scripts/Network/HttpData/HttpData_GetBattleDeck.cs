using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetBattleDeck : HttpData
{
    private long HBIPFJJNAIO;

    public HttpData_GetBattleDeck(long NCBKBOGDOJO = -1) : base(true, true, false, 10.0f)
    {
        UserInfo pUVar1;
        UserInfoObj local_108;

        pUVar1 = UserInfo.Instance;
        local_108 = pUVar1.UserInfoObj;
        this.HBIPFJJNAIO = local_108.mUserId;
        this.Init();
        if ((NCBKBOGDOJO) == (-(1)))
        {
            pUVar1 = UserInfo.Instance;
            local_108 = pUVar1.UserInfoObj;
            this.HBIPFJJNAIO = local_108.mUserId;
        }
        else
        {
            this.HBIPFJJNAIO = NCBKBOGDOJO;
        }
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetBattleDeck";
        this_00 = this.PBMMIGPANOB;
        iStack_28 = this.HBIPFJJNAIO;
        this_00["user_id"] = iStack_28;
        return;
    }
}