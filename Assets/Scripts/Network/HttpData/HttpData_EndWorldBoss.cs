using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndWorldBoss : HttpData_EndBattle_Base
{
    private int JGPBHLJCLAD; // 0x50
    private string GILNIEMKDMG; // 0x58
    private List<int> FBLNADAFPBB; // 0x60
    private int KMJJPJIBKMM; // 0x68
    private int ECJODJCOKML; // 0x6C

    public HttpData_EndWorldBoss(int IDKBGMDNJGG, string BDEKMHNDDFF, List<int> CNGBFDNJGFH, int PACMNEKBPAP, int OHHLEPDKMCN, List<Deck_Info> BNBJGDKKEMK)
        : base(BNBJGDKKEMK)
    {
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.GILNIEMKDMG = BDEKMHNDDFF;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.KMJJPJIBKMM = PACMNEKBPAP;
        this.ECJODJCOKML = OHHLEPDKMCN;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        base.SetSpecificData();
        this.GKKBDGHNDAL["api_name"] = "EndWorldBoss";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JGPBHLJCLAD;
        pDVar2["stage_id"] = iStack_34;
        this.PBMMIGPANOB["dungeon_unique_key"] = this.GILNIEMKDMG;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        iStack_38 = this.KMJJPJIBKMM;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_turn_count"] = iStack_38;
        iStack_44 = this.ECJODJCOKML;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["damage"] = iStack_44;
        return;
    }

}