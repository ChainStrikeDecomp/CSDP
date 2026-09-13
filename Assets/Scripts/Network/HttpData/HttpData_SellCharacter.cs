using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_SellCharacter : HttpData
{
    public List<int> mList_CharUID;

    public HttpData_SellCharacter(List<int> HKLGAEMGNGI) : base(true, true, true, 10.0f)
    {
        int iVar1;
        UserInfo this_00;
        int index;

        this.mList_CharUID = HKLGAEMGNGI;
        this.Init();
        index = 0;
        while (true)
        {
            iVar1 = HKLGAEMGNGI.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            this_00 = UserInfo.Instance;
            iVar1 = HKLGAEMGNGI[index];
            this_00.CheckNewChar(iVar1);
            index = (index) + (1);
        }
        return;
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        Dictionary<string, object> this_01;
        UserInfoObj GStack_108;
        long iStack_38;

        this.GKKBDGHNDAL["api_name"] = "SellCharacter";
        this_01 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_38 = GStack_108.mUserId;
        this_01["user_id"] = iStack_38;
        this.PBMMIGPANOB["char_uid_list"] = this.mList_CharUID;
        return;
    }
}