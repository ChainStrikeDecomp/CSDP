using System;

public interface ICheckEventShop
{
    bool IsAbleToUseShop();
    bool IsAbleToGetEventCash();
    TimeSpan GetEventShopRemainTime();
    void SetEndTime(long INDNKFEEBAG);
}