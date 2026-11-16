using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this is an extension for event management.
public class HttpData_GetEventCraftingClaim : HttpData
{
    private int eventID;
    private int dataID;

    public HttpData_GetEventCraftingClaim(int eventID, int dataID) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        this.dataID = dataID;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetEventCraftingClaim";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["event_id"] = eventID;
        pDVar2["data_id"] = dataID;
        return;
    }

}