using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this is an extension for event management.
public class HttpData_GetEventQuestProgress : HttpData
{
    private int eventID;

    public HttpData_GetEventQuestProgress(int eventID) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetEventQuestProgress";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["event_id"] = eventID;
        return;
    }

}