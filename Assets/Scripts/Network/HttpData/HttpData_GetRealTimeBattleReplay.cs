public class HttpData_GetRealTimeBattleReplay : HttpData
{
    private string APIPACFBJFH;
    private string KBILDKMEKDO;

    public HttpData_GetRealTimeBattleReplay(string NDOJCDELABO, string KKBDEMFGPKN) : base(true, true, true, 10.0f)
    {
        this.APIPACFBJFH = NDOJCDELABO;
        this.KBILDKMEKDO = KKBDEMFGPKN;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "GetRealTimeBattleReplay";
        this.PBMMIGPANOB["real_time_battle_id"] = this.APIPACFBJFH;
        this.PBMMIGPANOB["battle_room_name"] = this.KBILDKMEKDO;
        return;
    }

}