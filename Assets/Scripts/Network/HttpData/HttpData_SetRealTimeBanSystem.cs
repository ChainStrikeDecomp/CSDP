using System.Collections.Generic;
using System.Linq;

public class HttpData_SetRealTimeBanSystem : HttpData
{
    private List<int> FDLKIKHPNDM;

    public HttpData_SetRealTimeBanSystem(int MONJFKNKBEP) : base(true, false, true, 10.0f)
    {
        List<int> this_00;

        this_00 = new();
        this.FDLKIKHPNDM = this_00;
        this_00.Add(MONJFKNKBEP);
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        this.GKKBDGHNDAL["api_name"] = "SetRealTimeBanSystem";
        this.PBMMIGPANOB["char_group_id_list"] = this.FDLKIKHPNDM;
        return;
    }

}