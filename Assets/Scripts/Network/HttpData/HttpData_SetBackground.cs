using System.Collections.Generic;

public class HttpData_SetBackground : HttpData
{
    private int KPKLJAJKFIN;

    public HttpData_SetBackground(int JCCKOJJLIHL) : base(true, true, true, 10.0f)
    {
        this.KPKLJAJKFIN = JCCKOJJLIHL;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "SetBackground";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.KPKLJAJKFIN;
        this_00["bg_id"] = iStack_24;
        return;
    }

}