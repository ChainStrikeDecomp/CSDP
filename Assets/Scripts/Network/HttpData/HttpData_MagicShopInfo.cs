using System.Collections.Generic;

public class HttpData_MagicShopInfo : HttpData
{
    private bool JOKAFHGEFCK;

    public HttpData_MagicShopInfo(bool EGCLLLGJOHK) : base(true, true, true, 10.0f)
    {
        this.JOKAFHGEFCK = EGCLLLGJOHK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;

        this.GKKBDGHNDAL["api_name"] = "MagicShopInfo";
        this_00 = this.PBMMIGPANOB;
        var auStack_24 = this.JOKAFHGEFCK;
        this_00["payment_renewal"] = auStack_24;
        return;
    }
}