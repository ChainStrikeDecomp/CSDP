public class HttpData_GetWorldBossAttackMain : HttpData
{
    public HttpData_GetWorldBossAttackMain() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetWorldBossAttackMain";
        return;
    }

}