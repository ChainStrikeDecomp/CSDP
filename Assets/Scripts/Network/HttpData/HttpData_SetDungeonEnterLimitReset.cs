using System.Collections.Generic;

public class HttpData_SetDungeonEnterLimitReset : HttpData
{
    private int BBFCMHFAHJH;

    public HttpData_SetDungeonEnterLimitReset(int BOPIODIANLI) : base(true, true, true, 10.0f)
    {
        this.BBFCMHFAHJH = BOPIODIANLI;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "SetDungeonEnterLimitReset";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.BBFCMHFAHJH;
        this_00["stage_id"] = iStack_24;
        return;
    }

}