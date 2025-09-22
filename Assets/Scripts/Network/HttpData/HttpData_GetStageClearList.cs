using static GameDefine;
using System.Collections.Generic;

public class HttpData_GetStageClearList : HttpData
{
    private long ABKCOHNDKKG;
    private int HALFJOCFOJB;

    public HttpData_GetStageClearList(long LACPDNMMLBI, int NLPEBJDIPAD) : base(true, true, true, 10)
    {
        this.ABKCOHNDKKG = LACPDNMMLBI;
        this.HALFJOCFOJB = NLPEBJDIPAD;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetStageClearList";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["user_id"] = this.ABKCOHNDKKG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_grade"] = this.HALFJOCFOJB;
        return;
    }
}