using System;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;

public class HttpData_SetCharLevelUp : HttpData
{
    private int PLCGDBEDDCA;
    private List<int> HAKPNOCLIDJ;

    public HttpData_SetCharLevelUp(int AGDONBEFDEF, List<ItemTableStr> MAFKMGBFGNA) : base(true, true, true, 10.0f)
    {
        int iVar1;
        List<int> pLVar2;
        int index;
        ItemTableStr GStack_b0;

        pLVar2 = new();
        this.HAKPNOCLIDJ = pLVar2;
        this.PLCGDBEDDCA = AGDONBEFDEF;
        this.HAKPNOCLIDJ.Clear();
        index = 0;
        while (true)
        {
            iVar1 = MAFKMGBFGNA.Count;
            if ((iVar1) <= (index))
            {
                this.Init();
                return;
            }
            pLVar2 = this.HAKPNOCLIDJ;
            GStack_b0 = MAFKMGBFGNA[index];
            if ((pLVar2) == (null))
            {
                break;
            }
            pLVar2.Add(GStack_b0.mTableID);
            index = (index) + (1);
        }
    }

    protected override  void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetCharLevelUp";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.PLCGDBEDDCA;
        pDVar2["uid"] = iStack_10c;
        this.PBMMIGPANOB["item_list"] = this.HAKPNOCLIDJ;
        return;
    }
}