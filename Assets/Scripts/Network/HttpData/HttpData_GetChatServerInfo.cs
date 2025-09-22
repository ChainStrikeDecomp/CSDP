using static GameDefine;
using System.Collections.Generic;

public class HttpData_GetChatServerInfo : HttpData
{
    private long ABKCOHNDKKG;

    public HttpData_GetChatServerInfo(long DACPJPKFMAG) : base(true, false, false, 10) 
    {
        this.ABKCOHNDKKG = DACPJPKFMAG;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;

        this.GKKBDGHNDAL["api_name"] = "GetChatServerInfo";
        this_00 = this.PBMMIGPANOB;
        this_00["user_id"] = this.ABKCOHNDKKG;
        return;
    }
}