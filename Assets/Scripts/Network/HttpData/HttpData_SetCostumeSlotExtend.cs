using System.Collections.Generic;
using static GameDefine;

public class HttpData_SetCostumeSlotExtend : HttpData
{
    private int ECLHMKHCBPB;
    private GameDefine.EGAME_GOODS_TYPE JKIAEPEBDMF;

    public HttpData_SetCostumeSlotExtend(int CIIOPCBOPIH, EGAME_GOODS_TYPE AFOBGFABBLO) : base(true, true, true, 10.0f)
    {
        this.ECLHMKHCBPB = CIIOPCBOPIH;
        this.JKIAEPEBDMF = AFOBGFABBLO;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_38;
        int uStack_34;

        this.GKKBDGHNDAL["api_name"] = "SetCostumeSlotExtend";
        pDVar2 = this.PBMMIGPANOB;
        uStack_34 = (int)this.JKIAEPEBDMF;
        pDVar2["goods_type"] = uStack_34;
        iStack_38 = this.ECLHMKHCBPB;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["count"] = iStack_38;
        return;
    }
}