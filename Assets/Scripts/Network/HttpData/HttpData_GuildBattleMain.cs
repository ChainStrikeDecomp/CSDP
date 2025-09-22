using System.Collections.Generic;

public class HttpData_GuildBattleMain : HttpData
{
    private int ICDKNFEFDPP;
    private int JFPHGIHDJOD;

    public HttpData_GuildBattleMain(int JCGIFMJPGPO, int NMDGGJNDCMK) : base(true, true, false, 10)
    {
        this.ICDKNFEFDPP = JCGIFMJPGPO;
        this.JFPHGIHDJOD = NMDGGJNDCMK;
        base.Init();
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;

        this.GKKBDGHNDAL["api_name"] = "GuildBattleMain";
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["test_current_step"] = this.ICDKNFEFDPP;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["test_next_step_remain_second"] = this.JFPHGIHDJOD;
        return;
    }
}