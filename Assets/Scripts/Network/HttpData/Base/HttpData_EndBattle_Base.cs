using System.Collections.Generic;
using static GameDefine;

public class HttpData_EndBattle_Base : HttpData
{
    protected List<GameDefine.Deck_Info> JAMAHFDLHHP;

    public HttpData_EndBattle_Base(List<Deck_Info> BNBJGDKKEMK) : base(true, true, true, 10.0f)
    {
        this.JAMAHFDLHHP = BNBJGDKKEMK;
        return;
    }

    protected override void SetSpecificData()
    {
        this.PBMMIGPANOB["deck_info"] = this.JAMAHFDLHHP;
        return;
    }
}