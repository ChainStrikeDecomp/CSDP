public class HttpData_GetCharList : HttpData
{
    public HttpData_GetCharList() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetCharList";
        return;
    }

}