using System.Collections.Generic;

public class HttpData_GetLegendCombinationPointReward : HttpData
{
    private int IJJNPDEFMJL;

    public enum eTYPE
    {
        SELECT_5_STAR = 0,
        SELECT_LEGEND = 1
    }

    public HttpData_GetLegendCombinationPointReward(HttpData_GetLegendCombinationPointReward.eTYPE EODEHPPLFGM) : base(true, true, true, 10.0f)
    {
        this.IJJNPDEFMJL = (int)EODEHPPLFGM;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "GetLegendCombinationPointReward";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.IJJNPDEFMJL;
        this_00["type"] = iStack_24;
        return;
    }

}