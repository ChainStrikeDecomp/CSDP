using System.Collections.Generic;
using static GameDefine;

public class HttpData_TurnWorldBoss : HttpData
{
    private int JGPBHLJCLAD;
    private string GILNIEMKDMG;
    private int KMJJPJIBKMM;
    private int ECJODJCOKML;
    private List<GameDefine.Deck_Info> JAMAHFDLHHP;

    public HttpData_TurnWorldBoss(int IDKBGMDNJGG, string BDEKMHNDDFF, int PACMNEKBPAP, int OHHLEPDKMCN, List<Deck_Info> BNBJGDKKEMK) : base(true, false, true, 10.0f)
    {
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.GILNIEMKDMG = BDEKMHNDDFF;
        this.KMJJPJIBKMM = PACMNEKBPAP;
        this.ECJODJCOKML = OHHLEPDKMCN;
        this.JAMAHFDLHHP = BNBJGDKKEMK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "TurnWorldBoss";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JGPBHLJCLAD;
        pDVar2["stage_id"] = iStack_34;
        this.PBMMIGPANOB["dungeon_unique_key"] = this.GILNIEMKDMG;
        iStack_38 = this.KMJJPJIBKMM;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_turn_count"] = iStack_38;
        iStack_44 = this.ECJODJCOKML;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["damage"] = iStack_44;
        this.PBMMIGPANOB["deck_info"] = this.JAMAHFDLHHP;
        return;
    }

}