using Quest.Struct;
using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndDungeon : HttpData_EndBattle_Base
{
    private long IGGNCINMLBI; // 0x50
    private int FNIPIAMCLGA; // 0x58
    private List<int> FLILFEIAGFJ; // 0x60
    private List<int> IEIDPDDDJJF; // 0x68
    private List<int> LPOJKGKJPII; // 0x70
    private int JPBBCLLCONC; // 0x78
    private int DJICABOBMEO; // 0x7C
    private List<CountSet> JEKEACIHKDE; // 0x80
    private long BOLLAPPBCLC; // 0x88

    public HttpData_EndDungeon(int KKOIHNODLJE, List<int> LEEMGDKECPH, List<int> BDCLLLKCKPE, List<int> ECDIAANPMMO, int JBENOKOPAIK, int ACHELMABAMC, List<CountSet> HOIPIFIBPKM, long LDMLOAKEBCN, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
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
        this.BOLLAPPBCLC = LDMLOAKEBCN;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        object pUVar3;
        GameInfo this_01;
        Dictionary<string, object> pDVar4;
        int iStack_74;
        int iStack_70;
        int iStack_6c;
        long iStack_68;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("133_1_2");
        if (bVar1)
        {
            base.SetSpecificData();
        }
        this.GKKBDGHNDAL["api_name"] = "EndDungeon";
        pDVar4 = this.PBMMIGPANOB;
        iStack_68 = this.IGGNCINMLBI;
        pDVar4["user_id"] = iStack_68;
        pDVar4 = this.PBMMIGPANOB;
        iStack_6c = this.FNIPIAMCLGA;
        pDVar4["stage_id"] = iStack_6c;
        this.PBMMIGPANOB["clear_mission_list"] = this.FLILFEIAGFJ;
        this.PBMMIGPANOB["rank_mission_list"] = this.IEIDPDDDJJF;
        iStack_70 = this.JPBBCLLCONC;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["kill_enemy_count"] = iStack_70;
        iStack_74 = this.DJICABOBMEO;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["stage_turn_count"] = iStack_74;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["wave_clear_count"] = 0;
        pDVar4 = this.PBMMIGPANOB;
        this_01 = GameInfo.Instance;
        pUVar3 = this_01.GetDungeonUniqueID(this.FNIPIAMCLGA);
        pDVar4["dungeon_unique_key"] = pUVar3;
        List<Dictionary<string, object>> pUVar3_1 = new();
        iVar2 = this.JEKEACIHKDE.Count;
        var unaff_w21 = 0;
        while (unaff_w21 < (iVar2))
        {
            var this_02 = new Dictionary<string, object>();
            var pDVar2 = JEKEACIHKDE[unaff_w21];
            var param_13 = pDVar2.mID;
            this_02["id"] = param_13;
            this_02["count"] = pDVar2.mValue;
            this_02["work_type"] = (int)pDVar2.mWorkType;
            pUVar3_1.Add(this_02);
            unaff_w21 += 1;
        }
        this.PBMMIGPANOB["quest_achievement_list"] = pUVar3_1;
        iVar2 = this.LPOJKGKJPII.Count;
        if ((0) < (iVar2))
        {
            this.PBMMIGPANOB["char_uid_list"] = this.LPOJKGKJPII;
        }
        pDVar4 = this.PBMMIGPANOB;
        iStack_68 = this.BOLLAPPBCLC;
        pDVar4["friend_user_id"] = iStack_68;
        return;
    }

}