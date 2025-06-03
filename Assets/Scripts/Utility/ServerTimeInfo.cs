using System;

public static class ServerTimeInfo
{
    private static TimeSpan OIHDNFABNGA;
    private static DateTime EKEJEBFNIDK;
    private static int PKPEGAKJAJP;
    private static TimeSpan GNBLEHGBEBK;

    public static long TempGetUnixTimeStamp()
    {
        DateTime d2;
        DateTime d1;
        TimeSpan local_30;
        DateTime local_28;

        local_30 = new(0);
        d1 = TempGetServerTime();
        local_28 = DateTime.UnixEpoch;
        d2 = local_28;
        local_30 = d1 - d2;
        return local_30.Ticks;
    }

    public static DateTime TempGetServerTime()
    {
        DateTime local_18;

        local_18 = DateTime.Now;
        return local_18.AddTicks(GNBLEHGBEBK.Ticks);
    }

    public static DateTime GetServerCurrentTime(bool FCOKCOJANOI)
    {
        DateTime DVar2;
        DateTime local_28;

        local_28 = new();
        if (FCOKCOJANOI)
        {
            local_28 = DateTime.Now;
            local_28 = local_28.AddTicks(ServerTimeInfo.OIHDNFABNGA.Ticks);
            DVar2 = local_28.AddTicks(PKPEGAKJAJP);
        }
        else
        {
            local_28 = DateTime.Now;
            DVar2 = local_28.AddTicks(ServerTimeInfo.OIHDNFABNGA.Ticks);
        }
        return DVar2;
    }

    public static DateTime TempTimestampToDateTime(long PNPKHMBMAOD)
    {
        DateTime DVar1;

        DVar1 = DateTime.UnixEpoch.AddTicks(PNPKHMBMAOD);
        return DVar1;
    }

    public static TimeSpan TempGetRemainTimeSpan(long INDNKFEEBAG)
    {
        long iVar1;

        iVar1 = ServerTimeInfo.TempGetUnixTimeStamp();
        return TimeSpan.FromTicks(INDNKFEEBAG - iVar1);
    }

}