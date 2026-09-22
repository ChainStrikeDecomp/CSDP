using System.Collections.Generic;

public class HttpData_SetCostumeVisible : HttpData
{
    private int NIDCMFPIJFA;
    private GameDefine.ECOSTUME_VISIBLE_TYPE BMGCBMENEBL;

    public HttpData_SetCostumeVisible(int HDFGLLPJDHI, GameDefine.ECOSTUME_VISIBLE_TYPE NLFKJJCINNA) : base(true, true, true, 10.0f)
    {
        this.NIDCMFPIJFA = HDFGLLPJDHI;
        this.BMGCBMENEBL = NLFKJJCINNA;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetCostumeVisible";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.NIDCMFPIJFA;
        pDVar2["costume_uid"] = iStack_34;
        iStack_38 = (int)this.BMGCBMENEBL;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["visible_type"] = iStack_38;
        return;
    }

}