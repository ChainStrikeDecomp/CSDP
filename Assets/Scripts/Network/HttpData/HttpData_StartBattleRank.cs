using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_StartBattleRank : HttpData
{
    private long EKPAMAPOBBA;
    private List<int> FBLNADAFPBB;
    private List<int> MKHKPABBDBF;

    public HttpData_StartBattleRank(long AHGDKCBIFJO, List<int> CNGBFDNJGFH, List<int> IFADCHEJEOG) : base(true, true, true, 10.0f)
    {
        this.EKPAMAPOBBA = AHGDKCBIFJO;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.MKHKPABBDBF = IFADCHEJEOG;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        long iStack_118;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "StartBattleRank";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_110;
        iStack_118 = this.EKPAMAPOBBA;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["defense_id"] = iStack_118;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        this.PBMMIGPANOB["defense_char_uid_list"] = this.MKHKPABBDBF;
        return;
    }
}