using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetEquipmentDisassemble : HttpData
{
    private List<int> OFKJLJAIGMJ;

    public HttpData_SetEquipmentDisassemble(List<int> KCELJOACHOP) : base(true, true, true, 10.0f)
    {
        this.OFKJLJAIGMJ = KCELJOACHOP;
        this.Init();
        return;
    }


    protected override void SetSpecificData()
    {
        UserInfo this_00;
        TableManager this_01;
        Dictionary<string, object> pDVar2;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "SetEquipmentDisassemble";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        pDVar2["user_id"] = GStack_108.mUserId;
        this.PBMMIGPANOB["equipment_uid_list"] = this.OFKJLJAIGMJ;
        this_01 = TableManager.Instance;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["force"] = this_01.IsBlockedFunctionControl("309006");
        return;
    }

}