using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetEquipmentRelicEnchant : HttpData
{
    private int MDCKPMCNFHA;
    private int HGHKPJACEPA;
    private int DAMGDLDMHHO;

    public HttpData_SetEquipmentRelicEnchant(int JAGHDFJPDEE, int EOLNKLFFCAM, int GLDIJOFMHKN) : base(true, true, true, 10.0f)
    {
        this.MDCKPMCNFHA = JAGHDFJPDEE;
        this.HGHKPJACEPA = EOLNKLFFCAM;
        this.DAMGDLDMHHO = GLDIJOFMHKN;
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

        this.GKKBDGHNDAL["api_name"] = "SetEquipmentRelicEnchant";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.MDCKPMCNFHA;
        pDVar2["use_base_core_id"] = iStack_114;
        iStack_118 = this.HGHKPJACEPA;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["use_add_item_id"] = iStack_118;
        iStack_11c = this.DAMGDLDMHHO;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["relic_uid"] = iStack_11c;
        return;
    }
}