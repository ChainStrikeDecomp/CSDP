using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_StartDungeon : HttpData
{
    private int JGPBHLJCLAD;
    private long BOLLAPPBCLC;
    private int DBHCDBDMLHC;
    private List<int> FBLNADAFPBB;

    public HttpData_StartDungeon(int ALCEHJBPNCC, long NHIJDEENPDO, int GECFFGKEJBN, List<int> CNGBFDNJGFH) : base(true, true, true, 10.0f)
    {
        this.JGPBHLJCLAD = ALCEHJBPNCC;
        this.BOLLAPPBCLC = NHIJDEENPDO;
        this.DBHCDBDMLHC = GECFFGKEJBN;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_12c;
        long iStack_128;
        int iStack_11c;
        UserInfoObj GStack_118;
        long iStack_48;

        this.GKKBDGHNDAL["api_name"] = "StartDungeon";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_118 = this_00.UserInfoObj;
        iStack_48 = GStack_118.mUserId;
        pDVar2["user_id"] = iStack_48;
        pDVar2 = this.PBMMIGPANOB;
        iStack_11c = this.JGPBHLJCLAD;
        pDVar2["stage_id"] = iStack_11c;
        iStack_128 = this.BOLLAPPBCLC;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["friend_user_id"] = iStack_128;
        iStack_12c = this.DBHCDBDMLHC;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["friend_char_uid"] = iStack_12c;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        return;
    }

}