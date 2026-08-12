using System;
using static GameDefine;

public class CheckEventShop : ICheckEventShop
{
    private GameDefine.Shop_Type IJJNPDEFMJL;
    private DateTime DKCCNGAEHIF;

    public CheckEventShop(GameDefine.Shop_Type OMFLOJFMKNO)
    {
        TableManager this_00;
        GameTableDataStr GVar3;
        DateTime local_38;
        DateTime local_28;

        this.IJJNPDEFMJL = OMFLOJFMKNO;
        local_28 = ServerTimeInfo.GetServerCurrentTime(true);
        this_00 = TableManager.Instance;
        GVar3 = this_00.GetGameInfo(0x497c9, 0);
        local_38 = new();
        Inlined.FUN_013a39e8(ref local_38, local_28.Year, local_28.Month, GVar3.mValue03);
        this.DKCCNGAEHIF = local_38;
        return;
    }

    public TimeSpan GetEventShopRemainTime()
    {
        throw new NotImplementedException();
    }

    public bool IsAbleToGetEventCash()
    {
        throw new NotImplementedException();
    }

    public bool IsAbleToUseShop()
    {
        throw new NotImplementedException();
    }

    public void SetEndTime(long INDNKFEEBAG)
    {
        throw new NotImplementedException();
    }
}