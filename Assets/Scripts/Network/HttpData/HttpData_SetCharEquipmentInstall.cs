using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetCharEquipmentInstall : HttpData
{
    private int PLCGDBEDDCA;
    private int FNPKEAMNAMI;
    private int ACCMJELGPBF;

    public HttpData_SetCharEquipmentInstall(int LHKPECKFEBM, int DAHNNHKLOEJ, GameDefine.ERELIC_SLOT MKGNKPBIJKC) : base(true, true, true, 10.0f)
    {
        this.PLCGDBEDDCA = LHKPECKFEBM;
        this.FNPKEAMNAMI = DAHNNHKLOEJ;
        this.ACCMJELGPBF = (int)MKGNKPBIJKC;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_11c;
        int iStack_118;
        int iStack_114;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "SetCharEquipmentInstall";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.PLCGDBEDDCA;
        pDVar2["char_uid"] = iStack_114;
        iStack_118 = this.FNPKEAMNAMI;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["equipment_uid"] = iStack_118;
        iStack_11c = this.ACCMJELGPBF;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["relic_location"] = iStack_11c;
        return;
    }

}