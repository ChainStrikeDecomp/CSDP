using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetCharSlotExtend : HttpData
{
    private GameDefine.EGAME_GOODS_TYPE JKIAEPEBDMF;
    private int BIBHIDKGALO;

    public HttpData_SetCharSlotExtend(EGAME_GOODS_TYPE AFOBGFABBLO, int FNDBMJNIDFO) : base(true, true, true, 10.0f)
    {
        this.JKIAEPEBDMF = AFOBGFABBLO;
        this.BIBHIDKGALO = FNDBMJNIDFO;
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

        this.GKKBDGHNDAL["api_name"] = "SetCharSlotExtend";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        uStack_114 = (int) this.JKIAEPEBDMF;
        pDVar2["goods_type"] = uStack_114;
        iStack_118 = this.BIBHIDKGALO;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["num_extend"] = iStack_118;
        return;
    }
}