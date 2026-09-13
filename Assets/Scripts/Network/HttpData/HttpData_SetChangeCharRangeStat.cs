using System.Collections.Generic;

public class HttpData_SetChangeCharRangeStat : HttpData
{
    private int KFAHLAJBEMD;
    private GameDefine.EEQUIPMENT_STAT_TYPE KPKAOKFMLNB;

    public HttpData_SetChangeCharRangeStat(int IGABIDDCIDL, GameDefine.EEQUIPMENT_STAT_TYPE HFEFCPNKIIN) : base(true, true, true, 10.0f)
    {
        this.KFAHLAJBEMD = IGABIDDCIDL;
        this.KPKAOKFMLNB = HFEFCPNKIIN;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int uStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetChangeCharRangeStat";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.KFAHLAJBEMD;
        pDVar2["char_uid"] = iStack_34;
        pDVar2 = this.PBMMIGPANOB;
        uStack_38 = (int)this.KPKAOKFMLNB;
        pDVar2["change_stat_id"] = uStack_38;
        return;
    }

}