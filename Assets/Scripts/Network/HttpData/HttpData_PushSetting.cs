using System.Collections.Generic;

public class HttpData_PushSetting : HttpData
{
    private int KCKIHELPMGL;

    public HttpData_PushSetting(int AAHGBIFJMHM) : base(false, false, true, 10.0f)
    {
        this.KCKIHELPMGL = AAHGBIFJMHM;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "PushSetting";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.KCKIHELPMGL;
        this_00["push_state"] = iStack_24;
        return;
    }

}