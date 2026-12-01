using System.Collections.Generic;

public class HttpData_BuyEnergyOfDimension : HttpData
{
    private int JGPBHLJCLAD;

    public HttpData_BuyEnergyOfDimension(int IDKBGMDNJGG) : base(true, true, true, 10.0f)
    {
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "BuyEnergyOfDimension";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.JGPBHLJCLAD;
        this_00["stage_id"] = iStack_24;
        return;
    }

}