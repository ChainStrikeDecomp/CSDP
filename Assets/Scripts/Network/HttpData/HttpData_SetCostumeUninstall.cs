using System.Collections.Generic;

public class HttpData_SetCostumeUninstall : HttpData
{
    private int AJKCKJJFDBI;

    public HttpData_SetCostumeUninstall(int PGGFKLCBGHP) : base(true, true, true, 10.0f)
    {
        this.AJKCKJJFDBI = PGGFKLCBGHP;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "SetCostumeUninstall";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.AJKCKJJFDBI;
        this_00["costume_uid"] = iStack_24;
        return;
    }

}