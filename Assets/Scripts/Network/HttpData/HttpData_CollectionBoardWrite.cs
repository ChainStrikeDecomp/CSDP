using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_CollectionBoardWrite : HttpData
{
    private int LAAJOFILBOA;
    private int BDMDPBLMNFB;
    private int NCHNECCFBBG;
    private string IBBHFDKIEIO;
    private int EOBDFJFHBPG;

    public HttpData_CollectionBoardWrite(int HFHGCNEHLII, int LGBCCCMMFKD, int OBCFAOCIBCB, string DHHIJGNJDLI, int BPEEGAMCDDK) : base(true, true, true, 10.0f)
    {
        this.LAAJOFILBOA = HFHGCNEHLII;
        this.BDMDPBLMNFB = LGBCCCMMFKD;
        this.NCHNECCFBBG = OBCFAOCIBCB;
        this.IBBHFDKIEIO = DHHIJGNJDLI;
        this.EOBDFJFHBPG = BPEEGAMCDDK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_120;
        int iStack_11c;
        int iStack_118;
        int iStack_114;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "CollectionBoardWrite";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        pDVar2 = this.PBMMIGPANOB;
        iStack_114 = this.LAAJOFILBOA;
        pDVar2["char_group"] = iStack_114;
        iStack_118 = this.BDMDPBLMNFB;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["attack_range_id"] = iStack_118;
        iStack_11c = this.NCHNECCFBBG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["sort_type"] = iStack_11c;
        this.PBMMIGPANOB["comment"] = this.IBBHFDKIEIO;
        iStack_120 = this.EOBDFJFHBPG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["char_uid"] = iStack_120;
        return;
    }

}