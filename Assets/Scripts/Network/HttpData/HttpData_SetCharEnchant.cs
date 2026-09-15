using System;
using System.Collections.Generic;
using System.Linq;
using static GameDefine;

public class HttpData_SetCharEnchant : HttpData
{
    private int PLCGDBEDDCA;
    private List<int> BENFIPEGMLG;

    public HttpData_SetCharEnchant(int AGDONBEFDEF, CharacterObj[] MAFKMGBFGNA) : base(true, true, true, 10.0f)
    {
        List<int> this_00;
        UserInfo this_01;
        int uVar2;

        this_00 = new();
        this.BENFIPEGMLG = this_00;
        this.PLCGDBEDDCA = AGDONBEFDEF;
        this.BENFIPEGMLG.Clear();
        uVar2 = 0;
        while (true)
        {
            if ((MAFKMGBFGNA.Length) <= (uVar2))
            {
                this.Init();
                return;
            }
            if ((this.BENFIPEGMLG) == (null))
            {
                break;
            }
            this.BENFIPEGMLG.Add(MAFKMGBFGNA[uVar2].mUID);
            this_01 = UserInfo.Instance;
            this_01.CheckNewChar(MAFKMGBFGNA[uVar2].mUID);
            uVar2 = (uVar2) + (1);
        }
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> pDVar2;
        int iStack_10c;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SetCharEnchant";
        pDVar2 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        pDVar2["user_id"] = iStack_38;
        pDVar2 = this.PBMMIGPANOB;
        iStack_10c = this.PLCGDBEDDCA;
        pDVar2["uid"] = iStack_10c;
        this.PBMMIGPANOB["use_char_uid_list"] = this.BENFIPEGMLG;
        return;
    }

}