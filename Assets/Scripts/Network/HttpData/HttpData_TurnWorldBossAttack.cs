using System;
using System.Collections.Generic;

public class HttpData_TurnWorldBossAttack : HttpData
{
    private int JCGOLCBOPCA;
    private int JGPBHLJCLAD;
    private string GILNIEMKDMG;
    private int KMJJPJIBKMM;
    private long ECJODJCOKML;
    private long HJAIJCBLGOB;

    public HttpData_TurnWorldBossAttack(int COEHGPCFLLE, int IDKBGMDNJGG, string BDEKMHNDDFF, int PACMNEKBPAP, long OHHLEPDKMCN, long FLMGGMCJHHP) : base(true, false, true, 10.0f)
    {
        this.JCGOLCBOPCA = COEHGPCFLLE;
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.GILNIEMKDMG = BDEKMHNDDFF;
        this.KMJJPJIBKMM = PACMNEKBPAP;
        this.ECJODJCOKML = OHHLEPDKMCN;
        this.HJAIJCBLGOB = FLMGGMCJHHP;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        long iStack_58;
        long iStack_50;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "TurnWorldBossAttack";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JCGOLCBOPCA;
        pDVar2["season"] = iStack_34;
        iStack_38 = this.JGPBHLJCLAD;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_id"] = iStack_38;
        this.PBMMIGPANOB["dungeon_unique_key"] = this.GILNIEMKDMG;
        iStack_44 = this.KMJJPJIBKMM;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_turn_count"] = iStack_44;
        pDVar2 = this.PBMMIGPANOB;
        iStack_50 = this.ECJODJCOKML;
        pDVar2["damage"] = iStack_50;
        iStack_58 = this.HJAIJCBLGOB;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["turn_damage"] = iStack_58;
        return;
    }
}