using System.Collections.Generic;

public class HttpData_SetCharDisassemble : HttpData
{
    private List<int> AODGBAOMPPL;

    public HttpData_SetCharDisassemble(List<int> DLBPINJBHLD) : base(true, true, true, 10.0f)
    {
        this.AODGBAOMPPL = DLBPINJBHLD;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetCharDisassemble";
        this.PBMMIGPANOB["material_char_uid_list"] = this.AODGBAOMPPL;
        return;
    }

}