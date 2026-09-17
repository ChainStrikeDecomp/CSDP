using System;
using System.Collections.Generic;

public class HttpData_GetUserInfo : HttpData
{
    private long HBIPFJJNAIO;

    public HttpData_GetUserInfo(long NCBKBOGDOJO) : base(true, true, true, 10.0f)
    {
        this.HBIPFJJNAIO = NCBKBOGDOJO;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetUserInfo";
        this_00 = this.PBMMIGPANOB;
        iStack_28 = this.HBIPFJJNAIO;
        this_00["target_user_id"] = iStack_28;
        return;
    }

}