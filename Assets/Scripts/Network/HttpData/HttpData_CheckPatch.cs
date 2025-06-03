using System;
using System.Collections.Generic;

public class HttpData_CheckPatch : HttpData
{
    public HttpData_CheckPatch() : base(true, true, true, 10.0f)
    {
        Dictionary<string, object> this_00;

        base.Init();
        this_00 = this.GKKBDGHNDAL;
        this_00["user_id"] = 0;
    }

    protected override void SetSpecificData()
    {
        object pUVar1;
        Dictionary<string, object> pDVar2;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "CheckPatch";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = UPVersionInfo.GameIndexByAppID;
        pDVar2["game_index"] = iStack_34;
        pDVar2 = this.PBMMIGPANOB;
        pUVar1 = UPVersionInfo.AppVersion;
        pDVar2["app_version"] = pUVar1;
        pDVar2 = this.PBMMIGPANOB;
        pUVar1 = EditorGameOption.ServerAppVersion;
        pDVar2["server_version"] = pUVar1;
        return;
    }

}