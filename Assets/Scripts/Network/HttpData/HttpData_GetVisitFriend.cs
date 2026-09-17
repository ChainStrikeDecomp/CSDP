using System.Collections.Generic;

public class HttpData_GetVisitFriend : HttpData
{
    private long HEMIHLCOBLA;

    public HttpData_GetVisitFriend(long HBKDNMBEJPE) : base(true, true, true, 10.0f)
    {
        this.HEMIHLCOBLA = HBKDNMBEJPE;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        long iStack_28;

        this.GKKBDGHNDAL["api_name"] = "GetVisitFriend";
        this_00 = this.PBMMIGPANOB;
        iStack_28 = this.HEMIHLCOBLA;
        this_00["visit_user_id"] = iStack_28;
        return;
    }

}