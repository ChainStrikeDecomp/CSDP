using System;
using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this exists to facilitate managing a private server, where the PS defines all domains (including domains normally owned by c2u, such as hive/promotion).
public class HttpData_GetGameUrls : HttpData
{
    private NetworkManager.ServerType LFEDPDGKNNK;

    public HttpData_GetGameUrls(NetworkManager.ServerType LFEDPDGKNNK) : base(true, true, true, 10.0f)
    {
        base.Init();
        this.LFEDPDGKNNK = LFEDPDGKNNK;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetGameUrls";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["server_type"] = LFEDPDGKNNK;
        return;
    }

}