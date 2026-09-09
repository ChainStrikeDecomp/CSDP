public class HttpData_GetSummonPointReward : HttpData
{
    public HttpData_GetSummonPointReward() : base(true, true, true, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetSummonPointReward";
        return;
    }
}