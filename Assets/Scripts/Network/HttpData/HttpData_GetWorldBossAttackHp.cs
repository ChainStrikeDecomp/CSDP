using static GameDefine;
using System.Collections.Generic;

public class HttpData_GetWorldBossAttackHp : HttpData
{
    private int JCGOLCBOPCA;

    public HttpData_GetWorldBossAttackHp(int COEHGPCFLLE) : base(false, false, false, 10)
    {
        this.JCGOLCBOPCA = COEHGPCFLLE;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_01;

        this.GKKBDGHNDAL["api_name"] = "GetWorldBossAttackHp";
        this_01 = this.PBMMIGPANOB;
        this_01["season"] = this.JCGOLCBOPCA;
        return;
    }
}