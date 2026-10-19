public class HttpData_StartRankBattleMatching : HttpData
{
    public HttpData_StartRankBattleMatching() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "StartRankBattleMatching";
        return;
    }
}