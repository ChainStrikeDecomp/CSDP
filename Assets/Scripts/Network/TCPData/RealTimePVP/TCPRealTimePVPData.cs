using System.Collections.Generic;
using static GameDefine;
using System.Linq;

public class TCPRealTimePVPData : UnityEngine.Object
{
    protected short KPHMNHJPJKM;
    protected int HLKIOHNLOAB;
    protected Dictionary<string, object> KNEBDOMGANF;
    protected string DNMDBMNMDLL;
    protected ProtoBufInfo DCGFODHMECI;
    protected bool HNILEMAKEEI;

    public TCPRealTimePVPData()
    {
        Dictionary<string, object> this_00;
        UserInfo this_01;
        UserInfoObj GStack_f8;

        this.HLKIOHNLOAB = 0;
        this.KPHMNHJPJKM = -(1);
        this_00 = new();
        this.KNEBDOMGANF = this_00;
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        this_00["user_id"] = GStack_f8.mUserGlobalId;
        this.HNILEMAKEEI = false;
        this.DCGFODHMECI.mName = null;
        this.DCGFODHMECI.mData = null;
    }
}