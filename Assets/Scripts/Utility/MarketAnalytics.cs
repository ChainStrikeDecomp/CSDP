using System;

public static class MarketAnalytics
{
    internal static void SendEvent(Event OCPCKMIMDIB)
    {
        // intentionally unimplemented.
    }

    public enum Event
    {
        Additional_Download = 0,
        Tutorial_Complete_0 = 1,
        Tutorial_Complete_1 = 2,
        Tutorial_Complete_2 = 3,
        Tutorial_Complete_3 = 4,
        First_Self_Summon = 5,
        First_Arena_Loss = 6,
        First_Set_Effect = 7,
        First_Power_Up = 8,
        First_Exp_Potion = 9,
        Forgotten_Open = 10,
        UnknownLand_5_Complete = 11,
        All_Contents_Open = 12,
        First_6_Revolution = 13,
        Mission_1_Complete = 14,
        Mission_15_Complete = 15,
        Chapter_7_Complete = 16,
        Purchase = 17
    }

    public enum FoxInterface
    {
        Initialize = 0,
        Install = 1,
        Session = 2
    }
}