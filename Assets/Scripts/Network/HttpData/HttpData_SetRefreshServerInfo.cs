public class HttpData_SetRefreshServerInfo : HttpData
{
    public HttpData_SetRefreshServerInfo() : base(false, false, true, 10)
    {
        base.Init();
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetRefreshServerInfo";
        return;
    }
}