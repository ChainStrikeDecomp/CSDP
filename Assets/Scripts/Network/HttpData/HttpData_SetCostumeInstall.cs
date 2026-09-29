using System.Collections.Generic;

public class HttpData_SetCostumeInstall : HttpData
{
    private int PLCGDBEDDCA;
    private int AJKCKJJFDBI;

    public HttpData_SetCostumeInstall(int LHKPECKFEBM, int DAHNNHKLOEJ) : base(true, true, true, 10.0f)
    {
        this.PLCGDBEDDCA = LHKPECKFEBM;
        this.AJKCKJJFDBI = DAHNNHKLOEJ;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetCostumeInstall";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.PLCGDBEDDCA;
        pDVar2["char_uid"] = iStack_34;
        iStack_38 = this.AJKCKJJFDBI;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["costume_uid"] = iStack_38;
        return;
    }

}