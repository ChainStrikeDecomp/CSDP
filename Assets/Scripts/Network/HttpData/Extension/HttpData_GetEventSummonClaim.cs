using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this is an extension for event management.
public class HttpData_GetEventSummonClaim : HttpData
{
    private int eventID;
    private int dataID;
    private int slot;

    public HttpData_GetEventSummonClaim(int eventID, int dataID, int slot) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        this.dataID = dataID;
        this.slot = slot;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetEventSummonClaim";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["event_id"] = eventID;
        pDVar2["data_id"] = dataID;
        pDVar2["slot"] = slot;
        return;
    }

}