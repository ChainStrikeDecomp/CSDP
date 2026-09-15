using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetEquipmentSlotExtend : HttpData
{
    private int ECLHMKHCBPB;
    private GameDefine.EGAME_GOODS_TYPE JKIAEPEBDMF;

    public HttpData_SetEquipmentSlotExtend(int CIIOPCBOPIH, EGAME_GOODS_TYPE AFOBGFABBLO) : base(true, true, true, 10.0f)
    {
        this.ECLHMKHCBPB = CIIOPCBOPIH;
        this.JKIAEPEBDMF = AFOBGFABBLO;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_118;
        int uStack_114;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "SetEquipmentSlotExtend";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        uStack_114 = (int)this.JKIAEPEBDMF;
        pDVar2["goods_type"] = uStack_114;
        iStack_118 = this.ECLHMKHCBPB;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["extend_count"] = iStack_118;
        return;
    }
}