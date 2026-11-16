using System.Collections.Generic;

// THIS CLASS DOES NOT EXIST IN CHAIN STRIKE OFFICIAL.
// this is an extension for event management.
public class HttpData_GetEventCraftingRoll : HttpData
{
    private int eventID;
    private int dataID;
    private int setID;
    private int slotID;
    private int statType;
    private List<int> lockedStats;

    public HttpData_GetEventCraftingRoll(int eventID, int dataID, int setID, int slotID, int statType) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        this.dataID = dataID;
        this.setID = setID;
        this.slotID = slotID;
        this.statType = statType;
        this.lockedStats = new();
        base.Init();
    }

    public HttpData_GetEventCraftingRoll(int eventID, int dataID, int setID, int slotID, int statType, List<int> lockedStats) : base(true, true, true, 10.0f)
    {
        this.eventID = eventID;
        this.dataID = dataID;
        this.setID = setID;
        this.slotID = slotID;
        this.statType = statType;
        this.lockedStats = lockedStats;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GetEventCraftingRoll";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["event_id"] = eventID;
        pDVar2["data_id"] = dataID;
        pDVar2["set_id"] = setID;
        pDVar2["slot_id"] = slotID;
        pDVar2["main_stat_id"] = statType;
        pDVar2["locked_stats"] = lockedStats;
        return;
    }

}