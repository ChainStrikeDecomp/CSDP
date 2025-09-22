using static GameDefine;
using System.Collections.Generic;

public class HttpData_GmsNoticeFix : HttpData
{
    public HttpData_GmsNoticeFix() : base(true, true, false, 10)
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GmsNoticeFix";
        return;
    }
}