using System.Collections.Generic;

public class HttpData_CollectionCharacterWriteGrade : HttpData
{
    private int BMIPONBBHJI;
    private int BNLAECPAICG;
    private int NOLBLLLMFOP;

    public HttpData_CollectionCharacterWriteGrade(int KKANDMEGDON, int HJCJBGJMOIE, int IHPAGGKEFLD) : base(true, true, true, 10.0f)
    {
        this.BMIPONBBHJI = KKANDMEGDON;
        this.BNLAECPAICG = HJCJBGJMOIE;
        this.NOLBLLLMFOP = IHPAGGKEFLD;
        this.Init();
        return;
    }

    protected override void SetSpecificData()
    {
        Dictionary<string, object> pDVar2;
        int iStack_44;
        int iStack_38;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "CollectionCharacterWriteGrade";
        pDVar2 = this.PBMMIGPANOB;
        iStack_34 = this.BMIPONBBHJI;
        pDVar2["char_group"] = iStack_34;
        iStack_38 = this.BNLAECPAICG;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["attack_range_id"] = iStack_38;
        iStack_44 = this.NOLBLLLMFOP;
        pDVar2 = this.PBMMIGPANOB;
        pDVar2["grade"] = iStack_44;
        return;
    }

}