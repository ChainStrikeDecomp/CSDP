using Quest.Enum;
using Quest.Struct;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;
using static UPResourceManager;

public class HttpData_DayDungeonEnd : HttpData
{
    private long IGGNCINMLBI; // 0x48
    private int FNIPIAMCLGA; // 0x50
    private List<int> FLILFEIAGFJ; // 0x58
    private List<int> IEIDPDDDJJF; // 0x60
    private List<int> LPOJKGKJPII; // 0x68
    private int JPBBCLLCONC; // 0x70
    private int DJICABOBMEO; // 0x74
    private List<CountSet> JEKEACIHKDE; // 0x78

    public HttpData_DayDungeonEnd(int KKOIHNODLJE, List<int> LEEMGDKECPH, List<int> BDCLLLKCKPE, List<int> ECDIAANPMMO, int JBENOKOPAIK, int ACHELMABAMC, List<CountSet> HOIPIFIBPKM)
        : base(true, true, true, 10.0f)
    {
        UserInfo this_00;
        UserInfoObj local_128;
        this_00 = UserInfo.Instance;
        local_128 = this_00.UserInfoObj;
        this.FNIPIAMCLGA = KKOIHNODLJE;
        this.IEIDPDDDJJF = BDCLLLKCKPE;
        this.LPOJKGKJPII = ECDIAANPMMO;
        this.FLILFEIAGFJ = LEEMGDKECPH;
        this.JPBBCLLCONC = JBENOKOPAIK;
        this.DJICABOBMEO = ACHELMABAMC;
        this.IGGNCINMLBI = local_128.mUserId;
        this.JEKEACIHKDE = HOIPIFIBPKM;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        int iVar1;
        List<Dictionary<string, object>> pUVar2;
        GameInfo this_00;
        Dictionary<string, object> this_01;
        Dictionary<string, object> pDVar5;
        int index;
        int iStack_74;
        WorkType iStack_70;
        int iStack_6c;
        long uStack_68;

        this.GKKBDGHNDAL["api_name"] = "DayDungeonEnd";
        pDVar5 = this.PBMMIGPANOB;
        uStack_68 = this.IGGNCINMLBI;
        pDVar5["user_id"] = uStack_68;
        pDVar5 = this.PBMMIGPANOB;
        iStack_6c = this.FNIPIAMCLGA;
        pDVar5["stage_id"] = iStack_6c;
        this.PBMMIGPANOB["clear_mission_list"] = this.FLILFEIAGFJ;
        this.PBMMIGPANOB["rank_mission_list"] = this.IEIDPDDDJJF;
        var iStack_70_1 = this.JPBBCLLCONC;
        pDVar5 = this.PBMMIGPANOB;
        pDVar5["kill_enemy_count"] = iStack_70_1;
        iStack_74 = this.DJICABOBMEO;
        pDVar5 = this.PBMMIGPANOB;
        pDVar5["stage_turn_count"] = iStack_74;
        pDVar5 = this.PBMMIGPANOB;
        this_00 = GameInfo.Instance;
        var pUVar2_1 = this_00.GetDungeonUniqueID(this.FNIPIAMCLGA);
        pDVar5["dungeon_unique_key"] = pUVar2_1;
        pUVar2 = new();
        index = 0;
        while (true)
        {
            iVar1 = this.JEKEACIHKDE.Count;
            if ((iVar1) <= (index))
            {
                this.PBMMIGPANOB["quest_achievement_list"] = pUVar2;
                iVar1 = this.LPOJKGKJPII.Count;
                if ((0) < (iVar1))
                {
                    this.PBMMIGPANOB["char_uid_list"] = this.LPOJKGKJPII;
                }
                return;
            }
            this_01 = new();
            CountSet pDVar3 = this.JEKEACIHKDE[index];
            this_01.Add("id", pDVar3.mID);
            if ((this.JEKEACIHKDE) == (null))
            {
                break;
            }
            pDVar3 = this.JEKEACIHKDE[index];
            iStack_6c = pDVar3.mValue;
            this_01.Add("count", iStack_6c);
            pDVar3 = this.JEKEACIHKDE[index];
            iStack_70 = pDVar3.mWorkType;
            this_01.Add("work_type", (int)iStack_70);
            pUVar2.Add(this_01);
            index = (index) + (1);
        }
    }
}