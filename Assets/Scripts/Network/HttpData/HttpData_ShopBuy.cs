using System.Collections.Generic;

public class HttpData_ShopBuy : HttpData
{
    private int HFPIEDKCAHB;

    public HttpData_ShopBuy(int IEKAFBPOIKM) : base(true, true, true, 10.0f)
    {
        this.HFPIEDKCAHB = IEKAFBPOIKM;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "ShopBuy";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.HFPIEDKCAHB;
        this_00["shop_id"] = iStack_24;
        return;
    }

}