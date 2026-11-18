using System.Collections.Generic;

public class HttpData_StartWorldBossAttack : HttpData
{
    private int JCGOLCBOPCA;
    private int JGPBHLJCLAD;
    private List<int> FBLNADAFPBB;

    public HttpData_StartWorldBossAttack(int FOHLGFFGJIJ, int IDKBGMDNJGG, List<int> CNGBFDNJGFH) : base(true, true, true, 10.0f)
    {
        this.JCGOLCBOPCA = FOHLGFFGJIJ;
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "StartWorldBossAttack";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.JCGOLCBOPCA;
        pDVar2["season"] = iStack_34;
        iStack_38 = this.JGPBHLJCLAD;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["stage_id"] = iStack_38;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        return;
    }

}