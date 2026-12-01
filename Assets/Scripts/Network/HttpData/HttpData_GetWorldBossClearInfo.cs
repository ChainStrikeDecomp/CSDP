using System.Collections.Generic;

public class HttpData_GetWorldBossClearInfo : HttpData
{
    private int PLDKOJHFFHA;
    private int CFKDLBGBEHK;

    public HttpData_GetWorldBossClearInfo(int KNDBPBKEGJA, int MAEBMMAJDBC) : base(true, true, true, 10.0f)
    {
        this.PLDKOJHFFHA = KNDBPBKEGJA;
        this.CFKDLBGBEHK = MAEBMMAJDBC;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "GetWorldBossClearInfo";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.PLDKOJHFFHA;
        pDVar2["boss_id"] = iStack_34;
        iStack_38 = this.CFKDLBGBEHK;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["grade_id"] = iStack_38;
        return;
    }

}