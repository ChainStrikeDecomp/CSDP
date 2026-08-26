public class HttpData_SetRefreshLobbyInfo : HttpData
{
    public HttpData_SetRefreshLobbyInfo() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetRefreshLobbyInfo";
        return;
    }

}