using System.Collections.Generic;

public class HttpData_GetSpecialAttendanceReward : HttpData
{
    private int DJKLGPAGADI;
    private int BJKGMHHGJIF;

    public HttpData_GetSpecialAttendanceReward(int IFJGDCBHJCL, int NDHDPAFBIAI) : base(true, true, true, 10.0f)
    {
        this.DJKLGPAGADI = IFJGDCBHJCL;
        this.BJKGMHHGJIF = NDHDPAFBIAI;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "GetSpecialAttendanceReward";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.DJKLGPAGADI;
        pDVar2["type_id"] = iStack_34;
        iStack_38 = this.BJKGMHHGJIF;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["day"] = iStack_38;
        return;
    }
}