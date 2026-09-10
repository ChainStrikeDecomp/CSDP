using System.Collections.Generic;
using static GameDefine;

public class HttpData_GetCharCombination : HttpData
{
    private int MEICLACFEAO;
    private List<int> BENFIPEGMLG;

    public HttpData_GetCharCombination(int OKPEJFPJIGK, CharacterObj[] MAFKMGBFGNA) : base(true, true, true, 10.0f)
    {
        int AHJAPNIPEPO;
        List<int> this_00;
        UserInfo this_01;
        int uVar2;

        this_00 = new();
        this.BENFIPEGMLG = this_00;
        this.MEICLACFEAO = OKPEJFPJIGK;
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
            AHJAPNIPEPO = MAFKMGBFGNA[uVar2].mUID;
            this_01.CheckNewChar(AHJAPNIPEPO);
            uVar2 = (uVar2) + (1);
        }
    }


    protected override void SetSpecificData()
    {
        Dictionary<string, object> this_00;
        int iStack_34;

        this.GKKBDGHNDAL["api_name"] = "GetCharCombination";
        this_00 = this.PBMMIGPANOB;
        iStack_34 = this.MEICLACFEAO;
        this_00["char_combination_id"] = iStack_34;
        this.PBMMIGPANOB["use_char_uid_list"] = this.BENFIPEGMLG;
        return;
    }
}