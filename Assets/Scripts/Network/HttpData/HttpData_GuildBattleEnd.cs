using System.Collections.Generic;
using static GameDefine;

public class HttpData_GuildBattleEnd : HttpData_EndBattle_Base
{
    private int ABDKPHIFAAB; // 0x50
    private int FBDPGCEMJNC; // 0x54
    private List<int> JBGKFMICJLB; // 0x58
    private List<int> EOGALFKACCK; // 0x60
    private List<int> CDNHNELAJJL; // 0x68
    private List<int> GOEDJDBNCDL; // 0x70
    private int GODGIFGNDOI; // 0x78
    private string KMHACBOOGNM; // 0x80
    private int MFGCBDJELGK; // 0x88
    private bool BECLONGMKLB; // 0x8C

    public HttpData_GuildBattleEnd(int EOGMFOLNHFH, int EKBMMACNHLC, List<int> NBJFIBIBMDD, List<int> JHIDBKPMGMJ, List<int> OIPHCJDANJF, List<int> BNOAJBADHNN, int OANBEKCBKGI, string CFCOBALFOFJ, int LLEANCNNGCL, bool AMKKFDMIOKK, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.ABDKPHIFAAB = EOGMFOLNHFH;
        this.FBDPGCEMJNC = EKBMMACNHLC;
        this.JBGKFMICJLB = NBJFIBIBMDD;
        this.EOGALFKACCK = JHIDBKPMGMJ;
        this.CDNHNELAJJL = OIPHCJDANJF;
        this.GOEDJDBNCDL = BNOAJBADHNN;
        this.KMHACBOOGNM = CFCOBALFOFJ;
        this.MFGCBDJELGK = LLEANCNNGCL;
        this.GODGIFGNDOI = OANBEKCBKGI;
        this.BECLONGMKLB = AMKKFDMIOKK;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        string key;
        bool bVar1;
        TableManager this_00;
        Dictionary<string, object> pDVar3;
        int iStack_48;
        int iStack_44;
        int iStack_38;
        bool uStack_34;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("133_1_2");
        if (bVar1)
        {
            base.SetSpecificData();
        }
        this.GKKBDGHNDAL["api_name"] = "GuildBattleEnd";
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["battle_type"] = this.ABDKPHIFAAB;
        iStack_38 = this.FBDPGCEMJNC;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["stage_id"] = iStack_38;
        this.PBMMIGPANOB["char_uid_list"] = this.JBGKFMICJLB;
        this.PBMMIGPANOB["die_char_uid_list"] = this.EOGALFKACCK;
        this.PBMMIGPANOB["clear_mission_list"] = this.CDNHNELAJJL;
        this.PBMMIGPANOB["rank_mission_list"] = this.GOEDJDBNCDL;
        iStack_44 = this.GODGIFGNDOI;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["stage_turn_count"] = iStack_44;
        this.PBMMIGPANOB["dungeon_unique_key"] = this.KMHACBOOGNM;
        iStack_48 = this.MFGCBDJELGK;
        pDVar3 = this.PBMMIGPANOB;
        pDVar3["guardian_attack_score"] = iStack_48;
        key = "giveup";
        pDVar3 = this.PBMMIGPANOB;
        uStack_34 = this.BECLONGMKLB;
        pDVar3[key] = uStack_34;
        return;
    }

}