using System.Collections.Generic;

public class HttpData_SetChangeCostumeStatType : HttpData
{
    private int NIDCMFPIJFA;
    private GameDefine.EEQUIPMENT_STAT_TYPE KPKAOKFMLNB;

    public HttpData_SetChangeCostumeStatType(int HDFGLLPJDHI, GameDefine.EEQUIPMENT_STAT_TYPE HFEFCPNKIIN) : base(true, true, true, 10.0f)
    {
        this.NIDCMFPIJFA = HDFGLLPJDHI;
        this.KPKAOKFMLNB = HFEFCPNKIIN;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int uStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetChangeCostumeStatType";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.NIDCMFPIJFA;
        pDVar2["costume_uid"] = iStack_34;
        pDVar2 = this.PBMMIGPANOB;
        uStack_38 = (int)this.KPKAOKFMLNB;
        pDVar2["change_stat_type"] = uStack_38;
        return;
    }

}