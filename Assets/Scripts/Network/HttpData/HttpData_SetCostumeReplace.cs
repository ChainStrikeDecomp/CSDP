using System.Collections.Generic;

public class HttpData_SetCostumeReplace : HttpData
{
    private int GGMNCOBOAAD;
    private int BMEKPCIALOF;

    public HttpData_SetCostumeReplace(int GIJEBHDJGDL, int DCAOJEOGECJ) : base(true, true, true, 10.0f)
    {
        this.GGMNCOBOAAD = GIJEBHDJGDL;
        this.BMEKPCIALOF = DCAOJEOGECJ;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetCostumeReplace";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.GGMNCOBOAAD;
        pDVar2["char_uid"] = iStack_34;
        iStack_38 = this.BMEKPCIALOF;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["costume_uid"] = iStack_38;
        return;
    }

}