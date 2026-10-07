public class HttpData_GetDayDungeonInfo : HttpData
{
    public HttpData_GetDayDungeonInfo() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetDayDungeonInfo";
        return;
    }
}