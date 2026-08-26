public class HttpData_AttendanceReward : HttpData
{
    public HttpData_AttendanceReward() : base(true, true, false, 10.0f)
    {
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "AttendanceReward";
        return;
    }

}