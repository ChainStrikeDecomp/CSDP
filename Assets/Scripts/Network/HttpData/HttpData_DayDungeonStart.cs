using System.Collections.Generic;
using static GameDefine;

public class HttpData_DayDungeonStart : HttpData
{
    private int JGPBHLJCLAD;
    private List<int> FBLNADAFPBB;

    public HttpData_DayDungeonStart(int ALCEHJBPNCC, List<int> CNGBFDNJGFH) : base(true, true, true, 10.0f)
    {
        this.JGPBHLJCLAD = ALCEHJBPNCC;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "DayDungeonStart";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.JGPBHLJCLAD;
        pDVar2["stage_id"] = iStack_10c;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        return;
    }
}