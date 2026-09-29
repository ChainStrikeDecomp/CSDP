using System.Collections.Generic;

public class HttpData_SellCostume : HttpData
{
    private List<int> FELCCAILBBO;

    public HttpData_SellCostume(List<int> OKDNEIIOALG) : base(true, true, true, 10.0f)
    {
        this.FELCCAILBBO = OKDNEIIOALG;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SellCostume";
        this.PBMMIGPANOB["costume_uid_list"] = this.FELCCAILBBO;
        return;
    }

}