using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetCharEquipmentUninstall : HttpData
{
    private int PLCGDBEDDCA;
    private int FNPKEAMNAMI;

    public HttpData_SetCharEquipmentUninstall(int LHKPECKFEBM, int DAHNNHKLOEJ) : base(true, true, true, 10.0f)
    {
        this.PLCGDBEDDCA = LHKPECKFEBM;
        this.FNPKEAMNAMI = DAHNNHKLOEJ;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_118;
        int iStack_114;
        long iStack_110;
        UserInfoObj GStack_108;
        this.GKKBDGHNDAL["api_name"] = "SetCharEquipmentUninstall";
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
        return;
    }

}