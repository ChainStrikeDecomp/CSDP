using System.Collections.Generic;

public class HttpData_BuyWorldBossAttackGoods : HttpData
{
    private int JCGOLCBOPCA;

    public HttpData_BuyWorldBossAttackGoods(int COEHGPCFLLE) : base(true, true, true, 10.0f)
    {
        this.JCGOLCBOPCA = COEHGPCFLLE;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_24;

        this.GKKBDGHNDAL["api_name"] = "BuyWorldBossAttackGoods";
        this_00 = this.PBMMIGPANOB;
        iStack_24 = this.JCGOLCBOPCA;
        this_00["season"] = iStack_24;
        return;
    }
}