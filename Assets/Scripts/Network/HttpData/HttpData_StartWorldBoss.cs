using System.Collections.Generic;

public class HttpData_StartWorldBoss : HttpData
{
    private int JGPBHLJCLAD;
    private List<int> FBLNADAFPBB;

    public HttpData_StartWorldBoss(int IDKBGMDNJGG, List<int> CNGBFDNJGFH) : base(true, true, true, 10.0f)
    {
        this.JGPBHLJCLAD = IDKBGMDNJGG;
        this.FBLNADAFPBB = CNGBFDNJGFH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "StartWorldBoss";
        this_00 = this.PBMMIGPANOB;
        iStack_34 = this.JGPBHLJCLAD;
        this_00["stage_id"] = iStack_34;
        this.PBMMIGPANOB["char_uid_list"] = this.FBLNADAFPBB;
        return;
    }

}