using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetEquipmentReplace : HttpData
{
    private int GGMNCOBOAAD;
    private int BMEKPCIALOF;
    private int EJLDOFJANLF;

    public HttpData_SetEquipmentReplace(int GIJEBHDJGDL, int DCAOJEOGECJ, int JDAGFGDFBDM) : base(true, true, true, 10.0f)
    {
        this.GGMNCOBOAAD = GIJEBHDJGDL;
        this.BMEKPCIALOF = DCAOJEOGECJ;
        this.EJLDOFJANLF = JDAGFGDFBDM;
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

        this.GKKBDGHNDAL["api_name"] = "SetEquipmentReplace";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.GGMNCOBOAAD;
        pDVar2["char_uid"] = iStack_114;
        iStack_118 = this.BMEKPCIALOF;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["replace_equipment_uid"] = iStack_118;
        iStack_11c = this.EJLDOFJANLF;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["installed_equipment_uid"] = iStack_11c;
        return;
    }

}