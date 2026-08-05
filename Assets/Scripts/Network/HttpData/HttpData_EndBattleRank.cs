using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndBattleRank : HttpData_EndBattle_Base
{
    private long CIMEDKDMACD; // 0x50
    private long AAAOPLAKCKA; // 0x58
    private long FBOEDHNBGLN; // 0x60
    private int CBCOJCIAELO; // 0x68
    private int OAEFJFCBCIB; // 0x6C
    private int OINDAJPMHAC; // 0x70
    private int IMEILKMMLDI; // 0x74
    private int IEADALIGPBI; // 0x78
    private int OGCAEEBAGGM; // 0x7C
    private int BHGEACONLPK; // 0x80

    public HttpData_EndBattleRank(long CPEFOCJFCHG, long ILDCBFFAMGC, int NJPCAGPPLDF, int DCMJMKLHIDP, int NAECFKDAJEO, int KKGFNEJMDJJ, bool JBIPEAHOCDI, bool IJKCPKGAIEF, bool PEAIKGPJEOM, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        UserInfo this_00;
        UserInfoObj local_128;

        this_00 = UserInfo.Instance;
        local_128 = this_00.UserInfoObj;
        this.AAAOPLAKCKA = CPEFOCJFCHG;
        this.FBOEDHNBGLN = ILDCBFFAMGC;
        this.CBCOJCIAELO = NJPCAGPPLDF;
        this.OAEFJFCBCIB = DCMJMKLHIDP;
        this.OINDAJPMHAC = NAECFKDAJEO;
        this.IMEILKMMLDI = KKGFNEJMDJJ;
        this.CIMEDKDMACD = local_128.mUserId;
        if ((this) != (null))
        {
            this.IEADALIGPBI = (JBIPEAHOCDI ? 1 : 0);
            this.OGCAEEBAGGM = (IJKCPKGAIEF ? 1 : 0);
            this.BHGEACONLPK = (PEAIKGPJEOM) ? 1 : 0;
            this.Init();
            return;
        }
    }

    protected override void SetSpecificData()
    {
        bool bVar1;
        TableManager this_00;
        object pUVar2;
        Dictionary<string, object> pDVar3;
        int iStack_6c;
        int iStack_68;
        int iStack_64;
        int iStack_60;
        int iStack_5c;
        int iStack_58;
        int iStack_54;
        long iStack_50;
        long iStack_48;
        long iStack_38;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("133_1_2");
        if (bVar1)
        {
            base.SetSpecificData();
        }
        this.GKKBDGHNDAL["api_name"] = "EndBattleRank";
        pDVar3 = this.PBMMIGPANOB;
        iStack_38 = this.CIMEDKDMACD;
        pDVar3["user_id"] = iStack_38;
        iStack_48 = this.AAAOPLAKCKA;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["defense_id"] = iStack_48;
        iStack_50 = this.FBOEDHNBGLN;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["winner_id"] = iStack_50;
        pDVar3 = this.PBMMIGPANOB;
        iStack_54 = this.OAEFJFCBCIB;
        pDVar3["offense_survive_char"] = iStack_54;
        iStack_58 = this.CBCOJCIAELO;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["offense_char_cnt"] = iStack_58;
        iStack_5c = this.IMEILKMMLDI;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["defense_survive_char"] = iStack_5c;
        iStack_60 = this.OINDAJPMHAC;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["defense_char_cnt"] = iStack_60;
        iStack_64 = this.IEADALIGPBI;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["is_offense_nexus"] = iStack_64;
        iStack_68 = this.OGCAEEBAGGM;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["is_defense_nexus"] = iStack_68;
        iStack_6c = this.BHGEACONLPK;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["giveup"] = iStack_6c;
        return;
    }
}