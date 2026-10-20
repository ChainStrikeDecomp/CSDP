using System.Collections.Generic;
using System.Linq;
using static GameDefine;
using static UPResourceManager;

public class HttpData_SetPvPBattleDeck : HttpData
{
    private List<GameDefine.BattleDeckObj> MNGPKMKDPNM;

    public HttpData_SetPvPBattleDeck(List<BattleDeckObj> HBDFEHNOJCF) : base(true, true, true, 10.0f)
    {
        int iVar1;
        List<BattleDeckObj> pLVar2;
        int index;

        pLVar2 = new();
        this.MNGPKMKDPNM = pLVar2;
        index = 0;
        while (true)
        {
            iVar1 = HBDFEHNOJCF.Count;
            if ((iVar1) <= (index))
            {
                this.Init();
                return;
            }
            pLVar2 = this.MNGPKMKDPNM;
            var auStack_88 = HBDFEHNOJCF[index];
            if ((pLVar2) == (null))
            {
                break;
            }
            var auStack_70 = auStack_88;
            pLVar2.Add(auStack_70);
            index = (index) + (1);
        }
    }

    protected override void SetSpecificData()
    {
        string key;
        int iVar1;
        UserInfo this_00;
        List<object> pUVar2;
        Dictionary<string, object> this_01;
        Dictionary<string, object> this_02;
        int index;

        this.GKKBDGHNDAL["api_name"] = "SetBattleDeck";
        this_02 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        var uStack_128_00 = this_00.UserInfoObj;
        this_02["user_id"] = uStack_128_00.mUserId;
        pUVar2 = new();
        index = 0;
        while (true)
        {
            iVar1 = this.MNGPKMKDPNM.Count;
            if ((iVar1) <= (index))
            {
                this.PBMMIGPANOB["deck_list"] = pUVar2;
                return;
            }
            this_01 = new();
            var uStack_128 = this.MNGPKMKDPNM[index];
            var uStack_12c = uStack_128.mCharUID;
            this_01.Add("uid", uStack_12c);
            var GStack_140 = this.MNGPKMKDPNM[index];
            var iStack_144 = GStack_140.mType;
            this_01.Add("type", (int)iStack_144);
            var GStack_158 = this.MNGPKMKDPNM[index];
            var iStack_15c = GStack_158.mLocation.x;
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Add("x_location", iStack_15c);
            var GStack_170 = this.MNGPKMKDPNM[index];
            var iStack_174 = GStack_170.mLocation.y;
            this_01.Add("y_location", iStack_174);
            var GStack_188 = this.MNGPKMKDPNM[index];
            key = "is_leader";
            this_01.Add(key, GStack_188.mIsLeader ? 1 : 0);
            pUVar2.Add(this_01);
            index = (index) + (1);
        }
    }

}