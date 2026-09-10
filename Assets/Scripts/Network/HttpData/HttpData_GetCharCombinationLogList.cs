public class HttpData_GetCharCombinationLogList : HttpData
{
    public HttpData_GetCharCombinationLogList() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetCharCombinationLogList";
        return;
    }
}