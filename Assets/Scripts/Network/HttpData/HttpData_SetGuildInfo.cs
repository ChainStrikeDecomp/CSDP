using static GameDefine;
using System.Collections.Generic;
using System;

public class HttpData_SetGuildInfo : HttpData
{
    private string PFNFKDFLLHE;
    private string DGEHIOMFDDK;
    private string BNJEOOFHLAK;
    private UI_Community.eGUILD_JOIN_TYPE CGCFHIHFKNN;

    public HttpData_SetGuildInfo(string IBNNNEKJJJF, string MLOMMMGEHGH, string LPLAMHIKCFK, UI_Community.eGUILD_JOIN_TYPE GAOCIMLCNBO) : base(true, true, true, 10)
    {
        this.PFNFKDFLLHE = IBNNNEKJJJF;
        this.DGEHIOMFDDK = MLOMMMGEHGH;
        this.BNJEOOFHLAK = LPLAMHIKCFK;
        this.CGCFHIHFKNN = GAOCIMLCNBO;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "SetGuildInfo";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        this.PBMMIGPANOB["guild_name"] = this.PFNFKDFLLHE;
        this.PBMMIGPANOB["guild_introduction"] = this.DGEHIOMFDDK;
        this.PBMMIGPANOB["guild_notice"] = this.BNJEOOFHLAK;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["join_type"] = (int) this.CGCFHIHFKNN;
        return;
    }
}