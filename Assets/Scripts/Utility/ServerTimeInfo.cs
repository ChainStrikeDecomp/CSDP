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
        return (long)local_30.TotalSeconds;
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

        DVar1 = DateTime.UnixEpoch.AddSeconds(PNPKHMBMAOD);
        return DVar1;
    }

    public static TimeSpan TempGetRemainTimeSpan(long INDNKFEEBAG)
    {
        long iVar1;

        iVar1 = ServerTimeInfo.TempGetUnixTimeStamp();
        return TimeSpan.FromSeconds(INDNKFEEBAG - iVar1);
    }

    public static void SetServerTime(long NIFEPNMEMNN)
    {
        DateTime DVar1;
        DateTime DVar2;
        TimeSpan TVar3;
        TimeSpan TVar4;

        DVar1 = DateTime.UnixEpoch.AddTicks(NIFEPNMEMNN);
        DVar2 = DateTime.Now;
        TVar3 = DVar1 - DVar2;
        TVar4 = TVar3;
        ServerTimeInfo.OIHDNFABNGA = TVar3;
        ServerTimeInfo.UpdateMidNight();
        //DVar1 = DateTime.UnixEpoch.AddHours(9).AddTicks(NIFEPNMEMNN);
        // note here: 
        // I am guessing this 9 hour add is because south korea is UTC+9 and they ran machines in local timezone
        // (that's an insane thing to do but it is very likely the reason)
        // csps-sharp uses local time of UTC. so we just use the UTC time instead.
        DVar1 = DateTime.UnixEpoch.AddHours(0).AddTicks(NIFEPNMEMNN);
        DVar2 = DateTime.Now;
        TVar4 = DVar1 - DVar2;
        ServerTimeInfo.GNBLEHGBEBK = TVar4;
        return;
    }

    public static void UpdateMidNight()
    {
        DateTime local_38;
        DateTime local_28;

        local_28 = ServerTimeInfo.GetServerCurrentTime(true);
        local_38 = new DateTime(local_28.Year, local_28.Month, local_28.Day, 0, 0, 0);
        EKEJEBFNIDK = local_38;
        EKEJEBFNIDK = EKEJEBFNIDK.AddDays(1);
        return;
    }

    public static DateTime GetDateTimeMidNightInToday()
    {
        return ServerTimeInfo.EKEJEBFNIDK;
    }

    public static DateTime GetTimeStamp(long POLJIIDCPPP, bool FCOKCOJANOI)
    {
        DateTime local_38;
        DateTime local_28;

        local_28 = DateTime.UnixEpoch;
        local_38 = local_28.AddTicks(POLJIIDCPPP);
        if (FCOKCOJANOI)
        {
            local_38 = local_38.AddTicks(PKPEGAKJAJP);
        }

        return local_38;
    }

    public static void SetTimeZoneTickOffset(int GBFMPPBBHAF)
    {
        ServerTimeInfo.PKPEGAKJAJP = GBFMPPBBHAF;
        return;
    }

    public static int GetTimeZoneTickOffset()
    {
        return ServerTimeInfo.PKPEGAKJAJP;
    }

    public static TimeSpan GetRemainTime(long AFAOHJBKCCM)
    {
        DateTime d1;
        DateTime d2;
        TimeSpan TVar1;

        d1 = ServerTimeInfo.GetTimeStamp(AFAOHJBKCCM, true);
        d2 = ServerTimeInfo.GetServerCurrentTime(true);
        TVar1 = d1 - d2;
        return TVar1;
    }

    public static TimeSpan TempGetLastTimeSpan(long GCLCHDOCDKG)
    {
        long iVar1;
        TimeSpan iStack_28;

        iVar1 = ServerTimeInfo.TempGetUnixTimeStamp();
        Inlined.FUN_00faf9bc(out iStack_28, 0, 0, (iVar1) - (GCLCHDOCDKG));
        return iStack_28;
    }
}