using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_CronusHiddenDungeonEnd : HttpData_EndBattle_Base
{
    private int BBFCMHFAHJH; // 0x50
    private List<int> JEMMLPIMPNF; // 0x58
    private List<int> HBOLBOCMGDI; // 0x60
    private int JPBBCLLCONC; // 0x68
    private int GODGIFGNDOI; // 0x6C
    private int CIEPJIMFMEA; // 0x70

    public HttpData_CronusHiddenDungeonEnd(int BOPIODIANLI, List<int> MHGEKMPGALC, List<int> NPJNCPOIJDH, int JBENOKOPAIK, int ACHELMABAMC, int HLILPMCIGDK, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.BBFCMHFAHJH = BOPIODIANLI;
        this.JEMMLPIMPNF = MHGEKMPGALC;
        this.HBOLBOCMGDI = NPJNCPOIJDH;
        this.JPBBCLLCONC = JBENOKOPAIK;
        this.GODGIFGNDOI = ACHELMABAMC;
        this.CIEPJIMFMEA = HLILPMCIGDK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        bool bVar1;
        TableManager this_00;
        UserInfo this_01;
        GameInfo pPVar3;
        Dictionary<string, object> pDVar4;
        int iStack_120;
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
        this.GKKBDGHNDAL["api_name"] = "CronusHiddenDungeonEnd";
        pDVar4 = this.PBMMIGPANOB;
        this_01 = UserInfo.Instance;
        GStack_108 = this_01.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar4["user_id"] = iStack_110;
        pDVar4 = this.PBMMIGPANOB;
        iStack_114 = this.BBFCMHFAHJH;
        pDVar4["stage_id"] = iStack_114;
        this.PBMMIGPANOB["char_uid_list"] = this.JEMMLPIMPNF;
        this.PBMMIGPANOB["die_char_uid_list"] = this.HBOLBOCMGDI;
        iStack_118 = this.JPBBCLLCONC;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["kill_enemy_count"] = iStack_118;
        iStack_11c = this.GODGIFGNDOI;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["stage_turn_count"] = iStack_11c;
        iStack_120 = this.CIEPJIMFMEA;
        pDVar4 = this.PBMMIGPANOB;
        pDVar4["wave"] = iStack_120;
        pDVar4 = this.PBMMIGPANOB;
        pPVar3 = GameInfo.Instance;
        pDVar4["dungeon_unique_key"] = pPVar3.DungeonUniqueKey;
        return;
    }
}