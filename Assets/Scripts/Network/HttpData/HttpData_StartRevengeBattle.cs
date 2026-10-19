using System.Collections.Generic;

public class HttpData_StartRevengeBattle : HttpData
{
    private int JPIGJILDPDF;
    private List<int> IGAIFNEEPGM;

    public HttpData_StartRevengeBattle(int IDLICKMIMLB, List<int> BMPAMHOEOLB) : base(true, true, true, 10.0f)
    {
        this.JPIGJILDPDF = IDLICKMIMLB;
        this.IGAIFNEEPGM = BMPAMHOEOLB;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "StartRevengeBattle";
        this_00 = this.PBMMIGPANOB;
        iStack_34 = this.JPIGJILDPDF;
        this_00["defense_idx"] = iStack_34;
        this.PBMMIGPANOB["offense_char_uid_list"] = this.IGAIFNEEPGM;
        return;
    }

}