using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndWorldBossAttack : HttpData_EndBattle_Base // TypeDefIndex: 5398
{
    private int JCGOLCBOPCA; // 0x50
    private int JGPBHLJCLAD; // 0x54
    private string GILNIEMKDMG; // 0x58
    private List<int> FBLNADAFPBB; // 0x60
    private int KMJJPJIBKMM; // 0x68
    private int ECJODJCOKML; // 0x6C
    private long HJAIJCBLGOB; // 0x70

    public HttpData_EndWorldBossAttack(int COEHGPCFLLE, int IDKBGMDNJGG, string BDEKMHNDDFF, List<int> CNGBFDNJGFH, int PACMNEKBPAP, int OHHLEPDKMCN, long FLMGGMCJHHP, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.JCGOLCBOPCA = COEHGPCFLLE;
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.GILNIEMKDMG = BDEKMHNDDFF;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.KMJJPJIBKMM = PACMNEKBPAP;
        this.ECJODJCOKML = OHHLEPDKMCN;
        this.HJAIJCBLGOB = FLMGGMCJHHP;
        this.JAMAHFDLHHP = BNBJGDKKEMK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        object pUVar1;
        Dictionary<string, object> pDVar2;
        long iStack_50;
        int iStack_48;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        base.SetSpecificData();
        this.GKKBDGHNDAL["api_name"] = "EndWorldBossAttack";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JCGOLCBOPCA;
        pDVar2["season"] = iStack_34;
        iStack_38 = this.JGPBHLJCLAD;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_id"] = iStack_38;
        this.PBMMIGPANOB["dungeon_unique_key"] = this.GILNIEMKDMG;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        iStack_44 = this.KMJJPJIBKMM;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_turn_count"] = iStack_44;
        iStack_48 = this.ECJODJCOKML;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["damage"] = iStack_48;
        pDVar2 = this.PBMMIGPANOB;
        iStack_50 = this.HJAIJCBLGOB;
        pDVar2["turn_damage"] = iStack_50;
        return;
    }

}