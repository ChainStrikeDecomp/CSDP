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
        Inlined.FUN_013a39e8(ref local_38, local_28.Year, local_28.Month, GVar3.mValue01);
        this.DKCCNGAEHIF = local_38;
        return;
    }

    public TimeSpan GetEventShopRemainTime()
    {
        DateTime d2;
        TimeSpan TVar1;
        DateTime d1;

        d1 = this.DKCCNGAEHIF;
        d2 = ServerTimeInfo.GetServerCurrentTime(true);
        TVar1 = d1 - d2;
        return TVar1;
    }

    public bool IsAbleToGetEventCash()
    {
        bool bVar1;
        TimeSpan t1;

        t1 = this.GetEventShopRemainTime();
        bVar1 = t1 > TimeSpan.Zero;
        return bVar1;
    }

    public bool IsAbleToUseShop()
    {
        return true;
    }

    public void SetEndTime(long INDNKFEEBAG)
    {
        DateTime DVar1;
        DVar1 = ServerTimeInfo.GetTimeStamp(INDNKFEEBAG, true);
        this.DKCCNGAEHIF = DVar1;
        return;
    }
}