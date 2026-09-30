using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetItemMaking : HttpData
{
    private int MELKFCNOMMF;
    private int CNPNKFPCCBP;

    public HttpData_GetItemMaking(int OKPJFKLKBML, int IKNPJEDDCOB) : base(true, true, true, 10.0f)
    {
        this.MELKFCNOMMF = OKPJFKLKBML;
        this.CNPNKFPCCBP = IKNPJEDDCOB;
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

        this.GKKBDGHNDAL["api_name"] = "GetItemMaking";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.MELKFCNOMMF;
        pDVar2["making_item_id"] = iStack_114;
        iStack_118 = this.CNPNKFPCCBP;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["count"] = iStack_118;
        return;
    }

}