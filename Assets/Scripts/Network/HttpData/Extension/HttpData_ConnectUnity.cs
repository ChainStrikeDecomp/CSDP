using System;
using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this exists to facilitate connecting Unity accounts to CSDP accounts.
public class HttpData_ConnectUnity : HttpData
{
    private string unityToken;

    public HttpData_ConnectUnity(string unityToken) : base(true, true, true, 10.0f)
    {
        this.unityToken = unityToken;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "ConnectUnity";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["access_token"] = unityToken;
        return;
    }

}