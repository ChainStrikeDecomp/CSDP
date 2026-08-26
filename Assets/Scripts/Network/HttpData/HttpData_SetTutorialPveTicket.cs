public class HttpData_SetTutorialPveTicket : HttpData
{
    public HttpData_SetTutorialPveTicket() : base(false, false, true, 10.0f)
    {
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetTutorialPveTicket";
        return;
    }
}