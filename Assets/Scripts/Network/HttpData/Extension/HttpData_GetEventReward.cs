using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this is an extension for event management.
public class HttpData_GetEventReward : HttpData
{
    private int eventID;
    private int claimID;

    public HttpData_GetEventReward(int eventID, int claimID) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        this.claimID = claimID;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetEventReward";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["event_id"] = eventID;
        pDVar2["claim_id"] = claimID;
        return;
    }

}