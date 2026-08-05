using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_CronusDungeonEnd : HttpData_EndBattle_Base
{
    // Fields
    private int BBFCMHFAHJH; // 0x50
    private List<int> JEMMLPIMPNF; // 0x58
    private List<int> HBOLBOCMGDI; // 0x60
    private List<int> CDNHNELAJJL; // 0x68
    private List<int> GOEDJDBNCDL; // 0x70
    private int JPBBCLLCONC; // 0x78
    private int GODGIFGNDOI; // 0x7C

    public HttpData_CronusDungeonEnd(int BOPIODIANLI, List<int> IMOAPPFGJAP, List<int> HBMDFALPHOC, List<int> MHGEKMPGALC, List<int> NPJNCPOIJDH, int JBENOKOPAIK, int ACHELMABAMC, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.BBFCMHFAHJH = BOPIODIANLI;
        this.JEMMLPIMPNF = MHGEKMPGALC;
        this.HBOLBOCMGDI = NPJNCPOIJDH;
        this.CDNHNELAJJL = IMOAPPFGJAP;
        this.GOEDJDBNCDL = HBMDFALPHOC;
        this.JPBBCLLCONC = JBENOKOPAIK;
        this.GODGIFGNDOI = ACHELMABAMC;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        bool bVar1;
        TableManager this_00;
        UserInfo this_01;
        string pUVar2;
        GameInfo this_02;
        Dictionary<string, object> pDVar3;
        int iStack_11c;
        int iStack_118;
        int iStack_114;
        long iStack_110;
        UserInfoObj GStack_108;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("133_1_2");
        if (bVar1)
        {
            base.SetSpecificData();
        }
        this.GKKBDGHNDAL["api_name"] = "CronusDungeonEnd";
        pDVar3 = this.PBMMIGPANOB;
        this_01 = UserInfo.Instance;
        GStack_108 = this_01.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar3["user_id"] = iStack_110;
        pDVar3 = this.PBMMIGPANOB;
        iStack_114 = this.BBFCMHFAHJH;
        pDVar3["stage_id"] = iStack_114;
        this.PBMMIGPANOB["char_uid_list"] = this.JEMMLPIMPNF;
        this.PBMMIGPANOB["die_char_uid_list"] = this.HBOLBOCMGDI;
        this.PBMMIGPANOB["clear_mission_list"] = this.CDNHNELAJJL;
        this.PBMMIGPANOB["rank_mission_list"] = this.GOEDJDBNCDL;
        iStack_118 = this.JPBBCLLCONC;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["kill_enemy_count"] = iStack_118;
        iStack_11c = this.GODGIFGNDOI;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["stage_turn_count"] = iStack_11c;
        pDVar3 = this.PBMMIGPANOB;
        this_02 = GameInfo.Instance;
        pUVar2 = this_02.GetDungeonUniqueID(this.BBFCMHFAHJH);
        pDVar3["dungeon_unique_key"] = pUVar2;
        return;
    }
}