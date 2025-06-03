public class HttpData_GetWorldBossMain : HttpData
{
    public HttpData_GetWorldBossMain() : base(true, true, true, 10.0f)
    {
        base.Init();
    }

    public new void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetWorldBossMain";
        return;
    }

}