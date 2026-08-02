using System.Collections.Generic;

public class HttpData_PrequelSkip : HttpData
{
    public HttpData_PrequelSkip() : base(false, false, false, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Stage this_00;
        object value;
        Dictionary<string, object> this_01;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "PrequelSkip";
        this_01 = this.PBMMIGPANOB;
        this_00 = Stage.Instance;
        iStack_24 = this_00.CurrentRoundIndex;
        this_01["round_index"] = iStack_24;
        return;
    }
}