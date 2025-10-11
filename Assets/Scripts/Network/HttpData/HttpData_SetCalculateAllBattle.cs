using System.Collections.Generic;

public class HttpData_SetCalculateAllBattle : HttpData
{
    public HttpData_SetCalculateAllBattle() : base(false, false, false, 10.0f)
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetCalculateAllBattle";
        return;
    }
}