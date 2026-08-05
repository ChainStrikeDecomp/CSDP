using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndEventDungeon : HttpData_EndBattle_Base
{
    private int BBFCMHFAHJH; // 0x50
    private List<int> JEMMLPIMPNF; // 0x58
    private int JPBBCLLCONC; // 0x60
    private int GODGIFGNDOI; // 0x64
    private int CIEPJIMFMEA; // 0x68

    public HttpData_EndEventDungeon(int BOPIODIANLI, List<int> MHGEKMPGALC, int JBENOKOPAIK, int ACHELMABAMC, int HLILPMCIGDK, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.BBFCMHFAHJH = BOPIODIANLI;
        this.JEMMLPIMPNF = MHGEKMPGALC;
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
        object pUVar2;
        GameInfo this_02;
        Dictionary<string, object> pDVar3;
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
        this.GKKBDGHNDAL["api_name"] = "EndEventDungeon";
        pDVar3 = this.PBMMIGPANOB;
        this_01 = UserInfo.Instance;
        GStack_108 = this_01.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar3["user_id"] = iStack_110;
        pDVar3 = this.PBMMIGPANOB;
        iStack_114 = this.BBFCMHFAHJH;
        pDVar3["stage_id"] = iStack_114;
        this.PBMMIGPANOB["char_uid_list"] = this.JEMMLPIMPNF;
        iStack_118 = this.JPBBCLLCONC;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["kill_enemy_count"] = iStack_118;
        iStack_11c = this.GODGIFGNDOI;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["stage_turn_count"] = iStack_11c;
        iStack_120 = this.CIEPJIMFMEA;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["wave_clear_count"] = iStack_120;
        pDVar3 = this.PBMMIGPANOB;
        this_02 = GameInfo.Instance;
        pUVar2 = this_02.GetDungeonUniqueID(this.BBFCMHFAHJH);
        pDVar3["dungeon_unique_key"] = pUVar2;
        return;
    }

}