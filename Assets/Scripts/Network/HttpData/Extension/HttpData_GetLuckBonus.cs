using System;
using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this exists to facilitate managing a private server, where the PS defines all domains (including domains normally owned by c2u, such as hive/promotion).
public class HttpData_GetLuckBonus : HttpData
{
    public HttpData_GetLuckBonus() : base(true, true, true, 10.0f)
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetLuckBonus";
        return;
    }

}