using System.Collections.Generic;

public class HttpData_MagicShopBuy : HttpData
{
    private int MNJPEEJCNNJ;

    public HttpData_MagicShopBuy(int OMAAIPIHBPC) : base(true, true, true, 10.0f)
    {
        this.MNJPEEJCNNJ = OMAAIPIHBPC;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "MagicShopBuy";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.MNJPEEJCNNJ;
        this_00["slot_num"] = iStack_24;
        return;
    }

}