using System;
using System.Collections.Generic;
using static GameDefine;

public class HttpData_DungeonContinue : HttpData
{

    public HttpData_DungeonContinue() : base(true, true, true, 10.0f)
    {
        Init();
    }

    protected override void SetSpecificData()
    {
        UserInfo this_00;
        object pUVar1;
        GameInfo pGVar2;
        GameInfo this_01;
        Dictionary<string, object> pDVar3;
        StageStr GStack_308;
        int iStack_20c;
        StageStr GStack_208;
        long iStack_110;
        UserInfoObj GStack_108;

        this.GKKBDGHNDAL["api_name"] = "DungeonContinue";
        pDVar3 = this.PBMMIGPANOB;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        iStack_110 = GStack_108.mUserId;
        pDVar3["user_id"] = iStack_110;
        pDVar3 = this.PBMMIGPANOB;
        pGVar2 = GameInfo.Instance;
        GStack_208 = pGVar2.CurrentStage;
        iStack_20c = GStack_208.mID;
        pDVar3["dungeon_stage_id"] = iStack_20c;
        pDVar3 = this.PBMMIGPANOB;
        pGVar2 = GameInfo.Instance;
        this_01 = GameInfo.Instance;
        GStack_308 = this_01.CurrentStage;
        pUVar1 = pGVar2.GetDungeonUniqueID(GStack_308.mID);
        pDVar3["dungeon_unique_key"] = pUVar1;
        return;
    }
}