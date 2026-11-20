using System.Collections.Generic;

public class HttpData_GetWorldBossAttackRanking : HttpData
{
    private int JCGOLCBOPCA;
    private eRANKING_TYPE MKFDBFDFGCJ;

    public enum eRANKING_TYPE
    {
        DAMAGE_RANKING = 1,
        JOIN_RANKING = 2
    }

    public HttpData_GetWorldBossAttackRanking(int COEHGPCFLLE, eRANKING_TYPE DLFFKCJOHLK) : base(true, true, true, 10.0f)
    {
        this.JCGOLCBOPCA = COEHGPCFLLE;
        this.MKFDBFDFGCJ = DLFFKCJOHLK;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "GetWorldBossAttackRanking";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JCGOLCBOPCA;
        pDVar2["season"] = iStack_34;
        iStack_38 = (int)this.MKFDBFDFGCJ;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["ranking_type"] = iStack_38;
        return;
    }
}