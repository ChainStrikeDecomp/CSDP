public class HttpData_SetRefreshSpecialMissionInfo : HttpData
{
    public HttpData_SetRefreshSpecialMissionInfo() : base(true, true, false, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetRefreshSpecialMissionInfo";
        return;
    }

}