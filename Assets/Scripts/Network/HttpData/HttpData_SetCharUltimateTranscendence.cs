using System.Collections.Generic;

public class HttpData_SetCharUltimateTranscendence : HttpData
{
    private int PBEEDLHFMPJ;
    private List<int> NJDLDHFOOEB;

    public HttpData_SetCharUltimateTranscendence(int EHEHODDFFAB, List<int> MINKPCFDMDH) : base(true, true, true, 10.0f)
    {
        this.PBEEDLHFMPJ = EHEHODDFFAB;
        this.NJDLDHFOOEB = MINKPCFDMDH;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetCharUltimateTranscendence";
        this_00 = this.PBMMIGPANOB;
        iStack_34 = this.PBEEDLHFMPJ;
        this_00["char_uid"] = iStack_34;
        this.PBMMIGPANOB["use_char_uid_list"] = this.NJDLDHFOOEB;
        return;
    }

}