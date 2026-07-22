using System;
using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// This exists to fill the gap left by removing Hive auth.
public class HttpData_GetHiveAuthServer : HttpData
{
    private NetworkManager.ServerType LFEDPDGKNNK;

    public HttpData_GetHiveAuthServer(NetworkManager.ServerType LFEDPDGKNNK) : base(true, true, true, 10.0f)
    {
        base.Init();
        this.LFEDPDGKNNK = LFEDPDGKNNK;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetAuthServer";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["server_type"] = LFEDPDGKNNK;
        return;
    }

}